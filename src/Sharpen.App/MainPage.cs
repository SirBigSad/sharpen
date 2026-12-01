using Microsoft.AspNetCore.Components.WebView.Maui;

namespace Sharpen.App;

/// <summary>The only native page: a full-screen web view that hosts the Blazor UI.</summary>
public sealed class MainPage : ContentPage
{
    public MainPage()
    {
        BackgroundColor = Color.FromArgb("#0E0F13");

        // .NET 10 pages draw edge to edge by default, so the keyboard covered the bottom of the app.
        // "All" keeps the page clear of the system bars and the keyboard: when the keyboard opens the
        // web view shrinks, and the code keys ride on top of it.
        SafeAreaEdges = new SafeAreaEdges(SafeAreaRegions.All);

        var webView = new BlazorWebView { HostPage = "wwwroot/index.html" };
        webView.RootComponents.Add(new RootComponent
        {
            Selector = "#app",
            ComponentType = typeof(Components.Routes),
        });

        Content = webView;
    }
}
