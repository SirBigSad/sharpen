namespace Sharpen.Core.Projects;

/// <summary>A starting point for a new project.</summary>
public sealed record ProjectTemplate(string Key, string Title, string Description, IReadOnlyList<CodeFile> Files);

/// <summary>The templates offered when creating a project.</summary>
public static class ProjectTemplates
{
    public const string ConsoleApp = "console";
    public const string ClassLibrary = "library";
    public const string TextAdventure = "adventure";
    public const string GameScreen = "screen";
    public const string Scratchpad = "scratchpad";

    public static IReadOnlyList<ProjectTemplate> All { get; } =
    [
        new(ConsoleApp, "Console app", "A program that talks to you through text.",
        [
            new CodeFile
            {
                Name = "Program.cs",
                Text = """
                    // Your program starts here.
                    Console.WriteLine("What's your name?");
                    var name = Console.ReadLine();
                    Console.WriteLine($"Hello, {name}!");

                    """,
            },
        ]),
        new(ClassLibrary, "Class library", "Reusable classes, with a Program.cs to try them out.",
        [
            new CodeFile
            {
                Name = "Program.cs",
                Text = """
                    using Library;

                    var calculator = new Calculator();
                    Console.WriteLine(calculator.Add(2, 3));

                    """,
            },
            new CodeFile
            {
                Name = "Calculator.cs",
                Text = """
                    namespace Library;

                    public class Calculator
                    {
                        public int Add(int a, int b) => a + b;
                    }

                    """,
            },
        ]),
        new(TextAdventure, "Text adventure", "A small world to explore: rooms, items and a command loop to grow into an RPG.",
        [
            new CodeFile
            {
                Name = "Program.cs",
                Text = """
                    using Adventure;

                    // Type commands like: look, go north, take torch, inventory, quit.
                    var player = new Player(World.Create());

                    Console.WriteLine("You wake on the cold floor of a cave.");
                    Console.WriteLine(player.Location.Describe());

                    while (true)
                    {
                        Console.Write("> ");
                        var input = Console.ReadLine();
                        if (input is null || input.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase))
                        {
                            break;
                        }

                        Console.WriteLine(Commands.Run(player, input));
                    }

                    Console.WriteLine();
                    Console.WriteLine("Farewell, adventurer.");

                    """,
            },
            new CodeFile
            {
                Name = "Commands.cs",
                Text = """
                    namespace Adventure;

                    /// <summary>Turns what the player types into actions. Add a case to teach the game a new verb.</summary>
                    public static class Commands
                    {
                        public static string Run(Player player, string input)
                        {
                            var words = input.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            if (words.Length == 0)
                            {
                                return "Try: look, go north, take torch, inventory, help.";
                            }

                            var rest = string.Join(' ', words.Skip(1));
                            return words[0] switch
                            {
                                "look" or "l" => player.Location.Describe(),
                                "go" or "walk" => player.Go(rest),
                                "north" or "south" or "east" or "west" or "n" or "s" or "e" or "w" => player.Go(words[0]),
                                "take" or "get" => player.Take(rest),
                                "inventory" or "i" => player.DescribeInventory(),
                                "help" => "Commands: look, go <direction>, take <item>, inventory, quit.",
                                _ => $"You don't know how to '{words[0]}'.",
                            };
                        }
                    }

                    """,
            },
            new CodeFile
            {
                Name = "Player.cs",
                Text = """
                    namespace Adventure;

                    public sealed class Player(Room start)
                    {
                        private static readonly Dictionary<string, string> ShortDirections = new()
                        {
                            ["n"] = "north",
                            ["s"] = "south",
                            ["e"] = "east",
                            ["w"] = "west",
                        };

                        public Room Location { get; private set; } = start;

                        public List<string> Inventory { get; } = new();

                        public string Go(string direction)
                        {
                            if (direction.Length == 0)
                            {
                                return "Go where?";
                            }

                            direction = ShortDirections.GetValueOrDefault(direction, direction);
                            if (!Location.Exits.TryGetValue(direction, out var next))
                            {
                                return "You can't go that way.";
                            }

                            Location = next;
                            return Location.Describe();
                        }

                        public string Take(string item)
                        {
                            if (item.Length == 0)
                            {
                                return "Take what?";
                            }

                            if (!Location.Items.Remove(item))
                            {
                                return $"There's no {item} here.";
                            }

                            Inventory.Add(item);
                            return $"You take the {item}.";
                        }

                        public string DescribeInventory() =>
                            Inventory.Count == 0 ? "You're carrying nothing." : $"You're carrying: {string.Join(", ", Inventory)}.";
                    }

                    """,
            },
            new CodeFile
            {
                Name = "Room.cs",
                Text = """
                    namespace Adventure;

                    public sealed class Room(string name, string description)
                    {
                        public string Name { get; } = name;

                        public string Description { get; } = description;

                        public Dictionary<string, Room> Exits { get; } = new();

                        public List<string> Items { get; } = new();

                        public string Describe()
                        {
                            var text = $"{Name}\n{Description}";
                            if (Items.Count > 0)
                            {
                                text += $"\nYou see: {string.Join(", ", Items)}.";
                            }

                            return text + $"\nExits: {string.Join(", ", Exits.Keys)}.";
                        }
                    }

                    """,
            },
            new CodeFile
            {
                Name = "World.cs",
                Text = """
                    namespace Adventure;

                    /// <summary>Builds the map. Add rooms here, link them with exits, and put items in them.</summary>
                    public static class World
                    {
                        public static Room Create()
                        {
                            var cave = new Room("Dark cave", "Water drips somewhere in the dark. A faint light glows to the north.");
                            var tunnel = new Room("Narrow tunnel", "Old claw marks scar the walls. The air smells of smoke.");
                            var camp = new Room("Abandoned camp", "A cold fire pit and a torn bedroll. Someone left in a hurry.");

                            cave.Exits["north"] = tunnel;
                            tunnel.Exits["south"] = cave;
                            tunnel.Exits["east"] = camp;
                            camp.Exits["west"] = tunnel;

                            cave.Items.Add("torch");
                            camp.Items.Add("rusty sword");

                            return cave;
                        }
                    }

                    """,
            },
        ]),
        new(GameScreen, "Game screen", "Your game's screen as real controls: a minimap, tabs and a console, ready to grow into an RPG.",
        [
            new CodeFile
            {
                Name = "Program.cs",
                Text = """
                    using Rpg;
                    using Sharpen.UI;

                    // A game screen: the minimap and tabs on the left, the console on the right.
                    // Type commands such as look, north, go east, inventory or help, or press an exit or a building on the map.
                    // On a phone, turn it sideways to see the map and the console side by side.
                    var game = new Game(World.Create());
                    var app = new App("Emberfall");
                    app.AddPage("game", page => GameScreen.Build(page, app, game));
                    app.Run("game");

                    """,
            },
            new CodeFile
            {
                Name = "GameScreen.cs",
                Text = """
                    using Sharpen.UI;

                    namespace Rpg;

                    /// <summary>Lays out the screen: the minimap and tabs share the narrow column, and the console gets the wide one.</summary>
                    public static class GameScreen
                    {
                        private const int ConsoleLines = 14;

                        public static void Build(Page page, App app, Game game)
                        {
                            page.Row(row =>
                            {
                                row.Column(1, side =>
                                {
                                    side.Drawing($"Map of {game.Location.Name}", MiniMap.Size, MiniMap.Size, map => MiniMap.Draw(map, game));
                                    side.SideTabs(tabs =>
                                    {
                                        tabs.Add("Inventory", tab => ShowInventory(tab, game.Hero));
                                        tabs.Add("Character", tab => ShowCharacter(tab, game.Hero));
                                        tabs.Add("Stats", tab => ShowStats(tab, game.Hero));
                                        tabs.Add("Settings", tab => ShowSettings(tab, game));
                                    });
                                });
                                row.Column(2, console =>
                                {
                                    console.Log(game.Log, ConsoleLines);
                                    console.TextBox("Command", string.Empty, input => Commands.Run(input, game, app));
                                });
                            });
                        }

                        private static void ShowInventory(Page tab, Hero hero)
                        {
                            if (hero.Inventory.Count == 0)
                            {
                                tab.Text("Your bag is empty.");
                                return;
                            }

                            tab.Table(["Item", "Qty"], hero.Inventory.Select(item => new[] { item.Key, item.Value.ToString() }));
                        }

                        private static void ShowCharacter(Page tab, Hero hero)
                        {
                            tab.Heading(hero.Name);
                            tab.Text($"Level {hero.Level} {hero.Class}", ConsoleColor.Yellow);
                            tab.Text(hero.Story);
                        }

                        private static void ShowStats(Page tab, Hero hero)
                        {
                            tab.Bar("Health", hero.Health, hero.MaxHealth, ConsoleColor.Red);
                            tab.Bar("Mana", hero.Mana, hero.MaxMana, ConsoleColor.Blue);
                            tab.Bar("Experience", hero.Experience, hero.NextLevel, ConsoleColor.Magenta);
                            tab.Table(["Attribute", "Value"], hero.Attributes.Select(attribute => new[] { attribute.Key, attribute.Value.ToString() }));
                        }

                        private static void ShowSettings(Page tab, Game game)
                        {
                            tab.Button(game.ShowsNames ? "Hide building names" : "Show building names", () => game.ShowsNames = !game.ShowsNames);
                            tab.Button("Clear the console", game.ClearLog);
                        }
                    }

                    """,
            },
            new CodeFile
            {
                Name = "MiniMap.cs",
                Text = """
                    using Sharpen.UI;

                    namespace Rpg;

                    /// <summary>
                    /// Draws the room the player is in on a 24 by 24 grid: walls two squares in from the edge, with a gap and a path for
                    /// each exit, then the buildings, then the player in the middle. Press an exit to walk through it, or a building to
                    /// look at it.
                    /// </summary>
                    public static class MiniMap
                    {
                        public const double Size = 24;

                        private const double Inset = 2;
                        private const double Centre = Size / 2;
                        private const double HalfGap = 2;
                        private const ConsoleColor WallColor = ConsoleColor.DarkGray;
                        private const ConsoleColor ExitColor = ConsoleColor.Green;

                        public static void Draw(Drawing map, Game game)
                        {
                            // Each wall turns "how far along the wall" and "how far out of the room" into a point on the map.
                            DrawWall(map, game, "north", "N", (along, outward) => (along, Inset - outward));
                            DrawWall(map, game, "south", "S", (along, outward) => (along, Size - Inset + outward));
                            DrawWall(map, game, "west", "W", (along, outward) => (Inset - outward, along));
                            DrawWall(map, game, "east", "E", (along, outward) => (Size - Inset + outward, along));

                            foreach (var building in game.Location.Buildings)
                            {
                                map.Rectangle(building.X, building.Y, building.Width, building.Height, building.Color);
                                if (game.ShowsNames)
                                {
                                    map.Text(building.X + building.Width / 2, building.Y + building.Height / 2, building.Name, size: 0.9);
                                }

                                map.Button(building.X, building.Y, building.Width, building.Height, $"Look at the {building.Name.ToLowerInvariant()}", () => game.Say(building.Description));
                            }

                            map.Circle(Centre, Centre, 0.9, ConsoleColor.Yellow);
                        }

                        private static void DrawWall(Drawing map, Game game, string direction, string letter, Func<double, double, (double X, double Y)> at)
                        {
                            var start = at(Inset, 0);
                            var end = at(Size - Inset, 0);
                            if (!game.Location.Exits.ContainsKey(direction))
                            {
                                map.Line(start.X, start.Y, end.X, end.Y, WallColor);
                                return;
                            }

                            // The wall stops either side of the gap, and two short lines lead out to the edge of the map.
                            var gapStart = at(Centre - HalfGap, 0);
                            var gapEnd = at(Centre + HalfGap, 0);
                            var pathStart = at(Centre - HalfGap, Inset);
                            var pathEnd = at(Centre + HalfGap, Inset);
                            map.Line(start.X, start.Y, gapStart.X, gapStart.Y, WallColor);
                            map.Line(gapEnd.X, gapEnd.Y, end.X, end.Y, WallColor);
                            map.Line(gapStart.X, gapStart.Y, pathStart.X, pathStart.Y, WallColor);
                            map.Line(gapEnd.X, gapEnd.Y, pathEnd.X, pathEnd.Y, WallColor);

                            var label = at(Centre, Inset / 2);
                            map.Text(label.X, label.Y, letter, ExitColor);

                            // The button reaches a square into the room too, so it's easy to press.
                            var inside = at(Centre - HalfGap, -1);
                            map.Button(
                                Math.Min(inside.X, pathEnd.X),
                                Math.Min(inside.Y, pathEnd.Y),
                                Math.Abs(pathEnd.X - inside.X),
                                Math.Abs(pathEnd.Y - inside.Y),
                                $"Go {direction}",
                                () => game.Go(direction));
                        }
                    }

                    """,
            },
            new CodeFile
            {
                Name = "Commands.cs",
                Text = """
                    using Sharpen.UI;

                    namespace Rpg;

                    /// <summary>Turns what the player types into actions. Add a case to teach the game a new word.</summary>
                    public static class Commands
                    {
                        private static readonly Dictionary<string, string> Directions = new()
                        {
                            ["north"] = "north",
                            ["n"] = "north",
                            ["east"] = "east",
                            ["e"] = "east",
                            ["south"] = "south",
                            ["s"] = "south",
                            ["west"] = "west",
                            ["w"] = "west",
                        };

                        public static void Run(string input, Game game, App app)
                        {
                            var words = input.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            if (words.Length == 0)
                            {
                                return;
                            }

                            game.Say($"> {string.Join(' ', words)}");
                            var verb = words[0] == "go" && words.Length > 1 ? words[1] : words[0];
                            if (Directions.TryGetValue(verb, out var direction))
                            {
                                game.Go(direction);
                                return;
                            }

                            switch (verb)
                            {
                                case "look" or "l":
                                    game.Look();
                                    break;
                                case "go":
                                    game.Say("Go where?");
                                    break;
                                case "inventory" or "i":
                                    app.OpenTab("Inventory");
                                    break;
                                case "character" or "c":
                                    app.OpenTab("Character");
                                    break;
                                case "stats":
                                    app.OpenTab("Stats");
                                    break;
                                case "help":
                                    game.Say("Try: look, north (or n), go east, inventory (or i), character, stats. Or press an exit or a building on the map.");
                                    break;
                                default:
                                    game.Say($"You don't know how to '{verb}'.");
                                    break;
                            }
                        }
                    }

                    """,
            },
            new CodeFile
            {
                Name = "Game.cs",
                Text = """
                    namespace Rpg;

                    /// <summary>The state of play: the hero, where they are, the map's settings and everything the console has said.</summary>
                    public sealed class Game
                    {
                        private readonly List<string> _log = new();

                        public Game(Room start)
                        {
                            Location = start;
                            Say($"You arrive in {start.Name}.");
                            Look();
                        }

                        public Hero Hero { get; } = new();

                        public Room Location { get; private set; }

                        /// <summary>Whether the minimap writes each building's name on it.</summary>
                        public bool ShowsNames { get; set; } = true;

                        public IReadOnlyList<string> Log => _log;

                        public void Say(string line) => _log.Add(line);

                        public void ClearLog() => _log.Clear();

                        public void Look()
                        {
                            Say(Location.Description);
                            Say(Location.DescribeExits());
                        }

                        public void Go(string direction)
                        {
                            if (!Location.Exits.TryGetValue(direction, out var next))
                            {
                                Say("You can't go that way.");
                                return;
                            }

                            Location = next;
                            Say($"You walk {direction} to {next.Name}.");
                            Look();
                        }
                    }

                    """,
            },
            new CodeFile
            {
                Name = "Hero.cs",
                Text = """
                    namespace Rpg;

                    /// <summary>The player's character: who they are, how they're doing and what they carry.</summary>
                    public sealed class Hero
                    {
                        public string Name { get; } = "Ayla";

                        public string Class { get; } = "Ranger";

                        public int Level { get; } = 3;

                        public string Story { get; } = "A ranger from the eastern woods, here to find out why the wolves came south.";

                        public int Health { get; set; } = 34;

                        public int MaxHealth { get; } = 40;

                        public int Mana { get; set; } = 12;

                        public int MaxMana { get; } = 20;

                        public int Experience { get; set; } = 220;

                        public int NextLevel { get; } = 400;

                        public Dictionary<string, int> Attributes { get; } = new()
                        {
                            ["Strength"] = 9,
                            ["Agility"] = 14,
                            ["Intellect"] = 10,
                            ["Stamina"] = 12,
                        };

                        /// <summary>What the hero carries, and how many of each.</summary>
                        public Dictionary<string, int> Inventory { get; } = new()
                        {
                            ["Healing potion"] = 3,
                            ["Rope"] = 1,
                            ["Iron dagger"] = 1,
                            ["Torch"] = 2,
                        };
                    }

                    """,
            },
            new CodeFile
            {
                Name = "Room.cs",
                Text = """
                    namespace Rpg;

                    /// <summary>A place on the map: what the player reads there, where they can go, and what stands there.</summary>
                    public sealed class Room(string name, string description)
                    {
                        public string Name { get; } = name;

                        public string Description { get; } = description;

                        /// <summary>The rooms each way out leads to, by direction: north, east, south or west.</summary>
                        public Dictionary<string, Room> Exits { get; } = new();

                        public List<Building> Buildings { get; } = new();

                        public string DescribeExits()
                        {
                            var ways = Exits.Keys.ToList();
                            return ways.Count switch
                            {
                                0 => "There's no way out.",
                                1 => $"The only way out is {ways[0]}.",
                                _ => $"Exits: {string.Join(", ", ways.Take(ways.Count - 1))} and {ways[^1]}.",
                            };
                        }
                    }

                    /// <summary>A building on a room's map, placed in squares from the map's top left, and what pressing it shows.</summary>
                    public sealed record Building(string Name, double X, double Y, double Width, double Height, ConsoleColor Color, string Description);

                    """,
            },
            new CodeFile
            {
                Name = "World.cs",
                Text = """
                    namespace Rpg;

                    /// <summary>Builds the town. Add rooms here, join them with exits, and place buildings on their maps.</summary>
                    public static class World
                    {
                        public static Room Create()
                        {
                            var square = new Room("the town square", "Lanterns sway over the square. A fountain hums in the middle.");
                            var gate = new Room("the north gate", "The gate is barred for the night. A guard dozes by a brazier.");
                            var market = new Room("Market Street", "Empty stalls line the street. Someone has forgotten a basket of apples.");
                            var well = new Room("the old well", "Moss covers the stones of an old well. Its rope is long gone.");
                            var road = new Room("the west road", "The road runs west into dark fields. Wolves call in the distance.");

                            Connect(square, "north", gate);
                            Connect(square, "east", market);
                            Connect(square, "south", well);
                            Connect(square, "west", road);

                            square.Buildings.Add(new Building("Inn", 4.5, 4.5, 6, 6, ConsoleColor.DarkBlue, "Warm light and laughter spill from the inn."));
                            square.Buildings.Add(new Building("Smithy", 13.5, 4.5, 6, 6, ConsoleColor.DarkYellow, "The forge still glows. Hammers hang in neat rows."));
                            square.Buildings.Add(new Building("Temple", 4.5, 13.5, 6, 6, ConsoleColor.DarkMagenta, "Candles burn behind tall, narrow windows."));
                            square.Buildings.Add(new Building("Market", 13.5, 13.5, 6, 6, ConsoleColor.DarkGreen, "The market hall is locked until dawn."));
                            gate.Buildings.Add(new Building("Guardhouse", 5, 4.5, 14, 5, ConsoleColor.DarkRed, "Through the window, a map of the north is pinned to the wall."));
                            market.Buildings.Add(new Building("Fruit", 4.5, 4.5, 6, 5, ConsoleColor.DarkGreen, "A few bruised apples are all that's left."));
                            market.Buildings.Add(new Building("Cloth", 13.5, 4.5, 6, 5, ConsoleColor.DarkCyan, "Bolts of blue cloth, tied down against the wind."));
                            market.Buildings.Add(new Building("Bakery", 4.5, 15, 15, 4.5, ConsoleColor.DarkYellow, "It smells of tomorrow's bread."));
                            well.Buildings.Add(new Building("Well", 9.5, 4, 5, 5, ConsoleColor.DarkCyan, "You drop a pebble. It's a long time before the splash."));
                            road.Buildings.Add(new Building("Barn", 13, 4.5, 7, 6, ConsoleColor.DarkRed, "The barn door creaks in the wind. Nobody's inside."));

                            return square;
                        }

                        /// <summary>Joins two rooms both ways, so walking north and then south brings you back.</summary>
                        private static void Connect(Room from, string direction, Room to)
                        {
                            from.Exits[direction] = to;
                            to.Exits[Opposite(direction)] = from;
                        }

                        private static string Opposite(string direction) => direction switch
                        {
                            "north" => "south",
                            "south" => "north",
                            "east" => "west",
                            _ => "east",
                        };
                    }

                    """,
            },
        ]),
        new(Scratchpad, "Scratchpad", "One file for quick experiments.",
        [
            new CodeFile
            {
                Name = "Program.cs",
                Text = """
                    // Try anything here. Tap Run to see what happens.
                    Console.WriteLine(2 + 2);

                    """,
            },
        ]),
    ];

    public static ProjectTemplate Get(string key) =>
        All.FirstOrDefault(t => t.Key == key)
        ?? throw new ArgumentException($"Unknown template '{key}'.", nameof(key));

    /// <summary>Creates a new project from a template, with fresh copies of its files.</summary>
    public static CodeProject Create(string templateKey, string name)
    {
        var template = Get(templateKey);
        return new CodeProject
        {
            Id = CodeProject.NewId(),
            Name = name,
            Template = template.Key,
            Files = template.Files.Select(f => new CodeFile { Name = f.Name, Text = f.Text }).ToList(),
        };
    }
}
