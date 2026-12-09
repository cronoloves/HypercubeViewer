using System.Windows.Media;
using HypercubeViewer.Scene;

namespace HypercubeViewer.Rendering;

/// <summary>x 赤・y 緑・z 青・w 紫。軸番号 -1 は墨色</summary>
internal static class AxisPalette
{
    private static readonly Color[] AxisColors =
    [
        Color.FromRgb(0xE0, 0x36, 0x2B),
        Color.FromRgb(0x15, 0x92, 0x4D),
        Color.FromRgb(0x22, 0x59, 0xE0),
        Color.FromRgb(0xB0, 0x1F, 0xC4),
    ];
    private static readonly Color InkColor = Color.FromRgb(0x16, 0x18, 0x1D);
    private static readonly DashStyle GuideDash = Frozen(new DashStyle([3, 3], 0));

    private static readonly Dictionary<int, Brush> StrokeCache = new();
    private static readonly Dictionary<(int, LineKind), Pen> PenCache = new();

    public static Brush Ink { get; } = Frozen(new SolidColorBrush(InkColor));

    public static Color ColorOf(int axis) =>
        axis >= 0 && axis < AxisColors.Length ? AxisColors[axis] : InkColor;

    public static Brush Stroke(int axis)
    {
        if (!StrokeCache.TryGetValue(axis, out var brush))
            StrokeCache[axis] = brush = Frozen(new SolidColorBrush(ColorOf(axis)));
        return brush;
    }

    public static Brush Fill(int axis, double opacity) =>
        Frozen(new SolidColorBrush(ColorOf(axis)) { Opacity = opacity });

    public static Pen Pen(int axis, LineKind kind)
    {
        if (PenCache.TryGetValue((axis, kind), out var pen)) return pen;

        pen = kind == LineKind.Edge
            ? new Pen(Stroke(axis), 3) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }
            : new Pen(Stroke(axis), 1.4) { DashStyle = GuideDash };
        return PenCache[(axis, kind)] = Frozen(pen);
    }

    private static T Frozen<T>(T freezable) where T : System.Windows.Freezable
    {
        freezable.Freeze();
        return freezable;
    }
}
