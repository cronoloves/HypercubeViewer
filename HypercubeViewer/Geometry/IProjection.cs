namespace HypercubeViewer.Geometry;

/// <summary>n次元の座標を平面（数学座標）に落とす方法</summary>
public interface IProjection
{
    int Dimension { get; }

    /// <summary>その軸の単位ベクトルが、平面上でどの向きに描かれるか</summary>
    Vec2 AxisDirection(int axis);

    Vec2 Project(ReadOnlySpan<double> coordinates);
}
