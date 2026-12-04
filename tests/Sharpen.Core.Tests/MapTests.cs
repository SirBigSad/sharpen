using Sharpen.Core.Execution;
using Sharpen.Core.Maps;
using Sharpen.Core.Projects;
using Sharpen.Maps;

namespace Sharpen.Core.Tests;

/// <summary>Maps from the map maker: places inside places, painted floors, walls, exits and what games read.</summary>
public class MapTests
{
    [Fact]
    public void Walls_follow_the_painted_floor_with_gaps_for_exits()
    {
        // ##..
        // ##..
        // ####
        var room = new MapPlace("l", "L-shaped room", 4, 3);
        room.Floor.Fill(0, 0, 2, 3);
        room.Floor.Fill(2, 2, 2, 1);

        Assert.Equal(
            new[] { new MapLine(0, 0, 2, 0), new MapLine(2, 2, 4, 2), new MapLine(0, 3, 4, 3), new MapLine(0, 0, 0, 3), new MapLine(2, 0, 2, 2), new MapLine(4, 2, 4, 3) },
            room.Walls());

        var door = new MapExit { Name = "south", X = 1, Y = 3, Length = 2 };
        room.Exits.Add(door);

        Assert.Equal(
            new[] { new MapLine(0, 0, 2, 0), new MapLine(2, 2, 4, 2), new MapLine(0, 3, 1, 3), new MapLine(3, 3, 4, 3), new MapLine(0, 0, 0, 3), new MapLine(2, 0, 2, 2), new MapLine(4, 2, 4, 3) },
            room.Walls());
        Assert.True(room.IsOnWall(door));
        Assert.Equal((0, 1), room.Outward(door));
        Assert.Equal(new MapPoint(2, 2.5), room.InsideOf(door));
        Assert.False(room.IsOnWall(new MapExit { X = 1, Y = 1, Length = 1 }));
    }

    [Fact]
    public void A_map_saves_as_readable_json_and_reads_back_the_same()
    {
        var world = Town();

        var json = world.ToJson();
        var again = WorldMap.Parse(json);

        Assert.Equal(json, again.ToJson());
        Assert.Contains("\"format\": \"sharpen-map\"", json, StringComparison.Ordinal);
        Assert.Contains("\"..........\",\n", json.ReplaceLineEndings("\n"), StringComparison.Ordinal);
        Assert.Contains("\".########.\"", json, StringComparison.Ordinal);
        Assert.Contains("There's a fountain.", json, StringComparison.Ordinal);
        var inn = again.Place("inn");
        Assert.Equal(("The Sleeping Fox", "Room", 6, 5), (inn.Name, inn.Kind, inn.Width, inn.Height));
        Assert.Equal("inn", again.Place("square").Buildings[0].Enter);
        Assert.Equal(MarkerKind.Quest, again.Place("square").Markers[0].Kind);
        Assert.Equal(("gate", "south"), (again.Place("square").Exits[0].To, again.Place("square").Exits[0].Arrive));
    }

    [Fact]
    public void Files_that_are_not_maps_say_what_is_wrong()
    {
        Assert.StartsWith("This isn't a Sharpen map.", Assert.Throws<FormatException>(() => WorldMap.Parse("[1, 2]")).Message, StringComparison.Ordinal);
        Assert.StartsWith("The map isn't valid JSON", Assert.Throws<FormatException>(() => WorldMap.Parse("{ nope")).Message, StringComparison.Ordinal);
        Assert.StartsWith("A place on the map has no id.", Assert.Throws<FormatException>(() => WorldMap.Parse("""{ "format": "sharpen-map", "places": [{ "name": "Lost" }] }""")).Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Every_place_knows_where_it_is_in_the_world()
    {
        var world = Town();
        var inn = world.Place("inn");

        Assert.Equal(new[] { "Ashvale", "Town square", "The Sleeping Fox" }, world.PathTo(inn).Select(place => place.Name));
        Assert.Equal("Ashvale", world.ZoneOf(inn).Name);
        Assert.Equal("Town square", world.ParentOf(inn)?.Name);
        Assert.Null(world.ParentOf(world.Place("ashvale")));
        Assert.Null(world.FindPlace("castle"));
        Assert.Throws<KeyNotFoundException>(() => world.Place("castle"));
        Assert.Equal(new[] { "ashvale", "square", "inn", "gate" }, world.AllPlaces().Select(place => place.Id));
    }

    [Fact]
    public void Players_arrive_at_the_way_back_or_the_door_or_the_middle()
    {
        var world = Town();
        var square = world.Place("square");
        var gate = world.Place("gate");

        Assert.Equal(gate.InsideOf(gate.Exits[0]), gate.ArrivalFrom(square));
        Assert.Equal(new MapPoint(5, 1.5), square.ArrivalFrom(gate, "north"));
        Assert.Equal(new MapPoint(3, 4.75), square.ArrivalFrom(world.Place("inn")));
        Assert.Equal(new MapPoint(4.5, 4.5), square.ArrivalFrom(world.Place("ashvale")));
    }

    [Fact]
    public void A_new_map_has_a_zone_with_an_area_in_it()
    {
        var world = MapMaker.NewWorld();

        var zone = Assert.Single(world.Places);
        Assert.Equal(("first-zone", "Zone", false), (zone.Id, zone.Kind, zone.HasMap));
        var area = Assert.Single(zone.Places);
        Assert.Equal(("first-area", "Area", 400), (area.Id, area.Kind, area.Floor.Count));
        Assert.Equal(world.ToJson(), MapMaker.Open(string.Empty, out _)!.ToJson());
        Assert.Null(MapMaker.Open("[]", out var whyNot));
        Assert.StartsWith("This isn't a Sharpen map.", whyNot, StringComparison.Ordinal);
    }

    [Fact]
    public void New_places_get_their_own_ids_and_sit_beside_the_others()
    {
        var world = MapMaker.NewWorld();
        var zone = world.Places[0];

        var first = MapMaker.AddPlace(world, zone, "Town Square!");
        var second = MapMaker.AddPlace(world, zone, "Town square");
        var room = MapMaker.AddPlace(world, first, "Cellar");

        Assert.Equal(("town-square", "town-square-2"), (first.Id, second.Id));
        Assert.Equal((26, 52), (first.X, second.X));
        Assert.Equal("Room", room.Kind);

        MapMaker.ChangeId(world, first, "The Square");
        Assert.Equal("the-square", first.Id);
    }

    [Fact]
    public void Exits_go_on_the_nearest_wall_and_are_named_for_the_way_they_face()
    {
        var area = MapMaker.NewWorld().Places[0].Places[0];

        var north = MapMaker.AddExit(area, 12.3, 2.1);
        var beside = MapMaker.AddExit(area, 12.3, 2.1);

        Assert.Equal(("north", 12, 2, 2, false), (north!.Name, north.X, north.Y, north.Length, north.Vertical));
        Assert.Equal(("north 2", 10, 2, 2), (beside!.Name, beside.X, beside.Y, beside.Length));
        Assert.Equal("west", MapMaker.AddExit(area, 1.8, 6.4)!.Name);
        Assert.Null(MapMaker.AddExit(area, 12, 12));

        Assert.False(MapMaker.MoveExit(area, north, 12, 5, 2, vertical: false));
        Assert.False(MapMaker.MoveExit(area, north, 11, 2, 2, vertical: false));
        Assert.True(MapMaker.MoveExit(area, north, 15, 2, 4, vertical: false));
        Assert.Equal((15, 2, 4), (north.X, north.Y, north.Length));
    }

    [Fact]
    public void Linking_an_exit_both_ways_makes_the_way_back_too()
    {
        var world = Town();
        var square = world.Place("square");
        var gate = world.Place("gate");
        var north = square.Exits[0];
        var south = gate.Exits[0];
        (south.To, south.Arrive) = (null, null);

        MapMaker.Link(square, north, gate, south, bothWays: true);

        Assert.Equal(("gate", "south"), (north.To, north.Arrive));
        Assert.Equal(("square", "north"), (south.To, south.Arrive));
        Assert.Equal(new[] { "square" }, MapMaker.ExitsInto(world, gate).Select(found => found.From.Id));

        MapMaker.RemovePlace(world, gate);

        Assert.Null(world.FindPlace("gate"));
        Assert.Null(north.To);
        Assert.Null(north.Arrive);
    }

    [Fact]
    public void Buildings_and_markers_snap_to_half_squares_and_stay_on_the_map()
    {
        var area = MapMaker.NewWorld().Places[0].Places[0];
        var building = MapMaker.AddBuilding(area, 1, 1);
        var marker = MapMaker.AddMarker(area, MarkerKind.Person, 30, 7.3);

        Assert.Equal(("Building", 0d, 0d, 4d, 3d), (building.Name, building.X, building.Y, building.Width, building.Height));
        Assert.Equal(("Person", 23.5, 7.5, ConsoleColor.Cyan), (marker.Name, marker.X, marker.Y, marker.Color));
        Assert.Equal("Building 2", MapMaker.AddBuilding(area, 10, 10).Name);

        MapMaker.ResizeBuilding(area, building, -3.2, 5.26, 0.2, 100);

        Assert.Equal((0d, 0d, 1d, 24d), (building.X, building.Y, building.Width, building.Height));
    }

    [Fact]
    public void Shrinking_a_map_keeps_what_fits_and_drops_exits_that_do_not()
    {
        var area = MapMaker.NewWorld().Places[0].Places[0];
        MapMaker.AddExit(area, 12.3, 2.1);
        MapMaker.AddExit(area, 12.3, 21.9);
        var building = MapMaker.AddBuilding(area, 18, 18);

        MapMaker.ResizeMap(area, 16, 16);

        Assert.Equal(("north", 16, 16), (Assert.Single(area.Exits).Name, area.Width, area.Height));
        Assert.Equal((12d, 13d), (building.X, building.Y));
        Assert.Equal(14 * 14, area.Floor.Count);
    }

    [Fact]
    public void The_map_maker_draws_a_place_as_games_do()
    {
        var hall = new MapPlace("hall", "Hall", 2, 1);
        hall.Floor.Fill(0, 0, 2, 1);

        Assert.Equal(
            new UiShape[]
            {
                new UiShade(2, 2, 2, 1, ConsoleColor.Gray),
                new UiLine(2, 2, 4, 2, ConsoleColor.Gray),
                new UiLine(2, 3, 4, 3, ConsoleColor.Gray),
                new UiLine(2, 2, 2, 3, ConsoleColor.Gray),
                new UiLine(4, 2, 4, 3, ConsoleColor.Gray),
            },
            MapSketch.Of(hall));
    }

    [Fact]
    public async Task Games_read_maps_and_show_them_with_where_the_player_is()
    {
        var session = new ProgramRunner().Start(
            TestSupport.CompileOrFail("""
                using Sharpen.Maps;
                using Sharpen.UI;

                var world = WorldMap.Load("Data/world.map.json");
                var square = world.Place("square");
                var app = new App("Emberfall");
                app.AddPage("game", page =>
                {
                    page.Location(world, square);
                    page.Map(square, square.Middle(), onExit: exit => Console.WriteLine($"Going {exit.Name} to {exit.To}."), onPress: thing => Console.WriteLine(thing.Description));
                });
                app.Open("game");
                Console.WriteLine(app.Render());
                app.Press("Go north");
                app.Press("Inn");
                app.Press("Old Tam");
                """),
            new RunOptions { Files = new Dictionary<string, string> { ["Data/world.map.json"] = Town().ToJson() }, Interactive = false });

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.Equal(
            """
            Emberfall > Ashvale > Town square
            [ Map of Town square ]
              [1] Go north  [2] Inn  [3] Old Tam
            Going north to gate.
            Warm light spills out.
            He has a job for you.

            """,
            session.StandardOutput.ReplaceLineEndings("\n"));
    }

    [Fact]
    public void The_game_screen_map_is_saved_as_the_map_maker_saves_maps_and_every_way_leads_somewhere()
    {
        var text = ProjectTemplates.Create(ProjectTemplates.GameScreen, "Emberfall").FindFile("Data/world.map.json")!.Text;
        var world = WorldMap.Parse(text);

        Assert.Equal(text, world.ToJson());
        foreach (var place in world.AllPlaces())
        {
            Assert.All(place.Exits, exit => Assert.True(place.IsOnWall(exit), $"{place.Name}'s {exit.Name} exit isn't on a wall."));
            Assert.All(place.Exits, exit => Assert.NotNull(world.FindPlace(exit.To!)));
            Assert.All(place.Buildings.Where(b => b.Enter is not null), b => Assert.NotNull(world.FindPlace(b.Enter!)));
        }
    }

    /// <summary>Ashvale: a town square with an inn you can go into, and the north gate beyond it.</summary>
    private static WorldMap Town()
    {
        var world = new WorldMap { Name = "Emberfall" };
        var zone = new MapPlace("ashvale", "Ashvale", 1, 1) { Kind = "Zone" };
        var square = new MapPlace("square", "Town square", 10, 10) { Description = "There's a fountain." };
        square.Floor.Fill(1, 1, 8, 8);
        square.Buildings.Add(new MapBuilding { Name = "Inn", Description = "Warm light spills out.", Color = ConsoleColor.DarkBlue, X = 2, Y = 2, Width = 2, Height = 2, Enter = "inn" });
        square.Markers.Add(new MapMarker { Name = "Old Tam", Description = "He has a job for you.", Kind = MarkerKind.Quest, Color = ConsoleColor.Yellow, X = 7, Y = 7 });
        square.Exits.Add(new MapExit { Name = "north", X = 4, Y = 1, Length = 2, To = "gate", Arrive = "south" });
        var inn = new MapPlace("inn", "The Sleeping Fox", 6, 5) { Kind = "Room" };
        inn.Floor.Fill(0, 0, 6, 5);
        square.Places.Add(inn);
        var gate = new MapPlace("gate", "North gate", 10, 10) { X = 12 };
        gate.Floor.Fill(1, 1, 8, 8);
        gate.Exits.Add(new MapExit { Name = "south", X = 4, Y = 9, Length = 2, To = "square", Arrive = "north" });
        zone.Places.Add(square);
        zone.Places.Add(gate);
        world.Places.Add(zone);
        return world;
    }
}
