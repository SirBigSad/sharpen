using Microsoft.AspNetCore.Components.WebView.Maui;

namespace Sharpen.App;

/// <summary>The only native page: a full-screen web view that hosts the Blazor UI.</summary>
public sealed class MainPage : ContentPage
{
    public MainPage()
    {
        BackgroundColor = Color.FromArgb("#0E0F13");

        var webView = new BlazorWebView { HostPage = "wwwroot/index.html" };
        webView.RootComponents.Add(new RootComponent
        {
            Selector = "#app",
            ComponentType = typeof(Components.Routes),
        });

        Content = webView;
    }
}
