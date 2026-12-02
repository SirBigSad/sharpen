using Microsoft.JSInterop;

namespace Sharpen.App.Services;

/// <summary>The size of the console a program will show in, in characters, for Console.WindowWidth and WindowHeight.</summary>
public static class ConsoleWindow
{
    public static async Task<(int Width, int Height)> MeasureAsync(IJSRuntime js)
    {
        ArgumentNullException.ThrowIfNull(js);

        var size = await js.InvokeAsync<Size>("Sharpen.ui.consoleSize");
        return (size.Columns, size.Rows);
    }

    /// <summary>The shape editor.js returns (serialised as camelCase).</summary>
    public readonly record struct Size(int Columns, int Rows);
}
