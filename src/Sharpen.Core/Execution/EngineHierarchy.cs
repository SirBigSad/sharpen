using System.Text.Json;
using Sharpen.Core.Storage;

namespace Sharpen.Core.Execution;

/// <summary>A running game's scene at the end of a frame: its name, the frame, the game's time in seconds, and every game object in order.</summary>
public sealed record EngineSnapshot(string Scene, int Frame, double Time, IReadOnlyList<EngineObject> Objects);

/// <summary>A game object in the hierarchy: <see cref="Depth"/> says how many parents it's under.</summary>
public sealed record EngineObject(int Id, string Name, int Depth, bool Active, IReadOnlyList<EngineComponent> Components);

public sealed record EngineComponent(string Type, bool Enabled, IReadOnlyList<EngineField> Fields);

/// <summary>A field as Unity's Inspector shows it: its name and its value as text.</summary>
public sealed record EngineField(string Name, string Value);

/// <summary>
/// The live hierarchy of a running Sharpen Engine game, like Unity's Hierarchy and Inspector windows: its game
/// objects, their components and their fields. The game sends it only when asked with <see cref="Refresh"/>, at the
/// end of its next frame, so it costs nothing while no one is looking.
/// </summary>
public sealed class EngineHierarchy
{
    private EngineSnapshot? _latest;
    private int _wanted;

    /// <summary>Whether the program is a Sharpen Engine game shown as it runs, so it has a hierarchy to show.</summary>
    public bool IsAvailable { get; internal set; }

    /// <summary>The scene as the game last sent it, which stays after the game ends.</summary>
    public EngineSnapshot? Latest => Volatile.Read(ref _latest);

    /// <summary>Asks the game for its scene as it is at the end of its next frame.</summary>
    public void Refresh() => Volatile.Write(ref _wanted, 1);

    /// <summary>For the game, once a frame: whether it's been asked for its scene since it last sent it.</summary>
    internal bool TakeRequest() => Interlocked.Exchange(ref _wanted, 0) == 1;

    /// <summary>For the game: its scene, as JSON.</summary>
    internal void Receive(string json)
    {
        try
        {
            Volatile.Write(ref _latest, JsonSerializer.Deserialize(json, SharpenJsonContext.Default.EngineSnapshot));
        }
        catch (JsonException)
        {
            // A scene Sharpen can't read just isn't shown; the game carries on either way.
        }
    }
}
