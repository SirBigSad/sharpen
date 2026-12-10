namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 4.4, Unit testing: checks that run themselves, for someone who has finished Parts 1 to 3 and units 4.1 to 4.3.
/// It starts from the check lists of lesson 4.3.10, turned into automated unit tests written by hand with a small runner
/// of your own; then Sharpen's xUnit: [Fact] and Assert.Equal, the test runner and its report; arrange, act, assert;
/// the other asserts and the failure message each one gives; test names that explain a failure; [Theory] and
/// [InlineData]; Assert.Throws for code that refuses bad values; the test class's constructor as setup, run for every
/// test; and choosing what to test, with a regression test for every bug, ending with tests for Emberfall's damage rules.
/// Code with tests is checked by its tests' report, a line for each test in the order written, so exercises and drills
/// about tests expect lines such as "Passed: DamageTests.Armour_reduces_damage". Nothing uses Random, which unit 6.5
/// teaches, or the clock, and no example or solution ends with an uncaught exception: a failed test is reported, never a
/// crash. Teardown waits for lesson 4.6.7.
/// </summary>
internal static class Unit_4_4
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        TestsChecksThatRunThemselves(),
        YourFirstTest(),
        ArrangeActAssert(),
        MoreWaysToAssert(),
        NamesThatExplainAFailure(),
        ManyCasesTheoryAndInlineData(),
        TestingThatCodeThrows(),
        AFreshObjectForEveryTest(),
        WhatToTest(),
        ProjectTestsForTheDamageRules(),
    ];

    private static LessonContent TestsChecksThatRunThemselves() => new()
    {
        LessonId = "4.4.1",
        Concept = """
            Lesson 4.3.10 ended with a check list: a few lines that call your code, compare each answer with the right one, and print whether it matched. Run after every change, it caught a fix that broke something else. This unit turns that habit into the way professionals check their code.

            An **automated test** is code that checks other code and reports whether it worked, so the checks run in seconds every time something changes. You don't play the game and look: the test does the looking, and says Passed or Failed.

            A **unit test** is an automated test of one small piece of code, such as one method, on its own. It doesn't start the game, open a menu or wait for typing. It calls the method straight away, with values you choose, and checks the answer.

            **Why you'd want it.** Emberfall will have hundreds of rules: damage, healing, prices, XP, loot. Any change to one could break another. Checking them all by playing would take an afternoon, so nobody does it, and old bugs creep back in as regressions (lesson 4.3.10). A hundred unit tests run in under a second, every time.

            Think of an innkeeper's morning round. Every door locked, every lamp filled, every barrel tapped. She doesn't trust that they were fine yesterday: she checks them all, every morning, and only the ones that aren't right need her attention.

            **The smallest program:**

            ```
            Check("armour reduces damage", Damage.Hit(10, 3) == 7);
            Check("a hit always does at least 1", Damage.Hit(2, 5) == 1);

            void Check(string name, bool passed)
            {
                Console.WriteLine(passed ? $"Passed: {name}" : $"Failed: {name}");
            }

            static class Damage
            {
                public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
            }
            ```

            ```text
            Passed: armour reduces damage
            Passed: a hit always does at least 1
            ```

            **Piece by piece:**

            - Damage.Hit is the code being tested: the attack minus the armour, but never less than 1.
            - Each Check line is one test. It has a name that says what it checks, it calls Hit with values chosen for the test, and it compares the answer with the one it should be.
            - 7 and 1 weren't found by running Hit. They were worked out by hand, from the rule: 10 take away 3 is 7, and 2 take away 5 is below 1, so the hit does 1.
            - Check prints Passed or Failed, so nobody has to read numbers and decide.

            **Expected and actual.** The answer you worked out is the expected value; the one the code gives is the actual value. When a test fails, a report that shows both says what went wrong:

            ```
            void Expect(string name, int actual, int expected)
            {
                if (actual == expected)
                {
                    Console.WriteLine($"Passed: {name}");
                }
                else
                {
                    Console.WriteLine($"Failed: {name}: expected {expected}, got {actual}");
                }
            }
            ```

            A line like `Failed: healing stops at the most: expected 100, got 115` tells you where to look before you've opened the code.

            **The rules:**

            1. Work out the expected value yourself, from the rule, before you run the code.
            2. Test one thing at a time, and give each test a name that says what.
            3. Call the method straight away, with values you choose: no menus, no typing.
            4. Print Passed or Failed, never just the value.
            5. Run every test after every change.

            **Common mistakes:**

            - Taking the expected value from the code's own output. If the code is wrong, the test now expects the wrong answer, and passes.
            - Working the expected value out with the same formula as the code, such as `Damage.Hit(10, 3) == Math.Max(1, 10 - 3)`. A mistake in the formula would be on both sides, so they'd still agree.
            - Printing the value for someone to read. That's a trace, not a test.
            - Testing through the whole game, by typing commands, when one call to a method would do.
            """,
        UnderTheHood = """
            **A runner.** Once a program has dozens of tests, Check isn't quite enough. A test whose code throws an exception would stop the whole program, and every test after it would never run. And with fifty lines of Passed, a count at the end saves reading them all. Code that runs each test inside a try block (lesson 4.1.2), reports an exception as that test's failure, and counts the results is called a runner. The third example builds a small one. Every testing library comes with one, and the next lesson uses xUnit's.

            **Rules in methods.** A unit test can only call what's in a method. A damage rule written in the middle of the code that prints a fight and reads the player's choice can't be tested on its own. Kept in a method that's handed values and gives back an answer, like Hit, it can. It's the same idea as passing the time in (lesson 1.17.7) and pure functions (lesson 3.10.1).

            **Unit, and bigger.** A unit test checks one piece on its own. There are tests of several pieces working together too, and unit 4.5 shows them. Most of a project's tests are unit tests, because they're small, quick, and when one fails it points straight at the piece with the bug.

            **Tests are code too.** A test can have a bug of its own, such as a check that can never fail. A test you've never seen fail might not be testing anything. Professionals break the code on purpose once, watch the test fail, and put it back.
            """,
        Examples =
        [
            new WorkedExample(
                "Two checks",
                """
                Check("armour reduces damage", Damage.Hit(10, 3) == 7);
                Check("a hit always does at least 1", Damage.Hit(2, 5) == 1);

                void Check(string name, bool passed)
                {
                    Console.WriteLine(passed ? $"Passed: {name}" : $"Failed: {name}");
                }

                static class Damage
                {
                    public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                }
                """,
                """
                This prints:

                ```text
                Passed: armour reduces damage
                Passed: a hit always does at least 1
                ```

                The two lines at the top are the tests. Each one calls Hit with values picked to check one part of the rule: the first checks that armour is taken off, the second that a hit never drops below 1. The comparisons, `== 7` and `== 1`, give true or false, and Check turns that into a line of the report.

                Check is a local function (lesson 1.13.6), so the tests can call it above the place it's written.

                **Try this:** break Hit on purpose by taking out the Math.Max, so it's just `attack - armour`. The second test now prints `Failed: a hit always does at least 1`. Put it back, and both pass again.
                """),
            new WorkedExample(
                "Expected and actual",
                """
                Expect("a potion heals 25", Potion.Heal(40, 100, 25), 65);
                Expect("healing stops at the most", Potion.Heal(90, 100, 25), 100);
                Expect("healing at full health does nothing", Potion.Heal(100, 100, 25), 100);

                void Expect(string name, int actual, int expected)
                {
                    if (actual == expected)
                    {
                        Console.WriteLine($"Passed: {name}");
                    }
                    else
                    {
                        Console.WriteLine($"Failed: {name}: expected {expected}, got {actual}");
                    }
                }

                static class Potion
                {
                    public static int Heal(int health, int maxHealth, int amount) => Math.Min(maxHealth, health) + amount;
                }
                """,
                """
                This prints:

                ```text
                Passed: a potion heals 25
                Failed: healing stops at the most: expected 100, got 115
                Failed: healing at full health does nothing: expected 100, got 125
                ```

                Each test hands Expect the actual value, from calling Heal, and the expected value, worked out by hand: 40 + 25 is 65, and anything over 100 should stop at 100.

                The first test passes, and on its own it would have said Heal was fine. The other two find the bug, and their lines give the numbers: 115 is 90 + 25 with no limit at all. Heal limits the health before adding the healing, instead of after.

                **Try this:** fix Heal with `Math.Min(maxHealth, health + amount)`, and run it again. All three pass.
                """),
            new WorkedExample(
                "A runner that survives a crash",
                """
                int failed = 0;
                Run("spending takes the gold", () =>
                {
                    Purse purse = new Purse(30);
                    purse.Spend(10);
                    return purse.Gold == 20;
                });
                Run("you can spend exactly what you have", () =>
                {
                    Purse purse = new Purse(10);
                    purse.Spend(10);
                    return purse.Gold == 0;
                });
                Run("earning adds gold", () =>
                {
                    Purse purse = new Purse(5);
                    purse.Earn(7);
                    return purse.Gold == 12;
                });
                Console.WriteLine(failed == 0 ? "All passed." : $"{failed} failed.");

                void Run(string name, Func<bool> test)
                {
                    try
                    {
                        if (test())
                        {
                            Console.WriteLine($"Passed: {name}");
                            return;
                        }

                        Console.WriteLine($"Failed: {name}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed: {name}: {ex.GetType().Name}: {ex.Message}");
                    }

                    failed++;
                }

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public void Spend(int amount)
                    {
                        if (amount >= Gold)
                        {
                            throw new InvalidOperationException($"You need {amount} gold, but have {Gold}.");
                        }

                        Gold -= amount;
                    }

                    public void Earn(int amount) => Gold += amount;
                }
                """,
                """
                This prints:

                ```text
                Passed: spending takes the gold
                Failed: you can spend exactly what you have: InvalidOperationException: You need 10 gold, but have 10.
                Passed: earning adds gold
                1 failed.
                ```

                Each test is now a lambda (lesson 3.6.1) that gives back true or false: a Func<bool> (lesson 3.5.4). The test's own steps, making a purse and spending from it, live inside it, so Run decides when they happen.

                Run calls the test inside a try block. The second test's Spend throws, because `>=` refuses to spend 10 of 10 gold. Without the try block, that exception would have stopped the program, and "earning adds gold" would never have run. With it, Run reports the exception as that test's failure, counts it, and carries on.

                **Try this:** fix Spend's condition to `amount > Gold`. The report says all three passed, and `All passed.` at the end.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Check("a sword costs 40", Shop.Price("sword") == 40);
                Check("a rope costs 3", Shop.Price("rope") == 3);

                void Check(string name, bool passed)
                {
                    Console.WriteLine(passed ? $"Passed: {name}" : $"Failed: {name}");
                }

                static class Shop
                {
                    public static int Price(string item) => item == "sword" ? 40 : 5;
                }
                """,
                "What does this print?",
                ["Passed: a sword costs 40, then Failed: a rope costs 3", "Passed for both", "Failed for both", "Passed: a sword costs 40, and then it stops"],
                0,
                "The sword is 40, so the first comparison is true. Anything else costs 5, so the rope's comparison, 5 == 3, is false, and its line says Failed."),
            new PredictQuestion(
                """
                Expect("a level 4 kill is worth 45 XP", Xp.ForKill(4), 45);

                void Expect(string name, int actual, int expected)
                {
                    if (actual == expected)
                    {
                        Console.WriteLine($"Passed: {name}");
                    }
                    else
                    {
                        Console.WriteLine($"Failed: {name}: expected {expected}, got {actual}");
                    }
                }

                static class Xp
                {
                    public static int ForKill(int level) => level * 10;
                }
                """,
                "What does this print?",
                ["Failed: a level 4 kill is worth 45 XP: expected 45, got 40", "Passed: a level 4 kill is worth 45 XP", "Failed: a level 4 kill is worth 45 XP: expected 40, got 45", "45"],
                0,
                "ForKill(4) is 40, the actual value. The test expected 45, the value written in it. Expect prints the expected value first, then what it got."),
            new PredictQuestion(
                """
                Check("a critical hit doubles the damage", Damage.Critical(10) == Damage.Critical(10));

                void Check(string name, bool passed)
                {
                    Console.WriteLine(passed ? $"Passed: {name}" : $"Failed: {name}");
                }

                static class Damage
                {
                    public static int Critical(int damage) => damage * 2 + 1;
                }
                """,
                "Critical should double the damage, and it has a bug. What does this print?",
                ["Passed: a critical hit doubles the damage", "Failed: a critical hit doubles the damage", "21", "Nothing: it crashes"],
                0,
                "The test compares the code with itself: 21 == 21 is true, whatever Critical does. The expected value should be written in the test, worked out by hand: 20."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.4.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first checks",
                Prompt = """
                    Write a static class `Damage` with `public static int Hit(int attack, int armour)`: the attack minus the armour, but never below 1 (use Math.Max). Then write `void Check(string name, bool passed)`, which prints `Passed: ` or `Failed: ` and the name, and two checks: `Damage.Hit(10, 3)` is 7, and `Damage.Hit(2, 5)` is 1. It should print:

                    ```text
                    Passed: armour reduces damage
                    Passed: a hit always does at least 1
                    ```
                    """,
                ExpectedOutput = "Passed: armour reduces damage\nPassed: a hit always does at least 1",
                MustContain = ["void Check(string name, bool passed)", "Damage.Hit(10, 3)", "Damage.Hit(2, 5)"],
                MustNotContain = ["Passed: armour", "Passed: a hit"],
                Hint = "Each check is one line: Check(\"the name\", Damage.Hit(10, 3) == 7);. Check itself prints passed ? $\"Passed: {name}\" : $\"Failed: {name}\".",
                Solution = """
                    Check("armour reduces damage", Damage.Hit(10, 3) == 7);
                    Check("a hit always does at least 1", Damage.Hit(2, 5) == 1);

                    void Check(string name, bool passed)
                    {
                        Console.WriteLine(passed ? $"Passed: {name}" : $"Failed: {name}");
                    }

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Two more checks",
                Prompt = """
                    The XP needed for the next level is 100 plus 50 for each level. There's one check. Work out the answers by hand, and add checks for level 1 and level 10 underneath it, so it prints:

                    ```text
                    Passed: level 2 needs 200 XP
                    Passed: level 1 needs 150 XP
                    Passed: level 10 needs 600 XP
                    ```
                    """,
                StarterCode = """
                    Check("level 2 needs 200 XP", Xp.ToNextLevel(2) == 200);

                    void Check(string name, bool passed)
                    {
                        Console.WriteLine(passed ? $"Passed: {name}" : $"Failed: {name}");
                    }

                    static class Xp
                    {
                        public static int ToNextLevel(int level) => 100 + level * 50;
                    }
                    """,
                ExpectedOutput = "Passed: level 2 needs 200 XP\nPassed: level 1 needs 150 XP\nPassed: level 10 needs 600 XP",
                MustContain = ["Xp.ToNextLevel(1)", "Xp.ToNextLevel(10)"],
                MustNotContain = ["Passed: level"],
                Hint = "Copy the first check's shape. For level 10: 100 + 10 × 50.",
                Solution = """
                    Check("level 2 needs 200 XP", Xp.ToNextLevel(2) == 200);
                    Check("level 1 needs 150 XP", Xp.ToNextLevel(1) == 150);
                    Check("level 10 needs 600 XP", Xp.ToNextLevel(10) == 600);

                    void Check(string name, bool passed)
                    {
                        Console.WriteLine(passed ? $"Passed: {name}" : $"Failed: {name}");
                    }

                    static class Xp
                    {
                        public static int ToNextLevel(int level) => 100 + level * 50;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Expected and actual",
                Prompt = """
                    Write a static class `Potion` with `public static int Heal(int health, int maxHealth, int amount)`, which adds the amount but never goes above maxHealth. Then write `void Expect(string name, int actual, int expected)`, which prints `Passed: ` and the name when the two match, and otherwise `Failed: `, the name, and `: expected E, got A`. Test that a potion of 25 takes 40 of 100 to 65, takes 90 to 100, and leaves 100 at 100:

                    ```text
                    Passed: a potion heals 25
                    Passed: healing stops at the most
                    Passed: healing at full health does nothing
                    ```
                    """,
                ExpectedOutput = "Passed: a potion heals 25\nPassed: healing stops at the most\nPassed: healing at full health does nothing",
                MustContain = ["void Expect(string name, int actual, int expected)", "Potion.Heal("],
                MustNotContain = ["Passed: a potion", "Passed: healing"],
                Hint = "Heal is Math.Min(maxHealth, health + amount). Each test is Expect(\"its name\", Potion.Heal(40, 100, 25), 65);, with the actual value first.",
                Solution = """
                    Expect("a potion heals 25", Potion.Heal(40, 100, 25), 65);
                    Expect("healing stops at the most", Potion.Heal(90, 100, 25), 100);
                    Expect("healing at full health does nothing", Potion.Heal(100, 100, 25), 100);

                    void Expect(string name, int actual, int expected)
                    {
                        if (actual == expected)
                        {
                            Console.WriteLine($"Passed: {name}");
                        }
                        else
                        {
                            Console.WriteLine($"Failed: {name}: expected {expected}, got {actual}");
                        }
                    }

                    static class Potion
                    {
                        public static int Heal(int health, int maxHealth, int amount) => Math.Min(maxHealth, health + amount);
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.1.e4",
                Tier = ExerciseTier.Core,
                Title = "The test is right",
                Prompt = """
                    A merchant pays half an item's price, rounded down. Both tests fail: run it and read the numbers. The tests are right, so fix SellPrice, not them, until it prints:

                    ```text
                    Passed: a merchant pays half the price
                    Passed: odd prices round down
                    ```
                    """,
                StarterCode = """
                    Expect("a merchant pays half the price", Shop.SellPrice(40), 20);
                    Expect("odd prices round down", Shop.SellPrice(15), 7);

                    void Expect(string name, int actual, int expected)
                    {
                        if (actual == expected)
                        {
                            Console.WriteLine($"Passed: {name}");
                        }
                        else
                        {
                            Console.WriteLine($"Failed: {name}: expected {expected}, got {actual}");
                        }
                    }

                    static class Shop
                    {
                        public static int SellPrice(int price) => price / 2 + 1;
                    }
                    """,
                ExpectedOutput = "Passed: a merchant pays half the price\nPassed: odd prices round down",
                MustContain = ["Expect(\"a merchant pays half the price\", Shop.SellPrice(40), 20);", "Expect(\"odd prices round down\", Shop.SellPrice(15), 7);"],
                MustNotContain = ["+ 1"],
                Hint = "Both answers are exactly 1 too many. Dividing two ints already rounds down (lesson 1.10.1).",
                Solution = """
                    Expect("a merchant pays half the price", Shop.SellPrice(40), 20);
                    Expect("odd prices round down", Shop.SellPrice(15), 7);

                    void Expect(string name, int actual, int expected)
                    {
                        if (actual == expected)
                        {
                            Console.WriteLine($"Passed: {name}");
                        }
                        else
                        {
                            Console.WriteLine($"Failed: {name}: expected {expected}, got {actual}");
                        }
                    }

                    static class Shop
                    {
                        public static int SellPrice(int price) => price / 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: levels",
                Prompt = """
                    Without looking back, write a static class `Level` with `public static int For(int xp)`: every 100 XP is a level, starting from level 1, so 0 to 99 XP is level 1 and 100 is level 2. Write Expect, with the actual value before the expected one, and four tests, working each answer out by hand first:

                    ```text
                    Passed: 0 XP is level 1
                    Passed: 99 XP is still level 1
                    Passed: 100 XP is level 2
                    Passed: 250 XP is level 3
                    ```
                    """,
                ExpectedOutput = "Passed: 0 XP is level 1\nPassed: 99 XP is still level 1\nPassed: 100 XP is level 2\nPassed: 250 XP is level 3",
                MustContain = ["void Expect(string name, int actual, int expected)", "Level.For(99)", "Level.For(100)"],
                MustNotContain = ["Passed: 0", "Passed: 99", "Passed: 100", "Passed: 250"],
                Hint = "xp / 100 + 1. The tests at 99 and 100 are the edge cases (lesson 1.19.5): one either side of the limit.",
                Solution = """
                    Expect("0 XP is level 1", Level.For(0), 1);
                    Expect("99 XP is still level 1", Level.For(99), 1);
                    Expect("100 XP is level 2", Level.For(100), 2);
                    Expect("250 XP is level 3", Level.For(250), 3);

                    void Expect(string name, int actual, int expected)
                    {
                        if (actual == expected)
                        {
                            Console.WriteLine($"Passed: {name}");
                        }
                        else
                        {
                            Console.WriteLine($"Failed: {name}: expected {expected}, got {actual}");
                        }
                    }

                    static class Level
                    {
                        public static int For(int xp) => xp / 100 + 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Survive a crash",
                Prompt = """
                    The second test makes Shoot throw an exception, and the whole program stops: the third test never runs. Change Run so that it calls the test inside a try block, and a catch block for any exception prints `Failed: `, the name, a colon, a space and the exception's class name, then counts it as failed. Don't fix the quiver yet: the runner should report its bug. It should print:

                    ```text
                    Passed: shooting uses an arrow
                    Failed: you can shoot your last arrow: InvalidOperationException
                    Passed: a new quiver holds its arrows
                    1 failed
                    ```
                    """,
                StarterCode = """
                    int failed = 0;
                    Run("shooting uses an arrow", () =>
                    {
                        Quiver quiver = new Quiver(3);
                        quiver.Shoot();
                        return quiver.Arrows == 2;
                    });
                    Run("you can shoot your last arrow", () =>
                    {
                        Quiver quiver = new Quiver(1);
                        quiver.Shoot();
                        return quiver.Arrows == 0;
                    });
                    Run("a new quiver holds its arrows", () => new Quiver(5).Arrows == 5);
                    Console.WriteLine($"{failed} failed");

                    void Run(string name, Func<bool> test)
                    {
                        if (test())
                        {
                            Console.WriteLine($"Passed: {name}");
                            return;
                        }

                        Console.WriteLine($"Failed: {name}");
                        failed++;
                    }

                    class Quiver(int arrows)
                    {
                        public int Arrows { get; private set; } = arrows;

                        public void Shoot()
                        {
                            if (Arrows <= 1)
                            {
                                throw new InvalidOperationException("The quiver is empty.");
                            }

                            Arrows--;
                        }
                    }
                    """,
                ExpectedOutput = "Passed: shooting uses an arrow\nFailed: you can shoot your last arrow: InvalidOperationException\nPassed: a new quiver holds its arrows\n1 failed",
                MustContain = ["catch (Exception", "Arrows <= 1"],
                MustNotContain = ["Failed: you can"],
                Hint = "Wrap everything that calls test() in try { }. The catch block prints with ex.GetType().Name. Move failed++ after the try and catch, so both kinds of failure reach it, and keep the return for a pass.",
                Solution = """
                    int failed = 0;
                    Run("shooting uses an arrow", () =>
                    {
                        Quiver quiver = new Quiver(3);
                        quiver.Shoot();
                        return quiver.Arrows == 2;
                    });
                    Run("you can shoot your last arrow", () =>
                    {
                        Quiver quiver = new Quiver(1);
                        quiver.Shoot();
                        return quiver.Arrows == 0;
                    });
                    Run("a new quiver holds its arrows", () => new Quiver(5).Arrows == 5);
                    Console.WriteLine($"{failed} failed");

                    void Run(string name, Func<bool> test)
                    {
                        try
                        {
                            if (test())
                            {
                                Console.WriteLine($"Passed: {name}");
                                return;
                            }

                            Console.WriteLine($"Failed: {name}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Failed: {name}: {ex.GetType().Name}");
                        }

                        failed++;
                    }

                    class Quiver(int arrows)
                    {
                        public int Arrows { get; private set; } = arrows;

                        public void Shoot()
                        {
                            if (Arrows <= 1)
                            {
                                throw new InvalidOperationException("The quiver is empty.");
                            }

                            Arrows--;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Checks for text",
                Prompt = """
                    Write a static class `Names` with `public static string Tidy(string name)`, which trims the spaces off and gives back the name with a capital first letter and the rest in lower case. Write an Expect for text, `void Expect(string name, string actual, string expected)`, which prints `Passed: ` and the name, or `Failed: `, the name and `: expected "E", got "A"`, with the quotes. Test it with `"  Ayla  "`, `"bram"` and `"CORA"`:

                    ```text
                    Passed: spaces are trimmed
                    Passed: the first letter is a capital
                    Passed: the rest is lower case
                    ```
                    """,
                ExpectedOutput = "Passed: spaces are trimmed\nPassed: the first letter is a capital\nPassed: the rest is lower case",
                MustContain = ["void Expect(string name, string actual, string expected)", "Names.Tidy(\"  Ayla  \")", "Names.Tidy(\"bram\")", "Names.Tidy(\"CORA\")"],
                MustNotContain = ["Passed: spaces", "Passed: the"],
                Hint = "Trim first. Then char.ToUpper(trimmed[0]) joined to trimmed.Substring(1).ToLower(), as in lesson 1.9.8. In the failure line, \\\" puts a quote inside the string.",
                Solution = """
                    Expect("spaces are trimmed", Names.Tidy("  Ayla  "), "Ayla");
                    Expect("the first letter is a capital", Names.Tidy("bram"), "Bram");
                    Expect("the rest is lower case", Names.Tidy("CORA"), "Cora");

                    void Expect(string name, string actual, string expected)
                    {
                        if (actual == expected)
                        {
                            Console.WriteLine($"Passed: {name}");
                        }
                        else
                        {
                            Console.WriteLine($"Failed: {name}: expected \"{expected}\", got \"{actual}\"");
                        }
                    }

                    static class Names
                    {
                        public static string Tidy(string name)
                        {
                            string trimmed = name.Trim();
                            return char.ToUpper(trimmed[0]) + trimmed.Substring(1).ToLower();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The wallet's checks",
                Prompt = """
                    Write a class `Wallet` with a primary constructor taking the starting gold, a `Gold` property only the class can set, and `public bool TryBuy(int price)`: if the price is more than the gold, it gives back false and changes nothing; otherwise it takes the price and gives back true. Then write a runner, `void Run(string name, Func<bool> test)`, which reports each test as Passed or Failed, catches any exception as a failure, and counts both. Each test makes its own wallet. Finish with a count:

                    ```text
                    Passed: buying takes the price
                    Passed: you can't buy what you can't afford
                    Passed: a refused sale keeps your gold
                    Passed: spending everything leaves 0
                    4 passed, 0 failed
                    ```

                    The tests: 30 gold, buy for 12, and 18 is left; 5 gold can't buy for 8; after that refusal, the 5 gold is still there; and 10 gold buys for 10, leaving 0.
                    """,
                ExpectedOutput = "Passed: buying takes the price\nPassed: you can't buy what you can't afford\nPassed: a refused sale keeps your gold\nPassed: spending everything leaves 0\n4 passed, 0 failed",
                MustContain = ["class Wallet(int ", "public bool TryBuy(int price)", "void Run(string name, Func<bool> test)", "catch (Exception"],
                MustNotContain = ["4 passed", "Passed: buying", "Passed: you", "Passed: a refused", "Passed: spending"],
                Hint = "Keep two counters, passed and failed, at the top. A test like \"you can't buy what you can't afford\" gives back !wallet.TryBuy(8). For the last one, wallet.TryBuy(10) && wallet.Gold == 0.",
                Solution = """
                    int passed = 0;
                    int failed = 0;
                    Run("buying takes the price", () =>
                    {
                        Wallet wallet = new Wallet(30);
                        wallet.TryBuy(12);
                        return wallet.Gold == 18;
                    });
                    Run("you can't buy what you can't afford", () =>
                    {
                        Wallet wallet = new Wallet(5);
                        return !wallet.TryBuy(8);
                    });
                    Run("a refused sale keeps your gold", () =>
                    {
                        Wallet wallet = new Wallet(5);
                        wallet.TryBuy(8);
                        return wallet.Gold == 5;
                    });
                    Run("spending everything leaves 0", () =>
                    {
                        Wallet wallet = new Wallet(10);
                        return wallet.TryBuy(10) && wallet.Gold == 0;
                    });
                    Console.WriteLine($"{passed} passed, {failed} failed");

                    void Run(string name, Func<bool> test)
                    {
                        try
                        {
                            if (test())
                            {
                                Console.WriteLine($"Passed: {name}");
                                passed++;
                                return;
                            }

                            Console.WriteLine($"Failed: {name}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Failed: {name}: {ex.GetType().Name}: {ex.Message}");
                        }

                        failed++;
                    }

                    class Wallet(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public bool TryBuy(int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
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
                Id = "4.4.1.d1",
                Prompt = """
                    Every test fails, with lines like `Failed: armour reduces damage: expected 7, got 7`. Expected and actual are the same, so Hit isn't the problem: the bug is in the test code itself. Fix it so it prints:

                    ```text
                    Passed: armour reduces damage
                    Passed: a hit always does at least 1
                    ```
                    """,
                BrokenCode = """
                    Expect("armour reduces damage", Damage.Hit(10, 3), 7);
                    Expect("a hit always does at least 1", Damage.Hit(2, 5), 1);

                    void Expect(string name, int actual, int expected)
                    {
                        if (actual != expected)
                        {
                            Console.WriteLine($"Passed: {name}");
                        }
                        else
                        {
                            Console.WriteLine($"Failed: {name}: expected {expected}, got {actual}");
                        }
                    }

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }
                    """,
                ExpectedOutput = "Passed: armour reduces damage\nPassed: a hit always does at least 1",
                Hint = "A test passes when the actual value matches the expected one. Read the if's condition out loud.",
                Solution = """
                    Expect("armour reduces damage", Damage.Hit(10, 3), 7);
                    Expect("a hit always does at least 1", Damage.Hit(2, 5), 1);

                    void Expect(string name, int actual, int expected)
                    {
                        if (actual == expected)
                        {
                            Console.WriteLine($"Passed: {name}");
                        }
                        else
                        {
                            Console.WriteLine($"Failed: {name}: expected {expected}, got {actual}");
                        }
                    }

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an automated test?",
                null,
                ["Code that checks other code and reports whether it worked", "Playing the game to see whether it works", "A comment saying what a method should do", "A breakpoint that stops on every bug"],
                0,
                "An automated test is code. It calls your code, compares the answer with the right one, and reports Passed or Failed, in seconds, as often as you like."),
            new QuizQuestion(
                "What makes a test a unit test?",
                null,
                ["It checks one small piece of code, such as one method, on its own", "It checks the whole game from start to finish", "It's written in a unit of its own", "It only uses whole numbers"],
                0,
                "A unit test calls one piece straight away, with chosen values. No menus, no typing, no rest of the game."),
            new QuizQuestion(
                "Where should a test's expected value come from?",
                null,
                ["You work it out by hand, from the rule, before running the code", "You run the code and copy what it prints", "You call the same method again", "From the player"],
                0,
                "Copied from the code, or worked out the code's way, an expected value carries the code's bugs with it, and the test passes anyway."),
            new QuizQuestion(
                "Why does a runner call each test inside a try block?",
                null,
                ["So a test that throws is reported as a failure, and the other tests still run", "To make the tests run faster", "So that tests can't fail", "Because Console.WriteLine can throw"],
                0,
                "Without the try block, one test's exception would stop the whole program. With it, that test fails and the runner carries on with the rest."),
            new QuizQuestion(
                "What's wrong with this test?",
                "Check(\"crits double damage\", Damage.Critical(10) == Damage.Critical(10));",
                ["It compares the code with itself, so it passes whatever Critical does", "Check needs three arguments", "== can't compare method calls", "Nothing"],
                0,
                "Any value equals itself. The test should compare Critical(10) with 20, the answer worked out by hand."),
        ],
        RecapCards =
        [
            new RecapCard("4.4.1.c1", "What is an automated test?", "Code that checks other code and reports whether it worked, so the checks run in seconds every time something changes."),
            new RecapCard("4.4.1.c2", "What is a unit test?", "An automated test of one small piece of code, such as one method, on its own: called straight away, with values you choose."),
            new RecapCard("4.4.1.c3", "What are the expected and actual values?", "The expected value is the answer you worked out by hand from the rule; the actual value is what the code gives. A test passes when they match."),
            new RecapCard("4.4.1.c4", "What does a runner do with a test that throws?", "It catches the exception, reports that test as failed, and carries on with the rest."),
        ],
    };

    private static LessonContent YourFirstTest() => new()
    {
        LessonId = "4.4.2",
        Concept = """
            Writing Check, Expect and a runner for every program gets old fast, and every project would end up with its own, slightly different ones. So C# programmers use a testing library: one set of tools for writing tests, with a runner that comes with it.

            **xUnit** is a popular library for writing tests in C#. Sharpen has its own copy of its [Fact], [Theory], [InlineData] and Assert, so tests work here as on a PC. A **test runner** is the tool that finds a program's tests, runs each one and reports which passed and which failed. Sharpen's Test button is one.

            **Why you'd want it.** You write only the tests. Finding them, running them one at a time, catching what they throw and reporting it: the runner does all that for you, the same way in every project. And tests written with xUnit run unchanged in the tools you'll use on a PC.

            Think of the scales in a market. Every trader could carve their own weights, and nobody would agree on what a pound of flour is. Scales everyone uses, checked the same way, mean you only have to do the weighing.

            **The smallest test:**

            ```
            using Xunit;

            static class Damage
            {
                public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
            }

            public class DamageTests
            {
                [Fact]
                public void Armour_reduces_damage()
                {
                    Assert.Equal(7, Damage.Hit(10, 3));
                }
            }
            ```

            Run the tests, and the report says:

            ```text
            Passed: DamageTests.Armour_reduces_damage
            ```

            **Piece by piece:**

            - `using Xunit;` (lesson 1.18.5) brings in xUnit's names, such as Fact and Assert.
            - `public class DamageTests` is a **test class**: a class that holds tests, usually named after what they test, with Tests on the end. It's public, as xUnit expects.
            - `[Fact]` is an attribute (lesson 1.16.4), a label on the method below it. The runner looks for it: every method that has it is a test. A fact is something that's simply true, with no inputs.
            - `public void Armour_reduces_damage()` is the test: public, void, no parameters. Its name says what it checks, with underscores between the words, so the report reads like a sentence. Lesson 4.4.5 is all about names.
            - `Assert.Equal(7, Damage.Hit(10, 3));` is the check. Assert is a static class (lesson 1.13.1) full of checks, and Equal compares two values: the expected one first, then the actual one. If they match, nothing happens. If they don't, it throws an exception, and that fails the test.
            - There are no top-level statements. A file of only tests needs none: Sharpen gives it an empty Main (lesson 1.18.3).

            **Running them.** On a phone, tap the file's name at the top of the editor and choose Run tests. On a PC, click Test above the editor, or press Ctrl+Shift+T. Sharpen counts how many passed and failed, then lists every test, failures first, with what went wrong under each failure. Tap a test's name to go to it. In a lesson, Check runs them, and an exercise compares the report's lines, written as in this lesson: `Passed:` or `Failed:` and the test's name, with what went wrong indented underneath. The editor shows the same report with a tick or a cross beside each test. A file with top-level statements and tests does both jobs: Run runs the program, and Run tests runs the tests.

            **When one fails.** Change the 7 to an 8, run the tests again, and the report says:

            ```text
            Failed: DamageTests.Armour_reduces_damage
                Assert.Equal() failed
                Expected: 8
                Actual:   7
            ```

            Expected is the value you wrote; Actual is what the code gave. A failed assert ends its own test, and the runner carries on with the next. So does any other exception a test throws: the report shows its class and message, such as `InvalidOperationException: The quiver is empty.`

            **The rules:**

            1. `using Xunit;` at the top of the file.
            2. A public test class, named after what it tests, with Tests on the end.
            3. Each test is a public void method with no parameters, marked `[Fact]`.
            4. `Assert.Equal(expected, actual)`: the value you worked out first, then the code's.
            5. Run the tests, and read every line of the report.

            **Common mistakes:**

            - No `using Xunit;`: **CS0246**, the type or namespace name 'Fact' could not be found (and again for 'FactAttribute', the attribute's full name), and **CS0103**, the name 'Assert' does not exist in the current context.
            - No `[Fact]`. It's an ordinary method, and the runner never finds it. If it was the file's only test and there are no top-level statements, there's nothing to run at all: **CS5001**, Program does not contain a static 'Main' method suitable for an entry point.
            - Expected and actual swapped. The test passes or fails just the same, but a failure says Expected: 7, Actual: 8, which sends you looking the wrong way.
            - A test with no assert. It passes as long as nothing throws, whatever the code gives back.
            """,
        UnderTheHood = """
            **How the runner finds tests.** When Sharpen builds your code, it reads it for methods marked [Fact]. To run one, it makes a new object of the test class, calls the method, and watches for an exception, much as your runner in lesson 4.4.1 did with try and catch. No exception means Passed.

            **What Assert.Equal does.** It's an ordinary method. It compares the two values, and when they differ it throws an exception whose message is the Expected and Actual lines. That exception is how a failed check reaches the runner, from wherever in the test it happens, and it's why the lines after a failed assert never run.

            **The same code on a PC.** Sharpen's copy of xUnit uses the same names as the real one. On a PC, a test project gets the xunit package from NuGet, .NET's online library of packages, and the tests you write here run there unchanged, in Visual Studio, Rider or VS Code. Unity's test tools are built on another library, NUnit, where a test is marked [Test] instead of [Fact]. Unit 5.11 shows them, and everything you learn here carries over.

            **Tests in their own project.** Real projects keep their tests in a project of their own, beside the game's, so the finished game doesn't carry them around. In Sharpen, tests sit in the same file as the code they test, which is simpler while you learn.
            """,
        Words =
        [
            new GlossaryWord("test class", "A class that holds tests, usually named after what they test, such as DamageTests."),
        ],
        Examples =
        [
            new WorkedExample(
                "Your first test",
                """
                using Xunit;

                static class Damage
                {
                    public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                }

                public class DamageTests
                {
                    [Fact]
                    public void Armour_reduces_damage()
                    {
                        Assert.Equal(7, Damage.Hit(10, 3));
                    }
                }
                """,
                """
                Run it, and the report is one line:

                ```text
                Passed: DamageTests.Armour_reduces_damage
                ```

                The report names each test by its class and its method: DamageTests, then Armour_reduces_damage. That's why both names should say what they're about.

                The file has no top-level statements, so there's no program to run: just the code being tested and its test. Run on an example in a lesson runs its tests, the way Run tests does in the editor.

                **Try this:** change the 7 to an 8. The report says Failed, with `Expected: 8` and `Actual: 7` underneath. Put it back.
                """),
            new WorkedExample(
                "A test that finds a bug",
                """
                using Xunit;

                static class Potion
                {
                    public static int Heal(int health, int maxHealth, int amount) => Math.Min(maxHealth, health) + amount;
                }

                public class PotionTests
                {
                    [Fact]
                    public void A_potion_heals_25()
                    {
                        Assert.Equal(65, Potion.Heal(40, 100, 25));
                    }

                    [Fact]
                    public void Healing_stops_at_the_most()
                    {
                        Assert.Equal(100, Potion.Heal(90, 100, 25));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: PotionTests.A_potion_heals_25
                Failed: PotionTests.Healing_stops_at_the_most
                    Assert.Equal() failed
                    Expected: 100
                    Actual:   115
                ```

                The same bug as lesson 4.4.1's second example, found by xUnit instead of by Expect. The first test passes. The second fails, and the lines under it come from Assert.Equal: it wanted 100, and Heal gave 115.

                Each test is a method of its own, so each passes or fails on its own. In the editor, the list shows the failure first, because it's what needs you.

                **Try this:** fix Heal with `Math.Min(maxHealth, health + amount)`. Both pass.
                """),
            new WorkedExample(
                "A crash fails only its own test",
                """
                using Xunit;

                class Quiver(int arrows)
                {
                    public int Arrows { get; private set; } = arrows;

                    public void Shoot()
                    {
                        if (Arrows <= 1)
                        {
                            throw new InvalidOperationException("The quiver is empty.");
                        }

                        Arrows--;
                    }
                }

                public class QuiverTests
                {
                    [Fact]
                    public void Shooting_uses_an_arrow()
                    {
                        Quiver quiver = new Quiver(3);
                        quiver.Shoot();
                        Assert.Equal(2, quiver.Arrows);
                    }

                    [Fact]
                    public void You_can_shoot_your_last_arrow()
                    {
                        Quiver quiver = new Quiver(1);
                        quiver.Shoot();
                        Assert.Equal(0, quiver.Arrows);
                    }

                    [Fact]
                    public void A_new_quiver_holds_its_arrows()
                    {
                        Assert.Equal(5, new Quiver(5).Arrows);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: QuiverTests.Shooting_uses_an_arrow
                Failed: QuiverTests.You_can_shoot_your_last_arrow
                    InvalidOperationException: The quiver is empty.
                Passed: QuiverTests.A_new_quiver_holds_its_arrows
                ```

                The second test never reaches its assert: Shoot throws first, because `<=` treats one arrow as none. The runner catches the exception, reports its class and message under the test, and goes on to the third test. That's the runner you wrote in lesson 4.4.1, built in.

                Tests can have several lines, as the first two do. The next lesson gives those lines a shape.

                **Try this:** change `Arrows <= 1` to `Arrows == 0`. All three pass.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Xunit;

                static class Damage
                {
                    public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                }

                public class DamageTests
                {
                    [Fact]
                    public void Armour_reduces_damage()
                    {
                        Assert.Equal(6, Damage.Hit(10, 3));
                    }
                }
                """,
                "What does Run tests report?",
                ["Failed: DamageTests.Armour_reduces_damage, with Expected: 6 and Actual: 7", "Passed: DamageTests.Armour_reduces_damage", "Failed, with Expected: 7 and Actual: 6", "The program crashes with an exception"],
                0,
                "Hit(10, 3) is 7, but the test expects 6. Expected is the first value handed to Equal, and Actual is what the code gave. The runner catches the failure, so nothing crashes."),
            new PredictQuestion(
                """
                using Xunit;

                public class LevelTests
                {
                    [Fact]
                    public void Level_1_needs_150()
                    {
                        Assert.Equal(150, 100 + 1 * 50);
                    }
                }
                """,
                "What is the report's line for this test?",
                ["Passed: LevelTests.Level_1_needs_150", "Passed: Level_1_needs_150", "Passed: LevelTests", "Passed: 150"],
                0,
                "A test is named by its class, a dot, and its method. 100 + 50 is 150, so it passes."),
            new PredictQuestion(
                """
                using Xunit;

                public class PurseTests
                {
                    [Fact]
                    public void First()
                    {
                        Assert.Equal(5, 2 + 2);
                    }

                    [Fact]
                    public void Second()
                    {
                        Assert.Equal(4, 2 + 2);
                    }
                }
                """,
                "The first test fails. What happens to the second?",
                ["It runs and passes: a failure only ends its own test", "It never runs", "It fails too", "It's skipped"],
                0,
                "The runner runs every test, one at a time. A failed assert throws inside First, and the runner reports it and moves on to Second."),
            new PredictQuestion(
                """
                using Xunit;

                static class Xp
                {
                    public static int ForKill(int level) => level * 100;
                }

                public class XpTests
                {
                    [Fact]
                    public void A_kill_gives_10_per_level()
                    {
                        Xp.ForKill(4);
                    }
                }
                """,
                "ForKill is wrong: it should be 10 per level. What does the report say?",
                ["Passed: XpTests.A_kill_gives_10_per_level", "Failed: XpTests.A_kill_gives_10_per_level", "Nothing: a test needs an assert", "400"],
                0,
                "The test calls ForKill and throws its answer away. Nothing throws, so it passes. A test without an assert checks nothing."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.4.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first test",
                Prompt = """
                    Write `using Xunit;`, a static class `Damage` with `public static int Hit(int attack, int armour)` (the attack minus the armour, never below 1), and a public test class `DamageTests` with one test, `Armour_reduces_damage`, which asserts that `Damage.Hit(10, 3)` is 7. Its report:

                    ```text
                    Passed: DamageTests.Armour_reduces_damage
                    ```
                    """,
                ExpectedOutput = "Passed: DamageTests.Armour_reduces_damage",
                MustContain = ["using Xunit;", "[Fact]", "Assert.Equal(", "Damage.Hit(10, 3)"],
                Hint = "The test is a public void method with [Fact] on the line above it. Inside: Assert.Equal(7, Damage.Hit(10, 3));, expected first.",
                Solution = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Fact]
                        public void Armour_reduces_damage()
                        {
                            Assert.Equal(7, Damage.Hit(10, 3));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A second test",
                Prompt = """
                    Add a second test to DamageTests, `A_hit_always_does_at_least_1`, which asserts that `Damage.Hit(2, 5)` is 1:

                    ```text
                    Passed: DamageTests.Armour_reduces_damage
                    Passed: DamageTests.A_hit_always_does_at_least_1
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Fact]
                        public void Armour_reduces_damage()
                        {
                            Assert.Equal(7, Damage.Hit(10, 3));
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DamageTests.Armour_reduces_damage\nPassed: DamageTests.A_hit_always_does_at_least_1",
                MustContain = ["Damage.Hit(2, 5)"],
                Hint = "Copy the first test's shape below it, inside the class: [Fact], the method, and an Assert.Equal with 1 first.",
                Solution = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Fact]
                        public void Armour_reduces_damage()
                        {
                            Assert.Equal(7, Damage.Hit(10, 3));
                        }

                        [Fact]
                        public void A_hit_always_does_at_least_1()
                        {
                            Assert.Equal(1, Damage.Hit(2, 5));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Potion tests",
                Prompt = """
                    Write a static class `Potion` with `public static int Heal(int health, int maxHealth, int amount)`, which adds the amount but never goes above maxHealth, and a test class `PotionTests` with two tests: `A_potion_heals_25`, which checks that a potion of 25 takes 40 of 100 to 65, and `Healing_stops_at_the_most`, which checks that it takes 90 to 100:

                    ```text
                    Passed: PotionTests.A_potion_heals_25
                    Passed: PotionTests.Healing_stops_at_the_most
                    ```
                    """,
                ExpectedOutput = "Passed: PotionTests.A_potion_heals_25\nPassed: PotionTests.Healing_stops_at_the_most",
                MustContain = ["using Xunit;", "[Fact]", "Assert.Equal(", "Potion.Heal(40, 100, 25)", "Potion.Heal(90, 100, 25)"],
                Hint = "Heal is Math.Min(maxHealth, health + amount). Each test is one Assert.Equal, with the value you worked out first.",
                Solution = """
                    using Xunit;

                    static class Potion
                    {
                        public static int Heal(int health, int maxHealth, int amount) => Math.Min(maxHealth, health + amount);
                    }

                    public class PotionTests
                    {
                        [Fact]
                        public void A_potion_heals_25()
                        {
                            Assert.Equal(65, Potion.Heal(40, 100, 25));
                        }

                        [Fact]
                        public void Healing_stops_at_the_most()
                        {
                            Assert.Equal(100, Potion.Heal(90, 100, 25));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Read the failure",
                Prompt = """
                    A merchant pays half an item's price, rounded down. Run the tests: both fail, and the lines under each say what was expected and what SellPrice gave. The tests are right. Fix SellPrice:

                    ```text
                    Passed: ShopTests.A_merchant_pays_half_the_price
                    Passed: ShopTests.Odd_prices_round_down
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Shop
                    {
                        public static int SellPrice(int price) => price / 2 + 1;
                    }

                    public class ShopTests
                    {
                        [Fact]
                        public void A_merchant_pays_half_the_price()
                        {
                            Assert.Equal(20, Shop.SellPrice(40));
                        }

                        [Fact]
                        public void Odd_prices_round_down()
                        {
                            Assert.Equal(7, Shop.SellPrice(15));
                        }
                    }
                    """,
                ExpectedOutput = "Passed: ShopTests.A_merchant_pays_half_the_price\nPassed: ShopTests.Odd_prices_round_down",
                MustContain = ["Assert.Equal(20, Shop.SellPrice(40));", "Assert.Equal(7, Shop.SellPrice(15));"],
                MustNotContain = ["+ 1"],
                Hint = "Expected 20, actual 21; expected 7, actual 8. Both are one too many.",
                Solution = """
                    using Xunit;

                    static class Shop
                    {
                        public static int SellPrice(int price) => price / 2;
                    }

                    public class ShopTests
                    {
                        [Fact]
                        public void A_merchant_pays_half_the_price()
                        {
                            Assert.Equal(20, Shop.SellPrice(40));
                        }

                        [Fact]
                        public void Odd_prices_round_down()
                        {
                            Assert.Equal(7, Shop.SellPrice(15));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: fair shares",
                Prompt = """
                    Without looking back, write a static class `Gold` with `public static int Share(int haul, int people)`, each person's share of the haul in whole coins, and a test class `GoldTests`. `Shares_are_equal` checks that 12 gold shared by 3 is 4 each; `Leftover_coins_are_not_shared` checks that 10 gold shared by 3 is 3 each:

                    ```text
                    Passed: GoldTests.Shares_are_equal
                    Passed: GoldTests.Leftover_coins_are_not_shared
                    ```
                    """,
                ExpectedOutput = "Passed: GoldTests.Shares_are_equal\nPassed: GoldTests.Leftover_coins_are_not_shared",
                MustContain = ["using Xunit;", "[Fact]", "Assert.Equal(", "Gold.Share(12, 3)", "Gold.Share(10, 3)"],
                Hint = "Share is haul / people: dividing two ints drops what's left over. The tests: the using, a public class, [Fact] on each public void method, and Assert.Equal with the expected value first.",
                Solution = """
                    using Xunit;

                    static class Gold
                    {
                        public static int Share(int haul, int people) => haul / people;
                    }

                    public class GoldTests
                    {
                        [Fact]
                        public void Shares_are_equal()
                        {
                            Assert.Equal(4, Gold.Share(12, 3));
                        }

                        [Fact]
                        public void Leftover_coins_are_not_shared()
                        {
                            Assert.Equal(3, Gold.Share(10, 3));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Testing text",
                Prompt = """
                    Write a static class `Names` with `public static string Tidy(string name)`, which trims the spaces off and gives back the name with a capital first letter and the rest in lower case. Assert.Equal compares text too: the expected string first. Write `NamesTests` with three tests: `Tidy_trims_spaces` (`"  Ayla  "` becomes `"Ayla"`), `Tidy_capitalises_the_first_letter` (`"bram"` becomes `"Bram"`) and `Tidy_makes_the_rest_lower_case` (`"CORA"` becomes `"Cora"`):

                    ```text
                    Passed: NamesTests.Tidy_trims_spaces
                    Passed: NamesTests.Tidy_capitalises_the_first_letter
                    Passed: NamesTests.Tidy_makes_the_rest_lower_case
                    ```
                    """,
                ExpectedOutput = "Passed: NamesTests.Tidy_trims_spaces\nPassed: NamesTests.Tidy_capitalises_the_first_letter\nPassed: NamesTests.Tidy_makes_the_rest_lower_case",
                MustContain = ["[Fact]", "Assert.Equal(\"Ayla\"", "Assert.Equal(\"Bram\"", "Assert.Equal(\"Cora\""],
                Hint = "Tidy: trim, then char.ToUpper(trimmed[0]) + trimmed.Substring(1).ToLower(). A test: Assert.Equal(\"Ayla\", Names.Tidy(\"  Ayla  \"));.",
                Solution = """
                    using Xunit;

                    static class Names
                    {
                        public static string Tidy(string name)
                        {
                            string trimmed = name.Trim();
                            return char.ToUpper(trimmed[0]) + trimmed.Substring(1).ToLower();
                        }
                    }

                    public class NamesTests
                    {
                        [Fact]
                        public void Tidy_trims_spaces()
                        {
                            Assert.Equal("Ayla", Names.Tidy("  Ayla  "));
                        }

                        [Fact]
                        public void Tidy_capitalises_the_first_letter()
                        {
                            Assert.Equal("Bram", Names.Tidy("bram"));
                        }

                        [Fact]
                        public void Tidy_makes_the_rest_lower_case()
                        {
                            Assert.Equal("Cora", Names.Tidy("CORA"));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A test that checks nothing",
                Prompt = """
                    A kill is worth 10 XP for each of the foe's levels, plus 5, so a level 4 kill is worth 45. This test passes, but only because it checks nothing: it calls ForKill and throws the answer away. Give it an assert that the answer is 45, run it, watch it fail, then fix ForKill:

                    ```text
                    Passed: XpTests.A_level_4_kill_is_worth_45
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Xp
                    {
                        public static int ForKill(int level) => level * 10;
                    }

                    public class XpTests
                    {
                        [Fact]
                        public void A_level_4_kill_is_worth_45()
                        {
                            Xp.ForKill(4);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: XpTests.A_level_4_kill_is_worth_45",
                MustContain = ["Assert.Equal(45, Xp.ForKill(4));"],
                Hint = "First the assert: Assert.Equal(45, Xp.ForKill(4));. The failure says Actual: 40, which is the 5 missing.",
                Solution = """
                    using Xunit;

                    static class Xp
                    {
                        public static int ForKill(int level) => level * 10 + 5;
                    }

                    public class XpTests
                    {
                        [Fact]
                        public void A_level_4_kill_is_worth_45()
                        {
                            Assert.Equal(45, Xp.ForKill(4));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The torch",
                Prompt = """
                    Write a class `Torch` with a primary constructor taking its fuel, a `Fuel` property only the class can set, a property `IsLit` that's true while the fuel is above 0, and `public void Burn(int turns)`, which uses up one fuel for each turn but never goes below 0. Then a test class `TorchTests`, where each test makes its own torch of 10:

                    - `A_new_torch_is_lit`: IsLit is true.
                    - `Burning_uses_fuel`: after burning 3 turns, the fuel is 7.
                    - `Fuel_never_goes_below_0`: after burning 25 turns, the fuel is 0.
                    - `A_burnt_out_torch_is_dark`: after burning 10 turns, IsLit is false.

                    ```text
                    Passed: TorchTests.A_new_torch_is_lit
                    Passed: TorchTests.Burning_uses_fuel
                    Passed: TorchTests.Fuel_never_goes_below_0
                    Passed: TorchTests.A_burnt_out_torch_is_dark
                    ```
                    """,
                ExpectedOutput = "Passed: TorchTests.A_new_torch_is_lit\nPassed: TorchTests.Burning_uses_fuel\nPassed: TorchTests.Fuel_never_goes_below_0\nPassed: TorchTests.A_burnt_out_torch_is_dark",
                MustContain = ["class Torch(int ", "using Xunit;", "[Fact]", "Assert.Equal(", ".Burn(25)"],
                Hint = "Burn is Fuel = Math.Max(0, Fuel - turns);. Assert.Equal works with true and false too: Assert.Equal(true, torch.IsLit);.",
                Solution = """
                    using Xunit;

                    class Torch(int fuel)
                    {
                        public int Fuel { get; private set; } = fuel;
                        public bool IsLit => Fuel > 0;

                        public void Burn(int turns) => Fuel = Math.Max(0, Fuel - turns);
                    }

                    public class TorchTests
                    {
                        [Fact]
                        public void A_new_torch_is_lit()
                        {
                            Torch torch = new Torch(10);
                            Assert.Equal(true, torch.IsLit);
                        }

                        [Fact]
                        public void Burning_uses_fuel()
                        {
                            Torch torch = new Torch(10);
                            torch.Burn(3);
                            Assert.Equal(7, torch.Fuel);
                        }

                        [Fact]
                        public void Fuel_never_goes_below_0()
                        {
                            Torch torch = new Torch(10);
                            torch.Burn(25);
                            Assert.Equal(0, torch.Fuel);
                        }

                        [Fact]
                        public void A_burnt_out_torch_is_dark()
                        {
                            Torch torch = new Torch(10);
                            torch.Burn(10);
                            Assert.Equal(false, torch.IsLit);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.4.2.d1",
                Prompt = """
                    This won't build: **CS5001**, Program does not contain a static 'Main' method suitable for an entry point. The file is meant to be only tests, but the runner can't find a single one. Fix it, so the report says:

                    ```text
                    Passed: DamageTests.Armour_reduces_damage
                    ```
                    """,
                BrokenCode = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        public void Armour_reduces_damage()
                        {
                            Assert.Equal(7, Damage.Hit(10, 3));
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DamageTests.Armour_reduces_damage",
                Hint = "Without top-level statements, Sharpen only adds an empty Main when it finds a test. What marks a method as a test?",
                Solution = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Fact]
                        public void Armour_reduces_damage()
                        {
                            Assert.Equal(7, Damage.Hit(10, 3));
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.4.2.d2",
                Prompt = """
                    This won't build: **CS0246**, the type or namespace name 'Fact' could not be found (twice: once more for 'FactAttribute'), and **CS0103**, the name 'Assert' does not exist in the current context. Fix it, so the report says:

                    ```text
                    Passed: GoldTests.Shares_are_equal
                    ```
                    """,
                BrokenCode = """
                    static class Gold
                    {
                        public static int Share(int haul, int people) => haul / people;
                    }

                    public class GoldTests
                    {
                        [Fact]
                        public void Shares_are_equal()
                        {
                            Assert.Equal(4, Gold.Share(12, 3));
                        }
                    }
                    """,
                ExpectedOutput = "Passed: GoldTests.Shares_are_equal",
                Hint = "Fact and Assert live in xUnit's namespace. What brings a namespace's names into a file (lesson 1.18.5)?",
                Solution = """
                    using Xunit;

                    static class Gold
                    {
                        public static int Share(int haul, int people) => haul / people;
                    }

                    public class GoldTests
                    {
                        [Fact]
                        public void Shares_are_equal()
                        {
                            Assert.Equal(4, Gold.Share(12, 3));
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does [Fact] do?",
                null,
                ["It marks a method as a test, so the test runner finds and runs it", "It checks that two values are equal", "It makes a method run when the program starts", "It stops the method if it fails"],
                0,
                "[Fact] is an attribute: a label. The runner looks for methods that have it, and runs each one as a test."),
            new QuizQuestion(
                "In Assert.Equal(7, Damage.Hit(10, 3)), which value is the expected one?",
                null,
                ["7, the first one", "Damage.Hit(10, 3), the second one", "Whichever is bigger", "Neither: Equal doesn't care"],
                0,
                "Expected first, then actual. The order doesn't change whether it passes, but it decides what the failure message says."),
            new QuizQuestion(
                "What is a test runner?",
                null,
                ["The tool that finds a program's tests, runs each one and reports which passed and which failed", "A test that runs very quickly", "The person who writes the tests", "A method marked [Fact]"],
                0,
                "In Sharpen, Run tests is one. It does what your runner in lesson 4.4.1 did, for every test it finds."),
            new QuizQuestion(
                "What happens when an assert fails in the middle of a test?",
                null,
                ["It throws, so the rest of that test doesn't run, and the runner reports it and goes on to the next test", "The rest of the test runs, then it's reported", "Every test after it is cancelled", "The program crashes"],
                0,
                "A failed assert throws an exception. It ends that test only: the runner catches it, reports Failed, and runs the next."),
            new QuizQuestion(
                "This file has only classes and tests, with no top-level statements. What happens?",
                null,
                ["Sharpen gives it an empty Main, and Run tests runs the tests", "It won't build: every program needs top-level statements", "Run prints the report", "Only the first test runs"],
                0,
                "A file of only tests is like a test project. Sharpen adds an empty Main so it builds, and the tests are what you run."),
        ],
        RecapCards =
        [
            new RecapCard("4.4.2.c1", "What does an xUnit test look like?", "A public void method with no parameters, marked [Fact], in a public test class, with using Xunit; at the top. Inside, an assert such as Assert.Equal(7, Damage.Hit(10, 3))."),
            new RecapCard("4.4.2.c2", "Which order does Assert.Equal take?", "Expected first, then actual: Assert.Equal(7, Damage.Hit(10, 3)). Swapped, a failure's message points the wrong way."),
            new RecapCard("4.4.2.c3", "How do you run tests in Sharpen?", "On a phone, tap the file's name at the top of the editor and choose Run tests. On a PC, click Test or press Ctrl+Shift+T. In a lesson, Check runs them."),
            new RecapCard("4.4.2.c4", "What does a failed Assert.Equal report?", "The test as Failed, then Assert.Equal() failed, with Expected: the value you wrote and Actual: what the code gave."),
        ],
    };

    private static LessonContent ArrangeActAssert() => new()
    {
        LessonId = "4.4.3",
        Concept = """
            Most tests need more than one line: a hero to hit, a bag to fill, a purse with gold in it. Written any old way, a long test is hard to read, and when it fails it's hard to tell what it was testing. Almost every test in the world has the same three parts, in the same order.

            **Arrange, act, assert** are the three parts of a test: set up what it needs, do the one thing being tested, then check the result.

            **Why you'd want it.** You can read any test at a glance: the first lines are the situation, the middle line is what's being tested, and the last lines are what should now be true. When a test fails, the act tells you which piece of code to look at.

            Think of an experiment at school. You set up the equipment, you do one thing, such as heating the water, and then you measure. Heat it and stir it and add salt all at once, and the thermometer can't tell you which one made the difference.

            **The smallest program:**

            ```
            using Xunit;

            class Hero(int maxHealth)
            {
                public int Health { get; private set; } = maxHealth;

                public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
            }

            public class HeroTests
            {
                [Fact]
                public void A_hit_lowers_health()
                {
                    Hero hero = new Hero(50);

                    hero.TakeHit(12);

                    Assert.Equal(38, hero.Health);
                }
            }
            ```

            ```text
            Passed: HeroTests.A_hit_lowers_health
            ```

            **Piece by piece:**

            - Arrange: `Hero hero = new Hero(50);` makes exactly what the test needs, with its values written in plainly, so a reader can see the starting point.
            - Act: `hero.TakeHit(12);` is the one call the test is about. The test's name says so: a hit.
            - Assert: `Assert.Equal(38, hero.Health);` checks what should now be true. 50 take away 12 is 38, worked out by hand.
            - A blank line between the parts makes the shape show at a glance. Some teams write the comments `// Arrange`, `// Act` and `// Assert` above them instead. Either is fine: pick one and keep to it.

            **When the act gives back an answer:** keep it in a variable, and assert on that:

            ```
            Bag bag = new Bag(1);
            bag.Add("rope");

            bool added = bag.Add("torch");

            Assert.Equal(false, added);
            Assert.Equal(1, bag.Count);
            ```

            Here the first Add is part of the arrange: it fills the bag, so the test can check what a full bag does. The act is the second Add. And there are two asserts, which is fine, because both check one outcome of one act: the torch wasn't added, and the bag still holds one thing.

            **The rules:**

            1. Arrange: make everything the test needs, inside the test, with plain values.
            2. Act: one call, the thing the test's name is about.
            3. Assert: check what should now be true, with values worked out by hand.
            4. Keep the parts in that order, with a blank line or a comment between them.
            5. No if and no loops. A test runs straight down, so it can never take a wrong turn and skip its own assert.

            **Common mistakes:**

            - Two acts in one test: hit, then heal, then assert. If it fails, which one broke? Make it two tests.
            - Asserting before acting, so the test checks the starting values and never the act.
            - Working out the expected value in the test with a loop or a formula. Write the number.
            - One hero shared by several tests, made outside them. Each test arranges its own; lesson 4.4.8 shows how to share setup safely.
            """,
        UnderTheHood = """
            **Given, when, then.** The same three parts go by other names: given a hero with 50 health, when a wolf bites for 12, then she has 38. Some teams name their tests that way, and some test tools are built around those three words. It's the same shape.

            **Why one act.** A test answers one question. With two acts, a failure could come from either, and the test's name can only describe one of them. Two small tests cost a few more lines, and save you a debugging session.

            **Arranging can be long.** Setting up a shop with its stock, a hero with a full bag and a quest half done can take ten lines, and that's fine. When many tests in a class arrange the same things, lesson 4.4.8 moves those lines to one place. When arranging is painful in every test, that's often a sign the class does too much, or reaches out for things it should be handed, which unit 4.5 is about.

            **Straight lines.** A test with no ifs or loops can be read in one pass. When the same test is wanted for many values, a loop is tempting, but lesson 4.4.6 has a better way: one test method, run once for each set of values, each reported on its own.
            """,
        Examples =
        [
            new WorkedExample(
                "A hit, and a heal",
                """
                using Xunit;

                class Hero(int maxHealth)
                {
                    public int MaxHealth { get; } = maxHealth;
                    public int Health { get; private set; } = maxHealth;

                    public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                    public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                }

                public class HeroTests
                {
                    [Fact]
                    public void A_hit_lowers_health()
                    {
                        Hero hero = new Hero(50);

                        hero.TakeHit(12);

                        Assert.Equal(38, hero.Health);
                    }

                    [Fact]
                    public void Healing_restores_health()
                    {
                        Hero hero = new Hero(60);
                        hero.TakeHit(30);

                        hero.Heal(10);

                        Assert.Equal(40, hero.Health);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: HeroTests.A_hit_lowers_health
                Passed: HeroTests.Healing_restores_health
                ```

                The second test calls TakeHit too, but in its arrange: a hero at full health can't show healing, so the test hurts her first. Its act is the Heal, the one call its name is about, and the assert checks the result: 60 − 30 + 10 is 40.

                Each test makes its own hero. The first test's hit has nothing to do with the second test's hero.

                **Try this:** break Heal by changing `+` to `-`. Only Healing_restores_health fails, and its name tells you where to look.
                """),
            new WorkedExample(
                "A full bag",
                """
                using Xunit;

                class Bag(int capacity)
                {
                    private readonly List<string> _items = [];

                    public int Count => _items.Count;

                    public bool Add(string item)
                    {
                        if (_items.Count >= capacity)
                        {
                            return false;
                        }

                        _items.Add(item);
                        return true;
                    }
                }

                public class BagTests
                {
                    [Fact]
                    public void Adding_to_a_bag_with_room_puts_the_item_in()
                    {
                        Bag bag = new Bag(2);

                        bool added = bag.Add("rope");

                        Assert.Equal(true, added);
                        Assert.Equal(1, bag.Count);
                    }

                    [Fact]
                    public void A_full_bag_refuses_more()
                    {
                        Bag bag = new Bag(1);
                        bag.Add("rope");

                        bool added = bag.Add("torch");

                        Assert.Equal(false, added);
                        Assert.Equal(1, bag.Count);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: BagTests.Adding_to_a_bag_with_room_puts_the_item_in
                Passed: BagTests.A_full_bag_refuses_more
                ```

                Add gives back whether it worked, so each act keeps the answer in `added`, and the asserts check it.

                Two asserts in one test is fine when they describe one outcome. A refused torch should come back false and leave the bag as it was; checking only one of those could miss a bug, such as an Add that says false but puts the item in anyway.

                **Try this:** change `>=` to `>` in Add. A_full_bag_refuses_more fails on its first assert, with `Expected: False` and `Actual: True`.
                """),
            new WorkedExample(
                "The parts, labelled",
                """
                using Xunit;

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public void Spend(int amount) => Gold -= amount;

                    public void Earn(int amount) => Gold += amount;
                }

                public class PurseTests
                {
                    [Fact]
                    public void Spending_takes_gold()
                    {
                        // Arrange
                        Purse purse = new Purse(30);

                        // Act
                        purse.Spend(12);

                        // Assert
                        Assert.Equal(18, purse.Gold);
                    }

                    [Fact]
                    public void Earning_adds_gold()
                    {
                        // Arrange
                        Purse purse = new Purse(5);

                        // Act
                        purse.Earn(7);

                        // Assert
                        Assert.Equal(12, purse.Gold);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: PurseTests.Spending_takes_gold
                Passed: PurseTests.Earning_adds_gold
                ```

                The same shape, with comments instead of just blank lines. They're handy while the habit is new, and some teams keep them for good. Either way, the order never changes: arrange, act, assert.

                **Try this:** move `Assert.Equal(18, purse.Gold);` above the Spend, and change 18 to 30. It still passes, but it no longer tests spending at all: it only checks the purse it just made.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                [Fact]
                public void Selling_pays_half_the_price()
                {
                    Shop shop = new Shop(100);
                    shop.Stock("sword", 40);

                    int paid = shop.BuyFromPlayer("sword");

                    Assert.Equal(20, paid);
                }
                """,
                "Which line is the act?",
                ["int paid = shop.BuyFromPlayer(\"sword\");", "Shop shop = new Shop(100);", "shop.Stock(\"sword\", 40);", "Assert.Equal(20, paid);"],
                0,
                "The act is the call the test is about: the shop buying from the player. Making the shop and stocking it are the arrange."),
            new PredictQuestion(
                """
                using Xunit;

                class Hero(int maxHealth)
                {
                    public int Health { get; private set; } = maxHealth;

                    public void TakeHit(int damage)
                    {
                    }
                }

                public class HeroTests
                {
                    [Fact]
                    public void A_hit_lowers_health()
                    {
                        Hero hero = new Hero(50);
                        Assert.Equal(50, hero.Health);
                        hero.TakeHit(12);
                    }
                }
                """,
                "TakeHit has a bug: it does nothing. What does the report say?",
                ["Passed: HeroTests.A_hit_lowers_health", "Failed: HeroTests.A_hit_lowers_health", "Failed, with Expected: 38", "Nothing: it won't build"],
                0,
                "The assert runs before the act, so it only checks the new hero's 50. The hit comes after, and nothing checks it."),
            new PredictQuestion(
                """
                Hero hero = new Hero(50);

                hero.TakeHit(12);
                hero.Heal(5);

                Assert.Equal(43, hero.Health);
                """,
                "This test fails with Actual: 50. Which method has the bug?",
                ["It could be either: the test does two things, so it can't say", "TakeHit", "Heal", "Assert.Equal"],
                0,
                "A TakeHit that did nothing, or a Heal that always filled her up, would both end on 50. Two tests, one act each, would say which."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.4.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Three labelled parts",
                Prompt = """
                    Write a class `Hero` with a primary constructor taking the most health, a `Health` property only the class can set, starting full, and `public void TakeHit(int damage)`, which takes the damage off but never goes below 0. Then `HeroTests`, with one test, `A_hit_lowers_health`: arrange a hero with 50, act with a hit of 12, and assert her health is 38. Put the comments `// Arrange`, `// Act` and `// Assert` above the parts:

                    ```text
                    Passed: HeroTests.A_hit_lowers_health
                    ```
                    """,
                ExpectedOutput = "Passed: HeroTests.A_hit_lowers_health",
                MustContain = ["// Arrange", "// Act", "// Assert", ".TakeHit(12)", "Assert.Equal(38,"],
                Hint = "Three short sections: Hero hero = new Hero(50);, then hero.TakeHit(12);, then Assert.Equal(38, hero.Health);.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            // Arrange
                            Hero hero = new Hero(50);

                            // Act
                            hero.TakeHit(12);

                            // Assert
                            Assert.Equal(38, hero.Health);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Test the heal",
                Prompt = """
                    Add a test, `Healing_restores_health`. Arrange a hero with 60 who has taken a hit of 30; act by healing 10; assert her health is 40:

                    ```text
                    Passed: HeroTests.A_hit_lowers_health
                    Passed: HeroTests.Healing_restores_health
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(12);

                            Assert.Equal(38, hero.Health);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.A_hit_lowers_health\nPassed: HeroTests.Healing_restores_health",
                MustContain = [".TakeHit(30)", ".Heal(10)", "Assert.Equal(40,"],
                Hint = "The hit is part of the arrange, so it goes with new Hero(60), before the blank line. The Heal is the act.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(12);

                            Assert.Equal(38, hero.Health);
                        }

                        [Fact]
                        public void Healing_restores_health()
                        {
                            Hero hero = new Hero(60);
                            hero.TakeHit(30);

                            hero.Heal(10);

                            Assert.Equal(40, hero.Health);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.3.e3",
                Tier = ExerciseTier.Core,
                Title = "The purse",
                Prompt = """
                    Write a class `Purse` with a primary constructor taking the starting gold, a `Gold` property only the class can set, and methods `Spend(int amount)` and `Earn(int amount)`. Then `PurseTests`, with two tests in arrange, act, assert shape: `Spending_takes_gold` (30 gold, spend 12, 18 left) and `Earning_adds_gold` (5 gold, earn 7, 12 in all):

                    ```text
                    Passed: PurseTests.Spending_takes_gold
                    Passed: PurseTests.Earning_adds_gold
                    ```
                    """,
                ExpectedOutput = "Passed: PurseTests.Spending_takes_gold\nPassed: PurseTests.Earning_adds_gold",
                MustContain = ["class Purse(int ", ".Spend(12)", ".Earn(7)", "Assert.Equal("],
                Hint = "Spend is Gold -= amount; and Earn is Gold += amount;. Each test makes its own purse.",
                Solution = """
                    using Xunit;

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Spend(int amount) => Gold -= amount;

                        public void Earn(int amount) => Gold += amount;
                    }

                    public class PurseTests
                    {
                        [Fact]
                        public void Spending_takes_gold()
                        {
                            Purse purse = new Purse(30);

                            purse.Spend(12);

                            Assert.Equal(18, purse.Gold);
                        }

                        [Fact]
                        public void Earning_adds_gold()
                        {
                            Purse purse = new Purse(5);

                            purse.Earn(7);

                            Assert.Equal(12, purse.Gold);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.3.e4",
                Tier = ExerciseTier.Core,
                Title = "One act each",
                Prompt = """
                    Hit_and_heal does two things, so if it ever fails, it can't say which one broke. Split it into two tests with one act each: `A_hit_lowers_health` (a hero with 50 takes 20, and has 30) and `Healing_restores_health` (a hero with 50 who took 20 heals 5, and has 35). Each arranges its own hero:

                    ```text
                    Passed: HeroTests.A_hit_lowers_health
                    Passed: HeroTests.Healing_restores_health
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void Hit_and_heal()
                        {
                            Hero hero = new Hero(50);
                            hero.TakeHit(20);
                            Assert.Equal(30, hero.Health);
                            hero.Heal(5);
                            Assert.Equal(35, hero.Health);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.A_hit_lowers_health\nPassed: HeroTests.Healing_restores_health",
                MustNotContain = ["Hit_and_heal"],
                Hint = "The second test still needs the hit, but as part of its arrange: new Hero(50) and TakeHit(20), a blank line, then Heal(5) as the act.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(20);

                            Assert.Equal(30, hero.Health);
                        }

                        [Fact]
                        public void Healing_restores_health()
                        {
                            Hero hero = new Hero(50);
                            hero.TakeHit(20);

                            hero.Heal(5);

                            Assert.Equal(35, hero.Health);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the bag",
                Prompt = """
                    Without looking back, write a class `Bag` with a primary constructor taking its capacity, a `Count` property, and `public bool Add(string item)`, which gives back false and adds nothing when the bag is full. Then `BagTests`, each test keeping what Add gives back in a variable, `added`:

                    - `Adding_to_a_bag_with_room_puts_the_item_in`: a bag of 2 adds a rope. added is true, and the count is 1.
                    - `A_full_bag_refuses_more`: a bag of 1 that already holds a rope adds a torch. added is false, and the count is still 1.

                    ```text
                    Passed: BagTests.Adding_to_a_bag_with_room_puts_the_item_in
                    Passed: BagTests.A_full_bag_refuses_more
                    ```
                    """,
                ExpectedOutput = "Passed: BagTests.Adding_to_a_bag_with_room_puts_the_item_in\nPassed: BagTests.A_full_bag_refuses_more",
                MustContain = ["class Bag(int ", "bool added = ", "Assert.Equal(false, added)"],
                Hint = "Bag keeps a private List<string>. In the second test, the first Add is the arrange; the act is the one whose answer goes in added.",
                Solution = """
                    using Xunit;

                    class Bag(int capacity)
                    {
                        private readonly List<string> _items = [];

                        public int Count => _items.Count;

                        public bool Add(string item)
                        {
                            if (_items.Count >= capacity)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }
                    }

                    public class BagTests
                    {
                        [Fact]
                        public void Adding_to_a_bag_with_room_puts_the_item_in()
                        {
                            Bag bag = new Bag(2);

                            bool added = bag.Add("rope");

                            Assert.Equal(true, added);
                            Assert.Equal(1, bag.Count);
                        }

                        [Fact]
                        public void A_full_bag_refuses_more()
                        {
                            Bag bag = new Bag(1);
                            bag.Add("rope");

                            bool added = bag.Add("torch");

                            Assert.Equal(false, added);
                            Assert.Equal(1, bag.Count);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A quest's steps",
                Prompt = """
                    Write a class `Quest` with a primary constructor taking its number of steps, a `Step` property only the class can set (starting at 0), a property `Done` that's true when Step has reached the number of steps, and `public void Advance()`, which moves one step on unless the quest is done. Then `QuestTests`:

                    - `Advancing_moves_one_step`: a quest of 3 advances once, and Step is 1.
                    - `The_last_step_finishes_the_quest`: a quest of 2 that has advanced once advances again, and Done is true.
                    - `A_finished_quest_stays_on_its_last_step`: a quest of 1 that's done advances again, and Step is still 1.

                    ```text
                    Passed: QuestTests.Advancing_moves_one_step
                    Passed: QuestTests.The_last_step_finishes_the_quest
                    Passed: QuestTests.A_finished_quest_stays_on_its_last_step
                    ```
                    """,
                ExpectedOutput = "Passed: QuestTests.Advancing_moves_one_step\nPassed: QuestTests.The_last_step_finishes_the_quest\nPassed: QuestTests.A_finished_quest_stays_on_its_last_step",
                MustContain = ["class Quest(int ", "public void Advance()", "Assert.Equal(true, "],
                Hint = "Done is Step == steps. In the last two tests, the earlier Advance calls are the arrange: they put the quest where the test needs it.",
                Solution = """
                    using Xunit;

                    class Quest(int steps)
                    {
                        public int Step { get; private set; }
                        public bool Done => Step == steps;

                        public void Advance()
                        {
                            if (!Done)
                            {
                                Step++;
                            }
                        }
                    }

                    public class QuestTests
                    {
                        [Fact]
                        public void Advancing_moves_one_step()
                        {
                            Quest quest = new Quest(3);

                            quest.Advance();

                            Assert.Equal(1, quest.Step);
                        }

                        [Fact]
                        public void The_last_step_finishes_the_quest()
                        {
                            Quest quest = new Quest(2);
                            quest.Advance();

                            quest.Advance();

                            Assert.Equal(true, quest.Done);
                        }

                        [Fact]
                        public void A_finished_quest_stays_on_its_last_step()
                        {
                            Quest quest = new Quest(1);
                            quest.Advance();

                            quest.Advance();

                            Assert.Equal(1, quest.Step);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Assert after the act",
                Prompt = """
                    This test passes, but its assert comes before its act, so it only checks a brand-new hero. Rewrite it as arrange, act, assert: a hero with 10 takes a hit of 15, and her health should be 0. Run it, see it fail, and then fix TakeHit so health never goes below 0:

                    ```text
                    Passed: HeroTests.A_hit_never_takes_health_below_0
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health -= damage;
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_hit_never_takes_health_below_0()
                        {
                            Hero hero = new Hero(10);
                            Assert.Equal(10, hero.Health);
                            hero.TakeHit(15);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.A_hit_never_takes_health_below_0",
                MustContain = ["Assert.Equal(0, hero.Health);", "Math.Max"],
                MustNotContain = ["Assert.Equal(10, hero.Health);"],
                Hint = "With the assert after the hit, the failure says Actual: -5. TakeHit needs Health = Math.Max(0, Health - damage).",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_hit_never_takes_health_below_0()
                        {
                            Hero hero = new Hero(10);

                            hero.TakeHit(15);

                            Assert.Equal(0, hero.Health);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's rooms",
                Prompt = """
                    Write a class `Inn` with a primary constructor taking its number of rooms and a private list of guests, with:

                    - `public int FreeRooms`: the rooms minus the guests.
                    - `public bool Book(string guest)`: false when there's no free room, otherwise adds the guest and gives back true.
                    - `public void Leave(string guest)` and `public bool IsStaying(string guest)`.

                    Then `InnTests`, every test in arrange, act, assert shape:

                    - `Booking_takes_a_room`: an inn of 3 books Ayla. The booking gives back true, and 2 rooms are free.
                    - `A_full_inn_turns_guests_away`: an inn of 1 with Ayla staying books Bram. It gives back false, and Bram isn't staying.
                    - `Leaving_frees_the_room`: an inn of 1 with Ayla staying; Ayla leaves, and 1 room is free.

                    ```text
                    Passed: InnTests.Booking_takes_a_room
                    Passed: InnTests.A_full_inn_turns_guests_away
                    Passed: InnTests.Leaving_frees_the_room
                    ```
                    """,
                ExpectedOutput = "Passed: InnTests.Booking_takes_a_room\nPassed: InnTests.A_full_inn_turns_guests_away\nPassed: InnTests.Leaving_frees_the_room",
                MustContain = ["class Inn(int ", "public bool Book(string guest)", "public bool IsStaying(string guest)", "Assert.Equal("],
                Hint = "FreeRooms is rooms - _guests.Count. In the last two tests, booking Ayla is the arrange: it puts someone in the room before the act.",
                Solution = """
                    using Xunit;

                    class Inn(int rooms)
                    {
                        private readonly List<string> _guests = [];

                        public int FreeRooms => rooms - _guests.Count;

                        public bool Book(string guest)
                        {
                            if (FreeRooms == 0)
                            {
                                return false;
                            }

                            _guests.Add(guest);
                            return true;
                        }

                        public void Leave(string guest) => _guests.Remove(guest);

                        public bool IsStaying(string guest) => _guests.Contains(guest);
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void Booking_takes_a_room()
                        {
                            Inn inn = new Inn(3);

                            bool booked = inn.Book("Ayla");

                            Assert.Equal(true, booked);
                            Assert.Equal(2, inn.FreeRooms);
                        }

                        [Fact]
                        public void A_full_inn_turns_guests_away()
                        {
                            Inn inn = new Inn(1);
                            inn.Book("Ayla");

                            bool booked = inn.Book("Bram");

                            Assert.Equal(false, booked);
                            Assert.Equal(false, inn.IsStaying("Bram"));
                        }

                        [Fact]
                        public void Leaving_frees_the_room()
                        {
                            Inn inn = new Inn(1);
                            inn.Book("Ayla");

                            inn.Leave("Ayla");

                            Assert.Equal(1, inn.FreeRooms);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.4.3.d1",
                Prompt = """
                    The test fails:

                    ```text
                    Failed: HeroTests.A_hit_lowers_health
                        Assert.Equal() failed
                        Expected: 38
                        Actual:   50
                    ```

                    TakeHit works: the test asserts on the wrong thing. Fix the test so it reports `Passed: HeroTests.A_hit_lowers_health`.
                    """,
                BrokenCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            Hero hero = new Hero(50);
                            int before = hero.Health;

                            hero.TakeHit(12);

                            Assert.Equal(38, before);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.A_hit_lowers_health",
                Hint = "before was read in the arrange, so it holds the health before the hit. The assert should look at the hero after the act.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(12);

                            Assert.Equal(38, hero.Health);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What are the three parts of a test, in order?",
                null,
                ["Arrange, act, assert: set up, do the one thing, check the result", "Act, arrange, assert", "Assert, act, arrange", "Arrange, assert, act"],
                0,
                "First make what the test needs, then do the one thing it's about, then check what should now be true."),
            new QuizQuestion(
                "Which part holds the one call the test is about?",
                null,
                ["The act", "The arrange", "The assert", "All three equally"],
                0,
                "The act is the call the test's name describes. Calls that only set things up belong to the arrange."),
            new QuizQuestion(
                "Why shouldn't a test have an if or a loop?",
                null,
                ["A test that branches can take a wrong turn and skip its own assert, and it's harder to read", "C# doesn't allow them in tests", "They make the test run twice", "The runner can't find tests with loops"],
                0,
                "Straight-line tests can be read in one pass, and every line always runs. For many values, lesson 4.4.6 has a better way."),
            new QuizQuestion(
                "A test hits a hero, heals her, then asserts her health. What's the problem?",
                null,
                ["It has two acts, so a failure can't say whether the hit or the heal is wrong", "It should assert twice", "Tests can't call two methods", "Nothing"],
                0,
                "One act per test. Make two tests, each with its own hero, and the one that fails names the bug."),
            new QuizQuestion(
                "In a test of a full bag, `bag.Add(\"rope\");` fills the bag before `bool added = bag.Add(\"torch\");`. Which part is the first Add?",
                null,
                ["The arrange: it sets up the full bag the test needs", "The act", "The assert", "A second act, which isn't allowed"],
                0,
                "Calls that put things where the test needs them are arrange, even when they're the same method as the act."),
        ],
        RecapCards =
        [
            new RecapCard("4.4.3.c1", "What are arrange, act, assert?", "The three parts of a test: set up what it needs, do the one thing being tested, then check the result."),
            new RecapCard("4.4.3.c2", "How many acts should a test have?", "One: the call its name describes. Two acts mean a failure can't say which one broke."),
            new RecapCard("4.4.3.c3", "When are several asserts in one test fine?", "When they check one outcome of the one act, such as a refused item coming back false and the bag's count staying the same."),
            new RecapCard("4.4.3.c4", "Why no ifs or loops in a test?", "A test should run straight down, so it's read in one pass and can never skip its own assert."),
        ],
    };

    private static LessonContent MoreWaysToAssert() => new()
    {
        LessonId = "4.4.4",
        Concept = """
            Assert.Equal can check almost anything: `Assert.Equal(true, torch.IsLit)` works. But when a test fails, its message is all you have before you open the code, and a message is only as good as the assert that wrote it. So Assert has a method for each kind of check, and each one's failure says exactly what was wrong.

            Here are two ways to check that a rope is in the bag:

            ```
            Assert.True(bag.Items.Contains("rope"));
            Assert.Contains("rope", bag.Items);
            ```

            When the rope is missing, the first says only:

            ```text
            Assert.True() failed: it was false.
            ```

            The second says what it looked for, and what was there instead:

            ```text
            Assert.Contains() failed
            Looked for: "rope"
            In:         ["torch", "map"]
            ```

            **Why you'd want it.** The second message is half the diagnosis already: the rope isn't there, and a torch and a map are. With the first, you start debugging from nothing.

            Think of a doctor's thermometer. "You feel warm" and "38.9 degrees" are both true, but only one tells the doctor what to do next.

            **Yes or no:** `Assert.True(torch.IsLit)` and `Assert.False(torch.IsLit)` read better than comparing with true or false. `Assert.NotEqual(0, gold)` passes when the two values differ.

            **Text:** `Assert.Equal("Ayla", hero.Name)` compares exactly, so every capital and space counts. For part of a line:

            - `Assert.Contains("wolf", line)` passes when "wolf" appears anywhere in line, and `Assert.DoesNotContain("goblin", line)` when it doesn't.
            - `Assert.StartsWith("You", line)` and `Assert.EndsWith("damage.", line)` check the ends.

            The text you're looking for comes first, and the text you look in second. These compare exactly too: "Wolf" isn't found in "a wolf".

            **Collections:**

            - `Assert.Contains("rope", bag.Items)` and `Assert.DoesNotContain("rope", bag.Items)`: one item, in or not.
            - `Assert.Empty(bag.Items)` and `Assert.NotEmpty(bag.Items)`.
            - `string item = Assert.Single(bag.Items);` passes when there's exactly one item, and gives it back, so you can check it next.
            - A whole collection, with Equal. It compares item by item, in order:

            ```
            string[] expected = ["rope", "torch"];
            Assert.Equal(expected, bag.Items);
            ```

            **Null:** `Assert.Null(bag.Find("lute"))` and `Assert.NotNull(bag.Find("rope"))`.

            **Ranges:** `Assert.InRange(healed, 40, 60)` passes when healed is from 40 to 60, both included. The value comes first, then the lowest and highest allowed. It's for rules like "a potion heals 20 to 30 percent".

            **Doubles:** floating-point sums are rarely exact (lesson 1.10.6): 0.1 + 0.2 is 0.30000000000000004. So `Assert.Equal(0.3, chance)` fails on it, but `Assert.Equal(0.3, chance, 2)` rounds both to 2 decimal places before comparing, and passes.

            **The rules:**

            1. Pick the assert whose failure would say the most.
            2. What you expect or look for comes first, the actual value second. InRange is the odd one out: the value, then the limits.
            3. Compare doubles to a number of decimal places, never exactly.
            4. Text is compared exactly, capitals and spaces included.

            **Common mistakes:**

            - `Assert.True(health == 38)`. It fails with "it was false", and you can't see the health. Use Equal.
            - `Assert.Equal(true, torch.IsLit)`. It works, but True says it better.
            - Exact Equal on doubles.
            - InRange with the value last: `Assert.InRange(40, 60, healed)` asks whether 40 is between 60 and healed.
            - Contains the wrong way round: `Assert.Contains(line, "wolf")` looks for the whole line inside "wolf".
            """,
        UnderTheHood = """
            **Every assert is an if and a throw.** Each method checks one thing and, when it isn't true, throws the same kind of exception as Equal, with a message written for that check. There's nothing more to it. You could write any of them yourself, as you wrote Check in lesson 4.3.9.

            **What Equal compares.** For numbers and text, the values. For records, every property, because records have value equality (lesson 2.12.4). For an object of an ordinary class, Equal asks whether they're the same object (lesson 2.15.1), so two heroes with the same name and health aren't equal: compare their properties instead. For collections, Equal goes item by item, so a list and an array holding the same items in the same order are equal.

            **Decimal places.** `Assert.Equal(0.3, chance, 2)` rounds both numbers to 2 places with Math.Round (lesson 1.10.8), then compares the results. Choose the places from the rule: a chance shown as a whole percentage needs 2.

            **Failures show what's there.** Contains, Empty and Single print the items they found, up to the first 10. Often that list is the clue: the item is there with a capital letter, or it was never packed at all.
            """,
        Examples =
        [
            new WorkedExample(
                "Yes, no, and text",
                """
                using Xunit;

                class Torch(int fuel)
                {
                    public int Fuel { get; private set; } = fuel;
                    public bool IsLit => Fuel > 0;

                    public void Burn(int turns) => Fuel = Math.Max(0, Fuel - turns);

                    public string Describe() => IsLit ? $"The torch burns. {Fuel} turns left." : "The torch is out.";
                }

                public class TorchTests
                {
                    [Fact]
                    public void A_new_torch_is_lit()
                    {
                        Torch torch = new Torch(10);

                        Assert.True(torch.IsLit);
                    }

                    [Fact]
                    public void A_burnt_out_torch_is_dark()
                    {
                        Torch torch = new Torch(3);

                        torch.Burn(5);

                        Assert.False(torch.IsLit);
                    }

                    [Fact]
                    public void A_lit_torch_says_how_long_it_has()
                    {
                        Torch torch = new Torch(10);

                        torch.Burn(4);

                        Assert.Contains("6 turns left", torch.Describe());
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: TorchTests.A_new_torch_is_lit
                Passed: TorchTests.A_burnt_out_torch_is_dark
                Passed: TorchTests.A_lit_torch_says_how_long_it_has
                ```

                The first test has no act of its own: making the torch is the thing being tested, so it goes straight from arrange to assert. True and False read like the rule: a new torch is lit; a burnt-out one isn't.

                The third test doesn't check the whole sentence, only the part the rule is about. If someone rewords "The torch burns." one day, it still passes, as it should.

                **Try this:** change `Fuel > 0` to `Fuel > 1`. All three tests still pass. Which fuel would catch the mistake? A torch with exactly 1 left should still be lit: that's the edge none of these tests is on.
                """),
            new WorkedExample(
                "Collections and null",
                """
                using Xunit;

                class Bag
                {
                    private readonly List<string> _items = [];

                    public IReadOnlyList<string> Items => _items;

                    public void Pack(string item) => _items.Add(item);

                    public void Drop(string item) => _items.Remove(item);

                    public string? Find(string name) => _items.FirstOrDefault(item => item == name);
                }

                public class BagTests
                {
                    [Fact]
                    public void A_new_bag_is_empty()
                    {
                        Bag bag = new Bag();

                        Assert.Empty(bag.Items);
                    }

                    [Fact]
                    public void Packing_puts_the_item_in_the_bag()
                    {
                        Bag bag = new Bag();

                        bag.Pack("rope");

                        Assert.Contains("rope", bag.Items);
                    }

                    [Fact]
                    public void Dropping_takes_it_out()
                    {
                        Bag bag = new Bag();
                        bag.Pack("rope");
                        bag.Pack("torch");

                        bag.Drop("rope");

                        string left = Assert.Single(bag.Items);
                        Assert.Equal("torch", left);
                    }

                    [Fact]
                    public void Items_stay_in_the_order_packed()
                    {
                        Bag bag = new Bag();
                        bag.Pack("rope");

                        bag.Pack("torch");

                        string[] expected = ["rope", "torch"];
                        Assert.Equal(expected, bag.Items);
                    }

                    [Fact]
                    public void Finding_a_missing_item_gives_null()
                    {
                        Bag bag = new Bag();
                        bag.Pack("rope");

                        string? found = bag.Find("lute");

                        Assert.Null(found);
                    }
                }
                """,
                """
                All five pass:

                ```text
                Passed: BagTests.A_new_bag_is_empty
                Passed: BagTests.Packing_puts_the_item_in_the_bag
                Passed: BagTests.Dropping_takes_it_out
                Passed: BagTests.Items_stay_in_the_order_packed
                Passed: BagTests.Finding_a_missing_item_gives_null
                ```

                Each assert matches its rule. Single checks that exactly one thing is left and hands it back, so the next line can check it's the torch. Equal with the expected array checks the whole list, in order.

                Find uses FirstOrDefault (lesson 3.8.5), which gives null when nothing matches, and Null checks exactly that.

                **Try this:** in Dropping_takes_it_out, take out the Drop line. Single fails, and its message lists both items: `["rope", "torch"]`.
                """),
            new WorkedExample(
                "Ranges and doubles",
                """
                using Xunit;

                static class Potion
                {
                    public static int HealFor(int maxHealth) => maxHealth / 4;
                }

                static class Crit
                {
                    public static double Chance(double baseChance, double bonus) => baseChance + bonus;
                }

                public class PotionTests
                {
                    [Fact]
                    public void A_potion_heals_20_to_30_percent()
                    {
                        int healed = Potion.HealFor(200);

                        Assert.InRange(healed, 40, 60);
                    }
                }

                public class CritTests
                {
                    [Fact]
                    public void Bonuses_add_up_exactly()
                    {
                        Assert.Equal(0.3, Crit.Chance(0.1, 0.2));
                    }

                    [Fact]
                    public void Bonuses_add_up_to_2_places()
                    {
                        Assert.Equal(0.3, Crit.Chance(0.1, 0.2), 2);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: PotionTests.A_potion_heals_20_to_30_percent
                Failed: CritTests.Bonuses_add_up_exactly
                    Assert.Equal() failed
                    Expected: 0.3
                    Actual:   0.30000000000000004
                Passed: CritTests.Bonuses_add_up_to_2_places
                ```

                The rule for potions is a range, so the test checks a range: 20 to 30 percent of 200 is 40 to 60, and a quarter of 200 is 50. If someone tunes potions to heal 22 percent, the test still passes, as it should.

                The crit tests show why doubles are never compared exactly. 0.1 + 0.2 is a hair over 0.3, and the exact test fails on that hair. Rounded to 2 places, they're the same.

                A file can hold more than one test class. The report names each test by its own class.

                **Try this:** change the potion to heal a third, `maxHealth / 3`. The range test fails, and its message gives the range and the 66 that fell outside it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Xunit;

                public class BagTests
                {
                    [Fact]
                    public void The_bag_holds_3()
                    {
                        List<string> items = ["rope", "torch"];

                        Assert.True(items.Count == 3);
                    }
                }
                """,
                "What does the failure message say under the test's name?",
                ["Assert.True() failed: it was false.", "Expected: 3, Actual: 2", "Looked for: 3", "It passes"],
                0,
                "True only knows it was handed false. It never saw the 3 or the 2. Assert.Equal(3, items.Count) would have shown both."),
            new PredictQuestion(
                """
                using Xunit;

                public class CritTests
                {
                    [Fact]
                    public void Chances_add_up()
                    {
                        Assert.Equal(0.3, 0.1 + 0.2);
                    }
                }
                """,
                "What does the report say?",
                ["Failed: the actual value is 0.30000000000000004", "Passed", "Failed: Expected 0.1", "It won't build"],
                0,
                "0.1 + 0.2 isn't exactly 0.3 in floating point. Equal compares exactly unless it's given a number of decimal places."),
            new PredictQuestion(
                """
                using Xunit;

                public class BagTests
                {
                    [Fact]
                    public void One_thing_is_left()
                    {
                        List<string> items = ["rope", "torch"];

                        string left = Assert.Single(items);

                        Assert.Equal("torch", left);
                    }
                }
                """,
                "What happens?",
                ["Single fails, because there are 2 items, not 1, and Equal never runs", "It passes: the torch is in the list", "Single gives back the first item, so Equal fails", "Single gives back the last item, so it passes"],
                0,
                "Single passes only when there's exactly one item. With two, it throws, and the test ends there."),
            new PredictQuestion(
                """
                Assert.InRange(7, 1, 6);
                """,
                "In a test, does this pass?",
                ["No: 7 is above 6, the highest allowed", "Yes: 7 is the value, and InRange doesn't mind", "Yes: 1 to 6 includes 7", "It won't build"],
                0,
                "The value comes first, then the lowest and highest allowed. 7 is outside 1 to 6."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.4.4.e1",
                Tier = ExerciseTier.Core,
                Title = "True and False",
                Prompt = """
                    Write a class `Torch` with a primary constructor taking its fuel, a `Fuel` property only it can set, `IsLit` (true while the fuel is above 0), and `Burn(int turns)` (never below 0). Then `TorchTests`, using Assert.True and Assert.False:

                    - `A_new_torch_is_lit`: a torch of 10 is lit.
                    - `A_burnt_out_torch_is_dark`: a torch of 3 burns for 5 turns, and isn't lit.

                    ```text
                    Passed: TorchTests.A_new_torch_is_lit
                    Passed: TorchTests.A_burnt_out_torch_is_dark
                    ```
                    """,
                ExpectedOutput = "Passed: TorchTests.A_new_torch_is_lit\nPassed: TorchTests.A_burnt_out_torch_is_dark",
                MustContain = ["Assert.True(", "Assert.False("],
                MustNotContain = ["Assert.Equal(true", "Assert.Equal(false"],
                Hint = "Assert.True(torch.IsLit); and, after the burn, Assert.False(torch.IsLit);.",
                Solution = """
                    using Xunit;

                    class Torch(int fuel)
                    {
                        public int Fuel { get; private set; } = fuel;
                        public bool IsLit => Fuel > 0;

                        public void Burn(int turns) => Fuel = Math.Max(0, Fuel - turns);
                    }

                    public class TorchTests
                    {
                        [Fact]
                        public void A_new_torch_is_lit()
                        {
                            Torch torch = new Torch(10);

                            Assert.True(torch.IsLit);
                        }

                        [Fact]
                        public void A_burnt_out_torch_is_dark()
                        {
                            Torch torch = new Torch(3);

                            torch.Burn(5);

                            Assert.False(torch.IsLit);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Say more when it fails",
                Prompt = """
                    Both tests pass, but if either ever fails, all it will say is "it was false". Change them to the asserts made for the job: Assert.Contains for the rope, and Assert.Empty for the new bag. The report stays the same:

                    ```text
                    Passed: BagTests.A_new_bag_is_empty
                    Passed: BagTests.Packing_puts_the_item_in_the_bag
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Bag
                    {
                        private readonly List<string> _items = [];

                        public IReadOnlyList<string> Items => _items;

                        public void Pack(string item) => _items.Add(item);
                    }

                    public class BagTests
                    {
                        [Fact]
                        public void A_new_bag_is_empty()
                        {
                            Bag bag = new Bag();

                            Assert.True(bag.Items.Count == 0);
                        }

                        [Fact]
                        public void Packing_puts_the_item_in_the_bag()
                        {
                            Bag bag = new Bag();

                            bag.Pack("rope");

                            Assert.True(bag.Items.Contains("rope"));
                        }
                    }
                    """,
                ExpectedOutput = "Passed: BagTests.A_new_bag_is_empty\nPassed: BagTests.Packing_puts_the_item_in_the_bag",
                MustContain = ["Assert.Empty(bag.Items)", "Assert.Contains(\"rope\", bag.Items)"],
                MustNotContain = ["Assert.True("],
                Hint = "What you look for comes first: Assert.Contains(\"rope\", bag.Items);. Empty takes just the collection.",
                Solution = """
                    using Xunit;

                    class Bag
                    {
                        private readonly List<string> _items = [];

                        public IReadOnlyList<string> Items => _items;

                        public void Pack(string item) => _items.Add(item);
                    }

                    public class BagTests
                    {
                        [Fact]
                        public void A_new_bag_is_empty()
                        {
                            Bag bag = new Bag();

                            Assert.Empty(bag.Items);
                        }

                        [Fact]
                        public void Packing_puts_the_item_in_the_bag()
                        {
                            Bag bag = new Bag();

                            bag.Pack("rope");

                            Assert.Contains("rope", bag.Items);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Parts of a line",
                Prompt = """
                    Write a static class `Combat` with `public static string Describe(string foe, int damage)`, which gives back a line such as `You hit the wolf for 12 damage.`. Then `CombatTests`, where each test makes the line for a wolf and 12 damage, and checks one part of it:

                    - `The_line_starts_with_you`: it starts with `You`.
                    - `The_line_names_the_foe`: it contains `wolf`.
                    - `The_line_gives_the_damage`: it contains `12 damage`.

                    ```text
                    Passed: CombatTests.The_line_starts_with_you
                    Passed: CombatTests.The_line_names_the_foe
                    Passed: CombatTests.The_line_gives_the_damage
                    ```
                    """,
                ExpectedOutput = "Passed: CombatTests.The_line_starts_with_you\nPassed: CombatTests.The_line_names_the_foe\nPassed: CombatTests.The_line_gives_the_damage",
                MustContain = ["Assert.StartsWith(\"You\"", "Assert.Contains(\"wolf\"", "Assert.Contains(\"12 damage\""],
                Hint = "The act is string line = Combat.Describe(\"wolf\", 12);. Then, for example, Assert.StartsWith(\"You\", line);.",
                Solution = """
                    using Xunit;

                    static class Combat
                    {
                        public static string Describe(string foe, int damage) => $"You hit the {foe} for {damage} damage.";
                    }

                    public class CombatTests
                    {
                        [Fact]
                        public void The_line_starts_with_you()
                        {
                            string line = Combat.Describe("wolf", 12);

                            Assert.StartsWith("You", line);
                        }

                        [Fact]
                        public void The_line_names_the_foe()
                        {
                            string line = Combat.Describe("wolf", 12);

                            Assert.Contains("wolf", line);
                        }

                        [Fact]
                        public void The_line_gives_the_damage()
                        {
                            string line = Combat.Describe("wolf", 12);

                            Assert.Contains("12 damage", line);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.4.e4",
                Tier = ExerciseTier.Core,
                Title = "In the bag, or not",
                Prompt = """
                    Write a class `Bag` with a private list of items, `public IReadOnlyList<string> Items`, `Pack(string item)` and `Drop(string item)`. Then `BagTests`:

                    - `A_new_bag_is_empty`, with Assert.Empty.
                    - `Packing_puts_the_item_in_the_bag`: pack a rope, and Assert.Contains finds it.
                    - `Dropping_takes_it_out`: with a rope packed, drop it, and Assert.DoesNotContain checks it's gone.

                    ```text
                    Passed: BagTests.A_new_bag_is_empty
                    Passed: BagTests.Packing_puts_the_item_in_the_bag
                    Passed: BagTests.Dropping_takes_it_out
                    ```
                    """,
                ExpectedOutput = "Passed: BagTests.A_new_bag_is_empty\nPassed: BagTests.Packing_puts_the_item_in_the_bag\nPassed: BagTests.Dropping_takes_it_out",
                MustContain = ["public IReadOnlyList<string> Items", "Assert.Empty(", "Assert.Contains(", "Assert.DoesNotContain("],
                Hint = "Items => _items; gives a read-only view of the list (lesson 3.4.3). Drop is _items.Remove(item).",
                Solution = """
                    using Xunit;

                    class Bag
                    {
                        private readonly List<string> _items = [];

                        public IReadOnlyList<string> Items => _items;

                        public void Pack(string item) => _items.Add(item);

                        public void Drop(string item) => _items.Remove(item);
                    }

                    public class BagTests
                    {
                        [Fact]
                        public void A_new_bag_is_empty()
                        {
                            Bag bag = new Bag();

                            Assert.Empty(bag.Items);
                        }

                        [Fact]
                        public void Packing_puts_the_item_in_the_bag()
                        {
                            Bag bag = new Bag();

                            bag.Pack("rope");

                            Assert.Contains("rope", bag.Items);
                        }

                        [Fact]
                        public void Dropping_takes_it_out()
                        {
                            Bag bag = new Bag();
                            bag.Pack("rope");

                            bag.Drop("rope");

                            Assert.DoesNotContain("rope", bag.Items);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: loot",
                Prompt = """
                    Without looking back, write a static class `Loot` with `public static List<string> From(string foe)`: a wolf drops a pelt and a fang, a rat drops a tail, and anything else drops nothing. Then `LootTests`:

                    - `A_wolf_drops_a_pelt`, with Assert.Contains.
                    - `A_rat_drops_only_its_tail`: Assert.Single gives back the one item, and it's a tail.
                    - `A_ghost_drops_nothing`, with Assert.Empty.

                    ```text
                    Passed: LootTests.A_wolf_drops_a_pelt
                    Passed: LootTests.A_rat_drops_only_its_tail
                    Passed: LootTests.A_ghost_drops_nothing
                    ```
                    """,
                ExpectedOutput = "Passed: LootTests.A_wolf_drops_a_pelt\nPassed: LootTests.A_rat_drops_only_its_tail\nPassed: LootTests.A_ghost_drops_nothing",
                MustContain = ["public static List<string> From(string foe)", "Assert.Contains(", "Assert.Single(", "Assert.Empty("],
                Hint = "From can be two ifs, each returning a collection expression such as [\"pelt\", \"fang\"], then return [];. Keep what Single gives back: string item = Assert.Single(loot);.",
                Solution = """
                    using Xunit;

                    static class Loot
                    {
                        public static List<string> From(string foe)
                        {
                            if (foe == "wolf")
                            {
                                return ["pelt", "fang"];
                            }

                            if (foe == "rat")
                            {
                                return ["tail"];
                            }

                            return [];
                        }
                    }

                    public class LootTests
                    {
                        [Fact]
                        public void A_wolf_drops_a_pelt()
                        {
                            List<string> loot = Loot.From("wolf");

                            Assert.Contains("pelt", loot);
                        }

                        [Fact]
                        public void A_rat_drops_only_its_tail()
                        {
                            List<string> loot = Loot.From("rat");

                            string item = Assert.Single(loot);
                            Assert.Equal("tail", item);
                        }

                        [Fact]
                        public void A_ghost_drops_nothing()
                        {
                            List<string> loot = Loot.From("ghost");

                            Assert.Empty(loot);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Close enough",
                Prompt = """
                    A critical hit's chance is the base chance plus any bonuses, but never more than 0.75. Write a static class `Crit` with `public static double Chance(double baseChance, double bonus)`, and `CritTests`, comparing to 2 decimal places:

                    - `Bonuses_add_up`: a base of 0.1 and a bonus of 0.2 make 0.3.
                    - `The_chance_is_capped_at_75_percent`: a base of 0.5 and a bonus of 0.5 make 0.75.

                    ```text
                    Passed: CritTests.Bonuses_add_up
                    Passed: CritTests.The_chance_is_capped_at_75_percent
                    ```
                    """,
                ExpectedOutput = "Passed: CritTests.Bonuses_add_up\nPassed: CritTests.The_chance_is_capped_at_75_percent",
                MustContain = ["Crit.Chance(0.1, 0.2), 2)", "Crit.Chance(0.5, 0.5), 2)"],
                Hint = "Chance is Math.Min(0.75, baseChance + bonus). The third argument to Assert.Equal is the number of decimal places: Assert.Equal(0.3, Crit.Chance(0.1, 0.2), 2);.",
                Solution = """
                    using Xunit;

                    static class Crit
                    {
                        public static double Chance(double baseChance, double bonus) => Math.Min(0.75, baseChance + bonus);
                    }

                    public class CritTests
                    {
                        [Fact]
                        public void Bonuses_add_up()
                        {
                            Assert.Equal(0.3, Crit.Chance(0.1, 0.2), 2);
                        }

                        [Fact]
                        public void The_chance_is_capped_at_75_percent()
                        {
                            Assert.Equal(0.75, Crit.Chance(0.5, 0.5), 2);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A range, said clearly",
                Prompt = """
                    A potion heals 20 to 30 percent of a hero's most health. These tests check that with Assert.True, which can't say what the healing was when it fails. Use Assert.InRange instead, with the value first, then the lowest and the highest:

                    ```text
                    Passed: PotionTests.A_potion_heals_20_to_30_percent_of_100
                    Passed: PotionTests.A_potion_heals_20_to_30_percent_of_200
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Potion
                    {
                        public static int HealFor(int maxHealth) => maxHealth / 4;
                    }

                    public class PotionTests
                    {
                        [Fact]
                        public void A_potion_heals_20_to_30_percent_of_100()
                        {
                            int healed = Potion.HealFor(100);

                            Assert.True(healed >= 20 && healed <= 30);
                        }

                        [Fact]
                        public void A_potion_heals_20_to_30_percent_of_200()
                        {
                            int healed = Potion.HealFor(200);

                            Assert.True(healed >= 40 && healed <= 60);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: PotionTests.A_potion_heals_20_to_30_percent_of_100\nPassed: PotionTests.A_potion_heals_20_to_30_percent_of_200",
                MustContain = ["Assert.InRange(healed, 20, 30)", "Assert.InRange(healed, 40, 60)"],
                MustNotContain = ["Assert.True("],
                Hint = "The limits are included, just like >= and <=: Assert.InRange(healed, 20, 30);.",
                Solution = """
                    using Xunit;

                    static class Potion
                    {
                        public static int HealFor(int maxHealth) => maxHealth / 4;
                    }

                    public class PotionTests
                    {
                        [Fact]
                        public void A_potion_heals_20_to_30_percent_of_100()
                        {
                            int healed = Potion.HealFor(100);

                            Assert.InRange(healed, 20, 30);
                        }

                        [Fact]
                        public void A_potion_heals_20_to_30_percent_of_200()
                        {
                            int healed = Potion.HealFor(200);

                            Assert.InRange(healed, 40, 60);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The party",
                Prompt = """
                    Write a class `Party` with a private list of members, `public IReadOnlyList<string> Members`, `public string? Leader` (the first member, or null when there's nobody), and `public bool Join(string name)`, which gives back false and changes nothing when the party already has 4 members or already has that name. Then `PartyTests`, choosing the best assert for each:

                    - `A_new_party_has_no_leader`: the leader is null.
                    - `The_first_to_join_leads`: Ayla joins, then Bram; Ayla leads.
                    - `Nobody_joins_twice`: with Ayla in, Ayla joins again. It gives back false, and there's a single member.
                    - `Members_keep_the_order_they_joined`: with Ayla and Bram in, Cora joins. The members are Ayla, Bram and Cora, in that order.
                    - `A_party_holds_at_most_4`: with Ayla, Bram, Cora and Dain in, Edda joins. It gives back false, and Edda isn't a member.

                    ```text
                    Passed: PartyTests.A_new_party_has_no_leader
                    Passed: PartyTests.The_first_to_join_leads
                    Passed: PartyTests.Nobody_joins_twice
                    Passed: PartyTests.Members_keep_the_order_they_joined
                    Passed: PartyTests.A_party_holds_at_most_4
                    ```
                    """,
                ExpectedOutput = "Passed: PartyTests.A_new_party_has_no_leader\nPassed: PartyTests.The_first_to_join_leads\nPassed: PartyTests.Nobody_joins_twice\nPassed: PartyTests.Members_keep_the_order_they_joined\nPassed: PartyTests.A_party_holds_at_most_4",
                MustContain = ["public string? Leader", "Assert.Null(", "Assert.False(", "Assert.Single(", "Assert.DoesNotContain("],
                MustNotContain = ["Assert.True("],
                Hint = "Leader => _members.Count > 0 ? _members[0] : null;. For the order, keep the expected names in a string[] and compare it with Assert.Equal.",
                Solution = """
                    using Xunit;

                    class Party
                    {
                        private readonly List<string> _members = [];

                        public IReadOnlyList<string> Members => _members;
                        public string? Leader => _members.Count > 0 ? _members[0] : null;

                        public bool Join(string name)
                        {
                            if (_members.Count >= 4 || _members.Contains(name))
                            {
                                return false;
                            }

                            _members.Add(name);
                            return true;
                        }
                    }

                    public class PartyTests
                    {
                        [Fact]
                        public void A_new_party_has_no_leader()
                        {
                            Party party = new Party();

                            Assert.Null(party.Leader);
                        }

                        [Fact]
                        public void The_first_to_join_leads()
                        {
                            Party party = new Party();
                            party.Join("Ayla");

                            party.Join("Bram");

                            Assert.Equal("Ayla", party.Leader);
                        }

                        [Fact]
                        public void Nobody_joins_twice()
                        {
                            Party party = new Party();
                            party.Join("Ayla");

                            bool joined = party.Join("Ayla");

                            Assert.False(joined);
                            Assert.Single(party.Members);
                        }

                        [Fact]
                        public void Members_keep_the_order_they_joined()
                        {
                            Party party = new Party();
                            party.Join("Ayla");
                            party.Join("Bram");

                            party.Join("Cora");

                            string[] expected = ["Ayla", "Bram", "Cora"];
                            Assert.Equal(expected, party.Members);
                        }

                        [Fact]
                        public void A_party_holds_at_most_4()
                        {
                            Party party = new Party();
                            party.Join("Ayla");
                            party.Join("Bram");
                            party.Join("Cora");
                            party.Join("Dain");

                            bool joined = party.Join("Edda");

                            Assert.False(joined);
                            Assert.DoesNotContain("Edda", party.Members);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.4.4.d1",
                Prompt = """
                    A potion of a quarter of 200 heals 50, which is inside 40 to 60, yet the test fails:

                    ```text
                    Failed: PotionTests.A_potion_heals_20_to_30_percent
                        Assert.InRange() failed
                        Range:  60 to 50
                        Actual: 40
                    ```

                    The range in the message is nonsense, which is the clue. Fix the test, so it reports `Passed: PotionTests.A_potion_heals_20_to_30_percent`.
                    """,
                BrokenCode = """
                    using Xunit;

                    static class Potion
                    {
                        public static int HealFor(int maxHealth) => maxHealth / 4;
                    }

                    public class PotionTests
                    {
                        [Fact]
                        public void A_potion_heals_20_to_30_percent()
                        {
                            int healed = Potion.HealFor(200);

                            Assert.InRange(40, 60, healed);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: PotionTests.A_potion_heals_20_to_30_percent",
                Hint = "InRange takes the value first, then the lowest, then the highest.",
                Solution = """
                    using Xunit;

                    static class Potion
                    {
                        public static int HealFor(int maxHealth) => maxHealth / 4;
                    }

                    public class PotionTests
                    {
                        [Fact]
                        public void A_potion_heals_20_to_30_percent()
                        {
                            int healed = Potion.HealFor(200);

                            Assert.InRange(healed, 40, 60);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which is the best way to check that a torch isn't lit?",
                null,
                ["Assert.False(torch.IsLit);", "Assert.Equal(false, torch.IsLit);", "Assert.True(torch.IsLit == false);", "Assert.Null(torch.IsLit);"],
                0,
                "False says exactly what's meant. Equal with false works but reads worse, and True with == false hides the meaning."),
            new QuizQuestion(
                "Why is Assert.Contains(\"rope\", bag.Items) better than Assert.True(bag.Items.Contains(\"rope\"))?",
                null,
                ["When it fails, it says what it looked for and lists what was there", "It runs faster", "True can't check lists", "Contains also checks the order"],
                0,
                "Both pass and fail at the same times. Only Contains can say why it failed."),
            new QuizQuestion(
                "How should a test compare a double such as a crit chance?",
                null,
                ["To a number of decimal places: Assert.Equal(0.3, chance, 2)", "Exactly: Assert.Equal(0.3, chance)", "With Assert.True(chance == 0.3)", "By turning both into text"],
                0,
                "Floating-point sums are rarely exact. Rounding both to the places the rule cares about compares what matters."),
            new QuizQuestion(
                "What does Assert.Single(bag.Items) give back?",
                null,
                ["The one item, when there's exactly one; otherwise the test fails", "The first item, whatever the count", "true or false", "The number of items"],
                0,
                "Single checks there's exactly one item and hands it back, so the next line can check what it is."),
            new QuizQuestion(
                "Which call checks that healed is from 40 to 60?",
                null,
                ["Assert.InRange(healed, 40, 60);", "Assert.InRange(40, 60, healed);", "Assert.InRange(40, healed, 60);", "Assert.Equal(40, 60, healed);"],
                0,
                "InRange takes the value first, then the lowest and highest allowed, both included."),
        ],
        RecapCards =
        [
            new RecapCard("4.4.4.c1", "Why pick a specific assert over Assert.True?", "Its failure says what was wrong, such as what it looked for and what was there. True only says it was false."),
            new RecapCard("4.4.4.c2", "How do you check a collection's items?", "Contains and DoesNotContain for one item, Empty and NotEmpty, Single for exactly one (it gives it back), and Equal with an array for the whole list, in order."),
            new RecapCard("4.4.4.c3", "How do you compare doubles in a test?", "To a number of decimal places, such as Assert.Equal(0.3, chance, 2), because floating-point sums are rarely exact."),
            new RecapCard("4.4.4.c4", "What order does Assert.InRange take?", "The value first, then the lowest and highest allowed: Assert.InRange(healed, 40, 60). Both limits are included."),
        ],
    };

    private static LessonContent NamesThatExplainAFailure() => new()
    {
        LessonId = "4.4.5",
        Concept = """
            When a test fails, its name is the first thing you read. `Failed: HeroTests.Test2` says nothing: you open the code and start reading. `Failed: HeroTests.Healing_never_goes_above_the_most` tells you what broke before you've looked at a line. A test's name is a promise about how the code behaves, and a failure says which promise was broken.

            **Why you'd want it.** In a project with three hundred tests, a run that says six failed is only useful if the six names tell you where to go. Good names do a second job too: read the names in HeroTests from top to bottom, and you know how heroes behave.

            Think of the jars on a spice rack. A jar labelled "3" has to be opened and sniffed. A jar labelled "cinnamon" doesn't.

            **What a good name says:** the situation, and what should happen in it.

            ```
            public void Healing_never_goes_above_the_most()
            public void A_full_bag_refuses_more()
            public void Hit_through_heavy_armour_still_does_1()
            ```

            With the class's name in front, the report reads as a list of rules, and a failure names the rule that broke:

            ```text
            Passed: HeroTests.Healing_never_goes_above_the_most
            Passed: BagTests.A_full_bag_refuses_more
            Failed: DamageTests.Hit_through_heavy_armour_still_does_1
            ```

            **Underscores.** Everywhere else, method names are PascalCase (lesson 1.18.8). Test methods are the one common exception: they're long sentences that no code ever calls, and underscores keep them readable in a report. Another style you'll meet, from Microsoft's own advice on testing, gives three parts: the method, the situation and the result, such as `TakeHit_MoreThanHealth_LeavesZero`. Pick one style for a project and keep to it.

            **The class.** Name it after the class it tests, with Tests on the end: HeroTests holds the tests for Hero.

            **A message for True and False.** Their failure can only say that the condition was false, or true. Give them a second argument, a message saying what should have happened, and the failure shows that instead:

            ```
            Assert.True(hero.IsAlive, "A hit of 10 shouldn't down a hero with 50 health.");
            ```

            Equal doesn't take a message, and doesn't need one: its Expected and Actual lines already say what went wrong.

            **DisplayName.** For a sentence with spaces and punctuation in the report, set the test's DisplayName. Inside an attribute's brackets, `DisplayName = "..."` sets one of the attribute's properties, and the report shows that text instead of the class and method:

            ```
            [Fact(DisplayName = "A full bag refuses more")]
            public void A_full_bag_refuses_more()
            ```

            ```text
            Passed: A full bag refuses more
            ```

            Most teams keep to method names, and save DisplayName for the odd test that needs it.

            **The rules:**

            1. Name the test class after the class it tests: HeroTests.
            2. Name each test after the rule it checks: the situation, then what should happen.
            3. Write it as a sentence joined by underscores, in one style across the project.
            4. Give Assert.True and Assert.False a message saying what should have been so.
            5. When a test changes, change its name to match.

            **Common mistakes:**

            - Numbered names, such as Test1 and Test2.
            - Names that say "works" or "correct", such as Heal_works. Works how?
            - A name that promises more than the test checks, such as Combat_is_fair on a test of one hit.
            - Two tests with the same name in one class: **CS0111**, Type 'HeroTests' already defines a member called 'A_hit_lowers_health' with the same parameter types.
            """,
        UnderTheHood = """
            **Names that can't go out of date.** A comment saying "healing stops at the most" can stay in the code long after someone breaks the rule. A test with that name can't: the moment the rule breaks, it fails, and says so by name. Test names are a description of the code that's checked every time the tests run.

            **This app's own tests.** Sharpen is tested the same way, on every change to it, with names such as `Each_unit_is_written_from_its_first_lesson_with_no_gaps` and `Starter_code_is_not_already_a_solution`. When one fails, the name alone usually says what went wrong.

            **Long is fine.** No code calls a test method, so a name of eight words costs nothing to type later. The only limit is what you can read at a glance in a report.

            **Renaming.** When you change what a test checks, its old name becomes a lie, and a lying name is worse than a vague one: it sends you to the wrong place. Rename it in the same change.
            """,
        Examples =
        [
            new WorkedExample(
                "A name that says what broke",
                """
                using Xunit;

                class Hero(int maxHealth)
                {
                    public int MaxHealth { get; } = maxHealth;
                    public int Health { get; private set; } = maxHealth;

                    public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                    public void Heal(int amount) => Health += amount;
                }

                public class HeroTests
                {
                    [Fact]
                    public void A_hit_lowers_health()
                    {
                        Hero hero = new Hero(50);

                        hero.TakeHit(12);

                        Assert.Equal(38, hero.Health);
                    }

                    [Fact]
                    public void Health_never_goes_below_0()
                    {
                        Hero hero = new Hero(10);

                        hero.TakeHit(15);

                        Assert.Equal(0, hero.Health);
                    }

                    [Fact]
                    public void Healing_never_goes_above_the_most()
                    {
                        Hero hero = new Hero(50);
                        hero.TakeHit(5);

                        hero.Heal(20);

                        Assert.Equal(50, hero.Health);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: HeroTests.A_hit_lowers_health
                Passed: HeroTests.Health_never_goes_below_0
                Failed: HeroTests.Healing_never_goes_above_the_most
                    Assert.Equal() failed
                    Expected: 50
                    Actual:   65
                ```

                You know the bug before you open the code: healing goes above the most. Heal adds the amount with no limit at all. Had the test been called Test3, the same report would only have told you that something somewhere was 65.

                The three names, read together, are also the rules for a hero's health: hits lower it, it never goes below 0, and healing never takes it above the most.

                **Try this:** fix Heal with `Health = Math.Min(MaxHealth, Health + amount);`. All three pass.
                """),
            new WorkedExample(
                "A message for True and False",
                """
                using Xunit;

                class Hero(int maxHealth)
                {
                    public int Health { get; private set; } = maxHealth;
                    public bool IsAlive => Health > 0;

                    public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                }

                public class HeroTests
                {
                    [Fact]
                    public void A_small_hit_leaves_the_hero_standing()
                    {
                        Hero hero = new Hero(50);

                        hero.TakeHit(10);

                        Assert.True(hero.IsAlive, "A hit of 10 shouldn't down a hero with 50 health.");
                    }

                    [Fact]
                    public void A_hit_of_all_her_health_downs_the_hero()
                    {
                        Hero hero = new Hero(50);

                        hero.TakeHit(50);

                        Assert.False(hero.IsAlive, "A hit of 50 should down a hero with 50 health.");
                    }
                }
                """,
                """
                Both pass:

                ```text
                Passed: HeroTests.A_small_hit_leaves_the_hero_standing
                Passed: HeroTests.A_hit_of_all_her_health_downs_the_hero
                ```

                The messages only show when a check fails. Break IsAlive by changing `>` to `>=`, and a hero on 0 counts as alive. The second test fails, and its failure is your own sentence:

                ```text
                Failed: HeroTests.A_hit_of_all_her_health_downs_the_hero
                    A hit of 50 should down a hero with 50 health.
                ```

                Without the message, it would have said `Assert.False() failed: it was true.`

                **Try this:** make that change to IsAlive, run it, and read the failure.
                """),
            new WorkedExample(
                "Sentences in the report",
                """
                using Xunit;

                class Bag(int capacity)
                {
                    private readonly List<string> _items = [];

                    public bool Add(string item)
                    {
                        if (_items.Count >= capacity)
                        {
                            return false;
                        }

                        _items.Add(item);
                        return true;
                    }
                }

                public class BagTests
                {
                    [Fact(DisplayName = "A bag with room takes the item")]
                    public void A_bag_with_room_takes_the_item()
                    {
                        Bag bag = new Bag(1);

                        bool added = bag.Add("rope");

                        Assert.True(added, "A bag of 1 should take a rope when it's empty.");
                    }

                    [Fact(DisplayName = "A full bag refuses more")]
                    public void A_full_bag_refuses_more()
                    {
                        Bag bag = new Bag(1);
                        bag.Add("rope");

                        bool added = bag.Add("torch");

                        Assert.False(added, "A bag of 1 with a rope in it should refuse a torch.");
                    }
                }
                """,
                """
                The report shows the display names instead of the class and method:

                ```text
                Passed: A bag with room takes the item
                Passed: A full bag refuses more
                ```

                `DisplayName = "..."` inside Fact's brackets sets the attribute's DisplayName property. The method still needs a name of its own, and here it says the same thing, which is usual.

                **Try this:** give a third test a DisplayName with a question mark, such as `"Does a bag of 0 take anything?"`, which a method name could never hold.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Xunit;

                public class PotionTests
                {
                    [Fact(DisplayName = "Potions heal 25")]
                    public void Potion_heals()
                    {
                        Assert.Equal(65, 40 + 25);
                    }
                }
                """,
                "What is the report's line for this test?",
                ["Passed: Potions heal 25", "Passed: PotionTests.Potion_heals", "Passed: PotionTests.Potions heal 25", "Passed: Potion_heals (Potions heal 25)"],
                0,
                "A DisplayName replaces the class and method in the report."),
            new PredictQuestion(
                """
                Hero hero = new Hero(50);

                hero.Heal(10);

                Assert.Equal(50, hero.Health);
                """,
                "Which is the best name for this test?",
                ["Healing_at_full_health_changes_nothing", "Heal_works", "Test4", "HeroTest"],
                0,
                "It says the situation, full health, and what should happen, nothing. The others would leave you guessing when it fails."),
            new PredictQuestion(
                """
                using Xunit;

                public class TorchTests
                {
                    [Fact]
                    public void A_new_torch_is_lit()
                    {
                        bool isLit = false;

                        Assert.True(isLit, "A torch of 10 should be lit.");
                    }
                }
                """,
                "What does the failure say under the test's name?",
                ["A torch of 10 should be lit.", "Assert.True() failed: it was false.", "Expected: True, Actual: False", "Nothing: the message is only for passing tests"],
                0,
                "The message you hand True replaces its own when it fails."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.4.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Names, not numbers",
                Prompt = """
                    Rename Test1 and Test2 after the rules they check: `A_hit_lowers_health` and `Health_never_goes_below_0`:

                    ```text
                    Passed: HeroTests.A_hit_lowers_health
                    Passed: HeroTests.Health_never_goes_below_0
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void Test1()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(12);

                            Assert.Equal(38, hero.Health);
                        }

                        [Fact]
                        public void Test2()
                        {
                            Hero hero = new Hero(10);

                            hero.TakeHit(15);

                            Assert.Equal(0, hero.Health);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.A_hit_lowers_health\nPassed: HeroTests.Health_never_goes_below_0",
                MustNotContain = ["Test1", "Test2"],
                Hint = "Read each test's three parts: which one hits a hero with 50, and which one hits harder than her health?",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(12);

                            Assert.Equal(38, hero.Health);
                        }

                        [Fact]
                        public void Health_never_goes_below_0()
                        {
                            Hero hero = new Hero(10);

                            hero.TakeHit(15);

                            Assert.Equal(0, hero.Health);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Names for the potion",
                Prompt = """
                    Write a static class `Potion` with `public static int Heal(int health, int maxHealth, int amount)`, which never heals above maxHealth, and `PotionTests` with a test for each rule, named for it: a potion of 25 takes 40 of 100 to 65; it takes 90 to 100; and at 100 it changes nothing:

                    ```text
                    Passed: PotionTests.A_potion_heals_25
                    Passed: PotionTests.Healing_stops_at_the_most
                    Passed: PotionTests.Healing_at_full_health_changes_nothing
                    ```
                    """,
                ExpectedOutput = "Passed: PotionTests.A_potion_heals_25\nPassed: PotionTests.Healing_stops_at_the_most\nPassed: PotionTests.Healing_at_full_health_changes_nothing",
                MustContain = ["Potion.Heal(40, 100, 25)", "Potion.Heal(90, 100, 25)", "Potion.Heal(100, 100, 25)"],
                Hint = "Heal is Math.Min(maxHealth, health + amount). Each test's name is in the report, exactly as it should be written.",
                Solution = """
                    using Xunit;

                    static class Potion
                    {
                        public static int Heal(int health, int maxHealth, int amount) => Math.Min(maxHealth, health + amount);
                    }

                    public class PotionTests
                    {
                        [Fact]
                        public void A_potion_heals_25()
                        {
                            Assert.Equal(65, Potion.Heal(40, 100, 25));
                        }

                        [Fact]
                        public void Healing_stops_at_the_most()
                        {
                            Assert.Equal(100, Potion.Heal(90, 100, 25));
                        }

                        [Fact]
                        public void Healing_at_full_health_changes_nothing()
                        {
                            Assert.Equal(100, Potion.Heal(100, 100, 25));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Method, situation, result",
                Prompt = """
                    Write the static class `Damage` with `Hit(int attack, int armour)` (never below 1), and `DamageTests` in the three-part style: the method, the situation and the result. Test an attack of 10 against no armour (10), against 3 armour (7), and an attack of 2 against 5 armour (1):

                    ```text
                    Passed: DamageTests.Hit_NoArmour_DoesFullDamage
                    Passed: DamageTests.Hit_WithArmour_TakesItOff
                    Passed: DamageTests.Hit_ThroughHeavyArmour_StillDoes1
                    ```
                    """,
                ExpectedOutput = "Passed: DamageTests.Hit_NoArmour_DoesFullDamage\nPassed: DamageTests.Hit_WithArmour_TakesItOff\nPassed: DamageTests.Hit_ThroughHeavyArmour_StillDoes1",
                MustContain = ["Damage.Hit(10, 0)", "Damage.Hit(10, 3)", "Damage.Hit(2, 5)"],
                Hint = "The names are three PascalCase parts joined by underscores, exactly as in the report.",
                Solution = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Fact]
                        public void Hit_NoArmour_DoesFullDamage()
                        {
                            Assert.Equal(10, Damage.Hit(10, 0));
                        }

                        [Fact]
                        public void Hit_WithArmour_TakesItOff()
                        {
                            Assert.Equal(7, Damage.Hit(10, 3));
                        }

                        [Fact]
                        public void Hit_ThroughHeavyArmour_StillDoes1()
                        {
                            Assert.Equal(1, Damage.Hit(2, 5));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Messages for True and False",
                Prompt = """
                    If either of these fails, all it will say is "it was false" or "it was true". Give the True the message `A hit of 10 shouldn't down a hero with 50 health.` and the False the message `A hit of 50 should down a hero with 50 health.`. The report stays the same:

                    ```text
                    Passed: HeroTests.A_small_hit_leaves_the_hero_standing
                    Passed: HeroTests.A_hit_of_all_her_health_downs_the_hero
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;
                        public bool IsAlive => Health > 0;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_small_hit_leaves_the_hero_standing()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(10);

                            Assert.True(hero.IsAlive);
                        }

                        [Fact]
                        public void A_hit_of_all_her_health_downs_the_hero()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(50);

                            Assert.False(hero.IsAlive);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.A_small_hit_leaves_the_hero_standing\nPassed: HeroTests.A_hit_of_all_her_health_downs_the_hero",
                MustContain = ["Assert.True(hero.IsAlive, \"A hit of 10 shouldn't down a hero with 50 health.\");", "Assert.False(hero.IsAlive, \"A hit of 50 should down a hero with 50 health.\");"],
                Hint = "The message is a second argument, after a comma: Assert.True(hero.IsAlive, \"...\");.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;
                        public bool IsAlive => Health > 0;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_small_hit_leaves_the_hero_standing()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(10);

                            Assert.True(hero.IsAlive, "A hit of 10 shouldn't down a hero with 50 health.");
                        }

                        [Fact]
                        public void A_hit_of_all_her_health_downs_the_hero()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(50);

                            Assert.False(hero.IsAlive, "A hit of 50 should down a hero with 50 health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quest's rules",
                Prompt = """
                    Without looking back, write a class `Quest` with a primary constructor taking its number of steps, a `Step` property only it can set, `Done` (true when Step has reached the steps) and `Advance()` (one step on, unless done). Then `QuestTests`, giving every True or False a message that says what should be so:

                    - A new quest of 3 isn't done.
                    - A quest of 3 that advances once is on step 1.
                    - A quest of 2 that has advanced once is done after one more.

                    ```text
                    Passed: QuestTests.A_new_quest_is_not_done
                    Passed: QuestTests.Advancing_moves_one_step
                    Passed: QuestTests.The_last_step_finishes_the_quest
                    ```
                    """,
                ExpectedOutput = "Passed: QuestTests.A_new_quest_is_not_done\nPassed: QuestTests.Advancing_moves_one_step\nPassed: QuestTests.The_last_step_finishes_the_quest",
                MustContain = ["class Quest(int ", "Assert.False(", ".Done, \"", "Assert.True("],
                Hint = "Done is Step == steps. The second test checks a number, so it uses Equal, which needs no message.",
                Solution = """
                    using Xunit;

                    class Quest(int steps)
                    {
                        public int Step { get; private set; }
                        public bool Done => Step == steps;

                        public void Advance()
                        {
                            if (!Done)
                            {
                                Step++;
                            }
                        }
                    }

                    public class QuestTests
                    {
                        [Fact]
                        public void A_new_quest_is_not_done()
                        {
                            Quest quest = new Quest(3);

                            Assert.False(quest.Done, "A quest of 3 steps shouldn't be done before it starts.");
                        }

                        [Fact]
                        public void Advancing_moves_one_step()
                        {
                            Quest quest = new Quest(3);

                            quest.Advance();

                            Assert.Equal(1, quest.Step);
                        }

                        [Fact]
                        public void The_last_step_finishes_the_quest()
                        {
                            Quest quest = new Quest(2);
                            quest.Advance();

                            quest.Advance();

                            Assert.True(quest.Done, "A quest of 2 steps should be done after 2 advances.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Sentences in the report",
                Prompt = """
                    Write a class `Bag` with a primary constructor taking its capacity and `public bool Add(string item)`, which refuses when full. Write `BagTests` with two tests, a bag of 1 taking a rope, and a bag of 1 with a rope refusing a torch, and give each a DisplayName, so the report says:

                    ```text
                    Passed: A bag with room takes the item
                    Passed: A full bag refuses more
                    ```
                    """,
                ExpectedOutput = "Passed: A bag with room takes the item\nPassed: A full bag refuses more",
                MustContain = ["DisplayName = \"A bag with room takes the item\"", "DisplayName = \"A full bag refuses more\"", "Assert.True(", "Assert.False("],
                Hint = "[Fact(DisplayName = \"A full bag refuses more\")] goes above the method. The method still needs a name, such as A_full_bag_refuses_more.",
                Solution = """
                    using Xunit;

                    class Bag(int capacity)
                    {
                        private readonly List<string> _items = [];

                        public bool Add(string item)
                        {
                            if (_items.Count >= capacity)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }
                    }

                    public class BagTests
                    {
                        [Fact(DisplayName = "A bag with room takes the item")]
                        public void A_bag_with_room_takes_the_item()
                        {
                            Bag bag = new Bag(1);

                            bool added = bag.Add("rope");

                            Assert.True(added, "A bag of 1 should take a rope when it's empty.");
                        }

                        [Fact(DisplayName = "A full bag refuses more")]
                        public void A_full_bag_refuses_more()
                        {
                            Bag bag = new Bag(1);
                            bag.Add("rope");

                            bool added = bag.Add("torch");

                            Assert.False(added, "A bag of 1 with a rope in it should refuse a torch.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two of the same name",
                Prompt = """
                    This won't build: **CS0111**, Type 'HeroTests' already defines a member called 'A_hit_lowers_health' with the same parameter types. Someone copied the first test and forgot to rename the copy. Read what the second one checks, and give it the name that says so, `Health_never_goes_below_0`:

                    ```text
                    Passed: HeroTests.A_hit_lowers_health
                    Passed: HeroTests.Health_never_goes_below_0
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(12);

                            Assert.Equal(38, hero.Health);
                        }

                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            Hero hero = new Hero(10);

                            hero.TakeHit(15);

                            Assert.Equal(0, hero.Health);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.A_hit_lowers_health\nPassed: HeroTests.Health_never_goes_below_0",
                MustContain = ["Health_never_goes_below_0"],
                Hint = "The second test hits a hero with 10 for 15, and expects 0. That's the rule its name should state.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(12);

                            Assert.Equal(38, hero.Health);
                        }

                        [Fact]
                        public void Health_never_goes_below_0()
                        {
                            Hero hero = new Hero(10);

                            hero.TakeHit(15);

                            Assert.Equal(0, hero.Health);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The trader's rules",
                Prompt = """
                    Write a class `Trader` with a primary constructor taking the player's gold, a `Gold` property only it can set, a private list for the bag with `public IReadOnlyList<string> Bag`, and:

                    - `public bool Buy(string item, int price)`: false if the price is more than the gold; otherwise takes the price, puts the item in the bag and gives back true.
                    - `public bool Sell(string item, int price)`: false if the item isn't in the bag; otherwise takes it out, adds half the price (rounded down) to the gold, and gives back true.

                    Then `TraderTests` in the three-part style. Keep each refused answer in a variable, `bought` or `sold`, and give every True or False a message:

                    - 30 gold buys a rope for 3: 27 gold is left.
                    - 2 gold tries to buy a sword for 40: it's refused, and the bag stays empty.
                    - 50 gold buys a sword for 40, then sells it for 40: 30 gold.
                    - 10 gold tries to sell a lute it doesn't have: it's refused, and the gold stays 10.

                    ```text
                    Passed: TraderTests.Buy_WithEnoughGold_TakesThePrice
                    Passed: TraderTests.Buy_WithoutEnoughGold_IsRefused
                    Passed: TraderTests.Sell_OfAnItemYouHave_PaysHalfThePrice
                    Passed: TraderTests.Sell_OfAnItemYouLack_IsRefused
                    ```
                    """,
                ExpectedOutput = "Passed: TraderTests.Buy_WithEnoughGold_TakesThePrice\nPassed: TraderTests.Buy_WithoutEnoughGold_IsRefused\nPassed: TraderTests.Sell_OfAnItemYouHave_PaysHalfThePrice\nPassed: TraderTests.Sell_OfAnItemYouLack_IsRefused",
                MustContain = ["class Trader(int ", "public bool Buy(string item, int price)", "public bool Sell(string item, int price)", "Assert.False(bought, \"", "Assert.False(sold, \""],
                Hint = "Sell can test and remove in one step: if (!_bag.Remove(item)) { return false; }. In the selling test, buying the sword is the arrange; selling it is the act. Keep each answer in a variable, bought or sold.",
                Solution = """
                    using Xunit;

                    class Trader(int gold)
                    {
                        private readonly List<string> _bag = [];

                        public int Gold { get; private set; } = gold;
                        public IReadOnlyList<string> Bag => _bag;

                        public bool Buy(string item, int price)
                        {
                            if (price > Gold)
                            {
                                return false;
                            }

                            Gold -= price;
                            _bag.Add(item);
                            return true;
                        }

                        public bool Sell(string item, int price)
                        {
                            if (!_bag.Remove(item))
                            {
                                return false;
                            }

                            Gold += price / 2;
                            return true;
                        }
                    }

                    public class TraderTests
                    {
                        [Fact]
                        public void Buy_WithEnoughGold_TakesThePrice()
                        {
                            Trader trader = new Trader(30);

                            trader.Buy("rope", 3);

                            Assert.Equal(27, trader.Gold);
                        }

                        [Fact]
                        public void Buy_WithoutEnoughGold_IsRefused()
                        {
                            Trader trader = new Trader(2);

                            bool bought = trader.Buy("sword", 40);

                            Assert.False(bought, "2 gold shouldn't buy a sword for 40.");
                            Assert.Empty(trader.Bag);
                        }

                        [Fact]
                        public void Sell_OfAnItemYouHave_PaysHalfThePrice()
                        {
                            Trader trader = new Trader(50);
                            trader.Buy("sword", 40);

                            trader.Sell("sword", 40);

                            Assert.Equal(30, trader.Gold);
                        }

                        [Fact]
                        public void Sell_OfAnItemYouLack_IsRefused()
                        {
                            Trader trader = new Trader(10);

                            bool sold = trader.Sell("lute", 30);

                            Assert.False(sold, "You can't sell a lute you don't have.");
                            Assert.Equal(10, trader.Gold);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.4.5.d1",
                Prompt = """
                    The test fails with its own message:

                    ```text
                    Failed: HeroTests.A_small_hit_leaves_the_hero_standing
                        The hero should still be standing after a hit of 10.
                    ```

                    The name and the message say the same thing, and Hero is right: the assert says the opposite of both. Fix it so the report says `Passed: HeroTests.A_small_hit_leaves_the_hero_standing`.
                    """,
                BrokenCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;
                        public bool IsAlive => Health > 0;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_small_hit_leaves_the_hero_standing()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(10);

                            Assert.False(hero.IsAlive, "The hero should still be standing after a hit of 10.");
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.A_small_hit_leaves_the_hero_standing",
                Hint = "Standing means alive. Which assert passes when IsAlive is true?",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;
                        public bool IsAlive => Health > 0;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_small_hit_leaves_the_hero_standing()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(10);

                            Assert.True(hero.IsAlive, "The hero should still be standing after a hit of 10.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which is the best name for a test that a full bag refuses a torch?",
                null,
                ["A_full_bag_refuses_more", "BagTest2", "Add_works", "Test_the_bag"],
                0,
                "It states the situation, a full bag, and what should happen, a refusal. When it fails, you know which rule broke."),
            new QuizQuestion(
                "What does a message do for Assert.True?",
                "Assert.True(hero.IsAlive, \"A hit of 10 shouldn't down a hero with 50 health.\");",
                ["When the check fails, the failure shows the message instead of \"it was false\"", "It's printed every time the test runs", "It renames the test", "It makes the test pass"],
                0,
                "True and False can only say what they were handed. Your message says what should have been so."),
            new QuizQuestion(
                "Why doesn't Assert.Equal need a message?",
                null,
                ["Its failure already shows the expected and actual values", "It can never fail", "Messages slow tests down", "It uses the test's name as its message"],
                0,
                "Expected: 50, Actual: 65 is already the clearest message there is."),
            new QuizQuestion(
                "What does `[Fact(DisplayName = \"A full bag refuses more\")]` change?",
                null,
                ["The report shows that text for the test instead of its class and method", "The method's name", "Whether the test runs", "The order the tests run in"],
                0,
                "DisplayName only changes how the test is named in the report. The method keeps its own name."),
            new QuizQuestion(
                "Two tests in HeroTests have the same name. What happens?",
                null,
                ["It won't build: CS0111, the class already defines a member with that name", "The second one replaces the first", "Both run, reported under the same name", "Only the first runs"],
                0,
                "Two methods with the same name and parameters can't be in one class, tests or not."),
        ],
        RecapCards =
        [
            new RecapCard("4.4.5.c1", "What should a test's name say?", "The situation and what should happen in it, such as Healing_never_goes_above_the_most, so a failure names the rule that broke."),
            new RecapCard("4.4.5.c2", "What do you name a test class?", "After the class it tests, with Tests on the end: HeroTests holds the tests for Hero."),
            new RecapCard("4.4.5.c3", "How do you give Assert.True a message?", "As a second argument: Assert.True(hero.IsAlive, \"A hit of 10 shouldn't down a hero with 50 health.\"). The failure shows it."),
            new RecapCard("4.4.5.c4", "What does DisplayName do?", "[Fact(DisplayName = \"...\")] makes the report show that text for the test, instead of its class and method."),
        ],
    };

    private static LessonContent ManyCasesTheoryAndInlineData() => new()
    {
        LessonId = "4.4.6",
        Concept = """
            Damage.Hit needs checking at more than one pair of numbers: no armour, some armour, armour bigger than the attack, armour exactly equal to it. Four facts that differ only in their numbers are four copies of the same code. And a loop inside one test, which lesson 4.4.3 kept out of tests, would stop at the first failure and hide the rest.

            A **parameterised test** is one test method run several times with different values. In xUnit, it's a [Theory] with an [InlineData] for each set.

            **The smallest program:**

            ```
            using Xunit;

            static class Damage
            {
                public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
            }

            public class DamageTests
            {
                [Theory]
                [InlineData(10, 0, 10)]
                [InlineData(10, 3, 7)]
                [InlineData(2, 5, 1)]
                [InlineData(5, 5, 1)]
                public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                {
                    int damage = Damage.Hit(attack, armour);

                    Assert.Equal(expected, damage);
                }
            }
            ```

            ```text
            Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
            Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
            Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
            Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
            ```

            **Why you'd want it.** Adding a case is one line. Each row is a test of its own, so a wrong row fails on its own while the others pass, and the report shows exactly which values failed.

            Think of a bread recipe with a little table underneath: for one loaf, two or four, this much flour, water and salt. One set of steps, and a row of amounts for each batch.

            **Piece by piece:**

            - `[Theory]` goes where [Fact] went. A theory is a test that should hold for every set of values it's given.
            - Each `[InlineData(...)]` is one row: the values to hand the method, in the order of its parameters. Here that's the attack, the armour and the expected damage.
            - The method takes a parameter for each value. The expected answer is a parameter too, so each row says what it should be.
            - In the report, every row is a separate test, with its values in brackets after the name.

            Text and true or false work too. `[InlineData("north", true)]` hands the method a string and a bool, and the report shows them as `("north", true)`, quotes and all.

            **The rules:**

            1. [Theory] on the method, and an [InlineData] for each case.
            2. A parameter for each value, in the same order.
            3. InlineData only takes values written in the code: numbers, text, true and false.
            4. Use a theory when the cases differ only in their values. When they differ in what they arrange, do or check, write separate facts.
            5. Name the theory after the rule that every row shares.

            **Common mistakes:**

            - [Fact] on a method with parameters, or a [Theory] with no [InlineData]. There are no values to run it with, and the test fails.
            - A row with too few or too many values. That row fails, with a message saying it doesn't match the method.
            - Values in the wrong order: `[InlineData(7, 10, 3)]` hands 7 to attack.
            - An object as a value: `[InlineData(new Hero(50))]` is **CS0182**, An attribute argument must be a constant expression, typeof expression or array creation expression of an attribute parameter type.
            - One theory for two rules, with an if inside choosing what to check. Write two tests.
            """,
        UnderTheHood = """
            **Facts and theories.** The words come from xUnit's way of thinking. A fact is simply true, with no inputs. A theory is a claim that should be true for every set of data you try, and each row is one more piece of evidence.

            **Why the values are in the name.** The runner turns every row into a test of its own, named by the method and its values. A failure then says which values broke the rule, and every other row still runs and reports. A loop in one test would stop at its first failure, and you'd never learn how the rest went.

            **Constants only.** An attribute's values are stored inside the compiled program, so they must be known when it's built: numbers, text, true and false, and a few other kinds. A Hero only exists once the program runs, so it can't be one. Real xUnit has other ways to feed a theory, from a property or a class, for values that aren't constants. Sharpen's copy has InlineData only, which covers almost every rule in a game.

            **Choosing rows.** Each row should earn its place: the plain case, each edge (lesson 1.19.5), and anything that once broke. Ten rows of ordinary values test the same thing ten times. Lesson 4.4.9 is about choosing.
            """,
        Examples =
        [
            new WorkedExample(
                "One test, four rows",
                """
                using Xunit;

                static class Damage
                {
                    public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                }

                public class DamageTests
                {
                    [Theory]
                    [InlineData(10, 0, 10)]
                    [InlineData(10, 3, 7)]
                    [InlineData(2, 5, 1)]
                    [InlineData(5, 5, 1)]
                    public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                    {
                        int damage = Damage.Hit(attack, armour);

                        Assert.Equal(expected, damage);
                    }
                }
                """,
                """
                The report has four lines, one for each row:

                ```text
                Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                ```

                For the first row, the runner calls the method with attack 10, armour 0 and expected 10. For the second, 10, 3 and 7, and so on. The method itself is an ordinary arrange, act, assert, written once.

                Each row was chosen for a reason: no armour, some armour, armour bigger than the attack, and armour exactly equal to it.

                **Try this:** add the row `[InlineData(6, 5, 1)]`, and work out first what the report will say.
                """),
            new WorkedExample(
                "The row that fails",
                """
                using Xunit;

                static class Level
                {
                    public static int For(int xp) => (xp - 1) / 100 + 1;
                }

                public class LevelTests
                {
                    [Theory]
                    [InlineData(0, 1)]
                    [InlineData(99, 1)]
                    [InlineData(100, 2)]
                    [InlineData(250, 3)]
                    public void Every_100_XP_is_a_level(int xp, int level)
                    {
                        Assert.Equal(level, Level.For(xp));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: LevelTests.Every_100_XP_is_a_level(0, 1)
                Passed: LevelTests.Every_100_XP_is_a_level(99, 1)
                Failed: LevelTests.Every_100_XP_is_a_level(100, 2)
                    Assert.Equal() failed
                    Expected: 2
                    Actual:   1
                Passed: LevelTests.Every_100_XP_is_a_level(250, 3)
                ```

                Three rows pass, and the one that fails is the edge: exactly 100 XP. Someone took 1 off before dividing, so 100 XP counts as 99. The row's values in the report are the reproduction (lesson 4.3.2): call `Level.For(100)` and you'll see it.

                The row after the failure still ran. With a loop, the test would have stopped at 100, and you'd never know whether 250 worked.

                **Try this:** fix For with `xp / 100 + 1`. All four pass.
                """),
            new WorkedExample(
                "Text and true or false",
                """
                using Xunit;

                static class Command
                {
                    public static bool IsDirection(string word) => word.ToLower() is "north" or "south" or "east" or "west";
                }

                public class CommandTests
                {
                    [Theory]
                    [InlineData("north", true)]
                    [InlineData("WEST", true)]
                    [InlineData("sword", false)]
                    public void Only_the_four_directions_are_directions(string word, bool isDirection)
                    {
                        Assert.Equal(isDirection, Command.IsDirection(word));
                    }
                }
                """,
                """
                The report shows text in quotes, as it's written in the code:

                ```text
                Passed: CommandTests.Only_the_four_directions_are_directions("north", true)
                Passed: CommandTests.Only_the_four_directions_are_directions("WEST", true)
                Passed: CommandTests.Only_the_four_directions_are_directions("sword", false)
                ```

                The rows mix both answers: words that are directions and a word that isn't. A theory where every row expects true would pass just as well for an IsDirection that always says yes.

                IsDirection uses an or pattern (lesson 1.12.3) on the word in lower case, so `"WEST"` counts too.

                **Try this:** take out the `.ToLower()`. Only the WEST row fails.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Xunit;

                public class GoldTests
                {
                    [Theory]
                    [InlineData(12, 3, 4)]
                    [InlineData(10, 3, 3)]
                    [InlineData(9, 1, 9)]
                    public void Shares_are_equal(int haul, int people, int each)
                    {
                        Assert.Equal(each, haul / people);
                    }

                    [Fact]
                    public void Nobody_gets_a_share_of_nothing()
                    {
                        Assert.Equal(0, 0 / 3);
                    }
                }
                """,
                "How many lines does the report have?",
                ["4", "2", "3", "1"],
                0,
                "Each row of the theory is a test of its own, so that's 3, and the fact is 1 more."),
            new PredictQuestion(
                """
                [Theory]
                [InlineData(12, 3, 4)]
                public void Shares_are_equal(int haul, int people, int each)
                """,
                "This is in GoldTests, and it passes. What is its line in the report?",
                ["Passed: GoldTests.Shares_are_equal(12, 3, 4)", "Passed: GoldTests.Shares_are_equal", "Passed: GoldTests.Shares_are_equal(haul, people, each)", "Passed: Shares_are_equal(4)"],
                0,
                "A theory's row is named by the class, the method, and the row's values in brackets."),
            new PredictQuestion(
                """
                using Xunit;

                public class LevelTests
                {
                    [Theory]
                    [InlineData(100, 2)]
                    [InlineData(150, 9)]
                    [InlineData(250, 3)]
                    public void Every_100_XP_is_a_level(int xp, int level)
                    {
                        Assert.Equal(level, xp / 100 + 1);
                    }
                }
                """,
                "The middle row is wrong. What happens to the last row?",
                ["It runs and passes: each row is a test of its own", "It never runs", "It fails too", "The whole theory is reported as one failure"],
                0,
                "Every row is run and reported on its own. Only (150, 9) fails."),
            new PredictQuestion(
                """
                [Theory]
                [InlineData(10, 3)]
                public void Hit_takes_armour_off(int attack, int armour, int expected)
                """,
                "What happens to this row?",
                ["It fails: it has 2 values, and the method takes 3", "The missing value is 0, so it runs", "It's skipped", "It passes"],
                0,
                "Each row must have a value for every parameter. This one doesn't, so it can't be run, and it's reported as failed."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.4.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Three facts become one theory",
                Prompt = """
                    These three facts are the same test with different numbers. Replace them with one theory, `Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)`, with a row for each fact's numbers, in the same order:

                    ```text
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Fact]
                        public void Hit_with_no_armour()
                        {
                            Assert.Equal(10, Damage.Hit(10, 0));
                        }

                        [Fact]
                        public void Hit_with_armour()
                        {
                            Assert.Equal(7, Damage.Hit(10, 3));
                        }

                        [Fact]
                        public void Hit_through_heavy_armour()
                        {
                            Assert.Equal(1, Damage.Hit(2, 5));
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)\nPassed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)\nPassed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)",
                MustContain = ["[Theory]", "[InlineData(10, 0, 10)]", "[InlineData(10, 3, 7)]", "[InlineData(2, 5, 1)]"],
                MustNotContain = ["[Fact]"],
                Hint = "Each fact's attack, armour and expected value become one [InlineData] row. Inside the method, use the parameters: Assert.Equal(expected, Damage.Hit(attack, armour));.",
                Solution = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            int damage = Damage.Hit(attack, armour);

                            Assert.Equal(expected, damage);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Levels in rows",
                Prompt = """
                    Write a static class `Level` with `public static int For(int xp)`, where every 100 XP is a level, starting from level 1. Then `LevelTests` with one theory, `Every_100_XP_is_a_level(int xp, int level)`, and these rows:

                    ```text
                    Passed: LevelTests.Every_100_XP_is_a_level(0, 1)
                    Passed: LevelTests.Every_100_XP_is_a_level(99, 1)
                    Passed: LevelTests.Every_100_XP_is_a_level(100, 2)
                    Passed: LevelTests.Every_100_XP_is_a_level(250, 3)
                    ```
                    """,
                ExpectedOutput = "Passed: LevelTests.Every_100_XP_is_a_level(0, 1)\nPassed: LevelTests.Every_100_XP_is_a_level(99, 1)\nPassed: LevelTests.Every_100_XP_is_a_level(100, 2)\nPassed: LevelTests.Every_100_XP_is_a_level(250, 3)",
                MustContain = ["[Theory]", "[InlineData(0, 1)]", "[InlineData(100, 2)]", "Level.For(xp)"],
                Hint = "For is xp / 100 + 1. The report shows each row's values in order, so the rows are [InlineData(0, 1)] and so on.",
                Solution = """
                    using Xunit;

                    static class Level
                    {
                        public static int For(int xp) => xp / 100 + 1;
                    }

                    public class LevelTests
                    {
                        [Theory]
                        [InlineData(0, 1)]
                        [InlineData(99, 1)]
                        [InlineData(100, 2)]
                        [InlineData(250, 3)]
                        public void Every_100_XP_is_a_level(int xp, int level)
                        {
                            Assert.Equal(level, Level.For(xp));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Potions in rows",
                Prompt = """
                    Write a static class `Potion` with `public static int Heal(int health, int maxHealth, int amount)`, which never heals above maxHealth. Then `PotionTests` with one theory, `A_potion_heals_up_to_the_most(int health, int maxHealth, int amount, int expected)`:

                    ```text
                    Passed: PotionTests.A_potion_heals_up_to_the_most(40, 100, 25, 65)
                    Passed: PotionTests.A_potion_heals_up_to_the_most(90, 100, 25, 100)
                    Passed: PotionTests.A_potion_heals_up_to_the_most(100, 100, 25, 100)
                    ```
                    """,
                ExpectedOutput = "Passed: PotionTests.A_potion_heals_up_to_the_most(40, 100, 25, 65)\nPassed: PotionTests.A_potion_heals_up_to_the_most(90, 100, 25, 100)\nPassed: PotionTests.A_potion_heals_up_to_the_most(100, 100, 25, 100)",
                MustContain = ["[Theory]", "[InlineData(40, 100, 25, 65)]", "Potion.Heal(health, maxHealth, amount)"],
                Hint = "Four values in each row, in the order of the four parameters. Heal is Math.Min(maxHealth, health + amount).",
                Solution = """
                    using Xunit;

                    static class Potion
                    {
                        public static int Heal(int health, int maxHealth, int amount) => Math.Min(maxHealth, health + amount);
                    }

                    public class PotionTests
                    {
                        [Theory]
                        [InlineData(40, 100, 25, 65)]
                        [InlineData(90, 100, 25, 100)]
                        [InlineData(100, 100, 25, 100)]
                        public void A_potion_heals_up_to_the_most(int health, int maxHealth, int amount, int expected)
                        {
                            int healed = Potion.Heal(health, maxHealth, amount);

                            Assert.Equal(expected, healed);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Two more rows",
                Prompt = """
                    The theory has one row. Add two more under it: an attack of 10 against no armour, and an attack of 2 against 5 armour. Work out each one's expected damage first:

                    ```text
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 3, 7)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            int damage = Damage.Hit(attack, armour);

                            Assert.Equal(expected, damage);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)\nPassed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)\nPassed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)",
                MustContain = ["[InlineData(10, 0, 10)]", "[InlineData(2, 5, 1)]"],
                Hint = "Each row is one line, [InlineData(attack, armour, expected)], stacked above the method with the others.",
                Solution = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 3, 7)]
                        [InlineData(10, 0, 10)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            int damage = Damage.Hit(attack, armour);

                            Assert.Equal(expected, damage);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: names in rows",
                Prompt = """
                    Without looking back, write a static class `Names` with `Tidy(string name)`, which trims the spaces off and gives back a capital first letter with the rest in lower case, and `NamesTests` with one theory, `Tidy_trims_and_capitalises(string name, string expected)`:

                    ```text
                    Passed: NamesTests.Tidy_trims_and_capitalises("  Ayla  ", "Ayla")
                    Passed: NamesTests.Tidy_trims_and_capitalises("bram", "Bram")
                    Passed: NamesTests.Tidy_trims_and_capitalises("CORA", "Cora")
                    ```
                    """,
                ExpectedOutput = """
                    Passed: NamesTests.Tidy_trims_and_capitalises("  Ayla  ", "Ayla")
                    Passed: NamesTests.Tidy_trims_and_capitalises("bram", "Bram")
                    Passed: NamesTests.Tidy_trims_and_capitalises("CORA", "Cora")
                    """,
                MustContain = ["[Theory]", "[InlineData(\"  Ayla  \", \"Ayla\")]", "Names.Tidy(name)"],
                Hint = "Text goes in InlineData just as it does anywhere else, in double quotes: [InlineData(\"bram\", \"Bram\")].",
                Solution = """
                    using Xunit;

                    static class Names
                    {
                        public static string Tidy(string name)
                        {
                            string trimmed = name.Trim();
                            return char.ToUpper(trimmed[0]) + trimmed.Substring(1).ToLower();
                        }
                    }

                    public class NamesTests
                    {
                        [Theory]
                        [InlineData("  Ayla  ", "Ayla")]
                        [InlineData("bram", "Bram")]
                        [InlineData("CORA", "Cora")]
                        public void Tidy_trims_and_capitalises(string name, string expected)
                        {
                            Assert.Equal(expected, Names.Tidy(name));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Which way?",
                Prompt = """
                    Write a static class `Command` with `public static bool IsDirection(string word)`, true for north, south, east and west in any mix of capitals. Then `CommandTests` with a theory, `Only_the_four_directions_are_directions(string word, bool isDirection)`, that has rows for both answers:

                    ```text
                    Passed: CommandTests.Only_the_four_directions_are_directions("north", true)
                    Passed: CommandTests.Only_the_four_directions_are_directions("WEST", true)
                    Passed: CommandTests.Only_the_four_directions_are_directions("sword", false)
                    Passed: CommandTests.Only_the_four_directions_are_directions("up", false)
                    ```
                    """,
                ExpectedOutput = """
                    Passed: CommandTests.Only_the_four_directions_are_directions("north", true)
                    Passed: CommandTests.Only_the_four_directions_are_directions("WEST", true)
                    Passed: CommandTests.Only_the_four_directions_are_directions("sword", false)
                    Passed: CommandTests.Only_the_four_directions_are_directions("up", false)
                    """,
                MustContain = ["[Theory]", "[InlineData(\"north\", true)]", "[InlineData(\"sword\", false)]", "Command.IsDirection(word)"],
                Hint = "IsDirection can be word.ToLower() is \"north\" or \"south\" or \"east\" or \"west\". The test: Assert.Equal(isDirection, Command.IsDirection(word));.",
                Solution = """
                    using Xunit;

                    static class Command
                    {
                        public static bool IsDirection(string word) => word.ToLower() is "north" or "south" or "east" or "west";
                    }

                    public class CommandTests
                    {
                        [Theory]
                        [InlineData("north", true)]
                        [InlineData("WEST", true)]
                        [InlineData("sword", false)]
                        [InlineData("up", false)]
                        public void Only_the_four_directions_are_directions(string word, bool isDirection)
                        {
                            Assert.Equal(isDirection, Command.IsDirection(word));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Rows in the wrong order",
                Prompt = """
                    Both rows fail, and Hit is right. Whoever wrote them put the expected damage first, but the method takes the attack, then the armour, then the expected damage. The rows mean an attack of 10 against 3 armour doing 7, and an attack of 2 against 5 armour doing 1. Put each row's values in the method's order:

                    ```text
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(7, 10, 3)]
                        [InlineData(1, 2, 5)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            int damage = Damage.Hit(attack, armour);

                            Assert.Equal(expected, damage);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)\nPassed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)",
                MustContain = ["[InlineData(10, 3, 7)]", "[InlineData(2, 5, 1)]"],
                Hint = "Read the parameters: attack, armour, expected. The first row's attack is 10.",
                Solution = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 3, 7)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            int damage = Damage.Hit(attack, armour);

                            Assert.Equal(expected, damage);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The price list",
                Prompt = """
                    The general store sells arrows at 2 gold each, rope at 3 and potions at 15. Buy 10 or more of anything, and the whole order is 10 percent off, rounded down. Write a static class `Shop` with `public static int PriceFor(string item, int count)`, which throws an ArgumentException for anything else, and `ShopTests` with two theories:

                    - `Each_item_has_its_price(string item, int price)`: the price of one of each.
                    - `Orders_of_10_or_more_are_10_percent_off(string item, int count, int price)`: 5 arrows, 10 arrows, 2 potions and 12 ropes. Work out each price by hand first.

                    ```text
                    Passed: ShopTests.Each_item_has_its_price("arrow", 2)
                    Passed: ShopTests.Each_item_has_its_price("rope", 3)
                    Passed: ShopTests.Each_item_has_its_price("potion", 15)
                    Passed: ShopTests.Orders_of_10_or_more_are_10_percent_off("arrow", 5, 10)
                    Passed: ShopTests.Orders_of_10_or_more_are_10_percent_off("arrow", 10, 18)
                    Passed: ShopTests.Orders_of_10_or_more_are_10_percent_off("potion", 2, 30)
                    Passed: ShopTests.Orders_of_10_or_more_are_10_percent_off("rope", 12, 32)
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ShopTests.Each_item_has_its_price("arrow", 2)
                    Passed: ShopTests.Each_item_has_its_price("rope", 3)
                    Passed: ShopTests.Each_item_has_its_price("potion", 15)
                    Passed: ShopTests.Orders_of_10_or_more_are_10_percent_off("arrow", 5, 10)
                    Passed: ShopTests.Orders_of_10_or_more_are_10_percent_off("arrow", 10, 18)
                    Passed: ShopTests.Orders_of_10_or_more_are_10_percent_off("potion", 2, 30)
                    Passed: ShopTests.Orders_of_10_or_more_are_10_percent_off("rope", 12, 32)
                    """,
                MustContain = ["public static int PriceFor(string item, int count)", "[Theory]", "[InlineData(\"rope\", 12, 32)]", "Shop.PriceFor(item, count)"],
                Hint = "A switch expression gives each item's price, with _ => throw new ArgumentException(...) for the rest. Then total * 90 / 100 when count >= 10: multiply first, so the division rounds down only once.",
                Solution = """
                    using Xunit;

                    static class Shop
                    {
                        public static int PriceFor(string item, int count)
                        {
                            int each = item switch
                            {
                                "arrow" => 2,
                                "rope" => 3,
                                "potion" => 15,
                                _ => throw new ArgumentException($"There's no {item} for sale.", nameof(item)),
                            };
                            int total = each * count;
                            return count >= 10 ? total * 90 / 100 : total;
                        }
                    }

                    public class ShopTests
                    {
                        [Theory]
                        [InlineData("arrow", 2)]
                        [InlineData("rope", 3)]
                        [InlineData("potion", 15)]
                        public void Each_item_has_its_price(string item, int price)
                        {
                            Assert.Equal(price, Shop.PriceFor(item, 1));
                        }

                        [Theory]
                        [InlineData("arrow", 5, 10)]
                        [InlineData("arrow", 10, 18)]
                        [InlineData("potion", 2, 30)]
                        [InlineData("rope", 12, 32)]
                        public void Orders_of_10_or_more_are_10_percent_off(string item, int count, int price)
                        {
                            Assert.Equal(price, Shop.PriceFor(item, count));
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.4.6.d1",
                Prompt = """
                    The second row fails without ever reaching Hit:

                    ```text
                    Failed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3)
                        InvalidOperationException: Hit_takes_armour_off_but_does_at_least_1 needs 2 parameters to match its [InlineData].
                    ```

                    The row has 2 values and the method takes 3, so the runner can't call it. An attack of 10 against 3 armour should do 7. Fix the row, so the report says:

                    ```text
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    ```
                    """,
                BrokenCode = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            int damage = Damage.Hit(attack, armour);

                            Assert.Equal(expected, damage);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)\nPassed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)",
                Hint = "Every row needs a value for each parameter: attack, armour and expected.",
                Solution = """
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            int damage = Damage.Hit(attack, armour);

                            Assert.Equal(expected, damage);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a parameterised test?",
                null,
                ["One test method run several times with different values", "A test with a long name", "A test that checks a method's parameters are not null", "A test that runs only on a PC"],
                0,
                "In xUnit, it's a [Theory] with an [InlineData] row for each set of values."),
            new QuizQuestion(
                "How does a theory's method get its values?",
                null,
                ["From each [InlineData] row, handed to its parameters in order", "From the player's typing", "From the test class's fields", "It makes them up at random"],
                0,
                "Each row's values go to the parameters in the order they're written: the first value to the first parameter, and so on."),
            new QuizQuestion(
                "A theory has 4 rows, and one of them fails. What does the report show?",
                null,
                ["Four lines: three Passed and one Failed, with that row's values", "One line: Failed", "Only the failed row", "Three lines: the failure stops the rest"],
                0,
                "Every row is a test of its own, run and reported separately."),
            new QuizQuestion(
                "Why can't you write [InlineData(new Hero(50))]?",
                null,
                ["An attribute's values must be constants known when the program is built, and a new Hero isn't (CS0182)", "Heroes can't be tested", "InlineData only takes numbers", "Theories can't take objects as parameters"],
                0,
                "Numbers, text, true and false are written into the compiled program. An object only exists once it runs."),
            new QuizQuestion(
                "When should two cases be separate facts, not rows of one theory?",
                null,
                ["When they differ in what they arrange, do or check, not just in their values", "Whenever there are more than three cases", "When one of them might fail", "Never: rows are always better"],
                0,
                "A theory is one test with different values. Cases that need different steps or different asserts are different tests."),
        ],
        RecapCards =
        [
            new RecapCard("4.4.6.c1", "What is a parameterised test?", "One test method run several times with different values. In xUnit, a [Theory] with an [InlineData] for each set."),
            new RecapCard("4.4.6.c2", "How do InlineData rows reach the method?", "Each row's values are handed to the method's parameters in order, and each row runs and is reported as a test of its own."),
            new RecapCard("4.4.6.c3", "What can go in InlineData?", "Values written in the code, such as numbers, text, true and false. Not objects: new Hero(50) there is CS0182."),
            new RecapCard("4.4.6.c4", "How is a theory's row named in the report?", "By its class, method and values: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)."),
        ],
    };

    private static LessonContent TestingThatCodeThrows() => new()
    {
        LessonId = "4.4.7",
        Concept = """
            Units 4.1 and 4.2 taught code to refuse bad values on purpose: TakeHit throws for negative damage, and a purse throws when you spend more than it holds. Refusing is behaviour too, and it needs tests as much as the right answers do. But a test that simply calls `hero.TakeHit(-5)` fails: the exception escapes the test, and the runner reports it as a failure.

            `Assert.Throws<T>` runs the code you hand it, and passes only if that code throws an exception of exactly the type T. If nothing is thrown, or something else is, the test fails.

            **The smallest program:**

            ```
            using Xunit;

            class Hero(int maxHealth)
            {
                public int Health { get; private set; } = maxHealth;

                public void TakeHit(int damage)
                {
                    ArgumentOutOfRangeException.ThrowIfNegative(damage);
                    Health = Math.Max(0, Health - damage);
                }
            }

            public class HeroTests
            {
                [Fact]
                public void TakeHit_refuses_negative_damage()
                {
                    Hero hero = new Hero(50);

                    Assert.Throws<ArgumentOutOfRangeException>(() => hero.TakeHit(-5));
                }
            }
            ```

            ```text
            Passed: HeroTests.TakeHit_refuses_negative_damage
            ```

            **Why you'd want it.** A refusal that quietly stops working lets bad values in: negative damage that heals, a purse that goes below 0. A test for each refusal keeps the guard in place, so the program keeps failing fast (lesson 4.2.1).

            Think of testing a lock. You don't only check that the right key opens it. You try a wrong key too, and you want the door to stay shut.

            **Piece by piece:**

            - `Assert.Throws<ArgumentOutOfRangeException>` is a generic method (lesson 2.13.2). The type in the angle brackets is the exception the test expects.
            - `() => hero.TakeHit(-5)` is a lambda (lesson 3.6.1). It wraps the act without running it. Throws runs it inside a try block of its own, so the exception never escapes the test.
            - The act and the assert share one line: the act is inside the lambda, and Throws is the assert.

            **Keep what it gives back.** Throws gives back the exception it caught, so you can check its details next:

            ```
            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => hero.TakeHit(-5));
            Assert.Equal("damage", ex.ParamName);
            ```

            Check ParamName and ActualValue (lesson 4.2.2), or your own exception's properties (lesson 4.1.7), rather than the long messages .NET writes for its own exceptions. Messages you wrote yourself are fine to check.

            **Exactly that type.** Assert.Throws<ArgumentException> fails when the code throws an ArgumentOutOfRangeException, even though that's derived from ArgumentException (lesson 4.1.5). The test says exactly which exception the rule promises.

            **Nothing changed.** A refusal should leave the object as it was. An assert after the Throws checks that:

            ```
            Assert.Throws<NotEnoughGoldException>(() => purse.Spend(50));
            Assert.Equal(30, purse.Gold);
            ```

            **When nothing should be thrown:** just call the code. If it throws, the test fails anyway.

            **The rules:**

            1. Put the act in a lambda: `() => ...`.
            2. Name the exact exception type the code promises.
            3. Keep what Throws gives back when the details matter, and check ParamName or your own properties.
            4. Only the act goes in the lambda. Arrange comes before it.
            5. Check that the refusal changed nothing.

            **Common mistakes:**

            - Handing Throws the call instead of a lambda: `Assert.Throws<ArgumentOutOfRangeException>(hero.TakeHit(-5))` won't build. The `() =>` is what makes it code to run later.
            - A base class: Assert.Throws<Exception> fails when the code throws ArgumentOutOfRangeException.
            - Arranging inside the lambda. If the arrange throws the same type, the test passes without ever reaching the act.
            - Comparing .NET's own messages word for word. They're long, and they can change between versions.
            """,
        UnderTheHood = """
            **Throws is a try and catch.** Inside, it does what your runner did in lesson 4.4.1: it calls the lambda in a try block. If it catches an exception of exactly the right type, it gives it back. If it catches another type, or nothing is thrown at all, it throws a failure of its own, with `Expected:` the type you named and `Actual:` what really happened:

            ```text
            Assert.Throws() failed
            Expected: ArgumentOutOfRangeException
            Actual:   nothing was thrown
            ```

            **Action or Func.** TakeHit gives back nothing, so its lambda is an Action (lesson 3.5.4). A lambda whose code gives back a value, such as `() => Damage.Hit(-1, 3)`, is a Func, and Throws has a version that takes that too. Either works.

            **Exact on purpose.** Real xUnit also has ThrowsAny, which accepts derived classes as well. Sharpen's copy has Throws only, and it's the one to reach for anyway: a rule should promise one particular exception, and a test that accepts any of a family lets that promise drift.

            **Refusals of other shapes.** A Try method (lesson 4.2.5) refuses by giving back false, and a Result (lesson 4.2.6) by giving back a failure. Those are ordinary values, so ordinary asserts test them: Assert.False, or Assert.Equal on what came back.
            """,
        Examples =
        [
            new WorkedExample(
                "A refused hit",
                """
                using Xunit;

                class Hero(int maxHealth)
                {
                    public int Health { get; private set; } = maxHealth;

                    public void TakeHit(int damage)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(damage);
                        Health = Math.Max(0, Health - damage);
                    }
                }

                public class HeroTests
                {
                    [Fact]
                    public void TakeHit_refuses_negative_damage()
                    {
                        Hero hero = new Hero(50);

                        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => hero.TakeHit(-5));

                        Assert.Equal("damage", ex.ParamName);
                    }

                    [Fact]
                    public void A_refused_hit_leaves_health_alone()
                    {
                        Hero hero = new Hero(50);

                        Assert.Throws<ArgumentOutOfRangeException>(() => hero.TakeHit(-5));

                        Assert.Equal(50, hero.Health);
                    }
                }
                """,
                """
                Both pass:

                ```text
                Passed: HeroTests.TakeHit_refuses_negative_damage
                Passed: HeroTests.A_refused_hit_leaves_health_alone
                ```

                The first test keeps the exception and checks its ParamName, which ThrowIfNegative fills in from the text inside its brackets: `damage`. The second checks the other half of a refusal: the hero's health didn't change.

                The hero is made before the lambda, in the arrange. Only the act, the hit, is inside.

                **Try this:** delete the ThrowIfNegative line. Both tests fail with `Actual: nothing was thrown`. Without the check, a "hit" of -5 would heal her to 55.
                """),
            new WorkedExample(
                "Your own exception, and what it carries",
                """
                using Xunit;

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public void Spend(int amount)
                    {
                        if (amount > Gold)
                        {
                            throw new NotEnoughGoldException(amount, Gold);
                        }

                        Gold -= amount;
                    }
                }

                class NotEnoughGoldException(int needed, int has) : Exception($"You need {needed} gold, but have {has}.")
                {
                    public int Needed { get; } = needed;
                    public int Has { get; } = has;
                }

                public class PurseTests
                {
                    [Fact]
                    public void Spending_more_than_you_have_is_refused()
                    {
                        Purse purse = new Purse(30);

                        NotEnoughGoldException ex = Assert.Throws<NotEnoughGoldException>(() => purse.Spend(50));

                        Assert.Equal(50, ex.Needed);
                        Assert.Equal(30, ex.Has);
                    }

                    [Fact]
                    public void A_refused_spend_keeps_your_gold()
                    {
                        Purse purse = new Purse(30);

                        Assert.Throws<NotEnoughGoldException>(() => purse.Spend(50));

                        Assert.Equal(30, purse.Gold);
                    }

                    [Fact]
                    public void Spending_exactly_what_you_have_is_allowed()
                    {
                        Purse purse = new Purse(30);

                        purse.Spend(30);

                        Assert.Equal(0, purse.Gold);
                    }
                }
                """,
                """
                All three pass:

                ```text
                Passed: PurseTests.Spending_more_than_you_have_is_refused
                Passed: PurseTests.A_refused_spend_keeps_your_gold
                Passed: PurseTests.Spending_exactly_what_you_have_is_allowed
                ```

                NotEnoughGoldException is a custom exception (lesson 4.1.7) that carries the numbers, so the first test checks them as properties instead of picking through the message.

                The third test has no Throws at all. Spending exactly what you have is allowed, and if Spend ever threw for it, the test would fail on its own. It sits right at the edge of the refusal, where a `>=` in place of `>` would hide.

                **Try this:** change `amount > Gold` to `amount >= Gold`. Only the third test fails, with `NotEnoughGoldException: You need 30 gold, but have 30.`
                """),
            new WorkedExample(
                "Exactly that type",
                """
                using Xunit;

                class Hero
                {
                    public Hero(string name)
                    {
                        if (name.Trim().Length == 0)
                        {
                            throw new ArgumentException("A hero needs a name.", nameof(name));
                        }

                        Name = name;
                    }

                    public string Name { get; }
                }

                public class HeroTests
                {
                    [Fact]
                    public void A_blank_name_is_refused()
                    {
                        Assert.Throws<ArgumentException>(() => new Hero("   "));
                    }

                    [Fact]
                    public void A_blank_name_is_refused_with_any_exception()
                    {
                        Assert.Throws<Exception>(() => new Hero("   "));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: HeroTests.A_blank_name_is_refused
                Failed: HeroTests.A_blank_name_is_refused_with_any_exception
                    Assert.Throws() failed
                    Expected: Exception
                    Actual:   ArgumentException: A hero needs a name. (Parameter 'name')
                ```

                ArgumentException is derived from Exception, and a catch block for Exception would catch it (lesson 4.1.5). Throws is stricter: it wants exactly the type you name. The second test fails, and its message says what was thrown instead.

                The lambda's code makes a Hero, which is a value, so this lambda is a Func. Throws takes either kind.

                The message ends with `(Parameter 'name')` because the exception was made with a parameter's name, which .NET adds to the message.

                **Try this:** change the second test's `Exception` to `ArgumentException`. Now both pass.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Xunit;

                class Hero(int maxHealth)
                {
                    public int Health { get; private set; } = maxHealth;

                    public void TakeHit(int damage)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(damage);
                        Health = Math.Max(0, Health - damage);
                    }
                }

                public class HeroTests
                {
                    [Fact]
                    public void TakeHit_refuses_negative_damage()
                    {
                        Hero hero = new Hero(50);

                        Assert.Throws<ArgumentException>(() => hero.TakeHit(-5));
                    }
                }
                """,
                "What does the report say?",
                ["Failed: Expected ArgumentException, and the actual was ArgumentOutOfRangeException", "Passed: ArgumentOutOfRangeException is a kind of ArgumentException", "Failed: nothing was thrown", "It won't build"],
                0,
                "Throws wants exactly the type named. ArgumentOutOfRangeException is derived from ArgumentException, but it isn't ArgumentException itself."),
            new PredictQuestion(
                """
                using Xunit;

                class Hero(int maxHealth)
                {
                    public int Health { get; private set; } = maxHealth;

                    public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                }

                public class HeroTests
                {
                    [Fact]
                    public void TakeHit_refuses_negative_damage()
                    {
                        Hero hero = new Hero(50);

                        Assert.Throws<ArgumentOutOfRangeException>(() => hero.TakeHit(-5));
                    }
                }
                """,
                "TakeHit has no check. What does the report say under the test?",
                ["Assert.Throws() failed, with Actual: nothing was thrown", "Nothing: it passes", "ArgumentOutOfRangeException: damage", "Expected: 50, Actual: 55"],
                0,
                "The lambda runs without throwing, so Throws fails, saying nothing was thrown."),
            new PredictQuestion(
                """
                using Xunit;

                class Hero
                {
                    public Hero(int maxHealth)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(maxHealth);
                        Health = maxHealth;
                    }

                    public int Health { get; private set; }

                    public void TakeHit(int damage) => Health -= damage;
                }

                public class HeroTests
                {
                    [Fact]
                    public void TakeHit_refuses_negative_damage()
                    {
                        Assert.Throws<ArgumentOutOfRangeException>(() =>
                        {
                            Hero hero = new Hero(-10);
                            hero.TakeHit(-5);
                        });
                    }
                }
                """,
                "TakeHit has no check at all. What does the report say?",
                ["Passed, because making the hero threw first, and TakeHit never ran", "Failed: nothing was thrown", "Failed, because TakeHit has no check", "It won't build"],
                0,
                "The arrange is inside the lambda, and new Hero(-10) throws the very type the test expects. The test passes without testing TakeHit at all."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.4.7.e1",
                Tier = ExerciseTier.Core,
                Title = "A refused hit",
                Prompt = """
                    Write a class `Hero` with a primary constructor taking the most health, a `Health` property only it can set, and `TakeHit(int damage)`, which starts with `ArgumentOutOfRangeException.ThrowIfNegative(damage);`. Then `HeroTests` with `TakeHit_refuses_negative_damage`: a hero with 50 takes a hit of -5, and Assert.Throws checks it's refused:

                    ```text
                    Passed: HeroTests.TakeHit_refuses_negative_damage
                    ```
                    """,
                ExpectedOutput = "Passed: HeroTests.TakeHit_refuses_negative_damage",
                MustContain = ["ThrowIfNegative(damage)", "Assert.Throws<ArgumentOutOfRangeException>(() => "],
                Hint = "Make the hero first, then Assert.Throws<ArgumentOutOfRangeException>(() => hero.TakeHit(-5));.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(damage);
                            Health = Math.Max(0, Health - damage);
                        }
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void TakeHit_refuses_negative_damage()
                        {
                            Hero hero = new Hero(50);

                            Assert.Throws<ArgumentOutOfRangeException>(() => hero.TakeHit(-5));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Catch it in the test",
                Prompt = """
                    This test fails, with `ArgumentOutOfRangeException` under it: TakeHit refuses the hit, exactly as it should, but the exception escapes the test. Use Assert.Throws, so the refusal is what the test expects:

                    ```text
                    Passed: HeroTests.TakeHit_refuses_negative_damage
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(damage);
                            Health = Math.Max(0, Health - damage);
                        }
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void TakeHit_refuses_negative_damage()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(-5);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.TakeHit_refuses_negative_damage",
                MustContain = ["Assert.Throws<ArgumentOutOfRangeException>("],
                Hint = "Wrap the call in a lambda and hand it to Throws: Assert.Throws<ArgumentOutOfRangeException>(() => hero.TakeHit(-5));.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(damage);
                            Health = Math.Max(0, Health - damage);
                        }
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void TakeHit_refuses_negative_damage()
                        {
                            Hero hero = new Hero(50);

                            Assert.Throws<ArgumentOutOfRangeException>(() => hero.TakeHit(-5));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Not enough gold",
                Prompt = """
                    Write a class `Purse` with a primary constructor taking its gold, a `Gold` property only it can set, and `Spend(int amount)`, which throws a `NotEnoughGoldException` when the amount is more than the gold. The exception is a class of your own, with a primary constructor taking `int needed` and `int has`, passing the message `You need N gold, but have H.` to Exception, and properties `Needed` and `Has`. Then `PurseTests`, with a purse of 30 trying to spend 50:

                    - `Spending_more_than_you_have_is_refused`: keep the exception, and check Needed is 50 and Has is 30.
                    - `A_refused_spend_keeps_your_gold`: after the refusal, the gold is still 30.

                    ```text
                    Passed: PurseTests.Spending_more_than_you_have_is_refused
                    Passed: PurseTests.A_refused_spend_keeps_your_gold
                    ```
                    """,
                ExpectedOutput = "Passed: PurseTests.Spending_more_than_you_have_is_refused\nPassed: PurseTests.A_refused_spend_keeps_your_gold",
                MustContain = ["class NotEnoughGoldException(int needed, int has) : Exception(", "Assert.Throws<NotEnoughGoldException>(", ".Needed", ".Has"],
                Hint = "NotEnoughGoldException ex = Assert.Throws<NotEnoughGoldException>(() => purse.Spend(50)); keeps the exception. The exception class: class NotEnoughGoldException(int needed, int has) : Exception($\"...\") with two get-only properties.",
                Solution = """
                    using Xunit;

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                throw new NotEnoughGoldException(amount, Gold);
                            }

                            Gold -= amount;
                        }
                    }

                    class NotEnoughGoldException(int needed, int has) : Exception($"You need {needed} gold, but have {has}.")
                    {
                        public int Needed { get; } = needed;
                        public int Has { get; } = has;
                    }

                    public class PurseTests
                    {
                        [Fact]
                        public void Spending_more_than_you_have_is_refused()
                        {
                            Purse purse = new Purse(30);

                            NotEnoughGoldException ex = Assert.Throws<NotEnoughGoldException>(() => purse.Spend(50));

                            Assert.Equal(50, ex.Needed);
                            Assert.Equal(30, ex.Has);
                        }

                        [Fact]
                        public void A_refused_spend_keeps_your_gold()
                        {
                            Purse purse = new Purse(30);

                            Assert.Throws<NotEnoughGoldException>(() => purse.Spend(50));

                            Assert.Equal(30, purse.Gold);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Which parameter?",
                Prompt = """
                    Write a static class `Shop` with `public static int Cost(int price, int count)`, which refuses a count of 0 or below with `ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);` and otherwise gives back the price times the count. Then `ShopTests`:

                    - `Buying_none_is_refused`: Cost(3, 0) throws, and the exception's ParamName is `count`.
                    - `Buying_some_costs_the_price_of_each`: Cost(3, 4) is 12.

                    ```text
                    Passed: ShopTests.Buying_none_is_refused
                    Passed: ShopTests.Buying_some_costs_the_price_of_each
                    ```
                    """,
                ExpectedOutput = "Passed: ShopTests.Buying_none_is_refused\nPassed: ShopTests.Buying_some_costs_the_price_of_each",
                MustContain = ["ThrowIfNegativeOrZero(count)", "Assert.Throws<ArgumentOutOfRangeException>(", ".ParamName"],
                Hint = "Cost gives back an int, so its lambda is a Func, which Throws takes too: () => Shop.Cost(3, 0). Then Assert.Equal(\"count\", ex.ParamName);.",
                Solution = """
                    using Xunit;

                    static class Shop
                    {
                        public static int Cost(int price, int count)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
                            return price * count;
                        }
                    }

                    public class ShopTests
                    {
                        [Fact]
                        public void Buying_none_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Shop.Cost(3, 0));

                            Assert.Equal("count", ex.ParamName);
                        }

                        [Fact]
                        public void Buying_some_costs_the_price_of_each()
                        {
                            Assert.Equal(12, Shop.Cost(3, 4));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: taking from the bag",
                Prompt = """
                    Without looking back, write a class `Bag` with a private list, `public IReadOnlyList<string> Items`, `Pack(string item)`, and `Take(string item)`, which takes the item out, or throws an InvalidOperationException with the message `There's no ITEM in the bag.` when it isn't there. Then `BagTests`:

                    - `Taking_a_missing_item_is_refused`: with a rope packed, taking a lute throws, and the message is `There's no lute in the bag.`
                    - `Taking_an_item_removes_it`: with a rope packed, taking the rope leaves it out of the bag.

                    ```text
                    Passed: BagTests.Taking_a_missing_item_is_refused
                    Passed: BagTests.Taking_an_item_removes_it
                    ```
                    """,
                ExpectedOutput = "Passed: BagTests.Taking_a_missing_item_is_refused\nPassed: BagTests.Taking_an_item_removes_it",
                MustContain = ["Assert.Throws<InvalidOperationException>(", ".Message", "Assert.DoesNotContain("],
                Hint = "Take can test and remove at once: if (!_items.Remove(item)) { throw ... }. This message is your own, so checking it word for word is fine.",
                Solution = """
                    using Xunit;

                    class Bag
                    {
                        private readonly List<string> _items = [];

                        public IReadOnlyList<string> Items => _items;

                        public void Pack(string item) => _items.Add(item);

                        public void Take(string item)
                        {
                            if (!_items.Remove(item))
                            {
                                throw new InvalidOperationException($"There's no {item} in the bag.");
                            }
                        }
                    }

                    public class BagTests
                    {
                        [Fact]
                        public void Taking_a_missing_item_is_refused()
                        {
                            Bag bag = new Bag();
                            bag.Pack("rope");

                            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => bag.Take("lute"));

                            Assert.Equal("There's no lute in the bag.", ex.Message);
                        }

                        [Fact]
                        public void Taking_an_item_removes_it()
                        {
                            Bag bag = new Bag();
                            bag.Pack("rope");

                            bag.Take("rope");

                            Assert.DoesNotContain("rope", bag.Items);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The wrong family member",
                Prompt = """
                    The test fails with `Expected: ArgumentException` and `Actual:   ArgumentOutOfRangeException`. TakeHit is right; the test names the wrong type. Name the exception ThrowIfNegative really throws:

                    ```text
                    Passed: HeroTests.TakeHit_refuses_negative_damage
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(damage);
                            Health = Math.Max(0, Health - damage);
                        }
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void TakeHit_refuses_negative_damage()
                        {
                            Hero hero = new Hero(50);

                            Assert.Throws<ArgumentException>(() => hero.TakeHit(-5));
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.TakeHit_refuses_negative_damage",
                MustContain = ["Assert.Throws<ArgumentOutOfRangeException>("],
                Hint = "Throws wants exactly the type thrown, not a class it's derived from. The failure's Actual line names it.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(damage);
                            Health = Math.Max(0, Health - damage);
                        }
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void TakeHit_refuses_negative_damage()
                        {
                            Hero hero = new Hero(50);

                            Assert.Throws<ArgumentOutOfRangeException>(() => hero.TakeHit(-5));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A full inn",
                Prompt = """
                    Write a class `Inn` with a primary constructor taking its number of rooms, a private list of guests with `public IReadOnlyList<string> Guests`, and `Book(string guest)`, which throws an InvalidOperationException when every room is taken, and otherwise adds the guest. Then `InnTests`, each with an inn of 1 room where Ayla is already staying, and Bram trying to book:

                    - `Booking_a_full_inn_is_refused`: the booking throws.
                    - `A_refused_booking_keeps_the_guest_list`: after the refusal, Bram isn't a guest, and there's a single guest.

                    ```text
                    Passed: InnTests.Booking_a_full_inn_is_refused
                    Passed: InnTests.A_refused_booking_keeps_the_guest_list
                    ```
                    """,
                ExpectedOutput = "Passed: InnTests.Booking_a_full_inn_is_refused\nPassed: InnTests.A_refused_booking_keeps_the_guest_list",
                MustContain = ["class Inn(int ", "Assert.Throws<InvalidOperationException>(", "Assert.DoesNotContain(\"Bram\"", "Assert.Single("],
                Hint = "Book checks _guests.Count >= rooms before adding. In the second test, the Throws comes first, then the asserts about the list.",
                Solution = """
                    using Xunit;

                    class Inn(int rooms)
                    {
                        private readonly List<string> _guests = [];

                        public IReadOnlyList<string> Guests => _guests;

                        public void Book(string guest)
                        {
                            if (_guests.Count >= rooms)
                            {
                                throw new InvalidOperationException($"There's no room for {guest}.");
                            }

                            _guests.Add(guest);
                        }
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void Booking_a_full_inn_is_refused()
                        {
                            Inn inn = new Inn(1);
                            inn.Book("Ayla");

                            Assert.Throws<InvalidOperationException>(() => inn.Book("Bram"));
                        }

                        [Fact]
                        public void A_refused_booking_keeps_the_guest_list()
                        {
                            Inn inn = new Inn(1);
                            inn.Book("Ayla");

                            Assert.Throws<InvalidOperationException>(() => inn.Book("Bram"));

                            Assert.DoesNotContain("Bram", inn.Guests);
                            Assert.Single(inn.Guests);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A hero who refuses bad values",
                Prompt = """
                    Write a class `Hero` whose constructor takes a name and a level, and refuses bad ones with .NET's checks (lesson 4.2.2): a blank name with `ArgumentException.ThrowIfNullOrWhiteSpace(name);`, and a level below 1 or above 60 with ThrowIfLessThan and ThrowIfGreaterThan. It keeps them in get-only properties `Name` and `Level`. Then `HeroTests`:

                    - `A_blank_name_is_refused`: a name of three spaces throws an ArgumentException.
                    - `Levels_outside_1_to_60_are_refused(int level)`, a theory for 0 and 61: it throws an ArgumentOutOfRangeException whose ParamName is `level`.
                    - `Levels_1_to_60_are_allowed(int level)`, a theory for 1 and 60: the hero's Level is the level.

                    ```text
                    Passed: HeroTests.A_blank_name_is_refused
                    Passed: HeroTests.Levels_outside_1_to_60_are_refused(0)
                    Passed: HeroTests.Levels_outside_1_to_60_are_refused(61)
                    Passed: HeroTests.Levels_1_to_60_are_allowed(1)
                    Passed: HeroTests.Levels_1_to_60_are_allowed(60)
                    ```
                    """,
                ExpectedOutput = "Passed: HeroTests.A_blank_name_is_refused\nPassed: HeroTests.Levels_outside_1_to_60_are_refused(0)\nPassed: HeroTests.Levels_outside_1_to_60_are_refused(61)\nPassed: HeroTests.Levels_1_to_60_are_allowed(1)\nPassed: HeroTests.Levels_1_to_60_are_allowed(60)",
                MustContain = ["ThrowIfNullOrWhiteSpace(name)", "ThrowIfLessThan(level, 1)", "ThrowIfGreaterThan(level, 60)", "Assert.Throws<ArgumentException>(", "Assert.Throws<ArgumentOutOfRangeException>(", "[Theory]"],
                Hint = "Blank text makes ThrowIfNullOrWhiteSpace throw exactly ArgumentException. For the levels, the lambda makes a hero: () => new Hero(\"Ayla\", level). The limits themselves are allowed, which is what the last theory checks.",
                Solution = """
                    using Xunit;

                    class Hero
                    {
                        public Hero(string name, int level)
                        {
                            ArgumentException.ThrowIfNullOrWhiteSpace(name);
                            ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(level, 60);
                            Name = name;
                            Level = level;
                        }

                        public string Name { get; }
                        public int Level { get; }
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_blank_name_is_refused()
                        {
                            Assert.Throws<ArgumentException>(() => new Hero("   ", 5));
                        }

                        [Theory]
                        [InlineData(0)]
                        [InlineData(61)]
                        public void Levels_outside_1_to_60_are_refused(int level)
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => new Hero("Ayla", level));

                            Assert.Equal("level", ex.ParamName);
                        }

                        [Theory]
                        [InlineData(1)]
                        [InlineData(60)]
                        public void Levels_1_to_60_are_allowed(int level)
                        {
                            Hero hero = new Hero("Ayla", level);

                            Assert.Equal(level, hero.Level);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.4.7.d1",
                Prompt = """
                    The test fails:

                    ```text
                    Failed: HeroTests.TakeHit_refuses_negative_damage
                        Assert.Throws() failed
                        Expected: ArgumentOutOfRangeException
                        Actual:   nothing was thrown
                    ```

                    TakeHit does refuse negative damage. Read the lambda: is it calling the method the test is named after? Fix it so the report says `Passed: HeroTests.TakeHit_refuses_negative_damage`.
                    """,
                BrokenCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(damage);
                            Health = Math.Max(0, Health - damage);
                        }

                        public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void TakeHit_refuses_negative_damage()
                        {
                            Hero hero = new Hero(50);

                            Assert.Throws<ArgumentOutOfRangeException>(() => hero.Heal(-5));
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.TakeHit_refuses_negative_damage",
                Hint = "The lambda is the act. Heal has no check, so it never throws.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(damage);
                            Health = Math.Max(0, Health - damage);
                        }

                        public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void TakeHit_refuses_negative_damage()
                        {
                            Hero hero = new Hero(50);

                            Assert.Throws<ArgumentOutOfRangeException>(() => hero.TakeHit(-5));
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does a test that just calls hero.TakeHit(-5) fail, even when TakeHit refuses it correctly?",
                null,
                ["The exception escapes the test, and the runner reports any exception as a failure", "TakeHit can't be called from a test", "Tests can't use negative numbers", "It doesn't fail: it passes"],
                0,
                "The runner can't tell a refusal you wanted from a crash. Assert.Throws catches the exception and says it was expected."),
            new QuizQuestion(
                "What does Assert.Throws<T> give back?",
                null,
                ["The exception it caught, so the test can check its details", "true or false", "Nothing: it's void", "The value the lambda gave back"],
                0,
                "Keep it in a variable to check ParamName, or your own exception's properties."),
            new QuizQuestion(
                "The code throws an ArgumentNullException, and the test uses Assert.Throws<ArgumentException>. What happens?",
                null,
                ["The test fails: Throws wants exactly the type named", "It passes, because ArgumentNullException is derived from ArgumentException", "It won't build", "The exception escapes the test"],
                0,
                "A catch block for ArgumentException would catch it, but Throws is strict. Name the exact type the rule promises."),
            new QuizQuestion(
                "Besides the exception, what else should a test of a refusal usually check?",
                null,
                ["That the refusal changed nothing, such as the gold staying the same", "That the message is long enough", "That the test took less than a second", "Nothing else"],
                0,
                "A refused spend that still took the gold would be a bug. An assert after Throws catches it."),
            new QuizQuestion(
                "Why put only the act inside the lambda?",
                null,
                ["If the arrange threw the same exception, the test would pass without testing the act", "Lambdas can only hold one line", "Throws runs the lambda twice", "The arrange would run after the assert"],
                0,
                "Arrange before the lambda, so the only thing that can make Throws pass is the call you're testing."),
        ],
        RecapCards =
        [
            new RecapCard("4.4.7.c1", "How do you test that code throws?", "Assert.Throws<TheException>(() => the act). It passes only if that exact type is thrown."),
            new RecapCard("4.4.7.c2", "Why is the act in a lambda?", "So Throws can run it inside its own try block. Called directly, the exception would escape the test and fail it."),
            new RecapCard("4.4.7.c3", "How do you check an exception's details?", "Keep what Throws gives back, ex, and assert on ex.ParamName or your own exception's properties, rather than .NET's long messages."),
            new RecapCard("4.4.7.c4", "Does Assert.Throws<ArgumentException> pass for an ArgumentOutOfRangeException?", "No. Throws wants exactly the type named, not one derived from it."),
        ],
    };

    private static LessonContent AFreshObjectForEveryTest() => new()
    {
        LessonId = "4.4.8",
        Concept = """
            Look down a class of tests for one thing, and the same lines open every test: a hero with 50 health, a bag of 2 with a rope in it, a shop with its stock. Copied into ten tests, those lines are ten places to change when the starting hero changes.

            **Test setup** is the code that prepares what every test in a class needs. xUnit makes a new object of the test class for each test, so its constructor runs before each test.

            **The smallest program:**

            ```
            using Xunit;

            class Hero(int maxHealth)
            {
                public int Health { get; private set; } = maxHealth;

                public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
            }

            public class HeroTests
            {
                private readonly Hero _hero;

                public HeroTests()
                {
                    _hero = new Hero(50);
                }

                [Fact]
                public void A_hit_lowers_health()
                {
                    _hero.TakeHit(12);

                    Assert.Equal(38, _hero.Health);
                }

                [Fact]
                public void A_new_hero_has_full_health()
                {
                    Assert.Equal(50, _hero.Health);
                }
            }
            ```

            ```text
            Passed: HeroTests.A_hit_lowers_health
            Passed: HeroTests.A_new_hero_has_full_health
            ```

            The first test hit its hero, but the second still sees 50. It belongs to a new HeroTests object, made by a new run of the constructor, with a new hero.

            **Why you'd want it.** The shared arrange is written once, and every test still starts from the same clean place. Tests stay independent: any test can run on its own, in any order, and give the same result. That matters, because xUnit on a PC doesn't promise to run tests in the order they're written.

            Think of an inn that makes up the bed fresh for every guest. The next guest never sleeps in the last one's sheets, however the last one left them.

            **Piece by piece:**

            - `private readonly Hero _hero;` is a field (lesson 2.1.4) for what every test needs. It's readonly (lesson 2.2.4), because no test swaps it for another.
            - `public HeroTests()` is the test class's constructor (lesson 2.4.1). You never call it yourself: xUnit makes the object, and in Sharpen a test class's constructor takes no parameters.
            - Each test starts after the constructor has run, so its arrange is already done, and it goes straight to its act. A test can still arrange more of its own, such as a hit before a heal.

            A field initializer does the same job when it's one line: `private readonly Hero _hero = new Hero(50);` runs for every new object too. Use the constructor when setup takes several steps.

            **Static is shared.** A static field (lesson 2.6.1) belongs to the class, not to any one object, so every test sees the same one, and what one test does to it leaks into the next. Never keep test state in a static field.

            **The rules:**

            1. Put what every test in the class needs in readonly fields, set in the constructor.
            2. Keep what only one test needs inside that test.
            3. Never share changing state between tests through static fields.
            4. No test may rely on another having run first.
            5. Keep setup short and plain, so a reader of any one test can still see what it starts with.

            **Common mistakes:**

            - A static field for the hero, so the second test gets the first test's leftovers.
            - A test that only passes when another ran before it.
            - The act in the constructor. Every test then starts after it, so none of them tests it.
            - Setup that most tests don't need. Move it into the tests that do.
            - `public void HeroTests()`. With void, it's a method, not a constructor, and a method can't share its class's name: **CS0542**, 'HeroTests': member names cannot be the same as their enclosing type.

            Tidying up after each test, such as deleting a file a test made, comes in lesson 4.6.7.
            """,
        UnderTheHood = """
            **A new object, every time.** For every test, the runner does what `new HeroTests()` does: field initializers, then the constructor. Then it calls that one test method on that object, and moves on. A theory with four rows makes four objects. Nothing a test does to its object's fields can reach another test.

            **Why the constructor.** Other test libraries mark a setup method with an attribute instead. NUnit, which Unity's tests are built on, has [SetUp], and you'll meet it in unit 5.11. xUnit's makers chose the constructor, because C# already has a place for code that runs every time an object is made.

            **Setup that's slow to make.** A hero costs almost nothing to make, so a fresh one for every test is the right default. Real xUnit also has ways to share one thing across all of a class's tests, for things that are slow to make, such as a database. Emberfall's rules never need them.

            **Order.** Sharpen runs a class's tests in the order they're written, which keeps reports easy to compare. xUnit on a PC orders them its own way. A test that depends on the order could pass in one and fail in the other, which is exactly why no test should.
            """,
        Examples =
        [
            new WorkedExample(
                "One hero per test",
                """
                using Xunit;

                class Hero(int maxHealth)
                {
                    public int MaxHealth { get; } = maxHealth;
                    public int Health { get; private set; } = maxHealth;

                    public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                    public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                }

                public class HeroTests
                {
                    private readonly Hero _hero;

                    public HeroTests()
                    {
                        _hero = new Hero(50);
                    }

                    [Fact]
                    public void A_new_hero_has_full_health()
                    {
                        Assert.Equal(50, _hero.Health);
                    }

                    [Fact]
                    public void A_hit_lowers_health()
                    {
                        _hero.TakeHit(12);

                        Assert.Equal(38, _hero.Health);
                    }

                    [Fact]
                    public void Healing_restores_health()
                    {
                        _hero.TakeHit(20);

                        _hero.Heal(5);

                        Assert.Equal(35, _hero.Health);
                    }
                }
                """,
                """
                All three pass:

                ```text
                Passed: HeroTests.A_new_hero_has_full_health
                Passed: HeroTests.A_hit_lowers_health
                Passed: HeroTests.Healing_restores_health
                ```

                The constructor is the arrange that every test shares: a hero with 50. The third test adds a little arrange of its own, the hit of 20, before its act. Each test gets its own hero, so the third test's hero starts on 50, not on 38.

                **Try this:** delete the constructor and make the field `private static readonly Hero _hero = new Hero(50);`. The first two tests still pass, but Healing_restores_health fails with `Actual: 23`: its hero is the one the second test already hit.
                """),
            new WorkedExample(
                "A static field leaks",
                """
                using Xunit;

                class Bag(int capacity)
                {
                    private readonly List<string> _items = [];

                    public int Count => _items.Count;

                    public bool Add(string item)
                    {
                        if (_items.Count >= capacity)
                        {
                            return false;
                        }

                        _items.Add(item);
                        return true;
                    }
                }

                public class LeakyBagTests
                {
                    private static readonly Bag SharedBag = new Bag(2);

                    [Fact]
                    public void Packing_a_rope_fills_a_slot()
                    {
                        SharedBag.Add("rope");

                        Assert.Equal(1, SharedBag.Count);
                    }

                    [Fact]
                    public void Packing_a_torch_fills_a_slot()
                    {
                        SharedBag.Add("torch");

                        Assert.Equal(1, SharedBag.Count);
                    }
                }

                public class BagTests
                {
                    private readonly Bag _bag = new Bag(2);

                    [Fact]
                    public void Packing_a_rope_fills_a_slot()
                    {
                        _bag.Add("rope");

                        Assert.Equal(1, _bag.Count);
                    }

                    [Fact]
                    public void Packing_a_torch_fills_a_slot()
                    {
                        _bag.Add("torch");

                        Assert.Equal(1, _bag.Count);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: LeakyBagTests.Packing_a_rope_fills_a_slot
                Failed: LeakyBagTests.Packing_a_torch_fills_a_slot
                    Assert.Equal() failed
                    Expected: 1
                    Actual:   2
                Passed: BagTests.Packing_a_rope_fills_a_slot
                Passed: BagTests.Packing_a_torch_fills_a_slot
                ```

                LeakyBagTests keeps one bag in a static field, made once for the whole class. The rope test packs a rope into it, and the torch test finds the rope still there. Run the torch test first, and the rope test would fail instead: which test fails depends on the order, which is the worst kind of bug to chase.

                BagTests sets its bag with a field initializer, which runs for every new object, so each test gets an empty bag of its own.

                **Try this:** swap the order of LeakyBagTests' two tests. Now the rope test is the one that fails.
                """),
            new WorkedExample(
                "Setup in several steps",
                """
                using Xunit;

                class Shop
                {
                    private readonly Dictionary<string, int> _prices = new();

                    public void Stock(string item, int price) => _prices[item] = price;

                    public int PriceOf(string item) => _prices[item];

                    public bool Sells(string item) => _prices.ContainsKey(item);
                }

                public class ShopTests
                {
                    private readonly Shop _shop;

                    public ShopTests()
                    {
                        _shop = new Shop();
                        _shop.Stock("rope", 3);
                        _shop.Stock("torch", 2);
                        _shop.Stock("potion", 15);
                    }

                    [Theory]
                    [InlineData("rope", 3)]
                    [InlineData("torch", 2)]
                    [InlineData("potion", 15)]
                    public void Each_item_has_its_price(string item, int price)
                    {
                        Assert.Equal(price, _shop.PriceOf(item));
                    }

                    [Fact]
                    public void The_shop_sells_only_what_it_stocks()
                    {
                        Assert.False(_shop.Sells("lute"));
                    }
                }
                """,
                """
                All four pass:

                ```text
                Passed: ShopTests.Each_item_has_its_price("rope", 3)
                Passed: ShopTests.Each_item_has_its_price("torch", 2)
                Passed: ShopTests.Each_item_has_its_price("potion", 15)
                Passed: ShopTests.The_shop_sells_only_what_it_stocks
                ```

                The setup takes four lines, so it lives in the constructor rather than a field initializer. The constructor runs four times: once for each row of the theory, and once for the fact.

                The tests read short and plain, because what they share is in one place, and the constructor is right at the top of the class where a reader looks first.

                **Try this:** add `_shop.Stock("lute", 9);` to the constructor. The_shop_sells_only_what_it_stocks fails at once: setup changes what every test starts from, so change it with care.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Xunit;

                public class CounterTests
                {
                    private int _hits;

                    [Fact]
                    public void First()
                    {
                        _hits++;
                        Assert.Equal(1, _hits);
                    }

                    [Fact]
                    public void Second()
                    {
                        _hits++;
                        Assert.Equal(1, _hits);
                    }
                }
                """,
                "What does the report say?",
                ["Both pass: each test has its own object, so each _hits starts at 0", "First passes and Second fails with Actual: 2", "Both fail", "First fails with Actual: 0"],
                0,
                "xUnit makes a new CounterTests for each test, and a new object's int field starts at 0."),
            new PredictQuestion(
                """
                using Xunit;

                public class CounterTests
                {
                    private static int _hits;

                    [Fact]
                    public void First()
                    {
                        _hits++;
                        Assert.Equal(1, _hits);
                    }

                    [Fact]
                    public void Second()
                    {
                        _hits++;
                        Assert.Equal(1, _hits);
                    }
                }
                """,
                "Now _hits is static. In Sharpen, which runs them in the order written, what does the report say?",
                ["First passes; Second fails with Expected: 1 and Actual: 2", "Both pass", "Both fail", "Second passes; First fails"],
                0,
                "A static field is shared by every object of the class, so the second test finds the first test's 1 and makes it 2."),
            new PredictQuestion(
                """
                public class ShopTests
                {
                    public ShopTests() { }

                    [Theory]
                    [InlineData(1)]
                    [InlineData(2)]
                    [InlineData(3)]
                    public void Rows(int row) { }

                    [Fact]
                    public void One() { }

                    [Fact]
                    public void Two() { }
                }
                """,
                "How many times does the constructor run when the tests run?",
                ["5", "1", "3", "2"],
                0,
                "One new object for every test: three rows of the theory and two facts."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.4.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Setup in one place",
                Prompt = """
                    Every test starts with the same line. Move it to setup: a field `private readonly Hero _hero;`, set in a constructor `public HeroTests()`, and use `_hero` in the tests. The report stays the same:

                    ```text
                    Passed: HeroTests.A_new_hero_has_full_health
                    Passed: HeroTests.A_hit_lowers_health
                    Passed: HeroTests.Healing_restores_health
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_new_hero_has_full_health()
                        {
                            Hero hero = new Hero(50);

                            Assert.Equal(50, hero.Health);
                        }

                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            Hero hero = new Hero(50);

                            hero.TakeHit(12);

                            Assert.Equal(38, hero.Health);
                        }

                        [Fact]
                        public void Healing_restores_health()
                        {
                            Hero hero = new Hero(50);
                            hero.TakeHit(20);

                            hero.Heal(5);

                            Assert.Equal(35, hero.Health);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.A_new_hero_has_full_health\nPassed: HeroTests.A_hit_lowers_health\nPassed: HeroTests.Healing_restores_health",
                MustContain = ["private readonly Hero _hero;", "public HeroTests()"],
                MustNotContain = ["Hero hero = new Hero(50);"],
                Hint = "The constructor has one line, _hero = new Hero(50);. In the tests, hero becomes _hero.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                    }

                    public class HeroTests
                    {
                        private readonly Hero _hero;

                        public HeroTests()
                        {
                            _hero = new Hero(50);
                        }

                        [Fact]
                        public void A_new_hero_has_full_health()
                        {
                            Assert.Equal(50, _hero.Health);
                        }

                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            _hero.TakeHit(12);

                            Assert.Equal(38, _hero.Health);
                        }

                        [Fact]
                        public void Healing_restores_health()
                        {
                            _hero.TakeHit(20);

                            _hero.Heal(5);

                            Assert.Equal(35, _hero.Health);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.8.e2",
                Tier = ExerciseTier.Core,
                Title = "A bag with a rope in it",
                Prompt = """
                    Write a class `Bag` with a primary constructor taking its capacity, `public IReadOnlyList<string> Items`, and `public bool Add(string item)`, which refuses when full. Then `BagTests`, whose constructor makes a bag of 2 and adds a rope, kept in `private readonly Bag _bag;`:

                    - `The_rope_is_in_the_bag`: Items contains the rope.
                    - `One_more_item_fits`: adding a torch gives back true.
                    - `A_third_item_does_not_fit`: with a torch added too, adding a map gives back false.

                    ```text
                    Passed: BagTests.The_rope_is_in_the_bag
                    Passed: BagTests.One_more_item_fits
                    Passed: BagTests.A_third_item_does_not_fit
                    ```
                    """,
                ExpectedOutput = "Passed: BagTests.The_rope_is_in_the_bag\nPassed: BagTests.One_more_item_fits\nPassed: BagTests.A_third_item_does_not_fit",
                MustContain = ["private readonly Bag _bag;", "public BagTests()", "_bag.Add(\"rope\");"],
                Hint = "The constructor: _bag = new Bag(2); then _bag.Add(\"rope\");. In the last test, adding the torch is that test's own arrange.",
                Solution = """
                    using Xunit;

                    class Bag(int capacity)
                    {
                        private readonly List<string> _items = [];

                        public IReadOnlyList<string> Items => _items;

                        public bool Add(string item)
                        {
                            if (_items.Count >= capacity)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }
                    }

                    public class BagTests
                    {
                        private readonly Bag _bag;

                        public BagTests()
                        {
                            _bag = new Bag(2);
                            _bag.Add("rope");
                        }

                        [Fact]
                        public void The_rope_is_in_the_bag()
                        {
                            Assert.Contains("rope", _bag.Items);
                        }

                        [Fact]
                        public void One_more_item_fits()
                        {
                            bool added = _bag.Add("torch");

                            Assert.True(added);
                        }

                        [Fact]
                        public void A_third_item_does_not_fit()
                        {
                            _bag.Add("torch");

                            bool added = _bag.Add("map");

                            Assert.False(added);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.8.e3",
                Tier = ExerciseTier.Core,
                Title = "A purse of 30",
                Prompt = """
                    Write a class `Purse` with a primary constructor taking its gold, a `Gold` property only it can set, `Spend(int amount)` and `Earn(int amount)`. Then `PurseTests`, whose constructor makes a purse of 30, kept in `private readonly Purse _purse;`:

                    ```text
                    Passed: PurseTests.Spending_takes_gold
                    Passed: PurseTests.Earning_adds_gold
                    Passed: PurseTests.Spending_everything_leaves_0
                    ```

                    Spend 12, and 18 is left; earn 7, and there's 37; spend 30, and there's 0.
                    """,
                ExpectedOutput = "Passed: PurseTests.Spending_takes_gold\nPassed: PurseTests.Earning_adds_gold\nPassed: PurseTests.Spending_everything_leaves_0",
                MustContain = ["private readonly Purse _purse;", "public PurseTests()"],
                Hint = "Each test starts with its own purse of 30, so earning 7 gives 37, whatever another test spent.",
                Solution = """
                    using Xunit;

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Spend(int amount) => Gold -= amount;

                        public void Earn(int amount) => Gold += amount;
                    }

                    public class PurseTests
                    {
                        private readonly Purse _purse;

                        public PurseTests()
                        {
                            _purse = new Purse(30);
                        }

                        [Fact]
                        public void Spending_takes_gold()
                        {
                            _purse.Spend(12);

                            Assert.Equal(18, _purse.Gold);
                        }

                        [Fact]
                        public void Earning_adds_gold()
                        {
                            _purse.Earn(7);

                            Assert.Equal(37, _purse.Gold);
                        }

                        [Fact]
                        public void Spending_everything_leaves_0()
                        {
                            _purse.Spend(30);

                            Assert.Equal(0, _purse.Gold);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Stop the leak",
                Prompt = """
                    The torch test fails with `Expected: 1` and `Actual: 2`: it finds the rope test's rope in the bag. Give each test a bag of its own, by making the field an ordinary readonly field, `_bag`, set by a field initializer:

                    ```text
                    Passed: BagTests.Packing_a_rope_fills_a_slot
                    Passed: BagTests.Packing_a_torch_fills_a_slot
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Bag(int capacity)
                    {
                        private readonly List<string> _items = [];

                        public int Count => _items.Count;

                        public bool Add(string item)
                        {
                            if (_items.Count >= capacity)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }
                    }

                    public class BagTests
                    {
                        private static readonly Bag SharedBag = new Bag(2);

                        [Fact]
                        public void Packing_a_rope_fills_a_slot()
                        {
                            SharedBag.Add("rope");

                            Assert.Equal(1, SharedBag.Count);
                        }

                        [Fact]
                        public void Packing_a_torch_fills_a_slot()
                        {
                            SharedBag.Add("torch");

                            Assert.Equal(1, SharedBag.Count);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: BagTests.Packing_a_rope_fills_a_slot\nPassed: BagTests.Packing_a_torch_fills_a_slot",
                MustContain = ["private readonly Bag _bag = new Bag(2);"],
                MustNotContain = ["static readonly Bag"],
                Hint = "Without static, the field belongs to each new BagTests object, and its initializer runs for every test.",
                Solution = """
                    using Xunit;

                    class Bag(int capacity)
                    {
                        private readonly List<string> _items = [];

                        public int Count => _items.Count;

                        public bool Add(string item)
                        {
                            if (_items.Count >= capacity)
                            {
                                return false;
                            }

                            _items.Add(item);
                            return true;
                        }
                    }

                    public class BagTests
                    {
                        private readonly Bag _bag = new Bag(2);

                        [Fact]
                        public void Packing_a_rope_fills_a_slot()
                        {
                            _bag.Add("rope");

                            Assert.Equal(1, _bag.Count);
                        }

                        [Fact]
                        public void Packing_a_torch_fills_a_slot()
                        {
                            _bag.Add("torch");

                            Assert.Equal(1, _bag.Count);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a quest of 3",
                Prompt = """
                    Without looking back, write a class `Quest` with a primary constructor taking its number of steps, a `Step` property only it can set, `Done`, and `Advance()`, which throws an InvalidOperationException when the quest is already done. Then `QuestTests`, whose constructor makes a quest of 3 steps:

                    - `A_new_quest_starts_at_step_0`.
                    - `Advancing_moves_one_step`.
                    - `The_last_step_finishes_it`: after two advances, a third one makes Done true.
                    - `Advancing_a_finished_quest_is_refused`: after three advances, a fourth throws.

                    ```text
                    Passed: QuestTests.A_new_quest_starts_at_step_0
                    Passed: QuestTests.Advancing_moves_one_step
                    Passed: QuestTests.The_last_step_finishes_it
                    Passed: QuestTests.Advancing_a_finished_quest_is_refused
                    ```
                    """,
                ExpectedOutput = "Passed: QuestTests.A_new_quest_starts_at_step_0\nPassed: QuestTests.Advancing_moves_one_step\nPassed: QuestTests.The_last_step_finishes_it\nPassed: QuestTests.Advancing_a_finished_quest_is_refused",
                MustContain = ["class Quest(int ", "public QuestTests()", "Assert.Throws<InvalidOperationException>("],
                Hint = "Advance checks Done first and throws, then Step++. In the last two tests, the earlier advances are each test's own arrange.",
                Solution = """
                    using Xunit;

                    class Quest(int steps)
                    {
                        public int Step { get; private set; }
                        public bool Done => Step == steps;

                        public void Advance()
                        {
                            if (Done)
                            {
                                throw new InvalidOperationException("The quest is already done.");
                            }

                            Step++;
                        }
                    }

                    public class QuestTests
                    {
                        private readonly Quest _quest;

                        public QuestTests()
                        {
                            _quest = new Quest(3);
                        }

                        [Fact]
                        public void A_new_quest_starts_at_step_0()
                        {
                            Assert.Equal(0, _quest.Step);
                        }

                        [Fact]
                        public void Advancing_moves_one_step()
                        {
                            _quest.Advance();

                            Assert.Equal(1, _quest.Step);
                        }

                        [Fact]
                        public void The_last_step_finishes_it()
                        {
                            _quest.Advance();
                            _quest.Advance();

                            _quest.Advance();

                            Assert.True(_quest.Done);
                        }

                        [Fact]
                        public void Advancing_a_finished_quest_is_refused()
                        {
                            _quest.Advance();
                            _quest.Advance();
                            _quest.Advance();

                            Assert.Throws<InvalidOperationException>(() => _quest.Advance());
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A stocked shop",
                Prompt = """
                    Write a class `Shop` with a private dictionary of prices, `Stock(string item, int price)`, which sets an item's price, and `public int Cost(string item, int count)`, the price times the count. Then `ShopTests`, whose constructor stocks rope at 3, torches at 2 and potions at 15:

                    - A theory, `Buying_costs_the_price_times_the_count(string item, int count, int cost)`, for 2 ropes, 5 torches and 1 potion.
                    - `Restocking_changes_the_price`: stock rope at 4, and one rope costs 4.

                    ```text
                    Passed: ShopTests.Buying_costs_the_price_times_the_count("rope", 2, 6)
                    Passed: ShopTests.Buying_costs_the_price_times_the_count("torch", 5, 10)
                    Passed: ShopTests.Buying_costs_the_price_times_the_count("potion", 1, 15)
                    Passed: ShopTests.Restocking_changes_the_price
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ShopTests.Buying_costs_the_price_times_the_count("rope", 2, 6)
                    Passed: ShopTests.Buying_costs_the_price_times_the_count("torch", 5, 10)
                    Passed: ShopTests.Buying_costs_the_price_times_the_count("potion", 1, 15)
                    Passed: ShopTests.Restocking_changes_the_price
                    """,
                MustContain = ["public ShopTests()", "[Theory]", ".Cost(item, count)"],
                Hint = "Stock is _prices[item] = price;. The constructor runs before every row too, so each row's shop is stocked fresh, and the restock in the last test can't change the rows' prices.",
                Solution = """
                    using Xunit;

                    class Shop
                    {
                        private readonly Dictionary<string, int> _prices = new();

                        public void Stock(string item, int price) => _prices[item] = price;

                        public int Cost(string item, int count) => _prices[item] * count;
                    }

                    public class ShopTests
                    {
                        private readonly Shop _shop;

                        public ShopTests()
                        {
                            _shop = new Shop();
                            _shop.Stock("rope", 3);
                            _shop.Stock("torch", 2);
                            _shop.Stock("potion", 15);
                        }

                        [Theory]
                        [InlineData("rope", 2, 6)]
                        [InlineData("torch", 5, 10)]
                        [InlineData("potion", 1, 15)]
                        public void Buying_costs_the_price_times_the_count(string item, int count, int cost)
                        {
                            Assert.Equal(cost, _shop.Cost(item, count));
                        }

                        [Fact]
                        public void Restocking_changes_the_price()
                        {
                            _shop.Stock("rope", 4);

                            Assert.Equal(4, _shop.Cost("rope", 1));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Only in this order",
                Prompt = """
                    Both tests pass, but only because Two_hits_add_up runs second and finds the hero the first test already hit. On a PC, where the order isn't promised, it could fail. Make each test stand alone: a fresh hero from a constructor, `public HeroTests()`, and Two_hits_add_up arranging its own first hit of 12 before its act:

                    ```text
                    Passed: HeroTests.A_hit_lowers_health
                    Passed: HeroTests.Two_hits_add_up
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        private static readonly Hero SharedHero = new Hero(50);

                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            SharedHero.TakeHit(12);

                            Assert.Equal(38, SharedHero.Health);
                        }

                        [Fact]
                        public void Two_hits_add_up()
                        {
                            SharedHero.TakeHit(12);

                            Assert.Equal(26, SharedHero.Health);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.A_hit_lowers_health\nPassed: HeroTests.Two_hits_add_up",
                MustContain = ["public HeroTests()"],
                MustNotContain = ["static"],
                Hint = "With its own hero, Two_hits_add_up needs both hits: the first in its arrange, the second as its act.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        private readonly Hero _hero;

                        public HeroTests()
                        {
                            _hero = new Hero(50);
                        }

                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            _hero.TakeHit(12);

                            Assert.Equal(38, _hero.Health);
                        }

                        [Fact]
                        public void Two_hits_add_up()
                        {
                            _hero.TakeHit(12);

                            _hero.TakeHit(12);

                            Assert.Equal(26, _hero.Health);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The party's setup",
                Prompt = """
                    Write a class `Party` with a private list of members, `public IReadOnlyList<string> Members`, `public string? Leader` (the first member, or null), `Leave(string name)`, and `Join(string name)`, which throws an InvalidOperationException when the name is already in the party or there are already 4 members. Then `PartyTests`, whose constructor makes a party, kept in `private readonly Party _party;`, and has Ayla and Bram join:

                    - `The_first_member_leads`: Ayla leads.
                    - `A_new_member_joins_at_the_end`: Cora joins, and the members are Ayla, Bram and Cora, in that order.
                    - `Leaving_passes_the_lead_on`: Ayla leaves, and Bram leads.
                    - `Nobody_joins_twice`: Bram joining again throws.
                    - `A_fifth_member_is_refused`: with Cora and Dain in too, Edda joining throws, and there are still 4 members.

                    ```text
                    Passed: PartyTests.The_first_member_leads
                    Passed: PartyTests.A_new_member_joins_at_the_end
                    Passed: PartyTests.Leaving_passes_the_lead_on
                    Passed: PartyTests.Nobody_joins_twice
                    Passed: PartyTests.A_fifth_member_is_refused
                    ```
                    """,
                ExpectedOutput = "Passed: PartyTests.The_first_member_leads\nPassed: PartyTests.A_new_member_joins_at_the_end\nPassed: PartyTests.Leaving_passes_the_lead_on\nPassed: PartyTests.Nobody_joins_twice\nPassed: PartyTests.A_fifth_member_is_refused",
                MustContain = ["public PartyTests()", "private readonly Party _party;", "Assert.Throws<InvalidOperationException>("],
                MustNotContain = ["static readonly Party"],
                Hint = "Join checks the name first, then the count, throwing for either. In A_fifth_member_is_refused, Cora and Dain joining is that test's own arrange.",
                Solution = """
                    using Xunit;

                    class Party
                    {
                        private readonly List<string> _members = [];

                        public IReadOnlyList<string> Members => _members;
                        public string? Leader => _members.Count > 0 ? _members[0] : null;

                        public void Join(string name)
                        {
                            if (_members.Contains(name))
                            {
                                throw new InvalidOperationException($"{name} is already in the party.");
                            }

                            if (_members.Count >= 4)
                            {
                                throw new InvalidOperationException("The party is full.");
                            }

                            _members.Add(name);
                        }

                        public void Leave(string name) => _members.Remove(name);
                    }

                    public class PartyTests
                    {
                        private readonly Party _party;

                        public PartyTests()
                        {
                            _party = new Party();
                            _party.Join("Ayla");
                            _party.Join("Bram");
                        }

                        [Fact]
                        public void The_first_member_leads()
                        {
                            Assert.Equal("Ayla", _party.Leader);
                        }

                        [Fact]
                        public void A_new_member_joins_at_the_end()
                        {
                            _party.Join("Cora");

                            string[] expected = ["Ayla", "Bram", "Cora"];
                            Assert.Equal(expected, _party.Members);
                        }

                        [Fact]
                        public void Leaving_passes_the_lead_on()
                        {
                            _party.Leave("Ayla");

                            Assert.Equal("Bram", _party.Leader);
                        }

                        [Fact]
                        public void Nobody_joins_twice()
                        {
                            Assert.Throws<InvalidOperationException>(() => _party.Join("Bram"));
                        }

                        [Fact]
                        public void A_fifth_member_is_refused()
                        {
                            _party.Join("Cora");
                            _party.Join("Dain");

                            Assert.Throws<InvalidOperationException>(() => _party.Join("Edda"));

                            Assert.Equal(4, _party.Members.Count);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.4.8.d1",
                Prompt = """
                    This won't build: **CS0542**, 'HeroTests': member names cannot be the same as their enclosing type, and **CS0191**, which says a readonly field can only be assigned in a constructor or an initializer. Both come from one word. Fix it so the report says:

                    ```text
                    Passed: HeroTests.A_hit_lowers_health
                    ```
                    """,
                BrokenCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        private readonly Hero _hero;

                        public void HeroTests()
                        {
                            _hero = new Hero(50);
                        }

                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            _hero.TakeHit(12);

                            Assert.Equal(38, _hero.Health);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: HeroTests.A_hit_lowers_health",
                Hint = "A constructor has no return type at all, not even void (lesson 2.4.1).",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    public class HeroTests
                    {
                        private readonly Hero _hero;

                        public HeroTests()
                        {
                            _hero = new Hero(50);
                        }

                        [Fact]
                        public void A_hit_lowers_health()
                        {
                            _hero.TakeHit(12);

                            Assert.Equal(38, _hero.Health);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Where does an xUnit test class's setup go?",
                null,
                ["In its constructor, which runs before every test", "In a method called Setup, which runs once", "In the first test, which the others rely on", "In a static field"],
                0,
                "xUnit makes a new object of the test class for each test, so the constructor is the setup for every test."),
            new QuizQuestion(
                "One test hits _hero for 12. Why does the next test still see 50?",
                null,
                ["It runs on a new test object, whose constructor made a new hero", "The runner heals the hero between tests", "Fields are reset to their old values after each test", "It doesn't: it sees 38"],
                0,
                "Each test gets a fresh object of the test class, and with it a fresh hero."),
            new QuizQuestion(
                "Why should test state never live in a static field?",
                null,
                ["A static field is shared by every test, so one test's changes leak into the next", "Static fields can't hold objects", "Tests can't read static fields", "Static fields make tests slower"],
                0,
                "The field belongs to the class, not to any one test object, so it's made once and shared."),
            new QuizQuestion(
                "A test passes only when another test runs before it. What's wrong?",
                null,
                ["It depends on order, which xUnit on a PC doesn't promise, so it can fail for no visible reason", "Nothing, as long as it passes in Sharpen", "The first test is too long", "It should be a theory"],
                0,
                "Every test must stand alone. Arrange what it needs inside it, or in the constructor."),
            new QuizQuestion(
                "A test class has two facts and a theory with three rows. How many times does its constructor run?",
                null,
                ["5", "1", "2", "3"],
                0,
                "One new object for every test, and every row of a theory is a test."),
        ],
        RecapCards =
        [
            new RecapCard("4.4.8.c1", "What is test setup in xUnit?", "The test class's constructor, which prepares what every test needs. xUnit makes a new object of the class for each test, so it runs before each one."),
            new RecapCard("4.4.8.c2", "Why does every test get a fresh object?", "So tests are independent: each starts from the same clean place, and any test can run alone, in any order."),
            new RecapCard("4.4.8.c3", "Why never a static field for test state?", "It's shared by every test, so what one test does leaks into the next, and results depend on the order."),
            new RecapCard("4.4.8.c4", "Constructor or field initializer?", "A field initializer for one line, such as private readonly Hero _hero = new Hero(50);. The constructor when setup takes several steps."),
        ],
    };

    private static LessonContent WhatToTest() => new()
    {
        LessonId = "4.4.9",
        Concept = """
            You can't test every value. Damage.Hit takes two ints, and there are billions of pairs. You don't need to: bugs aren't spread evenly through code. They gather in a few places, and good tests go where the bugs are.

            **What to test, in order:**

            1. The **happy path**: the usual way through the code, when everything goes as expected. A hit through some armour; a purchase you can afford.
            2. The edges (lesson 1.19.5): 0, 1, the limit itself, one either side of it, an empty list. Off-by-one errors live here.
            3. The refusals: every bad value the code turns away, with Assert.Throws (lesson 4.4.7), and every false from a Try method.
            4. Every bug you fix.

            That last one has a name. A **regression test** is a test written for a bug you fixed, so that if the bug ever comes back, the test fails. Write it before the fix. It does what the bug report describes, so it reproduces the bug (lesson 4.3.2), and it fails. Then fix the code, watch it pass, and keep it for good.

            **Why you'd want it.** Ten tests chosen this way catch more bugs than a hundred chosen at random. And with a regression test for every fix, a bug that's fixed stays fixed: it can't creep back in unnoticed as a regression (lesson 4.3.10).

            Think of a bridge inspector. She doesn't check every plank. She checks where bridges fail: the ends, the joints, the middle under the heaviest load, and every spot that was ever repaired.

            **Choosing the cases.** The rule: a potion heals 25, but never above the most.

            ```
            [Theory]
            [InlineData(40, 65)]
            [InlineData(75, 100)]
            [InlineData(90, 100)]
            [InlineData(100, 100)]
            public void A_potion_heals_25_up_to_100(int health, int expected)
            {
                Assert.Equal(expected, Potion.Heal(health, 100, 25));
            }
            ```

            - 40 becomes 65: the happy path.
            - 75 becomes 100: healing that lands exactly on the most, the edge.
            - 90 becomes 100: healing that would have gone over.
            - 100 stays 100: already at the most.

            Rows for 30, 40, 50 and 60 would test the same thing four times, and miss the edge altogether.

            **What not to test:**

            - .NET itself. List.Add works: test what your code does with it.
            - Private methods, directly. Test them through the public methods that use them, so you're free to rewrite the inside.
            - How the code does it. Test what it gives back and what it changes, not which steps it takes. Tests that check what, not how, keep passing when you refactor (lesson 1.19.4).
            - Printing. Keep rules in methods that give back values, and test those (lesson 4.4.1).

            **The rules:**

            1. One test for the happy path.
            2. Tests at every edge: the limit, either side of it, 0 and empty.
            3. A test for every refusal.
            4. For every bug: a failing test first, then the fix, then keep the test.
            5. Test through public methods, by what they give back or change.

            **Common mistakes:**

            - Only the happy path. That's the one case that almost always works.
            - Fixing a bug without a regression test, so nothing stops it coming back.
            - Writing the regression test after the fix. You never saw it fail, so you don't know it would catch the bug.
            - Plenty of rows from the middle, and none at the edges.
            """,
        UnderTheHood = """
            **Groups of values.** The values a rule takes fall into groups that behave the same way. For the potion, every health from 0 to 75 gets the full 25; every health from 75 to 100 ends on 100. One test from inside each group, plus tests where the groups meet, covers the rule. Testers call the groups equivalence classes.

            **Why edges.** An edge is where code writes `<` or `<=`, `>` or `>=`, and where a loop starts and stops. Each of those can be out by one, and only a test right at the edge can tell which way it went.

            **Coverage.** Tools on a PC can show which lines of your code the tests ran, which is called code coverage. A line no test runs is a line no test checks. But coverage can't tell whether the asserts were any good: a test that runs every line and asserts nothing has full coverage, and catches nothing.

            **Debugging a failing test.** Run tests doesn't stop at breakpoints. To step through a failing test, copy its arrange and act into top-level statements, put a breakpoint on the act, and Run that instead. The regression test then tells you when the fix works.
            """,
        Words =
        [
            new GlossaryWord("happy path", "The usual way through a piece of code, when everything goes as expected and nothing is refused."),
        ],
        Examples =
        [
            new WorkedExample(
                "Cases chosen for a reason",
                """
                using Xunit;

                static class Potion
                {
                    public static int Heal(int health, int maxHealth, int amount)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(amount);
                        return Math.Min(maxHealth, health + amount);
                    }
                }

                public class PotionTests
                {
                    [Theory]
                    [InlineData(40, 65)]
                    [InlineData(75, 100)]
                    [InlineData(90, 100)]
                    [InlineData(100, 100)]
                    public void A_potion_heals_25_up_to_100(int health, int expected)
                    {
                        Assert.Equal(expected, Potion.Heal(health, 100, 25));
                    }

                    [Fact]
                    public void A_negative_potion_is_refused()
                    {
                        Assert.Throws<ArgumentOutOfRangeException>(() => Potion.Heal(40, 100, -25));
                    }
                }
                """,
                """
                All five pass:

                ```text
                Passed: PotionTests.A_potion_heals_25_up_to_100(40, 65)
                Passed: PotionTests.A_potion_heals_25_up_to_100(75, 100)
                Passed: PotionTests.A_potion_heals_25_up_to_100(90, 100)
                Passed: PotionTests.A_potion_heals_25_up_to_100(100, 100)
                Passed: PotionTests.A_negative_potion_is_refused
                ```

                The happy path, three edges and a refusal: five tests that between them pin the rule down. Each row was chosen because a particular mistake would fail it. Forget the Math.Min, and the last two rows fail. Limit the health before adding, as lesson 4.4.1's bug did, and the last two fail again. Lose the check, and the refusal fails.

                **Try this:** change `Math.Min(maxHealth, health + amount)` to `Math.Min(maxHealth - 1, health + amount)`. Which rows catch it? The happy path doesn't.
                """),
            new WorkedExample(
                "A regression test, before the fix",
                """
                using Xunit;

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public void Spend(int amount) => Gold -= amount;

                    public void Earn(int amount) => Gold += amount;
                }

                class QuestBoard(Purse purse)
                {
                    private const int Deposit = 10;
                    private readonly List<string> _quests = [];

                    public void Accept(string quest)
                    {
                        purse.Spend(Deposit);
                        _quests.Add(quest);
                    }

                    public void Abandon(string quest)
                    {
                        _quests.Remove(quest);
                        purse.Spend(Deposit);
                    }
                }

                public class QuestBoardTests
                {
                    [Fact]
                    public void Accepting_a_quest_takes_the_deposit()
                    {
                        Purse purse = new Purse(15);
                        QuestBoard board = new QuestBoard(purse);

                        board.Accept("The drowned bell");

                        Assert.Equal(5, purse.Gold);
                    }

                    [Fact]
                    public void Abandoning_a_quest_gives_the_deposit_back()
                    {
                        Purse purse = new Purse(15);
                        QuestBoard board = new QuestBoard(purse);
                        board.Accept("The drowned bell");

                        board.Abandon("The drowned bell");

                        Assert.Equal(15, purse.Gold);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: QuestBoardTests.Accepting_a_quest_takes_the_deposit
                Failed: QuestBoardTests.Abandoning_a_quest_gives_the_deposit_back
                    Assert.Equal() failed
                    Expected: 15
                    Actual:   -5
                ```

                This is the quest board from lesson 4.3.10, before its fix. The bug report said abandoning a quest loses gold, so the regression test does exactly what the player did: accept, then abandon. It fails, which proves it catches the bug.

                Now the fix: in Abandon, `purse.Spend(Deposit);` should be `purse.Earn(Deposit);`. Run the tests again, and both pass. The regression test stays in the file from now on. If anyone ever brings the bug back, it fails, and its name says exactly what broke.

                **Try this:** make the fix and run it. Then put the bug back on purpose, and watch the test catch it.
                """),
            new WorkedExample(
                "What it does, not how",
                """
                using Xunit;

                class Leaderboard
                {
                    private readonly List<(string Name, int Score)> _scores = [];

                    public void Add(string name, int score) => _scores.Add((name, score));

                    public List<string> Top(int count) =>
                        _scores.OrderByDescending(entry => entry.Score).Take(count).Select(entry => entry.Name).ToList();
                }

                public class LeaderboardTests
                {
                    [Fact]
                    public void The_best_score_comes_first()
                    {
                        Leaderboard board = new Leaderboard();
                        board.Add("Ayla", 50);
                        board.Add("Bram", 80);

                        List<string> top = board.Top(2);

                        string[] expected = ["Bram", "Ayla"];
                        Assert.Equal(expected, top);
                    }

                    [Fact]
                    public void Asking_for_more_than_there_are_gives_them_all()
                    {
                        Leaderboard board = new Leaderboard();
                        board.Add("Ayla", 50);

                        List<string> top = board.Top(5);

                        Assert.Single(top);
                    }
                }
                """,
                """
                Both pass:

                ```text
                Passed: LeaderboardTests.The_best_score_comes_first
                Passed: LeaderboardTests.Asking_for_more_than_there_are_gives_them_all
                ```

                The tests only look at what Top gives back. They don't know that it keeps tuples in a list, or that it uses OrderByDescending and Take (lesson 3.8.8). So the inside can be rewritten, with a loop, or a list kept sorted as scores arrive, and as long as the answers stay the same, the tests keep passing. That's what makes refactoring safe.

                The second test is an edge: asking for five from a board of one.

                **Try this:** rewrite Top's inside as a query (lesson 3.8.10): `(from entry in _scores orderby entry.Score descending select entry.Name).Take(count).ToList()`. Run the tests: they pass without a single change, because the answers didn't change.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                static class Level
                {
                    public static int For(int xp) => xp / 100 + 1;
                }
                """,
                "Someone might write `>` where `>=` belongs in a rule like this. Which pair of rows best tests the edge between levels 1 and 2?",
                ["99 XP is level 1, and 100 XP is level 2", "10 XP is level 1, and 500 XP is level 6", "0 XP is level 1, and 50 XP is level 1", "1000 XP is level 11, and 2000 XP is level 21"],
                0,
                "The edge is where level 1 ends and level 2 begins: 99 and 100, one either side. The others are all safely inside a level."),
            new PredictQuestion(
                """
                // Bug 7: burning a torch for longer than its fuel leaves it on negative fuel.
                """,
                "What should you write first?",
                ["A test that burns a torch for longer than its fuel and expects 0, and see it fail", "The fix, then a test", "The fix, and no test, since the bug is gone", "A test that burns for exactly its fuel"],
                0,
                "A regression test written first reproduces the bug, so you see it fail. After the fix, it passes, and it guards against the bug for good."),
            new PredictQuestion(
                """
                [Fact]
                public void Add_puts_the_item_in_the_list()
                {
                    List<string> items = [];

                    items.Add("rope");

                    Assert.Single(items);
                }
                """,
                "What's wrong with this test?",
                ["It tests .NET's own List, not any code of yours", "It needs a theory", "It has no act", "Nothing"],
                0,
                "List.Add works. Tests are for the rules your own code adds."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.4.9.e1",
                Tier = ExerciseTier.Core,
                Title = "The happy path and the edges",
                Prompt = """
                    Write a static class `Potion` with `Heal(int health, int maxHealth, int amount)`, which never heals above maxHealth, and `PotionTests` with a theory, `A_potion_heals_25_up_to_100(int health, int expected)`, calling Heal with a most of 100 and 25 healing. Its rows: the happy path, landing exactly on 100, going over, and already full:

                    ```text
                    Passed: PotionTests.A_potion_heals_25_up_to_100(40, 65)
                    Passed: PotionTests.A_potion_heals_25_up_to_100(75, 100)
                    Passed: PotionTests.A_potion_heals_25_up_to_100(90, 100)
                    Passed: PotionTests.A_potion_heals_25_up_to_100(100, 100)
                    ```
                    """,
                ExpectedOutput = "Passed: PotionTests.A_potion_heals_25_up_to_100(40, 65)\nPassed: PotionTests.A_potion_heals_25_up_to_100(75, 100)\nPassed: PotionTests.A_potion_heals_25_up_to_100(90, 100)\nPassed: PotionTests.A_potion_heals_25_up_to_100(100, 100)",
                MustContain = ["[Theory]", "[InlineData(75, 100)]", "[InlineData(100, 100)]", "Potion.Heal(health, 100, 25)"],
                Hint = "Each row is the health and the expected result. The method's assert: Assert.Equal(expected, Potion.Heal(health, 100, 25));.",
                Solution = """
                    using Xunit;

                    static class Potion
                    {
                        public static int Heal(int health, int maxHealth, int amount) => Math.Min(maxHealth, health + amount);
                    }

                    public class PotionTests
                    {
                        [Theory]
                        [InlineData(40, 65)]
                        [InlineData(75, 100)]
                        [InlineData(90, 100)]
                        [InlineData(100, 100)]
                        public void A_potion_heals_25_up_to_100(int health, int expected)
                        {
                            Assert.Equal(expected, Potion.Heal(health, 100, 25));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.9.e2",
                Tier = ExerciseTier.Core,
                Title = "The missing edge",
                Prompt = """
                    You can buy something when your gold covers its price. The theory only has a row well above the price and a row well below it, and both pass. Add the edge, gold exactly equal to the price, as `[InlineData(10, 10, true)]`. It fails: fix CanAfford.

                    ```text
                    Passed: ShopTests.You_can_buy_what_your_gold_covers(50, 10, true)
                    Passed: ShopTests.You_can_buy_what_your_gold_covers(5, 10, false)
                    Passed: ShopTests.You_can_buy_what_your_gold_covers(10, 10, true)
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Shop
                    {
                        public static bool CanAfford(int gold, int price) => gold > price;
                    }

                    public class ShopTests
                    {
                        [Theory]
                        [InlineData(50, 10, true)]
                        [InlineData(5, 10, false)]
                        public void You_can_buy_what_your_gold_covers(int gold, int price, bool canAfford)
                        {
                            Assert.Equal(canAfford, Shop.CanAfford(gold, price));
                        }
                    }
                    """,
                ExpectedOutput = "Passed: ShopTests.You_can_buy_what_your_gold_covers(50, 10, true)\nPassed: ShopTests.You_can_buy_what_your_gold_covers(5, 10, false)\nPassed: ShopTests.You_can_buy_what_your_gold_covers(10, 10, true)",
                MustContain = ["[InlineData(10, 10, true)]"],
                MustNotContain = ["gold > price"],
                Hint = "With 10 gold and a price of 10, is 10 > 10? Covering the price includes matching it exactly.",
                Solution = """
                    using Xunit;

                    static class Shop
                    {
                        public static bool CanAfford(int gold, int price) => gold >= price;
                    }

                    public class ShopTests
                    {
                        [Theory]
                        [InlineData(50, 10, true)]
                        [InlineData(5, 10, false)]
                        [InlineData(10, 10, true)]
                        public void You_can_buy_what_your_gold_covers(int gold, int price, bool canAfford)
                        {
                            Assert.Equal(canAfford, Shop.CanAfford(gold, price));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Edges and a refusal",
                Prompt = """
                    Write a static class `Level` with `For(int xp)`: every 100 XP is a level, starting from 1, and negative XP is refused with ThrowIfNegative. Then `LevelTests` with a theory, `Every_100_XP_is_a_level(int xp, int level)`, with rows at both edges of levels 1 and 2, and a fact, `Negative_XP_is_refused`, for -1:

                    ```text
                    Passed: LevelTests.Every_100_XP_is_a_level(0, 1)
                    Passed: LevelTests.Every_100_XP_is_a_level(99, 1)
                    Passed: LevelTests.Every_100_XP_is_a_level(100, 2)
                    Passed: LevelTests.Every_100_XP_is_a_level(199, 2)
                    Passed: LevelTests.Every_100_XP_is_a_level(200, 3)
                    Passed: LevelTests.Negative_XP_is_refused
                    ```
                    """,
                ExpectedOutput = "Passed: LevelTests.Every_100_XP_is_a_level(0, 1)\nPassed: LevelTests.Every_100_XP_is_a_level(99, 1)\nPassed: LevelTests.Every_100_XP_is_a_level(100, 2)\nPassed: LevelTests.Every_100_XP_is_a_level(199, 2)\nPassed: LevelTests.Every_100_XP_is_a_level(200, 3)\nPassed: LevelTests.Negative_XP_is_refused",
                MustContain = ["ThrowIfNegative(xp)", "[InlineData(199, 2)]", "Assert.Throws<ArgumentOutOfRangeException>("],
                Hint = "For has two lines: the check, then return xp / 100 + 1;. A method with a body is needed for that, not =>.",
                Solution = """
                    using Xunit;

                    static class Level
                    {
                        public static int For(int xp)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(xp);
                            return xp / 100 + 1;
                        }
                    }

                    public class LevelTests
                    {
                        [Theory]
                        [InlineData(0, 1)]
                        [InlineData(99, 1)]
                        [InlineData(100, 2)]
                        [InlineData(199, 2)]
                        [InlineData(200, 3)]
                        public void Every_100_XP_is_a_level(int xp, int level)
                        {
                            Assert.Equal(level, Level.For(xp));
                        }

                        [Fact]
                        public void Negative_XP_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Level.For(-1));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Bug 7: the test comes first",
                Prompt = """
                    A player reports bug 7, in the comment at the top. Don't fix it yet. Write the regression test first: `A_torch_never_burns_below_0`, which burns a torch of 10 for 25 turns and asserts its fuel is 0. Run the tests. Yours should fail, proving it catches the bug:

                    ```text
                    Passed: TorchTests.Burning_uses_fuel
                    Failed: TorchTests.A_torch_never_burns_below_0
                    ```

                    Under the failure, the report shows `Actual: -15`, which is the bug, caught.
                    """,
                StarterCode = """
                    // Bug 7: burning a torch for longer than its fuel leaves it on negative fuel.
                    using Xunit;

                    class Torch(int fuel)
                    {
                        public int Fuel { get; private set; } = fuel;

                        public void Burn(int turns) => Fuel -= turns;
                    }

                    public class TorchTests
                    {
                        [Fact]
                        public void Burning_uses_fuel()
                        {
                            Torch torch = new Torch(10);

                            torch.Burn(3);

                            Assert.Equal(7, torch.Fuel);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: TorchTests.Burning_uses_fuel\nFailed: TorchTests.A_torch_never_burns_below_0",
                MustContain = ["public void A_torch_never_burns_below_0()", ".Burn(25)", "Assert.Equal(0, "],
                MustNotContain = ["Math.Max"],
                Hint = "The test is an ordinary arrange, act, assert, below the first one. It's meant to fail: that's how you know it tests the bug.",
                Solution = """
                    // Bug 7: burning a torch for longer than its fuel leaves it on negative fuel.
                    using Xunit;

                    class Torch(int fuel)
                    {
                        public int Fuel { get; private set; } = fuel;

                        public void Burn(int turns) => Fuel -= turns;
                    }

                    public class TorchTests
                    {
                        [Fact]
                        public void Burning_uses_fuel()
                        {
                            Torch torch = new Torch(10);

                            torch.Burn(3);

                            Assert.Equal(7, torch.Fuel);
                        }

                        [Fact]
                        public void A_torch_never_burns_below_0()
                        {
                            Torch torch = new Torch(10);

                            torch.Burn(25);

                            Assert.Equal(0, torch.Fuel);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.9.e5",
                Tier = ExerciseTier.Core,
                Title = "Bug 7: now the fix",
                Prompt = """
                    The regression test fails, so it catches the bug. Now fix Burn, so fuel never goes below 0, and leave both tests exactly as they are:

                    ```text
                    Passed: TorchTests.Burning_uses_fuel
                    Passed: TorchTests.A_torch_never_burns_below_0
                    ```
                    """,
                StarterCode = """
                    // Bug 7: burning a torch for longer than its fuel leaves it on negative fuel.
                    using Xunit;

                    class Torch(int fuel)
                    {
                        public int Fuel { get; private set; } = fuel;

                        public void Burn(int turns) => Fuel -= turns;
                    }

                    public class TorchTests
                    {
                        [Fact]
                        public void Burning_uses_fuel()
                        {
                            Torch torch = new Torch(10);

                            torch.Burn(3);

                            Assert.Equal(7, torch.Fuel);
                        }

                        [Fact]
                        public void A_torch_never_burns_below_0()
                        {
                            Torch torch = new Torch(10);

                            torch.Burn(25);

                            Assert.Equal(0, torch.Fuel);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: TorchTests.Burning_uses_fuel\nPassed: TorchTests.A_torch_never_burns_below_0",
                MustContain = ["Assert.Equal(7, torch.Fuel);", "Assert.Equal(0, torch.Fuel);", "Math.Max"],
                Hint = "Fuel = Math.Max(0, Fuel - turns);. Both tests pass, and the second one stays for good.",
                Solution = """
                    // Bug 7: burning a torch for longer than its fuel leaves it on negative fuel.
                    using Xunit;

                    class Torch(int fuel)
                    {
                        public int Fuel { get; private set; } = fuel;

                        public void Burn(int turns) => Fuel = Math.Max(0, Fuel - turns);
                    }

                    public class TorchTests
                    {
                        [Fact]
                        public void Burning_uses_fuel()
                        {
                            Torch torch = new Torch(10);

                            torch.Burn(3);

                            Assert.Equal(7, torch.Fuel);
                        }

                        [Fact]
                        public void A_torch_never_burns_below_0()
                        {
                            Torch torch = new Torch(10);

                            torch.Burn(25);

                            Assert.Equal(0, torch.Fuel);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the leaderboard",
                Prompt = """
                    Without looking back, write a class `Leaderboard` with `Add(string name, int score)` and `public List<string> Top(int count)`: the names of the best scores, highest first, at most count of them, with tied scores kept in the order they were added. Then `LeaderboardTests`, testing only what Top gives back:

                    - `The_best_score_comes_first`: Ayla 50, Bram 80, Cora 95. The top 1 is a single name, Cora.
                    - `Ties_keep_the_order_they_were_added`: Ayla 70, then Bram 70. The top 2 are Ayla, then Bram.
                    - `Asking_for_more_than_there_are_gives_them_all`: Ayla 50 and Bram 80. The top 5 has 2 names.
                    - `An_empty_board_has_no_top`: the top 3 of a new board is empty.

                    ```text
                    Passed: LeaderboardTests.The_best_score_comes_first
                    Passed: LeaderboardTests.Ties_keep_the_order_they_were_added
                    Passed: LeaderboardTests.Asking_for_more_than_there_are_gives_them_all
                    Passed: LeaderboardTests.An_empty_board_has_no_top
                    ```
                    """,
                ExpectedOutput = "Passed: LeaderboardTests.The_best_score_comes_first\nPassed: LeaderboardTests.Ties_keep_the_order_they_were_added\nPassed: LeaderboardTests.Asking_for_more_than_there_are_gives_them_all\nPassed: LeaderboardTests.An_empty_board_has_no_top",
                MustContain = ["public List<string> Top(int count)", "Assert.Single(", "Assert.Empty("],
                Hint = "OrderByDescending is a stable sort (lesson 3.8.4), so ties keep their order. Then Take(count), Select the names, and ToList.",
                Solution = """
                    using Xunit;

                    class Leaderboard
                    {
                        private readonly List<(string Name, int Score)> _scores = [];

                        public void Add(string name, int score) => _scores.Add((name, score));

                        public List<string> Top(int count) =>
                            _scores.OrderByDescending(entry => entry.Score).Take(count).Select(entry => entry.Name).ToList();
                    }

                    public class LeaderboardTests
                    {
                        [Fact]
                        public void The_best_score_comes_first()
                        {
                            Leaderboard board = new Leaderboard();
                            board.Add("Ayla", 50);
                            board.Add("Bram", 80);
                            board.Add("Cora", 95);

                            List<string> top = board.Top(1);

                            string best = Assert.Single(top);
                            Assert.Equal("Cora", best);
                        }

                        [Fact]
                        public void Ties_keep_the_order_they_were_added()
                        {
                            Leaderboard board = new Leaderboard();
                            board.Add("Ayla", 70);
                            board.Add("Bram", 70);

                            List<string> top = board.Top(2);

                            string[] expected = ["Ayla", "Bram"];
                            Assert.Equal(expected, top);
                        }

                        [Fact]
                        public void Asking_for_more_than_there_are_gives_them_all()
                        {
                            Leaderboard board = new Leaderboard();
                            board.Add("Ayla", 50);
                            board.Add("Bram", 80);

                            List<string> top = board.Top(5);

                            Assert.Equal(2, top.Count);
                        }

                        [Fact]
                        public void An_empty_board_has_no_top()
                        {
                            Leaderboard board = new Leaderboard();

                            List<string> top = board.Top(3);

                            Assert.Empty(top);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The inn's price",
                Prompt = """
                    A night at the inn is 1 gold, and every 7th night is free. A stay of 0 nights or fewer is refused with ThrowIfNegativeOrZero. Write a static class `Inn` with `PriceFor(int nights)`, and `InnTests` with a theory, `Every_7th_night_is_free(int nights, int price)`, for 1, 6, 7, 8 and 14 nights, and a fact, `A_stay_of_0_nights_is_refused`. Work each price out by hand first:

                    ```text
                    Passed: InnTests.Every_7th_night_is_free(1, 1)
                    Passed: InnTests.Every_7th_night_is_free(6, 6)
                    Passed: InnTests.Every_7th_night_is_free(7, 6)
                    Passed: InnTests.Every_7th_night_is_free(8, 7)
                    Passed: InnTests.Every_7th_night_is_free(14, 12)
                    Passed: InnTests.A_stay_of_0_nights_is_refused
                    ```
                    """,
                ExpectedOutput = "Passed: InnTests.Every_7th_night_is_free(1, 1)\nPassed: InnTests.Every_7th_night_is_free(6, 6)\nPassed: InnTests.Every_7th_night_is_free(7, 6)\nPassed: InnTests.Every_7th_night_is_free(8, 7)\nPassed: InnTests.Every_7th_night_is_free(14, 12)\nPassed: InnTests.A_stay_of_0_nights_is_refused",
                MustContain = ["ThrowIfNegativeOrZero(nights)", "[InlineData(7, 6)]", "[InlineData(14, 12)]", "Assert.Throws<ArgumentOutOfRangeException>("],
                Hint = "The free nights are nights / 7, so the price is nights - nights / 7. The rows at 6, 7 and 8 sit on the edge of the first free night.",
                Solution = """
                    using Xunit;

                    static class Inn
                    {
                        public static int PriceFor(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    public class InnTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(8, 7)]
                        [InlineData(14, 12)]
                        public void Every_7th_night_is_free(int nights, int price)
                        {
                            Assert.Equal(price, Inn.PriceFor(nights));
                        }

                        [Fact]
                        public void A_stay_of_0_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Inn.PriceFor(0));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The loot splitter",
                Prompt = """
                    A party shares its loot: everyone gets an equal share of whole coins, and any coins left over go one each to the first in line. Write a static class `Loot` with `public static int[] Split(int gold, int people)`, which refuses 0 people or fewer with ThrowIfNegativeOrZero. Then `LootTests`, covering the happy path, the edges, the refusal, and a regression test for a bug the last version had (bug 12: 2 gold between 3 people gave 1 each, making a coin out of nothing):

                    - `An_even_haul_is_shared_equally`: 12 between 3 is 4, 4, 4.
                    - `Leftover_coins_go_to_the_first_in_line`: 10 between 3 is 4, 3, 3.
                    - `Nothing_shares_as_nothing`: 0 between 2 is 0, 0.
                    - `Two_gold_between_three_makes_no_new_coins`: 2 between 3 is 1, 1, 0.
                    - `The_shares_always_add_up_to_the_haul`: the shares of 100 between 7, added up with Sum, make 100.
                    - `Sharing_between_nobody_is_refused`: 10 between 0 throws.

                    ```text
                    Passed: LootTests.An_even_haul_is_shared_equally
                    Passed: LootTests.Leftover_coins_go_to_the_first_in_line
                    Passed: LootTests.Nothing_shares_as_nothing
                    Passed: LootTests.Two_gold_between_three_makes_no_new_coins
                    Passed: LootTests.The_shares_always_add_up_to_the_haul
                    Passed: LootTests.Sharing_between_nobody_is_refused
                    ```
                    """,
                ExpectedOutput = "Passed: LootTests.An_even_haul_is_shared_equally\nPassed: LootTests.Leftover_coins_go_to_the_first_in_line\nPassed: LootTests.Nothing_shares_as_nothing\nPassed: LootTests.Two_gold_between_three_makes_no_new_coins\nPassed: LootTests.The_shares_always_add_up_to_the_haul\nPassed: LootTests.Sharing_between_nobody_is_refused",
                MustContain = ["public static int[] Split(int gold, int people)", "ThrowIfNegativeOrZero(people)", "Loot.Split(2, 3)", ".Sum()", "Assert.Throws<ArgumentOutOfRangeException>("],
                Hint = "Each share is gold / people, plus 1 for the first gold % people people: shares[i] = gold / people + (i < gold % people ? 1 : 0);. Compare a whole array with int[] expected = [4, 3, 3]; then Assert.Equal(expected, Loot.Split(10, 3));.",
                Solution = """
                    using Xunit;

                    static class Loot
                    {
                        public static int[] Split(int gold, int people)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(people);
                            int[] shares = new int[people];
                            for (int i = 0; i < people; i++)
                            {
                                shares[i] = gold / people + (i < gold % people ? 1 : 0);
                            }

                            return shares;
                        }
                    }

                    public class LootTests
                    {
                        [Fact]
                        public void An_even_haul_is_shared_equally()
                        {
                            int[] expected = [4, 4, 4];

                            Assert.Equal(expected, Loot.Split(12, 3));
                        }

                        [Fact]
                        public void Leftover_coins_go_to_the_first_in_line()
                        {
                            int[] expected = [4, 3, 3];

                            Assert.Equal(expected, Loot.Split(10, 3));
                        }

                        [Fact]
                        public void Nothing_shares_as_nothing()
                        {
                            int[] expected = [0, 0];

                            Assert.Equal(expected, Loot.Split(0, 2));
                        }

                        [Fact]
                        public void Two_gold_between_three_makes_no_new_coins()
                        {
                            int[] expected = [1, 1, 0];

                            Assert.Equal(expected, Loot.Split(2, 3));
                        }

                        [Fact]
                        public void The_shares_always_add_up_to_the_haul()
                        {
                            int[] shares = Loot.Split(100, 7);

                            Assert.Equal(100, shares.Sum());
                        }

                        [Fact]
                        public void Sharing_between_nobody_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Loot.Split(10, 0));
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.4.9.d1",
                Prompt = """
                    The regression test for bug 3 fails:

                    ```text
                    Failed: QuestBoardTests.Abandoning_a_quest_gives_the_deposit_back
                        Assert.Equal() failed
                        Expected: 15
                        Actual:   -5
                    ```

                    The test is right: abandoning a quest should give the deposit back. Fix the code, not the test, so the report says:

                    ```text
                    Passed: QuestBoardTests.Accepting_a_quest_takes_the_deposit
                    Passed: QuestBoardTests.Abandoning_a_quest_gives_the_deposit_back
                    ```
                    """,
                BrokenCode = """
                    // Bug 3: abandoning a quest loses the deposit instead of giving it back.
                    using Xunit;

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Spend(int amount) => Gold -= amount;

                        public void Earn(int amount) => Gold += amount;
                    }

                    class QuestBoard(Purse purse)
                    {
                        private const int Deposit = 10;
                        private readonly List<string> _quests = [];

                        public void Accept(string quest)
                        {
                            purse.Spend(Deposit);
                            _quests.Add(quest);
                        }

                        public void Abandon(string quest)
                        {
                            _quests.Remove(quest);
                            purse.Spend(Deposit);
                        }
                    }

                    public class QuestBoardTests
                    {
                        [Fact]
                        public void Accepting_a_quest_takes_the_deposit()
                        {
                            Purse purse = new Purse(15);
                            QuestBoard board = new QuestBoard(purse);

                            board.Accept("The drowned bell");

                            Assert.Equal(5, purse.Gold);
                        }

                        [Fact]
                        public void Abandoning_a_quest_gives_the_deposit_back()
                        {
                            Purse purse = new Purse(15);
                            QuestBoard board = new QuestBoard(purse);
                            board.Accept("The drowned bell");

                            board.Abandon("The drowned bell");

                            Assert.Equal(15, purse.Gold);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: QuestBoardTests.Accepting_a_quest_takes_the_deposit\nPassed: QuestBoardTests.Abandoning_a_quest_gives_the_deposit_back",
                Hint = "15, less 10 for accepting, then less 10 again for abandoning, is -5. Which purse method gives gold back?",
                Solution = """
                    // Bug 3: abandoning a quest loses the deposit instead of giving it back.
                    using Xunit;

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Spend(int amount) => Gold -= amount;

                        public void Earn(int amount) => Gold += amount;
                    }

                    class QuestBoard(Purse purse)
                    {
                        private const int Deposit = 10;
                        private readonly List<string> _quests = [];

                        public void Accept(string quest)
                        {
                            purse.Spend(Deposit);
                            _quests.Add(quest);
                        }

                        public void Abandon(string quest)
                        {
                            _quests.Remove(quest);
                            purse.Earn(Deposit);
                        }
                    }

                    public class QuestBoardTests
                    {
                        [Fact]
                        public void Accepting_a_quest_takes_the_deposit()
                        {
                            Purse purse = new Purse(15);
                            QuestBoard board = new QuestBoard(purse);

                            board.Accept("The drowned bell");

                            Assert.Equal(5, purse.Gold);
                        }

                        [Fact]
                        public void Abandoning_a_quest_gives_the_deposit_back()
                        {
                            Purse purse = new Purse(15);
                            QuestBoard board = new QuestBoard(purse);
                            board.Accept("The drowned bell");

                            board.Abandon("The drowned bell");

                            Assert.Equal(15, purse.Gold);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a regression test?",
                null,
                ["A test written for a bug you fixed, so that if the bug comes back, the test fails", "A test that runs every value a method could take", "A test that checks a program's speed", "A test written last, after everything else"],
                0,
                "A regression is a bug in something that used to work. A regression test makes sure a fixed bug can't quietly return."),
            new QuizQuestion(
                "When should you write a regression test?",
                null,
                ["Before the fix, so you see it fail, then fix the code and see it pass", "After the fix, once everything passes", "Only if the bug happens twice", "When the project is finished"],
                0,
                "A test you've seen fail is a test you know catches the bug. Written after the fix, it might pass whether or not the bug is there."),
            new QuizQuestion(
                "A shop lets you buy when your gold covers the price. Which row is most likely to catch a mistake?",
                null,
                ["Gold exactly equal to the price", "Gold of 1000 and a price of 5", "Gold of 3 and a price of 900", "Gold of 50 and a price of 49"],
                0,
                "The edge is where `>` and `>=` give different answers, so it's where the mistake shows."),
            new QuizQuestion(
                "Which of these isn't worth a test?",
                null,
                ["That List.Add puts an item in a list", "That a full bag refuses more", "That healing stops at the most", "That negative damage is refused"],
                0,
                "List.Add is .NET's own, and it works. Test the rules your code adds on top."),
            new QuizQuestion(
                "What is the happy path?",
                null,
                ["The usual way through the code, when everything goes as expected", "The fastest test", "The path to a saved game file", "The test that always passes"],
                0,
                "It's the first thing to test, and the case least likely to hide a bug. The edges and refusals come next."),
        ],
        RecapCards =
        [
            new RecapCard("4.4.9.c1", "What should a set of tests cover?", "The happy path, every edge (the limit, either side, 0 and empty), every refusal, and every bug you've fixed."),
            new RecapCard("4.4.9.c2", "What is a regression test?", "A test written for a bug you fixed, so that if the bug ever comes back, the test fails."),
            new RecapCard("4.4.9.c3", "In what order do you fix a bug with a test?", "Write the regression test first and see it fail, then fix the code and see it pass, then keep the test for good."),
            new RecapCard("4.4.9.c4", "Why test what code does, not how?", "Tests that check what a method gives back or changes keep passing when you rewrite its inside, so refactoring is safe."),
        ],
    };

    private static LessonContent ProjectTestsForTheDamageRules() => new()
    {
        LessonId = "4.4.10",
        Concept = """
            **What you'll build:** the rules that decide how much a blow hurts in Emberfall, and the tests that keep them right. Every rule is plain C#, kept apart from any screen or menu, so it can be tested on your phone now and used by Emberfall's Unity project later without a change. You'll write each rule with its tests beside it, then put the rules together in a fighter, and finish by turning a playtester's bug report into a regression test before you fix it.

            **A sample run.** The finished file is only rules and tests, so running its tests is the program. The report:

            ```text
            Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
            Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
            Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
            Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
            Passed: DamageTests.Negative_attack_is_refused
            Passed: DamageTests.Negative_armour_is_refused
            Passed: DamageTests.A_critical_hit_doubles_the_damage(7, 14)
            Passed: DamageTests.A_critical_hit_doubles_the_damage(1, 2)
            Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)
            Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
            Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
            Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)
            Passed: DamageTests.Resistance_outside_0_to_100_is_refused(-1)
            Passed: DamageTests.Resistance_outside_0_to_100_is_refused(101)
            Passed: FighterTests.A_blow_lowers_health
            Passed: FighterTests.A_critical_blow_does_double
            Passed: FighterTests.Health_never_goes_below_0
            Passed: FighterTests.The_log_says_how_much
            Passed: FighterTests.A_critical_blow_through_heavy_armour_still_doubles
            ```

            **The rules:**

            - A hit is the attack minus the armour, but never less than 1. Negative attack or armour is refused.
            - A critical hit doubles the damage that got through the armour.
            - A resistance from 0 to 100 percent takes that share off the damage, rounded down. Anything outside 0 to 100 is refused.
            - A fighter takes a blow in that order: armour, then the critical, then resistance. Health never goes below 0, and the log says `Ayla takes 6 damage.`

            **The plan:**

            1. The first rule, Hit, with two facts.
            2. The facts become a theory, with a row for each kind of case.
            3. Hit refuses bad values, and tests check each refusal.
            4. Critical hits, with their own theory.
            5. Resistance: a theory for the shares, and one for the refusals.
            6. The fighter, putting the rules together, with a test class of its own and setup in its constructor.
            7. A bug report arrives: write the regression test, and watch it fail.
            8. Fix the bug, and every test passes.

            From step 2, each step starts from your code for the step before. After every step, run the tests and read every line of the report, not just the new ones: a change that breaks an older rule is a regression, and its test will say so.
            """,
        UnderTheHood = """
            **Rules first, tests beside them.** A programmer building rules like these never writes them all and then tests them all. Each rule arrives with its tests: write the rule, write the tests that pin it down, run everything, move on. When a later step breaks an earlier rule, the old tests catch it in the same run, while the change is still fresh in your mind.

            **Tests as the rule book.** Read DamageTests' names from top to bottom, and you have the combat rules in plain words, with their numbers. When someone asks "does resistance round up or down?", the answer is a test, and it's guaranteed to be true, because it runs.

            **Why the fighter's tests use whole blows.** FighterTests checks what a blow does to a fighter, not which methods TakeBlow calls inside. Step 7 shows why that matters: TakeBlow was rewritten, and every test that checks what, not how, kept working. The one case the tidier didn't think about was found by a test written from the bug report.

            **What comes next.** In unit 4.5, the rules meet things that are harder to test, such as dice and the clock. In Part 5, classes like Damage and Fighter go into Emberfall's Unity project as they are: plain C# rules, already tested.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller set: the healing rules",
                """
                // Emberfall's healing rules
                using Xunit;

                static class Healing
                {
                    public static int Potion(int maxHealth)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxHealth);
                        return maxHealth / 4;
                    }

                    public static int Apply(int health, int maxHealth, int amount) => Math.Min(maxHealth, health + amount);
                }

                public class HealingTests
                {
                    [Theory]
                    [InlineData(100, 20, 30)]
                    [InlineData(220, 44, 66)]
                    public void A_potion_heals_20_to_30_percent(int maxHealth, int low, int high)
                    {
                        Assert.InRange(Healing.Potion(maxHealth), low, high);
                    }

                    [Fact]
                    public void A_potion_for_no_health_at_all_is_refused()
                    {
                        Assert.Throws<ArgumentOutOfRangeException>(() => Healing.Potion(0));
                    }

                    [Theory]
                    [InlineData(40, 65)]
                    [InlineData(75, 100)]
                    [InlineData(90, 100)]
                    public void Healing_stops_at_the_most(int health, int expected)
                    {
                        Assert.Equal(expected, Healing.Apply(health, 100, 25));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: HealingTests.A_potion_heals_20_to_30_percent(100, 20, 30)
                Passed: HealingTests.A_potion_heals_20_to_30_percent(220, 44, 66)
                Passed: HealingTests.A_potion_for_no_health_at_all_is_refused
                Passed: HealingTests.Healing_stops_at_the_most(40, 65)
                Passed: HealingTests.Healing_stops_at_the_most(75, 100)
                Passed: HealingTests.Healing_stops_at_the_most(90, 100)
                ```

                The same shape as the project, smaller: rules in a static class, kept apart from any screen, and a test class that checks each one. A range for a rule that's a range, a refusal with Throws, and a theory whose rows sit on the edge.

                The range's limits are written in each row, worked out by hand: 20 and 30 percent of 220 are 44 and 66. Working them out in the test with a formula would risk repeating a mistake.
                """),
            new WorkedExample(
                "From bug report to regression test",
                """
                // Bug 4: an elite wolf gave the same XP as an ordinary one.
                using Xunit;

                static class Xp
                {
                    public static int ForKill(int level, bool elite) => level * 10;
                }

                public class XpTests
                {
                    [Fact]
                    public void A_kill_gives_10_per_level()
                    {
                        Assert.Equal(40, Xp.ForKill(4, false));
                    }

                    [Fact]
                    public void An_elite_kill_gives_three_times_as_much()
                    {
                        Assert.Equal(120, Xp.ForKill(4, true));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: XpTests.A_kill_gives_10_per_level
                Failed: XpTests.An_elite_kill_gives_three_times_as_much
                    Assert.Equal() failed
                    Expected: 120
                    Actual:   40
                ```

                Step 7 and step 8 of the project, in miniature. The bug report became a test that does what the player did, killing an elite of level 4, and it fails for exactly the reason in the report. That failure is the proof that the test catches the bug.

                ForKill is handed elite and never looks at it. The fix is `level * 10 * (elite ? 3 : 1)`. Then both pass, and the report's comment can go: the test remembers the bug now.

                **Try this:** make the fix, and run the tests.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int damage = 15;
                int percent = 50;
                Console.WriteLine(damage * (100 - percent) / 100);
                """,
                "A golem with 50 percent resistance takes a blow of 15. What does the rule give?",
                ["7", "7.5", "8", "750"],
                0,
                "15 × 50 is 750, and 750 / 100 is 7: dividing two ints drops the half."),
            new PredictQuestion(
                """
                int armourFirst = Math.Max(1, 4 - 10) * 2;
                int criticalFirst = Math.Max(1, 4 * 2 - 10);
                Console.WriteLine($"{armourFirst} {criticalFirst}");
                """,
                "A critical blow of 4 against 10 armour, worked out both ways round. What does this print?",
                ["2 1", "1 2", "2 2", "1 1"],
                0,
                "Through the armour first, the blow does 1, and doubled that's 2. Doubled first, 8 still can't get through 10, and the floor makes it 1. The order is part of the rule, which is why it needs a test."),
            new PredictQuestion(
                """
                [Theory]
                [InlineData(20, 0, 20)]
                [InlineData(20, 25, 15)]
                [InlineData(15, 50, 7)]
                [InlineData(20, 100, 0)]
                public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)

                [Theory]
                [InlineData(-1)]
                [InlineData(101)]
                public void Resistance_outside_0_to_100_is_refused(int percent)
                """,
                "How many lines do these two theories add to the report?",
                ["6", "2", "4", "8"],
                0,
                "Every row is a test of its own: four and two."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.4.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the first rule",
                Prompt = """
                    Without looking back, start the damage rules from an empty file. Begin with the comment `// Emberfall's damage rules`, which stays at the top in every step, then `using Xunit;`.

                    - A static class `Damage` with `public static int Hit(int attack, int armour)`: the attack minus the armour, never below 1.
                    - A test class `DamageTests` with two facts: `Armour_reduces_damage` (an attack of 10 against 3 armour does 7) and `A_hit_always_does_at_least_1` (2 against 5 does 1).

                    ```text
                    Passed: DamageTests.Armour_reduces_damage
                    Passed: DamageTests.A_hit_always_does_at_least_1
                    ```
                    """,
                ExpectedOutput = """
                    Passed: DamageTests.Armour_reduces_damage
                    Passed: DamageTests.A_hit_always_does_at_least_1
                    """,
                MustContain = ["// Emberfall's damage rules", "static class Damage", "public static int Hit(int attack, int armour)", "public class DamageTests", "[Fact]"],
                Hint = "Hit is Math.Max(1, attack - armour). Each fact is one Assert.Equal, with the value you worked out first.",
                Solution = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Fact]
                        public void Armour_reduces_damage()
                        {
                            Assert.Equal(7, Damage.Hit(10, 3));
                        }

                        [Fact]
                        public void A_hit_always_does_at_least_1()
                        {
                            Assert.Equal(1, Damage.Hit(2, 5));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: one rule, many cases",
                Prompt = """
                    The two facts differ only in their numbers. Replace them with one theory, `Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)`, with a row for each kind of case: no armour (10 against 0), some armour (10 against 3), armour exactly equal to the attack (5 against 5), and more armour than attack (2 against 5). Work each answer out by hand:

                    ```text
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    ```
                    """,
                StarterCode = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Fact]
                        public void Armour_reduces_damage()
                        {
                            Assert.Equal(7, Damage.Hit(10, 3));
                        }

                        [Fact]
                        public void A_hit_always_does_at_least_1()
                        {
                            Assert.Equal(1, Damage.Hit(2, 5));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    """,
                MustContain = ["// Emberfall's damage rules", "[Theory]", "[InlineData(10, 0, 10)]", "[InlineData(5, 5, 1)]", "Damage.Hit(attack, armour)"],
                MustNotContain = ["[Fact]"],
                Hint = "5 against 5 is 0, and a hit never does less than 1. The rows go in the order the report lists them.",
                Solution = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: bad values",
                Prompt = """
                    Negative attack or armour is a bug in the caller. Make Hit refuse both, with `ArgumentOutOfRangeException.ThrowIfNegative`, and add two facts that check each refusal and its ParamName: `Negative_attack_is_refused` (an attack of -1) and `Negative_armour_is_refused` (armour of -1):

                    ```text
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Negative_armour_is_refused
                    ```
                    """,
                StarterCode = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Negative_armour_is_refused
                    """,
                MustContain = ["// Emberfall's damage rules", "ThrowIfNegative(attack)", "ThrowIfNegative(armour)", "Assert.Throws<ArgumentOutOfRangeException>(", "ex.ParamName"],
                Hint = "Hit needs a body now: the two checks, then return Math.Max(1, attack - armour);. Keep what Throws gives back, and check ex.ParamName is \"attack\" or \"armour\".",
                Solution = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(attack);
                            ArgumentOutOfRangeException.ThrowIfNegative(armour);
                            return Math.Max(1, attack - armour);
                        }
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }

                        [Fact]
                        public void Negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.Equal("attack", ex.ParamName);
                        }

                        [Fact]
                        public void Negative_armour_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(10, -1));

                            Assert.Equal("armour", ex.ParamName);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.10.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: critical hits",
                Prompt = """
                    A critical hit doubles the damage that got through the armour. Add `public static int Critical(int damage)` to Damage, and a theory, `A_critical_hit_doubles_the_damage(int damage, int expected)`, for 7 damage and for the smallest hit there is, 1:

                    ```text
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Negative_armour_is_refused
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(7, 14)
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(1, 2)
                    ```
                    """,
                StarterCode = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(attack);
                            ArgumentOutOfRangeException.ThrowIfNegative(armour);
                            return Math.Max(1, attack - armour);
                        }
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }

                        [Fact]
                        public void Negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.Equal("attack", ex.ParamName);
                        }

                        [Fact]
                        public void Negative_armour_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(10, -1));

                            Assert.Equal("armour", ex.ParamName);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Negative_armour_is_refused
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(7, 14)
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(1, 2)
                    """,
                MustContain = ["// Emberfall's damage rules", "public static int Critical(int damage)", "[InlineData(1, 2)]", "Damage.Critical(damage)"],
                Hint = "Critical is damage * 2. The row for 1 matters most: a critical blow should never do as little as an ordinary one.",
                Solution = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(attack);
                            ArgumentOutOfRangeException.ThrowIfNegative(armour);
                            return Math.Max(1, attack - armour);
                        }

                        public static int Critical(int damage) => damage * 2;
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }

                        [Fact]
                        public void Negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.Equal("attack", ex.ParamName);
                        }

                        [Fact]
                        public void Negative_armour_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(10, -1));

                            Assert.Equal("armour", ex.ParamName);
                        }

                        [Theory]
                        [InlineData(7, 14)]
                        [InlineData(1, 2)]
                        public void A_critical_hit_doubles_the_damage(int damage, int expected)
                        {
                            Assert.Equal(expected, Damage.Critical(damage));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: resistance",
                Prompt = """
                    Fire wardens and stone golems resist damage. A resistance is a percentage, from 0 to 100, taken off the damage and rounded down: `damage * (100 - percent) / 100`. Add `public static int Resist(int damage, int percent)`, which refuses a percentage below 0 or above 100 with ThrowIfNegative and ThrowIfGreaterThan, and two theories:

                    - `Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)`, for no resistance, 25 percent, a share that has to round down, and full immunity.
                    - `Resistance_outside_0_to_100_is_refused(int percent)`, for -1 and 101, each with a damage of 20.

                    ```text
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Negative_armour_is_refused
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(7, 14)
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(1, 2)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(-1)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(101)
                    ```
                    """,
                StarterCode = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(attack);
                            ArgumentOutOfRangeException.ThrowIfNegative(armour);
                            return Math.Max(1, attack - armour);
                        }

                        public static int Critical(int damage) => damage * 2;
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }

                        [Fact]
                        public void Negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.Equal("attack", ex.ParamName);
                        }

                        [Fact]
                        public void Negative_armour_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(10, -1));

                            Assert.Equal("armour", ex.ParamName);
                        }

                        [Theory]
                        [InlineData(7, 14)]
                        [InlineData(1, 2)]
                        public void A_critical_hit_doubles_the_damage(int damage, int expected)
                        {
                            Assert.Equal(expected, Damage.Critical(damage));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Negative_armour_is_refused
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(7, 14)
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(1, 2)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(-1)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(101)
                    """,
                MustContain = ["// Emberfall's damage rules", "public static int Resist(int damage, int percent)", "ThrowIfGreaterThan(percent, 100)", "[InlineData(15, 50, 7)]", "[InlineData(-1)]"],
                Hint = "Multiply before dividing, so only the final division rounds down. 15 × 50 is 750, and 750 / 100 is 7.",
                Solution = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(attack);
                            ArgumentOutOfRangeException.ThrowIfNegative(armour);
                            return Math.Max(1, attack - armour);
                        }

                        public static int Critical(int damage) => damage * 2;

                        public static int Resist(int damage, int percent)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(percent);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(percent, 100);
                            return damage * (100 - percent) / 100;
                        }
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }

                        [Fact]
                        public void Negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.Equal("attack", ex.ParamName);
                        }

                        [Fact]
                        public void Negative_armour_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(10, -1));

                            Assert.Equal("armour", ex.ParamName);
                        }

                        [Theory]
                        [InlineData(7, 14)]
                        [InlineData(1, 2)]
                        public void A_critical_hit_doubles_the_damage(int damage, int expected)
                        {
                            Assert.Equal(expected, Damage.Critical(damage));
                        }

                        [Theory]
                        [InlineData(20, 0, 20)]
                        [InlineData(20, 25, 15)]
                        [InlineData(15, 50, 7)]
                        [InlineData(20, 100, 0)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.Equal(expected, Damage.Resist(damage, percent));
                        }

                        [Theory]
                        [InlineData(-1)]
                        [InlineData(101)]
                        public void Resistance_outside_0_to_100_is_refused(int percent)
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Resist(20, percent));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the fighter",
                Prompt = """
                    Now the rules work together. Add a class `Fighter` with a primary constructor taking `string name, int maxHealth, int armour, int resistance`, get-only `Name`, a `Health` only it can set (starting full), and `public string TakeBlow(int attack, bool critical)`. A blow goes through the armour with Hit, doubles with Critical if it's critical, then loses the fighter's resistance with Resist. Health never goes below 0, and TakeBlow gives back the log line, such as `Ayla takes 6 damage.`

                    Then a second test class, `FighterTests`, whose constructor makes Ayla, kept in `private readonly Fighter _ayla;`: 50 health, 3 armour and 25 percent resistance. Work each answer out by hand:

                    - `A_blow_lowers_health`: a blow of 11 leaves her on 44.
                    - `A_critical_blow_does_double`: a critical blow of 11 leaves her on 38.
                    - `Health_never_goes_below_0`: a critical blow of 200 leaves her on 0.
                    - `The_log_says_how_much`: a blow of 11 gives back `Ayla takes 6 damage.`

                    ```text
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Negative_armour_is_refused
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(7, 14)
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(1, 2)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(-1)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(101)
                    Passed: FighterTests.A_blow_lowers_health
                    Passed: FighterTests.A_critical_blow_does_double
                    Passed: FighterTests.Health_never_goes_below_0
                    Passed: FighterTests.The_log_says_how_much
                    ```
                    """,
                StarterCode = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(attack);
                            ArgumentOutOfRangeException.ThrowIfNegative(armour);
                            return Math.Max(1, attack - armour);
                        }

                        public static int Critical(int damage) => damage * 2;

                        public static int Resist(int damage, int percent)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(percent);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(percent, 100);
                            return damage * (100 - percent) / 100;
                        }
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }

                        [Fact]
                        public void Negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.Equal("attack", ex.ParamName);
                        }

                        [Fact]
                        public void Negative_armour_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(10, -1));

                            Assert.Equal("armour", ex.ParamName);
                        }

                        [Theory]
                        [InlineData(7, 14)]
                        [InlineData(1, 2)]
                        public void A_critical_hit_doubles_the_damage(int damage, int expected)
                        {
                            Assert.Equal(expected, Damage.Critical(damage));
                        }

                        [Theory]
                        [InlineData(20, 0, 20)]
                        [InlineData(20, 25, 15)]
                        [InlineData(15, 50, 7)]
                        [InlineData(20, 100, 0)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.Equal(expected, Damage.Resist(damage, percent));
                        }

                        [Theory]
                        [InlineData(-1)]
                        [InlineData(101)]
                        public void Resistance_outside_0_to_100_is_refused(int percent)
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Resist(20, percent));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Negative_armour_is_refused
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(7, 14)
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(1, 2)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(-1)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(101)
                    Passed: FighterTests.A_blow_lowers_health
                    Passed: FighterTests.A_critical_blow_does_double
                    Passed: FighterTests.Health_never_goes_below_0
                    Passed: FighterTests.The_log_says_how_much
                    """,
                MustContain = ["// Emberfall's damage rules", "class Fighter(string name, int maxHealth, int armour, int resistance)", "public string TakeBlow(int attack, bool critical)", "public FighterTests()", "private readonly Fighter _ayla;"],
                Hint = "11 through 3 armour is 8; 25 percent off 8 is 6. Critical, 8 doubles to 16, and 25 percent off is 12. FighterTests goes after DamageTests, so its lines come last.",
                Solution = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(attack);
                            ArgumentOutOfRangeException.ThrowIfNegative(armour);
                            return Math.Max(1, attack - armour);
                        }

                        public static int Critical(int damage) => damage * 2;

                        public static int Resist(int damage, int percent)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(percent);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(percent, 100);
                            return damage * (100 - percent) / 100;
                        }
                    }

                    class Fighter(string name, int maxHealth, int armour, int resistance)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = maxHealth;

                        public string TakeBlow(int attack, bool critical)
                        {
                            int damage = Damage.Hit(attack, armour);
                            if (critical)
                            {
                                damage = Damage.Critical(damage);
                            }

                            damage = Damage.Resist(damage, resistance);
                            Health = Math.Max(0, Health - damage);
                            return $"{Name} takes {damage} damage.";
                        }
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }

                        [Fact]
                        public void Negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.Equal("attack", ex.ParamName);
                        }

                        [Fact]
                        public void Negative_armour_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(10, -1));

                            Assert.Equal("armour", ex.ParamName);
                        }

                        [Theory]
                        [InlineData(7, 14)]
                        [InlineData(1, 2)]
                        public void A_critical_hit_doubles_the_damage(int damage, int expected)
                        {
                            Assert.Equal(expected, Damage.Critical(damage));
                        }

                        [Theory]
                        [InlineData(20, 0, 20)]
                        [InlineData(20, 25, 15)]
                        [InlineData(15, 50, 7)]
                        [InlineData(20, 100, 0)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.Equal(expected, Damage.Resist(damage, percent));
                        }

                        [Theory]
                        [InlineData(-1)]
                        [InlineData(101)]
                        public void Resistance_outside_0_to_100_is_refused(int percent)
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Resist(20, percent));
                        }
                    }

                    public class FighterTests
                    {
                        private readonly Fighter _ayla;

                        public FighterTests()
                        {
                            _ayla = new Fighter("Ayla", 50, 3, 25);
                        }

                        [Fact]
                        public void A_blow_lowers_health()
                        {
                            _ayla.TakeBlow(11, false);

                            Assert.Equal(44, _ayla.Health);
                        }

                        [Fact]
                        public void A_critical_blow_does_double()
                        {
                            _ayla.TakeBlow(11, true);

                            Assert.Equal(38, _ayla.Health);
                        }

                        [Fact]
                        public void Health_never_goes_below_0()
                        {
                            _ayla.TakeBlow(200, true);

                            Assert.Equal(0, _ayla.Health);
                        }

                        [Fact]
                        public void The_log_says_how_much()
                        {
                            string line = _ayla.TakeBlow(11, false);

                            Assert.Equal("Ayla takes 6 damage.", line);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: bug 21, the test first",
                Prompt = """
                    While you were away, someone tidied TakeBlow into one line, and every test still passes. Then a playtester sent bug 21, now at the top of the file. Don't fix anything yet. Write the regression test first, at the end of FighterTests: `A_critical_blow_through_heavy_armour_still_doubles`. It makes its own fighter, `bram`, with 40 health, 10 armour and no resistance, and a critical blow of 4 should leave him on 38: 4 through 10 armour is 1, and doubled, 2. It should fail:

                    ```text
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Negative_armour_is_refused
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(7, 14)
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(1, 2)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(-1)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(101)
                    Passed: FighterTests.A_blow_lowers_health
                    Passed: FighterTests.A_critical_blow_does_double
                    Passed: FighterTests.Health_never_goes_below_0
                    Passed: FighterTests.The_log_says_how_much
                    Failed: FighterTests.A_critical_blow_through_heavy_armour_still_doubles
                    ```

                    Under the failure, the report shows `Actual: 39`: the bug, caught.
                    """,
                StarterCode = """
                    // Emberfall's damage rules
                    // Bug 21, from a playtester: "A critical blow that can't get through armour only does 1 damage. Crits are meant to double!"
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(attack);
                            ArgumentOutOfRangeException.ThrowIfNegative(armour);
                            return Math.Max(1, attack - armour);
                        }

                        public static int Critical(int damage) => damage * 2;

                        public static int Resist(int damage, int percent)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(percent);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(percent, 100);
                            return damage * (100 - percent) / 100;
                        }
                    }

                    class Fighter(string name, int maxHealth, int armour, int resistance)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = maxHealth;

                        public string TakeBlow(int attack, bool critical)
                        {
                            int damage = critical ? Damage.Hit(attack * 2, armour * 2) : Damage.Hit(attack, armour);
                            damage = Damage.Resist(damage, resistance);
                            Health = Math.Max(0, Health - damage);
                            return $"{Name} takes {damage} damage.";
                        }
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }

                        [Fact]
                        public void Negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.Equal("attack", ex.ParamName);
                        }

                        [Fact]
                        public void Negative_armour_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(10, -1));

                            Assert.Equal("armour", ex.ParamName);
                        }

                        [Theory]
                        [InlineData(7, 14)]
                        [InlineData(1, 2)]
                        public void A_critical_hit_doubles_the_damage(int damage, int expected)
                        {
                            Assert.Equal(expected, Damage.Critical(damage));
                        }

                        [Theory]
                        [InlineData(20, 0, 20)]
                        [InlineData(20, 25, 15)]
                        [InlineData(15, 50, 7)]
                        [InlineData(20, 100, 0)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.Equal(expected, Damage.Resist(damage, percent));
                        }

                        [Theory]
                        [InlineData(-1)]
                        [InlineData(101)]
                        public void Resistance_outside_0_to_100_is_refused(int percent)
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Resist(20, percent));
                        }
                    }

                    public class FighterTests
                    {
                        private readonly Fighter _ayla;

                        public FighterTests()
                        {
                            _ayla = new Fighter("Ayla", 50, 3, 25);
                        }

                        [Fact]
                        public void A_blow_lowers_health()
                        {
                            _ayla.TakeBlow(11, false);

                            Assert.Equal(44, _ayla.Health);
                        }

                        [Fact]
                        public void A_critical_blow_does_double()
                        {
                            _ayla.TakeBlow(11, true);

                            Assert.Equal(38, _ayla.Health);
                        }

                        [Fact]
                        public void Health_never_goes_below_0()
                        {
                            _ayla.TakeBlow(200, true);

                            Assert.Equal(0, _ayla.Health);
                        }

                        [Fact]
                        public void The_log_says_how_much()
                        {
                            string line = _ayla.TakeBlow(11, false);

                            Assert.Equal("Ayla takes 6 damage.", line);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Negative_armour_is_refused
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(7, 14)
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(1, 2)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(-1)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(101)
                    Passed: FighterTests.A_blow_lowers_health
                    Passed: FighterTests.A_critical_blow_does_double
                    Passed: FighterTests.Health_never_goes_below_0
                    Passed: FighterTests.The_log_says_how_much
                    Failed: FighterTests.A_critical_blow_through_heavy_armour_still_doubles
                    """,
                MustContain = ["// Bug 21", "public void A_critical_blow_through_heavy_armour_still_doubles()", "new Fighter(\"Bram\", 40, 10, 0)", "Assert.Equal(38, bram.Health)", "Damage.Hit(attack * 2, armour * 2)"],
                Hint = "Bram is only this test's, so he's arranged inside it, not in the constructor. The tidied line doubles the attack and the armour, and Hit's floor of 1 swallows the critical.",
                Solution = """
                    // Emberfall's damage rules
                    // Bug 21, from a playtester: "A critical blow that can't get through armour only does 1 damage. Crits are meant to double!"
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(attack);
                            ArgumentOutOfRangeException.ThrowIfNegative(armour);
                            return Math.Max(1, attack - armour);
                        }

                        public static int Critical(int damage) => damage * 2;

                        public static int Resist(int damage, int percent)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(percent);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(percent, 100);
                            return damage * (100 - percent) / 100;
                        }
                    }

                    class Fighter(string name, int maxHealth, int armour, int resistance)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = maxHealth;

                        public string TakeBlow(int attack, bool critical)
                        {
                            int damage = critical ? Damage.Hit(attack * 2, armour * 2) : Damage.Hit(attack, armour);
                            damage = Damage.Resist(damage, resistance);
                            Health = Math.Max(0, Health - damage);
                            return $"{Name} takes {damage} damage.";
                        }
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }

                        [Fact]
                        public void Negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.Equal("attack", ex.ParamName);
                        }

                        [Fact]
                        public void Negative_armour_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(10, -1));

                            Assert.Equal("armour", ex.ParamName);
                        }

                        [Theory]
                        [InlineData(7, 14)]
                        [InlineData(1, 2)]
                        public void A_critical_hit_doubles_the_damage(int damage, int expected)
                        {
                            Assert.Equal(expected, Damage.Critical(damage));
                        }

                        [Theory]
                        [InlineData(20, 0, 20)]
                        [InlineData(20, 25, 15)]
                        [InlineData(15, 50, 7)]
                        [InlineData(20, 100, 0)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.Equal(expected, Damage.Resist(damage, percent));
                        }

                        [Theory]
                        [InlineData(-1)]
                        [InlineData(101)]
                        public void Resistance_outside_0_to_100_is_refused(int percent)
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Resist(20, percent));
                        }
                    }

                    public class FighterTests
                    {
                        private readonly Fighter _ayla;

                        public FighterTests()
                        {
                            _ayla = new Fighter("Ayla", 50, 3, 25);
                        }

                        [Fact]
                        public void A_blow_lowers_health()
                        {
                            _ayla.TakeBlow(11, false);

                            Assert.Equal(44, _ayla.Health);
                        }

                        [Fact]
                        public void A_critical_blow_does_double()
                        {
                            _ayla.TakeBlow(11, true);

                            Assert.Equal(38, _ayla.Health);
                        }

                        [Fact]
                        public void Health_never_goes_below_0()
                        {
                            _ayla.TakeBlow(200, true);

                            Assert.Equal(0, _ayla.Health);
                        }

                        [Fact]
                        public void The_log_says_how_much()
                        {
                            string line = _ayla.TakeBlow(11, false);

                            Assert.Equal("Ayla takes 6 damage.", line);
                        }

                        [Fact]
                        public void A_critical_blow_through_heavy_armour_still_doubles()
                        {
                            Fighter bram = new Fighter("Bram", 40, 10, 0);

                            bram.TakeBlow(4, true);

                            Assert.Equal(38, bram.Health);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.4.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the fix, and the finished rules",
                Prompt = """
                    Fix TakeBlow so the critical doubles the damage after the armour again, using Hit and then Critical, as in step 6. Then delete bug 21's comment: the regression test is the record of it now, and it will fail if the bug ever comes back. Every test passes, and the damage rules are done:

                    ```text
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Negative_armour_is_refused
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(7, 14)
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(1, 2)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(-1)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(101)
                    Passed: FighterTests.A_blow_lowers_health
                    Passed: FighterTests.A_critical_blow_does_double
                    Passed: FighterTests.Health_never_goes_below_0
                    Passed: FighterTests.The_log_says_how_much
                    Passed: FighterTests.A_critical_blow_through_heavy_armour_still_doubles
                    ```
                    """,
                StarterCode = """
                    // Emberfall's damage rules
                    // Bug 21, from a playtester: "A critical blow that can't get through armour only does 1 damage. Crits are meant to double!"
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(attack);
                            ArgumentOutOfRangeException.ThrowIfNegative(armour);
                            return Math.Max(1, attack - armour);
                        }

                        public static int Critical(int damage) => damage * 2;

                        public static int Resist(int damage, int percent)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(percent);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(percent, 100);
                            return damage * (100 - percent) / 100;
                        }
                    }

                    class Fighter(string name, int maxHealth, int armour, int resistance)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = maxHealth;

                        public string TakeBlow(int attack, bool critical)
                        {
                            int damage = critical ? Damage.Hit(attack * 2, armour * 2) : Damage.Hit(attack, armour);
                            damage = Damage.Resist(damage, resistance);
                            Health = Math.Max(0, Health - damage);
                            return $"{Name} takes {damage} damage.";
                        }
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }

                        [Fact]
                        public void Negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.Equal("attack", ex.ParamName);
                        }

                        [Fact]
                        public void Negative_armour_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(10, -1));

                            Assert.Equal("armour", ex.ParamName);
                        }

                        [Theory]
                        [InlineData(7, 14)]
                        [InlineData(1, 2)]
                        public void A_critical_hit_doubles_the_damage(int damage, int expected)
                        {
                            Assert.Equal(expected, Damage.Critical(damage));
                        }

                        [Theory]
                        [InlineData(20, 0, 20)]
                        [InlineData(20, 25, 15)]
                        [InlineData(15, 50, 7)]
                        [InlineData(20, 100, 0)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.Equal(expected, Damage.Resist(damage, percent));
                        }

                        [Theory]
                        [InlineData(-1)]
                        [InlineData(101)]
                        public void Resistance_outside_0_to_100_is_refused(int percent)
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Resist(20, percent));
                        }
                    }

                    public class FighterTests
                    {
                        private readonly Fighter _ayla;

                        public FighterTests()
                        {
                            _ayla = new Fighter("Ayla", 50, 3, 25);
                        }

                        [Fact]
                        public void A_blow_lowers_health()
                        {
                            _ayla.TakeBlow(11, false);

                            Assert.Equal(44, _ayla.Health);
                        }

                        [Fact]
                        public void A_critical_blow_does_double()
                        {
                            _ayla.TakeBlow(11, true);

                            Assert.Equal(38, _ayla.Health);
                        }

                        [Fact]
                        public void Health_never_goes_below_0()
                        {
                            _ayla.TakeBlow(200, true);

                            Assert.Equal(0, _ayla.Health);
                        }

                        [Fact]
                        public void The_log_says_how_much()
                        {
                            string line = _ayla.TakeBlow(11, false);

                            Assert.Equal("Ayla takes 6 damage.", line);
                        }

                        [Fact]
                        public void A_critical_blow_through_heavy_armour_still_doubles()
                        {
                            Fighter bram = new Fighter("Bram", 40, 10, 0);

                            bram.TakeBlow(4, true);

                            Assert.Equal(38, bram.Health);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 0, 10)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(5, 5, 1)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Negative_armour_is_refused
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(7, 14)
                    Passed: DamageTests.A_critical_hit_doubles_the_damage(1, 2)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(-1)
                    Passed: DamageTests.Resistance_outside_0_to_100_is_refused(101)
                    Passed: FighterTests.A_blow_lowers_health
                    Passed: FighterTests.A_critical_blow_does_double
                    Passed: FighterTests.Health_never_goes_below_0
                    Passed: FighterTests.The_log_says_how_much
                    Passed: FighterTests.A_critical_blow_through_heavy_armour_still_doubles
                    """,
                MustContain = ["// Emberfall's damage rules", "Damage.Critical(damage)", "A_critical_blow_through_heavy_armour_still_doubles"],
                MustNotContain = ["Bug 21", "attack * 2"],
                Hint = "Put back the two steps: int damage = Damage.Hit(attack, armour);, then if (critical) { damage = Damage.Critical(damage); }. Change nothing in the tests.",
                Solution = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(attack);
                            ArgumentOutOfRangeException.ThrowIfNegative(armour);
                            return Math.Max(1, attack - armour);
                        }

                        public static int Critical(int damage) => damage * 2;

                        public static int Resist(int damage, int percent)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegative(percent);
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(percent, 100);
                            return damage * (100 - percent) / 100;
                        }
                    }

                    class Fighter(string name, int maxHealth, int armour, int resistance)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = maxHealth;

                        public string TakeBlow(int attack, bool critical)
                        {
                            int damage = Damage.Hit(attack, armour);
                            if (critical)
                            {
                                damage = Damage.Critical(damage);
                            }

                            damage = Damage.Resist(damage, resistance);
                            Health = Math.Max(0, Health - damage);
                            return $"{Name} takes {damage} damage.";
                        }
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 0, 10)]
                        [InlineData(10, 3, 7)]
                        [InlineData(5, 5, 1)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }

                        [Fact]
                        public void Negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.Equal("attack", ex.ParamName);
                        }

                        [Fact]
                        public void Negative_armour_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(10, -1));

                            Assert.Equal("armour", ex.ParamName);
                        }

                        [Theory]
                        [InlineData(7, 14)]
                        [InlineData(1, 2)]
                        public void A_critical_hit_doubles_the_damage(int damage, int expected)
                        {
                            Assert.Equal(expected, Damage.Critical(damage));
                        }

                        [Theory]
                        [InlineData(20, 0, 20)]
                        [InlineData(20, 25, 15)]
                        [InlineData(15, 50, 7)]
                        [InlineData(20, 100, 0)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.Equal(expected, Damage.Resist(damage, percent));
                        }

                        [Theory]
                        [InlineData(-1)]
                        [InlineData(101)]
                        public void Resistance_outside_0_to_100_is_refused(int percent)
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Resist(20, percent));
                        }
                    }

                    public class FighterTests
                    {
                        private readonly Fighter _ayla;

                        public FighterTests()
                        {
                            _ayla = new Fighter("Ayla", 50, 3, 25);
                        }

                        [Fact]
                        public void A_blow_lowers_health()
                        {
                            _ayla.TakeBlow(11, false);

                            Assert.Equal(44, _ayla.Health);
                        }

                        [Fact]
                        public void A_critical_blow_does_double()
                        {
                            _ayla.TakeBlow(11, true);

                            Assert.Equal(38, _ayla.Health);
                        }

                        [Fact]
                        public void Health_never_goes_below_0()
                        {
                            _ayla.TakeBlow(200, true);

                            Assert.Equal(0, _ayla.Health);
                        }

                        [Fact]
                        public void The_log_says_how_much()
                        {
                            string line = _ayla.TakeBlow(11, false);

                            Assert.Equal("Ayla takes 6 damage.", line);
                        }

                        [Fact]
                        public void A_critical_blow_through_heavy_armour_still_doubles()
                        {
                            Fighter bram = new Fighter("Bram", 40, 10, 0);

                            bram.TakeBlow(4, true);

                            Assert.Equal(38, bram.Health);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.4.10.d1",
                Prompt = """
                    Every row of the resistance theory fails, the first with `Expected: 20` and `Actual: 2000`. The rows are right: the rule has its brackets in the wrong place, so `percent / 100` is worked out first, and with ints that's 0 for anything under 100. Fix Resist, so the report says:

                    ```text
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)
                    ```
                    """,
                BrokenCode = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Resist(int damage, int percent) => damage * (100 - percent / 100);
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(20, 0, 20)]
                        [InlineData(20, 25, 15)]
                        [InlineData(15, 50, 7)]
                        [InlineData(20, 100, 0)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.Equal(expected, Damage.Resist(damage, percent));
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)",
                Hint = "The share kept is 100 - percent, out of 100. Multiply the damage by that first, then divide the whole thing by 100.",
                Solution = """
                    // Emberfall's damage rules
                    using Xunit;

                    static class Damage
                    {
                        public static int Resist(int damage, int percent) => damage * (100 - percent) / 100;
                    }

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(20, 0, 20)]
                        [InlineData(20, 25, 15)]
                        [InlineData(15, 50, 7)]
                        [InlineData(20, 100, 0)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.Equal(expected, Damage.Resist(damage, percent));
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In what order does a fighter take a blow?",
                null,
                ["Armour, then the critical, then resistance, and health never below 0", "Critical, then armour, then resistance", "Resistance, then armour, then the critical", "Whichever order the caller chooses"],
                0,
                "The order changes the answer at the edges, so it's part of the rule, and the tests pin it down."),
            new QuizQuestion(
                "Every test still passed after TakeBlow was tidied. Why didn't they catch bug 21?",
                null,
                ["None of them took a critical blow that couldn't get through the armour, the one case the change broke", "The tests were wrong", "Tests can't catch bugs in tidied code", "Critical hits can't be tested"],
                0,
                "Tests only check the cases they're given. The regression test adds the missing case, so it can never slip through again."),
            new QuizQuestion(
                "Why is the regression test written before the fix?",
                null,
                ["To see it fail, which proves it catches the bug", "Because tests must always be written first", "So the fix can be smaller", "It isn't: it's written after"],
                0,
                "A regression test you never saw fail might pass whether or not the bug is there."),
            new QuizQuestion(
                "Why are Damage and Fighter kept apart from any screen or menu?",
                null,
                ["So tests can call them straight away, and Emberfall's Unity project can use them unchanged", "Because static classes can't print", "Because tests can't run in Unity", "So they run faster"],
                0,
                "Rules in plain C# classes are testable on their own, and they don't care whether the game around them is on a phone or in Unity."),
            new QuizQuestion(
                "Why is Bram made inside his test, while Ayla is made in the constructor?",
                null,
                ["Every FighterTests test needs Ayla, but only the regression test needs Bram", "Bram can't be made in a constructor", "Ayla is static", "Two fighters can't be made in one place"],
                0,
                "Setup is for what every test in the class needs. Arrange what only one test needs inside that test."),
        ],
        RecapCards =
        [
            new RecapCard("4.4.10.c1", "How do you build a set of rules with tests?", "One rule at a time, each with tests that pin it down, running every test after every step so an older rule that breaks is caught at once."),
            new RecapCard("4.4.10.c2", "What do you do with a bug report?", "Write a regression test that does what the player did, see it fail, fix the code, see it pass, and keep the test."),
            new RecapCard("4.4.10.c3", "Why test whole blows on a fighter, not the methods inside?", "Tests that check what a blow does keep working when the inside is rewritten, so they guard the rules, not the way they happen to be coded."),
        ],
    };
}
