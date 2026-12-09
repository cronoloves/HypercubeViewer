using HypercubeViewer.Geometry;

namespace HypercubeViewer.Scene;

/// <summary>線の種類</summary>
public enum LineKind
{
    /// <summary>原点から伸びる軸の補助線（点線）</summary>
    AxisGuide,

    /// <summary>立方体の辺（太い実線）</summary>
    Edge,
}

/// <summary>ラベルの種類</summary>
public enum LabelKind
{
    /// <summary>軸の名前（x, y, z, w）</summary>
    AxisName,

    /// <summary>頂点の座標 (1,0) など</summary>
    Coordinate,
}

/// <summary>
/// 場面に描く線分。
/// </summary>
/// <param name="From">始点（数学座標）</param>
/// <param name="To">終点（数学座標）</param>
/// <param name="Axis">色分けに使う軸番号。-1 は軸に属さない（墨色）</param>
/// <param name="Kind">線の種類</param>
public readonly record struct SceneLine(Vec2 From, Vec2 To, int Axis, LineKind Kind);

/// <summary>
/// 場面に描く塗りつぶしの多角形（立方体の面）。
/// </summary>
/// <param name="Points">頂点（数学座標、周回順）</param>
/// <param name="Axis">塗る色の軸番号。-1 は墨色</param>
/// <param name="Opacity">塗りの不透明度（0〜1）</param>
public readonly record struct ScenePolygon(IReadOnlyList<Vec2> Points, int Axis, double Opacity);

/// <summary>
/// 場面に描く文字。
/// </summary>
/// <param name="Anchor">文字を置く基準点（数学座標）</param>
/// <param name="Text">表示する文字列</param>
/// <param name="Axis">文字色の軸番号。-1 は墨色</param>
/// <param name="Kind">ラベルの種類（置く位置のずらし方が変わる）</param>
public readonly record struct SceneLabel(Vec2 Anchor, string Text, int Axis, LabelKind Kind);

/// <summary>
/// 1枚の図に描くものの一覧。まだ画面座標ではなく数学座標のまま持つ。
/// 描画順は Polygons → Lines → Vertices → Labels。
/// </summary>
/// <param name="Polygons">面（いちばん下に描く）</param>
/// <param name="Lines">軸の補助線と辺</param>
/// <param name="Vertices">頂点の点</param>
/// <param name="Labels">軸名と座標の文字（いちばん上に描く）</param>
/// <param name="Extent">表示範囲。スライダーを動かしても図が伸び縮みしないよう、完成形で決める</param>
public sealed record SceneModel(
    IReadOnlyList<ScenePolygon> Polygons,
    IReadOnlyList<SceneLine> Lines,
    IReadOnlyList<Vec2> Vertices,
    IReadOnlyList<SceneLabel> Labels,
    Rect2 Extent);
