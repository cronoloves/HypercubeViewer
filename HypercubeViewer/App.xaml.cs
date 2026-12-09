using System.Windows;
using HypercubeViewer.Infrastructure;
using HypercubeViewer.Models;
using HypercubeViewer.ViewModels;
using HypercubeViewer.Views;

namespace HypercubeViewer;

/// <summary>
/// アプリケーション本体。
/// App.xaml で StartupUri を使わず、起動時にここで画面と ViewModel を組み立てる。
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// 起動時に呼ばれる。ViewModel に必要な部品（カード定義・フレーム時計）を渡して作り、
    /// メインウィンドウの DataContext に設定して表示する。
    /// </summary>
    /// <param name="e">起動引数</param>
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 依存の組み立てはここだけ。DI コンテナを使うならここを差し替える
        var viewModel = new MainViewModel(StepCatalog.Default, new CompositionTargetClock());
        new MainWindow { DataContext = viewModel }.Show();
    }
}
