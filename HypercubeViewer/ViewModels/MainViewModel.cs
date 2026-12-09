using System.Collections.ObjectModel;
using HypercubeViewer.Infrastructure;
using HypercubeViewer.Models;

namespace HypercubeViewer.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private static readonly TimeSpan SweepDuration = TimeSpan.FromSeconds(1.4);
    private const double SweepStagger = 0.08;   // カードごとの開始のずれ

    private readonly IFrameClock _clock;
    private TimeSpan _elapsed;

    public MainViewModel(IEnumerable<StepDefinition> steps, IFrameClock clock)
    {
        Steps = new ObservableCollection<StepViewModel>(steps.Select(s => new StepViewModel(s)));

        _clock = clock;
        _clock.Tick += OnTick;

        SweepCommand = new RelayCommand(StartSweep);
        CollapseAllCommand = new RelayCommand(() => { _clock.Stop(); SetAll(0); });
        ExpandAllCommand = new RelayCommand(() => { _clock.Stop(); SetAll(1); });
    }

    public ObservableCollection<StepViewModel> Steps { get; }

    public RelayCommand SweepCommand { get; }
    public RelayCommand CollapseAllCommand { get; }
    public RelayCommand ExpandAllCommand { get; }

    private void StartSweep()
    {
        _elapsed = TimeSpan.Zero;
        SetAll(0);
        _clock.Start();
    }

    private void OnTick(object? sender, TimeSpan delta)
    {
        _elapsed += delta;
        double progress = Math.Min(1.0, _elapsed / SweepDuration);

        // 左のカードから少しずつ遅れて伸びる（範囲外は Shift 側で丸める）
        for (int i = 0; i < Steps.Count; i++)
            Steps[i].Shift = progress * 1.25 - i * SweepStagger;

        if (progress >= 1.0) _clock.Stop();
    }

    private void SetAll(double shift)
    {
        foreach (var step in Steps) step.Shift = shift;
    }
}
