using System.Text.Json;
using Sharpen.Core.Packages;
using Sharpen.Core.Storage;

namespace Sharpen.Core.Publishing;

/// <summary>
/// What an exported game window carries beside its copy of Sharpen, telling it to play the game instead of opening
/// the editor: the game's title, its compiled program, and its packages' files. Paths are relative to the game's folder.
/// </summary>
public sealed record PlayManifest(string Title, string Program, IReadOnlyList<string> Assemblies, IReadOnlyList<string> NativeLibraries)
{
    public const string FileName = "play.json";

    /// <summary>The manifest in a folder, or <see langword="null"/> when the folder isn't an exported game.</summary>
    public static PlayManifest? Find(string folder)
    {
        var path = Path.Combine(folder, FileName);
        return File.Exists(path) ? JsonSerializer.Deserialize(File.ReadAllText(path), SharpenJsonContext.Default.PlayManifest) : null;
    }

    public void Save(string folder) =>
        File.WriteAllText(Path.Combine(folder, FileName), JsonSerializer.Serialize(this, SharpenJsonContext.Default.PlayManifest));

    /// <summary>The game's packages, ready to load from the folder it was unpacked into.</summary>
    public ResolvedPackages Packages(string folder) =>
        Assemblies.Count == 0 && NativeLibraries.Count == 0
            ? ResolvedPackages.None
            : new ResolvedPackages([new ResolvedPackage(Title, PackageVersion.Parse("1.0.0"), new PackageAssets([], Absolute(folder, Assemblies), Absolute(folder, NativeLibraries)))]);

    private static List<string> Absolute(string folder, IEnumerable<string> paths) =>
        paths.Select(path => Path.Combine(folder, path)).ToList();
}
