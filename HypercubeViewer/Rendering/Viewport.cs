using System.Windows;
using HypercubeViewer.Geometry;

namespace HypercubeViewer.Rendering;

public readonly struct Viewport
{
    private readonly double _scale, _offsetX, _offsetY;

    private Viewport(double scale, double offsetX, double offsetY)
        => (_scale, _offsetX, _offsetY) = (scale, offsetX, offsetY);

    /// <summary>extent が余白つきで size の中央に収まるよう、縦横同じ倍率で拡大する</summary>
    public static Viewport Fit(Rect2 extent, Size size, double margin)
    {
        double w = Math.Max(extent.Width, 0.5);
        double h = Math.Max(extent.Height, 0.5);
        double scale = Math.Max(1, Math.Min((size.Width - 2 * margin) / w, (size.Height - 2 * margin) / h));

        double offsetX = (size.Width - extent.Width * scale) / 2 - extent.MinX * scale;
        double offsetY = (size.Height + extent.Height * scale) / 2 + extent.MinY * scale;
        return new Viewport(scale, offsetX, offsetY);
    }

    public Point ToScreen(Vec2 p) => new(_offsetX + p.X * _scale, _offsetY - p.Y * _scale);
}
