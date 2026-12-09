using HypercubeViewer.Models;

namespace HypercubeViewer.ViewModels;

/// <summary>
/// カード1枚の状態。定義（次元・見出し・説明）と、スライダーで動かす「ずらす量」を持つ。
/// </summary>
public sealed class StepViewModel : ObservableObject
{
    /// <summary>ずらす量の値</summary>
    private double _shift = 1.0;

    /// <summary>
    /// カードの定義から ViewModel を作る。ずらす量は完成形（1）から始める。
    /// </summary>
    /// <param name="definition">カードの定義</param>
    public StepViewModel(StepDefinition definition)
    {
        Definition = definition;
        ResetCommand = new RelayCommand(() => Shift = 1.0);
    }

    /// <summary>カードの定義</summary>
    public StepDefinition Definition { get; }

    /// <summary>描く立方体の次元</summary>
    public int Dimension => Definition.Dimension;

    /// <summary>カードの見出し（例: 2D  線分 → 正方形）</summary>
    public string Header => $"{Dimension}D  {Definition.Title}";

    /// <summary>説明文</summary>
    public string Description => Definition.Description;

    /// <summary>頂点に座標の文字を付けるか</summary>
    public bool ShowCoordinates => Definition.ShowCoordinates;

    /// <summary>新しい軸の向きにずらす量（0〜1）。範囲外の値は丸める</summary>
    public double Shift
    {
        get => _shift;
        set
        {
            if (SetProperty(ref _shift, Math.Clamp(value, 0.0, 1.0)))
                OnPropertyChanged(nameof(ShiftText));
        }
    }

    /// <summary>スライダー横に出す、ずらす量の表示用文字列</summary>
    public string ShiftText => Shift.ToString("0.00");

    /// <summary>ずらす量を 1（完成形）に戻すコマンド</summary>
    public RelayCommand ResetCommand { get; }
}
