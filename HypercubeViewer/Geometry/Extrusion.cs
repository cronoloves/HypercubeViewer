namespace HypercubeViewer.Geometry;

/// <summary>
/// n次元立方体は「(n-1)次元立方体を最後の軸の向きに 1 ずらしてコピーし、つないだもの」。
/// 最後の軸の座標だけを amount 倍すれば、ずらしている途中の形になる。
/// </summary>
public static class Extrusion
{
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
