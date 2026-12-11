namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 6.3, Game maths: the numbers under Emberfall's rules and screens, for someone who has finished Parts 1 to 5 and
/// units 6.1 and 6.2. Whole numbers for what's counted and floats for what's measured, turned one into the other with
/// Mathf.RoundToInt, FloorToInt and CeilToInt, whose halves go to the even neighbour as Unity's docs say, like Math.Round
/// (lesson 1.10.8), with FloorToInt against a cast for negatives; grids and coordinates with Vector2Int (x across, y up,
/// as Unity counts), a grid kept as grid[x, y] and printed from the top row down, and the index y * width + x and back;
/// Manhattan, Chebyshev and straight-line distance, with Vector2Int.Distance and sqrMagnitude, and neighbours in four and
/// eight directions; Mathf.Lerp, InverseLerp and LerpUnclamped, with Unity's clamping; easing with t * t, 1 - (1 - t) *
/// (1 - t) and Mathf.SmoothStep, a bar filled over a few frames by a coroutine, and AnimationCurve in words and at the PC
/// only, as Sharpen hasn't got it; growth curves (straight, squared, doubling and gentler rates) printed as tables, with
/// Emberfall's health line and its experience growing a tenth a level, rounded to the nearest 5; and Clamp01, Repeat
/// (negatives wrap round, unlike %), PingPong and remapping with InverseLerp and Lerp. It ends with Emberfall's level-up
/// table: experience, totals, health and training fees by level, rounded and clamped, with their formulas tested, shown
/// five levels at a time on a paged screen, built in Emberfall and committed.
///
/// Mathf, Vector2Int and AnimationCurve are Unity's, so the rules never use them: rules in namespace Emberfall.Rules
/// round with Math and doubles and a cast, take coordinates as two ints, write their own Lerp, InverseLerp, Remap and
/// wrap, and keep to C# 9 without nullable annotations, collection expressions or records, so the same code works in
/// Unity; rules-only programs print with Console.WriteLine. Easing is for how things look, so it stays in scripts. Every
/// checked float is chosen so no rounding, formatting or comparison lands on a tie, worked out step by step in single
/// precision as Sharpen Engine's Mathf does; Math.Pow is only rounded where its answer is far from a tie, which is why
/// the experience curve rounds to the nearest 5. Bars that move over frames count frames in coroutines, never float time
/// sums. Lessons practise at the PC in Practice's Game Maths scene and its Rules, Game and Tests folders; the project does
/// the real work in Emberfall. Unity code in PC tasks keeps to C# 9, uses private serialized fields where the phone's
/// set-up lines set public ones, and logs whole numbers or labels rather than floats wherever the text is checked, since
/// a PC set to another language may write a decimal comma.
/// </summary>
internal static class Unit_6_3
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WholeNumbersOrDecimals(),
        GridsAndCoordinates(),
        DistancesOnAGrid(),
        LerpAndInverseLerp(),
        EasingSmoothStartsAndStops(),
        GrowthCurves(),
        ClampingWrappingAndRemapping(),
        ProjectTheLevelUpTable(),
    ];

    private static LessonContent WholeNumbersOrDecimals() => new()
    {
        LessonId = "6.3.1",
        Concept = """
            Some numbers in a game are counted, and some are measured. Health, gold, arrows and levels are counted: nobody has half a coin or level 4.7. Time, speed and fractions, such as a quarter of your health, are measured, and can fall anywhere in between. Count with an int; measure with a float. Where a measured amount turns into a counted one, round it, and choose which way: `Mathf.RoundToInt` to the nearest, `Mathf.FloorToInt` down, or `Mathf.CeilToInt` up.

            **Why you'd want it.** A potion heals a quarter of Ayla's 90 health: 22.5. Her coat turns aside 30% of a bite. Health has to stay whole, so something must decide between 22 and 23. If one script rounds down and another rounds to the nearest, by accident, the game's numbers stop adding up and nobody can balance it.

            Think of a miller and a baker. The miller weighs flour, 2.4 kilograms of it, but the baker sells loaves, and nobody buys 2.4 loaves. Weighing gives a decimal; counting gives a whole number. Between the scales and the shop, someone decides what 2.4 loaves' worth of flour makes.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Ayla").AddComponent<Potion>();
            Application.Run();

            public class Potion : MonoBehaviour
            {
                void Start()
                {
                    int maxHealth = 90;
                    float heal = maxHealth * 0.25f;
                    Debug.Log($"A quarter of {maxHealth} is {heal}.");
                    Debug.Log($"Nearest: {Mathf.RoundToInt(heal)}");
                    Debug.Log($"Down: {Mathf.FloorToInt(heal)}");
                    Debug.Log($"Up: {Mathf.CeilToInt(heal)}");
                }
            }
            ```

            ```text
            A quarter of 90 is 22.5.
            Nearest: 22
            Down: 22
            Up: 23
            ```

            **Piece by piece:**

            - `int maxHealth = 90;` is counted, so it's an int.
            - `maxHealth * 0.25f` is an int times a float, which gives a float (lesson 1.11.3): 22.5. The f makes 0.25 a float (lesson 1.10.5).
            - `Mathf.RoundToInt(heal)` gives back the nearest whole number, as an int. `FloorToInt` rounds down and `CeilToInt` rounds up. Mathf is Unity's maths class, the one with Clamp, Min and Max (lesson 5.5.5).

            **Halves go to the even number.** 22.5 is exactly halfway, so RoundToInt needs a rule, and it's the one Math.Round uses (lesson 1.10.8): a half goes to the even neighbour. Unity's docs say so: 10.5 gives 10, and 11.5 gives 12. Mathf has no MidpointRounding to choose another way.

            **Round or RoundToInt.** `Mathf.Round`, `Mathf.Floor` and `Mathf.Ceil` do the same, but give the answer back as a float. When the answer is counted, use the ones that end in ToInt: they give an int.

            **Down isn't the same as a cast.** A cast, `(int)heal` (lesson 1.11.4), drops the fraction. For negative numbers that moves up, not down: `(int)(-2.5f)` is -2, but `Mathf.FloorToInt(-2.5f)` is -3. When a rule says rounded down, write FloorToInt.

            **In the rules, Math.** Mathf is Unity's, and Emberfall's rules have No Engine References (lesson 5.10.3), so a rule that says Mathf stops with **CS0103**. The rules use Math, with doubles, as Part 1 did: `(int)Math.Round(x)`, `(int)Math.Floor(x)` and `(int)Math.Ceiling(x)`. Math.Round can also take `MidpointRounding.AwayFromZero`, for a rule that sends halves up.

            **Round once, when it becomes counted.** Keep health an int. Work the fraction out as a float or a double, and round it once, at the moment it becomes health.

            **The rules:**

            1. Counted things are ints: health, gold, levels, arrows. Measured things are floats: time, speed, fractions.
            2. Turning a float into an int is a choice: RoundToInt to the nearest, FloorToInt down, CeilToInt up.
            3. RoundToInt sends a half to the even neighbour.
            4. Use the ToInt methods when you want an int; Round, Floor and Ceil give a float.
            5. In the rules, use Math with doubles, and a cast.

            **Common mistakes:**

            - `int heal = maxHealth * 0.25f;` is **CS0266**, Cannot implicitly convert type 'float' to 'int'. Round it on purpose instead.
            - `int heal = Mathf.Round(x);` is **CS0266** too: Round gives back a float. Use RoundToInt.
            - `maxHealth / 4` with two ints is integer division (lesson 1.10.1): 90 / 4 is 22, and the half is quietly dropped.
            - Expecting `Mathf.RoundToInt(22.5f)` to be 23.
            - Mathf in the rules: **CS0103**, The name 'Mathf' does not exist in the current context.
            """,
        UnderTheHood = """
            **Why not floats for everything?** A float keeps about seven digits. Every whole number up to 16,777,216 fits in one exactly, but past that a float skips some: 16,777,217 stored in a float becomes 16,777,216. A rich hero's gold kept as a float would quietly lose coins. An int holds every whole number up to 2,147,483,647 exactly (lesson 1.10.4).

            **Fractions aren't exact either.** 0.1f is a hair away from a tenth (lesson 1.10.6). Health counted in floats ends up a hair away from where it should be, and `health == 0` may never be true for a wolf that's plainly dead. Ints compare exactly, so whatever the player counts stays an int.

            **Why Unity uses floats.** Unity's positions, Time.time and Mathf all work in float, which takes half the memory of a double and is plenty for how far a sword swings or how long a fuse burns. Emberfall's rules are plain C#, so they use double, the type Math is made for, and their sums drift even less.

            **Why halves go to even.** Rounding every half up makes totals creep upwards; sending halves to the even neighbour sends half of them each way, so long sums stay fair (lesson 1.10.8). For one number shown to the player, people expect halves to go up, so a rule that shows its numbers can choose AwayFromZero.
            """,
        Examples =
        [
            new WorkedExample(
                "A quarter heal",
                """
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<Potion>();
                Application.Run();

                public class Potion : MonoBehaviour
                {
                    void Start()
                    {
                        int maxHealth = 90;
                        float heal = maxHealth * 0.25f;
                        Debug.Log($"A quarter of {maxHealth} is {heal}.");
                        Debug.Log($"Nearest: {Mathf.RoundToInt(heal)}");
                        Debug.Log($"Down: {Mathf.FloorToInt(heal)}");
                        Debug.Log($"Up: {Mathf.CeilToInt(heal)}");
                    }
                }
                """,
                """
                This prints:

                ```text
                A quarter of 90 is 22.5.
                Nearest: 22
                Down: 22
                Up: 23
                ```

                The most health is counted, so it's an int; the quarter is measured, so it's a float. Each Mathf method turns the float into an int its own way. 22.5 sits exactly halfway, so the nearest is the even neighbour, 22.

                **Try this:** make the most health 94, Emberfall's health for a level 1 hero. A quarter is 23.5, and now the nearest is 24, which is even.
                """),
            new WorkedExample(
                "Rounded three ways, and a cast",
                """
                using Sharpen.Engine;

                new GameObject("Scales").AddComponent<Scales>();
                Application.Run();

                public class Scales : MonoBehaviour
                {
                    void Start()
                    {
                        float[] values = [2.4f, 2.5f, 2.6f, 3.5f, -2.5f];
                        foreach (float value in values)
                        {
                            Debug.Log($"{value}: nearest {Mathf.RoundToInt(value)}, down {Mathf.FloorToInt(value)}, up {Mathf.CeilToInt(value)}, cast {(int)value}");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                2.4: nearest 2, down 2, up 3, cast 2
                2.5: nearest 2, down 2, up 3, cast 2
                2.6: nearest 3, down 2, up 3, cast 2
                3.5: nearest 4, down 3, up 4, cast 3
                -2.5: nearest -2, down -3, up -2, cast -2
                ```

                Read it down the columns. Nearest only cares about halves: 2.5 goes to 2 and 3.5 to 4, the even ones. Down and up never look at how close the value is. The cast drops the fraction, which agrees with down for positive values; for -2.5 it gives -2, while down gives -3.

                **Try this:** add -2.6f to the array. Its nearest is -3, its down -3, its up -2, and its cast -2.
                """),
            new WorkedExample(
                "Armour, in the rules",
                """
                using Emberfall.Rules;

                int[] bites = [9, 15, 17, 25];
                foreach (int bite in bites)
                {
                    int through = Armour.Through(bite, 30);
                    Console.WriteLine($"A bite of {bite}: the coat turns {bite - through}, and {through} gets through.");
                }

                namespace Emberfall.Rules
                {
                    public static class Armour
                    {
                        public static int Through(int damage, int percent)
                        {
                            double through = damage * (100 - percent) / 100.0;
                            return (int)Math.Round(through, MidpointRounding.AwayFromZero);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                A bite of 9: the coat turns 3, and 6 gets through.
                A bite of 15: the coat turns 4, and 11 gets through.
                A bite of 17: the coat turns 5, and 12 gets through.
                A bite of 25: the coat turns 7, and 18 gets through.
                ```

                A rule, so no engine and no Mathf: it uses Math, with a double, and prints with Console.WriteLine. The armour is a whole percentage, so `damage * (100 - percent)` is worked out exactly in ints before the one division by 100.0. That makes 15's 10.5 exactly halfway, and AwayFromZero sends it up to 11, as a player reading the log would expect.

                **Try this:** take out `, MidpointRounding.AwayFromZero`. The bite of 15 now lets 10 through, the even neighbour, and the coat turns 5.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Debug.Log(Mathf.RoundToInt(10.5f));
                Debug.Log(Mathf.RoundToInt(11.5f));
                """,
                "What do these two lines log?",
                ["10, then 12", "11, then 12", "10, then 11", "11, then 11"],
                0,
                "Both are exactly halfway, so each goes to its even neighbour: 10 and 12. That's Unity's own example in its docs."),
            new PredictQuestion(
                """
                int arrows = 7;
                float perVolley = arrows / 2;
                Debug.Log(perVolley);
                """,
                "What does this log?",
                ["3", "3.5", "4", "Nothing: it stops with CS0266"],
                0,
                "arrows / 2 is two ints, so it's integer division, worked out before anything becomes a float: 3. Only then is 3 stored in the float. Write arrows / 2f for 3.5."),
            new PredictQuestion(
                """
                Debug.Log(Mathf.FloorToInt(-1.5f));
                Debug.Log((int)(-1.5f));
                """,
                "What do these log?",
                ["-2, then -1", "-1, then -1", "-2, then -2", "-1, then -2"],
                0,
                "FloorToInt always rounds down, and down from -1.5 is -2. A cast drops the fraction, which leaves -1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.3.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Never heals less than it says",
                Prompt = """
                    The potion's rule is a quarter of the most health, rounded up, so it never heals less than its label says. Add a line after the first that logs what Ayla heals, rounded up with Mathf:

                    ```text
                    A quarter of 90 is 22.5.
                    Ayla heals 23.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Potion>();
                    Application.Run();

                    public class Potion : MonoBehaviour
                    {
                        void Start()
                        {
                            int maxHealth = 90;
                            float heal = maxHealth * 0.25f;
                            Debug.Log($"A quarter of {maxHealth} is {heal}.");
                        }
                    }
                    """,
                ExpectedOutput = "A quarter of 90 is 22.5.\nAyla heals 23.",
                MustContain = ["Mathf.CeilToInt("],
                MustNotContain = ["heals 23"],
                Hint = "Rounded up is CeilToInt. Keep its answer in an int, then log it.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Potion>();
                    Application.Run();

                    public class Potion : MonoBehaviour
                    {
                        void Start()
                        {
                            int maxHealth = 90;
                            float heal = maxHealth * 0.25f;
                            Debug.Log($"A quarter of {maxHealth} is {heal}.");
                            int healed = Mathf.CeilToInt(heal);
                            Debug.Log($"Ayla heals {healed}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Torches for the night",
                Prompt = """
                    Write a program with a game object called `Pack` holding a script `Packing`. A torch burns for 2.5 hours, and the night is 9 hours long. In Start, work out how many torches the night needs as a float and log it, then log how many to pack: rounded up, because 0.6 of a torch still has to be a whole one.

                    ```text
                    The night needs 3.6 torches.
                    Pack 4 torches.
                    ```
                    """,
                ExpectedOutput = "The night needs 3.6 torches.\nPack 4 torches.",
                MustContain = ["Mathf.CeilToInt("],
                MustNotContain = ["3.6", "Pack 4"],
                Hint = "The night's hours divided by a torch's hours is a float. Round it up with CeilToInt for the torches to pack.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Pack").AddComponent<Packing>();
                    Application.Run();

                    public class Packing : MonoBehaviour
                    {
                        void Start()
                        {
                            float night = 9f;
                            float torchHours = 2.5f;
                            float torches = night / torchHours;
                            Debug.Log($"The night needs {torches} torches.");
                            Debug.Log($"Pack {Mathf.CeilToInt(torches)} torches.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Rested experience",
                Prompt = """
                    Write a plain program, with no engine. In namespace Emberfall.Rules, a static class `Rested` has `WithBonus(int xp)`: rested experience is half as much again, 1.5 times the XP, rounded to the nearest whole point with halves going up, `MidpointRounding.AwayFromZero`. Print it for 25, 15 and 7 XP:

                    ```text
                    25 XP, rested: 38
                    15 XP, rested: 23
                    7 XP, rested: 11
                    ```
                    """,
                ExpectedOutput = "25 XP, rested: 38\n15 XP, rested: 23\n7 XP, rested: 11",
                MustContain = ["namespace Emberfall.Rules", "Math.Round(", "MidpointRounding.AwayFromZero"],
                MustNotContain = ["Sharpen.Engine", "Mathf", "rested: 38"],
                Hint = "Inside WithBonus: (int)Math.Round(xp * 1.5, MidpointRounding.AwayFromZero). The rules can't use Mathf.",
                Solution = """
                    using Emberfall.Rules;

                    int[] rewards = [25, 15, 7];
                    foreach (int xp in rewards)
                    {
                        Console.WriteLine($"{xp} XP, rested: {Rested.WithBonus(xp)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rested
                        {
                            public static int WithBonus(int xp) => (int)Math.Round(xp * 1.5, MidpointRounding.AwayFromZero);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Splitting the purse",
                Prompt = """
                    This prints `Each hero's share: 3`, because `gold / heroes` is integer division. The ledger should show the exact share. Fix the division, then log the coins each hero is handed, rounded down with Mathf, and what's left in the purse:

                    ```text
                    Each hero's share: 3.5
                    Coins each: 3
                    Left in the purse: 1
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Purse").AddComponent<Shares>();
                    Application.Run();

                    public class Shares : MonoBehaviour
                    {
                        void Start()
                        {
                            int gold = 7;
                            int heroes = 2;
                            float share = gold / heroes;
                            Debug.Log($"Each hero's share: {share}");
                        }
                    }
                    """,
                ExpectedOutput = "Each hero's share: 3.5\nCoins each: 3\nLeft in the purse: 1",
                MustContain = ["Mathf.FloorToInt("],
                MustNotContain = ["3.5", "Coins each: 3"],
                Hint = "Cast one side to float before dividing, so the division keeps its half. Then FloorToInt the share, and the purse keeps gold minus the coins times the heroes.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Purse").AddComponent<Shares>();
                    Application.Run();

                    public class Shares : MonoBehaviour
                    {
                        void Start()
                        {
                            int gold = 7;
                            int heroes = 2;
                            float share = (float)gold / heroes;
                            Debug.Log($"Each hero's share: {share}");
                            int coins = Mathf.FloorToInt(share);
                            Debug.Log($"Coins each: {coins}");
                            Debug.Log($"Left in the purse: {gold - coins * heroes}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: four halves",
                Prompt = """
                    Without looking back, write a program with a game object called `Scales` holding a script `Scales`. Its Start goes through the floats 1.5, 2.5, 3.5 and 4.5 with a foreach, and logs what RoundToInt makes of each:

                    ```text
                    1.5 rounds to 2
                    2.5 rounds to 2
                    3.5 rounds to 4
                    4.5 rounds to 4
                    ```
                    """,
                ExpectedOutput = "1.5 rounds to 2\n2.5 rounds to 2\n3.5 rounds to 4\n4.5 rounds to 4",
                MustContain = ["Mathf.RoundToInt(", "foreach ("],
                MustNotContain = ["rounds to 2", "rounds to 4"],
                Hint = "An array of floats, each written with an f. Halves go to the even neighbour, so you don't need to do anything special: RoundToInt does it.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Scales").AddComponent<Scales>();
                    Application.Run();

                    public class Scales : MonoBehaviour
                    {
                        void Start()
                        {
                            float[] halves = [1.5f, 2.5f, 3.5f, 4.5f];
                            foreach (float half in halves)
                            {
                                Debug.Log($"{half} rounds to {Mathf.RoundToInt(half)}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "What the merchant offers",
                Prompt = """
                    Write a plain program, with no engine. In namespace Emberfall.Rules, a static class `Merchant` has `Offer(int worth, int percent)`: the merchant pays that percentage of an item's worth, rounded down with Math.Floor, but never less than 1 gold. Work the percentage out as `worth * percent / 100.0`. Print the offer at 40% for items worth 12, 25, 7 and 2 gold:

                    ```text
                    Worth 12 gold: offered 4
                    Worth 25 gold: offered 10
                    Worth 7 gold: offered 2
                    Worth 2 gold: offered 1
                    ```
                    """,
                ExpectedOutput = "Worth 12 gold: offered 4\nWorth 25 gold: offered 10\nWorth 7 gold: offered 2\nWorth 2 gold: offered 1",
                MustContain = ["namespace Emberfall.Rules", "Math.Floor(", "Math.Max("],
                MustNotContain = ["Sharpen.Engine", "Mathf", "offered 4"],
                Hint = "Floor gives back a double, so cast it to int. Then Math.Max(1, ...) makes 1 the least the merchant offers.",
                Solution = """
                    using Emberfall.Rules;

                    int[] worths = [12, 25, 7, 2];
                    foreach (int worth in worths)
                    {
                        Console.WriteLine($"Worth {worth} gold: offered {Merchant.Offer(worth, 40)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Merchant
                        {
                            public static int Offer(int worth, int percent)
                            {
                                double offer = worth * percent / 100.0;
                                return Math.Max(1, (int)Math.Floor(offer));
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Where the arrow lands",
                Prompt = """
                    The wind drifts an arrow along a row of squares. The map's rule is that the arrow lands on the square its drift rounds down to, so a drift of -1.5 lands on square -2, and -0.4 on square -1. This script uses a cast, and gets the negative drifts wrong. Fix it so it logs:

                    ```text
                    A drift of 1.5 lands on square 1.
                    A drift of -1.5 lands on square -2.
                    A drift of -0.4 lands on square -1.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Arrow").AddComponent<Drift>();
                    Application.Run();

                    public class Drift : MonoBehaviour
                    {
                        void Start()
                        {
                            float[] drifts = [1.5f, -1.5f, -0.4f];
                            foreach (float drift in drifts)
                            {
                                int square = (int)drift;
                                Debug.Log($"A drift of {drift} lands on square {square}.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "A drift of 1.5 lands on square 1.\nA drift of -1.5 lands on square -2.\nA drift of -0.4 lands on square -1.",
                MustContain = ["Mathf.FloorToInt("],
                MustNotContain = ["(int)drift"],
                Hint = "A cast drops the fraction, which moves negative numbers up. Which Mathf method always rounds down?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Arrow").AddComponent<Drift>();
                    Application.Run();

                    public class Drift : MonoBehaviour
                    {
                        void Start()
                        {
                            float[] drifts = [1.5f, -1.5f, -0.4f];
                            foreach (float drift in drifts)
                            {
                                int square = Mathf.FloorToInt(drift);
                                Debug.Log($"A drift of {drift} lands on square {square}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A rest at camp",
                Prompt = """
                    Write a program with a game object called `Camp` holding a script `Rest`. Ayla rests with 85 of her 94 health, and regains 2.5 health an hour. Health is counted, so it only rises in whole points, and the half point she's earned waits for the next hour. In Start:

                    1. Keep the health regained so far in a float.
                    2. Each hour, add 2.5 to it, and work her health out as 85 plus the regained health rounded down with Mathf, never more than 94.
                    3. Rest an hour at a time while she's below 94, logging each hour, then say how long it took:

                    ```text
                    Hour 1: 87/94
                    Hour 2: 90/94
                    Hour 3: 92/94
                    Hour 4: 94/94
                    Ayla is rested after 4 hours.
                    ```
                    """,
                ExpectedOutput = "Hour 1: 87/94\nHour 2: 90/94\nHour 3: 92/94\nHour 4: 94/94\nAyla is rested after 4 hours.",
                MustContain = ["Mathf.FloorToInt(", "Mathf.Min(", "while ("],
                MustNotContain = ["94/94", "after 4"],
                Hint = "A while loop that runs while health is below the most. Inside: count the hour, add 2.5 to the float, then health = Mathf.Min(85 + Mathf.FloorToInt(regained), 94).",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Camp").AddComponent<Rest>();
                    Application.Run();

                    public class Rest : MonoBehaviour
                    {
                        void Start()
                        {
                            int startHealth = 85;
                            int maxHealth = 94;
                            float perHour = 2.5f;
                            float regained = 0f;
                            int health = startHealth;
                            int hour = 0;
                            while (health < maxHealth)
                            {
                                hour++;
                                regained += perHour;
                                health = Mathf.Min(startHealth + Mathf.FloorToInt(regained), maxHealth);
                                Debug.Log($"Hour {hour}: {health}/{maxHealth}");
                            }

                            Debug.Log($"Ayla is rested after {hour} hours.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.3.1.pc1",
                Title = "Rounding in Unity, and Math in the rules",
                Steps = """
                    1. Open Practice from Unity Hub. In Assets/Scenes, make a new scene called Game Maths, and open it.
                    2. Click Assets/Scripts/Rules, choose Assets > Create > Scripting > MonoBehaviour Script, and name it Armour. Open it, replace everything in it with the first file below, and save. A rules file in Unity needs `using System;` for Math.
                    3. Click Assets/Scripts/Game, make a MonoBehaviour Script called Rounding, and replace everything in it with the second file. Each value has a label of its own, so the Console shows the same text whatever language your PC uses.
                    4. In the Hierarchy, click the + at the top left, choose Create Empty, rename it Rounding, and add the Rounding script to it. Save the scene.
                    5. Make sure Clear on Play is on in the Console window. Press Play, read the Console, and stop.
                    6. In Armour.cs, change `Math.Round(through, MidpointRounding.AwayFromZero)` to `Mathf.Round(through)`, save, switch to Unity and read the Console window. Then put the line back and save.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public static class Armour
                        {
                            public static int Through(int damage, int percent)
                            {
                                double through = damage * (100 - percent) / 100.0;
                                return (int)Math.Round(through, MidpointRounding.AwayFromZero);
                            }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class Rounding : MonoBehaviour
                    {
                        void Start()
                        {
                            Show("10.5", 10.5f);
                            Show("11.5", 11.5f);
                            Show("-10.5", -10.5f);
                            Debug.Log($"A bite of 15 through a coat that turns 30%: {Armour.Through(15, 30)} gets through.");
                        }

                        private void Show(string label, float value)
                        {
                            Debug.Log($"{label}: nearest {Mathf.RoundToInt(value)}, down {Mathf.FloorToInt(value)}, up {Mathf.CeilToInt(value)}, cast {(int)value}");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Play logs four lines:

                    ```text
                    10.5: nearest 10, down 10, up 11, cast 10
                    11.5: nearest 12, down 11, up 12, cast 11
                    -10.5: nearest -10, down -11, up -10, cast -10
                    A bite of 15 through a coat that turns 30%: 11 gets through.
                    ```

                    At step 6 the Console window shows a red error ending `error CS0103: The name 'Mathf' does not exist in the current context`: Emberfall.Rules has No Engine References, so Mathf isn't there. Once the line is back, the error goes.
                    """,
                Troubleshooting = """
                    - `The name 'Math' does not exist in the current context` in Armour.cs: `using System;` is missing from the top.
                    - `The type or namespace name 'Emberfall' could not be found` in Rounding.cs: Armour.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - Nothing is logged: the Rounding game object doesn't have the script. Click it and check its Inspector.
                    - Red errors about MonoBehaviour in Armour.cs: Unity's template is still in it. Replace everything in the file.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.3.1.d1",
                Prompt = """
                    The potion should heal a quarter of 94, rounded to the nearest whole point, but the compiler stops with **CS0266**: Cannot implicitly convert type 'float' to 'int'. An explicit conversion exists (are you missing a cast?). Fix it so it logs:

                    ```text
                    Ayla heals 24.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Potion>();
                    Application.Run();

                    public class Potion : MonoBehaviour
                    {
                        void Start()
                        {
                            int maxHealth = 94;
                            int heal = Mathf.Round(maxHealth * 0.25f);
                            Debug.Log($"Ayla heals {heal}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla heals 24.",
                Hint = "Mathf.Round gives back a float. Which method gives the nearest whole number as an int?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Potion>();
                    Application.Run();

                    public class Potion : MonoBehaviour
                    {
                        void Start()
                        {
                            int maxHealth = 94;
                            int heal = Mathf.RoundToInt(maxHealth * 0.25f);
                            Debug.Log($"Ayla heals {heal}.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.3.1.d2",
                Prompt = """
                    This rule works out how many days a journey takes at 20 miles a day, rounded up, but the compiler stops with **CS0103**: The name 'Mathf' does not exist in the current context. It's a rule, with no engine. Fix it so it prints:

                    ```text
                    45 miles: 3 days
                    60 miles: 3 days
                    61 miles: 4 days
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    int[] journeys = [45, 60, 61];
                    foreach (int miles in journeys)
                    {
                        Console.WriteLine($"{miles} miles: {Travel.Days(miles, 20)} days");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Travel
                        {
                            public static int Days(int miles, int milesPerDay) => Mathf.CeilToInt(miles / (double)milesPerDay);
                        }
                    }
                    """,
                ExpectedOutput = "45 miles: 3 days\n60 miles: 3 days\n61 miles: 4 days",
                Hint = "The rules round with Math, not Mathf. Math's round-up is called Ceiling, and it gives back a double.",
                Solution = """
                    using Emberfall.Rules;

                    int[] journeys = [45, 60, 61];
                    foreach (int miles in journeys)
                    {
                        Console.WriteLine($"{miles} miles: {Travel.Days(miles, 20)} days");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Travel
                        {
                            public static int Days(int miles, int milesPerDay) => (int)Math.Ceiling(miles / (double)milesPerDay);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which of these should be an int?",
                null,
                ["The gold in a purse", "The seconds left on a fuse", "A torch's brightness, from 0 to 1", "How far through a song the music is"],
                0,
                "Gold is counted: there's no half a coin. The others are measured, and can fall anywhere in between, so they're floats."),
            new QuizQuestion(
                "What does Mathf.RoundToInt(2.5f) give?",
                null,
                ["2", "3", "2.5", "It stops with CS0266"],
                0,
                "2.5 is exactly halfway, and RoundToInt sends a half to the even neighbour, as Math.Round does."),
            new QuizQuestion(
                "Why does this stop with CS0266?",
                "int heal = Mathf.Round(maxHealth * 0.25f);",
                ["Mathf.Round gives back a float, and a float can't go into an int without a cast", "Mathf.Round can't take a float", "maxHealth must be a float", "Round needs MidpointRounding"],
                0,
                "Round, Floor and Ceil give a float. RoundToInt, FloorToInt and CeilToInt give an int."),
            new QuizQuestion(
                "A rule in Emberfall.Rules has to round a double down to an int. What does it write?",
                null,
                ["(int)Math.Floor(x)", "Mathf.FloorToInt(x)", "(int)x, which is the same for every number", "Math.Round(x)"],
                0,
                "The rules have no engine, so no Mathf: Math.Floor, then a cast. A cast on its own moves negative numbers up, and Round goes to the nearest."),
            new QuizQuestion(
                "What do Mathf.FloorToInt(-2.5f) and (int)(-2.5f) give?",
                null,
                ["-3 and -2", "-2 and -2", "-3 and -3", "-2 and -3"],
                0,
                "Down from -2.5 is -3. The cast only drops the fraction, which leaves -2."),
        ],
        RecapCards =
        [
            new RecapCard("6.3.1.c1", "When is a number an int, and when a float?", "Counted things, such as health, gold and levels, are ints. Measured things, such as time, speed and fractions, are floats."),
            new RecapCard("6.3.1.c2", "What do Mathf.RoundToInt, FloorToInt and CeilToInt do?", "Turn a float into an int: to the nearest, down, and up. RoundToInt sends a half to the even neighbour."),
            new RecapCard("6.3.1.c3", "How is FloorToInt different from a cast?", "FloorToInt always rounds down. A cast drops the fraction, so (int)(-2.5f) is -2, but FloorToInt(-2.5f) is -3."),
            new RecapCard("6.3.1.c4", "How do Emberfall's rules round?", "With Math and doubles, then a cast: (int)Math.Round(x), (int)Math.Floor(x), (int)Math.Ceiling(x). Mathf is Unity's, and the rules have no engine."),
        ],
    };

    private static LessonContent GridsAndCoordinates() => new()
    {
        LessonId = "6.3.2",
        Concept = """
            A **grid** is squares in rows and columns, each found by its coordinates, such as a map of rooms. **Coordinates** are the numbers that say where something is on a grid or map, such as (3, 2): 3 across and 2 up. Across is called x and up is called y, and they're always written in that order, (x, y).

            **Why you'd want it.** Emberfall's cellar is a grid of rooms, and Ayla stands in one of them. Going north, checking there's a room to go to, drawing the map with her on it, saving where she is: every one of those needs her coordinates.

            Think of a chessboard. Players name every square by a letter across and a number up, such as e4, so a whole game can be written down and played again. Coordinates do the same for a game's map.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Ayla").AddComponent<Explorer>();
            Application.Run();

            public class Explorer : MonoBehaviour
            {
                void Start()
                {
                    Vector2Int position = new Vector2Int(1, 0);
                    Debug.Log($"Ayla starts at {position}.");
                    position += Vector2Int.up;
                    Debug.Log($"North, to {position}.");
                    position += Vector2Int.right;
                    Debug.Log($"East, to {position}: x is {position.x}, y is {position.y}.");
                }
            }
            ```

            ```text
            Ayla starts at (1, 0).
            North, to (1, 1).
            East, to (2, 1): x is 2, y is 1.
            ```

            **Piece by piece:**

            - `Vector2Int` is Unity's struct (lesson 2.11.3) for a pair of whole numbers, x and y. `new Vector2Int(1, 0)` makes one, and in a string it shows as (1, 0).
            - `Vector2Int.up` is (0, 1). There's also `down` (0, -1), `left` (-1, 0), `right` (1, 0) and `zero` (0, 0).
            - `+` adds x to x and y to y, through an overloaded operator (lesson 2.14.1), so `+= Vector2Int.up` is one step north. `-` takes away, `*` by an int multiplies both, and `==` is true when both match.
            - `position.x` and `position.y` read each half.

            **Up is y going up.** Unity counts y upwards, as on a graph, so north is +y. Lesson 1.15.3 counted rows downwards, the way text is printed: that's the other way round, so be clear which one a grid uses.

            **A grid of rooms.** Keep the rooms in a multidimensional array (lesson 1.15.3) with x first, in the same order as the coordinates, so (2, 1) is `rooms[2, 1]`:

            ```
            string[,] rooms = new string[3, 2];
            rooms[0, 0] = "Stairs";
            rooms[2, 1] = "Vault";
            Vector2Int position = new Vector2Int(2, 1);
            Debug.Log(rooms[position.x, position.y]);
            ```

            `GetLength(0)` is then the width and `GetLength(1)` the height. To print the map with north at the top, start at the top row and work down: `for (int y = height - 1; y >= 0; y--)`, with x going across inside it.

            **Inside the grid.** x runs from 0 to width - 1 and y from 0 to height - 1. Check a square is inside before using it, or the program stops with an IndexOutOfRangeException.

            **A grid as one list.** Sometimes a grid has to be one list: a bag's slots in a `List<string>`, or a save file. Number the squares row by row from the bottom: the index of (x, y) is `y * width + x`. Back the other way, `x = index % width` and `y = index / width` (lesson 1.10.1). In a grid 3 wide, (2, 1) is 1 × 3 + 2 = 5, and 5 gives back x = 5 % 3 = 2 and y = 5 / 3 = 1.

            **In the rules.** Vector2Int is Unity's, so Emberfall's rules can't use it. They take x and y as two ints, and a script hands them `position.x` and `position.y`.

            **The rules:**

            1. Coordinates are (x, y): x across, y up, in that order.
            2. A position is a Vector2Int; a step is Vector2Int.up, down, left or right, added on.
            3. Keep a grid as `grid[x, y]`, and print it from the top row down.
            4. Check a square is inside the grid before using it.
            5. Index = y × width + x; x = index % width; y = index / width.

            **Common mistakes:**

            - `rooms[y, x]` for a grid kept as `rooms[x, y]`: the wrong room, or an IndexOutOfRangeException when the grid isn't square.
            - Printing from y = 0 up: the map comes out upside down, with north at the bottom.
            - `x <= width` in a loop: one square too far.
            - `x * width + y` for the index: it works only for squares where it happens to agree.
            - Vector2Int in a rule: **CS0246**, The type or namespace name 'Vector2Int' could not be found.
            """,
        UnderTheHood = """
            **A value, not a reference.** Vector2Int is a struct, so it's a value type (lesson 2.11.1): `Vector2Int start = position;` copies both numbers, and moving position afterwards leaves start where it was. That's what you want for a place on a map. `==` compares the numbers themselves, so two Vector2Ints made separately are equal when they name the same square.

            **How C# keeps a grid.** A `[,]` array is one long run of elements in memory, its last index changing fastest. The index formula does the same job by hand, which is why a grid fits into a list so easily.

            **Why a list sometimes has to stand in.** Unity's Inspector and JsonUtility can't save a multidimensional array, while a list or an ordinary array saves fine. So a grid that's saved is often kept as a list, with the index formula turning (x, y) into a place in it and back.

            **Floats and ints.** Unity's Vector2 is the same idea with floats, for positions that slide smoothly. A grid's squares are counted, so they're whole numbers (lesson 6.3.1): Vector2Int.
            """,
        Examples =
        [
            new WorkedExample(
                "Ayla on the move",
                """
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<Explorer>();
                Application.Run();

                public class Explorer : MonoBehaviour
                {
                    void Start()
                    {
                        Vector2Int position = new Vector2Int(1, 0);
                        Debug.Log($"Ayla starts at {position}.");
                        position += Vector2Int.up;
                        Debug.Log($"North, to {position}.");
                        position += Vector2Int.right;
                        Debug.Log($"East, to {position}: x is {position.x}, y is {position.y}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla starts at (1, 0).
                North, to (1, 1).
                East, to (2, 1): x is 2, y is 1.
                ```

                Each `+=` adds a step: up adds 1 to y, right adds 1 to x. In a string, a Vector2Int shows its coordinates in brackets, x first.

                **Try this:** add `position += Vector2Int.down * 2;` and log it. Two steps south from (2, 1) is (2, -1): off the bottom of most maps, which is why a game checks before it moves.
                """),
            new WorkedExample(
                "The cellar, north at the top",
                """
                using Sharpen.Engine;

                new GameObject("Cellar").AddComponent<Cellar>();
                Application.Run();

                public class Cellar : MonoBehaviour
                {
                    private readonly string[,] _rooms = new string[3, 2];
                    private Vector2Int _ayla = new Vector2Int(1, 0);

                    void Start()
                    {
                        _rooms[0, 0] = "Stairs";
                        _rooms[1, 0] = "Larder";
                        _rooms[2, 0] = "Cistern";
                        _rooms[0, 1] = "Well";
                        _rooms[1, 1] = "Crypt";
                        _rooms[2, 1] = "Vault";
                        ShowMap();
                        _ayla += Vector2Int.up;
                        ShowMap();
                    }

                    private void ShowMap()
                    {
                        for (int y = _rooms.GetLength(1) - 1; y >= 0; y--)
                        {
                            List<string> row = new List<string>();
                            for (int x = 0; x < _rooms.GetLength(0); x++)
                            {
                                string room = _rooms[x, y];
                                row.Add(new Vector2Int(x, y) == _ayla ? $"[{room}]" : room);
                            }

                            Debug.Log(string.Join("  ", row));
                        }

                        Debug.Log($"Ayla is in the {_rooms[_ayla.x, _ayla.y]}, at {_ayla}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Well  Crypt  Vault
                Stairs  [Larder]  Cistern
                Ayla is in the Larder, at (1, 0).
                Well  [Crypt]  Vault
                Stairs  Larder  Cistern
                Ayla is in the Crypt, at (1, 1).
                ```

                The rooms are kept x first, so `_rooms[_ayla.x, _ayla.y]` finds Ayla's room straight from her coordinates. ShowMap starts at the top row, y = 1, and works down, so north is at the top, as on any map. Inside, x goes across, and the square that equals Ayla's position gets brackets.

                **Try this:** change the outer loop to `for (int y = 0; y < _rooms.GetLength(1); y++)`. The map turns upside down: the stairs end up at the top.
                """),
            new WorkedExample(
                "Squares numbered in a list",
                """
                using Emberfall.Rules;

                int width = 3;
                for (int index = 0; index < 6; index++)
                {
                    int x = GridIndex.ToX(index, width);
                    int y = GridIndex.ToY(index, width);
                    Console.WriteLine($"Square {index} is ({x}, {y}), and ({x}, {y}) is square {GridIndex.ToIndex(x, y, width)}.");
                }

                namespace Emberfall.Rules
                {
                    public static class GridIndex
                    {
                        public static int ToIndex(int x, int y, int width) => y * width + x;

                        public static int ToX(int index, int width) => index % width;

                        public static int ToY(int index, int width) => index / width;
                    }
                }
                """,
                """
                This prints:

                ```text
                Square 0 is (0, 0), and (0, 0) is square 0.
                Square 1 is (1, 0), and (1, 0) is square 1.
                Square 2 is (2, 0), and (2, 0) is square 2.
                Square 3 is (0, 1), and (0, 1) is square 3.
                Square 4 is (1, 1), and (1, 1) is square 4.
                Square 5 is (2, 1), and (2, 1) is square 5.
                ```

                A rule, so no Vector2Int: x and y are two ints. The bottom row is squares 0 to 2, then the next row up carries on from 3. `%` gives the place along the row, and integer division gives how many whole rows came before. Going there and back always lands on the same number, which is the thing to test.

                **Try this:** make the width 2. The same six squares now make three rows of two: square 5 is (1, 2).
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Vector2Int a = new Vector2Int(2, 3);
                a += Vector2Int.down + Vector2Int.right;
                Debug.Log(a);
                """,
                "What does this log?",
                ["(3, 2)", "(1, 4)", "(3, 4)", "(2, 3)"],
                0,
                "down is (0, -1) and right is (1, 0), so together they're (1, -1). Added to (2, 3), that's (3, 2)."),
            new PredictQuestion(
                """
                // A grid 4 squares wide, numbered row by row from the bottom.
                Console.WriteLine(GridIndex.ToIndex(1, 2, 4));
                """,
                "With ToIndex being y * width + x, what does this print?",
                ["9", "6", "7", "12"],
                0,
                "Two whole rows of 4 come before row 2, which is 8 squares, and x = 1 is one more: 9."),
            new PredictQuestion(
                """
                for (int y = 0; y < _rooms.GetLength(1); y++)
                {
                    // ... log the rooms in row y ...
                }
                """,
                "With rooms kept as `_rooms[x, y]` and y counting up, which row of the map is logged first?",
                ["The south row, y = 0, so north ends up at the bottom", "The north row, so the map is the right way up", "The west column", "It depends on the width"],
                0,
                "The loop starts at y = 0, the bottom row. To put north at the top, start at the top row and count y down."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.3.2.e1",
                Tier = ExerciseTier.Core,
                Title = "North, north, west",
                Prompt = """
                    This is the explorer from the lesson. Change her moves: north, north again, then west, logging after each one:

                    ```text
                    Ayla starts at (1, 0).
                    North, to (1, 1).
                    North, to (1, 2).
                    West, to (0, 2).
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Explorer>();
                    Application.Run();

                    public class Explorer : MonoBehaviour
                    {
                        void Start()
                        {
                            Vector2Int position = new Vector2Int(1, 0);
                            Debug.Log($"Ayla starts at {position}.");
                            position += Vector2Int.up;
                            Debug.Log($"North, to {position}.");
                            position += Vector2Int.right;
                            Debug.Log($"East, to {position}: x is {position.x}, y is {position.y}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla starts at (1, 0).\nNorth, to (1, 1).\nNorth, to (1, 2).\nWest, to (0, 2).",
                MustContain = ["Vector2Int.up", "Vector2Int.left"],
                MustNotContain = ["(1, 2)", "(0, 2)"],
                Hint = "West is Vector2Int.left. Log the position itself after each step, rather than typing the coordinates.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Explorer>();
                    Application.Run();

                    public class Explorer : MonoBehaviour
                    {
                        void Start()
                        {
                            Vector2Int position = new Vector2Int(1, 0);
                            Debug.Log($"Ayla starts at {position}.");
                            position += Vector2Int.up;
                            Debug.Log($"North, to {position}.");
                            position += Vector2Int.up;
                            Debug.Log($"North, to {position}.");
                            position += Vector2Int.left;
                            Debug.Log($"West, to {position}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A rat's path",
                Prompt = """
                    Write a program with a game object called `Rat` holding a script `Rat`. The rat starts at (2, 2). Keep its path in an array of Vector2Int steps, down, down, left, and follow it with a foreach, logging where the rat is at the start and after every step:

                    ```text
                    The rat is at (2, 2).
                    The rat is at (2, 1).
                    The rat is at (2, 0).
                    The rat is at (1, 0).
                    ```
                    """,
                ExpectedOutput = "The rat is at (2, 2).\nThe rat is at (2, 1).\nThe rat is at (2, 0).\nThe rat is at (1, 0).",
                MustContain = ["new Vector2Int(2, 2)", "Vector2Int.down", "Vector2Int.left", "foreach ("],
                MustNotContain = ["(2, 1)", "(1, 0)"],
                Hint = "Vector2Int[] path = [Vector2Int.down, Vector2Int.down, Vector2Int.left]; then add each step to the position inside the loop.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Rat").AddComponent<Rat>();
                    Application.Run();

                    public class Rat : MonoBehaviour
                    {
                        void Start()
                        {
                            Vector2Int position = new Vector2Int(2, 2);
                            Vector2Int[] path = [Vector2Int.down, Vector2Int.down, Vector2Int.left];
                            Debug.Log($"The rat is at {position}.");
                            foreach (Vector2Int step in path)
                            {
                                position += step;
                                Debug.Log($"The rat is at {position}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Slots in a bag",
                Prompt = """
                    Ayla's bag is a grid 4 slots wide, kept as one list, numbered row by row from the bottom. Write a plain program, with no engine. In namespace Emberfall.Rules, a static class `GridIndex` has `ToIndex(int x, int y, int width)`. Print the slot for (0, 0), (3, 0), (1, 2) and (3, 2), going through them as an array of tuples:

                    ```text
                    (0, 0) is slot 0
                    (3, 0) is slot 3
                    (1, 2) is slot 9
                    (3, 2) is slot 11
                    ```
                    """,
                ExpectedOutput = "(0, 0) is slot 0\n(3, 0) is slot 3\n(1, 2) is slot 9\n(3, 2) is slot 11",
                MustContain = ["namespace Emberfall.Rules", "GridIndex.ToIndex("],
                MustNotContain = ["Sharpen.Engine", "Vector2Int", "slot 9"],
                Hint = "ToIndex is y * width + x. The array can be (int X, int Y)[] squares = [(0, 0), (3, 0), (1, 2), (3, 2)];",
                Solution = """
                    using Emberfall.Rules;

                    (int X, int Y)[] squares = [(0, 0), (3, 0), (1, 2), (3, 2)];
                    foreach ((int x, int y) in squares)
                    {
                        Console.WriteLine($"({x}, {y}) is slot {GridIndex.ToIndex(x, y, 4)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class GridIndex
                        {
                            public static int ToIndex(int x, int y, int width) => y * width + x;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.2.e4",
                Tier = ExerciseTier.Core,
                Title = "North belongs at the top",
                Prompt = """
                    The stairs are in the south-west corner, (0, 0), and the well in the north-east, (3, 2). This map prints upside down, with the well at the bottom. Change only the loop that prints, so north is at the top:

                    ```text
                    ...W
                    .@..
                    >...
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Map").AddComponent<Map>();
                    Application.Run();

                    public class Map : MonoBehaviour
                    {
                        void Start()
                        {
                            char[,] tiles = new char[4, 3];
                            for (int y = 0; y < 3; y++)
                            {
                                for (int x = 0; x < 4; x++)
                                {
                                    tiles[x, y] = '.';
                                }
                            }

                            tiles[0, 0] = '>';
                            tiles[3, 2] = 'W';
                            tiles[1, 1] = '@';

                            for (int y = 0; y < 3; y++)
                            {
                                string row = "";
                                for (int x = 0; x < 4; x++)
                                {
                                    row += tiles[x, y];
                                }

                                Debug.Log(row);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "...W\n.@..\n>...",
                MustContain = ["y >= 0", "y--"],
                Hint = "The top row is the highest y, 2. Start there and count down to 0.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Map").AddComponent<Map>();
                    Application.Run();

                    public class Map : MonoBehaviour
                    {
                        void Start()
                        {
                            char[,] tiles = new char[4, 3];
                            for (int y = 0; y < 3; y++)
                            {
                                for (int x = 0; x < 4; x++)
                                {
                                    tiles[x, y] = '.';
                                }
                            }

                            tiles[0, 0] = '>';
                            tiles[3, 2] = 'W';
                            tiles[1, 1] = '@';

                            for (int y = 2; y >= 0; y--)
                            {
                                string row = "";
                                for (int x = 0; x < 4; x++)
                                {
                                    row += tiles[x, y];
                                }

                                Debug.Log(row);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: back to coordinates",
                Prompt = """
                    Without looking back, write a plain program, with no engine. In namespace Emberfall.Rules, a static class `GridIndex` has `ToX(int index, int width)` and `ToY(int index, int width)`, for squares numbered row by row from the bottom. A grid 3 wide has 6 squares; print each one's coordinates:

                    ```text
                    Square 0 is (0, 0)
                    Square 1 is (1, 0)
                    Square 2 is (2, 0)
                    Square 3 is (0, 1)
                    Square 4 is (1, 1)
                    Square 5 is (2, 1)
                    ```
                    """,
                ExpectedOutput = "Square 0 is (0, 0)\nSquare 1 is (1, 0)\nSquare 2 is (2, 0)\nSquare 3 is (0, 1)\nSquare 4 is (1, 1)\nSquare 5 is (2, 1)",
                MustContain = ["namespace Emberfall.Rules", "GridIndex.ToX(", "GridIndex.ToY(", "%"],
                MustNotContain = ["Sharpen.Engine", "Vector2Int", "(2, 1)"],
                Hint = "The remainder after dividing by the width is how far along the row; the whole number of widths is how many rows up.",
                Solution = """
                    using Emberfall.Rules;

                    for (int index = 0; index < 6; index++)
                    {
                        Console.WriteLine($"Square {index} is ({GridIndex.ToX(index, 3)}, {GridIndex.ToY(index, 3)})");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class GridIndex
                        {
                            public static int ToX(int index, int width) => index % width;

                            public static int ToY(int index, int width) => index / width;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A wall stops Ayla",
                Prompt = """
                    Write a program with a game object called `Cellar` holding a script `Cellar`, with the lesson's rooms, 3 wide and 2 high: Stairs, Larder and Cistern along the bottom, Well, Crypt and Vault above them, kept as `_rooms[x, y]`. Ayla starts in the Larder at (1, 0). Write `TryMove(string name, Vector2Int step)`: if the square she'd move to is outside the grid, log that a wall stops her and stay put; otherwise move and name the room. Use `GetLength(0)` and `GetLength(1)` for the size. Log her room, then try east, east, north and west:

                    ```text
                    Ayla is in the Larder.
                    East: the Cistern.
                    East: a wall stops Ayla.
                    North: the Vault.
                    West: the Crypt.
                    ```
                    """,
                ExpectedOutput = "Ayla is in the Larder.\nEast: the Cistern.\nEast: a wall stops Ayla.\nNorth: the Vault.\nWest: the Crypt.",
                MustContain = ["Vector2Int.right", "GetLength(0)", "GetLength(1)"],
                MustNotContain = ["Vault."],
                Hint = "Work out next = _ayla + step first. It's inside when next.x is from 0 to GetLength(0) - 1 and next.y from 0 to GetLength(1) - 1; only then move.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Cellar").AddComponent<Cellar>();
                    Application.Run();

                    public class Cellar : MonoBehaviour
                    {
                        private readonly string[,] _rooms = new string[3, 2];
                        private Vector2Int _ayla = new Vector2Int(1, 0);

                        void Start()
                        {
                            _rooms[0, 0] = "Stairs";
                            _rooms[1, 0] = "Larder";
                            _rooms[2, 0] = "Cistern";
                            _rooms[0, 1] = "Well";
                            _rooms[1, 1] = "Crypt";
                            _rooms[2, 1] = "Vault";
                            Debug.Log($"Ayla is in the {_rooms[_ayla.x, _ayla.y]}.");
                            TryMove("East", Vector2Int.right);
                            TryMove("East", Vector2Int.right);
                            TryMove("North", Vector2Int.up);
                            TryMove("West", Vector2Int.left);
                        }

                        private void TryMove(string name, Vector2Int step)
                        {
                            Vector2Int next = _ayla + step;
                            bool inside = next.x >= 0 && next.x < _rooms.GetLength(0) && next.y >= 0 && next.y < _rooms.GetLength(1);
                            if (!inside)
                            {
                                Debug.Log($"{name}: a wall stops Ayla.");
                                return;
                            }

                            _ayla = next;
                            Debug.Log($"{name}: the {_rooms[_ayla.x, _ayla.y]}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Find it on the map",
                Prompt = """
                    This map holds Ayla (`@`), a well (`W`) and the stairs (`>`). Write `Vector2Int Find(char tile)`, which goes through every square and gives back the coordinates of the first one holding that tile, or (-1, -1) if there's none. Then log where each one is:

                    ```text
                    Ayla is at (2, 1).
                    The well is at (0, 2).
                    The stairs are at (3, 0).
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Map").AddComponent<MapSearch>();
                    Application.Run();

                    public class MapSearch : MonoBehaviour
                    {
                        private readonly char[,] _tiles = new char[4, 3];

                        void Start()
                        {
                            for (int y = 0; y < _tiles.GetLength(1); y++)
                            {
                                for (int x = 0; x < _tiles.GetLength(0); x++)
                                {
                                    _tiles[x, y] = '.';
                                }
                            }

                            _tiles[2, 1] = '@';
                            _tiles[0, 2] = 'W';
                            _tiles[3, 0] = '>';

                            // Log where Ayla, the well and the stairs are.
                        }
                    }
                    """,
                ExpectedOutput = "Ayla is at (2, 1).\nThe well is at (0, 2).\nThe stairs are at (3, 0).",
                MustContain = ["Vector2Int Find(char tile)", "return new Vector2Int("],
                MustNotContain = ["(2, 1)", "(0, 2)", "(3, 0)"],
                Hint = "Two loops, x inside y. When _tiles[x, y] == tile, return new Vector2Int(x, y). After both loops, return new Vector2Int(-1, -1).",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Map").AddComponent<MapSearch>();
                    Application.Run();

                    public class MapSearch : MonoBehaviour
                    {
                        private readonly char[,] _tiles = new char[4, 3];

                        void Start()
                        {
                            for (int y = 0; y < _tiles.GetLength(1); y++)
                            {
                                for (int x = 0; x < _tiles.GetLength(0); x++)
                                {
                                    _tiles[x, y] = '.';
                                }
                            }

                            _tiles[2, 1] = '@';
                            _tiles[0, 2] = 'W';
                            _tiles[3, 0] = '>';

                            Debug.Log($"Ayla is at {Find('@')}.");
                            Debug.Log($"The well is at {Find('W')}.");
                            Debug.Log($"The stairs are at {Find('>')}.");
                        }

                        private Vector2Int Find(char tile)
                        {
                            for (int y = 0; y < _tiles.GetLength(1); y++)
                            {
                                for (int x = 0; x < _tiles.GetLength(0); x++)
                                {
                                    if (_tiles[x, y] == tile)
                                    {
                                        return new Vector2Int(x, y);
                                    }
                                }
                            }

                            return new Vector2Int(-1, -1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A walk through the cellar",
                Prompt = """
                    Write a program with a game object called `Cellar` holding a script `CellarWalk`. The cellar is a `char[,]` 4 wide and 3 high, all floor (`.`) except walls (`#`) at (1, 1) and (2, 1). Ayla starts at (0, 0). She follows the path `"ENWNNEEESE"`, a compass letter for each step:

                    1. Turn each letter into a Vector2Int step with a switch expression: N up, S down, E right, W left.
                    2. If the square she'd step to is outside the cellar, log the letter and `the edge of the cellar`; if it's a wall, `a wall`; otherwise she moves, and you log her new position.
                    3. At the end, log the map with north at the top and `@` where she stands.

                    ```text
                    E: (1, 0)
                    N: a wall
                    W: (0, 0)
                    N: (0, 1)
                    N: (0, 2)
                    E: (1, 2)
                    E: (2, 2)
                    E: (3, 2)
                    S: (3, 1)
                    E: the edge of the cellar
                    ....
                    .##@
                    ....
                    ```
                    """,
                ExpectedOutput = "E: (1, 0)\nN: a wall\nW: (0, 0)\nN: (0, 1)\nN: (0, 2)\nE: (1, 2)\nE: (2, 2)\nE: (3, 2)\nS: (3, 1)\nE: the edge of the cellar\n....\n.##@\n....",
                MustContain = ["Vector2Int.up", "switch", "y--"],
                MustNotContain = ["(3, 1)", ".##@"],
                Hint = "Check the edge before the wall: a square outside the grid has no tile to look at. Keep the walls in the grid, and draw @ only when you print, where the square equals Ayla's position.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Cellar").AddComponent<CellarWalk>();
                    Application.Run();

                    public class CellarWalk : MonoBehaviour
                    {
                        private readonly char[,] _tiles = new char[4, 3];
                        private Vector2Int _ayla = Vector2Int.zero;

                        void Start()
                        {
                            for (int y = 0; y < _tiles.GetLength(1); y++)
                            {
                                for (int x = 0; x < _tiles.GetLength(0); x++)
                                {
                                    _tiles[x, y] = '.';
                                }
                            }

                            _tiles[1, 1] = '#';
                            _tiles[2, 1] = '#';
                            foreach (char letter in "ENWNNEEESE")
                            {
                                Step(letter);
                            }

                            ShowMap();
                        }

                        private void Step(char letter)
                        {
                            Vector2Int direction = letter switch
                            {
                                'N' => Vector2Int.up,
                                'S' => Vector2Int.down,
                                'E' => Vector2Int.right,
                                _ => Vector2Int.left,
                            };
                            Vector2Int next = _ayla + direction;
                            if (!IsInside(next))
                            {
                                Debug.Log($"{letter}: the edge of the cellar");
                            }
                            else if (_tiles[next.x, next.y] == '#')
                            {
                                Debug.Log($"{letter}: a wall");
                            }
                            else
                            {
                                _ayla = next;
                                Debug.Log($"{letter}: {_ayla}");
                            }
                        }

                        private bool IsInside(Vector2Int square) =>
                            square.x >= 0 && square.x < _tiles.GetLength(0) && square.y >= 0 && square.y < _tiles.GetLength(1);

                        private void ShowMap()
                        {
                            for (int y = _tiles.GetLength(1) - 1; y >= 0; y--)
                            {
                                string row = "";
                                for (int x = 0; x < _tiles.GetLength(0); x++)
                                {
                                    row += new Vector2Int(x, y) == _ayla ? '@' : _tiles[x, y];
                                }

                                Debug.Log(row);
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.3.2.pc1",
                Title = "The cellar's coordinates in Unity",
                Steps = """
                    1. Open Practice, and the Game Maths scene.
                    2. Click Assets/Scripts/Game, make a MonoBehaviour Script called Cellar, and replace everything in it with the code below: the lesson's cellar, as Unity has it. Unity's lists need `using System.Collections.Generic;`.
                    3. In the Hierarchy, choose + > Create Empty, rename it Cellar, and add the Cellar script. Save the scene.
                    4. Press Play, read the Console window, and stop.

                    ```
                    using System.Collections.Generic;
                    using UnityEngine;

                    public class Cellar : MonoBehaviour
                    {
                        private readonly string[,] _rooms = new string[3, 2];
                        private Vector2Int _ayla = new Vector2Int(1, 0);

                        void Start()
                        {
                            _rooms[0, 0] = "Stairs";
                            _rooms[1, 0] = "Larder";
                            _rooms[2, 0] = "Cistern";
                            _rooms[0, 1] = "Well";
                            _rooms[1, 1] = "Crypt";
                            _rooms[2, 1] = "Vault";
                            ShowMap();
                            _ayla += Vector2Int.up;
                            ShowMap();
                        }

                        private void ShowMap()
                        {
                            for (int y = _rooms.GetLength(1) - 1; y >= 0; y--)
                            {
                                List<string> row = new List<string>();
                                for (int x = 0; x < _rooms.GetLength(0); x++)
                                {
                                    string room = _rooms[x, y];
                                    row.Add(new Vector2Int(x, y) == _ayla ? $"[{room}]" : room);
                                }

                                Debug.Log(string.Join("  ", row));
                            }

                            Debug.Log($"Ayla is in the {_rooms[_ayla.x, _ayla.y]}, at {_ayla}.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows the same six lines as your phone, as six separate messages: `Well  Crypt  Vault`, then `Stairs  [Larder]  Cistern`, then `Ayla is in the Larder, at (1, 0).`, then the map again with `[Crypt]` and `Ayla is in the Crypt, at (1, 1).`.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'List<>' could not be found`: the file is missing `using System.Collections.Generic;`.
                    - The map is upside down: the outer loop counts y up from 0. It starts at `GetLength(1) - 1` and counts down.
                    - Nothing is logged: the Cellar game object doesn't have the script, or the Game Maths scene isn't the one open.
                    """,
            },
            new PcTask
            {
                Id = "6.3.2.pc2",
                Title = "Grid indexes, tested in Unity",
                Steps = """
                    1. Open the Test Runner with Window > General > Test Runner.
                    2. Click Assets/Scripts/Rules, make a MonoBehaviour Script called GridIndex, and replace everything in it with the first file below.
                    3. Click Assets/Scripts/Tests, choose Assets > Create > Testing > C# Test Script, name it GridIndexTests, and replace everything in it with the second file.
                    4. Save both, switch to Unity, and click Run All in the EditMode tab.
                    5. In GridIndex.cs, change `y * width + x` to `x * width + y`, save, and Run All again. Then put it back.

                    ```
                    namespace Emberfall.Rules
                    {
                        public static class GridIndex
                        {
                            public static int ToIndex(int x, int y, int width) => y * width + x;

                            public static int ToX(int index, int width) => index % width;

                            public static int ToY(int index, int width) => index / width;
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class GridIndexTests
                    {
                        [TestCase(0, 0, 0)]
                        [TestCase(2, 0, 2)]
                        [TestCase(0, 1, 3)]
                        [TestCase(2, 1, 5)]
                        public void Squares_are_numbered_row_by_row_from_the_bottom(int x, int y, int index)
                        {
                            Assert.That(GridIndex.ToIndex(x, y, 3), Is.EqualTo(index));
                        }

                        [Test]
                        public void Every_index_turns_back_into_its_square()
                        {
                            for (int index = 0; index < 6; index++)
                            {
                                int x = GridIndex.ToX(index, 3);
                                int y = GridIndex.ToY(index, 3);
                                Assert.That(GridIndex.ToIndex(x, y, 3), Is.EqualTo(index));
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists GridIndexTests under Emberfall.Tests with five tests, one for each [TestCase] row and one more, and Run All turns them all green beside the earlier tests. After step 5, three of the four rows turn red, such as (2, 0, 2) with `Expected: 2` and `But was:  6`, and so does Every_index_turns_back_into_its_square. Put back, everything is green again.
                    """,
                Troubleshooting = """
                    - GridIndexTests doesn't appear: it's not in Assets/Scripts/Tests, the folder with Emberfall.Tests.
                    - `The type or namespace name 'GridIndex' could not be found`: GridIndex.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - Red errors about MonoBehaviour in GridIndex.cs: Unity's template is still in it. Replace everything in the file.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.3.2.d1",
                Prompt = """
                    Ayla's bag is a list of 6 slots, 3 wide, numbered row by row from the bottom. Picking (0, 0) works, but then the Console shows an ArgumentOutOfRangeException, because the index for (2, 0) comes out as 6. Fix the formula so it logs:

                    ```text
                    (0, 0): Rope
                    (2, 0): Bread
                    (1, 1): Knife
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Bag").AddComponent<Bag>();
                    Application.Run();

                    public class Bag : MonoBehaviour
                    {
                        void Start()
                        {
                            List<string> slots = ["Rope", "Torch", "Bread", "Map", "Knife", "Flint"];
                            int width = 3;
                            Vector2Int[] picks = [new Vector2Int(0, 0), new Vector2Int(2, 0), new Vector2Int(1, 1)];
                            foreach (Vector2Int pick in picks)
                            {
                                int index = pick.x * width + pick.y;
                                Debug.Log($"{pick}: {slots[index]}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "(0, 0): Rope\n(2, 0): Bread\n(1, 1): Knife",
                Hint = "Each whole row up skips a whole width of slots. Which coordinate counts rows?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Bag").AddComponent<Bag>();
                    Application.Run();

                    public class Bag : MonoBehaviour
                    {
                        void Start()
                        {
                            List<string> slots = ["Rope", "Torch", "Bread", "Map", "Knife", "Flint"];
                            int width = 3;
                            Vector2Int[] picks = [new Vector2Int(0, 0), new Vector2Int(2, 0), new Vector2Int(1, 1)];
                            foreach (Vector2Int pick in picks)
                            {
                                int index = pick.y * width + pick.x;
                                Debug.Log($"{pick}: {slots[index]}");
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.3.2.d2",
                Prompt = """
                    The rooms are kept as `_rooms[x, y]`, 3 wide and 2 high. This logs `Ayla is in the Well.` for (1, 0), where the Larder is, and then the Console shows an IndexOutOfRangeException for (2, 1). Fix it so it logs:

                    ```text
                    Ayla is in the Larder.
                    Ayla is in the Vault.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Cellar").AddComponent<Cellar>();
                    Application.Run();

                    public class Cellar : MonoBehaviour
                    {
                        private readonly string[,] _rooms = new string[3, 2];

                        void Start()
                        {
                            _rooms[0, 0] = "Stairs";
                            _rooms[1, 0] = "Larder";
                            _rooms[2, 0] = "Cistern";
                            _rooms[0, 1] = "Well";
                            _rooms[1, 1] = "Crypt";
                            _rooms[2, 1] = "Vault";
                            Visit(new Vector2Int(1, 0));
                            Visit(new Vector2Int(2, 1));
                        }

                        private void Visit(Vector2Int square)
                        {
                            Debug.Log($"Ayla is in the {_rooms[square.y, square.x]}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla is in the Larder.\nAyla is in the Vault.",
                Hint = "The grid is kept with x first. Do the indexes go in that order?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Cellar").AddComponent<Cellar>();
                    Application.Run();

                    public class Cellar : MonoBehaviour
                    {
                        private readonly string[,] _rooms = new string[3, 2];

                        void Start()
                        {
                            _rooms[0, 0] = "Stairs";
                            _rooms[1, 0] = "Larder";
                            _rooms[2, 0] = "Cistern";
                            _rooms[0, 1] = "Well";
                            _rooms[1, 1] = "Crypt";
                            _rooms[2, 1] = "Vault";
                            Visit(new Vector2Int(1, 0));
                            Visit(new Vector2Int(2, 1));
                        }

                        private void Visit(Vector2Int square)
                        {
                            Debug.Log($"Ayla is in the {_rooms[square.x, square.y]}.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What do the coordinates (3, 2) mean?",
                null,
                ["3 across and 2 up", "3 up and 2 across", "Row 3, column 2, counted from the top", "Square number 32"],
                0,
                "Coordinates are written (x, y): x across first, then y up."),
            new QuizQuestion(
                "In Unity, what is Vector2Int.up?",
                null,
                ["(0, 1)", "(0, -1)", "(1, 0)", "(1, 1)"],
                0,
                "Unity counts y upwards, so up adds 1 to y and leaves x alone."),
            new QuizQuestion(
                "A grid 5 wide is numbered row by row from the bottom. What's the index of (2, 3)?",
                null,
                ["17", "13", "23", "11"],
                0,
                "y * width + x: three whole rows of 5 is 15, and 2 along is 17."),
            new QuizQuestion(
                "Why do Emberfall's rules take x and y as two ints rather than a Vector2Int?",
                null,
                ["Vector2Int is Unity's, and the rules have no engine", "Vector2Int can't hold negative numbers", "Two ints are faster to add", "Vector2Int only works in Update"],
                0,
                "The rules have No Engine References, so Unity's types aren't there. A script hands them position.x and position.y."),
            new QuizQuestion(
                "A map kept as tiles[x, y], with y counting up, prints upside down. What's the fix?",
                null,
                ["Print from the top row down: y from the height - 1 down to 0", "Swap x and y everywhere", "Print x from the right", "Store the grid as tiles[y, x]"],
                0,
                "Text prints from the top, so the top row, the highest y, has to come first."),
        ],
        RecapCards =
        [
            new RecapCard("6.3.2.c1", "What are coordinates?", "The numbers that say where something is on a grid, written (x, y): x across, y up."),
            new RecapCard("6.3.2.c2", "How do you move a Vector2Int one square north?", "position += Vector2Int.up; up is (0, 1), because Unity counts y upwards."),
            new RecapCard("6.3.2.c3", "How do you keep a grid of rooms, and print it north up?", "As rooms[x, y], x first like the coordinates, printed with y from the height - 1 down to 0 and x across inside."),
            new RecapCard("6.3.2.c4", "How do you turn (x, y) into a list index and back?", "index = y * width + x; x = index % width; y = index / width."),
        ],
    };

    private static LessonContent DistancesOnAGrid() => new()
    {
        LessonId = "6.3.3",
        Concept = """
            There's more than one way to measure how far apart two squares are, and each one answers a different question. The **Manhattan distance** is the distance moving only across and up or down: the steps across plus the steps up. The **Chebyshev distance** counts a diagonal step as one: it's the larger of the steps across and the steps up. And the straight-line distance is as the crow flies: the length of a line drawn from one square to the other.

            **Why you'd want it.** How many rooms is the wolf from Ayla? Can it bite her from where it stands? Does her torch light that corner? Which squares are next to hers? Emberfall's rooms have exits north, south, east and west, so the fewest moves between two rooms is the Manhattan distance; a bite that reaches every square around her, corners too, is Chebyshev; a torch's light spreads in a circle, which is the straight line.

            Think of three travellers in a town of square blocks. A carter has to keep to the streets, so he goes along and then up: that's Manhattan, named after the grid of streets in New York. A chess king steps one square any way, diagonals included: Chebyshev. A crow just flies straight there.

            **The smallest program:** all three, in the rules.

            ```
            using Emberfall.Rules;

            Console.WriteLine($"Manhattan: {GridDistance.Manhattan(1, 1, 4, 3)}");
            Console.WriteLine($"Chebyshev: {GridDistance.Chebyshev(1, 1, 4, 3)}");
            Console.WriteLine($"Straight line: {GridDistance.Straight(1, 1, 4, 3):F2}");

            namespace Emberfall.Rules
            {
                public static class GridDistance
                {
                    public static int Manhattan(int x1, int y1, int x2, int y2) => Math.Abs(x2 - x1) + Math.Abs(y2 - y1);

                    public static int Chebyshev(int x1, int y1, int x2, int y2) => Math.Max(Math.Abs(x2 - x1), Math.Abs(y2 - y1));

                    public static double Straight(int x1, int y1, int x2, int y2)
                    {
                        int across = x2 - x1;
                        int up = y2 - y1;
                        return Math.Sqrt(across * across + up * up);
                    }
                }
            }
            ```

            ```text
            Manhattan: 5
            Chebyshev: 3
            Straight line: 3.61
            ```

            **Piece by piece:**

            - From (1, 1) to (4, 3) is 3 across and 2 up.
            - Manhattan adds them: 5 moves through rooms. `Math.Abs` (lesson 1.10.3) makes each one count as positive, so it doesn't matter which square comes first.
            - Chebyshev takes the larger: 3 king's steps, two of them diagonal.
            - Straight is the square root of 3 × 3 + 2 × 2, from the rule of right-angled triangles: the square root of 13, about 3.61. It's the only one that isn't whole, so it's a double.

            **In a script.** `Vector2Int.Distance(a, b)` gives the straight-line distance between two Vector2Ints, as a float. For the other two, a script hands `a.x`, `a.y`, `b.x` and `b.y` to the rules, or works them out with Mathf.Abs and Mathf.Max.

            **Neighbours.** The squares next to one are its neighbours. In four directions they're the squares one step up, right, down and left: Manhattan distance 1. In eight directions the corners count too, Chebyshev distance 1. Keep the directions in an array of Vector2Ints in a fixed order, add each to the square, and keep only those inside the grid:

            ```
            Vector2Int[] fourWays = [Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left];
            ```

            The four corners for eight directions are (1, 1), (1, -1), (-1, -1) and (-1, 1).

            **Which one when:**

            1. Moving through four exits, as between Emberfall's rooms: Manhattan.
            2. Moving one square any way, diagonals counting as one: Chebyshev.
            3. Anything that spreads in a circle, such as light or sound: the straight line.

            **Common mistakes:**

            - Leaving out Math.Abs: from (4, 3) back to (1, 1), Manhattan comes out -5.
            - `Math.Abs(x2 - x1 + y2 - y1)`: the steps cancel. From (0, 0) to (2, -2) it gives 0.
            - The straight line for moves between rooms: nobody walks 3.61 rooms.
            - `int d = Vector2Int.Distance(a, b);` is **CS0266**: Distance gives a float.
            - A neighbour check with `x <= width`: the square just off the edge counts as a neighbour.
            """,
        UnderTheHood = """
            **Always in the same order.** For any two squares, Chebyshev is the smallest of the three, the straight line comes next, and Manhattan is the largest; on a straight line along a row or column, all three agree. That's a handy check on a distance rule: if Chebyshev ever comes out bigger than Manhattan, something's wrong.

            **Skipping the square root.** A square root is slower to work out than a multiplication. To ask "is it within 2.5?", you can compare squares instead: across × across + up × up against 2.5 × 2.5. Vector2Int has this ready: `(b - a).sqrMagnitude` is across² + up², a whole number. Games often check ranges this way.

            **Shapes.** Mark every square within 2 of a point, and each distance draws its own shape: Manhattan a diamond, Chebyshev a square, the straight line a rough circle. That's why a torch measured with Chebyshev lights a square patch: the corners are too bright.

            **Walls get in the way.** Manhattan is the fewest moves only when every door is open. With walls between, the real route can be much longer, and finding it is pathfinding, unit 8.9. Manhattan is still useful there, as a quick guess of how far is left.
            """,
        Examples =
        [
            new WorkedExample(
                "Three distances",
                """
                using Emberfall.Rules;

                Console.WriteLine($"Manhattan: {GridDistance.Manhattan(1, 1, 4, 3)}");
                Console.WriteLine($"Chebyshev: {GridDistance.Chebyshev(1, 1, 4, 3)}");
                Console.WriteLine($"Straight line: {GridDistance.Straight(1, 1, 4, 3):F2}");

                namespace Emberfall.Rules
                {
                    public static class GridDistance
                    {
                        public static int Manhattan(int x1, int y1, int x2, int y2) => Math.Abs(x2 - x1) + Math.Abs(y2 - y1);

                        public static int Chebyshev(int x1, int y1, int x2, int y2) => Math.Max(Math.Abs(x2 - x1), Math.Abs(y2 - y1));

                        public static double Straight(int x1, int y1, int x2, int y2)
                        {
                            int across = x2 - x1;
                            int up = y2 - y1;
                            return Math.Sqrt(across * across + up * up);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Manhattan: 5
                Chebyshev: 3
                Straight line: 3.61
                ```

                Each method takes two squares as four ints, because the rules have no Vector2Int. Manhattan and Chebyshev are whole numbers; the straight line is a double, shown to two places with `:F2`.

                **Try this:** swap the two squares, `(4, 3, 1, 1)`. Every distance stays the same, thanks to Math.Abs, and squaring a negative number gives a positive one.
                """),
            new WorkedExample(
                "How far is the wolf?",
                """
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<Senses>();
                Application.Run();

                public class Senses : MonoBehaviour
                {
                    void Start()
                    {
                        Vector2Int ayla = new Vector2Int(1, 1);
                        Vector2Int wolf = new Vector2Int(4, 3);
                        int rooms = Mathf.Abs(wolf.x - ayla.x) + Mathf.Abs(wolf.y - ayla.y);
                        float crow = Vector2Int.Distance(ayla, wolf);
                        Debug.Log($"The wolf is {rooms} rooms away, or {crow:F2} as the crow flies.");
                        Debug.Log($"Squared, that's {(wolf - ayla).sqrMagnitude}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The wolf is 5 rooms away, or 3.61 as the crow flies.
                Squared, that's 13.
                ```

                The same two squares as before, now as Vector2Ints in a script. Vector2Int.Distance does the straight line for you, as a float. `wolf - ayla` is the step from Ayla to the wolf, (3, 2), and its sqrMagnitude is 3 × 3 + 2 × 2: the straight-line distance before the square root.

                **Try this:** move the wolf to (1, 4). Now it's 3 rooms away and exactly 3.00 as the crow flies: along a column, the distances agree.
                """),
            new WorkedExample(
                "Neighbours, four ways and eight",
                """
                using Sharpen.Engine;

                new GameObject("Map").AddComponent<Neighbours>();
                Application.Run();

                public class Neighbours : MonoBehaviour
                {
                    private static readonly Vector2Int[] FourWays = [Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left];
                    private static readonly Vector2Int[] EightWays =
                    [
                        Vector2Int.up, new Vector2Int(1, 1), Vector2Int.right, new Vector2Int(1, -1),
                        Vector2Int.down, new Vector2Int(-1, -1), Vector2Int.left, new Vector2Int(-1, 1),
                    ];

                    private readonly int _width = 4;
                    private readonly int _height = 3;

                    void Start()
                    {
                        Show(new Vector2Int(1, 1), FourWays);
                        Show(new Vector2Int(0, 0), FourWays);
                        Show(new Vector2Int(0, 0), EightWays);
                    }

                    private void Show(Vector2Int square, Vector2Int[] directions)
                    {
                        List<Vector2Int> found = new List<Vector2Int>();
                        foreach (Vector2Int direction in directions)
                        {
                            Vector2Int next = square + direction;
                            if (next.x >= 0 && next.x < _width && next.y >= 0 && next.y < _height)
                            {
                                found.Add(next);
                            }
                        }

                        Debug.Log($"{square}, {directions.Length} ways: {string.Join(" ", found)}");
                    }
                }
                """,
                """
                This prints:

                ```text
                (1, 1), 4 ways: (1, 2) (2, 1) (1, 0) (0, 1)
                (0, 0), 4 ways: (0, 1) (1, 0)
                (0, 0), 8 ways: (0, 1) (1, 1) (1, 0)
                ```

                The directions go round clockwise from north, so the neighbours always come out in the same order. (1, 1) is in the middle of the grid, and has all four. (0, 0) is a corner: down and left are off the grid, so it keeps only two, or three with the diagonals.

                **Try this:** show (1, 1) with EightWays. All eight of its neighbours are inside the grid.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(GridDistance.Manhattan(0, 0, 3, -2));
                """,
                "With Manhattan as in the lesson, what does this print?",
                ["5", "1", "3", "13"],
                0,
                "3 across and 2 down. Math.Abs makes the -2 count as 2, and 3 + 2 is 5."),
            new PredictQuestion(
                """
                Console.WriteLine(GridDistance.Chebyshev(2, 2, 5, 4));
                """,
                "With Chebyshev as in the lesson, what does this print?",
                ["3", "5", "2", "4"],
                0,
                "3 across and 2 up, and Chebyshev takes the larger: 3. Two of the king's steps go diagonally."),
            new PredictQuestion(
                """
                // A square in the corner of a 10 by 10 grid,
                // with neighbours in eight directions.
                Show(new Vector2Int(0, 9), EightWays);
                """,
                "How many neighbours does it list?",
                ["3", "8", "5", "2"],
                0,
                "In a corner, five of the eight directions lead off the grid. Only right, down and the diagonal between them are left."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.3.3.e1",
                Tier = ExerciseTier.Core,
                Title = "The king's steps",
                Prompt = """
                    This rule has Manhattan. Add `Chebyshev(int x1, int y1, int x2, int y2)` to GridDistance: the larger of the steps across and the steps up. Then print it for the same squares:

                    ```text
                    Manhattan: 5
                    Chebyshev: 3
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Console.WriteLine($"Manhattan: {GridDistance.Manhattan(1, 1, 4, 3)}");

                    namespace Emberfall.Rules
                    {
                        public static class GridDistance
                        {
                            public static int Manhattan(int x1, int y1, int x2, int y2) => Math.Abs(x2 - x1) + Math.Abs(y2 - y1);
                        }
                    }
                    """,
                ExpectedOutput = "Manhattan: 5\nChebyshev: 3",
                MustContain = ["GridDistance.Chebyshev(", "Math.Max("],
                MustNotContain = ["Chebyshev: 3"],
                Hint = "Like Manhattan, but Math.Max of the two Math.Abs parts instead of adding them.",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine($"Manhattan: {GridDistance.Manhattan(1, 1, 4, 3)}");
                    Console.WriteLine($"Chebyshev: {GridDistance.Chebyshev(1, 1, 4, 3)}");

                    namespace Emberfall.Rules
                    {
                        public static class GridDistance
                        {
                            public static int Manhattan(int x1, int y1, int x2, int y2) => Math.Abs(x2 - x1) + Math.Abs(y2 - y1);

                            public static int Chebyshev(int x1, int y1, int x2, int y2) => Math.Max(Math.Abs(x2 - x1), Math.Abs(y2 - y1));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.3.e2",
                Tier = ExerciseTier.Core,
                Title = "What the torch lights",
                Prompt = """
                    Write a program with a game object called `Torch` holding a script `Torch`. The torch stands at (2, 2), and lights every square within 2.5 of it as the crow flies. Check (3, 3), (4, 2), (4, 4) and (0, 1), from an array, with `Vector2Int.Distance`, logging each distance to two places:

                    ```text
                    (3, 3) is 1.41 from the torch: lit.
                    (4, 2) is 2.00 from the torch: lit.
                    (4, 4) is 2.83 from the torch: dark.
                    (0, 1) is 2.24 from the torch: lit.
                    ```
                    """,
                ExpectedOutput = "(3, 3) is 1.41 from the torch: lit.\n(4, 2) is 2.00 from the torch: lit.\n(4, 4) is 2.83 from the torch: dark.\n(0, 1) is 2.24 from the torch: lit.",
                MustContain = ["Vector2Int.Distance(", ":F2}"],
                MustNotContain = ["1.41", "2.83"],
                Hint = "Keep the distance in a float, compare it with 2.5f to choose lit or dark, and show it with :F2.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        void Start()
                        {
                            Vector2Int torch = new Vector2Int(2, 2);
                            Vector2Int[] squares = [new Vector2Int(3, 3), new Vector2Int(4, 2), new Vector2Int(4, 4), new Vector2Int(0, 1)];
                            foreach (Vector2Int square in squares)
                            {
                                float distance = Vector2Int.Distance(torch, square);
                                string light = distance <= 2.5f ? "lit" : "dark";
                                Debug.Log($"{square} is {distance:F2} from the torch: {light}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Moves between rooms",
                Prompt = """
                    Emberfall's rooms have exits north, south, east and west, so with every door open, the fewest moves between two rooms is the Manhattan distance. Write a plain program, with no engine, with `GridDistance.Manhattan` in namespace Emberfall.Rules, and print the moves for these pairs of rooms:

                    ```text
                    From (0, 0) to (3, 2): 5 moves
                    From (4, 1) to (2, 0): 3 moves
                    From (1, 3) to (1, 3): 0 moves
                    From (0, 4) to (3, 0): 7 moves
                    ```
                    """,
                ExpectedOutput = "From (0, 0) to (3, 2): 5 moves\nFrom (4, 1) to (2, 0): 3 moves\nFrom (1, 3) to (1, 3): 0 moves\nFrom (0, 4) to (3, 0): 7 moves",
                MustContain = ["namespace Emberfall.Rules", "Math.Abs("],
                MustNotContain = ["Sharpen.Engine", "Vector2Int", ": 5 moves"],
                Hint = "Manhattan is Math.Abs(x2 - x1) + Math.Abs(y2 - y1). A small method that prints one line saves writing the WriteLine four times.",
                Solution = """
                    using Emberfall.Rules;

                    Show(0, 0, 3, 2);
                    Show(4, 1, 2, 0);
                    Show(1, 3, 1, 3);
                    Show(0, 4, 3, 0);

                    void Show(int x1, int y1, int x2, int y2)
                    {
                        Console.WriteLine($"From ({x1}, {y1}) to ({x2}, {y2}): {GridDistance.Manhattan(x1, y1, x2, y2)} moves");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class GridDistance
                        {
                            public static int Manhattan(int x1, int y1, int x2, int y2) => Math.Abs(x2 - x1) + Math.Abs(y2 - y1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Corners count too",
                Prompt = """
                    This lists a square's neighbours in four directions. Add an `EightWays` array, clockwise from north like the lesson's, and show (3, 2), the north-east corner of this 4 by 3 grid, both ways:

                    ```text
                    (3, 2), 4 ways: (3, 1) (2, 2)
                    (3, 2), 8 ways: (3, 1) (2, 1) (2, 2)
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Map").AddComponent<Neighbours>();
                    Application.Run();

                    public class Neighbours : MonoBehaviour
                    {
                        private static readonly Vector2Int[] FourWays = [Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left];

                        private readonly int _width = 4;
                        private readonly int _height = 3;

                        void Start()
                        {
                            Show(new Vector2Int(3, 2), FourWays);
                        }

                        private void Show(Vector2Int square, Vector2Int[] directions)
                        {
                            List<Vector2Int> found = new List<Vector2Int>();
                            foreach (Vector2Int direction in directions)
                            {
                                Vector2Int next = square + direction;
                                if (next.x >= 0 && next.x < _width && next.y >= 0 && next.y < _height)
                                {
                                    found.Add(next);
                                }
                            }

                            Debug.Log($"{square}, {directions.Length} ways: {string.Join(" ", found)}");
                        }
                    }
                    """,
                ExpectedOutput = "(3, 2), 4 ways: (3, 1) (2, 2)\n(3, 2), 8 ways: (3, 1) (2, 1) (2, 2)",
                MustContain = ["EightWays", "new Vector2Int(-1, -1)"],
                MustNotContain = ["(2, 1) (2, 2)"],
                Hint = "Eight ways: up, (1, 1), right, (1, -1), down, (-1, -1), left, (-1, 1). Show checks the edges already.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Map").AddComponent<Neighbours>();
                    Application.Run();

                    public class Neighbours : MonoBehaviour
                    {
                        private static readonly Vector2Int[] FourWays = [Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left];
                        private static readonly Vector2Int[] EightWays =
                        [
                            Vector2Int.up, new Vector2Int(1, 1), Vector2Int.right, new Vector2Int(1, -1),
                            Vector2Int.down, new Vector2Int(-1, -1), Vector2Int.left, new Vector2Int(-1, 1),
                        ];

                        private readonly int _width = 4;
                        private readonly int _height = 3;

                        void Start()
                        {
                            Show(new Vector2Int(3, 2), FourWays);
                            Show(new Vector2Int(3, 2), EightWays);
                        }

                        private void Show(Vector2Int square, Vector2Int[] directions)
                        {
                            List<Vector2Int> found = new List<Vector2Int>();
                            foreach (Vector2Int direction in directions)
                            {
                                Vector2Int next = square + direction;
                                if (next.x >= 0 && next.x < _width && next.y >= 0 && next.y < _height)
                                {
                                    found.Add(next);
                                }
                            }

                            Debug.Log($"{square}, {directions.Length} ways: {string.Join(" ", found)}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: distances, tested",
                Prompt = """
                    Without looking back, write `GridDistance` in namespace Emberfall.Rules, with Manhattan and Chebyshev taking `(int x1, int y1, int x2, int y2)`, and NUnit tests for them in `GridDistanceTests`: `Manhattan_adds_the_steps_across_and_up` with the cases (1, 1, 4, 3, 5), (4, 3, 1, 1, 5) and (2, 2, 2, 2, 0), and `Chebyshev_takes_the_larger` with (1, 1, 4, 3, 3) and (0, 0, -2, 2, 2), the last number in each being the distance. The report:

                    ```text
                    Passed: GridDistanceTests.Manhattan_adds_the_steps_across_and_up(1, 1, 4, 3, 5)
                    Passed: GridDistanceTests.Manhattan_adds_the_steps_across_and_up(4, 3, 1, 1, 5)
                    Passed: GridDistanceTests.Manhattan_adds_the_steps_across_and_up(2, 2, 2, 2, 0)
                    Passed: GridDistanceTests.Chebyshev_takes_the_larger(1, 1, 4, 3, 3)
                    Passed: GridDistanceTests.Chebyshev_takes_the_larger(0, 0, -2, 2, 2)
                    ```
                    """,
                ExpectedOutput = "Passed: GridDistanceTests.Manhattan_adds_the_steps_across_and_up(1, 1, 4, 3, 5)\nPassed: GridDistanceTests.Manhattan_adds_the_steps_across_and_up(4, 3, 1, 1, 5)\nPassed: GridDistanceTests.Manhattan_adds_the_steps_across_and_up(2, 2, 2, 2, 0)\nPassed: GridDistanceTests.Chebyshev_takes_the_larger(1, 1, 4, 3, 3)\nPassed: GridDistanceTests.Chebyshev_takes_the_larger(0, 0, -2, 2, 2)",
                MustContain = ["using NUnit.Framework;", "[TestCase(", "Is.EqualTo(", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Each test method takes five ints, the four coordinates and the distance, and asserts the rule gives that distance. Put the [TestCase] rows above it.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class GridDistanceTests
                    {
                        [TestCase(1, 1, 4, 3, 5)]
                        [TestCase(4, 3, 1, 1, 5)]
                        [TestCase(2, 2, 2, 2, 0)]
                        public void Manhattan_adds_the_steps_across_and_up(int x1, int y1, int x2, int y2, int distance)
                        {
                            Assert.That(GridDistance.Manhattan(x1, y1, x2, y2), Is.EqualTo(distance));
                        }

                        [TestCase(1, 1, 4, 3, 3)]
                        [TestCase(0, 0, -2, 2, 2)]
                        public void Chebyshev_takes_the_larger(int x1, int y1, int x2, int y2, int distance)
                        {
                            Assert.That(GridDistance.Chebyshev(x1, y1, x2, y2), Is.EqualTo(distance));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class GridDistance
                        {
                            public static int Manhattan(int x1, int y1, int x2, int y2) => Math.Abs(x2 - x1) + Math.Abs(y2 - y1);

                            public static int Chebyshev(int x1, int y1, int x2, int y2) => Math.Max(Math.Abs(x2 - x1), Math.Abs(y2 - y1));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The nearest wolf",
                Prompt = """
                    Write a program with a game object called `Ayla` holding a script `Hunter`. Ayla stands at (2, 1), and wolves at (5, 3), (4, 1), (0, 4) and (2, 5), in a `List<Vector2Int>`. Write `private static int Rooms(Vector2Int a, Vector2Int b)`, the Manhattan distance with Mathf.Abs. Log each wolf's distance, then find the nearest with LINQ's MinBy:

                    ```text
                    Wolf at (5, 3): 5 rooms
                    Wolf at (4, 1): 2 rooms
                    Wolf at (0, 4): 5 rooms
                    Wolf at (2, 5): 4 rooms
                    The nearest is at (4, 1).
                    ```
                    """,
                ExpectedOutput = "Wolf at (5, 3): 5 rooms\nWolf at (4, 1): 2 rooms\nWolf at (0, 4): 5 rooms\nWolf at (2, 5): 4 rooms\nThe nearest is at (4, 1).",
                MustContain = ["Mathf.Abs(", ".MinBy("],
                MustNotContain = ["at (4, 1)."],
                Hint = "wolves.MinBy(wolf => Rooms(ayla, wolf)) gives back the wolf with the smallest distance.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Hunter>();
                    Application.Run();

                    public class Hunter : MonoBehaviour
                    {
                        void Start()
                        {
                            Vector2Int ayla = new Vector2Int(2, 1);
                            List<Vector2Int> wolves = [new Vector2Int(5, 3), new Vector2Int(4, 1), new Vector2Int(0, 4), new Vector2Int(2, 5)];
                            foreach (Vector2Int wolf in wolves)
                            {
                                Debug.Log($"Wolf at {wolf}: {Rooms(ayla, wolf)} rooms");
                            }

                            Vector2Int nearest = wolves.MinBy(wolf => Rooms(ayla, wolf));
                            Debug.Log($"The nearest is at {nearest}.");
                        }

                        private static int Rooms(Vector2Int a, Vector2Int b) => Mathf.Abs(b.x - a.x) + Mathf.Abs(b.y - a.y);
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No square root needed",
                Prompt = """
                    This torch works out a square root for every square. Change it to compare squared distances instead: `(square - torch).sqrMagnitude` against the radius times itself. Log the squared distance, a whole number:

                    ```text
                    (3, 3): squared distance 2, lit.
                    (4, 2): squared distance 4, lit.
                    (4, 4): squared distance 8, dark.
                    (0, 1): squared distance 5, lit.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        void Start()
                        {
                            Vector2Int torch = new Vector2Int(2, 2);
                            float radius = 2.5f;
                            Vector2Int[] squares = [new Vector2Int(3, 3), new Vector2Int(4, 2), new Vector2Int(4, 4), new Vector2Int(0, 1)];
                            foreach (Vector2Int square in squares)
                            {
                                float distance = Vector2Int.Distance(torch, square);
                                string light = distance <= radius ? "lit" : "dark";
                                Debug.Log($"{square}: distance {distance:F2}, {light}.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "(3, 3): squared distance 2, lit.\n(4, 2): squared distance 4, lit.\n(4, 4): squared distance 8, dark.\n(0, 1): squared distance 5, lit.",
                MustContain = [".sqrMagnitude", "radius * radius"],
                MustNotContain = ["Vector2Int.Distance("],
                Hint = "sqrMagnitude is an int: across times across plus up times up. Compare it with radius * radius, which is 6.25.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        void Start()
                        {
                            Vector2Int torch = new Vector2Int(2, 2);
                            float radius = 2.5f;
                            Vector2Int[] squares = [new Vector2Int(3, 3), new Vector2Int(4, 2), new Vector2Int(4, 4), new Vector2Int(0, 1)];
                            foreach (Vector2Int square in squares)
                            {
                                int squared = (square - torch).sqrMagnitude;
                                string light = squared <= radius * radius ? "lit" : "dark";
                                Debug.Log($"{square}: squared distance {squared}, {light}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A diamond and a square",
                Prompt = """
                    Write a program with a game object called `Map` holding a script `DistanceMap`, and a `GridDistance` rule in namespace Emberfall.Rules with Manhattan and Chebyshev taking `(int x1, int y1, int x2, int y2)`. The map is 7 wide and 5 high, and Ayla stands in the middle, at (3, 2). Write `Show(string name, Func<int, int, int, int, int> distance)`, which logs the name and a colon, then the map with north at the top, each square showing its distance from Ayla. Call it once with `GridDistance.Manhattan` and once with `GridDistance.Chebyshev`:

                    ```text
                    Manhattan:
                    5432345
                    4321234
                    3210123
                    4321234
                    5432345
                    Chebyshev:
                    3222223
                    3211123
                    3210123
                    3211123
                    3222223
                    ```

                    Look at the shapes the same numbers make: a diamond and a square.
                    """,
                ExpectedOutput = "Manhattan:\n5432345\n4321234\n3210123\n4321234\n5432345\nChebyshev:\n3222223\n3211123\n3210123\n3211123\n3222223",
                MustContain = ["namespace Emberfall.Rules", "Func<int, int, int, int, int>", "GridDistance.Chebyshev", "y--"],
                MustNotContain = ["5432345", "3222223"],
                Hint = "Pass the rule as a method group, without brackets: Show(\"Manhattan\", GridDistance.Manhattan). Inside Show, call distance(_ayla.x, _ayla.y, x, y) for each square, rows from the top down.",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    new GameObject("Map").AddComponent<DistanceMap>();
                    Application.Run();

                    public class DistanceMap : MonoBehaviour
                    {
                        private const int Width = 7;
                        private const int Height = 5;
                        private readonly Vector2Int _ayla = new Vector2Int(3, 2);

                        void Start()
                        {
                            Show("Manhattan", GridDistance.Manhattan);
                            Show("Chebyshev", GridDistance.Chebyshev);
                        }

                        private void Show(string name, Func<int, int, int, int, int> distance)
                        {
                            Debug.Log($"{name}:");
                            for (int y = Height - 1; y >= 0; y--)
                            {
                                string row = "";
                                for (int x = 0; x < Width; x++)
                                {
                                    row += distance(_ayla.x, _ayla.y, x, y);
                                }

                                Debug.Log(row);
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class GridDistance
                        {
                            public static int Manhattan(int x1, int y1, int x2, int y2) => Math.Abs(x2 - x1) + Math.Abs(y2 - y1);

                            public static int Chebyshev(int x1, int y1, int x2, int y2) => Math.Max(Math.Abs(x2 - x1), Math.Abs(y2 - y1));
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.3.3.pc1",
                Title = "Distances, tested in Unity",
                Steps = """
                    1. Open Practice and the Test Runner (Window > General > Test Runner).
                    2. Click Assets/Scripts/Rules, make a MonoBehaviour Script called GridDistance, and replace everything in it with the first file below. It uses Math, so it says `using System;`.
                    3. Click Assets/Scripts/Tests, make a C# Test Script called GridDistanceTests, and replace everything in it with the second file: the tests from exercise 5, with a test of the straight line, which checks a double with Within (lesson 5.11.5).
                    4. Save both, switch to Unity, and click Run All in the EditMode tab.
                    5. In GridDistance.cs, take out both `Math.Abs(` calls from Manhattan, with their closing brackets, so it reads `(x2 - x1) + (y2 - y1)`. Save, Run All again, then put them back.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public static class GridDistance
                        {
                            public static int Manhattan(int x1, int y1, int x2, int y2) => Math.Abs(x2 - x1) + Math.Abs(y2 - y1);

                            public static int Chebyshev(int x1, int y1, int x2, int y2) => Math.Max(Math.Abs(x2 - x1), Math.Abs(y2 - y1));

                            public static double Straight(int x1, int y1, int x2, int y2)
                            {
                                int across = x2 - x1;
                                int up = y2 - y1;
                                return Math.Sqrt(across * across + up * up);
                            }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class GridDistanceTests
                    {
                        [TestCase(1, 1, 4, 3, 5)]
                        [TestCase(4, 3, 1, 1, 5)]
                        [TestCase(2, 2, 2, 2, 0)]
                        public void Manhattan_adds_the_steps_across_and_up(int x1, int y1, int x2, int y2, int distance)
                        {
                            Assert.That(GridDistance.Manhattan(x1, y1, x2, y2), Is.EqualTo(distance));
                        }

                        [TestCase(1, 1, 4, 3, 3)]
                        [TestCase(0, 0, -2, 2, 2)]
                        public void Chebyshev_takes_the_larger(int x1, int y1, int x2, int y2, int distance)
                        {
                            Assert.That(GridDistance.Chebyshev(x1, y1, x2, y2), Is.EqualTo(distance));
                        }

                        [Test]
                        public void The_straight_line_is_the_root_of_the_squares()
                        {
                            Assert.That(GridDistance.Straight(1, 1, 4, 5), Is.EqualTo(5.0).Within(0.0001));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists GridDistanceTests under Emberfall.Tests with six tests, and Run All turns them all green. 3 across and 4 up is a straight line of exactly 5. After step 5, the case (4, 3, 1, 1, 5) turns red with `Expected: 5` and `But was:  -5`; the others still pass, because their steps are already positive. Put back, all green.
                    """,
                Troubleshooting = """
                    - `The name 'Math' does not exist in the current context`: GridDistance.cs is missing `using System;`.
                    - GridDistanceTests doesn't appear: it's not in Assets/Scripts/Tests.
                    - Red errors about MonoBehaviour in GridDistance.cs: Unity's template is still in it. Replace everything in the file.
                    """,
            },
            new PcTask
            {
                Id = "6.3.3.pc2",
                Title = "Neighbours in a Unity script",
                Steps = """
                    1. Open the Game Maths scene. Click Assets/Scripts/Game, make a MonoBehaviour Script called Neighbours, and replace everything in it with the code below: the lesson's example, as Unity has it, with arrays written the C# 9 way.
                    2. Choose + > Create Empty in the Hierarchy, rename it Neighbours, and add the script. Save the scene, press Play, read the Console window, and stop.

                    ```
                    using System.Collections.Generic;
                    using UnityEngine;

                    public class Neighbours : MonoBehaviour
                    {
                        private static readonly Vector2Int[] FourWays = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
                        private static readonly Vector2Int[] EightWays =
                        {
                            Vector2Int.up, new Vector2Int(1, 1), Vector2Int.right, new Vector2Int(1, -1),
                            Vector2Int.down, new Vector2Int(-1, -1), Vector2Int.left, new Vector2Int(-1, 1),
                        };

                        [SerializeField] private int _width = 4;
                        [SerializeField] private int _height = 3;

                        void Start()
                        {
                            Show(new Vector2Int(1, 1), FourWays);
                            Show(new Vector2Int(0, 0), FourWays);
                            Show(new Vector2Int(0, 0), EightWays);
                        }

                        private void Show(Vector2Int square, Vector2Int[] directions)
                        {
                            List<Vector2Int> found = new List<Vector2Int>();
                            foreach (Vector2Int direction in directions)
                            {
                                Vector2Int next = square + direction;
                                if (next.x >= 0 && next.x < _width && next.y >= 0 && next.y < _height)
                                {
                                    found.Add(next);
                                }
                            }

                            Debug.Log($"{square}, {directions.Length} ways: {string.Join(" ", found)}");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `(1, 1), 4 ways: (1, 2) (2, 1) (1, 0) (0, 1)`, then `(0, 0), 4 ways: (0, 1) (1, 0)`, then `(0, 0), 8 ways: (0, 1) (1, 1) (1, 0)`. The width and height show in the Inspector: set Width to 2 and play again, and (1, 1) loses its east neighbour, (2, 1), which is now off the grid.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'List<>' could not be found`: add `using System.Collections.Generic;` at the top.
                    - Errors on the arrays' lines in Unity 6: they were written with square brackets, as on your phone. C# 9 needs the braces, `{ ... }`, as written here.
                    - The neighbours come out in a different order: the directions in the arrays aren't in the same order as the lesson's.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.3.3.d1",
                Prompt = """
                    The way back can't be shorter than the way there, but this prints `From (4, 3) to (1, 1): -5 moves`. Fix the rule so both lines agree:

                    ```text
                    From (4, 3) to (1, 1): 5 moves
                    From (1, 1) to (4, 3): 5 moves
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    Console.WriteLine($"From (4, 3) to (1, 1): {GridDistance.Manhattan(4, 3, 1, 1)} moves");
                    Console.WriteLine($"From (1, 1) to (4, 3): {GridDistance.Manhattan(1, 1, 4, 3)} moves");

                    namespace Emberfall.Rules
                    {
                        public static class GridDistance
                        {
                            public static int Manhattan(int x1, int y1, int x2, int y2) => (x2 - x1) + (y2 - y1);
                        }
                    }
                    """,
                ExpectedOutput = "From (4, 3) to (1, 1): 5 moves\nFrom (1, 1) to (4, 3): 5 moves",
                Hint = "Going west or south makes a step negative. Which Math method makes every step count as positive?",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine($"From (4, 3) to (1, 1): {GridDistance.Manhattan(4, 3, 1, 1)} moves");
                    Console.WriteLine($"From (1, 1) to (4, 3): {GridDistance.Manhattan(1, 1, 4, 3)} moves");

                    namespace Emberfall.Rules
                    {
                        public static class GridDistance
                        {
                            public static int Manhattan(int x1, int y1, int x2, int y2) => Math.Abs(x2 - x1) + Math.Abs(y2 - y1);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.3.3.d2",
                Prompt = """
                    The grid is 4 wide, so x runs from 0 to 3, but this lists (4, 1), off the east edge, as a neighbour of (3, 1). Fix the check so it logs:

                    ```text
                    (3, 1): (3, 2) (3, 0) (2, 1)
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Map").AddComponent<Neighbours>();
                    Application.Run();

                    public class Neighbours : MonoBehaviour
                    {
                        private readonly int _width = 4;
                        private readonly int _height = 3;

                        void Start()
                        {
                            Vector2Int square = new Vector2Int(3, 1);
                            Vector2Int[] fourWays = [Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left];
                            List<Vector2Int> found = new List<Vector2Int>();
                            foreach (Vector2Int direction in fourWays)
                            {
                                Vector2Int next = square + direction;
                                if (next.x >= 0 && next.x <= _width && next.y >= 0 && next.y <= _height)
                                {
                                    found.Add(next);
                                }
                            }

                            Debug.Log($"{square}: {string.Join(" ", found)}");
                        }
                    }
                    """,
                ExpectedOutput = "(3, 1): (3, 2) (3, 0) (2, 1)",
                Hint = "The last square along a row is width - 1. Which comparison stops at it?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Map").AddComponent<Neighbours>();
                    Application.Run();

                    public class Neighbours : MonoBehaviour
                    {
                        private readonly int _width = 4;
                        private readonly int _height = 3;

                        void Start()
                        {
                            Vector2Int square = new Vector2Int(3, 1);
                            Vector2Int[] fourWays = [Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left];
                            List<Vector2Int> found = new List<Vector2Int>();
                            foreach (Vector2Int direction in fourWays)
                            {
                                Vector2Int next = square + direction;
                                if (next.x >= 0 && next.x < _width && next.y >= 0 && next.y < _height)
                                {
                                    found.Add(next);
                                }
                            }

                            Debug.Log($"{square}: {string.Join(" ", found)}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the Manhattan distance from (1, 1) to (4, 3)?",
                null,
                ["5", "3", "3.61", "13"],
                0,
                "3 across plus 2 up. Manhattan moves only across and up or down, so the steps add."),
            new QuizQuestion(
                "A chess king steps one square any way, diagonals too. Which distance counts its moves?",
                null,
                ["Chebyshev: the larger of the steps across and up", "Manhattan: the steps across plus up", "The straight line", "None of them"],
                0,
                "A diagonal step does one across and one up at once, so only the larger count matters."),
            new QuizQuestion(
                "What does Vector2Int.Distance(a, b) give?",
                null,
                ["The straight-line distance, as a float", "The Manhattan distance, as an int", "The Chebyshev distance, as an int", "The squared distance"],
                0,
                "It's the length of the line between them. For the squared distance, use (b - a).sqrMagnitude."),
            new QuizQuestion(
                "A torch lights everything within 3 squares, spreading evenly in every direction. Which distance fits?",
                null,
                ["The straight line", "Manhattan", "Chebyshev", "Any of them: they're always equal"],
                0,
                "Light spreads in a circle. Manhattan would light a diamond and Chebyshev a square."),
            new QuizQuestion(
                "Which squares are a square's neighbours in four directions?",
                null,
                ["The ones one step up, right, down and left, inside the grid", "Every square within 4", "The four corners around it", "The square itself and the three after it"],
                0,
                "Four directions are the four steps north, east, south and west; any that leave the grid are skipped."),
        ],
        RecapCards =
        [
            new RecapCard("6.3.3.c1", "What is the Manhattan distance?", "The steps across plus the steps up: Math.Abs(x2 - x1) + Math.Abs(y2 - y1). The fewest moves through four exits."),
            new RecapCard("6.3.3.c2", "What is the Chebyshev distance?", "The larger of the steps across and up, with a diagonal step counting as one: Math.Max of the two."),
            new RecapCard("6.3.3.c3", "How do you get the straight-line distance between two Vector2Ints?", "Vector2Int.Distance(a, b), a float. In the rules, Math.Sqrt(across * across + up * up)."),
            new RecapCard("6.3.3.c4", "How do you find a square's neighbours?", "Add each direction in a fixed array, four or eight of them, to the square, and keep only the results inside the grid."),
        ],
    };

    private static LessonContent LerpAndInverseLerp() => new()
    {
        LessonId = "6.3.4",
        Concept = """
            **Interpolation** is working out a value part of the way between two others, such as the halfway point between 10 and 20. The simplest kind goes in a straight line, and games use it so much that it has a short name: **lerp**, for linear interpolation. `Mathf.Lerp(a, b, t)` gives the value t of the way from a to b, with t from 0 to 1. `Mathf.InverseLerp(a, b, value)` goes the other way: given a value, it says how far from a to b it is, as a number from 0 to 1.

            **Why you'd want it.** Ayla has 45 of 90 health, and her health bar is 20 characters long. How full is it? InverseLerp says she's 0.5 of the way from 0 to 90; Lerp turns 0.5 of the way from 0 to 20 into 10 characters. The same pair fills an experience bar, dims the light as dusk falls, and moves a price between two towns' prices.

            Think of the road from Ashford to Brindle, 20 miles long. "A quarter of the way along" is mile 5: that's lerp. "I'm at mile 15; how far along am I?" is three quarters: that's inverse lerp.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Ayla").AddComponent<HealthBar>();
            Application.Run();

            public class HealthBar : MonoBehaviour
            {
                void Start()
                {
                    float health = 45f;
                    float fraction = Mathf.InverseLerp(0f, 90f, health);
                    float width = Mathf.Lerp(0f, 20f, fraction);
                    Debug.Log($"{health} of 90 is {fraction} of the way, so the bar is {width} long.");
                }
            }
            ```

            ```text
            45 of 90 is 0.5 of the way, so the bar is 10 long.
            ```

            **Piece by piece:**

            - `Mathf.InverseLerp(0f, 90f, health)` works out (value - a) / (b - a): (45 - 0) / (90 - 0), which is 0.5.
            - `Mathf.Lerp(0f, 20f, fraction)` works out a + (b - a) × t: 0 + 20 × 0.5, which is 10.
            - t is how far along: 0 gives a, 1 gives b, and 0.5 the point halfway between.

            **Both stay inside.** Unity's Lerp clamps t between 0 and 1 first, so `Mathf.Lerp(0f, 20f, 1.5f)` is 20, never 30. InverseLerp clamps its answer the same way: a value past b gives 1, and one before a gives 0. When you do want the line to carry on past the ends, `Mathf.LerpUnclamped(0f, 20f, 1.5f)` gives 30.

            **Either way round.** a can be bigger than b: `Mathf.Lerp(1f, 0.2f, 0.5f)` is 0.6, halfway down from 1 to 0.2. InverseLerp with a equal to b has no road to measure along, and gives 0.

            **Counted at the end.** Lerp gives a float. When the answer is counted, such as characters in a bar, round it once, the way lesson 6.3.1 showed.

            **In the rules.** Mathf is Unity's, so Emberfall's rules write their own, in a line each:

            ```
            public static double Lerp(double a, double b, double t) => a + (b - a) * Math.Clamp(t, 0.0, 1.0);

            public static double InverseLerp(double a, double b, double value) =>
                a == b ? 0.0 : Math.Clamp((value - a) / (b - a), 0.0, 1.0);
            ```

            **The rules:**

            1. Lerp(a, b, t): the value t of the way from a to b, with t from 0 to 1.
            2. InverseLerp(a, b, value): how far value is from a to b, from 0 to 1.
            3. Both clamp. LerpUnclamped carries on past the ends.
            4. Lerp's answer is a float: round it when it becomes counted.
            5. In the rules, write them with doubles and Math.Clamp.

            **Common mistakes:**

            - t as a percentage: `Mathf.Lerp(0f, 20f, 50f)` is 20, clamped. t runs from 0 to 1, not 0 to 100.
            - The arguments in the wrong order: InverseLerp takes the start, the end, then the value.
            - Integer division in a rule's own InverseLerp: (300 - 250) / (450 - 250) with ints is 0, all the way until the end.
            - Expecting Lerp to go past the end: use LerpUnclamped, on purpose.
            """,
        UnderTheHood = """
            **Two ways to write it.** a + (b - a) × t is the same as a × (1 - t) + b × t: a little less of a and a little more of b as t grows. Unity's Lerp uses the first; both draw the same straight line.

            **Each undoes the other.** InverseLerp is Lerp's formula solved for t, so `Mathf.Lerp(a, b, Mathf.InverseLerp(a, b, value))` gives back value, for any value between a and b. Lesson 6.3.7 uses that pair to turn a value in one range into a value in another.

            **Floats again.** Lerp works in floats, so an answer can land a hair off: `Mathf.Lerp(0f, 100f, 0.3f)` is 30.000002, because 0.3f isn't exactly three tenths. Rounding to a whole number, or showing a few decimal places, hides it.

            **A common shortcut.** Many Unity scripts write `current = Mathf.Lerp(current, target, 0.1f);` in Update, so each frame moves a tenth of what's left. It glides and slows as it nears the target, but it never quite arrives, and it moves faster on a faster computer, which takes more frames a second. Lesson 6.3.5 shows easing that ends on time.
            """,
        Examples =
        [
            new WorkedExample(
                "Half the health, half the bar",
                """
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<HealthBar>();
                Application.Run();

                public class HealthBar : MonoBehaviour
                {
                    void Start()
                    {
                        float health = 45f;
                        float fraction = Mathf.InverseLerp(0f, 90f, health);
                        float width = Mathf.Lerp(0f, 20f, fraction);
                        Debug.Log($"{health} of 90 is {fraction} of the way, so the bar is {width} long.");
                    }
                }
                """,
                """
                This prints:

                ```text
                45 of 90 is 0.5 of the way, so the bar is 10 long.
                ```

                InverseLerp turns health into how far along it is; Lerp turns how far along into a width. The fraction in the middle is what both ends share: half the health is half the bar, whatever the bar's length.

                **Try this:** make the bar 30 long. The fraction stays 0.5, and the width becomes 15.
                """),
            new WorkedExample(
                "A bar drawn in characters",
                """
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<HealthBars>();
                Application.Run();

                public class HealthBars : MonoBehaviour
                {
                    void Start()
                    {
                        int[] readings = [90, 60, 45, 10, 0];
                        foreach (int health in readings)
                        {
                            float fraction = Mathf.InverseLerp(0f, 90f, health);
                            int filled = Mathf.RoundToInt(Mathf.Lerp(0f, 20f, fraction));
                            Debug.Log($"Health {health,2}/90 [{new string('#', filled)}{new string('-', 20 - filled)}]");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Health 90/90 [####################]
                Health 60/90 [#############-------]
                Health 45/90 [##########----------]
                Health 10/90 [##------------------]
                Health  0/90 [--------------------]
                ```

                Health is counted, but InverseLerp takes floats, and an int goes into a float by itself. 60 of 90 is 0.6666667 of the way, which is 13.333334 characters, rounded to 13. `new string('#', filled)` (lesson 6.2.9) draws the full part, and the dashes fill the rest, so every bar is 20 long. `{health,2}` pads the number so the bars line up.

                **Try this:** add 95 to the readings. InverseLerp clamps, so the bar is just full, not longer.
                """),
            new WorkedExample(
                "Through the level, in the rules",
                """
                using Emberfall.Rules;

                int[] readings = [250, 300, 400, 500];
                foreach (int xp in readings)
                {
                    double progress = Interpolation.InverseLerp(250, 450, xp);
                    Console.WriteLine($"{xp} XP: {(int)Math.Round(progress * 100)}% through level 3");
                }

                Console.WriteLine($"Halfway through level 3 is {Interpolation.Lerp(250, 450, 0.5)} XP.");

                namespace Emberfall.Rules
                {
                    public static class Interpolation
                    {
                        public static double Lerp(double a, double b, double t) => a + (b - a) * Math.Clamp(t, 0.0, 1.0);

                        public static double InverseLerp(double a, double b, double value) =>
                            a == b ? 0.0 : Math.Clamp((value - a) / (b - a), 0.0, 1.0);
                    }
                }
                """,
                """
                This prints:

                ```text
                250 XP: 0% through level 3
                300 XP: 25% through level 3
                400 XP: 75% through level 3
                500 XP: 100% through level 3
                Halfway through level 3 is 350 XP.
                ```

                Level 3 runs from 250 XP to 450 XP. The rule's InverseLerp says how far through it each reading is, and 500, past the end, is clamped to all the way. Its Lerp goes back: halfway between 250 and 450 is 350. The ints go into the doubles by themselves, so there's no integer division anywhere.

                **Try this:** take `Math.Clamp(` and its `, 0.0, 1.0)` out of InverseLerp. 500 XP becomes 125% through level 3.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Debug.Log(Mathf.Lerp(10f, 20f, 0.25f));
                """,
                "What does this log?",
                ["12.5", "2.5", "15", "0.25"],
                0,
                "A quarter of the way from 10 to 20: 10 + (20 - 10) × 0.25 is 12.5."),
            new PredictQuestion(
                """
                Debug.Log(Mathf.InverseLerp(20f, 40f, 50f));
                """,
                "What does this log?",
                ["1", "1.5", "2.5", "0.5"],
                0,
                "50 is past the end, and InverseLerp clamps its answer to 1. Without the clamp it would be (50 - 20) / (40 - 20), 1.5."),
            new PredictQuestion(
                """
                Debug.Log(Mathf.Lerp(0f, 20f, 1.5f));
                Debug.Log(Mathf.LerpUnclamped(0f, 20f, 1.5f));
                """,
                "What do these log?",
                ["20, then 30", "30, then 30", "20, then 20", "30, then 20"],
                0,
                "Lerp clamps t to 1 first, so it stops at the end, 20. LerpUnclamped carries the line on: 1.5 of the way is 30."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.3.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The status strip's bar",
                Prompt = """
                    This is the lesson's health bar. On Emberfall's status strip the bar is 30 characters long, and Ayla has 63 of 90 health. Change the program so it logs:

                    ```text
                    63 of 90 is 0.7 of the way, so the bar is 21 long.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<HealthBar>();
                    Application.Run();

                    public class HealthBar : MonoBehaviour
                    {
                        void Start()
                        {
                            float health = 45f;
                            float fraction = Mathf.InverseLerp(0f, 90f, health);
                            float width = Mathf.Lerp(0f, 20f, fraction);
                            Debug.Log($"{health} of 90 is {fraction} of the way, so the bar is {width} long.");
                        }
                    }
                    """,
                ExpectedOutput = "63 of 90 is 0.7 of the way, so the bar is 21 long.",
                MustContain = ["Mathf.InverseLerp(", "Mathf.Lerp(0f, 30f"],
                MustNotContain = ["0.7 of", "21 long"],
                Hint = "Two numbers change: the health, and the end of the Lerp.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<HealthBar>();
                    Application.Run();

                    public class HealthBar : MonoBehaviour
                    {
                        void Start()
                        {
                            float health = 63f;
                            float fraction = Mathf.InverseLerp(0f, 90f, health);
                            float width = Mathf.Lerp(0f, 30f, fraction);
                            Debug.Log($"{health} of 90 is {fraction} of the way, so the bar is {width} long.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Along the caravan road",
                Prompt = """
                    Write a program with a game object called `Caravan` holding a script `Caravan`. The road runs from Ashford, at mile 4, to Brindle, at mile 24. Go through the fractions 0, 0.25, 0.5 and 1 from a float array, and log the mile the caravan has reached at each, with Mathf.Lerp:

                    ```text
                    0 of the way: mile 4
                    0.25 of the way: mile 9
                    0.5 of the way: mile 14
                    1 of the way: mile 24
                    ```
                    """,
                ExpectedOutput = "0 of the way: mile 4\n0.25 of the way: mile 9\n0.5 of the way: mile 14\n1 of the way: mile 24",
                MustContain = ["Mathf.Lerp(4f, 24f", "foreach ("],
                MustNotContain = ["mile 9", "mile 14"],
                Hint = "Mathf.Lerp(4f, 24f, t) for each t. The road starts at 4, not 0, so the start is 4.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Caravan").AddComponent<Caravan>();
                    Application.Run();

                    public class Caravan : MonoBehaviour
                    {
                        void Start()
                        {
                            float[] fractions = [0f, 0.25f, 0.5f, 1f];
                            foreach (float t in fractions)
                            {
                                Debug.Log($"{t} of the way: mile {Mathf.Lerp(4f, 24f, t)}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.4.e3",
                Tier = ExerciseTier.Core,
                Title = "How far through the level",
                Prompt = """
                    Write a program with a game object called `Ayla` holding a script `Progress`. Level 3 runs from 250 XP to 450 XP. For 250, 300, 400 and 500 XP, from an int array, work out how far through the level each is with Mathf.InverseLerp, and log it as a whole percentage, rounded with RoundToInt:

                    ```text
                    250 XP: 0% through level 3
                    300 XP: 25% through level 3
                    400 XP: 75% through level 3
                    500 XP: 100% through level 3
                    ```
                    """,
                ExpectedOutput = "250 XP: 0% through level 3\n300 XP: 25% through level 3\n400 XP: 75% through level 3\n500 XP: 100% through level 3",
                MustContain = ["Mathf.InverseLerp(250f, 450f", "Mathf.RoundToInt("],
                MustNotContain = ["25%", "75%"],
                Hint = "InverseLerp gives 0 to 1. Times 100, rounded to an int, is the percentage.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Progress>();
                    Application.Run();

                    public class Progress : MonoBehaviour
                    {
                        void Start()
                        {
                            int[] readings = [250, 300, 400, 500];
                            foreach (int xp in readings)
                            {
                                float progress = Mathf.InverseLerp(250f, 450f, xp);
                                Debug.Log($"{xp} XP: {Mathf.RoundToInt(progress * 100)}% through level 3");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Dusk, in the rules",
                Prompt = """
                    Write a plain program, with no engine. In namespace Emberfall.Rules, a static class `Interpolation` has `Lerp(double a, double b, double t)`, which clamps t with Math.Clamp. As dusk falls, the light goes from 1 to 0.2. Print the light, to two places, for t = 0, 0.5, 1 and 1.5:

                    ```text
                    t = 0: light 1.00
                    t = 0.5: light 0.60
                    t = 1: light 0.20
                    t = 1.5: light 0.20
                    ```
                    """,
                ExpectedOutput = "t = 0: light 1.00\nt = 0.5: light 0.60\nt = 1: light 0.20\nt = 1.5: light 0.20",
                MustContain = ["namespace Emberfall.Rules", "Math.Clamp(", ":F2}"],
                MustNotContain = ["Sharpen.Engine", "Mathf", "0.60"],
                Hint = "a + (b - a) * Math.Clamp(t, 0.0, 1.0). With a = 1 and b = 0.2, (b - a) is negative, so the light goes down.",
                Solution = """
                    using Emberfall.Rules;

                    double[] times = [0, 0.5, 1, 1.5];
                    foreach (double t in times)
                    {
                        Console.WriteLine($"t = {t}: light {Interpolation.Lerp(1, 0.2, t):F2}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Interpolation
                        {
                            public static double Lerp(double a, double b, double t) => a + (b - a) * Math.Clamp(t, 0.0, 1.0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: a bar of ten",
                Prompt = """
                    Without looking back, write a program with a game object called `Ayla` holding a script `HealthBars`. For health 90, 45, 30 and 0 of 90, from an int array, use InverseLerp and Lerp to work out how many of 10 characters are filled, rounded with RoundToInt, and draw the bar with `#` for the filled part and `-` for the rest:

                    ```text
                    Health 90/90 [##########]
                    Health 45/90 [#####-----]
                    Health 30/90 [###-------]
                    Health 0/90 [----------]
                    ```
                    """,
                ExpectedOutput = "Health 90/90 [##########]\nHealth 45/90 [#####-----]\nHealth 30/90 [###-------]\nHealth 0/90 [----------]",
                MustContain = ["Mathf.InverseLerp(", "Mathf.Lerp(", "Mathf.RoundToInt("],
                MustNotContain = ["#####-----"],
                Hint = "fraction = InverseLerp(0, 90, health); filled = RoundToInt(Lerp(0, 10, fraction)); then new string('#', filled) and new string('-', 10 - filled).",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<HealthBars>();
                    Application.Run();

                    public class HealthBars : MonoBehaviour
                    {
                        void Start()
                        {
                            int[] readings = [90, 45, 30, 0];
                            foreach (int health in readings)
                            {
                                float fraction = Mathf.InverseLerp(0f, 90f, health);
                                int filled = Mathf.RoundToInt(Mathf.Lerp(0f, 10f, fraction));
                                Debug.Log($"Health {health}/90 [{new string('#', filled)}{new string('-', 10 - filled)}]");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Interpolation, tested",
                Prompt = """
                    Write `Interpolation` in namespace Emberfall.Rules, with the lesson's Lerp and InverseLerp, and NUnit tests for them in `InterpolationTests`, each checking doubles with `Within(0.0001)`:

                    1. `Lerp_at_0_is_the_start`: Lerp(10, 20, 0) is 10.
                    2. `Lerp_at_1_is_the_end`: Lerp(10, 20, 1) is 20.
                    3. `Lerp_never_goes_past_the_end`: Lerp(10, 20, 2) is 20.
                    4. `InverseLerp_undoes_Lerp`: InverseLerp(10, 20, Lerp(10, 20, 0.3)) is 0.3.
                    5. `InverseLerp_of_an_empty_range_is_0`: InverseLerp(5, 5, 5) is 0.

                    ```text
                    Passed: InterpolationTests.Lerp_at_0_is_the_start
                    Passed: InterpolationTests.Lerp_at_1_is_the_end
                    Passed: InterpolationTests.Lerp_never_goes_past_the_end
                    Passed: InterpolationTests.InverseLerp_undoes_Lerp
                    Passed: InterpolationTests.InverseLerp_of_an_empty_range_is_0
                    ```
                    """,
                ExpectedOutput = "Passed: InterpolationTests.Lerp_at_0_is_the_start\nPassed: InterpolationTests.Lerp_at_1_is_the_end\nPassed: InterpolationTests.Lerp_never_goes_past_the_end\nPassed: InterpolationTests.InverseLerp_undoes_Lerp\nPassed: InterpolationTests.InverseLerp_of_an_empty_range_is_0",
                MustContain = ["using NUnit.Framework;", "[Test]", ".Within(0.0001)", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Each test is one Assert.That, such as Assert.That(Interpolation.Lerp(10, 20, 0), Is.EqualTo(10).Within(0.0001));",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class InterpolationTests
                    {
                        [Test]
                        public void Lerp_at_0_is_the_start()
                        {
                            Assert.That(Interpolation.Lerp(10, 20, 0), Is.EqualTo(10).Within(0.0001));
                        }

                        [Test]
                        public void Lerp_at_1_is_the_end()
                        {
                            Assert.That(Interpolation.Lerp(10, 20, 1), Is.EqualTo(20).Within(0.0001));
                        }

                        [Test]
                        public void Lerp_never_goes_past_the_end()
                        {
                            Assert.That(Interpolation.Lerp(10, 20, 2), Is.EqualTo(20).Within(0.0001));
                        }

                        [Test]
                        public void InverseLerp_undoes_Lerp()
                        {
                            double value = Interpolation.Lerp(10, 20, 0.3);

                            Assert.That(Interpolation.InverseLerp(10, 20, value), Is.EqualTo(0.3).Within(0.0001));
                        }

                        [Test]
                        public void InverseLerp_of_an_empty_range_is_0()
                        {
                            Assert.That(Interpolation.InverseLerp(5, 5, 5), Is.EqualTo(0).Within(0.0001));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Interpolation
                        {
                            public static double Lerp(double a, double b, double t) => a + (b - a) * Math.Clamp(t, 0.0, 1.0);

                            public static double InverseLerp(double a, double b, double value) =>
                                a == b ? 0.0 : Math.Clamp((value - a) / (b - a), 0.0, 1.0);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A spell that keeps growing",
                Prompt = """
                    A firebolt's power is 10 at level 1 and 28 at level 10, on a straight line, and the designer wants the line to carry on past level 10. This script uses Lerp, so level 12 stops at 28. Change it so the line carries on:

                    ```text
                    Level 1: power 10
                    Level 5: power 18
                    Level 10: power 28
                    Level 12: power 32
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Spellbook").AddComponent<Firebolt>();
                    Application.Run();

                    public class Firebolt : MonoBehaviour
                    {
                        void Start()
                        {
                            int[] levels = [1, 5, 10, 12];
                            foreach (int level in levels)
                            {
                                float t = (level - 1) / 9f;
                                int power = Mathf.RoundToInt(Mathf.Lerp(10f, 28f, t));
                                Debug.Log($"Level {level}: power {power}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Level 1: power 10\nLevel 5: power 18\nLevel 10: power 28\nLevel 12: power 32",
                MustContain = ["Mathf.LerpUnclamped("],
                MustNotContain = ["Mathf.Lerp("],
                Hint = "Level 12 is 11 ninths of the way, past the end. Which Lerp doesn't clamp t?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Spellbook").AddComponent<Firebolt>();
                    Application.Run();

                    public class Firebolt : MonoBehaviour
                    {
                        void Start()
                        {
                            int[] levels = [1, 5, 10, 12];
                            foreach (int level in levels)
                            {
                                float t = (level - 1) / 9f;
                                int power = Mathf.RoundToInt(Mathf.LerpUnclamped(10f, 28f, t));
                                Debug.Log($"Level {level}: power {power}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "An experience bar for every level",
                Prompt = """
                    Write a program with a game object called `Ayla` holding a script `ExperienceBar`. The levels start at these XP: `int[] starts = [0, 165, 350, 560, 800];`, so level 1 runs from 0 to 165, level 2 from 165 to 350, and so on, and level 5 is the highest. For 100, 165, 455, 559 and 900 XP:

                    1. Find the level: how many starts are at or below the XP.
                    2. At level 5, log that it's the highest.
                    3. Otherwise, work out how far through the level the XP is with InverseLerp, draw a bar 10 long filled with Lerp, and log the percentage. Round both down with FloorToInt, so the bar never looks full until it is.

                    ```text
                    100 XP: level 1 [######----] 60%
                    165 XP: level 2 [----------] 0%
                    455 XP: level 3 [#####-----] 50%
                    559 XP: level 3 [#########-] 99%
                    900 XP: level 5, the highest
                    ```
                    """,
                ExpectedOutput = "100 XP: level 1 [######----] 60%\n165 XP: level 2 [----------] 0%\n455 XP: level 3 [#####-----] 50%\n559 XP: level 3 [#########-] 99%\n900 XP: level 5, the highest",
                MustContain = ["Mathf.InverseLerp(", "Mathf.Lerp(", "Mathf.FloorToInt("],
                MustNotContain = ["99%", "60%"],
                Hint = "Count the starts with LINQ: starts.Count(start => start <= xp). Level n runs from starts[n - 1] to starts[n].",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<ExperienceBar>();
                    Application.Run();

                    public class ExperienceBar : MonoBehaviour
                    {
                        private readonly int[] _starts = [0, 165, 350, 560, 800];

                        void Start()
                        {
                            int[] readings = [100, 165, 455, 559, 900];
                            foreach (int xp in readings)
                            {
                                Show(xp);
                            }
                        }

                        private void Show(int xp)
                        {
                            int level = _starts.Count(start => start <= xp);
                            if (level == _starts.Length)
                            {
                                Debug.Log($"{xp} XP: level {level}, the highest");
                                return;
                            }

                            float progress = Mathf.InverseLerp(_starts[level - 1], _starts[level], xp);
                            int filled = Mathf.FloorToInt(Mathf.Lerp(0f, 10f, progress));
                            int percent = Mathf.FloorToInt(progress * 100);
                            Debug.Log($"{xp} XP: level {level} [{new string('#', filled)}{new string('-', 10 - filled)}] {percent}%");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.3.4.pc1",
                Title = "A health bar you can drag",
                Steps = """
                    1. Open Practice and the Game Maths scene. Click Assets/Scripts/Game, make a MonoBehaviour Script called HealthBar, and replace everything in it with the code below. Health has a Range slider (lesson 5.5.5), and Update logs the bar only when health has changed since it last looked.
                    2. Choose + > Create Empty in the Hierarchy, rename it Health Bar, and add the HealthBar script. Save the scene.
                    3. Press Play. With Health Bar selected, drag the Health slider in the Inspector slowly to the right, then all the way to the left. Stop.

                    ```
                    using UnityEngine;

                    public class HealthBar : MonoBehaviour
                    {
                        [SerializeField] private int _maxHealth = 90;
                        [SerializeField, Range(0, 90)] private int _health = 45;
                        [SerializeField] private int _width = 20;

                        private int _shown = -1;

                        void Update()
                        {
                            if (_health == _shown)
                            {
                                return;
                            }

                            _shown = _health;
                            float fraction = Mathf.InverseLerp(0f, _maxHealth, _health);
                            int filled = Mathf.RoundToInt(Mathf.Lerp(0f, _width, fraction));
                            Debug.Log($"Health {_health}/{_maxHealth} [{new string('#', filled)}{new string('-', _width - filled)}]");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Play logs `Health 45/90 [##########----------]` once. While you drag, a new line appears each time the number changes, such as `Health 60/90 [#############-------]`, ending with `Health 90/90 [####################]` at the right and `Health 0/90 [--------------------]` at the left. The Console's letters aren't all the same width, so the bars may not line up exactly, but each has 20 characters.
                    """,
                Troubleshooting = """
                    - Nothing is logged at all: the script isn't on Health Bar, or Update is misspelt. Unity calls it by name, capital U.
                    - A line for every frame: `_shown = _health;` is missing, so health always looks changed.
                    - The bar never changes while dragging: you're changing the slider on a different object, or after stopping Play. Change it while playing, on Health Bar.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.3.4.d1",
                Prompt = """
                    Level 3 runs from 250 XP to 450 XP, but this rule says 300 XP and 400 XP are both 0% of the way through. Fix the rule, not the program, so it prints:

                    ```text
                    250 XP: 0%
                    300 XP: 25%
                    400 XP: 75%
                    450 XP: 100%
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    int[] readings = [250, 300, 400, 450];
                    foreach (int xp in readings)
                    {
                        Console.WriteLine($"{xp} XP: {(int)Math.Round(Level.Progress(250, 450, xp) * 100)}%");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Level
                        {
                            public static double Progress(int start, int end, int xp) => Math.Clamp((xp - start) / (end - start), 0, 1);
                        }
                    }
                    """,
                ExpectedOutput = "250 XP: 0%\n300 XP: 25%\n400 XP: 75%\n450 XP: 100%",
                Hint = "Every number in the division is an int. What happens to 50 / 200 in integer division?",
                Solution = """
                    using Emberfall.Rules;

                    int[] readings = [250, 300, 400, 450];
                    foreach (int xp in readings)
                    {
                        Console.WriteLine($"{xp} XP: {(int)Math.Round(Level.Progress(250, 450, xp) * 100)}%");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Level
                        {
                            public static double Progress(int start, int end, int xp) => Math.Clamp((double)(xp - start) / (end - start), 0.0, 1.0);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.3.4.d2",
                Prompt = """
                    Ayla has half her health, but the bar shows empty. Fix the call so it logs:

                    ```text
                    Health 45/90 [##########----------]
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<HealthBar>();
                    Application.Run();

                    public class HealthBar : MonoBehaviour
                    {
                        void Start()
                        {
                            int health = 45;
                            float fraction = Mathf.InverseLerp(health, 0f, 90f);
                            int filled = Mathf.RoundToInt(Mathf.Lerp(0f, 20f, fraction));
                            Debug.Log($"Health {health}/90 [{new string('#', filled)}{new string('-', 20 - filled)}]");
                        }
                    }
                    """,
                ExpectedOutput = "Health 45/90 [##########----------]",
                Hint = "InverseLerp takes the start of the range, the end, and then the value. Check the order.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<HealthBar>();
                    Application.Run();

                    public class HealthBar : MonoBehaviour
                    {
                        void Start()
                        {
                            int health = 45;
                            float fraction = Mathf.InverseLerp(0f, 90f, health);
                            int filled = Mathf.RoundToInt(Mathf.Lerp(0f, 20f, fraction));
                            Debug.Log($"Health {health}/90 [{new string('#', filled)}{new string('-', 20 - filled)}]");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does Mathf.Lerp(0f, 100f, 0.25f) give?",
                null,
                ["25", "0.25", "75", "100"],
                0,
                "A quarter of the way from 0 to 100 is 25."),
            new QuizQuestion(
                "Ayla has 45 of 90 health. What does Mathf.InverseLerp(0f, 90f, 45f) tell you?",
                null,
                ["She's 0.5 of the way from empty to full", "She's 45 health from empty", "She needs 45 more", "Her bar is 45 characters long"],
                0,
                "InverseLerp turns a value into how far along its range it is, from 0 to 1."),
            new QuizQuestion(
                "What does Mathf.Lerp(0f, 20f, 2f) give?",
                null,
                ["20, because Lerp clamps t to 1", "40", "2", "It stops with an exception"],
                0,
                "Unity's Lerp clamps t between 0 and 1. LerpUnclamped would give 40."),
            new QuizQuestion(
                "Why do Emberfall's rules write their own Lerp and InverseLerp?",
                null,
                ["Mathf is Unity's, and the rules have no engine", "Mathf's are too slow", "Mathf's don't clamp", "Mathf's only work in Update"],
                0,
                "Each is one line of plain C# with doubles and Math.Clamp, so the rules can have their own."),
            new QuizQuestion(
                "A rule's InverseLerp says (300 - 250) / (450 - 250), with ints, and always gives 0 in the middle of a level. Why?",
                null,
                ["Integer division: 50 / 200 is 0", "InverseLerp can't take ints", "The arguments are the wrong way round", "Math.Clamp rounds down"],
                0,
                "Two ints divide as ints. Make one side a double first, such as (double)(xp - start)."),
        ],
        RecapCards =
        [
            new RecapCard("6.3.4.c1", "What does Mathf.Lerp(a, b, t) give?", "The value t of the way from a to b, with t clamped from 0 to 1: a + (b - a) × t."),
            new RecapCard("6.3.4.c2", "What does Mathf.InverseLerp(a, b, value) give?", "How far value is from a to b, from 0 to 1, clamped: (value - a) / (b - a)."),
            new RecapCard("6.3.4.c3", "How do you work out how much of a bar to fill?", "fraction = InverseLerp(0, max, health), then Lerp(0, width, fraction), rounded to a whole number of characters."),
            new RecapCard("6.3.4.c4", "What's the difference between Lerp and LerpUnclamped?", "Lerp stops at the ends; LerpUnclamped carries the line on when t is below 0 or above 1."),
        ],
    };

    private static LessonContent EasingSmoothStartsAndStops() => new()
    {
        LessonId = "6.3.5",
        Concept = """
            **Easing** is changing how a value moves from its start to its end, such as starting slowly and speeding up, rather than at a steady rate. Lerp on its own is steady: as t goes 0, 0.25, 0.5, 0.75, 1, the value moves the same amount each step. Easing bends t before Lerp uses it, so the same journey takes the same time but feels different.

            **Why you'd want it.** Ayla drinks a potion, and her health bar has to show it. Jumping straight to full is easy to miss; crawling up at a steady pace looks mechanical. A bar that shoots up and settles gently in its last frames looks alive, and the eye follows it. The same goes for a gold count ticking up after a sale, or a "Level up!" banner sliding in.

            Think of a horse and cart. It doesn't jump to full speed: it starts slowly as the horse leans into the harness, and slows before it stops. Same road, same journey time, but it eases in and out.

            **The smallest program:** four ways to get from 0 to 1.

            ```
            using Sharpen.Engine;

            new GameObject("Curves").AddComponent<Curves>();
            Application.Run();

            public class Curves : MonoBehaviour
            {
                void Start()
                {
                    for (int step = 0; step <= 4; step++)
                    {
                        float t = step / 4f;
                        float easeIn = t * t;
                        float easeOut = 1 - (1 - t) * (1 - t);
                        float smooth = Mathf.SmoothStep(0f, 1f, t);
                        Debug.Log($"t {t:F2}: steady {t:F2}, in {easeIn:F2}, out {easeOut:F2}, smooth {smooth:F2}");
                    }
                }
            }
            ```

            ```text
            t 0.00: steady 0.00, in 0.00, out 0.00, smooth 0.00
            t 0.25: steady 0.25, in 0.06, out 0.44, smooth 0.16
            t 0.50: steady 0.50, in 0.25, out 0.75, smooth 0.50
            t 0.75: steady 0.75, in 0.56, out 0.94, smooth 0.84
            t 1.00: steady 1.00, in 1.00, out 1.00, smooth 1.00
            ```

            **Piece by piece:**

            - `t * t` eases in. A small t squared is smaller still, so it starts slowly and speeds up at the end.
            - `1 - (1 - t) * (1 - t)` eases out. It's the same curve turned round: quick at first, slowing to a stop. The brackets matter.
            - `Mathf.SmoothStep(0f, 1f, t)` is Unity's: slow at both ends and quick in the middle. It clamps t, and it takes the start and end itself, like Lerp, so it gives an eased value straight away.
            - Every curve gives 0 at the start and 1 at the end. Easing changes the journey, never where it starts or finishes.

            **Using it.** Work out t from frames or time, from 0 to 1. Ease it, then hand the eased t to Lerp: `Mathf.Lerp(from, to, 1 - (1 - t) * (1 - t))`. On your phone a frame is a fixed step, so a bar that fills over 5 frames uses `t = (float)frame / 5`. In Unity, frames come at whatever rate the computer manages, so a script adds `Time.deltaTime` to the time so far each frame and divides by how long the fill should take.

            **Only how it looks.** Easing is for showing things. When Ayla drinks, the rules give her the health at once, and the bar on screen takes a few frames to catch up. The game never waits for the bar.

            **In the Inspector: AnimationCurve.** Unity also lets a designer draw a curve instead of writing one. A script with an AnimationCurve field shows a little graph in the Inspector; clicking it opens the Curve Editor, where the shape can be dragged into place, and the script asks the curve for the eased value at t with its Evaluate method. Sharpen hasn't got AnimationCurve, so on your phone curves are written in code; the PC tasks make one.

            **The rules:**

            1. Easing bends t; the ends stay at 0 and 1.
            2. Ease in: `t * t`. Ease out: `1 - (1 - t) * (1 - t)`. Both ends: `Mathf.SmoothStep`.
            3. Work t out, ease it, then Lerp, and round once if the answer is counted.
            4. Ease how things look, never the rules' numbers.

            **Common mistakes:**

            - `float t = frame / 5;` with ints: integer division makes t 0 until the last frame, and the bar jumps.
            - Leaving out the brackets: `1 - (1 - t) * 1 - t` isn't ease out.
            - Easing the answer instead of t: squaring the health shown, rather than the fraction of the way.
            - A loop that stops at `frame < 5`: t never reaches 1, and the bar never quite arrives.
            """,
        UnderTheHood = """
            **SmoothStep's formula.** SmoothStep works out 3t² - 2t³, then lerps with it. At both ends its slope is flat, so it leaves gently and arrives gently, which ease in and ease out each do at one end only.

            **Stronger and gentler.** t × t × t eases in more strongly than t × t, and t on its own doesn't ease at all. Designers have a whole family of curves with names like these, all doing the same job: turning a steady 0 to 1 into a shaped one.

            **Curves you can test.** Each curve is a small method of t alone, with no frames or Unity in it, so it can be tested like any rule: it starts at 0, ends at 1, and gives the expected value halfway.

            **What AnimationCurve does.** An AnimationCurve is a list of keys, each a time and a value, with smooth lines drawn between them. Evaluate(t) reads the line's height at t. Unity's AnimationCurve.EaseInOut makes one shaped like SmoothStep, and a designer can then change it in the Curve Editor without touching code.
            """,
        Examples =
        [
            new WorkedExample(
                "Four ways from 0 to 1",
                """
                using Sharpen.Engine;

                new GameObject("Curves").AddComponent<Curves>();
                Application.Run();

                public class Curves : MonoBehaviour
                {
                    void Start()
                    {
                        for (int step = 0; step <= 4; step++)
                        {
                            float t = step / 4f;
                            float easeIn = t * t;
                            float easeOut = 1 - (1 - t) * (1 - t);
                            float smooth = Mathf.SmoothStep(0f, 1f, t);
                            Debug.Log($"t {t:F2}: steady {t:F2}, in {easeIn:F2}, out {easeOut:F2}, smooth {smooth:F2}");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                t 0.00: steady 0.00, in 0.00, out 0.00, smooth 0.00
                t 0.25: steady 0.25, in 0.06, out 0.44, smooth 0.16
                t 0.50: steady 0.50, in 0.25, out 0.75, smooth 0.50
                t 0.75: steady 0.75, in 0.56, out 0.94, smooth 0.84
                t 1.00: steady 1.00, in 1.00, out 1.00, smooth 1.00
                ```

                Read down each column. Steady goes up by 0.25 a step. Ease in creeps (0.06), then rushes (0.56 to 1). Ease out rushes (0.44), then creeps (0.94 to 1). Smooth creeps at both ends and rushes through the middle. All four start at 0 and end at 1.

                **Try this:** add a column for `t * t * t`. It creeps even more at first: 0.02 at a quarter of the way.
                """),
            new WorkedExample(
                "A potion, frame by frame",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<PotionBar>();
                Application.Run();

                public class PotionBar : MonoBehaviour
                {
                    private const int Frames = 5;
                    private const int Width = 10;

                    IEnumerator Start()
                    {
                        for (int frame = 0; frame <= Frames; frame++)
                        {
                            float t = (float)frame / Frames;
                            float eased = 1 - (1 - t) * (1 - t);
                            int steady = Mathf.RoundToInt(Mathf.Lerp(3f, 9f, t));
                            int smooth = Mathf.RoundToInt(Mathf.Lerp(3f, 9f, eased));
                            Debug.Log($"Frame {frame}: steady {Bar(steady)} eased {Bar(smooth)}");
                            yield return null;
                        }
                    }

                    private static string Bar(int filled) => $"[{new string('#', filled)}{new string('-', Width - filled)}]";
                }
                """,
                """
                This prints:

                ```text
                Frame 0: steady [###-------] eased [###-------]
                Frame 1: steady [####------] eased [#####-----]
                Frame 2: steady [#####-----] eased [#######---]
                Frame 3: steady [#######---] eased [########--]
                Frame 4: steady [########--] eased [#########-]
                Frame 5: steady [#########-] eased [#########-]
                ```

                Ayla's bar shows 3 of 10 when she drinks, and the potion takes her to 9. Start is a coroutine (lesson 5.8.1): each `yield return null` waits a frame, so the bar moves once a frame. `(float)frame / Frames` makes t go 0, 0.2, 0.4 and so on up to 1, and both bars get there on frame 5, but the eased one covers most of the way in its first two frames.

                **Try this:** use `Mathf.SmoothStep(3f, 9f, t)` for the eased bar. It starts gently too: 3, 4, 5, 7, 8, 9.
                """),
            new WorkedExample(
                "Gold that counts up",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Purse").AddComponent<GoldCounter>();
                Application.Run();

                public class GoldCounter : MonoBehaviour
                {
                    IEnumerator Start()
                    {
                        int earned = 120;
                        Debug.Log($"Ayla sells the pelts for {earned} gold.");
                        for (int frame = 0; frame <= 6; frame++)
                        {
                            float t = frame / 6f;
                            int shown = Mathf.RoundToInt(Mathf.SmoothStep(0f, earned, t));
                            Debug.Log($"Gold: {shown}");
                            yield return null;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla sells the pelts for 120 gold.
                Gold: 0
                Gold: 9
                Gold: 31
                Gold: 60
                Gold: 89
                Gold: 111
                Gold: 120
                ```

                The gold is earned in one go: the first line says so, before any counting. Only the number shown counts up, over six frames, with SmoothStep doing the easing and the Lerp at once. It ticks up slowly, races through the middle, and settles on exactly 120, because t ends at 1.

                **Try this:** change 6 to 3 in both places. It counts 0, 31, 89, 120: fewer frames, the same start and end.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                float t = 0.5f;
                Debug.Log(t * t);
                Debug.Log(1 - (1 - t) * (1 - t));
                """,
                "What do these log?",
                ["0.25, then 0.75", "0.5, then 0.5", "0.25, then 0.25", "0.75, then 0.25"],
                0,
                "Halfway, ease in has only reached a quarter, and ease out has already done three quarters."),
            new PredictQuestion(
                """
                Debug.Log(Mathf.SmoothStep(0f, 10f, 1f));
                """,
                "What does this log?",
                ["10", "1", "0", "3"],
                0,
                "At t = 1 every easing curve has arrived: SmoothStep gives the end, 10."),
            new PredictQuestion(
                """
                for (int frame = 0; frame <= 4; frame++)
                {
                    float t = frame / 4;
                    Debug.Log(t);
                }
                """,
                "What does this log?",
                ["0, 0, 0, 0, 1", "0, 0.25, 0.5, 0.75, 1", "0, 1, 2, 3, 4", "Nothing: it stops with CS0266"],
                0,
                "frame / 4 is two ints, so it's integer division: 0 until frame is 4. Write (float)frame / 4 or frame / 4f."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.3.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Add ease out",
                Prompt = """
                    This logs steady and ease in. Add an `out` column, easing out with `1 - (1 - t) * (1 - t)`:

                    ```text
                    t 0.00: steady 0.00, in 0.00, out 0.00
                    t 0.25: steady 0.25, in 0.06, out 0.44
                    t 0.50: steady 0.50, in 0.25, out 0.75
                    t 0.75: steady 0.75, in 0.56, out 0.94
                    t 1.00: steady 1.00, in 1.00, out 1.00
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Curves").AddComponent<Curves>();
                    Application.Run();

                    public class Curves : MonoBehaviour
                    {
                        void Start()
                        {
                            for (int step = 0; step <= 4; step++)
                            {
                                float t = step / 4f;
                                float easeIn = t * t;
                                Debug.Log($"t {t:F2}: steady {t:F2}, in {easeIn:F2}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "t 0.00: steady 0.00, in 0.00, out 0.00\nt 0.25: steady 0.25, in 0.06, out 0.44\nt 0.50: steady 0.50, in 0.25, out 0.75\nt 0.75: steady 0.75, in 0.56, out 0.94\nt 1.00: steady 1.00, in 1.00, out 1.00",
                MustContain = ["1 - (1 - t) * (1 - t)"],
                MustNotContain = ["0.44", "0.94"],
                Hint = "Make a float easeOut the same way easeIn is made, then add it to the line with :F2.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Curves").AddComponent<Curves>();
                    Application.Run();

                    public class Curves : MonoBehaviour
                    {
                        void Start()
                        {
                            for (int step = 0; step <= 4; step++)
                            {
                                float t = step / 4f;
                                float easeIn = t * t;
                                float easeOut = 1 - (1 - t) * (1 - t);
                                Debug.Log($"t {t:F2}: steady {t:F2}, in {easeIn:F2}, out {easeOut:F2}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A heavy door",
                Prompt = """
                    Write a program with a game object called `Door` holding a script `HeavyDoor`. The vault door is heavy, so it opens slowly at first: it eases in from 0 to 90 degrees. For steps 0 to 4, work out t as the step over 4, ease it in, and Lerp from 0 to 90, logging the angle to one place:

                    ```text
                    The door is open 0.0 degrees.
                    The door is open 5.6 degrees.
                    The door is open 22.5 degrees.
                    The door is open 50.6 degrees.
                    The door is open 90.0 degrees.
                    ```
                    """,
                ExpectedOutput = "The door is open 0.0 degrees.\nThe door is open 5.6 degrees.\nThe door is open 22.5 degrees.\nThe door is open 50.6 degrees.\nThe door is open 90.0 degrees.",
                MustContain = ["t * t", "Mathf.Lerp(0f, 90f", ":F1}"],
                MustNotContain = ["5.6", "50.6"],
                Hint = "float t = step / 4f; then Mathf.Lerp(0f, 90f, t * t).",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Door").AddComponent<HeavyDoor>();
                    Application.Run();

                    public class HeavyDoor : MonoBehaviour
                    {
                        void Start()
                        {
                            for (int step = 0; step <= 4; step++)
                            {
                                float t = step / 4f;
                                float angle = Mathf.Lerp(0f, 90f, t * t);
                                Debug.Log($"The door is open {angle:F1} degrees.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Counting the reward",
                Prompt = """
                    Write a program with a game object called `Purse` holding a script `GoldCounter`, whose Start is a coroutine. Ayla earns 120 gold. Over frames 0 to 6, one a frame, show the gold counting up from 0 with `Mathf.SmoothStep`, rounded to whole coins:

                    ```text
                    Gold: 0
                    Gold: 9
                    Gold: 31
                    Gold: 60
                    Gold: 89
                    Gold: 111
                    Gold: 120
                    ```
                    """,
                ExpectedOutput = "Gold: 0\nGold: 9\nGold: 31\nGold: 60\nGold: 89\nGold: 111\nGold: 120",
                MustContain = ["Mathf.SmoothStep(0f, 120f", "yield return null", "IEnumerator Start()"],
                MustNotContain = ["Gold: 9", "Gold: 31"],
                Hint = "IEnumerator Start needs using System.Collections. Inside the loop, t = frame / 6f, then log and yield return null.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Purse").AddComponent<GoldCounter>();
                    Application.Run();

                    public class GoldCounter : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            for (int frame = 0; frame <= 6; frame++)
                            {
                                float t = frame / 6f;
                                int shown = Mathf.RoundToInt(Mathf.SmoothStep(0f, 120f, t));
                                Debug.Log($"Gold: {shown}");
                                yield return null;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Ease the potion bar",
                Prompt = """
                    This bar fills at a steady rate. Make it ease out instead, so it rushes up and settles:

                    ```text
                    Frame 0: [###-------]
                    Frame 1: [#####-----]
                    Frame 2: [#######---]
                    Frame 3: [########--]
                    Frame 4: [#########-]
                    Frame 5: [#########-]
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<PotionBar>();
                    Application.Run();

                    public class PotionBar : MonoBehaviour
                    {
                        private const int Frames = 5;
                        private const int Width = 10;

                        IEnumerator Start()
                        {
                            for (int frame = 0; frame <= Frames; frame++)
                            {
                                float t = (float)frame / Frames;
                                int filled = Mathf.RoundToInt(Mathf.Lerp(3f, 9f, t));
                                Debug.Log($"Frame {frame}: [{new string('#', filled)}{new string('-', Width - filled)}]");
                                yield return null;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Frame 0: [###-------]\nFrame 1: [#####-----]\nFrame 2: [#######---]\nFrame 3: [########--]\nFrame 4: [#########-]\nFrame 5: [#########-]",
                MustContain = ["1 - (1 - t) * (1 - t)"],
                Hint = "Ease t before Lerp uses it: hand Lerp the eased t, not t itself.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<PotionBar>();
                    Application.Run();

                    public class PotionBar : MonoBehaviour
                    {
                        private const int Frames = 5;
                        private const int Width = 10;

                        IEnumerator Start()
                        {
                            for (int frame = 0; frame <= Frames; frame++)
                            {
                                float t = (float)frame / Frames;
                                float eased = 1 - (1 - t) * (1 - t);
                                int filled = Mathf.RoundToInt(Mathf.Lerp(3f, 9f, eased));
                                Debug.Log($"Frame {frame}: [{new string('#', filled)}{new string('-', Width - filled)}]");
                                yield return null;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: ease out",
                Prompt = """
                    Without looking back, write a program with a game object called `Curves` holding a script `Curves`. For steps 0 to 5, t is the step over 5; log t and t eased out, both to two places:

                    ```text
                    0.00 eases out to 0.00
                    0.20 eases out to 0.36
                    0.40 eases out to 0.64
                    0.60 eases out to 0.84
                    0.80 eases out to 0.96
                    1.00 eases out to 1.00
                    ```
                    """,
                ExpectedOutput = "0.00 eases out to 0.00\n0.20 eases out to 0.36\n0.40 eases out to 0.64\n0.60 eases out to 0.84\n0.80 eases out to 0.96\n1.00 eases out to 1.00",
                MustContain = ["(1 - t) * (1 - t)", ":F2}"],
                MustNotContain = ["0.36", "0.96"],
                Hint = "Ease out is ease in turned round: one minus, the square of one minus t.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Curves").AddComponent<Curves>();
                    Application.Run();

                    public class Curves : MonoBehaviour
                    {
                        void Start()
                        {
                            for (int step = 0; step <= 5; step++)
                            {
                                float t = step / 5f;
                                float eased = 1 - (1 - t) * (1 - t);
                                Debug.Log($"{t:F2} eases out to {eased:F2}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Curves, tested",
                Prompt = """
                    Write a static class `Ease` with `In(float t)`, which is t * t, and `Out(float t)`, which is 1 - (1 - t) * (1 - t). It's plain C#, with no engine, so it can be tested. Write `EaseTests` with NUnit, checking floats with `Within(0.0001)`:

                    1. `Both_start_at_0_and_end_at_1`: In and Out of 0 are 0, and of 1 are 1.
                    2. `In_is_slow_at_first`: In(0.5f) is 0.25.
                    3. `Out_is_quick_at_first`: Out(0.5f) is 0.75.
                    4. `Out_is_In_turned_round`: for t from 0 to 1 in steps of 0.1, worked out as step / 10f, Out(t) is 1 - In(1 - t).

                    ```text
                    Passed: EaseTests.Both_start_at_0_and_end_at_1
                    Passed: EaseTests.In_is_slow_at_first
                    Passed: EaseTests.Out_is_quick_at_first
                    Passed: EaseTests.Out_is_In_turned_round
                    ```
                    """,
                ExpectedOutput = "Passed: EaseTests.Both_start_at_0_and_end_at_1\nPassed: EaseTests.In_is_slow_at_first\nPassed: EaseTests.Out_is_quick_at_first\nPassed: EaseTests.Out_is_In_turned_round",
                MustContain = ["using NUnit.Framework;", "[Test]", ".Within(0.0001)", "static class Ease"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "The last test is a for loop over step from 0 to 10, with one Assert.That inside it.",
                Solution = """
                    using NUnit.Framework;

                    public class EaseTests
                    {
                        [Test]
                        public void Both_start_at_0_and_end_at_1()
                        {
                            Assert.That(Ease.In(0f), Is.EqualTo(0f).Within(0.0001));
                            Assert.That(Ease.In(1f), Is.EqualTo(1f).Within(0.0001));
                            Assert.That(Ease.Out(0f), Is.EqualTo(0f).Within(0.0001));
                            Assert.That(Ease.Out(1f), Is.EqualTo(1f).Within(0.0001));
                        }

                        [Test]
                        public void In_is_slow_at_first()
                        {
                            Assert.That(Ease.In(0.5f), Is.EqualTo(0.25f).Within(0.0001));
                        }

                        [Test]
                        public void Out_is_quick_at_first()
                        {
                            Assert.That(Ease.Out(0.5f), Is.EqualTo(0.75f).Within(0.0001));
                        }

                        [Test]
                        public void Out_is_In_turned_round()
                        {
                            for (int step = 0; step <= 10; step++)
                            {
                                float t = step / 10f;
                                Assert.That(Ease.Out(t), Is.EqualTo(1 - Ease.In(1 - t)).Within(0.0001));
                            }
                        }
                    }

                    public static class Ease
                    {
                        public static float In(float t) => t * t;

                        public static float Out(float t) => 1 - (1 - t) * (1 - t);
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The banner glides in",
                Prompt = """
                    A banner slides in from the right as dots shrink in front of it. It moves at a steady rate. Make it glide in with `Mathf.SmoothStep` instead, from 12 dots to none, so it logs:

                    ```text
                    ............LEVEL UP!
                    ..........LEVEL UP!
                    ......LEVEL UP!
                    ..LEVEL UP!
                    LEVEL UP!
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Banner").AddComponent<Banner>();
                    Application.Run();

                    public class Banner : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            for (int frame = 0; frame <= 4; frame++)
                            {
                                float t = frame / 4f;
                                int dots = Mathf.RoundToInt(Mathf.Lerp(12f, 0f, t));
                                Debug.Log($"{new string('.', dots)}LEVEL UP!");
                                yield return null;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "............LEVEL UP!\n..........LEVEL UP!\n......LEVEL UP!\n..LEVEL UP!\nLEVEL UP!",
                MustContain = ["Mathf.SmoothStep(12f, 0f, t)"],
                MustNotContain = ["Mathf.Lerp("],
                Hint = "SmoothStep takes the same three things as Lerp: the start, the end and t.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Banner").AddComponent<Banner>();
                    Application.Run();

                    public class Banner : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            for (int frame = 0; frame <= 4; frame++)
                            {
                                float t = frame / 4f;
                                int dots = Mathf.RoundToInt(Mathf.SmoothStep(12f, 0f, t));
                                Debug.Log($"{new string('.', dots)}LEVEL UP!");
                                yield return null;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The rules decide, the bar catches up",
                Prompt = """
                    Write a program with a game object called `Ayla` holding a script `PotionScreen`, and a rule in namespace Emberfall.Rules: a static class `Potion` with `Drink(int health, int maxHealth, int heal)`, which gives back the health after drinking, never more than the most, with Math.Min.

                    The script's Start is a coroutine. Ayla has 30 of 90 health, and the potion heals 45:

                    1. Ask the rule for her new health at once, and log it.
                    2. Then, over frames 0 to 4, one a frame, show the health the bar displays: a Lerp from the old health to the new, eased out, rounded to a whole number.

                    ```text
                    Ayla drinks: 30 to 75 health.
                    Frame 0: the bar shows 30
                    Frame 1: the bar shows 50
                    Frame 2: the bar shows 64
                    Frame 3: the bar shows 72
                    Frame 4: the bar shows 75
                    ```
                    """,
                ExpectedOutput = "Ayla drinks: 30 to 75 health.\nFrame 0: the bar shows 30\nFrame 1: the bar shows 50\nFrame 2: the bar shows 64\nFrame 3: the bar shows 72\nFrame 4: the bar shows 75",
                MustContain = ["namespace Emberfall.Rules", "Math.Min(", "1 - (1 - t) * (1 - t)", "yield return null"],
                MustNotContain = ["to 75", "shows 50"],
                Hint = "The rule is one line. In the script, keep the old health, ask Potion.Drink for the new, then loop frames 0 to 4 with t = frame / 4f.",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<PotionScreen>();
                    Application.Run();

                    public class PotionScreen : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            int before = 30;
                            int after = Potion.Drink(before, 90, 45);
                            Debug.Log($"Ayla drinks: {before} to {after} health.");
                            for (int frame = 0; frame <= 4; frame++)
                            {
                                float t = frame / 4f;
                                float eased = 1 - (1 - t) * (1 - t);
                                int shown = Mathf.RoundToInt(Mathf.Lerp(before, after, eased));
                                Debug.Log($"Frame {frame}: the bar shows {shown}");
                                yield return null;
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Potion
                        {
                            public static int Drink(int health, int maxHealth, int heal) => Math.Min(health + heal, maxHealth);
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.3.5.pc1",
                Title = "A bar that eases out over half a second",
                Steps = """
                    1. Open Practice and the Game Maths scene. Click Assets/Scripts/Game, make a MonoBehaviour Script called PotionBar, and replace everything in it with the code below. In Unity, frames don't come at a fixed rate, so the fill is timed in seconds with Time.deltaTime, and only a change in the bar is logged.
                    2. Choose + > Create Empty in the Hierarchy, rename it Potion Bar, and add the script. Save the scene.
                    3. Make sure Clear on Play is on. Press Play, read the Console window, and stop.

                    ```
                    using System.Collections;
                    using UnityEngine;

                    public class PotionBar : MonoBehaviour
                    {
                        [SerializeField] private int _from = 3;
                        [SerializeField] private int _to = 9;
                        [SerializeField] private int _width = 10;
                        [SerializeField] private float _seconds = 0.5f;

                        IEnumerator Start()
                        {
                            float elapsed = 0f;
                            int shown = -1;
                            while (shown != _to)
                            {
                                float t = Mathf.Min(elapsed / _seconds, 1f);
                                float eased = 1 - (1 - t) * (1 - t);
                                int filled = Mathf.RoundToInt(Mathf.Lerp(_from, _to, eased));
                                if (filled != shown)
                                {
                                    shown = filled;
                                    Debug.Log($"{elapsed:F2}s [{new string('#', filled)}{new string('-', _width - filled)}]");
                                }

                                yield return null;
                                elapsed += Time.deltaTime;
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows seven lines, the bar growing from `[###-------]` to `[#########-]` a character at a time, each with the seconds since the start in front: close to 0.00s, 0.02s, 0.07s, 0.12s, 0.18s, 0.25s and 0.36s. Each character takes longer to arrive than the one before, and the bar is done well before the half second, because rounding reaches 9 once the eased bar is most of the way there. Your times land on your computer's frames, so they won't match exactly, and they may be written with a comma instead of a point; the shape doesn't change.
                    """,
                Troubleshooting = """
                    - Only one line, then nothing: `elapsed += Time.deltaTime;` is missing, so t never grows.
                    - The game seems to hang and the bar never finishes: the loop checks `shown != _to`, so `_to` must be a value the bar can reach, from 0 to the width.
                    - `The type or namespace name 'IEnumerator' could not be found`: add `using System.Collections;`.
                    """,
            },
            new PcTask
            {
                Id = "6.3.5.pc2",
                Title = "A curve you can draw",
                Steps = """
                    1. Open PotionBar.cs. Under the other fields, add the AnimationCurve field below, and change the line that eases t to use it, as the second line shows. Save.
                    2. Click Potion Bar in the Hierarchy. The Inspector shows a Curve box with a small S-shaped line: AnimationCurve.EaseInOut made a curve like SmoothStep.
                    3. Press Play, read the Console window, and stop.
                    4. Click the Curve box. In the Curve Editor that opens, double-click the line near the left, about a fifth of the way along, to add a key there, and drag that key up near the top. Close the Curve Editor.
                    5. Press Play again, read the Console window, and stop.

                    ```
                    [SerializeField] private AnimationCurve _curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
                    ```

                    ```
                    float eased = _curve.Evaluate(t);
                    ```
                    """,
                Expected = """
                    At step 3 the bar grows slowly, quickly, then slowly again, like SmoothStep: the gaps between the logged times are long at both ends and short in the middle. After step 4 the bar races to nearly full within about a tenth of a second: the shape you drew, with no change to the code. A curve changed outside Play mode is kept, and saved with the scene.
                    """,
                Troubleshooting = """
                    - No Curve box in the Inspector: the field isn't serialized. It needs `[SerializeField] private`, or public, and the script must compile with no red errors.
                    - The bar stops short and the game never finishes: a key was dragged so the curve ends below 1 at the right. The loop waits for the bar to reach `_to`, so keep the last key at time 1, value 1.
                    - The curve went back to its old shape: it was changed during Play mode, and changes made in Play mode are undone when you stop (lesson 5.1.5).
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.3.5.d1",
                Prompt = """
                    The bar should ease out over five frames, but it sits at 3 for five frames and then jumps straight to 9. Fix it so it logs:

                    ```text
                    Frame 0: [###-------]
                    Frame 1: [#####-----]
                    Frame 2: [#######---]
                    Frame 3: [########--]
                    Frame 4: [#########-]
                    Frame 5: [#########-]
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<PotionBar>();
                    Application.Run();

                    public class PotionBar : MonoBehaviour
                    {
                        private const int Frames = 5;

                        IEnumerator Start()
                        {
                            for (int frame = 0; frame <= Frames; frame++)
                            {
                                float t = frame / Frames;
                                float eased = 1 - (1 - t) * (1 - t);
                                int filled = Mathf.RoundToInt(Mathf.Lerp(3f, 9f, eased));
                                Debug.Log($"Frame {frame}: [{new string('#', filled)}{new string('-', 10 - filled)}]");
                                yield return null;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Frame 0: [###-------]\nFrame 1: [#####-----]\nFrame 2: [#######---]\nFrame 3: [########--]\nFrame 4: [#########-]\nFrame 5: [#########-]",
                Hint = "frame and Frames are both ints. What does 1 / 5 come to in integer division?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<PotionBar>();
                    Application.Run();

                    public class PotionBar : MonoBehaviour
                    {
                        private const int Frames = 5;

                        IEnumerator Start()
                        {
                            for (int frame = 0; frame <= Frames; frame++)
                            {
                                float t = (float)frame / Frames;
                                float eased = 1 - (1 - t) * (1 - t);
                                int filled = Mathf.RoundToInt(Mathf.Lerp(3f, 9f, eased));
                                Debug.Log($"Frame {frame}: [{new string('#', filled)}{new string('-', 10 - filled)}]");
                                yield return null;
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.3.5.d2",
                Prompt = """
                    Ayla earned 120 gold, but the count stops at 111 and never shows the real total. Fix it so it logs:

                    ```text
                    Gold: 0
                    Gold: 9
                    Gold: 31
                    Gold: 60
                    Gold: 89
                    Gold: 111
                    Gold: 120
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Purse").AddComponent<GoldCounter>();
                    Application.Run();

                    public class GoldCounter : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            for (int frame = 0; frame < 6; frame++)
                            {
                                float t = frame / 6f;
                                int shown = Mathf.RoundToInt(Mathf.SmoothStep(0f, 120f, t));
                                Debug.Log($"Gold: {shown}");
                                yield return null;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 0\nGold: 9\nGold: 31\nGold: 60\nGold: 89\nGold: 111\nGold: 120",
                Hint = "Every easing curve arrives at t = 1. Does the loop ever reach the frame where t is 1?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Purse").AddComponent<GoldCounter>();
                    Application.Run();

                    public class GoldCounter : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            for (int frame = 0; frame <= 6; frame++)
                            {
                                float t = frame / 6f;
                                int shown = Mathf.RoundToInt(Mathf.SmoothStep(0f, 120f, t));
                                Debug.Log($"Gold: {shown}");
                                yield return null;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does easing change?",
                null,
                ["How a value moves between its start and end, not the start or end themselves", "Where the value ends up", "How long the frame is", "The value's type"],
                0,
                "Every easing curve starts at 0 and ends at 1: only the journey between is shaped."),
            new QuizQuestion(
                "Which formula eases out: quick at first, slowing to a stop?",
                null,
                ["1 - (1 - t) * (1 - t)", "t * t", "t", "1 - t * t"],
                0,
                "t * t eases in. Turning it round, one minus the square of one minus t, eases out. 1 - t * t starts at 1 and ends at 0."),
            new QuizQuestion(
                "What does Mathf.SmoothStep(0f, 10f, 0.5f) give?",
                null,
                ["5", "2.5", "7.5", "0.5"],
                0,
                "SmoothStep is slow at both ends, but it's balanced: halfway in time is halfway in value."),
            new QuizQuestion(
                "Ayla drinks a potion. Where does the easing belong?",
                null,
                ["In the script that shows the bar: the rules give her the health at once", "In the rules, so her health rises over several frames", "In both, to be safe", "Nowhere: easing is only for doors"],
                0,
                "Easing is for how things look. The rules' numbers change at once, and the screen catches up."),
            new QuizQuestion(
                "How does a designer shape a curve in the Unity Editor without changing code?",
                null,
                ["With an AnimationCurve field, edited in the Curve Editor and read with Evaluate", "With Mathf.SmoothStep's settings", "By changing the frame rate", "With a Range attribute"],
                0,
                "An AnimationCurve shows in the Inspector; clicking it opens the Curve Editor."),
        ],
        RecapCards =
        [
            new RecapCard("6.3.5.c1", "What is easing?", "Changing how a value moves from start to end, such as slowly then quickly, by bending t before Lerp uses it."),
            new RecapCard("6.3.5.c2", "How do you ease in, and ease out?", "Ease in: t * t. Ease out: 1 - (1 - t) * (1 - t). Mathf.SmoothStep eases at both ends."),
            new RecapCard("6.3.5.c3", "How do you fill a bar over 5 frames, eased out?", "Each frame, t = (float)frame / 5, eased = 1 - (1 - t) * (1 - t), then Lerp(from, to, eased), rounded."),
            new RecapCard("6.3.5.c4", "What is an AnimationCurve for?", "A curve drawn in the Inspector's Curve Editor; a script reads it with Evaluate(t). Sharpen doesn't have it, so the phone writes curves in code."),
        ],
    };

    private static LessonContent GrowthCurves() => new()
    {
        LessonId = "6.3.6",
        Concept = """
            A **growth curve** is a formula for how a number grows with level, such as straight, squared or doubling, used for experience, costs and health. Nearly every number in an RPG that changes with level comes from one, and its shape decides how the game feels at level 2 and at level 20.

            **Why you'd want it.** Level 2 should take minutes and level 19 hours. Ayla's health has to keep up with what bites her, and the trainer's fees with the gold she earns. Typing a hundred numbers into a table by hand is slow and easy to get wrong; a formula makes them all, and changing one number in it changes every level at once.

            Think of three ways to stack coins. Add 10 coins every day, and the pile grows straight. Add 10 more each day than the day before, and it grows faster and faster. Double the pile every day, and by the end of the month it's taller than the inn.

            **The smallest program:** all three shapes, as a table.

            ```
            using Emberfall.Rules;

            Console.WriteLine("Level  Straight  Squared  Doubling");
            for (int level = 1; level <= 8; level++)
            {
                Console.WriteLine($"{level,5}  {Curves.Straight(level, 10, 10),8}  {Curves.Squared(level, 10),7}  {Curves.Doubling(level, 10),8}");
            }

            namespace Emberfall.Rules
            {
                public static class Curves
                {
                    public static int Straight(int level, int start, int step) => start + step * (level - 1);

                    public static int Squared(int level, int scale) => scale * level * level;

                    public static int Doubling(int level, int start) => (int)(start * Math.Pow(2, level - 1));
                }
            }
            ```

            ```text
            Level  Straight  Squared  Doubling
                1        10       10        10
                2        20       40        20
                3        30       90        40
                4        40      160        80
                5        50      250       160
                6        60      360       320
                7        70      490       640
                8        80      640      1280
            ```

            **Piece by piece:**

            - Straight is `start + step * (level - 1)`: it starts at start at level 1, and adds the same step each level.
            - Squared is `scale * level * level`: each level adds more than the one before: 30, then 50, then 70.
            - Doubling is `start * 2` to the power `level - 1`, worked out with Math.Pow (lesson 1.10.3), which gives a double. A power of 2 times a whole number is whole, so the cast keeps it exact.
            - The table is the point. `{level,5}` and the others pad each column (lesson 1.9.11), so the shapes line up and you can see doubling start slowest and pass squared at level 7.

            **Gentler multiplying.** Doubling is far too steep for most things: by level 20 it's over 500,000 times where it started. Multiply by less than 2 instead: × 1.1 grows by a tenth each level. Emberfall's experience works like that: 165 XP to get from level 1 to level 2, then about a tenth more each level. `165 * Math.Pow(1.1, level - 1)` isn't whole, so round it, and a tidy table rounds to the nearest 5: `(int)Math.Round(xp / 5) * 5`.

            **Which shape for what:**

            1. Health: straight. Emberfall's design says health = base + level × 14 + Vigour × 10.
            2. Costs: squared or gently multiplying, so prices keep up with what players earn.
            3. Experience to the next level: gently multiplying, so each level takes a little longer.
            4. Doubling: only for something meant to run away fast, and only for a few levels.

            **The rules:**

            1. Straight: start + step × (level - 1). Squared: scale × level². Multiplying: start × rate to the power level - 1.
            2. Write the curve once, in the rules, and ask it for any level.
            3. Round once, at the end, to whole or tidy numbers.
            4. Print a table of every level, and read it: that's how a curve is checked.

            **Common mistakes:**

            - level instead of level - 1: then level 1 isn't the start. `Straight(1, 10, 10)` would be 20.
            - `level ^ 2` for squared: `^` is the exclusive or (lesson 1.10.10), so `3 ^ 2` is 1. Write `level * level`.
            - `int xp = 165 * Math.Pow(1.1, level - 1);` is **CS0266**: Pow gives a double. Round it and cast.
            - Doubling for too many levels: the numbers soon pass the most an int can hold (lesson 1.10.7).
            """,
        UnderTheHood = """
            **Adding, or multiplying.** A straight curve adds the same amount each level. A squared one adds a growing amount: with a scale of 10 the gaps are 30, 50, 70 and so on, each 20 more than the last. A multiplying curve multiplies by the same rate each level, so its gaps grow in proportion to the curve itself, which is why it always overtakes the others in the end.

            **A tenth a level adds up.** 1.1 to the power 19 is about 6.1, so Emberfall's 165 XP at level 1 becomes about 1,009 by level 20. A tenth sounds small, but it's a tenth of an ever bigger number. The design's whole curve, up to level 60, comes to about a million XP in all; unit 7.3 shapes it in depth.

            **Totals are running totals.** The XP needed to reach a level is every earlier level's needs added up, a running total (lesson 1.5.5). Tables usually show both: what this level needs, and what it takes to get here.

            **Why tables, not graphs.** On a phone, a column of numbers is the quickest picture of a curve. Read down it: is each step a sensible size? Does anything jump? Where do two curves cross? Unit 7.3 turns that reading into tests that find walls in a curve.
            """,
        Examples =
        [
            new WorkedExample(
                "Three shapes, side by side",
                """
                using Emberfall.Rules;

                Console.WriteLine("Level  Straight  Squared  Doubling");
                for (int level = 1; level <= 8; level++)
                {
                    Console.WriteLine($"{level,5}  {Curves.Straight(level, 10, 10),8}  {Curves.Squared(level, 10),7}  {Curves.Doubling(level, 10),8}");
                }

                namespace Emberfall.Rules
                {
                    public static class Curves
                    {
                        public static int Straight(int level, int start, int step) => start + step * (level - 1);

                        public static int Squared(int level, int scale) => scale * level * level;

                        public static int Doubling(int level, int start) => (int)(start * Math.Pow(2, level - 1));
                    }
                }
                """,
                """
                This prints:

                ```text
                Level  Straight  Squared  Doubling
                    1        10       10        10
                    2        20       40        20
                    3        30       90        40
                    4        40      160        80
                    5        50      250       160
                    6        60      360       320
                    7        70      490       640
                    8        80      640      1280
                ```

                All three start at 10. Straight climbs by 10 a level. Squared climbs by more each time. Doubling looks tame for six levels, then passes squared at level 7 and is twice its size by level 8. Each column's width in the braces matches its heading, so the numbers sit under their names.

                **Try this:** change the loop to go to level 12. Doubling reaches 20480, while squared is only at 1440.
                """),
            new WorkedExample(
                "Emberfall's health, a straight line",
                """
                using Emberfall.Rules;

                int[] levels = [1, 5, 10, 15, 20];
                Console.WriteLine("Level  Vigour 2  Vigour 5");
                foreach (int level in levels)
                {
                    Console.WriteLine($"{level,5}  {Health.ForLevel(level, 2),8}  {Health.ForLevel(level, 5),8}");
                }

                namespace Emberfall.Rules
                {
                    public static class Health
                    {
                        public const int Base = 60;

                        public static int ForLevel(int level, int vigour) => Base + level * 14 + vigour * 10;
                    }
                }
                """,
                """
                This prints:

                ```text
                Level  Vigour 2  Vigour 5
                    1        94       124
                    5       150       180
                   10       220       250
                   15       290       320
                   20       360       390
                ```

                Emberfall's design gives the formula; the base, 60, is chosen here. Every level adds 14, so five levels add 70, and the column climbs evenly. Vigour adds 10 a point at every level, so the two columns stay 30 apart. A level 1 hero with 94 health and a level 9 one with about 200 sit inside the design's band for levels 1 to 9.

                **Try this:** make the base 50. Every number in both columns drops by 10, from level 1 to level 20, from one change.
                """),
            new WorkedExample(
                "Experience, a tenth more each level",
                """
                using Emberfall.Rules;

                Console.WriteLine("Level  To next  Total");
                int total = 0;
                for (int level = 1; level <= 10; level++)
                {
                    int toNext = Experience.ToNext(level);
                    Console.WriteLine($"{level,5}  {toNext,7}  {total,5}");
                    total += toNext;
                }

                namespace Emberfall.Rules
                {
                    public static class Experience
                    {
                        public static int ToNext(int level)
                        {
                            double xp = 165 * Math.Pow(1.1, level - 1);
                            return (int)Math.Round(xp / 5) * 5;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Level  To next  Total
                    1      165      0
                    2      180    165
                    3      200    345
                    4      220    545
                    5      240    765
                    6      265   1005
                    7      290   1270
                    8      320   1560
                    9      355   1880
                   10      390   2235
                ```

                "To next" is the XP a level needs before the next one; "Total" is the XP it takes to reach that level, a running total of the column beside it, added after each row is printed. Level 2 needs 165 × 1.1, which is 181.5, and dividing by 5, rounding and multiplying by 5 tidies it to 180. Each level needs a little more than the last, never a sudden wall.

                **Try this:** make the rate 1.2. Level 10 now needs about 850 XP, more than twice as much.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Curves.Straight(1, 10, 10));
                Console.WriteLine(Curves.Straight(4, 10, 10));
                """,
                "With Straight being start + step * (level - 1), what do these print?",
                ["10, then 40", "20, then 50", "10, then 50", "0, then 30"],
                0,
                "At level 1, level - 1 is 0, so it's the start, 10. At level 4, three steps of 10 are added: 40."),
            new PredictQuestion(
                """
                int level = 3;
                Console.WriteLine(level ^ 2);
                """,
                "What does this print?",
                ["1", "9", "6", "8"],
                0,
                "^ isn't a power in C#: it's the exclusive or, working on bits. 3 is 11 in binary and 2 is 10, and their exclusive or is 01, which is 1."),
            new PredictQuestion(
                """
                Console.WriteLine(Curves.Doubling(11, 1));
                """,
                "With Doubling being start * 2 to the power level - 1, what does this print?",
                ["1024", "2048", "22", "11"],
                0,
                "Ten doublings of 1: 2, 4, 8 and so on up to 1024. That's why doubling is kept for short runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.3.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Further up the table",
                Prompt = """
                    This is the lesson's table of three shapes. Extend it to level 10, to see how far doubling runs away:

                    ```text
                    Level  Straight  Squared  Doubling
                        1        10       10        10
                        2        20       40        20
                        3        30       90        40
                        4        40      160        80
                        5        50      250       160
                        6        60      360       320
                        7        70      490       640
                        8        80      640      1280
                        9        90      810      2560
                       10       100     1000      5120
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Console.WriteLine("Level  Straight  Squared  Doubling");
                    for (int level = 1; level <= 8; level++)
                    {
                        Console.WriteLine($"{level,5}  {Curves.Straight(level, 10, 10),8}  {Curves.Squared(level, 10),7}  {Curves.Doubling(level, 10),8}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Curves
                        {
                            public static int Straight(int level, int start, int step) => start + step * (level - 1);

                            public static int Squared(int level, int scale) => scale * level * level;

                            public static int Doubling(int level, int start) => (int)(start * Math.Pow(2, level - 1));
                        }
                    }
                    """,
                ExpectedOutput = "Level  Straight  Squared  Doubling\n    1        10       10        10\n    2        20       40        20\n    3        30       90        40\n    4        40      160        80\n    5        50      250       160\n    6        60      360       320\n    7        70      490       640\n    8        80      640      1280\n    9        90      810      2560\n   10       100     1000      5120",
                MustContain = ["level <= 10"],
                MustNotContain = ["5120"],
                Hint = "Only the loop's end changes. The padding already leaves room for bigger numbers.",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine("Level  Straight  Squared  Doubling");
                    for (int level = 1; level <= 10; level++)
                    {
                        Console.WriteLine($"{level,5}  {Curves.Straight(level, 10, 10),8}  {Curves.Squared(level, 10),7}  {Curves.Doubling(level, 10),8}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Curves
                        {
                            public static int Straight(int level, int start, int step) => start + step * (level - 1);

                            public static int Squared(int level, int scale) => scale * level * level;

                            public static int Doubling(int level, int start) => (int)(start * Math.Pow(2, level - 1));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A hardy hero's health",
                Prompt = """
                    Write a plain program, with no engine. In namespace Emberfall.Rules, a static class `Health` has `ForLevel(int level, int vigour)`: 60 + level × 14 + vigour × 10. Print a hero's health with 3 Vigour for levels 1 to 5:

                    ```text
                    Level 1: 104 health
                    Level 2: 118 health
                    Level 3: 132 health
                    Level 4: 146 health
                    Level 5: 160 health
                    ```
                    """,
                ExpectedOutput = "Level 1: 104 health\nLevel 2: 118 health\nLevel 3: 132 health\nLevel 4: 146 health\nLevel 5: 160 health",
                MustContain = ["namespace Emberfall.Rules", "Health.ForLevel("],
                MustNotContain = ["Sharpen.Engine", "104", "160"],
                Hint = "One line in the rule, and a for loop from 1 to 5 that asks it for each level.",
                Solution = """
                    using Emberfall.Rules;

                    for (int level = 1; level <= 5; level++)
                    {
                        Console.WriteLine($"Level {level}: {Health.ForLevel(level, 3)} health");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Health
                        {
                            public static int ForLevel(int level, int vigour) => 60 + level * 14 + vigour * 10;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.6.e3",
                Tier = ExerciseTier.Core,
                Title = "The trainer's fees",
                Prompt = """
                    Write a plain program, with no engine. In namespace Emberfall.Rules, a static class `Training` has `Cost(int level)`: 2 gold times the level squared. Print it for levels 1, 5, 10, 15 and 20, from an array:

                    ```text
                    Level 1: 2 gold
                    Level 5: 50 gold
                    Level 10: 200 gold
                    Level 15: 450 gold
                    Level 20: 800 gold
                    ```
                    """,
                ExpectedOutput = "Level 1: 2 gold\nLevel 5: 50 gold\nLevel 10: 200 gold\nLevel 15: 450 gold\nLevel 20: 800 gold",
                MustContain = ["namespace Emberfall.Rules", "level * level"],
                MustNotContain = ["Sharpen.Engine", "^", "800"],
                Hint = "Squared is the level times itself: 2 * level * level. ^ isn't a power in C#.",
                Solution = """
                    using Emberfall.Rules;

                    int[] levels = [1, 5, 10, 15, 20];
                    foreach (int level in levels)
                    {
                        Console.WriteLine($"Level {level}: {Training.Cost(level)} gold");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Training
                        {
                            public static int Cost(int level) => 2 * level * level;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Half as much again",
                Prompt = """
                    The ratcatchers' bounty starts at 16 gold and doubles every level, which is too steep. Change `Bounty.ForLevel` so it grows by half each level instead: 16 times 1.5 to the power level - 1, rounded with Math.Round and cast to int:

                    ```text
                    Level 1: 16 gold
                    Level 2: 24 gold
                    Level 3: 36 gold
                    Level 4: 54 gold
                    Level 5: 81 gold
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    for (int level = 1; level <= 5; level++)
                    {
                        Console.WriteLine($"Level {level}: {Bounty.ForLevel(level)} gold");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Bounty
                        {
                            public static int ForLevel(int level) => (int)(16 * Math.Pow(2, level - 1));
                        }
                    }
                    """,
                ExpectedOutput = "Level 1: 16 gold\nLevel 2: 24 gold\nLevel 3: 36 gold\nLevel 4: 54 gold\nLevel 5: 81 gold",
                MustContain = ["Math.Pow(1.5, level - 1)", "Math.Round("],
                MustNotContain = ["Math.Pow(2,"],
                Hint = "Only the rate changes, from 2 to 1.5. With a rate that isn't whole, round before the cast.",
                Solution = """
                    using Emberfall.Rules;

                    for (int level = 1; level <= 5; level++)
                    {
                        Console.WriteLine($"Level {level}: {Bounty.ForLevel(level)} gold");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Bounty
                        {
                            public static int ForLevel(int level) => (int)Math.Round(16 * Math.Pow(1.5, level - 1));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: three shapes",
                Prompt = """
                    Without looking back, write a plain program with a static class `Curves` in namespace Emberfall.Rules: `Straight(int level, int start, int step)`, `Squared(int level, int scale)` and `Doubling(int level, int start)`. Print levels 1 to 4 with a start, step and scale of 10:

                    ```text
                    Level 1: straight 10, squared 10, doubling 10
                    Level 2: straight 20, squared 40, doubling 20
                    Level 3: straight 30, squared 90, doubling 40
                    Level 4: straight 40, squared 160, doubling 80
                    ```
                    """,
                ExpectedOutput = "Level 1: straight 10, squared 10, doubling 10\nLevel 2: straight 20, squared 40, doubling 20\nLevel 3: straight 30, squared 90, doubling 40\nLevel 4: straight 40, squared 160, doubling 80",
                MustContain = ["namespace Emberfall.Rules", "level - 1", "Math.Pow("],
                MustNotContain = ["Sharpen.Engine", "squared 160"],
                Hint = "Straight adds a step for every level after the first; squared multiplies the level by itself; doubling multiplies the start by 2 for every level after the first.",
                Solution = """
                    using Emberfall.Rules;

                    for (int level = 1; level <= 4; level++)
                    {
                        Console.WriteLine($"Level {level}: straight {Curves.Straight(level, 10, 10)}, squared {Curves.Squared(level, 10)}, doubling {Curves.Doubling(level, 10)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Curves
                        {
                            public static int Straight(int level, int start, int step) => start + step * (level - 1);

                            public static int Squared(int level, int scale) => scale * level * level;

                            public static int Doubling(int level, int start) => (int)(start * Math.Pow(2, level - 1));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Shapes, tested",
                Prompt = """
                    Write `Curves` in namespace Emberfall.Rules, as in the lesson, and NUnit tests in `CurvesTests` that check each shape's promise rather than a single number:

                    1. `Straight_starts_at_its_start`: Straight(1, 60, 14) is 60.
                    2. `Straight_adds_the_same_step_each_level`: for levels 1 to 19, the next level's value minus this one's is 14.
                    3. `Squared_adds_more_each_level`: for levels 1 to 18, the gap from level + 1 to level + 2 is greater than the gap from level to level + 1, with a scale of 10. Use `Is.GreaterThan`.
                    4. `Doubling_doubles`: for levels 1 to 10, Doubling(level + 1, 3) is twice Doubling(level, 3).

                    ```text
                    Passed: CurvesTests.Straight_starts_at_its_start
                    Passed: CurvesTests.Straight_adds_the_same_step_each_level
                    Passed: CurvesTests.Squared_adds_more_each_level
                    Passed: CurvesTests.Doubling_doubles
                    ```
                    """,
                ExpectedOutput = "Passed: CurvesTests.Straight_starts_at_its_start\nPassed: CurvesTests.Straight_adds_the_same_step_each_level\nPassed: CurvesTests.Squared_adds_more_each_level\nPassed: CurvesTests.Doubling_doubles",
                MustContain = ["using NUnit.Framework;", "Is.GreaterThan(", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Each of the last three tests is a for loop with one Assert.That inside. Work out the gaps into variables first, so the assert reads clearly.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class CurvesTests
                    {
                        [Test]
                        public void Straight_starts_at_its_start()
                        {
                            Assert.That(Curves.Straight(1, 60, 14), Is.EqualTo(60));
                        }

                        [Test]
                        public void Straight_adds_the_same_step_each_level()
                        {
                            for (int level = 1; level <= 19; level++)
                            {
                                Assert.That(Curves.Straight(level + 1, 60, 14) - Curves.Straight(level, 60, 14), Is.EqualTo(14));
                            }
                        }

                        [Test]
                        public void Squared_adds_more_each_level()
                        {
                            for (int level = 1; level <= 18; level++)
                            {
                                int gap = Curves.Squared(level + 1, 10) - Curves.Squared(level, 10);
                                int nextGap = Curves.Squared(level + 2, 10) - Curves.Squared(level + 1, 10);
                                Assert.That(nextGap, Is.GreaterThan(gap));
                            }
                        }

                        [Test]
                        public void Doubling_doubles()
                        {
                            for (int level = 1; level <= 10; level++)
                            {
                                Assert.That(Curves.Doubling(level + 1, 3), Is.EqualTo(2 * Curves.Doubling(level, 3)));
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Curves
                        {
                            public static int Straight(int level, int start, int step) => start + step * (level - 1);

                            public static int Squared(int level, int scale) => scale * level * level;

                            public static int Doubling(int level, int start) => (int)(start * Math.Pow(2, level - 1));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Where two prices cross",
                Prompt = """
                    The smith's swords cost 100 gold at level 1 and 50 more each level: straight. His armour costs 10 gold times the level squared. Write a plain program with `Curves.Straight` and `Curves.Squared` in namespace Emberfall.Rules, and print both prices a level at a time, from level 1, stopping at the first level where the armour costs more than the sword:

                    ```text
                    Level 1: straight 100, squared 10
                    Level 2: straight 150, squared 40
                    Level 3: straight 200, squared 90
                    Level 4: straight 250, squared 160
                    Level 5: straight 300, squared 250
                    Level 6: straight 350, squared 360
                    The squared price passes the straight one at level 6.
                    ```
                    """,
                ExpectedOutput = "Level 1: straight 100, squared 10\nLevel 2: straight 150, squared 40\nLevel 3: straight 200, squared 90\nLevel 4: straight 250, squared 160\nLevel 5: straight 300, squared 250\nLevel 6: straight 350, squared 360\nThe squared price passes the straight one at level 6.",
                MustContain = ["namespace Emberfall.Rules", "Curves.Straight(", "Curves.Squared("],
                MustNotContain = ["Sharpen.Engine", "at level 6"],
                Hint = "A do-while loop fits: print the level, and go round again while the squared price is still at or below the straight one. Count the level up inside it.",
                Solution = """
                    using Emberfall.Rules;

                    int level = 0;
                    int straight;
                    int squared;
                    do
                    {
                        level++;
                        straight = Curves.Straight(level, 100, 50);
                        squared = Curves.Squared(level, 10);
                        Console.WriteLine($"Level {level}: straight {straight}, squared {squared}");
                    }
                    while (squared <= straight);

                    Console.WriteLine($"The squared price passes the straight one at level {level}.");

                    namespace Emberfall.Rules
                    {
                        public static class Curves
                        {
                            public static int Straight(int level, int start, int step) => start + step * (level - 1);

                            public static int Squared(int level, int scale) => scale * level * level;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Choosing the rate",
                Prompt = """
                    The designer wants level 1 to need 165 XP and level 9 to need about 400, and asks which rate does it best: 1.08, 1.10 or 1.12. Write a plain program with a rule in namespace Emberfall.Rules: a static class `Experience` with `ToNext(int level, double rate)`, which is 165 times the rate to the power level - 1, rounded to the nearest whole XP. Then:

                    1. For each rate, from an array, print level 9's XP, with the rate to two places.
                    2. Find the rate whose level 9 is closest to 400, with LINQ's MinBy and Math.Abs, and print it.

                    ```text
                    Rate 1.08: level 9 needs 305 XP
                    Rate 1.10: level 9 needs 354 XP
                    Rate 1.12: level 9 needs 409 XP
                    Closest to 400: 1.12
                    ```
                    """,
                ExpectedOutput = "Rate 1.08: level 9 needs 305 XP\nRate 1.10: level 9 needs 354 XP\nRate 1.12: level 9 needs 409 XP\nClosest to 400: 1.12",
                MustContain = ["namespace Emberfall.Rules", "Math.Pow(", ".MinBy(", "Math.Abs("],
                MustNotContain = ["Sharpen.Engine", "409", "Closest to 400: 1.12"],
                Hint = "rates.MinBy(rate => Math.Abs(Experience.ToNext(9, rate) - 400)) gives the rate itself. Show it with :F2.",
                Solution = """
                    using Emberfall.Rules;

                    double[] rates = [1.08, 1.10, 1.12];
                    foreach (double rate in rates)
                    {
                        Console.WriteLine($"Rate {rate:F2}: level 9 needs {Experience.ToNext(9, rate)} XP");
                    }

                    double best = rates.MinBy(rate => Math.Abs(Experience.ToNext(9, rate) - 400));
                    Console.WriteLine($"Closest to 400: {best:F2}");

                    namespace Emberfall.Rules
                    {
                        public static class Experience
                        {
                            public static int ToNext(int level, double rate) => (int)Math.Round(165 * Math.Pow(rate, level - 1));
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.3.6.pc1",
                Title = "Growth curves, tested in Unity",
                Steps = """
                    1. Open Practice and the Test Runner (Window > General > Test Runner).
                    2. Click Assets/Scripts/Rules, make a MonoBehaviour Script called Curves, and replace everything in it with the first file below.
                    3. Click Assets/Scripts/Tests, make a C# Test Script called CurvesTests, and replace everything in it with the second file: exercise 6's tests.
                    4. Save both, switch to Unity, and click Run All in the EditMode tab.
                    5. In Curves.cs, change Squared to `scale * level * 2`, save, and Run All again. Then put it back.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public static class Curves
                        {
                            public static int Straight(int level, int start, int step) => start + step * (level - 1);

                            public static int Squared(int level, int scale) => scale * level * level;

                            public static int Doubling(int level, int start) => (int)(start * Math.Pow(2, level - 1));
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class CurvesTests
                    {
                        [Test]
                        public void Straight_starts_at_its_start()
                        {
                            Assert.That(Curves.Straight(1, 60, 14), Is.EqualTo(60));
                        }

                        [Test]
                        public void Straight_adds_the_same_step_each_level()
                        {
                            for (int level = 1; level <= 19; level++)
                            {
                                Assert.That(Curves.Straight(level + 1, 60, 14) - Curves.Straight(level, 60, 14), Is.EqualTo(14));
                            }
                        }

                        [Test]
                        public void Squared_adds_more_each_level()
                        {
                            for (int level = 1; level <= 18; level++)
                            {
                                int gap = Curves.Squared(level + 1, 10) - Curves.Squared(level, 10);
                                int nextGap = Curves.Squared(level + 2, 10) - Curves.Squared(level + 1, 10);
                                Assert.That(nextGap, Is.GreaterThan(gap));
                            }
                        }

                        [Test]
                        public void Doubling_doubles()
                        {
                            for (int level = 1; level <= 10; level++)
                            {
                                Assert.That(Curves.Doubling(level + 1, 3), Is.EqualTo(2 * Curves.Doubling(level, 3)));
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists CurvesTests under Emberfall.Tests with its four tests, and Run All turns them green beside the earlier ones. After step 5, Squared_adds_more_each_level turns red, with a message saying it expected a number greater than 20 but was 20: a straight line's gaps never grow. The others stay green. Put back, all green.
                    """,
                Troubleshooting = """
                    - `The name 'Math' does not exist in the current context`: Curves.cs is missing `using System;`.
                    - CurvesTests doesn't appear: it isn't in Assets/Scripts/Tests.
                    - `The namespace 'Emberfall.Rules' already contains a definition for 'Curves'`: there are two Curves files, perhaps one made twice. Delete the extra one.
                    """,
            },
            new PcTask
            {
                Id = "6.3.6.pc2",
                Title = "An experience table in the Console window",
                Steps = """
                    1. Click Assets/Scripts/Rules, make a MonoBehaviour Script called Experience, and replace everything in it with the first file below: the lesson's third example, as a rule.
                    2. Click Assets/Scripts/Game, make a MonoBehaviour Script called ExperienceTable, and replace everything in it with the second file. A script logs one line at a time, so each row is its own Console message.
                    3. Open the Game Maths scene, choose + > Create Empty in the Hierarchy, rename it Experience Table, and add the ExperienceTable script. Save the scene, press Play, read the Console window, and stop.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public static class Experience
                        {
                            public static int ToNext(int level)
                            {
                                double xp = 165 * Math.Pow(1.1, level - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class ExperienceTable : MonoBehaviour
                    {
                        [SerializeField] private int _levels = 10;

                        void Start()
                        {
                            int total = 0;
                            for (int level = 1; level <= _levels; level++)
                            {
                                int toNext = Experience.ToNext(level);
                                Debug.Log($"Level {level}: {toNext} to next, {total} in all");
                                total += toNext;
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows ten lines, from `Level 1: 165 to next, 0 in all` and `Level 2: 180 to next, 165 in all` down to `Level 10: 390 to next, 2235 in all`: the same numbers as your phone's table.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Experience' could not be found` in ExperienceTable: Experience.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - The numbers differ from your phone's: check ToNext divides by 5 before rounding and multiplies by 5 after.
                    - Nothing appears: the Experience Table game object doesn't have the script.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.3.6.d1",
                Prompt = """
                    The squared curve should give 10, 40, 90 and 160, but it gives 30, 0, 10 and 60. Fix it so it prints:

                    ```text
                    Level 1: 10
                    Level 2: 40
                    Level 3: 90
                    Level 4: 160
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    for (int level = 1; level <= 4; level++)
                    {
                        Console.WriteLine($"Level {level}: {Curves.Squared(level, 10)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Curves
                        {
                            public static int Squared(int level, int scale) => scale * (level ^ 2);
                        }
                    }
                    """,
                ExpectedOutput = "Level 1: 10\nLevel 2: 40\nLevel 3: 90\nLevel 4: 160",
                Hint = "In C#, ^ isn't a power. How do you square a number without it?",
                Solution = """
                    using Emberfall.Rules;

                    for (int level = 1; level <= 4; level++)
                    {
                        Console.WriteLine($"Level {level}: {Curves.Squared(level, 10)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Curves
                        {
                            public static int Squared(int level, int scale) => scale * level * level;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.3.6.d2",
                Prompt = """
                    The compiler stops with **CS0266**: Cannot implicitly convert type 'double' to 'int'. An explicit conversion exists (are you missing a cast?). Fix the rule so it rounds to the nearest whole XP and prints:

                    ```text
                    Level 1: 100 XP
                    Level 2: 110 XP
                    Level 3: 121 XP
                    Level 4: 133 XP
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    for (int level = 1; level <= 4; level++)
                    {
                        Console.WriteLine($"Level {level}: {Experience.ToNext(level)} XP");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Experience
                        {
                            public static int ToNext(int level)
                            {
                                int xp = 100 * Math.Pow(1.1, level - 1);
                                return xp;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Level 1: 100 XP\nLevel 2: 110 XP\nLevel 3: 121 XP\nLevel 4: 133 XP",
                Hint = "Math.Pow gives a double. Round it, then cast the rounded double to int.",
                Solution = """
                    using Emberfall.Rules;

                    for (int level = 1; level <= 4; level++)
                    {
                        Console.WriteLine($"Level {level}: {Experience.ToNext(level)} XP");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Experience
                        {
                            public static int ToNext(int level)
                            {
                                double xp = 100 * Math.Pow(1.1, level - 1);
                                return (int)Math.Round(xp);
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a growth curve?",
                null,
                ["A formula for how a number grows with level, such as straight, squared or doubling", "A graph Unity draws in the Inspector", "The path a thrown spear takes", "A list of numbers typed in by hand"],
                0,
                "One formula makes every level's number, so changing it changes them all."),
            new QuizQuestion(
                "Which shape suits health, by Emberfall's design?",
                null,
                ["Straight: the same amount added each level", "Doubling", "Squared", "No growth: health never changes"],
                0,
                "Health = base + level × 14 + Vigour × 10: every level adds 14."),
            new QuizQuestion(
                "Why does Straight use level - 1 rather than level?",
                "public static int Straight(int level, int start, int step) => start + step * (level - 1);",
                ["So level 1 gives exactly the start", "Because levels count from 0 in C#", "To make the curve grow faster", "Because Math.Pow needs it"],
                0,
                "At level 1, level - 1 is 0 and no steps are added. With level, level 1 would already be one step past the start."),
            new QuizQuestion(
                "Experience grows by a tenth each level. Which formula is that?",
                null,
                ["start * Math.Pow(1.1, level - 1)", "start + 0.1 * level", "start * level * level", "start * Math.Pow(2, level - 1)"],
                0,
                "Multiplying by 1.1 for every level after the first adds a tenth each time. start + 0.1 * level would barely grow at all."),
            new QuizQuestion(
                "How do you check a growth curve is right?",
                null,
                ["Print a table of every level and read down it, and test the shape's promises", "Run the game to level 20 and see", "Check level 1 only", "Compile it: the compiler checks the numbers"],
                0,
                "A table shows every step at once: jumps, crossings and runaway growth. Tests keep the shape from changing by accident."),
        ],
        RecapCards =
        [
            new RecapCard("6.3.6.c1", "What is a growth curve?", "A formula for how a number grows with level, such as straight, squared or doubling, for experience, costs and health."),
            new RecapCard("6.3.6.c2", "Write the three shapes.", "Straight: start + step * (level - 1). Squared: scale * level * level. Doubling: start * Math.Pow(2, level - 1)."),
            new RecapCard("6.3.6.c3", "How do you grow by a tenth each level, as a tidy number?", "start * Math.Pow(1.1, level - 1), then (int)Math.Round(xp / 5) * 5 for the nearest 5."),
            new RecapCard("6.3.6.c4", "Why is level ^ 2 wrong for squared?", "^ is the exclusive or in C#, not a power: 3 ^ 2 is 1. Write level * level."),
        ],
    };

    private static LessonContent ClampingWrappingAndRemapping() => new()
    {
        LessonId = "6.3.7",
        Concept = """
            A value that runs past where it belongs can do one of three things: stop at the edge, wrap round to the other end, or turn and come back. Mathf has one for each: `Clamp` and `Clamp01` stop, `Repeat` wraps round, and `PingPong` goes back and forth. And to **remap** a value is to turn it from one range into the matching value in another, such as health from 0 to 200 into a bar 0 to 10 long.

            **Why you'd want it.** Morale can't go past 100: clamp it. Emberfall's world clock goes from 23:00 to 0:00, never 24:00: wrap it. A lantern on a chain swings out and back: ping-pong. A hero's health, from 0 to 200, has to fit a bar 10 characters long: remap it.

            Think of four things in a tavern. A tankard holds what it holds, and pouring more just spills: that's a clamp. The clock on the wall goes round and starts again: a wrap. The pendulum swings out and back: ping-pong. And the map on the wall is drawn to scale, an inch for every mile: a remap.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("World").AddComponent<Keepers>();
            Application.Run();

            public class Keepers : MonoBehaviour
            {
                void Start()
                {
                    Debug.Log($"Clamp01(1.3): {Mathf.Clamp01(1.3f)}");
                    Debug.Log($"Repeat(26, 24): {Mathf.Repeat(26f, 24f)}");
                    Debug.Log($"Repeat(-1, 24): {Mathf.Repeat(-1f, 24f)}");
                    Debug.Log($"PingPong(7, 5): {Mathf.PingPong(7f, 5f)}");
                    float bar = Mathf.Lerp(0f, 10f, Mathf.InverseLerp(0f, 200f, 150f));
                    Debug.Log($"150 of 200, remapped to 0 to 10: {bar}");
                }
            }
            ```

            ```text
            Clamp01(1.3): 1
            Repeat(26, 24): 2
            Repeat(-1, 24): 23
            PingPong(7, 5): 3
            150 of 200, remapped to 0 to 10: 7.5
            ```

            **Piece by piece:**

            - `Mathf.Clamp01(x)` is `Mathf.Clamp(x, 0f, 1f)`: for fractions, such as a t or a brightness, that must stay from 0 to 1.
            - `Mathf.Repeat(t, length)` wraps t into the range from 0 up to, but not including, length: 26 hours is 2 o'clock. It wraps the other way too: an hour before midnight, -1, is 23.
            - `Mathf.PingPong(t, length)` climbs from 0 to length, then back down to 0, over and over: at 7, it has gone up to 5 and back 2, to 3. Unity's docs say t should keep growing, such as Time.time.
            - A remap is two steps you know: InverseLerp says how far through the first range the value is, and Lerp finds the same place in the second. 150 is 0.75 of the way to 200, and 0.75 of the way to 10 is 7.5.

            **Why not %?** The remainder operator (lesson 1.10.1) wraps too, for positive numbers. But it keeps the sign: `-1 % 24` is -1, an hour that doesn't exist. Repeat always lands from 0 up to length. Unity's docs point out that difference.

            **Edges.** Repeat never gives length itself: `Mathf.Repeat(24f, 24f)` is 0, as midnight is 0:00. PingPong gives both 0 and length. A remap made with Lerp and InverseLerp clamps, because both of them do: 250 of 200 remaps to 10, not 12.5.

            **In the rules.** The rules have Math.Clamp, and write the rest themselves: an int wraps with `((value % length) + length) % length`, which turns -1 into 23, and Remap is the rules' own InverseLerp handed to their own Lerp:

            ```
            public static int Wrap(int value, int length) => ((value % length) + length) % length;

            public static double Remap(double value, double fromLow, double fromHigh, double toLow, double toHigh) =>
                Lerp(toLow, toHigh, InverseLerp(fromLow, fromHigh, value));
            ```

            **The rules:**

            1. To stop at the edges, clamp: Clamp, or Clamp01 for 0 to 1.
            2. To go round, wrap with Repeat: from 0 up to, but not including, length, negatives too.
            3. To go back and forth, PingPong, with a t that keeps growing.
            4. To remap, InverseLerp out of the first range, then Lerp into the second.
            5. In the rules, Math.Clamp, the double-remainder wrap, and Remap from your own Lerp.

            **Common mistakes:**

            - Wrapping with % when the value can go below 0: -1 % 24 is -1, and an array index of -1 stops the program with an IndexOutOfRangeException.
            - Clamping something that should wrap: a clock clamped to 23 stops at 23:00 forever.
            - Expecting Repeat to reach the length: 24 wraps to 0.
            - The ranges swapped in a remap: InverseLerp takes the range the value comes from, and Lerp the range it goes to.
            """,
        UnderTheHood = """
            **How Repeat works.** Repeat takes away whole lengths: t - Floor(t / length) × length. Floor rounds down, even for negatives, so -1 / 24 floors to -1, and -1 - (-1 × 24) is 23. % drops the fraction instead, towards zero, which is why it keeps the sign. The rules' double-remainder wrap gets there another way: adding one length before the second % lifts any negative remainder above 0.

            **How PingPong works.** It wraps t into twice the length with Repeat, so it climbs for one length and has a second length left. Then it folds that second half back: length - |t - length|. At 7 with a length of 5, Repeat gives 7, and 5 - |7 - 5| is 3.

            **A remap keeps proportions.** Whatever fraction of the way through the first range a value is, it's the same fraction through the second. That's all a scale on a map does, and why a remap's answer for the middle of one range is always the middle of the other, whichever way round the second range runs.

            **Day and night use two.** Emberfall's clock wraps the hours with Repeat, and the light can rise to noon and fall away again with PingPong on the hour, remapped into a bar or a word. The challenge builds it.
            """,
        Examples =
        [
            new WorkedExample(
                "Clamp, wrap, ping-pong and remap",
                """
                using Sharpen.Engine;

                new GameObject("World").AddComponent<Keepers>();
                Application.Run();

                public class Keepers : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"Clamp01(1.3): {Mathf.Clamp01(1.3f)}");
                        Debug.Log($"Repeat(26, 24): {Mathf.Repeat(26f, 24f)}");
                        Debug.Log($"Repeat(-1, 24): {Mathf.Repeat(-1f, 24f)}");
                        Debug.Log($"PingPong(7, 5): {Mathf.PingPong(7f, 5f)}");
                        float bar = Mathf.Lerp(0f, 10f, Mathf.InverseLerp(0f, 200f, 150f));
                        Debug.Log($"150 of 200, remapped to 0 to 10: {bar}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Clamp01(1.3): 1
                Repeat(26, 24): 2
                Repeat(-1, 24): 23
                PingPong(7, 5): 3
                150 of 200, remapped to 0 to 10: 7.5
                ```

                Each line is one keeper. Clamp01 stops 1.3 at 1. Repeat takes a whole day off 26 hours, and adds one to -1. PingPong climbs to 5 and has come back 2. The remap finds 150's place in 0 to 200 and the same place in 0 to 10.

                **Try this:** log `Mathf.Repeat(24f, 24f)` and `Mathf.PingPong(10f, 5f)`. They give 0 and 0: midnight is 0:00, and after twice its length the swing is back where it began.
                """),
            new WorkedExample(
                "Emberfall's world clock",
                """
                using Sharpen.Engine;

                new GameObject("World").AddComponent<WorldClock>();
                Application.Run();

                public class WorldClock : MonoBehaviour
                {
                    void Start()
                    {
                        float dawn = 6f;
                        float[] passed = [0f, 9.5f, 20f, 30.5f];
                        foreach (float hours in passed)
                        {
                            float clock = Mathf.Repeat(dawn + hours, 24f);
                            int hour = Mathf.FloorToInt(clock);
                            int minutes = Mathf.RoundToInt((clock - hour) * 60);
                            Debug.Log($"After {hours} hours it's {hour:00}:{minutes:00}.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                After 0 hours it's 06:00.
                After 9.5 hours it's 15:30.
                After 20 hours it's 02:00.
                After 30.5 hours it's 12:30.
                ```

                The game starts at dawn, 6:00, and counts hours that only ever grow. Repeat turns any count into the time on a clock face: 6 + 20 is 26, which is 2:00 the next night. The whole hours are the clock rounded down, and the minutes are what's left times 60. `{hour:00}` writes two digits (lesson 1.11.9), so 6 is 06.

                **Try this:** add 48f to the passed hours. Two whole days later, it's 06:00 again.
                """),
            new WorkedExample(
                "A lantern on a chain",
                """
                using Sharpen.Engine;

                new GameObject("Lantern").AddComponent<Lantern>();
                Application.Run();

                public class Lantern : MonoBehaviour
                {
                    void Start()
                    {
                        for (int step = 0; step <= 8; step++)
                        {
                            int position = Mathf.RoundToInt(Mathf.PingPong(step, 4f));
                            Debug.Log($"{new string('.', position)}O");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                O
                .O
                ..O
                ...O
                ....O
                ...O
                ..O
                .O
                O
                ```

                The step only ever grows, as time does, and PingPong turns it into a swing: out to 4, and back. Each dot is one place along the swing. In a game, the step would be Time.time times a speed, and the lantern would swing smoothly between frames.

                **Try this:** go up to step 16. The lantern swings out and back twice.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Debug.Log(Mathf.Repeat(30f, 24f));
                """,
                "What does this log?",
                ["6", "24", "30", "-6"],
                0,
                "Repeat takes off whole lengths of 24: 30 hours is 6 o'clock the next day."),
            new PredictQuestion(
                """
                Debug.Log(-1 % 24);
                Debug.Log(Mathf.Repeat(-1f, 24f));
                """,
                "What do these log?",
                ["-1, then 23", "23, then 23", "-1, then -1", "1, then 23"],
                0,
                "% keeps the sign of the number on its left, so -1 % 24 is -1. Repeat always lands from 0 up to the length: 23."),
            new PredictQuestion(
                """
                Debug.Log(Mathf.PingPong(6f, 4f));
                """,
                "What does this log?",
                ["2", "6", "4", "0"],
                0,
                "It climbs to 4, then comes back down 2 more: 2."),
            new PredictQuestion(
                """
                float bar = Mathf.Lerp(0f, 10f, Mathf.InverseLerp(0f, 200f, 50f));
                Debug.Log(bar);
                """,
                "What does this log?",
                ["2.5", "25", "5", "0.25"],
                0,
                "50 is a quarter of the way to 200, and a quarter of the way to 10 is 2.5."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.3.7.e1",
                Tier = ExerciseTier.Core,
                Title = "A night watch",
                Prompt = """
                    This is the world clock from the lesson. Ayla starts her watch at 20:00, not dawn. Change the clock so it logs:

                    ```text
                    After 0 hours it's 20:00.
                    After 9.5 hours it's 05:30.
                    After 20 hours it's 16:00.
                    After 30.5 hours it's 02:30.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("World").AddComponent<WorldClock>();
                    Application.Run();

                    public class WorldClock : MonoBehaviour
                    {
                        void Start()
                        {
                            float dawn = 6f;
                            float[] passed = [0f, 9.5f, 20f, 30.5f];
                            foreach (float hours in passed)
                            {
                                float clock = Mathf.Repeat(dawn + hours, 24f);
                                int hour = Mathf.FloorToInt(clock);
                                int minutes = Mathf.RoundToInt((clock - hour) * 60);
                                Debug.Log($"After {hours} hours it's {hour:00}:{minutes:00}.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "After 0 hours it's 20:00.\nAfter 9.5 hours it's 05:30.\nAfter 20 hours it's 16:00.\nAfter 30.5 hours it's 02:30.",
                MustContain = ["Mathf.Repeat("],
                MustNotContain = ["05:30", "02:30"],
                Hint = "Only the starting time changes. Calling it watch instead of dawn makes the code say what it means.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("World").AddComponent<WorldClock>();
                    Application.Run();

                    public class WorldClock : MonoBehaviour
                    {
                        void Start()
                        {
                            float watch = 20f;
                            float[] passed = [0f, 9.5f, 20f, 30.5f];
                            foreach (float hours in passed)
                            {
                                float clock = Mathf.Repeat(watch + hours, 24f);
                                int hour = Mathf.FloorToInt(clock);
                                int minutes = Mathf.RoundToInt((clock - hour) * 60);
                                Debug.Log($"After {hours} hours it's {hour:00}:{minutes:00}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A torch's brightness",
                Prompt = """
                    Write a program with a game object called `Torch` holding a script `Torch`. A torch burns at full brightness, 1, with 50 or more fuel left, and dimmer below that: its brightness is the fuel over 50, kept from 0 to 1 with `Mathf.Clamp01`. Log it for 80, 50, 20 and 0 fuel, from an int array:

                    ```text
                    Fuel 80: brightness 1
                    Fuel 50: brightness 1
                    Fuel 20: brightness 0.4
                    Fuel 0: brightness 0
                    ```
                    """,
                ExpectedOutput = "Fuel 80: brightness 1\nFuel 50: brightness 1\nFuel 20: brightness 0.4\nFuel 0: brightness 0",
                MustContain = ["Mathf.Clamp01("],
                MustNotContain = ["0.4"],
                Hint = "Divide as floats: fuel / 50f. Clamp01 stops 1.6 at 1.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        void Start()
                        {
                            int[] readings = [80, 50, 20, 0];
                            foreach (int fuel in readings)
                            {
                                float brightness = Mathf.Clamp01(fuel / 50f);
                                Debug.Log($"Fuel {fuel}: brightness {brightness}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.7.e3",
                Tier = ExerciseTier.Core,
                Title = "The ferryman's boat",
                Prompt = """
                    Write a program with a game object called `Ferry` holding a script `Ferry`. The ferry crosses a river 3 places wide and comes back, over and over. For steps 0 to 6, work out its place with `Mathf.PingPong(step, 3f)`, rounded with RoundToInt, and draw it as that many `~` marks followed by `B`:

                    ```text
                    B
                    ~B
                    ~~B
                    ~~~B
                    ~~B
                    ~B
                    B
                    ```
                    """,
                ExpectedOutput = "B\n~B\n~~B\n~~~B\n~~B\n~B\nB",
                MustContain = ["Mathf.PingPong(", "new string('~'"],
                MustNotContain = ["~~~B"],
                Hint = "Like the lantern: a for loop over the steps, the place from PingPong, then new string('~', place) followed by B.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ferry").AddComponent<Ferry>();
                    Application.Run();

                    public class Ferry : MonoBehaviour
                    {
                        void Start()
                        {
                            for (int step = 0; step <= 6; step++)
                            {
                                int place = Mathf.RoundToInt(Mathf.PingPong(step, 3f));
                                Debug.Log($"{new string('~', place)}B");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Wrapping hours in the rules",
                Prompt = """
                    Write a plain program, with no engine. In namespace Emberfall.Rules, a static class `Clock` has `Wrap(int value, int length)`, which wraps any int into 0 up to length with `((value % length) + length) % length`. Print it for the hours 26, -1, 24, 7 and -25:

                    ```text
                    26 wraps to 2
                    -1 wraps to 23
                    24 wraps to 0
                    7 wraps to 7
                    -25 wraps to 23
                    ```
                    """,
                ExpectedOutput = "26 wraps to 2\n-1 wraps to 23\n24 wraps to 0\n7 wraps to 7\n-25 wraps to 23",
                MustContain = ["namespace Emberfall.Rules", "% length"],
                MustNotContain = ["Sharpen.Engine", "Mathf", "wraps to 23"],
                Hint = "The first % can leave a negative remainder; adding length lifts it above 0, and the second % brings anything at or past length back down.",
                Solution = """
                    using Emberfall.Rules;

                    int[] hours = [26, -1, 24, 7, -25];
                    foreach (int hour in hours)
                    {
                        Console.WriteLine($"{hour} wraps to {Clock.Wrap(hour, 24)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Clock
                        {
                            public static int Wrap(int value, int length) => ((value % length) + length) % length;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: health into a bar",
                Prompt = """
                    Without looking back, write a program with a game object called `Ayla` holding a script `HealthBar`. Health runs from 0 to 200; remap it into a bar from 0 to 10, rounded with RoundToInt, for 200, 140, 64, 0 and 250 health, and draw the bar with `#` and `-`:

                    ```text
                    200: [##########]
                    140: [#######---]
                    64: [###-------]
                    0: [----------]
                    250: [##########]
                    ```
                    """,
                ExpectedOutput = "200: [##########]\n140: [#######---]\n64: [###-------]\n0: [----------]\n250: [##########]",
                MustContain = ["Mathf.InverseLerp(0f, 200f", "Mathf.Lerp(0f, 10f"],
                MustNotContain = ["#######---"],
                Hint = "InverseLerp out of 0 to 200, then Lerp into 0 to 10. 250 is past the end, and both clamp.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<HealthBar>();
                    Application.Run();

                    public class HealthBar : MonoBehaviour
                    {
                        void Start()
                        {
                            int[] readings = [200, 140, 64, 0, 250];
                            foreach (int health in readings)
                            {
                                int filled = Mathf.RoundToInt(Mathf.Lerp(0f, 10f, Mathf.InverseLerp(0f, 200f, health)));
                                Debug.Log($"{health}: [{new string('#', filled)}{new string('-', 10 - filled)}]");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Remap, tested",
                Prompt = """
                    Write `Interpolation` in namespace Emberfall.Rules with the lesson 6.3.4 Lerp and InverseLerp, and `Remap(double value, double fromLow, double fromHigh, double toLow, double toHigh)` built from them. Then NUnit tests in `RemapTests`, checking with `Within(0.0001)`:

                    1. `The_middle_maps_to_the_middle`: 100 from 0 to 200 is 5 in 0 to 10.
                    2. `The_ends_map_to_the_ends`: 0 is 0, and 200 is 10.
                    3. `Values_outside_are_clamped`: 250 is 10.
                    4. `A_range_can_run_downhill`: 50 from 0 to 200 is 7.5 in 10 to 0.

                    ```text
                    Passed: RemapTests.The_middle_maps_to_the_middle
                    Passed: RemapTests.The_ends_map_to_the_ends
                    Passed: RemapTests.Values_outside_are_clamped
                    Passed: RemapTests.A_range_can_run_downhill
                    ```
                    """,
                ExpectedOutput = "Passed: RemapTests.The_middle_maps_to_the_middle\nPassed: RemapTests.The_ends_map_to_the_ends\nPassed: RemapTests.Values_outside_are_clamped\nPassed: RemapTests.A_range_can_run_downhill",
                MustContain = ["using NUnit.Framework;", "Interpolation.Remap(", ".Within(0.0001)", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine", "Mathf"],
                Hint = "Remap is one line: Lerp(toLow, toHigh, InverseLerp(fromLow, fromHigh, value)).",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class RemapTests
                    {
                        [Test]
                        public void The_middle_maps_to_the_middle()
                        {
                            Assert.That(Interpolation.Remap(100, 0, 200, 0, 10), Is.EqualTo(5).Within(0.0001));
                        }

                        [Test]
                        public void The_ends_map_to_the_ends()
                        {
                            Assert.That(Interpolation.Remap(0, 0, 200, 0, 10), Is.EqualTo(0).Within(0.0001));
                            Assert.That(Interpolation.Remap(200, 0, 200, 0, 10), Is.EqualTo(10).Within(0.0001));
                        }

                        [Test]
                        public void Values_outside_are_clamped()
                        {
                            Assert.That(Interpolation.Remap(250, 0, 200, 0, 10), Is.EqualTo(10).Within(0.0001));
                        }

                        [Test]
                        public void A_range_can_run_downhill()
                        {
                            Assert.That(Interpolation.Remap(50, 0, 200, 10, 0), Is.EqualTo(7.5).Within(0.0001));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Interpolation
                        {
                            public static double Lerp(double a, double b, double t) => a + (b - a) * Math.Clamp(t, 0.0, 1.0);

                            public static double InverseLerp(double a, double b, double value) =>
                                a == b ? 0.0 : Math.Clamp((value - a) / (b - a), 0.0, 1.0);

                            public static double Remap(double value, double fromLow, double fromHigh, double toLow, double toHigh) =>
                                Lerp(toLow, toHigh, InverseLerp(fromLow, fromHigh, value));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Days of the week, backwards",
                Prompt = """
                    Emberfall's week has seven days, and today is Marketday, index 1. This script names the day a number of days from today, but going back three days makes the index -2, and the Console shows an IndexOutOfRangeException. Wrap the index with `Mathf.Repeat` instead of `%`, cast to int, so it logs:

                    ```text
                    -3 days: Feastday
                    -1 days: Hearthday
                    0 days: Marketday
                    6 days: Hearthday
                    8 days: Mournday
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Calendar").AddComponent<Calendar>();
                    Application.Run();

                    public class Calendar : MonoBehaviour
                    {
                        private readonly string[] _days = ["Hearthday", "Marketday", "Mournday", "Forgeday", "Sowday", "Feastday", "Restday"];

                        void Start()
                        {
                            int today = 1;
                            int[] offsets = [-3, -1, 0, 6, 8];
                            foreach (int offset in offsets)
                            {
                                int index = (today + offset) % _days.Length;
                                Debug.Log($"{offset} days: {_days[index]}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "-3 days: Feastday\n-1 days: Hearthday\n0 days: Marketday\n6 days: Hearthday\n8 days: Mournday",
                MustContain = ["Mathf.Repeat("],
                MustNotContain = ["% _days.Length"],
                Hint = "Mathf.Repeat(today + offset, _days.Length) gives a float from 0 up to 7. Cast it to int for the index.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Calendar").AddComponent<Calendar>();
                    Application.Run();

                    public class Calendar : MonoBehaviour
                    {
                        private readonly string[] _days = ["Hearthday", "Marketday", "Mournday", "Forgeday", "Sowday", "Feastday", "Restday"];

                        void Start()
                        {
                            int today = 1;
                            int[] offsets = [-3, -1, 0, 6, 8];
                            foreach (int offset in offsets)
                            {
                                int index = (int)Mathf.Repeat(today + offset, _days.Length);
                                Debug.Log($"{offset} days: {_days[index]}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Day and night",
                Prompt = """
                    Write a program with a game object called `World` holding a script `DayAndNight`. The game starts at 6:00. For 0, 3, 6, 12, 15, 21 and 27 hours passed:

                    1. Wrap the start plus the hours into a clock from 0 up to 24 with Repeat.
                    2. The light rises from midnight to noon and falls again: `Mathf.PingPong(clock, 12f) / 12f`, from 0 to 1.
                    3. Remap the light into a sky 8 characters wide with Lerp, rounded with RoundToInt, drawn with `#` for light and `-` for dark.
                    4. Log the hours, the clock with two digits, and the sky:

                    ```text
                    Hour 0: 06:00 [####----]
                    Hour 3: 09:00 [######--]
                    Hour 6: 12:00 [########]
                    Hour 12: 18:00 [####----]
                    Hour 15: 21:00 [##------]
                    Hour 21: 03:00 [##------]
                    Hour 27: 09:00 [######--]
                    ```
                    """,
                ExpectedOutput = "Hour 0: 06:00 [####----]\nHour 3: 09:00 [######--]\nHour 6: 12:00 [########]\nHour 12: 18:00 [####----]\nHour 15: 21:00 [##------]\nHour 21: 03:00 [##------]\nHour 27: 09:00 [######--]",
                MustContain = ["Mathf.Repeat(", "Mathf.PingPong(", "Mathf.Lerp("],
                MustNotContain = ["06:00", "########"],
                Hint = "The clock is whole here, so {clock:00} writes it with two digits. The sky is RoundToInt(Mathf.Lerp(0f, 8f, light)).",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("World").AddComponent<DayAndNight>();
                    Application.Run();

                    public class DayAndNight : MonoBehaviour
                    {
                        private const float Dawn = 6f;
                        private const int SkyWidth = 8;

                        void Start()
                        {
                            int[] passed = [0, 3, 6, 12, 15, 21, 27];
                            foreach (int hours in passed)
                            {
                                float clock = Mathf.Repeat(Dawn + hours, 24f);
                                float light = Mathf.PingPong(clock, 12f) / 12f;
                                int lit = Mathf.RoundToInt(Mathf.Lerp(0f, SkyWidth, light));
                                Debug.Log($"Hour {hours}: {clock:00}:00 [{new string('#', lit)}{new string('-', SkyWidth - lit)}]");
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.3.7.pc1",
                Title = "A day that wraps, in Unity",
                Steps = """
                    1. Open Practice and the Game Maths scene. Click Assets/Scripts/Game, make a MonoBehaviour Script called WorldClock, and replace everything in it with the code below. Hours only ever grow; Repeat turns them into a clock, and PingPong into light. A whole day passes in 6 seconds.
                    2. Choose + > Create Empty in the Hierarchy, rename it World Clock, and add the script. Save the scene.
                    3. Press Play, let it run for about 8 seconds, read the Console window, and stop.

                    ```
                    using UnityEngine;

                    public class WorldClock : MonoBehaviour
                    {
                        [SerializeField] private float _hoursPerSecond = 4f;
                        [SerializeField] private float _hours = 6f;

                        private int _shownHour = -1;

                        void Update()
                        {
                            _hours += Time.deltaTime * _hoursPerSecond;
                            float clock = Mathf.Repeat(_hours, 24f);
                            int hour = Mathf.FloorToInt(clock);
                            if (hour == _shownHour)
                            {
                                return;
                            }

                            _shownHour = hour;
                            float light = Mathf.PingPong(clock, 12f) / 12f;
                            int lit = Mathf.RoundToInt(Mathf.Lerp(0f, 8f, light));
                            Debug.Log($"{hour:00}:00 [{new string('#', lit)}{new string('-', 8 - lit)}]");
                        }
                    }
                    ```
                    """,
                Expected = """
                    A line for each new hour, four a second: `06:00 [####----]`, `07:00 [#####---]`, up to `12:00 [########]`, down to `23:00 [#-------]`, then `00:00 [--------]` and on round again into the next day. An hour may now and then be skipped if a frame takes long enough to cover more than one, but the clock never shows 24:00.
                    """,
                Troubleshooting = """
                    - The clock passes 23:00 and shows 24:00, 25:00 and on: the hour comes from `_hours`, not from `clock`. Floor the wrapped clock.
                    - It's stuck on one line: `_hours += ...` is missing, or `_hoursPerSecond` is 0 in the Inspector.
                    - A line every frame for the same hour: `_shownHour = hour;` is missing.
                    """,
            },
            new PcTask
            {
                Id = "6.3.7.pc2",
                Title = "Remap, tested in Unity",
                Steps = """
                    1. Open the Test Runner (Window > General > Test Runner).
                    2. Click Assets/Scripts/Rules, make a MonoBehaviour Script called Interpolation, and replace everything in it with the first file below: exercise 6's rule.
                    3. Click Assets/Scripts/Tests, make a C# Test Script called RemapTests, and replace everything in it with the second file: exercise 6's tests.
                    4. Save both, switch to Unity, and click Run All in the EditMode tab.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public static class Interpolation
                        {
                            public static double Lerp(double a, double b, double t) => a + (b - a) * Math.Clamp(t, 0.0, 1.0);

                            public static double InverseLerp(double a, double b, double value) =>
                                a == b ? 0.0 : Math.Clamp((value - a) / (b - a), 0.0, 1.0);

                            public static double Remap(double value, double fromLow, double fromHigh, double toLow, double toHigh) =>
                                Lerp(toLow, toHigh, InverseLerp(fromLow, fromHigh, value));
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class RemapTests
                    {
                        [Test]
                        public void The_middle_maps_to_the_middle()
                        {
                            Assert.That(Interpolation.Remap(100, 0, 200, 0, 10), Is.EqualTo(5).Within(0.0001));
                        }

                        [Test]
                        public void The_ends_map_to_the_ends()
                        {
                            Assert.That(Interpolation.Remap(0, 0, 200, 0, 10), Is.EqualTo(0).Within(0.0001));
                            Assert.That(Interpolation.Remap(200, 0, 200, 0, 10), Is.EqualTo(10).Within(0.0001));
                        }

                        [Test]
                        public void Values_outside_are_clamped()
                        {
                            Assert.That(Interpolation.Remap(250, 0, 200, 0, 10), Is.EqualTo(10).Within(0.0001));
                        }

                        [Test]
                        public void A_range_can_run_downhill()
                        {
                            Assert.That(Interpolation.Remap(50, 0, 200, 10, 0), Is.EqualTo(7.5).Within(0.0001));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists RemapTests under Emberfall.Tests with four tests, and Run All turns them all green, with the earlier ones.
                    """,
                Troubleshooting = """
                    - `The name 'Math' does not exist in the current context`: Interpolation.cs is missing `using System;`.
                    - RemapTests doesn't appear: it isn't in Assets/Scripts/Tests.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.3.7.d1",
                Prompt = """
                    Ayla's watch starts at 22:00, but after midnight the clock is stuck at 23:00. A clock should go round. Fix it so it logs:

                    ```text
                    After 0 hours it's 22:00.
                    After 3 hours it's 01:00.
                    After 6 hours it's 04:00.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("World").AddComponent<WorldClock>();
                    Application.Run();

                    public class WorldClock : MonoBehaviour
                    {
                        void Start()
                        {
                            int[] passed = [0, 3, 6];
                            foreach (int hours in passed)
                            {
                                float clock = Mathf.Clamp(22f + hours, 0f, 23f);
                                Debug.Log($"After {hours} hours it's {clock:00}:00.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "After 0 hours it's 22:00.\nAfter 3 hours it's 01:00.\nAfter 6 hours it's 04:00.",
                Hint = "Clamp stops at the edge. Which Mathf method goes round, from 0 up to 24?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("World").AddComponent<WorldClock>();
                    Application.Run();

                    public class WorldClock : MonoBehaviour
                    {
                        void Start()
                        {
                            int[] passed = [0, 3, 6];
                            foreach (int hours in passed)
                            {
                                float clock = Mathf.Repeat(22f + hours, 24f);
                                Debug.Log($"After {hours} hours it's {clock:00}:00.");
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.3.7.d2",
                Prompt = """
                    Health runs from 0 to 200, and the bar from 0 to 10, but this remap has the two ranges swapped, and the Console shows an ArgumentOutOfRangeException. Fix it so it logs:

                    ```text
                    160: [########--]
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<HealthBar>();
                    Application.Run();

                    public class HealthBar : MonoBehaviour
                    {
                        void Start()
                        {
                            int health = 160;
                            int filled = Mathf.RoundToInt(Mathf.Lerp(0f, 200f, Mathf.InverseLerp(0f, 10f, health)));
                            Debug.Log($"{health}: [{new string('#', filled)}{new string('-', 10 - filled)}]");
                        }
                    }
                    """,
                ExpectedOutput = "160: [########--]",
                Hint = "InverseLerp takes the range the value comes from; Lerp takes the range it goes to. Which range does health come from?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<HealthBar>();
                    Application.Run();

                    public class HealthBar : MonoBehaviour
                    {
                        void Start()
                        {
                            int health = 160;
                            int filled = Mathf.RoundToInt(Mathf.Lerp(0f, 10f, Mathf.InverseLerp(0f, 200f, health)));
                            Debug.Log($"{health}: [{new string('#', filled)}{new string('-', 10 - filled)}]");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which keeps a clock's hours going round, from 0 up to 24?",
                null,
                ["Mathf.Repeat(hours, 24f)", "Mathf.Clamp(hours, 0f, 24f)", "Mathf.PingPong(hours, 24f)", "Mathf.Clamp01(hours / 24f)"],
                0,
                "Repeat wraps round. Clamp would stop at 24, and PingPong would run the clock backwards after midnight."),
            new QuizQuestion(
                "What does -1 % 24 give in C#?",
                null,
                ["-1", "23", "1", "It stops with an exception"],
                0,
                "% keeps the sign of the number on its left. Repeat, or the double-remainder wrap, gives 23."),
            new QuizQuestion(
                "What is remapping?",
                null,
                ["Turning a value in one range into the matching value in another", "Drawing a new map of the dungeon", "Clamping a value twice", "Wrapping a value round twice"],
                0,
                "InverseLerp finds its place in the first range, and Lerp finds the same place in the second."),
            new QuizQuestion(
                "What does Mathf.PingPong(t, 3f) do as t keeps growing?",
                null,
                ["Climbs from 0 to 3, falls back to 0, and starts again", "Goes from 0 up to 3, then jumps back to 0", "Stops at 3", "Grows by 3 each time"],
                0,
                "Ping-pong goes back and forth. Jumping back to 0 is what Repeat does."),
            new QuizQuestion(
                "What does Mathf.Repeat(24f, 24f) give?",
                null,
                ["0", "24", "1", "12"],
                0,
                "Repeat lands from 0 up to, but not including, the length, so 24 wraps to 0, as midnight is 0:00."),
        ],
        RecapCards =
        [
            new RecapCard("6.3.7.c1", "Clamp, Repeat or PingPong: which does what?", "Clamp stops at the edges, Repeat wraps round from 0 up to the length, and PingPong goes from 0 to the length and back."),
            new RecapCard("6.3.7.c2", "How do you remap a value from one range to another?", "Lerp(toLow, toHigh, InverseLerp(fromLow, fromHigh, value)): its place in the first range, found in the second."),
            new RecapCard("6.3.7.c3", "Why not % for wrapping an hour that can go below 0?", "% keeps the sign: -1 % 24 is -1. Use Mathf.Repeat, or ((value % length) + length) % length in the rules."),
            new RecapCard("6.3.7.c4", "What does Mathf.Clamp01 do?", "Keeps a float from 0 to 1, like Mathf.Clamp(x, 0f, 1f), for fractions such as t or a brightness."),
        ],
    };

    private static LessonContent ProjectTheLevelUpTable() => new()
    {
        LessonId = "6.3.8",
        Concept = """
            **What you'll build:** Emberfall's level-up table. For every level from 1 to 20 it shows the experience needed for the next level, the total it takes to get there, the hero's health and the trainer's fee, every number rounded the way the design wants and every level kept inside the table. The formulas are rules in plain C#, covered by tests; a screen shows the table five levels at a time. On your phone you build it a step at a time. At your PC you put the rules and tests in Emberfall.Rules and Emberfall.Tests, the screen in Emberfall.Game, build the Level Table scene, and commit.

            **A sample run:** the finished table, as step 5 prints it.

            ```text
            Emberfall's level-up table, Vigour 2
            Level  To next  Total  Health  Training
                1      165      0      94         2
                2      180    165     108         6
                3      200    345     122        14
                4      220    545     136        24
                5      240    765     150        38
                6      265   1005     164        54
                7      290   1270     178        74
                8      320   1560     192        96
                9      355   1880     206       122
               10      390   2235     220       150
               11      430   2625     234       182
               12      470   3055     248       216
               13      520   3525     262       254
               14      570   4045     276       294
               15      625   4615     290       338
               16      690   5240     304       384
               17      760   5930     318       434
               18      835   6690     332       486
               19      915   7525     346       542
               20        0   8440     360       600
            ```

            **The formulas:**

            - Experience to the next level: 165 at level 1, growing a tenth a level, rounded to the nearest 5; 0 at level 20, the top.
            - Total experience: every earlier level's needs, added up.
            - Health: 60 + level × 14 + Vigour × 10, Emberfall's straight line.
            - Training: 1.5 gold times the level squared, rounded up, so no lesson is free.
            - Every formula clamps the level from 1 to 20 first.

            **The plan:**

            1. LevelTable, with the top level, clamping and experience to the next level, and its tests.
            2. Total experience and health, with tests.
            3. The trainer's fee, with tests.
            4. A row for each level, lined up under a header, with tests.
            5. The table as a program, printing every level.
            6. The screen: a title, the table five levels at a time, and Earlier and Later buttons that grey out at the ends, driven by a playtest.

            Each step starts from your code for the step before, with the comment `// Emberfall: the level-up table` at the top. Steps 1 to 4 are rules and their tests, with no Unity in them. From step 5 the file is a program, and on your phone a file runs either its tests or its program, so step 5 takes the tests out: keep a copy, because at the PC they go into Emberfall.Tests.
            """,
        UnderTheHood = """
            **Formulas first, with their tests.** Everything the table says comes from four small formulas, settled in steps 1 to 3 before there's a table or a screen. Each test pins down a promise: an exact value where the design gives one, such as 165 XP at level 1; a shape where it gives a rule, such as every level needing more than the last; and the edges, where bugs live: level 1, the top level, and levels outside the table.

            **Round once, clamp first.** Each formula clamps the level before it uses it, and rounds once, at the end, the way this unit showed. Nothing rounded is fed back into another formula, except the total, which adds up numbers that are meant to be whole: the XP a player really has to earn.

            **Then the layout, tested too.** Step 4 makes the rows. A row is text, so its test compares exact text: if a column's padding slips, the test says so before anyone sees a crooked table.

            **Then the humble screen.** Step 6's script only keeps which page is showing, clamped with Mathf.Clamp, and asks the rules for those rows (lesson 5.11.7). There's nothing in it to test in Edit mode: you check it by watching it, which is what the playtest's printout is.

            **Change a number, read the table.** Once it's built, balancing is reading. Try a rate of 1.12, or a base health of 70, and print the table again: every level changes at once, and the tests say whether the promises still hold.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller pair: guild dues and their tests",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class GuildTests
                {
                    [TestCase(1, 10)]
                    [TestCase(2, 40)]
                    [TestCase(3, 90)]
                    public void Dues_are_ten_times_the_rank_squared(int rank, int dues)
                    {
                        Assert.That(Guild.Dues(rank), Is.EqualTo(dues));
                    }

                    [TestCase(0, 1)]
                    [TestCase(7, 3)]
                    public void Ranks_outside_the_guild_are_clamped(int rank, int clamped)
                    {
                        Assert.That(Guild.Dues(rank), Is.EqualTo(Guild.Dues(clamped)));
                    }

                    [Test]
                    public void Each_rank_costs_more_than_the_one_below()
                    {
                        for (int rank = 1; rank < Guild.TopRank; rank++)
                        {
                            Assert.That(Guild.Dues(rank + 1), Is.GreaterThan(Guild.Dues(rank)));
                        }
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Guild
                    {
                        public const int TopRank = 3;

                        public static int Dues(int rank)
                        {
                            int clamped = Math.Clamp(rank, 1, TopRank);
                            return 10 * clamped * clamped;
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: GuildTests.Dues_are_ten_times_the_rank_squared(1, 10)
                Passed: GuildTests.Dues_are_ten_times_the_rank_squared(2, 40)
                Passed: GuildTests.Dues_are_ten_times_the_rank_squared(3, 90)
                Passed: GuildTests.Ranks_outside_the_guild_are_clamped(0, 1)
                Passed: GuildTests.Ranks_outside_the_guild_are_clamped(7, 3)
                Passed: GuildTests.Each_rank_costs_more_than_the_one_below
                ```

                The project's first steps in miniature: a rule that clamps first and grows squared, and tests of exact values, of the clamp at both ends, and of a shape. Each [TestCase] row is a test of its own.

                **Try this:** take the clamp out of Dues, so it uses rank as it comes. The cases for 0 and 7 fail: 0 dues for rank 0, and 490 for rank 7, a rank that doesn't exist.
                """),
            new WorkedExample(
                "A smaller screen: a page at a time",
                """
                using System.Collections;
                using Emberfall.Rules;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                DuesScreen screen = canvas.gameObject.AddComponent<DuesScreen>();
                screen.DuesText = AddChild<TextMeshProUGUI>(canvas.transform, "Dues");
                Transform pages = AddChild<HorizontalLayoutGroup>(canvas.transform, "Pages").transform;
                Button previous = AddButton(pages, "Previous");
                Button next = AddButton(pages, "Next");
                screen.PreviousButton = previous;
                screen.NextButton = next;
                new GameObject("Playtest").AddComponent<Playtest>().Clicks = [next, next];
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                Button AddButton(Transform parent, string label)
                {
                    Button button = AddChild<Button>(parent, label);
                    AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                    return button;
                }

                public class DuesScreen : MonoBehaviour
                {
                    public TextMeshProUGUI? DuesText;
                    public Button? PreviousButton;
                    public Button? NextButton;

                    private int _rank = 1;

                    void Start()
                    {
                        if (DuesText == null || PreviousButton == null || NextButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link the dues text and both buttons.");
                            return;
                        }

                        PreviousButton.onClick.AddListener(() => Turn(-1));
                        NextButton.onClick.AddListener(() => Turn(1));
                        Show();
                    }

                    private void Turn(int ranks)
                    {
                        _rank = Mathf.Clamp(_rank + ranks, 1, Guild.TopRank);
                        Show();
                    }

                    private void Show()
                    {
                        if (DuesText == null || PreviousButton == null || NextButton == null)
                        {
                            return;
                        }

                        DuesText.text = $"Rank {_rank}: {Guild.Dues(_rank)} gold a season";
                        PreviousButton.interactable = _rank > 1;
                        NextButton.interactable = _rank < Guild.TopRank;
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Clicks = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Clicks)
                        {
                            yield return null;
                            button.onClick.Invoke();
                        }
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Guild
                    {
                        public const int TopRank = 3;

                        public static int Dues(int rank)
                        {
                            int clamped = Math.Clamp(rank, 1, TopRank);
                            return 10 * clamped * clamped;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Rank 1: 10 gold a season
                [-] Previous  [1] Next

                Rank 2: 40 gold a season
                [1] Previous  [2] Next

                Rank 3: 90 gold a season
                [1] Previous  [-] Next
                ```

                The project's last step in miniature. The screen keeps one number, the rank showing, clamped with Mathf.Clamp so it can never leave the table, and asks the rule for the dues. Each button is greyed out, `[-]`, when there's nowhere further to go, so Previous starts greyed and Next ends greyed. The playtest clicks Next once a frame, twice.

                **Try this:** add a third Next click. The rank is already at the top, Next does nothing, and nothing on the screen changes, so nothing more is printed.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(LevelTable.ExperienceToNext(25));
                Console.WriteLine(LevelTable.TrainingCost(0));
                """,
                "With every formula clamping the level from 1 to 20 first, what do these print?",
                ["0, then 2", "An exception for each, as the levels don't exist", "1255, then 0", "915, then 0"],
                0,
                "25 is clamped to 20, the top, which needs nothing more. 0 is clamped to 1, whose training costs 1.5, rounded up to 2."),
            new PredictQuestion(
                """
                List<string> rows = LevelTable.Rows(18, 25, 2);
                Console.WriteLine(rows.Count);
                """,
                "What does this print?",
                ["4: the header and levels 18, 19 and 20", "8: the header and levels 18 to 25", "3: levels 18 to 20, with no header", "0, because 25 is past the top"],
                0,
                "Rows clamps both ends, so it stops at 20, and the header always comes first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.3.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: experience to the next level, tested",
                Prompt = """
                    Start the project from an empty file, with `// Emberfall: the level-up table` at the top, then `using NUnit.Framework;` and `using Emberfall.Rules;`. In namespace Emberfall.Rules, write a static class `LevelTable` with:

                    - `public const int MaxLevel = 20;`
                    - `ClampLevel(int level)`: the level kept from 1 to MaxLevel with Math.Clamp.
                    - `ExperienceToNext(int level)`: clamp the level first; at MaxLevel it's 0; otherwise 165 times 1.1 to the power level - 1, rounded to the nearest 5 with `(int)Math.Round(xp / 5) * 5`.

                    Then the fixture `LevelTableTests`:

                    - `Experience_to_next_grows_a_tenth_a_level(int level, int xp)`, with the cases (1, 165), (2, 180), (10, 390) and (19, 915).
                    - `Every_level_needs_more_than_the_one_before`: for every level from 1 while level < MaxLevel - 1, the next level's need is greater, with `Is.GreaterThan`.
                    - `The_top_level_needs_nothing_more`: ExperienceToNext(MaxLevel) is 0.
                    - `Levels_outside_the_table_are_clamped(int level, int clamped)`: ClampLevel, with (0, 1), (-3, 1) and (25, 20).

                    ```text
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(1, 165)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(2, 180)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(10, 390)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(19, 915)
                    Passed: LevelTableTests.Every_level_needs_more_than_the_one_before
                    Passed: LevelTableTests.The_top_level_needs_nothing_more
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(0, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(-3, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(25, 20)
                    ```
                    """,
                ExpectedOutput = """
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(1, 165)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(2, 180)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(10, 390)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(19, 915)
                    Passed: LevelTableTests.Every_level_needs_more_than_the_one_before
                    Passed: LevelTableTests.The_top_level_needs_nothing_more
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(0, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(-3, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(25, 20)
                    """,
                MustContain = ["// Emberfall: the level-up table", "namespace Emberfall.Rules", "public static class LevelTable", "Math.Clamp(", "Math.Pow(1.1", "[TestCase(25, 20)]", "Is.GreaterThan("],
                MustNotContain = ["Sharpen.Engine", "Mathf"],
                Hint = "ExperienceToNext clamps, returns 0 at the top, then works out the double and rounds it to a multiple of 5. Each [TestCase] row is one level and what it must give.",
                Solution = """
                    // Emberfall: the level-up table
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LevelTableTests
                    {
                        [TestCase(1, 165)]
                        [TestCase(2, 180)]
                        [TestCase(10, 390)]
                        [TestCase(19, 915)]
                        public void Experience_to_next_grows_a_tenth_a_level(int level, int xp)
                        {
                            Assert.That(LevelTable.ExperienceToNext(level), Is.EqualTo(xp));
                        }

                        [Test]
                        public void Every_level_needs_more_than_the_one_before()
                        {
                            for (int level = 1; level < LevelTable.MaxLevel - 1; level++)
                            {
                                Assert.That(LevelTable.ExperienceToNext(level + 1), Is.GreaterThan(LevelTable.ExperienceToNext(level)));
                            }
                        }

                        [Test]
                        public void The_top_level_needs_nothing_more()
                        {
                            Assert.That(LevelTable.ExperienceToNext(LevelTable.MaxLevel), Is.EqualTo(0));
                        }

                        [TestCase(0, 1)]
                        [TestCase(-3, 1)]
                        [TestCase(25, 20)]
                        public void Levels_outside_the_table_are_clamped(int level, int clamped)
                        {
                            Assert.That(LevelTable.ClampLevel(level), Is.EqualTo(clamped));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: total experience and health, tested",
                Prompt = """
                    Add to LevelTable:

                    - `public const int BaseHealth = 60;`
                    - `TotalExperience(int level)`: the XP it takes to reach a level, every earlier level's ExperienceToNext added up, from level 1 up to, but not including, the clamped level.
                    - `Health(int level, int vigour)`: BaseHealth + the clamped level × 14 + vigour × 10.

                    Add these tests after the others:

                    - `Total_experience_adds_up_every_level_before(int level, int total)`, with (1, 0), (2, 165), (4, 545) and (20, 8440).
                    - `Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(int level, int vigour, int health)`, with (1, 2, 94), (5, 5, 180) and (20, 2, 360).
                    - `Health_past_the_top_is_clamped`: Health(25, 2) equals Health(20, 2).

                    ```text
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(1, 165)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(2, 180)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(10, 390)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(19, 915)
                    Passed: LevelTableTests.Every_level_needs_more_than_the_one_before
                    Passed: LevelTableTests.The_top_level_needs_nothing_more
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(0, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(-3, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(25, 20)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(1, 0)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(2, 165)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(4, 545)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(20, 8440)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(1, 2, 94)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(5, 5, 180)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(20, 2, 360)
                    Passed: LevelTableTests.Health_past_the_top_is_clamped
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the level-up table
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LevelTableTests
                    {
                        [TestCase(1, 165)]
                        [TestCase(2, 180)]
                        [TestCase(10, 390)]
                        [TestCase(19, 915)]
                        public void Experience_to_next_grows_a_tenth_a_level(int level, int xp)
                        {
                            Assert.That(LevelTable.ExperienceToNext(level), Is.EqualTo(xp));
                        }

                        [Test]
                        public void Every_level_needs_more_than_the_one_before()
                        {
                            for (int level = 1; level < LevelTable.MaxLevel - 1; level++)
                            {
                                Assert.That(LevelTable.ExperienceToNext(level + 1), Is.GreaterThan(LevelTable.ExperienceToNext(level)));
                            }
                        }

                        [Test]
                        public void The_top_level_needs_nothing_more()
                        {
                            Assert.That(LevelTable.ExperienceToNext(LevelTable.MaxLevel), Is.EqualTo(0));
                        }

                        [TestCase(0, 1)]
                        [TestCase(-3, 1)]
                        [TestCase(25, 20)]
                        public void Levels_outside_the_table_are_clamped(int level, int clamped)
                        {
                            Assert.That(LevelTable.ClampLevel(level), Is.EqualTo(clamped));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(1, 165)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(2, 180)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(10, 390)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(19, 915)
                    Passed: LevelTableTests.Every_level_needs_more_than_the_one_before
                    Passed: LevelTableTests.The_top_level_needs_nothing_more
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(0, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(-3, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(25, 20)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(1, 0)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(2, 165)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(4, 545)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(20, 8440)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(1, 2, 94)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(5, 5, 180)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(20, 2, 360)
                    Passed: LevelTableTests.Health_past_the_top_is_clamped
                    """,
                MustContain = ["public static int TotalExperience(int level)", "public static int Health(int level, int vigour)", "[TestCase(20, 8440)]", "Health_past_the_top_is_clamped"],
                MustNotContain = ["Sharpen.Engine", "Mathf"],
                Hint = "TotalExperience is a running total: a for loop from 1 while earlier < ClampLevel(level), adding ExperienceToNext(earlier). Level 1 adds nothing, so its total is 0.",
                Solution = """
                    // Emberfall: the level-up table
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LevelTableTests
                    {
                        [TestCase(1, 165)]
                        [TestCase(2, 180)]
                        [TestCase(10, 390)]
                        [TestCase(19, 915)]
                        public void Experience_to_next_grows_a_tenth_a_level(int level, int xp)
                        {
                            Assert.That(LevelTable.ExperienceToNext(level), Is.EqualTo(xp));
                        }

                        [Test]
                        public void Every_level_needs_more_than_the_one_before()
                        {
                            for (int level = 1; level < LevelTable.MaxLevel - 1; level++)
                            {
                                Assert.That(LevelTable.ExperienceToNext(level + 1), Is.GreaterThan(LevelTable.ExperienceToNext(level)));
                            }
                        }

                        [Test]
                        public void The_top_level_needs_nothing_more()
                        {
                            Assert.That(LevelTable.ExperienceToNext(LevelTable.MaxLevel), Is.EqualTo(0));
                        }

                        [TestCase(0, 1)]
                        [TestCase(-3, 1)]
                        [TestCase(25, 20)]
                        public void Levels_outside_the_table_are_clamped(int level, int clamped)
                        {
                            Assert.That(LevelTable.ClampLevel(level), Is.EqualTo(clamped));
                        }

                        [TestCase(1, 0)]
                        [TestCase(2, 165)]
                        [TestCase(4, 545)]
                        [TestCase(20, 8440)]
                        public void Total_experience_adds_up_every_level_before(int level, int total)
                        {
                            Assert.That(LevelTable.TotalExperience(level), Is.EqualTo(total));
                        }

                        [TestCase(1, 2, 94)]
                        [TestCase(5, 5, 180)]
                        [TestCase(20, 2, 360)]
                        public void Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(int level, int vigour, int health)
                        {
                            Assert.That(LevelTable.Health(level, vigour), Is.EqualTo(health));
                        }

                        [Test]
                        public void Health_past_the_top_is_clamped()
                        {
                            Assert.That(LevelTable.Health(25, 2), Is.EqualTo(LevelTable.Health(20, 2)));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;
                            public const int BaseHealth = 60;

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }

                            public static int TotalExperience(int level)
                            {
                                int total = 0;
                                for (int earlier = 1; earlier < ClampLevel(level); earlier++)
                                {
                                    total += ExperienceToNext(earlier);
                                }

                                return total;
                            }

                            public static int Health(int level, int vigour) => BaseHealth + ClampLevel(level) * 14 + vigour * 10;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the trainer's fee, tested",
                Prompt = """
                    Add `TrainingCost(int level)` to LevelTable: clamp the level, then 1.5 times the level squared, rounded up with Math.Ceiling, so no lesson is free. Add these tests after the others:

                    - `Training_costs_one_and_a_half_times_the_level_squared_rounded_up(int level, int cost)`, with (1, 2), (3, 14), (10, 150) and (20, 600).
                    - `Training_past_the_top_costs_the_same_as_the_top`: TrainingCost(99) equals TrainingCost(20).

                    ```text
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(1, 165)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(2, 180)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(10, 390)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(19, 915)
                    Passed: LevelTableTests.Every_level_needs_more_than_the_one_before
                    Passed: LevelTableTests.The_top_level_needs_nothing_more
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(0, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(-3, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(25, 20)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(1, 0)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(2, 165)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(4, 545)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(20, 8440)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(1, 2, 94)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(5, 5, 180)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(20, 2, 360)
                    Passed: LevelTableTests.Health_past_the_top_is_clamped
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(1, 2)
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(3, 14)
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(10, 150)
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(20, 600)
                    Passed: LevelTableTests.Training_past_the_top_costs_the_same_as_the_top
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the level-up table
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LevelTableTests
                    {
                        [TestCase(1, 165)]
                        [TestCase(2, 180)]
                        [TestCase(10, 390)]
                        [TestCase(19, 915)]
                        public void Experience_to_next_grows_a_tenth_a_level(int level, int xp)
                        {
                            Assert.That(LevelTable.ExperienceToNext(level), Is.EqualTo(xp));
                        }

                        [Test]
                        public void Every_level_needs_more_than_the_one_before()
                        {
                            for (int level = 1; level < LevelTable.MaxLevel - 1; level++)
                            {
                                Assert.That(LevelTable.ExperienceToNext(level + 1), Is.GreaterThan(LevelTable.ExperienceToNext(level)));
                            }
                        }

                        [Test]
                        public void The_top_level_needs_nothing_more()
                        {
                            Assert.That(LevelTable.ExperienceToNext(LevelTable.MaxLevel), Is.EqualTo(0));
                        }

                        [TestCase(0, 1)]
                        [TestCase(-3, 1)]
                        [TestCase(25, 20)]
                        public void Levels_outside_the_table_are_clamped(int level, int clamped)
                        {
                            Assert.That(LevelTable.ClampLevel(level), Is.EqualTo(clamped));
                        }

                        [TestCase(1, 0)]
                        [TestCase(2, 165)]
                        [TestCase(4, 545)]
                        [TestCase(20, 8440)]
                        public void Total_experience_adds_up_every_level_before(int level, int total)
                        {
                            Assert.That(LevelTable.TotalExperience(level), Is.EqualTo(total));
                        }

                        [TestCase(1, 2, 94)]
                        [TestCase(5, 5, 180)]
                        [TestCase(20, 2, 360)]
                        public void Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(int level, int vigour, int health)
                        {
                            Assert.That(LevelTable.Health(level, vigour), Is.EqualTo(health));
                        }

                        [Test]
                        public void Health_past_the_top_is_clamped()
                        {
                            Assert.That(LevelTable.Health(25, 2), Is.EqualTo(LevelTable.Health(20, 2)));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;
                            public const int BaseHealth = 60;

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }

                            public static int TotalExperience(int level)
                            {
                                int total = 0;
                                for (int earlier = 1; earlier < ClampLevel(level); earlier++)
                                {
                                    total += ExperienceToNext(earlier);
                                }

                                return total;
                            }

                            public static int Health(int level, int vigour) => BaseHealth + ClampLevel(level) * 14 + vigour * 10;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(1, 165)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(2, 180)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(10, 390)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(19, 915)
                    Passed: LevelTableTests.Every_level_needs_more_than_the_one_before
                    Passed: LevelTableTests.The_top_level_needs_nothing_more
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(0, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(-3, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(25, 20)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(1, 0)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(2, 165)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(4, 545)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(20, 8440)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(1, 2, 94)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(5, 5, 180)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(20, 2, 360)
                    Passed: LevelTableTests.Health_past_the_top_is_clamped
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(1, 2)
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(3, 14)
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(10, 150)
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(20, 600)
                    Passed: LevelTableTests.Training_past_the_top_costs_the_same_as_the_top
                    """,
                MustContain = ["public static int TrainingCost(int level)", "Math.Ceiling(", "[TestCase(3, 14)]"],
                MustNotContain = ["Sharpen.Engine", "Mathf"],
                Hint = "1.5 * clamped * clamped is a double; Ceiling rounds it up, and the cast makes it an int. Level 3 is 13.5, so 14.",
                Solution = """
                    // Emberfall: the level-up table
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LevelTableTests
                    {
                        [TestCase(1, 165)]
                        [TestCase(2, 180)]
                        [TestCase(10, 390)]
                        [TestCase(19, 915)]
                        public void Experience_to_next_grows_a_tenth_a_level(int level, int xp)
                        {
                            Assert.That(LevelTable.ExperienceToNext(level), Is.EqualTo(xp));
                        }

                        [Test]
                        public void Every_level_needs_more_than_the_one_before()
                        {
                            for (int level = 1; level < LevelTable.MaxLevel - 1; level++)
                            {
                                Assert.That(LevelTable.ExperienceToNext(level + 1), Is.GreaterThan(LevelTable.ExperienceToNext(level)));
                            }
                        }

                        [Test]
                        public void The_top_level_needs_nothing_more()
                        {
                            Assert.That(LevelTable.ExperienceToNext(LevelTable.MaxLevel), Is.EqualTo(0));
                        }

                        [TestCase(0, 1)]
                        [TestCase(-3, 1)]
                        [TestCase(25, 20)]
                        public void Levels_outside_the_table_are_clamped(int level, int clamped)
                        {
                            Assert.That(LevelTable.ClampLevel(level), Is.EqualTo(clamped));
                        }

                        [TestCase(1, 0)]
                        [TestCase(2, 165)]
                        [TestCase(4, 545)]
                        [TestCase(20, 8440)]
                        public void Total_experience_adds_up_every_level_before(int level, int total)
                        {
                            Assert.That(LevelTable.TotalExperience(level), Is.EqualTo(total));
                        }

                        [TestCase(1, 2, 94)]
                        [TestCase(5, 5, 180)]
                        [TestCase(20, 2, 360)]
                        public void Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(int level, int vigour, int health)
                        {
                            Assert.That(LevelTable.Health(level, vigour), Is.EqualTo(health));
                        }

                        [Test]
                        public void Health_past_the_top_is_clamped()
                        {
                            Assert.That(LevelTable.Health(25, 2), Is.EqualTo(LevelTable.Health(20, 2)));
                        }

                        [TestCase(1, 2)]
                        [TestCase(3, 14)]
                        [TestCase(10, 150)]
                        [TestCase(20, 600)]
                        public void Training_costs_one_and_a_half_times_the_level_squared_rounded_up(int level, int cost)
                        {
                            Assert.That(LevelTable.TrainingCost(level), Is.EqualTo(cost));
                        }

                        [Test]
                        public void Training_past_the_top_costs_the_same_as_the_top()
                        {
                            Assert.That(LevelTable.TrainingCost(99), Is.EqualTo(LevelTable.TrainingCost(20)));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;
                            public const int BaseHealth = 60;

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }

                            public static int TotalExperience(int level)
                            {
                                int total = 0;
                                for (int earlier = 1; earlier < ClampLevel(level); earlier++)
                                {
                                    total += ExperienceToNext(earlier);
                                }

                                return total;
                            }

                            public static int Health(int level, int vigour) => BaseHealth + ClampLevel(level) * 14 + vigour * 10;

                            public static int TrainingCost(int level)
                            {
                                int clamped = ClampLevel(level);
                                return (int)Math.Ceiling(1.5 * clamped * clamped);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.8.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: rows that line up, tested",
                Prompt = """
                    Add to LevelTable:

                    - `public const string Header = "Level  To next  Total  Health  Training";`
                    - `Row(int level, int vigour)`: clamp the level, then the level padded to 5, the experience to next padded to 7, the total to 5, the health to 6 and the training cost to 8, two spaces between each, so every number sits under the end of its heading.
                    - `Rows(int first, int last, int vigour)`: a `List<string>` with the Header first, then a row for each level from the clamped first to the clamped last. In the rules, C# 9, write it `new List<string> { Header }`.

                    Add these tests after the others:

                    - `A_row_lines_up_under_the_header`: Row(1, 2) is exactly `"    1      165      0      94         2"`.
                    - `Rows_start_with_the_header_and_cover_the_levels_asked_for`: Rows(6, 10, 2) has 6 lines, the first is the Header, and the second is Row(6, 2).
                    - `Rows_stop_at_the_top_level`: Rows(18, 25, 2) has 4 lines.

                    ```text
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(1, 165)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(2, 180)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(10, 390)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(19, 915)
                    Passed: LevelTableTests.Every_level_needs_more_than_the_one_before
                    Passed: LevelTableTests.The_top_level_needs_nothing_more
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(0, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(-3, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(25, 20)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(1, 0)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(2, 165)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(4, 545)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(20, 8440)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(1, 2, 94)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(5, 5, 180)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(20, 2, 360)
                    Passed: LevelTableTests.Health_past_the_top_is_clamped
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(1, 2)
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(3, 14)
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(10, 150)
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(20, 600)
                    Passed: LevelTableTests.Training_past_the_top_costs_the_same_as_the_top
                    Passed: LevelTableTests.A_row_lines_up_under_the_header
                    Passed: LevelTableTests.Rows_start_with_the_header_and_cover_the_levels_asked_for
                    Passed: LevelTableTests.Rows_stop_at_the_top_level
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the level-up table
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LevelTableTests
                    {
                        [TestCase(1, 165)]
                        [TestCase(2, 180)]
                        [TestCase(10, 390)]
                        [TestCase(19, 915)]
                        public void Experience_to_next_grows_a_tenth_a_level(int level, int xp)
                        {
                            Assert.That(LevelTable.ExperienceToNext(level), Is.EqualTo(xp));
                        }

                        [Test]
                        public void Every_level_needs_more_than_the_one_before()
                        {
                            for (int level = 1; level < LevelTable.MaxLevel - 1; level++)
                            {
                                Assert.That(LevelTable.ExperienceToNext(level + 1), Is.GreaterThan(LevelTable.ExperienceToNext(level)));
                            }
                        }

                        [Test]
                        public void The_top_level_needs_nothing_more()
                        {
                            Assert.That(LevelTable.ExperienceToNext(LevelTable.MaxLevel), Is.EqualTo(0));
                        }

                        [TestCase(0, 1)]
                        [TestCase(-3, 1)]
                        [TestCase(25, 20)]
                        public void Levels_outside_the_table_are_clamped(int level, int clamped)
                        {
                            Assert.That(LevelTable.ClampLevel(level), Is.EqualTo(clamped));
                        }

                        [TestCase(1, 0)]
                        [TestCase(2, 165)]
                        [TestCase(4, 545)]
                        [TestCase(20, 8440)]
                        public void Total_experience_adds_up_every_level_before(int level, int total)
                        {
                            Assert.That(LevelTable.TotalExperience(level), Is.EqualTo(total));
                        }

                        [TestCase(1, 2, 94)]
                        [TestCase(5, 5, 180)]
                        [TestCase(20, 2, 360)]
                        public void Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(int level, int vigour, int health)
                        {
                            Assert.That(LevelTable.Health(level, vigour), Is.EqualTo(health));
                        }

                        [Test]
                        public void Health_past_the_top_is_clamped()
                        {
                            Assert.That(LevelTable.Health(25, 2), Is.EqualTo(LevelTable.Health(20, 2)));
                        }

                        [TestCase(1, 2)]
                        [TestCase(3, 14)]
                        [TestCase(10, 150)]
                        [TestCase(20, 600)]
                        public void Training_costs_one_and_a_half_times_the_level_squared_rounded_up(int level, int cost)
                        {
                            Assert.That(LevelTable.TrainingCost(level), Is.EqualTo(cost));
                        }

                        [Test]
                        public void Training_past_the_top_costs_the_same_as_the_top()
                        {
                            Assert.That(LevelTable.TrainingCost(99), Is.EqualTo(LevelTable.TrainingCost(20)));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;
                            public const int BaseHealth = 60;

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }

                            public static int TotalExperience(int level)
                            {
                                int total = 0;
                                for (int earlier = 1; earlier < ClampLevel(level); earlier++)
                                {
                                    total += ExperienceToNext(earlier);
                                }

                                return total;
                            }

                            public static int Health(int level, int vigour) => BaseHealth + ClampLevel(level) * 14 + vigour * 10;

                            public static int TrainingCost(int level)
                            {
                                int clamped = ClampLevel(level);
                                return (int)Math.Ceiling(1.5 * clamped * clamped);
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(1, 165)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(2, 180)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(10, 390)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(19, 915)
                    Passed: LevelTableTests.Every_level_needs_more_than_the_one_before
                    Passed: LevelTableTests.The_top_level_needs_nothing_more
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(0, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(-3, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(25, 20)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(1, 0)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(2, 165)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(4, 545)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(20, 8440)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(1, 2, 94)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(5, 5, 180)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(20, 2, 360)
                    Passed: LevelTableTests.Health_past_the_top_is_clamped
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(1, 2)
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(3, 14)
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(10, 150)
                    Passed: LevelTableTests.Training_costs_one_and_a_half_times_the_level_squared_rounded_up(20, 600)
                    Passed: LevelTableTests.Training_past_the_top_costs_the_same_as_the_top
                    Passed: LevelTableTests.A_row_lines_up_under_the_header
                    Passed: LevelTableTests.Rows_start_with_the_header_and_cover_the_levels_asked_for
                    Passed: LevelTableTests.Rows_stop_at_the_top_level
                    """,
                MustContain = ["public const string Header", "public static string Row(int level, int vigour)", "public static List<string> Rows(int first, int last, int vigour)", "new List<string> { Header }", "Rows_stop_at_the_top_level"],
                MustNotContain = ["Sharpen.Engine", "Mathf"],
                Hint = "Row is one interpolated string: {clamped,5}, two spaces, {ExperienceToNext(clamped),7}, and so on. Rows loops from ClampLevel(first) to ClampLevel(last), adding Row(level, vigour).",
                Solution = """
                    // Emberfall: the level-up table
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LevelTableTests
                    {
                        [TestCase(1, 165)]
                        [TestCase(2, 180)]
                        [TestCase(10, 390)]
                        [TestCase(19, 915)]
                        public void Experience_to_next_grows_a_tenth_a_level(int level, int xp)
                        {
                            Assert.That(LevelTable.ExperienceToNext(level), Is.EqualTo(xp));
                        }

                        [Test]
                        public void Every_level_needs_more_than_the_one_before()
                        {
                            for (int level = 1; level < LevelTable.MaxLevel - 1; level++)
                            {
                                Assert.That(LevelTable.ExperienceToNext(level + 1), Is.GreaterThan(LevelTable.ExperienceToNext(level)));
                            }
                        }

                        [Test]
                        public void The_top_level_needs_nothing_more()
                        {
                            Assert.That(LevelTable.ExperienceToNext(LevelTable.MaxLevel), Is.EqualTo(0));
                        }

                        [TestCase(0, 1)]
                        [TestCase(-3, 1)]
                        [TestCase(25, 20)]
                        public void Levels_outside_the_table_are_clamped(int level, int clamped)
                        {
                            Assert.That(LevelTable.ClampLevel(level), Is.EqualTo(clamped));
                        }

                        [TestCase(1, 0)]
                        [TestCase(2, 165)]
                        [TestCase(4, 545)]
                        [TestCase(20, 8440)]
                        public void Total_experience_adds_up_every_level_before(int level, int total)
                        {
                            Assert.That(LevelTable.TotalExperience(level), Is.EqualTo(total));
                        }

                        [TestCase(1, 2, 94)]
                        [TestCase(5, 5, 180)]
                        [TestCase(20, 2, 360)]
                        public void Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(int level, int vigour, int health)
                        {
                            Assert.That(LevelTable.Health(level, vigour), Is.EqualTo(health));
                        }

                        [Test]
                        public void Health_past_the_top_is_clamped()
                        {
                            Assert.That(LevelTable.Health(25, 2), Is.EqualTo(LevelTable.Health(20, 2)));
                        }

                        [TestCase(1, 2)]
                        [TestCase(3, 14)]
                        [TestCase(10, 150)]
                        [TestCase(20, 600)]
                        public void Training_costs_one_and_a_half_times_the_level_squared_rounded_up(int level, int cost)
                        {
                            Assert.That(LevelTable.TrainingCost(level), Is.EqualTo(cost));
                        }

                        [Test]
                        public void Training_past_the_top_costs_the_same_as_the_top()
                        {
                            Assert.That(LevelTable.TrainingCost(99), Is.EqualTo(LevelTable.TrainingCost(20)));
                        }

                        [Test]
                        public void A_row_lines_up_under_the_header()
                        {
                            Assert.That(LevelTable.Row(1, 2), Is.EqualTo("    1      165      0      94         2"));
                        }

                        [Test]
                        public void Rows_start_with_the_header_and_cover_the_levels_asked_for()
                        {
                            List<string> rows = LevelTable.Rows(6, 10, 2);

                            Assert.That(rows.Count, Is.EqualTo(6));
                            Assert.That(rows[0], Is.EqualTo(LevelTable.Header));
                            Assert.That(rows[1], Is.EqualTo(LevelTable.Row(6, 2)));
                        }

                        [Test]
                        public void Rows_stop_at_the_top_level()
                        {
                            Assert.That(LevelTable.Rows(18, 25, 2).Count, Is.EqualTo(4));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;
                            public const int BaseHealth = 60;
                            public const string Header = "Level  To next  Total  Health  Training";

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }

                            public static int TotalExperience(int level)
                            {
                                int total = 0;
                                for (int earlier = 1; earlier < ClampLevel(level); earlier++)
                                {
                                    total += ExperienceToNext(earlier);
                                }

                                return total;
                            }

                            public static int Health(int level, int vigour) => BaseHealth + ClampLevel(level) * 14 + vigour * 10;

                            public static int TrainingCost(int level)
                            {
                                int clamped = ClampLevel(level);
                                return (int)Math.Ceiling(1.5 * clamped * clamped);
                            }

                            public static string Row(int level, int vigour)
                            {
                                int clamped = ClampLevel(level);
                                return $"{clamped,5}  {ExperienceToNext(clamped),7}  {TotalExperience(clamped),5}  {Health(clamped, vigour),6}  {TrainingCost(clamped),8}";
                            }

                            public static List<string> Rows(int first, int last, int vigour)
                            {
                                List<string> rows = new List<string> { Header };
                                for (int level = ClampLevel(first); level <= ClampLevel(last); level++)
                                {
                                    rows.Add(Row(level, vigour));
                                }

                                return rows;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the table as a program",
                Prompt = """
                    Turn the file into a program: take out the test fixture and `using NUnit.Framework;`, keeping a copy of the tests for the PC. Keep the comment and the rules. At the top, print a title line, then every row of the table from level 1 to MaxLevel with a Vigour of 2:

                    ```text
                    Emberfall's level-up table, Vigour 2
                    Level  To next  Total  Health  Training
                        1      165      0      94         2
                        2      180    165     108         6
                        3      200    345     122        14
                        4      220    545     136        24
                        5      240    765     150        38
                        6      265   1005     164        54
                        7      290   1270     178        74
                        8      320   1560     192        96
                        9      355   1880     206       122
                       10      390   2235     220       150
                       11      430   2625     234       182
                       12      470   3055     248       216
                       13      520   3525     262       254
                       14      570   4045     276       294
                       15      625   4615     290       338
                       16      690   5240     304       384
                       17      760   5930     318       434
                       18      835   6690     332       486
                       19      915   7525     346       542
                       20        0   8440     360       600
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the level-up table
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LevelTableTests
                    {
                        [TestCase(1, 165)]
                        [TestCase(2, 180)]
                        [TestCase(10, 390)]
                        [TestCase(19, 915)]
                        public void Experience_to_next_grows_a_tenth_a_level(int level, int xp)
                        {
                            Assert.That(LevelTable.ExperienceToNext(level), Is.EqualTo(xp));
                        }

                        [Test]
                        public void Every_level_needs_more_than_the_one_before()
                        {
                            for (int level = 1; level < LevelTable.MaxLevel - 1; level++)
                            {
                                Assert.That(LevelTable.ExperienceToNext(level + 1), Is.GreaterThan(LevelTable.ExperienceToNext(level)));
                            }
                        }

                        [Test]
                        public void The_top_level_needs_nothing_more()
                        {
                            Assert.That(LevelTable.ExperienceToNext(LevelTable.MaxLevel), Is.EqualTo(0));
                        }

                        [TestCase(0, 1)]
                        [TestCase(-3, 1)]
                        [TestCase(25, 20)]
                        public void Levels_outside_the_table_are_clamped(int level, int clamped)
                        {
                            Assert.That(LevelTable.ClampLevel(level), Is.EqualTo(clamped));
                        }

                        [TestCase(1, 0)]
                        [TestCase(2, 165)]
                        [TestCase(4, 545)]
                        [TestCase(20, 8440)]
                        public void Total_experience_adds_up_every_level_before(int level, int total)
                        {
                            Assert.That(LevelTable.TotalExperience(level), Is.EqualTo(total));
                        }

                        [TestCase(1, 2, 94)]
                        [TestCase(5, 5, 180)]
                        [TestCase(20, 2, 360)]
                        public void Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(int level, int vigour, int health)
                        {
                            Assert.That(LevelTable.Health(level, vigour), Is.EqualTo(health));
                        }

                        [Test]
                        public void Health_past_the_top_is_clamped()
                        {
                            Assert.That(LevelTable.Health(25, 2), Is.EqualTo(LevelTable.Health(20, 2)));
                        }

                        [TestCase(1, 2)]
                        [TestCase(3, 14)]
                        [TestCase(10, 150)]
                        [TestCase(20, 600)]
                        public void Training_costs_one_and_a_half_times_the_level_squared_rounded_up(int level, int cost)
                        {
                            Assert.That(LevelTable.TrainingCost(level), Is.EqualTo(cost));
                        }

                        [Test]
                        public void Training_past_the_top_costs_the_same_as_the_top()
                        {
                            Assert.That(LevelTable.TrainingCost(99), Is.EqualTo(LevelTable.TrainingCost(20)));
                        }

                        [Test]
                        public void A_row_lines_up_under_the_header()
                        {
                            Assert.That(LevelTable.Row(1, 2), Is.EqualTo("    1      165      0      94         2"));
                        }

                        [Test]
                        public void Rows_start_with_the_header_and_cover_the_levels_asked_for()
                        {
                            List<string> rows = LevelTable.Rows(6, 10, 2);

                            Assert.That(rows.Count, Is.EqualTo(6));
                            Assert.That(rows[0], Is.EqualTo(LevelTable.Header));
                            Assert.That(rows[1], Is.EqualTo(LevelTable.Row(6, 2)));
                        }

                        [Test]
                        public void Rows_stop_at_the_top_level()
                        {
                            Assert.That(LevelTable.Rows(18, 25, 2).Count, Is.EqualTo(4));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;
                            public const int BaseHealth = 60;
                            public const string Header = "Level  To next  Total  Health  Training";

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }

                            public static int TotalExperience(int level)
                            {
                                int total = 0;
                                for (int earlier = 1; earlier < ClampLevel(level); earlier++)
                                {
                                    total += ExperienceToNext(earlier);
                                }

                                return total;
                            }

                            public static int Health(int level, int vigour) => BaseHealth + ClampLevel(level) * 14 + vigour * 10;

                            public static int TrainingCost(int level)
                            {
                                int clamped = ClampLevel(level);
                                return (int)Math.Ceiling(1.5 * clamped * clamped);
                            }

                            public static string Row(int level, int vigour)
                            {
                                int clamped = ClampLevel(level);
                                return $"{clamped,5}  {ExperienceToNext(clamped),7}  {TotalExperience(clamped),5}  {Health(clamped, vigour),6}  {TrainingCost(clamped),8}";
                            }

                            public static List<string> Rows(int first, int last, int vigour)
                            {
                                List<string> rows = new List<string> { Header };
                                for (int level = ClampLevel(first); level <= ClampLevel(last); level++)
                                {
                                    rows.Add(Row(level, vigour));
                                }

                                return rows;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Emberfall's level-up table, Vigour 2
                    Level  To next  Total  Health  Training
                        1      165      0      94         2
                        2      180    165     108         6
                        3      200    345     122        14
                        4      220    545     136        24
                        5      240    765     150        38
                        6      265   1005     164        54
                        7      290   1270     178        74
                        8      320   1560     192        96
                        9      355   1880     206       122
                       10      390   2235     220       150
                       11      430   2625     234       182
                       12      470   3055     248       216
                       13      520   3525     262       254
                       14      570   4045     276       294
                       15      625   4615     290       338
                       16      690   5240     304       384
                       17      760   5930     318       434
                       18      835   6690     332       486
                       19      915   7525     346       542
                       20        0   8440     360       600
                    """,
                MustContain = ["// Emberfall: the level-up table", "LevelTable.Rows(1, LevelTable.MaxLevel, 2)"],
                MustNotContain = ["[Test", "using NUnit.Framework;", "Sharpen.Engine", "8440"],
                Hint = "A foreach over LevelTable.Rows(1, LevelTable.MaxLevel, 2), with Console.WriteLine for each row, after the title.",
                Solution = """
                    // Emberfall: the level-up table
                    using Emberfall.Rules;

                    Console.WriteLine("Emberfall's level-up table, Vigour 2");
                    foreach (string row in LevelTable.Rows(1, LevelTable.MaxLevel, 2))
                    {
                        Console.WriteLine(row);
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;
                            public const int BaseHealth = 60;
                            public const string Header = "Level  To next  Total  Health  Training";

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }

                            public static int TotalExperience(int level)
                            {
                                int total = 0;
                                for (int earlier = 1; earlier < ClampLevel(level); earlier++)
                                {
                                    total += ExperienceToNext(earlier);
                                }

                                return total;
                            }

                            public static int Health(int level, int vigour) => BaseHealth + ClampLevel(level) * 14 + vigour * 10;

                            public static int TrainingCost(int level)
                            {
                                int clamped = ClampLevel(level);
                                return (int)Math.Ceiling(1.5 * clamped * clamped);
                            }

                            public static string Row(int level, int vigour)
                            {
                                int clamped = ClampLevel(level);
                                return $"{clamped,5}  {ExperienceToNext(clamped),7}  {TotalExperience(clamped),5}  {Health(clamped, vigour),6}  {TrainingCost(clamped),8}";
                            }

                            public static List<string> Rows(int first, int last, int vigour)
                            {
                                List<string> rows = new List<string> { Header };
                                for (int level = ClampLevel(first); level <= ClampLevel(last); level++)
                                {
                                    rows.Add(Row(level, vigour));
                                }

                                return rows;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.3.8.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Step 6: the screen",
                Prompt = """
                    Make it a Sharpen Engine program with a screen, built in code as the Editor would: a Canvas holding a `LevelTableScreen` script, a `Title` text, a `Table` text, and a `Pages` object with a HorizontalLayoutGroup holding an `Earlier` and a `Later` button. Use the AddChild and AddButton helpers from lesson 5.9.

                    LevelTableScreen has a public `Vigour` of 2, the four links as public fields, and the page showing, from 0. Its Start checks the links, sets the title, and wires the buttons to turn a page back or on. Turning clamps the page with `Mathf.Clamp` from 0 to the last page, which is `(LevelTable.MaxLevel - 1) / 5`, then shows it: the table text is LevelTable.Rows for that page's five levels, joined with "\n", and each button is interactable only when there's a page that way.

                    A `Playtest` script clicks Later three times and then Earlier, once a frame:

                    ```text
                    Level-up table. Vigour 2.
                    Level  To next  Total  Health  Training
                        1      165      0      94         2
                        2      180    165     108         6
                        3      200    345     122        14
                        4      220    545     136        24
                        5      240    765     150        38
                    [-] Earlier  [1] Later

                    Level-up table. Vigour 2.
                    Level  To next  Total  Health  Training
                        6      265   1005     164        54
                        7      290   1270     178        74
                        8      320   1560     192        96
                        9      355   1880     206       122
                       10      390   2235     220       150
                    [1] Earlier  [2] Later

                    Level-up table. Vigour 2.
                    Level  To next  Total  Health  Training
                       11      430   2625     234       182
                       12      470   3055     248       216
                       13      520   3525     262       254
                       14      570   4045     276       294
                       15      625   4615     290       338
                    [1] Earlier  [2] Later

                    Level-up table. Vigour 2.
                    Level  To next  Total  Health  Training
                       16      690   5240     304       384
                       17      760   5930     318       434
                       18      835   6690     332       486
                       19      915   7525     346       542
                       20        0   8440     360       600
                    [1] Earlier  [-] Later

                    Level-up table. Vigour 2.
                    Level  To next  Total  Health  Training
                       11      430   2625     234       182
                       12      470   3055     248       216
                       13      520   3525     262       254
                       14      570   4045     276       294
                       15      625   4615     290       338
                    [1] Earlier  [2] Later
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the level-up table
                    using Emberfall.Rules;

                    Console.WriteLine("Emberfall's level-up table, Vigour 2");
                    foreach (string row in LevelTable.Rows(1, LevelTable.MaxLevel, 2))
                    {
                        Console.WriteLine(row);
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;
                            public const int BaseHealth = 60;
                            public const string Header = "Level  To next  Total  Health  Training";

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }

                            public static int TotalExperience(int level)
                            {
                                int total = 0;
                                for (int earlier = 1; earlier < ClampLevel(level); earlier++)
                                {
                                    total += ExperienceToNext(earlier);
                                }

                                return total;
                            }

                            public static int Health(int level, int vigour) => BaseHealth + ClampLevel(level) * 14 + vigour * 10;

                            public static int TrainingCost(int level)
                            {
                                int clamped = ClampLevel(level);
                                return (int)Math.Ceiling(1.5 * clamped * clamped);
                            }

                            public static string Row(int level, int vigour)
                            {
                                int clamped = ClampLevel(level);
                                return $"{clamped,5}  {ExperienceToNext(clamped),7}  {TotalExperience(clamped),5}  {Health(clamped, vigour),6}  {TrainingCost(clamped),8}";
                            }

                            public static List<string> Rows(int first, int last, int vigour)
                            {
                                List<string> rows = new List<string> { Header };
                                for (int level = ClampLevel(first); level <= ClampLevel(last); level++)
                                {
                                    rows.Add(Row(level, vigour));
                                }

                                return rows;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Level-up table. Vigour 2.
                    Level  To next  Total  Health  Training
                        1      165      0      94         2
                        2      180    165     108         6
                        3      200    345     122        14
                        4      220    545     136        24
                        5      240    765     150        38
                    [-] Earlier  [1] Later

                    Level-up table. Vigour 2.
                    Level  To next  Total  Health  Training
                        6      265   1005     164        54
                        7      290   1270     178        74
                        8      320   1560     192        96
                        9      355   1880     206       122
                       10      390   2235     220       150
                    [1] Earlier  [2] Later

                    Level-up table. Vigour 2.
                    Level  To next  Total  Health  Training
                       11      430   2625     234       182
                       12      470   3055     248       216
                       13      520   3525     262       254
                       14      570   4045     276       294
                       15      625   4615     290       338
                    [1] Earlier  [2] Later

                    Level-up table. Vigour 2.
                    Level  To next  Total  Health  Training
                       16      690   5240     304       384
                       17      760   5930     318       434
                       18      835   6690     332       486
                       19      915   7525     346       542
                       20        0   8440     360       600
                    [1] Earlier  [-] Later

                    Level-up table. Vigour 2.
                    Level  To next  Total  Health  Training
                       11      430   2625     234       182
                       12      470   3055     248       216
                       13      520   3525     262       254
                       14      570   4045     276       294
                       15      625   4615     290       338
                    [1] Earlier  [2] Later
                    """,
                MustContain = ["using Sharpen.Engine;", "public class LevelTableScreen : MonoBehaviour", "Mathf.Clamp(", ".interactable =", "string.Join(\"\\n\"", "HorizontalLayoutGroup"],
                MustNotContain = ["Console.WriteLine"],
                Hint = "Turn(int pages) is two lines: clamp _page + pages, then Show. Show works out the first level, _page * 5 + 1, asks for Rows(first, first + 4, Vigour), and sets interactable to _page > 0 and _page < LastPage.",
                Solution = """
                    // Emberfall: the level-up table
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    LevelTableScreen screen = canvas.gameObject.AddComponent<LevelTableScreen>();
                    screen.TitleText = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    screen.TableText = AddChild<TextMeshProUGUI>(canvas.transform, "Table");
                    Transform pages = AddChild<HorizontalLayoutGroup>(canvas.transform, "Pages").transform;
                    Button earlier = AddButton(pages, "Earlier");
                    Button later = AddButton(pages, "Later");
                    screen.EarlierButton = earlier;
                    screen.LaterButton = later;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [later, later, later, earlier];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class LevelTableScreen : MonoBehaviour
                    {
                        private const int LevelsPerPage = 5;
                        private const int LastPage = (LevelTable.MaxLevel - 1) / LevelsPerPage;

                        public int Vigour = 2;
                        public TextMeshProUGUI? TitleText;
                        public TextMeshProUGUI? TableText;
                        public Button? EarlierButton;
                        public Button? LaterButton;

                        private int _page;

                        void Start()
                        {
                            if (TitleText == null || TableText == null || EarlierButton == null || LaterButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the title, the table and both buttons.");
                                return;
                            }

                            TitleText.text = $"Level-up table. Vigour {Vigour}.";
                            EarlierButton.onClick.AddListener(() => Turn(-1));
                            LaterButton.onClick.AddListener(() => Turn(1));
                            Show();
                        }

                        private void Turn(int pages)
                        {
                            _page = Mathf.Clamp(_page + pages, 0, LastPage);
                            Show();
                        }

                        private void Show()
                        {
                            if (TableText == null || EarlierButton == null || LaterButton == null)
                            {
                                return;
                            }

                            int first = _page * LevelsPerPage + 1;
                            TableText.text = string.Join("\n", LevelTable.Rows(first, first + LevelsPerPage - 1, Vigour));
                            EarlierButton.interactable = _page > 0;
                            LaterButton.interactable = _page < LastPage;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;
                            public const int BaseHealth = 60;
                            public const string Header = "Level  To next  Total  Health  Training";

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }

                            public static int TotalExperience(int level)
                            {
                                int total = 0;
                                for (int earlier = 1; earlier < ClampLevel(level); earlier++)
                                {
                                    total += ExperienceToNext(earlier);
                                }

                                return total;
                            }

                            public static int Health(int level, int vigour) => BaseHealth + ClampLevel(level) * 14 + vigour * 10;

                            public static int TrainingCost(int level)
                            {
                                int clamped = ClampLevel(level);
                                return (int)Math.Ceiling(1.5 * clamped * clamped);
                            }

                            public static string Row(int level, int vigour)
                            {
                                int clamped = ClampLevel(level);
                                return $"{clamped,5}  {ExperienceToNext(clamped),7}  {TotalExperience(clamped),5}  {Health(clamped, vigour),6}  {TrainingCost(clamped),8}";
                            }

                            public static List<string> Rows(int first, int last, int vigour)
                            {
                                List<string> rows = new List<string> { Header };
                                for (int level = ClampLevel(first); level <= ClampLevel(last); level++)
                                {
                                    rows.Add(Row(level, vigour));
                                }

                                return rows;
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.3.8.pc1",
                Title = "The table's rules and tests",
                Steps = """
                    1. Open Emberfall from Unity Hub, and the Test Runner with Window > General > Test Runner.
                    2. Click Assets/Scripts/Rules. Make a MonoBehaviour Script called LevelTable and replace everything in it with the first file below: your step 4's rules, as Unity has them, with the usings Unity needs.
                    3. Click Assets/Scripts/Tests. Choose Assets > Create > Testing > C# Test Script, name it LevelTableTests, and replace everything in it with the second file: your step 4's tests.
                    4. Save both, switch to Unity, and click Run All in the EditMode tab.

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;
                            public const int BaseHealth = 60;
                            public const string Header = "Level  To next  Total  Health  Training";

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }

                            public static int TotalExperience(int level)
                            {
                                int total = 0;
                                for (int earlier = 1; earlier < ClampLevel(level); earlier++)
                                {
                                    total += ExperienceToNext(earlier);
                                }

                                return total;
                            }

                            public static int Health(int level, int vigour) => BaseHealth + ClampLevel(level) * 14 + vigour * 10;

                            public static int TrainingCost(int level)
                            {
                                int clamped = ClampLevel(level);
                                return (int)Math.Ceiling(1.5 * clamped * clamped);
                            }

                            public static string Row(int level, int vigour)
                            {
                                int clamped = ClampLevel(level);
                                return $"{clamped,5}  {ExperienceToNext(clamped),7}  {TotalExperience(clamped),5}  {Health(clamped, vigour),6}  {TrainingCost(clamped),8}";
                            }

                            public static List<string> Rows(int first, int last, int vigour)
                            {
                                List<string> rows = new List<string> { Header };
                                for (int level = ClampLevel(first); level <= ClampLevel(last); level++)
                                {
                                    rows.Add(Row(level, vigour));
                                }

                                return rows;
                            }
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class LevelTableTests
                    {
                        [TestCase(1, 165)]
                        [TestCase(2, 180)]
                        [TestCase(10, 390)]
                        [TestCase(19, 915)]
                        public void Experience_to_next_grows_a_tenth_a_level(int level, int xp)
                        {
                            Assert.That(LevelTable.ExperienceToNext(level), Is.EqualTo(xp));
                        }

                        [Test]
                        public void Every_level_needs_more_than_the_one_before()
                        {
                            for (int level = 1; level < LevelTable.MaxLevel - 1; level++)
                            {
                                Assert.That(LevelTable.ExperienceToNext(level + 1), Is.GreaterThan(LevelTable.ExperienceToNext(level)));
                            }
                        }

                        [Test]
                        public void The_top_level_needs_nothing_more()
                        {
                            Assert.That(LevelTable.ExperienceToNext(LevelTable.MaxLevel), Is.EqualTo(0));
                        }

                        [TestCase(0, 1)]
                        [TestCase(-3, 1)]
                        [TestCase(25, 20)]
                        public void Levels_outside_the_table_are_clamped(int level, int clamped)
                        {
                            Assert.That(LevelTable.ClampLevel(level), Is.EqualTo(clamped));
                        }

                        [TestCase(1, 0)]
                        [TestCase(2, 165)]
                        [TestCase(4, 545)]
                        [TestCase(20, 8440)]
                        public void Total_experience_adds_up_every_level_before(int level, int total)
                        {
                            Assert.That(LevelTable.TotalExperience(level), Is.EqualTo(total));
                        }

                        [TestCase(1, 2, 94)]
                        [TestCase(5, 5, 180)]
                        [TestCase(20, 2, 360)]
                        public void Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(int level, int vigour, int health)
                        {
                            Assert.That(LevelTable.Health(level, vigour), Is.EqualTo(health));
                        }

                        [Test]
                        public void Health_past_the_top_is_clamped()
                        {
                            Assert.That(LevelTable.Health(25, 2), Is.EqualTo(LevelTable.Health(20, 2)));
                        }

                        [TestCase(1, 2)]
                        [TestCase(3, 14)]
                        [TestCase(10, 150)]
                        [TestCase(20, 600)]
                        public void Training_costs_one_and_a_half_times_the_level_squared_rounded_up(int level, int cost)
                        {
                            Assert.That(LevelTable.TrainingCost(level), Is.EqualTo(cost));
                        }

                        [Test]
                        public void Training_past_the_top_costs_the_same_as_the_top()
                        {
                            Assert.That(LevelTable.TrainingCost(99), Is.EqualTo(LevelTable.TrainingCost(20)));
                        }

                        [Test]
                        public void A_row_lines_up_under_the_header()
                        {
                            Assert.That(LevelTable.Row(1, 2), Is.EqualTo("    1      165      0      94         2"));
                        }

                        [Test]
                        public void Rows_start_with_the_header_and_cover_the_levels_asked_for()
                        {
                            List<string> rows = LevelTable.Rows(6, 10, 2);

                            Assert.That(rows.Count, Is.EqualTo(6));
                            Assert.That(rows[0], Is.EqualTo(LevelTable.Header));
                            Assert.That(rows[1], Is.EqualTo(LevelTable.Row(6, 2)));
                        }

                        [Test]
                        public void Rows_stop_at_the_top_level()
                        {
                            Assert.That(LevelTable.Rows(18, 25, 2).Count, Is.EqualTo(4));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists LevelTableTests under Emberfall.Tests, twenty-five tests in all, counting each [TestCase] row, and Run All turns every one green, with Emberfall's tests from earlier units.
                    """,
                Troubleshooting = """
                    - Red errors about MonoBehaviour in LevelTable.cs: Unity's template is still in it. Replace everything in the file.
                    - `The type or namespace name 'List<>' could not be found`: a file is missing `using System.Collections.Generic;`.
                    - `The name 'Math' does not exist in the current context` in LevelTable.cs: it's missing `using System;`.
                    - A_row_lines_up_under_the_header fails with `Expected: "    1      165      0      94         2"`: a padding width in Row has slipped. They're 5, 7, 5, 6 and 8, with two spaces between.
                    """,
            },
            new PcTask
            {
                Id = "6.3.8.pc2",
                Title = "The table's screen script",
                Steps = """
                    1. Click Assets/Scripts/Game. Make a MonoBehaviour Script called LevelTableScreen and replace everything in it with the code below: your step 6's screen, as Unity has it, with private serialized fields. Its links are checked once, in Start, and the buttons are only wired once they're all there, so Show can't run without them.
                    2. Save, switch to Unity, and check the Console window has no red errors.

                    ```
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class LevelTableScreen : MonoBehaviour
                    {
                        private const int LevelsPerPage = 5;
                        private const int LastPage = (LevelTable.MaxLevel - 1) / LevelsPerPage;

                        [SerializeField] private int _vigour = 2;
                        [SerializeField] private TextMeshProUGUI _titleText;
                        [SerializeField] private TextMeshProUGUI _tableText;
                        [SerializeField] private Button _earlierButton;
                        [SerializeField] private Button _laterButton;

                        private int _page;

                        void Start()
                        {
                            if (_titleText == null || _tableText == null || _earlierButton == null || _laterButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the title, the table and both buttons.");
                                return;
                            }

                            _titleText.text = $"Level-up table. Vigour {_vigour}.";
                            _earlierButton.onClick.AddListener(() => Turn(-1));
                            _laterButton.onClick.AddListener(() => Turn(1));
                            Show();
                        }

                        private void Turn(int pages)
                        {
                            _page = Mathf.Clamp(_page + pages, 0, LastPage);
                            Show();
                        }

                        private void Show()
                        {
                            int first = _page * LevelsPerPage + 1;
                            _tableText.text = string.Join("\n", LevelTable.Rows(first, first + LevelsPerPage - 1, _vigour));
                            _earlierButton.interactable = _page > 0;
                            _laterButton.interactable = _page < LastPage;
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets/Scripts/Game holds LevelTableScreen beside Emberfall's other scripts, such as DiceTowerScreen, and the Console window has no red errors: Emberfall.Game already lists Emberfall.Rules, Unity.TextMeshPro and UnityEngine.UI.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'LevelTable' could not be found`: the first task's LevelTable.cs is missing from Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - `The type or namespace name 'TextMeshProUGUI' could not be found`: the file is missing `using TMPro;`.
                    - `The type or namespace name 'Button' could not be found`: it's missing `using UnityEngine.UI;`.
                    """,
            },
            new PcTask
            {
                Id = "6.3.8.pc3",
                Title = "The Level Table scene",
                Steps = """
                    1. In Assets/Scenes, make a new scene called Level Table, and open it.
                    2. Choose GameObject > UI (Canvas) > Text - TextMeshPro. Rename it Title, and give it a Width of 800 and a Pos Y of 220.
                    3. Click Canvas and choose GameObject > UI (Canvas) > Text - TextMeshPro again. Rename it Table, give it a Width of 800, a Height of 300, a Pos Y of 20 and a Font Size of 24.
                    4. Right-click Canvas and choose Create Empty. Rename it Pages, set its Width to 400, Height to 60 and Pos Y to -180, then Add Component > Layout > Horizontal Layout Group, with Spacing 20. Right-click Pages and add two buttons with UI (Canvas) > Button - TextMeshPro, renamed and labelled Earlier and Later.
                    5. Click Canvas, add LevelTableScreen, and drag Title, Table, Earlier and Later onto its boxes. Save the scene.
                    6. Make sure Clear on Play is on. Press Play. Click Later three times, then Earlier once. Stop. Then set Vigour to 5 in the Inspector, outside Play mode, and play again.
                    """,
                Expected = """
                    The screen opens with `Level-up table. Vigour 2.`, the header and levels 1 to 5, with Earlier greyed out. Each Later shows the next five levels; on levels 16 to 20, Later greys out, and level 20 shows 0 to next and 8440 in all. Earlier goes back to levels 11 to 15. With Vigour 5, every health is 30 higher, and nothing else changes. TextMeshPro's font isn't monospaced, so the columns may not line up exactly; lesson 6.7.4 shows how to make them.
                    """,
                Troubleshooting = """
                    - `Level Table Screen is missing a link`: a box in the Inspector is empty. Drag the right object onto it.
                    - Clicks do nothing at all: the scene has no EventSystem. Choose GameObject > UI (Canvas) > Event System, and replace the input module if offered, as in lesson 5.9.3.
                    - The table's lines run off the bottom: Table needs more Height, or a smaller Font Size.
                    - The buttons stack instead of sitting side by side: the Horizontal Layout Group is on the wrong object. It belongs on Pages.
                    """,
            },
            new PcTask
            {
                Id = "6.3.8.pc4",
                Title = "Every test, then commit and push",
                Steps = """
                    1. In the Test Runner, click Run All in the EditMode tab, then in the PlayMode tab. Every tick must be green.
                    2. Close Unity. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    3. Type the commands below, one at a time. Read the second git status before you commit.

                    ```text
                    git status
                    git add Assets
                    git status
                    git commit -m "Add the level-up table: tested growth curves, rounded and clamped, on a paged screen"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    Both tabs are all green. The first git status lists, among anything else Unity changed, LevelTable.cs in Assets/Scripts/Rules, LevelTableTests.cs in Assets/Scripts/Tests, LevelTableScreen.cs in Assets/Scripts/Game, and Assets/Scenes/Level Table.unity, each with its .meta file, as untracked. The second lists them under Changes to be committed. git push ends with `main -> main`, and git log --oneline shows the new commit at the top. Emberfall has its level-up table, with its formulas tested.
                    """,
                Troubleshooting = """
                    - A test fails in step 1: don't commit. Read the failure, fix the rule or the test, whichever is wrong, and run everything again.
                    - A .cs or .unity file is listed without its .meta file: Unity hadn't finished saving. Open Emberfall, choose File > Save Project, close it, and add again.
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.3.8.d1",
                Prompt = """
                    Step 2's report has three failures:

                    ```text
                    Failed: LevelTableTests.Total_experience_adds_up_every_level_before(1, 0)
                    Failed: LevelTableTests.Total_experience_adds_up_every_level_before(2, 165)
                    Failed: LevelTableTests.Total_experience_adds_up_every_level_before(4, 545)
                    ```

                    Level 1's total came out as 165, not 0: the total counts the level's own need too. The case for 20 still passes, because the top level needs nothing, which is why tests check more than one level. Fix TotalExperience, not the tests, so every test passes:

                    ```text
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(1, 165)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(2, 180)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(10, 390)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(19, 915)
                    Passed: LevelTableTests.Every_level_needs_more_than_the_one_before
                    Passed: LevelTableTests.The_top_level_needs_nothing_more
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(0, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(-3, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(25, 20)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(1, 0)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(2, 165)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(4, 545)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(20, 8440)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(1, 2, 94)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(5, 5, 180)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(20, 2, 360)
                    Passed: LevelTableTests.Health_past_the_top_is_clamped
                    ```
                    """,
                BrokenCode = """
                    // Emberfall: the level-up table
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LevelTableTests
                    {
                        [TestCase(1, 165)]
                        [TestCase(2, 180)]
                        [TestCase(10, 390)]
                        [TestCase(19, 915)]
                        public void Experience_to_next_grows_a_tenth_a_level(int level, int xp)
                        {
                            Assert.That(LevelTable.ExperienceToNext(level), Is.EqualTo(xp));
                        }

                        [Test]
                        public void Every_level_needs_more_than_the_one_before()
                        {
                            for (int level = 1; level < LevelTable.MaxLevel - 1; level++)
                            {
                                Assert.That(LevelTable.ExperienceToNext(level + 1), Is.GreaterThan(LevelTable.ExperienceToNext(level)));
                            }
                        }

                        [Test]
                        public void The_top_level_needs_nothing_more()
                        {
                            Assert.That(LevelTable.ExperienceToNext(LevelTable.MaxLevel), Is.EqualTo(0));
                        }

                        [TestCase(0, 1)]
                        [TestCase(-3, 1)]
                        [TestCase(25, 20)]
                        public void Levels_outside_the_table_are_clamped(int level, int clamped)
                        {
                            Assert.That(LevelTable.ClampLevel(level), Is.EqualTo(clamped));
                        }

                        [TestCase(1, 0)]
                        [TestCase(2, 165)]
                        [TestCase(4, 545)]
                        [TestCase(20, 8440)]
                        public void Total_experience_adds_up_every_level_before(int level, int total)
                        {
                            Assert.That(LevelTable.TotalExperience(level), Is.EqualTo(total));
                        }

                        [TestCase(1, 2, 94)]
                        [TestCase(5, 5, 180)]
                        [TestCase(20, 2, 360)]
                        public void Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(int level, int vigour, int health)
                        {
                            Assert.That(LevelTable.Health(level, vigour), Is.EqualTo(health));
                        }

                        [Test]
                        public void Health_past_the_top_is_clamped()
                        {
                            Assert.That(LevelTable.Health(25, 2), Is.EqualTo(LevelTable.Health(20, 2)));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;
                            public const int BaseHealth = 60;

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }

                            public static int TotalExperience(int level)
                            {
                                int total = 0;
                                for (int earlier = 1; earlier <= ClampLevel(level); earlier++)
                                {
                                    total += ExperienceToNext(earlier);
                                }

                                return total;
                            }

                            public static int Health(int level, int vigour) => BaseHealth + ClampLevel(level) * 14 + vigour * 10;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(1, 165)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(2, 180)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(10, 390)
                    Passed: LevelTableTests.Experience_to_next_grows_a_tenth_a_level(19, 915)
                    Passed: LevelTableTests.Every_level_needs_more_than_the_one_before
                    Passed: LevelTableTests.The_top_level_needs_nothing_more
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(0, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(-3, 1)
                    Passed: LevelTableTests.Levels_outside_the_table_are_clamped(25, 20)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(1, 0)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(2, 165)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(4, 545)
                    Passed: LevelTableTests.Total_experience_adds_up_every_level_before(20, 8440)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(1, 2, 94)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(5, 5, 180)
                    Passed: LevelTableTests.Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(20, 2, 360)
                    Passed: LevelTableTests.Health_past_the_top_is_clamped
                    """,
                Hint = "The total to reach a level is every level before it. Does the loop stop before the level, or at it?",
                Solution = """
                    // Emberfall: the level-up table
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LevelTableTests
                    {
                        [TestCase(1, 165)]
                        [TestCase(2, 180)]
                        [TestCase(10, 390)]
                        [TestCase(19, 915)]
                        public void Experience_to_next_grows_a_tenth_a_level(int level, int xp)
                        {
                            Assert.That(LevelTable.ExperienceToNext(level), Is.EqualTo(xp));
                        }

                        [Test]
                        public void Every_level_needs_more_than_the_one_before()
                        {
                            for (int level = 1; level < LevelTable.MaxLevel - 1; level++)
                            {
                                Assert.That(LevelTable.ExperienceToNext(level + 1), Is.GreaterThan(LevelTable.ExperienceToNext(level)));
                            }
                        }

                        [Test]
                        public void The_top_level_needs_nothing_more()
                        {
                            Assert.That(LevelTable.ExperienceToNext(LevelTable.MaxLevel), Is.EqualTo(0));
                        }

                        [TestCase(0, 1)]
                        [TestCase(-3, 1)]
                        [TestCase(25, 20)]
                        public void Levels_outside_the_table_are_clamped(int level, int clamped)
                        {
                            Assert.That(LevelTable.ClampLevel(level), Is.EqualTo(clamped));
                        }

                        [TestCase(1, 0)]
                        [TestCase(2, 165)]
                        [TestCase(4, 545)]
                        [TestCase(20, 8440)]
                        public void Total_experience_adds_up_every_level_before(int level, int total)
                        {
                            Assert.That(LevelTable.TotalExperience(level), Is.EqualTo(total));
                        }

                        [TestCase(1, 2, 94)]
                        [TestCase(5, 5, 180)]
                        [TestCase(20, 2, 360)]
                        public void Health_is_60_plus_14_a_level_plus_10_a_point_of_vigour(int level, int vigour, int health)
                        {
                            Assert.That(LevelTable.Health(level, vigour), Is.EqualTo(health));
                        }

                        [Test]
                        public void Health_past_the_top_is_clamped()
                        {
                            Assert.That(LevelTable.Health(25, 2), Is.EqualTo(LevelTable.Health(20, 2)));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class LevelTable
                        {
                            public const int MaxLevel = 20;
                            public const int BaseHealth = 60;

                            public static int ClampLevel(int level) => Math.Clamp(level, 1, MaxLevel);

                            public static int ExperienceToNext(int level)
                            {
                                int clamped = ClampLevel(level);
                                if (clamped == MaxLevel)
                                {
                                    return 0;
                                }

                                double xp = 165 * Math.Pow(1.1, clamped - 1);
                                return (int)Math.Round(xp / 5) * 5;
                            }

                            public static int TotalExperience(int level)
                            {
                                int total = 0;
                                for (int earlier = 1; earlier < ClampLevel(level); earlier++)
                                {
                                    total += ExperienceToNext(earlier);
                                }

                                return total;
                            }

                            public static int Health(int level, int vigour) => BaseHealth + ClampLevel(level) * 14 + vigour * 10;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does each formula clamp the level before using it?",
                null,
                ["So a level outside 1 to 20, such as 0 or 25, gets a sensible answer instead of a made-up one", "To round the answer", "Because Math.Pow can't take big numbers", "So the tests run faster"],
                0,
                "Without the clamp, level 25 would ask for experience nobody can earn. Clamping makes every caller safe, and the tests prove it."),
            new QuizQuestion(
                "What does (int)Math.Round(xp / 5) * 5 do to 181.5?",
                null,
                ["Rounds it to the nearest 5: 180", "Rounds it up to 185", "Rounds it to the nearest whole number: 182", "Divides it by 5: 36"],
                0,
                "181.5 / 5 is 36.3, which rounds to 36, and 36 × 5 is 180: a tidy number a designer can read."),
            new QuizQuestion(
                "Why are the formulas in Emberfall.Rules, not in LevelTableScreen?",
                null,
                ["So they can be tested in Edit mode, with no screen, and used anywhere in the game", "Because scripts can't use Math", "Because Unity can't show numbers", "So the screen runs faster"],
                0,
                "The screen is humble: it keeps a page number and shows what the rules give it. The rules hold every number, and the tests check them."),
            new QuizQuestion(
                "The screen is on the last page. What stops Later going further?",
                null,
                ["Turn clamps the page to the last page, and Later is made not interactable there", "Nothing: it shows an empty page", "The rules throw an exception", "Application.Quit"],
                0,
                "Two guards: the button greys out, and even if it were clicked, Mathf.Clamp keeps the page inside the table."),
            new QuizQuestion(
                "Why do the tests come out of the file at step 5?",
                null,
                ["On your phone a file runs either its tests or its program, and from step 5 it's a program", "Because the tests stop passing", "Because programs can't use rules that have tests", "Because the screen replaces them"],
                0,
                "The tests aren't thrown away: at the PC they go into Emberfall.Tests, where they run beside the game."),
        ],
        RecapCards =
        [
            new RecapCard("6.3.8.c1", "What does Emberfall's level-up table show for each level?", "Experience to the next level, the total to reach it, health and the training fee, from tested formulas, rounded and clamped."),
            new RecapCard("6.3.8.c2", "How does the table round its experience?", "165 × 1.1 to the power level - 1, rounded to the nearest 5 with (int)Math.Round(xp / 5) * 5, and 0 at the top level."),
            new RecapCard("6.3.8.c3", "How does the screen page through the table?", "It keeps a page number, clamped with Mathf.Clamp from 0 to the last page, asks the rules for that page's rows, and greys out a button with nowhere to go."),
        ],
    };
}
