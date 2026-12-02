using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.UI.Windowing;
using Windows.Graphics;
using WinUIWindow = Microsoft.UI.Xaml.Window;

namespace Sharpen.App;

/// <summary>
/// The Windows window: a title bar in Sharpen's own colours, a comfortable size in the middle of the screen the
/// first time it opens, and after that the size and place it had when it was last closed. An exported game's window
/// always opens at the comfortable size, so it never takes Sharpen's place on the screen.
/// </summary>
internal static class DesktopWindow
{
    private const double DefaultWidth = 1280;
    private const double DefaultHeight = 820;
    private const double SmallestWidth = 760;
    private const double SmallestHeight = 520;
    private const string BoundsKey = "window.bounds";

    public static void Configure(Window window, string title, bool rememberBounds)
    {
        ArgumentNullException.ThrowIfNull(window);

        window.MinimumWidth = SmallestWidth;
        window.MinimumHeight = SmallestHeight;
        window.TitleBar = new TitleBar
        {
            Title = title,
            BackgroundColor = Color.FromArgb("#111217"),
            ForegroundColor = Color.FromArgb("#9AA0AE"),
            HeightRequest = 32,
        };

        var bounds = (rememberBounds ? SavedBounds() : null) ?? DefaultBounds();
        window.X = bounds.X;
        window.Y = bounds.Y;
        window.Width = bounds.Width;
        window.Height = bounds.Height;
        if (rememberBounds)
        {
            window.Destroying += (_, _) => RememberBounds(window);
        }
    }

    /// <summary>Minimise, maximise and close, in Sharpen's colours rather than the system's.</summary>
    public static void StyleCaptionButtons(WinUIWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);

        var titleBar = window.AppWindow.TitleBar;
        titleBar.ButtonBackgroundColor = Microsoft.UI.Colors.Transparent;
        titleBar.ButtonInactiveBackgroundColor = Microsoft.UI.Colors.Transparent;
        titleBar.ButtonForegroundColor = Rgb(0xE8, 0xEA, 0xF0);
        titleBar.ButtonInactiveForegroundColor = Rgb(0x7C, 0x84, 0x94);
        titleBar.ButtonHoverBackgroundColor = Rgb(0x23, 0x26, 0x2F);
        titleBar.ButtonHoverForegroundColor = Rgb(0xE8, 0xEA, 0xF0);
        titleBar.ButtonPressedBackgroundColor = Rgb(0x2A, 0x2E, 0x3A);
        titleBar.ButtonPressedForegroundColor = Rgb(0xE8, 0xEA, 0xF0);
    }

    private static global::Windows.UI.Color Rgb(byte red, byte green, byte blue) =>
        Microsoft.UI.ColorHelper.FromArgb(255, red, green, blue);

    /// <summary>A comfortable size that still fits a small laptop screen, centred on the main screen.</summary>
    private static Rect DefaultBounds()
    {
        var scale = Scale();
        var area = DisplayArea.Primary.WorkArea;
        var screen = new Rect(area.X / scale, area.Y / scale, area.Width / scale, area.Height / scale);
        var width = Math.Max(SmallestWidth, Math.Min(DefaultWidth, screen.Width * 0.9));
        var height = Math.Max(SmallestHeight, Math.Min(DefaultHeight, screen.Height * 0.9));
        return new Rect(screen.X + (screen.Width - width) / 2, screen.Y + (screen.Height - height) / 2, width, height);
    }

    /// <summary>Where the window was last time, as long as that's still on a screen: a second monitor may have gone.</summary>
    private static Rect? SavedBounds()
    {
        var parts = Preferences.Default.Get(BoundsKey, string.Empty).Split(',');
        if (parts.Length != 4)
        {
            return null;
        }

        var values = new double[4];
        for (var i = 0; i < values.Length; i++)
        {
            if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out values[i]))
            {
                return null;
            }
        }

        var bounds = new Rect(values[0], values[1], values[2], values[3]);
        if (bounds.Width < SmallestWidth || bounds.Height < SmallestHeight)
        {
            return null;
        }

        var scale = Scale();
        var pixels = new RectInt32((int)(bounds.X * scale), (int)(bounds.Y * scale), (int)(bounds.Width * scale), (int)(bounds.Height * scale));
        return DisplayArea.GetFromRect(pixels, DisplayAreaFallback.None) is null ? null : bounds;
    }

    private static void RememberBounds(Window window)
    {
        // A maximised or minimised window's size isn't the one to come back to; keep the last normal one.
        if (window.Handler?.PlatformView is WinUIWindow { AppWindow.Presenter: OverlappedPresenter { State: not OverlappedPresenterState.Restored } })
        {
            return;
        }

        var bounds = string.Join(',', new[] { window.X, window.Y, window.Width, window.Height }
            .Select(value => Math.Round(value).ToString(CultureInfo.InvariantCulture)));
        Preferences.Default.Set(BoundsKey, bounds);
    }

    /// <summary>Screen pixels per device-independent unit: 1.5 at 150% scaling, say.</summary>
    private static double Scale()
    {
        var dpi = GetDpiForSystem();
        return dpi > 0 ? dpi / 96.0 : 1;
    }

    [DllImport("user32.dll")]
    private static extern uint GetDpiForSystem();
}
