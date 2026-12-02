namespace Sharpen.Core.Projects;

/// <summary>A starting point for a new project.</summary>
public sealed record ProjectTemplate(string Key, string Title, string Description, IReadOnlyList<CodeFile> Files);

/// <summary>The templates offered when creating a project.</summary>
public static class ProjectTemplates
{
    public const string ConsoleApp = "console";
    public const string ClassLibrary = "library";
    public const string TextAdventure = "adventure";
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
