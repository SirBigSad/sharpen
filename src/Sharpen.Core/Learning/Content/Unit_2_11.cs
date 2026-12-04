namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.11, Operators and indexers: giving your own types the operators, conversions and square brackets that read naturally.</summary>
internal static class Unit_2_11
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        OperatorOverloading(),
        ConversionOperators(),
        Indexers(),
        ExtensionIndexers(),
        CheckedOperators(),
        WhenNotToOverload(),
    ];

    private static LessonContent OperatorOverloading() => new()
    {
        LessonId = "2.11.1",
        Concept = """
            In lesson 2.10.4 you overloaded `==` and `!=`. The same idea works for most of C#'s other operators. **Operator overloading** means writing what `+`, `-`, `*`, `<` and the rest do for your own type, so code that works with coins, stats or map positions reads like arithmetic:

            ```
            var total = purse + reward;
            var geared = baseStats + helm + blade;
            ```

            Nobody wants to write `Coins.Add(purse, reward)` when `purse + reward` says exactly what happens. A purse plus a purse is one fuller purse; a hero's stats plus a helm's bonus are the stats she fights with. When the meaning is that obvious, an operator is the clearest way to say it.

            **Declaring one.** An operator is a `public static` method whose name is `operator` and the symbol. A binary operator takes two parameters, the left and right sides; a unary operator, such as `-x`, takes one.

            ```
            readonly record struct Coins(int Gold, int Silver)
            {
                public int TotalSilver => Gold * 100 + Silver;

                public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                public static Coins operator +(Coins left, Coins right) => FromSilver(left.TotalSilver + right.TotalSilver);

                public static Coins operator *(Coins coins, int times) => FromSilver(coins.TotalSilver * times);
            }
            ```

            Records and record structs can declare operators like any other type; only `==` and `!=` are written for them.

            **Mixed types.** The parameters don't have to match: `Coins * int` scales a price. But `*(Coins coins, int times)` only covers `price * 3`. For `3 * price`, write a second operator with the parameters the other way round. At least one parameter must be your own type (**CS0563**).

            **Return a new value.** An operator should never change its operands. `a + b` makes a new result and leaves `a` and `b` as they were, just as `2 + 3` doesn't change the 2. That's why operators suit unchangeable types: records, readonly structs, and classes with no setters.

            **Compound assignment for free.** Define `+` and you can write `+=`: `purse += reward;` means `purse = purse + reward;`. The same goes for `-=`, `*=` and the rest.

            **Comparisons come in pairs,** like `==` and `!=`: `<` with `>`, and `<=` with `>=` (**CS0216**). Build them on `CompareTo` (lesson 2.10.5), so they always agree with sorting: `left.CompareTo(right) < 0`.

            **What can be overloaded:**

            - Unary: `+`, `-`, `!`, `~`, `++`, `--`, `true` and `false`.
            - Binary: `+`, `-`, `*`, `/`, `%`, `&`, `|`, `^`, `<<`, `>>`, `>>>`, `==`, `!=`, `<`, `>`, `<=` and `>=`.
            - Not at all: `=`, `.`, `?:`, `??`, `new` and `is`. `&&` and `||` can't be overloaded directly. Square brackets are indexers (lesson 2.11.3), and casts are conversion operators (lesson 2.11.2).

            **When it reads well.** Overload an operator when anyone reading the code would guess what it does: adding coins, adding stat bonuses, moving a position by a step. If you'd have to explain what `hero + sword` means, use a named method, such as `hero.Equip(sword)`. Lesson 2.11.6 is about when not to overload.

            **Errors to know:**

            - **CS0019**: Operator '+' cannot be applied to operands of type 'Coins' and 'Coins'. There's no operator for those types, or not in that order.
            - **CS0563**: One of the parameters of a binary operator must be the containing type.
            - **CS0216**: a comparison operator, such as `<`, needs its partner, `>`, declared too.
            """,
        UnderTheHood = """
            **Operators are named methods.** Each operator compiles to a static method with a special name: `op_Addition` for `+`, `op_Subtraction` for `-`, `op_Multiply`, `op_Division`, `op_UnaryNegation` for `-x`, `op_LessThan` for `<`, and so on. `a + b` on two `Coins` becomes a call to `Coins.op_Addition(a, b)`. Other .NET languages without operator syntax can call those methods by name.

            **How the compiler picks one.** For `a + b`, the compiler gathers the `operator +` declarations of both operands' types, adds the built-in ones for numbers and strings, and picks the best match by overload resolution, exactly like a method call (lesson 1.13.2). If none fits, it's CS0019. The choice is made when the program compiles, from the types it can see, just like `==` (lesson 2.10.4).

            **Precedence doesn't change.** Your `*` still binds tighter than your `+`, and `+` tighter than `==`: an operator keeps the precedence and associativity of its symbol (lesson 1.10.2). `share * 4 + leftover == total` means `((share * 4) + leftover) == total`, whatever the types.

            **Compound assignment.** `purse += reward;` compiles to `purse = purse + reward;`, calling your `operator +`. For a struct or a record, that makes a new value and stores it back in the variable; the old value is simply replaced.

            **checked versions.** Since C# 11, a type can also declare a `checked` version of an arithmetic operator, which runs inside a `checked` block (lesson 1.10.7) and can throw on overflow. Lesson 2.11.5 covers it.
            """,
        Examples =
        [
            new WorkedExample(
                "Adding coins",
                """
                var purse = new Coins(3, 80);
                var reward = new Coins(1, 45);

                Console.WriteLine($"Purse: {purse}");
                Console.WriteLine($"After the reward: {purse + reward}");
                Console.WriteLine($"Three nights at the inn: {new Coins(1, 0) * 3}");

                purse += reward;
                Console.WriteLine($"Purse now: {purse}");

                readonly record struct Coins(int Gold, int Silver)
                {
                    public int TotalSilver => Gold * 100 + Silver;

                    public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                    public static Coins operator +(Coins left, Coins right) => FromSilver(left.TotalSilver + right.TotalSilver);

                    public static Coins operator *(Coins coins, int times) => FromSilver(coins.TotalSilver * times);

                    public override string ToString() => $"{Gold}g {Silver}s";
                }
                """,
                """
                It prints:

                ```
                Purse: 3g 80s
                After the reward: 5g 25s
                Three nights at the inn: 3g 0s
                Purse now: 5g 25s
                ```

                - Both operators work in silver: 380 + 145 is 525, which `FromSilver` turns back into 5 gold and 25 silver.
                - `purse + reward` makes a new `Coins`; the second line doesn't change `purse`.
                - `* 3` scales a price. An inn night costs 1 gold at every level, so three nights cost 3.
                - `purse += reward` uses your `+`, then stores the result in `purse`.

                Try `3 * new Coins(1, 0)`. It's CS0019: the operator was written for `Coins * int`, and `int * Coins` needs its own.
                """),
            new WorkedExample(
                "Stats that add up",
                """
                var ayla = new Stats(12, 8, 10);
                var ironHelm = new Stats(0, 0, 3);
                var emberBlade = new Stats(5, 2, 0);

                var geared = ayla + ironHelm + emberBlade;
                Console.WriteLine($"Base: {ayla}");
                Console.WriteLine($"Geared: {geared}");
                Console.WriteLine($"Helm taken off: {geared - ironHelm}");
                Console.WriteLine($"A curse that undoes the blade: {-emberBlade}");

                readonly record struct Stats(int Might, int Finesse, int Vigour)
                {
                    public static Stats operator +(Stats left, Stats right) =>
                        new(left.Might + right.Might, left.Finesse + right.Finesse, left.Vigour + right.Vigour);

                    public static Stats operator -(Stats stats) => new(-stats.Might, -stats.Finesse, -stats.Vigour);

                    public static Stats operator -(Stats left, Stats right) => left + -right;

                    public override string ToString() => $"Might {Might}, Finesse {Finesse}, Vigour {Vigour}";
                }
                """,
                """
                It prints:

                ```
                Base: Might 12, Finesse 8, Vigour 10
                Geared: Might 17, Finesse 10, Vigour 13
                Helm taken off: Might 17, Finesse 10, Vigour 10
                A curse that undoes the blade: Might -5, Finesse -2, Vigour 0
                ```

                - `ayla + ironHelm + emberBlade` runs left to right: two calls to your `+`, each making new stats.
                - There are two `-` operators. The one with one parameter is unary minus, `-emberBlade`. The one with two is subtraction.
                - Subtraction is built from the other two, `left + -right`, so the three can never disagree.

                Try adding the blade twice: `ayla + emberBlade + emberBlade`. Operators compose like ordinary arithmetic.
                """),
            new WorkedExample(
                "Comparison operators from CompareTo",
                """
                var price = new Coins(2, 50);
                var purse = new Coins(3, 0);

                if (purse >= price)
                {
                    Console.WriteLine($"You pay {price} and keep {purse - price}.");
                }

                Console.WriteLine($"Is the price under 2 gold? {price < new Coins(2, 0)}");

                readonly record struct Coins(int Gold, int Silver) : IComparable<Coins>
                {
                    public int TotalSilver => Gold * 100 + Silver;

                    public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                    public int CompareTo(Coins other) => TotalSilver.CompareTo(other.TotalSilver);

                    public static Coins operator -(Coins left, Coins right) => FromSilver(left.TotalSilver - right.TotalSilver);

                    public static bool operator <(Coins left, Coins right) => left.CompareTo(right) < 0;

                    public static bool operator >(Coins left, Coins right) => left.CompareTo(right) > 0;

                    public static bool operator <=(Coins left, Coins right) => left.CompareTo(right) <= 0;

                    public static bool operator >=(Coins left, Coins right) => left.CompareTo(right) >= 0;

                    public override string ToString() => $"{Gold}g {Silver}s";
                }
                """,
                """
                It prints `You pay 2g 50s and keep 0g 50s.` and `Is the price under 2 gold? False`.

                - All four comparison operators ask `CompareTo`, so they agree with each other and with `Array.Sort`.
                - They come in two pairs, `<` with `>` and `<=` with `>=`. Leave one out and the compiler stops you with CS0216.
                - `CompareTo` takes `Coins`, not `Coins?`, because a struct can't be null.

                Try `purse > price && price > new Coins(1, 0)`. Your operators mix with `&&` and `||` like any comparison.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Coins(1, 60);
                var b = new Coins(0, 70);
                Console.WriteLine(a + b);

                readonly record struct Coins(int Gold, int Silver)
                {
                    public int TotalSilver => Gold * 100 + Silver;
                    public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);
                    public static Coins operator +(Coins left, Coins right) => FromSilver(left.TotalSilver + right.TotalSilver);
                    public override string ToString() => $"{Gold}g {Silver}s";
                }
                """,
                "What does this print?",
                ["2g 30s", "1g 130s", "1g 60s0g 70s", "Error CS0019"],
                0,
                "The operator adds in silver, 160 + 70 = 230, and FromSilver turns that into 2 gold and 30 silver."),
            new PredictQuestion(
                """
                readonly record struct Rank(int Value)
                {
                    public static bool operator <(Rank left, Rank right) => left.Value < right.Value;
                }
                """,
                "What does the compiler say?",
                ["Error CS0216: < needs a matching >", "Nothing: > is worked out from <", "Error CS0563", "Nothing, because records write comparison operators"],
                0,
                "Comparison operators come in pairs, like == and !=. Records write == and != for you, but never < or >."),
            new PredictQuestion(
                """
                var price = new Coins(1, 0);
                Console.WriteLine(3 * price);

                readonly record struct Coins(int Gold, int Silver)
                {
                    public int TotalSilver => Gold * 100 + Silver;
                    public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);
                    public static Coins operator *(Coins coins, int times) => FromSilver(coins.TotalSilver * times);
                }
                """,
                "What happens?",
                ["Error CS0019: there's no * for int and Coins", "It prints Coins { Gold = 3, Silver = 0 }", "It prints 3", "The compiler swaps the sides and uses Coins * int"],
                0,
                "Operators match their parameters in order. Coins * int doesn't cover int * Coins; that needs a second operator."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Add the purses",
                Prompt = "`purse + loot` is error **CS0019**: `Coins` has no `+`. Add `public static Coins operator +(Coins left, Coins right)` that adds the two `TotalSilver`s and turns the result back into coins with `FromSilver`. It should print `After looting: 5g 15s`.",
                StarterCode = """
                    var purse = new Coins(4, 75);
                    var loot = new Coins(0, 40);
                    Console.WriteLine($"After looting: {purse + loot}");

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public int TotalSilver => Gold * 100 + Silver;

                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
                ExpectedOutput = "After looting: 5g 15s",
                MustContain = ["public static Coins operator +(Coins left, Coins right)"],
                Hint = "The body is one expression: FromSilver(left.TotalSilver + right.TotalSilver). 475 + 40 silver is 515.",
                Solution = """
                    var purse = new Coins(4, 75);
                    var loot = new Coins(0, 40);
                    Console.WriteLine($"After looting: {purse + loot}");

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public int TotalSilver => Gold * 100 + Silver;

                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public static Coins operator +(Coins left, Coins right) => FromSilver(left.TotalSilver + right.TotalSilver);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Gear bonuses",
                Prompt = "The loop adds each piece of gear with `total += piece;`, which needs a `+` for `Stats`. Give `Stats` a body with `public static Stats operator +(Stats left, Stats right)` that adds each stat. It should print `Might 13, Finesse 18, Vigour 11`.",
                StarterCode = """
                    var hero = new Stats(10, 14, 9);
                    Stats[] gear = [new Stats(2, 0, 1), new Stats(0, 3, 0), new Stats(1, 1, 1)];

                    var total = hero;
                    foreach (var piece in gear)
                    {
                        total += piece;
                    }
                    Console.WriteLine($"Might {total.Might}, Finesse {total.Finesse}, Vigour {total.Vigour}");

                    readonly record struct Stats(int Might, int Finesse, int Vigour);
                    """,
                ExpectedOutput = "Might 13, Finesse 18, Vigour 11",
                MustContain = ["public static Stats operator +(Stats left, Stats right)"],
                Hint = "Replace the ; after the record's brackets with { }, and inside return new(left.Might + right.Might, ...) for all three stats. += comes free once + exists.",
                Solution = """
                    var hero = new Stats(10, 14, 9);
                    Stats[] gear = [new Stats(2, 0, 1), new Stats(0, 3, 0), new Stats(1, 1, 1)];

                    var total = hero;
                    foreach (var piece in gear)
                    {
                        total += piece;
                    }
                    Console.WriteLine($"Might {total.Might}, Finesse {total.Finesse}, Vigour {total.Vigour}");

                    readonly record struct Stats(int Might, int Finesse, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new(left.Might + right.Might, left.Finesse + right.Finesse, left.Vigour + right.Vigour);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Either way round",
                Prompt = """
                    Prices get scaled both ways round: `night * 5` and `20 * arrow`. Add both operators: `public static Coins operator *(Coins coins, int times)` and `public static Coins operator *(int times, Coins coins)`. Let the second one call the first, so the maths lives in one place. It should print:

                    ```
                    Five nights: 5g 0s
                    A quiver of 20: 3g 0s
                    ```
                    """,
                StarterCode = """
                    var night = new Coins(1, 0);
                    var arrow = new Coins(0, 15);
                    Console.WriteLine($"Five nights: {night * 5}");
                    Console.WriteLine($"A quiver of 20: {20 * arrow}");

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public int TotalSilver => Gold * 100 + Silver;

                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
                ExpectedOutput = "Five nights: 5g 0s\nA quiver of 20: 3g 0s",
                MustContain = ["operator *(Coins coins, int times)", "operator *(int times, Coins coins)"],
                Hint = "The first is FromSilver(coins.TotalSilver * times). The second can simply be coins * times, which calls the first.",
                Solution = """
                    var night = new Coins(1, 0);
                    var arrow = new Coins(0, 15);
                    Console.WriteLine($"Five nights: {night * 5}");
                    Console.WriteLine($"A quiver of 20: {20 * arrow}");

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public int TotalSilver => Gold * 100 + Silver;

                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public static Coins operator *(Coins coins, int times) => FromSilver(coins.TotalSilver * times);

                        public static Coins operator *(int times, Coins coins) => coins * times;

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A step on the map",
                Prompt = """
                    A position plus a step is a new position. Give `GridPos` a body with `public static GridPos operator +(GridPos position, Offset step)`, returning a new `GridPos` moved by `Dx` and `Dy`. Then `position += step` works in the loop. It should print:

                    ```
                    Now at (3, 3)
                    Now at (4, 3)
                    Now at (4, 2)
                    Now at (1, 4)
                    ```
                    """,
                StarterCode = """
                    var position = new GridPos(2, 3);
                    Offset[] route = [new Offset(1, 0), new Offset(1, 0), new Offset(0, -1), new Offset(-3, 2)];

                    foreach (var step in route)
                    {
                        position += step;
                        Console.WriteLine($"Now at ({position.X}, {position.Y})");
                    }

                    readonly record struct GridPos(int X, int Y);

                    readonly record struct Offset(int Dx, int Dy);
                    """,
                ExpectedOutput = "Now at (3, 3)\nNow at (4, 3)\nNow at (4, 2)\nNow at (1, 4)",
                MustContain = ["operator +(GridPos position, Offset step)"],
                Hint = "The two parameters have different types, and that's fine: one of them is GridPos, the type the operator lives in. The result is new(position.X + step.Dx, position.Y + step.Dy).",
                Solution = """
                    var position = new GridPos(2, 3);
                    Offset[] route = [new Offset(1, 0), new Offset(1, 0), new Offset(0, -1), new Offset(-3, 2)];

                    foreach (var step in route)
                    {
                        position += step;
                        Console.WriteLine($"Now at ({position.X}, {position.Y})");
                    }

                    readonly record struct GridPos(int X, int Y)
                    {
                        public static GridPos operator +(GridPos position, Offset step) =>
                            new(position.X + step.Dx, position.Y + step.Dy);
                    }

                    readonly record struct Offset(int Dx, int Dy);
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Comparisons come in pairs",
                Prompt = """
                    `Coins` has `<`, but not `>`, so the compiler says **CS0216**, and the program also uses `>=`. Add `>`, `<=` and `>=`, each built on `CompareTo` like `<` is. It should print:

                    ```
                    1g 90s: affordable
                    2g 10s: affordable
                    2g 50s: too dear
                    Richer than 2 gold: True
                    Poorer than 1 gold: False
                    ```
                    """,
                StarterCode = """
                    var purse = new Coins(2, 10);
                    Coins[] prices = [new Coins(1, 90), new Coins(2, 10), new Coins(2, 50)];
                    foreach (var price in prices)
                    {
                        string verdict = purse >= price ? "affordable" : "too dear";
                        Console.WriteLine($"{price}: {verdict}");
                    }
                    Console.WriteLine($"Richer than 2 gold: {purse > new Coins(2, 0)}");
                    Console.WriteLine($"Poorer than 1 gold: {purse < new Coins(1, 0)}");

                    readonly record struct Coins(int Gold, int Silver) : IComparable<Coins>
                    {
                        public int TotalSilver => Gold * 100 + Silver;

                        public int CompareTo(Coins other) => TotalSilver.CompareTo(other.TotalSilver);

                        public static bool operator <(Coins left, Coins right) => left.CompareTo(right) < 0;

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
                ExpectedOutput = "1g 90s: affordable\n2g 10s: affordable\n2g 50s: too dear\nRicher than 2 gold: True\nPoorer than 1 gold: False",
                MustContain = ["operator >(Coins left, Coins right)", "operator <=(Coins left, Coins right)", "operator >=(Coins left, Coins right)"],
                Hint = "Copy the < operator three times, changing the symbol in the name and the comparison with 0 to match: > 0, <= 0 and >= 0.",
                Solution = """
                    var purse = new Coins(2, 10);
                    Coins[] prices = [new Coins(1, 90), new Coins(2, 10), new Coins(2, 50)];
                    foreach (var price in prices)
                    {
                        string verdict = purse >= price ? "affordable" : "too dear";
                        Console.WriteLine($"{price}: {verdict}");
                    }
                    Console.WriteLine($"Richer than 2 gold: {purse > new Coins(2, 0)}");
                    Console.WriteLine($"Poorer than 1 gold: {purse < new Coins(1, 0)}");

                    readonly record struct Coins(int Gold, int Silver) : IComparable<Coins>
                    {
                        public int TotalSilver => Gold * 100 + Silver;

                        public int CompareTo(Coins other) => TotalSilver.CompareTo(other.TotalSilver);

                        public static bool operator <(Coins left, Coins right) => left.CompareTo(right) < 0;

                        public static bool operator >(Coins left, Coins right) => left.CompareTo(right) > 0;

                        public static bool operator <=(Coins left, Coins right) => left.CompareTo(right) <= 0;

                        public static bool operator >=(Coins left, Coins right) => left.CompareTo(right) >= 0;

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Blessings and weaknesses",
                Prompt = """
                    `Stats` can add, but the program also subtracts a weakness and reverses a blessing. Add unary minus, `public static Stats operator -(Stats stats)`, which flips the sign of every stat, and subtraction, `public static Stats operator -(Stats left, Stats right)`, written as `left + -right`. It should print:

                    ```
                    Blessed: Might 14, Finesse 10, Vigour 12
                    Weakened: Might 9, Finesse 8, Vigour 9
                    The blessing reversed: Might -2, Finesse -2, Vigour -2
                    ```
                    """,
                StarterCode = """
                    var ayla = new Stats(12, 8, 10);
                    var blessing = new Stats(2, 2, 2);
                    var weakness = new Stats(3, 0, 1);

                    Console.WriteLine($"Blessed: {ayla + blessing}");
                    Console.WriteLine($"Weakened: {ayla - weakness}");
                    Console.WriteLine($"The blessing reversed: {-blessing}");

                    readonly record struct Stats(int Might, int Finesse, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new(left.Might + right.Might, left.Finesse + right.Finesse, left.Vigour + right.Vigour);

                        public override string ToString() => $"Might {Might}, Finesse {Finesse}, Vigour {Vigour}";
                    }
                    """,
                ExpectedOutput = "Blessed: Might 14, Finesse 10, Vigour 12\nWeakened: Might 9, Finesse 8, Vigour 9\nThe blessing reversed: Might -2, Finesse -2, Vigour -2",
                MustContain = ["operator -(Stats stats)", "operator -(Stats left, Stats right)", "left + -right"],
                Hint = "Two operators can share the symbol - because they take a different number of parameters. Unary minus returns new(-stats.Might, -stats.Finesse, -stats.Vigour).",
                Solution = """
                    var ayla = new Stats(12, 8, 10);
                    var blessing = new Stats(2, 2, 2);
                    var weakness = new Stats(3, 0, 1);

                    Console.WriteLine($"Blessed: {ayla + blessing}");
                    Console.WriteLine($"Weakened: {ayla - weakness}");
                    Console.WriteLine($"The blessing reversed: {-blessing}");

                    readonly record struct Stats(int Might, int Finesse, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new(left.Might + right.Might, left.Finesse + right.Finesse, left.Vigour + right.Vigour);

                        public static Stats operator -(Stats stats) => new(-stats.Might, -stats.Finesse, -stats.Vigour);

                        public static Stats operator -(Stats left, Stats right) => left + -right;

                        public override string ToString() => $"Might {Might}, Finesse {Finesse}, Vigour {Vigour}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Leave the operands alone",
                Prompt = """
                    Pooling two purses should make a new purse and leave both as they were. This `+` pours the right purse into the left one and returns it, so `mine` changes too. Make `+` return a new purse instead: `new Purse(left.Silver + right.Silver)`. It should print:

                    ```
                    Mine: 300 silver
                    Yours: 200 silver
                    Shared: 500 silver
                    ```
                    """,
                StarterCode = """
                    var mine = new Purse(300);
                    var yours = new Purse(200);
                    var shared = mine + yours;

                    Console.WriteLine($"Mine: {mine.Silver} silver");
                    Console.WriteLine($"Yours: {yours.Silver} silver");
                    Console.WriteLine($"Shared: {shared.Silver} silver");

                    sealed class Purse(int silver)
                    {
                        public int Silver { get; private set; } = silver;

                        public static Purse operator +(Purse left, Purse right)
                        {
                            left.Silver += right.Silver;
                            return left;
                        }
                    }
                    """,
                ExpectedOutput = "Mine: 300 silver\nYours: 200 silver\nShared: 500 silver",
                MustContain = ["new Purse(left.Silver + right.Silver)"],
                MustNotContain = ["left.Silver +="],
                Hint = "2 + 3 doesn't change the 2. An operator works out a result from its operands and hands back something new.",
                Solution = """
                    var mine = new Purse(300);
                    var yours = new Purse(200);
                    var shared = mine + yours;

                    Console.WriteLine($"Mine: {mine.Silver} silver");
                    Console.WriteLine($"Yours: {yours.Silver} silver");
                    Console.WriteLine($"Shared: {shared.Silver} silver");

                    sealed class Purse(int silver)
                    {
                        public int Silver { get; private set; } = silver;

                        public static Purse operator +(Purse left, Purse right) => new Purse(left.Silver + right.Silver);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Splitting the loot",
                Prompt = """
                    Four companions split a night's loot. Give `Coins` these operators, all working in silver through `TotalSilver` and `FromSilver`:

                    - `+(Coins left, Coins right)`: the two amounts together.
                    - `*(Coins coins, int times)`: the amount that many times.
                    - `/(Coins coins, int parts)`: one share, rounded down, as integer division does.
                    - `%(Coins coins, int parts)`: what's left over after the shares.

                    Then add up the drops with `+=`, work out each share and the leftover, and check that the shares and the leftover add back up to the total with `==`, which the record struct already has. It should print:

                    ```
                    Total loot: 7g 35s
                    Each of 4 takes 1g 83s
                    Left for the party chest: 0g 3s
                    Adds up: True
                    ```
                    """,
                StarterCode = """
                    Coins[] drops = [new Coins(2, 45), new Coins(0, 80), new Coins(1, 10), new Coins(3, 0)];
                    int partySize = 4;

                    // Add up the drops, split them, and check the split adds up.

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public int TotalSilver => Gold * 100 + Silver;

                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
                ExpectedOutput = "Total loot: 7g 35s\nEach of 4 takes 1g 83s\nLeft for the party chest: 0g 3s\nAdds up: True",
                MustContain = ["operator /(Coins coins, int parts)", "operator %(Coins coins, int parts)", "+="],
                MustNotContain = ["1g 83s", "7g 35s"],
                Hint = "Start with var total = new Coins(0, 0); and add each drop. 735 silver / 4 is 183, and 735 % 4 is 3. The check is share * partySize + leftover == total: your operators keep the usual precedence.",
                Solution = """
                    Coins[] drops = [new Coins(2, 45), new Coins(0, 80), new Coins(1, 10), new Coins(3, 0)];
                    int partySize = 4;

                    var total = new Coins(0, 0);
                    foreach (var drop in drops)
                    {
                        total += drop;
                    }

                    var share = total / partySize;
                    var leftover = total % partySize;

                    Console.WriteLine($"Total loot: {total}");
                    Console.WriteLine($"Each of {partySize} takes {share}");
                    Console.WriteLine($"Left for the party chest: {leftover}");
                    Console.WriteLine($"Adds up: {share * partySize + leftover == total}");

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public int TotalSilver => Gold * 100 + Silver;

                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public static Coins operator +(Coins left, Coins right) => FromSilver(left.TotalSilver + right.TotalSilver);

                        public static Coins operator *(Coins coins, int times) => FromSilver(coins.TotalSilver * times);

                        public static Coins operator /(Coins coins, int parts) => FromSilver(coins.TotalSilver / parts);

                        public static Coins operator %(Coins coins, int parts) => FromSilver(coins.TotalSilver % parts);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.1.d1",
                Prompt = "This should print `Total: 4g 10s`. The compiler says **CS0029**: Cannot implicitly convert type 'int' to 'Coins'. The `+` operator returns a number of silver pieces, not coins.",
                BrokenCode = """
                    var purse = new Coins(2, 30);
                    var reward = new Coins(1, 80);
                    Coins total = purse + reward;
                    Console.WriteLine($"Total: {total}");

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public int TotalSilver => Gold * 100 + Silver;

                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public static int operator +(Coins left, Coins right) => left.TotalSilver + right.TotalSilver;

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
                ExpectedOutput = "Total: 4g 10s",
                Hint = "Coins plus coins should give coins. Change the return type, and turn the silver back into coins with the method that's already there.",
                Solution = """
                    var purse = new Coins(2, 30);
                    var reward = new Coins(1, 80);
                    Coins total = purse + reward;
                    Console.WriteLine($"Total: {total}");

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public int TotalSilver => Gold * 100 + Silver;

                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public static Coins operator +(Coins left, Coins right) => FromSilver(left.TotalSilver + right.TotalSilver);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.11.1.d2",
                Prompt = "A curse should lower Ayla's stats, so this should print `Cursed: Might 10, Finesse 7, Vigour 7`. It prints `Cursed: Might 14, Finesse 9, Vigour 13`: the curse made her stronger. The `-` operator was copied from `+` and never changed.",
                BrokenCode = """
                    var ayla = new Stats(12, 8, 10);
                    var curse = new Stats(2, 1, 3);
                    Console.WriteLine($"Cursed: {ayla - curse}");

                    readonly record struct Stats(int Might, int Finesse, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new(left.Might + right.Might, left.Finesse + right.Finesse, left.Vigour + right.Vigour);

                        public static Stats operator -(Stats left, Stats right) =>
                            new(left.Might + right.Might, left.Finesse + right.Finesse, left.Vigour + right.Vigour);

                        public override string ToString() => $"Might {Might}, Finesse {Finesse}, Vigour {Vigour}";
                    }
                    """,
                ExpectedOutput = "Cursed: Might 10, Finesse 7, Vigour 7",
                Hint = "Each stat should be taken away, not added. Read the - operator's body one stat at a time.",
                Solution = """
                    var ayla = new Stats(12, 8, 10);
                    var curse = new Stats(2, 1, 3);
                    Console.WriteLine($"Cursed: {ayla - curse}");

                    readonly record struct Stats(int Might, int Finesse, int Vigour)
                    {
                        public static Stats operator +(Stats left, Stats right) =>
                            new(left.Might + right.Might, left.Finesse + right.Finesse, left.Vigour + right.Vigour);

                        public static Stats operator -(Stats left, Stats right) =>
                            new(left.Might - right.Might, left.Finesse - right.Finesse, left.Vigour - right.Vigour);

                        public override string ToString() => $"Might {Might}, Finesse {Finesse}, Vigour {Vigour}";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How is a binary operator such as `+` declared?",
                null,
                ["public static Coins operator +(Coins left, Coins right)", "public Coins operator +(Coins right)", "public static Coins Add(Coins left, Coins right) as +", "public override Coins operator +(Coins left, Coins right)"],
                0,
                "Operators are public static methods named operator followed by the symbol, with one parameter for each side."),
            new QuizQuestion(
                "You've written `Coins operator *(Coins coins, int times)`. Does `2 * price` compile?",
                null,
                ["No: int * Coins needs its own operator", "Yes: * works either way round", "Yes, but it multiplies the int by 0", "Only inside a checked block"],
                0,
                "The compiler matches the operands to the parameters in order. Declare a second operator with the parameters swapped, and let it call the first."),
            new QuizQuestion(
                "What should `a + b` do to `a` and `b`?",
                null,
                ["Nothing: it returns a new value and leaves both unchanged", "Add b into a and return a", "Set both to the result", "Set b to zero"],
                0,
                "Readers expect operators to behave like arithmetic, where 2 + 3 doesn't change the 2."),
            new QuizQuestion(
                "You've defined `+` for `Coins`. What does `purse += reward;` do?",
                null,
                ["purse = purse + reward, using your +", "It doesn't compile until you define +=", "It changes reward too", "It calls Equals"],
                0,
                "Compound assignment is built from the binary operator, then stores the result back in the variable."),
            new QuizQuestion(
                "Which of these can't be overloaded?",
                null,
                ["=", "%", "!", ">>"],
                0,
                "Assignment always copies the value or the reference. %, ! and >> can all be given a meaning for your type."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.1.c1", "How do you overload an operator?", "Declare public static ReturnType operator symbol(parameters), such as public static Coins operator +(Coins left, Coins right). One parameter must be your type."),
            new RecapCard("2.11.1.c2", "What do you get for free when you define +?", "+=, built from your +. The same goes for -=, *= and the other compound assignments."),
            new RecapCard("2.11.1.c3", "Which operators must come in pairs?", "== with !=, < with >, and <= with >= (CS0216). Build the comparisons on CompareTo."),
            new RecapCard("2.11.1.c4", "When should you overload an operator?", "When anyone reading the code would guess what it does, like adding coins or stat bonuses. Otherwise, use a named method."),
        ],
    };

    private static LessonContent ConversionOperators() => new()
    {
        LessonId = "2.11.2",
        Concept = """
            Lesson 1.11.3 showed C#'s built-in conversions. An `int` slips into a `long` without a word from you, but a `double` going into an `int` needs a cast, because the fraction is lost. **Conversion operators** give your own types the same two kinds of conversion.

            Think of a moneychanger at the market. Gold into silver is safe: every gold piece is exactly 100 silver, so nobody signs anything. Silver into gold is different: 275 silver makes 2 gold, and the 75 left over doesn't fit. The changer makes you sign for that loss. In C#, the signature is the cast.

            **Declaring them.** A conversion operator is a `public static` method named after the type it converts *to*:

            ```
            readonly record struct Gold(int Amount)
            {
                public static implicit operator Silver(Gold gold) => new(gold.Amount * 100);
            }

            readonly record struct Silver(int Amount)
            {
                public static explicit operator Gold(Silver silver) => new(silver.Amount / 100);
            }
            ```

            Read the first one as "a `Gold` can quietly become a `Silver`". Then:

            ```
            Silver purse = new Gold(3);         // implicit: no cast needed
            Gold bars = (Gold)new Silver(275);  // explicit: the cast is required
            ```

            **Implicit or explicit?**

            - **implicit** when the conversion always works and loses nothing. The compiler then uses it wherever it's needed: assignments, method arguments, return values, even arithmetic.
            - **explicit** when information can be lost, such as a remainder or a fraction, or when the conversion can fail. The cast in the caller's code is the warning that something might be left behind.

            An implicit conversion that rounds or throws is a trap, because it runs where nobody can see it. When in doubt, make it explicit.

            **The rules.**

            - One side, the source or the target, must be the type you're writing in (**CS0556**). A type can't convert to itself (**CS0555**).
            - Between the same two types there's one conversion, implicit or explicit, never both (**CS0557**). You never need both anyway: an implicit conversion can still be written with a cast.
            - No conversions to or from interfaces, base classes or derived classes (**CS0552**, **CS0553**, **CS0554**). C# already has conversions for those.
            - `is`, `as` and patterns ignore your conversions. A `Gold` converts to a `Silver`, but it isn't one, so `new Gold(3) is Silver` is false.

            **Errors to know:**

            - **CS0266**: Cannot implicitly convert type 'Silver' to 'Gold'. An explicit conversion exists (are you missing a cast?). Write the cast.
            - **CS0029**: Cannot implicitly convert type 'Gold' to 'Silver'. There's no conversion at all.
            - **CS0030**: Cannot convert type 'Silver' to 'Gold'. Even a cast can't help, because no conversion exists.
            - **CS0557**: Duplicate user-defined conversion: the same conversion is declared twice, or as both implicit and explicit.
            """,
        UnderTheHood = """
            **Two method names.** Every implicit conversion compiles to a static method called `op_Implicit`, and every explicit one to `op_Explicit`. A type with several conversions has several methods with the same name and the same kind of parameter, differing only in what they return. C# won't let you write ordinary methods like that, but .NET allows it, and the compiler uses that for conversions. It's also why the spec counts the source and target types as a conversion's whole signature: implicit and explicit aren't part of it, so declaring both is a duplicate.

            **One of yours, plus built-in ones.** The compiler may put a built-in conversion before or after yours, but never two of yours in a row. If `Level` converts implicitly to `int`, then `long total = level;` works: `Level` to `int` is yours, and `int` to `long` is built in. But if `Gold` converts to `Silver` and `Silver` converts to `Coins`, a `Gold` won't quietly become `Coins`: that would take two of yours.

            **Chosen while compiling.** Like operators, conversions are picked from the types the compiler can see. If a `Silver` is stored in an `object` variable, `(Gold)thing` doesn't call your operator: conversions from `object` can't be user-defined, so it's an unboxing (lesson 2.9.10), which checks that the box holds a `Gold` and throws an `InvalidCastException` when it doesn't.

            **Arithmetic through a conversion.** When a type has no operator of its own, the compiler tries the built-in operators, and an implicit conversion lets your type in. That's how `level * 14` works for a `Level` with an implicit conversion to `int`: it becomes `(int)level * 14`. Lesson 2.11.6 shows the catch: every other `int` operator works on levels too.

            **They're all over .NET.** `System.Index`, the type behind `^1` (lesson 1.15.2), has an implicit conversion from `int`, which is why a method that takes an `Index` happily accepts `2`. `DateTimeOffset` has an implicit conversion from `DateTime` (lesson 1.17.4).
            """,
        Examples =
        [
            new WorkedExample(
                "Gold into silver, and back",
                """
                Gold reward = new(3);
                Silver inPurse = reward;
                Console.WriteLine($"Reward: {reward}, which is {inPurse}");

                Silver takings = new(275);
                Gold bars = (Gold)takings;
                Console.WriteLine($"Takings: {takings}, cashed in as {bars}");

                readonly record struct Gold(int Amount)
                {
                    public static implicit operator Silver(Gold gold) => new(gold.Amount * 100);

                    public override string ToString() => $"{Amount} gold";
                }

                readonly record struct Silver(int Amount)
                {
                    public static explicit operator Gold(Silver silver) => new(silver.Amount / 100);

                    public override string ToString() => $"{Amount} silver";
                }
                """,
                """
                It prints:

                ```
                Reward: 3 gold, which is 300 silver
                Takings: 275 silver, cashed in as 2 gold
                ```

                - `Silver inPurse = reward;` calls `Gold`'s implicit operator. No cast, because nothing can go wrong.
                - `(Gold)takings` calls `Silver`'s explicit operator. Integer division keeps 2 gold, and the 75 silver are left behind. The cast is where the reader sees that.
                - Each conversion lives in one of the two types it connects. Either one would do; the rule is only that one side must be the type you're writing in.

                Delete `(Gold)` from `Gold bars = (Gold)takings;` and read the error: CS0266, an explicit conversion exists.
                """),
            new WorkedExample(
                "A level that's always in range",
                """
                Level[] levels = [(Level)1, (Level)12, (Level)60];

                foreach (var level in levels)
                {
                    int health = 80 + level * 14;
                    Console.WriteLine($"Level {level}: {health} health before Vigour");
                }

                readonly struct Level
                {
                    private Level(int value) => Value = value;

                    public int Value { get; }

                    public static explicit operator Level(int value)
                    {
                        if (value < 1 || value > 60)
                        {
                            throw new ArgumentOutOfRangeException(nameof(value), "Levels run from 1 to 60.");
                        }
                        return new Level(value);
                    }

                    public static implicit operator int(Level level) => level.Value;

                    public override string ToString() => Value.ToString();
                }
                """,
                """
                It prints:

                ```
                Level 1: 94 health before Vigour
                Level 12: 248 health before Vigour
                Level 60: 920 health before Vigour
                ```

                - The constructor is private, so the cast is the only way to make a `Level`, and the cast checks the range. Any `Level` in the program is a valid one.
                - Going from `int` to `Level` can fail, so it's explicit. Going from `Level` to `int` never fails, so it's implicit.
                - `level * 14`: `Level` has no `*`, so the compiler uses the `int` one, turning the level into an `int` first. Each level adds 14 health, as in Emberfall's formula.

                Change `(Level)60` to `(Level)75` and run it. The program stops with an `ArgumentOutOfRangeException` the moment the bad level is made, not an hour later.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Silver purse = new Gold(2);
                Console.WriteLine(purse);

                readonly record struct Gold(int Amount)
                {
                    public static implicit operator Silver(Gold gold) => new(gold.Amount * 100);
                }

                readonly record struct Silver(int Amount)
                {
                    public override string ToString() => $"{Amount} silver";
                }
                """,
                "What does this print?",
                ["200 silver", "2 silver", "Error CS0266: a cast is needed", "Gold { Amount = 2 }"],
                0,
                "The implicit conversion runs on assignment, so purse is a Silver worth 200, printed by Silver's ToString."),
            new PredictQuestion(
                """
                Gold bars = new Silver(450);

                readonly record struct Gold(int Amount);

                readonly record struct Silver(int Amount)
                {
                    public static explicit operator Gold(Silver silver) => new(silver.Amount / 100);
                }
                """,
                "What does the compiler say?",
                ["Error CS0266: an explicit conversion exists, so a cast is needed", "Nothing: bars is 4 gold", "Error CS0029: there's no conversion", "Nothing: bars is 4.5 gold"],
                0,
                "An explicit conversion only runs when you write the cast: Gold bars = (Gold)new Silver(450);"),
            new PredictQuestion(
                """
                Console.WriteLine((Gold)new Silver(199));

                readonly record struct Gold(int Amount)
                {
                    public override string ToString() => $"{Amount} gold";
                }

                readonly record struct Silver(int Amount)
                {
                    public static explicit operator Gold(Silver silver) => new(silver.Amount / 100);
                }
                """,
                "What does this print?",
                ["1 gold", "2 gold", "1.99 gold", "199 silver"],
                0,
                "The operator uses integer division, which drops the remainder: 199 / 100 is 1. That loss is why it's explicit."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Gold into silver",
                Prompt = "`Silver total = reward;` is error **CS0029**: there's no way to turn a `Gold` into a `Silver`. Inside `Gold`, add `public static implicit operator Silver(Gold gold)`, returning a `Silver` worth 100 times the gold. It should print `The chest holds 500 silver`.",
                StarterCode = """
                    Gold reward = new(5);
                    Silver total = reward;
                    Console.WriteLine($"The chest holds {total}");

                    readonly record struct Gold(int Amount)
                    {
                        public override string ToString() => $"{Amount} gold";
                    }

                    readonly record struct Silver(int Amount)
                    {
                        public override string ToString() => $"{Amount} silver";
                    }
                    """,
                ExpectedOutput = "The chest holds 500 silver",
                MustContain = ["public static implicit operator Silver(Gold gold)"],
                Hint = "The body is one expression: new(gold.Amount * 100). The target type is already known, so new( ) makes a Silver.",
                Solution = """
                    Gold reward = new(5);
                    Silver total = reward;
                    Console.WriteLine($"The chest holds {total}");

                    readonly record struct Gold(int Amount)
                    {
                        public static implicit operator Silver(Gold gold) => new(gold.Amount * 100);

                        public override string ToString() => $"{Amount} gold";
                    }

                    readonly record struct Silver(int Amount)
                    {
                        public override string ToString() => $"{Amount} silver";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Silver into gold",
                Prompt = "The cast `(Gold)takings` is error **CS0030**: Cannot convert type 'Silver' to 'Gold'. Inside `Silver`, add `public static explicit operator Gold(Silver silver)`, keeping only the whole gold pieces. It should print `780 silver becomes 7 gold`.",
                StarterCode = """
                    Silver takings = new(780);
                    Gold bars = (Gold)takings;
                    Console.WriteLine($"{takings} becomes {bars}");

                    readonly record struct Gold(int Amount)
                    {
                        public override string ToString() => $"{Amount} gold";
                    }

                    readonly record struct Silver(int Amount)
                    {
                        public override string ToString() => $"{Amount} silver";
                    }
                    """,
                ExpectedOutput = "780 silver becomes 7 gold",
                MustContain = ["public static explicit operator Gold(Silver silver)"],
                Hint = "Integer division by 100 keeps the whole gold pieces and drops the change.",
                Solution = """
                    Silver takings = new(780);
                    Gold bars = (Gold)takings;
                    Console.WriteLine($"{takings} becomes {bars}");

                    readonly record struct Gold(int Amount)
                    {
                        public override string ToString() => $"{Amount} gold";
                    }

                    readonly record struct Silver(int Amount)
                    {
                        public static explicit operator Gold(Silver silver) => new(silver.Amount / 100);

                        public override string ToString() => $"{Amount} silver";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A level that works as a number",
                Prompt = "`level * 14` is error **CS0019**: `Level` has no `*`. Rather than writing operators, let a level become an `int` whenever one is needed: give `Level` a body with `public static implicit operator int(Level level)`. It should print `Level 7 health: 178`.",
                StarterCode = """
                    var level = new Level(7);
                    int health = 80 + level * 14;
                    Console.WriteLine($"Level {level.Value} health: {health}");

                    readonly record struct Level(int Value);
                    """,
                ExpectedOutput = "Level 7 health: 178",
                MustContain = ["public static implicit operator int(Level level)"],
                Hint = "Replace the ; after the record's brackets with { }, and inside return level.Value. Then the built-in int * can be used.",
                Solution = """
                    var level = new Level(7);
                    int health = 80 + level * 14;
                    Console.WriteLine($"Level {level.Value} health: {health}");

                    readonly record struct Level(int Value)
                    {
                        public static implicit operator int(Level level) => level.Value;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Sign for the loss",
                Prompt = "This conversion drops the change, 50 silver here, without a word. Make it explicit, and add the cast where it's used, `(Gold)takings`, so the loss can be seen in the code. It should still print `Cashed in: 12 gold`.",
                StarterCode = """
                    Silver takings = new(1_250);
                    Gold bars = takings;
                    Console.WriteLine($"Cashed in: {bars}");

                    readonly record struct Gold(int Amount)
                    {
                        public override string ToString() => $"{Amount} gold";
                    }

                    readonly record struct Silver(int Amount)
                    {
                        public static implicit operator Gold(Silver silver) => new(silver.Amount / 100);

                        public override string ToString() => $"{Amount} silver";
                    }
                    """,
                ExpectedOutput = "Cashed in: 12 gold",
                MustContain = ["explicit operator Gold(Silver silver)", "(Gold)takings"],
                MustNotContain = ["implicit operator Gold"],
                Hint = "Swap one word in the operator. Then the compiler will tell you exactly where the cast is missing.",
                Solution = """
                    Silver takings = new(1_250);
                    Gold bars = (Gold)takings;
                    Console.WriteLine($"Cashed in: {bars}");

                    readonly record struct Gold(int Amount)
                    {
                        public override string ToString() => $"{Amount} gold";
                    }

                    readonly record struct Silver(int Amount)
                    {
                        public static explicit operator Gold(Silver silver) => new(silver.Amount / 100);

                        public override string ToString() => $"{Amount} silver";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Armour as a percentage",
                Prompt = """
                    `Percent` needs two conversions. Write each with the right keyword:

                    - From a `double` fraction, such as 0.237, to a `Percent` of whole percent. This rounds, so make it explicit: `public static explicit operator Percent(double fraction)`, built with `(int)Math.Round(fraction * 100)`.
                    - From a `Percent` to an `int`. This is exact, so make it implicit: `public static implicit operator int(Percent percent)`.

                    It should print:

                    ```
                    Armour 24% turns 14 of a 60-point blow.
                    Ward 50% turns 30 of a 60-point blow.
                    ```
                    """,
                StarterCode = """
                    Percent armour = (Percent)0.237;
                    Percent ward = (Percent)0.5;
                    int blow = 60;

                    Console.WriteLine($"Armour {armour} turns {blow * armour / 100} of a {blow}-point blow.");
                    Console.WriteLine($"Ward {ward} turns {blow * ward / 100} of a {blow}-point blow.");

                    readonly record struct Percent(int Value)
                    {
                        public override string ToString() => $"{Value}%";
                    }
                    """,
                ExpectedOutput = "Armour 24% turns 14 of a 60-point blow.\nWard 50% turns 30 of a 60-point blow.",
                MustContain = ["public static explicit operator Percent(double fraction)", "public static implicit operator int(Percent percent)"],
                Hint = "0.237 × 100 is 23.7, which rounds to 24. Then 60 × 24 / 100 is 14 with integer division.",
                Solution = """
                    Percent armour = (Percent)0.237;
                    Percent ward = (Percent)0.5;
                    int blow = 60;

                    Console.WriteLine($"Armour {armour} turns {blow * armour / 100} of a {blow}-point blow.");
                    Console.WriteLine($"Ward {ward} turns {blow * ward / 100} of a {blow}-point blow.");

                    readonly record struct Percent(int Value)
                    {
                        public static explicit operator Percent(double fraction) => new((int)Math.Round(fraction * 100));

                        public static implicit operator int(Percent percent) => percent.Value;

                        public override string ToString() => $"{Value}%";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Positions from pairs",
                Prompt = """
                    Writing `new GridPos(2, 3)` everywhere gets tiring. Add `public static implicit operator GridPos((int X, int Y) pair)` so a tuple (lesson 1.16.5) turns into a `GridPos`, both in the assignment and in the call. It should print:

                    ```
                    Camp at (2, 3)
                    Steps to the well: 7
                    ```
                    """,
                StarterCode = """
                    GridPos camp = (2, 3);
                    Console.WriteLine($"Camp at {camp}");
                    Console.WriteLine($"Steps to the well: {Distance(camp, (5, 7))}");

                    static int Distance(GridPos from, GridPos to) => Math.Abs(to.X - from.X) + Math.Abs(to.Y - from.Y);

                    readonly record struct GridPos(int X, int Y)
                    {
                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "Camp at (2, 3)\nSteps to the well: 7",
                MustContain = ["public static implicit operator GridPos((int X, int Y) pair)"],
                Hint = "The source type can be a tuple type. The body is new(pair.X, pair.Y). Every pair of ints makes a valid position, so implicit is right.",
                Solution = """
                    GridPos camp = (2, 3);
                    Console.WriteLine($"Camp at {camp}");
                    Console.WriteLine($"Steps to the well: {Distance(camp, (5, 7))}");

                    static int Distance(GridPos from, GridPos to) => Math.Abs(to.X - from.X) + Math.Abs(to.Y - from.Y);

                    readonly record struct GridPos(int X, int Y)
                    {
                        public static implicit operator GridPos((int X, int Y) pair) => new(pair.X, pair.Y);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A stack with limits",
                Prompt = """
                    A stack of potions holds 1 to 20. Its constructor is private, so conversions are the only way in and out. Add:

                    - `public static explicit operator PotionStack(int count)`, which throws `new ArgumentOutOfRangeException(nameof(count), "A stack holds 1 to 20 potions.")` when `count` is outside 1 to 20, and otherwise returns `new PotionStack(count)`.
                    - `public static implicit operator int(PotionStack stack)`, returning the count.

                    It should print `Potions: 17`.
                    """,
                StarterCode = """
                    PotionStack small = (PotionStack)5;
                    PotionStack large = (PotionStack)12;
                    int total = small + large;
                    Console.WriteLine($"Potions: {total}");

                    readonly struct PotionStack
                    {
                        private PotionStack(int count) => Count = count;

                        public int Count { get; }
                    }
                    """,
                ExpectedOutput = "Potions: 17",
                MustContain = ["public static explicit operator PotionStack(int count)", "public static implicit operator int(PotionStack stack)", "throw new ArgumentOutOfRangeException"],
                Hint = "The explicit operator is a block: an if that throws, then the return. Inside the struct, the private constructor is allowed.",
                Solution = """
                    PotionStack small = (PotionStack)5;
                    PotionStack large = (PotionStack)12;
                    int total = small + large;
                    Console.WriteLine($"Potions: {total}");

                    readonly struct PotionStack
                    {
                        private PotionStack(int count) => Count = count;

                        public int Count { get; }

                        public static explicit operator PotionStack(int count)
                        {
                            if (count < 1 || count > 20)
                            {
                                throw new ArgumentOutOfRangeException(nameof(count), "A stack holds 1 to 20 potions.");
                            }
                            return new PotionStack(count);
                        }

                        public static implicit operator int(PotionStack stack) => stack.Count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The shop till",
                Prompt = """
                    Prices come in `Gold` or `Silver`, and the till adds them up as `Coins`, which counts everything in silver. Give `Coins`:

                    - An implicit conversion from `Gold`, and one from `Silver`: neither loses anything.
                    - An explicit conversion to `Gold`, keeping only whole gold pieces.
                    - `+` and `-` for two `Coins`.

                    Then `basket += new Gold(2);` works, because the `Gold` turns into `Coins` for your `+`. It should print:

                    ```
                    Basket: 4g 75s
                    Paid in whole gold: 4 gold
                    Still owed: 0g 75s
                    ```
                    """,
                StarterCode = """
                    Coins basket = new(0);
                    basket += new Gold(2);
                    basket += new Silver(175);
                    basket += new Gold(1);
                    Console.WriteLine($"Basket: {basket}");

                    Gold paid = (Gold)basket;
                    Console.WriteLine($"Paid in whole gold: {paid}");
                    Console.WriteLine($"Still owed: {basket - paid}");

                    readonly record struct Gold(int Amount)
                    {
                        public override string ToString() => $"{Amount} gold";
                    }

                    readonly record struct Silver(int Amount)
                    {
                        public override string ToString() => $"{Amount} silver";
                    }

                    readonly record struct Coins(int TotalSilver)
                    {
                        public override string ToString() => $"{TotalSilver / 100}g {TotalSilver % 100}s";
                    }
                    """,
                ExpectedOutput = "Basket: 4g 75s\nPaid in whole gold: 4 gold\nStill owed: 0g 75s",
                MustContain = ["implicit operator Coins(Gold gold)", "implicit operator Coins(Silver silver)", "explicit operator Gold(Coins coins)", "operator +(Coins left, Coins right)", "operator -(Coins left, Coins right)"],
                MustNotContain = ["475", "4g 75s"],
                Hint = "Operators are found on the operands' types, so basket + gold looks in Coins and Gold, finds Coins's +, and converts the Gold to fit. 200 + 175 + 100 is 475 silver.",
                Solution = """
                    Coins basket = new(0);
                    basket += new Gold(2);
                    basket += new Silver(175);
                    basket += new Gold(1);
                    Console.WriteLine($"Basket: {basket}");

                    Gold paid = (Gold)basket;
                    Console.WriteLine($"Paid in whole gold: {paid}");
                    Console.WriteLine($"Still owed: {basket - paid}");

                    readonly record struct Gold(int Amount)
                    {
                        public override string ToString() => $"{Amount} gold";
                    }

                    readonly record struct Silver(int Amount)
                    {
                        public override string ToString() => $"{Amount} silver";
                    }

                    readonly record struct Coins(int TotalSilver)
                    {
                        public static implicit operator Coins(Gold gold) => new(gold.Amount * 100);

                        public static implicit operator Coins(Silver silver) => new(silver.Amount);

                        public static explicit operator Gold(Coins coins) => new(coins.TotalSilver / 100);

                        public static Coins operator +(Coins left, Coins right) => new(left.TotalSilver + right.TotalSilver);

                        public static Coins operator -(Coins left, Coins right) => new(left.TotalSilver - right.TotalSilver);

                        public override string ToString() => $"{TotalSilver / 100}g {TotalSilver % 100}s";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.2.d1",
                Prompt = "This should print `640 silver cashes in as 6 gold`. The compiler says **CS0266**: Cannot implicitly convert type 'Silver' to 'Gold'. An explicit conversion exists (are you missing a cast?).",
                BrokenCode = """
                    Silver takings = new(640);
                    Gold bars = takings;
                    Console.WriteLine($"{takings} cashes in as {bars}");

                    readonly record struct Gold(int Amount)
                    {
                        public override string ToString() => $"{Amount} gold";
                    }

                    readonly record struct Silver(int Amount)
                    {
                        public static explicit operator Gold(Silver silver) => new(silver.Amount / 100);

                        public override string ToString() => $"{Amount} silver";
                    }
                    """,
                ExpectedOutput = "640 silver cashes in as 6 gold",
                Hint = "The conversion exists, and it's explicit on purpose: 40 silver are lost. Say so where it happens.",
                Solution = """
                    Silver takings = new(640);
                    Gold bars = (Gold)takings;
                    Console.WriteLine($"{takings} cashes in as {bars}");

                    readonly record struct Gold(int Amount)
                    {
                        public override string ToString() => $"{Amount} gold";
                    }

                    readonly record struct Silver(int Amount)
                    {
                        public static explicit operator Gold(Silver silver) => new(silver.Amount / 100);

                        public override string ToString() => $"{Amount} silver";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.11.2.d2",
                Prompt = "This should print `Purse: 400 silver`. The compiler says **CS0557**: Duplicate user-defined conversion in type 'Gold'.",
                BrokenCode = """
                    Gold reward = new(4);
                    Silver purse = reward;
                    Console.WriteLine($"Purse: {purse}");

                    readonly record struct Gold(int Amount)
                    {
                        public static implicit operator Silver(Gold gold) => new(gold.Amount * 100);

                        public static explicit operator Silver(Gold gold) => new(gold.Amount * 100);
                    }

                    readonly record struct Silver(int Amount)
                    {
                        public override string ToString() => $"{Amount} silver";
                    }
                    """,
                ExpectedOutput = "Purse: 400 silver",
                Hint = "Implicit and explicit aren't part of a conversion's signature, so these two are the same conversion. Gold into silver loses nothing: keep the one that fits.",
                Solution = """
                    Gold reward = new(4);
                    Silver purse = reward;
                    Console.WriteLine($"Purse: {purse}");

                    readonly record struct Gold(int Amount)
                    {
                        public static implicit operator Silver(Gold gold) => new(gold.Amount * 100);
                    }

                    readonly record struct Silver(int Amount)
                    {
                        public override string ToString() => $"{Amount} silver";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When should a conversion be implicit?",
                null,
                ["When it always works and loses nothing", "Whenever it's used often", "When it might throw, so callers don't need a cast", "Never: conversions should always be explicit"],
                0,
                "An implicit conversion runs where nobody sees it, so it must be safe. Anything that can lose information or fail should make the caller write a cast."),
            new QuizQuestion(
                "Which declaration lets a `Gold` become a `Silver` without a cast?",
                null,
                ["public static implicit operator Silver(Gold gold)", "public static implicit operator Gold(Silver silver)", "public implicit Silver ToSilver()", "public static Silver operator implicit(Gold gold)"],
                0,
                "A conversion operator is named after its target type, and its one parameter is the source."),
            new QuizQuestion(
                "`Gold` converts implicitly to `Silver`. What is `new Gold(3) is Silver`?",
                null,
                ["false: is ignores user-defined conversions", "true, because the conversion exists", "Error CS0029", "It converts the value and returns the Silver"],
                0,
                "is, as and patterns ask what a value really is. A Gold can be converted to a Silver, but it isn't one."),
            new QuizQuestion(
                "`Level` converts implicitly to `int`. Does `long total = level;` compile?",
                null,
                ["Yes: Level to int is yours, then int to long is built in", "No: there's no conversion to long", "Only with a cast", "No: two conversions can never be combined"],
                0,
                "The compiler can add a built-in conversion before or after one of yours. It never chains two of yours."),
            new QuizQuestion(
                "What does **CS0266** tell you?",
                null,
                ["An explicit conversion exists, so write a cast", "No conversion exists at all", "The conversion was declared twice", "The conversion must be public"],
                0,
                "CS0266 means the compiler found a conversion, but it's explicit. CS0029 is the one for no conversion at all."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.2.c1", "Implicit or explicit conversion?", "Implicit runs without a cast, so it must always work and lose nothing. Explicit needs a cast, for conversions that can lose information or fail."),
            new RecapCard("2.11.2.c2", "How do you declare a conversion operator?", "public static implicit (or explicit) operator Target(Source value). One of the two types must be the one you're writing in (CS0556)."),
            new RecapCard("2.11.2.c3", "Do is and as use your conversions?", "No. They check what a value really is, and ignore user-defined conversions."),
            new RecapCard("2.11.2.c4", "How many of your conversions can the compiler chain?", "One. It can add built-in conversions before and after it, but never two of yours in a row."),
        ],
    };

    private static LessonContent Indexers() => new()
    {
        LessonId = "2.11.3",
        Concept = """
            Arrays have square brackets: `slots[2]` reads the third slot. An **indexer** gives your own types the same brackets, so a bag, a party or a map can be read like an array:

            ```
            bag[2] = "Healing potion";
            var healer = party["Isolde"];
            char tile = map[3, 4];
            ```

            Think of the pigeonholes behind an innkeeper's desk. You ask for number 4, and the innkeeper hands you what's in it. You never see whether the post is kept in a ledger, a box or a drawer. An indexer is the innkeeper: callers ask by number or name, and the class decides how things are stored.

            **Declaring one.** An indexer looks like a property whose name is `this`, with parameters in square brackets:

            ```
            class Inventory
            {
                private readonly string[] _slots = ["Bread", "empty", "Rope"];

                public string this[int slot]
                {
                    get => _slots[slot];
                    set => _slots[slot] = value;
                }
            }
            ```

            `get` runs for `bag[1]`, and `set` runs for `bag[1] = "Lantern"`, with the new value in `value`, exactly like a property setter (lesson 2.2.2). Then `bag[1] += "!"` works too: it reads with `get`, then writes with `set`.

            **The rules.**

            - It needs at least one parameter, of any type: `int` for positions, `string` for names, an enum for stats.
            - Several parameters work too: `this[int row, int column]`, used as `map[3, 4]`.
            - Indexers can be overloaded by their parameter types, like methods (lesson 1.13.2): `this[int position]` and `this[string name]` can sit side by side.
            - Leave out `set` for a read-only indexer. A get-only one can be expression-bodied: `public Companion this[int position] => _members[position];`.
            - Indexers are always instance members, never static (**CS0106**).

            **`^` for free.** Lesson 1.15.2 used `^1` on arrays. Your type gets it too, as long as it has an `int` indexer and a `Count` or `Length` property: the compiler turns `party[^1]` into `party[party.Count - 1]`.

            **What it's for.** Use an indexer when a type really is a collection of things, and looking one up is quick. If finding an item is slow, or has side effects, a method with a name says more (lesson 2.11.6).

            **Errors to know:**

            - **CS0021**: Cannot apply indexing with [] to an expression of type 'Inventory'. The type has no indexer.
            - **CS0200**: Property or indexer 'Party.this[int]' cannot be assigned to -- it is read only. There's no `set`.
            - **CS0106**: The modifier 'static' is not valid for this item. An indexer can't be static.
            """,
        UnderTheHood = """
            **An indexer is a property with parameters.** The compiler gives it the name `Item`, and its accessors become methods called `get_Item` and `set_Item`. `bag[2]` compiles to `bag.get_Item(2)`, and `bag[2] = "Rope"` to `bag.set_Item(2, "Rope")`, with the value as the last argument. Because the name is taken, a class with an indexer can't also have a member called `Item`.

            **The name others see.** The compiler also marks the class with a `[DefaultMember("Item")]` attribute, which tells other .NET languages and reflection which property the brackets mean. The `[IndexerName("Slot")]` attribute, from `System.Runtime.CompilerServices`, changes `Item` to another name. `string` does this: its indexer is called `Chars`, which is what other languages see when they read `name[0]`.

            **Arrays are different.** An array's brackets aren't an indexer at all: the compiler turns them into special IL instructions for reading and writing elements. That's why arrays are a little faster, and why an array element can be passed with `ref` (lesson 1.13.3) while an ordinary indexer's result can't (**CS0206**): an indexer is a method call that hands back a value, not a variable you could change in place. Indexers that return by `ref`, like `Span<T>`'s, are the exception.

            **How `^1` works on your type.** When the compiler sees `party[^1]` and `Party` has no indexer that takes an `Index`, it looks for a `Count` or `Length` property and an `int` indexer. If both are there, it evaluates `party` once and rewrites the access to `party[party.Count - 1]`. Ranges, such as `party[1..3]`, also need a `Slice(int start, int length)` method.

            **Indexers in .NET.** `List<T>` (unit 3.1) has `this[int index]`, `Dictionary<TKey, TValue>` (unit 3.2) has `this[TKey key]`, and `string` has its read-only `this[int index]`. Once you can write indexers, those types hold no mystery.
            """,
        Examples =
        [
            new WorkedExample(
                "A bag with slots",
                """
                var bag = new Inventory(4);
                bag[0] = "Rope";
                bag[2] = "Healing potion";

                for (int slot = 0; slot < bag.Size; slot++)
                {
                    Console.WriteLine($"Slot {slot}: {bag[slot]}");
                }

                class Inventory
                {
                    private readonly string[] _slots;

                    public Inventory(int size)
                    {
                        _slots = new string[size];
                        for (int i = 0; i < size; i++)
                        {
                            _slots[i] = "empty";
                        }
                    }

                    public int Size => _slots.Length;

                    public string this[int slot]
                    {
                        get => _slots[slot];
                        set => _slots[slot] = value;
                    }
                }
                """,
                """
                It prints:

                ```
                Slot 0: Rope
                Slot 1: empty
                Slot 2: Healing potion
                Slot 3: empty
                ```

                - `bag[0] = "Rope"` runs the `set` accessor with `slot` as 0 and `value` as "Rope".
                - `bag[slot]` in the loop runs `get`.
                - The array is private. Callers only see slots, so the class could switch to another way of storing them without breaking any of them.

                Try `bag[4] = "Torch";`. The array has no slot 4, so the program stops with an `IndexOutOfRangeException`, thrown from inside your indexer.
                """),
            new WorkedExample(
                "Two ways to find a companion",
                """
                var party = new Party([new Companion("Ayla", "Ranger"), new Companion("Bram", "Guardian"), new Companion("Isolde", "Cleric")]);

                Console.WriteLine(party[0]);
                Console.WriteLine(party["Isolde"]);
                Console.WriteLine($"Last in line: {party[^1].Name}");

                record Companion(string Name, string Role);

                class Party(Companion[] members)
                {
                    public int Count => members.Length;

                    public Companion this[int position] => members[position];

                    public Companion this[string name]
                    {
                        get
                        {
                            foreach (var member in members)
                            {
                                if (member.Name == name)
                                {
                                    return member;
                                }
                            }
                            throw new ArgumentException($"No companion called {name}.", nameof(name));
                        }
                    }
                }
                """,
                """
                It prints:

                ```
                Companion { Name = Ayla, Role = Ranger }
                Companion { Name = Isolde, Role = Cleric }
                Last in line: Isolde
                ```

                - Two indexers, overloaded by parameter type. `party[0]` picks the `int` one, and `party["Isolde"]` the `string` one.
                - Both are read-only. The first is expression-bodied; the second needs a loop, so it has a full `get` block.
                - `party[^1]` works because `Party` has a `Count` and an `int` indexer. The compiler rewrites it to `party[party.Count - 1]`.

                Try `party["Corwin"]`. There's no such companion, so the indexer throws an `ArgumentException` with a message that says so.
                """),
            new WorkedExample(
                "A map with two indexes",
                """
                var map = new DungeonMap(
                [
                    "#######",
                    "#..$..#",
                    "#.###.#",
                    "#@....#",
                    "#######",
                ]);

                Console.WriteLine($"Treasure: {map[1, 3]}");
                Console.WriteLine($"Hero: {map[3, 1]}");
                Console.WriteLine($"Is 2, 2 a wall? {map[2, 2] == '#'}");

                class DungeonMap(string[] rows)
                {
                    public char this[int row, int column] => rows[row][column];
                }
                """,
                """
                It prints:

                ```
                Treasure: $
                Hero: @
                Is 2, 2 a wall? True
                ```

                - `this[int row, int column]` takes two parameters, so callers write `map[1, 3]`, just like a multidimensional array (lesson 1.15.3).
                - Inside, `rows[row]` is a string and `[column]` uses `string`'s own indexer to pick one character.

                Try making the indexer return `'#'` when `row` or `column` is off the map, so the edge of the world is always a wall.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var bag = new Inventory();
                bag[1] = "Lantern";
                Console.WriteLine(bag[1] + ", " + bag[0]);

                class Inventory
                {
                    private readonly string[] _slots = ["Rope", "Torch", "Map"];

                    public string this[int slot]
                    {
                        get => _slots[slot];
                        set => _slots[slot] = value;
                    }
                }
                """,
                "What does this print?",
                ["Lantern, Rope", "Torch, Rope", "Lantern, Torch", "Error CS0021"],
                0,
                "The set replaces slot 1, the Torch, with the Lantern. Slot 0 is still the Rope."),
            new PredictQuestion(
                """
                var party = new Party();
                party[0] = "Bram";

                class Party
                {
                    private readonly string[] _names = ["Ayla", "Isolde"];

                    public string this[int position] => _names[position];
                }
                """,
                "What does the compiler say?",
                ["Error CS0200: the indexer is read only", "Nothing: Ayla is replaced by Bram", "Error CS0021", "It compiles, then throws IndexOutOfRangeException"],
                0,
                "An expression-bodied indexer has only a get accessor, so it can't be assigned to."),
            new PredictQuestion(
                """
                var road = new Road();
                Console.WriteLine(road[^1]);

                class Road
                {
                    private readonly string[] _stops = ["Emberwick", "Ashford", "Greywater"];

                    public int Count => _stops.Length;

                    public string this[int index] => _stops[index];
                }
                """,
                "What does this print?",
                ["Greywater", "Emberwick", "An error: ^ only works on arrays", "Ashford"],
                0,
                "Road has a Count and an int indexer, so road[^1] becomes road[road.Count - 1], which is road[2]."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Brackets for the bag",
                Prompt = "`bag[1] = \"Lantern\"` is error **CS0021**: `Inventory` has no indexer. Add `public string this[int slot]` with a `get` that reads `_slots[slot]` and a `set` that stores `value` there. It should print `Bread, Lantern, Waterskin, Rope`.",
                StarterCode = """
                    var bag = new Inventory();
                    bag[1] = "Lantern";
                    bag[3] = "Rope";
                    Console.WriteLine($"{bag[0]}, {bag[1]}, {bag[2]}, {bag[3]}");

                    class Inventory
                    {
                        private readonly string[] _slots = ["Bread", "empty", "Waterskin", "empty"];
                    }
                    """,
                ExpectedOutput = "Bread, Lantern, Waterskin, Rope",
                MustContain = ["public string this[int slot]"],
                Hint = "It's shaped like a property: public string this[int slot] { get => ...; set => ...; }. In set, the new item is called value.",
                Solution = """
                    var bag = new Inventory();
                    bag[1] = "Lantern";
                    bag[3] = "Rope";
                    Console.WriteLine($"{bag[0]}, {bag[1]}, {bag[2]}, {bag[3]}");

                    class Inventory
                    {
                        private readonly string[] _slots = ["Bread", "empty", "Waterskin", "empty"];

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
                Id = "2.11.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A read-only roll call",
                Prompt = """
                    Nobody should swap companions by writing `party[0] = ...`, so `Party` needs a read-only indexer. Add an expression-bodied one, `public string this[int position] => ...`, returning the name at that position. It should print:

                    ```
                    1. Ayla
                    2. Bram
                    3. Isolde
                    ```
                    """,
                StarterCode = """
                    var party = new Party();
                    for (int i = 0; i < party.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {party[i]}");
                    }

                    class Party
                    {
                        private readonly string[] _names = ["Ayla", "Bram", "Isolde"];

                        public int Count => _names.Length;
                    }
                    """,
                ExpectedOutput = "1. Ayla\n2. Bram\n3. Isolde",
                MustContain = ["public string this[int position] =>"],
                Hint = "An expression-bodied indexer is a get-only one: this[int position] => _names[position];",
                Solution = """
                    var party = new Party();
                    for (int i = 0; i < party.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {party[i]}");
                    }

                    class Party
                    {
                        private readonly string[] _names = ["Ayla", "Bram", "Isolde"];

                        public int Count => _names.Length;

                        public string this[int position] => _names[position];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Stats by name",
                Prompt = "A stat sheet stores five stats in an array, in the order of the `Stat` enum. Add `public int this[Stat stat]` with a `get` and a `set`, using `(int)stat` as the array index (lesson 1.16.3). It should print `Might 16, Finesse 0, Vigour 11`.",
                StarterCode = """
                    var sheet = new StatSheet();
                    sheet[Stat.Might] = 14;
                    sheet[Stat.Vigour] = 11;
                    sheet[Stat.Might] += 2;
                    Console.WriteLine($"Might {sheet[Stat.Might]}, Finesse {sheet[Stat.Finesse]}, Vigour {sheet[Stat.Vigour]}");

                    enum Stat { Might, Finesse, Lore, Will, Vigour }

                    class StatSheet
                    {
                        private readonly int[] _values = new int[5];
                    }
                    """,
                ExpectedOutput = "Might 16, Finesse 0, Vigour 11",
                MustContain = ["public int this[Stat stat]"],
                Hint = "Stat.Might is 0 and Stat.Vigour is 4 underneath. get => _values[(int)stat]; and the set stores value at the same place. += uses both.",
                Solution = """
                    var sheet = new StatSheet();
                    sheet[Stat.Might] = 14;
                    sheet[Stat.Vigour] = 11;
                    sheet[Stat.Might] += 2;
                    Console.WriteLine($"Might {sheet[Stat.Might]}, Finesse {sheet[Stat.Finesse]}, Vigour {sheet[Stat.Vigour]}");

                    enum Stat { Might, Finesse, Lore, Will, Vigour }

                    class StatSheet
                    {
                        private readonly int[] _values = new int[5];

                        public int this[Stat stat]
                        {
                            get => _values[(int)stat];
                            set => _values[(int)stat] = value;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.3.e4",
                Tier = ExerciseTier.Stretch,
                Title = "The edge of the world",
                Prompt = """
                    Add a read-only indexer `public char this[int row, int column]` to `DungeonMap`. Inside the map, it returns the character at that row and column. Anywhere outside, including negative numbers, it returns `'#'`, so the edge of the world is always wall. It should print:

                    ```
                    Treasure: $
                    Hero: @
                    Above the map: #
                    Past the east wall: #
                    ```
                    """,
                StarterCode = """
                    var map = new DungeonMap(
                    [
                        "#######",
                        "#..$..#",
                        "#@....#",
                        "#######",
                    ]);

                    Console.WriteLine($"Treasure: {map[1, 3]}");
                    Console.WriteLine($"Hero: {map[2, 1]}");
                    Console.WriteLine($"Above the map: {map[-1, 2]}");
                    Console.WriteLine($"Past the east wall: {map[2, 12]}");

                    class DungeonMap(string[] rows)
                    {
                    }
                    """,
                ExpectedOutput = "Treasure: $\nHero: @\nAbove the map: #\nPast the east wall: #",
                MustContain = ["public char this[int row, int column]"],
                Hint = "Check the row first: row < 0 || row >= rows.Length. Only then is rows[row] safe to read, and you can check column against rows[row].Length.",
                Solution = """
                    var map = new DungeonMap(
                    [
                        "#######",
                        "#..$..#",
                        "#@....#",
                        "#######",
                    ]);

                    Console.WriteLine($"Treasure: {map[1, 3]}");
                    Console.WriteLine($"Hero: {map[2, 1]}");
                    Console.WriteLine($"Above the map: {map[-1, 2]}");
                    Console.WriteLine($"Past the east wall: {map[2, 12]}");

                    class DungeonMap(string[] rows)
                    {
                        public char this[int row, int column]
                        {
                            get
                            {
                                if (row < 0 || row >= rows.Length || column < 0 || column >= rows[row].Length)
                                {
                                    return '#';
                                }
                                return rows[row][column];
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Find by name",
                Prompt = """
                    `Party` can find a companion by position. Overload the indexer with `public Companion this[string name]`, which returns the companion with that name, or throws `new ArgumentException($"No companion called {name}.", nameof(name))` when there isn't one. It should print:

                    ```
                    Bram is our Guardian
                    First in line: Ayla
                    ```
                    """,
                StarterCode = """
                    var party = new Party([new Companion("Ayla", "Ranger"), new Companion("Bram", "Guardian")]);
                    Console.WriteLine($"Bram is our {party["Bram"].Role}");
                    Console.WriteLine($"First in line: {party[0].Name}");

                    record Companion(string Name, string Role);

                    class Party(Companion[] members)
                    {
                        public Companion this[int position] => members[position];
                    }
                    """,
                ExpectedOutput = "Bram is our Guardian\nFirst in line: Ayla",
                MustContain = ["public Companion this[string name]"],
                Hint = "Give the new indexer a full get block: a foreach over members that returns the first one whose Name matches, then the throw after the loop.",
                Solution = """
                    var party = new Party([new Companion("Ayla", "Ranger"), new Companion("Bram", "Guardian")]);
                    Console.WriteLine($"Bram is our {party["Bram"].Role}");
                    Console.WriteLine($"First in line: {party[0].Name}");

                    record Companion(string Name, string Role);

                    class Party(Companion[] members)
                    {
                        public Companion this[int position] => members[position];

                        public Companion this[string name]
                        {
                            get
                            {
                                foreach (var member in members)
                                {
                                    if (member.Name == name)
                                    {
                                        return member;
                                    }
                                }
                                throw new ArgumentException($"No companion called {name}.", nameof(name));
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From the end of the road",
                Prompt = """
                    `road[^1]` doesn't compile: `Road` has an `int` indexer, but the compiler has no way to know how long the road is. Add a `public int Count` property that returns the number of stops, and `^` starts working. It should print:

                    ```
                    Last stop: Greywater
                    One before: Ashford
                    ```
                    """,
                StarterCode = """
                    var road = new Road();
                    Console.WriteLine($"Last stop: {road[^1]}");
                    Console.WriteLine($"One before: {road[^2]}");

                    class Road
                    {
                        private readonly string[] _stops = ["Emberwick", "Ashford", "Greywater"];

                        public string this[int index] => _stops[index];
                    }
                    """,
                ExpectedOutput = "Last stop: Greywater\nOne before: Ashford",
                MustContain = ["public int Count"],
                Hint = "public int Count => _stops.Length; is enough. The compiler then rewrites road[^2] as road[road.Count - 2].",
                Solution = """
                    var road = new Road();
                    Console.WriteLine($"Last stop: {road[^1]}");
                    Console.WriteLine($"One before: {road[^2]}");

                    class Road
                    {
                        private readonly string[] _stops = ["Emberwick", "Ashford", "Greywater"];

                        public int Count => _stops.Length;

                        public string this[int index] => _stops[index];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Slots counted from 1",
                Prompt = """
                    On screen, hotbar slots are numbered 1 to 3, so the program asks for `hotbar[1]` to mean the first slot. Write the indexer `public string this[int key]`, with a `get` and a `set` that both use `key - 1` as the array index. It should print:

                    ```
                    1: Fire bolt
                    2: empty
                    3: Healing potion
                    ```
                    """,
                StarterCode = """
                    var hotbar = new Hotbar();
                    hotbar[1] = "Fire bolt";
                    hotbar[3] = "Healing potion";

                    for (int key = 1; key <= 3; key++)
                    {
                        Console.WriteLine($"{key}: {hotbar[key]}");
                    }

                    class Hotbar
                    {
                        private readonly string[] _slots = ["empty", "empty", "empty"];
                    }
                    """,
                ExpectedOutput = "1: Fire bolt\n2: empty\n3: Healing potion",
                MustContain = ["public string this[int key]", "key - 1"],
                Hint = "The indexer translates from what callers see to how the array is stored: key 1 is _slots[0].",
                Solution = """
                    var hotbar = new Hotbar();
                    hotbar[1] = "Fire bolt";
                    hotbar[3] = "Healing potion";

                    for (int key = 1; key <= 3; key++)
                    {
                        Console.WriteLine($"{key}: {hotbar[key]}");
                    }

                    class Hotbar
                    {
                        private readonly string[] _slots = ["empty", "empty", "empty"];

                        public string this[int key]
                        {
                            get => _slots[key - 1];
                            set => _slots[key - 1] = value;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A bag that counts",
                Prompt = """
                    A `Bag` keeps item names and counts in two arrays, one slot per kind of item. Write `public int this[string item]`:

                    - `get` returns the item's count, or 0 when it isn't in the bag.
                    - `set` stores the count. A new item takes the next free slot and adds 1 to `Used`. If there's no free slot, throw `new InvalidOperationException("The bag is full.")`.

                    A private method that returns an item's slot, or -1 when it's missing, keeps both accessors short. It should print:

                    ```
                    Arrows: 15
                    Potions: 2
                    Torches: 3
                    Rope: 0
                    Slots used: 3 of 4
                    ```
                    """,
                StarterCode = """
                    var bag = new Bag(4);
                    bag["Arrow"] = 20;
                    bag["Healing potion"] = 2;
                    bag["Arrow"] -= 5;
                    bag["Torch"] += 3;

                    Console.WriteLine($"Arrows: {bag["Arrow"]}");
                    Console.WriteLine($"Potions: {bag["Healing potion"]}");
                    Console.WriteLine($"Torches: {bag["Torch"]}");
                    Console.WriteLine($"Rope: {bag["Rope"]}");
                    Console.WriteLine($"Slots used: {bag.Used} of {bag.Size}");

                    class Bag(int size)
                    {
                        private readonly string[] _names = new string[size];
                        private readonly int[] _counts = new int[size];

                        public int Size => _names.Length;

                        public int Used { get; private set; }
                    }
                    """,
                ExpectedOutput = "Arrows: 15\nPotions: 2\nTorches: 3\nRope: 0\nSlots used: 3 of 4",
                MustContain = ["public int this[string item]"],
                Hint = "bag[\"Torch\"] += 3 reads first (0, since there are no torches yet), then sets 3, which adds the torch. Only search the slots below Used: the rest are empty.",
                Solution = """
                    var bag = new Bag(4);
                    bag["Arrow"] = 20;
                    bag["Healing potion"] = 2;
                    bag["Arrow"] -= 5;
                    bag["Torch"] += 3;

                    Console.WriteLine($"Arrows: {bag["Arrow"]}");
                    Console.WriteLine($"Potions: {bag["Healing potion"]}");
                    Console.WriteLine($"Torches: {bag["Torch"]}");
                    Console.WriteLine($"Rope: {bag["Rope"]}");
                    Console.WriteLine($"Slots used: {bag.Used} of {bag.Size}");

                    class Bag(int size)
                    {
                        private readonly string[] _names = new string[size];
                        private readonly int[] _counts = new int[size];

                        public int Size => _names.Length;

                        public int Used { get; private set; }

                        public int this[string item]
                        {
                            get
                            {
                                int slot = SlotOf(item);
                                return slot == -1 ? 0 : _counts[slot];
                            }
                            set
                            {
                                int slot = SlotOf(item);
                                if (slot == -1)
                                {
                                    if (Used == Size)
                                    {
                                        throw new InvalidOperationException("The bag is full.");
                                    }
                                    slot = Used;
                                    _names[slot] = item;
                                    Used++;
                                }
                                _counts[slot] = value;
                            }
                        }

                        private int SlotOf(string item)
                        {
                            for (int slot = 0; slot < Used; slot++)
                            {
                                if (_names[slot] == item)
                                {
                                    return slot;
                                }
                            }
                            return -1;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.3.d1",
                Prompt = "This should print `Slot 2: Ember blade`. The compiler says **CS0200**: Property or indexer 'Armoury.this[int]' cannot be assigned to -- it is read only.",
                BrokenCode = """
                    var armoury = new Armoury();
                    armoury[2] = "Ember blade";
                    Console.WriteLine($"Slot 2: {armoury[2]}");

                    class Armoury
                    {
                        private readonly string[] _racks = ["Spear", "Shield", "empty"];

                        public string this[int rack] => _racks[rack];
                    }
                    """,
                ExpectedOutput = "Slot 2: Ember blade",
                Hint = "An expression-bodied indexer only has a get. Write it out in full, with a get and a set.",
                Solution = """
                    var armoury = new Armoury();
                    armoury[2] = "Ember blade";
                    Console.WriteLine($"Slot 2: {armoury[2]}");

                    class Armoury
                    {
                        private readonly string[] _racks = ["Spear", "Shield", "empty"];

                        public string this[int rack]
                        {
                            get => _racks[rack];
                            set => _racks[rack] = value;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.11.3.d2",
                Prompt = "Seats at the camp table are numbered from 1, so this should print `Seat 1: Ayla` and `Seat 3: Isolde`. It prints `Seat 1: Bram`, then stops with **System.IndexOutOfRangeException: Index was outside the bounds of the array.**",
                BrokenCode = """
                    var table = new CampTable();
                    Console.WriteLine($"Seat 1: {table[1]}");
                    Console.WriteLine($"Seat 3: {table[3]}");

                    class CampTable
                    {
                        private readonly string[] _seats = ["Ayla", "Bram", "Isolde"];

                        public string this[int seat] => _seats[seat];
                    }
                    """,
                ExpectedOutput = "Seat 1: Ayla\nSeat 3: Isolde",
                Hint = "Callers count from 1, but the array counts from 0. The indexer is the one place to translate.",
                Solution = """
                    var table = new CampTable();
                    Console.WriteLine($"Seat 1: {table[1]}");
                    Console.WriteLine($"Seat 3: {table[3]}");

                    class CampTable
                    {
                        private readonly string[] _seats = ["Ayla", "Bram", "Isolde"];

                        public string this[int seat] => _seats[seat - 1];
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How is an indexer declared?",
                null,
                ["public string this[int slot] { get ... set ... }", "public string Item[int slot] { get ... set ... }", "public string operator [](int slot)", "public static string this[int slot] { get ... set ... }"],
                0,
                "An indexer is named this, with its parameters in square brackets, and accessors like a property. It can't be static."),
            new QuizQuestion(
                "What does **CS0021** mean?",
                null,
                ["The type has no indexer, so [] can't be used on it", "The index is outside the array", "The indexer is read only", "The index must be an int"],
                0,
                "CS0021 is the compiler saying there's nothing to call for the square brackets. Running off the end of an array is an exception while the program runs."),
            new QuizQuestion(
                "`Party` has `this[int position]` and `this[string name]`. What does `party[\"Bram\"]` call?",
                null,
                ["The string indexer", "The int indexer, after converting \"Bram\"", "Both, one after the other", "Neither: a type can only have one indexer"],
                0,
                "Indexers are overloaded by parameter type, like methods, and the compiler picks the one that matches the argument."),
            new QuizQuestion(
                "What does your type need, besides an `int` indexer, for `party[^1]` to work?",
                null,
                ["A Count or Length property", "A Last method", "Nothing more", "An implicit conversion from Index"],
                0,
                "With a Count or Length, the compiler rewrites party[^1] to party[party.Count - 1]."),
            new QuizQuestion(
                "What is an indexer under the hood?",
                null,
                ["A property called Item, with parameters, and get_Item and set_Item methods", "A public array field", "An operator called op_Index", "A method called Index"],
                0,
                "The compiler names it Item, and bag[2] becomes a call to get_Item(2)."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.3.c1", "What is an indexer?", "A property with parameters, used with square brackets: bag[2]. Declare it as public Type this[parameters] { get; set; }."),
            new RecapCard("2.11.3.c2", "Can a type have several indexers?", "Yes, overloaded by parameter types, like methods: this[int position] and this[string name]. They can take several parameters too: this[int row, int column]."),
            new RecapCard("2.11.3.c3", "How do you get ^1 on your own type?", "Give it an int indexer and a Count or Length property. The compiler rewrites party[^1] to party[party.Count - 1]."),
            new RecapCard("2.11.3.c4", "What does CS0200 mean on an indexer?", "It's read only: it has no set accessor, so it can't be assigned to."),
        ],
    };

    private static LessonContent ExtensionIndexers() => new()
    {
        LessonId = "2.11.4",
        Concept = """
            Lesson 2.11.3 put indexers on your own types. Sometimes the type isn't yours to change: it comes from .NET, from a library, or from a part of the game where it's shared by everything and you'd rather not touch it. **Extension indexers**, new in C# 15, add square brackets to a type from the outside.

            Think of a borrowed spellbook. You can't rewrite its pages, but you can stick tabs on the edge, labelled Fire, Frost and Storm, so it falls open at the right place. The book is unchanged, and the tabs are yours.

            **Extension blocks.** An extension indexer lives in an **extension block**, inside a static class (lesson 2.5.2):

            ```
            static class StatsIndexing
            {
                extension(Stats stats)
                {
                    public int this[Stat stat] => stat switch
                    {
                        Stat.Might => stats.Might,
                        Stat.Finesse => stats.Finesse,
                        Stat.Vigour => stats.Vigour,
                        _ => throw new ArgumentOutOfRangeException(nameof(stat)),
                    };
                }
            }
            ```

            - `extension(Stats stats)` names the type being extended, called the **receiver**, and gives it a name, `stats`, to use inside.
            - Inside, members are declared as if they were in `Stats` itself, but they reach the value through its name: `stats.Might`. Now any `Stats` value can be indexed: `ayla[Stat.Might]`.
            - The static class must be top-level (not inside another class) and not generic. With top-level statements, it goes after the statements, with your other types.

            Unit 2.12 covers extension blocks fully, with extension methods, properties and static members. This lesson only needs indexers.

            **The rules.**

            - An indexer is always an instance member, so its block must name the receiver: `extension(Stats stats)`, not `extension(Stats)`.
            - Extension indexers can have `get` and `set`, and several parameters, just like ordinary ones. A setter works through the receiver, so it suits classes, whose objects are shared by reference.
            - The extension is outside the type, so it can only use what the type makes accessible. A private field is **CS0122**, the same as anywhere else.
            - The type's own indexer always comes first. An extension can add brackets, but it can never replace or change ones the type already has.
            - Arrays have brackets built into the language, and `string` has its own indexer. Extension indexers are never used for either.
            - The static class has to be in scope: in the same namespace, or brought in with a `using` (lesson 1.18.5). In a one-file program, it always is.

            **When to use one.** Reach for an extension indexer when you can't, or shouldn't, change the type, and the brackets would read naturally. If the type is yours and looking things up is part of what it is, give it an ordinary indexer.

            **Errors to know:**

            - **CS0021**: Cannot apply indexing with [] to an expression of type 'Stats'. There's no indexer, and no extension indexer in scope.
            - **CS0122**: 'Hotbar._slots' is inaccessible due to its protection level. The extension tried to use a private member.
            """,
        UnderTheHood = """
            **Nothing is added to the type.** The compiler turns each accessor into an ordinary static method in your static class, with the receiver as its first parameter. `ayla[Stat.Might]` compiles to a call to that method, passing `ayla` and `Stat.Might`. `Stats` itself is untouched, which is why an extension can only see what `Stats` makes public, and why it can't store anything new inside a `Stats`.

            **Where the brackets come from.** For `x[...]`, the compiler tries these in order, and the first that fits wins:

            1. An indexer declared on the type of `x`.
            2. `^` and `..` support built from the type's own members: a `Count` or `Length`, an `int` indexer and, for ranges, `Slice` (lesson 2.11.3).
            3. An extension indexer.
            4. `^` and `..` support built from extension members.

            So an extension never takes over from the type's own indexer. It only fills a gap.

            **Chosen while compiling.** Like extension methods (lesson 2.12.1), extension indexers are found from the type the compiler sees. An `IEnumerable<string>` variable gets the extension written for `IEnumerable<string>`, even if the object inside is an array. But a variable declared as `object` gets nothing, whatever it holds.

            **A short history.** Extension methods arrived in C# 3, for LINQ. C# 14, with .NET 10, added extension blocks, with extension properties, static extension members and operators. C# 15, released with .NET 11 in November 2026, added indexers to the list. Sharpen's compiler speaks C# 15, so everything here runs on your phone.
            """,
        Examples =
        [
            new WorkedExample(
                "Stats by name",
                """
                var ayla = new Stats(14, 9, 11);
                Stat[] order = [Stat.Might, Stat.Finesse, Stat.Vigour];

                foreach (var stat in order)
                {
                    Console.WriteLine($"{stat}: {ayla[stat]}");
                }

                enum Stat { Might, Finesse, Vigour }

                record Stats(int Might, int Finesse, int Vigour);

                static class StatsIndexing
                {
                    extension(Stats stats)
                    {
                        public int this[Stat stat] => stat switch
                        {
                            Stat.Might => stats.Might,
                            Stat.Finesse => stats.Finesse,
                            Stat.Vigour => stats.Vigour,
                            _ => throw new ArgumentOutOfRangeException(nameof(stat)),
                        };
                    }
                }
                """,
                """
                It prints:

                ```
                Might: 14
                Finesse: 9
                Vigour: 11
                ```

                - `Stats` is an ordinary record with no indexer. `ayla[stat]` works because the extension block adds one.
                - Inside the block, `stats` is the value before the brackets: here, `ayla`.
                - An enum can hold numbers that have no name, so the last arm throws for those.

                Delete the whole `StatsIndexing` class and read the error: CS0021, because `Stats` has no brackets of its own.
                """),
            new WorkedExample(
                "Brackets for a .NET interface",
                """
                IEnumerable<string> journal = ["Find the lost ferryman", "Light the beacon at Ashford", "Return the toll ledger"];

                Console.WriteLine($"First entry: {journal[0]}");
                Console.WriteLine($"Third entry: {journal[2]}");

                static class SequenceIndexing
                {
                    extension(IEnumerable<string> lines)
                    {
                        public string this[int position]
                        {
                            get
                            {
                                int current = 0;
                                foreach (var line in lines)
                                {
                                    if (current == position)
                                    {
                                        return line;
                                    }
                                    current++;
                                }
                                throw new ArgumentOutOfRangeException(nameof(position));
                            }
                        }
                    }
                }
                """,
                """
                It prints:

                ```
                First entry: Find the lost ferryman
                Third entry: Return the toll ledger
                ```

                - Positions count from 0, like arrays, so `journal[2]` is the third entry.
                - `IEnumerable<string>` is a .NET interface (lesson 2.8.8), so you can't add an indexer to it. An extension can.
                - All an `IEnumerable<string>` promises is that it can be walked with `foreach`, so the indexer walks until it reaches the position. That's slow for long sequences, so on a type with a real indexer, use that.

                Try `journal[5]`. The walk runs out of lines, and the indexer throws.
                """),
            new WorkedExample(
                "A setter from outside",
                """
                var hotbar = new Hotbar();
                hotbar[1] = "Fire bolt";
                hotbar[3] = "Healing potion";

                for (int key = 1; key <= 3; key++)
                {
                    Console.WriteLine($"{key}: {hotbar[key]}");
                }

                class Hotbar
                {
                    public string[] Slots { get; } = ["empty", "empty", "empty"];
                }

                static class HotbarKeys
                {
                    extension(Hotbar hotbar)
                    {
                        public string this[int key]
                        {
                            get => hotbar.Slots[key - 1];
                            set => hotbar.Slots[key - 1] = value;
                        }
                    }
                }
                """,
                """
                It prints:

                ```
                1: Fire bolt
                2: empty
                3: Healing potion
                ```

                - `Hotbar` counts its slots from 0, like any array. Keys on screen count from 1. The extension translates, and `Hotbar` never has to know about keys.
                - `hotbar[1] = "Fire bolt"` runs the extension's `set`. `Hotbar` is a class, so `hotbar` inside the block refers to the same object, and the change sticks.
                - The extension uses `Slots`, which is public. It couldn't use a private field.

                Try `hotbar[4] = "Torch";`. Key 4 means slot 3, which the array doesn't have, so the program stops with an `IndexOutOfRangeException` thrown from inside the extension.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var ayla = new Stats(12, 15);
                Console.WriteLine(ayla[Stat.Finesse] - ayla[Stat.Might]);

                enum Stat { Might, Finesse }

                record Stats(int Might, int Finesse);

                static class StatsIndexing
                {
                    extension(Stats stats)
                    {
                        public int this[Stat stat] => stat == Stat.Might ? stats.Might : stats.Finesse;
                    }
                }
                """,
                "What does this print?",
                ["3", "-3", "Error CS0021: Stats has no indexer", "27"],
                0,
                "The extension indexer reads Finesse (15) and Might (12), and 15 - 12 is 3."),
            new PredictQuestion(
                """
                var road = new Road();
                Console.WriteLine(road[0]);

                class Road
                {
                    public string this[int index] => "own";
                }

                static class RoadExtras
                {
                    extension(Road road)
                    {
                        public string this[int index] => "extension";
                    }
                }
                """,
                "What does this print?",
                ["own", "extension", "An error: two indexers with the same parameters", "ownextension"],
                0,
                "The type's own indexer comes first. An extension only fills a gap, so this one is never used."),
            new PredictQuestion(
                """
                var vault = new Vault();
                Console.WriteLine(vault[0]);

                class Vault
                {
                    private int _gold = 50;
                }

                static class VaultPeek
                {
                    extension(Vault vault)
                    {
                        public int this[int shelf] => vault._gold;
                    }
                }
                """,
                "What does the compiler say?",
                ["Error CS0122: _gold is inaccessible due to its protection level", "Nothing: it prints 50", "Nothing: it prints 0", "Error CS0021"],
                0,
                "The extension is a static method in another class, so it only sees what Vault makes accessible."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Stats from the outside",
                Prompt = "`bram[Stat.Might]` is error **CS0021**: `Stats` has no indexer. Inside `StatsIndexing`, write an extension block, `extension(Stats stats)`, holding `public int this[Stat stat]`, which returns the matching stat with a switch expression. It should print `Might 16, Lore 8, Will 12`.",
                StarterCode = """
                    var bram = new Stats(16, 8, 12);
                    Console.WriteLine($"Might {bram[Stat.Might]}, Lore {bram[Stat.Lore]}, Will {bram[Stat.Will]}");

                    enum Stat { Might, Lore, Will }

                    record Stats(int Might, int Lore, int Will);

                    static class StatsIndexing
                    {
                    }
                    """,
                ExpectedOutput = "Might 16, Lore 8, Will 12",
                MustContain = ["extension(Stats stats)", "public int this[Stat stat]"],
                Hint = "Three arms, Stat.Might => stats.Might and so on, then _ => throw new ArgumentOutOfRangeException(nameof(stat)) for numbers with no name.",
                Solution = """
                    var bram = new Stats(16, 8, 12);
                    Console.WriteLine($"Might {bram[Stat.Might]}, Lore {bram[Stat.Lore]}, Will {bram[Stat.Will]}");

                    enum Stat { Might, Lore, Will }

                    record Stats(int Might, int Lore, int Will);

                    static class StatsIndexing
                    {
                        extension(Stats stats)
                        {
                            public int this[Stat stat] => stat switch
                            {
                                Stat.Might => stats.Might,
                                Stat.Lore => stats.Lore,
                                Stat.Will => stats.Will,
                                _ => throw new ArgumentOutOfRangeException(nameof(stat)),
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Pockets by name",
                Prompt = """
                    A `Satchel` keeps its pockets in a public array, in the order of the `Pocket` enum. Write an extension block for `Satchel` with `public string this[Pocket pocket]`, with a `get` and a `set` that both use `(int)pocket` as the array index. It should print:

                    ```
                    Left: Flint
                    Inner: Map of Ashford
                    Right: empty
                    ```
                    """,
                StarterCode = """
                    var satchel = new Satchel();
                    satchel[Pocket.Left] = "Flint";
                    satchel[Pocket.Inner] = "Map of Ashford";

                    Console.WriteLine($"Left: {satchel[Pocket.Left]}");
                    Console.WriteLine($"Inner: {satchel[Pocket.Inner]}");
                    Console.WriteLine($"Right: {satchel[Pocket.Right]}");

                    enum Pocket { Left, Right, Inner }

                    class Satchel
                    {
                        public string[] Pockets { get; } = ["empty", "empty", "empty"];
                    }

                    static class SatchelPockets
                    {
                    }
                    """,
                ExpectedOutput = "Left: Flint\nInner: Map of Ashford\nRight: empty",
                MustContain = ["extension(Satchel satchel)", "public string this[Pocket pocket]"],
                Hint = "get => satchel.Pockets[(int)pocket]; and the set stores value in the same place. Satchel is a class, so the change sticks.",
                Solution = """
                    var satchel = new Satchel();
                    satchel[Pocket.Left] = "Flint";
                    satchel[Pocket.Inner] = "Map of Ashford";

                    Console.WriteLine($"Left: {satchel[Pocket.Left]}");
                    Console.WriteLine($"Inner: {satchel[Pocket.Inner]}");
                    Console.WriteLine($"Right: {satchel[Pocket.Right]}");

                    enum Pocket { Left, Right, Inner }

                    class Satchel
                    {
                        public string[] Pockets { get; } = ["empty", "empty", "empty"];
                    }

                    static class SatchelPockets
                    {
                        extension(Satchel satchel)
                        {
                            public string this[Pocket pocket]
                            {
                                get => satchel.Pockets[(int)pocket];
                                set => satchel.Pockets[(int)pocket] = value;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Tiles from the map code",
                Prompt = "`Region` comes from the map code, which stores each row as a string. Add an extension indexer with two parameters, `public char this[int row, int column]`, that returns `region.Rows[row][column]`. It should print `Gate: G` and `Shrine: +`.",
                StarterCode = """
                    var region = new Region("Ashford", ["#####", "#.+.#", "##G##"]);
                    Console.WriteLine($"Gate: {region[2, 2]}");
                    Console.WriteLine($"Shrine: {region[1, 2]}");

                    record Region(string Name, string[] Rows);

                    static class RegionTiles
                    {
                    }
                    """,
                ExpectedOutput = "Gate: G\nShrine: +",
                MustContain = ["extension(Region region)", "public char this[int row, int column]"],
                Hint = "Name the receiver region, and the indexer can be one expression: => region.Rows[row][column];",
                Solution = """
                    var region = new Region("Ashford", ["#####", "#.+.#", "##G##"]);
                    Console.WriteLine($"Gate: {region[2, 2]}");
                    Console.WriteLine($"Shrine: {region[1, 2]}");

                    record Region(string Name, string[] Rows);

                    static class RegionTiles
                    {
                        extension(Region region)
                        {
                            public char this[int row, int column] => region.Rows[row][column];
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Name the receiver",
                Prompt = "The compiler rejects this block: an indexer is always an instance member, so the block must give the receiver a name for the indexer to use. Write the receiver as `extension(Stats stats)` and use `stats` in the body. It should print `Vigour: 13`.",
                StarterCode = """
                    var isolde = new Stats(7, 13);
                    Console.WriteLine($"Vigour: {isolde[Stat.Vigour]}");

                    enum Stat { Will, Vigour }

                    record Stats(int Will, int Vigour);

                    static class StatsIndexing
                    {
                        extension(Stats)
                        {
                            public int this[Stat stat] => stat == Stat.Will ? Will : Vigour;
                        }
                    }
                    """,
                ExpectedOutput = "Vigour: 13",
                MustContain = ["extension(Stats stats)", "stats.Will", "stats.Vigour"],
                Hint = "Inside an extension, there's no this to fall back on. Every member of the receiver is reached through its name: stats.Will.",
                Solution = """
                    var isolde = new Stats(7, 13);
                    Console.WriteLine($"Vigour: {isolde[Stat.Vigour]}");

                    enum Stat { Will, Vigour }

                    record Stats(int Will, int Vigour);

                    static class StatsIndexing
                    {
                        extension(Stats stats)
                        {
                            public int this[Stat stat] => stat == Stat.Will ? stats.Will : stats.Vigour;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Journal entries by number",
                Prompt = """
                    Write an extension block for `IEnumerable<string>` with `public string this[int position]`. Walk the lines with `foreach`, counting as you go, and return the line at that position. If the walk ends first, throw `new ArgumentOutOfRangeException(nameof(position))`. It should print:

                    ```
                    Entry 0: Find the lost ferryman
                    Entry 2: Return the toll ledger
                    ```
                    """,
                StarterCode = """
                    IEnumerable<string> journal = ["Find the lost ferryman", "Light the beacon at Ashford", "Return the toll ledger"];
                    Console.WriteLine($"Entry 0: {journal[0]}");
                    Console.WriteLine($"Entry 2: {journal[2]}");

                    static class SequenceIndexing
                    {
                    }
                    """,
                ExpectedOutput = "Entry 0: Find the lost ferryman\nEntry 2: Return the toll ledger",
                MustContain = ["extension(IEnumerable<string>", "this[int position]", "foreach"],
                Hint = "Keep a counter that starts at 0. In the loop, return the line when the counter equals position, otherwise add 1. The throw goes after the loop.",
                Solution = """
                    IEnumerable<string> journal = ["Find the lost ferryman", "Light the beacon at Ashford", "Return the toll ledger"];
                    Console.WriteLine($"Entry 0: {journal[0]}");
                    Console.WriteLine($"Entry 2: {journal[2]}");

                    static class SequenceIndexing
                    {
                        extension(IEnumerable<string> lines)
                        {
                            public string this[int position]
                            {
                                get
                                {
                                    int current = 0;
                                    foreach (var line in lines)
                                    {
                                        if (current == position)
                                        {
                                            return line;
                                        }
                                        current++;
                                    }
                                    throw new ArgumentOutOfRangeException(nameof(position));
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two ways into the party",
                Prompt = """
                    One extension block can hold several indexers, overloaded like ordinary ones. For `Party`, add `public Companion this[int position]` and `public Companion this[string name]`. The name one returns the matching companion, or throws `new ArgumentException($"No companion called {name}.", nameof(name))`. It should print:

                    ```
                    Leader: Ayla
                    Isolde is our Cleric
                    ```
                    """,
                StarterCode = """
                    var party = new Party([new Companion("Ayla", "Ranger"), new Companion("Isolde", "Cleric")]);
                    Console.WriteLine($"Leader: {party[0].Name}");
                    Console.WriteLine($"Isolde is our {party["Isolde"].Role}");

                    record Companion(string Name, string Role);

                    class Party(Companion[] members)
                    {
                        public Companion[] Members { get; } = members;
                    }

                    static class PartyIndexing
                    {
                    }
                    """,
                ExpectedOutput = "Leader: Ayla\nIsolde is our Cleric",
                MustContain = ["extension(Party party)", "public Companion this[int position]", "public Companion this[string name]"],
                Hint = "Both indexers go in the same extension(Party party) block. The name one loops over party.Members.",
                Solution = """
                    var party = new Party([new Companion("Ayla", "Ranger"), new Companion("Isolde", "Cleric")]);
                    Console.WriteLine($"Leader: {party[0].Name}");
                    Console.WriteLine($"Isolde is our {party["Isolde"].Role}");

                    record Companion(string Name, string Role);

                    class Party(Companion[] members)
                    {
                        public Companion[] Members { get; } = members;
                    }

                    static class PartyIndexing
                    {
                        extension(Party party)
                        {
                            public Companion this[int position] => party.Members[position];

                            public Companion this[string name]
                            {
                                get
                                {
                                    foreach (var member in party.Members)
                                    {
                                        if (member.Name == name)
                                        {
                                            return member;
                                        }
                                    }
                                    throw new ArgumentException($"No companion called {name}.", nameof(name));
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Waystones in the save file",
                Prompt = """
                    The save-file code stores which waystones you've found as bits in one `int` (lesson 1.10.10): bit 0 for the first waystone, bit 1 for the second, and so on. Add an extension indexer for `Waystones`, `public bool this[int index]`, that's true when that bit is set: `(waystones.Bits & (1 << index)) != 0`. It should print:

                    ```
                    Emberwick: found
                    Ashford: unknown
                    Greywater: found
                    Frostmere: found
                    ```
                    """,
                StarterCode = """
                    var found = new Waystones(0b_1101);
                    string[] names = ["Emberwick", "Ashford", "Greywater", "Frostmere"];

                    for (int i = 0; i < names.Length; i++)
                    {
                        string mark = found[i] ? "found" : "unknown";
                        Console.WriteLine($"{names[i]}: {mark}");
                    }

                    readonly record struct Waystones(int Bits);

                    static class WaystoneBits
                    {
                    }
                    """,
                ExpectedOutput = "Emberwick: found\nAshford: unknown\nGreywater: found\nFrostmere: found",
                MustContain = ["extension(Waystones waystones)", "public bool this[int index]", "1 << index"],
                Hint = "0b_1101 has bits 0, 2 and 3 set. 1 << index is a number with only that one bit set, and & keeps it only if the save has it too.",
                Solution = """
                    var found = new Waystones(0b_1101);
                    string[] names = ["Emberwick", "Ashford", "Greywater", "Frostmere"];

                    for (int i = 0; i < names.Length; i++)
                    {
                        string mark = found[i] ? "found" : "unknown";
                        Console.WriteLine($"{names[i]}: {mark}");
                    }

                    readonly record struct Waystones(int Bits);

                    static class WaystoneBits
                    {
                        extension(Waystones waystones)
                        {
                            public bool this[int index] => (waystones.Bits & (1 << index)) != 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Equip by slot",
                Prompt = """
                    `Loadout` comes from the items code, with one property per slot. Write an extension indexer `public string this[Slot slot]` for it:

                    - `get` returns the property for that slot, using a switch expression.
                    - `set` stores `value` in that property, using a switch statement.
                    - Both throw `new ArgumentOutOfRangeException(nameof(slot))` for a slot with no name.

                    Then the loop equips everything through the brackets, and the program counts the empty slots. It should print:

                    ```
                    Head: Iron cap
                    Chest: none
                    Hands: Ash-bark gloves
                    Weapon: Ember blade
                    Empty slots: 1
                    ```
                    """,
                StarterCode = """
                    var loadout = new Loadout();
                    Slot[] slots = [Slot.Head, Slot.Chest, Slot.Hands, Slot.Weapon];
                    string[] finds = ["Iron cap", "none", "Leather gloves", "Ember blade"];

                    for (int i = 0; i < slots.Length; i++)
                    {
                        loadout[slots[i]] = finds[i];
                    }
                    loadout[Slot.Hands] = "Ash-bark gloves";

                    int empty = 0;
                    foreach (var slot in slots)
                    {
                        Console.WriteLine($"{slot}: {loadout[slot]}");
                        if (loadout[slot] == "none")
                        {
                            empty++;
                        }
                    }
                    Console.WriteLine($"Empty slots: {empty}");

                    enum Slot { Head, Chest, Hands, Weapon }

                    class Loadout
                    {
                        public string Head { get; set; } = "none";
                        public string Chest { get; set; } = "none";
                        public string Hands { get; set; } = "none";
                        public string Weapon { get; set; } = "none";
                    }

                    static class LoadoutSlots
                    {
                    }
                    """,
                ExpectedOutput = "Head: Iron cap\nChest: none\nHands: Ash-bark gloves\nWeapon: Ember blade\nEmpty slots: 1",
                MustContain = ["extension(Loadout loadout)", "public string this[Slot slot]", "switch (slot)"],
                Hint = "The set is a block with switch (slot) { case Slot.Head: loadout.Head = value; break; ... default: throw ...; }. The loop's second assignment to Hands replaces the gloves.",
                Solution = """
                    var loadout = new Loadout();
                    Slot[] slots = [Slot.Head, Slot.Chest, Slot.Hands, Slot.Weapon];
                    string[] finds = ["Iron cap", "none", "Leather gloves", "Ember blade"];

                    for (int i = 0; i < slots.Length; i++)
                    {
                        loadout[slots[i]] = finds[i];
                    }
                    loadout[Slot.Hands] = "Ash-bark gloves";

                    int empty = 0;
                    foreach (var slot in slots)
                    {
                        Console.WriteLine($"{slot}: {loadout[slot]}");
                        if (loadout[slot] == "none")
                        {
                            empty++;
                        }
                    }
                    Console.WriteLine($"Empty slots: {empty}");

                    enum Slot { Head, Chest, Hands, Weapon }

                    class Loadout
                    {
                        public string Head { get; set; } = "none";
                        public string Chest { get; set; } = "none";
                        public string Hands { get; set; } = "none";
                        public string Weapon { get; set; } = "none";
                    }

                    static class LoadoutSlots
                    {
                        extension(Loadout loadout)
                        {
                            public string this[Slot slot]
                            {
                                get => slot switch
                                {
                                    Slot.Head => loadout.Head,
                                    Slot.Chest => loadout.Chest,
                                    Slot.Hands => loadout.Hands,
                                    Slot.Weapon => loadout.Weapon,
                                    _ => throw new ArgumentOutOfRangeException(nameof(slot)),
                                };
                                set
                                {
                                    switch (slot)
                                    {
                                        case Slot.Head:
                                            loadout.Head = value;
                                            break;
                                        case Slot.Chest:
                                            loadout.Chest = value;
                                            break;
                                        case Slot.Hands:
                                            loadout.Hands = value;
                                            break;
                                        case Slot.Weapon:
                                            loadout.Weapon = value;
                                            break;
                                        default:
                                            throw new ArgumentOutOfRangeException(nameof(slot));
                                    }
                                }
                            }
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.4.d1",
                Prompt = "This should print `Might 14, Finesse 9, Vigour 11`. It prints `Might 14, Finesse 14, Vigour 11`: Ayla's finesse reads as her might.",
                BrokenCode = """
                    var ayla = new Stats(14, 9, 11);
                    Console.WriteLine($"Might {ayla[Stat.Might]}, Finesse {ayla[Stat.Finesse]}, Vigour {ayla[Stat.Vigour]}");

                    enum Stat { Might, Finesse, Vigour }

                    record Stats(int Might, int Finesse, int Vigour);

                    static class StatsIndexing
                    {
                        extension(Stats stats)
                        {
                            public int this[Stat stat] => stat switch
                            {
                                Stat.Might => stats.Might,
                                Stat.Finesse => stats.Might,
                                Stat.Vigour => stats.Vigour,
                                _ => throw new ArgumentOutOfRangeException(nameof(stat)),
                            };
                        }
                    }
                    """,
                ExpectedOutput = "Might 14, Finesse 9, Vigour 11",
                Hint = "Read each arm of the switch: does the property on the right match the stat on the left?",
                Solution = """
                    var ayla = new Stats(14, 9, 11);
                    Console.WriteLine($"Might {ayla[Stat.Might]}, Finesse {ayla[Stat.Finesse]}, Vigour {ayla[Stat.Vigour]}");

                    enum Stat { Might, Finesse, Vigour }

                    record Stats(int Might, int Finesse, int Vigour);

                    static class StatsIndexing
                    {
                        extension(Stats stats)
                        {
                            public int this[Stat stat] => stat switch
                            {
                                Stat.Might => stats.Might,
                                Stat.Finesse => stats.Finesse,
                                Stat.Vigour => stats.Vigour,
                                _ => throw new ArgumentOutOfRangeException(nameof(stat)),
                            };
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.11.4.d2",
                Prompt = "This should print `Key 2: Frost lance`. The compiler says **CS0122**: 'Hotbar._slots' is inaccessible due to its protection level.",
                BrokenCode = """
                    var hotbar = new Hotbar();
                    Console.WriteLine($"Key 2: {hotbar[2]}");

                    class Hotbar
                    {
                        private readonly string[] _slots = ["Fire bolt", "Frost lance", "empty"];

                        public string[] Slots => _slots;
                    }

                    static class HotbarKeys
                    {
                        extension(Hotbar hotbar)
                        {
                            public string this[int key] => hotbar._slots[key - 1];
                        }
                    }
                    """,
                ExpectedOutput = "Key 2: Frost lance",
                Hint = "The extension is outside Hotbar, so it can't see private members. Hotbar already offers the slots publicly.",
                Solution = """
                    var hotbar = new Hotbar();
                    Console.WriteLine($"Key 2: {hotbar[2]}");

                    class Hotbar
                    {
                        private readonly string[] _slots = ["Fire bolt", "Frost lance", "empty"];

                        public string[] Slots => _slots;
                    }

                    static class HotbarKeys
                    {
                        extension(Hotbar hotbar)
                        {
                            public string this[int key] => hotbar.Slots[key - 1];
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does an extension indexer let you do?",
                null,
                ["Add square brackets to a type from outside it, without changing the type", "Replace the indexer a type already has", "Store extra data inside another type", "Index arrays with your own key types"],
                0,
                "An extension adds brackets where the type has none that fit. It can't replace the type's own, store data, or change arrays and strings."),
            new QuizQuestion(
                "Where does an extension block go?",
                null,
                ["Inside a static class that's top-level and not generic", "Inside the type it extends", "Inside any class", "Inside Main"],
                0,
                "Extension blocks live in a top-level, non-generic static class, which has to be in scope where they're used."),
            new QuizQuestion(
                "`Road` has its own `this[int]`, and an extension adds another `this[int]`. Which runs for `road[0]`?",
                null,
                ["Road's own indexer", "The extension's", "Both", "Neither: the call is ambiguous"],
                0,
                "The compiler tries the type's own indexer first, so an extension never takes over."),
            new QuizQuestion(
                "Why must `extension(Stats stats)` name its receiver to hold an indexer?",
                null,
                ["Indexers are instance members, and the body reaches the value through that name", "Names make the block public", "Unnamed blocks can only hold fields", "So that Stats can call the extension"],
                0,
                "An unnamed receiver is only for static members. An indexer works on a value, so it needs a name for it."),
            new QuizQuestion(
                "Which version of C# added extension indexers?",
                null,
                ["C# 15", "C# 3", "C# 8", "C# 14"],
                0,
                "C# 3 brought extension methods, C# 14 extension blocks with properties and static members, and C# 15 indexers."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.4.c1", "How do you declare an extension indexer?", "In a static class: extension(Stats stats) { public int this[Stat stat] => ...; }. The receiver needs a name, because indexers are instance members."),
            new RecapCard("2.11.4.c2", "Which wins: a type's own indexer or an extension indexer?", "The type's own. An extension is only used when the type has no indexer that fits."),
            new RecapCard("2.11.4.c3", "What can't an extension indexer do?", "See private members (CS0122), store new data in the type, or be used on arrays and strings."),
        ],
    };

    private static LessonContent CheckedOperators() => new()
    {
        LessonId = "2.11.5",
        Concept = """
            In lesson 1.10.7, `checked` turned integer overflow from a silent wrap into an **OverflowException**. Your own operators don't join in by themselves. `checked(quiver + bundle)` calls your `+`, but the maths inside your `+` isn't written inside the `checked` brackets, so it wraps exactly as if `checked` weren't there.

            Remember the mileage counter that rolls from 99,999 back to 00,000. `checked` is the caller asking for a warning light. Your type has its own counter, and unless you build it a warning light of its own, there's nothing for `checked` to switch on.

            **Checked operators.** Since C# 11, a type can declare a second version of an operator, marked `checked`, for code that asked to be checked:

            ```
            readonly record struct Arrows(byte Count)
            {
                public static Arrows operator +(Arrows left, Arrows right) =>
                    new((byte)(left.Count + right.Count));

                public static Arrows operator checked +(Arrows left, Arrows right) =>
                    new(checked((byte)(left.Count + right.Count)));
            }
            ```

            The word `checked` goes after `operator`. Inside `checked(...)` or a `checked { }` block, `quiver + bundle` calls the checked one. Everywhere else, which in Sharpen means by default, it calls the regular one.

            **The rules.**

            - A checked operator needs its regular partner, with the same parameters and return type (**CS9025**).
            - Of the operators in this unit, only these can be checked: binary `+`, `-`, `*` and `/`, unary `-`, `++`, `--`, and explicit conversions, written `public static explicit operator checked int(Xp xp)`. Others, such as `%` or `==`, can't be made checked (**CS9023**). Implicit conversions can't either, because they should never fail.
            - The body isn't checked for you. The keyword only decides *when* the operator is chosen, so write `checked(...)` inside it, or test and throw yourself.
            - The regular version shouldn't throw on overflow. Like `int`, it wraps, or does whatever your type documents.
            - If a type has no checked version, the regular one runs in checked code too.

            `+=` and `++` follow along: inside a `checked` block, `quiver += bundle` uses your checked `+`.

            **When to bother.** Most game types don't need this. As lesson 1.10.7 said, the usual fix is a bigger type, or keeping values inside their limits with `Math.Clamp`. Checked operators matter for types that wrap a small number with real overflow, such as a `byte` stack count or a money type in a fixed number of bits, and for numeric types other people will use in checked code.

            **Errors to know:**

            - **CS9025**: a checked operator needs a matching non-checked version.
            - **CS9023**: this operator can't be made checked.
            - **OverflowException** while the program runs, from inside your checked operator.
            """,
        UnderTheHood = """
            **More special names.** Checked operators compile to static methods with their own names: `op_CheckedAddition`, `op_CheckedSubtraction`, `op_CheckedMultiply`, `op_CheckedDivision`, `op_CheckedUnaryNegation`, `op_CheckedIncrement`, `op_CheckedDecrement` and `op_CheckedExplicit`. The regular ones keep their names, such as `op_Addition`.

            **How the compiler chooses.** In unchecked code, it only considers regular operators. In checked code, it considers the checked operators, plus any regular operator that has no checked partner. The choice is made while compiling, from where the expression is *written*: `checked` is about the text inside its brackets (lesson 1.10.7). A method called from inside a `checked` block runs the code in its own body, whichever kind that is.

            **The body keeps its own context.** The `checked` keyword in the declaration doesn't make the body checked. The body is compiled with the context around the declaration, which is unchecked unless the project says otherwise. That's why the checked `+` above wraps its sum in `checked(...)`: without it, the checked version would wrap too, and nobody would notice.

            **Compound assignment of your own.** C# 14 also lets a type declare `+=` and its relatives itself, as instance operators, for large types where making a new value each time would be wasteful. Those can have checked versions too, such as `operator checked +=`. Ordinary types don't need them: `+=` built from your `+` is the norm.

            **Whole projects.** A project with the `CheckForOverflowUnderflow` setting is checked everywhere. Then every `a + b` on your type picks the checked version, and `unchecked(a + b)` picks the regular one.

            **Why it arrived when it did.** Checked operators came in C# 11 with generic math (lesson 2.14.9), where one generic method works for any number type. The interfaces behind generic math declare checked operators, so a generic method run inside `checked` gets the overflow behaviour of whatever type it's given.
            """,
        Examples =
        [
            new WorkedExample(
                "A quiver that can't hold 300",
                """
                var quiver = new Arrows(200);
                var bundle = new Arrows(50);
                var crate = new Arrows(100);

                Console.WriteLine($"Quiver and a bundle: {checked(quiver + bundle)}");
                Console.WriteLine($"Quiver and a crate, unchecked: {quiver + crate}");

                readonly record struct Arrows(byte Count)
                {
                    public static Arrows operator +(Arrows left, Arrows right) =>
                        new((byte)(left.Count + right.Count));

                    public static Arrows operator checked +(Arrows left, Arrows right) =>
                        new(checked((byte)(left.Count + right.Count)));

                    public override string ToString() => $"{Count} arrows";
                }
                """,
                """
                It prints:

                ```
                Quiver and a bundle: 250 arrows
                Quiver and a crate, unchecked: 44 arrows
                ```

                - A `byte` holds 0 to 255. Adding two bytes gives an `int`, so both operators cast the sum back to `byte`.
                - The first line is checked, so it uses the checked `+`. 250 fits, so nothing goes wrong.
                - The second line isn't checked, so it uses the regular `+`, whose cast wraps: 300 - 256 is 44.

                Change the second line to `checked(quiver + crate)` and run it. The checked `+` runs, its `checked` cast finds that 300 doesn't fit, and the program stops with an OverflowException.
                """),
            new WorkedExample(
                "Watching the compiler choose",
                """
                var a = new Tally(3);
                var b = new Tally(4);

                Console.WriteLine(a + b);
                Console.WriteLine(checked(a + b));
                checked
                {
                    Console.WriteLine(a + b);
                    Console.WriteLine(Add(a, b));
                }

                static Tally Add(Tally x, Tally y) => x + y;

                readonly record struct Tally(int Value)
                {
                    public static Tally operator +(Tally left, Tally right)
                    {
                        Console.Write("regular + -> ");
                        return new(left.Value + right.Value);
                    }

                    public static Tally operator checked +(Tally left, Tally right)
                    {
                        Console.Write("checked + -> ");
                        return new(checked(left.Value + right.Value));
                    }

                    public override string ToString() => Value.ToString();
                }
                """,
                """
                It prints:

                ```
                regular + -> 7
                checked + -> 7
                checked + -> 7
                regular + -> 7
                ```

                Real operators never print. These do only so you can watch which one runs.

                - The first line is ordinary code, so it gets the regular `+`.
                - The second and third are written inside `checked`, so they get the checked one.
                - The fourth calls `Add` from inside the `checked` block, but `Add`'s `x + y` is written outside it, so it gets the regular `+`. `checked` covers the text inside its brackets, not the methods it calls.

                Change `Add` to `=> checked(x + y);` and the last line becomes `checked + -> 7`.
                """),
            new WorkedExample(
                "A checked conversion",
                """
                var lifetime = new Xp(41_000);
                var hoard = new Xp(3_000_000_000);

                int small = checked((int)lifetime);
                int wrapped = (int)hoard;
                Console.WriteLine($"Lifetime XP as an int: {small}");
                Console.WriteLine($"Hoard as an int, unchecked: {wrapped}");

                readonly record struct Xp(long Value)
                {
                    public static explicit operator int(Xp xp) => (int)xp.Value;

                    public static explicit operator checked int(Xp xp) => checked((int)xp.Value);
                }
                """,
                """
                It prints:

                ```
                Lifetime XP as an int: 41000
                Hoard as an int, unchecked: -1294967296
                ```

                - Explicit conversions can have checked versions too: `explicit operator checked int`.
                - 41,000 fits in an `int`, so the checked cast is quiet.
                - 3 billion doesn't fit. Unchecked, the cast keeps the low 32 bits, and 3,000,000,000 - 4,294,967,296 is -1,294,967,296: a hoard of treasure turned into a debt.

                Wrap the second cast in `checked(...)` and run it. The checked conversion throws an OverflowException instead of handing back nonsense.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var full = new Arrows(250);
                var more = new Arrows(10);
                Console.WriteLine(full + more);

                readonly record struct Arrows(byte Count)
                {
                    public static Arrows operator +(Arrows left, Arrows right) => new((byte)(left.Count + right.Count));
                    public static Arrows operator checked +(Arrows left, Arrows right) => new(checked((byte)(left.Count + right.Count)));
                    public override string ToString() => $"{Count} arrows";
                }
                """,
                "What does this print?",
                ["4 arrows", "260 arrows", "Nothing: it throws an OverflowException", "255 arrows"],
                0,
                "The line isn't checked, so the regular + runs. Its cast wraps: 260 - 256 is 4."),
            new PredictQuestion(
                """
                var quiver = new Arrows(10);

                readonly record struct Arrows(byte Count)
                {
                    public static Arrows operator checked +(Arrows left, Arrows right) =>
                        new(checked((byte)(left.Count + right.Count)));
                }
                """,
                "What does the compiler say?",
                ["Error CS9025: the checked + needs a regular + too", "Nothing: the checked version is used everywhere", "Error CS0216", "Nothing: the compiler writes the regular one for you"],
                0,
                "A checked operator always comes with its regular partner, which ordinary code uses."),
            new PredictQuestion(
                """
                checked
                {
                    Console.WriteLine(new Tally(2) + new Tally(2));
                }

                readonly record struct Tally(int Value)
                {
                    public static Tally operator +(Tally left, Tally right) => new(left.Value + right.Value);
                    public override string ToString() => Value.ToString();
                }
                """,
                "`Tally` has no checked `+`. What happens?",
                ["It prints 4, using the regular +", "Error CS9025", "It throws an OverflowException", "Error: + can't be used inside checked"],
                0,
                "With no checked version, the regular operator is used in checked code too."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A careful plus",
                Prompt = "`Arrows` only has a regular `+`, so `checked(quiver + bundle)` would wrap quietly on overflow. Add `public static Arrows operator checked +(Arrows left, Arrows right)`, which casts the sum back to `byte` inside `checked(...)`. It should print `In the quiver: 230 arrows` and `Wrapped round: 14 arrows`.",
                StarterCode = """
                    var quiver = new Arrows(180);
                    var bundle = new Arrows(50);
                    var crate = new Arrows(90);

                    Console.WriteLine($"In the quiver: {checked(quiver + bundle)}");
                    Console.WriteLine($"Wrapped round: {quiver + crate}");

                    readonly record struct Arrows(byte Count)
                    {
                        public static Arrows operator +(Arrows left, Arrows right) =>
                            new((byte)(left.Count + right.Count));

                        public override string ToString() => $"{Count} arrows";
                    }
                    """,
                ExpectedOutput = "In the quiver: 230 arrows\nWrapped round: 14 arrows",
                MustContain = ["operator checked +(Arrows left, Arrows right)", "checked((byte)"],
                Hint = "Copy the regular +, put checked after the word operator, and wrap the cast in checked(...). 180 + 90 is 270, which wraps to 14.",
                Solution = """
                    var quiver = new Arrows(180);
                    var bundle = new Arrows(50);
                    var crate = new Arrows(90);

                    Console.WriteLine($"In the quiver: {checked(quiver + bundle)}");
                    Console.WriteLine($"Wrapped round: {quiver + crate}");

                    readonly record struct Arrows(byte Count)
                    {
                        public static Arrows operator +(Arrows left, Arrows right) =>
                            new((byte)(left.Count + right.Count));

                        public static Arrows operator checked +(Arrows left, Arrows right) =>
                            new(checked((byte)(left.Count + right.Count)));

                        public override string ToString() => $"{Count} arrows";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Partners",
                Prompt = "The compiler says **CS9025**: the checked `-` needs a matching non-checked version. Add the regular `public static Torches operator -(Torches left, Torches right)`, which casts to `byte` without `checked`, so it wraps. It should print `7 torches` and `248 torches`.",
                StarterCode = """
                    var stock = new Torches(12);
                    var used = new Torches(5);
                    var tooMany = new Torches(20);

                    Console.WriteLine(checked(stock - used));
                    Console.WriteLine(stock - tooMany);

                    readonly record struct Torches(byte Count)
                    {
                        public static Torches operator checked -(Torches left, Torches right) =>
                            new(checked((byte)(left.Count - right.Count)));

                        public override string ToString() => $"{Count} torches";
                    }
                    """,
                ExpectedOutput = "7 torches\n248 torches",
                MustContain = ["public static Torches operator -(Torches left, Torches right)"],
                Hint = "Same parameters and return type as the checked one, without either checked. 12 - 20 is -8, and a byte wraps that to 256 - 8.",
                Solution = """
                    var stock = new Torches(12);
                    var used = new Torches(5);
                    var tooMany = new Torches(20);

                    Console.WriteLine(checked(stock - used));
                    Console.WriteLine(stock - tooMany);

                    readonly record struct Torches(byte Count)
                    {
                        public static Torches operator -(Torches left, Torches right) =>
                            new((byte)(left.Count - right.Count));

                        public static Torches operator checked -(Torches left, Torches right) =>
                            new(checked((byte)(left.Count - right.Count)));

                        public override string ToString() => $"{Count} torches";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A checked cast",
                Prompt = "`Xp` stores experience in a `long`, and converts to `int` with a cast. Add the checked version, `public static explicit operator checked int(Xp xp)`, using `checked((int)xp.Value)`. It should print `Level 2 needs 165 XP` and `Total so far: 41000 XP`.",
                StarterCode = """
                    var toLevel2 = new Xp(165);
                    var total = new Xp(41_000);

                    Console.WriteLine($"Level 2 needs {checked((int)toLevel2)} XP");
                    Console.WriteLine($"Total so far: {checked((int)total)} XP");

                    readonly record struct Xp(long Value)
                    {
                        public static explicit operator int(Xp xp) => (int)xp.Value;
                    }
                    """,
                ExpectedOutput = "Level 2 needs 165 XP\nTotal so far: 41000 XP",
                MustContain = ["explicit operator checked int(Xp xp)", "checked((int)xp.Value)"],
                Hint = "For conversions, checked goes after operator too: explicit operator checked int.",
                Solution = """
                    var toLevel2 = new Xp(165);
                    var total = new Xp(41_000);

                    Console.WriteLine($"Level 2 needs {checked((int)toLevel2)} XP");
                    Console.WriteLine($"Total so far: {checked((int)total)} XP");

                    readonly record struct Xp(long Value)
                    {
                        public static explicit operator int(Xp xp) => (int)xp.Value;

                        public static explicit operator checked int(Xp xp) => checked((int)xp.Value);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e4",
                Tier = ExerciseTier.Core,
                Title = "The body isn't checked",
                Prompt = "This checked `+` is chosen in checked code, but its body casts with no `checked`, so it would wrap just like the regular one. Make the checked operator's cast `checked((byte)(left.Count + right.Count))`. It should print `Stacked: 240 potions`.",
                StarterCode = """
                    var shelf = new Potions(200);
                    var delivery = new Potions(40);
                    Console.WriteLine($"Stacked: {checked(shelf + delivery)}");

                    readonly record struct Potions(byte Count)
                    {
                        public static Potions operator +(Potions left, Potions right) =>
                            new((byte)(left.Count + right.Count));

                        public static Potions operator checked +(Potions left, Potions right) =>
                            new((byte)(left.Count + right.Count));

                        public override string ToString() => $"{Count} potions";
                    }
                    """,
                ExpectedOutput = "Stacked: 240 potions",
                MustContain = ["operator checked +(Potions left, Potions right)", "checked((byte)(left.Count + right.Count))"],
                Hint = "The keyword in the declaration only decides when the operator is chosen. The body is compiled unchecked unless you say otherwise.",
                Solution = """
                    var shelf = new Potions(200);
                    var delivery = new Potions(40);
                    Console.WriteLine($"Stacked: {checked(shelf + delivery)}");

                    readonly record struct Potions(byte Count)
                    {
                        public static Potions operator +(Potions left, Potions right) =>
                            new((byte)(left.Count + right.Count));

                        public static Potions operator checked +(Potions left, Potions right) =>
                            new(checked((byte)(left.Count + right.Count)));

                        public override string ToString() => $"{Count} potions";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Which plus runs?",
                Prompt = """
                    These operators print which one ran, so you can watch the compiler choose. Change the program, not the operators, so it prints:

                    ```
                    regular: 13
                    checked: 13
                    checked: 13
                    ```

                    Keep the last line calling `Combine(a, b)`. Wrapping that call in `checked` isn't enough: think about where `Combine`'s `+` is written.
                    """,
                StarterCode = """
                    var a = new Tally(5);
                    var b = new Tally(8);

                    Console.WriteLine(a + b);
                    Console.WriteLine(a + b);
                    Console.WriteLine(Combine(a, b));

                    static Tally Combine(Tally x, Tally y) => x + y;

                    readonly record struct Tally(int Value)
                    {
                        public static Tally operator +(Tally left, Tally right)
                        {
                            Console.Write("regular: ");
                            return new(left.Value + right.Value);
                        }

                        public static Tally operator checked +(Tally left, Tally right)
                        {
                            Console.Write("checked: ");
                            return new(checked(left.Value + right.Value));
                        }

                        public override string ToString() => Value.ToString();
                    }
                    """,
                ExpectedOutput = "regular: 13\nchecked: 13\nchecked: 13",
                MustContain = ["Console.WriteLine(Combine(a, b));", "checked(x + y)"],
                Hint = "The second line needs checked around a + b. For the third, the + that runs is the one inside Combine, so that's where checked belongs.",
                Solution = """
                    var a = new Tally(5);
                    var b = new Tally(8);

                    Console.WriteLine(a + b);
                    Console.WriteLine(checked(a + b));
                    Console.WriteLine(Combine(a, b));

                    static Tally Combine(Tally x, Tally y) => checked(x + y);

                    readonly record struct Tally(int Value)
                    {
                        public static Tally operator +(Tally left, Tally right)
                        {
                            Console.Write("regular: ");
                            return new(left.Value + right.Value);
                        }

                        public static Tally operator checked +(Tally left, Tally right)
                        {
                            Console.Write("checked: ");
                            return new(checked(left.Value + right.Value));
                        }

                        public override string ToString() => Value.ToString();
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The number with no opposite",
                Prompt = """
                    An `int` runs from -2,147,483,648 to 2,147,483,647, so the most negative one has no positive opposite, and negating it wraps back to itself. Add a checked unary minus to `Balance`, `public static Balance operator checked -(Balance balance)`, using `checked(-balance.Amount)`. It should print:

                    ```
                    Owed: -500 gold
                    The lowest balance, negated: -2147483648 gold
                    ```
                    """,
                StarterCode = """
                    var debt = new Balance(500);
                    var lowest = new Balance(int.MinValue);

                    Console.WriteLine($"Owed: {checked(-debt)}");
                    Console.WriteLine($"The lowest balance, negated: {-lowest}");

                    readonly record struct Balance(int Amount)
                    {
                        public static Balance operator -(Balance balance) => new(-balance.Amount);

                        public override string ToString() => $"{Amount} gold";
                    }
                    """,
                ExpectedOutput = "Owed: -500 gold\nThe lowest balance, negated: -2147483648 gold",
                MustContain = ["operator checked -(Balance balance)", "checked(-balance.Amount)"],
                Hint = "Unary minus takes one parameter. The checked version looks like the regular one with checked after operator and around the negation.",
                Solution = """
                    var debt = new Balance(500);
                    var lowest = new Balance(int.MinValue);

                    Console.WriteLine($"Owed: {checked(-debt)}");
                    Console.WriteLine($"The lowest balance, negated: {-lowest}");

                    readonly record struct Balance(int Amount)
                    {
                        public static Balance operator -(Balance balance) => new(-balance.Amount);

                        public static Balance operator checked -(Balance balance) => new(checked(-balance.Amount));

                        public override string ToString() => $"{Amount} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Charges that run out",
                Prompt = """
                    A wand's charges are a `byte`. The regular `--` wraps from 0 to 255. Add `public static Charges operator checked --(Charges charges)`, which subtracts 1 inside `checked(...)`, so a checked `--` on an empty wand throws instead of refilling it. It should print:

                    ```
                    Charges left: 1
                    Charges left: 0
                    An empty wand, unchecked: 255
                    ```
                    """,
                StarterCode = """
                    var wand = new Charges(2);
                    wand--;
                    Console.WriteLine($"Charges left: {wand.Count}");
                    checked
                    {
                        wand--;
                    }
                    Console.WriteLine($"Charges left: {wand.Count}");

                    var empty = new Charges(0);
                    empty--;
                    Console.WriteLine($"An empty wand, unchecked: {empty.Count}");

                    readonly record struct Charges(byte Count)
                    {
                        public static Charges operator --(Charges charges) => new((byte)(charges.Count - 1));
                    }
                    """,
                ExpectedOutput = "Charges left: 1\nCharges left: 0\nAn empty wand, unchecked: 255",
                MustContain = ["operator checked --(Charges charges)", "checked((byte)(charges.Count - 1))"],
                Hint = "-- takes one parameter of your type and returns your type. Inside the checked block, wand-- uses your new operator.",
                Solution = """
                    var wand = new Charges(2);
                    wand--;
                    Console.WriteLine($"Charges left: {wand.Count}");
                    checked
                    {
                        wand--;
                    }
                    Console.WriteLine($"Charges left: {wand.Count}");

                    var empty = new Charges(0);
                    empty--;
                    Console.WriteLine($"An empty wand, unchecked: {empty.Count}");

                    readonly record struct Charges(byte Count)
                    {
                        public static Charges operator --(Charges charges) => new((byte)(charges.Count - 1));

                        public static Charges operator checked --(Charges charges) => new(checked((byte)(charges.Count - 1)));
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "An honest ledger",
                Prompt = """
                    Give `Gold` four operators: regular and checked versions of `+(Gold left, Gold right)` and of `*(Gold gold, int times)`. The regular ones wrap, like `int`. The checked ones use `checked(...)` around their arithmetic. Then:

                    - Work out an order of 12 items at the price, plus a 300 gold delivery, inside a `checked` block.
                    - Show what an unchecked order of 2,000,000 items does.

                    It should print:

                    ```
                    Order: 15300 gold
                    A glitched order, unchecked: -1794967296 gold
                    ```
                    """,
                StarterCode = """
                    var price = new Gold(1_250);
                    var delivery = new Gold(300);

                    // Work out the order in a checked block, then the glitched order without one.

                    readonly record struct Gold(int Amount)
                    {
                        public override string ToString() => $"{Amount} gold";
                    }
                    """,
                ExpectedOutput = "Order: 15300 gold\nA glitched order, unchecked: -1794967296 gold",
                MustContain = ["operator +(Gold left, Gold right)", "operator checked +(Gold left, Gold right)", "operator *(Gold gold, int times)", "operator checked *(Gold gold, int times)"],
                MustNotContain = ["15300", "1794967296"],
                Hint = "In the checked block, price * 12 + delivery uses both checked operators. 1,250 × 2,000,000 is 2,500,000,000, which is too big for an int, so unchecked it wraps by 4,294,967,296.",
                Solution = """
                    var price = new Gold(1_250);
                    var delivery = new Gold(300);

                    Gold order;
                    checked
                    {
                        order = price * 12 + delivery;
                    }
                    Console.WriteLine($"Order: {order}");

                    var glitch = price * 2_000_000;
                    Console.WriteLine($"A glitched order, unchecked: {glitch}");

                    readonly record struct Gold(int Amount)
                    {
                        public static Gold operator +(Gold left, Gold right) => new(left.Amount + right.Amount);

                        public static Gold operator checked +(Gold left, Gold right) => new(checked(left.Amount + right.Amount));

                        public static Gold operator *(Gold gold, int times) => new(gold.Amount * times);

                        public static Gold operator checked *(Gold gold, int times) => new(checked(gold.Amount * times));

                        public override string ToString() => $"{Amount} gold";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.5.d1",
                Prompt = "This should print `Bounty: 600 gold`. The compiler says **CS9025**: the checked `*` requires a matching non-checked version of the operator to also be defined.",
                BrokenCode = """
                    var reward = new Gold(150);
                    Console.WriteLine($"Bounty: {checked(reward * 4)}");

                    readonly record struct Gold(int Amount)
                    {
                        public static Gold operator checked *(Gold gold, int times) => new(checked(gold.Amount * times));

                        public override string ToString() => $"{Amount} gold";
                    }
                    """,
                ExpectedOutput = "Bounty: 600 gold",
                Hint = "Every checked operator has a regular partner with the same parameters, for code that isn't checked.",
                Solution = """
                    var reward = new Gold(150);
                    Console.WriteLine($"Bounty: {checked(reward * 4)}");

                    readonly record struct Gold(int Amount)
                    {
                        public static Gold operator *(Gold gold, int times) => new(gold.Amount * times);

                        public static Gold operator checked *(Gold gold, int times) => new(checked(gold.Amount * times));

                        public override string ToString() => $"{Amount} gold";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.11.5.d2",
                Prompt = "The animation counter is meant to wrap round like a clock, so this should print frames 255, 0, 1 and 2. It prints `Frame 255`, then stops with **System.OverflowException: Arithmetic operation resulted in an overflow.**",
                BrokenCode = """
                    var frame = new FrameCount(254);
                    for (int i = 0; i < 4; i++)
                    {
                        frame++;
                        Console.WriteLine(frame);
                    }

                    readonly record struct FrameCount(byte Value)
                    {
                        public static FrameCount operator ++(FrameCount count) => new(checked((byte)(count.Value + 1)));

                        public static FrameCount operator checked ++(FrameCount count) => new(checked((byte)(count.Value + 1)));

                        public override string ToString() => $"Frame {Value}";
                    }
                    """,
                ExpectedOutput = "Frame 255\nFrame 0\nFrame 1\nFrame 2",
                Hint = "This code isn't checked, so the regular ++ runs. The regular operator shouldn't throw: that's the checked one's job.",
                Solution = """
                    var frame = new FrameCount(254);
                    for (int i = 0; i < 4; i++)
                    {
                        frame++;
                        Console.WriteLine(frame);
                    }

                    readonly record struct FrameCount(byte Value)
                    {
                        public static FrameCount operator ++(FrameCount count) => new((byte)(count.Value + 1));

                        public static FrameCount operator checked ++(FrameCount count) => new(checked((byte)(count.Value + 1)));

                        public override string ToString() => $"Frame {Value}";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Where does `checked` go in a checked operator's declaration?",
                null,
                ["After operator: public static Gold operator checked +(...)", "Before public: checked public static Gold operator +(...)", "After the parameters", "In place of static"],
                0,
                "The keyword sits between operator and the symbol, or between operator and the target type for an explicit conversion."),
            new QuizQuestion(
                "A type has both `+` and `checked +`. Which runs for `total = a + b;` in an ordinary method?",
                null,
                ["The regular +", "The checked +", "Both, one after the other", "Whichever was declared first"],
                0,
                "Code is unchecked by default, so it uses the regular operator. Only code written inside checked uses the checked one."),
            new QuizQuestion(
                "Is the body of a checked operator automatically checked?",
                null,
                ["No: write checked(...) inside it yourself", "Yes: the keyword makes the whole body checked", "Only when it's called from a checked block", "Only for + and -"],
                0,
                "The keyword in the declaration decides when the operator is chosen. The body keeps the context around it, which is unchecked by default."),
            new QuizQuestion(
                "Which of these can't have a checked version?",
                null,
                ["An implicit conversion", "Binary *", "Unary -", "An explicit conversion"],
                0,
                "Implicit conversions should never fail, so they have no checked form. Of this unit's operators, +, -, *, /, unary -, ++, -- and explicit conversions can."),
            new QuizQuestion(
                "A method called from inside a `checked` block uses `+` on your type. Which `+` runs?",
                null,
                ["Whichever the method's own code asks for: checked only covers the text inside its brackets", "Always the checked one", "Always the regular one, even if the method writes checked", "The compiler reports an error"],
                0,
                "checked works on the code you can see inside it. Calls from there run whatever their own bodies say."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.5.c1", "What's a checked operator?", "A second version of +, -, *, /, unary -, ++, -- or an explicit conversion, written operator checked +. Code inside checked uses it, and it should throw on overflow."),
            new RecapCard("2.11.5.c2", "What must a checked operator have beside it?", "The regular version, with the same parameters and return type (CS9025). Ordinary code uses that one, and it shouldn't throw."),
            new RecapCard("2.11.5.c3", "Is a checked operator's body checked?", "No. The keyword only decides when it's chosen, so write checked(...) inside the body."),
        ],
    };

    private static LessonContent WhenNotToOverload() => new()
    {
        LessonId = "2.11.6",
        Concept = """
            This unit gave you operators, conversions and indexers. Each one replaces a method name with a symbol, and that's the risk: a name explains itself, and a symbol relies on the reader already knowing what it means. Overloading pays off when the meaning is obvious, and does harm when it isn't.

            Think of road signs. A stop sign means stop everywhere. Repaint one to mean "speed up here" and you'll cause crashes, however clever your reason. Operators are signs every programmer already reads one way.

            **Overload only when every reader would guess the meaning.** `purse + reward` is obviously more gold. `hero + sword` might equip it, compare it or sell it: write `hero.Equip(sword)`. The same goes for `party - bram` (dismiss him? defeat him?) and `quest * 2`. If you'd have to explain the symbol, use a name.

            **Keep the usual maths true.** Readers rely on rules they learned at school:

            - For number-like types, `a + b` and `b + a` give the same answer. (Joining strings is the famous exception, and everyone already knows it.)
            - `a == b`, `a.Equals(b)` and `GetHashCode` all agree (lesson 2.10.4).
            - `<`, `<=`, `>` and `>=` agree with each other and with `CompareTo`.
            - An operator never changes its operands (lesson 2.11.1).

            If your operation can't keep these promises, it isn't really `+` or `==`.

            **No surprises inside.** Operators and indexers should be quick, and free of side effects: no printing, no saving files, no rolling dice. Reading `bag[2]` twice should give the same item twice. `dice[20]` that rolls a twenty-sided die breaks that promise; `dice.Roll(20)` says what happens.

            **Implicit conversions are the riskiest of all.** They run where nobody sees them, so they must never lose information or fail (lesson 2.11.2). An implicit conversion to `int` also lets every `int` operator work on your type, including meaningless ones: `level * level`, `level / 3`, `level << 2`.

            **Extensions spread.** An extension on a common type is visible everywhere it's in scope. An extension indexer on `int` makes every `int` in the program look indexable. Extend the narrowest type you can, or wrap the value in a small type of your own.

            **Give every operator a name too.** .NET's design guidelines ask for a named method beside each operator: `TimeSpan` has both `+` and `Add`, and `DateTime` has both `-` and `Subtract`. A named version can be found by searching, and other .NET languages without operator syntax can call it.

            **What .NET left out.** `DateTime + TimeSpan` moves a date along, and `DateTime - DateTime` gives the time between. `DateTime + DateTime` doesn't exist, because adding two dates means nothing, so trying it is a compile error. Leaving an operator out is a design decision too.
            """,
        UnderTheHood = """
            **A symbol is a method you can't see the name of.** `a + b` is a call to `op_Addition` (lesson 2.11.1), and `bag[2]` a call to `get_Item` (lesson 2.11.3). Anything a method can do, an operator can do too, including slow work, exceptions and side effects. The difference is that a reader skimming `total = a + b` assumes it's cheap arithmetic, and won't think to check.

            **Overload resolution adds to the surprise.** The compiler picks among your operators, the built-in ones, and any reached through implicit conversions. One implicit conversion can make code compile that you never meant to support, and with a few of them, it can make the compiler choose a different operator than the one you expected. Fewer implicit conversions means fewer surprises.

            **Operators don't take part in inheritance.** They're static, so they're chosen by the types the compiler sees, not by the object at run time (lesson 2.10.4 showed this with `==`). A derived class can't override its base class's `+`. When behaviour needs to vary by type, a virtual method (lesson 2.6.4) is the tool.

            **Records do the risky part for you.** The operators people most often get wrong are `==` and `!=`, because they must agree with `Equals` and `GetHashCode`. Records write all four together (lesson 2.9.8), so for a type that's mostly data, a record is safer than writing them by hand.

            **Why named twins help.** The guideline comes from .NET's early days, when it was built for several languages at once, some without operator overloading. Today it still helps whenever the operation needs an extra argument, such as a rounding mode, which a symbol can't take.
            """,
        Examples =
        [
            new WorkedExample(
                "An operator where it fits, a method where it doesn't",
                """
                var ayla = new Hero("Ayla", new Stats(12, 8, 10));
                ayla.Equip(new Item("Iron cap", new Stats(0, 0, 3)));
                ayla.Equip(new Item("Ember blade", new Stats(5, 2, 0)));

                Console.WriteLine($"{ayla.Name} wears {ayla.GearList}");
                Console.WriteLine($"Fighting stats: {ayla.Total}");

                readonly record struct Stats(int Might, int Finesse, int Vigour)
                {
                    public static Stats operator +(Stats left, Stats right) =>
                        new(left.Might + right.Might, left.Finesse + right.Finesse, left.Vigour + right.Vigour);

                    public override string ToString() => $"Might {Might}, Finesse {Finesse}, Vigour {Vigour}";
                }

                record Item(string Name, Stats Bonus);

                class Hero(string name, Stats baseStats)
                {
                    private Stats _bonus;

                    public string Name { get; } = name;

                    public string GearList { get; private set; } = "nothing";

                    public Stats Total => baseStats + _bonus;

                    public void Equip(Item item)
                    {
                        _bonus += item.Bonus;
                        GearList = GearList == "nothing" ? item.Name : $"{GearList}, {item.Name}";
                    }
                }
                """,
                """
                It prints:

                ```
                Ayla wears Iron cap, Ember blade
                Fighting stats: Might 17, Finesse 10, Vigour 13
                ```

                - Stats plus stats is obviously more stats, so `Stats` has a `+`, and `Total` reads like the sum it is.
                - Equipping changes the hero, records the gear, and could one day fail when a slot is taken. That's work with a name: `Equip`.
                - `ayla + blade` could have done the same job, but a reader would have to open `Hero` to find out what it meant.

                Try writing what `ayla + new Item(...)` should mean if a slot were already full. If you can't say it in one word, the operator was never a good fit.
                """),
            new WorkedExample(
                "What .NET chose for dates",
                """
                var dawn = new DateTime(2026, 3, 14, 6, 0, 0);
                var march = TimeSpan.FromHours(9.5);
                var arrival = dawn + march;

                Console.WriteLine($"Leave at {dawn:HH:mm}, arrive at {arrival:HH:mm}");
                Console.WriteLine($"The road took {arrival - dawn}");
                Console.WriteLine($"Same, by name: {dawn.Add(march):HH:mm}");
                """,
                """
                It prints:

                ```
                Leave at 06:00, arrive at 15:30
                The road took 09:30:00
                Same, by name: 15:30
                ```

                - `DateTime + TimeSpan` moves a moment along: a date plus a length of time is a later date.
                - `DateTime - DateTime` gives the `TimeSpan` between them.
                - `Add` is the named twin of `+`, so code without operators, or with extra needs, can do the same thing.

                Try `dawn + arrival`. It doesn't compile: adding two dates means nothing, so .NET's designers left that operator out on purpose.
                """),
            new WorkedExample(
                "A conversion that opens every door",
                """
                var ayla = new Level(12);
                var bram = new Level(9);

                Console.WriteLine($"Levels apart: {ayla - bram}");
                Console.WriteLine($"Nonsense that compiles: {ayla * bram}");

                readonly record struct Level(int Value)
                {
                    public static implicit operator int(Level level) => level.Value;
                }
                """,
                """
                It prints:

                ```
                Levels apart: 3
                Nonsense that compiles: 108
                ```

                - `Level` has no operators, so both lines use `int`'s, turning each level into an `int` first.
                - The difference between two levels means something. The product of two levels means nothing, but the implicit conversion lets it through without a murmur.

                Change `implicit` to `explicit` and both lines stop compiling. Then add only what makes sense: an `operator -` returning the `int` difference, and casts where a level really should become a number.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Mood(3);
                var b = new Mood(5);
                Console.WriteLine(a + b == b + a);

                readonly record struct Mood(int Value)
                {
                    public static Mood operator +(Mood left, Mood right) => new(left.Value * 2 + right.Value);
                }
                """,
                "What does this print?",
                ["False", "True", "An error: Mood has no ==", "Error: records can't use =="],
                0,
                "a + b is 3 × 2 + 5 = 11, but b + a is 5 × 2 + 3 = 13. This + breaks a rule every reader relies on."),
            new PredictQuestion(
                """
                var level = new Level(5);
                Console.WriteLine(level << 2);

                readonly record struct Level(int Value)
                {
                    public static implicit operator int(Level level) => level.Value;
                }
                """,
                "What does this print?",
                ["20", "An error: Level has no <<", "5", "7"],
                0,
                "The implicit conversion lets the int shift operator in: 5 << 2 is 20. Nobody meant levels to be shifted, but it compiles."),
            new PredictQuestion(
                """
                var dawn = new DateTime(2026, 3, 14, 6, 0, 0);
                var dusk = new DateTime(2026, 3, 14, 18, 0, 0);
                Console.WriteLine(dusk - dawn);
                """,
                "What does this print?",
                ["12:00:00", "An error: dates can't be subtracted", "18:00:00", "-12:00:00"],
                0,
                "DateTime - DateTime means something, the time between them, so .NET defines it. It returns a TimeSpan, printed as hours, minutes and seconds."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Recruit, don't add",
                Prompt = "`party + \"Bram\"` hides what happens. Replace the operator with a method, `public Party Recruit(string name)`, that returns a new party with the name added, and call it as `party.Recruit(\"Bram\")`. It should print `Party: Ayla, Bram, Isolde`.",
                StarterCode = """
                    var party = new Party(["Ayla"]);
                    party = party + "Bram";
                    party = party + "Isolde";
                    Console.WriteLine($"Party: {party}");

                    class Party(string[] members)
                    {
                        public string[] Members { get; } = members;

                        public static Party operator +(Party party, string name) => new([.. party.Members, name]);

                        public override string ToString() => string.Join(", ", Members);
                    }
                    """,
                ExpectedOutput = "Party: Ayla, Bram, Isolde",
                MustContain = ["public Party Recruit(string name)", "party.Recruit(\"Bram\")"],
                MustNotContain = ["operator"],
                Hint = "The method is an instance method, so it can use Members directly: => new([.. Members, name]);",
                Solution = """
                    var party = new Party(["Ayla"]);
                    party = party.Recruit("Bram");
                    party = party.Recruit("Isolde");
                    Console.WriteLine($"Party: {party}");

                    class Party(string[] members)
                    {
                        public string[] Members { get; } = members;

                        public Party Recruit(string name) => new([.. Members, name]);

                        public override string ToString() => string.Join(", ", Members);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A visible loss",
                Prompt = "This implicit conversion drops the fraction of a swing without a word. Make it explicit and write the cast where it's used, `(Damage)swing`. It should still print `You hit for 17 damage`.",
                StarterCode = """
                    double swing = 17.8;
                    Damage hit = swing;
                    Console.WriteLine($"You hit for {hit}");

                    readonly record struct Damage(int Amount)
                    {
                        public static implicit operator Damage(double raw) => new((int)raw);

                        public override string ToString() => $"{Amount} damage";
                    }
                    """,
                ExpectedOutput = "You hit for 17 damage",
                MustContain = ["explicit operator Damage(double raw)", "(Damage)swing"],
                MustNotContain = ["implicit"],
                Hint = "Swap one keyword, then follow the compiler's CS0266 to the line that needs the cast.",
                Solution = """
                    double swing = 17.8;
                    Damage hit = (Damage)swing;
                    Console.WriteLine($"You hit for {hit}");

                    readonly record struct Damage(int Amount)
                    {
                        public static explicit operator Damage(double raw) => new((int)raw);

                        public override string ToString() => $"{Amount} damage";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Equip, don't add",
                Prompt = "This `+` changes the hero it's given, which an operator should never do. Replace it with a method, `public void Equip(Item item)`, that adds the item's might and counts it, and call `ayla.Equip(...)` for each item. It should print `Ayla has +8 might from 2 items`.",
                StarterCode = """
                    var ayla = new Hero("Ayla");
                    ayla = ayla + new Item("Iron cap", 3);
                    ayla = ayla + new Item("Ember blade", 5);
                    Console.WriteLine($"{ayla.Name} has +{ayla.BonusMight} might from {ayla.ItemCount} items");

                    record Item(string Name, int Might);

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public int BonusMight { get; private set; }

                        public int ItemCount { get; private set; }

                        public static Hero operator +(Hero hero, Item item)
                        {
                            hero.BonusMight += item.Might;
                            hero.ItemCount++;
                            return hero;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla has +8 might from 2 items",
                MustContain = ["public void Equip(Item item)", "ayla.Equip("],
                MustNotContain = ["operator"],
                Hint = "Equip changes the hero, so it's a void instance method: BonusMight += item.Might; ItemCount++;. The calls no longer need ayla = in front.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    ayla.Equip(new Item("Iron cap", 3));
                    ayla.Equip(new Item("Ember blade", 5));
                    Console.WriteLine($"{ayla.Name} has +{ayla.BonusMight} might from {ayla.ItemCount} items");

                    record Item(string Name, int Might);

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public int BonusMight { get; private set; }

                        public int ItemCount { get; private set; }

                        public void Equip(Item item)
                        {
                            BonusMight += item.Might;
                            ItemCount++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e4",
                Tier = ExerciseTier.Core,
                Title = "A named twin",
                Prompt = "`Coins.Add(purse, reward)` is error **CS0117**: 'Coins' does not contain a definition for 'Add'. Give `+` its named twin, as .NET's own types do: `public static Coins Add(Coins left, Coins right) => left + right;`. It should print `325 silver` twice.",
                StarterCode = """
                    var purse = new Coins(250);
                    var reward = new Coins(75);
                    Console.WriteLine(purse + reward);
                    Console.WriteLine(Coins.Add(purse, reward));

                    readonly record struct Coins(int Silver)
                    {
                        public static Coins operator +(Coins left, Coins right) => new(left.Silver + right.Silver);

                        public override string ToString() => $"{Silver} silver";
                    }
                    """,
                ExpectedOutput = "325 silver\n325 silver",
                MustContain = ["public static Coins Add(Coins left, Coins right) => left + right;"],
                Hint = "Let the method call the operator, so the maths lives in one place.",
                Solution = """
                    var purse = new Coins(250);
                    var reward = new Coins(75);
                    Console.WriteLine(purse + reward);
                    Console.WriteLine(Coins.Add(purse, reward));

                    readonly record struct Coins(int Silver)
                    {
                        public static Coins operator +(Coins left, Coins right) => new(left.Silver + right.Silver);

                        public static Coins Add(Coins left, Coins right) => left + right;

                        public override string ToString() => $"{Silver} silver";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Close the door",
                Prompt = """
                    The implicit conversion to `int` lets `ayla * bram` compile, which means nothing. Make the conversion explicit, and add the one operator that does make sense: `public static int operator -(Level left, Level right)`, the number of levels between them. It should print:

                    ```
                    Levels apart: 3
                    Health from levels: 168
                    ```
                    """,
                StarterCode = """
                    var ayla = new Level(12);
                    var bram = new Level(9);
                    Console.WriteLine($"Levels apart: {ayla - bram}");
                    Console.WriteLine($"Health from levels: {(int)ayla * 14}");

                    readonly record struct Level(int Value)
                    {
                        public static implicit operator int(Level level) => level.Value;
                    }
                    """,
                ExpectedOutput = "Levels apart: 3\nHealth from levels: 168",
                MustContain = ["explicit operator int(Level level)", "operator -(Level left, Level right)"],
                MustNotContain = ["implicit"],
                Hint = "An operator can return a different type from its operands: two levels in, an int out. The second line already has its cast.",
                Solution = """
                    var ayla = new Level(12);
                    var bram = new Level(9);
                    Console.WriteLine($"Levels apart: {ayla - bram}");
                    Console.WriteLine($"Health from levels: {(int)ayla * 14}");

                    readonly record struct Level(int Value)
                    {
                        public static explicit operator int(Level level) => level.Value;

                        public static int operator -(Level left, Level right) => left.Value - right.Value;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Equal one way, unequal the other",
                Prompt = """
                    This `==` says two runes with the same name are equal, but `Equals` still compares references, so it disagrees. Don't patch the pair by hand: make `Rune` a positional record, `record Rune(string Name);`, which writes `==`, `!=`, `Equals` and `GetHashCode` so they all agree. It should print:

                    ```
                    a == b: True
                    a.Equals(b): True
                    ```
                    """,
                StarterCode = """
                    var a = new Rune("Ember");
                    var b = new Rune("Ember");
                    Console.WriteLine($"a == b: {a == b}");
                    Console.WriteLine($"a.Equals(b): {a.Equals(b)}");

                    class Rune(string name)
                    {
                        public string Name { get; } = name;

                        public static bool operator ==(Rune left, Rune right) => left.Name == right.Name;

                        public static bool operator !=(Rune left, Rune right) => !(left == right);
                    }
                    """,
                ExpectedOutput = "a == b: True\na.Equals(b): True",
                MustContain = ["record Rune(string Name);"],
                MustNotContain = ["operator =="],
                Hint = "The whole class becomes one line. Its property, constructor and equality are all written for you.",
                Solution = """
                    var a = new Rune("Ember");
                    var b = new Rune("Ember");
                    Console.WriteLine($"a == b: {a == b}");
                    Console.WriteLine($"a.Equals(b): {a.Equals(b)}");

                    record Rune(string Name);
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "An extension too wide",
                Prompt = """
                    This extension indexer works, but it's on `int`, so every `int` in the program now looks indexable: `level[3]` and `gold[0]` would compile too. Delete the extension and wrap the bits in a type of their own, `readonly record struct Waystones(int Bits)`, with an ordinary indexer, `public bool this[int index]`. It should print:

                    ```
                    Emberwick: found
                    Ashford: unknown
                    Greywater: found
                    ```
                    """,
                StarterCode = """
                    int found = 0b_0101;
                    string[] names = ["Emberwick", "Ashford", "Greywater"];

                    for (int i = 0; i < names.Length; i++)
                    {
                        string mark = found[i] ? "found" : "unknown";
                        Console.WriteLine($"{names[i]}: {mark}");
                    }

                    static class BitIndexing
                    {
                        extension(int bits)
                        {
                            public bool this[int index] => (bits & (1 << index)) != 0;
                        }
                    }
                    """,
                ExpectedOutput = "Emberwick: found\nAshford: unknown\nGreywater: found",
                MustContain = ["record struct Waystones(int Bits)", "public bool this[int index]"],
                MustNotContain = ["extension("],
                Hint = "The first line becomes var found = new Waystones(0b_0101);. Inside the record struct, the indexer uses Bits.",
                Solution = """
                    var found = new Waystones(0b_0101);
                    string[] names = ["Emberwick", "Ashford", "Greywater"];

                    for (int i = 0; i < names.Length; i++)
                    {
                        string mark = found[i] ? "found" : "unknown";
                        Console.WriteLine($"{names[i]}: {mark}");
                    }

                    readonly record struct Waystones(int Bits)
                    {
                        public bool this[int index] => (Bits & (1 << index)) != 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Redesign a clever hero",
                Prompt = """
                    Someone made `Hero` "clever": `-` deals damage, `+` drinks a potion, `*` gains levels, and an implicit conversion turns a hero into its health. Replace every operator and the conversion with named methods, each returning a changed copy with `this with { ... }`:

                    - `public Hero TakeDamage(int damage)`, which never takes health below 0.
                    - `public Hero Drink(Potion potion)`.
                    - `public Hero GainLevels(int levels)`.

                    Then rewrite the program to use them, and compare `ayla.Health` where the conversion was used. It should print:

                    ```
                    Hero { Name = Ayla, Health = 105, Level = 3 }
                    Needs rest
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 120);
                    ayla = ayla - 45;
                    ayla = ayla + new Potion(30);
                    ayla = ayla * 2;
                    Console.WriteLine(ayla);
                    Console.WriteLine(ayla < 110 ? "Needs rest" : "Ready");

                    record Potion(int Heal);

                    record Hero(string Name, int Health, int Level = 1)
                    {
                        public static Hero operator -(Hero hero, int damage) => hero with { Health = hero.Health - damage };

                        public static Hero operator +(Hero hero, Potion potion) => hero with { Health = hero.Health + potion.Heal };

                        public static Hero operator *(Hero hero, int levels) => hero with { Level = hero.Level + levels };

                        public static implicit operator int(Hero hero) => hero.Health;
                    }
                    """,
                ExpectedOutput = "Hero { Name = Ayla, Health = 105, Level = 3 }\nNeeds rest",
                MustContain = ["public Hero TakeDamage(int damage)", "public Hero Drink(Potion potion)", "public Hero GainLevels(int levels)", "ayla.Health < 110"],
                MustNotContain = ["operator"],
                Hint = "Inside a record, this with { Health = Math.Max(0, Health - damage) } makes a copy with one property changed. 120 - 45 + 30 is 105.",
                Solution = """
                    var ayla = new Hero("Ayla", 120);
                    ayla = ayla.TakeDamage(45);
                    ayla = ayla.Drink(new Potion(30));
                    ayla = ayla.GainLevels(2);
                    Console.WriteLine(ayla);
                    Console.WriteLine(ayla.Health < 110 ? "Needs rest" : "Ready");

                    record Potion(int Heal);

                    record Hero(string Name, int Health, int Level = 1)
                    {
                        public Hero TakeDamage(int damage) => this with { Health = Math.Max(0, Health - damage) };

                        public Hero Drink(Potion potion) => this with { Health = Health + potion.Heal };

                        public Hero GainLevels(int levels) => this with { Level = Level + levels };
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.6.d1",
                Prompt = "The price and the purse are both 250 silver, so this should print `You can afford it.`. It prints `Not enough silver.`: the `<=` operator doesn't keep its own promise.",
                BrokenCode = """
                    var price = new Coins(250);
                    var purse = new Coins(250);
                    Console.WriteLine(price <= purse ? "You can afford it." : "Not enough silver.");

                    readonly record struct Coins(int Silver)
                    {
                        public static bool operator <=(Coins left, Coins right) => left.Silver < right.Silver;

                        public static bool operator >=(Coins left, Coins right) => left.Silver >= right.Silver;
                    }
                    """,
                ExpectedOutput = "You can afford it.",
                Hint = "Read the <= operator's body. Does it say what its name says?",
                Solution = """
                    var price = new Coins(250);
                    var purse = new Coins(250);
                    Console.WriteLine(price <= purse ? "You can afford it." : "Not enough silver.");

                    readonly record struct Coins(int Silver)
                    {
                        public static bool operator <=(Coins left, Coins right) => left.Silver <= right.Silver;

                        public static bool operator >=(Coins left, Coins right) => left.Silver >= right.Silver;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.11.6.d2",
                Prompt = "Reading the same shelf twice should give the same book, so this should print `First book: Atlas` and `First book again: Atlas`. The second line says `Bestiary`: the indexer changes the shelf each time it's read.",
                BrokenCode = """
                    var shelf = new Shelf();
                    Console.WriteLine($"First book: {shelf[0]}");
                    Console.WriteLine($"First book again: {shelf[0]}");

                    class Shelf
                    {
                        private int _reads;
                        private readonly string[] _books = ["Atlas", "Bestiary", "Cookbook"];

                        public string this[int index] => _books[(index + _reads++) % _books.Length];
                    }
                    """,
                ExpectedOutput = "First book: Atlas\nFirst book again: Atlas",
                Hint = "An indexer is a lookup. Remove the counter, and return the book at the index and nothing else.",
                Solution = """
                    var shelf = new Shelf();
                    Console.WriteLine($"First book: {shelf[0]}");
                    Console.WriteLine($"First book again: {shelf[0]}");

                    class Shelf
                    {
                        private readonly string[] _books = ["Atlas", "Bestiary", "Cookbook"];

                        public string this[int index] => _books[index];
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which is a good candidate for an operator?",
                null,
                ["Adding two amounts of gold", "Adding a sword to a hero", "Multiplying a quest by 2", "Subtracting a companion from a party"],
                0,
                "Gold plus gold has one obvious meaning. The others could mean several things, so they need method names."),
            new QuizQuestion(
                "Why doesn't `DateTime` have a `+` for two dates?",
                null,
                ["Adding two dates means nothing, so it was left out on purpose", "It was forgotten", "Dates are reference types", "Because DateTime - DateTime already exists"],
                0,
                "DateTime + TimeSpan and DateTime - DateTime mean something. DateTime + DateTime doesn't, so it doesn't compile."),
            new QuizQuestion(
                "What's wrong with an indexer that rolls a die, like `dice[20]`?",
                null,
                ["Readers expect a lookup: the same index should give the same answer each time", "Indexers can't return an int", "Indexers can't use Random", "Nothing, as long as Random is seeded"],
                0,
                "Square brackets promise a quick lookup with no side effects. A roll belongs in a method such as Roll(20)."),
            new QuizQuestion(
                "Why is an implicit conversion to `int` risky?",
                null,
                ["Every int operator then works on your type, including meaningless ones", "It makes the type slower", "It stops the type being used in arrays", "int can't be a conversion target"],
                0,
                "With an implicit conversion, level * level and level << 2 compile, though neither means anything."),
            new QuizQuestion(
                "Why give an operator a named twin, like `Add` beside `+`?",
                null,
                ["It can be found by searching, and called from languages without operator syntax", "Operators can't be public without one", "The compiler needs it to build +=", "It makes the operator faster"],
                0,
                ".NET's design guidelines ask for it, and its own types follow them: TimeSpan has + and Add."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.6.c1", "When should you overload an operator?", "When every reader would guess what it does, and the usual rules still hold: no changed operands, + the same both ways round for number-like types, == agreeing with Equals. Otherwise use a named method."),
            new RecapCard("2.11.6.c2", "What do readers assume about an indexer?", "That it's a quick lookup with no side effects: reading x[2] twice gives the same thing twice."),
            new RecapCard("2.11.6.c3", "What's the risk of an implicit conversion to a number?", "Every operator of that number type starts working on yours, including ones that mean nothing."),
            new RecapCard("2.11.6.c4", "Why does .NET pair operators with named methods?", "So the operation can be found by name and used from languages without operators: TimeSpan has + and Add, DateTime has - and Subtract."),
        ],
    };
}
