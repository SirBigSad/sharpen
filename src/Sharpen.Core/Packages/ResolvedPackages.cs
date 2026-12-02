namespace Sharpen.Core.Packages;

/// <summary>One package in a restored set, with the files of it that programs use.</summary>
public sealed record ResolvedPackage(string Id, PackageVersion Version, PackageAssets Assets);

/// <summary>
/// The packages a project uses, worked out and on the device: the ones it asked for and everything they need. Compiling
/// references their compile assemblies; running loads their runtime assemblies and native libraries.
/// </summary>
public sealed class ResolvedPackages
{
    private readonly Dictionary<string, string> _runtimeAssemblies;

    public ResolvedPackages(IReadOnlyList<ResolvedPackage> packages)
    {
        ArgumentNullException.ThrowIfNull(packages);
        Packages = packages.OrderBy(p => p.Id, StringComparer.OrdinalIgnoreCase).ToList();
        Key = string.Join(';', Packages.Select(p => $"{p.Id.ToLowerInvariant()}/{p.Version}"));
        CompileAssemblies = Packages.SelectMany(p => p.Assets.Compile).ToList();
        NativeLibraries = Packages.SelectMany(p => p.Assets.Native).ToList();
        _runtimeAssemblies = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var path in Packages.SelectMany(p => p.Assets.Runtime))
        {
            _runtimeAssemblies.TryAdd(Path.GetFileNameWithoutExtension(path), path);
        }
    }

    /// <summary>No packages: what every project without any uses.</summary>
    public static ResolvedPackages None { get; } = new([]);

    public IReadOnlyList<ResolvedPackage> Packages { get; }

    /// <summary>Names the set exactly, so compilations and loaded assemblies can be shared by everything that uses it.</summary>
    public string Key { get; }

    public bool IsEmpty => Packages.Count == 0;

    public IReadOnlyList<string> CompileAssemblies { get; }

    public IReadOnlyCollection<string> RuntimeAssemblies => _runtimeAssemblies.Values;

    public IReadOnlyList<string> NativeLibraries { get; }

    /// <summary>The file to load for an assembly by its name, such as "Microsoft.Data.Sqlite", if a package has it.</summary>
    public string? FindRuntimeAssembly(string? name) =>
        name is not null && _runtimeAssemblies.TryGetValue(name, out var path) ? path : null;

    /// <summary>
    /// The file for a native library as code asks for it with [DllImport]: "e_sqlite3" can mean e_sqlite3.dll on
    /// Windows or libe_sqlite3.so on Android and Linux.
    /// </summary>
    public string? FindNativeLibrary(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return NativeLibraries.FirstOrDefault(path =>
        {
            var file = Path.GetFileName(path);
            var stem = Path.GetFileNameWithoutExtension(path);
            return string.Equals(file, name, StringComparison.OrdinalIgnoreCase)
                || string.Equals(stem, name, StringComparison.OrdinalIgnoreCase)
                || string.Equals(stem, "lib" + name, StringComparison.OrdinalIgnoreCase);
        });
    }
}
