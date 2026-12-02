using Sharpen.Core.Packages;
using Sharpen.Core.Projects;
using Sharpen.Core.Publishing;

namespace Sharpen.App.Services;

/// <summary>
/// Exports projects as Windows games, into Documents\Sharpen\Exports. Only the Windows app can: it carries the .NET
/// runtime a game needs and the launcher template (Export\apphost.exe) that becomes the game's .exe.
/// </summary>
public sealed class GameExports(GameExporter exporter, PackageRestorer restorer)
{
    public static string Folder { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Sharpen", "Exports");

    public static bool IsAvailable => FormFactor.IsDesktop && File.Exists(Runtime.AppHostPath);

    private static ExportRuntime Runtime { get; } = new(
        AppContext.BaseDirectory,
        typeof(GameExports).Assembly.GetName().Name ?? "Sharpen.App",
        Path.Combine(AppContext.BaseDirectory, "Export", "apphost.exe"));

    /// <summary>
    /// Restores the project's packages, then exports on a background thread: copying .NET, or all of Sharpen for a game
    /// window, into the game's folder takes a little while.
    /// </summary>
    /// <exception cref="InvalidOperationException">The packages couldn't be restored.</exception>
    public async Task<ExportResult> ExportAsync(CodeProject project, GameStyle style)
    {
        var restore = await restorer.RestoreAsync(project.Packages).ConfigureAwait(false);
        var packages = restore.Packages ?? throw new InvalidOperationException(restore.Error);
        return await Task.Run(() => exporter.Export(project, packages, Runtime, Folder, style)).ConfigureAwait(false);
    }
}
