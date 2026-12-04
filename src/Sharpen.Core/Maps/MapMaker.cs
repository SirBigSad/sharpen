using System.Globalization;
using System.Text;
using Sharpen.Maps;

namespace Sharpen.Core.Maps;

/// <summary>
/// What Sharpen's map maker does to a map. Positions are in squares; buildings and markers snap to half squares and
/// exits to whole ones, and everything stays on the map.
/// </summary>
public static class MapMaker
{
    /// <summary>Map files end with this, such as Data/world.map.json.</summary>
    public const string FileSuffix = ".map.json";

    /// <summary>The size a new area or room's map starts at.</summary>
    public const int NewMapSize = 24;

    /// <summary>The most places a world can hold, so a slip can't make one too big to draw.</summary>
    public const int MaxPlaces = 500;

    private const int Wall = 2;

    /// <summary>The squares between places laid out side by side, leaving room for names and exits.</summary>
    private const int LayoutGap = 6;
    private const double Snap = 0.5;
    private const double Smallest = 1;

    private static readonly ConsoleColor[] BuildingColors =
        [ConsoleColor.DarkBlue, ConsoleColor.DarkYellow, ConsoleColor.DarkMagenta, ConsoleColor.DarkGreen, ConsoleColor.DarkCyan, ConsoleColor.DarkRed];

    public static bool IsMapFile(string fileName) => fileName.EndsWith(FileSuffix, StringComparison.OrdinalIgnoreCase);

    /// <summary>A new world: one zone with one area in it, whose floor is a room with walls all round.</summary>
    public static WorldMap NewWorld()
    {
        var world = new WorldMap();
        var zone = AddPlace(world, null, "First zone");
        AddPlace(world, zone, "First area");
        return world;
    }

    /// <summary>Opens a map file's text: a new world if it's empty, or null with the reason if it isn't a map.</summary>
    public static WorldMap? Open(string text, out string? whyNot)
    {
        ArgumentNullException.ThrowIfNull(text);
        whyNot = null;
        if (string.IsNullOrWhiteSpace(text))
        {
            return NewWorld();
        }

        try
        {
            return WorldMap.Parse(text);
        }
        catch (FormatException e)
        {
            whyNot = e.Message;
            return null;
        }
    }

    /// <summary>What a new place is called at a depth: zones at the top, areas in zones, rooms below that.</summary>
    public static string KindAt(int depth) => depth switch
    {
        0 => "Zone",
        1 => "Area",
        _ => "Room",
    };

    /// <summary>
    /// Adds a place inside another, or at the top when parent is null, to the right of the places beside it. Areas
    /// and rooms start with a floor and walls all round; zones start empty, as they hold areas rather than a map.
    /// </summary>
    public static MapPlace AddPlace(WorldMap world, MapPlace? parent, string name)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (world.AllPlaces().Count() >= MaxPlaces)
        {
            throw new InvalidOperationException($"A world can hold {MaxPlaces} places.");
        }

        var siblings = parent?.Places ?? world.Places;
        var depth = parent is null ? 0 : world.PathTo(parent).Count;
        var place = new MapPlace(UniqueId(world, name), name.Trim(), NewMapSize, NewMapSize)
        {
            Kind = KindAt(depth),
            X = siblings.Select(sibling => sibling.X + LayoutWidth(sibling) + LayoutGap).DefaultIfEmpty(0).Max(),
        };

        if (depth > 0)
        {
            place.Floor.Fill(Wall, Wall, NewMapSize - 2 * Wall, NewMapSize - 2 * Wall);
        }

        siblings.Add(place);
        return place;
    }

    /// <summary>How wide a place is in a layout of the places beside it: its map, or a card if it has none.</summary>
    public static int LayoutWidth(MapPlace place) => place.HasMap ? place.Width : 12;

    public static int LayoutHeight(MapPlace place) => place.HasMap ? place.Height : 8;

    /// <summary>Takes a place, and everything inside it, off the map, and clears the exits and doors that led there.</summary>
    public static void RemovePlace(WorldMap world, MapPlace place)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(place);
        var gone = place.AllPlaces().Select(removed => removed.Id).ToHashSet(StringComparer.Ordinal);
        world.SiblingsOf(place).Remove(place);
        foreach (var remaining in world.AllPlaces())
        {
            foreach (var exit in remaining.Exits.Where(exit => exit.To is { } to && gone.Contains(to)))
            {
                exit.To = null;
                exit.Arrive = null;
            }

            foreach (var building in remaining.Buildings.Where(building => building.Enter is { } enter && gone.Contains(enter)))
            {
                building.Enter = null;
            }
        }
    }

    /// <summary>Renames a place's id, keeping every exit and door that leads there pointing at it.</summary>
    public static void ChangeId(WorldMap world, MapPlace place, string id)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(place);
        var newId = Slug(id);
        if (newId.Length == 0 || newId == place.Id)
        {
            return;
        }

        newId = UniqueId(world, newId);
        foreach (var other in world.AllPlaces())
        {
            foreach (var exit in other.Exits.Where(exit => exit.To == place.Id))
            {
                exit.To = newId;
            }

            foreach (var building in other.Buildings.Where(building => building.Enter == place.Id))
            {
                building.Enter = newId;
            }
        }

        place.Id = newId;
    }

    /// <summary>An id made from a name, such as town-square for Town Square, that no other place in the world has.</summary>
    public static string UniqueId(WorldMap world, string name)
    {
        ArgumentNullException.ThrowIfNull(world);
        var taken = world.AllPlaces().Select(place => place.Id).ToHashSet(StringComparer.Ordinal);
        var stem = Slug(name);
        stem = stem.Length == 0 ? "place" : stem;
        var id = stem;
        for (var n = 2; taken.Contains(id); n++)
        {
            id = string.Create(CultureInfo.InvariantCulture, $"{stem}-{n}");
        }

        return id;
    }

    /// <summary>Moves a place in the layout of the places beside it.</summary>
    public static void MovePlace(MapPlace place, int x, int y)
    {
        ArgumentNullException.ThrowIfNull(place);
        (place.X, place.Y) = (x, y);
    }

    /// <summary>Paints squares as floor, or clears them. Squares off the map are left out.</summary>
    public static void Paint(MapPlace place, IEnumerable<(int X, int Y)> squares, bool floor)
    {
        ArgumentNullException.ThrowIfNull(place);
        ArgumentNullException.ThrowIfNull(squares);
        foreach (var (x, y) in squares.Where(square => place.Floor.Contains(square.X, square.Y)))
        {
            place.Floor[x, y] = floor;
        }
    }

    /// <summary>
    /// Changes the size of a place's map, keeping what fits from the top left. Buildings and markers move back onto
    /// it, and exits that no longer fit go.
    /// </summary>
    public static void ResizeMap(MapPlace place, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(place);
        place.Floor.Resize(Math.Clamp(width, 1, MapFloor.MaxSize), Math.Clamp(height, 1, MapFloor.MaxSize));
        foreach (var building in place.Buildings)
        {
            ResizeBuilding(place, building, building.X, building.Y, building.Width, building.Height);
        }

        foreach (var marker in place.Markers)
        {
            MoveMarker(place, marker, marker.X, marker.Y, marker.Size);
        }

        place.Exits.RemoveAll(exit => exit.Vertical
            ? exit.X > place.Width || exit.Y + exit.Length > place.Height
            : exit.Y > place.Height || exit.X + exit.Length > place.Width);
    }

    /// <summary>A new building near a point: four squares by three, inside the map.</summary>
    public static MapBuilding AddBuilding(MapPlace place, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(place);
        var building = new MapBuilding
        {
            Name = NextName(place.Buildings.Select(b => b.Name), "Building"),
            Color = BuildingColors[place.Buildings.Count % BuildingColors.Length],
        };
        ResizeBuilding(place, building, x - 2, y - 1.5, 4, 3);
        place.Buildings.Add(building);
        return building;
    }

    /// <summary>Moves and resizes a building, snapped to half squares, at least a square each way and on the map.</summary>
    public static void ResizeBuilding(MapPlace place, MapBuilding building, double x, double y, double width, double height)
    {
        ArgumentNullException.ThrowIfNull(place);
        ArgumentNullException.ThrowIfNull(building);
        building.Width = Math.Clamp(Snapped(width), Smallest, place.Width);
        building.Height = Math.Clamp(Snapped(height), Smallest, place.Height);
        building.X = Math.Clamp(Snapped(x), 0, place.Width - building.Width);
        building.Y = Math.Clamp(Snapped(y), 0, place.Height - building.Height);
    }

    /// <summary>A new person, quest or landmark at a point.</summary>
    public static MapMarker AddMarker(MapPlace place, MarkerKind kind, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(place);
        var marker = new MapMarker
        {
            Kind = kind,
            Name = NextName(place.Markers.Where(m => m.Kind == kind).Select(m => m.Name), kind.ToString()),
            Color = kind switch
            {
                MarkerKind.Person => ConsoleColor.Cyan,
                MarkerKind.Quest => ConsoleColor.Yellow,
                _ => ConsoleColor.Magenta,
            },
        };
        MoveMarker(place, marker, x, y, 1);
        place.Markers.Add(marker);
        return marker;
    }

    /// <summary>Moves and resizes a marker, snapped to half squares, at least a square across and on the map.</summary>
    public static void MoveMarker(MapPlace place, MapMarker marker, double x, double y, double size)
    {
        ArgumentNullException.ThrowIfNull(place);
        ArgumentNullException.ThrowIfNull(marker);
        marker.Size = Math.Clamp(Snapped(size), Smallest, Math.Min(place.Width, place.Height));
        var half = marker.Size / 2;
        marker.X = Math.Clamp(Snapped(x), half, place.Width - half);
        marker.Y = Math.Clamp(Snapped(y), half, place.Height - half);
    }

    /// <summary>
    /// Adds an exit on the wall nearest a point, if one is within a square: two squares wide where the wall allows,
    /// named for the way it faces, such as north. Null when there's no wall near enough.
    /// </summary>
    public static MapExit? AddExit(MapPlace place, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(place);
        var nearest = NearestWall(place, x, y);
        if (nearest is not { } edge)
        {
            return null;
        }

        // Two squares wide, reaching on from the square pressed or back from it, if the wall has room; else one.
        var exit = new[] { 0, -1 }
            .Select(back => edge.Vertical
                ? new MapExit { X = edge.X, Y = edge.Y + back, Length = 2, Vertical = true }
                : new MapExit { X = edge.X + back, Y = edge.Y, Length = 2 })
            .FirstOrDefault(wider => place.IsOnWall(wider) && !Overlaps(place, wider, except: null))
            ?? new MapExit { X = edge.X, Y = edge.Y, Length = 1, Vertical = edge.Vertical };
        exit.Name = NextName(place.Exits.Select(e => e.Name), Facing(place, exit));
        place.Exits.Add(exit);
        return exit;
    }

    /// <summary>Moves and resizes an exit along the walls. False, leaving it as it was, if it wouldn't be on a wall.</summary>
    public static bool MoveExit(MapPlace place, MapExit exit, int x, int y, int length, bool vertical)
    {
        ArgumentNullException.ThrowIfNull(place);
        ArgumentNullException.ThrowIfNull(exit);
        var moved = new MapExit { X = x, Y = y, Length = length, Vertical = vertical };
        if (length < 1 || !place.IsOnWall(moved) || Overlaps(place, moved, except: exit))
        {
            return false;
        }

        (exit.X, exit.Y, exit.Length, exit.Vertical) = (x, y, length, vertical);
        return true;
    }

    /// <summary>
    /// Points an exit at another place, arriving at one of its exits. Both ways points that exit back at this one, so
    /// the way back works too. A null target clears the link.
    /// </summary>
    public static void Link(MapPlace place, MapExit exit, MapPlace? target, MapExit? arrival, bool bothWays)
    {
        ArgumentNullException.ThrowIfNull(place);
        ArgumentNullException.ThrowIfNull(exit);
        exit.To = target?.Id;
        exit.Arrive = target is null ? null : arrival?.Name;
        if (bothWays && target is not null && arrival is not null)
        {
            arrival.To = place.Id;
            arrival.Arrive = exit.Name;
        }
    }

    /// <summary>The exits that lead to a place, from anywhere in the world, with the place each one is in.</summary>
    public static IEnumerable<(MapPlace From, MapExit Exit)> ExitsInto(WorldMap world, MapPlace place)
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(place);
        return world.AllPlaces().SelectMany(source => source.Exits.Where(exit => exit.To == place.Id).Select(exit => (source, exit)));
    }

    /// <summary>Snaps to the nearest half square.</summary>
    public static double Snapped(double value) => Math.Round(value / Snap, MidpointRounding.AwayFromZero) * Snap;

    private static (int X, int Y, bool Vertical)? NearestWall(MapPlace place, double x, double y)
    {
        (int X, int Y, bool Vertical)? best = null;
        var bestDistance = 1.0;
        var near = (X: (int)Math.Floor(x), Y: (int)Math.Floor(y));
        for (var gy = near.Y - 1; gy <= near.Y + 2; gy++)
        {
            for (var gx = near.X - 1; gx <= near.X + 2; gx++)
            {
                Consider(gx, gy, vertical: false, distance: Distance(x, y, gx + 0.5, gy));
                Consider(gx, gy, vertical: true, distance: Distance(x, y, gx, gy + 0.5));
            }
        }

        return best;

        void Consider(int gx, int gy, bool vertical, double distance)
        {
            var edge = new MapExit { X = gx, Y = gy, Length = 1, Vertical = vertical };
            if (distance < bestDistance && place.IsOnWall(edge) && !Overlaps(place, edge, except: null))
            {
                best = (gx, gy, vertical);
                bestDistance = distance;
            }
        }
    }

    private static double Distance(double x1, double y1, double x2, double y2) => Math.Sqrt(Math.Pow(x1 - x2, 2) + Math.Pow(y1 - y2, 2));

    private static bool Overlaps(MapPlace place, MapExit exit, MapExit? except) =>
        place.Exits.Any(other => other != except && other.Vertical == exit.Vertical && other.Edges().Intersect(exit.Edges()).Any());

    /// <summary>north, south, east or west: the way out of the room an exit faces.</summary>
    private static string Facing(MapPlace place, MapExit exit) => place.Outward(exit) switch
    {
        (0, -1) => "north",
        (0, 1) => "south",
        (-1, 0) => "west",
        _ => "east",
    };

    /// <summary>The name, or the name with the first free number after it, such as Building 2.</summary>
    private static string NextName(IEnumerable<string> taken, string name)
    {
        var names = taken.ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (!names.Contains(name))
        {
            return name;
        }

        var n = 2;
        while (names.Contains(string.Create(CultureInfo.InvariantCulture, $"{name} {n}")))
        {
            n++;
        }

        return string.Create(CultureInfo.InvariantCulture, $"{name} {n}");
    }

    private static string Slug(string name)
    {
        var slug = new StringBuilder();
        foreach (var c in name.Trim().ToLowerInvariant())
        {
            if (char.IsAsciiLetterOrDigit(c))
            {
                slug.Append(c);
            }
            else if (slug.Length > 0 && slug[^1] != '-')
            {
                slug.Append('-');
            }
        }

        return slug.ToString().TrimEnd('-');
    }
}
