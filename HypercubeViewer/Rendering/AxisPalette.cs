using System.Windows.Media;
using HypercubeViewer.Scene;

namespace HypercubeViewer.Rendering;

/// <summary>
/// 軸ごとの色ペン。x 赤・y 緑・z 青・w 紫。軸番号 -1 は墨色。
/// ブラシとペンは凍結（Freeze）してキャッシュし、描画のたびに作り直さない。
/// </summary>
internal static class AxisPalette
{
    /// <summary>軸の色。添字が軸の番号</summary>
    private static readonly Color[] AxisColors =
    [
        Color.FromRgb(0xE0, 0x36, 0x2B),
        Color.FromRgb(0x15, 0x92, 0x4D),
        Color.FromRgb(0x22, 0x59, 0xE0),
        Color.FromRgb(0xB0, 0x1F, 0xC4),
    ];

    /// <summary>軸に属さないものの色（墨色）</summary>
    private static readonly Color InkColor = Color.FromRgb(0x16, 0x18, 0x1D);

    /// <summary>軸の補助線の点線パターン</summary>
    private static readonly DashStyle GuideDash = Frozen(new DashStyle([3, 3], 0));

    /// <summary>軸番号ごとの線・文字用ブラシのキャッシュ</summary>
    private static readonly Dictionary<int, Brush> StrokeCache = new();

    /// <summary>（軸番号, 線の種類）ごとのペンのキャッシュ</summary>
    private static readonly Dictionary<(int, LineKind), Pen> PenCache = new();

    /// <summary>頂点の点に使う墨色のブラシ</summary>
    public static Brush Ink { get; } = Frozen(new SolidColorBrush(InkColor));

    /// <summary>
    /// 軸番号に対応する色を返す。範囲外（-1 など）は墨色。
    /// </summary>
    /// <param name="axis">軸の番号</param>
    /// <returns>色</returns>
    public static Color ColorOf(int axis) =>
        axis >= 0 && axis < AxisColors.Length ? AxisColors[axis] : InkColor;

    /// <summary>
    /// 線や文字に使う、軸の色の不透明なブラシを返す。
    /// </summary>
    /// <param name="axis">軸の番号</param>
    /// <returns>凍結済みのブラシ</returns>
    public static Brush Stroke(int axis)
    {
        if (!StrokeCache.TryGetValue(axis, out var brush))
            StrokeCache[axis] = brush = Frozen(new SolidColorBrush(ColorOf(axis)));
        return brush;
    }

    /// <summary>
    /// 面の塗りに使う、半透明のブラシを返す。
    /// </summary>
    /// <param name="axis">軸の番号</param>
    /// <param name="opacity">不透明度（0〜1）</param>
    /// <returns>凍結済みのブラシ</returns>
    public static Brush Fill(int axis, double opacity) =>
        Frozen(new SolidColorBrush(ColorOf(axis)) { Opacity = opacity });

    /// <summary>
    /// 線を描くペンを返す。辺は太い実線（端を丸める）、補助線は細い点線。
    /// </summary>
    /// <param name="axis">軸の番号</param>
    /// <param name="kind">線の種類</param>
    /// <returns>凍結済みのペン</returns>
    public static Pen Pen(int axis, LineKind kind)
    {
        if (PenCache.TryGetValue((axis, kind), out var pen)) return pen;

        pen = kind == LineKind.Edge
            ? new Pen(Stroke(axis), 3) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }
            : new Pen(Stroke(axis), 1.4) { DashStyle = GuideDash };
        return PenCache[(axis, kind)] = Frozen(pen);
    }

    /// <summary>
    /// Freezable を凍結して返す。凍結すると変更できなくなる代わりに描画が速くなる。
    /// </summary>
    /// <typeparam name="T">ブラシ・ペンなどの Freezable 型</typeparam>
    /// <param name="freezable">凍結する対象</param>
    /// <returns>凍結済みの同じオブジェクト</returns>
    private static T Frozen<T>(T freezable) where T : System.Windows.Freezable
    {
        freezable.Freeze();
        return freezable;
    }
}
