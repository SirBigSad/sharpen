namespace Sharpen.App.Services;

/// <summary>
/// Each project's breakpoints, by file and line, for as long as Sharpen is open, as in Visual Studio. A run with any
/// breakpoints runs under the debugger.
/// </summary>
public sealed class BreakpointStore
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, Dictionary<string, int[]>> _projects = new(StringComparer.Ordinal);

    /// <summary>Raised with the project's id when its breakpoints change.</summary>
    public event Action<string>? Changed;

    public IReadOnlyList<int> In(string projectId, string fileName)
    {
        lock (_gate)
        {
            return _projects.GetValueOrDefault(projectId)?.GetValueOrDefault(fileName) ?? [];
        }
    }

    public IReadOnlyList<(string FileName, int Line)> All(string projectId)
    {
        lock (_gate)
        {
            return _projects.GetValueOrDefault(projectId)?.SelectMany(file => file.Value.Select(line => (file.Key, line))).ToList() ?? [];
        }
    }

    public bool HasAny(string projectId) => All(projectId).Count > 0;

    public void Clear(string projectId)
    {
        lock (_gate)
        {
            _projects.Remove(projectId);
        }

        Changed?.Invoke(projectId);
    }

    /// <summary>Sets one file's breakpoints, replacing the ones before.</summary>
    public void Set(string projectId, string fileName, IEnumerable<int> lines)
    {
        lock (_gate)
        {
            if (!_projects.TryGetValue(projectId, out var files))
            {
                _projects[projectId] = files = new Dictionary<string, int[]>(StringComparer.Ordinal);
            }

            files[fileName] = [.. lines.Distinct().Order()];
        }

        Changed?.Invoke(projectId);
    }
}
