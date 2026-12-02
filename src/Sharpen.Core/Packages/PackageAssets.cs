namespace Sharpen.Core.Packages;

/// <summary>
/// The files of one unpacked package a .NET 10 program uses on this device, chosen the way NuGet chooses them: what to
/// compile against (<c>ref</c>, or else <c>lib</c>), what to load when it runs (<c>lib</c>, overridden by
/// <c>runtimes/{id}/lib</c>), and native libraries (<c>runtimes/{id}/native</c>).
/// </summary>
public sealed record PackageAssets(IReadOnlyList<string> Compile, IReadOnlyList<string> Runtime, IReadOnlyList<string> Native)
{
    public static PackageAssets In(string packageFolder, IReadOnlyList<string> runtimeIds)
    {
        ArgumentNullException.ThrowIfNull(packageFolder);
        ArgumentNullException.ThrowIfNull(runtimeIds);
        var library = Assemblies(Path.Combine(packageFolder, "lib"));
        var reference = Assemblies(Path.Combine(packageFolder, "ref"));
        return new PackageAssets(reference ?? library ?? [], RuntimeAssemblies(packageFolder, runtimeIds, library ?? []), NativeLibraries(packageFolder, runtimeIds));
    }

    /// <summary>
    /// The assets without the assemblies .NET 10 already has, such as System.Text.Json: programs always use .NET's own,
    /// as NuGet does when it prunes packages the framework provides.
    /// </summary>
    public PackageAssets WithoutFramework(Func<string, bool> isFrameworkAssembly)
    {
        ArgumentNullException.ThrowIfNull(isFrameworkAssembly);
        bool Keep(string path) => !isFrameworkAssembly(Path.GetFileNameWithoutExtension(path));
        return this with { Compile = Compile.Where(Keep).ToList(), Runtime = Runtime.Where(Keep).ToList() };
    }

    /// <summary>
    /// Whether the package has assemblies, but none for a framework .NET 10 can use, such as a package only for .NET
    /// Framework. A package with no assemblies at all only brings in others, which is fine.
    /// </summary>
    public static bool OnlyForOtherFrameworks(string packageFolder) =>
        Frameworks(Path.Combine(packageFolder, "lib")).Concat(Frameworks(Path.Combine(packageFolder, "ref"))).Any()
        && Assemblies(Path.Combine(packageFolder, "lib")) is null
        && Assemblies(Path.Combine(packageFolder, "ref")) is null;

    /// <summary>The assemblies for the best framework in a lib or ref folder, or <see langword="null"/> when none suits.</summary>
    private static List<string>? Assemblies(string folder)
    {
        var best = PackageFramework.BestForNet10(Frameworks(folder));
        return best is null
            ? null
            : Directory.EnumerateFiles(Path.Combine(folder, best), "*.dll").Order(StringComparer.Ordinal).ToList();
    }

    private static IEnumerable<string> Frameworks(string folder) =>
        Directory.Exists(folder) ? Directory.EnumerateDirectories(folder).Select(Path.GetFileName).OfType<string>() : [];

    /// <summary>The lib assemblies, with any built for this device in place of those of the same name.</summary>
    private static List<string> RuntimeAssemblies(string packageFolder, IReadOnlyList<string> runtimeIds, IReadOnlyList<string> library)
    {
        var specific = runtimeIds
            .Select(id => Assemblies(Path.Combine(packageFolder, "runtimes", id, "lib")))
            .FirstOrDefault(found => found is not null);
        if (specific is null)
        {
            return [.. library];
        }

        var replaced = specific.Select(Path.GetFileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return [.. library.Where(path => !replaced.Contains(Path.GetFileName(path))), .. specific];
    }

    private static List<string> NativeLibraries(string packageFolder, IReadOnlyList<string> runtimeIds) =>
        runtimeIds
            .Select(id => Path.Combine(packageFolder, "runtimes", id, "native"))
            .Where(Directory.Exists)
            .Select(folder => Directory.EnumerateFiles(folder).Order(StringComparer.Ordinal).ToList())
            .FirstOrDefault(files => files.Count > 0) ?? [];
}
