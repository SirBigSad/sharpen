namespace Sharpen.Core.Execution;

/// <summary>
/// A program's current directory for one run. Programs run one at a time, so while one runs the process's current
/// directory is its folder; afterwards the old one comes back, and a throwaway folder is deleted.
/// </summary>
internal sealed class WorkingFolder
{
    private readonly string _previous;
    private readonly string _path;
    private readonly bool _temporary;

    private WorkingFolder(string previous, string path, bool temporary)
    {
        _previous = previous;
        _path = path;
        _temporary = temporary;
    }

    /// <summary>Makes the folder the current directory, after creating it and writing the files into it.</summary>
    /// <param name="path">The folder, or <see langword="null"/> for a new, empty one that's deleted on leaving.</param>
    /// <param name="files">Paths relative to the folder, and their text. Existing files with those names are replaced.</param>
    public static WorkingFolder Enter(string? path, IReadOnlyDictionary<string, string> files)
    {
        var temporary = path is null;
        var folder = Path.GetFullPath(path ?? Path.Combine(Path.GetTempPath(), "sharpen-run-" + Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(folder);
        foreach (var (relativePath, text) in files)
        {
            WriteInside(folder, relativePath, text);
        }

        var previous = Environment.CurrentDirectory;
        Environment.CurrentDirectory = folder;
        return new WorkingFolder(previous, folder, temporary);
    }

    public void Leave()
    {
        try
        {
            Environment.CurrentDirectory = _previous;
            if (_temporary)
            {
                Directory.Delete(_path, recursive: true);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Tidying up is best effort: a leftover temporary folder does no harm.
        }
    }

    private static void WriteInside(string folder, string relativePath, string text)
    {
        var path = Path.GetFullPath(Path.Combine(folder, relativePath));
        if (!path.StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"\"{relativePath}\" is outside the program's folder.");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }
}
