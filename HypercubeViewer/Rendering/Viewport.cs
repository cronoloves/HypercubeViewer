using System.Windows;
using HypercubeViewer.Geometry;

namespace HypercubeViewer.Rendering;

/// <summary>
/// 数学座標（y 上向き）から画面座標（y 下向き）への変換。
/// 縦横同じ倍率で拡大し、y を反転して、図を中央に置く。
/// </summary>
public readonly struct Viewport
{
    /// <summary>倍率（数学座標 1 が何ピクセルか）</summary>
    private readonly double _scale;

    /// <summary>数学座標の原点が来る画面上の x</summary>
    private readonly double _offsetX;

    /// <summary>数学座標の原点が来る画面上の y</summary>
    private readonly double _offsetY;

    /// <summary>
    /// 倍率と原点の位置を指定して作る。外からは Fit を使う。
    /// </summary>
    /// <param name="scale">倍率</param>
    /// <param name="offsetX">原点の画面上の x</param>
    /// <param name="offsetY">原点の画面上の y</param>
    private Viewport(double scale, double offsetX, double offsetY)
        => (_scale, _offsetX, _offsetY) = (scale, offsetX, offsetY);

    /// <summary>
    /// extent が余白つきで size の中央に収まるよう、縦横同じ倍率で拡大する変換を作る。
    /// </summary>
    /// <param name="extent">収めたい範囲（数学座標）</param>
    /// <param name="size">描画領域の大きさ（ピクセル）</param>
    /// <param name="margin">まわりに空ける余白（ピクセル）</param>
    /// <returns>変換</returns>
    public static Viewport Fit(Rect2 extent, Size size, double margin)
    {
        double w = Math.Max(extent.Width, 0.5);
        double h = Math.Max(extent.Height, 0.5);
        double scale = Math.Max(1, Math.Min((size.Width - 2 * margin) / w, (size.Height - 2 * margin) / h));

        double offsetX = (size.Width - extent.Width * scale) / 2 - extent.MinX * scale;
        double offsetY = (size.Height + extent.Height * scale) / 2 + extent.MinY * scale;
        return new Viewport(scale, offsetX, offsetY);
    }

    /// <summary>
    /// 数学座標の点を画面上の点に変換する。
    /// </summary>
    /// <param name="p">数学座標の点</param>
    /// <returns>画面上の点（ピクセル）</returns>
    public Point ToScreen(Vec2 p) => new(_offsetX + p.X * _scale, _offsetY - p.Y * _scale);
}
