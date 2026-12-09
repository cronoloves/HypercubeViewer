using System.Globalization;
using HypercubeViewer.Geometry;

namespace HypercubeViewer.Scene;

public sealed class HypercubeSceneBuilder
{
    private const double AxisGuideLength = 1.3;
    private static readonly string[] AxisNames = ["x", "y", "z", "w", "v", "u"];

    public SceneModel Build(Hypercube cube, IProjection projection, double shift, bool withCoordinates)
    {
        int newestAxis = cube.Dimension - 1;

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

        var extent = Rect2.FromPoints(
            cube.Vertices.Select(v => ProjectAt(v, 1.0))
                .Concat(lines.Where(l => l.Kind == LineKind.AxisGuide).Select(l => l.To))
                .Append(Vec2.Zero));

        return new SceneModel(polygons, lines, points, labels, extent);
    }

    private static double FaceOpacity(int dimension) => dimension switch
    {
        2 => 0.16,
        3 => 0.09,
        _ => 0.05,   // 4次元は面が24枚重なるので薄く
    };

    /// <summary>(1,0) のように表示。1次元でも平面上の点として2成分で書く</summary>
    private static string FormatCoordinate(IReadOnlyList<int> vertex, double shift)
    {
        var values = Extrusion.Apply(vertex, shift).ToList();
        while (values.Count < 2) values.Add(0);
        return "(" + string.Join(",", values.Select(v => v.ToString("0.#", CultureInfo.InvariantCulture))) + ")";
    }
}
