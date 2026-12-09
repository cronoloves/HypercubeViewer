namespace HypercubeViewer.Models;

public sealed record StepDefinition(int Dimension, string Title, string Description, bool ShowCoordinates);

public static class StepCatalog
{
    public static IReadOnlyList<StepDefinition> Default { get; } =
    [
        new(1, "点 → 線分",
            "原点の点を x の向きにずらすと、(0,0) から (1,0) への線分になる。", ShowCoordinates: true),
        new(2, "線分 → 正方形",
            "線分を y の向きにずらすと (0,1) と (1,1) が加わり、中を塗れば正方形。", ShowCoordinates: true),
        new(3, "正方形 → 立方体",
            "y を右上に倒し、空いた縦を z に譲る。正方形を z の向きにずらす。", ShowCoordinates: false),
        new(4, "立方体 → 4次元立方体",
            "同じ手で w を左上に倒し、立方体を w の向きにずらす。紫の8本が新しい辺。", ShowCoordinates: false),
    ];
}
