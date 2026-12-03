using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Sharpen.Core.Compilation;

namespace Sharpen.Core.Projects;

/// <summary>
/// A project's JSON data files: checked as a program reading them with <c>System.Text.Json</c> would read them,
/// and tidied the way Visual Studio lays JSON out.
/// </summary>
public static class JsonFiles
{
    /// <summary>The id that JSON problems carry among the compiler's.</summary>
    public const string ProblemId = "JSON";

    public static bool IsJson(string name) => name.EndsWith(".json", StringComparison.OrdinalIgnoreCase);

    /// <summary>What's wrong in each JSON file, at the place it goes wrong.</summary>
    public static IReadOnlyList<CodeDiagnostic> Check(IReadOnlyDictionary<string, string> files)
    {
        ArgumentNullException.ThrowIfNull(files);

        var problems = new List<CodeDiagnostic>();
        foreach (var (name, text) in files.Where(f => IsJson(f.Key)))
        {
            try
            {
                using var _ = JsonDocument.Parse(text);
            }
            catch (JsonException exception)
            {
                problems.Add(new CodeDiagnostic(
                    ProblemId,
                    IssueSeverity.Error,
                    $"This isn't valid JSON, so a program can't read it: {Describe(exception)}",
                    name,
                    (int)(exception.LineNumber ?? 0) + 1,
                    (int)(exception.BytePositionInLine ?? 0) + 1));
            }
        }

        return problems;
    }

    /// <summary>The JSON laid out tidily, or null when it isn't valid JSON yet.</summary>
    public static string? Tidy(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        try
        {
            using var document = JsonDocument.Parse(text);
            return Write(document.RootElement.WriteTo, text);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// Writes JSON indented by two spaces, with letters like é kept as they are, in the line endings of the text it
    /// replaces, and ending with a line break if that did.
    /// </summary>
    internal static string Write(Action<Utf8JsonWriter> write, string replacing)
    {
        var newLine = replacing.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions
        {
            Indented = true,
            NewLine = newLine,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        }))
        {
            write(writer);
        }

        var json = Encoding.UTF8.GetString(stream.ToArray());
        return replacing.EndsWith('\n') ? json + newLine : json;
    }

    // System.Text.Json's message, without the position it adds at the end: the problem carries that.
    private static string Describe(JsonException exception)
    {
        var message = exception.Message;
        var position = message.IndexOf(" LineNumber:", StringComparison.Ordinal);
        return position < 0 ? message : message[..position];
    }
}
