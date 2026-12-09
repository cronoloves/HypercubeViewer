namespace HypercubeViewer.Geometry;

/// <summary>
/// 「前の次元の図形を、新しい軸の向きにずらしてコピーする」途中経過を作る。
/// n次元立方体は「(n-1)次元立方体を最後の軸の向きに 1 ずらしてコピーし、つないだもの」なので、
/// 最後の軸の座標だけを amount 倍すれば、ずらしている途中の形になる。
/// </summary>
public static class Extrusion
{
    /// <summary>
    /// 頂点の座標を実数に直し、最後の軸の座標だけを amount 倍して返す。
    /// </summary>
    /// <param name="vertex">頂点の座標（各成分 0 か 1）</param>
    /// <param name="amount">ずらす量。0 なら前の次元の図形と重なり、1 なら完成形</param>
    /// <returns>ずらした後の座標（新しい配列）</returns>
    public static double[] Apply(IReadOnlyList<int> vertex, double amount)
    {
        var coordinates = new double[vertex.Count];
        for (int i = 0; i < coordinates.Length; i++)
            coordinates[i] = vertex[i];

        if (coordinates.Length > 0)
            coordinates[^1] *= amount;

        return coordinates;
    }
}
