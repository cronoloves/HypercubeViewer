namespace HypercubeViewer.Geometry;

/// <summary>
/// 斜投影。各軸に平面上の向きを1本ずつ割り当て、座標をその向きに足し合わせる。
/// 線形なので、立方体の辺は平面でも直線のまま、平行な辺は平行のまま描かれる。
/// </summary>
public sealed class ObliqueProjection : IProjection
{
    /// <summary>各軸が平面上で向く方向。添字が軸の番号</summary>
    private readonly Vec2[] _axes;

    /// <summary>
    /// 軸ごとの平面上の向きを指定して斜投影を作る。
    /// </summary>
    /// <param name="axes">0番目の軸（x）から順に、平面上の向き</param>
    public ObliqueProjection(params Vec2[] axes) => _axes = axes;

    /// <inheritdoc/>
    public int Dimension => _axes.Length;

    /// <inheritdoc/>
    public Vec2 AxisDirection(int axis) => _axes[axis];

    /// <summary>
    /// 座標 × 軸の向き を全軸ぶん足し合わせて、平面上の点を求める。
    /// </summary>
    /// <param name="coordinates">n次元の座標</param>
    /// <returns>平面上の点（数学座標）</returns>
    /// <exception cref="ArgumentException">座標の次元が投影できる次元を超えるとき</exception>
    public Vec2 Project(ReadOnlySpan<double> coordinates)
    {
        if (coordinates.Length > _axes.Length)
            throw new ArgumentException($"{_axes.Length} 次元までしか投影できません", nameof(coordinates));

        var p = Vec2.Zero;
        for (int i = 0; i < coordinates.Length; i++)
            p += _axes[i] * coordinates[i];
        return p;
    }
}
