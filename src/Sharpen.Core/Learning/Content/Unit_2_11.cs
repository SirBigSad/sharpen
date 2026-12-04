namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.11, Operators and indexers: giving your own types the operators, conversions and square brackets that read naturally.</summary>
internal static class Unit_2_11
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        OperatorOverloading(),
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

            **How the compiler picks one.** For `a + b`, the compiler gathers the `operator +` declarations of both operands' types, adds the built-in ones for numbers and strings, and picks the best match by overload resolution, exactly like a method call (lesson 1.9.6). If none fits, it's CS0019. The choice is made when the program compiles, from the types it can see, just like `==` (lesson 2.10.4).

            **Precedence doesn't change.** Your `*` still binds tighter than your `+`, and `+` tighter than `==`: an operator keeps the precedence and associativity of its symbol (lesson 1.4.3). `share * 4 + leftover == total` means `((share * 4) + leftover) == total`, whatever the types.

            **Compound assignment.** `purse += reward;` compiles to `purse = purse + reward;`, calling your `operator +`. For a struct or a record, that makes a new value and stores it back in the variable; the old value is simply replaced.

            **checked versions.** Since C# 11, a type can also declare a `checked` version of an arithmetic operator, which runs inside a `checked` block (lesson 1.5.5) and can throw on overflow. Lesson 2.11.5 covers it.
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
}
