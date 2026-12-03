using Sharpen.Core.Learning;

namespace Sharpen.Core.Tests;

/// <summary>Progress kept in memory, for tests that don't need a file.</summary>
internal sealed class MemoryProgressStore : IProgressStore
{
    private ProgressData _data = new();

    public Task<ProgressData> LoadAsync(CancellationToken cancellationToken = default) => Task.FromResult(_data);

    public Task SaveAsync(ProgressData progress, CancellationToken cancellationToken = default)
    {
        _data = progress;
        return Task.CompletedTask;
    }
}
