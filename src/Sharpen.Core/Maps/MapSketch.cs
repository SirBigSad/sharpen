using Sharpen.Core.Execution;
using Sharpen.Maps;

namespace Sharpen.Core.Maps;

/// <summary>
/// A place drawn as shapes by the same painter games use, so the map maker shows a map exactly as a game will. The
/// shapes are the ones Sharpen UI drawings are made of, in squares with the painter's margin round the map.
/// </summary>
public sealed class MapSketch : IMapCanvas
{
    private readonly List<UiShape> _shapes = new();

    private MapSketch()
    {
    }

    public static IReadOnlyList<UiShape> Of(MapPlace place)
    {
        var sketch = new MapSketch();
        MapPainter.Paint(sketch, place);
        return sketch._shapes;
    }

    public void Shade(double x, double y, double width, double height, ConsoleColor color) =>
        _shapes.Add(new UiShade(x, y, width, height, color));

    public void Line(double fromX, double fromY, double toX, double toY, ConsoleColor color) =>
        _shapes.Add(new UiLine(fromX, fromY, toX, toY, color));

    public void Rectangle(double x, double y, double width, double height, ConsoleColor color, bool filled) =>
        _shapes.Add(new UiRectangle(x, y, width, height, color, filled));

    public void Circle(double x, double y, double radius, ConsoleColor color, bool filled) =>
        _shapes.Add(new UiCircle(x, y, radius, color, filled));

    public void Text(double x, double y, string text, ConsoleColor color, double size) =>
        _shapes.Add(new UiLabel(x, y, text, size, color));
}
