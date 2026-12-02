using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Sharpen.Core.Compilation;
using Sharpen.Core.Packages;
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
/// Exports a project as a Windows game anyone can play: a folder with Game.exe, the compiled game, the .NET runtime,
/// the project's packages and data files, and the same folder zipped to share. The game runs in a real console, so colours,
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

    /// <summary>
    /// Builds the game into <c>exportsFolder/Name</c> and zips it to <c>exportsFolder/Name.zip</c>. The packages are the
    /// project's, restored on this PC, so their files for Windows are on hand.
    /// </summary>
    public ExportResult Export(
        CodeProject project,
        ResolvedPackages packages,
        ExportRuntime runtime,
        string exportsFolder,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(packages);
        ArgumentNullException.ThrowIfNull(runtime);

        var name = GameName(project.Name);
        var compiled = compiler.CompileStandalone(project.ToSources(), name, packages, cancellationToken);
        if (!compiled.Succeeded)
        {
            return new ExportResult(null, null, compiled.Diagnostics);
        }

        var pack = RuntimePack.Read(runtime);
        var folder = Path.Combine(exportsFolder, name);
        Directory.CreateDirectory(folder);
        var runtimeFiles = CopyRuntime(pack, runtime.AppDirectory, folder);
        var packageFiles = CopyPackages(packages, folder);
        File.WriteAllBytes(Path.Combine(folder, name + ".dll"), compiled.Image!);
        File.WriteAllText(Path.Combine(folder, name + ".runtimeconfig.json"), RuntimeConfig(pack));
        File.WriteAllText(Path.Combine(folder, name + ".deps.json"), DependencyList(pack, runtimeFiles, packageFiles, name));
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

    /// <summary>
    /// Copies the .NET runtime that Sharpen runs on (the files its .deps.json lists, and the host that starts it) and
    /// returns the list of what was copied, in the same shape, for the game's own .deps.json.
    /// </summary>
    private static JsonObject CopyRuntime(RuntimePack pack, string appDirectory, string folder)
    {
        var copied = new JsonObject();
        foreach (var kind in new[] { "runtime", "native" })
        {
            var files = new JsonObject();
            foreach (var (path, details) in pack.Assets[kind]?.AsObject() ?? new JsonObject())
            {
                if (CopyIfPresent(appDirectory, Path.GetFileName(path), folder))
                {
                    files[path] = details?.DeepClone() ?? new JsonObject();
                }
            }

            copied[kind] = files;
        }

        CopyIfPresent(appDirectory, "hostfxr.dll", folder);
        CopyIfPresent(appDirectory, "hostpolicy.dll", folder);
        return copied;
    }

    /// <summary>
    /// Copies each package's assemblies and native libraries beside the game, and returns them by package, in the
    /// .deps.json shape, so .NET finds them there.
    /// </summary>
    private static Dictionary<string, JsonObject> CopyPackages(ResolvedPackages packages, string folder)
    {
        var copied = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
        var nativeNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var package in packages.Packages)
        {
            var runtime = package.Assets.Runtime
                .Where(path => packages.FindRuntimeAssembly(Path.GetFileNameWithoutExtension(path)) == path)
                .ToList();
            var native = package.Assets.Native.Where(path => nativeNames.Add(Path.GetFileName(path))).ToList();
            if (runtime.Count == 0 && native.Count == 0)
            {
                continue;
            }

            foreach (var path in runtime.Concat(native))
            {
                File.Copy(path, Path.Combine(folder, Path.GetFileName(path)), overwrite: true);
            }

            copied[$"{package.Id}/{package.Version}"] = new JsonObject
            {
                ["runtime"] = FileList(runtime),
                ["native"] = FileList(native),
            };
        }

        return copied;
    }

    private static JsonObject FileList(IEnumerable<string> paths) =>
        new(paths.Select(path => KeyValuePair.Create(Path.GetFileName(path), (JsonNode?)new JsonObject())));

    private static bool CopyIfPresent(string fromFolder, string fileName, string toFolder)
    {
        var source = Path.Combine(fromFolder, fileName);
        if (!File.Exists(source))
        {
            return false;
        }

        File.Copy(source, Path.Combine(toFolder, fileName), overwrite: true);
        return true;
    }

    /// <summary>Tells .NET the game carries its own runtime (self-contained), and which version.</summary>
    private static string RuntimeConfig(RuntimePack pack) =>
        new JsonObject
        {
            ["runtimeOptions"] = new JsonObject
            {
                ["tfm"] = "net10.0",
                ["includedFrameworks"] = new JsonArray(new JsonObject { ["name"] = RuntimeName, ["version"] = pack.Version }),
            },
        }.ToJsonString(Indented);

    /// <summary>
    /// The game's .deps.json: the game, the runtime's files and the packages'. A self-contained app needs one, or .NET
    /// starts it in a mode that expects command-line options and prints its usage instead. Packages are listed as
    /// projects, so .NET looks for their files in the game's own folder.
    /// </summary>
    private static string DependencyList(RuntimePack pack, JsonObject runtimeFiles, Dictionary<string, JsonObject> packageFiles, string name)
    {
        var targets = new JsonObject
        {
            [$"{name}/1.0.0"] = new JsonObject { ["runtime"] = new JsonObject { [$"{name}.dll"] = new JsonObject() } },
            [pack.Library] = runtimeFiles,
        };
        var libraries = new JsonObject
        {
            [$"{name}/1.0.0"] = Library("project"),
            [pack.Library] = Library("runtimepack"),
        };
        foreach (var (library, files) in packageFiles)
        {
            targets[library] = files;
            libraries[library] = Library("project");
        }

        return new JsonObject
        {
            ["runtimeTarget"] = new JsonObject { ["name"] = pack.Target, ["signature"] = string.Empty },
            ["compilationOptions"] = new JsonObject(),
            ["targets"] = new JsonObject { [pack.Target] = targets },
            ["libraries"] = libraries,
        }.ToJsonString(Indented);
    }

    private static JsonObject Library(string type) =>
        new() { ["type"] = type, ["serviceable"] = false, ["sha512"] = string.Empty };

    /// <summary>The .NET runtime Sharpen for Windows carries, as its .deps.json describes it.</summary>
    /// <param name="Target">The runtime target, like ".NETCoreApp,Version=v10.0/win-x64".</param>
    /// <param name="Library">The runtime's library name, like "runtimepack.Microsoft.NETCore.App.Runtime.win-x64/10.0.1".</param>
    /// <param name="Assets">Its files, as "runtime" and "native" lists.</param>
    private sealed record RuntimePack(string Target, string Library, JsonNode Assets)
    {
        public string Version => Library[(Library.IndexOf('/', StringComparison.Ordinal) + 1)..];

        public static RuntimePack Read(ExportRuntime runtime)
        {
            var deps = JsonNode.Parse(File.ReadAllText(Path.Combine(runtime.AppDirectory, runtime.AppName + ".deps.json")))
                ?? throw new InvalidOperationException("Sharpen's list of runtime files is empty.");
            var target = deps["runtimeTarget"]?["name"]?.GetValue<string>()
                ?? throw new InvalidOperationException("Sharpen's list of runtime files has no target.");
            var library = deps["targets"]?[target]?.AsObject()
                .FirstOrDefault(entry => entry.Key.StartsWith($"runtimepack.{RuntimeName}.Runtime.", StringComparison.Ordinal));
            return library is { Value: { } assets } found
                ? new RuntimePack(target, found.Key, assets)
                : throw new InvalidOperationException("This copy of Sharpen doesn't carry its own .NET runtime, so it can't export games.");
        }
    }
}
