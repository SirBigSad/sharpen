namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 4.5, Test doubles and TDD: testing code that leans on things outside it, then writing the tests first. Spotting
/// hidden dependencies, and handing a rule the value it needs; dependency injection through constructors, typed as
/// interfaces; test doubles written by hand: fakes that work in a simple way, and mocks that record their calls; a fake
/// clock derived from TimeProvider, and dice behind an interface, so tests are deterministic; test-driven development and
/// its red, green, refactor loop; integration tests that join real classes in memory; and snapshot tests that compare a
/// whole output with the text kept in the test, ending with the inn's booking desk, built test first. It's for someone
/// who has finished Parts 1 to 3 and units 4.1 to 4.4. No mocking library is used: every double is a class the learner
/// writes. Nothing uses Random, which unit 6.5 teaches, or the real clock in its output, files wait for unit 4.7, and no
/// example or solution ends with an uncaught exception: a failed test is reported, never a crash.
/// </summary>
internal static class Unit_4_5
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        CodeThatsHardToTest(),
        PassingDependenciesIn(),
        FakesStandInsThatWork(),
        MocksStandInsThatRemember(),
        TestingTimeAndRandomness(),
        TestDrivenDevelopment(),
        RedGreenRefactor(),
        TestingPiecesTogether(),
        SnapshotTests(),
        ProjectTheInnsBookingDesk(),
    ];

    private static LessonContent CodeThatsHardToTest() => new()
    {
        LessonId = "4.5.1",
        Concept = """
            Unit 4.4 tested rules like `Damage.Hit(10, 3)`: a method that's handed everything it needs and gives back an answer. The test chooses the values, so it knows what the answer should be. Plenty of code isn't like that. It reaches out and grabs what it needs: the time from the clock, a roll of the dice, a line from the keyboard, a value kept in a static class.

            A **hidden dependency** is something a class uses without being given it, such as the clock or a file, which makes the class hard to test. It's hidden because nothing on the outside says it's there. This method looks as if it needs nothing at all:

            ```
            static class Inn
            {
                public static bool IsOpen()
                {
                    int hour = DateTime.Now.Hour;
                    return hour >= 8 && hour < 22;
                }
            }
            ```

            A test of it can't choose the hour. `Assert.True(Inn.IsOpen())` passes at noon and fails at midnight, and not a line of code changed in between. The edges, 7:59 and 22:00, where bugs like to live (lesson 4.4.9), could only be tested by staying up for them.

            **Why you'd want to spot them.** Emberfall's rules lean on the world outside them all the time: the inn's hours and rested XP on the clock, every blow on the dice, every save on a file. Each of those rules needs tests, and a test can only check what it controls.

            Think of a cook who goes to the market herself for every dish. Ask for the same stew twice and you get two different stews, because the market had different things each time. Hand her the ingredients, and you can see exactly what she makes from them.

            **The signs.** Look inside a class for anything it uses that it wasn't handed:

            - The clock: `DateTime.Now`, `DateTime.Today` or `TimeProvider.System` inside a rule.
            - Chance: dice that roll inside the rule. Real randomness comes in unit 6.5.
            - The screen and the keyboard: `Console.WriteLine` or `Console.ReadLine` inside a rule. An answer that's printed instead of given back can't be checked by an assert.
            - **Global state** (lesson 2.6.5): a static property any code can change, or a singleton. A test has to set it, and whatever one test sets is still there for the next one.
            - A detail made with new inside the class, such as `new BattleLog()`. Nobody can hand it a different one.
            - Files, which unit 4.7 brings.

            **The first fix: hand it the value.** When a rule only needs to know a value, make the value a parameter. The rule stops looking, and starts being told:

            ```
            using Xunit;

            static class Inn
            {
                public static bool IsOpen(int hour) => hour >= 8 && hour < 22;
            }

            public class InnTests
            {
                [Fact]
                public void The_inn_is_open_at_9()
                {
                    Assert.True(Inn.IsOpen(9));
                }

                [Fact]
                public void The_inn_is_shut_at_23()
                {
                    Assert.False(Inn.IsOpen(23));
                }
            }
            ```

            ```text
            Passed: InnTests.The_inn_is_open_at_9
            Passed: InnTests.The_inn_is_shut_at_23
            ```

            **Piece by piece:**

            - `IsOpen(int hour)` says what it needs in its first line. Nothing is hidden any more.
            - The tests choose the hours: 9 for open, 23 for shut. They pass at any time of day, every time.
            - The game still reads the clock, but once, outside the rule: `Inn.IsOpen(DateTime.Now.Hour)`. It's the **functional core, imperative shell** of lesson 3.10.8: rules in the middle that are only handed values, and a thin outside that reads the clock and the keyboard and does the printing.

            **Answers, not printing.** The screen works the same way. A rule that prints `Sold the rope for 3 gold.` gives a test nothing to compare. Give the line back with return, and let the outside print it.

            **The rules:**

            1. Look inside each class for what it uses but isn't handed: the clock, dice, the screen, static values, things made with new.
            2. When a rule needs a value, make the value a parameter.
            3. Give answers back, and leave the printing to the outside.
            4. Read the clock and the keyboard once, at the outside, and pass in what you got.

            **Common mistakes:**

            - Adding the parameter but still reading the clock inside, so the test's hour is ignored.
            - A test that sets a static value and leaves it set, so the next test starts from it.
            - A test of a method that only prints. It has nothing to assert, so it passes whatever the method prints.
            - Forgetting an old call. Once IsOpen takes an hour, `Inn.IsOpen()` is **CS7036**, There is no argument given that corresponds to the required parameter 'hour' of 'Inn.IsOpen(int)'.

            Some code has to ask again and again, at the moment it decides: a fight rolls the dice on every blow. A value handed in once won't do for that. The next lesson hands it the thing itself.
            """,
        UnderTheHood = """
            **Why "hidden".** A method's parameters, and a class's constructor, are its list of needs. A test reads that list and hands over each thing on it. A hidden dependency is a need left off the list: the code still needs it, but the test can't see that, so it can't hand over anything of its own choosing.

            **Not everything counts.** Math.Max, string and List give the same answers every time, so using them directly is fine. A dependency becomes a problem when it changes outside the test's control: the time, chance, a file someone else wrote, a value another test left behind.

            **Order.** Sharpen runs a file's tests in the order they're written, so a leak through a static value shows up the same way every run. xUnit on a PC doesn't promise any order (lesson 4.4.8), so there a test that leaks can pass on one run and fail on the next: a test nobody can trust.

            **What comes next.** The rest of this unit is about what to do with dependencies: hand them in (lesson 4.5.2), swap them for stand-ins in tests (lessons 4.5.3 and 4.5.4), and take control of the clock and the dice (lesson 4.5.5).
            """,
        Examples =
        [
            new WorkedExample(
                "A rule that leans on a global",
                """
                using Xunit;

                static class GameClock
                {
                    public static int Hour { get; set; } = 12;
                }

                static class Inn
                {
                    public static bool IsOpen() => GameClock.Hour >= 8 && GameClock.Hour < 22;
                }

                public class InnTests
                {
                    [Fact]
                    public void The_inn_is_shut_at_23()
                    {
                        GameClock.Hour = 23;

                        Assert.False(Inn.IsOpen());
                    }

                    [Fact]
                    public void The_inn_is_open_at_noon()
                    {
                        Assert.True(Inn.IsOpen());
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: InnTests.The_inn_is_shut_at_23
                Failed: InnTests.The_inn_is_open_at_noon
                    Assert.True() failed: it was false.
                ```

                The game keeps the hour in GameClock, a static class, and IsOpen reads it from there. Nothing in `IsOpen()` says so: that's the hidden dependency.

                The first test sets the hour to 23, which is the only way it can test the night. The second expects the hour GameClock starts with, 12. But a static property belongs to the class, not to any one test, so the 23 is still there, and the inn is shut. Run the second test on its own and it passes. Its result depends on which tests ran before it.

                **Try this:** change IsOpen to `public static bool IsOpen(int hour) => hour >= 8 && hour < 22;`, delete GameClock, and pass 23 and 12 in the tests. Both pass, in any order.
                """),
            new WorkedExample(
                "Give the answer back",
                """
                using Xunit;

                static class Rest
                {
                    public static string Wake(int hoursSlept)
                    {
                        int restored = Math.Min(100, hoursSlept * 15);
                        return $"You wake rested, {restored}% restored.";
                    }
                }

                public class RestTests
                {
                    [Fact]
                    public void Six_hours_restores_90_percent()
                    {
                        Assert.Equal("You wake rested, 90% restored.", Rest.Wake(6));
                    }

                    [Fact]
                    public void Rest_stops_at_100_percent()
                    {
                        Assert.Equal("You wake rested, 100% restored.", Rest.Wake(8));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: RestTests.Six_hours_restores_90_percent
                Passed: RestTests.Rest_stops_at_100_percent
                ```

                An earlier Wake was `void`, and printed its line with Console.WriteLine. A test of it could only call it and check that nothing threw: there was no answer to compare. Now it gives the line back, and the tests compare it with the line worked out by hand: 6 × 15 is 90, and 8 × 15 is 120, which stops at 100.

                The game prints the line, outside the rule: `Console.WriteLine(Rest.Wake(6));`.

                **Try this:** change 15 to 20 in Wake. The first test fails, and its message shows both lines, `90%` against `100%`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                static class Rules
                {
                    public static int Price(int nights) => nights;
                    public static bool IsNight(int hour) => hour < 6 || hour >= 20;
                    public static bool CanRest() => DateTime.Now.Hour >= 20;
                }
                """,
                "Which method can a test not control?",
                ["CanRest", "Price", "IsNight", "None of them: all three are static"],
                0,
                "CanRest reads the clock inside itself, so its answer depends on when the test runs. Price and IsNight are handed everything they use."),
            new PredictQuestion(
                """
                using Xunit;

                static class Inn
                {
                    public static void Greet(string name) => Console.WriteLine($"Welcome, {name}!");
                }

                public class InnTests
                {
                    [Fact]
                    public void Greets_the_guest_by_name()
                    {
                        Inn.Greet("Bram");
                    }
                }
                """,
                "Greet has a bug: it should say \"Welcome back\". What line does the test report give?",
                ["Passed: InnTests.Greets_the_guest_by_name", "Failed: InnTests.Greets_the_guest_by_name", "Welcome, Bram!", "None: a test without an assert doesn't build"],
                0,
                "Greet prints its line and gives nothing back, so the test has nothing to check. A test passes when nothing throws, so it passes whatever Greet prints."),
            new PredictQuestion(
                """
                using Xunit;

                static class Weather
                {
                    public static bool Raining { get; set; }
                }

                static class Road
                {
                    public static int DaysToTravel(int days) => Weather.Raining ? days * 2 : days;
                }

                public class RoadTests
                {
                    [Fact]
                    public void Rain_doubles_the_journey()
                    {
                        Weather.Raining = true;

                        Assert.Equal(6, Road.DaysToTravel(3));
                    }

                    [Fact]
                    public void A_dry_journey_takes_its_days()
                    {
                        Assert.Equal(3, Road.DaysToTravel(3));
                    }
                }
                """,
                "Sharpen runs the tests in the order they're written. What does the report say?",
                ["Passed for the first test, Failed for the second", "Passed for both", "Failed for the first test, Passed for the second", "Failed for both"],
                0,
                "The first test leaves Raining set to true. The second never sets it, so it still sees rain, and gets 6 days instead of 3."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.5.1.e1",
                Tier = ExerciseTier.Core,
                Title = "The inn's hours, handed in",
                Prompt = """
                    Write a static class `Inn` with `public static bool IsOpen(int hour)`: open from 8 until 22, so 8 is open and 22 is shut. Then a test class `InnTests` with two facts: `The_inn_is_open_at_9` and `The_inn_is_shut_at_23`. The report should say:

                    ```text
                    Passed: InnTests.The_inn_is_open_at_9
                    Passed: InnTests.The_inn_is_shut_at_23
                    ```
                    """,
                ExpectedOutput = """
                    Passed: InnTests.The_inn_is_open_at_9
                    Passed: InnTests.The_inn_is_shut_at_23
                    """,
                MustContain = ["public static bool IsOpen(int hour)", "Inn.IsOpen(9)", "Inn.IsOpen(23)"],
                MustNotContain = ["DateTime"],
                Hint = "IsOpen is hour >= 8 && hour < 22. One test uses Assert.True, the other Assert.False.",
                Solution = """
                    using Xunit;

                    static class Inn
                    {
                        public static bool IsOpen(int hour) => hour >= 8 && hour < 22;
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void The_inn_is_open_at_9()
                        {
                            Assert.True(Inn.IsOpen(9));
                        }

                        [Fact]
                        public void The_inn_is_shut_at_23()
                        {
                            Assert.False(Inn.IsOpen(23));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Take the clock out",
                Prompt = """
                    The tests below are already written for the edges of the inn's hours, but IsOpen reads the clock inside itself, so they can't hand it an hour, and the file doesn't build. Change IsOpen so it takes `int hour` and never looks at the clock. The report should say:

                    ```text
                    Passed: InnTests.The_inn_opens_at_8_and_shuts_at_22(7, false)
                    Passed: InnTests.The_inn_opens_at_8_and_shuts_at_22(8, true)
                    Passed: InnTests.The_inn_opens_at_8_and_shuts_at_22(21, true)
                    Passed: InnTests.The_inn_opens_at_8_and_shuts_at_22(22, false)
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Inn
                    {
                        public static bool IsOpen()
                        {
                            int hour = DateTime.Now.Hour;
                            return hour >= 8 && hour < 22;
                        }
                    }

                    public class InnTests
                    {
                        [Theory]
                        [InlineData(7, false)]
                        [InlineData(8, true)]
                        [InlineData(21, true)]
                        [InlineData(22, false)]
                        public void The_inn_opens_at_8_and_shuts_at_22(int hour, bool open)
                        {
                            Assert.Equal(open, Inn.IsOpen(hour));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: InnTests.The_inn_opens_at_8_and_shuts_at_22(7, false)
                    Passed: InnTests.The_inn_opens_at_8_and_shuts_at_22(8, true)
                    Passed: InnTests.The_inn_opens_at_8_and_shuts_at_22(21, true)
                    Passed: InnTests.The_inn_opens_at_8_and_shuts_at_22(22, false)
                    """,
                MustContain = ["IsOpen(int hour)"],
                MustNotContain = ["DateTime"],
                Hint = "The hour becomes the parameter, so the line that reads the clock has nothing left to do. Delete it.",
                Solution = """
                    using Xunit;

                    static class Inn
                    {
                        public static bool IsOpen(int hour) => hour >= 8 && hour < 22;
                    }

                    public class InnTests
                    {
                        [Theory]
                        [InlineData(7, false)]
                        [InlineData(8, true)]
                        [InlineData(21, true)]
                        [InlineData(22, false)]
                        public void The_inn_opens_at_8_and_shuts_at_22(int hour, bool open)
                        {
                            Assert.Equal(open, Inn.IsOpen(hour));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.1.e3",
                Tier = ExerciseTier.Core,
                Title = "A receipt you can check",
                Prompt = """
                    Write a static class `Shop` with `public static string Receipt(string item, int price, int gold)`. It gives back the line, without printing it: `Sold the rope for 3 gold. 7 left.` when the gold is enough, and `You can't afford the sword.` when the price is more than the gold. Then a test class `ShopTests` with two facts: `A_sale_says_how_much_gold_is_left` (a rope for 3 with 10 gold) and `A_sale_you_cant_afford_is_refused` (a sword for 40 with 10 gold):

                    ```text
                    Passed: ShopTests.A_sale_says_how_much_gold_is_left
                    Passed: ShopTests.A_sale_you_cant_afford_is_refused
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ShopTests.A_sale_says_how_much_gold_is_left
                    Passed: ShopTests.A_sale_you_cant_afford_is_refused
                    """,
                MustContain = ["public static string Receipt(string item, int price, int gold)", "Shop.Receipt(\"rope\", 3, 10)", "Shop.Receipt(\"sword\", 40, 10)"],
                MustNotContain = ["Console"],
                Hint = "Receipt is one ?: (lesson 1.12.1): price > gold picks the refusal, and otherwise the sale, with {gold - price} for what's left.",
                Solution = """
                    using Xunit;

                    static class Shop
                    {
                        public static string Receipt(string item, int price, int gold) =>
                            price > gold ? $"You can't afford the {item}." : $"Sold the {item} for {price} gold. {gold - price} left.";
                    }

                    public class ShopTests
                    {
                        [Fact]
                        public void A_sale_says_how_much_gold_is_left()
                        {
                            Assert.Equal("Sold the rope for 3 gold. 7 left.", Shop.Receipt("rope", 3, 10));
                        }

                        [Fact]
                        public void A_sale_you_cant_afford_is_refused()
                        {
                            Assert.Equal("You can't afford the sword.", Shop.Receipt("sword", 40, 10));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.1.e4",
                Tier = ExerciseTier.Core,
                Title = "The setting that leaks",
                Prompt = """
                    Foe.Health reads the difficulty from a static class, so the first test has to set it, and the second test inherits the setting:

                    ```text
                    Passed: FoeTests.On_hard_foes_have_half_as_much_again
                    Failed: FoeTests.On_normal_foes_have_their_base_health
                    ```

                    Hand Health the difficulty instead, as `Health(int baseHealth, bool hard)`, delete Settings, and pass true or false in each test, so both pass:

                    ```text
                    Passed: FoeTests.On_hard_foes_have_half_as_much_again
                    Passed: FoeTests.On_normal_foes_have_their_base_health
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Settings
                    {
                        public static bool Hard { get; set; }
                    }

                    static class Foe
                    {
                        public static int Health(int baseHealth) => Settings.Hard ? baseHealth * 3 / 2 : baseHealth;
                    }

                    public class FoeTests
                    {
                        [Fact]
                        public void On_hard_foes_have_half_as_much_again()
                        {
                            Settings.Hard = true;

                            Assert.Equal(60, Foe.Health(40));
                        }

                        [Fact]
                        public void On_normal_foes_have_their_base_health()
                        {
                            Assert.Equal(40, Foe.Health(40));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: FoeTests.On_hard_foes_have_half_as_much_again
                    Passed: FoeTests.On_normal_foes_have_their_base_health
                    """,
                MustContain = ["Health(int baseHealth, bool hard)"],
                MustNotContain = ["Settings"],
                Hint = "Health uses hard where it used Settings.Hard. The tests call Foe.Health(40, true) and Foe.Health(40, false), and the line that set Settings.Hard goes.",
                Solution = """
                    using Xunit;

                    static class Foe
                    {
                        public static int Health(int baseHealth, bool hard) => hard ? baseHealth * 3 / 2 : baseHealth;
                    }

                    public class FoeTests
                    {
                        [Fact]
                        public void On_hard_foes_have_half_as_much_again()
                        {
                            Assert.Equal(60, Foe.Health(40, true));
                        }

                        [Fact]
                        public void On_normal_foes_have_their_base_health()
                        {
                            Assert.Equal(40, Foe.Health(40, false));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Rested XP",
                Prompt = """
                    While the hero is away, rested XP builds up: 10 XP for every hour away, but never more than 240. The game works out the hours from the clock when the player comes back, and hands them to the rule. Write a static class `RestedXp` with `public static int Earned(int hoursAway)`, and a theory `Rested_xp_is_10_an_hour_up_to_240(int hoursAway, int expected)` in `RestedXpTests` with rows for 0, 5, 24 and 30 hours, in that order:

                    ```text
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(0, 0)
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(5, 50)
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(24, 240)
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(30, 240)
                    ```
                    """,
                ExpectedOutput = """
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(0, 0)
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(5, 50)
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(24, 240)
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(30, 240)
                    """,
                MustContain = ["public static int Earned(int hoursAway)", "[Theory]"],
                MustNotContain = ["DateTime"],
                Hint = "Earned is Math.Min(240, hoursAway * 10). Each row is [InlineData(hours, expected)], with the answer worked out by hand.",
                Solution = """
                    using Xunit;

                    static class RestedXp
                    {
                        public static int Earned(int hoursAway) => Math.Min(240, hoursAway * 10);
                    }

                    public class RestedXpTests
                    {
                        [Theory]
                        [InlineData(0, 0)]
                        [InlineData(5, 50)]
                        [InlineData(24, 240)]
                        [InlineData(30, 240)]
                        public void Rested_xp_is_10_an_hour_up_to_240(int hoursAway, int expected)
                        {
                            Assert.Equal(expected, RestedXp.Earned(hoursAway));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two things hidden in one method",
                Prompt = """
                    Patrol.Report hides two dependencies: the clock, and the wolves seen, kept in a static class. Change it to `Report(int hour, int wolvesSeen)`, delete Wolves, and write `PatrolTests` with two facts: `At_night_twice_as_many_wolves_are_expected` (hour 22, 3 wolves seen, so `Night patrol: 6 wolves expected.`) and `By_day_the_wolves_seen_are_expected` (hour 10, 3 wolves seen, so `Day patrol: 3 wolves expected.`):

                    ```text
                    Passed: PatrolTests.At_night_twice_as_many_wolves_are_expected
                    Passed: PatrolTests.By_day_the_wolves_seen_are_expected
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Patrol
                    {
                        public static string Report()
                        {
                            int hour = DateTime.Now.Hour;
                            bool night = hour < 6 || hour >= 20;
                            return night ? $"Night patrol: {Wolves.Seen * 2} wolves expected." : $"Day patrol: {Wolves.Seen} wolves expected.";
                        }
                    }

                    static class Wolves
                    {
                        public static int Seen { get; set; } = 3;
                    }

                    // Write PatrolTests here.
                    """,
                ExpectedOutput = """
                    Passed: PatrolTests.At_night_twice_as_many_wolves_are_expected
                    Passed: PatrolTests.By_day_the_wolves_seen_are_expected
                    """,
                MustContain = ["Report(int hour, int wolvesSeen)", "Patrol.Report(22, 3)", "Patrol.Report(10, 3)"],
                MustNotContain = ["DateTime", "Wolves.Seen"],
                Hint = "Both hidden things become parameters, and the line that read the clock goes. Each test is one Assert.Equal of the whole line.",
                Solution = """
                    using Xunit;

                    static class Patrol
                    {
                        public static string Report(int hour, int wolvesSeen)
                        {
                            bool night = hour < 6 || hour >= 20;
                            return night ? $"Night patrol: {wolvesSeen * 2} wolves expected." : $"Day patrol: {wolvesSeen} wolves expected.";
                        }
                    }

                    public class PatrolTests
                    {
                        [Fact]
                        public void At_night_twice_as_many_wolves_are_expected()
                        {
                            Assert.Equal("Night patrol: 6 wolves expected.", Patrol.Report(22, 3));
                        }

                        [Fact]
                        public void By_day_the_wolves_seen_are_expected()
                        {
                            Assert.Equal("Day patrol: 3 wolves expected.", Patrol.Report(10, 3));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.1.e7",
                Tier = ExerciseTier.Core,
                Title = "From memory: a blessing's minutes",
                Prompt = """
                    Without looking back, write a static class `Blessing` with `public static bool IsActive(int minutesSinceCast)`: a blessing lasts 60 minutes, so it's active at 59 and gone at 60. Test it in `BlessingTests` with a theory `A_blessing_lasts_60_minutes(int minutesSinceCast, bool active)` and rows for 0, 59 and 60 minutes:

                    ```text
                    Passed: BlessingTests.A_blessing_lasts_60_minutes(0, true)
                    Passed: BlessingTests.A_blessing_lasts_60_minutes(59, true)
                    Passed: BlessingTests.A_blessing_lasts_60_minutes(60, false)
                    ```
                    """,
                ExpectedOutput = """
                    Passed: BlessingTests.A_blessing_lasts_60_minutes(0, true)
                    Passed: BlessingTests.A_blessing_lasts_60_minutes(59, true)
                    Passed: BlessingTests.A_blessing_lasts_60_minutes(60, false)
                    """,
                MustContain = ["public static bool IsActive(int minutesSinceCast)", "[Theory]"],
                MustNotContain = ["DateTime"],
                Hint = "Active means fewer than 60 minutes have passed: minutesSinceCast < 60.",
                Solution = """
                    using Xunit;

                    static class Blessing
                    {
                        public static bool IsActive(int minutesSinceCast) => minutesSinceCast < 60;
                    }

                    public class BlessingTests
                    {
                        [Theory]
                        [InlineData(0, true)]
                        [InlineData(59, true)]
                        [InlineData(60, false)]
                        public void A_blessing_lasts_60_minutes(int minutesSinceCast, bool active)
                        {
                            Assert.Equal(active, Blessing.IsActive(minutesSinceCast));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The tavern that opens at night",
                Prompt = """
                    The tavern opens at 18:00 and shuts at 02:00, so its hours cross midnight. Write a static class `Tavern` with two rules, each handed a TimeOnly (lesson 1.17.2):

                    - `public static bool IsOpen(TimeOnly time)`, using IsBetween.
                    - `public static string Sign(TimeOnly time)`: `Come in!` when it's open, and `Closed. We open at 18:00.` when it isn't.

                    InlineData can't hold a TimeOnly, so the theory takes the hour and minute and makes the time itself. Write `TavernTests` with a theory `The_tavern_opens_at_18_and_shuts_at_2(int hour, int minute, bool open)` for 17:59, 18:00, 01:59 and 02:00, then the facts `The_sign_welcomes_you_when_open` (at 20:00) and `The_sign_says_when_it_opens` (at 12:00):

                    ```text
                    Passed: TavernTests.The_tavern_opens_at_18_and_shuts_at_2(17, 59, false)
                    Passed: TavernTests.The_tavern_opens_at_18_and_shuts_at_2(18, 0, true)
                    Passed: TavernTests.The_tavern_opens_at_18_and_shuts_at_2(1, 59, true)
                    Passed: TavernTests.The_tavern_opens_at_18_and_shuts_at_2(2, 0, false)
                    Passed: TavernTests.The_sign_welcomes_you_when_open
                    Passed: TavernTests.The_sign_says_when_it_opens
                    ```
                    """,
                ExpectedOutput = """
                    Passed: TavernTests.The_tavern_opens_at_18_and_shuts_at_2(17, 59, false)
                    Passed: TavernTests.The_tavern_opens_at_18_and_shuts_at_2(18, 0, true)
                    Passed: TavernTests.The_tavern_opens_at_18_and_shuts_at_2(1, 59, true)
                    Passed: TavernTests.The_tavern_opens_at_18_and_shuts_at_2(2, 0, false)
                    Passed: TavernTests.The_sign_welcomes_you_when_open
                    Passed: TavernTests.The_sign_says_when_it_opens
                    """,
                MustContain = ["public static bool IsOpen(TimeOnly time)", "public static string Sign(TimeOnly time)", ".IsBetween(", "new TimeOnly(hour, minute)"],
                MustNotContain = ["DateTime"],
                Hint = "IsBetween(new TimeOnly(18, 0), new TimeOnly(2, 0)) crosses midnight by itself: the start counts as inside and the end doesn't. Sign calls IsOpen and picks a line with ?:.",
                Solution = """
                    using Xunit;

                    static class Tavern
                    {
                        public static bool IsOpen(TimeOnly time) => time.IsBetween(new TimeOnly(18, 0), new TimeOnly(2, 0));

                        public static string Sign(TimeOnly time) => IsOpen(time) ? "Come in!" : "Closed. We open at 18:00.";
                    }

                    public class TavernTests
                    {
                        [Theory]
                        [InlineData(17, 59, false)]
                        [InlineData(18, 0, true)]
                        [InlineData(1, 59, true)]
                        [InlineData(2, 0, false)]
                        public void The_tavern_opens_at_18_and_shuts_at_2(int hour, int minute, bool open)
                        {
                            Assert.Equal(open, Tavern.IsOpen(new TimeOnly(hour, minute)));
                        }

                        [Fact]
                        public void The_sign_welcomes_you_when_open()
                        {
                            Assert.Equal("Come in!", Tavern.Sign(new TimeOnly(20, 0)));
                        }

                        [Fact]
                        public void The_sign_says_when_it_opens()
                        {
                            Assert.Equal("Closed. We open at 18:00.", Tavern.Sign(new TimeOnly(12, 0)));
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.5.1.d1",
                Prompt = """
                    IsOpen was given an hour to make it testable, but one test still fails:

                    ```text
                    Passed: InnTests.The_inn_is_open_at_9
                    Failed: InnTests.The_inn_is_shut_at_23
                        Assert.False() failed: it was true.
                    ```

                    The parameter is there, but is it used? Fix IsOpen, and delete what it no longer needs, so the report says:

                    ```text
                    Passed: InnTests.The_inn_is_open_at_9
                    Passed: InnTests.The_inn_is_shut_at_23
                    ```
                    """,
                BrokenCode = """
                    using Xunit;

                    static class GameClock
                    {
                        public static int Hour { get; set; } = 12;
                    }

                    static class Inn
                    {
                        public static bool IsOpen(int hour) => GameClock.Hour >= 8 && GameClock.Hour < 22;
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void The_inn_is_open_at_9()
                        {
                            Assert.True(Inn.IsOpen(9));
                        }

                        [Fact]
                        public void The_inn_is_shut_at_23()
                        {
                            Assert.False(Inn.IsOpen(23));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: InnTests.The_inn_is_open_at_9
                    Passed: InnTests.The_inn_is_shut_at_23
                    """,
                Hint = "IsOpen still reads GameClock.Hour, which is 12 whatever the test hands it. The first test only passed by luck: 12 is open, and so is 9.",
                Solution = """
                    using Xunit;

                    static class Inn
                    {
                        public static bool IsOpen(int hour) => hour >= 8 && hour < 22;
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void The_inn_is_open_at_9()
                        {
                            Assert.True(Inn.IsOpen(9));
                        }

                        [Fact]
                        public void The_inn_is_shut_at_23()
                        {
                            Assert.False(Inn.IsOpen(23));
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a hidden dependency?",
                null,
                ["Something a class uses without being given it, such as the clock, so a test can't control it", "A dependency passed in through the constructor", "A private field", "A method nothing calls"],
                0,
                "Nothing on the outside of the class says it's there, so a test can't hand over anything of its own choosing."),
            new QuizQuestion(
                "Why is `int hour = DateTime.Now.Hour;` inside IsOpen a problem for tests?",
                null,
                ["A test can't choose the hour, so the answer depends on when the test runs", "DateTime.Now doesn't work inside a test", "It makes IsOpen too slow", "Tests can't call static methods"],
                0,
                "The same test passes at noon and fails at midnight. Handing IsOpen the hour lets every test choose it."),
            new QuizQuestion(
                "A rule prints its answer with Console.WriteLine and gives nothing back. What can a test of it check?",
                null,
                ["Only that it didn't throw: there's no answer to compare", "The printed line, with Assert.Equal", "Everything, as usual", "Nothing at all: the test won't build"],
                0,
                "An assert compares values. Give the line back with return, and let the outside of the program print it."),
            new QuizQuestion(
                "Where should a game read the real clock?",
                null,
                ["Once, at the outside of the program, passing the time into the rules", "Inside every rule that needs the time", "Inside each test", "Nowhere: games can't read the clock"],
                0,
                "The rules in the middle are only handed values, so tests can hand them any time they like."),
            new QuizQuestion(
                "Two tests use the same static property. What can go wrong?",
                null,
                ["Whatever one test sets is still there for the next, so a result depends on the order the tests run in", "Nothing: each test gets its own copy", "The second test won't build", "The property is reset to its default after each test"],
                0,
                "A static property belongs to the class, not to a test object, so a new test object doesn't reset it (lesson 4.4.8)."),
        ],
        RecapCards =
        [
            new RecapCard("4.5.1.c1", "What is a hidden dependency?", "Something a class uses without being handed it, such as the clock, dice, the screen, a static value or a file, so a test can't control it."),
            new RecapCard("4.5.1.c2", "How do you make a rule that reads the clock testable?", "Hand it the time as a parameter, and read the real clock once, at the outside of the program."),
            new RecapCard("4.5.1.c3", "Why should a rule give its answer back instead of printing it?", "An assert can check a value that's given back, but it can't check what was printed."),
        ],
    };

    private static LessonContent PassingDependenciesIn() => new()
    {
        LessonId = "4.5.2",
        Concept = """
            Lesson 4.5.1 handed rules the values they need. That works when a rule needs to know something once. But a fight rolls the dice on every blow, and the inn's desk writes in the guest book at every booking. That code needs the thing itself, the dice or the book, to use whenever it decides.

            **Dependency injection** is giving an object the things it depends on, usually through its constructor, instead of letting it make or find them itself. You've done it before: the hunter's battle log in lesson 2.7.4, and the loaded dice in lesson 2.19.5. Now it has a name, and in this unit it's what makes every class testable.

            **Why you'd want it.** A class that's handed its dependencies works the same with whatever it's handed. The game hands a fight real dice, which unit 6.5 makes. A test hands it dice loaded with a 6. In Part 5, Unity hands Emberfall's rules a log that shows its lines on the screen. The fight's code never changes.

            Think of a castle guard. He doesn't forge his own sword: the armoury hands him one. For a battle it's steel, and in the practice yard it's wood. He fights the same way with either, and the sergeant chooses which.

            **The smallest program:**

            ```
            Fight fight = new Fight(new LoadedDice([6, 2]));
            Console.WriteLine(fight.Blow(10));
            Console.WriteLine(fight.Blow(10));

            interface IDice
            {
                int Roll();
            }

            class LoadedDice(int[] rolls) : IDice
            {
                private int _next = 0;

                public int Roll()
                {
                    int roll = rolls[_next];
                    _next = (_next + 1) % rolls.Length;
                    return roll;
                }
            }

            class Fight
            {
                private readonly IDice _dice;

                public Fight(IDice dice)
                {
                    _dice = dice;
                }

                public int Blow(int attack) => _dice.Roll() == 6 ? attack * 2 : attack;
            }
            ```

            ```text
            20
            10
            ```

            **Piece by piece:**

            - `public Fight(IDice dice)` is the fight's list of needs. There's no way to make a Fight without handing it dice, so the dependency can't be hidden or forgotten.
            - The parameter is an IDice, an interface (lesson 2.10.1), not a particular class. Anything that can roll fits.
            - `private readonly IDice _dice;` keeps the dice for every blow, and readonly (lesson 2.2.4) means nothing swaps them later.
            - Fight never says new. It doesn't choose its dice: it's handed them.
            - The first line makes the real pieces and hands them in. That one place is the **composition root**: the one place, at the start of a program, where the real objects are made and handed to each other. Change it, and the fight gets different dice without a change to Fight.

            A primary constructor (lesson 2.4.7) does the same in one line: `class Fight(IDice dice)`, with its methods using `dice`. You'll see both.

            **In a test.** The test is its own composition root. `new Fight(new LoadedDice([6]))` makes a fight whose next roll is a 6, so the test knows exactly what Blow should give.

            **What to inject.** What changes, or what a test can't control: the clock, dice, the screen, files, a log. Not Math, string or List: they always give the same answers. And as lesson 2.7.4 said, what's needed for every job comes in through the constructor; what's needed for one job is a parameter of that method.

            **The rules:**

            1. A class lists what it needs in its constructor's parameters.
            2. Each one's type is an interface named for the need, such as IDice or IGuestBook.
            3. Keep it in a private readonly field, or use the primary constructor's parameter.
            4. Never make a dependency with new inside the class, and never reach for a static one.
            5. Make the real objects in the composition root, and hand them in.

            **Common mistakes:**

            - Leaving it out: `new Fight()` is **CS7036**, There is no argument given that corresponds to the required parameter 'dice' of 'Fight.Fight(IDice)'.
            - A class that doesn't say it implements the interface. Without `: IDice`, `new Fight(new LoadedDice([6]))` is **CS1503**, Argument 1: cannot convert from 'LoadedDice' to 'IDice'.
            - A class that says it does, but leaves out a method: **CS0535**, 'LoadedDice' does not implement interface member 'IDice.Roll()'.
            - `private readonly IDice _dice = new LoadedDice([6]);`. The field's type is an interface, but the class still chose its own dice, and the dependency is hidden again.
            """,
        UnderTheHood = """
            **Two halves of one idea.** Dependency inversion (lesson 2.19.5) says what type a dependency should be: an interface written for what the class needs. Dependency injection says how it arrives: handed in from outside. Together, Fight's code mentions only IDice, and the choice of dice lives in one place.

            **Containers.** Big .NET programs on a PC often use a container, such as the one in Microsoft.Extensions.DependencyInjection. You tell it which class to make for each interface, and it makes the objects and hands them to each other's constructors. It's the same idea, done by a library. Unit 11.6 wires a whole game together, and shows a composition root in Unity. A composition root written by hand, like the first line above, is right for programs this size, and it shows exactly what a container does.

            **Other ways in.** A dependency can also arrive through a settable property, or as a parameter of every method that uses it. A property is easy to forget to set, and then the first call fails, far from the mistake. The constructor makes forgetting impossible: the code won't build.

            **Why it matters for tests.** Every lesson from here on hands classes stand-ins: dice that roll what the test says, a guest book that only remembers its lines, a clock stopped at a chosen moment. None of that works unless the class takes its dependencies from outside.
            """,
        Words =
        [
            new GlossaryWord("composition root", "The one place, at the start of a program, where the real objects are made and handed to each other."),
        ],
        Examples =
        [
            new WorkedExample(
                "A fight handed its dice",
                """
                Fight fight = new Fight(new LoadedDice([6, 2]));
                Console.WriteLine(fight.Blow(10));
                Console.WriteLine(fight.Blow(10));

                interface IDice
                {
                    int Roll();
                }

                class LoadedDice(int[] rolls) : IDice
                {
                    private int _next = 0;

                    public int Roll()
                    {
                        int roll = rolls[_next];
                        _next = (_next + 1) % rolls.Length;
                        return roll;
                    }
                }

                class Fight
                {
                    private readonly IDice _dice;

                    public Fight(IDice dice)
                    {
                        _dice = dice;
                    }

                    public int Blow(int attack) => _dice.Roll() == 6 ? attack * 2 : attack;
                }
                """,
                """
                This prints:

                ```text
                20
                10
                ```

                The first line is the composition root: it makes the dice, loaded with 6 and then 2, and hands them to the fight. The first blow rolls the 6 and doubles 10 to 20. The second rolls the 2, and stays 10.

                Fight's constructor keeps the dice in `_dice`, and Blow asks them for a roll each time. Fight never knows whether its dice are loaded. When unit 6.5 brings real dice, they'll implement IDice too, and only the first line will change.

                **Try this:** load the dice with `[2, 6]` instead. The two lines swap round, and Fight hasn't changed.
                """),
            new WorkedExample(
                "Tests hand in their own dice",
                """
                using Xunit;

                interface IDice
                {
                    int Roll();
                }

                class LoadedDice(int[] rolls) : IDice
                {
                    private int _next = 0;

                    public int Roll()
                    {
                        int roll = rolls[_next];
                        _next = (_next + 1) % rolls.Length;
                        return roll;
                    }
                }

                class Fight(IDice dice)
                {
                    public int Blow(int attack) => dice.Roll() == 6 ? attack * 2 : attack;
                }

                public class FightTests
                {
                    [Fact]
                    public void A_six_doubles_the_blow()
                    {
                        Fight fight = new Fight(new LoadedDice([6]));

                        int damage = fight.Blow(10);

                        Assert.Equal(20, damage);
                    }

                    [Fact]
                    public void Any_other_roll_leaves_the_blow_as_it_is()
                    {
                        Fight fight = new Fight(new LoadedDice([3]));

                        int damage = fight.Blow(10);

                        Assert.Equal(10, damage);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: FightTests.A_six_doubles_the_blow
                Passed: FightTests.Any_other_roll_leaves_the_blow_as_it_is
                ```

                This Fight uses a primary constructor: `class Fight(IDice dice)`, and Blow uses `dice` straight away. It needs dice just as much as before.

                Each test arranges a fight with dice loaded for exactly the case it's about: a 6 for the doubling rule, a 3 for any other roll. Without dependency injection there'd be no way to choose the roll, and no way to test either rule on purpose.

                **Try this:** add a third test, `A_one_still_hits`, with dice loaded with `[1]` and an expected 10.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Fight fight = new Fight(new LoadedDice([6, 1, 6]));
                int total = 0;
                for (int i = 0; i < 4; i++)
                {
                    total += fight.Blow(5);
                }

                Console.WriteLine(total);

                interface IDice
                {
                    int Roll();
                }

                class LoadedDice(int[] rolls) : IDice
                {
                    private int _next = 0;

                    public int Roll()
                    {
                        int roll = rolls[_next];
                        _next = (_next + 1) % rolls.Length;
                        return roll;
                    }
                }

                class Fight(IDice dice)
                {
                    public int Blow(int attack) => dice.Roll() == 6 ? attack * 2 : attack;
                }
                """,
                "What does this print?",
                ["35", "25", "30", "Nothing: it crashes on the fourth blow, because there are only three rolls"],
                0,
                "The dice roll 6, 1, 6, and then start again with 6. The blows are 10, 5, 10 and 10, which make 35."),
            new PredictQuestion(
                """
                class Fight
                {
                    private readonly IDice _dice = new LoadedDice([6]);

                    public int Blow(int attack) => _dice.Roll() == 6 ? attack * 2 : attack;
                }
                """,
                "A test wants to check a blow with a roll of 3. What can it do?",
                ["Nothing: Fight chooses its own dice, so every roll is a 6", "Hand new LoadedDice([3]) to Fight's constructor", "Set fight._dice to new dice", "Call Roll before calling Blow"],
                0,
                "Fight has no constructor that takes dice, and _dice is private and readonly. The dependency is hidden, so the test can't choose the roll."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.5.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Hand the fight its dice",
                Prompt = """
                    Write an interface `IDice` with `int Roll();`, and a class `LoadedDice` with a primary constructor taking `int[] rolls`, which gives back the rolls in order and starts again after the last. Then a class `Fight` with a constructor `public Fight(IDice dice)` that keeps the dice in `private readonly IDice _dice;`, and `public int Blow(int attack)`, which doubles the attack on a roll of 6. At the top, make a fight with dice loaded with 6 and 2, and print two blows of 10:

                    ```text
                    20
                    10
                    ```
                    """,
                ExpectedOutput = """
                    20
                    10
                    """,
                MustContain = ["interface IDice", "class LoadedDice", "public Fight(IDice dice)", "private readonly IDice _dice;"],
                Hint = "Roll takes rolls[_next], moves _next on with (_next + 1) % rolls.Length, and gives the roll back. The constructor's one line is _dice = dice;.",
                Solution = """
                    Fight fight = new Fight(new LoadedDice([6, 2]));
                    Console.WriteLine(fight.Blow(10));
                    Console.WriteLine(fight.Blow(10));

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Fight
                    {
                        private readonly IDice _dice;

                        public Fight(IDice dice)
                        {
                            _dice = dice;
                        }

                        public int Blow(int attack) => _dice.Roll() == 6 ? attack * 2 : attack;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The fight that chose its own dice",
                Prompt = """
                    These tests hand Fight their own dice, but Fight makes its own, so the file doesn't build: **CS1729**, 'Fight' does not contain a constructor that takes 1 arguments. Give Fight a constructor that takes an IDice and keeps it, instead of making dice itself. The report should say:

                    ```text
                    Passed: FightTests.A_six_doubles_the_blow
                    Passed: FightTests.Any_other_roll_leaves_the_blow_as_it_is
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Fight
                    {
                        private readonly IDice _dice = new LoadedDice([6]);

                        public int Blow(int attack) => _dice.Roll() == 6 ? attack * 2 : attack;
                    }

                    public class FightTests
                    {
                        [Fact]
                        public void A_six_doubles_the_blow()
                        {
                            Fight fight = new Fight(new LoadedDice([6]));

                            Assert.Equal(20, fight.Blow(10));
                        }

                        [Fact]
                        public void Any_other_roll_leaves_the_blow_as_it_is()
                        {
                            Fight fight = new Fight(new LoadedDice([3]));

                            Assert.Equal(10, fight.Blow(10));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: FightTests.A_six_doubles_the_blow
                    Passed: FightTests.Any_other_roll_leaves_the_blow_as_it_is
                    """,
                MustContain = ["(IDice dice)"],
                MustNotContain = ["_dice = new"],
                Hint = "The field keeps its type but loses its = new LoadedDice([6]). A constructor public Fight(IDice dice) sets it.",
                Solution = """
                    using Xunit;

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Fight
                    {
                        private readonly IDice _dice;

                        public Fight(IDice dice)
                        {
                            _dice = dice;
                        }

                        public int Blow(int attack) => _dice.Roll() == 6 ? attack * 2 : attack;
                    }

                    public class FightTests
                    {
                        [Fact]
                        public void A_six_doubles_the_blow()
                        {
                            Fight fight = new Fight(new LoadedDice([6]));

                            Assert.Equal(20, fight.Blow(10));
                        }

                        [Fact]
                        public void Any_other_roll_leaves_the_blow_as_it_is()
                        {
                            Fight fight = new Fight(new LoadedDice([3]));

                            Assert.Equal(10, fight.Blow(10));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A guest book handed in",
                Prompt = """
                    Write an interface `IGuestBook` with `void Write(string line);`, a class `ConsoleGuestBook` that implements it by printing the line, and a class `Desk` that's handed an IGuestBook in its constructor. Desk has `public void CheckIn(string guest, int nights)`, which writes `Ayla checks in for 2 nights.` in the book, or `night` for a single night. Desk never prints anything itself. At the top, the composition root makes a ConsoleGuestBook and a Desk, and checks in Ayla for 2 nights and Bram for 1:

                    ```text
                    Ayla checks in for 2 nights.
                    Bram checks in for 1 night.
                    ```
                    """,
                ExpectedOutput = """
                    Ayla checks in for 2 nights.
                    Bram checks in for 1 night.
                    """,
                MustContain = ["interface IGuestBook", "class ConsoleGuestBook : IGuestBook", "IGuestBook book"],
                MustNotContain = ["Console.WriteLine($\""],
                Hint = "ConsoleGuestBook's Write is Console.WriteLine(line). Desk's CheckIn calls book.Write with the sentence, and {(nights == 1 ? \"night\" : \"nights\")} picks the word.",
                Solution = """
                    IGuestBook book = new ConsoleGuestBook();
                    Desk desk = new Desk(book);
                    desk.CheckIn("Ayla", 2);
                    desk.CheckIn("Bram", 1);

                    interface IGuestBook
                    {
                        void Write(string line);
                    }

                    class ConsoleGuestBook : IGuestBook
                    {
                        public void Write(string line) => Console.WriteLine(line);
                    }

                    class Desk(IGuestBook book)
                    {
                        public void CheckIn(string guest, int nights) =>
                            book.Write($"{guest} checks in for {nights} {(nights == 1 ? "night" : "nights")}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.2.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Two dependencies",
                Prompt = """
                    Ambush chooses its own dice and prints straight to the console: two hidden dependencies. Hand it both, with a primary constructor taking `IDice dice, IGuestBook book`, so Check rolls the dice it was given and writes its line in the book it was given. The composition root makes dice loaded with 1 and 4 and a ConsoleGuestBook. It prints the same as before:

                    ```text
                    Wolves ambush the road!
                    The road is quiet.
                    ```
                    """,
                StarterCode = """
                    Ambush ambush = new Ambush();
                    ambush.Check();
                    ambush.Check();

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    interface IGuestBook
                    {
                        void Write(string line);
                    }

                    class ConsoleGuestBook : IGuestBook
                    {
                        public void Write(string line) => Console.WriteLine(line);
                    }

                    class Ambush
                    {
                        private readonly IDice _dice = new LoadedDice([1, 4]);

                        public void Check()
                        {
                            if (_dice.Roll() == 1)
                            {
                                Console.WriteLine("Wolves ambush the road!");
                            }
                            else
                            {
                                Console.WriteLine("The road is quiet.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Wolves ambush the road!
                    The road is quiet.
                    """,
                MustContain = ["IDice dice, IGuestBook book"],
                MustNotContain = ["= new LoadedDice", "Console.WriteLine(\"Wolves", "Console.WriteLine(\"The road"],
                Hint = "The field goes, and so do Ambush's Console.WriteLine calls: book.Write takes the line, and dice.Roll() == 1 picks which. The first line becomes new Ambush(new LoadedDice([1, 4]), new ConsoleGuestBook()).",
                Solution = """
                    Ambush ambush = new Ambush(new LoadedDice([1, 4]), new ConsoleGuestBook());
                    ambush.Check();
                    ambush.Check();

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    interface IGuestBook
                    {
                        void Write(string line);
                    }

                    class ConsoleGuestBook : IGuestBook
                    {
                        public void Write(string line) => Console.WriteLine(line);
                    }

                    class Ambush(IDice dice, IGuestBook book)
                    {
                        public void Check() => book.Write(dice.Roll() == 1 ? "Wolves ambush the road!" : "The road is quiet.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Picking a lock, roll by roll",
                Prompt = """
                    Write IDice and LoadedDice, then a class `Lockpick` handed an IDice through a primary constructor, with `public bool Opens(int difficulty)`: the lock opens when the roll is at least the difficulty. Test it with a theory in `LockpickTests` that loads the dice with the row's roll: `A_lock_opens_on_a_roll_of_at_least_its_difficulty(int roll, int difficulty, bool opened)`, with rows for rolls of 5, 4 and 3 against a difficulty of 4:

                    ```text
                    Passed: LockpickTests.A_lock_opens_on_a_roll_of_at_least_its_difficulty(5, 4, true)
                    Passed: LockpickTests.A_lock_opens_on_a_roll_of_at_least_its_difficulty(4, 4, true)
                    Passed: LockpickTests.A_lock_opens_on_a_roll_of_at_least_its_difficulty(3, 4, false)
                    ```
                    """,
                ExpectedOutput = """
                    Passed: LockpickTests.A_lock_opens_on_a_roll_of_at_least_its_difficulty(5, 4, true)
                    Passed: LockpickTests.A_lock_opens_on_a_roll_of_at_least_its_difficulty(4, 4, true)
                    Passed: LockpickTests.A_lock_opens_on_a_roll_of_at_least_its_difficulty(3, 4, false)
                    """,
                MustContain = ["class Lockpick(IDice dice)", "new LoadedDice([roll])", "[Theory]"],
                Hint = "Opens is dice.Roll() >= difficulty. In the theory, [roll] makes an array holding just the row's roll.",
                Solution = """
                    using Xunit;

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Lockpick(IDice dice)
                    {
                        public bool Opens(int difficulty) => dice.Roll() >= difficulty;
                    }

                    public class LockpickTests
                    {
                        [Theory]
                        [InlineData(5, 4, true)]
                        [InlineData(4, 4, true)]
                        [InlineData(3, 4, false)]
                        public void A_lock_opens_on_a_roll_of_at_least_its_difficulty(int roll, int difficulty, bool opened)
                        {
                            Lockpick lockpick = new Lockpick(new LoadedDice([roll]));

                            bool result = lockpick.Opens(difficulty);

                            Assert.Equal(opened, result);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.2.e6",
                Tier = ExerciseTier.Core,
                Title = "From memory: the trap",
                Prompt = """
                    Without looking back, write IDice and LoadedDice, then a class `Trap` handed an IDice, with `public int Spring(int damage)`: a roll of 1 means the hero dodges and takes 0, and any other roll means the full damage. Test it in `TrapTests` with two facts, `A_roll_of_1_dodges_the_trap` and `Any_other_roll_takes_the_damage` (a roll of 4), each springing a trap of 12:

                    ```text
                    Passed: TrapTests.A_roll_of_1_dodges_the_trap
                    Passed: TrapTests.Any_other_roll_takes_the_damage
                    ```
                    """,
                ExpectedOutput = """
                    Passed: TrapTests.A_roll_of_1_dodges_the_trap
                    Passed: TrapTests.Any_other_roll_takes_the_damage
                    """,
                MustContain = ["interface IDice", "class LoadedDice", "IDice dice", "Spring(12)"],
                Hint = "Spring is dice.Roll() == 1 ? 0 : damage. Each test makes its own trap, with dice loaded for its case.",
                Solution = """
                    using Xunit;

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Trap(IDice dice)
                    {
                        public int Spring(int damage) => dice.Roll() == 1 ? 0 : damage;
                    }

                    public class TrapTests
                    {
                        [Fact]
                        public void A_roll_of_1_dodges_the_trap()
                        {
                            Trap trap = new Trap(new LoadedDice([1]));

                            Assert.Equal(0, trap.Spring(12));
                        }

                        [Fact]
                        public void Any_other_roll_takes_the_damage()
                        {
                            Trap trap = new Trap(new LoadedDice([4]));

                            Assert.Equal(12, trap.Spring(12));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Swap the book, not the desk",
                Prompt = """
                    The innkeeper wants the guest book's lines numbered. Write a second class, `TidyGuestBook`, that implements IGuestBook and prints each line with its number in front, counting from 1. Then change only the composition root, so the desk is handed a TidyGuestBook. Leave Desk exactly as it is, and keep ConsoleGuestBook:

                    ```text
                    1. Ayla checks in for 2 nights.
                    2. Bram checks in for 1 night.
                    ```
                    """,
                StarterCode = """
                    IGuestBook book = new ConsoleGuestBook();
                    Desk desk = new Desk(book);
                    desk.CheckIn("Ayla", 2);
                    desk.CheckIn("Bram", 1);

                    interface IGuestBook
                    {
                        void Write(string line);
                    }

                    class ConsoleGuestBook : IGuestBook
                    {
                        public void Write(string line) => Console.WriteLine(line);
                    }

                    class Desk(IGuestBook book)
                    {
                        public void CheckIn(string guest, int nights) =>
                            book.Write($"{guest} checks in for {nights} {(nights == 1 ? "night" : "nights")}.");
                    }
                    """,
                ExpectedOutput = """
                    1. Ayla checks in for 2 nights.
                    2. Bram checks in for 1 night.
                    """,
                MustContain = ["class TidyGuestBook : IGuestBook", "new TidyGuestBook()", "class ConsoleGuestBook : IGuestBook"],
                Hint = "TidyGuestBook keeps a private int _lines. Write adds 1 to it, then prints $\"{_lines}. {line}\".",
                Solution = """
                    IGuestBook book = new TidyGuestBook();
                    Desk desk = new Desk(book);
                    desk.CheckIn("Ayla", 2);
                    desk.CheckIn("Bram", 1);

                    interface IGuestBook
                    {
                        void Write(string line);
                    }

                    class ConsoleGuestBook : IGuestBook
                    {
                        public void Write(string line) => Console.WriteLine(line);
                    }

                    class TidyGuestBook : IGuestBook
                    {
                        private int _lines = 0;

                        public void Write(string line)
                        {
                            _lines++;
                            Console.WriteLine($"{_lines}. {line}");
                        }
                    }

                    class Desk(IGuestBook book)
                    {
                        public void CheckIn(string guest, int nights) =>
                            book.Write($"{guest} checks in for {nights} {(nights == 1 ? "night" : "nights")}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The road to Ashford",
                Prompt = """
                    Write a journey that's handed its dice and its guest book. You'll need IDice, LoadedDice, IGuestBook and ConsoleGuestBook, then a class `Journey` with a primary constructor taking `IDice dice, IGuestBook book`, and `public void Travel(int days)`. Each day it rolls once and writes a line:

                    - a 1: `Day 2: wolves! You lose an hour.`, and the party is an hour later;
                    - a 6: `Day 4: a shortcut! You gain an hour.`, and the party is an hour less late;
                    - anything else: `Day 1: the road is quiet.`

                    At the end it writes `You arrive 2 hours late.` when the party is late, and `You arrive on time.` otherwise. The composition root hands it dice loaded with 3, 1, 1, 6 and 1, and travels for 5 days:

                    ```text
                    Day 1: the road is quiet.
                    Day 2: wolves! You lose an hour.
                    Day 3: wolves! You lose an hour.
                    Day 4: a shortcut! You gain an hour.
                    Day 5: wolves! You lose an hour.
                    You arrive 2 hours late.
                    ```
                    """,
                ExpectedOutput = """
                    Day 1: the road is quiet.
                    Day 2: wolves! You lose an hour.
                    Day 3: wolves! You lose an hour.
                    Day 4: a shortcut! You gain an hour.
                    Day 5: wolves! You lose an hour.
                    You arrive 2 hours late.
                    """,
                MustContain = ["IDice dice, IGuestBook book", "class ConsoleGuestBook : IGuestBook"],
                MustNotContain = ["Console.WriteLine($\"Day"],
                Hint = "Keep an int hoursLate in Travel. A for loop from day 1 to days rolls once each time; an if, else if and else pick the line and change hoursLate. Every line goes through book.Write.",
                Solution = """
                    Journey journey = new Journey(new LoadedDice([3, 1, 1, 6, 1]), new ConsoleGuestBook());
                    journey.Travel(5);

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    interface IGuestBook
                    {
                        void Write(string line);
                    }

                    class ConsoleGuestBook : IGuestBook
                    {
                        public void Write(string line) => Console.WriteLine(line);
                    }

                    class Journey(IDice dice, IGuestBook book)
                    {
                        public void Travel(int days)
                        {
                            int hoursLate = 0;
                            for (int day = 1; day <= days; day++)
                            {
                                int roll = dice.Roll();
                                if (roll == 1)
                                {
                                    hoursLate++;
                                    book.Write($"Day {day}: wolves! You lose an hour.");
                                }
                                else if (roll == 6)
                                {
                                    hoursLate--;
                                    book.Write($"Day {day}: a shortcut! You gain an hour.");
                                }
                                else
                                {
                                    book.Write($"Day {day}: the road is quiet.");
                                }
                            }

                            book.Write(hoursLate > 0 ? $"You arrive {hoursLate} hours late." : "You arrive on time.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.5.2.d1",
                Prompt = """
                    Fight takes its dice in the constructor, yet the test with a roll of 3 still gets a doubled blow:

                    ```text
                    Passed: FightTests.A_six_doubles_the_blow
                    Failed: FightTests.Any_other_roll_leaves_the_blow_as_it_is
                        Assert.Equal() failed
                        Expected: 10
                        Actual:   20
                    ```

                    Look at what the constructor keeps. Fix it, so the report says:

                    ```text
                    Passed: FightTests.A_six_doubles_the_blow
                    Passed: FightTests.Any_other_roll_leaves_the_blow_as_it_is
                    ```
                    """,
                BrokenCode = """
                    using Xunit;

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Fight
                    {
                        private readonly IDice _dice;

                        public Fight(IDice dice)
                        {
                            _dice = new LoadedDice([6]);
                        }

                        public int Blow(int attack) => _dice.Roll() == 6 ? attack * 2 : attack;
                    }

                    public class FightTests
                    {
                        [Fact]
                        public void A_six_doubles_the_blow()
                        {
                            Fight fight = new Fight(new LoadedDice([6]));

                            Assert.Equal(20, fight.Blow(10));
                        }

                        [Fact]
                        public void Any_other_roll_leaves_the_blow_as_it_is()
                        {
                            Fight fight = new Fight(new LoadedDice([3]));

                            Assert.Equal(10, fight.Blow(10));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: FightTests.A_six_doubles_the_blow
                    Passed: FightTests.Any_other_roll_leaves_the_blow_as_it_is
                    """,
                Hint = "The constructor is handed dice, then ignores them and makes its own, loaded with a 6. Keep the dice it was handed.",
                Solution = """
                    using Xunit;

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Fight
                    {
                        private readonly IDice _dice;

                        public Fight(IDice dice)
                        {
                            _dice = dice;
                        }

                        public int Blow(int attack) => _dice.Roll() == 6 ? attack * 2 : attack;
                    }

                    public class FightTests
                    {
                        [Fact]
                        public void A_six_doubles_the_blow()
                        {
                            Fight fight = new Fight(new LoadedDice([6]));

                            Assert.Equal(20, fight.Blow(10));
                        }

                        [Fact]
                        public void Any_other_roll_leaves_the_blow_as_it_is()
                        {
                            Fight fight = new Fight(new LoadedDice([3]));

                            Assert.Equal(10, fight.Blow(10));
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is dependency injection?",
                null,
                ["Giving an object the things it depends on, usually through its constructor", "Making each dependency with new inside the class that needs it", "Keeping dependencies in a static class every class can reach", "Copying one class's code into another"],
                0,
                "The class lists what it needs, and whoever makes it hands those things in. It never chooses or finds them itself."),
            new QuizQuestion(
                "Why does Fight's constructor take an IDice rather than a LoadedDice?",
                null,
                ["So anything that can roll can be handed in: loaded dice in tests, real dice in the game", "Because a class can't be a constructor's parameter", "Because interfaces run faster", "So Fight can make its own dice"],
                0,
                "Typed as the interface, the dependency can be any class that implements it, and Fight's code doesn't change."),
            new QuizQuestion(
                "Where are a program's real objects made?",
                null,
                ["In one place at the start, the composition root, which hands them to each other", "Inside each class that needs them", "In the tests", "In a static class anyone can reach"],
                0,
                "Keeping the choice in one place means swapping a piece is a change to one line."),
            new QuizQuestion(
                "`new Fight()` won't build. Why?",
                "class Fight(IDice dice)\n{\n    public int Blow(int attack) => dice.Roll() == 6 ? attack * 2 : attack;\n}",
                ["Its constructor needs an IDice, so the compiler reports CS7036", "Fight is abstract", "Fight needs an object initializer", "IDice has no Roll method"],
                0,
                "A dependency taken in the constructor can't be forgotten: leave it out, and the code won't build."),
            new QuizQuestion(
                "Which of these is worth injecting?",
                null,
                ["The dice", "Math.Max", "string", "List<int>"],
                0,
                "Inject what changes or what a test can't control. Math, string and List always behave the same, so use them directly."),
        ],
        RecapCards =
        [
            new RecapCard("4.5.2.c1", "What is dependency injection?", "Giving an object the things it depends on, usually through its constructor, instead of letting it make or find them itself."),
            new RecapCard("4.5.2.c2", "What type should an injected dependency have?", "An interface named for the need, such as IDice, so tests and the game can hand in different classes."),
            new RecapCard("4.5.2.c3", "What is the composition root?", "The one place, at the start of a program or a test, where the real objects are made and handed to each other."),
        ],
    };

    private static LessonContent FakesStandInsThatWork() => new()
    {
        LessonId = "4.5.3",
        Concept = """
            LoadedDice, from the last lesson, aren't the dice the game will use. They stand in for them, so a test can choose the roll. Stand-ins like that have a name.

            A **test double** is a stand-in used in a test in place of a real object, such as a pretend clock or a save file kept in memory. The name comes from films, where a stunt double stands in for the actor when a scene is too dangerous.

            Doubles come in a few kinds, and this lesson is about the kind that does the real job, only more simply. A **fake** is a test double that really works, but in a simple way, such as a list in memory standing in for files on disk.

            **Why you'd want it.** The inn autosaves when you rest. The real save store will write files, which unit 4.7 teaches. Tests that write real files are slow, leave files behind when they fail, and can read a file an earlier test wrote. A fake store keeps saves in a Dictionary instead: it saves and loads just as the real one will, in memory, and it's gone when the test ends.

            Think of the wooden swords in a practice yard. They swing, they block, they're the right weight. For everything the lesson needs they're real swords, and nobody bleeds.

            **The smallest program:**

            ```
            using Xunit;

            interface ISaveStore
            {
                void Save(string slot, string text);
                string? Load(string slot);
            }

            class MemorySaveStore : ISaveStore
            {
                private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                public void Save(string slot, string text) => _saves[slot] = text;

                public string? Load(string slot) => _saves.TryGetValue(slot, out string? text) ? text : null;
            }

            class Inn(ISaveStore store)
            {
                public void Rest(string hero, int level) => store.Save("autosave", $"{hero}, level {level}");
            }

            public class InnTests
            {
                [Fact]
                public void Resting_writes_the_autosave()
                {
                    MemorySaveStore store = new MemorySaveStore();
                    Inn inn = new Inn(store);

                    inn.Rest("Ayla", 5);

                    Assert.Equal("Ayla, level 5", store.Load("autosave"));
                }
            }
            ```

            ```text
            Passed: InnTests.Resting_writes_the_autosave
            ```

            **Piece by piece:**

            - ISaveStore is what the inn needs from a store: save a text in a slot, and load it back. It's written for the inn's needs, as lesson 2.19.5 said.
            - MemorySaveStore is the fake. Its Dictionary (lesson 3.2.1) holds one text for each slot. Save puts the text in, replacing any old one, and Load gives it back, or null for a slot that was never saved, just as the real store will for a file that isn't there.
            - The inn is handed a store in its constructor (lesson 4.5.2), and never knows which kind.
            - The test keeps the fake in a variable of its own, so after the act it can look at what was saved.

            **The kinds of double.** A double that only gives back answers fixed in advance, like dice loaded with one roll, is often called a stub, the same word as lesson 1.19.3's stand-in methods. A fake works: save, then load, and you get back what you saved. And a double that remembers how it was used is the next lesson's. Plenty of people call them all fakes or doubles, and that's fine.

            **What a fake must get right:** everything the class under test relies on. If the real store gives null for a missing slot, the fake must too. A fake that behaves differently makes tests that pass for the wrong reasons, or fail for reasons the game never has.

            **The rules:**

            1. Fake what's slow, messy or outside your control: files, the screen, the clock.
            2. The fake implements the same interface as the real thing.
            3. Keep it simple: a list or a dictionary, and no rules of its own.
            4. Make it behave like the real thing in everything the class under test relies on.
            5. Make a new fake in each test, never a static one.

            **Common mistakes:**

            - Faking the class you're testing. Fake what the inn depends on, never the inn.
            - A fake with rules of its own, such as one that refuses empty text when the real store doesn't.
            - One static fake for every test, so one test's saves are still there for the next (lesson 4.5.1).
            - Leaving out a member: **CS0535**, 'MemorySaveStore' does not implement interface member 'ISaveStore.Load(string)'.
            """,
        UnderTheHood = """
            **Where the names come from.** Gerard Meszaros sorted test doubles into kinds, and named them, in his book xUnit Test Patterns, in 2007. Fake is one of his names, and the next lesson's double has another. Teams use the words loosely. What matters is that everyone on one project means the same thing by them.

            **Testing the fake.** A fake has to behave like the real thing, so careful teams write tests for that behaviour: a save loads back, a second save replaces the first, a missing slot gives null. When the real store arrives, the same tests run against it too, and if both pass, the fake can be trusted.

            **Why a dictionary.** Files in a folder are found by name, one text for each name, and writing a file with a name that's already there replaces it. A Dictionary from slot names to texts does exactly that, with no disk at all.

            **Fakes in the game.** A fake isn't only for tests. The same MemorySaveStore could run the inn in a demo that must never touch the player's real saves. It's a perfectly good ISaveStore: it just forgets everything when the program ends.
            """,
        Examples =
        [
            new WorkedExample(
                "A save store kept in memory",
                """
                using Xunit;

                interface ISaveStore
                {
                    void Save(string slot, string text);
                    string? Load(string slot);
                }

                class MemorySaveStore : ISaveStore
                {
                    private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                    public void Save(string slot, string text) => _saves[slot] = text;

                    public string? Load(string slot) => _saves.TryGetValue(slot, out string? text) ? text : null;
                }

                class Inn(ISaveStore store)
                {
                    public void Rest(string hero, int level) => store.Save("autosave", $"{hero}, level {level}");

                    public string Continue() => store.Load("autosave") ?? "No save yet.";
                }

                public class InnTests
                {
                    [Fact]
                    public void Resting_writes_the_autosave()
                    {
                        MemorySaveStore store = new MemorySaveStore();
                        Inn inn = new Inn(store);

                        inn.Rest("Ayla", 5);

                        Assert.Equal("Ayla, level 5", store.Load("autosave"));
                    }

                    [Fact]
                    public void Continuing_a_new_game_finds_no_save()
                    {
                        Inn inn = new Inn(new MemorySaveStore());

                        string loaded = inn.Continue();

                        Assert.Equal("No save yet.", loaded);
                    }

                    [Fact]
                    public void Continuing_after_a_rest_loads_the_autosave()
                    {
                        Inn inn = new Inn(new MemorySaveStore());
                        inn.Rest("Bram", 3);

                        string loaded = inn.Continue();

                        Assert.Equal("Bram, level 3", loaded);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: InnTests.Resting_writes_the_autosave
                Passed: InnTests.Continuing_a_new_game_finds_no_save
                Passed: InnTests.Continuing_after_a_rest_loads_the_autosave
                ```

                The first test looks inside the fake after the act, through Load. The other two never look at the store at all: they check what the inn does with it. A new store has nothing in its dictionary, so Load gives null and Continue says so. After a rest, the store has the autosave, and Continue gives it back.

                Each test makes its own MemorySaveStore, so every test starts with an empty store.

                **Try this:** in the third test, rest twice, as Bram at level 3 and then at level 4. Save replaces the old text, so Continue loads level 4. Change the expected text to match.
                """),
            new WorkedExample(
                "A chest kept in a list",
                """
                using Xunit;

                interface IChest
                {
                    int Count { get; }
                    void Put(string item);
                    bool Take(string item);
                }

                class MemoryChest : IChest
                {
                    private readonly List<string> _items = [];

                    public int Count => _items.Count;

                    public void Put(string item) => _items.Add(item);

                    public bool Take(string item) => _items.Remove(item);
                }

                class Quartermaster(IChest chest)
                {
                    public string Issue(string item) => chest.Take(item) ? $"Here's your {item}." : $"We have no {item} left.";
                }

                public class QuartermasterTests
                {
                    [Fact]
                    public void Issuing_takes_the_item_from_the_chest()
                    {
                        MemoryChest chest = new MemoryChest();
                        chest.Put("rope");
                        Quartermaster quartermaster = new Quartermaster(chest);

                        string line = quartermaster.Issue("rope");

                        Assert.Equal("Here's your rope.", line);
                        Assert.Equal(0, chest.Count);
                    }

                    [Fact]
                    public void An_item_not_in_the_chest_isnt_issued()
                    {
                        MemoryChest chest = new MemoryChest();
                        chest.Put("torch");
                        Quartermaster quartermaster = new Quartermaster(chest);

                        string line = quartermaster.Issue("rope");

                        Assert.Equal("We have no rope left.", line);
                        Assert.Equal(1, chest.Count);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: QuartermasterTests.Issuing_takes_the_item_from_the_chest
                Passed: QuartermasterTests.An_item_not_in_the_chest_isnt_issued
                ```

                The real chest might one day be part of a save file. The fake is a List: Put adds, and Take uses List's Remove, which gives back true when it found the item and took it out, and false when it wasn't there (unit 3.1).

                Each test fills the chest in its arrange, then checks two things about one act: what the quartermaster said, and what's left in the chest.

                **Try this:** put two ropes in the chest in the first test. After the act, one is left: change the expected count to 1.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                MemorySaveStore store = new MemorySaveStore();
                store.Save("slot1", "Ayla");
                store.Save("slot1", "Bram");
                Console.WriteLine(store.Load("slot1") ?? "empty");
                Console.WriteLine(store.Load("slot2") ?? "empty");

                interface ISaveStore
                {
                    void Save(string slot, string text);
                    string? Load(string slot);
                }

                class MemorySaveStore : ISaveStore
                {
                    private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                    public void Save(string slot, string text) => _saves[slot] = text;

                    public string? Load(string slot) => _saves.TryGetValue(slot, out string? text) ? text : null;
                }
                """,
                "What does this print?",
                ["Bram, then empty", "Ayla, then empty", "Ayla, then Bram", "Bram, then it crashes on slot2"],
                0,
                "Saving to slot1 again replaces Ayla with Bram, as writing a file of the same name would. Slot2 was never saved, so Load gives null, and ?? prints empty."),
            new PredictQuestion(
                """
                using Xunit;

                interface ISaveStore
                {
                    void Save(string slot, string text);
                    string? Load(string slot);
                }

                class MemorySaveStore : ISaveStore
                {
                    private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                    public void Save(string slot, string text) => _saves[slot] = text;

                    public string? Load(string slot) => _saves[slot];
                }

                class Inn(ISaveStore store)
                {
                    public string Continue() => store.Load("autosave") ?? "No save yet.";
                }

                public class InnTests
                {
                    [Fact]
                    public void Continuing_a_new_game_finds_no_save()
                    {
                        Inn inn = new Inn(new MemorySaveStore());

                        Assert.Equal("No save yet.", inn.Continue());
                    }
                }
                """,
                "The real store will give null for a slot that was never saved. What does this test report?",
                ["Failed, with a KeyNotFoundException from the fake", "Passed", "Failed: Assert.Equal() failed, with Actual: null", "It doesn't build"],
                0,
                "Reading a dictionary's indexer with a key it doesn't hold throws KeyNotFoundException. The inn is right; the fake doesn't behave like the real store, so the test fails for a reason the game will never have."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.5.3.e1",
                Tier = ExerciseTier.Core,
                Title = "A store in memory",
                Prompt = """
                    Write an interface `ISaveStore` with `void Save(string slot, string text);` and `string? Load(string slot);`, and a fake `MemorySaveStore` that keeps the saves in a `Dictionary<string, string>`, giving null for a slot never saved. Then a class `Inn` handed an ISaveStore, whose `Rest(string hero, int level)` saves `Ayla, level 5` in the slot `autosave`. Test it in `InnTests` with one fact, `Resting_writes_the_autosave`:

                    ```text
                    Passed: InnTests.Resting_writes_the_autosave
                    ```
                    """,
                ExpectedOutput = "Passed: InnTests.Resting_writes_the_autosave",
                MustContain = ["interface ISaveStore", "class MemorySaveStore : ISaveStore", "Dictionary<string, string>", "ISaveStore store"],
                Hint = "Save is _saves[slot] = text;. Load uses TryGetValue, giving text when it's found and null when it isn't. The test keeps the store in a variable, so it can Load from it after the rest.",
                Solution = """
                    using Xunit;

                    interface ISaveStore
                    {
                        void Save(string slot, string text);
                        string? Load(string slot);
                    }

                    class MemorySaveStore : ISaveStore
                    {
                        private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                        public void Save(string slot, string text) => _saves[slot] = text;

                        public string? Load(string slot) => _saves.TryGetValue(slot, out string? text) ? text : null;
                    }

                    class Inn(ISaveStore store)
                    {
                        public void Rest(string hero, int level) => store.Save("autosave", $"{hero}, level {level}");
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void Resting_writes_the_autosave()
                        {
                            MemorySaveStore store = new MemorySaveStore();
                            Inn inn = new Inn(store);

                            inn.Rest("Ayla", 5);

                            Assert.Equal("Ayla, level 5", store.Load("autosave"));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Continue, with and without a save",
                Prompt = """
                    The inn now has `Continue()`, which gives back the autosave, or `No save yet.` when there isn't one. Add two facts under the first: `Continuing_a_new_game_finds_no_save`, with a new store, and `Continuing_after_a_rest_loads_the_autosave`, where Bram rests at level 3 first:

                    ```text
                    Passed: InnTests.Resting_writes_the_autosave
                    Passed: InnTests.Continuing_a_new_game_finds_no_save
                    Passed: InnTests.Continuing_after_a_rest_loads_the_autosave
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    interface ISaveStore
                    {
                        void Save(string slot, string text);
                        string? Load(string slot);
                    }

                    class MemorySaveStore : ISaveStore
                    {
                        private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                        public void Save(string slot, string text) => _saves[slot] = text;

                        public string? Load(string slot) => _saves.TryGetValue(slot, out string? text) ? text : null;
                    }

                    class Inn(ISaveStore store)
                    {
                        public void Rest(string hero, int level) => store.Save("autosave", $"{hero}, level {level}");

                        public string Continue() => store.Load("autosave") ?? "No save yet.";
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void Resting_writes_the_autosave()
                        {
                            MemorySaveStore store = new MemorySaveStore();
                            Inn inn = new Inn(store);

                            inn.Rest("Ayla", 5);

                            Assert.Equal("Ayla, level 5", store.Load("autosave"));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: InnTests.Resting_writes_the_autosave
                    Passed: InnTests.Continuing_a_new_game_finds_no_save
                    Passed: InnTests.Continuing_after_a_rest_loads_the_autosave
                    """,
                MustContain = ["inn.Continue()", "inn.Rest(\"Bram\", 3)"],
                Hint = "Neither new test needs to look inside the store, so each can hand the inn new MemorySaveStore() straight away. The rest is part of the third test's arrange; Continue is its act.",
                Solution = """
                    using Xunit;

                    interface ISaveStore
                    {
                        void Save(string slot, string text);
                        string? Load(string slot);
                    }

                    class MemorySaveStore : ISaveStore
                    {
                        private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                        public void Save(string slot, string text) => _saves[slot] = text;

                        public string? Load(string slot) => _saves.TryGetValue(slot, out string? text) ? text : null;
                    }

                    class Inn(ISaveStore store)
                    {
                        public void Rest(string hero, int level) => store.Save("autosave", $"{hero}, level {level}");

                        public string Continue() => store.Load("autosave") ?? "No save yet.";
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void Resting_writes_the_autosave()
                        {
                            MemorySaveStore store = new MemorySaveStore();
                            Inn inn = new Inn(store);

                            inn.Rest("Ayla", 5);

                            Assert.Equal("Ayla, level 5", store.Load("autosave"));
                        }

                        [Fact]
                        public void Continuing_a_new_game_finds_no_save()
                        {
                            Inn inn = new Inn(new MemorySaveStore());

                            string loaded = inn.Continue();

                            Assert.Equal("No save yet.", loaded);
                        }

                        [Fact]
                        public void Continuing_after_a_rest_loads_the_autosave()
                        {
                            Inn inn = new Inn(new MemorySaveStore());
                            inn.Rest("Bram", 3);

                            string loaded = inn.Continue();

                            Assert.Equal("Bram, level 3", loaded);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A guest book that keeps its lines",
                Prompt = """
                    Write an interface `IGuestBook` with `void Write(string line);`, and a fake `MemoryGuestBook` that keeps every line in `public List<string> Lines { get; } = [];` instead of printing it. Then a class `Desk` handed an IGuestBook, whose `CheckIn(string guest, int nights)` writes `Ayla checks in for 2 nights.`. Test it in `DeskTests` with `Checking_in_writes_one_line` (use Assert.Single) and `Two_guests_write_two_lines_in_order` (Ayla for 2 nights, then Bram for 3):

                    ```text
                    Passed: DeskTests.Checking_in_writes_one_line
                    Passed: DeskTests.Two_guests_write_two_lines_in_order
                    ```
                    """,
                ExpectedOutput = """
                    Passed: DeskTests.Checking_in_writes_one_line
                    Passed: DeskTests.Two_guests_write_two_lines_in_order
                    """,
                MustContain = ["class MemoryGuestBook : IGuestBook", "Assert.Single(", "IGuestBook book"],
                MustNotContain = ["Console"],
                Hint = "MemoryGuestBook's Write is Lines.Add(line). For two lines, compare with string[] expected = [...]; and Assert.Equal(expected, book.Lines).",
                Solution = """
                    using Xunit;

                    interface IGuestBook
                    {
                        void Write(string line);
                    }

                    class MemoryGuestBook : IGuestBook
                    {
                        public List<string> Lines { get; } = [];

                        public void Write(string line) => Lines.Add(line);
                    }

                    class Desk(IGuestBook book)
                    {
                        public void CheckIn(string guest, int nights) => book.Write($"{guest} checks in for {nights} nights.");
                    }

                    public class DeskTests
                    {
                        [Fact]
                        public void Checking_in_writes_one_line()
                        {
                            MemoryGuestBook book = new MemoryGuestBook();
                            Desk desk = new Desk(book);

                            desk.CheckIn("Ayla", 2);

                            string line = Assert.Single(book.Lines);
                            Assert.Equal("Ayla checks in for 2 nights.", line);
                        }

                        [Fact]
                        public void Two_guests_write_two_lines_in_order()
                        {
                            MemoryGuestBook book = new MemoryGuestBook();
                            Desk desk = new Desk(book);
                            desk.CheckIn("Ayla", 2);

                            desk.CheckIn("Bram", 3);

                            string[] expected = ["Ayla checks in for 2 nights.", "Bram checks in for 3 nights."];
                            Assert.Equal(expected, book.Lines);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.3.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: tests for the fake",
                Prompt = """
                    Without looking back, write ISaveStore and MemorySaveStore, then test the fake itself, because a fake has to behave like the real thing. Write `MemorySaveStoreTests` with three facts: `A_saved_slot_loads_back`, `A_second_save_replaces_the_first` and `A_slot_never_saved_loads_null`:

                    ```text
                    Passed: MemorySaveStoreTests.A_saved_slot_loads_back
                    Passed: MemorySaveStoreTests.A_second_save_replaces_the_first
                    Passed: MemorySaveStoreTests.A_slot_never_saved_loads_null
                    ```
                    """,
                ExpectedOutput = """
                    Passed: MemorySaveStoreTests.A_saved_slot_loads_back
                    Passed: MemorySaveStoreTests.A_second_save_replaces_the_first
                    Passed: MemorySaveStoreTests.A_slot_never_saved_loads_null
                    """,
                MustContain = ["interface ISaveStore", "class MemorySaveStore : ISaveStore", "Assert.Null("],
                Hint = "The dictionary's indexer adds or replaces: _saves[slot] = text. TryGetValue finds a slot without throwing when it isn't there.",
                Solution = """
                    using Xunit;

                    interface ISaveStore
                    {
                        void Save(string slot, string text);
                        string? Load(string slot);
                    }

                    class MemorySaveStore : ISaveStore
                    {
                        private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                        public void Save(string slot, string text) => _saves[slot] = text;

                        public string? Load(string slot) => _saves.TryGetValue(slot, out string? text) ? text : null;
                    }

                    public class MemorySaveStoreTests
                    {
                        [Fact]
                        public void A_saved_slot_loads_back()
                        {
                            MemorySaveStore store = new MemorySaveStore();

                            store.Save("slot1", "Ayla, level 5");

                            Assert.Equal("Ayla, level 5", store.Load("slot1"));
                        }

                        [Fact]
                        public void A_second_save_replaces_the_first()
                        {
                            MemorySaveStore store = new MemorySaveStore();
                            store.Save("slot1", "Ayla, level 5");

                            store.Save("slot1", "Ayla, level 6");

                            Assert.Equal("Ayla, level 6", store.Load("slot1"));
                        }

                        [Fact]
                        public void A_slot_never_saved_loads_null()
                        {
                            MemorySaveStore store = new MemorySaveStore();

                            string? loaded = store.Load("slot1");

                            Assert.Null(loaded);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A purse that counts",
                Prompt = """
                    Write an interface `IPurse` with `int Gold { get; }` and `bool Spend(int amount);`, and a fake `MemoryPurse` with a primary constructor taking `int gold`, whose Spend takes the gold away and gives back true, or changes nothing and gives back false when there isn't enough. Then a class `Shop` handed an IPurse, with `string Buy(string item, int price)`: `You buy the rope.`, or `Not enough gold for the sword.`. Test it in `ShopTests`: `Buying_spends_the_gold` (a rope for 3 from a purse of 10) and `Buying_what_you_cant_afford_spends_nothing` (a sword for 40 from a purse of 10). Check both the line and the gold left:

                    ```text
                    Passed: ShopTests.Buying_spends_the_gold
                    Passed: ShopTests.Buying_what_you_cant_afford_spends_nothing
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ShopTests.Buying_spends_the_gold
                    Passed: ShopTests.Buying_what_you_cant_afford_spends_nothing
                    """,
                MustContain = ["interface IPurse", "class MemoryPurse(int gold) : IPurse", "IPurse purse", "purse.Gold"],
                Hint = "MemoryPurse has public int Gold { get; private set; } = gold;. Spend returns false straight away when amount > Gold. Buy is one ?: on purse.Spend(price).",
                Solution = """
                    using Xunit;

                    interface IPurse
                    {
                        int Gold { get; }
                        bool Spend(int amount);
                    }

                    class MemoryPurse(int gold) : IPurse
                    {
                        public int Gold { get; private set; } = gold;

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }

                    class Shop(IPurse purse)
                    {
                        public string Buy(string item, int price) => purse.Spend(price) ? $"You buy the {item}." : $"Not enough gold for the {item}.";
                    }

                    public class ShopTests
                    {
                        [Fact]
                        public void Buying_spends_the_gold()
                        {
                            MemoryPurse purse = new MemoryPurse(10);
                            Shop shop = new Shop(purse);

                            string line = shop.Buy("rope", 3);

                            Assert.Equal("You buy the rope.", line);
                            Assert.Equal(7, purse.Gold);
                        }

                        [Fact]
                        public void Buying_what_you_cant_afford_spends_nothing()
                        {
                            MemoryPurse purse = new MemoryPurse(10);
                            Shop shop = new Shop(purse);

                            string line = shop.Buy("sword", 40);

                            Assert.Equal("Not enough gold for the sword.", line);
                            Assert.Equal(10, purse.Gold);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The fake that lies",
                Prompt = """
                    The autosaver keeps two autosaves: each new one goes in `autosave1`, and the one that was there moves to `autosave2`. The autosaver is right, but its second test fails:

                    ```text
                    Passed: AutosaverTests.The_newest_save_is_in_slot_1
                    Failed: AutosaverTests.The_older_save_moves_to_slot_2
                        Assert.Equal() failed
                        Expected: "day 1"
                        Actual:   "day 2"
                    ```

                    The fake keeps one text, whatever the slot, so it doesn't behave like a real store. Fix MemorySaveStore, and only that, with a `Dictionary<string, string>`:

                    ```text
                    Passed: AutosaverTests.The_newest_save_is_in_slot_1
                    Passed: AutosaverTests.The_older_save_moves_to_slot_2
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    interface ISaveStore
                    {
                        void Save(string slot, string text);
                        string? Load(string slot);
                    }

                    class MemorySaveStore : ISaveStore
                    {
                        private string? _text;

                        public void Save(string slot, string text) => _text = text;

                        public string? Load(string slot) => _text;
                    }

                    class Autosaver(ISaveStore store)
                    {
                        public void Rotate(string text)
                        {
                            string? newest = store.Load("autosave1");
                            if (newest is not null)
                            {
                                store.Save("autosave2", newest);
                            }

                            store.Save("autosave1", text);
                        }
                    }

                    public class AutosaverTests
                    {
                        [Fact]
                        public void The_newest_save_is_in_slot_1()
                        {
                            MemorySaveStore store = new MemorySaveStore();
                            Autosaver autosaver = new Autosaver(store);
                            autosaver.Rotate("day 1");

                            autosaver.Rotate("day 2");

                            Assert.Equal("day 2", store.Load("autosave1"));
                        }

                        [Fact]
                        public void The_older_save_moves_to_slot_2()
                        {
                            MemorySaveStore store = new MemorySaveStore();
                            Autosaver autosaver = new Autosaver(store);
                            autosaver.Rotate("day 1");

                            autosaver.Rotate("day 2");

                            Assert.Equal("day 1", store.Load("autosave2"));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: AutosaverTests.The_newest_save_is_in_slot_1
                    Passed: AutosaverTests.The_older_save_moves_to_slot_2
                    """,
                MustContain = ["Dictionary<string, string>"],
                MustNotContain = ["_text;"],
                Hint = "Every Save overwrites the one _text, so the last save wins for every slot. A dictionary keeps one text for each slot, as files do.",
                Solution = """
                    using Xunit;

                    interface ISaveStore
                    {
                        void Save(string slot, string text);
                        string? Load(string slot);
                    }

                    class MemorySaveStore : ISaveStore
                    {
                        private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                        public void Save(string slot, string text) => _saves[slot] = text;

                        public string? Load(string slot) => _saves.TryGetValue(slot, out string? text) ? text : null;
                    }

                    class Autosaver(ISaveStore store)
                    {
                        public void Rotate(string text)
                        {
                            string? newest = store.Load("autosave1");
                            if (newest is not null)
                            {
                                store.Save("autosave2", newest);
                            }

                            store.Save("autosave1", text);
                        }
                    }

                    public class AutosaverTests
                    {
                        [Fact]
                        public void The_newest_save_is_in_slot_1()
                        {
                            MemorySaveStore store = new MemorySaveStore();
                            Autosaver autosaver = new Autosaver(store);
                            autosaver.Rotate("day 1");

                            autosaver.Rotate("day 2");

                            Assert.Equal("day 2", store.Load("autosave1"));
                        }

                        [Fact]
                        public void The_older_save_moves_to_slot_2()
                        {
                            MemorySaveStore store = new MemorySaveStore();
                            Autosaver autosaver = new Autosaver(store);
                            autosaver.Rotate("day 1");

                            autosaver.Rotate("day 2");

                            Assert.Equal("day 1", store.Load("autosave2"));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The herald reads the notice board",
                Prompt = """
                    A fake can feed a class its input, too. Write an interface `INoticeBoard` with `IReadOnlyList<string> Read();`, and a fake `MemoryNoticeBoard` with `public void Pin(string notice)` that keeps notices in a List and gives them back from Read. Then a class `Herald` handed an INoticeBoard, whose `Announce()` gives back `No news today.` for an empty board, or `News: ` and the notices joined with `; ` in the order they were pinned. Test it in `HeraldTests`: `An_empty_board_has_no_news`, and `Notices_are_read_in_the_order_pinned` with "Wolves near the mill" and then "The ferry is running":

                    ```text
                    Passed: HeraldTests.An_empty_board_has_no_news
                    Passed: HeraldTests.Notices_are_read_in_the_order_pinned
                    ```
                    """,
                ExpectedOutput = """
                    Passed: HeraldTests.An_empty_board_has_no_news
                    Passed: HeraldTests.Notices_are_read_in_the_order_pinned
                    """,
                MustContain = ["interface INoticeBoard", "class MemoryNoticeBoard : INoticeBoard", "INoticeBoard board", "string.Join(\"; \""],
                Hint = "Read can give back the List itself: a List<string> is an IReadOnlyList<string>. Announce checks the Count first, then joins.",
                Solution = """
                    using Xunit;

                    interface INoticeBoard
                    {
                        IReadOnlyList<string> Read();
                    }

                    class MemoryNoticeBoard : INoticeBoard
                    {
                        private readonly List<string> _notices = [];

                        public void Pin(string notice) => _notices.Add(notice);

                        public IReadOnlyList<string> Read() => _notices;
                    }

                    class Herald(INoticeBoard board)
                    {
                        public string Announce()
                        {
                            IReadOnlyList<string> notices = board.Read();
                            return notices.Count == 0 ? "No news today." : "News: " + string.Join("; ", notices);
                        }
                    }

                    public class HeraldTests
                    {
                        [Fact]
                        public void An_empty_board_has_no_news()
                        {
                            Herald herald = new Herald(new MemoryNoticeBoard());

                            Assert.Equal("No news today.", herald.Announce());
                        }

                        [Fact]
                        public void Notices_are_read_in_the_order_pinned()
                        {
                            MemoryNoticeBoard board = new MemoryNoticeBoard();
                            board.Pin("Wolves near the mill");
                            board.Pin("The ferry is running");
                            Herald herald = new Herald(board);

                            string news = herald.Announce();

                            Assert.Equal("News: Wolves near the mill; The ferry is running", news);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Three rotating autosaves",
                Prompt = """
                    Emberfall keeps three rotating autosaves. Write ISaveStore and MemorySaveStore, then a class `Autosaver` handed an ISaveStore, whose `Rotate(string text)` moves `autosave2` to `autosave3`, then `autosave1` to `autosave2`, then saves the new text in `autosave1`, moving only slots that hold a save. Test it in `AutosaverTests`:

                    - `A_new_game_has_no_autosave`: autosave1 loads null.
                    - `After_four_saves_the_newest_three_are_kept`: after "day 1" to "day 4", the slots hold day 4, day 3 and day 2.

                    ```text
                    Passed: AutosaverTests.A_new_game_has_no_autosave
                    Passed: AutosaverTests.After_four_saves_the_newest_three_are_kept
                    ```
                    """,
                ExpectedOutput = """
                    Passed: AutosaverTests.A_new_game_has_no_autosave
                    Passed: AutosaverTests.After_four_saves_the_newest_three_are_kept
                    """,
                MustContain = ["class MemorySaveStore : ISaveStore", "ISaveStore store", "\"autosave3\""],
                Hint = "A private Move(string from, string to) loads from, and saves to only when what it loaded isn't null. Rotate moves the older pair first, so nothing is overwritten before it's moved.",
                Solution = """
                    using Xunit;

                    interface ISaveStore
                    {
                        void Save(string slot, string text);
                        string? Load(string slot);
                    }

                    class MemorySaveStore : ISaveStore
                    {
                        private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                        public void Save(string slot, string text) => _saves[slot] = text;

                        public string? Load(string slot) => _saves.TryGetValue(slot, out string? text) ? text : null;
                    }

                    class Autosaver(ISaveStore store)
                    {
                        public void Rotate(string text)
                        {
                            Move("autosave2", "autosave3");
                            Move("autosave1", "autosave2");
                            store.Save("autosave1", text);
                        }

                        private void Move(string from, string to)
                        {
                            string? text = store.Load(from);
                            if (text is not null)
                            {
                                store.Save(to, text);
                            }
                        }
                    }

                    public class AutosaverTests
                    {
                        [Fact]
                        public void A_new_game_has_no_autosave()
                        {
                            MemorySaveStore store = new MemorySaveStore();

                            Assert.Null(store.Load("autosave1"));
                        }

                        [Fact]
                        public void After_four_saves_the_newest_three_are_kept()
                        {
                            MemorySaveStore store = new MemorySaveStore();
                            Autosaver autosaver = new Autosaver(store);
                            autosaver.Rotate("day 1");
                            autosaver.Rotate("day 2");
                            autosaver.Rotate("day 3");

                            autosaver.Rotate("day 4");

                            Assert.Equal("day 4", store.Load("autosave1"));
                            Assert.Equal("day 3", store.Load("autosave2"));
                            Assert.Equal("day 2", store.Load("autosave3"));
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.5.3.d1",
                Prompt = """
                    The inn is right, but a test of it fails:

                    ```text
                    Passed: InnTests.Continuing_after_a_rest_loads_the_autosave
                    Failed: InnTests.Continuing_a_new_game_finds_no_save
                        KeyNotFoundException: The given key 'autosave' was not present in the dictionary.
                    ```

                    The real store will give null for a slot that was never saved. Make the fake behave the same way, so the report says:

                    ```text
                    Passed: InnTests.Continuing_after_a_rest_loads_the_autosave
                    Passed: InnTests.Continuing_a_new_game_finds_no_save
                    ```
                    """,
                BrokenCode = """
                    using Xunit;

                    interface ISaveStore
                    {
                        void Save(string slot, string text);
                        string? Load(string slot);
                    }

                    class MemorySaveStore : ISaveStore
                    {
                        private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                        public void Save(string slot, string text) => _saves[slot] = text;

                        public string? Load(string slot) => _saves[slot];
                    }

                    class Inn(ISaveStore store)
                    {
                        public void Rest(string hero, int level) => store.Save("autosave", $"{hero}, level {level}");

                        public string Continue() => store.Load("autosave") ?? "No save yet.";
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void Continuing_after_a_rest_loads_the_autosave()
                        {
                            Inn inn = new Inn(new MemorySaveStore());
                            inn.Rest("Bram", 3);

                            Assert.Equal("Bram, level 3", inn.Continue());
                        }

                        [Fact]
                        public void Continuing_a_new_game_finds_no_save()
                        {
                            Inn inn = new Inn(new MemorySaveStore());

                            Assert.Equal("No save yet.", inn.Continue());
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: InnTests.Continuing_after_a_rest_loads_the_autosave
                    Passed: InnTests.Continuing_a_new_game_finds_no_save
                    """,
                Hint = "A dictionary's indexer throws for a key it doesn't hold. TryGetValue tells you whether the key is there instead.",
                Solution = """
                    using Xunit;

                    interface ISaveStore
                    {
                        void Save(string slot, string text);
                        string? Load(string slot);
                    }

                    class MemorySaveStore : ISaveStore
                    {
                        private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                        public void Save(string slot, string text) => _saves[slot] = text;

                        public string? Load(string slot) => _saves.TryGetValue(slot, out string? text) ? text : null;
                    }

                    class Inn(ISaveStore store)
                    {
                        public void Rest(string hero, int level) => store.Save("autosave", $"{hero}, level {level}");

                        public string Continue() => store.Load("autosave") ?? "No save yet.";
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void Continuing_after_a_rest_loads_the_autosave()
                        {
                            Inn inn = new Inn(new MemorySaveStore());
                            inn.Rest("Bram", 3);

                            Assert.Equal("Bram, level 3", inn.Continue());
                        }

                        [Fact]
                        public void Continuing_a_new_game_finds_no_save()
                        {
                            Inn inn = new Inn(new MemorySaveStore());

                            Assert.Equal("No save yet.", inn.Continue());
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a test double?",
                null,
                ["A stand-in used in a test in place of a real object, such as loaded dice", "A test that runs twice", "A copy of the class being tested", "Two asserts on one value"],
                0,
                "Like a stunt double, it takes the real object's place so the test can do what it couldn't with the real thing."),
            new QuizQuestion(
                "What makes a fake different from other test doubles?",
                null,
                ["It really works, in a simple way, such as a dictionary standing in for files", "It always throws", "It only gives back one fixed answer", "It's the class being tested"],
                0,
                "Save to a fake store and load, and you get back what you saved. It does the real job, without the disk."),
            new QuizQuestion(
                "Why test the inn with a fake save store instead of real files?",
                null,
                ["Real files are slow, can be left behind, and can carry over between tests", "Tests can't write files at all", "The real store is wrong", "A fake makes the inn faster in the game"],
                0,
                "A fake in memory is quick, starts empty in every test, and is gone when the test ends."),
            new QuizQuestion(
                "The real store gives null for a slot never saved, but the fake throws. What happens?",
                null,
                ["Tests fail, or pass, for reasons the game will never have", "Nothing: tests ignore what fakes do", "The compiler warns you", "The real store starts throwing too"],
                0,
                "A fake must behave like the real thing in everything the class under test relies on, or the tests stop telling the truth."),
            new QuizQuestion(
                "In a test of the Inn, which object should never be replaced by a double?",
                null,
                ["The Inn", "The save store", "The clock", "The guest book"],
                0,
                "Double what the inn depends on, and test the real inn. A test of a double only tests the double."),
        ],
        RecapCards =
        [
            new RecapCard("4.5.3.c1", "What is a test double?", "A stand-in used in a test in place of a real object, such as loaded dice or a save store kept in memory."),
            new RecapCard("4.5.3.c2", "What is a fake?", "A test double that really works, but in a simple way, such as a dictionary standing in for save files on disk."),
            new RecapCard("4.5.3.c3", "What must a fake get right?", "Everything the class under test relies on: the same answers the real thing would give, such as null for a slot never saved."),
        ],
    };

    private static LessonContent MocksStandInsThatRemember() => new()
    {
        LessonId = "4.5.4",
        Concept = """
            Some results don't stay in the class you're testing. When a guest books a room, the desk charges the guest in the inn's ledger. The desk gives nothing back that says so, and keeps nothing of its own: the result is a call to another object. To test it, the stand-in has to remember what it was asked to do.

            A **mock** is a test double that records how it was used, so a test can check that the right calls were made.

            **Why you'd want it.** For the innkeeper, the charge is the whole point of a booking. If a change to the desk stops it charging, or makes it charge twice, nothing on the screen shows it. Only the ledger knows, and a mock lets the test ask.

            Think of a messenger boy who writes down every errand he's sent on: who he went to, and what he said. At the end of the day, his notebook shows whether the right messages reached the right doors.

            **The smallest program:**

            ```
            using Xunit;

            interface ILedger
            {
                void Charge(string guest, int gold);
            }

            class RecordingLedger : ILedger
            {
                public List<string> Calls { get; } = [];

                public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
            }

            class Desk(ILedger ledger)
            {
                public bool Book(string guest, int nights)
                {
                    if (nights < 1)
                    {
                        return false;
                    }

                    ledger.Charge(guest, nights);
                    return true;
                }
            }

            public class DeskTests
            {
                [Fact]
                public void Booking_charges_the_guest_1_gold_a_night()
                {
                    RecordingLedger ledger = new RecordingLedger();
                    Desk desk = new Desk(ledger);

                    desk.Book("Ayla", 3);

                    string call = Assert.Single(ledger.Calls);
                    Assert.Equal("Charge(Ayla, 3)", call);
                }

                [Fact]
                public void A_booking_for_no_nights_charges_nothing()
                {
                    RecordingLedger ledger = new RecordingLedger();
                    Desk desk = new Desk(ledger);

                    bool booked = desk.Book("Bram", 0);

                    Assert.False(booked);
                    Assert.Empty(ledger.Calls);
                }
            }
            ```

            ```text
            Passed: DeskTests.Booking_charges_the_guest_1_gold_a_night
            Passed: DeskTests.A_booking_for_no_nights_charges_nothing
            ```

            **Piece by piece:**

            - ILedger is what the desk needs: something it can charge.
            - RecordingLedger is the mock. It does no sums at all. Charge just adds a note of the call, such as `Charge(Ayla, 3)`, to Calls.
            - The test keeps the mock in a variable, hands it to the desk, acts, then reads Calls.
            - `Assert.Single` checks there was exactly one call, and gives it back, so Equal can check the guest and the gold in it. `Assert.Empty` checks that the refused booking made no call at all.

            Notes as text are the simplest way to record calls. Another is a record (lesson 2.12.1) for each call, such as `record Charged(string Guest, int Gold);`, kept in a `List<Charged>`. Value equality (lesson 2.12.4) then lets `Assert.Equal(new Charged("Ayla", 3), call)` check the guest and the gold at once.

            **Fake or mock?** A fake does the job simply, and a test checks the result through it: save, then load. A mock only remembers, and a test checks the calls themselves. Use a mock when the call is the result: a charge, a message sent, a save written.

            **Not every call.** Mock only the calls that leave your code and matter to the world outside it. A test that checks every call one class makes to another is checking how, not what (lesson 4.4.9), and it breaks the day you tidy the code, though the game behaves exactly as before.

            **Names you'll meet.** Some people call a double that only records calls a spy, and keep the word mock for one that's told in advance which calls to expect. Most just say mock. On a PC, libraries such as NSubstitute and Moq make doubles from an interface for you. Writing them by hand first shows you exactly what those libraries do.

            **The rules:**

            1. Use a mock when what you're testing is a call to another object.
            2. The mock implements the interface, and each method adds a note of its call to a list.
            3. Assert on the list: Single for exactly one call, Equal with an array for several in order, Empty for none.
            4. Check the values in each call, not just that it happened.
            5. Mock what leaves your code, not every step inside it.

            **Common mistakes:**

            - `Assert.Contains("Charge(Ayla, 3)", ledger.Calls)` for a rule that says once. A desk that charges twice still passes.
            - Checking how many calls there were, but not what was in them.
            - `new Desk(new RecordingLedger())`. The test has no variable for the mock, so it can't read the calls afterwards.
            - Mocking every object a class talks to, so tidying the code breaks tests even though nothing the player sees has changed.
            """,
        UnderTheHood = """
            **How the libraries do it.** A mocking library makes a class that implements your interface while the program is running, using reflection (unit 14.5), and that class records every call it gets, much like RecordingLedger. Then you ask it, in code, whether a call arrived. It saves typing, but there's nothing in it you couldn't write yourself.

            **State or behaviour.** A test with real objects or fakes checks the state afterwards: what's in the store, how much gold is left. A test with a mock checks behaviour: which calls were made. State tests are usually sturdier, because they don't care how the code got there. Save behaviour tests for when the call is the whole point.

            **A mock can be wrong too.** A mock that records the wrong thing makes a right class fail, or a wrong one pass. Keep mocks tiny, a line or two for each method, so there's nowhere for a bug to hide, and read a failure's message before deciding which side is wrong.
            """,
        Examples =
        [
            new WorkedExample(
                "A ledger that remembers its charges",
                """
                using Xunit;

                interface ILedger
                {
                    void Charge(string guest, int gold);
                }

                class RecordingLedger : ILedger
                {
                    public List<string> Calls { get; } = [];

                    public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                }

                class Desk(ILedger ledger)
                {
                    public bool Book(string guest, int nights)
                    {
                        if (nights < 1)
                        {
                            return false;
                        }

                        ledger.Charge(guest, nights);
                        return true;
                    }
                }

                public class DeskTests
                {
                    [Fact]
                    public void Booking_charges_the_guest_1_gold_a_night()
                    {
                        RecordingLedger ledger = new RecordingLedger();
                        Desk desk = new Desk(ledger);

                        desk.Book("Ayla", 3);

                        string call = Assert.Single(ledger.Calls);
                        Assert.Equal("Charge(Ayla, 3)", call);
                    }

                    [Fact]
                    public void A_booking_for_no_nights_charges_nothing()
                    {
                        RecordingLedger ledger = new RecordingLedger();
                        Desk desk = new Desk(ledger);

                        bool booked = desk.Book("Bram", 0);

                        Assert.False(booked);
                        Assert.Empty(ledger.Calls);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: DeskTests.Booking_charges_the_guest_1_gold_a_night
                Passed: DeskTests.A_booking_for_no_nights_charges_nothing
                ```

                An inn night costs 1 gold at every level in Emberfall, so 3 nights charge 3 gold. The first test reads the mock's notes: exactly one, saying who was charged and how much.

                The second test is just as important. A refused booking must charge nothing, and Empty proves no call was made.

                **Try this:** in Book, move `ledger.Charge(guest, nights);` above the if. The second test fails, and its message shows the charge that shouldn't have happened: `Charge(Bram, 0)`.
                """),
            new WorkedExample(
                "Calls recorded as records",
                """
                using Xunit;

                interface IJournal
                {
                    void Note(string quest, string change);
                }

                record JournalEntry(string Quest, string Change);

                class RecordingJournal : IJournal
                {
                    public List<JournalEntry> Entries { get; } = [];

                    public void Note(string quest, string change) => Entries.Add(new JournalEntry(quest, change));
                }

                class WolfHunt(IJournal journal)
                {
                    private int _killed = 0;

                    public void Kill()
                    {
                        _killed++;
                        if (_killed == 3)
                        {
                            journal.Note("Wolves at the mill", "done");
                        }
                    }
                }

                public class WolfHuntTests
                {
                    [Fact]
                    public void The_third_wolf_finishes_the_quest()
                    {
                        RecordingJournal journal = new RecordingJournal();
                        WolfHunt hunt = new WolfHunt(journal);
                        hunt.Kill();
                        hunt.Kill();

                        hunt.Kill();

                        JournalEntry entry = Assert.Single(journal.Entries);
                        Assert.Equal(new JournalEntry("Wolves at the mill", "done"), entry);
                    }

                    [Fact]
                    public void Two_wolves_note_nothing()
                    {
                        RecordingJournal journal = new RecordingJournal();
                        WolfHunt hunt = new WolfHunt(journal);
                        hunt.Kill();

                        hunt.Kill();

                        Assert.Empty(journal.Entries);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: WolfHuntTests.The_third_wolf_finishes_the_quest
                Passed: WolfHuntTests.Two_wolves_note_nothing
                ```

                This mock keeps a JournalEntry record for each call instead of a line of text. Records compare by their values, so Equal checks the quest's name and the change together, and a failure shows both records in full.

                The first test kills two wolves as part of its arrange, and the third kill is the act. The second test proves the journal stays quiet until the quest is really done.

                **Try this:** change `_killed == 3` to `_killed >= 3`, and add a fourth kill to the first test. Single fails: the journal was told twice.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Xunit;

                interface ILedger
                {
                    void Charge(string guest, int gold);
                }

                class RecordingLedger : ILedger
                {
                    public List<string> Calls { get; } = [];

                    public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                }

                class Desk(ILedger ledger)
                {
                    public void Book(string guest, int nights)
                    {
                        ledger.Charge(guest, nights);
                        ledger.Charge(guest, nights);
                    }
                }

                public class DeskTests
                {
                    [Fact]
                    public void Booking_charges_the_guest()
                    {
                        RecordingLedger ledger = new RecordingLedger();
                        Desk desk = new Desk(ledger);

                        desk.Book("Ayla", 3);

                        Assert.Contains("Charge(Ayla, 3)", ledger.Calls);
                    }
                }
                """,
                "Book charges twice, which is a bug. What does the report say?",
                ["Passed: DeskTests.Booking_charges_the_guest", "Failed: DeskTests.Booking_charges_the_guest", "Passed twice", "It doesn't build"],
                0,
                "Contains only checks that the call is in the list somewhere. Assert.Single would have failed, because there are two."),
            new PredictQuestion(
                """
                RecordingLedger ledger = new RecordingLedger();
                Desk desk = new Desk(ledger);
                desk.Book("Ayla", 2);
                desk.Book("Bram", 0);
                desk.Book("Cora", 1);
                Console.WriteLine(string.Join(" | ", ledger.Calls));

                interface ILedger
                {
                    void Charge(string guest, int gold);
                }

                class RecordingLedger : ILedger
                {
                    public List<string> Calls { get; } = [];

                    public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                }

                class Desk(ILedger ledger)
                {
                    public bool Book(string guest, int nights)
                    {
                        if (nights < 1)
                        {
                            return false;
                        }

                        ledger.Charge(guest, nights);
                        return true;
                    }
                }
                """,
                "What does this print?",
                ["Charge(Ayla, 2) | Charge(Cora, 1)", "Charge(Ayla, 2) | Charge(Bram, 0) | Charge(Cora, 1)", "Charge(Cora, 1) | Charge(Ayla, 2)", "Nothing: Book's answers aren't used"],
                0,
                "Bram's booking is refused before the charge, so the mock never hears of it. The other two calls are noted in the order they were made."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.5.4.e1",
                Tier = ExerciseTier.Core,
                Title = "A ledger that remembers",
                Prompt = """
                    Write an interface `ILedger` with `void Charge(string guest, int gold);`, and a mock `RecordingLedger` that adds a note such as `Charge(Ayla, 3)` to `public List<string> Calls { get; } = [];` for every call. Then a class `Desk` handed an ILedger, whose `Book(string guest, int nights)` charges 1 gold a night. Test it in `DeskTests` with `Booking_charges_the_guest_1_gold_a_night`: Ayla books 3 nights, and there's exactly one call:

                    ```text
                    Passed: DeskTests.Booking_charges_the_guest_1_gold_a_night
                    ```
                    """,
                ExpectedOutput = "Passed: DeskTests.Booking_charges_the_guest_1_gold_a_night",
                MustContain = ["class RecordingLedger : ILedger", "ILedger ledger", "Assert.Single(ledger.Calls)"],
                Hint = "Charge is Calls.Add($\"Charge({guest}, {gold})\");. In the test, Single gives back the one note, and Equal checks it.",
                Solution = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class Desk(ILedger ledger)
                    {
                        public void Book(string guest, int nights) => ledger.Charge(guest, nights);
                    }

                    public class DeskTests
                    {
                        [Fact]
                        public void Booking_charges_the_guest_1_gold_a_night()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Desk desk = new Desk(ledger);

                            desk.Book("Ayla", 3);

                            string call = Assert.Single(ledger.Calls);
                            Assert.Equal("Charge(Ayla, 3)", call);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A refusal that charges nothing",
                Prompt = """
                    A booking for no nights should be refused, and must charge nothing. Change Book to `public bool Book(string guest, int nights)`, giving back false without charging when nights is below 1, and true after charging otherwise. Add the fact `A_booking_for_no_nights_charges_nothing` (Bram books 0 nights), checking the false and that the ledger heard nothing:

                    ```text
                    Passed: DeskTests.Booking_charges_the_guest_1_gold_a_night
                    Passed: DeskTests.A_booking_for_no_nights_charges_nothing
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class Desk(ILedger ledger)
                    {
                        public void Book(string guest, int nights) => ledger.Charge(guest, nights);
                    }

                    public class DeskTests
                    {
                        [Fact]
                        public void Booking_charges_the_guest_1_gold_a_night()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Desk desk = new Desk(ledger);

                            desk.Book("Ayla", 3);

                            string call = Assert.Single(ledger.Calls);
                            Assert.Equal("Charge(Ayla, 3)", call);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: DeskTests.Booking_charges_the_guest_1_gold_a_night
                    Passed: DeskTests.A_booking_for_no_nights_charges_nothing
                    """,
                MustContain = ["public bool Book(string guest, int nights)", "Assert.Empty(ledger.Calls)"],
                Hint = "The check for nights < 1 goes first, with return false; inside it, so the charge is never reached. The test keeps Book's answer in bool booked.",
                Solution = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class Desk(ILedger ledger)
                    {
                        public bool Book(string guest, int nights)
                        {
                            if (nights < 1)
                            {
                                return false;
                            }

                            ledger.Charge(guest, nights);
                            return true;
                        }
                    }

                    public class DeskTests
                    {
                        [Fact]
                        public void Booking_charges_the_guest_1_gold_a_night()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Desk desk = new Desk(ledger);

                            desk.Book("Ayla", 3);

                            string call = Assert.Single(ledger.Calls);
                            Assert.Equal("Charge(Ayla, 3)", call);
                        }

                        [Fact]
                        public void A_booking_for_no_nights_charges_nothing()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Desk desk = new Desk(ledger);

                            bool booked = desk.Book("Bram", 0);

                            Assert.False(booked);
                            Assert.Empty(ledger.Calls);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.4.e3",
                Tier = ExerciseTier.Core,
                Title = "A word to the quest giver",
                Prompt = """
                    Write an interface `ICourier` with `void Send(string to, string message);`, and a mock `RecordingCourier` that notes each call as `Send(Mara, Wolves at the mill is done.)`. Then a class `QuestBoard` handed an ICourier, whose `Complete(string quest, string giver)` sends the giver the message `Wolves at the mill is done.`. Test it in `QuestBoardTests` with `Completing_a_quest_tells_its_giver`:

                    ```text
                    Passed: QuestBoardTests.Completing_a_quest_tells_its_giver
                    ```
                    """,
                ExpectedOutput = "Passed: QuestBoardTests.Completing_a_quest_tells_its_giver",
                MustContain = ["class RecordingCourier : ICourier", "ICourier courier", "Assert.Single("],
                Hint = "Complete is courier.Send(giver, $\"{quest} is done.\");. The note the test expects is \"Send(Mara, Wolves at the mill is done.)\".",
                Solution = """
                    using Xunit;

                    interface ICourier
                    {
                        void Send(string to, string message);
                    }

                    class RecordingCourier : ICourier
                    {
                        public List<string> Calls { get; } = [];

                        public void Send(string to, string message) => Calls.Add($"Send({to}, {message})");
                    }

                    class QuestBoard(ICourier courier)
                    {
                        public void Complete(string quest, string giver) => courier.Send(giver, $"{quest} is done.");
                    }

                    public class QuestBoardTests
                    {
                        [Fact]
                        public void Completing_a_quest_tells_its_giver()
                        {
                            RecordingCourier courier = new RecordingCourier();
                            QuestBoard board = new QuestBoard(courier);

                            board.Complete("Wolves at the mill", "Mara");

                            string call = Assert.Single(courier.Calls);
                            Assert.Equal("Send(Mara, Wolves at the mill is done.)", call);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.4.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the watchtower bell",
                Prompt = """
                    Without looking back, write an interface `IBell` with `void Ring(int times);`, a mock `RecordingBell` that notes `Ring(2)`, and a class `Watchtower` handed an IBell. Its `Spot(int foes)` rings once for each foe, but never more than 3 times, and doesn't ring at all for no foes. Test it in `WatchtowerTests`:

                    - `Foes_ring_the_bell_once_for_each`: 2 foes, one call, `Ring(2)`.
                    - `The_bell_rings_at_most_3_times`: 5 foes, one call, `Ring(3)`.
                    - `No_foes_no_bell`: 0 foes, no calls.

                    ```text
                    Passed: WatchtowerTests.Foes_ring_the_bell_once_for_each
                    Passed: WatchtowerTests.The_bell_rings_at_most_3_times
                    Passed: WatchtowerTests.No_foes_no_bell
                    ```
                    """,
                ExpectedOutput = """
                    Passed: WatchtowerTests.Foes_ring_the_bell_once_for_each
                    Passed: WatchtowerTests.The_bell_rings_at_most_3_times
                    Passed: WatchtowerTests.No_foes_no_bell
                    """,
                MustContain = ["interface IBell", "class RecordingBell : IBell", "IBell bell", "Assert.Empty(bell.Calls)"],
                Hint = "Spot rings only when foes > 0, with bell.Ring(Math.Min(foes, 3)).",
                Solution = """
                    using Xunit;

                    interface IBell
                    {
                        void Ring(int times);
                    }

                    class RecordingBell : IBell
                    {
                        public List<string> Calls { get; } = [];

                        public void Ring(int times) => Calls.Add($"Ring({times})");
                    }

                    class Watchtower(IBell bell)
                    {
                        public void Spot(int foes)
                        {
                            if (foes > 0)
                            {
                                bell.Ring(Math.Min(foes, 3));
                            }
                        }
                    }

                    public class WatchtowerTests
                    {
                        [Fact]
                        public void Foes_ring_the_bell_once_for_each()
                        {
                            RecordingBell bell = new RecordingBell();
                            Watchtower tower = new Watchtower(bell);

                            tower.Spot(2);

                            string call = Assert.Single(bell.Calls);
                            Assert.Equal("Ring(2)", call);
                        }

                        [Fact]
                        public void The_bell_rings_at_most_3_times()
                        {
                            RecordingBell bell = new RecordingBell();
                            Watchtower tower = new Watchtower(bell);

                            tower.Spot(5);

                            string call = Assert.Single(bell.Calls);
                            Assert.Equal("Ring(3)", call);
                        }

                        [Fact]
                        public void No_foes_no_bell()
                        {
                            RecordingBell bell = new RecordingBell();
                            Watchtower tower = new Watchtower(bell);

                            tower.Spot(0);

                            Assert.Empty(bell.Calls);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Calls as records",
                Prompt = """
                    Record each charge as a record instead of text. Write ILedger, then `record Charged(string Guest, int Gold);` and a mock `RecordingLedger` with `public List<Charged> Charges { get; } = [];`. Desk's `bool Book(string guest, int nights)` refuses fewer than 1 night, and otherwise charges 1 gold a night. Test it in `DeskTests`:

                    - `Each_booking_charges_its_own_guest`: Ayla books 2 nights, then Bram 1. Compare all the charges, in order, with an array of Charged.
                    - `A_refused_booking_charges_nothing`: Cora books 0 nights.

                    ```text
                    Passed: DeskTests.Each_booking_charges_its_own_guest
                    Passed: DeskTests.A_refused_booking_charges_nothing
                    ```
                    """,
                ExpectedOutput = """
                    Passed: DeskTests.Each_booking_charges_its_own_guest
                    Passed: DeskTests.A_refused_booking_charges_nothing
                    """,
                MustContain = ["record Charged(string Guest, int Gold);", "List<Charged>", "Charged[] expected"],
                Hint = "The mock's Charge is Charges.Add(new Charged(guest, gold));. Records compare by value, so Charged[] expected = [new Charged(\"Ayla\", 2), new Charged(\"Bram\", 1)]; works with Assert.Equal.",
                Solution = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    record Charged(string Guest, int Gold);

                    class RecordingLedger : ILedger
                    {
                        public List<Charged> Charges { get; } = [];

                        public void Charge(string guest, int gold) => Charges.Add(new Charged(guest, gold));
                    }

                    class Desk(ILedger ledger)
                    {
                        public bool Book(string guest, int nights)
                        {
                            if (nights < 1)
                            {
                                return false;
                            }

                            ledger.Charge(guest, nights);
                            return true;
                        }
                    }

                    public class DeskTests
                    {
                        [Fact]
                        public void Each_booking_charges_its_own_guest()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Desk desk = new Desk(ledger);
                            desk.Book("Ayla", 2);

                            desk.Book("Bram", 1);

                            Charged[] expected = [new Charged("Ayla", 2), new Charged("Bram", 1)];
                            Assert.Equal(expected, ledger.Charges);
                        }

                        [Fact]
                        public void A_refused_booking_charges_nothing()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Desk desk = new Desk(ledger);

                            desk.Book("Cora", 0);

                            Assert.Empty(ledger.Charges);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Once, not twice",
                Prompt = """
                    Guests say they're charged twice for every booking, but the test passes, because Contains only checks that a charge is there somewhere. First change the test to check for exactly one call, with Assert.Single, and see it fail. Then find the second charge in Desk and take it out:

                    ```text
                    Passed: DeskTests.Booking_charges_the_guest_once
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class Desk(ILedger ledger)
                    {
                        public void Book(string guest, int nights)
                        {
                            ledger.Charge(guest, nights);
                            Confirm(guest, nights);
                        }

                        private void Confirm(string guest, int nights)
                        {
                            ledger.Charge(guest, nights);
                        }
                    }

                    public class DeskTests
                    {
                        [Fact]
                        public void Booking_charges_the_guest_once()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Desk desk = new Desk(ledger);

                            desk.Book("Ayla", 3);

                            Assert.Contains("Charge(Ayla, 3)", ledger.Calls);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DeskTests.Booking_charges_the_guest_once",
                MustContain = ["Assert.Single(ledger.Calls)"],
                MustNotContain = ["Assert.Contains("],
                Hint = "With Single, the failure lists both notes. Confirm charges again; with its charge gone it does nothing, so Book only needs its own line.",
                Solution = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class Desk(ILedger ledger)
                    {
                        public void Book(string guest, int nights) => ledger.Charge(guest, nights);
                    }

                    public class DeskTests
                    {
                        [Fact]
                        public void Booking_charges_the_guest_once()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Desk desk = new Desk(ledger);

                            desk.Book("Ayla", 3);

                            string call = Assert.Single(ledger.Calls);
                            Assert.Equal("Charge(Ayla, 3)", call);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A fake and a mock together",
                Prompt = """
                    Resting at the inn costs 1 gold and writes the autosave. Write ISaveStore with the fake MemorySaveStore, and ILedger with the mock RecordingLedger, then a class `Inn` handed both, `Inn(ISaveStore store, ILedger ledger)`, whose `Rest(string guest)` charges the guest 1 gold and saves `Ayla rested` in the slot `autosave`. Test it in `InnTests`: `Resting_charges_1_gold`, which reads the mock, and `Resting_writes_the_autosave`, which loads from the fake:

                    ```text
                    Passed: InnTests.Resting_charges_1_gold
                    Passed: InnTests.Resting_writes_the_autosave
                    ```
                    """,
                ExpectedOutput = """
                    Passed: InnTests.Resting_charges_1_gold
                    Passed: InnTests.Resting_writes_the_autosave
                    """,
                MustContain = ["class MemorySaveStore : ISaveStore", "class RecordingLedger : ILedger", "ISaveStore store, ILedger ledger"],
                Hint = "Each test keeps a variable only for the double it reads, and hands the inn a new one of the other: new Inn(new MemorySaveStore(), ledger).",
                Solution = """
                    using Xunit;

                    interface ISaveStore
                    {
                        void Save(string slot, string text);
                        string? Load(string slot);
                    }

                    class MemorySaveStore : ISaveStore
                    {
                        private readonly Dictionary<string, string> _saves = new Dictionary<string, string>();

                        public void Save(string slot, string text) => _saves[slot] = text;

                        public string? Load(string slot) => _saves.TryGetValue(slot, out string? text) ? text : null;
                    }

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class Inn(ISaveStore store, ILedger ledger)
                    {
                        public void Rest(string guest)
                        {
                            ledger.Charge(guest, 1);
                            store.Save("autosave", $"{guest} rested");
                        }
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void Resting_charges_1_gold()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Inn inn = new Inn(new MemorySaveStore(), ledger);

                            inn.Rest("Ayla");

                            string call = Assert.Single(ledger.Calls);
                            Assert.Equal("Charge(Ayla, 1)", call);
                        }

                        [Fact]
                        public void Resting_writes_the_autosave()
                        {
                            MemorySaveStore store = new MemorySaveStore();
                            Inn inn = new Inn(store, new RecordingLedger());

                            inn.Rest("Ayla");

                            Assert.Equal("Ayla rested", store.Load("autosave"));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A reward paid only once",
                Prompt = """
                    A quest giver pays the reward and tells the journal, but a quest can only be turned in once. Write two interfaces, `IBank` with `void Pay(string hero, int gold);` and `IJournal` with `void Note(string quest, string change);`, with mocks `RecordingBank` and `RecordingJournal` noting `Pay(Ayla, 25)` and `Note(Wolves at the mill, done)`. Then a class `QuestGiver` handed both, whose `TurnIn(string hero, string quest, int reward)` pays and notes `done` the first time, and the next time only notes `already turned in`. Make the mocks and the giver in the test class's fields and constructor, and test:

                    - `Turning_in_pays_the_reward`: one call, `Pay(Ayla, 25)`.
                    - `Turning_in_twice_pays_once`.
                    - `The_journal_notes_each_turn_in`: after two turn-ins, both notes, in order.

                    ```text
                    Passed: QuestGiverTests.Turning_in_pays_the_reward
                    Passed: QuestGiverTests.Turning_in_twice_pays_once
                    Passed: QuestGiverTests.The_journal_notes_each_turn_in
                    ```
                    """,
                ExpectedOutput = """
                    Passed: QuestGiverTests.Turning_in_pays_the_reward
                    Passed: QuestGiverTests.Turning_in_twice_pays_once
                    Passed: QuestGiverTests.The_journal_notes_each_turn_in
                    """,
                MustContain = ["class RecordingBank : IBank", "class RecordingJournal : IJournal", "IBank bank, IJournal journal", "public QuestGiverTests()"],
                Hint = "QuestGiver keeps a private List<string> of quests already done. TurnIn checks it first: if the quest is there, note and return. The giver field is set in the test class's constructor, because a field's initializer can't use another field.",
                Solution = """
                    using Xunit;

                    interface IBank
                    {
                        void Pay(string hero, int gold);
                    }

                    interface IJournal
                    {
                        void Note(string quest, string change);
                    }

                    class RecordingBank : IBank
                    {
                        public List<string> Calls { get; } = [];

                        public void Pay(string hero, int gold) => Calls.Add($"Pay({hero}, {gold})");
                    }

                    class RecordingJournal : IJournal
                    {
                        public List<string> Calls { get; } = [];

                        public void Note(string quest, string change) => Calls.Add($"Note({quest}, {change})");
                    }

                    class QuestGiver(IBank bank, IJournal journal)
                    {
                        private readonly List<string> _done = [];

                        public void TurnIn(string hero, string quest, int reward)
                        {
                            if (_done.Contains(quest))
                            {
                                journal.Note(quest, "already turned in");
                                return;
                            }

                            _done.Add(quest);
                            bank.Pay(hero, reward);
                            journal.Note(quest, "done");
                        }
                    }

                    public class QuestGiverTests
                    {
                        private readonly RecordingBank _bank = new RecordingBank();
                        private readonly RecordingJournal _journal = new RecordingJournal();
                        private readonly QuestGiver _giver;

                        public QuestGiverTests()
                        {
                            _giver = new QuestGiver(_bank, _journal);
                        }

                        [Fact]
                        public void Turning_in_pays_the_reward()
                        {
                            _giver.TurnIn("Ayla", "Wolves at the mill", 25);

                            string call = Assert.Single(_bank.Calls);
                            Assert.Equal("Pay(Ayla, 25)", call);
                        }

                        [Fact]
                        public void Turning_in_twice_pays_once()
                        {
                            _giver.TurnIn("Ayla", "Wolves at the mill", 25);

                            _giver.TurnIn("Ayla", "Wolves at the mill", 25);

                            Assert.Single(_bank.Calls);
                        }

                        [Fact]
                        public void The_journal_notes_each_turn_in()
                        {
                            _giver.TurnIn("Ayla", "Wolves at the mill", 25);

                            _giver.TurnIn("Ayla", "Wolves at the mill", 25);

                            string[] expected = ["Note(Wolves at the mill, done)", "Note(Wolves at the mill, already turned in)"];
                            Assert.Equal(expected, _journal.Calls);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.5.4.d1",
                Prompt = """
                    The desk is right, but its test fails:

                    ```text
                    Failed: DeskTests.Booking_charges_the_guest_1_gold_a_night
                        Assert.Equal() failed
                        Expected: "Charge(Ayla, 3)"
                        Actual:   "Charge(3, Ayla)"
                    ```

                    A mock is code too. Find the bug in it, so the report says:

                    ```text
                    Passed: DeskTests.Booking_charges_the_guest_1_gold_a_night
                    ```
                    """,
                BrokenCode = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({gold}, {guest})");
                    }

                    class Desk(ILedger ledger)
                    {
                        public void Book(string guest, int nights) => ledger.Charge(guest, nights);
                    }

                    public class DeskTests
                    {
                        [Fact]
                        public void Booking_charges_the_guest_1_gold_a_night()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Desk desk = new Desk(ledger);

                            desk.Book("Ayla", 3);

                            string call = Assert.Single(ledger.Calls);
                            Assert.Equal("Charge(Ayla, 3)", call);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DeskTests.Booking_charges_the_guest_1_gold_a_night",
                Hint = "Compare the order of Charge's parameters with the order the mock writes them in its note.",
                Solution = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class Desk(ILedger ledger)
                    {
                        public void Book(string guest, int nights) => ledger.Charge(guest, nights);
                    }

                    public class DeskTests
                    {
                        [Fact]
                        public void Booking_charges_the_guest_1_gold_a_night()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Desk desk = new Desk(ledger);

                            desk.Book("Ayla", 3);

                            string call = Assert.Single(ledger.Calls);
                            Assert.Equal("Charge(Ayla, 3)", call);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a mock?",
                null,
                ["A test double that records how it was used, so a test can check the right calls were made", "A test double that does the real job in a simple way", "A test that's expected to fail", "A copy of the class under test"],
                0,
                "A mock does no real work. It notes each call it gets, and the test reads the notes."),
            new QuizQuestion(
                "When is a mock the right double?",
                null,
                ["When the result you're testing is a call to another object, such as a charge", "Whenever a class has a dependency", "When the code gives back a number", "Never: fakes always do better"],
                0,
                "If the result is a value or a state you can read, check that instead. Mock the calls that are the result."),
            new QuizQuestion(
                "The rule is \"a booking charges once\". Why use Assert.Single on the calls rather than Assert.Contains?",
                null,
                ["Contains still passes when there are two charges; Single fails", "Contains doesn't work on lists", "Single is faster", "There's no difference"],
                0,
                "Single checks that there's exactly one item, and hands it back so you can check what's in it."),
            new QuizQuestion(
                "A refused booking should charge nothing. Which assert checks that?",
                null,
                ["Assert.Empty(ledger.Calls)", "Assert.Null(ledger)", "Assert.False(ledger.Calls)", "Assert.Single(ledger.Calls)"],
                0,
                "Empty passes only when the mock was never called."),
            new QuizQuestion(
                "Why not mock every object a class talks to?",
                null,
                ["Tests then check how the code works, not what it does, and break when it's tidied", "Mocks can't implement interfaces", "It makes the code slower in the game", "xUnit allows only one mock for each test"],
                0,
                "Mock what leaves your code and matters to the world outside. Everything else is better tested by its results."),
        ],
        RecapCards =
        [
            new RecapCard("4.5.4.c1", "What is a mock?", "A test double that records how it was used, such as a ledger that notes every charge, so a test can check the right calls were made."),
            new RecapCard("4.5.4.c2", "When do you need a mock rather than a fake?", "When the result you're testing is a call to another object, such as a charge, a message or a save, rather than a value or a state you can read."),
            new RecapCard("4.5.4.c3", "Which asserts suit a mock's list of calls?", "Single for exactly one call, Equal with an array for several in order, and Empty for none. Contains lets extra calls slip through."),
        ],
    };

    private static LessonContent TestingTimeAndRandomness() => new()
    {
        LessonId = "4.5.5",
        Concept = """
            A test that passes at noon and fails at midnight is worse than no test at all. When it fails, you can't tell whether the code broke or the clock moved, so you learn to shrug at its failures, and one day a real one slips past.

            **Deterministic** means giving the same result every time for the same input. Tests need it, so clocks and dice are swapped for ones you control. A test that passes on some runs and fails on others, with no change to the code, is called a **flaky test**.

            **Why you'd want it.** Emberfall is full of time and chance: a blessing that wears off after an hour, rested XP that builds while you're away, a daily quest that resets at dawn, a critical hit on a 20. Every one of those rules needs tests that give the same answer on every run.

            Think of a referee checking the rules of a new board game. She doesn't throw the dice: she sets them down showing the numbers the rule is about, a double six, then a one. And she doesn't wait for midnight to try the midnight rule: she moves the clock's hands.

            **Time: a clock you can set.** Lesson 1.17.7 gave code that asks the time a TimeProvider. TimeProvider is an abstract class, and its GetUtcNow is virtual, so a class of your own can derive from it and give its own answer:

            ```
            class FakeClock(DateTimeOffset start) : TimeProvider
            {
                private DateTimeOffset _now = start;

                public override DateTimeOffset GetUtcNow() => _now;

                public void Advance(TimeSpan time) => _now += time;
            }
            ```

            **Piece by piece:**

            - `: TimeProvider` makes FakeClock a TimeProvider (lesson 2.8.1), so it can be handed to anything that asks for one.
            - `public override DateTimeOffset GetUtcNow()` replaces the real clock's answer (lesson 2.8.5) with `_now`, a moment the test chose.
            - Advance moves the clock on. Nothing waits: an hour passes in a moment.

            Here's a class that's handed a clock, and asks it whenever it decides:

            ```
            class Blessing(TimeProvider clock)
            {
                private DateTimeOffset _castAt;

                public void Cast() => _castAt = clock.GetUtcNow();

                public bool IsActive => clock.GetUtcNow() - _castAt < TimeSpan.FromHours(1);
            }
            ```

            The game makes it with `new Blessing(TimeProvider.System)`. A test hands it a FakeClock started at 09:00 on 14 March 2026, casts, moves the clock on 59 minutes and checks the blessing is active, or 60 minutes and checks it's gone. It's the same every run, at any hour.

            **The ready-made clock.** Test projects on a PC often use Microsoft's own fake clock, FakeTimeProvider, from the Microsoft.Extensions.TimeProvider.Testing package, as lesson 1.17.7 promised. You make it with a start time, move it with Advance or set it with SetUtcNow, and it handles TimeProvider's timers as well. Yours does the one job these lessons need.

            **Chance: dice you load.** Randomness goes behind an interface, IDice, as in lesson 2.19.5. Tests hand in LoadedDice with exactly the rolls they're about. The game will hand in real dice, which unit 6.5 builds with .NET's Random class, and which implement the same interface, so the tests never change. Unit 6.5 also shows how to make Random give the same numbers every run.

            **Other things that change.** A Dictionary or a HashSet doesn't promise any order (unit 3.2), so sort before comparing. Anything measured in real time, such as how long something took, changes from run to run too.

            **The rules:**

            1. Code that asks the time takes a TimeProvider. Code that rolls takes an IDice.
            2. Tests hand in a fake clock started at a fixed moment, and dice loaded with the rolls the test is about.
            3. Move time with Advance, never by waiting.
            4. Test the edges: 59 minutes and 60, the roll just below the target and the target itself.
            5. Sort anything whose order isn't promised before comparing it.

            **Common mistakes:**

            - `new FakeClock(DateTimeOffset.UtcNow)`. A fake clock started from the real one changes from run to run, just like the real one.
            - Forgetting override. `public DateTimeOffset GetUtcNow()` hides TimeProvider's method instead of replacing it, with warning **CS0114**, 'FakeClock.GetUtcNow()' hides inherited member 'TimeProvider.GetUtcNow()'. Code that's handed the clock as a TimeProvider still gets the real time.
            - A typo in the name: `public override DateTimeOffset GetUtcNo()` is **CS0115**, 'FakeClock.GetUtcNo()': no suitable method found to override.
            - Asking the clock twice in one decision (lesson 1.17.7).
            """,
        UnderTheHood = """
            **Why UTC.** GetUtcNow gives a moment with no time zone to go wrong. GetLocalNow works its answer out from GetUtcNow and the clock's LocalTimeZone (lesson 1.17.7). FakeClock doesn't change LocalTimeZone, so it's still the device's own zone, and a test that asked for local time would get different hours on different phones. Keep tests to UTC, or have the fake override LocalTimeZone too, with `public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;`.

            **More than now.** TimeProvider can also make timers and measure how long things take. FakeClock only answers GetUtcNow, which is all a class that compares moments needs. FakeTimeProvider handles the rest, which matters once code starts to wait, in unit 9.2.

            **Where flaky tests come from.** Almost always one of three places: the clock, chance, or an order nobody promised. A test that fails "sometimes" is telling you one of them is loose. Find it and pin it down, rather than running the test again until it passes.
            """,
        Words =
        [
            new GlossaryWord("flaky test", "A test that passes on some runs and fails on others, with no change to the code, usually because of the clock, chance or order."),
        ],
        Examples =
        [
            new WorkedExample(
                "A blessing that wears off",
                """
                using Xunit;

                class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }

                class Blessing(TimeProvider clock)
                {
                    private DateTimeOffset _castAt;

                    public void Cast() => _castAt = clock.GetUtcNow();

                    public bool IsActive => clock.GetUtcNow() - _castAt < TimeSpan.FromHours(1);
                }

                public class BlessingTests
                {
                    private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    private readonly Blessing _blessing;

                    public BlessingTests()
                    {
                        _blessing = new Blessing(_clock);
                    }

                    [Fact]
                    public void A_blessing_is_active_59_minutes_after_casting()
                    {
                        _blessing.Cast();

                        _clock.Advance(TimeSpan.FromMinutes(59));

                        Assert.True(_blessing.IsActive);
                    }

                    [Fact]
                    public void A_blessing_is_gone_an_hour_after_casting()
                    {
                        _blessing.Cast();

                        _clock.Advance(TimeSpan.FromHours(1));

                        Assert.False(_blessing.IsActive);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: BlessingTests.A_blessing_is_active_59_minutes_after_casting
                Passed: BlessingTests.A_blessing_is_gone_an_hour_after_casting
                ```

                The test class makes a new fake clock for every test, stopped at 09:00 on 14 March 2026, UTC. The blessing is made in the constructor, because a field's initializer can't use another field.

                In each test, Cast reads 09:00, then Advance moves the clock on, and IsActive reads the new time. 59 minutes is less than an hour, so the blessing holds; at exactly 60 minutes it's gone. Both tests run in a moment, and give the same answer at any time of day.

                **Try this:** change `<` to `<=` in IsActive. The second test fails: the blessing now lasts a minute longer than the rule says.
                """),
            new WorkedExample(
                "A critical hit on a 20",
                """
                using Xunit;

                interface IDice
                {
                    int Roll();
                }

                class LoadedDice(int[] rolls) : IDice
                {
                    private int _next = 0;

                    public int Roll()
                    {
                        int roll = rolls[_next];
                        _next = (_next + 1) % rolls.Length;
                        return roll;
                    }
                }

                class Attack(IDice dice)
                {
                    public int Damage(int weapon)
                    {
                        int roll = dice.Roll();
                        if (roll == 1)
                        {
                            return 0;
                        }

                        return roll == 20 ? weapon * 2 : weapon;
                    }
                }

                public class AttackTests
                {
                    [Theory]
                    [InlineData(1, 0)]
                    [InlineData(2, 12)]
                    [InlineData(19, 12)]
                    [InlineData(20, 24)]
                    public void A_1_misses_and_a_20_doubles(int roll, int expected)
                    {
                        Attack attack = new Attack(new LoadedDice([roll]));

                        int damage = attack.Damage(12);

                        Assert.Equal(expected, damage);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: AttackTests.A_1_misses_and_a_20_doubles(1, 0)
                Passed: AttackTests.A_1_misses_and_a_20_doubles(2, 12)
                Passed: AttackTests.A_1_misses_and_a_20_doubles(19, 12)
                Passed: AttackTests.A_1_misses_and_a_20_doubles(20, 24)
                ```

                A real 20-sided die would roll a 20 one time in twenty, so a test that threw it would check the critical rule only now and then. Loaded dice roll exactly what each row says.

                The rows sit on the edges: 1 and 20 are the special rolls, and 2 and 19 are the ordinary rolls right beside them.

                **Try this:** change `roll == 20` to `roll >= 19`. The row for 19 fails, and its values in the report show exactly which roll broke the rule.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                Blessing blessing = new Blessing(clock);
                blessing.Cast();
                clock.Advance(TimeSpan.FromMinutes(30));
                Console.WriteLine(blessing.IsActive);
                clock.Advance(TimeSpan.FromMinutes(30));
                Console.WriteLine(blessing.IsActive);

                class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }

                class Blessing(TimeProvider clock)
                {
                    private DateTimeOffset _castAt;

                    public void Cast() => _castAt = clock.GetUtcNow();

                    public bool IsActive => clock.GetUtcNow() - _castAt < TimeSpan.FromHours(1);
                }
                """,
                "What does this print, and how long does it take?",
                ["True, then False, at once", "True, then True, at once", "True, then False, after an hour", "False, then False, at once"],
                0,
                "Advance only changes the fake's moment, so nothing waits. After 30 minutes the blessing holds; after 60, the difference is no longer less than an hour."),
            new PredictQuestion(
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 23, 30, 0, TimeSpan.Zero));
                clock.Advance(TimeSpan.FromHours(1));
                Console.WriteLine(clock.GetUtcNow().ToString("yyyy-MM-dd HH:mm"));

                class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                "What does this print?",
                ["2026-03-15 00:30", "2026-03-14 24:30", "2026-03-14 00:30", "2026-03-14 23:30"],
                0,
                "Adding a TimeSpan to a DateTimeOffset carries over into the next day, just as it does for a DateTime (lesson 1.17.3)."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.5.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Your own fake clock",
                Prompt = """
                    Write `class FakeClock(DateTimeOffset start) : TimeProvider`, which overrides GetUtcNow to give back its own moment and has `public void Advance(TimeSpan time)`. Then a `Blessing` handed a TimeProvider, with `Cast()` and `IsActive`, active for less than an hour after casting. Test it in `BlessingTests`, with a clock started at 09:00 on 14 March 2026, UTC: `A_blessing_is_active_59_minutes_after_casting` and `A_blessing_is_gone_an_hour_after_casting`:

                    ```text
                    Passed: BlessingTests.A_blessing_is_active_59_minutes_after_casting
                    Passed: BlessingTests.A_blessing_is_gone_an_hour_after_casting
                    ```
                    """,
                ExpectedOutput = """
                    Passed: BlessingTests.A_blessing_is_active_59_minutes_after_casting
                    Passed: BlessingTests.A_blessing_is_gone_an_hour_after_casting
                    """,
                MustContain = ["class FakeClock(DateTimeOffset start) : TimeProvider", "public override DateTimeOffset GetUtcNow()", "TimeProvider clock", "new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero)"],
                MustNotContain = ["DateTimeOffset.UtcNow", "TimeProvider.System"],
                Hint = "FakeClock keeps private DateTimeOffset _now = start;. Advance is _now += time;. IsActive compares clock.GetUtcNow() - _castAt with TimeSpan.FromHours(1).",
                Solution = """
                    using Xunit;

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    class Blessing(TimeProvider clock)
                    {
                        private DateTimeOffset _castAt;

                        public void Cast() => _castAt = clock.GetUtcNow();

                        public bool IsActive => clock.GetUtcNow() - _castAt < TimeSpan.FromHours(1);
                    }

                    public class BlessingTests
                    {
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                        private readonly Blessing _blessing;

                        public BlessingTests()
                        {
                            _blessing = new Blessing(_clock);
                        }

                        [Fact]
                        public void A_blessing_is_active_59_minutes_after_casting()
                        {
                            _blessing.Cast();

                            _clock.Advance(TimeSpan.FromMinutes(59));

                            Assert.True(_blessing.IsActive);
                        }

                        [Fact]
                        public void A_blessing_is_gone_an_hour_after_casting()
                        {
                            _blessing.Cast();

                            _clock.Advance(TimeSpan.FromHours(1));

                            Assert.False(_blessing.IsActive);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Hand the blessing its clock",
                Prompt = """
                    This Blessing reads the real clock, `TimeProvider.System`, inside itself, so the tests can't hand it their fake, and the file doesn't build. Give Blessing a primary constructor taking `TimeProvider clock`, and use it instead:

                    ```text
                    Passed: BlessingTests.A_blessing_is_active_59_minutes_after_casting
                    Passed: BlessingTests.A_blessing_is_gone_an_hour_after_casting
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    class Blessing
                    {
                        private DateTimeOffset _castAt;

                        public void Cast() => _castAt = TimeProvider.System.GetUtcNow();

                        public bool IsActive => TimeProvider.System.GetUtcNow() - _castAt < TimeSpan.FromHours(1);
                    }

                    public class BlessingTests
                    {
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                        private readonly Blessing _blessing;

                        public BlessingTests()
                        {
                            _blessing = new Blessing(_clock);
                        }

                        [Fact]
                        public void A_blessing_is_active_59_minutes_after_casting()
                        {
                            _blessing.Cast();

                            _clock.Advance(TimeSpan.FromMinutes(59));

                            Assert.True(_blessing.IsActive);
                        }

                        [Fact]
                        public void A_blessing_is_gone_an_hour_after_casting()
                        {
                            _blessing.Cast();

                            _clock.Advance(TimeSpan.FromHours(1));

                            Assert.False(_blessing.IsActive);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: BlessingTests.A_blessing_is_active_59_minutes_after_casting
                    Passed: BlessingTests.A_blessing_is_gone_an_hour_after_casting
                    """,
                MustContain = ["class Blessing(TimeProvider clock)"],
                MustNotContain = ["TimeProvider.System"],
                Hint = "Both places that say TimeProvider.System become clock, the clock Blessing was handed.",
                Solution = """
                    using Xunit;

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    class Blessing(TimeProvider clock)
                    {
                        private DateTimeOffset _castAt;

                        public void Cast() => _castAt = clock.GetUtcNow();

                        public bool IsActive => clock.GetUtcNow() - _castAt < TimeSpan.FromHours(1);
                    }

                    public class BlessingTests
                    {
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                        private readonly Blessing _blessing;

                        public BlessingTests()
                        {
                            _blessing = new Blessing(_clock);
                        }

                        [Fact]
                        public void A_blessing_is_active_59_minutes_after_casting()
                        {
                            _blessing.Cast();

                            _clock.Advance(TimeSpan.FromMinutes(59));

                            Assert.True(_blessing.IsActive);
                        }

                        [Fact]
                        public void A_blessing_is_gone_an_hour_after_casting()
                        {
                            _blessing.Cast();

                            _clock.Advance(TimeSpan.FromHours(1));

                            Assert.False(_blessing.IsActive);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Every roll that matters",
                Prompt = """
                    Write IDice and LoadedDice, then a class `Attack` handed an IDice, with `public int Damage(int weapon)`: it rolls a 20-sided die, where a 1 misses for 0, a 20 doubles the weapon's damage, and anything else does the weapon's damage. Test every roll that matters with one theory in `AttackTests`, `A_1_misses_and_a_20_doubles(int roll, int expected)`, for a weapon of 12 and rolls of 1, 2, 19 and 20:

                    ```text
                    Passed: AttackTests.A_1_misses_and_a_20_doubles(1, 0)
                    Passed: AttackTests.A_1_misses_and_a_20_doubles(2, 12)
                    Passed: AttackTests.A_1_misses_and_a_20_doubles(19, 12)
                    Passed: AttackTests.A_1_misses_and_a_20_doubles(20, 24)
                    ```
                    """,
                ExpectedOutput = """
                    Passed: AttackTests.A_1_misses_and_a_20_doubles(1, 0)
                    Passed: AttackTests.A_1_misses_and_a_20_doubles(2, 12)
                    Passed: AttackTests.A_1_misses_and_a_20_doubles(19, 12)
                    Passed: AttackTests.A_1_misses_and_a_20_doubles(20, 24)
                    """,
                MustContain = ["IDice dice", "new LoadedDice([roll])", "[Theory]"],
                Hint = "Roll once into a variable, then decide: a 1 gives 0, a 20 gives weapon * 2, and the rest give weapon.",
                Solution = """
                    using Xunit;

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Attack(IDice dice)
                    {
                        public int Damage(int weapon)
                        {
                            int roll = dice.Roll();
                            if (roll == 1)
                            {
                                return 0;
                            }

                            return roll == 20 ? weapon * 2 : weapon;
                        }
                    }

                    public class AttackTests
                    {
                        [Theory]
                        [InlineData(1, 0)]
                        [InlineData(2, 12)]
                        [InlineData(19, 12)]
                        [InlineData(20, 24)]
                        public void A_1_misses_and_a_20_doubles(int roll, int expected)
                        {
                            Attack attack = new Attack(new LoadedDice([roll]));

                            int damage = attack.Damage(12);

                            Assert.Equal(expected, damage);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.5.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: a cooldown",
                Prompt = """
                    Without looking back, write the FakeClock, then `class Cooldown(TimeProvider clock, TimeSpan length)` with `public bool IsReady` and `public void Use()`. A new ability is ready; after Use it isn't, until the length has passed. Test it in `CooldownTests`, with a clock started at 09:00 on 14 March 2026, UTC, and a cooldown of 30 seconds:

                    - `A_new_ability_is_ready`
                    - `It_isnt_ready_straight_after_use`
                    - `It_is_ready_again_when_the_cooldown_ends`: 30 seconds after use.

                    ```text
                    Passed: CooldownTests.A_new_ability_is_ready
                    Passed: CooldownTests.It_isnt_ready_straight_after_use
                    Passed: CooldownTests.It_is_ready_again_when_the_cooldown_ends
                    ```
                    """,
                ExpectedOutput = """
                    Passed: CooldownTests.A_new_ability_is_ready
                    Passed: CooldownTests.It_isnt_ready_straight_after_use
                    Passed: CooldownTests.It_is_ready_again_when_the_cooldown_ends
                    """,
                MustContain = ["class FakeClock(DateTimeOffset start) : TimeProvider", "public override DateTimeOffset GetUtcNow()", "class Cooldown(TimeProvider clock, TimeSpan length)"],
                MustNotContain = ["DateTimeOffset.UtcNow", "TimeProvider.System"],
                Hint = "Keep the moment it's ready again: Use sets _readyAt = clock.GetUtcNow() + length, and IsReady is clock.GetUtcNow() >= _readyAt. A DateTimeOffset field starts at its default value, the first moment of year 1, so a new ability is ready.",
                Solution = """
                    using Xunit;

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    class Cooldown(TimeProvider clock, TimeSpan length)
                    {
                        private DateTimeOffset _readyAt;

                        public bool IsReady => clock.GetUtcNow() >= _readyAt;

                        public void Use() => _readyAt = clock.GetUtcNow() + length;
                    }

                    public class CooldownTests
                    {
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                        private readonly Cooldown _cooldown;

                        public CooldownTests()
                        {
                            _cooldown = new Cooldown(_clock, TimeSpan.FromSeconds(30));
                        }

                        [Fact]
                        public void A_new_ability_is_ready()
                        {
                            Assert.True(_cooldown.IsReady);
                        }

                        [Fact]
                        public void It_isnt_ready_straight_after_use()
                        {
                            _cooldown.Use();

                            Assert.False(_cooldown.IsReady);
                        }

                        [Fact]
                        public void It_is_ready_again_when_the_cooldown_ends()
                        {
                            _cooldown.Use();

                            _clock.Advance(TimeSpan.FromSeconds(30));

                            Assert.True(_cooldown.IsReady);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Rested XP, by the clock",
                Prompt = """
                    Write the FakeClock, then `class RestedXp(TimeProvider clock)` with `public void Leave()`, which notes when the player left, and `public int Earned()`: 10 XP for every whole hour since then, up to 240. Test it in `RestedXpTests` with a clock started at 22:00 on 14 March 2026, UTC: a theory `Rested_xp_is_10_an_hour_up_to_240(int hours, int expected)` for 0, 5, 24 and 48 hours away, and a fact `Part_of_an_hour_doesnt_count`, for 90 minutes away:

                    ```text
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(0, 0)
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(5, 50)
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(24, 240)
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(48, 240)
                    Passed: RestedXpTests.Part_of_an_hour_doesnt_count
                    ```
                    """,
                ExpectedOutput = """
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(0, 0)
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(5, 50)
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(24, 240)
                    Passed: RestedXpTests.Rested_xp_is_10_an_hour_up_to_240(48, 240)
                    Passed: RestedXpTests.Part_of_an_hour_doesnt_count
                    """,
                MustContain = ["class RestedXp(TimeProvider clock)", "TimeSpan.FromHours(hours)", "TotalHours"],
                MustNotContain = ["DateTimeOffset.UtcNow", "TimeProvider.System"],
                Hint = "The time away is clock.GetUtcNow() - _leftAt, a TimeSpan. (int) of its TotalHours drops the part of an hour (lesson 1.11.4), and Math.Min stops it at 240.",
                Solution = """
                    using Xunit;

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    class RestedXp(TimeProvider clock)
                    {
                        private DateTimeOffset _leftAt;

                        public void Leave() => _leftAt = clock.GetUtcNow();

                        public int Earned()
                        {
                            int hoursAway = (int)(clock.GetUtcNow() - _leftAt).TotalHours;
                            return Math.Min(240, hoursAway * 10);
                        }
                    }

                    public class RestedXpTests
                    {
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 22, 0, 0, TimeSpan.Zero));
                        private readonly RestedXp _rested;

                        public RestedXpTests()
                        {
                            _rested = new RestedXp(_clock);
                        }

                        [Theory]
                        [InlineData(0, 0)]
                        [InlineData(5, 50)]
                        [InlineData(24, 240)]
                        [InlineData(48, 240)]
                        public void Rested_xp_is_10_an_hour_up_to_240(int hours, int expected)
                        {
                            _rested.Leave();

                            _clock.Advance(TimeSpan.FromHours(hours));

                            Assert.Equal(expected, _rested.Earned());
                        }

                        [Fact]
                        public void Part_of_an_hour_doesnt_count()
                        {
                            _rested.Leave();

                            _clock.Advance(TimeSpan.FromMinutes(90));

                            Assert.Equal(10, _rested.Earned());
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The test that depends on today",
                Prompt = """
                    These tests were written for a clock that starts at 07:00, but the fake starts from the real clock, so they pass or fail depending on when you run them: flaky tests. Start the fake at 07:00 on 14 March 2026, UTC, and change nothing else:

                    ```text
                    Passed: InnTests.The_inn_is_shut_at_7
                    Passed: InnTests.It_opens_at_8
                    Passed: InnTests.It_shuts_at_22
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    class Inn(TimeProvider clock)
                    {
                        public bool IsOpen
                        {
                            get
                            {
                                int hour = clock.GetUtcNow().Hour;
                                return hour >= 8 && hour < 22;
                            }
                        }
                    }

                    public class InnTests
                    {
                        private readonly FakeClock _clock = new FakeClock(DateTimeOffset.UtcNow);
                        private readonly Inn _inn;

                        public InnTests()
                        {
                            _inn = new Inn(_clock);
                        }

                        [Fact]
                        public void The_inn_is_shut_at_7()
                        {
                            Assert.False(_inn.IsOpen);
                        }

                        [Fact]
                        public void It_opens_at_8()
                        {
                            _clock.Advance(TimeSpan.FromHours(1));

                            Assert.True(_inn.IsOpen);
                        }

                        [Fact]
                        public void It_shuts_at_22()
                        {
                            _clock.Advance(TimeSpan.FromHours(15));

                            Assert.False(_inn.IsOpen);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: InnTests.The_inn_is_shut_at_7
                    Passed: InnTests.It_opens_at_8
                    Passed: InnTests.It_shuts_at_22
                    """,
                MustContain = ["new FakeClock(new DateTimeOffset(2026, 3, 14, 7, 0, 0, TimeSpan.Zero))"],
                MustNotContain = ["DateTimeOffset.UtcNow"],
                Hint = "A DateTimeOffset is made from the year, month, day, hour, minute, second and its offset from UTC, which is TimeSpan.Zero for UTC itself.",
                Solution = """
                    using Xunit;

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    class Inn(TimeProvider clock)
                    {
                        public bool IsOpen
                        {
                            get
                            {
                                int hour = clock.GetUtcNow().Hour;
                                return hour >= 8 && hour < 22;
                            }
                        }
                    }

                    public class InnTests
                    {
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 7, 0, 0, TimeSpan.Zero));
                        private readonly Inn _inn;

                        public InnTests()
                        {
                            _inn = new Inn(_clock);
                        }

                        [Fact]
                        public void The_inn_is_shut_at_7()
                        {
                            Assert.False(_inn.IsOpen);
                        }

                        [Fact]
                        public void It_opens_at_8()
                        {
                            _clock.Advance(TimeSpan.FromHours(1));

                            Assert.True(_inn.IsOpen);
                        }

                        [Fact]
                        public void It_shuts_at_22()
                        {
                            _clock.Advance(TimeSpan.FromHours(15));

                            Assert.False(_inn.IsOpen);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Fishing at dawn",
                Prompt = """
                    Fish bite best at dawn. Write IDice, LoadedDice and the FakeClock, then `class Fishing(IDice dice, TimeProvider clock)` with `public string Cast()`: from 05:00 until 08:00 UTC a roll of 4 or more catches, and at any other hour it takes a 6. A catch gives back `A fish!`, and a miss `Nothing bites.`. Test it in `FishingTests`, on 14 March 2026:

                    - `At_dawn_a_4_catches_a_fish`: at 06:00, a roll of 4.
                    - `At_noon_a_4_catches_nothing`: at 12:00, a roll of 4.
                    - `At_noon_a_6_catches_a_fish`: at 12:00, a roll of 6.

                    ```text
                    Passed: FishingTests.At_dawn_a_4_catches_a_fish
                    Passed: FishingTests.At_noon_a_4_catches_nothing
                    Passed: FishingTests.At_noon_a_6_catches_a_fish
                    ```
                    """,
                ExpectedOutput = """
                    Passed: FishingTests.At_dawn_a_4_catches_a_fish
                    Passed: FishingTests.At_noon_a_4_catches_nothing
                    Passed: FishingTests.At_noon_a_6_catches_a_fish
                    """,
                MustContain = ["class Fishing(IDice dice, TimeProvider clock)", "class FakeClock(DateTimeOffset start) : TimeProvider", "new LoadedDice("],
                MustNotContain = ["DateTimeOffset.UtcNow", "TimeProvider.System"],
                Hint = "Work out the roll needed from the clock's hour first: hour >= 5 && hour < 8 ? 4 : 6. Then roll once and compare.",
                Solution = """
                    using Xunit;

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    class Fishing(IDice dice, TimeProvider clock)
                    {
                        public string Cast()
                        {
                            int hour = clock.GetUtcNow().Hour;
                            int needed = hour >= 5 && hour < 8 ? 4 : 6;
                            return dice.Roll() >= needed ? "A fish!" : "Nothing bites.";
                        }
                    }

                    public class FishingTests
                    {
                        [Fact]
                        public void At_dawn_a_4_catches_a_fish()
                        {
                            FakeClock dawn = new FakeClock(new DateTimeOffset(2026, 3, 14, 6, 0, 0, TimeSpan.Zero));
                            Fishing fishing = new Fishing(new LoadedDice([4]), dawn);

                            Assert.Equal("A fish!", fishing.Cast());
                        }

                        [Fact]
                        public void At_noon_a_4_catches_nothing()
                        {
                            FakeClock noon = new FakeClock(new DateTimeOffset(2026, 3, 14, 12, 0, 0, TimeSpan.Zero));
                            Fishing fishing = new Fishing(new LoadedDice([4]), noon);

                            Assert.Equal("Nothing bites.", fishing.Cast());
                        }

                        [Fact]
                        public void At_noon_a_6_catches_a_fish()
                        {
                            FakeClock noon = new FakeClock(new DateTimeOffset(2026, 3, 14, 12, 0, 0, TimeSpan.Zero));
                            Fishing fishing = new Fishing(new LoadedDice([6]), noon);

                            Assert.Equal("A fish!", fishing.Cast());
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The daily quest resets at dawn",
                Prompt = """
                    The daily quest can be taken once a day, and resets at 06:00 UTC every morning. Write the FakeClock, then `class DailyQuest(TimeProvider clock)` with `public bool TryTake()`: true the first time, then false until the next 06:00 after the last take. Test it in `DailyQuestTests` with a clock started at 09:00 on 14 March 2026, UTC:

                    - `The_first_take_works`
                    - `A_second_take_the_same_day_is_refused`: 5 hours after the first.
                    - `Not_a_minute_before_6_the_next_morning`: 20 hours and 59 minutes after the first, at 05:59.
                    - `It_resets_at_6_the_next_morning`: 21 hours after the first.

                    ```text
                    Passed: DailyQuestTests.The_first_take_works
                    Passed: DailyQuestTests.A_second_take_the_same_day_is_refused
                    Passed: DailyQuestTests.Not_a_minute_before_6_the_next_morning
                    Passed: DailyQuestTests.It_resets_at_6_the_next_morning
                    ```
                    """,
                ExpectedOutput = """
                    Passed: DailyQuestTests.The_first_take_works
                    Passed: DailyQuestTests.A_second_take_the_same_day_is_refused
                    Passed: DailyQuestTests.Not_a_minute_before_6_the_next_morning
                    Passed: DailyQuestTests.It_resets_at_6_the_next_morning
                    """,
                MustContain = ["class DailyQuest(TimeProvider clock)", "class FakeClock(DateTimeOffset start) : TimeProvider"],
                MustNotContain = ["DateTimeOffset.UtcNow", "TimeProvider.System"],
                Hint = "Keep the next reset in a field, which starts at its default, long ago. TryTake gives false while now is before it. Otherwise it works out 06:00 on today's date: if now is before that, that's the next reset; if not, it's the same time a day later.",
                Solution = """
                    using Xunit;

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    class DailyQuest(TimeProvider clock)
                    {
                        private DateTimeOffset _nextReset;

                        public bool TryTake()
                        {
                            DateTimeOffset now = clock.GetUtcNow();
                            if (now < _nextReset)
                            {
                                return false;
                            }

                            DateTimeOffset dawn = new DateTimeOffset(now.Year, now.Month, now.Day, 6, 0, 0, TimeSpan.Zero);
                            _nextReset = now < dawn ? dawn : dawn.AddDays(1);
                            return true;
                        }
                    }

                    public class DailyQuestTests
                    {
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                        private readonly DailyQuest _quest;

                        public DailyQuestTests()
                        {
                            _quest = new DailyQuest(_clock);
                        }

                        [Fact]
                        public void The_first_take_works()
                        {
                            Assert.True(_quest.TryTake());
                        }

                        [Fact]
                        public void A_second_take_the_same_day_is_refused()
                        {
                            _quest.TryTake();
                            _clock.Advance(TimeSpan.FromHours(5));

                            bool taken = _quest.TryTake();

                            Assert.False(taken);
                        }

                        [Fact]
                        public void Not_a_minute_before_6_the_next_morning()
                        {
                            _quest.TryTake();
                            _clock.Advance(TimeSpan.FromHours(20));
                            _clock.Advance(TimeSpan.FromMinutes(59));

                            bool taken = _quest.TryTake();

                            Assert.False(taken);
                        }

                        [Fact]
                        public void It_resets_at_6_the_next_morning()
                        {
                            _quest.TryTake();
                            _clock.Advance(TimeSpan.FromHours(21));

                            bool taken = _quest.TryTake();

                            Assert.True(taken);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.5.5.d1",
                Prompt = """
                    The editor shows warning **CS0114**, 'FakeClock.GetUtcNow()' hides inherited member 'TimeProvider.GetUtcNow()', and the second test fails:

                    ```text
                    Passed: BlessingTests.A_blessing_is_active_59_minutes_after_casting
                    Failed: BlessingTests.A_blessing_is_gone_an_hour_after_casting
                        Assert.False() failed: it was true.
                    ```

                    Blessing is handed the clock as a TimeProvider, so which GetUtcNow does it call? Fix FakeClock, so the report says:

                    ```text
                    Passed: BlessingTests.A_blessing_is_active_59_minutes_after_casting
                    Passed: BlessingTests.A_blessing_is_gone_an_hour_after_casting
                    ```
                    """,
                BrokenCode = """
                    using Xunit;

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    class Blessing(TimeProvider clock)
                    {
                        private DateTimeOffset _castAt;

                        public void Cast() => _castAt = clock.GetUtcNow();

                        public bool IsActive => clock.GetUtcNow() - _castAt < TimeSpan.FromHours(1);
                    }

                    public class BlessingTests
                    {
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                        private readonly Blessing _blessing;

                        public BlessingTests()
                        {
                            _blessing = new Blessing(_clock);
                        }

                        [Fact]
                        public void A_blessing_is_active_59_minutes_after_casting()
                        {
                            _blessing.Cast();

                            _clock.Advance(TimeSpan.FromMinutes(59));

                            Assert.True(_blessing.IsActive);
                        }

                        [Fact]
                        public void A_blessing_is_gone_an_hour_after_casting()
                        {
                            _blessing.Cast();

                            _clock.Advance(TimeSpan.FromHours(1));

                            Assert.False(_blessing.IsActive);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: BlessingTests.A_blessing_is_active_59_minutes_after_casting
                    Passed: BlessingTests.A_blessing_is_gone_an_hour_after_casting
                    """,
                Hint = "Without override, FakeClock's GetUtcNow is a new method that only code holding a FakeClock can see. Blessing holds a TimeProvider, so it still calls the real clock, where an hour never passes during a test.",
                Solution = """
                    using Xunit;

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    class Blessing(TimeProvider clock)
                    {
                        private DateTimeOffset _castAt;

                        public void Cast() => _castAt = clock.GetUtcNow();

                        public bool IsActive => clock.GetUtcNow() - _castAt < TimeSpan.FromHours(1);
                    }

                    public class BlessingTests
                    {
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                        private readonly Blessing _blessing;

                        public BlessingTests()
                        {
                            _blessing = new Blessing(_clock);
                        }

                        [Fact]
                        public void A_blessing_is_active_59_minutes_after_casting()
                        {
                            _blessing.Cast();

                            _clock.Advance(TimeSpan.FromMinutes(59));

                            Assert.True(_blessing.IsActive);
                        }

                        [Fact]
                        public void A_blessing_is_gone_an_hour_after_casting()
                        {
                            _blessing.Cast();

                            _clock.Advance(TimeSpan.FromHours(1));

                            Assert.False(_blessing.IsActive);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does deterministic mean?",
                null,
                ["Giving the same result every time for the same input", "Running as fast as possible", "Deciding at random", "Having no bugs"],
                0,
                "A deterministic test passes or fails because of the code, never because of the hour or the luck of the dice."),
            new QuizQuestion(
                "How do you write a fake clock?",
                null,
                ["Derive a class from TimeProvider and override GetUtcNow to give back a moment the test chose", "Write new TimeProvider() and set its time", "Change the phone's clock before each test", "Call DateTime.Now and add an hour"],
                0,
                "TimeProvider is abstract and GetUtcNow is virtual, so a derived class can give any answer it likes."),
            new QuizQuestion(
                "What is FakeTimeProvider?",
                null,
                ["Microsoft's ready-made fake clock, from the Microsoft.Extensions.TimeProvider.Testing package", "The real clock under another name", "A method of DateTime", "A Unity component"],
                0,
                "It does what your FakeClock does, and more: Advance, SetUtcNow and timers."),
            new QuizQuestion(
                "A test is about the critical hit on a 20. What does it hand the attack?",
                null,
                ["new LoadedDice([20])", "Real dice, rolled until a 20 comes up", "Nothing: it calls Damage until it doubles", "new LoadedDice([1, 20])"],
                0,
                "Loaded dice roll exactly what the test is about, on every run."),
            new QuizQuestion(
                "FakeClock's GetUtcNow is missing override. What happens?",
                null,
                ["Code handed the clock as a TimeProvider still gets the real time, and the compiler warns with CS0114", "The code doesn't build", "Every test passes", "The fake clock stops at midnight"],
                0,
                "Without override, the method hides TimeProvider's instead of replacing it. Only code holding a FakeClock would see it."),
        ],
        RecapCards =
        [
            new RecapCard("4.5.5.c1", "What does deterministic mean, and why do tests need it?", "Giving the same result every time for the same input. A test that depends on the clock or chance can fail when nothing is wrong, and nobody trusts it."),
            new RecapCard("4.5.5.c2", "How do you test code that asks the time?", "Hand it a TimeProvider. In tests, use a fake clock derived from TimeProvider that overrides GetUtcNow, started at a fixed moment and moved with Advance."),
            new RecapCard("4.5.5.c3", "How do you test code that rolls dice?", "Put the dice behind an interface such as IDice, and hand in loaded dice that roll exactly what the test is about."),
        ],
    };

    private static LessonContent TestDrivenDevelopment() => new()
    {
        LessonId = "4.5.6",
        Concept = """
            So far, the code has always come first and its tests after. This lesson turns that round.

            **Test-driven development** is writing a failing test first, then just enough code to pass it, in small steps. It's often called TDD.

            **Why you'd want it.** The test says exactly what the code must do before a line of it exists, so you never write code that nothing needs. You see every test fail before it passes, so you know it can catch a bug: lesson 4.4.1 warned that a test you've never seen fail might not be testing anything. And the code comes out testable, because a test used it before it was written. Its dependencies are handed in from the start, because the test had to hand them in.

            Think of a tailor who takes the measurements before she cuts the cloth. The measurements are the tests: the coat is finished when it fits every one of them, and not before.

            Here are the steps, with the inn's prices. A night costs 1 gold, and every seventh night is free.

            **Step 1: write one test.** It's for the next small piece of behaviour:

            ```
            using Xunit;

            public class StayTests
            {
                [Fact]
                public void One_night_costs_1_gold()
                {
                    Assert.Equal(1, Stay.Price(1));
                }
            }
            ```

            **Step 2: run it, and watch it fail.** This one doesn't even build: **CS0103**, The name 'Stay' does not exist in the current context. A test that doesn't build counts as failing, and it's telling you what to write next: a class called Stay, with a method Price that takes a number of nights and gives back an int.

            **Step 3: write just enough code.** Make the test pass, and run every test:

            ```
            static class Stay
            {
                public static int Price(int nights) => nights;
            }
            ```

            ```text
            Passed: StayTests.One_night_costs_1_gold
            ```

            **Step 4: pick the next behaviour.** Then go back to step 1. Seven nights should cost 6, so the next test is `Assert.Equal(6, Stay.Price(7));`. It fails with Expected: 6 and Actual: 7, exactly the failure you expected. Then `nights - nights / 7` passes both.

            **A test list.** Before you start, write down the behaviours you mean to test, one short line each, as comments at the top of the file. That's a **test list**. Start with the simplest, and cross each off as its test passes. When you think of something new halfway through, it goes on the list, not into the code. The inn's list:

            - One night costs 1 gold.
            - Seven nights cost 6 gold.
            - Fourteen nights cost 12 gold.
            - A stay of no nights is refused.

            **The rules:**

            1. Write no code without a failing test that needs it.
            2. One test at a time: the smallest next step.
            3. Run it, and watch it fail for the reason you expect.
            4. Write just enough code to pass it.
            5. Run every test, then pick the next one off the list.

            **Common mistakes:**

            - Writing several tests, then a pile of code to pass them all at once. When something fails, you don't know which step broke it.
            - Writing more than the test needs: "while I'm here, I'll add the winter prices". Code that no test asked for is code that no test checks.
            - Writing the code before running the new test, so you never see it fail.
            - A test that fails for the wrong reason. A typo, `Stay.Prise(7)`, is **CS0117**, 'Stay' does not contain a definition for 'Prise'. Read every failure: it should say what you expected it to say.

            The next lesson adds the step that keeps code written this way tidy.
            """,
        UnderTheHood = """
            **Where it comes from.** Kent Beck described test-driven development around the start of the 2000s, in his book Test-Driven Development: By Example. Programmers had written tests first before then, but he turned the habit into a method that spread to teams everywhere.

            **The build error as a design tool.** In C#, the first test for something new usually doesn't build, because the class isn't there yet. That's useful. The test is the first code that ever uses the class, so it chooses the names, the parameters and the answer's type from the caller's side, which is where they matter most. Code editors on a PC can even write the missing method's outline from the error.

            **Doubles from the start.** TDD and dependency injection go together. When the first test for a desk needs a ledger, you write the interface the test wants, and a mock for it, before any real ledger exists. The real one comes later, built to fit an interface that's already been tested.

            **Small steps.** Each trip round takes a minute or two. If a step goes wrong, you've lost a minute, and the last version that passed every test is one small change back.
            """,
        Words =
        [
            new GlossaryWord("test list", "A list of the behaviours you mean to test, written before you start and crossed off one at a time as each test passes."),
        ],
        Examples =
        [
            new WorkedExample(
                "The second test, failing first",
                """
                // Test list:
                // - One night costs 1 gold. (done)
                // - Seven nights cost 6 gold.
                using Xunit;

                static class Stay
                {
                    public static int Price(int nights) => nights;
                }

                public class StayTests
                {
                    [Fact]
                    public void One_night_costs_1_gold()
                    {
                        Assert.Equal(1, Stay.Price(1));
                    }

                    [Fact]
                    public void Seven_nights_cost_6_gold()
                    {
                        Assert.Equal(6, Stay.Price(7));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: StayTests.One_night_costs_1_gold
                Failed: StayTests.Seven_nights_cost_6_gold
                    Assert.Equal() failed
                    Expected: 6
                    Actual:   7
                ```

                This is the moment TDD wants: a new test, failing for exactly the reason you expected. Price still charges for every night, so a week costs 7.

                The test list sits at the top as comments. The first line is done; the second now has its test.

                **Try this:** change Price to `nights - nights / 7`. Dividing two ints drops the remainder (lesson 1.10.1), so 7 / 7 is 1 free night, and 1 / 7 is 0. Both tests pass.
                """),
            new WorkedExample(
                "The whole list, crossed off",
                """
                // Test list:
                // - One night costs 1 gold. (done)
                // - Seven nights cost 6 gold. (done)
                // - Fourteen nights cost 12 gold. (done)
                // - A stay of no nights is refused. (done)
                using Xunit;

                static class Stay
                {
                    public static int Price(int nights)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                        return nights - nights / 7;
                    }
                }

                public class StayTests
                {
                    [Fact]
                    public void One_night_costs_1_gold()
                    {
                        Assert.Equal(1, Stay.Price(1));
                    }

                    [Fact]
                    public void Seven_nights_cost_6_gold()
                    {
                        Assert.Equal(6, Stay.Price(7));
                    }

                    [Fact]
                    public void Fourteen_nights_cost_12_gold()
                    {
                        Assert.Equal(12, Stay.Price(14));
                    }

                    [Fact]
                    public void A_stay_of_no_nights_is_refused()
                    {
                        Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: StayTests.One_night_costs_1_gold
                Passed: StayTests.Seven_nights_cost_6_gold
                Passed: StayTests.Fourteen_nights_cost_12_gold
                Passed: StayTests.A_stay_of_no_nights_is_refused
                ```

                Each test was written before the code it needed. The first made Stay and Price exist. The second made the seventh night free. The third passed as soon as it was written, because `nights / 7` already counts two free nights in fourteen; it stays, because it pins the rule down for later changes. The fourth failed with `Actual: nothing was thrown`, and the line with ThrowIfNegativeOrZero (lesson 4.2.2) made it pass.

                **Try this:** add "Three nights cost 3 gold." to the list, then its test. Does it fail first, or pass straight away?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Xunit;

                public class StayTests
                {
                    [Fact]
                    public void One_night_costs_1_gold()
                    {
                        Assert.Equal(1, Stay.Price(1));
                    }
                }
                """,
                "This test was written first, and there's no Stay class yet. What happens when you run the tests?",
                ["It doesn't build: CS0103, The name 'Stay' does not exist in the current context", "Failed, with Expected: 1 and Actual: 0", "Passed", "The test is skipped"],
                0,
                "A test for code that isn't written yet doesn't build. In TDD that counts as the first failure, and the error says what to write."),
            new PredictQuestion(
                """
                using Xunit;

                static class Stay
                {
                    public static int Price(int nights) => nights;
                }

                public class StayTests
                {
                    [Fact]
                    public void One_night_costs_1_gold()
                    {
                        Assert.Equal(1, Stay.Price(1));
                    }

                    [Fact]
                    public void Two_nights_cost_2_gold()
                    {
                        Assert.Equal(2, Stay.Price(2));
                    }

                    [Fact]
                    public void Seven_nights_cost_6_gold()
                    {
                        Assert.Equal(6, Stay.Price(7));
                    }
                }
                """,
                "What does the report say?",
                ["Passed, Passed, then Failed", "Passed for all three", "Failed for all three", "Passed, Failed, then Failed"],
                0,
                "Price charges every night, which is right for 1 and 2 nights. The seventh night isn't free yet, so the third test is the one telling you what to write next."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.5.6.e1",
                Tier = ExerciseTier.Core,
                Title = "The first test, first",
                Prompt = """
                    Start from an empty file with the test, not the code. Write `using Xunit;` and a test class `StayTests` with one fact, `One_night_costs_1_gold`, that checks `Stay.Price(1)` is 1. Run the tests and read the error. Then write just enough code to pass: a static class `Stay` whose `Price(int nights)` gives back the number of nights.

                    ```text
                    Passed: StayTests.One_night_costs_1_gold
                    ```
                    """,
                ExpectedOutput = "Passed: StayTests.One_night_costs_1_gold",
                MustContain = ["public class StayTests", "Stay.Price(1)", "static class Stay"],
                Hint = "Before the code exists, the error is CS0103: The name 'Stay' does not exist in the current context. Price can be one line: => nights;.",
                Solution = """
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights) => nights;
                    }

                    public class StayTests
                    {
                        [Fact]
                        public void One_night_costs_1_gold()
                        {
                            Assert.Equal(1, Stay.Price(1));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The seventh night is free",
                Prompt = """
                    Next on the test list: seven nights cost 6 gold. Add the fact `Seven_nights_cost_6_gold` under the first, and run it: it should fail with Expected: 6 and Actual: 7. Then change Price so every seventh night is free, and run both:

                    ```text
                    Passed: StayTests.One_night_costs_1_gold
                    Passed: StayTests.Seven_nights_cost_6_gold
                    ```
                    """,
                StarterCode = """
                    // Test list:
                    // - One night costs 1 gold. (done)
                    // - Seven nights cost 6 gold.
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights) => nights;
                    }

                    public class StayTests
                    {
                        [Fact]
                        public void One_night_costs_1_gold()
                        {
                            Assert.Equal(1, Stay.Price(1));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: StayTests.One_night_costs_1_gold
                    Passed: StayTests.Seven_nights_cost_6_gold
                    """,
                MustContain = ["Stay.Price(7)", "nights / 7"],
                Hint = "Dividing two ints drops the remainder, so nights / 7 is the number of free nights.",
                Solution = """
                    // Test list:
                    // - One night costs 1 gold. (done)
                    // - Seven nights cost 6 gold. (done)
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights) => nights - nights / 7;
                    }

                    public class StayTests
                    {
                        [Fact]
                        public void One_night_costs_1_gold()
                        {
                            Assert.Equal(1, Stay.Price(1));
                        }

                        [Fact]
                        public void Seven_nights_cost_6_gold()
                        {
                            Assert.Equal(6, Stay.Price(7));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.6.e3",
                Tier = ExerciseTier.Core,
                Title = "The tests came first",
                Prompt = """
                    Someone wrote the tests for a lantern first, and there's no Lantern yet, so the file doesn't build. Write the Lantern they describe, making the tests pass one at a time: just enough for the first, run, then the next. A lantern is made with an amount of oil; Light uses 1 oil and lights it, but a lantern with no oil won't light, and Light gives back whether it lit.

                    ```text
                    Passed: LanternTests.A_new_lantern_is_unlit
                    Passed: LanternTests.Lighting_it_uses_1_oil
                    Passed: LanternTests.A_lantern_with_no_oil_wont_light
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    public class LanternTests
                    {
                        [Fact]
                        public void A_new_lantern_is_unlit()
                        {
                            Lantern lantern = new Lantern(3);

                            Assert.False(lantern.IsLit);
                        }

                        [Fact]
                        public void Lighting_it_uses_1_oil()
                        {
                            Lantern lantern = new Lantern(3);

                            lantern.Light();

                            Assert.True(lantern.IsLit);
                            Assert.Equal(2, lantern.Oil);
                        }

                        [Fact]
                        public void A_lantern_with_no_oil_wont_light()
                        {
                            Lantern lantern = new Lantern(0);

                            bool lit = lantern.Light();

                            Assert.False(lit);
                            Assert.False(lantern.IsLit);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: LanternTests.A_new_lantern_is_unlit
                    Passed: LanternTests.Lighting_it_uses_1_oil
                    Passed: LanternTests.A_lantern_with_no_oil_wont_light
                    """,
                MustContain = ["class Lantern(int oil)", "public bool Light()"],
                Hint = "The tests ask for a primary constructor taking the oil, properties Oil and IsLit that only the lantern can change, and a Light that gives back a bool. With no oil, Light returns false before changing anything.",
                Solution = """
                    using Xunit;

                    class Lantern(int oil)
                    {
                        public int Oil { get; private set; } = oil;
                        public bool IsLit { get; private set; }

                        public bool Light()
                        {
                            if (Oil == 0)
                            {
                                return false;
                            }

                            Oil--;
                            IsLit = true;
                            return true;
                        }
                    }

                    public class LanternTests
                    {
                        [Fact]
                        public void A_new_lantern_is_unlit()
                        {
                            Lantern lantern = new Lantern(3);

                            Assert.False(lantern.IsLit);
                        }

                        [Fact]
                        public void Lighting_it_uses_1_oil()
                        {
                            Lantern lantern = new Lantern(3);

                            lantern.Light();

                            Assert.True(lantern.IsLit);
                            Assert.Equal(2, lantern.Oil);
                        }

                        [Fact]
                        public void A_lantern_with_no_oil_wont_light()
                        {
                            Lantern lantern = new Lantern(0);

                            bool lit = lantern.Light();

                            Assert.False(lit);
                            Assert.False(lantern.IsLit);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.6.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: a torch, test first",
                Prompt = """
                    Without looking back, write a torch test first, from this test list, one test and then just enough code at a time:

                    - A new torch has 60 minutes left.
                    - Burning takes minutes off.
                    - A torch never burns below 0.

                    The class is `Torch`, with `MinutesLeft` and `Burn(int minutes)`, and the tests are in `TorchTests`. Burn 15 minutes for the second test, and 90 for the third:

                    ```text
                    Passed: TorchTests.A_new_torch_has_60_minutes
                    Passed: TorchTests.Burning_takes_minutes_off
                    Passed: TorchTests.A_torch_never_burns_below_0
                    ```
                    """,
                ExpectedOutput = """
                    Passed: TorchTests.A_new_torch_has_60_minutes
                    Passed: TorchTests.Burning_takes_minutes_off
                    Passed: TorchTests.A_torch_never_burns_below_0
                    """,
                MustContain = ["class Torch", "public class TorchTests", "Burn(90)"],
                Hint = "MinutesLeft starts at 60 and has a private set. Burn takes the minutes off, and Math.Max keeps it from going below 0, the code the third test asks for.",
                Solution = """
                    using Xunit;

                    class Torch
                    {
                        public int MinutesLeft { get; private set; } = 60;

                        public void Burn(int minutes) => MinutesLeft = Math.Max(0, MinutesLeft - minutes);
                    }

                    public class TorchTests
                    {
                        [Fact]
                        public void A_new_torch_has_60_minutes()
                        {
                            Torch torch = new Torch();

                            Assert.Equal(60, torch.MinutesLeft);
                        }

                        [Fact]
                        public void Burning_takes_minutes_off()
                        {
                            Torch torch = new Torch();

                            torch.Burn(15);

                            Assert.Equal(45, torch.MinutesLeft);
                        }

                        [Fact]
                        public void A_torch_never_burns_below_0()
                        {
                            Torch torch = new Torch();

                            torch.Burn(90);

                            Assert.Equal(0, torch.MinutesLeft);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The shop's stock, a test at a time",
                Prompt = """
                    Build a shop's stock of one item test first, from this list, in order:

                    - A new stock holds the count it was made with.
                    - Selling one takes 1 away and gives back true.
                    - Selling when none are left is refused: false, and the count stays 0.
                    - Restocking adds to the count.

                    The class is `Stock`, with a primary constructor taking `int count`, a `Count`, `bool Sell()` and `void Restock(int amount)`. Use a stock of 3 for the first two tests, 0 for the third, and 1 restocked with 4 for the last:

                    ```text
                    Passed: StockTests.A_new_stock_holds_its_count
                    Passed: StockTests.Selling_one_takes_1_away
                    Passed: StockTests.Selling_when_none_are_left_is_refused
                    Passed: StockTests.Restocking_adds_to_the_count
                    ```
                    """,
                ExpectedOutput = """
                    Passed: StockTests.A_new_stock_holds_its_count
                    Passed: StockTests.Selling_one_takes_1_away
                    Passed: StockTests.Selling_when_none_are_left_is_refused
                    Passed: StockTests.Restocking_adds_to_the_count
                    """,
                MustContain = ["class Stock(int count)", "public bool Sell()", "public void Restock(int amount)"],
                Hint = "Count has a private set and starts at count. Sell gives back false straight away when Count is 0.",
                Solution = """
                    using Xunit;

                    class Stock(int count)
                    {
                        public int Count { get; private set; } = count;

                        public bool Sell()
                        {
                            if (Count == 0)
                            {
                                return false;
                            }

                            Count--;
                            return true;
                        }

                        public void Restock(int amount) => Count += amount;
                    }

                    public class StockTests
                    {
                        [Fact]
                        public void A_new_stock_holds_its_count()
                        {
                            Stock stock = new Stock(3);

                            Assert.Equal(3, stock.Count);
                        }

                        [Fact]
                        public void Selling_one_takes_1_away()
                        {
                            Stock stock = new Stock(3);

                            bool sold = stock.Sell();

                            Assert.True(sold);
                            Assert.Equal(2, stock.Count);
                        }

                        [Fact]
                        public void Selling_when_none_are_left_is_refused()
                        {
                            Stock stock = new Stock(0);

                            bool sold = stock.Sell();

                            Assert.False(sold);
                            Assert.Equal(0, stock.Count);
                        }

                        [Fact]
                        public void Restocking_adds_to_the_count()
                        {
                            Stock stock = new Stock(1);

                            stock.Restock(4);

                            Assert.Equal(5, stock.Count);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The refusal, test first",
                Prompt = """
                    The purse's first three tests pass. The next line on the list is: spending more than you have is refused with an InvalidOperationException, and leaves the gold as it was. Write the test `Spending_more_than_you_have_is_refused` first, spending 40 from 30. Run it, and read the failure: `Actual: nothing was thrown`. Then make Spend refuse:

                    ```text
                    Passed: PurseTests.A_new_purse_holds_its_gold
                    Passed: PurseTests.Earning_adds_gold
                    Passed: PurseTests.Spending_takes_gold_away
                    Passed: PurseTests.Spending_more_than_you_have_is_refused
                    ```
                    """,
                StarterCode = """
                    // Test list:
                    // - A new purse holds its gold. (done)
                    // - Earning adds gold. (done)
                    // - Spending takes gold away. (done)
                    // - Spending more than you have is refused, and leaves the gold as it was.
                    using Xunit;

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Earn(int amount) => Gold += amount;

                        public void Spend(int amount) => Gold -= amount;
                    }

                    public class PurseTests
                    {
                        [Fact]
                        public void A_new_purse_holds_its_gold()
                        {
                            Purse purse = new Purse(30);

                            Assert.Equal(30, purse.Gold);
                        }

                        [Fact]
                        public void Earning_adds_gold()
                        {
                            Purse purse = new Purse(30);

                            purse.Earn(5);

                            Assert.Equal(35, purse.Gold);
                        }

                        [Fact]
                        public void Spending_takes_gold_away()
                        {
                            Purse purse = new Purse(30);

                            purse.Spend(10);

                            Assert.Equal(20, purse.Gold);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: PurseTests.A_new_purse_holds_its_gold
                    Passed: PurseTests.Earning_adds_gold
                    Passed: PurseTests.Spending_takes_gold_away
                    Passed: PurseTests.Spending_more_than_you_have_is_refused
                    """,
                MustContain = ["Assert.Throws<InvalidOperationException>(() => purse.Spend(40))", "throw new InvalidOperationException("],
                Hint = "After the Throws, a second assert checks the gold is still 30. In Spend, the check comes before the gold changes, so a refusal changes nothing.",
                Solution = """
                    // Test list:
                    // - A new purse holds its gold. (done)
                    // - Earning adds gold. (done)
                    // - Spending takes gold away. (done)
                    // - Spending more than you have is refused, and leaves the gold as it was. (done)
                    using Xunit;

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Earn(int amount) => Gold += amount;

                        public void Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                throw new InvalidOperationException($"You need {amount} gold, but have {Gold}.");
                            }

                            Gold -= amount;
                        }
                    }

                    public class PurseTests
                    {
                        [Fact]
                        public void A_new_purse_holds_its_gold()
                        {
                            Purse purse = new Purse(30);

                            Assert.Equal(30, purse.Gold);
                        }

                        [Fact]
                        public void Earning_adds_gold()
                        {
                            Purse purse = new Purse(30);

                            purse.Earn(5);

                            Assert.Equal(35, purse.Gold);
                        }

                        [Fact]
                        public void Spending_takes_gold_away()
                        {
                            Purse purse = new Purse(30);

                            purse.Spend(10);

                            Assert.Equal(20, purse.Gold);
                        }

                        [Fact]
                        public void Spending_more_than_you_have_is_refused()
                        {
                            Purse purse = new Purse(30);

                            Assert.Throws<InvalidOperationException>(() => purse.Spend(40));
                            Assert.Equal(30, purse.Gold);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A mock before the real thing",
                Prompt = """
                    The tavern charges 2 gold for a meal, but a guest with a room at the inn eats free. There's no ledger yet: test first, with an interface and a mock. Write `ILedger` with `void Charge(string guest, int gold);` and the mock `RecordingLedger`, then the tests in `TavernTests`, then a class `Tavern` handed an ILedger, with `Serve(string guest, bool hasRoom)`:

                    - `A_meal_costs_2_gold`: Bram, with no room, is charged once: `Charge(Bram, 2)`.
                    - `A_guest_with_a_room_eats_free`: Ayla, with a room, isn't charged.

                    ```text
                    Passed: TavernTests.A_meal_costs_2_gold
                    Passed: TavernTests.A_guest_with_a_room_eats_free
                    ```
                    """,
                ExpectedOutput = """
                    Passed: TavernTests.A_meal_costs_2_gold
                    Passed: TavernTests.A_guest_with_a_room_eats_free
                    """,
                MustContain = ["class RecordingLedger : ILedger", "ILedger ledger", "Serve(string guest, bool hasRoom)", "Assert.Empty("],
                Hint = "After the first test, Serve can charge every time. The second test fails with the charge it shouldn't have made, and an if on hasRoom makes it pass.",
                Solution = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class Tavern(ILedger ledger)
                    {
                        public void Serve(string guest, bool hasRoom)
                        {
                            if (!hasRoom)
                            {
                                ledger.Charge(guest, 2);
                            }
                        }
                    }

                    public class TavernTests
                    {
                        [Fact]
                        public void A_meal_costs_2_gold()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Tavern tavern = new Tavern(ledger);

                            tavern.Serve("Bram", false);

                            string call = Assert.Single(ledger.Calls);
                            Assert.Equal("Charge(Bram, 2)", call);
                        }

                        [Fact]
                        public void A_guest_with_a_room_eats_free()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Tavern tavern = new Tavern(ledger);

                            tavern.Serve("Ayla", true);

                            Assert.Empty(ledger.Calls);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "XP to reach a level",
                Prompt = """
                    In Emberfall, reaching level 2 takes 165 XP, and each level after that takes a tenth more than the one before, rounded down. Build it test first, from this list:

                    - Level 2 takes 165 XP.
                    - Each level takes a tenth more than the last: level 3 takes 181, and level 4 takes 199.
                    - Asking about level 1 or below is refused, with an ArgumentOutOfRangeException.

                    The rule is `Xp.ToReach(int level)` in a static class `Xp`. Write the first two lines of the list as one theory, `The_xp_to_reach_a_level_grows_by_a_tenth(int level, int expected)`, adding a row at a time, then a fact, `Level_1_is_refused`:

                    ```text
                    Passed: XpTests.The_xp_to_reach_a_level_grows_by_a_tenth(2, 165)
                    Passed: XpTests.The_xp_to_reach_a_level_grows_by_a_tenth(3, 181)
                    Passed: XpTests.The_xp_to_reach_a_level_grows_by_a_tenth(4, 199)
                    Passed: XpTests.Level_1_is_refused
                    ```
                    """,
                ExpectedOutput = """
                    Passed: XpTests.The_xp_to_reach_a_level_grows_by_a_tenth(2, 165)
                    Passed: XpTests.The_xp_to_reach_a_level_grows_by_a_tenth(3, 181)
                    Passed: XpTests.The_xp_to_reach_a_level_grows_by_a_tenth(4, 199)
                    Passed: XpTests.Level_1_is_refused
                    """,
                MustContain = ["public static int ToReach(int level)", "[Theory]", "Assert.Throws<ArgumentOutOfRangeException>"],
                Hint = "Start from 165 and go round a loop once for each level after 2, multiplying by 11 and then dividing by 10, so the int division rounds down. ArgumentOutOfRangeException.ThrowIfLessThan(level, 2) refuses level 1.",
                Solution = """
                    using Xunit;

                    static class Xp
                    {
                        public static int ToReach(int level)
                        {
                            ArgumentOutOfRangeException.ThrowIfLessThan(level, 2);
                            int xp = 165;
                            for (int next = 3; next <= level; next++)
                            {
                                xp = xp * 11 / 10;
                            }

                            return xp;
                        }
                    }

                    public class XpTests
                    {
                        [Theory]
                        [InlineData(2, 165)]
                        [InlineData(3, 181)]
                        [InlineData(4, 199)]
                        public void The_xp_to_reach_a_level_grows_by_a_tenth(int level, int expected)
                        {
                            Assert.Equal(expected, Xp.ToReach(level));
                        }

                        [Fact]
                        public void Level_1_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Xp.ToReach(1));
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.5.6.d1",
                Prompt = """
                    The new test was written first, and should fail with Expected: 6 and Actual: 7. Instead the file doesn't build: **CS0117**, 'Stay' does not contain a definition for 'Prise'. That's a failure for the wrong reason. Fix the test, watch it fail for the right one, then make it pass:

                    ```text
                    Passed: StayTests.One_night_costs_1_gold
                    Passed: StayTests.Seven_nights_cost_6_gold
                    ```
                    """,
                BrokenCode = """
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights) => nights;
                    }

                    public class StayTests
                    {
                        [Fact]
                        public void One_night_costs_1_gold()
                        {
                            Assert.Equal(1, Stay.Price(1));
                        }

                        [Fact]
                        public void Seven_nights_cost_6_gold()
                        {
                            Assert.Equal(6, Stay.Prise(7));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: StayTests.One_night_costs_1_gold
                    Passed: StayTests.Seven_nights_cost_6_gold
                    """,
                Hint = "Spell Price the way the class does. Once it builds, the failure says 7 where 6 was expected: every seventh night should be free.",
                Solution = """
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights) => nights - nights / 7;
                    }

                    public class StayTests
                    {
                        [Fact]
                        public void One_night_costs_1_gold()
                        {
                            Assert.Equal(1, Stay.Price(1));
                        }

                        [Fact]
                        public void Seven_nights_cost_6_gold()
                        {
                            Assert.Equal(6, Stay.Price(7));
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is test-driven development?",
                null,
                ["Writing a failing test first, then just enough code to pass it, in small steps", "Writing all the code, then all the tests", "Letting a tool write the tests", "Testing by playing the game"],
                0,
                "One test, one small piece of code, and round again."),
            new QuizQuestion(
                "Why watch each new test fail before writing the code?",
                null,
                ["It proves the test can fail, so it can catch the bug it's for", "Failing tests run faster", "The compiler needs a failure first", "It isn't needed: a passing test is fine"],
                0,
                "A test you've never seen fail might pass whatever the code does."),
            new QuizQuestion(
                "Your first test doesn't build, because the class it uses doesn't exist yet. What does TDD say?",
                null,
                ["That counts as failing: the error tells you what to write next", "Delete the test until the class is written", "Write the whole class before running anything", "Turn the error into a warning"],
                0,
                "The test chooses the class's name, its methods and their parameters, from the side of the code that will use them."),
            new QuizQuestion(
                "How much code do you write after a failing test?",
                null,
                ["Just enough to make it pass", "Everything on the test list", "As much as you can think of", "None: the test writes it"],
                0,
                "Anything more is code no test asked for, and no test checks."),
            new QuizQuestion(
                "What goes on a test list?",
                null,
                ["The behaviours you mean to test, one short line each, crossed off as their tests pass", "Every test's code", "The test runner's report", "The names of the classes"],
                0,
                "It keeps you to one step at a time, and catches new ideas without letting them into the code early."),
        ],
        RecapCards =
        [
            new RecapCard("4.5.6.c1", "What are TDD's steps?", "Write one failing test, watch it fail for the reason you expect, write just enough code to pass it, run every test, then pick the next behaviour."),
            new RecapCard("4.5.6.c2", "Does a test that doesn't build count as failing?", "Yes. In TDD it's the usual first failure, and the error says what to write: the class, the method and its parameters."),
            new RecapCard("4.5.6.c3", "Why does TDD lead to testable code?", "A test uses the code before it exists, so the code is written to be called by a test, with its dependencies handed in from the start."),
        ],
    };

    private static LessonContent RedGreenRefactor() => new()
    {
        LessonId = "4.5.7",
        Concept = """
            Lesson 4.5.6 had two steps: a failing test, then code that passes it. There's a third, and it's the one that keeps the code worth working with.

            **Red, green, refactor** is TDD's loop: a failing test (red), the simplest code that passes it (green), then tidying the code while the tests still pass. The colours come from test runners, most of which show a failure in red and a pass in green. Sharpen shows a cross and a tick.

            - **Red.** Write one test, and watch it fail.
            - **Green.** Make it pass the quickest way you can, even a plain or clumsy way. Even a fixed answer: if the only test says nobody starts with any reputation, `=> "Neutral"` passes it.
            - **Refactor.** With every test green, tidy up (lesson 1.19.4): better names, no repeated code, a constant for a number that needs explaining. Run the tests after each small change. They must stay green, because refactoring never changes what the code does.

            **Why you'd want it.** Making code work and making it clean are two different jobs, and doing both at once is how mistakes creep in. Green gets the code working, fast. Refactor makes it clean, with the tests checking every change you make.

            Think of a stonemason building a wall. She sets each stone so it holds, then points the joints so they're neat, checking with her level after every stroke. She never sets the next stone on one that wobbles.

            **Why a fixed answer is fine.** It won't survive the next test. A second example that `=> "Neutral"` can't pass forces the real rule. Pinning a rule down with two or more examples, so the only code that passes them all is the general rule, is called **triangulation**.

            **The loop, with reputation.** Under 1000 is Neutral, from 1000 is Friendly, and from 3000 is Honoured.

            1. Red: a test that `Reputation.Rank(0)` is `"Neutral"`. It doesn't build.
            2. Green: `public static string Rank(int reputation) => "Neutral";`
            3. Refactor: there's nothing to tidy yet.
            4. Red: a test that `Reputation.Rank(1000)` is `"Friendly"`. It fails: Expected "Friendly", Actual "Neutral".
            5. Green: `reputation >= 1000 ? "Friendly" : "Neutral"`.
            6. Red, then green: Honoured at 3000, with a second ?: inside the first.
            7. Refactor: one ?: inside another is hard to read. A switch expression with relational patterns (lesson 1.12.3) says the same thing plainly, and every test stays green.

            ```
            static class Reputation
            {
                public static string Rank(int reputation) => reputation switch
                {
                    >= 3000 => "Honoured",
                    >= 1000 => "Friendly",
                    _ => "Neutral",
                };
            }
            ```

            **Refactor the tests too.** Three facts that differ only in their numbers become one theory (lesson 4.4.6). Test code is read as often as the game's code, and deserves the same care.

            **The rules:**

            1. Red: one failing test, failing for the reason you expect.
            2. Green: the quickest code that passes, even a fixed answer.
            3. Refactor: tidy the code and the tests in small steps, running the tests after each one.
            4. Never change what the code does while refactoring, and never refactor while a test is red.
            5. Then the next red.

            **Common mistakes:**

            - Skipping refactor. Each green step is a little rougher than the last, and in a month nobody wants to touch the code.
            - Refactoring while red: two changes at once, and no way to tell which one broke what.
            - Slipping new behaviour into a refactor. If no test asked for it, it waits for a red test of its own.
            - Leaving a fixed answer in place because no second test came along.
            - Arms in the wrong order when refactoring to a switch expression. With `>= 1000` above `>= 3000`, nothing could reach the Honoured arm, and the compiler stops with **CS8510**.
            """,
        UnderTheHood = """
            **Why refactor is safe here.** Refactoring without tests is a gamble: you tidy, and hope nothing changed. With every behaviour pinned down by a test, a change that alters what the code does turns a test red within seconds, while the change is still fresh in your mind. That's why code built this way stays easy to change for years.

            **Fake it, then make it.** Kent Beck's name for the fixed-answer step is "fake it till you make it". It looks silly, but it does two jobs: it proves the test can pass, so the test itself is right, and it keeps each step tiny. When the answer is obvious, it's fine to write the real code straight away. Beck calls that the obvious implementation, and drops back to faking when a step goes wrong.

            **Refactor the tests too, but carefully.** A test changed in the same step as the code it tests proves nothing. Change one side at a time, and run everything in between.
            """,
        Words =
        [
            new GlossaryWord("triangulation", "Pinning a rule down with two or more example tests, so that the only code that passes them all is the general rule, not a fixed answer."),
        ],
        Examples =
        [
            new WorkedExample(
                "A fixed answer, and the test that breaks it",
                """
                using Xunit;

                static class Reputation
                {
                    public static string Rank(int reputation) => "Neutral";
                }

                public class ReputationTests
                {
                    [Fact]
                    public void Zero_reputation_is_Neutral()
                    {
                        Assert.Equal("Neutral", Reputation.Rank(0));
                    }

                    [Fact]
                    public void A_thousand_is_Friendly()
                    {
                        Assert.Equal("Friendly", Reputation.Rank(1000));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: ReputationTests.Zero_reputation_is_Neutral
                Failed: ReputationTests.A_thousand_is_Friendly
                    Assert.Equal() failed
                    Expected: "Friendly"
                    Actual:   "Neutral"
                ```

                The fixed answer was the green step for the first test, and it's right for it. The second test is triangulation: an example the fixed answer can't pass, so the code has to look at the reputation.

                This is red. The next step isn't to tidy anything, but to make it green.

                **Try this:** change Rank to `=> reputation >= 1000 ? "Friendly" : "Neutral";`. Both pass, and the loop moves on to refactor.
                """),
            new WorkedExample(
                "After the refactor",
                """
                using Xunit;

                static class Reputation
                {
                    public static string Rank(int reputation) => reputation switch
                    {
                        >= 3000 => "Honoured",
                        >= 1000 => "Friendly",
                        _ => "Neutral",
                    };
                }

                public class ReputationTests
                {
                    [Theory]
                    [InlineData(0, "Neutral")]
                    [InlineData(999, "Neutral")]
                    [InlineData(1000, "Friendly")]
                    [InlineData(2999, "Friendly")]
                    [InlineData(3000, "Honoured")]
                    public void Ranks_start_at_1000_and_3000(int reputation, string rank)
                    {
                        Assert.Equal(rank, Reputation.Rank(reputation));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: ReputationTests.Ranks_start_at_1000_and_3000(0, "Neutral")
                Passed: ReputationTests.Ranks_start_at_1000_and_3000(999, "Neutral")
                Passed: ReputationTests.Ranks_start_at_1000_and_3000(1000, "Friendly")
                Passed: ReputationTests.Ranks_start_at_1000_and_3000(2999, "Friendly")
                Passed: ReputationTests.Ranks_start_at_1000_and_3000(3000, "Honoured")
                ```

                Both sides were refactored, one at a time. The code went from one ?: inside another to a switch expression whose arms read like the rule. The tests went from separate facts to one theory, with rows on both sides of each edge. Every test passed after each change, so nothing the code does has changed.

                **Try this:** add a row for 5000 and Honoured. It passes at once: the rule already covers it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Xunit;

                public class StayTests
                {
                    [Fact]
                    public void One_night_costs_1_gold()
                    {
                        Assert.Equal(1, Stay.Price(1));
                    }
                }
                """,
                "This is the only test so far. Which is the simplest green step?",
                ["public static int Price(int nights) => 1;", "public static int Price(int nights) => nights - nights / 7;", "A loop that adds 1 gold for each night", "Writing the next three tests before any code"],
                0,
                "A fixed answer passes the only test there is. The next test, for more than one night, will force the real rule."),
            new PredictQuestion(
                """
                using Xunit;

                static class Reputation
                {
                    public static string Rank(int reputation) => reputation switch
                    {
                        >= 3000 => "Honoured",
                        > 1000 => "Friendly",
                        _ => "Neutral",
                    };
                }

                public class ReputationTests
                {
                    [Theory]
                    [InlineData(999, "Neutral")]
                    [InlineData(1000, "Friendly")]
                    [InlineData(3000, "Honoured")]
                    public void Ranks_start_at_1000_and_3000(int reputation, string rank)
                    {
                        Assert.Equal(rank, Reputation.Rank(reputation));
                    }
                }
                """,
                "This refactor was meant to change nothing. What does the report say?",
                ["Only the row for 1000 fails", "Every row passes", "Only the row for 3000 fails", "It doesn't build: CS8510"],
                0,
                "`> 1000` leaves out 1000 itself, so 1000 falls through to Neutral. The test caught a refactor that changed what the code does, in one run."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.5.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Green, the simplest way",
                Prompt = """
                    Red: write `ReputationTests` with one fact, `Zero_reputation_is_Neutral`, checking that `Reputation.Rank(0)` is `"Neutral"`, and run it. Green: write a static class `Reputation` whose `Rank(int reputation)` gives back the fixed answer `"Neutral"`, and nothing more:

                    ```text
                    Passed: ReputationTests.Zero_reputation_is_Neutral
                    ```
                    """,
                ExpectedOutput = "Passed: ReputationTests.Zero_reputation_is_Neutral",
                MustContain = ["public static string Rank(int reputation) => \"Neutral\";", "Reputation.Rank(0)"],
                Hint = "The green step is one line: Rank gives back \"Neutral\" whatever it's handed. The next test will change that.",
                Solution = """
                    using Xunit;

                    static class Reputation
                    {
                        public static string Rank(int reputation) => "Neutral";
                    }

                    public class ReputationTests
                    {
                        [Fact]
                        public void Zero_reputation_is_Neutral()
                        {
                            Assert.Equal("Neutral", Reputation.Rank(0));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The test that breaks the fixed answer",
                Prompt = """
                    Red: add the fact `A_thousand_is_Friendly`, checking that `Reputation.Rank(1000)` is `"Friendly"`, and run it: Expected "Friendly", Actual "Neutral". Green: change Rank, with a ?:, so a reputation of 1000 or more is Friendly:

                    ```text
                    Passed: ReputationTests.Zero_reputation_is_Neutral
                    Passed: ReputationTests.A_thousand_is_Friendly
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Reputation
                    {
                        public static string Rank(int reputation) => "Neutral";
                    }

                    public class ReputationTests
                    {
                        [Fact]
                        public void Zero_reputation_is_Neutral()
                        {
                            Assert.Equal("Neutral", Reputation.Rank(0));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: ReputationTests.Zero_reputation_is_Neutral
                    Passed: ReputationTests.A_thousand_is_Friendly
                    """,
                MustContain = ["Reputation.Rank(1000)", "reputation >= 1000"],
                Hint = "reputation >= 1000 ? \"Friendly\" : \"Neutral\" passes both tests.",
                Solution = """
                    using Xunit;

                    static class Reputation
                    {
                        public static string Rank(int reputation) => reputation >= 1000 ? "Friendly" : "Neutral";
                    }

                    public class ReputationTests
                    {
                        [Fact]
                        public void Zero_reputation_is_Neutral()
                        {
                            Assert.Equal("Neutral", Reputation.Rank(0));
                        }

                        [Fact]
                        public void A_thousand_is_Friendly()
                        {
                            Assert.Equal("Friendly", Reputation.Rank(1000));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Refactor while green",
                Prompt = """
                    Every test passes, but Rank is one ?: inside another. Refactor it into a switch expression with relational patterns, without changing what it does. Run the tests after the change: they must all still pass.

                    ```text
                    Passed: ReputationTests.Ranks_start_at_1000_and_3000(999, "Neutral")
                    Passed: ReputationTests.Ranks_start_at_1000_and_3000(1000, "Friendly")
                    Passed: ReputationTests.Ranks_start_at_1000_and_3000(2999, "Friendly")
                    Passed: ReputationTests.Ranks_start_at_1000_and_3000(3000, "Honoured")
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    static class Reputation
                    {
                        public static string Rank(int reputation) => reputation >= 3000 ? "Honoured" : reputation >= 1000 ? "Friendly" : "Neutral";
                    }

                    public class ReputationTests
                    {
                        [Theory]
                        [InlineData(999, "Neutral")]
                        [InlineData(1000, "Friendly")]
                        [InlineData(2999, "Friendly")]
                        [InlineData(3000, "Honoured")]
                        public void Ranks_start_at_1000_and_3000(int reputation, string rank)
                        {
                            Assert.Equal(rank, Reputation.Rank(reputation));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: ReputationTests.Ranks_start_at_1000_and_3000(999, "Neutral")
                    Passed: ReputationTests.Ranks_start_at_1000_and_3000(1000, "Friendly")
                    Passed: ReputationTests.Ranks_start_at_1000_and_3000(2999, "Friendly")
                    Passed: ReputationTests.Ranks_start_at_1000_and_3000(3000, "Honoured")
                    """,
                MustContain = ["reputation switch", ">= 3000 =>", ">= 1000 =>"],
                MustNotContain = [" ? "],
                Hint = "The arms go from the highest rank down, because the first arm that matches wins: >= 3000 first, then >= 1000, then _.",
                Solution = """
                    using Xunit;

                    static class Reputation
                    {
                        public static string Rank(int reputation) => reputation switch
                        {
                            >= 3000 => "Honoured",
                            >= 1000 => "Friendly",
                            _ => "Neutral",
                        };
                    }

                    public class ReputationTests
                    {
                        [Theory]
                        [InlineData(999, "Neutral")]
                        [InlineData(1000, "Friendly")]
                        [InlineData(2999, "Friendly")]
                        [InlineData(3000, "Honoured")]
                        public void Ranks_start_at_1000_and_3000(int reputation, string rank)
                        {
                            Assert.Equal(rank, Reputation.Rank(reputation));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.7.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: hunger, round the loop",
                Prompt = """
                    Without looking back, write a static class `Hunger` with `State(int hoursSinceMeal)`, going round red, green, refactor one row at a time: up to 4 hours is `fed`, 5 to 9 is `peckish`, and 10 or more is `starving`. End with a switch expression and one theory in `HungerTests`, `Hunger_grows_with_the_hours(int hours, string state)`, with rows for 4, 5, 9 and 10:

                    ```text
                    Passed: HungerTests.Hunger_grows_with_the_hours(4, "fed")
                    Passed: HungerTests.Hunger_grows_with_the_hours(5, "peckish")
                    Passed: HungerTests.Hunger_grows_with_the_hours(9, "peckish")
                    Passed: HungerTests.Hunger_grows_with_the_hours(10, "starving")
                    ```
                    """,
                ExpectedOutput = """
                    Passed: HungerTests.Hunger_grows_with_the_hours(4, "fed")
                    Passed: HungerTests.Hunger_grows_with_the_hours(5, "peckish")
                    Passed: HungerTests.Hunger_grows_with_the_hours(9, "peckish")
                    Passed: HungerTests.Hunger_grows_with_the_hours(10, "starving")
                    """,
                MustContain = ["hoursSinceMeal switch", "[Theory]"],
                Hint = "The first row's green step can be a fixed \"fed\". By the last row, the arms run >= 10, then >= 5, then _.",
                Solution = """
                    using Xunit;

                    static class Hunger
                    {
                        public static string State(int hoursSinceMeal) => hoursSinceMeal switch
                        {
                            >= 10 => "starving",
                            >= 5 => "peckish",
                            _ => "fed",
                        };
                    }

                    public class HungerTests
                    {
                        [Theory]
                        [InlineData(4, "fed")]
                        [InlineData(5, "peckish")]
                        [InlineData(9, "peckish")]
                        [InlineData(10, "starving")]
                        public void Hunger_grows_with_the_hours(int hours, string state)
                        {
                            Assert.Equal(state, Hunger.State(hours));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Refactor the tests",
                Prompt = """
                    The code is fine, but the tests repeat themselves: three facts that differ only in their numbers. Refactor them into one theory, `Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)`, with the same three cases in the same order, and no facts left:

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
                        public void No_armour_takes_nothing_off()
                        {
                            Assert.Equal(10, Damage.Hit(10, 0));
                        }

                        [Fact]
                        public void Armour_takes_its_value_off()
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
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    """,
                MustContain = ["[Theory]", "[InlineData(10, 0, 10)]", "Damage.Hit(attack, armour)"],
                MustNotContain = ["[Fact]"],
                Hint = "Each fact becomes one [InlineData] row: the attack, the armour, then the damage it expected.",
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
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Triangulate the loot",
                Prompt = """
                    Gold from a fight is shared equally, rounded down, and a party of no one is refused. Build `Loot.Share(int gold, int party)` in a static class, round the loop one row at a time: the first row's green step can be a fixed 5, and the second row forces the real rule. Then a fact `An_empty_party_is_refused`, with ArgumentOutOfRangeException:

                    ```text
                    Passed: LootTests.Gold_is_shared_equally_rounded_down(10, 2, 5)
                    Passed: LootTests.Gold_is_shared_equally_rounded_down(9, 3, 3)
                    Passed: LootTests.Gold_is_shared_equally_rounded_down(10, 3, 3)
                    Passed: LootTests.An_empty_party_is_refused
                    ```
                    """,
                ExpectedOutput = """
                    Passed: LootTests.Gold_is_shared_equally_rounded_down(10, 2, 5)
                    Passed: LootTests.Gold_is_shared_equally_rounded_down(9, 3, 3)
                    Passed: LootTests.Gold_is_shared_equally_rounded_down(10, 3, 3)
                    Passed: LootTests.An_empty_party_is_refused
                    """,
                MustContain = ["public static int Share(int gold, int party)", "[Theory]", "Assert.Throws<ArgumentOutOfRangeException>"],
                Hint = "Dividing two ints already rounds down. ArgumentOutOfRangeException.ThrowIfNegativeOrZero(party) refuses an empty party, before the division could throw DivideByZeroException.",
                Solution = """
                    using Xunit;

                    static class Loot
                    {
                        public static int Share(int gold, int party)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(party);
                            return gold / party;
                        }
                    }

                    public class LootTests
                    {
                        [Theory]
                        [InlineData(10, 2, 5)]
                        [InlineData(9, 3, 3)]
                        [InlineData(10, 3, 3)]
                        public void Gold_is_shared_equally_rounded_down(int gold, int party, int share)
                        {
                            Assert.Equal(share, Loot.Share(gold, party));
                        }

                        [Fact]
                        public void An_empty_party_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Loot.Share(10, 0));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two copies of one rule",
                Prompt = """
                    The tests are green, but Rest and DrinkPotion each carry their own copy of the healing rule. Refactor: write `private void Heal(int amount)`, which heals but never above MaxHealth, and have both methods use it. Change nothing else, and run the tests after each change:

                    ```text
                    Passed: HeroTests.Resting_heals_30
                    Passed: HeroTests.Resting_stops_at_the_most
                    Passed: HeroTests.A_potion_heals_a_quarter
                    Passed: HeroTests.A_potion_stops_at_the_most
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Rest()
                        {
                            int healed = Health + 30;
                            if (healed > MaxHealth)
                            {
                                healed = MaxHealth;
                            }

                            Health = healed;
                        }

                        public void DrinkPotion()
                        {
                            int healed = Health + MaxHealth / 4;
                            if (healed > MaxHealth)
                            {
                                healed = MaxHealth;
                            }

                            Health = healed;
                        }
                    }

                    public class HeroTests
                    {
                        private readonly Hero _hero = new Hero(100);

                        [Fact]
                        public void Resting_heals_30()
                        {
                            _hero.TakeHit(50);

                            _hero.Rest();

                            Assert.Equal(80, _hero.Health);
                        }

                        [Fact]
                        public void Resting_stops_at_the_most()
                        {
                            _hero.TakeHit(10);

                            _hero.Rest();

                            Assert.Equal(100, _hero.Health);
                        }

                        [Fact]
                        public void A_potion_heals_a_quarter()
                        {
                            _hero.TakeHit(50);

                            _hero.DrinkPotion();

                            Assert.Equal(75, _hero.Health);
                        }

                        [Fact]
                        public void A_potion_stops_at_the_most()
                        {
                            _hero.TakeHit(10);

                            _hero.DrinkPotion();

                            Assert.Equal(100, _hero.Health);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: HeroTests.Resting_heals_30
                    Passed: HeroTests.Resting_stops_at_the_most
                    Passed: HeroTests.A_potion_heals_a_quarter
                    Passed: HeroTests.A_potion_stops_at_the_most
                    """,
                MustContain = ["private void Heal(int amount)", "Heal(30)", "Heal(MaxHealth / 4)"],
                MustNotContain = ["healed"],
                Hint = "Heal is one line with Math.Min(MaxHealth, Health + amount). Then Rest and DrinkPotion each shrink to one call.",
                Solution = """
                    using Xunit;

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Rest() => Heal(30);

                        public void DrinkPotion() => Heal(MaxHealth / 4);

                        private void Heal(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                    }

                    public class HeroTests
                    {
                        private readonly Hero _hero = new Hero(100);

                        [Fact]
                        public void Resting_heals_30()
                        {
                            _hero.TakeHit(50);

                            _hero.Rest();

                            Assert.Equal(80, _hero.Health);
                        }

                        [Fact]
                        public void Resting_stops_at_the_most()
                        {
                            _hero.TakeHit(10);

                            _hero.Rest();

                            Assert.Equal(100, _hero.Health);
                        }

                        [Fact]
                        public void A_potion_heals_a_quarter()
                        {
                            _hero.TakeHit(50);

                            _hero.DrinkPotion();

                            Assert.Equal(75, _hero.Health);
                        }

                        [Fact]
                        public void A_potion_stops_at_the_most()
                        {
                            _hero.TakeHit(10);

                            _hero.DrinkPotion();

                            Assert.Equal(100, _hero.Health);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The gold ledger, round the loop",
                Prompt = """
                    Emberfall's balance passes read gold ledgers, so build one with red, green, refactor, one line of this list at a time:

                    - A new ledger has nothing: its summary is `Earned 0, spent 0, balance 0.`
                    - Earning and spending add up: after earning 45 and spending 12, it's `Earned 45, spent 12, balance 33.`
                    - Spending more than the balance is refused with an InvalidOperationException, and the balance stays as it was.
                    - Earning 0 or less is refused with an ArgumentOutOfRangeException.

                    The class is `GoldLedger`, with `Earn(int gold)`, `Spend(int gold)`, `Balance` and `Summary()`, and the tests are in `GoldLedgerTests`. For the refusal, earn 10 and try to spend 11:

                    ```text
                    Passed: GoldLedgerTests.A_new_ledger_has_nothing
                    Passed: GoldLedgerTests.Earning_and_spending_add_up
                    Passed: GoldLedgerTests.Spending_more_than_the_balance_is_refused
                    Passed: GoldLedgerTests.Earning_nothing_is_refused
                    ```
                    """,
                ExpectedOutput = """
                    Passed: GoldLedgerTests.A_new_ledger_has_nothing
                    Passed: GoldLedgerTests.Earning_and_spending_add_up
                    Passed: GoldLedgerTests.Spending_more_than_the_balance_is_refused
                    Passed: GoldLedgerTests.Earning_nothing_is_refused
                    """,
                MustContain = ["class GoldLedger", "public string Summary()", "Assert.Throws<InvalidOperationException>", "Assert.Throws<ArgumentOutOfRangeException>"],
                Hint = "Keep what was earned and what was spent in two fields; Balance is worked out from them. Spend checks the balance before it changes anything.",
                Solution = """
                    using Xunit;

                    class GoldLedger
                    {
                        private int _earned;
                        private int _spent;

                        public int Balance => _earned - _spent;

                        public void Earn(int gold)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(gold);
                            _earned += gold;
                        }

                        public void Spend(int gold)
                        {
                            if (gold > Balance)
                            {
                                throw new InvalidOperationException($"You need {gold} gold, but have {Balance}.");
                            }

                            _spent += gold;
                        }

                        public string Summary() => $"Earned {_earned}, spent {_spent}, balance {Balance}.";
                    }

                    public class GoldLedgerTests
                    {
                        private readonly GoldLedger _ledger = new GoldLedger();

                        [Fact]
                        public void A_new_ledger_has_nothing()
                        {
                            Assert.Equal("Earned 0, spent 0, balance 0.", _ledger.Summary());
                        }

                        [Fact]
                        public void Earning_and_spending_add_up()
                        {
                            _ledger.Earn(45);

                            _ledger.Spend(12);

                            Assert.Equal("Earned 45, spent 12, balance 33.", _ledger.Summary());
                        }

                        [Fact]
                        public void Spending_more_than_the_balance_is_refused()
                        {
                            _ledger.Earn(10);

                            Assert.Throws<InvalidOperationException>(() => _ledger.Spend(11));
                            Assert.Equal(10, _ledger.Balance);
                        }

                        [Fact]
                        public void Earning_nothing_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => _ledger.Earn(0));
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.5.7.d1",
                Prompt = """
                    Encumbrance.Speed was refactored from a chain of ifs into a switch expression, and one row now fails:

                    ```text
                    Failed: EncumbranceTests.Speed_drops_as_the_load_grows(50, "normal")
                        Assert.Equal() failed
                        Expected: "normal"
                        Actual:   "slow"
                    ```

                    The rule hasn't changed: up to 50 is normal, 51 to 80 is slow, and over 80 is crawling. Find what the refactor changed, so every row passes:

                    ```text
                    Passed: EncumbranceTests.Speed_drops_as_the_load_grows(50, "normal")
                    Passed: EncumbranceTests.Speed_drops_as_the_load_grows(51, "slow")
                    Passed: EncumbranceTests.Speed_drops_as_the_load_grows(80, "slow")
                    Passed: EncumbranceTests.Speed_drops_as_the_load_grows(81, "crawling")
                    ```
                    """,
                BrokenCode = """
                    using Xunit;

                    static class Encumbrance
                    {
                        public static string Speed(int weight) => weight switch
                        {
                            > 80 => "crawling",
                            >= 50 => "slow",
                            _ => "normal",
                        };
                    }

                    public class EncumbranceTests
                    {
                        [Theory]
                        [InlineData(50, "normal")]
                        [InlineData(51, "slow")]
                        [InlineData(80, "slow")]
                        [InlineData(81, "crawling")]
                        public void Speed_drops_as_the_load_grows(int weight, string speed)
                        {
                            Assert.Equal(speed, Encumbrance.Speed(weight));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: EncumbranceTests.Speed_drops_as_the_load_grows(50, "normal")
                    Passed: EncumbranceTests.Speed_drops_as_the_load_grows(51, "slow")
                    Passed: EncumbranceTests.Speed_drops_as_the_load_grows(80, "slow")
                    Passed: EncumbranceTests.Speed_drops_as_the_load_grows(81, "crawling")
                    """,
                Hint = "Slow starts at 51, so the arm should match weights over 50, not 50 itself.",
                Solution = """
                    using Xunit;

                    static class Encumbrance
                    {
                        public static string Speed(int weight) => weight switch
                        {
                            > 80 => "crawling",
                            > 50 => "slow",
                            _ => "normal",
                        };
                    }

                    public class EncumbranceTests
                    {
                        [Theory]
                        [InlineData(50, "normal")]
                        [InlineData(51, "slow")]
                        [InlineData(80, "slow")]
                        [InlineData(81, "crawling")]
                        public void Speed_drops_as_the_load_grows(int weight, string speed)
                        {
                            Assert.Equal(speed, Encumbrance.Speed(weight));
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What are the three steps of TDD's loop?",
                null,
                ["Red: a failing test. Green: the simplest code that passes. Refactor: tidy while the tests still pass.", "Write, run, ship", "Red: delete the code. Green: rewrite it. Refactor: test it.", "Plan, code, test"],
                0,
                "Then round again, with the next test."),
            new QuizQuestion(
                "In the green step, is a fixed answer such as `=> \"Neutral\"` allowed?",
                null,
                ["Yes: it's the quickest way to pass, and the next test will force the real rule", "No: green must be the finished code", "Only in tests", "Only for numbers"],
                0,
                "Triangulation: a second example that the fixed answer can't pass makes the code look at its input."),
            new QuizQuestion(
                "What's the rule while refactoring?",
                null,
                ["Change how the code is written, never what it does, and run the tests after each small change", "Add the features that are still missing", "Turn off the tests until you're done", "Rewrite everything at once"],
                0,
                "If a test goes red during a refactor, the last change altered the behaviour: undo it, and take a smaller step."),
            new QuizQuestion(
                "A test is red. Should you tidy the code now?",
                null,
                ["No: make it green first, then refactor", "Yes: tidy code is easier to fix", "Only the tests", "Yes, as long as you don't run them"],
                0,
                "Refactoring while red means two changes at once, and no way to tell which one caused a failure."),
            new QuizQuestion(
                "What is triangulation?",
                null,
                ["Pinning a rule down with two or more examples, so only the general rule passes them all", "Testing three classes at once", "Writing three asserts in each test", "Running every test three times"],
                0,
                "One example can be passed by a fixed answer. Two that differ can't."),
        ],
        RecapCards =
        [
            new RecapCard("4.5.7.c1", "What are red, green and refactor?", "Red: write a failing test. Green: the simplest code that passes it. Refactor: tidy the code and tests while every test stays green."),
            new RecapCard("4.5.7.c2", "Why is a fixed answer fine in the green step?", "It passes the only test so far, proves the test can pass, and the next test, an example it can't pass, forces the real rule."),
            new RecapCard("4.5.7.c3", "What must never happen during a refactor?", "A change to what the code does. Run the tests after each small change; if one goes red, undo it."),
        ],
    };

    private static LessonContent TestingPiecesTogether() => new()
    {
        LessonId = "4.5.8",
        Concept = """
            Every test so far has checked one piece on its own, with doubles standing in for the pieces around it. That's what makes unit tests quick, and precise when they fail. But pieces can each be right and still not fit. The desk's tests check that it charges the ledger, and the ledger's tests check that charges add up. If the desk thinks the ledger counts silver and the ledger counts gold, both sets of tests pass, and every guest pays ten times too much.

            An **integration test** is a test of several real pieces working together, rather than of one piece on its own.

            **Why you'd want it.** A mock only checks what you assumed the other piece wanted. An integration test checks the assumption, by using the real piece.

            Think of a clockmaker. She checks each gear on its own: the right number of teeth, perfectly round. Then she puts them in the case and checks that the clock keeps time. Every gear can be perfect, and the clock still runs slow if two of them don't mesh.

            **The smallest program:**

            ```
            using Xunit;

            interface ILedger
            {
                void Charge(string guest, int gold);
            }

            class Ledger : ILedger
            {
                private readonly Dictionary<string, int> _owed = new Dictionary<string, int>();

                public void Charge(string guest, int gold) => _owed[guest] = Owed(guest) + gold;

                public int Owed(string guest) => _owed.TryGetValue(guest, out int gold) ? gold : 0;
            }

            class Desk(ILedger ledger)
            {
                public void Book(string guest, int nights) => ledger.Charge(guest, nights);
            }

            public class InnTests
            {
                [Fact]
                public void Two_bookings_add_up_in_the_ledger()
                {
                    Ledger ledger = new Ledger();
                    Desk desk = new Desk(ledger);
                    desk.Book("Ayla", 2);

                    desk.Book("Ayla", 3);

                    Assert.Equal(5, ledger.Owed("Ayla"));
                }
            }
            ```

            ```text
            Passed: InnTests.Two_bookings_add_up_in_the_ledger
            ```

            **Piece by piece:**

            - Ledger is real: the class the game will use, not a double. It keeps what each guest owes in a Dictionary.
            - Desk is real too, and it's handed the real ledger.
            - The test acts as a player would, with two bookings, then asks the ledger what Ayla owes: 2 and 3 gold make 5.
            - Nothing is faked, because nothing here is outside the program. The clock, dice and the screen would still be doubles, and so would the save files of unit 4.7. On a PC, integration tests often go further, and use real files or a real database.

            **How many.** Most of a project's tests are unit tests, with fewer integration tests above them, and fewest of all that drive the whole program. Drawn as a picture, it's the **test pyramid**. A failing unit test says exactly which piece broke; a failing integration test only says something in the join did. So keep integration tests few, at the places where pieces meet.

            **What to test.** A short story through the pieces, from the outside, the way a player would play it: book a room, pay, rest. Check the story's outcome, and leave the details to each piece's unit tests.

            **The rules:**

            1. Unit tests for each piece's rules; integration tests for the joins between pieces.
            2. Use the real classes for everything inside the program, and doubles only for what's outside: the clock, dice, files, the screen.
            3. Test a short story from the outside, the way a player would.
            4. Keep integration tests few, and name each one after its story.
            5. When one fails, find the broken piece and write a unit test that pins it down, then fix it.

            **Common mistakes:**

            - Only integration tests. When one fails, the bug could be in any of the pieces it touches.
            - Only unit tests with mocks. Every piece passes on its own, and they don't fit.
            - A double for a piece you meant to join, so the integration test only tests the double.
            - Checking every detail of every piece in an integration test. That's the unit tests' job.
            """,
        UnderTheHood = """
            **Why mocks miss it.** A mock is written by the same person as the class that uses it, with the same idea of how the other piece behaves. If that idea is wrong, the class and its mock agree with each other, and the test passes. Only the real piece knows how it really behaves.

            **Speed.** Integration tests in memory, like these, run as fast as unit tests. Once real files or databases are involved they get much slower, which is one more reason to keep them few.

            **Bigger still.** Tests that drive the whole program, typing commands and reading what it prints, are often called end-to-end tests. They're the slowest and the easiest to break, and they sit at the very top of the pyramid: a project has only a handful.
            """,
        Words =
        [
            new GlossaryWord("test pyramid", "The usual shape of a project's tests: many quick unit tests at the bottom, fewer integration tests above them, and very few tests of the whole program at the top."),
        ],
        Examples =
        [
            new WorkedExample(
                "The desk and the real ledger",
                """
                using Xunit;

                interface ILedger
                {
                    void Charge(string guest, int gold);
                }

                class Ledger : ILedger
                {
                    private readonly Dictionary<string, int> _owed = new Dictionary<string, int>();

                    public void Charge(string guest, int gold) => _owed[guest] = Owed(guest) + gold;

                    public int Owed(string guest) => _owed.TryGetValue(guest, out int gold) ? gold : 0;
                }

                class Desk(ILedger ledger)
                {
                    public void Book(string guest, int nights) => ledger.Charge(guest, nights);
                }

                public class InnTests
                {
                    [Fact]
                    public void Two_bookings_add_up_in_the_ledger()
                    {
                        Ledger ledger = new Ledger();
                        Desk desk = new Desk(ledger);
                        desk.Book("Ayla", 2);

                        desk.Book("Ayla", 3);

                        Assert.Equal(5, ledger.Owed("Ayla"));
                    }

                    [Fact]
                    public void Each_guest_owes_for_their_own_stay()
                    {
                        Ledger ledger = new Ledger();
                        Desk desk = new Desk(ledger);
                        desk.Book("Ayla", 2);

                        desk.Book("Bram", 1);

                        Assert.Equal(2, ledger.Owed("Ayla"));
                        Assert.Equal(1, ledger.Owed("Bram"));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: InnTests.Two_bookings_add_up_in_the_ledger
                Passed: InnTests.Each_guest_owes_for_their_own_stay
                ```

                Owed is the ledger's own method, not part of ILedger: the desk only needs to charge, but the test needs to ask what's owed, so it keeps the real Ledger in a variable of its own type.

                Charge adds to what the guest already owes, using Owed, which gives 0 for a guest who isn't in the dictionary yet. Each test tells a tiny story through both pieces and checks how it ends.

                **Try this:** change Charge to `_owed[guest] = gold;`. The first test fails with Expected: 5, Actual: 3: the second booking replaced the first instead of adding to it.
                """),
            new WorkedExample(
                "Two right pieces that don't fit",
                """
                using Xunit;

                interface ILedger
                {
                    void Charge(string guest, int gold);
                }

                class Ledger : ILedger
                {
                    private readonly Dictionary<string, int> _owed = new Dictionary<string, int>();

                    public void Charge(string guest, int gold) => _owed[guest] = Owed(guest) + gold;

                    public int Owed(string guest) => _owed.TryGetValue(guest, out int gold) ? gold : 0;
                }

                class RecordingLedger : ILedger
                {
                    public List<string> Calls { get; } = [];

                    public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                }

                class Desk(ILedger ledger)
                {
                    // Whoever wrote this thought the ledger counted silver: 10 silver to a gold.
                    public void Book(string guest, int nights) => ledger.Charge(guest, nights * 10);
                }

                public class DeskTests
                {
                    [Fact]
                    public void Booking_charges_the_ledger()
                    {
                        RecordingLedger ledger = new RecordingLedger();
                        Desk desk = new Desk(ledger);

                        desk.Book("Ayla", 2);

                        string call = Assert.Single(ledger.Calls);
                        Assert.Equal("Charge(Ayla, 20)", call);
                    }
                }

                public class LedgerTests
                {
                    [Fact]
                    public void A_charge_is_owed()
                    {
                        Ledger ledger = new Ledger();

                        ledger.Charge("Ayla", 2);

                        Assert.Equal(2, ledger.Owed("Ayla"));
                    }
                }

                public class InnTests
                {
                    [Fact]
                    public void Two_nights_owe_2_gold()
                    {
                        Ledger ledger = new Ledger();
                        Desk desk = new Desk(ledger);

                        desk.Book("Ayla", 2);

                        Assert.Equal(2, ledger.Owed("Ayla"));
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: DeskTests.Booking_charges_the_ledger
                Passed: LedgerTests.A_charge_is_owed
                Failed: InnTests.Two_nights_owe_2_gold
                    Assert.Equal() failed
                    Expected: 2
                    Actual:   20
                ```

                Both unit tests pass, and both pieces do what their own tests say. But the desk's test was written with the same wrong idea as the desk: it expects 20. Only the integration test, with the real ledger, shows what a guest would really owe.

                **Try this:** fix Desk to charge `nights`, and run the tests. Now the desk's unit test fails, because it was checking the wrong idea. Change its expected call to `Charge(Ayla, 2)`, and all three pass.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                public class InnTests
                {
                    [Fact]
                    public void Booking_charges_the_guest()
                    {
                        RecordingLedger ledger = new RecordingLedger();
                        Desk desk = new Desk(ledger);

                        desk.Book("Ayla", 2);

                        Assert.Single(ledger.Calls);
                    }

                    [Fact]
                    public void A_booking_is_owed_in_the_ledger()
                    {
                        Ledger ledger = new Ledger();
                        Desk desk = new Desk(ledger);

                        desk.Book("Ayla", 2);

                        Assert.Equal(2, ledger.Owed("Ayla"));
                    }
                }
                """,
                "Which of these two tests is an integration test?",
                ["A_booking_is_owed_in_the_ledger: the desk and the real ledger together", "Booking_charges_the_guest", "Both of them", "Neither: integration tests need real files"],
                0,
                "The first test checks the desk on its own, with a mock in the ledger's place. The second joins two real pieces and checks how they work together."),
            new PredictQuestion(
                """
                Purse purse = new Purse(10);
                Bag bag = new Bag();
                Shop shop = new Shop(purse, bag);
                shop.Buy("rope", 3);
                shop.Buy("lantern", 12);
                Console.WriteLine($"{purse.Gold} gold, bag: {string.Join(", ", bag.Items)}");

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public bool Spend(int amount)
                    {
                        if (amount > Gold)
                        {
                            return false;
                        }

                        Gold -= amount;
                        return true;
                    }
                }

                class Bag
                {
                    public List<string> Items { get; } = [];
                }

                class Shop(Purse purse, Bag bag)
                {
                    public void Buy(string item, int price)
                    {
                        if (purse.Spend(price))
                        {
                            bag.Items.Add(item);
                        }
                    }
                }
                """,
                "Three real pieces work together. What does this print?",
                ["7 gold, bag: rope", "-5 gold, bag: rope, lantern", "7 gold, bag: rope, lantern", "10 gold, bag: "],
                0,
                "The rope costs 3 of the 10 gold. The lantern costs 12, more than the 7 left, so Spend refuses, and nothing goes in the bag."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.5.8.e1",
                Tier = ExerciseTier.Core,
                Title = "The desk and the real ledger",
                Prompt = """
                    Write ILedger, a real `Ledger` that implements it and keeps what each guest owes in a `Dictionary<string, int>`, with `public int Owed(string guest)` giving 0 for a guest who owes nothing, and a `Desk` handed an ILedger that charges 1 gold a night. Then an integration test in `InnTests`, `Two_bookings_add_up_in_the_ledger`: Ayla books 2 nights and then 3, and owes 5:

                    ```text
                    Passed: InnTests.Two_bookings_add_up_in_the_ledger
                    ```
                    """,
                ExpectedOutput = "Passed: InnTests.Two_bookings_add_up_in_the_ledger",
                MustContain = ["class Ledger : ILedger", "Dictionary<string, int>", "public int Owed(string guest)", "ledger.Owed(\"Ayla\")"],
                MustNotContain = ["Recording"],
                Hint = "Charge adds to what's already owed: _owed[guest] = Owed(guest) + gold;. The test keeps the real Ledger in a variable, so it can ask what Ayla owes.",
                Solution = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class Ledger : ILedger
                    {
                        private readonly Dictionary<string, int> _owed = new Dictionary<string, int>();

                        public void Charge(string guest, int gold) => _owed[guest] = Owed(guest) + gold;

                        public int Owed(string guest) => _owed.TryGetValue(guest, out int gold) ? gold : 0;
                    }

                    class Desk(ILedger ledger)
                    {
                        public void Book(string guest, int nights) => ledger.Charge(guest, nights);
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void Two_bookings_add_up_in_the_ledger()
                        {
                            Ledger ledger = new Ledger();
                            Desk desk = new Desk(ledger);
                            desk.Book("Ayla", 2);

                            desk.Book("Ayla", 3);

                            Assert.Equal(5, ledger.Owed("Ayla"));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Silver or gold?",
                Prompt = """
                    Both unit tests pass, but the desk charges in silver and the ledger counts gold. Add an integration test, `InnTests` with `Two_nights_owe_2_gold`, and run it: Expected: 2, Actual: 20. Then fix Desk to charge 1 gold a night, and fix the desk's unit test, which was checking the same wrong idea, so it expects `Charge(Ayla, 2)`:

                    ```text
                    Passed: DeskTests.Booking_charges_the_ledger
                    Passed: LedgerTests.A_charge_is_owed
                    Passed: InnTests.Two_nights_owe_2_gold
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class Ledger : ILedger
                    {
                        private readonly Dictionary<string, int> _owed = new Dictionary<string, int>();

                        public void Charge(string guest, int gold) => _owed[guest] = Owed(guest) + gold;

                        public int Owed(string guest) => _owed.TryGetValue(guest, out int gold) ? gold : 0;
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class Desk(ILedger ledger)
                    {
                        public void Book(string guest, int nights) => ledger.Charge(guest, nights * 10);
                    }

                    public class DeskTests
                    {
                        [Fact]
                        public void Booking_charges_the_ledger()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Desk desk = new Desk(ledger);

                            desk.Book("Ayla", 2);

                            string call = Assert.Single(ledger.Calls);
                            Assert.Equal("Charge(Ayla, 20)", call);
                        }
                    }

                    public class LedgerTests
                    {
                        [Fact]
                        public void A_charge_is_owed()
                        {
                            Ledger ledger = new Ledger();

                            ledger.Charge("Ayla", 2);

                            Assert.Equal(2, ledger.Owed("Ayla"));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: DeskTests.Booking_charges_the_ledger
                    Passed: LedgerTests.A_charge_is_owed
                    Passed: InnTests.Two_nights_owe_2_gold
                    """,
                MustContain = ["public class InnTests", "Assert.Equal(\"Charge(Ayla, 2)\", call);"],
                MustNotContain = ["nights * 10", "Charge(Ayla, 20)"],
                Hint = "The integration test uses new Ledger(), not the mock. Once Desk charges nights, the desk's own test fails until its expected call changes too.",
                Solution = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class Ledger : ILedger
                    {
                        private readonly Dictionary<string, int> _owed = new Dictionary<string, int>();

                        public void Charge(string guest, int gold) => _owed[guest] = Owed(guest) + gold;

                        public int Owed(string guest) => _owed.TryGetValue(guest, out int gold) ? gold : 0;
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class Desk(ILedger ledger)
                    {
                        public void Book(string guest, int nights) => ledger.Charge(guest, nights);
                    }

                    public class DeskTests
                    {
                        [Fact]
                        public void Booking_charges_the_ledger()
                        {
                            RecordingLedger ledger = new RecordingLedger();
                            Desk desk = new Desk(ledger);

                            desk.Book("Ayla", 2);

                            string call = Assert.Single(ledger.Calls);
                            Assert.Equal("Charge(Ayla, 2)", call);
                        }
                    }

                    public class LedgerTests
                    {
                        [Fact]
                        public void A_charge_is_owed()
                        {
                            Ledger ledger = new Ledger();

                            ledger.Charge("Ayla", 2);

                            Assert.Equal(2, ledger.Owed("Ayla"));
                        }
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void Two_nights_owe_2_gold()
                        {
                            Ledger ledger = new Ledger();
                            Desk desk = new Desk(ledger);

                            desk.Book("Ayla", 2);

                            Assert.Equal(2, ledger.Owed("Ayla"));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Gold out, rope in",
                Prompt = """
                    Write three real pieces: a `Purse` with a primary constructor taking `int gold`, a `Gold` property and `bool Spend(int amount)`, which refuses more than it holds; a `Bag` with `public List<string> Items { get; } = [];`; and a `Shop` handed both, whose `Buy(string item, int price)` puts the item in the bag only when the purse pays. Then integration tests in `ShopTests`, each with a purse of 10:

                    - `Buying_moves_gold_out_and_the_item_in`: a rope for 3 leaves 7 gold and the rope in the bag.
                    - `A_purchase_you_cant_afford_changes_nothing`: a lantern for 12 leaves 10 gold and an empty bag.

                    ```text
                    Passed: ShopTests.Buying_moves_gold_out_and_the_item_in
                    Passed: ShopTests.A_purchase_you_cant_afford_changes_nothing
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ShopTests.Buying_moves_gold_out_and_the_item_in
                    Passed: ShopTests.A_purchase_you_cant_afford_changes_nothing
                    """,
                MustContain = ["class Purse(int gold)", "class Bag", "class Shop(Purse purse, Bag bag)", "Assert.Empty(bag.Items)"],
                Hint = "Shop's Buy is an if on purse.Spend(price), with bag.Items.Add(item) inside. Each test checks both pieces after the act.",
                Solution = """
                    using Xunit;

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }

                    class Bag
                    {
                        public List<string> Items { get; } = [];
                    }

                    class Shop(Purse purse, Bag bag)
                    {
                        public void Buy(string item, int price)
                        {
                            if (purse.Spend(price))
                            {
                                bag.Items.Add(item);
                            }
                        }
                    }

                    public class ShopTests
                    {
                        [Fact]
                        public void Buying_moves_gold_out_and_the_item_in()
                        {
                            Purse purse = new Purse(10);
                            Bag bag = new Bag();
                            Shop shop = new Shop(purse, bag);

                            shop.Buy("rope", 3);

                            Assert.Equal(7, purse.Gold);
                            Assert.Contains("rope", bag.Items);
                        }

                        [Fact]
                        public void A_purchase_you_cant_afford_changes_nothing()
                        {
                            Purse purse = new Purse(10);
                            Bag bag = new Bag();
                            Shop shop = new Shop(purse, bag);

                            shop.Buy("lantern", 12);

                            Assert.Equal(10, purse.Gold);
                            Assert.Empty(bag.Items);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.8.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the hunt and the real journal",
                Prompt = """
                    Without looking back, write an interface `IJournal` with `void Note(string line);`, a real `Journal` that implements it and keeps its lines in `public List<string> Lines { get; } = [];`, and a `WolfHunt` handed an IJournal, whose `Kill()` notes `Wolves at the mill: done` on the third kill. Then an integration test in `HuntTests`, `Three_wolves_finish_the_quest_in_the_journal`, joining the real hunt and the real journal:

                    ```text
                    Passed: HuntTests.Three_wolves_finish_the_quest_in_the_journal
                    ```
                    """,
                ExpectedOutput = "Passed: HuntTests.Three_wolves_finish_the_quest_in_the_journal",
                MustContain = ["class Journal : IJournal", "IJournal journal", "new Journal()", "Assert.Single(journal.Lines)"],
                Hint = "WolfHunt counts kills in a private field, and notes the line when the count reaches 3. Two kills are the arrange; the third is the act.",
                Solution = """
                    using Xunit;

                    interface IJournal
                    {
                        void Note(string line);
                    }

                    class Journal : IJournal
                    {
                        public List<string> Lines { get; } = [];

                        public void Note(string line) => Lines.Add(line);
                    }

                    class WolfHunt(IJournal journal)
                    {
                        private int _killed = 0;

                        public void Kill()
                        {
                            _killed++;
                            if (_killed == 3)
                            {
                                journal.Note("Wolves at the mill: done");
                            }
                        }
                    }

                    public class HuntTests
                    {
                        [Fact]
                        public void Three_wolves_finish_the_quest_in_the_journal()
                        {
                            Journal journal = new Journal();
                            WolfHunt hunt = new WolfHunt(journal);
                            hunt.Kill();
                            hunt.Kill();

                            hunt.Kill();

                            string line = Assert.Single(journal.Lines);
                            Assert.Equal("Wolves at the mill: done", line);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Ore into bars",
                Prompt = """
                    Write a real `Inventory` with `Add(string item, int count)`, `int Count(string item)` (0 for an item it doesn't hold) and `bool Remove(string item, int count)`, which refuses to take more than there is. Then a `Forge` handed an Inventory, whose `bool Smelt()` turns 3 iron ore into 1 iron bar, or does nothing and gives back false when there isn't enough ore. Write integration tests in `ForgeTests`:

                    - `Smelting_turns_3_ore_into_a_bar`: with 7 ore, smelt twice, leaving 1 ore and 2 bars.
                    - `Smelting_without_enough_ore_does_nothing`: with 2 ore, Smelt gives back false, and there are still 2 ore and no bars.

                    ```text
                    Passed: ForgeTests.Smelting_turns_3_ore_into_a_bar
                    Passed: ForgeTests.Smelting_without_enough_ore_does_nothing
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ForgeTests.Smelting_turns_3_ore_into_a_bar
                    Passed: ForgeTests.Smelting_without_enough_ore_does_nothing
                    """,
                MustContain = ["class Inventory", "class Forge(Inventory inventory)", "public bool Remove(string item, int count)"],
                Hint = "Inventory keeps a Dictionary<string, int>. Remove checks Count(item) < count first and gives back false. Smelt is an if on inventory.Remove(\"iron ore\", 3).",
                Solution = """
                    using Xunit;

                    class Inventory
                    {
                        private readonly Dictionary<string, int> _items = new Dictionary<string, int>();

                        public int Count(string item) => _items.TryGetValue(item, out int count) ? count : 0;

                        public void Add(string item, int count) => _items[item] = Count(item) + count;

                        public bool Remove(string item, int count)
                        {
                            if (Count(item) < count)
                            {
                                return false;
                            }

                            _items[item] = Count(item) - count;
                            return true;
                        }
                    }

                    class Forge(Inventory inventory)
                    {
                        public bool Smelt()
                        {
                            if (!inventory.Remove("iron ore", 3))
                            {
                                return false;
                            }

                            inventory.Add("iron bar", 1);
                            return true;
                        }
                    }

                    public class ForgeTests
                    {
                        [Fact]
                        public void Smelting_turns_3_ore_into_a_bar()
                        {
                            Inventory inventory = new Inventory();
                            inventory.Add("iron ore", 7);
                            Forge forge = new Forge(inventory);
                            forge.Smelt();

                            forge.Smelt();

                            Assert.Equal(1, inventory.Count("iron ore"));
                            Assert.Equal(2, inventory.Count("iron bar"));
                        }

                        [Fact]
                        public void Smelting_without_enough_ore_does_nothing()
                        {
                            Inventory inventory = new Inventory();
                            inventory.Add("iron ore", 2);
                            Forge forge = new Forge(inventory);

                            bool smelted = forge.Smelt();

                            Assert.False(smelted);
                            Assert.Equal(2, inventory.Count("iron ore"));
                            Assert.Equal(0, inventory.Count("iron bar"));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A percentage, or points?",
                Prompt = """
                    The apothecary brews potions whose Strength is a percentage of the drinker's full health. The hero's Drink treats it as points of health, and the hero's unit test was written with the same idea. Add an integration test, `PotionStoryTests` with `A_brewed_potion_heals_a_quarter`: a hero with 200 full health takes a hit of 100 and drinks a brewed potion, so should have 150. Run it, and see 125. Then fix Drink to heal Strength percent of MaxHealth, and replace the hero's test with `A_potion_heals_its_strength_as_a_percentage` (the same hero, a `new Potion(25)`, 150):

                    ```text
                    Passed: ApothecaryTests.A_brewed_potion_has_strength_25
                    Passed: HeroTests.A_potion_heals_its_strength_as_a_percentage
                    Passed: PotionStoryTests.A_brewed_potion_heals_a_quarter
                    ```
                    """,
                StarterCode = """
                    using Xunit;

                    // Strength is a percentage of the drinker's full health.
                    record Potion(int Strength);

                    class Apothecary
                    {
                        public Potion Brew() => new Potion(25);
                    }

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Drink(Potion potion) => Health = Math.Min(MaxHealth, Health + potion.Strength);
                    }

                    public class ApothecaryTests
                    {
                        [Fact]
                        public void A_brewed_potion_has_strength_25()
                        {
                            Apothecary apothecary = new Apothecary();

                            Potion potion = apothecary.Brew();

                            Assert.Equal(25, potion.Strength);
                        }
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void Drinking_a_potion_of_50_heals_50()
                        {
                            Hero hero = new Hero(200);
                            hero.TakeHit(100);

                            hero.Drink(new Potion(50));

                            Assert.Equal(150, hero.Health);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: ApothecaryTests.A_brewed_potion_has_strength_25
                    Passed: HeroTests.A_potion_heals_its_strength_as_a_percentage
                    Passed: PotionStoryTests.A_brewed_potion_heals_a_quarter
                    """,
                MustContain = ["public class PotionStoryTests", "new Apothecary()", "MaxHealth * potion.Strength / 100"],
                MustNotContain = ["Drinking_a_potion_of_50_heals_50"],
                Hint = "Drink heals MaxHealth * potion.Strength / 100: a quarter of 200 is 50. The integration test brews its potion with a real Apothecary.",
                Solution = """
                    using Xunit;

                    // Strength is a percentage of the drinker's full health.
                    record Potion(int Strength);

                    class Apothecary
                    {
                        public Potion Brew() => new Potion(25);
                    }

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Drink(Potion potion) => Health = Math.Min(MaxHealth, Health + MaxHealth * potion.Strength / 100);
                    }

                    public class ApothecaryTests
                    {
                        [Fact]
                        public void A_brewed_potion_has_strength_25()
                        {
                            Apothecary apothecary = new Apothecary();

                            Potion potion = apothecary.Brew();

                            Assert.Equal(25, potion.Strength);
                        }
                    }

                    public class HeroTests
                    {
                        [Fact]
                        public void A_potion_heals_its_strength_as_a_percentage()
                        {
                            Hero hero = new Hero(200);
                            hero.TakeHit(100);

                            hero.Drink(new Potion(25));

                            Assert.Equal(150, hero.Health);
                        }
                    }

                    public class PotionStoryTests
                    {
                        [Fact]
                        public void A_brewed_potion_heals_a_quarter()
                        {
                            Hero hero = new Hero(200);
                            hero.TakeHit(100);
                            Potion potion = new Apothecary().Brew();

                            hero.Drink(potion);

                            Assert.Equal(150, hero.Health);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A duel, logged",
                Prompt = """
                    Join three real pieces, with only the dice doubled, because chance is outside the program. Write IDice and LoadedDice; a `Fighter` with a primary constructor taking `string name, int health`, `Name`, `Health` and `TakeHit(int damage)`, which never goes below 0; a real `BattleLog` with `public List<string> Lines { get; } = [];` and `Write(string line)`; and a `Duel` handed an IDice and a BattleLog, whose `Round(Fighter attacker, Fighter defender)` rolls, hits for twice the roll, and writes `Ayla hits Bram for 6. Bram has 14 left.`. Test it in `DuelTests`:

                    - `A_round_hurts_and_is_logged`: dice loaded with 3 and 5, Ayla and Bram with 20 each; Ayla attacks, then Bram. Check both lines, in order, and Ayla's health.
                    - `A_fighter_never_drops_below_0`: dice loaded with 6; Ayla hits Bram, who has 5, leaving 0.

                    ```text
                    Passed: DuelTests.A_round_hurts_and_is_logged
                    Passed: DuelTests.A_fighter_never_drops_below_0
                    ```
                    """,
                ExpectedOutput = """
                    Passed: DuelTests.A_round_hurts_and_is_logged
                    Passed: DuelTests.A_fighter_never_drops_below_0
                    """,
                MustContain = ["class Duel(IDice dice, BattleLog log)", "class BattleLog", "new BattleLog()", "new LoadedDice("],
                Hint = "Round works out the damage once, calls defender.TakeHit(damage), then writes the line with the defender's new Health. Ayla loses 10 to Bram's 5.",
                Solution = """
                    using Xunit;

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Fighter(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }

                    class BattleLog
                    {
                        public List<string> Lines { get; } = [];

                        public void Write(string line) => Lines.Add(line);
                    }

                    class Duel(IDice dice, BattleLog log)
                    {
                        public void Round(Fighter attacker, Fighter defender)
                        {
                            int damage = dice.Roll() * 2;
                            defender.TakeHit(damage);
                            log.Write($"{attacker.Name} hits {defender.Name} for {damage}. {defender.Name} has {defender.Health} left.");
                        }
                    }

                    public class DuelTests
                    {
                        [Fact]
                        public void A_round_hurts_and_is_logged()
                        {
                            BattleLog log = new BattleLog();
                            Duel duel = new Duel(new LoadedDice([3, 5]), log);
                            Fighter ayla = new Fighter("Ayla", 20);
                            Fighter bram = new Fighter("Bram", 20);
                            duel.Round(ayla, bram);

                            duel.Round(bram, ayla);

                            string[] expected = ["Ayla hits Bram for 6. Bram has 14 left.", "Bram hits Ayla for 10. Ayla has 10 left."];
                            Assert.Equal(expected, log.Lines);
                            Assert.Equal(10, ayla.Health);
                        }

                        [Fact]
                        public void A_fighter_never_drops_below_0()
                        {
                            BattleLog log = new BattleLog();
                            Duel duel = new Duel(new LoadedDice([6]), log);
                            Fighter ayla = new Fighter("Ayla", 20);
                            Fighter bram = new Fighter("Bram", 5);

                            duel.Round(ayla, bram);

                            Assert.Equal(0, bram.Health);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The caravan to market",
                Prompt = """
                    A caravan carries crates to market, and bandits on the road take one whenever the dice roll a 1. At market, every crate left sells for 5 gold. Write IDice and LoadedDice; a real `Caravan` with a primary constructor taking `int crates`, `Crates` and `Lose()`, which takes one crate and never goes below 0; a real `TradeLedger` with `Balance`, `public List<string> Entries { get; } = [];` and `Earn(string reason, int gold)`, which adds the gold and an entry such as `+15 crates sold`; and a `Journey` handed an IDice, a Caravan and a TradeLedger, whose `Travel(int days)` rolls once a day, then sells what's left. Write integration tests in `JourneyTests`, each with 5 crates over 3 days:

                    - `A_quiet_road_sells_every_crate`: dice loaded with 3, a balance of 25.
                    - `Bandits_take_a_crate_each_time`: dice loaded with 3, 1 and 1, leaving 3 crates, a balance of 15, and the one entry `+15 crates sold`.

                    ```text
                    Passed: JourneyTests.A_quiet_road_sells_every_crate
                    Passed: JourneyTests.Bandits_take_a_crate_each_time
                    ```
                    """,
                ExpectedOutput = """
                    Passed: JourneyTests.A_quiet_road_sells_every_crate
                    Passed: JourneyTests.Bandits_take_a_crate_each_time
                    """,
                MustContain = ["class Caravan(int crates)", "class TradeLedger", "class Journey(IDice dice, Caravan caravan, TradeLedger ledger)", "new LoadedDice("],
                Hint = "Travel has a for loop over the days, with caravan.Lose() when the roll is 1, and one ledger.Earn(\"crates sold\", caravan.Crates * 5) after it. The entry is $\"+{gold} {reason}\".",
                Solution = """
                    using Xunit;

                    interface IDice
                    {
                        int Roll();
                    }

                    class LoadedDice(int[] rolls) : IDice
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }

                    class Caravan(int crates)
                    {
                        public int Crates { get; private set; } = crates;

                        public void Lose() => Crates = Math.Max(0, Crates - 1);
                    }

                    class TradeLedger
                    {
                        public int Balance { get; private set; }
                        public List<string> Entries { get; } = [];

                        public void Earn(string reason, int gold)
                        {
                            Balance += gold;
                            Entries.Add($"+{gold} {reason}");
                        }
                    }

                    class Journey(IDice dice, Caravan caravan, TradeLedger ledger)
                    {
                        public void Travel(int days)
                        {
                            for (int day = 1; day <= days; day++)
                            {
                                if (dice.Roll() == 1)
                                {
                                    caravan.Lose();
                                }
                            }

                            ledger.Earn("crates sold", caravan.Crates * 5);
                        }
                    }

                    public class JourneyTests
                    {
                        [Fact]
                        public void A_quiet_road_sells_every_crate()
                        {
                            TradeLedger ledger = new TradeLedger();
                            Journey journey = new Journey(new LoadedDice([3]), new Caravan(5), ledger);

                            journey.Travel(3);

                            Assert.Equal(25, ledger.Balance);
                        }

                        [Fact]
                        public void Bandits_take_a_crate_each_time()
                        {
                            Caravan caravan = new Caravan(5);
                            TradeLedger ledger = new TradeLedger();
                            Journey journey = new Journey(new LoadedDice([3, 1, 1]), caravan, ledger);

                            journey.Travel(3);

                            Assert.Equal(3, caravan.Crates);
                            Assert.Equal(15, ledger.Balance);
                            string entry = Assert.Single(ledger.Entries);
                            Assert.Equal("+15 crates sold", entry);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.5.8.d1",
                Prompt = """
                    The integration test fails:

                    ```text
                    Failed: InnTests.Two_bookings_add_up_in_the_ledger
                        Assert.Equal() failed
                        Expected: 5
                        Actual:   3
                    ```

                    The desk charges 2 and then 3, so the bug is in the other piece. Fix it, so the report says:

                    ```text
                    Passed: InnTests.Two_bookings_add_up_in_the_ledger
                    ```
                    """,
                BrokenCode = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class Ledger : ILedger
                    {
                        private readonly Dictionary<string, int> _owed = new Dictionary<string, int>();

                        public void Charge(string guest, int gold) => _owed[guest] = gold;

                        public int Owed(string guest) => _owed.TryGetValue(guest, out int gold) ? gold : 0;
                    }

                    class Desk(ILedger ledger)
                    {
                        public void Book(string guest, int nights) => ledger.Charge(guest, nights);
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void Two_bookings_add_up_in_the_ledger()
                        {
                            Ledger ledger = new Ledger();
                            Desk desk = new Desk(ledger);
                            desk.Book("Ayla", 2);

                            desk.Book("Ayla", 3);

                            Assert.Equal(5, ledger.Owed("Ayla"));
                        }
                    }
                    """,
                ExpectedOutput = "Passed: InnTests.Two_bookings_add_up_in_the_ledger",
                Hint = "3 is the last charge on its own. Charge replaces what Ayla owed instead of adding to it.",
                Solution = """
                    using Xunit;

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class Ledger : ILedger
                    {
                        private readonly Dictionary<string, int> _owed = new Dictionary<string, int>();

                        public void Charge(string guest, int gold) => _owed[guest] = Owed(guest) + gold;

                        public int Owed(string guest) => _owed.TryGetValue(guest, out int gold) ? gold : 0;
                    }

                    class Desk(ILedger ledger)
                    {
                        public void Book(string guest, int nights) => ledger.Charge(guest, nights);
                    }

                    public class InnTests
                    {
                        [Fact]
                        public void Two_bookings_add_up_in_the_ledger()
                        {
                            Ledger ledger = new Ledger();
                            Desk desk = new Desk(ledger);
                            desk.Book("Ayla", 2);

                            desk.Book("Ayla", 3);

                            Assert.Equal(5, ledger.Owed("Ayla"));
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an integration test?",
                null,
                ["A test of several real pieces working together", "A test of one method on its own", "A test that uses a mock for everything", "A test that runs every other test"],
                0,
                "It checks the joins between pieces, which unit tests with doubles can't see."),
            new QuizQuestion(
                "The desk's unit test and the ledger's unit test both pass, but guests are charged ten times too much. How can that be?",
                null,
                ["The desk and its mock share the same wrong idea of the ledger, so only joining the real pieces shows it", "Unit tests can't check numbers", "The tests ran in the wrong order", "It can't: if both pass, the program is right"],
                0,
                "A mock checks what you assumed the other piece wants. An integration test checks the assumption."),
            new QuizQuestion(
                "In an integration test of the inn, which pieces should still be doubles?",
                null,
                ["Only what's outside the program, such as the clock, dice or files", "Every piece except the one being tested", "None of them, ever, not even the clock", "The ledger"],
                0,
                "Join the real classes of the program, and keep control of the outside world so the test stays deterministic."),
            new QuizQuestion(
                "What does the test pyramid say?",
                null,
                ["Many unit tests, fewer integration tests, and very few tests of the whole program", "More integration tests than unit tests", "One test for each class, no more", "Write the whole-program tests first"],
                0,
                "Unit tests are quick and point straight at the broken piece; integration tests are kept for the joins."),
            new QuizQuestion(
                "An integration test fails. What next?",
                null,
                ["Find the broken piece, write a unit test that pins it down, and fix it", "Delete the integration test", "Replace the real pieces with mocks so it passes", "Run it again until it passes"],
                0,
                "The unit test says exactly where the bug is, and stays to keep it from coming back."),
        ],
        RecapCards =
        [
            new RecapCard("4.5.8.c1", "What is an integration test?", "A test of several real pieces working together, such as the desk and the real ledger, rather than one piece with doubles around it."),
            new RecapCard("4.5.8.c2", "What can an integration test catch that unit tests miss?", "Pieces that are each right but don't fit, such as one that charges silver to another that counts gold, because a mock shares its author's wrong idea."),
            new RecapCard("4.5.8.c3", "What is the test pyramid?", "Many quick unit tests at the bottom, fewer integration tests above them, and very few tests of the whole program at the top."),
        ],
    };

    private static LessonContent SnapshotTests() => new()
    {
        LessonId = "4.5.9",
        Concept = """"
            Some answers aren't one number. A character sheet is several lines laid out just so, and so is a combat round's report, a shop's receipt or a page of the quest log. Checking each line with an assert of its own is long, and checking only a few of them misses the rest: a missing line, a column out of place, a stray space.

            A **snapshot test** is a test that compares a program's whole output with a saved copy known to be right, and fails if anything differs. Here, the saved copy is kept in the test itself, as a raw string literal (lesson 1.9.10), so the expected text reads exactly as the player will see it.

            **Why you'd want it.** Emberfall is a text game: what the player reads is the game. A snapshot catches any change to it at all, in one assert.

            Think of a printer checking the first copy of a new page against the approved proof, held up to the light: every letter and every line, in one look.

            **The smallest program:**

            ```
            using Xunit;

            class Sheet(string name, int level, int health, int maxHealth)
            {
                public string Render()
                {
                    string[] lines =
                    [
                        $"{name}, level {level}",
                        $"Health {health}/{maxHealth}",
                    ];
                    return string.Join("\n", lines);
                }
            }

            public class SheetTests
            {
                [Fact]
                public void The_sheet_matches_its_snapshot()
                {
                    Sheet sheet = new Sheet("Ayla", 5, 34, 60);

                    string text = sheet.Render();

                    string expected = """
                        Ayla, level 5
                        Health 34/60
                        """;
                    Assert.Equal(expected, text);
                }
            }
            ```

            ```text
            Passed: SheetTests.The_sheet_matches_its_snapshot
            ```

            **Piece by piece:**

            - Render gives back the whole sheet as one string, its lines joined with `"\n"` (lesson 1.9.9).
            - The expected text is a raw string literal: the lines between the opening and closing `"""`, with the closing quotes' indentation taken off the front of each line, and no line break after the last one.
            - One Assert.Equal compares everything. If a single character differs, the test fails, and its message shows both texts in full.

            **When a snapshot fails.** It's one of two things. Either it's a bug, and the code changed what the player sees by mistake, so you fix the code. Or it's a change you meant, such as a gold line you added on purpose. Then read the new output line by line, and if every line is right, paste it in as the new snapshot. That's called approving it. Never paste new output in without reading it: a snapshot approved without checking just records the bug as right.

            **Everything fixed.** A snapshot can only match if the output is the same every run: fixed names and numbers, a fake clock for any time, loaded dice for any roll (lesson 4.5.5).

            **Line breaks.** Build the text with `"\n"`, not StringBuilder's AppendLine. AppendLine ends each line with Environment.NewLine, which is two characters on Windows and one on Android, and it leaves a line break after the last line too. A snapshot built that way can pass on one computer and fail on another.

            **When to use one.** For output where the layout matters: screens, logs, receipts, saved text. A rule that gives back one number gets an ordinary assert, which says more when it fails.

            On a PC, libraries such as Verify keep each snapshot in a file of its own beside the test, show what changed when one fails, and let you approve the new version. Snapshot tests are also called approval tests.

            **The rules:**

            1. Use a snapshot for a whole block of text where the layout matters.
            2. Keep the expected text in the test, as a raw string literal.
            3. Make everything in the output deterministic.
            4. Join lines with `"\n"`.
            5. When a snapshot fails, read the difference: a bug, or a change you meant? Approve a new snapshot only after checking every line.

            **Common mistakes:**

            - Approving without reading, so the bug becomes the expected text.
            - A snapshot for everything, so changing one word breaks twenty tests.
            - A real clock or real dice in the output, so the snapshot fails tomorrow.
            - A space or a line break at the end of the output. It's invisible on screen, but the snapshot fails.
            - A line of the snapshot further left than the closing quotes: **CS8999**, Line does not start with the same whitespace as the closing line of the raw string literal.
            """",
        UnderTheHood = """
            **Why the whole thing.** One Equal on the whole text checks what no line-by-line test would think to: the order of the lines, the blank line between sections, the spaces that line a column up. Those are exactly what break when someone tidies the code that builds the text.

            **Reading a failure.** Assert.Equal shows the expected text and the actual text in full, each in quotes, over as many lines as they take. Read them from the top: the first line that differs is where to look. If you can't see a difference, it's usually a space, or a line break at the end.

            **Snapshots and refactoring.** A snapshot is at its best when you rewrite the code that builds some text. Change the inside any way you like, and the snapshot proves the player sees exactly what they saw before.

            **Golden masters.** Snapshots are also how programmers make old code that nobody dares touch safe to change: run it, save what it prints as the expected text, and from then on any change to the output fails a test. That use has its own name, a golden master.
            """,
        Examples =
        [
            new WorkedExample(
                "A character sheet",
                """"
                using Xunit;

                class Sheet(string name, int level, int health, int maxHealth, int gold)
                {
                    public string Render()
                    {
                        string[] lines =
                        [
                            $"{name}, level {level}",
                            $"Health {health}/{maxHealth}",
                            $"Gold {gold}",
                        ];
                        return string.Join("\n", lines);
                    }
                }

                public class SheetTests
                {
                    [Fact]
                    public void The_sheet_matches_its_snapshot()
                    {
                        Sheet sheet = new Sheet("Ayla", 5, 34, 60, 120);

                        string text = sheet.Render();

                        string expected = """
                            Ayla, level 5
                            Health 34/60
                            Gold 120
                            """;
                        Assert.Equal(expected, text);
                    }
                }
                """",
                """"
                The report:

                ```text
                Passed: SheetTests.The_sheet_matches_its_snapshot
                ```

                The expected text sits in the test exactly as the sheet will look. The closing `"""` is indented as far as the three lines, so all of that indentation comes off, and the snapshot starts each line at the left.

                **Try this:** change `Health {health}/{maxHealth}` to `HP {health}/{maxHealth}`. The test fails, and its message shows both sheets in full:

                ```text
                Failed: SheetTests.The_sheet_matches_its_snapshot
                    Assert.Equal() failed
                    Expected: "Ayla, level 5
                    Health 34/60
                    Gold 120"
                    Actual:   "Ayla, level 5
                    HP 34/60
                    Gold 120"
                ```

                Reading from the top, the second line is the first that differs. If HP was a change you meant, this is the moment to approve it: copy the new sheet into the snapshot.
                """"),
            new WorkedExample(
                "A combat round, with loaded dice",
                """"
                using Xunit;

                interface IDice
                {
                    int Roll();
                }

                class LoadedDice(int[] rolls) : IDice
                {
                    private int _next = 0;

                    public int Roll()
                    {
                        int roll = rolls[_next];
                        _next = (_next + 1) % rolls.Length;
                        return roll;
                    }
                }

                class RoundReport(IDice dice)
                {
                    public string Strike(string foe, int foeHealth)
                    {
                        int roll = dice.Roll();
                        int damage = roll * 4;
                        int left = Math.Max(0, foeHealth - damage);
                        string[] lines =
                        [
                            $"The {foe} has {foeHealth} health. It circles, ready to lunge.",
                            $"You roll {roll}. Your blade bites: {damage} damage.",
                            left == 0 ? $"The {foe} falls." : $"The {foe} staggers, with {left} left.",
                        ];
                        return string.Join("\n", lines);
                    }
                }

                public class RoundReportTests
                {
                    [Fact]
                    public void A_strike_that_wounds()
                    {
                        RoundReport report = new RoundReport(new LoadedDice([5]));

                        string text = report.Strike("wolf", 30);

                        string expected = """
                            The wolf has 30 health. It circles, ready to lunge.
                            You roll 5. Your blade bites: 20 damage.
                            The wolf staggers, with 10 left.
                            """;
                        Assert.Equal(expected, text);
                    }

                    [Fact]
                    public void A_strike_that_kills()
                    {
                        RoundReport report = new RoundReport(new LoadedDice([6]));

                        string text = report.Strike("wolf", 20);

                        string expected = """
                            The wolf has 20 health. It circles, ready to lunge.
                            You roll 6. Your blade bites: 24 damage.
                            The wolf falls.
                            """;
                        Assert.Equal(expected, text);
                    }
                }
                """",
                """
                The report:

                ```text
                Passed: RoundReportTests.A_strike_that_wounds
                Passed: RoundReportTests.A_strike_that_kills
                ```

                Emberfall's combat round starts with the state of things, then says what happened as a verb, a number and what it led to. A snapshot checks the whole round at once: the order, the wording and every number.

                The rolls come from loaded dice, so the text is the same every run. With real dice, the snapshot would match only when the dice happened to agree.

                **Try this:** load the dice with 2 in the first test, work out the new round by hand, and approve it as the new snapshot.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """"
                string text = """
                        Ayla
                          level 5
                        """;
                Console.WriteLine(text);
                """",
                "What does this print?",
                ["Ayla, then level 5 on the next line with two spaces in front", "Both lines with eight spaces in front", "Ayla level 5, on one line", "Nothing: it doesn't build, with CS8999"],
                0,
                "The closing quotes' indentation comes off every line, and only that much. The second line had two spaces more, so it keeps them."),
            new PredictQuestion(
                """"
                using System.Text;
                using Xunit;

                class Sheet
                {
                    public string Render()
                    {
                        StringBuilder text = new StringBuilder();
                        text.AppendLine("Ayla, level 5");
                        text.AppendLine("Health 34/60");
                        return text.ToString();
                    }
                }

                public class SheetTests
                {
                    [Fact]
                    public void The_sheet_matches_its_snapshot()
                    {
                        string expected = """
                            Ayla, level 5
                            Health 34/60
                            """;
                        Assert.Equal(expected, new Sheet().Render());
                    }
                }
                """",
                "What does the report say?",
                ["Failed: AppendLine leaves a line break after the last line, and the snapshot has none", "Passed: the two texts look the same", "Failed: raw strings can't be compared with Equal", "It doesn't build"],
                0,
                "The raw string ends straight after 34/60. AppendLine adds a line break after every line, the last one included, so the texts differ by an invisible character."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.5.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first snapshot",
                Prompt = """
                    Write `class Sheet(string name, int level, int health, int maxHealth)` with `public string Render()`, which joins two lines with `"\n"`. Then `SheetTests` with one snapshot test, `The_sheet_matches_its_snapshot`, for Ayla at level 5 with 34 of 60 health, whose expected text is this, kept as a raw string literal:

                    ```text
                    Ayla, level 5
                    Health 34/60
                    ```

                    The report should say:

                    ```text
                    Passed: SheetTests.The_sheet_matches_its_snapshot
                    ```
                    """,
                ExpectedOutput = "Passed: SheetTests.The_sheet_matches_its_snapshot",
                MustContain = ["class Sheet(string name, int level, int health, int maxHealth)", "string.Join(\"\\n\"", "\"\"\""],
                MustNotContain = ["AppendLine"],
                Hint = "Render puts the two lines in a string array and joins them. In the test, the closing \"\"\" goes at the same indentation as the snapshot's lines.",
                Solution = """"
                    using Xunit;

                    class Sheet(string name, int level, int health, int maxHealth)
                    {
                        public string Render()
                        {
                            string[] lines =
                            [
                                $"{name}, level {level}",
                                $"Health {health}/{maxHealth}",
                            ];
                            return string.Join("\n", lines);
                        }
                    }

                    public class SheetTests
                    {
                        [Fact]
                        public void The_sheet_matches_its_snapshot()
                        {
                            Sheet sheet = new Sheet("Ayla", 5, 34, 60);

                            string text = sheet.Render();

                            string expected = """
                                Ayla, level 5
                                Health 34/60
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.5.9.e2",
                Tier = ExerciseTier.Core,
                Title = "The snapshot that caught a bug",
                Prompt = """
                    The snapshot is right, and the sheet isn't. Read the failure from the top, find the first line that differs, and fix Render, so the report says:

                    ```text
                    Passed: SheetTests.The_sheet_matches_its_snapshot
                    ```
                    """,
                StarterCode = """"
                    using Xunit;

                    class Sheet(string name, int level, int health, int maxHealth)
                    {
                        public string Render()
                        {
                            string[] lines =
                            [
                                $"{name}, level {level}",
                                $"Health {maxHealth}/{health}",
                            ];
                            return string.Join("\n", lines);
                        }
                    }

                    public class SheetTests
                    {
                        [Fact]
                        public void The_sheet_matches_its_snapshot()
                        {
                            Sheet sheet = new Sheet("Ayla", 5, 34, 60);

                            string text = sheet.Render();

                            string expected = """
                                Ayla, level 5
                                Health 34/60
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
                ExpectedOutput = "Passed: SheetTests.The_sheet_matches_its_snapshot",
                MustContain = ["Health {health}/{maxHealth}"],
                Hint = "The failure shows Health 60/34 where the snapshot has Health 34/60: the two numbers are the wrong way round.",
                Solution = """"
                    using Xunit;

                    class Sheet(string name, int level, int health, int maxHealth)
                    {
                        public string Render()
                        {
                            string[] lines =
                            [
                                $"{name}, level {level}",
                                $"Health {health}/{maxHealth}",
                            ];
                            return string.Join("\n", lines);
                        }
                    }

                    public class SheetTests
                    {
                        [Fact]
                        public void The_sheet_matches_its_snapshot()
                        {
                            Sheet sheet = new Sheet("Ayla", 5, 34, 60);

                            string text = sheet.Render();

                            string expected = """
                                Ayla, level 5
                                Health 34/60
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.5.9.e3",
                Tier = ExerciseTier.Core,
                Title = "A receipt, columns and all",
                Prompt = """
                    Write `class Receipt(string shop)` with `Add(string item, int gold)` and `Render()`. Each item's line is the item padded to 10 characters on the left, then the gold in 3 characters on the right, then ` gold`, using alignment in the interpolation (lesson 1.9.11). The last line is `Total` in the same columns, and the shop's name comes first. Snapshot-test it in `ReceiptTests` with `The_receipt_matches_its_snapshot`, for the Copper Kettle selling a rope for 3 and a lantern for 12:

                    ```text
                    The Copper Kettle
                    Rope        3 gold
                    Lantern    12 gold
                    Total      15 gold
                    ```

                    The report should say:

                    ```text
                    Passed: ReceiptTests.The_receipt_matches_its_snapshot
                    ```
                    """,
                ExpectedOutput = "Passed: ReceiptTests.The_receipt_matches_its_snapshot",
                MustContain = ["class Receipt(string shop)", ",-10}", ",3}", "string.Join(\"\\n\""],
                MustNotContain = ["AppendLine"],
                Hint = "Keep the item lines in a List and the total in a field. Render can build all the lines with a collection expression and a spread: [shop, .. _lines, the total line].",
                Solution = """"
                    using Xunit;

                    class Receipt(string shop)
                    {
                        private readonly List<string> _lines = [];
                        private int _total;

                        public void Add(string item, int gold)
                        {
                            _lines.Add($"{item,-10}{gold,3} gold");
                            _total += gold;
                        }

                        public string Render()
                        {
                            List<string> lines = [shop, .. _lines, $"{"Total",-10}{_total,3} gold"];
                            return string.Join("\n", lines);
                        }
                    }

                    public class ReceiptTests
                    {
                        [Fact]
                        public void The_receipt_matches_its_snapshot()
                        {
                            Receipt receipt = new Receipt("The Copper Kettle");
                            receipt.Add("Rope", 3);
                            receipt.Add("Lantern", 12);

                            string text = receipt.Render();

                            string expected = """
                                The Copper Kettle
                                Rope        3 gold
                                Lantern    12 gold
                                Total      15 gold
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.5.9.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Approving a change you meant",
                Prompt = """
                    The sheet now shows the hero's gold, on purpose, so the old snapshot fails. Run the tests, read the actual sheet in the failure line by line, and check it against what you'd expect for 120 gold. Every line is right, so approve it: update the snapshot to match.

                    ```text
                    Passed: SheetTests.The_sheet_matches_its_snapshot
                    ```
                    """,
                StarterCode = """"
                    using Xunit;

                    class Sheet(string name, int level, int health, int maxHealth, int gold)
                    {
                        public string Render()
                        {
                            string[] lines =
                            [
                                $"{name}, level {level}",
                                $"Health {health}/{maxHealth}",
                                $"Gold {gold}",
                            ];
                            return string.Join("\n", lines);
                        }
                    }

                    public class SheetTests
                    {
                        [Fact]
                        public void The_sheet_matches_its_snapshot()
                        {
                            Sheet sheet = new Sheet("Ayla", 5, 34, 60, 120);

                            string text = sheet.Render();

                            string expected = """
                                Ayla, level 5
                                Health 34/60
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
                ExpectedOutput = "Passed: SheetTests.The_sheet_matches_its_snapshot",
                MustContain = ["$\"Gold {gold}\"", "Gold 120"],
                Hint = "The new line goes at the bottom of the snapshot, indented like the others, above the closing quotes.",
                Solution = """"
                    using Xunit;

                    class Sheet(string name, int level, int health, int maxHealth, int gold)
                    {
                        public string Render()
                        {
                            string[] lines =
                            [
                                $"{name}, level {level}",
                                $"Health {health}/{maxHealth}",
                                $"Gold {gold}",
                            ];
                            return string.Join("\n", lines);
                        }
                    }

                    public class SheetTests
                    {
                        [Fact]
                        public void The_sheet_matches_its_snapshot()
                        {
                            Sheet sheet = new Sheet("Ayla", 5, 34, 60, 120);

                            string text = sheet.Render();

                            string expected = """
                                Ayla, level 5
                                Health 34/60
                                Gold 120
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.5.9.e5",
                Tier = ExerciseTier.Core,
                Title = "From memory: the quest log page",
                Prompt = """
                    Without looking back, write a class `QuestLog` with `Add(string quest)` and `Render()`: the heading `Quests`, then each quest numbered from 1, or `Nothing yet.` when there are none. Snapshot-test it in `QuestLogTests`:

                    - `An_empty_log_says_so`
                    - `Quests_are_numbered_in_order`: "Wolves at the mill", then "The drowned bell".

                    The second snapshot is:

                    ```text
                    Quests
                    1. Wolves at the mill
                    2. The drowned bell
                    ```

                    The report should say:

                    ```text
                    Passed: QuestLogTests.An_empty_log_says_so
                    Passed: QuestLogTests.Quests_are_numbered_in_order
                    ```
                    """,
                ExpectedOutput = """
                    Passed: QuestLogTests.An_empty_log_says_so
                    Passed: QuestLogTests.Quests_are_numbered_in_order
                    """,
                MustContain = ["class QuestLog", "string.Join(\"\\n\"", "\"\"\""],
                MustNotContain = ["AppendLine"],
                Hint = "Render starts a List with \"Quests\", adds \"Nothing yet.\" when the log is empty, and otherwise a line for each quest, using a for loop for the numbers.",
                Solution = """"
                    using Xunit;

                    class QuestLog
                    {
                        private readonly List<string> _quests = [];

                        public void Add(string quest) => _quests.Add(quest);

                        public string Render()
                        {
                            List<string> lines = ["Quests"];
                            if (_quests.Count == 0)
                            {
                                lines.Add("Nothing yet.");
                            }

                            for (int i = 0; i < _quests.Count; i++)
                            {
                                lines.Add($"{i + 1}. {_quests[i]}");
                            }

                            return string.Join("\n", lines);
                        }
                    }

                    public class QuestLogTests
                    {
                        [Fact]
                        public void An_empty_log_says_so()
                        {
                            QuestLog log = new QuestLog();

                            string text = log.Render();

                            string expected = """
                                Quests
                                Nothing yet.
                                """;
                            Assert.Equal(expected, text);
                        }

                        [Fact]
                        public void Quests_are_numbered_in_order()
                        {
                            QuestLog log = new QuestLog();
                            log.Add("Wolves at the mill");
                            log.Add("The drowned bell");

                            string text = log.Render();

                            string expected = """
                                Quests
                                1. Wolves at the mill
                                2. The drowned bell
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.5.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A night at the inn, by the fake clock",
                Prompt = """
                    Write the FakeClock from lesson 4.5.5, then `class RestReport(TimeProvider clock)` with `string Rest(string guest, int hours)`. It gives back three lines: `Ayla rests at the inn.`, then `Slept 8 hours, until 06:00.` with the clock's time after the hours, as HH:mm, then `Fully restored.` when 15% an hour reaches 100%, or `30% restored.` when it doesn't. Snapshot-test it in `RestReportTests`, with a clock started at 22:00 on 14 March 2026, UTC: `A_full_nights_rest` (8 hours) and `A_short_rest` (2 hours). The first snapshot is:

                    ```text
                    Ayla rests at the inn.
                    Slept 8 hours, until 06:00.
                    Fully restored.
                    ```

                    The report should say:

                    ```text
                    Passed: RestReportTests.A_full_nights_rest
                    Passed: RestReportTests.A_short_rest
                    ```
                    """,
                ExpectedOutput = """
                    Passed: RestReportTests.A_full_nights_rest
                    Passed: RestReportTests.A_short_rest
                    """,
                MustContain = ["class FakeClock(DateTimeOffset start) : TimeProvider", "class RestReport(TimeProvider clock)", ":HH:mm}", "\"\"\""],
                MustNotContain = ["DateTimeOffset.UtcNow", "TimeProvider.System", "AppendLine"],
                Hint = "The time you wake is clock.GetUtcNow().AddHours(hours). Two hours after 22:00 is 00:00, and 2 × 15 is 30.",
                Solution = """"
                    using Xunit;

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    class RestReport(TimeProvider clock)
                    {
                        public string Rest(string guest, int hours)
                        {
                            DateTimeOffset wake = clock.GetUtcNow().AddHours(hours);
                            int restored = Math.Min(100, hours * 15);
                            string[] lines =
                            [
                                $"{guest} rests at the inn.",
                                $"Slept {hours} hours, until {wake:HH:mm}.",
                                restored == 100 ? "Fully restored." : $"{restored}% restored.",
                            ];
                            return string.Join("\n", lines);
                        }
                    }

                    public class RestReportTests
                    {
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 22, 0, 0, TimeSpan.Zero));
                        private readonly RestReport _report;

                        public RestReportTests()
                        {
                            _report = new RestReport(_clock);
                        }

                        [Fact]
                        public void A_full_nights_rest()
                        {
                            string text = _report.Rest("Ayla", 8);

                            string expected = """
                                Ayla rests at the inn.
                                Slept 8 hours, until 06:00.
                                Fully restored.
                                """;
                            Assert.Equal(expected, text);
                        }

                        [Fact]
                        public void A_short_rest()
                        {
                            string text = _report.Rest("Bram", 2);

                            string expected = """
                                Bram rests at the inn.
                                Slept 2 hours, until 00:00.
                                30% restored.
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.5.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The invisible difference",
                Prompt = """
                    This snapshot fails, though the two texts in the failure look the same. Render uses AppendLine, which leaves a line break after the last line, and uses Environment.NewLine, which differs between computers. Rewrite Render to join its lines with `"\n"` instead, and take out the `using System.Text;` it no longer needs:

                    ```text
                    Passed: SheetTests.The_sheet_matches_its_snapshot
                    ```
                    """,
                StarterCode = """"
                    using System.Text;
                    using Xunit;

                    class Sheet(string name, int level, int health, int maxHealth)
                    {
                        public string Render()
                        {
                            StringBuilder text = new StringBuilder();
                            text.AppendLine($"{name}, level {level}");
                            text.AppendLine($"Health {health}/{maxHealth}");
                            return text.ToString();
                        }
                    }

                    public class SheetTests
                    {
                        [Fact]
                        public void The_sheet_matches_its_snapshot()
                        {
                            Sheet sheet = new Sheet("Ayla", 5, 34, 60);

                            string text = sheet.Render();

                            string expected = """
                                Ayla, level 5
                                Health 34/60
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
                ExpectedOutput = "Passed: SheetTests.The_sheet_matches_its_snapshot",
                MustContain = ["string.Join(\"\\n\""],
                MustNotContain = ["AppendLine", "System.Text"],
                Hint = "Put the two lines in a string array, and give back string.Join(\"\\n\", lines).",
                Solution = """"
                    using Xunit;

                    class Sheet(string name, int level, int health, int maxHealth)
                    {
                        public string Render()
                        {
                            string[] lines =
                            [
                                $"{name}, level {level}",
                                $"Health {health}/{maxHealth}",
                            ];
                            return string.Join("\n", lines);
                        }
                    }

                    public class SheetTests
                    {
                        [Fact]
                        public void The_sheet_matches_its_snapshot()
                        {
                            Sheet sheet = new Sheet("Ayla", 5, 34, 60);

                            string text = sheet.Render();

                            string expected = """
                                Ayla, level 5
                                Health 34/60
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.5.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bounty board",
                Prompt = """
                    Write a class `BountyBoard` that keeps bounties in a `Dictionary<string, int>`: `Post(string foe, int gold)` adds to any bounty already posted on that foe. `Render()` gives the heading `Bounties`, then `No bounties posted.` for an empty board, or one line for each foe: the name padded to 12 characters on the left, the gold in 4 characters on the right, then ` gold`. A dictionary doesn't promise any order, so sort the lines, richest first, and by name when two are equal. Snapshot-test it in `BountyBoardTests`:

                    - `An_empty_board_says_so`
                    - `The_richest_bounty_comes_first`: post 5 on Grey wolf, 20 on Bandit chief, 12 on Cave bear, then 10 more on Grey wolf.

                    The second snapshot is:

                    ```text
                    Bounties
                    Bandit chief  20 gold
                    Grey wolf     15 gold
                    Cave bear     12 gold
                    ```

                    The report should say:

                    ```text
                    Passed: BountyBoardTests.An_empty_board_says_so
                    Passed: BountyBoardTests.The_richest_bounty_comes_first
                    ```
                    """,
                ExpectedOutput = """
                    Passed: BountyBoardTests.An_empty_board_says_so
                    Passed: BountyBoardTests.The_richest_bounty_comes_first
                    """,
                MustContain = ["class BountyBoard", "Dictionary<string, int>", "OrderByDescending(", "ThenBy(", "\"\"\""],
                MustNotContain = ["AppendLine"],
                Hint = "Post works like the ledger's Charge: TryGetValue for what's there already, plus the new gold. Render sorts the pairs with OrderByDescending on Value, ThenBy on Key, and Select turns each into its line.",
                Solution = """"
                    using Xunit;

                    class BountyBoard
                    {
                        private readonly Dictionary<string, int> _bounties = new Dictionary<string, int>();

                        public void Post(string foe, int gold) =>
                            _bounties[foe] = (_bounties.TryGetValue(foe, out int posted) ? posted : 0) + gold;

                        public string Render()
                        {
                            List<string> lines = ["Bounties"];
                            if (_bounties.Count == 0)
                            {
                                lines.Add("No bounties posted.");
                            }

                            lines.AddRange(_bounties
                                .OrderByDescending(bounty => bounty.Value)
                                .ThenBy(bounty => bounty.Key)
                                .Select(bounty => $"{bounty.Key,-12}{bounty.Value,4} gold"));
                            return string.Join("\n", lines);
                        }
                    }

                    public class BountyBoardTests
                    {
                        [Fact]
                        public void An_empty_board_says_so()
                        {
                            BountyBoard board = new BountyBoard();

                            string text = board.Render();

                            string expected = """
                                Bounties
                                No bounties posted.
                                """;
                            Assert.Equal(expected, text);
                        }

                        [Fact]
                        public void The_richest_bounty_comes_first()
                        {
                            BountyBoard board = new BountyBoard();
                            board.Post("Grey wolf", 5);
                            board.Post("Bandit chief", 20);
                            board.Post("Cave bear", 12);
                            board.Post("Grey wolf", 10);

                            string text = board.Render();

                            string expected = """
                                Bounties
                                Bandit chief  20 gold
                                Grey wolf     15 gold
                                Cave bear     12 gold
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.5.9.d1",
                Prompt = """
                    The snapshot is right, but the test fails, and the two texts in the message look exactly the same:

                    ```text
                    Failed: SheetTests.The_sheet_matches_its_snapshot
                        Assert.Equal() failed
                        Expected: "Ayla, level 5
                        Health 34/60"
                        Actual:   "Ayla, level 5
                        Health 34/60"
                    ```

                    A difference you can't see is usually a space or a line break. Look closely at how Render builds each line, and fix it, so the report says:

                    ```text
                    Passed: SheetTests.The_sheet_matches_its_snapshot
                    ```
                    """,
                BrokenCode = """"
                    using Xunit;

                    class Sheet(string name, int level, int health, int maxHealth)
                    {
                        public string Render()
                        {
                            string[] lines =
                            [
                                $"{name}, level {level} ",
                                $"Health {health}/{maxHealth}",
                            ];
                            return string.Join("\n", lines);
                        }
                    }

                    public class SheetTests
                    {
                        [Fact]
                        public void The_sheet_matches_its_snapshot()
                        {
                            Sheet sheet = new Sheet("Ayla", 5, 34, 60);

                            string text = sheet.Render();

                            string expected = """
                                Ayla, level 5
                                Health 34/60
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
                ExpectedOutput = "Passed: SheetTests.The_sheet_matches_its_snapshot",
                Hint = "The first line has a space after {level}, before the closing quote.",
                Solution = """"
                    using Xunit;

                    class Sheet(string name, int level, int health, int maxHealth)
                    {
                        public string Render()
                        {
                            string[] lines =
                            [
                                $"{name}, level {level}",
                                $"Health {health}/{maxHealth}",
                            ];
                            return string.Join("\n", lines);
                        }
                    }

                    public class SheetTests
                    {
                        [Fact]
                        public void The_sheet_matches_its_snapshot()
                        {
                            Sheet sheet = new Sheet("Ayla", 5, 34, 60);

                            string text = sheet.Render();

                            string expected = """
                                Ayla, level 5
                                Health 34/60
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a snapshot test?",
                null,
                ["A test that compares a whole output with a saved copy known to be right", "A test of one number", "A picture of the screen", "A test that saves the game"],
                0,
                "One assert checks every line, every space and the order they're in."),
            new QuizQuestion(
                "A snapshot fails after you added a gold line on purpose. What do you do?",
                null,
                ["Read the new output line by line, and if it's all right, approve it as the new snapshot", "Delete the test", "Paste the new output in without reading it", "Take the gold line out again"],
                0,
                "Approving means checking. A snapshot approved without reading records whatever the code printed, bugs included."),
            new QuizQuestion(
                "Why join a snapshot's lines with \"\\n\" rather than AppendLine?",
                null,
                ["AppendLine uses Environment.NewLine, which differs between computers, and leaves a line break after the last line", "AppendLine doesn't exist", "\"\\n\" is faster", "Raw strings can only hold \"\\n\""],
                0,
                "A snapshot must match on every computer, so the text it checks must be built the same way on every computer."),
            new QuizQuestion(
                "Which output suits a snapshot test best?",
                null,
                ["A character sheet with several lines laid out just so", "The damage from one hit", "Whether a door is locked", "The number of items in a bag"],
                0,
                "Snapshots are for blocks of text where the layout matters. One value gets an ordinary assert."),
            new QuizQuestion(
                "A snapshot shows the time of day. What does the test need?",
                null,
                ["A fake clock started at a fixed moment", "To run at the same time every day", "Nothing: snapshots ignore times", "A snapshot without the time line"],
                0,
                "Everything in a snapshot must be deterministic, or it only matches by luck."),
        ],
        RecapCards =
        [
            new RecapCard("4.5.9.c1", "What is a snapshot test?", "A test that compares a program's whole output, such as a character sheet, with a saved copy known to be right, and fails if anything differs."),
            new RecapCard("4.5.9.c2", "What do you do when a snapshot fails?", "Read the difference from the top. If it's a bug, fix the code; if it's a change you meant, check every line, then approve the new output as the snapshot."),
            new RecapCard("4.5.9.c3", "How do you keep a snapshot test from becoming flaky?", "Make the output deterministic, with fixed values, a fake clock and loaded dice, and join lines with \"\\n\" so it's the same on every computer."),
        ],
    };

    private static LessonContent ProjectTheInnsBookingDesk() => new()
    {
        LessonId = "4.5.10",
        Concept = """
            **What you'll build:** the booking desk of the Wayfarer's Rest, the inn on the north road, built test first: every rule starts as a failing test. A night costs 1 gold at every level, and every seventh night is free. The desk gives each guest the lowest free room, charges the inn's ledger, checks guests out by the clock, and prints a register of its rooms. Its tests use everything this unit taught: dependencies handed in, a mock ledger, a fake clock, red, green, refactor, an integration test and a snapshot.

            **A sample run.** The finished file is rules and tests, so its test report is the program's run:

            ```text
            Passed: StayTests.Every_seventh_night_is_free(1, 1)
            Passed: StayTests.Every_seventh_night_is_free(6, 6)
            Passed: StayTests.Every_seventh_night_is_free(7, 6)
            Passed: StayTests.Every_seventh_night_is_free(14, 12)
            Passed: StayTests.A_stay_of_no_nights_is_refused
            Passed: BookingDeskTests.The_first_guest_gets_room_1
            Passed: BookingDeskTests.The_next_guest_gets_the_next_room
            Passed: BookingDeskTests.A_full_inn_refuses
            Passed: BookingDeskTests.Booking_charges_the_stays_price
            Passed: BookingDeskTests.A_refused_booking_charges_nothing
            Passed: BookingDeskTests.Checking_out_frees_the_room
            Passed: BookingDeskTests.Leaving_by_noon_costs_nothing_more
            Passed: BookingDeskTests.Leaving_after_noon_costs_1_gold_more
            Passed: BookingDeskTests.Checking_out_of_a_free_room_is_refused
            Passed: BookingDeskTests.The_register_matches_its_snapshot
            Passed: InnStoryTests.A_late_guest_owes_for_the_stay_and_the_late_fee
            ```

            **The rules:**

            - A stay costs 1 gold a night, and every seventh night is free. A stay of no nights is refused.
            - The inn has a number of rooms. A booking gets the lowest free room, numbered from 1. When none is free, it's refused, in the Try pattern (lesson 4.2.5): false, and room 0.
            - A booking charges the guest the stay's price in the ledger. A refused booking charges nothing.
            - A stay ends at noon, UTC, on the day after its last night. Checking out frees the room, and a guest who checks out after that noon is charged 1 gold more.
            - Checking out of a room that's already free is refused, with an InvalidOperationException.
            - The register lists every room: `Room 1: Ayla, 2 nights`, `Room 2: Bram, 1 night` or `Room 3: free`.

            **The plan:**

            1. Test first: the price of a stay, one row at a time.
            2. Refusing a stay of no nights.
            3. Rooms: the lowest free room, and a full inn.
            4. Charging, with a mock ledger handed in.
            5. Checking out, by a fake clock.
            6. The register, with a snapshot test.
            7. A story through the desk and the real ledger.
            8. A bug report, turned into a failing test, then fixed.

            Every step goes round red, green, refactor: write its tests first and watch them fail, then write just enough code to pass, then tidy. From step 2, each step starts from your code for the step before. After every step, run every test and read every line of the report.
            """,
        UnderTheHood = """
            **A test list first.** Before a line of code, the rules became a list of tests, simplest first: a price, a refusal, rooms, charges, check-out, the register. Each step adds one small thing, and ends with every test green.

            **Doubles where the desk meets the world.** The ledger didn't exist when step 4 needed it, so the test wrote the interface it wanted, and a mock to check the charges. The clock is outside the program altogether, so the desk is handed one, and the tests hand it a fake that starts at 18:00 and moves only when it's told to.

            **A refactor the tests guard.** Step 5 changes how the desk remembers its rooms, from names to Booking records, so it can know when each stay ends. The tests from steps 3 and 4 run after the change and prove that nothing they check was broken by it.

            **The last two kinds of test.** The snapshot comes once the register's layout is settled, and pins down every line of it. The story test comes once there's a real ledger, and checks that the desk and the ledger fit. Last, a bug report becomes a regression test (lesson 4.4.9) before it's fixed: red first, as always.

            **What comes next.** In Part 5, the desk goes into Emberfall's Unity project as it is: plain C#, handed its ledger and its clock, with its tests beside it. In the game, the composition root hands it the real ledger and TimeProvider.System.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller desk: the stable, test first",
                """
                // The stable at the Wayfarer's Rest, built test first
                using Xunit;

                interface ILedger
                {
                    void Charge(string guest, int gold);
                }

                class Stable(int stalls, ILedger ledger)
                {
                    private readonly List<string> _horses = [];

                    public bool TryStable(string horse, string owner)
                    {
                        if (_horses.Count == stalls)
                        {
                            return false;
                        }

                        _horses.Add(horse);
                        ledger.Charge(owner, 2);
                        return true;
                    }
                }

                class RecordingLedger : ILedger
                {
                    public List<string> Calls { get; } = [];

                    public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                }

                public class StableTests
                {
                    private readonly RecordingLedger _ledger = new RecordingLedger();
                    private readonly Stable _stable;

                    public StableTests()
                    {
                        _stable = new Stable(1, _ledger);
                    }

                    [Fact]
                    public void Stabling_a_horse_costs_2_gold()
                    {
                        bool stabled = _stable.TryStable("Clover", "Ayla");

                        Assert.True(stabled);
                        string call = Assert.Single(_ledger.Calls);
                        Assert.Equal("Charge(Ayla, 2)", call);
                    }

                    [Fact]
                    public void A_full_stable_refuses_and_charges_nothing()
                    {
                        _stable.TryStable("Clover", "Ayla");

                        bool stabled = _stable.TryStable("Thistle", "Bram");

                        Assert.False(stabled);
                        Assert.Single(_ledger.Calls);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: StableTests.Stabling_a_horse_costs_2_gold
                Passed: StableTests.A_full_stable_refuses_and_charges_nothing
                ```

                The same shape as the project, smaller. The first test was written before Stable existed, so it decided the names: a Stable made with its stalls and a ledger, and a TryStable that says whether it worked. The second test failed until the check for a full stable went in.

                The ledger is an interface with a mock, handed in through the constructor, and the test class makes a new stable with one stall before every test. In the second test, Single checks that the refused horse added no charge to the one from Clover.

                **Try this:** make it a stable of 2 stalls, and change the second test so a third horse is refused.
                """),
            new WorkedExample(
                "The notice board, by a fake clock",
                """"
                // The notice board by the inn's door
                using Xunit;

                class NoticeBoard(TimeProvider clock)
                {
                    private readonly List<(string Text, DateTimeOffset Until)> _notices = [];

                    public void Pin(string text, int hours) => _notices.Add((text, clock.GetUtcNow().AddHours(hours)));

                    public string Render()
                    {
                        List<string> lines = ["Notices"];
                        foreach ((string text, DateTimeOffset until) in _notices)
                        {
                            lines.Add(clock.GetUtcNow() < until ? text : $"{text} (expired)");
                        }

                        return string.Join("\n", lines);
                    }
                }

                class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }

                public class NoticeBoardTests
                {
                    [Fact]
                    public void Old_notices_are_marked_expired()
                    {
                        FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                        NoticeBoard board = new NoticeBoard(clock);
                        board.Pin("Wolves near the mill", 2);
                        board.Pin("The ferry is running", 24);
                        clock.Advance(TimeSpan.FromHours(3));

                        string text = board.Render();

                        string expected = """
                            Notices
                            Wolves near the mill (expired)
                            The ferry is running
                            """;
                        Assert.Equal(expected, text);
                    }
                }
                """",
                """
                The report:

                ```text
                Passed: NoticeBoardTests.Old_notices_are_marked_expired
                ```

                Two more of the project's tools, together. The board is handed a clock and asks it twice: once when a notice is pinned, to work out when it expires, and again when the board is drawn. The fake clock makes both answers known, and the snapshot checks the whole board at once.

                Each notice is kept as a tuple with names (lesson 1.16.5), and the foreach takes each one apart into text and until (lesson 1.16.6).

                **Try this:** move the clock on 25 hours instead of 3. Both notices have expired: work out the new board, and approve it as the snapshot.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // The desk has 3 rooms, and Ayla, Bram and Cora have them all.
                bool booked = desk.TryBook("Dain", 1, out int room);
                Console.WriteLine($"{booked} {room}");
                """,
                "What does this print?",
                ["False 0", "True 4", "False 3", "Nothing: a full inn throws an exception"],
                0,
                "In the Try pattern, a refusal gives back false, and the out parameter still has to be given a value: room 0, which no room has."),
            new PredictQuestion(
                """
                // Ayla books 2 nights at 18:00 on 14 March, UTC, so her stay ends at noon on the 16th.
                _clock.Advance(TimeSpan.FromHours(42));
                _desk.CheckOut(room);
                // CheckOut charges 1 gold more when clock.GetUtcNow() > booking.LeaveBy.
                """,
                "How much has Ayla been charged in all?",
                ["2 gold", "3 gold", "1 gold", "0 gold"],
                0,
                "42 hours after 18:00 on the 14th is exactly noon on the 16th. That isn't after LeaveBy, so there's no late fee: just the 2 nights."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.5.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the price, test first",
                Prompt = """
                    Without looking back, write the first rule of the booking desk, test first, from an empty file. Begin with the comment `// The Wayfarer's Rest: the booking desk, built test first`, which stays at the top in every step, then `using Xunit;`.

                    Write a theory, `Every_seventh_night_is_free(int nights, int gold)`, in `StayTests`, one row at a time: 1 night, then 6, 7 and 14. After each new row, run it, watch it fail, and write just enough of `Price(int nights)`, in a static class `Stay`, to pass:

                    ```text
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    ```
                    """,
                ExpectedOutput = """
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    """,
                MustContain = ["// The Wayfarer's Rest: the booking desk, built test first", "static class Stay", "public class StayTests", "[Theory]", "[InlineData(14, 12)]"],
                Hint = "The first row passes with a fixed answer or with nights; the row for 7 forces the free night. Dividing two ints drops the remainder, so nights / 7 counts the free nights.",
                Solution = """
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights) => nights - nights / 7;
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: no nights, no stay",
                Prompt = """
                    Red: add the fact `A_stay_of_no_nights_is_refused` to StayTests, checking that `Stay.Price(0)` throws an ArgumentOutOfRangeException. Run it, and read the failure: `Actual: nothing was thrown`. Green: make Price refuse 0 or fewer nights:

                    ```text
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    ```
                    """,
                StarterCode = """
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights) => nights - nights / 7;
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    """,
                MustContain = ["A_stay_of_no_nights_is_refused", "ThrowIfNegativeOrZero(nights)"],
                Hint = "Price gets a block body: ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights); on its first line, then the return.",
                Solution = """
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the lowest free room",
                Prompt = """
                    The desk comes next, and its tests come first. Write `BookingDeskTests`, with a field `private readonly BookingDesk _desk = new BookingDesk(3);` for an inn of 3 rooms, and three facts:

                    - `The_first_guest_gets_room_1`: Ayla books 2 nights; TryBook gives back true and room 1.
                    - `The_next_guest_gets_the_next_room`: after Ayla, Bram gets room 2.
                    - `A_full_inn_refuses`: after Ayla, Bram and Cora, Dain is refused: false, and room 0.

                    Then write `class BookingDesk(int rooms)` with `public bool TryBook(string guest, int nights, out int room)`, the Try pattern from lesson 4.2.5, keeping each room's guest in a `string?[]`:

                    ```text
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    Passed: BookingDeskTests.The_first_guest_gets_room_1
                    Passed: BookingDeskTests.The_next_guest_gets_the_next_room
                    Passed: BookingDeskTests.A_full_inn_refuses
                    ```
                    """,
                StarterCode = """
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    Passed: BookingDeskTests.The_first_guest_gets_room_1
                    Passed: BookingDeskTests.The_next_guest_gets_the_next_room
                    Passed: BookingDeskTests.A_full_inn_refuses
                    """,
                MustContain = ["class BookingDesk(int rooms)", "public bool TryBook(string guest, int nights, out int room)", "public class BookingDeskTests"],
                Hint = "Array.IndexOf(_guests, null) finds the lowest free room, or gives -1 when there's none. Rooms are numbered from 1, so room is free + 1. When you don't need the room, pass out _.",
                Solution = """
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    class BookingDesk(int rooms)
                    {
                        private readonly string?[] _guests = new string?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int free = Array.IndexOf(_guests, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            _guests[free] = guest;
                            room = free + 1;
                            return true;
                        }
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }

                    public class BookingDeskTests
                    {
                        private readonly BookingDesk _desk = new BookingDesk(3);

                        [Fact]
                        public void The_first_guest_gets_room_1()
                        {
                            bool booked = _desk.TryBook("Ayla", 2, out int room);

                            Assert.True(booked);
                            Assert.Equal(1, room);
                        }

                        [Fact]
                        public void The_next_guest_gets_the_next_room()
                        {
                            _desk.TryBook("Ayla", 2, out _);

                            _desk.TryBook("Bram", 1, out int room);

                            Assert.Equal(2, room);
                        }

                        [Fact]
                        public void A_full_inn_refuses()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            bool booked = _desk.TryBook("Dain", 1, out int room);

                            Assert.False(booked);
                            Assert.Equal(0, room);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.10.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: a ledger to charge",
                Prompt = """
                    A booking must charge the guest the stay's price, but there's no ledger yet. Test first, with an interface and a mock: write `ILedger` with `void Charge(string guest, int gold);` and `RecordingLedger`, which notes `Charge(Ayla, 6)` in its Calls. Give BookingDeskTests a `_ledger` field and a constructor that makes the desk with it, then add two facts:

                    - `Booking_charges_the_stays_price`: Ayla books 7 nights, one call, `Charge(Ayla, 6)`.
                    - `A_refused_booking_charges_nothing`: Ayla 2, Bram 1 and Cora 3 nights, then Dain is refused; the calls are just the first three.

                    Then hand the desk an ILedger, `BookingDesk(int rooms, ILedger ledger)`, and make TryBook charge. Work the price out first, so a bad stay is refused before anything changes:

                    ```text
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    Passed: BookingDeskTests.The_first_guest_gets_room_1
                    Passed: BookingDeskTests.The_next_guest_gets_the_next_room
                    Passed: BookingDeskTests.A_full_inn_refuses
                    Passed: BookingDeskTests.Booking_charges_the_stays_price
                    Passed: BookingDeskTests.A_refused_booking_charges_nothing
                    ```
                    """,
                StarterCode = """
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    class BookingDesk(int rooms)
                    {
                        private readonly string?[] _guests = new string?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int free = Array.IndexOf(_guests, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            _guests[free] = guest;
                            room = free + 1;
                            return true;
                        }
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }

                    public class BookingDeskTests
                    {
                        private readonly BookingDesk _desk = new BookingDesk(3);

                        [Fact]
                        public void The_first_guest_gets_room_1()
                        {
                            bool booked = _desk.TryBook("Ayla", 2, out int room);

                            Assert.True(booked);
                            Assert.Equal(1, room);
                        }

                        [Fact]
                        public void The_next_guest_gets_the_next_room()
                        {
                            _desk.TryBook("Ayla", 2, out _);

                            _desk.TryBook("Bram", 1, out int room);

                            Assert.Equal(2, room);
                        }

                        [Fact]
                        public void A_full_inn_refuses()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            bool booked = _desk.TryBook("Dain", 1, out int room);

                            Assert.False(booked);
                            Assert.Equal(0, room);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    Passed: BookingDeskTests.The_first_guest_gets_room_1
                    Passed: BookingDeskTests.The_next_guest_gets_the_next_room
                    Passed: BookingDeskTests.A_full_inn_refuses
                    Passed: BookingDeskTests.Booking_charges_the_stays_price
                    Passed: BookingDeskTests.A_refused_booking_charges_nothing
                    """,
                MustContain = ["interface ILedger", "class RecordingLedger : ILedger", "BookingDesk(int rooms, ILedger ledger)", "public BookingDeskTests()"],
                Hint = "A field's initializer can't use another field, so the desk is made in the test class's constructor: _desk = new BookingDesk(3, _ledger);. In TryBook, ledger.Charge(guest, price) goes after the guest is in the room.",
                Solution = """
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class BookingDesk(int rooms, ILedger ledger)
                    {
                        private readonly string?[] _guests = new string?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int price = Stay.Price(nights);
                            int free = Array.IndexOf(_guests, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            _guests[free] = guest;
                            ledger.Charge(guest, price);
                            room = free + 1;
                            return true;
                        }
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }

                    public class BookingDeskTests
                    {
                        private readonly RecordingLedger _ledger = new RecordingLedger();
                        private readonly BookingDesk _desk;

                        public BookingDeskTests()
                        {
                            _desk = new BookingDesk(3, _ledger);
                        }

                        [Fact]
                        public void The_first_guest_gets_room_1()
                        {
                            bool booked = _desk.TryBook("Ayla", 2, out int room);

                            Assert.True(booked);
                            Assert.Equal(1, room);
                        }

                        [Fact]
                        public void The_next_guest_gets_the_next_room()
                        {
                            _desk.TryBook("Ayla", 2, out _);

                            _desk.TryBook("Bram", 1, out int room);

                            Assert.Equal(2, room);
                        }

                        [Fact]
                        public void A_full_inn_refuses()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            bool booked = _desk.TryBook("Dain", 1, out int room);

                            Assert.False(booked);
                            Assert.Equal(0, room);
                        }

                        [Fact]
                        public void Booking_charges_the_stays_price()
                        {
                            _desk.TryBook("Ayla", 7, out _);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 6)", call);
                        }

                        [Fact]
                        public void A_refused_booking_charges_nothing()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            _desk.TryBook("Dain", 1, out _);

                            string[] expected = ["Charge(Ayla, 2)", "Charge(Bram, 1)", "Charge(Cora, 3)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: checking out, by the clock",
                Prompt = """
                    A stay ends at noon, UTC, on the day after its last night, and a guest who checks out after that pays 1 gold more. Tests first, with the FakeClock from lesson 4.5.5, started at 18:00 on 14 March 2026, UTC, in a `_clock` field:

                    - `Checking_out_frees_the_room`: Ayla books 2 nights and checks out; `IsFree(room)` is true.
                    - `Leaving_by_noon_costs_nothing_more`: Ayla books 1 night, and checks out 17 hours later, at 11:00: one charge only.
                    - `Leaving_after_noon_costs_1_gold_more`: the same, 19 hours later, at 13:00: `Charge(Ayla, 1)` twice.

                    Then refactor the desk while the old tests guard it: hand it a TimeProvider, `BookingDesk(int rooms, ILedger ledger, TimeProvider clock)`, and keep a `record Booking(string Guest, int Nights, DateTimeOffset LeaveBy);` for each room instead of a name. Add `IsFree(int room)` and `CheckOut(int room)`:

                    ```text
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    Passed: BookingDeskTests.The_first_guest_gets_room_1
                    Passed: BookingDeskTests.The_next_guest_gets_the_next_room
                    Passed: BookingDeskTests.A_full_inn_refuses
                    Passed: BookingDeskTests.Booking_charges_the_stays_price
                    Passed: BookingDeskTests.A_refused_booking_charges_nothing
                    Passed: BookingDeskTests.Checking_out_frees_the_room
                    Passed: BookingDeskTests.Leaving_by_noon_costs_nothing_more
                    Passed: BookingDeskTests.Leaving_after_noon_costs_1_gold_more
                    ```
                    """,
                StarterCode = """
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class BookingDesk(int rooms, ILedger ledger)
                    {
                        private readonly string?[] _guests = new string?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int price = Stay.Price(nights);
                            int free = Array.IndexOf(_guests, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            _guests[free] = guest;
                            ledger.Charge(guest, price);
                            room = free + 1;
                            return true;
                        }
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }

                    public class BookingDeskTests
                    {
                        private readonly RecordingLedger _ledger = new RecordingLedger();
                        private readonly BookingDesk _desk;

                        public BookingDeskTests()
                        {
                            _desk = new BookingDesk(3, _ledger);
                        }

                        [Fact]
                        public void The_first_guest_gets_room_1()
                        {
                            bool booked = _desk.TryBook("Ayla", 2, out int room);

                            Assert.True(booked);
                            Assert.Equal(1, room);
                        }

                        [Fact]
                        public void The_next_guest_gets_the_next_room()
                        {
                            _desk.TryBook("Ayla", 2, out _);

                            _desk.TryBook("Bram", 1, out int room);

                            Assert.Equal(2, room);
                        }

                        [Fact]
                        public void A_full_inn_refuses()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            bool booked = _desk.TryBook("Dain", 1, out int room);

                            Assert.False(booked);
                            Assert.Equal(0, room);
                        }

                        [Fact]
                        public void Booking_charges_the_stays_price()
                        {
                            _desk.TryBook("Ayla", 7, out _);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 6)", call);
                        }

                        [Fact]
                        public void A_refused_booking_charges_nothing()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            _desk.TryBook("Dain", 1, out _);

                            string[] expected = ["Charge(Ayla, 2)", "Charge(Bram, 1)", "Charge(Cora, 3)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    Passed: BookingDeskTests.The_first_guest_gets_room_1
                    Passed: BookingDeskTests.The_next_guest_gets_the_next_room
                    Passed: BookingDeskTests.A_full_inn_refuses
                    Passed: BookingDeskTests.Booking_charges_the_stays_price
                    Passed: BookingDeskTests.A_refused_booking_charges_nothing
                    Passed: BookingDeskTests.Checking_out_frees_the_room
                    Passed: BookingDeskTests.Leaving_by_noon_costs_nothing_more
                    Passed: BookingDeskTests.Leaving_after_noon_costs_1_gold_more
                    """,
                MustContain = ["class FakeClock(DateTimeOffset start) : TimeProvider", "BookingDesk(int rooms, ILedger ledger, TimeProvider clock)", "record Booking(", "public void CheckOut(int room)", "public bool IsFree(int room)"],
                MustNotContain = ["DateTimeOffset.UtcNow", "TimeProvider.System"],
                Hint = "TryBook makes noon on today's date with new DateTimeOffset(now.Year, now.Month, now.Day, 12, 0, 0, TimeSpan.Zero), and the stay ends nights days after it. CheckOut charges 1 more when clock.GetUtcNow() > booking.LeaveBy, then empties the room.",
                Solution = """
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    record Booking(string Guest, int Nights, DateTimeOffset LeaveBy);

                    class BookingDesk(int rooms, ILedger ledger, TimeProvider clock)
                    {
                        private readonly Booking?[] _rooms = new Booking?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int price = Stay.Price(nights);
                            int free = Array.IndexOf(_rooms, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            DateTimeOffset now = clock.GetUtcNow();
                            DateTimeOffset noon = new DateTimeOffset(now.Year, now.Month, now.Day, 12, 0, 0, TimeSpan.Zero);
                            _rooms[free] = new Booking(guest, nights, noon.AddDays(nights));
                            ledger.Charge(guest, price);
                            room = free + 1;
                            return true;
                        }

                        public bool IsFree(int room) => _rooms[room - 1] is null;

                        public void CheckOut(int room)
                        {
                            Booking? booking = _rooms[room - 1];
                            if (booking is not null && clock.GetUtcNow() > booking.LeaveBy)
                            {
                                ledger.Charge(booking.Guest, 1);
                            }

                            _rooms[room - 1] = null;
                        }
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }

                    public class BookingDeskTests
                    {
                        private readonly RecordingLedger _ledger = new RecordingLedger();
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 0, 0, TimeSpan.Zero));
                        private readonly BookingDesk _desk;

                        public BookingDeskTests()
                        {
                            _desk = new BookingDesk(3, _ledger, _clock);
                        }

                        [Fact]
                        public void The_first_guest_gets_room_1()
                        {
                            bool booked = _desk.TryBook("Ayla", 2, out int room);

                            Assert.True(booked);
                            Assert.Equal(1, room);
                        }

                        [Fact]
                        public void The_next_guest_gets_the_next_room()
                        {
                            _desk.TryBook("Ayla", 2, out _);

                            _desk.TryBook("Bram", 1, out int room);

                            Assert.Equal(2, room);
                        }

                        [Fact]
                        public void A_full_inn_refuses()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            bool booked = _desk.TryBook("Dain", 1, out int room);

                            Assert.False(booked);
                            Assert.Equal(0, room);
                        }

                        [Fact]
                        public void Booking_charges_the_stays_price()
                        {
                            _desk.TryBook("Ayla", 7, out _);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 6)", call);
                        }

                        [Fact]
                        public void A_refused_booking_charges_nothing()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            _desk.TryBook("Dain", 1, out _);

                            string[] expected = ["Charge(Ayla, 2)", "Charge(Bram, 1)", "Charge(Cora, 3)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }

                        [Fact]
                        public void Checking_out_frees_the_room()
                        {
                            _desk.TryBook("Ayla", 2, out int room);

                            _desk.CheckOut(room);

                            Assert.True(_desk.IsFree(room));
                        }

                        [Fact]
                        public void Leaving_by_noon_costs_nothing_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(17));

                            _desk.CheckOut(room);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 1)", call);
                        }

                        [Fact]
                        public void Leaving_after_noon_costs_1_gold_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(19));

                            _desk.CheckOut(room);

                            string[] expected = ["Charge(Ayla, 1)", "Charge(Ayla, 1)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.5.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the register, as a snapshot",
                Prompt = """
                    The innkeeper wants a register of the rooms. Write the snapshot test first, `The_register_matches_its_snapshot`, at the end of BookingDeskTests: Ayla books 2 nights and Bram 1, and the register is:

                    ```text
                    The Wayfarer's Rest
                    Room 1: Ayla, 2 nights
                    Room 2: Bram, 1 night
                    Room 3: free
                    ```

                    Then write `public string Register()`, joining its lines with `"\n"`. The report:

                    ```text
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    Passed: BookingDeskTests.The_first_guest_gets_room_1
                    Passed: BookingDeskTests.The_next_guest_gets_the_next_room
                    Passed: BookingDeskTests.A_full_inn_refuses
                    Passed: BookingDeskTests.Booking_charges_the_stays_price
                    Passed: BookingDeskTests.A_refused_booking_charges_nothing
                    Passed: BookingDeskTests.Checking_out_frees_the_room
                    Passed: BookingDeskTests.Leaving_by_noon_costs_nothing_more
                    Passed: BookingDeskTests.Leaving_after_noon_costs_1_gold_more
                    Passed: BookingDeskTests.The_register_matches_its_snapshot
                    ```
                    """,
                StarterCode = """
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    record Booking(string Guest, int Nights, DateTimeOffset LeaveBy);

                    class BookingDesk(int rooms, ILedger ledger, TimeProvider clock)
                    {
                        private readonly Booking?[] _rooms = new Booking?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int price = Stay.Price(nights);
                            int free = Array.IndexOf(_rooms, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            DateTimeOffset now = clock.GetUtcNow();
                            DateTimeOffset noon = new DateTimeOffset(now.Year, now.Month, now.Day, 12, 0, 0, TimeSpan.Zero);
                            _rooms[free] = new Booking(guest, nights, noon.AddDays(nights));
                            ledger.Charge(guest, price);
                            room = free + 1;
                            return true;
                        }

                        public bool IsFree(int room) => _rooms[room - 1] is null;

                        public void CheckOut(int room)
                        {
                            Booking? booking = _rooms[room - 1];
                            if (booking is not null && clock.GetUtcNow() > booking.LeaveBy)
                            {
                                ledger.Charge(booking.Guest, 1);
                            }

                            _rooms[room - 1] = null;
                        }
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }

                    public class BookingDeskTests
                    {
                        private readonly RecordingLedger _ledger = new RecordingLedger();
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 0, 0, TimeSpan.Zero));
                        private readonly BookingDesk _desk;

                        public BookingDeskTests()
                        {
                            _desk = new BookingDesk(3, _ledger, _clock);
                        }

                        [Fact]
                        public void The_first_guest_gets_room_1()
                        {
                            bool booked = _desk.TryBook("Ayla", 2, out int room);

                            Assert.True(booked);
                            Assert.Equal(1, room);
                        }

                        [Fact]
                        public void The_next_guest_gets_the_next_room()
                        {
                            _desk.TryBook("Ayla", 2, out _);

                            _desk.TryBook("Bram", 1, out int room);

                            Assert.Equal(2, room);
                        }

                        [Fact]
                        public void A_full_inn_refuses()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            bool booked = _desk.TryBook("Dain", 1, out int room);

                            Assert.False(booked);
                            Assert.Equal(0, room);
                        }

                        [Fact]
                        public void Booking_charges_the_stays_price()
                        {
                            _desk.TryBook("Ayla", 7, out _);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 6)", call);
                        }

                        [Fact]
                        public void A_refused_booking_charges_nothing()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            _desk.TryBook("Dain", 1, out _);

                            string[] expected = ["Charge(Ayla, 2)", "Charge(Bram, 1)", "Charge(Cora, 3)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }

                        [Fact]
                        public void Checking_out_frees_the_room()
                        {
                            _desk.TryBook("Ayla", 2, out int room);

                            _desk.CheckOut(room);

                            Assert.True(_desk.IsFree(room));
                        }

                        [Fact]
                        public void Leaving_by_noon_costs_nothing_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(17));

                            _desk.CheckOut(room);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 1)", call);
                        }

                        [Fact]
                        public void Leaving_after_noon_costs_1_gold_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(19));

                            _desk.CheckOut(room);

                            string[] expected = ["Charge(Ayla, 1)", "Charge(Ayla, 1)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    Passed: BookingDeskTests.The_first_guest_gets_room_1
                    Passed: BookingDeskTests.The_next_guest_gets_the_next_room
                    Passed: BookingDeskTests.A_full_inn_refuses
                    Passed: BookingDeskTests.Booking_charges_the_stays_price
                    Passed: BookingDeskTests.A_refused_booking_charges_nothing
                    Passed: BookingDeskTests.Checking_out_frees_the_room
                    Passed: BookingDeskTests.Leaving_by_noon_costs_nothing_more
                    Passed: BookingDeskTests.Leaving_after_noon_costs_1_gold_more
                    Passed: BookingDeskTests.The_register_matches_its_snapshot
                    """,
                MustContain = ["public string Register()", "string.Join(\"\\n\"", "\"\"\"", "The Wayfarer's Rest"],
                MustNotContain = ["AppendLine"],
                Hint = "A private static Describe(Booking? booking) can give back \"free\" for null, or the guest and nights, with night or nights picked by a ?:. Register adds a line for each room, numbered from 1.",
                Solution = """"
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    record Booking(string Guest, int Nights, DateTimeOffset LeaveBy);

                    class BookingDesk(int rooms, ILedger ledger, TimeProvider clock)
                    {
                        private readonly Booking?[] _rooms = new Booking?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int price = Stay.Price(nights);
                            int free = Array.IndexOf(_rooms, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            DateTimeOffset now = clock.GetUtcNow();
                            DateTimeOffset noon = new DateTimeOffset(now.Year, now.Month, now.Day, 12, 0, 0, TimeSpan.Zero);
                            _rooms[free] = new Booking(guest, nights, noon.AddDays(nights));
                            ledger.Charge(guest, price);
                            room = free + 1;
                            return true;
                        }

                        public bool IsFree(int room) => _rooms[room - 1] is null;

                        public void CheckOut(int room)
                        {
                            Booking? booking = _rooms[room - 1];
                            if (booking is not null && clock.GetUtcNow() > booking.LeaveBy)
                            {
                                ledger.Charge(booking.Guest, 1);
                            }

                            _rooms[room - 1] = null;
                        }

                        public string Register()
                        {
                            List<string> lines = ["The Wayfarer's Rest"];
                            for (int i = 0; i < _rooms.Length; i++)
                            {
                                lines.Add($"Room {i + 1}: {Describe(_rooms[i])}");
                            }

                            return string.Join("\n", lines);
                        }

                        private static string Describe(Booking? booking) => booking is null
                            ? "free"
                            : $"{booking.Guest}, {booking.Nights} {(booking.Nights == 1 ? "night" : "nights")}";
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }

                    public class BookingDeskTests
                    {
                        private readonly RecordingLedger _ledger = new RecordingLedger();
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 0, 0, TimeSpan.Zero));
                        private readonly BookingDesk _desk;

                        public BookingDeskTests()
                        {
                            _desk = new BookingDesk(3, _ledger, _clock);
                        }

                        [Fact]
                        public void The_first_guest_gets_room_1()
                        {
                            bool booked = _desk.TryBook("Ayla", 2, out int room);

                            Assert.True(booked);
                            Assert.Equal(1, room);
                        }

                        [Fact]
                        public void The_next_guest_gets_the_next_room()
                        {
                            _desk.TryBook("Ayla", 2, out _);

                            _desk.TryBook("Bram", 1, out int room);

                            Assert.Equal(2, room);
                        }

                        [Fact]
                        public void A_full_inn_refuses()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            bool booked = _desk.TryBook("Dain", 1, out int room);

                            Assert.False(booked);
                            Assert.Equal(0, room);
                        }

                        [Fact]
                        public void Booking_charges_the_stays_price()
                        {
                            _desk.TryBook("Ayla", 7, out _);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 6)", call);
                        }

                        [Fact]
                        public void A_refused_booking_charges_nothing()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            _desk.TryBook("Dain", 1, out _);

                            string[] expected = ["Charge(Ayla, 2)", "Charge(Bram, 1)", "Charge(Cora, 3)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }

                        [Fact]
                        public void Checking_out_frees_the_room()
                        {
                            _desk.TryBook("Ayla", 2, out int room);

                            _desk.CheckOut(room);

                            Assert.True(_desk.IsFree(room));
                        }

                        [Fact]
                        public void Leaving_by_noon_costs_nothing_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(17));

                            _desk.CheckOut(room);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 1)", call);
                        }

                        [Fact]
                        public void Leaving_after_noon_costs_1_gold_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(19));

                            _desk.CheckOut(room);

                            string[] expected = ["Charge(Ayla, 1)", "Charge(Ayla, 1)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }

                        [Fact]
                        public void The_register_matches_its_snapshot()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);

                            string text = _desk.Register();

                            string expected = """
                                The Wayfarer's Rest
                                Room 1: Ayla, 2 nights
                                Room 2: Bram, 1 night
                                Room 3: free
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.5.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the story, with the real ledger",
                Prompt = """
                    Every piece passes on its own. Now check that the desk and a real ledger fit. Write `Ledger`, which implements ILedger and keeps what each guest owes in a `Dictionary<string, int>`, with `Owed(string guest)`. Then an integration test, in a class of its own after the others, `InnStoryTests` with `A_late_guest_owes_for_the_stay_and_the_late_fee`: with a real Ledger and a FakeClock at 18:00 on 14 March 2026, Ayla books 2 nights, and checks out 44 hours later, at 14:00 on the 16th, so she owes 3:

                    ```text
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    Passed: BookingDeskTests.The_first_guest_gets_room_1
                    Passed: BookingDeskTests.The_next_guest_gets_the_next_room
                    Passed: BookingDeskTests.A_full_inn_refuses
                    Passed: BookingDeskTests.Booking_charges_the_stays_price
                    Passed: BookingDeskTests.A_refused_booking_charges_nothing
                    Passed: BookingDeskTests.Checking_out_frees_the_room
                    Passed: BookingDeskTests.Leaving_by_noon_costs_nothing_more
                    Passed: BookingDeskTests.Leaving_after_noon_costs_1_gold_more
                    Passed: BookingDeskTests.The_register_matches_its_snapshot
                    Passed: InnStoryTests.A_late_guest_owes_for_the_stay_and_the_late_fee
                    ```
                    """,
                StarterCode = """"
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    record Booking(string Guest, int Nights, DateTimeOffset LeaveBy);

                    class BookingDesk(int rooms, ILedger ledger, TimeProvider clock)
                    {
                        private readonly Booking?[] _rooms = new Booking?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int price = Stay.Price(nights);
                            int free = Array.IndexOf(_rooms, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            DateTimeOffset now = clock.GetUtcNow();
                            DateTimeOffset noon = new DateTimeOffset(now.Year, now.Month, now.Day, 12, 0, 0, TimeSpan.Zero);
                            _rooms[free] = new Booking(guest, nights, noon.AddDays(nights));
                            ledger.Charge(guest, price);
                            room = free + 1;
                            return true;
                        }

                        public bool IsFree(int room) => _rooms[room - 1] is null;

                        public void CheckOut(int room)
                        {
                            Booking? booking = _rooms[room - 1];
                            if (booking is not null && clock.GetUtcNow() > booking.LeaveBy)
                            {
                                ledger.Charge(booking.Guest, 1);
                            }

                            _rooms[room - 1] = null;
                        }

                        public string Register()
                        {
                            List<string> lines = ["The Wayfarer's Rest"];
                            for (int i = 0; i < _rooms.Length; i++)
                            {
                                lines.Add($"Room {i + 1}: {Describe(_rooms[i])}");
                            }

                            return string.Join("\n", lines);
                        }

                        private static string Describe(Booking? booking) => booking is null
                            ? "free"
                            : $"{booking.Guest}, {booking.Nights} {(booking.Nights == 1 ? "night" : "nights")}";
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }

                    public class BookingDeskTests
                    {
                        private readonly RecordingLedger _ledger = new RecordingLedger();
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 0, 0, TimeSpan.Zero));
                        private readonly BookingDesk _desk;

                        public BookingDeskTests()
                        {
                            _desk = new BookingDesk(3, _ledger, _clock);
                        }

                        [Fact]
                        public void The_first_guest_gets_room_1()
                        {
                            bool booked = _desk.TryBook("Ayla", 2, out int room);

                            Assert.True(booked);
                            Assert.Equal(1, room);
                        }

                        [Fact]
                        public void The_next_guest_gets_the_next_room()
                        {
                            _desk.TryBook("Ayla", 2, out _);

                            _desk.TryBook("Bram", 1, out int room);

                            Assert.Equal(2, room);
                        }

                        [Fact]
                        public void A_full_inn_refuses()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            bool booked = _desk.TryBook("Dain", 1, out int room);

                            Assert.False(booked);
                            Assert.Equal(0, room);
                        }

                        [Fact]
                        public void Booking_charges_the_stays_price()
                        {
                            _desk.TryBook("Ayla", 7, out _);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 6)", call);
                        }

                        [Fact]
                        public void A_refused_booking_charges_nothing()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            _desk.TryBook("Dain", 1, out _);

                            string[] expected = ["Charge(Ayla, 2)", "Charge(Bram, 1)", "Charge(Cora, 3)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }

                        [Fact]
                        public void Checking_out_frees_the_room()
                        {
                            _desk.TryBook("Ayla", 2, out int room);

                            _desk.CheckOut(room);

                            Assert.True(_desk.IsFree(room));
                        }

                        [Fact]
                        public void Leaving_by_noon_costs_nothing_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(17));

                            _desk.CheckOut(room);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 1)", call);
                        }

                        [Fact]
                        public void Leaving_after_noon_costs_1_gold_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(19));

                            _desk.CheckOut(room);

                            string[] expected = ["Charge(Ayla, 1)", "Charge(Ayla, 1)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }

                        [Fact]
                        public void The_register_matches_its_snapshot()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);

                            string text = _desk.Register();

                            string expected = """
                                The Wayfarer's Rest
                                Room 1: Ayla, 2 nights
                                Room 2: Bram, 1 night
                                Room 3: free
                                """;
                            Assert.Equal(expected, text);
                        }
                    }
                    """",
                ExpectedOutput = """
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    Passed: BookingDeskTests.The_first_guest_gets_room_1
                    Passed: BookingDeskTests.The_next_guest_gets_the_next_room
                    Passed: BookingDeskTests.A_full_inn_refuses
                    Passed: BookingDeskTests.Booking_charges_the_stays_price
                    Passed: BookingDeskTests.A_refused_booking_charges_nothing
                    Passed: BookingDeskTests.Checking_out_frees_the_room
                    Passed: BookingDeskTests.Leaving_by_noon_costs_nothing_more
                    Passed: BookingDeskTests.Leaving_after_noon_costs_1_gold_more
                    Passed: BookingDeskTests.The_register_matches_its_snapshot
                    Passed: InnStoryTests.A_late_guest_owes_for_the_stay_and_the_late_fee
                    """,
                MustContain = ["class Ledger : ILedger", "public class InnStoryTests", "new Ledger()", "ledger.Owed(\"Ayla\")"],
                Hint = "Ledger's Charge adds to what's owed: _owed[guest] = Owed(guest) + gold;. The story makes its own desk, clock and ledger, because it doesn't use the mock.",
                Solution = """"
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class Ledger : ILedger
                    {
                        private readonly Dictionary<string, int> _owed = new Dictionary<string, int>();

                        public void Charge(string guest, int gold) => _owed[guest] = Owed(guest) + gold;

                        public int Owed(string guest) => _owed.TryGetValue(guest, out int gold) ? gold : 0;
                    }

                    record Booking(string Guest, int Nights, DateTimeOffset LeaveBy);

                    class BookingDesk(int rooms, ILedger ledger, TimeProvider clock)
                    {
                        private readonly Booking?[] _rooms = new Booking?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int price = Stay.Price(nights);
                            int free = Array.IndexOf(_rooms, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            DateTimeOffset now = clock.GetUtcNow();
                            DateTimeOffset noon = new DateTimeOffset(now.Year, now.Month, now.Day, 12, 0, 0, TimeSpan.Zero);
                            _rooms[free] = new Booking(guest, nights, noon.AddDays(nights));
                            ledger.Charge(guest, price);
                            room = free + 1;
                            return true;
                        }

                        public bool IsFree(int room) => _rooms[room - 1] is null;

                        public void CheckOut(int room)
                        {
                            Booking? booking = _rooms[room - 1];
                            if (booking is not null && clock.GetUtcNow() > booking.LeaveBy)
                            {
                                ledger.Charge(booking.Guest, 1);
                            }

                            _rooms[room - 1] = null;
                        }

                        public string Register()
                        {
                            List<string> lines = ["The Wayfarer's Rest"];
                            for (int i = 0; i < _rooms.Length; i++)
                            {
                                lines.Add($"Room {i + 1}: {Describe(_rooms[i])}");
                            }

                            return string.Join("\n", lines);
                        }

                        private static string Describe(Booking? booking) => booking is null
                            ? "free"
                            : $"{booking.Guest}, {booking.Nights} {(booking.Nights == 1 ? "night" : "nights")}";
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }

                    public class BookingDeskTests
                    {
                        private readonly RecordingLedger _ledger = new RecordingLedger();
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 0, 0, TimeSpan.Zero));
                        private readonly BookingDesk _desk;

                        public BookingDeskTests()
                        {
                            _desk = new BookingDesk(3, _ledger, _clock);
                        }

                        [Fact]
                        public void The_first_guest_gets_room_1()
                        {
                            bool booked = _desk.TryBook("Ayla", 2, out int room);

                            Assert.True(booked);
                            Assert.Equal(1, room);
                        }

                        [Fact]
                        public void The_next_guest_gets_the_next_room()
                        {
                            _desk.TryBook("Ayla", 2, out _);

                            _desk.TryBook("Bram", 1, out int room);

                            Assert.Equal(2, room);
                        }

                        [Fact]
                        public void A_full_inn_refuses()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            bool booked = _desk.TryBook("Dain", 1, out int room);

                            Assert.False(booked);
                            Assert.Equal(0, room);
                        }

                        [Fact]
                        public void Booking_charges_the_stays_price()
                        {
                            _desk.TryBook("Ayla", 7, out _);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 6)", call);
                        }

                        [Fact]
                        public void A_refused_booking_charges_nothing()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            _desk.TryBook("Dain", 1, out _);

                            string[] expected = ["Charge(Ayla, 2)", "Charge(Bram, 1)", "Charge(Cora, 3)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }

                        [Fact]
                        public void Checking_out_frees_the_room()
                        {
                            _desk.TryBook("Ayla", 2, out int room);

                            _desk.CheckOut(room);

                            Assert.True(_desk.IsFree(room));
                        }

                        [Fact]
                        public void Leaving_by_noon_costs_nothing_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(17));

                            _desk.CheckOut(room);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 1)", call);
                        }

                        [Fact]
                        public void Leaving_after_noon_costs_1_gold_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(19));

                            _desk.CheckOut(room);

                            string[] expected = ["Charge(Ayla, 1)", "Charge(Ayla, 1)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }

                        [Fact]
                        public void The_register_matches_its_snapshot()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);

                            string text = _desk.Register();

                            string expected = """
                                The Wayfarer's Rest
                                Room 1: Ayla, 2 nights
                                Room 2: Bram, 1 night
                                Room 3: free
                                """;
                            Assert.Equal(expected, text);
                        }
                    }

                    public class InnStoryTests
                    {
                        [Fact]
                        public void A_late_guest_owes_for_the_stay_and_the_late_fee()
                        {
                            Ledger ledger = new Ledger();
                            FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 0, 0, TimeSpan.Zero));
                            BookingDesk desk = new BookingDesk(3, ledger, clock);
                            desk.TryBook("Ayla", 2, out int room);
                            clock.Advance(TimeSpan.FromHours(44));

                            desk.CheckOut(room);

                            Assert.Equal(3, ledger.Owed("Ayla"));
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.5.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the bug report",
                Prompt = """
                    A tester writes: "I checked out of room 3 when nobody was in it, and the desk said nothing." Checking out of a free room is a bug in the caller, and should be refused with an InvalidOperationException. Write the regression test first, `Checking_out_of_a_free_room_is_refused`, after the check-out tests in BookingDeskTests: `_desk.CheckOut(3)` on a new desk. Run it, and see it fail: `Actual: nothing was thrown`. Then make CheckOut refuse, and run everything. The finished project's report:

                    ```text
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    Passed: BookingDeskTests.The_first_guest_gets_room_1
                    Passed: BookingDeskTests.The_next_guest_gets_the_next_room
                    Passed: BookingDeskTests.A_full_inn_refuses
                    Passed: BookingDeskTests.Booking_charges_the_stays_price
                    Passed: BookingDeskTests.A_refused_booking_charges_nothing
                    Passed: BookingDeskTests.Checking_out_frees_the_room
                    Passed: BookingDeskTests.Leaving_by_noon_costs_nothing_more
                    Passed: BookingDeskTests.Leaving_after_noon_costs_1_gold_more
                    Passed: BookingDeskTests.Checking_out_of_a_free_room_is_refused
                    Passed: BookingDeskTests.The_register_matches_its_snapshot
                    Passed: InnStoryTests.A_late_guest_owes_for_the_stay_and_the_late_fee
                    ```
                    """,
                StarterCode = """"
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class Ledger : ILedger
                    {
                        private readonly Dictionary<string, int> _owed = new Dictionary<string, int>();

                        public void Charge(string guest, int gold) => _owed[guest] = Owed(guest) + gold;

                        public int Owed(string guest) => _owed.TryGetValue(guest, out int gold) ? gold : 0;
                    }

                    record Booking(string Guest, int Nights, DateTimeOffset LeaveBy);

                    class BookingDesk(int rooms, ILedger ledger, TimeProvider clock)
                    {
                        private readonly Booking?[] _rooms = new Booking?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int price = Stay.Price(nights);
                            int free = Array.IndexOf(_rooms, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            DateTimeOffset now = clock.GetUtcNow();
                            DateTimeOffset noon = new DateTimeOffset(now.Year, now.Month, now.Day, 12, 0, 0, TimeSpan.Zero);
                            _rooms[free] = new Booking(guest, nights, noon.AddDays(nights));
                            ledger.Charge(guest, price);
                            room = free + 1;
                            return true;
                        }

                        public bool IsFree(int room) => _rooms[room - 1] is null;

                        public void CheckOut(int room)
                        {
                            Booking? booking = _rooms[room - 1];
                            if (booking is not null && clock.GetUtcNow() > booking.LeaveBy)
                            {
                                ledger.Charge(booking.Guest, 1);
                            }

                            _rooms[room - 1] = null;
                        }

                        public string Register()
                        {
                            List<string> lines = ["The Wayfarer's Rest"];
                            for (int i = 0; i < _rooms.Length; i++)
                            {
                                lines.Add($"Room {i + 1}: {Describe(_rooms[i])}");
                            }

                            return string.Join("\n", lines);
                        }

                        private static string Describe(Booking? booking) => booking is null
                            ? "free"
                            : $"{booking.Guest}, {booking.Nights} {(booking.Nights == 1 ? "night" : "nights")}";
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }

                    public class BookingDeskTests
                    {
                        private readonly RecordingLedger _ledger = new RecordingLedger();
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 0, 0, TimeSpan.Zero));
                        private readonly BookingDesk _desk;

                        public BookingDeskTests()
                        {
                            _desk = new BookingDesk(3, _ledger, _clock);
                        }

                        [Fact]
                        public void The_first_guest_gets_room_1()
                        {
                            bool booked = _desk.TryBook("Ayla", 2, out int room);

                            Assert.True(booked);
                            Assert.Equal(1, room);
                        }

                        [Fact]
                        public void The_next_guest_gets_the_next_room()
                        {
                            _desk.TryBook("Ayla", 2, out _);

                            _desk.TryBook("Bram", 1, out int room);

                            Assert.Equal(2, room);
                        }

                        [Fact]
                        public void A_full_inn_refuses()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            bool booked = _desk.TryBook("Dain", 1, out int room);

                            Assert.False(booked);
                            Assert.Equal(0, room);
                        }

                        [Fact]
                        public void Booking_charges_the_stays_price()
                        {
                            _desk.TryBook("Ayla", 7, out _);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 6)", call);
                        }

                        [Fact]
                        public void A_refused_booking_charges_nothing()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            _desk.TryBook("Dain", 1, out _);

                            string[] expected = ["Charge(Ayla, 2)", "Charge(Bram, 1)", "Charge(Cora, 3)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }

                        [Fact]
                        public void Checking_out_frees_the_room()
                        {
                            _desk.TryBook("Ayla", 2, out int room);

                            _desk.CheckOut(room);

                            Assert.True(_desk.IsFree(room));
                        }

                        [Fact]
                        public void Leaving_by_noon_costs_nothing_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(17));

                            _desk.CheckOut(room);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 1)", call);
                        }

                        [Fact]
                        public void Leaving_after_noon_costs_1_gold_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(19));

                            _desk.CheckOut(room);

                            string[] expected = ["Charge(Ayla, 1)", "Charge(Ayla, 1)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }

                        [Fact]
                        public void The_register_matches_its_snapshot()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);

                            string text = _desk.Register();

                            string expected = """
                                The Wayfarer's Rest
                                Room 1: Ayla, 2 nights
                                Room 2: Bram, 1 night
                                Room 3: free
                                """;
                            Assert.Equal(expected, text);
                        }
                    }

                    public class InnStoryTests
                    {
                        [Fact]
                        public void A_late_guest_owes_for_the_stay_and_the_late_fee()
                        {
                            Ledger ledger = new Ledger();
                            FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 0, 0, TimeSpan.Zero));
                            BookingDesk desk = new BookingDesk(3, ledger, clock);
                            desk.TryBook("Ayla", 2, out int room);
                            clock.Advance(TimeSpan.FromHours(44));

                            desk.CheckOut(room);

                            Assert.Equal(3, ledger.Owed("Ayla"));
                        }
                    }
                    """",
                ExpectedOutput = """
                    Passed: StayTests.Every_seventh_night_is_free(1, 1)
                    Passed: StayTests.Every_seventh_night_is_free(6, 6)
                    Passed: StayTests.Every_seventh_night_is_free(7, 6)
                    Passed: StayTests.Every_seventh_night_is_free(14, 12)
                    Passed: StayTests.A_stay_of_no_nights_is_refused
                    Passed: BookingDeskTests.The_first_guest_gets_room_1
                    Passed: BookingDeskTests.The_next_guest_gets_the_next_room
                    Passed: BookingDeskTests.A_full_inn_refuses
                    Passed: BookingDeskTests.Booking_charges_the_stays_price
                    Passed: BookingDeskTests.A_refused_booking_charges_nothing
                    Passed: BookingDeskTests.Checking_out_frees_the_room
                    Passed: BookingDeskTests.Leaving_by_noon_costs_nothing_more
                    Passed: BookingDeskTests.Leaving_after_noon_costs_1_gold_more
                    Passed: BookingDeskTests.Checking_out_of_a_free_room_is_refused
                    Passed: BookingDeskTests.The_register_matches_its_snapshot
                    Passed: InnStoryTests.A_late_guest_owes_for_the_stay_and_the_late_fee
                    """,
                MustContain = ["Checking_out_of_a_free_room_is_refused", "throw new InvalidOperationException(", "Assert.Throws<InvalidOperationException>(() => _desk.CheckOut(3))"],
                Hint = "_rooms[room - 1] ?? throw new InvalidOperationException(...) gives back the booking, or refuses at once when the room is empty. Then booking can't be null, and the is not null check can go.",
                Solution = """"
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    class Ledger : ILedger
                    {
                        private readonly Dictionary<string, int> _owed = new Dictionary<string, int>();

                        public void Charge(string guest, int gold) => _owed[guest] = Owed(guest) + gold;

                        public int Owed(string guest) => _owed.TryGetValue(guest, out int gold) ? gold : 0;
                    }

                    record Booking(string Guest, int Nights, DateTimeOffset LeaveBy);

                    class BookingDesk(int rooms, ILedger ledger, TimeProvider clock)
                    {
                        private readonly Booking?[] _rooms = new Booking?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int price = Stay.Price(nights);
                            int free = Array.IndexOf(_rooms, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            DateTimeOffset now = clock.GetUtcNow();
                            DateTimeOffset noon = new DateTimeOffset(now.Year, now.Month, now.Day, 12, 0, 0, TimeSpan.Zero);
                            _rooms[free] = new Booking(guest, nights, noon.AddDays(nights));
                            ledger.Charge(guest, price);
                            room = free + 1;
                            return true;
                        }

                        public bool IsFree(int room) => _rooms[room - 1] is null;

                        public void CheckOut(int room)
                        {
                            Booking booking = _rooms[room - 1] ?? throw new InvalidOperationException($"Room {room} is already free.");
                            if (clock.GetUtcNow() > booking.LeaveBy)
                            {
                                ledger.Charge(booking.Guest, 1);
                            }

                            _rooms[room - 1] = null;
                        }

                        public string Register()
                        {
                            List<string> lines = ["The Wayfarer's Rest"];
                            for (int i = 0; i < _rooms.Length; i++)
                            {
                                lines.Add($"Room {i + 1}: {Describe(_rooms[i])}");
                            }

                            return string.Join("\n", lines);
                        }

                        private static string Describe(Booking? booking) => booking is null
                            ? "free"
                            : $"{booking.Guest}, {booking.Nights} {(booking.Nights == 1 ? "night" : "nights")}";
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    public class StayTests
                    {
                        [Theory]
                        [InlineData(1, 1)]
                        [InlineData(6, 6)]
                        [InlineData(7, 6)]
                        [InlineData(14, 12)]
                        public void Every_seventh_night_is_free(int nights, int gold)
                        {
                            Assert.Equal(gold, Stay.Price(nights));
                        }

                        [Fact]
                        public void A_stay_of_no_nights_is_refused()
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Stay.Price(0));
                        }
                    }

                    public class BookingDeskTests
                    {
                        private readonly RecordingLedger _ledger = new RecordingLedger();
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 0, 0, TimeSpan.Zero));
                        private readonly BookingDesk _desk;

                        public BookingDeskTests()
                        {
                            _desk = new BookingDesk(3, _ledger, _clock);
                        }

                        [Fact]
                        public void The_first_guest_gets_room_1()
                        {
                            bool booked = _desk.TryBook("Ayla", 2, out int room);

                            Assert.True(booked);
                            Assert.Equal(1, room);
                        }

                        [Fact]
                        public void The_next_guest_gets_the_next_room()
                        {
                            _desk.TryBook("Ayla", 2, out _);

                            _desk.TryBook("Bram", 1, out int room);

                            Assert.Equal(2, room);
                        }

                        [Fact]
                        public void A_full_inn_refuses()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            bool booked = _desk.TryBook("Dain", 1, out int room);

                            Assert.False(booked);
                            Assert.Equal(0, room);
                        }

                        [Fact]
                        public void Booking_charges_the_stays_price()
                        {
                            _desk.TryBook("Ayla", 7, out _);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 6)", call);
                        }

                        [Fact]
                        public void A_refused_booking_charges_nothing()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);
                            _desk.TryBook("Cora", 3, out _);

                            _desk.TryBook("Dain", 1, out _);

                            string[] expected = ["Charge(Ayla, 2)", "Charge(Bram, 1)", "Charge(Cora, 3)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }

                        [Fact]
                        public void Checking_out_frees_the_room()
                        {
                            _desk.TryBook("Ayla", 2, out int room);

                            _desk.CheckOut(room);

                            Assert.True(_desk.IsFree(room));
                        }

                        [Fact]
                        public void Leaving_by_noon_costs_nothing_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(17));

                            _desk.CheckOut(room);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 1)", call);
                        }

                        [Fact]
                        public void Leaving_after_noon_costs_1_gold_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(19));

                            _desk.CheckOut(room);

                            string[] expected = ["Charge(Ayla, 1)", "Charge(Ayla, 1)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }

                        [Fact]
                        public void Checking_out_of_a_free_room_is_refused()
                        {
                            Assert.Throws<InvalidOperationException>(() => _desk.CheckOut(3));
                        }

                        [Fact]
                        public void The_register_matches_its_snapshot()
                        {
                            _desk.TryBook("Ayla", 2, out _);
                            _desk.TryBook("Bram", 1, out _);

                            string text = _desk.Register();

                            string expected = """
                                The Wayfarer's Rest
                                Room 1: Ayla, 2 nights
                                Room 2: Bram, 1 night
                                Room 3: free
                                """;
                            Assert.Equal(expected, text);
                        }
                    }

                    public class InnStoryTests
                    {
                        [Fact]
                        public void A_late_guest_owes_for_the_stay_and_the_late_fee()
                        {
                            Ledger ledger = new Ledger();
                            FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 0, 0, TimeSpan.Zero));
                            BookingDesk desk = new BookingDesk(3, ledger, clock);
                            desk.TryBook("Ayla", 2, out int room);
                            clock.Advance(TimeSpan.FromHours(44));

                            desk.CheckOut(room);

                            Assert.Equal(3, ledger.Owed("Ayla"));
                        }
                    }
                    """",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.5.10.d1",
                Prompt = """
                    A stay should end at noon on the day after its last night, but a guest who left at 13:00 wasn't charged the late fee:

                    ```text
                    Passed: BookingDeskTests.Leaving_by_noon_costs_nothing_more
                    Failed: BookingDeskTests.Leaving_after_noon_costs_1_gold_more
                        Assert.Equal() failed
                        Expected: ["Charge(Ayla, 1)", "Charge(Ayla, 1)"]
                        Actual:   ["Charge(Ayla, 1)"]
                    ```

                    Look at how TryBook works out when the stay ends. Fix it, so the report says:

                    ```text
                    Passed: BookingDeskTests.Leaving_by_noon_costs_nothing_more
                    Passed: BookingDeskTests.Leaving_after_noon_costs_1_gold_more
                    ```
                    """,
                BrokenCode = """
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    record Booking(string Guest, int Nights, DateTimeOffset LeaveBy);

                    class BookingDesk(int rooms, ILedger ledger, TimeProvider clock)
                    {
                        private readonly Booking?[] _rooms = new Booking?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int price = Stay.Price(nights);
                            int free = Array.IndexOf(_rooms, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            DateTimeOffset now = clock.GetUtcNow();
                            _rooms[free] = new Booking(guest, nights, now.AddDays(nights));
                            ledger.Charge(guest, price);
                            room = free + 1;
                            return true;
                        }

                        public void CheckOut(int room)
                        {
                            Booking booking = _rooms[room - 1] ?? throw new InvalidOperationException($"Room {room} is already free.");
                            if (clock.GetUtcNow() > booking.LeaveBy)
                            {
                                ledger.Charge(booking.Guest, 1);
                            }

                            _rooms[room - 1] = null;
                        }
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    public class BookingDeskTests
                    {
                        private readonly RecordingLedger _ledger = new RecordingLedger();
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 0, 0, TimeSpan.Zero));
                        private readonly BookingDesk _desk;

                        public BookingDeskTests()
                        {
                            _desk = new BookingDesk(3, _ledger, _clock);
                        }

                        [Fact]
                        public void Leaving_by_noon_costs_nothing_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(17));

                            _desk.CheckOut(room);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 1)", call);
                        }

                        [Fact]
                        public void Leaving_after_noon_costs_1_gold_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(19));

                            _desk.CheckOut(room);

                            string[] expected = ["Charge(Ayla, 1)", "Charge(Ayla, 1)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: BookingDeskTests.Leaving_by_noon_costs_nothing_more
                    Passed: BookingDeskTests.Leaving_after_noon_costs_1_gold_more
                    """,
                Hint = "now.AddDays(nights) ends the stay at 18:00 the next day, the time Ayla booked. It should end at noon: make noon on today's date first, then add the nights.",
                Solution = """
                    // The Wayfarer's Rest: the booking desk, built test first
                    using Xunit;

                    static class Stay
                    {
                        public static int Price(int nights)
                        {
                            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nights);
                            return nights - nights / 7;
                        }
                    }

                    interface ILedger
                    {
                        void Charge(string guest, int gold);
                    }

                    record Booking(string Guest, int Nights, DateTimeOffset LeaveBy);

                    class BookingDesk(int rooms, ILedger ledger, TimeProvider clock)
                    {
                        private readonly Booking?[] _rooms = new Booking?[rooms];

                        public bool TryBook(string guest, int nights, out int room)
                        {
                            int price = Stay.Price(nights);
                            int free = Array.IndexOf(_rooms, null);
                            if (free == -1)
                            {
                                room = 0;
                                return false;
                            }

                            DateTimeOffset now = clock.GetUtcNow();
                            DateTimeOffset noon = new DateTimeOffset(now.Year, now.Month, now.Day, 12, 0, 0, TimeSpan.Zero);
                            _rooms[free] = new Booking(guest, nights, noon.AddDays(nights));
                            ledger.Charge(guest, price);
                            room = free + 1;
                            return true;
                        }

                        public void CheckOut(int room)
                        {
                            Booking booking = _rooms[room - 1] ?? throw new InvalidOperationException($"Room {room} is already free.");
                            if (clock.GetUtcNow() > booking.LeaveBy)
                            {
                                ledger.Charge(booking.Guest, 1);
                            }

                            _rooms[room - 1] = null;
                        }
                    }

                    class RecordingLedger : ILedger
                    {
                        public List<string> Calls { get; } = [];

                        public void Charge(string guest, int gold) => Calls.Add($"Charge({guest}, {gold})");
                    }

                    class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    public class BookingDeskTests
                    {
                        private readonly RecordingLedger _ledger = new RecordingLedger();
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 0, 0, TimeSpan.Zero));
                        private readonly BookingDesk _desk;

                        public BookingDeskTests()
                        {
                            _desk = new BookingDesk(3, _ledger, _clock);
                        }

                        [Fact]
                        public void Leaving_by_noon_costs_nothing_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(17));

                            _desk.CheckOut(room);

                            string call = Assert.Single(_ledger.Calls);
                            Assert.Equal("Charge(Ayla, 1)", call);
                        }

                        [Fact]
                        public void Leaving_after_noon_costs_1_gold_more()
                        {
                            _desk.TryBook("Ayla", 1, out int room);
                            _clock.Advance(TimeSpan.FromHours(19));

                            _desk.CheckOut(room);

                            string[] expected = ["Charge(Ayla, 1)", "Charge(Ayla, 1)"];
                            Assert.Equal(expected, _ledger.Calls);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does the booking desk take an ILedger in its constructor instead of making a Ledger itself?",
                null,
                ["So tests can hand it a mock, and the game the real ledger", "Because a desk can't make objects", "So the desk runs faster", "Because ILedger is shorter to type"],
                0,
                "Dependency injection: the desk says what it needs, and whoever makes it chooses which one."),
            new QuizQuestion(
                "Why are the late-fee rules tested with a fake clock?",
                null,
                ["So the tests are deterministic: the clock says 11:00 or 13:00 exactly when the test needs it", "Because TimeProvider.System doesn't work in tests", "So the tests wait for noon", "Because the fake clock is faster than the real one"],
                0,
                "With the real clock, the same test would pass or fail depending on the hour it ran."),
            new QuizQuestion(
                "Every BookingDeskTests test passes with the mock ledger. What does step 7's story test add?",
                null,
                ["It checks that the desk and the real ledger fit together", "Nothing: it repeats the unit tests", "It checks the mock", "It makes the tests run faster"],
                0,
                "A mock only checks what the desk's author assumed the ledger wanted. The integration test checks the assumption."),
            new QuizQuestion(
                "Step 5 changed how the desk keeps its rooms. What made that safe?",
                null,
                ["The tests from steps 3 and 4, run after the change, proved the old behaviour still worked", "Records can't have bugs", "The compiler checks behaviour", "Nothing: it was a risk"],
                0,
                "Refactoring while green, with tests that check what the desk does rather than how, means a broken behaviour turns a test red at once."),
            new QuizQuestion(
                "Why is the bug report turned into a test before CheckOut is fixed?",
                null,
                ["Seeing it fail proves it catches the bug, and afterwards it stops the bug coming back", "Tests must always be longer than fixes", "So the fix can be skipped", "It doesn't matter which comes first"],
                0,
                "It's a regression test, and in TDD every change starts red."),
        ],
        RecapCards =
        [
            new RecapCard("4.5.10.c1", "How do you build a class test first?", "Write a test list, then go round red, green, refactor for each line: a failing test, just enough code, then tidy, running every test each time."),
            new RecapCard("4.5.10.c2", "Which doubles did the booking desk need, and why?", "A mock ledger, because a charge is a call to another object, and a fake clock, because check-out depends on the time. Both are handed in through the constructor."),
            new RecapCard("4.5.10.c3", "What does each kind of test in the project check?", "Unit tests pin down each rule, the snapshot checks the register's whole layout, and the story test checks that the desk and the real ledger fit."),
        ],
    };
}
