using System.Text.Json;

namespace Sharpen.Core.Execution;

/// <summary>
/// A page a program is showing with Sharpen UI (<c>using Sharpen.UI;</c>), or a Sharpen Engine game's canvases, as the
/// screen draws it: the app's title, the header every page shares, and the page itself. A new version is shown after
/// every press, and each time a game's canvases change.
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
            "TextBox" => new UiTextBox(
                element.GetProperty("id").GetInt32(),
                text,
                element.GetProperty("value").GetString() ?? string.Empty,
                element.GetProperty("enabled").GetBoolean()),
            "Table" => new UiTable(Strings(element.GetProperty("headers")), element.GetProperty("rows").EnumerateArray().Select(Strings).ToList()),
            "Row" => new UiRow(Elements(element.GetProperty("children"))),
            "Panel" => new UiPanel(text, Elements(element.GetProperty("children"))),
            "Log" => new UiLog(Strings(element.GetProperty("lines"))),
            "Divider" => new UiDivider(),
            "Breadcrumbs" => new UiBreadcrumbs(Strings(element.GetProperty("steps"))),
            "Column" => new UiColumn(element.GetProperty("width").GetInt32(), Elements(element.GetProperty("children"))),
            "Scroll" => new UiScroll(
                element.GetProperty("moves").GetInt32(),
                element.GetProperty("position").GetDouble(),
                Elements(element.GetProperty("children"))),
            "Tabs" => new UiTabs(
                element.GetProperty("side").GetBoolean(),
                element.GetProperty("tabs").EnumerateArray().Select(Tab).ToList(),
                Elements(element.GetProperty("children"))),
            "Drawing" => new UiDrawing(
                text,
                element.GetProperty("width").GetDouble(),
                element.GetProperty("height").GetDouble(),
                element.GetProperty("shapes").EnumerateArray().Select(Shape).ToList(),
                element.GetProperty("spots").EnumerateArray().Select(Spot).ToList()),
            var kind => throw new JsonException($"Unknown page element: {kind}."),
        };
    }

    private static UiTab Tab(JsonElement tab)
    {
        var open = tab.GetProperty("open").GetBoolean();
        return new UiTab(new UiButton(tab.GetProperty("id").GetInt32(), tab.GetProperty("text").GetString() ?? string.Empty, !open), open);
    }

    private static UiShape Shape(JsonElement shape)
    {
        double Number(string name) => shape.GetProperty(name).GetDouble();
        var color = Color(shape) ?? ConsoleColor.Gray;

        return shape.GetProperty("shape").GetString() switch
        {
            "Rectangle" => new UiRectangle(Number("x"), Number("y"), Number("width"), Number("height"), color, shape.GetProperty("filled").GetBoolean()),
            "Shade" => new UiShade(Number("x"), Number("y"), Number("width"), Number("height"), color),
            "Circle" => new UiCircle(Number("x"), Number("y"), Number("radius"), color, shape.GetProperty("filled").GetBoolean()),
            "Line" => new UiLine(Number("x"), Number("y"), Number("toX"), Number("toY"), color),
            "Text" => new UiLabel(Number("x"), Number("y"), shape.GetProperty("text").GetString() ?? string.Empty, Number("size"), color),
            var kind => throw new JsonException($"Unknown shape: {kind}."),
        };
    }

    private static UiSpot Spot(JsonElement spot) =>
        new(
            new UiButton(spot.GetProperty("id").GetInt32(), spot.GetProperty("text").GetString() ?? string.Empty, Enabled: true),
            spot.GetProperty("x").GetDouble(),
            spot.GetProperty("y").GetDouble(),
            spot.GetProperty("width").GetDouble(),
            spot.GetProperty("height").GetDouble());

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

/// <summary>A box to type into, showing its current value. While it's off, it can be read but not typed into.</summary>
public sealed record UiTextBox(int Id, string Label, string Value, bool Enabled = true) : UiElement;

public sealed record UiTable(IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<string>> Rows) : UiElement;

/// <summary>Things side by side.</summary>
public sealed record UiRow(IReadOnlyList<UiElement> Children) : UiElement;

/// <summary>A boxed part of the page, with a title unless it's empty.</summary>
public sealed record UiPanel(string Title, IReadOnlyList<UiElement> Children) : UiElement;

/// <summary>
/// A part of the page that scrolls on its own, such as a game's log. <see cref="Moves"/> counts the times the program
/// has asked it to scroll, and <see cref="Position"/> is where it last asked for: 1 is the top and 0 the bottom.
/// </summary>
public sealed record UiScroll(int Moves, double Position, IReadOnlyList<UiElement> Children) : UiElement;

/// <summary>The last few lines of a log, newest last.</summary>
public sealed record UiLog(IReadOnlyList<string> Lines) : UiElement;

public sealed record UiDivider : UiElement;

/// <summary>A trail of where something is, from the biggest place down; the last step is where you are now.</summary>
public sealed record UiBreadcrumbs(IReadOnlyList<string> Steps) : UiElement;

/// <summary>A column of a row: things stacked top to bottom, taking <see cref="Width"/> shares of the row's width.</summary>
public sealed record UiColumn(int Width, IReadOnlyList<UiElement> Children) : UiElement;

/// <summary>Tabs, along the top or down the side, and what the open one shows.</summary>
public sealed record UiTabs(bool Side, IReadOnlyList<UiTab> Tabs, IReadOnlyList<UiElement> Children) : UiElement;

/// <summary>A tab. Pressing its button opens it; the open tab's button is off.</summary>
public sealed record UiTab(UiButton Button, bool Open);

/// <summary>
/// A picture on a grid of <see cref="Width"/> by <see cref="Height"/> squares, scaled to fit: its shapes in the order
/// they're drawn, then the spots that can be pressed.
/// </summary>
public sealed record UiDrawing(string Name, double Width, double Height, IReadOnlyList<UiShape> Shapes, IReadOnlyList<UiSpot> Spots) : UiElement;

/// <summary>A shape in a drawing. Positions and sizes are in squares, from the top left.</summary>
public abstract record UiShape(ConsoleColor Color);

/// <summary>A rectangle: tinted inside with a solid edge when filled, otherwise just the edge.</summary>
public sealed record UiRectangle(double X, double Y, double Width, double Height, ConsoleColor Color, bool Filled) : UiShape(Color);

/// <summary>A soft tint with no edge, such as a floor.</summary>
public sealed record UiShade(double X, double Y, double Width, double Height, ConsoleColor Color) : UiShape(Color);

/// <summary>A circle centred on X, Y: solid when filled, otherwise a ring.</summary>
public sealed record UiCircle(double X, double Y, double Radius, ConsoleColor Color, bool Filled) : UiShape(Color);

public sealed record UiLine(double FromX, double FromY, double ToX, double ToY, ConsoleColor Color) : UiShape(Color);

/// <summary>Words centred on X, Y, <see cref="Size"/> squares tall.</summary>
public sealed record UiLabel(double X, double Y, string Text, double Size, ConsoleColor Color) : UiShape(Color);

/// <summary>A pressable rectangle of a drawing, such as an exit on a map.</summary>
public sealed record UiSpot(UiButton Button, double X, double Y, double Width, double Height);
