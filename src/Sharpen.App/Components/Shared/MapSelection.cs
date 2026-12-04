using Sharpen.Maps;

namespace Sharpen.App.Components.Shared;

/// <summary>
/// The map maker's names for the parts of a map, as mapmaker.js knows them: building:2, marker:0 and exit:1 by their
/// place in their place's lists, and place:inn for a place by its id.
/// </summary>
public static class MapSelection
{
    private const string BuildingTag = "building";
    private const string MarkerTag = "marker";
    private const string ExitTag = "exit";
    private const string PlaceTag = "place";

    public static string Of(MapPlace place, object part)
    {
        ArgumentNullException.ThrowIfNull(place);
        return part switch
        {
            MapBuilding building => $"{BuildingTag}:{place.Buildings.IndexOf(building)}",
            MapMarker marker => $"{MarkerTag}:{place.Markers.IndexOf(marker)}",
            MapExit exit => $"{ExitTag}:{place.Exits.IndexOf(exit)}",
            MapPlace inside => OfPlace(inside),
            _ => throw new ArgumentException("Only buildings, markers, exits and places can be selected.", nameof(part)),
        };
    }

    public static string OfPlace(MapPlace place) => $"{PlaceTag}:{place.Id}";

    /// <summary>The building, marker or exit of a place a name means, or null if there isn't one.</summary>
    public static object? PartIn(MapPlace? place, string? name)
    {
        if (place is null || name?.Split(':', 2) is not [var kind, var key])
        {
            return null;
        }

        return kind switch
        {
            BuildingTag => At(place.Buildings, key),
            MarkerTag => At(place.Markers, key),
            ExitTag => At(place.Exits, key),
            _ => null,
        };
    }

    /// <summary>The id of the place a name means, or null if it names something else.</summary>
    public static string? PlaceIdIn(string? name) =>
        name?.Split(':', 2) is [PlaceTag, var id] ? id : null;

    private static T? At<T>(List<T> parts, string key)
        where T : class =>
        int.TryParse(key, out var index) && index >= 0 && index < parts.Count ? parts[index] : null;
}
