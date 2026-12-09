using System.Windows;
using HypercubeViewer.Infrastructure;
using HypercubeViewer.Models;
using HypercubeViewer.ViewModels;
using HypercubeViewer.Views;

namespace HypercubeViewer;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // 依存の組み立てはここだけ。DI コンテナを使うならここを差し替える
        var viewModel = new MainViewModel(StepCatalog.Default, new CompositionTargetClock());
        new MainWindow { DataContext = viewModel }.Show();
    }
}
