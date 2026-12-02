using Microsoft.Extensions.DependencyInjection;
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

        builder.Services.AddMauiBlazorWebView();
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        builder.Services.AddSharpenCore(Microsoft.Maui.Storage.FileSystem.AppDataDirectory);
        builder.Services.AddSingleton<RunCoordinator>();
        builder.Services.AddSingleton<AttemptCache>();
        builder.Services.AddSingleton<CodeAssist>();
        builder.Services.AddSingleton<AppSettings>();
        builder.Services.AddSingleton<SyncCoordinator>();

        return builder.Build();
    }
}
