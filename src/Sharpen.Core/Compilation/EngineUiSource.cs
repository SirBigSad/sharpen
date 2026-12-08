namespace Sharpen.Core.Compilation;

/// <summary>
/// Unity's UI for Sharpen Engine, compiled in with the engine (see <see cref="EngineSource"/>): canvases, TextMeshPro
/// text, buttons with onClick, input fields, images, scroll views and layout groups, with Unity's names, so the scripts
/// that drive a game's screens are the ones Unity runs. Sharpen draws the canvases as a page (see
/// Execution.UiPage) in hierarchy order: children are stacked top to bottom unless a HorizontalLayoutGroup puts them
/// side by side, and the screen decides positions and sizes. Where no page can be shown, such as a check, the
/// canvases are printed each time they change, the way Sharpen UI prints its pages (see <see cref="PagesSource"/>).
/// </summary>
internal static class EngineUiSource
{
    public const string FileName = "Sharpen.Engine.UI.g.cs";

    public const string Text = """
        namespace Sharpen.Engine
        {
            using System;
            using System.Globalization;

            /// <summary>A colour: red, green, blue and alpha (how solid it is), each from 0 to 1.</summary>
            public struct Color : IEquatable<Color>, IFormattable
            {
                public float r;
                public float g;
                public float b;
                public float a;

                public Color(float r, float g, float b)
                    : this(r, g, b, 1f)
                {
                }

                public Color(float r, float g, float b, float a)
                {
                    this.r = r;
                    this.g = g;
                    this.b = b;
                    this.a = a;
                }

                public static Color red => new(1f, 0f, 0f);

                public static Color green => new(0f, 1f, 0f);

                public static Color blue => new(0f, 0f, 1f);

                public static Color white => new(1f, 1f, 1f);

                public static Color black => new(0f, 0f, 0f);

                public static Color yellow => new(1f, 0.92156863f, 0.015686275f);

                public static Color cyan => new(0f, 1f, 1f);

                public static Color magenta => new(1f, 0f, 1f);

                public static Color gray => new(0.5f, 0.5f, 0.5f);

                public static Color grey => gray;

                /// <summary>No colour at all: alpha 0, so whatever has it can't be seen.</summary>
                public static Color clear => new(0f, 0f, 0f, 0f);

                public static Color Lerp(Color a, Color b, float t)
                {
                    t = Mathf.Clamp01(t);
                    return new(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t);
                }

                /// <summary>True when the two are so close that the difference is only rounding.</summary>
                public static bool operator ==(Color a, Color b)
                {
                    float dr = a.r - b.r, dg = a.g - b.g, db = a.b - b.b, da = a.a - b.a;
                    return dr * dr + dg * dg + db * db + da * da < 1E-10f;
                }

                public static bool operator !=(Color a, Color b) => !(a == b);

                public bool Equals(Color other) => r == other.r && g == other.g && b == other.b && a == other.a;

                public override bool Equals(object? other) => other is Color color && Equals(color);

                public override int GetHashCode() => HashCode.Combine(r, g, b, a);

                public override string ToString() => ToString(null, null);

                public string ToString(string? format) => ToString(format, null);

                /// <summary>Unity's way of writing a colour: RGBA(1.000, 0.000, 0.000, 1.000) for red.</summary>
                public string ToString(string? format, IFormatProvider? formatProvider)
                {
                    string Part(float value) =>
                        value.ToString(string.IsNullOrEmpty(format) ? "F3" : format, formatProvider ?? CultureInfo.InvariantCulture);

                    return $"RGBA({Part(r)}, {Part(g)}, {Part(b)}, {Part(a)})";
                }
            }

            public enum RenderMode
            {
                ScreenSpaceOverlay,
                ScreenSpaceCamera,
                WorldSpace,
            }

            /// <summary>
            /// The root of a screen of UI: everything under it is drawn. Sharpen draws every active canvas on the screen,
            /// whatever its renderMode, lowest sortingOrder first, and lays out what's under it top to bottom in hierarchy
            /// order.
            /// </summary>
            public sealed class Canvas : Behaviour
            {
                [SerializeField] private int _sortingOrder;
                [SerializeField] private RenderMode _renderMode;

                public int sortingOrder
                {
                    get => _sortingOrder;
                    set => _sortingOrder = value;
                }

                public RenderMode renderMode
                {
                    get => _renderMode;
                    set => _renderMode = value;
                }

                /// <summary>
                /// Unity lays its canvases out straight away, so a scroll view knows how tall its content is now. Sharpen
                /// lays them out as it draws them, so there's nothing to do; it's here so Unity's code runs as it is.
                /// </summary>
                public static void ForceUpdateCanvases()
                {
                }
            }
        }

        namespace Sharpen.Engine.Events
        {
            using System;
            using System.Collections.Generic;

            public delegate void UnityAction();

            public delegate void UnityAction<T0>(T0 arg0);

            /// <summary>
            /// The listeners of an event, called in the order they were added. They're added in code, so a copy made with
            /// Instantiate starts with none, as in Unity.
            /// </summary>
            public abstract class UnityEventBase
            {
                private readonly List<Delegate> _calls = new();

                public void RemoveAllListeners() => _calls.Clear();

                private protected void Add(Delegate call)
                {
                    ArgumentNullException.ThrowIfNull(call);
                    _calls.Add(call);
                }

                private protected void Remove(Delegate call) => _calls.Remove(call);

                // A copy, so a listener can add or remove listeners while they're being called.
                private protected Delegate[] Calls() => _calls.ToArray();
            }

            /// <summary>Something that happens, such as a click: AddListener says what to do then, and Invoke does it.</summary>
            public class UnityEvent : UnityEventBase
            {
                public void AddListener(UnityAction call) => Add(call);

                public void RemoveListener(UnityAction call) => Remove(call);

                public void Invoke()
                {
                    foreach (UnityAction call in Calls())
                    {
                        call();
                    }
                }
            }

            /// <summary>Something that happens with a value, such as the text a player typed.</summary>
            public class UnityEvent<T0> : UnityEventBase
            {
                public void AddListener(UnityAction<T0> call) => Add(call);

                public void RemoveListener(UnityAction<T0> call) => Remove(call);

                public void Invoke(T0 arg0)
                {
                    foreach (UnityAction<T0> call in Calls())
                    {
                        call(arg0);
                    }
                }
            }
        }

        namespace Sharpen.Engine.UI
        {
            using Sharpen.Engine.Events;

            /// <summary>Something a canvas draws in a colour, such as an image or TextMeshPro text.</summary>
            public abstract class Graphic : MonoBehaviour
            {
                [SerializeField] private Color _color = Color.white;

                public virtual Color color
                {
                    get => _color;
                    set => _color = value;
                }
            }

            /// <summary>
            /// A picture or a coloured rectangle, such as a panel's background. Sharpen draws an image that holds other UI
            /// as a box around it, unless it's clear (alpha 0); the picture itself is Unity's to draw.
            /// </summary>
            public class Image : Graphic
            {
            }

            /// <summary>Something the player can use, such as a button. While interactable is false, it's shown but can't be used.</summary>
            public class Selectable : MonoBehaviour
            {
                [SerializeField] private bool _interactable = true;

                public bool interactable
                {
                    get => _interactable;
                    set => _interactable = value;
                }

                public virtual bool IsInteractable() => _interactable;
            }

            /// <summary>
            /// A button. Clicking it calls onClick's listeners. Its label is the TextMeshPro text on it or under it, as in
            /// Unity; with none, Sharpen shows the button's name.
            /// </summary>
            public class Button : Selectable
            {
                public ButtonClickedEvent onClick { get; set; } = new();

                /// <summary>A click from the screen, which counts only while the button is on and can be used.</summary>
                internal void Press()
                {
                    if (isActiveAndEnabled && IsInteractable())
                    {
                        onClick.Invoke();
                    }
                }

                public class ButtonClickedEvent : UnityEvent
                {
                }
            }

            /// <summary>
            /// A scroll view: an area that scrolls when what's in it is taller than it is. In Unity, content is a
            /// RectTransform; Sharpen Engine has no RectTransform, so it's the Transform of the object holding the content.
            /// </summary>
            public class ScrollRect : MonoBehaviour
            {
                [SerializeField] private Transform? _content;
                [SerializeField] private float _verticalNormalizedPosition = 1f;

                public Transform? content
                {
                    get => _content;
                    set => _content = value;
                }

                /// <summary>
                /// Where the view is scrolled to: 1 is the top and 0 the bottom, so 0 shows a log's newest line. Sharpen
                /// can't see the player scroll, so reading it gives the last value set.
                /// </summary>
                public float verticalNormalizedPosition
                {
                    get => _verticalNormalizedPosition;
                    set
                    {
                        _verticalNormalizedPosition = Mathf.Clamp01(value);
                        Moves++;
                    }
                }

                /// <summary>How many times the view has been told where to scroll, so the screen scrolls once each time.</summary>
                internal int Moves { get; private set; }
            }

            /// <summary>
            /// Lays out the UI under it. Sharpen lays children out top to bottom, or side by side for a
            /// HorizontalLayoutGroup, and leaves spacing and sizes to the screen.
            /// </summary>
            public abstract class LayoutGroup : MonoBehaviour
            {
            }

            public abstract class HorizontalOrVerticalLayoutGroup : LayoutGroup
            {
            }

            /// <summary>Puts the UI under it side by side, in hierarchy order.</summary>
            public class HorizontalLayoutGroup : HorizontalOrVerticalLayoutGroup
            {
            }

            /// <summary>Stacks the UI under it top to bottom, in hierarchy order.</summary>
            public class VerticalLayoutGroup : HorizontalOrVerticalLayoutGroup
            {
            }

            /// <summary>Scales a canvas to fit the screen. Sharpen fits every canvas to the screen itself; it's here so Unity's code runs as it is.</summary>
            public class CanvasScaler : MonoBehaviour
            {
            }

            /// <summary>Finds what the player clicks on a canvas. Sharpen finds it itself; it's here so Unity's code runs as it is.</summary>
            public class GraphicRaycaster : MonoBehaviour
            {
            }
        }

        namespace TMPro
        {
            using System;
            using Sharpen.Engine;
            using Sharpen.Engine.Events;
            using Sharpen.Engine.UI;

            [Flags]
            public enum FontStyles
            {
                Normal = 0,
                Bold = 1,
                Italic = 2,
                Underline = 4,
                LowerCase = 8,
                UpperCase = 16,
                SmallCaps = 32,
                Strikethrough = 64,
            }

            /// <summary>
            /// TextMeshPro text. Rich text tags such as &lt;color=red&gt; colour part of it; Sharpen's screen shows the
            /// colours and leaves out other tags, such as &lt;b&gt;. Text of fontSize 48 or more is shown as a heading,
            /// and 72 or more as a title.
            /// </summary>
            public abstract class TMP_Text : Graphic
            {
                [SerializeField] private string _text = string.Empty;
                [SerializeField] private float _fontSize = 36f;
                [SerializeField] private FontStyles _fontStyle;
                [SerializeField] private bool _richText = true;

                public virtual string text
                {
                    get => _text;
                    set => _text = value ?? string.Empty;
                }

                public float fontSize
                {
                    get => _fontSize;
                    set => _fontSize = value;
                }

                public FontStyles fontStyle
                {
                    get => _fontStyle;
                    set => _fontStyle = value;
                }

                /// <summary>Whether tags such as &lt;color=red&gt; are read as tags. When false, they're shown as they're written.</summary>
                public bool richText
                {
                    get => _richText;
                    set => _richText = value;
                }

                public void SetText(string sourceText) => text = sourceText;
            }

            /// <summary>TextMeshPro text on a canvas: "Text - TextMeshPro" in Unity's menus.</summary>
            public class TextMeshProUGUI : TMP_Text
            {
            }

            /// <summary>
            /// A box the player types into. Sharpen sends the text when the player presses Enter: then text changes, and
            /// onValueChanged (if it's different), onSubmit and onEndEdit run, in that order. The box's label is its
            /// placeholder's text, or its name.
            /// </summary>
            public class TMP_InputField : Selectable
            {
                [SerializeField] private string _text = string.Empty;
                [SerializeField] private Graphic? _placeholder;

                public string text
                {
                    get => _text;
                    set
                    {
                        var changed = _text != (value ?? string.Empty);
                        _text = value ?? string.Empty;
                        if (changed)
                        {
                            onValueChanged.Invoke(_text);
                        }
                    }
                }

                /// <summary>The text shown in the box while it's empty, such as "Type a command".</summary>
                public Graphic? placeholder
                {
                    get => _placeholder;
                    set => _placeholder = value;
                }

                public OnChangeEvent onValueChanged { get; set; } = new();

                public SubmitEvent onSubmit { get; set; } = new();

                public SubmitEvent onEndEdit { get; set; } = new();

                public void SetTextWithoutNotify(string input) => _text = input ?? string.Empty;

                /// <summary>
                /// Unity puts the cursor in the box, ready for typing. Sharpen's box stays ready, so there's nothing to do;
                /// it's here so Unity's code runs as it is.
                /// </summary>
                public void ActivateInputField()
                {
                }

                /// <summary>Text entered on the screen, which counts only while the box is on and can be used.</summary>
                internal void Submit(string typed)
                {
                    if (!isActiveAndEnabled || !IsInteractable())
                    {
                        return;
                    }

                    text = typed;
                    onSubmit.Invoke(_text);
                    onEndEdit.Invoke(_text);
                }

                public class OnChangeEvent : UnityEvent<string>
                {
                }

                public class SubmitEvent : UnityEvent<string>
                {
                }
            }
        }

        namespace Sharpen.Engine.Internals
        {
            using System;
            using System.Collections.Generic;
            using System.Globalization;
            using System.Linq;
            using System.Text;
            using Sharpen.Engine.UI;
            using Sharpen.UI.Internals;
            using TMPro;

            /// <summary>
            /// Draws the game's canvases as a page and passes the player's clicks and typing back. On Sharpen's screen, the
            /// page is sent each time it changes, and the player's clicks are taken at the start of a frame, before Update,
            /// one a frame. Where there's no screen, such as a check, the page is printed each time it changes instead.
            /// </summary>
            internal static class Canvases
            {
                private const string PageName = "Canvas";
                private const float TitleSize = 72f;
                private const float HeadingSize = 48f;

                private static readonly Dictionary<int, Control> s_controls = new();
                private static string? s_last;
                private static int s_version;
                private static bool s_printed;

                /// <summary>Whether the player can still click or type something on the screen, so the game waits for them.</summary>
                public static bool CanBePressed =>
                    global::__SharpenEngine.ShowCanvas is not null && s_controls.Values.Any(control => control.Enabled);

                /// <summary>Acts on the player's next click or typing, if there is one: "version id" clicks, "version id text" types.</summary>
                public static void TakeInput()
                {
                    if (global::__SharpenEngine.ReadCanvasEvent?.Invoke() is not { } message)
                    {
                        return;
                    }

                    var parts = message.Split(' ', 3);
                    if (parts.Length < 2
                        || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var id)
                        || !s_controls.TryGetValue(id, out var control))
                    {
                        return;
                    }

                    try
                    {
                        if (control.OnChange is { } change)
                        {
                            change(parts.Length == 3 ? parts[2] : string.Empty);
                        }
                        else
                        {
                            control.OnPress?.Invoke();
                        }
                    }
                    catch (Exception exception)
                    {
                        World.Report(exception);
                    }
                }

                /// <summary>Shows or prints the canvases if they've changed since last time. A game with none shows nothing.</summary>
                public static void Draw()
                {
                    var controls = new List<Control>();
                    var body = TopCanvases().SelectMany(canvas => Elements(canvas.gameObject, controls)).ToList();
                    if (body.Count == 0 && s_last is null)
                    {
                        return;
                    }

                    if (global::__SharpenEngine.ShowCanvas is { } show)
                    {
                        Show(show, body, controls);
                    }
                    else
                    {
                        Print(body, controls);
                    }
                }

                private static void Show(Action<string> show, List<Element> body, List<Control> controls)
                {
                    var page = PageJson.Write(string.Empty, new Shown(0, PageName, [], body, controls));
                    if (page == s_last)
                    {
                        return;
                    }

                    s_last = page;
                    s_controls.Clear();
                    foreach (var control in controls)
                    {
                        s_controls[control.Id] = control;
                    }

                    show(PageJson.Write(string.Empty, new Shown(++s_version, PageName, [], body, controls)));
                }

                private static void Print(List<Element> body, List<Control> controls)
                {
                    var lines = TextPages.Lines(new Shown(0, PageName, [], body, controls));
                    var page = string.Join("\n", lines.Select(line => line.Text));
                    if (page == s_last)
                    {
                        return;
                    }

                    s_last = page;
                    if (lines.Count == 0)
                    {
                        return;
                    }

                    if (s_printed)
                    {
                        Console.WriteLine();
                    }

                    s_printed = true;
                    TextPages.Write(lines);
                }

                /// <summary>The canvases that aren't inside another, in hierarchy order, then by sortingOrder.</summary>
                private static IEnumerable<Canvas> TopCanvases()
                {
                    var found = new List<Canvas>();
                    foreach (var root in World.Objects.Where(o => o.transform.parent is null).ToArray())
                    {
                        Collect(root, found);
                    }

                    return found.OrderBy(canvas => canvas.sortingOrder);
                }

                private static void Collect(GameObject gameObject, List<Canvas> found)
                {
                    if (!gameObject.activeSelf)
                    {
                        return;
                    }

                    if (gameObject.GetComponent<Canvas>() is { } canvas)
                    {
                        if (canvas.enabled)
                        {
                            found.Add(canvas);
                        }

                        return;
                    }

                    foreach (var child in gameObject.transform.Children)
                    {
                        Collect(child.gameObject, found);
                    }
                }

                /// <summary>
                /// What a game object shows: a button, an input field or a scroll view as one thing; otherwise its text, then
                /// what's under it, side by side for a HorizontalLayoutGroup, all in a box if it has an image.
                /// </summary>
                private static List<Element> Elements(GameObject gameObject, List<Control> controls)
                {
                    if (!gameObject.activeSelf || gameObject.GetComponent<Canvas>() is { enabled: false })
                    {
                        return [];
                    }

                    if (Live<Button>(gameObject) is { } button)
                    {
                        return [ButtonElement(button, controls)];
                    }

                    if (Live<TMP_InputField>(gameObject) is { } field)
                    {
                        return [FieldElement(field, controls)];
                    }

                    if (Live<ScrollRect>(gameObject) is { } scroll)
                    {
                        return [ScrollElement(scroll, controls)];
                    }

                    var elements = new List<Element>();
                    if (Live<TMP_Text>(gameObject) is { } text)
                    {
                        elements.AddRange(TextElements(text));
                    }

                    var children = gameObject.transform.Children
                        .Select(child => Elements(child.gameObject, controls))
                        .Where(part => part.Count > 0)
                        .ToList();
                    if (Live<HorizontalLayoutGroup>(gameObject) is null)
                    {
                        elements.AddRange(children.SelectMany(part => part));
                    }
                    else if (children.Count > 0)
                    {
                        elements.Add(new Element(ElementKind.Row, string.Empty) { Children = children.Select(Cell).ToArray() });
                    }

                    if (elements.Count > 0 && Live<Image>(gameObject) is { color.a: > 0f } && gameObject.GetComponent<Canvas>() is null)
                    {
                        return [new Element(ElementKind.Panel, string.Empty) { Children = elements }];
                    }

                    return elements;
                }

                private static T? Live<T>(GameObject gameObject)
                    where T : Behaviour =>
                    gameObject.GetComponent<T>() is { enabled: true } found ? found : null;

                // Each child of a row takes one place in it: a button or some text as it is, anything bigger as a column.
                private static Element Cell(List<Element> part) =>
                    part is [{ Kind: ElementKind.Text or ElementKind.Paragraph or ElementKind.Title or ElementKind.Heading or ElementKind.Button or ElementKind.TextBox } single]
                        ? single
                        : new Element(ElementKind.Column, string.Empty) { Value = 1, Children = part };

                private static Element ButtonElement(Button button, List<Control> controls)
                {
                    var label = button.GetComponentsInChildren<TMP_Text>().FirstOrDefault(candidate => candidate.enabled) is { } text && Plain(text) is { Length: > 0 } words
                        ? words
                        : button.name;
                    var control = NewControl(controls, button.GetInstanceID(), label, button.IsInteractable(), button.Press, null, string.Empty);
                    return new Element(ElementKind.Button, label) { Control = control };
                }

                private static Element FieldElement(TMP_InputField field, List<Control> controls)
                {
                    var label = field.placeholder is TMP_Text { IsDestroyed: false, enabled: true } placeholder && Plain(placeholder) is { Length: > 0 } words
                        ? words
                        : field.name;
                    var control = NewControl(controls, field.GetInstanceID(), label, field.IsInteractable(), null, field.Submit, field.text);
                    return new Element(ElementKind.TextBox, label) { Control = control };
                }

                private static Element ScrollElement(ScrollRect scroll, List<Control> controls)
                {
                    var content = scroll.content is { IsDestroyed: false } holder
                        ? Elements(holder.gameObject, controls)
                        : scroll.transform.Children.SelectMany(child => Elements(child.gameObject, controls)).ToList();
                    return new Element(ElementKind.Scroll, string.Empty)
                    {
                        Children = content,
                        Value = scroll.Moves,
                        Position = scroll.verticalNormalizedPosition,
                    };
                }

                private static Control NewControl(List<Control> controls, int id, string label, bool enabled, Action? onPress, Action<string>? onChange, string value)
                {
                    var control = new Control(id, label, enabled, onPress, onChange, value);
                    controls.Add(control);
                    return control;
                }

                /// <summary>
                /// Text as the screen shows it: a title or heading if it's big, in its colour; otherwise a paragraph, in pieces
                /// when rich text gives parts of it colours of their own. Clear (alpha 0) or empty text shows nothing.
                /// </summary>
                private static IEnumerable<Element> TextElements(TMP_Text text)
                {
                    var color = Palette.Nearest(text.color);
                    var pieces = RichText.Pieces(Cased(text.text, text.fontStyle), color, text.richText);
                    var words = string.Concat(pieces.Select(piece => piece.Text));
                    if (text.color.a <= 0f || words.Trim().Length == 0)
                    {
                        yield break;
                    }

                    if (text.fontSize >= TitleSize)
                    {
                        yield return new Element(ElementKind.Title, words) { Color = color };
                    }
                    else if (text.fontSize >= HeadingSize)
                    {
                        yield return new Element(ElementKind.Heading, words) { Color = color };
                    }
                    else if (pieces.Select(piece => piece.Color).Distinct().Count() > 1)
                    {
                        yield return new Element(ElementKind.Paragraph, string.Empty) { Phrases = pieces };
                    }
                    else
                    {
                        yield return new Element(ElementKind.Text, words) { Color = pieces[0].Color };
                    }
                }

                /// <summary>A label's words, without its tags.</summary>
                private static string Plain(TMP_Text text) =>
                    string.Concat(RichText.Pieces(Cased(text.text, text.fontStyle), null, text.richText).Select(piece => piece.Text)).Trim();

                private static string Cased(string text, FontStyles style) =>
                    (style & (FontStyles.UpperCase | FontStyles.SmallCaps)) != 0 ? text.ToUpperInvariant()
                    : (style & FontStyles.LowerCase) != 0 ? text.ToLowerInvariant()
                    : text;
            }

            /// <summary>
            /// TextMeshPro's rich text, as far as Sharpen's screen can show it: color tags colour the text, br starts a new
            /// line, noparse shows tags as they're written, and the other tags TextMeshPro knows are left out. Anything else
            /// in angle brackets is shown as it is, as TextMeshPro does.
            /// </summary>
            internal static class RichText
            {
                private const string NoParseEnd = "</noparse>";

                private static readonly HashSet<string> s_looks = new(StringComparer.Ordinal)
                {
                    "b", "i", "u", "s", "size", "alpha", "mark", "font", "sup", "sub", "uppercase", "lowercase", "allcaps",
                    "smallcaps", "align", "indent", "nobr", "link", "style", "cspace", "mspace", "voffset", "line-height",
                    "margin", "width", "rotate", "pos", "sprite",
                };

                /// <summary>The text in pieces, each in one colour. Without rich text, it's one piece, tags and all.</summary>
                public static List<Phrase> Pieces(string text, ConsoleColor? color, bool rich)
                {
                    var pieces = new List<Phrase>();
                    if (!rich)
                    {
                        pieces.Add(new Phrase(text, color, null));
                        return pieces;
                    }

                    var outer = new Stack<ConsoleColor?>();
                    var current = color;
                    var piece = new StringBuilder();
                    for (var i = 0; i < text.Length; i++)
                    {
                        var end = text[i] == '<' ? text.IndexOf('>', i + 1) : -1;
                        if (end < 0 || !TryReadTag(text[(i + 1)..end], out var tag))
                        {
                            piece.Append(text[i]);
                            continue;
                        }

                        i = end;
                        switch (tag)
                        {
                            case { Name: "br", Closing: false }:
                                piece.Append('\n');
                                break;
                            case { Name: "noparse", Closing: false }:
                                var stop = text.IndexOf(NoParseEnd, end + 1, StringComparison.OrdinalIgnoreCase);
                                piece.Append(stop < 0 ? text[(end + 1)..] : text[(end + 1)..stop]);
                                i = stop < 0 ? text.Length : stop + NoParseEnd.Length - 1;
                                break;
                            case { Name: "color", Closing: true }:
                                Finish(pieces, piece, current);
                                current = outer.Count > 0 ? outer.Pop() : color;
                                break;
                            case { Name: "color" }:
                                Finish(pieces, piece, current);
                                outer.Push(current);
                                if (Palette.TryRead(tag.Value, out var named))
                                {
                                    current = named;
                                }

                                break;
                        }
                    }

                    Finish(pieces, piece, current);
                    if (pieces.Count == 0)
                    {
                        pieces.Add(new Phrase(string.Empty, color, null));
                    }

                    return pieces;
                }

                private static void Finish(List<Phrase> pieces, StringBuilder piece, ConsoleColor? color)
                {
                    if (piece.Length > 0)
                    {
                        pieces.Add(new Phrase(piece.ToString(), color, null));
                        piece.Clear();
                    }
                }

                // A tag is <name>, <name=value> or </name>; <#FF8000> is short for <color=#FF8000>.
                private static bool TryReadTag(string inside, out Tag tag)
                {
                    var closing = inside.StartsWith('/');
                    var body = closing ? inside[1..] : inside;
                    if (!closing && body.StartsWith('#'))
                    {
                        tag = new Tag("color", body, Closing: false);
                        return true;
                    }

                    var equals = body.IndexOf('=');
                    var name = (equals < 0 ? body : body[..equals]).Trim().ToLowerInvariant();
                    var value = equals < 0 ? string.Empty : body[(equals + 1)..].Trim().Trim('"');
                    tag = new Tag(name, value, closing);
                    return name is "br" or "noparse" or "color" || s_looks.Contains(name);
                }

                private readonly record struct Tag(string Name, string Value, bool Closing);
            }

            /// <summary>
            /// Colours as Sharpen's screen shows them: the nearest of the console's 16. Sharpen's screen is dark, so white
            /// and black text both show in the screen's own text colour.
            /// </summary>
            internal static class Palette
            {
                private static readonly (ConsoleColor Color, int R, int G, int B)[] s_console =
                [
                    (ConsoleColor.Black, 0, 0, 0),
                    (ConsoleColor.DarkBlue, 0, 0, 128),
                    (ConsoleColor.DarkGreen, 0, 128, 0),
                    (ConsoleColor.DarkCyan, 0, 128, 128),
                    (ConsoleColor.DarkRed, 128, 0, 0),
                    (ConsoleColor.DarkMagenta, 128, 0, 128),
                    (ConsoleColor.DarkYellow, 128, 128, 0),
                    (ConsoleColor.Gray, 192, 192, 192),
                    (ConsoleColor.DarkGray, 128, 128, 128),
                    (ConsoleColor.Blue, 0, 0, 255),
                    (ConsoleColor.Green, 0, 255, 0),
                    (ConsoleColor.Cyan, 0, 255, 255),
                    (ConsoleColor.Red, 255, 0, 0),
                    (ConsoleColor.Magenta, 255, 0, 255),
                    (ConsoleColor.Yellow, 255, 255, 0),
                    (ConsoleColor.White, 255, 255, 255),
                ];

                // The colour names TextMeshPro's rich text knows.
                private static readonly Dictionary<string, (int R, int G, int B)> s_named = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["black"] = (0, 0, 0),
                    ["blue"] = (0, 0, 255),
                    ["green"] = (0, 255, 0),
                    ["orange"] = (255, 128, 0),
                    ["purple"] = (160, 32, 240),
                    ["red"] = (255, 0, 0),
                    ["white"] = (255, 255, 255),
                    ["yellow"] = (255, 255, 0),
                };

                public static ConsoleColor? Nearest(Color color) =>
                    Nearest((Channel(color.r), Channel(color.g), Channel(color.b)));

                /// <summary>A rich text colour: a name such as red, or #RGB, #RGBA, #RRGGBB or #RRGGBBAA.</summary>
                public static bool TryRead(string value, out ConsoleColor? color)
                {
                    if (s_named.TryGetValue(value, out var named) || TryReadHex(value, out named))
                    {
                        color = Nearest(named);
                        return true;
                    }

                    color = null;
                    return false;
                }

                private static ConsoleColor? Nearest((int R, int G, int B) wanted)
                {
                    var nearest = s_console.MinBy(entry =>
                        (entry.R - wanted.R) * (entry.R - wanted.R) + (entry.G - wanted.G) * (entry.G - wanted.G) + (entry.B - wanted.B) * (entry.B - wanted.B));
                    return nearest.Color is ConsoleColor.Black or ConsoleColor.White ? null : nearest.Color;
                }

                private static int Channel(float value) => (int)Math.Round(Math.Clamp(value, 0f, 1f) * 255f);

                private static bool TryReadHex(string value, out (int R, int G, int B) color)
                {
                    color = default;
                    var digits = value.StartsWith('#') ? value[1..] : string.Empty;
                    if (digits.Length is 3 or 4)
                    {
                        digits = string.Concat(digits.Select(digit => new string(digit, 2)));
                    }

                    if (digits.Length is not (6 or 8)
                        || !int.TryParse(digits[..6], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var number))
                    {
                        return false;
                    }

                    color = ((number >> 16) & 0xFF, (number >> 8) & 0xFF, number & 0xFF);
                    return true;
                }
            }
        }
        """;
}
