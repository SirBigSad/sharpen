using Microsoft.Web.WebView2.Core;

namespace Sharpen.App;

/// <summary>
/// Makes the web view that hosts Sharpen's screens behave like part of an app rather than a browser tab: no
/// reloading or printing the page from the keyboard, no zooming, no link address popping up in the corner, and a
/// right-click menu that only offers editing (cut, copy, paste and the like).
/// </summary>
internal static class DesktopWebView
{
    private static readonly HashSet<string> EditingCommands =
        new(["undo", "redo", "cut", "copy", "paste", "pasteAndMatchStyle", "selectAll"], StringComparer.OrdinalIgnoreCase);

    public static void Configure(CoreWebView2 webView)
    {
        ArgumentNullException.ThrowIfNull(webView);

        var settings = webView.Settings;
        settings.AreBrowserAcceleratorKeysEnabled = false;
        settings.IsStatusBarEnabled = false;
        settings.IsZoomControlEnabled = false;
        settings.IsPinchZoomEnabled = false;
        settings.IsSwipeNavigationEnabled = false;
        webView.ContextMenuRequested += OnContextMenuRequested;
    }

    private static void OnContextMenuRequested(CoreWebView2 sender, CoreWebView2ContextMenuRequestedEventArgs args)
    {
        var items = args.MenuItems;
        for (var i = items.Count - 1; i >= 0; i--)
        {
            if (!EditingCommands.Contains(items[i].Name))
            {
                items.RemoveAt(i);
            }
        }

        // Nothing to edit here (a button, say): no menu at all, as in any other app.
        args.Handled = items.Count == 0;
    }
}
