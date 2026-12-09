namespace HypercubeViewer.Geometry;

/// <summary>
/// よく使う投影の定義集。授業の図と同じ軸の倒し方をここにまとめている。
/// </summary>
public static class ProjectionPresets
{
    /// <summary>2次元まで用：x は右、y は上</summary>
    public static IProjection Flat { get; } = new ObliqueProjection(
        new Vec2(1, 0),
        new Vec2(0, 1));

    /// <summary>
    /// 3次元以降用：y を右上に倒して空いた縦を z に譲る。同じ手で w を左上に倒す。
    /// 5次元にしたければ、ここに軸の向きを1本足す。
    /// </summary>
    public static IProjection Classroom { get; } = new ObliqueProjection(
        new Vec2(1, 0),         // x
        new Vec2(0.5, 0.34),    // y
        new Vec2(0, 1),         // z
        new Vec2(-0.36, 0.46)); // w

    /// <summary>
    /// 次元に合った投影を返す。2次元までは Flat、3次元以降は Classroom。
    /// </summary>
    /// <param name="dimension">描く図形の次元</param>
    /// <returns>使う投影</returns>
    public static IProjection For(int dimension) => dimension <= 2 ? Flat : Classroom;
}
