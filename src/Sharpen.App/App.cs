using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Sharpen.App.Services;
using Sharpen.Core.Compilation;

namespace Sharpen.App;

public sealed class App : Application
{
    private readonly GamePlayer _player;
    private readonly SyncCoordinator? _sync;
    private readonly ReminderPlanner? _reminders;

    public App(GamePlayer player, IServiceProvider services)
    {
        _player = player;

#if WINDOWS
        // Sharpen is dark through and through; this makes the window's own parts (the caption buttons, say) match.
        UserAppTheme = AppTheme.Dark;
#endif

        // An exported game only plays its game: no compiler to warm up, and nothing to sync.
        if (player.IsPlaying)
        {
            return;
        }

        var compiler = services.GetRequiredService<ICSharpCompiler>();
        _sync = services.GetRequiredService<SyncCoordinator>();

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

        _ = Task.Run(_sync.StartAsync);

        _reminders = services.GetRequiredService<ReminderPlanner>();
        _reminders.Start();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var root = _player.IsPlaying ? typeof(Components.Player) : typeof(Components.Routes);
        var window = new Window(new MainPage(root)) { Title = _player.Title };
#if WINDOWS
        DesktopWindow.Configure(window, _player.Title, rememberBounds: !_player.IsPlaying);
#endif

        // Pick up the other device's work on coming back, and push this one's on leaving.
        if (_sync is { } sync)
        {
            window.Resumed += (_, _) => sync.SyncSoon();
            window.Stopped += (_, _) => _ = sync.SyncNowAsync();
        }

        // A new day can start while Sharpen is in the background.
        if (_reminders is { } reminders)
        {
            window.Resumed += (_, _) => reminders.Update();
        }

        return window;
    }
}
