using HypercubeViewer.Models;

namespace HypercubeViewer.ViewModels;

public sealed class StepViewModel : ObservableObject
{
    private double _shift = 1.0;

    public StepViewModel(StepDefinition definition)
    {
        Definition = definition;
        ResetCommand = new RelayCommand(() => Shift = 1.0);
    }

    public StepDefinition Definition { get; }

    public int Dimension => Definition.Dimension;
    public string Header => $"{Dimension}D  {Definition.Title}";
    public string Description => Definition.Description;
    public bool ShowCoordinates => Definition.ShowCoordinates;

    /// <summary>新しい軸の向きにずらす量（0〜1）。範囲外は丸める</summary>
    public double Shift
    {
        get => _shift;
        set
        {
            if (SetProperty(ref _shift, Math.Clamp(value, 0.0, 1.0)))
                OnPropertyChanged(nameof(ShiftText));
        }
    }

    public string ShiftText => Shift.ToString("0.00");

    public RelayCommand ResetCommand { get; }
}
