using Microsoft.AspNetCore.Components.WebView.Maui;

namespace Sharpen.App;

/// <summary>The only native page: a full-screen web view that hosts the Blazor UI.</summary>
public sealed class MainPage : ContentPage
{
    /// <param name="rootComponent">What the page shows: Sharpen itself, or an exported game.</param>
    public MainPage(Type rootComponent)
    {
        BackgroundColor = Color.FromArgb("#0E0F13");

        var webView = new BlazorWebView { HostPage = "wwwroot/index.html" };
        webView.RootComponents.Add(new RootComponent
        {
            Selector = "#app",
            ComponentType = rootComponent,
        });

#if ANDROID
        // The page draws edge to edge (the CSS handles the status bar), so the keyboard slides over it.
        // KeyboardInsets reports how far, and the page lifts its content, code keys included, above it.
        webView.HandlerChanged += (_, _) =>
        {
            if (webView.Handler?.PlatformView is global::Android.Webkit.WebView platformView)
            {
                KeyboardInsets.Attach(platformView);
                BackButton.Attach(platformView);
            }
        };
#endif

#if WINDOWS
        webView.BlazorWebViewInitialized += (_, e) =>
        {
            if (e.WebView.CoreWebView2 is { } coreWebView)
            {
                DesktopWebView.Configure(coreWebView);
            }
        };
#endif

        Content = webView;
    }
}
