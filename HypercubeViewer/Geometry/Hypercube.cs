namespace HypercubeViewer.Geometry;

/// <summary>辺：両端の頂点番号と、辺が伸びている軸（0=x, 1=y, 2=z, 3=w）</summary>
public readonly record struct Edge(int From, int To, int Axis);

/// <summary>正方形の面：周回順の4頂点と、面を張る2本の軸</summary>
public readonly record struct Face(int V0, int V1, int V2, int V3, int AxisA, int AxisB);

/// <summary>
/// n次元の単位立方体。頂点番号 v の i ビット目が i 番目の座標（0 か 1）になる。
/// 例) 4次元で v = 0b1010 は (x,y,z,w) = (0,1,0,1)
/// </summary>
public sealed class Hypercube
{
    public int Dimension { get; }
    public IReadOnlyList<IReadOnlyList<int>> Vertices { get; }
    public IReadOnlyList<Edge> Edges { get; }
    public IReadOnlyList<Face> Faces { get; }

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

    public static int Bit(int value, int axis) => (value >> axis) & 1;
}
