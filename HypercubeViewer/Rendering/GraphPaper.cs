using System.Windows;
using System.Windows.Media;

namespace HypercubeViewer.Rendering;

/// <summary>
/// 背景の方眼紙を描く。
/// </summary>
internal static class GraphPaper
{
    /// <summary>方眼1マスの大きさ（ピクセル）</summary>
    private const double Cell = 24;

    /// <summary>紙の色</summary>
    private static readonly Brush Paper = Brushes.White;

    /// <summary>方眼の線のペン</summary>
    private static readonly Pen GridPen = CreateGridPen();

    /// <summary>
    /// 描画領域全体を紙の色で塗り、方眼の縦線と横線を引く。
    /// </summary>
    /// <param name="dc">描画先</param>
    /// <param name="size">描画領域の大きさ</param>
    public static void Draw(DrawingContext dc, Size size)
    {
        dc.DrawRectangle(Paper, null, new Rect(size));

        for (double x = Cell; x < size.Width; x += Cell)
            dc.DrawLine(GridPen, new Point(x, 0), new Point(x, size.Height));
        for (double y = Cell; y < size.Height; y += Cell)
            dc.DrawLine(GridPen, new Point(0, y), new Point(size.Width, y));
    }

    /// <summary>
    /// 方眼用の薄い青の細いペンを作る。
    /// </summary>
    /// <returns>凍結済みのペン</returns>
    private static Pen CreateGridPen()
    {
        var pen = new Pen(new SolidColorBrush(Color.FromRgb(0xE3, 0xEC, 0xF5)), 1);
        pen.Freeze();
        return pen;
    }
}
