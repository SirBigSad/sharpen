using AndroidX.Core.View;
using Sharpen.App.Services;

namespace Sharpen.App;

/// <summary>Hides Android's status and navigation bars; a swipe from the edge shows them for a moment.</summary>
internal sealed class AndroidFullScreen : IFullScreen
{
    public void Enter() => Change(bars =>
    {
        bars.SystemBarsBehavior = WindowInsetsControllerCompat.BehaviorShowTransientBarsBySwipe;
        bars.Hide(WindowInsetsCompat.Type.SystemBars());
    });

    public void Leave() => Change(bars => bars.Show(WindowInsetsCompat.Type.SystemBars()));

    private static void Change(Action<WindowInsetsControllerCompat> change) =>
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (Platform.CurrentActivity?.Window is { } window)
            {
                change(WindowCompat.GetInsetsController(window, window.DecorView));
            }
        });
}
