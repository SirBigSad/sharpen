namespace Sharpen.App.Services;

/// <summary>
/// Each project's watches: what the debugger works out at every stop, such as hero.Health, for as long as Sharpen is
/// open, like its breakpoints.
/// </summary>
public sealed class WatchStore
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, List<string>> _projects = new(StringComparer.Ordinal);

    /// <summary>Raised with the project's id when its watches change.</summary>
    public event Action<string>? Changed;

    public IReadOnlyList<string> In(string projectId)
    {
        lock (_gate)
        {
            return [.. _projects.GetValueOrDefault(projectId) ?? []];
        }
    }

    public void Add(string projectId, string expression)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(expression);
        lock (_gate)
        {
            if (!_projects.TryGetValue(projectId, out var watches))
            {
                _projects[projectId] = watches = [];
            }

            watches.Add(expression.Trim());
        }

        Changed?.Invoke(projectId);
    }

    /// <summary>Removes the watch at that place in the list.</summary>
    public void Remove(string projectId, int index)
    {
        lock (_gate)
        {
            if (_projects.GetValueOrDefault(projectId) is not { } watches || index < 0 || index >= watches.Count)
            {
                return;
            }

            watches.RemoveAt(index);
        }

        Changed?.Invoke(projectId);
    }
}
