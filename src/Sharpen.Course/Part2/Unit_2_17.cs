namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.17, Pattern matching in depth: the patterns from units 1.12 and 2.9 gathered and named, then type patterns in
/// every place, property and extended property patterns, positional patterns on tuples and records, list patterns with
/// slices, var and discard patterns with when clauses, and switches that cover every case without a discard, ending with
/// a command reader built from patterns. It's for someone who has just finished unit 2.16.
/// </summary>
internal static class Unit_2_17
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        PatternsSoFar(),
        TypePatterns(),
        PropertyPatterns(),
        ExtendedPropertyPatterns(),
        PositionalPatterns(),
        ListPatterns(),
        VarAndDiscardPatterns(),
        CoveringEveryCase(),
        ProjectTheCommandReader(),
    ];

    private static LessonContent PatternsSoFar() => new()
    {
        LessonId = "2.17.1",
        Concept = """
            Since lesson 1.12.3 you've been testing values against patterns: `< 25`, `"y" or "yes"`, `not 0`. Lesson 2.9.4 added types: `monster is Dragon dragon`. Testing a value against patterns like these, and picking out what you need as you go, is called **pattern matching**. This unit takes it much further, to patterns that look inside objects, tuples and arrays. They're all built from the pieces you already have, so this lesson lays those pieces out side by side, with their names, and shows that they mix freely.

            Games ask questions about the shape of a value all the time. Is the roll a 1 or a 20? Is the foe a beast of some kind? Did the player type n or north? Each question is one pattern.

            Think of a workshop wall where every tool hangs on its own hook, with its outline painted behind it. You were handed the tools one at a time. Now they hang together, and you can see what you've got.

            **The patterns so far:**

            - A **constant pattern** is a value written in the code. It matches when the value is equal to it: `20`, `"north"`, `'q'`, `Rarity.Epic`, `true` or `null`.
            - A **relational pattern** is `<`, `<=`, `>` or `>=` followed by a constant: `>= 15` matches any value of 15 or more.
            - A **logical pattern** joins or flips other patterns with `and`, `or` and `not`: `>= 1 and <= 6`, `"n" or "north"`, `not null`.
            - A **type pattern** checks the type, with or without a name: `Dragon`, or `Dragon dragon`.
            - The **discard**, `_`, matches anything at all.

            **One roll, several kinds:**

            ```
            int roll = 17;
            string result = roll switch
            {
                1 => "A fumble!",
                20 => "A critical hit!",
                >= 15 => "A solid hit.",
                >= 8 => "A glancing blow.",
                _ => "A miss.",
            };
            Console.WriteLine(result);

            if (roll is 1 or 20)
            {
                Console.WriteLine("The crowd gasps.");
            }
            ```

            ```text
            A solid hit.
            ```

            **Piece by piece:**

            - `1` and `20` are constant patterns. 17 is neither, so those arms are passed over.
            - `>= 15` is a relational pattern. 17 matches it, so result is `"A solid hit."`, and the arms below it are never tried.
            - `>= 8` needn't say "and below 15": anything of 15 or more was caught by the arm above.
            - `_` catches whatever gets that far: here, the rolls from 2 to 7.
            - `1 or 20` is a logical pattern joining two constant patterns. 17 is neither, so nothing more is printed.

            **Three places patterns go:** after `is`, which gives true or false; before the `=>` of a switch expression's arm; and after `case` in a switch statement, as in `case >= 15:`. Every kind of pattern works in all three. The discard is the one exception: on its own, `_` belongs to switch expressions, and a switch statement uses `default:` for the same job.

            **They mix.** A logical pattern can join any patterns, types included. `monster is Wolf or Bear` is true for a wolf and for a bear. `monster is not Dragon` is true for anything but a dragon. `roll is not (1 or 20)` is true for every ordinary roll.

            **The rules:**

            1. Patterns hold only values known before the program runs: values written in the code, constants made with const, and enum values. To compare with an ordinary variable, use `==`, `<` and the rest.
            2. The arms of a switch expression, and the cases of a switch statement, are tried from the top. The first one that matches wins.
            3. `not` is worked out first, then `and`, then `or`. Brackets change that.
            4. A type pattern matches its type and every type derived from it. null matches no type.
            5. `_` matches anything, so in a switch expression it goes last.

            **Common mistakes:**

            - `&&` inside a pattern, as in `roll is >= 8 && < 15`: **CS1525**, Invalid expression term '<'. Inside a pattern, the words are `and` and `or`.
            - An arm that the arms above it already cover, such as `>= 8` above `>= 15`: **CS8510**, The pattern has already been handled by a previous arm of the switch expression.
            - A value that no arm matches, with no `_` to catch it: warning **CS8509**, and a `SwitchExpressionException` if that value turns up while the program runs.
            - An ordinary variable in a pattern, as in `roll is best`. It doesn't compile, because a pattern needs a value known before the program runs.
            """,
        UnderTheHood = """
            **One tree, not a list of ifs.** A switch expression isn't tested arm by arm like an else if chain. The compiler looks at all the patterns together and builds a decision tree: a set of questions that finds the right arm while asking each one only once. For the roll, it might first ask whether the roll is 15 or more, and only then whether it's exactly 20. You never see the tree, but it's why a switch with many arms stays quick.

            **Why constants only.** The tree is built while compiling, so every value in it must be known by then. That's also what lets the compiler check your work. It can see when the tree has no path to an arm, because the arms above catch everything it would (CS8510), and when some value finds no arm at all (CS8509). An ordinary variable could hold anything, so nothing could be built or checked. Lesson 2.17.7 shows how an arm can test a variable as well.

            **Names to search for.** The names in this lesson are the ones C#'s own documentation uses. It splits one of them in two: `Dragon` alone it calls a type pattern, and `Dragon dragon`, with a name, a declaration pattern. This course calls both type patterns.

            **More to come.** The rest of this unit adds property patterns, positional patterns and list patterns. Each one holds other patterns inside it, so everything here keeps working there: a relational pattern can check a hero's health, and a logical pattern a word the player typed.
            """,
        Words =
        [
            new GlossaryWord("pattern matching", "Testing a value against patterns, with is, switch expressions and switch statements, and picking out what you need as you go."),
            new GlossaryWord("constant pattern", "A pattern that is a single value written in the code, such as 20, \"north\" or null. It matches values equal to it."),
            new GlossaryWord("relational pattern", "A pattern made of <, <=, > or >= and a constant, such as >= 15, which matches 15 and anything bigger."),
            new GlossaryWord("logical pattern", "A pattern made with and, or or not, joining or flipping other patterns, as in >= 1 and <= 6."),
        ],
        Examples =
        [
            new WorkedExample(
                "One roll, every kind",
                """
                int[] rolls = [17, 1, 9, 20, 4];

                foreach (int roll in rolls)
                {
                    string result = roll switch
                    {
                        1 => "A fumble!",
                        20 => "A critical hit!",
                        >= 15 => "A solid hit.",
                        >= 8 => "A glancing blow.",
                        _ => "A miss.",
                    };
                    Console.WriteLine($"{roll,2}: {result}");
                }
                """,
                """
                This prints:

                ```text
                17: A solid hit.
                 1: A fumble!
                 9: A glancing blow.
                20: A critical hit!
                 4: A miss.
                ```

                Each time round the loop, the switch expression tries its arms from the top. 17 passes the two constant patterns and matches `>= 15`. 1 and 20 match their constant patterns straight away. 9 is below 15 but not below 8. 4 matches nothing until the discard.

                `{roll,2}` pads each roll to two characters on the left, as in lesson 1.9.11, so the colons line up.

                **Try this:** move the `>= 8` arm above the `>= 15` arm and run it. It's CS8510: every roll of 15 or more is already 8 or more, so the `>= 15` arm could never be reached.
                """),
            new WorkedExample(
                "Types joined with or",
                """
                Monster[] camp = [new Wolf("Grey"), new Dragon("Cinder"), new Bear("Bramble"), new Bandit("Rook")];
                int beasts = 0;

                foreach (Monster monster in camp)
                {
                    string plan = monster switch
                    {
                        Dragon => "Sneak past.",
                        Wolf or Bear => "Throw it some meat.",
                        _ => "Draw your sword.",
                    };
                    Console.WriteLine($"{monster.Name}: {plan}");

                    if (monster is Wolf or Bear)
                    {
                        beasts++;
                    }
                }

                Console.WriteLine($"Beasts in the camp: {beasts}");

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }

                class Bear(string name) : Monster(name)
                {
                }

                class Dragon(string name) : Monster(name)
                {
                }

                class Bandit(string name) : Monster(name)
                {
                }
                """,
                """
                This prints:

                ```text
                Grey: Throw it some meat.
                Cinder: Sneak past.
                Bramble: Throw it some meat.
                Rook: Draw your sword.
                Beasts in the camp: 2
                ```

                `Dragon` is a type pattern without a name: the arm only needs to know the kind, not use it. `Wolf or Bear` is a logical pattern joining two type patterns, so one arm serves both beasts. The bandit is none of them and reaches the discard.

                The same pattern works after `is`: `monster is Wolf or Bear` is true for Grey and Bramble, so beasts ends at 2.

                **Try this:** add a `class Boar(string name) : Monster(name)` and a boar named Tusk to the camp. Tusk gets your sword until you add `or Boar` to both patterns.
                """),
            new WorkedExample(
                "Patterns after case",
                """
                int[] rolls = [18, 1, 6];

                foreach (int roll in rolls)
                {
                    switch (roll)
                    {
                        case >= 15:
                            Console.WriteLine("Your blade bites deep.");
                            Console.WriteLine("The wolf staggers back.");
                            break;
                        case 1 or 2:
                            Console.WriteLine("You slip on the wet stones.");
                            Console.WriteLine("The wolf circles, waiting.");
                            break;
                        default:
                            Console.WriteLine("The wolf dodges.");
                            break;
                    }
                }
                """,
                """
                This prints:

                ```text
                Your blade bites deep.
                The wolf staggers back.
                You slip on the wet stones.
                The wolf circles, waiting.
                The wolf dodges.
                ```

                When each answer is a few statements rather than one value, a switch statement is the right tool, and its cases take the same patterns: a relational pattern in `case >= 15:`, and a logical pattern in `case 1 or 2:`. `default:` does the discard's job here.

                **Try this:** add a `case 20:` that prints two lines of its own. It has to go above `case >= 15:`, or it's CS8120: that case could never be reached.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int health = 0;
                string state = health switch
                {
                    < 0 => "broken",
                    0 => "fallen",
                    < 25 => "badly hurt",
                    _ => "fine",
                };
                Console.WriteLine(state);
                """,
                "What does this print?",
                ["fallen", "badly hurt", "broken", "fine"],
                0,
                "The arms are tried from the top. 0 isn't below 0, so the first arm fails, and the constant pattern 0 matches. 0 is also below 25, but that arm is never tried."),
            new PredictQuestion(
                """
                char key = 'x';
                Console.WriteLine(key is not 'q' or 'x');
                """,
                "What does this print?",
                ["True", "False", "x", "Error CS1525"],
                0,
                "not is worked out first, so this is (not 'q') or 'x'. x isn't q, so the first half is already true. To ask \"neither q nor x\", write not ('q' or 'x')."),
            new PredictQuestion(
                """
                Monster pet = new Bear("Bramble");
                Console.WriteLine(pet is Wolf or Bear);
                Console.WriteLine(pet is not Monster);

                class Monster(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Monster(name)
                {
                }

                class Bear(string name) : Monster(name)
                {
                }
                """,
                "What does this print?",
                ["True, then False", "False, then False", "True, then True", "Error: or can't join types"],
                0,
                "The bear matches the second half of Wolf or Bear. A bear is a Monster too, because Bear is derived from Monster, so is not Monster is false."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.17.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Every roll gets a word",
                Prompt = """
                    Write a program with `int[] rolls = [1, 14, 20];`. For each roll, use a switch expression with two constant patterns and a discard: 1 gives `Fumble`, 20 gives `Critical`, and anything else `Hit`. Print each roll and its word:

                    ```text
                    1: Fumble
                    14: Hit
                    20: Critical
                    ```
                    """,
                ExpectedOutput = "1: Fumble\n14: Hit\n20: Critical",
                MustContain = [" switch", "1 =>", "20 =>", "_ =>"],
                Hint = "Inside a foreach, string word = roll switch { 1 => \"Fumble\", ... };. The discard arm goes last.",
                Solution = """
                    int[] rolls = [1, 14, 20];

                    foreach (int roll in rolls)
                    {
                        string word = roll switch
                        {
                            1 => "Fumble",
                            20 => "Critical",
                            _ => "Hit",
                        };
                        Console.WriteLine($"{roll}: {word}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.1.e2",
                Tier = ExerciseTier.Core,
                Title = "From else if to patterns",
                Prompt = """
                    This program names a hero's stamina with an else if chain. Replace the chain with one switch expression: a constant pattern for 0, relational patterns `< 25` and `< 60`, and a discard for the rest. It still prints:

                    ```text
                    0: spent
                    12: tired
                    40: steady
                    75: fresh
                    ```
                    """,
                StarterCode = """
                    int[] stamina = [0, 12, 40, 75];

                    foreach (int amount in stamina)
                    {
                        string state;
                        if (amount == 0)
                        {
                            state = "spent";
                        }
                        else if (amount < 25)
                        {
                            state = "tired";
                        }
                        else if (amount < 60)
                        {
                            state = "steady";
                        }
                        else
                        {
                            state = "fresh";
                        }

                        Console.WriteLine($"{amount}: {state}");
                    }
                    """,
                ExpectedOutput = "0: spent\n12: tired\n40: steady\n75: fresh",
                MustContain = [" switch", "< 25 =>", "_ =>"],
                MustNotContain = ["else if"],
                Hint = "string state = amount switch { 0 => \"spent\", < 25 => \"tired\", ... };. Each else if becomes one arm, in the same order.",
                Solution = """
                    int[] stamina = [0, 12, 40, 75];

                    foreach (int amount in stamina)
                    {
                        string state = amount switch
                        {
                            0 => "spent",
                            < 25 => "tired",
                            < 60 => "steady",
                            _ => "fresh",
                        };

                        Console.WriteLine($"{amount}: {state}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Yes, in any case",
                Prompt = """
                    Write a program that prints `Enter the cave? (y/n)`, reads the answer, and prints `Onward!` if it's y or yes, in any case and with any spaces round it, and `You turn back.` otherwise. Test the tidied answer with `is "y" or "yes"`. The check types `YES`, so it prints:

                    ```text
                    Enter the cave? (y/n)
                    Onward!
                    ```
                    """,
                Input = ["YES"],
                ExpectedOutput = "Enter the cave? (y/n)\nOnward!",
                MustContain = ["is \"y\" or \"yes\""],
                Hint = "Read with Console.ReadLine() ?? \"\", then Trim and ToLower it before the is.",
                Solution = """
                    Console.WriteLine("Enter the cave? (y/n)");
                    string answer = Console.ReadLine() ?? "";

                    if (answer.Trim().ToLower() is "y" or "yes")
                    {
                        Console.WriteLine("Onward!");
                    }
                    else
                    {
                        Console.WriteLine("You turn back.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Beasts and the rest",
                Prompt = """
                    Write a class `Monster` with a primary constructor taking a name, and a `Name` property, then three classes derived from it: `Wolf`, `Boar` and `Ghoul`. Keep a wolf named `Grey`, a boar named `Tusk` and a ghoul named `Mire` in a `Monster[]`. For each, a switch expression gives `a beast` for a wolf or a boar, in one arm, `Wolf or Boar`, and `undead` for anything else:

                    ```text
                    Grey is a beast.
                    Tusk is a beast.
                    Mire is undead.
                    ```
                    """,
                ExpectedOutput = "Grey is a beast.\nTusk is a beast.\nMire is undead.",
                MustContain = ["Wolf or Boar =>", "class Ghoul"],
                Hint = "Write the classes as in lesson 2.9.4, below the statements. The arms are Wolf or Boar => \"a beast\" and _ => \"undead\".",
                Solution = """
                    Monster[] foes = [new Wolf("Grey"), new Boar("Tusk"), new Ghoul("Mire")];

                    foreach (Monster foe in foes)
                    {
                        string kind = foe switch
                        {
                            Wolf or Boar => "a beast",
                            _ => "undead",
                        };
                        Console.WriteLine($"{foe.Name} is {kind}.");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Boar(string name) : Monster(name)
                    {
                    }

                    class Ghoul(string name) : Monster(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: ranks by renown",
                Prompt = """
                    Without looking back, write a method `string Rank(int renown)` that uses a switch expression: below 0 is `Outcast`, exactly 0 is `Stranger`, 1 to 99 is `Known`, written as one arm, `>= 1 and <= 99`, and anything else is `Hero`. Print the ranks for -5, 0, 40 and 250:

                    ```text
                    -5: Outcast
                    0: Stranger
                    40: Known
                    250: Hero
                    ```
                    """,
                ExpectedOutput = "-5: Outcast\n0: Stranger\n40: Known\n250: Hero",
                MustContain = ["string Rank(int renown)", ">= 1 and <= 99 =>"],
                MustNotContain = ["Console.WriteLine(\"-5"],
                Hint = "The method can be one line with =>: renown switch { < 0 => \"Outcast\", 0 => \"Stranger\", >= 1 and <= 99 => \"Known\", _ => \"Hero\" }. Loop over the four numbers and print each with its rank.",
                Solution = """
                    int[] renowns = [-5, 0, 40, 250];

                    foreach (int renown in renowns)
                    {
                        Console.WriteLine($"{renown}: {Rank(renown)}");
                    }

                    string Rank(int renown) => renown switch
                    {
                        < 0 => "Outcast",
                        0 => "Stranger",
                        >= 1 and <= 99 => "Known",
                        _ => "Hero",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.17.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Day and night",
                Prompt = """
                    Write a program that goes through the hours `[7, 19, 23]` with a switch statement whose cases are patterns. `case >= 6 and < 18:` prints two lines, the hour with `:00 The market is open.` and then `Traders call out their wares.`. `case >= 18 and < 22:` prints the hour with `:00 The inn fills up.`. `default:` prints the hour with `:00 The town sleeps.`:

                    ```text
                    7:00 The market is open.
                    Traders call out their wares.
                    19:00 The inn fills up.
                    23:00 The town sleeps.
                    ```
                    """,
                ExpectedOutput = "7:00 The market is open.\nTraders call out their wares.\n19:00 The inn fills up.\n23:00 The town sleeps.",
                MustContain = ["case >= 6 and < 18:", "case >= 18 and < 22:", "default:"],
                Hint = "switch (hour) inside a foreach. Every case, and default, ends with break.",
                Solution = """
                    int[] hours = [7, 19, 23];

                    foreach (int hour in hours)
                    {
                        switch (hour)
                        {
                            case >= 6 and < 18:
                                Console.WriteLine($"{hour}:00 The market is open.");
                                Console.WriteLine("Traders call out their wares.");
                                break;
                            case >= 18 and < 22:
                                Console.WriteLine($"{hour}:00 The inn fills up.");
                                break;
                            default:
                                Console.WriteLine($"{hour}:00 The town sleeps.");
                                break;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count the treasure",
                Prompt = """
                    A row of a dungeon map is a string: `.` is floor, `#` is wall, and `g` or `G` is gold. Write a program with `string row = "..g.#G..g#";` that goes through its characters and counts the gold with `is 'g' or 'G'`, and the floor with `is not ('#' or 'g' or 'G')`. Then print:

                    ```text
                    Gold: 3
                    Floor: 5
                    ```
                    """,
                ExpectedOutput = "Gold: 3\nFloor: 5",
                MustContain = ["is 'g' or 'G'", "is not ('#' or 'g' or 'G')"],
                MustNotContain = ["Gold: 3"],
                Hint = "foreach (char tile in row) hands you each character. Two counters, and two ifs with the patterns given.",
                Solution = """
                    string row = "..g.#G..g#";
                    int gold = 0;
                    int floor = 0;

                    foreach (char tile in row)
                    {
                        if (tile is 'g' or 'G')
                        {
                            gold++;
                        }

                        if (tile is not ('#' or 'g' or 'G'))
                        {
                            floor++;
                        }
                    }

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"Floor: {floor}");
                    """,
            },
            new Exercise
            {
                Id = "2.17.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "One round, many patterns",
                Prompt = """
                    Write classes `Monster`, with a primary constructor taking a name and a `Name` property, and `Wolf`, `Boar` and `Dragon`, derived from it. Ayla strikes three foes, a wolf named `Grey`, a boar named `Tusk` and a dragon named `Cinder`, with the rolls `[20, 7, 15]`, one roll per foe in the same order.

                    Write a method `int Damage(int roll)` with a switch expression: 1 does 0, 20 does 24, 10 or more does 12, and anything else 0. A dragon's scales halve the damage: test the foe with `is Dragon`. Print what each foe takes, then the total, then how many beasts, wolves or boars, took more than 0, tested with `is Wolf or Boar`:

                    ```text
                    Grey takes 24.
                    Tusk takes 0.
                    Cinder takes 6.
                    Total damage: 30
                    Beasts hit: 1
                    ```
                    """,
                ExpectedOutput = "Grey takes 24.\nTusk takes 0.\nCinder takes 6.\nTotal damage: 30\nBeasts hit: 1",
                MustContain = ["roll switch", "is Dragon", "is Wolf or Boar"],
                MustNotContain = ["Total damage: 30"],
                Hint = "A for loop with i gives you foes[i] and rolls[i] together. Work out the damage, halve it for a dragon with damage /= 2, then count the beast and add to the total.",
                Solution = """
                    Monster[] foes = [new Wolf("Grey"), new Boar("Tusk"), new Dragon("Cinder")];
                    int[] rolls = [20, 7, 15];
                    int total = 0;
                    int beastsHit = 0;

                    for (int i = 0; i < foes.Length; i++)
                    {
                        int damage = Damage(rolls[i]);
                        if (foes[i] is Dragon)
                        {
                            damage /= 2;
                        }

                        if (damage > 0 && foes[i] is Wolf or Boar)
                        {
                            beastsHit++;
                        }

                        total += damage;
                        Console.WriteLine($"{foes[i].Name} takes {damage}.");
                    }

                    Console.WriteLine($"Total damage: {total}");
                    Console.WriteLine($"Beasts hit: {beastsHit}");

                    int Damage(int roll) => roll switch
                    {
                        1 => 0,
                        20 => 24,
                        >= 10 => 12,
                        _ => 0,
                    };

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Boar(string name) : Monster(name)
                    {
                    }

                    class Dragon(string name) : Monster(name)
                    {
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.17.1.d1",
                Prompt = """
                    This should print each hero's state, but Sharpen reports **CS8510**: The pattern has already been handled by a previous arm of the switch expression. Put the arms in an order where every one can be reached, so it prints:

                    ```text
                    10: badly hurt
                    60: wounded
                    90: healthy
                    ```
                    """,
                BrokenCode = """
                    int[] healths = [10, 60, 90];

                    foreach (int health in healths)
                    {
                        string state = health switch
                        {
                            <= 0 => "fallen",
                            < 75 => "wounded",
                            < 25 => "badly hurt",
                            _ => "healthy",
                        };
                        Console.WriteLine($"{health}: {state}");
                    }
                    """,
                ExpectedOutput = "10: badly hurt\n60: wounded\n90: healthy",
                Hint = "Arms are tried from the top. Everything below 25 is also below 75, so which of the two has to come first?",
                Solution = """
                    int[] healths = [10, 60, 90];

                    foreach (int health in healths)
                    {
                        string state = health switch
                        {
                            <= 0 => "fallen",
                            < 25 => "badly hurt",
                            < 75 => "wounded",
                            _ => "healthy",
                        };
                        Console.WriteLine($"{health}: {state}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.17.1.d2",
                Prompt = """
                    Pressing q or x should leave the game, but x keeps you playing. The program prints `x: you keep playing.` instead of:

                    ```text
                    w: you keep playing.
                    q: you leave.
                    x: you leave.
                    ```
                    """,
                BrokenCode = """
                    char[] keys = ['w', 'q', 'x'];

                    foreach (char key in keys)
                    {
                        if (key is not 'q' or 'x')
                        {
                            Console.WriteLine($"{key}: you keep playing.");
                        }
                        else
                        {
                            Console.WriteLine($"{key}: you leave.");
                        }
                    }
                    """,
                ExpectedOutput = "w: you keep playing.\nq: you leave.\nx: you leave.",
                Hint = "not is worked out before or. Which part should not apply to?",
                Solution = """
                    char[] keys = ['w', 'q', 'x'];

                    foreach (char key in keys)
                    {
                        if (key is not ('q' or 'x'))
                        {
                            Console.WriteLine($"{key}: you keep playing.");
                        }
                        else
                        {
                            Console.WriteLine($"{key}: you leave.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is pattern matching?",
                null,
                ["Testing a value against patterns, and picking out what you need as you go", "Searching text for a word", "Copying the shape of one object onto another", "Checking that two variables hold the same object"],
                0,
                "Every is test, switch expression arm and case with a pattern is pattern matching: it asks whether a value has a certain shape."),
            new QuizQuestion(
                "Which of these is a relational pattern?",
                null,
                [">= 15", "15", "Dragon", "_"],
                0,
                "A relational pattern is <, <=, > or >= followed by a constant. 15 is a constant pattern, Dragon a type pattern and _ the discard."),
            new QuizQuestion(
                "What does this give when monster holds a Dragon?",
                "monster is Wolf or Bear",
                ["false", "true", "It doesn't compile: or can't join types", "It stops with an exception"],
                0,
                "or joins the two type patterns, so the test is true for a wolf or a bear, and false for anything else, dragons included."),
            new QuizQuestion(
                "In key is not 'q' or 'x', what is worked out first?",
                null,
                ["not 'q'", "'q' or 'x'", "Both at once", "It depends on the key"],
                0,
                "not comes first, then and, then or. So it means (not 'q') or 'x'. Brackets, as in not ('q' or 'x'), change the order."),
            new QuizQuestion(
                "Why can't a pattern hold an ordinary variable, as in roll is best?",
                null,
                ["A pattern's values must be known before the program runs, so the compiler can build and check the switch", "Variables are too slow to compare", "Patterns only work with numbers", "It works, but only inside a switch statement"],
                0,
                "The compiler turns the patterns into a decision tree while compiling. A constant or a value written in the code is fine; to compare with a variable, use == or < instead."),
        ],
        RecapCards =
        [
            new RecapCard("2.17.1.c1", "What is pattern matching?", "Testing a value against patterns, with is, switch expressions and switch statements, and picking out what you need as you go."),
            new RecapCard("2.17.1.c2", "Which kinds of pattern have you met so far?", "Constant (20), relational (>= 15), logical (and, or, not), type (Dragon or Dragon dragon) and the discard, _."),
            new RecapCard("2.17.1.c3", "Where can patterns go?", "After is, before the => of a switch expression's arm, and after case in a switch statement."),
            new RecapCard("2.17.1.c4", "In which order are not, and and or worked out?", "not first, then and, then or. Brackets change the order."),
        ],
    };

    private static LessonContent TypePatterns() => new()
    {
        LessonId = "2.17.2",
        Concept = """
            Lesson 2.9.4 brought in the **type pattern**: `monster is Dragon dragon` checks what kind of object is there, and gives you a name for it as that kind. So far it has mostly sorted monsters in an if, or in a switch expression with one value per kind. This lesson takes it further: into switch statements, where each kind gets several statements of its own; into or, where kinds share an answer; and onto values that might not be there at all.

            When the hero opens a chest, what comes out could be coins, a weapon or a potion, and each needs handling its own way. Coins go in the purse. A weapon is compared with the one in hand. A potion goes in the bag. That's a few statements for each kind, which is a switch statement's job.

            Think of the post room in a guild hall. Letters go in one tray, parcels on the shelf, and anything strange goes to the desk. The clerk looks at the shape of each delivery first, and then knows exactly what to do with it.

            **Sorting loot in a switch statement:**

            ```
            IItem[] drops = [new Coins(12), new Weapon("Iron axe", 9), new Potion("Minor tonic", 15)];
            int purse = 0;

            foreach (IItem drop in drops)
            {
                switch (drop)
                {
                    case Coins coins:
                        purse += coins.Amount;
                        Console.WriteLine($"+{coins.Amount} gold. Purse: {purse}");
                        break;
                    case Weapon weapon:
                        Console.WriteLine($"{weapon.Name}: {weapon.Damage} damage.");
                        Console.WriteLine("Better than a stick.");
                        break;
                    default:
                        Console.WriteLine($"Into the bag: {drop.Name}");
                        break;
                }
            }

            interface IItem
            {
                string Name { get; }
            }

            record Coins(int Amount) : IItem
            {
                public string Name => $"{Amount} gold";
            }

            record Weapon(string Name, int Damage) : IItem;

            record Potion(string Name, int Heal) : IItem;
            ```

            ```text
            +12 gold. Purse: 12
            Iron axe: 9 damage.
            Better than a stick.
            Into the bag: Minor tonic
            ```

            **Piece by piece:**

            - `switch (drop)` is a switch statement on drop, whose declared type is IItem. Each record keeps IItem's promise: Weapon and Potion through the Name in their brackets, and Coins through a computed property.
            - `case Coins coins:` is a type pattern after case. When the drop's runtime type is Coins, this case runs, and inside it coins holds the drop with Coins as its declared type, so `coins.Amount` works.
            - A case's name belongs to that case alone. The Weapon case can't use coins.
            - Each case ends with break, as in lesson 1.4.10.
            - `default:` takes everything else, here the potion. It only knows the drop as an IItem, so it uses Name.

            **Kinds that share an answer.** `case Weapon or Shield:` runs for either. You can't give the value a name inside an or, because the compiler couldn't tell whether it was a Weapon or a Shield. Use the variable you switched on instead: `drop.Name`.

            **Values that might not be there.** An `int?` holding a number matches the type pattern `int amount`, and amount is then a plain int. When it holds null, it doesn't match. A nullable reference works the same way: `offHand is Weapon weapon` is a null check and a name in one.

            **The rules:**

            1. `case Type name:` runs when the value's runtime type is that type, is derived from it, or, for an interface, implements it. Inside the case, name holds the value as that type.
            2. Put each type above any family or interface it belongs to, or its case can never be reached.
            3. Inside an or, write bare types, with no names.
            4. null matches no type pattern. It goes to `default:`, or to a `case null:` of its own.
            5. A nullable value type matches its plain type only when it holds a value.

            **Common mistakes:**

            - A name inside an or, as in `case Weapon gear or Shield:`: **CS8780**, A variable may not be declared within a 'not' or 'or' pattern.
            - A family above one of its members. With `case Beast beast:` above `case Wolf wolf:`, every wolf goes to the first: **CS8120**, The switch case is unreachable. It has already been handled by a previous case or it is impossible to match.
            - Using one case's name in another case: **CS0103**, The name 'coins' does not exist in the current context.
            - A case with no break at its end: **CS0163**, Control cannot fall through from one case label ('case Coins coins:') to another.
            """,
        UnderTheHood = """
            **One question to the runtime.** Every object knows its own runtime type. For `case Coins coins:`, the program asks one question: is this object a Coins, or of a type derived from one? In IL, it's a single instruction. It gives back the object if the answer is yes and null if it's no, which is exactly what the as operator does (lesson 2.9.5). If what comes back isn't null, it goes into coins and the case runs.

            **Why no names inside an or.** A name must have one declared type everywhere it's used, so the compiler knows which members it has. After `Weapon gear or Shield`, gear would be a Weapon on one path and nothing at all on the other. Rather than guess, C# refuses: CS8780. Your `if (monster is not Beast beast)` guard clause from lesson 2.9.4 is fine, because when that test is false, the value must be a beast.

            **The order of the cases.** A switch statement with type patterns is built into the same kind of decision tree as a switch expression (lesson 2.17.1), and the compiler knows the family tree of your classes. That's how it knows a Wolf case below a Beast case can never be reached: every wolf is a beast.

            **Nullable values.** An `int?` is a small value made of a bool, which says whether there's a number, and the number itself (lesson 2.5.5). `bonus is int amount` reads the bool first, and only if it's true copies the number into amount. It's HasValue and Value in one step, with no way to read Value by mistake when there isn't one.
            """,
        Examples =
        [
            new WorkedExample(
                "Opening a chest",
                """
                IItem?[] chest = [new Coins(30), null, new Potion("Minor tonic", 15), new Weapon("Ash bow", 7)];
                int purse = 0;

                foreach (IItem? drop in chest)
                {
                    switch (drop)
                    {
                        case Coins coins:
                            purse += coins.Amount;
                            Console.WriteLine($"+{coins.Amount} gold");
                            break;
                        case Potion potion:
                            Console.WriteLine($"{potion.Name}, heals {potion.Heal}.");
                            Console.WriteLine("You tuck it in your bag.");
                            break;
                        case null:
                            Console.WriteLine("Cobwebs.");
                            break;
                        default:
                            Console.WriteLine($"You take the {drop.Name}.");
                            break;
                    }
                }

                Console.WriteLine($"Purse: {purse} gold");

                interface IItem
                {
                    string Name { get; }
                }

                record Coins(int Amount) : IItem
                {
                    public string Name => $"{Amount} gold";
                }

                record Weapon(string Name, int Damage) : IItem;

                record Potion(string Name, int Heal) : IItem;
                """,
                """
                This prints:

                ```text
                +30 gold
                Cobwebs.
                Minor tonic, heals 15.
                You tuck it in your bag.
                You take the Ash bow.
                Purse: 30 gold
                ```

                The chest's array has an empty place, so its element type is `IItem?`. Each case is a type pattern, apart from `case null:`, a constant pattern for the empty place. Without it, the null would go to default, where `drop.Name` would stop the program with a NullReferenceException.

                By the time default runs here, drop can't be null: the null case has already caught that.

                **Try this:** move `case null:` below default. Nothing changes: default is always tried last, wherever it's written. Most people still write it last, so it reads in order.
                """),
            new WorkedExample(
                "Shelves for the shop",
                """
                IItem[] stall = [new Weapon("Iron axe", 9), new Potion("Minor tonic", 15), new Shield("Oak buckler", 4), new Coins(3)];

                foreach (IItem item in stall)
                {
                    string shelf = item switch
                    {
                        Weapon or Shield => "the armoury",
                        Potion => "the apothecary",
                        _ => "the counter",
                    };
                    Console.WriteLine($"{item.Name} goes to {shelf}.");
                }

                interface IItem
                {
                    string Name { get; }
                }

                record Coins(int Amount) : IItem
                {
                    public string Name => $"{Amount} gold";
                }

                record Weapon(string Name, int Damage) : IItem;

                record Shield(string Name, int Ward) : IItem;

                record Potion(string Name, int Heal) : IItem;
                """,
                """
                This prints:

                ```text
                Iron axe goes to the armoury.
                Minor tonic goes to the apothecary.
                Oak buckler goes to the armoury.
                3 gold goes to the counter.
                ```

                `Weapon or Shield` joins two bare type patterns, so the axe and the buckler share one arm. Nothing is named, because nothing needs to be: the WriteLine uses item, which every IItem has a Name for.

                **Try this:** change the first arm to `Weapon gear or Shield => gear.Name`, and the line below it to print shelf on its own. It's CS8780: a name can't be declared inside an or.
                """),
            new WorkedExample(
                "Maybe a bonus, maybe a blade",
                """
                int?[] bonuses = [5, null, 12];

                foreach (int? bonus in bonuses)
                {
                    if (bonus is int amount)
                    {
                        Console.WriteLine($"Bonus: +{amount}");
                    }
                    else
                    {
                        Console.WriteLine("No bonus.");
                    }
                }

                Weapon? offHand = null;
                string second = offHand is Weapon weapon ? weapon.Name : "an empty hand";
                Console.WriteLine($"In your other hand: {second}");

                record Weapon(string Name, int Damage);
                """,
                """
                This prints:

                ```text
                Bonus: +5
                No bonus.
                Bonus: +12
                In your other hand: an empty hand
                ```

                `bonus is int amount` is true only when the int? holds a number, and then amount is that number as a plain int, ready for sums. For the null in the middle it's false, and amount can't be used.

                offHand is a nullable reference holding null. null is no type at all, so `offHand is Weapon weapon` is false, and `?:` picks the other text. In the true part, weapon is set and safe to use.

                **Try this:** give offHand a `new Weapon("Bone knife", 4)` and run it again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                IItem drop = new Coins(5);

                switch (drop)
                {
                    case IItem item:
                        Console.WriteLine(item.Name);
                        break;
                    case Coins coins:
                        Console.WriteLine($"+{coins.Amount} gold");
                        break;
                }

                interface IItem
                {
                    string Name { get; }
                }

                record Coins(int Amount) : IItem
                {
                    public string Name => "coins";
                }
                """,
                "What happens?",
                ["Error CS8120: the Coins case can never be reached", "It prints +5 gold", "It prints coins", "Error CS8780: two names in one switch"],
                0,
                "Every Coins is an IItem, so the first case catches it before the second is tried. The compiler sees that and refuses the unreachable case. Put Coins first."),
            new PredictQuestion(
                """
                object drop = 7;
                string kind = drop switch
                {
                    string => "text",
                    int n => $"number {n}",
                    _ => "something else",
                };
                Console.WriteLine(kind);
                """,
                "What does this print?",
                ["number 7", "text", "something else", "7"],
                0,
                "The box in drop holds an int, so the first arm fails and the second matches, unboxing it into n. A type pattern works for any type, not just classes of your own."),
            new PredictQuestion(
                """
                int? bonus = null;
                Console.WriteLine(bonus is int);
                bonus = 3;
                Console.WriteLine(bonus is int);
                """,
                "What does this print?",
                ["False, then True", "True, then True", "False, then False", "Error: int? can't be tested with is"],
                0,
                "An int? matches the type pattern int only while it holds a number. With null in it, there's nothing to match."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.17.2.e1",
                Tier = ExerciseTier.Core,
                Title = "A case for potions",
                Prompt = """
                    Potions fall through to default here. Add a `case Potion potion:` above default that prints the potion's name, `heals`, its Heal, and `Into the bag.`, so the program prints:

                    ```text
                    +12 gold
                    Iron axe: 9 damage
                    Minor tonic heals 15. Into the bag.
                    ```
                    """,
                StarterCode = """
                    IItem[] drops = [new Coins(12), new Weapon("Iron axe", 9), new Potion("Minor tonic", 15)];

                    foreach (IItem drop in drops)
                    {
                        switch (drop)
                        {
                            case Coins coins:
                                Console.WriteLine($"+{coins.Amount} gold");
                                break;
                            case Weapon weapon:
                                Console.WriteLine($"{weapon.Name}: {weapon.Damage} damage");
                                break;
                            default:
                                Console.WriteLine($"Something else: {drop.Name}");
                                break;
                        }
                    }

                    interface IItem
                    {
                        string Name { get; }
                    }

                    record Coins(int Amount) : IItem
                    {
                        public string Name => $"{Amount} gold";
                    }

                    record Weapon(string Name, int Damage) : IItem;

                    record Potion(string Name, int Heal) : IItem;
                    """,
                ExpectedOutput = "+12 gold\nIron axe: 9 damage\nMinor tonic heals 15. Into the bag.",
                MustContain = ["case Potion potion:"],
                Hint = "Copy the shape of the Weapon case: the pattern, one WriteLine using potion.Name and potion.Heal, and break.",
                Solution = """
                    IItem[] drops = [new Coins(12), new Weapon("Iron axe", 9), new Potion("Minor tonic", 15)];

                    foreach (IItem drop in drops)
                    {
                        switch (drop)
                        {
                            case Coins coins:
                                Console.WriteLine($"+{coins.Amount} gold");
                                break;
                            case Weapon weapon:
                                Console.WriteLine($"{weapon.Name}: {weapon.Damage} damage");
                                break;
                            case Potion potion:
                                Console.WriteLine($"{potion.Name} heals {potion.Heal}. Into the bag.");
                                break;
                            default:
                                Console.WriteLine($"Something else: {drop.Name}");
                                break;
                        }
                    }

                    interface IItem
                    {
                        string Name { get; }
                    }

                    record Coins(int Amount) : IItem
                    {
                        public string Name => $"{Amount} gold";
                    }

                    record Weapon(string Name, int Damage) : IItem;

                    record Potion(string Name, int Heal) : IItem;
                    """,
            },
            new Exercise
            {
                Id = "2.17.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A bag of anything",
                Prompt = """
                    Write a program with `object[] finds = [12, "rusty key", 2.5, true];`. For each find, a switch expression with type patterns gives `12 gold` for an int, `a rusty key` for a string, and `something odd` for anything else. Name the int `coins` and the string `name`:

                    ```text
                    12 gold
                    a rusty key
                    something odd
                    something odd
                    ```
                    """,
                ExpectedOutput = "12 gold\na rusty key\nsomething odd\nsomething odd",
                MustContain = ["int coins =>", "string name =>"],
                MustNotContain = ["12 gold"],
                Hint = "The arms are int coins => $\"{coins} gold\", string name => $\"a {name}\" and _ => \"something odd\".",
                Solution = """
                    object[] finds = [12, "rusty key", 2.5, true];

                    foreach (object find in finds)
                    {
                        string text = find switch
                        {
                            int coins => $"{coins} gold",
                            string name => $"a {name}",
                            _ => "something odd",
                        };
                        Console.WriteLine(text);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Maybe a bonus",
                Prompt = """
                    Write a method `string Bonus(int? bonus)` that gives `+5 damage` when bonus holds 5, and `no bonus` when it's null. Test it with `bonus is int amount`. Print its answers for 5, null and 12:

                    ```text
                    +5 damage
                    no bonus
                    +12 damage
                    ```
                    """,
                ExpectedOutput = "+5 damage\nno bonus\n+12 damage",
                MustContain = ["string Bonus(int? bonus)", "is int amount"],
                Hint = "The method can be one line: bonus is int amount ? $\"+{amount} damage\" : \"no bonus\".",
                Solution = """
                    Console.WriteLine(Bonus(5));
                    Console.WriteLine(Bonus(null));
                    Console.WriteLine(Bonus(12));

                    string Bonus(int? bonus) => bonus is int amount ? $"+{amount} damage" : "no bonus";
                    """,
            },
            new Exercise
            {
                Id = "2.17.2.e4",
                Tier = ExerciseTier.Core,
                Title = "After the fight",
                Prompt = """
                    Write a class `Monster` with a primary constructor taking a name, and a `Name` property. Derive `Wolf` from it, and two classes with an extra int property: `Bandit`, with a `Purse`, and `Dragon`, with a `Hoard`. After a fight, the slain are a wolf `Grey`, a bandit `Rook` with 14 gold, and a dragon `Cinder` with 250.

                    Go through them with a switch statement. `case Dragon dragon:` adds the hoard to the gold and prints two lines; `case Bandit bandit:` adds the purse and prints one; `default:` prints that the monster had nothing. Then print the total:

                    ```text
                    Grey had nothing worth taking.
                    Rook carried 14 gold.
                    Cinder guarded a hoard of 250 gold.
                    You'll need a cart.
                    Gold looted: 264
                    ```
                    """,
                ExpectedOutput = "Grey had nothing worth taking.\nRook carried 14 gold.\nCinder guarded a hoard of 250 gold.\nYou'll need a cart.\nGold looted: 264",
                MustContain = ["case Dragon dragon:", "case Bandit bandit:", "default:"],
                MustNotContain = ["264"],
                Hint = "class Bandit(string name, int purse) : Monster(name) with public int Purse { get; } = purse;. Inside each case, add to the gold, then print.",
                Solution = """
                    Monster[] slain = [new Wolf("Grey"), new Bandit("Rook", 14), new Dragon("Cinder", 250)];
                    int gold = 0;

                    foreach (Monster monster in slain)
                    {
                        switch (monster)
                        {
                            case Dragon dragon:
                                gold += dragon.Hoard;
                                Console.WriteLine($"{dragon.Name} guarded a hoard of {dragon.Hoard} gold.");
                                Console.WriteLine("You'll need a cart.");
                                break;
                            case Bandit bandit:
                                gold += bandit.Purse;
                                Console.WriteLine($"{bandit.Name} carried {bandit.Purse} gold.");
                                break;
                            default:
                                Console.WriteLine($"{monster.Name} had nothing worth taking.");
                                break;
                        }
                    }

                    Console.WriteLine($"Gold looted: {gold}");

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Monster(name)
                    {
                    }

                    class Bandit(string name, int purse) : Monster(name)
                    {
                        public int Purse { get; } = purse;
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the shop's shelves",
                Prompt = """
                    Without looking back, write an interface `IItem` with a string `Name` property, and three positional records that implement it: `Weapon` with an int `Damage`, `Shield` with an int `Ward`, and `Potion` with an int `Heal`. Put an `Iron axe` (9), an `Oak buckler` (4) and a `Minor tonic` (15) in an `IItem[]`. A switch expression sends a weapon or a shield, in one arm, `Weapon or Shield`, to `the armoury`, a potion to `the apothecary`, and anything else to `the counter`:

                    ```text
                    Iron axe goes to the armoury.
                    Oak buckler goes to the armoury.
                    Minor tonic goes to the apothecary.
                    ```
                    """,
                ExpectedOutput = "Iron axe goes to the armoury.\nOak buckler goes to the armoury.\nMinor tonic goes to the apothecary.",
                MustContain = ["interface IItem", "Weapon or Shield =>"],
                Hint = "record Weapon(string Name, int Damage) : IItem; keeps the promise with the Name in its brackets. The arms are Weapon or Shield, Potion and _.",
                Solution = """
                    IItem[] stall = [new Weapon("Iron axe", 9), new Shield("Oak buckler", 4), new Potion("Minor tonic", 15)];

                    foreach (IItem item in stall)
                    {
                        string shelf = item switch
                        {
                            Weapon or Shield => "the armoury",
                            Potion => "the apothecary",
                            _ => "the counter",
                        };
                        Console.WriteLine($"{item.Name} goes to {shelf}.");
                    }

                    interface IItem
                    {
                        string Name { get; }
                    }

                    record Weapon(string Name, int Damage) : IItem;

                    record Shield(string Name, int Ward) : IItem;

                    record Potion(string Name, int Heal) : IItem;
                    """,
            },
            new Exercise
            {
                Id = "2.17.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From an if chain to cases",
                Prompt = """
                    This program sorts loot with an if and two else ifs, each testing a type pattern. Rewrite it as `switch (drop)` with `case Coins coins:`, `case Weapon weapon:` and `default:`, printing the same lines:

                    ```text
                    +12 gold
                    Iron axe: 9 damage
                    Into the bag: Minor tonic
                    ```
                    """,
                StarterCode = """
                    IItem[] drops = [new Coins(12), new Weapon("Iron axe", 9), new Potion("Minor tonic", 15)];

                    foreach (IItem drop in drops)
                    {
                        if (drop is Coins coins)
                        {
                            Console.WriteLine($"+{coins.Amount} gold");
                        }
                        else if (drop is Weapon weapon)
                        {
                            Console.WriteLine($"{weapon.Name}: {weapon.Damage} damage");
                        }
                        else
                        {
                            Console.WriteLine($"Into the bag: {drop.Name}");
                        }
                    }

                    interface IItem
                    {
                        string Name { get; }
                    }

                    record Coins(int Amount) : IItem
                    {
                        public string Name => $"{Amount} gold";
                    }

                    record Weapon(string Name, int Damage) : IItem;

                    record Potion(string Name, int Heal) : IItem;
                    """,
                ExpectedOutput = "+12 gold\nIron axe: 9 damage\nInto the bag: Minor tonic",
                MustContain = ["switch (drop)", "case Coins coins:", "case Weapon weapon:", "default:"],
                MustNotContain = ["else if"],
                Hint = "Each if becomes a case with the same type pattern, and the else becomes default. Don't forget a break at the end of each.",
                Solution = """
                    IItem[] drops = [new Coins(12), new Weapon("Iron axe", 9), new Potion("Minor tonic", 15)];

                    foreach (IItem drop in drops)
                    {
                        switch (drop)
                        {
                            case Coins coins:
                                Console.WriteLine($"+{coins.Amount} gold");
                                break;
                            case Weapon weapon:
                                Console.WriteLine($"{weapon.Name}: {weapon.Damage} damage");
                                break;
                            default:
                                Console.WriteLine($"Into the bag: {drop.Name}");
                                break;
                        }
                    }

                    interface IItem
                    {
                        string Name { get; }
                    }

                    record Coins(int Amount) : IItem
                    {
                        public string Name => $"{Amount} gold";
                    }

                    record Weapon(string Name, int Damage) : IItem;

                    record Potion(string Name, int Heal) : IItem;
                    """,
            },
            new Exercise
            {
                Id = "2.17.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The weapon rack",
                Prompt = """
                    Write a positional record `Weapon` with a string `Name` and an int `Damage`. The rack is `Weapon?[] rack = [new Weapon("Iron axe", 9), null, new Weapon("Ash bow", 7)];`, with an empty hook in the middle. Go through it with a for loop and a switch statement with `case Weapon weapon:` and `case null:`, numbering the hooks from 1:

                    ```text
                    Hook 1: Iron axe (9)
                    Hook 2: empty
                    Hook 3: Ash bow (7)
                    ```
                    """,
                ExpectedOutput = "Hook 1: Iron axe (9)\nHook 2: empty\nHook 3: Ash bow (7)",
                MustContain = ["case Weapon weapon:", "case null:"],
                Hint = "switch (rack[i]), and print i + 1 for the hook's number.",
                Solution = """
                    Weapon?[] rack = [new Weapon("Iron axe", 9), null, new Weapon("Ash bow", 7)];

                    for (int i = 0; i < rack.Length; i++)
                    {
                        switch (rack[i])
                        {
                            case Weapon weapon:
                                Console.WriteLine($"Hook {i + 1}: {weapon.Name} ({weapon.Damage})");
                                break;
                            case null:
                                Console.WriteLine($"Hook {i + 1}: empty");
                                break;
                        }
                    }

                    record Weapon(string Name, int Damage);
                    """,
            },
            new Exercise
            {
                Id = "2.17.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Emptying the chest",
                Prompt = """
                    Write the interface `IItem`, with a string `Name`, and three records that implement it: `Coins` with an int `Amount` and a Name of the amount followed by ` gold`, `Weapon` with a `Name` and an int `Damage`, and `Potion` with a `Name` and an int `Heal`.

                    The hero holds an `Iron axe` with 9 damage, carries 0 gold and has an empty `IItem[]` bag. The chest holds, in order: 30 coins, a `Rusty sword` (6), an `Ember blade` (14), a `Minor tonic` (15) and 5 coins. Go through it with a switch statement with `case Coins coins:`, `case Weapon weapon:` and `default:`:

                    - Coins: add them to the gold, and print `+30 gold`.
                    - A weapon: if it does more damage than the one held, swap and print `You swap your Iron axe for the Ember blade.`, and otherwise print `You leave the Rusty sword.`.
                    - Anything else: add it to the bag with a spread, and print `Into the bag: Minor tonic`.

                    Then print the gold, the weapon held and the number of items in the bag:

                    ```text
                    +30 gold
                    You leave the Rusty sword.
                    You swap your Iron axe for the Ember blade.
                    Into the bag: Minor tonic
                    +5 gold
                    Gold: 35
                    Weapon: Ember blade (14)
                    Items in the bag: 1
                    ```
                    """,
                ExpectedOutput = "+30 gold\nYou leave the Rusty sword.\nYou swap your Iron axe for the Ember blade.\nInto the bag: Minor tonic\n+5 gold\nGold: 35\nWeapon: Ember blade (14)\nItems in the bag: 1",
                MustContain = ["case Coins coins:", "case Weapon weapon:", "default:"],
                MustNotContain = ["Gold: 35"],
                Hint = "Keep Weapon held = new Weapon(\"Iron axe\", 9); and IItem[] bag = [];. In the weapon case, compare weapon.Damage with held.Damage, print, then assign held = weapon. A spread adds to the bag: bag = [.. bag, drop];.",
                Solution = """
                    IItem[] chest = [new Coins(30), new Weapon("Rusty sword", 6), new Weapon("Ember blade", 14), new Potion("Minor tonic", 15), new Coins(5)];
                    Weapon held = new Weapon("Iron axe", 9);
                    IItem[] bag = [];
                    int gold = 0;

                    foreach (IItem drop in chest)
                    {
                        switch (drop)
                        {
                            case Coins coins:
                                gold += coins.Amount;
                                Console.WriteLine($"+{coins.Amount} gold");
                                break;
                            case Weapon weapon:
                                if (weapon.Damage > held.Damage)
                                {
                                    Console.WriteLine($"You swap your {held.Name} for the {weapon.Name}.");
                                    held = weapon;
                                }
                                else
                                {
                                    Console.WriteLine($"You leave the {weapon.Name}.");
                                }

                                break;
                            default:
                                bag = [.. bag, drop];
                                Console.WriteLine($"Into the bag: {drop.Name}");
                                break;
                        }
                    }

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"Weapon: {held.Name} ({held.Damage})");
                    Console.WriteLine($"Items in the bag: {bag.Length}");

                    interface IItem
                    {
                        string Name { get; }
                    }

                    record Coins(int Amount) : IItem
                    {
                        public string Name => $"{Amount} gold";
                    }

                    record Weapon(string Name, int Damage) : IItem;

                    record Potion(string Name, int Heal) : IItem;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.17.2.d1",
                Prompt = """
                    This should send weapons and shields to the armoury, but Sharpen reports **CS8780**: A variable may not be declared within a 'not' or 'or' pattern. Fix the case so it compiles and prints:

                    ```text
                    Iron axe: the armoury
                    Oak buckler: the armoury
                    Minor tonic: the apothecary
                    ```
                    """,
                BrokenCode = """
                    IItem[] stall = [new Weapon("Iron axe", 9), new Shield("Oak buckler", 4), new Potion("Minor tonic", 15)];

                    foreach (IItem item in stall)
                    {
                        switch (item)
                        {
                            case Weapon gear or Shield:
                                Console.WriteLine($"{gear.Name}: the armoury");
                                break;
                            default:
                                Console.WriteLine($"{item.Name}: the apothecary");
                                break;
                        }
                    }

                    interface IItem
                    {
                        string Name { get; }
                    }

                    record Weapon(string Name, int Damage) : IItem;

                    record Shield(string Name, int Ward) : IItem;

                    record Potion(string Name, int Heal) : IItem;
                    """,
                ExpectedOutput = "Iron axe: the armoury\nOak buckler: the armoury\nMinor tonic: the apothecary",
                Hint = "Inside an or, write bare types. Every IItem has a Name, so the variable you switched on is enough.",
                Solution = """
                    IItem[] stall = [new Weapon("Iron axe", 9), new Shield("Oak buckler", 4), new Potion("Minor tonic", 15)];

                    foreach (IItem item in stall)
                    {
                        switch (item)
                        {
                            case Weapon or Shield:
                                Console.WriteLine($"{item.Name}: the armoury");
                                break;
                            default:
                                Console.WriteLine($"{item.Name}: the apothecary");
                                break;
                        }
                    }

                    interface IItem
                    {
                        string Name { get; }
                    }

                    record Weapon(string Name, int Damage) : IItem;

                    record Shield(string Name, int Ward) : IItem;

                    record Potion(string Name, int Heal) : IItem;
                    """,
            },
            new DebugDrill
            {
                Id = "2.17.2.d2",
                Prompt = """
                    Wolves should get a howl, but Sharpen reports **CS8120**: The switch case is unreachable. It has already been handled by a previous case or it is impossible to match. Fix it so it prints:

                    ```text
                    Grey: howl back at it.
                    Tusk: throw it some meat.
                    Cinder: run.
                    ```
                    """,
                BrokenCode = """
                    Monster[] foes = [new Wolf("Grey"), new Boar("Tusk"), new Dragon("Cinder")];

                    foreach (Monster foe in foes)
                    {
                        switch (foe)
                        {
                            case Beast beast:
                                Console.WriteLine($"{beast.Name}: throw it some meat.");
                                break;
                            case Wolf wolf:
                                Console.WriteLine($"{wolf.Name}: howl back at it.");
                                break;
                            default:
                                Console.WriteLine($"{foe.Name}: run.");
                                break;
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Beast(string name) : Monster(name)
                    {
                    }

                    class Wolf(string name) : Beast(name)
                    {
                    }

                    class Boar(string name) : Beast(name)
                    {
                    }

                    class Dragon(string name) : Monster(name)
                    {
                    }
                    """,
                ExpectedOutput = "Grey: howl back at it.\nTusk: throw it some meat.\nCinder: run.",
                Hint = "A wolf is a beast. Which case does a wolf reach first?",
                Solution = """
                    Monster[] foes = [new Wolf("Grey"), new Boar("Tusk"), new Dragon("Cinder")];

                    foreach (Monster foe in foes)
                    {
                        switch (foe)
                        {
                            case Wolf wolf:
                                Console.WriteLine($"{wolf.Name}: howl back at it.");
                                break;
                            case Beast beast:
                                Console.WriteLine($"{beast.Name}: throw it some meat.");
                                break;
                            default:
                                Console.WriteLine($"{foe.Name}: run.");
                                break;
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Beast(string name) : Monster(name)
                    {
                    }

                    class Wolf(string name) : Beast(name)
                    {
                    }

                    class Boar(string name) : Beast(name)
                    {
                    }

                    class Dragon(string name) : Monster(name)
                    {
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does case Weapon weapon: run?",
                null,
                ["When the value's runtime type is Weapon, or a type derived from it", "When the variable was declared as a Weapon", "When the value's Name is Weapon", "Always, if it's the first case"],
                0,
                "A type pattern looks at the object really there while the program runs, whatever the variable's declared type. Inside the case, weapon holds it as a Weapon."),
            new QuizQuestion(
                "Why is case Weapon gear or Shield: refused?",
                null,
                ["A name can't be declared inside an or: gear wouldn't have one known type (CS8780)", "or can't join two types", "Records can't be used in a switch statement", "gear is a keyword"],
                0,
                "Inside an or, write bare types, as in case Weapon or Shield:, and use the variable you switched on."),
            new QuizQuestion(
                "bonus is an int? holding null. What does bonus is int amount give?",
                null,
                ["false, and amount can't be used", "true, with amount set to 0", "true, with amount set to null", "It stops with an exception"],
                0,
                "A nullable value type matches its plain type only when it holds a value. With null, there's no number to put in amount."),
            new QuizQuestion(
                "Where can the name coins, from case Coins coins:, be used?",
                null,
                ["Only inside that case", "Anywhere in the switch statement", "Anywhere after the switch", "Only in the default case"],
                0,
                "A case's name belongs to that case alone. Using it in another case is CS0103."),
            new QuizQuestion(
                "In a switch statement with type cases and a default, where does a null value go?",
                null,
                ["To default, unless there's a case null:", "To the first case", "Nowhere: it stops with a NullReferenceException at the switch", "To every case"],
                0,
                "null is no type, so no type pattern matches it. A case null: catches it on purpose; otherwise default does."),
        ],
        RecapCards =
        [
            new RecapCard("2.17.2.c1", "How do you sort values by type in a switch statement?", "One case per type, such as case Coins coins:, each ending with break, most specific types first, and default: for the rest."),
            new RecapCard("2.17.2.c2", "Can you name the value in case Weapon or Shield:?", "No: a name inside an or is CS8780. Use bare types, and the variable you switched on."),
            new RecapCard("2.17.2.c3", "How do you get the number out of an int? with a pattern?", "bonus is int amount: true only when it holds a number, and amount is then a plain int."),
            new RecapCard("2.17.2.c4", "Why must case Wolf wolf: come before case Beast beast:?", "Every wolf is a beast, so below it the Wolf case could never be reached: CS8120."),
        ],
    };

    private static LessonContent PropertyPatterns() => new()
    {
        LessonId = "2.17.3",
        Concept = """
            A type pattern asks what kind of thing a value is. Just as often, the question is about what's inside it. Has the hero's health reached 0? Is this foe an elite? Is this potion strong enough to save for the boss? A **property pattern** checks an object's properties: `hero is { Health: 0 }`.

            In Emberfall's combat round, the state line tells the player what the enemy means to do next, in plain words. A foe with little health left looks for a way out; an elite winds up a heavy blow. Each of those is a question about the foe's properties, and a switch of property patterns answers them all in one place.

            Think of a wanted poster: "Red cloak. Limps. Carries a lute." The guard at the gate doesn't need a name. Anyone who matches every line on the poster is stopped, and anyone who doesn't, isn't.

            **Has the hero fallen?**

            ```
            var ayla = new Hero("Ayla", 0);

            if (ayla is { Health: 0 })
            {
                Console.WriteLine($"{ayla.Name} has fallen.");
            }

            record Hero(string Name, int Health);
            ```

            ```text
            Ayla has fallen.
            ```

            **Piece by piece:**

            - The braces hold the checks. They look like an object initializer from lesson 2.4.5, but with a colon instead of `=`: a pattern reads properties rather than setting them.
            - `Health` names a property of Hero.
            - After the colon comes the pattern the property's value must match: here `0`, a constant pattern. A pattern inside another pattern like this is a **subpattern**.
            - So the whole test means: ayla isn't null, and her Health matches 0.

            **Any subpattern.** Every pattern you know works after the colon: `{ Health: < 25 }`, `{ Name: "Ayla" or "Bram" }`, `{ Health: not 0 }`.

            **More than one property.** Separate them with commas. Every one must match, as with `and`: `{ Health: > 0, Gold: >= 100 }`.

            **A type in front.** `item is Potion { Heal: >= 50 }` first checks that item is a Potion, then checks the Heal that only potions have. Add a name after the closing brace to use it: `item is Potion { Heal: >= 50 } potion`.

            **In a switch expression:**

            ```
            string intent = foe switch
            {
                { Health: 0 } => "lies still",
                { Health: < 15 } => "looks for a way out",
                { IsElite: true } => "winds up a heavy blow",
                _ => "circles you",
            };
            ```

            **The rules:**

            1. `{ Property: pattern }` checks one property. Separate more with commas; all of them must match.
            2. Any property you can read can be checked, computed properties included.
            3. Put a type in front to check that type's properties, and a name after the braces to use the value as that type.
            4. null never matches a property pattern, so checking one can't cause a NullReferenceException. Empty braces, `{ }`, match anything that isn't null.
            5. Subpatterns follow the usual rule: values known before the program runs, never ordinary variables.

            **Common mistakes:**

            - A property the type doesn't have, or a spelling slip: **CS0117**, 'Hero' does not contain a definition for 'Helth'.
            - A property only a derived class has, checked through the base type. If monster is a Monster, `monster is { Hoard: > 100 }` is CS0117 too, because a Monster has no Hoard. Write `monster is Dragon { Hoard: > 100 }`.
            - `=` instead of `:`, as in `{ Health = 0 }`. That's how an object initializer sets a property, and it doesn't compile in a pattern.
            - A variable after the colon, as in `{ Health: < limit }`. As with every pattern, it doesn't compile.
            """,
        UnderTheHood = """
            **What it's short for.** `ayla is { Health: 0 }` works out the same as `ayla is not null && ayla.Health == 0`. The null check comes first, and && skips the rest when it fails (lesson 1.12.6). That's why a property pattern can never crash on null. `item is Potion { Heal: >= 50 } potion` is a type test first, then a read of Heal on the potion it found.

            **Reading, never changing.** A pattern only reads. A property's get can run any code (lesson 2.3.2), but a get that changed things would make patterns behave in surprising ways. Keep gets to reading and working out values, which is good practice anyway.

            **Fields too.** Despite the name, a property pattern can check a public field as well as a property. Records, and the classes in this course, use properties, so that's what you'll mostly see.

            **Since C# 8.** Property patterns arrived in C# 8, in 2019. In older code you'll meet the same checks written out with &&, and a cast or as before them.
            """,
        Words =
        [
            new GlossaryWord("subpattern", "A pattern inside another pattern, such as the >= 50 in { Heal: >= 50 }."),
        ],
        Examples =
        [
            new WorkedExample(
                "Who's still standing",
                """
                Hero[] party = [new Hero("Ayla", 0), new Hero("Bram", 34), new Hero("Corin", 0)];
                int fallen = 0;

                foreach (Hero hero in party)
                {
                    if (hero is { Health: 0 })
                    {
                        fallen++;
                        Console.WriteLine($"{hero.Name} has fallen.");
                    }
                    else
                    {
                        Console.WriteLine($"{hero.Name} fights on with {hero.Health} health.");
                    }
                }

                Console.WriteLine($"Fallen: {fallen} of {party.Length}");

                record Hero(string Name, int Health);
                """,
                """
                This prints:

                ```text
                Ayla has fallen.
                Bram fights on with 34 health.
                Corin has fallen.
                Fallen: 2 of 3
                ```

                `hero is { Health: 0 }` asks each hero the same question: is your Health 0? For Ayla and Corin it is. For Bram, 34 doesn't match the constant pattern 0, so the else runs.

                **Try this:** change the pattern to `{ Health: < 40 }`. Now Bram counts as fallen too, because 34 matches.
                """),
            new WorkedExample(
                "The foe's intent",
                """
                Foe[] foes = [new Foe("grey wolf", 0, false), new Foe("bandit", 9, false), new Foe("marsh troll", 80, true), new Foe("ghoul", 40, false), new Foe("bog lord", 12, true)];

                foreach (Foe foe in foes)
                {
                    string intent = foe switch
                    {
                        { Health: 0 } => "lies still",
                        { Health: < 15, IsElite: false } => "looks for a way out",
                        { IsElite: true } => "winds up a heavy blow",
                        _ => "circles you",
                    };
                    Console.WriteLine($"The {foe.Name} {intent}.");
                }

                record Foe(string Name, int Health, bool IsElite);
                """,
                """
                This prints:

                ```text
                The grey wolf lies still.
                The bandit looks for a way out.
                The marsh troll winds up a heavy blow.
                The ghoul circles you.
                The bog lord winds up a heavy blow.
                ```

                The second arm checks two properties, and both must match: the bandit has under 15 health and isn't an elite, so it runs. The bog lord has 12 health too, but it's an elite, so that arm fails and the next one catches it. Elites never run.

                **Try this:** take `, IsElite: false` out of the second arm. The bog lord now looks for a way out, because the arms are tried from the top.
                """),
            new WorkedExample(
                "Save it for the boss",
                """
                IItem[] bag = [new Potion("Minor tonic", 15), new Weapon("Iron axe", 9), new Potion("Ember draught", 60)];

                foreach (IItem item in bag)
                {
                    if (item is Potion { Heal: >= 50 } potion)
                    {
                        Console.WriteLine($"Save the {potion.Name} for the boss: it heals {potion.Heal}.");
                    }
                    else
                    {
                        Console.WriteLine($"{item.Name}: use it whenever.");
                    }
                }

                interface IItem
                {
                    string Name { get; }
                }

                record Potion(string Name, int Heal) : IItem;

                record Weapon(string Name, int Damage) : IItem;
                """,
                """
                This prints:

                ```text
                Minor tonic: use it whenever.
                Iron axe: use it whenever.
                Save the Ember draught for the boss: it heals 60.
                ```

                The pattern has three parts. `Potion` checks the type, `{ Heal: >= 50 }` checks a property that only potions have, and `potion` names the item as a Potion when both pass. The Minor tonic is a potion but fails the Heal check; the axe isn't a potion at all, so its Heal is never looked for.

                **Try this:** drop `Potion` from the front, leaving `item is { Heal: >= 50 } potion`. It's CS0117: an IItem has no Heal.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var wolf = new Foe("grey wolf", 15, false);
                Console.WriteLine(wolf is { Health: < 20, IsElite: true });

                record Foe(string Name, int Health, bool IsElite);
                """,
                "What does this print?",
                ["False", "True", "15", "Error: two properties need two patterns"],
                0,
                "Both properties must match. The health matches < 20, but IsElite is false, so the whole pattern fails."),
            new PredictQuestion(
                """
                Hero? nobody = null;
                Console.WriteLine(nobody is { Health: 0 });

                record Hero(string Name, int Health);
                """,
                "What does this print?",
                ["False", "True", "Nothing: it stops with a NullReferenceException", "Error CS0117"],
                0,
                "A property pattern checks for null first, and null never matches. No property is read, so nothing crashes."),
            new PredictQuestion(
                """
                var lord = new Foe("bog lord", 12, true);
                string intent = lord switch
                {
                    { Health: < 15 } => "flees",
                    { IsElite: true } => "winds up",
                    _ => "circles",
                };
                Console.WriteLine(intent);

                record Foe(string Name, int Health, bool IsElite);
                """,
                "What does this print?",
                ["flees", "winds up", "circles", "flees, then winds up"],
                0,
                "Arms are tried from the top, and the first match wins. 12 is below 15, so the first arm answers before IsElite is ever checked."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.17.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Has anyone fallen?",
                Prompt = """
                    Write a positional record `Hero` with a string `Name` and an int `Health`. Keep Ayla with 0 health and Bram with 34 in an array. For each hero, use `is { Health: 0 }` to print whether they've fallen:

                    ```text
                    Ayla has fallen.
                    Bram fights on.
                    ```
                    """,
                ExpectedOutput = "Ayla has fallen.\nBram fights on.",
                MustContain = ["is { Health: 0 }", "record Hero("],
                Hint = "Inside a foreach: if (hero is { Health: 0 }) for the fallen, else for the rest.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 0), new Hero("Bram", 34)];

                    foreach (Hero hero in party)
                    {
                        if (hero is { Health: 0 })
                        {
                            Console.WriteLine($"{hero.Name} has fallen.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} fights on.");
                        }
                    }

                    record Hero(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "2.17.3.e2",
                Tier = ExerciseTier.Core,
                Title = "From && to a pattern",
                Prompt = """
                    This program checks a foe's health with `&&`. Replace the condition with one property pattern, `foe is { Health: > 0 and < 15 }`. It still prints:

                    ```text
                    The grey wolf stays put.
                    The bandit turns to run.
                    The ghoul stays put.
                    ```
                    """,
                StarterCode = """
                    Foe[] foes = [new Foe("grey wolf", 0), new Foe("bandit", 9), new Foe("ghoul", 40)];

                    foreach (Foe foe in foes)
                    {
                        if (foe.Health > 0 && foe.Health < 15)
                        {
                            Console.WriteLine($"The {foe.Name} turns to run.");
                        }
                        else
                        {
                            Console.WriteLine($"The {foe.Name} stays put.");
                        }
                    }

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "The grey wolf stays put.\nThe bandit turns to run.\nThe ghoul stays put.",
                MustContain = ["foe is { Health: > 0 and < 15 }"],
                MustNotContain = ["&&"],
                Hint = "The subpattern after the colon is a logical pattern, joining two relational patterns with and.",
                Solution = """
                    Foe[] foes = [new Foe("grey wolf", 0), new Foe("bandit", 9), new Foe("ghoul", 40)];

                    foreach (Foe foe in foes)
                    {
                        if (foe is { Health: > 0 and < 15 })
                        {
                            Console.WriteLine($"The {foe.Name} turns to run.");
                        }
                        else
                        {
                            Console.WriteLine($"The {foe.Name} stays put.");
                        }
                    }

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "2.17.3.e3",
                Tier = ExerciseTier.Core,
                Title = "What the foe means to do",
                Prompt = """
                    Write a positional record `Foe` with a string `Name`, an int `Health` and an int `Rage`. For four foes, a grey wolf (0 health, 0 rage), a bandit (9, 40), a marsh troll (80, 100) and a ghoul (40, 20), a switch expression of property patterns picks the intent: `{ Health: 0 }` gives `lies still`, `{ Health: < 15 }` gives `looks for a way out`, `{ Rage: >= 100 }` gives `winds up a heavy blow`, and anything else `circles you`:

                    ```text
                    The grey wolf lies still.
                    The bandit looks for a way out.
                    The marsh troll winds up a heavy blow.
                    The ghoul circles you.
                    ```
                    """,
                ExpectedOutput = "The grey wolf lies still.\nThe bandit looks for a way out.\nThe marsh troll winds up a heavy blow.\nThe ghoul circles you.",
                MustContain = ["{ Health: 0 } =>", "{ Health: < 15 } =>", "{ Rage: >= 100 } =>"],
                Hint = "string intent = foe switch { { Health: 0 } => \"lies still\", ... };. Each arm is a property pattern, in the order given, with _ last.",
                Solution = """
                    Foe[] foes = [new Foe("grey wolf", 0, 0), new Foe("bandit", 9, 40), new Foe("marsh troll", 80, 100), new Foe("ghoul", 40, 20)];

                    foreach (Foe foe in foes)
                    {
                        string intent = foe switch
                        {
                            { Health: 0 } => "lies still",
                            { Health: < 15 } => "looks for a way out",
                            { Rage: >= 100 } => "winds up a heavy blow",
                            _ => "circles you",
                        };
                        Console.WriteLine($"The {foe.Name} {intent}.");
                    }

                    record Foe(string Name, int Health, int Rage);
                    """,
            },
            new Exercise
            {
                Id = "2.17.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Potions for the boss",
                Prompt = """
                    Write an interface `IItem` with a string `Name`, and records `Potion`, with an int `Heal`, and `Weapon`, with an int `Damage`, that implement it. The bag holds a `Minor tonic` (15), an `Iron axe` (9), an `Ember draught` (60) and a `Healing salve` (50). Print only the potions that heal 50 or more, found with `is Potion { Heal: >= 50 } potion`:

                    ```text
                    Save the Ember draught: it heals 60.
                    Save the Healing salve: it heals 50.
                    ```
                    """,
                ExpectedOutput = "Save the Ember draught: it heals 60.\nSave the Healing salve: it heals 50.",
                MustContain = ["is Potion { Heal: >= 50 } potion"],
                Hint = "Inside the foreach, one if with the pattern given. Use potion.Name and potion.Heal in the WriteLine.",
                Solution = """
                    IItem[] bag = [new Potion("Minor tonic", 15), new Weapon("Iron axe", 9), new Potion("Ember draught", 60), new Potion("Healing salve", 50)];

                    foreach (IItem item in bag)
                    {
                        if (item is Potion { Heal: >= 50 } potion)
                        {
                            Console.WriteLine($"Save the {potion.Name}: it heals {potion.Heal}.");
                        }
                    }

                    interface IItem
                    {
                        string Name { get; }
                    }

                    record Potion(string Name, int Heal) : IItem;

                    record Weapon(string Name, int Damage) : IItem;
                    """,
            },
            new Exercise
            {
                Id = "2.17.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three doors",
                Prompt = """
                    Without looking back, write a positional record `Door` with a string `Name`, a bool `IsLocked` and a bool `IsTrapped`. A switch expression of property patterns says what happens when you try each one: `{ IsLocked: false, IsTrapped: false }` gives `opens`, `{ IsTrapped: true }` gives `hums with a hidden trap`, and anything else `is locked`. The doors are the cellar door (not locked, not trapped), the vault door (locked and trapped) and the chapel door (locked, not trapped):

                    ```text
                    The cellar door opens.
                    The vault door hums with a hidden trap.
                    The chapel door is locked.
                    ```
                    """,
                ExpectedOutput = "The cellar door opens.\nThe vault door hums with a hidden trap.\nThe chapel door is locked.",
                MustContain = ["{ IsLocked: false, IsTrapped: false } =>", "{ IsTrapped: true } =>"],
                Hint = "Three arms: the two-property pattern, then { IsTrapped: true }, then _.",
                Solution = """
                    Door[] doors = [new Door("cellar door", false, false), new Door("vault door", true, true), new Door("chapel door", true, false)];

                    foreach (Door door in doors)
                    {
                        string result = door switch
                        {
                            { IsLocked: false, IsTrapped: false } => "opens",
                            { IsTrapped: true } => "hums with a hidden trap",
                            _ => "is locked",
                        };
                        Console.WriteLine($"The {door.Name} {result}.");
                    }

                    record Door(string Name, bool IsLocked, bool IsTrapped);
                    """,
            },
            new Exercise
            {
                Id = "2.17.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Checking a computed property",
                Prompt = """
                    Write a positional record `Hero` with a string `Name`, an int `Health` and an int `MaxHealth`, and a computed property in its body, `public int Percent => Health * 100 / MaxHealth;`. A switch expression of property patterns on `Percent` names each hero's state: `{ Percent: 100 }` is `unhurt`, `{ Percent: >= 50 }` is `scratched`, `{ Percent: > 0 }` is `badly hurt`, and anything else is `down`. The heroes are Ayla (220 of 220), Bram (90 of 150), Corin (20 of 180) and Dara (0 of 200):

                    ```text
                    Ayla: unhurt (100%)
                    Bram: scratched (60%)
                    Corin: badly hurt (11%)
                    Dara: down (0%)
                    ```
                    """,
                ExpectedOutput = "Ayla: unhurt (100%)\nBram: scratched (60%)\nCorin: badly hurt (11%)\nDara: down (0%)",
                MustContain = ["public int Percent =>", "{ Percent: 100 } =>", "{ Percent: >= 50 } =>"],
                MustNotContain = ["(60%)"],
                Hint = "Give the record a body: record Hero(...) { public int Percent => Health * 100 / MaxHealth; }. Whole-number division drops the rest: 2000 / 180 is 11.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 220, 220), new Hero("Bram", 90, 150), new Hero("Corin", 20, 180), new Hero("Dara", 0, 200)];

                    foreach (Hero hero in party)
                    {
                        string state = hero switch
                        {
                            { Percent: 100 } => "unhurt",
                            { Percent: >= 50 } => "scratched",
                            { Percent: > 0 } => "badly hurt",
                            _ => "down",
                        };
                        Console.WriteLine($"{hero.Name}: {state} ({hero.Percent}%)");
                    }

                    record Hero(string Name, int Health, int MaxHealth)
                    {
                        public int Percent => Health * 100 / MaxHealth;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Elites never run",
                Prompt = """
                    In this switch, a badly hurt elite looks for a way out like anyone else, but elites never run. Add an arm, in the right place, that matches `{ Health: < 15, IsElite: true }` and gives `roars and fights harder`, so the program prints:

                    ```text
                    The bog lord roars and fights harder.
                    The bandit looks for a way out.
                    The marsh troll winds up a heavy blow.
                    ```
                    """,
                StarterCode = """
                    Foe[] foes = [new Foe("bog lord", 12, true), new Foe("bandit", 9, false), new Foe("marsh troll", 80, true)];

                    foreach (Foe foe in foes)
                    {
                        string intent = foe switch
                        {
                            { Health: 0 } => "lies still",
                            { Health: < 15 } => "looks for a way out",
                            { IsElite: true } => "winds up a heavy blow",
                            _ => "circles you",
                        };
                        Console.WriteLine($"The {foe.Name} {intent}.");
                    }

                    record Foe(string Name, int Health, bool IsElite);
                    """,
                ExpectedOutput = "The bog lord roars and fights harder.\nThe bandit looks for a way out.\nThe marsh troll winds up a heavy blow.",
                MustContain = ["{ Health: < 15, IsElite: true } =>"],
                Hint = "Arms are tried from the top. The new arm has to come before the one that would otherwise catch the bog lord.",
                Solution = """
                    Foe[] foes = [new Foe("bog lord", 12, true), new Foe("bandit", 9, false), new Foe("marsh troll", 80, true)];

                    foreach (Foe foe in foes)
                    {
                        string intent = foe switch
                        {
                            { Health: 0 } => "lies still",
                            { Health: < 15, IsElite: true } => "roars and fights harder",
                            { Health: < 15 } => "looks for a way out",
                            { IsElite: true } => "winds up a heavy blow",
                            _ => "circles you",
                        };
                        Console.WriteLine($"The {foe.Name} {intent}.");
                    }

                    record Foe(string Name, int Health, bool IsElite);
                    """,
            },
            new Exercise
            {
                Id = "2.17.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The state line",
                Prompt = """
                    Emberfall's combat round starts with a state line. Write a positional record `Foe` with a string `Name`, an int `Health`, an int `MaxHealth` and an int `Rage`, and a computed property `Percent`: Health × 100 / MaxHealth.

                    A marsh troll with 120 health is seen in four rounds: 120 health and 0 rage, 50 and 60, 25 and 100, then 0 and 100. Keep the four in an array. For each round, print the round's number, the name, the health out of the most it can have, and the intent, from a switch expression of property patterns: `{ Health: 0 }` gives `it falls`, `{ Rage: >= 100 }` gives `it winds up a crushing blow`, `{ Percent: < 50 }` gives `it staggers`, and anything else `it watches you`.

                    After a round where the troll is winding up and still standing, tested with `is { Rage: >= 100, Health: > 0 }`, also print `Defend now!`:

                    ```text
                    Round 1: marsh troll 120/120 - it watches you
                    Round 2: marsh troll 50/120 - it staggers
                    Round 3: marsh troll 25/120 - it winds up a crushing blow
                    Defend now!
                    Round 4: marsh troll 0/120 - it falls
                    ```
                    """,
                ExpectedOutput = "Round 1: marsh troll 120/120 - it watches you\nRound 2: marsh troll 50/120 - it staggers\nRound 3: marsh troll 25/120 - it winds up a crushing blow\nDefend now!\nRound 4: marsh troll 0/120 - it falls",
                MustContain = ["{ Health: 0 } =>", "{ Rage: >= 100 } =>", "{ Percent: < 50 } =>", "is { Rage: >= 100, Health: > 0 }"],
                MustNotContain = ["Round 1:"],
                Hint = "A for loop gives you the round's number as i + 1. Work out the intent with the switch, print the state line, then check for Defend now! with an if.",
                Solution = """
                    Foe[] rounds = [new Foe("marsh troll", 120, 120, 0), new Foe("marsh troll", 50, 120, 60), new Foe("marsh troll", 25, 120, 100), new Foe("marsh troll", 0, 120, 100)];

                    for (int i = 0; i < rounds.Length; i++)
                    {
                        Foe foe = rounds[i];
                        string intent = foe switch
                        {
                            { Health: 0 } => "it falls",
                            { Rage: >= 100 } => "it winds up a crushing blow",
                            { Percent: < 50 } => "it staggers",
                            _ => "it watches you",
                        };
                        Console.WriteLine($"Round {i + 1}: {foe.Name} {foe.Health}/{foe.MaxHealth} - {intent}");

                        if (foe is { Rage: >= 100, Health: > 0 })
                        {
                            Console.WriteLine("Defend now!");
                        }
                    }

                    record Foe(string Name, int Health, int MaxHealth, int Rage)
                    {
                        public int Percent => Health * 100 / MaxHealth;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.17.3.d1",
                Prompt = """
                    This should print `Ayla has fallen.`, but Sharpen reports **CS0117**: 'Hero' does not contain a definition for 'Helth'. Fix the pattern.
                    """,
                BrokenCode = """
                    var ayla = new Hero("Ayla", 0);

                    if (ayla is { Helth: 0 })
                    {
                        Console.WriteLine($"{ayla.Name} has fallen.");
                    }

                    record Hero(string Name, int Health);
                    """,
                ExpectedOutput = "Ayla has fallen.",
                Hint = "The name before the colon must be a property the type really has, spelt exactly.",
                Solution = """
                    var ayla = new Hero("Ayla", 0);

                    if (ayla is { Health: 0 })
                    {
                        Console.WriteLine($"{ayla.Name} has fallen.");
                    }

                    record Hero(string Name, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "2.17.3.d2",
                Prompt = """
                    Only dragons have a hoard, and this should find the one with a big one, but Sharpen reports **CS0117**: 'Monster' does not contain a definition for 'Hoard'. Fix the pattern so it prints:

                    ```text
                    Cinder sleeps on a hoard.
                    ```
                    """,
                BrokenCode = """
                    Monster[] lair = [new Monster("Grey"), new Dragon("Cinder", 250), new Dragon("Ash", 40)];

                    foreach (Monster monster in lair)
                    {
                        if (monster is { Hoard: > 100 })
                        {
                            Console.WriteLine($"{monster.Name} sleeps on a hoard.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
                ExpectedOutput = "Cinder sleeps on a hoard.",
                Hint = "Without a type in front, a property pattern can only check the declared type's properties. Which type has a Hoard?",
                Solution = """
                    Monster[] lair = [new Monster("Grey"), new Dragon("Cinder", 250), new Dragon("Ash", 40)];

                    foreach (Monster monster in lair)
                    {
                        if (monster is Dragon { Hoard: > 100 })
                        {
                            Console.WriteLine($"{monster.Name} sleeps on a hoard.");
                        }
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Dragon(string name, int hoard) : Monster(name)
                    {
                        public int Hoard { get; } = hoard;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does hero is { Health: 0 } check?",
                null,
                ["That hero isn't null and its Health is 0", "That hero's Health is set to 0", "That hero has a property called Health", "That hero is a new, empty Hero"],
                0,
                "A property pattern reads a property and tests it against a subpattern. It also needs the value not to be null. It never sets anything."),
            new QuizQuestion(
                "When does { Health: > 0, Gold: >= 100 } match?",
                null,
                ["When both properties match their subpatterns", "When either property matches", "When Health is above Gold", "Only when Gold is exactly 100"],
                0,
                "Commas in a property pattern work like and: every property listed must match."),
            new QuizQuestion(
                "target is null. What does target is { Health: 0 } do?",
                null,
                ["Gives false", "Gives true", "Stops with a NullReferenceException", "Doesn't compile"],
                0,
                "A property pattern checks for null before reading anything, and null never matches."),
            new QuizQuestion(
                "monster is a Monster, and only Dragon has a Hoard. How do you check the hoard?",
                null,
                ["monster is Dragon { Hoard: > 100 }", "monster is { Hoard: > 100 }", "monster is { Dragon.Hoard: > 100 }", "monster.Hoard is > 100"],
                0,
                "Put the type in front, and the pattern can check that type's properties. Without it, the pattern only knows Monster's, and Hoard is CS0117."),
            new QuizQuestion(
                "In item is Potion { Heal: >= 50 } potion, what is >= 50?",
                null,
                ["A subpattern: the pattern the Heal property must match", "A condition written with &&", "The potion's new Heal", "A type pattern"],
                0,
                "Every pattern after a property's colon is a subpattern, and it can be any pattern you know."),
        ],
        RecapCards =
        [
            new RecapCard("2.17.3.c1", "What is a property pattern?", "A pattern like { Health: 0 } that checks an object's properties against subpatterns. Every property listed must match, and null never does."),
            new RecapCard("2.17.3.c2", "How do you test that an item is a potion healing 50 or more, and name it?", "item is Potion { Heal: >= 50 } potion"),
            new RecapCard("2.17.3.c3", "What do empty braces, { }, match?", "Anything that isn't null."),
            new RecapCard("2.17.3.c4", "What does CS0117 mean in a property pattern?", "The type has no property with that name: a spelling slip, or a property only a derived type has. Put that type in front."),
        ],
    };

    private static LessonContent ExtendedPropertyPatterns() => new()
    {
        LessonId = "2.17.4",
        Concept = """
            A property pattern's subpattern can be any pattern, and that includes another property pattern. So `ayla is { MainHand: { Damage: > 10 } }` checks the damage of the weapon in Ayla's main hand: her MainHand has to match `{ Damage: > 10 }`. All those braces are hard to read, so C# has a shorter way to write it. An **extended property pattern** reaches inside with dots: `ayla is { MainHand.Damage: > 10 }`.

            Objects hold other objects (unit 2.7). A hero holds a weapon, a quest has a giver who lives in a town, a companion may have a mount. The questions a game asks are often about those parts. Can the hero's weapon break the barricade? Is this quest from someone in Ashford? Can the companion's mount keep up?

            It's like giving directions in one breath: "Mill Lane, the blue door, the top bell", instead of "go to Mill Lane; there, find the blue door; at that door, ring the top bell".

            **Can she break the barricade?**

            ```
            var ayla = new Hero("Ayla", new Weapon("Iron axe", 12));

            if (ayla is { MainHand.Damage: > 10 })
            {
                Console.WriteLine($"{ayla.Name} smashes the barricade.");
            }

            record Weapon(string Name, int Damage);

            record Hero(string Name, Weapon MainHand);
            ```

            ```text
            Ayla smashes the barricade.
            ```

            **Piece by piece:**

            - `MainHand.Damage` is a path. Start at the hero, step to her MainHand, then step to that weapon's Damage.
            - `> 10` is the subpattern that the value at the end of the path must match.
            - The whole pattern means exactly the same as `{ MainHand: { Damage: > 10 } }`, with fewer braces.

            **Paths of any length.** `quest is { Giver.Home.Name: "Ashford" }` takes three steps: the quest's giver, the giver's home town, the town's name. A string's Length works as a step too: `{ Name.Length: > 8 }`.

            **Mixed with plain properties.** One pattern can hold dotted paths and ordinary properties side by side: `{ MainHand.Damage: > 10, Level: >= 5 }`.

            **When a step is null.** A second weapon is optional, so a hero's OffHand is a `Weapon?`. When it's null, `{ OffHand.Damage: > 5 }` simply doesn't match, and nothing crashes. To ask whether the hand is empty, check that step on its own: `{ OffHand: null }`.

            **The rules:**

            1. Write property names joined by dots, then a colon and a subpattern.
            2. `{ A.B: pattern }` means the same as `{ A: { B: pattern } }`.
            3. Each step must be a property of the step before it.
            4. If any step on the way is null, the pattern doesn't match.
            5. Only property names go in a path: no method calls, no indexes, and no `?.`, which isn't needed anyway.

            **Common mistakes:**

            - A step the type doesn't have, or the steps in the wrong order. `{ Damage.MainHand: > 10 }` is **CS0117**, 'Hero' does not contain a definition for 'Damage'. A path reads from the outside in.
            - Expecting plain code to be as careful. `ayla.OffHand.Damage > 5` reads Damage through whatever OffHand holds, and stops with a NullReferenceException when it's null. The pattern checks every step for you; plain code checks nothing.
            """,
        UnderTheHood = """
            **The null checks, written for you.** `ayla is { OffHand.Damage: > 5 }` works out like `ayla is not null && ayla.OffHand is not null && ayla.OffHand.Damage > 5`. Every step is checked for null before the next one is read. By hand that's three checks, and it's easy to forget one. The pattern can't forget.

            **Dotted or nested.** The compiler treats a dotted path exactly like the nested braces, so they run the same. Choose by how it reads. Dots suit a single check deep down. Nesting suits several checks on the same inner object, because it names that object once: `{ MainHand: { Name: "Ember blade", Damage: > 10 } }`.

            **Since C# 10.** Extended property patterns arrived in C# 10, in 2021, two years after property patterns themselves. Code written before then uses the nested form, so you'll meet both.
            """,
        Examples =
        [
            new WorkedExample(
                "Who can break the barricade",
                """
                Hero[] party = [new Hero("Ayla", new Weapon("Iron axe", 12)), new Hero("Bram", new Weapon("Ash bow", 7)), new Hero("Corin", new Weapon("War hammer", 15))];
                int breakers = 0;

                foreach (Hero hero in party)
                {
                    if (hero is { MainHand.Damage: > 10 })
                    {
                        breakers++;
                        Console.WriteLine($"{hero.Name}'s {hero.MainHand.Name} can break it.");
                    }
                }

                Console.WriteLine($"{breakers} of {party.Length} can help.");

                record Weapon(string Name, int Damage);

                record Hero(string Name, Weapon MainHand);
                """,
                """
                This prints:

                ```text
                Ayla's Iron axe can break it.
                Corin's War hammer can break it.
                2 of 3 can help.
                ```

                For each hero, the path goes from the hero to the weapon in her main hand, and then to its Damage. 12 and 15 match `> 10`; Bram's 7 doesn't.

                **Try this:** rewrite the pattern the long way, `{ MainHand: { Damage: > 10 } }`, and run it. The output is the same.
                """),
            new WorkedExample(
                "An empty off hand",
                """
                Hero[] party = [new Hero("Ayla", new Weapon("Iron axe", 12), new Weapon("Bone knife", 9)), new Hero("Bram", new Weapon("Ash bow", 7), null), new Hero("Corin", new Weapon("War hammer", 15), new Weapon("Buckler spike", 3))];

                foreach (Hero hero in party)
                {
                    string style = hero switch
                    {
                        { OffHand: null } => "one weapon, one free hand",
                        { OffHand.Damage: >= 8 } => "two weapons, both deadly",
                        _ => "a weapon and a trick",
                    };
                    Console.WriteLine($"{hero.Name}: {style}");
                }

                record Weapon(string Name, int Damage);

                record Hero(string Name, Weapon MainHand, Weapon? OffHand);
                """,
                """
                This prints:

                ```text
                Ayla: two weapons, both deadly
                Bram: one weapon, one free hand
                Corin: a weapon and a trick
                ```

                OffHand is a `Weapon?`, and Bram's is null. The first arm checks that step on its own, with the constant pattern null. For Ayla and Corin it fails, and the second arm follows the path to the off-hand weapon's Damage.

                **Try this:** delete the first arm. Bram now gets `a weapon and a trick`: with nothing in his off hand, the path stops at null, the second arm doesn't match, and the discard catches him. No crash.
                """),
            new WorkedExample(
                "Quests from Ashford",
                """
                Quest[] board =
                [
                    new Quest("Z01-Q004", "Wolves at the mill", new Npc("Odo", new Town("Ashford"))),
                    new Quest("Z02-Q011", "The drowned bell", new Npc("Mirren", new Town("Saltmere"))),
                    new Quest("Z01-Q006", "Ash on the wind", new Npc("Hale", new Town("Ashford"))),
                ];

                foreach (Quest quest in board)
                {
                    if (quest is { Giver.Home.Name: "Ashford" })
                    {
                        Console.WriteLine($"{quest.Id}: {quest.Title}, for {quest.Giver.Name}");
                    }
                }

                record Town(string Name);

                record Npc(string Name, Town Home);

                record Quest(string Id, string Title, Npc Giver);
                """,
                """
                This prints:

                ```text
                Z01-Q004: Wolves at the mill, for Odo
                Z01-Q006: Ash on the wind, for Hale
                ```

                The path takes three steps: from the quest to its Giver, from the giver to their Home, and from the town to its Name. The quest IDs tell the truth too: Z01 is zone 1, where Ashford is.

                **Try this:** show the quests whose giver's name is short, with `{ Giver.Name.Length: < 4 }`. Only Odo's quest is left.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var bram = new Hero("Bram", new Weapon("Ash bow", 7), null);
                Console.WriteLine(bram is { OffHand.Damage: > 0 });

                record Weapon(string Name, int Damage);

                record Hero(string Name, Weapon MainHand, Weapon? OffHand);
                """,
                "What does this print?",
                ["False", "True", "Nothing: it stops with a NullReferenceException", "0"],
                0,
                "The path stops at OffHand, which is null, so the pattern doesn't match. It never tries to read Damage through null, so nothing crashes."),
            new PredictQuestion(
                """
                Console.WriteLine(ayla is { MainHand.Damage: 12 });
                """,
                "Which pattern means exactly the same as the one here?",
                ["{ MainHand: { Damage: 12 } }", "{ MainHand: 12 }", "{ Damage: 12 }", "{ Damage.MainHand: 12 }"],
                0,
                "A dotted path is shorthand for property patterns nested inside each other, from the outside in."),
            new PredictQuestion(
                """
                var ayla = new Hero("Ayla", 6);
                Console.WriteLine(ayla is { Name.Length: > 4 });

                record Hero(string Name, int Level);
                """,
                "What does this print?",
                ["False", "True", "4", "Error: Length isn't a property of Hero"],
                0,
                "The path goes from the hero to her Name, then to the string's Length. \"Ayla\" has 4 characters, and 4 isn't more than 4."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.17.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Dots instead of braces",
                Prompt = """
                    This program uses a property pattern nested inside another. Rewrite it as an extended property pattern, `{ MainHand.Damage: > 10 }`. It still prints:

                    ```text
                    Ayla smashes the barricade.
                    Bram can't break it.
                    ```
                    """,
                StarterCode = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Iron axe", 12)), new Hero("Bram", new Weapon("Ash bow", 7))];

                    foreach (Hero hero in party)
                    {
                        if (hero is { MainHand: { Damage: > 10 } })
                        {
                            Console.WriteLine($"{hero.Name} smashes the barricade.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} can't break it.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon MainHand);
                    """,
                ExpectedOutput = "Ayla smashes the barricade.\nBram can't break it.",
                MustContain = ["{ MainHand.Damage: > 10 }"],
                MustNotContain = ["MainHand: {"],
                Hint = "The two property names, from the outside in, joined with a dot, then the colon and the subpattern.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Iron axe", 12)), new Hero("Bram", new Weapon("Ash bow", 7))];

                    foreach (Hero hero in party)
                    {
                        if (hero is { MainHand.Damage: > 10 })
                        {
                            Console.WriteLine($"{hero.Name} smashes the barricade.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} can't break it.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon MainHand);
                    """,
            },
            new Exercise
            {
                Id = "2.17.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Ready for the pass",
                Prompt = """
                    Write records `Cloak`, with a string `Name` and an int `Warmth`, and `Hero`, with a string `Name` and a Cloak `Wearing`. Ayla wears a Fur cloak (warmth 8) and Bram a Linen cloak (warmth 2). For each, use `is { Wearing.Warmth: >= 5 }` to print who can cross the mountain pass:

                    ```text
                    Ayla can cross the pass.
                    Bram needs a warmer cloak.
                    ```
                    """,
                ExpectedOutput = "Ayla can cross the pass.\nBram needs a warmer cloak.",
                MustContain = ["is { Wearing.Warmth: >= 5 }"],
                Hint = "record Hero(string Name, Cloak Wearing);. Make each hero with a new Cloak inside: new Hero(\"Ayla\", new Cloak(\"Fur cloak\", 8)).",
                Solution = """
                    Hero[] party = [new Hero("Ayla", new Cloak("Fur cloak", 8)), new Hero("Bram", new Cloak("Linen cloak", 2))];

                    foreach (Hero hero in party)
                    {
                        if (hero is { Wearing.Warmth: >= 5 })
                        {
                            Console.WriteLine($"{hero.Name} can cross the pass.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} needs a warmer cloak.");
                        }
                    }

                    record Cloak(string Name, int Warmth);

                    record Hero(string Name, Cloak Wearing);
                    """,
            },
            new Exercise
            {
                Id = "2.17.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Quests from Ashford",
                Prompt = """
                    Write records `Npc`, with a string `Name` and a string `Town`, and `Quest`, with a string `Id`, a string `Title` and an Npc `Giver`. The board holds three quests: `Z01-Q004`, `Wolves at the mill`, from Odo of Ashford; `Z02-Q011`, `The drowned bell`, from Mirren of Saltmere; and `Z01-Q006`, `Ash on the wind`, from Hale of Ashford. Print the quests whose giver lives in Ashford, found with `{ Giver.Town: "Ashford" }`:

                    ```text
                    Z01-Q004: Wolves at the mill
                    Z01-Q006: Ash on the wind
                    ```
                    """,
                ExpectedOutput = "Z01-Q004: Wolves at the mill\nZ01-Q006: Ash on the wind",
                MustContain = ["{ Giver.Town: \"Ashford\" }"],
                Hint = "new Quest(\"Z01-Q004\", \"Wolves at the mill\", new Npc(\"Odo\", \"Ashford\")) makes one. Then a foreach with one if.",
                Solution = """
                    Quest[] board =
                    [
                        new Quest("Z01-Q004", "Wolves at the mill", new Npc("Odo", "Ashford")),
                        new Quest("Z02-Q011", "The drowned bell", new Npc("Mirren", "Saltmere")),
                        new Quest("Z01-Q006", "Ash on the wind", new Npc("Hale", "Ashford")),
                    ];

                    foreach (Quest quest in board)
                    {
                        if (quest is { Giver.Town: "Ashford" })
                        {
                            Console.WriteLine($"{quest.Id}: {quest.Title}");
                        }
                    }

                    record Npc(string Name, string Town);

                    record Quest(string Id, string Title, Npc Giver);
                    """,
            },
            new Exercise
            {
                Id = "2.17.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Riding ahead",
                Prompt = """
                    Write records `Mount`, with a string `Name` and an int `Speed`, and `Companion`, with a string `Name` and a `Mount? Steed`, which may be null. A switch expression says what each companion does on the road: `{ Steed: null }` gives `walks beside you`, `{ Steed.Speed: >= 10 }` gives `rides ahead to scout`, and anything else `rides at your side`. The companions are Wren (no steed), Tamsin (a Swift mare, speed 12) and Oswin (an Old mule, speed 4):

                    ```text
                    Wren walks beside you.
                    Tamsin rides ahead to scout.
                    Oswin rides at your side.
                    ```
                    """,
                ExpectedOutput = "Wren walks beside you.\nTamsin rides ahead to scout.\nOswin rides at your side.",
                MustContain = ["{ Steed: null } =>", "{ Steed.Speed: >= 10 } =>"],
                Hint = "The first arm checks the Steed step on its own against null. The second follows the path to its Speed.",
                Solution = """
                    Companion[] company = [new Companion("Wren", null), new Companion("Tamsin", new Mount("Swift mare", 12)), new Companion("Oswin", new Mount("Old mule", 4))];

                    foreach (Companion companion in company)
                    {
                        string plan = companion switch
                        {
                            { Steed: null } => "walks beside you",
                            { Steed.Speed: >= 10 } => "rides ahead to scout",
                            _ => "rides at your side",
                        };
                        Console.WriteLine($"{companion.Name} {plan}.");
                    }

                    record Mount(string Name, int Speed);

                    record Companion(string Name, Mount? Steed);
                    """,
            },
            new Exercise
            {
                Id = "2.17.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the barricade",
                Prompt = """
                    Without looking back, write records `Weapon`, with a string `Name` and an int `Damage`, and `Hero`, with a string `Name` and a Weapon `MainHand`. The party is Ayla (Iron axe, 12), Bram (Ash bow, 7) and Corin (War hammer, 15). Print who can break the barricade, tested with `{ MainHand.Damage: > 10 }`, and how many can:

                    ```text
                    Ayla smashes the barricade.
                    Bram can't break it.
                    Corin smashes the barricade.
                    Breakers: 2
                    ```
                    """,
                ExpectedOutput = "Ayla smashes the barricade.\nBram can't break it.\nCorin smashes the barricade.\nBreakers: 2",
                MustContain = ["{ MainHand.Damage: > 10 }", "record Hero("],
                MustNotContain = ["Breakers: 2"],
                Hint = "A counter, a foreach, and an if with the extended property pattern. Add to the counter inside the if.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Iron axe", 12)), new Hero("Bram", new Weapon("Ash bow", 7)), new Hero("Corin", new Weapon("War hammer", 15))];
                    int breakers = 0;

                    foreach (Hero hero in party)
                    {
                        if (hero is { MainHand.Damage: > 10 })
                        {
                            breakers++;
                            Console.WriteLine($"{hero.Name} smashes the barricade.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} can't break it.");
                        }
                    }

                    Console.WriteLine($"Breakers: {breakers}");

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon MainHand);
                    """,
            },
            new Exercise
            {
                Id = "2.17.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "No more null checks by hand",
                Prompt = """
                    This program checks the off hand with `!= null` and `&&`. Replace the whole condition with `hero is { OffHand.Damage: >= 8 }`. It still prints:

                    ```text
                    Ayla fights with two weapons.
                    Bram fights with one.
                    ```
                    """,
                StarterCode = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Iron axe", 12), new Weapon("Bone knife", 9)), new Hero("Bram", new Weapon("Ash bow", 7), null)];

                    foreach (Hero hero in party)
                    {
                        if (hero.OffHand != null && hero.OffHand.Damage >= 8)
                        {
                            Console.WriteLine($"{hero.Name} fights with two weapons.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} fights with one.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon MainHand, Weapon? OffHand);
                    """,
                ExpectedOutput = "Ayla fights with two weapons.\nBram fights with one.",
                MustContain = ["hero is { OffHand.Damage: >= 8 }"],
                MustNotContain = ["!= null", "&&"],
                Hint = "The pattern checks OffHand for null on its way to Damage, so the first half of the condition isn't needed.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Iron axe", 12), new Weapon("Bone knife", 9)), new Hero("Bram", new Weapon("Ash bow", 7), null)];

                    foreach (Hero hero in party)
                    {
                        if (hero is { OffHand.Damage: >= 8 })
                        {
                            Console.WriteLine($"{hero.Name} fights with two weapons.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} fights with one.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon MainHand, Weapon? OffHand);
                    """,
            },
            new Exercise
            {
                Id = "2.17.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Ready for the troll",
                Prompt = """
                    Write records `Weapon`, with a string `Name` and an int `Damage`, and `Hero`, with a string `Name`, an int `Level` and a Weapon `MainHand`. A hero is ready for the troll at level 5 or more with a weapon doing 10 or more, checked in one pattern that mixes a path and a plain property: `{ MainHand.Damage: >= 10, Level: >= 5 }`. The heroes are Ayla (level 6, Iron axe 12), Bram (level 9, Ash bow 7) and Corin (level 3, War hammer 15):

                    ```text
                    Ayla is ready for the troll.
                    Bram should wait.
                    Corin should wait.
                    ```
                    """,
                ExpectedOutput = "Ayla is ready for the troll.\nBram should wait.\nCorin should wait.",
                MustContain = ["{ MainHand.Damage: >= 10, Level: >= 5 }"],
                Hint = "Both parts must match, as with every comma in a property pattern. Bram fails on his bow; Corin on his level.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 6, new Weapon("Iron axe", 12)), new Hero("Bram", 9, new Weapon("Ash bow", 7)), new Hero("Corin", 3, new Weapon("War hammer", 15))];

                    foreach (Hero hero in party)
                    {
                        if (hero is { MainHand.Damage: >= 10, Level: >= 5 })
                        {
                            Console.WriteLine($"{hero.Name} is ready for the troll.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} should wait.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, int Level, Weapon MainHand);
                    """,
            },
            new Exercise
            {
                Id = "2.17.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The job board",
                Prompt = """
                    Write three records: `Town`, with a string `Name` and an int `Danger`; `Npc`, with a string `Name` and a Town `Home`; and `Quest`, with a string `Id`, a string `Title`, an Npc `Giver` and an int `Reward`. There are three towns: Ashford (danger 1), Saltmere (danger 3) and Greywater (danger 2). The board holds five quests:

                    - `Z01-Q004`, `Wolves at the mill`, from Odo of Ashford, 40 gold.
                    - `Z02-Q011`, `The drowned bell`, from Mirren of Saltmere, 150 gold.
                    - `Z02-Q012`, `Eels in the cistern`, from Bask of Saltmere, 60 gold.
                    - `Z01-Q007`, `Lost lamb`, from Hale of Ashford, 15 gold.
                    - `Z03-Q002`, `The quiet road`, from Ivo of Greywater, 80 gold.

                    A switch expression tags each quest, in this order: `{ Giver.Home.Danger: >= 3, Reward: >= 100 }` is `worth the risk`; `{ Giver.Home.Danger: >= 3 }` is `too risky`; `{ Giver.Home.Name: "Ashford" }` is `close to home`; and anything else is `maybe later`. Print each quest with its tag, then how many come from Ashford, counted with `is { Giver.Home.Name: "Ashford" }`:

                    ```text
                    Z01-Q004 Wolves at the mill: close to home
                    Z02-Q011 The drowned bell: worth the risk
                    Z02-Q012 Eels in the cistern: too risky
                    Z01-Q007 Lost lamb: close to home
                    Z03-Q002 The quiet road: maybe later
                    From Ashford: 2
                    ```
                    """,
                ExpectedOutput = "Z01-Q004 Wolves at the mill: close to home\nZ02-Q011 The drowned bell: worth the risk\nZ02-Q012 Eels in the cistern: too risky\nZ01-Q007 Lost lamb: close to home\nZ03-Q002 The quiet road: maybe later\nFrom Ashford: 2",
                MustContain = ["{ Giver.Home.Danger: >= 3, Reward: >= 100 } =>", "{ Giver.Home.Danger: >= 3 } =>", "is { Giver.Home.Name: \"Ashford\" }"],
                MustNotContain = ["From Ashford: 2"],
                Hint = "Make each town once, in a variable, and hand it to the Npcs that live there. The first arm mixes a three-step path with a plain property; the third arm is a path ending in a constant pattern.",
                Solution = """
                    var ashford = new Town("Ashford", 1);
                    var saltmere = new Town("Saltmere", 3);
                    var greywater = new Town("Greywater", 2);

                    Quest[] board =
                    [
                        new Quest("Z01-Q004", "Wolves at the mill", new Npc("Odo", ashford), 40),
                        new Quest("Z02-Q011", "The drowned bell", new Npc("Mirren", saltmere), 150),
                        new Quest("Z02-Q012", "Eels in the cistern", new Npc("Bask", saltmere), 60),
                        new Quest("Z01-Q007", "Lost lamb", new Npc("Hale", ashford), 15),
                        new Quest("Z03-Q002", "The quiet road", new Npc("Ivo", greywater), 80),
                    ];
                    int fromAshford = 0;

                    foreach (Quest quest in board)
                    {
                        string tag = quest switch
                        {
                            { Giver.Home.Danger: >= 3, Reward: >= 100 } => "worth the risk",
                            { Giver.Home.Danger: >= 3 } => "too risky",
                            { Giver.Home.Name: "Ashford" } => "close to home",
                            _ => "maybe later",
                        };
                        Console.WriteLine($"{quest.Id} {quest.Title}: {tag}");

                        if (quest is { Giver.Home.Name: "Ashford" })
                        {
                            fromAshford++;
                        }
                    }

                    Console.WriteLine($"From Ashford: {fromAshford}");

                    record Town(string Name, int Danger);

                    record Npc(string Name, Town Home);

                    record Quest(string Id, string Title, Npc Giver, int Reward);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.17.4.d1",
                Prompt = """
                    This prints Ayla's line, then stops with a NullReferenceException at Bram, whose off hand is empty. Use an extended property pattern for the test, so it prints:

                    ```text
                    Ayla fights with two weapons.
                    Bram fights with one.
                    ```
                    """,
                BrokenCode = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Iron axe", 12), new Weapon("Bone knife", 9)), new Hero("Bram", new Weapon("Ash bow", 7), null)];

                    foreach (Hero hero in party)
                    {
                        if (hero.OffHand.Damage >= 8)
                        {
                            Console.WriteLine($"{hero.Name} fights with two weapons.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} fights with one.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon MainHand, Weapon? OffHand);
                    """,
                ExpectedOutput = "Ayla fights with two weapons.\nBram fights with one.",
                Hint = "hero.OffHand.Damage reads through null when the hand is empty. A pattern checks every step for null on the way.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", new Weapon("Iron axe", 12), new Weapon("Bone knife", 9)), new Hero("Bram", new Weapon("Ash bow", 7), null)];

                    foreach (Hero hero in party)
                    {
                        if (hero is { OffHand.Damage: >= 8 })
                        {
                            Console.WriteLine($"{hero.Name} fights with two weapons.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} fights with one.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon MainHand, Weapon? OffHand);
                    """,
            },
            new DebugDrill
            {
                Id = "2.17.4.d2",
                Prompt = """
                    This should print `Ayla smashes the barricade.`, but Sharpen reports **CS0117**: 'Hero' does not contain a definition for 'Damage'. Fix the path.
                    """,
                BrokenCode = """
                    var ayla = new Hero("Ayla", new Weapon("Iron axe", 12));

                    if (ayla is { Damage.MainHand: > 10 })
                    {
                        Console.WriteLine($"{ayla.Name} smashes the barricade.");
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon MainHand);
                    """,
                ExpectedOutput = "Ayla smashes the barricade.",
                Hint = "A path reads from the outside in. What does a Hero have first, and what does that have?",
                Solution = """
                    var ayla = new Hero("Ayla", new Weapon("Iron axe", 12));

                    if (ayla is { MainHand.Damage: > 10 })
                    {
                        Console.WriteLine($"{ayla.Name} smashes the barricade.");
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, Weapon MainHand);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does hero is { MainHand.Damage: > 10 } check?",
                null,
                ["That hero and its MainHand aren't null, and the MainHand's Damage is above 10", "That hero has a property called MainHand.Damage", "That hero's Damage is above 10", "That MainHand is above 10"],
                0,
                "The path steps from the hero to its MainHand, then to that weapon's Damage, checking for null on the way."),
            new QuizQuestion(
                "Which pattern means the same as { Giver.Town: \"Ashford\" }?",
                null,
                ["{ Giver: { Town: \"Ashford\" } }", "{ Town: { Giver: \"Ashford\" } }", "{ Giver: \"Ashford\" }", "{ Giver.Town == \"Ashford\" }"],
                0,
                "A dotted path is shorthand for nested property patterns, read from the outside in."),
            new QuizQuestion(
                "bram.OffHand is null. What does bram is { OffHand.Damage: > 5 } give?",
                null,
                ["false", "true", "It stops with a NullReferenceException", "It doesn't compile, because OffHand might be null"],
                0,
                "When a step on the path is null, the pattern doesn't match. It never reads through the null."),
            new QuizQuestion(
                "How do you check that a hero's off hand is empty?",
                null,
                ["hero is { OffHand: null }", "hero is { OffHand.Damage: null }", "hero is { OffHand?: null }", "hero is { null: OffHand }"],
                0,
                "Check the step itself against the constant pattern null."),
            new QuizQuestion(
                "Which of these can't be a step in a path?",
                null,
                ["A method call, such as Name.ToUpper()", "A property, such as Giver", "A string's Length", "A property of a record inside a record"],
                0,
                "A path is property names joined by dots. Methods, indexes and ?. aren't allowed."),
        ],
        RecapCards =
        [
            new RecapCard("2.17.4.c1", "What is an extended property pattern?", "A property pattern that reaches inside with dots, as in { MainHand.Damage: > 10 }. It's the same as { MainHand: { Damage: > 10 } }."),
            new RecapCard("2.17.4.c2", "What happens when a step on the path is null?", "The pattern doesn't match. Nothing is read through the null, so nothing crashes."),
            new RecapCard("2.17.4.c3", "How do you check that a nullable property holds nothing?", "Check that step on its own: hero is { OffHand: null }."),
        ],
    };

    private static LessonContent PositionalPatterns() => new()
    {
        LessonId = "2.17.5",
        Concept = """
            Some values are made of a few parts in a fixed order. A spot on the map is an X and a Y. A tuple is its elements, and a positional record is the values in its brackets. Lesson 2.12.5 unpacked values like these into variables by position: `var (x, y) = spot;`. A **positional pattern** checks the parts in the same way, by position: `spot is (0, 0)` is true when both parts are 0.

            Maps are full of questions like this. Is the hero back at the camp, at (0, 0)? Is she anywhere on the river, where Y is 0? And many decisions in a game depend on two things at once. Whether a door opens depends on whether it's locked and whether you have the key. Rather than nesting ifs, put the two values in a tuple and match the pair.

            Think of a combination lock with a row of dials. It opens when each dial shows the right number, in order. A dial marked "any" would let that one show anything.

            **Back at camp?**

            ```
            var spot = new Point(0, 0);

            if (spot is (0, 0))
            {
                Console.WriteLine("You're back at camp.");
            }

            record Point(int X, int Y);
            ```

            ```text
            You're back at camp.
            ```

            **Piece by piece:**

            - `(0, 0)` holds one subpattern for each part, in order. The first is checked against X, the second against Y.
            - Point is a positional record, so it came with a Deconstruct (lesson 2.12.5). That's what hands the pattern its parts, in the order of the record's brackets.
            - Each part's subpattern can be any pattern: `(0, > 0)`, `(_, 0)`, `(< 0 or > 9, _)`. The discard says that part doesn't matter.

            **Two values at once.** A tuple needs no Deconstruct: its parts are its elements. Write the values you're deciding on in brackets before switch, and each arm matches the whole set:

            ```
            string door = (hasKey, isLocked) switch
            {
                (_, false) => "The door swings open.",
                (true, true) => "You turn the key.",
                _ => "It won't budge.",
            };
            ```

            The first arm is any key, not locked; the second, a key and locked. Only no key and locked is left for the discard.

            **A type in front.** On a value that could be several kinds, a type can go before the brackets: `item is Weapon(_, >= 10)` checks that item is a Weapon, then unpacks it and checks its second part, the Damage.

            **The rules:**

            1. One subpattern per part, in order, separated by commas.
            2. Tuples can always be matched. Positional records use the Deconstruct C# wrote for them, and any other type needs a Deconstruct of its own.
            3. Use `_` for a part that doesn't matter.
            4. To decide on several values at once, write them as a tuple: `(a, b) switch`.
            5. The pattern must have as many parts as the value.

            **Common mistakes:**

            - The wrong number of parts on a tuple, such as three for a pair: **CS8502**, Matching the tuple type '(bool, bool)' requires '2' subpatterns, but '3' subpatterns are present.
            - The parts in a different order from the arms. Switching on `(isLocked, hasKey)` when the arms were written for `(hasKey, isLocked)` compiles fine, and gives the wrong answers. Keep the order the same everywhere.
            - A positional pattern on a type with no Deconstruct. It doesn't compile: there's nothing to take the value apart with. Use a property pattern, or write a Deconstruct.
            """,
        UnderTheHood = """
            **Deconstruct, then check.** For a record, `spot is (0, 0)` calls spot's Deconstruct, just as `var (x, y) = spot;` does, and then checks each value it handed back. For a tuple there's nothing to call: the parts are read straight from it. Like a property pattern, it checks for null first, so a null Point never matches.

            **Positional or property?** `spot is (0, 0)` and `spot is { X: 0, Y: 0 }` ask the same question. The positional form is shorter, but you have to remember which part is which. Use it for small values whose order everyone knows, such as an X and a Y, or a tuple you've just written. Use a property pattern when names make the meaning clearer, which is most of the time for a record with more than two or three parts.

            **Everything nests.** The parts are subpatterns, so they can be property patterns, type patterns or other positional patterns: `(hero, door) is ({ Health: > 0 }, (true, _))` would check a hero's health and a door's first part together. Later lessons build on this, and the unit's project uses it.
            """,
        Examples =
        [
            new WorkedExample(
                "Points on the map",
                """
                Point[] stops = [new Point(0, 0), new Point(0, 3), new Point(2, 0), new Point(4, 5)];

                foreach (Point stop in stops)
                {
                    string place = stop switch
                    {
                        (0, 0) => "the camp",
                        (0, _) => "the north road",
                        (_, 0) => "the river bank",
                        _ => "the wild",
                    };
                    Console.WriteLine($"({stop.X}, {stop.Y}) is {place}.");
                }

                record Point(int X, int Y);
                """,
                """
                This prints:

                ```text
                (0, 0) is the camp.
                (0, 3) is the north road.
                (2, 0) is the river bank.
                (4, 5) is the wild.
                ```

                Each arm is a positional pattern with one subpattern for X and one for Y. `(0, _)` is any spot with an X of 0, whatever its Y; `(_, 0)` is the other way round. (0, 0) would match both of those, but the camp's arm comes first.

                **Try this:** add an arm `(< 0, _) => "the pine woods"` above the discard, and a stop at `new Point(-2, 1)`.
                """),
            new WorkedExample(
                "The door: two values at once",
                """
                Console.WriteLine(Door(hasKey: false, isLocked: false));
                Console.WriteLine(Door(hasKey: true, isLocked: true));
                Console.WriteLine(Door(hasKey: false, isLocked: true));

                string Door(bool hasKey, bool isLocked) => (hasKey, isLocked) switch
                {
                    (_, false) => "The door swings open.",
                    (true, true) => "You turn the key.",
                    _ => "It won't budge.",
                };
                """,
                """
                This prints:

                ```text
                The door swings open.
                You turn the key.
                It won't budge.
                ```

                `(hasKey, isLocked)` is a tuple made on the spot, and the arms match both values together. With if statements, this would be an if inside an if. Here every combination sits on a line of its own, where you can see it.

                The calls use named arguments (lesson 1.7.10), so it's clear which bool is which.

                **Try this:** call `Door(hasKey: true, isLocked: false)`. A key doesn't matter when the door isn't locked, so the first arm answers.
                """),
            new WorkedExample(
                "Fire meets frost",
                """
                Console.WriteLine(Multiplier(Element.Fire, Element.Frost));
                Console.WriteLine(Multiplier(Element.Frost, Element.Fire));
                Console.WriteLine(Multiplier(Element.Storm, Element.Frost));

                int Multiplier(Element spell, Element foe) => (spell, foe) switch
                {
                    (Element.Fire, Element.Frost) => 200,
                    (Element.Frost, Element.Storm) => 200,
                    (Element.Storm, Element.Fire) => 200,
                    (Element.Fire, Element.Fire) or (Element.Frost, Element.Frost) or (Element.Storm, Element.Storm) => 50,
                    _ => 100,
                };

                enum Element
                {
                    Fire,
                    Frost,
                    Storm,
                }
                """,
                """
                This prints:

                ```text
                200
                100
                100
                ```

                Each element is strong against one other: fire melts frost, frost freezes storms, and storms fan fires. The arms list those pairs, then the three pairs where both are the same, joined with or into one arm that halves the damage. Everything else does normal damage.

                The parts are constant patterns of an enum, and order matters: fire against frost is 200, but frost against fire is 100.

                **Try this:** add an arm that makes frost against fire 50, above the discard.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var spot = new Point(3, 0);
                Console.WriteLine(spot is (0, _));
                Console.WriteLine(spot is (_, 0));

                record Point(int X, int Y);
                """,
                "What does this print?",
                ["False, then True", "True, then False", "True, then True", "False, then False"],
                0,
                "Parts go by position. The first subpattern is checked against X, which is 3, not 0. The second pattern only asks that Y is 0, and it is."),
            new PredictQuestion(
                """
                bool hasKey = true;
                bool isLocked = false;

                string door = (hasKey, isLocked) switch
                {
                    (_, false) => "It swings open.",
                    (true, true) => "You turn the key.",
                    _ => "It won't budge.",
                };
                Console.WriteLine(door);
                """,
                "What does this print?",
                ["It swings open.", "You turn the key.", "It won't budge.", "Error: _ can't go inside brackets"],
                0,
                "The pair is (true, false). The first arm accepts any first part and needs false for the second, so it matches."),
            new PredictQuestion(
                """
                bool hasKey = true;
                bool isLocked = true;
                Console.WriteLine((hasKey, isLocked) is (true, true, _));
                """,
                "What happens?",
                ["Error CS8502: the tuple has 2 parts, but the pattern has 3", "It prints True", "It prints False", "The extra _ is ignored, and it prints True"],
                0,
                "A positional pattern needs exactly one subpattern for each part. Even a discard counts as one."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.17.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Back at camp",
                Prompt = """
                    Write a positional record `Point` with ints `X` and `Y`. For the two spots (0, 0) and (2, 3), use `is (0, 0)` to print where you are:

                    ```text
                    (0, 0): back at camp
                    (2, 3): out in the wild
                    ```
                    """,
                ExpectedOutput = "(0, 0): back at camp\n(2, 3): out in the wild",
                MustContain = ["is (0, 0)", "record Point("],
                Hint = "Keep the two points in an array, and in a foreach, test each one with if (spot is (0, 0)).",
                Solution = """
                    Point[] spots = [new Point(0, 0), new Point(2, 3)];

                    foreach (Point spot in spots)
                    {
                        if (spot is (0, 0))
                        {
                            Console.WriteLine($"({spot.X}, {spot.Y}): back at camp");
                        }
                        else
                        {
                            Console.WriteLine($"({spot.X}, {spot.Y}): out in the wild");
                        }
                    }

                    record Point(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.17.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The door",
                Prompt = """
                    Write a method `string Door(bool hasKey, bool isLocked)` that switches on `(hasKey, isLocked)`. `(_, false)` gives `The door swings open.`, `(true, true)` gives `You turn the key.`, and anything else `It won't budge.`. Call it for no key and not locked, then key and locked, then no key and locked:

                    ```text
                    The door swings open.
                    You turn the key.
                    It won't budge.
                    ```
                    """,
                ExpectedOutput = "The door swings open.\nYou turn the key.\nIt won't budge.",
                MustContain = ["(hasKey, isLocked) switch", "(_, false) =>", "(true, true) =>"],
                Hint = "The method can be one line with =>, followed by the switch. The calls are Door(false, false), Door(true, true) and Door(false, true).",
                Solution = """
                    Console.WriteLine(Door(false, false));
                    Console.WriteLine(Door(true, true));
                    Console.WriteLine(Door(false, true));

                    string Door(bool hasKey, bool isLocked) => (hasKey, isLocked) switch
                    {
                        (_, false) => "The door swings open.",
                        (true, true) => "You turn the key.",
                        _ => "It won't budge.",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.17.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Weather on the road",
                Prompt = """
                    This method chooses a line with ifs and `&&`. Rewrite it as one switch expression on `(isDay, isRaining)` with positional patterns. It still prints:

                    ```text
                    The road is bright and dry.
                    Rain hammers the road.
                    The road is dark and still.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Road(true, false));
                    Console.WriteLine(Road(true, true));
                    Console.WriteLine(Road(false, false));

                    string Road(bool isDay, bool isRaining)
                    {
                        if (isDay && !isRaining)
                        {
                            return "The road is bright and dry.";
                        }

                        if (isRaining)
                        {
                            return "Rain hammers the road.";
                        }

                        return "The road is dark and still.";
                    }
                    """,
                ExpectedOutput = "The road is bright and dry.\nRain hammers the road.\nThe road is dark and still.",
                MustContain = ["(isDay, isRaining) switch"],
                MustNotContain = ["&&", "if ("],
                Hint = "Three arms, in the same order as the ifs: (true, false), then (_, true), then _.",
                Solution = """
                    Console.WriteLine(Road(true, false));
                    Console.WriteLine(Road(true, true));
                    Console.WriteLine(Road(false, false));

                    string Road(bool isDay, bool isRaining) => (isDay, isRaining) switch
                    {
                        (true, false) => "The road is bright and dry.",
                        (_, true) => "Rain hammers the road.",
                        _ => "The road is dark and still.",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.17.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Where on the map?",
                Prompt = """
                    Write a positional record `Point` with ints `X` and `Y`. Go through the points (0, 0), (0, 3), (2, 0) and (4, 5), and name each place with a switch expression of positional patterns: `(0, 0)` is `the camp`, `(0, _)`, any point with X 0, is `the north road`, `(_, 0)`, any point with Y 0, is `the river bank`, and anywhere else is `the wild`:

                    ```text
                    (0, 0) is the camp.
                    (0, 3) is the north road.
                    (2, 0) is the river bank.
                    (4, 5) is the wild.
                    ```
                    """,
                ExpectedOutput = "(0, 0) is the camp.\n(0, 3) is the north road.\n(2, 0) is the river bank.\n(4, 5) is the wild.",
                MustContain = ["(0, 0) =>", "(0, _) =>", "(_, 0) =>"],
                Hint = "Use the discard for the part that doesn't matter: (0, _) is any point with X 0.",
                Solution = """
                    Point[] stops = [new Point(0, 0), new Point(0, 3), new Point(2, 0), new Point(4, 5)];

                    foreach (Point stop in stops)
                    {
                        string place = stop switch
                        {
                            (0, 0) => "the camp",
                            (0, _) => "the north road",
                            (_, 0) => "the river bank",
                            _ => "the wild",
                        };
                        Console.WriteLine($"({stop.X}, {stop.Y}) is {place}.");
                    }

                    record Point(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.17.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the rune duel",
                Prompt = """
                    Without looking back, write a method `string Duel(string yours, string theirs)` that switches on `(yours, theirs)`. Flame beats frost, frost beats stone, and stone beats flame: those three pairs, joined with or into one arm, give `You win.`. The three pairs where both runes are the same give `A draw.`, and anything else `You lose.`. Print the results of flame against frost, stone against stone, and frost against flame:

                    ```text
                    You win.
                    A draw.
                    You lose.
                    ```
                    """,
                ExpectedOutput = "You win.\nA draw.\nYou lose.",
                MustContain = ["(yours, theirs) switch", ") or ("],
                Hint = "One arm is (\"flame\", \"frost\") or (\"frost\", \"stone\") or (\"stone\", \"flame\") => \"You win.\". The draw arm is built the same way.",
                Solution = """
                    Console.WriteLine(Duel("flame", "frost"));
                    Console.WriteLine(Duel("stone", "stone"));
                    Console.WriteLine(Duel("frost", "flame"));

                    string Duel(string yours, string theirs) => (yours, theirs) switch
                    {
                        ("flame", "frost") or ("frost", "stone") or ("stone", "flame") => "You win.",
                        ("flame", "flame") or ("frost", "frost") or ("stone", "stone") => "A draw.",
                        _ => "You lose.",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.17.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A calling from the stats",
                Prompt = """
                    Write a positional record `Stats` with ints `Might` and `Finesse`. A switch expression of positional patterns with relational subpatterns suggests a calling: `(>= 15, >= 15)` is `ranger`, then `(>= 15, _)` is `guardian`, then `(_, >= 15)` is `shade`, and anything else is `wanderer`. Try it on (16, 17), (18, 9), (8, 15) and (10, 10):

                    ```text
                    Might 16, Finesse 17: ranger
                    Might 18, Finesse 9: guardian
                    Might 8, Finesse 15: shade
                    Might 10, Finesse 10: wanderer
                    ```
                    """,
                ExpectedOutput = "Might 16, Finesse 17: ranger\nMight 18, Finesse 9: guardian\nMight 8, Finesse 15: shade\nMight 10, Finesse 10: wanderer",
                MustContain = ["(>= 15, >= 15) =>", "(>= 15, _) =>", "(_, >= 15) =>"],
                Hint = "Put the both-high arm first. After it, (>= 15, _) only catches heroes whose Finesse is below 15.",
                Solution = """
                    Stats[] rolls = [new Stats(16, 17), new Stats(18, 9), new Stats(8, 15), new Stats(10, 10)];

                    foreach (Stats stats in rolls)
                    {
                        string calling = stats switch
                        {
                            (>= 15, >= 15) => "ranger",
                            (>= 15, _) => "guardian",
                            (_, >= 15) => "shade",
                            _ => "wanderer",
                        };
                        Console.WriteLine($"Might {stats.Might}, Finesse {stats.Finesse}: {calling}");
                    }

                    record Stats(int Might, int Finesse);
                    """,
            },
            new Exercise
            {
                Id = "2.17.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Hard hitters",
                Prompt = """
                    This program finds the weapons that do 10 or more damage with a type pattern and `&&`. Replace the test with a type and a positional pattern together, `item is Weapon(_, >= 10)`, and print `item.Name`. It still prints:

                    ```text
                    Iron axe
                    War hammer
                    ```
                    """,
                StarterCode = """
                    IItem[] rack = [new Weapon("Iron axe", 12), new Weapon("Ash bow", 7), new Potion("Minor tonic", 15), new Weapon("War hammer", 15)];

                    foreach (IItem item in rack)
                    {
                        if (item is Weapon weapon && weapon.Damage >= 10)
                        {
                            Console.WriteLine(weapon.Name);
                        }
                    }

                    interface IItem
                    {
                        string Name { get; }
                    }

                    record Weapon(string Name, int Damage) : IItem;

                    record Potion(string Name, int Heal) : IItem;
                    """,
                ExpectedOutput = "Iron axe\nWar hammer",
                MustContain = ["item is Weapon(_, >= 10)"],
                MustNotContain = ["&&"],
                Hint = "Weapon's Deconstruct hands back the Name, then the Damage. The name doesn't matter here, so it's _.",
                Solution = """
                    IItem[] rack = [new Weapon("Iron axe", 12), new Weapon("Ash bow", 7), new Potion("Minor tonic", 15), new Weapon("War hammer", 15)];

                    foreach (IItem item in rack)
                    {
                        if (item is Weapon(_, >= 10))
                        {
                            Console.WriteLine(item.Name);
                        }
                    }

                    interface IItem
                    {
                        string Name { get; }
                    }

                    record Weapon(string Name, int Damage) : IItem;

                    record Potion(string Name, int Heal) : IItem;
                    """,
            },
            new Exercise
            {
                Id = "2.17.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Spells against the wraith",
                Prompt = """
                    Write an enum `Element` with `Fire`, `Frost` and `Storm`, and a positional record `Spell` with a string `Name`, an Element `Element` and an int `Power`. Write a method `int Multiplier(Element spell, Element foe)` that switches on the pair: fire against frost, frost against storm and storm against fire give 200; the same element on both sides gives 50; anything else 100.

                    A frost wraith has 60 health. Cast three spells at it in turn: `Fire bolt` (fire, 20), `Ice lance` (frost, 18) and `Spark` (storm, 12). Each does Power × Multiplier / 100 damage, and the health never goes below 0. Print each hit and what's left, then that the wraith falls if its health is 0:

                    ```text
                    Fire bolt hits the frost wraith for 40. (20 left)
                    Ice lance hits the frost wraith for 9. (11 left)
                    Spark hits the frost wraith for 12. (0 left)
                    The frost wraith falls.
                    ```
                    """,
                ExpectedOutput = "Fire bolt hits the frost wraith for 40. (20 left)\nIce lance hits the frost wraith for 9. (11 left)\nSpark hits the frost wraith for 12. (0 left)\nThe frost wraith falls.",
                MustContain = ["(spell, foe) switch", "(Element.Fire, Element.Frost) =>", "enum Element"],
                MustNotContain = ["for 40"],
                Hint = "The wraith's element is Element.Frost. For each spell: damage = spell.Power * Multiplier(spell.Element, Element.Frost) / 100, then health = Math.Max(0, health - damage).",
                Solution = """
                    Spell[] spells = [new Spell("Fire bolt", Element.Fire, 20), new Spell("Ice lance", Element.Frost, 18), new Spell("Spark", Element.Storm, 12)];
                    int health = 60;

                    foreach (Spell spell in spells)
                    {
                        int damage = spell.Power * Multiplier(spell.Element, Element.Frost) / 100;
                        health = Math.Max(0, health - damage);
                        Console.WriteLine($"{spell.Name} hits the frost wraith for {damage}. ({health} left)");
                    }

                    if (health == 0)
                    {
                        Console.WriteLine("The frost wraith falls.");
                    }

                    int Multiplier(Element spell, Element foe) => (spell, foe) switch
                    {
                        (Element.Fire, Element.Frost) => 200,
                        (Element.Frost, Element.Storm) => 200,
                        (Element.Storm, Element.Fire) => 200,
                        (Element.Fire, Element.Fire) or (Element.Frost, Element.Frost) or (Element.Storm, Element.Storm) => 50,
                        _ => 100,
                    };

                    enum Element
                    {
                        Fire,
                        Frost,
                        Storm,
                    }

                    record Spell(string Name, Element Element, int Power);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.17.5.d1",
                Prompt = """
                    This should print `You turn the key.`, but Sharpen reports **CS8502**: Matching the tuple type '(bool, bool)' requires '2' subpatterns, but '3' subpatterns are present. Fix the arm that has too many parts.
                    """,
                BrokenCode = """
                    bool hasKey = true;
                    bool isLocked = true;

                    string door = (hasKey, isLocked) switch
                    {
                        (_, false) => "The door swings open.",
                        (true, true, _) => "You turn the key.",
                        _ => "It won't budge.",
                    };
                    Console.WriteLine(door);
                    """,
                ExpectedOutput = "You turn the key.",
                Hint = "The tuple has two parts, so every positional pattern on it needs exactly two subpatterns.",
                Solution = """
                    bool hasKey = true;
                    bool isLocked = true;

                    string door = (hasKey, isLocked) switch
                    {
                        (_, false) => "The door swings open.",
                        (true, true) => "You turn the key.",
                        _ => "It won't budge.",
                    };
                    Console.WriteLine(door);
                    """,
            },
            new DebugDrill
            {
                Id = "2.17.5.d2",
                Prompt = """
                    The door's answers are muddled: with a key and an unlocked door, it says `It won't budge.`. The arms were written for the pair the right way round. Fix the switch so it prints:

                    ```text
                    The door swings open.
                    You turn the key.
                    It won't budge.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine(Door(true, false));
                    Console.WriteLine(Door(true, true));
                    Console.WriteLine(Door(false, true));

                    string Door(bool hasKey, bool isLocked) => (isLocked, hasKey) switch
                    {
                        (_, false) => "The door swings open.",
                        (true, true) => "You turn the key.",
                        _ => "It won't budge.",
                    };
                    """,
                ExpectedOutput = "The door swings open.\nYou turn the key.\nIt won't budge.",
                Hint = "A positional pattern goes by position. In (_, false), the false is meant for isLocked. Which part of the tuple is isLocked?",
                Solution = """
                    Console.WriteLine(Door(true, false));
                    Console.WriteLine(Door(true, true));
                    Console.WriteLine(Door(false, true));

                    string Door(bool hasKey, bool isLocked) => (hasKey, isLocked) switch
                    {
                        (_, false) => "The door swings open.",
                        (true, true) => "You turn the key.",
                        _ => "It won't budge.",
                    };
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "spot is a Point(X, Y) record. What does spot is (0, 0) check?",
                null,
                ["That spot isn't null and both its parts, X then Y, are 0", "That spot was made with new Point(0, 0)", "That spot holds the same object as another (0, 0)", "That X equals Y"],
                0,
                "A positional pattern unpacks the value with its Deconstruct and checks each part by position."),
            new QuizQuestion(
                "Which values can a positional pattern check?",
                null,
                ["Tuples, positional records, and any type with a Deconstruct", "Only tuples", "Only records", "Any object at all"],
                0,
                "The pattern needs a way to get the parts: a tuple's elements, or a Deconstruct method. Positional records come with one."),
            new QuizQuestion(
                "What does the _ do in (_, 0)?",
                null,
                ["Accepts any value for the first part", "Means the first part must be 0 too", "Means the first part must be missing", "Ends the pattern early"],
                0,
                "The discard matches anything, so only the second part is really checked."),
            new QuizQuestion(
                "How do you decide on a hero's key and a door's lock together?",
                null,
                ["Switch on a tuple: (hasKey, isLocked) switch { (true, true) => ..., }", "hasKey switch isLocked", "Two switch expressions, one inside the other's arms", "You can't: a switch takes one value"],
                0,
                "Write the values as a tuple, and each arm's positional pattern matches the whole set at once."),
            new QuizQuestion(
                "What does CS8502 tell you?",
                null,
                ["A pattern on a tuple has the wrong number of parts", "A tuple is null", "An arm can never be reached", "A Deconstruct is missing"],
                0,
                "A positional pattern needs exactly one subpattern for each part of the tuple, discards included."),
        ],
        RecapCards =
        [
            new RecapCard("2.17.5.c1", "What is a positional pattern?", "A pattern that checks the parts of a deconstructed value by position, as in spot is (0, 0)."),
            new RecapCard("2.17.5.c2", "How do you switch on two values at once?", "Write them as a tuple: (hasKey, isLocked) switch { (true, true) => ..., _ => ... }."),
            new RecapCard("2.17.5.c3", "Which types work with positional patterns?", "Tuples always; positional records, through the Deconstruct they come with; and any type with a Deconstruct of its own."),
            new RecapCard("2.17.5.c4", "What does item is Weapon(_, >= 10) check?", "That item is a Weapon, and that the second part its Deconstruct hands back, the Damage, is 10 or more."),
        ],
    };

    private static LessonContent ListPatterns() => new()
    {
        LessonId = "2.17.6",
        Concept = """
            Arrays have shapes too: how many elements there are, and what sits in each place. A **list pattern** checks an array element by element. It's written in square brackets, the way a collection expression builds one: `words is ["go", "north"]` is true when words holds exactly two elements, `"go"` and then `"north"`.

            When the player types a command, the program splits it into words (lesson 1.9.5), and the shape of those words says which command it is. One word, `look`. Two words starting with `go`. `take` followed by any number of words. A list pattern says each shape directly, so a whole command reader can be one switch.

            Think of a key and its lock. The lock has a row of pins, and the key needs a tooth for every pin, each at the right height, in order. One tooth too many or too few, and it won't turn.

            **Which way?**

            ```
            string[] words = "go north".Split(' ');

            if (words is ["go", "north"])
            {
                Console.WriteLine("You head north.");
            }
            ```

            ```text
            You head north.
            ```

            **Piece by piece:**

            - `"go north".Split(' ')` cuts the text at the space, giving the array `["go", "north"]`.
            - `["go", "north"]`, after the is, is a list pattern: square brackets holding one subpattern for each element, in order.
            - It matches only an array of exactly two elements, whose first matches `"go"` and whose second matches `"north"`. `go north now` is three words, so it wouldn't match.

            **Any subpattern.** Each element's subpattern can be any pattern: `["go", "north" or "south"]`, `[_, _]` for any two elements, `[> 4, > 4]` for two high dice. `[]` matches an empty array.

            **Any number of elements: the slice.** Inside a list pattern, `..` is a **slice pattern**: it matches a run of any number of elements, even none. `["take", ..]` is any array that starts with `"take"`. `[.., "please"]` is any array that ends with `"please"`. `[_, _, ..]` is any array with at least two elements.

            **Naming an element.** A type pattern with a name picks one element out: `["go", string place]` matches two words starting with `go`, and names the second. Lesson 2.17.7 shows a shorter way.

            **A command reader in one switch:**

            ```
            string reply = words switch
            {
                [] => "Say something.",
                ["look"] => "A damp cellar. A ladder leads up.",
                ["go", string place] => $"You head {place}.",
                ["take", ..] => "You pick it up.",
                _ => "Huh?",
            };
            ```

            **The rules:**

            1. `[a, b]` matches an array of exactly two elements, each matching its subpattern, in order.
            2. `[]` matches an empty array.
            3. `..` matches any run of elements, even an empty one. A list pattern can have only one.
            4. Every element's subpattern can be any pattern.
            5. A null array matches no list pattern.

            **Common mistakes:**

            - Forgetting that the length counts. `["take", _]` doesn't match `take rusty key`, which is three words. `["take", ..]` does.
            - Two slices in one list pattern, as in `[.., "x", ..]`. It doesn't compile.
            - A wider arm above a narrower one. `..` can match nothing, so `["take", ..]` covers `["take"]`, and with it first, the `["take"]` arm can never be reached: **CS8510**.
            """,
        UnderTheHood = """
            **Length first, then each element.** `words is ["go", "north"]` works out like `words is not null && words.Length == 2 && words[0] == "go" && words[1] == "north"`. With a slice, the length check becomes "at least": `["take", ..]` only needs a Length of 1 or more. Elements after a slice are found from the end, with the index from the end of lesson 1.15.2: in `[.., "please"]`, the element checked is `words[^1]`.

            **The compiler counts too.** Because it knows the lengths each arm accepts, the compiler can spot an arm that can't be reached, as with `["take"]` below `["take", ..]`. It also knows a length can't be below 0, which matters in lesson 2.17.8.

            **Not only arrays.** A list pattern works on anything that has a Length or a Count and can be indexed with [ ], like the lists of Part 3. List patterns are among the newest patterns: they came in C# 11, in 2022.
            """,
        Words =
        [
            new GlossaryWord("slice pattern", "The .. inside a list pattern, which matches a run of any number of elements, even none, as in [\"take\", ..]."),
        ],
        Examples =
        [
            new WorkedExample(
                "Reading commands",
                """
                string[] typed = ["look", "go north", "take rusty key", "", "dance"];

                foreach (string line in typed)
                {
                    string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    string reply = words switch
                    {
                        [] => "Say something.",
                        ["look"] => "A damp cellar. A ladder leads up.",
                        ["go", string place] => $"You head {place}.",
                        ["take", ..] => "You pick it up.",
                        _ => "Huh?",
                    };
                    Console.WriteLine($"> {line}");
                    Console.WriteLine(reply);
                }
                """,
                """
                This prints:

                ```text
                > look
                A damp cellar. A ladder leads up.
                > go north
                You head north.
                > take rusty key
                You pick it up.
                >
                Say something.
                > dance
                Huh?
                ```

                RemoveEmptyEntries (lesson 1.9.5) means the empty line splits into no words at all, which `[]` catches. `["go", string place]` needs exactly two words and names the second. `["take", ..]` takes any number of words after take: here, two.

                **Try this:** type `go north now`. It's three words, so the go arm doesn't match, and you get `Huh?`.
                """),
            new WorkedExample(
                "Doubles and triples",
                """
                int[][] throws = [[6, 6], [1, 1], [4, 4], [3, 5], [6, 6, 6]];

                foreach (int[] dice in throws)
                {
                    string result = dice switch
                    {
                        [6, 6, 6] => "Triple six! The crowd roars.",
                        [6, 6] => "Double six!",
                        [1, 1] => "Snake eyes.",
                        [> 3, > 3] => "Two high dice.",
                        [_, _] => "An ordinary throw.",
                        _ => "That's not two dice.",
                    };
                    Console.WriteLine(result);
                }
                """,
                """
                This prints:

                ```text
                Double six!
                Snake eyes.
                Two high dice.
                An ordinary throw.
                Triple six! The crowd roars.
                ```

                The elements are ints, so the subpatterns are constant and relational patterns. `[> 3, > 3]` needs both dice above 3, so [4, 4] matches and [3, 5] doesn't. `[_, _]` takes any other pair. Length counts: [6, 6, 6] can't match a two-element pattern.

                **Try this:** move `[_, _]` to the top. Every pair now matches it, so the compiler stops you with CS8510 on each pair arm below it. The triple's arm is still fine.
                """),
            new WorkedExample(
                "The combo",
                """
                string[][] fights = [["strike", "strike", "kick"], ["block", "strike", "strike", "kick"], ["kick", "strike"]];

                foreach (string[] moves in fights)
                {
                    if (moves is [.., "strike", "strike", "kick"])
                    {
                        Console.WriteLine("Whirlwind combo!");
                    }
                    else
                    {
                        Console.WriteLine("No combo.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Whirlwind combo!
                Whirlwind combo!
                No combo.
                ```

                The slice comes first, so the pattern checks the last three moves, and the slice soaks up however many came before: none in the first fight, one block in the second. The third fight is too short.

                **Try this:** change the pattern to `["strike", "strike", "kick", ..]`. Now the combo has to open the fight, so the second fight doesn't count.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] words = ["take", "rusty", "key"];
                Console.WriteLine(words is ["take", _]);
                Console.WriteLine(words is ["take", ..]);
                """,
                "What does this print?",
                ["False, then True", "True, then True", "True, then False", "False, then False"],
                0,
                "[\"take\", _] needs exactly two elements, and there are three. The slice matches any number of elements, so the second pattern only needs take first."),
            new PredictQuestion(
                """
                string[] words = "   ".Split(' ', StringSplitOptions.RemoveEmptyEntries);
                Console.WriteLine(words is []);
                """,
                "What does this print?",
                ["True", "False", "Nothing: it stops with an exception", "Error: [] isn't a pattern"],
                0,
                "Spaces only, with RemoveEmptyEntries, leaves no words at all, and [] matches an array with no elements."),
            new PredictQuestion(
                """
                int[] dice = [6];
                Console.WriteLine(dice is [_, _, ..]);
                """,
                "What does this print?",
                ["False", "True", "6", "Error: _ and .. can't be mixed"],
                0,
                "[_, _, ..] needs at least two elements: one for each discard. The slice can match nothing, but the two discards still need something each."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.17.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Look around",
                Prompt = """
                    Write a program that reads a command, splits it into words with `Split(' ')`, and prints `A damp cellar. A ladder leads up.` if the words are exactly `["look"]`, and `Nothing happens.` otherwise. The check types `look`:

                    ```text
                    A damp cellar. A ladder leads up.
                    ```
                    """,
                Input = ["look"],
                ExpectedOutput = "A damp cellar. A ladder leads up.",
                MustContain = ["[\"look\"]"],
                Hint = "string[] words = typed.Split(' '); then if (words is [\"look\"]).",
                Solution = """
                    string typed = Console.ReadLine() ?? "";
                    string[] words = typed.Split(' ');

                    if (words is ["look"])
                    {
                        Console.WriteLine("A damp cellar. A ladder leads up.");
                    }
                    else
                    {
                        Console.WriteLine("Nothing happens.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Three commands",
                Prompt = """
                    Write a program with `string[] typed = ["look", "go north", "dance"];`. Split each line into words, and use a switch expression of list patterns: `["look"]` gives `A damp cellar.`, `["go", "north"]` gives `You climb the ladder.`, and anything else `Huh?`:

                    ```text
                    A damp cellar.
                    You climb the ladder.
                    Huh?
                    ```
                    """,
                ExpectedOutput = "A damp cellar.\nYou climb the ladder.\nHuh?",
                MustContain = ["[\"look\"] =>", "[\"go\", \"north\"] =>"],
                Hint = "Inside the foreach, string[] words = line.Split(' '); then string reply = words switch { ... };.",
                Solution = """
                    string[] typed = ["look", "go north", "dance"];

                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ');
                        string reply = words switch
                        {
                            ["look"] => "A damp cellar.",
                            ["go", "north"] => "You climb the ladder.",
                            _ => "Huh?",
                        };
                        Console.WriteLine(reply);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Reading the dice",
                Prompt = """
                    Write a program with `int[][] throws = [[6, 6], [1, 1], [3, 5]];`. For each pair of dice, a switch expression of list patterns gives `Double six!` for two sixes, `Snake eyes.` for two ones, and otherwise both dice and their total:

                    ```text
                    Double six!
                    Snake eyes.
                    3 and 5: 8
                    ```
                    """,
                ExpectedOutput = "Double six!\nSnake eyes.\n3 and 5: 8",
                MustContain = ["[6, 6] =>", "[1, 1] =>"],
                Hint = "The last arm is _ => $\"{dice[0]} and {dice[1]}: {dice[0] + dice[1]}\".",
                Solution = """
                    int[][] throws = [[6, 6], [1, 1], [3, 5]];

                    foreach (int[] dice in throws)
                    {
                        string result = dice switch
                        {
                            [6, 6] => "Double six!",
                            [1, 1] => "Snake eyes.",
                            _ => $"{dice[0]} and {dice[1]}: {dice[0] + dice[1]}",
                        };
                        Console.WriteLine(result);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.6.e4",
                Tier = ExerciseTier.Core,
                Title = "From Length to a list pattern",
                Prompt = """
                    This program checks the words with Length and indexes. Replace the condition with the list pattern `words is ["go", _]`. It still prints:

                    ```text
                    You set off.
                    Go where?
                    You set off.
                    ```
                    """,
                StarterCode = """
                    string[] typed = ["go north", "go", "go east"];

                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ');
                        if (words.Length == 2 && words[0] == "go")
                        {
                            Console.WriteLine("You set off.");
                        }
                        else
                        {
                            Console.WriteLine("Go where?");
                        }
                    }
                    """,
                ExpectedOutput = "You set off.\nGo where?\nYou set off.",
                MustContain = ["words is [\"go\", _]"],
                MustNotContain = ["Length", "&&"],
                Hint = "Two elements: the first must be go, and the second can be anything.",
                Solution = """
                    string[] typed = ["go north", "go", "go east"];

                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ');
                        if (words is ["go", _])
                        {
                            Console.WriteLine("You set off.");
                        }
                        else
                        {
                            Console.WriteLine("Go where?");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: take what?",
                Prompt = """
                    Without looking back, write a program with `string[] typed = ["take", "take rusty key", "take lamp"];`. Split each line into words and use a switch expression: `["take"]` alone gives `Take what?`, and `["take", ..]` gives `You take the` and the rest of the words, joined with spaces. Join them with `string.Join(" ", words[1..])`, the range from lesson 1.15.2:

                    ```text
                    Take what?
                    You take the rusty key.
                    You take the lamp.
                    ```
                    """,
                ExpectedOutput = "Take what?\nYou take the rusty key.\nYou take the lamp.",
                MustContain = ["[\"take\"] =>", "[\"take\", ..] =>"],
                Hint = "[\"take\"] has to come first: the slice can match no words at all, so [\"take\", ..] would catch a lone take too. End with a _ arm for anything else.",
                Solution = """
                    string[] typed = ["take", "take rusty key", "take lamp"];

                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ');
                        string reply = words switch
                        {
                            ["take"] => "Take what?",
                            ["take", ..] => $"You take the {string.Join(" ", words[1..])}.",
                            _ => "Huh?",
                        };
                        Console.WriteLine(reply);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The whirlwind combo",
                Prompt = """
                    Write a program with `string[][] fights = [["strike", "strike", "kick"], ["block", "strike", "strike", "kick"], ["strike", "kick"]];`. A fight ends in a whirlwind combo when its last three moves are strike, strike, kick, checked with `[.., "strike", "strike", "kick"]`. Print the fight's number from 1 and the result:

                    ```text
                    Fight 1: Whirlwind combo!
                    Fight 2: Whirlwind combo!
                    Fight 3: No combo.
                    ```
                    """,
                ExpectedOutput = "Fight 1: Whirlwind combo!\nFight 2: Whirlwind combo!\nFight 3: No combo.",
                MustContain = ["[.., \"strike\", \"strike\", \"kick\"]"],
                Hint = "A for loop gives you the number as i + 1, and fights[i] is one fight's moves.",
                Solution = """
                    string[][] fights = [["strike", "strike", "kick"], ["block", "strike", "strike", "kick"], ["strike", "kick"]];

                    for (int i = 0; i < fights.Length; i++)
                    {
                        if (fights[i] is [.., "strike", "strike", "kick"])
                        {
                            Console.WriteLine($"Fight {i + 1}: Whirlwind combo!");
                        }
                        else
                        {
                            Console.WriteLine($"Fight {i + 1}: No combo.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Who leads the party?",
                Prompt = """
                    Write a program with `string[][] parties = [["Ayla"], ["Bram", "Corin", "Dara"], ["Wren", "Oswin", "Tamsin", "Hale"]];`. For each party, `[string leader]` means one hero, who goes alone; otherwise `[string first, ..]` names the leader of a bigger party. Then count the parties big enough for the dungeon, at least three heroes, with `is [_, _, _, ..]`:

                    ```text
                    Ayla goes alone.
                    Bram leads a party of 3.
                    Wren leads a party of 4.
                    Ready for the dungeon: 2
                    ```
                    """,
                ExpectedOutput = "Ayla goes alone.\nBram leads a party of 3.\nWren leads a party of 4.\nReady for the dungeon: 2",
                MustContain = ["[string leader]", "[string first, ..]", "[_, _, _, ..]"],
                MustNotContain = ["Ready for the dungeon: 2"],
                Hint = "An if and an else if with the first two patterns, using party.Length for the size, then a separate if for the count.",
                Solution = """
                    string[][] parties = [["Ayla"], ["Bram", "Corin", "Dara"], ["Wren", "Oswin", "Tamsin", "Hale"]];
                    int ready = 0;

                    foreach (string[] party in parties)
                    {
                        if (party is [string leader])
                        {
                            Console.WriteLine($"{leader} goes alone.");
                        }
                        else if (party is [string first, ..])
                        {
                            Console.WriteLine($"{first} leads a party of {party.Length}.");
                        }

                        if (party is [_, _, _, ..])
                        {
                            ready++;
                        }
                    }

                    Console.WriteLine($"Ready for the dungeon: {ready}");
                    """,
            },
            new Exercise
            {
                Id = "2.17.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The rune lock",
                Prompt = """
                    A vault door opens for a chant of runes that starts with sun, ends with moon, and has at least one rune between. Give the player three tries. For each, print `Try` and its number, read a line, and split it into words with RemoveEmptyEntries. Answer with a switch expression of list patterns, in this order:

                    - no words, `[]`: `The lock waits.`
                    - `["sun", "moon"]`: `Too quick. Something is missing.`
                    - sun, at least one rune, then moon, written `["sun", _, .., "moon"]`: `The vault opens.`
                    - anything starting with moon, `["moon", ..]`: `The lock grinds: moon never comes first.`
                    - anything else: `Nothing happens.`

                    Stop asking as soon as the vault opens. The check types `moon sun`, then `sun moon`, then `sun ember moon`:

                    ```text
                    Try 1:
                    The lock grinds: moon never comes first.
                    Try 2:
                    Too quick. Something is missing.
                    Try 3:
                    The vault opens.
                    ```
                    """,
                Input = ["moon sun", "sun moon", "sun ember moon"],
                ExpectedOutput = "Try 1:\nThe lock grinds: moon never comes first.\nTry 2:\nToo quick. Something is missing.\nTry 3:\nThe vault opens.",
                MustContain = ["[\"sun\", _, .., \"moon\"] =>", "[\"moon\", ..] =>", "[] =>"],
                Hint = "A for loop from 1 to 3. After printing the answer, break if it was the opening line: compare the reply with \"The vault opens.\".",
                Solution = """
                    for (int attempt = 1; attempt <= 3; attempt++)
                    {
                        Console.WriteLine($"Try {attempt}:");
                        string chant = Console.ReadLine() ?? "";
                        string[] runes = chant.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        string reply = runes switch
                        {
                            [] => "The lock waits.",
                            ["sun", "moon"] => "Too quick. Something is missing.",
                            ["sun", _, .., "moon"] => "The vault opens.",
                            ["moon", ..] => "The lock grinds: moon never comes first.",
                            _ => "Nothing happens.",
                        };
                        Console.WriteLine(reply);

                        if (reply == "The vault opens.")
                        {
                            break;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.17.6.d1",
                Prompt = """
                    This should answer a lone `take` with `Take what?`, but Sharpen reports **CS8510**: The pattern has already been handled by a previous arm of the switch expression. Fix the order of the arms so it prints:

                    ```text
                    Take what?
                    You pick it up.
                    ```
                    """,
                BrokenCode = """
                    string[] typed = ["take", "take lamp"];

                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ');
                        string reply = words switch
                        {
                            ["take", ..] => "You pick it up.",
                            ["take"] => "Take what?",
                            _ => "Huh?",
                        };
                        Console.WriteLine(reply);
                    }
                    """,
                ExpectedOutput = "Take what?\nYou pick it up.",
                Hint = "The slice can match no elements at all. So which arm already catches a lone take?",
                Solution = """
                    string[] typed = ["take", "take lamp"];

                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ');
                        string reply = words switch
                        {
                            ["take"] => "Take what?",
                            ["take", ..] => "You pick it up.",
                            _ => "Huh?",
                        };
                        Console.WriteLine(reply);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.17.6.d2",
                Prompt = """
                    Taking things with longer names doesn't work: for `take rusty key` this prints `Huh?`. It should print:

                    ```text
                    You pick it up.
                    You pick it up.
                    ```
                    """,
                BrokenCode = """
                    string[] typed = ["take lamp", "take rusty key"];

                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ');
                        string reply = words switch
                        {
                            ["take", _] => "You pick it up.",
                            _ => "Huh?",
                        };
                        Console.WriteLine(reply);
                    }
                    """,
                ExpectedOutput = "You pick it up.\nYou pick it up.",
                Hint = "[\"take\", _] needs exactly two words. Which pattern matches take followed by any number of words?",
                Solution = """
                    string[] typed = ["take lamp", "take rusty key"];

                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ');
                        string reply = words switch
                        {
                            ["take", ..] => "You pick it up.",
                            _ => "Huh?",
                        };
                        Console.WriteLine(reply);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does words is [\"go\", \"north\"] check?",
                null,
                ["That words has exactly two elements: go, then north", "That words contains go and north somewhere", "That words starts with go and north, whatever follows", "That go and north are in words, in any order"],
                0,
                "A list pattern without a slice needs exactly that many elements, each matching its subpattern in order."),
            new QuizQuestion(
                "What does .. match inside a list pattern?",
                null,
                ["A run of any number of elements, even none", "Exactly one element", "At least one element", "The rest of the program"],
                0,
                "It's a slice pattern. Because it can match nothing, [\"take\", ..] matches a lone take as well."),
            new QuizQuestion(
                "Does [_, _, ..] match an array holding one element?",
                null,
                ["No: each discard needs an element, so it needs at least two", "Yes: the slice makes up the rest", "Yes: discards match missing elements too", "Only if the element isn't null"],
                0,
                "The discards match any value, but there must be a value there to match."),
            new QuizQuestion(
                "Which of these doesn't compile?",
                null,
                ["[.., \"x\", ..]", "[\"x\", ..]", "[.., \"x\"]", "[]"],
                0,
                "A list pattern can have only one slice. With two, there'd be no single way to split the elements between them."),
            new QuizQuestion(
                "words holds null. What does words is [] give?",
                null,
                ["false", "true", "It stops with a NullReferenceException", "It doesn't compile"],
                0,
                "A list pattern checks for null before reading the Length, and null matches no list pattern, not even the empty one."),
        ],
        RecapCards =
        [
            new RecapCard("2.17.6.c1", "What is a list pattern?", "A pattern that checks an array element by element, in order, as in words is [\"go\", \"north\"]. Without a slice, the length must match exactly."),
            new RecapCard("2.17.6.c2", "What does .. mean inside a list pattern?", "It's a slice pattern: any run of elements, even none. Only one is allowed per list pattern."),
            new RecapCard("2.17.6.c3", "How do you match any array that starts with \"take\"?", "[\"take\", ..]"),
            new RecapCard("2.17.6.c4", "Why must [\"take\"] come before [\"take\", ..]?", "The slice can match nothing, so [\"take\", ..] already covers a lone take. Below it, [\"take\"] could never be reached: CS8510."),
        ],
    };

    private static LessonContent VarAndDiscardPatterns() => new()
    {
        LessonId = "2.17.7",
        Concept = """
            Lesson 2.17.6 picked an element out with a type pattern: `["go", string place]`. The type isn't really checking anything there, because every element of a string array is a string. A **var pattern** says what you mean: `["go", var place]`. It always matches, and it gives the value a name, with a type the compiler works out for you, as var does (lesson 1.11.2).

            Its twin is the **discard**, `_`, which you know from switch arms. Inside bigger patterns it does the same job: it matches anything and names nothing. var keeps a part; `_` lets it go.

            On their own, neither tests anything. That's exactly what makes them useful inside other patterns. A list, positional or property pattern checks some of the parts and hands you the others: `["take", .. var rest]`, `(var x, 0)`, `{ MainHand: var weapon }`.

            When the player types `go north`, the program needs to know two things: that it's a go command, which the pattern checks, and where to, which the var pattern hands over. When two dice land, the question is whether they're the same, whatever the number.

            Think of a form at the guild hall. Some boxes say "write your name here", and some say "office use only". You fill in the first kind and leave the second. The clerk reads the boxes that matter and doesn't care what's in the rest.

            **Where to?**

            ```
            string[] words = "go north".Split(' ');

            if (words is ["go", var place])
            {
                Console.WriteLine($"You head {place}.");
            }
            ```

            ```text
            You head north.
            ```

            **Piece by piece:**

            - `var place` is a var pattern. It matches whatever the second element is, and names it place.
            - The compiler works out place's type from the array: string.
            - The list pattern still checks everything else: exactly two elements, and the first is `"go"`.

            **Adding a condition: when.** Patterns only hold values known before the program runs, so some questions are out of their reach. Are the two dice the same? Is this blow more than the hero's health right now? A **when clause** adds an ordinary condition to an arm:

            ```
            string result = dice switch
            {
                [var a, var b] when a == b => $"A double {a}!",
                _ => "No double.",
            };
            ```

            The arm matches only when the pattern matches and the condition is true. If the condition is false, the next arm is tried. The condition can use the pattern's names, variables and any other code.

            **The rules:**

            1. `var name` matches anything, even null, and names it. Its type is the type of the part it matched.
            2. `_` matches anything and names nothing. Use it for parts you don't need.
            3. A when clause goes after the pattern: `pattern when condition =>`. The arm runs only when both match.
            4. A when clause can use the pattern's names, any variables, and any C# that gives a bool.
            5. Switch expressions and switch statements take when, as in `case [var a, var b] when a == b:`. After is, use && instead.

            **Common mistakes:**

            - The same name twice in one pattern, hoping it means "the same value": `[var a, var a]` is **CS0128**, A local variable or function named 'a' is already defined in this scope. Use two names and a when clause.
            - An arm with a when clause below the same pattern without one. With `[var a, var b] =>` above `[var a, var b] when a == b =>`, the second can never be reached: **CS8510**.
            - Expecting var to skip null. It matches null too. When that matters, use a type pattern, which never matches null.
            """,
        UnderTheHood = """
            **A name costs nothing.** A var pattern doesn't test anything, so it adds no work: it's just a name for a value the pattern has already reached. That's also why a var pattern on its own, `var x =>`, works like a discard that remembers what it caught.

            **when is just code.** A when clause runs after its pattern has matched, as an ordinary bool expression, and the compiler can't see inside it. It can't use the condition in its decision tree, or to work out which arms can be reached, or whether every value has an answer. So an arm with a when clause always leaves the door open for the arms below it. Lesson 2.17.8 shows why that matters.

            **Older code.** Before C# 9 brought relational patterns, a range in a switch was written with a var pattern and a when: `case var n when n < 25:`. You'll still meet it. Today `case < 25:` says the same thing more simply, so keep when for what patterns can't say: comparing parts with each other, and comparing with variables.
            """,
        Words =
        [
            new GlossaryWord("when clause", "The word when and a condition after a pattern in a switch, as in [var a, var b] when a == b. The arm only matches if the condition is true too."),
        ],
        Examples =
        [
            new WorkedExample(
                "Picking out the parts",
                """
                string[] typed = ["go north", "go", "take rusty key", "take"];

                foreach (string line in typed)
                {
                    string[] words = line.Split(' ');
                    string reply = words switch
                    {
                        ["go"] => "Go where?",
                        ["go", var place] => $"You head {place}.",
                        ["take"] => "Take what?",
                        ["take", .. var rest] => $"You take the {string.Join(" ", rest)}.",
                        _ => "Huh?",
                    };
                    Console.WriteLine(reply);
                }
                """,
                """
                This prints:

                ```text
                You head north.
                Go where?
                You take the rusty key.
                Take what?
                ```

                `var place` names the second word. `.. var rest` is a slice with a var pattern inside it: it names the whole run of words after take, as a string array, so string.Join can put them back together with spaces.

                The arms for a lone go and a lone take come first, as in lesson 2.17.6: a slice can match nothing at all.

                **Try this:** add an arm `["say", .. var speech] => ...` that prints what the hero says, in quotes.
                """),
            new WorkedExample(
                "Doubles",
                """
                int[][] throws = [[4, 4], [2, 5], [6, 6], [1, 3]];

                foreach (int[] dice in throws)
                {
                    string result = dice switch
                    {
                        [6, 6] => "Double six! Roll again.",
                        [var a, var b] when a == b => $"A double {a}.",
                        [var a, var b] => $"{a} and {b}: {a + b}",
                        _ => "That's not two dice.",
                    };
                    Console.WriteLine(result);
                }
                """,
                """
                This prints:

                ```text
                A double 4.
                2 and 5: 7
                Double six! Roll again.
                1 and 3: 4
                ```

                No pattern can say "the two elements are equal", because a pattern can't compare one part with another. So the second arm names both dice with var patterns, and its when clause compares them. For [2, 5] the condition is false, and the third arm, with the same pattern and no condition, takes over.

                Each arm has its own a and b: names belong to their arm.

                **Try this:** swap the second and third arms. It's CS8510: the arm without when catches every pair first.
                """),
            new WorkedExample(
                "Against the health she has now",
                """
                int health = 30;
                int[] blows = [0, 12, 35];

                foreach (int blow in blows)
                {
                    string result = blow switch
                    {
                        0 => "The wolf misses.",
                        var damage when damage >= health => $"{damage} damage. Ayla falls.",
                        var damage => $"{damage} damage. Ayla stands.",
                    };
                    Console.WriteLine(result);
                }
                """,
                """
                This prints:

                ```text
                The wolf misses.
                12 damage. Ayla stands.
                35 damage. Ayla falls.
                ```

                health is a variable, so `>= health` can't be a pattern. The when clause does the comparison instead. The last arm is a var pattern on its own: it matches every value left, like a discard, but keeps a name for it.

                **Try this:** change health to 10 before the loop. Now the 12 is enough to make her fall.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] words = ["take", "rusty", "key"];
                if (words is ["take", .. var rest])
                {
                    Console.WriteLine(rest.Length);
                }
                """,
                "What does this print?",
                ["2", "3", "1", "rusty key"],
                0,
                "The slice takes every word after take, and the var pattern names that run as a new array: rusty and key, two elements."),
            new PredictQuestion(
                """
                int roll = 4;
                string result = roll switch
                {
                    var n when n > 5 => "high",
                    _ => "low",
                };
                Console.WriteLine(result);
                """,
                "What does this print?",
                ["low", "high", "4", "Error: var n can't be used with when"],
                0,
                "var n matches 4, but the when clause is false, so the arm doesn't match. The next arm is tried, and the discard takes it."),
            new PredictQuestion(
                """
                int[] dice = [3, 3];
                string result = dice switch
                {
                    [var a, var a] => "a double",
                    _ => "no double",
                };
                Console.WriteLine(result);
                """,
                "What happens?",
                ["Error CS0128: a is declared twice", "It prints a double", "It prints no double", "It prints a double for any two dice"],
                0,
                "Every var pattern declares a new name, and one pattern can't declare the same name twice. To ask whether the dice match, write [var a, var b] when a == b."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.17.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Where to?",
                Prompt = """
                    Write a program with `string[] typed = ["go north", "go west"];`. Split each line into words, and if the words match `["go", var place]`, print where the hero heads:

                    ```text
                    You head north.
                    You head west.
                    ```
                    """,
                ExpectedOutput = "You head north.\nYou head west.",
                MustContain = ["[\"go\", var place]"],
                Hint = "Inside the foreach: string[] words = line.Split(' '); then if (words is [\"go\", var place]).",
                Solution = """
                    string[] typed = ["go north", "go west"];

                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ');
                        if (words is ["go", var place])
                        {
                            Console.WriteLine($"You head {place}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Any double",
                Prompt = """
                    Write a program with `int[][] throws = [[4, 4], [2, 5], [6, 6]];`. For each pair, a switch expression with `[var a, var b] when a == b` gives `A double` and the number, and a discard gives `No double.`:

                    ```text
                    A double 4!
                    No double.
                    A double 6!
                    ```
                    """,
                ExpectedOutput = "A double 4!\nNo double.\nA double 6!",
                MustContain = ["[var a, var b] when a == b =>"],
                Hint = "The first arm is [var a, var b] when a == b => $\"A double {a}!\". The second is the discard.",
                Solution = """
                    int[][] throws = [[4, 4], [2, 5], [6, 6]];

                    foreach (int[] dice in throws)
                    {
                        string result = dice switch
                        {
                            [var a, var b] when a == b => $"A double {a}!",
                            _ => "No double.",
                        };
                        Console.WriteLine(result);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Against her health",
                Prompt = """
                    Ayla has 18 health, but this switch checks the blows against a fixed 30, so a blow of 20 leaves her standing. Replace the `>= 30` arm with `var damage when damage >= health`, so the check uses her real health:

                    ```text
                    The wolf misses.
                    12 damage. Ayla stands.
                    20 damage. Ayla falls.
                    ```
                    """,
                StarterCode = """
                    int health = 18;
                    int[] blows = [0, 12, 20];

                    foreach (int blow in blows)
                    {
                        string result = blow switch
                        {
                            0 => "The wolf misses.",
                            >= 30 => $"{blow} damage. Ayla falls.",
                            _ => $"{blow} damage. Ayla stands.",
                        };
                        Console.WriteLine(result);
                    }
                    """,
                ExpectedOutput = "The wolf misses.\n12 damage. Ayla stands.\n20 damage. Ayla falls.",
                MustContain = ["var damage when damage >= health =>"],
                Hint = "A pattern can't hold the variable health, but a when clause can. The arm's result can use damage.",
                Solution = """
                    int health = 18;
                    int[] blows = [0, 12, 20];

                    foreach (int blow in blows)
                    {
                        string result = blow switch
                        {
                            0 => "The wolf misses.",
                            var damage when damage >= health => $"{damage} damage. Ayla falls.",
                            _ => $"{blow} damage. Ayla stands.",
                        };
                        Console.WriteLine(result);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.7.e4",
                Tier = ExerciseTier.Core,
                Title = "On the river",
                Prompt = """
                    Write a positional record `Point` with ints `X` and `Y`. The river runs along Y 0. For the points (3, 0), (0, 2) and (5, 0), a switch expression with `(var x, 0)` says how far east along the river each one is, and a discard covers the rest:

                    ```text
                    (3, 0): on the river, 3 miles east
                    (0, 2): away from the river
                    (5, 0): on the river, 5 miles east
                    ```
                    """,
                ExpectedOutput = "(3, 0): on the river, 3 miles east\n(0, 2): away from the river\n(5, 0): on the river, 5 miles east",
                MustContain = ["(var x, 0) =>", "record Point("],
                Hint = "(var x, 0) => $\"on the river, {x} miles east\". The var pattern names the X; the 0 checks the Y.",
                Solution = """
                    Point[] spots = [new Point(3, 0), new Point(0, 2), new Point(5, 0)];

                    foreach (Point spot in spots)
                    {
                        string place = spot switch
                        {
                            (var x, 0) => $"on the river, {x} miles east",
                            _ => "away from the river",
                        };
                        Console.WriteLine($"({spot.X}, {spot.Y}): {place}");
                    }

                    record Point(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.17.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: take the rest",
                Prompt = """
                    Without looking back, write a program with `string[] typed = ["take", "take rusty key", "dance"];`. For each line, a switch expression on its words answers `["take"]` with `Take what?`, takes the rest of the words with `["take", .. var rest]`, and answers anything else with `Huh?`:

                    ```text
                    Take what?
                    You take the rusty key.
                    Huh?
                    ```
                    """,
                ExpectedOutput = "Take what?\nYou take the rusty key.\nHuh?",
                MustContain = ["[\"take\", .. var rest] =>"],
                Hint = "rest is a string array of the words after take. string.Join(\" \", rest) puts them back together.",
                Solution = """
                    string[] typed = ["take", "take rusty key", "dance"];

                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ');
                        string reply = words switch
                        {
                            ["take"] => "Take what?",
                            ["take", .. var rest] => $"You take the {string.Join(" ", rest)}.",
                            _ => "Huh?",
                        };
                        Console.WriteLine(reply);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Who brings what",
                Prompt = """
                    Write records `Weapon`, with a string `Name` and an int `Damage`, and `Hero`, with a string `Name`, an int `Level` and a Weapon `MainHand`. Only heroes of level 5 or more join the hunt. Find them, and name their weapon's name in the same pattern, with `{ Level: >= 5, MainHand.Name: var weapon }`. The heroes are Ayla (level 6, Iron axe, 12), Bram (level 3, Ash bow, 7) and Corin (level 9, War hammer, 15):

                    ```text
                    Ayla brings the Iron axe.
                    Corin brings the War hammer.
                    ```
                    """,
                ExpectedOutput = "Ayla brings the Iron axe.\nCorin brings the War hammer.",
                MustContain = ["{ Level: >= 5, MainHand.Name: var weapon }"],
                Hint = "if (hero is { Level: >= 5, MainHand.Name: var weapon }). The var pattern sits at the end of an extended property path.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 6, new Weapon("Iron axe", 12)), new Hero("Bram", 3, new Weapon("Ash bow", 7)), new Hero("Corin", 9, new Weapon("War hammer", 15))];

                    foreach (Hero hero in party)
                    {
                        if (hero is { Level: >= 5, MainHand.Name: var weapon })
                        {
                            Console.WriteLine($"{hero.Name} brings the {weapon}.");
                        }
                    }

                    record Weapon(string Name, int Damage);

                    record Hero(string Name, int Level, Weapon MainHand);
                    """,
            },
            new Exercise
            {
                Id = "2.17.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The shop counter",
                Prompt = """
                    Everything in the shop costs 10 gold, and you start with 15. Write a program with `string[] typed = ["buy lamp", "buy rope", "sell bone", "buy rope"];`. Split each line, and use a switch statement:

                    - `case ["buy", var item] when gold >= 10:` takes 10 gold and prints what you bought and the gold left.
                    - `case ["buy", var wanted]:` prints that you can't afford it.
                    - `case ["sell", var junk]:` adds 5 gold and prints what you sold and the gold left.
                    - `default:` prints `The shopkeeper frowns.`

                    ```text
                    You buy the lamp. 5 gold left.
                    You can't afford the rope.
                    You sell the bone. 10 gold left.
                    You buy the rope. 0 gold left.
                    ```
                    """,
                ExpectedOutput = "You buy the lamp. 5 gold left.\nYou can't afford the rope.\nYou sell the bone. 10 gold left.\nYou buy the rope. 0 gold left.",
                MustContain = ["case [\"buy\", var item] when gold >= 10:", "case [\"buy\", var wanted]:", "case [\"sell\", var junk]:"],
                MustNotContain = ["5 gold left"],
                Hint = "gold is a variable, so the price check goes in a when clause. The buy case with when must come before the one without.",
                Solution = """
                    string[] typed = ["buy lamp", "buy rope", "sell bone", "buy rope"];
                    int gold = 15;

                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ');
                        switch (words)
                        {
                            case ["buy", var item] when gold >= 10:
                                gold -= 10;
                                Console.WriteLine($"You buy the {item}. {gold} gold left.");
                                break;
                            case ["buy", var wanted]:
                                Console.WriteLine($"You can't afford the {wanted}.");
                                break;
                            case ["sell", var junk]:
                                gold += 5;
                                Console.WriteLine($"You sell the {junk}. {gold} gold left.");
                                break;
                            default:
                                Console.WriteLine("The shopkeeper frowns.");
                                break;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Reading the fight log",
                Prompt = """
                    A fight against a wolf with 30 health was written down as a log: `string[] log = ["Ayla hits 12", "Bram misses", "Ayla hits 9", "Bram hits 15", "Ayla sings"];`. Read it with a switch statement on each line's words:

                    - `case [var who, "misses"]:` prints who missed.
                    - `case [var who, "hits", var amount] when int.Parse(amount) >= wolfHealth:` is the killing blow: it sets the wolf's health to 0.
                    - `case [var who, "hits", var amount]:` takes the amount off the wolf's health and prints what's left.
                    - `default:` prints `Unreadable:` and the line.

                    After the log, print `The wolf is down.` if its health is 0, and `The wolf limps away.` otherwise:

                    ```text
                    Ayla hits for 12. The wolf has 18 left.
                    Bram misses.
                    Ayla hits for 9. The wolf has 9 left.
                    Bram lands the killing blow!
                    Unreadable: Ayla sings
                    The wolf is down.
                    ```
                    """,
                ExpectedOutput = "Ayla hits for 12. The wolf has 18 left.\nBram misses.\nAyla hits for 9. The wolf has 9 left.\nBram lands the killing blow!\nUnreadable: Ayla sings\nThe wolf is down.",
                MustContain = ["case [var who, \"misses\"]:", "when int.Parse(amount) >= wolfHealth:", "default:"],
                MustNotContain = ["has 18 left"],
                Hint = "Keep int wolfHealth = 30; above the loop. Each case's names belong to that case, so two cases can both use who and amount.",
                Solution = """
                    string[] log = ["Ayla hits 12", "Bram misses", "Ayla hits 9", "Bram hits 15", "Ayla sings"];
                    int wolfHealth = 30;

                    foreach (string line in log)
                    {
                        string[] words = line.Split(' ');
                        switch (words)
                        {
                            case [var who, "misses"]:
                                Console.WriteLine($"{who} misses.");
                                break;
                            case [var who, "hits", var amount] when int.Parse(amount) >= wolfHealth:
                                wolfHealth = 0;
                                Console.WriteLine($"{who} lands the killing blow!");
                                break;
                            case [var who, "hits", var amount]:
                                wolfHealth -= int.Parse(amount);
                                Console.WriteLine($"{who} hits for {amount}. The wolf has {wolfHealth} left.");
                                break;
                            default:
                                Console.WriteLine($"Unreadable: {line}");
                                break;
                        }
                    }

                    if (wolfHealth == 0)
                    {
                        Console.WriteLine("The wolf is down.");
                    }
                    else
                    {
                        Console.WriteLine("The wolf limps away.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.17.7.d1",
                Prompt = """
                    This should spot any double, but Sharpen reports **CS0128**: A local variable or function named 'a' is already defined in this scope. Using a name twice doesn't mean "the same value". Fix the arm so it prints:

                    ```text
                    A double 3.
                    No double.
                    ```
                    """,
                BrokenCode = """
                    int[][] throws = [[3, 3], [2, 5]];

                    foreach (int[] dice in throws)
                    {
                        string result = dice switch
                        {
                            [var a, var a] => $"A double {a}.",
                            _ => "No double.",
                        };
                        Console.WriteLine(result);
                    }
                    """,
                ExpectedOutput = "A double 3.\nNo double.",
                Hint = "Give each die its own name, then compare them in a when clause.",
                Solution = """
                    int[][] throws = [[3, 3], [2, 5]];

                    foreach (int[] dice in throws)
                    {
                        string result = dice switch
                        {
                            [var a, var b] when a == b => $"A double {a}.",
                            _ => "No double.",
                        };
                        Console.WriteLine(result);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.17.7.d2",
                Prompt = """
                    Doubles should be named, but Sharpen reports **CS8510**: The pattern has already been handled by a previous arm of the switch expression. Fix it so it prints:

                    ```text
                    A double 4.
                    2 and 5: 7
                    ```
                    """,
                BrokenCode = """
                    int[][] throws = [[4, 4], [2, 5]];

                    foreach (int[] dice in throws)
                    {
                        string result = dice switch
                        {
                            [var a, var b] => $"{a} and {b}: {a + b}",
                            [var a, var b] when a == b => $"A double {a}.",
                            _ => "That's not two dice.",
                        };
                        Console.WriteLine(result);
                    }
                    """,
                ExpectedOutput = "A double 4.\n2 and 5: 7",
                Hint = "The arm without a when clause matches every pair. Which arm should get the first look?",
                Solution = """
                    int[][] throws = [[4, 4], [2, 5]];

                    foreach (int[] dice in throws)
                    {
                        string result = dice switch
                        {
                            [var a, var b] when a == b => $"A double {a}.",
                            [var a, var b] => $"{a} and {b}: {a + b}",
                            _ => "That's not two dice.",
                        };
                        Console.WriteLine(result);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does var place do in [\"go\", var place]?",
                null,
                ["Matches any second element and names it place", "Checks that the second element is a variable", "Matches only a second element that isn't null", "Makes the array one element longer"],
                0,
                "A var pattern always matches and gives the value a name. The list pattern around it does the checking."),
            new QuizQuestion(
                "What's the difference between var x and _ inside a pattern?",
                null,
                ["Both match anything; var x gives the value a name, and _ doesn't", "var x matches only non-null values, and _ matches null", "_ matches only one element, and var x any number", "There's none: they're two spellings of the same thing"],
                0,
                "Keep a part with var; let it go with the discard."),
            new QuizQuestion(
                "When does the arm [var a, var b] when a == b => ... match?",
                null,
                ["When there are exactly two elements and they're equal", "When there are two elements, whatever they are", "When a and b are already variables", "Never: when can't use names from the pattern"],
                0,
                "The pattern needs two elements and names them; the when clause then needs them to be equal. Both must succeed."),
            new QuizQuestion(
                "health is an ordinary variable. How can a switch arm compare damage with it?",
                null,
                ["var damage when damage >= health", ">= health", "health or more", "It can't: switches only compare with constants"],
                0,
                "Patterns only hold constants, but a when clause is ordinary code, so it can use any variable."),
            new QuizQuestion(
                "Does a var pattern match null?",
                null,
                ["Yes: it matches everything, null included", "No: var never holds null", "Only in a switch statement", "Only for strings"],
                0,
                "A var pattern does no checking at all. When a part might be null and that matters, use a type pattern instead."),
        ],
        RecapCards =
        [
            new RecapCard("2.17.7.c1", "What is a var pattern?", "var name: a pattern that always matches and names the value, with the type the compiler works out. It's for picking parts out of bigger patterns."),
            new RecapCard("2.17.7.c2", "var x or _ inside a pattern?", "Both match anything. var x keeps the value under a name; _ throws it away."),
            new RecapCard("2.17.7.c3", "What does a when clause do?", "It adds an ordinary condition to a switch arm or case: pattern when condition. If the condition is false, the next arm is tried."),
            new RecapCard("2.17.7.c4", "What can a when clause do that a pattern can't?", "Use variables, and compare parts with each other, as in [var a, var b] when a == b."),
        ],
    };

    private static LessonContent CoveringEveryCase() => new()
    {
        LessonId = "2.17.8",
        Concept = """
            A switch expression has to hand back a value, whatever it's given. A switch with an answer for every possible value is **exhaustive**. A `_` arm makes any switch exhaustive in one stroke. But it also hides gaps: forget an arm, now or months later, and the value quietly lands in `_` with the wrong answer. When the arms can cover every value on their own, leave the `_` out. Then the compiler checks the coverage for you, and warns the moment a case is missing.

            A door can be locked or not, and the hero can have the key or not: four combinations, and each needs the right line. Miss one, and with no `_` the compiler tells you which.

            Think of a checklist before a long trip, with a box for each thing you need. A box marked "everything else" would always be ticked, and you'd never notice the rope was missing.

            **Every combination, no discard:**

            ```
            bool hasKey = false;
            bool isLocked = true;

            string door = (hasKey, isLocked) switch
            {
                (_, false) => "The door swings open.",
                (true, true) => "You turn the key.",
                (false, true) => "It won't budge.",
            };
            Console.WriteLine(door);
            ```

            ```text
            It won't budge.
            ```

            **Piece by piece:**

            - `(_, false)` covers both combinations where the door isn't locked.
            - `(true, true)` and `(false, true)` cover the two where it is.
            - That's all four, so the switch is exhaustive without `_`. Adding a `_` arm now would be CS8510: there's nothing left for it to catch.
            - Delete the last arm, and the compiler warns: **CS8509**, The switch expression does not handle all possible values of its input type (it is not exhaustive). For example, the pattern '(false, true)' is not covered.

            **What the compiler can count:**

            - bool: true and false.
            - Whole numbers, with relational patterns: `< 0`, `0` and `> 0` cover every int.
            - Tuples: every combination of their parts.
            - Arrays, by length: `[]`, `[_]` and `[_, _, ..]` cover them all, because a length is never below 0.
            - Property and positional patterns, through the values of their parts.
            - Types: an arm for a base type covers its whole family.

            **What it can't count:**

            - Strings. There's no end to them, so a switch on text always needs `_`.
            - when clauses. The compiler can't see inside them, so it never counts on them.
            - doubles. `< 0`, `0` and `> 0` miss one value a double can hold: NaN, "not a number". CS8509 names it: `double.NaN`.
            - Enums. Lesson 1.16.2 showed that a cast can make an enum value with no name, so listing every name still leaves a gap (warning CS8524). Finish an enum switch with `_`, as that lesson did.
            - A family of types with no arm for the base type: another class could be derived from it at any time.

            **null.** When the type says a value may be null, such as `Hero?`, the compiler also checks that null has an answer. Without one, it warns with **CS8655**, The switch expression does not handle some null inputs (it is not exhaustive). For a plain `Hero`, which can't be null, there's nothing to check.

            **The rules:**

            1. A switch expression needs an answer for every value it can be given.
            2. A `_` arm gives one, and hides any gap.
            3. Where the arms can list every case, list them and leave `_` out, so the compiler checks the list.
            4. Strings, doubles, enums, when clauses and open families of types still need `_`.
            5. A switch statement needn't be exhaustive: a value with no case just runs nothing.

            **Common mistakes:**

            - A gap: warning CS8509 while compiling, then a `SwitchExpressionException` when the value turns up.
            - A `_` after arms that already cover everything: CS8510.
            - Counting on when clauses. `var n when n >= 0` and `var n when n < 0` cover every int between them, but the compiler can't tell, and warns anyway. Write `>= 0` and `< 0` as patterns.
            """,
        UnderTheHood = """
            **Gaps in the tree.** The compiler builds a decision tree from the arms (lesson 2.17.1). If any path through the tree ends without reaching an arm, the switch isn't exhaustive. To make the warning useful, the compiler walks back along that path and writes the example pattern you see in the message, such as '(false, true)'.

            **What happens at a gap.** The program still compiles. At the end of each gap the compiler adds one last step of its own: stop the program with a `SwitchExpressionException`. That's why a warning you ignore turns into a crash later, at the worst possible moment.

            **Null is checked separately.** CS8509 is about the values a type can hold; null is left to the nullable checks of unit 2.5, which is why it has its own warning, CS8655. For a `Hero` that isn't marked with ?, the compiler trusts the type and doesn't ask for a null arm.

            **Exhaustive is a tool, not a rule.** A `_` arm isn't wrong. It's right for strings and enums, and for answers that really are "anything else". Leave it out when the cases are a closed list you want kept complete: a door's states, a party's sizes, a set of bools. Then a new case means a warning, not a quiet mistake.
            """,
        Examples =
        [
            new WorkedExample(
                "Every way through the door",
                """
                bool[] keys = [true, true, false, false];
                bool[] locks = [true, false, true, false];

                for (int i = 0; i < keys.Length; i++)
                {
                    string door = (keys[i], locks[i]) switch
                    {
                        (_, false) => "The door swings open.",
                        (true, true) => "You turn the key.",
                        (false, true) => "It won't budge.",
                    };
                    Console.WriteLine($"Key {keys[i]}, locked {locks[i]}: {door}");
                }
                """,
                """
                This prints:

                ```text
                Key True, locked True: You turn the key.
                Key True, locked False: The door swings open.
                Key False, locked True: It won't budge.
                Key False, locked False: The door swings open.
                ```

                The loop tries all four combinations, and each one finds an arm. There's no `_`, and the compiler has no warning, because it has counted the combinations too.

                **Try this:** delete the `(false, true)` arm. Read the warning: CS8509 names `(false, true)` as the pattern not covered. Run it, and the third combination stops the program with a SwitchExpressionException.
                """),
            new WorkedExample(
                "Every length of command",
                """
                string[] typed = ["", "look", "take rusty key"];

                foreach (string line in typed)
                {
                    string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    string shape = words switch
                    {
                        [] => "Nothing at all.",
                        [var only] => $"Just '{only}'.",
                        [var first, .. var rest] => $"'{first}', then {rest.Length} more.",
                    };
                    Console.WriteLine(shape);
                }
                """,
                """
                This prints:

                ```text
                Nothing at all.
                Just 'look'.
                'take', then 2 more.
                ```

                No words, one word, or a first word and any number after it: there's no fourth kind of array, and the compiler knows it. A length is never below 0, so `[]`, `[var only]` and `[var first, .. var rest]` are exhaustive without `_`.

                **Try this:** change the last arm to `[var first, var second]`. Now three words or more fall through a gap: the compiler warns with CS8509, and the third line stops the program.
                """),
            new WorkedExample(
                "The empty slot",
                """
                Hero?[] slots = [new Hero("Ayla", 30), null, new Hero("Bram", 0)];

                for (int i = 0; i < slots.Length; i++)
                {
                    Console.WriteLine($"Slot {i + 1}: {Slot(slots[i])}");
                }

                string Slot(Hero? hero) => hero switch
                {
                    null => "empty",
                    { Health: <= 0 } => $"{hero.Name} has fallen",
                    { Health: > 0 } => $"{hero.Name} is ready",
                };

                record Hero(string Name, int Health);
                """,
                """
                This prints:

                ```text
                Slot 1: Ayla is ready
                Slot 2: empty
                Slot 3: Bram has fallen
                ```

                hero is a `Hero?`, so null is one of the values Slot can get, and the null arm answers it. Health is an int, and `<= 0` and `> 0` cover every int between them. So all values are covered without `_`.

                A property pattern only matches an object that isn't null, so in those two arms the compiler knows hero isn't null, and `hero.Name` needs no `!` or `?.`.

                **Try this:** delete the null arm. The compiler warns with CS8655, and the empty slot stops the program.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                bool hasKey = true;
                bool isLocked = false;

                string door = (hasKey, isLocked) switch
                {
                    (true, _) => "You have the key.",
                    (false, true) => "It won't budge.",
                };
                Console.WriteLine(door);
                """,
                "The compiler warns with CS8509. Which pattern does it name as not covered?",
                ["(false, false)", "(true, true)", "(false, true)", "_"],
                0,
                "With the key, the first arm covers both lock states. Without it, only the locked door has an arm, so no key and an unlocked door is the gap. This run has the key, so it prints You have the key. anyway."),
            new PredictQuestion(
                """
                int gold = 0;
                string purse = gold switch
                {
                    < 0 => "in debt",
                    0 => "broke",
                    > 0 => "has coin",
                };
                Console.WriteLine(purse);
                """,
                "What happens?",
                ["It prints broke, with no warning", "Warning CS8509, then it prints broke", "Warning CS8509, then a SwitchExpressionException", "Error: a switch needs a _ arm"],
                0,
                "Every int is below 0, equal to 0 or above 0, so the three arms are exhaustive. The compiler counts them and finds no gap."),
            new PredictQuestion(
                """
                double ratio = 0.5;
                string label = ratio switch
                {
                    < 0 => "negative",
                    0 => "zero",
                    > 0 => "positive",
                };
                Console.WriteLine(label);
                """,
                "What happens?",
                ["Warning CS8509 for double.NaN, then it prints positive", "It prints positive, with no warning", "Error CS8510", "A SwitchExpressionException"],
                0,
                "A double can hold NaN, which is neither below, equal to nor above 0, so the compiler warns. The program still runs, and 0.5 matches > 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.17.8.e1",
                Tier = ExerciseTier.Core,
                Title = "The missing sky",
                Prompt = """
                    This switch has no arm for night without rain, so the compiler warns with CS8509, and the last call stops the program with a SwitchExpressionException. Add the missing arm, `(false, false)`, giving `Stars over the road.`. Don't add a `_`:

                    ```text
                    Sunlight on the road.
                    Grey rain all day.
                    Rain in the dark.
                    Stars over the road.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Sky(true, false));
                    Console.WriteLine(Sky(true, true));
                    Console.WriteLine(Sky(false, true));
                    Console.WriteLine(Sky(false, false));

                    string Sky(bool isDay, bool isRaining) => (isDay, isRaining) switch
                    {
                        (true, false) => "Sunlight on the road.",
                        (true, true) => "Grey rain all day.",
                        (false, true) => "Rain in the dark.",
                    };
                    """,
                ExpectedOutput = "Sunlight on the road.\nGrey rain all day.\nRain in the dark.\nStars over the road.",
                MustContain = ["(false, false) =>"],
                MustNotContain = ["_ =>"],
                Hint = "Two bools make four combinations. Which one has no arm?",
                Solution = """
                    Console.WriteLine(Sky(true, false));
                    Console.WriteLine(Sky(true, true));
                    Console.WriteLine(Sky(false, true));
                    Console.WriteLine(Sky(false, false));

                    string Sky(bool isDay, bool isRaining) => (isDay, isRaining) switch
                    {
                        (true, false) => "Sunlight on the road.",
                        (true, true) => "Grey rain all day.",
                        (false, true) => "Rain in the dark.",
                        (false, false) => "Stars over the road.",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.17.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Debt, broke or coin",
                Prompt = """
                    Write a method `string Purse(int gold)` whose switch expression has three arms and no `_`: `< 0` is `in debt`, `0` is `broke`, and `> 0` is `has coin`. Print the answers for -5, 0 and 12:

                    ```text
                    -5: in debt
                    0: broke
                    12: has coin
                    ```
                    """,
                ExpectedOutput = "-5: in debt\n0: broke\n12: has coin",
                MustContain = ["< 0 =>", "0 =>", "> 0 =>"],
                MustNotContain = ["_ =>"],
                Hint = "Every int is below 0, equal to 0 or above 0, so three arms cover them all.",
                Solution = """
                    int[] purses = [-5, 0, 12];

                    foreach (int gold in purses)
                    {
                        Console.WriteLine($"{gold}: {Purse(gold)}");
                    }

                    string Purse(int gold) => gold switch
                    {
                        < 0 => "in debt",
                        0 => "broke",
                        > 0 => "has coin",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.17.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Three doors, no discard",
                Prompt = """
                    Write a positional record `Door` with a string `Name`, a bool `IsOpen` and a bool `IsLocked`. A switch expression of property patterns, with no `_`, says what happens: `{ IsOpen: true }` gives `stands open`, `{ IsLocked: true }` gives `is locked`, and `{ IsLocked: false }` gives `opens with a push`. The doors are the gate (open, not locked), the vault (shut, locked) and the cellar (shut, not locked):

                    ```text
                    The gate stands open.
                    The vault is locked.
                    The cellar opens with a push.
                    ```
                    """,
                ExpectedOutput = "The gate stands open.\nThe vault is locked.\nThe cellar opens with a push.",
                MustContain = ["{ IsOpen: true } =>", "{ IsLocked: true } =>", "{ IsLocked: false } =>"],
                MustNotContain = ["_ =>"],
                Hint = "After the open arm, the last two arms cover both values of IsLocked, so nothing is left over.",
                Solution = """
                    Door[] doors = [new Door("gate", true, false), new Door("vault", false, true), new Door("cellar", false, false)];

                    foreach (Door door in doors)
                    {
                        string result = door switch
                        {
                            { IsOpen: true } => "stands open",
                            { IsLocked: true } => "is locked",
                            { IsLocked: false } => "opens with a push",
                        };
                        Console.WriteLine($"The {door.Name} {result}.");
                    }

                    record Door(string Name, bool IsOpen, bool IsLocked);
                    """,
            },
            new Exercise
            {
                Id = "2.17.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Every length of party",
                Prompt = """
                    Write a method `string Size(string[] party)` with a switch expression of list patterns and no `_`: `[]` gives `no one`, `[var only]` gives that hero's name and `alone`, and `[var leader, .. var rest]` gives the leader and how many follow. Print it for `[]`, `["Ayla"]` and `["Bram", "Corin", "Dara"]`:

                    ```text
                    no one
                    Ayla alone
                    Bram and 2 more
                    ```
                    """,
                ExpectedOutput = "no one\nAyla alone\nBram and 2 more",
                MustContain = ["[] =>", "[var only] =>", "[var leader, .. var rest] =>"],
                MustNotContain = ["_ =>"],
                Hint = "rest is an array of the heroes after the leader, so rest.Length is how many follow.",
                Solution = """
                    Console.WriteLine(Size([]));
                    Console.WriteLine(Size(["Ayla"]));
                    Console.WriteLine(Size(["Bram", "Corin", "Dara"]));

                    string Size(string[] party) => party switch
                    {
                        [] => "no one",
                        [var only] => $"{only} alone",
                        [var leader, .. var rest] => $"{leader} and {rest.Length} more",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.17.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the fairness rule",
                Prompt = """
                    Emberfall's drops have a fairness rule. The first kill of a new kind of foe rolls twice. Otherwise, after 90 kills without a rare, the next drop is rare; after 40, it's at least uncommon.

                    Without looking back, write a method `string Drop(int killsWithoutRare, bool isFirstKill)` that switches on the pair with four arms and no `_`: `(_, true)` gives `Roll twice, keep the better.`, then `(>= 90, false)` gives `A rare, guaranteed.`, `(>= 40, false)` gives `Uncommon or better, guaranteed.`, and `(< 40, false)` gives `An ordinary roll.`. Print it for (12, true), (95, false), (40, false) and (7, false):

                    ```text
                    Roll twice, keep the better.
                    A rare, guaranteed.
                    Uncommon or better, guaranteed.
                    An ordinary roll.
                    ```
                    """,
                ExpectedOutput = "Roll twice, keep the better.\nA rare, guaranteed.\nUncommon or better, guaranteed.\nAn ordinary roll.",
                MustContain = ["(killsWithoutRare, isFirstKill) switch", "(_, true) =>", "(< 40, false) =>"],
                MustNotContain = ["_ =>"],
                Hint = "After (_, true), the second part is always false. The three number arms, >= 90, >= 40 and < 40, then cover every int.",
                Solution = """
                    Console.WriteLine(Drop(12, true));
                    Console.WriteLine(Drop(95, false));
                    Console.WriteLine(Drop(40, false));
                    Console.WriteLine(Drop(7, false));

                    string Drop(int killsWithoutRare, bool isFirstKill) => (killsWithoutRare, isFirstKill) switch
                    {
                        (_, true) => "Roll twice, keep the better.",
                        (>= 90, false) => "A rare, guaranteed.",
                        (>= 40, false) => "Uncommon or better, guaranteed.",
                        (< 40, false) => "An ordinary roll.",
                    };
                    """,
            },
            new Exercise
            {
                Id = "2.17.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Every bedroll answered",
                Prompt = """
                    Write a positional record `Companion` with a string `Name` and an int `Loyalty`, and a method `string Bedroll(Companion? companion)` whose switch expression covers every value with no `_`: `null` gives `empty`, `{ Loyalty: < 0 }` gives the name and `is thinking of leaving`, and `{ Loyalty: >= 0 }` gives the name and `is content`. Go through `Companion?[] camp = [new Companion("Wren", 40), null, new Companion("Oswin", -10)];`:

                    ```text
                    Bedroll 1: Wren is content
                    Bedroll 2: empty
                    Bedroll 3: Oswin is thinking of leaving
                    ```
                    """,
                ExpectedOutput = "Bedroll 1: Wren is content\nBedroll 2: empty\nBedroll 3: Oswin is thinking of leaving",
                MustContain = ["null =>", "{ Loyalty: < 0 } =>", "{ Loyalty: >= 0 } =>"],
                MustNotContain = ["_ =>"],
                Hint = "Put the null arm first. After it, the compiler knows companion isn't null, so the other arms can use companion.Name.",
                Solution = """
                    Companion?[] camp = [new Companion("Wren", 40), null, new Companion("Oswin", -10)];

                    for (int i = 0; i < camp.Length; i++)
                    {
                        Console.WriteLine($"Bedroll {i + 1}: {Bedroll(camp[i])}");
                    }

                    string Bedroll(Companion? companion) => companion switch
                    {
                        null => "empty",
                        { Loyalty: < 0 } => $"{companion.Name} is thinking of leaving",
                        { Loyalty: >= 0 } => $"{companion.Name} is content",
                    };

                    record Companion(string Name, int Loyalty);
                    """,
            },
            new Exercise
            {
                Id = "2.17.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A gap in the family",
                Prompt = """
                    This switch has arms for dragons and beasts but nothing for other monsters, so it warns with CS8509 and stops at the bandit. Add a last arm for the base type, `Monster`, giving `Draw your sword.`, so every monster is covered without a `_`:

                    ```text
                    Grey: Throw it some meat.
                    Cinder: Sneak past.
                    Rook: Draw your sword.
                    ```
                    """,
                StarterCode = """
                    Monster[] camp = [new Wolf("Grey"), new Dragon("Cinder"), new Bandit("Rook")];

                    foreach (Monster monster in camp)
                    {
                        string plan = monster switch
                        {
                            Dragon => "Sneak past.",
                            Beast => "Throw it some meat.",
                        };
                        Console.WriteLine($"{monster.Name}: {plan}");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Beast(string name) : Monster(name)
                    {
                    }

                    class Wolf(string name) : Beast(name)
                    {
                    }

                    class Dragon(string name) : Monster(name)
                    {
                    }

                    class Bandit(string name) : Monster(name)
                    {
                    }
                    """,
                ExpectedOutput = "Grey: Throw it some meat.\nCinder: Sneak past.\nRook: Draw your sword.",
                MustContain = ["Monster => \"Draw your sword.\""],
                MustNotContain = ["_ =>"],
                Hint = "A type pattern for the base type matches every monster that gets that far, so the family is covered.",
                Solution = """
                    Monster[] camp = [new Wolf("Grey"), new Dragon("Cinder"), new Bandit("Rook")];

                    foreach (Monster monster in camp)
                    {
                        string plan = monster switch
                        {
                            Dragon => "Sneak past.",
                            Beast => "Throw it some meat.",
                            Monster => "Draw your sword.",
                        };
                        Console.WriteLine($"{monster.Name}: {plan}");
                    }

                    class Monster(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Beast(string name) : Monster(name)
                    {
                    }

                    class Wolf(string name) : Beast(name)
                    {
                    }

                    class Dragon(string name) : Monster(name)
                    {
                    }

                    class Bandit(string name) : Monster(name)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The camp at night",
                Prompt = """
                    Write a positional record `Night` with an int `Hour`, a string array `Guards` and a bool `HeardWolves`. Write three methods, each a switch expression that covers every value with no `_` arm:

                    - `string Light(int hour)`: below 5 is `deep night`, below 20 is `evening`, and 20 or more is `night`.
                    - `string Watch(string[] guards)`: `[]` is `No one keeps watch.`, one guard is that guard's name and `keeps watch alone.`, and two or more, `[var first, var second, ..]`, is both names and `keep watch.`.
                    - `string Danger(bool heardWolves, string[] guards)`, switching on the pair: `(false, _)` is `A quiet night.`, `(true, [])` is `Wolves raid the camp!`, and `(true, [_, ..])` is `The watch drives the wolves off.`.

                    Report three nights: 22:00 with Bram on watch and wolves heard; 2:00 with no one on watch and wolves heard; 19:00 with Ayla and Corin on watch and no wolves:

                    ```text
                    22:00, night. Bram keeps watch alone. The watch drives the wolves off.
                    2:00, deep night. No one keeps watch. Wolves raid the camp!
                    19:00, evening. Ayla and Corin keep watch. A quiet night.
                    ```
                    """,
                ExpectedOutput = "22:00, night. Bram keeps watch alone. The watch drives the wolves off.\n2:00, deep night. No one keeps watch. Wolves raid the camp!\n19:00, evening. Ayla and Corin keep watch. A quiet night.",
                MustContain = ["(true, []) =>", "(true, [_, ..]) =>", "[var first, var second, ..] =>", "record Night("],
                MustNotContain = ["_ =>"],
                Hint = "Each line is $\"{night.Hour}:00, {Light(night.Hour)}. {Watch(night.Guards)} {Danger(night.HeardWolves, night.Guards)}\". A list pattern can sit inside a positional pattern, as the Danger arms do.",
                Solution = """
                    Night[] nights = [new Night(22, ["Bram"], true), new Night(2, [], true), new Night(19, ["Ayla", "Corin"], false)];

                    foreach (Night night in nights)
                    {
                        Console.WriteLine($"{night.Hour}:00, {Light(night.Hour)}. {Watch(night.Guards)} {Danger(night.HeardWolves, night.Guards)}");
                    }

                    string Light(int hour) => hour switch
                    {
                        < 5 => "deep night",
                        < 20 => "evening",
                        >= 20 => "night",
                    };

                    string Watch(string[] guards) => guards switch
                    {
                        [] => "No one keeps watch.",
                        [var only] => $"{only} keeps watch alone.",
                        [var first, var second, ..] => $"{first} and {second} keep watch.",
                    };

                    string Danger(bool heardWolves, string[] guards) => (heardWolves, guards) switch
                    {
                        (false, _) => "A quiet night.",
                        (true, []) => "Wolves raid the camp!",
                        (true, [_, ..]) => "The watch drives the wolves off.",
                    };

                    record Night(int Hour, string[] Guards, bool HeardWolves);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.17.8.d1",
                Prompt = """
                    The compiler warns with **CS8509**: The switch expression does not handle all possible values of its input type (it is not exhaustive). For example, the pattern '0' is not covered. Then the empty purse stops the program with a SwitchExpressionException. Add the missing arm, without a `_`, so it prints:

                    ```text
                    -5: in debt
                    0: broke
                    12: has coin
                    ```
                    """,
                BrokenCode = """
                    int[] purses = [-5, 0, 12];

                    foreach (int gold in purses)
                    {
                        Console.WriteLine($"{gold}: {Purse(gold)}");
                    }

                    string Purse(int gold) => gold switch
                    {
                        < 0 => "in debt",
                        > 0 => "has coin",
                    };
                    """,
                ExpectedOutput = "-5: in debt\n0: broke\n12: has coin",
                Hint = "The warning names the value with no arm. Give it one that answers broke.",
                Solution = """
                    int[] purses = [-5, 0, 12];

                    foreach (int gold in purses)
                    {
                        Console.WriteLine($"{gold}: {Purse(gold)}");
                    }

                    string Purse(int gold) => gold switch
                    {
                        < 0 => "in debt",
                        0 => "broke",
                        > 0 => "has coin",
                    };
                    """,
            },
            new DebugDrill
            {
                Id = "2.17.8.d2",
                Prompt = """
                    The compiler warns with **CS8655**: The switch expression does not handle some null inputs (it is not exhaustive). Then the empty slot stops the program with a SwitchExpressionException. Give null its own arm, so it prints:

                    ```text
                    Slot 1: Ayla is ready
                    Slot 2: empty
                    ```
                    """,
                BrokenCode = """
                    Hero?[] slots = [new Hero("Ayla", 30), null];

                    for (int i = 0; i < slots.Length; i++)
                    {
                        Console.WriteLine($"Slot {i + 1}: {Slot(slots[i])}");
                    }

                    string Slot(Hero? hero) => hero switch
                    {
                        { Health: <= 0 } => $"{hero.Name} has fallen",
                        { Health: > 0 } => $"{hero.Name} is ready",
                    };

                    record Hero(string Name, int Health);
                    """,
                ExpectedOutput = "Slot 1: Ayla is ready\nSlot 2: empty",
                Hint = "A property pattern never matches null, so neither arm catches the empty slot. Put a null arm first.",
                Solution = """
                    Hero?[] slots = [new Hero("Ayla", 30), null];

                    for (int i = 0; i < slots.Length; i++)
                    {
                        Console.WriteLine($"Slot {i + 1}: {Slot(slots[i])}");
                    }

                    string Slot(Hero? hero) => hero switch
                    {
                        null => "empty",
                        { Health: <= 0 } => $"{hero.Name} has fallen",
                        { Health: > 0 } => $"{hero.Name} is ready",
                    };

                    record Hero(string Name, int Health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean for a switch expression to be exhaustive?",
                null,
                ["It has an answer for every value it could be given", "It has a _ arm", "It has at least one arm for each type", "It runs every arm"],
                0,
                "A _ arm is one way to be exhaustive, but arms that list every case are another, and then the compiler checks the list."),
            new QuizQuestion(
                "Why leave out _ when the arms already cover every case?",
                null,
                ["So the compiler warns with CS8509 if a case goes missing", "Because _ makes the program slower", "Because _ is only allowed with strings", "So the switch can be used as a statement"],
                0,
                "With _, a missing case lands in it silently. Without it, the compiler counts the cases and names any gap."),
            new QuizQuestion(
                "Which of these switches needs a _ arm to be exhaustive?",
                null,
                ["A switch on a string", "A switch on a bool with true and false arms", "A switch on an int with < 0, 0 and > 0", "A switch on an array with [], [_] and [_, _, ..]"],
                0,
                "There's no end to strings, so no list of constants can cover them. The others are all complete."),
            new QuizQuestion(
                "A switch on a double has arms < 0, 0 and > 0. What's missing?",
                null,
                ["NaN, which is none of the three", "Nothing: every double is covered", "Negative zero", "Numbers with a decimal point"],
                0,
                "A double can hold NaN, \"not a number\", and the compiler warns with CS8509, naming double.NaN."),
            new QuizQuestion(
                "What happens when a switch expression with a gap is given a value no arm matches?",
                null,
                ["The program stops with a SwitchExpressionException", "It gives the default value, such as 0 or null", "It uses the last arm", "Nothing: the line is skipped"],
                0,
                "The compiler only warns, but it adds a step at the end of every gap that stops the program."),
        ],
        RecapCards =
        [
            new RecapCard("2.17.8.c1", "What does exhaustive mean?", "Covering every possible value. A switch expression that isn't exhaustive gets warning CS8509, and stops with a SwitchExpressionException if a value falls through."),
            new RecapCard("2.17.8.c2", "Why leave out _ when the arms cover everything?", "So the compiler checks the list for you: if a case goes missing, CS8509 names it, instead of the value landing in _ silently."),
            new RecapCard("2.17.8.c3", "Which switches still need _?", "Switches on strings, doubles and enums, ones that rely on when clauses, and families of types with no arm for the base type."),
            new RecapCard("2.17.8.c4", "What warns about a missing null arm, and when?", "CS8655, when the value's type says it may be null, such as Hero?."),
        ],
    };

    private static LessonContent ProjectTheCommandReader() => new()
    {
        LessonId = "2.17.9",
        Concept = """
            **What you'll build:** a command reader for the Ember Road, where the hero camps for the night. It's the command reader of lesson 1.9.13, rebuilt with this unit's patterns: every command is recognised by the shape of its words, and the game's answers come from switches that say exactly which cases they cover. The player can look around, walk in four directions, take things into a bag that holds three, check the bag, rest by the fire and quit.

            It uses the whole unit, and no new C#: list patterns with slices, var patterns and a when clause for the commands; or patterns for the directions; a type pattern to check a step that might lead nowhere; positional patterns for the map; a property pattern inside a positional pattern for resting; and switches that are exhaustive without `_` wherever the cases are a closed list.

            **The map.** Where the hero is comes from a Point with an X and a Y, starting at the camp, (0, 0). North adds 1 to Y and south takes 1 away; east adds 1 to X and west takes 1 away. Places with an X of 0 are the north road, above the camp, and the reed marsh, below it. Anywhere east is the river, and anywhere west is the pine woods.

            **A sample run.** The program asks with `> `, written with Write, so the player types on the same line. The sample shows only what the program prints, the way the checks see it. If the player types `look`, `go north`, `rest`, `go`, `go up`, `go s`, `go e`, `take rusty lantern`, `take`, `bag`, `go w`, `rest`, `rest`, `take rope`, `take flint`, `take bread`, `bag`, `dance` and `quit`, it prints:

            ```text
            THE EMBER ROAD
            Type look, go, take, bag, rest or quit.
            > You're at the camp. The fire is low.
            > You're on the north road.
            > It isn't safe to rest here.
            > Go where?
            > You can't go up.
            > You're at the camp. The fire is low.
            > You're by the river.
            > You take the rusty lantern.
            > Take what?
            > You carry the rusty lantern.
            > You're at the camp. The fire is low.
            > You rest by the fire. Health 50/50.
            > You feel fine.
            > You take the rope.
            > You take the flint.
            > Your bag is full.
            > You carry: rusty lantern, rope, flint.
            > I don't know how to "dance".
            > Ayla stamps out the fire and leaves with 3 things.
            ```

            **The plan:**

            1. The skeleton: read one command, split it into words, and recognise look.
            2. The loop: keep reading until quit, and skip blank lines.
            3. Moving: go, with each direction in its long and short spellings.
            4. The map: name each place with positional patterns.
            5. Taking: take things of any number of words, into a bag of three.
            6. The bag: say what's in it, with list patterns.
            7. Resting: rest by the fire, only at the camp, and only when hurt.
            8. The goodbye: the hero's name, and what she leaves with.

            Each step is one exercise, and each starts from your code for the step before. Run it after every step: the check runs the whole program, so it shows straight away if a new step breaks an old one.

            **One detail to know first.** As in lesson 1.9.13, read each command with `Console.ReadLine() ?? "quit"`. When the checks run out of lines to type, ReadLine gives back null, and treating that as quit ends the loop.
            """,
        UnderTheHood = """
            **Shapes before code.** Before writing the switch, list the shapes the player can type, one per line: nothing; look; go alone; go and one word; take alone; take and some words; bag; rest; quit or q. Each line becomes a case. Then decide their order. A lone take goes before take with words, because a slice can match nothing. The full-bag check goes before the take that fills the bag, because a case with a when clause must come before the same pattern without one.

            **Closed lists and open ones.** Some switches here can list every case. A point's X is below 0, 0 or above 0, and a bag holds nothing, one thing, or more. Write those without `_`, and the compiler keeps them complete. The player's words are open: anyone can type anything. That switch needs a default, and its message should help.

            **Test the edges.** The sample run tries what should be refused, not only what should work: a lone go, a direction that doesn't exist, a lone take, a full bag, resting away from the camp and resting when already well. Bugs live at the edges.

            **One job per method.** Describe only names places. Step only works out where a direction leads. Contents and Leaving only describe the bag, and Rest only decides about resting. The loop reads a command and hands it on. When something prints the wrong thing, you know which method to look in.
            """,
        Examples =
        [
            new WorkedExample(
                "The ferryman",
                """
                string[] typed = ["board", "pay 2", "pay 5", "board", "sing"];
                bool paid = false;

                foreach (string line in typed)
                {
                    Console.Write($"> {line}: ");
                    string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    switch (words)
                    {
                        case ["board"] when paid:
                            Console.WriteLine("The ferry pushes off into the mist.");
                            break;
                        case ["board"]:
                            Console.WriteLine("\"Fare first,\" says the ferryman.");
                            break;
                        case ["pay", var amount] when int.Parse(amount) >= 3:
                            paid = true;
                            Console.WriteLine("He bites the coins and nods.");
                            break;
                        case ["pay", _]:
                            Console.WriteLine("\"Three silver, no less.\"");
                            break;
                        default:
                            Console.WriteLine("The ferryman stares at you.");
                            break;
                    }
                }
                """,
                """
                This prints:

                ```text
                > board: "Fare first," says the ferryman.
                > pay 2: "Three silver, no less."
                > pay 5: He bites the coins and nods.
                > board: The ferry pushes off into the mist.
                > sing: The ferryman stares at you.
                ```

                The same shape as the command reader, in miniature. Each command is a list pattern, and two of them have a when clause: board only works once paid is true, and pay only works with enough silver. Each case with when comes before the same pattern without it, so the plainer case only gets what's left.

                The commands come from an array here, so the example runs by itself. The project reads them from the player.

                **Try this:** add a `case ["pay"]:` that asks `"Pay how much?"`.
                """),
            new WorkedExample(
                "Ready for the road?",
                """
                Console.WriteLine(Ready(["bread", "rope"], new Traveller("Ayla", 40)));
                Console.WriteLine(Ready([], new Traveller("Bram", 35)));
                Console.WriteLine(Ready(["bread"], new Traveller("Corin", 12)));
                Console.WriteLine(Ready(["rope", "bread"], new Traveller("Dara", 30)));

                string Ready(string[] pack, Traveller traveller) => (pack, traveller) switch
                {
                    (_, { Health: < 20 }) => $"{traveller.Name} should rest first.",
                    ([], _) => $"{traveller.Name} should pack something.",
                    ([.., "rope"], _) => $"{traveller.Name} is ready for the cliffs.",
                    _ => $"{traveller.Name} is ready for the road.",
                };

                record Traveller(string Name, int Health);
                """,
                """
                This prints:

                ```text
                Ayla is ready for the cliffs.
                Bram should pack something.
                Corin should rest first.
                Dara is ready for the road.
                ```

                The switch is on a tuple of two very different things, and each part gets the kind of pattern that suits it: a property pattern for the traveller, list patterns for the pack. That's patterns inside patterns, the way the project's Rest will check the place and the hero together.

                The order matters. Corin's pack is fine, but the first arm catches his low health before the pack is looked at. Dara has rope, but not last in her pack, so the third arm doesn't match.

                **Try this:** change the third arm to `([.., "rope", _] or [.., "rope"], _)`, so rope anywhere in the last two places counts.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] bag = ["rope", "flint", "bread"];
                string[] words = ["take"];

                string reply = words switch
                {
                    ["take"] => "Take what?",
                    ["take", ..] when bag.Length >= 3 => "Your bag is full.",
                    ["take", .. var rest] => $"You take the {string.Join(" ", rest)}.",
                    _ => "Huh?",
                };
                Console.WriteLine(reply);
                """,
                "The bag is full. What does this print?",
                ["Take what?", "Your bag is full.", "You take the .", "Huh?"],
                0,
                "Arms are tried from the top, and a lone take matches the first one before the bag is ever looked at."),
            new PredictQuestion(
                """
                Console.WriteLine(Describe(new Point(-2, 0)));

                string Describe(Point place) => place switch
                {
                    (0, 0) => "the camp",
                    (0, > 0) => "the north road",
                    (0, < 0) => "the reed marsh",
                    (> 0, _) => "the river",
                    (< 0, _) => "the pine woods",
                };

                record Point(int X, int Y);
                """,
                "What does this print?",
                ["the pine woods", "the camp", "the river", "Warning CS8509, then a SwitchExpressionException"],
                0,
                "X is -2, so none of the arms with an X of 0 match, and neither does > 0. The last arm does. The five arms cover every point, so there's no warning."),
            new PredictQuestion(
                """
                var camp = new Point(0, 0);
                Console.WriteLine(Step(camp, "up") is Point next);

                Point? Step(Point start, string direction) => direction switch
                {
                    "north" or "n" => start with { Y = start.Y + 1 },
                    "south" or "s" => start with { Y = start.Y - 1 },
                    _ => null,
                };

                record Point(int X, int Y);
                """,
                "What does this print?",
                ["False", "True", "Point { X = 0, Y = 0 }", "Nothing: it stops with a NullReferenceException"],
                0,
                "up matches neither direction, so Step gives null, and null matches no type pattern."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.17.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the skeleton",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The command reader, with patterns`. It prints the title and the help line, writes `> ` with Write, and reads one command with `Console.ReadLine() ?? "quit"`. Turn it into lower case and split it into `string[] words`, with RemoveEmptyEntries. Then use `switch (words)`: `case ["look"]:` prints `You're at the camp. The fire is low.`, and `default:` prints `I don't know how to "...".` with the trimmed command in the quotes.

                    The check types `LOOK`:

                    ```text
                    THE EMBER ROAD
                    Type look, go, take, bag, rest or quit.
                    > You're at the camp. The fire is low.
                    ```
                    """,
                Input = ["LOOK"],
                ExpectedOutput = "THE EMBER ROAD\nType look, go, take, bag, rest or quit.\n> You're at the camp. The fire is low.",
                MustContain = ["// The command reader, with patterns", "?? \"quit\"", "switch (words)", "case [\"look\"]:", "default:"],
                Hint = "string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);. The quotes inside the default message are written \\\".",
                Solution = """
                    // The command reader, with patterns
                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    Console.Write("> ");
                    string typed = Console.ReadLine() ?? "quit";
                    string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    switch (words)
                    {
                        case ["look"]:
                            Console.WriteLine("You're at the camp. The fire is low.");
                            break;
                        default:
                            Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                            break;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.17.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the loop",
                Prompt = """
                    Keep reading commands until the player quits. Put the reading and the switch inside `while (playing)`, with `bool playing = true;` before it. Add `case []:`, which does nothing for a blank line, and `case ["quit" or "q"]:`, which sets playing to false. After the loop, print `You stamp out the fire and leave.`.

                    The check types `look`, a blank line, `dance` and `q`. The blank line prints nothing, so the next `> ` lands on the same line:

                    ```text
                    THE EMBER ROAD
                    Type look, go, take, bag, rest or quit.
                    > You're at the camp. The fire is low.
                    > > I don't know how to "dance".
                    > You stamp out the fire and leave.
                    ```
                    """,
                StarterCode = """
                    // The command reader, with patterns
                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    Console.Write("> ");
                    string typed = Console.ReadLine() ?? "quit";
                    string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    switch (words)
                    {
                        case ["look"]:
                            Console.WriteLine("You're at the camp. The fire is low.");
                            break;
                        default:
                            Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                            break;
                    }
                    """,
                Input = ["look", "", "dance", "q"],
                ExpectedOutput = "THE EMBER ROAD\nType look, go, take, bag, rest or quit.\n> You're at the camp. The fire is low.\n> > I don't know how to \"dance\".\n> You stamp out the fire and leave.",
                MustContain = ["while (playing)", "case []:", "case [\"quit\" or \"q\"]:"],
                Hint = "A case can hold just break;. The quit case sets playing = false; and breaks; the loop then ends when it next checks playing.",
                Solution = """
                    // The command reader, with patterns
                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine("You're at the camp. The fire is low.");
                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine("You stamp out the fire and leave.");
                    """,
            },
            new Exercise
            {
                Id = "2.17.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: moving",
                Prompt = """
                    Add a positional record `Point` with ints `X` and `Y`, and `var here = new Point(0, 0);` before the loop. Write a method `Point? Step(Point start, string direction)`: a switch expression with or patterns, where `"north" or "n"` gives `start with { Y = start.Y + 1 }`, south takes 1 from Y, east adds 1 to X, west takes 1 from X, and anything else gives null.

                    Then add two cases above quit: `case ["go"]:` prints `Go where?`, and `case ["go", var direction]:` checks `Step(here, direction) is Point next`. If it is, move there and print `You walk to (0, 1).` with the new X and Y; if not, print `You can't go up.` with the direction. The check types `go north`, `go`, `go up`, `go e` and `quit`:

                    ```text
                    THE EMBER ROAD
                    Type look, go, take, bag, rest or quit.
                    > You walk to (0, 1).
                    > Go where?
                    > You can't go up.
                    > You walk to (1, 1).
                    > You stamp out the fire and leave.
                    ```
                    """,
                StarterCode = """
                    // The command reader, with patterns
                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine("You're at the camp. The fire is low.");
                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine("You stamp out the fire and leave.");
                    """,
                Input = ["go north", "go", "go up", "go e", "quit"],
                ExpectedOutput = "THE EMBER ROAD\nType look, go, take, bag, rest or quit.\n> You walk to (0, 1).\n> Go where?\n> You can't go up.\n> You walk to (1, 1).\n> You stamp out the fire and leave.",
                MustContain = ["Point? Step(Point start, string direction)", "\"north\" or \"n\" =>", "case [\"go\", var direction]:", "is Point next", "record Point("],
                Hint = "Write Step below the farewell line, and the record at the very bottom. In the go case, the if and its else both come before the break.",
                Solution = """
                    // The command reader, with patterns
                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    var here = new Point(0, 0);
                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine("You're at the camp. The fire is low.");
                                break;
                            case ["go"]:
                                Console.WriteLine("Go where?");
                                break;
                            case ["go", var direction]:
                                if (Step(here, direction) is Point next)
                                {
                                    here = next;
                                    Console.WriteLine($"You walk to ({here.X}, {here.Y}).");
                                }
                                else
                                {
                                    Console.WriteLine($"You can't go {direction}.");
                                }

                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine("You stamp out the fire and leave.");

                    Point? Step(Point start, string direction) => direction switch
                    {
                        "north" or "n" => start with { Y = start.Y + 1 },
                        "south" or "s" => start with { Y = start.Y - 1 },
                        "east" or "e" => start with { X = start.X + 1 },
                        "west" or "w" => start with { X = start.X - 1 },
                        _ => null,
                    };

                    record Point(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.17.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the map",
                Prompt = """
                    Write a method `string Describe(Point place)` whose switch expression names every place with positional patterns, and no `_`, because the arms cover every point:

                    - `(0, 0)`: `You're at the camp. The fire is low.`
                    - `(0, > 0)`: `You're on the north road.`
                    - `(0, < 0)`: `You're in the reed marsh.`
                    - `(> 0, _)`: `You're by the river.`
                    - `(< 0, _)`: `You're in the pine woods.`

                    Make look print `Describe(here)`, and make a successful go print it too, instead of the X and Y. The check types `look`, `go n`, `go s`, `go s`, `go e`, `go w`, `go w` and `quit`:

                    ```text
                    THE EMBER ROAD
                    Type look, go, take, bag, rest or quit.
                    > You're at the camp. The fire is low.
                    > You're on the north road.
                    > You're at the camp. The fire is low.
                    > You're in the reed marsh.
                    > You're by the river.
                    > You're in the reed marsh.
                    > You're in the pine woods.
                    > You stamp out the fire and leave.
                    ```
                    """,
                StarterCode = """
                    // The command reader, with patterns
                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    var here = new Point(0, 0);
                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine("You're at the camp. The fire is low.");
                                break;
                            case ["go"]:
                                Console.WriteLine("Go where?");
                                break;
                            case ["go", var direction]:
                                if (Step(here, direction) is Point next)
                                {
                                    here = next;
                                    Console.WriteLine($"You walk to ({here.X}, {here.Y}).");
                                }
                                else
                                {
                                    Console.WriteLine($"You can't go {direction}.");
                                }

                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine("You stamp out the fire and leave.");

                    Point? Step(Point start, string direction) => direction switch
                    {
                        "north" or "n" => start with { Y = start.Y + 1 },
                        "south" or "s" => start with { Y = start.Y - 1 },
                        "east" or "e" => start with { X = start.X + 1 },
                        "west" or "w" => start with { X = start.X - 1 },
                        _ => null,
                    };

                    record Point(int X, int Y);
                    """,
                Input = ["look", "go n", "go s", "go s", "go e", "go w", "go w", "quit"],
                ExpectedOutput = "THE EMBER ROAD\nType look, go, take, bag, rest or quit.\n> You're at the camp. The fire is low.\n> You're on the north road.\n> You're at the camp. The fire is low.\n> You're in the reed marsh.\n> You're by the river.\n> You're in the reed marsh.\n> You're in the pine woods.\n> You stamp out the fire and leave.",
                MustContain = ["string Describe(Point place)", "(0, > 0) =>", "(0, < 0) =>", "(> 0, _) =>", "(< 0, _) =>", "Describe(here)"],
                MustNotContain = ["You walk to"],
                Hint = "The five arms split the points by X first: 0, above 0 or below 0. Only the X of 0 needs its Y checked as well.",
                Solution = """
                    // The command reader, with patterns
                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    var here = new Point(0, 0);
                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine(Describe(here));
                                break;
                            case ["go"]:
                                Console.WriteLine("Go where?");
                                break;
                            case ["go", var direction]:
                                if (Step(here, direction) is Point next)
                                {
                                    here = next;
                                    Console.WriteLine(Describe(here));
                                }
                                else
                                {
                                    Console.WriteLine($"You can't go {direction}.");
                                }

                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine("You stamp out the fire and leave.");

                    string Describe(Point place) => place switch
                    {
                        (0, 0) => "You're at the camp. The fire is low.",
                        (0, > 0) => "You're on the north road.",
                        (0, < 0) => "You're in the reed marsh.",
                        (> 0, _) => "You're by the river.",
                        (< 0, _) => "You're in the pine woods.",
                    };

                    Point? Step(Point start, string direction) => direction switch
                    {
                        "north" or "n" => start with { Y = start.Y + 1 },
                        "south" or "s" => start with { Y = start.Y - 1 },
                        "east" or "e" => start with { X = start.X + 1 },
                        "west" or "w" => start with { X = start.X - 1 },
                        _ => null,
                    };

                    record Point(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.17.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: taking",
                Prompt = """
                    Add `const int BagSize = 3;` at the top, under the comment, and `string[] bag = [];` before the loop. Then add three cases above quit, in this order:

                    - `case ["take"]:` prints `Take what?`.
                    - `case ["take", ..] when bag.Length >= BagSize:` prints `Your bag is full.`.
                    - `case ["take", .. var rest]:` joins rest with spaces into the item's name, adds it to the bag with a spread, and prints `You take the rusty lantern.` with the item's name.

                    The check types `take rusty lantern`, `take`, `take rope`, `take flint`, `take bread` and `quit`:

                    ```text
                    THE EMBER ROAD
                    Type look, go, take, bag, rest or quit.
                    > You take the rusty lantern.
                    > Take what?
                    > You take the rope.
                    > You take the flint.
                    > Your bag is full.
                    > You stamp out the fire and leave.
                    ```
                    """,
                StarterCode = """
                    // The command reader, with patterns
                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    var here = new Point(0, 0);
                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine(Describe(here));
                                break;
                            case ["go"]:
                                Console.WriteLine("Go where?");
                                break;
                            case ["go", var direction]:
                                if (Step(here, direction) is Point next)
                                {
                                    here = next;
                                    Console.WriteLine(Describe(here));
                                }
                                else
                                {
                                    Console.WriteLine($"You can't go {direction}.");
                                }

                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine("You stamp out the fire and leave.");

                    string Describe(Point place) => place switch
                    {
                        (0, 0) => "You're at the camp. The fire is low.",
                        (0, > 0) => "You're on the north road.",
                        (0, < 0) => "You're in the reed marsh.",
                        (> 0, _) => "You're by the river.",
                        (< 0, _) => "You're in the pine woods.",
                    };

                    Point? Step(Point start, string direction) => direction switch
                    {
                        "north" or "n" => start with { Y = start.Y + 1 },
                        "south" or "s" => start with { Y = start.Y - 1 },
                        "east" or "e" => start with { X = start.X + 1 },
                        "west" or "w" => start with { X = start.X - 1 },
                        _ => null,
                    };

                    record Point(int X, int Y);
                    """,
                Input = ["take rusty lantern", "take", "take rope", "take flint", "take bread", "quit"],
                ExpectedOutput = "THE EMBER ROAD\nType look, go, take, bag, rest or quit.\n> You take the rusty lantern.\n> Take what?\n> You take the rope.\n> You take the flint.\n> Your bag is full.\n> You stamp out the fire and leave.",
                MustContain = ["const int BagSize = 3;", "case [\"take\"]:", "case [\"take\", ..] when bag.Length >= BagSize:", "case [\"take\", .. var rest]:", "[.. bag, "],
                Hint = "In the last take case: string item = string.Join(\" \", rest);, then bag = [.. bag, item];, then print. The full-bag case must come before it, or every take would reach the plain case first.",
                Solution = """
                    // The command reader, with patterns
                    const int BagSize = 3;

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    var here = new Point(0, 0);
                    string[] bag = [];
                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine(Describe(here));
                                break;
                            case ["go"]:
                                Console.WriteLine("Go where?");
                                break;
                            case ["go", var direction]:
                                if (Step(here, direction) is Point next)
                                {
                                    here = next;
                                    Console.WriteLine(Describe(here));
                                }
                                else
                                {
                                    Console.WriteLine($"You can't go {direction}.");
                                }

                                break;
                            case ["take"]:
                                Console.WriteLine("Take what?");
                                break;
                            case ["take", ..] when bag.Length >= BagSize:
                                Console.WriteLine("Your bag is full.");
                                break;
                            case ["take", .. var rest]:
                                string item = string.Join(" ", rest);
                                bag = [.. bag, item];
                                Console.WriteLine($"You take the {item}.");
                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine("You stamp out the fire and leave.");

                    string Describe(Point place) => place switch
                    {
                        (0, 0) => "You're at the camp. The fire is low.",
                        (0, > 0) => "You're on the north road.",
                        (0, < 0) => "You're in the reed marsh.",
                        (> 0, _) => "You're by the river.",
                        (< 0, _) => "You're in the pine woods.",
                    };

                    Point? Step(Point start, string direction) => direction switch
                    {
                        "north" or "n" => start with { Y = start.Y + 1 },
                        "south" or "s" => start with { Y = start.Y - 1 },
                        "east" or "e" => start with { X = start.X + 1 },
                        "west" or "w" => start with { X = start.X - 1 },
                        _ => null,
                    };

                    record Point(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.17.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the bag",
                Prompt = """
                    Write a method `string Contents(string[] items)` whose switch expression covers every bag with list patterns and no `_`: `[]` gives `Your bag is empty.`, `[var only]` gives `You carry the rusty lantern.` with that item, and `[_, _, ..]` gives `You carry: ` followed by every item joined with a comma and a space, and a full stop. Add `case ["bag"]:` above quit, printing `Contents(bag)`.

                    The check types `bag`, `take rusty lantern`, `bag`, `take rope`, `bag` and `quit`:

                    ```text
                    THE EMBER ROAD
                    Type look, go, take, bag, rest or quit.
                    > Your bag is empty.
                    > You take the rusty lantern.
                    > You carry the rusty lantern.
                    > You take the rope.
                    > You carry: rusty lantern, rope.
                    > You stamp out the fire and leave.
                    ```
                    """,
                StarterCode = """
                    // The command reader, with patterns
                    const int BagSize = 3;

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    var here = new Point(0, 0);
                    string[] bag = [];
                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine(Describe(here));
                                break;
                            case ["go"]:
                                Console.WriteLine("Go where?");
                                break;
                            case ["go", var direction]:
                                if (Step(here, direction) is Point next)
                                {
                                    here = next;
                                    Console.WriteLine(Describe(here));
                                }
                                else
                                {
                                    Console.WriteLine($"You can't go {direction}.");
                                }

                                break;
                            case ["take"]:
                                Console.WriteLine("Take what?");
                                break;
                            case ["take", ..] when bag.Length >= BagSize:
                                Console.WriteLine("Your bag is full.");
                                break;
                            case ["take", .. var rest]:
                                string item = string.Join(" ", rest);
                                bag = [.. bag, item];
                                Console.WriteLine($"You take the {item}.");
                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine("You stamp out the fire and leave.");

                    string Describe(Point place) => place switch
                    {
                        (0, 0) => "You're at the camp. The fire is low.",
                        (0, > 0) => "You're on the north road.",
                        (0, < 0) => "You're in the reed marsh.",
                        (> 0, _) => "You're by the river.",
                        (< 0, _) => "You're in the pine woods.",
                    };

                    Point? Step(Point start, string direction) => direction switch
                    {
                        "north" or "n" => start with { Y = start.Y + 1 },
                        "south" or "s" => start with { Y = start.Y - 1 },
                        "east" or "e" => start with { X = start.X + 1 },
                        "west" or "w" => start with { X = start.X - 1 },
                        _ => null,
                    };

                    record Point(int X, int Y);
                    """,
                Input = ["bag", "take rusty lantern", "bag", "take rope", "bag", "quit"],
                ExpectedOutput = "THE EMBER ROAD\nType look, go, take, bag, rest or quit.\n> Your bag is empty.\n> You take the rusty lantern.\n> You carry the rusty lantern.\n> You take the rope.\n> You carry: rusty lantern, rope.\n> You stamp out the fire and leave.",
                MustContain = ["string Contents(string[] items)", "[var only] =>", "[_, _, ..] =>", "case [\"bag\"]:"],
                Hint = "The last arm is [_, _, ..] => $\"You carry: {string.Join(\", \", items)}.\". The three arms cover no items, one, and two or more.",
                Solution = """
                    // The command reader, with patterns
                    const int BagSize = 3;

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    var here = new Point(0, 0);
                    string[] bag = [];
                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine(Describe(here));
                                break;
                            case ["go"]:
                                Console.WriteLine("Go where?");
                                break;
                            case ["go", var direction]:
                                if (Step(here, direction) is Point next)
                                {
                                    here = next;
                                    Console.WriteLine(Describe(here));
                                }
                                else
                                {
                                    Console.WriteLine($"You can't go {direction}.");
                                }

                                break;
                            case ["take"]:
                                Console.WriteLine("Take what?");
                                break;
                            case ["take", ..] when bag.Length >= BagSize:
                                Console.WriteLine("Your bag is full.");
                                break;
                            case ["take", .. var rest]:
                                string item = string.Join(" ", rest);
                                bag = [.. bag, item];
                                Console.WriteLine($"You take the {item}.");
                                break;
                            case ["bag"]:
                                Console.WriteLine(Contents(bag));
                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine("You stamp out the fire and leave.");

                    string Describe(Point place) => place switch
                    {
                        (0, 0) => "You're at the camp. The fire is low.",
                        (0, > 0) => "You're on the north road.",
                        (0, < 0) => "You're in the reed marsh.",
                        (> 0, _) => "You're by the river.",
                        (< 0, _) => "You're in the pine woods.",
                    };

                    Point? Step(Point start, string direction) => direction switch
                    {
                        "north" or "n" => start with { Y = start.Y + 1 },
                        "south" or "s" => start with { Y = start.Y - 1 },
                        "east" or "e" => start with { X = start.X + 1 },
                        "west" or "w" => start with { X = start.X - 1 },
                        _ => null,
                    };

                    string Contents(string[] items) => items switch
                    {
                        [] => "Your bag is empty.",
                        [var only] => $"You carry the {only}.",
                        [_, _, ..] => $"You carry: {string.Join(", ", items)}.",
                    };

                    record Point(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.17.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: resting",
                Prompt = """
                    Add `const int MaxHealth = 50;` under BagSize, a positional record `Hero` with a string `Name` and an int `Health`, and `var hero = new Hero("Ayla", 30);` before the loop. Write a method `Hero Rest(Point place, Hero tired)` with a switch statement on `(place, tired)`:

                    - `case (_, { Health: >= MaxHealth }):` prints `You feel fine.` and returns tired as it is.
                    - `case ((0, 0), _):` prints `You rest by the fire. Health 50/50.`, using MaxHealth, and returns `tired with { Health = MaxHealth }`.
                    - `default:` prints `It isn't safe to rest here.` and returns tired.

                    Add `case ["rest"]:` above quit, setting `hero = Rest(here, hero);`. The check types `go n`, `rest`, `go s`, `rest`, `rest` and `quit`:

                    ```text
                    THE EMBER ROAD
                    Type look, go, take, bag, rest or quit.
                    > You're on the north road.
                    > It isn't safe to rest here.
                    > You're at the camp. The fire is low.
                    > You rest by the fire. Health 50/50.
                    > You feel fine.
                    > You stamp out the fire and leave.
                    ```
                    """,
                StarterCode = """
                    // The command reader, with patterns
                    const int BagSize = 3;

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    var here = new Point(0, 0);
                    string[] bag = [];
                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine(Describe(here));
                                break;
                            case ["go"]:
                                Console.WriteLine("Go where?");
                                break;
                            case ["go", var direction]:
                                if (Step(here, direction) is Point next)
                                {
                                    here = next;
                                    Console.WriteLine(Describe(here));
                                }
                                else
                                {
                                    Console.WriteLine($"You can't go {direction}.");
                                }

                                break;
                            case ["take"]:
                                Console.WriteLine("Take what?");
                                break;
                            case ["take", ..] when bag.Length >= BagSize:
                                Console.WriteLine("Your bag is full.");
                                break;
                            case ["take", .. var rest]:
                                string item = string.Join(" ", rest);
                                bag = [.. bag, item];
                                Console.WriteLine($"You take the {item}.");
                                break;
                            case ["bag"]:
                                Console.WriteLine(Contents(bag));
                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine("You stamp out the fire and leave.");

                    string Describe(Point place) => place switch
                    {
                        (0, 0) => "You're at the camp. The fire is low.",
                        (0, > 0) => "You're on the north road.",
                        (0, < 0) => "You're in the reed marsh.",
                        (> 0, _) => "You're by the river.",
                        (< 0, _) => "You're in the pine woods.",
                    };

                    Point? Step(Point start, string direction) => direction switch
                    {
                        "north" or "n" => start with { Y = start.Y + 1 },
                        "south" or "s" => start with { Y = start.Y - 1 },
                        "east" or "e" => start with { X = start.X + 1 },
                        "west" or "w" => start with { X = start.X - 1 },
                        _ => null,
                    };

                    string Contents(string[] items) => items switch
                    {
                        [] => "Your bag is empty.",
                        [var only] => $"You carry the {only}.",
                        [_, _, ..] => $"You carry: {string.Join(", ", items)}.",
                    };

                    record Point(int X, int Y);
                    """,
                Input = ["go n", "rest", "go s", "rest", "rest", "quit"],
                ExpectedOutput = "THE EMBER ROAD\nType look, go, take, bag, rest or quit.\n> You're on the north road.\n> It isn't safe to rest here.\n> You're at the camp. The fire is low.\n> You rest by the fire. Health 50/50.\n> You feel fine.\n> You stamp out the fire and leave.",
                MustContain = ["const int MaxHealth = 50;", "switch (place, tired)", "case (_, { Health: >= MaxHealth }):", "case ((0, 0), _):", "tired with { Health = MaxHealth }", "record Hero("],
                Hint = "In Rest, every case ends with return instead of break. The first case comes first, so a hero who's already well is never rested, even at the camp.",
                Solution = """
                    // The command reader, with patterns
                    const int BagSize = 3;
                    const int MaxHealth = 50;

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    var here = new Point(0, 0);
                    var hero = new Hero("Ayla", 30);
                    string[] bag = [];
                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine(Describe(here));
                                break;
                            case ["go"]:
                                Console.WriteLine("Go where?");
                                break;
                            case ["go", var direction]:
                                if (Step(here, direction) is Point next)
                                {
                                    here = next;
                                    Console.WriteLine(Describe(here));
                                }
                                else
                                {
                                    Console.WriteLine($"You can't go {direction}.");
                                }

                                break;
                            case ["take"]:
                                Console.WriteLine("Take what?");
                                break;
                            case ["take", ..] when bag.Length >= BagSize:
                                Console.WriteLine("Your bag is full.");
                                break;
                            case ["take", .. var rest]:
                                string item = string.Join(" ", rest);
                                bag = [.. bag, item];
                                Console.WriteLine($"You take the {item}.");
                                break;
                            case ["bag"]:
                                Console.WriteLine(Contents(bag));
                                break;
                            case ["rest"]:
                                hero = Rest(here, hero);
                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine("You stamp out the fire and leave.");

                    string Describe(Point place) => place switch
                    {
                        (0, 0) => "You're at the camp. The fire is low.",
                        (0, > 0) => "You're on the north road.",
                        (0, < 0) => "You're in the reed marsh.",
                        (> 0, _) => "You're by the river.",
                        (< 0, _) => "You're in the pine woods.",
                    };

                    Point? Step(Point start, string direction) => direction switch
                    {
                        "north" or "n" => start with { Y = start.Y + 1 },
                        "south" or "s" => start with { Y = start.Y - 1 },
                        "east" or "e" => start with { X = start.X + 1 },
                        "west" or "w" => start with { X = start.X - 1 },
                        _ => null,
                    };

                    string Contents(string[] items) => items switch
                    {
                        [] => "Your bag is empty.",
                        [var only] => $"You carry the {only}.",
                        [_, _, ..] => $"You carry: {string.Join(", ", items)}.",
                    };

                    Hero Rest(Point place, Hero tired)
                    {
                        switch (place, tired)
                        {
                            case (_, { Health: >= MaxHealth }):
                                Console.WriteLine("You feel fine.");
                                return tired;
                            case ((0, 0), _):
                                Console.WriteLine($"You rest by the fire. Health {MaxHealth}/{MaxHealth}.");
                                return tired with { Health = MaxHealth };
                            default:
                                Console.WriteLine("It isn't safe to rest here.");
                                return tired;
                        }
                    }

                    record Point(int X, int Y);

                    record Hero(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "2.17.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the goodbye",
                Prompt = """
                    Finish the reader. Write a method `string Leaving(string[] items)` whose switch expression covers every bag with list patterns and no `_`: `[]` gives `empty-handed`, `[_]` gives `with one thing`, and `[_, _, ..]` gives `with 3 things`, with the bag's real Length. Replace the last line with one that names the hero: `Ayla stamps out the fire and leaves with 3 things.`, using hero.Name and Leaving(bag).

                    This is the whole sample run from the brief. The check types `look`, `go north`, `rest`, `go`, `go up`, `go s`, `go e`, `take rusty lantern`, `take`, `bag`, `go w`, `rest`, `rest`, `take rope`, `take flint`, `take bread`, `bag`, `dance` and `quit`:

                    ```text
                    THE EMBER ROAD
                    Type look, go, take, bag, rest or quit.
                    > You're at the camp. The fire is low.
                    > You're on the north road.
                    > It isn't safe to rest here.
                    > Go where?
                    > You can't go up.
                    > You're at the camp. The fire is low.
                    > You're by the river.
                    > You take the rusty lantern.
                    > Take what?
                    > You carry the rusty lantern.
                    > You're at the camp. The fire is low.
                    > You rest by the fire. Health 50/50.
                    > You feel fine.
                    > You take the rope.
                    > You take the flint.
                    > Your bag is full.
                    > You carry: rusty lantern, rope, flint.
                    > I don't know how to "dance".
                    > Ayla stamps out the fire and leaves with 3 things.
                    ```
                    """,
                StarterCode = """
                    // The command reader, with patterns
                    const int BagSize = 3;
                    const int MaxHealth = 50;

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    var here = new Point(0, 0);
                    var hero = new Hero("Ayla", 30);
                    string[] bag = [];
                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine(Describe(here));
                                break;
                            case ["go"]:
                                Console.WriteLine("Go where?");
                                break;
                            case ["go", var direction]:
                                if (Step(here, direction) is Point next)
                                {
                                    here = next;
                                    Console.WriteLine(Describe(here));
                                }
                                else
                                {
                                    Console.WriteLine($"You can't go {direction}.");
                                }

                                break;
                            case ["take"]:
                                Console.WriteLine("Take what?");
                                break;
                            case ["take", ..] when bag.Length >= BagSize:
                                Console.WriteLine("Your bag is full.");
                                break;
                            case ["take", .. var rest]:
                                string item = string.Join(" ", rest);
                                bag = [.. bag, item];
                                Console.WriteLine($"You take the {item}.");
                                break;
                            case ["bag"]:
                                Console.WriteLine(Contents(bag));
                                break;
                            case ["rest"]:
                                hero = Rest(here, hero);
                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine("You stamp out the fire and leave.");

                    string Describe(Point place) => place switch
                    {
                        (0, 0) => "You're at the camp. The fire is low.",
                        (0, > 0) => "You're on the north road.",
                        (0, < 0) => "You're in the reed marsh.",
                        (> 0, _) => "You're by the river.",
                        (< 0, _) => "You're in the pine woods.",
                    };

                    Point? Step(Point start, string direction) => direction switch
                    {
                        "north" or "n" => start with { Y = start.Y + 1 },
                        "south" or "s" => start with { Y = start.Y - 1 },
                        "east" or "e" => start with { X = start.X + 1 },
                        "west" or "w" => start with { X = start.X - 1 },
                        _ => null,
                    };

                    string Contents(string[] items) => items switch
                    {
                        [] => "Your bag is empty.",
                        [var only] => $"You carry the {only}.",
                        [_, _, ..] => $"You carry: {string.Join(", ", items)}.",
                    };

                    Hero Rest(Point place, Hero tired)
                    {
                        switch (place, tired)
                        {
                            case (_, { Health: >= MaxHealth }):
                                Console.WriteLine("You feel fine.");
                                return tired;
                            case ((0, 0), _):
                                Console.WriteLine($"You rest by the fire. Health {MaxHealth}/{MaxHealth}.");
                                return tired with { Health = MaxHealth };
                            default:
                                Console.WriteLine("It isn't safe to rest here.");
                                return tired;
                        }
                    }

                    record Point(int X, int Y);

                    record Hero(string Name, int Health);
                    """,
                Input = ["look", "go north", "rest", "go", "go up", "go s", "go e", "take rusty lantern", "take", "bag", "go w", "rest", "rest", "take rope", "take flint", "take bread", "bag", "dance", "quit"],
                ExpectedOutput = "THE EMBER ROAD\nType look, go, take, bag, rest or quit.\n> You're at the camp. The fire is low.\n> You're on the north road.\n> It isn't safe to rest here.\n> Go where?\n> You can't go up.\n> You're at the camp. The fire is low.\n> You're by the river.\n> You take the rusty lantern.\n> Take what?\n> You carry the rusty lantern.\n> You're at the camp. The fire is low.\n> You rest by the fire. Health 50/50.\n> You feel fine.\n> You take the rope.\n> You take the flint.\n> Your bag is full.\n> You carry: rusty lantern, rope, flint.\n> I don't know how to \"dance\".\n> Ayla stamps out the fire and leaves with 3 things.",
                MustContain = ["string Leaving(string[] items)", "[_] =>", "{hero.Name} stamps out the fire", "Leaving(bag)"],
                MustNotContain = ["You stamp out the fire", "with 3 things"],
                Hint = "The last arm is [_, _, ..] => $\"with {items.Length} things\". The farewell is $\"{hero.Name} stamps out the fire and leaves {Leaving(bag)}.\".",
                Solution = """
                    // The command reader, with patterns
                    const int BagSize = 3;
                    const int MaxHealth = 50;

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, go, take, bag, rest or quit.");

                    var here = new Point(0, 0);
                    var hero = new Hero("Ayla", 30);
                    string[] bag = [];
                    bool playing = true;

                    while (playing)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case []:
                                break;
                            case ["look"]:
                                Console.WriteLine(Describe(here));
                                break;
                            case ["go"]:
                                Console.WriteLine("Go where?");
                                break;
                            case ["go", var direction]:
                                if (Step(here, direction) is Point next)
                                {
                                    here = next;
                                    Console.WriteLine(Describe(here));
                                }
                                else
                                {
                                    Console.WriteLine($"You can't go {direction}.");
                                }

                                break;
                            case ["take"]:
                                Console.WriteLine("Take what?");
                                break;
                            case ["take", ..] when bag.Length >= BagSize:
                                Console.WriteLine("Your bag is full.");
                                break;
                            case ["take", .. var rest]:
                                string item = string.Join(" ", rest);
                                bag = [.. bag, item];
                                Console.WriteLine($"You take the {item}.");
                                break;
                            case ["bag"]:
                                Console.WriteLine(Contents(bag));
                                break;
                            case ["rest"]:
                                hero = Rest(here, hero);
                                break;
                            case ["quit" or "q"]:
                                playing = false;
                                break;
                            default:
                                Console.WriteLine($"I don't know how to \"{typed.Trim()}\".");
                                break;
                        }
                    }

                    Console.WriteLine($"{hero.Name} stamps out the fire and leaves {Leaving(bag)}.");

                    string Describe(Point place) => place switch
                    {
                        (0, 0) => "You're at the camp. The fire is low.",
                        (0, > 0) => "You're on the north road.",
                        (0, < 0) => "You're in the reed marsh.",
                        (> 0, _) => "You're by the river.",
                        (< 0, _) => "You're in the pine woods.",
                    };

                    Point? Step(Point start, string direction) => direction switch
                    {
                        "north" or "n" => start with { Y = start.Y + 1 },
                        "south" or "s" => start with { Y = start.Y - 1 },
                        "east" or "e" => start with { X = start.X + 1 },
                        "west" or "w" => start with { X = start.X - 1 },
                        _ => null,
                    };

                    string Contents(string[] items) => items switch
                    {
                        [] => "Your bag is empty.",
                        [var only] => $"You carry the {only}.",
                        [_, _, ..] => $"You carry: {string.Join(", ", items)}.",
                    };

                    Hero Rest(Point place, Hero tired)
                    {
                        switch (place, tired)
                        {
                            case (_, { Health: >= MaxHealth }):
                                Console.WriteLine("You feel fine.");
                                return tired;
                            case ((0, 0), _):
                                Console.WriteLine($"You rest by the fire. Health {MaxHealth}/{MaxHealth}.");
                                return tired with { Health = MaxHealth };
                            default:
                                Console.WriteLine("It isn't safe to rest here.");
                                return tired;
                        }
                    }

                    string Leaving(string[] items) => items switch
                    {
                        [] => "empty-handed",
                        [_] => "with one thing",
                        [_, _, ..] => $"with {items.Length} things",
                    };

                    record Point(int X, int Y);

                    record Hero(string Name, int Health);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.17.9.d1",
                Prompt = """
                    A lone `take` should ask `Take what?`, but Sharpen reports **CS8120**: The switch case is unreachable. It has already been handled by a previous case or it is impossible to match. Fix the order of the cases so it prints:

                    ```text
                    > Take what?
                    > You take the rusty lantern.
                    ```
                    """,
                BrokenCode = """
                    string[] typed = ["take", "take rusty lantern"];

                    foreach (string line in typed)
                    {
                        Console.Write("> ");
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case ["take", .. var rest]:
                                Console.WriteLine($"You take the {string.Join(" ", rest)}.");
                                break;
                            case ["take"]:
                                Console.WriteLine("Take what?");
                                break;
                            default:
                                Console.WriteLine("Huh?");
                                break;
                        }
                    }
                    """,
                ExpectedOutput = "> Take what?\n> You take the rusty lantern.",
                Hint = "A slice can match no elements at all, so the first case already catches a lone take.",
                Solution = """
                    string[] typed = ["take", "take rusty lantern"];

                    foreach (string line in typed)
                    {
                        Console.Write("> ");
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        switch (words)
                        {
                            case ["take"]:
                                Console.WriteLine("Take what?");
                                break;
                            case ["take", .. var rest]:
                                Console.WriteLine($"You take the {string.Join(" ", rest)}.");
                                break;
                            default:
                                Console.WriteLine("Huh?");
                                break;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.17.9.d2",
                Prompt = """
                    The north road should have its own name, but Sharpen reports **CS8510**: The pattern has already been handled by a previous arm of the switch expression. Fix the order of the arms so it prints:

                    ```text
                    You're at the camp.
                    You're on the north road.
                    You're in the reed marsh.
                    ```
                    """,
                BrokenCode = """
                    Point[] spots = [new Point(0, 0), new Point(0, 2), new Point(0, -1)];

                    foreach (Point spot in spots)
                    {
                        Console.WriteLine(Describe(spot));
                    }

                    string Describe(Point place) => place switch
                    {
                        (0, 0) => "You're at the camp.",
                        (0, _) => "You're in the reed marsh.",
                        (0, > 0) => "You're on the north road.",
                        _ => "You're in the wild.",
                    };

                    record Point(int X, int Y);
                    """,
                ExpectedOutput = "You're at the camp.\nYou're on the north road.\nYou're in the reed marsh.",
                Hint = "(0, _) catches every point with an X of 0 that gets past the camp. Which arm needs to come before it?",
                Solution = """
                    Point[] spots = [new Point(0, 0), new Point(0, 2), new Point(0, -1)];

                    foreach (Point spot in spots)
                    {
                        Console.WriteLine(Describe(spot));
                    }

                    string Describe(Point place) => place switch
                    {
                        (0, 0) => "You're at the camp.",
                        (0, > 0) => "You're on the north road.",
                        (0, _) => "You're in the reed marsh.",
                        _ => "You're in the wild.",
                    };

                    record Point(int X, int Y);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does the command switch need a default, when Describe needs no _?",
                null,
                ["The player can type anything, but every point has an X below, at or above 0", "Switch statements always need a default", "Describe is a method, so the compiler adds one", "Strings can't be matched by list patterns"],
                0,
                "Typed words are an open list; a point's position is a closed one. Closed lists can be covered completely, and then the compiler keeps them that way."),
            new QuizQuestion(
                "Why is each command read with Console.ReadLine() ?? \"quit\"?",
                null,
                ["When the input runs out, ReadLine gives null, and treating it as quit ends the loop", "Because ReadLine can't read the word quit", "So that every command is in lower case", "To skip blank lines"],
                0,
                "Without it, a check with no more lines to type would get null for ever, and the loop would never end."),
            new QuizQuestion(
                "Which case reads take followed by any number of words, and names them?",
                null,
                ["case [\"take\", .. var rest]:", "case [\"take\", var rest]:", "case [\"take\", _]:", "case \"take\" + rest:"],
                0,
                "The slice matches any run of words, and the var pattern inside it names that run as an array."),
            new QuizQuestion(
                "Why must case [\"take\", ..] when bag.Length >= BagSize: come before case [\"take\", .. var rest]:?",
                null,
                ["Otherwise the case without when would catch every take first, and the full-bag case could never run", "Because when clauses must always be first in a switch", "Because BagSize is a const", "It doesn't matter: cases are tried in any order"],
                0,
                "Cases are tried from the top. The general case matches every take with words, so the one with the extra condition has to look first."),
            new QuizQuestion(
                "In Rest, what does case ((0, 0), _): check?",
                null,
                ["That the place is the camp, whatever the hero is like", "That the hero has 0 health", "That both the place and the hero are null", "That the hero is at any place with an X of 0"],
                0,
                "It's a positional pattern on the tuple (place, tired). Its first part is another positional pattern, on the Point; its second is a discard."),
        ],
        RecapCards =
        [
            new RecapCard("2.17.9.c1", "How does the command reader recognise a command?", "It splits the typed text into words and switches on them, with a list pattern for each shape: [\"look\"], [\"go\", var direction], [\"take\", .. var rest] and so on."),
            new RecapCard("2.17.9.c2", "How does go check a direction that leads nowhere?", "Step gives a Point? from a switch with or patterns, null for anything else, and Step(here, direction) is Point next checks it and names it in one go."),
            new RecapCard("2.17.9.c3", "When does a switch need a _ or a default, and when not?", "An open list, such as whatever the player types, needs one. A closed list, such as a point's X or a bag's length, can be covered completely without one, and then the compiler keeps it complete."),
        ],
    };
}
