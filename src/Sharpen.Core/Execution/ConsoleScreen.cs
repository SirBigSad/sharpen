using System.Text;

namespace Sharpen.Core.Execution;

/// <summary>How a character on the console looks: its colours, and whether the program wrote it, the learner typed it, and so on.</summary>
public readonly record struct CellStyle(OutputKind Kind, ConsoleColor Foreground, ConsoleColor Background)
{
    /// <summary>A console's usual colours, light grey on black. The app draws them as its normal text.</summary>
    public const ConsoleColor DefaultForeground = ConsoleColor.Gray;

    public const ConsoleColor DefaultBackground = ConsoleColor.Black;

    public static CellStyle Plain(OutputKind kind) => new(kind, DefaultForeground, DefaultBackground);
}

/// <summary>A stretch of console text in one style, ready to draw.</summary>
public sealed record ScreenRun(string Text, CellStyle Style);

/// <summary>
/// What a program's console shows right now: rows of styled characters and a cursor, like a terminal. Text goes
/// wherever the cursor is, so a program can draw anywhere and redraw in place, and clearing empties it. The oldest
/// rows scroll away after <see cref="MaxRows"/>. Not thread-safe: <see cref="RunSession"/> guards it.
/// </summary>
internal sealed class ConsoleScreen
{
    public const int MaxRows = 2000;
    public const int MaxColumns = 500;

    private const int TabWidth = 8;

    private readonly List<List<Cell>> _rows = [];
    private int _row;
    private int _column;

    public (int Left, int Top) Cursor => (_column, _row);

    /// <summary>The colour the whole screen was filled with when it was last cleared.</summary>
    public ConsoleColor Background { get; private set; } = CellStyle.DefaultBackground;

    public void MoveCursor(int left, int top)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(left);
        ArgumentOutOfRangeException.ThrowIfNegative(top);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(left, MaxColumns);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(top, MaxRows);
        _column = left;
        _row = top;
    }

    public void Write(string text, CellStyle style)
    {
        foreach (var character in text)
        {
            switch (character)
            {
                case '\n':
                    NewLine();
                    break;
                case '\r':
                    _column = 0;
                    break;
                case '\t':
                    do
                    {
                        Put(' ', style);
                    }
                    while (_column % TabWidth != 0);
                    break;
                case '\b':
                    _column = Math.Max(0, _column - 1);
                    break;
                case '\a':
                    break;
                default:
                    Put(character, style);
                    break;
            }
        }
    }

    /// <summary>Empties the screen and fills it with a colour, as Console.Clear does after setting BackgroundColor.</summary>
    public void Clear(ConsoleColor background)
    {
        _rows.Clear();
        _row = 0;
        _column = 0;
        Background = background;
    }

    /// <summary>The screen as runs of same-looking text, rows joined by newlines.</summary>
    public IReadOnlyList<ScreenRun> ToRuns()
    {
        var runs = new List<ScreenRun>();
        var text = new StringBuilder();
        CellStyle? current = null;

        void Add(char character, CellStyle style)
        {
            if (current is { } open && open != style)
            {
                runs.Add(new ScreenRun(text.ToString(), open));
                text.Clear();
            }

            current = style;
            text.Append(character);
        }

        for (var row = 0; row < _rows.Count; row++)
        {
            if (row > 0)
            {
                // A line break keeps the text colour going but never carries a background colour onto the next row.
                Add('\n', current is { } style ? style with { Background = CellStyle.DefaultBackground } : CellStyle.Plain(OutputKind.Standard));
            }

            foreach (var cell in _rows[row])
            {
                Add(cell.Character, cell.Style);
            }
        }

        if (current is { } last)
        {
            runs.Add(new ScreenRun(text.ToString(), last));
        }

        return runs;
    }

    public override string ToString() =>
        string.Join('\n', _rows.Select(row => new string(row.Select(cell => cell.Character).ToArray())));

    private void Put(char character, CellStyle style)
    {
        if (_column >= MaxColumns)
        {
            NewLine();
        }

        var row = RowAt(_row);
        while (row.Count < _column)
        {
            row.Add(Cell.Blank);
        }

        var cell = new Cell(character, style);
        if (_column < row.Count)
        {
            row[_column] = cell;
        }
        else
        {
            row.Add(cell);
        }

        _column++;
    }

    private void NewLine()
    {
        RowAt(_row);
        _column = 0;
        if (_row == MaxRows - 1)
        {
            _rows.RemoveAt(0);
        }
        else
        {
            _row++;
        }

        RowAt(_row);
    }

    private List<Cell> RowAt(int index)
    {
        while (_rows.Count <= index)
        {
            _rows.Add([]);
        }

        return _rows[index];
    }

    private readonly record struct Cell(char Character, CellStyle Style)
    {
        public static Cell Blank { get; } = new(' ', CellStyle.Plain(OutputKind.Standard));
    }
}
