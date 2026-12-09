using System.Windows;
using System.Windows.Media;
using HypercubeViewer.Geometry;
using HypercubeViewer.Scene;

namespace HypercubeViewer.Rendering;

/// <summary>
/// n次元立方体を「ずらす量」つきで描くコントロール。
/// XAML から Dimension / Shift をバインドするだけで使える。
/// プロパティが変わると AffectsRender により自動で描き直される。
/// </summary>
public sealed class HypercubeView : FrameworkElement
{
    /// <summary>Dimension 依存関係プロパティの識別子</summary>
    public static readonly DependencyProperty DimensionProperty = DependencyProperty.Register(
        nameof(Dimension), typeof(int), typeof(HypercubeView),
        new FrameworkPropertyMetadata(1, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Shift 依存関係プロパティの識別子</summary>
    public static readonly DependencyProperty ShiftProperty = DependencyProperty.Register(
        nameof(Shift), typeof(double), typeof(HypercubeView),
        new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>ShowCoordinates 依存関係プロパティの識別子</summary>
    public static readonly DependencyProperty ShowCoordinatesProperty = DependencyProperty.Register(
        nameof(ShowCoordinates), typeof(bool), typeof(HypercubeView),
        new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Projection 依存関係プロパティの識別子。未指定なら次元に応じた授業の斜投影を使う</summary>
    public static readonly DependencyProperty ProjectionProperty = DependencyProperty.Register(
        nameof(Projection), typeof(IProjection), typeof(HypercubeView),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>描く立方体の次元</summary>
    public int Dimension { get => (int)GetValue(DimensionProperty); set => SetValue(DimensionProperty, value); }

    /// <summary>新しい軸の向きにずらす量（0〜1）</summary>
    public double Shift { get => (double)GetValue(ShiftProperty); set => SetValue(ShiftProperty, value); }

    /// <summary>頂点に座標の文字を付けるか</summary>
    public bool ShowCoordinates { get => (bool)GetValue(ShowCoordinatesProperty); set => SetValue(ShowCoordinatesProperty, value); }

    /// <summary>平面への投影方法。null なら ProjectionPresets.For(Dimension) を使う</summary>
    public IProjection? Projection { get => (IProjection?)GetValue(ProjectionProperty); set => SetValue(ProjectionProperty, value); }

    /// <summary>図のまわりに空ける余白（ピクセル）</summary>
    private const double PlotMargin = 36;

    /// <summary>次元ごとに作った立方体の使い回し（形は次元だけで決まるため）</summary>
    private static readonly Dictionary<int, Hypercube> CubeCache = new();

    /// <summary>描くものを組み立てる係</summary>
    private readonly HypercubeSceneBuilder _builder = new();

    /// <summary>
    /// 描画処理。方眼を描き、場面を組み立て、画面に収まるよう拡大して描く。
    /// </summary>
    /// <param name="dc">描画先</param>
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

    /// <summary>
    /// 指定した次元の立方体を返す。初回だけ作り、以降は使い回す。
    /// </summary>
    /// <param name="dimension">次元</param>
    /// <returns>立方体</returns>
    private static Hypercube GetCube(int dimension)
    {
        if (!CubeCache.TryGetValue(dimension, out var cube))
            CubeCache[dimension] = cube = new Hypercube(dimension);
        return cube;
    }
}
