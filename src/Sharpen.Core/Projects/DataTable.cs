using System.Text;
using System.Text.Json;

namespace Sharpen.Core.Projects;

/// <summary>What kind of value a table cell holds. In a CSV file everything is text.</summary>
public enum CellKind
{
    /// <summary>Not in the record at all.</summary>
    Missing,
    Text,
    Number,
    Boolean,
    Null,
}

/// <summary>One value in a data table: as the learner sees and types it, and what kind of value it is.</summary>
public readonly record struct DataCell(string Value, CellKind Kind);

/// <summary>
/// A data file as a table, for editing game data such as items or enemies on a small screen: a JSON list of records
/// with simple values, or a CSV file whose first line names the columns. Each record is a row and each field a
/// column. Changes are written back in the file's own format.
/// </summary>
public sealed class DataTable
{
    private const string ListOfRecords = "The table shows a list of records, written [ { ... }, { ... } ].";

    private readonly List<string> _columns;
    private readonly List<DataCell[]> _rows;
    private readonly bool _isCsv;
    private readonly string _original;

    private DataTable(List<string> columns, List<DataCell[]> rows, bool isCsv, string original)
    {
        _columns = columns;
        _rows = rows;
        _isCsv = isCsv;
        _original = original;
    }

    public IReadOnlyList<string> Columns => _columns;

    public int RowCount => _rows.Count;

    public DataCell this[int row, int column] => _rows[row][column];

    public static bool CanOpen(string fileName) => JsonFiles.IsJson(fileName) || IsCsv(fileName);

    /// <summary>The file as a table, or null with the reason when it can't be shown as one.</summary>
    public static DataTable? Open(string fileName, string text, out string? whyNot)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        ArgumentNullException.ThrowIfNull(text);

        whyNot = null;
        if (IsCsv(fileName))
        {
            return OpenCsv(text, ref whyNot);
        }

        if (!JsonFiles.IsJson(fileName))
        {
            whyNot = "Only JSON and CSV files can be shown as a table.";
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(text);
            return OpenJson(document.RootElement, text, ref whyNot);
        }
        catch (JsonException)
        {
            whyNot = "This isn't valid JSON yet. Fix the problem in the text view first.";
            return null;
        }
    }

    /// <summary>Changes a cell. Returns why the value won't do, such as a word where a number goes, or null once it's set.</summary>
    public string? Set(int row, int column, string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (_isCsv)
        {
            _rows[row][column] = new DataCell(value, CellKind.Text);
            return null;
        }

        var name = _columns[column];
        var kind = _rows[row][column].Kind is CellKind.Missing or CellKind.Null ? KindOf(column) : _rows[row][column].Kind;
        var trimmed = value.Trim();
        DataCell? cell = kind switch
        {
            CellKind.Text => new DataCell(value, CellKind.Text),
            _ when trimmed.Length == 0 => new DataCell(string.Empty, CellKind.Missing),
            CellKind.Number => IsNumber(trimmed) ? new DataCell(trimmed, CellKind.Number) : null,
            CellKind.Boolean => bool.TryParse(trimmed, out var flag) ? Boolean(flag) : null,
            _ => Guess(value),
        };
        if (cell is not { } set)
        {
            return kind == CellKind.Number
                ? $"{name} needs a number, like 12 or 2.5."
                : $"{name} needs true or false.";
        }

        _rows[row][column] = set;
        return null;
    }

    /// <summary>Adds an empty row at the end.</summary>
    public void AddRow() =>
        _rows.Add([.. _columns.Select(_ => new DataCell(string.Empty, _isCsv ? CellKind.Text : CellKind.Missing))]);

    public void RemoveRow(int row) => _rows.RemoveAt(row);

    /// <summary>The file's text with the table's changes, in its own format.</summary>
    public string Write() => _isCsv ? WriteCsv() : JsonFiles.Write(WriteJson, _original);

    private static bool IsCsv(string fileName) => fileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase);

    private static DataTable? OpenJson(JsonElement root, string text, ref string? whyNot)
    {
        if (root.ValueKind != JsonValueKind.Array || root.EnumerateArray().Any(item => item.ValueKind != JsonValueKind.Object))
        {
            whyNot = $"{ListOfRecords} This file holds something else.";
            return null;
        }

        var columns = new List<string>();
        var records = new List<Dictionary<string, DataCell>>();
        foreach (var item in root.EnumerateArray())
        {
            var record = new Dictionary<string, DataCell>(StringComparer.Ordinal);
            foreach (var property in item.EnumerateObject())
            {
                if (property.Value.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
                {
                    var holds = property.Value.ValueKind == JsonValueKind.Array ? "a list" : "a group of values";
                    whyNot = $"A table can only show simple values, and {property.Name} holds {holds}. Use the text view for this file.";
                    return null;
                }

                if (!columns.Contains(property.Name))
                {
                    columns.Add(property.Name);
                }

                record[property.Name] = Read(property.Value);
            }

            records.Add(record);
        }

        var rows = records
            .Select(record => columns.Select(c => record.GetValueOrDefault(c, new DataCell(string.Empty, CellKind.Missing))).ToArray())
            .ToList();
        return new DataTable(columns, rows, isCsv: false, text);
    }

    private static DataCell Read(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => new DataCell(value.GetString()!, CellKind.Text),
        JsonValueKind.Number => new DataCell(value.GetRawText(), CellKind.Number),
        JsonValueKind.True => Boolean(true),
        JsonValueKind.False => Boolean(false),
        _ => new DataCell(string.Empty, CellKind.Null),
    };

    private static DataTable? OpenCsv(string text, ref string? whyNot)
    {
        var lines = CsvLines(text, out var unclosedQuote);
        if (unclosedQuote)
        {
            whyNot = "A quote in this file is never closed. Fix it in the text view first.";
            return null;
        }

        if (lines.Count == 0)
        {
            whyNot = "This file is empty. Its first line names the columns, like name,damage,price.";
            return null;
        }

        var columns = lines[0];
        if (lines.FindIndex(1, line => line.Count > columns.Count) is var wide and > 0)
        {
            whyNot = $"Line {wide + 1} has more values than the first line has column names.";
            return null;
        }

        var rows = lines.Skip(1)
            .Select(line => columns.Select((_, i) => new DataCell(i < line.Count ? line[i] : string.Empty, CellKind.Text)).ToArray())
            .ToList();
        return new DataTable(columns, rows, isCsv: true, text);
    }

    // CSV as most programs write it: commas between values, quotes around values with commas, quotes or line
    // breaks in them, and a doubled quote for a quote.
    private static List<List<string>> CsvLines(string text, out bool unclosedQuote)
    {
        var lines = new List<List<string>>();
        var line = new List<string>();
        var value = new StringBuilder();
        var quoted = false;
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (quoted)
            {
                if (c != '"')
                {
                    value.Append(c);
                }
                else if (i + 1 < text.Length && text[i + 1] == '"')
                {
                    value.Append('"');
                    i++;
                }
                else
                {
                    quoted = false;
                }
            }
            else if (c == '"')
            {
                quoted = true;
            }
            else if (c == ',')
            {
                line.Add(value.ToString());
                value.Clear();
            }
            else if (c == '\n')
            {
                line.Add(value.ToString());
                value.Clear();
                lines.Add(line);
                line = [];
            }
            else if (c != '\r')
            {
                value.Append(c);
            }
        }

        if (value.Length > 0 || line.Count > 0)
        {
            line.Add(value.ToString());
            lines.Add(line);
        }

        unclosedQuote = quoted;
        return lines;
    }

    private string WriteCsv()
    {
        var newLine = _original.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var lines = new[] { _columns.Select(Quote) }
            .Concat(_rows.Select(row => row.Select(cell => Quote(cell.Value))))
            .Select(values => string.Join(',', values));
        var csv = string.Join(newLine, lines);
        return _original.EndsWith('\n') ? csv + newLine : csv;
    }

    private static string Quote(string value) =>
        value.IndexOfAny([',', '"', '\n', '\r']) >= 0 || value != value.Trim()
            ? $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\""
            : value;

    private void WriteJson(Utf8JsonWriter writer)
    {
        writer.WriteStartArray();
        foreach (var row in _rows)
        {
            writer.WriteStartObject();
            for (var column = 0; column < _columns.Count; column++)
            {
                var name = _columns[column];
                var cell = row[column];
                switch (cell.Kind)
                {
                    case CellKind.Text:
                        writer.WriteString(name, cell.Value);
                        break;
                    case CellKind.Number:
                        writer.WritePropertyName(name);
                        writer.WriteRawValue(cell.Value);
                        break;
                    case CellKind.Boolean:
                        writer.WriteBoolean(name, cell.Value == "true");
                        break;
                    case CellKind.Null:
                        writer.WriteNull(name);
                        break;
                }
            }

            writer.WriteEndObject();
        }

        writer.WriteEndArray();
    }

    // The kind most of a column's values are, for a cell with no value of its own yet.
    private CellKind KindOf(int column) =>
        _rows.Select(row => row[column].Kind)
            .Where(kind => kind is not (CellKind.Missing or CellKind.Null))
            .GroupBy(kind => kind)
            .OrderByDescending(group => group.Count())
            .Select(group => group.Key)
            .FirstOrDefault(CellKind.Missing);

    // A value typed into a column that has none yet: a number, true or false, null, or else text.
    private static DataCell Guess(string value)
    {
        var trimmed = value.Trim();
        return IsNumber(trimmed) ? new DataCell(trimmed, CellKind.Number)
            : bool.TryParse(trimmed, out var flag) ? Boolean(flag)
            : trimmed == "null" ? new DataCell(string.Empty, CellKind.Null)
            : new DataCell(value, CellKind.Text);
    }

    private static DataCell Boolean(bool value) => new(value ? "true" : "false", CellKind.Boolean);

    // A number as JSON writes it: 12, -3, 2.5 or 1e6, but not 1,000 or .5.
    private static bool IsNumber(string text)
    {
        try
        {
            using var document = JsonDocument.Parse(text);
            return document.RootElement.ValueKind == JsonValueKind.Number;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
