using System.Windows.Media;

namespace HypercubeViewer.Infrastructure;

/// <summary>
/// WPF の描画タイミング（CompositionTarget.Rendering）に合わせて時を刻むフレーム時計。
/// 画面の更新ごとに1回 Tick が来るので、アニメーションが滑らかになる。
/// </summary>
public sealed class CompositionTargetClock : IFrameClock
{
    /// <summary>前のフレームの描画時刻。動かし始めは null</summary>
    private TimeSpan? _last;

    /// <summary>動いているか</summary>
    private bool _running;

    /// <inheritdoc/>
    public event EventHandler<TimeSpan>? Tick;

    /// <summary>
    /// 描画イベントの購読を始める。二重に購読しないよう、動いていれば何もしない。
    /// </summary>
    public void Start()
    {
        if (_running) return;
        _running = true;
        _last = null;
        CompositionTarget.Rendering += OnRendering;
    }

    /// <summary>
    /// 描画イベントの購読をやめる。購読し続けると CPU を使い続けるので、使い終わったら止める。
    /// </summary>
    public void Stop()
    {
        if (!_running) return;
        _running = false;
        CompositionTarget.Rendering -= OnRendering;
    }

    /// <summary>
    /// 描画のたびに呼ばれ、前のフレームからの経過時間を Tick で知らせる。
    /// 同じフレームで複数回呼ばれることがあるので、時刻が進んだときだけ知らせる。
    /// </summary>
    /// <param name="sender">送信元（使わない）</param>
    /// <param name="e">描画時刻を持つ RenderingEventArgs</param>
    private void OnRendering(object? sender, EventArgs e)
    {
        var now = ((RenderingEventArgs)e).RenderingTime;
        if (_last is { } last && now > last)
            Tick?.Invoke(this, now - last);
        _last = now;
    }
}
