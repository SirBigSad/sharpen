// Sharpen Maps. This one file is used twice: Sharpen's map maker builds and saves maps with it, and it's compiled into
// every program that uses Sharpen.Maps, so a game reads its maps exactly as the map maker writes them. That's why it
// uses nothing but .NET itself, and why it lives in its own namespace.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Sharpen.Maps;

/// <summary>
/// A world made with Sharpen's map maker: its zones, the areas inside them, the rooms inside those, and so on, each
/// with its own map. Load one with <c>WorldMap.Load("Data/world.map.json")</c>.
/// </summary>
public sealed class WorldMap
{
    public string Name { get; set; } = "World";

    /// <summary>The places at the top, usually zones.</summary>
    public List<MapPlace> Places { get; } = new();

    public static WorldMap Load(string path) => Parse(File.ReadAllText(path));

    /// <summary>Reads a map from its JSON. A file that isn't a map gives a FormatException that says what's wrong.</summary>
    public static WorldMap Parse(string json) => MapJson.Read(json);

    public string ToJson() => MapJson.Write(this);

    /// <summary>Every place in the world, each one before the places inside it.</summary>
    public IEnumerable<MapPlace> AllPlaces() => Places.SelectMany(place => place.AllPlaces());

    public MapPlace? FindPlace(string id) => AllPlaces().FirstOrDefault(place => place.Id == id);

    public MapPlace Place(string id) =>
        FindPlace(id) ?? throw new KeyNotFoundException($"There's no place called \"{id}\" on the map of {Name}.");

    /// <summary>
    /// Where a place is in the world, from the top down: its zone first and the place itself last, such as Ashvale,
    /// Town square, The Sleeping Fox. Show it so the player always knows where they are.
    /// </summary>
    public IReadOnlyList<MapPlace> PathTo(MapPlace place)
    {
        ArgumentNullException.ThrowIfNull(place);
        foreach (var top in Places)
        {
            if (top.PathTo(place) is { } path)
            {
                return path;
            }
        }

        throw new ArgumentException($"{place.Name} isn't on the map of {Name}.", nameof(place));
    }

    /// <summary>The place a place is inside, or null for a place at the top, such as a zone.</summary>
    public MapPlace? ParentOf(MapPlace place)
    {
        var path = PathTo(place);
        return path.Count > 1 ? path[^2] : null;
    }

    /// <summary>The place at the top that a place is in: its zone, if the top places are zones.</summary>
    public MapPlace ZoneOf(MapPlace place) => PathTo(place)[0];

    /// <summary>The places beside a place: inside the same place, or at the top with it.</summary>
    public List<MapPlace> SiblingsOf(MapPlace place) => ParentOf(place)?.Places ?? Places;
}

/// <summary>
/// A place in the world: a zone, an area, a room, or a room inside a room. It can have its own map, painted square by
/// square like graph paper, with buildings, people, landmarks and exits on it, and it can have places inside it.
/// Positions on the map count squares from the top left.
/// </summary>
public sealed class MapPlace
{
    public MapPlace(string id, string name, int width = 24, int height = 24)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Floor = new MapFloor(width, height);
    }

    /// <summary>The name code uses for the place. Every place in a world has its own.</summary>
    public string Id { get; set; }

    /// <summary>The name players see.</summary>
    public string Name { get; set; }

    /// <summary>What sort of place it is, such as Zone, Area or Room.</summary>
    public string Kind { get; set; } = "Area";

    public string Description { get; set; } = string.Empty;

    /// <summary>Where the place sits among the places beside it, in squares. The map maker lays them out with it.</summary>
    public int X { get; set; }

    public int Y { get; set; }

    /// <summary>The squares of the map, and which of them are floor. The walls follow the floor's edges.</summary>
    public MapFloor Floor { get; }

    public int Width => Floor.Width;

    public int Height => Floor.Height;

    public List<MapBuilding> Buildings { get; } = new();

    /// <summary>People, quest givers and landmarks.</summary>
    public List<MapMarker> Markers { get; } = new();

    public List<MapExit> Exits { get; } = new();

    /// <summary>The places inside this one, such as the rooms of an area.</summary>
    public List<MapPlace> Places { get; } = new();

    /// <summary>Whether the place has a map to show: at least one square of floor.</summary>
    public bool HasMap => Floor.Count > 0;

    /// <summary>The buildings, people and markers, which players can press.</summary>
    public IEnumerable<MapThing> Things => Buildings.Cast<MapThing>().Concat(Markers);

    /// <summary>This place, then every place inside it, however deep.</summary>
    public IEnumerable<MapPlace> AllPlaces() => Places.SelectMany(place => place.AllPlaces()).Prepend(this);

    public MapExit? FindExit(string name) =>
        Exits.FirstOrDefault(exit => string.Equals(exit.Name, name, StringComparison.OrdinalIgnoreCase));

    public bool IsFloor(int x, int y) => Floor[x, y];

    /// <summary>
    /// The walls round the floor, as straight lines along the edges of squares, with gaps where the exits are. Each
    /// line runs from its start to its end, left to right or top to bottom.
    /// </summary>
    public IReadOnlyList<MapLine> Walls()
    {
        var across = new HashSet<(int X, int Y)>();
        var down = new HashSet<(int X, int Y)>();
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x <= Width; x++)
            {
                if (IsAcrossWall(x, y))
                {
                    across.Add((x, y));
                }

                if (IsDownWall(x, y))
                {
                    down.Add((x, y));
                }
            }
        }

        for (var x = 0; x < Width; x++)
        {
            if (IsAcrossWall(x, Height))
            {
                across.Add((x, Height));
            }
        }

        foreach (var exit in Exits)
        {
            (exit.Vertical ? down : across).ExceptWith(exit.Edges());
        }

        return Join(across, vertical: false).Concat(Join(down, vertical: true)).ToList();
    }

    /// <summary>Whether an exit lies along walls, so it's a real way out. Painting floor can leave one stranded.</summary>
    public bool IsOnWall(MapExit exit)
    {
        ArgumentNullException.ThrowIfNull(exit);
        return exit.Edges().All(edge => exit.Vertical ? IsDownWall(edge.X, edge.Y) : IsAcrossWall(edge.X, edge.Y));
    }

    /// <summary>Which way is out through an exit: one square up, down, left or right.</summary>
    public (int X, int Y) Outward(MapExit exit)
    {
        ArgumentNullException.ThrowIfNull(exit);
        return exit.Vertical
            ? (IsFloor(exit.X, exit.Y) ? -1 : 1, 0)
            : (0, IsFloor(exit.X, exit.Y) ? -1 : 1);
    }

    /// <summary>The middle of the square just inside an exit, where a player arriving through it stands.</summary>
    public MapPoint InsideOf(MapExit exit)
    {
        var (outX, outY) = Outward(exit);
        var middle = exit.Middle;
        return new MapPoint(middle.X - outX * 0.5, middle.Y - outY * 0.5);
    }

    /// <summary>The middle of the floor: the floor square nearest the middle of the map.</summary>
    public MapPoint Middle()
    {
        var centre = new MapPoint(Width / 2.0, Height / 2.0);
        var nearest = centre;
        var best = double.MaxValue;
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var square = new MapPoint(x + 0.5, y + 0.5);
                var distance = Math.Pow(square.X - centre.X, 2) + Math.Pow(square.Y - centre.Y, 2);
                if (IsFloor(x, y) && distance < best)
                {
                    best = distance;
                    nearest = square;
                }
            }
        }

        return nearest;
    }

    /// <summary>
    /// Where a player appears on arriving from another place: inside the exit with this name if there is one, else
    /// inside the exit that leads back, else at the door of the building that leads back, else in the middle.
    /// </summary>
    public MapPoint ArrivalFrom(MapPlace from, string? exitName = null)
    {
        ArgumentNullException.ThrowIfNull(from);
        if (exitName is not null && FindExit(exitName) is { } named)
        {
            return InsideOf(named);
        }

        if (Exits.FirstOrDefault(exit => exit.To == from.Id) is { } back)
        {
            return InsideOf(back);
        }

        if (Buildings.FirstOrDefault(building => building.Enter == from.Id) is { } door)
        {
            return door.Door;
        }

        return Middle();
    }

    internal List<MapPlace>? PathTo(MapPlace target)
    {
        if (ReferenceEquals(this, target))
        {
            return new List<MapPlace> { this };
        }

        foreach (var place in Places)
        {
            if (place.PathTo(target) is { } path)
            {
                path.Insert(0, this);
                return path;
            }
        }

        return null;
    }

    /// <summary>Whether the line across the top of square x, y has floor on one side only.</summary>
    private bool IsAcrossWall(int x, int y) => IsFloor(x, y - 1) != IsFloor(x, y);

    /// <summary>Whether the line down the left of square x, y has floor on one side only.</summary>
    private bool IsDownWall(int x, int y) => IsFloor(x - 1, y) != IsFloor(x, y);

    /// <summary>Joins one-square edges into the longest straight lines they make.</summary>
    private static IEnumerable<MapLine> Join(HashSet<(int X, int Y)> edges, bool vertical)
    {
        var lines = vertical
            ? edges.GroupBy(edge => edge.X).Select(group => (Line: group.Key, Steps: group.Select(edge => edge.Y)))
            : edges.GroupBy(edge => edge.Y).Select(group => (Line: group.Key, Steps: group.Select(edge => edge.X)));
        foreach (var (line, steps) in lines.OrderBy(group => group.Line))
        {
            var sorted = steps.Order().ToList();
            var start = sorted[0];
            for (var i = 1; i <= sorted.Count; i++)
            {
                if (i < sorted.Count && sorted[i] == sorted[i - 1] + 1)
                {
                    continue;
                }

                var end = sorted[i - 1] + 1;
                yield return vertical ? new MapLine(line, start, line, end) : new MapLine(start, line, end, line);
                if (i < sorted.Count)
                {
                    start = sorted[i];
                }
            }
        }
    }
}

/// <summary>A map's squares: a grid Width across and Height down, each one floor or not.</summary>
public sealed class MapFloor
{
    /// <summary>The most squares a map can have each way.</summary>
    public const int MaxSize = 200;

    private bool[] _squares;

    public MapFloor(int width, int height)
    {
        RequireSize(width, height);
        Width = width;
        Height = height;
        _squares = new bool[width * height];
    }

    public int Width { get; private set; }

    public int Height { get; private set; }

    /// <summary>How many squares are floor.</summary>
    public int Count => _squares.Count(square => square);

    /// <summary>Whether a square is floor. Squares off the map never are.</summary>
    public bool this[int x, int y]
    {
        get => Contains(x, y) && _squares[y * Width + x];
        set
        {
            if (!Contains(x, y))
            {
                throw new ArgumentOutOfRangeException(nameof(x), $"{x}, {y} is off the map, which is {Width} by {Height} squares.");
            }

            _squares[y * Width + x] = value;
        }
    }

    public bool Contains(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

    /// <summary>Makes every square in a rectangle floor, or clears it. Squares off the map are left out.</summary>
    public void Fill(int x, int y, int width, int height, bool floor = true)
    {
        for (var row = Math.Max(y, 0); row < Math.Min(y + height, Height); row++)
        {
            for (var column = Math.Max(x, 0); column < Math.Min(x + width, Width); column++)
            {
                _squares[row * Width + column] = floor;
            }
        }
    }

    /// <summary>Changes the map's size, keeping the squares that still fit from the top left.</summary>
    public void Resize(int width, int height)
    {
        RequireSize(width, height);
        var squares = new bool[width * height];
        for (var y = 0; y < Math.Min(height, Height); y++)
        {
            for (var x = 0; x < Math.Min(width, Width); x++)
            {
                squares[y * width + x] = _squares[y * Width + x];
            }
        }

        (_squares, Width, Height) = (squares, width, height);
    }

    /// <summary>The map as rows of text, top to bottom: # for floor and . for not.</summary>
    public IEnumerable<string> Rows() =>
        Enumerable.Range(0, Height).Select(y => new string(Enumerable.Range(0, Width).Select(x => this[x, y] ? '#' : '.').ToArray()));

    private static void RequireSize(int width, int height)
    {
        if (width < 1 || height < 1 || width > MaxSize || height > MaxSize)
        {
            throw new ArgumentOutOfRangeException(nameof(width), $"A map is 1 to {MaxSize} squares each way, not {width} by {height}.");
        }
    }
}

/// <summary>Something on a map that players can press: a building, or a marker for a person, quest or landmark.</summary>
public abstract class MapThing
{
    public string Name { get; set; } = string.Empty;

    /// <summary>What players read about it, such as on pressing it.</summary>
    public string Description { get; set; } = string.Empty;

    public ConsoleColor Color { get; set; } = ConsoleColor.Gray;
}

/// <summary>A building: a rectangle with its top-left corner at X, Y. Enter is the place inside it, if it has one.</summary>
public sealed class MapBuilding : MapThing
{
    public double X { get; set; }

    public double Y { get; set; }

    public double Width { get; set; } = 4;

    public double Height { get; set; } = 4;

    /// <summary>The id of the place inside the building, such as an inn's common room, or null if it can't be entered.</summary>
    public string? Enter { get; set; }

    /// <summary>The point just outside the middle of the building's bottom edge, where a player leaving it stands.</summary>
    public MapPoint Door => new(X + Width / 2, Y + Height + 0.75);
}

public enum MarkerKind
{
    /// <summary>Someone to talk to.</summary>
    Person,

    /// <summary>Someone or something with a quest.</summary>
    Quest,

    /// <summary>A place of interest, such as a well or a shrine.</summary>
    Landmark,
}

/// <summary>A person, quest or landmark: a round mark centred on X, Y, Size squares across.</summary>
public sealed class MapMarker : MapThing
{
    public MarkerKind Kind { get; set; }

    public double X { get; set; }

    public double Y { get; set; }

    public double Size { get; set; } = 1;
}

/// <summary>
/// A way out of a place: a gap in a wall, Length squares long. It starts at X, Y on the lines between squares and runs
/// across, or down if it's Vertical. It leads to the place whose id is To, arriving at that place's exit called Arrive.
/// </summary>
public sealed class MapExit
{
    public string Name { get; set; } = string.Empty;

    public int X { get; set; }

    public int Y { get; set; }

    public int Length { get; set; } = 2;

    public bool Vertical { get; set; }

    /// <summary>The id of the place it leads to, or null if it doesn't lead anywhere yet.</summary>
    public string? To { get; set; }

    /// <summary>The name of the exit to arrive at there, or null to arrive at the exit that leads back.</summary>
    public string? Arrive { get; set; }

    /// <summary>The middle of the gap.</summary>
    public MapPoint Middle => Vertical ? new MapPoint(X, Y + Length / 2.0) : new MapPoint(X + Length / 2.0, Y);

    /// <summary>The one-square edges the gap covers, each named by the square it starts at.</summary>
    public IEnumerable<(int X, int Y)> Edges() =>
        Enumerable.Range(0, Length).Select(step => Vertical ? (X, Y + step) : (X + step, Y));
}

/// <summary>A point on a map, in squares from the top left.</summary>
public readonly record struct MapPoint(double X, double Y);

/// <summary>A straight line on a map, such as a wall, in squares from the top left.</summary>
public readonly record struct MapLine(int FromX, int FromY, int ToX, int ToY);

/// <summary>Something a map can be drawn on: a Sharpen UI drawing in a game, or the map maker's canvas in Sharpen.</summary>
public interface IMapCanvas
{
    /// <summary>A soft tint with no edge, such as the floor.</summary>
    void Shade(double x, double y, double width, double height, ConsoleColor color);

    void Line(double fromX, double fromY, double toX, double toY, ConsoleColor color);

    /// <summary>A rectangle: tinted inside with a solid edge when filled, otherwise just the edge.</summary>
    void Rectangle(double x, double y, double width, double height, ConsoleColor color, bool filled);

    /// <summary>A circle: solid when filled, otherwise a ring.</summary>
    void Circle(double x, double y, double radius, ConsoleColor color, bool filled);

    /// <summary>Words centred on x, y, size squares tall.</summary>
    void Text(double x, double y, string text, ConsoleColor color, double size);
}

/// <summary>
/// Draws places the same way everywhere: the floor tinted, walls round it, exits with their names outside, then
/// buildings, people and markers, then the player. Everything is moved in by Margin, leaving room round the map for
/// exits that lead off its edge.
/// </summary>
public static class MapPainter
{
    /// <summary>The room round a map, in squares.</summary>
    public const double Margin = 2;

    private const ConsoleColor FloorColor = ConsoleColor.Gray;
    private const ConsoleColor WallColor = ConsoleColor.Gray;
    private const ConsoleColor ExitColor = ConsoleColor.Green;
    private const ConsoleColor NameColor = ConsoleColor.White;
    private const ConsoleColor CaptionColor = ConsoleColor.Gray;
    private const ConsoleColor PlayerColor = ConsoleColor.Yellow;
    private const double PlayerRadius = 0.55;

    /// <summary>The size of a place's drawing: its map with the margin all round.</summary>
    public static (double Width, double Height) SizeOf(MapPlace place)
    {
        ArgumentNullException.ThrowIfNull(place);
        return (place.Width + 2 * Margin, place.Height + 2 * Margin);
    }

    public static void Paint(IMapCanvas canvas, MapPlace place, MapPoint? player = null)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(place);
        PaintFloor(canvas, place);
        foreach (var wall in place.Walls())
        {
            canvas.Line(wall.FromX + Margin, wall.FromY + Margin, wall.ToX + Margin, wall.ToY + Margin, WallColor);
        }

        foreach (var exit in place.Exits)
        {
            PaintExit(canvas, place, exit);
        }

        foreach (var building in place.Buildings)
        {
            PaintBuilding(canvas, building);
        }

        foreach (var marker in place.Markers)
        {
            PaintMarker(canvas, marker);
        }

        if (player is { } at)
        {
            canvas.Circle(at.X + Margin, at.Y + Margin, PlayerRadius, PlayerColor, filled: true);
        }
    }

    /// <summary>
    /// The area to press for an exit in a drawing: the gap, from a square inside it to two squares outside, so it's
    /// easy to hit with a finger.
    /// </summary>
    public static (double X, double Y, double Width, double Height) ExitArea(MapPlace place, MapExit exit)
    {
        ArgumentNullException.ThrowIfNull(place);
        ArgumentNullException.ThrowIfNull(exit);
        var (outX, outY) = place.Outward(exit);
        var (x, y) = (exit.X + Margin, exit.Y + Margin);
        return exit.Vertical
            ? (Math.Min(x - outX, x + 2 * outX), y, 3, exit.Length)
            : (x, Math.Min(y - outY, y + 2 * outY), exit.Length, 3);
    }

    /// <summary>The area to press for a building or marker in a drawing.</summary>
    public static (double X, double Y, double Width, double Height) AreaOf(MapThing thing) => thing switch
    {
        MapBuilding building => (building.X + Margin, building.Y + Margin, building.Width, building.Height),
        MapMarker marker => (marker.X - marker.Size / 2 + Margin, marker.Y - marker.Size / 2 + Margin, marker.Size, marker.Size),
        _ => throw new ArgumentException("Only buildings and markers are drawn on a map.", nameof(thing)),
    };

    /// <summary>What an exit is called on the map: N, E, S or W for the four ways, otherwise its name.</summary>
    public static string LabelOf(MapExit exit)
    {
        ArgumentNullException.ThrowIfNull(exit);
        return exit.Name.ToLowerInvariant() switch
        {
            "north" => "N",
            "east" => "E",
            "south" => "S",
            "west" => "W",
            _ => exit.Name,
        };
    }

    /// <summary>Tints the floor in as few rectangles as it takes: runs of floor along each row, joined down while they match.</summary>
    private static void PaintFloor(IMapCanvas canvas, MapPlace place)
    {
        var open = new Dictionary<(int Start, int Length), int>();
        for (var y = 0; y <= place.Height; y++)
        {
            var runs = y < place.Height ? RunsOfFloor(place, y).ToList() : new List<(int Start, int Length)>();
            foreach (var ended in open.Keys.Where(run => !runs.Contains(run)).ToList())
            {
                canvas.Shade(ended.Start + Margin, open[ended] + Margin, ended.Length, y - open[ended], FloorColor);
                open.Remove(ended);
            }

            foreach (var run in runs.Where(run => !open.ContainsKey(run)))
            {
                open[run] = y;
            }
        }
    }

    private static IEnumerable<(int Start, int Length)> RunsOfFloor(MapPlace place, int y)
    {
        var x = 0;
        while (x < place.Width)
        {
            if (!place.IsFloor(x, y))
            {
                x++;
                continue;
            }

            var start = x;
            while (x < place.Width && place.IsFloor(x, y))
            {
                x++;
            }

            yield return (start, x - start);
        }
    }

    /// <summary>A gap in the wall with a short path leading out, and the exit's name beyond it.</summary>
    private static void PaintExit(IMapCanvas canvas, MapPlace place, MapExit exit)
    {
        var (outX, outY) = place.Outward(exit);
        var (fromX, fromY) = (exit.X + Margin, exit.Y + Margin);
        var (toX, toY) = exit.Vertical ? (fromX, fromY + exit.Length) : (fromX + exit.Length, fromY);
        canvas.Line(fromX, fromY, fromX + outX, fromY + outY, WallColor);
        canvas.Line(toX, toY, toX + outX, toY + outY, WallColor);
        var middle = exit.Middle;
        var label = LabelOf(exit);
        canvas.Text(middle.X + Margin + outX * 1.5, middle.Y + Margin + outY * 1.5, label, ExitColor, label.Length == 1 ? 1 : 0.7);
    }

    /// <summary>The building, tinted, with its name inside, and a door on its bottom edge if it can be entered.</summary>
    private static void PaintBuilding(IMapCanvas canvas, MapBuilding building)
    {
        var (x, y) = (building.X + Margin, building.Y + Margin);
        canvas.Rectangle(x, y, building.Width, building.Height, building.Color, filled: true);
        if (building.Enter is not null)
        {
            var middle = x + building.Width / 2;
            canvas.Line(middle - 0.5, y + building.Height, middle + 0.5, y + building.Height, ExitColor);
        }

        if (building.Name.Length > 0)
        {
            var size = Math.Min(0.9, Math.Min(building.Height * 0.45, building.Width / (building.Name.Length * 0.6)));
            canvas.Text(x + building.Width / 2, y + building.Height / 2, building.Name, NameColor, size);
        }
    }

    /// <summary>A person as a dot, a quest as a ring round an !, a landmark as a ring round a dot, each named underneath.</summary>
    private static void PaintMarker(IMapCanvas canvas, MapMarker marker)
    {
        var (x, y) = (marker.X + Margin, marker.Y + Margin);
        var radius = marker.Size / 2;
        switch (marker.Kind)
        {
            case MarkerKind.Quest:
                canvas.Circle(x, y, radius, marker.Color, filled: false);
                canvas.Text(x, y, "!", marker.Color, marker.Size * 0.75);
                break;
            case MarkerKind.Landmark:
                canvas.Circle(x, y, radius, marker.Color, filled: false);
                canvas.Circle(x, y, radius * 0.35, marker.Color, filled: true);
                break;
            default:
                canvas.Circle(x, y, radius, marker.Color, filled: true);
                break;
        }

        if (marker.Name.Length > 0)
        {
            canvas.Text(x, y + radius + 0.55, marker.Name, CaptionColor, 0.6);
        }
    }
}

/// <summary>Maps as JSON: readable, so the file makes sense opened as text, with the floor drawn in # and .</summary>
internal static class MapJson
{
    private const string Format = "sharpen-map";
    private const int Version = 1;

    // The same text on every computer and phone, so a map syncs and compares cleanly.
    private static readonly JsonWriterOptions WriterOptions = new()
    {
        Indented = true,
        NewLine = "\n",
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static WorldMap Read(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object || Text(root, "format") != Format)
            {
                throw new FormatException("This isn't a Sharpen map. Maps start with \"format\": \"sharpen-map\".");
            }

            var world = new WorldMap { Name = Text(root, "name") ?? "World" };
            world.Places.AddRange(Items(root, "places").Select(ReadPlace));
            return world;
        }
        catch (JsonException e)
        {
            throw new FormatException($"The map isn't valid JSON: {e.Message}", e);
        }
    }

    public static string Write(WorldMap world)
    {
        ArgumentNullException.ThrowIfNull(world);
        using var buffer = new MemoryStream();
        using (var json = new Utf8JsonWriter(buffer, WriterOptions))
        {
            json.WriteStartObject();
            json.WriteString("format", Format);
            json.WriteNumber("version", Version);
            json.WriteString("name", world.Name);
            WriteArray(json, "places", world.Places, WritePlace);
            json.WriteEndObject();
        }

        return Encoding.UTF8.GetString(buffer.GetBuffer(), 0, (int)buffer.Length) + "\n";
    }

    private static MapPlace ReadPlace(JsonElement element)
    {
        var id = Text(element, "id") ?? throw new FormatException("A place on the map has no id.");
        var width = Math.Clamp(Int(element, "width", 24), 1, MapFloor.MaxSize);
        var height = Math.Clamp(Int(element, "height", 24), 1, MapFloor.MaxSize);
        var place = new MapPlace(id, Text(element, "name") ?? id, width, height)
        {
            Kind = Text(element, "kind") ?? "Area",
            Description = Text(element, "description") ?? string.Empty,
            X = Int(element, "x", 0),
            Y = Int(element, "y", 0),
        };

        var rows = Items(element, "floor").Select(row => row.GetString() ?? string.Empty).ToList();
        for (var y = 0; y < Math.Min(rows.Count, place.Height); y++)
        {
            for (var x = 0; x < Math.Min(rows[y].Length, place.Width); x++)
            {
                place.Floor[x, y] = rows[y][x] == '#';
            }
        }

        place.Buildings.AddRange(Items(element, "buildings").Select(ReadBuilding));
        place.Markers.AddRange(Items(element, "markers").Select(ReadMarker));
        place.Exits.AddRange(Items(element, "exits").Select(ReadExit));
        place.Places.AddRange(Items(element, "places").Select(ReadPlace));
        return place;
    }

    private static MapBuilding ReadBuilding(JsonElement element) =>
        ReadThing(element, new MapBuilding
        {
            X = Number(element, "x", 0),
            Y = Number(element, "y", 0),
            Width = Number(element, "width", 4),
            Height = Number(element, "height", 4),
            Enter = Text(element, "enter"),
        });

    private static MapMarker ReadMarker(JsonElement element) =>
        ReadThing(element, new MapMarker
        {
            Kind = Enum.TryParse<MarkerKind>(Text(element, "kind"), out var kind) ? kind : MarkerKind.Person,
            X = Number(element, "x", 0),
            Y = Number(element, "y", 0),
            Size = Number(element, "size", 1),
        });

    private static T ReadThing<T>(JsonElement element, T thing)
        where T : MapThing
    {
        thing.Name = Text(element, "name") ?? string.Empty;
        thing.Description = Text(element, "description") ?? string.Empty;
        thing.Color = Enum.TryParse<ConsoleColor>(Text(element, "color"), out var color) ? color : ConsoleColor.Gray;
        return thing;
    }

    private static MapExit ReadExit(JsonElement element) => new()
    {
        Name = Text(element, "name") ?? string.Empty,
        X = Int(element, "x", 0),
        Y = Int(element, "y", 0),
        Length = Math.Max(Int(element, "length", 2), 1),
        Vertical = element.TryGetProperty("vertical", out var vertical) && vertical.ValueKind == JsonValueKind.True,
        To = Text(element, "to"),
        Arrive = Text(element, "arrive"),
    };

    private static void WritePlace(Utf8JsonWriter json, MapPlace place)
    {
        json.WriteStartObject();
        json.WriteString("id", place.Id);
        json.WriteString("name", place.Name);
        json.WriteString("kind", place.Kind);
        json.WriteString("description", place.Description);
        json.WriteNumber("x", place.X);
        json.WriteNumber("y", place.Y);
        json.WriteNumber("width", place.Width);
        json.WriteNumber("height", place.Height);
        WriteArray(json, "floor", place.HasMap ? place.Floor.Rows() : Enumerable.Empty<string>(), (writer, row) => writer.WriteStringValue(row));
        WriteArray(json, "buildings", place.Buildings, WriteBuilding);
        WriteArray(json, "markers", place.Markers, WriteMarker);
        WriteArray(json, "exits", place.Exits, WriteExit);
        WriteArray(json, "places", place.Places, WritePlace);
        json.WriteEndObject();
    }

    private static void WriteBuilding(Utf8JsonWriter json, MapBuilding building)
    {
        json.WriteStartObject();
        WriteThing(json, building);
        json.WriteNumber("x", building.X);
        json.WriteNumber("y", building.Y);
        json.WriteNumber("width", building.Width);
        json.WriteNumber("height", building.Height);
        if (building.Enter is { } enter)
        {
            json.WriteString("enter", enter);
        }

        json.WriteEndObject();
    }

    private static void WriteMarker(Utf8JsonWriter json, MapMarker marker)
    {
        json.WriteStartObject();
        WriteThing(json, marker);
        json.WriteString("kind", marker.Kind.ToString());
        json.WriteNumber("x", marker.X);
        json.WriteNumber("y", marker.Y);
        json.WriteNumber("size", marker.Size);
        json.WriteEndObject();
    }

    private static void WriteThing(Utf8JsonWriter json, MapThing thing)
    {
        json.WriteString("name", thing.Name);
        json.WriteString("description", thing.Description);
        json.WriteString("color", thing.Color.ToString());
    }

    private static void WriteExit(Utf8JsonWriter json, MapExit exit)
    {
        json.WriteStartObject();
        json.WriteString("name", exit.Name);
        json.WriteNumber("x", exit.X);
        json.WriteNumber("y", exit.Y);
        json.WriteNumber("length", exit.Length);
        json.WriteBoolean("vertical", exit.Vertical);
        if (exit.To is { } to)
        {
            json.WriteString("to", to);
        }

        if (exit.Arrive is { } arrive)
        {
            json.WriteString("arrive", arrive);
        }

        json.WriteEndObject();
    }

    private static void WriteArray<T>(Utf8JsonWriter json, string name, IEnumerable<T> items, Action<Utf8JsonWriter, T> write)
    {
        json.WriteStartArray(name);
        foreach (var item in items)
        {
            write(json, item);
        }

        json.WriteEndArray();
    }

    private static IEnumerable<JsonElement> Items(JsonElement element, string name) =>
        element.TryGetProperty(name, out var array) && array.ValueKind == JsonValueKind.Array
            ? array.EnumerateArray()
            : Enumerable.Empty<JsonElement>();

    private static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static int Int(JsonElement element, string name, int fallback) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : fallback;

    private static double Number(JsonElement element, string name, double fallback) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number ? value.GetDouble() : fallback;
}
