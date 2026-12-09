using System.Globalization;
using System.Windows;
using System.Windows.Media;
using HypercubeViewer.Geometry;
using HypercubeViewer.Scene;
using MediaGeometry = System.Windows.Media.Geometry;   // 名前空間 HypercubeViewer.Geometry と区別する

namespace HypercubeViewer.Rendering;

internal static class SceneRenderer
{
    private const double VertexRadius = 4;
    private static readonly Typeface LabelFace = new("Consolas");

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
