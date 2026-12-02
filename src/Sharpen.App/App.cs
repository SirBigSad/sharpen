using System.Diagnostics;
using Sharpen.App.Services;
using Sharpen.Core.Compilation;

namespace Sharpen.App;

public sealed class App : Application
{
    private readonly SyncCoordinator _sync;

    public App(ICSharpCompiler compiler, SyncCoordinator sync)
    {
        _sync = sync;

        // Load the compiler in the background so the first tap on Run is quick.
        _ = Task.Run(() =>
        {
            try
            {
                compiler.WarmUp();
            }
            catch (Exception exception)
            {
                Debug.WriteLine($"Compiler warm-up failed: {exception}");
            }
        });

        _ = Task.Run(sync.StartAsync);

#if WINDOWS
        // Sharpen is dark through and through; this makes the window's own parts (the caption buttons, say) match.
        UserAppTheme = AppTheme.Dark;
#endif
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new MainPage()) { Title = "Sharpen" };
#if WINDOWS
        DesktopWindow.Configure(window);
#endif

        // Pick up the other device's work on coming back, and push this one's on leaving.
        window.Resumed += (_, _) => _sync.SyncSoon();
        window.Stopped += (_, _) => _ = _sync.SyncNowAsync();
        return window;
    }
}
