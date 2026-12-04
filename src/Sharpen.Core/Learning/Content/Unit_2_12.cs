namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.12, Extension members and partial types: adding to types from the outside, and writing one type in several pieces.</summary>
internal static class Unit_2_12
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ExtensionMethods(),
        ExtensionBlocks(),
        PartialClassesAndMethods(),
    ];

    private static LessonContent ExtensionMethods() => new()
    {
        LessonId = "2.12.1",
        Concept = """
            An **extension method** is a static method you can call as if it belonged to another type. You can't add a method to `string`, to `int`, or to a record from a library, but you can write one that reads as if you had:

            ```
            Console.WriteLine("charge".Shout());   // CHARGE!
            ```

            It's how LINQ (unit 3.8) gives every array and list methods such as `Max` and `First`, and it's one of the most common patterns in real C# code.

            Think of a phone case with a stand built in. The case adds something the phone can do, without opening the phone. And the case can only work with the outside: buttons and edges, never the circuits inside.

            **Declaring one.** Lesson 2.11.4 used extension blocks for C# 15's extension indexers. This lesson shows the classic form, from C# 3, which you'll meet in almost every codebase:

            ```
            static class TextExtensions
            {
                public static string Shout(this string text) => text.ToUpperInvariant() + "!";
            }
            ```

            - It's a `static` method in a `static` class (lesson 2.5.2).
            - Its first parameter has `this` in front. That parameter's type is the type being extended, here `string`.
            - Any other parameters follow as usual: `CountAbove(this IEnumerable<int> rolls, int threshold)` is called as `rolls.CountAbove(10)`.

            **Calling it.** Write the value, a dot and the method: `"charge".Shout()`. The compiler passes the value before the dot as the first argument. You can also call it the long way, as the static method it really is: `TextExtensions.Shout("charge")`.

            **The rules.**

            - The class must be static, not generic, and not inside another class (**CS1106**, **CS1109**). With top-level statements, put it after the statements.
            - `this` can only go on the first parameter (**CS1100**).
            - The class must be in scope: in the same namespace, or brought in with a `using` (lesson 1.2.5). That's why LINQ's methods need `using System.Linq;`, which Sharpen adds for you.
            - The type's own methods win. If the type already has a method that fits the call, the extension is never used.
            - An extension only sees what the type makes accessible: no private members.
            - Extending an interface extends everything that implements it. A method for `IEnumerable<int>` works on every array of `int`.

            **Errors to know:**

            - **CS1061**: 'string' does not contain a definition for 'Shout' and no accessible extension method 'Shout' accepting a first argument of type 'string' could be found (are you missing a using directive or an assembly reference?). Usually a missing `using`, or a misspelt name.
            - **CS1106**: Extension method must be defined in a non-generic static class.
            - **CS1109**: Extension methods must be defined in a top level static class.
            - **CS1100**: a `this` modifier that isn't on the first parameter.
            """,
        UnderTheHood = """
            **It's only a static call.** The compiler rewrites `"charge".Shout()` into `TextExtensions.Shout("charge")`. Nothing is added to `string`, no object changes shape, and the call costs exactly the same as calling the static method yourself. The method is marked with an `[Extension]` attribute (from `System.Runtime.CompilerServices`), which is how the compiler finds extension methods in other libraries.

            **How the compiler looks.** For `x.Name(...)`, it first looks for a member called `Name` on the type of `x` that fits. Only if there's none does it search the static classes in scope for extension methods, starting with the nearest namespace and working outwards. Like everything about method calls, the choice is made while compiling, from the type the compiler sees.

            **Calls on null.** Because it's a static call, `text.Shout()` with `text` set to `null` doesn't fail at the dot the way an instance method would. It calls `Shout`, passing `null`, and only fails inside if `Shout` uses it. Some libraries rely on this for checks such as "is this null or empty?".

            **Structs and `this ref`.** The first parameter is an ordinary parameter, so for a struct it's a copy (lesson 2.9.2), and changing it changes nothing outside. Since C# 7.2, `this ref Health health` passes the caller's own variable instead, so the method can change it.

            **One feature, two spellings.** The extension blocks of lesson 2.11.4 compile to the same kind of static method. A static class can mix both forms, and callers can't tell the difference. Lesson 2.12.2 shows what blocks add: properties and static members.
            """,
        Examples =
        [
            new WorkedExample(
                "A method for string",
                """
                string cry = "for emberfall";
                Console.WriteLine(cry.Shout());
                Console.WriteLine("charge".Shout());
                Console.WriteLine(TextExtensions.Shout("hold the line"));

                static class TextExtensions
                {
                    public static string Shout(this string text) => text.ToUpperInvariant() + "!";
                }
                """,
                """
                It prints:

                ```
                FOR EMBERFALL!
                CHARGE!
                HOLD THE LINE!
                ```

                - `cry.Shout()` and `"charge".Shout()` read as if `string` had a `Shout` method. It doesn't: the compiler turns each into `TextExtensions.Shout(...)`.
                - The last line makes that call itself. All three run the same code.
                - `this string text` is what makes it an extension. Without `this`, the first two calls wouldn't compile.

                Delete `this` and read the error: CS1061, because `string` has no `Shout` and now nothing extends it.
                """),
            new WorkedExample(
                "Extending an interface",
                """
                int[] rolls = [4, 17, 9, 20, 12];
                Console.WriteLine($"Total: {rolls.Total()}");
                Console.WriteLine($"Rolls above 10: {rolls.CountAbove(10)}");

                IEnumerable<int> damage = [12, 18, 7];
                Console.WriteLine($"Damage dealt: {damage.Total()}");

                static class RollExtensions
                {
                    public static int Total(this IEnumerable<int> numbers)
                    {
                        int total = 0;
                        foreach (int number in numbers)
                        {
                            total += number;
                        }
                        return total;
                    }

                    public static int CountAbove(this IEnumerable<int> numbers, int threshold)
                    {
                        int count = 0;
                        foreach (int number in numbers)
                        {
                            if (number > threshold)
                            {
                                count++;
                            }
                        }
                        return count;
                    }
                }
                """,
                """
                It prints:

                ```
                Total: 62
                Rolls above 10: 3
                Damage dealt: 37
                ```

                - Both methods extend `IEnumerable<int>`, so they work on an `int[]` and on anything else that can be walked with `foreach`.
                - `CountAbove` has a second parameter. In the call, only that one goes in the brackets: `rolls.CountAbove(10)`.
                - This is how LINQ works. Its `Sum()` and `Count(...)` are extension methods on `IEnumerable<T>`, just more general than these.

                Try `rolls.CountAbove(15)`. Only 17 and 20 are above 15, so it prints 2.
                """),
            new WorkedExample(
                "A method for an enum",
                """
                Rarity[] drops = [Rarity.Common, Rarity.Rare, Rarity.Epic];
                foreach (var rarity in drops)
                {
                    Console.WriteLine($"{rarity.Label()} ({rarity})");
                }

                enum Rarity { Common, Uncommon, Rare, Epic }

                static class RarityExtensions
                {
                    public static string Label(this Rarity rarity) => rarity switch
                    {
                        Rarity.Common => "plain",
                        Rarity.Uncommon => "fine",
                        Rarity.Rare => "rare",
                        Rarity.Epic => "storied",
                        _ => "unknown",
                    };
                }
                """,
                """
                It prints:

                ```
                plain (Common)
                rare (Rare)
                storied (Epic)
                ```

                - An enum can't have methods of its own. An extension method gives it one, and `rarity.Label()` reads as if it did.
                - Keeping the wording out of the enum means the shop, the loot window and the codex can each have their own labels.

                Add `Rarity.Uncommon` to the array, and `fine (Uncommon)` appears.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var bram = new Hero("Bram", 140);
                Console.WriteLine(bram.Describe());

                record Hero(string Name, int Health)
                {
                    public string Describe() => $"{Name}, the guardian";
                }

                static class HeroExtensions
                {
                    public static string Describe(this Hero hero) => $"{hero.Name} ({hero.Health} health)";
                }
                """,
                "What does this print?",
                ["Bram, the guardian", "Bram (140 health)", "Both lines, one after the other", "Error: two Describe methods"],
                0,
                "The compiler looks at Hero's own methods first. Its Describe fits, so the extension is never considered."),
            new PredictQuestion(
                """
                Console.WriteLine(5.Doubled().Doubled());

                static class NumberExtensions
                {
                    public static int Doubled(this int number) => number * 2;
                }
                """,
                "What does this print?",
                ["20", "10", "Error CS1061", "55"],
                0,
                "Each call doubles: 5 becomes 10, then 20. Extension calls chain like any method calls."),
            new PredictQuestion(
                """
                Console.WriteLine("ember".Shout());

                namespace Tools
                {
                    static class TextExtensions
                    {
                        public static string Shout(this string text) => text.ToUpperInvariant() + "!";
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS1061: Tools isn't brought in with a using, so Shout isn't found", "Nothing: it prints EMBER!", "Nothing: it prints ember!", "Error CS1106"],
                0,
                "Extension methods are only found when their class is in scope. Adding using Tools; at the top fixes it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.1.e1",
                Tier = ExerciseTier.Core,
                Title = "A battle cry",
                Prompt = "`\"charge\".Shout()` is error **CS1061**: `string` has no `Shout`. In `TextExtensions`, write `public static string Shout(this string text)`, returning the text in capitals with `!` on the end. It should print `CHARGE!` and `TO THE WALLS!`.",
                StarterCode = """
                    Console.WriteLine("charge".Shout());
                    Console.WriteLine("to the walls".Shout());

                    static class TextExtensions
                    {
                    }
                    """,
                ExpectedOutput = "CHARGE!\nTO THE WALLS!",
                MustContain = ["public static string Shout(this string text)"],
                Hint = "text.ToUpperInvariant() + \"!\". The this in front of the first parameter is what lets you call it with a dot.",
                Solution = """
                    Console.WriteLine("charge".Shout());
                    Console.WriteLine("to the walls".Shout());

                    static class TextExtensions
                    {
                        public static string Shout(this string text) => text.ToUpperInvariant() + "!";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e2",
                Tier = ExerciseTier.Core,
                Title = "The state line",
                Prompt = "Every fight opens with a state line. In `HeroExtensions`, write `public static string StateLine(this Hero hero)`, returning the name, then the health out of the maximum. It should print `Ayla: 54/150 health`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 54, 150);
                    Console.WriteLine(ayla.StateLine());

                    record Hero(string Name, int Health, int MaxHealth);

                    static class HeroExtensions
                    {
                    }
                    """,
                ExpectedOutput = "Ayla: 54/150 health",
                MustContain = ["public static string StateLine(this Hero hero)"],
                Hint = "Use hero's public properties in an interpolated string: $\"{hero.Name}: {hero.Health}/{hero.MaxHealth} health\".",
                Solution = """
                    var ayla = new Hero("Ayla", 54, 150);
                    Console.WriteLine(ayla.StateLine());

                    record Hero(string Name, int Health, int MaxHealth);

                    static class HeroExtensions
                    {
                        public static string StateLine(this Hero hero) => $"{hero.Name}: {hero.Health}/{hero.MaxHealth} health";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Rolls above a line",
                Prompt = "Write `public static int CountAbove(this IEnumerable<int> rolls, int threshold)`, which counts the rolls greater than `threshold`. Only `threshold` goes in the brackets when it's called. It should print `Rolls above 10: 3` and `Rolls above 15: 2`.",
                StarterCode = """
                    int[] rolls = [4, 17, 9, 20, 12];
                    Console.WriteLine($"Rolls above 10: {rolls.CountAbove(10)}");
                    Console.WriteLine($"Rolls above 15: {rolls.CountAbove(15)}");

                    static class RollExtensions
                    {
                    }
                    """,
                ExpectedOutput = "Rolls above 10: 3\nRolls above 15: 2",
                MustContain = ["public static int CountAbove(this IEnumerable<int> rolls, int threshold)"],
                Hint = "A counter, a foreach over rolls, and count++ when a roll is greater than threshold.",
                Solution = """
                    int[] rolls = [4, 17, 9, 20, 12];
                    Console.WriteLine($"Rolls above 10: {rolls.CountAbove(10)}");
                    Console.WriteLine($"Rolls above 15: {rolls.CountAbove(15)}");

                    static class RollExtensions
                    {
                        public static int CountAbove(this IEnumerable<int> rolls, int threshold)
                        {
                            int count = 0;
                            foreach (int roll in rolls)
                            {
                                if (roll > threshold)
                                {
                                    count++;
                                }
                            }
                            return count;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Rarity multipliers",
                Prompt = """
                    An item's stat budget grows with its rarity. Write `public static double Multiplier(this Rarity rarity)` with a switch expression: Common 1.0, Uncommon 1.35, Rare 1.8, Epic 2.4 and Legendary 3.2, and a `_` arm that throws `new ArgumentOutOfRangeException(nameof(rarity))`. It should print:

                    ```
                    Common: x1
                    Uncommon: x1.35
                    Rare: x1.8
                    Epic: x2.4
                    Legendary: x3.2
                    ```
                    """,
                StarterCode = """
                    Rarity[] rarities = [Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic, Rarity.Legendary];
                    foreach (var rarity in rarities)
                    {
                        Console.WriteLine($"{rarity}: x{rarity.Multiplier()}");
                    }

                    enum Rarity { Common, Uncommon, Rare, Epic, Legendary }

                    static class RarityExtensions
                    {
                    }
                    """,
                ExpectedOutput = "Common: x1\nUncommon: x1.35\nRare: x1.8\nEpic: x2.4\nLegendary: x3.2",
                MustContain = ["public static double Multiplier(this Rarity rarity)"],
                Hint = "A double prints without needless zeros, so 1.0 shows as 1. Each arm looks like Rarity.Rare => 1.8,.",
                Solution = """
                    Rarity[] rarities = [Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic, Rarity.Legendary];
                    foreach (var rarity in rarities)
                    {
                        Console.WriteLine($"{rarity}: x{rarity.Multiplier()}");
                    }

                    enum Rarity { Common, Uncommon, Rare, Epic, Legendary }

                    static class RarityExtensions
                    {
                        public static double Multiplier(this Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 1.0,
                            Rarity.Uncommon => 1.35,
                            Rarity.Rare => 1.8,
                            Rarity.Epic => 2.4,
                            Rarity.Legendary => 3.2,
                            _ => throw new ArgumentOutOfRangeException(nameof(rarity)),
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The method that never ran",
                Prompt = """
                    The extension `Describe` never runs: `Hero` has its own `Describe`, and the type's own methods always win. Rename the extension to `Summary`, so both can be used. It should print:

                    ```
                    Bram, the guardian
                    Bram: 140/160 health
                    ```
                    """,
                StarterCode = """
                    var bram = new Hero("Bram", 140, 160);
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(bram.Summary());

                    record Hero(string Name, int Health, int MaxHealth)
                    {
                        public string Describe() => $"{Name}, the guardian";
                    }

                    static class HeroExtensions
                    {
                        public static string Describe(this Hero hero) => $"{hero.Name}: {hero.Health}/{hero.MaxHealth} health";
                    }
                    """,
                ExpectedOutput = "Bram, the guardian\nBram: 140/160 health",
                MustContain = ["public static string Summary(this Hero hero)"],
                Hint = "Only the extension's name changes. The record's own Describe stays as it is.",
                Solution = """
                    var bram = new Hero("Bram", 140, 160);
                    Console.WriteLine(bram.Describe());
                    Console.WriteLine(bram.Summary());

                    record Hero(string Name, int Health, int MaxHealth)
                    {
                        public string Describe() => $"{Name}, the guardian";
                    }

                    static class HeroExtensions
                    {
                        public static string Summary(this Hero hero) => $"{hero.Name}: {hero.Health}/{hero.MaxHealth} health";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Bring it into scope",
                Prompt = "`AsWarning` lives in the namespace `Emberfall.Text`, so here it's error **CS1061**. Add `using Emberfall.Text;` as the first line. It should print `! THE BRIDGE IS OUT !`.",
                StarterCode = """
                    Console.WriteLine("the bridge is out".AsWarning());

                    namespace Emberfall.Text
                    {
                        static class Warnings
                        {
                            public static string AsWarning(this string text) => $"! {text.ToUpperInvariant()} !";
                        }
                    }
                    """,
                ExpectedOutput = "! THE BRIDGE IS OUT !",
                MustContain = ["using Emberfall.Text;"],
                Hint = "using directives go at the very top of the file, before any statements.",
                Solution = """
                    using Emberfall.Text;

                    Console.WriteLine("the bridge is out".AsWarning());

                    namespace Emberfall.Text
                    {
                        static class Warnings
                        {
                            public static string AsWarning(this string text) => $"! {text.ToUpperInvariant()} !";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Names in a sentence",
                Prompt = """
                    Write `public static string AsList(this string[] names)` for the party screen. One name is just the name. Two or more are joined with commas, except the last, which gets `and`. Use a switch expression on `names.Length`, with `string.Join` and the ranges of lesson 1.11.5. An empty array gives `""`. It should print:

                    ```
                    Ayla, Bram and Isolde
                    Ayla and Bram
                    Isolde
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Isolde"];
                    string[] pair = ["Ayla", "Bram"];
                    string[] alone = ["Isolde"];

                    Console.WriteLine(party.AsList());
                    Console.WriteLine(pair.AsList());
                    Console.WriteLine(alone.AsList());

                    static class NameExtensions
                    {
                    }
                    """,
                ExpectedOutput = "Ayla, Bram and Isolde\nAyla and Bram\nIsolde",
                MustContain = ["public static string AsList(this string[] names)", "string.Join"],
                Hint = "names[..^1] is every name but the last, and names[^1] is the last. Join the first part with \", \", then add \" and \" and the last.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Isolde"];
                    string[] pair = ["Ayla", "Bram"];
                    string[] alone = ["Isolde"];

                    Console.WriteLine(party.AsList());
                    Console.WriteLine(pair.AsList());
                    Console.WriteLine(alone.AsList());

                    static class NameExtensions
                    {
                        public static string AsList(this string[] names) => names.Length switch
                        {
                            0 => "",
                            1 => names[0],
                            _ => $"{string.Join(", ", names[..^1])} and {names[^1]}",
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Loot helpers",
                Prompt = """
                    An item's stat budget is level × rarity multiplier × slot weight. Write four extension methods in `LootExtensions`:

                    - `Multiplier(this Rarity rarity)`: Common 1.0, Uncommon 1.35, Rare 1.8, Epic 2.4.
                    - `Weight(this Slot slot)`: Weapon 1.6, Chest 1.2, Head 1.0, Legs 1.0, Feet 0.8.
                    - `Budget(this Item item)`: the formula, as a `double`, multiplying in that order.
                    - `MostPowerful(this IEnumerable<Item> items)`: the item with the biggest budget, or an `InvalidOperationException` when there are no items.

                    The switches throw `ArgumentOutOfRangeException` for values with no name. It should print:

                    ```
                    Ashwood staff: 43 points
                    Wolfhide boots: 10 points
                    Emberglass circlet: 48 points
                    Best: Emberglass circlet
                    ```
                    """,
                StarterCode = """
                    Item[] drops =
                    [
                        new Item("Ashwood staff", 15, Rarity.Rare, Slot.Weapon),
                        new Item("Wolfhide boots", 12, Rarity.Common, Slot.Feet),
                        new Item("Emberglass circlet", 20, Rarity.Epic, Slot.Head),
                    ];

                    foreach (var item in drops)
                    {
                        Console.WriteLine($"{item.Name}: {item.Budget():F0} points");
                    }
                    Console.WriteLine($"Best: {drops.MostPowerful().Name}");

                    enum Rarity { Common, Uncommon, Rare, Epic }

                    enum Slot { Weapon, Chest, Head, Legs, Feet }

                    record Item(string Name, int Level, Rarity Rarity, Slot Slot);

                    static class LootExtensions
                    {
                    }
                    """,
                ExpectedOutput = "Ashwood staff: 43 points\nWolfhide boots: 10 points\nEmberglass circlet: 48 points\nBest: Emberglass circlet",
                MustContain = ["this Rarity rarity", "this Slot slot", "this Item item", "this IEnumerable<Item> items"],
                MustNotContain = ["43", "48 points"],
                Hint = "Budget can call the other two: item.Level * item.Rarity.Multiplier() * item.Slot.Weight(). For MostPowerful, keep the best so far in an Item? that starts as null.",
                Solution = """
                    Item[] drops =
                    [
                        new Item("Ashwood staff", 15, Rarity.Rare, Slot.Weapon),
                        new Item("Wolfhide boots", 12, Rarity.Common, Slot.Feet),
                        new Item("Emberglass circlet", 20, Rarity.Epic, Slot.Head),
                    ];

                    foreach (var item in drops)
                    {
                        Console.WriteLine($"{item.Name}: {item.Budget():F0} points");
                    }
                    Console.WriteLine($"Best: {drops.MostPowerful().Name}");

                    enum Rarity { Common, Uncommon, Rare, Epic }

                    enum Slot { Weapon, Chest, Head, Legs, Feet }

                    record Item(string Name, int Level, Rarity Rarity, Slot Slot);

                    static class LootExtensions
                    {
                        public static double Multiplier(this Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 1.0,
                            Rarity.Uncommon => 1.35,
                            Rarity.Rare => 1.8,
                            Rarity.Epic => 2.4,
                            _ => throw new ArgumentOutOfRangeException(nameof(rarity)),
                        };

                        public static double Weight(this Slot slot) => slot switch
                        {
                            Slot.Weapon => 1.6,
                            Slot.Chest => 1.2,
                            Slot.Head => 1.0,
                            Slot.Legs => 1.0,
                            Slot.Feet => 0.8,
                            _ => throw new ArgumentOutOfRangeException(nameof(slot)),
                        };

                        public static double Budget(this Item item) => item.Level * item.Rarity.Multiplier() * item.Slot.Weight();

                        public static Item MostPowerful(this IEnumerable<Item> items)
                        {
                            Item? best = null;
                            foreach (var item in items)
                            {
                                if (best is null || item.Budget() > best.Budget())
                                {
                                    best = item;
                                }
                            }

                            if (best is null)
                            {
                                throw new InvalidOperationException("There are no items.");
                            }
                            return best;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.1.d1",
                Prompt = "This should print `CHARGE!`. The compiler says **CS1106**: Extension method must be defined in a non-generic static class.",
                BrokenCode = """
                    Console.WriteLine("charge".Shout());

                    class TextExtensions
                    {
                        public static string Shout(this string text) => text.ToUpperInvariant() + "!";
                    }
                    """,
                ExpectedOutput = "CHARGE!",
                Hint = "The method is static, but the class around it has to be too.",
                Solution = """
                    Console.WriteLine("charge".Shout());

                    static class TextExtensions
                    {
                        public static string Shout(this string text) => text.ToUpperInvariant() + "!";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.1.d2",
                Prompt = "A potion should take Ayla from 40 to 70 health, so this should print `Health: 70/100`. It prints `Health: 40/100`: `Heal` runs, but nothing changes.",
                BrokenCode = """
                    var health = new Health(40, 100);
                    health.Heal(30);
                    Console.WriteLine($"Health: {health.Current}/{health.Max}");

                    struct Health(int current, int max)
                    {
                        public int Current { get; set; } = current;

                        public int Max { get; } = max;
                    }

                    static class HealthExtensions
                    {
                        public static void Heal(this Health health, int amount)
                        {
                            health.Current = Math.Min(health.Current + amount, health.Max);
                        }
                    }
                    """,
                ExpectedOutput = "Health: 70/100",
                Hint = "Health is a struct, so the extension gets a copy and heals that. For a struct, this ref passes the caller's own variable instead.",
                Solution = """
                    var health = new Health(40, 100);
                    health.Heal(30);
                    Console.WriteLine($"Health: {health.Current}/{health.Max}");

                    struct Health(int current, int max)
                    {
                        public int Current { get; set; } = current;

                        public int Max { get; } = max;
                    }

                    static class HealthExtensions
                    {
                        public static void Heal(this ref Health health, int amount)
                        {
                            health.Current = Math.Min(health.Current + amount, health.Max);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What makes a static method an extension method?",
                null,
                ["this in front of its first parameter, in a top-level static class", "The word extension in its name", "Being declared inside the type it extends", "An [Extension] attribute you write yourself"],
                0,
                "The this modifier on the first parameter marks the type being extended. The compiler adds the attribute for you."),
            new QuizQuestion(
                "What does `\"charge\".Shout()` compile to, when `Shout` is an extension in `TextExtensions`?",
                null,
                ["TextExtensions.Shout(\"charge\")", "A new method added to string", "\"charge\".TextExtensions.Shout()", "A virtual call on string"],
                0,
                "An extension call is an ordinary static call with the value before the dot as the first argument."),
            new QuizQuestion(
                "`Hero` has its own `Describe()`, and an extension `Describe(this Hero hero)` exists too. Which runs?",
                null,
                ["Hero's own", "The extension", "Both", "Neither: the compiler reports an error"],
                0,
                "The compiler only looks for extensions when the type has nothing that fits."),
            new QuizQuestion(
                "Why can't an extension method read a private field of the type it extends?",
                null,
                ["It's a static method in another class, so it only sees what the type makes accessible", "Extension methods can only read properties", "Private fields are copied first", "It can, if the class is static"],
                0,
                "An extension works from the outside, like any other code that uses the type."),
            new QuizQuestion(
                "You're sure an extension method exists, but the compiler says **CS1061**. What's the most likely cause?",
                null,
                ["Its namespace isn't brought in with a using", "Extension methods can't be called with a dot", "The method needs to be virtual", "The class needs to be public"],
                0,
                "Extensions are only found when their static class is in scope."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.1.c1", "How do you write an extension method?", "A static method in a top-level, non-generic static class, with this before the first parameter: public static string Shout(this string text)."),
            new RecapCard("2.12.1.c2", "What does hero.Describe() become if Describe is an extension?", "A static call: HeroExtensions.Describe(hero). Nothing is added to Hero."),
            new RecapCard("2.12.1.c3", "Which wins: the type's own method or an extension with the same signature?", "The type's own. Extensions are only looked for when the type has nothing that fits."),
            new RecapCard("2.12.1.c4", "Why do LINQ's methods need using System.Linq?", "They're extension methods in that namespace, and extensions are only found when their class is in scope. Sharpen adds the using for you."),
        ],
    };

    private static LessonContent ExtensionBlocks() => new()
    {
        LessonId = "2.12.2",
        Concept = """
            Classic extension methods (lesson 2.12.1) can only add methods. C# 14, which came with .NET 10, added **extension blocks**, which group the extensions for one type together and can add more kinds of member: **extension properties**, **static extension members** and operators. C# 15 added indexers, which you met in lesson 2.11.4.

            Think of the difference between loose notes and a binder. Classic extension methods are notes stuck to a type one at a time, each one repeating which type it's for. An extension block is a binder with the type's name on the cover: everything for `Hero` goes inside, and the cover names the hero once.

            **Instance members.** A block with a named receiver holds members that work on a value:

            ```
            static class HeroExtensions
            {
                extension(Hero hero)
                {
                    public bool IsWounded => hero.Health < hero.MaxHealth / 2;

                    public string StateLine() => $"{hero.Name}: {hero.Health}/{hero.MaxHealth} health";
                }
            }
            ```

            They're used exactly like the type's own members: `ayla.IsWounded` and `ayla.StateLine()`. A property reads better than a method with no arguments when it just answers a question about the value.

            **Static members.** A block whose receiver has no name holds static members, called on the type itself. This adds a factory method to .NET's `TimeSpan`:

            ```
            static class CombatTime
            {
                extension(TimeSpan)
                {
                    public static TimeSpan FromRounds(int rounds) => TimeSpan.FromSeconds(rounds * 6);
                }
            }
            ```

            Now `TimeSpan.FromRounds(10)` works, as if `TimeSpan` had always had it.

            **Operators.** An unnamed block can also hold operators for a type you don't own, such as `public static Stats operator +(Stats left, Stats right)` inside `extension(Stats)`. The usual operator rules apply (lesson 2.11.1).

            **The rules.**

            - Blocks go in a top-level, non-generic static class, like classic extension methods. One class can hold several blocks, for different types, and classic `this` methods too.
            - The receiver needs a name for any instance member. It can only be left out when every member in the block is static.
            - Extensions can't add data. There's nowhere to keep it, so there are no fields, and every extension property is computed from the receiver each time it's read.
            - The type's own members win, and only accessible members of the receiver can be used.
            - Static extension members are called on the type, `TimeSpan.FromRounds(3)`, never on a value.

            **Errors to know:**

            - **CS1061**: the type has no such member and no extension in scope provides one.
            - **CS0117**: 'TimeSpan' does not contain a definition for 'FromRounds'. A static member was called on a type, and nothing in scope adds it.
            - **CS0122**: the extension used a member that isn't accessible.
            """,
        UnderTheHood = """
            **The same static methods as before.** The compiler turns every member of a block into ordinary static methods in your static class. An instance method or property accessor gets the receiver as its first parameter, exactly like a classic extension method. A static member gets no receiver at all: `TimeSpan.FromRounds(3)` is simply a call to your `FromRounds`.

            **Properties are methods too.** `ayla.IsWounded` calls a static method that takes `ayla` and works out the answer. Nothing is stored, and the answer is worked out afresh every time you read it, which is why extension properties suit quick questions about the value.

            **Finding them.** For `ayla.IsWounded`, the compiler first looks at `Hero`'s own members. If none fits, it looks for extension members for `Hero` in the static classes in scope, nearest namespace first. For `TimeSpan.FromRounds`, it looks at `TimeSpan`'s static members first, then at static extension members for `TimeSpan`.

            **Old and new, side by side.** A classic method and a method in a block produce the same compiled code, so a library can move to the new syntax without breaking a single caller. The compiler also records each block in the compiled program, so other projects see an extension property as a property, not as a method.

            **Generic blocks.** A block can declare type parameters, as in `extension<T>(T[] items)`, to extend every kind of array at once. That needs generics, which arrive in unit 2.14.
            """,
        Examples =
        [
            new WorkedExample(
                "A property and a method in one block",
                """
                var ayla = new Hero("Ayla", 54, 150);
                var bram = new Hero("Bram", 140, 160);

                Hero[] party = [ayla, bram];
                foreach (var hero in party)
                {
                    Console.WriteLine(hero.StateLine());
                    Console.WriteLine($"  Wounded: {hero.IsWounded}");
                }

                record Hero(string Name, int Health, int MaxHealth);

                static class HeroExtensions
                {
                    extension(Hero hero)
                    {
                        public bool IsWounded => hero.Health < hero.MaxHealth / 2;

                        public string StateLine() => $"{hero.Name}: {hero.Health}/{hero.MaxHealth} health";
                    }
                }
                """,
                """
                It prints:

                ```
                Ayla: 54/150 health
                  Wounded: True
                Bram: 140/160 health
                  Wounded: False
                ```

                - `extension(Hero hero)` names `Hero` once, and both members use `hero` for the value they're called on.
                - `IsWounded` is a property, so it's read without brackets: `hero.IsWounded`. Ayla's 54 is below half of 150; Bram's 140 isn't below half of 160.
                - `StateLine()` is a method, and could have been a classic extension method. In a block, it sits beside the property.

                Try changing `IsWounded` to `{ get; set; }`. The compiler refuses: an extension has nowhere to store a value.
                """),
            new WorkedExample(
                "Static members on a .NET type",
                """
                TimeSpan fight = TimeSpan.FromRounds(7);
                Console.WriteLine($"Seven rounds take {fight}");

                TimeSpan rest = TimeSpan.FromMinutes(10);
                Console.WriteLine($"A ten-minute rest lasts {rest.Rounds} rounds");

                static class CombatTime
                {
                    extension(TimeSpan)
                    {
                        public static TimeSpan FromRounds(int rounds) => TimeSpan.FromSeconds(rounds * 6);
                    }

                    extension(TimeSpan time)
                    {
                        public int Rounds => (int)(time.TotalSeconds / 6);
                    }
                }
                """,
                """
                It prints:

                ```
                Seven rounds take 00:00:42
                A ten-minute rest lasts 100 rounds
                ```

                - The first block has no receiver name, so it holds static members. `FromRounds` is called on the type, `TimeSpan.FromRounds(7)`, like `TimeSpan.FromMinutes`.
                - The second block names its receiver, so `Rounds` is an instance property, read from a value: `rest.Rounds`.
                - One static class holds both blocks. Six seconds a round is this game's choice, kept in one place.

                Try `rest.FromRounds(3)`. It doesn't compile: a static member is called on the type, never on a value.
                """),
            new WorkedExample(
                "An operator for someone else's type",
                """
                var ayla = new Stats(12, 8, 10);
                var helm = new Stats(0, 0, 3);
                var blade = new Stats(5, 2, 0);

                Console.WriteLine(ayla + helm + blade);

                record Stats(int Might, int Finesse, int Vigour);

                static class StatsMaths
                {
                    extension(Stats)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new(left.Might + right.Might, left.Finesse + right.Finesse, left.Vigour + right.Vigour);
                    }
                }
                """,
                """
                It prints `Stats { Might = 17, Finesse = 10, Vigour = 13 }`.

                - Imagine `Stats` belongs to the rules code, and the combat code wants to add stats up. An extension operator gives it `+` without touching `Stats`.
                - Operators are static, so the block's receiver has no name.
                - Everything from lesson 2.11.1 still applies: return a new value, and only overload when the meaning is obvious.

                Try `ayla + 5`. It doesn't compile: the extension only adds `+` for two `Stats`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var wolf = new Foe("Grey wolf", 30, 60);
                Console.WriteLine(wolf.IsWounded ? "It limps." : "It circles you.");

                record Foe(string Name, int Health, int MaxHealth);

                static class FoeExtensions
                {
                    extension(Foe foe)
                    {
                        public bool IsWounded => foe.Health * 2 < foe.MaxHealth;
                    }
                }
                """,
                "What does this print?",
                ["It circles you.", "It limps.", "Error: properties can't be extensions", "Error CS1061"],
                0,
                "30 × 2 is 60, which isn't less than 60, so IsWounded is false. Exactly half isn't wounded by this rule."),
            new PredictQuestion(
                """
                var cap = new Item("Iron cap", 3);
                Console.WriteLine(cap.Label);

                record Item(string Name, int Armour)
                {
                    public string Label => Name.ToUpperInvariant();
                }

                static class ItemExtensions
                {
                    extension(Item item)
                    {
                        public string Label => $"{item.Name} (+{item.Armour})";
                    }
                }
                """,
                "What does this print?",
                ["IRON CAP", "Iron cap (+3)", "Both, one after the other", "Error: Label is declared twice"],
                0,
                "Item's own property comes first. Extensions only fill gaps, so this extension property is never used."),
            new PredictQuestion(
                """
                Console.WriteLine(TimeSpan.FromRounds(3));

                static class CombatTime
                {
                    extension(TimeSpan)
                    {
                        public static TimeSpan FromRounds(int rounds) => TimeSpan.FromSeconds(rounds * 6);
                    }
                }
                """,
                "What does this print?",
                ["00:00:18", "00:00:03", "Error CS0117: TimeSpan has no FromRounds", "18"],
                0,
                "The static extension member is called on the type. Three rounds of six seconds is 18 seconds, printed as a TimeSpan."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.2.e1",
                Tier = ExerciseTier.Core,
                Title = "An extension property",
                Prompt = "In `HeroExtensions`, write a block `extension(Hero hero)` with a property `public bool IsWounded`, true when health is below half the maximum. It should print `Ayla wounded: True` and `Bram wounded: False`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 54, 150);
                    var bram = new Hero("Bram", 140, 160);
                    Console.WriteLine($"Ayla wounded: {ayla.IsWounded}");
                    Console.WriteLine($"Bram wounded: {bram.IsWounded}");

                    record Hero(string Name, int Health, int MaxHealth);

                    static class HeroExtensions
                    {
                    }
                    """,
                ExpectedOutput = "Ayla wounded: True\nBram wounded: False",
                MustContain = ["extension(Hero hero)", "public bool IsWounded =>"],
                Hint = "A computed property: public bool IsWounded => hero.Health < hero.MaxHealth / 2;",
                Solution = """
                    var ayla = new Hero("Ayla", 54, 150);
                    var bram = new Hero("Bram", 140, 160);
                    Console.WriteLine($"Ayla wounded: {ayla.IsWounded}");
                    Console.WriteLine($"Bram wounded: {bram.IsWounded}");

                    record Hero(string Name, int Health, int MaxHealth);

                    static class HeroExtensions
                    {
                        extension(Hero hero)
                        {
                            public bool IsWounded => hero.Health < hero.MaxHealth / 2;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A method in a block",
                Prompt = "Write a block `extension(Foe foe)` with a method `public string Describe()`, returning the foe's name and level as `Grey wolf (level 3)`. It should print `A Grey wolf (level 3) blocks the road.`.",
                StarterCode = """
                    var wolf = new Foe("Grey wolf", 3);
                    Console.WriteLine($"A {wolf.Describe()} blocks the road.");

                    record Foe(string Name, int Level);

                    static class FoeExtensions
                    {
                    }
                    """,
                ExpectedOutput = "A Grey wolf (level 3) blocks the road.",
                MustContain = ["extension(Foe foe)", "public string Describe()"],
                Hint = "Inside the block the method has no this parameter: the receiver is foe, named once in the block's brackets.",
                Solution = """
                    var wolf = new Foe("Grey wolf", 3);
                    Console.WriteLine($"A {wolf.Describe()} blocks the road.");

                    record Foe(string Name, int Level);

                    static class FoeExtensions
                    {
                        extension(Foe foe)
                        {
                            public string Describe() => $"{foe.Name} (level {foe.Level})";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A static member for TimeSpan",
                Prompt = "`TimeSpan.FromRounds(10)` is error **CS0117**. Add a block `extension(TimeSpan)`, with no receiver name, holding `public static TimeSpan FromRounds(int rounds)`, at six seconds a round. It should print `Ten rounds take 00:01:00`.",
                StarterCode = """
                    var fight = TimeSpan.FromRounds(10);
                    Console.WriteLine($"Ten rounds take {fight}");

                    static class CombatTime
                    {
                    }
                    """,
                ExpectedOutput = "Ten rounds take 00:01:00",
                MustContain = ["extension(TimeSpan)", "public static TimeSpan FromRounds(int rounds)"],
                Hint = "TimeSpan.FromSeconds(rounds * 6) does the work. A static member needs no receiver name.",
                Solution = """
                    var fight = TimeSpan.FromRounds(10);
                    Console.WriteLine($"Ten rounds take {fight}");

                    static class CombatTime
                    {
                        extension(TimeSpan)
                        {
                            public static TimeSpan FromRounds(int rounds) => TimeSpan.FromSeconds(rounds * 6);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Into one block",
                Prompt = "These two classic extension methods repeat `this Hero hero`. Move them into one block, `extension(Hero hero)`, and turn `GetIsReady` into a property called `IsReady`, since it just answers a question. Change the program to read `ayla.IsReady`. It should print `Ayla: 120/150 health` and `Ready: True`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 120, 150);
                    Console.WriteLine(ayla.StateLine());
                    Console.WriteLine($"Ready: {ayla.GetIsReady()}");

                    record Hero(string Name, int Health, int MaxHealth);

                    static class HeroExtensions
                    {
                        public static string StateLine(this Hero hero) => $"{hero.Name}: {hero.Health}/{hero.MaxHealth} health";

                        public static bool GetIsReady(this Hero hero) => hero.Health * 4 >= hero.MaxHealth * 3;
                    }
                    """,
                ExpectedOutput = "Ayla: 120/150 health\nReady: True",
                MustContain = ["extension(Hero hero)", "public bool IsReady =>", "ayla.IsReady"],
                MustNotContain = ["this Hero"],
                Hint = "Inside the block, drop static and the this parameter: the block's hero takes its place. 120 × 4 is 480, and 150 × 3 is 450.",
                Solution = """
                    var ayla = new Hero("Ayla", 120, 150);
                    Console.WriteLine(ayla.StateLine());
                    Console.WriteLine($"Ready: {ayla.IsReady}");

                    record Hero(string Name, int Health, int MaxHealth);

                    static class HeroExtensions
                    {
                        extension(Hero hero)
                        {
                            public string StateLine() => $"{hero.Name}: {hero.Health}/{hero.MaxHealth} health";

                            public bool IsReady => hero.Health * 4 >= hero.MaxHealth * 3;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A plus from outside",
                Prompt = "`Stats` comes from the rules code and has no `+`. In `StatsMaths`, add a block `extension(Stats)` holding `public static Stats operator +(Stats left, Stats right)`, which adds each stat. It should print `Might 17, Finesse 10, Vigour 13`.",
                StarterCode = """
                    var ayla = new Stats(12, 8, 10);
                    var geared = ayla + new Stats(0, 0, 3) + new Stats(5, 2, 0);
                    Console.WriteLine($"Might {geared.Might}, Finesse {geared.Finesse}, Vigour {geared.Vigour}");

                    readonly record struct Stats(int Might, int Finesse, int Vigour);

                    static class StatsMaths
                    {
                    }
                    """,
                ExpectedOutput = "Might 17, Finesse 10, Vigour 13",
                MustContain = ["extension(Stats)", "public static Stats operator +(Stats left, Stats right)"],
                Hint = "Operators are static, so the block's receiver needs no name. The body is the same as an operator written inside Stats.",
                Solution = """
                    var ayla = new Stats(12, 8, 10);
                    var geared = ayla + new Stats(0, 0, 3) + new Stats(5, 2, 0);
                    Console.WriteLine($"Might {geared.Might}, Finesse {geared.Finesse}, Vigour {geared.Vigour}");

                    readonly record struct Stats(int Might, int Finesse, int Vigour);

                    static class StatsMaths
                    {
                        extension(Stats)
                        {
                            public static Stats operator +(Stats left, Stats right) =>
                                new(left.Might + right.Might, left.Finesse + right.Finesse, left.Vigour + right.Vigour);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Rarity from a roll",
                Prompt = """
                    Give the `Rarity` enum two extensions in two blocks:

                    - In `extension(Rarity)`, a static `public static Rarity FromRoll(int roll)` for a roll from 1 to 1000: up to 560 is Common, up to 860 Uncommon, up to 970 Rare, and the rest Epic.
                    - In `extension(Rarity rarity)`, a property `public double Multiplier`: Common 1.0, Uncommon 1.35, Rare 1.8, Epic 2.4, throwing `ArgumentOutOfRangeException` for a value with no name.

                    It should print:

                    ```
                    Roll 120: Common, x1
                    Roll 700: Uncommon, x1.35
                    Roll 905: Rare, x1.8
                    Roll 999: Epic, x2.4
                    ```
                    """,
                StarterCode = """
                    int[] rolls = [120, 700, 905, 999];
                    foreach (int roll in rolls)
                    {
                        var rarity = Rarity.FromRoll(roll);
                        Console.WriteLine($"Roll {roll}: {rarity}, x{rarity.Multiplier}");
                    }

                    enum Rarity { Common, Uncommon, Rare, Epic }

                    static class RarityExtensions
                    {
                    }
                    """,
                ExpectedOutput = "Roll 120: Common, x1\nRoll 700: Uncommon, x1.35\nRoll 905: Rare, x1.8\nRoll 999: Epic, x2.4",
                MustContain = ["extension(Rarity)", "extension(Rarity rarity)", "public static Rarity FromRoll(int roll)", "public double Multiplier =>"],
                Hint = "FromRoll can be a switch expression with relational patterns: <= 560 => Rarity.Common, and so on, ending with _ => Rarity.Epic.",
                Solution = """
                    int[] rolls = [120, 700, 905, 999];
                    foreach (int roll in rolls)
                    {
                        var rarity = Rarity.FromRoll(roll);
                        Console.WriteLine($"Roll {roll}: {rarity}, x{rarity.Multiplier}");
                    }

                    enum Rarity { Common, Uncommon, Rare, Epic }

                    static class RarityExtensions
                    {
                        extension(Rarity)
                        {
                            public static Rarity FromRoll(int roll) => roll switch
                            {
                                <= 560 => Rarity.Common,
                                <= 860 => Rarity.Uncommon,
                                <= 970 => Rarity.Rare,
                                _ => Rarity.Epic,
                            };
                        }

                        extension(Rarity rarity)
                        {
                            public double Multiplier => rarity switch
                            {
                                Rarity.Common => 1.0,
                                Rarity.Uncommon => 1.35,
                                Rarity.Rare => 1.8,
                                Rarity.Epic => 2.4,
                                _ => throw new ArgumentOutOfRangeException(nameof(rarity)),
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Seasons for DateOnly",
                Prompt = """
                    The weather table works by season. Add a block `extension(DateOnly date)` with a property `public string Season`: December to February is `winter`, March to May `spring`, June to August `summer`, and the rest `autumn`. It should print:

                    ```
                    14 Jan: winter
                    2 Apr: spring
                    30 Jul: summer
                    9 Oct: autumn
                    ```
                    """,
                StarterCode = """
                    DateOnly[] days = [new(2026, 1, 14), new(2026, 4, 2), new(2026, 7, 30), new(2026, 10, 9)];
                    foreach (var day in days)
                    {
                        Console.WriteLine($"{day:d MMM}: {day.Season}");
                    }

                    static class CalendarExtensions
                    {
                    }
                    """,
                ExpectedOutput = "14 Jan: winter\n2 Apr: spring\n30 Jul: summer\n9 Oct: autumn",
                MustContain = ["extension(DateOnly date)", "public string Season =>"],
                Hint = "Switch on date.Month with the patterns of lesson 1.7.7: 12 or 1 or 2 => \"winter\", >= 3 and <= 5 => \"spring\", and so on.",
                Solution = """
                    DateOnly[] days = [new(2026, 1, 14), new(2026, 4, 2), new(2026, 7, 30), new(2026, 10, 9)];
                    foreach (var day in days)
                    {
                        Console.WriteLine($"{day:d MMM}: {day.Season}");
                    }

                    static class CalendarExtensions
                    {
                        extension(DateOnly date)
                        {
                            public string Season => date.Month switch
                            {
                                12 or 1 or 2 => "winter",
                                >= 3 and <= 5 => "spring",
                                >= 6 and <= 8 => "summer",
                                _ => "autumn",
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A bestiary toolkit",
                Prompt = """
                    `Foe` comes from the bestiary code. In `FoeExtensions`, add:

                    - In `extension(Foe)`: `public static Foe Spawn(string name, int level)`, a foe at full health, with 40 + level × 10 maximum health.
                    - In `extension(Foe foe)`:
                      - `public bool IsDown`, true at 0 health.
                      - `public string StateLine`, the name, a 10-character bar and the health, as `Grey wolf [######----] 45/70`. The bar has health × 10 / maximum `#`s, rounded down, and `-` for the rest.
                      - `public Foe TakeHit(int damage)`, a copy with the damage taken, never below 0.

                    It should print:

                    ```
                    Grey wolf [##########] 70/70
                    Grey wolf [######----] 45/70
                    Grey wolf [----------] 0/70
                    The Grey wolf falls.
                    ```
                    """,
                StarterCode = """
                    var wolf = Foe.Spawn("Grey wolf", level: 3);
                    Console.WriteLine(wolf.StateLine);
                    wolf = wolf.TakeHit(25);
                    Console.WriteLine(wolf.StateLine);
                    wolf = wolf.TakeHit(50);
                    Console.WriteLine(wolf.StateLine);
                    Console.WriteLine(wolf.IsDown ? $"The {wolf.Name} falls." : $"The {wolf.Name} still stands.");

                    record Foe(string Name, int Level, int Health, int MaxHealth);

                    static class FoeExtensions
                    {
                    }
                    """,
                ExpectedOutput = "Grey wolf [##########] 70/70\nGrey wolf [######----] 45/70\nGrey wolf [----------] 0/70\nThe Grey wolf falls.",
                MustContain = ["extension(Foe)", "extension(Foe foe)", "public static Foe Spawn(string name, int level)", "public string StateLine", "public Foe TakeHit(int damage)"],
                Hint = "new string('#', filled) makes a run of #s. TakeHit is foe with { Health = Math.Max(0, foe.Health - damage) }. 45 × 10 / 70 is 6 with integer division.",
                Solution = """
                    var wolf = Foe.Spawn("Grey wolf", level: 3);
                    Console.WriteLine(wolf.StateLine);
                    wolf = wolf.TakeHit(25);
                    Console.WriteLine(wolf.StateLine);
                    wolf = wolf.TakeHit(50);
                    Console.WriteLine(wolf.StateLine);
                    Console.WriteLine(wolf.IsDown ? $"The {wolf.Name} falls." : $"The {wolf.Name} still stands.");

                    record Foe(string Name, int Level, int Health, int MaxHealth);

                    static class FoeExtensions
                    {
                        extension(Foe)
                        {
                            public static Foe Spawn(string name, int level)
                            {
                                int maxHealth = 40 + level * 10;
                                return new Foe(name, level, maxHealth, maxHealth);
                            }
                        }

                        extension(Foe foe)
                        {
                            public bool IsDown => foe.Health == 0;

                            public string StateLine
                            {
                                get
                                {
                                    int filled = foe.Health * 10 / foe.MaxHealth;
                                    string bar = new string('#', filled) + new string('-', 10 - filled);
                                    return $"{foe.Name} [{bar}] {foe.Health}/{foe.MaxHealth}";
                                }
                            }

                            public Foe TakeHit(int damage) => foe with { Health = Math.Max(0, foe.Health - damage) };
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.2.d1",
                Prompt = "Ayla has 40 of 150 health, so this should print `Ayla wounded: True`. It prints `Ayla wounded: False`.",
                BrokenCode = """
                    var ayla = new Hero("Ayla", 40, 150);
                    Console.WriteLine($"Ayla wounded: {ayla.IsWounded}");

                    record Hero(string Name, int Health, int MaxHealth);

                    static class HeroExtensions
                    {
                        extension(Hero hero)
                        {
                            public bool IsWounded => hero.Health > hero.MaxHealth / 2;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla wounded: True",
                Hint = "Wounded means below half. Read the comparison out loud.",
                Solution = """
                    var ayla = new Hero("Ayla", 40, 150);
                    Console.WriteLine($"Ayla wounded: {ayla.IsWounded}");

                    record Hero(string Name, int Health, int MaxHealth);

                    static class HeroExtensions
                    {
                        extension(Hero hero)
                        {
                            public bool IsWounded => hero.Health < hero.MaxHealth / 2;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.2.d2",
                Prompt = "A ten-minute rest is 600 seconds, or 100 rounds of six seconds, so this should print `Rest: 100 rounds`. It prints `Rest: 0 rounds`.",
                BrokenCode = """
                    var rest = TimeSpan.FromMinutes(10);
                    Console.WriteLine($"Rest: {rest.Rounds} rounds");

                    static class CombatTime
                    {
                        extension(TimeSpan time)
                        {
                            public int Rounds => time.Seconds / 6;
                        }
                    }
                    """,
                ExpectedOutput = "Rest: 100 rounds",
                Hint = "Seconds is only the seconds part of the time, from 0 to 59, which is 0 for exactly ten minutes (lesson 1.13.3). You want the whole length in seconds.",
                Solution = """
                    var rest = TimeSpan.FromMinutes(10);
                    Console.WriteLine($"Rest: {rest.Rounds} rounds");

                    static class CombatTime
                    {
                        extension(TimeSpan time)
                        {
                            public int Rounds => (int)(time.TotalSeconds / 6);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What can an extension block add that classic extension methods can't?",
                null,
                ["Properties, static members and operators", "Fields that store new data", "Private members of the type", "Constructors"],
                0,
                "Blocks add extension properties, static extension members and operators, and, since C# 15, indexers. None of them can store data."),
            new QuizQuestion(
                "How do you call a static extension member `FromRounds` for `TimeSpan`?",
                null,
                ["TimeSpan.FromRounds(3)", "someTime.FromRounds(3)", "CombatTime.TimeSpan.FromRounds(3)", "new TimeSpan().FromRounds(3)"],
                0,
                "Static extension members are called on the type, just like the type's own static members."),
            new QuizQuestion(
                "Can an extension property store a value?",
                null,
                ["No: it's computed from the receiver every time it's read", "Yes, with { get; set; }", "Yes, in a field of the static class, one per object", "Only for records"],
                0,
                "An extension can't add storage to a type, so every extension property is computed."),
            new QuizQuestion(
                "When can the receiver in `extension(...)` be left without a name?",
                null,
                ["When every member in the block is static", "When the block has only one member", "Never", "When the type is a record"],
                0,
                "Instance members need a name to reach the value they're called on. Static members don't have one."),
            new QuizQuestion(
                "Can a classic `this` extension method and an extension block share a static class?",
                null,
                ["Yes: both compile to the same kind of static method", "No: a class must use one style", "Only if they extend different types", "Only in C# 15"],
                0,
                "The two spellings produce the same compiled code, so they mix freely, and callers can't tell them apart."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.2.c1", "What does an extension block look like?", "extension(Hero hero) { ... } inside a top-level static class. Its methods and properties use hero, and are called as ayla.Member."),
            new RecapCard("2.12.2.c2", "How do you add a static member to a type you don't own?", "In a block with an unnamed receiver, extension(TimeSpan) { public static ... }, then call it on the type: TimeSpan.FromRounds(3)."),
            new RecapCard("2.12.2.c3", "Why can't an extension property be { get; set; }?", "An extension can't add storage to a type. Every extension property is worked out from the receiver each time it's read."),
        ],
    };

    private static LessonContent PartialClassesAndMethods() => new()
    {
        LessonId = "2.12.3",
        Concept = """
            A **partial type** is one class, struct, record or interface written in several pieces. Each piece starts with `partial`, and the compiler joins them all into a single type. In a real project each piece usually lives in its own file.

            Why split a type? Mostly because two different authors write it:

            - A **tool writes one piece and you write the other.** Code generators, designers and the Blazor components that Sharpen's own screens are built from all work this way. When the tool regenerates its piece, your piece is untouched.
            - **A big type, split by concern**, such as `Hero.Combat.cs` and `Hero.Inventory.cs`. Use this sparingly: a class big enough to need splitting is often doing too much, which unit 2.17 is about.

            Think of a character sheet printed on two cards: one for stats, one for the inventory. Clip them together and they describe one character.

            ```
            partial class Hero
            {
                public string Name { get; init; } = "";
                public int Health { get; set; } = 100;
            }

            partial class Hero
            {
                public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
            }
            ```

            **The rules for partial types.**

            - Every piece says `partial`. If one forgets, it's **CS0260**. If none do, two types share a name: **CS0101**.
            - The pieces share everything. A field declared in one piece can be used in another, but a member can't be declared twice (**CS0102**).
            - Modifiers such as `sealed`, `abstract` and `static` on any piece apply to the whole type. A base class can be named on one piece, or on several if they agree (**CS0263**). Interfaces listed on different pieces add up.
            - All pieces must be in the same project and namespace. Only one piece can have a primary constructor's parameter list.

            **Partial methods.** A partial method is declared in one piece and given its body in another:

            ```
            partial void OnCompleted();                                   // in one piece
            partial void OnCompleted() => Console.WriteLine("Done!");     // in another
            ```

            There are two kinds:

            - **Optional hooks.** No access modifier, a `void` return and no `out` parameters. The body may be left out entirely. Then the compiler removes the declaration *and every call to it*, arguments and all.
            - **Required methods**, since C# 9: any partial method with an access modifier, such as `public partial string Describe();`. One that returns a value or has `out` parameters needs an access modifier too, so those are always required. A required method must have a body somewhere (**CS8795**). This is how a generator says "you write this one".

            The two halves must match exactly: name, parameter types and modifiers. Since C# 13, properties and indexers can be partial too (lesson 2.2.9), and since C# 14, constructors and events.

            **Errors to know:**

            - **CS0260**: Missing partial modifier on declaration of type 'Camp'; another partial declaration of this type exists.
            - **CS0101**: The namespace '<global namespace>' already contains a definition for 'Hero'.
            - **CS0759**: No defining declaration found for implementing declaration of partial method. The body doesn't match any declaration.
            - **CS8795**: Partial method must have an implementation part because it has accessibility modifiers.
            """,
        UnderTheHood = """
            **Partial is a compile-time idea.** Before anything else, the compiler gathers every piece and merges them into one type. The compiled program contains one ordinary class; nothing in it records that it was ever split, and code that uses the type can't tell.

            **Disappearing calls.** When an optional partial method has no body, the compiler drops the declaration and removes each call as if it had never been written. The arguments aren't even evaluated, so `Trace(Bump())` doesn't call `Bump` either. That's what makes hooks free when nobody fills them in, and why you should never put work that must happen inside a hook's arguments.

            **Why generators love partial.** A **source generator** is a tool that runs inside the compiler and adds code files while your program compiles. The usual pattern is that you declare something `partial` and the generator writes the other half: .NET's regular-expression generator fills in partial methods marked `[GeneratedRegex]`, and the JSON serialiser (unit 4.8) can generate its code into a partial class you declare. Razor components work the same way: the `.razor` file becomes one piece of a partial class, and a code file beside it can add another.

            **In Sharpen's exercises,** a program is one file, and partial pieces work just the same in one file. Lesson 2.12.6 shows how real projects spread code across files and folders.
            """,
        Examples =
        [
            new WorkedExample(
                "One hero, two pieces",
                """
                var ayla = new Hero("Ayla", 150);
                ayla.TakeHit(40);
                ayla.Drink(25);
                Console.WriteLine(ayla.Describe());

                partial class Hero(string name, int maxHealth)
                {
                    public string Name { get; } = name;

                    public int MaxHealth { get; } = maxHealth;

                    public int Health { get; private set; } = maxHealth;

                    public string Describe() => $"{Name}: {Health}/{MaxHealth} health";
                }

                partial class Hero
                {
                    public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                    public void Drink(int healing) => Health = Math.Min(MaxHealth, Health + healing);
                }
                """,
                """
                It prints `Ayla: 135/150 health`.

                - Both pieces say `partial class Hero`, so the compiler joins them into one class.
                - The second piece uses `Health`, `MaxHealth` and the private setter from the first. The pieces share everything, private members included.
                - Only the first piece has the primary constructor's parameter list. The second just adds members.

                Delete `partial` from the second piece and read the error: CS0260, a missing partial modifier.
                """),
            new WorkedExample(
                "A hook, filled in",
                """
                var quest = new Quest("Z01-Q004", "Light the beacon");
                quest.Complete();
                Console.WriteLine($"Status: {quest.Status}");

                partial class Quest(string id, string title)
                {
                    public string Status { get; private set; } = "Open";

                    public void Complete()
                    {
                        Status = "Done";
                        Console.WriteLine($"{id} complete: {title}");
                        OnCompleted();
                    }

                    partial void OnCompleted();
                }

                partial class Quest
                {
                    partial void OnCompleted() => Console.WriteLine("The beacon blazes on the hill.");
                }
                """,
                """
                It prints:

                ```
                Z01-Q004 complete: Light the beacon
                The beacon blazes on the hill.
                Status: Done
                ```

                - `partial void OnCompleted();` is a hook: a place where another piece may add behaviour.
                - The second piece fills it in, so the call runs.
                - The quest ID follows Emberfall's rule that IDs tell the truth: zone 1, quest 4.

                Delete the whole second piece and run it again. It still compiles, and the beacon line simply vanishes: the call to an unfilled hook is removed.
                """),
            new WorkedExample(
                "A contract for the other half",
                """
                var relic = new Relic("Emberglass shard", 3);
                Console.WriteLine(relic.Describe());

                // Written by a tool from the relic table.
                partial class Relic(string name, int charges)
                {
                    public string Name { get; } = name;

                    public int Charges { get; } = charges;

                    public partial string Describe();
                }

                // Written by hand.
                partial class Relic
                {
                    public partial string Describe() => $"{Name}, glowing with {Charges} charges";
                }
                """,
                """
                It prints `Emberglass shard, glowing with 3 charges`.

                - `public partial string Describe();` has an access modifier and returns a value, so it's a required partial method: some piece must give it a body.
                - This is how generated code asks you for something. The tool declares what it needs, and you write it.

                Delete the hand-written piece. This time it doesn't compile: CS8795, because a required partial method has no body.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var log = new Log();
                log.Record();
                Console.WriteLine(log.Count);

                partial class Log
                {
                    public int Count { get; private set; }

                    public void Record()
                    {
                        Count++;
                        Trace(Bump());
                    }

                    private int Bump() => ++Count;

                    partial void Trace(int value);
                }
                """,
                "Trace has no body anywhere. What does this print?",
                ["1", "2", "Error CS8795", "0"],
                0,
                "The call to an unfilled hook is removed, arguments and all, so Bump never runs. Only Count++ happens."),
            new PredictQuestion(
                """
                var camp = new Camp();

                partial class Camp
                {
                    public int Tents { get; } = 3;
                }

                class Camp
                {
                    public int Fires { get; } = 1;
                }
                """,
                "What does the compiler say?",
                ["Error CS0260: a missing partial modifier on Camp", "Nothing: the two pieces join", "Error CS0101", "Nothing: the second Camp replaces the first"],
                0,
                "Every piece of a partial type must say partial. One without it is CS0260."),
            new PredictQuestion(
                """
                var bag = new Bag();
                bag.Add(3);
                bag.Add(4);
                Console.WriteLine(bag.Weight);

                partial class Bag
                {
                    private int _weight;

                    public int Weight => _weight;
                }

                partial class Bag
                {
                    public void Add(int stones) => _weight += stones;
                }
                """,
                "What does this print?",
                ["7", "4", "Error CS0103: _weight doesn't exist in this piece", "0"],
                0,
                "The pieces are one class, so the second piece can use the private field from the first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Join the pieces",
                Prompt = "Two pieces of `Hero` without `partial` are two types with one name: error **CS0101**. Mark both pieces `partial`. It should print `Bram: 125 health`.",
                StarterCode = """
                    var bram = new Hero("Bram", 160);
                    bram.TakeHit(35);
                    Console.WriteLine($"{bram.Name}: {bram.Health} health");

                    class Hero
                    {
                        public Hero(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }

                        public int Health { get; private set; }
                    }

                    class Hero
                    {
                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }
                    """,
                ExpectedOutput = "Bram: 125 health",
                MustContain = ["partial class Hero"],
                Hint = "partial goes just before class, on both pieces.",
                Solution = """
                    var bram = new Hero("Bram", 160);
                    bram.TakeHit(35);
                    Console.WriteLine($"{bram.Name}: {bram.Health} health");

                    partial class Hero
                    {
                        public Hero(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }

                        public int Health { get; private set; }
                    }

                    partial class Hero
                    {
                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e2",
                Tier = ExerciseTier.Core,
                Title = "The combat piece",
                Prompt = """
                    `Foe` has a piece for its data and an empty piece for combat. In the combat piece, add `public bool IsDown`, true at 0 health, and `public void TakeHit(int damage)`, which never takes health below 0. It should print:

                    ```
                    Grey wolf: 18 health, down: False
                    Grey wolf: 0 health, down: True
                    ```
                    """,
                StarterCode = """
                    var wolf = new Foe("Grey wolf", 30);
                    wolf.TakeHit(12);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health, down: {wolf.IsDown}");
                    wolf.TakeHit(25);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health, down: {wolf.IsDown}");

                    partial class Foe(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; private set; } = health;
                    }

                    // Combat
                    partial class Foe
                    {
                    }
                    """,
                ExpectedOutput = "Grey wolf: 18 health, down: False\nGrey wolf: 0 health, down: True",
                MustContain = ["public bool IsDown", "public void TakeHit(int damage)"],
                Hint = "The combat piece can set Health, because the private setter belongs to the whole class. Math.Max(0, Health - damage) stops at 0.",
                Solution = """
                    var wolf = new Foe("Grey wolf", 30);
                    wolf.TakeHit(12);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health, down: {wolf.IsDown}");
                    wolf.TakeHit(25);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health, down: {wolf.IsDown}");

                    partial class Foe(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; private set; } = health;
                    }

                    // Combat
                    partial class Foe
                    {
                        public bool IsDown => Health == 0;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Fill in the hook",
                Prompt = """
                    `GainLevel` calls the hook `OnLevelUp`, but nothing fills it in, so the call vanishes. In the second piece, give it a body that prints `Level 2! Your health grows by 14.` for level 2, and so on. It should print:

                    ```
                    Level 2! Your health grows by 14.
                    Level 3! Your health grows by 14.
                    Ayla is level 3
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla");
                    ayla.GainLevel();
                    ayla.GainLevel();
                    Console.WriteLine($"{ayla.Name} is level {ayla.Level}");

                    partial class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public int Level { get; private set; } = 1;

                        public void GainLevel()
                        {
                            Level++;
                            OnLevelUp(Level);
                        }

                        partial void OnLevelUp(int newLevel);
                    }

                    partial class Hero
                    {
                    }
                    """,
                ExpectedOutput = "Level 2! Your health grows by 14.\nLevel 3! Your health grows by 14.\nAyla is level 3",
                MustContain = ["partial void OnLevelUp(int newLevel)"],
                Hint = "Repeat the declaration's first line exactly, but with a body: partial void OnLevelUp(int newLevel) => Console.WriteLine(...);",
                Solution = """
                    var ayla = new Hero("Ayla");
                    ayla.GainLevel();
                    ayla.GainLevel();
                    Console.WriteLine($"{ayla.Name} is level {ayla.Level}");

                    partial class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public int Level { get; private set; } = 1;

                        public void GainLevel()
                        {
                            Level++;
                            OnLevelUp(Level);
                        }

                        partial void OnLevelUp(int newLevel);
                    }

                    partial class Hero
                    {
                        partial void OnLevelUp(int newLevel) => Console.WriteLine($"Level {newLevel}! Your health grows by 14.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Keep the contract",
                Prompt = "The first piece declares `public partial string Describe();`, which needs a body: error **CS8795**. In the second piece, write it, returning the quest's ID and title. It should print `Z01-Q007: The drowned bell`.",
                StarterCode = """
                    var quest = new Quest("Z01-Q007", "The drowned bell");
                    Console.WriteLine(quest.Describe());

                    partial class Quest(string id, string title)
                    {
                        public string Id { get; } = id;

                        public string Title { get; } = title;

                        public partial string Describe();
                    }

                    partial class Quest
                    {
                    }
                    """,
                ExpectedOutput = "Z01-Q007: The drowned bell",
                MustContain = ["public partial string Describe()"],
                Hint = "The body's first line must match the declaration exactly, public and partial included: public partial string Describe() => $\"{Id}: {Title}\";",
                Solution = """
                    var quest = new Quest("Z01-Q007", "The drowned bell");
                    Console.WriteLine(quest.Describe());

                    partial class Quest(string id, string title)
                    {
                        public string Id { get; } = id;

                        public string Title { get; } = title;

                        public partial string Describe();
                    }

                    partial class Quest
                    {
                        public partial string Describe() => $"{Id}: {Title}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Split by concern",
                Prompt = "`Companion` mixes loyalty and combat in one class. Split it into two `partial class Companion` pieces: the first with the constructor's parameters, `Name` and the loyalty members, the second with the combat members. The program shouldn't change. It should print `Isolde: loyalty 1, stance protect`.",
                StarterCode = """
                    var isolde = new Companion("Isolde");
                    isolde.Witness(approves: true);
                    isolde.Witness(approves: true);
                    isolde.Witness(approves: false);
                    isolde.Rest();
                    Console.WriteLine($"{isolde.Name}: loyalty {isolde.Loyalty}, stance {isolde.Stance}");

                    class Companion(string name)
                    {
                        public string Name { get; } = name;

                        // Loyalty
                        public int Loyalty { get; private set; }

                        public void Witness(bool approves) => Loyalty += approves ? 2 : -3;

                        // Combat
                        public string Stance { get; private set; } = "hold";

                        public void Rest() => Stance = "protect";
                    }
                    """,
                ExpectedOutput = "Isolde: loyalty 1, stance protect",
                MustContain = ["partial class Companion(string name)"],
                Hint = "Only one piece may carry the (string name) parameter list. The second piece starts partial class Companion with nothing after the name.",
                Solution = """
                    var isolde = new Companion("Isolde");
                    isolde.Witness(approves: true);
                    isolde.Witness(approves: true);
                    isolde.Witness(approves: false);
                    isolde.Rest();
                    Console.WriteLine($"{isolde.Name}: loyalty {isolde.Loyalty}, stance {isolde.Stance}");

                    partial class Companion(string name)
                    {
                        public string Name { get; } = name;

                        public int Loyalty { get; private set; }

                        public void Witness(bool approves) => Loyalty += approves ? 2 : -3;
                    }

                    partial class Companion
                    {
                        public string Stance { get; private set; } = "hold";

                        public void Rest() => Stance = "protect";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Work hidden in a hook",
                Prompt = "Two bars were smelted, but this prints `Bars made: 0`. `Announce` is an optional hook that nothing fills in, so the call is removed, and `++Bars` in its arguments goes with it. Keep the hook as it is, unfilled, and move the counting out of the call: `Bars++;` on its own line, then `Announce(ore, Bars);`. It should print `Bars made: 2`.",
                StarterCode = """
                    var forge = new Forge();
                    forge.Smelt("iron ore");
                    forge.Smelt("copper ore");
                    Console.WriteLine($"Bars made: {forge.Bars}");

                    partial class Forge
                    {
                        public int Bars { get; private set; }

                        public void Smelt(string ore)
                        {
                            Announce(ore, ++Bars);
                        }

                        partial void Announce(string ore, int barNumber);
                    }
                    """,
                ExpectedOutput = "Bars made: 2",
                MustContain = ["partial void Announce(string ore, int barNumber);", "Announce(ore, Bars);"],
                MustNotContain = ["++Bars)"],
                Hint = "Work that must happen can't live in a hook's arguments. Do it first, then pass the result.",
                Solution = """
                    var forge = new Forge();
                    forge.Smelt("iron ore");
                    forge.Smelt("copper ore");
                    Console.WriteLine($"Bars made: {forge.Bars}");

                    partial class Forge
                    {
                        public int Bars { get; private set; }

                        public void Smelt(string ore)
                        {
                            Bars++;
                            Announce(ore, Bars);
                        }

                        partial void Announce(string ore, int barNumber);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Spending from the other piece",
                Prompt = """
                    The first piece of `Ledger` keeps the gold in a private field. In the second piece, add `public bool Spend(int amount)`: if `amount` is more than the gold, return `false` and change nothing; otherwise take it from `_gold` and return `true`. It should print:

                    ```
                    Bought a lantern.
                    Too poor for a horse.
                    Gold left: 75
                    ```
                    """,
                StarterCode = """
                    var ledger = new Ledger();
                    ledger.Earn(120);
                    Console.WriteLine(ledger.Spend(45) ? "Bought a lantern." : "Too poor for a lantern.");
                    Console.WriteLine(ledger.Spend(100) ? "Bought a horse." : "Too poor for a horse.");
                    Console.WriteLine($"Gold left: {ledger.Gold}");

                    partial class Ledger
                    {
                        private int _gold;

                        public int Gold => _gold;

                        public void Earn(int amount) => _gold += amount;
                    }

                    partial class Ledger
                    {
                    }
                    """,
                ExpectedOutput = "Bought a lantern.\nToo poor for a horse.\nGold left: 75",
                MustContain = ["public bool Spend(int amount)", "_gold -= amount"],
                Hint = "A guard clause first (lesson 1.7.8): if (amount > _gold) return false;. The private field is shared by every piece.",
                Solution = """
                    var ledger = new Ledger();
                    ledger.Earn(120);
                    Console.WriteLine(ledger.Spend(45) ? "Bought a lantern." : "Too poor for a lantern.");
                    Console.WriteLine(ledger.Spend(100) ? "Bought a horse." : "Too poor for a horse.");
                    Console.WriteLine($"Gold left: {ledger.Gold}");

                    partial class Ledger
                    {
                        private int _gold;

                        public int Gold => _gold;

                        public void Earn(int amount) => _gold += amount;
                    }

                    partial class Ledger
                    {
                        public bool Spend(int amount)
                        {
                            if (amount > _gold)
                            {
                                return false;
                            }

                            _gold -= amount;
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The generated shop",
                Prompt = """
                    The first piece of `Shop` comes from a tool that reads the shop table, and you mustn't edit it. It asks you for two things. In your piece, write:

                    - `public partial string Describe(int index)`, returning a line such as `2. Lantern: 25 silver`, numbered from 1.
                    - The hook `partial void OnPurchase(string item, int price)`, which adds the price to a `public int Spent` property you also add, and prints `You buy the Lantern.`.

                    Without the hook, `Buy` would do nothing at all. It should print:

                    ```
                    1. Rope: 8 silver
                    2. Lantern: 25 silver
                    3. Healing potion: 40 silver
                    4. Whetstone: 12 silver
                    You buy the Lantern.
                    You buy the Whetstone.
                    Spent: 37 silver
                    ```
                    """,
                StarterCode = """
                    var shop = new Shop();
                    for (int i = 0; i < shop.Count; i++)
                    {
                        Console.WriteLine(shop.Describe(i));
                    }
                    shop.Buy(1);
                    shop.Buy(3);
                    Console.WriteLine($"Spent: {shop.Spent} silver");

                    // Generated from the shop table. Don't edit this piece.
                    partial class Shop
                    {
                        private readonly string[] _items = ["Rope", "Lantern", "Healing potion", "Whetstone"];
                        private readonly int[] _prices = [8, 25, 40, 12];

                        public int Count => _items.Length;

                        public void Buy(int index) => OnPurchase(_items[index], _prices[index]);

                        public partial string Describe(int index);

                        partial void OnPurchase(string item, int price);
                    }

                    // Your piece.
                    partial class Shop
                    {
                    }
                    """,
                ExpectedOutput = "1. Rope: 8 silver\n2. Lantern: 25 silver\n3. Healing potion: 40 silver\n4. Whetstone: 12 silver\nYou buy the Lantern.\nYou buy the Whetstone.\nSpent: 37 silver",
                MustContain = ["public int Spent", "Spent += price"],
                MustNotContain = ["37"],
                Hint = "Your piece can use _items and _prices: the pieces share everything. The hook's body has two lines, so give it braces: Spent += price; then the message.",
                Solution = """
                    var shop = new Shop();
                    for (int i = 0; i < shop.Count; i++)
                    {
                        Console.WriteLine(shop.Describe(i));
                    }
                    shop.Buy(1);
                    shop.Buy(3);
                    Console.WriteLine($"Spent: {shop.Spent} silver");

                    // Generated from the shop table. Don't edit this piece.
                    partial class Shop
                    {
                        private readonly string[] _items = ["Rope", "Lantern", "Healing potion", "Whetstone"];
                        private readonly int[] _prices = [8, 25, 40, 12];

                        public int Count => _items.Length;

                        public void Buy(int index) => OnPurchase(_items[index], _prices[index]);

                        public partial string Describe(int index);

                        partial void OnPurchase(string item, int price);
                    }

                    // Your piece.
                    partial class Shop
                    {
                        public int Spent { get; private set; }

                        public partial string Describe(int index) => $"{index + 1}. {_items[index]}: {_prices[index]} silver";

                        partial void OnPurchase(string item, int price)
                        {
                            Spent += price;
                            Console.WriteLine($"You buy the {item}.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.3.d1",
                Prompt = "This should print `Tents: 3, fires: 1`. The compiler says **CS0260**: Missing partial modifier on declaration of type 'Camp'; another partial declaration of this type exists.",
                BrokenCode = """
                    var camp = new Camp();
                    Console.WriteLine($"Tents: {camp.Tents}, fires: {camp.Fires}");

                    partial class Camp
                    {
                        public int Tents { get; } = 3;
                    }

                    class Camp
                    {
                        public int Fires { get; } = 1;
                    }
                    """,
                ExpectedOutput = "Tents: 3, fires: 1",
                Hint = "Every piece of a partial type has to say so.",
                Solution = """
                    var camp = new Camp();
                    Console.WriteLine($"Tents: {camp.Tents}, fires: {camp.Fires}");

                    partial class Camp
                    {
                        public int Tents { get; } = 3;
                    }

                    partial class Camp
                    {
                        public int Fires { get; } = 1;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.3.d2",
                Prompt = "This should print `Quest Z01-Q004 complete.`. The compiler says **CS0759**: No defining declaration found for implementing declaration of partial method 'Quest.OnCompleted(int)'.",
                BrokenCode = """
                    var quest = new Quest("Z01-Q004");
                    quest.Complete();

                    partial class Quest(string id)
                    {
                        public void Complete() => OnCompleted(id);

                        partial void OnCompleted(string questId);
                    }

                    partial class Quest
                    {
                        partial void OnCompleted(int questId) => Console.WriteLine($"Quest {questId} complete.");
                    }
                    """,
                ExpectedOutput = "Quest Z01-Q004 complete.",
                Hint = "The body must match its declaration exactly. Compare the parameter types of the two halves.",
                Solution = """
                    var quest = new Quest("Z01-Q004");
                    quest.Complete();

                    partial class Quest(string id)
                    {
                        public void Complete() => OnCompleted(id);

                        partial void OnCompleted(string questId);
                    }

                    partial class Quest
                    {
                        partial void OnCompleted(string questId) => Console.WriteLine($"Quest {questId} complete.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `partial` do to a class?",
                null,
                ["Lets it be written in several pieces that the compiler joins into one type", "Makes some of its members optional", "Lets it inherit from several classes", "Hides part of it from other code"],
                0,
                "Partial is about writing one type in pieces. Once compiled, it's an ordinary class."),
            new QuizQuestion(
                "An optional partial method has no body anywhere. What happens to calls to it?",
                null,
                ["They're removed, and their arguments aren't evaluated", "They throw a NotImplementedException", "They're a compile error", "They return the default value"],
                0,
                "The compiler removes the calls entirely, which is why work that must happen should never sit in a hook's arguments."),
            new QuizQuestion(
                "Which partial method must have a body?",
                null,
                ["public partial string Describe();", "partial void OnCompleted();", "partial void OnLevelUp(int level);", "partial void Trace(string message);"],
                0,
                "An access modifier makes a partial method required, and it's CS8795 without a body. The others are optional hooks."),
            new QuizQuestion(
                "One piece says `partial class Camp`, and another just `class Camp`. What happens?",
                null,
                ["Error CS0260: a missing partial modifier", "They join anyway", "The second replaces the first", "The first is ignored"],
                0,
                "Every piece must say partial. With none saying it, the error would be CS0101 instead."),
            new QuizQuestion(
                "What's the most common reason to use a partial class?",
                null,
                ["A tool writes one piece and you write the other", "To make the class run faster", "To let two classes share a name", "To give a class two constructors"],
                0,
                "Generators, designers and Razor components rely on partial, so regenerating their piece never touches yours."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.3.c1", "What is a partial class?", "A class written in several pieces, each marked partial, that the compiler joins into one type. The pieces share all their members, private ones included."),
            new RecapCard("2.12.3.c2", "When can a partial method be left without a body?", "When it has no access modifier, returns void and has no out parameters. Then every call to it is removed, arguments and all."),
            new RecapCard("2.12.3.c3", "Why do source generators use partial?", "The generator writes one piece and you write the other, so regenerating never overwrites your code. A required partial method is how it asks you for something."),
        ],
    };
}
