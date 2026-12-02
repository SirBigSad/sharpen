namespace Sharpen.Core.Compilation;

/// <summary>
/// Sharpen UI, compiled into every program: <c>using Sharpen.UI;</c> gives a program pages with titles, text in
/// colours with tips that explain things, bars, buttons, text boxes, tables and panels. In Sharpen, a page is shown on screen and pressed or typed into there (see
/// ProgramUi). Anywhere else, such as an exported game or an exercise check, pages are printed as numbered text menus
/// and read from the console, so the same program works everywhere.
/// </summary>
internal static class PagesSource
{
    public const string FileName = "Sharpen.Pages.g.cs";

    /// <summary>The class whose fields Sharpen connects so pages reach the screen (see ProgramHooks).</summary>
    public const string HostTypeName = "__SharpenPages";

    /// <summary>Shows a page, given as JSON (see <see cref="Execution.UiPage"/>). Left null, pages are shown as text.</summary>
    public const string ShowerField = "Shower";

    /// <summary>Waits for the next press or text from the screen, as "version id" or "version id text".</summary>
    public const string EventReaderField = "EventReader";

    /// <summary>True inside Sharpen, so pages shown as text colour Sharpen's console rather than a real one.</summary>
    public const string HostedField = "Hosted";

    public const string Text = """
        internal static class __SharpenPages
        {
            internal static global::System.Action<string>? Shower;
            internal static global::System.Func<string?> EventReader = static () => null;
            internal static bool Hosted;
        }

        namespace Sharpen.UI
        {
            // Inside the namespace, so a learner's own class called Console or Action can't get in the way.
            using System;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Text;
            using System.Text.Json;
            using Sharpen.UI.Internals;

            /// <summary>
            /// A game or app made of pages. Add each page with AddPage, then call Run with the first one. Sharpen shows
            /// pages on screen; a console shows them as numbered menus.
            /// </summary>
            public sealed class App
            {
                private readonly Dictionary<string, Action<Page>> _pages = new(StringComparer.Ordinal);
                private readonly Stack<string> _history = new();
                private Action<Page>? _header;
                private string? _current;
                private bool _quitting;
                private int _version;

                /// <summary>Creates an app. The title is shown above every page.</summary>
                public App(string title)
                {
                    Title = title ?? throw new ArgumentNullException(nameof(title));
                }

                /// <summary>The name shown above every page.</summary>
                public string Title { get; set; }

                /// <summary>The name of the open page, or null before one opens.</summary>
                public string? CurrentPage => _current;

                /// <summary>Adds a page. Its build method runs every time the page is shown, so it always shows the latest values.</summary>
                public void AddPage(string name, Action<Page> build)
                {
                    ArgumentException.ThrowIfNullOrWhiteSpace(name);
                    ArgumentNullException.ThrowIfNull(build);
                    if (!_pages.TryAdd(name, build))
                    {
                        throw new ArgumentException($"There's already a page called \"{name}\".", nameof(name));
                    }
                }

                /// <summary>Sets what the top of every page shows, such as a status strip with health, level and gold.</summary>
                public void Header(Action<Page> build)
                {
                    _header = build ?? throw new ArgumentNullException(nameof(build));
                }

                /// <summary>Opens a page. Back returns to the page before it.</summary>
                public void Open(string name)
                {
                    RequirePage(name);
                    if (_current is { } current && current != name)
                    {
                        _history.Push(current);
                    }

                    _current = name;
                }

                /// <summary>Returns to the page that was open before this one. On the first page, nothing happens.</summary>
                public void Back()
                {
                    if (_history.Count > 0)
                    {
                        _current = _history.Pop();
                    }
                }

                /// <summary>Closes the app: Run returns once the button that called Quit has finished.</summary>
                public void Quit() => _quitting = true;

                /// <summary>
                /// Opens the first page and shows pages until Quit is called. It also returns when a page has nothing left
                /// to press, such as a final "The End" page, or when a console has no more input.
                /// </summary>
                public void Run(string firstPage)
                {
                    Open(firstPage);
                    _quitting = false;
                    if (global::__SharpenPages.Shower is { } show)
                    {
                        RunOnScreen(show);
                    }
                    else
                    {
                        RunAsText();
                    }
                }

                /// <summary>The open page as a console shows it. Handy for testing a page.</summary>
                public string Render() => string.Join("\n", TextPages.Lines(Build()).Select(line => line.Text));

                /// <summary>Presses the button with this label on the open page, as a player would. Handy for testing.</summary>
                public void Press(string label)
                {
                    var control = Find(label);
                    if (control.OnPress is not { } onPress)
                    {
                        throw new InvalidOperationException($"\"{label}\" is a text box. Use Type to fill it in.");
                    }

                    onPress();
                }

                /// <summary>Types into the text box with this label on the open page, as a player would. Handy for testing.</summary>
                public void Type(string label, string text)
                {
                    ArgumentNullException.ThrowIfNull(text);
                    var control = Find(label);
                    if (control.OnChange is not { } onChange)
                    {
                        throw new InvalidOperationException($"\"{label}\" is a button. Use Press to press it.");
                    }

                    onChange(text);
                }

                internal void RequirePage(string name)
                {
                    ArgumentNullException.ThrowIfNull(name);
                    if (!_pages.ContainsKey(name))
                    {
                        throw new ArgumentException($"There's no page called \"{name}\". Add it with AddPage first.", nameof(name));
                    }
                }

                private Control Find(string label)
                {
                    ArgumentNullException.ThrowIfNull(label);
                    var shown = Build();
                    var control = shown.Controls.FirstOrDefault(c => c.Label == label)
                        ?? throw new InvalidOperationException($"There's no button or text box called \"{label}\" on the {shown.Name} page.");
                    if (!control.Enabled)
                    {
                        throw new InvalidOperationException($"\"{label}\" is turned off on the {shown.Name} page.");
                    }

                    return control;
                }

                private Shown Build()
                {
                    var name = _current ?? throw new InvalidOperationException("No page is open yet. Call Open or Run first.");
                    var controls = new List<Control>();
                    var header = new Page(this, controls);
                    _header?.Invoke(header);
                    var body = new Page(this, controls);
                    _pages[name](body);
                    return new Shown(++_version, name, header.Elements, body.Elements, controls);
                }

                private void RunOnScreen(Action<string> show)
                {
                    while (!_quitting)
                    {
                        var shown = Build();
                        show(PageJson.Write(Title, shown));
                        if (!shown.HasChoices || global::__SharpenPages.EventReader() is not { } message)
                        {
                            return;
                        }

                        shown.Handle(message);
                    }
                }

                private void RunAsText()
                {
                    var first = true;
                    while (!_quitting)
                    {
                        var shown = Build();
                        if (!first)
                        {
                            Console.WriteLine();
                        }

                        first = false;
                        TextPages.Write(TextPages.Lines(shown));
                        if (!shown.HasChoices || TextPages.ReadChoice(shown.Choices) is not { } choice || !TextPages.Use(choice))
                        {
                            return;
                        }
                    }
                }
            }

            /// <summary>
            /// What one page shows. The page's build method fills it in, top to bottom, each time the page appears, so it
            /// always shows the latest values.
            /// </summary>
            public sealed class Page
            {
                private readonly App _app;
                private readonly List<Control> _controls;
                private readonly List<Element> _elements = new();

                internal Page(App app, List<Control> controls)
                {
                    _app = app;
                    _controls = controls;
                }

                internal IReadOnlyList<Element> Elements => _elements;

                /// <summary>The page's title, in large text.</summary>
                public void Title(string text) => _elements.Add(new Element(ElementKind.Title, text));

                /// <summary>A heading for a part of the page.</summary>
                public void Heading(string text) => _elements.Add(new Element(ElementKind.Heading, text));

                /// <summary>
                /// A paragraph of text, in a colour if you give one. A tip explains it when the player hovers over it, or
                /// taps it on a phone.
                /// </summary>
                public void Text(string text, ConsoleColor? color = null, string? tip = null) =>
                    _elements.Add(new Element(ElementKind.Text, text) { Color = color, Tip = tip });

                /// <summary>
                /// A paragraph built from pieces, each with its own colour and tip, such as a beast's name in yellow in the
                /// middle of a sentence, with a tip that says what it is.
                /// </summary>
                public void Paragraph(Action<Paragraph> build)
                {
                    ArgumentNullException.ThrowIfNull(build);
                    var paragraph = new Paragraph();
                    build(paragraph);
                    _elements.Add(new Element(ElementKind.Paragraph, string.Empty) { Phrases = paragraph.Phrases });
                }

                /// <summary>A bar filled to show a value out of a maximum, such as health or experience.</summary>
                public void Bar(string label, int value, int max, ConsoleColor color = ConsoleColor.Green)
                {
                    if (max <= 0)
                    {
                        throw new ArgumentOutOfRangeException(nameof(max), max, "A bar's maximum must be more than 0.");
                    }

                    _elements.Add(new Element(ElementKind.Bar, label) { Value = value, Max = max, Color = color });
                }

                /// <summary>
                /// A button that runs onPress when it's pressed. Pass enabled: false to show it can't be used yet, and a tip
                /// to say why, or what it does.
                /// </summary>
                public void Button(string label, Action onPress, bool enabled = true, string? tip = null)
                {
                    ArgumentNullException.ThrowIfNull(onPress);
                    AddControl(ElementKind.Button, label, enabled, onPress, null, string.Empty, tip);
                }

                /// <summary>A button that opens another page.</summary>
                public void Link(string label, string page, string? tip = null)
                {
                    _app.RequirePage(page);
                    Button(label, () => _app.Open(page), tip: tip);
                }

                /// <summary>A box to type into, showing its current value. onChange gets the new text when the player enters it.</summary>
                public void TextBox(string label, string value, Action<string> onChange)
                {
                    ArgumentNullException.ThrowIfNull(value);
                    ArgumentNullException.ThrowIfNull(onChange);
                    AddControl(ElementKind.TextBox, label, true, null, onChange, value, null);
                }

                /// <summary>A table: a header row, then one list of cells per row.</summary>
                public void Table(IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<string>> rows)
                {
                    ArgumentNullException.ThrowIfNull(headers);
                    ArgumentNullException.ThrowIfNull(rows);
                    _elements.Add(new Element(ElementKind.Table, string.Empty)
                    {
                        Headers = headers.Select(Cell).ToArray(),
                        Rows = rows.Select(row => (IReadOnlyList<string>)row.Select(Cell).ToArray()).ToArray(),
                    });
                }

                /// <summary>Puts things side by side, such as a row of buttons.</summary>
                public void Row(Action<Page> build) =>
                    _elements.Add(new Element(ElementKind.Row, string.Empty) { Children = Nested(build) });

                /// <summary>A boxed part of the page with a title, such as a character's equipment.</summary>
                public void Panel(string title, Action<Page> build) =>
                    _elements.Add(new Element(ElementKind.Panel, title) { Children = Nested(build) });

                /// <summary>A log, such as a combat log, showing its last few lines with the newest at the bottom.</summary>
                public void Log(IEnumerable<string> lines, int count = 8)
                {
                    ArgumentNullException.ThrowIfNull(lines);
                    ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);
                    _elements.Add(new Element(ElementKind.Log, string.Empty) { Lines = lines.Select(Cell).TakeLast(count).ToArray() });
                }

                /// <summary>A line across the page.</summary>
                public void Divider() => _elements.Add(new Element(ElementKind.Divider, string.Empty));

                private static string Cell(string? text) => text ?? string.Empty;

                private IReadOnlyList<Element> Nested(Action<Page> build)
                {
                    ArgumentNullException.ThrowIfNull(build);
                    var page = new Page(_app, _controls);
                    build(page);
                    return page.Elements;
                }

                private void AddControl(ElementKind kind, string label, bool enabled, Action? onPress, Action<string>? onChange, string value, string? tip)
                {
                    var control = new Control(_controls.Count, label, enabled, onPress, onChange, value);
                    _controls.Add(control);
                    _elements.Add(new Element(kind, label) { Control = control, Tip = tip });
                }
            }

            /// <summary>A paragraph made of pieces of text, each with its own colour and tip. Add returns the paragraph, so calls can be chained.</summary>
            public sealed class Paragraph
            {
                private readonly List<Phrase> _phrases = new();

                internal Paragraph()
                {
                }

                internal IReadOnlyList<Phrase> Phrases => _phrases;

                /// <summary>Adds text, in a colour if you give one, with a tip that explains it when the player hovers over it or taps it.</summary>
                public Paragraph Add(string text, ConsoleColor? color = null, string? tip = null)
                {
                    ArgumentNullException.ThrowIfNull(text);
                    _phrases.Add(new Phrase(text, color, tip));
                    return this;
                }
            }

            // Kept out of Sharpen.UI, so they can't clash with a learner's own Element or Control class.
            namespace Internals
            {
                internal enum ElementKind
                {
                    Title,
                    Heading,
                    Text,
                    Paragraph,
                    Bar,
                    Button,
                    TextBox,
                    Table,
                    Row,
                    Panel,
                    Log,
                    Divider,
                }

                /// <summary>One thing on a page. Which properties matter depends on its kind.</summary>
                internal sealed class Element
                {
                    public Element(ElementKind kind, string text)
                    {
                        Kind = kind;
                        Text = text ?? throw new ArgumentNullException(nameof(text));
                    }

                    public ElementKind Kind { get; }

                    public string Text { get; }

                    public ConsoleColor? Color { get; init; }

                    /// <summary>What a tip says about the whole element: its text, or its button.</summary>
                    public string? Tip { get; init; }

                    /// <summary>A paragraph's pieces.</summary>
                    public IReadOnlyList<Phrase> Phrases { get; init; } = Array.Empty<Phrase>();

                    public int Value { get; init; }

                    public int Max { get; init; }

                    public Control? Control { get; init; }

                    public IReadOnlyList<Element> Children { get; init; } = Array.Empty<Element>();

                    public IReadOnlyList<string> Headers { get; init; } = Array.Empty<string>();

                    public IReadOnlyList<IReadOnlyList<string>> Rows { get; init; } = Array.Empty<IReadOnlyList<string>>();

                    public IReadOnlyList<string> Lines { get; init; } = Array.Empty<string>();
                }

                /// <summary>A button or text box. Its id is its place among the page's controls, top to bottom.</summary>
                internal sealed class Control
                {
                    public Control(int id, string label, bool enabled, Action? onPress, Action<string>? onChange, string value)
                    {
                        Id = id;
                        Label = label ?? throw new ArgumentNullException(nameof(label));
                        Enabled = enabled;
                        OnPress = onPress;
                        OnChange = onChange;
                        Value = value;
                    }

                    public int Id { get; }

                    public string Label { get; }

                    public bool Enabled { get; }

                    public Action? OnPress { get; }

                    public Action<string>? OnChange { get; }

                    public string Value { get; }
                }

                /// <summary>A page as it was built to be shown once: its elements, and the controls the player can use.</summary>
                internal sealed class Shown
                {
                    public Shown(int version, string name, IReadOnlyList<Element> header, IReadOnlyList<Element> body, IReadOnlyList<Control> controls)
                    {
                        Version = version;
                        Name = name;
                        Header = header;
                        Body = body;
                        Controls = controls;
                        Choices = controls.Where(c => c.Enabled).ToArray();
                    }

                    public int Version { get; }

                    public string Name { get; }

                    public IReadOnlyList<Element> Header { get; }

                    public IReadOnlyList<Element> Body { get; }

                    public IReadOnlyList<Control> Controls { get; }

                    /// <summary>The controls that can be used, in order. A console numbers them from 1.</summary>
                    public IReadOnlyList<Control> Choices { get; }

                    public bool HasChoices => Choices.Count > 0;

                    /// <summary>Acts on a message from the screen: "version id" presses, "version id text" types. Stale ones are ignored.</summary>
                    public void Handle(string message)
                    {
                        var parts = message.Split(' ', 3);
                        if (parts.Length < 2
                            || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var version) || version != Version
                            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id >= Controls.Count
                            || !Controls[id].Enabled)
                        {
                            return;
                        }

                        var control = Controls[id];
                        if (control.OnChange is { } onChange)
                        {
                            onChange(parts.Length == 3 ? parts[2] : string.Empty);
                        }
                        else
                        {
                            control.OnPress?.Invoke();
                        }
                    }
                }

                /// <summary>Some text in one colour, with a tip that explains it.</summary>
                internal sealed record Phrase(string Text, ConsoleColor? Color, string? Tip);

                /// <summary>One line of a page in a console, as pieces that may each have their own colour.</summary>
                internal readonly record struct TextLine(IReadOnlyList<Phrase> Phrases)
                {
                    public TextLine(string text, ConsoleColor? color)
                        : this(new[] { new Phrase(text, color, null) })
                    {
                    }

                    public string Text => string.Concat(Phrases.Select(phrase => phrase.Text));

                    public TextLine Indented() => new(Phrases.Prepend(new Phrase("  ", null, null)).ToArray());
                }

                /// <summary>Pages as a console shows them: plain lines, with numbered choices read back as typed lines.</summary>
                internal static class TextPages
                {
                    private const int BarWidth = 20;
                    private const int RuleWidth = 40;
                    private const string TipMark = "*";

                    public static List<TextLine> Lines(Shown shown)
                    {
                        var numbers = new Dictionary<Control, int>();
                        foreach (var choice in shown.Choices)
                        {
                            numbers[choice] = numbers.Count + 1;
                        }

                        var lines = new List<TextLine>();
                        if (shown.Header.Count > 0)
                        {
                            AddAll(lines, shown.Header, numbers);
                            lines.Add(new TextLine(new string('-', RuleWidth), null));
                        }

                        AddAll(lines, shown.Body, numbers);
                        return lines;
                    }

                    public static void Write(IEnumerable<TextLine> lines)
                    {
                        foreach (var line in lines)
                        {
                            foreach (var phrase in line.Phrases)
                            {
                                if (phrase.Color is { } color)
                                {
                                    SetColor(color);
                                    Console.Write(phrase.Text);
                                    ResetColor();
                                }
                                else
                                {
                                    Console.Write(phrase.Text);
                                }
                            }

                            Console.WriteLine();
                        }
                    }

                    /// <summary>Reads lines until one names a choice, by number or label. Null when the input runs out.</summary>
                    public static Control? ReadChoice(IReadOnlyList<Control> choices)
                    {
                        while (Console.ReadLine() is { } line)
                        {
                            var typed = line.Trim();
                            if (int.TryParse(typed, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number >= 1 && number <= choices.Count)
                            {
                                return choices[number - 1];
                            }

                            if (choices.FirstOrDefault(c => string.Equals(c.Label, typed, StringComparison.OrdinalIgnoreCase)) is { } named)
                            {
                                return named;
                            }

                            Console.WriteLine(choices.Count == 1 ? "Type 1 to choose." : $"Choose a number from 1 to {choices.Count}.");
                        }

                        return null;
                    }

                    /// <summary>Presses a button, or asks for a text box's new text. False when the input runs out.</summary>
                    public static bool Use(Control control)
                    {
                        if (control.OnChange is not { } onChange)
                        {
                            control.OnPress?.Invoke();
                            return true;
                        }

                        Console.Write($"{control.Label}: ");
                        if (Console.ReadLine() is not { } text)
                        {
                            return false;
                        }

                        onChange(text);
                        return true;
                    }

                    private static void AddAll(List<TextLine> lines, IEnumerable<Element> elements, IReadOnlyDictionary<Control, int> numbers)
                    {
                        foreach (var element in elements)
                        {
                            Add(lines, element, numbers);
                        }
                    }

                    private static void Add(List<TextLine> lines, Element element, IReadOnlyDictionary<Control, int> numbers)
                    {
                        switch (element.Kind)
                        {
                            case ElementKind.Title:
                                lines.Add(new TextLine($"== {element.Text} ==", null));
                                break;
                            case ElementKind.Heading:
                                lines.Add(new TextLine($"-- {element.Text} --", null));
                                break;
                            case ElementKind.Text:
                                lines.AddRange(element.Text.Split('\n').Select(text => new TextLine(text.TrimEnd('\r'), element.Color)));
                                AddTip(lines, element.Tip);
                                break;
                            case ElementKind.Paragraph:
                                lines.Add(new TextLine(element.Phrases.Select(phrase => phrase.Tip is null ? phrase : phrase with { Text = phrase.Text + TipMark }).ToArray()));
                                lines.AddRange(element.Phrases.Where(phrase => phrase.Tip is not null).Select(phrase => new TextLine($"  {TipMark} {phrase.Text}: {phrase.Tip}", null)));
                                break;
                            case ElementKind.Bar:
                                lines.Add(new TextLine(Bar(element), element.Color));
                                break;
                            case ElementKind.Button:
                                lines.Add(new TextLine($"{Marker(element.Control!, numbers)} {element.Text}", null));
                                AddTip(lines, element.Tip);
                                break;
                            case ElementKind.TextBox:
                                lines.Add(new TextLine($"{Marker(element.Control!, numbers)} {element.Text}: {element.Control!.Value}", null));
                                break;
                            case ElementKind.Table:
                                lines.AddRange(Table(element).Select(text => new TextLine(text, null)));
                                break;
                            case ElementKind.Row:
                                AddRow(lines, element, numbers);
                                break;
                            case ElementKind.Panel:
                                lines.Add(new TextLine($"[ {element.Text} ]", null));
                                var inside = new List<TextLine>();
                                AddAll(inside, element.Children, numbers);
                                lines.AddRange(inside.Select(line => line.Indented()));
                                break;
                            case ElementKind.Log:
                                lines.AddRange(element.Lines.Select(text => new TextLine(text, null)));
                                break;
                            case ElementKind.Divider:
                                lines.Add(new TextLine(new string('-', RuleWidth), null));
                                break;
                        }
                    }

                    /// <summary>Things in a row share one line when each fits on one line; otherwise they're stacked.</summary>
                    private static void AddRow(List<TextLine> lines, Element row, IReadOnlyDictionary<Control, int> numbers)
                    {
                        var parts = row.Children.Select(child =>
                        {
                            var part = new List<TextLine>();
                            Add(part, child, numbers);
                            return part;
                        }).ToList();

                        if (parts.All(part => part.Count == 1))
                        {
                            var gap = new Phrase("  ", null, null);
                            lines.Add(new TextLine(parts.SelectMany((part, index) => index == 0 ? part[0].Phrases : part[0].Phrases.Prepend(gap)).ToArray()));
                        }
                        else
                        {
                            lines.AddRange(parts.SelectMany(part => part));
                        }
                    }

                    /// <summary>Marks text with a tip: a star after it, and the tip as a note on the line below.</summary>
                    private static void AddTip(List<TextLine> lines, string? tip)
                    {
                        if (tip is null)
                        {
                            return;
                        }

                        var last = lines[^1];
                        lines[^1] = new TextLine(last.Phrases.Append(new Phrase(TipMark, null, null)).ToArray());
                        lines.Add(new TextLine($"  {TipMark} {tip}", null));
                    }

                    private static string Marker(Control control, IReadOnlyDictionary<Control, int> numbers) =>
                        numbers.TryGetValue(control, out var number) ? $"[{number}]" : "[-]";

                    private static string Bar(Element bar)
                    {
                        var filled = (int)((long)Math.Clamp(bar.Value, 0, bar.Max) * BarWidth / bar.Max);
                        return $"{bar.Text} [{new string('#', filled)}{new string('-', BarWidth - filled)}] {bar.Value}/{bar.Max}";
                    }

                    private static IEnumerable<string> Table(Element table)
                    {
                        var columns = Math.Max(table.Headers.Count, table.Rows.Select(row => row.Count).DefaultIfEmpty(0).Max());
                        var widths = Enumerable.Range(0, columns)
                            .Select(column => table.Rows.Prepend(table.Headers).Select(row => column < row.Count ? row[column].Length : 0).Max())
                            .ToArray();

                        string Line(IReadOnlyList<string> cells) =>
                            string.Join("  ", widths.Select((width, column) => (column < cells.Count ? cells[column] : string.Empty).PadRight(width))).TrimEnd();

                        yield return Line(table.Headers);
                        yield return string.Join("  ", widths.Select(width => new string('-', width)));
                        foreach (var row in table.Rows)
                        {
                            yield return Line(row);
                        }
                    }

                    private static void SetColor(ConsoleColor color)
                    {
                        if (global::__SharpenPages.Hosted)
                        {
                            global::__SharpenConsole.ForegroundColor = color;
                        }
                        else
                        {
                            Console.ForegroundColor = color;
                        }
                    }

                    private static void ResetColor()
                    {
                        if (global::__SharpenPages.Hosted)
                        {
                            global::__SharpenConsole.ResetColor();
                        }
                        else
                        {
                            Console.ResetColor();
                        }
                    }
                }

                /// <summary>Pages as Sharpen's screen reads them (see Sharpen.Core.Execution.UiPage).</summary>
                internal static class PageJson
                {
                    public static string Write(string title, Shown shown)
                    {
                        using var buffer = new MemoryStream();
                        using (var json = new Utf8JsonWriter(buffer))
                        {
                            json.WriteStartObject();
                            json.WriteNumber("version", shown.Version);
                            json.WriteString("title", title);
                            json.WriteString("page", shown.Name);
                            WriteElements(json, "header", shown.Header);
                            WriteElements(json, "body", shown.Body);
                            json.WriteEndObject();
                        }

                        return Encoding.UTF8.GetString(buffer.GetBuffer(), 0, (int)buffer.Length);
                    }

                    private static void WriteElements(Utf8JsonWriter json, string name, IReadOnlyList<Element> elements)
                    {
                        json.WriteStartArray(name);
                        foreach (var element in elements)
                        {
                            WriteElement(json, element);
                        }

                        json.WriteEndArray();
                    }

                    private static void WriteElement(Utf8JsonWriter json, Element element)
                    {
                        json.WriteStartObject();
                        json.WriteString("kind", element.Kind.ToString());
                        json.WriteString("text", element.Text);
                        if (element.Color is { } color)
                        {
                            json.WriteString("color", color.ToString());
                        }

                        if (element.Tip is { } tip)
                        {
                            json.WriteString("tip", tip);
                        }

                        switch (element.Kind)
                        {
                            case ElementKind.Bar:
                                json.WriteNumber("value", element.Value);
                                json.WriteNumber("max", element.Max);
                                break;
                            case ElementKind.Button:
                            case ElementKind.TextBox:
                                json.WriteNumber("id", element.Control!.Id);
                                json.WriteBoolean("enabled", element.Control.Enabled);
                                json.WriteString("value", element.Control.Value);
                                break;
                            case ElementKind.Table:
                                WriteStrings(json, "headers", element.Headers);
                                json.WriteStartArray("rows");
                                foreach (var row in element.Rows)
                                {
                                    WriteStrings(json, null, row);
                                }

                                json.WriteEndArray();
                                break;
                            case ElementKind.Row:
                            case ElementKind.Panel:
                                WriteElements(json, "children", element.Children);
                                break;
                            case ElementKind.Log:
                                WriteStrings(json, "lines", element.Lines);
                                break;
                            case ElementKind.Paragraph:
                                WritePhrases(json, element.Phrases);
                                break;
                        }

                        json.WriteEndObject();
                    }

                    private static void WritePhrases(Utf8JsonWriter json, IReadOnlyList<Phrase> phrases)
                    {
                        json.WriteStartArray("phrases");
                        foreach (var phrase in phrases)
                        {
                            json.WriteStartObject();
                            json.WriteString("text", phrase.Text);
                            if (phrase.Color is { } color)
                            {
                                json.WriteString("color", color.ToString());
                            }

                            if (phrase.Tip is { } tip)
                            {
                                json.WriteString("tip", tip);
                            }

                            json.WriteEndObject();
                        }

                        json.WriteEndArray();
                    }

                    private static void WriteStrings(Utf8JsonWriter json, string? name, IReadOnlyList<string> values)
                    {
                        if (name is null)
                        {
                            json.WriteStartArray();
                        }
                        else
                        {
                            json.WriteStartArray(name);
                        }

                        foreach (var value in values)
                        {
                            json.WriteStringValue(value);
                        }

                        json.WriteEndArray();
                    }
                }
            }
        }
        """;
}
