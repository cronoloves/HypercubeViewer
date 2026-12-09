namespace HypercubeViewer.Geometry;

/// <summary>
/// n次元の座標を平面（数学座標）に落とす方法。
/// 斜投影・透視投影などを差し替えられるようにするための窓口。
/// </summary>
public interface IProjection
{
    /// <summary>投影できる最大の次元</summary>
    int Dimension { get; }

    /// <summary>
    /// その軸の単位ベクトルが、平面上でどの向きに描かれるかを返す。
    /// 軸の補助線（点線）を描くのに使う。
    /// </summary>
    /// <param name="axis">軸の番号（0=x, 1=y, 2=z, 3=w）</param>
    /// <returns>平面上の向きと長さ</returns>
    Vec2 AxisDirection(int axis);

    /// <summary>
    /// n次元の座標を平面上の点に変換する。
    /// </summary>
    /// <param name="coordinates">n次元の座標（Dimension 個以下）</param>
    /// <returns>平面上の点（数学座標）</returns>
    Vec2 Project(ReadOnlySpan<double> coordinates);
}
