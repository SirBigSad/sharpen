using Sharpen.Core.Projects;
using Sharpen.Core.Publishing;

namespace Sharpen.App.Services;

/// <summary>
/// Exports projects as Windows games, into Documents\Sharpen\Exports. Only the Windows app can: it carries the .NET
/// runtime a game needs and the launcher template (Export\apphost.exe) that becomes the game's .exe.
/// </summary>
public sealed class GameExports(GameExporter exporter)
{
    public static string Folder { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Sharpen", "Exports");

    public static bool IsAvailable => FormFactor.IsDesktop && File.Exists(Runtime.AppHostPath);

    private static ExportRuntime Runtime { get; } = new(
        AppContext.BaseDirectory,
        typeof(GameExports).Assembly.GetName().Name ?? "Sharpen.App",
        Path.Combine(AppContext.BaseDirectory, "Export", "apphost.exe"));

    /// <summary>Exports on a background thread: copying .NET into the game's folder takes a few seconds.</summary>
    public Task<ExportResult> ExportAsync(CodeProject project) => Task.Run(() => exporter.Export(project, Runtime, Folder));
}
