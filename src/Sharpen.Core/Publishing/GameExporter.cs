using System.IO.Compression;
using Sharpen.Core.Compilation;
using Sharpen.Core.Packages;
using Sharpen.Core.Projects;

namespace Sharpen.Core.Publishing;

/// <summary>
/// What exporting needs from the installed Windows app. Sharpen for Windows carries its own copy of .NET, so an
/// exported game can carry the same one and run on any Windows PC without installing anything.
/// </summary>
/// <param name="AppDirectory">The folder Sharpen runs from: the .NET runtime files, and for a game window, all of Sharpen.</param>
/// <param name="AppName">Sharpen's own name there, as in its .exe, .deps.json (the runtime's file list) and .runtimeconfig.json.</param>
/// <param name="AppHostPath">The .NET launcher template (apphost.exe) that becomes a console game's .exe.</param>
public sealed record ExportRuntime(string AppDirectory, string AppName, string AppHostPath);

/// <summary>How an export went: where the game and its zip are, or the compile problems that stopped it.</summary>
public sealed record ExportResult(string? Folder, string? ZipFile, IReadOnlyList<CodeDiagnostic> Problems)
{
    public bool Succeeded => Folder is not null;
}

/// <summary>The kind of Windows game an export makes.</summary>
public enum GameStyle
{
    /// <summary>
    /// A window that shows the game exactly as Sharpen's run screen does: pages with colours, tips and buttons, and the
    /// console. It carries a copy of Sharpen to do that, so it's the bigger download.
    /// </summary>
    Window,

    /// <summary>A console program: a small download, with pages shown as numbered text menus.</summary>
    Console,
}

/// <summary>
/// Exports a project as a Windows game anyone can play, with nothing to install: a folder with Game.exe, everything it
/// needs, the project's packages and data files, and the same folder zipped to share.
/// </summary>
public sealed class GameExporter(ICSharpCompiler compiler)
{
    /// <summary>A name that works as a file name and an assembly name: "Dice roller" becomes "DiceRoller".</summary>
    public static string GameName(string projectName)
    {
        ArgumentNullException.ThrowIfNull(projectName);

        var words = projectName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(word => new string(word.Where(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-').ToArray()))
            .Where(word => word.Length > 0)
            .Select(word => char.ToUpperInvariant(word[0]) + word[1..]);
        var name = string.Concat(words);
        return name.Length == 0 ? "Game" : char.IsAsciiDigit(name[0]) ? "Game" + name : name;
    }

    /// <summary>
    /// Builds the game into <c>exportsFolder/Name</c>, starting from an empty folder, and zips it to
    /// <c>exportsFolder/Name.zip</c>. The packages are the project's, restored on this PC, so their files for Windows
    /// are on hand.
    /// </summary>
    public ExportResult Export(
        CodeProject project,
        ResolvedPackages packages,
        ExportRuntime runtime,
        string exportsFolder,
        GameStyle style,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(packages);
        ArgumentNullException.ThrowIfNull(runtime);

        // A game window runs its program inside its copy of Sharpen, compiled just as a run in Sharpen is.
        var name = GameName(project.Name);
        var compiled = style == GameStyle.Window
            ? compiler.Compile(project.ToSources(), packages, cancellationToken)
            : compiler.CompileStandalone(project.ToSources(), name, packages, cancellationToken);
        if (!compiled.Succeeded)
        {
            return new ExportResult(null, null, compiled.Diagnostics);
        }

        var folder = Path.Combine(exportsFolder, name);
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }

        Directory.CreateDirectory(folder);
        if (style == GameStyle.Window)
        {
            WindowGame.Write(project.Name, compiled.Image!, packages, runtime, folder, name);
        }
        else
        {
            ConsoleGame.Write(compiled.Image!, packages, runtime, folder, name);
        }

        foreach (var (path, text) in project.DataFiles())
        {
            var target = Path.Combine(folder, path);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.WriteAllText(target, text);
        }

        cancellationToken.ThrowIfCancellationRequested();
        var zip = folder + ".zip";
        File.Delete(zip);
        ZipFile.CreateFromDirectory(folder, zip, CompressionLevel.Optimal, includeBaseDirectory: true);
        return new ExportResult(folder, zip, compiled.Diagnostics);
    }
}
