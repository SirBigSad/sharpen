using Microsoft.JSInterop;
using Microsoft.Maui.Storage;

namespace Sharpen.App.Services;

/// <summary>Small personal settings, kept in the platform's preferences store.</summary>
public sealed class AppSettings
{
    public const int MinTextSize = 80;
    public const int MaxTextSize = 150;
    public const int DefaultTextSize = 100;
    public const int TextSizeStep = 10;

    public const int MinEditorFontSize = 11;
    public const int MaxEditorFontSize = 20;
    public const int DefaultEditorFontSize = 13;

    private const string TextSizeKey = "app.textSize";
    private const string EditorFontSizeKey = "editor.fontSize";

    /// <summary>The size of all the app's text, code included, as a percentage of the normal size.</summary>
    public int TextSize
    {
        get => Math.Clamp(Preferences.Default.Get(TextSizeKey, DefaultTextSize), MinTextSize, MaxTextSize);
        set => Preferences.Default.Set(TextSizeKey, Math.Clamp(value, MinTextSize, MaxTextSize));
    }

    /// <summary>The code editor's text size in pixels at the normal <see cref="TextSize"/>.</summary>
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
            await js.InvokeVoidAsync("Sharpen.ui.setTextSizes", TextSize, EditorFontSize);
        }
        catch (JSException)
        {
            // The script hasn't loaded yet; the CSS default applies until the next render.
        }
    }
}
