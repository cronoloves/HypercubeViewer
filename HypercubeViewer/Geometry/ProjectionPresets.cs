namespace HypercubeViewer.Geometry;

public static class ProjectionPresets
{
    /// <summary>2次元まで：x は右、y は上</summary>
    public static IProjection Flat { get; } = new ObliqueProjection(
        new Vec2(1, 0),
        new Vec2(0, 1));

    /// <summary>
    /// 3次元以降：y を右上に倒して空いた縦を z に譲る。同じ手で w を左上に倒す。
    /// 5次元にしたければ、ここに軸の向きを1本足す。
    /// </summary>
    public static IProjection Classroom { get; } = new ObliqueProjection(
        new Vec2(1, 0),         // x
        new Vec2(0.5, 0.34),    // y
        new Vec2(0, 1),         // z
        new Vec2(-0.36, 0.46)); // w

    public static IProjection For(int dimension) => dimension <= 2 ? Flat : Classroom;
}
