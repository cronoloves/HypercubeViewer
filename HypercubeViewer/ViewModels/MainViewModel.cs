using System.Collections.ObjectModel;
using HypercubeViewer.Infrastructure;
using HypercubeViewer.Models;

namespace HypercubeViewer.ViewModels;

/// <summary>
/// メインウィンドウの状態。カードの一覧と、全カードをまとめて動かすコマンドを持つ。
/// </summary>
public sealed class MainViewModel : ObservableObject
{
    /// <summary>「順に伸ばす」アニメーションの長さ</summary>
    private static readonly TimeSpan SweepDuration = TimeSpan.FromSeconds(1.4);

    /// <summary>カードごとの伸び始めのずれ（進み具合 0〜1 に対する割合）</summary>
    private const double SweepStagger = 0.08;

    /// <summary>アニメーション用のフレーム時計</summary>
    private readonly IFrameClock _clock;

    /// <summary>アニメーション開始からの経過時間</summary>
    private TimeSpan _elapsed;

    /// <summary>
    /// カードの定義とフレーム時計を受け取って作る。
    /// </summary>
    /// <param name="steps">並べるカードの定義</param>
    /// <param name="clock">アニメーションに使うフレーム時計</param>
    public MainViewModel(IEnumerable<StepDefinition> steps, IFrameClock clock)
    {
        Steps = new ObservableCollection<StepViewModel>(steps.Select(s => new StepViewModel(s)));

        _clock = clock;
        _clock.Tick += OnTick;

        SweepCommand = new RelayCommand(StartSweep);
        CollapseAllCommand = new RelayCommand(() => { _clock.Stop(); SetAll(0); });
        ExpandAllCommand = new RelayCommand(() => { _clock.Stop(); SetAll(1); });
    }

    /// <summary>画面に並べるカード</summary>
    public ObservableCollection<StepViewModel> Steps { get; }

    /// <summary>全カードを 0 から左のものから順に伸ばすコマンド</summary>
    public RelayCommand SweepCommand { get; }

    /// <summary>全カードのずらす量を 0 にするコマンド</summary>
    public RelayCommand CollapseAllCommand { get; }

    /// <summary>全カードのずらす量を 1 にするコマンド</summary>
    public RelayCommand ExpandAllCommand { get; }

    /// <summary>
    /// 「順に伸ばす」アニメーションを始める。全カードを 0 に戻してから時計を動かす。
    /// </summary>
    private void StartSweep()
    {
        _elapsed = TimeSpan.Zero;
        SetAll(0);
        _clock.Start();
    }

    /// <summary>
    /// フレームごとに呼ばれ、経過時間に応じて各カードのずらす量を進める。
    /// 終わったら時計を止める。
    /// </summary>
    /// <param name="sender">フレーム時計</param>
    /// <param name="delta">前のフレームからの経過時間</param>
    private void OnTick(object? sender, TimeSpan delta)
    {
        _elapsed += delta;
        double progress = Math.Min(1.0, _elapsed / SweepDuration);

        // 左のカードから少しずつ遅れて伸びる（範囲外は Shift 側で丸める）
        for (int i = 0; i < Steps.Count; i++)
            Steps[i].Shift = progress * 1.25 - i * SweepStagger;

        if (progress >= 1.0) _clock.Stop();
    }

    /// <summary>
    /// 全カードのずらす量を同じ値にする。
    /// </summary>
    /// <param name="shift">ずらす量（0〜1）</param>
    private void SetAll(double shift)
    {
        foreach (var step in Steps) step.Shift = shift;
    }
}
