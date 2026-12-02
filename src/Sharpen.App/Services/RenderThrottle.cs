namespace Sharpen.App.Services;

/// <summary>
/// Turns a burst of change notifications into one redraw. A running program can write thousands of times a
/// second; a screen that redrew for each write would freeze, so it redraws at most every 50 ms instead.
/// </summary>
public sealed class RenderThrottle(Func<Task> render)
{
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(50);

    private int _queued;

    /// <summary>Asks for a redraw. Safe to call from any thread, as often as you like.</summary>
    public void Request() => _ = RenderSoonAsync();

    private async Task RenderSoonAsync()
    {
        if (Interlocked.Exchange(ref _queued, 1) == 1)
        {
            return;
        }

        await Task.Delay(Interval);
        Interlocked.Exchange(ref _queued, 0);
        await render();
    }
}
