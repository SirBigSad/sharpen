using Microsoft.Extensions.DependencyInjection;
#if WINDOWS
using Microsoft.Maui.LifecycleEvents;
#endif
using Sharpen.App.Services;
using Sharpen.Core;

namespace Sharpen.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        CrashReporter.Install(Microsoft.Maui.Storage.FileSystem.AppDataDirectory);

        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
#if WINDOWS
        builder.ConfigureLifecycleEvents(events =>
            events.AddWindows(windows => windows.OnWindowCreated(DesktopWindow.StyleCaptionButtons)));
#endif

        builder.Services.AddMauiBlazorWebView();
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        builder.Services.AddSharpenCore(Microsoft.Maui.Storage.FileSystem.AppDataDirectory);
        builder.Services.AddSingleton<BreakpointStore>();
        builder.Services.AddSingleton<WatchStore>();
        builder.Services.AddSingleton<Haptics>();
        builder.Services.AddSingleton<Toasts>();
        builder.Services.AddSingleton<Tips>();
        builder.Services.AddSingleton<EditorMemory>();
        builder.Services.AddSingleton<RunCoordinator>();
        builder.Services.AddSingleton<AttemptCache>();
        builder.Services.AddSingleton<CodeAssist>();
        builder.Services.AddSingleton<AppSettings>();
        builder.Services.AddSingleton<SyncCoordinator>();
        builder.Services.AddSingleton<GameExports>();
        builder.Services.AddSingleton(new GamePlayer(AppContext.BaseDirectory));
#if ANDROID
        builder.Services.AddSingleton<IReminderScheduler, AndroidReminders>();
        builder.Services.AddSingleton<IFullScreen, AndroidFullScreen>();
#else
        builder.Services.AddSingleton<IReminderScheduler, NoReminders>();
        builder.Services.AddSingleton<IFullScreen, WindowsFullScreen>();
#endif
        builder.Services.AddSingleton<ReminderPlanner>();

        return builder.Build();
    }
}
