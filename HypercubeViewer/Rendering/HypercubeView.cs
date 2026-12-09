using System.Windows;
using System.Windows.Media;
using HypercubeViewer.Geometry;
using HypercubeViewer.Scene;

namespace HypercubeViewer.Rendering;

/// <summary>
/// n次元立方体を「ずらす量」つきで描くコントロール。
/// XAML から Dimension / Shift をバインドするだけで使える。
/// </summary>
public sealed class HypercubeView : FrameworkElement
{
    public static readonly DependencyProperty DimensionProperty = DependencyProperty.Register(
        nameof(Dimension), typeof(int), typeof(HypercubeView),
        new FrameworkPropertyMetadata(1, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ShiftProperty = DependencyProperty.Register(
        nameof(Shift), typeof(double), typeof(HypercubeView),
        new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty ShowCoordinatesProperty = DependencyProperty.Register(
        nameof(ShowCoordinates), typeof(bool), typeof(HypercubeView),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>未指定なら次元に応じた授業の斜投影を使う</summary>
    public static readonly DependencyProperty ProjectionProperty = DependencyProperty.Register(
        nameof(Projection), typeof(IProjection), typeof(HypercubeView),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public int Dimension { get => (int)GetValue(DimensionProperty); set => SetValue(DimensionProperty, value); }
    public double Shift { get => (double)GetValue(ShiftProperty); set => SetValue(ShiftProperty, value); }
    public bool ShowCoordinates { get => (bool)GetValue(ShowCoordinatesProperty); set => SetValue(ShowCoordinatesProperty, value); }
    public IProjection? Projection { get => (IProjection?)GetValue(ProjectionProperty); set => SetValue(ProjectionProperty, value); }

    private const double PlotMargin = 36;
    private static readonly Dictionary<int, Hypercube> CubeCache = new();
    private readonly HypercubeSceneBuilder _builder = new();

    protected override void OnRender(DrawingContext dc)
    {
        var size = RenderSize;
        if (size.Width <= 0 || size.Height <= 0) return;

        GraphPaper.Draw(dc, size);

        var cube = GetCube(Dimension);
        var projection = Projection ?? ProjectionPresets.For(Dimension);
        var scene = _builder.Build(cube, projection, Shift, ShowCoordinates);

        var viewport = Viewport.Fit(scene.Extent, size, PlotMargin);
        double pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        SceneRenderer.Draw(dc, scene, viewport, pixelsPerDip);
    }

    private static Hypercube GetCube(int dimension)
    {
        if (!CubeCache.TryGetValue(dimension, out var cube))
            CubeCache[dimension] = cube = new Hypercube(dimension);
        return cube;
    }
}
