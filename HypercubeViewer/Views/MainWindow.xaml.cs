using System.Windows;

namespace HypercubeViewer.Views;

/// <summary>
/// メインウィンドウ。表示は XAML、状態と操作は MainViewModel が受け持つので、
/// コードビハインドは画面の初期化だけ。
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// XAML で定義した画面部品を読み込む。DataContext は App.OnStartup で設定する。
    /// </summary>
    public MainWindow() => InitializeComponent();
}
