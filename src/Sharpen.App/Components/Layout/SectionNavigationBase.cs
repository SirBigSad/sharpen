using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace Sharpen.App.Components.Layout;

/// <summary>The app's top-level areas, as the tab bar and the side bar show them.</summary>
public enum AppSection
{
    Home,
    Code,
    Learn,
    Settings,
}

/// <summary>
/// The shared half of the tab bar (phones) and the side bar (desktop): which section the current page belongs
/// to, kept up to date as the learner moves around.
/// </summary>
public abstract class SectionNavigationBase : ComponentBase, IAsyncDisposable
{
    [Inject] protected NavigationManager Navigation { get; set; } = default!;

    protected AppSection Active => SectionOf(Navigation.ToBaseRelativePath(Navigation.Uri));

    protected string? ActiveClass(AppSection section) => section == Active ? "active" : null;

    protected string? AriaCurrent(AppSection section) => section == Active ? "page" : null;

    protected override void OnInitialized() => Navigation.LocationChanged += OnLocationChanged;

    public async ValueTask DisposeAsync()
    {
        Navigation.LocationChanged -= OnLocationChanged;
        await DisposeAsyncCore();
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases what a derived navigation component holds.</summary>
    protected virtual ValueTask DisposeAsyncCore() => ValueTask.CompletedTask;

    private static AppSection SectionOf(string relativePath) => relativePath.Split('/', '?', '#')[0] switch
    {
        "code" or "editor" or "run" => AppSection.Code,
        "learn" or "lesson" => AppSection.Learn,
        "settings" => AppSection.Settings,
        _ => AppSection.Home,
    };

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e) => InvokeAsync(StateHasChanged);
}
