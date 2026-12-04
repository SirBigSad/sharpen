using Sharpen.Core.Maps;
using Sharpen.Maps;

namespace Sharpen.App.Components.Shared;

/// <summary>
/// A map maker tool: what pressing the map does. The key is the name mapmaker.js knows it by, the hint says how to use
/// it, and a tool that adds something to the map says how, given the place and the squares pressed. Adding is done once,
/// then the map maker goes back to Select.
/// </summary>
public sealed record MapTool(string Key, string Label, string Icon, string Hint, Func<MapPlace, double, double, object?>? Adds = null)
{
    public static readonly MapTool Select = new("select", "Select", "pointer",
        "Tap to select, drag to move, and pull a handle to resize. Double-tap a door or an exit to go through it.");

    public static readonly MapTool Paint = new("paint", "Floor", "roller", "Drag across squares to make them floor. The walls follow its edges.");

    public static readonly MapTool Erase = new("erase", "Erase", "eraser", "Drag across squares to clear them.");

    public static readonly MapTool Exit = new("exit", "Exit", "exit", "Tap a wall to make a way out.", (place, x, y) => MapMaker.AddExit(place, x, y));

    public static readonly MapTool Building = new("building", "Building", "building", "Tap where the building goes.",
        (place, x, y) => MapMaker.AddBuilding(place, x, y));

    public static readonly MapTool Person = new("person", "Person", "person", "Tap where they stand.",
        (place, x, y) => MapMaker.AddMarker(place, MarkerKind.Person, x, y));

    public static readonly MapTool Quest = new("quest", "Quest", "quest", "Tap where the quest giver stands.",
        (place, x, y) => MapMaker.AddMarker(place, MarkerKind.Quest, x, y));

    public static readonly MapTool Landmark = new("landmark", "Landmark", "flag", "Tap where the landmark is.",
        (place, x, y) => MapMaker.AddMarker(place, MarkerKind.Landmark, x, y));

    /// <summary>The tools that stay in use: selecting, and painting the floor on or off.</summary>
    public static IReadOnlyList<MapTool> Modes { get; } = [Select, Paint, Erase];

    /// <summary>The tools in the Add menu, each for putting one thing on the map.</summary>
    public static IReadOnlyList<MapTool> Additions { get; } = [Exit, Building, Person, Quest, Landmark];
}
