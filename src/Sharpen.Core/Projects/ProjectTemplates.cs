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
        new(GameScreen, "Game screen", "Your game's screen as real controls: where you are, a minimap from the map maker, tabs and a console.",
        [
            new CodeFile
            {
                Name = "Program.cs",
                Text = """
                    using Rpg;
                    using Sharpen.Maps;
                    using Sharpen.UI;

                    // A game screen: where you are along the top, the minimap and tabs on the left, the console on the right.
                    // The world is Data/world.map.json. Open it to change the world in the map maker.
                    // Type commands such as look, north, go east, enter inn, out or help, or press exits, doors and people on the map.
                    // On a phone, turn it sideways to see the map and the console side by side.
                    var game = new Game(WorldMap.Load("Data/world.map.json"), startAt: "town-square");
                    var app = new App("Emberfall");
                    app.Header(top => top.Location(game.World, game.Location));
                    app.AddPage("game", page => GameScreen.Build(page, app, game));
                    app.Run("game");

                    """,
            },
            new CodeFile
            {
                Name = "GameScreen.cs",
                Text = """
                    using Sharpen.Maps;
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
                                    side.Map(game.Location, game.Position, onExit: game.Go, onPress: game.Press);
                                    side.SideTabs(tabs =>
                                    {
                                        tabs.Add("Inventory", tab => ShowInventory(tab, game.Hero));
                                        tabs.Add("Character", tab => ShowCharacter(tab, game.Hero));
                                        tabs.Add("Stats", tab => ShowStats(tab, game.Hero));
                                        tabs.Add("Settings", tab => tab.Button("Clear the console", game.ClearLog));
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
                        private static readonly Dictionary<string, string> ShortWays = new()
                        {
                            ["n"] = "north",
                            ["e"] = "east",
                            ["s"] = "south",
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
                            var verb = ShortWays.GetValueOrDefault(words[0], words[0]);
                            var rest = string.Join(' ', words.Skip(1));
                            if (game.Location.FindExit(verb) is not null)
                            {
                                game.Go(verb);
                                return;
                            }

                            switch (verb)
                            {
                                case "go" or "walk" when rest.Length > 0:
                                    game.Go(ShortWays.GetValueOrDefault(rest, rest));
                                    break;
                                case "go" or "walk":
                                    game.Say("Go where?");
                                    break;
                                case "enter":
                                    game.Enter(rest);
                                    break;
                                case "look" or "l":
                                    game.Look();
                                    break;
                                case "where":
                                    game.Say($"You're in {game.Location.Name}, in {game.World.ZoneOf(game.Location).Name}.");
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
                                    game.Say("Try: look, north (or n), go east, enter inn, out, where, inventory (or i), character, stats. Or press the map.");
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
                    using Sharpen.Maps;

                    namespace Rpg;

                    /// <summary>The state of play: the world, where the hero is in it, and everything the console has said.</summary>
                    public sealed class Game
                    {
                        private readonly List<string> _log = new();

                        public Game(WorldMap world, string startAt)
                        {
                            World = world;
                            Location = world.Place(startAt);
                            Position = Location.Middle();
                            Say($"You arrive in {Location.Name}, in {World.ZoneOf(Location).Name}.");
                            Look();
                        }

                        public WorldMap World { get; }

                        public Hero Hero { get; } = new();

                        /// <summary>The place the hero is in: an area, or a room inside one.</summary>
                        public MapPlace Location { get; private set; }

                        /// <summary>Where the hero stands on the map, in squares.</summary>
                        public MapPoint Position { get; private set; }

                        public IReadOnlyList<string> Log => _log;

                        public void Say(string line) => _log.Add(line);

                        public void ClearLog() => _log.Clear();

                        public void Look()
                        {
                            Say(Location.Description);
                            Say(DescribeExits());
                        }

                        /// <summary>Goes out through the exit with this name, such as north.</summary>
                        public void Go(string way)
                        {
                            if (Location.FindExit(way) is { } exit)
                            {
                                Go(exit);
                            }
                            else
                            {
                                Say("You can't go that way.");
                            }
                        }

                        public void Go(MapExit exit)
                        {
                            if (exit.To is null || World.FindPlace(exit.To) is not { } next)
                            {
                                Say("That way doesn't lead anywhere yet.");
                                return;
                            }

                            MoveTo(next, next.ArrivalFrom(Location, exit.Arrive), $"You go {exit.Name} to {next.Name}.");
                        }

                        /// <summary>Goes into the building with this name, such as inn.</summary>
                        public void Enter(string name)
                        {
                            if (Location.Buildings.FirstOrDefault(b => string.Equals(b.Name, name, StringComparison.OrdinalIgnoreCase)) is { } building)
                            {
                                Enter(building);
                            }
                            else
                            {
                                Say(name.Length == 0 ? "Enter what?" : $"There's no {name} here.");
                            }
                        }

                        /// <summary>What pressing something on the map does: buildings you can enter are entered, and the rest speak.</summary>
                        public void Press(MapThing thing)
                        {
                            if (thing is MapBuilding building)
                            {
                                Enter(building);
                            }
                            else
                            {
                                Say($"{thing.Name}: {thing.Description}");
                            }
                        }

                        private void Enter(MapBuilding building)
                        {
                            if (building.Enter is null || World.FindPlace(building.Enter) is not { } inside)
                            {
                                Say(building.Description);
                                return;
                            }

                            MoveTo(inside, inside.ArrivalFrom(Location), $"You go into {inside.Name}.");
                        }

                        /// <summary>Moves the hero, and says so when they cross into another zone.</summary>
                        private void MoveTo(MapPlace next, MapPoint arrival, string story)
                        {
                            var zone = World.ZoneOf(Location);
                            Location = next;
                            Position = arrival;
                            Say(story);
                            if (World.ZoneOf(next) != zone)
                            {
                                Say($"You enter {World.ZoneOf(next).Name}.");
                            }

                            Look();
                        }

                        private string DescribeExits()
                        {
                            var ways = Location.Exits.Where(exit => exit.To is not null).Select(exit => exit.Name).ToList();
                            return ways.Count switch
                            {
                                0 => "There's no way out.",
                                1 => $"The only way out is {ways[0]}.",
                                _ => $"Exits: {string.Join(", ", ways.Take(ways.Count - 1))} and {ways[^1]}.",
                            };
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
                Name = "Data/world.map.json",
                Text = """
                    {
                      "format": "sharpen-map",
                      "version": 1,
                      "name": "Emberfall",
                      "places": [
                        {
                          "id": "ashvale",
                          "name": "Ashvale",
                          "kind": "Zone",
                          "description": "Farmland and a market town, quiet until the wolves came south.",
                          "x": 0,
                          "y": 0,
                          "width": 24,
                          "height": 24,
                          "floor": [],
                          "buildings": [],
                          "markers": [],
                          "exits": [],
                          "places": [
                            {
                              "id": "town-square",
                              "name": "Town square",
                              "kind": "Area",
                              "description": "Lanterns sway over the square. A fountain hums in the middle, and the inn's windows glow.",
                              "x": 0,
                              "y": 0,
                              "width": 24,
                              "height": 24,
                              "floor": [
                                "........................",
                                "........................",
                                ".....##############.....",
                                ".....##############.....",
                                ".....##############.....",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                ".....##############.....",
                                ".....##############.....",
                                ".....##############.....",
                                "........................",
                                "........................"
                              ],
                              "buildings": [
                                {
                                  "name": "Inn",
                                  "description": "The Sleeping Fox. Warm light and laughter spill out.",
                                  "color": "DarkBlue",
                                  "x": 5,
                                  "y": 5,
                                  "width": 5,
                                  "height": 5,
                                  "enter": "sleeping-fox"
                                },
                                {
                                  "name": "Smithy",
                                  "description": "The forge still glows. Hammers hang in neat rows.",
                                  "color": "DarkYellow",
                                  "x": 14,
                                  "y": 5,
                                  "width": 5,
                                  "height": 5
                                },
                                {
                                  "name": "Temple",
                                  "description": "Candles burn behind tall, narrow windows.",
                                  "color": "DarkMagenta",
                                  "x": 5,
                                  "y": 14,
                                  "width": 5,
                                  "height": 5
                                },
                                {
                                  "name": "Market",
                                  "description": "The market hall is locked until dawn.",
                                  "color": "DarkGreen",
                                  "x": 14,
                                  "y": 14,
                                  "width": 5,
                                  "height": 5
                                }
                              ],
                              "markers": [
                                {
                                  "name": "Captain Hale",
                                  "description": "\"Wolves on the west road again. Thin them out and the town will pay.\"",
                                  "color": "Yellow",
                                  "kind": "Quest",
                                  "x": 7.5,
                                  "y": 12,
                                  "size": 1
                                },
                                {
                                  "name": "Mara",
                                  "description": "\"Fine cloth, finer gossip. Buy one, get the other.\"",
                                  "color": "Cyan",
                                  "kind": "Person",
                                  "x": 16.5,
                                  "y": 12,
                                  "size": 1
                                },
                                {
                                  "name": "Fountain",
                                  "description": "Coins glint at the bottom. Most of them are buttons.",
                                  "color": "Magenta",
                                  "kind": "Landmark",
                                  "x": 12,
                                  "y": 9,
                                  "size": 1
                                }
                              ],
                              "exits": [
                                {
                                  "name": "north",
                                  "x": 11,
                                  "y": 2,
                                  "length": 2,
                                  "vertical": false,
                                  "to": "north-gate",
                                  "arrive": "south"
                                },
                                {
                                  "name": "east",
                                  "x": 22,
                                  "y": 11,
                                  "length": 2,
                                  "vertical": true,
                                  "to": "market-street",
                                  "arrive": "west"
                                },
                                {
                                  "name": "south",
                                  "x": 11,
                                  "y": 22,
                                  "length": 2,
                                  "vertical": false,
                                  "to": "old-well",
                                  "arrive": "north"
                                },
                                {
                                  "name": "west",
                                  "x": 2,
                                  "y": 11,
                                  "length": 2,
                                  "vertical": true,
                                  "to": "forest-edge",
                                  "arrive": "east"
                                }
                              ],
                              "places": [
                                {
                                  "id": "sleeping-fox",
                                  "name": "The Sleeping Fox",
                                  "kind": "Room",
                                  "description": "Low beams, a crackling hearth and the smell of stew. Travellers talk quietly in the corners.",
                                  "x": 0,
                                  "y": 0,
                                  "width": 14,
                                  "height": 10,
                                  "floor": [
                                    "..............",
                                    ".############.",
                                    ".############.",
                                    ".############.",
                                    ".############.",
                                    ".############.",
                                    ".############.",
                                    ".############.",
                                    ".############.",
                                    ".............."
                                  ],
                                  "buildings": [
                                    {
                                      "name": "Bar",
                                      "description": "Bram keeps the good cider under the counter.",
                                      "color": "DarkRed",
                                      "x": 2,
                                      "y": 5,
                                      "width": 5,
                                      "height": 2
                                    }
                                  ],
                                  "markers": [
                                    {
                                      "name": "Bram",
                                      "description": "\"Room's two silver a night. Stew's free if you've news from the road.\"",
                                      "color": "Cyan",
                                      "kind": "Person",
                                      "x": 9.5,
                                      "y": 6.5,
                                      "size": 1
                                    },
                                    {
                                      "name": "Hearth",
                                      "description": "The fire's warm. Someone has carved a wolf into the mantel.",
                                      "color": "Magenta",
                                      "kind": "Landmark",
                                      "x": 10,
                                      "y": 2.5,
                                      "size": 1
                                    }
                                  ],
                                  "exits": [
                                    {
                                      "name": "out",
                                      "x": 6,
                                      "y": 9,
                                      "length": 2,
                                      "vertical": false,
                                      "to": "town-square"
                                    }
                                  ],
                                  "places": []
                                }
                              ]
                            },
                            {
                              "id": "north-gate",
                              "name": "North gate",
                              "kind": "Area",
                              "description": "The gate is barred for the night. A guard dozes by a brazier.",
                              "x": 0,
                              "y": -30,
                              "width": 24,
                              "height": 24,
                              "floor": [
                                "........................",
                                "........................",
                                "........................",
                                "........................",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "....################....",
                                "........................",
                                "........................"
                              ],
                              "buildings": [
                                {
                                  "name": "Guardhouse",
                                  "description": "A map of the north is pinned to the wall inside.",
                                  "color": "DarkRed",
                                  "x": 6,
                                  "y": 6,
                                  "width": 12,
                                  "height": 5
                                }
                              ],
                              "markers": [
                                {
                                  "name": "Guard",
                                  "description": "\"Gate opens at dawn. Not a minute before.\"",
                                  "color": "Cyan",
                                  "kind": "Person",
                                  "x": 12,
                                  "y": 15,
                                  "size": 1
                                }
                              ],
                              "exits": [
                                {
                                  "name": "south",
                                  "x": 11,
                                  "y": 22,
                                  "length": 2,
                                  "vertical": false,
                                  "to": "town-square",
                                  "arrive": "north"
                                }
                              ],
                              "places": []
                            },
                            {
                              "id": "market-street",
                              "name": "Market Street",
                              "kind": "Area",
                              "description": "Empty stalls line the street. Someone has forgotten a basket of apples.",
                              "x": 30,
                              "y": 0,
                              "width": 24,
                              "height": 24,
                              "floor": [
                                "........................",
                                "........................",
                                "........................",
                                "........................",
                                "........................",
                                "........................",
                                "........................",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "........................",
                                "........................",
                                "........................",
                                "........................",
                                "........................",
                                "........................",
                                "........................"
                              ],
                              "buildings": [
                                {
                                  "name": "Fruit",
                                  "description": "A few bruised apples are all that's left.",
                                  "color": "DarkGreen",
                                  "x": 4,
                                  "y": 8,
                                  "width": 4,
                                  "height": 3
                                },
                                {
                                  "name": "Cloth",
                                  "description": "Bolts of blue cloth, tied down against the wind.",
                                  "color": "DarkCyan",
                                  "x": 10,
                                  "y": 8,
                                  "width": 4,
                                  "height": 3
                                },
                                {
                                  "name": "Bakery",
                                  "description": "It smells of tomorrow's bread.",
                                  "color": "DarkYellow",
                                  "x": 16,
                                  "y": 8,
                                  "width": 4,
                                  "height": 3
                                }
                              ],
                              "markers": [],
                              "exits": [
                                {
                                  "name": "west",
                                  "x": 2,
                                  "y": 11,
                                  "length": 2,
                                  "vertical": true,
                                  "to": "town-square",
                                  "arrive": "east"
                                }
                              ],
                              "places": []
                            },
                            {
                              "id": "old-well",
                              "name": "Old well",
                              "kind": "Area",
                              "description": "Moss covers the stones of an old well. Its rope is long gone.",
                              "x": 0,
                              "y": 30,
                              "width": 24,
                              "height": 24,
                              "floor": [
                                "........................",
                                "........................",
                                ".........######.........",
                                ".........######.........",
                                ".........######.........",
                                ".........######.........",
                                ".........######.........",
                                ".........######.........",
                                ".........######.........",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                ".........######.........",
                                ".........######.........",
                                ".........######.........",
                                ".........######.........",
                                ".........######.........",
                                ".........######.........",
                                ".........######.........",
                                "........................",
                                "........................"
                              ],
                              "buildings": [],
                              "markers": [
                                {
                                  "name": "Old well",
                                  "description": "You drop a pebble. It's a long time before the splash.",
                                  "color": "DarkCyan",
                                  "kind": "Landmark",
                                  "x": 12,
                                  "y": 12,
                                  "size": 2
                                }
                              ],
                              "exits": [
                                {
                                  "name": "north",
                                  "x": 11,
                                  "y": 2,
                                  "length": 2,
                                  "vertical": false,
                                  "to": "town-square",
                                  "arrive": "south"
                                }
                              ],
                              "places": []
                            }
                          ]
                        },
                        {
                          "id": "wolfwood",
                          "name": "Wolfwood",
                          "kind": "Zone",
                          "description": "Old pine forest west of Ashvale. Nobody goes in after dark.",
                          "x": 18,
                          "y": 0,
                          "width": 24,
                          "height": 24,
                          "floor": [],
                          "buildings": [],
                          "markers": [],
                          "exits": [],
                          "places": [
                            {
                              "id": "forest-edge",
                              "name": "Forest edge",
                              "kind": "Area",
                              "description": "Pines crowd the road. Wolves call somewhere in the dark.",
                              "x": 0,
                              "y": 0,
                              "width": 24,
                              "height": 24,
                              "floor": [
                                "........................",
                                "........................",
                                "........................",
                                "......########..........",
                                "......########..........",
                                "......########..........",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "..####################..",
                                "........................",
                                "........................",
                                "........................",
                                "........................",
                                "........................",
                                "........................"
                              ],
                              "buildings": [],
                              "markers": [
                                {
                                  "name": "Wren",
                                  "description": "\"Tracks lead north. Three wolves, maybe four. Watch the big one.\"",
                                  "color": "Yellow",
                                  "kind": "Quest",
                                  "x": 8,
                                  "y": 10,
                                  "size": 1
                                },
                                {
                                  "name": "Wolf tracks",
                                  "description": "Fresh tracks in the mud, heading deeper in.",
                                  "color": "Magenta",
                                  "kind": "Landmark",
                                  "x": 6,
                                  "y": 15,
                                  "size": 1
                                }
                              ],
                              "exits": [
                                {
                                  "name": "east",
                                  "x": 22,
                                  "y": 11,
                                  "length": 2,
                                  "vertical": true,
                                  "to": "town-square",
                                  "arrive": "west"
                                }
                              ],
                              "places": []
                            }
                          ]
                        }
                      ]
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
