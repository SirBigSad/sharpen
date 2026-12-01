using System.Collections.Concurrent;

namespace Sharpen.App.Services;

/// <summary>Keeps exercise attempts while the app is open, so leaving a lesson doesn't lose work.</summary>
public sealed class AttemptCache
{
    private readonly ConcurrentDictionary<string, string> _attempts = new(StringComparer.Ordinal);

    public string Get(string id, string fallback) => _attempts.TryGetValue(id, out var code) ? code : fallback;

    public void Set(string id, string code) => _attempts[id] = code;
}
