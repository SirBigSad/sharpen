using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Sharpen.Core.Sync;

/// <summary>A GitHub repository that holds synced data, as confirmed by <see cref="GitHubSyncRemote.ConnectAsync"/>.</summary>
public sealed record GitHubRepository(string Owner, string Name, bool IsPrivate)
{
    public string FullName => $"{Owner}/{Name}";
}

/// <summary>
/// Syncs through a GitHub repository with the REST "contents" API: every write is a commit, so the
/// repository also keeps a full history of every project.
/// </summary>
public sealed class GitHubSyncRemote : ISyncRemote
{
    private static readonly Uri ApiBase = new("https://api.github.com/");

    private readonly HttpClient _http;
    private readonly GitHubRepository _repository;
    private readonly string _token;

    public GitHubSyncRemote(HttpClient http, GitHubRepository repository, string token)
    {
        ArgumentNullException.ThrowIfNull(http);
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        _http = http;
        _repository = repository;
        _token = token.Trim();
    }

    public string Description => _repository.FullName;

    /// <summary>
    /// Checks the token and finds the repository. <paramref name="repository"/> is <c>owner/name</c>, or just
    /// <c>name</c> for one of the token owner's own repositories.
    /// </summary>
    public static async Task<GitHubRepository> ConnectAsync(HttpClient http, string repository, string token, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(http);
        var name = (repository ?? string.Empty).Trim().Trim('/');
        if (name.StartsWith("https://github.com/", StringComparison.OrdinalIgnoreCase))
        {
            name = name["https://github.com/".Length..];
        }

        if (name.Length == 0 || string.IsNullOrWhiteSpace(token))
        {
            throw new SyncException("Enter the repository name and the token.");
        }

        var owner = name.Contains('/', StringComparison.Ordinal) ? name[..name.IndexOf('/', StringComparison.Ordinal)] : null;
        if (owner is null)
        {
            using var user = await SendAsync(http, token.Trim(), HttpMethod.Get, "user", null, cancellationToken).ConfigureAwait(false)
                ?? throw new SyncException("GitHub didn't accept the token. Check it was copied in full.");
            owner = user.RootElement.GetProperty("login").GetString()!;
        }
        else
        {
            name = name[(owner.Length + 1)..];
        }

        using var repo = await SendAsync(http, token.Trim(), HttpMethod.Get, $"repos/{Escape(owner)}/{Escape(name)}", null, cancellationToken)
            .ConfigureAwait(false)
            ?? throw new SyncException($"GitHub can't find {owner}/{name}. Check the name, and that the token is allowed to use that repository.");

        var root = repo.RootElement;
        var fullName = root.GetProperty("full_name").GetString()!;
        var slash = fullName.IndexOf('/', StringComparison.Ordinal);
        return new GitHubRepository(fullName[..slash], fullName[(slash + 1)..], root.GetProperty("private").GetBoolean());
    }

    public async Task<IReadOnlyList<RemoteFile>> ListAsync(string folder, CancellationToken cancellationToken)
    {
        using var listing = await SendAsync(HttpMethod.Get, ContentsPath(folder), null, cancellationToken).ConfigureAwait(false);
        if (listing is null || listing.RootElement.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return listing.RootElement.EnumerateArray()
            .Where(entry => entry.GetProperty("type").GetString() == "file")
            .Select(entry => new RemoteFile(entry.GetProperty("name").GetString()!, entry.GetProperty("sha").GetString()!))
            .ToList();
    }

    public async Task<RemoteContent?> GetAsync(string path, CancellationToken cancellationToken)
    {
        using var file = await SendAsync(HttpMethod.Get, ContentsPath(path), null, cancellationToken).ConfigureAwait(false);
        if (file is null || file.RootElement.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var sha = file.RootElement.GetProperty("sha").GetString()!;
        if (file.RootElement.GetProperty("encoding").GetString() == "base64")
        {
            return new RemoteContent(FromBase64(file.RootElement.GetProperty("content").GetString()), sha);
        }

        // Files over 1 MB come without content from the contents API; the blob API returns them whole.
        using var blob = await SendAsync(HttpMethod.Get, $"{RepoPath}/git/blobs/{sha}", null, cancellationToken).ConfigureAwait(false)
            ?? throw new SyncException($"{path} disappeared from GitHub while syncing. Try again.");
        return new RemoteContent(FromBase64(blob.RootElement.GetProperty("content").GetString()), sha);
    }

    public async Task<string> PutAsync(string path, byte[] bytes, string? expectedSha, string message, CancellationToken cancellationToken)
    {
        var body = Json(writer =>
        {
            writer.WriteString("message", message);
            writer.WriteString("content", Convert.ToBase64String(bytes));
            if (expectedSha is not null)
            {
                writer.WriteString("sha", expectedSha);
            }
        });

        using var result = await SendAsync(HttpMethod.Put, ContentsPath(path), body, cancellationToken).ConfigureAwait(false)
            ?? throw new SyncException($"GitHub refused to save {path}. Check the token can write to {Description}.");
        return result.RootElement.GetProperty("content").GetProperty("sha").GetString()!;
    }

    public async Task DeleteAsync(string path, string expectedSha, string message, CancellationToken cancellationToken)
    {
        var body = Json(writer =>
        {
            writer.WriteString("message", message);
            writer.WriteString("sha", expectedSha);
        });

        (await SendAsync(HttpMethod.Delete, ContentsPath(path), body, cancellationToken).ConfigureAwait(false))?.Dispose();
    }

    private string RepoPath => $"repos/{Escape(_repository.Owner)}/{Escape(_repository.Name)}";

    private string ContentsPath(string path) =>
        $"{RepoPath}/contents/{string.Join('/', path.Split('/', StringSplitOptions.RemoveEmptyEntries).Select(Escape))}";

    private Task<JsonDocument?> SendAsync(HttpMethod method, string path, byte[]? body, CancellationToken cancellationToken) =>
        SendAsync(_http, _token, method, path, body, cancellationToken);

    /// <summary>Sends one API request. Returns null for 404 (missing); turns every other failure into a readable <see cref="SyncException"/>.</summary>
    private static async Task<JsonDocument?> SendAsync(HttpClient http, string token, HttpMethod method, string path, byte[]? body, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, new Uri(ApiBase, path));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Accept.ParseAdd("application/vnd.github+json");
        request.Headers.UserAgent.ParseAdd("Sharpen-App");
        request.Headers.Add("X-GitHub-Api-Version", "2022-11-28");
        if (body is not null)
        {
            request.Content = new ByteArrayContent(body);
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        }

        try
        {
            using var response = await http.SendAsync(request, cancellationToken).ConfigureAwait(false);
            return await ReadAsync(response, method, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (IsConnectionFailure(exception, cancellationToken))
        {
            throw new SyncException("Couldn't reach GitHub. Check the internet connection and try again.", exception);
        }
    }

    private static async Task<JsonDocument?> ReadAsync(HttpResponseMessage response, HttpMethod method, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        if (response.StatusCode == HttpStatusCode.NotFound && method == HttpMethod.Get)
        {
            return null;
        }

        throw response.StatusCode switch
        {
            HttpStatusCode.NotFound =>
                new SyncException("GitHub can't find the repository any more. Check it still exists and the token can use it."),
            HttpStatusCode.Unauthorized =>
                new SyncException("GitHub didn't accept the token. It may have expired: make a new one and connect again."),
            HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests when IsRateLimited(response) =>
                new SyncException("GitHub's hourly request limit was reached. Sync will work again within the hour."),
            HttpStatusCode.Forbidden =>
                new SyncException("The token isn't allowed to change this repository. Give it Contents: Read and write access."),
            HttpStatusCode.Conflict or HttpStatusCode.UnprocessableEntity =>
                new SyncConflictException("Another device changed the same file at the same moment."),
            _ => new SyncException($"GitHub answered with an error ({(int)response.StatusCode}). Try again in a minute."),
        };
    }

    /// <summary>
    /// True when the connection failed rather than GitHub answering: no network, a connection dropped part-way
    /// (Android reports that as a <see cref="WebException"/>, and a reply cut off mid-way as an <see cref="IOException"/>),
    /// or the client's timeout, which cancels the request without the caller asking.
    /// </summary>
    private static bool IsConnectionFailure(Exception exception, CancellationToken cancellationToken) => exception switch
    {
        HttpRequestException or WebException or IOException => true,
        OperationCanceledException => !cancellationToken.IsCancellationRequested,
        _ => false,
    };

    private static bool IsRateLimited(HttpResponseMessage response) =>
        response.Headers.TryGetValues("x-ratelimit-remaining", out var remaining) && remaining.FirstOrDefault() == "0";

    private static byte[] FromBase64(string? text) => Convert.FromBase64String((text ?? string.Empty).Replace("\n", string.Empty, StringComparison.Ordinal));

    private static string Escape(string segment) => Uri.EscapeDataString(segment);

    private static byte[] Json(Action<Utf8JsonWriter> write)
    {
        using var buffer = new MemoryStream();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            write(writer);
            writer.WriteEndObject();
        }

        return buffer.ToArray();
    }
}
