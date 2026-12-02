using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Sharpen.Core.Compilation;
using Sharpen.Core.Projects;

namespace Sharpen.Core.Publishing;

/// <summary>
/// What exporting needs from the installed Windows app. Sharpen for Windows carries its own copy of .NET, so an
/// exported game can carry the same one and run on any Windows PC without installing anything.
/// </summary>
/// <param name="AppDirectory">The folder Sharpen runs from, holding the .NET runtime files.</param>
/// <param name="AppName">Sharpen's own name there, for its .deps.json (the runtime's file list) and .runtimeconfig.json.</param>
/// <param name="AppHostPath">The .NET launcher template (apphost.exe) that becomes the game's .exe.</param>
public sealed record ExportRuntime(string AppDirectory, string AppName, string AppHostPath);

/// <summary>How an export went: where the game and its zip are, or the compile problems that stopped it.</summary>
public sealed record ExportResult(string? Folder, string? ZipFile, IReadOnlyList<CodeDiagnostic> Problems)
{
    public bool Succeeded => Folder is not null;
}

/// <summary>
/// Exports a project as a Windows game anyone can play: a folder with Game.exe, the compiled game, the .NET runtime
/// and the project's data files, and the same folder zipped to share. The game runs in a real console, so colours,
/// key presses and the rest of System.Console work as they do in Sharpen.
/// </summary>
public sealed class GameExporter(ICSharpCompiler compiler)
{
    /// <summary>
    /// The text an unwritten apphost.exe holds where its program's file name goes: the SHA-256 of "foobar". The .NET
    /// SDK writes the name over it in the same way.
    /// </summary>
    private const string AppNamePlaceholder = "c3ab8ff13720e8ad9047dd39466b3c8974e592c2fa383d4a3960714caef0c4f2";

    private const string RuntimeName = "Microsoft.NETCore.App";

    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true };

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

    /// <summary>Builds the game into <c>exportsFolder/Name</c> and zips it to <c>exportsFolder/Name.zip</c>.</summary>
    public ExportResult Export(CodeProject project, ExportRuntime runtime, string exportsFolder, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(runtime);

        var name = GameName(project.Name);
        var compiled = compiler.CompileStandalone(project.ToSources(), name, cancellationToken);
        if (!compiled.Succeeded)
        {
            return new ExportResult(null, null, compiled.Diagnostics);
        }

        var folder = Path.Combine(exportsFolder, name);
        Directory.CreateDirectory(folder);
        var version = CopyRuntime(runtime, folder);
        File.WriteAllBytes(Path.Combine(folder, name + ".dll"), compiled.Image!);
        File.WriteAllText(Path.Combine(folder, name + ".runtimeconfig.json"), RuntimeConfig(version));
        File.WriteAllBytes(Path.Combine(folder, name + ".exe"), Launcher(File.ReadAllBytes(runtime.AppHostPath), name + ".dll"));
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

    /// <summary>
    /// The game's .exe: the apphost template with the game's .dll name written into it. It starts as a console
    /// program, so the game gets a console window of its own.
    /// </summary>
    internal static byte[] Launcher(byte[] appHost, string dllName)
    {
        var placeholder = Encoding.UTF8.GetBytes(AppNamePlaceholder);
        var at = appHost.AsSpan().IndexOf(placeholder);
        if (at < 0 || appHost.AsSpan(at + 1).IndexOf(placeholder) >= 0)
        {
            throw new InvalidOperationException("The launcher template isn't a fresh apphost.exe, so the game's name can't be written into it.");
        }

        var launcher = (byte[])appHost.Clone();
        var nameBytes = Encoding.UTF8.GetBytes(dllName);
        launcher.AsSpan(at, placeholder.Length).Clear();
        nameBytes.CopyTo(launcher, at);
        return launcher;
    }

    /// <summary>Copies the .NET runtime that Sharpen runs on, as its .deps.json lists it, and returns its version.</summary>
    private static string CopyRuntime(ExportRuntime runtime, string folder)
    {
        var deps = JsonNode.Parse(File.ReadAllText(Path.Combine(runtime.AppDirectory, runtime.AppName + ".deps.json")))
            ?? throw new InvalidOperationException("Sharpen's list of runtime files is empty.");
        var target = deps["runtimeTarget"]?["name"]?.GetValue<string>() ?? throw new InvalidOperationException("Sharpen's list of runtime files has no target.");
        var runtimePack = deps["targets"]?[target]?.AsObject()
            .FirstOrDefault(library => library.Key.StartsWith($"runtimepack.{RuntimeName}.Runtime.", StringComparison.Ordinal));
        if (runtimePack is not { Value: { } pack } found)
        {
            throw new InvalidOperationException("This copy of Sharpen doesn't carry its own .NET runtime, so it can't export games.");
        }

        var files = new[] { "runtime", "native" }
            .SelectMany(kind => pack[kind]?.AsObject().Select(file => file.Key) ?? [])
            .Concat(["hostfxr.dll", "hostpolicy.dll"])
            .Select(Path.GetFileName)
            .Distinct(StringComparer.OrdinalIgnoreCase);
        foreach (var file in files)
        {
            var source = Path.Combine(runtime.AppDirectory, file!);
            if (File.Exists(source))
            {
                File.Copy(source, Path.Combine(folder, file!), overwrite: true);
            }
        }

        // The library is named "runtimepack.Microsoft.NETCore.App.Runtime.win-x64/10.0.1".
        return found.Key[(found.Key.IndexOf('/', StringComparison.Ordinal) + 1)..];
    }

    /// <summary>Tells .NET the game carries its own runtime (self-contained), and which version.</summary>
    private static string RuntimeConfig(string version) =>
        new JsonObject
        {
            ["runtimeOptions"] = new JsonObject
            {
                ["tfm"] = "net10.0",
                ["includedFrameworks"] = new JsonArray(new JsonObject { ["name"] = RuntimeName, ["version"] = version }),
            },
        }.ToJsonString(Indented);
}
