using Sharpen.Core.Execution;

namespace Sharpen.App.Services;

/// <summary>
/// Each project's breakpoints, by file and line, with any conditions, for as long as Sharpen is open, as in Visual
/// Studio. A run with any breakpoints runs under the debugger.
/// </summary>
public sealed class BreakpointStore
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, Dictionary<string, Breakpoint[]>> _projects = new(StringComparer.Ordinal);

    /// <summary>Raised with the project's id when its breakpoints change.</summary>
    public event Action<string>? Changed;

    public IReadOnlyList<Breakpoint> In(string projectId, string fileName)
    {
        lock (_gate)
        {
            return _projects.GetValueOrDefault(projectId)?.GetValueOrDefault(fileName) ?? [];
        }
    }

    public IReadOnlyList<Breakpoint> All(string projectId)
    {
        lock (_gate)
        {
            return _projects.GetValueOrDefault(projectId)?.Values.SelectMany(file => file).ToList() ?? [];
        }
    }

    public bool HasAny(string projectId) => All(projectId).Count > 0;

    /// <summary>The breakpoint on a line, or null if there's none.</summary>
    public Breakpoint? At(string projectId, string fileName, int line) =>
        In(projectId, fileName).FirstOrDefault(breakpoint => breakpoint.Line == line);

    public void Clear(string projectId)
    {
        lock (_gate)
        {
            _projects.Remove(projectId);
        }

        Changed?.Invoke(projectId);
    }

    /// <summary>Sets one file's breakpoints, replacing the ones before.</summary>
    public void Set(string projectId, string fileName, IEnumerable<Breakpoint> breakpoints)
    {
        lock (_gate)
        {
            if (!_projects.TryGetValue(projectId, out var files))
            {
                _projects[projectId] = files = new Dictionary<string, Breakpoint[]>(StringComparer.Ordinal);
            }

            files[fileName] = [.. breakpoints.Where(b => b.FileName == fileName).DistinctBy(b => b.Line).OrderBy(b => b.Line)];
        }

        Changed?.Invoke(projectId);
    }

    /// <summary>Puts a breakpoint on the line, if there isn't one, with the condition, or none if it's empty.</summary>
    public void SetCondition(string projectId, string fileName, int line, string? condition)
    {
        var others = In(projectId, fileName).Where(breakpoint => breakpoint.Line != line);
        var trimmed = string.IsNullOrWhiteSpace(condition) ? null : condition.Trim();
        Set(projectId, fileName, others.Append(new Breakpoint(fileName, line, trimmed)));
    }
}
