using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HypercubeViewer.ViewModels;

/// <summary>
/// プロパティの変更を画面に知らせる ViewModel の共通基底。
/// CommunityToolkit.Mvvm の ObservableObject に置き換えてもよい。
/// </summary>
public abstract class ObservableObject : INotifyPropertyChanged
{
    /// <summary>プロパティの値が変わったときに発生する。バインディングが購読する</summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// フィールドに値を設定し、値が変わったときだけ変更を通知する。
    /// </summary>
    /// <typeparam name="T">プロパティの型</typeparam>
    /// <param name="field">値を持つフィールド</param>
    /// <param name="value">新しい値</param>
    /// <param name="propertyName">プロパティ名（呼び出し元の名前が自動で入る）</param>
    /// <returns>値が変わったら true</returns>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    /// <summary>
    /// 指定したプロパティが変わったことを通知する。計算で求めるプロパティの通知にも使う。
    /// </summary>
    /// <param name="propertyName">プロパティ名（省略時は呼び出し元の名前）</param>
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
