using System.Globalization;
using HypercubeViewer.Geometry;

namespace HypercubeViewer.Scene;

/// <summary>
/// 立方体・投影・ずらす量から、1枚の図に描くもの（SceneModel）を組み立てる。
/// WPF に依存しないので、描画結果をテストで確かめられる。
/// </summary>
public sealed class HypercubeSceneBuilder
{
    /// <summary>軸の補助線の長さ（立方体の辺の何倍か）</summary>
    private const double AxisGuideLength = 1.3;

    /// <summary>軸の名前。添字が軸の番号</summary>
    private static readonly string[] AxisNames = ["x", "y", "z", "w", "v", "u"];

    /// <summary>
    /// 1枚の図に描くものを組み立てる。
    /// </summary>
    /// <param name="cube">描く立方体</param>
    /// <param name="projection">平面への投影方法</param>
    /// <param name="shift">新しい軸の向きにずらす量（0〜1）</param>
    /// <param name="withCoordinates">頂点に座標の文字を付けるか</param>
    /// <returns>描くものの一覧</returns>
    public SceneModel Build(Hypercube cube, IProjection projection, double shift, bool withCoordinates)
    {
        int newestAxis = cube.Dimension - 1;

        // 頂点をずらしてから平面に投影する
        Vec2 ProjectAt(IReadOnlyList<int> vertex, double amount) =>
            projection.Project(Extrusion.Apply(vertex, amount));

        var points = cube.Vertices.Select(v => ProjectAt(v, shift)).ToArray();

        // 面：新しい軸を含む面（ずらしてできた面）は新しい軸の色で塗る
        var polygons = cube.Faces
            .Select(f => new ScenePolygon(
                [points[f.V0], points[f.V1], points[f.V2], points[f.V3]],
                f.AxisA == newestAxis || f.AxisB == newestAxis ? newestAxis : -1,
                FaceOpacity(cube.Dimension)))
            .ToList();

        var lines = new List<SceneLine>();
        var labels = new List<SceneLabel>();

        // 軸の補助線（点線）を先に描き、辺をその上に重ねる
        for (int axis = 0; axis < cube.Dimension; axis++)
        {
            var tip = projection.AxisDirection(axis) * AxisGuideLength;
            lines.Add(new SceneLine(Vec2.Zero, tip, axis, LineKind.AxisGuide));
            labels.Add(new SceneLabel(tip, AxisNames[axis], axis, LabelKind.AxisName));
        }
        lines.AddRange(cube.Edges.Select(e => new SceneLine(points[e.From], points[e.To], e.Axis, LineKind.Edge)));

        if (withCoordinates)
        {
            for (int i = 0; i < points.Length; i++)
                labels.Add(new SceneLabel(points[i], FormatCoordinate(cube.Vertices[i], shift), -1, LabelKind.Coordinate));
        }

        // 表示範囲は完成形（ずらす量 1）と軸の補助線、原点から決める
        var extent = Rect2.FromPoints(
            cube.Vertices.Select(v => ProjectAt(v, 1.0))
                .Concat(lines.Where(l => l.Kind == LineKind.AxisGuide).Select(l => l.To))
                .Append(Vec2.Zero));

        return new SceneModel(polygons, lines, points, labels, extent);
    }

    /// <summary>
    /// 面の塗りの濃さを次元に応じて決める。次元が上がるほど面が重なるので薄くする。
    /// </summary>
    /// <param name="dimension">立方体の次元</param>
    /// <returns>不透明度（0〜1）</returns>
    private static double FaceOpacity(int dimension) => dimension switch
    {
        2 => 0.16,
        3 => 0.09,
        _ => 0.05,   // 4次元は面が24枚重なるので薄く
    };

    /// <summary>
    /// 頂点の座標を (1,0) のような文字列にする。1次元でも平面上の点として2成分で書く。
    /// </summary>
    /// <param name="vertex">頂点の座標（各成分 0 か 1）</param>
    /// <param name="shift">ずらす量（最後の成分に掛かる）</param>
    /// <returns>座標の表示用文字列</returns>
    private static string FormatCoordinate(IReadOnlyList<int> vertex, double shift)
    {
        var values = Extrusion.Apply(vertex, shift).ToList();
        while (values.Count < 2) values.Add(0);
        return "(" + string.Join(",", values.Select(v => v.ToString("0.#", CultureInfo.InvariantCulture))) + ")";
    }
}
