namespace HypercubeViewer.Infrastructure;

/// <summary>フレームごとに経過時間を知らせる時計。テストでは手で Tick を送る偽物に差し替える</summary>
public interface IFrameClock
{
    event EventHandler<TimeSpan>? Tick;
    void Start();
    void Stop();
}
