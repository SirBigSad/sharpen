using Sharpen.Core.Publishing;

namespace Sharpen.App.Services;

/// <summary>
/// Whether this copy of Sharpen is an exported game window. An exported game carries a copy of Sharpen with a
/// play.json beside it; then Sharpen opens straight into the game, and none of the editor, the course or sync runs.
/// </summary>
public sealed class GamePlayer(string folder)
{
    /// <summary>The folder Sharpen runs from, which for a game is the game's own folder.</summary>
    public string Folder { get; } = folder;

    public PlayManifest? Manifest { get; } = PlayManifest.Find(folder);

    public bool IsPlaying => Manifest is not null;

    /// <summary>The window's title: the game's name, or Sharpen's.</summary>
    public string Title => Manifest?.Title ?? "Sharpen";
}
