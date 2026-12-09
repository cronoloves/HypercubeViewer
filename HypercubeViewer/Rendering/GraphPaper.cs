using System.Windows;
using System.Windows.Media;

namespace HypercubeViewer.Rendering;

internal static class GraphPaper
{
    private const double Cell = 24;
    private static readonly Brush Paper = Brushes.White;
    private static readonly Pen GridPen = CreateGridPen();

    public static void Draw(DrawingContext dc, Size size)
    {
        dc.DrawRectangle(Paper, null, new Rect(size));

        for (double x = Cell; x < size.Width; x += Cell)
            dc.DrawLine(GridPen, new Point(x, 0), new Point(x, size.Height));
        for (double y = Cell; y < size.Height; y += Cell)
            dc.DrawLine(GridPen, new Point(0, y), new Point(size.Width, y));
    }

    private static Pen CreateGridPen()
    {
        var pen = new Pen(new SolidColorBrush(Color.FromRgb(0xE3, 0xEC, 0xF5)), 1);
        pen.Freeze();
        return pen;
    }
}
