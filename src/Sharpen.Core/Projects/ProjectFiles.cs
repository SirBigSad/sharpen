namespace Sharpen.Core.Projects;

/// <summary>What a project can hold: C# code, and data files its program can read, such as game content in JSON.</summary>
public static class ProjectFiles
{
    public static readonly IReadOnlyList<string> DataExtensions = [".json", ".txt", ".csv", ".md", ".xml"];

    public static bool IsCode(string name) => name.EndsWith(".cs", StringComparison.OrdinalIgnoreCase);

    public static bool IsData(string name) => DataExtensions.Any(extension => name.EndsWith(extension, StringComparison.OrdinalIgnoreCase));

    /// <summary>Why a file name won't do, in plain English, or <see langword="null"/> when it's fine.</summary>
    public static string? Problem(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (!IsCode(name) && !IsData(name))
        {
            return "Use .cs for code, or .json, .txt, .csv, .md or .xml for data.";
        }

        var segments = name.Split('/');
        if (name.IndexOfAny(['\\', ':', '*', '?', '"', '<', '>', '|']) >= 0 || segments.Any(s => s.Length == 0 || s is "." or ".."))
        {
            return "Use letters, numbers, dots and slashes only.";
        }

        return null;
    }
}
