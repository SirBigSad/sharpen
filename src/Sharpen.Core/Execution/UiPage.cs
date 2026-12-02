using System.Text.Json;

namespace Sharpen.Core.Execution;

/// <summary>
/// A page a program is showing with Sharpen UI (<c>using Sharpen.UI;</c>), as the screen draws it: the app's title,
/// the header every page shares, and the page itself. A new version is shown after every press.
/// </summary>
public sealed record UiPage(int Version, string Title, string Name, IReadOnlyList<UiElement> Header, IReadOnlyList<UiElement> Body)
{
    /// <summary>Reads a page as the program sends it (see Sharpen.Core.Compilation.PagesSource).</summary>
    public static UiPage Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        var page = document.RootElement;
        return new UiPage(
            page.GetProperty("version").GetInt32(),
            page.GetProperty("title").GetString() ?? string.Empty,
            page.GetProperty("page").GetString() ?? string.Empty,
            Elements(page.GetProperty("header")),
            Elements(page.GetProperty("body")));
    }

    private static List<UiElement> Elements(JsonElement array) => array.EnumerateArray().Select(Element).ToList();

    private static UiElement Element(JsonElement element)
    {
        var text = element.GetProperty("text").GetString() ?? string.Empty;
        var color = Color(element);
        var tip = Tip(element);

        return element.GetProperty("kind").GetString() switch
        {
            "Title" => new UiText(UiTextStyle.Title, text, color),
            "Heading" => new UiText(UiTextStyle.Heading, text, color),
            "Text" => new UiText(UiTextStyle.Body, text, color, tip),
            "Paragraph" => new UiParagraph(element.GetProperty("phrases").EnumerateArray().Select(Phrase).ToList()),
            "Bar" => new UiBar(text, element.GetProperty("value").GetInt32(), element.GetProperty("max").GetInt32(), color ?? ConsoleColor.Green),
            "Button" => new UiButton(element.GetProperty("id").GetInt32(), text, element.GetProperty("enabled").GetBoolean(), tip),
            "TextBox" => new UiTextBox(element.GetProperty("id").GetInt32(), text, element.GetProperty("value").GetString() ?? string.Empty),
            "Table" => new UiTable(Strings(element.GetProperty("headers")), element.GetProperty("rows").EnumerateArray().Select(Strings).ToList()),
            "Row" => new UiRow(Elements(element.GetProperty("children"))),
            "Panel" => new UiPanel(text, Elements(element.GetProperty("children"))),
            "Log" => new UiLog(Strings(element.GetProperty("lines"))),
            "Divider" => new UiDivider(),
            var kind => throw new JsonException($"Unknown page element: {kind}."),
        };
    }

    private static UiPhrase Phrase(JsonElement phrase) =>
        new(phrase.GetProperty("text").GetString() ?? string.Empty, Color(phrase), Tip(phrase));

    private static ConsoleColor? Color(JsonElement element) =>
        element.TryGetProperty("color", out var named) && Enum.TryParse<ConsoleColor>(named.GetString(), out var color) ? color : null;

    private static string? Tip(JsonElement element) =>
        element.TryGetProperty("tip", out var tip) ? tip.GetString() : null;

    private static List<string> Strings(JsonElement array) =>
        array.EnumerateArray().Select(value => value.GetString() ?? string.Empty).ToList();
}

/// <summary>One thing on a page.</summary>
public abstract record UiElement;

public enum UiTextStyle
{
    Title,
    Heading,
    Body,
}

/// <summary>A title, heading or paragraph, in the program's colour if it chose one, with a tip that explains it.</summary>
public sealed record UiText(UiTextStyle Style, string Text, ConsoleColor? Color, string? Tip = null) : UiElement;

/// <summary>A paragraph of pieces, each with its own colour and tip.</summary>
public sealed record UiParagraph(IReadOnlyList<UiPhrase> Phrases) : UiElement;

/// <summary>A piece of a paragraph. Hovering over it, or tapping it, shows its tip.</summary>
public sealed record UiPhrase(string Text, ConsoleColor? Color, string? Tip);

/// <summary>A bar filled to show <see cref="Value"/> out of <see cref="Max"/>, such as health.</summary>
public sealed record UiBar(string Label, int Value, int Max, ConsoleColor Color) : UiElement
{
    /// <summary>How full the bar is, from 0 to 1.</summary>
    public double Fraction => Math.Clamp((double)Value / Max, 0, 1);
}

/// <summary>A button. Its id is how the press reaches the program; its tip says what it does or why it's off.</summary>
public sealed record UiButton(int Id, string Label, bool Enabled, string? Tip = null) : UiElement;

/// <summary>A box to type into, showing its current value.</summary>
public sealed record UiTextBox(int Id, string Label, string Value) : UiElement;

public sealed record UiTable(IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<string>> Rows) : UiElement;

/// <summary>Things side by side.</summary>
public sealed record UiRow(IReadOnlyList<UiElement> Children) : UiElement;

/// <summary>A boxed part of the page with a title.</summary>
public sealed record UiPanel(string Title, IReadOnlyList<UiElement> Children) : UiElement;

/// <summary>The last few lines of a log, newest last.</summary>
public sealed record UiLog(IReadOnlyList<string> Lines) : UiElement;

public sealed record UiDivider : UiElement;
