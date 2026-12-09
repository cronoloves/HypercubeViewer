namespace HypercubeViewer.Geometry;

/// <summary>
/// 立方体の辺。両端の頂点番号と、辺が伸びている軸を持つ。
/// </summary>
/// <param name="From">始点の頂点番号</param>
/// <param name="To">終点の頂点番号</param>
/// <param name="Axis">辺が伸びている軸（0=x, 1=y, 2=z, 3=w）。色分けに使う</param>
public readonly record struct Edge(int From, int To, int Axis);

/// <summary>
/// 立方体の正方形の面。周回順に並んだ4頂点と、面を張る2本の軸を持つ。
/// </summary>
/// <param name="V0">1つ目の頂点番号</param>
/// <param name="V1">2つ目の頂点番号</param>
/// <param name="V2">3つ目の頂点番号</param>
/// <param name="V3">4つ目の頂点番号</param>
/// <param name="AxisA">面を張る軸の小さいほう</param>
/// <param name="AxisB">面を張る軸の大きいほう</param>
public readonly record struct Face(int V0, int V1, int V2, int V3, int AxisA, int AxisB);

/// <summary>
/// n次元の単位立方体（各辺の長さ 1、原点の角から正の向きに伸びる）。
/// 頂点番号 v の i ビット目が i 番目の座標（0 か 1）になる。
/// 例) 4次元で v = 0b1010 は (x,y,z,w) = (0,1,0,1)
/// </summary>
public sealed class Hypercube
{
    /// <summary>次元（1 なら線分、2 なら正方形、3 なら立方体、4 なら4次元立方体）</summary>
    public int Dimension { get; }

    /// <summary>頂点の座標の一覧。添字が頂点番号で、要素数は 2^n</summary>
    public IReadOnlyList<IReadOnlyList<int>> Vertices { get; }

    /// <summary>辺の一覧。要素数は n × 2^(n-1)</summary>
    public IReadOnlyList<Edge> Edges { get; }

    /// <summary>正方形の面の一覧。要素数は nC2 × 2^(n-2)</summary>
    public IReadOnlyList<Face> Faces { get; }

    /// <summary>
    /// 指定した次元の立方体を作り、頂点・辺・面を列挙する。
    /// </summary>
    /// <param name="dimension">次元（0〜8）</param>
    /// <exception cref="ArgumentOutOfRangeException">次元が範囲外のとき</exception>
    public Hypercube(int dimension)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(dimension);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(dimension, 8);

        Dimension = dimension;
        int count = 1 << dimension;                       // 頂点数 = 2^n

        Vertices = Enumerable.Range(0, count)
            .Select(v => (IReadOnlyList<int>)Enumerable.Range(0, dimension).Select(i => Bit(v, i)).ToArray())
            .ToArray();

        // 1ビットだけ違う2頂点を結ぶと辺。違うビットがその辺の軸
        var edges = new List<Edge>();
        for (int v = 0; v < count; v++)
            for (int axis = 0; axis < dimension; axis++)
                if (Bit(v, axis) == 0)
                    edges.Add(new Edge(v, v | 1 << axis, axis));
        Edges = edges;

        // 2本の軸 a, b を選び、その2ビットを 00→10→11→01 と回すと正方形
        var faces = new List<Face>();
        for (int a = 0; a < dimension; a++)
            for (int b = a + 1; b < dimension; b++)
                for (int v = 0; v < count; v++)
                    if (Bit(v, a) == 0 && Bit(v, b) == 0)
                        faces.Add(new Face(v, v | 1 << a, v | 1 << a | 1 << b, v | 1 << b, a, b));
        Faces = faces;
    }

    /// <summary>
    /// 頂点番号から、指定した軸の座標（0 か 1）を取り出す。
    /// </summary>
    /// <param name="value">頂点番号</param>
    /// <param name="axis">軸の番号</param>
    /// <returns>その軸の座標（0 か 1）</returns>
    public static int Bit(int value, int axis) => (value >> axis) & 1;
}
