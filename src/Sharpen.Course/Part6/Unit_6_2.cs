namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 6.2, Randomness and probability: chance in Emberfall's rules, for someone who has finished Parts 1 to 5 and unit
/// 6.1. Unity's Random (Range with ints, whose top is left out; Range with floats and value, whose top is included;
/// InitState) and .NET's System.Random (Next, NextDouble, new System.Random(seed)), with CS0104 for Random in a Unity
/// script that also says using System, put right with UnityEngine.Random or using Random = UnityEngine.Random, which
/// Sharpen adds to every Sharpen Engine program; random seeds for bug reports and replays, Unity's started once, in a
/// GameSeed's Awake; a generator for each system (GameDice's Combat, Loot and Weather, their seeds handed out in a fixed
/// order by one seeds generator), and real dice, RandomDice, implementing lesson 2.19.5's IDice beside a C# 9
/// LoadedDice, as units 4.3 to 4.5 promised; dice notation, read by DiceRoll; probability, independent events and "at
/// least once"; expected value and DiceRoll.Average; weighted random choice with WeightedTable; the Fisher-Yates shuffle,
/// and why swapping with any index is biased, counted exactly; distributions and bell curves, drawn as text histograms by
/// Distribution; and testing random code with loaded dice, fixed seeds, and rates within a tolerance, in NUnit. It ends
/// with the dice tower: notation read, rolled from one seed, spread as a histogram, tested, and on a screen, built in
/// Emberfall and committed.
///
/// System.Random is always written in full: in a Sharpen Engine program the global alias makes Random the engine's
/// everywhere, inside namespace Emberfall.Rules too, and in Unity the full name means .NET's whatever the usings say.
/// Every program starts its generators from a fixed seed. Checked numbers are .NET's seeded System.Random's, and Sharpen
/// Engine's Random is a System.Random made by InitState, so its numbers are .NET's too; Unity's own Random uses Xorshift
/// 128, so PC tasks say what to look for, not which numbers appear. No checked output rounds a value that sits on a tie,
/// and counts are printed by walking arrays or fixed lists, never in a Dictionary's order. Tests never pin a seed's exact
/// numbers, only that two generators from one seed agree; rate tests use a fixed seed and a tolerance several times
/// chance's wobble. Rules live in namespace Emberfall.Rules, in C# 9 against .NET Standard 2.1, so without Random.Shared
/// or Random.Shuffle, nullable annotations, collection expressions, records or primary constructors (LoadedDice takes
/// params int[]); rules-only programs print with Console.WriteLine. Lessons practise at the PC in Practice's Randomness
/// scene and its Rules, Game and Tests folders; the project does the real work in Emberfall. Unity code in PC tasks keeps
/// to C# 9 and writes the usings Unity needs. Bad-luck protection is left to unit 8.3.
/// </summary>
internal static class Unit_6_2
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        UnitysRandomAndNetsRandom(),
        SeedsTheSameRunAgain(),
        AGeneratorForEachSystem(),
        DiceNotation(),
        ProbabilityBasics(),
        ExpectedValue(),
        WeightedRandomChoice(),
        Shuffling(),
        BellCurvesFromAddingDice(),
        TestingRandomCode(),
        ProjectTheDiceTower(),
    ];

    private static LessonContent UnitysRandomAndNetsRandom() => new()
    {
        LessonId = "6.2.1",
        Concept = """
            A **random number generator** is something that makes numbers that look random, such as .NET's Random or Unity's Random, working each one out from the last. Its numbers are **pseudo-random**: they look random, but a formula works them out, so the same start gives the same numbers again.

            **Why you'd want it.** A wolf that bites for exactly 5 every time is a sum, not a fight. Emberfall needs chance everywhere: a bite somewhere from 3 to 6, a one-in-four critical hit, which pelt a wolf leaves, tomorrow's weather.

            Think of a thick book of numbers printed in no order you can see. Reading it, you can't guess the next one. But it's printed: open it at the same page and you read the same numbers, in the same order. A generator is that book, worked out as you read.

            **Unity's Random.** A script can use it straight away, with nothing to set up:

            ```
            using Sharpen.Engine;

            new GameObject("Grey Wolf").AddComponent<WolfBites>();
            Application.Run();

            public class WolfBites : MonoBehaviour
            {
                void Start()
                {
                    Random.InitState(42);
                    for (int bite = 1; bite <= 3; bite++)
                    {
                        int damage = Random.Range(3, 7);
                        Debug.Log($"Bite {bite}: the wolf bites for {damage}.");
                    }
                }
            }
            ```

            ```text
            Bite 1: the wolf bites for 5.
            Bite 2: the wolf bites for 3.
            Bite 3: the wolf bites for 3.
            ```

            **Piece by piece:**

            - `Random.Range(3, 7)` gives a whole number from 3 to 6. With ints, the bottom is included and the top is left out. So a six-sided die is `Random.Range(1, 7)`.
            - `Random.InitState(42)` starts the generator at a fixed place, numbered 42, so every run prints the same bites and a check can say exactly what to expect. Without it, Unity starts somewhere different each time the game starts. Lesson 6.2.2 is about that number.
            - Unity's Random is a static class (lesson 1.13.1): there's one, shared by the whole game, and you never make it with new.

            **Floats include the top.** `Random.Range(0.6f, 1f)` gives a float anywhere from 0.6 to 1, and 1 itself can come up. `Random.value` is a float from 0 to 1, both included, so `Random.value < 0.25f` is true about one time in four.

            **.NET's Random.** C# has its own: the Random class in the System namespace, so its full name is System.Random. You make one with new, and each one is a generator of its own:

            ```
            System.Random dice = new System.Random(42);
            Console.WriteLine(dice.Next(1, 7));
            Console.WriteLine(dice.Next(6));
            Console.WriteLine(dice.NextDouble() < 0.25);
            ```

            - `new System.Random(42)` makes a generator that starts at 42's place.
            - `Next(1, 7)` gives 1 to 6: the top is left out, as with Unity's int Range. `Next(6)` gives 0 to 5.
            - `NextDouble()` gives a double from 0 up to, but never reaching, 1.

            **Two classes called Random.** A Unity script that starts with `using System;` and `using UnityEngine;` can't just say Random, because both namespaces have one. The compiler stops with **CS0104**: 'Random' is an ambiguous reference between 'UnityEngine.Random' and 'System.Random' (lesson 1.18.5). Unity's manual gives the fixes: give the short name to Unity's with an alias, `using Random = UnityEngine.Random;`, or write the full name, `UnityEngine.Random.Range(1, 7)`. Either way, .NET's is then written System.Random.

            **On your phone.** Sharpen adds that alias for you: in every program that mentions Sharpen.Engine, Random means the engine's, just as `using Random = UnityEngine.Random;` makes it mean Unity's. So in an engine program, .NET's must be written System.Random. A program with no engine has no Unity Random at all, so there Random alone is .NET's.

            **Which to use.** Emberfall's rules can't use Unity's: they have No Engine References (lesson 5.10.3). They use System.Random, which this unit always writes in full, so it means .NET's wherever the code goes: a plain program, a Sharpen Engine program or Unity. Scripts can use Unity's for things that only need to look varied, such as a torch's flicker. Lesson 6.2.3 shows why the game's real chances belong to System.Random.

            **The rules:**

            1. Unity's int Range and System.Random's Next leave the top out: a d6 is `Range(1, 7)` or `Next(1, 7)`.
            2. Unity's float Range and Random.value include the top; NextDouble never reaches 1.
            3. Make .NET's generator once with new, and keep using it.
            4. Write System.Random in full for .NET's. In a Unity script that also says `using System;`, add `using Random = UnityEngine.Random;`.
            5. In checks, start every generator at a fixed place: `Random.InitState(42)` or `new System.Random(42)`.

            **Common mistakes:**

            - `Random.Range(1, 6)` for a six-sided die. It never rolls a 6.
            - Both usings in a Unity script and no alias: **CS0104**.
            - `new Random(42)` in a Sharpen Engine program. Random is the engine's static class there, so the compiler stops with **CS0712**: you can't make an object of a static class. Write `new System.Random(42)`.
            - `Random.Range(1, 7)` in a plain program or in the rules: **CS0117**, 'Random' does not contain a definition for 'Range'. There, Random is .NET's, which has Next instead.
            - A new generator for every roll: `new System.Random(42).Next(1, 7)` in a loop starts again at 42 each time, so every roll is the same number.
            """,
        UnderTheHood = """
            **Where the numbers come from.** A generator keeps a few numbers inside it. Each call mixes them with a fixed formula, hands you a number made from the mix, and keeps the mix for next time. The formula is chosen so the numbers spread evenly and show no pattern you'd notice, but nothing in it is chance: start it at the same place, and the same numbers come out. Unity's manual names its formula: Xorshift 128.

            **Where they start.** Unity starts its generator once, when the game starts, from a number the operating system supplies, so each play is different. `new System.Random()`, with nothing in the brackets, picks a start of its own too. `Random.InitState(42)` and `new System.Random(42)` choose the start themselves, which is what makes a run repeatable.

            **One or many.** Unity's Random is static, so the whole game shares one generator: a roll in one script moves it on for every other script. Each System.Random is an object, with numbers of its own. Lesson 6.2.3 uses that.

            **On your phone.** Sharpen Engine's Random works its numbers out with .NET's formula, not Xorshift. So in Unity, `Random.InitState(42)` gives different bites from your phone's, though each gives the same bites every run. That's why this unit's PC tasks say what to look for, not which numbers you'll see.
            """,
        Examples =
        [
            new WorkedExample(
                "The wolf's bites",
                """
                using Sharpen.Engine;

                new GameObject("Grey Wolf").AddComponent<WolfBites>();
                Application.Run();

                public class WolfBites : MonoBehaviour
                {
                    void Start()
                    {
                        Random.InitState(42);
                        for (int bite = 1; bite <= 3; bite++)
                        {
                            int damage = Random.Range(3, 7);
                            Debug.Log($"Bite {bite}: the wolf bites for {damage}.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Bite 1: the wolf bites for 5.
                Bite 2: the wolf bites for 3.
                Bite 3: the wolf bites for 3.
                ```

                Start runs once, on the first frame. It starts Unity's Random at 42, then asks it for three numbers from 3 to 6. Two bites of 3 in a row is just how chance goes: nothing stops a number coming up twice.

                With nothing left to run after Start, the game ends.

                **Try this:** change 42 to 7, and run it twice. The bites change, but both runs agree with each other.
                """),
            new WorkedExample(
                ".NET's dice",
                """
                System.Random dice = new System.Random(42);
                for (int roll = 1; roll <= 5; roll++)
                {
                    Console.WriteLine($"Roll {roll}: {dice.Next(1, 7)}");
                }

                Console.WriteLine($"A card from 0 to 5: {dice.Next(6)}");
                """,
                """
                This prints:

                ```text
                Roll 1: 5
                Roll 2: 1
                Roll 3: 1
                Roll 4: 4
                Roll 5: 2
                A card from 0 to 5: 1
                ```

                No engine here, so this is plain C#, printed with Console.WriteLine. The first line makes one generator, started at 42, and every roll after it comes from that same object. `Next(1, 7)` gives 1 to 6, and `Next(6)` gives 0 to 5: handy for picking from an array of six, whose indexes are 0 to 5.

                **Try this:** inside the loop, make a fresh generator each time, `System.Random fresh = new System.Random(42);`, and roll with it instead. Every roll becomes 5, because each new generator starts again at 42.
                """),
            new WorkedExample(
                "A one-in-four critical hit",
                """
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<Swordplay>();
                Application.Run();

                public class Swordplay : MonoBehaviour
                {
                    void Start()
                    {
                        Random.InitState(3);
                        for (int swing = 1; swing <= 4; swing++)
                        {
                            float roll = Random.value;
                            string result = roll < 0.25f ? "a critical hit!" : "a hit.";
                            Debug.Log($"Swing {swing}: rolled {roll:F2}, {result}");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Swing 1: rolled 0.29, a hit.
                Swing 2: rolled 0.70, a hit.
                Swing 3: rolled 0.86, a hit.
                Swing 4: rolled 0.20, a critical hit!
                ```

                `Random.value` is a float from 0 to 1. A quarter of that span lies below 0.25, so about one swing in four is a critical hit. Here it's the fourth: 0.29 only just missed.

                Keeping the roll in a variable lets the script both test it and show it. `:F2` shows it to two decimal places.

                **Try this:** change 0.25f to 0.5f. Now swings 1 and 4 are critical: half the span is below 0.5.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = Random.Range(1, 4);
                """,
                "Which amounts of gold can this give?",
                ["1, 2 or 3", "1, 2, 3 or 4", "0, 1, 2 or 3", "Any number from 1 to 4, such as 2.5"],
                0,
                "With ints, Range includes the bottom and leaves the top out. Ints have no halves, so it's one of 1, 2 or 3."),
            new PredictQuestion(
                """
                System.Random first = new System.Random(42);
                System.Random second = new System.Random(42);
                Console.WriteLine(first.Next(1, 7));
                Console.WriteLine(second.Next(1, 7));
                """,
                "What do the two lines show?",
                ["The same number twice, because both generators start at 42", "Two different numbers, because each generator is random", "The second number is one more than the first", "Nothing: two generators can't both start at 42"],
                0,
                "Each System.Random is a generator of its own, and both start at the same place, so their first numbers match: 5 and 5."),
            new PredictQuestion(
                """
                using System;
                using Sharpen.Engine;

                new GameObject("Die").AddComponent<Die>();
                Application.Run();

                public class Die : MonoBehaviour
                {
                    void Start()
                    {
                        Random.InitState(42);
                        Debug.Log(Random.Range(1, 7));
                    }
                }
                """,
                "On your phone, what happens?",
                ["It runs and logs 5: Sharpen's alias makes Random mean the engine's", "CS0104: Random is ambiguous", "CS0117: Random has no Range", "It logs a different number every run"],
                0,
                "Sharpen adds the alias Unity scripts need, so `using System;` can't make Random ambiguous. In Unity, the same file without `using Random = UnityEngine.Random;` stops with CS0104."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.2.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Bigger teeth",
                Prompt = """
                    This is the wolf from the lesson. An older wolf bites harder: make each bite from 2 to 8, so it prints:

                    ```text
                    Bite 1: the wolf bites for 6.
                    Bite 2: the wolf bites for 2.
                    Bite 3: the wolf bites for 2.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Grey Wolf").AddComponent<WolfBites>();
                    Application.Run();

                    public class WolfBites : MonoBehaviour
                    {
                        void Start()
                        {
                            Random.InitState(42);
                            for (int bite = 1; bite <= 3; bite++)
                            {
                                int damage = Random.Range(3, 7);
                                Debug.Log($"Bite {bite}: the wolf bites for {damage}.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Bite 1: the wolf bites for 6.\nBite 2: the wolf bites for 2.\nBite 3: the wolf bites for 2.",
                MustContain = ["Random.Range(2, 9)", "Random.InitState(42)"],
                MustNotContain = ["Random.Range(2, 8)", "for 6."],
                Hint = "The bottom of an int Range is included and the top is left out. For bites up to 8, the top has to be one more than 8.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Grey Wolf").AddComponent<WolfBites>();
                    Application.Run();

                    public class WolfBites : MonoBehaviour
                    {
                        void Start()
                        {
                            Random.InitState(42);
                            for (int bite = 1; bite <= 3; bite++)
                            {
                                int damage = Random.Range(2, 9);
                                Debug.Log($"Bite {bite}: the wolf bites for {damage}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A twenty-sided die",
                Prompt = """
                    Write a plain program, with no engine, that makes .NET's generator started at 7 and rolls a twenty-sided die five times, from 1 to 20:

                    ```text
                    Roll 1: 8
                    Roll 2: 18
                    Roll 3: 14
                    Roll 4: 2
                    Roll 5: 8
                    ```
                    """,
                ExpectedOutput = "Roll 1: 8\nRoll 2: 18\nRoll 3: 14\nRoll 4: 2\nRoll 5: 8",
                MustContain = ["new System.Random(7)", ".Next(1, 21)"],
                MustNotContain = ["Sharpen.Engine", "Roll 1: 8"],
                Hint = "Make one System.Random before the loop, and ask it for Next(1, 21) inside: the top is left out.",
                Solution = """
                    System.Random dice = new System.Random(7);
                    for (int roll = 1; roll <= 5; roll++)
                    {
                        Console.WriteLine($"Roll {roll}: {dice.Next(1, 21)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Hit or miss",
                Prompt = """
                    Write a program with a game object called `Hunter` holding a script `Hunter`. Its Start starts Unity's Random at 7, then looses four arrows. Each arrow rolls `Random.value`; below 0.75 it hits, otherwise it misses. Log the roll to two decimal places:

                    ```text
                    Arrow 1: rolled 0.38, a hit.
                    Arrow 2: rolled 0.87, a miss.
                    Arrow 3: rolled 0.66, a hit.
                    Arrow 4: rolled 0.05, a hit.
                    ```
                    """,
                ExpectedOutput = "Arrow 1: rolled 0.38, a hit.\nArrow 2: rolled 0.87, a miss.\nArrow 3: rolled 0.66, a hit.\nArrow 4: rolled 0.05, a hit.",
                MustContain = ["Random.InitState(7)", "Random.value", "0.75f", ":F2}"],
                MustNotContain = ["0.38", "0.87"],
                Hint = "Keep each roll in a float variable, so you can both compare it with 0.75f and show it with :F2.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Hunter").AddComponent<Hunter>();
                    Application.Run();

                    public class Hunter : MonoBehaviour
                    {
                        void Start()
                        {
                            Random.InitState(7);
                            for (int arrow = 1; arrow <= 4; arrow++)
                            {
                                float roll = Random.value;
                                string result = roll < 0.75f ? "a hit." : "a miss.";
                                Debug.Log($"Arrow {arrow}: rolled {roll:F2}, {result}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.1.e4",
                Tier = ExerciseTier.Core,
                Title = "No Range here",
                Prompt = """
                    This plain program has no engine, so Random means .NET's, and it stops with **CS0117**: 'Random' does not contain a definition for 'Range'. Make it roll with System.Random, started at 42, so it prints:

                    ```text
                    Roll 1: 5
                    Roll 2: 1
                    Roll 3: 1
                    ```
                    """,
                StarterCode = """
                    // A plain program: Random here is .NET's.
                    for (int roll = 1; roll <= 3; roll++)
                    {
                        Console.WriteLine($"Roll {roll}: {Random.Range(1, 7)}");
                    }
                    """,
                ExpectedOutput = "Roll 1: 5\nRoll 2: 1\nRoll 3: 1",
                MustContain = ["new System.Random(42)", ".Next(1, 7)"],
                MustNotContain = ["Random.Range", "Sharpen.Engine"],
                Hint = ".NET's generator is an object: make one with new before the loop, then call Next on it, where the starter called Range.",
                Solution = """
                    // A plain program: Random here is .NET's.
                    System.Random dice = new System.Random(42);
                    for (int roll = 1; roll <= 3; roll++)
                    {
                        Console.WriteLine($"Roll {roll}: {dice.Next(1, 7)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: count the sixes",
                Prompt = """
                    Without looking back, write a program with a game object called `Dice Cup` holding a script `DiceCup`. Its Start starts Unity's Random at 11, rolls a six-sided die ten times with `Random.Range`, keeping the rolls in a `List<int>`, then logs them on one line with `string.Join`, and how many were sixes:

                    ```text
                    Rolls: 3 1 3 6 2 2 6 6 3 2
                    Sixes: 3
                    ```
                    """,
                ExpectedOutput = "Rolls: 3 1 3 6 2 2 6 6 3 2\nSixes: 3",
                MustContain = ["Random.InitState(11)", "Random.Range(1, 7)", "string.Join("],
                MustNotContain = ["Sixes: 3", "3 1 3 6"],
                Hint = "Add each roll to the list, and add 1 to a counter when the roll is 6. string.Join(\" \", rolls) puts the rolls on one line.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Dice Cup").AddComponent<DiceCup>();
                    Application.Run();

                    public class DiceCup : MonoBehaviour
                    {
                        void Start()
                        {
                            Random.InitState(11);
                            List<int> rolls = new List<int>();
                            int sixes = 0;
                            for (int roll = 1; roll <= 10; roll++)
                            {
                                int face = Random.Range(1, 7);
                                rolls.Add(face);
                                if (face == 6)
                                {
                                    sixes++;
                                }
                            }

                            Debug.Log($"Rolls: {string.Join(" ", rolls)}");
                            Debug.Log($"Sixes: {sixes}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two generators, one camp",
                Prompt = """
                    Write a program with a game object called `Camp` holding a script `Campfire`. Its Start uses both generators:

                    1. Unity's Random, started at 2, for flavour: three times, `Random.value` below 0.5 means the fire crackles, otherwise it hisses.
                    2. .NET's, `new System.Random(5)`, for the game's loot: the wolf left by the fire leaves 1 to 3 pelts, rolled with Next.

                    ```text
                    The fire hisses.
                    The fire crackles.
                    The fire crackles.
                    The wolf leaves 2 pelts.
                    ```
                    """,
                ExpectedOutput = "The fire hisses.\nThe fire crackles.\nThe fire crackles.\nThe wolf leaves 2 pelts.",
                MustContain = ["Random.InitState(2)", "Random.value", "new System.Random(5)", ".Next(1, 4)"],
                MustNotContain = ["2 pelts"],
                Hint = "In an engine program, Random alone is Unity's, so .NET's has to be written System.Random, both as the variable's type and after new.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Camp").AddComponent<Campfire>();
                    Application.Run();

                    public class Campfire : MonoBehaviour
                    {
                        void Start()
                        {
                            Random.InitState(2);
                            for (int moment = 1; moment <= 3; moment++)
                            {
                                string sound = Random.value < 0.5f ? "crackles" : "hisses";
                                Debug.Log($"The fire {sound}.");
                            }

                            System.Random loot = new System.Random(5);
                            int pelts = loot.Next(1, 4);
                            Debug.Log($"The wolf leaves {pelts} pelts.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A torch that never goes dark",
                Prompt = """
                    This torch's brightness comes from `Random.value`, so it can drop almost to 0. Make it flicker between 0.6 and 1 instead, with a float Range, so it prints:

                    ```text
                    Flicker 1: brightness 0.70
                    Flicker 2: brightness 0.64
                    Flicker 3: brightness 0.79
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
                            Random.InitState(1);
                            for (int flicker = 1; flicker <= 3; flicker++)
                            {
                                float brightness = Random.value;
                                Debug.Log($"Flicker {flicker}: brightness {brightness:F2}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Flicker 1: brightness 0.70\nFlicker 2: brightness 0.64\nFlicker 3: brightness 0.79",
                MustContain = ["Random.Range(0.6f, 1f)"],
                MustNotContain = ["Random.value", "0.70"],
                Hint = "With floats, Range takes the lowest and the highest, and both can come up. Write them with an f.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        void Start()
                        {
                            Random.InitState(1);
                            for (int flicker = 1; flicker <= 3; flicker++)
                            {
                                float brightness = Random.Range(0.6f, 1f);
                                Debug.Log($"Flicker {flicker}: brightness {brightness:F2}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Arrows until the wolf falls",
                Prompt = """
                    Write a program with a game object called `Ayla` holding a script `Archery`. Its Start starts Unity's Random at 8, and a wolf has 20 health. Round after round, while the wolf stands:

                    1. Roll `Random.value`. Below 0.75, the arrow hits; otherwise it misses.
                    2. A hit does `Random.Range(4, 9)` damage, never taking the wolf below 0.

                    Roll in exactly that order: value first, then the damage only for a hit. When the wolf falls, log the round:

                    ```text
                    Round 1: Ayla's arrow misses.
                    Round 2: Ayla's arrow hits for 5. The wolf has 15 health.
                    Round 3: Ayla's arrow hits for 8. The wolf has 7 health.
                    Round 4: Ayla's arrow hits for 6. The wolf has 1 health.
                    Round 5: Ayla's arrow hits for 8. The wolf has 0 health.
                    The wolf falls in round 5.
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla's arrow misses.\nRound 2: Ayla's arrow hits for 5. The wolf has 15 health.\nRound 3: Ayla's arrow hits for 8. The wolf has 7 health.\nRound 4: Ayla's arrow hits for 6. The wolf has 1 health.\nRound 5: Ayla's arrow hits for 8. The wolf has 0 health.\nThe wolf falls in round 5.",
                MustContain = ["Random.InitState(8)", "Random.value < 0.75f", "Random.Range(4, 9)", "while ("],
                MustNotContain = ["round 5", "hits for 5"],
                Hint = "A while loop that runs while the wolf's health is above 0. Inside, count the round, then an if on Random.value; only the hit branch rolls the damage. The order of the rolls matters: every roll moves the generator on.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Archery>();
                    Application.Run();

                    public class Archery : MonoBehaviour
                    {
                        void Start()
                        {
                            Random.InitState(8);
                            int wolfHealth = 20;
                            int round = 0;
                            while (wolfHealth > 0)
                            {
                                round++;
                                if (Random.value < 0.75f)
                                {
                                    int damage = Random.Range(4, 9);
                                    wolfHealth = Mathf.Max(wolfHealth - damage, 0);
                                    Debug.Log($"Round {round}: Ayla's arrow hits for {damage}. The wolf has {wolfHealth} health.");
                                }
                                else
                                {
                                    Debug.Log($"Round {round}: Ayla's arrow misses.");
                                }
                            }

                            Debug.Log($"The wolf falls in round {round}.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.2.1.pc1",
                Title = "Two Randoms in one Unity script",
                Steps = """
                    1. Open Practice from Unity Hub. In Assets/Scenes, make a new scene called Randomness, and open it.
                    2. Click Assets/Scripts/Game, choose Assets > Create > Scripting > MonoBehaviour Script, and name it WolfBites. Open it, replace everything in it with the code below, and save. It says `using System;` for Math.Max, as many scripts do.
                    3. Switch to Unity and read the Console window.
                    4. Back in the script, add `using Random = UnityEngine.Random;` on a new line under the two usings, save, and switch to Unity again.
                    5. In the Hierarchy, click the + at the top left, choose Create Empty, rename it Grey Wolf, and add the WolfBites script to it. Save the scene.
                    6. Make sure Clear on Play is on in the Console window. Press Play, read the Console, and stop. Then press Play again.

                    ```
                    using System;
                    using UnityEngine;

                    public class WolfBites : MonoBehaviour
                    {
                        private int _health = 30;

                        void Start()
                        {
                            Random.InitState(42);
                            for (int bite = 1; bite <= 3; bite++)
                            {
                                int damage = Random.Range(3, 7);
                                _health = Math.Max(_health - damage, 0);
                                Debug.Log($"Bite {bite}: the wolf bites for {damage}. Ayla has {_health} health.");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    At step 3, the Console window shows red errors ending `error CS0104: 'Random' is an ambiguous reference between 'UnityEngine.Random' and 'System.Random'`, one for each line that says Random. After step 4 they're gone. Each Play logs three lines such as `Bite 1: the wolf bites for 4. Ayla has 26 health.`, every bite from 3 to 6, and the second Play logs exactly the same three as the first. Your bites may not match your phone's: Unity's generator uses a different formula from Sharpen's copy, but each always gives the same numbers from the same start.
                    """,
                Troubleshooting = """
                    - The errors stay after step 4: the alias must sit at the top of the file with the other usings, outside the class, spelled `using Random = UnityEngine.Random;`.
                    - Each Play gives different bites: `Random.InitState(42);` is missing, or comes after the first Range.
                    - Nothing is logged: Grey Wolf doesn't have the WolfBites script. Click it and check its Inspector.
                    - CS0103, The name 'Math' does not exist in the current context: `using System;` was taken out instead of being kept beside the alias.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.2.1.d1",
                Prompt = """
                    This should roll a six-sided die five times, but it can never roll a 6. It prints 5, 5, 3, 3 and 1. Fix it so it prints:

                    ```text
                    Roll 1: 5
                    Roll 2: 6
                    Roll 3: 4
                    Roll 4: 3
                    Roll 5: 1
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Die").AddComponent<Die>();
                    Application.Run();

                    public class Die : MonoBehaviour
                    {
                        void Start()
                        {
                            Random.InitState(4);
                            for (int roll = 1; roll <= 5; roll++)
                            {
                                Debug.Log($"Roll {roll}: {Random.Range(1, 6)}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Roll 1: 5\nRoll 2: 6\nRoll 3: 4\nRoll 4: 3\nRoll 5: 1",
                Hint = "With ints, which end of Range is left out?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Die").AddComponent<Die>();
                    Application.Run();

                    public class Die : MonoBehaviour
                    {
                        void Start()
                        {
                            Random.InitState(4);
                            for (int roll = 1; roll <= 5; roll++)
                            {
                                Debug.Log($"Roll {roll}: {Random.Range(1, 7)}");
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.2.1.d2",
                Prompt = """
                    This script should use .NET's generator for the loot, but the compiler stops with **CS0712**: it can't create an instance of the static class Random. In a Sharpen Engine program, Random is the engine's. Fix it so it prints:

                    ```text
                    Chest 1 holds 3 gold.
                    Chest 2 holds 1 gold.
                    Chest 3 holds 1 gold.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Vault").AddComponent<Vault>();
                    Application.Run();

                    public class Vault : MonoBehaviour
                    {
                        void Start()
                        {
                            var loot = new Random(42);
                            for (int chest = 1; chest <= 3; chest++)
                            {
                                Debug.Log($"Chest {chest} holds {loot.Next(1, 4)} gold.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Chest 1 holds 3 gold.\nChest 2 holds 1 gold.\nChest 3 holds 1 gold.",
                Hint = "Which name means .NET's generator whatever the usings say?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Vault").AddComponent<Vault>();
                    Application.Run();

                    public class Vault : MonoBehaviour
                    {
                        void Start()
                        {
                            System.Random loot = new System.Random(42);
                            for (int chest = 1; chest <= 3; chest++)
                            {
                                Debug.Log($"Chest {chest} holds {loot.Next(1, 4)} gold.");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which call rolls a six-sided die with Unity's Random?",
                null,
                ["Random.Range(1, 7)", "Random.Range(1, 6)", "Random.Range(0, 6)", "Random.value * 6"],
                0,
                "With ints, Range leaves the top out, so the top has to be 7 for a 6 to come up. Range(0, 6) gives 0 to 5, and value * 6 is a float."),
            new QuizQuestion(
                "What does pseudo-random mean?",
                null,
                ["The numbers look random, but a formula works them out, so the same start gives the same numbers", "The numbers are truly random, like a real die", "The numbers are random, but only from 0 to 1", "The numbers repeat every ten rolls"],
                0,
                "A generator works each number out from the last. Nothing in it is chance, which is what lets a fixed start repeat a run."),
            new QuizQuestion(
                "A Unity script says `using System;` and `using UnityEngine;`, then `Random.Range(1, 7)`. What happens, and what's the usual fix?",
                null,
                ["CS0104, Random is ambiguous; add `using Random = UnityEngine.Random;`", "It uses .NET's Random, because System comes first", "CS0117; use Next instead", "It works, because Unity always wins"],
                0,
                "Both namespaces have a Random. An alias, or the full name UnityEngine.Random, says which one you mean."),
            new QuizQuestion(
                "What can `dice.NextDouble()` give, for a System.Random called dice?",
                null,
                ["A double from 0 up to, but never reaching, 1", "A double from 0 to 1, both included", "A whole number from 0 to 1", "A double from 1 to 6"],
                0,
                "NextDouble never reaches 1. Unity's Random.value, a float, can."),
            new QuizQuestion(
                "Why do Emberfall's rules use System.Random, written in full?",
                null,
                ["The rules have no engine, and the full name means .NET's whatever the usings say, on the phone and in Unity", "Because it's faster than Unity's", "Because Unity's Random can't take a seed", "Because Unity's Random only gives floats"],
                0,
                "The rules can't reach Unity at all (lesson 5.10.3). Writing System.Random in full also works in a Sharpen Engine program, where Random alone means the engine's."),
        ],
        RecapCards =
        [
            new RecapCard("6.2.1.c1", "What does Random.Range(1, 7) give?", "A whole number from 1 to 6: with ints, Range includes the bottom and leaves the top out."),
            new RecapCard("6.2.1.c2", "Which of Unity's Random methods include the top?", "The float ones: Random.Range(0.6f, 1f) can give 1, and Random.value is from 0 to 1, both included."),
            new RecapCard("6.2.1.c3", "How do you make .NET's generator and roll a six-sided die?", "System.Random dice = new System.Random(42); then dice.Next(1, 7)."),
            new RecapCard("6.2.1.c4", "How do you fix CS0104 for Random in a Unity script?", "Add using Random = UnityEngine.Random; at the top, or write UnityEngine.Random in full, and write System.Random for .NET's."),
            new RecapCard("6.2.1.c5", "What is a pseudo-random number?", "One that looks random but is worked out by a formula, so the same start gives the same numbers again."),
        ],
    };

    private static LessonContent SeedsTheSameRunAgain() => new()
    {
        LessonId = "6.2.2",
        Concept = """
            A **random seed** is the number a random number generator starts from. The same seed gives the same numbers in the same order, every time. You've used seeds since lesson 6.2.1: the 42 in `Random.InitState(42)` and `new System.Random(42)`.

            **Why you'd want it.** A player writes: "In my game the wolf killed me in round 3, and the log says it bit for 6 four times." Without more, you'll never see that fight. If the game wrote down its seed, and the player sends it, you start a generator from that seed and the fight happens again, bite for bite: you find the bug, fix it, and run it once more to prove it's gone. The seed and the player's choices are enough to play a whole run back.

            Think of the book of numbers from lesson 6.2.1. A seed is a page number. Tell a friend "page 4817" and they read exactly the numbers you read.

            **The smallest program:**

            ```
            Fight(1234);
            Console.WriteLine("And again, from the same seed:");
            Fight(1234);

            void Fight(int seed)
            {
                System.Random dice = new System.Random(seed);
                int wolfHealth = 12;
                int round = 0;
                while (wolfHealth > 0)
                {
                    round++;
                    int blow = dice.Next(2, 7);
                    wolfHealth = Math.Max(wolfHealth - blow, 0);
                    Console.WriteLine($"Seed {seed}, round {round}: Ayla strikes for {blow}. The wolf has {wolfHealth} health.");
                }
            }
            ```

            ```text
            Seed 1234, round 1: Ayla strikes for 3. The wolf has 9 health.
            Seed 1234, round 2: Ayla strikes for 6. The wolf has 3 health.
            Seed 1234, round 3: Ayla strikes for 3. The wolf has 0 health.
            And again, from the same seed:
            Seed 1234, round 1: Ayla strikes for 3. The wolf has 9 health.
            Seed 1234, round 2: Ayla strikes for 6. The wolf has 3 health.
            Seed 1234, round 3: Ayla strikes for 3. The wolf has 0 health.
            ```

            **Piece by piece:**

            - The seed is a parameter. Fight doesn't choose it: whoever calls Fight does, so a bug report, a test or a new game can each hand in their own.
            - `new System.Random(seed)` starts a generator from it, once, before the first roll.
            - Every line shows the seed, so anyone reading the log knows how to get this fight back.
            - Both fights make the same calls in the same order from the same seed, so they're the same fight.

            **Where a seed comes from.** A new game has to pick one. It can ask a generator with no seed, then write it down before anything rolls:

            ```
            int seed = new System.Random().Next();
            Console.WriteLine($"New game. Seed: {seed}");
            ```

            That number goes in the log, and in the save file, so the run can be seen again.

            **In Unity.** Start Unity's Random once, in one place, before anything rolls: a GameSeed script whose Awake calls `Random.InitState(seed)`. Unity calls every Awake in a scene before any Start, so scripts that roll in Start all get numbers from the seed. Unity's manual says the seed can't be read back from its Random once it's set, so keep it in your own variable, and log it.

            **The rules:**

            1. One seed per run: start the generator from it before the first roll.
            2. Write the seed down: in the log, the bug report and the save.
            3. Same seed and same calls in the same order give the same run. One extra roll, or a different order, and everything after it changes.
            4. Hand the seed in from outside; never hide it inside the code that rolls.
            5. Tests and checks always use a fixed seed.

            **Common mistakes:**

            - Starting the generator again in the middle. Calling `Random.InitState(42)` in every wolf's Start makes every wolf bite the same.
            - Losing the seed. Unity can't tell you it afterwards, so a seed that was never logged is gone, and so is the run.
            - A test whose generator has no seed, `new System.Random()`, which picks its own start. Every run is different, so the test is a **flaky test** (lesson 4.5.5).
            - Adding a roll and expecting the same run. The same seed gives the same numbers, but a new roll takes one of them, so every roll after it gets a different one. Lesson 6.2.3 fixes this.
            """,
        UnderTheHood = """
            **Why a seed is enough.** A generator's numbers depend only on where it starts and how many it has given. The seed fixes where it starts; the calls fix how many. Nothing else, not the time, not the phone, gets a say. That's why a whole run can be stored as one int and the player's choices.

            **Small seeds are fine.** Neighbouring seeds, such as 7 and 8, give runs that look nothing alike, as this lesson's exercises show. For a negative seed, Microsoft's documentation says System.Random uses the number without its sign, so -42 and 42 give the same numbers.

            **The same game, the same numbers.** Microsoft's documentation warns that the same seed may give different numbers on a different version of .NET, and Unity's formula isn't .NET's at all. So a seed replays a run in the same version of the same game. Put the game's version in bug reports beside the seed.

            **Unity's other way.** Unity's Random also has a state property that saves its exact place mid-game and puts it back later. Sharpen Engine leaves it out; a seed and the same calls do the same job, and they work for System.Random too.
            """,
        Examples =
        [
            new WorkedExample(
                "The same fight twice",
                """
                Fight(1234);
                Console.WriteLine("And again, from the same seed:");
                Fight(1234);
                Console.WriteLine("A different seed:");
                Fight(99);

                void Fight(int seed)
                {
                    System.Random dice = new System.Random(seed);
                    int wolfHealth = 12;
                    int round = 0;
                    while (wolfHealth > 0)
                    {
                        round++;
                        int blow = dice.Next(2, 7);
                        wolfHealth = Math.Max(wolfHealth - blow, 0);
                        Console.WriteLine($"Seed {seed}, round {round}: Ayla strikes for {blow}. The wolf has {wolfHealth} health.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Seed 1234, round 1: Ayla strikes for 3. The wolf has 9 health.
                Seed 1234, round 2: Ayla strikes for 6. The wolf has 3 health.
                Seed 1234, round 3: Ayla strikes for 3. The wolf has 0 health.
                And again, from the same seed:
                Seed 1234, round 1: Ayla strikes for 3. The wolf has 9 health.
                Seed 1234, round 2: Ayla strikes for 6. The wolf has 3 health.
                Seed 1234, round 3: Ayla strikes for 3. The wolf has 0 health.
                A different seed:
                Seed 99, round 1: Ayla strikes for 4. The wolf has 8 health.
                Seed 99, round 2: Ayla strikes for 6. The wolf has 2 health.
                Seed 99, round 3: Ayla strikes for 6. The wolf has 0 health.
                ```

                Each call to Fight makes its own generator from the seed it's handed. Two calls with 1234 are the same fight, blow for blow; 99 is a different fight, though it happens to end in three rounds too.

                **Try this:** add `Fight(1234);` once more at the end. However many times you run it, it's the first fight again.
                """),
            new WorkedExample(
                "The game's seed, in one place",
                """
                using Sharpen.Engine;

                new GameObject("Game Seed").AddComponent<GameSeed>();
                new GameObject("Grey Wolf").AddComponent<Wolf>();
                Application.Run();

                public class GameSeed : MonoBehaviour
                {
                    public int Seed = 2026;

                    void Awake()
                    {
                        Random.InitState(Seed);
                        Debug.Log($"Seed {Seed}. Put it in any bug report.");
                    }
                }

                public class Wolf : MonoBehaviour
                {
                    void Start()
                    {
                        for (int bite = 1; bite <= 3; bite++)
                        {
                            Debug.Log($"Bite {bite}: the wolf bites for {Random.Range(3, 7)}.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Seed 2026. Put it in any bug report.
                Bite 1: the wolf bites for 3.
                Bite 2: the wolf bites for 4.
                Bite 3: the wolf bites for 6.
                ```

                GameSeed's Awake runs as soon as it's added, before any Start, so Unity's Random is started from 2026 before the wolf's first bite. The seed is logged first thing, where a bug report can copy it from. The wolf never mentions a seed: it just rolls.

                In Unity, Seed's value is set in the Inspector, as the public field's 2026 is here.

                **Try this:** change Seed to 7. All three bites change, and they're the same every time you run it with 7.
                """),
            new WorkedExample(
                "One roll more changes the rest",
                """
                Console.WriteLine("Version 1:");
                System.Random first = new System.Random(7);
                for (int round = 1; round <= 3; round++)
                {
                    Console.WriteLine($"Round {round}: the wolf bites for {first.Next(3, 7)}.");
                }

                Console.WriteLine("Version 2, with weather:");
                System.Random second = new System.Random(7);
                for (int round = 1; round <= 3; round++)
                {
                    string weather = second.Next(2) == 0 ? "rain" : "sun";
                    Console.WriteLine($"Round {round}: {weather}, and the wolf bites for {second.Next(3, 7)}.");
                }
                """,
                """
                This prints:

                ```text
                Version 1:
                Round 1: the wolf bites for 4.
                Round 2: the wolf bites for 6.
                Round 3: the wolf bites for 5.
                Version 2, with weather:
                Round 1: rain, and the wolf bites for 6.
                Round 2: sun, and the wolf bites for 3.
                Round 3: rain, and the wolf bites for 5.
                ```

                Same seed, but not the same calls. Version 2 asks for the weather before each bite, so the numbers the bites used to get go to the weather, and the bites get others. A player's seed from version 1 doesn't give the same fight in version 2.

                **Try this:** move the weather roll after the bite's. The first bite is 4 again, as in version 1, but only the first. Lesson 6.2.3 keeps all of them.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                System.Random a = new System.Random(5);
                a.Next(1, 7);
                a.Next(1, 7);
                System.Random b = new System.Random(5);
                Console.WriteLine(a.Next(1, 7) == b.Next(1, 7));
                """,
                "What does it print?",
                ["False: a is on its third number, b on its first", "True: both have seed 5", "It doesn't compile: a's numbers are thrown away", "True: Next always gives the same number"],
                0,
                "The same seed gives the same numbers in the same order. a has used two already, so it's comparing its third with b's first. From seed 5 those are 2 and 3."),
            new PredictQuestion(
                """
                public class Wolf : MonoBehaviour
                {
                    void Start()
                    {
                        Random.InitState(42);
                        Debug.Log($"{name} bites for {Random.Range(3, 7)}.");
                    }
                }
                // Two wolves, Fang and Grizzle, both with this script.
                """,
                "What do Fang and Grizzle bite for?",
                ["The same, because each starts Unity's Random again at 42", "Different amounts, because each wolf is random", "Grizzle bites for 0", "Only Fang bites"],
                0,
                "Unity's Random is shared, and each Start puts it back to 42's place, so each wolf gets the very first number. Start it once, in one place."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.2.2.e1",
                Tier = ExerciseTier.Core,
                Title = "A bug report's seed",
                Prompt = """
                    A player reports a strange fight, and their log says seed 4817. Change the program so it runs that seed's fight twice, and nothing else:

                    ```text
                    Seed 4817, round 1: Ayla strikes for 3. The wolf has 9 health.
                    Seed 4817, round 2: Ayla strikes for 3. The wolf has 6 health.
                    Seed 4817, round 3: Ayla strikes for 5. The wolf has 1 health.
                    Seed 4817, round 4: Ayla strikes for 5. The wolf has 0 health.
                    And again, from the same seed:
                    Seed 4817, round 1: Ayla strikes for 3. The wolf has 9 health.
                    Seed 4817, round 2: Ayla strikes for 3. The wolf has 6 health.
                    Seed 4817, round 3: Ayla strikes for 5. The wolf has 1 health.
                    Seed 4817, round 4: Ayla strikes for 5. The wolf has 0 health.
                    ```
                    """,
                StarterCode = """
                    Fight(1234);
                    Console.WriteLine("And again, from the same seed:");
                    Fight(1234);

                    void Fight(int seed)
                    {
                        System.Random dice = new System.Random(seed);
                        int wolfHealth = 12;
                        int round = 0;
                        while (wolfHealth > 0)
                        {
                            round++;
                            int blow = dice.Next(2, 7);
                            wolfHealth = Math.Max(wolfHealth - blow, 0);
                            Console.WriteLine($"Seed {seed}, round {round}: Ayla strikes for {blow}. The wolf has {wolfHealth} health.");
                        }
                    }
                    """,
                ExpectedOutput = "Seed 4817, round 1: Ayla strikes for 3. The wolf has 9 health.\nSeed 4817, round 2: Ayla strikes for 3. The wolf has 6 health.\nSeed 4817, round 3: Ayla strikes for 5. The wolf has 1 health.\nSeed 4817, round 4: Ayla strikes for 5. The wolf has 0 health.\nAnd again, from the same seed:\nSeed 4817, round 1: Ayla strikes for 3. The wolf has 9 health.\nSeed 4817, round 2: Ayla strikes for 3. The wolf has 6 health.\nSeed 4817, round 3: Ayla strikes for 5. The wolf has 1 health.\nSeed 4817, round 4: Ayla strikes for 5. The wolf has 0 health.",
                MustContain = ["Fight(4817);", "new System.Random(seed)"],
                MustNotContain = ["1234", "Ayla strikes for 3."],
                Hint = "Fight takes the seed as a parameter, so only the two calls at the top change. Fight itself stays as it is.",
                Solution = """
                    Fight(4817);
                    Console.WriteLine("And again, from the same seed:");
                    Fight(4817);

                    void Fight(int seed)
                    {
                        System.Random dice = new System.Random(seed);
                        int wolfHealth = 12;
                        int round = 0;
                        while (wolfHealth > 0)
                        {
                            round++;
                            int blow = dice.Next(2, 7);
                            wolfHealth = Math.Max(wolfHealth - blow, 0);
                            Console.WriteLine($"Seed {seed}, round {round}: Ayla strikes for {blow}. The wolf has {wolfHealth} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Three dice from a seed",
                Prompt = """
                    Write a plain program with a method `Roll(int seed)` that makes a System.Random from the seed, rolls three six-sided dice, and prints them on one line. Call it with 5, then 5 again, then 6:

                    ```text
                    Seed 5: 3, 2, 2
                    Seed 5: 3, 2, 2
                    Seed 6: 6, 4, 6
                    ```
                    """,
                ExpectedOutput = "Seed 5: 3, 2, 2\nSeed 5: 3, 2, 2\nSeed 6: 6, 4, 6",
                MustContain = ["void Roll(int seed)", "new System.Random(seed)", ".Next(1, 7)"],
                MustNotContain = ["Sharpen.Engine", "3, 2, 2"],
                Hint = "Inside Roll, make the generator first, then three Next(1, 7) calls, joined into one line with an interpolated string.",
                Solution = """
                    Roll(5);
                    Roll(5);
                    Roll(6);

                    void Roll(int seed)
                    {
                        System.Random dice = new System.Random(seed);
                        int first = dice.Next(1, 7);
                        int second = dice.Next(1, 7);
                        int third = dice.Next(1, 7);
                        Console.WriteLine($"Seed {seed}: {first}, {second}, {third}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.2.e3",
                Tier = ExerciseTier.Core,
                Title = "The treasury's seed",
                Prompt = """
                    Write a program with two game objects. `Game Seed` holds a script `GameSeed` with a public int `Seed` of 77; its Awake starts Unity's Random from it and logs it. `Treasury` holds a script `Treasury` whose Start fills three chests with 10 to 50 gold each, using `Random.Range`:

                    ```text
                    Seed 77.
                    Chest 1 holds 49 gold.
                    Chest 2 holds 26 gold.
                    Chest 3 holds 34 gold.
                    ```
                    """,
                ExpectedOutput = "Seed 77.\nChest 1 holds 49 gold.\nChest 2 holds 26 gold.\nChest 3 holds 34 gold.",
                MustContain = ["void Awake()", "Random.InitState(Seed)", "Random.Range(10, 51)"],
                MustNotContain = ["49 gold", "Random.InitState(77)"],
                Hint = "Awake runs as soon as GameSeed is added, before any Start, so the treasury's rolls come after the seed. The top of an int Range is left out.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Game Seed").AddComponent<GameSeed>();
                    new GameObject("Treasury").AddComponent<Treasury>();
                    Application.Run();

                    public class GameSeed : MonoBehaviour
                    {
                        public int Seed = 77;

                        void Awake()
                        {
                            Random.InitState(Seed);
                            Debug.Log($"Seed {Seed}.");
                        }
                    }

                    public class Treasury : MonoBehaviour
                    {
                        void Start()
                        {
                            for (int chest = 1; chest <= 3; chest++)
                            {
                                Debug.Log($"Chest {chest} holds {Random.Range(10, 51)} gold.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Hand the seed in",
                Prompt = """
                    This Fight hides its seed inside, so it can only ever play one fight. Give it an int parameter `seed`, start its generator from that, and call it with 1234 and then 99, so it prints:

                    ```text
                    Seed 1234, round 1: Ayla strikes for 3. The wolf has 9 health.
                    Seed 1234, round 2: Ayla strikes for 6. The wolf has 3 health.
                    Seed 1234, round 3: Ayla strikes for 3. The wolf has 0 health.
                    Seed 99, round 1: Ayla strikes for 4. The wolf has 8 health.
                    Seed 99, round 2: Ayla strikes for 6. The wolf has 2 health.
                    Seed 99, round 3: Ayla strikes for 6. The wolf has 0 health.
                    ```
                    """,
                StarterCode = """
                    Fight();
                    Fight();

                    void Fight()
                    {
                        System.Random dice = new System.Random(1234);
                        int wolfHealth = 12;
                        int round = 0;
                        while (wolfHealth > 0)
                        {
                            round++;
                            int blow = dice.Next(2, 7);
                            wolfHealth = Math.Max(wolfHealth - blow, 0);
                            Console.WriteLine($"Seed 1234, round {round}: Ayla strikes for {blow}. The wolf has {wolfHealth} health.");
                        }
                    }
                    """,
                ExpectedOutput = "Seed 1234, round 1: Ayla strikes for 3. The wolf has 9 health.\nSeed 1234, round 2: Ayla strikes for 6. The wolf has 3 health.\nSeed 1234, round 3: Ayla strikes for 3. The wolf has 0 health.\nSeed 99, round 1: Ayla strikes for 4. The wolf has 8 health.\nSeed 99, round 2: Ayla strikes for 6. The wolf has 2 health.\nSeed 99, round 3: Ayla strikes for 6. The wolf has 0 health.",
                MustContain = ["void Fight(int seed)", "new System.Random(seed)", "Seed {seed}", "Fight(99);"],
                MustNotContain = ["new System.Random(1234)", "Seed 1234,"],
                Hint = "Three changes: the parameter, the generator made from it, and the log line showing it with {seed}. Then the calls hand in 1234 and 99.",
                Solution = """
                    Fight(1234);
                    Fight(99);

                    void Fight(int seed)
                    {
                        System.Random dice = new System.Random(seed);
                        int wolfHealth = 12;
                        int round = 0;
                        while (wolfHealth > 0)
                        {
                            round++;
                            int blow = dice.Next(2, 7);
                            wolfHealth = Math.Max(wolfHealth - blow, 0);
                            Console.WriteLine($"Seed {seed}, round {round}: Ayla strikes for {blow}. The wolf has {wolfHealth} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: bites from a seed",
                Prompt = """
                    Without looking back, write a plain program with a method `Bites(int seed)` that starts .NET's generator from the seed and rolls three wolf bites from 3 to 6, printed on one line. Call it with 7, then 8, then 7 again:

                    ```text
                    Seed 7: 4 6 5
                    Seed 8: 6 3 4
                    Seed 7: 4 6 5
                    ```
                    """,
                ExpectedOutput = "Seed 7: 4 6 5\nSeed 8: 6 3 4\nSeed 7: 4 6 5",
                MustContain = ["void Bites(int seed)", "new System.Random(seed)", ".Next(3, 7)"],
                MustNotContain = ["Sharpen.Engine", "4 6 5"],
                Hint = "One generator per call, made from the seed before the first bite. The bite's top, 6, means Next's top is 7.",
                Solution = """
                    Bites(7);
                    Bites(8);
                    Bites(7);

                    void Bites(int seed)
                    {
                        System.Random dice = new System.Random(seed);
                        int first = dice.Next(3, 7);
                        int second = dice.Next(3, 7);
                        int third = dice.Next(3, 7);
                        Console.WriteLine($"Seed {seed}: {first} {second} {third}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Play it back",
                Prompt = """
                    A seed and the player's choices are a whole fight. Write a plain program with a method `Play(int seed, string[] choices)`. It starts .NET's generator from the seed; the wolf has 15 health. For each choice in order:

                    1. `"attack"`: Ayla's blow is `Next(3, 9)`, never taking the wolf below 0. Anything else: she raises her shield.
                    2. If the wolf is at 0, print that it falls, and stop.
                    3. Otherwise the wolf bites for `Next(2, 6)`, halved with integer division if Ayla raised her shield.

                    Play seed 5 with attack, defend, attack, attack, then print `Played back:` and play it again:

                    ```text
                    Ayla attacks for 5. The wolf has 10 health.
                    The wolf bites for 3.
                    Ayla raises her shield.
                    The wolf bites for 1.
                    Ayla attacks for 6. The wolf has 4 health.
                    The wolf bites for 3.
                    Ayla attacks for 8. The wolf has 0 health.
                    The wolf falls.
                    Played back:
                    Ayla attacks for 5. The wolf has 10 health.
                    The wolf bites for 3.
                    Ayla raises her shield.
                    The wolf bites for 1.
                    Ayla attacks for 6. The wolf has 4 health.
                    The wolf bites for 3.
                    Ayla attacks for 8. The wolf has 0 health.
                    The wolf falls.
                    ```
                    """,
                ExpectedOutput = "Ayla attacks for 5. The wolf has 10 health.\nThe wolf bites for 3.\nAyla raises her shield.\nThe wolf bites for 1.\nAyla attacks for 6. The wolf has 4 health.\nThe wolf bites for 3.\nAyla attacks for 8. The wolf has 0 health.\nThe wolf falls.\nPlayed back:\nAyla attacks for 5. The wolf has 10 health.\nThe wolf bites for 3.\nAyla raises her shield.\nThe wolf bites for 1.\nAyla attacks for 6. The wolf has 4 health.\nThe wolf bites for 3.\nAyla attacks for 8. The wolf has 0 health.\nThe wolf falls.",
                MustContain = ["void Play(int seed, string[] choices)", "new System.Random(seed)", ".Next(3, 9)", ".Next(2, 6)"],
                MustNotContain = ["attacks for 5", "Sharpen.Engine"],
                Hint = "A foreach over the choices. The bite is rolled whatever Ayla chose, so the generator moves on the same way each time; only its size changes with the shield. return ends Play when the wolf falls.",
                Solution = """
                    string[] plan = ["attack", "defend", "attack", "attack"];
                    Play(5, plan);
                    Console.WriteLine("Played back:");
                    Play(5, plan);

                    void Play(int seed, string[] choices)
                    {
                        System.Random dice = new System.Random(seed);
                        int wolfHealth = 15;
                        foreach (string choice in choices)
                        {
                            if (choice == "attack")
                            {
                                int blow = dice.Next(3, 9);
                                wolfHealth = Math.Max(wolfHealth - blow, 0);
                                Console.WriteLine($"Ayla attacks for {blow}. The wolf has {wolfHealth} health.");
                            }
                            else
                            {
                                Console.WriteLine("Ayla raises her shield.");
                            }

                            if (wolfHealth == 0)
                            {
                                Console.WriteLine("The wolf falls.");
                                return;
                            }

                            int bite = dice.Next(2, 6);
                            if (choice != "attack")
                            {
                                bite /= 2;
                            }

                            Console.WriteLine($"The wolf bites for {bite}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The seed goes in the save",
                Prompt = """
                    Write a plain program that saves its seed and plays the run back from the save. It writes the seed 4242 to `save.txt` with `File.WriteAllText`, then rolls three wolf bites from 3 to 6 from that seed. Then it reads the file back with `File.ReadAllText`, parses the seed, and rolls the bites again from the loaded seed:

                    ```text
                    Saved seed 4242.
                    Bites: 6 4 6
                    Loaded seed 4242.
                    Bites: 6 4 6
                    ```

                    Write a method `Bites(int seed)` for the rolling, so both runs use the same code.
                    """,
                ExpectedOutput = "Saved seed 4242.\nBites: 6 4 6\nLoaded seed 4242.\nBites: 6 4 6",
                MustContain = ["File.WriteAllText(\"save.txt\"", "File.ReadAllText(\"save.txt\")", "int.Parse(", "void Bites(int seed)"],
                MustNotContain = ["6 4 6", "Sharpen.Engine"],
                Hint = "Write the seed's ToString() to the file. Reading gives the text back, and int.Parse turns it into the seed again.",
                Solution = """
                    int saved = 4242;
                    File.WriteAllText("save.txt", saved.ToString());
                    Console.WriteLine($"Saved seed {saved}.");
                    Bites(saved);

                    int loaded = int.Parse(File.ReadAllText("save.txt"));
                    Console.WriteLine($"Loaded seed {loaded}.");
                    Bites(loaded);

                    void Bites(int seed)
                    {
                        System.Random dice = new System.Random(seed);
                        int first = dice.Next(3, 7);
                        int second = dice.Next(3, 7);
                        int third = dice.Next(3, 7);
                        Console.WriteLine($"Bites: {first} {second} {third}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Today's dungeon",
                Prompt = """
                    A daily dungeon is the same for everyone on the same day, because its seed is made from the date. Write a plain program with a method `Dungeon(DateOnly day)`. Its seed is the year times 1000, plus the day's number in its year: `day.Year * 1000 + day.DayOfYear`, where DayOfYear runs from 1 on the first of January. It prints the date and seed, then three rooms. For each room, roll the monster first, as an index into this array with `Next(monsters.Length)`, then the gold, from 5 to 20:

                    ```
                    string[] monsters = ["a cave rat", "a grey wolf", "a bandit", "a giant spider"];
                    ```

                    Show 11 December 2026, then the day after:

                    ```text
                    Dungeon for 2026-12-11, seed 2026345:
                    Room 1: a bandit guards 7 gold.
                    Room 2: a bandit guards 14 gold.
                    Room 3: a cave rat guards 5 gold.
                    Dungeon for 2026-12-12, seed 2026346:
                    Room 1: a cave rat guards 12 gold.
                    Room 2: a grey wolf guards 17 gold.
                    Room 3: a bandit guards 19 gold.
                    ```

                    Show the date with the format `yyyy-MM-dd`, as in lesson 1.17.1.
                    """,
                ExpectedOutput = "Dungeon for 2026-12-11, seed 2026345:\nRoom 1: a bandit guards 7 gold.\nRoom 2: a bandit guards 14 gold.\nRoom 3: a cave rat guards 5 gold.\nDungeon for 2026-12-12, seed 2026346:\nRoom 1: a cave rat guards 12 gold.\nRoom 2: a grey wolf guards 17 gold.\nRoom 3: a bandit guards 19 gold.",
                MustContain = ["void Dungeon(DateOnly day)", "day.Year * 1000 + day.DayOfYear", "new System.Random(seed)", ".Next(monsters.Length)", ".Next(5, 21)"],
                MustNotContain = ["2026345", "Sharpen.Engine"],
                Hint = "Work the seed out first, print it, then make the generator from it. Inside the loop, roll the index, then the gold, in that order. `day.AddDays(1)` gives the day after.",
                Solution = """
                    DateOnly today = new DateOnly(2026, 12, 11);
                    Dungeon(today);
                    Dungeon(today.AddDays(1));

                    void Dungeon(DateOnly day)
                    {
                        string[] monsters = ["a cave rat", "a grey wolf", "a bandit", "a giant spider"];
                        int seed = day.Year * 1000 + day.DayOfYear;
                        Console.WriteLine($"Dungeon for {day:yyyy-MM-dd}, seed {seed}:");
                        System.Random dice = new System.Random(seed);
                        for (int room = 1; room <= 3; room++)
                        {
                            string monster = monsters[dice.Next(monsters.Length)];
                            int gold = dice.Next(5, 21);
                            Console.WriteLine($"Room {room}: {monster} guards {gold} gold.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.2.2.pc1",
                Title = "A seed in the Inspector",
                Steps = """
                    1. Open Practice and the Randomness scene from lesson 6.2.1.
                    2. In Assets/Scripts/Game, make two MonoBehaviour Scripts, GameSeed and WolfPack, and replace everything in each with its code below. GameSeed's seed is set in the Inspector; 0 means pick a new seed, and log it. Neither file says `using System;`, so Random is Unity's without an alias, and .NET's is written in full.
                    3. Click Grey Wolf. In its Inspector, open the WolfBites component's menu (the three dots at its top right), choose Remove Component, and add WolfPack instead.
                    4. In the Hierarchy, make an empty game object called Game Seed, and add GameSeed to it. Save the scene.
                    5. Press Play, read the Console, and stop. Press Play again.
                    6. Click Game Seed, set Seed to 7 in its Inspector, and press Play twice more.
                    7. Set Seed to 0 and press Play twice. Copy the seed the second Play logged into the Seed box, and press Play once more.

                    ```
                    using UnityEngine;

                    public class GameSeed : MonoBehaviour
                    {
                        [SerializeField] private int _seed = 2026;

                        void Awake()
                        {
                            int seed = _seed != 0 ? _seed : new System.Random().Next(1, int.MaxValue);
                            Random.InitState(seed);
                            Debug.Log($"Seed {seed}. Put it in any bug report.");
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class WolfPack : MonoBehaviour
                    {
                        void Start()
                        {
                            for (int bite = 1; bite <= 3; bite++)
                            {
                                Debug.Log($"Bite {bite}: the wolf bites for {Random.Range(3, 7)}.");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The first two Plays both log `Seed 2026. Put it in any bug report.` and then the same three bites. With Seed 7, the bites change, and both Plays agree. With Seed 0, each Play logs a different seed, such as `Seed 1484137022. Put it in any bug report.`, and different bites; and once that seed is typed into the Seed box, the next Play logs it again with exactly that run's bites.
                    """,
                Troubleshooting = """
                    - The bites change every Play even with a seed set: WolfBites is still on Grey Wolf, or another script calls InitState. Only GameSeed should.
                    - Every Play logs `Seed 0`: the line that picks a new seed is missing; copy GameSeed again.
                    - The Inspector has no Seed box: the field needs [SerializeField], and the script must have compiled with no red errors in the Console.
                    - The bites come before the seed line: GameSeed's InitState is in Start instead of Awake.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.2.2.d1",
                Prompt = """
                    Two wolves share a den, but they always bite for exactly the same amounts: both bite 5, then 3. Each wolf starts Unity's Random again in its own Start. Start it once instead, from a `GameSeed` script's Awake with a public int `Seed` of 42, added first, and take InitState out of Wolf, so it prints:

                    ```text
                    Grey Wolf bites for 5.
                    Grey Wolf bites for 3.
                    Old Wolf bites for 3.
                    Old Wolf bites for 5.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Grey Wolf").AddComponent<Wolf>();
                    new GameObject("Old Wolf").AddComponent<Wolf>();
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        void Start()
                        {
                            Random.InitState(42);
                            for (int bite = 1; bite <= 2; bite++)
                            {
                                Debug.Log($"{name} bites for {Random.Range(3, 7)}.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Grey Wolf bites for 5.\nGrey Wolf bites for 3.\nOld Wolf bites for 3.\nOld Wolf bites for 5.",
                Hint = "Unity's Random is shared by every script. Each InitState sends it back to the start of 42's numbers.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Game Seed").AddComponent<GameSeed>();
                    new GameObject("Grey Wolf").AddComponent<Wolf>();
                    new GameObject("Old Wolf").AddComponent<Wolf>();
                    Application.Run();

                    public class GameSeed : MonoBehaviour
                    {
                        public int Seed = 42;

                        void Awake()
                        {
                            Random.InitState(Seed);
                        }
                    }

                    public class Wolf : MonoBehaviour
                    {
                        void Start()
                        {
                            for (int bite = 1; bite <= 2; bite++)
                            {
                                Debug.Log($"{name} bites for {Random.Range(3, 7)}.");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a random seed?",
                null,
                ["The number a generator starts from: the same seed gives the same numbers in the same order", "The first number a generator gives", "A number that makes a generator truly random", "How many numbers a generator can give"],
                0,
                "The seed picks where the generator starts. From the same place, the same numbers follow."),
            new QuizQuestion(
                "A player's bug report says seed 4817. What do you need to see their fight again?",
                null,
                ["A generator started from 4817, making the same calls in the same order as their game did", "Any generator started from 4817, whatever it rolls", "Their phone", "Nothing: random fights can't be repeated"],
                0,
                "Same seed and same calls give the same run. Change the calls, and the numbers land in different places."),
            new QuizQuestion(
                "Where should a Unity game start Unity's Random from its seed?",
                null,
                ["Once, in one script's Awake, before anything rolls in Start", "In every script that rolls, in its Start", "In Update, every frame", "Nowhere: Unity seeds it from the scene's name"],
                0,
                "Awake runs before any Start, so everything rolls from the seed. Starting it again in each script makes them all roll the same numbers."),
            new QuizQuestion(
                "Why must a game log its seed itself?",
                null,
                ["Unity's Random can't tell you its seed once it's set, so a seed nobody wrote down is lost", "Because the Console window deletes it", "Because seeds change every frame", "Because System.Random forgets its seed after the first roll"],
                0,
                "Unity's manual says the seed can't be read back. Keep it in your own variable, and put it in the log and the save."),
            new QuizQuestion(
                "A new version of the game adds a weather roll before each bite. What happens to an old seed's fight?",
                null,
                ["Its bites change: the weather takes numbers the bites used to get", "Nothing: the seed is the same", "The game refuses the old seed", "Only the weather changes"],
                0,
                "The same seed gives the same numbers, but the new roll takes some of them. Lesson 6.2.3 gives each system its own generator to stop this."),
        ],
        RecapCards =
        [
            new RecapCard("6.2.2.c1", "What is a random seed?", "The number a random number generator starts from. The same seed gives the same numbers in the same order, every time."),
            new RecapCard("6.2.2.c2", "What do you need to run a random fight again exactly?", "Its seed, and the same calls in the same order, such as the same player choices."),
            new RecapCard("6.2.2.c3", "Where does a Unity game start its Random from the seed?", "Once, in one script's Awake, such as GameSeed's, so every Start rolls from it."),
            new RecapCard("6.2.2.c4", "How does a new game pick a seed, and what must it do with it?", "Ask a generator with no seed for a number, then log it and save it before anything rolls."),
        ],
    };

    private static LessonContent AGeneratorForEachSystem() => new()
    {
        LessonId = "6.2.3",
        Concept = """
            Lesson 6.2.2 ended with a problem: add a weather roll, and every bite after it changes. One generator ties every system together, because each roll takes the next number. The answer is a generator for each system: one System.Random for combat, one for loot, one for the weather, each started from the game's seed. Then the weather can roll as often as it likes, and the fight's numbers don't move.

            **Why you'd want it.** Emberfall will grow for years. A new line of flavour text that rolls to pick its words, a second weather roll for fog, a festival that rolls for a guest: each change would shift every fight and every drop after it. Old seeds would stop replaying bug reports, and every test of a fight would need new numbers. Unity's Random is worse still: it's shared by every script in the game, so a torch's flicker in one corner changes a wolf's bite in another.

            Think of three dice cups on a tavern table: one for the fight, one for the loot, one for the weather. However often someone shakes the weather cup, the fight cup's dice don't change.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            GameDice dice = new GameDice(2026);
            for (int round = 1; round <= 3; round++)
            {
                string weather = dice.Weather.Next(2) == 0 ? "rain" : "sun";
                int bite = dice.Combat.Next(3, 7);
                Console.WriteLine($"Round {round}: {weather}, and the wolf bites for {bite}.");
            }

            Console.WriteLine($"The wolf leaves {dice.Loot.Next(1, 4)} pelts.");

            namespace Emberfall.Rules
            {
                public class GameDice
                {
                    public GameDice(int seed)
                    {
                        System.Random seeds = new System.Random(seed);
                        Combat = new System.Random(seeds.Next());
                        Loot = new System.Random(seeds.Next());
                        Weather = new System.Random(seeds.Next());
                    }

                    public System.Random Combat { get; }

                    public System.Random Loot { get; }

                    public System.Random Weather { get; }
                }
            }
            ```

            ```text
            Round 1: sun, and the wolf bites for 5.
            Round 2: rain, and the wolf bites for 3.
            Round 3: sun, and the wolf bites for 4.
            The wolf leaves 3 pelts.
            ```

            **Piece by piece:**

            - GameDice is a rule, in Emberfall.Rules, written in C# 9 like unit 6.1's, so the same file works in Unity.
            - `seeds` is a generator with one job: it turns the game's one seed into a seed for each system. It's asked in a fixed order, Combat, then Loot, then Weather, so each system's seed depends only on the game's seed.
            - Each system gets a System.Random of its own, made once, here, and kept in a read-only property (lesson 2.3.4).
            - The weather rolls only `dice.Weather`, and the bites only `dice.Combat`. Take the weather line out, and the bites and the pelts stay exactly the same.

            **Real dice, at last.** Lesson 2.19.5 gave fights an interface, IDice, so the dice could be swapped, and units 4.3 to 4.5 loaded them for tests, promising real ones in this unit. Here they are: a die with sides, rolling from a system's generator.

            ```
            public class RandomDice : IDice
            {
                private readonly int _sides;
                private readonly System.Random _random;

                public RandomDice(int sides, System.Random random)
                {
                    if (sides < 2)
                    {
                        throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                    }

                    _sides = sides;
                    _random = random;
                }

                public int Roll() => _random.Next(1, _sides + 1);
            }
            ```

            RandomDice is handed its generator, like any dependency (lesson 4.5.2): it doesn't choose which system it rolls for. The composition root does: `new RandomDice(4, dice.Combat)` is a four-sided die for combat. A fight that asks for an IDice can't tell RandomDice from LoadedDice, which is the whole point: the game hands in real dice, a test hands in loaded ones, and the fight's code never changes.

            **The rules:**

            1. One generator for each system that rolls, made once at the start of the run.
            2. Make their seeds from the game's seed, in a fixed order. A new system goes at the end, so the others keep their seeds.
            3. Each system rolls only its own generator.
            4. Dice are handed the generator they roll from; fights are handed dice, as an IDice.
            5. Keep Unity's Random for things that only need to look varied.

            **Common mistakes:**

            - Every system started from the same seed: `new System.Random(seed)` three times. They're three copies of one generator, so a low bite always comes with a small drop.
            - Two systems handed the same generator object. They're one cup again.
            - A new system's seed taken first, before Combat's. Every other system's seed moves, and old seeds stop replaying.
            - `_random.Next(1, _sides)`: the die never rolls its top face.
            """,
        UnderTheHood = """
            **Why a generator for the seeds.** One number goes in, and as many seeds as there are systems come out, each different. The seeds generator is used only here, at the start, so its order never changes. Some games use seed, seed + 1 and seed + 2 instead; either way, what matters is that each system's seed depends only on the game's seed and the system's place in the list.

            **Unity says the same.** Unity's manual explains that its Random is static, so its state is shared by the whole game, and that when several independent generators are needed, System.Random objects are the better choice.

            **Cheap to make, so make them once.** A System.Random is a small object, so a handful costs nothing. What matters is making each one once, at the start of the run, and keeping it. Made again per roll, it starts again from its seed every time.

            **LoadedDice in C# 9.** Lesson 2.19.5's LoadedDice took its rolls through a primary constructor and a collection expression, neither of which Unity 6's C# 9 has. Its constructor now takes `params int[] rolls` (lesson 1.13.5), so `new LoadedDice(6, 2)` loads a 6 and then a 2, in any version of C#.
            """,
        Examples =
        [
            new WorkedExample(
                "Three cups",
                """
                using Emberfall.Rules;

                GameDice dice = new GameDice(2026);
                for (int round = 1; round <= 3; round++)
                {
                    string weather = dice.Weather.Next(2) == 0 ? "rain" : "sun";
                    int bite = dice.Combat.Next(3, 7);
                    Console.WriteLine($"Round {round}: {weather}, and the wolf bites for {bite}.");
                }

                Console.WriteLine($"The wolf leaves {dice.Loot.Next(1, 4)} pelts.");

                namespace Emberfall.Rules
                {
                    public class GameDice
                    {
                        public GameDice(int seed)
                        {
                            System.Random seeds = new System.Random(seed);
                            Combat = new System.Random(seeds.Next());
                            Loot = new System.Random(seeds.Next());
                            Weather = new System.Random(seeds.Next());
                        }

                        public System.Random Combat { get; }

                        public System.Random Loot { get; }

                        public System.Random Weather { get; }
                    }
                }
                """,
                """
                This prints:

                ```text
                Round 1: sun, and the wolf bites for 5.
                Round 2: rain, and the wolf bites for 3.
                Round 3: sun, and the wolf bites for 4.
                The wolf leaves 3 pelts.
                ```

                The constructor asks `seeds` for three numbers and starts a generator from each. Every roll after that goes to the right cup: weather from Weather, bites from Combat, pelts from Loot.

                **Try this:** delete the weather line, and its `{weather}` from the message. The bites are still 5, 3 and 4, and the wolf still leaves 3 pelts. With one shared generator, as in lesson 6.2.2, they'd all have changed.
                """),
            new WorkedExample(
                "Real dice and loaded dice",
                """
                using Emberfall.Rules;

                GameDice dice = new GameDice(2026);
                WolfAttack wild = new WolfAttack(new RandomDice(4, dice.Combat));
                WolfAttack loaded = new WolfAttack(new LoadedDice(4, 1));
                for (int bite = 1; bite <= 3; bite++)
                {
                    Console.WriteLine($"Wild: {wild.Bite()}  Loaded: {loaded.Bite()}");
                }

                namespace Emberfall.Rules
                {
                    public interface IDice
                    {
                        int Roll();
                    }

                    public class RandomDice : IDice
                    {
                        private readonly int _sides;
                        private readonly System.Random _random;

                        public RandomDice(int sides, System.Random random)
                        {
                            if (sides < 2)
                            {
                                throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                            }

                            _sides = sides;
                            _random = random;
                        }

                        public int Roll() => _random.Next(1, _sides + 1);
                    }

                    public class LoadedDice : IDice
                    {
                        private readonly int[] _rolls;
                        private int _next;

                        public LoadedDice(params int[] rolls)
                        {
                            if (rolls.Length == 0)
                            {
                                throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                            }

                            _rolls = rolls;
                        }

                        public int Roll()
                        {
                            int roll = _rolls[_next];
                            _next = (_next + 1) % _rolls.Length;
                            return roll;
                        }
                    }

                    public class WolfAttack
                    {
                        private readonly IDice _dice;

                        public WolfAttack(IDice dice)
                        {
                            _dice = dice;
                        }

                        public string Bite() => $"bites for {_dice.Roll() + 2}";
                    }

                    public class GameDice
                    {
                        public GameDice(int seed)
                        {
                            System.Random seeds = new System.Random(seed);
                            Combat = new System.Random(seeds.Next());
                            Loot = new System.Random(seeds.Next());
                            Weather = new System.Random(seeds.Next());
                        }

                        public System.Random Combat { get; }

                        public System.Random Loot { get; }

                        public System.Random Weather { get; }
                    }
                }
                """,
                """
                This prints:

                ```text
                Wild: bites for 5  Loaded: bites for 6
                Wild: bites for 3  Loaded: bites for 3
                Wild: bites for 4  Loaded: bites for 6
                ```

                The wolf's bite is a four-sided die plus 2. WolfAttack only knows it has an IDice. The first one is real, rolling from the combat generator; the second is loaded with 4 and then 1, round and round, so its bites are always 6, 3, 6.

                The first three lines are the composition root: the only place that knows which dice are which.

                **Try this:** load the second wolf with `new LoadedDice(1)`. Every one of its bites is 3, the least a four-sided die plus 2 can do: exactly what a test of the weakest bite needs.
                """),
            new WorkedExample(
                "The weather can't touch the fight",
                """
                using Emberfall.Rules;

                Night(true);
                Night(false);

                void Night(bool withWeather)
                {
                    GameDice dice = new GameDice(2026);
                    Console.WriteLine(withWeather ? "With weather:" : "Without weather:");
                    for (int round = 1; round <= 3; round++)
                    {
                        if (withWeather)
                        {
                            Console.WriteLine($"  The sky: {(dice.Weather.Next(2) == 0 ? "rain" : "sun")}.");
                        }

                        Console.WriteLine($"  The wolf bites for {dice.Combat.Next(3, 7)}.");
                    }
                }

                namespace Emberfall.Rules
                {
                    public class GameDice
                    {
                        public GameDice(int seed)
                        {
                            System.Random seeds = new System.Random(seed);
                            Combat = new System.Random(seeds.Next());
                            Loot = new System.Random(seeds.Next());
                            Weather = new System.Random(seeds.Next());
                        }

                        public System.Random Combat { get; }

                        public System.Random Loot { get; }

                        public System.Random Weather { get; }
                    }
                }
                """,
                """
                This prints:

                ```text
                With weather:
                  The sky: sun.
                  The wolf bites for 5.
                  The sky: rain.
                  The wolf bites for 3.
                  The sky: sun.
                  The wolf bites for 4.
                Without weather:
                  The wolf bites for 5.
                  The wolf bites for 3.
                  The wolf bites for 4.
                ```

                This is lesson 6.2.2's version 1 and version 2 again, with the fix. Both nights start GameDice from 2026. One rolls the weather and one doesn't, and the bites are the same: the weather has a cup of its own.

                **Try this:** roll the sky from `dice.Combat` instead. The two nights' bites stop agreeing, just as they did in lesson 6.2.2.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                System.Random combat = new System.Random(2026);
                System.Random loot = new System.Random(2026);
                for (int round = 1; round <= 3; round++)
                {
                    Console.WriteLine($"Bite {combat.Next(3, 7)}, pelts {loot.Next(1, 4)}");
                }
                """,
                "What's wrong with these two systems?",
                ["Both start from the same seed, so they're copies: a low bite always comes with few pelts", "Nothing: they're two generators, so they're independent", "The loot generator never rolls 3", "Two generators can't share a seed, so it throws"],
                0,
                "Same seed, same numbers: the two cups hold the same dice. It prints bite 3 with 1 pelt, 4 with 1, and 6 with 3. Each system needs a seed of its own."),
            new PredictQuestion(
                """
                GameDice dice = new GameDice(2026);
                IDice d6 = new RandomDice(6, dice.Loot);
                Console.WriteLine(d6.Roll() >= 1 && d6.Roll() <= 6);
                """,
                "What does it print?",
                ["True: RandomDice's Next(1, 7) rolls 1 to 6", "False: a die can roll 0", "It depends on the seed", "It doesn't compile: IDice has no constructor"],
                0,
                "Each Roll is `Next(1, _sides + 1)`, so always from 1 to 6, whatever the seed. The two rolls are different rolls, but both pass."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.2.3.e1",
                Tier = ExerciseTier.Core,
                Title = "A fourth cup",
                Prompt = """
                    This is the lesson's first program. Give GameDice a fourth generator, `Treasure`, made after Weather, and use it at the end to roll the coins the wolf was guarding, from 5 to 15. Everything else stays as it was:

                    ```text
                    Round 1: sun, and the wolf bites for 5.
                    Round 2: rain, and the wolf bites for 3.
                    Round 3: sun, and the wolf bites for 4.
                    The wolf leaves 3 pelts.
                    It was guarding 11 coins.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    GameDice dice = new GameDice(2026);
                    for (int round = 1; round <= 3; round++)
                    {
                        string weather = dice.Weather.Next(2) == 0 ? "rain" : "sun";
                        int bite = dice.Combat.Next(3, 7);
                        Console.WriteLine($"Round {round}: {weather}, and the wolf bites for {bite}.");
                    }

                    Console.WriteLine($"The wolf leaves {dice.Loot.Next(1, 4)} pelts.");

                    namespace Emberfall.Rules
                    {
                        public class GameDice
                        {
                            public GameDice(int seed)
                            {
                                System.Random seeds = new System.Random(seed);
                                Combat = new System.Random(seeds.Next());
                                Loot = new System.Random(seeds.Next());
                                Weather = new System.Random(seeds.Next());
                            }

                            public System.Random Combat { get; }

                            public System.Random Loot { get; }

                            public System.Random Weather { get; }
                        }
                    }
                    """,
                ExpectedOutput = "Round 1: sun, and the wolf bites for 5.\nRound 2: rain, and the wolf bites for 3.\nRound 3: sun, and the wolf bites for 4.\nThe wolf leaves 3 pelts.\nIt was guarding 11 coins.",
                MustContain = ["public System.Random Treasure { get; }", "Treasure = new System.Random(seeds.Next());", "dice.Treasure.Next(5, 16)"],
                MustNotContain = ["11 coins"],
                Hint = "Add the property, then one more line in the constructor, after Weather's, so the other three keep their seeds.",
                Solution = """
                    using Emberfall.Rules;

                    GameDice dice = new GameDice(2026);
                    for (int round = 1; round <= 3; round++)
                    {
                        string weather = dice.Weather.Next(2) == 0 ? "rain" : "sun";
                        int bite = dice.Combat.Next(3, 7);
                        Console.WriteLine($"Round {round}: {weather}, and the wolf bites for {bite}.");
                    }

                    Console.WriteLine($"The wolf leaves {dice.Loot.Next(1, 4)} pelts.");
                    Console.WriteLine($"It was guarding {dice.Treasure.Next(5, 16)} coins.");

                    namespace Emberfall.Rules
                    {
                        public class GameDice
                        {
                            public GameDice(int seed)
                            {
                                System.Random seeds = new System.Random(seed);
                                Combat = new System.Random(seeds.Next());
                                Loot = new System.Random(seeds.Next());
                                Weather = new System.Random(seeds.Next());
                                Treasure = new System.Random(seeds.Next());
                            }

                            public System.Random Combat { get; }

                            public System.Random Loot { get; }

                            public System.Random Weather { get; }

                            public System.Random Treasure { get; }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Two cups from one seed",
                Prompt = """
                    Write a rule `GameDice` in namespace Emberfall.Rules, with only two generators, `Combat` and then `Loot`, their seeds taken in that order from a generator started from the game's seed. Make one from seed 31, roll three wolf bites from 3 to 6 with Combat, then two drops of 1 to 3 pelts with Loot:

                    ```text
                    Bites: 3 6 4
                    Pelts: 2 1
                    ```
                    """,
                ExpectedOutput = "Bites: 3 6 4\nPelts: 2 1",
                MustContain = ["namespace Emberfall.Rules", "new System.Random(seeds.Next())", "new GameDice(31)", "dice.Combat.Next(3, 7)", "dice.Loot.Next(1, 4)"],
                MustNotContain = ["Sharpen.Engine", "3 6 4"],
                Hint = "Copy the shape of the lesson's GameDice with one generator fewer. Roll the bites into three variables, or a list, then print them.",
                Solution = """
                    using Emberfall.Rules;

                    GameDice dice = new GameDice(31);
                    int first = dice.Combat.Next(3, 7);
                    int second = dice.Combat.Next(3, 7);
                    int third = dice.Combat.Next(3, 7);
                    Console.WriteLine($"Bites: {first} {second} {third}");
                    int drop = dice.Loot.Next(1, 4);
                    int nextDrop = dice.Loot.Next(1, 4);
                    Console.WriteLine($"Pelts: {drop} {nextDrop}");

                    namespace Emberfall.Rules
                    {
                        public class GameDice
                        {
                            public GameDice(int seed)
                            {
                                System.Random seeds = new System.Random(seed);
                                Combat = new System.Random(seeds.Next());
                                Loot = new System.Random(seeds.Next());
                            }

                            public System.Random Combat { get; }

                            public System.Random Loot { get; }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.3.e3",
                Tier = ExerciseTier.Core,
                Title = "An eight-sided die",
                Prompt = """
                    Write the interface `IDice` and the class `RandomDice` from the lesson in namespace Emberfall.Rules, with RandomDice refusing fewer than 2 sides. Make an eight-sided RandomDice rolling from `new System.Random(9)`, and roll it three times, using it only through an IDice variable:

                    ```text
                    d8: 4
                    d8: 4
                    d8: 1
                    ```
                    """,
                ExpectedOutput = "d8: 4\nd8: 4\nd8: 1",
                MustContain = ["public interface IDice", "public class RandomDice : IDice", "IDice d8 = new RandomDice(8, new System.Random(9));", "_random.Next(1, _sides + 1)"],
                MustNotContain = ["d8: 4"],
                Hint = "RandomDice keeps the sides and the generator it's handed in readonly fields. Roll is one line: Next from 1, with the top one past the number of sides.",
                Solution = """
                    using Emberfall.Rules;

                    IDice d8 = new RandomDice(8, new System.Random(9));
                    for (int roll = 1; roll <= 3; roll++)
                    {
                        Console.WriteLine($"d8: {d8.Roll()}");
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The promised line",
                Prompt = """
                    Units 4.3 to 4.5 promised that real dice would change one line. Here's a fight with loaded dice. Change only the first line, so the fight gets a six-sided RandomDice rolling from `new System.Random(4)`:

                    ```text
                    Rolled 5: 15 damage.
                    Rolled 6: 20 damage.
                    Rolled 4: 14 damage.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Fight fight = new Fight(new LoadedDice(6, 2));
                    Console.WriteLine(fight.Blow(10));
                    Console.WriteLine(fight.Blow(10));
                    Console.WriteLine(fight.Blow(10));

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class LoadedDice : IDice
                        {
                            private readonly int[] _rolls;
                            private int _next;

                            public LoadedDice(params int[] rolls)
                            {
                                if (rolls.Length == 0)
                                {
                                    throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                                }

                                _rolls = rolls;
                            }

                            public int Roll()
                            {
                                int roll = _rolls[_next];
                                _next = (_next + 1) % _rolls.Length;
                                return roll;
                            }
                        }

                        public class Fight
                        {
                            private readonly IDice _dice;

                            public Fight(IDice dice)
                            {
                                _dice = dice;
                            }

                            public string Blow(int attack)
                            {
                                int roll = _dice.Roll();
                                int damage = roll == 6 ? attack * 2 : attack + roll;
                                return $"Rolled {roll}: {damage} damage.";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Rolled 5: 15 damage.\nRolled 6: 20 damage.\nRolled 4: 14 damage.",
                MustContain = ["new Fight(new RandomDice(6, new System.Random(4)))"],
                MustNotContain = ["new Fight(new LoadedDice"],
                Hint = "The composition root is the first line. Fight itself asks for an IDice, so it takes RandomDice without a change.",
                Solution = """
                    using Emberfall.Rules;

                    Fight fight = new Fight(new RandomDice(6, new System.Random(4)));
                    Console.WriteLine(fight.Blow(10));
                    Console.WriteLine(fight.Blow(10));
                    Console.WriteLine(fight.Blow(10));

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class LoadedDice : IDice
                        {
                            private readonly int[] _rolls;
                            private int _next;

                            public LoadedDice(params int[] rolls)
                            {
                                if (rolls.Length == 0)
                                {
                                    throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                                }

                                _rolls = rolls;
                            }

                            public int Roll()
                            {
                                int roll = _rolls[_next];
                                _next = (_next + 1) % _rolls.Length;
                                return roll;
                            }
                        }

                        public class Fight
                        {
                            private readonly IDice _dice;

                            public Fight(IDice dice)
                            {
                                _dice = dice;
                            }

                            public string Blow(int attack)
                            {
                                int roll = _dice.Roll();
                                int damage = roll == 6 ? attack * 2 : attack + roll;
                                return $"Rolled {roll}: {damage} damage.";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: both kinds of dice",
                Prompt = """
                    Without looking back, write `IDice`, `RandomDice` and `LoadedDice` in namespace Emberfall.Rules. RandomDice is handed its sides and a System.Random, and refuses fewer than 2 sides; LoadedDice takes its rolls as `params int[]`, refuses none, and goes round them in order. Roll a six-sided RandomDice from `new System.Random(4)` three times, then a LoadedDice holding 6 and 1 three times, both through IDice variables:

                    ```text
                    Random: 5 6 4
                    Loaded: 6 1 6
                    ```
                    """,
                ExpectedOutput = "Random: 5 6 4\nLoaded: 6 1 6",
                MustContain = ["public interface IDice", ": IDice", "params int[] rolls", "% _rolls.Length", "new LoadedDice(6, 1)"],
                MustNotContain = ["5 6 4", "6 1 6"],
                Hint = "LoadedDice keeps its rolls and the index of the next one; Roll gives that roll and moves the index on with %. A method that takes an IDice and prints three rolls saves writing it twice.",
                Solution = """
                    using Emberfall.Rules;

                    Show("Random", new RandomDice(6, new System.Random(4)));
                    Show("Loaded", new LoadedDice(6, 1));

                    void Show(string label, IDice dice)
                    {
                        Console.WriteLine($"{label}: {dice.Roll()} {dice.Roll()} {dice.Roll()}");
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class LoadedDice : IDice
                        {
                            private readonly int[] _rolls;
                            private int _next;

                            public LoadedDice(params int[] rolls)
                            {
                                if (rolls.Length == 0)
                                {
                                    throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                                }

                                _rolls = rolls;
                            }

                            public int Roll()
                            {
                                int roll = _rolls[_next];
                                _next = (_next + 1) % _rolls.Length;
                                return roll;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Separate cups for the night",
                Prompt = """
                    This night's weather and bites share one generator, so the bites change when the weather is rolled. Use the lesson's GameDice instead, with all three generators in the same order, started from 7: the weather from Weather, the bites from Combat. Both nights then bite the same:

                    ```text
                    Without weather:
                    Round 1: the wolf bites for 6.
                    Round 2: the wolf bites for 5.
                    Round 3: the wolf bites for 4.
                    With weather:
                    Round 1: sun.
                    Round 1: the wolf bites for 6.
                    Round 2: sun.
                    Round 2: the wolf bites for 5.
                    Round 3: sun.
                    Round 3: the wolf bites for 4.
                    ```
                    """,
                StarterCode = """
                    Night(false);
                    Night(true);

                    void Night(bool withWeather)
                    {
                        System.Random dice = new System.Random(7);
                        Console.WriteLine(withWeather ? "With weather:" : "Without weather:");
                        for (int round = 1; round <= 3; round++)
                        {
                            if (withWeather)
                            {
                                string weather = dice.Next(2) == 0 ? "rain" : "sun";
                                Console.WriteLine($"Round {round}: {weather}.");
                            }

                            Console.WriteLine($"Round {round}: the wolf bites for {dice.Next(3, 7)}.");
                        }
                    }
                    """,
                ExpectedOutput = "Without weather:\nRound 1: the wolf bites for 6.\nRound 2: the wolf bites for 5.\nRound 3: the wolf bites for 4.\nWith weather:\nRound 1: sun.\nRound 1: the wolf bites for 6.\nRound 2: sun.\nRound 2: the wolf bites for 5.\nRound 3: sun.\nRound 3: the wolf bites for 4.",
                MustContain = ["new GameDice(7)", "dice.Weather.Next(2)", "dice.Combat.Next(3, 7)", "namespace Emberfall.Rules"],
                MustNotContain = ["new System.Random(7)"],
                Hint = "Add the lesson's GameDice in namespace Emberfall.Rules, with `using Emberfall.Rules;` at the top. Then make one GameDice per night, and send each roll to its own cup.",
                Solution = """
                    using Emberfall.Rules;

                    Night(false);
                    Night(true);

                    void Night(bool withWeather)
                    {
                        GameDice dice = new GameDice(7);
                        Console.WriteLine(withWeather ? "With weather:" : "Without weather:");
                        for (int round = 1; round <= 3; round++)
                        {
                            if (withWeather)
                            {
                                string weather = dice.Weather.Next(2) == 0 ? "rain" : "sun";
                                Console.WriteLine($"Round {round}: {weather}.");
                            }

                            Console.WriteLine($"Round {round}: the wolf bites for {dice.Combat.Next(3, 7)}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class GameDice
                        {
                            public GameDice(int seed)
                            {
                                System.Random seeds = new System.Random(seed);
                                Combat = new System.Random(seeds.Next());
                                Loot = new System.Random(seeds.Next());
                                Weather = new System.Random(seeds.Next());
                            }

                            public System.Random Combat { get; }

                            public System.Random Loot { get; }

                            public System.Random Weather { get; }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A dart trap",
                Prompt = """
                    Write `IDice`, `RandomDice` and `LoadedDice` in namespace Emberfall.Rules, as in the lesson, and a rule `DartTrap` that's handed a twenty-sided IDice in its constructor. Its method `Spring(string hero, int nimbleness)` rolls once, adds the nimbleness, and gives back a line: 12 or more dodges the dart.

                    First check it with LoadedDice holding 1 and 20, for Brom with nimbleness 2; then play it with a RandomDice of 20 sides from `new System.Random(13)`, for Ayla with nimbleness 0, three times:

                    ```text
                    Brom rolls 1 + 2: the dart hits.
                    Brom rolls 20 + 2: Brom dodges the dart.
                    Ayla rolls 11 + 0: the dart hits.
                    Ayla rolls 13 + 0: Ayla dodges the dart.
                    Ayla rolls 18 + 0: Ayla dodges the dart.
                    ```
                    """,
                ExpectedOutput = "Brom rolls 1 + 2: the dart hits.\nBrom rolls 20 + 2: Brom dodges the dart.\nAyla rolls 11 + 0: the dart hits.\nAyla rolls 13 + 0: Ayla dodges the dart.\nAyla rolls 18 + 0: Ayla dodges the dart.",
                MustContain = ["public class DartTrap", "public DartTrap(IDice d20)", "public string Spring(string hero, int nimbleness)", "new DartTrap(new LoadedDice(1, 20))", "new RandomDice(20, new System.Random(13))"],
                MustNotContain = ["Ayla rolls 11"],
                Hint = "DartTrap keeps its die in a readonly IDice field. Spring rolls, works out the total, and uses ?: to choose the ending.",
                Solution = """
                    using Emberfall.Rules;

                    DartTrap practice = new DartTrap(new LoadedDice(1, 20));
                    Console.WriteLine(practice.Spring("Brom", 2));
                    Console.WriteLine(practice.Spring("Brom", 2));

                    DartTrap real = new DartTrap(new RandomDice(20, new System.Random(13)));
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        Console.WriteLine(real.Spring("Ayla", 0));
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class LoadedDice : IDice
                        {
                            private readonly int[] _rolls;
                            private int _next;

                            public LoadedDice(params int[] rolls)
                            {
                                if (rolls.Length == 0)
                                {
                                    throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                                }

                                _rolls = rolls;
                            }

                            public int Roll()
                            {
                                int roll = _rolls[_next];
                                _next = (_next + 1) % _rolls.Length;
                                return roll;
                            }
                        }

                        public class DartTrap
                        {
                            private readonly IDice _d20;

                            public DartTrap(IDice d20)
                            {
                                _d20 = d20;
                            }

                            public string Spring(string hero, int nimbleness)
                            {
                                int roll = _d20.Roll();
                                string ending = roll + nimbleness >= 12 ? $"{hero} dodges the dart." : "the dart hits.";
                                return $"{hero} rolls {roll} + {nimbleness}: {ending}";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Fog that changes nothing",
                Prompt = """
                    Write `GameDice` (Combat, Loot and Weather, in that order), `IDice`, `RandomDice` and a `WolfAttack` whose `Bite()` gives back the roll of its IDice plus 2, all in namespace Emberfall.Rules.

                    Then a method `Night(bool withWeather)` makes a GameDice from 2026 and a WolfAttack with a four-sided RandomDice rolling from Combat. For three rounds, if withWeather is true it prints the sky, picked from this array with `Weather.Next(3)`, then the bite. At the end, the wolf leaves 1 to 3 pelts from Loot:

                    ```
                    string[] skies = ["rain", "fog", "clear skies"];
                    ```

                    Run a night with weather, then one without:

                    ```text
                    Round 1: clear skies.
                    Round 1: the wolf bites for 5.
                    Round 2: fog.
                    Round 2: the wolf bites for 3.
                    Round 3: fog.
                    Round 3: the wolf bites for 4.
                    The wolf leaves 3 pelts.
                    Round 1: the wolf bites for 5.
                    Round 2: the wolf bites for 3.
                    Round 3: the wolf bites for 4.
                    The wolf leaves 3 pelts.
                    ```
                    """,
                ExpectedOutput = "Round 1: clear skies.\nRound 1: the wolf bites for 5.\nRound 2: fog.\nRound 2: the wolf bites for 3.\nRound 3: fog.\nRound 3: the wolf bites for 4.\nThe wolf leaves 3 pelts.\nRound 1: the wolf bites for 5.\nRound 2: the wolf bites for 3.\nRound 3: the wolf bites for 4.\nThe wolf leaves 3 pelts.",
                MustContain = ["namespace Emberfall.Rules", "new GameDice(2026)", "new WolfAttack(new RandomDice(4, dice.Combat))", "dice.Weather.Next(3)", "dice.Loot.Next(1, 4)"],
                MustNotContain = ["Sharpen.Engine", "bites for 5"],
                Hint = "Make the dice and the wolf once, before the rounds. Every roll goes to its own system, so the weather's rolls can't move the bites or the pelts.",
                Solution = """
                    using Emberfall.Rules;

                    Night(true);
                    Night(false);

                    void Night(bool withWeather)
                    {
                        string[] skies = ["rain", "fog", "clear skies"];
                        GameDice dice = new GameDice(2026);
                        WolfAttack wolf = new WolfAttack(new RandomDice(4, dice.Combat));
                        for (int round = 1; round <= 3; round++)
                        {
                            if (withWeather)
                            {
                                Console.WriteLine($"Round {round}: {skies[dice.Weather.Next(3)]}.");
                            }

                            Console.WriteLine($"Round {round}: the wolf bites for {wolf.Bite()}.");
                        }

                        Console.WriteLine($"The wolf leaves {dice.Loot.Next(1, 4)} pelts.");
                    }

                    namespace Emberfall.Rules
                    {
                        public class GameDice
                        {
                            public GameDice(int seed)
                            {
                                System.Random seeds = new System.Random(seed);
                                Combat = new System.Random(seeds.Next());
                                Loot = new System.Random(seeds.Next());
                                Weather = new System.Random(seeds.Next());
                            }

                            public System.Random Combat { get; }

                            public System.Random Loot { get; }

                            public System.Random Weather { get; }
                        }

                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class WolfAttack
                        {
                            private readonly IDice _dice;

                            public WolfAttack(IDice dice)
                            {
                                _dice = dice;
                            }

                            public int Bite() => _dice.Roll() + 2;
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.2.3.pc1",
                Title = "Dice in the rules, cups in a script",
                Steps = """
                    1. Open Practice. Click Assets/Scripts/Rules, make a MonoBehaviour Script called Dice, and replace everything in it with the first file below: IDice, RandomDice and LoadedDice, as rules. Make another called GameDice, with the second file.
                    2. Click Assets/Scripts/Game, make a MonoBehaviour Script called WolfDen, and give it the third file. It's the composition root: it makes the cups from its seed and hands the wolf a die rolling from Combat.
                    3. Open the Randomness scene. Click Grey Wolf, remove WolfPack with Remove Component, and add WolfDen. Save the scene.
                    4. Press Play and read the Console window. Stop, set Grey Wolf's Weather Rolls to 0 in its Inspector, and press Play again.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class LoadedDice : IDice
                        {
                            private readonly int[] _rolls;
                            private int _next;

                            public LoadedDice(params int[] rolls)
                            {
                                if (rolls.Length == 0)
                                {
                                    throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                                }

                                _rolls = rolls;
                            }

                            public int Roll()
                            {
                                int roll = _rolls[_next];
                                _next = (_next + 1) % _rolls.Length;
                                return roll;
                            }
                        }
                    }
                    ```

                    ```
                    namespace Emberfall.Rules
                    {
                        public class GameDice
                        {
                            public GameDice(int seed)
                            {
                                System.Random seeds = new System.Random(seed);
                                Combat = new System.Random(seeds.Next());
                                Loot = new System.Random(seeds.Next());
                                Weather = new System.Random(seeds.Next());
                            }

                            public System.Random Combat { get; }

                            public System.Random Loot { get; }

                            public System.Random Weather { get; }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class WolfDen : MonoBehaviour
                    {
                        [SerializeField] private int _seed = 2026;
                        [SerializeField] private int _weatherRolls = 3;

                        void Start()
                        {
                            GameDice dice = new GameDice(_seed);
                            IDice bite = new RandomDice(4, dice.Combat);
                            for (int roll = 1; roll <= _weatherRolls; roll++)
                            {
                                Debug.Log(dice.Weather.Next(2) == 0 ? "Rain on the den." : "Sun on the den.");
                            }

                            for (int round = 1; round <= 3; round++)
                            {
                                Debug.Log($"Round {round}: the wolf bites for {bite.Roll() + 2}.");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The first Play logs three weather lines, then three bites, such as `Round 1: the wolf bites for 5.`, each from 3 to 6. The second Play logs no weather at all, and exactly the same three bites. The rules use .NET's System.Random, the same class as on your phone, so with seed 2026 your bites are likely to be 5, 3 and 4, as in the lesson; Microsoft doesn't promise the same numbers on every version of .NET, so don't worry if they differ.
                    """,
                Troubleshooting = """
                    - Red errors in Dice.cs or GameDice.cs about MonoBehaviour: Unity's template is still in the file. Replace everything in it.
                    - `The type or namespace name 'Emberfall' could not be found` in WolfDen: the rules files aren't in Assets/Scripts/Rules, or Emberfall.Game doesn't reference Emberfall.Rules (lesson 5.10.3).
                    - The bites change when Weather Rolls changes: the weather is rolled from dice.Combat. Copy WolfDen again.
                    - CS0104 about Random: a file says both `using System;` and `using UnityEngine;`. The rules never mention UnityEngine, and WolfDen doesn't need `using System;`.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.2.3.d1",
                Prompt = """
                    The loot follows the fight: every small bite comes with a small drop, because both generators start from the same seed. It prints bites 3, 4 and 6 with 1, 1 and 3 pelts. Make Combat's and Loot's seeds from a seeds generator, in that order, so it prints:

                    ```text
                    Round 1: bite 5, pelts 3
                    Round 2: bite 3, pelts 3
                    Round 3: bite 4, pelts 3
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    GameDice dice = new GameDice(2026);
                    for (int round = 1; round <= 3; round++)
                    {
                        Console.WriteLine($"Round {round}: bite {dice.Combat.Next(3, 7)}, pelts {dice.Loot.Next(1, 4)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class GameDice
                        {
                            public GameDice(int seed)
                            {
                                Combat = new System.Random(seed);
                                Loot = new System.Random(seed);
                            }

                            public System.Random Combat { get; }

                            public System.Random Loot { get; }
                        }
                    }
                    """,
                ExpectedOutput = "Round 1: bite 5, pelts 3\nRound 2: bite 3, pelts 3\nRound 3: bite 4, pelts 3",
                Hint = "Two generators from one seed are one generator twice. Where does each system's own seed come from?",
                Solution = """
                    using Emberfall.Rules;

                    GameDice dice = new GameDice(2026);
                    for (int round = 1; round <= 3; round++)
                    {
                        Console.WriteLine($"Round {round}: bite {dice.Combat.Next(3, 7)}, pelts {dice.Loot.Next(1, 4)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class GameDice
                        {
                            public GameDice(int seed)
                            {
                                System.Random seeds = new System.Random(seed);
                                Combat = new System.Random(seeds.Next());
                                Loot = new System.Random(seeds.Next());
                            }

                            public System.Random Combat { get; }

                            public System.Random Loot { get; }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why give each system its own generator?",
                null,
                ["So one system rolling more, or less, never changes another system's numbers", "Because one generator runs out of numbers", "So the game is more random", "Because System.Random can only roll one kind of die"],
                0,
                "With one shared generator, every roll takes the next number, so a new weather roll moves every bite after it. Separate cups keep each system's numbers its own."),
            new QuizQuestion(
                "A new system, Fishing, needs a generator. Where does its seed come from?",
                null,
                ["From the seeds generator, after all the existing systems' seeds", "From the seeds generator, before Combat's", "From the game's seed itself, unchanged", "From Unity's Random"],
                0,
                "Taken last, it leaves every other system's seed as it was, so old seeds still replay old fights."),
            new QuizQuestion(
                "What does RandomDice need to be handed, and why?",
                null,
                ["Its sides and a System.Random, so the composition root decides which system's generator it rolls from", "Only its sides: it makes its own generator", "A seed, so every die has its own", "Nothing: it uses Unity's Random"],
                0,
                "Dice are a dependency's dependency: the fight gets an IDice, and the dice get a generator. Neither chooses for itself."),
            new QuizQuestion(
                "Why do Emberfall's game chances use System.Random rather than Unity's Random?",
                null,
                ["Unity's is one generator shared by every script, so any roll anywhere moves it; System.Random objects can be one per system", "Unity's Random is less random", "Unity's Random can't roll ints", "System.Random is the only one that takes a seed"],
                0,
                "Unity's manual says the same: when several independent generators are needed, use System.Random objects."),
        ],
        RecapCards =
        [
            new RecapCard("6.2.3.c1", "Why does each system get its own System.Random?", "So one system rolling more or less never changes another's numbers, and old seeds keep replaying the same fights."),
            new RecapCard("6.2.3.c2", "How does GameDice make each system's generator?", "A seeds generator started from the game's seed hands out one seed per system, in a fixed order, with new systems at the end."),
            new RecapCard("6.2.3.c3", "What is RandomDice?", "Real dice implementing IDice: handed its sides and a System.Random, its Roll is Next(1, sides + 1)."),
            new RecapCard("6.2.3.c4", "What goes wrong if two systems are started from the same seed?", "They're copies of one generator, so their numbers move together: a low bite always comes with a small drop."),
        ],
    };

    private static LessonContent DiceNotation() => new()
    {
        LessonId = "6.2.4",
        Concept = """
            **Dice notation** is a short way to write a roll, such as 2d6+3: two six-sided dice, added up, plus 3. The number before the d is how many dice, the number after it is how many sides each has, and a + or - at the end adds or takes away a fixed amount, the modifier. `d20` means one twenty-sided die, and `3d4-1` means three four-sided dice, added, minus 1.

            **Why you'd want it.** Emberfall will have hundreds of weapons, spells and monsters, each with its own damage. Written as notation, a dagger is `1d4+1` and a bear's swipe `2d6+1`: short enough to keep in a table, easy for anyone to read, and one piece of code rolls them all. Players who've played games on paper already know it.

            Think of a recipe's "2 tbsp": a whole instruction in four characters, which every cook reads the same way.

            **The smallest program:** a rule that reads notation, then rolls it.

            ```
            using Emberfall.Rules;

            DiceRoll roll = DiceRoll.Parse("2d6+3");
            Console.WriteLine($"{roll}: {roll.Count} dice of {roll.Sides} sides, modifier {roll.Modifier}. From {roll.Min} to {roll.Max}.");
            System.Random combat = new System.Random(42);
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Roll {i}: {roll.Roll(combat)}");
            }

            namespace Emberfall.Rules
            {
                public class DiceRoll
                {
                    private DiceRoll(int count, int sides, int modifier)
                    {
                        Count = count;
                        Sides = sides;
                        Modifier = modifier;
                    }

                    public int Count { get; }

                    public int Sides { get; }

                    public int Modifier { get; }

                    public int Min => Count + Modifier;

                    public int Max => Count * Sides + Modifier;

                    public static DiceRoll Parse(string text)
                    {
                        string notation = text.Replace(" ", "").ToLowerInvariant();
                        int d = notation.IndexOf('d');
                        if (d < 0)
                        {
                            throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                        }

                        string rest = notation.Substring(d + 1);
                        int sign = rest.IndexOf('+');
                        if (sign < 0)
                        {
                            sign = rest.IndexOf('-');
                        }

                        int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                        int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                        int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                        if (count < 1 || sides < 2)
                        {
                            throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                        }

                        return new DiceRoll(count, sides, modifier);
                    }

                    public int Roll(System.Random random)
                    {
                        int total = Modifier;
                        for (int die = 1; die <= Count; die++)
                        {
                            total += random.Next(1, Sides + 1);
                        }

                        return total;
                    }

                    public override string ToString()
                    {
                        if (Modifier > 0)
                        {
                            return $"{Count}d{Sides}+{Modifier}";
                        }

                        return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                    }

                    private static int Number(string part, string text)
                    {
                        if (!int.TryParse(part, out int number))
                        {
                            throw new FormatException($"'{text}' isn't dice notation.");
                        }

                        return number;
                    }
                }
            }
            ```

            ```text
            2d6+3: 2 dice of 6 sides, modifier 3. From 5 to 15.
            Roll 1: 9
            Roll 2: 8
            Roll 3: 7
            ```

            **Reading it, piece by piece.** Parse turns the text into a DiceRoll, in steps:

            - `text.Replace(" ", "").ToLowerInvariant()` takes out spaces and makes it lower case, so ` 2D6 + 3 ` reads as `2d6+3`.
            - `IndexOf('d')` finds the d. Without one it isn't notation, so Parse throws a FormatException (lesson 4.1.6), the exception .NET itself throws for text in the wrong shape.
            - Before the d is the count; nothing there, as in `d20`, means 1.
            - After the d, a + or a - splits the sides from the modifier. `Substring(sign)` keeps the sign, so int.TryParse reads `+3` as 3 and `-1` as -1. No sign means a modifier of 0.
            - Number does the reading, and throws a FormatException for anything that isn't a whole number, such as the empty text after `3d6+`.
            - Last, the count must be at least 1 and the sides at least 2.

            **Then the rest.** The constructor is private, so Parse is the only way to make a DiceRoll, and every DiceRoll has passed its checks: an **invariant** (lesson 2.2.3). Min is every die showing 1, Max every die showing its top, each with the modifier. Roll is handed a generator, such as a system's from GameDice, rolls each die with `Next(1, Sides + 1)`, and adds them up. ToString writes the notation back tidily, so `D20` comes back as `1d20`.

            **The rules:**

            1. Count, d, sides, then an optional + or - modifier: `2d6+3`.
            2. Parse once, when the content is read, so a typo is found straight away, not in the middle of a fight.
            3. Bad notation throws a FormatException whose message quotes the text.
            4. Roll each die and add them up; never roll one and multiply.
            5. Roll is handed the generator of the system that's rolling.

            **Common mistakes:**

            - `Count * random.Next(1, Sides + 1)`. That's one die, multiplied: 2d6 could then only be even, and a 7 never comes up. Lesson 6.2.9 shows how different two dice really are.
            - Looking for + but not -, so `3d4-1` fails.
            - `rest.Substring(sign + 1)` for the modifier, which drops the sign, so `-1` is read as 1.
            - int.Parse instead of TryParse, so bad notation throws .NET's own message, which doesn't say which notation was wrong.
            """,
        UnderTheHood = """
            **Older than computers.** Tabletop role-playing games have written dice this way since the 1970s, which is why it's what players expect to see beside a weapon's damage.

            **Why a class, not a string.** A string would have to be read again at every roll, and a typo would only show up when that weapon was first swung. Parsing once turns the text into numbers that are already checked. Unit 6.8 loads content from files; notation is read then, and anything that won't parse is reported with the rest.

            **Why Roll takes the generator.** DiceRoll doesn't know which system is rolling. A sword's 1d8+2 rolls from Combat, a chest's 3d6 gold from Loot: the caller hands in the right cup, as lesson 6.2.3 did for RandomDice.

            **Rules that could grow.** Real notation has more: `4d6` keeping the highest three, `2d20` taking the better one, dice that explode on their top face. Each is a few more lines in Parse and Roll, and lesson 6.2.10's tests are how you'd add them without breaking the rest.
            """,
        Examples =
        [
            new WorkedExample(
                "Read it, then roll it",
                """
                using Emberfall.Rules;

                DiceRoll roll = DiceRoll.Parse("2d6+3");
                Console.WriteLine($"{roll}: {roll.Count} dice of {roll.Sides} sides, modifier {roll.Modifier}. From {roll.Min} to {roll.Max}.");
                System.Random combat = new System.Random(42);
                for (int i = 1; i <= 3; i++)
                {
                    Console.WriteLine($"Roll {i}: {roll.Roll(combat)}");
                }

                namespace Emberfall.Rules
                {
                    public class DiceRoll
                    {
                        private DiceRoll(int count, int sides, int modifier)
                        {
                            Count = count;
                            Sides = sides;
                            Modifier = modifier;
                        }

                        public int Count { get; }

                        public int Sides { get; }

                        public int Modifier { get; }

                        public int Min => Count + Modifier;

                        public int Max => Count * Sides + Modifier;

                        public static DiceRoll Parse(string text)
                        {
                            string notation = text.Replace(" ", "").ToLowerInvariant();
                            int d = notation.IndexOf('d');
                            if (d < 0)
                            {
                                throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                            }

                            string rest = notation.Substring(d + 1);
                            int sign = rest.IndexOf('+');
                            if (sign < 0)
                            {
                                sign = rest.IndexOf('-');
                            }

                            int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                            int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                            int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                            if (count < 1 || sides < 2)
                            {
                                throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                            }

                            return new DiceRoll(count, sides, modifier);
                        }

                        public int Roll(System.Random random)
                        {
                            int total = Modifier;
                            for (int die = 1; die <= Count; die++)
                            {
                                total += random.Next(1, Sides + 1);
                            }

                            return total;
                        }

                        public override string ToString()
                        {
                            if (Modifier > 0)
                            {
                                return $"{Count}d{Sides}+{Modifier}";
                            }

                            return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                        }

                        private static int Number(string part, string text)
                        {
                            if (!int.TryParse(part, out int number))
                            {
                                throw new FormatException($"'{text}' isn't dice notation.");
                            }

                            return number;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                2d6+3: 2 dice of 6 sides, modifier 3. From 5 to 15.
                Roll 1: 9
                Roll 2: 8
                Roll 3: 7
                ```

                Parse splits `2d6+3` at the d and at the +: a count of 2, 6 sides and a modifier of 3. The lowest roll is two 1s plus 3, so 5; the highest two 6s plus 3, so 15. Each Roll rolls two dice from the generator and adds 3.

                `{roll}` in the first line calls ToString, which writes the notation back.

                **Try this:** parse `" 2D6 + 3 "` instead, spaces, capitals and all. Every line stays the same.
                """),
            new WorkedExample(
                "A rack of weapons",
                """
                using Emberfall.Rules;

                string[] names = ["Dagger", "Sword", "Axe", "Rusty mace"];
                string[] damage = ["1d4+1", "1d8+2", "2d6", "2d4-1"];
                for (int i = 0; i < names.Length; i++)
                {
                    DiceRoll roll = DiceRoll.Parse(damage[i]);
                    Console.WriteLine($"{names[i],-11}{roll,-7}{roll.Min,2} to {roll.Max,2}");
                }

                namespace Emberfall.Rules
                {
                    public class DiceRoll
                    {
                        private DiceRoll(int count, int sides, int modifier)
                        {
                            Count = count;
                            Sides = sides;
                            Modifier = modifier;
                        }

                        public int Count { get; }

                        public int Sides { get; }

                        public int Modifier { get; }

                        public int Min => Count + Modifier;

                        public int Max => Count * Sides + Modifier;

                        public static DiceRoll Parse(string text)
                        {
                            string notation = text.Replace(" ", "").ToLowerInvariant();
                            int d = notation.IndexOf('d');
                            if (d < 0)
                            {
                                throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                            }

                            string rest = notation.Substring(d + 1);
                            int sign = rest.IndexOf('+');
                            if (sign < 0)
                            {
                                sign = rest.IndexOf('-');
                            }

                            int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                            int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                            int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                            if (count < 1 || sides < 2)
                            {
                                throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                            }

                            return new DiceRoll(count, sides, modifier);
                        }

                        public int Roll(System.Random random)
                        {
                            int total = Modifier;
                            for (int die = 1; die <= Count; die++)
                            {
                                total += random.Next(1, Sides + 1);
                            }

                            return total;
                        }

                        public override string ToString()
                        {
                            if (Modifier > 0)
                            {
                                return $"{Count}d{Sides}+{Modifier}";
                            }

                            return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                        }

                        private static int Number(string part, string text)
                        {
                            if (!int.TryParse(part, out int number))
                            {
                                throw new FormatException($"'{text}' isn't dice notation.");
                            }

                            return number;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Dagger     1d4+1   2 to  5
                Sword      1d8+2   3 to 10
                Axe        2d6     2 to 12
                Rusty mace 2d4-1   1 to  7
                ```

                Four weapons, four lines of notation, one Parse. The alignment from lesson 1.9.11 lines the table up: `,-11` pads the name on the right to 11 characters, and `,2` pads the numbers on the left. The `{roll,-7}` pads the notation ToString writes.

                **Try this:** add a greatsword, `3d6`, to both arrays. It goes from 3 to 18.
                """),
            new WorkedExample(
                "Bad notation is refused",
                """
                using Emberfall.Rules;

                string[] typed = ["2d6+3", "2x6", "3d6+", "0d6", " D20 "];
                foreach (string text in typed)
                {
                    try
                    {
                        DiceRoll roll = DiceRoll.Parse(text);
                        Console.WriteLine($"{roll} is fine: {roll.Min} to {roll.Max}.");
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine($"Refused: {ex.Message}");
                    }
                }

                namespace Emberfall.Rules
                {
                    public class DiceRoll
                    {
                        private DiceRoll(int count, int sides, int modifier)
                        {
                            Count = count;
                            Sides = sides;
                            Modifier = modifier;
                        }

                        public int Count { get; }

                        public int Sides { get; }

                        public int Modifier { get; }

                        public int Min => Count + Modifier;

                        public int Max => Count * Sides + Modifier;

                        public static DiceRoll Parse(string text)
                        {
                            string notation = text.Replace(" ", "").ToLowerInvariant();
                            int d = notation.IndexOf('d');
                            if (d < 0)
                            {
                                throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                            }

                            string rest = notation.Substring(d + 1);
                            int sign = rest.IndexOf('+');
                            if (sign < 0)
                            {
                                sign = rest.IndexOf('-');
                            }

                            int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                            int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                            int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                            if (count < 1 || sides < 2)
                            {
                                throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                            }

                            return new DiceRoll(count, sides, modifier);
                        }

                        public int Roll(System.Random random)
                        {
                            int total = Modifier;
                            for (int die = 1; die <= Count; die++)
                            {
                                total += random.Next(1, Sides + 1);
                            }

                            return total;
                        }

                        public override string ToString()
                        {
                            if (Modifier > 0)
                            {
                                return $"{Count}d{Sides}+{Modifier}";
                            }

                            return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                        }

                        private static int Number(string part, string text)
                        {
                            if (!int.TryParse(part, out int number))
                            {
                                throw new FormatException($"'{text}' isn't dice notation.");
                            }

                            return number;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                2d6+3 is fine: 5 to 15.
                Refused: '2x6' isn't dice notation: it needs a d, as in 2d6.
                Refused: '3d6+' isn't dice notation.
                Refused: '0d6' needs at least one die, with at least 2 sides.
                1d20 is fine: 1 to 20.
                ```

                Each message quotes exactly what was typed, so whoever wrote it can find it. `2x6` has no d. `3d6+` has a + with nothing after it. `0d6` reads fine, but no dice is no roll. ` D20 ` loses its spaces, becomes lower case, and its missing count is 1.

                **Try this:** add `"2d6+3+1"`. Everything after the first + is read as one number, `+3+1`, which isn't one, so it's refused.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                DiceRoll roll = DiceRoll.Parse("3d4-1");
                Console.WriteLine($"{roll.Min} to {roll.Max}");
                """,
                "What does it print?",
                ["2 to 11", "3 to 12", "1 to 11", "3 to 11"],
                0,
                "Three 1s minus 1 is 2; three 4s minus 1 is 11. The modifier moves both ends."),
            new PredictQuestion(
                """
                DiceRoll roll = DiceRoll.Parse("d8");
                Console.WriteLine(roll);
                """,
                "What does it print?",
                ["1d8", "d8", "0d8", "It throws: the count is missing"],
                0,
                "A missing count means one die, and ToString always writes the count: 1d8."),
            new PredictQuestion(
                """
                int total = 2 * random.Next(1, 7);
                """,
                "Someone rolls 2d6 like this. Which totals can never come up?",
                ["The odd ones: 3, 5, 7, 9 and 11", "None: it's the same as two dice", "Only 12", "Only 2"],
                0,
                "One die doubled is always even. Two dice added can make every total from 2 to 12, and 7 most often of all."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.2.4.e1",
                Tier = ExerciseTier.Core,
                Title = "A rusty blade",
                Prompt = """
                    This is the lesson's first program. A rusty blade does `3d4-1`. Parse that instead, so it prints:

                    ```text
                    3d4-1: 3 dice of 4 sides, modifier -1. From 2 to 11.
                    Roll 1: 4
                    Roll 2: 5
                    Roll 3: 6
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    DiceRoll roll = DiceRoll.Parse("2d6+3");
                    Console.WriteLine($"{roll}: {roll.Count} dice of {roll.Sides} sides, modifier {roll.Modifier}. From {roll.Min} to {roll.Max}.");
                    System.Random combat = new System.Random(42);
                    for (int i = 1; i <= 3; i++)
                    {
                        Console.WriteLine($"Roll {i}: {roll.Roll(combat)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "3d4-1: 3 dice of 4 sides, modifier -1. From 2 to 11.\nRoll 1: 4\nRoll 2: 5\nRoll 3: 6",
                MustContain = ["DiceRoll.Parse(\"3d4-1\")"],
                MustNotContain = ["2d6+3", "From 2 to 11"],
                Hint = "Only the text handed to Parse changes. Everything else is worked out from it.",
                Solution = """
                    using Emberfall.Rules;

                    DiceRoll roll = DiceRoll.Parse("3d4-1");
                    Console.WriteLine($"{roll}: {roll.Count} dice of {roll.Sides} sides, modifier {roll.Modifier}. From {roll.Min} to {roll.Max}.");
                    System.Random combat = new System.Random(42);
                    for (int i = 1; i <= 3; i++)
                    {
                        Console.WriteLine($"Roll {i}: {roll.Roll(combat)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Just the d",
                Prompt = """
                    Start small: notation with no modifier. Write a plain program with a method `Describe(string notation)` that finds the d with `IndexOf('d')`, takes the count and the sides with `Substring`, parses each with int.Parse, and prints the lowest and highest roll. Describe `2d6`, `1d20` and `4d4`:

                    ```text
                    2d6: from 2 to 12
                    1d20: from 1 to 20
                    4d4: from 4 to 16
                    ```
                    """,
                ExpectedOutput = "2d6: from 2 to 12\n1d20: from 1 to 20\n4d4: from 4 to 16",
                MustContain = ["void Describe(string notation)", "IndexOf('d')", ".Substring(", "int.Parse("],
                MustNotContain = ["Sharpen.Engine", "from 2 to 12"],
                Hint = "The count is everything before the d: Substring(0, d). The sides are everything after it: Substring(d + 1). The lowest roll is every die showing 1.",
                Solution = """
                    Describe("2d6");
                    Describe("1d20");
                    Describe("4d4");

                    void Describe(string notation)
                    {
                        int d = notation.IndexOf('d');
                        int count = int.Parse(notation.Substring(0, d));
                        int sides = int.Parse(notation.Substring(d + 1));
                        Console.WriteLine($"{notation}: from {count} to {count * sides}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Add them up",
                Prompt = """
                    Write a plain program with a method `RollDice(int count, int sides, System.Random random)` that rolls `count` dice of `sides` sides, one at a time with `random.Next(1, sides + 1)`, and gives back the total. Roll 2d6 three times from `new System.Random(5)`:

                    ```text
                    2d6 rolls 5.
                    2d6 rolls 6.
                    2d6 rolls 9.
                    ```
                    """,
                ExpectedOutput = "2d6 rolls 5.\n2d6 rolls 6.\n2d6 rolls 9.",
                MustContain = ["int RollDice(int count, int sides, System.Random random)", "random.Next(1, sides + 1)", "return total;"],
                MustNotContain = ["count *", "2d6 rolls 5"],
                Hint = "A total that starts at 0, and a for loop that adds one die each time round.",
                Solution = """
                    System.Random combat = new System.Random(5);
                    for (int i = 1; i <= 3; i++)
                    {
                        Console.WriteLine($"2d6 rolls {RollDice(2, 6, combat)}.");
                    }

                    int RollDice(int count, int sides, System.Random random)
                    {
                        int total = 0;
                        for (int die = 1; die <= count; die++)
                        {
                            total += random.Next(1, sides + 1);
                        }

                        return total;
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Minus, too",
                Prompt = """
                    This Parse only looks for a +, so `3d4-1` reads `4-1` as the sides and throws. Make it look for a - when there's no +, so it prints:

                    ```text
                    2d6+3: 5 to 15
                    3d4-1: 2 to 11
                    1d20: 1 to 20
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    foreach (string text in new[] { "2d6+3", "3d4-1", "d20" })
                    {
                        DiceRoll roll = DiceRoll.Parse(text);
                        Console.WriteLine($"{roll}: {roll.Min} to {roll.Max}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "2d6+3: 5 to 15\n3d4-1: 2 to 11\n1d20: 1 to 20",
                MustContain = ["rest.IndexOf('-')"],
                Hint = "After looking for the +, if sign is still below 0, look for a - instead. Substring(sign) keeps the sign, so the modifier is read as -1.",
                Solution = """
                    using Emberfall.Rules;

                    foreach (string text in new[] { "2d6+3", "3d4-1", "d20" })
                    {
                        DiceRoll roll = DiceRoll.Parse(text);
                        Console.WriteLine($"{roll}: {roll.Min} to {roll.Max}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: DiceRoll",
                Prompt = """
                    Without looking back, write `DiceRoll` in namespace Emberfall.Rules: a private constructor; Count, Sides and Modifier; Min and Max; a static `Parse(string text)` that handles spaces, capitals, a missing count, a + or - modifier, and throws a FormatException for anything else, including fewer than 1 die or 2 sides; `Roll(System.Random random)`, adding each die; and ToString. Then parse `d20`, `2d6+3` and `3d4-1`, and roll each once, in that order, from `new System.Random(8)`:

                    ```text
                    1d20: 1 to 20, rolled 19
                    2d6+3: 5 to 15, rolled 7
                    3d4-1: 2 to 11, rolled 8
                    ```
                    """,
                ExpectedOutput = "1d20: 1 to 20, rolled 19\n2d6+3: 5 to 15, rolled 7\n3d4-1: 2 to 11, rolled 8",
                MustContain = ["namespace Emberfall.Rules", "private DiceRoll(", "public static DiceRoll Parse(string text)", "public int Roll(System.Random random)", "public override string ToString()", "throw new FormatException("],
                MustNotContain = ["rolled 19", "Sharpen.Engine"],
                Hint = "Split at the d, then at the + or -. Read each piece with int.TryParse, so bad pieces throw your own FormatException. Roll adds Count dice to the Modifier.",
                Solution = """
                    using Emberfall.Rules;

                    System.Random combat = new System.Random(8);
                    foreach (string text in new[] { "d20", "2d6+3", "3d4-1" })
                    {
                        DiceRoll roll = DiceRoll.Parse(text);
                        Console.WriteLine($"{roll}: {roll.Min} to {roll.Max}, rolled {roll.Roll(combat)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Write it back tidily",
                Prompt = """
                    This DiceRoll has no ToString, so printing one shows its type's name. Give it one that writes the notation back: the count, a d, the sides, then the modifier with its sign, or nothing for 0. The three messy notations then print tidily:

                    ```text
                    2d6+3
                    1d20
                    3d4-1
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Console.WriteLine(DiceRoll.Parse(" 2D6 + 3 "));
                    Console.WriteLine(DiceRoll.Parse("D20"));
                    Console.WriteLine(DiceRoll.Parse("3d4 -1"));

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "2d6+3\n1d20\n3d4-1",
                MustContain = ["public override string ToString()"],
                MustNotContain = ["\"2d6+3\"", "\"1d20\""],
                Hint = "Override ToString (lesson 2.8.9). A negative modifier already prints its own minus sign; a positive one needs a + written before it.",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine(DiceRoll.Parse(" 2D6 + 3 "));
                    Console.WriteLine(DiceRoll.Parse("D20"));
                    Console.WriteLine(DiceRoll.Parse("3d4 -1"));

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Refuse it politely",
                Prompt = """
                    This program stops at the first bad notation with an unhandled FormatException. Catch it, so each notation gets a line, the good ones with their range and the bad ones with the exception's message:

                    ```text
                    2d6+3 is fine: 5 to 15.
                    Refused: '2x6' isn't dice notation: it needs a d, as in 2d6.
                    Refused: '3d6+' isn't dice notation.
                    Refused: '0d6' needs at least one die, with at least 2 sides.
                    1d20 is fine: 1 to 20.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    foreach (string text in new[] { "2d6+3", "2x6", "3d6+", "0d6", "1d20" })
                    {
                        DiceRoll roll = DiceRoll.Parse(text);
                        Console.WriteLine($"{roll} is fine: {roll.Min} to {roll.Max}.");
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "2d6+3 is fine: 5 to 15.\nRefused: '2x6' isn't dice notation: it needs a d, as in 2d6.\nRefused: '3d6+' isn't dice notation.\nRefused: '0d6' needs at least one die, with at least 2 sides.\n1d20 is fine: 1 to 20.",
                MustContain = ["catch (FormatException", ".Message"],
                MustNotContain = ["catch (Exception"],
                Hint = "Put the parse and the line that uses it in a try block inside the loop, so one bad notation doesn't stop the rest. Catch only FormatException (lesson 4.1.5).",
                Solution = """
                    using Emberfall.Rules;

                    foreach (string text in new[] { "2d6+3", "2x6", "3d6+", "0d6", "1d20" })
                    {
                        try
                        {
                            DiceRoll roll = DiceRoll.Parse(text);
                            Console.WriteLine($"{roll} is fine: {roll.Min} to {roll.Max}.");
                        }
                        catch (FormatException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A bestiary's bites",
                Prompt = """
                    Make notation into dice any fight can use. In namespace Emberfall.Rules, write `IDice`, your `DiceRoll`, and `NotationDice : IDice`, whose constructor takes the notation and a System.Random, parses it once, and whose Roll rolls it from that generator.

                    Then, with one combat generator, `new System.Random(21)`, give three monsters their bites as an array of tuples, `(string Name, IDice Bite)[]`: the cave rat `1d3`, the grey wolf `1d4+2` and the brown bear `2d6+1`. For two rounds, each monster bites once, in that order:

                    ```text
                    Round 1: The cave rat bites for 3.
                    Round 1: The grey wolf bites for 6.
                    Round 1: The brown bear bites for 5.
                    Round 2: The cave rat bites for 3.
                    Round 2: The grey wolf bites for 6.
                    Round 2: The brown bear bites for 9.
                    ```
                    """,
                ExpectedOutput = "Round 1: The cave rat bites for 3.\nRound 1: The grey wolf bites for 6.\nRound 1: The brown bear bites for 5.\nRound 2: The cave rat bites for 3.\nRound 2: The grey wolf bites for 6.\nRound 2: The brown bear bites for 9.",
                MustContain = ["public class NotationDice : IDice", "DiceRoll.Parse(", "(string Name, IDice Bite)[]", "new NotationDice(\"2d6+1\", combat)", "new System.Random(21)"],
                MustNotContain = ["bites for 3.", "Sharpen.Engine"],
                Hint = "NotationDice keeps a DiceRoll and the generator in readonly fields; its Roll is `_roll.Roll(_random)`. Deconstruct each tuple in the foreach (lesson 1.16.6).",
                Solution = """
                    using Emberfall.Rules;

                    System.Random combat = new System.Random(21);
                    (string Name, IDice Bite)[] monsters =
                    [
                        ("The cave rat", new NotationDice("1d3", combat)),
                        ("The grey wolf", new NotationDice("1d4+2", combat)),
                        ("The brown bear", new NotationDice("2d6+1", combat)),
                    ];
                    for (int round = 1; round <= 2; round++)
                    {
                        foreach ((string name, IDice bite) in monsters)
                        {
                            Console.WriteLine($"Round {round}: {name} bites for {bite.Roll()}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class NotationDice : IDice
                        {
                            private readonly DiceRoll _roll;
                            private readonly System.Random _random;

                            public NotationDice(string notation, System.Random random)
                            {
                                _roll = DiceRoll.Parse(notation);
                                _random = random;
                            }

                            public int Roll() => _roll.Roll(_random);
                        }

                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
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
                Id = "6.2.4.pc1",
                Title = "A bag of notation in the Inspector",
                Steps = """
                    1. Open Practice. In Assets/Scripts/Rules, make a MonoBehaviour Script called DiceRoll, and replace everything in it with the first file below. It's the lesson's DiceRoll, with `using System;` for FormatException.
                    2. In Assets/Scripts/Game, make a MonoBehaviour Script called DiceBag, and give it the second file. Its notations are a serialized array, so the Inspector can edit them; a bad one is reported as a warning and the rest still roll.
                    3. Open the Randomness scene, make an empty game object called Dice Bag, and add DiceBag to it. Save the scene.
                    4. Press Play and read the Console window. Stop. In Dice Bag's Inspector, open Notations, change `2x6` to `2d10`, and press Play again.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    ```

                    ```
                    using System;
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class DiceBag : MonoBehaviour
                    {
                        [SerializeField] private int _seed = 2026;
                        [SerializeField] private string[] _notations = { "d20", "2d6+3", "2x6", "3d4-1" };

                        void Start()
                        {
                            GameDice dice = new GameDice(_seed);
                            foreach (string text in _notations)
                            {
                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(text);
                                    Debug.Log($"{roll}: {roll.Min} to {roll.Max}, rolled {roll.Roll(dice.Combat)}");
                                }
                                catch (FormatException ex)
                                {
                                    Debug.LogWarning(ex.Message);
                                }
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `1d20: 1 to 20, rolled` and a number, then the same for `2d6+3: 5 to 15` and `3d4-1: 2 to 11`, and between them a yellow warning: `'2x6' isn't dice notation: it needs a d, as in 2d6.`. After the change, the warning is gone and `2d10: 2 to 20` rolls in its place. The Inspector shows Notations as a list of four boxes you can edit, add to and reorder.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'GameDice' could not be found`: GameDice.cs from lesson 6.2.3's task isn't in Assets/Scripts/Rules.
                    - CS0104 about Random: something in DiceBag says Random. It has `using System;` for FormatException, so Random alone would be ambiguous; its rolls go through GameDice, so it never needs to.
                    - Nothing is logged after the warning: the try block is outside the foreach, so one bad notation stops the loop. Copy DiceBag again.
                    - Your edits to Notations vanish: they were made in Play mode. Stop first, then edit.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.2.4.d1",
                Prompt = """
                    2d6 should be two dice added up, but this rolls one die and doubles it, so it only ever gives even numbers: 10, 12, 8 and 6. Fix Roll so each die is rolled and added, and it prints:

                    ```text
                    2d6 rolls 11.
                    2d6 rolls 7.
                    2d6 rolls 2.
                    2d6 rolls 8.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    DiceRoll roll = DiceRoll.Parse("2d6");
                    System.Random combat = new System.Random(4);
                    for (int i = 1; i <= 4; i++)
                    {
                        Console.WriteLine($"{roll} rolls {roll.Roll(combat)}.");
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random) => Count * random.Next(1, Sides + 1) + Modifier;

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "2d6 rolls 11.\n2d6 rolls 7.\n2d6 rolls 2.\n2d6 rolls 8.",
                Hint = "Count * one roll is one die, multiplied. Roll in a loop, once for each die, adding as you go, then add the modifier.",
                Solution = """
                    using Emberfall.Rules;

                    DiceRoll roll = DiceRoll.Parse("2d6");
                    System.Random combat = new System.Random(4);
                    for (int i = 1; i <= 4; i++)
                    {
                        Console.WriteLine($"{roll} rolls {roll.Roll(combat)}.");
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does 3d6+2 mean?",
                null,
                ["Three six-sided dice, added up, plus 2", "A six-sided die rolled and multiplied by 3, plus 2", "Three dice with 6 or 2 sides", "Roll 3 to 6, then add 2"],
                0,
                "Count, d, sides, then the modifier. Each die is rolled, and they're added."),
            new QuizQuestion(
                "Why does DiceRoll have a private constructor?",
                null,
                ["So Parse is the only way to make one, and every DiceRoll has passed its checks", "So nobody can roll it", "Because Unity can't use public constructors", "So it can't have properties"],
                0,
                "Every DiceRoll that exists came through Parse, so it always has at least one die of at least 2 sides: an invariant nobody can break."),
            new QuizQuestion(
                "What should Parse do with `2x6`?",
                null,
                ["Throw a FormatException whose message quotes the text", "Treat it as 2d6", "Give back a roll of 0", "Ask the player to type it again"],
                0,
                "Text in the wrong shape is what FormatException is for. Quoting the text tells whoever wrote it what to fix; what to do next is the caller's choice."),
            new QuizQuestion(
                "Why read the modifier with `rest.Substring(sign)` rather than `rest.Substring(sign + 1)`?",
                null,
                ["It keeps the + or -, so int.TryParse reads -1 as -1", "It's shorter", "Substring(sign + 1) would throw", "It removes the sign, which TryParse can't read"],
                0,
                "int.TryParse understands a leading + or -. Dropping the sign would turn every minus into a plus."),
        ],
        RecapCards =
        [
            new RecapCard("6.2.4.c1", "What is dice notation?", "A short way to write a roll, such as 2d6+3: two six-sided dice, added up, plus 3. d20 means one twenty-sided die."),
            new RecapCard("6.2.4.c2", "How does DiceRoll.Parse split 2d6+3?", "At the d, for the count before it, then at the + or -, for the sides before it and the modifier, sign and all, after it."),
            new RecapCard("6.2.4.c3", "What are the lowest and highest rolls of 2d6+3?", "5 and 15: every die showing 1 or every die showing 6, plus 3."),
            new RecapCard("6.2.4.c4", "Why must dice be rolled and added, not one rolled and multiplied?", "One die multiplied only gives some totals, such as even ones for 2d6, and every total equally often. Added dice give every total, the middle ones most."),
        ],
    };

    private static LessonContent ProbabilityBasics() => new()
    {
        LessonId = "6.2.5",
        Concept = """
            **Probability** is how likely something is, from 0 (never) to 1 (always), such as 0.25 for a one-in-four chance. When every result is equally likely, it's the number of results where the thing happens, divided by the number of results there are. A 6 on a six-sided die: 1 result of 6, so 1/6, about 0.167. An even number: 3 of 6, so 0.5.

            **Why you'd want it.** Emberfall's design promises that an even fight's hits land at least 75% of the time, and that a rare drop comes 1.4% of the time. A critical hit might come on a natural 20. To choose numbers like those, and to tell players their odds honestly, you need to work chances out, then check them.

            Think of a bag of six marbles, one of them red. Pull one out without looking: one chance in six it's red. Put it back, and the next pull has the same chance.

            **Counting, then checking.** Two dice can land 6 × 6 = 36 ways, all equally likely. Count the ways that make 10 or more, then roll the dice many times with a seed and see how often it happens:

            ```
            int ways = 0;
            int all = 0;
            for (int first = 1; first <= 6; first++)
            {
                for (int second = 1; second <= 6; second++)
                {
                    all++;
                    if (first + second >= 10)
                    {
                        ways++;
                    }
                }
            }

            Console.WriteLine($"Worked out: {ways} of {all} = {(double)ways / all:F3}");

            System.Random dice = new System.Random(5);
            int rolls = 36000;
            int hits = 0;
            for (int i = 0; i < rolls; i++)
            {
                if (dice.Next(1, 7) + dice.Next(1, 7) >= 10)
                {
                    hits++;
                }
            }

            Console.WriteLine($"Rolled: {hits} of {rolls} = {(double)hits / rolls:F3}");
            ```

            ```text
            Worked out: 6 of 36 = 0.167
            Rolled: 6016 of 36000 = 0.167
            ```

            **Piece by piece:**

            - The nested loops (lesson 1.5.8) visit every pair, so `all` reaches 36. Six pairs make 10 or more: 4 and 6, 5 and 5, 5 and 6, 6 and 4, 6 and 5, 6 and 6.
            - `(double)ways / all` casts first (lesson 1.11.4), so the division keeps its fraction. `ways / all` alone is integer division, and gives 0.
            - The second half rolls 36,000 pairs from seed 5 and counts. The share comes out close to the working out, which is how you know the working out is right. It's never exactly the same, and a different seed gives a slightly different share.

            **Two chances together.** **Independent events** are chances that don't affect each other, such as two separate rolls. The chance of both is their probabilities multiplied. Ayla's arrows each hit with 0.75, so two hits in a row is 0.75 × 0.75 = 0.5625.

            Two more follow from those:

            - Not happening is 1 minus the chance: an arrow misses with 1 - 0.75 = 0.25.
            - At least once is 1 minus "never". Both arrows miss with 0.25 × 0.25 = 0.0625, so at least one hits with 0.9375. Over many tries, `1 - Math.Pow(1 - chance, tries)`: a 1.4% rare drop comes at least once in 50 kills with about 0.506, so roughly half of players see one by then.

            **The rules:**

            1. With equally likely results: the ways it happens divided by all the ways.
            2. Not happening: 1 - p. Both of two independent events: p × q.
            3. At least once in n tries: 1 - (1 - p) to the power n.
            4. Check the working out by rolling many times with a seed. The share comes close, not exact.
            5. Keep chances as doubles from 0 to 1, and cast before dividing counts.

            **Common mistakes:**

            - `ways / all` with two ints: integer division (lesson 1.10.1) gives 0.
            - Adding independent chances: two 75% arrows don't make 150%. Multiply for both, and use 1 minus "never" for at least one.
            - Treating 2d6's totals as equally likely. There are 11 totals but 36 pairs, and 7 has six pairs while 2 has one. Count pairs, not totals.
            - The **gambler's fallacy**: after three misses, thinking a hit is due. Independent rolls don't remember. The fourth arrow hits with 0.75, as the first did.
            """,
        UnderTheHood = """
            **Why count pairs.** Each die is fair, so each of the 36 pairs is equally likely: (1, 1) is as likely as (3, 4). Totals aren't: a total of 7 is six different pairs. Counting the equally likely things, then grouping them, is how every chance in this unit is worked out.

            **Why multiplying works.** Of all the times the first arrow hits, three quarters, the second hits three quarters of those: three quarters of three quarters. That only holds when the first doesn't change the second, which is what independent means. A wolf that's more likely to dodge after being hit wouldn't be independent.

            **How close is close.** Rolled shares wobble around the true chance, and the wobble shrinks as the number of rolls grows: four times as many rolls gives roughly half the wobble. Tens of thousands of rolls are enough to see a chance to two decimal places, which is why this lesson's checks roll that many.

            **Chances in code.** A chance as a double fits NextDouble: `random.NextDouble() < 0.75` is true for exactly the bottom three quarters of the span from 0 to just under 1, so it's true 75% of the time.
            """,
        Words =
        [
            new GlossaryWord("gambler's fallacy", "Believing a chance is due because it hasn't come up lately. Independent rolls don't remember, so the chance stays the same."),
        ],
        Examples =
        [
            new WorkedExample(
                "Ten or more on two dice",
                """
                int ways = 0;
                int all = 0;
                for (int first = 1; first <= 6; first++)
                {
                    for (int second = 1; second <= 6; second++)
                    {
                        all++;
                        if (first + second >= 10)
                        {
                            ways++;
                        }
                    }
                }

                Console.WriteLine($"Worked out: {ways} of {all} = {(double)ways / all:F3}");

                System.Random dice = new System.Random(5);
                int rolls = 36000;
                int hits = 0;
                for (int i = 0; i < rolls; i++)
                {
                    if (dice.Next(1, 7) + dice.Next(1, 7) >= 10)
                    {
                        hits++;
                    }
                }

                Console.WriteLine($"Rolled: {hits} of {rolls} = {(double)hits / rolls:F3}");
                """,
                """
                This prints:

                ```text
                Worked out: 6 of 36 = 0.167
                Rolled: 6016 of 36000 = 0.167
                ```

                The working out counts the 36 pairs and finds 6 that make 10 or more: 1/6. The rolling agrees to three decimal places. Exactly a sixth of 36,000 would be 6,000; chance landed 16 above it.

                **Try this:** change 36000 to 360. The share wobbles much further from 0.167 with a hundred times fewer rolls.
                """),
            new WorkedExample(
                "Two arrows",
                """
                double hit = 0.75;
                Console.WriteLine($"Both hit: {hit * hit:F4}");
                Console.WriteLine($"At least one hits: {1 - (1 - hit) * (1 - hit):F4}");

                System.Random combat = new System.Random(7);
                int tries = 10000;
                int both = 0;
                int atLeastOne = 0;
                for (int i = 0; i < tries; i++)
                {
                    bool first = combat.NextDouble() < hit;
                    bool second = combat.NextDouble() < hit;
                    if (first && second)
                    {
                        both++;
                    }

                    if (first || second)
                    {
                        atLeastOne++;
                    }
                }

                Console.WriteLine($"Rolled both: {(double)both / tries:F4}");
                Console.WriteLine($"Rolled at least one: {(double)atLeastOne / tries:F4}");
                """,
                """
                This prints:

                ```text
                Both hit: 0.5625
                At least one hits: 0.9375
                Rolled both: 0.5692
                Rolled at least one: 0.9384
                ```

                The arrows are independent, so both hitting is 0.75 × 0.75. At least one hitting is everything except both missing, and both missing is 0.25 × 0.25. Ten thousand pairs of arrows, shot from seed 7, land close to both.

                `combat.NextDouble() < hit` is a 75% chance: three quarters of NextDouble's span lies below 0.75.

                **Try this:** make it three arrows. All three hit with 0.75 to the power 3, about 0.422.
                """),
            new WorkedExample(
                "When will the rare drop come?",
                """
                using Emberfall.Rules;

                double rare = 0.014;
                Console.WriteLine($"No rare in one kill: {Chances.Not(rare):F3}");
                Console.WriteLine($"A rare in 50 kills: {Chances.AtLeastOnce(rare, 50):F3}");

                System.Random loot = new System.Random(5);
                int players = 2000;
                int lucky = 0;
                for (int player = 0; player < players; player++)
                {
                    bool found = false;
                    for (int kill = 0; kill < 50; kill++)
                    {
                        if (loot.NextDouble() < rare)
                        {
                            found = true;
                        }
                    }

                    if (found)
                    {
                        lucky++;
                    }
                }

                Console.WriteLine($"Rolled: {lucky} of {players} players, {(double)lucky / players:F3}");

                namespace Emberfall.Rules
                {
                    public static class Chances
                    {
                        public static double Not(double chance) => 1 - chance;

                        public static double Both(double first, double second) => first * second;

                        public static double AtLeastOnce(double chance, int tries) => 1 - Math.Pow(1 - chance, tries);
                    }
                }
                """,
                """
                This prints:

                ```text
                No rare in one kill: 0.986
                A rare in 50 kills: 0.506
                Rolled: 1004 of 2000 players, 0.502
                ```

                Chances keeps the three rules in one tested place. No rare in 50 kills is 0.986 multiplied by itself 50 times, which Math.Pow does; at least one is 1 minus that. Two thousand pretend players, each killing 50 times from one loot generator, agree: about half find a rare.

                Each kill rolls whether or not a rare was found already, so every player uses up exactly 50 numbers.

                **Try this:** change 50 to 100. About three players in four have seen a rare by then: 0.756.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int ways = 1;
                int all = 6;
                Console.WriteLine(ways / all);
                """,
                "What does it print?",
                ["0", "0.167", "0.16666666666666666", "1/6"],
                0,
                "Two ints make integer division, which drops the fraction. Cast one to double first: (double)ways / all."),
            new PredictQuestion(
                """
                double heads = 0.5;
                Console.WriteLine(heads * heads);
                """,
                "Two coin tosses, both heads. What does it print?",
                ["0.25", "1", "0.5", "0.75"],
                0,
                "Two independent chances of 0.5: multiply them. Both heads is one result of four equally likely: HH, HT, TH, TT."),
            new PredictQuestion(
                """
                // Ayla's arrows hit with 0.75. Her last three missed.
                """,
                "What's the chance her next arrow hits?",
                ["0.75: rolls don't remember the last ones", "Higher: a hit is due", "Lower: she's having a bad day", "0.25: the same as a miss"],
                0,
                "Each arrow is independent. Thinking a hit is due after misses is the gambler's fallacy."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.2.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Snake eyes",
                Prompt = """
                    This is the lesson's first program. Change it to work out and roll a total of exactly 2, both dice showing 1, so it prints:

                    ```text
                    Worked out: 1 of 36 = 0.028
                    Rolled: 1037 of 36000 = 0.029
                    ```
                    """,
                StarterCode = """
                    int ways = 0;
                    int all = 0;
                    for (int first = 1; first <= 6; first++)
                    {
                        for (int second = 1; second <= 6; second++)
                        {
                            all++;
                            if (first + second >= 10)
                            {
                                ways++;
                            }
                        }
                    }

                    Console.WriteLine($"Worked out: {ways} of {all} = {(double)ways / all:F3}");

                    System.Random dice = new System.Random(5);
                    int rolls = 36000;
                    int hits = 0;
                    for (int i = 0; i < rolls; i++)
                    {
                        if (dice.Next(1, 7) + dice.Next(1, 7) >= 10)
                        {
                            hits++;
                        }
                    }

                    Console.WriteLine($"Rolled: {hits} of {rolls} = {(double)hits / rolls:F3}");
                    """,
                ExpectedOutput = "Worked out: 1 of 36 = 0.028\nRolled: 1037 of 36000 = 0.029",
                MustContain = ["first + second == 2", "dice.Next(1, 7) + dice.Next(1, 7) == 2"],
                MustNotContain = [">= 10", "1037"],
                Hint = "Both tests change, the counting and the rolling, from 10 or more to exactly 2.",
                Solution = """
                    int ways = 0;
                    int all = 0;
                    for (int first = 1; first <= 6; first++)
                    {
                        for (int second = 1; second <= 6; second++)
                        {
                            all++;
                            if (first + second == 2)
                            {
                                ways++;
                            }
                        }
                    }

                    Console.WriteLine($"Worked out: {ways} of {all} = {(double)ways / all:F3}");

                    System.Random dice = new System.Random(5);
                    int rolls = 36000;
                    int hits = 0;
                    for (int i = 0; i < rolls; i++)
                    {
                        if (dice.Next(1, 7) + dice.Next(1, 7) == 2)
                        {
                            hits++;
                        }
                    }

                    Console.WriteLine($"Rolled: {hits} of {rolls} = {(double)hits / rolls:F3}");
                    """,
            },
            new Exercise
            {
                Id = "6.2.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A natural 1",
                Prompt = """
                    A natural 1 on a twenty-sided die is a fumble. Write a plain program that prints its probability, worked out as 1 divided by 20, then rolls a d20 20,000 times from `new System.Random(3)`, counting the 1s:

                    ```text
                    Worked out: 0.050
                    Rolled: 991 of 20000 = 0.050
                    ```
                    """,
                ExpectedOutput = "Worked out: 0.050\nRolled: 991 of 20000 = 0.050",
                MustContain = ["new System.Random(3)", ".Next(1, 21)", "(double)"],
                MustNotContain = ["991", "Sharpen.Engine"],
                Hint = "1.0 / 20 is 0.05; 1 / 20 would be 0. Count with an int, and cast it before dividing by the number of rolls.",
                Solution = """
                    Console.WriteLine($"Worked out: {1.0 / 20:F3}");

                    System.Random dice = new System.Random(3);
                    int rolls = 20000;
                    int fumbles = 0;
                    for (int i = 0; i < rolls; i++)
                    {
                        if (dice.Next(1, 21) == 1)
                        {
                            fumbles++;
                        }
                    }

                    Console.WriteLine($"Rolled: {fumbles} of {rolls} = {(double)fumbles / rolls:F3}");
                    """,
            },
            new Exercise
            {
                Id = "6.2.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Two criticals",
                Prompt = """
                    A critical hit comes 5% of the time. Write a plain program that works out, to four decimal places, the chance of two critical hits in a row, and the chance of at least one critical in two swings:

                    ```text
                    Two in a row: 0.0025
                    At least one in two: 0.0975
                    ```
                    """,
                ExpectedOutput = "Two in a row: 0.0025\nAt least one in two: 0.0975",
                MustContain = ["0.05", ":F4}"],
                MustNotContain = ["0.0025", "0.0975"],
                Hint = "Both: multiply. At least one: 1 minus the chance of missing both, where missing one is 1 - 0.05.",
                Solution = """
                    double crit = 0.05;
                    Console.WriteLine($"Two in a row: {crit * crit:F4}");
                    Console.WriteLine($"At least one in two: {1 - (1 - crit) * (1 - crit):F4}");
                    """,
            },
            new Exercise
            {
                Id = "6.2.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Not zero",
                Prompt = """
                    This works out the chance of an even number on a six-sided die, but prints 0. Fix the division so it prints:

                    ```text
                    3 of 6: 0.5
                    ```
                    """,
                StarterCode = """
                    int ways = 0;
                    int all = 0;
                    for (int face = 1; face <= 6; face++)
                    {
                        all++;
                        if (face % 2 == 0)
                        {
                            ways++;
                        }
                    }

                    double chance = ways / all;
                    Console.WriteLine($"{ways} of {all}: {chance}");
                    """,
                ExpectedOutput = "3 of 6: 0.5",
                MustContain = ["(double)ways / all"],
                MustNotContain = ["0.5"],
                Hint = "ways / all divides two ints, and the fraction is gone before the answer reaches the double. Cast one of them first.",
                Solution = """
                    int ways = 0;
                    int all = 0;
                    for (int face = 1; face <= 6; face++)
                    {
                        all++;
                        if (face % 2 == 0)
                        {
                            ways++;
                        }
                    }

                    double chance = (double)ways / all;
                    Console.WriteLine($"{ways} of {all}: {chance}");
                    """,
            },
            new Exercise
            {
                Id = "6.2.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: 15 or more on three dice",
                Prompt = """
                    Without looking back, write a plain program that counts, with three nested loops, how many of the 216 ways three six-sided dice can land make 15 or more, and prints the probability to three decimal places. Then roll three dice 21,600 times from `new System.Random(2)`, rolling the first, second and third die in that order, and count:

                    ```text
                    Worked out: 20 of 216 = 0.093
                    Rolled: 1966 of 21600 = 0.091
                    ```
                    """,
                ExpectedOutput = "Worked out: 20 of 216 = 0.093\nRolled: 1966 of 21600 = 0.091",
                MustContain = ["new System.Random(2)", "(double)"],
                MustNotContain = ["1966", "Sharpen.Engine"],
                Hint = "Each loop runs from 1 to 6, one per die, and the innermost one counts. Rolling, add three Next(1, 7) calls in one sum.",
                Solution = """
                    int ways = 0;
                    int all = 0;
                    for (int first = 1; first <= 6; first++)
                    {
                        for (int second = 1; second <= 6; second++)
                        {
                            for (int third = 1; third <= 6; third++)
                            {
                                all++;
                                if (first + second + third >= 15)
                                {
                                    ways++;
                                }
                            }
                        }
                    }

                    Console.WriteLine($"Worked out: {ways} of {all} = {(double)ways / all:F3}");

                    System.Random dice = new System.Random(2);
                    int rolls = 21600;
                    int hits = 0;
                    for (int i = 0; i < rolls; i++)
                    {
                        if (dice.Next(1, 7) + dice.Next(1, 7) + dice.Next(1, 7) >= 15)
                        {
                            hits++;
                        }
                    }

                    Console.WriteLine($"Rolled: {hits} of {rolls} = {(double)hits / rolls:F3}");
                    """,
            },
            new Exercise
            {
                Id = "6.2.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "How long until a rare?",
                Prompt = """
                    Write `Chances` from the lesson, a static class in namespace Emberfall.Rules with `Not`, `Both` and `AtLeastOnce(double chance, int tries)`. Use AtLeastOnce to print, for a 1.4% rare drop, the chance of at least one rare in 10, 50 and 100 kills:

                    ```text
                    10 kills: 0.132
                    50 kills: 0.506
                    100 kills: 0.756
                    ```
                    """,
                ExpectedOutput = "10 kills: 0.132\n50 kills: 0.506\n100 kills: 0.756",
                MustContain = ["public static class Chances", "Math.Pow(", "Chances.AtLeastOnce(0.014,"],
                MustNotContain = ["0.132", "0.506"],
                Hint = "AtLeastOnce is 1 minus the chance of never: (1 - chance) to the power of tries. An array of the kill counts and a foreach print the three lines.",
                Solution = """
                    using Emberfall.Rules;

                    foreach (int kills in new[] { 10, 50, 100 })
                    {
                        Console.WriteLine($"{kills} kills: {Chances.AtLeastOnce(0.014, kills):F3}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Chances
                        {
                            public static double Not(double chance) => 1 - chance;

                            public static double Both(double first, double second) => first * second;

                            public static double AtLeastOnce(double chance, int tries) => 1 - Math.Pow(1 - chance, tries);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Three hits in a row",
                Prompt = """
                    Ayla's arrows hit with 0.75. Write a plain program that works out the chance of three hits in a row, then shoots 10,000 volleys of three arrows from `new System.Random(4)`, each arrow `NextDouble() < 0.75`, rolled in order, counting the volleys where all three hit:

                    ```text
                    Worked out: 0.422
                    Rolled: 4213 of 10000 = 0.421
                    ```
                    """,
                ExpectedOutput = "Worked out: 0.422\nRolled: 4213 of 10000 = 0.421",
                MustContain = ["new System.Random(4)", ".NextDouble() < 0.75", "Math.Pow(0.75, 3)"],
                MustNotContain = ["4213", "Sharpen.Engine"],
                Hint = "Roll the three arrows into three bools before testing them, so each volley always uses exactly three numbers. && joins them.",
                Solution = """
                    Console.WriteLine($"Worked out: {Math.Pow(0.75, 3):F3}");

                    System.Random combat = new System.Random(4);
                    int volleys = 10000;
                    int allHit = 0;
                    for (int i = 0; i < volleys; i++)
                    {
                        bool first = combat.NextDouble() < 0.75;
                        bool second = combat.NextDouble() < 0.75;
                        bool third = combat.NextDouble() < 0.75;
                        if (first && second && third)
                        {
                            allHit++;
                        }
                    }

                    Console.WriteLine($"Rolled: {allHit} of {volleys} = {(double)allHit / volleys:F3}");
                    """,
            },
            new Exercise
            {
                Id = "6.2.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Is a six ever due?",
                Prompt = """
                    Test the gambler's fallacy. Write a plain program that rolls a six-sided die 60,000 times from `new System.Random(6)`. Keep the previous roll. For every roll after the first, count how often it was a 6 after a 6, and how often it was a 6 after anything else, and how many rolls followed each:

                    ```text
                    After a 6: 1667 sixes in 9993 rolls, 0.167
                    After anything else: 8325 sixes in 50006 rolls, 0.166
                    ```

                    A six is no less likely just after a six.
                    """,
                ExpectedOutput = "After a 6: 1667 sixes in 9993 rolls, 0.167\nAfter anything else: 8325 sixes in 50006 rolls, 0.166",
                MustContain = ["new System.Random(6)", "(double)"],
                MustNotContain = ["1667", "9993", "Sharpen.Engine"],
                Hint = "Roll the first one before the loop, as the previous roll. The loop then runs 59,999 times: roll, count into one pair of counters or the other depending on the previous roll, then make this roll the previous one.",
                Solution = """
                    System.Random dice = new System.Random(6);
                    int previous = dice.Next(1, 7);
                    int afterSix = 0;
                    int sixesAfterSix = 0;
                    int afterOther = 0;
                    int sixesAfterOther = 0;
                    for (int i = 1; i < 60000; i++)
                    {
                        int roll = dice.Next(1, 7);
                        if (previous == 6)
                        {
                            afterSix++;
                            if (roll == 6)
                            {
                                sixesAfterSix++;
                            }
                        }
                        else
                        {
                            afterOther++;
                            if (roll == 6)
                            {
                                sixesAfterOther++;
                            }
                        }

                        previous = roll;
                    }

                    Console.WriteLine($"After a 6: {sixesAfterSix} sixes in {afterSix} rolls, {(double)sixesAfterSix / afterSix:F3}");
                    Console.WriteLine($"After anything else: {sixesAfterOther} sixes in {afterOther} rolls, {(double)sixesAfterOther / afterOther:F3}");
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.2.5.pc1",
                Title = "Chances, tested in Unity",
                Steps = """
                    1. Open Practice and the Test Runner (Window > General > Test Runner).
                    2. In Assets/Scripts/Rules, make a MonoBehaviour Script called Chances, and replace everything in it with the first file below. Math needs `using System;`.
                    3. In Assets/Scripts/Tests, choose Assets > Create > Testing > C# Test Script, name it ChancesTests, and give it the second file. Chances are doubles, so each test checks with Within (lesson 5.11.5).
                    4. Save both, switch to Unity, and click Run All in the EditMode tab.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public static class Chances
                        {
                            public static double Not(double chance) => 1 - chance;

                            public static double Both(double first, double second) => first * second;

                            public static double AtLeastOnce(double chance, int tries) => 1 - Math.Pow(1 - chance, tries);
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ChancesTests
                    {
                        [Test]
                        public void A_miss_is_what_a_hit_leaves()
                        {
                            Assert.That(Chances.Not(0.75), Is.EqualTo(0.25).Within(0.0001));
                        }

                        [Test]
                        public void Two_hits_in_a_row_multiply()
                        {
                            Assert.That(Chances.Both(0.75, 0.75), Is.EqualTo(0.5625).Within(0.0001));
                        }

                        [Test]
                        public void At_least_one_hit_in_two_is_one_minus_two_misses()
                        {
                            Assert.That(Chances.AtLeastOnce(0.75, 2), Is.EqualTo(0.9375).Within(0.0001));
                        }

                        [Test]
                        public void About_half_of_players_see_a_rare_in_50_kills()
                        {
                            Assert.That(Chances.AtLeastOnce(0.014, 50), Is.EqualTo(0.506).Within(0.001));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists ChancesTests under Emberfall.Tests with its four tests, and Run All gives each a green tick, along with every test from earlier lessons.
                    """,
                Troubleshooting = """
                    - `The name 'Math' does not exist in the current context`: Chances.cs is missing `using System;`.
                    - ChancesTests can't find Chances: Chances.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - A test fails with `But was:  0.50600...`, a hair from 0.506: Within is missing, and doubles rarely come out exact.
                    - ChancesTests isn't in the EditMode tab: it's not in Assets/Scripts/Tests, the folder with Emberfall.Tests.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.2.5.d1",
                Prompt = """
                    A critical hit should come on a natural 20 only: a chance of 1 in 20, 0.05. But this counts 19 or more, two faces of twenty, and its rolled share comes out at twice that:

                    ```text
                    Criticals: 2000 of 20000 = 0.100
                    ```

                    Fix the test so only a 20 is critical, and it prints:

                    ```text
                    Criticals: 999 of 20000 = 0.050
                    ```
                    """,
                BrokenCode = """
                    System.Random combat = new System.Random(9);
                    int swings = 20000;
                    int crits = 0;
                    for (int i = 0; i < swings; i++)
                    {
                        if (combat.Next(1, 21) >= 19)
                        {
                            crits++;
                        }
                    }

                    Console.WriteLine($"Criticals: {crits} of {swings} = {(double)crits / swings:F3}");
                    """,
                ExpectedOutput = "Criticals: 999 of 20000 = 0.050",
                Hint = "Count the faces the test lets through: 19 and 20 are two of twenty. A natural 20 is one face.",
                Solution = """
                    System.Random combat = new System.Random(9);
                    int swings = 20000;
                    int crits = 0;
                    for (int i = 0; i < swings; i++)
                    {
                        if (combat.Next(1, 21) == 20)
                        {
                            crits++;
                        }
                    }

                    Console.WriteLine($"Criticals: {crits} of {swings} = {(double)crits / swings:F3}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is the probability of rolling 5 or 6 on a six-sided die?",
                null,
                ["2/6, about 0.333", "5/6", "1/6", "0.5"],
                0,
                "Two of the six equally likely faces: 2 divided by 6."),
            new QuizQuestion(
                "Two independent arrows each hit with 0.6. What's the chance both hit?",
                null,
                ["0.36", "1.2", "0.6", "0.84"],
                0,
                "Independent chances multiply: 0.6 × 0.6. Adding would pass 1, which no probability can."),
            new QuizQuestion(
                "How do you work out the chance of at least one hit in three tries?",
                null,
                ["1 minus the chance that all three miss", "The hit chance times 3", "The hit chance to the power 3", "1 minus the hit chance"],
                0,
                "At least one is everything except none. All three missing is (1 - p) to the power 3."),
            new QuizQuestion(
                "Why is a total of 7 likelier than a 12 on two dice?",
                null,
                ["Six of the 36 equally likely pairs make 7, and only one makes 12", "7 is in the middle of the die", "The dice are heavier on one side", "It isn't: every total is equally likely"],
                0,
                "Count pairs, not totals. 1+6, 2+5, 3+4, 4+3, 5+2 and 6+1 all make 7; only 6+6 makes 12."),
            new QuizQuestion(
                "You roll a chance 36,000 times with a seed. What should the rolled share look like?",
                null,
                ["Close to the worked-out probability, but not exactly it", "Exactly the worked-out probability", "Nothing like it, because it's random", "Always a little below it"],
                0,
                "Rolled shares wobble around the true chance, and many rolls make the wobble small. Exactly equal would be a coincidence."),
        ],
        RecapCards =
        [
            new RecapCard("6.2.5.c1", "What is probability?", "How likely something is, from 0 (never) to 1 (always). With equally likely results, the ways it happens divided by all the ways."),
            new RecapCard("6.2.5.c2", "What are independent events, and how do you get the chance of both?", "Chances that don't affect each other, such as two separate rolls. Multiply their probabilities."),
            new RecapCard("6.2.5.c3", "What's the chance of at least one success in n tries?", "1 minus the chance of none: 1 - (1 - p) to the power n."),
            new RecapCard("6.2.5.c4", "What is the gambler's fallacy?", "Believing a chance is due because it hasn't come up lately. Independent rolls don't remember."),
        ],
    };

    private static LessonContent ExpectedValue() => new()
    {
        LessonId = "6.2.6",
        Concept = """
            **Expected value** is what a roll gives on average over many tries: each result times its probability, all added up. A six-sided die shows 1 to 6, each with probability 1/6, so its expected value is 1/6 + 2/6 + 3/6 + 4/6 + 5/6 + 6/6 = 3.5. No die ever shows 3.5, but roll it a thousand times and the average comes very close.

            **Why you'd want it.** Is an axe that does 2d6+1 better than a sword that does 1d8+2? How many rounds should a grey wolf take to kill? Emberfall's design sets budgets like "3 to 4 rounds for a normal enemy at levels 1 to 9". Expected value turns dice and chances into one number you can compare, budget and balance with, before anyone plays.

            Think of a market stall selling scratch cards: one card in four wins 8 gold, the rest win nothing. Any one card wins 8 or 0, but on average each is worth 2 gold, and over a season of sales that's what the stall pays out.

            **The smallest program:** worked out, then checked.

            ```
            int sides = 6;
            double expected = 0;
            for (int face = 1; face <= sides; face++)
            {
                expected += face * (1.0 / sides);
            }

            Console.WriteLine($"Worked out: {expected:F2}");

            System.Random dice = new System.Random(3);
            int rolls = 60000;
            int total = 0;
            for (int i = 0; i < rolls; i++)
            {
                total += dice.Next(1, sides + 1);
            }

            Console.WriteLine($"Average of {rolls} rolls: {(double)total / rolls:F3}");
            ```

            ```text
            Worked out: 3.50
            Average of 60000 rolls: 3.502
            ```

            **Piece by piece:**

            - Each face's probability is `1.0 / sides`; the 1.0 keeps it a double. Each face adds itself times that.
            - The check adds up 60,000 rolls and divides by how many there were, casting first. It lands within a few thousandths of 3.5.

            **Shortcuts.** For one die of n sides, the expected value is (n + 1) / 2: 3.5 for a d6, 10.5 for a d20. Expected values add, so dice notation's is the dice's plus the modifier: 2d6+3 is 3.5 + 3.5 + 3 = 10. In DiceRoll:

            ```
            public double Average => Count * (Sides + 1) / 2.0 + Modifier;
            ```

            **Chances multiply in.** A swing that hits with 0.75 for 2d6+3 does 10 three times in four, and 0 otherwise: 0.75 × 10 + 0.25 × 0 = 7.5 a swing. A grey wolf with 30 health takes about 30 / 7.5 = 4 swings: right in the design's budget.

            **The rules:**

            1. Expected value: each result times its probability, all added up.
            2. One die: (sides + 1) / 2. Dice notation: Count × (Sides + 1) / 2 + Modifier.
            3. Expected values add; a chance multiplies: hit chance × damage on a hit.
            4. Divide with a double: 2.0, not 2.
            5. Check the working out by averaging many seeded rolls.

            **Common mistakes:**

            - `(Sides + 1) / 2` with ints. For a d6 that's 3, not 3.5: integer division again.
            - Forgetting the misses: 2d6+3 averages 10 on a hit, but 7.5 a swing.
            - Expecting the expected value to come up. A d6 never rolls 3.5; it's what rolls average to.
            - Judging dice by their average alone. 1d12 and 2d6 average 6.5 and 7, but feel very different; lesson 6.2.9 shows why.
            """,
        UnderTheHood = """
            **Why the formula works.** A die's faces are evenly spread from 1 to n, so their average is halfway between the ends: (1 + n) / 2. Rolling two dice and adding is the same as adding two averages, because each die's rolls average out on their own. That's why expected values add, even when the dice are different.

            **A weighted average.** Expected value is an average where each result counts as often as it's likely. A chest that's 50% 2 gold, 30% 5 gold and 20% 20 gold is worth 0.5 × 2 + 0.3 × 5 + 0.2 × 20 = 6.5 gold on average, even though it never holds 6.5.

            **A rough guess, not a promise.** Health divided by expected damage gives a first guess at rounds to kill. Real fights take a little longer: a 30-health wolf with 2 left still needs a whole swing, and the extra damage of that last blow is wasted. Lesson 7.5.12 simulates thousands of whole fights to get the real number; this lesson's challenge does a small version.
            """,
        Examples =
        [
            new WorkedExample(
                "The average of a die",
                """
                int sides = 6;
                double expected = 0;
                for (int face = 1; face <= sides; face++)
                {
                    expected += face * (1.0 / sides);
                }

                Console.WriteLine($"Worked out: {expected:F2}");

                System.Random dice = new System.Random(3);
                int rolls = 60000;
                int total = 0;
                for (int i = 0; i < rolls; i++)
                {
                    total += dice.Next(1, sides + 1);
                }

                Console.WriteLine($"Average of {rolls} rolls: {(double)total / rolls:F3}");
                """,
                """
                This prints:

                ```text
                Worked out: 3.50
                Average of 60000 rolls: 3.502
                ```

                The working out adds each face times a sixth: 3.5. The rolls, all 60,000 of them, add up to 210,144, which averages 3.502.

                **Try this:** set sides to 4. The working out says 2.50, and the rolls agree, near enough.
                """),
            new WorkedExample(
                "Three weapons, compared",
                """
                using Emberfall.Rules;

                System.Random combat = new System.Random(1);
                foreach (string text in new[] { "1d4+3", "1d8+2", "2d6+1" })
                {
                    DiceRoll roll = DiceRoll.Parse(text);
                    int total = 0;
                    for (int i = 0; i < 10000; i++)
                    {
                        total += roll.Roll(combat);
                    }

                    Console.WriteLine($"{roll,-6} {roll.Min,2} to {roll.Max,2}, average {roll.Average:F1}, rolled {(double)total / 10000:F2}");
                }

                namespace Emberfall.Rules
                {
                    public class DiceRoll
                    {
                        private DiceRoll(int count, int sides, int modifier)
                        {
                            Count = count;
                            Sides = sides;
                            Modifier = modifier;
                        }

                        public int Count { get; }

                        public int Sides { get; }

                        public int Modifier { get; }

                        public int Min => Count + Modifier;

                        public int Max => Count * Sides + Modifier;

                        public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                        public static DiceRoll Parse(string text)
                        {
                            string notation = text.Replace(" ", "").ToLowerInvariant();
                            int d = notation.IndexOf('d');
                            if (d < 0)
                            {
                                throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                            }

                            string rest = notation.Substring(d + 1);
                            int sign = rest.IndexOf('+');
                            if (sign < 0)
                            {
                                sign = rest.IndexOf('-');
                            }

                            int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                            int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                            int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                            if (count < 1 || sides < 2)
                            {
                                throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                            }

                            return new DiceRoll(count, sides, modifier);
                        }

                        public int Roll(System.Random random)
                        {
                            int total = Modifier;
                            for (int die = 1; die <= Count; die++)
                            {
                                total += random.Next(1, Sides + 1);
                            }

                            return total;
                        }

                        public override string ToString()
                        {
                            if (Modifier > 0)
                            {
                                return $"{Count}d{Sides}+{Modifier}";
                            }

                            return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                        }

                        private static int Number(string part, string text)
                        {
                            if (!int.TryParse(part, out int number))
                            {
                                throw new FormatException($"'{text}' isn't dice notation.");
                            }

                            return number;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                1d4+3   4 to  7, average 5.5, rolled 5.49
                1d8+2   3 to 10, average 6.5, rolled 6.45
                2d6+1   3 to 13, average 8.0, rolled 7.98
                ```

                DiceRoll has grown an Average: two dice of 3.5, plus 1, is 8 for the axe. The dagger's 1d4+3 never rolls below 4, but averages less than the sword's 1d8+2, which can roll a 3. Ten thousand rolls of each agree with the working out.

                **Try this:** add `"3d4"`. It averages 7.5, between the sword and the axe.
                """),
            new WorkedExample(
                "Damage per swing",
                """
                using Emberfall.Rules;

                double hit = 0.75;
                DiceRoll damage = DiceRoll.Parse("2d6+3");
                Console.WriteLine($"Worked out: {hit * damage.Average:F2} a swing");

                System.Random combat = new System.Random(8);
                int swings = 10000;
                int total = 0;
                for (int i = 0; i < swings; i++)
                {
                    if (combat.NextDouble() < hit)
                    {
                        total += damage.Roll(combat);
                    }
                }

                Console.WriteLine($"Swung: {(double)total / swings:F2} a swing");

                namespace Emberfall.Rules
                {
                    public class DiceRoll
                    {
                        private DiceRoll(int count, int sides, int modifier)
                        {
                            Count = count;
                            Sides = sides;
                            Modifier = modifier;
                        }

                        public int Count { get; }

                        public int Sides { get; }

                        public int Modifier { get; }

                        public int Min => Count + Modifier;

                        public int Max => Count * Sides + Modifier;

                        public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                        public static DiceRoll Parse(string text)
                        {
                            string notation = text.Replace(" ", "").ToLowerInvariant();
                            int d = notation.IndexOf('d');
                            if (d < 0)
                            {
                                throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                            }

                            string rest = notation.Substring(d + 1);
                            int sign = rest.IndexOf('+');
                            if (sign < 0)
                            {
                                sign = rest.IndexOf('-');
                            }

                            int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                            int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                            int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                            if (count < 1 || sides < 2)
                            {
                                throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                            }

                            return new DiceRoll(count, sides, modifier);
                        }

                        public int Roll(System.Random random)
                        {
                            int total = Modifier;
                            for (int die = 1; die <= Count; die++)
                            {
                                total += random.Next(1, Sides + 1);
                            }

                            return total;
                        }

                        public override string ToString()
                        {
                            if (Modifier > 0)
                            {
                                return $"{Count}d{Sides}+{Modifier}";
                            }

                            return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                        }

                        private static int Number(string part, string text)
                        {
                            if (!int.TryParse(part, out int number))
                            {
                                throw new FormatException($"'{text}' isn't dice notation.");
                            }

                            return number;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Worked out: 7.50 a swing
                Swung: 7.51 a swing
                ```

                A hit is worth 10 on average, and three swings in four hit, so a swing is worth 7.5. The simulation swings 10,000 times, rolling damage only when the swing hits, and divides by all the swings, misses included.

                **Try this:** divide by the number of hits instead of swings. It comes out near 10: the average of a hit, not of a swing.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                DiceRoll roll = DiceRoll.Parse("1d8");
                Console.WriteLine(roll.Average);
                """,
                "What does it print?",
                ["4.5", "4", "8", "5"],
                0,
                "(8 + 1) / 2.0 is 4.5: halfway between 1 and 8."),
            new PredictQuestion(
                """
                int sides = 6;
                Console.WriteLine((sides + 1) / 2);
                """,
                "What does it print?",
                ["3", "3.5", "4", "3.0"],
                0,
                "Two ints make integer division, which drops the half. Divide by 2.0 for 3.5."),
            new PredictQuestion(
                """
                // The sword: 2d6, hits with 0.7.
                // The hammer: 1d12, hits with 0.8.
                """,
                "Which does more damage a swing, on average?",
                ["The hammer: 0.8 × 6.5 = 5.2, against 0.7 × 7 = 4.9", "The sword: 2d6 averages more than 1d12", "They're the same: both go up to 12", "You can't tell without rolling"],
                0,
                "The sword's dice average more, but it misses more often. Expected value weighs both."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.2.6.e1",
                Tier = ExerciseTier.Core,
                Title = "The average of a d20",
                Prompt = """
                    This is the lesson's first program. Make it work out and check a twenty-sided die instead, so it prints:

                    ```text
                    Worked out: 10.50
                    Average of 60000 rolls: 10.504
                    ```
                    """,
                StarterCode = """
                    int sides = 6;
                    double expected = 0;
                    for (int face = 1; face <= sides; face++)
                    {
                        expected += face * (1.0 / sides);
                    }

                    Console.WriteLine($"Worked out: {expected:F2}");

                    System.Random dice = new System.Random(3);
                    int rolls = 60000;
                    int total = 0;
                    for (int i = 0; i < rolls; i++)
                    {
                        total += dice.Next(1, sides + 1);
                    }

                    Console.WriteLine($"Average of {rolls} rolls: {(double)total / rolls:F3}");
                    """,
                ExpectedOutput = "Worked out: 10.50\nAverage of 60000 rolls: 10.504",
                MustContain = ["int sides = 20;", "dice.Next(1, sides + 1)"],
                MustNotContain = ["10.50"],
                Hint = "Everything is worked out from sides, so only one number changes.",
                Solution = """
                    int sides = 20;
                    double expected = 0;
                    for (int face = 1; face <= sides; face++)
                    {
                        expected += face * (1.0 / sides);
                    }

                    Console.WriteLine($"Worked out: {expected:F2}");

                    System.Random dice = new System.Random(3);
                    int rolls = 60000;
                    int total = 0;
                    for (int i = 0; i < rolls; i++)
                    {
                        total += dice.Next(1, sides + 1);
                    }

                    Console.WriteLine($"Average of {rolls} rolls: {(double)total / rolls:F3}");
                    """,
            },
            new Exercise
            {
                Id = "6.2.6.e2",
                Tier = ExerciseTier.Core,
                Title = "What's a chest worth?",
                Prompt = """
                    A chest holds 2 gold with probability 0.5, 5 gold with 0.3, and 20 gold with 0.2. Write a plain program with the amounts in one array and the chances in another, that adds up each amount times its chance, and prints the expected value to two decimal places:

                    ```text
                    A chest is worth 6.50 gold on average.
                    ```
                    """,
                ExpectedOutput = "A chest is worth 6.50 gold on average.",
                MustContain = ["[2, 5, 20]", "[0.5, 0.3, 0.2]", ":F2}"],
                MustNotContain = ["6.50", "6.5 "],
                Hint = "A for loop over the indexes, adding amounts[i] * chances[i] to a double that starts at 0.",
                Solution = """
                    int[] amounts = [2, 5, 20];
                    double[] chances = [0.5, 0.3, 0.2];
                    double expected = 0;
                    for (int i = 0; i < amounts.Length; i++)
                    {
                        expected += amounts[i] * chances[i];
                    }

                    Console.WriteLine($"A chest is worth {expected:F2} gold on average.");
                    """,
            },
            new Exercise
            {
                Id = "6.2.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Averages without rolling",
                Prompt = """
                    Write a plain program with a method `Average(int count, int sides, int modifier)` that gives back a roll's expected value with the lesson's shortcut. Print it for a dagger (1d4+3), a sword (1d8+2) and an axe (2d6+1), to one decimal place:

                    ```text
                    Dagger: 5.5
                    Sword: 6.5
                    Axe: 8.0
                    ```
                    """,
                ExpectedOutput = "Dagger: 5.5\nSword: 6.5\nAxe: 8.0",
                MustContain = ["double Average(int count, int sides, int modifier)", "/ 2.0", ":F1}"],
                MustNotContain = ["5.5", "6.5", "8.0", "Sharpen.Engine"],
                Hint = "count * (sides + 1) / 2.0 + modifier. The 2.0 makes the division keep its half.",
                Solution = """
                    Console.WriteLine($"Dagger: {Average(1, 4, 3):F1}");
                    Console.WriteLine($"Sword: {Average(1, 8, 2):F1}");
                    Console.WriteLine($"Axe: {Average(2, 6, 1):F1}");

                    double Average(int count, int sides, int modifier) => count * (sides + 1) / 2.0 + modifier;
                    """,
            },
            new Exercise
            {
                Id = "6.2.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Half a point missing",
                Prompt = """
                    This DiceRoll's Average loses the half: it says a d6 averages 3. Fix it so it prints:

                    ```text
                    1d6: 3.5
                    1d8: 4.5
                    3d4-1: 6.5
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    foreach (string text in new[] { "1d6", "1d8", "3d4-1" })
                    {
                        DiceRoll roll = DiceRoll.Parse(text);
                        Console.WriteLine($"{roll}: {roll.Average}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public double Average => Count * (Sides + 1) / 2 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "1d6: 3.5\n1d8: 4.5\n3d4-1: 6.5",
                MustContain = ["(Sides + 1) / 2.0"],
                Hint = "Every value in the sum is an int, so the division drops its half before the double ever sees it.",
                Solution = """
                    using Emberfall.Rules;

                    foreach (string text in new[] { "1d6", "1d8", "3d4-1" })
                    {
                        DiceRoll roll = DiceRoll.Parse(text);
                        Console.WriteLine($"{roll}: {roll.Average}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: a spear's swing",
                Prompt = """
                    Without looking back, write a plain program for a spear that hits with 0.6 and does 1d8+2 on a hit. Work out the expected damage a swing, then check it: swing 10,000 times from `new System.Random(11)`, each swing rolling `NextDouble()` first and, only on a hit, the damage, a d8 with `Next(1, 9)` plus 2. Average over every swing:

                    ```text
                    Worked out: 3.90 a swing
                    Swung: 3.90 a swing
                    ```
                    """,
                ExpectedOutput = "Worked out: 3.90 a swing\nSwung: 3.90 a swing",
                MustContain = ["new System.Random(11)", ".NextDouble() < ", ".Next(1, 9)"],
                MustNotContain = ["3.90", "Sharpen.Engine"],
                Hint = "A hit is worth (8 + 1) / 2.0 + 2 on average. In the loop, add damage only inside the if; divide by all 10,000 swings at the end.",
                Solution = """
                    double hit = 0.6;
                    double average = (8 + 1) / 2.0 + 2;
                    Console.WriteLine($"Worked out: {hit * average:F2} a swing");

                    System.Random combat = new System.Random(11);
                    int swings = 10000;
                    int total = 0;
                    for (int i = 0; i < swings; i++)
                    {
                        if (combat.NextDouble() < hit)
                        {
                            total += combat.Next(1, 9) + 2;
                        }
                    }

                    Console.WriteLine($"Swung: {(double)total / swings:F2} a swing");
                    """,
            },
            new Exercise
            {
                Id = "6.2.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Hammer or sword?",
                Prompt = """
                    Write a plain program with a method `PerSwing(double hit, int count, int sides)` that gives back the expected damage a swing: the hit chance times the dice's average. Compare a hammer, 1d12 hitting with 0.8, and a sword, 2d6 hitting with 0.7, and say which is better on average:

                    ```text
                    Hammer: 5.20 a swing
                    Sword: 4.90 a swing
                    The hammer is better on average.
                    ```
                    """,
                ExpectedOutput = "Hammer: 5.20 a swing\nSword: 4.90 a swing\nThe hammer is better on average.",
                MustContain = ["double PerSwing(double hit, int count, int sides)", "/ 2.0"],
                MustNotContain = ["5.20", "4.90", "Sharpen.Engine"],
                Hint = "Keep each weapon's expected value in a variable, so you can print it and compare the two with ?: for the last line.",
                Solution = """
                    double hammer = PerSwing(0.8, 1, 12);
                    double sword = PerSwing(0.7, 2, 6);
                    Console.WriteLine($"Hammer: {hammer:F2} a swing");
                    Console.WriteLine($"Sword: {sword:F2} a swing");
                    Console.WriteLine(hammer > sword ? "The hammer is better on average." : "The sword is better on average.");

                    double PerSwing(double hit, int count, int sides) => hit * count * (sides + 1) / 2.0;
                    """,
            },
            new Exercise
            {
                Id = "6.2.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Critical hits count too",
                Prompt = """
                    This works out a swing's expected damage without critical hits. One hit in ten is critical and does double damage, so a hit is worth 1.1 times its average. Add a second line for that:

                    ```text
                    Without criticals: 7.50 a swing
                    With criticals: 8.25 a swing
                    ```
                    """,
                StarterCode = """
                    double hit = 0.75;
                    double average = 2 * (6 + 1) / 2.0 + 3;
                    Console.WriteLine($"Without criticals: {hit * average:F2} a swing");
                    """,
                ExpectedOutput = "Without criticals: 7.50 a swing\nWith criticals: 8.25 a swing",
                MustContain = ["0.1", "With criticals: {"],
                MustNotContain = ["8.25"],
                Hint = "A critical adds one more average hit, one time in ten: the hit is worth average × (1 + 0.1).",
                Solution = """
                    double hit = 0.75;
                    double average = 2 * (6 + 1) / 2.0 + 3;
                    double critical = 0.1;
                    Console.WriteLine($"Without criticals: {hit * average:F2} a swing");
                    Console.WriteLine($"With criticals: {hit * average * (1 + critical):F2} a swing");
                    """,
            },
            new Exercise
            {
                Id = "6.2.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "How many rounds to kill a wolf?",
                Prompt = """
                    A grey wolf has 30 health. Ayla hits with 0.75 for 2d6+3. Write a plain program that prints the expected damage a round, and the rough guess for rounds to kill, health divided by that. Then simulate 2,000 fights from `new System.Random(14)`: in each, a fresh wolf, and round after round, `NextDouble()` for the hit, then, on a hit only, two `Next(1, 7)` plus 3. Count the rounds until the wolf is at 0 or below, and print the average over all the fights:

                    ```text
                    Expected damage a round: 7.50
                    Rough guess: 4.0 rounds
                    Simulated: 4.59 rounds on average over 2000 fights
                    ```

                    The real fights take longer than the guess: the last blow is often more than the wolf needed.
                    """,
                ExpectedOutput = "Expected damage a round: 7.50\nRough guess: 4.0 rounds\nSimulated: 4.59 rounds on average over 2000 fights",
                MustContain = ["new System.Random(14)", ".NextDouble() < ", "while ("],
                MustNotContain = ["4.59", "7.50", "Sharpen.Engine"],
                Hint = "An outer for loop for the fights, and inside it a while loop for the rounds, which adds 1 to the round count every time round. Keep a running total of rounds across all fights.",
                Solution = """
                    double hit = 0.75;
                    double perRound = hit * (2 * (6 + 1) / 2.0 + 3);
                    int health = 30;
                    Console.WriteLine($"Expected damage a round: {perRound:F2}");
                    Console.WriteLine($"Rough guess: {health / perRound:F1} rounds");

                    System.Random combat = new System.Random(14);
                    int fights = 2000;
                    int allRounds = 0;
                    for (int fight = 0; fight < fights; fight++)
                    {
                        int wolfHealth = health;
                        while (wolfHealth > 0)
                        {
                            allRounds++;
                            if (combat.NextDouble() < hit)
                            {
                                wolfHealth -= combat.Next(1, 7) + combat.Next(1, 7) + 3;
                            }
                        }
                    }

                    Console.WriteLine($"Simulated: {(double)allRounds / fights:F2} rounds on average over {fights} fights");
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.2.6.pc1",
                Title = "Average, tested in Unity",
                Steps = """
                    1. Open Practice. Open Assets/Scripts/Rules/DiceRoll.cs, and add the Average property under Max, as the line below shows. Save.
                    2. In Assets/Scripts/Tests, make a C# Test Script called DiceRollTests, and replace everything in it with the second file below: [TestCase] (lesson 5.11.3) checks the average of four notations, and two more tests check the lowest and highest rolls.
                    3. Switch to Unity, open the Test Runner, and click Run All in the EditMode tab.

                    ```
                    public double Average => Count * (Sides + 1) / 2.0 + Modifier;
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class DiceRollTests
                    {
                        [TestCase("1d6", 3.5)]
                        [TestCase("d20", 10.5)]
                        [TestCase("2d6+3", 10.0)]
                        [TestCase("3d4-1", 6.5)]
                        public void Average_is_the_dice_plus_the_modifier(string notation, double average)
                        {
                            Assert.That(DiceRoll.Parse(notation).Average, Is.EqualTo(average).Within(0.0001));
                        }

                        [Test]
                        public void The_lowest_roll_is_every_die_showing_1()
                        {
                            Assert.That(DiceRoll.Parse("2d6+3").Min, Is.EqualTo(5));
                        }

                        [Test]
                        public void The_highest_roll_is_every_die_showing_its_top()
                        {
                            Assert.That(DiceRoll.Parse("2d6+3").Max, Is.EqualTo(15));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists DiceRollTests with six tests: the four cases of Average_is_the_dice_plus_the_modifier, each with its notation and average in brackets, and the two others. Run All turns all of them green, with the earlier tests.
                    """,
                Troubleshooting = """
                    - The d20 case fails with `But was:  10`: Average divides by 2, not 2.0.
                    - Red errors after step 1: the line went inside another property's braces, or outside the class. It belongs beside Min and Max.
                    - DiceRollTests can't find DiceRoll: DiceRoll.cs, from lesson 6.2.4's task, must be in Assets/Scripts/Rules, in namespace Emberfall.Rules.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.2.6.d1",
                Prompt = """
                    The working out and the simulation disagree: one says 10.00 a swing, the other 7.45. The simulation is right; the working out forgets something. Fix it so both agree:

                    ```text
                    Worked out: 7.50 a swing
                    Swung: 7.45 a swing
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    double hit = 0.75;
                    DiceRoll damage = DiceRoll.Parse("2d6+3");
                    Console.WriteLine($"Worked out: {damage.Average:F2} a swing");

                    System.Random combat = new System.Random(5);
                    int swings = 10000;
                    int total = 0;
                    for (int i = 0; i < swings; i++)
                    {
                        if (combat.NextDouble() < hit)
                        {
                            total += damage.Roll(combat);
                        }
                    }

                    Console.WriteLine($"Swung: {(double)total / swings:F2} a swing");

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Worked out: 7.50 a swing\nSwung: 7.45 a swing",
                Hint = "Average is what a hit does. What happens on the swings that miss?",
                Solution = """
                    using Emberfall.Rules;

                    double hit = 0.75;
                    DiceRoll damage = DiceRoll.Parse("2d6+3");
                    Console.WriteLine($"Worked out: {hit * damage.Average:F2} a swing");

                    System.Random combat = new System.Random(5);
                    int swings = 10000;
                    int total = 0;
                    for (int i = 0; i < swings; i++)
                    {
                        if (combat.NextDouble() < hit)
                        {
                            total += damage.Roll(combat);
                        }
                    }

                    Console.WriteLine($"Swung: {(double)total / swings:F2} a swing");

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is the expected value of a twenty-sided die?",
                null,
                ["10.5", "10", "20", "11"],
                0,
                "(20 + 1) / 2: halfway between 1 and 20. No single roll is 10.5, but rolls average to it."),
            new QuizQuestion(
                "What is the expected value of 3d6+2?",
                null,
                ["12.5", "10.5", "20", "11"],
                0,
                "Expected values add: 3.5 three times is 10.5, plus 2."),
            new QuizQuestion(
                "A swing hits with 0.5 for an average of 12. What's it worth a swing?",
                null,
                ["6", "12", "12.5", "24"],
                0,
                "Half the swings do 12 on average, and half do nothing: 0.5 × 12."),
            new QuizQuestion(
                "Why does a simulated fight usually take a little longer than health divided by expected damage?",
                null,
                ["The last blow is often more than needed, so some damage is wasted", "Simulations are always wrong", "Expected value ignores misses", "Random numbers are lower than they should be"],
                0,
                "A wolf with 2 health left still needs a whole swing. The guess counts every point of damage; the fight doesn't."),
        ],
        RecapCards =
        [
            new RecapCard("6.2.6.c1", "What is expected value?", "What a roll gives on average over many tries: each result times its probability, all added up."),
            new RecapCard("6.2.6.c2", "What's the expected value of dice notation like 2d6+3?", "Count × (Sides + 1) / 2 + Modifier: 2 × 3.5 + 3 = 10."),
            new RecapCard("6.2.6.c3", "How does a hit chance change expected damage?", "Multiply: a 0.75 chance of 10 is worth 7.5 a swing, because misses do nothing."),
            new RecapCard("6.2.6.c4", "Why divide by 2.0 rather than 2 in an average?", "With ints, 7 / 2 is 3: the half is lost. 2.0 makes it a double division, 3.5."),
        ],
    };

    private static LessonContent WeightedRandomChoice() => new()
    {
        LessonId = "6.2.7",
        Concept = """
            **Weighted random choice** is picking at random where some choices are likelier than others, such as a common sword with weight 10 and a rare one with 1. Each choice gets a weight, a whole number, and its chance is its weight divided by all the weights added together.

            **Why you'd want it.** Almost every list Emberfall rolls on is weighted. A grey wolf leaves a pelt more often than a fang, and a fang more often than the silver collar it once wore. Emberfall's design sets the drops of a normal enemy: coin or goods 70% of the time, a common item 22%, uncommon 6.5%, rare 1.4%, epic 0.1%. Weather, rumours and which monster comes round the corner all work the same way.

            Think of a bag of marbles: six white, three grey and one silver. Pull one out without looking. Each marble is equally likely, but there are more white ones, so white comes out six times in ten.

            **The idea: a line of numbers.** Weights of 6, 3 and 1 add up to 10. Roll a number from 0 to 9 and lay the choices along a line: 0 to 5 is the pelt, 6 to 8 the fang, and 9 the collar. Each gets as many numbers as its weight.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            WeightedTable<string> wolfLoot = new WeightedTable<string>();
            wolfLoot.Add("a grey pelt", 6);
            wolfLoot.Add("a wolf fang", 3);
            wolfLoot.Add("a silver collar", 1);
            System.Random loot = new System.Random(2);
            for (int kill = 1; kill <= 6; kill++)
            {
                Console.WriteLine($"Wolf {kill} leaves {wolfLoot.Pick(loot)}.");
            }

            namespace Emberfall.Rules
            {
                public class WeightedTable<T>
                {
                    private readonly List<T> _items = new List<T>();
                    private readonly List<int> _weights = new List<int>();

                    public int TotalWeight { get; private set; }

                    public void Add(T item, int weight)
                    {
                        if (weight < 1)
                        {
                            throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                        }

                        _items.Add(item);
                        _weights.Add(weight);
                        TotalWeight += weight;
                    }

                    public T Pick(System.Random random)
                    {
                        if (TotalWeight == 0)
                        {
                            throw new InvalidOperationException("The table has nothing in it to pick.");
                        }

                        int roll = random.Next(TotalWeight);
                        for (int i = 0; i < _items.Count; i++)
                        {
                            if (roll < _weights[i])
                            {
                                return _items[i];
                            }

                            roll -= _weights[i];
                        }

                        throw new InvalidOperationException("The weights don't add up to the total.");
                    }
                }
            }
            ```

            ```text
            Wolf 1 leaves a wolf fang.
            Wolf 2 leaves a grey pelt.
            Wolf 3 leaves a grey pelt.
            Wolf 4 leaves a silver collar.
            Wolf 5 leaves a grey pelt.
            Wolf 6 leaves a grey pelt.
            ```

            **Piece by piece:**

            - WeightedTable is generic (lesson 2.13.3), so the same rule picks strings, monsters, or anything else.
            - Add keeps each item beside its weight, refuses a weight below 1, and keeps the running TotalWeight.
            - Pick rolls `random.Next(TotalWeight)`: a number from 0 up to, but not including, the total, one for each place on the line.
            - Then it walks the items in order. If the roll is below this item's weight, the roll landed on this item. If not, it takes the weight away and moves on, so the roll now counts from the start of the next item's stretch.
            - The last throw can never happen while the weights add up to TotalWeight. It's there because C# needs every path through a method to give something back, and if it ever did happen, it would say what's wrong.

            **The rules:**

            1. Weights are whole numbers of 1 or more, and they're relative: 6, 3, 1 is the same as 60, 30, 10.
            2. Roll from 0 to the total, top left out: `random.Next(total)`.
            3. Walk the items, comparing with `<` and taking each weight away as you pass it.
            4. Roll from the generator of the system that's picking: loot from Loot, weather from Weather.
            5. Check a table by picking many times with a seed and counting.

            **Common mistakes:**

            - `roll <= weight` instead of `<`. Each item gets one number too many, and the last item's number falls off the end: the rarest drop never drops.
            - Forgetting to take the weight away, so only the first item or two can ever be picked.
            - Rolling `random.Next(100)` because the weights look like percentages. If they add up to anything but 100, the roll lands off the line, or some items can never come up.
            - `items[random.Next(items.Length)]`. That's a fair pick: every item equally likely, the weights ignored.
            """,
        UnderTheHood = """
            **Why the walk is right.** The roll is equally likely to be any of the total's numbers. The first item owns its first `weight` numbers; taking its weight away shifts the line so the next item's stretch starts at 0. So each item is picked for exactly as many numbers as its weight, and its chance is weight divided by total.

            **Ints, not doubles.** Weights could be doubles, rolled with NextDouble. Whole numbers are easier to read in a table, never lose a hair to rounding, and make "this can never come up" impossible to write by accident, since every weight is at least 1. A 0.1% epic is a weight of 1 in a total of 1,000.

            **Long tables.** The walk looks at items one at a time, which is plenty for a loot table of ten or a hundred. A table of thousands, picked from every frame, could keep the running totals in an array and search it in halves, the way a dictionary's index finds a page; the answers would be exactly the same.

            **Two steps.** Big games often pick in two steps: first the rarity, by weight, then an item of that rarity, each equally likely. Designers can add a new rare item without changing how often rares drop.
            """,
        Examples =
        [
            new WorkedExample(
                "What does a wolf leave?",
                """
                using Emberfall.Rules;

                WeightedTable<string> wolfLoot = new WeightedTable<string>();
                wolfLoot.Add("a grey pelt", 6);
                wolfLoot.Add("a wolf fang", 3);
                wolfLoot.Add("a silver collar", 1);
                System.Random loot = new System.Random(2);
                for (int kill = 1; kill <= 6; kill++)
                {
                    Console.WriteLine($"Wolf {kill} leaves {wolfLoot.Pick(loot)}.");
                }

                namespace Emberfall.Rules
                {
                    public class WeightedTable<T>
                    {
                        private readonly List<T> _items = new List<T>();
                        private readonly List<int> _weights = new List<int>();

                        public int TotalWeight { get; private set; }

                        public void Add(T item, int weight)
                        {
                            if (weight < 1)
                            {
                                throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                            }

                            _items.Add(item);
                            _weights.Add(weight);
                            TotalWeight += weight;
                        }

                        public T Pick(System.Random random)
                        {
                            if (TotalWeight == 0)
                            {
                                throw new InvalidOperationException("The table has nothing in it to pick.");
                            }

                            int roll = random.Next(TotalWeight);
                            for (int i = 0; i < _items.Count; i++)
                            {
                                if (roll < _weights[i])
                                {
                                    return _items[i];
                                }

                                roll -= _weights[i];
                            }

                            throw new InvalidOperationException("The weights don't add up to the total.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Wolf 1 leaves a wolf fang.
                Wolf 2 leaves a grey pelt.
                Wolf 3 leaves a grey pelt.
                Wolf 4 leaves a silver collar.
                Wolf 5 leaves a grey pelt.
                Wolf 6 leaves a grey pelt.
                ```

                Four pelts, one fang and a collar in six wolves: about what weights of 6, 3 and 1 promise, though six picks are far too few to show it well. The collar coming up already is luck; over many wolves, it's one in ten.

                **Try this:** give the collar a weight of 10. Collars start turning up as often as pelts.
                """),
            new WorkedExample(
                "Emberfall's drop table, checked",
                """
                using Emberfall.Rules;

                string[] kinds = ["coin or goods", "common", "uncommon", "rare", "epic"];
                int[] weights = [700, 220, 65, 14, 1];
                WeightedTable<int> drops = new WeightedTable<int>();
                for (int i = 0; i < kinds.Length; i++)
                {
                    drops.Add(i, weights[i]);
                }

                System.Random loot = new System.Random(2026);
                int kills = 100000;
                int[] counts = new int[kinds.Length];
                for (int kill = 0; kill < kills; kill++)
                {
                    counts[drops.Pick(loot)]++;
                }

                for (int i = 0; i < kinds.Length; i++)
                {
                    Console.WriteLine($"{kinds[i],-14}{counts[i],6}  {(double)counts[i] / kills:P1}, aiming for {weights[i] / 1000.0:P1}");
                }

                namespace Emberfall.Rules
                {
                    public class WeightedTable<T>
                    {
                        private readonly List<T> _items = new List<T>();
                        private readonly List<int> _weights = new List<int>();

                        public int TotalWeight { get; private set; }

                        public void Add(T item, int weight)
                        {
                            if (weight < 1)
                            {
                                throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                            }

                            _items.Add(item);
                            _weights.Add(weight);
                            TotalWeight += weight;
                        }

                        public T Pick(System.Random random)
                        {
                            if (TotalWeight == 0)
                            {
                                throw new InvalidOperationException("The table has nothing in it to pick.");
                            }

                            int roll = random.Next(TotalWeight);
                            for (int i = 0; i < _items.Count; i++)
                            {
                                if (roll < _weights[i])
                                {
                                    return _items[i];
                                }

                                roll -= _weights[i];
                            }

                            throw new InvalidOperationException("The weights don't add up to the total.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                coin or goods  70015  70.0%, aiming for 70.0%
                common         21912  21.9%, aiming for 22.0%
                uncommon        6553  6.6%, aiming for 6.5%
                rare            1428  1.4%, aiming for 1.4%
                epic              92  0.1%, aiming for 0.1%
                ```

                The design's percentages become weights out of 1,000, so the epic's 0.1% is a weight of 1. The table picks indexes, a WeightedTable of ints, and each pick adds one to that index's count. A hundred thousand kills land on the design's shares to a tenth of a percent.

                The counts are printed by walking the array in order, never a dictionary's, so the order is the same every run.

                **Try this:** pick only 1,000 times. The epic may not drop at all, or drop twice: a 0.1% chance needs a lot of kills to show.
                """),
            new WorkedExample(
                "Rarity first, then the item",
                """
                using Emberfall.Rules;

                WeightedTable<string> rarities = new WeightedTable<string>();
                rarities.Add("common", 55);
                rarities.Add("uncommon", 30);
                rarities.Add("rare", 11);
                rarities.Add("epic", 3);
                Dictionary<string, string[]> items = new Dictionary<string, string[]>
                {
                    ["common"] = ["a torn cloak", "a bent dagger"],
                    ["uncommon"] = ["an oak shield", "a hunter's bow"],
                    ["rare"] = ["a moonsilver ring"],
                    ["epic"] = ["the Emberbrand"],
                };

                System.Random loot = new System.Random(12);
                for (int chest = 1; chest <= 4; chest++)
                {
                    string rarity = rarities.Pick(loot);
                    string[] choices = items[rarity];
                    Console.WriteLine($"Chest {chest}: {choices[loot.Next(choices.Length)]} ({rarity})");
                }

                namespace Emberfall.Rules
                {
                    public class WeightedTable<T>
                    {
                        private readonly List<T> _items = new List<T>();
                        private readonly List<int> _weights = new List<int>();

                        public int TotalWeight { get; private set; }

                        public void Add(T item, int weight)
                        {
                            if (weight < 1)
                            {
                                throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                            }

                            _items.Add(item);
                            _weights.Add(weight);
                            TotalWeight += weight;
                        }

                        public T Pick(System.Random random)
                        {
                            if (TotalWeight == 0)
                            {
                                throw new InvalidOperationException("The table has nothing in it to pick.");
                            }

                            int roll = random.Next(TotalWeight);
                            for (int i = 0; i < _items.Count; i++)
                            {
                                if (roll < _weights[i])
                                {
                                    return _items[i];
                                }

                                roll -= _weights[i];
                            }

                            throw new InvalidOperationException("The weights don't add up to the total.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Chest 1: the Emberbrand (epic)
                Chest 2: a torn cloak (common)
                Chest 3: an oak shield (uncommon)
                Chest 4: a torn cloak (common)
                ```

                Each chest picks twice from the loot generator: a rarity by weight, then one item of that rarity, each as likely as the others, with `Next(choices.Length)`. The weights are the design's rarity shares, 55, 30, 11 and 3; they add up to 99, and that's fine, because weights only matter compared with each other.

                The very first chest is the 3-in-99 epic. Lucky, not likely.

                **Try this:** add a third common item. Commons still come up 55 times in 99, but each common item now does so less often.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                WeightedTable<string> weather = new WeightedTable<string>();
                weather.Add("clear skies", 5);
                weather.Add("rain", 3);
                weather.Add("a storm", 2);
                """,
                "What's the chance of a storm?",
                ["0.2: 2 of a total of 10", "0.5: one choice of two kinds of weather", "2 percent", "1 in 3: one of three choices"],
                0,
                "A choice's chance is its weight divided by the total: 2 / (5 + 3 + 2)."),
            new PredictQuestion(
                """
                // Weights 6, 3 and 1. The roll is 7.
                int roll = 7;
                """,
                "Which item does the walk pick?",
                ["The second: 7 isn't below 6, so 6 is taken away, and 1 is below 3", "The first: 7 is bigger than 6", "The third: 7 is near the end", "None: 7 is more than every weight"],
                0,
                "The pelt owns 0 to 5, the fang 6 to 8, the collar 9. 7 lands in the fang's stretch."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.2.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Sometimes nothing",
                Prompt = """
                    This is the lesson's first program. Most wolves should leave nothing worth taking: add `"nothing"` to the table, last, with a weight of 10, so it prints:

                    ```text
                    Wolf 1 leaves nothing.
                    Wolf 2 leaves a wolf fang.
                    Wolf 3 leaves a grey pelt.
                    Wolf 4 leaves nothing.
                    Wolf 5 leaves a grey pelt.
                    Wolf 6 leaves a wolf fang.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    WeightedTable<string> wolfLoot = new WeightedTable<string>();
                    wolfLoot.Add("a grey pelt", 6);
                    wolfLoot.Add("a wolf fang", 3);
                    wolfLoot.Add("a silver collar", 1);
                    System.Random loot = new System.Random(2);
                    for (int kill = 1; kill <= 6; kill++)
                    {
                        Console.WriteLine($"Wolf {kill} leaves {wolfLoot.Pick(loot)}.");
                    }

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                if (weight < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                                }

                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }

                            public T Pick(System.Random random)
                            {
                                if (TotalWeight == 0)
                                {
                                    throw new InvalidOperationException("The table has nothing in it to pick.");
                                }

                                int roll = random.Next(TotalWeight);
                                for (int i = 0; i < _items.Count; i++)
                                {
                                    if (roll < _weights[i])
                                    {
                                        return _items[i];
                                    }

                                    roll -= _weights[i];
                                }

                                throw new InvalidOperationException("The weights don't add up to the total.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Wolf 1 leaves nothing.\nWolf 2 leaves a wolf fang.\nWolf 3 leaves a grey pelt.\nWolf 4 leaves nothing.\nWolf 5 leaves a grey pelt.\nWolf 6 leaves a wolf fang.",
                MustContain = ["wolfLoot.Add(\"nothing\", 10);"],
                MustNotContain = ["leaves nothing."],
                Hint = "One more Add, after the collar's. The total becomes 20, so every pick lands somewhere new.",
                Solution = """
                    using Emberfall.Rules;

                    WeightedTable<string> wolfLoot = new WeightedTable<string>();
                    wolfLoot.Add("a grey pelt", 6);
                    wolfLoot.Add("a wolf fang", 3);
                    wolfLoot.Add("a silver collar", 1);
                    wolfLoot.Add("nothing", 10);
                    System.Random loot = new System.Random(2);
                    for (int kill = 1; kill <= 6; kill++)
                    {
                        Console.WriteLine($"Wolf {kill} leaves {wolfLoot.Pick(loot)}.");
                    }

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                if (weight < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                                }

                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }

                            public T Pick(System.Random random)
                            {
                                if (TotalWeight == 0)
                                {
                                    throw new InvalidOperationException("The table has nothing in it to pick.");
                                }

                                int roll = random.Next(TotalWeight);
                                for (int i = 0; i < _items.Count; i++)
                                {
                                    if (roll < _weights[i])
                                    {
                                        return _items[i];
                                    }

                                    roll -= _weights[i];
                                }

                                throw new InvalidOperationException("The weights don't add up to the total.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A week of weather",
                Prompt = """
                    Write the lesson's `WeightedTable<T>` in namespace Emberfall.Rules, and use it for the weather: clear skies with weight 5, rain 3 and a storm 1, added in that order. Pick seven days from `new System.Random(13)`:

                    ```text
                    Day 1: clear skies.
                    Day 2: rain.
                    Day 3: rain.
                    Day 4: clear skies.
                    Day 5: clear skies.
                    Day 6: a storm.
                    Day 7: rain.
                    ```
                    """,
                ExpectedOutput = "Day 1: clear skies.\nDay 2: rain.\nDay 3: rain.\nDay 4: clear skies.\nDay 5: clear skies.\nDay 6: a storm.\nDay 7: rain.",
                MustContain = ["public class WeightedTable<T>", "random.Next(TotalWeight)", "new System.Random(13)"],
                MustNotContain = ["Day 1: clear", "Sharpen.Engine"],
                Hint = "Pick walks the items: if the roll is below this weight, it's this item; otherwise take the weight away and try the next.",
                Solution = """
                    using Emberfall.Rules;

                    WeightedTable<string> weather = new WeightedTable<string>();
                    weather.Add("clear skies", 5);
                    weather.Add("rain", 3);
                    weather.Add("a storm", 1);
                    System.Random skies = new System.Random(13);
                    for (int day = 1; day <= 7; day++)
                    {
                        Console.WriteLine($"Day {day}: {weather.Pick(skies)}.");
                    }

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                if (weight < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                                }

                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }

                            public T Pick(System.Random random)
                            {
                                if (TotalWeight == 0)
                                {
                                    throw new InvalidOperationException("The table has nothing in it to pick.");
                                }

                                int roll = random.Next(TotalWeight);
                                for (int i = 0; i < _items.Count; i++)
                                {
                                    if (roll < _weights[i])
                                    {
                                        return _items[i];
                                    }

                                    roll -= _weights[i];
                                }

                                throw new InvalidOperationException("The weights don't add up to the total.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Who comes round the corner?",
                Prompt = """
                    Before writing a class, write the idea as a method. In a plain program, write `string Pick(string[] items, int[] weights, System.Random random)`: add up the weights, roll from 0 to the total with Next, and walk the items. Pick six encounters from these, with `new System.Random(4)`:

                    ```
                    string[] monsters = ["a cave rat", "a grey wolf", "a bandit", "an ogre"];
                    int[] monsterWeights = [8, 4, 2, 1];
                    ```

                    ```text
                    Encounter 1: a bandit
                    Encounter 2: an ogre
                    Encounter 3: a grey wolf
                    Encounter 4: a cave rat
                    Encounter 5: a cave rat
                    Encounter 6: a cave rat
                    ```

                    If the walk ever runs off the end, throw an InvalidOperationException.
                    """,
                ExpectedOutput = "Encounter 1: a bandit\nEncounter 2: an ogre\nEncounter 3: a grey wolf\nEncounter 4: a cave rat\nEncounter 5: a cave rat\nEncounter 6: a cave rat",
                MustContain = ["string Pick(string[] items, int[] weights, System.Random random)", "roll -= weights[i]", "throw new InvalidOperationException("],
                MustNotContain = ["Sharpen.Engine", "Encounter 1: a bandit"],
                Hint = "A first loop adds up the total. A second loop walks: `if (roll < weights[i]) return items[i];` then take the weight away.",
                Solution = """
                    string[] monsters = ["a cave rat", "a grey wolf", "a bandit", "an ogre"];
                    int[] monsterWeights = [8, 4, 2, 1];
                    System.Random encounters = new System.Random(4);
                    for (int encounter = 1; encounter <= 6; encounter++)
                    {
                        Console.WriteLine($"Encounter {encounter}: {Pick(monsters, monsterWeights, encounters)}");
                    }

                    string Pick(string[] items, int[] weights, System.Random random)
                    {
                        int total = 0;
                        foreach (int weight in weights)
                        {
                            total += weight;
                        }

                        int roll = random.Next(total);
                        for (int i = 0; i < items.Length; i++)
                        {
                            if (roll < weights[i])
                            {
                                return items[i];
                            }

                            roll -= weights[i];
                        }

                        throw new InvalidOperationException("The weights don't add up to the total.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Not out of a hundred",
                Prompt = """
                    This forager rolls out of 100 because the weights look like percentages, but they add up to 90, so a roll from 90 to 99 runs off the end and throws. Roll out of the weights' own total instead, so it prints:

                    ```text
                    Find 1: a mushroom
                    Find 2: a mushroom
                    Find 3: a glowcap
                    Find 4: a mushroom
                    Find 5: a glowcap
                    ```
                    """,
                StarterCode = """
                    string[] finds = ["a healing herb", "a mushroom", "a glowcap"];
                    int[] findWeights = [50, 30, 10];
                    System.Random forage = new System.Random(6);
                    for (int find = 1; find <= 5; find++)
                    {
                        Console.WriteLine($"Find {find}: {Pick(finds, findWeights, forage)}");
                    }

                    string Pick(string[] items, int[] weights, System.Random random)
                    {
                        int roll = random.Next(100);
                        for (int i = 0; i < items.Length; i++)
                        {
                            if (roll < weights[i])
                            {
                                return items[i];
                            }

                            roll -= weights[i];
                        }

                        throw new InvalidOperationException("The weights don't add up to the total.");
                    }
                    """,
                ExpectedOutput = "Find 1: a mushroom\nFind 2: a mushroom\nFind 3: a glowcap\nFind 4: a mushroom\nFind 5: a glowcap",
                MustContain = ["random.Next(total)"],
                MustNotContain = ["random.Next(100)", "Next(90)"],
                Hint = "Add the weights up into `total` before rolling, so the roll always lands on the line, whatever the weights add up to.",
                Solution = """
                    string[] finds = ["a healing herb", "a mushroom", "a glowcap"];
                    int[] findWeights = [50, 30, 10];
                    System.Random forage = new System.Random(6);
                    for (int find = 1; find <= 5; find++)
                    {
                        Console.WriteLine($"Find {find}: {Pick(finds, findWeights, forage)}");
                    }

                    string Pick(string[] items, int[] weights, System.Random random)
                    {
                        int total = 0;
                        foreach (int weight in weights)
                        {
                            total += weight;
                        }

                        int roll = random.Next(total);
                        for (int i = 0; i < items.Length; i++)
                        {
                            if (roll < weights[i])
                            {
                                return items[i];
                            }

                            roll -= weights[i];
                        }

                        throw new InvalidOperationException("The weights don't add up to the total.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: count the drops",
                Prompt = """
                    Without looking back, write `WeightedTable<T>` in namespace Emberfall.Rules, with Add refusing weights below 1, TotalWeight, and Pick. Fill it with the wolf's loot, a grey pelt 6, a wolf fang 3 and a silver collar 1, then pick 10,000 times from `new System.Random(7)` and count each, printing the counts in the order the items were added:

                    ```text
                    a grey pelt: 5985
                    a wolf fang: 3066
                    a silver collar: 949
                    ```
                    """,
                ExpectedOutput = "a grey pelt: 5985\na wolf fang: 3066\na silver collar: 949",
                MustContain = ["public class WeightedTable<T>", "public T Pick(System.Random random)", "new System.Random(7)"],
                MustNotContain = ["5985", "Sharpen.Engine"],
                Hint = "Count into a Dictionary<string, int>, but print by walking an array of the three names, so the order is fixed.",
                Solution = """
                    using Emberfall.Rules;

                    string[] names = ["a grey pelt", "a wolf fang", "a silver collar"];
                    int[] weights = [6, 3, 1];
                    WeightedTable<string> wolfLoot = new WeightedTable<string>();
                    Dictionary<string, int> counts = new Dictionary<string, int>();
                    for (int i = 0; i < names.Length; i++)
                    {
                        wolfLoot.Add(names[i], weights[i]);
                        counts[names[i]] = 0;
                    }

                    System.Random loot = new System.Random(7);
                    for (int kill = 0; kill < 10000; kill++)
                    {
                        counts[wolfLoot.Pick(loot)]++;
                    }

                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: {counts[name]}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                if (weight < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                                }

                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }

                            public T Pick(System.Random random)
                            {
                                if (TotalWeight == 0)
                                {
                                    throw new InvalidOperationException("The table has nothing in it to pick.");
                                }

                                int roll = random.Next(TotalWeight);
                                for (int i = 0; i < _items.Count; i++)
                                {
                                    if (roll < _weights[i])
                                    {
                                        return _items[i];
                                    }

                                    roll -= _weights[i];
                                }

                                throw new InvalidOperationException("The weights don't add up to the total.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Tavern gossip",
                Prompt = """
                    Emberfall's gossip is 60% true and useful, 25% true and dangerous and 15% false. Write `WeightedTable<T>` in namespace Emberfall.Rules, put the three kinds in it with those weights, in that order, and pick five rumours from `new System.Random(3)`:

                    ```text
                    Rumour 1 is true and useful.
                    Rumour 2 is true and dangerous.
                    Rumour 3 is false.
                    Rumour 4 is true and useful.
                    Rumour 5 is true and useful.
                    ```
                    """,
                ExpectedOutput = "Rumour 1 is true and useful.\nRumour 2 is true and dangerous.\nRumour 3 is false.\nRumour 4 is true and useful.\nRumour 5 is true and useful.",
                MustContain = ["public class WeightedTable<T>", "new System.Random(3)", ", 60);", ", 25);", ", 15);"],
                MustNotContain = ["Rumour 1 is", "Sharpen.Engine"],
                Hint = "The percentages can be the weights as they are: they add up to 100, but any total would do.",
                Solution = """
                    using Emberfall.Rules;

                    WeightedTable<string> gossip = new WeightedTable<string>();
                    gossip.Add("true and useful", 60);
                    gossip.Add("true and dangerous", 25);
                    gossip.Add("false", 15);
                    System.Random tavern = new System.Random(3);
                    for (int rumour = 1; rumour <= 5; rumour++)
                    {
                        Console.WriteLine($"Rumour {rumour} is {gossip.Pick(tavern)}.");
                    }

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                if (weight < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                                }

                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }

                            public T Pick(System.Random random)
                            {
                                if (TotalWeight == 0)
                                {
                                    throw new InvalidOperationException("The table has nothing in it to pick.");
                                }

                                int roll = random.Next(TotalWeight);
                                for (int i = 0; i < _items.Count; i++)
                                {
                                    if (roll < _weights[i])
                                    {
                                        return _items[i];
                                    }

                                    roll -= _weights[i];
                                }

                                throw new InvalidOperationException("The weights don't add up to the total.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No weight, no place",
                Prompt = """
                    This table's Add takes any weight, so a dragon egg with a weight of 0 sits in the table, impossible to pick, looking as if it might drop. Make Add throw an `ArgumentOutOfRangeException` for a weight below 1, made with `nameof(weight)`, and catch it at the top, so it prints:

                    ```text
                    Added a grey pelt.
                    Refused a dragon egg: weight must be at least 1.
                    Total weight: 6
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    WeightedTable<string> table = new WeightedTable<string>();
                    AddTo(table, "a grey pelt", 6);
                    AddTo(table, "a dragon egg", 0);
                    Console.WriteLine($"Total weight: {table.TotalWeight}");

                    void AddTo(WeightedTable<string> target, string item, int weight)
                    {
                        target.Add(item, weight);
                        Console.WriteLine($"Added {item}.");
                    }

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Added a grey pelt.\nRefused a dragon egg: weight must be at least 1.\nTotal weight: 6",
                MustContain = ["throw new ArgumentOutOfRangeException(nameof(weight)", "catch (ArgumentOutOfRangeException ex)", "ex.ParamName"],
                Hint = "The check goes first in Add, before anything is stored. In AddTo, try the Add and the line after it; the catch prints the item and `ex.ParamName`.",
                Solution = """
                    using Emberfall.Rules;

                    WeightedTable<string> table = new WeightedTable<string>();
                    AddTo(table, "a grey pelt", 6);
                    AddTo(table, "a dragon egg", 0);
                    Console.WriteLine($"Total weight: {table.TotalWeight}");

                    void AddTo(WeightedTable<string> target, string item, int weight)
                    {
                        try
                        {
                            target.Add(item, weight);
                            Console.WriteLine($"Added {item}.");
                        }
                        catch (ArgumentOutOfRangeException ex)
                        {
                            Console.WriteLine($"Refused {item}: {ex.ParamName} must be at least 1.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                if (weight < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                                }

                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Chests in two steps",
                Prompt = """
                    Write `WeightedTable<T>` in namespace Emberfall.Rules. Fill one with the rarities, common 55, uncommon 30, rare 11 and epic 3, and keep each rarity's items in a `Dictionary<string, string[]>`:

                    ```
                    ["common"] = ["a torn cloak", "a bent dagger"],
                    ["uncommon"] = ["an oak shield", "a hunter's bow"],
                    ["rare"] = ["a moonsilver ring"],
                    ["epic"] = ["the Emberbrand"],
                    ```

                    Open eight chests with `new System.Random(12)`: for each, pick the rarity, then an item of it with `Next(choices.Length)`, from the same generator, in that order. Then print how many of the eight were common:

                    ```text
                    Chest 1: the Emberbrand (epic)
                    Chest 2: a torn cloak (common)
                    Chest 3: an oak shield (uncommon)
                    Chest 4: a torn cloak (common)
                    Chest 5: a bent dagger (common)
                    Chest 6: a bent dagger (common)
                    Chest 7: a moonsilver ring (rare)
                    Chest 8: a bent dagger (common)
                    Commons: 5 of 8
                    ```
                    """,
                ExpectedOutput = "Chest 1: the Emberbrand (epic)\nChest 2: a torn cloak (common)\nChest 3: an oak shield (uncommon)\nChest 4: a torn cloak (common)\nChest 5: a bent dagger (common)\nChest 6: a bent dagger (common)\nChest 7: a moonsilver ring (rare)\nChest 8: a bent dagger (common)\nCommons: 5 of 8",
                MustContain = ["public class WeightedTable<T>", "Dictionary<string, string[]>", "new System.Random(12)", ".Next(choices.Length)"],
                MustNotContain = ["Chest 1: the", "Commons: 5", "Sharpen.Engine"],
                Hint = "Inside the loop: the rarity first, then its array from the dictionary, then an index into that array. Count when the rarity is \"common\".",
                Solution = """
                    using Emberfall.Rules;

                    WeightedTable<string> rarities = new WeightedTable<string>();
                    rarities.Add("common", 55);
                    rarities.Add("uncommon", 30);
                    rarities.Add("rare", 11);
                    rarities.Add("epic", 3);
                    Dictionary<string, string[]> items = new Dictionary<string, string[]>
                    {
                        ["common"] = ["a torn cloak", "a bent dagger"],
                        ["uncommon"] = ["an oak shield", "a hunter's bow"],
                        ["rare"] = ["a moonsilver ring"],
                        ["epic"] = ["the Emberbrand"],
                    };

                    System.Random loot = new System.Random(12);
                    int chests = 8;
                    int commons = 0;
                    for (int chest = 1; chest <= chests; chest++)
                    {
                        string rarity = rarities.Pick(loot);
                        string[] choices = items[rarity];
                        Console.WriteLine($"Chest {chest}: {choices[loot.Next(choices.Length)]} ({rarity})");
                        if (rarity == "common")
                        {
                            commons++;
                        }
                    }

                    Console.WriteLine($"Commons: {commons} of {chests}");

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                if (weight < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                                }

                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }

                            public T Pick(System.Random random)
                            {
                                if (TotalWeight == 0)
                                {
                                    throw new InvalidOperationException("The table has nothing in it to pick.");
                                }

                                int roll = random.Next(TotalWeight);
                                for (int i = 0; i < _items.Count; i++)
                                {
                                    if (roll < _weights[i])
                                    {
                                        return _items[i];
                                    }

                                    roll -= _weights[i];
                                }

                                throw new InvalidOperationException("The weights don't add up to the total.");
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
                Id = "6.2.7.pc1",
                Title = "A loot table you can edit in the Inspector",
                Steps = """
                    1. Open Practice. In Assets/Scripts/Rules, make a MonoBehaviour Script called WeightedTable, and replace everything in it with the first file below.
                    2. In Assets/Scripts/Game, make a MonoBehaviour Script called LootChest, and give it the second file. LootEntry is [Serializable] (lesson 5.5.3), so an array of them shows in the Inspector as a list you can edit: each entry an item and its weight.
                    3. Open the Randomness scene, make an empty game object called Loot Chest, and add LootChest to it. Save the scene.
                    4. Press Play and read the Console window. Stop. In Loot Chest's Inspector, open Loot, set the silver collar's Weight to 30, and press Play again.

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                if (weight < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                                }

                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }

                            public T Pick(System.Random random)
                            {
                                if (TotalWeight == 0)
                                {
                                    throw new InvalidOperationException("The table has nothing in it to pick.");
                                }

                                int roll = random.Next(TotalWeight);
                                for (int i = 0; i < _items.Count; i++)
                                {
                                    if (roll < _weights[i])
                                    {
                                        return _items[i];
                                    }

                                    roll -= _weights[i];
                                }

                                throw new InvalidOperationException("The weights don't add up to the total.");
                            }
                        }
                    }
                    ```

                    ```
                    using System;
                    using Emberfall.Rules;
                    using UnityEngine;

                    [Serializable]
                    public class LootEntry
                    {
                        public string Item;
                        public int Weight;
                    }

                    public class LootChest : MonoBehaviour
                    {
                        [SerializeField] private int _seed = 2026;
                        [SerializeField] private LootEntry[] _loot =
                        {
                            new LootEntry { Item = "a grey pelt", Weight = 6 },
                            new LootEntry { Item = "a wolf fang", Weight = 3 },
                            new LootEntry { Item = "a silver collar", Weight = 1 },
                        };

                        void Start()
                        {
                            WeightedTable<string> table = new WeightedTable<string>();
                            foreach (LootEntry entry in _loot)
                            {
                                table.Add(entry.Item, entry.Weight);
                            }

                            GameDice dice = new GameDice(_seed);
                            for (int kill = 1; kill <= 10; kill++)
                            {
                                Debug.Log($"Wolf {kill} leaves {table.Pick(dice.Loot)}.");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The first Play logs ten lines such as `Wolf 1 leaves a grey pelt.`, mostly pelts, some fangs, and perhaps a collar. Loot Chest's Inspector shows Seed and a Loot list of three entries, each with an Item and a Weight box. With the collar at 30, the second Play's ten wolves leave collars more often than anything else.
                    """,
                Troubleshooting = """
                    - The Inspector shows no Loot list: LootEntry is missing [Serializable], or its fields aren't public.
                    - `ArgumentOutOfRangeException` in the Console: an entry's Weight is 0, perhaps a new entry added with +. Give every entry a weight of at least 1, or remove it with -.
                    - `The type or namespace name 'List<>' could not be found` in WeightedTable.cs: it's missing `using System.Collections.Generic;`.
                    - Changes to the list vanish: they were made in Play mode. Stop first.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.2.7.d1",
                Prompt = """
                    In 10,000 wolves, not one leaves its silver collar: the pelt comes up 6,967 times, the fang 3,033, the collar 0. The walk compares with the wrong operator, so each item gets one number too many and the collar's number is never left over. Fix it so it prints:

                    ```text
                    a grey pelt: 5985
                    a wolf fang: 3066
                    a silver collar: 949
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    string[] names = ["a grey pelt", "a wolf fang", "a silver collar"];
                    int[] weights = [6, 3, 1];
                    WeightedTable<int> wolfLoot = new WeightedTable<int>();
                    for (int i = 0; i < names.Length; i++)
                    {
                        wolfLoot.Add(i, weights[i]);
                    }

                    System.Random loot = new System.Random(7);
                    int[] counts = new int[names.Length];
                    for (int kill = 0; kill < 10000; kill++)
                    {
                        counts[wolfLoot.Pick(loot)]++;
                    }

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i]}: {counts[i]}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                if (weight < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                                }

                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }

                            public T Pick(System.Random random)
                            {
                                if (TotalWeight == 0)
                                {
                                    throw new InvalidOperationException("The table has nothing in it to pick.");
                                }

                                int roll = random.Next(TotalWeight);
                                for (int i = 0; i < _items.Count; i++)
                                {
                                    if (roll <= _weights[i])
                                    {
                                        return _items[i];
                                    }

                                    roll -= _weights[i];
                                }

                                throw new InvalidOperationException("The weights don't add up to the total.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "a grey pelt: 5985\na wolf fang: 3066\na silver collar: 949",
                Hint = "With weights 6, 3 and 1, the pelt should own rolls 0 to 5: six numbers. Which comparison gives it 0 to 6 instead?",
                Solution = """
                    using Emberfall.Rules;

                    string[] names = ["a grey pelt", "a wolf fang", "a silver collar"];
                    int[] weights = [6, 3, 1];
                    WeightedTable<int> wolfLoot = new WeightedTable<int>();
                    for (int i = 0; i < names.Length; i++)
                    {
                        wolfLoot.Add(i, weights[i]);
                    }

                    System.Random loot = new System.Random(7);
                    int[] counts = new int[names.Length];
                    for (int kill = 0; kill < 10000; kill++)
                    {
                        counts[wolfLoot.Pick(loot)]++;
                    }

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i]}: {counts[i]}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                if (weight < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                                }

                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }

                            public T Pick(System.Random random)
                            {
                                if (TotalWeight == 0)
                                {
                                    throw new InvalidOperationException("The table has nothing in it to pick.");
                                }

                                int roll = random.Next(TotalWeight);
                                for (int i = 0; i < _items.Count; i++)
                                {
                                    if (roll < _weights[i])
                                    {
                                        return _items[i];
                                    }

                                    roll -= _weights[i];
                                }

                                throw new InvalidOperationException("The weights don't add up to the total.");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Weights 7, 2 and 1. What's the chance of the second item?",
                null,
                ["0.2", "2", "0.33", "0.5"],
                0,
                "Its weight divided by the total: 2 / 10."),
            new QuizQuestion(
                "Why does Pick roll `random.Next(TotalWeight)` rather than `random.Next(100)`?",
                null,
                ["The weights can add up to anything, and the roll must land on one of the items' numbers", "Next can't roll 100", "It's faster", "Because the weights are always percentages"],
                0,
                "Rolling the total gives exactly one number per point of weight. Any other range leaves some numbers off the end, or some items unreachable."),
            new QuizQuestion(
                "What happens to the walk if it compares `roll <= weight`?",
                null,
                ["Each item gets one number too many, and the last item can never be picked", "Nothing changes", "Every item becomes equally likely", "It always picks the last item"],
                0,
                "The first item takes the second's first number, and so on down the line, until the last item's numbers have all been taken."),
            new QuizQuestion(
                "Are weights of 6, 3 and 1 the same as 60, 30 and 10?",
                null,
                ["Yes: each choice's share of the total is the same", "No: bigger weights make rare items rarer", "No: weights must add up to 100", "Only if the generator's seed is the same"],
                0,
                "Weights are relative. 6 of 10 and 60 of 100 are the same chance."),
        ],
        RecapCards =
        [
            new RecapCard("6.2.7.c1", "What is weighted random choice?", "Picking at random where some choices are likelier than others: each has a weight, and its chance is its weight divided by the total."),
            new RecapCard("6.2.7.c2", "How does WeightedTable's Pick work?", "Roll random.Next(total), then walk the items: below this weight, pick it; otherwise take the weight away and move on."),
            new RecapCard("6.2.7.c3", "Why must every weight be at least 1?", "A weight of 0 can never be picked, so the item only looks as if it could drop. Refusing it keeps the table honest."),
            new RecapCard("6.2.7.c4", "How do you turn a 0.1% drop chance into a weight?", "Use whole numbers out of a total such as 1,000: 0.1% is a weight of 1 in 1,000."),
        ],
    };

    private static LessonContent Shuffling() => new()
    {
        LessonId = "6.2.8",
        Concept = """
            To **shuffle** is to put a list in a random order, with every order as likely as any other. The Fisher-Yates shuffle does it in one pass: starting from the last place, it picks one of the items not yet placed, at random, and swaps it into that place, then does the same for the place before, and so on to the front.

            **Why you'd want it.** The road to Emberfall has a deck of encounters: wolves, a lost merchant, a broken bridge. Drawn in a shuffled order, each comes once before any comes twice. A tavern's rumours, the order of a raid's guests, a card game at the inn: all shuffles. And a shuffle has to be fair, or players notice the same orders coming round.

            Think of drawing names from a hat to line people up for a race. The first name drawn takes the first place, the next takes the second, and so on. Every name is equally likely in every place. Fisher-Yates is that hat, done in the list itself.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            List<string> encounters = ["a pack of wolves", "a lost merchant", "a broken bridge", "a hermit's hut", "a bandit toll"];
            Shuffler.Shuffle(encounters, new System.Random(2026));
            Console.WriteLine(string.Join(", ", encounters));

            namespace Emberfall.Rules
            {
                public static class Shuffler
                {
                    public static void Shuffle<T>(List<T> items, System.Random random)
                    {
                        for (int i = items.Count - 1; i > 0; i--)
                        {
                            int j = random.Next(i + 1);
                            (items[i], items[j]) = (items[j], items[i]);
                        }
                    }
                }
            }
            ```

            ```text
            a bandit toll, a hermit's hut, a broken bridge, a lost merchant, a pack of wolves
            ```

            **Piece by piece:**

            - Shuffle is a generic method (lesson 2.13.2), so it shuffles a list of anything, in place.
            - `i` walks from the last index down to 1. Everything after `i` is already placed; everything from 0 to `i` is still in the hat.
            - `random.Next(i + 1)` picks one of those, from 0 to `i`. The + 1 is because Next leaves its top out, and `i` itself must be possible: an item may stay where it is.
            - `(items[i], items[j]) = (items[j], items[i]);` swaps the two, with a tuple (lesson 1.16.6). The picked item is now placed for good.
            - When `i` reaches 0, only one item is left in the hat, so there's nothing to pick.

            **Why "swap with any index" is wrong.** A tempting shuffle swaps every place with `random.Next(items.Count)`, any index at all. With three cards, that's 3 × 3 × 3 = 27 equally likely ways to roll, but only 6 orders. 27 can't be shared out evenly among 6, so some orders must come up more than others: counted out, ABC comes 4 times in 27 and ACB 5. Fisher-Yates rolls 3 × 2 = 6 ways for 3 cards, and each order comes from exactly one.

            **The rules:**

            1. Walk from the last index down to 1.
            2. Pick from 0 to `i`, with `random.Next(i + 1)`.
            3. Swap the picked item into place `i`.
            4. Shuffle a copy when the original order still matters.
            5. Shuffle with the generator of the system that's shuffling.

            **Common mistakes:**

            - `random.Next(items.Count)` for every place: every order is possible, but not equally likely.
            - `random.Next(i)`, leaving out `i`. No item can ever stay where it is, so most orders never come up at all.
            - Shuffling the list the game still needs in order, such as the party's roll call. Shuffle `new List<string>(party)` instead.
            - A new generator from the same seed for every shuffle: every shuffle comes out the same.
            """,
        UnderTheHood = """
            **Why it's fair.** For n items, the first pick has n choices, the next n - 1, and so on down to 2: n × (n - 1) × ... × 2 equally likely ways to roll. That's exactly the number of orders, and each way gives a different order, so each order comes up exactly once. Swapping with any index rolls n × n × ... × n ways, which for three or more items can't be shared out evenly.

            **Who made it.** Ronald Fisher and Frank Yates described the pencil-and-paper version in 1938. Richard Durstenfeld wrote the version computers use, swapping inside the list, in 1964.

            **One pass, no extra list.** Each item is looked at once, and swapping works in the list itself, so shuffling a deck of a thousand takes a thousand steps and no copying.

            **Built in, but not everywhere.** Since .NET 8, System.Random has a Shuffle method of its own. .NET Standard 2.1, which Emberfall.Rules is built against for Unity (lesson 5.10.5), doesn't have it, so the rules keep their own: eight lines that work everywhere.
            """,
        Examples =
        [
            new WorkedExample(
                "An encounter deck",
                """
                using Emberfall.Rules;

                List<string> encounters = ["a pack of wolves", "a lost merchant", "a broken bridge", "a hermit's hut", "a bandit toll"];
                Shuffler.Shuffle(encounters, new System.Random(2026));
                Console.WriteLine(string.Join(", ", encounters));

                namespace Emberfall.Rules
                {
                    public static class Shuffler
                    {
                        public static void Shuffle<T>(List<T> items, System.Random random)
                        {
                            for (int i = items.Count - 1; i > 0; i--)
                            {
                                int j = random.Next(i + 1);
                                (items[i], items[j]) = (items[j], items[i]);
                            }
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                a bandit toll, a hermit's hut, a broken bridge, a lost merchant, a pack of wolves
                ```

                Five encounters, four swaps. The first swap picks which encounter goes last, from all five; the next picks which goes fourth, from the four left; and so on. The road will meet the bandit toll first and the wolves last, this time.

                **Try this:** shuffle the list a second time with the same generator. You get another order: the generator has moved on. Make a new generator from 2026 instead, and you get this order again.
                """),
            new WorkedExample(
                "Every way, counted",
                """
                string[] orders = ["ABC", "ACB", "BAC", "BCA", "CAB", "CBA"];
                Dictionary<string, int> anyIndex = new Dictionary<string, int>();
                Dictionary<string, int> fisherYates = new Dictionary<string, int>();
                foreach (string order in orders)
                {
                    anyIndex[order] = 0;
                    fisherYates[order] = 0;
                }

                for (int first = 0; first < 3; first++)
                {
                    for (int second = 0; second < 3; second++)
                    {
                        for (int third = 0; third < 3; third++)
                        {
                            char[] cards = ['A', 'B', 'C'];
                            int[] picks = [first, second, third];
                            for (int i = 0; i < 3; i++)
                            {
                                (cards[i], cards[picks[i]]) = (cards[picks[i]], cards[i]);
                            }

                            anyIndex[new string(cards)]++;
                        }
                    }
                }

                for (int last = 0; last < 3; last++)
                {
                    for (int middle = 0; middle < 2; middle++)
                    {
                        char[] cards = ['A', 'B', 'C'];
                        (cards[2], cards[last]) = (cards[last], cards[2]);
                        (cards[1], cards[middle]) = (cards[middle], cards[1]);
                        fisherYates[new string(cards)]++;
                    }
                }

                foreach (string order in orders)
                {
                    Console.WriteLine($"{order}: {anyIndex[order]} of 27 swapping with any index, {fisherYates[order]} of 6 with Fisher-Yates");
                }
                """,
                """
                This prints:

                ```text
                ABC: 4 of 27 swapping with any index, 1 of 6 with Fisher-Yates
                ACB: 5 of 27 swapping with any index, 1 of 6 with Fisher-Yates
                BAC: 5 of 27 swapping with any index, 1 of 6 with Fisher-Yates
                BCA: 5 of 27 swapping with any index, 1 of 6 with Fisher-Yates
                CAB: 4 of 27 swapping with any index, 1 of 6 with Fisher-Yates
                CBA: 4 of 27 swapping with any index, 1 of 6 with Fisher-Yates
                ```

                No randomness at all: the loops try every roll each shuffle could make. Swapping with any index rolls three times from three, 27 ways, and some orders get 5 of them while others get 4. Fisher-Yates rolls once from three and once from two, 6 ways, one for each order.

                The counts are printed by walking the orders array, so their order is fixed.

                **Try this:** in the any-index loops, count how many ways start with A: 9 of 27, a third, as it should be. The bias hides in which orders, not in which card comes first.
                """),
            new WorkedExample(
                "A deck that never runs out",
                """
                using Emberfall.Rules;

                Deck<string> road = new Deck<string>(["a pack of wolves", "a lost merchant", "a broken bridge"], new System.Random(7));
                for (int day = 1; day <= 7; day++)
                {
                    Console.WriteLine($"Day {day}: {road.Draw()}.");
                }

                namespace Emberfall.Rules
                {
                    public static class Shuffler
                    {
                        public static void Shuffle<T>(List<T> items, System.Random random)
                        {
                            for (int i = items.Count - 1; i > 0; i--)
                            {
                                int j = random.Next(i + 1);
                                (items[i], items[j]) = (items[j], items[i]);
                            }
                        }
                    }

                    public class Deck<T>
                    {
                        private readonly List<T> _cards;
                        private readonly System.Random _random;
                        private int _next;

                        public Deck(List<T> cards, System.Random random)
                        {
                            if (cards.Count == 0)
                            {
                                throw new ArgumentException("A deck needs at least one card.", nameof(cards));
                            }

                            _cards = new List<T>(cards);
                            _random = random;
                            Shuffler.Shuffle(_cards, _random);
                        }

                        public T Draw()
                        {
                            if (_next == _cards.Count)
                            {
                                Shuffler.Shuffle(_cards, _random);
                                _next = 0;
                            }

                            T card = _cards[_next];
                            _next++;
                            return card;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Day 1: a pack of wolves.
                Day 2: a broken bridge.
                Day 3: a lost merchant.
                Day 4: a lost merchant.
                Day 5: a pack of wolves.
                Day 6: a broken bridge.
                Day 7: a lost merchant.
                ```

                The deck copies the cards it's handed, shuffles them, and deals them in order. When every card has been drawn, it shuffles again and starts over. So days 1 to 3 meet each encounter once, and so do days 4 to 6. The merchant on days 3 and 4 is the end of one pass meeting the start of the next.

                **Try this:** draw 9 days. Days 7 to 9 are a third pass, again with each encounter once.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int j = random.Next(i + 1);
                """,
                "Why `i + 1` in Fisher-Yates?",
                ["Next leaves its top out, and the item at i must be able to stay where it is", "To skip the item at i", "Because indexes start at 1", "To make the shuffle faster"],
                0,
                "Next(i + 1) gives 0 to i. Leaving i out would force every item to move, and most orders could never come up."),
            new PredictQuestion(
                """
                // Shuffling 3 cards by swapping each place with random.Next(3):
                // 3 × 3 × 3 = 27 equally likely ways to roll.
                """,
                "Can all 6 orders be equally likely?",
                ["No: 27 can't be shared out evenly among 6", "Yes: every order can come up", "Yes, if the seed is good", "Only if the cards are different"],
                0,
                "27 / 6 isn't a whole number, so some orders must get more ways than others: 5 against 4."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.2.8.e1",
                Tier = ExerciseTier.Core,
                Title = "A sixth encounter",
                Prompt = """
                    This is the lesson's first program. Add `"a fallen oak"` at the end of the list of encounters, so it prints:

                    ```text
                    a fallen oak, a bandit toll, a broken bridge, a hermit's hut, a lost merchant, a pack of wolves
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<string> encounters = ["a pack of wolves", "a lost merchant", "a broken bridge", "a hermit's hut", "a bandit toll"];
                    Shuffler.Shuffle(encounters, new System.Random(2026));
                    Console.WriteLine(string.Join(", ", encounters));

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = items.Count - 1; i > 0; i--)
                                {
                                    int j = random.Next(i + 1);
                                    (items[i], items[j]) = (items[j], items[i]);
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "a fallen oak, a bandit toll, a broken bridge, a hermit's hut, a lost merchant, a pack of wolves",
                MustContain = ["\"a fallen oak\"]", "Shuffler.Shuffle(encounters, new System.Random(2026));"],
                MustNotContain = ["a fallen oak, a bandit"],
                Hint = "One more item in the list. With six, the shuffle makes five swaps, so every place can change.",
                Solution = """
                    using Emberfall.Rules;

                    List<string> encounters = ["a pack of wolves", "a lost merchant", "a broken bridge", "a hermit's hut", "a bandit toll", "a fallen oak"];
                    Shuffler.Shuffle(encounters, new System.Random(2026));
                    Console.WriteLine(string.Join(", ", encounters));

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = items.Count - 1; i > 0; i--)
                                {
                                    int j = random.Next(i + 1);
                                    (items[i], items[j]) = (items[j], items[i]);
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Six numbered cards",
                Prompt = """
                    Write a plain program with a method `Shuffle(int[] cards, System.Random random)` that shuffles an array with Fisher-Yates: from the last index down to 1, pick `random.Next(i + 1)` and swap. Shuffle the cards 1 to 6 with `new System.Random(3)`:

                    ```text
                    3 6 1 5 4 2
                    ```
                    """,
                ExpectedOutput = "3 6 1 5 4 2",
                MustContain = ["void Shuffle(int[] cards, System.Random random)", "random.Next(i + 1)", "i--"],
                MustNotContain = ["3 6 1 5 4 2", "Sharpen.Engine"],
                Hint = "for (int i = cards.Length - 1; i > 0; i--), and a tuple swap of cards[i] and cards[j].",
                Solution = """
                    int[] deck = [1, 2, 3, 4, 5, 6];
                    Shuffle(deck, new System.Random(3));
                    Console.WriteLine(string.Join(" ", deck));

                    void Shuffle(int[] cards, System.Random random)
                    {
                        for (int i = cards.Length - 1; i > 0; i--)
                        {
                            int j = random.Next(i + 1);
                            (cards[i], cards[j]) = (cards[j], cards[i]);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Tonight's rumours",
                Prompt = """
                    Write the lesson's `Shuffler` in namespace Emberfall.Rules. Shuffle these three rumours with `new System.Random(8)`, and print them numbered, in their new order:

                    ```
                    List<string> rumours = ["the miller's debt", "the light on the hill", "the missing ferryman"];
                    ```

                    ```text
                    Rumour 1: the light on the hill
                    Rumour 2: the miller's debt
                    Rumour 3: the missing ferryman
                    ```
                    """,
                ExpectedOutput = "Rumour 1: the light on the hill\nRumour 2: the miller's debt\nRumour 3: the missing ferryman",
                MustContain = ["public static void Shuffle<T>(List<T> items, System.Random random)", "new System.Random(8)"],
                MustNotContain = ["Rumour 1: the light", "Sharpen.Engine"],
                Hint = "Shuffle first, then a for loop over the list's indexes prints each with its number, index + 1.",
                Solution = """
                    using Emberfall.Rules;

                    List<string> rumours = ["the miller's debt", "the light on the hill", "the missing ferryman"];
                    Shuffler.Shuffle(rumours, new System.Random(8));
                    for (int i = 0; i < rumours.Count; i++)
                    {
                        Console.WriteLine($"Rumour {i + 1}: {rumours[i]}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = items.Count - 1; i > 0; i--)
                                {
                                    int j = random.Next(i + 1);
                                    (items[i], items[j]) = (items[j], items[i]);
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Make it fair",
                Prompt = """
                    This shuffle swaps each place with any index, which is biased. Rewrite it as Fisher-Yates, so it prints:

                    ```text
                    Cass, Dunn, Ayla, Edda, Brom
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<string> party = ["Ayla", "Brom", "Cass", "Dunn", "Edda"];
                    Shuffler.Shuffle(party, new System.Random(5));
                    Console.WriteLine(string.Join(", ", party));

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = 0; i < items.Count; i++)
                                {
                                    int j = random.Next(items.Count);
                                    (items[i], items[j]) = (items[j], items[i]);
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Cass, Dunn, Ayla, Edda, Brom",
                MustContain = ["random.Next(i + 1)", "i--"],
                MustNotContain = ["random.Next(items.Count)"],
                Hint = "Walk backwards, from the last index down to 1, and pick only from the items not yet placed: 0 to i.",
                Solution = """
                    using Emberfall.Rules;

                    List<string> party = ["Ayla", "Brom", "Cass", "Dunn", "Edda"];
                    Shuffler.Shuffle(party, new System.Random(5));
                    Console.WriteLine(string.Join(", ", party));

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = items.Count - 1; i > 0; i--)
                                {
                                    int j = random.Next(i + 1);
                                    (items[i], items[j]) = (items[j], items[i]);
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: a turn order",
                Prompt = """
                    Without looking back, write `Shuffler` in namespace Emberfall.Rules, with a generic `Shuffle<T>(List<T> items, System.Random random)` doing Fisher-Yates. Use it to pick a random turn order for the party, Ayla, Brom, Cass, Dunn and Edda, from `new System.Random(11)`:

                    ```text
                    Turn order: Dunn, Edda, Brom, Ayla, Cass
                    ```
                    """,
                ExpectedOutput = "Turn order: Dunn, Edda, Brom, Ayla, Cass",
                MustContain = ["public static void Shuffle<T>(List<T> items, System.Random random)", "random.Next(i + 1)", "new System.Random(11)"],
                MustNotContain = ["Dunn, Edda", "Sharpen.Engine"],
                Hint = "From the last index down to 1: pick from 0 to i, then swap the two with a tuple.",
                Solution = """
                    using Emberfall.Rules;

                    List<string> party = ["Ayla", "Brom", "Cass", "Dunn", "Edda"];
                    Shuffler.Shuffle(party, new System.Random(11));
                    Console.WriteLine($"Turn order: {string.Join(", ", party)}");

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = items.Count - 1; i > 0; i--)
                                {
                                    int j = random.Next(i + 1);
                                    (items[i], items[j]) = (items[j], items[i]);
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Sixty thousand shuffles",
                Prompt = """
                    Check Fisher-Yates by counting. Write `Shuffler` in namespace Emberfall.Rules. Shuffle the three cards A, B and C 60,000 times with one generator, `new System.Random(4)`, starting each time from a new list in order, and count each order the shuffle gives, as a string made with `string.Concat`. Print the counts in this order: ABC, ACB, BAC, BCA, CAB, CBA:

                    ```text
                    ABC: 10180
                    ACB: 9988
                    BAC: 9888
                    BCA: 10017
                    CAB: 10049
                    CBA: 9878
                    ```

                    Each is near 10,000: a sixth.
                    """,
                ExpectedOutput = "ABC: 10180\nACB: 9988\nBAC: 9888\nBCA: 10017\nCAB: 10049\nCBA: 9878",
                MustContain = ["new System.Random(4)", "string.Concat(", "Shuffler.Shuffle("],
                MustNotContain = ["10180", "Sharpen.Engine"],
                Hint = "Make the generator once, before the loop. Inside it, a new `List<string> cards = [\"A\", \"B\", \"C\"];`, a shuffle, then add one to `counts[string.Concat(cards)]`.",
                Solution = """
                    using Emberfall.Rules;

                    string[] orders = ["ABC", "ACB", "BAC", "BCA", "CAB", "CBA"];
                    Dictionary<string, int> counts = new Dictionary<string, int>();
                    foreach (string order in orders)
                    {
                        counts[order] = 0;
                    }

                    System.Random random = new System.Random(4);
                    for (int shuffle = 0; shuffle < 60000; shuffle++)
                    {
                        List<string> cards = ["A", "B", "C"];
                        Shuffler.Shuffle(cards, random);
                        counts[string.Concat(cards)]++;
                    }

                    foreach (string order in orders)
                    {
                        Console.WriteLine($"{order}: {counts[order]}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = items.Count - 1; i > 0; i--)
                                {
                                    int j = random.Next(i + 1);
                                    (items[i], items[j]) = (items[j], items[i]);
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Keep the roll call",
                Prompt = """
                    This program shuffles the party for the turn order, but the roll call, which should stay in the party's own order, comes out shuffled too: both lists are the same List. Shuffle a copy for the turn order, so it prints:

                    ```text
                    Turn order: Cass, Ayla, Brom, Edda, Dunn
                    Roll call: Ayla, Brom, Cass, Dunn, Edda
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<string> party = ["Ayla", "Brom", "Cass", "Dunn", "Edda"];
                    List<string> turnOrder = party;
                    Shuffler.Shuffle(turnOrder, new System.Random(21));
                    Console.WriteLine($"Turn order: {string.Join(", ", turnOrder)}");
                    Console.WriteLine($"Roll call: {string.Join(", ", party)}");

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = items.Count - 1; i > 0; i--)
                                {
                                    int j = random.Next(i + 1);
                                    (items[i], items[j]) = (items[j], items[i]);
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Turn order: Cass, Ayla, Brom, Edda, Dunn\nRoll call: Ayla, Brom, Cass, Dunn, Edda",
                MustContain = ["new List<string>(party)"],
                MustNotContain = ["List<string> turnOrder = party;"],
                Hint = "A List is a reference type (lesson 2.5.1): `turnOrder = party` is a second name for the same list. `new List<string>(party)` makes a copy.",
                Solution = """
                    using Emberfall.Rules;

                    List<string> party = ["Ayla", "Brom", "Cass", "Dunn", "Edda"];
                    List<string> turnOrder = new List<string>(party);
                    Shuffler.Shuffle(turnOrder, new System.Random(21));
                    Console.WriteLine($"Turn order: {string.Join(", ", turnOrder)}");
                    Console.WriteLine($"Roll call: {string.Join(", ", party)}");

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = items.Count - 1; i > 0; i--)
                                {
                                    int j = random.Next(i + 1);
                                    (items[i], items[j]) = (items[j], items[i]);
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A deck of weather",
                Prompt = """
                    Write `Shuffler` and a generic `Deck<T>` in namespace Emberfall.Rules. The deck's constructor takes a `List<T>` of cards and a System.Random, refuses an empty list with an ArgumentException, copies the cards and shuffles them. `Draw()` gives the next card; when every card has been drawn, it shuffles again and starts from the first.

                    Deal seven days of weather from a deck of rain, fog and clear skies, in that order, with `new System.Random(5)`:

                    ```text
                    Day 1: clear skies.
                    Day 2: rain.
                    Day 3: fog.
                    Day 4: fog.
                    Day 5: rain.
                    Day 6: clear skies.
                    Day 7: fog.
                    ```
                    """,
                ExpectedOutput = "Day 1: clear skies.\nDay 2: rain.\nDay 3: fog.\nDay 4: fog.\nDay 5: rain.\nDay 6: clear skies.\nDay 7: fog.",
                MustContain = ["public class Deck<T>", "public T Draw()", "new List<T>(cards)", "new System.Random(5)"],
                MustNotContain = ["Day 1: clear", "Sharpen.Engine"],
                Hint = "The deck keeps its cards, the generator and the index of the next card. Draw checks whether the index has reached the end first: if so, shuffle and go back to 0.",
                Solution = """
                    using Emberfall.Rules;

                    Deck<string> weather = new Deck<string>(["rain", "fog", "clear skies"], new System.Random(5));
                    for (int day = 1; day <= 7; day++)
                    {
                        Console.WriteLine($"Day {day}: {weather.Draw()}.");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = items.Count - 1; i > 0; i--)
                                {
                                    int j = random.Next(i + 1);
                                    (items[i], items[j]) = (items[j], items[i]);
                                }
                            }
                        }

                        public class Deck<T>
                        {
                            private readonly List<T> _cards;
                            private readonly System.Random _random;
                            private int _next;

                            public Deck(List<T> cards, System.Random random)
                            {
                                if (cards.Count == 0)
                                {
                                    throw new ArgumentException("A deck needs at least one card.", nameof(cards));
                                }

                                _cards = new List<T>(cards);
                                _random = random;
                                Shuffler.Shuffle(_cards, _random);
                            }

                            public T Draw()
                            {
                                if (_next == _cards.Count)
                                {
                                    Shuffler.Shuffle(_cards, _random);
                                    _next = 0;
                                }

                                T card = _cards[_next];
                                _next++;
                                return card;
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
                Id = "6.2.8.pc1",
                Title = "A fair shuffle, tested in Unity",
                Steps = """
                    1. Open Practice. In Assets/Scripts/Rules, make a MonoBehaviour Script called Shuffler, and replace everything in it with the first file below.
                    2. In Assets/Scripts/Tests, make a C# Test Script called ShufflerTests, and give it the second file. The first test checks nothing was lost or doubled, the second that a seed repeats, and the third that every order of three cards comes up.
                    3. Save both, switch to Unity, and click Run All in the Test Runner's EditMode tab.

                    ```
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = items.Count - 1; i > 0; i--)
                                {
                                    int j = random.Next(i + 1);
                                    (items[i], items[j]) = (items[j], items[i]);
                                }
                            }
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ShufflerTests
                    {
                        [Test]
                        public void A_shuffle_keeps_every_card()
                        {
                            List<int> cards = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

                            Shuffler.Shuffle(cards, new System.Random(1));
                            cards.Sort();

                            Assert.That(cards, Is.EqualTo(new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }));
                        }

                        [Test]
                        public void The_same_seed_gives_the_same_order()
                        {
                            List<string> first = new List<string> { "A", "B", "C", "D" };
                            List<string> second = new List<string> { "A", "B", "C", "D" };

                            Shuffler.Shuffle(first, new System.Random(42));
                            Shuffler.Shuffle(second, new System.Random(42));

                            Assert.That(second, Is.EqualTo(first));
                        }

                        [Test]
                        public void Every_order_of_three_cards_comes_up()
                        {
                            System.Random random = new System.Random(1);
                            HashSet<string> seen = new HashSet<string>();

                            for (int shuffle = 0; shuffle < 6000; shuffle++)
                            {
                                List<string> cards = new List<string> { "A", "B", "C" };
                                Shuffler.Shuffle(cards, random);
                                seen.Add(string.Concat(cards));
                            }

                            Assert.That(seen.Count, Is.EqualTo(6));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists ShufflerTests with its three tests under Emberfall.Tests, and Run All turns them green, with every earlier test.
                    """,
                Troubleshooting = """
                    - Every_order_of_three_cards_comes_up fails with `But was:  2`: the shuffle picks with `random.Next(i)` and leaves i out. Use `random.Next(i + 1)`.
                    - A_shuffle_keeps_every_card fails: the swap overwrites instead of swapping. Use the tuple swap from the lesson.
                    - `The type or namespace name 'List<>' could not be found`: Shuffler.cs or ShufflerTests.cs is missing `using System.Collections.Generic;`.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.2.8.d1",
                Prompt = """
                    This shuffle never leaves a card where it was, so in 60,000 shuffles of A, B and C only two of the six orders ever come up: BCA 29,961 times and CAB 30,039. Fix it so every order comes up about a sixth of the time:

                    ```text
                    ABC: 9943
                    ACB: 10053
                    BAC: 10090
                    BCA: 9889
                    CAB: 9897
                    CBA: 10128
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    string[] orders = ["ABC", "ACB", "BAC", "BCA", "CAB", "CBA"];
                    Dictionary<string, int> counts = new Dictionary<string, int>();
                    foreach (string order in orders)
                    {
                        counts[order] = 0;
                    }

                    System.Random random = new System.Random(9);
                    for (int shuffle = 0; shuffle < 60000; shuffle++)
                    {
                        List<string> cards = ["A", "B", "C"];
                        Shuffler.Shuffle(cards, random);
                        counts[string.Concat(cards)]++;
                    }

                    foreach (string order in orders)
                    {
                        Console.WriteLine($"{order}: {counts[order]}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = items.Count - 1; i > 0; i--)
                                {
                                    int j = random.Next(i);
                                    (items[i], items[j]) = (items[j], items[i]);
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "ABC: 9943\nACB: 10053\nBAC: 10090\nBCA: 9889\nCAB: 9897\nCBA: 10128",
                Hint = "Next leaves its top out. Which index can j never be, and what does that stop happening?",
                Solution = """
                    using Emberfall.Rules;

                    string[] orders = ["ABC", "ACB", "BAC", "BCA", "CAB", "CBA"];
                    Dictionary<string, int> counts = new Dictionary<string, int>();
                    foreach (string order in orders)
                    {
                        counts[order] = 0;
                    }

                    System.Random random = new System.Random(9);
                    for (int shuffle = 0; shuffle < 60000; shuffle++)
                    {
                        List<string> cards = ["A", "B", "C"];
                        Shuffler.Shuffle(cards, random);
                        counts[string.Concat(cards)]++;
                    }

                    foreach (string order in orders)
                    {
                        Console.WriteLine($"{order}: {counts[order]}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Shuffler
                        {
                            public static void Shuffle<T>(List<T> items, System.Random random)
                            {
                                for (int i = items.Count - 1; i > 0; i--)
                                {
                                    int j = random.Next(i + 1);
                                    (items[i], items[j]) = (items[j], items[i]);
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
                "What makes a shuffle fair?",
                null,
                ["Every order of the items is as likely as any other", "Every item moves", "The first item always changes", "It uses a different seed each time"],
                0,
                "Fair means no order is favoured. Fisher-Yates gives each order exactly one way to happen."),
            new QuizQuestion(
                "In Fisher-Yates, which items can be picked for place i?",
                null,
                ["Any item from 0 to i, the ones not yet placed, including the one already at i", "Any item in the list", "Only items before i", "Only the item at i"],
                0,
                "Everything after i is placed for good. Picking from 0 to i, with Next(i + 1), is the hat with the names still in it."),
            new QuizQuestion(
                "Why is swapping each place with `random.Next(items.Count)` biased?",
                null,
                ["It rolls n × n × ... × n ways, which can't be shared out evenly among the orders", "It never moves the last item", "It's too slow", "It only works with a seed"],
                0,
                "Three cards: 27 ways for 6 orders. Some orders must get 5 ways and others 4."),
            new QuizQuestion(
                "You need the party in its own order and in a shuffled turn order. What do you shuffle?",
                null,
                ["A copy: new List<string>(party)", "The party list itself", "Nothing: shuffle the names as you print them", "The party, then sort it back"],
                0,
                "Shuffle works in place, and a List is shared by reference. A copy leaves the original as it was."),
        ],
        RecapCards =
        [
            new RecapCard("6.2.8.c1", "What does it mean to shuffle fairly?", "To put a list in a random order with every order as likely as any other."),
            new RecapCard("6.2.8.c2", "What are the steps of the Fisher-Yates shuffle?", "From the last index down to 1: pick j = random.Next(i + 1), then swap items i and j."),
            new RecapCard("6.2.8.c3", "What goes wrong with random.Next(i) instead of Next(i + 1)?", "No item can stay where it is, so most orders can never come up."),
            new RecapCard("6.2.8.c4", "Why is swapping with any index biased?", "It has n to the power n equally likely ways to roll, which can't be shared out evenly among the orders."),
        ],
    };

    private static LessonContent BellCurvesFromAddingDice() => new()
    {
        LessonId = "6.2.9",
        Concept = """
            A **distribution** is how often each result comes up over many tries, such as how often 2d6 makes 7 compared with 2. One die's distribution is flat: every face as likely as any other. Add dice together, and the middle totals start to win, because more pairs make them. With three or more dice, it's a **bell curve**: a distribution with most results in the middle and few at the ends, as you get from adding several dice together.

            **Why you'd want it.** Dice with the same range can feel completely different. A twenty-sided die gives a 1 as often as a 10: a master swordsman fumbles one swing in twenty, as often as he does anything else. Three six-sided dice give 3 to 18, but 10 and 11 come up 27 times as often as 3 or 18: skill shows, and disasters are rare. Choosing dice is choosing how steady the game feels, and a distribution shows you which you've chosen.

            Think of a town's people lined up by height. Most are somewhere in the middle; a few are very tall or very short. Each person's height comes from many small things added together, just like a total of several dice.

            **The smallest program:** every way two dice can land, counted, and drawn as a text histogram, a bar of # marks for each total.

            ```
            int[] counts = new int[13];
            for (int first = 1; first <= 6; first++)
            {
                for (int second = 1; second <= 6; second++)
                {
                    counts[first + second]++;
                }
            }

            for (int total = 2; total <= 12; total++)
            {
                Console.WriteLine($"{total,3} {counts[total],6} {new string('#', counts[total])}");
            }
            ```

            ```text
              2      1 #
              3      2 ##
              4      3 ###
              5      4 ####
              6      5 #####
              7      6 ######
              8      5 #####
              9      4 ####
             10      3 ###
             11      2 ##
             12      1 #
            ```

            **Piece by piece:**

            - `new int[13]` gives indexes 0 to 12, so each total can be its own index. 0 and 1 are never used; that's simpler than shifting every total down by 2.
            - The nested loops visit all 36 pairs, and each adds one to its total's count.
            - `{total,3}` and `{counts[total],6}` pad the numbers (lesson 1.9.11), so the bars start in a column.
            - `new string('#', n)` makes a string of n # marks: the bar.

            The bars make the shape plain: a peak at 7, falling away evenly to 2 and 12. With rolled dice, counts are in the hundreds, so each bar is scaled: the tallest gets a fixed width, and the rest in proportion.

            **The rules:**

            1. One die: flat. Two dice added: a peak in the middle. Three or more: a bell curve.
            2. Count every way, or roll many times with a seed, and draw one bar per result.
            3. Scale the bars to a width that fits the screen, from the tallest count.
            4. Choose dice by the feel you want: flat for swingy, more dice for steady.

            **Common mistakes:**

            - An array one too short: `new int[12]` has no index 12, so counting a 12 throws an IndexOutOfRangeException.
            - A bar of one # per roll after thousands of rolls: lines too long to read. Scale them.
            - Judging dice by their range. 1d12 and 2d6 both reach 12, but 1d12 rolls a 12 one time in 12, and 2d6 one time in 36.
            - Printing a Dictionary's counts in whatever order it gives them. Walk the results from lowest to highest instead.
            """,
        UnderTheHood = """
            **Why the middle wins.** A total of 2 needs both dice to show 1: one way. A total of 7 can be 1 and 6, 2 and 5, and so on: six ways. Each extra die multiplies the ways, and the middle totals collect the most, which is why the bell gets taller and narrower in proportion as dice are added.

            **The same idea everywhere.** Many small chances added together make a bell curve, whatever they are: that's why heights, scores and errors in measurement have this shape too. Mathematicians call the smooth version the normal distribution.

            **Steadier, not bigger.** 3d6 and 1d20 both average about 10.5, so neither does more on average. What changes is the spread: how far rolls stray from the average. A d20 roll of 15 or more comes 30% of the time; 3d6, under 10%.

            **Scaling the bars.** A bar's length is its count times the width, divided by the tallest count. Multiplying first keeps the sum in whole numbers without losing the small bars to integer division; a bar whose count is tiny may still round down to nothing, and its count beside it says so.
            """,
        Examples =
        [
            new WorkedExample(
                "Two dice, every way",
                """
                int[] counts = new int[13];
                for (int first = 1; first <= 6; first++)
                {
                    for (int second = 1; second <= 6; second++)
                    {
                        counts[first + second]++;
                    }
                }

                for (int total = 2; total <= 12; total++)
                {
                    Console.WriteLine($"{total,3} {counts[total],6} {new string('#', counts[total])}");
                }
                """,
                """
                This prints:

                ```text
                  2      1 #
                  3      2 ##
                  4      3 ###
                  5      4 ####
                  6      5 #####
                  7      6 ######
                  8      5 #####
                  9      4 ####
                 10      3 ###
                 11      2 ##
                 12      1 #
                ```

                Thirty-six pairs, counted by total: the exact distribution of 2d6, with no randomness. Each bar is one # per way, so 7's six ways make the longest bar, and 2 and 12 get one each.

                **Try this:** make the second die run to 4 instead of 6: a d6 plus a d4. The peak flattens into a plateau, from 5 to 7.
                """),
            new WorkedExample(
                "One die or two, rolled",
                """
                System.Random dice = new System.Random(2026);
                int[] one = new int[13];
                int[] two = new int[13];
                for (int i = 0; i < 3600; i++)
                {
                    one[dice.Next(1, 13)]++;
                }

                for (int i = 0; i < 3600; i++)
                {
                    two[dice.Next(1, 7) + dice.Next(1, 7)]++;
                }

                Console.WriteLine("1d12:");
                for (int total = 1; total <= 12; total++)
                {
                    Console.WriteLine($"{total,3} {one[total],6} {new string('#', one[total] / 20)}");
                }

                Console.WriteLine("2d6:");
                for (int total = 2; total <= 12; total++)
                {
                    Console.WriteLine($"{total,3} {two[total],6} {new string('#', two[total] / 20)}");
                }
                """,
                """
                This prints:

                ```text
                1d12:
                  1    288 ##############
                  2    331 ################
                  3    301 ###############
                  4    290 ##############
                  5    279 #############
                  6    317 ###############
                  7    317 ###############
                  8    283 ##############
                  9    301 ###############
                 10    279 #############
                 11    302 ###############
                 12    312 ###############
                2d6:
                  2    121 ######
                  3    191 #########
                  4    284 ##############
                  5    427 #####################
                  6    508 #########################
                  7    585 #############################
                  8    504 #########################
                  9    392 ###################
                 10    302 ###############
                 11    198 #########
                 12     88 ####
                ```

                Each # stands for 20 rolls. The d12's bars are all about 300 long, give or take chance: flat. The 2d6 bars rise to a peak at 7 and fall away, and a 12 is less than a third as common as on the d12.

                **Try this:** add a third die to the second chart, totals from 3 to 18. The peak moves to 10 and 11, and the ends get thinner still.
                """),
            new WorkedExample(
                "Three dice: the bell",
                """
                using Emberfall.Rules;

                DiceRoll roll = DiceRoll.Parse("3d6");
                Distribution spread = new Distribution(roll.Min, roll.Max);
                System.Random dice = new System.Random(2026);
                for (int i = 0; i < 10000; i++)
                {
                    spread.Add(roll.Roll(dice));
                }

                foreach (string line in spread.Bars(30))
                {
                    Console.WriteLine(line);
                }

                namespace Emberfall.Rules
                {
                    public class DiceRoll
                    {
                        private DiceRoll(int count, int sides, int modifier)
                        {
                            Count = count;
                            Sides = sides;
                            Modifier = modifier;
                        }

                        public int Count { get; }

                        public int Sides { get; }

                        public int Modifier { get; }

                        public int Min => Count + Modifier;

                        public int Max => Count * Sides + Modifier;

                        public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                        public static DiceRoll Parse(string text)
                        {
                            string notation = text.Replace(" ", "").ToLowerInvariant();
                            int d = notation.IndexOf('d');
                            if (d < 0)
                            {
                                throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                            }

                            string rest = notation.Substring(d + 1);
                            int sign = rest.IndexOf('+');
                            if (sign < 0)
                            {
                                sign = rest.IndexOf('-');
                            }

                            int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                            int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                            int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                            if (count < 1 || sides < 2)
                            {
                                throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                            }

                            return new DiceRoll(count, sides, modifier);
                        }

                        public int Roll(System.Random random)
                        {
                            int total = Modifier;
                            for (int die = 1; die <= Count; die++)
                            {
                                total += random.Next(1, Sides + 1);
                            }

                            return total;
                        }

                        public override string ToString()
                        {
                            if (Modifier > 0)
                            {
                                return $"{Count}d{Sides}+{Modifier}";
                            }

                            return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                        }

                        private static int Number(string part, string text)
                        {
                            if (!int.TryParse(part, out int number))
                            {
                                throw new FormatException($"'{text}' isn't dice notation.");
                            }

                            return number;
                        }
                    }

                    public class Distribution
                    {
                        private readonly int[] _counts;

                        public Distribution(int lowest, int highest)
                        {
                            if (highest < lowest)
                            {
                                throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                            }

                            Lowest = lowest;
                            Highest = highest;
                            _counts = new int[highest - lowest + 1];
                        }

                        public int Lowest { get; }

                        public int Highest { get; }

                        public int Total { get; private set; }

                        public void Add(int result)
                        {
                            if (result < Lowest || result > Highest)
                            {
                                throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                            }

                            _counts[result - Lowest]++;
                            Total++;
                        }

                        public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                        public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                        public List<string> Bars(int width)
                        {
                            int tallest = 0;
                            foreach (int count in _counts)
                            {
                                tallest = Math.Max(tallest, count);
                            }

                            List<string> lines = new List<string>();
                            for (int result = Lowest; result <= Highest; result++)
                            {
                                int count = CountOf(result);
                                int marks = tallest == 0 ? 0 : count * width / tallest;
                                lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                            }

                            return lines;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                  3     55 #
                  4    128 ##
                  5    288 ######
                  6    459 ##########
                  7    661 ###############
                  8   1009 #######################
                  9   1208 ############################
                 10   1207 ############################
                 11   1281 ##############################
                 12   1134 ##########################
                 13    989 #######################
                 14    704 ################
                 15    436 ##########
                 16    264 ######
                 17    134 ###
                 18     43 #
                ```

                Distribution is a rule that counts results from its lowest to its highest, and draws them. Its range comes from the DiceRoll: 3 to 18. Bars(30) gives the tallest count, 11's, 30 marks, and every other bar its share of 30. The bell is plain: rare at both ends, crowded in the middle.

                **Try this:** parse `"1d20"` instead. Twenty bars of about the same length: flat.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // Three six-sided dice, added: totals from 3 to 18.
                """,
                "Which totals come up most often?",
                ["10 and 11, the middle", "3 and 18, the ends", "All equally often", "18, the highest"],
                0,
                "Each has 27 of the 216 ways; 3 and 18 have one way each. Adding dice crowds the middle."),
            new PredictQuestion(
                """
                int count = 300;
                int tallest = 600;
                int width = 30;
                Console.WriteLine(count * width / tallest);
                """,
                "How many marks does this bar get?",
                ["15", "0", "30", "300"],
                0,
                "300 × 30 is 9,000, and 9,000 / 600 is 15: half the tallest bar. Dividing first, 300 / 600, would give 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.2.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Two four-sided dice",
                Prompt = """
                    This is the lesson's first program. Change it to two four-sided dice, totals from 2 to 8, so it prints:

                    ```text
                      2      1 #
                      3      2 ##
                      4      3 ###
                      5      4 ####
                      6      3 ###
                      7      2 ##
                      8      1 #
                    ```
                    """,
                StarterCode = """
                    int[] counts = new int[13];
                    for (int first = 1; first <= 6; first++)
                    {
                        for (int second = 1; second <= 6; second++)
                        {
                            counts[first + second]++;
                        }
                    }

                    for (int total = 2; total <= 12; total++)
                    {
                        Console.WriteLine($"{total,3} {counts[total],6} {new string('#', counts[total])}");
                    }
                    """,
                ExpectedOutput = "  2      1 #\n  3      2 ##\n  4      3 ###\n  5      4 ####\n  6      3 ###\n  7      2 ##\n  8      1 #",
                MustContain = ["first <= 4", "second <= 4", "total <= 8"],
                MustNotContain = ["first <= 6"],
                Hint = "Each die's loop runs to 4, and the totals now stop at 8. The array can stay as it is, or shrink to 9.",
                Solution = """
                    int[] counts = new int[9];
                    for (int first = 1; first <= 4; first++)
                    {
                        for (int second = 1; second <= 4; second++)
                        {
                            counts[first + second]++;
                        }
                    }

                    for (int total = 2; total <= 8; total++)
                    {
                        Console.WriteLine($"{total,3} {counts[total],6} {new string('#', counts[total])}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Every way three dice can land",
                Prompt = """
                    Write a plain program that counts every way three six-sided dice can land, by total, with three nested loops, and draws a bar of one # per way, laid out as in the lesson. Then print the most common totals, joined with `and`:

                    ```text
                      3      1 #
                      4      3 ###
                      5      6 ######
                      6     10 ##########
                      7     15 ###############
                      8     21 #####################
                      9     25 #########################
                     10     27 ###########################
                     11     27 ###########################
                     12     25 #########################
                     13     21 #####################
                     14     15 ###############
                     15     10 ##########
                     16      6 ######
                     17      3 ###
                     18      1 #
                    Most common: 10 and 11
                    ```
                    """,
                ExpectedOutput = "  3      1 #\n  4      3 ###\n  5      6 ######\n  6     10 ##########\n  7     15 ###############\n  8     21 #####################\n  9     25 #########################\n 10     27 ###########################\n 11     27 ###########################\n 12     25 #########################\n 13     21 #####################\n 14     15 ###############\n 15     10 ##########\n 16      6 ######\n 17      3 ###\n 18      1 #\nMost common: 10 and 11",
                MustContain = ["new string('#',", "string.Join(\" and \","],
                MustNotContain = ["Most common: 10", "Sharpen.Engine"],
                Hint = "An array of 19 counts. Find the largest count with Math.Max in a loop, then collect every total with that count into a List<int>.",
                Solution = """
                    int[] counts = new int[19];
                    for (int first = 1; first <= 6; first++)
                    {
                        for (int second = 1; second <= 6; second++)
                        {
                            for (int third = 1; third <= 6; third++)
                            {
                                counts[first + second + third]++;
                            }
                        }
                    }

                    int most = 0;
                    for (int total = 3; total <= 18; total++)
                    {
                        Console.WriteLine($"{total,3} {counts[total],6} {new string('#', counts[total])}");
                        most = Math.Max(most, counts[total]);
                    }

                    List<int> peaks = new List<int>();
                    for (int total = 3; total <= 18; total++)
                    {
                        if (counts[total] == most)
                        {
                            peaks.Add(total);
                        }
                    }

                    Console.WriteLine($"Most common: {string.Join(" and ", peaks)}");
                    """,
            },
            new Exercise
            {
                Id = "6.2.9.e3",
                Tier = ExerciseTier.Core,
                Title = "A flat die",
                Prompt = """
                    Write a plain program that rolls a six-sided die 6,000 times from `new System.Random(2)`, counts each face, and draws a bar of one # per 100 rolls, laid out as in the lesson:

                    ```text
                      1   1020 ##########
                      2   1028 ##########
                      3    948 #########
                      4    988 #########
                      5    999 #########
                      6   1017 ##########
                    ```

                    Every bar is about the same length: one die is flat.
                    """,
                ExpectedOutput = "  1   1020 ##########\n  2   1028 ##########\n  3    948 #########\n  4    988 #########\n  5    999 #########\n  6   1017 ##########",
                MustContain = ["new System.Random(2)", "/ 100)", "new string('#',"],
                MustNotContain = ["1020", "Sharpen.Engine"],
                Hint = "An array of 7 counts, so each face is its own index. The bar's length is the count divided by 100.",
                Solution = """
                    System.Random dice = new System.Random(2);
                    int[] counts = new int[7];
                    for (int i = 0; i < 6000; i++)
                    {
                        counts[dice.Next(1, 7)]++;
                    }

                    for (int face = 1; face <= 6; face++)
                    {
                        Console.WriteLine($"{face,3} {counts[face],6} {new string('#', counts[face] / 100)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Bars you can read",
                Prompt = """
                    This rolls 2d6 600 times and draws one # per roll, so the bars run off the screen. Make each # stand for 10 rolls:

                    ```text
                      2     20 ##
                      3     26 ##
                      4     53 #####
                      5     59 #####
                      6     92 #########
                      7    106 ##########
                      8     88 ########
                      9     67 ######
                     10     45 ####
                     11     24 ##
                     12     20 ##
                    ```
                    """,
                StarterCode = """
                    System.Random dice = new System.Random(3);
                    int[] counts = new int[13];
                    for (int i = 0; i < 600; i++)
                    {
                        counts[dice.Next(1, 7) + dice.Next(1, 7)]++;
                    }

                    for (int total = 2; total <= 12; total++)
                    {
                        Console.WriteLine($"{total,3} {counts[total],6} {new string('#', counts[total])}");
                    }
                    """,
                ExpectedOutput = "  2     20 ##\n  3     26 ##\n  4     53 #####\n  5     59 #####\n  6     92 #########\n  7    106 ##########\n  8     88 ########\n  9     67 ######\n 10     45 ####\n 11     24 ##\n 12     20 ##",
                MustContain = ["counts[total] / 10"],
                Hint = "Only the bar's length changes: the count divided by 10. The count beside it stays exact.",
                Solution = """
                    System.Random dice = new System.Random(3);
                    int[] counts = new int[13];
                    for (int i = 0; i < 600; i++)
                    {
                        counts[dice.Next(1, 7) + dice.Next(1, 7)]++;
                    }

                    for (int total = 2; total <= 12; total++)
                    {
                        Console.WriteLine($"{total,3} {counts[total],6} {new string('#', counts[total] / 10)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: Distribution",
                Prompt = """
                    Without looking back, write `Distribution` in namespace Emberfall.Rules: a constructor taking the lowest and highest results, refusing a highest below the lowest; Add, refusing results outside the range; CountOf; and `Bars(int width)`, giving back one line per result, laid out as in the lesson, with the tallest count getting `width` marks. Roll 2d6 3,600 times from `new System.Random(6)`, adding each total, and print `Bars(30)`:

                    ```text
                      2     95 ####
                      3    216 ##########
                      4    287 ##############
                      5    398 ###################
                      6    479 #######################
                      7    602 ##############################
                      8    491 ########################
                      9    417 ####################
                     10    311 ###############
                     11    209 ##########
                     12     95 ####
                    ```
                    """,
                ExpectedOutput = "  2     95 ####\n  3    216 ##########\n  4    287 ##############\n  5    398 ###################\n  6    479 #######################\n  7    602 ##############################\n  8    491 ########################\n  9    417 ####################\n 10    311 ###############\n 11    209 ##########\n 12     95 ####",
                MustContain = ["public class Distribution", "public List<string> Bars(int width)", "count * width / tallest", "new System.Random(6)"],
                MustNotContain = ["602", "Sharpen.Engine"],
                Hint = "Keep the counts in an array from lowest to highest: result - Lowest is the index. In Bars, find the tallest count first, then multiply before dividing.",
                Solution = """
                    using Emberfall.Rules;

                    Distribution spread = new Distribution(2, 12);
                    System.Random dice = new System.Random(6);
                    for (int i = 0; i < 3600; i++)
                    {
                        spread.Add(dice.Next(1, 7) + dice.Next(1, 7));
                    }

                    foreach (string line in spread.Bars(30))
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Swingy or steady",
                Prompt = """
                    Compare 1d20 with 3d6 by counting every way each can land. Write a plain program that works out, for each, the chance of 15 or more and the chance of 6 or less, to three decimal places, then says which is steadier:

                    ```text
                    1d20: 15 or more 0.300, 6 or less 0.300
                    3d6: 15 or more 0.093, 6 or less 0.093
                    3d6 is steadier: its rolls stay near the middle.
                    ```
                    """,
                ExpectedOutput = "1d20: 15 or more 0.300, 6 or less 0.300\n3d6: 15 or more 0.093, 6 or less 0.093\n3d6 is steadier: its rolls stay near the middle.",
                MustContain = ["(double)", ":F3}"],
                MustNotContain = ["0.300", "0.093", "Sharpen.Engine"],
                Hint = "One loop over the d20's faces, counting each end, and three nested loops for 3d6. Divide each count by 20 and by 216, casting first.",
                Solution = """
                    int highD20 = 0;
                    int lowD20 = 0;
                    for (int face = 1; face <= 20; face++)
                    {
                        if (face >= 15)
                        {
                            highD20++;
                        }

                        if (face <= 6)
                        {
                            lowD20++;
                        }
                    }

                    int high3d6 = 0;
                    int low3d6 = 0;
                    for (int first = 1; first <= 6; first++)
                    {
                        for (int second = 1; second <= 6; second++)
                        {
                            for (int third = 1; third <= 6; third++)
                            {
                                int total = first + second + third;
                                if (total >= 15)
                                {
                                    high3d6++;
                                }

                                if (total <= 6)
                                {
                                    low3d6++;
                                }
                            }
                        }
                    }

                    Console.WriteLine($"1d20: 15 or more {(double)highD20 / 20:F3}, 6 or less {(double)lowD20 / 20:F3}");
                    Console.WriteLine($"3d6: 15 or more {(double)high3d6 / 216:F3}, 6 or less {(double)low3d6 / 216:F3}");
                    Console.WriteLine("3d6 is steadier: its rolls stay near the middle.");
                    """,
            },
            new Exercise
            {
                Id = "6.2.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Chances from the counts",
                Prompt = """
                    Give this Distribution a method `ChanceOf(int result)`: its count divided by the total of everything added, or 0 if nothing has been added yet. Use it to print the chances of 2, 7 and 12 after 36,000 rolls of 2d6:

                    ```text
                    2: 0.029
                    7: 0.167
                    12: 0.027
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Distribution spread = new Distribution(2, 12);
                    System.Random dice = new System.Random(5);
                    for (int i = 0; i < 36000; i++)
                    {
                        spread.Add(dice.Next(1, 7) + dice.Next(1, 7));
                    }

                    foreach (int total in new[] { 2, 7, 12 })
                    {
                        Console.WriteLine($"{total}: {spread.CountOf(total)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "2: 0.029\n7: 0.167\n12: 0.027",
                MustContain = ["public double ChanceOf(int result)", "spread.ChanceOf(total)", ":F3}"],
                Hint = "Total already counts everything added. Cast before dividing, and use ?: for the empty case.",
                Solution = """
                    using Emberfall.Rules;

                    Distribution spread = new Distribution(2, 12);
                    System.Random dice = new System.Random(5);
                    for (int i = 0; i < 36000; i++)
                    {
                        spread.Add(dice.Next(1, 7) + dice.Next(1, 7));
                    }

                    foreach (int total in new[] { 2, 7, 12 })
                    {
                        Console.WriteLine($"{total}: {spread.ChanceOf(total):F3}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "What does 2d6+3 look like?",
                Prompt = """
                    Put DiceRoll and Distribution together. In namespace Emberfall.Rules, write DiceRoll, with Min, Max, Average and Roll, and Distribution, with Add and Bars. Parse `2d6+3`, make a Distribution from its Min to its Max, roll it 10,000 times from `new System.Random(2026)`, adding each roll to the distribution and to a running total, then print `Bars(30)` and the average rolled beside the expected value:

                    ```text
                      5    304 #####
                      6    571 ##########
                      7    789 ##############
                      8   1128 ####################
                      9   1410 #########################
                     10   1666 ##############################
                     11   1398 #########################
                     12   1141 ####################
                     13    800 ##############
                     14    530 #########
                     15    263 ####
                    Average rolled: 9.97, expected 10.00
                    ```
                    """,
                ExpectedOutput = "  5    304 #####\n  6    571 ##########\n  7    789 ##############\n  8   1128 ####################\n  9   1410 #########################\n 10   1666 ##############################\n 11   1398 #########################\n 12   1141 ####################\n 13    800 ##############\n 14    530 #########\n 15    263 ####\nAverage rolled: 9.97, expected 10.00",
                MustContain = ["DiceRoll.Parse(\"2d6+3\")", "new Distribution(roll.Min, roll.Max)", "new System.Random(2026)", "roll.Average"],
                MustNotContain = ["1666", "9.97", "Sharpen.Engine"],
                Hint = "Roll once per time round the loop, keep it in a variable, and use it twice: once for the distribution, once for the total.",
                Solution = """
                    using Emberfall.Rules;

                    DiceRoll roll = DiceRoll.Parse("2d6+3");
                    Distribution spread = new Distribution(roll.Min, roll.Max);
                    System.Random dice = new System.Random(2026);
                    int rolls = 10000;
                    int total = 0;
                    for (int i = 0; i < rolls; i++)
                    {
                        int result = roll.Roll(dice);
                        spread.Add(result);
                        total += result;
                    }

                    foreach (string line in spread.Bars(30))
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"Average rolled: {(double)total / rolls:F2}, expected {roll.Average:F2}");

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }

                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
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
                Id = "6.2.9.pc1",
                Title = "A bell curve in the Console window",
                Steps = """
                    1. Open Practice. In Assets/Scripts/Rules, make a MonoBehaviour Script called Distribution, and replace everything in it with the first file below.
                    2. In Assets/Scripts/Game, make a MonoBehaviour Script called DiceChart, and give it the second file. It rolls the notation in its Inspector many times with the combat generator, and logs the chart, one line per result.
                    3. Open the Randomness scene, make an empty game object called Dice Chart, and add DiceChart to it. Save the scene.
                    4. Press Play and read the Console window. Stop, set Notation to `1d20` in Dice Chart's Inspector, and press Play again. Then try `4d6`.

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class DiceChart : MonoBehaviour
                    {
                        [SerializeField] private int _seed = 2026;
                        [SerializeField] private string _notation = "3d6";
                        [SerializeField] private int _rolls = 10000;

                        void Start()
                        {
                            DiceRoll roll = DiceRoll.Parse(_notation);
                            Distribution spread = new Distribution(roll.Min, roll.Max);
                            GameDice dice = new GameDice(_seed);
                            for (int i = 0; i < _rolls; i++)
                            {
                                spread.Add(roll.Roll(dice.Combat));
                            }

                            Debug.Log($"{roll}, rolled {_rolls} times:");
                            foreach (string line in spread.Bars(30))
                            {
                                Debug.Log(line);
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `3d6, rolled 10000 times:` and then sixteen lines from 3 to 18, short bars at both ends and the longest in the middle: a bell. With `1d20`, twenty lines with bars of about the same length. With `4d6`, a taller, narrower bell from 4 to 24. The Console's own font isn't monospaced, so the columns may not line up exactly; the shape still shows.
                    """,
                Troubleshooting = """
                    - A FormatException in the Console: the notation in the Inspector is mistyped. Check it reads like `3d6`.
                    - Each line appears with a count after it, such as `(16)`: Collapse is on in the Console window, folding identical lines. Turn it off.
                    - `The type or namespace name 'DiceRoll' could not be found`: DiceRoll.cs and GameDice.cs, from earlier lessons' tasks, must be in Assets/Scripts/Rules.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.2.9.d1",
                Prompt = """
                    This should print the exact distribution of 2d6, but it stops with an IndexOutOfRangeException: Index was outside the bounds of the array. The first time the dice make 12, there's no index 12. Fix the array so it prints:

                    ```text
                      2      1 #
                      3      2 ##
                      4      3 ###
                      5      4 ####
                      6      5 #####
                      7      6 ######
                      8      5 #####
                      9      4 ####
                     10      3 ###
                     11      2 ##
                     12      1 #
                    ```
                    """,
                BrokenCode = """
                    int[] counts = new int[12];
                    for (int first = 1; first <= 6; first++)
                    {
                        for (int second = 1; second <= 6; second++)
                        {
                            counts[first + second]++;
                        }
                    }

                    for (int total = 2; total <= 12; total++)
                    {
                        Console.WriteLine($"{total,3} {counts[total],6} {new string('#', counts[total])}");
                    }
                    """,
                ExpectedOutput = "  2      1 #\n  3      2 ##\n  4      3 ###\n  5      4 ####\n  6      5 #####\n  7      6 ######\n  8      5 #####\n  9      4 ####\n 10      3 ###\n 11      2 ##\n 12      1 #",
                Hint = "An array of 12 has indexes 0 to 11. How many does it need for 12 to be one of them?",
                Solution = """
                    int[] counts = new int[13];
                    for (int first = 1; first <= 6; first++)
                    {
                        for (int second = 1; second <= 6; second++)
                        {
                            counts[first + second]++;
                        }
                    }

                    for (int total = 2; total <= 12; total++)
                    {
                        Console.WriteLine($"{total,3} {counts[total],6} {new string('#', counts[total])}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a distribution?",
                null,
                ["How often each result comes up over many tries", "The range from the lowest roll to the highest", "The average of many rolls", "A way of handing out loot"],
                0,
                "It's the whole picture: every result, and how often. A histogram draws it."),
            new QuizQuestion(
                "Why is a total of 7 the commonest on 2d6?",
                null,
                ["More pairs make 7 than any other total: six of the 36", "7 is lucky", "Dice are weighted towards the middle", "7 is the average of 1 and 12"],
                0,
                "Every pair is equally likely, and 7 has the most pairs: 1 and 6, 2 and 5, 3 and 4, and the same the other way round."),
            new QuizQuestion(
                "You want a hit roll where skill shows and disasters are rare. Which is better?",
                null,
                ["3d6: most rolls land near the middle", "1d20: every result equally likely", "1d18: the same range as 3d6", "They're the same: both average about 10.5"],
                0,
                "Same average, different spread. 3d6's bell keeps rolls near the middle, so extremes are rare."),
            new QuizQuestion(
                "How long is a bar for a count of 200, if the tallest count is 800 and the width is 40?",
                null,
                ["10 marks", "40 marks", "0 marks", "200 marks"],
                0,
                "200 × 40 / 800 = 10: a quarter of the tallest bar."),
        ],
        RecapCards =
        [
            new RecapCard("6.2.9.c1", "What is a distribution?", "How often each result comes up over many tries, such as how often 2d6 makes 7 compared with 2."),
            new RecapCard("6.2.9.c2", "What is a bell curve, and where do dice make one?", "A distribution crowded in the middle and thin at the ends. Adding several dice, such as 3d6, makes one."),
            new RecapCard("6.2.9.c3", "How do 1d20 and 3d6 differ, though both average about 10.5?", "1d20 is flat, so extremes are as likely as the middle; 3d6 is a bell, so rolls stay near the middle."),
            new RecapCard("6.2.9.c4", "How do you scale a histogram's bars?", "Give the tallest count a fixed width, and each other bar count × width / tallest, multiplying before dividing."),
        ],
    };

    private static LessonContent TestingRandomCode() => new()
    {
        LessonId = "6.2.10",
        Concept = """
            A test has to give the same answer every run (lesson 4.5.5), and random code gives different numbers every run. This unit has built three tools that settle it, and testing random code is choosing the right one for each question:

            1. **Loaded dice, through IDice.** "What happens when the roll is 20?" Hand the rule LoadedDice holding a 20, and check exactly what it does.
            2. **A fixed seed.** "Is every roll allowed?" Roll many times from a seeded generator, and check what must hold for every roll: never below the lowest, never above the highest, both ends reached, the same seed giving the same rolls.
            3. **A rate within a tolerance.** "Does it happen about as often as it should?" Roll many times from a seed, count, and check the share is near the chance. The **tolerance** is how far the share may stray and still pass, such as 0.02 either side of 0.75.

            **Why you'd want it.** Emberfall's design promises that even fights hit at least three times in four, and a rule like "a natural 20 doubles the blow" has to be exactly right. Without tests, a slip like `roll > 6` for `roll >= 6` quietly makes every fight harder, and nobody notices for weeks. With them, the slip fails the moment it's made.

            Think of a dice maker checking a new die. First she sets it down on each face and checks the number painted there. Then she rolls it a few thousand times and checks every face turned up about a sixth of the time. She never checks that the third roll of the morning was a 4.

            **The smallest program:** an attack rule, tested all three ways.

            ```
            using NUnit.Framework;
            using Emberfall.Rules;

            public class AttackTests
            {
                [Test]
                public void A_natural_20_doubles_the_damage()
                {
                    Attack attack = new Attack(new LoadedDice(20));

                    Assert.That(attack.Swing(8), Is.EqualTo(16));
                }

                [TestCase(1, 0)]
                [TestCase(5, 0)]
                [TestCase(6, 8)]
                [TestCase(19, 8)]
                public void The_roll_decides_the_damage(int roll, int damage)
                {
                    Attack attack = new Attack(new LoadedDice(roll));

                    Assert.That(attack.Swing(8), Is.EqualTo(damage));
                }

                [Test]
                public void Three_swings_in_four_hit()
                {
                    Attack attack = new Attack(new RandomDice(20, new System.Random(1)));
                    int swings = 10000;
                    int hits = 0;
                    for (int i = 0; i < swings; i++)
                    {
                        if (attack.Swing(8) > 0)
                        {
                            hits++;
                        }
                    }

                    Assert.That((double)hits / swings, Is.EqualTo(0.75).Within(0.02));
                }
            }

            namespace Emberfall.Rules
            {
                public interface IDice
                {
                    int Roll();
                }

                public class RandomDice : IDice
                {
                    private readonly int _sides;
                    private readonly System.Random _random;

                    public RandomDice(int sides, System.Random random)
                    {
                        if (sides < 2)
                        {
                            throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                        }

                        _sides = sides;
                        _random = random;
                    }

                    public int Roll() => _random.Next(1, _sides + 1);
                }

                public class LoadedDice : IDice
                {
                    private readonly int[] _rolls;
                    private int _next;

                    public LoadedDice(params int[] rolls)
                    {
                        if (rolls.Length == 0)
                        {
                            throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                        }

                        _rolls = rolls;
                    }

                    public int Roll()
                    {
                        int roll = _rolls[_next];
                        _next = (_next + 1) % _rolls.Length;
                        return roll;
                    }
                }

                public class Attack
                {
                    private readonly IDice _d20;

                    public Attack(IDice d20)
                    {
                        _d20 = d20;
                    }

                    public int Swing(int weapon)
                    {
                        int roll = _d20.Roll();
                        if (roll == 20)
                        {
                            return weapon * 2;
                        }

                        return roll >= 6 ? weapon : 0;
                    }
                }
            }
            ```

            ```text
            Passed: AttackTests.A_natural_20_doubles_the_damage
            Passed: AttackTests.The_roll_decides_the_damage(1, 0)
            Passed: AttackTests.The_roll_decides_the_damage(5, 0)
            Passed: AttackTests.The_roll_decides_the_damage(6, 8)
            Passed: AttackTests.The_roll_decides_the_damage(19, 8)
            Passed: AttackTests.Three_swings_in_four_hit
            ```

            **Piece by piece:**

            - Swing rolls a d20: 20 is a critical hit, double damage; 6 to 19 hits; 1 to 5 misses. That's 15 faces of 20 that hit: 0.75.
            - The first two tests load the die. Each [TestCase] (lesson 5.11.3) is one roll and the damage it must give, and the edges are there: 5 misses, 6 hits.
            - The last test swings 10,000 times with real dice from seed 1 and checks the share of hits is within 0.02 of 0.75, with Within (lesson 5.11.5). Seed 1 makes it the same every run, so it can never fail by bad luck.

            **The rules:**

            1. Test decisions with loaded dice: one roll, one exact answer.
            2. Test what holds for every roll with a fixed seed and many rolls.
            3. Test rates with a fixed seed, many rolls and a tolerance a few times wider than chance's wobble.
            4. Never test the exact numbers a seed happens to give.
            5. Keep the dice behind IDice and the generators handed in, so tests can choose them.

            **Common mistakes:**

            - `Assert.That(dice.Roll(), Is.EqualTo(4))` because seed 4's first roll was 4 today. Add one roll anywhere before it, or move to a .NET whose formula changed, and it fails, though nothing is wrong.
            - A rate test with no seed. It passes almost every run, and fails one day for no reason: a flaky test.
            - A tolerance too tight, such as Within(0.001) for 10,000 rolls: it fails on a correct rule. Too loose, such as Within(0.2): it passes a broken one.
            - Loading too few rolls. LoadedDice goes round again when it runs out, so a test that rolls more than it loaded gets its first roll back, and checks something it never meant to.
            """,
        UnderTheHood = """
            **How wide a tolerance.** A share counted over n rolls wobbles around the true chance p by roughly the square root of p × (1 - p) / n. For p = 0.75 and n = 10,000, that's about 0.004. A tolerance of 0.02 is about five times that: wide enough that a correct rule passes from almost any seed, narrow enough that 0.70, from a slip like `roll > 6`, fails. When you write a rate test, try two or three seeds: if it passes for all of them, it's testing the rule, not one seed's luck.

            **Why the seed still matters.** The tolerance makes failure unlikely; the seed makes it impossible. A test that passes from seed 1 today passes from seed 1 tomorrow, so a failure always means the code changed.

            **Why exact sequences are fragile.** A seed's numbers depend on every roll made before, so adding a roll anywhere shifts them, and Microsoft doesn't promise them across versions of .NET. Tests should break when a rule is wrong, not when the dice were asked once more.

            **In Unity.** These are Edit mode tests (lesson 5.11.5): the rules need no frames and no scene, so ten thousand swings take a moment. They'd be no use with Unity's Random: it's shared, so any other script's roll moves it, and the rules can't reach it anyway.
            """,
        Words =
        [
            new GlossaryWord("tolerance", "How far a result may stray from the value a test expects and still pass, such as 0.02 either side of a 75% chance."),
        ],
        Examples =
        [
            new WorkedExample(
                "An attack, tested three ways",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class AttackTests
                {
                    [Test]
                    public void A_natural_20_doubles_the_damage()
                    {
                        Attack attack = new Attack(new LoadedDice(20));

                        Assert.That(attack.Swing(8), Is.EqualTo(16));
                    }

                    [TestCase(1, 0)]
                    [TestCase(5, 0)]
                    [TestCase(6, 8)]
                    [TestCase(19, 8)]
                    public void The_roll_decides_the_damage(int roll, int damage)
                    {
                        Attack attack = new Attack(new LoadedDice(roll));

                        Assert.That(attack.Swing(8), Is.EqualTo(damage));
                    }

                    [Test]
                    public void Three_swings_in_four_hit()
                    {
                        Attack attack = new Attack(new RandomDice(20, new System.Random(1)));
                        int swings = 10000;
                        int hits = 0;
                        for (int i = 0; i < swings; i++)
                        {
                            if (attack.Swing(8) > 0)
                            {
                                hits++;
                            }
                        }

                        Assert.That((double)hits / swings, Is.EqualTo(0.75).Within(0.02));
                    }
                }

                namespace Emberfall.Rules
                {
                    public interface IDice
                    {
                        int Roll();
                    }

                    public class RandomDice : IDice
                    {
                        private readonly int _sides;
                        private readonly System.Random _random;

                        public RandomDice(int sides, System.Random random)
                        {
                            if (sides < 2)
                            {
                                throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                            }

                            _sides = sides;
                            _random = random;
                        }

                        public int Roll() => _random.Next(1, _sides + 1);
                    }

                    public class LoadedDice : IDice
                    {
                        private readonly int[] _rolls;
                        private int _next;

                        public LoadedDice(params int[] rolls)
                        {
                            if (rolls.Length == 0)
                            {
                                throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                            }

                            _rolls = rolls;
                        }

                        public int Roll()
                        {
                            int roll = _rolls[_next];
                            _next = (_next + 1) % _rolls.Length;
                            return roll;
                        }
                    }

                    public class Attack
                    {
                        private readonly IDice _d20;

                        public Attack(IDice d20)
                        {
                            _d20 = d20;
                        }

                        public int Swing(int weapon)
                        {
                            int roll = _d20.Roll();
                            if (roll == 20)
                            {
                                return weapon * 2;
                            }

                            return roll >= 6 ? weapon : 0;
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: AttackTests.A_natural_20_doubles_the_damage
                Passed: AttackTests.The_roll_decides_the_damage(1, 0)
                Passed: AttackTests.The_roll_decides_the_damage(5, 0)
                Passed: AttackTests.The_roll_decides_the_damage(6, 8)
                Passed: AttackTests.The_roll_decides_the_damage(19, 8)
                Passed: AttackTests.Three_swings_in_four_hit
                ```

                Each [TestCase] is a test of its own, with its own line. The loaded tests pin the rule down exactly where it changes: 5 against 6, 19 against 20. The rate test counts 7,473 hits in 10,000 swings: 0.7473, comfortably within 0.02 of 0.75.

                **Try this:** change `roll >= 6` to `roll > 6` in Swing. The case for 6 fails, and so does the rate: 0.6948 is more than 0.02 from 0.75.
                """),
            new WorkedExample(
                "Every roll allowed",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class DiceRollTests
                {
                    [TestCase("2d6+3")]
                    [TestCase("d20")]
                    [TestCase("3d4-1")]
                    public void Rolls_reach_both_ends_and_never_pass_them(string notation)
                    {
                        DiceRoll roll = DiceRoll.Parse(notation);
                        System.Random dice = new System.Random(1);
                        int lowest = int.MaxValue;
                        int highest = int.MinValue;

                        for (int i = 0; i < 10000; i++)
                        {
                            int result = roll.Roll(dice);
                            lowest = Math.Min(lowest, result);
                            highest = Math.Max(highest, result);
                        }

                        Assert.That(lowest, Is.EqualTo(roll.Min));
                        Assert.That(highest, Is.EqualTo(roll.Max));
                    }

                    [Test]
                    public void The_same_seed_gives_the_same_rolls()
                    {
                        DiceRoll roll = DiceRoll.Parse("2d6+3");
                        System.Random first = new System.Random(42);
                        System.Random second = new System.Random(42);

                        for (int i = 0; i < 100; i++)
                        {
                            Assert.That(roll.Roll(second), Is.EqualTo(roll.Roll(first)));
                        }
                    }

                    [Test]
                    public void Rolls_average_near_the_expected_value()
                    {
                        DiceRoll roll = DiceRoll.Parse("2d6+3");
                        System.Random dice = new System.Random(1);
                        int total = 0;

                        for (int i = 0; i < 10000; i++)
                        {
                            total += roll.Roll(dice);
                        }

                        Assert.That((double)total / 10000, Is.EqualTo(roll.Average).Within(0.1));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class DiceRoll
                    {
                        private DiceRoll(int count, int sides, int modifier)
                        {
                            Count = count;
                            Sides = sides;
                            Modifier = modifier;
                        }

                        public int Count { get; }

                        public int Sides { get; }

                        public int Modifier { get; }

                        public int Min => Count + Modifier;

                        public int Max => Count * Sides + Modifier;

                        public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                        public static DiceRoll Parse(string text)
                        {
                            string notation = text.Replace(" ", "").ToLowerInvariant();
                            int d = notation.IndexOf('d');
                            if (d < 0)
                            {
                                throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                            }

                            string rest = notation.Substring(d + 1);
                            int sign = rest.IndexOf('+');
                            if (sign < 0)
                            {
                                sign = rest.IndexOf('-');
                            }

                            int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                            int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                            int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                            if (count < 1 || sides < 2)
                            {
                                throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                            }

                            return new DiceRoll(count, sides, modifier);
                        }

                        public int Roll(System.Random random)
                        {
                            int total = Modifier;
                            for (int die = 1; die <= Count; die++)
                            {
                                total += random.Next(1, Sides + 1);
                            }

                            return total;
                        }

                        public override string ToString()
                        {
                            if (Modifier > 0)
                            {
                                return $"{Count}d{Sides}+{Modifier}";
                            }

                            return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                        }

                        private static int Number(string part, string text)
                        {
                            if (!int.TryParse(part, out int number))
                            {
                                throw new FormatException($"'{text}' isn't dice notation.");
                            }

                            return number;
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("2d6+3")
                Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("d20")
                Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("3d4-1")
                Passed: DiceRollTests.The_same_seed_gives_the_same_rolls
                Passed: DiceRollTests.Rolls_average_near_the_expected_value
                ```

                None of these knows which numbers seed 1 gives. The first checks the lowest and highest of 10,000 rolls are exactly Min and Max: a die that rolled 0, or never reached its top face, would fail it. The second checks two generators from one seed agree, roll for roll. The third checks the average, 9.95, is within 0.1 of 10.

                **Try this:** break Roll with `random.Next(1, Sides)`. The first test fails for every notation: the highest never reaches Max.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                [Test]
                public void The_first_roll_is_a_four()
                {
                    IDice die = new RandomDice(6, new System.Random(4));

                    Assert.That(die.Roll(), Is.EqualTo(4));
                }
                """,
                "What's wrong with this test?",
                ["It pins one seed's exact number, so it breaks when the rolls before it change, though the die is fine", "Nothing: a seed makes it safe", "RandomDice can't be tested", "It should use Unity's Random"],
                0,
                "It tests the generator's luck, not the die's rule. Check what must hold for every roll instead: from 1 to 6, both ends reached."),
            new PredictQuestion(
                """
                // 10,000 swings at a 0.75 chance, from seed 1: 7,473 hits.
                Assert.That(0.7473, Is.EqualTo(0.75).Within(0.001));
                """,
                "Does it pass?",
                ["No: 0.7473 is 0.0027 from 0.75, more than the tolerance", "Yes: it's close", "Yes: Within ignores small differences", "It depends on the seed"],
                0,
                "Chance alone makes the share wobble by about 0.004 at 10,000 rolls. A tolerance tighter than the wobble fails correct code."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.2.10.e1",
                Tier = ExerciseTier.Core,
                Title = "The critical case",
                Prompt = """
                    This is the lesson's first program. Add a fifth [TestCase] to The_roll_decides_the_damage, for a roll of 20 doing 16, after the case for 19:

                    ```text
                    Passed: AttackTests.A_natural_20_doubles_the_damage
                    Passed: AttackTests.The_roll_decides_the_damage(1, 0)
                    Passed: AttackTests.The_roll_decides_the_damage(5, 0)
                    Passed: AttackTests.The_roll_decides_the_damage(6, 8)
                    Passed: AttackTests.The_roll_decides_the_damage(19, 8)
                    Passed: AttackTests.The_roll_decides_the_damage(20, 16)
                    Passed: AttackTests.Three_swings_in_four_hit
                    ```
                    """,
                StarterCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class AttackTests
                    {
                        [Test]
                        public void A_natural_20_doubles_the_damage()
                        {
                            Attack attack = new Attack(new LoadedDice(20));

                            Assert.That(attack.Swing(8), Is.EqualTo(16));
                        }

                        [TestCase(1, 0)]
                        [TestCase(5, 0)]
                        [TestCase(6, 8)]
                        [TestCase(19, 8)]
                        public void The_roll_decides_the_damage(int roll, int damage)
                        {
                            Attack attack = new Attack(new LoadedDice(roll));

                            Assert.That(attack.Swing(8), Is.EqualTo(damage));
                        }

                        [Test]
                        public void Three_swings_in_four_hit()
                        {
                            Attack attack = new Attack(new RandomDice(20, new System.Random(1)));
                            int swings = 10000;
                            int hits = 0;
                            for (int i = 0; i < swings; i++)
                            {
                                if (attack.Swing(8) > 0)
                                {
                                    hits++;
                                }
                            }

                            Assert.That((double)hits / swings, Is.EqualTo(0.75).Within(0.02));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class LoadedDice : IDice
                        {
                            private readonly int[] _rolls;
                            private int _next;

                            public LoadedDice(params int[] rolls)
                            {
                                if (rolls.Length == 0)
                                {
                                    throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                                }

                                _rolls = rolls;
                            }

                            public int Roll()
                            {
                                int roll = _rolls[_next];
                                _next = (_next + 1) % _rolls.Length;
                                return roll;
                            }
                        }

                        public class Attack
                        {
                            private readonly IDice _d20;

                            public Attack(IDice d20)
                            {
                                _d20 = d20;
                            }

                            public int Swing(int weapon)
                            {
                                int roll = _d20.Roll();
                                if (roll == 20)
                                {
                                    return weapon * 2;
                                }

                                return roll >= 6 ? weapon : 0;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: AttackTests.A_natural_20_doubles_the_damage\nPassed: AttackTests.The_roll_decides_the_damage(1, 0)\nPassed: AttackTests.The_roll_decides_the_damage(5, 0)\nPassed: AttackTests.The_roll_decides_the_damage(6, 8)\nPassed: AttackTests.The_roll_decides_the_damage(19, 8)\nPassed: AttackTests.The_roll_decides_the_damage(20, 16)\nPassed: AttackTests.Three_swings_in_four_hit",
                MustContain = ["[TestCase(20, 16)]"],
                Hint = "One more attribute line above the method, under [TestCase(19, 8)].",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class AttackTests
                    {
                        [Test]
                        public void A_natural_20_doubles_the_damage()
                        {
                            Attack attack = new Attack(new LoadedDice(20));

                            Assert.That(attack.Swing(8), Is.EqualTo(16));
                        }

                        [TestCase(1, 0)]
                        [TestCase(5, 0)]
                        [TestCase(6, 8)]
                        [TestCase(19, 8)]
                        [TestCase(20, 16)]
                        public void The_roll_decides_the_damage(int roll, int damage)
                        {
                            Attack attack = new Attack(new LoadedDice(roll));

                            Assert.That(attack.Swing(8), Is.EqualTo(damage));
                        }

                        [Test]
                        public void Three_swings_in_four_hit()
                        {
                            Attack attack = new Attack(new RandomDice(20, new System.Random(1)));
                            int swings = 10000;
                            int hits = 0;
                            for (int i = 0; i < swings; i++)
                            {
                                if (attack.Swing(8) > 0)
                                {
                                    hits++;
                                }
                            }

                            Assert.That((double)hits / swings, Is.EqualTo(0.75).Within(0.02));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class LoadedDice : IDice
                        {
                            private readonly int[] _rolls;
                            private int _next;

                            public LoadedDice(params int[] rolls)
                            {
                                if (rolls.Length == 0)
                                {
                                    throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                                }

                                _rolls = rolls;
                            }

                            public int Roll()
                            {
                                int roll = _rolls[_next];
                                _next = (_next + 1) % _rolls.Length;
                                return roll;
                            }
                        }

                        public class Attack
                        {
                            private readonly IDice _d20;

                            public Attack(IDice d20)
                            {
                                _d20 = d20;
                            }

                            public int Swing(int weapon)
                            {
                                int roll = _d20.Roll();
                                if (roll == 20)
                                {
                                    return weapon * 2;
                                }

                                return roll >= 6 ? weapon : 0;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.10.e2",
                Tier = ExerciseTier.Core,
                Title = "A dart trap, loaded",
                Prompt = """
                    In namespace Emberfall.Rules, write `IDice`, `LoadedDice`, and a `DartTrap` handed a twenty-sided IDice in its constructor, whose `Dodges(int nimbleness)` rolls once and gives back whether the roll plus the nimbleness is 12 or more. Then write `DartTrapTests` with one [TestCase] test, `Twelve_or_more_dodges(int roll, int nimbleness, bool dodged)`, loading the die with the roll, and these four cases:

                    ```text
                    Passed: DartTrapTests.Twelve_or_more_dodges(11, 0, false)
                    Passed: DartTrapTests.Twelve_or_more_dodges(12, 0, true)
                    Passed: DartTrapTests.Twelve_or_more_dodges(10, 2, true)
                    Passed: DartTrapTests.Twelve_or_more_dodges(1, 2, false)
                    ```
                    """,
                ExpectedOutput = "Passed: DartTrapTests.Twelve_or_more_dodges(11, 0, false)\nPassed: DartTrapTests.Twelve_or_more_dodges(12, 0, true)\nPassed: DartTrapTests.Twelve_or_more_dodges(10, 2, true)\nPassed: DartTrapTests.Twelve_or_more_dodges(1, 2, false)",
                MustContain = ["using NUnit.Framework;", "[TestCase(11, 0, false)]", "new DartTrap(new LoadedDice(roll))", "public bool Dodges(int nimbleness)"],
                MustNotContain = ["Sharpen.Engine", "System.Random"],
                Hint = "Dodges is one line: `_d20.Roll() + nimbleness >= 12`. Each test makes the trap with dice loaded with its roll, then checks Dodges against dodged.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DartTrapTests
                    {
                        [TestCase(11, 0, false)]
                        [TestCase(12, 0, true)]
                        [TestCase(10, 2, true)]
                        [TestCase(1, 2, false)]
                        public void Twelve_or_more_dodges(int roll, int nimbleness, bool dodged)
                        {
                            DartTrap trap = new DartTrap(new LoadedDice(roll));

                            Assert.That(trap.Dodges(nimbleness), Is.EqualTo(dodged));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class LoadedDice : IDice
                        {
                            private readonly int[] _rolls;
                            private int _next;

                            public LoadedDice(params int[] rolls)
                            {
                                if (rolls.Length == 0)
                                {
                                    throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                                }

                                _rolls = rolls;
                            }

                            public int Roll()
                            {
                                int roll = _rolls[_next];
                                _next = (_next + 1) % _rolls.Length;
                                return roll;
                            }
                        }

                        public class DartTrap
                        {
                            private readonly IDice _d20;

                            public DartTrap(IDice d20)
                            {
                                _d20 = d20;
                            }

                            public bool Dodges(int nimbleness) => _d20.Roll() + nimbleness >= 12;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Every face, and no more",
                Prompt = """
                    In namespace Emberfall.Rules, write `IDice` and `RandomDice`. Then write `RandomDiceTests` with two tests:

                    - `Every_roll_is_from_1_to_6`: a six-sided RandomDice from `new System.Random(4)`, rolled 6,000 times; the lowest roll is exactly 1 and the highest exactly 6.
                    - `The_same_seed_gives_the_same_rolls`: two six-sided RandomDice, each from its own `new System.Random(42)`, agree for 100 rolls.

                    ```text
                    Passed: RandomDiceTests.Every_roll_is_from_1_to_6
                    Passed: RandomDiceTests.The_same_seed_gives_the_same_rolls
                    ```
                    """,
                ExpectedOutput = "Passed: RandomDiceTests.Every_roll_is_from_1_to_6\nPassed: RandomDiceTests.The_same_seed_gives_the_same_rolls",
                MustContain = ["using NUnit.Framework;", "new System.Random(4)", "Math.Min(", "Math.Max(", "Is.EqualTo(1)", "Is.EqualTo(6)"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Start lowest at int.MaxValue and highest at int.MinValue, so the first roll replaces both. For the second test, assert inside the loop.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class RandomDiceTests
                    {
                        [Test]
                        public void Every_roll_is_from_1_to_6()
                        {
                            IDice die = new RandomDice(6, new System.Random(4));
                            int lowest = int.MaxValue;
                            int highest = int.MinValue;

                            for (int i = 0; i < 6000; i++)
                            {
                                int roll = die.Roll();
                                lowest = Math.Min(lowest, roll);
                                highest = Math.Max(highest, roll);
                            }

                            Assert.That(lowest, Is.EqualTo(1));
                            Assert.That(highest, Is.EqualTo(6));
                        }

                        [Test]
                        public void The_same_seed_gives_the_same_rolls()
                        {
                            IDice first = new RandomDice(6, new System.Random(42));
                            IDice second = new RandomDice(6, new System.Random(42));

                            for (int i = 0; i < 100; i++)
                            {
                                Assert.That(second.Roll(), Is.EqualTo(first.Roll()));
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.10.e4",
                Tier = ExerciseTier.Core,
                Title = "A test that tested luck",
                Prompt = """
                    This test pinned seed 4's first three rolls, 5, 6 and 4. Then someone rolled once more before them, and it fails, though the die is fine. Replace it with a test that checks what must hold for every roll: `Every_roll_is_from_1_to_6`, rolling 6,000 times from the same die and checking the lowest is 1 and the highest 6:

                    ```text
                    Passed: DieTests.Every_roll_is_from_1_to_6
                    ```
                    """,
                StarterCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DieTests
                    {
                        [Test]
                        public void The_first_rolls_are_5_6_and_4()
                        {
                            IDice die = new RandomDice(6, new System.Random(4));
                            die.Roll();

                            Assert.That(die.Roll(), Is.EqualTo(5));
                            Assert.That(die.Roll(), Is.EqualTo(6));
                            Assert.That(die.Roll(), Is.EqualTo(4));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DieTests.Every_roll_is_from_1_to_6",
                MustContain = ["public void Every_roll_is_from_1_to_6()", "Is.EqualTo(1)", "Is.EqualTo(6)"],
                MustNotContain = ["Is.EqualTo(5)", "The_first_rolls"],
                Hint = "Keep the die, and the extra roll if you like: a test of what every roll must be doesn't care how many came before.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DieTests
                    {
                        [Test]
                        public void Every_roll_is_from_1_to_6()
                        {
                            IDice die = new RandomDice(6, new System.Random(4));
                            int lowest = int.MaxValue;
                            int highest = int.MinValue;

                            for (int i = 0; i < 6000; i++)
                            {
                                int roll = die.Roll();
                                lowest = Math.Min(lowest, roll);
                                highest = Math.Max(highest, roll);
                            }

                            Assert.That(lowest, Is.EqualTo(1));
                            Assert.That(highest, Is.EqualTo(6));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: one critical in twenty",
                Prompt = """
                    Without looking back, write the lesson's `IDice`, `RandomDice` and `Attack` in namespace Emberfall.Rules, and a test `AttackTests.One_swing_in_twenty_is_critical`: swing 20,000 times with a twenty-sided RandomDice from `new System.Random(3)`, count the swings that do double damage, and check the share is within 0.01 of 0.05:

                    ```text
                    Passed: AttackTests.One_swing_in_twenty_is_critical
                    ```
                    """,
                ExpectedOutput = "Passed: AttackTests.One_swing_in_twenty_is_critical",
                MustContain = ["new System.Random(3)", "Is.EqualTo(0.05).Within(0.01)", "(double)"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Swing(8) is 16 only on a critical. Count those, divide by the swings as a double, and assert with Within.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class AttackTests
                    {
                        [Test]
                        public void One_swing_in_twenty_is_critical()
                        {
                            Attack attack = new Attack(new RandomDice(20, new System.Random(3)));
                            int swings = 20000;
                            int criticals = 0;
                            for (int i = 0; i < swings; i++)
                            {
                                if (attack.Swing(8) == 16)
                                {
                                    criticals++;
                                }
                            }

                            Assert.That((double)criticals / swings, Is.EqualTo(0.05).Within(0.01));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class Attack
                        {
                            private readonly IDice _d20;

                            public Attack(IDice d20)
                            {
                                _d20 = d20;
                            }

                            public int Swing(int weapon)
                            {
                                int roll = _d20.Roll();
                                if (roll == 20)
                                {
                                    return weapon * 2;
                                }

                                return roll >= 6 ? weapon : 0;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The loot table keeps its word",
                Prompt = """
                    Write `WeightedTable<T>` in namespace Emberfall.Rules, and `WolfLootTests` with a [SetUp] method `FillTheTable` making a table of a grey pelt 6, a wolf fang 3 and a silver collar 1. Two rate tests each pick 10,000 times from `new System.Random(7)`:

                    - `A_pelt_comes_six_times_in_ten`: the share of pelts is within 0.02 of 0.6.
                    - `A_collar_comes_one_time_in_ten`: the share of collars is within 0.02 of 0.1.

                    ```text
                    Passed: WolfLootTests.A_pelt_comes_six_times_in_ten
                    Passed: WolfLootTests.A_collar_comes_one_time_in_ten
                    ```
                    """,
                ExpectedOutput = "Passed: WolfLootTests.A_pelt_comes_six_times_in_ten\nPassed: WolfLootTests.A_collar_comes_one_time_in_ten",
                MustContain = ["[SetUp]", "public void FillTheTable()", "new System.Random(7)", ".Within(0.02)"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "The fixture keeps the table in a field filled by [SetUp], as `= null!` until then. A small method that picks 10,000 times and gives back the share of one item saves writing the loop twice.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class WolfLootTests
                    {
                        private WeightedTable<string> _loot = null!;

                        [SetUp]
                        public void FillTheTable()
                        {
                            _loot = new WeightedTable<string>();
                            _loot.Add("a grey pelt", 6);
                            _loot.Add("a wolf fang", 3);
                            _loot.Add("a silver collar", 1);
                        }

                        [Test]
                        public void A_pelt_comes_six_times_in_ten()
                        {
                            Assert.That(ShareOf("a grey pelt"), Is.EqualTo(0.6).Within(0.02));
                        }

                        [Test]
                        public void A_collar_comes_one_time_in_ten()
                        {
                            Assert.That(ShareOf("a silver collar"), Is.EqualTo(0.1).Within(0.02));
                        }

                        private double ShareOf(string item)
                        {
                            System.Random random = new System.Random(7);
                            int picks = 10000;
                            int found = 0;
                            for (int i = 0; i < picks; i++)
                            {
                                if (_loot.Pick(random) == item)
                                {
                                    found++;
                                }
                            }

                            return (double)found / picks;
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                if (weight < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                                }

                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }

                            public T Pick(System.Random random)
                            {
                                if (TotalWeight == 0)
                                {
                                    throw new InvalidOperationException("The table has nothing in it to pick.");
                                }

                                int roll = random.Next(TotalWeight);
                                for (int i = 0; i < _items.Count; i++)
                                {
                                    if (roll < _weights[i])
                                    {
                                        return _items[i];
                                    }

                                    roll -= _weights[i];
                                }

                                throw new InvalidOperationException("The weights don't add up to the total.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Too tight to pass",
                Prompt = """
                    This rate test fails on a correct rule: 7,473 hits in 10,000 swings is 0.7473, and Within(0.001) wants 0.749 to 0.751. Chance alone wobbles more than that at 10,000 swings. Give it the lesson's tolerance, 0.02, so it passes:

                    ```text
                    Passed: AttackTests.Three_swings_in_four_hit
                    ```
                    """,
                StarterCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class AttackTests
                    {
                        [Test]
                        public void Three_swings_in_four_hit()
                        {
                            Attack attack = new Attack(new RandomDice(20, new System.Random(1)));
                            int swings = 10000;
                            int hits = 0;
                            for (int i = 0; i < swings; i++)
                            {
                                if (attack.Swing(8) > 0)
                                {
                                    hits++;
                                }
                            }

                            Assert.That((double)hits / swings, Is.EqualTo(0.75).Within(0.001));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class Attack
                        {
                            private readonly IDice _d20;

                            public Attack(IDice d20)
                            {
                                _d20 = d20;
                            }

                            public int Swing(int weapon)
                            {
                                int roll = _d20.Roll();
                                if (roll == 20)
                                {
                                    return weapon * 2;
                                }

                                return roll >= 6 ? weapon : 0;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: AttackTests.Three_swings_in_four_hit",
                MustContain = ["Is.EqualTo(0.75).Within(0.02)"],
                MustNotContain = ["Within(0.001)"],
                Hint = "Only the tolerance is wrong. The rule and the count are fine.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class AttackTests
                    {
                        [Test]
                        public void Three_swings_in_four_hit()
                        {
                            Attack attack = new Attack(new RandomDice(20, new System.Random(1)));
                            int swings = 10000;
                            int hits = 0;
                            for (int i = 0; i < swings; i++)
                            {
                                if (attack.Swing(8) > 0)
                                {
                                    hits++;
                                }
                            }

                            Assert.That((double)hits / swings, Is.EqualTo(0.75).Within(0.02));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class Attack
                        {
                            private readonly IDice _d20;

                            public Attack(IDice d20)
                            {
                                _d20 = d20;
                            }

                            public int Swing(int weapon)
                            {
                                int roll = _d20.Roll();
                                if (roll == 20)
                                {
                                    return weapon * 2;
                                }

                                return roll >= 6 ? weapon : 0;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A loot table you can trust",
                Prompt = """
                    Write `WeightedTable<T>` in namespace Emberfall.Rules, and `WeightedTableTests` with five tests, each making its own table:

                    1. `A_weight_of_0_is_refused`: Add with weight 0 throws an ArgumentOutOfRangeException.
                    2. `An_empty_table_cannot_pick`: Pick on a table with nothing in it throws an InvalidOperationException.
                    3. `A_lone_item_is_always_picked`: a table holding only a grey pelt gives the pelt 100 times out of 100, from `new System.Random(1)`.
                    4. `The_same_seed_picks_the_same_items`: a pelt 6, fang 3, collar 1 table, picked 100 times from two generators made from seed 42, agrees every time.
                    5. `A_one_in_ten_item_comes_about_one_time_in_ten`: the same table, picked 10,000 times from `new System.Random(7)`; the collar's share is within 0.02 of 0.1.

                    ```text
                    Passed: WeightedTableTests.A_weight_of_0_is_refused
                    Passed: WeightedTableTests.An_empty_table_cannot_pick
                    Passed: WeightedTableTests.A_lone_item_is_always_picked
                    Passed: WeightedTableTests.The_same_seed_picks_the_same_items
                    Passed: WeightedTableTests.A_one_in_ten_item_comes_about_one_time_in_ten
                    ```
                    """,
                ExpectedOutput = "Passed: WeightedTableTests.A_weight_of_0_is_refused\nPassed: WeightedTableTests.An_empty_table_cannot_pick\nPassed: WeightedTableTests.A_lone_item_is_always_picked\nPassed: WeightedTableTests.The_same_seed_picks_the_same_items\nPassed: WeightedTableTests.A_one_in_ten_item_comes_about_one_time_in_ten",
                MustContain = ["Assert.Throws<ArgumentOutOfRangeException>(", "Assert.Throws<InvalidOperationException>(", "new System.Random(42)", ".Within(0.02)"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Assert.Throws takes a lambda that does the one thing that should throw (lesson 4.4.7). A private method that builds the three-item table saves writing it twice.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class WeightedTableTests
                    {
                        [Test]
                        public void A_weight_of_0_is_refused()
                        {
                            WeightedTable<string> table = new WeightedTable<string>();

                            Assert.Throws<ArgumentOutOfRangeException>(() => table.Add("a dragon egg", 0));
                        }

                        [Test]
                        public void An_empty_table_cannot_pick()
                        {
                            WeightedTable<string> table = new WeightedTable<string>();

                            Assert.Throws<InvalidOperationException>(() => table.Pick(new System.Random(1)));
                        }

                        [Test]
                        public void A_lone_item_is_always_picked()
                        {
                            WeightedTable<string> table = new WeightedTable<string>();
                            table.Add("a grey pelt", 6);
                            System.Random random = new System.Random(1);

                            for (int i = 0; i < 100; i++)
                            {
                                Assert.That(table.Pick(random), Is.EqualTo("a grey pelt"));
                            }
                        }

                        [Test]
                        public void The_same_seed_picks_the_same_items()
                        {
                            WeightedTable<string> table = WolfLoot();
                            System.Random first = new System.Random(42);
                            System.Random second = new System.Random(42);

                            for (int i = 0; i < 100; i++)
                            {
                                Assert.That(table.Pick(second), Is.EqualTo(table.Pick(first)));
                            }
                        }

                        [Test]
                        public void A_one_in_ten_item_comes_about_one_time_in_ten()
                        {
                            WeightedTable<string> table = WolfLoot();
                            System.Random random = new System.Random(7);
                            int picks = 10000;
                            int collars = 0;
                            for (int i = 0; i < picks; i++)
                            {
                                if (table.Pick(random) == "a silver collar")
                                {
                                    collars++;
                                }
                            }

                            Assert.That((double)collars / picks, Is.EqualTo(0.1).Within(0.02));
                        }

                        private static WeightedTable<string> WolfLoot()
                        {
                            WeightedTable<string> table = new WeightedTable<string>();
                            table.Add("a grey pelt", 6);
                            table.Add("a wolf fang", 3);
                            table.Add("a silver collar", 1);
                            return table;
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class WeightedTable<T>
                        {
                            private readonly List<T> _items = new List<T>();
                            private readonly List<int> _weights = new List<int>();

                            public int TotalWeight { get; private set; }

                            public void Add(T item, int weight)
                            {
                                if (weight < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(weight), "A weight must be at least 1.");
                                }

                                _items.Add(item);
                                _weights.Add(weight);
                                TotalWeight += weight;
                            }

                            public T Pick(System.Random random)
                            {
                                if (TotalWeight == 0)
                                {
                                    throw new InvalidOperationException("The table has nothing in it to pick.");
                                }

                                int roll = random.Next(TotalWeight);
                                for (int i = 0; i < _items.Count; i++)
                                {
                                    if (roll < _weights[i])
                                    {
                                        return _items[i];
                                    }

                                    roll -= _weights[i];
                                }

                                throw new InvalidOperationException("The weights don't add up to the total.");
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
                Id = "6.2.10.pc1",
                Title = "Random rules, tested in Unity",
                Steps = """
                    1. Open Practice and the Test Runner (Window > General > Test Runner).
                    2. In Assets/Scripts/Rules, make a MonoBehaviour Script called Attack, and replace everything in it with the first file below.
                    3. In Assets/Scripts/Tests, make a C# Test Script called AttackTests, and give it the second file: the lesson's tests, with the usings Unity needs.
                    4. Open DiceRollTests from lesson 6.2.6's task, and add the lesson's Rolls_reach_both_ends_and_never_pass_them test to it, with its three [TestCase] lines. It uses Math, so add `using System;` at the top.
                    5. Save, switch to Unity, and click Run All in the EditMode tab.
                    6. Change `roll >= 6` to `roll > 6` in Attack.cs, save, and Run All again. Then put it back.

                    ```
                    namespace Emberfall.Rules
                    {
                        public class Attack
                        {
                            private readonly IDice _d20;

                            public Attack(IDice d20)
                            {
                                _d20 = d20;
                            }

                            public int Swing(int weapon)
                            {
                                int roll = _d20.Roll();
                                if (roll == 20)
                                {
                                    return weapon * 2;
                                }

                                return roll >= 6 ? weapon : 0;
                            }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class AttackTests
                    {
                        [Test]
                        public void A_natural_20_doubles_the_damage()
                        {
                            Attack attack = new Attack(new LoadedDice(20));

                            Assert.That(attack.Swing(8), Is.EqualTo(16));
                        }

                        [TestCase(1, 0)]
                        [TestCase(5, 0)]
                        [TestCase(6, 8)]
                        [TestCase(19, 8)]
                        public void The_roll_decides_the_damage(int roll, int damage)
                        {
                            Attack attack = new Attack(new LoadedDice(roll));

                            Assert.That(attack.Swing(8), Is.EqualTo(damage));
                        }

                        [Test]
                        public void Three_swings_in_four_hit()
                        {
                            Attack attack = new Attack(new RandomDice(20, new System.Random(1)));
                            int swings = 10000;
                            int hits = 0;
                            for (int i = 0; i < swings; i++)
                            {
                                if (attack.Swing(8) > 0)
                                {
                                    hits++;
                                }
                            }

                            Assert.That((double)hits / swings, Is.EqualTo(0.75).Within(0.02));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The first Run All turns everything green: AttackTests' six (the [TestCase] rows each have a line of their own) and DiceRollTests' three new cases with the rest. After step 6, two turn red: The_roll_decides_the_damage(6, 8), with `Expected: 8` and `But was:  0`, and Three_swings_in_four_hit, whose share is about 0.70. Put back, all green again. If a rate test ever fails with the line unchanged, Unity's .NET gives seed 1 different numbers from your phone's; the tolerance is wide enough that this shouldn't happen.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'LoadedDice' could not be found`: Dice.cs from lesson 6.2.3's task holds IDice, RandomDice and LoadedDice; it must be in Assets/Scripts/Rules.
                    - The new DiceRollTests cases say `The name 'Math' does not exist`: add `using System;` to DiceRollTests.cs.
                    - AttackTests doesn't appear: it's not in Assets/Scripts/Tests, the folder with Emberfall.Tests.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.2.10.d1",
                Prompt = """
                    The tests have caught a slip in the rule. Two fail:

                    ```text
                    Passed: AttackTests.A_natural_20_doubles_the_damage
                    Passed: AttackTests.The_roll_decides_the_damage(1, 0)
                    Passed: AttackTests.The_roll_decides_the_damage(5, 0)
                    Failed: AttackTests.The_roll_decides_the_damage(6, 8)
                    Passed: AttackTests.The_roll_decides_the_damage(19, 8)
                    Failed: AttackTests.Three_swings_in_four_hit
                    ```

                    The case for 6 says `Expected: 8` and `But was:  0`, and the rate came out at 0.6948. Fix Swing, not the tests, so they all pass.
                    """,
                BrokenCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class AttackTests
                    {
                        [Test]
                        public void A_natural_20_doubles_the_damage()
                        {
                            Attack attack = new Attack(new LoadedDice(20));

                            Assert.That(attack.Swing(8), Is.EqualTo(16));
                        }

                        [TestCase(1, 0)]
                        [TestCase(5, 0)]
                        [TestCase(6, 8)]
                        [TestCase(19, 8)]
                        public void The_roll_decides_the_damage(int roll, int damage)
                        {
                            Attack attack = new Attack(new LoadedDice(roll));

                            Assert.That(attack.Swing(8), Is.EqualTo(damage));
                        }

                        [Test]
                        public void Three_swings_in_four_hit()
                        {
                            Attack attack = new Attack(new RandomDice(20, new System.Random(1)));
                            int swings = 10000;
                            int hits = 0;
                            for (int i = 0; i < swings; i++)
                            {
                                if (attack.Swing(8) > 0)
                                {
                                    hits++;
                                }
                            }

                            Assert.That((double)hits / swings, Is.EqualTo(0.75).Within(0.02));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class LoadedDice : IDice
                        {
                            private readonly int[] _rolls;
                            private int _next;

                            public LoadedDice(params int[] rolls)
                            {
                                if (rolls.Length == 0)
                                {
                                    throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                                }

                                _rolls = rolls;
                            }

                            public int Roll()
                            {
                                int roll = _rolls[_next];
                                _next = (_next + 1) % _rolls.Length;
                                return roll;
                            }
                        }

                        public class Attack
                        {
                            private readonly IDice _d20;

                            public Attack(IDice d20)
                            {
                                _d20 = d20;
                            }

                            public int Swing(int weapon)
                            {
                                int roll = _d20.Roll();
                                if (roll == 20)
                                {
                                    return weapon * 2;
                                }

                                return roll > 6 ? weapon : 0;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: AttackTests.A_natural_20_doubles_the_damage\nPassed: AttackTests.The_roll_decides_the_damage(1, 0)\nPassed: AttackTests.The_roll_decides_the_damage(5, 0)\nPassed: AttackTests.The_roll_decides_the_damage(6, 8)\nPassed: AttackTests.The_roll_decides_the_damage(19, 8)\nPassed: AttackTests.Three_swings_in_four_hit",
                Hint = "Six hits, by the rule: 6 to 19 hit. Which comparison leaves 6 out?",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class AttackTests
                    {
                        [Test]
                        public void A_natural_20_doubles_the_damage()
                        {
                            Attack attack = new Attack(new LoadedDice(20));

                            Assert.That(attack.Swing(8), Is.EqualTo(16));
                        }

                        [TestCase(1, 0)]
                        [TestCase(5, 0)]
                        [TestCase(6, 8)]
                        [TestCase(19, 8)]
                        public void The_roll_decides_the_damage(int roll, int damage)
                        {
                            Attack attack = new Attack(new LoadedDice(roll));

                            Assert.That(attack.Swing(8), Is.EqualTo(damage));
                        }

                        [Test]
                        public void Three_swings_in_four_hit()
                        {
                            Attack attack = new Attack(new RandomDice(20, new System.Random(1)));
                            int swings = 10000;
                            int hits = 0;
                            for (int i = 0; i < swings; i++)
                            {
                                if (attack.Swing(8) > 0)
                                {
                                    hits++;
                                }
                            }

                            Assert.That((double)hits / swings, Is.EqualTo(0.75).Within(0.02));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public interface IDice
                        {
                            int Roll();
                        }

                        public class RandomDice : IDice
                        {
                            private readonly int _sides;
                            private readonly System.Random _random;

                            public RandomDice(int sides, System.Random random)
                            {
                                if (sides < 2)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(sides), "A die needs at least 2 sides.");
                                }

                                _sides = sides;
                                _random = random;
                            }

                            public int Roll() => _random.Next(1, _sides + 1);
                        }

                        public class LoadedDice : IDice
                        {
                            private readonly int[] _rolls;
                            private int _next;

                            public LoadedDice(params int[] rolls)
                            {
                                if (rolls.Length == 0)
                                {
                                    throw new ArgumentException("Loaded dice need at least one roll.", nameof(rolls));
                                }

                                _rolls = rolls;
                            }

                            public int Roll()
                            {
                                int roll = _rolls[_next];
                                _next = (_next + 1) % _rolls.Length;
                                return roll;
                            }
                        }

                        public class Attack
                        {
                            private readonly IDice _d20;

                            public Attack(IDice d20)
                            {
                                _d20 = d20;
                            }

                            public int Swing(int weapon)
                            {
                                int roll = _d20.Roll();
                                if (roll == 20)
                                {
                                    return weapon * 2;
                                }

                                return roll >= 6 ? weapon : 0;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which tool tests \"a natural 20 doubles the damage\"?",
                null,
                ["Loaded dice holding a 20, checked for exactly double", "A fixed seed and 10,000 swings", "A rate within a tolerance", "Unity's Random, started at 20"],
                0,
                "A decision about one roll needs that one roll. Loaded dice give it, every time."),
            new QuizQuestion(
                "Why give a rate test a fixed seed, if its tolerance already allows for chance?",
                null,
                ["So it can never fail by bad luck: a failure then always means the code changed", "So the rate comes out exactly right", "Because Within only works with seeds", "So the test runs faster"],
                0,
                "A tolerance makes failure unlikely; a seed makes the result the same every run, so the test is never flaky."),
            new QuizQuestion(
                "What's wrong with asserting that seed 4's first roll is 5?",
                null,
                ["It tests the generator's sequence, which shifts whenever a roll is added, not the rule", "Nothing", "Seeds can't be used in tests", "5 isn't a valid roll"],
                0,
                "Test what must hold for every roll, or a rate. Exact numbers from a seed break without anything being wrong."),
            new QuizQuestion(
                "10,000 rolls of a 0.75 chance wobble by about 0.004. Which tolerance fits?",
                null,
                ["0.02: a few times the wobble", "0.001: as tight as possible", "0.2: to be safe", "0: rates must be exact"],
                0,
                "Several times the wobble lets correct code pass from any seed, while a slip to 0.70 still fails."),
        ],
        RecapCards =
        [
            new RecapCard("6.2.10.c1", "What are the three ways to test random code?", "Loaded dice for decisions, a fixed seed for what holds on every roll, and a rate over many rolls within a tolerance."),
            new RecapCard("6.2.10.c2", "What is a tolerance in a test?", "How far a result may stray from the expected value and still pass, such as Within(0.02) around a 0.75 chance."),
            new RecapCard("6.2.10.c3", "Why not assert the exact numbers a seed gives?", "They change whenever a roll is added before them, or the formula changes, though the rule is fine."),
            new RecapCard("6.2.10.c4", "How do you choose a rate test's tolerance?", "A few times chance's wobble, about the square root of p × (1 - p) / n, and check two or three seeds pass."),
        ],
    };

    private static LessonContent ProjectTheDiceTower() => new()
    {
        LessonId = "6.2.11",
        Concept = """
            **What you'll build:** a dice tower for Emberfall. Type any dice notation, press Roll for one roll, or Spread to roll it a thousand times and see its distribution as a histogram. Every roll comes from one seed, shown at the top, so any result can be seen again; a typo gets a message, never a crash; and the rules are covered by tests. On your phone you build it a step at a time. At your PC you put the rules and tests in Emberfall.Rules and Emberfall.Tests, the screen in Emberfall.Game, build the Dice Tower scene, and commit.

            **A sample run:** the finished tower, as your phone prints it. The playtest types 2d6+3 and rolls twice, makes a typo, then spreads 2d6:

            ```text
            Dice tower. Seed 2026.
            [1] Dice:
            [2] Roll  [3] Spread
            Type dice, such as 2d6+3, then Roll or Spread.

            Dice tower. Seed 2026.
            [1] Dice: 2d6+3
            [2] Roll  [3] Spread
            Roll 1: 2d6+3 gives 6.

            Dice tower. Seed 2026.
            [1] Dice: 2d6+3
            [2] Roll  [3] Spread
            Roll 2: 2d6+3 gives 15.

            Dice tower. Seed 2026.
            [1] Dice: 2x6
            [2] Roll  [3] Spread
            '2x6' isn't dice notation: it needs a d, as in 2d6.

            Dice tower. Seed 2026.
            [1] Dice: 2d6
            [2] Roll  [3] Spread
            2d6, 1000 times: average 7.00, expected 7.00
              2     36 ####
              3     64 #######
              4     70 ########
              5    102 ###########
              6    135 ###############
              7    174 ####################
              8    131 ###############
              9    125 ##############
             10     79 #########
             11     57 ######
             12     27 ###
            ```

            **The plan:**

            1. DiceRoll, reading notation, with its tests: count, sides and modifier; bad notation refused; written back tidily; lowest and highest.
            2. Rolling, with tests of every roll and of the average.
            3. Distribution, with its tests: counting, refusing results out of range, bars scaled to a width.
            4. DiceTower, with its tests: one generator from a seed, numbered rolls, a message for bad notation that isn't counted as a roll, and spreads with a heading and a bar for every result.
            5. The tower as a program, printing what it says.
            6. The screen: a seed line, an input field, Roll and Spread buttons and the result, driven by a playtest.

            Each step starts from your code for the step before, with the comment `// Emberfall: the dice tower` at the top. Steps 1 to 4 are tests of rules with no Unity in them. From step 5 the file is a program, and on your phone a file runs either its tests or its program, so step 5 takes the tests out: keep a copy, because at the PC they go into Emberfall.Tests.
            """,
        UnderTheHood = """
            **Rules first, with their tests.** Everything the tower decides, what notation means, what a roll may be, how a spread is counted and drawn, is settled in steps 1 to 4, in plain C#, before there's a screen at all. Each step's tests use this unit's tools: exact checks where nothing is random, a fixed seed and many rolls for what must hold for every roll, a tolerance for the average.

            **Small pieces, then one that joins them.** DiceRoll knows notation; Distribution knows counting and drawing; DiceTower knows neither in detail. It parses, rolls from its one generator, and hands back lines of text. Each piece is tested on its own, so when the tower goes wrong, the tests say which piece.

            **One seed, written down.** The tower makes its generator once, from its seed, and the screen shows that seed. Two towers from the same seed, asked the same things in the same order, say the same things: step 4 tests exactly that, and it's how a player's strange roll can be seen again.

            **Then the humble screen.** Step 6's script only passes the typing and the clicks to the tower and shows what it says (lesson 5.11.7). There's nothing in it to test in Edit mode: you check it by watching it, which is what the playtest's printout is.

            **Run it every step.** Each step's report or printout shows everything so far. If a step breaks something earlier, you see it at once. At the PC, run every test before you commit, as lesson 5.11.8 said.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller pair: a coin and its tests",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class CoinTests
                {
                    [Test]
                    public void Both_faces_come_up()
                    {
                        System.Random random = new System.Random(1);
                        bool heads = false;
                        bool tails = false;

                        for (int i = 0; i < 100; i++)
                        {
                            if (Coin.Flip(random) == "heads")
                            {
                                heads = true;
                            }
                            else
                            {
                                tails = true;
                            }
                        }

                        Assert.That(heads && tails, Is.True);
                    }

                    [Test]
                    public void Heads_come_about_half_the_time()
                    {
                        System.Random random = new System.Random(1);
                        int heads = 0;

                        for (int i = 0; i < 10000; i++)
                        {
                            if (Coin.Flip(random) == "heads")
                            {
                                heads++;
                            }
                        }

                        Assert.That((double)heads / 10000, Is.EqualTo(0.5).Within(0.02));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Coin
                    {
                        public static string Flip(System.Random random) => random.Next(2) == 0 ? "heads" : "tails";
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: CoinTests.Both_faces_come_up
                Passed: CoinTests.Heads_come_about_half_the_time
                ```

                The project's first steps in miniature: a rule that rolls from the generator it's handed, and tests that check what must hold for every roll, both faces turning up, and a rate within a tolerance. Neither test knows which faces seed 1 gives.

                **Try this:** make Flip `random.Next(3) == 0 ? "heads" : "tails"`. The rate test fails: heads now come a third of the time.
                """),
            new WorkedExample(
                "A smaller screen: one button",
                """
                using System.Collections;
                using Emberfall.Rules;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                CoinScreen screen = canvas.gameObject.AddComponent<CoinScreen>();
                screen.ResultText = AddChild<TextMeshProUGUI>(canvas.transform, "Result");
                Button flip = AddButton(canvas.transform, "Flip");
                screen.FlipButton = flip;
                new GameObject("Playtest").AddComponent<Playtest>().Clicks = [flip, flip, flip];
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

                public class CoinScreen : MonoBehaviour
                {
                    public TextMeshProUGUI? ResultText;
                    public Button? FlipButton;

                    private readonly System.Random _random = new System.Random(7);
                    private int _flips;

                    void Start()
                    {
                        if (ResultText == null || FlipButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link the result text and the button.");
                            return;
                        }

                        ResultText.text = "Call it, then flip.";
                        FlipButton.onClick.AddListener(Flip);
                    }

                    private void Flip()
                    {
                        if (ResultText == null)
                        {
                            return;
                        }

                        _flips++;
                        ResultText.text = $"Flip {_flips}: {Coin.Flip(_random)}.";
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
                    public static class Coin
                    {
                        public static string Flip(System.Random random) => random.Next(2) == 0 ? "heads" : "tails";
                    }
                }
                """,
                """
                This prints:

                ```text
                Call it, then flip.
                [1] Flip

                Flip 1: heads.
                [1] Flip

                Flip 2: tails.
                [1] Flip

                Flip 3: tails.
                [1] Flip
                ```

                The project's last step in miniature. The set-up lines build the screen in code, as the Editor would. CoinScreen passes each click to the rule and shows what it says; the flip number makes every result a change on screen, so each click is printed. The playtest clicks once a frame, three times.

                In an engine program, Random alone means the engine's, so the generator is written `System.Random`, in the rule and in the script alike.

                **Try this:** start the screen's generator from 8. The flips change, and they're the same every run.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // Step 5: the tower as a program, with the tests taken out.
                """,
                "Why do the tests come out at step 5?",
                ["On your phone a file runs either its tests or its program, and from step 5 it's a program", "Because the tests stop passing", "Because programs can't use rules that have tests", "Because the screen replaces the tests"],
                0,
                "The tests aren't thrown away: at the PC they go into Emberfall.Tests, where they run beside the game."),
            new PredictQuestion(
                """
                DiceTower tower = new DiceTower(2026);
                Console.WriteLine(tower.Roll("2x6"));
                Console.WriteLine(tower.Roll("2d6+3"));
                """,
                "What does the second line start with?",
                ["Roll 1: the typo wasn't counted", "Roll 2: every call counts", "'2d6+3' isn't dice notation", "Nothing: the typo stopped the tower"],
                0,
                "Roll only counts a roll once the notation has been read. A typo gets its message, and the next good roll is the first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.2.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: notation, tested",
                Prompt = """
                    Start the project from an empty file, with `// Emberfall: the dice tower` at the top, then `using NUnit.Framework;` and `using Emberfall.Rules;`. In namespace Emberfall.Rules, write DiceRoll from lesson 6.2.4: a private constructor, Count, Sides and Modifier, Min and Max, Parse and ToString, with no Roll yet. Then the fixture `DiceRollTests`:

                    - `Parse_reads_the_count_sides_and_modifier(string notation, int count, int sides, int modifier)`, with the cases `("2d6+3", 2, 6, 3)`, `("d20", 1, 20, 0)` and `("3d4-1", 3, 4, -1)`.
                    - `Bad_notation_is_refused(string notation)`: a FormatException, for `"2x6"`, `"3d6+"` and `"0d6"`.
                    - `Notation_is_written_back_tidily`: `" 2D6 + 3 "` comes back as `2d6+3`.
                    - `The_lowest_and_highest_rolls_are_every_die_at_its_ends`: 2d6+3's Min is 5 and its Max 15.

                    ```text
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("2d6+3", 2, 6, 3)
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("d20", 1, 20, 0)
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("3d4-1", 3, 4, -1)
                    Passed: DiceRollTests.Bad_notation_is_refused("2x6")
                    Passed: DiceRollTests.Bad_notation_is_refused("3d6+")
                    Passed: DiceRollTests.Bad_notation_is_refused("0d6")
                    Passed: DiceRollTests.Notation_is_written_back_tidily
                    Passed: DiceRollTests.The_lowest_and_highest_rolls_are_every_die_at_its_ends
                    ```
                    """,
                ExpectedOutput = "Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"2d6+3\", 2, 6, 3)\nPassed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"d20\", 1, 20, 0)\nPassed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"3d4-1\", 3, 4, -1)\nPassed: DiceRollTests.Bad_notation_is_refused(\"2x6\")\nPassed: DiceRollTests.Bad_notation_is_refused(\"3d6+\")\nPassed: DiceRollTests.Bad_notation_is_refused(\"0d6\")\nPassed: DiceRollTests.Notation_is_written_back_tidily\nPassed: DiceRollTests.The_lowest_and_highest_rolls_are_every_die_at_its_ends",
                MustContain = ["// Emberfall: the dice tower", "namespace Emberfall.Rules", "public static DiceRoll Parse(string text)", "[TestCase(\"3d4-1\", 3, 4, -1)]", "Assert.Throws<FormatException>("],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "DiceRoll is lesson 6.2.4's, without Roll. Each [TestCase] row is one notation and what Parse must read from it.",
                Solution = """
                    // Emberfall: the dice tower
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DiceRollTests
                    {
                        [TestCase("2d6+3", 2, 6, 3)]
                        [TestCase("d20", 1, 20, 0)]
                        [TestCase("3d4-1", 3, 4, -1)]
                        public void Parse_reads_the_count_sides_and_modifier(string notation, int count, int sides, int modifier)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);

                            Assert.That(roll.Count, Is.EqualTo(count));
                            Assert.That(roll.Sides, Is.EqualTo(sides));
                            Assert.That(roll.Modifier, Is.EqualTo(modifier));
                        }

                        [TestCase("2x6")]
                        [TestCase("3d6+")]
                        [TestCase("0d6")]
                        public void Bad_notation_is_refused(string notation)
                        {
                            Assert.Throws<FormatException>(() => DiceRoll.Parse(notation));
                        }

                        [Test]
                        public void Notation_is_written_back_tidily()
                        {
                            Assert.That(DiceRoll.Parse(" 2D6 + 3 ").ToString(), Is.EqualTo("2d6+3"));
                        }

                        [Test]
                        public void The_lowest_and_highest_rolls_are_every_die_at_its_ends()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");

                            Assert.That(roll.Min, Is.EqualTo(5));
                            Assert.That(roll.Max, Is.EqualTo(15));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: rolling, tested",
                Prompt = """
                    Give DiceRoll `Average` and `Roll(System.Random random)`, as in lessons 6.2.4 and 6.2.6, and add two tests to DiceRollTests:

                    - `Rolls_reach_both_ends_and_never_pass_them(string notation)`, for `"2d6+3"`, `"d20"` and `"3d4-1"`: 10,000 rolls from `new System.Random(1)`, the lowest exactly Min and the highest exactly Max.
                    - `Rolls_average_near_the_expected_value`: 10,000 rolls of 2d6+3 from `new System.Random(1)` average within 0.1 of Average.

                    ```text
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("2d6+3", 2, 6, 3)
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("d20", 1, 20, 0)
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("3d4-1", 3, 4, -1)
                    Passed: DiceRollTests.Bad_notation_is_refused("2x6")
                    Passed: DiceRollTests.Bad_notation_is_refused("3d6+")
                    Passed: DiceRollTests.Bad_notation_is_refused("0d6")
                    Passed: DiceRollTests.Notation_is_written_back_tidily
                    Passed: DiceRollTests.The_lowest_and_highest_rolls_are_every_die_at_its_ends
                    Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("2d6+3")
                    Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("d20")
                    Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("3d4-1")
                    Passed: DiceRollTests.Rolls_average_near_the_expected_value
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the dice tower
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DiceRollTests
                    {
                        [TestCase("2d6+3", 2, 6, 3)]
                        [TestCase("d20", 1, 20, 0)]
                        [TestCase("3d4-1", 3, 4, -1)]
                        public void Parse_reads_the_count_sides_and_modifier(string notation, int count, int sides, int modifier)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);

                            Assert.That(roll.Count, Is.EqualTo(count));
                            Assert.That(roll.Sides, Is.EqualTo(sides));
                            Assert.That(roll.Modifier, Is.EqualTo(modifier));
                        }

                        [TestCase("2x6")]
                        [TestCase("3d6+")]
                        [TestCase("0d6")]
                        public void Bad_notation_is_refused(string notation)
                        {
                            Assert.Throws<FormatException>(() => DiceRoll.Parse(notation));
                        }

                        [Test]
                        public void Notation_is_written_back_tidily()
                        {
                            Assert.That(DiceRoll.Parse(" 2D6 + 3 ").ToString(), Is.EqualTo("2d6+3"));
                        }

                        [Test]
                        public void The_lowest_and_highest_rolls_are_every_die_at_its_ends()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");

                            Assert.That(roll.Min, Is.EqualTo(5));
                            Assert.That(roll.Max, Is.EqualTo(15));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"2d6+3\", 2, 6, 3)\nPassed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"d20\", 1, 20, 0)\nPassed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"3d4-1\", 3, 4, -1)\nPassed: DiceRollTests.Bad_notation_is_refused(\"2x6\")\nPassed: DiceRollTests.Bad_notation_is_refused(\"3d6+\")\nPassed: DiceRollTests.Bad_notation_is_refused(\"0d6\")\nPassed: DiceRollTests.Notation_is_written_back_tidily\nPassed: DiceRollTests.The_lowest_and_highest_rolls_are_every_die_at_its_ends\nPassed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them(\"2d6+3\")\nPassed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them(\"d20\")\nPassed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them(\"3d4-1\")\nPassed: DiceRollTests.Rolls_average_near_the_expected_value",
                MustContain = ["public int Roll(System.Random random)", "public double Average", "Rolls_reach_both_ends_and_never_pass_them", ".Within(0.1)"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Lesson 6.2.10's DiceRollTests has both tests. Track the lowest and highest with Math.Min and Math.Max, starting from int.MaxValue and int.MinValue.",
                Solution = """
                    // Emberfall: the dice tower
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DiceRollTests
                    {
                        [TestCase("2d6+3", 2, 6, 3)]
                        [TestCase("d20", 1, 20, 0)]
                        [TestCase("3d4-1", 3, 4, -1)]
                        public void Parse_reads_the_count_sides_and_modifier(string notation, int count, int sides, int modifier)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);

                            Assert.That(roll.Count, Is.EqualTo(count));
                            Assert.That(roll.Sides, Is.EqualTo(sides));
                            Assert.That(roll.Modifier, Is.EqualTo(modifier));
                        }

                        [TestCase("2x6")]
                        [TestCase("3d6+")]
                        [TestCase("0d6")]
                        public void Bad_notation_is_refused(string notation)
                        {
                            Assert.Throws<FormatException>(() => DiceRoll.Parse(notation));
                        }

                        [Test]
                        public void Notation_is_written_back_tidily()
                        {
                            Assert.That(DiceRoll.Parse(" 2D6 + 3 ").ToString(), Is.EqualTo("2d6+3"));
                        }

                        [Test]
                        public void The_lowest_and_highest_rolls_are_every_die_at_its_ends()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");

                            Assert.That(roll.Min, Is.EqualTo(5));
                            Assert.That(roll.Max, Is.EqualTo(15));
                        }

                        [TestCase("2d6+3")]
                        [TestCase("d20")]
                        [TestCase("3d4-1")]
                        public void Rolls_reach_both_ends_and_never_pass_them(string notation)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);
                            System.Random dice = new System.Random(1);
                            int lowest = int.MaxValue;
                            int highest = int.MinValue;

                            for (int i = 0; i < 10000; i++)
                            {
                                int result = roll.Roll(dice);
                                lowest = Math.Min(lowest, result);
                                highest = Math.Max(highest, result);
                            }

                            Assert.That(lowest, Is.EqualTo(roll.Min));
                            Assert.That(highest, Is.EqualTo(roll.Max));
                        }

                        [Test]
                        public void Rolls_average_near_the_expected_value()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");
                            System.Random dice = new System.Random(1);
                            int total = 0;

                            for (int i = 0; i < 10000; i++)
                            {
                                total += roll.Roll(dice);
                            }

                            Assert.That((double)total / 10000, Is.EqualTo(roll.Average).Within(0.1));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: Distribution, tested",
                Prompt = """
                    Add lesson 6.2.9's Distribution to the rules, and a fixture `DistributionTests` after DiceRollTests:

                    - `Add_counts_each_result`: on a distribution from 2 to 12, add 7, 7 and 2; 7's count is 2, 2's is 1, and the Total 3.
                    - `A_result_outside_the_range_is_refused`: adding 13 to it throws an ArgumentOutOfRangeException.
                    - `The_tallest_bar_fills_the_width`: on a distribution from 1 to 2, add 1 four times and 2 twice. `Bars(10)` gives `"  1      4 ##########"` first and `"  2      2 #####"` second.

                    ```text
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("2d6+3", 2, 6, 3)
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("d20", 1, 20, 0)
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("3d4-1", 3, 4, -1)
                    Passed: DiceRollTests.Bad_notation_is_refused("2x6")
                    Passed: DiceRollTests.Bad_notation_is_refused("3d6+")
                    Passed: DiceRollTests.Bad_notation_is_refused("0d6")
                    Passed: DiceRollTests.Notation_is_written_back_tidily
                    Passed: DiceRollTests.The_lowest_and_highest_rolls_are_every_die_at_its_ends
                    Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("2d6+3")
                    Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("d20")
                    Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("3d4-1")
                    Passed: DiceRollTests.Rolls_average_near_the_expected_value
                    Passed: DistributionTests.Add_counts_each_result
                    Passed: DistributionTests.A_result_outside_the_range_is_refused
                    Passed: DistributionTests.The_tallest_bar_fills_the_width
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the dice tower
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DiceRollTests
                    {
                        [TestCase("2d6+3", 2, 6, 3)]
                        [TestCase("d20", 1, 20, 0)]
                        [TestCase("3d4-1", 3, 4, -1)]
                        public void Parse_reads_the_count_sides_and_modifier(string notation, int count, int sides, int modifier)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);

                            Assert.That(roll.Count, Is.EqualTo(count));
                            Assert.That(roll.Sides, Is.EqualTo(sides));
                            Assert.That(roll.Modifier, Is.EqualTo(modifier));
                        }

                        [TestCase("2x6")]
                        [TestCase("3d6+")]
                        [TestCase("0d6")]
                        public void Bad_notation_is_refused(string notation)
                        {
                            Assert.Throws<FormatException>(() => DiceRoll.Parse(notation));
                        }

                        [Test]
                        public void Notation_is_written_back_tidily()
                        {
                            Assert.That(DiceRoll.Parse(" 2D6 + 3 ").ToString(), Is.EqualTo("2d6+3"));
                        }

                        [Test]
                        public void The_lowest_and_highest_rolls_are_every_die_at_its_ends()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");

                            Assert.That(roll.Min, Is.EqualTo(5));
                            Assert.That(roll.Max, Is.EqualTo(15));
                        }

                        [TestCase("2d6+3")]
                        [TestCase("d20")]
                        [TestCase("3d4-1")]
                        public void Rolls_reach_both_ends_and_never_pass_them(string notation)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);
                            System.Random dice = new System.Random(1);
                            int lowest = int.MaxValue;
                            int highest = int.MinValue;

                            for (int i = 0; i < 10000; i++)
                            {
                                int result = roll.Roll(dice);
                                lowest = Math.Min(lowest, result);
                                highest = Math.Max(highest, result);
                            }

                            Assert.That(lowest, Is.EqualTo(roll.Min));
                            Assert.That(highest, Is.EqualTo(roll.Max));
                        }

                        [Test]
                        public void Rolls_average_near_the_expected_value()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");
                            System.Random dice = new System.Random(1);
                            int total = 0;

                            for (int i = 0; i < 10000; i++)
                            {
                                total += roll.Roll(dice);
                            }

                            Assert.That((double)total / 10000, Is.EqualTo(roll.Average).Within(0.1));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"2d6+3\", 2, 6, 3)\nPassed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"d20\", 1, 20, 0)\nPassed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"3d4-1\", 3, 4, -1)\nPassed: DiceRollTests.Bad_notation_is_refused(\"2x6\")\nPassed: DiceRollTests.Bad_notation_is_refused(\"3d6+\")\nPassed: DiceRollTests.Bad_notation_is_refused(\"0d6\")\nPassed: DiceRollTests.Notation_is_written_back_tidily\nPassed: DiceRollTests.The_lowest_and_highest_rolls_are_every_die_at_its_ends\nPassed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them(\"2d6+3\")\nPassed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them(\"d20\")\nPassed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them(\"3d4-1\")\nPassed: DiceRollTests.Rolls_average_near_the_expected_value\nPassed: DistributionTests.Add_counts_each_result\nPassed: DistributionTests.A_result_outside_the_range_is_refused\nPassed: DistributionTests.The_tallest_bar_fills_the_width",
                MustContain = ["public class Distribution", "public List<string> Bars(int width)", "public class DistributionTests", "Assert.Throws<ArgumentOutOfRangeException>("],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Bars puts each line together as `{result,3} {count,6}` and the marks, so the test's strings have the padding exactly: two spaces before 1, six places for the count.",
                Solution = """
                    // Emberfall: the dice tower
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DiceRollTests
                    {
                        [TestCase("2d6+3", 2, 6, 3)]
                        [TestCase("d20", 1, 20, 0)]
                        [TestCase("3d4-1", 3, 4, -1)]
                        public void Parse_reads_the_count_sides_and_modifier(string notation, int count, int sides, int modifier)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);

                            Assert.That(roll.Count, Is.EqualTo(count));
                            Assert.That(roll.Sides, Is.EqualTo(sides));
                            Assert.That(roll.Modifier, Is.EqualTo(modifier));
                        }

                        [TestCase("2x6")]
                        [TestCase("3d6+")]
                        [TestCase("0d6")]
                        public void Bad_notation_is_refused(string notation)
                        {
                            Assert.Throws<FormatException>(() => DiceRoll.Parse(notation));
                        }

                        [Test]
                        public void Notation_is_written_back_tidily()
                        {
                            Assert.That(DiceRoll.Parse(" 2D6 + 3 ").ToString(), Is.EqualTo("2d6+3"));
                        }

                        [Test]
                        public void The_lowest_and_highest_rolls_are_every_die_at_its_ends()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");

                            Assert.That(roll.Min, Is.EqualTo(5));
                            Assert.That(roll.Max, Is.EqualTo(15));
                        }

                        [TestCase("2d6+3")]
                        [TestCase("d20")]
                        [TestCase("3d4-1")]
                        public void Rolls_reach_both_ends_and_never_pass_them(string notation)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);
                            System.Random dice = new System.Random(1);
                            int lowest = int.MaxValue;
                            int highest = int.MinValue;

                            for (int i = 0; i < 10000; i++)
                            {
                                int result = roll.Roll(dice);
                                lowest = Math.Min(lowest, result);
                                highest = Math.Max(highest, result);
                            }

                            Assert.That(lowest, Is.EqualTo(roll.Min));
                            Assert.That(highest, Is.EqualTo(roll.Max));
                        }

                        [Test]
                        public void Rolls_average_near_the_expected_value()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");
                            System.Random dice = new System.Random(1);
                            int total = 0;

                            for (int i = 0; i < 10000; i++)
                            {
                                total += roll.Roll(dice);
                            }

                            Assert.That((double)total / 10000, Is.EqualTo(roll.Average).Within(0.1));
                        }
                    }

                    public class DistributionTests
                    {
                        [Test]
                        public void Add_counts_each_result()
                        {
                            Distribution spread = new Distribution(2, 12);

                            spread.Add(7);
                            spread.Add(7);
                            spread.Add(2);

                            Assert.That(spread.CountOf(7), Is.EqualTo(2));
                            Assert.That(spread.CountOf(2), Is.EqualTo(1));
                            Assert.That(spread.Total, Is.EqualTo(3));
                        }

                        [Test]
                        public void A_result_outside_the_range_is_refused()
                        {
                            Distribution spread = new Distribution(2, 12);

                            Assert.Throws<ArgumentOutOfRangeException>(() => spread.Add(13));
                        }

                        [Test]
                        public void The_tallest_bar_fills_the_width()
                        {
                            Distribution spread = new Distribution(1, 2);
                            for (int i = 0; i < 4; i++)
                            {
                                spread.Add(1);
                            }

                            spread.Add(2);
                            spread.Add(2);

                            List<string> bars = spread.Bars(10);

                            Assert.That(bars[0], Is.EqualTo("  1      4 ##########"));
                            Assert.That(bars[1], Is.EqualTo("  2      2 #####"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }

                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.11.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the tower, tested",
                Prompt = """
                    Add `DiceTower` to the rules. Its constructor takes a seed, keeps it in a `Seed` property, and makes its one System.Random from it.

                    - `Roll(string notation)` parses the notation, counts the roll, and gives back a line such as `Roll 1: 2d6+3 gives 6.`. For bad notation it gives back the FormatException's message, and doesn't count it.
                    - `Spread(string notation, int times)` refuses fewer than 1 time with an ArgumentOutOfRangeException. It rolls the notation that many times into a Distribution from its Min to its Max, adding up the rolls as it goes, and gives back a heading such as `2d6, 1000 times: average 7.00, expected 7.00`, then the lines of `Bars(20)`. For bad notation it gives back a list holding only the message.

                    Then a fixture `DiceTowerTests`, each test making a tower from seed 7:

                    - `A_roll_is_numbered_and_named`: Roll("2d6+3") starts with `Roll 1: 2d6+3 gives `.
                    - `Bad_notation_gives_its_message_and_is_not_counted`: Roll("2x6") is the message, and the next Roll("d20") starts with `Roll 1: `.
                    - `The_same_seed_gives_the_same_rolls`: two towers from seed 7 give the same 20 lines for 3d6.
                    - `A_spread_has_a_heading_and_a_line_for_each_result`: Spread("2d6", 1000) has 12 lines, the first starting `2d6, 1000 times: average `.

                    ```text
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("2d6+3", 2, 6, 3)
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("d20", 1, 20, 0)
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("3d4-1", 3, 4, -1)
                    Passed: DiceRollTests.Bad_notation_is_refused("2x6")
                    Passed: DiceRollTests.Bad_notation_is_refused("3d6+")
                    Passed: DiceRollTests.Bad_notation_is_refused("0d6")
                    Passed: DiceRollTests.Notation_is_written_back_tidily
                    Passed: DiceRollTests.The_lowest_and_highest_rolls_are_every_die_at_its_ends
                    Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("2d6+3")
                    Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("d20")
                    Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("3d4-1")
                    Passed: DiceRollTests.Rolls_average_near_the_expected_value
                    Passed: DistributionTests.Add_counts_each_result
                    Passed: DistributionTests.A_result_outside_the_range_is_refused
                    Passed: DistributionTests.The_tallest_bar_fills_the_width
                    Passed: DiceTowerTests.A_roll_is_numbered_and_named
                    Passed: DiceTowerTests.Bad_notation_gives_its_message_and_is_not_counted
                    Passed: DiceTowerTests.The_same_seed_gives_the_same_rolls
                    Passed: DiceTowerTests.A_spread_has_a_heading_and_a_line_for_each_result
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the dice tower
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DiceRollTests
                    {
                        [TestCase("2d6+3", 2, 6, 3)]
                        [TestCase("d20", 1, 20, 0)]
                        [TestCase("3d4-1", 3, 4, -1)]
                        public void Parse_reads_the_count_sides_and_modifier(string notation, int count, int sides, int modifier)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);

                            Assert.That(roll.Count, Is.EqualTo(count));
                            Assert.That(roll.Sides, Is.EqualTo(sides));
                            Assert.That(roll.Modifier, Is.EqualTo(modifier));
                        }

                        [TestCase("2x6")]
                        [TestCase("3d6+")]
                        [TestCase("0d6")]
                        public void Bad_notation_is_refused(string notation)
                        {
                            Assert.Throws<FormatException>(() => DiceRoll.Parse(notation));
                        }

                        [Test]
                        public void Notation_is_written_back_tidily()
                        {
                            Assert.That(DiceRoll.Parse(" 2D6 + 3 ").ToString(), Is.EqualTo("2d6+3"));
                        }

                        [Test]
                        public void The_lowest_and_highest_rolls_are_every_die_at_its_ends()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");

                            Assert.That(roll.Min, Is.EqualTo(5));
                            Assert.That(roll.Max, Is.EqualTo(15));
                        }

                        [TestCase("2d6+3")]
                        [TestCase("d20")]
                        [TestCase("3d4-1")]
                        public void Rolls_reach_both_ends_and_never_pass_them(string notation)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);
                            System.Random dice = new System.Random(1);
                            int lowest = int.MaxValue;
                            int highest = int.MinValue;

                            for (int i = 0; i < 10000; i++)
                            {
                                int result = roll.Roll(dice);
                                lowest = Math.Min(lowest, result);
                                highest = Math.Max(highest, result);
                            }

                            Assert.That(lowest, Is.EqualTo(roll.Min));
                            Assert.That(highest, Is.EqualTo(roll.Max));
                        }

                        [Test]
                        public void Rolls_average_near_the_expected_value()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");
                            System.Random dice = new System.Random(1);
                            int total = 0;

                            for (int i = 0; i < 10000; i++)
                            {
                                total += roll.Roll(dice);
                            }

                            Assert.That((double)total / 10000, Is.EqualTo(roll.Average).Within(0.1));
                        }
                    }

                    public class DistributionTests
                    {
                        [Test]
                        public void Add_counts_each_result()
                        {
                            Distribution spread = new Distribution(2, 12);

                            spread.Add(7);
                            spread.Add(7);
                            spread.Add(2);

                            Assert.That(spread.CountOf(7), Is.EqualTo(2));
                            Assert.That(spread.CountOf(2), Is.EqualTo(1));
                            Assert.That(spread.Total, Is.EqualTo(3));
                        }

                        [Test]
                        public void A_result_outside_the_range_is_refused()
                        {
                            Distribution spread = new Distribution(2, 12);

                            Assert.Throws<ArgumentOutOfRangeException>(() => spread.Add(13));
                        }

                        [Test]
                        public void The_tallest_bar_fills_the_width()
                        {
                            Distribution spread = new Distribution(1, 2);
                            for (int i = 0; i < 4; i++)
                            {
                                spread.Add(1);
                            }

                            spread.Add(2);
                            spread.Add(2);

                            List<string> bars = spread.Bars(10);

                            Assert.That(bars[0], Is.EqualTo("  1      4 ##########"));
                            Assert.That(bars[1], Is.EqualTo("  2      2 #####"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }

                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"2d6+3\", 2, 6, 3)\nPassed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"d20\", 1, 20, 0)\nPassed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"3d4-1\", 3, 4, -1)\nPassed: DiceRollTests.Bad_notation_is_refused(\"2x6\")\nPassed: DiceRollTests.Bad_notation_is_refused(\"3d6+\")\nPassed: DiceRollTests.Bad_notation_is_refused(\"0d6\")\nPassed: DiceRollTests.Notation_is_written_back_tidily\nPassed: DiceRollTests.The_lowest_and_highest_rolls_are_every_die_at_its_ends\nPassed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them(\"2d6+3\")\nPassed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them(\"d20\")\nPassed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them(\"3d4-1\")\nPassed: DiceRollTests.Rolls_average_near_the_expected_value\nPassed: DistributionTests.Add_counts_each_result\nPassed: DistributionTests.A_result_outside_the_range_is_refused\nPassed: DistributionTests.The_tallest_bar_fills_the_width\nPassed: DiceTowerTests.A_roll_is_numbered_and_named\nPassed: DiceTowerTests.Bad_notation_gives_its_message_and_is_not_counted\nPassed: DiceTowerTests.The_same_seed_gives_the_same_rolls\nPassed: DiceTowerTests.A_spread_has_a_heading_and_a_line_for_each_result",
                MustContain = ["public class DiceTower", "public class DiceTowerTests", "catch (FormatException ex)", "new System.Random(seed)", "spread.Bars(20)"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "In Roll, count the roll only after Parse has succeeded, inside the try. Spread's heading divides the total as a double, and AddRange adds the bars after it.",
                Solution = """
                    // Emberfall: the dice tower
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DiceRollTests
                    {
                        [TestCase("2d6+3", 2, 6, 3)]
                        [TestCase("d20", 1, 20, 0)]
                        [TestCase("3d4-1", 3, 4, -1)]
                        public void Parse_reads_the_count_sides_and_modifier(string notation, int count, int sides, int modifier)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);

                            Assert.That(roll.Count, Is.EqualTo(count));
                            Assert.That(roll.Sides, Is.EqualTo(sides));
                            Assert.That(roll.Modifier, Is.EqualTo(modifier));
                        }

                        [TestCase("2x6")]
                        [TestCase("3d6+")]
                        [TestCase("0d6")]
                        public void Bad_notation_is_refused(string notation)
                        {
                            Assert.Throws<FormatException>(() => DiceRoll.Parse(notation));
                        }

                        [Test]
                        public void Notation_is_written_back_tidily()
                        {
                            Assert.That(DiceRoll.Parse(" 2D6 + 3 ").ToString(), Is.EqualTo("2d6+3"));
                        }

                        [Test]
                        public void The_lowest_and_highest_rolls_are_every_die_at_its_ends()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");

                            Assert.That(roll.Min, Is.EqualTo(5));
                            Assert.That(roll.Max, Is.EqualTo(15));
                        }

                        [TestCase("2d6+3")]
                        [TestCase("d20")]
                        [TestCase("3d4-1")]
                        public void Rolls_reach_both_ends_and_never_pass_them(string notation)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);
                            System.Random dice = new System.Random(1);
                            int lowest = int.MaxValue;
                            int highest = int.MinValue;

                            for (int i = 0; i < 10000; i++)
                            {
                                int result = roll.Roll(dice);
                                lowest = Math.Min(lowest, result);
                                highest = Math.Max(highest, result);
                            }

                            Assert.That(lowest, Is.EqualTo(roll.Min));
                            Assert.That(highest, Is.EqualTo(roll.Max));
                        }

                        [Test]
                        public void Rolls_average_near_the_expected_value()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");
                            System.Random dice = new System.Random(1);
                            int total = 0;

                            for (int i = 0; i < 10000; i++)
                            {
                                total += roll.Roll(dice);
                            }

                            Assert.That((double)total / 10000, Is.EqualTo(roll.Average).Within(0.1));
                        }
                    }

                    public class DistributionTests
                    {
                        [Test]
                        public void Add_counts_each_result()
                        {
                            Distribution spread = new Distribution(2, 12);

                            spread.Add(7);
                            spread.Add(7);
                            spread.Add(2);

                            Assert.That(spread.CountOf(7), Is.EqualTo(2));
                            Assert.That(spread.CountOf(2), Is.EqualTo(1));
                            Assert.That(spread.Total, Is.EqualTo(3));
                        }

                        [Test]
                        public void A_result_outside_the_range_is_refused()
                        {
                            Distribution spread = new Distribution(2, 12);

                            Assert.Throws<ArgumentOutOfRangeException>(() => spread.Add(13));
                        }

                        [Test]
                        public void The_tallest_bar_fills_the_width()
                        {
                            Distribution spread = new Distribution(1, 2);
                            for (int i = 0; i < 4; i++)
                            {
                                spread.Add(1);
                            }

                            spread.Add(2);
                            spread.Add(2);

                            List<string> bars = spread.Bars(10);

                            Assert.That(bars[0], Is.EqualTo("  1      4 ##########"));
                            Assert.That(bars[1], Is.EqualTo("  2      2 #####"));
                        }
                    }

                    public class DiceTowerTests
                    {
                        [Test]
                        public void A_roll_is_numbered_and_named()
                        {
                            DiceTower tower = new DiceTower(7);

                            string line = tower.Roll("2d6+3");

                            Assert.That(line.StartsWith("Roll 1: 2d6+3 gives "), Is.True);
                        }

                        [Test]
                        public void Bad_notation_gives_its_message_and_is_not_counted()
                        {
                            DiceTower tower = new DiceTower(7);

                            Assert.That(tower.Roll("2x6"), Is.EqualTo("'2x6' isn't dice notation: it needs a d, as in 2d6."));
                            Assert.That(tower.Roll("d20").StartsWith("Roll 1: "), Is.True);
                        }

                        [Test]
                        public void The_same_seed_gives_the_same_rolls()
                        {
                            DiceTower first = new DiceTower(7);
                            DiceTower second = new DiceTower(7);

                            for (int i = 0; i < 20; i++)
                            {
                                Assert.That(second.Roll("3d6"), Is.EqualTo(first.Roll("3d6")));
                            }
                        }

                        [Test]
                        public void A_spread_has_a_heading_and_a_line_for_each_result()
                        {
                            DiceTower tower = new DiceTower(7);

                            List<string> lines = tower.Spread("2d6", 1000);

                            Assert.That(lines.Count, Is.EqualTo(12));
                            Assert.That(lines[0].StartsWith("2d6, 1000 times: average "), Is.True);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }

                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }

                        public class DiceTower
                        {
                            private readonly System.Random _random;
                            private int _rolls;

                            public DiceTower(int seed)
                            {
                                Seed = seed;
                                _random = new System.Random(seed);
                            }

                            public int Seed { get; }

                            public string Roll(string notation)
                            {
                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    _rolls++;
                                    return $"Roll {_rolls}: {roll} gives {roll.Roll(_random)}.";
                                }
                                catch (FormatException ex)
                                {
                                    return ex.Message;
                                }
                            }

                            public List<string> Spread(string notation, int times)
                            {
                                if (times < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(times), "Roll at least once.");
                                }

                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    Distribution spread = new Distribution(roll.Min, roll.Max);
                                    int total = 0;
                                    for (int i = 0; i < times; i++)
                                    {
                                        int result = roll.Roll(_random);
                                        spread.Add(result);
                                        total += result;
                                    }

                                    List<string> lines = new List<string> { $"{roll}, {times} times: average {(double)total / times:F2}, expected {roll.Average:F2}" };
                                    lines.AddRange(spread.Bars(20));
                                    return lines;
                                }
                                catch (FormatException ex)
                                {
                                    return new List<string> { ex.Message };
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the tower as a program",
                Prompt = """
                    Take the three test fixtures out, and `using NUnit.Framework;` with them, keeping a copy for the PC. Make the file a program: a tower from seed 2026 prints its seed, rolls 2d6+3 twice, tries 2x6, then prints the lines of a spread of 2d6, 1,000 times:

                    ```text
                    Dice tower. Seed 2026.
                    Roll 1: 2d6+3 gives 6.
                    Roll 2: 2d6+3 gives 15.
                    '2x6' isn't dice notation: it needs a d, as in 2d6.
                    2d6, 1000 times: average 7.00, expected 7.00
                      2     36 ####
                      3     64 #######
                      4     70 ########
                      5    102 ###########
                      6    135 ###############
                      7    174 ####################
                      8    131 ###############
                      9    125 ##############
                     10     79 #########
                     11     57 ######
                     12     27 ###
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the dice tower
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DiceRollTests
                    {
                        [TestCase("2d6+3", 2, 6, 3)]
                        [TestCase("d20", 1, 20, 0)]
                        [TestCase("3d4-1", 3, 4, -1)]
                        public void Parse_reads_the_count_sides_and_modifier(string notation, int count, int sides, int modifier)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);

                            Assert.That(roll.Count, Is.EqualTo(count));
                            Assert.That(roll.Sides, Is.EqualTo(sides));
                            Assert.That(roll.Modifier, Is.EqualTo(modifier));
                        }

                        [TestCase("2x6")]
                        [TestCase("3d6+")]
                        [TestCase("0d6")]
                        public void Bad_notation_is_refused(string notation)
                        {
                            Assert.Throws<FormatException>(() => DiceRoll.Parse(notation));
                        }

                        [Test]
                        public void Notation_is_written_back_tidily()
                        {
                            Assert.That(DiceRoll.Parse(" 2D6 + 3 ").ToString(), Is.EqualTo("2d6+3"));
                        }

                        [Test]
                        public void The_lowest_and_highest_rolls_are_every_die_at_its_ends()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");

                            Assert.That(roll.Min, Is.EqualTo(5));
                            Assert.That(roll.Max, Is.EqualTo(15));
                        }

                        [TestCase("2d6+3")]
                        [TestCase("d20")]
                        [TestCase("3d4-1")]
                        public void Rolls_reach_both_ends_and_never_pass_them(string notation)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);
                            System.Random dice = new System.Random(1);
                            int lowest = int.MaxValue;
                            int highest = int.MinValue;

                            for (int i = 0; i < 10000; i++)
                            {
                                int result = roll.Roll(dice);
                                lowest = Math.Min(lowest, result);
                                highest = Math.Max(highest, result);
                            }

                            Assert.That(lowest, Is.EqualTo(roll.Min));
                            Assert.That(highest, Is.EqualTo(roll.Max));
                        }

                        [Test]
                        public void Rolls_average_near_the_expected_value()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");
                            System.Random dice = new System.Random(1);
                            int total = 0;

                            for (int i = 0; i < 10000; i++)
                            {
                                total += roll.Roll(dice);
                            }

                            Assert.That((double)total / 10000, Is.EqualTo(roll.Average).Within(0.1));
                        }
                    }

                    public class DistributionTests
                    {
                        [Test]
                        public void Add_counts_each_result()
                        {
                            Distribution spread = new Distribution(2, 12);

                            spread.Add(7);
                            spread.Add(7);
                            spread.Add(2);

                            Assert.That(spread.CountOf(7), Is.EqualTo(2));
                            Assert.That(spread.CountOf(2), Is.EqualTo(1));
                            Assert.That(spread.Total, Is.EqualTo(3));
                        }

                        [Test]
                        public void A_result_outside_the_range_is_refused()
                        {
                            Distribution spread = new Distribution(2, 12);

                            Assert.Throws<ArgumentOutOfRangeException>(() => spread.Add(13));
                        }

                        [Test]
                        public void The_tallest_bar_fills_the_width()
                        {
                            Distribution spread = new Distribution(1, 2);
                            for (int i = 0; i < 4; i++)
                            {
                                spread.Add(1);
                            }

                            spread.Add(2);
                            spread.Add(2);

                            List<string> bars = spread.Bars(10);

                            Assert.That(bars[0], Is.EqualTo("  1      4 ##########"));
                            Assert.That(bars[1], Is.EqualTo("  2      2 #####"));
                        }
                    }

                    public class DiceTowerTests
                    {
                        [Test]
                        public void A_roll_is_numbered_and_named()
                        {
                            DiceTower tower = new DiceTower(7);

                            string line = tower.Roll("2d6+3");

                            Assert.That(line.StartsWith("Roll 1: 2d6+3 gives "), Is.True);
                        }

                        [Test]
                        public void Bad_notation_gives_its_message_and_is_not_counted()
                        {
                            DiceTower tower = new DiceTower(7);

                            Assert.That(tower.Roll("2x6"), Is.EqualTo("'2x6' isn't dice notation: it needs a d, as in 2d6."));
                            Assert.That(tower.Roll("d20").StartsWith("Roll 1: "), Is.True);
                        }

                        [Test]
                        public void The_same_seed_gives_the_same_rolls()
                        {
                            DiceTower first = new DiceTower(7);
                            DiceTower second = new DiceTower(7);

                            for (int i = 0; i < 20; i++)
                            {
                                Assert.That(second.Roll("3d6"), Is.EqualTo(first.Roll("3d6")));
                            }
                        }

                        [Test]
                        public void A_spread_has_a_heading_and_a_line_for_each_result()
                        {
                            DiceTower tower = new DiceTower(7);

                            List<string> lines = tower.Spread("2d6", 1000);

                            Assert.That(lines.Count, Is.EqualTo(12));
                            Assert.That(lines[0].StartsWith("2d6, 1000 times: average "), Is.True);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }

                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }

                        public class DiceTower
                        {
                            private readonly System.Random _random;
                            private int _rolls;

                            public DiceTower(int seed)
                            {
                                Seed = seed;
                                _random = new System.Random(seed);
                            }

                            public int Seed { get; }

                            public string Roll(string notation)
                            {
                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    _rolls++;
                                    return $"Roll {_rolls}: {roll} gives {roll.Roll(_random)}.";
                                }
                                catch (FormatException ex)
                                {
                                    return ex.Message;
                                }
                            }

                            public List<string> Spread(string notation, int times)
                            {
                                if (times < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(times), "Roll at least once.");
                                }

                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    Distribution spread = new Distribution(roll.Min, roll.Max);
                                    int total = 0;
                                    for (int i = 0; i < times; i++)
                                    {
                                        int result = roll.Roll(_random);
                                        spread.Add(result);
                                        total += result;
                                    }

                                    List<string> lines = new List<string> { $"{roll}, {times} times: average {(double)total / times:F2}, expected {roll.Average:F2}" };
                                    lines.AddRange(spread.Bars(20));
                                    return lines;
                                }
                                catch (FormatException ex)
                                {
                                    return new List<string> { ex.Message };
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Dice tower. Seed 2026.\nRoll 1: 2d6+3 gives 6.\nRoll 2: 2d6+3 gives 15.\n'2x6' isn't dice notation: it needs a d, as in 2d6.\n2d6, 1000 times: average 7.00, expected 7.00\n  2     36 ####\n  3     64 #######\n  4     70 ########\n  5    102 ###########\n  6    135 ###############\n  7    174 ####################\n  8    131 ###############\n  9    125 ##############\n 10     79 #########\n 11     57 ######\n 12     27 ###",
                MustContain = ["new DiceTower(2026)", "tower.Roll(\"2x6\")", "tower.Spread(\"2d6\", 1000)"],
                MustNotContain = ["[Test", "using NUnit.Framework;", "Sharpen.Engine"],
                Hint = "Five statements before the namespace: make the tower, print its seed, and print what each call gives back; a foreach prints the spread's lines.",
                Solution = """
                    // Emberfall: the dice tower
                    using Emberfall.Rules;

                    DiceTower tower = new DiceTower(2026);
                    Console.WriteLine($"Dice tower. Seed {tower.Seed}.");
                    Console.WriteLine(tower.Roll("2d6+3"));
                    Console.WriteLine(tower.Roll("2d6+3"));
                    Console.WriteLine(tower.Roll("2x6"));
                    foreach (string line in tower.Spread("2d6", 1000))
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }

                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }

                        public class DiceTower
                        {
                            private readonly System.Random _random;
                            private int _rolls;

                            public DiceTower(int seed)
                            {
                                Seed = seed;
                                _random = new System.Random(seed);
                            }

                            public int Seed { get; }

                            public string Roll(string notation)
                            {
                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    _rolls++;
                                    return $"Roll {_rolls}: {roll} gives {roll.Roll(_random)}.";
                                }
                                catch (FormatException ex)
                                {
                                    return ex.Message;
                                }
                            }

                            public List<string> Spread(string notation, int times)
                            {
                                if (times < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(times), "Roll at least once.");
                                }

                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    Distribution spread = new Distribution(roll.Min, roll.Max);
                                    int total = 0;
                                    for (int i = 0; i < times; i++)
                                    {
                                        int result = roll.Roll(_random);
                                        spread.Add(result);
                                        total += result;
                                    }

                                    List<string> lines = new List<string> { $"{roll}, {times} times: average {(double)total / times:F2}, expected {roll.Average:F2}" };
                                    lines.AddRange(spread.Bars(20));
                                    return lines;
                                }
                                catch (FormatException ex)
                                {
                                    return new List<string> { ex.Message };
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.2.11.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Step 6: the screen",
                Prompt = """
                    Make the tower a screen in Sharpen Engine, with `using System.Collections;`, `using Sharpen.Engine;`, `using Sharpen.Engine.UI;` and `using TMPro;`. The set-up lines build a Canvas holding, in this order: a TextMeshProUGUI called Seed; a TMP_InputField called Notation, with a placeholder saying `Dice`; a HorizontalLayoutGroup called Choices with the buttons Roll and Spread; and a TextMeshProUGUI called Result.

                    A script `DiceTowerScreen` on the canvas, with a public int `Seed` of 2026 and public fields for the five parts, makes its tower in Start, after checking every link, and shows the seed line and `Type dice, such as 2d6+3, then Roll or Spread.`. Roll shows what the tower's Roll gives for the field's text; Spread shows the lines of its Spread, 1,000 times, joined with `"\n"`.

                    A `Playtest` script, linked to the field and both buttons, waits a frame before each step: types 2d6+3 and clicks Roll; clicks Roll again; types 2x6 and clicks Roll; types 2d6 and clicks Spread. The canvas prints the sample run at the top of this lesson.
                    """,
                StarterCode = """
                    // Emberfall: the dice tower
                    using Emberfall.Rules;

                    DiceTower tower = new DiceTower(2026);
                    Console.WriteLine($"Dice tower. Seed {tower.Seed}.");
                    Console.WriteLine(tower.Roll("2d6+3"));
                    Console.WriteLine(tower.Roll("2d6+3"));
                    Console.WriteLine(tower.Roll("2x6"));
                    foreach (string line in tower.Spread("2d6", 1000))
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }

                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }

                        public class DiceTower
                        {
                            private readonly System.Random _random;
                            private int _rolls;

                            public DiceTower(int seed)
                            {
                                Seed = seed;
                                _random = new System.Random(seed);
                            }

                            public int Seed { get; }

                            public string Roll(string notation)
                            {
                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    _rolls++;
                                    return $"Roll {_rolls}: {roll} gives {roll.Roll(_random)}.";
                                }
                                catch (FormatException ex)
                                {
                                    return ex.Message;
                                }
                            }

                            public List<string> Spread(string notation, int times)
                            {
                                if (times < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(times), "Roll at least once.");
                                }

                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    Distribution spread = new Distribution(roll.Min, roll.Max);
                                    int total = 0;
                                    for (int i = 0; i < times; i++)
                                    {
                                        int result = roll.Roll(_random);
                                        spread.Add(result);
                                        total += result;
                                    }

                                    List<string> lines = new List<string> { $"{roll}, {times} times: average {(double)total / times:F2}, expected {roll.Average:F2}" };
                                    lines.AddRange(spread.Bars(20));
                                    return lines;
                                }
                                catch (FormatException ex)
                                {
                                    return new List<string> { ex.Message };
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Dice tower. Seed 2026.\n[1] Dice:\n[2] Roll  [3] Spread\nType dice, such as 2d6+3, then Roll or Spread.\n\nDice tower. Seed 2026.\n[1] Dice: 2d6+3\n[2] Roll  [3] Spread\nRoll 1: 2d6+3 gives 6.\n\nDice tower. Seed 2026.\n[1] Dice: 2d6+3\n[2] Roll  [3] Spread\nRoll 2: 2d6+3 gives 15.\n\nDice tower. Seed 2026.\n[1] Dice: 2x6\n[2] Roll  [3] Spread\n'2x6' isn't dice notation: it needs a d, as in 2d6.\n\nDice tower. Seed 2026.\n[1] Dice: 2d6\n[2] Roll  [3] Spread\n2d6, 1000 times: average 7.00, expected 7.00\n  2     36 ####\n  3     64 #######\n  4     70 ########\n  5    102 ###########\n  6    135 ###############\n  7    174 ####################\n  8    131 ###############\n  9    125 ##############\n 10     79 #########\n 11     57 ######\n 12     27 ###",
                MustContain = ["using Sharpen.Engine;", "public class DiceTowerScreen : MonoBehaviour", "TMP_InputField", "onClick.AddListener(Roll)", "onClick.AddListener(Spread)", "string.Join(\"\\n\","],
                MustNotContain = ["Console.WriteLine"],
                Hint = "Copy the set-up and the AddChild and AddButton helpers from unit 6.1's screens. The screen keeps its tower in a field, null until Start makes it, and checks it before using it.",
                Solution = """
                    // Emberfall: the dice tower
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DiceTowerScreen screen = canvas.gameObject.AddComponent<DiceTowerScreen>();
                    screen.SeedText = AddChild<TextMeshProUGUI>(canvas.transform, "Seed");
                    TMP_InputField notation = AddChild<TMP_InputField>(canvas.transform, "Notation");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(notation.transform, "Placeholder");
                    placeholder.text = "Dice";
                    notation.placeholder = placeholder;
                    screen.NotationField = notation;
                    Transform choices = AddChild<HorizontalLayoutGroup>(canvas.transform, "Choices").transform;
                    screen.RollButton = AddButton(choices, "Roll");
                    screen.SpreadButton = AddButton(choices, "Spread");
                    screen.ResultText = AddChild<TextMeshProUGUI>(canvas.transform, "Result");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Field = notation;
                    playtest.RollButton = screen.RollButton;
                    playtest.SpreadButton = screen.SpreadButton;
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

                    public class DiceTowerScreen : MonoBehaviour
                    {
                        public int Seed = 2026;
                        public TextMeshProUGUI? SeedText;
                        public TMP_InputField? NotationField;
                        public Button? RollButton;
                        public Button? SpreadButton;
                        public TextMeshProUGUI? ResultText;

                        private DiceTower? _tower;

                        void Start()
                        {
                            if (SeedText == null || NotationField == null || RollButton == null || SpreadButton == null || ResultText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the seed text, the notation field, both buttons and the result text.");
                                return;
                            }

                            _tower = new DiceTower(Seed);
                            SeedText.text = $"Dice tower. Seed {_tower.Seed}.";
                            ResultText.text = "Type dice, such as 2d6+3, then Roll or Spread.";
                            RollButton.onClick.AddListener(Roll);
                            SpreadButton.onClick.AddListener(Spread);
                        }

                        private void Roll()
                        {
                            if (_tower == null || NotationField == null || ResultText == null)
                            {
                                return;
                            }

                            ResultText.text = _tower.Roll(NotationField.text);
                        }

                        private void Spread()
                        {
                            if (_tower == null || NotationField == null || ResultText == null)
                            {
                                return;
                            }

                            ResultText.text = string.Join("\n", _tower.Spread(NotationField.text, 1000));
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TMP_InputField? Field;
                        public Button? RollButton;
                        public Button? SpreadButton;

                        IEnumerator Start()
                        {
                            if (Field == null || RollButton == null || SpreadButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the field and both buttons.");
                                yield break;
                            }

                            yield return null;
                            Field.text = "2d6+3";
                            RollButton.onClick.Invoke();
                            yield return null;
                            RollButton.onClick.Invoke();
                            yield return null;
                            Field.text = "2x6";
                            RollButton.onClick.Invoke();
                            yield return null;
                            Field.text = "2d6";
                            SpreadButton.onClick.Invoke();
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }

                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }

                        public class DiceTower
                        {
                            private readonly System.Random _random;
                            private int _rolls;

                            public DiceTower(int seed)
                            {
                                Seed = seed;
                                _random = new System.Random(seed);
                            }

                            public int Seed { get; }

                            public string Roll(string notation)
                            {
                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    _rolls++;
                                    return $"Roll {_rolls}: {roll} gives {roll.Roll(_random)}.";
                                }
                                catch (FormatException ex)
                                {
                                    return ex.Message;
                                }
                            }

                            public List<string> Spread(string notation, int times)
                            {
                                if (times < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(times), "Roll at least once.");
                                }

                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    Distribution spread = new Distribution(roll.Min, roll.Max);
                                    int total = 0;
                                    for (int i = 0; i < times; i++)
                                    {
                                        int result = roll.Roll(_random);
                                        spread.Add(result);
                                        total += result;
                                    }

                                    List<string> lines = new List<string> { $"{roll}, {times} times: average {(double)total / times:F2}, expected {roll.Average:F2}" };
                                    lines.AddRange(spread.Bars(20));
                                    return lines;
                                }
                                catch (FormatException ex)
                                {
                                    return new List<string> { ex.Message };
                                }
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
                Id = "6.2.11.pc1",
                Title = "The tower's rules and tests",
                Steps = """
                    1. Open Emberfall from Unity Hub, and the Test Runner with Window > General > Test Runner.
                    2. Click Assets/Scripts/Rules. Make a MonoBehaviour Script called DiceRoll and replace everything in it with the first file below; then Distribution, with the second; then DiceTower, with the third.
                    3. Click Assets/Scripts/Tests. Choose Assets > Create > Testing > C# Test Script, name it DiceRollTests, and replace everything in it with the fourth file; then DistributionTests, with the fifth, and DiceTowerTests, with the sixth. They're your step 4's tests, as Unity has them: the usings Unity needs.
                    4. Save all six, switch to Unity, and click Run All in the EditMode tab.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }
                    }
                    ```

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }
                    }
                    ```

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class DiceTower
                        {
                            private readonly System.Random _random;
                            private int _rolls;

                            public DiceTower(int seed)
                            {
                                Seed = seed;
                                _random = new System.Random(seed);
                            }

                            public int Seed { get; }

                            public string Roll(string notation)
                            {
                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    _rolls++;
                                    return $"Roll {_rolls}: {roll} gives {roll.Roll(_random)}.";
                                }
                                catch (FormatException ex)
                                {
                                    return ex.Message;
                                }
                            }

                            public List<string> Spread(string notation, int times)
                            {
                                if (times < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(times), "Roll at least once.");
                                }

                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    Distribution spread = new Distribution(roll.Min, roll.Max);
                                    int total = 0;
                                    for (int i = 0; i < times; i++)
                                    {
                                        int result = roll.Roll(_random);
                                        spread.Add(result);
                                        total += result;
                                    }

                                    List<string> lines = new List<string> { $"{roll}, {times} times: average {(double)total / times:F2}, expected {roll.Average:F2}" };
                                    lines.AddRange(spread.Bars(20));
                                    return lines;
                                }
                                catch (FormatException ex)
                                {
                                    return new List<string> { ex.Message };
                                }
                            }
                        }
                    }
                    ```

                    ```
                    using System;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class DiceRollTests
                    {
                        [TestCase("2d6+3", 2, 6, 3)]
                        [TestCase("d20", 1, 20, 0)]
                        [TestCase("3d4-1", 3, 4, -1)]
                        public void Parse_reads_the_count_sides_and_modifier(string notation, int count, int sides, int modifier)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);

                            Assert.That(roll.Count, Is.EqualTo(count));
                            Assert.That(roll.Sides, Is.EqualTo(sides));
                            Assert.That(roll.Modifier, Is.EqualTo(modifier));
                        }

                        [TestCase("2x6")]
                        [TestCase("3d6+")]
                        [TestCase("0d6")]
                        public void Bad_notation_is_refused(string notation)
                        {
                            Assert.Throws<FormatException>(() => DiceRoll.Parse(notation));
                        }

                        [Test]
                        public void Notation_is_written_back_tidily()
                        {
                            Assert.That(DiceRoll.Parse(" 2D6 + 3 ").ToString(), Is.EqualTo("2d6+3"));
                        }

                        [Test]
                        public void The_lowest_and_highest_rolls_are_every_die_at_its_ends()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");

                            Assert.That(roll.Min, Is.EqualTo(5));
                            Assert.That(roll.Max, Is.EqualTo(15));
                        }

                        [TestCase("2d6+3")]
                        [TestCase("d20")]
                        [TestCase("3d4-1")]
                        public void Rolls_reach_both_ends_and_never_pass_them(string notation)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);
                            System.Random dice = new System.Random(1);
                            int lowest = int.MaxValue;
                            int highest = int.MinValue;

                            for (int i = 0; i < 10000; i++)
                            {
                                int result = roll.Roll(dice);
                                lowest = Math.Min(lowest, result);
                                highest = Math.Max(highest, result);
                            }

                            Assert.That(lowest, Is.EqualTo(roll.Min));
                            Assert.That(highest, Is.EqualTo(roll.Max));
                        }

                        [Test]
                        public void Rolls_average_near_the_expected_value()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");
                            System.Random dice = new System.Random(1);
                            int total = 0;

                            for (int i = 0; i < 10000; i++)
                            {
                                total += roll.Roll(dice);
                            }

                            Assert.That((double)total / 10000, Is.EqualTo(roll.Average).Within(0.1));
                        }
                    }
                    ```

                    ```
                    using System;
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class DistributionTests
                    {
                        [Test]
                        public void Add_counts_each_result()
                        {
                            Distribution spread = new Distribution(2, 12);

                            spread.Add(7);
                            spread.Add(7);
                            spread.Add(2);

                            Assert.That(spread.CountOf(7), Is.EqualTo(2));
                            Assert.That(spread.CountOf(2), Is.EqualTo(1));
                            Assert.That(spread.Total, Is.EqualTo(3));
                        }

                        [Test]
                        public void A_result_outside_the_range_is_refused()
                        {
                            Distribution spread = new Distribution(2, 12);

                            Assert.Throws<ArgumentOutOfRangeException>(() => spread.Add(13));
                        }

                        [Test]
                        public void The_tallest_bar_fills_the_width()
                        {
                            Distribution spread = new Distribution(1, 2);
                            for (int i = 0; i < 4; i++)
                            {
                                spread.Add(1);
                            }

                            spread.Add(2);
                            spread.Add(2);

                            List<string> bars = spread.Bars(10);

                            Assert.That(bars[0], Is.EqualTo("  1      4 ##########"));
                            Assert.That(bars[1], Is.EqualTo("  2      2 #####"));
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class DiceTowerTests
                    {
                        [Test]
                        public void A_roll_is_numbered_and_named()
                        {
                            DiceTower tower = new DiceTower(7);

                            string line = tower.Roll("2d6+3");

                            Assert.That(line.StartsWith("Roll 1: 2d6+3 gives "), Is.True);
                        }

                        [Test]
                        public void Bad_notation_gives_its_message_and_is_not_counted()
                        {
                            DiceTower tower = new DiceTower(7);

                            Assert.That(tower.Roll("2x6"), Is.EqualTo("'2x6' isn't dice notation: it needs a d, as in 2d6."));
                            Assert.That(tower.Roll("d20").StartsWith("Roll 1: "), Is.True);
                        }

                        [Test]
                        public void The_same_seed_gives_the_same_rolls()
                        {
                            DiceTower first = new DiceTower(7);
                            DiceTower second = new DiceTower(7);

                            for (int i = 0; i < 20; i++)
                            {
                                Assert.That(second.Roll("3d6"), Is.EqualTo(first.Roll("3d6")));
                            }
                        }

                        [Test]
                        public void A_spread_has_a_heading_and_a_line_for_each_result()
                        {
                            DiceTower tower = new DiceTower(7);

                            List<string> lines = tower.Spread("2d6", 1000);

                            Assert.That(lines.Count, Is.EqualTo(12));
                            Assert.That(lines[0].StartsWith("2d6, 1000 times: average "), Is.True);
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists DiceRollTests, DistributionTests and DiceTowerTests under Emberfall.Tests, nineteen tests in all, counting each [TestCase] row, and Run All turns every one green, with Emberfall's tests from earlier units.
                    """,
                Troubleshooting = """
                    - Red errors about MonoBehaviour in a rules file: Unity's template is still in it. Replace everything in the file.
                    - `The type or namespace name 'List<>' could not be found`: a file is missing `using System.Collections.Generic;`.
                    - `The name 'Math' does not exist in the current context` in DiceRollTests: it's missing `using System;`.
                    - A test fails with `Expected: "  1      4 ##########"`: Bars' line has lost its padding. It's `{result,3} {count,6}`, then the marks.
                    """,
            },
            new PcTask
            {
                Id = "6.2.11.pc2",
                Title = "The tower's screen script",
                Steps = """
                    1. Click Assets/Scripts/Game. Make a MonoBehaviour Script called DiceTowerScreen and replace everything in it with the code below: your step 6's screen, as Unity has it, with private serialized fields. Its links are checked once, in Start, and the buttons are only wired once they're all there, so Roll and Spread can't run without them.
                    2. Save, switch to Unity, and check the Console window has no red errors.

                    ```
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class DiceTowerScreen : MonoBehaviour
                    {
                        [SerializeField] private int _seed = 2026;
                        [SerializeField] private TextMeshProUGUI _seedText;
                        [SerializeField] private TMP_InputField _notationField;
                        [SerializeField] private Button _rollButton;
                        [SerializeField] private Button _spreadButton;
                        [SerializeField] private TextMeshProUGUI _resultText;

                        private DiceTower _tower;

                        void Start()
                        {
                            if (_seedText == null || _notationField == null || _rollButton == null || _spreadButton == null || _resultText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the seed text, the notation field, both buttons and the result text.");
                                return;
                            }

                            _tower = new DiceTower(_seed);
                            _seedText.text = $"Dice tower. Seed {_tower.Seed}.";
                            _resultText.text = "Type dice, such as 2d6+3, then Roll or Spread.";
                            _rollButton.onClick.AddListener(Roll);
                            _spreadButton.onClick.AddListener(Spread);
                        }

                        private void Roll()
                        {
                            _resultText.text = _tower.Roll(_notationField.text);
                        }

                        private void Spread()
                        {
                            _resultText.text = string.Join("\n", _tower.Spread(_notationField.text, 1000));
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets/Scripts/Game holds DiceTowerScreen beside Emberfall's other scripts, such as DuelScreen and PauseMenu, and the Console window has no red errors: Emberfall.Game already lists Emberfall.Rules, Unity.TextMeshPro and UnityEngine.UI.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'DiceTower' could not be found`: the first task's DiceTower.cs is missing from Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - `The type or namespace name 'TMP_InputField' could not be found`: the file is missing `using TMPro;`.
                    - `The type or namespace name 'Button' could not be found`: it's missing `using UnityEngine.UI;`.
                    """,
            },
            new PcTask
            {
                Id = "6.2.11.pc3",
                Title = "The Dice Tower scene",
                Steps = """
                    1. In Assets/Scenes, make a new scene called Dice Tower, and open it.
                    2. Choose GameObject > UI (Canvas) > Text - TextMeshPro. Rename it Seed, and give it a Width of 800 and a Pos Y of 220.
                    3. Choose GameObject > UI (Canvas) > Input Field - TextMeshPro. Rename it Notation, and set its Pos Y to 160. Open it in the Hierarchy, then Text Area, click Placeholder, and change its text from Enter text... to Dice.
                    4. Right-click Canvas and choose Create Empty. Rename it Choices, set its Width to 400, Height to 60 and Pos Y to 100, then Add Component > Layout > Horizontal Layout Group, with Spacing 20. Right-click Choices and add two buttons with UI (Canvas) > Button - TextMeshPro, renamed and labelled Roll and Spread.
                    5. Click Canvas and choose GameObject > UI (Canvas) > Text - TextMeshPro once more. Rename it Result, give it a Width of 800, a Height of 420, a Pos Y of -150 and a Font Size of 24.
                    6. Click Canvas, add DiceTowerScreen, and drag Seed, Notation, Roll, Spread and Result onto its boxes. Save the scene.
                    7. Make sure Clear on Play is on. Press Play. Click the field, type 2d6+3 and click Roll twice. Type 2x6 and click Roll. Type 2d6 and click Spread, then 3d6 and Spread again. Stop.
                    """,
                Expected = """
                    The screen opens with `Dice tower. Seed 2026.` above the empty field, showing Dice, and the two buttons, with `Type dice, such as 2d6+3, then Roll or Spread.` below. Each Roll shows a numbered line such as `Roll 1: 2d6+3 gives 6.`, every result from 5 to 15. 2x6 shows `'2x6' isn't dice notation: it needs a d, as in 2d6.`, and the next good roll keeps counting from where it was. Spread shows its heading and eleven bars for 2d6, peaked at 7, then sixteen for 3d6, a bell from 3 to 18. TextMeshPro's font isn't monospaced, so the columns may not line up exactly; the shape still shows. Your numbers are likely to match your phone's, since both use .NET's System.Random, though Microsoft doesn't promise that across versions.
                    """,
                Troubleshooting = """
                    - `Dice Tower Screen is missing a link`: a box in the Inspector is empty. Drag the right object onto it.
                    - The spread's lines run off the bottom: Result needs more Height, or a smaller Font Size.
                    - Clicks do nothing at all: the scene has no EventSystem. Choose GameObject > UI (Canvas) > Event System, and replace the input module if offered, as in lesson 5.9.3.
                    - The buttons stack instead of sitting side by side: the Horizontal Layout Group is on the wrong object. It belongs on Choices.
                    """,
            },
            new PcTask
            {
                Id = "6.2.11.pc4",
                Title = "Every test, then commit and push",
                Steps = """
                    1. In the Test Runner, click Run All in the EditMode tab, then in the PlayMode tab. Every tick must be green.
                    2. Close Unity. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    3. Type the commands below, one at a time. Read the second git status before you commit.

                    ```text
                    git status
                    git add Assets
                    git status
                    git commit -m "Add the dice tower: notation, seeded rolls and spreads, with tests"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    Both tabs are all green. The first git status lists, among anything else Unity changed, DiceRoll.cs, Distribution.cs and DiceTower.cs in Assets/Scripts/Rules, DiceRollTests.cs, DistributionTests.cs and DiceTowerTests.cs in Assets/Scripts/Tests, DiceTowerScreen.cs in Assets/Scripts/Game, and Assets/Scenes/Dice Tower.unity, each with its .meta file, as untracked. The second lists them under Changes to be committed. git push ends with `main -> main`, and git log --oneline shows the new commit at the top. Emberfall has a dice tower, with its rules tested.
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
                Id = "6.2.11.d1",
                Prompt = """
                    Step 4's report has one failure:

                    ```text
                    Failed: DiceTowerTests.Bad_notation_gives_its_message_and_is_not_counted
                    ```

                    Its message shows the roll after the typo began `Roll 2: `: the typo was counted as a roll. Fix DiceTower's Roll, not the test, so every test passes:

                    ```text
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("2d6+3", 2, 6, 3)
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("d20", 1, 20, 0)
                    Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier("3d4-1", 3, 4, -1)
                    Passed: DiceRollTests.Bad_notation_is_refused("2x6")
                    Passed: DiceRollTests.Bad_notation_is_refused("3d6+")
                    Passed: DiceRollTests.Bad_notation_is_refused("0d6")
                    Passed: DiceRollTests.Notation_is_written_back_tidily
                    Passed: DiceRollTests.The_lowest_and_highest_rolls_are_every_die_at_its_ends
                    Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("2d6+3")
                    Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("d20")
                    Passed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them("3d4-1")
                    Passed: DiceRollTests.Rolls_average_near_the_expected_value
                    Passed: DistributionTests.Add_counts_each_result
                    Passed: DistributionTests.A_result_outside_the_range_is_refused
                    Passed: DistributionTests.The_tallest_bar_fills_the_width
                    Passed: DiceTowerTests.A_roll_is_numbered_and_named
                    Passed: DiceTowerTests.Bad_notation_gives_its_message_and_is_not_counted
                    Passed: DiceTowerTests.The_same_seed_gives_the_same_rolls
                    Passed: DiceTowerTests.A_spread_has_a_heading_and_a_line_for_each_result
                    ```
                    """,
                BrokenCode = """
                    // Emberfall: the dice tower
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DiceRollTests
                    {
                        [TestCase("2d6+3", 2, 6, 3)]
                        [TestCase("d20", 1, 20, 0)]
                        [TestCase("3d4-1", 3, 4, -1)]
                        public void Parse_reads_the_count_sides_and_modifier(string notation, int count, int sides, int modifier)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);

                            Assert.That(roll.Count, Is.EqualTo(count));
                            Assert.That(roll.Sides, Is.EqualTo(sides));
                            Assert.That(roll.Modifier, Is.EqualTo(modifier));
                        }

                        [TestCase("2x6")]
                        [TestCase("3d6+")]
                        [TestCase("0d6")]
                        public void Bad_notation_is_refused(string notation)
                        {
                            Assert.Throws<FormatException>(() => DiceRoll.Parse(notation));
                        }

                        [Test]
                        public void Notation_is_written_back_tidily()
                        {
                            Assert.That(DiceRoll.Parse(" 2D6 + 3 ").ToString(), Is.EqualTo("2d6+3"));
                        }

                        [Test]
                        public void The_lowest_and_highest_rolls_are_every_die_at_its_ends()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");

                            Assert.That(roll.Min, Is.EqualTo(5));
                            Assert.That(roll.Max, Is.EqualTo(15));
                        }

                        [TestCase("2d6+3")]
                        [TestCase("d20")]
                        [TestCase("3d4-1")]
                        public void Rolls_reach_both_ends_and_never_pass_them(string notation)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);
                            System.Random dice = new System.Random(1);
                            int lowest = int.MaxValue;
                            int highest = int.MinValue;

                            for (int i = 0; i < 10000; i++)
                            {
                                int result = roll.Roll(dice);
                                lowest = Math.Min(lowest, result);
                                highest = Math.Max(highest, result);
                            }

                            Assert.That(lowest, Is.EqualTo(roll.Min));
                            Assert.That(highest, Is.EqualTo(roll.Max));
                        }

                        [Test]
                        public void Rolls_average_near_the_expected_value()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");
                            System.Random dice = new System.Random(1);
                            int total = 0;

                            for (int i = 0; i < 10000; i++)
                            {
                                total += roll.Roll(dice);
                            }

                            Assert.That((double)total / 10000, Is.EqualTo(roll.Average).Within(0.1));
                        }
                    }

                    public class DistributionTests
                    {
                        [Test]
                        public void Add_counts_each_result()
                        {
                            Distribution spread = new Distribution(2, 12);

                            spread.Add(7);
                            spread.Add(7);
                            spread.Add(2);

                            Assert.That(spread.CountOf(7), Is.EqualTo(2));
                            Assert.That(spread.CountOf(2), Is.EqualTo(1));
                            Assert.That(spread.Total, Is.EqualTo(3));
                        }

                        [Test]
                        public void A_result_outside_the_range_is_refused()
                        {
                            Distribution spread = new Distribution(2, 12);

                            Assert.Throws<ArgumentOutOfRangeException>(() => spread.Add(13));
                        }

                        [Test]
                        public void The_tallest_bar_fills_the_width()
                        {
                            Distribution spread = new Distribution(1, 2);
                            for (int i = 0; i < 4; i++)
                            {
                                spread.Add(1);
                            }

                            spread.Add(2);
                            spread.Add(2);

                            List<string> bars = spread.Bars(10);

                            Assert.That(bars[0], Is.EqualTo("  1      4 ##########"));
                            Assert.That(bars[1], Is.EqualTo("  2      2 #####"));
                        }
                    }

                    public class DiceTowerTests
                    {
                        [Test]
                        public void A_roll_is_numbered_and_named()
                        {
                            DiceTower tower = new DiceTower(7);

                            string line = tower.Roll("2d6+3");

                            Assert.That(line.StartsWith("Roll 1: 2d6+3 gives "), Is.True);
                        }

                        [Test]
                        public void Bad_notation_gives_its_message_and_is_not_counted()
                        {
                            DiceTower tower = new DiceTower(7);

                            Assert.That(tower.Roll("2x6"), Is.EqualTo("'2x6' isn't dice notation: it needs a d, as in 2d6."));
                            Assert.That(tower.Roll("d20").StartsWith("Roll 1: "), Is.True);
                        }

                        [Test]
                        public void The_same_seed_gives_the_same_rolls()
                        {
                            DiceTower first = new DiceTower(7);
                            DiceTower second = new DiceTower(7);

                            for (int i = 0; i < 20; i++)
                            {
                                Assert.That(second.Roll("3d6"), Is.EqualTo(first.Roll("3d6")));
                            }
                        }

                        [Test]
                        public void A_spread_has_a_heading_and_a_line_for_each_result()
                        {
                            DiceTower tower = new DiceTower(7);

                            List<string> lines = tower.Spread("2d6", 1000);

                            Assert.That(lines.Count, Is.EqualTo(12));
                            Assert.That(lines[0].StartsWith("2d6, 1000 times: average "), Is.True);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }

                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }

                        public class DiceTower
                        {
                            private readonly System.Random _random;
                            private int _rolls;

                            public DiceTower(int seed)
                            {
                                Seed = seed;
                                _random = new System.Random(seed);
                            }

                            public int Seed { get; }

                            public string Roll(string notation)
                            {
                                _rolls++;
                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    return $"Roll {_rolls}: {roll} gives {roll.Roll(_random)}.";
                                }
                                catch (FormatException ex)
                                {
                                    return ex.Message;
                                }
                            }

                            public List<string> Spread(string notation, int times)
                            {
                                if (times < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(times), "Roll at least once.");
                                }

                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    Distribution spread = new Distribution(roll.Min, roll.Max);
                                    int total = 0;
                                    for (int i = 0; i < times; i++)
                                    {
                                        int result = roll.Roll(_random);
                                        spread.Add(result);
                                        total += result;
                                    }

                                    List<string> lines = new List<string> { $"{roll}, {times} times: average {(double)total / times:F2}, expected {roll.Average:F2}" };
                                    lines.AddRange(spread.Bars(20));
                                    return lines;
                                }
                                catch (FormatException ex)
                                {
                                    return new List<string> { ex.Message };
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"2d6+3\", 2, 6, 3)\nPassed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"d20\", 1, 20, 0)\nPassed: DiceRollTests.Parse_reads_the_count_sides_and_modifier(\"3d4-1\", 3, 4, -1)\nPassed: DiceRollTests.Bad_notation_is_refused(\"2x6\")\nPassed: DiceRollTests.Bad_notation_is_refused(\"3d6+\")\nPassed: DiceRollTests.Bad_notation_is_refused(\"0d6\")\nPassed: DiceRollTests.Notation_is_written_back_tidily\nPassed: DiceRollTests.The_lowest_and_highest_rolls_are_every_die_at_its_ends\nPassed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them(\"2d6+3\")\nPassed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them(\"d20\")\nPassed: DiceRollTests.Rolls_reach_both_ends_and_never_pass_them(\"3d4-1\")\nPassed: DiceRollTests.Rolls_average_near_the_expected_value\nPassed: DistributionTests.Add_counts_each_result\nPassed: DistributionTests.A_result_outside_the_range_is_refused\nPassed: DistributionTests.The_tallest_bar_fills_the_width\nPassed: DiceTowerTests.A_roll_is_numbered_and_named\nPassed: DiceTowerTests.Bad_notation_gives_its_message_and_is_not_counted\nPassed: DiceTowerTests.The_same_seed_gives_the_same_rolls\nPassed: DiceTowerTests.A_spread_has_a_heading_and_a_line_for_each_result",
                Hint = "When does a roll happen? Only once Parse has read the notation. Where should the count go up?",
                Solution = """
                    // Emberfall: the dice tower
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DiceRollTests
                    {
                        [TestCase("2d6+3", 2, 6, 3)]
                        [TestCase("d20", 1, 20, 0)]
                        [TestCase("3d4-1", 3, 4, -1)]
                        public void Parse_reads_the_count_sides_and_modifier(string notation, int count, int sides, int modifier)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);

                            Assert.That(roll.Count, Is.EqualTo(count));
                            Assert.That(roll.Sides, Is.EqualTo(sides));
                            Assert.That(roll.Modifier, Is.EqualTo(modifier));
                        }

                        [TestCase("2x6")]
                        [TestCase("3d6+")]
                        [TestCase("0d6")]
                        public void Bad_notation_is_refused(string notation)
                        {
                            Assert.Throws<FormatException>(() => DiceRoll.Parse(notation));
                        }

                        [Test]
                        public void Notation_is_written_back_tidily()
                        {
                            Assert.That(DiceRoll.Parse(" 2D6 + 3 ").ToString(), Is.EqualTo("2d6+3"));
                        }

                        [Test]
                        public void The_lowest_and_highest_rolls_are_every_die_at_its_ends()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");

                            Assert.That(roll.Min, Is.EqualTo(5));
                            Assert.That(roll.Max, Is.EqualTo(15));
                        }

                        [TestCase("2d6+3")]
                        [TestCase("d20")]
                        [TestCase("3d4-1")]
                        public void Rolls_reach_both_ends_and_never_pass_them(string notation)
                        {
                            DiceRoll roll = DiceRoll.Parse(notation);
                            System.Random dice = new System.Random(1);
                            int lowest = int.MaxValue;
                            int highest = int.MinValue;

                            for (int i = 0; i < 10000; i++)
                            {
                                int result = roll.Roll(dice);
                                lowest = Math.Min(lowest, result);
                                highest = Math.Max(highest, result);
                            }

                            Assert.That(lowest, Is.EqualTo(roll.Min));
                            Assert.That(highest, Is.EqualTo(roll.Max));
                        }

                        [Test]
                        public void Rolls_average_near_the_expected_value()
                        {
                            DiceRoll roll = DiceRoll.Parse("2d6+3");
                            System.Random dice = new System.Random(1);
                            int total = 0;

                            for (int i = 0; i < 10000; i++)
                            {
                                total += roll.Roll(dice);
                            }

                            Assert.That((double)total / 10000, Is.EqualTo(roll.Average).Within(0.1));
                        }
                    }

                    public class DistributionTests
                    {
                        [Test]
                        public void Add_counts_each_result()
                        {
                            Distribution spread = new Distribution(2, 12);

                            spread.Add(7);
                            spread.Add(7);
                            spread.Add(2);

                            Assert.That(spread.CountOf(7), Is.EqualTo(2));
                            Assert.That(spread.CountOf(2), Is.EqualTo(1));
                            Assert.That(spread.Total, Is.EqualTo(3));
                        }

                        [Test]
                        public void A_result_outside_the_range_is_refused()
                        {
                            Distribution spread = new Distribution(2, 12);

                            Assert.Throws<ArgumentOutOfRangeException>(() => spread.Add(13));
                        }

                        [Test]
                        public void The_tallest_bar_fills_the_width()
                        {
                            Distribution spread = new Distribution(1, 2);
                            for (int i = 0; i < 4; i++)
                            {
                                spread.Add(1);
                            }

                            spread.Add(2);
                            spread.Add(2);

                            List<string> bars = spread.Bars(10);

                            Assert.That(bars[0], Is.EqualTo("  1      4 ##########"));
                            Assert.That(bars[1], Is.EqualTo("  2      2 #####"));
                        }
                    }

                    public class DiceTowerTests
                    {
                        [Test]
                        public void A_roll_is_numbered_and_named()
                        {
                            DiceTower tower = new DiceTower(7);

                            string line = tower.Roll("2d6+3");

                            Assert.That(line.StartsWith("Roll 1: 2d6+3 gives "), Is.True);
                        }

                        [Test]
                        public void Bad_notation_gives_its_message_and_is_not_counted()
                        {
                            DiceTower tower = new DiceTower(7);

                            Assert.That(tower.Roll("2x6"), Is.EqualTo("'2x6' isn't dice notation: it needs a d, as in 2d6."));
                            Assert.That(tower.Roll("d20").StartsWith("Roll 1: "), Is.True);
                        }

                        [Test]
                        public void The_same_seed_gives_the_same_rolls()
                        {
                            DiceTower first = new DiceTower(7);
                            DiceTower second = new DiceTower(7);

                            for (int i = 0; i < 20; i++)
                            {
                                Assert.That(second.Roll("3d6"), Is.EqualTo(first.Roll("3d6")));
                            }
                        }

                        [Test]
                        public void A_spread_has_a_heading_and_a_line_for_each_result()
                        {
                            DiceTower tower = new DiceTower(7);

                            List<string> lines = tower.Spread("2d6", 1000);

                            Assert.That(lines.Count, Is.EqualTo(12));
                            Assert.That(lines[0].StartsWith("2d6, 1000 times: average "), Is.True);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class DiceRoll
                        {
                            private DiceRoll(int count, int sides, int modifier)
                            {
                                Count = count;
                                Sides = sides;
                                Modifier = modifier;
                            }

                            public int Count { get; }

                            public int Sides { get; }

                            public int Modifier { get; }

                            public int Min => Count + Modifier;

                            public int Max => Count * Sides + Modifier;

                            public double Average => Count * (Sides + 1) / 2.0 + Modifier;

                            public static DiceRoll Parse(string text)
                            {
                                string notation = text.Replace(" ", "").ToLowerInvariant();
                                int d = notation.IndexOf('d');
                                if (d < 0)
                                {
                                    throw new FormatException($"'{text}' isn't dice notation: it needs a d, as in 2d6.");
                                }

                                string rest = notation.Substring(d + 1);
                                int sign = rest.IndexOf('+');
                                if (sign < 0)
                                {
                                    sign = rest.IndexOf('-');
                                }

                                int count = d == 0 ? 1 : Number(notation.Substring(0, d), text);
                                int sides = Number(sign < 0 ? rest : rest.Substring(0, sign), text);
                                int modifier = sign < 0 ? 0 : Number(rest.Substring(sign), text);
                                if (count < 1 || sides < 2)
                                {
                                    throw new FormatException($"'{text}' needs at least one die, with at least 2 sides.");
                                }

                                return new DiceRoll(count, sides, modifier);
                            }

                            public int Roll(System.Random random)
                            {
                                int total = Modifier;
                                for (int die = 1; die <= Count; die++)
                                {
                                    total += random.Next(1, Sides + 1);
                                }

                                return total;
                            }

                            public override string ToString()
                            {
                                if (Modifier > 0)
                                {
                                    return $"{Count}d{Sides}+{Modifier}";
                                }

                                return Modifier < 0 ? $"{Count}d{Sides}{Modifier}" : $"{Count}d{Sides}";
                            }

                            private static int Number(string part, string text)
                            {
                                if (!int.TryParse(part, out int number))
                                {
                                    throw new FormatException($"'{text}' isn't dice notation.");
                                }

                                return number;
                            }
                        }

                        public class Distribution
                        {
                            private readonly int[] _counts;

                            public Distribution(int lowest, int highest)
                            {
                                if (highest < lowest)
                                {
                                    throw new ArgumentException("The highest result can't be below the lowest.", nameof(highest));
                                }

                                Lowest = lowest;
                                Highest = highest;
                                _counts = new int[highest - lowest + 1];
                            }

                            public int Lowest { get; }

                            public int Highest { get; }

                            public int Total { get; private set; }

                            public void Add(int result)
                            {
                                if (result < Lowest || result > Highest)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(result), $"{result} is outside {Lowest} to {Highest}.");
                                }

                                _counts[result - Lowest]++;
                                Total++;
                            }

                            public int CountOf(int result) => result < Lowest || result > Highest ? 0 : _counts[result - Lowest];

                            public double ChanceOf(int result) => Total == 0 ? 0 : (double)CountOf(result) / Total;

                            public List<string> Bars(int width)
                            {
                                int tallest = 0;
                                foreach (int count in _counts)
                                {
                                    tallest = Math.Max(tallest, count);
                                }

                                List<string> lines = new List<string>();
                                for (int result = Lowest; result <= Highest; result++)
                                {
                                    int count = CountOf(result);
                                    int marks = tallest == 0 ? 0 : count * width / tallest;
                                    lines.Add($"{result,3} {count,6} {new string('#', marks)}");
                                }

                                return lines;
                            }
                        }

                        public class DiceTower
                        {
                            private readonly System.Random _random;
                            private int _rolls;

                            public DiceTower(int seed)
                            {
                                Seed = seed;
                                _random = new System.Random(seed);
                            }

                            public int Seed { get; }

                            public string Roll(string notation)
                            {
                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    _rolls++;
                                    return $"Roll {_rolls}: {roll} gives {roll.Roll(_random)}.";
                                }
                                catch (FormatException ex)
                                {
                                    return ex.Message;
                                }
                            }

                            public List<string> Spread(string notation, int times)
                            {
                                if (times < 1)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(times), "Roll at least once.");
                                }

                                try
                                {
                                    DiceRoll roll = DiceRoll.Parse(notation);
                                    Distribution spread = new Distribution(roll.Min, roll.Max);
                                    int total = 0;
                                    for (int i = 0; i < times; i++)
                                    {
                                        int result = roll.Roll(_random);
                                        spread.Add(result);
                                        total += result;
                                    }

                                    List<string> lines = new List<string> { $"{roll}, {times} times: average {(double)total / times:F2}, expected {roll.Average:F2}" };
                                    lines.AddRange(spread.Bars(20));
                                    return lines;
                                }
                                catch (FormatException ex)
                                {
                                    return new List<string> { ex.Message };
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
                "Why does the tower show its seed on the screen?",
                null,
                ["So anyone who sees a strange roll can see it again: the same seed and the same calls give the same rolls", "To prove the dice are random", "Because Unity needs it", "So the player can choose a better one"],
                0,
                "A seed nobody wrote down is lost. On the screen, it goes in every bug report."),
            new QuizQuestion(
                "Which test checks the tower's rolls without knowing which numbers seed 7 gives?",
                null,
                ["The_same_seed_gives_the_same_rolls: two towers from seed 7 must agree", "A test that seed 7's first roll is 11", "None: random code can't be tested", "A test that rolls until it gets a 6"],
                0,
                "It checks a promise, not a number: whatever seed 7 gives, two towers from it must give it alike."),
            new QuizQuestion(
                "Why does DiceTower catch FormatException, rather than the screen?",
                null,
                ["What a typo shows is part of the tower's rules, so it's tested with the rest, and the screen stays humble", "Because screens can't catch exceptions", "Because Unity hides exceptions", "So the tower can retry the notation"],
                0,
                "A typo's message is something the tower decides, and Bad_notation_gives_its_message_and_is_not_counted tests it. The screen just shows what it's given."),
            new QuizQuestion(
                "Where does each part of the dice tower go in Unity?",
                null,
                ["DiceRoll, Distribution and DiceTower in Emberfall.Rules; their tests in Emberfall.Tests; DiceTowerScreen in Emberfall.Game", "Everything in Emberfall.Game", "The tests in Emberfall.Rules, beside what they test", "DiceTower in Emberfall.Game, as it's what the screen uses"],
                0,
                "Rules have no engine and are tested in Edit mode; the screen is a script, so it lives with the game's other scripts."),
        ],
        RecapCards =
        [
            new RecapCard("6.2.11.c1", "What are the dice tower's rules, and what does each do?", "DiceRoll reads and rolls notation, Distribution counts and draws results, and DiceTower rolls from one seed and hands back lines to show."),
            new RecapCard("6.2.11.c2", "How are the tower's rules tested?", "Exact checks for parsing and bars, a fixed seed and many rolls for what holds on every roll, a tolerance for the average, and two towers from one seed agreeing."),
            new RecapCard("6.2.11.c3", "What does the tower's screen script do?", "It passes the typed notation and the clicks to the tower, and shows what the tower gives back. Nothing else."),
        ],
    };
}
