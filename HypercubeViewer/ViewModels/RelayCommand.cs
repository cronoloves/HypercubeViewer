using System.Windows.Input;

namespace HypercubeViewer.ViewModels;

/// <summary>
/// 処理をデリゲートで受け取る汎用の ICommand。ボタンの Command にバインドして使う。
/// </summary>
/// <param name="execute">実行する処理</param>
/// <param name="canExecute">実行できるかの判定。省略時は常に実行できる</param>
public sealed class RelayCommand(Action execute, Func<bool>? canExecute = null) : ICommand
{
    /// <summary>
    /// 実行できるかが変わった可能性があるときに発生する。
    /// WPF の CommandManager に任せ、フォーカス移動などのたびに再評価させる。
    /// </summary>
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    /// <summary>
    /// 今実行できるかを返す。false のとき、バインドしたボタンは無効表示になる。
    /// </summary>
    /// <param name="parameter">コマンドパラメーター（使わない）</param>
    /// <returns>実行できるなら true</returns>
    public bool CanExecute(object? parameter) => canExecute?.Invoke() ?? true;

    /// <summary>
    /// 処理を実行する。
    /// </summary>
    /// <param name="parameter">コマンドパラメーター（使わない）</param>
    public void Execute(object? parameter) => execute();
}
