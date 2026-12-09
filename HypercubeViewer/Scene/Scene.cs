using HypercubeViewer.Geometry;

namespace HypercubeViewer.Scene;

public enum LineKind { AxisGuide, Edge }
public enum LabelKind { AxisName, Coordinate }

/// <summary>Axis は色分けに使う軸番号。-1 は軸に属さない（墨色）</summary>
public readonly record struct SceneLine(Vec2 From, Vec2 To, int Axis, LineKind Kind);
public readonly record struct ScenePolygon(IReadOnlyList<Vec2> Points, int Axis, double Opacity);
public readonly record struct SceneLabel(Vec2 Anchor, string Text, int Axis, LabelKind Kind);

/// <summary>
/// 1枚の図に描くもの。描画順は Polygons → Lines → Vertices → Labels。
/// Extent は表示範囲（スライダーを動かしても図が伸び縮みしないよう、完成形で決める）
/// </summary>
public sealed record SceneModel(
    IReadOnlyList<ScenePolygon> Polygons,
    IReadOnlyList<SceneLine> Lines,
    IReadOnlyList<Vec2> Vertices,
    IReadOnlyList<SceneLabel> Labels,
    Rect2 Extent);
