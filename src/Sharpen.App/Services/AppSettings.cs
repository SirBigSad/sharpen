using Microsoft.JSInterop;
using Microsoft.Maui.Storage;

namespace Sharpen.App.Services;

/// <summary>Small personal settings, kept in the platform's preferences store.</summary>
public sealed class AppSettings
{
    public const int MinEditorFontSize = 11;
    public const int MaxEditorFontSize = 20;
    public const int DefaultEditorFontSize = 13;

    private const string EditorFontSizeKey = "editor.fontSize";

    public int EditorFontSize
    {
        get => Math.Clamp(Preferences.Default.Get(EditorFontSizeKey, DefaultEditorFontSize), MinEditorFontSize, MaxEditorFontSize);
        set => Preferences.Default.Set(EditorFontSizeKey, Math.Clamp(value, MinEditorFontSize, MaxEditorFontSize));
    }

    /// <summary>Pushes the settings into the page's CSS. Safe to call on every layout render.</summary>
    public async ValueTask ApplyAsync(IJSRuntime js)
    {
        try
        {
            await js.InvokeVoidAsync("Sharpen.ui.setEditorFontSize", EditorFontSize);
        }
        catch (JSException)
        {
            // The script hasn't loaded yet; the CSS default applies until the next render.
        }
    }
}
