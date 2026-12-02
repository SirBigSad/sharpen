using System.Net;
using System.Text.Json;

namespace Sharpen.Core.Packages;

/// <summary>A package found by searching a feed: its newest version and every listed one.</summary>
public sealed record PackageSearchResult(string Id, PackageVersion Version, string Description, long TotalDownloads, IReadOnlyList<PackageVersion> Versions);

/// <summary>Where packages come from. Sharpen uses nuget.org; tests use a feed in memory.</summary>
public interface IPackageFeed
{
    /// <summary>Every version of a package the feed has, oldest first. Empty when there's no such package.</summary>
    Task<IReadOnlyList<PackageVersion>> GetVersionsAsync(string id, CancellationToken cancellationToken);

    /// <summary>The package's .nupkg file: a zip of its .nuspec and its assemblies.</summary>
    Task<byte[]> DownloadAsync(string id, PackageVersion version, CancellationToken cancellationToken);

    /// <summary>Packages matching the words, most downloaded first, stable versions only.</summary>
    Task<IReadOnlyList<PackageSearchResult>> SearchAsync(string query, int take, CancellationToken cancellationToken);
}

/// <summary>
/// nuget.org, through its public v3 API: the service index names the endpoints, the flat container serves versions and
/// .nupkg files, and the search service finds packages.
/// </summary>
public sealed class NuGetFeed(HttpClient http) : IPackageFeed
{
    public static readonly Uri ServiceIndex = new("https://api.nuget.org/v3/index.json");

    private readonly SemaphoreSlim _gate = new(1, 1);
    private Endpoints? _endpoints;

    public async Task<IReadOnlyList<PackageVersion>> GetVersionsAsync(string id, CancellationToken cancellationToken)
    {
        var endpoints = await GetEndpointsAsync(cancellationToken).ConfigureAwait(false);
        using var response = await http.GetAsync(new Uri(endpoints.Packages, $"{Escape(id)}/index.json"), cancellationToken).ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return [];
        }

        response.EnsureSuccessStatusCode();
        using var json = await ReadJsonAsync(response, cancellationToken).ConfigureAwait(false);
        return json.RootElement.GetProperty("versions").EnumerateArray()
            .Select(v => PackageVersion.TryParse(v.GetString(), out var version) ? version : null)
            .OfType<PackageVersion>()
            .Order()
            .ToList();
    }

    public async Task<byte[]> DownloadAsync(string id, PackageVersion version, CancellationToken cancellationToken)
    {
        var endpoints = await GetEndpointsAsync(cancellationToken).ConfigureAwait(false);
        var name = Escape(id);
        var number = Escape(version.ToString());
        return await http.GetByteArrayAsync(new Uri(endpoints.Packages, $"{name}/{number}/{name}.{number}.nupkg"), cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<PackageSearchResult>> SearchAsync(string query, int take, CancellationToken cancellationToken)
    {
        var endpoints = await GetEndpointsAsync(cancellationToken).ConfigureAwait(false);
        var address = new Uri($"{endpoints.Search}?q={Uri.EscapeDataString(query)}&take={take}&prerelease=false&semVerLevel=2.0.0");
        using var response = await http.GetAsync(address, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using var json = await ReadJsonAsync(response, cancellationToken).ConfigureAwait(false);
        return json.RootElement.GetProperty("data").EnumerateArray().Select(ReadResult).OfType<PackageSearchResult>().ToList();
    }

    private static PackageSearchResult? ReadResult(JsonElement package)
    {
        if (!PackageVersion.TryParse(package.GetProperty("version").GetString(), out var latest))
        {
            return null;
        }

        var versions = package.TryGetProperty("versions", out var listed)
            ? listed.EnumerateArray()
                .Select(v => PackageVersion.TryParse(v.GetProperty("version").GetString(), out var version) ? version : null)
                .OfType<PackageVersion>()
                .Order()
                .ToList()
            : [latest];

        return new PackageSearchResult(
            package.GetProperty("id").GetString() ?? string.Empty,
            latest,
            package.TryGetProperty("description", out var description) ? description.GetString() ?? string.Empty : string.Empty,
            package.TryGetProperty("totalDownloads", out var downloads) && downloads.TryGetInt64(out var total) ? total : 0,
            versions);
    }

    /// <summary>The flat container and search addresses, read from the service index once and kept.</summary>
    private async Task<Endpoints> GetEndpointsAsync(CancellationToken cancellationToken)
    {
        if (_endpoints is { } known)
        {
            return known;
        }

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_endpoints is null)
            {
                using var response = await http.GetAsync(ServiceIndex, cancellationToken).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
                using var json = await ReadJsonAsync(response, cancellationToken).ConfigureAwait(false);
                var resources = json.RootElement.GetProperty("resources").EnumerateArray()
                    .Select(r => (Type: r.GetProperty("@type").GetString() ?? string.Empty, Address: r.GetProperty("@id").GetString() ?? string.Empty))
                    .ToList();
                _endpoints = new Endpoints(
                    new Uri(EnsureSlash(Find(resources, "PackageBaseAddress"))),
                    new Uri(Find(resources, "SearchQueryService")));
            }

            return _endpoints;
        }
        finally
        {
            _gate.Release();
        }
    }

    private static string Find(IEnumerable<(string Type, string Address)> resources, string type) =>
        resources.Where(r => r.Type.StartsWith(type, StringComparison.Ordinal)).Select(r => r.Address).FirstOrDefault()
        ?? throw new InvalidDataException($"nuget.org's service index has no {type}.");

    private static string EnsureSlash(string address) => address.EndsWith('/') ? address : address + "/";

    /// <summary>The flat container wants lower-case ids and versions.</summary>
    private static string Escape(string text) => Uri.EscapeDataString(text.ToLowerInvariant());

    private static async Task<JsonDocument> ReadJsonAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    private sealed record Endpoints(Uri Packages, Uri Search);
}
