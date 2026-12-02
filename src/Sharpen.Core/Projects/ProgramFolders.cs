namespace Sharpen.Core.Projects;

/// <summary>
/// Each project's own folder for the files its program writes, such as save games. It's the program's current
/// directory while it runs, so <c>File.WriteAllText("save.json", …)</c> works the same on a phone and a PC, and the
/// project's data files are put there before each run.
/// </summary>
public sealed class ProgramFolders(string root)
{
    public string For(string projectId)
    {
        if (!CodeProject.IsValidId(projectId))
        {
            throw new ArgumentException($"\"{projectId}\" isn't a project id.", nameof(projectId));
        }

        return Path.Combine(root, projectId);
    }

    /// <summary>Deletes everything the project's program has saved. Its data files come back on the next run.</summary>
    public void Clear(string projectId)
    {
        var folder = For(projectId);
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
