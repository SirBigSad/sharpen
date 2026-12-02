using Sharpen.Core.Packages;

namespace Sharpen.Core.Publishing;

/// <summary>
/// A game window: a copy of Sharpen for Windows that opens straight into the game (see <see cref="PlayManifest"/>), so
/// pages, colours, tips, buttons and the console look and work exactly as they do in Sharpen. The copy's .exe is named
/// after the game, and the game itself, its program and its packages' files, goes in a folder of its own.
/// </summary>
internal static class WindowGame
{
    private const string GameFolder = "game";
    private const string ProgramFile = GameFolder + "/program.dll";
    private const string LauncherFolder = "Export";

    public static void Write(string title, byte[] program, ResolvedPackages packages, ExportRuntime runtime, string folder, string name)
    {
        CopySharpen(runtime, folder, name);
        Directory.CreateDirectory(Path.Combine(folder, GameFolder));
        File.WriteAllBytes(Path.Combine(folder, ProgramFile), program);
        var assemblies = CopyIntoGame(packages.RuntimeAssemblies, folder);
        var nativeLibraries = CopyIntoGame(packages.NativeLibraries.DistinctBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase), folder);
        new PlayManifest(title, ProgramFile, assemblies, nativeLibraries).Save(folder);
    }

    /// <summary>Copies Sharpen's files, with its .exe renamed after the game.</summary>
    private static void CopySharpen(ExportRuntime runtime, string folder, string name)
    {
        var app = Path.GetFullPath(runtime.AppDirectory);
        foreach (var source in Directory.EnumerateFiles(app, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(app, source);
            if (IsLeftOut(relative))
            {
                continue;
            }

            var target = Path.Combine(folder, relative.Equals(runtime.AppName + ".exe", StringComparison.OrdinalIgnoreCase) ? name + ".exe" : relative);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(source, target, overwrite: true);
        }

        // Windows finds an app's resources from its .exe's name, so they're there under the game's name too.
        var resources = Path.Combine(app, runtime.AppName + ".pri");
        if (File.Exists(resources))
        {
            File.Copy(resources, Path.Combine(folder, name + ".pri"), overwrite: true);
            File.Copy(resources, Path.Combine(folder, "resources.pri"), overwrite: true);
        }
    }

    /// <summary>What a game doesn't need from Sharpen: the console games' launcher, debugging symbols, and any game that copy of Sharpen is itself playing.</summary>
    private static bool IsLeftOut(string relative)
    {
        var path = relative.Replace('\\', '/');
        return path.StartsWith(LauncherFolder + "/", StringComparison.OrdinalIgnoreCase)
            || path.StartsWith(GameFolder + "/", StringComparison.OrdinalIgnoreCase)
            || path.EndsWith(".pdb", StringComparison.OrdinalIgnoreCase)
            || path.Equals(PlayManifest.FileName, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Copies files into the game's folder, returning where each went, relative to the game.</summary>
    private static List<string> CopyIntoGame(IEnumerable<string> files, string folder)
    {
        var copied = new List<string>();
        foreach (var file in files)
        {
            var relative = $"{GameFolder}/{Path.GetFileName(file)}";
            File.Copy(file, Path.Combine(folder, relative), overwrite: true);
            copied.Add(relative);
        }

        return copied;
    }
}
