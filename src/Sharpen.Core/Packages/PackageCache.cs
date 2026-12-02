using System.IO.Compression;

namespace Sharpen.Core.Packages;

/// <summary>A package unpacked in the cache.</summary>
public sealed record CachedPackage(string Id, PackageVersion Version, string Folder, Nuspec Nuspec);

/// <summary>
/// Packages Sharpen has downloaded, unpacked on the device so they work offline from then on. Each lives in
/// <c>{root}/{id}/{version}</c>, holding its .nuspec and only the folders programs use: lib, ref, and the runtimes for
/// this device. The list of versions each package has is kept too, so working out dependencies again needs no internet.
/// </summary>
public sealed class PackageCache(string root, IReadOnlyList<string> runtimeIds)
{
    public const string NuspecFileName = "package.nuspec";

    private const string VersionsFileName = "versions.txt";

    /// <summary>A .nupkg bigger than this unpacked is refused, so a broken or hostile package can't fill the phone.</summary>
    private const long MaxUnpackedBytes = 512L * 1024 * 1024;

    public string FolderFor(string id, PackageVersion version) =>
        Path.Combine(root, id.ToLowerInvariant(), version.ToString().ToLowerInvariant());

    public CachedPackage? Find(string id, PackageVersion version)
    {
        var folder = FolderFor(id, version);
        var nuspec = Path.Combine(folder, NuspecFileName);
        return File.Exists(nuspec) ? new CachedPackage(id, version, folder, Nuspec.Parse(File.ReadAllText(nuspec))) : null;
    }

    /// <summary>Unpacks a downloaded .nupkg. It's unpacked beside its final folder and then moved there, so a half-unpacked package is never found.</summary>
    public CachedPackage Add(string id, PackageVersion version, byte[] nupkg)
    {
        ArgumentNullException.ThrowIfNull(nupkg);
        var folder = FolderFor(id, version);
        var unpacking = folder + ".unpacking-" + Guid.NewGuid().ToString("N");
        try
        {
            Unpack(nupkg, unpacking);
            try
            {
                Directory.Move(unpacking, folder);
            }
            catch (IOException) when (Directory.Exists(folder))
            {
                // Another restore unpacked the same package first; theirs is identical.
            }
        }
        finally
        {
            if (Directory.Exists(unpacking))
            {
                Directory.Delete(unpacking, recursive: true);
            }
        }

        return Find(id, version) ?? throw new InvalidDataException($"{id} {version} has no .nuspec.");
    }

    /// <summary>The versions of a package last read from the feed, or <see langword="null"/> if they've never been read.</summary>
    public IReadOnlyList<PackageVersion>? FindVersions(string id)
    {
        var path = Path.Combine(root, id.ToLowerInvariant(), VersionsFileName);
        if (!File.Exists(path))
        {
            return null;
        }

        return File.ReadAllLines(path)
            .Select(line => PackageVersion.TryParse(line, out var version) ? version : null)
            .OfType<PackageVersion>()
            .ToList();
    }

    public void SaveVersions(string id, IReadOnlyList<PackageVersion> versions)
    {
        var folder = Path.Combine(root, id.ToLowerInvariant());
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, VersionsFileName);
        var temporary = path + ".tmp";
        File.WriteAllLines(temporary, versions.Select(v => v.ToString()));
        File.Move(temporary, path, overwrite: true);
    }

    private void Unpack(byte[] nupkg, string folder)
    {
        Directory.CreateDirectory(folder);
        var inside = Path.GetFullPath(folder) + Path.DirectorySeparatorChar;
        long unpacked = 0;
        using var zip = new ZipArchive(new MemoryStream(nupkg), ZipArchiveMode.Read);
        foreach (var entry in zip.Entries)
        {
            var name = Uri.UnescapeDataString(entry.FullName).Replace('\\', '/');
            if (Destination(name) is not { } relative || name.EndsWith('/'))
            {
                continue;
            }

            var path = Path.GetFullPath(Path.Combine(folder, relative));
            if (!path.StartsWith(inside, StringComparison.Ordinal))
            {
                throw new InvalidDataException($"The package has a file outside its own folder: {name}");
            }

            unpacked += entry.Length;
            if (unpacked > MaxUnpackedBytes)
            {
                throw new InvalidDataException("The package is too big to unpack on this device.");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            entry.ExtractToFile(path, overwrite: true);
        }
    }

    /// <summary>Where an entry of the .nupkg goes, or <see langword="null"/> for the parts programs never use.</summary>
    private string? Destination(string name)
    {
        if (!name.Contains('/', StringComparison.Ordinal) && name.EndsWith(".nuspec", StringComparison.OrdinalIgnoreCase))
        {
            return NuspecFileName;
        }

        // Older packages spell the top folder "Lib"; folders are case-sensitive on phones, so it's always stored in lower case.
        var slash = name.IndexOf('/', StringComparison.Ordinal);
        var path = slash < 0 ? name : name[..slash].ToLowerInvariant() + name[slash..];
        if (path.StartsWith("lib/", StringComparison.Ordinal) || path.StartsWith("ref/", StringComparison.Ordinal))
        {
            return path;
        }

        var isForThisDevice = runtimeIds.Any(id => path.StartsWith($"runtimes/{id}/", StringComparison.OrdinalIgnoreCase));
        return isForThisDevice ? path : null;
    }
}
