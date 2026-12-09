namespace HypercubeViewer.Geometry;

/// <summary>
/// 数学座標（y 上向き）の2次元ベクトル。
/// 投影の計算を WPF の Point に頼らずに書くために用意している。
/// </summary>
/// <param name="X">横方向の成分（右が正）</param>
/// <param name="Y">縦方向の成分（上が正）</param>
public readonly record struct Vec2(double X, double Y)
{
    /// <summary>原点 (0, 0)</summary>
    public static Vec2 Zero => default;

    /// <summary>ベクトルどうしの足し算</summary>
    /// <param name="a">左辺</param>
    /// <param name="b">右辺</param>
    /// <returns>成分ごとに足したベクトル</returns>
    public static Vec2 operator +(Vec2 a, Vec2 b) => new(a.X + b.X, a.Y + b.Y);

    /// <summary>ベクトルを定数倍する</summary>
    /// <param name="a">ベクトル</param>
    /// <param name="k">倍率</param>
    /// <returns>各成分を k 倍したベクトル</returns>
    public static Vec2 operator *(Vec2 a, double k) => new(a.X * k, a.Y * k);
}

/// <summary>
/// 点の集まりを囲む、軸に平行な長方形（数学座標）。
/// 図を画面に収めるときの表示範囲として使う。
/// </summary>
/// <param name="MinX">左端の x</param>
/// <param name="MinY">下端の y</param>
/// <param name="MaxX">右端の x</param>
/// <param name="MaxY">上端の y</param>
public readonly record struct Rect2(double MinX, double MinY, double MaxX, double MaxY)
{
    /// <summary>横幅</summary>
    public double Width => MaxX - MinX;

    /// <summary>高さ</summary>
    public double Height => MaxY - MinY;

    /// <summary>与えられた点をすべて囲む最小の長方形を求める</summary>
    /// <param name="points">囲む点の集まり（1点以上）</param>
    /// <returns>すべての点を含む長方形</returns>
    public static Rect2 FromPoints(IEnumerable<Vec2> points)
    {
        double minX = double.PositiveInfinity, minY = double.PositiveInfinity;
        double maxX = double.NegativeInfinity, maxY = double.NegativeInfinity;

        foreach (var p in points)
        {
            minX = Math.Min(minX, p.X); maxX = Math.Max(maxX, p.X);
            minY = Math.Min(minY, p.Y); maxY = Math.Max(maxY, p.Y);
        }
        return new Rect2(minX, minY, maxX, maxY);
    }
}
