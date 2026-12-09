using System.Globalization;
using System.Windows;
using System.Windows.Media;
using HypercubeViewer.Geometry;
using HypercubeViewer.Scene;
using MediaGeometry = System.Windows.Media.Geometry;   // 名前空間 HypercubeViewer.Geometry と区別する

namespace HypercubeViewer.Rendering;

/// <summary>
/// 組み立て済みの場面（SceneModel）を DrawingContext に描くだけの係。
/// 何を描くかは決めず、どう描くか（色・太さ・文字の位置）だけを受け持つ。
/// </summary>
internal static class SceneRenderer
{
    /// <summary>頂点の点の半径（ピクセル）</summary>
    private const double VertexRadius = 4;

    /// <summary>ラベルの書体</summary>
    private static readonly Typeface LabelFace = new("Consolas");

    /// <summary>
    /// 場面を描く。面 → 線 → 頂点 → 文字 の順に重ねる。
    /// </summary>
    /// <param name="dc">描画先</param>
    /// <param name="scene">描くものの一覧</param>
    /// <param name="vp">数学座標から画面座標への変換</param>
    /// <param name="pixelsPerDip">文字描画用の DPI 倍率</param>
    public static void Draw(DrawingContext dc, SceneModel scene, Viewport vp, double pixelsPerDip)
    {
        foreach (var polygon in scene.Polygons)
            dc.DrawGeometry(AxisPalette.Fill(polygon.Axis, polygon.Opacity), null, ToGeometry(polygon.Points, vp));

        foreach (var line in scene.Lines)
            dc.DrawLine(AxisPalette.Pen(line.Axis, line.Kind), vp.ToScreen(line.From), vp.ToScreen(line.To));

        foreach (var vertex in scene.Vertices)
            dc.DrawEllipse(AxisPalette.Ink, null, vp.ToScreen(vertex), VertexRadius, VertexRadius);

        foreach (var label in scene.Labels)
            DrawLabel(dc, label, vp, pixelsPerDip);
    }

    /// <summary>
    /// 多角形の頂点列から、塗りつぶし用の WPF ジオメトリを作る。
    /// </summary>
    /// <param name="points">頂点（数学座標、周回順）</param>
    /// <param name="vp">座標の変換</param>
    /// <returns>凍結済みのジオメトリ</returns>
    private static MediaGeometry ToGeometry(IReadOnlyList<Vec2> points, Viewport vp)
    {
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(vp.ToScreen(points[0]), isFilled: true, isClosed: true);
            ctx.PolyLineTo(points.Skip(1).Select(p => vp.ToScreen(p)).ToList(), isStroked: false, isSmoothJoin: false);
        }
        geometry.Freeze();
        return geometry;
    }

    /// <summary>
    /// ラベルを1つ描く。軸名は補助線の先の上、座標は頂点の右下に置く。
    /// </summary>
    /// <param name="dc">描画先</param>
    /// <param name="label">描くラベル</param>
    /// <param name="vp">座標の変換</param>
    /// <param name="pixelsPerDip">文字描画用の DPI 倍率</param>
    private static void DrawLabel(DrawingContext dc, SceneLabel label, Viewport vp, double pixelsPerDip)
    {
        var text = new FormattedText(
            label.Text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
            LabelFace, label.Kind == LabelKind.AxisName ? 15 : 12,
            AxisPalette.Stroke(label.Axis), pixelsPerDip);

        var anchor = vp.ToScreen(label.Anchor);
        var offset = label.Kind == LabelKind.AxisName ? new Vector(6, -text.Height - 2) : new Vector(6, 4);
        dc.DrawText(text, anchor + offset);
    }
}
