using Sharpen.Core.Maps;
using Sharpen.Maps;

namespace Sharpen.App.Components.Shared;

/// <summary>
/// A map maker tool: what pressing the map does. The key is the name mapmaker.js knows it by, the hint says how to use
/// it, and a tool that adds something to the map says how, given the place and the squares pressed.
/// </summary>
public sealed record MapTool(string Key, string Label, string Hint, Func<MapPlace, double, double, object?>? Adds = null)
{
    public static readonly MapTool Select = new("select", "Select",
        "Tap to select, drag to move, and pull a handle to resize. Double-tap a door or an exit to go through it.");

    public static readonly MapTool Paint = new("paint", "Floor", "Drag across squares to make them floor. The walls follow its edges.");

    public static readonly MapTool Erase = new("erase", "Erase", "Drag across squares to clear them.");

    public static readonly MapTool Exit = new("exit", "Exit", "Tap a wall to make a way out.", (place, x, y) => MapMaker.AddExit(place, x, y));

    public static readonly MapTool Building = new("building", "Building", "Tap where the building goes.", (place, x, y) => MapMaker.AddBuilding(place, x, y));

    public static readonly MapTool Person = new("person", "Person", "Tap where they stand.", (place, x, y) => MapMaker.AddMarker(place, MarkerKind.Person, x, y));

    public static readonly MapTool Quest = new("quest", "Quest", "Tap where the quest giver stands.", (place, x, y) => MapMaker.AddMarker(place, MarkerKind.Quest, x, y));

    public static readonly MapTool Landmark = new("landmark", "Landmark", "Tap where the landmark is.", (place, x, y) => MapMaker.AddMarker(place, MarkerKind.Landmark, x, y));

    public static IReadOnlyList<MapTool> All { get; } = [Select, Paint, Erase, Exit, Building, Person, Quest, Landmark];
}
