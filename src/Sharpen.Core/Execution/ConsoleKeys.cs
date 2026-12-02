namespace Sharpen.Core.Execution;

/// <summary>
/// Turns a key press, named the way a browser or a person names it, into what Console.ReadKey returns. A name is a
/// single character ("w", "W", "7"), a browser key name ("ArrowUp", "Enter", "Escape") or a ConsoleKey name
/// ("UpArrow", "Spacebar", "F5").
/// </summary>
public static class ConsoleKeys
{
    private static readonly Dictionary<string, (ConsoleKey Key, char Character)> Named = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Enter"] = (ConsoleKey.Enter, '\r'),
        ["Escape"] = (ConsoleKey.Escape, '\u001b'),
        ["Esc"] = (ConsoleKey.Escape, '\u001b'),
        ["Backspace"] = (ConsoleKey.Backspace, '\b'),
        ["Tab"] = (ConsoleKey.Tab, '\t'),
        ["Space"] = (ConsoleKey.Spacebar, ' '),
        ["Spacebar"] = (ConsoleKey.Spacebar, ' '),
        ["ArrowUp"] = (ConsoleKey.UpArrow, '\0'),
        ["ArrowDown"] = (ConsoleKey.DownArrow, '\0'),
        ["ArrowLeft"] = (ConsoleKey.LeftArrow, '\0'),
        ["ArrowRight"] = (ConsoleKey.RightArrow, '\0'),
    };

    /// <summary>A key pressed on its own, without Shift, Alt or Ctrl (a capital letter still counts as Shift).</summary>
    public static bool TryParse(string name, out ConsoleKeyInfo key) =>
        TryCreate(name, shift: false, alt: false, control: false, out key);

    public static bool TryCreate(string name, bool shift, bool alt, bool control, out ConsoleKeyInfo key)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (Named.TryGetValue(name, out var named))
        {
            key = new ConsoleKeyInfo(named.Character, named.Key, shift, alt, control);
            return true;
        }

        if (name.Length == 1)
        {
            var character = name[0];
            key = new ConsoleKeyInfo(character, KeyFor(character), shift || char.IsUpper(character), alt, control);
            return true;
        }

        // Every other ConsoleKey by name: F1 to F12, Home, End, PageUp, Delete and so on.
        if (Enum.TryParse<ConsoleKey>(name, ignoreCase: true, out var consoleKey) && !char.IsAsciiDigit(name[0]) && Enum.IsDefined(consoleKey))
        {
            key = new ConsoleKeyInfo('\0', consoleKey, shift, alt, control);
            return true;
        }

        key = default;
        return false;
    }

    private static ConsoleKey KeyFor(char character) => character switch
    {
        >= 'a' and <= 'z' => ConsoleKey.A + (character - 'a'),
        >= 'A' and <= 'Z' => ConsoleKey.A + (character - 'A'),
        >= '0' and <= '9' => ConsoleKey.D0 + (character - '0'),
        ' ' => ConsoleKey.Spacebar,
        '+' => ConsoleKey.OemPlus,
        '-' => ConsoleKey.OemMinus,
        ',' => ConsoleKey.OemComma,
        '.' => ConsoleKey.OemPeriod,
        _ => default,
    };
}
