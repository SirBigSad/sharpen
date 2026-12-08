namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.14, Operators and indexers: giving your own types operators such as + and -, conversions to and from other
/// types, and square brackets, and judging when each one makes code clearer, ending with Emberfall's money and its gold
/// ledger. It's for someone who has just finished unit 2.13; == and != on your own types wait for unit 2.15, which
/// explains Equals and GetHashCode, and collections are still arrays.
/// </summary>
internal static class Unit_2_14
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        OperatorsForYourOwnTypes(),
        PlusAndMinusForYourOwnTypes(),
        ConversionOperators(),
        Indexers(),
        WhenNotToOverload(),
        ProjectGoldSilverAndCopper(),
    ];

    private static LessonContent OperatorsForYourOwnTypes() => new()
    {
        LessonId = "2.14.1",
        Concept = """
            You've used + since lesson 1.2.2. Between two ints it adds; between two strings it joins them (lesson 1.2.7). In lesson 1.17.3, a DateTime minus a DateTime gave a TimeSpan: the time between them. It's the same symbol each time, and the values either side of it decide what it does. The people who wrote DateTime and TimeSpan wrote what + and - do for them, and you can do the same for your own types. **Operator overloading** is giving an operator such as + a meaning for your own type.

            **Why you'd want it.** A hero's stats are a small value: her Might and her Vigour. An iron helm adds 3 Vigour. Lesson 2.11.5 gave values like that a method, so you'd write `ayla.Add(helm)`. With an operator you write `ayla + helm`, which reads like the sum it is. Games are full of values that add up: stats and bonuses, coins, damage, supplies.

            Think of a recipe and a bill. In a recipe, "flour + water" means mix them; on a bill, "2 silver + 3 silver" means count them up. Everyone reads the same + sign, and the things either side of it decide what it does. Overloading + is how you tell C# what it does for yours.

            **An operator of your own:**

            ```
            var ayla = new Stats(12, 8);
            var helm = new Stats(0, 3);
            Console.WriteLine(ayla + helm);

            readonly record struct Stats(int Might, int Vigour)
            {
                public static Stats operator +(Stats left, Stats right)
                {
                    return new Stats(left.Might + right.Might, left.Vigour + right.Vigour);
                }
            }
            ```

            ```text
            Stats { Might = 12, Vigour = 11 }
            ```

            **Piece by piece:**

            - `readonly record struct Stats(int Might, int Vigour)` is a small value, as in lesson 2.12.6. Its body holds one member: the operator.
            - `public static` starts every operator. An operator is a static method: it doesn't belong to either value, it's handed both. It must be public too, so code outside the type can use it.
            - `Stats`, before the word operator, is the return type: what `ayla + helm` gives back.
            - `operator +` is the method's name: the keyword operator, then the symbol.
            - `(Stats left, Stats right)` are the two **operands**: the values the operator works on. left gets the one written to the left of the +, and right the one to its right. They're the names .NET's design guidelines suggest when the two sides have no special meaning.
            - The body makes a new Stats from the two and returns it. It doesn't change left or right, any more than working out 2 + 3 changes the 2.

            **Using it.** Once the operator exists, `ayla + helm` calls it, with ayla as left and helm as right. The answer is a Stats like any other: store it in a variable, print it, or add something else to it. `ayla + helm + ring` adds from left to right, just as numbers do: the first + makes a new Stats, and the second adds the ring to that.

            **The rules:**

            1. Write `public static`, the return type, `operator` and the symbol, then one parameter for each side.
            2. At least one parameter must be the type you're writing it in. You can't change what + means for two ints.
            3. Return a new value. Never change the values you were given.
            4. Only C#'s own operator symbols can be overloaded, and each keeps its usual precedence (lesson 1.10.2): your * still comes before your +. A few, such as =, ?: and ??, can't be overloaded at all.
            5. == and != can be overloaded too, but they need more than this, so unit 2.15 does them properly. Records already have them.

            **Common mistakes:**

            - Using an operator the type doesn't have. With only + written, `ayla - helm` is **CS0019**, Operator '-' cannot be applied to operands of type 'Stats' and 'Stats'. C# never guesses an operator from another one; the next lesson writes -.
            - Leaving out static or public. An operator like this one must be both, and the compiler won't accept one that isn't.
            - Neither parameter of your type, as in `operator +(int left, int right)` inside Stats: **CS0563**, which says one of the parameters must be the containing type, the type the operator is written in.
            - Changing a side inside the operator. A readonly record struct won't let you, but in a class with set properties it compiles, and then `ayla + helm` quietly changes ayla too.
            """,
        UnderTheHood = """
            **A method with a special name.** The compiler turns `operator +` into an ordinary static method called op_Addition, and `ayla + helm` into a call to it, as if you'd written `Stats.op_Addition(ayla, helm)`. Each symbol has its own name: op_Subtraction for -, op_Multiply for *, and so on. C# won't let you call op_Addition by that name, but other .NET languages can, which is how they use operators written in C#.

            **Chosen while compiling.** For `a + b`, the compiler looks at the declared types of a and b (lesson 2.9.3), gathers the + operators those two types declare, adds C#'s own ones for numbers and strings, and picks the one that fits best, the same way it picks an overload (lesson 1.13.2). If nothing fits, that's CS0019. Because the choice is made before the program runs, an operator in a class can't be virtual or overridden: the runtime type of the object never gets a say.

            **.NET's own.** DateTime declares its operators in exactly this way: an operator + that takes a DateTime and a TimeSpan and returns a DateTime is what runs when you add time to a date. string's + is different. Joining strings is built into C# itself, which turns `"Gold: " + gold` into a call to a method called string.Concat.
            """,
        Words =
        [
            new GlossaryWord("operand", "A value an operator works on, such as 2 and 3 in 2 + 3."),
        ],
        Examples =
        [
            new WorkedExample(
                "Stats that add up",
                """
                var ayla = new Stats(12, 8);
                var helm = new Stats(0, 3);
                Console.WriteLine(ayla + helm);

                readonly record struct Stats(int Might, int Vigour)
                {
                    public static Stats operator +(Stats left, Stats right)
                    {
                        return new Stats(left.Might + right.Might, left.Vigour + right.Vigour);
                    }
                }
                """,
                """
                This prints `Stats { Might = 12, Vigour = 11 }`.

                Line 3 is where the operator runs. The compiler sees a Stats on each side of a +, finds Stats's operator +, and calls it with ayla as left and helm as right. The body adds the Mights, 12 + 0, and the Vigours, 8 + 3, and returns a new Stats holding them. WriteLine prints it the way any record struct prints.

                **Try this:** add a ring, `var ring = new Stats(2, 1);`, and print `ayla + helm + ring`. The first + makes a new Stats, and the second adds the ring to it: Might 14, Vigour 12.
                """),
            new WorkedExample(
                "Coins in copper",
                """
                var purse = new Coins(250);
                var reward = new Coins(1475);
                var total = purse + reward;

                Console.WriteLine($"Purse:  {purse}");
                Console.WriteLine($"Reward: {reward}");
                Console.WriteLine($"Total:  {total}");

                readonly record struct Coins(int Copper)
                {
                    public static Coins operator +(Coins left, Coins right) => new Coins(left.Copper + right.Copper);

                    public override string ToString() => $"{Copper / 100}s {Copper % 100}c";
                }
                """,
                """
                This prints:

                ```text
                Purse:  2s 50c
                Reward: 14s 75c
                Total:  17s 25c
                ```

                The operator is one line, written with => like any short method (lesson 1.7.9). It adds the two amounts of copper and returns new Coins. ToString splits the copper into silver and copper for printing, at 100 copper to the silver: 250 + 1475 is 1725 copper, which is 17 silver and 25 copper.

                Look at the first line of output. The total was worked out before anything was printed, and purse still shows 2s 50c. The operator made a new value; it never touched purse.

                **Try this:** add `total = total + new Coins(80);` before the WriteLines. total now holds a new value, 18s 5c, and purse and reward are still as they were.
                """),
            new WorkedExample(
                "Adding up a kit",
                """
                Stats[] kit = [new Stats(0, 3), new Stats(4, 0), new Stats(1, 2)];
                var total = new Stats(10, 10);

                foreach (Stats piece in kit)
                {
                    total = total + piece;
                    Console.WriteLine(total);
                }

                readonly record struct Stats(int Might, int Vigour)
                {
                    public static Stats operator +(Stats left, Stats right) =>
                        new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                    public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                }
                """,
                """
                This prints:

                ```text
                Might 10, Vigour 13
                Might 14, Vigour 13
                Might 15, Vigour 15
                ```

                It's a running total, as in lesson 1.5.5, with your + doing the adding. Each time round, `total + piece` makes a new Stats, and `total = ...` replaces the old total with it. An array of Stats works like an array of anything else, and the ToString override keeps the output short.

                **Try this:** start total at `new Stats(0, 0)` instead. Then it adds up the kit's bonuses alone, and the last line is Might 5, Vigour 5.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var pack = new Supplies(3, 2);
                var cache = new Supplies(1, 4);
                Console.WriteLine(pack + cache);

                readonly record struct Supplies(int Food, int Water)
                {
                    public static Supplies operator +(Supplies left, Supplies right) =>
                        new Supplies(left.Food + right.Food, left.Water + right.Water);
                }
                """,
                "What does this print?",
                ["Supplies { Food = 4, Water = 6 }", "Supplies { Food = 3, Water = 2 }", "10", "Error CS0019: + can't be used on Supplies"],
                0,
                "The operator adds the two Foods, 3 + 1, and the two Waters, 2 + 4, and returns a new Supplies holding them."),
            new PredictQuestion(
                """
                var purse = new Coins(40);
                var total = purse + new Coins(25);
                Console.WriteLine($"{purse.Copper} {total.Copper}");

                readonly record struct Coins(int Copper)
                {
                    public static Coins operator +(Coins left, Coins right) => new Coins(left.Copper + right.Copper);
                }
                """,
                "What does this print?",
                ["40 65", "65 65", "40 25", "65 40"],
                0,
                "+ returns a new Coins and leaves both sides alone. purse still holds 40, and total holds the new 65."),
            new PredictQuestion(
                """
                var ayla = new Stats(12, 8);
                var helm = new Stats(0, 3);
                Console.WriteLine(ayla - helm);

                readonly record struct Stats(int Might, int Vigour)
                {
                    public static Stats operator +(Stats left, Stats right) =>
                        new Stats(left.Might + right.Might, left.Vigour + right.Vigour);
                }
                """,
                "What happens when you run this?",
                ["Error CS0019: Stats has no - operator", "Stats { Might = 12, Vigour = 5 }", "Stats { Might = 12, Vigour = 11 }", "Stats { Might = 0, Vigour = 0 }"],
                0,
                "Writing + gives a type + and nothing else. C# won't work out what - should mean, so the program doesn't compile."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Gold that adds up",
                Prompt = """
                    Write a readonly record struct `Gold` with one int, `Amount`, and an operator + that adds two amounts of gold. Add 30 gold and 12 gold with +, and print the answer:

                    ```text
                    Gold { Amount = 42 }
                    ```
                    """,
                ExpectedOutput = "Gold { Amount = 42 }",
                MustContain = ["readonly record struct Gold", "operator +"],
                MustNotContain = ["42"],
                Hint = "Copy the shape of the first example: public static Gold operator +(Gold left, Gold right), returning a new Gold made from left.Amount + right.Amount.",
                Solution = """
                    var reward = new Gold(30) + new Gold(12);
                    Console.WriteLine(reward);

                    readonly record struct Gold(int Amount)
                    {
                        public static Gold operator +(Gold left, Gold right) => new Gold(left.Amount + right.Amount);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e2",
                Tier = ExerciseTier.Core,
                Title = "From method to operator",
                Prompt = """
                    This program adds two packs of supplies with a static method, `Supplies.Combine(pack, cache)`. Turn Combine into an operator +, and change the call to `pack + cache`. It should still print:

                    ```text
                    Food 5, Water 7
                    ```
                    """,
                StarterCode = """
                    var pack = new Supplies(3, 2);
                    var cache = new Supplies(2, 5);
                    Console.WriteLine(Supplies.Combine(pack, cache));

                    readonly record struct Supplies(int Food, int Water)
                    {
                        public static Supplies Combine(Supplies left, Supplies right) =>
                            new Supplies(left.Food + right.Food, left.Water + right.Water);

                        public override string ToString() => $"Food {Food}, Water {Water}";
                    }
                    """,
                ExpectedOutput = "Food 5, Water 7",
                MustContain = ["operator +", "pack + cache"],
                MustNotContain = ["Combine"],
                Hint = "An operator is a static method with a symbol for a name. Keep the parameters and the body, and change the name Combine to operator +.",
                Solution = """
                    var pack = new Supplies(3, 2);
                    var cache = new Supplies(2, 5);
                    Console.WriteLine(pack + cache);

                    readonly record struct Supplies(int Food, int Water)
                    {
                        public static Supplies operator +(Supplies left, Supplies right) =>
                            new Supplies(left.Food + right.Food, left.Water + right.Water);

                        public override string ToString() => $"Food {Food}, Water {Water}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Geared for the road",
                Prompt = """
                    Write a readonly record struct `Stats` with three ints, `Might`, `Finesse` and `Vigour`, an operator + that adds each stat to its partner, and a ToString that gives `Might 12, Finesse 8, Vigour 10`.

                    Ayla's own stats are 12, 8 and 10. Her helm gives 0, 0 and 3, and her blade 2, 1 and 0. Print her own stats, then her stats with both, worked out with `ayla + helm + blade`:

                    ```text
                    Base: Might 12, Finesse 8, Vigour 10
                    Geared: Might 14, Finesse 9, Vigour 13
                    ```
                    """,
                ExpectedOutput = "Base: Might 12, Finesse 8, Vigour 10\nGeared: Might 14, Finesse 9, Vigour 13",
                MustContain = ["operator +", "ayla + helm + blade"],
                MustNotContain = ["14", "13"],
                Hint = "Each stat adds to its partner: left.Might + right.Might, and so on. + works from left to right, so ayla + helm is worked out first, and then the blade is added to that.",
                Solution = """
                    var ayla = new Stats(12, 8, 10);
                    var helm = new Stats(0, 0, 3);
                    var blade = new Stats(2, 1, 0);

                    Console.WriteLine($"Base: {ayla}");
                    Console.WriteLine($"Geared: {ayla + helm + blade}");

                    readonly record struct Stats(int Might, int Finesse, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Finesse + right.Finesse, left.Vigour + right.Vigour);

                        public override string ToString() => $"Might {Might}, Finesse {Finesse}, Vigour {Vigour}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Give it a +",
                Prompt = """
                    A fire enchantment adds its damage range to the sword's, but this won't run: Sharpen reports **CS0019**, Operator '+' cannot be applied to operands of type 'DamageRange' and 'DamageRange'. Give DamageRange an operator + that adds the two Mins and the two Maxes, so it prints:

                    ```text
                    Hits for 6-12
                    ```
                    """,
                StarterCode = """
                    var sword = new DamageRange(4, 9);
                    var fire = new DamageRange(2, 3);
                    Console.WriteLine($"Hits for {sword + fire}");

                    readonly record struct DamageRange(int Min, int Max)
                    {
                        public override string ToString() => $"{Min}-{Max}";
                    }
                    """,
                ExpectedOutput = "Hits for 6-12",
                MustContain = ["operator +"],
                Hint = "CS0019 means DamageRange has no + yet. Write public static DamageRange operator +(DamageRange left, DamageRange right) in its body.",
                Solution = """
                    var sword = new DamageRange(4, 9);
                    var fire = new DamageRange(2, 3);
                    Console.WriteLine($"Hits for {sword + fire}");

                    readonly record struct DamageRange(int Min, int Max)
                    {
                        public static DamageRange operator +(DamageRange left, DamageRange right) =>
                            new DamageRange(left.Min + right.Min, left.Max + right.Max);

                        public override string ToString() => $"{Min}-{Max}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: resistances",
                Prompt = """
                    Without looking back, write a readonly record struct `Resist` with two ints, `Fire` and `Frost`, an operator + and a ToString that gives `Fire 7, Frost 7`. A cloak gives Fire 5, a ring gives Fire 2 and Frost 4, and boots give Frost 3. Add all three with + and print the total:

                    ```text
                    Fire 7, Frost 7
                    ```
                    """,
                ExpectedOutput = "Fire 7, Frost 7",
                MustContain = ["operator +"],
                MustNotContain = ["7"],
                Hint = "public static, the return type, operator +, and a parameter for each side. Return a new Resist, and don't change either side.",
                Solution = """
                    var cloak = new Resist(5, 0);
                    var ring = new Resist(2, 4);
                    var boots = new Resist(0, 3);
                    Console.WriteLine(cloak + ring + boots);

                    readonly record struct Resist(int Fire, int Frost)
                    {
                        public static Resist operator +(Resist left, Resist right) =>
                            new Resist(left.Fire + right.Fire, left.Frost + right.Frost);

                        public override string ToString() => $"Fire {Fire}, Frost {Frost}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The whole kit",
                Prompt = """
                    Write a readonly record struct `Stats` with `Might` and `Vigour`, an operator + and a ToString that gives `Might 10, Vigour 13`, and a record `Gear` with a string `Name` and a Stats `Bonus`.

                    Put three pieces of gear in an array: an Iron helm (0 Might, 3 Vigour), an Ember blade (4, 0) and a Wolf cloak (1, 2). Starting from Stats of 10 and 10, add each piece's bonus with + in a foreach loop, printing as you go:

                    ```text
                    After the Iron helm: Might 10, Vigour 13
                    After the Ember blade: Might 14, Vigour 13
                    After the Wolf cloak: Might 15, Vigour 15
                    ```
                    """,
                ExpectedOutput = "After the Iron helm: Might 10, Vigour 13\nAfter the Ember blade: Might 14, Vigour 13\nAfter the Wolf cloak: Might 15, Vigour 15",
                MustContain = ["operator +", "foreach", "record Gear"],
                MustNotContain = ["15", "14"],
                Hint = "It's a running total, as in lesson 1.5.5: total = total + piece.Bonus; inside the loop, then print. The operator adds two Stats, so add the piece's Bonus, not the piece.",
                Solution = """
                    Gear[] kit =
                    [
                        new Gear("Iron helm", new Stats(0, 3)),
                        new Gear("Ember blade", new Stats(4, 0)),
                        new Gear("Wolf cloak", new Stats(1, 2))
                    ];

                    var total = new Stats(10, 10);
                    foreach (Gear piece in kit)
                    {
                        total = total + piece.Bonus;
                        Console.WriteLine($"After the {piece.Name}: {total}");
                    }

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }

                    record Gear(string Name, Stats Bonus);
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Mixing potions",
                Prompt = """
                    Operators work in classes too. Write a class `Potion` with a primary constructor that takes a name and an amount it heals, read-only properties `Name` and `Heal`, and a ToString that gives `Mint: heals 10`. Give it an operator + that mixes two potions into a new one: their names joined with ` and `, and their heals added.

                    Mix a Mint potion (10) with an Ember potion (25), print the brew, then print the Mint potion to show it didn't change:

                    ```text
                    Mint and Ember: heals 35
                    Mint: heals 10
                    ```
                    """,
                ExpectedOutput = "Mint and Ember: heals 35\nMint: heals 10",
                MustContain = ["class Potion", "operator +"],
                MustNotContain = ["35", "Mint and Ember"],
                Hint = "The operator returns new Potion($\"{left.Name} and {right.Name}\", left.Heal + right.Heal). Making a new object leaves both potions as they were.",
                Solution = """
                    var mint = new Potion("Mint", 10);
                    var ember = new Potion("Ember", 25);
                    var brew = mint + ember;

                    Console.WriteLine(brew);
                    Console.WriteLine(mint);

                    class Potion(string name, int heal)
                    {
                        public string Name { get; } = name;
                        public int Heal { get; } = heal;

                        public static Potion operator +(Potion left, Potion right) =>
                            new Potion($"{left.Name} and {right.Name}", left.Heal + right.Heal);

                        public override string ToString() => $"{Name}: heals {Heal}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The armoury",
                Prompt = """
                    Write the armoury. Ayla's stats are a readonly record struct `Stats` with `Might`, `Finesse` and `Vigour`, an operator + and a ToString that gives `Might 12 | Finesse 8 | Vigour 10`. A record `Gear` has a `Name` and a Stats `Bonus`. The armoury is an array of four pieces:

                    - Iron helm: 0, 0 and 3
                    - Ember blade: 4, 1 and 0
                    - Wolf cloak: 0, 2 and 1
                    - Oak shield: 0, 0 and 4

                    Print the pieces numbered from 1, then Ayla's stats, which start at 12, 8 and 10. Then keep asking `Take which? (0 to stop)`. For each number, add that piece's bonus to her stats with +, and print what she took and her new stats. When the player types 0, print `Ready for the road.`

                    If the player types `2`, `4` and `0`:

                    ```text
                    1. Iron helm
                    2. Ember blade
                    3. Wolf cloak
                    4. Oak shield
                    Ayla: Might 12 | Finesse 8 | Vigour 10
                    Take which? (0 to stop)
                    Ayla takes the Ember blade.
                    Ayla: Might 16 | Finesse 9 | Vigour 10
                    Take which? (0 to stop)
                    Ayla takes the Oak shield.
                    Ayla: Might 16 | Finesse 9 | Vigour 14
                    Take which? (0 to stop)
                    Ready for the road.
                    ```
                    """,
                Input = ["2", "4", "0"],
                ExpectedOutput = "1. Iron helm\n2. Ember blade\n3. Wolf cloak\n4. Oak shield\nAyla: Might 12 | Finesse 8 | Vigour 10\nTake which? (0 to stop)\nAyla takes the Ember blade.\nAyla: Might 16 | Finesse 9 | Vigour 10\nTake which? (0 to stop)\nAyla takes the Oak shield.\nAyla: Might 16 | Finesse 9 | Vigour 14\nTake which? (0 to stop)\nReady for the road.",
                MustContain = ["operator +", "record Gear"],
                MustNotContain = ["16", "14"],
                Hint = "Number 2 is armoury[1], so take 1 from the player's number. Inside the loop, ayla = ayla + piece.Bonus; and then print. Leave the loop with break when the number is 0.",
                Solution = """
                    Gear[] armoury =
                    [
                        new Gear("Iron helm", new Stats(0, 0, 3)),
                        new Gear("Ember blade", new Stats(4, 1, 0)),
                        new Gear("Wolf cloak", new Stats(0, 2, 1)),
                        new Gear("Oak shield", new Stats(0, 0, 4))
                    ];

                    for (int i = 0; i < armoury.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {armoury[i].Name}");
                    }

                    var ayla = new Stats(12, 8, 10);
                    Console.WriteLine($"Ayla: {ayla}");

                    while (true)
                    {
                        Console.WriteLine("Take which? (0 to stop)");
                        int choice = int.Parse(Console.ReadLine() ?? "0");
                        if (choice == 0)
                        {
                            break;
                        }

                        Gear piece = armoury[choice - 1];
                        ayla = ayla + piece.Bonus;
                        Console.WriteLine($"Ayla takes the {piece.Name}.");
                        Console.WriteLine($"Ayla: {ayla}");
                    }

                    Console.WriteLine("Ready for the road.");

                    readonly record struct Stats(int Might, int Finesse, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Finesse + right.Finesse, left.Vigour + right.Vigour);

                        public override string ToString() => $"Might {Might} | Finesse {Finesse} | Vigour {Vigour}";
                    }

                    record Gear(string Name, Stats Bonus);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.1.d1",
                Prompt = """
                    Ayla should put on the helm, but this won't run: Sharpen reports **CS0019**, Operator '+' cannot be applied to operands of type 'Stats' and 'Gear'. Fix it so it prints:

                    ```text
                    Might 12, Vigour 11
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Stats(12, 8);
                    var helm = new Gear("Iron helm", new Stats(0, 3));
                    Console.WriteLine(ayla + helm);

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }

                    record Gear(string Name, Stats Bonus);
                    """,
                ExpectedOutput = "Might 12, Vigour 11",
                Hint = "Stats has a + for two Stats, and nothing else. Which part of the helm is a Stats?",
                Solution = """
                    var ayla = new Stats(12, 8);
                    var helm = new Gear("Iron helm", new Stats(0, 3));
                    Console.WriteLine(ayla + helm.Bonus);

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }

                    record Gear(string Name, Stats Bonus);
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.1.d2",
                Prompt = """
                    Ayla's base stats should stay as they are when the helm's bonus is added, but this prints her base stats with the helm already in them. Fix the operator so it prints:

                    ```text
                    Base: Might 12, Vigour 8
                    Geared: Might 12, Vigour 11
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Stats(12, 8);
                    var helm = new Stats(0, 3);
                    var geared = ayla + helm;
                    Console.WriteLine($"Base: {ayla}");
                    Console.WriteLine($"Geared: {geared}");

                    class Stats(int might, int vigour)
                    {
                        public int Might { get; set; } = might;
                        public int Vigour { get; set; } = vigour;

                        public static Stats operator +(Stats left, Stats right)
                        {
                            left.Might += right.Might;
                            left.Vigour += right.Vigour;
                            return left;
                        }

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }
                    """,
                ExpectedOutput = "Base: Might 12, Vigour 8\nGeared: Might 12, Vigour 11",
                Hint = "An operator should return a new value and leave both sides alone. This one changes left and hands it back, so ayla and geared are the same object.",
                Solution = """
                    var ayla = new Stats(12, 8);
                    var helm = new Stats(0, 3);
                    var geared = ayla + helm;
                    Console.WriteLine($"Base: {ayla}");
                    Console.WriteLine($"Geared: {geared}");

                    class Stats(int might, int vigour)
                    {
                        public int Might { get; } = might;
                        public int Vigour { get; } = vigour;

                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is operator overloading?",
                null,
                ["Giving an operator such as + a meaning for your own type", "Writing two methods with the same name and different parameters", "Using more operators in one line than C# allows", "Changing what + does for two ints"],
                0,
                "You write what + (or -, or *) does when your type is on one side or both. You can't change what it does for C#'s own types, such as int."),
            new QuizQuestion(
                "Why is an operator declared static?",
                null,
                ["It doesn't belong to either value: it's handed both as parameters", "So that it can change the values it's given", "Because only structs can have operators", "So that it runs only once"],
                0,
                "In ayla + helm, neither value is in charge of the other. The operator belongs to the type, and both sides arrive as parameters."),
            new QuizQuestion(
                "In ayla + helm, which parameter receives helm?",
                "public static Stats operator +(Stats left, Stats right)",
                ["right", "left", "Both", "Neither: helm is what the operator returns"],
                0,
                "The value written to the left of the + goes into the first parameter, and the one to its right into the second."),
            new QuizQuestion(
                "What should an operator do with the values it's given?",
                null,
                ["Leave them as they are, and return a new value", "Change the left one so it holds the answer", "Print them", "Return the left one unchanged"],
                0,
                "Like 2 + 3, an operator works out an answer without changing either side. Changing them surprises everyone who uses it."),
            new QuizQuestion(
                "Stats has an operator + and nothing else. What does ayla - helm do?",
                null,
                ["It doesn't compile: CS0019", "It works backwards from +", "It gives a Stats with every value 0", "It stops with an exception when it runs"],
                0,
                "Each operator has to be written. Without an operator -, C# has no idea what taking one Stats from another should mean."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.1.c1", "What is operator overloading?", "Giving an operator such as + a meaning for your own type, by writing a public static method named operator + inside it."),
            new RecapCard("2.14.1.c2", "How do you declare + for a type called Stats?", "public static Stats operator +(Stats left, Stats right), with a body that returns a new Stats."),
            new RecapCard("2.14.1.c3", "What must an operator never do to its operands?", "Change them. Like 2 + 3, it leaves both sides alone and returns a new value."),
            new RecapCard("2.14.1.c4", "What does CS0019 tell you?", "The operator can't be used on those types: nobody has written one for them, or not in that order."),
        ],
    };

    private static LessonContent PlusAndMinusForYourOwnTypes() => new()
    {
        LessonId = "2.14.2",
        Concept = """
            Things that can be added can usually be taken away. Gear goes on and comes off; gold comes in and goes out; a curse undoes a blessing. One operator is rarely enough. A type that behaves like an amount needs the family that goes with +, and this lesson writes the rest of it: - between two values, - in front of one, sides of different types, and the shortcuts += and -=.

            Think of the till in a shop. Coins go in and coins come out, and the till keeps count both ways. A till that could only take coins in wouldn't be much use to anyone.

            **Plus and minus together:**

            ```
            var ayla = new Stats(12, 8);
            var helm = new Stats(0, 3);

            ayla += helm;
            Console.WriteLine($"Helm on: {ayla}");
            ayla -= helm;
            Console.WriteLine($"Helm off: {ayla}");

            readonly record struct Stats(int Might, int Vigour)
            {
                public static Stats operator +(Stats left, Stats right) =>
                    new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                public static Stats operator -(Stats left, Stats right) =>
                    new Stats(left.Might - right.Might, left.Vigour - right.Vigour);

                public override string ToString() => $"Might {Might}, Vigour {Vigour}";
            }
            ```

            ```text
            Helm on: Might 12, Vigour 11
            Helm off: Might 12, Vigour 8
            ```

            **Minus is written like plus.** `operator -` with two parameters has the same shape as +, with - in the body. left is the value you start with and right is what you take from it. Taking the helm's bonus away puts Ayla back exactly where she started, which is what anyone reading `ayla - helm` expects.

            **+= and -= come free.** Once a type has +, `ayla += helm;` works: it means `ayla = ayla + helm;`. Your + runs, makes a new Stats, and the new value is stored in the variable in place of the old one. -= works the same way, from your -.

            **Minus in front of one value.** `-5` is 5 turned into its opposite. Your type can have that too: an operator with one parameter instead of two.

            ```
            public static Stats operator -(Stats stats) => new Stats(-stats.Might, -stats.Vigour);
            ```

            With that, a curse that undoes a blessing is `-blessing`. C# tells the two minuses apart by how many values they work on: one in front, or one on each side.

            **Sides of different types.** The two sides don't have to be the same type. On a map, a place plus a step is another place, and one place minus another is the step between them, just as a DateTime plus a TimeSpan is another DateTime, and a DateTime minus a DateTime is a TimeSpan (lesson 1.17.3):

            ```
            var camp = new Position(2, 3);
            var north = new Step(0, -1);

            var scout = camp + north + north;
            Console.WriteLine(scout);
            Console.WriteLine(scout - camp);

            readonly record struct Step(int X, int Y);

            readonly record struct Position(int X, int Y)
            {
                public static Position operator +(Position place, Step step) =>
                    new Position(place.X + step.X, place.Y + step.Y);

                public static Step operator -(Position end, Position start) =>
                    new Step(end.X - start.X, end.Y - start.Y);
            }
            ```

            ```text
            Position { X = 2, Y = 1 }
            Step { X = 0, Y = -2 }
            ```

            Rows count down from the top of the map, so a step north is -1. Both operators are written in Position, because one of their sides is a Position. The parameters have names that say what they are, place and step, because here the two sides mean different things.

            **The rules:**

            1. A - between two values takes two parameters, like +.
            2. A - in front of a value takes one parameter, which must be the type it's written in.
            3. The sides can be different types, as long as one of them is the type you're writing in. The parameters' order is the order of the sides, so `camp + north` and `north + camp` need two different operators.
            4. += and -= come free from + and -, and store the new value back in the variable.
            5. The same shape works for *, / and %. `public static Supplies operator *(Supplies day, int days)` makes `rations * 4` work.

            **Common mistakes:**

            - Writing the sides the other way round. With only `operator +(Position place, Step step)`, `north + camp` is **CS0019**, Operator '+' cannot be applied to operands of type 'Step' and 'Position'. Write the other order too, if it makes sense.
            - Using - in front of a value without the one-parameter operator: **CS0023**, Operator '-' cannot be applied to operand of type 'Stats'.
            - += on something that can't be given a value. If a hero's Stats property has only a get, `hero.Stats += helm;` is **CS0200**, because += stores the answer back.
            - A - that doesn't undo +, such as one that takes the sides in the wrong order. It compiles, so test it: `ayla + helm - helm` should be ayla again.
            """,
        UnderTheHood = """
            **What += really is.** `ayla += helm;` compiles to `ayla = ayla + helm;`. Your + makes a new Stats, and the assignment puts it in ayla. Nothing is changed in place: the old value is simply replaced, the way the old number is when you write `gold += 5`.

            **Two minuses, two names.** The compiler gives the two kinds of minus different method names: op_Subtraction for the one between two values, and op_UnaryNegation for the one in front. That's why both can live in the same type. They're different methods with different numbers of parameters, like any two overloads (lesson 1.13.2).

            **++ and -- too.** They can be overloaded as well, as operators with one parameter that return the next value. `level++` then runs yours and stores the answer, the way += does.

            **A += of your own.** Since C# 14, a type can also declare += itself, as a method that changes the value in place instead of making a new one. That's for big types, where making a new value every time would be slow. For small values like these, + is all you need, and += comes from it.
            """,
        Examples =
        [
            new WorkedExample(
                "Gear on, gear off",
                """
                var ayla = new Stats(12, 8);
                var helm = new Stats(0, 3);

                ayla += helm;
                Console.WriteLine($"Helm on: {ayla}");
                ayla -= helm;
                Console.WriteLine($"Helm off: {ayla}");

                readonly record struct Stats(int Might, int Vigour)
                {
                    public static Stats operator +(Stats left, Stats right) =>
                        new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                    public static Stats operator -(Stats left, Stats right) =>
                        new Stats(left.Might - right.Might, left.Vigour - right.Vigour);

                    public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                }
                """,
                """
                This prints:

                ```text
                Helm on: Might 12, Vigour 11
                Helm off: Might 12, Vigour 8
                ```

                `ayla += helm;` runs the + and stores the new Stats in ayla. `ayla -= helm;` runs the - and stores that. Neither operator was written for += or -=; they come free.

                The - takes right from left: 11 - 3 is 8, so the helm comes off cleanly and Ayla is back where she started.

                **Try this:** add `Console.WriteLine(ayla + helm - helm == ayla);` at the end. It prints True: a record struct already has ==, and the - undoes the +.
                """),
            new WorkedExample(
                "A step north",
                """
                var camp = new Position(2, 3);
                var north = new Step(0, -1);

                var scout = camp + north + north;
                Console.WriteLine(scout);
                Console.WriteLine(scout - camp);

                readonly record struct Step(int X, int Y);

                readonly record struct Position(int X, int Y)
                {
                    public static Position operator +(Position place, Step step) =>
                        new Position(place.X + step.X, place.Y + step.Y);

                    public static Step operator -(Position end, Position start) =>
                        new Step(end.X - start.X, end.Y - start.Y);
                }
                """,
                """
                This prints:

                ```text
                Position { X = 2, Y = 1 }
                Step { X = 0, Y = -2 }
                ```

                `camp + north` gives a Position, so adding another north to it uses the same operator again: the scout ends up two rows up, at (2, 1). `scout - camp` uses the second operator, which takes two Positions and gives the Step between them.

                The return types are chosen for what the answers mean: a place plus a step is a place, and two places apart is a walk.

                **Try this:** write `north + camp`. It's CS0019, because the only + has the Position first. Then add `public static Position operator +(Step step, Position place) => place + step;` to Position, and both orders work.
                """),
            new WorkedExample(
                "Blessings and curses",
                """
                var blessing = new Stats(2, 2);
                var curse = -blessing;
                var bram = new Stats(14, 10);

                Console.WriteLine($"Blessing: {blessing}");
                Console.WriteLine($"Curse: {curse}");
                Console.WriteLine($"Cursed Bram: {bram + curse}");

                readonly record struct Stats(int Might, int Vigour)
                {
                    public static Stats operator +(Stats left, Stats right) =>
                        new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                    public static Stats operator -(Stats stats) => new Stats(-stats.Might, -stats.Vigour);

                    public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                }
                """,
                """
                This prints:

                ```text
                Blessing: Might 2, Vigour 2
                Curse: Might -2, Vigour -2
                Cursed Bram: Might 12, Vigour 8
                ```

                `-blessing` runs the operator with one parameter. It makes a new Stats with every stat turned into its opposite, and blessing itself is unchanged. Adding the curse to Bram takes 2 from each of his stats.

                **Try this:** write `bram - blessing`. It's CS0019: the minus in front and the minus between are different operators, and this type only has the first. Add the two-parameter one to make it work.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var blessing = new Stats(3, 1);
                Console.WriteLine(-blessing);

                readonly record struct Stats(int Might, int Vigour)
                {
                    public static Stats operator -(Stats stats) => new Stats(-stats.Might, -stats.Vigour);
                }
                """,
                "What does this print?",
                ["Stats { Might = -3, Vigour = -1 }", "Stats { Might = 3, Vigour = 1 }", "Error CS0019: Stats has no -", "-Stats { Might = 3, Vigour = 1 }"],
                0,
                "-blessing runs the operator with one parameter, which returns a new Stats with each stat turned into its opposite."),
            new PredictQuestion(
                """
                var camp = new Position(2, 3);
                var north = new Step(0, -1);
                Console.WriteLine(north + camp);

                readonly record struct Step(int X, int Y);

                readonly record struct Position(int X, int Y)
                {
                    public static Position operator +(Position place, Step step) =>
                        new Position(place.X + step.X, place.Y + step.Y);
                }
                """,
                "What happens when you run this?",
                ["Error CS0019: there's no + with a Step on the left and a Position on the right", "Position { X = 2, Y = 2 }", "Step { X = 2, Y = 2 }", "Position { X = 2, Y = 3 }"],
                0,
                "The parameters' order is the order of the sides. This + takes a Position on the left, so north + camp needs an operator of its own."),
            new PredictQuestion(
                """
                var purse = new Gold(50);
                purse -= new Gold(20);
                purse += new Gold(5);
                Console.WriteLine(purse.Amount);

                readonly record struct Gold(int Amount)
                {
                    public static Gold operator +(Gold left, Gold right) => new Gold(left.Amount + right.Amount);

                    public static Gold operator -(Gold left, Gold right) => new Gold(left.Amount - right.Amount);
                }
                """,
                "What does this print?",
                ["35", "50", "25", "Error: Gold has no += or -="],
                0,
                "-= and += come free from - and +. 50 - 20 is 30, and 30 + 5 is 35, each stored back in purse."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Gold in, gold out",
                Prompt = """
                    Write a readonly record struct `Gold` with an int `Amount`, operators + and -, and a ToString that gives `50 gold`. Start a purse at 50 gold, add a 12 gold bounty with +=, then pay the smith 20 gold with -=, printing the purse each time:

                    ```text
                    Purse: 50 gold
                    After the bounty: 62 gold
                    After the smith: 42 gold
                    ```
                    """,
                ExpectedOutput = "Purse: 50 gold\nAfter the bounty: 62 gold\nAfter the smith: 42 gold",
                MustContain = ["operator -", "+=", "-="],
                MustNotContain = ["62", "42"],
                Hint = "operator - is written just like operator +, with a - in the body. Once both exist, purse += and purse -= work with nothing more.",
                Solution = """
                    var purse = new Gold(50);
                    Console.WriteLine($"Purse: {purse}");
                    purse += new Gold(12);
                    Console.WriteLine($"After the bounty: {purse}");
                    purse -= new Gold(20);
                    Console.WriteLine($"After the smith: {purse}");

                    readonly record struct Gold(int Amount)
                    {
                        public static Gold operator +(Gold left, Gold right) => new Gold(left.Amount + right.Amount);

                        public static Gold operator -(Gold left, Gold right) => new Gold(left.Amount - right.Amount);

                        public override string ToString() => $"{Amount} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Take the helm off",
                Prompt = """
                    Ayla is wearing the helm, and wants it off. This won't run: Sharpen reports **CS0019**, Operator '-' cannot be applied to operands of type 'Stats' and 'Stats'. Give Stats an operator - so it prints:

                    ```text
                    Might 12, Vigour 8
                    ```
                    """,
                StarterCode = """
                    var ayla = new Stats(12, 11);
                    var helm = new Stats(0, 3);
                    Console.WriteLine(ayla - helm);

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }
                    """,
                ExpectedOutput = "Might 12, Vigour 8",
                MustContain = ["operator -"],
                Hint = "Copy operator + and change the + signs in its body to -. left is what you start with, and right is what you take away.",
                Solution = """
                    var ayla = new Stats(12, 11);
                    var helm = new Stats(0, 3);
                    Console.WriteLine(ayla - helm);

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public static Stats operator -(Stats left, Stats right) =>
                            new Stats(left.Might - right.Might, left.Vigour - right.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A curse",
                Prompt = """
                    Write a readonly record struct `Stats` with `Might` and `Vigour`, an operator +, an operator - with one parameter that turns every stat into its opposite, and a ToString that gives `Might 3, Vigour 1`.

                    Bram has 14 Might and 10 Vigour, and a blessing gives 3 and 1. Print the blessing, the curse that undoes it, `-blessing`, and Bram with the curse added:

                    ```text
                    Blessing: Might 3, Vigour 1
                    Curse: Might -3, Vigour -1
                    Cursed Bram: Might 11, Vigour 9
                    ```
                    """,
                ExpectedOutput = "Blessing: Might 3, Vigour 1\nCurse: Might -3, Vigour -1\nCursed Bram: Might 11, Vigour 9",
                MustContain = ["-blessing", "operator -"],
                MustNotContain = ["11", "-3"],
                Hint = "The minus in front takes one parameter: public static Stats operator -(Stats stats). Its body makes a new Stats from -stats.Might and -stats.Vigour.",
                Solution = """
                    var bram = new Stats(14, 10);
                    var blessing = new Stats(3, 1);
                    var curse = -blessing;

                    Console.WriteLine($"Blessing: {blessing}");
                    Console.WriteLine($"Curse: {curse}");
                    Console.WriteLine($"Cursed Bram: {bram + curse}");

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public static Stats operator -(Stats stats) => new Stats(-stats.Might, -stats.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e4",
                Tier = ExerciseTier.Core,
                Title = "One step at a time",
                Prompt = """
                    Write a readonly record struct `Step` with `X` and `Y`, and a readonly record struct `Position` with `X` and `Y`, an operator + that adds a Step to a Position and gives a new Position, and a ToString that gives `(2, 3)`.

                    Start at (2, 3). Rows count down from the top, so north is the step (0, -1), and east is (1, 0). Walk north, then east, with +=, printing where you are each time:

                    ```text
                    Start: (2, 3)
                    North: (2, 2)
                    East: (3, 2)
                    ```
                    """,
                ExpectedOutput = "Start: (2, 3)\nNorth: (2, 2)\nEast: (3, 2)",
                MustContain = ["readonly record struct Step", "operator +", "+="],
                MustNotContain = ["(2, 2)", "(3, 2)"],
                Hint = "The parameters are (Position place, Step step), and the answer is a new Position. Then here += north; works, because it means here = here + north;.",
                Solution = """
                    var here = new Position(2, 3);
                    var north = new Step(0, -1);
                    var east = new Step(1, 0);

                    Console.WriteLine($"Start: {here}");
                    here += north;
                    Console.WriteLine($"North: {here}");
                    here += east;
                    Console.WriteLine($"East: {here}");

                    readonly record struct Step(int X, int Y);

                    readonly record struct Position(int X, int Y)
                    {
                        public static Position operator +(Position place, Step step) =>
                            new Position(place.X + step.X, place.Y + step.Y);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the walk to the shrine",
                Prompt = """
                    Without looking back, write `Step` and `Position` again, each a readonly record struct with X and Y and a ToString that gives `(5, -2)`. Give Position an operator - that takes one Position from another and gives the Step between them.

                    The camp is at (2, 3) and the shrine at (7, 1). Print both, and the walk from the camp to the shrine, `shrine - camp`:

                    ```text
                    Camp: (2, 3)
                    Shrine: (7, 1)
                    Walk: (5, -2)
                    ```
                    """,
                ExpectedOutput = "Camp: (2, 3)\nShrine: (7, 1)\nWalk: (5, -2)",
                MustContain = ["operator -", "shrine - camp"],
                MustNotContain = ["5, -2"],
                Hint = "The return type is Step, not Position: the distance between two places is a walk. Take start's X and Y from end's.",
                Solution = """
                    var camp = new Position(2, 3);
                    var shrine = new Position(7, 1);

                    Console.WriteLine($"Camp: {camp}");
                    Console.WriteLine($"Shrine: {shrine}");
                    Console.WriteLine($"Walk: {shrine - camp}");

                    readonly record struct Step(int X, int Y)
                    {
                        public override string ToString() => $"({X}, {Y})";
                    }

                    readonly record struct Position(int X, int Y)
                    {
                        public static Step operator -(Position end, Position start) =>
                            new Step(end.X - start.X, end.Y - start.Y);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Both ways round",
                Prompt = """
                    `camp + north` works, but the next line won't compile: Sharpen reports **CS0019**, Operator '+' cannot be applied to operands of type 'Step' and 'Position'. Add a second operator to Position, `public static Position operator +(Step step, Position place)`, whose body uses the first one: `place + step`. It should print:

                    ```text
                    (2, 2)
                    (2, 2)
                    ```
                    """,
                StarterCode = """
                    var camp = new Position(2, 3);
                    var north = new Step(0, -1);
                    Console.WriteLine(camp + north);
                    Console.WriteLine(north + camp);

                    readonly record struct Step(int X, int Y);

                    readonly record struct Position(int X, int Y)
                    {
                        public static Position operator +(Position place, Step step) =>
                            new Position(place.X + step.X, place.Y + step.Y);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "(2, 2)\n(2, 2)",
                MustContain = ["operator +(Step step, Position place)"],
                Hint = "The parameters' order is the order of the sides. Inside the new operator, place + step uses the operator you already have, so the sum is written only once.",
                Solution = """
                    var camp = new Position(2, 3);
                    var north = new Step(0, -1);
                    Console.WriteLine(camp + north);
                    Console.WriteLine(north + camp);

                    readonly record struct Step(int X, int Y);

                    readonly record struct Position(int X, int Y)
                    {
                        public static Position operator +(Position place, Step step) =>
                            new Position(place.X + step.X, place.Y + step.Y);

                        public static Position operator +(Step step, Position place) => place + step;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Rations for the road",
                Prompt = """
                    Write a readonly record struct `Supplies` with `Food` and `Water`, an operator -, an operator * that takes a Supplies and an int and multiplies both, and a ToString that gives `Food 12, Water 8`.

                    A day on the road takes Food 3 and Water 2, and the pack holds Food 20 and Water 10. Work out four days of rations with `day * 4`, and what's left in the pack after them:

                    ```text
                    Four days: Food 12, Water 8
                    Left in the pack: Food 8, Water 2
                    ```
                    """,
                ExpectedOutput = "Four days: Food 12, Water 8\nLeft in the pack: Food 8, Water 2",
                MustContain = ["operator *", "operator -", "day * 4"],
                MustNotContain = ["12", "Food 8"],
                Hint = "operator * has the same shape as +, but its second parameter is an int: (Supplies supplies, int times). It makes day * 4 work, though not 4 * day.",
                Solution = """
                    var day = new Supplies(3, 2);
                    var pack = new Supplies(20, 10);
                    var fourDays = day * 4;

                    Console.WriteLine($"Four days: {fourDays}");
                    Console.WriteLine($"Left in the pack: {pack - fourDays}");

                    readonly record struct Supplies(int Food, int Water)
                    {
                        public static Supplies operator -(Supplies left, Supplies right) =>
                            new Supplies(left.Food - right.Food, left.Water - right.Water);

                        public static Supplies operator *(Supplies supplies, int times) =>
                            new Supplies(supplies.Food * times, supplies.Water * times);

                        public override string ToString() => $"Food {Food}, Water {Water}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Gear on, gear off",
                Prompt = """
                    Write Bram's kit. `Stats` is a readonly record struct with `Might` and `Vigour`, operators + and -, and a ToString that gives `Might 14, Vigour 10`. `Gear` is a record with a `Name` and a Stats `Bonus`. The kit is an Iron helm (0 Might, 3 Vigour) and an Ember blade (4, 0), and nothing is worn at first: keep a bool for each piece in an array.

                    Print the kit numbered from 1, and Bram's stats. Then keep asking `Toggle which? (0 to stop)`. A piece that's off goes on, with +=; a piece that's on comes off, with -=. Print what happened and his stats each time, and `Bram sets off.` at the end.

                    If the player types `1`, `2`, `1` and `0`:

                    ```text
                    1. Iron helm
                    2. Ember blade
                    Bram: Might 14, Vigour 10
                    Toggle which? (0 to stop)
                    Bram puts on the Iron helm.
                    Bram: Might 14, Vigour 13
                    Toggle which? (0 to stop)
                    Bram puts on the Ember blade.
                    Bram: Might 18, Vigour 13
                    Toggle which? (0 to stop)
                    Bram takes off the Iron helm.
                    Bram: Might 18, Vigour 10
                    Toggle which? (0 to stop)
                    Bram sets off.
                    ```
                    """,
                Input = ["1", "2", "1", "0"],
                ExpectedOutput = "1. Iron helm\n2. Ember blade\nBram: Might 14, Vigour 10\nToggle which? (0 to stop)\nBram puts on the Iron helm.\nBram: Might 14, Vigour 13\nToggle which? (0 to stop)\nBram puts on the Ember blade.\nBram: Might 18, Vigour 13\nToggle which? (0 to stop)\nBram takes off the Iron helm.\nBram: Might 18, Vigour 10\nToggle which? (0 to stop)\nBram sets off.",
                MustContain = ["operator -", "+=", "-="],
                MustNotContain = ["18", "13"],
                Hint = "worn[slot] says whether that piece is on. Use it to choose between += and -=, then flip it with worn[slot] = !worn[slot];.",
                Solution = """
                    Gear[] kit = [new Gear("Iron helm", new Stats(0, 3)), new Gear("Ember blade", new Stats(4, 0))];
                    bool[] worn = new bool[kit.Length];
                    var bram = new Stats(14, 10);

                    for (int i = 0; i < kit.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {kit[i].Name}");
                    }

                    Console.WriteLine($"Bram: {bram}");

                    while (true)
                    {
                        Console.WriteLine("Toggle which? (0 to stop)");
                        int choice = int.Parse(Console.ReadLine() ?? "0");
                        if (choice == 0)
                        {
                            break;
                        }

                        int slot = choice - 1;
                        Gear piece = kit[slot];
                        if (worn[slot])
                        {
                            bram -= piece.Bonus;
                            Console.WriteLine($"Bram takes off the {piece.Name}.");
                        }
                        else
                        {
                            bram += piece.Bonus;
                            Console.WriteLine($"Bram puts on the {piece.Name}.");
                        }

                        worn[slot] = !worn[slot];
                        Console.WriteLine($"Bram: {bram}");
                    }

                    Console.WriteLine("Bram sets off.");

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public static Stats operator -(Stats left, Stats right) =>
                            new Stats(left.Might - right.Might, left.Vigour - right.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }

                    record Gear(string Name, Stats Bonus);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.2.d1",
                Prompt = """
                    The curse should be the blessing turned into its opposite, but this won't run: Sharpen reports **CS0023**, Operator '-' cannot be applied to operand of type 'Stats'. Fix it so it prints:

                    ```text
                    Cursed Bram: Might 11, Vigour 9
                    ```
                    """,
                BrokenCode = """
                    var bram = new Stats(14, 10);
                    var blessing = new Stats(3, 1);
                    Console.WriteLine($"Cursed Bram: {bram + -blessing}");

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }
                    """,
                ExpectedOutput = "Cursed Bram: Might 11, Vigour 9",
                Hint = "CS0023 is about an operator in front of a single value. Stats needs an operator - with one parameter.",
                Solution = """
                    var bram = new Stats(14, 10);
                    var blessing = new Stats(3, 1);
                    Console.WriteLine($"Cursed Bram: {bram + -blessing}");

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public static Stats operator -(Stats stats) => new Stats(-stats.Might, -stats.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.2.d2",
                Prompt = """
                    Taking the helm off should put Ayla back where she started, but her stats go negative instead. Fix the operator so it prints:

                    ```text
                    Helm on: Might 12, Vigour 11
                    Helm off: Might 12, Vigour 8
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Stats(12, 8);
                    var helm = new Stats(0, 3);

                    ayla += helm;
                    Console.WriteLine($"Helm on: {ayla}");
                    ayla -= helm;
                    Console.WriteLine($"Helm off: {ayla}");

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public static Stats operator -(Stats left, Stats right) =>
                            new Stats(right.Might - left.Might, right.Vigour - left.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }
                    """,
                ExpectedOutput = "Helm on: Might 12, Vigour 11\nHelm off: Might 12, Vigour 8",
                Hint = "In ayla -= helm, left is ayla and right is helm. Which one should be taken from the other?",
                Solution = """
                    var ayla = new Stats(12, 8);
                    var helm = new Stats(0, 3);

                    ayla += helm;
                    Console.WriteLine($"Helm on: {ayla}");
                    ayla -= helm;
                    Console.WriteLine($"Helm off: {ayla}");

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public static Stats operator -(Stats left, Stats right) =>
                            new Stats(left.Might - right.Might, left.Vigour - right.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How does C# tell -blessing apart from bram - blessing?",
                null,
                ["By the number of values: one for a minus in front, two for a minus between", "By the names of the parameters", "By the return type", "It can't, so a type can only have one of them"],
                0,
                "A minus in front works on one value, so its operator has one parameter. A minus between two values has two. They're different operators, and a type can have both."),
            new QuizQuestion(
                "Position has only operator +(Position place, Step step). What does north + camp do?",
                null,
                ["It doesn't compile: CS0019", "The same as camp + north", "It gives a Step", "It changes north"],
                0,
                "The parameters' order is the order of the sides. For a Step on the left, Position needs a second operator."),
            new QuizQuestion(
                "What does purse += reward; do, for a type with an operator +?",
                null,
                ["Runs your +, then stores the new value in purse", "Changes purse in place, without making a new value", "Nothing: it needs an operator += of its own", "Adds reward to purse twice"],
                0,
                "+= comes free from +: purse += reward means purse = purse + reward."),
            new QuizQuestion(
                "Why does Position - Position sensibly give a Step, not a Position?",
                null,
                ["Two places apart is a walk between them, as DateTime - DateTime gives a TimeSpan", "Operators must return a different type from their parameters", "A Position can't be negative", "Because Step is shorter to type"],
                0,
                "Choose the return type for what the answer means. The difference between two places is a distance to walk, not a third place."),
            new QuizQuestion(
                "Which declaration makes rations * 4 work, for rations of type Supplies?",
                null,
                ["public static Supplies operator *(Supplies supplies, int times)", "public static Supplies operator *(int times, Supplies supplies)", "public static Supplies operator *(Supplies supplies)", "public static int operator *(int left, int right)"],
                0,
                "The Supplies is on the left and the int on the right, so the parameters come in that order. The second one would make 4 * rations work instead."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.2.c1", "How do you declare a minus in front of a value, as in -blessing?", "An operator with one parameter: public static Stats operator -(Stats stats), returning the opposite."),
            new RecapCard("2.14.2.c2", "What does ayla += helm; mean?", "ayla = ayla + helm;. Your + makes a new value, and it's stored back in ayla."),
            new RecapCard("2.14.2.c3", "Does writing camp + north also give you north + camp?", "No. The parameters' order is the order of the sides, so each order needs its own operator."),
            new RecapCard("2.14.2.c4", "What should a - do, if the type also has +?", "Undo it: ayla + helm - helm should give ayla back."),
        ],
    };

    private static LessonContent ConversionOperators() => new()
    {
        LessonId = "2.14.3",
        Concept = """
            Lesson 1.11.3 showed C# turning an int into a double by itself, because nothing can be lost: an **implicit conversion**. Going the other way, from a double to an int, drops the fraction, so C# makes you ask for it with a **cast**, as in `(int)2.9`: an **explicit conversion**. Your own types can have both kinds. A **conversion operator** is an operator that turns your type into another, or another into yours: automatically if it's implicit, or with a cast if it's explicit.

            **Why you'd want it.** In Emberfall, quest rewards come in whole gold, but the purse counts copper, at 10,000 copper to a gold piece. Without a conversion, every reward needs the sum written out: `new Copper(reward.Amount * 10_000)`. With one, `Copper purse = reward;` just works. Going back is different. 25,000 copper is 2 whole gold, and the 5,000 copper left over doesn't make a gold piece. That direction should need a cast, so anyone reading the code can see that something is dropped.

            Think of a moneychanger at the market. Hand her a gold piece, and she gives you 10,000 copper: there's nothing to sign, because nothing is lost. Hand her 25,000 copper for gold, and you get 2 gold pieces; the 5,000 that doesn't make a whole coin is left out. A fair moneychanger makes you sign to say you know. The cast is your signature.

            **Two conversions:**

            ```
            Gold reward = new Gold(3);
            Copper purse = reward;
            Console.WriteLine(purse);

            Copper takings = new Copper(25_000);
            Gold bars = (Gold)takings;
            Console.WriteLine(bars);

            readonly record struct Gold(int Amount)
            {
                public static implicit operator Copper(Gold gold) => new Copper(gold.Amount * 10_000);
            }

            readonly record struct Copper(int Amount)
            {
                public static explicit operator Gold(Copper copper) => new Gold(copper.Amount / 10_000);
            }
            ```

            ```text
            Copper { Amount = 30000 }
            Gold { Amount = 2 }
            ```

            **Piece by piece:**

            - `public static`, as with every operator.
            - `implicit` or `explicit` says which kind of conversion it is.
            - `operator Copper` names the type it converts to. There's no separate return type: the type after operator is what it gives back.
            - `(Gold gold)` is the value being converted, of the type it converts from.
            - The body makes the new value. 3 gold is 30,000 copper. 25,000 copper is 2 gold, because dividing two ints drops the remainder (lesson 1.10.1), which is exactly the loss the cast warns about.

            **Implicit or explicit?**

            - implicit when the conversion always works and loses nothing. C# then uses it wherever it's needed: in an assignment, as an argument to a method, and with operators. If Copper has a +, `purse + reward` works with a Gold reward, because the gold turns into copper first.
            - explicit when something can be lost or changed. The cast in the code is the warning.

            When in doubt, make it explicit. An implicit conversion runs on lines that don't mention it, where nobody can see it.

            **The rules:**

            1. Write `public static implicit operator` or `public static explicit operator`, the type to convert to, and one parameter of the type to convert from.
            2. One of the two types must be the type you're writing it in.
            3. From one type to another there's only one conversion: implicit or explicit, never both.
            4. A cast works with an implicit conversion too, if you want to say it out loud. An explicit one can't be left out.
            5. A conversion makes a new value of another type; it doesn't make a Gold into a Copper. `is` and `as` (unit 2.9) ignore your conversions.

            **Common mistakes:**

            - Leaving out the cast: `Gold bars = takings;` is **CS0266**, Cannot implicitly convert type 'Copper' to 'Gold'. An explicit conversion exists (are you missing a cast?). Write `(Gold)takings`.
            - Converting where there's no conversion at all: **CS0029**, Cannot implicitly convert type 'Gold' to 'Silver', or with a cast, **CS0030**, Cannot convert type 'Gold' to 'Silver'.
            - Declaring the same conversion as both implicit and explicit: **CS0557**, Duplicate user-defined conversion in type 'Gold'. Keep the one that fits.
            - A conversion between two types that aren't the one it's written in: **CS0556**, which says a conversion must convert to or from the type it's in.
            - An implicit conversion that loses something. There's no error at all, and that's the trouble.
            """,
        UnderTheHood = """
            **Two method names.** Every implicit conversion compiles to a static method called op_Implicit, and every explicit one to op_Explicit. A type with several conversions has several methods with the same name and the same kind of parameter, differing only in what they return. C# won't let you write ordinary overloads like that, but .NET itself allows it, and conversions use it.

            **One of yours at a time.** When C# converts something by itself, it can put one of your conversions together with its own built-in ones, before or after it, but never two of yours in a row. If a Level converts implicitly to int, `long xp = level;` works: Level to int is yours, and int to long is built in. But if Silver converts to Copper and Copper to Gold, a Silver won't turn into Gold by itself, even with a cast. That would take two of yours, so you write each step.

            **Chosen while compiling.** Like operators, conversions are picked from the declared types, before the program runs.

            **.NET's own.** DateTimeOffset has an implicit conversion from DateTime (lesson 1.17.4), so a method that wants a DateTimeOffset accepts a DateTime. And Index, the type behind `^1` (lesson 1.15.2), has an implicit conversion from int, which is why a method that takes an Index accepts a plain 2.
            """,
        Examples =
        [
            new WorkedExample(
                "Gold into copper, and back",
                """
                Gold reward = new Gold(3);
                Copper purse = reward;
                Console.WriteLine(purse);

                Copper takings = new Copper(25_000);
                Gold bars = (Gold)takings;
                Console.WriteLine(bars);

                readonly record struct Gold(int Amount)
                {
                    public static implicit operator Copper(Gold gold) => new Copper(gold.Amount * 10_000);
                }

                readonly record struct Copper(int Amount)
                {
                    public static explicit operator Gold(Copper copper) => new Gold(copper.Amount / 10_000);
                }
                """,
                """
                This prints:

                ```text
                Copper { Amount = 30000 }
                Gold { Amount = 2 }
                ```

                Line 2 has no cast, but the compiler finds Gold's implicit conversion to Copper and runs it: 3 gold becomes 30,000 copper. Line 6 has a cast, which asks for Copper's explicit conversion to Gold: 25,000 / 10,000 is 2, and the remainder is dropped.

                Each conversion lives in the type it converts from, but either type would do: one side of each is the type it's written in.

                **Try this:** take the cast off line 6, so it reads `Gold bars = takings;`. The compiler refuses with CS0266, because that conversion is explicit.
                """),
            new WorkedExample(
                "A level in the sums",
                """
                var level = new Level(5);
                int vigour = 4;
                int maxHealth = 50 + level * 14 + vigour * 10;
                Console.WriteLine($"{level}: {maxHealth} health");

                Level next = (Level)75;
                Console.WriteLine($"Too high, so capped: {next}");

                readonly record struct Level(int Value)
                {
                    public static implicit operator int(Level level) => level.Value;

                    public static explicit operator Level(int value) => new Level(Math.Clamp(value, 1, 60));

                    public override string ToString() => $"Level {Value}";
                }
                """,
                """
                This prints:

                ```text
                Level 5: 160 health
                Too high, so capped: Level 60
                ```

                Emberfall's maximum health is 50 + level × 14 + Vigour × 10. Level has no * of its own, so for `level * 14` the compiler turns the level into an int with the implicit conversion and uses int's *. A Level is always a sensible int, so nothing can go wrong.

                The other way isn't safe. Levels run from 1 to 60, and not every int is one, so the conversion from int keeps the number inside that range with Math.Clamp. Because it can change the number, it's explicit, and the cast on `(Level)75` shows it.

                **Try this:** write `Level next = 75;` without the cast. It's CS0266: the conversion exists, but only when you ask for it.
                """),
            new WorkedExample(
                "Gold wherever copper is wanted",
                """
                Copper purse = new Copper(4_250);
                purse += new Gold(1);
                Console.WriteLine($"After the bounty: {purse}");

                Price("Rope", new Copper(300));
                Price("A night at the inn", new Gold(1));

                void Price(string item, Copper cost)
                {
                    Console.WriteLine($"{item}: {cost}");
                }

                readonly record struct Gold(int Amount)
                {
                    public static implicit operator Copper(Gold gold) => new Copper(gold.Amount * 10_000);
                }

                readonly record struct Copper(int Amount)
                {
                    public static Copper operator +(Copper left, Copper right) => new Copper(left.Amount + right.Amount);

                    public override string ToString() => $"{Amount} copper";
                }
                """,
                """
                This prints:

                ```text
                After the bounty: 14250 copper
                Rope: 300 copper
                A night at the inn: 10000 copper
                ```

                Copper's + takes two Coppers, and `purse += new Gold(1)` hands it a Gold. The implicit conversion turns the gold into 10,000 copper first, so the + fits. The same happens when Price, which wants a Copper, is given a Gold: the conversion runs on the way in.

                **Try this:** change implicit to explicit. Both lines that hand over a Gold stop compiling, and each would need a `(Copper)` cast.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Copper coins = new Gold(2);
                Console.WriteLine(coins.Amount);

                readonly record struct Gold(int Amount)
                {
                    public static implicit operator Copper(Gold gold) => new Copper(gold.Amount * 10_000);
                }

                readonly record struct Copper(int Amount);
                """,
                "What does this print?",
                ["20000", "2", "Error CS0266: a cast is needed", "200"],
                0,
                "The conversion is implicit, so it runs without a cast, and 2 gold is 20,000 copper."),
            new PredictQuestion(
                """
                Gold bars = new Copper(25_000);
                Console.WriteLine(bars.Amount);

                readonly record struct Gold(int Amount);

                readonly record struct Copper(int Amount)
                {
                    public static explicit operator Gold(Copper copper) => new Gold(copper.Amount / 10_000);
                }
                """,
                "What happens when you run this?",
                ["Error CS0266: the conversion is explicit, so it needs (Gold)", "It prints 2", "It prints 25000", "Error CS0029: there's no conversion at all"],
                0,
                "The conversion exists, but it's explicit, so it only runs when you ask with a cast. The message even asks: are you missing a cast?"),
            new PredictQuestion(
                """
                Gold bars = (Gold)new Copper(9_999);
                Console.WriteLine(bars.Amount);

                readonly record struct Gold(int Amount);

                readonly record struct Copper(int Amount)
                {
                    public static explicit operator Gold(Copper copper) => new Gold(copper.Amount / 10_000);
                }
                """,
                "What does this print?",
                ["0", "1", "9999", "0.9999"],
                0,
                "9,999 copper doesn't make a whole gold piece, and dividing two ints drops the remainder. That loss is why the conversion is explicit."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Silver into copper",
                Prompt = """
                    Write two readonly record structs, `Silver` and `Copper`, each with an int `Amount`. There are 100 copper in a silver, and nothing is lost going from silver to copper, so give Silver an implicit conversion to Copper. Use it to store 7 silver in a Copper variable without a cast, and print it:

                    ```text
                    Copper { Amount = 700 }
                    ```
                    """,
                ExpectedOutput = "Copper { Amount = 700 }",
                MustContain = ["implicit operator Copper"],
                MustNotContain = ["700", "(Copper)"],
                Hint = "public static implicit operator Copper(Silver silver), returning a new Copper with 100 times the amount. Then Copper coins = new Silver(7); needs no cast.",
                Solution = """
                    Copper coins = new Silver(7);
                    Console.WriteLine(coins);

                    readonly record struct Silver(int Amount)
                    {
                        public static implicit operator Copper(Silver silver) => new Copper(silver.Amount * 100);
                    }

                    readonly record struct Copper(int Amount);
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Sign for it",
                Prompt = """
                    This won't run: Sharpen reports **CS0266**, Cannot implicitly convert type 'Copper' to 'Gold'. An explicit conversion exists (are you missing a cast?). Fix the second line so it prints:

                    ```text
                    Gold { Amount = 3 }
                    ```
                    """,
                StarterCode = """
                    Copper takings = new Copper(31_500);
                    Gold bars = takings;
                    Console.WriteLine(bars);

                    readonly record struct Gold(int Amount);

                    readonly record struct Copper(int Amount)
                    {
                        public static explicit operator Gold(Copper copper) => new Gold(copper.Amount / 10_000);
                    }
                    """,
                ExpectedOutput = "Gold { Amount = 3 }",
                MustContain = ["(Gold)takings"],
                MustNotContain = ["implicit"],
                Hint = "The conversion is explicit, so it only runs when you ask for it with a cast: the type in brackets, in front of the value.",
                Solution = """
                    Copper takings = new Copper(31_500);
                    Gold bars = (Gold)takings;
                    Console.WriteLine(bars);

                    readonly record struct Gold(int Amount);

                    readonly record struct Copper(int Amount)
                    {
                        public static explicit operator Gold(Copper copper) => new Gold(copper.Amount / 10_000);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Leagues and miles",
                Prompt = """
                    Write readonly record structs `Leagues` and `Miles`, each with an int `Count`. A league is 3 miles. Give Leagues an implicit conversion to Miles, and Miles an explicit conversion to Leagues that counts whole leagues only. Convert 4 leagues to miles without a cast, and 14 miles to leagues with one:

                    ```text
                    4 leagues is 12 miles.
                    14 miles is 4 whole leagues.
                    ```
                    """,
                ExpectedOutput = "4 leagues is 12 miles.\n14 miles is 4 whole leagues.",
                MustContain = ["implicit operator Miles", "explicit operator Leagues", "(Leagues)"],
                MustNotContain = ["12", "4 whole"],
                Hint = "Leagues to miles never loses anything, so it's implicit. Miles to leagues drops the miles that don't make a whole league, so it's explicit and needs the cast.",
                Solution = """
                    Leagues road = new Leagues(4);
                    Miles walk = road;
                    Console.WriteLine($"{road.Count} leagues is {walk.Count} miles.");

                    Miles trail = new Miles(14);
                    Leagues whole = (Leagues)trail;
                    Console.WriteLine($"{trail.Count} miles is {whole.Count} whole leagues.");

                    readonly record struct Leagues(int Count)
                    {
                        public static implicit operator Miles(Leagues leagues) => new Miles(leagues.Count * 3);
                    }

                    readonly record struct Miles(int Count)
                    {
                        public static explicit operator Leagues(Miles miles) => new Leagues(miles.Count / 3);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e4",
                Tier = ExerciseTier.Core,
                Title = "A level in a sum",
                Prompt = """
                    Write a readonly record struct `Level` with an int `Value`, an implicit conversion to int, and a ToString that gives `Level 3`. Emberfall's maximum health is 50 + level × 14 + Vigour × 10. For a level 3 hero with Vigour 4, work it out with the level itself in the sum, `level * 14`, and print:

                    ```text
                    Level 3: 132 health
                    ```
                    """,
                ExpectedOutput = "Level 3: 132 health",
                MustContain = ["implicit operator int", "level * 14"],
                MustNotContain = ["132"],
                Hint = "public static implicit operator int(Level level) => level.Value;. Level has no * of its own, so C# turns the level into an int and uses int's *.",
                Solution = """
                    var level = new Level(3);
                    int vigour = 4;
                    int maxHealth = 50 + level * 14 + vigour * 10;
                    Console.WriteLine($"{level}: {maxHealth} health");

                    readonly record struct Level(int Value)
                    {
                        public static implicit operator int(Level level) => level.Value;

                        public override string ToString() => $"Level {Value}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the moneychanger's rate",
                Prompt = """
                    Without looking back, write readonly record structs `Gold` and `Copper`, each with an int `Amount`, with an implicit conversion from Gold to Copper and an explicit one from Copper to Gold, at 10000 copper to the gold piece.

                    Convert 3 gold to copper, then 25000 copper to whole gold. Work out the copper left over by turning the whole gold back into copper and taking that from the 25000:

                    ```text
                    3 gold is 30000 copper.
                    25000 copper is 2 whole gold, with 5000 copper left over.
                    ```
                    """,
                ExpectedOutput = "3 gold is 30000 copper.\n25000 copper is 2 whole gold, with 5000 copper left over.",
                MustContain = ["implicit operator Copper", "explicit operator Gold", "(Gold)"],
                MustNotContain = ["30000", "5000 copper"],
                Hint = "Gold to copper loses nothing, so it's implicit. Copper to gold drops the rest, so it's explicit, with a cast. Copper back = bars; then turns the whole gold into copper again.",
                Solution = """
                    Gold reward = new Gold(3);
                    Copper inCopper = reward;
                    Console.WriteLine($"{reward.Amount} gold is {inCopper.Amount} copper.");

                    Copper takings = new Copper(25000);
                    Gold bars = (Gold)takings;
                    Copper back = bars;
                    int leftOver = takings.Amount - back.Amount;
                    Console.WriteLine($"{takings.Amount} copper is {bars.Amount} whole gold, with {leftOver} copper left over.");

                    readonly record struct Gold(int Amount)
                    {
                        public static implicit operator Copper(Gold gold) => new Copper(gold.Amount * 10000);
                    }

                    readonly record struct Copper(int Amount)
                    {
                        public static explicit operator Gold(Copper copper) => new Gold(copper.Amount / 10000);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Too generous",
                Prompt = """
                    This prints `Bars: 2` with no complaint, and that's the problem: the 5000 copper left over vanished on a line that doesn't look as if it loses anything. Make the conversion explicit, and add the cast it then needs, so the loss is in plain sight. It still prints:

                    ```text
                    Bars: 2
                    ```
                    """,
                StarterCode = """
                    Copper takings = new Copper(25_000);
                    Gold bars = takings;
                    Console.WriteLine($"Bars: {bars.Amount}");

                    readonly record struct Gold(int Amount);

                    readonly record struct Copper(int Amount)
                    {
                        public static implicit operator Gold(Copper copper) => new Gold(copper.Amount / 10_000);
                    }
                    """,
                ExpectedOutput = "Bars: 2",
                MustContain = ["explicit operator Gold", "(Gold)takings"],
                MustNotContain = ["implicit"],
                Hint = "Change implicit to explicit, then run it: CS0266 points at the line that needs the cast.",
                Solution = """
                    Copper takings = new Copper(25_000);
                    Gold bars = (Gold)takings;
                    Console.WriteLine($"Bars: {bars.Amount}");

                    readonly record struct Gold(int Amount);

                    readonly record struct Copper(int Amount)
                    {
                        public static explicit operator Gold(Copper copper) => new Gold(copper.Amount / 10_000);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Paying in gold",
                Prompt = """
                    Write `Gold` and `Copper` as readonly record structs with an int `Amount`, Gold with an implicit conversion to Copper, and Copper with a ToString that gives `300 copper`. Among your statements, write a method `Price(string item, Copper cost)` that prints the item and its cost. Call it once with Copper, and once with Gold, letting the conversion turn the gold into copper:

                    ```text
                    Rope: 300 copper
                    A night at the inn: 10000 copper
                    ```
                    """,
                ExpectedOutput = "Rope: 300 copper\nA night at the inn: 10000 copper",
                MustContain = ["implicit operator Copper", "new Gold(1)"],
                MustNotContain = ["10000 copper", "(Copper)"],
                Hint = "An implicit conversion works for arguments too: Price wants a Copper, and a Gold turns into one on the way in.",
                Solution = """
                    Price("Rope", new Copper(300));
                    Price("A night at the inn", new Gold(1));

                    void Price(string item, Copper cost)
                    {
                        Console.WriteLine($"{item}: {cost}");
                    }

                    readonly record struct Gold(int Amount)
                    {
                        public static implicit operator Copper(Gold gold) => new Copper(gold.Amount * 10_000);
                    }

                    readonly record struct Copper(int Amount)
                    {
                        public override string ToString() => $"{Amount} copper";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The moneychanger",
                Prompt = """
                    Write the moneychanger's stall. Use `Gold` and `Copper` as readonly record structs with an int `Amount`, an implicit conversion from Gold to Copper and an explicit one from Copper to Gold, at 10000 copper to the gold piece.

                    Keep asking `Copper to change? (or done)`. Change each amount into whole gold with a cast, and give back the copper that doesn't make a whole gold piece. When the player types `done`, print `The moneychanger closes her shutters.`

                    If the player types `25000`, `9999` and `done`:

                    ```text
                    Copper to change? (or done)
                    2 gold, and 5000 copper back.
                    Copper to change? (or done)
                    0 gold, and 9999 copper back.
                    Copper to change? (or done)
                    The moneychanger closes her shutters.
                    ```
                    """,
                Input = ["25000", "9999", "done"],
                ExpectedOutput = "Copper to change? (or done)\n2 gold, and 5000 copper back.\nCopper to change? (or done)\n0 gold, and 9999 copper back.\nCopper to change? (or done)\nThe moneychanger closes her shutters.",
                MustContain = ["implicit operator Copper", "explicit operator Gold", "(Gold)"],
                Hint = "(Gold)coins gives the whole gold. Turning those back into Copper with the implicit conversion, and taking that from the coins, gives the change.",
                Solution = """
                    while (true)
                    {
                        Console.WriteLine("Copper to change? (or done)");
                        string answer = Console.ReadLine() ?? "done";
                        if (answer == "done")
                        {
                            break;
                        }

                        var coins = new Copper(int.Parse(answer));
                        Gold bars = (Gold)coins;
                        Copper inBars = bars;
                        Console.WriteLine($"{bars.Amount} gold, and {coins.Amount - inBars.Amount} copper back.");
                    }

                    Console.WriteLine("The moneychanger closes her shutters.");

                    readonly record struct Gold(int Amount)
                    {
                        public static implicit operator Copper(Gold gold) => new Copper(gold.Amount * 10_000);
                    }

                    readonly record struct Copper(int Amount)
                    {
                        public static explicit operator Gold(Copper copper) => new Gold(copper.Amount / 10_000);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.3.d1",
                Prompt = """
                    This won't run: Sharpen reports **CS0557**, Duplicate user-defined conversion in type 'Gold'. Gold to copper never loses anything. Keep the right conversion, so it prints:

                    ```text
                    30000
                    50000
                    ```
                    """,
                BrokenCode = """
                    Copper reward = new Gold(3);
                    Copper bounty = (Copper)new Gold(5);
                    Console.WriteLine(reward.Amount);
                    Console.WriteLine(bounty.Amount);

                    readonly record struct Gold(int Amount)
                    {
                        public static implicit operator Copper(Gold gold) => new Copper(gold.Amount * 10_000);

                        public static explicit operator Copper(Gold gold) => new Copper(gold.Amount * 10_000);
                    }

                    readonly record struct Copper(int Amount);
                    """,
                ExpectedOutput = "30000\n50000",
                Hint = "There can only be one conversion from Gold to Copper. It never loses anything, so which kind should it be? A cast still works with an implicit conversion.",
                Solution = """
                    Copper reward = new Gold(3);
                    Copper bounty = (Copper)new Gold(5);
                    Console.WriteLine(reward.Amount);
                    Console.WriteLine(bounty.Amount);

                    readonly record struct Gold(int Amount)
                    {
                        public static implicit operator Copper(Gold gold) => new Copper(gold.Amount * 10_000);
                    }

                    readonly record struct Copper(int Amount);
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.3.d2",
                Prompt = """
                    This won't run: Sharpen reports **CS0030**, Cannot convert type 'Silver' to 'Gold'. Silver converts to Copper, and Copper converts to Gold, but C# won't put two of your conversions together by itself. Fix the cast so it goes through Copper and prints:

                    ```text
                    Gold { Amount = 2 }
                    ```
                    """,
                BrokenCode = """
                    var takings = new Silver(250);
                    Gold bars = (Gold)takings;
                    Console.WriteLine(bars);

                    readonly record struct Gold(int Amount);

                    readonly record struct Silver(int Amount)
                    {
                        public static implicit operator Copper(Silver silver) => new Copper(silver.Amount * 100);
                    }

                    readonly record struct Copper(int Amount)
                    {
                        public static explicit operator Gold(Copper copper) => new Gold(copper.Amount / 10_000);
                    }
                    """,
                ExpectedOutput = "Gold { Amount = 2 }",
                Hint = "Cast to Copper first, then cast that to Gold: (Gold)(Copper)takings. Each cast uses one of your conversions.",
                Solution = """
                    var takings = new Silver(250);
                    Gold bars = (Gold)(Copper)takings;
                    Console.WriteLine(bars);

                    readonly record struct Gold(int Amount);

                    readonly record struct Silver(int Amount)
                    {
                        public static implicit operator Copper(Silver silver) => new Copper(silver.Amount * 100);
                    }

                    readonly record struct Copper(int Amount)
                    {
                        public static explicit operator Gold(Copper copper) => new Gold(copper.Amount / 10_000);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When should a conversion operator be implicit?",
                null,
                ["When it always works and never loses anything", "Whenever it saves typing a cast", "When it might lose a little, such as a remainder", "Never: conversions should always be explicit"],
                0,
                "An implicit conversion runs without anyone writing anything, so it must be safe every time. If something can be lost, make it explicit."),
            new QuizQuestion(
                "Copper has public static explicit operator Gold(Copper copper). Which line compiles?",
                null,
                ["Gold bars = (Gold)coins;", "Gold bars = coins;", "Gold bars = Gold(coins);", "Gold bars = coins as Gold;"],
                0,
                "An explicit conversion runs only when you ask with a cast. as ignores your conversions, and Gold(coins) isn't a cast."),
            new QuizQuestion(
                "Gold converts implicitly to Copper, and Copper implicitly to Silver. What does Silver purse = new Gold(1); do?",
                null,
                ["It doesn't compile: C# won't put two of your conversions together", "It gives 1 silver", "It gives 100 silver", "It goes through Copper by itself"],
                0,
                "C# uses at most one of your conversions at a time. Write the step through Copper yourself."),
            new QuizQuestion(
                "What's wrong with an implicit conversion that drops a remainder?",
                null,
                ["The loss happens silently, on a line that doesn't look as if it loses anything", "It's error CS0557", "It runs more slowly than a cast", "Nothing: implicit conversions can't lose anything"],
                0,
                "The compiler can't tell what you meant. Making lossy conversions explicit is your job, so the cast shows the loss."),
            new QuizQuestion(
                "What does CS0266 mean?",
                null,
                ["An explicit conversion exists, but there's no cast", "There's no conversion between the two types", "The same conversion is declared twice", "The conversion lost data"],
                0,
                "Its message ends: An explicit conversion exists (are you missing a cast?). Add the cast."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.3.c1", "What is a conversion operator?", "An operator that turns one type into another: an implicit one runs by itself, and an explicit one needs a cast."),
            new RecapCard("2.14.3.c2", "How do you declare an implicit conversion from Gold to Copper?", "public static implicit operator Copper(Gold gold), returning a new Copper made from the gold."),
            new RecapCard("2.14.3.c3", "Implicit or explicit: how do you choose?", "Implicit only when it always works and loses nothing. If anything can be lost or changed, explicit, so the cast shows it."),
            new RecapCard("2.14.3.c4", "How many of your conversions will C# put together by itself?", "One. It may add its own built-in conversions before or after, but never a second one of yours."),
        ],
    };

    private static LessonContent Indexers() => new()
    {
        LessonId = "2.14.4",
        Concept = """
            Arrays have square brackets: `slots[2]` reads the element at index 2 (lesson 1.8.2), and `slots[2] = "Rope"` changes it. Strings have them too: `name[0]` is the first character. Your own types can have them. An **indexer** is a member that lets your objects be used with [ ], like an array.

            **Why you'd want it.** A bag keeps its slots in a private array, so other code can't reach in and break its rules (lesson 2.2.2). But then reading a slot takes a method, `bag.Get(2)`, and filling one takes another, `bag.Put(2, "Rope")`. With an indexer, the bag reads like the array inside it, `bag[2]`, while the class still decides what each read and write does.

            Think of the board of keys behind an innkeeper's desk. You ask for room 4, and the innkeeper hands you its key. You never reach behind the desk yourself, and you don't need to know how the keys are hung. An indexer is the innkeeper: you ask by number, and the class answers.

            **A bag with brackets:**

            ```
            var bag = new Bag();
            bag[1] = "Rope";
            Console.WriteLine(bag[0]);
            Console.WriteLine(bag[1]);

            class Bag
            {
                private readonly string[] _slots = ["Bread", "empty", "Torch"];

                public string this[int slot]
                {
                    get => _slots[slot];
                    set => _slots[slot] = value;
                }
            }
            ```

            ```text
            Bread
            Rope
            ```

            **Piece by piece:**

            - `public string this[int slot]` declares the indexer. It looks like a property (lesson 2.3.1) whose name is `this`, with a parameter in square brackets. string is the type of what `bag[...]` gives you.
            - `int slot` is the parameter: whatever goes between the brackets. In `bag[0]`, slot is 0.
            - get runs when code reads `bag[0]`, and returns that slot's item.
            - set runs when code writes `bag[1] = "Rope"`. As in a property's set (lesson 2.3.2), the new value arrives in `value`, and slot holds the 1.
            - `_slots` is the private array behind it all. Nothing outside the class can reach it except through the indexer. It's readonly, so it always holds the same array, but that array's elements can still change.

            **Read-only.** Leave out set, and the indexer can be read but not written. A get-only indexer can be written in one line with =>:

            ```
            public string this[int position] => _members[position];
            ```

            string's own indexer is like that, which is why `name[0] = 'A';` won't compile: strings are immutable (lesson 1.9.6).

            **Other parameters.** The parameter can be any type, and there can be more than one. A stat sheet can be read by name, `sheet["might"]`, and a map by row and column, `map[2, 5]`:

            ```
            public int this[string stat] => stat switch
            {
                "might" => Might,
                "vigour" => Vigour,
                _ => 0,
            };

            public char this[int row, int column] => _tiles[row, column];
            ```

            **The rules:**

            1. Write the access modifier, the type, `this`, and the parameters in square brackets.
            2. get runs for a read and set for a write, with the new value in `value`. Leave out set to make it read-only.
            3. It needs at least one parameter, of any type, and can have several.
            4. A type can have more than one indexer, as long as their parameters differ, like overloads (lesson 1.13.2): `this[int slot]` and `this[string name]` side by side.
            5. Give the type a Length property, or one called Count, as well as an int indexer, and `bag[^1]` works too, as with arrays (lesson 1.15.2).

            **Common mistakes:**

            - Brackets on a type with no indexer: **CS0021**, Cannot apply indexing with [] to an expression of type 'Bag'.
            - Writing through an indexer with no set: **CS0200**, Property or indexer 'Party.this[int]' cannot be assigned to -- it is read only.
            - A number outside the array. The array inside does what arrays do, and the program stops with an IndexOutOfRangeException (lesson 1.8.3). Check numbers that come from the player before you use them.
            - Counting from 1 in the indexer but from 0 in the array, or the other way round: an off-by-one error (lesson 1.19.5). Decide which the indexer counts from, and convert once, inside it.
            """,
        UnderTheHood = """
            **A property with parameters.** The compiler turns an indexer into a property called Item, whose get and set become methods. `bag[1] = "Rope"` compiles to a call like `bag.set_Item(1, "Rope")`, with the new value as the last argument. Because the name Item is taken, a class with an indexer can't also have a member called Item.

            **Arrays are different.** An array's brackets aren't an indexer at all. The compiler turns them into special instructions for reading and writing elements, which is part of why arrays are so fast.

            **How ^1 works on your type.** When the compiler meets `bag[^1]` and the type has an int indexer and a Length or Count property, it rewrites it as `bag[bag.Length - 1]`. Ranges, such as `bag[1..3]`, need a method called Slice as well, which is rarer.

            **You'll meet many.** string's read-only indexer gives a char. List, in unit 3.1, has an int indexer much like your bag's, and Dictionary, in unit 3.2, has one that takes a key, such as a name. Once you can write indexers, theirs hold no mystery.
            """,
        Examples =
        [
            new WorkedExample(
                "A bag with slots",
                """
                var bag = new Bag();
                bag[1] = "Rope";
                Console.WriteLine(bag[0]);
                Console.WriteLine(bag[1]);

                class Bag
                {
                    private readonly string[] _slots = ["Bread", "empty", "Torch"];

                    public string this[int slot]
                    {
                        get => _slots[slot];
                        set => _slots[slot] = value;
                    }
                }
                """,
                """
                This prints `Bread` and then `Rope`.

                Line 2 writes through the indexer, so its set runs with slot 1 and value "Rope", and the array's second element changes. Lines 3 and 4 read, so get runs, once with slot 0 and once with slot 1. The code at the top never sees the array; it only ever talks to the bag.

                **Try this:** add `bag[2] += " (lit)";` and print `bag[2]`. += reads through get and then writes through set, just as it does with a property, so it prints `Torch (lit)`.
                """),
            new WorkedExample(
                "The party, in order",
                """
                var party = new Party(["Ayla", "Bram", "Wren"]);

                for (int i = 0; i < party.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {party[i]}");
                }

                Console.WriteLine($"Leading: {party[0]}");
                Console.WriteLine($"Rear guard: {party[^1]}");

                class Party(string[] members)
                {
                    private readonly string[] _members = members;

                    public int Length => _members.Length;

                    public string this[int position] => _members[position];
                }
                """,
                """
                This prints:

                ```text
                1. Ayla
                2. Bram
                3. Wren
                Leading: Ayla
                Rear guard: Wren
                ```

                The indexer has only a get, written in one line, so the party can be read but not rearranged from outside. With a Length property, a for loop walks it exactly as it would an array.

                Because Party has both an int indexer and Length, `party[^1]` works too: the compiler turns it into `party[party.Length - 1]`.

                **Try this:** add `party[0] = "Cole";`. The compiler refuses with CS0200: the indexer has no set.
                """),
            new WorkedExample(
                "A stat sheet read by name",
                """
                var sheet = new StatSheet(12, 8, 10);
                string[] names = ["might", "finesse", "vigour", "luck"];

                foreach (string name in names)
                {
                    Console.WriteLine($"{name}: {sheet[name]}");
                }

                class StatSheet(int might, int finesse, int vigour)
                {
                    public int Might { get; } = might;
                    public int Finesse { get; } = finesse;
                    public int Vigour { get; } = vigour;

                    public int this[string stat] => stat switch
                    {
                        "might" => Might,
                        "finesse" => Finesse,
                        "vigour" => Vigour,
                        _ => 0,
                    };
                }
                """,
                """
                This prints:

                ```text
                might: 12
                finesse: 8
                vigour: 10
                luck: 0
                ```

                This indexer takes a string, not a number. Its get is a switch expression (lesson 1.12.2) that picks the property the name asks for, and the discard gives 0 for any name the sheet doesn't know. That's handy when a stat's name comes from somewhere else, such as a command the player types.

                **Try this:** give the sheet a fourth stat, Lore, through its primary constructor, and add a case for "lore" to the switch.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var bag = new Bag();
                bag[2] = "Rope";
                Console.WriteLine(bag[0] + " " + bag[2]);

                class Bag
                {
                    private readonly string[] _slots = ["Bread", "Torch", "empty"];

                    public string this[int slot]
                    {
                        get => _slots[slot];
                        set => _slots[slot] = value;
                    }
                }
                """,
                "What does this print?",
                ["Bread Rope", "Bread empty", "Torch Rope", "Rope Rope"],
                0,
                "bag[2] = \"Rope\" runs set, which changes the element at index 2. Then get reads index 0, still Bread, and index 2, now Rope."),
            new PredictQuestion(
                """
                var party = new Party(["Ayla", "Bram"]);
                party[1] = "Wren";

                class Party(string[] members)
                {
                    private readonly string[] _members = members;

                    public string this[int position] => _members[position];
                }
                """,
                "What happens when you run this?",
                ["Error CS0200: the indexer has no set, so it can't be written", "Bram is replaced by Wren", "Ayla is replaced by Wren", "Error CS0021: Party has no indexer"],
                0,
                "Party has an indexer, but only with a get. Without a set, party[1] can be read but not given a value."),
            new PredictQuestion(
                """
                var party = new Party(["Ayla", "Bram", "Wren"]);
                Console.WriteLine(party[^1]);

                class Party(string[] members)
                {
                    private readonly string[] _members = members;

                    public int Length => _members.Length;

                    public string this[int position] => _members[position];
                }
                """,
                "What does this print?",
                ["Wren", "Ayla", "Error: ^ only works on arrays", "Bram"],
                0,
                "With an int indexer and a Length property, ^1 works on your type too. The compiler turns it into party[party.Length - 1], which is index 2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The tavern shelf",
                Prompt = """
                    Write a class `Shelf` with a private array holding `Ale`, `Bread` and `Cheese`, and a read-only indexer, `public string this[int place]`. Make a shelf called `shelf`, and print the first and last things on it through the indexer:

                    ```text
                    Ale
                    Cheese
                    ```
                    """,
                ExpectedOutput = "Ale\nCheese",
                MustContain = ["this[int", "shelf[0]", "shelf[2]"],
                Hint = "An indexer is like a property called this, with its parameter in square brackets. A read-only one can be one line: => _goods[place];.",
                Solution = """
                    var shelf = new Shelf();
                    Console.WriteLine(shelf[0]);
                    Console.WriteLine(shelf[2]);

                    class Shelf
                    {
                        private readonly string[] _goods = ["Ale", "Bread", "Cheese"];

                        public string this[int place] => _goods[place];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Let it be written",
                Prompt = """
                    This won't run: Sharpen reports **CS0200**, Property or indexer 'Bag.this[int]' cannot be assigned to -- it is read only. Give the indexer a set as well as a get, so it prints:

                    ```text
                    Bread, Rope, Torch
                    ```
                    """,
                StarterCode = """
                    var bag = new Bag();
                    bag[1] = "Rope";
                    Console.WriteLine($"{bag[0]}, {bag[1]}, {bag[2]}");

                    class Bag
                    {
                        private readonly string[] _slots = ["Bread", "empty", "Torch"];

                        public string this[int slot] => _slots[slot];
                    }
                    """,
                ExpectedOutput = "Bread, Rope, Torch",
                MustContain = ["value"],
                Hint = "Write the indexer with braces, as a property with both accessors: get => _slots[slot]; and set => _slots[slot] = value;.",
                Solution = """
                    var bag = new Bag();
                    bag[1] = "Rope";
                    Console.WriteLine($"{bag[0]}, {bag[1]}, {bag[2]}");

                    class Bag
                    {
                        private readonly string[] _slots = ["Bread", "empty", "Torch"];

                        public string this[int slot]
                        {
                            get => _slots[slot];
                            set => _slots[slot] = value;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Roll call",
                Prompt = """
                    Write a class `Party` with a primary constructor that takes an array of names, a `Length` property, and a read-only indexer. Make a party of Ayla, Bram and Wren, and print them numbered from 1, with a for loop that uses `party.Length` and `party[i]`:

                    ```text
                    1. Ayla
                    2. Bram
                    3. Wren
                    ```
                    """,
                ExpectedOutput = "1. Ayla\n2. Bram\n3. Wren",
                MustContain = ["this[int", "party.Length", "party[i]"],
                Hint = "Keep the names in a private field set from the primary constructor's parameter. Length is => _members.Length; and the indexer is => _members[position];.",
                Solution = """
                    var party = new Party(["Ayla", "Bram", "Wren"]);

                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {party[i]}");
                    }

                    class Party(string[] members)
                    {
                        private readonly string[] _members = members;

                        public int Length => _members.Length;

                        public string this[int position] => _members[position];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e4",
                Tier = ExerciseTier.Core,
                Title = "No brackets yet",
                Prompt = """
                    This won't run: Sharpen reports **CS0021**, Cannot apply indexing with [] to an expression of type 'QuestLog'. QuestLog has a Get method instead. Replace it with a read-only indexer, so `log[1]` works and the program prints:

                    ```text
                    The drowned bell
                    ```
                    """,
                StarterCode = """
                    var log = new QuestLog(["Wolves at the mill", "The drowned bell", "Smoke on the ridge"]);
                    Console.WriteLine(log[1]);

                    class QuestLog(string[] quests)
                    {
                        private readonly string[] _quests = quests;

                        public string Get(int index) => _quests[index];
                    }
                    """,
                ExpectedOutput = "The drowned bell",
                MustContain = ["this[int"],
                MustNotContain = ["Get("],
                Hint = "Keep the parameter and the body. The name Get and its round brackets become this and square brackets.",
                Solution = """
                    var log = new QuestLog(["Wolves at the mill", "The drowned bell", "Smoke on the ridge"]);
                    Console.WriteLine(log[1]);

                    class QuestLog(string[] quests)
                    {
                        private readonly string[] _quests = quests;

                        public string this[int index] => _quests[index];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the backpack",
                Prompt = """
                    Without looking back, write a class `Backpack` whose constructor takes a number of slots and fills each one with `empty`, a `Length` property, and an indexer with a get and a set. Make a 4-slot backpack, put `Rope` in slot 0 and `Healing potion` in slot 2, and print every slot, numbered from 1:

                    ```text
                    Slot 1: Rope
                    Slot 2: empty
                    Slot 3: Healing potion
                    Slot 4: empty
                    ```
                    """,
                ExpectedOutput = "Slot 1: Rope\nSlot 2: empty\nSlot 3: Healing potion\nSlot 4: empty",
                MustContain = ["this[int", "value"],
                Hint = "The constructor makes the array with new string[size] and fills it in a for loop. The indexer's get and set both use _slots[slot].",
                Solution = """
                    var pack = new Backpack(4);
                    pack[0] = "Rope";
                    pack[2] = "Healing potion";

                    for (int i = 0; i < pack.Length; i++)
                    {
                        Console.WriteLine($"Slot {i + 1}: {pack[i]}");
                    }

                    class Backpack
                    {
                        private readonly string[] _slots;

                        public Backpack(int size)
                        {
                            _slots = new string[size];
                            for (int i = 0; i < size; i++)
                            {
                                _slots[i] = "empty";
                            }
                        }

                        public int Length => _slots.Length;

                        public string this[int slot]
                        {
                            get => _slots[slot];
                            set => _slots[slot] = value;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Stats by name",
                Prompt = """
                    Write a class `StatSheet` with read-only `Might`, `Finesse` and `Vigour`, set from a primary constructor, and a read-only indexer that takes a stat's name as a string and gives its value, or 0 for a name it doesn't know. Make it ignore capitals by switching on the name in lower case.

                    Make a sheet with 12, 8 and 10, and print the stats named in this array, `["Might", "vigour", "FINESSE", "luck"]`:

                    ```text
                    Might: 12
                    vigour: 10
                    FINESSE: 8
                    luck: 0
                    ```
                    """,
                ExpectedOutput = "Might: 12\nvigour: 10\nFINESSE: 8\nluck: 0",
                MustContain = ["this[string", "ToLower"],
                Hint = "The indexer's body can be a switch expression on stat.ToLower(), with a case for each stat's name in lower case and _ => 0 for the rest.",
                Solution = """
                    var sheet = new StatSheet(12, 8, 10);
                    string[] names = ["Might", "vigour", "FINESSE", "luck"];

                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: {sheet[name]}");
                    }

                    class StatSheet(int might, int finesse, int vigour)
                    {
                        public int Might { get; } = might;
                        public int Finesse { get; } = finesse;
                        public int Vigour { get; } = vigour;

                        public int this[string stat] => stat.ToLower() switch
                        {
                            "might" => Might,
                            "finesse" => Finesse,
                            "vigour" => Vigour,
                            _ => 0,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Mark the map",
                Prompt = """
                    This won't run: Sharpen reports **CS0021**, Cannot apply indexing with [] to an expression of type 'TileMap'. Give TileMap an indexer with two parameters, `this[int row, int column]`, that gets and sets a tile, so a T for treasure goes in row 1, column 3, and the program prints:

                    ```text
                    Under the hero: @
                    #####
                    #..T#
                    #.@.#
                    #####
                    ```
                    """,
                StarterCode = """
                    var map = new TileMap(["#####", "#...#", "#.@.#", "#####"]);
                    map[1, 3] = 'T';
                    Console.WriteLine($"Under the hero: {map[2, 2]}");
                    map.Draw();

                    class TileMap
                    {
                        private readonly char[,] _tiles;

                        public TileMap(string[] rows)
                        {
                            _tiles = new char[rows.Length, rows[0].Length];
                            for (int row = 0; row < rows.Length; row++)
                            {
                                for (int column = 0; column < rows[row].Length; column++)
                                {
                                    _tiles[row, column] = rows[row][column];
                                }
                            }
                        }

                        public void Draw()
                        {
                            for (int row = 0; row < _tiles.GetLength(0); row++)
                            {
                                for (int column = 0; column < _tiles.GetLength(1); column++)
                                {
                                    Console.Write(_tiles[row, column]);
                                }

                                Console.WriteLine();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Under the hero: @\n#####\n#..T#\n#.@.#\n#####",
                MustContain = ["this[int row, int column]"],
                Hint = "public char this[int row, int column], with get => _tiles[row, column]; and set => _tiles[row, column] = value;.",
                Solution = """
                    var map = new TileMap(["#####", "#...#", "#.@.#", "#####"]);
                    map[1, 3] = 'T';
                    Console.WriteLine($"Under the hero: {map[2, 2]}");
                    map.Draw();

                    class TileMap
                    {
                        private readonly char[,] _tiles;

                        public TileMap(string[] rows)
                        {
                            _tiles = new char[rows.Length, rows[0].Length];
                            for (int row = 0; row < rows.Length; row++)
                            {
                                for (int column = 0; column < rows[row].Length; column++)
                                {
                                    _tiles[row, column] = rows[row][column];
                                }
                            }
                        }

                        public char this[int row, int column]
                        {
                            get => _tiles[row, column];
                            set => _tiles[row, column] = value;
                        }

                        public void Draw()
                        {
                            for (int row = 0; row < _tiles.GetLength(0); row++)
                            {
                                for (int column = 0; column < _tiles.GetLength(1); column++)
                                {
                                    Console.Write(_tiles[row, column]);
                                }

                                Console.WriteLine();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The innkeeper's rooms",
                Prompt = """
                    Write the inn's room book. `Inn` has five rooms, numbered 1 to 5 the way guests count them, kept in a private array in which every room starts `free`. Give it a `Rooms` property that gives 5, and an indexer `this[int room]` that gets and sets the guest in a room, turning the room number into the array's index inside.

                    Keep asking `Room? (0 to finish)`. If the room is taken, say who has it; if it's free, ask `Guest?` and put them in it. When the player types 0, print every room.

                    If the player types `4`, `Ayla`, `1`, `Bram`, `4` and `0`:

                    ```text
                    Room? (0 to finish)
                    Guest?
                    Room? (0 to finish)
                    Guest?
                    Room? (0 to finish)
                    Room 4 is taken by Ayla.
                    Room? (0 to finish)
                    Room 1: Bram
                    Room 2: free
                    Room 3: free
                    Room 4: Ayla
                    Room 5: free
                    ```
                    """,
                Input = ["4", "Ayla", "1", "Bram", "4", "0"],
                ExpectedOutput = "Room? (0 to finish)\nGuest?\nRoom? (0 to finish)\nGuest?\nRoom? (0 to finish)\nRoom 4 is taken by Ayla.\nRoom? (0 to finish)\nRoom 1: Bram\nRoom 2: free\nRoom 3: free\nRoom 4: Ayla\nRoom 5: free",
                MustContain = ["this[int room]"],
                Hint = "Inside the indexer, room 1 is index 0, so both get and set use _guests[room - 1]. Everywhere outside it counts from 1, the way guests do.",
                Solution = """
                    var inn = new Inn();

                    while (true)
                    {
                        Console.WriteLine("Room? (0 to finish)");
                        int room = int.Parse(Console.ReadLine() ?? "0");
                        if (room == 0)
                        {
                            break;
                        }

                        if (inn[room] != "free")
                        {
                            Console.WriteLine($"Room {room} is taken by {inn[room]}.");
                            continue;
                        }

                        Console.WriteLine("Guest?");
                        inn[room] = Console.ReadLine() ?? "";
                    }

                    for (int room = 1; room <= inn.Rooms; room++)
                    {
                        Console.WriteLine($"Room {room}: {inn[room]}");
                    }

                    class Inn
                    {
                        private readonly string[] _guests = ["free", "free", "free", "free", "free"];

                        public int Rooms => _guests.Length;

                        public string this[int room]
                        {
                            get => _guests[room - 1];
                            set => _guests[room - 1] = value;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.4.d1",
                Prompt = """
                    The guests are in the wrong rooms: Bram booked room 1, but room 1 shows Ayla. Rooms count from 1 and the array from 0. Fix the indexer so it prints:

                    ```text
                    Room 1: Bram
                    Room 2: Ayla
                    Room 3: Wren
                    ```
                    """,
                BrokenCode = """
                    var inn = new Inn(["Bram", "Ayla", "Wren", "free"]);
                    for (int room = 1; room <= 3; room++)
                    {
                        Console.WriteLine($"Room {room}: {inn[room]}");
                    }

                    class Inn(string[] guests)
                    {
                        private readonly string[] _guests = guests;

                        public string this[int room] => _guests[room];
                    }
                    """,
                ExpectedOutput = "Room 1: Bram\nRoom 2: Ayla\nRoom 3: Wren",
                Hint = "Room 1 is at index 0. Turn the room number into an index once, inside the indexer.",
                Solution = """
                    var inn = new Inn(["Bram", "Ayla", "Wren", "free"]);
                    for (int room = 1; room <= 3; room++)
                    {
                        Console.WriteLine($"Room {room}: {inn[room]}");
                    }

                    class Inn(string[] guests)
                    {
                        private readonly string[] _guests = guests;

                        public string this[int room] => _guests[room - 1];
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.4.d2",
                Prompt = """
                    Putting Rope in slot 1 should change the bag, but slot 1 still says empty. Fix the indexer so it prints:

                    ```text
                    Bread, Rope, Torch
                    ```
                    """,
                BrokenCode = """
                    var bag = new Bag();
                    bag[1] = "Rope";
                    Console.WriteLine($"{bag[0]}, {bag[1]}, {bag[2]}");

                    class Bag
                    {
                        private readonly string[] _slots = ["Bread", "empty", "Torch"];

                        public string this[int slot]
                        {
                            get => _slots[slot];
                            set => value = _slots[slot];
                        }
                    }
                    """,
                ExpectedOutput = "Bread, Rope, Torch",
                Hint = "In set, the new value arrives in value, and it needs to go into the array. Which side of the = should each be on?",
                Solution = """
                    var bag = new Bag();
                    bag[1] = "Rope";
                    Console.WriteLine($"{bag[0]}, {bag[1]}, {bag[2]}");

                    class Bag
                    {
                        private readonly string[] _slots = ["Bread", "empty", "Torch"];

                        public string this[int slot]
                        {
                            get => _slots[slot];
                            set => _slots[slot] = value;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an indexer?",
                null,
                ["A member that lets your objects be used with [ ], like an array", "The number of an element in an array", "A loop that visits every element", "A property that counts elements"],
                0,
                "An indexer gives your type square brackets. The class decides what reading and writing through them does."),
            new QuizQuestion(
                "In this indexer, what does string say?",
                "public string this[int slot]",
                ["What bag[...] gives you: a string", "The type of the number between the brackets", "The name of the indexer", "That the bag can only hold one string"],
                0,
                "As with a property, the type comes before the name. The parameter's type, int, is inside the brackets."),
            new QuizQuestion(
                "When does an indexer's set run?",
                null,
                ["When code writes through it, as in bag[1] = \"Rope\";", "When code reads bag[1]", "When the bag is made", "Every time get runs"],
                0,
                "get runs for a read, and set for a write, with the new value in value, exactly like a property's accessors."),
            new QuizQuestion(
                "Party has a get-only indexer. What does party[0] = \"Cole\"; do?",
                null,
                ["It doesn't compile: CS0200", "It replaces the first member with Cole", "It adds Cole to the party", "It stops with an exception when it runs"],
                0,
                "Without a set, the indexer can be read but not written, just like a property with only a get."),
            new QuizQuestion(
                "What does a type need for party[^1] to work?",
                null,
                ["An int indexer and a Length or Count property", "A method called Last", "To be an array", "A set accessor"],
                0,
                "With both, the compiler rewrites party[^1] as party[party.Length - 1]."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.4.c1", "What is an indexer?", "A member that lets your objects be used with [ ], like an array: public string this[int slot] { get ...; set ...; }."),
            new RecapCard("2.14.4.c2", "How do you make an indexer read-only?", "Leave out set. A get-only indexer can be one line: public string this[int i] => _items[i];"),
            new RecapCard("2.14.4.c3", "Can an indexer take a string, or two numbers?", "Yes. Its parameters can be any types, and there can be several, as in map[row, column]."),
            new RecapCard("2.14.4.c4", "Where does the new value arrive in an indexer's set?", "In value, just like a property's set. The contents of the brackets arrive in the parameters."),
        ],
    };

    private static LessonContent WhenNotToOverload() => new()
    {
        LessonId = "2.14.5",
        Concept = """
            You can now give your types operators, conversions and square brackets. This lesson is about when not to. The point of all three is code that reads clearly, and short isn't the same as clear. `purse + reward` is clear, because everyone knows what adding money means. `hero + sword` isn't. Does she pick it up? Equip it? Sell it? Everyone who reads it has to stop and look inside the operator, which is exactly the trouble a good name saves them: `hero.Equip(sword)`.

            Think of signs by a road. An arrow needs no words, because everyone knows what it means. A sign with a picture of a teapot might mean an inn, a tea shop or a tinker who mends kettles, so it needs words under it. A symbol only helps when every reader already knows what it means.

            **Five questions to ask:**

            1. Would a reader guess what it does without looking? Operators suit values that behave like numbers: amounts of gold, stats, positions, lengths of time. For anything else, write a method whose name says what it does.
            2. Do the operators fit together? If there's a +, there's usually a -, and taking away what you added gets you back where you started: `ayla + helm - helm` is ayla again. For amounts, `a + b` and `b + a` should give the same answer.
            3. Are there any surprises? An operator works out a new value and does nothing else: no printing, no saving, no changing the values it was given.
            4. Can a conversion lose anything, or change the meaning? Then it isn't implicit. Often it shouldn't be a conversion at all, but a method whose name says the unit.
            5. Is it a quick lookup? An indexer is for reading an element of something that holds elements, by its position or its key. A search, or anything that changes the object, is a method: `party.Find("Wren")`.

            **Clear, and not:**

            ```
            // Clear: amounts that add up
            purse += reward;
            ayla -= helm;

            // Puzzles: what do these do?
            party = party + wren;
            hero++;
            bool fallen = !hero;

            // Clear: the names say it
            party.Recruit(wren);
            hero.LevelUp();
            bool down = hero.Health == 0;
            ```

            **.NET's own choices.** DateTime has a - that gives the TimeSpan between two dates, but there's no + for two DateTimes, because adding two dates means nothing: it's **CS0019**. Strings have + for joining, but no -. And TimeSpan has no conversion from int at all, because 90 could mean minutes or seconds; you write `TimeSpan.FromMinutes(90)`, and the name says which. Where .NET's designers couldn't make an operator obvious, they left it out.

            **When you can't decide, write the method.** A method with a good name is never confusing, and you can always add an operator later that calls it.

            **Common mistakes:**

            - Overloading because you can: `!hero` for "has she fallen?", `hero++` for levelling up, `party + wren` to recruit. Each one is a puzzle, and each has a clear name waiting.
            - An operator with side effects (lesson 2.5.3), such as one that prints or changes a hero. Readers expect `a + b` to do nothing but work out an answer.
            - A - that isn't + undone, or a + that gives a different answer the other way round.
            - An implicit conversion from int to your type. Then any number, a level or a count, becomes gold without a word, and the compiler can't catch the mix-up.
            - An indexer that searches, takes a long time, or changes the object. Readers expect `party[2]` to be as quick and harmless as reading an array.
            """,
        UnderTheHood = """
            **.NET's design guidelines.** Microsoft publishes the rules its own library writers follow, and they say much the same as this lesson: define operators only for types that feel like numbers or other built-in values, don't be "cute" with them, define them in matching pairs, and never write an implicit conversion that can lose data. Code that follows them reads like the rest of .NET.

            **A named method alongside.** Many .NET types offer a method that does the same as an operator: TimeSpan has an Add method beside its +, and DateTime a Subtract beside its -. Not every .NET language can use operators written in C#, and a name is easier to search for. If you write a method like that, make the operator one line that calls it, so the logic is written only once.

            **Why surprises cost so much.** An operator hides a method call behind a symbol. Readers know what symbols do to numbers, so that's what they assume. When yours does something else, nothing on the line warns them. A method call at least has a name that can be read, searched for and questioned.
            """,
        Examples =
        [
            new WorkedExample(
                "Operators for amounts, names for actions",
                """
                var ayla = new Hero("Ayla", new Stats(12, 8));
                var helm = new Gear("Iron helm", new Stats(0, 3));

                ayla.Equip(helm);
                Console.WriteLine($"{ayla.Name}: {ayla.Stats}");

                class Hero(string name, Stats stats)
                {
                    public string Name { get; } = name;
                    public Stats Stats { get; private set; } = stats;

                    public void Equip(Gear gear)
                    {
                        Stats += gear.Bonus;
                        Console.WriteLine($"{Name} puts on the {gear.Name}.");
                    }
                }

                record Gear(string Name, Stats Bonus);

                readonly record struct Stats(int Might, int Vigour)
                {
                    public static Stats operator +(Stats left, Stats right) =>
                        new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                    public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                }
                """,
                """
                This prints:

                ```text
                Ayla puts on the Iron helm.
                Ayla: Might 12, Vigour 11
                ```

                Stats is an amount that adds up, so it has a +. Putting on gear is something a hero does, so it's a method, Equip, which uses the + inside. It's also allowed to print, because a method called Equip is expected to do something you can see. Each style is used where it reads best.

                **Try this:** imagine writing `ayla = ayla + helm;` instead, with an operator on Hero and Gear. Would a reader know it prints a line, or that ayla is the same hero afterwards?
                """),
            new WorkedExample(
                "Checking that they fit",
                """
                var ayla = new Stats(12, 8);
                var helm = new Stats(0, 3);

                Console.WriteLine($"Off again, back to the start: {ayla + helm - helm == ayla}");
                Console.WriteLine($"Either order, same answer: {ayla + helm == helm + ayla}");
                Console.WriteLine($"Undone by its opposite: {ayla + helm + -helm == ayla}");

                readonly record struct Stats(int Might, int Vigour)
                {
                    public static Stats operator +(Stats left, Stats right) =>
                        new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                    public static Stats operator -(Stats left, Stats right) =>
                        new Stats(left.Might - right.Might, left.Vigour - right.Vigour);

                    public static Stats operator -(Stats stats) => new Stats(-stats.Might, -stats.Vigour);
                }
                """,
                """
                This prints True three times.

                Each line is a small test of question 2: do the operators fit together? + and - come before ==, so each side is worked out first, and then the record struct's == compares the values. If you ever change one of the operators and a line prints False, the operators no longer agree.

                **Try this:** change the two-parameter - so it takes the sides the wrong way round, `right.Might - left.Might` and so on. The first line turns False, and the bug is caught before it reaches a game.
                """),
            new WorkedExample(
                "Say the unit",
                """
                var road = Distance.FromLeagues(2);
                var detour = Distance.FromMiles(4);

                Console.WriteLine($"Road: {road}");
                Console.WriteLine($"With the detour: {road + detour}");

                readonly record struct Distance(int Miles)
                {
                    public static Distance FromMiles(int miles) => new Distance(miles);

                    public static Distance FromLeagues(int leagues) => new Distance(leagues * 3);

                    public static Distance operator +(Distance left, Distance right) => new Distance(left.Miles + right.Miles);

                    public override string ToString() => $"{Miles} miles";
                }
                """,
                """
                This prints:

                ```text
                Road: 6 miles
                With the detour: 10 miles
                ```

                There's no conversion from int, because a plain 2 could be leagues or miles. Instead, two static methods name the unit, the way TimeSpan.FromMinutes does, and a league is 3 miles. Once both distances are made, adding them is obvious, so Distance does have a +.

                **Try this:** add `public static implicit operator Distance(int miles) => new Distance(miles);` and write `Distance trip = 2;`. It compiles, and nothing on that line says whether 2 meant leagues or miles.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var start = new DateTime(2026, 3, 1);
                var end = new DateTime(2026, 3, 4);
                Console.WriteLine(start + end);
                """,
                "What happens when you run this?",
                ["Error CS0019: DateTime has no + for two DateTimes", "It prints 2026-03-05", "It prints 3", "It prints both dates"],
                0,
                "Adding two dates means nothing, so DateTime's makers didn't write that operator. end - start does exist: it gives a TimeSpan of 3 days."),
            new PredictQuestion(
                """
                var purse = new Gold(10);
                var total = purse + new Gold(5);
                Console.WriteLine(total.Amount);

                readonly record struct Gold(int Amount)
                {
                    public static Gold operator +(Gold left, Gold right)
                    {
                        Console.WriteLine("Coins clink.");
                        return new Gold(left.Amount + right.Amount);
                    }
                }
                """,
                "What does this print?",
                ["Coins clink. and then 15", "15", "Coins clink. and then 10", "15 and then Coins clink."],
                0,
                "The operator prints every time it runs, which nobody reading purse + new Gold(5) would expect. An operator should only work out its answer."),
            new PredictQuestion(
                """
                int level = 7;
                int bounty = 40;
                Gold reward = level;
                Console.WriteLine(reward.Amount);

                readonly record struct Gold(int Amount)
                {
                    public static implicit operator Gold(int amount) => new Gold(amount);
                }
                """,
                "The programmer meant to give the bounty as the reward. What happens?",
                ["It prints 7, with no error", "Error CS0266: a cast is needed", "It prints 40", "Error CS0029: there's no conversion"],
                0,
                "The implicit conversion turns any int into gold, so the mix-up compiles. Without it, Gold reward = level; would be an error, and the mistake would be caught."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Recruit, don't add",
                Prompt = """
                    `party + "Ayla"` is a puzzle, and this operator also changes the party it's given. Replace the operator with a method, `Recruit(string name)`, and call it instead, so the program prints:

                    ```text
                    Ayla, Bram
                    ```
                    """,
                StarterCode = """
                    var party = new Party();
                    party = party + "Ayla";
                    party = party + "Bram";
                    Console.WriteLine(party);

                    class Party
                    {
                        private string[] _members = [];

                        public static Party operator +(Party party, string name)
                        {
                            party._members = [.. party._members, name];
                            return party;
                        }

                        public override string ToString() => string.Join(", ", _members);
                    }
                    """,
                ExpectedOutput = "Ayla, Bram",
                MustContain = ["Recruit("],
                MustNotContain = ["operator"],
                Hint = "Recruiting is something a party does, so it's a method. Its body is the operator's first line, using the party's own _members.",
                Solution = """
                    var party = new Party();
                    party.Recruit("Ayla");
                    party.Recruit("Bram");
                    Console.WriteLine(party);

                    class Party
                    {
                        private string[] _members = [];

                        public void Recruit(string name) => _members = [.. _members, name];

                        public override string ToString() => string.Join(", ", _members);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A name beside the symbol",
                Prompt = """
                    Write a readonly record struct `Gold` with an int `Amount`, a method `Gold Add(Gold other)`, and an operator, `public static Gold operator +(Gold left, Gold right)`, whose body is just a call to Add, `left.Add(right)`, so the sum is written only once. Print `new Gold(30) + new Gold(12)` and `new Gold(30).Add(new Gold(12))`:

                    ```text
                    Gold { Amount = 42 }
                    Gold { Amount = 42 }
                    ```
                    """,
                ExpectedOutput = "Gold { Amount = 42 }\nGold { Amount = 42 }",
                MustContain = ["Gold Add(Gold other)", "operator +", "left.Add(right)"],
                MustNotContain = ["42"],
                Hint = "Add is an instance method that makes a new Gold from Amount + other.Amount. The operator can then be one line: => left.Add(right);.",
                Solution = """
                    Console.WriteLine(new Gold(30) + new Gold(12));
                    Console.WriteLine(new Gold(30).Add(new Gold(12)));

                    readonly record struct Gold(int Amount)
                    {
                        public Gold Add(Gold other) => new Gold(Amount + other.Amount);

                        public static Gold operator +(Gold left, Gold right) => left.Add(right);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e3",
                Tier = ExerciseTier.Core,
                Title = "No more silent gold",
                Prompt = """
                    The reward should be the bounty, but the level slipped in, and the implicit conversion from int let it through without a word. Delete the conversion, then make the reward with `new Gold(...)`, so the code says what it means and prints:

                    ```text
                    Reward: 40 gold for a level 7 hero.
                    ```
                    """,
                StarterCode = """
                    int level = 7;
                    int bounty = 40;
                    Gold reward = level;
                    Console.WriteLine($"Reward: {reward.Amount} gold for a level {level} hero.");

                    readonly record struct Gold(int Amount)
                    {
                        public static implicit operator Gold(int amount) => new Gold(amount);
                    }
                    """,
                ExpectedOutput = "Reward: 40 gold for a level 7 hero.",
                MustContain = ["new Gold(bounty)"],
                MustNotContain = ["implicit"],
                Hint = "Without the conversion, Gold reward = level; won't compile, and that's the point: the compiler now catches the mix-up. new Gold(bounty) says exactly what you mean.",
                Solution = """
                    int level = 7;
                    int bounty = 40;
                    Gold reward = new Gold(bounty);
                    Console.WriteLine($"Reward: {reward.Amount} gold for a level {level} hero.");

                    readonly record struct Gold(int Amount);
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Test that they fit",
                Prompt = """
                    Write a readonly record struct `Stats` with `Might` and `Vigour` and operators + and -. Ayla has 12 and 8, and her helm gives 0 and 3. Check that the operators fit together with the == a record struct already has, by printing `ayla + helm - helm == ayla` and `ayla + helm == helm + ayla`:

                    ```text
                    Off again, back to the start: True
                    Either order, same stats: True
                    ```
                    """,
                ExpectedOutput = "Off again, back to the start: True\nEither order, same stats: True",
                MustContain = ["operator -", "ayla + helm - helm == ayla", "helm + ayla"],
                MustNotContain = ["True"],
                Hint = "+ and - come before ==, so ayla + helm - helm == ayla works out the stats first, then compares them.",
                Solution = """
                    var ayla = new Stats(12, 8);
                    var helm = new Stats(0, 3);

                    Console.WriteLine($"Off again, back to the start: {ayla + helm - helm == ayla}");
                    Console.WriteLine($"Either order, same stats: {ayla + helm == helm + ayla}");

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public static Stats operator -(Stats left, Stats right) =>
                            new Stats(left.Might - right.Might, left.Vigour - right.Vigour);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: find, don't index",
                Prompt = """
                    Without looking back, write a class `Party` with a primary constructor that takes an array of names, a read-only indexer by position, and a method `Find(string name)` that gives the name's position, or -1 if it isn't there. A search is a method, not an indexer. Use Array.IndexOf inside Find. Make a party of Ayla, Bram and Wren:

                    ```text
                    First: Ayla
                    Wren is at position 2.
                    Cole is at position -1.
                    ```
                    """,
                ExpectedOutput = "First: Ayla\nWren is at position 2.\nCole is at position -1.",
                MustContain = ["this[int", "Find(", "Array.IndexOf"],
                Hint = "The indexer reads by position: => _members[position];. Find searches, so it's a method: => Array.IndexOf(_members, name);.",
                Solution = """
                    var party = new Party(["Ayla", "Bram", "Wren"]);
                    Console.WriteLine($"First: {party[0]}");
                    Console.WriteLine($"Wren is at position {party.Find("Wren")}.");
                    Console.WriteLine($"Cole is at position {party.Find("Cole")}.");

                    class Party(string[] members)
                    {
                        private readonly string[] _members = members;

                        public string this[int position] => _members[position];

                        public int Find(string name) => Array.IndexOf(_members, name);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "No surprises",
                Prompt = """
                    Every + prints `Coins clink!`, which nobody reading `purse += new Gold(5);` would expect. Take the printing out of the operator, so it only works out its answer and the program prints:

                    ```text
                    Purse: 35 gold
                    ```
                    """,
                StarterCode = """
                    var purse = new Gold(10);
                    purse += new Gold(5);
                    purse += new Gold(20);
                    Console.WriteLine($"Purse: {purse.Amount} gold");

                    readonly record struct Gold(int Amount)
                    {
                        public static Gold operator +(Gold left, Gold right)
                        {
                            Console.WriteLine("Coins clink!");
                            return new Gold(left.Amount + right.Amount);
                        }
                    }
                    """,
                ExpectedOutput = "Purse: 35 gold",
                MustContain = ["operator +"],
                MustNotContain = ["Coins clink"],
                Hint = "An operator should do nothing but work out its answer. Delete the WriteLine, and the body can become one line with =>.",
                Solution = """
                    var purse = new Gold(10);
                    purse += new Gold(5);
                    purse += new Gold(20);
                    Console.WriteLine($"Purse: {purse.Amount} gold");

                    readonly record struct Gold(int Amount)
                    {
                        public static Gold operator +(Gold left, Gold right) => new Gold(left.Amount + right.Amount);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Hours and minutes, by name",
                Prompt = """
                    Write a readonly record struct `Duration` that keeps a number of minutes, with no conversion from int. Instead, give it static methods that say the unit, `FromMinutes(int minutes)` and `FromHours(int hours)`, an operator +, and a ToString that gives `3h 45m`, with the minutes always two digits (lesson 1.11.9). The march is 3 hours and the rest 45 minutes:

                    ```text
                    March: 3h 00m
                    With the rest: 3h 45m
                    ```
                    """,
                ExpectedOutput = "March: 3h 00m\nWith the rest: 3h 45m",
                MustContain = ["FromHours(", "FromMinutes(", "operator +"],
                MustNotContain = ["implicit", "3h"],
                Hint = "Each static method makes a Duration in minutes; FromHours multiplies by 60. In ToString, Minutes / 60 gives the hours, and {Minutes % 60:D2} the minutes with two digits.",
                Solution = """
                    var march = Duration.FromHours(3);
                    var rest = Duration.FromMinutes(45);

                    Console.WriteLine($"March: {march}");
                    Console.WriteLine($"With the rest: {march + rest}");

                    readonly record struct Duration(int Minutes)
                    {
                        public static Duration FromMinutes(int minutes) => new Duration(minutes);

                        public static Duration FromHours(int hours) => new Duration(hours * 60);

                        public static Duration operator +(Duration left, Duration right) => new Duration(left.Minutes + right.Minutes);

                        public override string ToString() => $"{Minutes / 60}h {Minutes % 60:D2}m";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The party's strength",
                Prompt = """
                    Put this lesson's choices together. `Stats` is a readonly record struct with `Might` and `Vigour`, an operator + and a ToString that gives `Might 12, Vigour 8`. `Companion` is a record with a `Name` and a Stats `Stats`. `Party` is a class with a private array of companions, a method `Recruit(Companion companion)` (recruiting is an action, not a sum), a `Length` property, a read-only indexer by position, and a computed `Total` property that adds up every member's stats with +.

                    Recruit Ayla (12, 8), Bram (14, 10) and Wren (9, 12), then print each member through the indexer, and the total:

                    ```text
                    1. Ayla: Might 12, Vigour 8
                    2. Bram: Might 14, Vigour 10
                    3. Wren: Might 9, Vigour 12
                    Party: Might 35, Vigour 30
                    ```
                    """,
                ExpectedOutput = "1. Ayla: Might 12, Vigour 8\n2. Bram: Might 14, Vigour 10\n3. Wren: Might 9, Vigour 12\nParty: Might 35, Vigour 30",
                MustContain = ["operator +", "Recruit(", "this[int"],
                MustNotContain = ["35", "30"],
                Hint = "Total starts from new Stats(0, 0) and adds each member's stats in a foreach, with +=. Recruit grows the array with a spread, as in unit 2.12.",
                Solution = """
                    var party = new Party();
                    party.Recruit(new Companion("Ayla", new Stats(12, 8)));
                    party.Recruit(new Companion("Bram", new Stats(14, 10)));
                    party.Recruit(new Companion("Wren", new Stats(9, 12)));

                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {party[i].Name}: {party[i].Stats}");
                    }

                    Console.WriteLine($"Party: {party.Total}");

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public override string ToString() => $"Might {Might}, Vigour {Vigour}";
                    }

                    record Companion(string Name, Stats Stats);

                    class Party
                    {
                        private Companion[] _members = [];

                        public int Length => _members.Length;

                        public Companion this[int position] => _members[position];

                        public Stats Total
                        {
                            get
                            {
                                var total = new Stats(0, 0);
                                foreach (Companion member in _members)
                                {
                                    total += member.Stats;
                                }

                                return total;
                            }
                        }

                        public void Recruit(Companion companion) => _members = [.. _members, companion];
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.5.d1",
                Prompt = """
                    Taking the helm off should put Ayla back exactly where she started, but this check prints False. Find the mistake in the -, and fix it so it prints:

                    ```text
                    Off again, back to the start: True
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Stats(12, 8);
                    var helm = new Stats(0, 3);
                    Console.WriteLine($"Off again, back to the start: {ayla + helm - helm == ayla}");

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public static Stats operator -(Stats left, Stats right) =>
                            new Stats(left.Might - right.Might, left.Vigour - right.Might);
                    }
                    """,
                ExpectedOutput = "Off again, back to the start: True",
                Hint = "Compare the body of the - with the body of the +. Each stat should be taken from its own partner.",
                Solution = """
                    var ayla = new Stats(12, 8);
                    var helm = new Stats(0, 3);
                    Console.WriteLine($"Off again, back to the start: {ayla + helm - helm == ayla}");

                    readonly record struct Stats(int Might, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new Stats(left.Might + right.Might, left.Vigour + right.Vigour);

                        public static Stats operator -(Stats left, Stats right) =>
                            new Stats(left.Might - right.Might, left.Vigour - right.Vigour);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.5.d2",
                Prompt = """
                    `bram - 12` was meant to show Bram after a hit, but the operator changes Bram himself, so both lines show 18. A hero isn't an amount, and taking a hit is something he does. Replace the operator with a method, `TakeDamage(int damage)`, and call it between the two lines, so the program prints:

                    ```text
                    Before the hit: 30
                    After the hit: 18
                    ```
                    """,
                BrokenCode = """
                    var bram = new Hero("Bram", 30);
                    var hurt = bram - 12;
                    Console.WriteLine($"Before the hit: {bram.Health}");
                    Console.WriteLine($"After the hit: {hurt.Health}");

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public static Hero operator -(Hero hero, int damage)
                        {
                            hero.Health -= damage;
                            return hero;
                        }
                    }
                    """,
                ExpectedOutput = "Before the hit: 30\nAfter the hit: 18",
                Hint = "Print the health, call bram.TakeDamage(12);, then print it again. A method that changes the hero is fine when its name says so.",
                Solution = """
                    var bram = new Hero("Bram", 30);
                    Console.WriteLine($"Before the hit: {bram.Health}");
                    bram.TakeDamage(12);
                    Console.WriteLine($"After the hit: {bram.Health}");

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int damage) => Health -= damage;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which of these reads best as an operator?",
                null,
                ["purse + reward, for two amounts of gold", "hero + sword, to equip a sword", "party - wolf, to drive a wolf away", "!hero, to ask whether a hero has fallen"],
                0,
                "Adding two amounts of gold means just what everyone expects. The others are actions or questions, and a method's name says them clearly."),
            new QuizQuestion(
                "Why does DateTime have no + for two DateTimes?",
                null,
                ["Adding two dates means nothing, so its makers left it out", "Because DateTime is a struct", "It does: it adds the days together", "Because + can't be overloaded for dates"],
                0,
                "DateTime - DateTime has a clear meaning, the time between, so it exists. DateTime + DateTime doesn't, so it's CS0019."),
            new QuizQuestion(
                "Why does TimeSpan have no conversion from int?",
                null,
                ["90 could mean minutes or seconds, and TimeSpan.FromMinutes(90) says which", "Because an int is too small", "Because structs can't have conversions", "Because TimeSpan is older than conversion operators"],
                0,
                "A named method says the unit. A conversion from int would have to guess, and every reader would have to know which it guessed."),
            new QuizQuestion(
                "What should an indexer never do?",
                null,
                ["Change the object or run a slow search", "Return a value", "Take a string parameter", "Have a set"],
                0,
                "Readers expect party[2] to be as quick and harmless as reading an array. A search or a change is a method with a name."),
            new QuizQuestion(
                "You're not sure an operator would be clear. What do you do?",
                null,
                ["Write a method with a good name; an operator can come later if it's needed", "Write the operator anyway, because it's shorter", "Write an operator and an implicit conversion, to be safe", "Make the type a class instead of a struct"],
                0,
                "A well-named method is never confusing, and adding an operator that calls it later is easy."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.5.c1", "When does an operator make code clearer?", "When any reader would guess what it does, as with amounts, stats and positions. Otherwise, use a method with a name."),
            new RecapCard("2.14.5.c2", "What should ayla + helm - helm give?", "ayla again. + and - should undo each other, and == can test it."),
            new RecapCard("2.14.5.c3", "When should a conversion be implicit?", "Only when it can never lose anything or change the meaning. Otherwise make it explicit, or use a named method such as TimeSpan.FromMinutes."),
            new RecapCard("2.14.5.c4", "What's an indexer for, and what isn't it for?", "Quick lookups by position or key. A search, or anything that changes the object, is a method."),
        ],
    };

    private static LessonContent ProjectGoldSilverAndCopper() => new()
    {
        LessonId = "2.14.6",
        Concept = """
            **What you'll build:** Emberfall's money. A Money value that adds, takes away and multiplies like coins and prints as gold, silver and copper; whole gold coins that turn into money by themselves; and the gold ledger, which records every coin that comes in and goes out, reads its lines with [ ], and works out the balance.

            It uses the whole unit, and no new C#: operators on a readonly record struct, conversions between two types, an indexer on a class, and lesson 2.14.5's judgment about which of them to write at all.

            **The numbers.** 100 copper make a silver, and 100 silver make a gold, so a gold piece is 10,000 copper, as in lesson 1.10.1. Money keeps one number, its total in copper, so it's always exact, and there's only one number to add up. A night at the inn costs 1 gold at every level, as Emberfall's design says.

            **A sample run.** The finished program records a bounty for wolf pelts, a night at the inn and three ropes, tries to buy an Ember blade it can't afford, and sells some boar tusks. Then it prints the ledger:

            ```text
            Not enough coin for the Ember blade: it costs 12g 0s 0c, and you have 0g 60s 0c.
            == The gold ledger ==
            1. Bounty: wolf pelts    +2g 50s 0c
            2. A night at the inn    -1g 0s 0c
            3. Rope x3               -0g 90s 0c
            4. Sold: boar tusks      +0g 45s 60c
            Balance: 1g 5s 60c
            Latest: Sold: boar tusks
            Whole gold for the bank: 1
            ```

            **The plan:**

            1. Money: a readonly record struct that keeps a total in copper, splits it into gold, silver and copper, and prints like `1g 5s 60c`.
            2. + and -, so money can come in and go out.
            3. * by a whole number, for buying several of something.
            4. GoldCoins: whole gold pieces, with an implicit conversion to Money and an explicit one back.
            5. The ledger: a class that records lines of income and spending, and works out the balance.
            6. Reading the ledger: a Length, an indexer, and the latest line with ^1.
            7. Refusing to spend money that isn't there.
            8. The ledger screen.

            Each step starts from your code for the step before. Steps 1 to 7 test what they add with a few lines at the top of the program, which each step replaces; step 8 replaces them with the finished screen.
            """,
        UnderTheHood = """
            **Choose the kinds first.** Ask lesson 2.12.7's questions of each thing. An amount of money is a small value, defined by its number, that never changes: a readonly record struct, with == for free. A number of whole gold coins is a value too. A line in the ledger is data that never changes: a record. The ledger itself has an identity and changes as lines are added: a class.

            **Choose the operators one at a time.** Money + Money and Money - Money: obvious, and they undo each other. Money × a whole number: obvious, since three ropes cost three times one rope. Money × Money: what would gold times gold be? Leave it out. Money + int: is the int copper or gold? Leave that out too, and make Money from coins with a named method, FromCoins, so the units are written down.

            **Choose the conversions.** Whole gold coins to Money never loses anything, so it's implicit, and a price in whole gold can go anywhere Money is wanted. Money to whole gold coins drops the silver and copper, so it's explicit.

            **Actions get names.** Recording a line and checking that you can pay are things the ledger does, so they're methods, `ledger.Spend(...)` and `ledger.CanAfford(...)`, not `ledger - rope`.

            **Work the numbers by hand.** Before step 1 runs, split 10560 copper on paper: 10560 / 10000 is 1 gold, and the 560 left is 5 silver and 60 copper. If the program disagrees with you, one of you is wrong, and finding out which is how bugs get caught. Then test the edges: an amount with no gold in it, an amount of exactly one gold, and a purchase you can't afford.
            """,
        Examples =
        [
            new WorkedExample(
                "Time on the road",
                """
                var leg = Duration.FromParts(1, 40);
                var rest = Duration.FromParts(0, 25);

                Console.WriteLine($"One leg: {leg}");
                Console.WriteLine($"Three legs: {leg * 3}");
                Console.WriteLine($"Three legs and a rest: {leg * 3 + rest}");

                readonly record struct Duration(int TotalMinutes)
                {
                    public int Hours => TotalMinutes / 60;
                    public int Minutes => TotalMinutes % 60;

                    public static Duration FromParts(int hours, int minutes) => new Duration(hours * 60 + minutes);

                    public static Duration operator +(Duration left, Duration right) =>
                        new Duration(left.TotalMinutes + right.TotalMinutes);

                    public static Duration operator *(Duration duration, int times) =>
                        new Duration(duration.TotalMinutes * times);

                    public override string ToString() => $"{Hours}h {Minutes:D2}m";
                }
                """,
                """
                This prints:

                ```text
                One leg: 1h 40m
                Three legs: 5h 00m
                Three legs and a rest: 5h 25m
                ```

                It's Money's shape with time instead of coins. One number, the total in minutes, is the whole value; Hours and Minutes are computed properties that split it, and FromParts is a named method that builds one from the parts. Its operators are the ones a reader would guess. `leg * 3 + rest` does the * first, as numbers do.

                **Try this:** add an operator - and print `leg * 3 - rest`: 4h 35m.
                """),
            new WorkedExample(
                "The quest journal",
                """
                var journal = new Journal();
                journal.Write("Cleared the mill of wolves", 120);
                journal.Write("Rang the drowned bell", 150);
                journal.Write("Found a lost lamb", 40);

                for (int i = 0; i < journal.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {journal[i].Text} ({journal[i].Xp} XP)");
                }

                Console.WriteLine($"Latest: {journal[^1].Text}");
                Console.WriteLine($"Total: {journal.TotalXp} XP");

                record Note(string Text, int Xp);

                class Journal
                {
                    private Note[] _notes = [];

                    public int Length => _notes.Length;

                    public Note this[int index] => _notes[index];

                    public int TotalXp
                    {
                        get
                        {
                            int total = 0;
                            foreach (Note note in _notes)
                            {
                                total += note.Xp;
                            }

                            return total;
                        }
                    }

                    public void Write(string text, int xp) => _notes = [.. _notes, new Note(text, xp)];
                }
                """,
                """
                This prints:

                ```text
                1. Cleared the mill of wolves (120 XP)
                2. Rang the drowned bell (150 XP)
                3. Found a lost lamb (40 XP)
                Latest: Found a lost lamb
                Total: 310 XP
                ```

                It's the ledger's shape: each line is a record, and the class that holds them grows its array with a spread. Writing a line is an action, so it's a method. Reading one is a quick lookup by position, so it's a read-only indexer, and with Length beside it, `journal[^1]` gives the latest. The total is a computed property that adds up every line.

                **Try this:** write a fourth note and run it again. The latest line and the total change, and nothing else needs touching.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(new Money(10560));

                readonly record struct Money(int TotalCopper)
                {
                    public int Gold => TotalCopper / 10_000;
                    public int Silver => TotalCopper % 10_000 / 100;
                    public int Copper => TotalCopper % 100;

                    public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                }
                """,
                "What does this print?",
                ["1g 5s 60c", "1g 105s 60c", "10560c", "1g 56s 0c"],
                0,
                "10560 / 10000 is 1 gold. % 10_000 leaves 560, and / 100 makes that 5 silver. % 100 leaves 60 copper."),
            new PredictQuestion(
                """
                Money bounty = new GoldCoins(2) + Money.FromCoins(0, 50, 0);
                Console.WriteLine(bounty);

                readonly record struct Money(int TotalCopper)
                {
                    public static Money FromCoins(int gold, int silver, int copper) =>
                        new Money(gold * 10_000 + silver * 100 + copper);

                    public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                    public override string ToString() => $"{TotalCopper / 10_000}g {TotalCopper % 10_000 / 100}s {TotalCopper % 100}c";
                }

                readonly record struct GoldCoins(int Count)
                {
                    public static implicit operator Money(GoldCoins coins) => new Money(coins.Count * 10_000);
                }
                """,
                "What does this print?",
                ["2g 50s 0c", "Error CS0019: GoldCoins has no +", "0g 52s 0c", "2g 0s 50c"],
                0,
                "GoldCoins has no + of its own, but Money's + fits once the gold coins turn into Money, and that conversion is implicit. 20000 + 5000 copper is 2g 50s 0c."),
            new PredictQuestion(
                """
                var coins = (GoldCoins)new Money(19_999);
                Console.WriteLine(coins.Count);

                readonly record struct Money(int TotalCopper)
                {
                    public int Gold => TotalCopper / 10_000;
                }

                readonly record struct GoldCoins(int Count)
                {
                    public static explicit operator GoldCoins(Money money) => new GoldCoins(money.Gold);
                }
                """,
                "What does this print?",
                ["1", "2", "19999", "1.9999"],
                0,
                "Only whole gold pieces count. 19,999 copper is 1 gold, 99 silver and 99 copper, and the cast keeps the 1. That loss is why it's explicit."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: Money",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// Emberfall's money`. Declare a readonly record struct `Money` with one int, `TotalCopper`. Give it three computed properties: `Gold`, the whole gold pieces in the total; `Silver`, the whole silver left after the gold; and `Copper`, the copper left after that. Add a static method `FromCoins(int gold, int silver, int copper)` that makes Money from coins, and a ToString that gives `1g 5s 60c`.

                    Test it by printing three amounts: 25000 copper made with new, 90 silver made with FromCoins, and 1 gold, 5 silver and 60 copper made with FromCoins:

                    ```text
                    2g 50s 0c
                    0g 90s 0c
                    1g 5s 60c
                    ```
                    """,
                ExpectedOutput = "2g 50s 0c\n0g 90s 0c\n1g 5s 60c",
                MustContain = ["// Emberfall's money", "readonly record struct Money(int TotalCopper)", "FromCoins("],
                MustNotContain = ["2g", "1g", "0g"],
                Hint = "Gold is TotalCopper / 10_000. Silver is what's left after the gold, divided by 100: TotalCopper % 10_000 / 100. Copper is TotalCopper % 100.",
                Solution = """
                    // Emberfall's money
                    Console.WriteLine(new Money(25000));
                    Console.WriteLine(Money.FromCoins(0, 90, 0));
                    Console.WriteLine(Money.FromCoins(1, 5, 60));

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: in and out",
                Prompt = """
                    Give Money operators + and -. Replace the test lines at the top, after the comment, with these, which start an empty purse, take in a bounty of 2 gold and 50 silver with +=, and pay 1 gold for the inn with -=:

                    ```
                    var purse = new Money(0);
                    purse += Money.FromCoins(2, 50, 0);
                    Console.WriteLine($"After the bounty: {purse}");
                    purse -= Money.FromCoins(1, 0, 0);
                    Console.WriteLine($"After the inn: {purse}");
                    ```

                    It should print:

                    ```text
                    After the bounty: 2g 50s 0c
                    After the inn: 1g 50s 0c
                    ```
                    """,
                StarterCode = """
                    // Emberfall's money
                    Console.WriteLine(new Money(25000));
                    Console.WriteLine(Money.FromCoins(0, 90, 0));
                    Console.WriteLine(Money.FromCoins(1, 5, 60));

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }
                    """,
                ExpectedOutput = "After the bounty: 2g 50s 0c\nAfter the inn: 1g 50s 0c",
                MustContain = ["operator +", "operator -", "purse += ", "purse -= "],
                MustNotContain = ["2g 50s", "1g 50s"],
                Hint = "Both operators make a new Money from the two totals: left.TotalCopper + right.TotalCopper, and the same with -. += and -= then work by themselves.",
                Solution = """
                    // Emberfall's money
                    var purse = new Money(0);
                    purse += Money.FromCoins(2, 50, 0);
                    Console.WriteLine($"After the bounty: {purse}");
                    purse -= Money.FromCoins(1, 0, 0);
                    Console.WriteLine($"After the inn: {purse}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: three ropes",
                Prompt = """
                    Give Money an operator * that multiplies it by an int, for buying several of something. There's no Money * Money: gold times gold means nothing. Replace the test lines with these, which buy three ropes at 30 silver each:

                    ```
                    var rope = Money.FromCoins(0, 30, 0);
                    var purse = Money.FromCoins(1, 50, 0);
                    Console.WriteLine($"Rope x3: {rope * 3}");
                    purse -= rope * 3;
                    Console.WriteLine($"After the ropes: {purse}");
                    ```

                    It should print:

                    ```text
                    Rope x3: 0g 90s 0c
                    After the ropes: 0g 60s 0c
                    ```
                    """,
                StarterCode = """
                    // Emberfall's money
                    var purse = new Money(0);
                    purse += Money.FromCoins(2, 50, 0);
                    Console.WriteLine($"After the bounty: {purse}");
                    purse -= Money.FromCoins(1, 0, 0);
                    Console.WriteLine($"After the inn: {purse}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }
                    """,
                ExpectedOutput = "Rope x3: 0g 90s 0c\nAfter the ropes: 0g 60s 0c",
                MustContain = ["operator *", "rope * 3"],
                MustNotContain = ["0g 90s", "0g 60s"],
                Hint = "The second parameter is an int: operator *(Money price, int count). It returns new Money(price.TotalCopper * count), and makes rope * 3 work.",
                Solution = """
                    // Emberfall's money
                    var rope = Money.FromCoins(0, 30, 0);
                    var purse = Money.FromCoins(1, 50, 0);
                    Console.WriteLine($"Rope x3: {rope * 3}");
                    purse -= rope * 3;
                    Console.WriteLine($"After the ropes: {purse}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public static Money operator *(Money price, int count) => new Money(price.TotalCopper * count);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: whole gold coins",
                Prompt = """
                    Prices and rewards set in whole gold should be easy to write. Below Money, declare a readonly record struct `GoldCoins` with an int `Count`. Give it an implicit conversion to Money, since nothing is lost, and an explicit one from Money, which keeps only the whole gold. Replace the test lines with these:

                    ```
                    Money innNight = new GoldCoins(1);
                    Money bounty = new GoldCoins(2) + Money.FromCoins(0, 50, 0);
                    Console.WriteLine($"A night at the inn: {innNight}");
                    Console.WriteLine($"Bounty: {bounty}");
                    Console.WriteLine($"Whole gold in the bounty: {((GoldCoins)bounty).Count}");
                    ```

                    It should print:

                    ```text
                    A night at the inn: 1g 0s 0c
                    Bounty: 2g 50s 0c
                    Whole gold in the bounty: 2
                    ```
                    """,
                StarterCode = """
                    // Emberfall's money
                    var rope = Money.FromCoins(0, 30, 0);
                    var purse = Money.FromCoins(1, 50, 0);
                    Console.WriteLine($"Rope x3: {rope * 3}");
                    purse -= rope * 3;
                    Console.WriteLine($"After the ropes: {purse}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public static Money operator *(Money price, int count) => new Money(price.TotalCopper * count);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }
                    """,
                ExpectedOutput = "A night at the inn: 1g 0s 0c\nBounty: 2g 50s 0c\nWhole gold in the bounty: 2",
                MustContain = ["implicit operator Money", "explicit operator GoldCoins", "(GoldCoins)"],
                MustNotContain = ["1g 0s", "2g 50s"],
                Hint = "Both conversions can live in GoldCoins, because one side of each is GoldCoins. The explicit one can use Money's own Gold property: new GoldCoins(money.Gold).",
                Solution = """
                    // Emberfall's money
                    Money innNight = new GoldCoins(1);
                    Money bounty = new GoldCoins(2) + Money.FromCoins(0, 50, 0);
                    Console.WriteLine($"A night at the inn: {innNight}");
                    Console.WriteLine($"Bounty: {bounty}");
                    Console.WriteLine($"Whole gold in the bounty: {((GoldCoins)bounty).Count}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public static Money operator *(Money price, int count) => new Money(price.TotalCopper * count);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }

                    readonly record struct GoldCoins(int Count)
                    {
                        public static implicit operator Money(GoldCoins coins) => new Money(coins.Count * 10_000);

                        public static explicit operator GoldCoins(Money money) => new GoldCoins(money.Gold);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the ledger",
                Prompt = """
                    Now the gold ledger. Declare a record `Entry` with a string `Note`, a Money `Amount` and a bool `IsIncome`. Declare a class `Ledger` with a private array of entries that starts empty; methods `Earn(string note, Money amount)` and `Spend(string note, Money amount)`, each of which adds an entry; and a computed `Balance` property that adds every income and takes away every spending, with += and -=. Replace the test lines with these:

                    ```
                    var ledger = new Ledger();
                    ledger.Earn("Bounty: wolf pelts", new GoldCoins(2) + Money.FromCoins(0, 50, 0));
                    ledger.Spend("A night at the inn", new GoldCoins(1));
                    ledger.Spend("Rope x3", Money.FromCoins(0, 30, 0) * 3);
                    ledger.Earn("Sold: boar tusks", Money.FromCoins(0, 45, 60));
                    Console.WriteLine($"Balance: {ledger.Balance}");
                    ```

                    It should print:

                    ```text
                    Balance: 1g 5s 60c
                    ```
                    """,
                StarterCode = """
                    // Emberfall's money
                    Money innNight = new GoldCoins(1);
                    Money bounty = new GoldCoins(2) + Money.FromCoins(0, 50, 0);
                    Console.WriteLine($"A night at the inn: {innNight}");
                    Console.WriteLine($"Bounty: {bounty}");
                    Console.WriteLine($"Whole gold in the bounty: {((GoldCoins)bounty).Count}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public static Money operator *(Money price, int count) => new Money(price.TotalCopper * count);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }

                    readonly record struct GoldCoins(int Count)
                    {
                        public static implicit operator Money(GoldCoins coins) => new Money(coins.Count * 10_000);

                        public static explicit operator GoldCoins(Money money) => new GoldCoins(money.Gold);
                    }
                    """,
                ExpectedOutput = "Balance: 1g 5s 60c",
                MustContain = ["record Entry", "class Ledger", "Balance"],
                MustNotContain = ["1g 5s"],
                Hint = "Earn and Spend grow the array with a spread: [.. _entries, new Entry(note, amount, true)]. Balance starts from new Money(0) and uses += or -= for each entry, depending on IsIncome.",
                Solution = """
                    // Emberfall's money
                    var ledger = new Ledger();
                    ledger.Earn("Bounty: wolf pelts", new GoldCoins(2) + Money.FromCoins(0, 50, 0));
                    ledger.Spend("A night at the inn", new GoldCoins(1));
                    ledger.Spend("Rope x3", Money.FromCoins(0, 30, 0) * 3);
                    ledger.Earn("Sold: boar tusks", Money.FromCoins(0, 45, 60));
                    Console.WriteLine($"Balance: {ledger.Balance}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public static Money operator *(Money price, int count) => new Money(price.TotalCopper * count);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }

                    readonly record struct GoldCoins(int Count)
                    {
                        public static implicit operator Money(GoldCoins coins) => new Money(coins.Count * 10_000);

                        public static explicit operator GoldCoins(Money money) => new GoldCoins(money.Gold);
                    }

                    record Entry(string Note, Money Amount, bool IsIncome);

                    class Ledger
                    {
                        private Entry[] _entries = [];

                        public Money Balance
                        {
                            get
                            {
                                var balance = new Money(0);
                                foreach (Entry entry in _entries)
                                {
                                    if (entry.IsIncome)
                                    {
                                        balance += entry.Amount;
                                    }
                                    else
                                    {
                                        balance -= entry.Amount;
                                    }
                                }

                                return balance;
                            }
                        }

                        public void Earn(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, true)];

                        public void Spend(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, false)];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: reading the ledger",
                Prompt = """
                    Make the ledger readable. Give Ledger a `Length` property, and a read-only indexer, `this[int line]`, that gives an Entry, counting from 0 like an array, so that `ledger[^1]` gives the latest. Keep the four lines that fill the ledger, and replace the Balance line with a loop that prints each entry's note through the indexer, numbered from 1, and then the latest:

                    ```text
                    1. Bounty: wolf pelts
                    2. A night at the inn
                    3. Rope x3
                    4. Sold: boar tusks
                    Latest: Sold: boar tusks
                    ```
                    """,
                StarterCode = """
                    // Emberfall's money
                    var ledger = new Ledger();
                    ledger.Earn("Bounty: wolf pelts", new GoldCoins(2) + Money.FromCoins(0, 50, 0));
                    ledger.Spend("A night at the inn", new GoldCoins(1));
                    ledger.Spend("Rope x3", Money.FromCoins(0, 30, 0) * 3);
                    ledger.Earn("Sold: boar tusks", Money.FromCoins(0, 45, 60));
                    Console.WriteLine($"Balance: {ledger.Balance}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public static Money operator *(Money price, int count) => new Money(price.TotalCopper * count);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }

                    readonly record struct GoldCoins(int Count)
                    {
                        public static implicit operator Money(GoldCoins coins) => new Money(coins.Count * 10_000);

                        public static explicit operator GoldCoins(Money money) => new GoldCoins(money.Gold);
                    }

                    record Entry(string Note, Money Amount, bool IsIncome);

                    class Ledger
                    {
                        private Entry[] _entries = [];

                        public Money Balance
                        {
                            get
                            {
                                var balance = new Money(0);
                                foreach (Entry entry in _entries)
                                {
                                    if (entry.IsIncome)
                                    {
                                        balance += entry.Amount;
                                    }
                                    else
                                    {
                                        balance -= entry.Amount;
                                    }
                                }

                                return balance;
                            }
                        }

                        public void Earn(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, true)];

                        public void Spend(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, false)];
                    }
                    """,
                ExpectedOutput = "1. Bounty: wolf pelts\n2. A night at the inn\n3. Rope x3\n4. Sold: boar tusks\nLatest: Sold: boar tusks",
                MustContain = ["this[int line]", "ledger[^1]", "ledger.Length"],
                Hint = "The indexer is one line: => _entries[line];. With an int indexer and a Length property, ledger[^1] works by itself.",
                Solution = """
                    // Emberfall's money
                    var ledger = new Ledger();
                    ledger.Earn("Bounty: wolf pelts", new GoldCoins(2) + Money.FromCoins(0, 50, 0));
                    ledger.Spend("A night at the inn", new GoldCoins(1));
                    ledger.Spend("Rope x3", Money.FromCoins(0, 30, 0) * 3);
                    ledger.Earn("Sold: boar tusks", Money.FromCoins(0, 45, 60));

                    for (int i = 0; i < ledger.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {ledger[i].Note}");
                    }

                    Console.WriteLine($"Latest: {ledger[^1].Note}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public static Money operator *(Money price, int count) => new Money(price.TotalCopper * count);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }

                    readonly record struct GoldCoins(int Count)
                    {
                        public static implicit operator Money(GoldCoins coins) => new Money(coins.Count * 10_000);

                        public static explicit operator GoldCoins(Money money) => new GoldCoins(money.Gold);
                    }

                    record Entry(string Note, Money Amount, bool IsIncome);

                    class Ledger
                    {
                        private Entry[] _entries = [];

                        public int Length => _entries.Length;

                        public Entry this[int line] => _entries[line];

                        public Money Balance
                        {
                            get
                            {
                                var balance = new Money(0);
                                foreach (Entry entry in _entries)
                                {
                                    if (entry.IsIncome)
                                    {
                                        balance += entry.Amount;
                                    }
                                    else
                                    {
                                        balance -= entry.Amount;
                                    }
                                }

                                return balance;
                            }
                        }

                        public void Earn(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, true)];

                        public void Spend(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, false)];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: no spending what isn't there",
                Prompt = """
                    A ledger shouldn't record spending the purse can't pay for. Give Ledger a method `CanAfford(Money price)` that compares the price's TotalCopper with the balance's. It's a question the ledger answers, so it's a named method, not an operator. Change Spend to return a bool: when the balance can't cover the amount, record nothing and return false; otherwise record it and return true.

                    Replace the test lines with these, which try to buy a 12 gold Ember blade between the ropes and the tusks:

                    ```
                    var ledger = new Ledger();
                    ledger.Earn("Bounty: wolf pelts", new GoldCoins(2) + Money.FromCoins(0, 50, 0));
                    ledger.Spend("A night at the inn", new GoldCoins(1));
                    ledger.Spend("Rope x3", Money.FromCoins(0, 30, 0) * 3);
                    if (!ledger.Spend("Ember blade", new GoldCoins(12)))
                    {
                        Console.WriteLine("Not enough coin for the Ember blade.");
                    }

                    ledger.Earn("Sold: boar tusks", Money.FromCoins(0, 45, 60));
                    Console.WriteLine($"Balance: {ledger.Balance}");
                    Console.WriteLine($"Lines: {ledger.Length}");
                    ```

                    It should print:

                    ```text
                    Not enough coin for the Ember blade.
                    Balance: 1g 5s 60c
                    Lines: 4
                    ```
                    """,
                StarterCode = """
                    // Emberfall's money
                    var ledger = new Ledger();
                    ledger.Earn("Bounty: wolf pelts", new GoldCoins(2) + Money.FromCoins(0, 50, 0));
                    ledger.Spend("A night at the inn", new GoldCoins(1));
                    ledger.Spend("Rope x3", Money.FromCoins(0, 30, 0) * 3);
                    ledger.Earn("Sold: boar tusks", Money.FromCoins(0, 45, 60));

                    for (int i = 0; i < ledger.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {ledger[i].Note}");
                    }

                    Console.WriteLine($"Latest: {ledger[^1].Note}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public static Money operator *(Money price, int count) => new Money(price.TotalCopper * count);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }

                    readonly record struct GoldCoins(int Count)
                    {
                        public static implicit operator Money(GoldCoins coins) => new Money(coins.Count * 10_000);

                        public static explicit operator GoldCoins(Money money) => new GoldCoins(money.Gold);
                    }

                    record Entry(string Note, Money Amount, bool IsIncome);

                    class Ledger
                    {
                        private Entry[] _entries = [];

                        public int Length => _entries.Length;

                        public Entry this[int line] => _entries[line];

                        public Money Balance
                        {
                            get
                            {
                                var balance = new Money(0);
                                foreach (Entry entry in _entries)
                                {
                                    if (entry.IsIncome)
                                    {
                                        balance += entry.Amount;
                                    }
                                    else
                                    {
                                        balance -= entry.Amount;
                                    }
                                }

                                return balance;
                            }
                        }

                        public void Earn(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, true)];

                        public void Spend(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, false)];
                    }
                    """,
                ExpectedOutput = "Not enough coin for the Ember blade.\nBalance: 1g 5s 60c\nLines: 4",
                MustContain = ["CanAfford(", "bool Spend("],
                MustNotContain = ["1g 5s", "operator <", "operator >"],
                Hint = "CanAfford is one line: price.TotalCopper <= Balance.TotalCopper. Spend checks it first and returns false early (lesson 1.12.5); after that it records the entry and returns true.",
                Solution = """
                    // Emberfall's money
                    var ledger = new Ledger();
                    ledger.Earn("Bounty: wolf pelts", new GoldCoins(2) + Money.FromCoins(0, 50, 0));
                    ledger.Spend("A night at the inn", new GoldCoins(1));
                    ledger.Spend("Rope x3", Money.FromCoins(0, 30, 0) * 3);
                    if (!ledger.Spend("Ember blade", new GoldCoins(12)))
                    {
                        Console.WriteLine("Not enough coin for the Ember blade.");
                    }

                    ledger.Earn("Sold: boar tusks", Money.FromCoins(0, 45, 60));
                    Console.WriteLine($"Balance: {ledger.Balance}");
                    Console.WriteLine($"Lines: {ledger.Length}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public static Money operator *(Money price, int count) => new Money(price.TotalCopper * count);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }

                    readonly record struct GoldCoins(int Count)
                    {
                        public static implicit operator Money(GoldCoins coins) => new Money(coins.Count * 10_000);

                        public static explicit operator GoldCoins(Money money) => new GoldCoins(money.Gold);
                    }

                    record Entry(string Note, Money Amount, bool IsIncome);

                    class Ledger
                    {
                        private Entry[] _entries = [];

                        public int Length => _entries.Length;

                        public Entry this[int line] => _entries[line];

                        public Money Balance
                        {
                            get
                            {
                                var balance = new Money(0);
                                foreach (Entry entry in _entries)
                                {
                                    if (entry.IsIncome)
                                    {
                                        balance += entry.Amount;
                                    }
                                    else
                                    {
                                        balance -= entry.Amount;
                                    }
                                }

                                return balance;
                            }
                        }

                        public bool CanAfford(Money price) => price.TotalCopper <= Balance.TotalCopper;

                        public void Earn(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, true)];

                        public bool Spend(string note, Money amount)
                        {
                            if (!CanAfford(amount))
                            {
                                return false;
                            }

                            _entries = [.. _entries, new Entry(note, amount, false)];
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the ledger screen",
                Prompt = """
                    Finish the ledger screen. Give Entry a computed `Sign` property, a char that's `+` for income and `-` for spending. Then replace the test lines so the program records the same five things, warning about the blade with its price and what's in hand, and then prints the ledger: a title, each line numbered from 1 with its note padded to 22 characters and its sign in front of its amount, the balance, the latest line, and how many whole gold coins could go to the bank.

                    This is the finished project:

                    ```text
                    Not enough coin for the Ember blade: it costs 12g 0s 0c, and you have 0g 60s 0c.
                    == The gold ledger ==
                    1. Bounty: wolf pelts    +2g 50s 0c
                    2. A night at the inn    -1g 0s 0c
                    3. Rope x3               -0g 90s 0c
                    4. Sold: boar tusks      +0g 45s 60c
                    Balance: 1g 5s 60c
                    Latest: Sold: boar tusks
                    Whole gold for the bank: 1
                    ```
                    """,
                StarterCode = """
                    // Emberfall's money
                    var ledger = new Ledger();
                    ledger.Earn("Bounty: wolf pelts", new GoldCoins(2) + Money.FromCoins(0, 50, 0));
                    ledger.Spend("A night at the inn", new GoldCoins(1));
                    ledger.Spend("Rope x3", Money.FromCoins(0, 30, 0) * 3);
                    if (!ledger.Spend("Ember blade", new GoldCoins(12)))
                    {
                        Console.WriteLine("Not enough coin for the Ember blade.");
                    }

                    ledger.Earn("Sold: boar tusks", Money.FromCoins(0, 45, 60));
                    Console.WriteLine($"Balance: {ledger.Balance}");
                    Console.WriteLine($"Lines: {ledger.Length}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public static Money operator *(Money price, int count) => new Money(price.TotalCopper * count);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }

                    readonly record struct GoldCoins(int Count)
                    {
                        public static implicit operator Money(GoldCoins coins) => new Money(coins.Count * 10_000);

                        public static explicit operator GoldCoins(Money money) => new GoldCoins(money.Gold);
                    }

                    record Entry(string Note, Money Amount, bool IsIncome);

                    class Ledger
                    {
                        private Entry[] _entries = [];

                        public int Length => _entries.Length;

                        public Entry this[int line] => _entries[line];

                        public Money Balance
                        {
                            get
                            {
                                var balance = new Money(0);
                                foreach (Entry entry in _entries)
                                {
                                    if (entry.IsIncome)
                                    {
                                        balance += entry.Amount;
                                    }
                                    else
                                    {
                                        balance -= entry.Amount;
                                    }
                                }

                                return balance;
                            }
                        }

                        public bool CanAfford(Money price) => price.TotalCopper <= Balance.TotalCopper;

                        public void Earn(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, true)];

                        public bool Spend(string note, Money amount)
                        {
                            if (!CanAfford(amount))
                            {
                                return false;
                            }

                            _entries = [.. _entries, new Entry(note, amount, false)];
                            return true;
                        }
                    }
                    """,
                ExpectedOutput = "Not enough coin for the Ember blade: it costs 12g 0s 0c, and you have 0g 60s 0c.\n== The gold ledger ==\n1. Bounty: wolf pelts    +2g 50s 0c\n2. A night at the inn    -1g 0s 0c\n3. Rope x3               -0g 90s 0c\n4. Sold: boar tusks      +0g 45s 60c\nBalance: 1g 5s 60c\nLatest: Sold: boar tusks\nWhole gold for the bank: 1",
                MustContain = ["Sign", "ledger[^1]", "(GoldCoins)"],
                MustNotContain = ["1g 5s", "12g"],
                Hint = "Keep the blade's price in a variable, Money blade = new GoldCoins(12);, so the warning can print it. Alignment pads the note: {entry.Note,-22}. Sign is IsIncome ? '+' : '-'.",
                Solution = """
                    // Emberfall's money
                    var ledger = new Ledger();
                    ledger.Earn("Bounty: wolf pelts", new GoldCoins(2) + Money.FromCoins(0, 50, 0));
                    ledger.Spend("A night at the inn", new GoldCoins(1));
                    ledger.Spend("Rope x3", Money.FromCoins(0, 30, 0) * 3);

                    Money blade = new GoldCoins(12);
                    if (!ledger.Spend("Ember blade", blade))
                    {
                        Console.WriteLine($"Not enough coin for the Ember blade: it costs {blade}, and you have {ledger.Balance}.");
                    }

                    ledger.Earn("Sold: boar tusks", Money.FromCoins(0, 45, 60));

                    Console.WriteLine("== The gold ledger ==");
                    for (int i = 0; i < ledger.Length; i++)
                    {
                        Entry entry = ledger[i];
                        Console.WriteLine($"{i + 1}. {entry.Note,-22}{entry.Sign}{entry.Amount}");
                    }

                    Console.WriteLine($"Balance: {ledger.Balance}");
                    Console.WriteLine($"Latest: {ledger[^1].Note}");
                    Console.WriteLine($"Whole gold for the bank: {((GoldCoins)ledger.Balance).Count}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public static Money FromCoins(int gold, int silver, int copper) =>
                            new Money(gold * 10_000 + silver * 100 + copper);

                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public static Money operator *(Money price, int count) => new Money(price.TotalCopper * count);

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }

                    readonly record struct GoldCoins(int Count)
                    {
                        public static implicit operator Money(GoldCoins coins) => new Money(coins.Count * 10_000);

                        public static explicit operator GoldCoins(Money money) => new GoldCoins(money.Gold);
                    }

                    record Entry(string Note, Money Amount, bool IsIncome)
                    {
                        public char Sign => IsIncome ? '+' : '-';
                    }

                    class Ledger
                    {
                        private Entry[] _entries = [];

                        public int Length => _entries.Length;

                        public Entry this[int line] => _entries[line];

                        public Money Balance
                        {
                            get
                            {
                                var balance = new Money(0);
                                foreach (Entry entry in _entries)
                                {
                                    if (entry.IsIncome)
                                    {
                                        balance += entry.Amount;
                                    }
                                    else
                                    {
                                        balance -= entry.Amount;
                                    }
                                }

                                return balance;
                            }
                        }

                        public bool CanAfford(Money price) => price.TotalCopper <= Balance.TotalCopper;

                        public void Earn(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, true)];

                        public bool Spend(string note, Money amount)
                        {
                            if (!CanAfford(amount))
                            {
                                return false;
                            }

                            _entries = [.. _entries, new Entry(note, amount, false)];
                            return true;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.6.d1",
                Prompt = """
                    This should print `1g 5s 60c`, but the silver includes the gold, so it prints `1g 105s 60c`. Fix Money's Silver so it counts only the silver left after the whole gold.
                    """,
                BrokenCode = """
                    Console.WriteLine(new Money(10560));

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper / 100;
                        public int Copper => TotalCopper % 100;

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }
                    """,
                ExpectedOutput = "1g 5s 60c",
                Hint = "Take away the whole gold first, with % 10_000, then divide what's left by 100.",
                Solution = """
                    Console.WriteLine(new Money(10560));

                    readonly record struct Money(int TotalCopper)
                    {
                        public int Gold => TotalCopper / 10_000;
                        public int Silver => TotalCopper % 10_000 / 100;
                        public int Copper => TotalCopper % 100;

                        public override string ToString() => $"{Gold}g {Silver}s {Copper}c";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.6.d2",
                Prompt = """
                    After a bounty of 2 gold and 50 silver and a 1 gold night at the inn, the balance should be 1g 50s 0c, but this prints 3g 50s 0c: the night at the inn is added, not taken away. Fix Balance so it prints:

                    ```text
                    Balance: 1g 50s 0c
                    ```
                    """,
                BrokenCode = """
                    var ledger = new Ledger();
                    ledger.Earn("Bounty: wolf pelts", new Money(25_000));
                    ledger.Spend("A night at the inn", new Money(10_000));
                    Console.WriteLine($"Balance: {ledger.Balance}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public override string ToString() => $"{TotalCopper / 10_000}g {TotalCopper % 10_000 / 100}s {TotalCopper % 100}c";
                    }

                    record Entry(string Note, Money Amount, bool IsIncome);

                    class Ledger
                    {
                        private Entry[] _entries = [];

                        public Money Balance
                        {
                            get
                            {
                                var balance = new Money(0);
                                foreach (Entry entry in _entries)
                                {
                                    balance += entry.Amount;
                                }

                                return balance;
                            }
                        }

                        public void Earn(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, true)];

                        public void Spend(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, false)];
                    }
                    """,
                ExpectedOutput = "Balance: 1g 50s 0c",
                Hint = "Each entry says whether it's income. Use += for income and -= for spending.",
                Solution = """
                    var ledger = new Ledger();
                    ledger.Earn("Bounty: wolf pelts", new Money(25_000));
                    ledger.Spend("A night at the inn", new Money(10_000));
                    Console.WriteLine($"Balance: {ledger.Balance}");

                    readonly record struct Money(int TotalCopper)
                    {
                        public static Money operator +(Money left, Money right) => new Money(left.TotalCopper + right.TotalCopper);

                        public static Money operator -(Money left, Money right) => new Money(left.TotalCopper - right.TotalCopper);

                        public override string ToString() => $"{TotalCopper / 10_000}g {TotalCopper % 10_000 / 100}s {TotalCopper % 100}c";
                    }

                    record Entry(string Note, Money Amount, bool IsIncome);

                    class Ledger
                    {
                        private Entry[] _entries = [];

                        public Money Balance
                        {
                            get
                            {
                                var balance = new Money(0);
                                foreach (Entry entry in _entries)
                                {
                                    if (entry.IsIncome)
                                    {
                                        balance += entry.Amount;
                                    }
                                    else
                                    {
                                        balance -= entry.Amount;
                                    }
                                }

                                return balance;
                            }
                        }

                        public void Earn(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, true)];

                        public void Spend(string note, Money amount) => _entries = [.. _entries, new Entry(note, amount, false)];
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is Money a readonly record struct, and the Ledger a class?",
                null,
                ["Money is a small value that never changes; the ledger has an identity and changes as lines are added", "Structs can have operators and classes can't", "Classes can have indexers and structs can't", "Records can't hold arrays"],
                0,
                "Choose the kind by what the thing is: a value, or something with an identity. Operators and indexers work in classes and structs alike."),
            new QuizQuestion(
                "Why does Money have no * that takes two Money values?",
                null,
                ["Gold times gold means nothing, so no reader would know what it did", "C# can't multiply two structs", "It would be error CS0563", "Because Money already has +"],
                0,
                "Lesson 2.14.5's first question: would a reader guess what it does? Three ropes at a price is clear; gold times gold isn't."),
            new QuizQuestion(
                "Why is GoldCoins to Money implicit, but Money to GoldCoins explicit?",
                null,
                ["Whole gold always fits in Money, but turning Money into whole gold drops the silver and copper", "Implicit conversions must go towards the longer name", "A type can only have one implicit conversion", "Explicit conversions run faster"],
                0,
                "Implicit only when nothing can be lost. The cast on the way back shows that something is dropped."),
            new QuizQuestion(
                "Why does Money keep one total in copper, rather than three numbers?",
                null,
                ["It's exact, and there's only one number to add, take away and compare", "Copper is worth the most", "A struct can only hold one number", "So that ToString has less to do"],
                0,
                "Gold, silver and copper are worked out from the total whenever they're needed, so they can never disagree with it, and 150 silver never needs tidying up."),
            new QuizQuestion(
                "Why is spending ledger.Spend(\"Rope x3\", price), not ledger - price?",
                null,
                ["It's an action that records a line and can be refused, and a name says that", "Classes can't have a - operator", "The - operator only works on numbers", "Because Spend is shorter"],
                0,
                "A ledger isn't an amount. Recording a line, with a note, that might be refused, is something the ledger does, so it's a method."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.6.c1", "How does the project's Money keep its value?", "As one int, TotalCopper. Gold, silver and copper are computed properties worked out from it."),
            new RecapCard("2.14.6.c2", "Which operators does Money have, and why those?", "+ and -, which undo each other, and * by an int for buying several. Nothing a reader would have to guess at."),
            new RecapCard("2.14.6.c3", "How do GoldCoins and Money convert?", "Implicitly from GoldCoins to Money, because nothing is lost, and explicitly back, because the silver and copper are dropped."),
            new RecapCard("2.14.6.c4", "What made the ledger readable with [ ] and ^1?", "A read-only int indexer and a Length property."),
        ],
    };
}
