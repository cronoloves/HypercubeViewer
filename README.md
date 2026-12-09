# HypercubeViewer

点 → 線分 → 正方形 → 立方体 → 4次元立方体と、次元をひとつずつ増やす作図を、
4枚のカードそれぞれの「ずらす量」スライダーで動かして見る WPF アプリです。

n次元立方体は「(n-1)次元立方体を新しい軸の向きに 1 ずらしてコピーし、対応する点を結んだもの」。
スライダーはその「ずらす量」（0〜1）を動かします。

## 動かし方

- Windows + .NET 10 SDK（Visual Studio 2026 なら同梱）
- `HypercubeViewer.sln` を開いて実行

## 構成（MVVM）

| フォルダ | 役割 |
|---|---|
| `Geometry/` | n次元立方体（頂点・辺・面をビット演算で列挙）と斜投影。WPF に依存しない |
| `Scene/` | 立方体＋投影＋ずらす量から、描くもの（面・辺・頂点・ラベル）を数学座標で並べる |
| `Rendering/` | `HypercubeView`（依存関係プロパティ `Dimension` / `Shift` を持つ描画コントロール）と色・ペン |
| `ViewModels/` | `StepViewModel`（カード1枚の状態）、`MainViewModel`（一覧と「順に伸ばす」アニメーション） |
| `Models/` | 4枚のカードの定義 `StepCatalog` |
| `Infrastructure/` | アニメーション用のフレーム時計 `IFrameClock` |
| `Views/` | `MainWindow` とカードの `DataTemplate`。コードビハインドは `InitializeComponent` のみ |

軸の色は x 赤・y 緑・z 青・w 紫。3次元以降は y を右上、w を左上に倒した斜投影で描きます。

5次元のカードを足すには、`StepCatalog` に1行、`ProjectionPresets.Classroom` に軸の向きを1本足します。

## 注意

コードの形を示す見本として書いたもので、まだビルド確認をしていません。
初回ビルドで小さなエラーが出たら、その場で直してください。
