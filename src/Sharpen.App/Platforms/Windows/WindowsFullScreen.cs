using Microsoft.UI.Windowing;
using Sharpen.App.Services;
using WinUIWindow = Microsoft.UI.Xaml.Window;

namespace Sharpen.App;

/// <summary>Fills the screen with Sharpen's window, with no title bar or taskbar, and puts it back afterwards.</summary>
internal sealed class WindowsFullScreen : IFullScreen
{
    public void Enter() => Change(AppWindowPresenterKind.FullScreen);

    public void Leave() => Change(AppWindowPresenterKind.Default);

    private static void Change(AppWindowPresenterKind kind) =>
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (Microsoft.Maui.Controls.Application.Current?.Windows.FirstOrDefault()?.Handler?.PlatformView is WinUIWindow window
                && window.AppWindow.Presenter.Kind != kind)
            {
                window.AppWindow.SetPresenter(kind);
            }
        });
}
