using System.Collections.Concurrent;
using Sharpen.Core.Compilation;

namespace Sharpen.Core.Packages;

/// <summary>A package a project asks for, at the version chosen when it was added.</summary>
public sealed record PackageReference(string Id, string Version);

/// <summary>The packages a restore produced, or why it couldn't, plus anything worth knowing either way.</summary>
public sealed record RestoreResult(ResolvedPackages? Packages, string? Error, IReadOnlyList<string> Warnings)
{
    public bool Succeeded => Packages is not null;
}

/// <summary>
/// Restoring: works out every package a project needs and makes sure each is on the device, downloading only what's
/// missing. Each dependency gets the lowest version its range accepts, and when packages ask for different versions of
/// the same one, the highest of those wins, as in NuGet. Once a set is on the device it restores with no internet.
/// </summary>
public sealed class PackageRestorer(IPackageFeed feed, PackageCache cache, FrameworkAssemblies framework, IReadOnlyList<string> runtimeIds)
{
    /// <summary>Packages that only stand for parts of .NET, which .NET 10 has built in.</summary>
    private static readonly HashSet<string> FrameworkPackages = new(StringComparer.OrdinalIgnoreCase)
    {
        "NETStandard.Library", "Microsoft.NETCore.Platforms", "Microsoft.NETCore.Targets",
    };

    private readonly ConcurrentDictionary<string, ResolvedPackages> _restored = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, Task<RestoreResult>> _restoring = new(StringComparer.Ordinal);

    /// <summary>The packages for these references if they've been restored since Sharpen started, without waiting.</summary>
    public ResolvedPackages? Restored(IReadOnlyList<PackageReference> references) =>
        references.Count == 0 ? ResolvedPackages.None : _restored.GetValueOrDefault(KeyOf(references));

    /// <summary>
    /// Restores the packages, sharing the work with any restore of the same references already under way. Cancelling
    /// stops waiting; the shared restore carries on for whoever else needs it.
    /// </summary>
    public Task<RestoreResult> RestoreAsync(IReadOnlyList<PackageReference> references, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(references);
        if (references.Count == 0)
        {
            return Task.FromResult(new RestoreResult(ResolvedPackages.None, null, []));
        }

        var key = KeyOf(references);
        if (_restored.TryGetValue(key, out var known))
        {
            return Task.FromResult(new RestoreResult(known, null, []));
        }

        var restoring = _restoring.GetOrAdd(key, _ => RunAsync(key, references));
        _ = restoring.ContinueWith(
            _ => _restoring.TryRemove(new KeyValuePair<string, Task<RestoreResult>>(key, restoring)),
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
        return restoring.WaitAsync(cancellationToken);
    }

    private async Task<RestoreResult> RunAsync(string key, IReadOnlyList<PackageReference> references)
    {
        try
        {
            var result = await ResolveAsync(references, CancellationToken.None).ConfigureAwait(false);
            if (result.Packages is { } packages)
            {
                _restored[key] = packages;
            }

            return result;
        }
        catch (HttpRequestException exception)
        {
            return Failed($"Sharpen couldn't reach nuget.org to download packages ({exception.Message}). Connect to the internet once and try again: after that they work offline.");
        }
        catch (TaskCanceledException)
        {
            return Failed("nuget.org took too long to answer. Check the connection and try again.");
        }
        catch (Exception exception) when (exception is InvalidDataException or FormatException or System.Xml.XmlException)
        {
            return Failed($"A package couldn't be read: {exception.Message}");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return Failed($"Sharpen couldn't save a package on this device: {exception.Message}");
        }
    }

    private async Task<RestoreResult> ResolveAsync(IReadOnlyList<PackageReference> references, CancellationToken cancellationToken)
    {
        var chosen = new Dictionary<string, PackageVersion>(StringComparer.OrdinalIgnoreCase);
        foreach (var reference in references)
        {
            if (!PackageVersion.TryParse(reference.Version, out var version))
            {
                return Failed($"{reference.Id} has a version Sharpen can't read: \"{reference.Version}\".");
            }

            if (!chosen.TryGetValue(reference.Id, out var other) || version > other)
            {
                chosen[reference.Id] = version;
            }
        }

        // Each pass walks the graph with the versions chosen so far. A pass that raises a version may have walked an
        // older one's dependencies, so passes repeat until one changes nothing. Versions only rise, so it ends.
        Dictionary<string, CachedPackage> reached;
        bool changed;
        do
        {
            changed = false;
            reached = new Dictionary<string, CachedPackage>(StringComparer.OrdinalIgnoreCase);
            var waiting = new Queue<string>(references.Select(r => r.Id));
            while (waiting.TryDequeue(out var id))
            {
                if (reached.ContainsKey(id))
                {
                    continue;
                }

                var package = await GetAsync(id, chosen[id], cancellationToken).ConfigureAwait(false);
                reached[id] = package;
                foreach (var dependency in package.Nuspec.DependenciesForNet10().Where(d => !IsFramework(d.Id)))
                {
                    var wanted = await LowestAsync(dependency, cancellationToken).ConfigureAwait(false);
                    if (wanted is null)
                    {
                        return Failed($"{id} needs {dependency.Id} ({dependency.Range}), but nuget.org has no version of it that fits.");
                    }

                    if (!chosen.TryGetValue(dependency.Id, out var current) || wanted > current)
                    {
                        chosen[dependency.Id] = wanted;
                        changed = true;
                    }

                    waiting.Enqueue(dependency.Id);
                }
            }
        }
        while (changed);

        var warnings = reached.Values
            .Where(p => PackageAssets.OnlyForOtherFrameworks(p.Folder))
            .Select(p => $"{p.Id} {p.Version} isn't built for .NET 10 (it's for older platforms such as .NET Framework), so its code can't be used.")
            .ToList();
        var packages = reached.Values
            .Select(p => new ResolvedPackage(p.Nuspec.Id, p.Version, PackageAssets.In(p.Folder, runtimeIds).WithoutFramework(framework.Contains)))
            .ToList();
        return new RestoreResult(new ResolvedPackages(packages), null, warnings);
    }

    /// <summary>The package from the cache, downloading and unpacking it first if it isn't there.</summary>
    private async Task<CachedPackage> GetAsync(string id, PackageVersion version, CancellationToken cancellationToken)
    {
        if (cache.Find(id, version) is { } cached)
        {
            return cached;
        }

        var nupkg = await feed.DownloadAsync(id, version, cancellationToken).ConfigureAwait(false);
        return cache.Add(id, version, nupkg);
    }

    /// <summary>
    /// The lowest version the dependency accepts. Usually that's the range's own minimum, already on the device, so no
    /// internet is needed; otherwise the package's list of versions decides, from the cache or else from the feed.
    /// </summary>
    private async Task<PackageVersion?> LowestAsync(PackageDependency dependency, CancellationToken cancellationToken)
    {
        var range = dependency.Range;
        if (range is { Min: { } min, MinInclusive: true } && cache.Find(dependency.Id, min) is not null)
        {
            return min;
        }

        var allowPrerelease = range.Min is { IsPrerelease: true };
        var lowest = Lowest(cache.FindVersions(dependency.Id));
        if (lowest is not null)
        {
            return lowest;
        }

        var versions = await feed.GetVersionsAsync(dependency.Id, cancellationToken).ConfigureAwait(false);
        cache.SaveVersions(dependency.Id, versions);
        return Lowest(versions);

        PackageVersion? Lowest(IReadOnlyList<PackageVersion>? versions) =>
            versions is null ? null : range.LowestIn(versions.Where(v => allowPrerelease || !v.IsPrerelease));
    }

    private bool IsFramework(string packageId) => FrameworkPackages.Contains(packageId) || framework.Contains(packageId);

    private static RestoreResult Failed(string error) => new(null, error, []);

    private static string KeyOf(IReadOnlyList<PackageReference> references) =>
        string.Join(';', references
            .Select(r => $"{r.Id.ToLowerInvariant()}/{r.Version.Trim().ToLowerInvariant()}")
            .Order(StringComparer.Ordinal));
}
