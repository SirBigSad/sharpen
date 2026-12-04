namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.12, Extension members and partial types: adding to types from the outside, and writing one type in several pieces.</summary>
internal static class Unit_2_12
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ExtensionMethods(),
        ExtensionBlocks(),
        PartialClassesAndMethods(),
        NestedTypes(),
        StaticLocalFunctionsInTypes(),
        OrganisingCodeAcrossFiles(),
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
            - The class must be in scope: in the same namespace, or brought in with a `using` (lesson 1.18.5). That's why LINQ's methods need `using System.Linq;`, which Sharpen adds for you.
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
                    Write `public static string AsList(this string[] names)` for the party screen. One name is just the name. Two or more are joined with commas, except the last, which gets `and`. Use a switch expression on `names.Length`, with `string.Join` and the ranges of lesson 1.15.2. An empty array gives `""`. It should print:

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
                Hint = "Switch on date.Month with the patterns of lesson 1.12.3: 12 or 1 or 2 => \"winter\", >= 3 and <= 5 => \"spring\", and so on.",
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
                Hint = "Seconds is only the seconds part of the time, from 0 to 59, which is 0 for exactly ten minutes (lesson 1.17.3). You want the whole length in seconds.",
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
                Hint = "A guard clause first (lesson 1.12.5): if (amount > _gold) return false;. The private field is shared by every piece.",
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

    private static LessonContent NestedTypes() => new()
    {
        LessonId = "2.12.4",
        Concept = """
            A **nested type** is a type declared inside another type. A class, struct, record, enum or interface can sit inside a class, struct, record or interface, and it then belongs to that type, the way a method or a property does.

            ```
            class Quest
            {
                public enum Stage { Offered, Accepted, Done }

                public Stage Current { get; private set; } = Stage.Offered;
            }
            ```

            Inside `Quest`, the enum is just `Stage`. Outside, its name includes the type around it: `Quest.Stage.Done`. A short name like `Stage` would be vague on its own, but `Quest.Stage` says exactly whose stages they are. .NET does the same: the list type of unit 3.1 has a nested `Enumerator` struct, which is what `foreach` uses to walk it.

            Think of a ship and its lifeboat. The lifeboat is a boat in its own right, but it belongs to one ship, and everyone names it after that ship: the *Grey Heron*'s lifeboat.

            **Why nest a type?**

            - **It only makes sense with its outer type.** A quest's stages, a shop's offers, a dungeon's rooms.
            - **It's a private detail.** A nested type can be `private`, so nothing outside can use it. A top-level type can't be (CS1527, lesson 2.4.1).
            - **It can reach private members.** Code inside a nested type counts as code inside the outer type, so it can use the outer type's private fields, properties and methods.

            **The rules.**

            - A nested type with no access modifier is `private`, like every other member (lesson 2.4.1). Top-level types default to `internal`. Write `public` when code outside should use it.
            - Outside, name it through the outer type: `Quest.Stage`, `new Shop.Offer("Rope", 8)`. Inside the outer type, the short name works.
            - A nested class has **no hidden link to an outer object**. To use an outer object's instance members, it needs a reference to one, usually passed to its constructor. Static members of the outer type it can use directly.
            - Access only flows inwards. The nested type sees the outer type's private members, but its own private members are hidden from the outer type.
            - A public member can't hand out a type that's less visible than itself. A public property whose type is a private nested type won't compile.
            - A nested type can't share its name with the type around it.

            **When not to nest.** Keep nesting shallow: one level is common, two is rare. If code all over the program names a nested type, it probably wants to be a top-level type of its own. Microsoft's design guidelines advise the same: avoid public nested types that other code has to name often.

            **Errors to know:**

            - **CS0122**: 'Shop.Offer' is inaccessible due to its protection level. The nested type is private. Make it `public` if outside code really needs it.
            - **CS0103**: The name 'Stage' does not exist in the current context, or **CS0246** when it's used as a type: the short name outside its outer type. Write `Quest.Stage`.
            - **CS0050**, **CS0051** and **CS0053**: Inconsistent accessibility. A public method's return type, a public method's parameter type, or a public property's type is less visible than the member.
            - **CS0038**: Cannot access a non-static member of outer type 'Party' via nested type 'Party.Roll'. The nested class used an outer field as if it had an outer object. Pass the object in.
            - **CS0542**: 'Loot': member names cannot be the same as their enclosing type.
            """,
        UnderTheHood = """
            **One more fact in the metadata.** A nested type compiles to an ordinary type, with its own fields and methods, plus one extra fact: its **enclosing type**. The runtime's name for it joins the two with a plus sign, so `typeof(Quest.Stage).FullName` is `Quest+Stage`. You'll meet that form again with reflection (unit 13.5). In C# you always write the dot.

            **Not data.** Nesting is about names and access, not about what an object holds. A `Quest` object doesn't contain a `Stage` type, and creating a `Party` doesn't create any `Party.Roll` objects. Each nested object is made with `new`, like any other, and lives on its own.

            **No hidden outer object.** Some languages, such as Java, give an inner class a hidden reference to the object that made it. C# never does: a C# nested class is like Java's *static* nested class. That keeps the cost visible. If a nested object needs its outer object, you can see the reference in its constructor.

            **How access is decided.** The compiler checks a private member by asking one question: is the code that uses it written inside the type that declared it? A nested type's body is inside the outer type's text, so it passes. The outer type's code isn't inside the nested type's text, so the nested type's private members stay hidden from it.

            **The runtime checks too.** The metadata records each nested type's access with flags such as `NestedPrivate` and `NestedPublic`, and the runtime refuses code that breaks them, just as it does for members (lesson 2.4.1).
            """,
        Examples =
        [
            new WorkedExample(
                "A name that belongs to its type",
                """
                var quest = new Quest("Z01-Q004");
                quest.MoveTo(Quest.Stage.Accepted);
                quest.MoveTo(Quest.Stage.Done);
                Console.WriteLine(quest.Current == Quest.Stage.Done ? "The beacon is lit." : "Not yet.");
                Console.WriteLine(typeof(Quest.Stage).FullName);

                class Quest(string id)
                {
                    public enum Stage { Offered, Accepted, Done }

                    public string Id { get; } = id;

                    public Stage Current { get; private set; } = Stage.Offered;

                    public void MoveTo(Stage stage)
                    {
                        Current = stage;
                        Console.WriteLine($"{Id}: {Current}");
                    }
                }
                """,
                """
                It prints:

                ```
                Z01-Q004: Accepted
                Z01-Q004: Done
                The beacon is lit.
                Quest+Stage
                ```

                - Inside `Quest`, plain `Stage` is enough: for the property's type, its starting value and `MoveTo`'s parameter.
                - Outside, the top-level code writes `Quest.Stage.Accepted`. The enum is `public`, so outside code may use it.
                - The last line shows the runtime's name for the enum, with its plus sign.

                Change `Quest.Stage.Accepted` to `Stage.Accepted` and read the error: CS0103, because outside `Quest` the short name means nothing.
                """),
            new WorkedExample(
                "A private helper type",
                """
                var forge = new Forge();
                forge.ShowStock();
                Console.WriteLine($"Cheapest: {forge.Cheapest()}");

                class Forge
                {
                    private readonly Offer[] _offers =
                    [
                        new Offer("Iron sword", 12),
                        new Offer("Oak shield", 8),
                        new Offer("Chain coif", 15),
                    ];

                    public void ShowStock()
                    {
                        foreach (var offer in _offers)
                        {
                            Console.WriteLine($"{offer.Item}: {offer.Price} gold");
                        }
                    }

                    public string Cheapest()
                    {
                        var best = _offers[0];
                        foreach (var offer in _offers)
                        {
                            if (offer.Price < best.Price)
                            {
                                best = offer;
                            }
                        }
                        return best.Item;
                    }

                    private record Offer(string Item, int Price);
                }
                """,
                """
                It prints:

                ```
                Iron sword: 12 gold
                Oak shield: 8 gold
                Chain coif: 15 gold
                Cheapest: Oak shield
                ```

                - `Offer` is a private record inside `Forge`. It's how the forge keeps its stock, and nothing outside needs to know that.
                - The public methods hand out plain text, never an `Offer`, so the forge could change how it stores stock without breaking any other code.
                - Writing `private` isn't required, since it's the default, but it tells the reader you meant it.

                Add `var rope = new Forge.Offer("Rope", 2);` at the top and read the error: CS0122, because the record is private.
                """),
            new WorkedExample(
                "A nested class that reads private fields",
                """
                var party = new Party(["Ayla", "Bram", "Isolde"]);
                var roll = party.StartRoll();
                roll.CallNext();
                roll.CallNext();
                roll.CallNext();
                roll.CallNext();

                class Party(string[] names)
                {
                    private readonly string[] _names = names;

                    public Roll StartRoll() => new Roll(this);

                    public class Roll(Party party)
                    {
                        private int _next;

                        public void CallNext()
                        {
                            if (_next == party._names.Length)
                            {
                                Console.WriteLine("Everyone is here.");
                                return;
                            }

                            Console.WriteLine($"{_next + 1}. {party._names[_next]}");
                            _next++;
                        }
                    }
                }
                """,
                """
                It prints:

                ```
                1. Ayla
                2. Bram
                3. Isolde
                Everyone is here.
                ```

                - `Roll` reads `party._names`, which is private to `Party`. That's allowed, because `Roll` is written inside `Party`.
                - But `Roll` needs a `Party` to read from. `StartRoll` passes `this`, the party that started the roll call.
                - `Roll` is public, so `StartRoll` can return one and the top-level code can call `CallNext`.

                Change `party._names.Length` to `_names.Length` and read the error: CS0038. A nested class has no outer object of its own.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var offer = new Shop.Offer("Rope", 8);
                Console.WriteLine(offer.Item);

                class Shop
                {
                    record Offer(string Item, int Price);
                }
                """,
                "What does the compiler say?",
                ["Error CS0122: Offer is private to Shop", "Nothing: it prints Rope", "Error CS0246: Offer can't be found", "Nothing: nested types are public by default"],
                0,
                "With no access modifier, a nested type is private, like any other member. Only code inside Shop can use it."),
            new PredictQuestion(
                """
                Console.WriteLine(Vault.Peek.Gold());

                class Vault
                {
                    private static int _gold = 250;

                    public static class Peek
                    {
                        public static int Gold() => _gold;
                    }
                }
                """,
                "What does this print?",
                ["250", "Error CS0122: _gold is private", "0", "Error CS0038"],
                0,
                "Peek is inside Vault, so it can use Vault's private members. _gold is static, so no Vault object is needed: CS0038 is only about instance members."),
            new PredictQuestion(
                """
                var bag = new Bag();
                Console.WriteLine(bag.Coins);

                class Bag
                {
                    private readonly Pocket _pocket = new();

                    public int Coins => _pocket._coins;

                    private class Pocket
                    {
                        private int _coins = 30;
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS0122: _coins is private to Pocket", "Nothing: it prints 30", "Nothing: it prints 0", "Error CS0038"],
                0,
                "Access flows inwards only. Pocket can see Bag's private members, but Bag can't see Pocket's."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Name it from outside",
                Prompt = "`Stage` is nested inside `Quest`, so outside `Quest` its short name means nothing: error **CS0103**: The name 'Stage' does not exist in the current context. Fix the two calls by naming the enum through its type. It should print `Z01-Q004: Accepted` and `Z01-Q004: Done`.",
                StarterCode = """
                    var quest = new Quest("Z01-Q004");
                    quest.MoveTo(Stage.Accepted);
                    quest.MoveTo(Stage.Done);

                    class Quest(string id)
                    {
                        public enum Stage { Offered, Accepted, Done }

                        public Stage Current { get; private set; } = Stage.Offered;

                        public void MoveTo(Stage stage)
                        {
                            Current = stage;
                            Console.WriteLine($"{id}: {Current}");
                        }
                    }
                    """,
                ExpectedOutput = "Z01-Q004: Accepted\nZ01-Q004: Done",
                MustContain = ["Quest.Stage.Accepted", "Quest.Stage.Done"],
                Hint = "Outside a type, a nested type's name starts with the type around it, like a surname.",
                Solution = """
                    var quest = new Quest("Z01-Q004");
                    quest.MoveTo(Quest.Stage.Accepted);
                    quest.MoveTo(Quest.Stage.Done);

                    class Quest(string id)
                    {
                        public enum Stage { Offered, Accepted, Done }

                        public Stage Current { get; private set; } = Stage.Offered;

                        public void MoveTo(Stage stage)
                        {
                            Current = stage;
                            Console.WriteLine($"{id}: {Current}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Private unless you say so",
                Prompt = """
                    `Order` has no access modifier, so it's private to `Forge`. The compiler reports **CS0122**: 'Forge.Order' is inaccessible due to its protection level, where the orders are made, and **CS0051**: Inconsistent accessibility, on `Accept`, a public method whose parameter is a private type. One word fixes both: make `Order` public. It should print:

                    ```
                    Bram takes the order: Iron sword
                    Bram takes the order: Oak shield
                    Orders: 2, worth 20 gold
                    ```
                    """,
                StarterCode = """
                    var forge = new Forge();
                    forge.Accept(new Forge.Order("Iron sword", 12));
                    forge.Accept(new Forge.Order("Oak shield", 8));
                    Console.WriteLine($"Orders: {forge.Count}, worth {forge.Total} gold");

                    class Forge
                    {
                        public int Count { get; private set; }

                        public int Total { get; private set; }

                        public void Accept(Order order)
                        {
                            Count++;
                            Total += order.Price;
                            Console.WriteLine($"Bram takes the order: {order.Item}");
                        }

                        record Order(string Item, int Price);
                    }
                    """,
                ExpectedOutput = "Bram takes the order: Iron sword\nBram takes the order: Oak shield\nOrders: 2, worth 20 gold",
                MustContain = ["public record Order(string Item, int Price);"],
                Hint = "Nested types are private by default, like fields. Put public in front of record.",
                Solution = """
                    var forge = new Forge();
                    forge.Accept(new Forge.Order("Iron sword", 12));
                    forge.Accept(new Forge.Order("Oak shield", 8));
                    Console.WriteLine($"Orders: {forge.Count}, worth {forge.Total} gold");

                    class Forge
                    {
                        public int Count { get; private set; }

                        public int Total { get; private set; }

                        public void Accept(Order order)
                        {
                            Count++;
                            Total += order.Price;
                            Console.WriteLine($"Bram takes the order: {order.Item}");
                        }

                        public record Order(string Item, int Price);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The shop's own record",
                Prompt = "`Shop` keeps its stock as `Offer`s, but `Offer` doesn't exist yet: error **CS0246**. Inside `Shop`, declare `private record Offer(string Item, int Price);`. Nothing outside the shop needs it, so it stays private. It should print `Rope: 8 silver`, `Lantern: 25 silver` and `Healing potion: 40 silver`.",
                StarterCode = """
                    var shop = new Shop();
                    shop.ShowStock();

                    class Shop
                    {
                        private readonly Offer[] _offers =
                        [
                            new Offer("Rope", 8),
                            new Offer("Lantern", 25),
                            new Offer("Healing potion", 40),
                        ];

                        public void ShowStock()
                        {
                            foreach (var offer in _offers)
                            {
                                Console.WriteLine($"{offer.Item}: {offer.Price} silver");
                            }
                        }

                        // Declare the nested record here.
                    }
                    """,
                ExpectedOutput = "Rope: 8 silver\nLantern: 25 silver\nHealing potion: 40 silver",
                MustContain = ["private record Offer(string Item, int Price);"],
                Hint = "A nested type is declared like any other type, just inside the braces of Shop.",
                Solution = """
                    var shop = new Shop();
                    shop.ShowStock();

                    class Shop
                    {
                        private readonly Offer[] _offers =
                        [
                            new Offer("Rope", 8),
                            new Offer("Lantern", 25),
                            new Offer("Healing potion", 40),
                        ];

                        public void ShowStock()
                        {
                            foreach (var offer in _offers)
                            {
                                Console.WriteLine($"{offer.Item}: {offer.Price} silver");
                            }
                        }

                        private record Offer(string Item, int Price);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Growth rules",
                Prompt = "`Hero` keeps its health rules in private constants. Inside `Hero`, write a nested `public static class Growth` with `public static int HealthAt(int level, int vigour)`, returning `BaseHealth + level × HealthPerLevel + vigour × HealthPerVigour`. A nested class can use the outer class's private constants. It should print `Level 5, Vigour 3: 150 health` and `Level 10, Vigour 6: 250 health`.",
                StarterCode = """
                    Console.WriteLine($"Level 5, Vigour 3: {Hero.Growth.HealthAt(5, 3)} health");
                    Console.WriteLine($"Level 10, Vigour 6: {Hero.Growth.HealthAt(10, 6)} health");

                    class Hero
                    {
                        private const int BaseHealth = 50;
                        private const int HealthPerLevel = 14;
                        private const int HealthPerVigour = 10;

                        // Add the nested Growth class here.
                    }
                    """,
                ExpectedOutput = "Level 5, Vigour 3: 150 health\nLevel 10, Vigour 6: 250 health",
                MustContain = ["public static class Growth", "HealthPerLevel", "HealthPerVigour"],
                MustNotContain = ["* 14", "14 *", "* 10", "10 *"],
                Hint = "Use the constants by name, not their numbers: level * HealthPerLevel. Growth is inside Hero, so their being private doesn't matter.",
                Solution = """
                    Console.WriteLine($"Level 5, Vigour 3: {Hero.Growth.HealthAt(5, 3)} health");
                    Console.WriteLine($"Level 10, Vigour 6: {Hero.Growth.HealthAt(10, 6)} health");

                    class Hero
                    {
                        private const int BaseHealth = 50;
                        private const int HealthPerLevel = 14;
                        private const int HealthPerVigour = 10;

                        public static class Growth
                        {
                            public static int HealthAt(int level, int vigour) => BaseHealth + level * HealthPerLevel + vigour * HealthPerVigour;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The night watch",
                Prompt = """
                    The party camps for the night, and someone must keep watch. Inside `Party`, write a public nested class `Watch(Party party)` with `public string Next()`, which returns the party's names in turn and goes back to the first after the last. It reads the party's private `_names` through `party`. It should print:

                    ```
                    Watch 1: Ayla
                    Watch 2: Bram
                    Watch 3: Isolde
                    Watch 4: Ayla
                    ```
                    """,
                StarterCode = """
                    var party = new Party(["Ayla", "Bram", "Isolde"]);
                    var watch = party.StartWatch();
                    for (int hour = 1; hour <= 4; hour++)
                    {
                        Console.WriteLine($"Watch {hour}: {watch.Next()}");
                    }

                    class Party(string[] names)
                    {
                        private readonly string[] _names = names;

                        public Watch StartWatch() => new Watch(this);

                        // Add the nested Watch class here.
                    }
                    """,
                ExpectedOutput = "Watch 1: Ayla\nWatch 2: Bram\nWatch 3: Isolde\nWatch 4: Ayla",
                MustContain = ["public class Watch(Party party)", "party._names"],
                MustNotContain = ["\"Ayla\";"],
                Hint = "Keep a private int _turn that goes up on every call. _turn % party._names.Length wraps round to 0 after the last name.",
                Solution = """
                    var party = new Party(["Ayla", "Bram", "Isolde"]);
                    var watch = party.StartWatch();
                    for (int hour = 1; hour <= 4; hour++)
                    {
                        Console.WriteLine($"Watch {hour}: {watch.Next()}");
                    }

                    class Party(string[] names)
                    {
                        private readonly string[] _names = names;

                        public Watch StartWatch() => new Watch(this);

                        public class Watch(Party party)
                        {
                            private int _turn;

                            public string Next()
                            {
                                string name = party._names[_turn % party._names.Length];
                                _turn++;
                                return name;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Shorter names with using static",
                Prompt = "Every line repeats `Combat.`. Add `using static Combat;` as the first line: it brings in `Combat`'s static members and its nested types (lesson 2.5.6). Then shorten the three calls to `Describe(Distance.Engaged)` and so on. The output stays the same.",
                StarterCode = """
                    Console.WriteLine(Combat.Describe(Combat.Distance.Engaged));
                    Console.WriteLine(Combat.Describe(Combat.Distance.Near));
                    Console.WriteLine(Combat.Describe(Combat.Distance.Far));

                    static class Combat
                    {
                        public enum Distance { Engaged, Near, Far }

                        public static string Describe(Distance distance) => distance switch
                        {
                            Distance.Engaged => "Steel rings on steel.",
                            Distance.Near => "A spear's length away.",
                            Distance.Far => "A shape at the edge of the torchlight.",
                            _ => throw new ArgumentOutOfRangeException(nameof(distance)),
                        };
                    }
                    """,
                ExpectedOutput = "Steel rings on steel.\nA spear's length away.\nA shape at the edge of the torchlight.",
                MustContain = ["using static Combat;"],
                MustNotContain = ["Combat.Distance", "Combat.Describe"],
                Hint = "using directives go at the very top of the file. After it, Distance and Describe can be used without Combat. in front.",
                Solution = """
                    using static Combat;

                    Console.WriteLine(Describe(Distance.Engaged));
                    Console.WriteLine(Describe(Distance.Near));
                    Console.WriteLine(Describe(Distance.Far));

                    static class Combat
                    {
                        public enum Distance { Engaged, Near, Far }

                        public static string Describe(Distance distance) => distance switch
                        {
                            Distance.Engaged => "Steel rings on steel.",
                            Distance.Near => "A spear's length away.",
                            Distance.Far => "A shape at the edge of the torchlight.",
                            _ => throw new ArgumentOutOfRangeException(nameof(distance)),
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Keep the room private",
                Prompt = "`Deepest` is a public property of a private type: error **CS0053**: Inconsistent accessibility: property type 'Dungeon.Room' is less accessible than property 'Dungeon.Deepest'. Don't make `Room` public: it's the dungeon's own business. Instead, replace the property with `public string DeepestRoom`, which returns just the deepest room's name, and use it in the top-level code. It should print `Deepest room: Flooded crypt`.",
                StarterCode = """
                    var dungeon = new Dungeon();
                    Console.WriteLine($"Deepest room: {dungeon.Deepest.Name}");

                    class Dungeon
                    {
                        private readonly Room[] _rooms =
                        [
                            new Room("Gatehouse", 1),
                            new Room("Flooded crypt", 3),
                            new Room("Bone gallery", 2),
                        ];

                        public Room Deepest
                        {
                            get
                            {
                                var deepest = _rooms[0];
                                foreach (var room in _rooms)
                                {
                                    if (room.Depth > deepest.Depth)
                                    {
                                        deepest = room;
                                    }
                                }
                                return deepest;
                            }
                        }

                        private record Room(string Name, int Depth);
                    }
                    """,
                ExpectedOutput = "Deepest room: Flooded crypt",
                MustContain = ["private record Room", "public string DeepestRoom", "dungeon.DeepestRoom"],
                MustNotContain = ["public Room", "public record Room"],
                Hint = "Change the property's type and name, and return deepest.Name instead of deepest. A public member should only hand out types that outside code can see.",
                Solution = """
                    var dungeon = new Dungeon();
                    Console.WriteLine($"Deepest room: {dungeon.DeepestRoom}");

                    class Dungeon
                    {
                        private readonly Room[] _rooms =
                        [
                            new Room("Gatehouse", 1),
                            new Room("Flooded crypt", 3),
                            new Room("Bone gallery", 2),
                        ];

                        public string DeepestRoom
                        {
                            get
                            {
                                var deepest = _rooms[0];
                                foreach (var room in _rooms)
                                {
                                    if (room.Depth > deepest.Depth)
                                    {
                                        deepest = room;
                                    }
                                }
                                return deepest.Name;
                            }
                        }

                        private record Room(string Name, int Depth);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The sunken crypt",
                Prompt = """
                    `Dungeon` keeps its rooms to itself. Add five members to it:

                    - A public nested enum `Danger` with `Safe`, `Wary` and `Deadly`.
                    - A private nested record `Room(string Name, Danger Threat)`.
                    - A public nested `readonly record struct Report(int Rooms, int Deadly)`.
                    - `public Report Survey()`, which counts the rooms and the deadly ones.
                    - `public bool IsWorse(Danger level)`, true when any room's threat is greater than `level`. Enum values compare in the order they're declared.

                    It should print:

                    ```
                    Sunken crypt:
                      Broken stair (Safe)
                      Drowned chapel (Wary)
                      Ossuary (Deadly)
                      Bell tower (Deadly)
                    4 rooms, 2 deadly
                    Bring potions.
                    ```
                    """,
                StarterCode = """
                    var crypt = new Dungeon("Sunken crypt");
                    crypt.Walk();
                    var report = crypt.Survey();
                    Console.WriteLine($"{report.Rooms} rooms, {report.Deadly} deadly");
                    Console.WriteLine(crypt.IsWorse(Dungeon.Danger.Wary) ? "Bring potions." : "An easy walk.");

                    class Dungeon(string name)
                    {
                        private readonly Room[] _rooms =
                        [
                            new Room("Broken stair", Danger.Safe),
                            new Room("Drowned chapel", Danger.Wary),
                            new Room("Ossuary", Danger.Deadly),
                            new Room("Bell tower", Danger.Deadly),
                        ];

                        public void Walk()
                        {
                            Console.WriteLine($"{name}:");
                            foreach (var room in _rooms)
                            {
                                Console.WriteLine($"  {room.Name} ({room.Threat})");
                            }
                        }

                        // Add Danger, Room, Report, Survey and IsWorse here.
                    }
                    """,
                ExpectedOutput = "Sunken crypt:\n  Broken stair (Safe)\n  Drowned chapel (Wary)\n  Ossuary (Deadly)\n  Bell tower (Deadly)\n4 rooms, 2 deadly\nBring potions.",
                MustContain = ["public enum Danger", "private record Room(string Name, Danger Threat)", "public readonly record struct Report(int Rooms, int Deadly)", "public Report Survey()", "public bool IsWorse(Danger level)"],
                MustNotContain = ["(4, 2)", "Report(4"],
                Hint = "Survey counts with a foreach and returns new Report(_rooms.Length, deadly). IsWorse returns true from inside its loop as soon as room.Threat > level, and false after it.",
                Solution = """
                    var crypt = new Dungeon("Sunken crypt");
                    crypt.Walk();
                    var report = crypt.Survey();
                    Console.WriteLine($"{report.Rooms} rooms, {report.Deadly} deadly");
                    Console.WriteLine(crypt.IsWorse(Dungeon.Danger.Wary) ? "Bring potions." : "An easy walk.");

                    class Dungeon(string name)
                    {
                        private readonly Room[] _rooms =
                        [
                            new Room("Broken stair", Danger.Safe),
                            new Room("Drowned chapel", Danger.Wary),
                            new Room("Ossuary", Danger.Deadly),
                            new Room("Bell tower", Danger.Deadly),
                        ];

                        public enum Danger { Safe, Wary, Deadly }

                        public void Walk()
                        {
                            Console.WriteLine($"{name}:");
                            foreach (var room in _rooms)
                            {
                                Console.WriteLine($"  {room.Name} ({room.Threat})");
                            }
                        }

                        public Report Survey()
                        {
                            int deadly = 0;
                            foreach (var room in _rooms)
                            {
                                if (room.Threat == Danger.Deadly)
                                {
                                    deadly++;
                                }
                            }
                            return new Report(_rooms.Length, deadly);
                        }

                        public bool IsWorse(Danger level)
                        {
                            foreach (var room in _rooms)
                            {
                                if (room.Threat > level)
                                {
                                    return true;
                                }
                            }
                            return false;
                        }

                        public readonly record struct Report(int Rooms, int Deadly);

                        private record Room(string Name, Danger Threat);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.4.d1",
                Prompt = "This should print the quest's two steps. The compiler says **CS0053**: Inconsistent accessibility: property type 'Quest.Step' is less accessible than property 'Quest.Current'. The steps are meant to be read from outside.",
                BrokenCode = """
                    var quest = new Quest();
                    Console.WriteLine($"Next: {quest.Current.Text}");
                    quest.Advance();
                    Console.WriteLine($"Next: {quest.Current.Text}");

                    class Quest
                    {
                        private readonly Step[] _steps =
                        [
                            new Step("Ask the miller about the debt"),
                            new Step("Find the ledger in the granary"),
                        ];

                        private int _index;

                        public Step Current => _steps[_index];

                        public void Advance() => _index++;

                        record Step(string Text);
                    }
                    """,
                ExpectedOutput = "Next: Ask the miller about the debt\nNext: Find the ledger in the granary",
                Hint = "A public property can't hand out a type that outside code isn't allowed to see. What's the access level of a nested type with no modifier?",
                Solution = """
                    var quest = new Quest();
                    Console.WriteLine($"Next: {quest.Current.Text}");
                    quest.Advance();
                    Console.WriteLine($"Next: {quest.Current.Text}");

                    class Quest
                    {
                        private readonly Step[] _steps =
                        [
                            new Step("Ask the miller about the debt"),
                            new Step("Find the ledger in the granary"),
                        ];

                        private int _index;

                        public Step Current => _steps[_index];

                        public void Advance() => _index++;

                        public record Step(string Text);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.4.d2",
                Prompt = "This should call the roll: `1. Ayla`, `2. Bram` and `3. Isolde`. The compiler says **CS0038**: Cannot access a non-static member of outer type 'Party' via nested type 'Party.Roll'.",
                BrokenCode = """
                    var party = new Party(["Ayla", "Bram", "Isolde"]);
                    party.StartRoll().CallAll();

                    class Party(string[] names)
                    {
                        private readonly string[] _names = names;

                        public Roll StartRoll() => new Roll();

                        public class Roll
                        {
                            public void CallAll()
                            {
                                for (int i = 0; i < _names.Length; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {_names[i]}");
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "1. Ayla\n2. Bram\n3. Isolde",
                Hint = "A nested class may read Party's private fields, but it has no Party of its own. Give Roll a Party parameter, pass this from StartRoll, and read the names through it.",
                Solution = """
                    var party = new Party(["Ayla", "Bram", "Isolde"]);
                    party.StartRoll().CallAll();

                    class Party(string[] names)
                    {
                        private readonly string[] _names = names;

                        public Roll StartRoll() => new Roll(this);

                        public class Roll(Party party)
                        {
                            public void CallAll()
                            {
                                for (int i = 0; i < party._names.Length; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {party._names[i]}");
                                }
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A nested class is declared with no access modifier. Who can use it?",
                null,
                ["Only code inside the type around it", "Any code in the program", "Only code in the same file", "Only classes derived from the outer class"],
                0,
                "A nested type is a member, and members are private by default. Top-level types default to internal instead."),
            new QuizQuestion(
                "How does code outside `Quest` name its public nested enum `Stage`?",
                null,
                ["Quest.Stage", "Stage", "Quest+Stage", "Stage.Quest"],
                0,
                "In C# you write the outer type, a dot and the nested type. Quest+Stage is the runtime's own name for it, which reflection shows."),
            new QuizQuestion(
                "Can a nested class use its outer class's private fields?",
                null,
                ["Yes: static ones directly, instance ones through a reference to an outer object", "No: private means only the outer class itself", "Yes, and it reaches the outer object automatically", "Only if the nested class is private too"],
                0,
                "Code in a nested type counts as code inside the outer type. But there's no hidden outer object, so instance fields need a reference."),
            new QuizQuestion(
                "A public property's type is a private nested type. What happens?",
                null,
                ["Error CS0053: inconsistent accessibility", "The property quietly becomes private", "It compiles, but outside code gets null", "The nested type quietly becomes public"],
                0,
                "A public member can't hand out a type that outside code can't see. Make the type public, or hand out something else."),
            new QuizQuestion(
                "When is nesting a type a good idea?",
                null,
                ["When it only makes sense with the outer type, especially as a private detail", "Whenever two types are used together", "When you want the type to run faster", "When you want the nested type to inherit the outer type's members"],
                0,
                "Nesting is about names and access. A type that code all over the program uses deserves to be top-level."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.4.c1", "What is a nested type?", "A type declared inside another type. Outside it, you name it through the outer type, as in Quest.Stage."),
            new RecapCard("2.12.4.c2", "What's the default access of a nested type?", "private, like any other member. Top-level types default to internal."),
            new RecapCard("2.12.4.c3", "Can a nested type use its outer type's private members?", "Yes, because it's inside the outer type. But it has no hidden outer object, so instance members need a reference passed in."),
            new RecapCard("2.12.4.c4", "What does CS0038 mean?", "A nested type used an instance member of its outer type as if it had an outer object. Pass the outer object in and use it."),
        ],
    };

    private static LessonContent StaticLocalFunctionsInTypes() => new()
    {
        LessonId = "2.12.5",
        Concept = """
            You met **static local functions** in lesson 1.13.6: a local function marked `static` can't capture the variables of the method around it, so everything it uses comes in through its brackets. Now that your methods live inside classes, there's something else a local function can capture: the object itself.

            Inside an instance method, a local function can use the object's fields, properties and methods, just as the method can:

            ```
            public string StateLine()
            {
                return $"{Name}: [{Bar()}]";

                string Bar()
                {
                    int filled = Health * 10 / MaxHealth;
                    return new string('#', filled) + new string('-', 10 - filled);
                }
            }
            ```

            `Bar` reads `Health` and `MaxHealth`, which really means `this.Health` and `this.MaxHealth`. That's capturing `this`. Mark `Bar` as `static` and the compiler refuses: **CS8422**. A static version takes what it needs as parameters:

            ```
            static string Bar(int value, int max)
            {
                int filled = value * 10 / max;
                return new string('#', filled) + new string('-', 10 - filled);
            }
            ```

            Now the header says exactly what a bar depends on, and the bar can't read or change the hero by accident. It also works for anything with a value and a maximum: mana, a foe's health, a quest's progress.

            Think of two clerks at a bank. One has keys to the vault and fetches whatever they think they need. The other sits behind a window and only sees what you slide across the counter. The second can't take anything you didn't hand over, and you always know what they worked from.

            **What a static local function can use:**

            - Its own parameters and local variables.
            - Constants, including `const` locals of the method around it. A constant isn't a variable, so there's nothing to capture.
            - The class's static members: static fields and properties, constants and static methods.
            - Other static local functions, and any type.

            **What it can't use:** the method's local variables and parameters (**CS8421**, lesson 1.13.6), and anything that belongs to the object: its fields, properties and methods, `this` and `base` (**CS8422**).

            **Three patterns you'll use:**

            1. **A formula with a name.** `static int Mitigate(int damage, int armour)` inside the method that resolves a hit. The name explains the maths, and the header lists its inputs.
            2. **A recursive worker.** The public method checks its input once, then hands over to a static local function that does the recursion (unit 1.14). The check isn't repeated on every call, and nothing else can skip it by calling the worker directly.
            3. **Several small steps.** A method that resolves a combat round keeps each step (does it hit, how hard, which verb) as its own static local function, so the method itself reads like a summary.

            **Where should a helper live?**

            - One method needs it, and it can work from its parameters: a static local function.
            - One method needs it, and it needs several of that method's variables: an ordinary local function. Capturing isn't wrong, and `static` is a good default, not a law.
            - Several methods need it, or it works with the object's state: a private method of the class.
            - Several classes need it: a static method in a static class (lesson 2.5.2).

            **Errors to know:**

            - **CS8422**: A static local function cannot contain a reference to 'this' or 'base'. It used a field, property or method of the object, with or without `this.` in front.
            - **CS8421**: A static local function cannot contain a reference to 'damage'. It used a local variable or parameter of the method around it.
            """,
        UnderTheHood = """
            **What the compiler makes.** The runtime has no idea what a local function is (lesson 1.13.6). The compiler turns each one into a private method of the class, and the kind of method depends on what the function captures:

            - **Nothing:** a static method.
            - **Only `this`:** an instance method of the class. It reaches the object through the hidden `this` parameter that every instance method gets.
            - **Locals or parameters:** a method that's handed a hidden struct holding them, plus `this` if it needs that too.

            **So what does `static` change?** For a function that already captures nothing, nothing in the compiled program: the compiler would have made it a static method anyway. What `static` adds is a promise, and the compiler checks it every time the code changes. Months later, someone adds `Health` to the function's body. Without `static`, the function quietly starts depending on the object. With it, the compiler stops them and asks for a parameter instead.

            **Static methods have no `this`.** Inside a static method there's no object to capture, so only CS8421 can come up there. Inside an instance method, both can.

            **Recursion costs nothing extra.** A recursive static local function calls itself directly, exactly like a recursive static method. Each call gets its own stack frame with its own parameters (lesson 1.14.3), so passing `place` down through `Count(place)` is all the bookkeeping there is.

            **Lambdas, later.** Unit 3.6 brings the same `static` keyword to lambdas. There, capturing has a real cost: a lambda can outlive the method that made it, so the variables it captures move to the heap (lesson 1.13.7).
            """,
        Examples =
        [
            new WorkedExample(
                "A bar that can't touch the hero",
                """
                var ayla = new Hero("Ayla", 54, 150);
                Console.WriteLine(ayla.StateLine());
                ayla.Mana = 80;
                Console.WriteLine(ayla.StateLine());

                class Hero(string name, int health, int maxHealth)
                {
                    public const int MaxMana = 100;

                    public string Name { get; } = name;

                    public int Health { get; set; } = health;

                    public int MaxHealth { get; } = maxHealth;

                    public int Mana { get; set; } = 30;

                    public string StateLine()
                    {
                        return $"{Name}: health [{Bar(Health, MaxHealth)}] mana [{Bar(Mana, MaxMana)}]";

                        static string Bar(int value, int max)
                        {
                            int filled = value * 10 / max;
                            return new string('#', filled) + new string('-', 10 - filled);
                        }
                    }
                }
                """,
                """
                It prints:

                ```
                Ayla: health [###-------] mana [###-------]
                Ayla: health [###-------] mana [########--]
                ```

                - `Bar` is static, so it knows nothing about the hero. `StateLine` reads the hero's properties and passes the numbers in.
                - Because it only works from its parameters, one `Bar` draws both bars: health (54 of 150 is 3 tenths, rounded down) and mana.
                - When the mana changes, the next call simply gets the new number.

                Change the first line of `Bar` to `int filled = Health * 10 / max;` and read the error: CS8422, because `Health` belongs to the object.
                """),
            new WorkedExample(
                "A recursive worker",
                """
                var keep = new Place("Emberfall Keep",
                [
                    new Place("Gatehouse", []),
                    new Place("Great hall",
                    [
                        new Place("Kitchen", []),
                        new Place("Cellar", [new Place("Wine vault", [])]),
                    ]),
                ]);

                Console.WriteLine($"{keep.Name}: {keep.CountPlaces()} places in all");
                Console.WriteLine($"Deepest: {keep.Depth()} levels");

                class Place(string name, Place[] inside)
                {
                    public string Name { get; } = name;

                    public Place[] Inside { get; } = inside;

                    public int CountPlaces()
                    {
                        return Count(this);

                        static int Count(Place place)
                        {
                            int total = 1;
                            foreach (var inner in place.Inside)
                            {
                                total += Count(inner);
                            }
                            return total;
                        }
                    }

                    public int Depth()
                    {
                        return DepthOf(this);

                        static int DepthOf(Place place)
                        {
                            int deepest = 0;
                            foreach (var inner in place.Inside)
                            {
                                deepest = Math.Max(deepest, DepthOf(inner));
                            }
                            return deepest + 1;
                        }
                    }
                }
                """,
                """
                It prints:

                ```
                Emberfall Keep: 6 places in all
                Deepest: 4 levels
                ```

                - Places hold places, like rooms inside rooms. `Count` counts one place, then adds the count of everything inside it.
                - `CountPlaces` passes `this` in. Handing the object over as an argument is fine: what a static function can't do is reach for it by itself.
                - `DepthOf` finds the deepest path: the keep, the great hall, the cellar and the wine vault make 4 levels.

                Add `new Place("Crypt", [])` inside the wine vault's brackets. The count becomes 7 and the depth 5.
                """),
            new WorkedExample(
                "Constants are not captured",
                """
                var bram = new Hero("Bram", 18);
                Foe[] foes = [new Foe("Grey wolf", 4), new Foe("Hollow knight", 15), new Foe("Stone golem", 40)];
                foreach (var foe in foes)
                {
                    Console.WriteLine(bram.Strike(foe));
                }

                record Foe(string Name, int Armour);

                class Hero(string name, int might)
                {
                    private const int DamagePerMight = 2;

                    public string Strike(Foe foe)
                    {
                        const int MinimumDamage = 1;
                        int dealt = Damage(might, foe.Armour);
                        return $"{name} strikes the {foe.Name} for {dealt}.";

                        static int Damage(int power, int armour) => Math.Max(MinimumDamage, power * DamagePerMight - armour);
                    }
                }
                """,
                """
                It prints:

                ```
                Bram strikes the Grey wolf for 32.
                Bram strikes the Hollow knight for 21.
                Bram strikes the Stone golem for 1.
                ```

                - `Damage` uses `MinimumDamage`, a `const` local of `Strike`, and `DamagePerMight`, a constant of the class. Neither is a variable, so neither is captured, and `static` allows both.
                - Bram's might is passed in as `power`. `Strike` isn't static, so it can read it.
                - The golem's armour is more than Bram's 36, so the minimum of 1 applies: a hit always does something.

                Change `const int MinimumDamage = 1;` to `int minimumDamage = 1;` and use that name in `Damage`. Now it's a variable, and the compiler says CS8421.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var foe = new Foe { Name = "Grey wolf", Health = 30 };
                Console.WriteLine(foe.Describe());

                class Foe
                {
                    public required string Name { get; init; }

                    public int Health { get; set; }

                    public string Describe()
                    {
                        return Label();

                        static string Label() => $"{Name} ({Health} health)";
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS8422: Label can't use the object's Name and Health", "Nothing: it prints Grey wolf (30 health)", "Error CS8421: Label captures a local variable", "Error CS0103: Name doesn't exist inside Label"],
                0,
                "Name and Health mean this.Name and this.Health. A static local function can't reach the object, so they have to come in as parameters."),
            new PredictQuestion(
                """
                Console.WriteLine(Arena.Purse(3));

                static class Arena
                {
                    private const int PrizePerWin = 25;

                    public static int Purse(int wins)
                    {
                        return Total(wins);

                        static int Total(int count) => count * PrizePerWin + StreakBonus(count);
                    }

                    private static int StreakBonus(int count) => count >= 3 ? 50 : 0;
                }
                """,
                "What does this print?",
                ["125", "75", "Error CS8421: Total can't use PrizePerWin", "Error CS8422: Total can't call StreakBonus"],
                0,
                "A static local function may use the class's constants and static methods. Three wins make 75 gold, and the streak bonus adds 50."),
            new PredictQuestion(
                """
                int damage = 40;
                Console.WriteLine(Halve(10));
                Console.WriteLine(damage);

                static int Halve(int damage) => damage / 2;
                """,
                "What does this print?",
                ["5, then 40", "20, then 40", "5, then 5", "Error CS0136: damage is already declared"],
                0,
                "Since C# 8, a local function's parameter may reuse a name from outside (lesson 1.13.7). Inside Halve, damage means the parameter, and the outer damage is untouched."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.5.e1",
                Tier = ExerciseTier.Core,
                Title = "One bar for everything",
                Prompt = "`Bar` only works for health, because it reads `Health` and `MaxHealth` from the hero. Make it `static string Bar(int value, int max)`, so everything it needs comes through its brackets, and call it twice so the line shows mana too. It should print `Ayla: health [###-------] mana [#######---]`.",
                StarterCode = """
                    var ayla = new Hero("Ayla", 54, 150, 70);
                    Console.WriteLine(ayla.StateLine());

                    class Hero(string name, int health, int maxHealth, int mana)
                    {
                        public const int MaxMana = 100;

                        public string Name { get; } = name;

                        public int Health { get; set; } = health;

                        public int MaxHealth { get; } = maxHealth;

                        public int Mana { get; set; } = mana;

                        public string StateLine()
                        {
                            return $"{Name}: health [{Bar()}]";

                            string Bar()
                            {
                                int filled = Health * 10 / MaxHealth;
                                return new string('#', filled) + new string('-', 10 - filled);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: health [###-------] mana [#######---]",
                MustContain = ["static string Bar(int value, int max)"],
                Hint = "Inside Bar, use value and max instead of the properties. In StateLine, call Bar(Health, MaxHealth) and Bar(Mana, MaxMana).",
                Solution = """
                    var ayla = new Hero("Ayla", 54, 150, 70);
                    Console.WriteLine(ayla.StateLine());

                    class Hero(string name, int health, int maxHealth, int mana)
                    {
                        public const int MaxMana = 100;

                        public string Name { get; } = name;

                        public int Health { get; set; } = health;

                        public int MaxHealth { get; } = maxHealth;

                        public int Mana { get; set; } = mana;

                        public string StateLine()
                        {
                            return $"{Name}: health [{Bar(Health, MaxHealth)}] mana [{Bar(Mana, MaxMana)}]";

                            static string Bar(int value, int max)
                            {
                                int filled = value * 10 / max;
                                return new string('#', filled) + new string('-', 10 - filled);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Pass the armour in",
                Prompt = "The compiler says **CS8422**: A static local function cannot contain a reference to 'this' or 'base', because `Mitigate` reads the foe's `Armour`. Keep `Mitigate` static: give it a second parameter, `int armour`, and pass `Armour` in. It should print `The Hollow knight takes 21.` and `The Hollow knight takes 1.`.",
                StarterCode = """
                    var knight = new Foe("Hollow knight", 15);
                    Console.WriteLine(knight.TakeHit(36));
                    Console.WriteLine(knight.TakeHit(10));

                    class Foe
                    {
                        public Foe(string name, int armour)
                        {
                            Name = name;
                            Armour = armour;
                        }

                        public string Name { get; }

                        public int Armour { get; }

                        public string TakeHit(int damage)
                        {
                            return $"The {Name} takes {Mitigate(damage)}.";

                            static int Mitigate(int damage) => Math.Max(1, damage - Armour);
                        }
                    }
                    """,
                ExpectedOutput = "The Hollow knight takes 21.\nThe Hollow knight takes 1.",
                MustContain = ["static int Mitigate(int damage, int armour)", "Mitigate(damage, Armour)"],
                Hint = "A static local function only knows what comes through its brackets. TakeHit isn't static, so it can read Armour and hand it over.",
                Solution = """
                    var knight = new Foe("Hollow knight", 15);
                    Console.WriteLine(knight.TakeHit(36));
                    Console.WriteLine(knight.TakeHit(10));

                    class Foe
                    {
                        public Foe(string name, int armour)
                        {
                            Name = name;
                            Armour = armour;
                        }

                        public string Name { get; }

                        public int Armour { get; }

                        public string TakeHit(int damage)
                        {
                            return $"The {Name} takes {Mitigate(damage, Armour)}.";

                            static int Mitigate(int damage, int armour) => Math.Max(1, damage - armour);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A formula with a name",
                Prompt = "`Describe` calls `HealthFor`, which doesn't exist yet. Write it as a static local function at the end of `Describe`: `static int HealthFor(int level, int vigour)`, returning 50 + level × 14 + vigour × 10. It should print `Isolde, level 7: 188 health` and `Isolde, level 8: 202 health`.",
                StarterCode = """
                    var isolde = new Hero("Isolde", 7, 4);
                    Console.WriteLine(isolde.Describe());
                    isolde.LevelUp();
                    Console.WriteLine(isolde.Describe());

                    class Hero
                    {
                        public Hero(string name, int level, int vigour)
                        {
                            Name = name;
                            Level = level;
                            Vigour = vigour;
                        }

                        public string Name { get; }

                        public int Level { get; private set; }

                        public int Vigour { get; }

                        public void LevelUp() => Level++;

                        public string Describe()
                        {
                            return $"{Name}, level {Level}: {HealthFor(Level, Vigour)} health";

                            // Write HealthFor here.
                        }
                    }
                    """,
                ExpectedOutput = "Isolde, level 7: 188 health\nIsolde, level 8: 202 health",
                MustContain = ["static int HealthFor(int level, int vigour)"],
                MustNotContain = ["188", "202"],
                Hint = "An expression body is enough: static int HealthFor(int level, int vigour) => ...;",
                Solution = """
                    var isolde = new Hero("Isolde", 7, 4);
                    Console.WriteLine(isolde.Describe());
                    isolde.LevelUp();
                    Console.WriteLine(isolde.Describe());

                    class Hero
                    {
                        public Hero(string name, int level, int vigour)
                        {
                            Name = name;
                            Level = level;
                            Vigour = vigour;
                        }

                        public string Name { get; }

                        public int Level { get; private set; }

                        public int Vigour { get; }

                        public void LevelUp() => Level++;

                        public string Describe()
                        {
                            return $"{Name}, level {Level}: {HealthFor(Level, Vigour)} health";

                            static int HealthFor(int level, int vigour) => 50 + level * 14 + vigour * 10;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Rest by the fire",
                Prompt = "A rest heals 25% of maximum health, but never above the maximum. Write `static int Heal(int current, int max)` at the end of `Rest`, using the constant `HealPercent` rather than the number. A static local function may use a `const` local, because a constant isn't captured. It should print `Resting at Ashen ridge: 40 to 77 health` and `Resting at Ashen ridge: 140 to 150 health`.",
                StarterCode = """
                    var camp = new Camp("Ashen ridge");
                    Console.WriteLine(camp.Rest(40, 150));
                    Console.WriteLine(camp.Rest(140, 150));

                    class Camp(string place)
                    {
                        public string Rest(int health, int maxHealth)
                        {
                            const int HealPercent = 25;
                            return $"Resting at {place}: {health} to {Heal(health, maxHealth)} health";

                            // Write Heal here.
                        }
                    }
                    """,
                ExpectedOutput = "Resting at Ashen ridge: 40 to 77 health\nResting at Ashen ridge: 140 to 150 health",
                MustContain = ["static int Heal(int current, int max)", "* HealPercent"],
                MustNotContain = ["* 25", "25 /", "/ 4"],
                Hint = "max * HealPercent / 100 is a quarter of the maximum, rounded down. Math.Min keeps the result from going over max.",
                Solution = """
                    var camp = new Camp("Ashen ridge");
                    Console.WriteLine(camp.Rest(40, 150));
                    Console.WriteLine(camp.Rest(140, 150));

                    class Camp(string place)
                    {
                        public string Rest(int health, int maxHealth)
                        {
                            const int HealPercent = 25;
                            return $"Resting at {place}: {health} to {Heal(health, maxHealth)} health";

                            static int Heal(int current, int max) => Math.Min(max, current + max * HealPercent / 100);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Map of the keep",
                Prompt = """
                    `PrintMap` should print every place, each indented two spaces deeper than the place it's inside. Write the recursive static local function `static void Print(Place place, int depth)`: it prints the place's name after `depth × 2` spaces, then calls itself for each place inside, one level deeper. It should print:

                    ```
                    Emberfall Keep
                      Gatehouse
                      Great hall
                        Kitchen
                        Cellar
                          Wine vault
                    ```
                    """,
                StarterCode = """
                    var keep = new Place("Emberfall Keep",
                    [
                        new Place("Gatehouse", []),
                        new Place("Great hall",
                        [
                            new Place("Kitchen", []),
                            new Place("Cellar", [new Place("Wine vault", [])]),
                        ]),
                    ]);
                    keep.PrintMap();

                    class Place(string name, Place[] inside)
                    {
                        public string Name { get; } = name;

                        public Place[] Inside { get; } = inside;

                        public void PrintMap()
                        {
                            Print(this, 0);

                            // Write Print here.
                        }
                    }
                    """,
                ExpectedOutput = "Emberfall Keep\n  Gatehouse\n  Great hall\n    Kitchen\n    Cellar\n      Wine vault",
                MustContain = ["static void Print(Place place, int depth)"],
                Hint = "new string(' ', depth * 2) makes the indent. Then foreach place in place.Inside, call Print(inner, depth + 1).",
                Solution = """
                    var keep = new Place("Emberfall Keep",
                    [
                        new Place("Gatehouse", []),
                        new Place("Great hall",
                        [
                            new Place("Kitchen", []),
                            new Place("Cellar", [new Place("Wine vault", [])]),
                        ]),
                    ]);
                    keep.PrintMap();

                    class Place(string name, Place[] inside)
                    {
                        public string Name { get; } = name;

                        public Place[] Inside { get; } = inside;

                        public void PrintMap()
                        {
                            Print(this, 0);

                            static void Print(Place place, int depth)
                            {
                                Console.WriteLine(new string(' ', depth * 2) + place.Name);
                                foreach (var inner in place.Inside)
                                {
                                    Print(inner, depth + 1);
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Which can be static?",
                Prompt = "Two of `Report`'s three local functions use nothing but their parameters. Mark those two `static`. The third uses the hero's `Name`, so it can't be static: the compiler would say **CS8422**. Leave that one as it is. The output doesn't change: `Bram hits for 34.` and `Bram hits for 14.`.",
                StarterCode = """
                    var bram = new Hero("Bram");
                    bram.Report(20, 6, critical: true);
                    bram.Report(20, 6, critical: false);

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public void Report(int roll, int foeArmour, bool critical)
                        {
                            int dealt = AfterArmour(Crit(roll, critical), foeArmour);
                            Console.WriteLine(Line(dealt));

                            int Crit(int damage, bool isCritical) => isCritical ? damage * 2 : damage;

                            int AfterArmour(int damage, int armour) => Math.Max(1, damage - armour);

                            string Line(int damage) => $"{Name} hits for {damage}.";
                        }
                    }
                    """,
                ExpectedOutput = "Bram hits for 34.\nBram hits for 14.",
                MustContain = ["static int Crit(int damage, bool isCritical)", "static int AfterArmour(int damage, int armour)"],
                MustNotContain = ["static string Line"],
                Hint = "Read each body. If everything in it is a parameter, a constant or a static member, it can be static. Name means this.Name.",
                Solution = """
                    var bram = new Hero("Bram");
                    bram.Report(20, 6, critical: true);
                    bram.Report(20, 6, critical: false);

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public void Report(int roll, int foeArmour, bool critical)
                        {
                            int dealt = AfterArmour(Crit(roll, critical), foeArmour);
                            Console.WriteLine(Line(dealt));

                            static int Crit(int damage, bool isCritical) => isCritical ? damage * 2 : damage;

                            static int AfterArmour(int damage, int armour) => Math.Max(1, damage - armour);

                            string Line(int damage) => $"{Name} hits for {damage}.";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Check once, then recurse",
                Prompt = """
                    `XpToReach` checks its level once, then hands over to two recursive static local functions. Write them at the end of the method:

                    - `static int Step(int target)`: the XP to go from level target − 1 to level target. It's 165 for level 2, and each later step is 10% more than the one before, rounded down: `Step(target - 1) * 110 / 100`.
                    - `static int Total(int target)`: the XP from level 1 to level target. It's 0 for level 1, otherwise `Total(target - 1) + Step(target)`.

                    It should print:

                    ```
                    Level 2: 165 XP
                    Level 3: 346 XP
                    Level 5: 763 XP
                    ```
                    """,
                StarterCode = """
                    int[] levels = [2, 3, 5];
                    foreach (int level in levels)
                    {
                        Console.WriteLine($"Level {level}: {Progression.XpToReach(level)} XP");
                    }

                    static class Progression
                    {
                        public static int XpToReach(int level)
                        {
                            if (level < 1)
                            {
                                throw new ArgumentOutOfRangeException(nameof(level), "Levels start at 1.");
                            }
                            return Total(level);

                            // Write Total and Step here.
                        }
                    }
                    """,
                ExpectedOutput = "Level 2: 165 XP\nLevel 3: 346 XP\nLevel 5: 763 XP",
                MustContain = ["static int Total(int target)", "static int Step(int target)"],
                MustNotContain = ["346", "763", "181"],
                Hint = "Each is one line with the conditional operator: target == 2 ? 165 : Step(target - 1) * 110 / 100, and target == 1 ? 0 : Total(target - 1) + Step(target).",
                Solution = """
                    int[] levels = [2, 3, 5];
                    foreach (int level in levels)
                    {
                        Console.WriteLine($"Level {level}: {Progression.XpToReach(level)} XP");
                    }

                    static class Progression
                    {
                        public static int XpToReach(int level)
                        {
                            if (level < 1)
                            {
                                throw new ArgumentOutOfRangeException(nameof(level), "Levels start at 1.");
                            }
                            return Total(level);

                            static int Total(int target) => target == 1 ? 0 : Total(target - 1) + Step(target);

                            static int Step(int target) => target == 2 ? 165 : Step(target - 1) * 110 / 100;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "One round, step by step",
                Prompt = """
                    `Attack` resolves one swing and reads like a summary. Write its four steps as static local functions at the end of the method:

                    - `static bool Hits(int d20, int defence)`: true when the roll is at least the foe's defence.
                    - `static int Damage(int power, int d20)`: the power plus half the roll, rounded down.
                    - `static int AfterArmour(int damage, int armour)`: the damage minus the armour, but at least 1.
                    - `static string Verb(int amount, int maxHealth)`: the damage as a percentage of the foe's maximum health, rounded down: 20 or more is `cleaves`, 10 or more is `bites into`, and anything less is `grazes`.

                    It should print:

                    ```
                    Bram cleaves the Grey wolf - 18 damage. Grey wolf: 62/80
                    Bram swings wide. Grey wolf: 62/80
                    Bram bites into the Grey wolf - 14 damage. Grey wolf: 48/80
                    Bram grazes the Hollow knight - 4 damage. Hollow knight: 116/120
                    ```
                    """,
                StarterCode = """
                    var bram = new Hero("Bram", 12);
                    var wolf = new Foe("Grey wolf", 80, 4, 6);
                    var knight = new Foe("Hollow knight", 120, 12, 8);

                    Console.WriteLine(bram.Attack(wolf, 20));
                    Console.WriteLine(bram.Attack(wolf, 3));
                    Console.WriteLine(bram.Attack(wolf, 13));
                    Console.WriteLine(bram.Attack(knight, 9));

                    class Foe(string name, int maxHealth, int armour, int defence)
                    {
                        public string Name { get; } = name;

                        public int MaxHealth { get; } = maxHealth;

                        public int Health { get; private set; } = maxHealth;

                        public int Armour { get; } = armour;

                        public int Defence { get; } = defence;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);
                    }

                    class Hero(string name, int might)
                    {
                        public string Name { get; } = name;

                        public int Might { get; } = might;

                        public string Attack(Foe foe, int roll)
                        {
                            if (!Hits(roll, foe.Defence))
                            {
                                return $"{Name} swings wide. {foe.Name}: {foe.Health}/{foe.MaxHealth}";
                            }

                            int dealt = AfterArmour(Damage(Might, roll), foe.Armour);
                            foe.TakeDamage(dealt);
                            return $"{Name} {Verb(dealt, foe.MaxHealth)} the {foe.Name} - {dealt} damage. {foe.Name}: {foe.Health}/{foe.MaxHealth}";

                            // Write Hits, Damage, AfterArmour and Verb here.
                        }
                    }
                    """,
                ExpectedOutput = "Bram cleaves the Grey wolf - 18 damage. Grey wolf: 62/80\nBram swings wide. Grey wolf: 62/80\nBram bites into the Grey wolf - 14 damage. Grey wolf: 48/80\nBram grazes the Hollow knight - 4 damage. Hollow knight: 116/120",
                MustContain = ["static bool Hits(int d20, int defence)", "static int Damage(int power, int d20)", "static int AfterArmour(int damage, int armour)", "static string Verb(int amount, int maxHealth)"],
                Hint = "Verb can switch on amount * 100 / maxHealth with relational patterns: >= 20 => \"cleaves\", >= 10 => \"bites into\", _ => \"grazes\". Integer division rounds down for you.",
                Solution = """
                    var bram = new Hero("Bram", 12);
                    var wolf = new Foe("Grey wolf", 80, 4, 6);
                    var knight = new Foe("Hollow knight", 120, 12, 8);

                    Console.WriteLine(bram.Attack(wolf, 20));
                    Console.WriteLine(bram.Attack(wolf, 3));
                    Console.WriteLine(bram.Attack(wolf, 13));
                    Console.WriteLine(bram.Attack(knight, 9));

                    class Foe(string name, int maxHealth, int armour, int defence)
                    {
                        public string Name { get; } = name;

                        public int MaxHealth { get; } = maxHealth;

                        public int Health { get; private set; } = maxHealth;

                        public int Armour { get; } = armour;

                        public int Defence { get; } = defence;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);
                    }

                    class Hero(string name, int might)
                    {
                        public string Name { get; } = name;

                        public int Might { get; } = might;

                        public string Attack(Foe foe, int roll)
                        {
                            if (!Hits(roll, foe.Defence))
                            {
                                return $"{Name} swings wide. {foe.Name}: {foe.Health}/{foe.MaxHealth}";
                            }

                            int dealt = AfterArmour(Damage(Might, roll), foe.Armour);
                            foe.TakeDamage(dealt);
                            return $"{Name} {Verb(dealt, foe.MaxHealth)} the {foe.Name} - {dealt} damage. {foe.Name}: {foe.Health}/{foe.MaxHealth}";

                            static bool Hits(int d20, int defence) => d20 >= defence;

                            static int Damage(int power, int d20) => power + d20 / 2;

                            static int AfterArmour(int damage, int armour) => Math.Max(1, damage - armour);

                            static string Verb(int amount, int maxHealth) => (amount * 100 / maxHealth) switch
                            {
                                >= 20 => "cleaves",
                                >= 10 => "bites into",
                                _ => "grazes",
                            };
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.5.d1",
                Prompt = "This should print `Grey wolf: bloodied`. The compiler says **CS8422**: A static local function cannot contain a reference to 'this' or 'base'. Keep `Condition` static.",
                BrokenCode = """
                    var wolf = new Foe("Grey wolf", 30, 70);
                    Console.WriteLine(wolf.Describe());

                    class Foe(string name, int health, int maxHealth)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;

                        public int MaxHealth { get; } = maxHealth;

                        public string Describe()
                        {
                            return $"{Name}: {Condition()}";

                            static string Condition() => (Health * 100 / MaxHealth) switch
                            {
                                >= 75 => "unhurt",
                                >= 40 => "bloodied",
                                _ => "staggering",
                            };
                        }
                    }
                    """,
                ExpectedOutput = "Grey wolf: bloodied",
                Hint = "Health and MaxHealth belong to the foe. Give Condition two parameters, such as int current and int max, and pass the properties in from Describe.",
                Solution = """
                    var wolf = new Foe("Grey wolf", 30, 70);
                    Console.WriteLine(wolf.Describe());

                    class Foe(string name, int health, int maxHealth)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;

                        public int MaxHealth { get; } = maxHealth;

                        public string Describe()
                        {
                            return $"{Name}: {Condition(Health, MaxHealth)}";

                            static string Condition(int current, int max) => (current * 100 / max) switch
                            {
                                >= 75 => "unhurt",
                                >= 40 => "bloodied",
                                _ => "staggering",
                            };
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.5.d2",
                Prompt = "A rest heals 25% of maximum health, so Ayla should go from 60 to 97: `Ayla rests: 97/150`. It prints `Ayla rests: 60/150`.",
                BrokenCode = """
                    var ayla = new Hero("Ayla", 60, 150);
                    Console.WriteLine(ayla.Rest());

                    class Hero(string name, int health, int maxHealth)
                    {
                        public string Name { get; } = name;

                        public int Health { get; private set; } = health;

                        public int MaxHealth { get; } = maxHealth;

                        public string Rest()
                        {
                            Health = Heal(MaxHealth, Health);
                            return $"{Name} rests: {Health}/{MaxHealth}";

                            static int Heal(int current, int max) => Math.Min(max, current + max * 25 / 100);
                        }
                    }
                    """,
                ExpectedOutput = "Ayla rests: 97/150",
                Hint = "A static local function's header lists everything it works from. Read the header, then read the call: are the arguments in the same order? Named arguments (lesson 1.7.10) make the call impossible to get wrong.",
                Solution = """
                    var ayla = new Hero("Ayla", 60, 150);
                    Console.WriteLine(ayla.Rest());

                    class Hero(string name, int health, int maxHealth)
                    {
                        public string Name { get; } = name;

                        public int Health { get; private set; } = health;

                        public int MaxHealth { get; } = maxHealth;

                        public string Rest()
                        {
                            Health = Heal(current: Health, max: MaxHealth);
                            return $"{Name} rests: {Health}/{MaxHealth}";

                            static int Heal(int current, int max) => Math.Min(max, current + max * 25 / 100);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Inside an instance method, what can an ordinary local function reach that a static one can't?",
                null,
                ["The method's variables and the object itself", "Its own parameters", "Itself, for recursion", "Constants"],
                0,
                "A static local function can't capture the method's locals (CS8421) or this (CS8422). Its parameters, recursion and constants are all fine."),
            new QuizQuestion(
                "What does **CS8422** mean?",
                null,
                ["A static local function used this or base, perhaps through a field, property or method", "A static local function used a local variable of the method around it", "Two local functions have the same name", "A static method called an instance method"],
                0,
                "Health inside a static local function means this.Health, and a static function has no this. Pass the value in."),
            new QuizQuestion(
                "Which of these can a static local function use?",
                null,
                ["A static field of the class", "A property of the object", "A local variable of the method around it", "this"],
                0,
                "Static members belong to the class, not to an object or a call, so there's nothing to capture."),
            new QuizQuestion(
                "A local function captures nothing. What does adding `static` change in the compiled program?",
                null,
                ["Nothing: the compiler already makes it a static method. static is a promise the compiler keeps checking", "It runs about twice as fast", "It moves the function onto the heap", "It lets code outside the method call it"],
                0,
                "The value of static is the promise: if anyone later makes the function reach outside, the compiler stops them."),
            new QuizQuestion(
                "A helper works with three of the object's properties, and four methods need it. Where should it live?",
                null,
                ["As a private method of the class", "As a static local function copied into each method", "As a static local function with no parameters", "As an ordinary local function in the first method"],
                0,
                "A local function belongs to one method. A helper that several methods share, and that works with the object, is a private method."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.5.c1", "In an instance method, what can't a static local function use?", "The object: its fields, properties, methods, this and base (CS8422). Nor the method's own locals and parameters (CS8421)."),
            new RecapCard("2.12.5.c2", "What can a static local function use?", "Its parameters and locals, constants (including const locals around it), the class's static members, and other static local functions."),
            new RecapCard("2.12.5.c3", "When is a helper best as a static local function?", "When only one method needs it and it can work from its parameters alone. If several methods need it, make it a private method."),
        ],
    };

    private static LessonContent OrganisingCodeAcrossFiles() => new()
    {
        LessonId = "2.12.6",
        Concept = """
            Every program in this course so far has been one file. Real programs aren't. Emberfall will have hundreds of types, and a single file holding all of them would be impossible to find your way around. C# projects spread their code across many **source files** in folders, and a few conventions make any project easy to navigate, whoever wrote it.

            Think of a library. Every book on one long shelf would technically work. But a library has sections, the shelves have labels, and every book has a number on its spine, so anyone can find anything. Folders, files and namespaces are your code's sections, labels and spine numbers.

            **One type per file.** Each main type gets its own file, named after the type: `Hero` lives in `Hero.cs`, and `Weapon` in `Weapon.cs`. A nested type stays in its outer type's file, and a small enum or record used by only one class often shares that class's file too.

            **Folders by feature.** Group files by what they're about: `Combat/`, `Items/`, `Quests/`, `World/`. Grouping by feature (everything about combat together) usually beats grouping by kind (all the enums together), because a change to one feature then stays in one folder.

            **Namespaces follow folders.** A file in `Items/` starts with `namespace Emberfall.Items;`, so a type's full name tells you where its file is. The compiler doesn't check this. It's a convention, but .NET's code-style rules flag a mismatch (**IDE0130**), and every C# developer expects it:

            ```
            Program.cs                top-level statements
            GlobalUsings.cs           global using Emberfall.Items; and so on
            Heroes/Hero.cs            namespace Emberfall.Heroes;
            Heroes/Hero.Combat.cs     the combat piece of partial class Hero
            Items/Weapon.cs           namespace Emberfall.Items;
            Items/Rarity.cs           namespace Emberfall.Items;
            ```

            **What a file boundary changes, and what it doesn't.** All the files in a project are compiled together, as one program, in no particular order, so a type in one file can use a type in any other. But a few things belong to a single file:

            - **using directives** apply only to the file they're in. Add `using Emberfall.Items;` to each file that needs it, or write `global using Emberfall.Items;` once (lesson 1.18.6) for the namespaces nearly every file uses.
            - A **file-scoped namespace** covers only its own file.
            - A `file` type (lesson 2.4.3) can only be used in its own file.
            - Only one file can have **top-level statements**, usually `Program.cs`.

            **Bigger types, more files.** A partial class can be split across files (lesson 2.12.3): `Hero.cs` for its data, `Hero.Combat.cs` for its combat members. The dot in the second name is a convention meaning "another piece of `Hero`". Every piece must be in the same namespace, or it's a different class.

            **Same name, two namespaces.** `Emberfall.Items.Shield` is a piece of gear and `Emberfall.Spells.Shield` is a spell. A file that brings in both namespaces can't say plain `Shield`. Write the full name, or give one an alias (lesson 1.18.5): `using Ward = Emberfall.Spells.Shield;`.

            **Projects and solutions.** A **project** (a `.csproj` file and the folder around it) builds one assembly. Big programs are several projects grouped in a **solution**: perhaps `Emberfall.Core` for the rules, with no screens at all, and `Emberfall.App` for the pages. That's unit 10.8.

            **In Sharpen,** a project can hold many files. In the editor, tap **New file** (the + beside the file tabs) and name it `Hero.cs`, or include a folder: `Items/Weapon.cs`. Every code file in the project is compiled together when you run it. Lesson exercises are still single files, so this lesson shows each "file" as a block namespace with a comment naming its path.

            **Errors to know:**

            - **CS0246**: The type or namespace name 'Weapon' could not be found (are you missing a using directive or an assembly reference?). The type is in another namespace, and this file has no `using` for it.
            - **CS0104**: 'Shield' is an ambiguous reference between 'Emberfall.Items.Shield' and 'Emberfall.Spells.Shield'.
            - **CS0234**: The type or namespace name 'Ledger' does not exist in the namespace 'Emberfall.Items'. Often a full name that still points at a type's old home.
            - **CS8802**: Only one compilation unit can have top-level statements. A **compilation unit** is the compiler's name for one source file.
            """,
        UnderTheHood = """
            **Files are only for you.** The compiler reads each file into its own syntax tree, then gathers the declarations from every tree before it checks a single method body. That's why order never matters: a type in `Z.cs` can use one in `A.cs`, and the other way round. Partial pieces from different files are joined at this stage (lesson 2.12.3).

            **Namespaces are part of the name.** In the compiled assembly there are no folders, and a namespace isn't a thing of its own: it's the front part of each type's full name. The metadata simply records a type called `Emberfall.Items.Weapon`. Two types may share a short name as long as their full names differ.

            **using leaves no trace.** A `using` directive only changes how the compiler reads short names in that file. Once the names are resolved, it's gone: the assembly contains full names only, so a file with fewer usings compiles to exactly the same thing.

            **Where namespaces come from.** A project's `RootNamespace` setting (by default, the project's name) is the namespace new files start with, and editors add the folder path to it. IDE0130 compares a file's namespace with that same root-plus-folders rule.

            **Implicit usings.** In a .NET project, the implicit usings of lesson 1.18.6 are a hidden file of `global using` lines that the build writes when the project file says `<ImplicitUsings>enable</ImplicitUsings>`. Sharpen does the same: every program is compiled together with a file of its own that holds those `global using` lines.

            **Style checkers.** Many teams turn the conventions into rules. The StyleCop analyzers, for example, can warn when a file holds more than one type (SA1402) or when its name doesn't match its first type (SA1649).
            """,
        Examples =
        [
            new WorkedExample(
                "Three files, shown as one",
                """
                using Emberfall.Heroes;
                using Emberfall.Items;

                var staff = new Weapon("Ashwood staff", 43);
                var ayla = new Hero("Ayla", staff);
                Console.WriteLine(ayla.Describe());

                // Heroes/Hero.cs
                namespace Emberfall.Heroes
                {
                    public class Hero(string name, Weapon equipped)
                    {
                        public string Name { get; } = name;

                        public Weapon Equipped { get; } = equipped;

                        public string Describe() => $"{Name} wields the {Equipped.Name} ({Equipped.Power} power).";
                    }
                }

                // Items/Weapon.cs
                namespace Emberfall.Items
                {
                    public record Weapon(string Name, int Power);
                }
                """,
                """
                It prints `Ayla wields the Ashwood staff (43 power).`

                - In a real project these are three files. The first six lines are `Program.cs`, and each namespace block is a file of its own.
                - In one file, the usings at the top apply to the whole file, which is why `Hero` can use `Weapon`. As separate files, `Hero.cs` would need its own `using Emberfall.Items;`, and would use the file-scoped form:

                ```
                using Emberfall.Items;

                namespace Emberfall.Heroes;

                public class Hero(string name, Weapon equipped)
                {
                    ...
                }
                ```

                - The comments name each file's path, and each namespace matches its folder.

                Delete `using Emberfall.Items;` and read the errors: CS0246, everywhere `Weapon` is named.
                """),
            new WorkedExample(
                "Two bolts",
                """
                using Emberfall.Items;
                using Lightning = Emberfall.Spells.Bolt;

                var quiver = new Bolt("Iron-tipped bolt", 20);
                var spell = new Lightning("Storm bolt", 12);
                Console.WriteLine($"Quiver: {quiver.Count} of {quiver.Name}");
                Console.WriteLine($"Spell: {spell.Name} for {spell.ManaCost} mana");
                Console.WriteLine(new Emberfall.Spells.Bolt("Frost bolt", 9).Name);

                // Items/Bolt.cs
                namespace Emberfall.Items
                {
                    public record Bolt(string Name, int Count);
                }

                // Spells/Bolt.cs
                namespace Emberfall.Spells
                {
                    public record Bolt(string Name, int ManaCost);
                }
                """,
                """
                It prints:

                ```
                Quiver: 20 of Iron-tipped bolt
                Spell: Storm bolt for 12 mana
                Frost bolt
                ```

                - Both namespaces have a `Bolt`. That's fine: their full names differ.
                - `using Emberfall.Items;` makes plain `Bolt` mean the crossbow bolt. The alias makes `Lightning` mean the spell, in this file only.
                - The last line uses a full name, which always works and needs no using at all.

                Replace the alias line with `using Emberfall.Spells;`. Now plain `Bolt` could mean either, so the compiler says CS0104, and `Lightning` no longer means anything at all.
                """),
            new WorkedExample(
                "A file of its own",
                """
                namespace Emberfall.Travel;

                public static class Program
                {
                    public static void Main()
                    {
                        var stone = new Waystone("Ashen ridge", 3);
                        Console.WriteLine(stone.Describe());
                    }
                }

                public record Waystone(string Place, int Charges)
                {
                    public string Describe() => $"The waystone at {Place} hums. {Charges} charges left.";
                }
                """,
                """
                It prints `The waystone at Ashen ridge hums. 3 charges left.`

                - `namespace Emberfall.Travel;` is file-scoped: it covers everything below it, with no braces and one less level of indentation. Most files in a real project start like this, after their usings.
                - A file-scoped namespace can't share a file with top-level statements (lesson 1.18.4), so this program starts in `Main` instead.
                - In a project, `Waystone` would have its own file, `Travel/Waystone.cs`, beginning with the same namespace line.

                Remove the semicolon from the first line and wrap everything below it in braces. It runs the same: the block form and the file-scoped form mean exactly the same thing.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var potion = new Potion("Healing draught", 40);
                Console.WriteLine(potion.Name);

                namespace Emberfall.Items
                {
                    public record Potion(string Name, int Heals);
                }
                """,
                "What does the compiler say?",
                ["Error CS0246: Potion can't be found without using Emberfall.Items", "Nothing: it prints Healing draught", "Error CS0104: Potion is ambiguous", "Error CS8802"],
                0,
                "Potion's full name is Emberfall.Items.Potion. Without a using or the full name, the short name isn't found."),
            new PredictQuestion(
                """
                Emberfall.Combat.Arena.Open();

                namespace Emberfall
                {
                    public record Hero(string Name);
                }

                namespace Emberfall.Combat
                {
                    public static class Arena
                    {
                        public static void Open() => Console.WriteLine(new Hero("Bram").Name + " enters the arena.");
                    }
                }
                """,
                "What does this print?",
                ["Bram enters the arena.", "Error CS0246: Arena needs using Emberfall; to see Hero", "Hero { Name = Bram } enters the arena.", "Error CS0104"],
                0,
                "Code inside Emberfall.Combat also searches the namespaces around it: Emberfall, then the global namespace. So Hero is found with no using."),
            new PredictQuestion(
                """
                using Emberfall.Items;
                using Emberfall.Spells;

                var shield = new Shield("Oak buckler");
                Console.WriteLine(shield.Name);

                namespace Emberfall.Items
                {
                    public record Shield(string Name);
                }

                namespace Emberfall.Spells
                {
                    public record Shield(string Name);
                }
                """,
                "What does the compiler say?",
                ["Error CS0104: Shield is ambiguous", "Nothing: it prints Oak buckler, using the first using", "Nothing: it prints Oak buckler, using the last using", "Error CS0101: Shield is declared twice"],
                0,
                "Neither using wins. Two types with the same short name are fine, but the file must say which one it means."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Shelve the types",
                Prompt = "Put each record in the namespace that matches its folder: `Sword` in `Emberfall.Items` and `Wolf` in `Emberfall.Foes`. Use block namespaces with braces, since this file has top-level statements. Then add a `using` for each namespace at the top. It should still print `The Iron sword deals 12 to the Grey wolf.`.",
                StarterCode = """
                    var sword = new Sword("Iron sword", 12);
                    var wolf = new Wolf("Grey wolf", 30);
                    Console.WriteLine($"The {sword.Name} deals {sword.Damage} to the {wolf.Name}.");

                    // Items/Sword.cs
                    public record Sword(string Name, int Damage);

                    // Foes/Wolf.cs
                    public record Wolf(string Name, int Health);
                    """,
                ExpectedOutput = "The Iron sword deals 12 to the Grey wolf.",
                MustContain = ["namespace Emberfall.Items", "namespace Emberfall.Foes", "using Emberfall.Items;", "using Emberfall.Foes;"],
                Hint = "Each record goes inside namespace Emberfall.Items { ... } or namespace Emberfall.Foes { ... }. The usings go above the first statement.",
                Solution = """
                    using Emberfall.Foes;
                    using Emberfall.Items;

                    var sword = new Sword("Iron sword", 12);
                    var wolf = new Wolf("Grey wolf", 30);
                    Console.WriteLine($"The {sword.Name} deals {sword.Damage} to the {wolf.Name}.");

                    // Items/Sword.cs
                    namespace Emberfall.Items
                    {
                        public record Sword(string Name, int Damage);
                    }

                    // Foes/Wolf.cs
                    namespace Emberfall.Foes
                    {
                        public record Wolf(string Name, int Health);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The missing using",
                Prompt = "The compiler says **CS0246**: The type or namespace name 'Quest' could not be found. `Quest` lives in `Emberfall.Quests`. Add the `using` it needs. It should print `Z01-Q004: Light the beacon (70 XP)`.",
                StarterCode = """
                    var quest = new Quest("Z01-Q004", "Light the beacon", 70);
                    Console.WriteLine(quest.Describe());

                    // Quests/Quest.cs
                    namespace Emberfall.Quests
                    {
                        public record Quest(string Id, string Title, int Xp)
                        {
                            public string Describe() => $"{Id}: {Title} ({Xp} XP)";
                        }
                    }
                    """,
                ExpectedOutput = "Z01-Q004: Light the beacon (70 XP)",
                MustContain = ["using Emberfall.Quests;"],
                Hint = "A using directive names a namespace, not a type, and goes on the very first line.",
                Solution = """
                    using Emberfall.Quests;

                    var quest = new Quest("Z01-Q004", "Light the beacon", 70);
                    Console.WriteLine(quest.Describe());

                    // Quests/Quest.cs
                    namespace Emberfall.Quests
                    {
                        public record Quest(string Id, string Title, int Xp)
                        {
                            public string Describe() => $"{Id}: {Title} ({Xp} XP)";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Two shields",
                Prompt = "Both namespaces have a `Shield`, so plain `Shield` is error **CS0104**: 'Shield' is an ambiguous reference between 'Emberfall.Items.Shield' and 'Emberfall.Spells.Shield'. Replace `using Emberfall.Spells;` with an alias, `using Ward = Emberfall.Spells.Shield;`, so `Shield` means the gear and `Ward` means the spell. It should print `Oak buckler blocks 6.` and `Ember ward lasts 3 rounds.`.",
                StarterCode = """
                    using Emberfall.Items;
                    using Emberfall.Spells;

                    var buckler = new Shield("Oak buckler", 6);
                    var ward = new Ward("Ember ward", 3);
                    Console.WriteLine($"{buckler.Name} blocks {buckler.Block}.");
                    Console.WriteLine($"{ward.Name} lasts {ward.Rounds} rounds.");

                    // Items/Shield.cs
                    namespace Emberfall.Items
                    {
                        public record Shield(string Name, int Block);
                    }

                    // Spells/Shield.cs
                    namespace Emberfall.Spells
                    {
                        public record Shield(string Name, int Rounds);
                    }
                    """,
                ExpectedOutput = "Oak buckler blocks 6.\nEmber ward lasts 3 rounds.",
                MustContain = ["using Ward = Emberfall.Spells.Shield;"],
                MustNotContain = ["using Emberfall.Spells;"],
                Hint = "An alias names one type, so it brings in nothing else from Emberfall.Spells, and the clash disappears.",
                Solution = """
                    using Emberfall.Items;
                    using Ward = Emberfall.Spells.Shield;

                    var buckler = new Shield("Oak buckler", 6);
                    var ward = new Ward("Ember ward", 3);
                    Console.WriteLine($"{buckler.Name} blocks {buckler.Block}.");
                    Console.WriteLine($"{ward.Name} lasts {ward.Rounds} rounds.");

                    // Items/Shield.cs
                    namespace Emberfall.Items
                    {
                        public record Shield(string Name, int Block);
                    }

                    // Spells/Shield.cs
                    namespace Emberfall.Spells
                    {
                        public record Shield(string Name, int Rounds);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e4",
                Tier = ExerciseTier.Core,
                Title = "A full name for a one-off",
                Prompt = "`Tome` lives in `Emberfall.Lore`, and this program names it only once. Instead of adding a `using`, write its full name where it's created: `new Emberfall.Lore.Tome(...)`. It should print `You find The Ashen Accord, written in the year 1204.`.",
                StarterCode = """
                    var tome = new Tome("The Ashen Accord", 1204);
                    Console.WriteLine($"You find {tome.Title}, written in the year {tome.Year}.");

                    // Lore/Tome.cs
                    namespace Emberfall.Lore
                    {
                        public record Tome(string Title, int Year);
                    }
                    """,
                ExpectedOutput = "You find The Ashen Accord, written in the year 1204.",
                MustContain = ["new Emberfall.Lore.Tome("],
                MustNotContain = ["using Emberfall.Lore"],
                Hint = "A full name is the namespace, a dot and the type. var still works: the compiler knows the type from the right-hand side.",
                Solution = """
                    var tome = new Emberfall.Lore.Tome("The Ashen Accord", 1204);
                    Console.WriteLine($"You find {tome.Title}, written in the year {tome.Year}.");

                    // Lore/Tome.cs
                    namespace Emberfall.Lore
                    {
                        public record Tome(string Title, int Year);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Global usings first",
                Prompt = "Every file in this project will need `Emberfall.Heroes` and `Emberfall.Items`, so bring them in with `global using Emberfall.Heroes;` and `global using Emberfall.Items;`. Global usings must come before every ordinary using, the alias included, or it's **CS8915**. It should print `Ayla raises the Ashwood staff and casts Ember ward.`.",
                StarterCode = """
                    using Ward = Emberfall.Spells.Shield;

                    var ayla = new Hero("Ayla");
                    var staff = new Weapon("Ashwood staff", 43);
                    var ward = new Ward("Ember ward", 3);
                    Console.WriteLine($"{ayla.Name} raises the {staff.Name} and casts {ward.Name}.");

                    // Heroes/Hero.cs
                    namespace Emberfall.Heroes
                    {
                        public record Hero(string Name);
                    }

                    // Items/Weapon.cs
                    namespace Emberfall.Items
                    {
                        public record Weapon(string Name, int Power);
                    }

                    // Spells/Shield.cs
                    namespace Emberfall.Spells
                    {
                        public record Shield(string Name, int Rounds);
                    }
                    """,
                ExpectedOutput = "Ayla raises the Ashwood staff and casts Ember ward.",
                MustContain = ["global using Emberfall.Heroes;", "global using Emberfall.Items;"],
                Hint = "In a real project, the two global usings would sit in a file of their own, such as GlobalUsings.cs. Here, put them on the first two lines.",
                Solution = """
                    global using Emberfall.Heroes;
                    global using Emberfall.Items;
                    using Ward = Emberfall.Spells.Shield;

                    var ayla = new Hero("Ayla");
                    var staff = new Weapon("Ashwood staff", 43);
                    var ward = new Ward("Ember ward", 3);
                    Console.WriteLine($"{ayla.Name} raises the {staff.Name} and casts {ward.Name}.");

                    // Heroes/Hero.cs
                    namespace Emberfall.Heroes
                    {
                        public record Hero(string Name);
                    }

                    // Items/Weapon.cs
                    namespace Emberfall.Items
                    {
                        public record Weapon(string Name, int Power);
                    }

                    // Spells/Shield.cs
                    namespace Emberfall.Spells
                    {
                        public record Shield(string Name, int Rounds);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A file of its own",
                Prompt = "Rewrite this program the way a file in a bigger project's `Inns/` folder would look: the file-scoped namespace `namespace Emberfall.Inns;` first, then `public static class Program` with `public static void Main()` holding the two statements, then the record, made `public`. A file-scoped namespace can't share a file with top-level statements, which is why `Main` comes back. It should still print `The Sleepy Boar: a bed for 1 gold a night.`.",
                StarterCode = """
                    var inn = new Inn("The Sleepy Boar", 1);
                    Console.WriteLine(inn.Describe());

                    record Inn(string Name, int PricePerNight)
                    {
                        public string Describe() => $"{Name}: a bed for {PricePerNight} gold a night.";
                    }
                    """,
                ExpectedOutput = "The Sleepy Boar: a bed for 1 gold a night.",
                MustContain = ["namespace Emberfall.Inns;", "static void Main()", "public record Inn"],
                Hint = "The namespace line ends with a semicolon and has no braces. Main's body is the two statements, unchanged.",
                Solution = """
                    namespace Emberfall.Inns;

                    public static class Program
                    {
                        public static void Main()
                        {
                            var inn = new Inn("The Sleepy Boar", 1);
                            Console.WriteLine(inn.Describe());
                        }
                    }

                    public record Inn(string Name, int PricePerNight)
                    {
                        public string Describe() => $"{Name}: a bed for {PricePerNight} gold a night.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The combat file",
                Prompt = "`Hero.cs` holds the hero's data. Write the second file, `Hero.Combat.cs`, under its comment: a `namespace Emberfall.Heroes` block holding `public partial class Hero` with `public void TakeHit(int damage)`, never below 0, and `public void Drink(int healing)`, never above the maximum. Both pieces must be in the same namespace to be one class. It should print `Ayla: 135/150`.",
                StarterCode = """
                    using Emberfall.Heroes;

                    var ayla = new Hero("Ayla", 150);
                    ayla.TakeHit(40);
                    ayla.Drink(25);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth}");

                    // Heroes/Hero.cs
                    namespace Emberfall.Heroes
                    {
                        public partial class Hero(string name, int maxHealth)
                        {
                            public string Name { get; } = name;

                            public int MaxHealth { get; } = maxHealth;

                            public int Health { get; private set; } = maxHealth;
                        }
                    }

                    // Heroes/Hero.Combat.cs
                    """,
                ExpectedOutput = "Ayla: 135/150",
                MustContain = ["public void TakeHit(int damage)", "public void Drink(int healing)"],
                Hint = "The second piece starts public partial class Hero with nothing after the name: only one piece may have the primary constructor's parameters. Math.Max and Math.Min keep health in range.",
                Solution = """
                    using Emberfall.Heroes;

                    var ayla = new Hero("Ayla", 150);
                    ayla.TakeHit(40);
                    ayla.Drink(25);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth}");

                    // Heroes/Hero.cs
                    namespace Emberfall.Heroes
                    {
                        public partial class Hero(string name, int maxHealth)
                        {
                            public string Name { get; } = name;

                            public int MaxHealth { get; } = maxHealth;

                            public int Health { get; private set; } = maxHealth;
                        }
                    }

                    // Heroes/Hero.Combat.cs
                    namespace Emberfall.Heroes
                    {
                        public partial class Hero
                        {
                            public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                            public void Drink(int healing) => Health = Math.Min(MaxHealth, Health + healing);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Tidy the camp",
                Prompt = """
                    This file has grown messy. Organise it the way a real project would, one file per type, shown as one block namespace per file:

                    - `Hero` in `namespace Emberfall.Heroes`, under the comment `// Heroes/Hero.cs`.
                    - `Potion` in `namespace Emberfall.Items`, under `// Items/Potion.cs`.
                    - `Campfire` in `namespace Emberfall.Camp`, under `// Camp/Campfire.cs`.
                    - The rest rule belongs to the campfire's file alone. Move the 25 into a `file static class RestRules` with `public const int HealPercent = 25;`, beside `Campfire` in the same namespace, and use `RestRules.HealPercent`.
                    - Add the usings the top-level code needs.

                    The output must stay:

                    ```
                    Ayla: 131/150
                    Logs left: 2
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 54, 150);
                    var draught = new Potion("Healing draught", 40);
                    var fire = new Campfire(3);

                    fire.Rest(ayla);
                    ayla.Drink(draught);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth}");
                    Console.WriteLine($"Logs left: {fire.Logs}");

                    public class Hero(string name, int health, int maxHealth)
                    {
                        public string Name { get; } = name;

                        public int Health { get; private set; } = health;

                        public int MaxHealth { get; } = maxHealth;

                        public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);

                        public void Drink(Potion potion) => Heal(potion.Heals);
                    }

                    public record Potion(string Name, int Heals);

                    public class Campfire(int logs)
                    {
                        public int Logs { get; private set; } = logs;

                        public void Rest(Hero hero)
                        {
                            Logs--;
                            hero.Heal(hero.MaxHealth * 25 / 100);
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 131/150\nLogs left: 2",
                MustContain = ["namespace Emberfall.Heroes", "namespace Emberfall.Items", "namespace Emberfall.Camp", "// Heroes/Hero.cs", "// Items/Potion.cs", "// Camp/Campfire.cs", "file static class RestRules", "RestRules.HealPercent"],
                MustNotContain = ["* 25"],
                Hint = "In one file, usings at the top cover every namespace block below them, so Hero can still see Potion and Campfire can still see Hero. A file type can be used inside methods in its own file.",
                Solution = """
                    using Emberfall.Camp;
                    using Emberfall.Heroes;
                    using Emberfall.Items;

                    var ayla = new Hero("Ayla", 54, 150);
                    var draught = new Potion("Healing draught", 40);
                    var fire = new Campfire(3);

                    fire.Rest(ayla);
                    ayla.Drink(draught);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth}");
                    Console.WriteLine($"Logs left: {fire.Logs}");

                    // Heroes/Hero.cs
                    namespace Emberfall.Heroes
                    {
                        public class Hero(string name, int health, int maxHealth)
                        {
                            public string Name { get; } = name;

                            public int Health { get; private set; } = health;

                            public int MaxHealth { get; } = maxHealth;

                            public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);

                            public void Drink(Potion potion) => Heal(potion.Heals);
                        }
                    }

                    // Items/Potion.cs
                    namespace Emberfall.Items
                    {
                        public record Potion(string Name, int Heals);
                    }

                    // Camp/Campfire.cs
                    namespace Emberfall.Camp
                    {
                        public class Campfire(int logs)
                        {
                            public int Logs { get; private set; } = logs;

                            public void Rest(Hero hero)
                            {
                                Logs--;
                                hero.Heal(hero.MaxHealth * RestRules.HealPercent / 100);
                            }
                        }

                        file static class RestRules
                        {
                            public const int HealPercent = 25;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.6.d1",
                Prompt = "This should print `Bram: 125/160`. The compiler says **CS1061**: 'Hero' does not contain a definition for 'TakeHit', and **CS0103**: The name 'Health' does not exist in the current context, inside `Hero.Combat.cs`.",
                BrokenCode = """
                    using Emberfall.Heroes;

                    var bram = new Hero("Bram", 160);
                    bram.TakeHit(35);
                    Console.WriteLine($"{bram.Name}: {bram.Health}/160");

                    // Heroes/Hero.cs
                    namespace Emberfall.Heroes
                    {
                        public partial class Hero(string name, int health)
                        {
                            public string Name { get; } = name;

                            public int Health { get; private set; } = health;
                        }
                    }

                    // Heroes/Hero.Combat.cs
                    namespace Emberfall.Combat
                    {
                        public partial class Hero
                        {
                            public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                        }
                    }
                    """,
                ExpectedOutput = "Bram: 125/160",
                Hint = "A partial piece in a different namespace isn't a piece of the same class at all: it's a second class that happens to share the short name. Compare the two namespace lines.",
                Solution = """
                    using Emberfall.Heroes;

                    var bram = new Hero("Bram", 160);
                    bram.TakeHit(35);
                    Console.WriteLine($"{bram.Name}: {bram.Health}/160");

                    // Heroes/Hero.cs
                    namespace Emberfall.Heroes
                    {
                        public partial class Hero(string name, int health)
                        {
                            public string Name { get; } = name;

                            public int Health { get; private set; } = health;
                        }
                    }

                    // Heroes/Hero.Combat.cs
                    namespace Emberfall.Heroes
                    {
                        public partial class Hero
                        {
                            public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.6.d2",
                Prompt = "This should print `Gold left: 75`. The compiler says **CS0234**: The type or namespace name 'Ledger' does not exist in the namespace 'Emberfall.Items'. The ledger moved house when the economy got its own folder.",
                BrokenCode = """
                    var ledger = new Emberfall.Items.Ledger(120);
                    ledger.Spend(45);
                    Console.WriteLine($"Gold left: {ledger.Gold}");

                    // Items/Potion.cs
                    namespace Emberfall.Items
                    {
                        public record Potion(string Name, int Heals);
                    }

                    // Economy/Ledger.cs
                    namespace Emberfall.Economy
                    {
                        public class Ledger(int gold)
                        {
                            public int Gold { get; private set; } = gold;

                            public void Spend(int amount) => Gold -= amount;
                        }
                    }
                    """,
                ExpectedOutput = "Gold left: 75",
                Hint = "A full name has to match the type's namespace exactly. Which namespace is Ledger in now?",
                Solution = """
                    var ledger = new Emberfall.Economy.Ledger(120);
                    ledger.Spend(45);
                    Console.WriteLine($"Gold left: {ledger.Gold}");

                    // Items/Potion.cs
                    namespace Emberfall.Items
                    {
                        public record Potion(string Name, int Heals);
                    }

                    // Economy/Ledger.cs
                    namespace Emberfall.Economy
                    {
                        public class Ledger(int gold)
                        {
                            public int Gold { get; private set; } = gold;

                            public void Spend(int amount) => Gold -= amount;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "By convention, where does the class `Weapon` in namespace `Emberfall.Items` live?",
                null,
                ["In Items/Weapon.cs", "In Program.cs, with the top-level statements", "In Weapon/Items.cs", "In Emberfall.cs, with every other type in the namespace"],
                0,
                "One main type per file, named after the type, in a folder that matches its namespace."),
            new QuizQuestion(
                "A `using` directive sits at the top of `Hero.cs`. Which files does it affect?",
                null,
                ["Only Hero.cs", "Every file in the project", "Every file in the same folder", "Every file that uses Hero"],
                0,
                "Ordinary usings belong to their own file. A global using is the one that affects every file in the project."),
            new QuizQuestion(
                "Two files in one project both have top-level statements. What happens?",
                null,
                ["Error CS8802: only one file can have them", "They run one after the other", "The second file's statements are ignored", "They run at the same time"],
                0,
                "Top-level statements become the program's starting point, and a program has exactly one."),
            new QuizQuestion(
                "What does `using Ward = Emberfall.Spells.Shield;` do?",
                null,
                ["Makes Ward a second name for that one type, in this file", "Renames the type everywhere in the project", "Creates a new class Ward that inherits from Shield", "Brings every type in Emberfall.Spells into scope"],
                0,
                "An alias is a nickname for one type or namespace, and like other usings it only applies to its own file."),
            new QuizQuestion(
                "Does the compiler check that a file's namespace matches its folder?",
                null,
                ["No: it's a convention, though code-style rules flag a mismatch (IDE0130)", "Yes: a mismatch is a compile error", "Yes, but only for public types", "Only for file-scoped namespaces"],
                0,
                "The compiler never looks at folders. The convention matters because people do."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.6.c1", "How are files and namespaces usually arranged?", "One main type per file, named after it, in folders by feature, with namespaces that follow the folders: Items/Weapon.cs holds Emberfall.Items.Weapon."),
            new RecapCard("2.12.6.c2", "What belongs to a single file?", "Ordinary using directives, a file-scoped namespace and file types. And only one file in a project may have top-level statements."),
            new RecapCard("2.12.6.c3", "How do you settle two types with the same short name?", "Write the full name, such as Emberfall.Spells.Shield, or give one an alias: using Ward = Emberfall.Spells.Shield;"),
        ],
    };
}
