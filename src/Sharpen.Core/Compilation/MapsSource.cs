namespace Sharpen.Core.Compilation;

/// <summary>
/// Sharpen Maps, added only to programs that mention <c>Sharpen.Maps</c> (see <see cref="IsUsedBy"/>): maps from
/// Sharpen's map maker, read by the very code the map maker writes them with (Maps/WorldMap.cs, built into Sharpen and
/// copied in here), and page.Map and page.Location to show them on Sharpen UI pages.
/// </summary>
internal static class MapsSource
{
    public const string FileName = "Sharpen.Maps.g.cs";

    public const string PagesFileName = "Sharpen.Maps.Pages.g.cs";

    private const string Namespace = "Sharpen.Maps";

    private const string ModelResource = "Sharpen.Maps.WorldMap.cs";

    public static bool IsUsedBy(IReadOnlyList<SourceFile> sources) =>
        sources.Any(source => source.Text.Contains(Namespace, StringComparison.Ordinal));

    /// <summary>The maps themselves: Maps/WorldMap.cs, exactly as Sharpen is built with it.</summary>
    public static string Text { get; } = ReadModel();

    public const string PagesText = """
        namespace Sharpen.Maps
        {
            using System;
            using System.Linq;
            using Sharpen.UI;

            /// <summary>Maps from Sharpen's map maker on Sharpen UI pages.</summary>
            public static class MapPages
            {
                /// <summary>
                /// Draws a place's map: its floor and walls, exits, buildings, people and markers, and the player at player
                /// if you give a point. Pressing an exit runs onExit with it; pressing a building, person or marker runs
                /// onPress with it.
                /// </summary>
                public static void Map(this Page page, MapPlace place, MapPoint? player = null, Action<MapExit>? onExit = null, Action<MapThing>? onPress = null)
                {
                    ArgumentNullException.ThrowIfNull(page);
                    ArgumentNullException.ThrowIfNull(place);
                    var (width, height) = MapPainter.SizeOf(place);
                    page.Drawing($"Map of {place.Name}", width, height, drawing =>
                    {
                        MapPainter.Paint(new DrawingCanvas(drawing), place, player);
                        if (onExit is not null)
                        {
                            foreach (var exit in place.Exits)
                            {
                                var (x, y, w, h) = MapPainter.ExitArea(place, exit);
                                drawing.Button(x, y, w, h, $"Go {exit.Name}", () => onExit(exit));
                            }
                        }

                        if (onPress is not null)
                        {
                            foreach (var thing in place.Things)
                            {
                                var (x, y, w, h) = MapPainter.AreaOf(thing);
                                drawing.Button(x, y, w, h, thing.Name.Length > 0 ? thing.Name : "Something", () => onPress(thing));
                            }
                        }
                    });
                }

                /// <summary>
                /// Shows where a place is as a trail from the world down, such as Emberfall › Ashvale › Town square, so the
                /// player always knows which zone they're in.
                /// </summary>
                public static void Location(this Page page, WorldMap world, MapPlace place)
                {
                    ArgumentNullException.ThrowIfNull(page);
                    ArgumentNullException.ThrowIfNull(world);
                    page.Breadcrumbs(world.PathTo(place).Select(step => step.Name).Prepend(world.Name));
                }

                /// <summary>Lets the map painter draw on a Sharpen UI drawing.</summary>
                private sealed class DrawingCanvas : IMapCanvas
                {
                    private readonly Drawing _drawing;

                    public DrawingCanvas(Drawing drawing)
                    {
                        _drawing = drawing;
                    }

                    public void Shade(double x, double y, double width, double height, ConsoleColor color) => _drawing.Shade(x, y, width, height, color);

                    public void Line(double fromX, double fromY, double toX, double toY, ConsoleColor color) => _drawing.Line(fromX, fromY, toX, toY, color);

                    public void Rectangle(double x, double y, double width, double height, ConsoleColor color, bool filled) =>
                        _drawing.Rectangle(x, y, width, height, color, filled);

                    public void Circle(double x, double y, double radius, ConsoleColor color, bool filled) => _drawing.Circle(x, y, radius, color, filled);

                    public void Text(double x, double y, string text, ConsoleColor color, double size) => _drawing.Text(x, y, text, color, size);
                }
            }
        }
        """;

    private static string ReadModel()
    {
        using var stream = typeof(MapsSource).Assembly.GetManifestResourceStream(ModelResource)
            ?? throw new InvalidOperationException($"{ModelResource} is missing from Sharpen's build.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
