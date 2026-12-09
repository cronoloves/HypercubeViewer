namespace HypercubeViewer.Geometry;

/// <summary>
/// 斜投影。各軸に平面上の向きを1本ずつ割り当て、座標をその向きに足し合わせる。
/// 線形なので、立方体の辺は平面でも直線のまま、平行な辺は平行のまま描かれる。
/// </summary>
public sealed class ObliqueProjection : IProjection
{
    private readonly Vec2[] _axes;

    public ObliqueProjection(params Vec2[] axes) => _axes = axes;

    public int Dimension => _axes.Length;

    public Vec2 AxisDirection(int axis) => _axes[axis];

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
