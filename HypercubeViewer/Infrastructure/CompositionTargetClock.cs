using System.Windows.Media;

namespace HypercubeViewer.Infrastructure;

public sealed class CompositionTargetClock : IFrameClock
{
    private TimeSpan? _last;
    private bool _running;

    public event EventHandler<TimeSpan>? Tick;

    public void Start()
    {
        if (_running) return;
        _running = true;
        _last = null;
        CompositionTarget.Rendering += OnRendering;
    }

    public void Stop()
    {
        if (!_running) return;
        _running = false;
        CompositionTarget.Rendering -= OnRendering;
    }

    private void OnRendering(object? sender, EventArgs e)
    {
        var now = ((RenderingEventArgs)e).RenderingTime;
        if (_last is { } last && now > last)
            Tick?.Invoke(this, now - last);
        _last = now;
    }
}
