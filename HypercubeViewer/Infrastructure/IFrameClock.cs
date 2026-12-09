namespace HypercubeViewer.Infrastructure;

/// <summary>
/// フレームごとに経過時間を知らせる時計。
/// ViewModel をタイマーの実装から切り離すための窓口で、
/// テストでは手で Tick を送る偽物に差し替えられる。
/// </summary>
public interface IFrameClock
{
    /// <summary>フレームごとに発生する。引数は前のフレームからの経過時間</summary>
    event EventHandler<TimeSpan>? Tick;

    /// <summary>時計を動かし始める（動いていれば何もしない）</summary>
    void Start();

    /// <summary>時計を止める（止まっていれば何もしない）</summary>
    void Stop();
}
