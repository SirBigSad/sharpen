namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 4.3, Debugging like a pro: a method for finding any bug, for someone who has finished Parts 1 to 3 and units 4.1
/// and 4.2. Testable hypotheses; reproducing a bug on purpose, with the time passed in and loaded dice instead of chance;
/// Sharpen's conditional breakpoints, call stack and watches, exactly as the Debug panel shows them on a phone and on a
/// PC; trace lines that show a whole run; shrinking a bug to a minimal reproduction; bisecting; assertions that throw;
/// and fixing the root cause, then checking for regressions, ending with a haunted quest log to fix a part at a time.
/// What a learner does in the debugger can't be checked, so each lesson says what to do and what they'll see, and the
/// exercises check the fix. Debug.Assert is never called: assertions here are checks that throw. No program uses the
/// clock or randomness in its output, or prints a stack trace, and no example or solution ends with an uncaught
/// exception: crash reports are shown in the text, never run.
/// </summary>
internal static class Unit_4_3
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        TheDebuggingMindset(),
        MakingTheBugHappenEveryTime(),
        ConditionalBreakpoints(),
        TheCallStackHowYouGotHere(),
        WatchesKeepingAnEyeOnValues(),
        PrintLinesThatShowThePath(),
        ShrinkingTheProblem(),
        BisectingHalvingTheSearch(),
        ChecksThatCatchBugsEarly(),
        FixingTheCauseNotTheSymptom(),
        ProjectFixTheHauntedQuestLog(),
    ];

    private static LessonContent TheDebuggingMindset() => new()
    {
        LessonId = "4.3.1",
        Concept = """
            Unit 1.6 gave you the tools: tracing, breakpoints, stepping, watching and the duck. Units 4.1 and 4.2 gave you crash reports, stack traces and checks that fail fast. This unit is about using them the way professionals do, on bugs in programs far too big to trace by hand. It starts with the way of thinking behind every tool.

            **Debugging is an investigation.** The tempting way to fix a bug is to change something and run it again, then change something else, until the output looks right. Sometimes that works, and then you don't know why. The change may have hidden the bug for this one case and broken three others.

            The professional way is to test ideas. A **hypothesis** is a guess about the cause of a bug that you can test, such as "the loop stops one item early". You don't change any code to test it: you work out what you'd see if it were true, and then you look.

            **Why you'd want it.** In a game with a hundred quests, "the reward is wrong" could be in any of them, or in any method they call. Each hypothesis you test either finds the bug or rules a part of the program out. Random changes do neither.

            Think of a detective. She doesn't lock up the whole village to see whether the thefts stop. She picks a suspect, works out what must be true if he did it (his boots will be muddy), and checks. Muddy boots: she's closer. Clean boots: she crosses him off, and she knows something she didn't before.

            **The smallest program.** These quest rewards should add up to 100 gold:

            ```
            int[] rewards = [20, 35, 15, 30];
            int total = 0;
            for (int i = 1; i < rewards.Length; i++)
            {
                total += rewards[i];
            }

            Console.WriteLine($"Rewards: {total} gold");
            ```

            ```text
            Rewards: 80 gold
            ```

            **The method, step by step:**

            1. Say what should happen and what does, with the numbers: it should print 100, and it prints 80.
            2. Read the clue in the numbers. It's 20 short, and 20 is exactly the first reward.
            3. Make a hypothesis: the loop skips the first reward.
            4. Predict what you'd see if it's true: with a breakpoint on line 5, the program would pause 3 times, not 4, and i would never be 0.
            5. Test it by looking. In the Scratchpad, put the breakpoint on line 5 and run it. The first pause shows i is 1. The hypothesis holds.
            6. Only now, fix it: `int i = 0`. Run it again, and check the whole output: `Rewards: 100 gold`.

            If the first pause had shown i was 0, the hypothesis would have been wrong. That's still progress: cross it off, and make the next one from what you saw.

            **Clues in the numbers.** How far off a wrong number is often suggests the hypothesis:

            - Short, or over, by exactly one item: something is skipped or counted twice.
            - Exactly double: something is added twice.
            - Only ever the last value, never a total: `=` where `+=` was meant.
            - Wrong only at a limit: `<` where `<=` was meant, an **off-by-one error** (lesson 1.19.5).
            - A whole number where a fraction was due, such as 12.00: integer division (lesson 1.10.1).

            **Experiments.** Some hypotheses are about C# itself: "7 / 2 is 3.5", or "Split doesn't mind two spaces in a row". Don't argue about it: write a tiny program that tests it. `Console.WriteLine(7 / 2);` prints 3, and that settles it in seconds.

            **The rules:**

            1. Write down what should happen and what does, with the real numbers.
            2. Test one hypothesis at a time, and make it specific enough to be wrong.
            3. Predict what you'll see if it's true, before you look.
            4. Test by looking: a breakpoint, a print, an experiment. Don't change the code yet.
            5. Fix once the evidence points at the cause. Then run it again, and check the whole output, not just the line you fixed.

            **Common mistakes:**

            - Changing code until the output looks right. You learn nothing, and the bug may only be hiding.
            - Two changes at once. If it works, you don't know which one did it; if it breaks, you don't know which one did that.
            - Trusting a comment or a method's name instead of reading what the code does.
            - Holding on to a hypothesis after the evidence says no.
            - "It can't be that line." The line you're sure of is the one you've stopped reading (lesson 1.6.5).
            """,
        UnderTheHood = """
            **Why it works.** It's the method scientists use: a guess, a prediction, a test. A test that agrees with the prediction makes you more sure. One that disagrees rules the guess out for good. Either way, you know more than you did, which is never true after a random change.

            **Specific enough to be wrong.** "Something's up with the loop" can't be tested: nothing you could see would prove it false. "The loop skips the first reward" can, because it says exactly what you'll see at the breakpoint.

            **Looking changes nothing.** Pausing a program and reading its variables never changes what it does (lesson 1.6.4). Every change to the code might. That's why you look first, as often as you like, and change once.

            **Keep notes.** For a bug that takes more than a few minutes, write down each hypothesis and what its test showed, even as comments at the top of the file. You won't test the same idea twice, and if you ask someone for help, the notes tell them what's already ruled out. The rest of this unit gives you sharper ways to test: making the bug happen on demand, breakpoints that wait for the right moment, the call stack, watches, print lines, shrinking, halving and checks that catch a bug where it starts.
            """,
        Examples =
        [
            new WorkedExample(
                "Twenty gold short",
                """
                int[] rewards = [20, 35, 15, 30];
                int total = 0;
                for (int i = 1; i < rewards.Length; i++)
                {
                    total += rewards[i];
                }

                Console.WriteLine($"Rewards: {total} gold");
                """,
                """
                This prints `Rewards: 80 gold`, and it should print 100.

                The program from the Concept, with the bug still in it. The clue is the size of the gap: 20, exactly the first reward. That suggests the hypothesis "the loop skips the first reward", and the prediction "at a breakpoint on line 5, i is never 0".

                Copy it into the Scratchpad, tap the line number 5 for a breakpoint, and run it. The first pause shows i is 1 and total is 0. Tap Continue: i is 2, then 3, and then the program ends. Three pauses, as predicted. The hypothesis holds, so the fix is `int i = 0`.

                **Try this:** make the fix, and run it again with the breakpoint still on line 5. Now there are four pauses, and the first shows i is 0.
                """),
            new WorkedExample(
                "A hypothesis that's wrong",
                """
                int price = 40;
                bool isGuildMember = true;
                if (isGuildMember)
                {
                    price -= price * (25 / 100);
                }

                Console.WriteLine($"The lantern costs {price} gold.");
                """,
                """
                This prints `The lantern costs 40 gold.`, but guild members get a quarter off, so it should be 30.

                First hypothesis: the if never runs. Prediction: a breakpoint on line 5 never pauses. Test: it does pause, and isGuildMember is true. Ruled out. But the pause taught you something: line 5 runs, so it must be taking 0 off.

                Second hypothesis: `price * (25 / 100)` is 0. Test it with an experiment: `Console.WriteLine(25 / 100);` prints 0. Two ints divide as whole numbers (lesson 1.10.1), so 25 / 100 is 0, and anything times 0 is 0. Confirmed.

                The fix: `price -= price * 25 / 100;`. Now 40 * 25 is 1000, and 1000 / 100 is 10, so the lantern costs 30.

                **Try this:** after the fix, change price to 50 and predict the new price before you run it. (50 * 25 is 1250, and 1250 / 100 is 12, so 38.)
                """),
            new WorkedExample(
                "Experiments settle arguments",
                """
                Console.WriteLine(7 / 2);
                Console.WriteLine(7 / 2.0);
                Console.WriteLine(Math.Round(2.5));
                Console.WriteLine(Math.Round(3.5));
                Console.WriteLine("go  north".Split(' ').Length);
                """,
                """
                This prints:

                ```text
                3
                3.5
                2
                4
                3
                ```

                Each line tests one hypothesis about C#, the kind that's easy to get wrong in your head:

                - Two ints divide as whole numbers, so 7 / 2 is 3. With a double on either side, it's 3.5.
                - Math.Round rounds a half to the even number, banker's rounding (lesson 1.10.8), so 2.5 becomes 2 and 3.5 becomes 4.
                - Split keeps the nothing between two spaces as an empty piece (lesson 1.9.5), so `go  north` splits into 3 pieces, not 2.

                A line like these takes seconds to write, and the answer can't be argued with.

                **Try this:** write down a hypothesis of your own, such as "`"Ember".Substring(1, 3)` is `mbe`", then add a line that tests it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rewards = [20, 35, 15, 30];
                int total = 0;
                for (int i = 0; i < rewards.Length - 1; i++)
                {
                    total += rewards[i];
                }

                Console.WriteLine(total);
                """,
                "It should print 100. What does it print, and which hypothesis does the gap point to?",
                ["70: it's short by the last reward, so the loop stops one item early", "80: it's short by the first reward, so the loop skips it", "100: nothing is wrong", "130: the last reward is added twice"],
                0,
                "i goes 0, 1 and 2, so the loop adds 20, 35 and 15 and stops before the 30. A gap of exactly the last item points at the loop's end."),
            new PredictQuestion(
                """
                Console.WriteLine(10 / 4 * 4);
                """,
                "This experiment tests the hypothesis \"10 / 4 * 4 gives back 10\". What does it print?",
                ["8", "10", "10.0", "9"],
                0,
                "10 / 4 is 2 with two ints, because the remainder is dropped, and 2 * 4 is 8. The hypothesis is wrong, and the experiment proved it in one line."),
            new PredictQuestion(
                """
                int gold = 0;
                int[] chests = [12, 8, 5];
                foreach (int coins in chests)
                {
                    gold = coins;
                }

                Console.WriteLine(gold);
                """,
                "It should print 25. It prints 5, the last chest. Which hypothesis does that clue suggest?",
                ["gold is replaced each time instead of being added to", "The loop skips the first chest", "Integer division drops the remainder", "The loop runs one time too many"],
                0,
                "Only ever the last value, never a total, is the sign of = where += was meant. Each trip throws away what gold held and puts the new chest's coins in."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.3.1.e1",
                Tier = ExerciseTier.Core,
                Title = "An experiment: sharing gold",
                Prompt = """
                    Bram says that 25 gold shared among 4 heroes gives each 6, with 1 left over. Don't argue: write an experiment. Work both numbers out in the code, with / and %, and print them like this:

                    ```text
                    Each: 6
                    Left over: 1
                    ```
                    """,
                ExpectedOutput = "Each: 6\nLeft over: 1",
                MustContain = ["25 / 4", "25 % 4"],
                MustNotContain = ["Each: 6", "Left over: 1"],
                Hint = "Two WriteLines with $ in front, each with a sum inside the braces: {25 / 4} and {25 % 4}.",
                Solution = """
                    Console.WriteLine($"Each: {25 / 4}");
                    Console.WriteLine($"Left over: {25 % 4}");
                    """,
            },
            new Exercise
            {
                Id = "4.3.1.e2",
                Tier = ExerciseTier.Core,
                Title = "XP that won't add up",
                Prompt = """
                    Each wolf is worth 12 XP, and the quest itself 40, so this should print:

                    ```text
                    XP earned: 76
                    ```

                    It prints `XP earned: 40`: exactly the quest's XP, as if the wolves never counted. Make a hypothesis from that clue, test it with a breakpoint on the line after the loop, and fix it.
                    """,
                StarterCode = """
                    int wolves = 3;
                    int xp = 0;
                    for (int wolf = 1; wolf <= wolves; wolf++)
                    {
                        xp += 12;
                    }

                    xp = 40;
                    Console.WriteLine($"XP earned: {xp}");
                    """,
                ExpectedOutput = "XP earned: 76",
                MustContain = ["for ("],
                MustNotContain = ["76"],
                Hint = "At the breakpoint, xp is already 36. Does the next line add 40 to it, or replace it with 40?",
                Solution = """
                    int wolves = 3;
                    int xp = 0;
                    for (int wolf = 1; wolf <= wolves; wolf++)
                    {
                        xp += 12;
                    }

                    xp += 40;
                    Console.WriteLine($"XP earned: {xp}");
                    """,
            },
            new Exercise
            {
                Id = "4.3.1.e3",
                Tier = ExerciseTier.Core,
                Title = "An experiment: two spaces",
                Prompt = """
                    A hypothesis about the command reader: "splitting `go  north`, with two spaces, on a space gives two words". Write an experiment that splits it with `Split(' ')`, prints how many parts there are, then prints each part in square brackets, so an empty one shows up:

                    ```text
                    3 parts
                    [go]
                    []
                    [north]
                    ```
                    """,
                ExpectedOutput = "3 parts\n[go]\n[]\n[north]",
                MustContain = [".Split(' ')", "foreach"],
                MustNotContain = ["3 parts", "[go]"],
                Hint = "Keep the parts in a string[]. Print its Length, then loop over it with foreach, putting each part between [ and ].",
                Solution = """
                    string[] parts = "go  north".Split(' ');
                    Console.WriteLine($"{parts.Length} parts");
                    foreach (string part in parts)
                    {
                        Console.WriteLine($"[{part}]");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Go where?",
                Prompt = """
                    The player typed `go  east` with two spaces by accident, and the game answered `Go where?`. Exercise 3's experiment shows what Split gives back for it. Fix the reader so that it prints:

                    ```text
                    You walk north.
                    You walk east.
                    You walk west.
                    ```
                    """,
                StarterCode = """
                    string[] typed = ["go north", "go  east", "go west"];
                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ');
                        if (words.Length == 2)
                        {
                            Console.WriteLine($"You walk {words[1]}.");
                        }
                        else
                        {
                            Console.WriteLine("Go where?");
                        }
                    }
                    """,
                ExpectedOutput = "You walk north.\nYou walk east.\nYou walk west.",
                MustContain = ["RemoveEmptyEntries"],
                Hint = "Split keeps the nothing between two spaces as an empty part, so there are 3 words. Lesson 1.9.5 has the option that leaves empty parts out.",
                Solution = """
                    string[] typed = ["go north", "go  east", "go west"];
                    foreach (string line in typed)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (words.Length == 2)
                        {
                            Console.WriteLine($"You walk {words[1]}.");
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
                Id = "4.3.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: counting the trips",
                Prompt = """
                    A hypothesis: "a loop written `for (int i = 1; i < 10; i++)` runs 10 times". Without looking back, write an experiment that counts the trips of that loop, then of the same loop with `i <= 10`, and prints:

                    ```text
                    With <: 9 trips
                    With <=: 10 trips
                    ```

                    Count with a variable that goes up by one each trip.
                    """,
                ExpectedOutput = "With <: 9 trips\nWith <=: 10 trips",
                MustContain = ["i < 10", "i <= 10"],
                MustNotContain = ["9 trips", "10 trips"],
                Hint = "int trips = 0; then a for loop whose block is trips++;. Print it, set it back to 0, and do the same with the second loop.",
                Solution = """
                    int trips = 0;
                    for (int i = 1; i < 10; i++)
                    {
                        trips++;
                    }

                    Console.WriteLine($"With <: {trips} trips");

                    trips = 0;
                    for (int i = 1; i <= 10; i++)
                    {
                        trips++;
                    }

                    Console.WriteLine($"With <=: {trips} trips");
                    """,
            },
            new Exercise
            {
                Id = "4.3.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The potion that overfills",
                Prompt = """
                    Each potion should raise health by its amount, but never past 50. It should print:

                    ```text
                    You drink. Health 30/50.
                    You drink. Health 45/50.
                    You drink. Health 50/50.
                    ```

                    It prints 50, then 65, then 75. There are two clues: the first potion jumps straight to 50, and the later ones go past it. One hypothesis explains both. Test it with an experiment, such as `Console.WriteLine(Math.Max(30, 50));`, then fix it.
                    """,
                StarterCode = """
                    const int MaxHealth = 50;
                    int health = 20;
                    int[] potions = [10, 15, 10];
                    foreach (int heal in potions)
                    {
                        health = Math.Max(health + heal, MaxHealth);
                        Console.WriteLine($"You drink. Health {health}/{MaxHealth}.");
                    }
                    """,
                ExpectedOutput = "You drink. Health 30/50.\nYou drink. Health 45/50.\nYou drink. Health 50/50.",
                MustContain = ["Math.Min("],
                MustNotContain = ["Math.Max("],
                Hint = "Math.Max gives back the bigger of its two numbers, so it can never give less than 50. Which method gives back the smaller?",
                Solution = """
                    const int MaxHealth = 50;
                    int health = 20;
                    int[] potions = [10, 15, 10];
                    foreach (int heal in potions)
                    {
                        health = Math.Min(health + heal, MaxHealth);
                        Console.WriteLine($"You drink. Health {health}/{MaxHealth}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "An experiment: rounding halves",
                Prompt = """
                    A hypothesis: "Math.Round always rounds a half up". Test it on 0.5, 1.5, 2.5 and 3.5. Put them in an array, loop over it, and print each value with what Math.Round makes of it:

                    ```text
                    0.5 rounds to 0
                    1.5 rounds to 2
                    2.5 rounds to 2
                    3.5 rounds to 4
                    ```
                    """,
                ExpectedOutput = "0.5 rounds to 0\n1.5 rounds to 2\n2.5 rounds to 2\n3.5 rounds to 4",
                MustContain = ["Math.Round(", "foreach"],
                MustNotContain = ["rounds to 0", "rounds to 2"],
                Hint = "A double[] with the four values, and a foreach whose WriteLine puts {value} and {Math.Round(value)} in the line.",
                Solution = """
                    double[] values = [0.5, 1.5, 2.5, 3.5];
                    foreach (double value in values)
                    {
                        Console.WriteLine($"{value} rounds to {Math.Round(value)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Two bugs, one at a time",
                Prompt = """
                    Finished quests pay their gold, plus a bonus of 10% for each of the hero's levels, rounded down. This should print:

                    ```text
                    Quest gold: 65
                    Level bonus: 19
                    Paid: 84
                    ```

                    It prints 20, 0 and 20. There are two bugs. Take them one at a time: for each, make a hypothesis from the clue in the numbers, test it, fix it, and run the program again before you start on the next.
                    """,
                StarterCode = """
                    int[] rewards = [20, 35, 45];
                    bool[] done = [true, false, true];
                    int level = 3;
                    int total = 0;
                    for (int i = 0; i < rewards.Length - 1; i++)
                    {
                        if (done[i])
                        {
                            total += rewards[i];
                        }
                    }

                    int bonus = total * (level * 10 / 100);
                    Console.WriteLine($"Quest gold: {total}");
                    Console.WriteLine($"Level bonus: {bonus}");
                    Console.WriteLine($"Paid: {total + bonus}");
                    """,
                ExpectedOutput = "Quest gold: 65\nLevel bonus: 19\nPaid: 84",
                MustNotContain = ["65", "19", "84"],
                Hint = "Quest gold is short by 45, exactly the last reward. The bonus is 0: try Console.WriteLine(3 * 10 / 100); as an experiment, and think about what happens to 65 when it's multiplied by that.",
                Solution = """
                    int[] rewards = [20, 35, 45];
                    bool[] done = [true, false, true];
                    int level = 3;
                    int total = 0;
                    for (int i = 0; i < rewards.Length; i++)
                    {
                        if (done[i])
                        {
                            total += rewards[i];
                        }
                    }

                    int bonus = total * level * 10 / 100;
                    Console.WriteLine($"Quest gold: {total}");
                    Console.WriteLine($"Level bonus: {bonus}");
                    Console.WriteLine($"Paid: {total + bonus}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.3.1.d1",
                Prompt = "The average of the three hits should be shown as `Average hit: 12.33`. It prints `Average hit: 12.00`. The clue is the .00: make a hypothesis, test it, and fix it.",
                BrokenCode = """
                    int[] hits = [10, 12, 15];
                    int total = 0;
                    foreach (int hit in hits)
                    {
                        total += hit;
                    }

                    double average = total / hits.Length;
                    Console.WriteLine($"Average hit: {average:F2}");
                    """,
                ExpectedOutput = "Average hit: 12.33",
                Hint = "total and hits.Length are both ints, so the division drops the fraction before the answer ever becomes a double. Cast one of them to double first (lesson 1.11.4).",
                Solution = """
                    int[] hits = [10, 12, 15];
                    int total = 0;
                    foreach (int hit in hits)
                    {
                        total += hit;
                    }

                    double average = (double)total / hits.Length;
                    Console.WriteLine($"Average hit: {average:F2}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In debugging, what is a hypothesis?",
                null,
                ["A guess about the cause of a bug that you can test", "A change to the code that might fix the bug", "The error code the compiler gives", "A list of every variable's value"],
                0,
                "A hypothesis says what's wrong specifically enough that a breakpoint, a print or an experiment can show whether it's true."),
            new QuizQuestion(
                "A total should be 100 and comes out at 70. The last item is worth 30. Which hypothesis should you test first?",
                null,
                ["The loop stops one item early", "Integer division drops the remainder", "The first item is counted twice", "The compiler made a mistake"],
                0,
                "A gap of exactly one item, the last one, points at a loop that ends one step too soon."),
            new QuizQuestion(
                "You have a hypothesis. What do you do before you change any code?",
                null,
                ["Work out what you'd see if it's true, then look", "Change the line you suspect and run it", "Delete the method and write it again", "Put a try and catch around it"],
                0,
                "Looking, with a breakpoint, a print or an experiment, changes nothing. Change the code once the evidence points at the cause."),
            new QuizQuestion(
                "Why should you change only one thing at a time?",
                null,
                ["So you know which change made the difference", "Because the compiler accepts only one change per run", "To keep the program short", "Because two changes always break something"],
                0,
                "With two changes at once, a better result doesn't tell you which change helped, and a worse one doesn't tell you which change hurt."),
            new QuizQuestion(
                "Your test shows the opposite of what your hypothesis predicted. What does that mean?",
                null,
                ["The hypothesis is wrong: cross it off, and use what you saw for the next one", "The debugger is broken", "The hypothesis is right and the test is wrong", "The bug has fixed itself"],
                0,
                "A hypothesis that fails its test is ruled out, and what the test showed usually suggests the next one."),
        ],
        RecapCards =
        [
            new RecapCard("4.3.1.c1", "What is a hypothesis, in debugging?", "A guess about the cause of a bug that you can test, such as \"the loop stops one item early\"."),
            new RecapCard("4.3.1.c2", "What are the steps of the debugging method?", "Say what should happen and what does; make a hypothesis; predict what you'd see; look; fix only when the evidence points at the cause, then check the whole output."),
            new RecapCard("4.3.1.c3", "A total is short by exactly one item's value. What's a good first hypothesis?", "That item is skipped, often by a loop that starts or stops one step out."),
            new RecapCard("4.3.1.c4", "How do you test a hypothesis about how C# behaves?", "Write a tiny experiment, such as Console.WriteLine(7 / 2);, and run it, instead of guessing."),
        ],
    };

    private static LessonContent MakingTheBugHappenEveryTime() => new()
    {
        LessonId = "4.3.2",
        Concept = """
            Lesson 4.3.1's method starts with "say what happens". That's easy when a bug shows every time you run the program. Many don't: "sometimes the shop charges too much", "my gold went wrong after the inn". To **reproduce** a bug is to make it happen again on purpose, by doing exactly what caused it. Until you can, you can't watch it in the debugger, and after a fix you can't prove it's gone.

            **Why you'd want it.** A bug that comes and goes wastes hours: you set a breakpoint, run, and this time nothing goes wrong. Once you know the steps that cause it, it happens whenever you ask, and finding it is ordinary work.

            Think of a car that rattles "sometimes". The mechanic asks when. On cold mornings? Turning left? Above 30 miles an hour? Once it rattles in the workshop every time she turns left, the fault is half found.

            **Steps to reproduce.** Write the bug down the way a tester would: the steps, what should happen, and what does.

            ```text
            1. Start a new game.
            2. Search the attic.
            3. Search the cellar.
            4. Search the attic again.
            Expected: the attic holds a candle.
            Actual: the attic holds a candle, an old key and a candle.
            ```

            Then turn the steps into a small program that does exactly them, with every value written in. That program is the reproduction: run it, and the bug happens, every time.

            **The smallest program:**

            ```
            List<string> finds = [];

            Console.WriteLine(Search("attic"));
            Console.WriteLine(Search("cellar"));
            Console.WriteLine(Search("attic"));

            string Search(string room)
            {
                finds.Add(room == "cellar" ? "an old key" : "a candle");
                return $"The {room}: {string.Join(", ", finds)}";
            }
            ```

            ```text
            The attic: a candle
            The cellar: a candle, an old key
            The attic: a candle, an old key, a candle
            ```

            The first search is right. The bug only shows once something has been searched before, which is why "sometimes" was all the player could say. Reproduced, the cause is easy to see: finds is made once, outside Search, so every search adds to the same list.

            **Why bugs come and go.** When a bug happens only sometimes, something differs between the times. There are four usual suspects:

            1. The input. Only some values go wrong, usually at an **edge case**: 0, the last item, a price exactly equal to the gold, two spaces in a row. Try the edges on purpose.
            2. Leftover state. It only goes wrong the second time, after something else happened, because a list wasn't emptied, a field wasn't reset, or a static field (lesson 2.6.1) kept its value. Do the steps in the order the player did.
            3. The clock. A rule that reads `DateTime.Now` inside itself goes wrong only at certain times: at night, or on the last day of a month. Pass the time in instead (lesson 1.17.7), and try the exact time that fails.
            4. Order and chance. A dictionary's order isn't promised (lesson 3.2.4), and real dice roll differently every time. Sort before anything depends on the order. Give code that rolls an IDice (lesson 2.19.5), so a reproduction can hand it loaded dice with the very rolls that went wrong. Unit 6.5 makes random rolls that can be replayed too.

            **Try every value.** When you don't know which input fails, try them all. A rule that takes the hour as a parameter can be tried at every hour from 0 to 23 in a loop, and the output shows exactly which hours go wrong. A loop like that is called a sweep, and it turns "sometimes" into a list.

            **The rules:**

            1. Find the steps: how things stood at the start, what was done, in what order, with what values.
            2. Write down what should happen and what does.
            3. Turn the steps into a program with every value written in, and no clock or chance.
            4. Run it until it shows the bug every time. Then debug it.
            5. After the fix, run the same reproduction. It must now show the right thing.

            **Common mistakes:**

            - Debugging before you can make the bug happen. You can't watch what you can't cause.
            - Leaving out a step that "can't matter", such as searching the cellar first.
            - A rule with `DateTime.Now` inside, so it can only be tried at whatever time it is now.
            - Calling a bug fixed because it didn't happen on one run. Run the reproduction.
            """,
        UnderTheHood = """
            **Hidden inputs.** A rule with `DateTime.Now` inside it really has an input you can't see: the time. You can't choose it, so you can't repeat it. Passing the time in turns that hidden input into a parameter you can choose, which is what lesson 1.17.7 called testable. Real dice are the same: rolls you can't choose are an input you can't repeat, and loaded dice make them one you can.

            **Order that changes.** As lesson 3.2.4 showed, Microsoft's documentation says a dictionary's order is undefined. It often looks like the order things were added, until one is removed and another added. Code that quietly depends on that order can work for weeks and then not, which is why every program in this course sorts before it prints.

            **Edges.** Bugs gather at edges because that's where `<` and `<=` differ, where a list is empty or full, and where a count is 0. A sweep that tries the values on both sides of every limit finds most of them.

            **Reproductions become tests.** A reproduction that prints what it should, once the bug is fixed, is nearly a test already. Unit 4.4 shows how to make it check itself and run every time the code changes, so the bug can't quietly come back.
            """,
        Examples =
        [
            new WorkedExample(
                "The key in the attic",
                """
                List<string> finds = [];

                Console.WriteLine(Search("attic"));
                Console.WriteLine(Search("cellar"));
                Console.WriteLine(Search("attic"));

                string Search(string room)
                {
                    finds.Add(room == "cellar" ? "an old key" : "a candle");
                    return $"The {room}: {string.Join(", ", finds)}";
                }
                """,
                """
                This prints:

                ```text
                The attic: a candle
                The cellar: a candle, an old key
                The attic: a candle, an old key, a candle
                ```

                The reproduction from the Concept. The three calls are the player's steps, in the player's order, so the bug happens on every run.

                Put a breakpoint on line 9 and run it in the Scratchpad. At the first pause, finds is empty. At the second, it already holds `"a candle"`: the list kept what the first search found. That's the leftover state.

                The fix is to make the list inside Search, as its first line: `List<string> finds = [];`. Then every search starts empty, and the three lines are `a candle`, `an old key` and `a candle`.

                **Try this:** make the fix, take out the line at the top, and run the same reproduction to prove the bug is gone.
                """),
            new WorkedExample(
                "A sweep over the hours",
                """
                int[] hours = [4, 5, 6, 7, 20, 21, 22, 23];
                foreach (int hour in hours)
                {
                    Console.WriteLine($"{hour:D2}:00 on watch: {IsOnWatch(hour)}");
                }

                bool IsOnWatch(int hour) => hour >= 22 && hour < 6;
                """,
                """
                Every line ends in False, from `04:00 on watch: False` to `23:00 on watch: False`.

                The report said the gate guard never stops anyone at night. The rule takes the hour as a parameter, so a sweep can try any hour without waiting for it. This one tries the hours either side of both edges, 06:00 and 22:00.

                Every answer is False, and that's the clue: no hour can be both 22 or later and earlier than 6. The watch runs from 22:00, through midnight, to 06:00, so an hour is on watch if it's late or early: `hour >= 22 || hour < 6`. With that fix, the sweep says True for 04, 05, 22 and 23, and False for the rest.

                `{hour:D2}` pads the hour to two digits (lesson 1.11.9), so the lines line up.

                **Try this:** make the fix, then sweep every hour with `for (int hour = 0; hour < 24; hour++)`. Count the True lines: there should be 8.
                """),
            new WorkedExample(
                "A bug one day in thirty",
                """
                DateOnly[] days = [new DateOnly(2026, 6, 6), new DateOnly(2026, 6, 7), new DateOnly(2026, 6, 8)];
                foreach (DateOnly day in days)
                {
                    Console.WriteLine($"{day:yyyy-MM-dd}: festival {IsFestival(day)}");
                }

                bool IsFestival(DateOnly day) => day.Day < 7;
                """,
                """
                This prints:

                ```text
                2026-06-06: festival True
                2026-06-07: festival False
                2026-06-08: festival False
                ```

                The town's festival lasts the first seven days of every month. In the game, the rule read `DateTime.Now` inside itself, so the bug only showed on the 7th: one day in thirty. Players said the festival "sometimes" ended early, and nobody could make it happen.

                Taking the day as a parameter made it reproducible. Now the 7th can be tried on any day of the year, and the sweep shows the edge at once: the 7th says False. The fix is `day.Day <= 7`.

                **Try this:** make the fix, and add `new DateOnly(2026, 7, 1)` to the days, to check the festival starts again next month.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<int> hits = [];
                Console.WriteLine(Total(5));
                Console.WriteLine(Total(3));

                int Total(int hit)
                {
                    hits.Add(hit);
                    return hits.Sum();
                }
                """,
                "What does this print?",
                ["5, then 8", "5, then 3", "8, then 8", "5, then 5"],
                0,
                "hits is made once, outside Total, so the second call adds 3 to a list that already holds 5. That's leftover state: the second call's answer depends on the first."),
            new PredictQuestion(
                """
                int[] golds = [9, 10, 11];
                foreach (int gold in golds)
                {
                    Console.WriteLine($"{gold}: {CanAfford(gold, 10)}");
                }

                bool CanAfford(int gold, int price) => gold > price;
                """,
                "A player says the shop refused her when she had exactly enough. What does this sweep print?",
                ["9: False, then 10: False, then 11: True", "9: False, then 10: True, then 11: True", "9: True, then 10: True, then 11: True", "9: False, then 10: False, then 11: False"],
                0,
                "10 > 10 is false, so exactly enough gold is refused. The sweep reproduced the report on its middle line, the edge, and the fix is >=."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.3.2.e1",
                Tier = ExerciseTier.Core,
                Title = "The night watch",
                Prompt = """
                    The gate guard's rule is `bool IsOnWatch(int hour) => hour >= 22 && hour < 6;`, and it says False at every hour. Write a sweep over the hours 5, 6, 21 and 22 that prints each, padded to two digits, with the rule's answer. Run it with the rule exactly as it is: four lines of False, the bug reproduced. Then fix the rule, so the sweep prints:

                    ```text
                    05:00 on watch: True
                    06:00 on watch: False
                    21:00 on watch: False
                    22:00 on watch: True
                    ```
                    """,
                ExpectedOutput = "05:00 on watch: True\n06:00 on watch: False\n21:00 on watch: False\n22:00 on watch: True",
                MustContain = ["bool IsOnWatch(int hour)", "foreach"],
                MustNotContain = ["on watch: True"],
                Hint = "Put the hours in an int[] and loop over them, printing {hour:D2}:00 and {IsOnWatch(hour)}. An hour is on watch if it's late or it's early.",
                Solution = """
                    int[] hours = [5, 6, 21, 22];
                    foreach (int hour in hours)
                    {
                        Console.WriteLine($"{hour:D2}:00 on watch: {IsOnWatch(hour)}");
                    }

                    bool IsOnWatch(int hour) => hour >= 22 || hour < 6;
                    """,
            },
            new Exercise
            {
                Id = "4.3.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Try the edges",
                Prompt = """
                    Before anyone reports a bug in it, sweep a rule's edge yourself. Write `bool CanAfford(int gold, int price)`, true when the gold is at least the price. Then, with a price of 10, try gold of 9, 10 and 11:

                    ```text
                    Gold 9, price 10: False
                    Gold 10, price 10: True
                    Gold 11, price 10: True
                    ```
                    """,
                ExpectedOutput = "Gold 9, price 10: False\nGold 10, price 10: True\nGold 11, price 10: True",
                MustContain = ["bool CanAfford(int gold, int price)", "foreach"],
                MustNotContain = ["10: True", "10: False"],
                Hint = "An int[] of the three golds, a foreach that prints each with {CanAfford(gold, 10)}, and a one-line method with >=.",
                Solution = """
                    int[] golds = [9, 10, 11];
                    foreach (int gold in golds)
                    {
                        Console.WriteLine($"Gold {gold}, price 10: {CanAfford(gold, 10)}");
                    }

                    bool CanAfford(int gold, int price) => gold >= price;
                    """,
            },
            new Exercise
            {
                Id = "4.3.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Rent day",
                Prompt = """
                    Rent at the inn is due on the last day of every month. In the game, this rule read the date from the clock, and players said rent was "sometimes" late. Now it takes the day, and the sweep reproduces the bug in three months out of four. Fix IsRentDay so that it works for every month, and it prints:

                    ```text
                    2026-04-30: rent due True
                    2026-05-30: rent due False
                    2026-05-31: rent due True
                    2026-02-28: rent due True
                    ```
                    """,
                StarterCode = """
                    DateOnly[] days = [new DateOnly(2026, 4, 30), new DateOnly(2026, 5, 30), new DateOnly(2026, 5, 31), new DateOnly(2026, 2, 28)];
                    foreach (DateOnly day in days)
                    {
                        Console.WriteLine($"{day:yyyy-MM-dd}: rent due {IsRentDay(day)}");
                    }

                    bool IsRentDay(DateOnly day) => day.Day == 30;
                    """,
                ExpectedOutput = "2026-04-30: rent due True\n2026-05-30: rent due False\n2026-05-31: rent due True\n2026-02-28: rent due True",
                MustContain = ["bool IsRentDay(DateOnly day)"],
                MustNotContain = ["== 30", "== 31", "== 28"],
                Hint = "Months end on different days, so no single number works. What's true of the day after the last day of any month? AddDays(1) gives you that day.",
                Solution = """
                    DateOnly[] days = [new DateOnly(2026, 4, 30), new DateOnly(2026, 5, 30), new DateOnly(2026, 5, 31), new DateOnly(2026, 2, 28)];
                    foreach (DateOnly day in days)
                    {
                        Console.WriteLine($"{day:yyyy-MM-dd}: rent due {IsRentDay(day)}");
                    }

                    bool IsRentDay(DateOnly day) => day.AddDays(1).Day == 1;
                    """,
            },
            new Exercise
            {
                Id = "4.3.2.e4",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: replaying the rolls",
                Prompt = """
                    To replay a fight exactly, the code that rolls must be handed its dice. Without looking back, write:

                    - an interface `IDice` with `int Roll();`
                    - a class `LoadedDice`, with a primary constructor taking `int[] rolls`, that gives back the rolls in order and starts again from the first when they run out (lesson 2.19.5);
                    - a method `void Hit(IDice dice)` that rolls once, works out 5 plus the roll, doubles it when the roll is a 6, and prints the roll and the damage.

                    Then replay the rolls 6, 6 and 1 from a player's report, with three hits:

                    ```text
                    Roll 6: 22 damage
                    Roll 6: 22 damage
                    Roll 1: 6 damage
                    ```
                    """,
                ExpectedOutput = "Roll 6: 22 damage\nRoll 6: 22 damage\nRoll 1: 6 damage",
                MustContain = ["interface IDice", "class LoadedDice", "void Hit(IDice dice)"],
                MustNotContain = ["22 damage", "6 damage"],
                Hint = "LoadedDice keeps a private int _next. Roll takes rolls[_next], moves _next on with (_next + 1) % rolls.Length, and gives the roll back.",
                Solution = """
                    IDice loaded = new LoadedDice([6, 6, 1]);
                    for (int i = 0; i < 3; i++)
                    {
                        Hit(loaded);
                    }

                    void Hit(IDice dice)
                    {
                        int roll = dice.Roll();
                        int damage = 5 + roll;
                        if (roll == 6)
                        {
                            damage *= 2;
                        }

                        Console.WriteLine($"Roll {roll}: {damage} damage");
                    }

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
                    """,
            },
            new Exercise
            {
                Id = "4.3.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The inn that opens late",
                Prompt = """
                    A player says the inn was shut at 8 in the morning, though it opens at 8:00 and closes at 22:00. The rule reads the clock inside itself, so you could only try it at 8 in the morning. Change it to `bool IsInnOpen(int hour)`, and swap the line at the top for a sweep over the hours 7, 8, 21 and 22. Run it: the bug shows at 8, every time. Then fix it, so it prints:

                    ```text
                    07:00: closed
                    08:00: open
                    21:00: open
                    22:00: closed
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"The inn is {(IsInnOpen() ? "open" : "closed")}.");

                    bool IsInnOpen()
                    {
                        int hour = DateTime.Now.Hour;
                        return hour > 8 && hour < 22;
                    }
                    """,
                ExpectedOutput = "07:00: closed\n08:00: open\n21:00: open\n22:00: closed",
                MustContain = ["bool IsInnOpen(int hour)"],
                MustNotContain = ["DateTime.Now"],
                Hint = "The hour becomes the parameter, so the line that reads the clock goes. In the sweep, {(IsInnOpen(hour) ? \"open\" : \"closed\")} picks the word. Is 8 > 8?",
                Solution = """
                    int[] hours = [7, 8, 21, 22];
                    foreach (int hour in hours)
                    {
                        Console.WriteLine($"{hour:D2}:00: {(IsInnOpen(hour) ? "open" : "closed")}");
                    }

                    bool IsInnOpen(int hour) => hour >= 8 && hour < 22;
                    """,
            },
            new Exercise
            {
                Id = "4.3.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A hunt that starts finished",
                Prompt = """
                    Players say a new hunt is "sometimes" finished the moment it starts. This reproduction does what they did: finish a hunt for wolves, then start one for boars. Find what carries over from the first hunt, and fix it, so it prints:

                    ```text
                    Hunt for wolves: done
                    Hunt for boars: 1/2
                    ```
                    """,
                StarterCode = """
                    Hunt wolves = new Hunt("wolves", 3);
                    wolves.Kill();
                    wolves.Kill();
                    wolves.Kill();
                    Console.WriteLine(wolves.Progress());

                    Hunt boars = new Hunt("boars", 2);
                    boars.Kill();
                    Console.WriteLine(boars.Progress());

                    class Hunt(string prey, int needed)
                    {
                        private static int _kills = 0;

                        public void Kill()
                        {
                            _kills++;
                        }

                        public string Progress() => _kills >= needed ? $"Hunt for {prey}: done" : $"Hunt for {prey}: {_kills}/{needed}";
                    }
                    """,
                ExpectedOutput = "Hunt for wolves: done\nHunt for boars: 1/2",
                MustContain = ["class Hunt"],
                MustNotContain = ["static int"],
                Hint = "A static field is shared by every Hunt there is (lesson 2.6.1), so the boars start at 3 kills. Each hunt needs a count of its own.",
                Solution = """
                    Hunt wolves = new Hunt("wolves", 3);
                    wolves.Kill();
                    wolves.Kill();
                    wolves.Kill();
                    Console.WriteLine(wolves.Progress());

                    Hunt boars = new Hunt("boars", 2);
                    boars.Kill();
                    Console.WriteLine(boars.Progress());

                    class Hunt(string prey, int needed)
                    {
                        private int _kills = 0;

                        public void Kill()
                        {
                            _kills++;
                        }

                        public string Progress() => _kills >= needed ? $"Hunt for {prey}: done" : $"Hunt for {prey}: {_kills}/{needed}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Every dark hour",
                Prompt = """
                    When you don't know which values matter, sweep them all. Write `bool IsDark(int hour)`: it's dark from 20:00 until 06:00. Then try every hour from 0 to 23 with a for loop, keep the dark ones in a list, and print them on one line, then how many there are:

                    ```text
                    Dark hours: 0, 1, 2, 3, 4, 5, 20, 21, 22, 23
                    That's 10 hours.
                    ```
                    """,
                ExpectedOutput = "Dark hours: 0, 1, 2, 3, 4, 5, 20, 21, 22, 23\nThat's 10 hours.",
                MustContain = ["bool IsDark(int hour)", "for ("],
                MustNotContain = ["0, 1, 2", "10 hours"],
                Hint = "A List<int> to keep the dark hours, a for loop from 0 while hour < 24 that adds each hour IsDark says yes to, then string.Join and Count.",
                Solution = """
                    List<int> dark = [];
                    for (int hour = 0; hour < 24; hour++)
                    {
                        if (IsDark(hour))
                        {
                            dark.Add(hour);
                        }
                    }

                    Console.WriteLine($"Dark hours: {string.Join(", ", dark)}");
                    Console.WriteLine($"That's {dark.Count} hours.");

                    bool IsDark(int hour) => hour >= 20 || hour < 6;
                    """,
            },
            new Exercise
            {
                Id = "4.3.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "One night or two",
                Prompt = """
                    The innkeeper charges 2 gold for every night a stay crosses, whatever time guests arrive and leave. Guests say they're "sometimes" charged too little. This reproduction tries three stays: the first is charged right, and the other two aren't. Work out what the wrong ones have in common, then fix Nights so it prints:

                    ```text
                    03-01 09:00 to 03-02 10:00: nights 1, 2 gold
                    03-01 21:00 to 03-02 09:00: nights 1, 2 gold
                    03-01 20:00 to 03-04 08:00: nights 3, 6 gold
                    ```
                    """,
                StarterCode = """
                    (DateTime Arrive, DateTime Leave)[] stays =
                    [
                        (new DateTime(2026, 3, 1, 9, 0, 0), new DateTime(2026, 3, 2, 10, 0, 0)),
                        (new DateTime(2026, 3, 1, 21, 0, 0), new DateTime(2026, 3, 2, 9, 0, 0)),
                        (new DateTime(2026, 3, 1, 20, 0, 0), new DateTime(2026, 3, 4, 8, 0, 0)),
                    ];

                    foreach (var stay in stays)
                    {
                        int nights = Nights(stay.Arrive, stay.Leave);
                        Console.WriteLine($"{stay.Arrive:MM-dd HH:mm} to {stay.Leave:MM-dd HH:mm}: nights {nights}, {nights * 2} gold");
                    }

                    int Nights(DateTime arrive, DateTime leave) => (leave - arrive).Days;
                    """,
                ExpectedOutput = "03-01 09:00 to 03-02 10:00: nights 1, 2 gold\n03-01 21:00 to 03-02 09:00: nights 1, 2 gold\n03-01 20:00 to 03-04 08:00: nights 3, 6 gold",
                MustContain = ["int Nights(DateTime arrive, DateTime leave)", ".Date"],
                MustNotContain = ["nights 1", "nights 3"],
                Hint = "Both wrong stays leave earlier in the day than they arrived. (leave - arrive).Days counts whole 24-hour spans, so 12 hours is 0 of them. Nights are about dates: compare leave.Date with arrive.Date.",
                Solution = """
                    (DateTime Arrive, DateTime Leave)[] stays =
                    [
                        (new DateTime(2026, 3, 1, 9, 0, 0), new DateTime(2026, 3, 2, 10, 0, 0)),
                        (new DateTime(2026, 3, 1, 21, 0, 0), new DateTime(2026, 3, 2, 9, 0, 0)),
                        (new DateTime(2026, 3, 1, 20, 0, 0), new DateTime(2026, 3, 4, 8, 0, 0)),
                    ];

                    foreach (var stay in stays)
                    {
                        int nights = Nights(stay.Arrive, stay.Leave);
                        Console.WriteLine($"{stay.Arrive:MM-dd HH:mm} to {stay.Leave:MM-dd HH:mm}: nights {nights}, {nights * 2} gold");
                    }

                    int Nights(DateTime arrive, DateTime leave) => (leave.Date - arrive.Date).Days;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.3.2.d1",
                Prompt = """
                    The harvest fair runs from the 20th to the 25th of the month, both days included. Players say it "sometimes" isn't on when it should be, and the sweep reproduces it: it prints False on the 20th and on the 25th. Fix the rule so it prints:

                    ```text
                    2026-08-19: fair False
                    2026-08-20: fair True
                    2026-08-25: fair True
                    2026-08-26: fair False
                    ```
                    """,
                BrokenCode = """
                    DateOnly[] days = [new DateOnly(2026, 8, 19), new DateOnly(2026, 8, 20), new DateOnly(2026, 8, 25), new DateOnly(2026, 8, 26)];
                    foreach (DateOnly day in days)
                    {
                        Console.WriteLine($"{day:yyyy-MM-dd}: fair {IsFairDay(day)}");
                    }

                    bool IsFairDay(DateOnly day) => day.Day > 20 && day.Day < 25;
                    """,
                ExpectedOutput = "2026-08-19: fair False\n2026-08-20: fair True\n2026-08-25: fair True\n2026-08-26: fair False",
                Hint = "The sweep goes wrong exactly at the two edges, so look at the two comparisons. Both days are included.",
                Solution = """
                    DateOnly[] days = [new DateOnly(2026, 8, 19), new DateOnly(2026, 8, 20), new DateOnly(2026, 8, 25), new DateOnly(2026, 8, 26)];
                    foreach (DateOnly day in days)
                    {
                        Console.WriteLine($"{day:yyyy-MM-dd}: fair {IsFairDay(day)}");
                    }

                    bool IsFairDay(DateOnly day) => day.Day >= 20 && day.Day <= 25;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to reproduce a bug?",
                null,
                ["To make it happen again on purpose, by doing exactly what caused it", "To copy the buggy code into a new file", "To write the program again from scratch", "To make the bug happen in a different program"],
                0,
                "A bug you can make happen whenever you like can be watched in the debugger, and the same steps prove the fix later."),
            new QuizQuestion(
                "A bug only happens the second time the player opens the shop. Which suspect fits best?",
                null,
                ["Leftover state from the first time", "An edge case in the price", "The clock", "Integer division"],
                0,
                "Something that works the first time and not the second has kept something from the first: a list that wasn't emptied, a field that wasn't reset, a static field."),
            new QuizQuestion(
                "A rule has DateTime.Now inside it, and goes wrong only at night. How do you make the bug reproducible?",
                null,
                ["Pass the time in as a parameter, and try the time that fails", "Wait until night and run it then", "Put a try and catch around the rule", "Use DateTime.Today instead"],
                0,
                "Passing the time in turns a hidden input into one you choose, so the failing time can be tried whenever you like."),
            new QuizQuestion(
                "Why do this course's programs sort a dictionary's contents before printing them?",
                null,
                ["Its order isn't promised, so the output could change", "Dictionaries can't be printed unsorted", "Sorting makes the dictionary faster", "Because foreach only works on sorted collections"],
                0,
                "Microsoft's documentation says a dictionary's order is undefined. Sorting gives an order you can count on, every run."),
            new QuizQuestion(
                "You've fixed a bug. How do you show it's gone?",
                null,
                ["Run the same reproduction that showed it", "Run the program once and see that it looks fine", "Read the code again", "Delete the reproduction"],
                0,
                "The reproduction showed the bug every time, so if it now shows the right thing, the fix worked for exactly the case that failed."),
        ],
        RecapCards =
        [
            new RecapCard("4.3.2.c1", "What does it mean to reproduce a bug?", "To make it happen again on purpose, by doing exactly what caused it, so you can watch it and later prove it's fixed."),
            new RecapCard("4.3.2.c2", "What are the four usual suspects when a bug comes and goes?", "The input (often an edge case), leftover state, the clock, and order or chance."),
            new RecapCard("4.3.2.c3", "How do you make a rule that depends on the time reproducible?", "Take the time as a parameter instead of reading DateTime.Now inside, then try the exact time that fails."),
            new RecapCard("4.3.2.c4", "What is a sweep?", "A loop that tries a rule with every value, or every value near the edges, so the output shows exactly which ones go wrong."),
        ],
    };

    private static LessonContent ConditionalBreakpoints() => new()
    {
        LessonId = "4.3.3",
        Concept = """
            A breakpoint inside a loop pauses on every trip (lesson 1.6.2). That's fine for 3 trips. A year is 365 of them, and if the gold goes wrong on day 120, that's 119 taps of Continue before the one you care about. Lesson 1.6.4's answer was a temporary if in the code, with the breakpoint inside it. Sharpen can do that for you, without touching the code.

            A **conditional breakpoint** is a breakpoint with a condition, such as `i == 7`, that only stops the program when the condition is true. Every other time the program reaches the line, it carries straight on.

            **Why you'd want it.** A bug is often in one trip of a long loop, one quest in a hundred, or one call of many. A condition takes you straight there.

            Think of a night watchman told: "Don't wake me for every cat on the wall. Wake me if someone tries the gate." He sleeps through everything else, and he's awake for the one thing that matters.

            **A program to try.** A hero with 50 gold earns 2 a day, and pays 75 in rent every 30th day. When does the money run out?

            ```
            int gold = 50;
            for (int day = 1; day <= 365; day++)
            {
                gold += 2;
                if (day % 30 == 0)
                {
                    gold -= 75;
                }
            }

            Console.WriteLine($"Gold after a year: {gold}");
            ```

            ```text
            Gold after a year: -120
            ```

            **Setting one on a phone:**

            1. Copy the program into the Scratchpad, and tap in line 4, `gold += 2;`, so the cursor is on it.
            2. Tap the file's name at the top of the editor, and choose Breakpoint with a condition.
            3. A sheet called Breakpoint on line 4 asks when to stop. Type `gold < 0` and tap Save. The line number gets a ring with a dot in it, where a plain breakpoint has just a dot.
            4. Tap Run. The program races through 120 days and stops on day 121, with gold at -10: the rent on day 120 took it below 0.
            5. Tap Continue, and it stops again on day 122, at -8, because the condition is still true.

            On a PC, click in the line, then right-click it and choose Breakpoint with a condition. Point at the line number to see the condition: `Stops when gold < 0`.

            To change a condition, choose Breakpoint with a condition on the same line again: the sheet shows the one it has. Empty the box and Save to make it a plain breakpoint again. Tapping the line number takes it away altogether.

            **How the condition works:**

            1. It's C#, worked out every time the program reaches the line, just before the line runs.
            2. It can use whatever the Variables list would show there, with their fields and properties, indexes, method calls and operators: `quest.Name == "The drowned bell"`, `hero.Health <= 0 && round > 3`, `party[0].Level >= 10`. It can't use lambdas, or LINQ's methods.
            3. True stops the program. False lets it carry on, as if there were no breakpoint.
            4. If the condition can't be worked out, the program stops anyway, so you're never left wondering, and a note under the line says why: `The condition gold > 5 couldn't be worked out, so the program stopped anyway. There's no variable called gold here.` A condition that gives a number instead of true or false stops with a note too.
            5. Stepping stops on every line, as always. A condition only decides where Run and Continue stop.

            **Three kinds of condition:**

            - One trip: `day == 200` takes you to the 200th day.
            - One thing: `quest.Name == "The drowned bell"` stops for just that quest.
            - The moment it goes wrong: `gold < 0`, or `hero.Health > hero.MaxHealth`. This is the strongest kind, because you don't need to know when it happens. The program finds the moment for you.

            **Common mistakes:**

            - `=` instead of `==`. `day = 200` can't be worked out, because a condition can't change a variable, so the program stops on the very first trip, with a note.
            - Text without quotes. `name == Bram` looks for a variable called Bram, finds none, and stops with a note.
            - A condition on the line with `for` or `while`. That line runs once, as the loop starts (lesson 1.6.2), so the condition is checked once. Put it on a line inside the block.
            - A condition that's never true. The program runs to the end without stopping. That's a clue too: what you were waiting for never happened on that line.
            """,
        UnderTheHood = """
            **How Sharpen does it.** A run with breakpoints has a small check in front of every statement (lesson 1.6.2). At a line with a condition, the check hands the debugger the values there, and the debugger works the condition out before deciding whether to pause. It doesn't compile your condition: it reads the program's objects as they are and applies C#'s usual rules. That's why lambdas and LINQ's methods, which need the compiler, can't be used.

            **It costs time.** The condition is worked out every time the line is reached, while the program waits. On a line that runs a few hundred times, you won't notice. On one that runs millions of times, the run gets much slower, and a temporary if in the code, as in lesson 1.6.4, is quicker.

            **A condition is a question.** Like an exception filter (lesson 4.1.8), a condition should only ask. A method it calls really runs, every time the line is reached, so call only methods that change nothing.

            **On a PC.** Visual Studio and the other debuggers on a PC have conditional breakpoints too, with more ways to choose when to stop, such as only on the 50th time a line is reached. Unity games are debugged from code editors like these (unit 5.1), so everything here carries straight over.
            """,
        Examples =
        [
            new WorkedExample(
                "A year of rent",
                """
                int gold = 50;
                for (int day = 1; day <= 365; day++)
                {
                    gold += 2;
                    if (day % 30 == 0)
                    {
                        gold -= 75;
                    }
                }

                Console.WriteLine($"Gold after a year: {gold}");
                """,
                """
                This prints `Gold after a year: -120`.

                The program from the Concept. With a conditional breakpoint `gold < 0` on line 4, the first stop is day 121, gold -10. The breakpoint stops before line 4 runs, so day 121 hasn't earned its 2 gold yet: the gold went below 0 at the end of day 120, when the fourth rent was paid.

                Without the condition, that stop would have been the 121st. With it, it's the first.

                **Try this:** change the condition to `day == 200`. The program stops once, on day 200, and the Variables list shows the gold that day started with.
                """),
            new WorkedExample(
                "One quest in many",
                """
                List<Quest> quests =
                [
                    new Quest("Wolves at the mill", 2),
                    new Quest("The lost ring", 4),
                    new Quest("Rats in the cellar", 1),
                    new Quest("The drowned bell", 7),
                    new Quest("Bandit camp", 6),
                    new Quest("The old well", 3),
                ];

                int heroLevel = 8;
                int total = 0;
                foreach (Quest quest in quests)
                {
                    int xp = 100 + (quest.Level - heroLevel) * 20;
                    total += xp;
                }

                Console.WriteLine($"XP from {quests.Count} quests: {total}");

                record Quest(string Name, int Level);
                """,
                """
                This prints `XP from 6 quests: 100`.

                A quest is worth 100 XP at the hero's level, 20 more for each level above and 20 less for each level below, but never less than 10. So the total should be 190, and the output only shows the total: it doesn't say which quest is wrong.

                A condition that says what wrong looks like finds it. Put a breakpoint on line 16 with the condition `xp < 10`, and run. The first stop shows quest as `Quest { Name = Wolves at the mill, Level = 2 }` and xp as -20: six levels below takes off 120. Continue, and it stops for the rats (-40) and the old well (0). The quests in between never stop it.

                The fix is the missing floor: `int xp = Math.Max(10, 100 + (quest.Level - heroLevel) * 20);`, and the total becomes 190.

                **Try this:** change the condition to `quest.Name == "The drowned bell"`. It stops once, with xp at 80.
                """),
            new WorkedExample(
                "A condition that can't be worked out",
                """
                Hero ayla = new Hero(20);
                int[] hits = [4, 9, 2];
                foreach (int hit in hits)
                {
                    ayla.TakeHit(hit);
                }

                Console.WriteLine($"Health: {ayla.Health}");

                class Hero(int health)
                {
                    public int Health { get; private set; } = health;

                    public void TakeHit(int damage)
                    {
                        Health = Math.Max(0, Health - damage);
                    }
                }
                """,
                """
                This prints `Health: 5`.

                Put a breakpoint on line 16, inside TakeHit, with the condition `hit > 5`, and run. It stops at the very first hit, with a note under the line:

                ```text
                The condition hit > 5 couldn't be worked out, so the program stopped anyway. There's no variable called hit here.
                ```

                hit belongs to the loop at the top. Inside TakeHit, the same number is the parameter damage, and the Variables list shows damage and the hero's own Health. A condition can only use what's there.

                Change the condition to `damage > 5`. Now it stops once, on the second hit, with damage 9 and Health 16.

                **Try this:** change the condition to `Health < 10`. It stops once, on the third hit: Health is 7, and the hit about to land is 2.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int total = 0;
                for (int i = 1; i <= 10; i++)
                {
                    total += i;
                }

                Console.WriteLine(total);
                """,
                "A breakpoint on line 4 has the condition total > 20. When it first stops, what are i and total?",
                ["i is 7 and total is 21", "i is 6 and total is 21", "i is 7 and total is 28", "i is 6 and total is 15"],
                0,
                "It stops before line 4 runs. total is 1 + 2 + 3 + 4 + 5 + 6 = 21 when i reaches 7, and that's the first time it's over 20."),
            new PredictQuestion(
                """
                int gold = 0;
                for (int day = 1; day <= 30; day++)
                {
                    gold += 3;
                }

                Console.WriteLine(gold);
                """,
                "A breakpoint on line 4 has the condition day = 15, with one = sign. What happens?",
                ["It stops on the first day, with a note that the condition couldn't be worked out", "It stops on day 15", "It never stops", "It sets day to 15 and stops there"],
                0,
                "A condition can't change a variable, so day = 15 can't be worked out. Rather than leave you guessing, the program stops the first time it reaches the line, and the note says why."),
            new PredictQuestion(
                """
                string[] names = ["Ayla", "Cole", "Dara"];
                foreach (string name in names)
                {
                    Console.WriteLine($"{name} joins the party.");
                }
                """,
                "A breakpoint on line 4 has the condition name == \"Bram\". What happens?",
                ["It never stops, and the program prints all three lines", "It stops on the first name, with a note", "It stops on every name", "The program crashes"],
                0,
                "The condition is worked out three times, and it's false each time, so the program never stops. There's no Bram in the party."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.3.3.e1",
                Tier = ExerciseTier.Core,
                Title = "The first day in debt",
                Prompt = """
                    A conditional breakpoint finds the first moment something goes wrong. Code can find the same moment, which is a good way to check what the debugger showed you. Write the rent program from the Concept: 50 gold, 2 more each day, and 75 rent every 30th day, for up to 365 days. Instead of printing the gold at the end, stop the loop at the first day that ends with less than 0 gold, and print that day and the gold:

                    ```text
                    Day 120 ends with -10 gold.
                    ```
                    """,
                ExpectedOutput = "Day 120 ends with -10 gold.",
                MustContain = ["gold < 0", "break"],
                MustNotContain = ["Day 120", "-10"],
                Hint = "After the rent's if, add another if: when gold < 0, print the line and break out of the loop.",
                Solution = """
                    int gold = 50;
                    for (int day = 1; day <= 365; day++)
                    {
                        gold += 2;
                        if (day % 30 == 0)
                        {
                            gold -= 75;
                        }

                        if (gold < 0)
                        {
                            Console.WriteLine($"Day {day} ends with {gold} gold.");
                            break;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A quest nobody claimed",
                Prompt = """
                    Each quest's gold is shared by the heroes who did it. The program crashes with `DivideByZeroException: Attempted to divide by zero.` partway through. In a table of 300 quests you couldn't tap through to it, so copy it into the Scratchpad and put a breakpoint with the condition `heroes[i] == 0` on the line inside the loop. It stops just before the crash, on the quest nobody has done yet. Make the program say so instead of dividing:

                    ```text
                    Wolves at the mill: 10 gold each
                    The lost ring: 15 gold each
                    Rats in the cellar: 6 gold each
                    The drowned bell: not claimed yet
                    Bandit camp: 10 gold each
                    ```
                    """,
                StarterCode = """
                    string[] quests = ["Wolves at the mill", "The lost ring", "Rats in the cellar", "The drowned bell", "Bandit camp"];
                    int[] gold = [30, 45, 12, 60, 50];
                    int[] heroes = [3, 3, 2, 0, 5];
                    for (int i = 0; i < quests.Length; i++)
                    {
                        Console.WriteLine($"{quests[i]}: {gold[i] / heroes[i]} gold each");
                    }
                    """,
                ExpectedOutput = "Wolves at the mill: 10 gold each\nThe lost ring: 15 gold each\nRats in the cellar: 6 gold each\nThe drowned bell: not claimed yet\nBandit camp: 10 gold each",
                MustContain = ["heroes[i] == 0"],
                Hint = "Inside the loop, an if checks heroes[i] == 0 first and prints not claimed yet; the division goes in its else.",
                Solution = """
                    string[] quests = ["Wolves at the mill", "The lost ring", "Rats in the cellar", "The drowned bell", "Bandit camp"];
                    int[] gold = [30, 45, 12, 60, 50];
                    int[] heroes = [3, 3, 2, 0, 5];
                    for (int i = 0; i < quests.Length; i++)
                    {
                        if (heroes[i] == 0)
                        {
                            Console.WriteLine($"{quests[i]}: not claimed yet");
                        }
                        else
                        {
                            Console.WriteLine($"{quests[i]}: {gold[i] / heroes[i]} gold each");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Where does it stop?",
                Prompt = """
                    Copy this program into the Scratchpad, and put a breakpoint with the condition `torch < 20` on line 4:

                    ```
                    int torch = 60;
                    for (int step = 1; step <= 40; step++)
                    {
                        torch -= step % 5 == 0 ? 4 : 1;
                    }

                    Console.WriteLine($"Torch: {torch}");
                    ```

                    Run it. Then write a program that prints what the Variables list shows for step and torch at the first stop. It's one line, in this shape:

                    ```text
                    step ?, torch ?
                    ```
                    """,
                ExpectedOutput = "step 27, torch 19",
                MustContain = ["Console.WriteLine("],
                Hint = "Every 5 steps burn 1 + 1 + 1 + 1 + 4 = 8, so after 25 steps the torch is at 20, which isn't less than 20. The stop comes before line 4 runs.",
                Solution = """
                    Console.WriteLine("step 27, torch 19");
                    """,
            },
            new Exercise
            {
                Id = "4.3.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Tax every tenth day",
                Prompt = """
                    A merchant earns 5 gold a day and pays 10 in tax on every 10th day: days 10, 20 and so on, up to 100. Starting with 20 gold, this should print:

                    ```text
                    Gold after 100 days: 420
                    ```

                    It prints 430: one tax short. Put a breakpoint with the condition `day == 10` on the line with the if, run it in the Scratchpad, and Step over. Does it go into the block? Then try `day == 3`. Fix the condition in the code.
                    """,
                StarterCode = """
                    int gold = 20;
                    for (int day = 1; day <= 100; day++)
                    {
                        gold += 5;
                        if (day / 10 == 0)
                        {
                            gold -= 10;
                        }
                    }

                    Console.WriteLine($"Gold after 100 days: {gold}");
                    """,
                ExpectedOutput = "Gold after 100 days: 420",
                MustContain = ["%"],
                MustNotContain = ["420"],
                Hint = "day / 10 is 0 for the days 1 to 9, and never again. A day is a 10th day when 10 goes into it with nothing left over.",
                Solution = """
                    int gold = 20;
                    for (int day = 1; day <= 100; day++)
                    {
                        gold += 5;
                        if (day % 10 == 0)
                        {
                            gold -= 10;
                        }
                    }

                    Console.WriteLine($"Gold after 100 days: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "4.3.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: XP with a floor",
                Prompt = """
                    Without looking back, write a record `Quest(string Name, int Level)`, a list of these four quests, and a loop that prints each quest's XP for a hero of level 6, then the total. A quest is worth 100 XP at the hero's level, 20 more for each level above and 20 less for each level below, but never less than 10:

                    - Wolves at the mill, level 2
                    - Rats in the cellar, level 1
                    - The drowned bell, level 7
                    - Bandit camp, level 6

                    ```text
                    Wolves at the mill: 20 XP
                    Rats in the cellar: 10 XP
                    The drowned bell: 120 XP
                    Bandit camp: 100 XP
                    Total: 250 XP
                    ```
                    """,
                ExpectedOutput = "Wolves at the mill: 20 XP\nRats in the cellar: 10 XP\nThe drowned bell: 120 XP\nBandit camp: 100 XP\nTotal: 250 XP",
                MustContain = ["record Quest(string Name, int Level)", "Math.Max(10"],
                MustNotContain = ["20 XP", "250"],
                Hint = "The XP is Math.Max(10, 100 + (quest.Level - heroLevel) * 20). Keep a running total, and print it after the loop.",
                Solution = """
                    List<Quest> quests =
                    [
                        new Quest("Wolves at the mill", 2),
                        new Quest("Rats in the cellar", 1),
                        new Quest("The drowned bell", 7),
                        new Quest("Bandit camp", 6),
                    ];

                    int heroLevel = 6;
                    int total = 0;
                    foreach (Quest quest in quests)
                    {
                        int xp = Math.Max(10, 100 + (quest.Level - heroLevel) * 20);
                        Console.WriteLine($"{quest.Name}: {xp} XP");
                        total += xp;
                    }

                    Console.WriteLine($"Total: {total} XP");

                    record Quest(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "4.3.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The bell's double reward",
                Prompt = """
                    During the festival, the drowned bell quest pays double, so the rewards should come to:

                    ```text
                    Rewards: 257 gold
                    ```

                    It prints `Rewards: 197 gold`, as if the festival never happened. Put a breakpoint with the condition `quest.Name == "The drowned bell"` on the line with the if, run it in the Scratchpad, and Step over. Compare what the Variables list says the name is with the text in the if. Fix it.
                    """,
                StarterCode = """
                    List<Quest> quests =
                    [
                        new Quest("Wolves at the mill", 30),
                        new Quest("The lost ring", 45),
                        new Quest("Rats in the cellar", 12),
                        new Quest("The drowned bell", 60),
                        new Quest("Bandit camp", 50),
                    ];

                    int total = 0;
                    foreach (Quest quest in quests)
                    {
                        int reward = quest.Gold;
                        if (quest.Name == "The Drowned Bell")
                        {
                            reward *= 2;
                        }

                        total += reward;
                    }

                    Console.WriteLine($"Rewards: {total} gold");

                    record Quest(string Name, int Gold);
                    """,
                ExpectedOutput = "Rewards: 257 gold",
                MustNotContain = ["257"],
                Hint = "The breakpoint stops, so the quest is there, but Step over jumps past the block. == on strings compares every character, capitals included (lesson 1.4.9).",
                Solution = """
                    List<Quest> quests =
                    [
                        new Quest("Wolves at the mill", 30),
                        new Quest("The lost ring", 45),
                        new Quest("Rats in the cellar", 12),
                        new Quest("The drowned bell", 60),
                        new Quest("Bandit camp", 50),
                    ];

                    int total = 0;
                    foreach (Quest quest in quests)
                    {
                        int reward = quest.Gold;
                        if (quest.Name == "The drowned bell")
                        {
                            reward *= 2;
                        }

                        total += reward;
                    }

                    Console.WriteLine($"Rewards: {total} gold");

                    record Quest(string Name, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "4.3.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "How many stops?",
                Prompt = """
                    Copy this program into the Scratchpad, and put a breakpoint with the condition `hit > 10` on line 5:

                    ```
                    int health = 50;
                    int[] hits = [8, 12, 5, 20, 9, 14];
                    foreach (int hit in hits)
                    {
                        health -= hit;
                    }

                    Console.WriteLine($"Health: {health}");
                    ```

                    Run it, tapping Continue at each stop. Then write a program that prints how many times it stopped, and the hit and health the Variables list showed at each stop:

                    ```text
                    3 stops
                    hit 12, health 42
                    hit 20, health 25
                    hit 14, health -4
                    ```
                    """,
                ExpectedOutput = "3 stops\nhit 12, health 42\nhit 20, health 25\nhit 14, health -4",
                MustContain = ["Console.WriteLine("],
                Hint = "It stops only for hits over 10, and before line 5 runs, so health hasn't lost that hit yet.",
                Solution = """
                    Console.WriteLine("3 stops");
                    Console.WriteLine("hit 12, health 42");
                    Console.WriteLine("hit 20, health 25");
                    Console.WriteLine("hit 14, health -4");
                    """,
            },
            new Exercise
            {
                Id = "4.3.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The level that never comes",
                Prompt = """
                    A hero needs 100 XP times her level to level up, and the XP she needed is used up when she does. After these ten fights she should be level 4:

                    ```text
                    Level 2!
                    Level 3!
                    Level 4!
                    Level 4, 210 XP
                    ```

                    She stops at level 2. Find the moment it goes wrong with a breakpoint on the line with the if, with a condition that's true whenever she has enough XP for the next level. Step over at the stop, and fix the code.
                    """,
                StarterCode = """
                    int xp = 0;
                    int level = 1;
                    int[] wins = [40, 60, 70, 30, 90, 110, 60, 80, 120, 150];
                    foreach (int gained in wins)
                    {
                        xp += gained;
                        if (xp == level * 100)
                        {
                            xp -= level * 100;
                            level++;
                            Console.WriteLine($"Level {level}!");
                        }
                    }

                    Console.WriteLine($"Level {level}, {xp} XP");
                    """,
                ExpectedOutput = "Level 2!\nLevel 3!\nLevel 4!\nLevel 4, 210 XP",
                MustNotContain = ["xp == level"],
                Hint = "The condition xp >= level * 100 stops twice before anything else happens: after the second fight, where Step over goes into the block, and after the sixth, with xp at 300 and level 2, where it doesn't, because 300 isn't exactly 200.",
                Solution = """
                    int xp = 0;
                    int level = 1;
                    int[] wins = [40, 60, 70, 30, 90, 110, 60, 80, 120, 150];
                    foreach (int gained in wins)
                    {
                        xp += gained;
                        if (xp >= level * 100)
                        {
                            xp -= level * 100;
                            level++;
                            Console.WriteLine($"Level {level}!");
                        }
                    }

                    Console.WriteLine($"Level {level}, {xp} XP");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.3.3.d1",
                Prompt = """
                    The hero drinks a potion every 5th round, healing 10, and takes 3 damage every round. After 20 rounds she should have 20 health, but it prints `Health after 20 rounds: -20`. Put a breakpoint with the condition `round == 5` on the line with the if, and Step over: does she drink? Work out `round % 5` for round 5, and fix it so it prints:

                    ```text
                    Health after 20 rounds: 20
                    ```
                    """,
                BrokenCode = """
                    int health = 40;
                    for (int round = 1; round <= 20; round++)
                    {
                        health -= 3;
                        if (round % 5 == 5)
                        {
                            health += 10;
                        }
                    }

                    Console.WriteLine($"Health after 20 rounds: {health}");
                    """,
                ExpectedOutput = "Health after 20 rounds: 20",
                Hint = "round % 5 is what's left over after dividing by 5, so it's always 0 to 4. What is it on round 5, 10, 15 and 20?",
                Solution = """
                    int health = 40;
                    for (int round = 1; round <= 20; round++)
                    {
                        health -= 3;
                        if (round % 5 == 0)
                        {
                            health += 10;
                        }
                    }

                    Console.WriteLine($"Health after 20 rounds: {health}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a conditional breakpoint?",
                null,
                ["A breakpoint with a condition, which only stops the program when the condition is true", "A breakpoint that only works inside an if", "A breakpoint that changes a variable when it stops", "A breakpoint that stops when the program crashes"],
                0,
                "It stops only when its condition, such as gold < 0, is true at that line. Every other time, the program carries on."),
            new QuizQuestion(
                "A breakpoint inside a loop has the condition gold < 0. When does it stop?",
                null,
                ["Every time the line is reached while gold is below 0", "Only the first time gold goes below 0", "Once, when the loop ends", "Every time round the loop"],
                0,
                "The condition is worked out each time the line is reached, so it stops whenever it's true, not just the first time."),
            new QuizQuestion(
                "You meant the condition day == 200 but typed day = 200. What happens?",
                null,
                ["It stops the first time the line is reached, with a note saying the condition couldn't be worked out", "It sets day to 200", "It stops on day 200 anyway", "Sharpen refuses to run the program"],
                0,
                "A condition can't change a variable. When it can't be worked out, the program stops, and the note explains why."),
            new QuizQuestion(
                "Where should a condition about a loop's counter go?",
                null,
                ["On a line inside the loop's block", "On the line with for", "On the line after the loop", "On the first line of the program"],
                0,
                "The line with for runs once, as the loop starts. Lines inside the block run on every trip, so the condition is checked every trip."),
            new QuizQuestion(
                "The program ran to the end without stopping at your conditional breakpoint. What does that tell you?",
                null,
                ["The condition was never true when that line ran, or the line never ran", "The debugger is switched off", "The condition had a typo", "The program has a compile error"],
                0,
                "A condition with a typo would have stopped the program with a note. Not stopping at all means it was never true on that line, which is a clue in itself."),
        ],
        RecapCards =
        [
            new RecapCard("4.3.3.c1", "What is a conditional breakpoint?", "A breakpoint with a condition, such as i == 7, that only stops the program when the condition is true."),
            new RecapCard("4.3.3.c2", "How do you set a conditional breakpoint on a phone?", "Put the cursor on the line, tap the file's name at the top, choose Breakpoint with a condition, type the condition and tap Save. The line number shows a ring with a dot."),
            new RecapCard("4.3.3.c3", "What happens when a breakpoint's condition can't be worked out?", "The program stops anyway, with a note under the line saying why, such as \"There's no variable called gold here.\""),
            new RecapCard("4.3.3.c4", "Which kind of condition finds the moment a bug happens?", "One that says what wrong looks like, such as gold < 0, so the program stops the first time it's true."),
        ],
    };

    private static LessonContent TheCallStackHowYouGotHere() => new()
    {
        LessonId = "4.3.4",
        Concept = """
            When the program stops at a breakpoint, the debugger shows where it is. It also shows how it got there. Under Watch is a section called Call stack: the methods that are running at that moment, newest first, each with the line it has reached. It's the **call stack** from lesson 1.14.3, shown live, while you can still read every value.

            **Why you'd want it.** In a real game, TakeDamage is called from everywhere: swords, arrows, traps, poison, falls. A breakpoint inside it stops for all of them. When one call does something wrong, the question is which one, and from where. The call stack answers that at a glance.

            Think of a parcel's tracking history. The parcel is on your doorstep: that's where it stopped. The history lists every depot it went through on the way, newest first, back to where it was sent from.

            **A program to try:**

            ```
            Hero ayla = new Hero(40, 8);
            Trap darts = new Trap(6);
            Trap blade = new Trap(14);
            darts.Spring(ayla);
            blade.Spring(ayla);
            Console.WriteLine($"Ayla has {ayla.Health} health.");

            class Trap(int damage)
            {
                public void Spring(Hero hero)
                {
                    hero.TakeDamage(damage - hero.Armour);
                }
            }

            class Hero(int health, int armour)
            {
                public int Health { get; private set; } = health;
                public int Armour { get; } = armour;

                public void TakeDamage(int amount)
                {
                    Health -= amount;
                }
            }
            ```

            ```text
            Ayla has 36 health.
            ```

            Ayla's armour should stop the darts completely and turn 8 of the blade's 14, so she should end on 34. Instead, the darts heal her. Put a breakpoint on line 23, `Health -= amount;`, and run it. At the first stop, the Call stack reads:

            ```text
            Hero.TakeDamage          Program.cs, line 23
            Trap.Spring              Program.cs, line 12
            top-level statements     Program.cs, line 4
            ```

            **Reading it, from the top:**

            1. The top line is where the program stopped: in Hero's TakeDamage, at line 23. It's highlighted.
            2. The next line is the method that called it, Trap's Spring, and the line it's waiting on: line 12, the call.
            3. The bottom line is where everything started: your top-level statements, waiting on line 4, `darts.Spring(ayla);`. So this call came from the darts.

            The Variables list shows amount is -2, and taking away -2 adds 2. The bad value was made on line 12, one line down the stack, so that's where the fix goes: `Math.Max(0, damage - hero.Armour)`.

            On a PC, click a line of the call stack and the editor opens at that line, so you see the very call. On a phone, read the line number and find it in your code.

            **Names in the call stack.** Each method goes by the name you wrote:

            - `Hero.TakeDamage`: a method of a class, after the class's name.
            - `new Hero`: a constructor.
            - `Hero.Health`: a property's get or set, when it has a body with statements in it.
            - `Roll`: a method written among the top-level statements, by its name alone.
            - `lambda in Hero.Attack`: a lambda, named after the method it's written in.
            - `top-level statements`: the start of your program.

            .NET's own methods, such as List's and LINQ's, are left out. If LINQ calls your lambda, you see the lambda and the line of yours that started LINQ off, and nothing in between.

            **The rules:**

            1. Read down from the top: where it stopped, who called it and from which line, and so on back to the start.
            2. Every line below the top is a method that's waiting, at the line of its call.
            3. The Variables list is always the top method's. To see a caller's variables, put a breakpoint on the line the call stack shows for it, and run again.
            4. For a method called from many places, stop inside it, with a condition if you can, and read the second line to see which caller it is.
            5. Recursion shows the same method more than once: one line for each call that's running (lesson 1.14.3).

            **Common mistakes:**

            - Reading the bottom line as where it stopped. The top is the newest.
            - Expecting the caller's variables in the Variables list.
            - Fixing the method at the top when the bad value came from a caller further down.
            - Clicking a line on a PC and expecting the Variables list to change. Clicking opens that line in the editor; the program is still stopped where it was.
            """,
        UnderTheHood = """
            **Where it comes from.** .NET can list the methods running on a thread at any moment: the same list a stack trace is made from (lesson 4.1.10). At a stop, Sharpen reads it, keeps only your program's methods, and turns the names the compiler makes up, such as `<Main>$` for the top-level statements and `<<Main>$>g__Roll|0_0` for a method among them, back into the names you wrote. The lines come from the record the compiler keeps of where each statement starts.

            **Call stack or stack trace?** They're the same list, at different moments. A stack trace is written when an exception is thrown, and Sharpen's has no line numbers. The call stack is shown at every stop, with the lines, while the program waits and every value can still be read. When a crash names a method, a breakpoint in that method, run again, gives you the call stack and the values.

            **Stepping moves the stack.** Step into a call (lesson 1.6.3), and a new line goes on top. Step out, and the top line comes off: the method finishes, and the program stops at the next line that runs, back in the caller if it has more to do.

            **In other tools.** Every debugger on a PC, Visual Studio's included, has a Call Stack window that reads like this one, and so does the code editor you'll debug Unity games with (unit 5.1).
            """,
        Examples =
        [
            new WorkedExample(
                "Who healed Ayla?",
                """
                Hero ayla = new Hero(40, 8);
                Trap darts = new Trap(6);
                Trap blade = new Trap(14);
                darts.Spring(ayla);
                blade.Spring(ayla);
                Console.WriteLine($"Ayla has {ayla.Health} health.");

                class Trap(int damage)
                {
                    public void Spring(Hero hero)
                    {
                        hero.TakeDamage(damage - hero.Armour);
                    }
                }

                class Hero(int health, int armour)
                {
                    public int Health { get; private set; } = health;
                    public int Armour { get; } = armour;

                    public void TakeDamage(int amount)
                    {
                        Health -= amount;
                    }
                }
                """,
                """
                This prints `Ayla has 36 health.`, and it should be 34.

                The program from the Concept. With a breakpoint on line 23, it stops twice. The first stop's call stack ends `top-level statements, line 4`: the darts, with amount -2. Tap Continue, and the second stop's call stack ends at line 5: the blade, with amount 6, which is right.

                The same method, the same line, two different routes, told apart by the bottom line. The bad amount was worked out on line 12, in Spring, so the fix goes there: `hero.TakeDamage(Math.Max(0, damage - hero.Armour));`.

                **Try this:** give the breakpoint the condition `amount < 0` (lesson 4.3.3). Now it stops once, for the darts, and the call stack points straight at the culprit.
                """),
            new WorkedExample(
                "A constructor and a property",
                """
                Hero bram = new Hero("Bram", 30);
                bram.Health = 45;
                Console.WriteLine($"{bram.Name}: {bram.Health}");

                class Hero
                {
                    private int _health;

                    public Hero(string name, int health)
                    {
                        Name = name;
                        Health = health;
                    }

                    public string Name { get; }

                    public int Health
                    {
                        get => _health;
                        set
                        {
                            _health = Math.Clamp(value, 0, 40);
                        }
                    }
                }
                """,
                """
                This prints `Bram: 40`: the setter keeps health between 0 and 40.

                Put a breakpoint on line 22, inside Health's set. It stops twice, and the call stacks show the two ways in:

                ```text
                Hero.Health              Program.cs, line 22
                new Hero                 Program.cs, line 12
                top-level statements     Program.cs, line 1
                ```

                ```text
                Hero.Health              Program.cs, line 22
                top-level statements     Program.cs, line 2
                ```

                The first time, the constructor sets Health, so `new Hero` is under the setter, and value is 30. The second time, line 2 sets it directly, and value is 45.

                **Try this:** put another breakpoint on line 11, in the constructor, and run it again. The first stop is there now, and its call stack is just `new Hero`, line 11, over `top-level statements`, line 1.
                """),
            new WorkedExample(
                "A lambda in the stack",
                """
                List<int> levels = [3, 7, 2];
                int total = levels.Select(level => Reward(level)).Sum();
                Console.WriteLine($"Rewards: {total}");

                int Reward(int level)
                {
                    return level * 10;
                }
                """,
                """
                This prints `Rewards: 120`.

                Put a breakpoint on line 7, inside Reward. It stops three times, once for each level, and each time the call stack reads:

                ```text
                Reward                             Program.cs, line 7
                lambda in top-level statements     Program.cs, line 2
                top-level statements               Program.cs, line 2
                ```

                Reward was called by the lambda, `level => Reward(level)`, which is written in the top-level statements. The lambda was called by LINQ's Select, as Sum asked for each value, but LINQ's methods are .NET's own, so they're left out. What's left is your code: the lambda, and line 2, which started it all.

                **Try this:** give the breakpoint the condition `level == 7`. It stops once, and the Variables list shows level 7.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Total(3));

                int Total(int count) => Twice(count) + 1;

                int Twice(int number)
                {
                    return number * 2;
                }
                """,
                "A breakpoint is on line 7. When it stops, what does the call stack show, from the top?",
                ["Twice, then Total, then top-level statements", "top-level statements, then Total, then Twice", "Twice, then top-level statements", "Total, then Twice, then top-level statements"],
                0,
                "The newest call is on top: Twice, where it stopped. Total called Twice, and the top-level statements called Total."),
            new PredictQuestion(
                """
                Shop shop = new Shop();
                int gold = 50;
                gold -= shop.Price("rope", 3);
                Console.WriteLine(gold);

                class Shop
                {
                    public int Price(string item, int count)
                    {
                        int each = item == "rope" ? 2 : 5;
                        return each * count;
                    }
                }
                """,
                "Stopped at a breakpoint on line 11, which variables does the Variables list show?",
                ["item, count and each: Price's own", "gold, from the top-level statements", "item, count, each and gold", "None, until you tap Step out"],
                0,
                "The Variables list is the top method's, and the top is Price. gold belongs to the top-level statements, one line down the call stack. Step out to see it."),
            new PredictQuestion(
                """
                Dive(2);

                void Dive(int depth)
                {
                    if (depth > 0)
                    {
                        Dive(depth - 1);
                    }
                    else
                    {
                        Console.WriteLine("The bottom of the well.");
                    }
                }
                """,
                "A breakpoint is on line 11. How many lines does the call stack have when it stops?",
                ["4", "2", "3", "1"],
                0,
                "Dive(2) called Dive(1), which called Dive(0), and all three are running: Dive at line 11, Dive at line 7, Dive at line 7, and the top-level statements at line 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.3.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Read the call stack",
                Prompt = """
                    Copy this program into the Scratchpad, put a breakpoint on line 21, and run it:

                    ```
                    Journal journal = new Journal();
                    journal.TurnIn("Z01-Q003");

                    class Journal
                    {
                        private readonly Ledger _ledger = new Ledger();

                        public void TurnIn(string id)
                        {
                            Console.WriteLine($"Turning in {id}.");
                            _ledger.Pay(25);
                        }
                    }

                    class Ledger
                    {
                        public int Gold { get; private set; }

                        public void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    ```

                    Write a program that prints the call stack at the stop, from the top, one method a line, each with the line it has reached:

                    ```text
                    ?, line ?
                    ?, line ?
                    ?, line ?
                    ```
                    """,
                ExpectedOutput = "Ledger.Pay, line 21\nJournal.TurnIn, line 11\ntop-level statements, line 2",
                MustContain = ["Console.WriteLine("],
                Hint = "The top is where it stopped. Each line under it is the method that made the call, at the line of the call. A method of a class is named after its class.",
                Solution = """
                    Console.WriteLine("Ledger.Pay, line 21");
                    Console.WriteLine("Journal.TurnIn, line 11");
                    Console.WriteLine("top-level statements, line 2");
                    """,
            },
            new Exercise
            {
                Id = "4.3.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Paid twice",
                Prompt = """
                    Turning in the miller's quest pays 25 gold, and the journal is the one place that pays quest rewards. The player gets 50. Put a breakpoint on the line in Pay that adds the gold, and run it in the Scratchpad: it stops twice. Read the call stack at each stop to see the two routes, take out the payment that shouldn't be there, and remove anything it leaves unused, so it prints:

                    ```text
                    Quest done: The miller's lost dog
                    Gold: 25
                    ```
                    """,
                StarterCode = """
                    Ledger ledger = new Ledger();
                    Journal journal = new Journal(ledger);
                    QuestGiver miller = new QuestGiver(ledger, journal);
                    miller.TurnIn("The miller's lost dog", 25);
                    Console.WriteLine($"Gold: {ledger.Gold}");

                    class QuestGiver(Ledger ledger, Journal journal)
                    {
                        public void TurnIn(string quest, int reward)
                        {
                            ledger.Pay(reward);
                            journal.Complete(quest, reward);
                        }
                    }

                    class Journal(Ledger ledger)
                    {
                        public void Complete(string quest, int reward)
                        {
                            Console.WriteLine($"Quest done: {quest}");
                            ledger.Pay(reward);
                        }
                    }

                    class Ledger
                    {
                        public int Gold { get; private set; }

                        public void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Quest done: The miller's lost dog\nGold: 25",
                MustContain = ["journal.Complete(quest, reward);"],
                Hint = "The first stop's second line is QuestGiver.TurnIn; the second stop's is Journal.Complete. Only the journal pays, so TurnIn's own Pay goes, and with it the ledger QuestGiver no longer needs.",
                Solution = """
                    Ledger ledger = new Ledger();
                    Journal journal = new Journal(ledger);
                    QuestGiver miller = new QuestGiver(journal);
                    miller.TurnIn("The miller's lost dog", 25);
                    Console.WriteLine($"Gold: {ledger.Gold}");

                    class QuestGiver(Journal journal)
                    {
                        public void TurnIn(string quest, int reward)
                        {
                            journal.Complete(quest, reward);
                        }
                    }

                    class Journal(Ledger ledger)
                    {
                        public void Complete(string quest, int reward)
                        {
                            Console.WriteLine($"Quest done: {quest}");
                            ledger.Pay(reward);
                        }
                    }

                    class Ledger
                    {
                        public int Gold { get; private set; }

                        public void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Build this call stack",
                Prompt = """
                    Write a program with a class `Room`, whose primary constructor takes its name, and a class `Chest`. Room has a private readonly Chest made with new, and a method `void Search()` that prints `You search the vault.` (with its own name) and then calls the chest's `void Open()`, which prints `The chest opens.`. The top-level statements make a room called vault and search it.

                    With a breakpoint on the line that prints `The chest opens.`, the call stack would read `Chest.Open`, then `Room.Search`, then `top-level statements`. It prints:

                    ```text
                    You search the vault.
                    The chest opens.
                    ```
                    """,
                ExpectedOutput = "You search the vault.\nThe chest opens.",
                MustContain = ["class Room", "class Chest", "void Search()", "void Open()"],
                MustNotContain = ["the vault."],
                Hint = "Room(string name) holds private readonly Chest _chest = new Chest();. Search prints with {name}, then calls _chest.Open().",
                Solution = """
                    Room vault = new Room("vault");
                    vault.Search();

                    class Room(string name)
                    {
                        private readonly Chest _chest = new Chest();

                        public void Search()
                        {
                            Console.WriteLine($"You search the {name}.");
                            _chest.Open();
                        }
                    }

                    class Chest
                    {
                        public void Open()
                        {
                            Console.WriteLine("The chest opens.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Born with no health",
                Prompt = """
                    Ayla is made with 30 health out of 50, but the first line says `Ayla: 0/50`. Put a breakpoint on the line inside Health's set, and run it in the Scratchpad. At the first stop, read the call stack: who is setting Health? Then look at MaxHealth in the Variables list. Fix the constructor so it prints:

                    ```text
                    Ayla: 30/50
                    Ayla: 45/50
                    ```
                    """,
                StarterCode = """
                    Hero ayla = new Hero(30, 50);
                    Console.WriteLine($"Ayla: {ayla.Health}/{ayla.MaxHealth}");
                    ayla.Health = 45;
                    Console.WriteLine($"Ayla: {ayla.Health}/{ayla.MaxHealth}");

                    class Hero
                    {
                        private int _health;

                        public Hero(int health, int maxHealth)
                        {
                            Health = health;
                            MaxHealth = maxHealth;
                        }

                        public int MaxHealth { get; }

                        public int Health
                        {
                            get => _health;
                            set
                            {
                                _health = Math.Clamp(value, 0, MaxHealth);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 30/50\nAyla: 45/50",
                MustContain = ["Math.Clamp(value, 0, MaxHealth)"],
                Hint = "The first stop's call stack has new Hero under Hero.Health, and MaxHealth is still 0 there, so 30 is clamped to 0. Which line of the constructor has to come first?",
                Solution = """
                    Hero ayla = new Hero(30, 50);
                    Console.WriteLine($"Ayla: {ayla.Health}/{ayla.MaxHealth}");
                    ayla.Health = 45;
                    Console.WriteLine($"Ayla: {ayla.Health}/{ayla.MaxHealth}");

                    class Hero
                    {
                        private int _health;

                        public Hero(int health, int maxHealth)
                        {
                            MaxHealth = maxHealth;
                            Health = health;
                        }

                        public int MaxHealth { get; }

                        public int Health
                        {
                            get => _health;
                            set
                            {
                                _health = Math.Clamp(value, 0, MaxHealth);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the traps",
                Prompt = """
                    Without looking back, write the traps program from the Concept, with the bug fixed. A class `Trap` with a primary constructor taking its damage, and a method `void Spring(Hero hero)`; a class `Hero` with a primary constructor taking health and armour, a `Health` property that only the class can set, a read-only `Armour` property, and `void TakeDamage(int amount)`. Spring takes the hero's armour off its damage, but never below 0. Make Ayla with 40 health and 8 armour, spring darts of 6 and a blade of 14 on her, and print:

                    ```text
                    Ayla has 34 health.
                    ```
                    """,
                ExpectedOutput = "Ayla has 34 health.",
                MustContain = ["class Trap", "class Hero", "void Spring(Hero hero)", "void TakeDamage(int amount)", "Math.Max(0,"],
                MustNotContain = ["34"],
                Hint = "Spring is one line: hero.TakeDamage(Math.Max(0, damage - hero.Armour));. TakeDamage takes amount off Health.",
                Solution = """
                    Hero ayla = new Hero(40, 8);
                    Trap darts = new Trap(6);
                    Trap blade = new Trap(14);
                    darts.Spring(ayla);
                    blade.Spring(ayla);
                    Console.WriteLine($"Ayla has {ayla.Health} health.");

                    class Trap(int damage)
                    {
                        public void Spring(Hero hero)
                        {
                            hero.TakeDamage(Math.Max(0, damage - hero.Armour));
                        }
                    }

                    class Hero(int health, int armour)
                    {
                        public int Health { get; private set; } = health;
                        public int Armour { get; } = armour;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two calls down",
                Prompt = """
                    A fall hurts by the cliff's height take away the climber's roll. Dara falls from a 12-metre cliff with a roll of 5, so she should lose 7 health, then climb it with a roll of 15. It should print:

                    ```text
                    Dara reaches the top.
                    Dara has 23 health.
                    ```

                    It prints `Dara has 37 health.` at the end. Put a breakpoint with the condition `amount < 0` in TakeDamage, and run it in the Scratchpad. The call stack has three of your methods above the top-level statements. Fall's line does the sum, so put a breakpoint on that line and run it again: the Variables list shows what Climb handed Fall. Fix it where the mistake is.
                    """,
                StarterCode = """
                    Hero dara = new Hero(30);
                    Cliff cliff = new Cliff(12);
                    cliff.Climb(dara, 5);
                    cliff.Climb(dara, 15);
                    Console.WriteLine($"Dara has {dara.Health} health.");

                    class Cliff(int height)
                    {
                        public void Climb(Hero hero, int roll)
                        {
                            if (roll < height)
                            {
                                Fall(hero, roll, height);
                            }
                            else
                            {
                                Console.WriteLine("Dara reaches the top.");
                            }
                        }

                        private void Fall(Hero hero, int drop, int roll)
                        {
                            hero.TakeDamage(drop - roll);
                        }
                    }

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                        }
                    }
                    """,
                ExpectedOutput = "Dara reaches the top.\nDara has 23 health.",
                MustContain = ["Fall(hero, height, roll)", "drop - roll"],
                Hint = "At Fall's line, drop is 5 and roll is 12. Fall does the right sum with what it's given, but Climb handed the two numbers over the wrong way round.",
                Solution = """
                    Hero dara = new Hero(30);
                    Cliff cliff = new Cliff(12);
                    cliff.Climb(dara, 5);
                    cliff.Climb(dara, 15);
                    Console.WriteLine($"Dara has {dara.Health} health.");

                    class Cliff(int height)
                    {
                        public void Climb(Hero hero, int roll)
                        {
                            if (roll < height)
                            {
                                Fall(hero, height, roll);
                            }
                            else
                            {
                                Console.WriteLine("Dara reaches the top.");
                            }
                        }

                        private void Fall(Hero hero, int drop, int roll)
                        {
                            hero.TakeDamage(drop - roll);
                        }
                    }

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two stops, two stacks",
                Prompt = """
                    Copy this program into the Scratchpad, put a breakpoint on line 10, and run it, tapping Continue at the first stop:

                    ```
                    int gold = 100;
                    gold = Pay(gold, 30);
                    gold = Buy(gold, 2);
                    Console.WriteLine(gold);

                    int Buy(int purse, int count) => Pay(purse, count * 15);

                    int Pay(int purse, int price)
                    {
                        return purse - price;
                    }
                    ```

                    Write a program that prints the call stack at each stop, from the top, on one line each:

                    ```text
                    Stop 1: ? line ?, ? line ?
                    Stop 2: ? line ?, ? line ?, ? line ?
                    ```
                    """,
                ExpectedOutput = "Stop 1: Pay line 10, top-level statements line 2\nStop 2: Pay line 10, Buy line 6, top-level statements line 3",
                MustContain = ["Console.WriteLine("],
                Hint = "Methods among the top-level statements go by their names alone. The second time, Pay was called by Buy, and Buy by line 3.",
                Solution = """
                    Console.WriteLine("Stop 1: Pay line 10, top-level statements line 2");
                    Console.WriteLine("Stop 2: Pay line 10, Buy line 6, top-level statements line 3");
                    """,
            },
            new Exercise
            {
                Id = "4.3.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The chain that finishes itself",
                Prompt = """
                    Finishing a quest in a chain should open the next one, not finish it too. After finishing Z01-Q001, it should print:

                    ```text
                    Done: Z01-Q001
                    Open: Z01-Q002
                    ```

                    It finishes the whole chain at once. Put a breakpoint on the line that adds to done, and run it in the Scratchpad. At the second stop, the call stack shows Complete twice: a method that calls itself, where nothing should. Fix it.
                    """,
                StarterCode = """
                    Dictionary<string, string> next = new()
                    {
                        ["Z01-Q001"] = "Z01-Q002",
                        ["Z01-Q002"] = "Z01-Q003",
                    };
                    List<string> done = [];
                    List<string> open = ["Z01-Q001"];

                    Complete("Z01-Q001");
                    Console.WriteLine($"Done: {string.Join(", ", done)}");
                    Console.WriteLine($"Open: {string.Join(", ", open)}");

                    void Complete(string id)
                    {
                        open.Remove(id);
                        done.Add(id);
                        if (next.TryGetValue(id, out string? following))
                        {
                            Complete(following);
                        }
                    }
                    """,
                ExpectedOutput = "Done: Z01-Q001\nOpen: Z01-Q002",
                MustContain = ["open.Add(following)"],
                MustNotContain = ["Complete(following)"],
                Hint = "The second line of the call stack is Complete, at the line that calls Complete again. The next quest in the chain should go into open, not be completed.",
                Solution = """
                    Dictionary<string, string> next = new()
                    {
                        ["Z01-Q001"] = "Z01-Q002",
                        ["Z01-Q002"] = "Z01-Q003",
                    };
                    List<string> done = [];
                    List<string> open = ["Z01-Q001"];

                    Complete("Z01-Q001");
                    Console.WriteLine($"Done: {string.Join(", ", done)}");
                    Console.WriteLine($"Open: {string.Join(", ", open)}");

                    void Complete(string id)
                    {
                        open.Remove(id);
                        done.Add(id);
                        if (next.TryGetValue(id, out string? following))
                        {
                            open.Add(following);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.3.4.d1",
                Prompt = """
                    A ward turns 5 of every hit, so a hit of 3 should do nothing at all. Cole should end with 21 health, but the program prints `Cole has 23 health.` Put a breakpoint with the condition `amount < 0` in TakeDamage, read the call stack to see which method sent the amount and from which line, and fix it there, so it prints:

                    ```text
                    Cole has 21 health.
                    ```
                    """,
                BrokenCode = """
                    Hero cole = new Hero(25);
                    Ward ward = new Ward(5);
                    ward.Block(cole, 9);
                    ward.Block(cole, 3);
                    Console.WriteLine($"Cole has {cole.Health} health.");

                    class Ward(int strength)
                    {
                        public void Block(Hero hero, int hit)
                        {
                            hero.TakeDamage(hit - strength);
                        }
                    }

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                        }
                    }
                    """,
                ExpectedOutput = "Cole has 21 health.",
                Hint = "The second line of the call stack is Ward.Block: 3 − 5 is -2, and taking away -2 adds 2. A ward can stop a hit, but it can't turn it into healing.",
                Solution = """
                    Hero cole = new Hero(25);
                    Ward ward = new Ward(5);
                    ward.Block(cole, 9);
                    ward.Block(cole, 3);
                    Console.WriteLine($"Cole has {cole.Health} health.");

                    class Ward(int strength)
                    {
                        public void Block(Hero hero, int hit)
                        {
                            hero.TakeDamage(Math.Max(0, hit - strength));
                        }
                    }

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount)
                        {
                            Health -= amount;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In the Call stack, which line is where the program stopped?",
                null,
                ["The top one, which is highlighted", "The bottom one", "The longest one", "The one with the lowest line number"],
                0,
                "The call stack is newest first. The top line is the method the program stopped in; the bottom is where the program started."),
            new QuizQuestion(
                "What does the second line of the call stack tell you?",
                null,
                ["Which method called the one that stopped, and the line of that call", "The line the program will run next", "The method that will run after this one", "Where the program started"],
                0,
                "Each line under the top is a method that's waiting for the one above it, shown at the line where it made the call."),
            new QuizQuestion(
                "Stopped inside a method, why doesn't the Variables list show the variables of the method that called it?",
                null,
                ["It always shows the top method's: the one the program stopped in", "The caller has no variables", "Only the top-level statements' variables are ever shown", "The caller's variables are deleted when it makes a call"],
                0,
                "The caller's variables are still there, waiting, but the list shows the top method's. To see the caller's, put a breakpoint on the line the call stack shows for it, and run again."),
            new QuizQuestion(
                "On a PC, what happens when you click a line in the call stack?",
                null,
                ["The editor opens at that line", "The program goes back to that line", "The Variables list changes to that method's", "That method is run again"],
                0,
                "Clicking shows you the line in the code. The program stays stopped where it was, and the Variables list stays the top method's."),
            new QuizQuestion(
                "How is a lambda shown in the call stack?",
                null,
                ["As lambda in, then the method it's written in", "By the name the compiler gives it", "It isn't shown at all", "As LINQ"],
                0,
                "Sharpen names it after the method it's written in, such as lambda in top-level statements, and leaves out .NET's own methods, such as LINQ's."),
        ],
        RecapCards =
        [
            new RecapCard("4.3.4.c1", "Where is the call stack in Sharpen's debugger?", "In the debugger, under Watch: the methods running at the stop, newest first, each with the line it has reached."),
            new RecapCard("4.3.4.c2", "What does each line below the top of the call stack show?", "A method that's waiting, at the line where it called the method above it."),
            new RecapCard("4.3.4.c3", "How do you find which caller sent a bad value?", "Stop inside the method when the value is bad, with a conditional breakpoint, and read the second line of the call stack."),
            new RecapCard("4.3.4.c4", "How is the call stack different from a stack trace?", "A stack trace is written down when an exception is thrown. The call stack is shown at every stop, with line numbers, while you can still read the values."),
        ],
    };

    private static LessonContent WatchesKeepingAnEyeOnValues() => new()
    {
        LessonId = "4.3.5",
        Concept = """
            The Variables list shows what's stored: every variable at the stop. Often what you want to know isn't stored anywhere. Will this purchase leave the purse below 0? How many quests are open? What's the last line of the journal? You could work it out in your head at every stop, or the debugger can.

            A **watch expression** is code the debugger works out again at every stop, such as `hero.Health * 2`, so you can keep an eye on it. It's often just called a **watch**, the word from lesson 1.6.4: there you watched a variable, and now you can watch anything you can write.

            **Why you'd want it.** At the 40th stop of a loop, you don't want to read a dozen variables and do sums. You want one line that says `gold - price` is -1.

            Think of a car's dashboard. Nothing in the engine stores "miles left in the tank". The dashboard works it out from the fuel and how fast it's going, and shows it to you, always up to date.

            **A program to try:**

            ```
            Dictionary<string, int> prices = new()
            {
                ["rope"] = 3,
                ["lantern"] = 12,
                ["potion"] = 8,
            };

            int gold = 30;
            List<string> bag = [];
            string[] wanted = ["rope", "lantern", "potion", "potion"];
            foreach (string item in wanted)
            {
                if (gold >= prices[item])
                {
                    gold -= prices[item];
                    bag.Add(item);
                }
            }

            Console.WriteLine($"Bag: {string.Join(", ", bag)}. Gold: {gold}.");
            ```

            ```text
            Bag: rope, lantern, potion. Gold: 7.
            ```

            **Adding a watch:**

            1. In the Scratchpad, put a breakpoint on line 13, the line with the if, and run it.
            2. At the stop, find Watch in the debugger, under Variables. Type `gold - prices[item]` into the box that says Add a watch, like hero.Health, and tap Add. Pressing Enter adds it too.
            3. The watch appears with its value: 27, what buying the rope would leave.
            4. Tap Continue. At each stop the watch is worked out again: 15, then 7, then -1 for the second potion, the one you can't afford.

            Add a second watch, `bag.Count`, and the two sit side by side: what the next purchase would leave, and how much is in the bag. The × beside a watch stops watching it.

            **What a watch can use:**

            - Variables, and fields and properties, private ones included: `hero.Health`, `_items`.
            - Indexes: `party[1]`, `prices["rope"]`, `bag[bag.Count - 1]` for the last item.
            - Method calls: `name.ToUpper()`, `Math.Max(a, b)`, `hero.IsAlive()`.
            - Operators: sums, comparisons, `&&`, `||`, `!`, `? :`, `??` and `?.`, and casts such as `(int)`.

            **What it can't:**

            - Use lambdas, or extension methods such as LINQ's. `bag.Count()`, with brackets, shows `List has no method Count that takes 0 arguments like those. A watch can't use extension methods, such as LINQ's.` Use the Count property, without brackets.
            - Change anything. `gold++` or `gold = 5` shows `A watch can't change a variable.`

            **When it can't be worked out.** At a stop where a watch makes no sense, it shows why instead of a value: `There's no variable called gold here.` in a method with no gold, or `hero is null, so it has no Name.` That's a clue too: it says where you are, and what's missing.

            **Watches stay.** They belong to the project, and stay while Sharpen is open, through every run and every stop. They're only worked out at a stop, so you still need a breakpoint.

            **A watch runs code.** A watch that calls a method runs it for real, at every stop. Watch `bag.TakeTorch()`, and a torch leaves the bag every time the program stops. Watch only things that change nothing: properties, and methods that only answer a question.

            **Common mistakes:**

            - LINQ in a watch, such as `quests.Count()`. Use properties, indexes and the collection's own methods.
            - Watching a variable from another method. It shows that there's no such variable until the program stops where it is.
            - A watch that calls a method that changes something, so the program behaves differently while you watch it.
            - Ten watches at once. Watch the one or two values that test your hypothesis (lesson 4.3.1).
            """,
        UnderTheHood = """
            **Worked out, not compiled.** A watch is read as C#, but nothing is compiled. The debugger takes your program's objects as they are and applies C#'s rules: it finds a variable by its name, a property by asking the object, and a method by its name and arguments. An extension method, such as LINQ's Count(), isn't the list's own: the compiler finds it in another class, and without the compiler the debugger can't. A breakpoint's condition (lesson 4.3.3) is worked out the same way. A condition is just a watch that has to give true or false.

            **Shown the debugger's way.** A watch's value is written as in the Variables list: text in quotes, a list by its first five items, a record by its own ToString, and an object of your own by its fields.

            **Exceptions in a watch.** If a property or method a watch calls throws an exception, the watch shows `It threw`, with the exception's class and message, and your program carries on unharmed.

            **On a PC.** Visual Studio's Watch window does the same job, and it compiles what you type, so it can do more, lambdas and LINQ included. In any tool, the habit is the same: watch the value that answers your question.
            """,
        Examples =
        [
            new WorkedExample(
                "Watching the next purchase",
                """
                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 3,
                    ["lantern"] = 12,
                    ["potion"] = 8,
                };

                int gold = 30;
                List<string> bag = [];
                string[] wanted = ["rope", "lantern", "potion", "potion"];
                foreach (string item in wanted)
                {
                    if (gold >= prices[item])
                    {
                        gold -= prices[item];
                        bag.Add(item);
                    }
                }

                Console.WriteLine($"Bag: {string.Join(", ", bag)}. Gold: {gold}.");
                """,
                """
                This prints `Bag: rope, lantern, potion. Gold: 7.`

                The program from the Concept. With a breakpoint on line 13 and the watches `gold - prices[item]` and `bag.Count`, the four stops show:

                ```text
                gold - prices[item]   27    bag.Count   0
                gold - prices[item]   15    bag.Count   1
                gold - prices[item]   7     bag.Count   2
                gold - prices[item]   -1    bag.Count   3
                ```

                The last stop says it all at once: the second potion would leave -1, so the if says no, and the bag stays at 3.

                **Try this:** add the watch `bag[bag.Count - 1]`. At the first stop it shows why it can't be worked out, because the bag is empty; from the second, it shows the last thing bought, in quotes.
                """),
            new WorkedExample(
                "Private fields and a method",
                """
                Bag bag = new Bag(3);
                string[] finds = ["rope", "torch", "map", "coin"];
                foreach (string find in finds)
                {
                    bag.Add(find);
                }

                Console.WriteLine(bag.Describe());

                class Bag(int slots)
                {
                    private readonly List<string> _items = [];

                    public bool IsFull() => _items.Count >= slots;

                    public void Add(string item)
                    {
                        if (IsFull())
                        {
                            Console.WriteLine($"No room for the {item}.");
                            return;
                        }

                        _items.Add(item);
                    }

                    public string Describe() => $"In the bag: {string.Join(", ", _items)}";
                }
                """,
                """
                This prints:

                ```text
                No room for the coin.
                In the bag: rope, torch, map
                ```

                Put a breakpoint on line 18, inside Add, and watch `_items.Count`, `IsFull()` and `_items`. A watch stopped in a method of Bag can use Bag's own members by name, private ones included, just as the method's code can.

                At the four stops, `_items.Count` goes 0, 1, 2 and 3, and `IsFull()` is false, false, false and then true, for the coin. `_items` shows the list itself: `["rope", "torch", "map"]` at the last stop. IsFull only answers a question, so it's safe to watch.

                **Try this:** add the watch `find`. It shows `There's no variable called find here.`: find belongs to the loop at the top, and the program is stopped inside Add, where the same text is called item.
                """),
            new WorkedExample(
                "A watch that changes the program",
                """
                LoadedDice dice = new LoadedDice([4, 6, 1, 3]);
                for (int turn = 1; turn <= 2; turn++)
                {
                    int roll = dice.Roll();
                    Console.WriteLine($"Turn {turn}: rolled {roll}");
                }

                class LoadedDice(int[] rolls)
                {
                    private int _next = 0;

                    public int Roll()
                    {
                        int roll = rolls[_next];
                        _next = (_next + 1) % rolls.Length;
                        return roll;
                    }

                    public int Peek() => rolls[_next];
                }
                """,
                """
                Run normally, this prints `Turn 1: rolled 4` and `Turn 2: rolled 6`.

                Now put a breakpoint on line 4 and, at the first stop, add the watch `dice.Roll()`. The watch shows 4, because working it out really rolled the dice. Tap Continue, and the program's own roll gets the next number: it prints `Turn 1: rolled 6`. At the second stop the watch rolls the 1, and the program prints `Turn 2: rolled 3`. Watching changed what happened.

                Peek answers the same question without taking a roll: it reads the next one and moves nothing. Watch `dice.Peek()` instead, and the program prints 4 and 6, as it should.

                **Try this:** add the watch `_next`. It says there's no variable called _next here: it's a field of the dice, not a variable of the top-level statements. `dice._next` works, because a watch can read private fields, even from outside the class, where your code can't.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 40;
                int[] prices = [15, 10, 20];
                foreach (int price in prices)
                {
                    gold -= price;
                }

                Console.WriteLine(gold);
                """,
                "A breakpoint on line 5 has the watch gold - price. What does the watch show at the third stop?",
                ["-5", "15", "-20", "5"],
                0,
                "At the third stop, line 5 hasn't run yet for the 20, so gold is 40 − 15 − 10 = 15, and 15 − 20 is -5. The watch shows what the line is about to do."),
            new PredictQuestion(
                """
                List<string> party = ["Ayla", "Bram"];
                Console.WriteLine(party.Count);
                """,
                "Stopped on line 2, you add the watch party.Count(), with brackets. What does it show?",
                ["A message saying List has no method Count like that, because a watch can't use LINQ's methods", "2", "0", "A message saying there's no variable called party here"],
                0,
                "Count() with brackets is LINQ's extension method, which a watch can't use. party.Count, without brackets, is the list's own property, and shows 2."),
            new PredictQuestion(
                """
                Queue<string> visitors = new();
                visitors.Enqueue("Ayla");
                visitors.Enqueue("Bram");
                visitors.Enqueue("Cole");
                Console.WriteLine(visitors.Dequeue());
                """,
                "A breakpoint is on line 5, and at the stop you add the watch visitors.Dequeue(). What does the program print when you tap Continue?",
                ["Bram", "Ayla", "Cole", "Nothing, because watches can't call methods"],
                0,
                "Working the watch out really called Dequeue, which took Ayla out of the queue. When line 5 runs, Bram is at the front. A watch should never call a method that changes something."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.3.5.e1",
                Tier = ExerciseTier.Core,
                Title = "What will the watch say?",
                Prompt = """
                    Copy this program into the Scratchpad, put a breakpoint on line 5, and add the watch `health * 100 / 50`:

                    ```
                    int health = 50;
                    int[] hits = [12, 7, 20];
                    foreach (int hit in hits)
                    {
                        health -= hit;
                    }

                    Console.WriteLine(health);
                    ```

                    Run it, tapping Continue at each stop. Then write a program that prints what the watch showed at each stop:

                    ```text
                    Stop 1: ?
                    Stop 2: ?
                    Stop 3: ?
                    ```
                    """,
                ExpectedOutput = "Stop 1: 100\nStop 2: 76\nStop 3: 62",
                MustContain = ["Console.WriteLine("],
                Hint = "Each stop comes before line 5 runs, so health is 50, then 38, then 31. Work out health * 100 / 50 for each, with whole-number division.",
                Solution = """
                    Console.WriteLine("Stop 1: 100");
                    Console.WriteLine("Stop 2: 76");
                    Console.WriteLine("Stop 3: 62");
                    """,
            },
            new Exercise
            {
                Id = "4.3.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Always 0%",
                Prompt = """
                    Ayla's health is shown as a percentage, but it always says 0% after the first hit. It should print:

                    ```text
                    Ayla is at 80%
                    Ayla is at 50%
                    Ayla is at 0%
                    ```

                    Put a breakpoint on the line that prints, and add two watches: `ayla.Health / ayla.MaxHealth` and `ayla.Health * 100 / ayla.MaxHealth`. Compare them at the first stop, then fix Percent.
                    """,
                StarterCode = """
                    Hero ayla = new Hero(50);
                    int[] hits = [10, 15, 25];
                    foreach (int hit in hits)
                    {
                        ayla.TakeHit(hit);
                        Console.WriteLine($"Ayla is at {ayla.Percent()}%");
                    }

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                        }

                        public int Percent() => Health / MaxHealth * 100;
                    }
                    """,
                ExpectedOutput = "Ayla is at 80%\nAyla is at 50%\nAyla is at 0%",
                MustNotContain = ["Health / MaxHealth * 100"],
                Hint = "The first watch shows 0: 40 / 50 is 0 in whole numbers, and 0 * 100 is still 0. Multiply before you divide.",
                Solution = """
                    Hero ayla = new Hero(50);
                    int[] hits = [10, 15, 25];
                    foreach (int hit in hits)
                    {
                        ayla.TakeHit(hit);
                        Console.WriteLine($"Ayla is at {ayla.Percent()}%");
                    }

                    class Hero(int maxHealth)
                    {
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                        }

                        public int Percent() => Health * 100 / MaxHealth;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A property worth watching",
                Prompt = """
                    A watch can read any property, so a well-named property makes a good watch: `purse.IsEmpty` is quicker to read than `purse.Gold == 0`. Write a class `Purse` with a primary constructor taking the starting gold, a `Gold` property only the class can set, a computed property `bool IsEmpty` that's true when Gold is 0, and a method `bool Spend(int price)` that spends only if there's enough. Start with 20 gold, try to spend 12, 8 and 1, and print after each:

                    ```text
                    Spent 12: 8 left, empty False
                    Spent 8: 0 left, empty True
                    Can't spend 1: 0 left, empty True
                    ```
                    """,
                ExpectedOutput = "Spent 12: 8 left, empty False\nSpent 8: 0 left, empty True\nCan't spend 1: 0 left, empty True",
                MustContain = ["class Purse", "bool IsEmpty =>", "bool Spend(int price)"],
                MustNotContain = ["empty True", "empty False"],
                Hint = "IsEmpty is one line: public bool IsEmpty => Gold == 0;. In the loop, Spend's answer picks between Spent and Can't spend.",
                Solution = """
                    Purse purse = new Purse(20);
                    int[] prices = [12, 8, 1];
                    foreach (int price in prices)
                    {
                        string what = purse.Spend(price) ? $"Spent {price}" : $"Can't spend {price}";
                        Console.WriteLine($"{what}: {purse.Gold} left, empty {purse.IsEmpty}");
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public bool IsEmpty => Gold == 0;

                        public bool Spend(int price)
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
            new Exercise
            {
                Id = "4.3.5.e4",
                Tier = ExerciseTier.Core,
                Title = "The latest entry",
                Prompt = """
                    The journal should show its latest entry, but the program crashes with an ArgumentOutOfRangeException. Latest is written with =>, so it has no statement to stop on: put the breakpoint on line 5 instead, and watch `log.Count` and `log[log.Count - 1]`. Fix Latest so it prints:

                    ```text
                    Latest: You find a silver key.
                    ```
                    """,
                StarterCode = """
                    List<string> log = [];
                    log.Add("You enter the crypt.");
                    log.Add("A rat scurries past.");
                    log.Add("You find a silver key.");
                    Console.WriteLine($"Latest: {Latest()}");

                    string Latest() => log[log.Count];
                    """,
                ExpectedOutput = "Latest: You find a silver key.",
                MustNotContain = ["log[log.Count]"],
                Hint = "log.Count is 3, but a list of 3 has indexes 0, 1 and 2. The second watch shows the entry you want.",
                Solution = """
                    List<string> log = [];
                    log.Add("You enter the crypt.");
                    log.Add("A rat scurries past.");
                    log.Add("You find a silver key.");
                    Console.WriteLine($"Latest: {Latest()}");

                    string Latest() => log[log.Count - 1];
                    """,
            },
            new Exercise
            {
                Id = "4.3.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the market",
                Prompt = """
                    Without looking back, write a program with a dictionary of prices (shield 15, arrows 4, bread 2), 25 gold, an empty bag and a list of what you want: shield, arrows, arrows, bread and arrows. Buy each thing only if you can afford it, then print the bag and the gold:

                    ```text
                    Bag: shield, arrows, arrows, bread. Gold: 0.
                    ```

                    Then put a breakpoint on your if, and watch `gold - prices[item]` to see why the last arrows stay on the stall.
                    """,
                ExpectedOutput = "Bag: shield, arrows, arrows, bread. Gold: 0.",
                MustContain = ["Dictionary<string, int>", "foreach", "bag.Add("],
                MustNotContain = ["Gold: 0"],
                Hint = "A foreach over the wanted list, with an if that compares gold with prices[item]. Inside it, take the price off and add the item to the bag.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["shield"] = 15,
                        ["arrows"] = 4,
                        ["bread"] = 2,
                    };

                    int gold = 25;
                    List<string> bag = [];
                    string[] wanted = ["shield", "arrows", "arrows", "bread", "arrows"];
                    foreach (string item in wanted)
                    {
                        if (gold >= prices[item])
                        {
                            gold -= prices[item];
                            bag.Add(item);
                        }
                    }

                    Console.WriteLine($"Bag: {string.Join(", ", bag)}. Gold: {gold}.");
                    """,
            },
            new Exercise
            {
                Id = "4.3.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A fair split",
                Prompt = """
                    Loot is shared equally, and the last member of the party gets what's left over. 50 gold among three should print:

                    ```text
                    Ayla: 16
                    Bram: 16
                    Cole: 18
                    Shared: 50 of 50
                    ```

                    It prints 16 for everyone and shares only 48. Put a breakpoint on the line with the if, and watch `i`, `party.Length` and `i == party.Length`. (You can't watch `shares.Sum()`, which is LINQ's, but you can watch `shares`.) Fix the if.
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int loot = 50;
                    int each = loot / party.Length;
                    int[] shares = new int[party.Length];
                    for (int i = 0; i < party.Length; i++)
                    {
                        shares[i] = each;
                        if (i == party.Length)
                        {
                            shares[i] += loot % party.Length;
                        }
                    }

                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{party[i]}: {shares[i]}");
                    }

                    Console.WriteLine($"Shared: {shares.Sum()} of {loot}");
                    """,
                ExpectedOutput = "Ayla: 16\nBram: 16\nCole: 18\nShared: 50 of 50",
                MustNotContain = ["i == party.Length)"],
                Hint = "party.Length is 3, and i only goes 0, 1 and 2, so the third watch is false at every stop. Which index does the last member have?",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int loot = 50;
                    int each = loot / party.Length;
                    int[] shares = new int[party.Length];
                    for (int i = 0; i < party.Length; i++)
                    {
                        shares[i] = each;
                        if (i == party.Length - 1)
                        {
                            shares[i] += loot % party.Length;
                        }
                    }

                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{party[i]}: {shares[i]}");
                    }

                    Console.WriteLine($"Shared: {shares.Sum()} of {loot}");
                    """,
            },
            new Exercise
            {
                Id = "4.3.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Four watches",
                Prompt = """
                    Copy this program into the Scratchpad and put a breakpoint on line 5:

                    ```
                    List<string> party = ["Ayla", "Bram", "Cole"];
                    string? leader = null;
                    foreach (string name in party)
                    {
                        leader ??= name;
                    }

                    Console.WriteLine(leader);
                    ```

                    Run it, and at the first stop add these four watches, in this order: `party.Count`, `party[party.Count - 1]`, `leader ?? "nobody"` and `party.Count()`. Write a program that prints what each one shows, exactly as the Watch list writes it, one a line. For a watch that can't be worked out, print `can't` instead:

                    ```text
                    ?
                    ?
                    ?
                    ?
                    ```
                    """,
                ExpectedOutput = "3\n\"Cole\"\n\"nobody\"\ncan't",
                MustContain = ["Console.WriteLine("],
                Hint = "The debugger writes text in quotes, so print the quotes too, with \\\". leader is still null at the first stop, and Count() with brackets is LINQ's.",
                Solution = """
                    Console.WriteLine("3");
                    Console.WriteLine("\"Cole\"");
                    Console.WriteLine("\"nobody\"");
                    Console.WriteLine("can't");
                    """,
            },
            new Exercise
            {
                Id = "4.3.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The overloaded pack",
                Prompt = """
                    The quartermaster packs each item, in order, only if it fits under the limit of 20. This should print:

                    ```text
                    Packed: tent, rope, pan, lantern, bread
                    Load: 18/20
                    ```

                    The anvil goes in and the pack ends at 26. Put a breakpoint on the line with the if and watch `load + weights[i]` and `load + weights[i] <= limit`. Compare the second watch with what the if asks at the anvil's stop, then fix the if.
                    """,
                StarterCode = """
                    string[] items = ["tent", "rope", "pan", "lantern", "anvil", "bread"];
                    int[] weights = [8, 3, 2, 4, 9, 1];
                    int limit = 20;
                    int load = 0;
                    List<string> packed = [];
                    for (int i = 0; i < items.Length; i++)
                    {
                        if (load < limit)
                        {
                            load += weights[i];
                            packed.Add(items[i]);
                        }
                    }

                    Console.WriteLine($"Packed: {string.Join(", ", packed)}");
                    Console.WriteLine($"Load: {load}/{limit}");
                    """,
                ExpectedOutput = "Packed: tent, rope, pan, lantern, bread\nLoad: 18/20",
                MustNotContain = ["load < limit"],
                Hint = "At the anvil, load is 17, which is under 20, so the if says yes. But 17 + 9 is 26. The if should ask about the load after the item, not before.",
                Solution = """
                    string[] items = ["tent", "rope", "pan", "lantern", "anvil", "bread"];
                    int[] weights = [8, 3, 2, 4, 9, 1];
                    int limit = 20;
                    int load = 0;
                    List<string> packed = [];
                    for (int i = 0; i < items.Length; i++)
                    {
                        if (load + weights[i] <= limit)
                        {
                            load += weights[i];
                            packed.Add(items[i]);
                        }
                    }

                    Console.WriteLine($"Packed: {string.Join(", ", packed)}");
                    Console.WriteLine($"Load: {load}/{limit}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.3.5.d1",
                Prompt = """
                    The party's initials should be `ABC`, but the program prints `Initials: yro`. Put a breakpoint on line 5 and watch `name[1]` and `name[0]`. Fix it so it prints:

                    ```text
                    Initials: ABC
                    ```
                    """,
                BrokenCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    string initials = "";
                    foreach (string name in party)
                    {
                        initials += name[1];
                    }

                    Console.WriteLine($"Initials: {initials}");
                    """,
                ExpectedOutput = "Initials: ABC",
                Hint = "The first watch shows 'y' for Ayla: indexes start at 0, so the first letter of a string is at index 0.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    string initials = "";
                    foreach (string name in party)
                    {
                        initials += name[0];
                    }

                    Console.WriteLine($"Initials: {initials}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a watch expression?",
                null,
                ["Code the debugger works out again at every stop", "A comment that marks a line to watch", "A breakpoint that never stops", "A variable that can't change"],
                0,
                "A watch, such as gold - price, is worked out at every stop, so its value is always up to date while you step and continue."),
            new QuizQuestion(
                "Which of these can a watch show?",
                null,
                ["bag[bag.Count - 1]", "bag.Count()", "bag.Where(item => item == \"rope\")", "gold++"],
                0,
                "Indexes, properties and the list's own members are fine. Count() and Where are LINQ's extension methods, Where needs a lambda too, and a watch can't change a variable."),
            new QuizQuestion(
                "A watch shows: There's no variable called gold here. What does that mean?",
                null,
                ["The program stopped where there's no gold, such as inside another method", "gold is 0", "The watch has a typo, so it will never work", "The program has crashed"],
                0,
                "A watch is worked out where the program stopped. At a stop in a method without gold, there's nothing called gold to read; at a stop where gold exists, the same watch works."),
            new QuizQuestion(
                "Why should a watch never call a method like bag.TakeTorch()?",
                null,
                ["It's worked out at every stop, so it would really take a torch each time", "Watches can't call methods at all", "It would make the program crash", "Methods can only be watched on a PC"],
                0,
                "A method a watch calls really runs. If it changes something, watching changes your program, and you end up debugging a different run."),
            new QuizQuestion(
                "Do watches work without a breakpoint?",
                null,
                ["No: they're only worked out when the program stops", "Yes: they print their values as the program runs", "Yes, but only on a PC", "No: each watch needs a breakpoint of its own"],
                0,
                "Watches are worked out at stops. One breakpoint is enough for all of them, and they stay for the project while Sharpen is open."),
        ],
        RecapCards =
        [
            new RecapCard("4.3.5.c1", "What is a watch expression?", "Code the debugger works out again at every stop, such as gold - price, so you can keep an eye on it."),
            new RecapCard("4.3.5.c2", "How do you add a watch in Sharpen?", "At a stop, type it into the box under Watch that says Add a watch, like hero.Health, and tap Add or press Enter."),
            new RecapCard("4.3.5.c3", "What can't a watch do?", "Use lambdas or extension methods such as LINQ's, or change a variable."),
            new RecapCard("4.3.5.c4", "Why watch only things that change nothing?", "A watch runs at every stop, so a method that changes something would change the program you're watching."),
        ],
    };

    private static LessonContent PrintLinesThatShowThePath() => new()
    {
        LessonId = "4.3.6",
        Concept = """
            The debugger shows one moment in detail. Sometimes you need the opposite: the whole run at a glance. A fight of twenty rounds goes wrong somewhere, and stepping through all of them means a hundred taps, with the early rounds held in your head.

            **Print debugging** is finding a bug by adding lines for a while that print where the program has got to and what its values are. You met a temporary WriteLine in lesson 1.6.4. This lesson gives it a method of its own, and rules that keep it useful and easy to take out.

            **Why you'd want it.** The printed lines are a record of the whole run, in order, on one screen: every round, every decision, every value that mattered. You read it like a story and stop at the first line that surprises you. Print lines also work where no debugger can stop the program: on a player's PC, or in a bug that only shows after a thousand turns.

            Think of breadcrumbs dropped along a path through a forest. Afterwards, you can see exactly which way the walk went, and where it turned off.

            **The smallest program:**

            ```
            int gold = 20;
            string[] orders = ["rope", "potion", "lantern"];
            foreach (string item in orders)
            {
                int price = Price(item);
                Trace($"{item}: gold={gold} price={price}");
                if (gold > price)
                {
                    Trace($"{item}: bought");
                    gold -= price;
                }
            }

            Console.WriteLine($"Gold left: {gold}");

            int Price(string item) => item switch
            {
                "rope" => 3,
                "potion" => 8,
                "lantern" => 9,
                _ => throw new ArgumentException($"Nothing called {item} is for sale."),
            };

            void Trace(string message)
            {
                Console.WriteLine($"TRACE {message}");
            }
            ```

            ```text
            TRACE rope: gold=20 price=3
            TRACE rope: bought
            TRACE potion: gold=17 price=8
            TRACE potion: bought
            TRACE lantern: gold=9 price=9
            Gold left: 9
            ```

            The trace tells the story. The rope and the potion were bought. The lantern costs exactly the 9 gold that's left, and there's no `bought` line after it: the if said no. That points straight at `gold > price`, which should be `>=`.

            **Piece by piece:**

            - Trace is a tiny method of your own. Every trace line goes through it, so they all look alike and are easy to find.
            - It starts each line with `TRACE`, so it can't be mistaken for the program's real output.
            - Each call says where it is, `rope:`, and the values that matter, each with its name: `gold=20 price=3`.
            - There's a trace inside the if, so the trace shows which way each decision went.

            **The rules:**

            1. Mark every trace line the same way, so they stand out and are easy to delete.
            2. Say where: the method, the item, the round.
            3. Say what: the values that matter, each with its name.
            4. Trace the decisions: a line inside each branch shows which way it went.
            5. Read from the top, and stop at the first line that surprises you.
            6. Once the bug is fixed, take every trace line out. Search for TRACE.

            **Print lines or the debugger?** Print lines show a long run at once and work anywhere, but they only show what you thought to print, and showing more means changing the program and running it again. The debugger shows everything at one moment and changes nothing, but only one moment at a time. Use print lines to find roughly where and when, and the debugger to look closely.

            **Common mistakes:**

            - Forgetting a trace line, so players see it. Mark them, and search before you finish.
            - A trace line that changes the program, such as `Trace($"rolled {dice.Roll()}")`, which takes a roll the game needed.
            - A trace after the line that crashes. It never prints, so trace before the risky line.
            - Tracing everything. Hundreds of lines hide the one that matters. Trace the decisions and the values in your hypothesis (lesson 4.3.1).
            - Values without names, such as `20 3`. A week later, which number was which?
            """,
        UnderTheHood = """
            **Why it lasts.** Print debugging is the oldest way there is to find a bug, and professionals still use it every day. It needs no tools, it records a run you can read as often as you like, and it can be compared: trace a run before a change and after it, and the first line that differs shows where the change made a difference.

            **From traces to a log.** A **log** (lesson 2.15.6) is a record a program keeps on purpose, all the time. Trace lines are temporary, for one bug. Unit 4.9 turns lines like these into a proper log that stays in the game, with levels so the details can be switched off, written to a file a player can send you. Unity's own Debug.Log, in Part 5, is print debugging into Unity's Console window.

            **A switch for tracing.** In a bigger program, a bool can decide whether Trace prints at all, so every trace line goes quiet at once:

            ```
            bool tracing = true;

            void Trace(string message)
            {
                if (tracing)
                {
                    Console.WriteLine($"TRACE {message}");
                }
            }
            ```

            Set it to false, and the lines stay in the code but print nothing. They still cost a little time, because each message is built before Trace decides, which is one more reason to take them out once you've finished.
            """,
        Examples =
        [
            new WorkedExample(
                "Where the lantern went",
                """
                int gold = 20;
                string[] orders = ["rope", "potion", "lantern"];
                foreach (string item in orders)
                {
                    int price = Price(item);
                    Trace($"{item}: gold={gold} price={price}");
                    if (gold > price)
                    {
                        Trace($"{item}: bought");
                        gold -= price;
                    }
                }

                Console.WriteLine($"Gold left: {gold}");

                int Price(string item) => item switch
                {
                    "rope" => 3,
                    "potion" => 8,
                    "lantern" => 9,
                    _ => throw new ArgumentException($"Nothing called {item} is for sale."),
                };

                void Trace(string message)
                {
                    Console.WriteLine($"TRACE {message}");
                }
                """,
                """
                The program from the Concept. Read its trace from the top, saying what you expect: "20 gold, rope costs 3, bought. 17 gold, potion 8, bought. 9 gold, lantern 9, ..." and there's no bought line. That's the surprise, and the line above it holds the values that explain it: 9 isn't greater than 9.

                Change `gold > price` to `gold >= price`, and the trace gains `TRACE lantern: bought`, and the gold left is 0. Then take the two Trace calls out, and the Trace method with them.

                **Try this:** add a fourth order, `"saddle"`. The program crashes with an ArgumentException, and the last trace line is the lantern's: a trace shows how far a program got before it stopped.
                """),
            new WorkedExample(
                "A fight, round by round",
                """
                int hero = 40;
                int wolf = 30;
                int round = 0;
                while (hero > 0 && wolf > 0)
                {
                    round++;
                    wolf -= 7;
                    hero -= 5;
                    Trace($"round {round}: hero={hero} wolf={wolf}");
                    if (hero < 10)
                    {
                        Trace("the wolf flees");
                        break;
                    }
                }

                Console.WriteLine($"After {round} rounds: hero {hero}, wolf {wolf}");

                void Trace(string message)
                {
                    Console.WriteLine($"TRACE {message}");
                }
                """,
                """
                This prints:

                ```text
                TRACE round 1: hero=35 wolf=23
                TRACE round 2: hero=30 wolf=16
                TRACE round 3: hero=25 wolf=9
                TRACE round 4: hero=20 wolf=2
                TRACE round 5: hero=15 wolf=-5
                After 5 rounds: hero 15, wolf -5
                ```

                Wolves flee when their own health drops below 10. The first surprise is round 3: wolf=9, and no `the wolf flees` line after it. The trace line names both values, so it's plain that the if is asking about the wrong one: hero is 25, which isn't below 10.

                With `if (wolf < 10)`, the trace ends at round 3 with `TRACE the wolf flees`, and the fight ends `After 3 rounds: hero 25, wolf 9`.

                **Try this:** make the fix, then delete the Trace calls and the method. The one line left is the real output.
                """),
            new WorkedExample(
                "Tracing the way in and out",
                """
                Console.WriteLine($"Damage: {Damage(12, 5, true)}");

                int Damage(int attack, int armour, bool critical)
                {
                    Trace($"Damage(attack={attack}, armour={armour}, critical={critical})");
                    int hit = Math.Max(0, attack - armour);
                    if (critical)
                    {
                        hit = Double(hit);
                    }

                    Trace($"Damage gives {hit}");
                    return hit;
                }

                int Double(int value)
                {
                    Trace($"Double({value})");
                    return value * 2;
                }

                void Trace(string message)
                {
                    Console.WriteLine($"TRACE {message}");
                }
                """,
                """
                This prints:

                ```text
                TRACE Damage(attack=12, armour=5, critical=True)
                TRACE Double(7)
                TRACE Damage gives 14
                Damage: 14
                ```

                A trace line as each method starts, with its arguments, and one as it gives its answer back, shows the path through the calls: Damage was called, it called Double with 7, and gave back 14. It's like the call stack (lesson 4.3.4), written down as the program goes, for the whole run.

                The `Damage: 14` line comes last because Damage has to finish before the WriteLine around it can print.

                **Try this:** change true to false. Double's line disappears from the trace, and Damage gives 7.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int arrows = 3;
                while (arrows > 0)
                {
                    Console.WriteLine($"TRACE arrows={arrows}");
                    arrows--;
                }

                Console.WriteLine("Out of arrows.");
                """,
                "How many TRACE lines does this print, and which is the last?",
                ["3, ending with TRACE arrows=1", "4, ending with TRACE arrows=0", "3, ending with TRACE arrows=0", "2, ending with TRACE arrows=1"],
                0,
                "The trace comes before arrows-- in each trip, so it prints 3, 2 and 1. When arrows reaches 0, the loop ends without another trip."),
            new PredictQuestion(
                """
                Queue<string> turns = new();
                turns.Enqueue("Ayla");
                turns.Enqueue("Bram");
                turns.Enqueue("Cole");
                Console.WriteLine($"TRACE next up: {turns.Dequeue()}");
                Console.WriteLine($"{turns.Dequeue()} takes a turn.");
                """,
                "What does the last line print?",
                ["Bram takes a turn.", "Ayla takes a turn.", "Cole takes a turn.", "TRACE next up: Bram"],
                0,
                "The trace line called Dequeue, which took Ayla out of the queue. A trace line that changes something changes the program it's meant to watch."),
            new PredictQuestion(
                """
                int[] rooms = [3, 0, 5];
                foreach (int monsters in rooms)
                {
                    int share = 60 / monsters;
                    Console.WriteLine($"TRACE monsters={monsters} share={share}");
                }
                """,
                "Which TRACE lines appear before the program crashes?",
                ["Only TRACE monsters=3 share=20", "TRACE monsters=3 share=20 and TRACE monsters=0 share=0", "All three", "None"],
                0,
                "60 / 0 throws a DivideByZeroException before the second trace line can print. To see the values that crash a line, trace before it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.3.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first trace",
                Prompt = """
                    A torch starts with 40 minutes and burns 15 in each room. Write a program that lights rooms while the torch has more than 0 minutes left, and counts them. Add a method `void Trace(string message)` that prints `TRACE ` and the message, and use it at the start of each room. Then print the count:

                    ```text
                    TRACE room 1: torch=40
                    TRACE room 2: torch=25
                    TRACE room 3: torch=10
                    Rooms lit: 3
                    ```
                    """,
                ExpectedOutput = "TRACE room 1: torch=40\nTRACE room 2: torch=25\nTRACE room 3: torch=10\nRooms lit: 3",
                MustContain = ["void Trace(string message)", "while ("],
                MustNotContain = ["TRACE room", "Rooms lit: 3"],
                Hint = "Inside the loop: count the room, Trace($\"room {rooms}: torch={torch}\"), then burn 15. Trace prints with $\"TRACE {message}\".",
                Solution = """
                    int torch = 40;
                    int rooms = 0;
                    while (torch > 0)
                    {
                        rooms++;
                        Trace($"room {rooms}: torch={torch}");
                        torch -= 15;
                    }

                    Console.WriteLine($"Rooms lit: {rooms}");

                    void Trace(string message)
                    {
                        Console.WriteLine($"TRACE {message}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Resting too long",
                Prompt = """
                    At the inn, each hour of rest heals 5, up to 50, and the hero gets up when she's fully healed or after 8 hours, whichever comes first. From 30 health it should print:

                    ```text
                    Rested 4 hours. Health 50/50.
                    ```

                    It says she rested 8 hours. Add a trace line inside the loop that shows the hour and the health, and read it: which is the first line that surprises you? Fix the loop's condition, then take the trace out, so only that one line is printed.
                    """,
                StarterCode = """
                    int health = 30;
                    int hours = 0;
                    while (hours < 8 || health < 50)
                    {
                        hours++;
                        health = Math.Min(50, health + 5);
                    }

                    Console.WriteLine($"Rested {hours} hours. Health {health}/50.");
                    """,
                ExpectedOutput = "Rested 4 hours. Health 50/50.",
                MustContain = ["while ("],
                MustNotContain = ["TRACE", "||"],
                Hint = "The trace shows hour 5 with health already 50. The loop goes on while either part is true; it should go on only while both are.",
                Solution = """
                    int health = 30;
                    int hours = 0;
                    while (hours < 8 && health < 50)
                    {
                        hours++;
                        health = Math.Min(50, health + 5);
                    }

                    Console.WriteLine($"Rested {hours} hours. Health {health}/50.");
                    """,
            },
            new Exercise
            {
                Id = "4.3.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Trace a decision",
                Prompt = """
                    The town gate lets through travellers of level 5 or more who carry a pass. Write `bool LetsThrough(string name, int level, bool hasPass)` that traces what it was given as it starts, and traces the reason in each branch: `too low`, `no pass` or `let through`. Try it on Ayla (level 7, a pass), Bram (level 3, a pass) and Cole (level 9, no pass), keeping the names it lets through in a list, and print them at the end:

                    ```text
                    TRACE Ayla: level=7 pass=True
                    TRACE Ayla: let through
                    TRACE Bram: level=3 pass=True
                    TRACE Bram: too low
                    TRACE Cole: level=9 pass=False
                    TRACE Cole: no pass
                    Through the gate: Ayla
                    ```
                    """,
                ExpectedOutput = "TRACE Ayla: level=7 pass=True\nTRACE Ayla: let through\nTRACE Bram: level=3 pass=True\nTRACE Bram: too low\nTRACE Cole: level=9 pass=False\nTRACE Cole: no pass\nThrough the gate: Ayla",
                MustContain = ["bool LetsThrough(string name, int level, bool hasPass)", "void Trace(string message)"],
                MustNotContain = ["TRACE Ayla"],
                Hint = "Check the level first and return false, then the pass, then return true, with a Trace before each return. A tuple array holds the three travellers.",
                Solution = """
                    (string Name, int Level, bool HasPass)[] travellers = [("Ayla", 7, true), ("Bram", 3, true), ("Cole", 9, false)];
                    List<string> through = [];
                    foreach (var traveller in travellers)
                    {
                        if (LetsThrough(traveller.Name, traveller.Level, traveller.HasPass))
                        {
                            through.Add(traveller.Name);
                        }
                    }

                    Console.WriteLine($"Through the gate: {string.Join(", ", through)}");

                    bool LetsThrough(string name, int level, bool hasPass)
                    {
                        Trace($"{name}: level={level} pass={hasPass}");
                        if (level < 5)
                        {
                            Trace($"{name}: too low");
                            return false;
                        }

                        if (!hasPass)
                        {
                            Trace($"{name}: no pass");
                            return false;
                        }

                        Trace($"{name}: let through");
                        return true;
                    }

                    void Trace(string message)
                    {
                        Console.WriteLine($"TRACE {message}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.6.e4",
                Tier = ExerciseTier.Core,
                Title = "The trace that rolled the dice",
                Prompt = """
                    Someone added a trace line to see the next roll, and now the game rolls differently: the player should roll 5, then 2. The trace line takes a roll the game needed. Make it trace the roll the game really made, after it's made, so it prints:

                    ```text
                    TRACE turn 1: rolled 5
                    Turn 1: you roll 5.
                    TRACE turn 2: rolled 2
                    Turn 2: you roll 2.
                    ```
                    """,
                StarterCode = """
                    LoadedDice dice = new LoadedDice([5, 2, 6, 3]);
                    for (int turn = 1; turn <= 2; turn++)
                    {
                        Trace($"turn {turn}: next roll {dice.Roll()}");
                        int roll = dice.Roll();
                        Console.WriteLine($"Turn {turn}: you roll {roll}.");
                    }

                    void Trace(string message)
                    {
                        Console.WriteLine($"TRACE {message}");
                    }

                    class LoadedDice(int[] rolls)
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }
                    """,
                ExpectedOutput = "TRACE turn 1: rolled 5\nTurn 1: you roll 5.\nTRACE turn 2: rolled 2\nTurn 2: you roll 2.",
                MustContain = ["rolled {roll}"],
                MustNotContain = ["{dice.Roll()}"],
                Hint = "A trace line should only read values. Move it under the line that rolls, and print roll instead of calling Roll again.",
                Solution = """
                    LoadedDice dice = new LoadedDice([5, 2, 6, 3]);
                    for (int turn = 1; turn <= 2; turn++)
                    {
                        int roll = dice.Roll();
                        Trace($"turn {turn}: rolled {roll}");
                        Console.WriteLine($"Turn {turn}: you roll {roll}.");
                    }

                    void Trace(string message)
                    {
                        Console.WriteLine($"TRACE {message}");
                    }

                    class LoadedDice(int[] rolls)
                    {
                        private int _next = 0;

                        public int Roll()
                        {
                            int roll = rolls[_next];
                            _next = (_next + 1) % rolls.Length;
                            return roll;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a trace of the XP",
                Prompt = """
                    Without looking back, write a program with a Trace method like this lesson's, and use it to trace a hero's XP over four fights worth 30, 45, 20 and 60. She starts at level 1 with 0 XP, and levels up when her XP reaches 100, keeping what's left over. Trace after each fight, then print where she ends:

                    ```text
                    TRACE fight 1: xp=30 level=1
                    TRACE fight 2: xp=75 level=1
                    TRACE fight 3: xp=95 level=1
                    TRACE fight 4: xp=55 level=2
                    Level 2, 55 XP
                    ```
                    """,
                ExpectedOutput = "TRACE fight 1: xp=30 level=1\nTRACE fight 2: xp=75 level=1\nTRACE fight 3: xp=95 level=1\nTRACE fight 4: xp=55 level=2\nLevel 2, 55 XP",
                MustContain = ["void Trace(string message)", "Trace($\"fight"],
                MustNotContain = ["TRACE fight", "55 XP"],
                Hint = "A for loop over the fights: add the XP, and if it's 100 or more, take 100 off and add a level. Then Trace with i + 1 as the fight's number.",
                Solution = """
                    int xp = 0;
                    int level = 1;
                    int[] fights = [30, 45, 20, 60];
                    for (int i = 0; i < fights.Length; i++)
                    {
                        xp += fights[i];
                        if (xp >= 100)
                        {
                            xp -= 100;
                            level++;
                        }

                        Trace($"fight {i + 1}: xp={xp} level={level}");
                    }

                    Console.WriteLine($"Level {level}, {xp} XP");

                    void Trace(string message)
                    {
                        Console.WriteLine($"TRACE {message}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The day out of order",
                Prompt = """
                    A hero spends the day in a fight: she raises her shield at 9:00, takes three hits of 20, and lowers it at 12:00. The shield turns 10 of each hit, so she should end the day with:

                    ```text
                    Health at the end of the day: 20
                    ```

                    It prints 0. Add a trace line at the start of the loop that shows the entry's time and what happens, and read the first line. Fix the times so the day runs in order (keep them as text), then take the trace out.
                    """,
                StarterCode = """
                    SortedDictionary<string, string> events = new()
                    {
                        ["9:00"] = "shield up",
                        ["10:00"] = "hit 20",
                        ["11:00"] = "hit 20",
                        ["12:00"] = "shield down",
                        ["13:00"] = "hit 20",
                    };

                    int health = 60;
                    int armour = 0;
                    foreach (var entry in events)
                    {
                        if (entry.Value == "shield up")
                        {
                            armour = 10;
                        }
                        else if (entry.Value == "shield down")
                        {
                            armour = 0;
                        }
                        else
                        {
                            int hit = int.Parse(entry.Value[4..]);
                            health -= Math.Max(0, hit - armour);
                        }
                    }

                    Console.WriteLine($"Health at the end of the day: {health}");
                    """,
                ExpectedOutput = "Health at the end of the day: 20",
                MustContain = ["SortedDictionary<string, string>", "\"09:00\""],
                MustNotContain = ["TRACE", "\"9:00\""],
                Hint = "The first trace line is 10:00, not 9:00: text is sorted a character at a time, and \"1\" comes before \"9\". Write the time with two digits for the hour.",
                Solution = """
                    SortedDictionary<string, string> events = new()
                    {
                        ["09:00"] = "shield up",
                        ["10:00"] = "hit 20",
                        ["11:00"] = "hit 20",
                        ["12:00"] = "shield down",
                        ["13:00"] = "hit 20",
                    };

                    int health = 60;
                    int armour = 0;
                    foreach (var entry in events)
                    {
                        if (entry.Value == "shield up")
                        {
                            armour = 10;
                        }
                        else if (entry.Value == "shield down")
                        {
                            armour = 0;
                        }
                        else
                        {
                            int hit = int.Parse(entry.Value[4..]);
                            health -= Math.Max(0, hit - armour);
                        }
                    }

                    Console.WriteLine($"Health at the end of the day: {health}");
                    """,
            },
            new Exercise
            {
                Id = "4.3.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "In and out of the shop",
                Prompt = """
                    Write `int Price(string item, int count)`: rope costs 3 and anything else 10, and the total goes through `int Discount(int total)`, which takes a fifth off totals of 10 or more. Each method traces its arguments as it starts and its answer just before it gives it back. Print the price of 5 rope:

                    ```text
                    TRACE Price(item=rope, count=5)
                    TRACE Discount(total=15)
                    TRACE Discount gives 12
                    TRACE Price gives 12
                    Total: 12
                    ```
                    """,
                ExpectedOutput = "TRACE Price(item=rope, count=5)\nTRACE Discount(total=15)\nTRACE Discount gives 12\nTRACE Price gives 12\nTotal: 12",
                MustContain = ["int Price(string item, int count)", "int Discount(int total)", "void Trace(string message)"],
                MustNotContain = ["TRACE Price", "gives 12"],
                Hint = "Price traces, works out each * count, hands it to Discount, traces the answer and returns it. Discount does the same, with total - total / 5 for totals of 10 or more.",
                Solution = """
                    Console.WriteLine($"Total: {Price("rope", 5)}");

                    int Price(string item, int count)
                    {
                        Trace($"Price(item={item}, count={count})");
                        int each = item == "rope" ? 3 : 10;
                        int total = Discount(each * count);
                        Trace($"Price gives {total}");
                        return total;
                    }

                    int Discount(int total)
                    {
                        Trace($"Discount(total={total})");
                        int discounted = total >= 10 ? total - total / 5 : total;
                        Trace($"Discount gives {discounted}");
                        return discounted;
                    }

                    void Trace(string message)
                    {
                        Console.WriteLine($"TRACE {message}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The overflowing cart",
                Prompt = """
                    A caravan's cart holds 20 food. It starts with 12, eats 3 a day, and on every 4th day the market fills the cart back up to 20. After 10 days it should print:

                    ```text
                    After 10 days: 14 food
                    ```

                    It prints 22, more than the cart can hold. Add a trace line at the end of each day showing the day and the food, find the first day that surprises you, and fix the market. Take the trace out when you've finished.
                    """,
                StarterCode = """
                    const int Cart = 20;
                    int food = 12;
                    for (int day = 1; day <= 10; day++)
                    {
                        food -= 3;
                        if (day % 4 == 0)
                        {
                            food += Cart;
                        }
                    }

                    Console.WriteLine($"After 10 days: {food} food");
                    """,
                ExpectedOutput = "After 10 days: 14 food",
                MustNotContain = ["TRACE", "food += Cart"],
                Hint = "Day 4 looks right, because the cart was empty. Day 8 shows 28: the market adds a whole cart instead of filling it up. Filling it up means food becomes Cart.",
                Solution = """
                    const int Cart = 20;
                    int food = 12;
                    for (int day = 1; day <= 10; day++)
                    {
                        food -= 3;
                        if (day % 4 == 0)
                        {
                            food = Cart;
                        }
                    }

                    Console.WriteLine($"After 10 days: {food} food");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.3.6.d1",
                Prompt = """
                    The program crashes with `IndexOutOfRangeException: Index was outside the bounds of the array.` Its trace lines show why: read the first one and the last one. Fix the loop, and take the trace line out, so it prints:

                    ```text
                    Total damage: 31
                    ```
                    """,
                BrokenCode = """
                    int[] hits = [6, 9, 4, 12];
                    int total = 0;
                    for (int i = 1; i <= hits.Length; i++)
                    {
                        Console.WriteLine($"TRACE i={i} total={total}");
                        total += hits[i];
                    }

                    Console.WriteLine($"Total damage: {total}");
                    """,
                ExpectedOutput = "Total damage: 31",
                Hint = "The first trace line says i=1, so hits[0] is never added; the last says i=4, and an array of 4 ends at index 3.",
                Solution = """
                    int[] hits = [6, 9, 4, 12];
                    int total = 0;
                    for (int i = 0; i < hits.Length; i++)
                    {
                        total += hits[i];
                    }

                    Console.WriteLine($"Total damage: {total}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is print debugging?",
                null,
                ["Adding lines for a while that print where the program is and what its values are", "Printing the code on paper to read it", "Letting the debugger print every variable", "Writing the output to a file"],
                0,
                "Trace lines turn a run into a record you can read from top to bottom. They're temporary: once the bug is found, they come out."),
            new QuizQuestion(
                "Why start every trace line with the same mark, such as TRACE?",
                null,
                ["So they stand out from the real output and are easy to find and take out", "C# needs it to print them", "So the debugger can read them", "It makes them print faster"],
                0,
                "Marked lines can't be mistaken for what the program really prints, and one search finds them all when it's time to remove them."),
            new QuizQuestion(
                "A trace line says Trace($\"rolled {dice.Roll()}\"). What's wrong with it?",
                null,
                ["It takes a roll the game needed, so it changes the program", "Roll can't be used inside $\"\"", "It doesn't say where it is", "Nothing"],
                0,
                "A trace line should only read values that are already there. Calling Roll changes the dice, so the game you're tracing isn't the game you'd have without it."),
            new QuizQuestion(
                "When are print lines better than the debugger?",
                null,
                ["When you need to see a long run at once, or there's no debugger to stop the program", "When you need every variable at one moment", "When the bug is a compile error", "Never: the debugger is always better"],
                0,
                "The debugger shows one moment in depth. Print lines show many moments in a row, and work anywhere the program can print."),
            new QuizQuestion(
                "A line crashes, and you want to see the values that crash it. Where does the trace line go?",
                null,
                ["Just before the line that crashes", "Just after it", "At the end of the program", "In a catch block"],
                0,
                "Once the line throws, nothing after it in the same block runs. A trace before it prints the values it's about to use."),
        ],
        RecapCards =
        [
            new RecapCard("4.3.6.c1", "What is print debugging?", "Finding a bug by adding lines for a while that print where the program has got to and what its values are."),
            new RecapCard("4.3.6.c2", "What makes a good trace line?", "It's marked the same way as the others, such as with TRACE, says where it is, and names each value it shows."),
            new RecapCard("4.3.6.c3", "What do you do with trace lines once the bug is fixed?", "Take them all out: search for the mark, such as TRACE, so none is left for players to see."),
            new RecapCard("4.3.6.c4", "Print lines or the debugger?", "Print lines show a whole run at once and work anywhere. The debugger shows everything at one moment without changing the code. Use both."),
        ],
    };

    private static LessonContent ShrinkingTheProblem() => new()
    {
        LessonId = "4.3.7",
        Concept = """
            Lesson 4.3.2 made a bug happen every time. The program that does it is often big: a whole shop, a whole fight, a whole save. The bug is in there somewhere, among hundreds of lines that have nothing to do with it.

            A **minimal reproduction** is the smallest program that still shows a bug, with everything else taken out. Shrinking a reproduction down to one is often how the bug gets found: somewhere along the way, the cause has nowhere left to hide.

            **Why you'd want it.** Every line you take out is a line you no longer have to suspect. And when you need help, from a friend or on a forum, ten lines get an answer, where four hundred get silence.

            Think of a mechanic chasing a rattle. She takes out the spare wheel and drives: still rattling. The roof box: still rattling. The tool kit: silence. She puts it back: rattling. The rattle is in the tool kit, and she never had to look at the engine.

            **How to shrink:**

            1. Start from a reproduction, and write down exactly what shows the bug: "it prints 10 gold, and should print 15".
            2. Take one thing out: a method call, a class, a loop, some setup. Run it.
            3. Still showing the bug, the same way? Leave that thing out. Bug gone, or different? Put it back: that piece matters.
            4. Swap anything from outside for values written in: typing for a fixed string, a list of fifty for the two that matter.
            5. Repeat until nothing more can come out.

            **An example.** A tavern pays each hero in the party a wage, but nobody's gold ever goes up. After shrinking, this is all that's left:

            ```
            Hero[] party = [new Hero(10)];
            Hero first = party[0];
            first.Gold += 5;
            Console.WriteLine(party[0].Gold);

            struct Hero(int gold)
            {
                public int Gold { get; set; } = gold;
            }
            ```

            ```text
            10
            ```

            Gone are the tavern, the wages, the names and both loops, and the bug is still here: the 5 gold doesn't stick. With nothing else left, the cause is plain. Hero is a struct, so `first` is a copy (lesson 2.11.4), and the copy got the gold. Make Hero a class, and this prints 15, and so does the tavern.

            **Keep it showing the same bug.** If taking something out changes what goes wrong, say from the wrong gold to a crash, you've found a different bug. Put the piece back, and shrink something else.

            **The rules:**

            1. Start from a reproduction that shows the bug every time.
            2. Take out one piece at a time, and run after each.
            3. Keep a piece out only if the bug is still there, the same way.
            4. Swap typing, the clock and big data for small values written in.
            5. Stop when every line that's left is needed to show the bug.

            **Common mistakes:**

            - Taking out several things at once. When the bug vanishes, you don't know which piece it was in.
            - Fixing as you go. Shrink first; the fix is easy once you can see the cause.
            - Giving up when the bug disappears. That's a clue, not a dead end: the last piece you took out is involved, so put it back.
            - Keeping a piece "because it might matter". Find out: run without it.
            """,
        UnderTheHood = """
            **Why removing works.** A bug needs a few things to be true at once: this value, that order, this method. Everything else is noise. Each piece you take out without losing the bug is noise gone for good, so the search shrinks with every run. The next lesson does the same by cutting in half.

            **Done by machines.** Researchers have built tools that shrink failing input on their own, trying smaller and smaller pieces until no part can be removed. The idea is called delta debugging. Testing libraries that make up inputs for you use the same trick, often called shrinking, to report the smallest input that fails.

            **Bug reports.** When you report a bug in someone else's tool, such as Unity or .NET, a minimal reproduction is what they ask for: it's the fastest way for anyone to see the problem for themselves. Writing one also catches the times when the bug was in your own code after all.

            **Take lines out safely.** The quickest way to take a line out, and put it back later, is to **comment out** the line (lesson 1.1.5): `//` in front of it, and it's still there when you need it. Work on a copy of the program, so the original stays as it was.
            """,
        Examples =
        [
            new WorkedExample(
                "The wage that won't stick",
                """
                Hero[] party = [new Hero(10)];
                Hero first = party[0];
                first.Gold += 5;
                Console.WriteLine(party[0].Gold);

                struct Hero(int gold)
                {
                    public int Gold { get; set; } = gold;
                }
                """,
                """
                This prints `10`.

                The minimal reproduction from the Concept. The tavern it came from had two heroes with names, a Tavern class that paid a wage, and two loops. One by one they came out, and each time the gold still didn't go up. What's left is four lines and a struct, and every one of them is needed: take any out and the program either won't compile or stops showing the bug.

                In four lines, the cause is easy to see. `Hero first = party[0];` copies the struct into first. `first.Gold += 5;` changes the copy. `party[0]` is untouched.

                **Try this:** change `struct Hero` to `class Hero`, and run it. It prints 15: first and party[0] are now two names for one object.
                """),
            new WorkedExample(
                "Shrinking the roster",
                """
                string[] typed = ["  ayla ", "BRAM", "cole"];
                List<string> roster = [];
                foreach (string entry in typed)
                {
                    string name = entry.Trim();
                    name.ToUpper();
                    if (name.Length > 0)
                    {
                        roster.Add(name);
                    }
                }

                roster.Sort();
                Console.WriteLine($"Roster: {string.Join(", ", roster)}");
                """,
                """
                This prints `Roster: ayla, BRAM, cole`, and the names should all be in capitals.

                Shrink it, one piece at a time, running after each:

                1. Take out `roster.Sort();`. Still small letters: it stays out.
                2. Take out the if, keeping its Add. Still small letters.
                3. Swap the three typed names for one, `"ayla"`, with no spaces, so Trim has nothing to do. Still small letters.
                4. Take out the list and the loop, and print the name. Still small letters.

                What's left:

                ```
                string name = "ayla";
                name.ToUpper();
                Console.WriteLine(name);
                ```

                It prints `ayla`, and now the cause can't hide: strings never change (lesson 1.9.6). ToUpper gives back a new string, and line 2 throws it away. The fix, in the roster too, is `name = name.ToUpper();`.

                **Try this:** make that fix in the roster program. It prints `Roster: AYLA, BRAM, COLE`.
                """),
            new WorkedExample(
                "Shrinking a crash",
                """
                List<string> quests = ["wolves", "ring"];
                try
                {
                    foreach (string quest in quests)
                    {
                        quests.Remove(quest);
                    }
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.GetType().Name);
                }
                """,
                """
                This prints `InvalidOperationException`.

                In the game, the journal's "clear finished quests" button crashed, deep inside sixty lines of quest-log code. Shrunk, this is all that's needed: a list, a foreach over it, and a Remove inside the loop. The cause is the rule from lesson 3.1.7: you can't change a list while foreach is walking it.

                The try and catch are only here so this example finishes calmly; the shrunk program you'd really work with would just crash, which is the bug showing itself.

                **Try this:** swap the foreach for `quests.RemoveAll(quest => quest.Length > 0);`. RemoveAll does the walking and the removing itself, safely, and nothing is thrown.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] hits = [10, 15, 21];
                string hero = "Ayla";
                int total = 0;
                foreach (int hit in hits)
                {
                    total += hit;
                }

                double average = total / hits.Length;
                Console.WriteLine($"{hero} averages {average:F1}");
                """,
                "It prints Ayla averages 15.0, and should say 15.3. Which piece can you take out and still show the bug?",
                ["The hero's name, from line 2 and the last line", "The line that works out average", "The line that adds each hit", "The array of hits"],
                0,
                "The name has nothing to do with the sum, so it can go. The other three are all part of the bug: whole-number division of total by the count."),
            new PredictQuestion(
                """
                Point start = new Point(2, 3);
                Point step = start;
                step.X += 1;
                Console.WriteLine($"{start.X} {step.X}");

                struct Point(int x, int y)
                {
                    public int X { get; set; } = x;
                    public int Y { get; set; } = y;
                }
                """,
                "What does this minimal reproduction print?",
                ["2 3", "3 3", "2 2", "3 2"],
                0,
                "Point is a struct, so step is a copy of start. Changing step.X leaves start.X at 2."),
            new PredictQuestion(
                """
                string title = "the drowned bell";
                title.ToUpper();
                Console.WriteLine(title);
                """,
                "What does this print?",
                ["the drowned bell", "THE DROWNED BELL", "The drowned bell", "Nothing: line 2 is an error"],
                0,
                "ToUpper gives back a new string and leaves title as it was. Line 2 throws the new string away, which compiles without a word."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.3.7.e1",
                Tier = ExerciseTier.Core,
                Title = "A minimal reproduction: the lost half",
                Prompt = """
                    A shop shows the average of two prices, 7 and 8, as 7.0. Write a minimal reproduction of the cause, in three lines at most: an int total of 7 + 8, a double average of total divided by 2, and a line that prints average with F1:

                    ```text
                    7.0
                    ```
                    """,
                ExpectedOutput = "7.0",
                MustContain = ["/ 2", ":F1}"],
                MustNotContain = ["7.0", "class", "foreach"],
                Hint = "int total = 7 + 8; then double average = total / 2; then print {average:F1}. Two ints divide as whole numbers before the answer becomes a double.",
                Solution = """
                    int total = 7 + 8;
                    double average = total / 2;
                    Console.WriteLine($"{average:F1}");
                    """,
            },
            new Exercise
            {
                Id = "4.3.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Shrink the tavern",
                Prompt = """
                    This is the tavern from the Concept: Ayla should end with 15 gold and Bram with 9, but neither gets paid. Shrink it to a minimal reproduction that still shows the bug: one hero, a struct Hero with just a Gold property, a method that adds 5 to the hero it's handed, and a line that prints the hero's gold afterwards. Keep Hero a struct, because a reproduction shows the bug; it doesn't fix it. It should print:

                    ```text
                    10
                    ```
                    """,
                StarterCode = """
                    Hero[] party = [new Hero("Ayla", 10), new Hero("Bram", 4)];
                    Tavern tavern = new Tavern(5);
                    foreach (Hero hero in party)
                    {
                        tavern.PayWage(hero);
                    }

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}: {hero.Gold} gold");
                    }

                    class Tavern(int wage)
                    {
                        public void PayWage(Hero hero)
                        {
                            hero.Gold += wage;
                        }
                    }

                    struct Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; set; } = gold;
                    }
                    """,
                ExpectedOutput = "10",
                MustContain = ["struct Hero"],
                MustNotContain = ["Tavern", "foreach", "Name", "Bram"],
                Hint = "Keep struct Hero(int gold) with only Gold. Make one hero with 10 gold, hand it to a small method such as void Pay(Hero someone) that adds 5, then print hero.Gold.",
                Solution = """
                    Hero hero = new Hero(10);
                    Pay(hero);
                    Console.WriteLine(hero.Gold);

                    void Pay(Hero someone)
                    {
                        someone.Gold += 5;
                    }

                    struct Hero(int gold)
                    {
                        public int Gold { get; set; } = gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A minimal reproduction: the shared bag",
                Prompt = """
                    A player says that emptying her bag also empties the backup she made of it. Write a minimal reproduction: a list called bag holding rope and torch, a variable backup set to bag, a line that clears bag, and a line that prints how many items backup holds:

                    ```text
                    Backup: 0
                    ```
                    """,
                ExpectedOutput = "Backup: 0",
                MustContain = ["backup = bag", ".Clear()"],
                MustNotContain = ["Backup: 0", "class"],
                Hint = "List<string> bag = [\"rope\", \"torch\"]; then List<string> backup = bag;. Both names refer to one list (lesson 2.5.2), so clearing it through one empties it for both.",
                Solution = """
                    List<string> bag = ["rope", "torch"];
                    List<string> backup = bag;
                    bag.Clear();
                    Console.WriteLine($"Backup: {backup.Count}");
                    """,
            },
            new Exercise
            {
                Id = "4.3.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Now fix the tavern",
                Prompt = """
                    The reproduction from exercise 2 showed the cause: a struct is copied when it's handed to a method, so PayWage pays a copy. Fix the tavern itself, so it prints:

                    ```text
                    Ayla: 15 gold
                    Bram: 9 gold
                    ```
                    """,
                StarterCode = """
                    Hero[] party = [new Hero("Ayla", 10), new Hero("Bram", 4)];
                    Tavern tavern = new Tavern(5);
                    foreach (Hero hero in party)
                    {
                        tavern.PayWage(hero);
                    }

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}: {hero.Gold} gold");
                    }

                    class Tavern(int wage)
                    {
                        public void PayWage(Hero hero)
                        {
                            hero.Gold += wage;
                        }
                    }

                    struct Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; set; } = gold;
                    }
                    """,
                ExpectedOutput = "Ayla: 15 gold\nBram: 9 gold",
                MustContain = ["class Hero"],
                MustNotContain = ["struct Hero"],
                Hint = "A hero's gold is meant to change, and to be the same hero wherever it's passed. That's a class, not a struct (lesson 2.11.7).",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 10), new Hero("Bram", 4)];
                    Tavern tavern = new Tavern(5);
                    foreach (Hero hero in party)
                    {
                        tavern.PayWage(hero);
                    }

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}: {hero.Gold} gold");
                    }

                    class Tavern(int wage)
                    {
                        public void PayWage(Hero hero)
                        {
                            hero.Gold += wage;
                        }
                    }

                    class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; set; } = gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the same slot three times",
                Prompt = """
                    Without looking back, write a minimal reproduction of the closure trap from lesson 3.6.7: a list of Action, a for loop from 0 to 2 that adds a lambda printing i, and a foreach that runs each one. It shows the bug:

                    ```text
                    3
                    3
                    3
                    ```
                    """,
                ExpectedOutput = "3\n3\n3",
                MustContain = ["List<Action>", "for (", "actions.Add(() =>"],
                MustNotContain = ["class"],
                Hint = "for (int i = 0; i < 3; i++) { actions.Add(() => Console.WriteLine(i)); }, then foreach (Action action in actions) { action(); }. All three lambdas share the one i.",
                Solution = """
                    List<Action> actions = [];
                    for (int i = 0; i < 3; i++)
                    {
                        actions.Add(() => Console.WriteLine(i));
                    }

                    foreach (Action action in actions)
                    {
                        action();
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Shrink the receipt",
                Prompt = """
                    The market stall says Bram's bill doesn't match his receipt, though 0.1 and 0.2 silver make 0.3. Shrink the program to a one-line minimal reproduction that prints whether 0.1 + 0.2 equals 0.3:

                    ```text
                    False
                    ```
                    """,
                StarterCode = """
                    double[] prices = [0.1, 0.2];
                    double total = 0;
                    foreach (double price in prices)
                    {
                        total += price;
                    }

                    string customer = "Bram";
                    int visits = 3;
                    if (total == 0.3)
                    {
                        Console.WriteLine($"{customer} pays exactly 0.3 silver. Visit {visits}.");
                    }
                    else
                    {
                        Console.WriteLine($"{customer}'s bill doesn't match the receipt.");
                    }
                    """,
                ExpectedOutput = "False",
                MustContain = ["0.1 + 0.2"],
                MustNotContain = ["customer", "visits", "foreach", "receipt"],
                Hint = "The customer, the visits and the loop can all go. What's left is one comparison, printed: Console.WriteLine(0.1 + 0.2 == 0.3);. Lesson 1.10.6 explains why it's false.",
                Solution = """
                    Console.WriteLine(0.1 + 0.2 == 0.3);
                    """,
            },
            new Exercise
            {
                Id = "4.3.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A minimal reproduction: counted too late",
                Prompt = """
                    A player rolled a 3 and a 6, and the game counted the sixes, then she rolled another 6, and the count came out as 2. Write a minimal reproduction: a list of rolls holding 3 and 6, a query with Where for the sixes, a line that adds another 6 to the list, and a line that prints the query's Count():

                    ```text
                    2
                    ```
                    """,
                ExpectedOutput = "2",
                MustContain = [".Where(", ".Add(6)", ".Count()"],
                MustNotContain = ["Console.WriteLine(2)", "class"],
                Hint = "The query is only a recipe until Count() runs it (lesson 3.8.9), and by then the list holds the new 6.",
                Solution = """
                    List<int> rolls = [3, 6];
                    IEnumerable<int> sixes = rolls.Where(roll => roll == 6);
                    rolls.Add(6);
                    Console.WriteLine(sixes.Count());
                    """,
            },
            new Exercise
            {
                Id = "4.3.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The hotkeys",
                Prompt = """
                    Each hotkey should cast its own spell, but the program crashes with `IndexOutOfRangeException: Index was outside the bounds of the array.` before printing anything. On a copy, shrink it until the cause is plain; you should get down to a loop that adds lambdas and one call. Then fix the original, so it prints:

                    ```text
                    Hotkey 1: Spark for 3 mana
                    Hotkey 2: Frost for 5 mana
                    Hotkey 3: Gale for 4 mana
                    Mana after casting all three: 8
                    ```
                    """,
                StarterCode = """
                    string[] spells = ["Spark", "Frost", "Gale"];
                    int[] costs = [3, 5, 4];
                    List<Func<string>> hotkeys = [];
                    for (int i = 0; i < spells.Length; i++)
                    {
                        hotkeys.Add(() => $"{spells[i]} for {costs[i]} mana");
                    }

                    int mana = 20;
                    for (int key = 0; key < hotkeys.Count; key++)
                    {
                        Console.WriteLine($"Hotkey {key + 1}: {hotkeys[key]()}");
                        mana -= costs[key];
                    }

                    Console.WriteLine($"Mana after casting all three: {mana}");
                    """,
                ExpectedOutput = "Hotkey 1: Spark for 3 mana\nHotkey 2: Frost for 5 mana\nHotkey 3: Gale for 4 mana\nMana after casting all three: 8",
                MustContain = ["hotkeys.Add(() =>"],
                Hint = "Shrunk, it's lesson 3.6.7's trap: every lambda shares the one i, which is 3 by the time any of them runs, and spells[3] is past the end. Give each pass its own copy of i.",
                Solution = """
                    string[] spells = ["Spark", "Frost", "Gale"];
                    int[] costs = [3, 5, 4];
                    List<Func<string>> hotkeys = [];
                    for (int i = 0; i < spells.Length; i++)
                    {
                        int spell = i;
                        hotkeys.Add(() => $"{spells[spell]} for {costs[spell]} mana");
                    }

                    int mana = 20;
                    for (int key = 0; key < hotkeys.Count; key++)
                    {
                        Console.WriteLine($"Hotkey {key + 1}: {hotkeys[key]()}");
                        mana -= costs[key];
                    }

                    Console.WriteLine($"Mana after casting all three: {mana}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.3.7.d1",
                Prompt = """
                    The gate didn't know Ayla when she typed her name with spaces around it. Shrunk to a minimal reproduction, these lines still show the bug: it prints `I don't know '  Ayla '.` Fix it so it prints:

                    ```text
                    Welcome back, Ayla.
                    ```
                    """,
                BrokenCode = """
                    string typed = "  Ayla ";
                    typed.Trim();
                    if (typed == "Ayla")
                    {
                        Console.WriteLine("Welcome back, Ayla.");
                    }
                    else
                    {
                        Console.WriteLine($"I don't know '{typed}'.");
                    }
                    """,
                ExpectedOutput = "Welcome back, Ayla.",
                Hint = "Like ToUpper, Trim gives back a new string and leaves the old one alone. Line 2 throws the trimmed one away.",
                Solution = """
                    string typed = "  Ayla ";
                    typed = typed.Trim();
                    if (typed == "Ayla")
                    {
                        Console.WriteLine("Welcome back, Ayla.");
                    }
                    else
                    {
                        Console.WriteLine($"I don't know '{typed}'.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a minimal reproduction?",
                null,
                ["The smallest program that still shows a bug", "A copy of the whole program with the bug fixed", "A list of the steps that caused the bug", "The shortest error message"],
                0,
                "Everything that isn't needed to show the bug is taken out, so the cause has nowhere to hide."),
            new QuizQuestion(
                "While shrinking, you take a line out and the bug disappears. What does that tell you?",
                null,
                ["That line is part of the bug: put it back", "The bug is fixed", "The line was useless all along", "Shrinking doesn't work for this bug"],
                0,
                "A piece whose removal makes the bug vanish is one the bug needs. Put it back, and look closely at it."),
            new QuizQuestion(
                "Why take out only one piece at a time?",
                null,
                ["So when the bug changes or goes, you know which piece did it", "The compiler only allows one change per run", "To keep the program the same length", "It makes the program run faster"],
                0,
                "With two pieces out at once, a vanished bug could be in either of them, and you'd have to find out which all over again."),
            new QuizQuestion(
                "While shrinking, the program starts crashing instead of printing the wrong gold. What now?",
                null,
                ["You've found a different bug: put the last piece back and shrink something else", "Keep going: a crash is closer", "Fix the crash first, then carry on", "Start shrinking again from the beginning"],
                0,
                "A minimal reproduction must show the same bug you started with. A new kind of failure means the last change did more than remove noise."),
            new QuizQuestion(
                "Why do the makers of tools ask for a minimal reproduction in a bug report?",
                null,
                ["Anyone can run it and see the bug in seconds, with nothing else in the way", "It's shorter to email", "It proves the bug isn't in your code", "They can't read long programs"],
                0,
                "A few lines show the problem at once. And writing them often shows the bug was in your own code after all."),
        ],
        RecapCards =
        [
            new RecapCard("4.3.7.c1", "What is a minimal reproduction?", "The smallest program that still shows a bug, with everything else taken out, so the cause has nowhere to hide."),
            new RecapCard("4.3.7.c2", "How do you shrink a reproduction?", "Take out one piece at a time and run it. Keep the piece out if the bug is still there, the same way; put it back if not."),
            new RecapCard("4.3.7.c3", "While shrinking, the bug vanishes. What do you do?", "Put back the piece you just took out: the bug needs it, so look closely at it."),
            new RecapCard("4.3.7.c4", "Why swap typing and big data for values written in?", "They're inputs you can't repeat or don't need. A few values written in show the bug the same way every time."),
        ],
    };

    private static LessonContent BisectingHalvingTheSearch() => new()
    {
        LessonId = "4.3.8",
        Concept = """
            Some reproductions can't be shrunk by taking pieces out: a save that goes wrong after 500 turns, a quest table of 200 rows, a fight log of a thousand lines. Somewhere in there, things go from right to wrong, and trying each place in turn could take hundreds of tries.

            To **bisect** is to find a bug by halving where it could be, again and again: test the middle, and keep the half that's wrong. Lesson 1.6.2 did it once with a breakpoint: put one halfway down, and if the values are already wrong there, the bug is above it. This lesson makes it a method, for data, turns and code alike.

            **Why you'd want it.** Halving is astonishingly quick. 200 rows take at most 8 tests, because 200 can only be halved 8 times before there's 1 left. A thousand turns take 10, and a million take 20.

            Think of guessing a number from 1 to 100, when you're told "higher" or "lower" after each guess. Guess 50, then 25 or 75, and so on, and you never need more than 7 guesses.

            **The method:**

            1. Find a point that's known to be good and one that's known to be bad: loading no rows works; loading all of them fails.
            2. Test the middle.
            3. If the middle is bad, it becomes the new bad end. If it's good, it becomes the new good end.
            4. Repeat until the two ends are next to each other. The bad end is where it first goes wrong.

            **The smallest program.** One row of this quest table breaks the loader, and each test loads the first few rows:

            ```
            string[] rows = ["Wolves,20", "Lost ring,35", "Rats,10", "Old well,15", "Bandits,4O", "Bell,60", "Mill,25", "Crypt,80"];

            int good = 0;
            int bad = rows.Length;
            while (bad - good > 1)
            {
                int middle = (good + bad) / 2;
                bool works = LoadsFine(rows, middle);
                Console.WriteLine($"First {middle} rows: {(works ? "fine" : "broken")}");
                if (works)
                {
                    good = middle;
                }
                else
                {
                    bad = middle;
                }
            }

            Console.WriteLine($"Row {bad} breaks it: {rows[bad - 1]}");

            bool LoadsFine(string[] table, int count)
            {
                for (int i = 0; i < count; i++)
                {
                    if (!int.TryParse(table[i].Split(',')[1], out _))
                    {
                        return false;
                    }
                }

                return true;
            }
            ```

            ```text
            First 4 rows: fine
            First 6 rows: broken
            First 5 rows: broken
            Row 5 breaks it: Bandits,4O
            ```

            **Piece by piece:**

            - good and bad are the ends: 0 rows is known to load, and all 8 is known not to.
            - Each trip tests the middle, and moves one end there. The rows between good and bad are the only ones still under suspicion.
            - The loop stops when bad is one more than good. Then good rows load and good + 1 rows don't, so row bad is the culprit: the letter O typed where a 0 belongs.
            - LoadsFine is the test. `out _` throws away the number TryParse reads (lesson 1.12.2), because the test only asks whether every row can be read.

            Here, three tests found it among eight rows. Each row could also be checked on its own, but bisecting doesn't need that: it only needs a test that says "good" or "bad" for the first so many rows, or turns, or changes, however slow that test is.

            **The rules:**

            1. Check both ends first: the good end really is good, and the bad end really is bad.
            2. Test exactly the middle, and write each result down.
            3. Keep the half between the last good and the first bad.
            4. Stop when good and bad are next to each other.
            5. Bisect only something that goes from good to bad once and stays bad. Every count of rows that includes the broken row fails, so the rows are fine.

            **Code, too.** In a long method, a breakpoint halfway down tells you whether the values are still right there. Right? The bug is below, so try halfway down the rest. Wrong? It's above. Commenting out half the rooms of a dungeon works the same way.

            **Common mistakes:**

            - Not checking the good end. If it was never good, halving finds nothing useful.
            - The wrong end moved: `good = middle` for a failed test sends the search into the half without the bug.
            - Stopping too soon, with `bad - good > 2`, or never stopping, with `bad - good > 0`.
            - A bug that comes and goes. One test that passes by luck sends the search the wrong way: reproduce it first (lesson 4.3.2).
            - Two bugs. Bisecting finds where things first go wrong; fix that, then bisect again.
            """,
        UnderTheHood = """
            **Why it's so fast.** Each test throws away half of what's left. From 200, the rows still under suspicion go 100, 50, 25, 13, 7, 4, 2, 1: eight tests. Doubling the search only adds one more test, which is why a million rows take just 20.

            **Bisecting history.** The same works on a program's changes. If the game worked last week and doesn't today, and 30 changes were made in between, try the program as it was after change 15. Git, the tool unit 5.11 teaches for keeping every version of a project, has a command called bisect that picks the middle change for you each time and checks it out.

            **One turning point.** Halving works when everything before some point is good and everything from it on is bad. If good and bad were mixed up, a test in the middle couldn't say which half to keep. That's why each test starts from the beginning: once a run includes the broken row, or the broken turn, every longer run fails too.

            **The same halving elsewhere.** Finding a word in a paper dictionary works by halving, and unit 15.3 uses it to find a value in a sorted list, where it's called binary search.
            """,
        Examples =
        [
            new WorkedExample(
                "The broken row",
                """
                string[] rows = ["Wolves,20", "Lost ring,35", "Rats,10", "Old well,15", "Bandits,4O", "Bell,60", "Mill,25", "Crypt,80"];

                int good = 0;
                int bad = rows.Length;
                while (bad - good > 1)
                {
                    int middle = (good + bad) / 2;
                    bool works = LoadsFine(rows, middle);
                    Console.WriteLine($"First {middle} rows: {(works ? "fine" : "broken")}");
                    if (works)
                    {
                        good = middle;
                    }
                    else
                    {
                        bad = middle;
                    }
                }

                Console.WriteLine($"Row {bad} breaks it: {rows[bad - 1]}");

                bool LoadsFine(string[] table, int count)
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (!int.TryParse(table[i].Split(',')[1], out _))
                        {
                            return false;
                        }
                    }

                    return true;
                }
                """,
                """
                This prints:

                ```text
                First 4 rows: fine
                First 6 rows: broken
                First 5 rows: broken
                Row 5 breaks it: Bandits,4O
                ```

                The program from the Concept. good is 0 and bad is 8. The middle, 4, loads, so good becomes 4. Between 4 and 8 the middle is 6, which fails, so bad becomes 6. Between 4 and 6 it's 5, which fails, so bad becomes 5. Now good and bad are neighbours: the first 4 rows load and the first 5 don't.

                Row 5's reward is `4O`, with a capital O. On screen it looks just like 40, which is why reading the table never found it.

                **Try this:** change `"Bandits,4O"` to `"Bandits,40"` and break the last row instead, with `"Crypt,8O"`. Predict the tests before you run it: 4, 6, 7, then row 8.
                """),
            new WorkedExample(
                "After how many turns?",
                """
                int good = 0;
                int bad = 1000;
                while (bad - good > 1)
                {
                    int middle = (good + bad) / 2;
                    bool saveIsGood = SaveIsGood(middle);
                    Console.WriteLine($"{middle} turns: {(saveIsGood ? "good" : "bad")}");
                    if (saveIsGood)
                    {
                        good = middle;
                    }
                    else
                    {
                        bad = middle;
                    }
                }

                Console.WriteLine($"Turn {bad} is the first with a bad save.");

                bool SaveIsGood(int turns)
                {
                    int arrows = 60;
                    for (int turn = 1; turn <= turns; turn++)
                    {
                        arrows--;
                        if (turn % 10 == 0)
                        {
                            arrows += 5;
                        }

                        if (arrows < 0)
                        {
                            return false;
                        }
                    }

                    return true;
                }
                """,
                """
                This prints:

                ```text
                500 turns: bad
                250 turns: bad
                125 turns: bad
                62 turns: good
                93 turns: good
                109 turns: good
                117 turns: bad
                113 turns: good
                115 turns: good
                116 turns: bad
                Turn 116 is the first with a bad save.
                ```

                A player's save after a long session shows a negative number of arrows. SaveIsGood plays the game from the start for that many turns, and says whether the arrows ever went below 0. In a real game, a test like that could take seconds, so testing each of a thousand turns in turn isn't an option. Halving needs ten.

                Turn 116 is where the arrows first go below 0: the hero shoots one a turn and buys five every tenth turn, so she runs out, and nothing stops her shooting with an empty quiver. Now there's one turn to put a conditional breakpoint on (lesson 4.3.3): `turn == 116`.

                **Try this:** start the arrows at 80, and predict whether the number of tests changes. (It doesn't: it's still about ten for a thousand turns.)
                """),
            new WorkedExample(
                "Halving a calculation",
                """
                int attack = 20;
                int might = 6;
                int armour = 9;
                int level = 4;
                int rage = 6;

                int raw = attack + might;
                int scaled = raw + raw * level * 5 / 100;
                int blocked = scaled - armour;
                int floored = Math.Max(1, blocked);
                int withCrit = floored * 2;
                int withRage = withCrit + rage;
                int capped = Math.Min(withRage, 99);
                Console.WriteLine($"Damage: {capped}");
                """,
                """
                This prints `Damage: 50`, the number the rule book gives for a critical hit with these stats.

                The rule book lists every step's value: raw 26, scaled 31, blocked 22, floored 22, withCrit 44, withRage 50, capped 50. When a result like this is wrong, you don't need a breakpoint on every line. Put one halfway, on line 11, `int withCrit = ...`: the Variables list shows raw, scaled, blocked and floored. If they match the book, the bug is in the lines below; if one doesn't, it's above. Then put the next breakpoint halfway through the half that's left.

                Seven steps take three breakpoints at most, and each stop is just a comparison with the book.

                **Try this:** change `+ rage` to `- rage`, and bisect it with breakpoints on lines 11 and then 13. At line 13, withRage is 38 where the book says 50: the bug is on line 12.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int good = 0;
                int bad = 64;
                int tests = 0;
                while (bad - good > 1)
                {
                    int middle = (good + bad) / 2;
                    tests++;
                    if (middle < 40)
                    {
                        good = middle;
                    }
                    else
                    {
                        bad = middle;
                    }
                }

                Console.WriteLine($"{bad} after {tests} tests");
                """,
                "Everything below 40 is good. What does this print?",
                ["40 after 6 tests", "40 after 40 tests", "39 after 6 tests", "32 after 1 test"],
                0,
                "The middles go 32, 48, 40, 36, 38 and 39, and then bad is 40 with good just below it. 64 can be halved 6 times."),
            new PredictQuestion(
                """
                int good = 0;
                int bad = 16;
                while (bad - good > 1)
                {
                    int middle = (good + bad) / 2;
                    if (middle < 11)
                    {
                        bad = middle;
                    }
                    else
                    {
                        good = middle;
                    }
                }

                Console.WriteLine(bad);
                """,
                "Everything below 11 is good, but the ends are moved the wrong way round. What does it print?",
                ["1", "11", "16", "0"],
                0,
                "A good middle should move good, but here it moves bad: 8, then 4, 2 and 1. The search throws away the half with the bug every time."),
            new PredictQuestion(
                """
                int good = 0;
                int bad = 8;
                while (bad - good > 0)
                {
                    int middle = (good + bad) / 2;
                    if (middle < 5)
                    {
                        good = middle;
                    }
                    else
                    {
                        bad = middle;
                    }
                }

                Console.WriteLine(bad);
                """,
                "The loop's condition is bad - good > 0. What happens?",
                ["It never ends", "It prints 5", "It prints 4", "It crashes"],
                0,
                "Once good is 4 and bad is 5, the middle is 4 again, which is good, so nothing changes, and 5 - 4 is still more than 0. The loop must stop when the ends are neighbours: bad - good > 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.3.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first bisect",
                Prompt = """
                    Write a bisect that finds the first count that fails, between 0 (known to work) and 40 (known to fail). For the test, use this method, which stands in for loading that many rows:

                    ```
                    bool Works(int count) => count < 23;
                    ```

                    Print each middle you test, with whether it works or is broken, then the answer:

                    ```text
                    20: works
                    30: broken
                    25: broken
                    22: works
                    23: broken
                    The first broken count is 23.
                    ```
                    """,
                ExpectedOutput = "20: works\n30: broken\n25: broken\n22: works\n23: broken\nThe first broken count is 23.",
                MustContain = ["while (bad - good > 1)", "bool Works(int count) => count < 23;"],
                MustNotContain = ["20: works", "is 23."],
                Hint = "good = 0 and bad = 40. In the loop, middle is (good + bad) / 2; a middle that works moves good, and one that doesn't moves bad. After the loop, bad is the answer.",
                Solution = """
                    int good = 0;
                    int bad = 40;
                    while (bad - good > 1)
                    {
                        int middle = (good + bad) / 2;
                        bool works = Works(middle);
                        Console.WriteLine($"{middle}: {(works ? "works" : "broken")}");
                        if (works)
                        {
                            good = middle;
                        }
                        else
                        {
                            bad = middle;
                        }
                    }

                    Console.WriteLine($"The first broken count is {bad}.");

                    bool Works(int count) => count < 23;
                    """,
            },
            new Exercise
            {
                Id = "4.3.8.e2",
                Tier = ExerciseTier.Core,
                Title = "The wrong half",
                Prompt = """
                    Row 6 of this table is broken, but the bisect blames row 1. Find what it does with each answer, and fix it so it prints:

                    ```text
                    Row 6 breaks it: Bell,6O
                    ```
                    """,
                StarterCode = """
                    string[] rows = ["Wolves,20", "Lost ring,35", "Rats,10", "Old well,15", "Bandits,40", "Bell,6O", "Mill,25", "Crypt,80"];

                    int good = 0;
                    int bad = rows.Length;
                    while (bad - good > 1)
                    {
                        int middle = (good + bad) / 2;
                        if (LoadsFine(rows, middle))
                        {
                            bad = middle;
                        }
                        else
                        {
                            good = middle;
                        }
                    }

                    Console.WriteLine($"Row {bad} breaks it: {rows[bad - 1]}");

                    bool LoadsFine(string[] table, int count)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (!int.TryParse(table[i].Split(',')[1], out _))
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    """,
                ExpectedOutput = "Row 6 breaks it: Bell,6O",
                MustContain = ["while (bad - good > 1)"],
                MustNotContain = ["Row 6"],
                Hint = "When the first few rows load fine, the broken row is further on, so the good end should move up to the middle. Here a fine middle moves the bad end.",
                Solution = """
                    string[] rows = ["Wolves,20", "Lost ring,35", "Rats,10", "Old well,15", "Bandits,40", "Bell,6O", "Mill,25", "Crypt,80"];

                    int good = 0;
                    int bad = rows.Length;
                    while (bad - good > 1)
                    {
                        int middle = (good + bad) / 2;
                        if (LoadsFine(rows, middle))
                        {
                            good = middle;
                        }
                        else
                        {
                            bad = middle;
                        }
                    }

                    Console.WriteLine($"Row {bad} breaks it: {rows[bad - 1]}");

                    bool LoadsFine(string[] table, int count)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (!int.TryParse(table[i].Split(',')[1], out _))
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.8.e3",
                Tier = ExerciseTier.Core,
                Title = "How many tests?",
                Prompt = """
                    Write a program that works out how many tests a bisect needs for 8, 200, 1,000 and 1,000,000 rows. For each, keep halving the number of rows still under suspicion, rounding up, with `(size + 1) / 2`, counting the halvings until 1 is left:

                    ```text
                    8 rows: 3 tests
                    200 rows: 8 tests
                    1,000 rows: 10 tests
                    1,000,000 rows: 20 tests
                    ```
                    """,
                ExpectedOutput = "8 rows: 3 tests\n200 rows: 8 tests\n1,000 rows: 10 tests\n1,000,000 rows: 20 tests",
                MustContain = ["(size + 1) / 2", "while ("],
                MustNotContain = ["20 tests", "10 tests"],
                Hint = "An int[] of the four sizes. For each, copy it into size, count with a while loop that runs while size > 1, and print the rows with {rows:N0}.",
                Solution = """
                    int[] sizes = [8, 200, 1000, 1000000];
                    foreach (int rows in sizes)
                    {
                        int size = rows;
                        int tests = 0;
                        while (size > 1)
                        {
                            size = (size + 1) / 2;
                            tests++;
                        }

                        Console.WriteLine($"{rows:N0} rows: {tests} tests");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Stopped too soon",
                Prompt = """
                    A torch burns 2 in every room, and 1 more in every fourth room, where bats beat at it. This bisect should find the first room where a torch of 30 has run out:

                    ```text
                    The torch runs out in room 14.
                    ```

                    It says room 15. Put a breakpoint on the line after the loop and look at good and bad, then fix the loop.
                    """,
                StarterCode = """
                    int good = 0;
                    int bad = 20;
                    while (bad - good > 2)
                    {
                        int middle = (good + bad) / 2;
                        if (TorchLasts(middle))
                        {
                            good = middle;
                        }
                        else
                        {
                            bad = middle;
                        }
                    }

                    Console.WriteLine($"The torch runs out in room {bad}.");

                    bool TorchLasts(int rooms)
                    {
                        int torch = 30;
                        for (int room = 1; room <= rooms; room++)
                        {
                            torch -= 2;
                            if (room % 4 == 0)
                            {
                                torch -= 1;
                            }
                        }

                        return torch >= 0;
                    }
                    """,
                ExpectedOutput = "The torch runs out in room 14.",
                MustContain = ["while (bad - good > 1)"],
                MustNotContain = ["room 14"],
                Hint = "After the loop, good is 13 and bad is 15: there's still one room, 14, between them that hasn't been tested. The search is only over when they're neighbours.",
                Solution = """
                    int good = 0;
                    int bad = 20;
                    while (bad - good > 1)
                    {
                        int middle = (good + bad) / 2;
                        if (TorchLasts(middle))
                        {
                            good = middle;
                        }
                        else
                        {
                            bad = middle;
                        }
                    }

                    Console.WriteLine($"The torch runs out in room {bad}.");

                    bool TorchLasts(int rooms)
                    {
                        int torch = 30;
                        for (int room = 1; room <= rooms; room++)
                        {
                            torch -= 2;
                            if (room % 4 == 0)
                            {
                                torch -= 1;
                            }
                        }

                        return torch >= 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the broken row",
                Prompt = """
                    Without looking back, write the quest table bisect for these rows, with a method `bool LoadsFine(string[] table, int count)` that says whether the first count rows' rewards can all be read as numbers:

                    ```
                    ["Wolves,20", "Lost ring,35", "Rats,ten", "Old well,15", "Bandits,40", "Bell,60", "Mill,25", "Crypt,80"]
                    ```

                    Print each test, then the row that breaks it:

                    ```text
                    First 4 rows: broken
                    First 2 rows: fine
                    First 3 rows: broken
                    Row 3 breaks it: Rats,ten
                    ```
                    """,
                ExpectedOutput = "First 4 rows: broken\nFirst 2 rows: fine\nFirst 3 rows: broken\nRow 3 breaks it: Rats,ten",
                MustContain = ["bool LoadsFine(string[] table, int count)", "while (bad - good > 1)"],
                MustNotContain = ["First 4 rows", "Row 3 breaks"],
                Hint = "LoadsFine loops over the first count rows, splits each on the comma, and returns false the moment int.TryParse can't read the second part. good starts at 0 and bad at rows.Length.",
                Solution = """
                    string[] rows = ["Wolves,20", "Lost ring,35", "Rats,ten", "Old well,15", "Bandits,40", "Bell,60", "Mill,25", "Crypt,80"];

                    int good = 0;
                    int bad = rows.Length;
                    while (bad - good > 1)
                    {
                        int middle = (good + bad) / 2;
                        bool works = LoadsFine(rows, middle);
                        Console.WriteLine($"First {middle} rows: {(works ? "fine" : "broken")}");
                        if (works)
                        {
                            good = middle;
                        }
                        else
                        {
                            bad = middle;
                        }
                    }

                    Console.WriteLine($"Row {bad} breaks it: {rows[bad - 1]}");

                    bool LoadsFine(string[] table, int count)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (!int.TryParse(table[i].Split(',')[1], out _))
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A good end that wasn't",
                Prompt = """
                    This bisect starts with good at 1, sure that the first row is fine. It isn't, and the bisect blames row 2. Check both ends before you trust them, fix where the search starts, and make it print:

                    ```text
                    Row 1 breaks it: Wolves,2O
                    ```
                    """,
                StarterCode = """
                    string[] rows = ["Wolves,2O", "Lost ring,35", "Rats,10", "Old well,15", "Bandits,40", "Bell,60", "Mill,25", "Crypt,80"];

                    int good = 1;
                    int bad = rows.Length;
                    while (bad - good > 1)
                    {
                        int middle = (good + bad) / 2;
                        if (LoadsFine(rows, middle))
                        {
                            good = middle;
                        }
                        else
                        {
                            bad = middle;
                        }
                    }

                    Console.WriteLine($"Row {bad} breaks it: {rows[bad - 1]}");

                    bool LoadsFine(string[] table, int count)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (!int.TryParse(table[i].Split(',')[1], out _))
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    """,
                ExpectedOutput = "Row 1 breaks it: Wolves,2O",
                MustNotContain = ["int good = 1;", "Row 1 breaks"],
                Hint = "LoadsFine(rows, 1) is false, so 1 was never a good end. The only count sure to load is 0 rows.",
                Solution = """
                    string[] rows = ["Wolves,2O", "Lost ring,35", "Rats,10", "Old well,15", "Bandits,40", "Bell,60", "Mill,25", "Crypt,80"];

                    int good = 0;
                    int bad = rows.Length;
                    while (bad - good > 1)
                    {
                        int middle = (good + bad) / 2;
                        if (LoadsFine(rows, middle))
                        {
                            good = middle;
                        }
                        else
                        {
                            bad = middle;
                        }
                    }

                    Console.WriteLine($"Row {bad} breaks it: {rows[bad - 1]}");

                    bool LoadsFine(string[] table, int count)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (!int.TryParse(table[i].Split(',')[1], out _))
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The merchant's bad day",
                Prompt = """
                    A merchant starts with 40 gold, pays 3 in rent every day, and earns 10 on every 7th day, after the rent. Write `bool Solvent(int days)`, which plays the days from the first and gives back false as soon as the gold drops below 0. Then bisect between 0 days and 200 to find the first day the merchant runs out, printing each test:

                    ```text
                    100 days: broke
                    50 days: broke
                    25 days: broke
                    12 days: solvent
                    18 days: solvent
                    21 days: solvent
                    23 days: solvent
                    24 days: broke
                    The merchant first runs out on day 24.
                    ```
                    """,
                ExpectedOutput = "100 days: broke\n50 days: broke\n25 days: broke\n12 days: solvent\n18 days: solvent\n21 days: solvent\n23 days: solvent\n24 days: broke\nThe merchant first runs out on day 24.",
                MustContain = ["bool Solvent(int days)", "while (bad - good > 1)"],
                MustNotContain = ["day 24", "100 days"],
                Hint = "Solvent loops from day 1 to days: take 3, add 10 when day % 7 == 0, and return false if the gold is below 0. The bisect is the same shape as this lesson's, with good = 0 and bad = 200.",
                Solution = """
                    int good = 0;
                    int bad = 200;
                    while (bad - good > 1)
                    {
                        int middle = (good + bad) / 2;
                        bool solvent = Solvent(middle);
                        Console.WriteLine($"{middle} days: {(solvent ? "solvent" : "broke")}");
                        if (solvent)
                        {
                            good = middle;
                        }
                        else
                        {
                            bad = middle;
                        }
                    }

                    Console.WriteLine($"The merchant first runs out on day {bad}.");

                    bool Solvent(int days)
                    {
                        int gold = 40;
                        for (int day = 1; day <= days; day++)
                        {
                            gold -= 3;
                            if (day % 7 == 0)
                            {
                                gold += 10;
                            }

                            if (gold < 0)
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Two bugs in the formula",
                Prompt = """
                    This damage formula should give 50, as the third example's does. It prints `Damage: -4`. The rule book's value for every step is:

                    ```text
                    raw 26, scaled 31, blocked 22, floored 22, withCrit 44, withRage 50, capped 50
                    ```

                    Bisect it with breakpoints in the Scratchpad: halfway first, then halfway through the half that's wrong. There are two bugs. Fix the first one you find, run it again, and bisect again for the second, until it prints:

                    ```text
                    Damage: 50
                    ```
                    """,
                StarterCode = """
                    int attack = 20;
                    int might = 6;
                    int armour = 9;
                    int level = 4;
                    int rage = 6;

                    int raw = attack + might;
                    int scaled = raw * level * 5 / 100;
                    int blocked = scaled - armour;
                    int floored = Math.Max(1, blocked);
                    int withCrit = floored * 2;
                    int withRage = withCrit - rage;
                    int capped = Math.Min(withRage, 99);
                    Console.WriteLine($"Damage: {capped}");
                    """,
                ExpectedOutput = "Damage: 50",
                MustContain = ["int raw = attack + might;", "Math.Min(withRage, 99)"],
                Hint = "A breakpoint on the withCrit line shows scaled is 5, not 31: the level bonus is added to raw, not instead of it. Once that's fixed, withRage is 38: rage is added, not taken away.",
                Solution = """
                    int attack = 20;
                    int might = 6;
                    int armour = 9;
                    int level = 4;
                    int rage = 6;

                    int raw = attack + might;
                    int scaled = raw + raw * level * 5 / 100;
                    int blocked = scaled - armour;
                    int floored = Math.Max(1, blocked);
                    int withCrit = floored * 2;
                    int withRage = withCrit + rage;
                    int capped = Math.Min(withRage, 99);
                    Console.WriteLine($"Damage: {capped}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.3.8.d1",
                Prompt = """
                    The bisect finds the right place, then names the wrong row: it prints `Row 4 breaks it: Old well,15`, the last row that loads. Make it name the first row that breaks the loader:

                    ```text
                    Row 5 breaks it: Bandits,4O
                    ```
                    """,
                BrokenCode = """
                    string[] rows = ["Wolves,20", "Lost ring,35", "Rats,10", "Old well,15", "Bandits,4O", "Bell,60", "Mill,25", "Crypt,80"];

                    int good = 0;
                    int bad = rows.Length;
                    while (bad - good > 1)
                    {
                        int middle = (good + bad) / 2;
                        if (LoadsFine(rows, middle))
                        {
                            good = middle;
                        }
                        else
                        {
                            bad = middle;
                        }
                    }

                    Console.WriteLine($"Row {good} breaks it: {rows[good - 1]}");

                    bool LoadsFine(string[] table, int count)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (!int.TryParse(table[i].Split(',')[1], out _))
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    """,
                ExpectedOutput = "Row 5 breaks it: Bandits,4O",
                Hint = "When the loop ends, good rows load and bad rows don't. Which of the two is the first row that breaks it?",
                Solution = """
                    string[] rows = ["Wolves,20", "Lost ring,35", "Rats,10", "Old well,15", "Bandits,4O", "Bell,60", "Mill,25", "Crypt,80"];

                    int good = 0;
                    int bad = rows.Length;
                    while (bad - good > 1)
                    {
                        int middle = (good + bad) / 2;
                        if (LoadsFine(rows, middle))
                        {
                            good = middle;
                        }
                        else
                        {
                            bad = middle;
                        }
                    }

                    Console.WriteLine($"Row {bad} breaks it: {rows[bad - 1]}");

                    bool LoadsFine(string[] table, int count)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            if (!int.TryParse(table[i].Split(',')[1], out _))
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to bisect?",
                null,
                ["To find a bug by halving where it could be, again and again", "To cut a program into two files", "To run two copies of a program side by side", "To split a method into two methods"],
                0,
                "Each test of the middle throws away the half that's fine, so the place the bug could be gets smaller very quickly."),
            new QuizQuestion(
                "About how many tests does it take to bisect 1,000 rows?",
                null,
                ["10", "500", "100", "1,000"],
                0,
                "1,000 halved ten times is less than 1. Doubling the rows would add just one more test."),
            new QuizQuestion(
                "The test of the middle fails. Which half do you keep?",
                null,
                ["The half from the good end up to the middle", "The half from the middle to the bad end", "Both halves", "Neither: start again"],
                0,
                "A failing middle means the bug is at or before it, so the middle becomes the new bad end."),
            new QuizQuestion(
                "When can't you trust a bisect?",
                null,
                ["When the bug comes and goes, so a test can pass by luck", "When there are more than 100 rows", "When the rows are text", "When the first test fails"],
                0,
                "Halving trusts every answer. A test that passes when it should have failed throws away the half with the bug in it, so reproduce the bug reliably first."),
            new QuizQuestion(
                "Before you start bisecting, what should you check?",
                null,
                ["That the good end really is good and the bad end really is bad", "That the middle is bad", "That every row is broken", "That the loop runs exactly ten times"],
                0,
                "The method only works between a known good and a known bad. If the good end was never good, the search ends up somewhere meaningless."),
        ],
        RecapCards =
        [
            new RecapCard("4.3.8.c1", "What does it mean to bisect?", "To find a bug by halving where it could be, again and again: test the middle, and keep the half that's wrong."),
            new RecapCard("4.3.8.c2", "When does a bisect stop?", "When the good end and the bad end are next to each other. The bad end is where things first go wrong."),
            new RecapCard("4.3.8.c3", "Why is bisecting so fast?", "Each test throws away half of what's left, so 1,000 places take about 10 tests and a million about 20."),
            new RecapCard("4.3.8.c4", "What must be true for bisecting to work?", "Everything before some point is good and everything from it on is bad, and each test gives the same answer every time."),
        ],
    };

    private static LessonContent ChecksThatCatchBugsEarly() => new()
    {
        LessonId = "4.3.9",
        Concept = """
            A bug is usually noticed far from where it started. The gold went wrong at the shop, but you only notice at the save screen, 200 turns later, and by then nothing points back to the shop. The cure is to notice sooner: at the very line where something you believe about the program stops being true.

            An **assertion** is a check that something you believe is true really is, which stops the program, or fails the test, at once if it isn't. "After a sale, gold is never below 0." "The shares add up to the loot." "Health is never above the maximum." When an assertion fails, the program stops on that line, with a message that says which belief broke, and with what values.

            **Why you'd want it.** It turns a quiet wrong value into a loud stop where the value was made. It's failing fast (lesson 4.2.1), aimed at your own code. And it writes down what you believe, so the next person to read the code knows it too.

            Think of a cashier who counts the till at the end of every shift, instead of once a year. If the money's short, it went missing on this shift, and she knows where to look.

            **Preconditions and assertions.** A **precondition** (lesson 4.2.2) checks what a caller hands in: when it fails, the caller has the bug. An assertion checks your own code's work, part-way through or at the end: when it fails, the bug is in the code just above it.

            **Writing one.** .NET has an assertion of its own, Debug.Assert, which you'll meet in real code. Never call it in Sharpen: a failed one ends the whole process at once, Sharpen included, not just your program. Write your own instead, as a check that throws:

            ```
            static class Check
            {
                public static void That(bool condition, string message)
                {
                    if (!condition)
                    {
                        throw new AssertionFailedException(message);
                    }
                }
            }

            class AssertionFailedException(string message) : Exception(message)
            {
            }
            ```

            **Using it.** Each of three heroes gets an equal share of the loot, rounded to the nearest coin, and the leader keeps what's left:

            ```
            int[] hauls = [10, 11];
            foreach (int haul in hauls)
            {
                int each = (int)Math.Round((double)haul / 3);
                int kept = haul - each * 3;
                Check.That(kept >= 0, $"The leader can't keep {kept} of {haul} gold.");
                Console.WriteLine($"{haul} gold: {each} each, {kept} to the leader");
            }
            ```

            The first haul prints `10 gold: 3 each, 1 to the leader`. The second stops at the check:

            ```text
            AssertionFailedException: The leader can't keep -1 of 11 gold.
            ```

            11 divided by 3 is 3.67, which rounds up to 4, and three shares of 4 is 12, one more than the haul. Without the check, the leader would have been handed -1 gold, and nobody would know until her purse was wrong. With it, the program stops at the line that found the problem, and the message has the numbers. The fix is to round down: `haul / 3`.

            **Where they pay off:**

            - At the end of a method that changes things: health still between 0 and the most, the bag no fuller than it can hold.
            - After sums that must balance: the gold in the world is the same after a trade as before it.
            - Before code that relies on something earlier code should have made true: the list is sorted, the quest is open.

            **What not to assert.** Anything that can happen when the code is right: what the player types, not having enough gold, a file that isn't there. Those get messages, results or Try methods (lesson 4.2.5). A failed assertion always means a bug.

            **The rules:**

            1. Assert what you believe your own code has made true.
            2. Put the check straight after the code that should have made it true.
            3. Say what was believed, with the values: `Health 63 is above the most, 60.`
            4. Never catch an assertion's exception to carry on. Let it reach the top-level handler (lesson 4.2.7), which reports it.
            5. A check only asks. The work it checks is done on a line of its own.

            **Common mistakes:**

            - Asserting what a player can cause, so a typo stops the game.
            - A message with no values in it, such as `Bad gold.`
            - A check that does the work: in `Check.That(bag.Remove("key"), "No key.")`, the key is only removed because the check is there.
            - A check before the work instead of after it, so it checks the old values.
            """,
        UnderTheHood = """
            **Debug.Assert.** .NET's own assertion lives in System.Diagnostics. Its calls are only kept when a program is built for debugging: in a Release build, the compiler leaves them out altogether, so they cost nothing in the finished game. When one fails, the whole process stops at once. That's why this course writes its own checks that throw: they work the same way in every build, and the exception can be reported by a top-level handler like any other.

            **Should checks stay in?** A cheap check, such as comparing two numbers, costs almost nothing, and many teams leave checks like that in the finished game: a clear report from a player is worth far more than the time they take. A check that walks thousands of items every turn is different, and that's the kind Debug.Assert's disappearing act is for.

            **Tests are made of assertions.** Each of unit 4.4's tests does something, then asserts what should be true, and a failed assertion there fails the test instead of stopping a program.

            **In Unity.** Unity has assertions of its own, which, like Debug.Assert, can be left out of the finished game. The idea is the same everywhere: write down what you believe, and let the code check it for you.
            """,
        Examples =
        [
            new WorkedExample(
                "The leader's share",
                """
                try
                {
                    int[] hauls = [10, 11];
                    foreach (int haul in hauls)
                    {
                        int each = (int)Math.Round((double)haul / 3);
                        int kept = haul - each * 3;
                        Check.That(kept >= 0, $"The leader can't keep {kept} of {haul} gold.");
                        Console.WriteLine($"{haul} gold: {each} each, {kept} to the leader");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                }

                static class Check
                {
                    public static void That(bool condition, string message)
                    {
                        if (!condition)
                        {
                            throw new AssertionFailedException(message);
                        }
                    }
                }

                class AssertionFailedException(string message) : Exception(message)
                {
                }
                """,
                """
                This prints:

                ```text
                10 gold: 3 each, 1 to the leader
                Bug found: AssertionFailedException: The leader can't keep -1 of 11 gold.
                ```

                The program from the Concept, inside a top-level handler (lesson 4.2.7) that reports anything nothing else caught, so it ends calmly instead of crashing.

                The check sits straight after the line it checks, and says what was believed: the leader keeps 0 or more. For 10 gold, that's true, and the program carries on. For 11 gold it isn't, and the program stops right there, before the wrong share is ever printed or paid.

                **Try this:** change `(int)Math.Round((double)haul / 3)` to `haul / 3`, the real fix. Now 11 gold is 3 each, with 2 to the leader, and the check never fires.
                """),
            new WorkedExample(
                "Health that stays in bounds",
                """
                Hero ayla = new Hero(60);
                try
                {
                    ayla.TakeHit(25);
                    ayla.Heal(30);
                    ayla.Heal(30);
                    Console.WriteLine($"Ayla: {ayla.Health}/{ayla.MaxHealth}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                }

                class Hero(int maxHealth)
                {
                    public int MaxHealth { get; } = maxHealth;
                    public int Health { get; private set; } = maxHealth;

                    public void TakeHit(int damage)
                    {
                        Health = Math.Max(0, Health - damage);
                        CheckHealth();
                    }

                    public void Heal(int amount)
                    {
                        Health = Math.Min(MaxHealth, Health) + amount;
                        CheckHealth();
                    }

                    private void CheckHealth() =>
                        Check.That(Health >= 0 && Health <= MaxHealth, $"Health {Health} is outside 0 to {MaxHealth}.");
                }

                static class Check
                {
                    public static void That(bool condition, string message)
                    {
                        if (!condition)
                        {
                            throw new AssertionFailedException(message);
                        }
                    }
                }

                class AssertionFailedException(string message) : Exception(message)
                {
                }
                """,
                """
                This prints:

                ```text
                Bug found: AssertionFailedException: Health 65 is outside 0 to 60.
                ```

                Every method that changes Health ends with CheckHealth, which asserts the hero's invariant (lesson 2.2.3): health is between 0 and the most. The hit takes Ayla from 60 to 35, and the check passes. The first heal goes wrong: it limits the health before adding the healing, not after, so 35 + 30 becomes 65, and the check stops the program inside Heal, the method with the bug.

                Without the check, the second heal would have made it 95, and the line printed at the end would have been the first sign of trouble, two calls after the cause.

                **Try this:** fix Heal with `Health = Math.Min(MaxHealth, Health + amount);`. It prints `Ayla: 60/60`.
                """),
            new WorkedExample(
                "Work first, then check",
                """
                List<string> bag = ["rope", "key", "torch"];
                bool removed = bag.Remove("key");
                Check.That(removed, "The key should have been in the bag.");
                Console.WriteLine($"Bag: {string.Join(", ", bag)}");

                static class Check
                {
                    public static void That(bool condition, string message)
                    {
                        if (!condition)
                        {
                            throw new AssertionFailedException(message);
                        }
                    }
                }

                class AssertionFailedException(string message) : Exception(message)
                {
                }
                """,
                """
                This prints `Bag: rope, torch`.

                Remove gives back true when it found the item and took it out (lesson 3.1.4). The work is done on its own line, and the check only asks about the answer.

                It's tempting to write it in one line: `Check.That(bag.Remove("key"), "...");`. That runs too, and prints the same. But now the key is only removed because the check is there. Delete the check one day, or use an assertion that a Release build leaves out, as Debug.Assert's are, and the key silently stays in the bag.

                **Try this:** take "key" out of the list at the top. Remove gives back false, and the check stops the program with its message.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 10;
                int price = 15;
                gold -= price;
                Check.That(gold >= 0, $"Gold went to {gold}.");
                Console.WriteLine($"Gold: {gold}");
                """,
                "With this lesson's Check, and nothing to catch the exception, what happens?",
                ["It stops with AssertionFailedException: Gold went to -5., and Gold: is never printed", "It prints Gold: -5", "It prints Gold: 0", "It prints Gold went to -5. and carries on"],
                0,
                "10 − 15 is -5, so the condition is false and That throws. Nothing catches it, so the program stops there, and the last line never runs."),
            new PredictQuestion(
                """
                void TakeHit(int damage)
                {
                    ArgumentOutOfRangeException.ThrowIfNegative(damage);
                    health = Math.Max(0, health - damage);
                    Check.That(health >= 0, $"Health went to {health}.");
                }
                """,
                "Which line checks the caller, and which checks the method's own work?",
                ["Line 3 checks the caller; line 5 checks the method's own work", "Both check the caller", "Line 5 checks the caller; line 3 checks the method's own work", "Neither: both check the player's typing"],
                0,
                "Line 3 is a precondition: negative damage is the caller's bug. Line 5 is an assertion: if health is ever below 0 there, the line above it is wrong."),
            new PredictQuestion(
                """
                List<string> bag = ["rope", "key"];
                Check.That(bag.Remove("key"), "No key.");
                Console.WriteLine(bag.Count);
                """,
                "It prints 1. If someone deleted the Check.That line, thinking it only checks, what would it print?",
                ["2", "1", "0", "Nothing: it would crash"],
                0,
                "The Remove was inside the check, so deleting the check deletes the work too, and the key stays in the bag. Do the work on its own line, then check the answer."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.3.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Write Check",
                Prompt = """
                    Write this lesson's check: a static class `Check` with `public static void That(bool condition, string message)`, which throws an `AssertionFailedException` with the message when the condition is false, and the exception class itself. Then, inside a try block, start with 12 gold, assert it's at least 0 and print `Check 1 passed.`, take 17 away, and assert it again with the message `Gold can't be N.`. A catch block for AssertionFailedException prints `Bug found: ` and the message:

                    ```text
                    Check 1 passed.
                    Bug found: Gold can't be -5.
                    ```
                    """,
                ExpectedOutput = "Check 1 passed.\nBug found: Gold can't be -5.",
                MustContain = ["static class Check", "public static void That(bool condition, string message)", "class AssertionFailedException"],
                MustNotContain = ["-5."],
                Hint = "That is an if (!condition) with a throw inside. The exception can be one line: class AssertionFailedException(string message) : Exception(message) { }.",
                Solution = """
                    try
                    {
                        int gold = 12;
                        Check.That(gold >= 0, $"Gold can't be {gold}.");
                        Console.WriteLine("Check 1 passed.");
                        gold -= 17;
                        Check.That(gold >= 0, $"Gold can't be {gold}.");
                        Console.WriteLine("Check 2 passed.");
                    }
                    catch (AssertionFailedException ex)
                    {
                        Console.WriteLine($"Bug found: {ex.Message}");
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Fix the share",
                Prompt = """
                    This is the Concept's program, with its assertion in place. The assertion found the bug: fix the line it points at, so every share is fair and the leader keeps what's left:

                    ```text
                    10 gold: 3 each, 1 to the leader
                    11 gold: 3 each, 2 to the leader
                    ```

                    Keep the check: it's what will catch the next bug.
                    """,
                StarterCode = """
                    try
                    {
                        int[] hauls = [10, 11];
                        foreach (int haul in hauls)
                        {
                            int each = (int)Math.Round((double)haul / 3);
                            int kept = haul - each * 3;
                            Check.That(kept >= 0, $"The leader can't keep {kept} of {haul} gold.");
                            Console.WriteLine($"{haul} gold: {each} each, {kept} to the leader");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
                ExpectedOutput = "10 gold: 3 each, 1 to the leader\n11 gold: 3 each, 2 to the leader",
                MustContain = ["Check.That(kept >= 0"],
                MustNotContain = ["Math.Round"],
                Hint = "An equal share of whole coins is the haul divided by 3, rounded down, and dividing two ints already does exactly that.",
                Solution = """
                    try
                    {
                        int[] hauls = [10, 11];
                        foreach (int haul in hauls)
                        {
                            int each = haul / 3;
                            int kept = haul - each * 3;
                            Check.That(kept >= 0, $"The leader can't keep {kept} of {haul} gold.");
                            Console.WriteLine($"{haul} gold: {each} each, {kept} to the leader");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Gold that never vanishes",
                Prompt = """
                    Three purses hold 30, 20 and 10 gold. Write Check, its exception, and a method `void Transfer(int fromPurse, int toPurse, int amount)` that moves gold from one purse to another, then asserts that the gold in all the purses together hasn't changed. Move 15 from the first purse to the second, printing the purses before and after:

                    ```text
                    Before: 30, 20, 10 (60 in all)
                    After: 15, 35, 10 (60 in all)
                    ```
                    """,
                ExpectedOutput = "Before: 30, 20, 10 (60 in all)\nAfter: 15, 35, 10 (60 in all)",
                MustContain = ["void Transfer(int fromPurse, int toPurse, int amount)", "Check.That("],
                MustNotContain = ["60 in all"],
                Hint = "Keep purses.Sum() in a variable at the start of Transfer, move the gold, then check that Sum() still gives the same.",
                Solution = """
                    int[] purses = [30, 20, 10];
                    Console.WriteLine($"Before: {string.Join(", ", purses)} ({purses.Sum()} in all)");
                    Transfer(0, 1, 15);
                    Console.WriteLine($"After: {string.Join(", ", purses)} ({purses.Sum()} in all)");

                    void Transfer(int fromPurse, int toPurse, int amount)
                    {
                        int before = purses.Sum();
                        purses[fromPurse] -= amount;
                        purses[toPurse] += amount;
                        Check.That(purses.Sum() == before, $"A transfer changed the gold from {before} to {purses.Sum()}.");
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.9.e4",
                Tier = ExerciseTier.Core,
                Title = "One thing too many",
                Prompt = """
                    The bag's assertion stops the program with `AssertionFailedException: The bag holds 3 things, but has room for 2.` The check is right: the bug is above it. Fix Add, so it prints:

                    ```text
                    No room for the map.
                    In the bag: rope, torch
                    ```
                    """,
                StarterCode = """
                    try
                    {
                        Bag bag = new Bag(2);
                        bag.Add("rope");
                        bag.Add("torch");
                        bag.Add("map");
                        Console.WriteLine($"In the bag: {bag.Describe()}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                    }

                    class Bag(int capacity)
                    {
                        private readonly List<string> _items = [];

                        public void Add(string item)
                        {
                            if (_items.Count > capacity)
                            {
                                Console.WriteLine($"No room for the {item}.");
                                return;
                            }

                            _items.Add(item);
                            Check.That(_items.Count <= capacity, $"The bag holds {_items.Count} things, but has room for {capacity}.");
                        }

                        public string Describe() => string.Join(", ", _items);
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
                ExpectedOutput = "No room for the map.\nIn the bag: rope, torch",
                MustContain = ["Check.That(_items.Count <= capacity"],
                MustNotContain = ["_items.Count > capacity"],
                Hint = "With 2 things in a bag with room for 2, is 2 > 2? The bag is full when the count has reached the capacity.",
                Solution = """
                    try
                    {
                        Bag bag = new Bag(2);
                        bag.Add("rope");
                        bag.Add("torch");
                        bag.Add("map");
                        Console.WriteLine($"In the bag: {bag.Describe()}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                    }

                    class Bag(int capacity)
                    {
                        private readonly List<string> _items = [];

                        public void Add(string item)
                        {
                            if (_items.Count >= capacity)
                            {
                                Console.WriteLine($"No room for the {item}.");
                                return;
                            }

                            _items.Add(item);
                            Check.That(_items.Count <= capacity, $"The bag holds {_items.Count} things, but has room for {capacity}.");
                        }

                        public string Describe() => string.Join(", ", _items);
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the torch's last turn",
                Prompt = """
                    Without looking back, write Check and its exception, and a top-level handler: a try block around the work, and `catch (Exception ex)` printing `Bug found: `, the exception's class name, a colon and its message. Inside, a torch of 10 burns 3 every turn for 4 turns. After each turn, assert that it's at least 0, with the message `The torch burned down to N on turn T.`, then print the turn:

                    ```text
                    Turn 1: torch 7
                    Turn 2: torch 4
                    Turn 3: torch 1
                    Bug found: AssertionFailedException: The torch burned down to -2 on turn 4.
                    ```
                    """,
                ExpectedOutput = "Turn 1: torch 7\nTurn 2: torch 4\nTurn 3: torch 1\nBug found: AssertionFailedException: The torch burned down to -2 on turn 4.",
                MustContain = ["static class Check", "class AssertionFailedException", "catch (Exception ex)"],
                MustNotContain = ["-2 on turn 4", "Turn 1: torch 7"],
                Hint = "The check goes between burning and printing, so the turn that breaks the rule never prints its line. ex.GetType().Name gives the class name.",
                Solution = """
                    try
                    {
                        int torch = 10;
                        for (int turn = 1; turn <= 4; turn++)
                        {
                            torch -= 3;
                            Check.That(torch >= 0, $"The torch burned down to {torch} on turn {turn}.");
                            Console.WriteLine($"Turn {turn}: torch {torch}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A check in the wrong place",
                Prompt = """
                    TakeHit checks Health before the hit, so it only ever checks the health that was already fine, and Ayla ends on -8 without a word. Move the check so it checks the hit's work, then run it: the check catches the bug as it happens. Don't fix the bug itself yet; seeing it caught is the point. It should print:

                    ```text
                    Ayla takes 4. Health 2.
                    Bug found: AssertionFailedException: Health went to -8 after a hit of 10.
                    ```
                    """,
                StarterCode = """
                    Hero ayla = new Hero(6);
                    try
                    {
                        ayla.TakeHit(4);
                        ayla.TakeHit(10);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                    }

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage)
                        {
                            Check.That(Health >= 0, $"Health went to {Health} after a hit of {damage}.");
                            Health -= damage;
                            Console.WriteLine($"Ayla takes {damage}. Health {Health}.");
                        }
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
                ExpectedOutput = "Ayla takes 4. Health 2.\nBug found: AssertionFailedException: Health went to -8 after a hit of 10.",
                MustContain = ["Check.That(Health >= 0"],
                MustNotContain = ["Math.Max"],
                Hint = "The check belongs straight after Health -= damage;, before the line that prints, so a hit that breaks the rule is stopped before it's reported as if it were fine.",
                Solution = """
                    Hero ayla = new Hero(6);
                    try
                    {
                        ayla.TakeHit(4);
                        ayla.TakeHit(10);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                    }

                    class Hero(int health)
                    {
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage)
                        {
                            Health -= damage;
                            Check.That(Health >= 0, $"Health went to {Health} after a hit of {damage}.");
                            Console.WriteLine($"Ayla takes {damage}. Health {Health}.");
                        }
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A leaderboard that stays in order",
                Prompt = """
                    Write Check, its exception, and a method `void Insert(int score)` that puts a score into a list kept from highest to lowest: it finds the first place whose score is lower, and inserts it there. Then it asserts that every score in the list is no higher than the one before it. Insert 50, 80, 65 and 90, and print the list:

                    ```text
                    90, 80, 65, 50
                    ```
                    """,
                ExpectedOutput = "90, 80, 65, 50",
                MustContain = ["void Insert(int score)", "Check.That(", ".Insert("],
                MustNotContain = ["90, 80"],
                Hint = "Count place up from 0 while place < scores.Count and scores[place] >= score, then scores.Insert(place, score). The check is a for loop from 1, comparing scores[i] with scores[i - 1].",
                Solution = """
                    List<int> scores = [];
                    int[] newScores = [50, 80, 65, 90];
                    foreach (int score in newScores)
                    {
                        Insert(score);
                    }

                    Console.WriteLine(string.Join(", ", scores));

                    void Insert(int score)
                    {
                        int place = 0;
                        while (place < scores.Count && scores[place] >= score)
                        {
                            place++;
                        }

                        scores.Insert(place, score);
                        for (int i = 1; i < scores.Count; i++)
                        {
                            Check.That(scores[i] <= scores[i - 1], $"Score {scores[i]} is above {scores[i - 1]}.");
                        }
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The gold ledger",
                Prompt = """
                    Gold is never made or lost at the market: it only moves between your purse and the shop's, so together they always hold 150. After these trades, the program says there's 160 in the world. Add Check and its exception, give Market a private method that asserts the two still add up to what they started with, and call it at the end of Buy and Sell. Run it: the assertion points at the method with the bug. Fix it, so it prints:

                    ```text
                    You buy a potion for 8.
                    You sell a pelt for 5.
                    You buy a rope for 3.
                    You have 44, the shop has 106.
                    Gold in the world: 150
                    ```
                    """,
                StarterCode = """
                    Market market = new Market(100, 50);
                    market.Buy("potion", 8);
                    market.Sell("pelt", 5);
                    market.Buy("rope", 3);
                    Console.WriteLine($"You have {market.Purse}, the shop has {market.ShopGold}.");
                    Console.WriteLine($"Gold in the world: {market.Purse + market.ShopGold}");

                    class Market(int shopGold, int purse)
                    {
                        public int ShopGold { get; private set; } = shopGold;
                        public int Purse { get; private set; } = purse;

                        public void Buy(string item, int price)
                        {
                            Purse -= price;
                            ShopGold += price;
                            Console.WriteLine($"You buy a {item} for {price}.");
                        }

                        public void Sell(string item, int price)
                        {
                            Purse += price;
                            ShopGold += price;
                            Console.WriteLine($"You sell a {item} for {price}.");
                        }
                    }
                    """,
                ExpectedOutput = "You buy a potion for 8.\nYou sell a pelt for 5.\nYou buy a rope for 3.\nYou have 44, the shop has 106.\nGold in the world: 150",
                MustContain = ["Check.That(", "class AssertionFailedException"],
                Hint = "Keep the starting total in a private readonly field, shopGold + purse. The check fails in Sell: when you sell, the shop pays you, so its gold goes down.",
                Solution = """
                    Market market = new Market(100, 50);
                    market.Buy("potion", 8);
                    market.Sell("pelt", 5);
                    market.Buy("rope", 3);
                    Console.WriteLine($"You have {market.Purse}, the shop has {market.ShopGold}.");
                    Console.WriteLine($"Gold in the world: {market.Purse + market.ShopGold}");

                    class Market(int shopGold, int purse)
                    {
                        private readonly int _total = shopGold + purse;

                        public int ShopGold { get; private set; } = shopGold;
                        public int Purse { get; private set; } = purse;

                        public void Buy(string item, int price)
                        {
                            Purse -= price;
                            ShopGold += price;
                            CheckBalance();
                            Console.WriteLine($"You buy a {item} for {price}.");
                        }

                        public void Sell(string item, int price)
                        {
                            Purse += price;
                            ShopGold -= price;
                            CheckBalance();
                            Console.WriteLine($"You sell a {item} for {price}.");
                        }

                        private void CheckBalance() =>
                            Check.That(Purse + ShopGold == _total, $"The market holds {Purse + ShopGold} gold, but should hold {_total}.");
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.3.9.d1",
                Prompt = """
                    The program stops with `AssertionFailedException: Gold went below 0: 12.` But 12 isn't below 0: the check is written the wrong way round. Check.That takes what should be true. Fix it so it prints:

                    ```text
                    Paid 8. Gold: 12
                    Paid 5. Gold: 7
                    ```
                    """,
                BrokenCode = """
                    int gold = 20;
                    int[] prices = [8, 5];
                    foreach (int price in prices)
                    {
                        gold -= price;
                        Check.That(gold < 0, $"Gold went below 0: {gold}.");
                        Console.WriteLine($"Paid {price}. Gold: {gold}");
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
                ExpectedOutput = "Paid 8. Gold: 12\nPaid 5. Gold: 7",
                Hint = "The condition is the belief, not the problem: gold is at least 0.",
                Solution = """
                    int gold = 20;
                    int[] prices = [8, 5];
                    foreach (int price in prices)
                    {
                        gold -= price;
                        Check.That(gold >= 0, $"Gold went below 0: {gold}.");
                        Console.WriteLine($"Paid {price}. Gold: {gold}");
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an assertion?",
                null,
                ["A check that something you believe is true really is, which stops at once if it isn't", "A message for the player when they type something wrong", "A comment saying what a line should do", "A breakpoint that only stops on errors"],
                0,
                "An assertion checks your own code's work. When it fails, there's a bug, and it stops right where the belief broke."),
            new QuizQuestion(
                "Where should an assertion go?",
                null,
                ["Straight after the code that should have made it true", "At the very start of the program", "At the end of the program", "Inside a catch block"],
                0,
                "Checked straight after the work, a failure points at the lines just above it, before the wrong value travels anywhere."),
            new QuizQuestion(
                "Why must Debug.Assert never be called in Sharpen?",
                null,
                ["A failed one ends the whole process at once, Sharpen included", "It doesn't exist in .NET 10", "It only works on a PC", "It can't take a message"],
                0,
                "Debug.Assert stops everything it runs in. This course writes checks that throw instead, which a top-level handler can report."),
            new QuizQuestion(
                "Which of these should be an assertion, not a message for the player?",
                null,
                ["The gold in the world is the same after a trade as before", "The player typed a word where a number goes", "The player hasn't enough gold for the sword", "The save file isn't there"],
                0,
                "The trade's balance can only break if the code is wrong. The other three can all happen when every line is right, so they get messages."),
            new QuizQuestion(
                "What's wrong with Check.That(bag.Remove(\"key\"), \"No key.\")?",
                null,
                ["The check does the work: without the check, the key wouldn't be removed", "Remove can't be used in a condition", "The message is too short to compile", "Nothing"],
                0,
                "A check should only ask. Do the work on its own line, keep its answer, then check the answer."),
        ],
        RecapCards =
        [
            new RecapCard("4.3.9.c1", "What is an assertion?", "A check that something you believe is true really is, which stops the program, or fails the test, at once if it isn't."),
            new RecapCard("4.3.9.c2", "Precondition or assertion?", "A precondition checks what a caller hands in, so a failure is the caller's bug. An assertion checks your own code's work, so a failure is a bug just above it."),
            new RecapCard("4.3.9.c3", "How does this course write assertions?", "As Check.That(condition, message), which throws an AssertionFailedException when the condition is false. Never Debug.Assert, which ends Sharpen too."),
            new RecapCard("4.3.9.c4", "What should never be asserted?", "Anything that can happen when the code is right, such as what the player types or not having enough gold. Those get messages."),
        ],
    };

    private static LessonContent FixingTheCauseNotTheSymptom() => new()
    {
        LessonId = "4.3.10",
        Concept = """
            A bug shows itself as a symptom: the journal says -5 gold, a wolf has 140% health, a quest is listed twice. The quickest way to make a symptom go away is to patch it where it shows: put `Math.Max(0, gold)` in the journal, and the -5 is gone. The bug isn't. The purse really holds -5, and the next shop might sell you a sword for it.

            The **root cause** is the real reason a bug happens, as opposed to the symptom you noticed first. Fix the root cause, and every symptom goes at once, including the ones nobody has noticed yet.

            **Why you'd want it.** Every patch over a symptom hides the bug a little better, and its next symptom turns up somewhere stranger. A program patched like that fills up with special cases nobody understands, and every change breaks something.

            Think of a leaking roof. A bucket under the drip fixes the puddle, for today. The cause is a cracked tile, and until it's replaced, the water finds new ways in.

            **The smallest program.** A quest board takes a deposit of 10 gold when you accept a quest, and gives it back if you abandon it. Someone saw `Gold: -5` in the journal and patched the journal:

            ```
            Purse purse = new Purse(15);
            QuestBoard board = new QuestBoard(purse);
            board.Accept("The drowned bell");
            board.Abandon("The drowned bell");
            Console.WriteLine(board.Journal());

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

                public string Journal() => $"Quests: {_quests.Count}. Gold: {Math.Max(0, purse.Gold)}";
            }

            class Purse(int gold)
            {
                public int Gold { get; private set; } = gold;

                public void Spend(int amount) => Gold -= amount;

                public void Earn(int amount) => Gold += amount;
            }
            ```

            ```text
            Quests: 0. Gold: 0
            ```

            It should say 15: Ayla had 15, paid 10, and got it back.

            **Ask why until you reach a line of code:**

            1. Why does the journal say 0? Because Math.Max hides the -5 the purse really holds.
            2. Why does it hold -5? Because 10 was taken from the 5 that was left after the deposit.
            3. Why was anything taken? Because Abandon calls Spend, when it should call Earn: abandoning gives the deposit back.

            The third answer is a line of code that does the wrong thing. That's the root cause. Fix it, `purse.Earn(Deposit);`, take the patch out of Journal, and it prints `Quests: 0. Gold: 15`.

            **Signs you've patched a symptom:**

            - A clamp, an if or a Math.Max added where the wrong value shows up, not where it's made.
            - A special case for one thing, such as `if (quest == "The drowned bell")`.
            - You can't say why the value was wrong, only that it isn't any more.

            **Then check you broke nothing.** Every fix changes code, and changed code can break things that worked. A **regression** is a bug in something that used to work, often brought in by a later change, a fix included. So after a fix, check everything that used to work, not just what you fixed. A check list in code makes that take seconds:

            ```
            void Expect(string what, int actual, int wanted)
            {
                string verdict = actual == wanted ? "ok" : $"FAILED: got {actual}, wanted {wanted}";
                Console.WriteLine($"{what}: {verdict}");
            }
            ```

            Call it once for each case that must stay right, such as `Expect("abandoning gives the deposit back", purse.Gold, 15);`, and it prints `ok` or exactly what went wrong. Run the whole list after every change.

            **The rules:**

            1. Find where the value first goes wrong, not where it shows. Conditional breakpoints, the call stack and assertions are the tools for that.
            2. Ask why until the answer is a line of code.
            3. Fix that line, and take out any patches that were hiding the symptom.
            4. Run the reproduction (lesson 4.3.2): it must show the right thing now.
            5. Run every check that used to pass, to catch a regression.

            **Common mistakes:**

            - Patching where the symptom shows: the display, the save, the line before the crash.
            - Changing a method other code shares, to suit one caller, and breaking the others.
            - Leaving the old patch in after the real fix. It will hide the next bug.
            - Not running the old checks. The bug you fixed is gone; the one you made is waiting.
            """,
        UnderTheHood = """
            **Why patches pile up.** A patch makes the symptom disappear, so nobody looks for the bug any more. When it shows up somewhere else, the next person patches that too, and before long nobody can tell which lines are the program and which are bandages over it.

            **The five whys.** Asking "why?" again and again comes from factory floors, where engineers found that about five whys usually reached a cause worth fixing. In code, the chain ends at a line that does the wrong thing.

            **Regressions.** The word means going backwards. Big projects keep a check for every bug they've ever fixed, and run them all after every change, so a fixed bug can never quietly come back. Unit 4.4 shows how to write checks like Expect as tests that run themselves, and lesson 4.4.9 writes one for every bug you fix.

            **Sometimes a patch is right, for now.** If players' games are crashing tonight, a patch that stops the crash can be the right thing to ship, as long as a comment says it's a patch and the root cause is fixed next. A patch nobody knows about is how a bug becomes permanent.
            """,
        Examples =
        [
            new WorkedExample(
                "The journal's gold",
                """
                Purse purse = new Purse(15);
                QuestBoard board = new QuestBoard(purse);
                board.Accept("The drowned bell");
                board.Abandon("The drowned bell");
                Console.WriteLine(board.Journal());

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

                    public string Journal() => $"Quests: {_quests.Count}. Gold: {Math.Max(0, purse.Gold)}";
                }

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public void Spend(int amount) => Gold -= amount;

                    public void Earn(int amount) => Gold += amount;
                }
                """,
                """
                This prints `Quests: 0. Gold: 0`, and Ayla should have 15.

                The program from the Concept, with its patch. Journal is written with =>, so it has no statement to stop on: put a breakpoint on the last line of the top-level statements instead, and add the watch `purse.Gold`. It's -5, and the journal is hiding it.

                Follow the gold back with the whys, and the chain ends in Abandon, at `purse.Spend(Deposit);`. That line is the root cause. Change it to `purse.Earn(Deposit);`, and change Journal back to show `purse.Gold` as it is. It prints `Quests: 0. Gold: 15`.

                **Try this:** fix Abandon but leave the patch in, then change the purse to start with 5 gold. Accepting takes it to -5, and the journal still says 0: the patch now hides a different problem, a deposit taken from a purse that couldn't pay it. A patch that's no longer needed only hides the next bug.
                """),
            new WorkedExample(
                "A fix that broke something else",
                """
                Expect("05:00 on watch", IsOnWatch(5), true);
                Expect("06:00 off watch", IsOnWatch(6), false);
                Expect("21:00 off watch", IsOnWatch(21), false);
                Expect("22:00 on watch", IsOnWatch(22), true);

                bool IsOnWatch(int hour) => hour >= 22 || hour <= 6;

                void Expect(string what, bool actual, bool wanted)
                {
                    string verdict = actual == wanted ? "ok" : $"FAILED: got {actual}, wanted {wanted}";
                    Console.WriteLine($"{what}: {verdict}");
                }
                """,
                """
                This prints:

                ```text
                05:00 on watch: ok
                06:00 off watch: FAILED: got True, wanted False
                21:00 off watch: ok
                22:00 on watch: ok
                ```

                Lesson 4.3.2's guard never stopped anyone at night, because the rule said `&&` where it needed `||`. Someone fixed that, and while they were there, changed `< 6` to `<= 6`, "to be safe". That broke the guard's morning: at 06:00 the watch is over, and now the guard is still on it. A regression, brought in by a fix.

                The check list holds every case the guard has ever got wrong, so it caught the new bug the moment it was run. Put `< 6` back, and every line says ok.

                **Try this:** add `Expect("00:00 on watch", IsOnWatch(0), true);` to the list. Midnight is on watch, so it says ok.
                """),
            new WorkedExample(
                "Asking why",
                """
                Wolf wolf = new Wolf("Grey wolf", 30, 12);
                Console.WriteLine(wolf.Describe());

                class Wolf
                {
                    public Wolf(string name, int health, int packBonus)
                    {
                        Name = name;
                        MaxHealth = health;
                        Health = health + packBonus;
                    }

                    public string Name { get; }
                    public int MaxHealth { get; }
                    public int Health { get; }

                    public string Describe() => $"{Name}: {Health * 100 / MaxHealth}%";
                }
                """,
                """
                This prints `Grey wolf: 140%`.

                The symptom is a wolf at more than full health. The quick patch would be `Math.Min(100, ...)` in Describe, and the screen would say 100%. Ask why instead:

                1. Why 140%? Because Health is 42 and MaxHealth is 30.
                2. Why is Health more than MaxHealth? Because the constructor adds the pack bonus to Health only.
                3. Why only Health? Because MaxHealth is set from the base health, before the bonus.

                The root cause is the constructor: a wolf in a pack is a stronger wolf, so the bonus belongs in MaxHealth too. With `MaxHealth = health + packBonus;` and `Health = MaxHealth;`, it prints `Grey wolf: 100%`, and every other place that uses MaxHealth, such as healing, is right as well. The patch in Describe would have fixed the one line on screen and nothing else.

                **Try this:** make the fix, then give the wolf a TakeHit method and hit it for 21. Describe should say 50%.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 5;
                gold -= 10;
                Console.WriteLine($"Gold: {Math.Max(0, gold)}");
                gold += 20;
                Console.WriteLine($"Gold: {Math.Max(0, gold)}");
                """,
                "What does it print?",
                ["Gold: 0, then Gold: 15", "Gold: 0, then Gold: 20", "Gold: -5, then Gold: 15", "Gold: 0, then Gold: 25"],
                0,
                "Math.Max only changes what's shown. gold really is -5, so a reward of 20 makes it 15, and the patch has turned one bug into a stranger one."),
            new PredictQuestion(
                """
                Wolf wolf = new Wolf("Grey wolf", 30, 12);
                Console.WriteLine(wolf.Describe());

                class Wolf
                {
                    public Wolf(string name, int health, int packBonus)
                    {
                        Name = name;
                        MaxHealth = health;
                        Health = health + packBonus;
                    }

                    public string Name { get; }
                    public int MaxHealth { get; }
                    public int Health { get; }

                    public string Describe() => $"{Name}: {Health * 100 / MaxHealth}%";
                }
                """,
                "It prints Grey wolf: 140%. Where is the root cause?",
                ["The constructor, which adds the pack bonus to Health but not to MaxHealth", "Describe, which should never show more than 100%", "The first line, which passes 12", "The Health property, which has no setter"],
                0,
                "Describe works out the percentage correctly from what it's given. The wolf was made wrong: its health and its maximum disagree from the start."),
            new PredictQuestion(
                """
                Expect("first", 2 + 2, 4);
                Expect("second", 10 / 4, 2.5);

                void Expect(string what, double actual, double wanted)
                {
                    string verdict = actual == wanted ? "ok" : $"FAILED: got {actual}, wanted {wanted}";
                    Console.WriteLine($"{what}: {verdict}");
                }
                """,
                "What does the check list print?",
                ["first: ok, then second: FAILED: got 2, wanted 2.5", "first: ok, then second: ok", "first: FAILED, then second: ok", "first: ok, then second: FAILED: got 2.5, wanted 2"],
                0,
                "10 / 4 is worked out with two ints, so it's 2, which becomes 2.0 as it's handed over. The check list catches exactly the kind of mistake a quick read misses."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.3.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Take the patch out",
                Prompt = """
                    This is the Concept's quest board. Fix the root cause, and take out the patch that was hiding it, so the journal shows the gold as it really is:

                    ```text
                    Quests: 0. Gold: 15
                    ```
                    """,
                StarterCode = """
                    Purse purse = new Purse(15);
                    QuestBoard board = new QuestBoard(purse);
                    board.Accept("The drowned bell");
                    board.Abandon("The drowned bell");
                    Console.WriteLine(board.Journal());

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

                        public string Journal() => $"Quests: {_quests.Count}. Gold: {Math.Max(0, purse.Gold)}";
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Spend(int amount) => Gold -= amount;

                        public void Earn(int amount) => Gold += amount;
                    }
                    """,
                ExpectedOutput = "Quests: 0. Gold: 15",
                MustContain = ["purse.Earn(Deposit)"],
                MustNotContain = ["Math.Max"],
                Hint = "Abandoning a quest gives the deposit back, so Abandon should call Earn, not Spend. Then Journal can show purse.Gold as it is.",
                Solution = """
                    Purse purse = new Purse(15);
                    QuestBoard board = new QuestBoard(purse);
                    board.Accept("The drowned bell");
                    board.Abandon("The drowned bell");
                    Console.WriteLine(board.Journal());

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

                        public string Journal() => $"Quests: {_quests.Count}. Gold: {purse.Gold}";
                    }

                    class Purse(int gold)
                    {
                        public int Gold { get; private set; } = gold;

                        public void Spend(int amount) => Gold -= amount;

                        public void Earn(int amount) => Gold += amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Your first check list",
                Prompt = """
                    Write `int Damage(int hit, int armour)`, which takes armour off a hit but never goes below 0, and this lesson's `Expect(string what, int actual, int wanted)`. Then check three cases, including both edges:

                    ```text
                    hit 10 against 4: ok
                    hit 3 against 5: ok
                    hit 5 against 5: ok
                    ```
                    """,
                ExpectedOutput = "hit 10 against 4: ok\nhit 3 against 5: ok\nhit 5 against 5: ok",
                MustContain = ["int Damage(int hit, int armour)", "void Expect(string what, int actual, int wanted)"],
                MustNotContain = ["Console.WriteLine(\"hit"],
                Hint = "Damage is Math.Max(0, hit - armour). Each check is one line: Expect(\"hit 10 against 4\", Damage(10, 4), 6);.",
                Solution = """
                    Expect("hit 10 against 4", Damage(10, 4), 6);
                    Expect("hit 3 against 5", Damage(3, 5), 0);
                    Expect("hit 5 against 5", Damage(5, 5), 0);

                    int Damage(int hit, int armour) => Math.Max(0, hit - armour);

                    void Expect(string what, int actual, int wanted)
                    {
                        string verdict = actual == wanted ? "ok" : $"FAILED: got {actual}, wanted {wanted}";
                        Console.WriteLine($"{what}: {verdict}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Every report, again",
                Prompt = """
                    The gate guard's watch runs from 22:00 to 06:00. Write the rule `bool IsOnWatch(int hour)`, and a check list with this lesson's Expect, for bools, covering every report the guard has ever had: on watch at 05:00 and at 22:00, off at 06:00 and at 21:00. When the rule is right, it prints:

                    ```text
                    05:00 on watch: ok
                    06:00 off watch: ok
                    21:00 off watch: ok
                    22:00 on watch: ok
                    ```
                    """,
                ExpectedOutput = "05:00 on watch: ok\n06:00 off watch: ok\n21:00 off watch: ok\n22:00 on watch: ok",
                MustContain = ["bool IsOnWatch(int hour)", "void Expect(string what, bool actual, bool wanted)"],
                MustNotContain = ["<= 6", "Console.WriteLine(\"0"],
                Hint = "The rule is hour >= 22 || hour < 6. Expect for bools is the same shape as for ints, with bool in place of int.",
                Solution = """
                    Expect("05:00 on watch", IsOnWatch(5), true);
                    Expect("06:00 off watch", IsOnWatch(6), false);
                    Expect("21:00 off watch", IsOnWatch(21), false);
                    Expect("22:00 on watch", IsOnWatch(22), true);

                    bool IsOnWatch(int hour) => hour >= 22 || hour < 6;

                    void Expect(string what, bool actual, bool wanted)
                    {
                        string verdict = actual == wanted ? "ok" : $"FAILED: got {actual}, wanted {wanted}";
                        Console.WriteLine($"{what}: {verdict}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Listed twice",
                Prompt = """
                    Players saw every quest twice in the journal, and someone patched Show with Distinct, so the journal looks right. The count of open quests still says 4. Find the root cause, fix it, and take the patch out, so it prints:

                    ```text
                    New quest: Wolves at the mill
                    New quest: The lost ring
                    Journal: Wolves at the mill, The lost ring
                    Open quests: 2
                    ```
                    """,
                StarterCode = """
                    QuestLog log = new QuestLog();
                    log.Accept("Wolves at the mill");
                    log.Accept("The lost ring");
                    Console.WriteLine(log.Show());
                    Console.WriteLine($"Open quests: {log.Count}");

                    class QuestLog
                    {
                        private readonly List<string> _open = [];

                        public int Count => _open.Count;

                        public void Accept(string quest)
                        {
                            _open.Add(quest);
                            Announce(quest);
                        }

                        private void Announce(string quest)
                        {
                            Console.WriteLine($"New quest: {quest}");
                            _open.Add(quest);
                        }

                        public string Show() => $"Journal: {string.Join(", ", _open.Distinct())}";
                    }
                    """,
                ExpectedOutput = "New quest: Wolves at the mill\nNew quest: The lost ring\nJournal: Wolves at the mill, The lost ring\nOpen quests: 2",
                MustNotContain = ["Distinct"],
                Hint = "Put a breakpoint on the line in Accept and Step into: the quest is added in two places. Announcing a quest shouldn't add it.",
                Solution = """
                    QuestLog log = new QuestLog();
                    log.Accept("Wolves at the mill");
                    log.Accept("The lost ring");
                    Console.WriteLine(log.Show());
                    Console.WriteLine($"Open quests: {log.Count}");

                    class QuestLog
                    {
                        private readonly List<string> _open = [];

                        public int Count => _open.Count;

                        public void Accept(string quest)
                        {
                            _open.Add(quest);
                            Announce(quest);
                        }

                        private void Announce(string quest)
                        {
                            Console.WriteLine($"New quest: {quest}");
                        }

                        public string Show() => $"Journal: {string.Join(", ", _open)}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the pack wolf",
                Prompt = """
                    Without looking back, write the wolf from the third example, fixed at the root: a class `Wolf` whose constructor takes a name, a health and a pack bonus, and makes MaxHealth the health plus the bonus, with Health starting at MaxHealth. Give it `void TakeHit(int damage)`, which never takes Health below 0, and `string Describe()`, which shows the health, the most, and the percentage. A grey wolf of 30 with a bonus of 12 takes a hit of 12; a black wolf of 25 with no bonus takes nothing:

                    ```text
                    Grey wolf: 30/42 (71%)
                    Black wolf: 25/25 (100%)
                    ```
                    """,
                ExpectedOutput = "Grey wolf: 30/42 (71%)\nBlack wolf: 25/25 (100%)",
                MustContain = ["class Wolf", "void TakeHit(int damage)", "string Describe()"],
                MustNotContain = ["(71%)", "30/42"],
                Hint = "MaxHealth = health + packBonus; then Health = MaxHealth;. The percentage is Health * 100 / MaxHealth, which rounds down.",
                Solution = """
                    Wolf grey = new Wolf("Grey wolf", 30, 12);
                    Wolf black = new Wolf("Black wolf", 25, 0);
                    grey.TakeHit(12);
                    Console.WriteLine(grey.Describe());
                    Console.WriteLine(black.Describe());

                    class Wolf
                    {
                        public Wolf(string name, int health, int packBonus)
                        {
                            Name = name;
                            MaxHealth = health + packBonus;
                            Health = MaxHealth;
                        }

                        public string Name { get; }
                        public int MaxHealth { get; }
                        public int Health { get; private set; }

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                        }

                        public string Describe() => $"{Name}: {Health}/{MaxHealth} ({Health * 100 / MaxHealth}%)";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The discount everyone got",
                Prompt = """
                    Guild members should get 10% off at the smith, and they were paying full price. Someone fixed it by taking 10% off inside Price, which every sale uses. The check list caught the regression: strangers now pay less, and selling back gives less. Undo that, and give the discount to members only, so every check passes:

                    ```text
                    member buys a sword: ok
                    stranger buys a sword: ok
                    selling a sword back: ok
                    ```
                    """,
                StarterCode = """
                    Expect("member buys a sword", Cost("sword", member: true), 36);
                    Expect("stranger buys a sword", Cost("sword", member: false), 40);
                    Expect("selling a sword back", SellBack("sword"), 20);

                    int Price(string item)
                    {
                        int full = item switch
                        {
                            "sword" => 40,
                            "helm" => 25,
                            _ => throw new ArgumentException($"No price for {item}."),
                        };
                        return full * 9 / 10;
                    }

                    int Cost(string item, bool member) => Price(item);

                    int SellBack(string item) => Price(item) / 2;

                    void Expect(string what, int actual, int wanted)
                    {
                        string verdict = actual == wanted ? "ok" : $"FAILED: got {actual}, wanted {wanted}";
                        Console.WriteLine($"{what}: {verdict}");
                    }
                    """,
                ExpectedOutput = "member buys a sword: ok\nstranger buys a sword: ok\nselling a sword back: ok",
                MustContain = ["int Cost(string item, bool member)"],
                MustNotContain = ["full * 9 / 10"],
                Hint = "Price should give the full price, as it did before the fix. Only Cost knows whether the buyer is a member, so that's where the 10% comes off.",
                Solution = """
                    Expect("member buys a sword", Cost("sword", member: true), 36);
                    Expect("stranger buys a sword", Cost("sword", member: false), 40);
                    Expect("selling a sword back", SellBack("sword"), 20);

                    int Price(string item) => item switch
                    {
                        "sword" => 40,
                        "helm" => 25,
                        _ => throw new ArgumentException($"No price for {item}."),
                    };

                    int Cost(string item, bool member) => member ? Price(item) * 9 / 10 : Price(item);

                    int SellBack(string item) => Price(item) / 2;

                    void Expect(string what, int actual, int wanted)
                    {
                        string verdict = actual == wanted ? "ok" : $"FAILED: got {actual}, wanted {wanted}";
                        Console.WriteLine($"{what}: {verdict}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Checks for the shop",
                Prompt = """
                    Write the smith's prices from scratch, with checks: `int Price(string item)` (sword 40, helm 25, anything else throws an ArgumentException), `int Cost(string item, bool member)` (members pay 10% less), `int SellBack(string item)` (half the price), and this lesson's Expect for ints. Check four cases:

                    ```text
                    member buys a helm: ok
                    stranger buys a helm: ok
                    member buys a sword: ok
                    selling a helm back: ok
                    ```
                    """,
                ExpectedOutput = "member buys a helm: ok\nstranger buys a helm: ok\nmember buys a sword: ok\nselling a helm back: ok",
                MustContain = ["int Cost(string item, bool member)", "int SellBack(string item)", "void Expect(string what, int actual, int wanted)"],
                MustNotContain = ["Console.WriteLine(\"member"],
                Hint = "A member's helm is 25 * 9 / 10, which is 22 in whole numbers, and selling a helm back gives 12.",
                Solution = """
                    Expect("member buys a helm", Cost("helm", member: true), 22);
                    Expect("stranger buys a helm", Cost("helm", member: false), 25);
                    Expect("member buys a sword", Cost("sword", member: true), 36);
                    Expect("selling a helm back", SellBack("helm"), 12);

                    int Price(string item) => item switch
                    {
                        "sword" => 40,
                        "helm" => 25,
                        _ => throw new ArgumentException($"No price for {item}."),
                    };

                    int Cost(string item, bool member) => member ? Price(item) * 9 / 10 : Price(item);

                    int SellBack(string item) => Price(item) / 2;

                    void Expect(string what, int actual, int wanted)
                    {
                        string verdict = actual == wanted ? "ok" : $"FAILED: got {actual}, wanted {wanted}";
                        Console.WriteLine($"{what}: {verdict}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The innkeeper's takings",
                Prompt = """
                    The inn charges 2 gold a night, and loyal guests get their first night free. A loyal guest who only came in for a drink was once charged -2, and someone patched the receipt with Math.Max. The check list shows the night's takings are still wrong. Fix the root cause in Bill, take the patch out of Receipt, and run the list until it prints:

                    ```text
                    stranger, 3 nights: ok
                    loyal, 3 nights: ok
                    loyal, no nights: ok
                    the night's takings: ok
                    ```
                    """,
                StarterCode = """
                    Expect("stranger, 3 nights", Bill(3, loyal: false), 6);
                    Expect("loyal, 3 nights", Bill(3, loyal: true), 4);
                    Expect("loyal, no nights", Receipt(0, loyal: true), 0);

                    int[] stays = [3, 0, 2];
                    bool[] loyalty = [true, true, false];
                    int takings = 0;
                    for (int i = 0; i < stays.Length; i++)
                    {
                        takings += Bill(stays[i], loyalty[i]);
                    }

                    Expect("the night's takings", takings, 8);

                    int Bill(int nights, bool loyal) => nights * 2 - (loyal ? 2 : 0);

                    int Receipt(int nights, bool loyal) => Math.Max(0, Bill(nights, loyal));

                    void Expect(string what, int actual, int wanted)
                    {
                        string verdict = actual == wanted ? "ok" : $"FAILED: got {actual}, wanted {wanted}";
                        Console.WriteLine($"{what}: {verdict}");
                    }
                    """,
                ExpectedOutput = "stranger, 3 nights: ok\nloyal, 3 nights: ok\nloyal, no nights: ok\nthe night's takings: ok",
                MustContain = ["int Bill(int nights, bool loyal)"],
                MustNotContain = ["Math.Max(0, Bill("],
                Hint = "The takings are 2 short because the loyal guest with no nights adds -2. A free first night can only be taken off a stay that has a night: the nights paid for are nights - 1, but never fewer than 0.",
                Solution = """
                    Expect("stranger, 3 nights", Bill(3, loyal: false), 6);
                    Expect("loyal, 3 nights", Bill(3, loyal: true), 4);
                    Expect("loyal, no nights", Receipt(0, loyal: true), 0);

                    int[] stays = [3, 0, 2];
                    bool[] loyalty = [true, true, false];
                    int takings = 0;
                    for (int i = 0; i < stays.Length; i++)
                    {
                        takings += Bill(stays[i], loyalty[i]);
                    }

                    Expect("the night's takings", takings, 8);

                    int Bill(int nights, bool loyal) => (loyal ? Math.Max(0, nights - 1) : nights) * 2;

                    int Receipt(int nights, bool loyal) => Bill(nights, loyal);

                    void Expect(string what, int actual, int wanted)
                    {
                        string verdict = actual == wanted ? "ok" : $"FAILED: got {actual}, wanted {wanted}";
                        Console.WriteLine($"{what}: {verdict}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.3.10.d1",
                Prompt = """
                    A potion heals 25, but never past the most. Someone patched the display with Math.Min, so it shows 50/50, but the next line says `You still ache.`, because health really is 55. Fix the root cause, so it prints:

                    ```text
                    Health: 50/50
                    You feel fully rested.
                    ```
                    """,
                BrokenCode = """
                    int health = 30;
                    int maxHealth = 50;
                    int potion = 25;
                    health += potion;
                    Console.WriteLine($"Health: {Math.Min(health, maxHealth)}/{maxHealth}");
                    Console.WriteLine(health == maxHealth ? "You feel fully rested." : "You still ache.");
                    """,
                ExpectedOutput = "Health: 50/50\nYou feel fully rested.",
                Hint = "The limit belongs where health changes, so health itself is never more than the most. Then the display can show health as it is.",
                Solution = """
                    int health = 30;
                    int maxHealth = 50;
                    int potion = 25;
                    health = Math.Min(health + potion, maxHealth);
                    Console.WriteLine($"Health: {health}/{maxHealth}");
                    Console.WriteLine(health == maxHealth ? "You feel fully rested." : "You still ache.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a root cause?",
                null,
                ["The real reason a bug happens, as opposed to the symptom you noticed first", "The first line of the program", "The line where the program crashed", "The error code the compiler gave"],
                0,
                "The symptom is where the bug shows. The root cause is the line that makes the wrong value, often a long way from where it shows."),
            new QuizQuestion(
                "What is a regression?",
                null,
                ["A bug in something that used to work, often brought in by a later change", "A bug that's hard to reproduce", "Undoing a change", "A bug in a test"],
                0,
                "Fixes are changes too, so a fix can break something that worked. Running every old check after a change is how you catch it."),
            new QuizQuestion(
                "The journal shows -5 gold. Which of these fixes the root cause?",
                null,
                ["Finding the line that took gold the purse didn't have, and fixing it", "Showing Math.Max(0, gold) in the journal", "Setting gold to 0 whenever it's negative", "Hiding the gold when it's below 0"],
                0,
                "The other three change what's shown, or patch the number after it's gone wrong. The purse would still be spent wrongly, and the next symptom would be stranger."),
            new QuizQuestion(
                "You've fixed a bug. What should you run?",
                null,
                ["The reproduction, and every check that used to pass", "Only the reproduction", "Nothing: the fix is obvious", "Only the checks for the line you changed"],
                0,
                "The reproduction shows the bug is gone. The old checks show you didn't make a new one somewhere else."),
            new QuizQuestion(
                "Which is a sign of a symptom patch?",
                null,
                ["A special case for one quest's id", "A check list that prints ok", "An assertion after a calculation", "A method with a clear name"],
                0,
                "if (quest == \"...\") fixes one case of a bug and leaves the cause for every other case."),
        ],
        RecapCards =
        [
            new RecapCard("4.3.10.c1", "What is a root cause?", "The real reason a bug happens, as opposed to the symptom you noticed first. Fixing it makes every symptom go."),
            new RecapCard("4.3.10.c2", "How do you find the root cause?", "Ask why the wrong value is wrong, then why that is, until the answer is a line of code that does the wrong thing."),
            new RecapCard("4.3.10.c3", "What is a regression?", "A bug in something that used to work, often brought in by a later change, a fix included."),
            new RecapCard("4.3.10.c4", "What do you do after every fix?", "Take out any patches that hid the symptom, run the reproduction, and run every check that used to pass."),
        ],
    };

    private static LessonContent ProjectFixTheHauntedQuestLog() => new()
    {
        LessonId = "4.3.11",
        Concept = """
            **What you'll build:** Emberfall's quest log, the journal that lists the quests you've taken, how far along each one is, and your gold. Another builder wrote most of it, and players say it's haunted. Steps that won't add up. Rewards paid twice. A journal that crashes when you abandon a quest. A finished quest that rises again on the seventh day. A shortcut that leaves a quest at step 4 of 3. A daily quest that's quietly in the journal twice. You'll write the heart of the log yourself, then bring in the builder's parts one at a time, laying each ghost with a different tool from this unit. The last step adds the checks that keep them all away.

            **A sample run.** After a day's adventuring, the finished log prints:

            ```text
            Accepted: Wolves at the mill
            Accepted: The lost ring
            Wolves at the mill: step 1/3
            Wolves at the mill: step 2/3
            The lost ring: step 1/2
            The lost ring: done! +40 gold
            Accepted: Rats in the cellar
            Abandoned: Rats in the cellar
            Accepted: Feed the hounds
            Feed the hounds: done! +5 gold
            Day 2: back on the board: Feed the hounds.
            Day 3: nothing new.
            Day 4: nothing new.
            Day 5: nothing new.
            Day 6: nothing new.
            Day 7: nothing new.
            Wolves at the mill: done! +25 gold
            Already in your journal: Feed the hounds
            Gold: 100
            D-001 Feed the hounds: step 0/1
            Checks:
            every reward paid once: ok
            abandoned quests are gone: ok
            finished quests stay finished: ok
            the hounds are listed once: ok
            ```

            **The quests.** Each has an id, a name, a number of steps and a reward:

            - Z01-Q001, Wolves at the mill: 3 steps, 25 gold.
            - Z01-Q002, The lost ring: 2 steps, 40 gold.
            - Z01-Q003, Rats in the cellar: 1 step, 10 gold.
            - D-001, Feed the hounds: 1 step, 5 gold. Ids starting `D-` are daily quests, back on the board every morning.

            **The plan:**

            1. The log: quests, gold, accepting, and the journal. You write it.
            2. Advancing a step. The haunting: steps that won't add up. Make a hypothesis from the numbers (lesson 4.3.1).
            3. Finishing a quest. The haunting: rewards paid twice. Follow the call stack (lesson 4.3.4).
            4. Abandoning a quest. The haunting: the journal crashes. Shrink it to a minimal reproduction (lesson 4.3.7).
            5. A new day. The haunting: a finished quest comes back. Find the day with a conditional breakpoint and trace lines (lessons 4.3.3 and 4.3.6).
            6. Shortcuts. The haunting: a quest past its last step. Catch it with an assertion (lesson 4.3.9).
            7. No quest twice. The haunting: a patch over a symptom. Fix the root cause (lesson 4.3.10).
            8. The checks: one for each haunting, so none can come back unnoticed.

            From step 2, each step starts from your code for the step before, with the builder's next part added, and new lines at the top that do what the players did: they're the reproduction (lesson 4.3.2). Run it, and compare the output with the step's sample. Then find the bug with the step's tool, and fix it without changing anything else, because everything you've already fixed works.

            **For each haunting:**

            1. Say what should happen, and what happens instead.
            2. Use the tool to find where the value first goes wrong.
            3. Fix the root cause there, never the symptom.
            4. Run it again, and check every line of the output, not just the new ones.

            To use breakpoints, watches and the call stack, copy the step's code into the Scratchpad.
            """,
        UnderTheHood = """
            **Taking over haunted code.** Fixing someone else's broken program is everyday work for programmers, and this is how they do it. They don't paste everything in and hope. They bring the code in a part at a time and run it after each, so when something goes wrong, it's almost always in the part just added.

            **Reports become reproductions.** "Sometimes a finished quest comes back" can't be debugged. The lines a step adds at the top can: they do exactly what the player did, every time. Professionals turn every bug report into lines like these before they look for the cause.

            **One ghost at a time.** Each step has one bug, and you fix one thing before you run again. Two fixes at once make it impossible to tell which one helped, or which one broke something else.

            **Lay them for good.** A bug that happened once can happen again, often when someone "tidies" the code the fix was in. So the last step writes a check for every haunting, and runs them all, every time. Unit 4.4 turns checks like these into tests that run themselves, and lesson 4.4.9 makes one for every bug you fix.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller log: the bounty board",
                """
                BountyBoard board = new BountyBoard();
                Console.WriteLine(board.Post("Bandit chief", 50));
                Console.WriteLine(board.Post("Wolf pelts", 10));
                Console.WriteLine(board.Claim("Wolf pelts"));
                Console.WriteLine(board.Claim("Wolf pelts"));
                Console.WriteLine(board.Show());
                Console.WriteLine("Checks:");
                Expect("a claimed bounty is gone", !board.IsPosted("Wolf pelts"));
                Expect("the rest stay posted", board.IsPosted("Bandit chief"));

                void Expect(string what, bool holds)
                {
                    Console.WriteLine($"{what}: {(holds ? "ok" : "FAILED")}");
                }

                class BountyBoard
                {
                    private readonly Dictionary<string, int> _bounties = new();

                    public string Post(string target, int reward)
                    {
                        _bounties[target] = reward;
                        return $"Posted: {target}, {reward} gold";
                    }

                    public string Claim(string target)
                    {
                        if (!_bounties.TryGetValue(target, out int reward))
                        {
                            return $"No bounty on {target}.";
                        }

                        _bounties.Remove(target);
                        return $"Claimed: {target}, {reward} gold";
                    }

                    public bool IsPosted(string target) => _bounties.ContainsKey(target);

                    public string Show() => $"Still posted: {string.Join(", ", _bounties.Keys.OrderBy(target => target))}";
                }
                """,
                """
                This prints:

                ```text
                Posted: Bandit chief, 50 gold
                Posted: Wolf pelts, 10 gold
                Claimed: Wolf pelts, 10 gold
                No bounty on Wolf pelts.
                Still posted: Bandit chief
                Checks:
                a claimed bounty is gone: ok
                the rest stay posted: ok
                ```

                The shape of the finished quest log, much smaller. The lines at the top do what a player would, including the awkward thing, claiming the same bounty twice. The class keeps its data private and answers with lines to print. At the end, a check for each thing that must stay true prints ok, or FAILED with its name, so a bug that comes back is caught at once.

                Show sorts the names, because a dictionary's order isn't promised (lesson 3.2.4).

                **Try this:** break Claim on purpose, by deleting its Remove line. The second claim now succeeds, and the first check says FAILED.
                """),
            new WorkedExample(
                "Bringing in a builder's part",
                """
                // The builder's Restock: every item goes back up to 5.
                Dictionary<string, int> stock = new()
                {
                    ["rope"] = 2,
                    ["torch"] = 0,
                    ["potion"] = 4,
                };

                Restock(stock);
                foreach (string item in stock.Keys.OrderBy(name => name))
                {
                    Console.WriteLine($"{item}: {stock[item]}");
                }

                void Restock(Dictionary<string, int> shelf)
                {
                    foreach (string item in shelf.Keys.ToList())
                    {
                        shelf[item] += 5;
                    }
                }
                """,
                """
                This prints `potion: 9`, `rope: 7` and `torch: 5`, and the builder's note says every item goes back up to 5.

                Take it the way every step of the project goes:

                1. Say what should happen, and what does: all three should be 5, and only the torch is.
                2. The numbers give the hypothesis: each item is exactly 5 more than it was. That's `+=` where `=` was meant.
                3. Test it: put a breakpoint on the line inside Restock's loop and watch `shelf[item]`. Each stop shows the old count, about to be raised by 5.
                4. Fix the root cause, `shelf[item] = 5;`, and run it again, checking every line: all three say 5.

                Restock loops over a copy of the keys, made with ToList, because changing a dictionary while foreach walks it is the same mistake as changing a list (lesson 3.1.7).

                **Try this:** make the fix, then add `["map"] = 7` to the stock. Is a shop that brings a 7 down to 5 what the note meant? Notes can be wrong too: ask before you fix.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Dictionary<string, int> done = new()
                {
                    ["Z01-Q001"] = 0,
                };

                for (int i = 0; i < 3; i++)
                {
                    done["Z01-Q001"] = 1;
                }

                Console.WriteLine(done["Z01-Q001"]);
                """,
                "Step 2's haunting, in miniature. What does this print?",
                ["1", "3", "0", "4"],
                0,
                "Each trip sets the step to 1, so it's 1 however many times it runs: only ever the last value, never a total. The step should go up by one each time."),
            new PredictQuestion(
                """
                string id = "Z01-Q002";
                for (int day = 1; day <= 14; day++)
                {
                    if (id.StartsWith("D-") || day % 7 == 0)
                    {
                        Console.WriteLine($"Day {day}: it's back");
                    }
                }
                """,
                "This is step 5's builder's condition, for The lost ring. On which days does it come back?",
                ["Day 7 and day 14", "Every day", "Never", "Day 1 and day 8"],
                0,
                "The lost ring isn't a daily quest, but || makes the whole condition true whenever day % 7 is 0, so every seventh day brings back every finished quest."),
            new PredictQuestion(
                """
                List<string> open = ["D-001", "D-001"];
                Console.WriteLine(string.Join(", ", open.Distinct()));
                Console.WriteLine(open.Count);
                """,
                "Step 7's patch, in miniature. What does this print?",
                ["D-001, then 2", "D-001, then 1", "D-001, D-001, then 2", "D-001, D-001, then 1"],
                0,
                "Distinct changes what's shown, not what's in the list. The duplicate is still there, and anything that counts the list sees it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.3.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the log",
                Prompt = """
                    Without looking back, start the log. Begin with the comment `// The haunted quest log`, which stays in every step.

                    - A positional record `Quest(string Id, string Name, int Steps, int Reward)`.
                    - A class `QuestLog` with a primary constructor taking the starting gold; a private readonly list of open quests, `_open`; a private readonly dictionary from a quest's id to the steps done, `_done`; and a `Gold` property that only the class can set.
                    - `public string Accept(Quest quest)`: adds the quest to `_open`, sets its steps done to 0, and gives back `Accepted: ` and the name.
                    - `public string Show()`: the journal, as one string: `Gold: ` and the gold, then a line for each open quest with its id, name and steps done out of its steps. Join the lines with `"\n"`.

                    At the top, make a log with 30 gold, accept the wolves and the lost ring from the Concept's list, printing what Accept gives back, then print the journal:

                    ```text
                    Accepted: Wolves at the mill
                    Accepted: The lost ring
                    Gold: 30
                    Z01-Q001 Wolves at the mill: step 0/3
                    Z01-Q002 The lost ring: step 0/2
                    ```
                    """,
                ExpectedOutput = "Accepted: Wolves at the mill\nAccepted: The lost ring\nGold: 30\nZ01-Q001 Wolves at the mill: step 0/3\nZ01-Q002 The lost ring: step 0/2",
                MustContain = ["// The haunted quest log", "record Quest(string Id, string Name, int Steps, int Reward)", "class QuestLog(int gold)", "public string Accept(Quest quest)", "public string Show()"],
                MustNotContain = ["step 0/3", "Gold: 30"],
                Hint = "Show starts a List<string> with $\"Gold: {Gold}\", adds $\"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}\" for each open quest, then gives back string.Join(\"\\n\", lines).",
                Solution = """
                    // The haunted quest log

                    QuestLog log = new QuestLog(30);
                    Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                    Console.WriteLine(log.Show());

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public string Accept(Quest quest)
                        {
                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: steps that won't add up",
                Prompt = """
                    The builder's Advance is in, and the new lines at the top advance the wolves twice. Players say the wolves are stuck on step 1: the output says step 1/3 both times, and so does the journal. The number is only ever 1, never a total: make a hypothesis from that, test it with a breakpoint in Advance and the watch `_done[id]`, and fix it. It should print:

                    ```text
                    Accepted: Wolves at the mill
                    Accepted: The lost ring
                    Wolves at the mill: step 1/3
                    Wolves at the mill: step 2/3
                    Gold: 30
                    Z01-Q001 Wolves at the mill: step 2/3
                    Z01-Q002 The lost ring: step 0/2
                    ```
                    """,
                StarterCode = """
                    // The haunted quest log

                    QuestLog log = new QuestLog(30);
                    Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Show());

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public string Accept(Quest quest)
                        {
                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id] = 1;
                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }
                    }
                    """,
                ExpectedOutput = "Accepted: Wolves at the mill\nAccepted: The lost ring\nWolves at the mill: step 1/3\nWolves at the mill: step 2/3\nGold: 30\nZ01-Q001 Wolves at the mill: step 2/3\nZ01-Q002 The lost ring: step 0/2",
                MustNotContain = ["_done[id] = 1;"],
                Hint = "Only ever the last value, never a total, is the sign of = where adding was meant (lesson 4.3.1). Each advance is one more step than before.",
                Solution = """
                    // The haunted quest log

                    QuestLog log = new QuestLog(30);
                    Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Show());

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public string Accept(Quest quest)
                        {
                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id]++;
                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: paid twice",
                Prompt = """
                    Now finishing a quest pays its reward and moves it to a new list, `_finished`. The new lines finish the lost ring, worth 40, and the journal says 110 gold, not 70. Put a breakpoint inside Pay and run it: it stops twice for one quest. Read the call stack at each stop to see the two routes (lesson 4.3.4), keep the one that belongs, and remove the other. It should print:

                    ```text
                    Accepted: Wolves at the mill
                    Accepted: The lost ring
                    Wolves at the mill: step 1/3
                    Wolves at the mill: step 2/3
                    The lost ring: step 1/2
                    The lost ring: done! +40 gold
                    Gold: 70
                    Z01-Q001 Wolves at the mill: step 2/3
                    ```
                    """,
                StarterCode = """
                    // The haunted quest log

                    QuestLog log = new QuestLog(30);
                    Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Show());

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly List<Quest> _finished = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public string Accept(Quest quest)
                        {
                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id]++;
                            if (_done[id] == quest.Steps)
                            {
                                Pay(quest.Reward);
                                Finish(quest);
                                return $"{quest.Name}: done! +{quest.Reward} gold";
                            }

                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }

                        private void Finish(Quest quest)
                        {
                            _open.Remove(quest);
                            _finished.Add(quest);
                            Pay(quest.Reward);
                        }

                        private void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Accepted: Wolves at the mill\nAccepted: The lost ring\nWolves at the mill: step 1/3\nWolves at the mill: step 2/3\nThe lost ring: step 1/2\nThe lost ring: done! +40 gold\nGold: 70\nZ01-Q001 Wolves at the mill: step 2/3",
                MustContain = ["private void Finish(Quest quest)"],
                Hint = "One stop's second line is QuestLog.Advance, the other's is QuestLog.Finish. Finishing a quest is what pays for it, so the Pay in Advance goes.",
                Solution = """
                    // The haunted quest log

                    QuestLog log = new QuestLog(30);
                    Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Show());

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly List<Quest> _finished = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public string Accept(Quest quest)
                        {
                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id]++;
                            if (_done[id] == quest.Steps)
                            {
                                Finish(quest);
                                return $"{quest.Name}: done! +{quest.Reward} gold";
                            }

                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }

                        private void Finish(Quest quest)
                        {
                            _open.Remove(quest);
                            _finished.Add(quest);
                            Pay(quest.Reward);
                        }

                        private void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.11.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the journal that crashes",
                Prompt = """
                    The builder's Abandon is in, and the new lines accept the rats and abandon them. The program prints `Accepted: Rats in the cellar` and crashes with an InvalidOperationException. On a copy, shrink it to a minimal reproduction (lesson 4.3.7): a list, a foreach over it, and a Remove. Then fix Abandon in the log: find the open quest first, outside any loop, and remove it then. If there's no open quest with that id, give back `No open quest ` and the id. It should print:

                    ```text
                    Accepted: Wolves at the mill
                    Accepted: The lost ring
                    Wolves at the mill: step 1/3
                    Wolves at the mill: step 2/3
                    The lost ring: step 1/2
                    The lost ring: done! +40 gold
                    Accepted: Rats in the cellar
                    Abandoned: Rats in the cellar
                    Gold: 70
                    Z01-Q001 Wolves at the mill: step 2/3
                    ```
                    """,
                StarterCode = """
                    // The haunted quest log

                    QuestLog log = new QuestLog(30);
                    Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q003", "Rats in the cellar", 1, 10)));
                    Console.WriteLine(log.Abandon("Z01-Q003"));
                    Console.WriteLine(log.Show());

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly List<Quest> _finished = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public string Accept(Quest quest)
                        {
                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id]++;
                            if (_done[id] == quest.Steps)
                            {
                                Finish(quest);
                                return $"{quest.Name}: done! +{quest.Reward} gold";
                            }

                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Abandon(string id)
                        {
                            string name = "";
                            foreach (Quest quest in _open)
                            {
                                if (quest.Id == id)
                                {
                                    _open.Remove(quest);
                                    name = quest.Name;
                                }
                            }

                            _done.Remove(id);
                            return name == "" ? $"No open quest {id}." : $"Abandoned: {name}";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }

                        private void Finish(Quest quest)
                        {
                            _open.Remove(quest);
                            _finished.Add(quest);
                            Pay(quest.Reward);
                        }

                        private void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Accepted: Wolves at the mill\nAccepted: The lost ring\nWolves at the mill: step 1/3\nWolves at the mill: step 2/3\nThe lost ring: step 1/2\nThe lost ring: done! +40 gold\nAccepted: Rats in the cellar\nAbandoned: Rats in the cellar\nGold: 70\nZ01-Q001 Wolves at the mill: step 2/3",
                MustContain = ["public string Abandon(string id)"],
                Hint = "Quest? quest = _open.FirstOrDefault(q => q.Id == id); finds it without a foreach of yours. If it's null, there's nothing to abandon; otherwise Remove it and its steps.",
                Solution = """
                    // The haunted quest log

                    QuestLog log = new QuestLog(30);
                    Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q003", "Rats in the cellar", 1, 10)));
                    Console.WriteLine(log.Abandon("Z01-Q003"));
                    Console.WriteLine(log.Show());

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly List<Quest> _finished = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public string Accept(Quest quest)
                        {
                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id]++;
                            if (_done[id] == quest.Steps)
                            {
                                Finish(quest);
                                return $"{quest.Name}: done! +{quest.Reward} gold";
                            }

                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Abandon(string id)
                        {
                            Quest? quest = _open.FirstOrDefault(q => q.Id == id);
                            if (quest is null)
                            {
                                return $"No open quest {id}.";
                            }

                            _open.Remove(quest);
                            _done.Remove(id);
                            return $"Abandoned: {quest.Name}";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }

                        private void Finish(Quest quest)
                        {
                            _open.Remove(quest);
                            _finished.Add(quest);
                            Pay(quest.Reward);
                        }

                        private void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the quest that came back",
                Prompt = """
                    Now each morning brings the daily quests back to the board. The new lines take and finish the hounds, then run days 2 to 7. Players say "sometimes" The lost ring comes back after it's finished, and the output shows it on day 7. In the Scratchpad, put a breakpoint in NewDay's loop with the condition `day == 7`, or add a trace line that shows the day and each quest it looks at (lesson 4.3.6), and see why the lost ring passes the if. Fix it, and take any trace lines out. It should print:

                    ```text
                    Accepted: Wolves at the mill
                    Accepted: The lost ring
                    Wolves at the mill: step 1/3
                    Wolves at the mill: step 2/3
                    The lost ring: step 1/2
                    The lost ring: done! +40 gold
                    Accepted: Rats in the cellar
                    Abandoned: Rats in the cellar
                    Accepted: Feed the hounds
                    Feed the hounds: done! +5 gold
                    Day 2: back on the board: Feed the hounds.
                    Day 3: nothing new.
                    Day 4: nothing new.
                    Day 5: nothing new.
                    Day 6: nothing new.
                    Day 7: nothing new.
                    Gold: 75
                    Z01-Q001 Wolves at the mill: step 2/3
                    D-001 Feed the hounds: step 0/1
                    ```
                    """,
                StarterCode = """
                    // The haunted quest log

                    QuestLog log = new QuestLog(30);
                    Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q003", "Rats in the cellar", 1, 10)));
                    Console.WriteLine(log.Abandon("Z01-Q003"));
                    Console.WriteLine(log.Accept(new Quest("D-001", "Feed the hounds", 1, 5)));
                    Console.WriteLine(log.Advance("D-001"));
                    for (int day = 2; day <= 7; day++)
                    {
                        Console.WriteLine(log.NewDay(day));
                    }

                    Console.WriteLine(log.Show());

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly List<Quest> _finished = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public string Accept(Quest quest)
                        {
                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id]++;
                            if (_done[id] == quest.Steps)
                            {
                                Finish(quest);
                                return $"{quest.Name}: done! +{quest.Reward} gold";
                            }

                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Abandon(string id)
                        {
                            Quest? quest = _open.FirstOrDefault(q => q.Id == id);
                            if (quest is null)
                            {
                                return $"No open quest {id}.";
                            }

                            _open.Remove(quest);
                            _done.Remove(id);
                            return $"Abandoned: {quest.Name}";
                        }

                        public string NewDay(int day)
                        {
                            List<string> back = [];
                            foreach (Quest quest in _finished.ToList())
                            {
                                if (quest.Id.StartsWith("D-") || day % 7 == 0)
                                {
                                    _finished.Remove(quest);
                                    _open.Add(quest);
                                    _done[quest.Id] = 0;
                                    back.Add(quest.Name);
                                }
                            }

                            return back.Count == 0 ? $"Day {day}: nothing new." : $"Day {day}: back on the board: {string.Join(", ", back)}.";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }

                        private void Finish(Quest quest)
                        {
                            _open.Remove(quest);
                            _finished.Add(quest);
                            Pay(quest.Reward);
                        }

                        private void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Accepted: Wolves at the mill\nAccepted: The lost ring\nWolves at the mill: step 1/3\nWolves at the mill: step 2/3\nThe lost ring: step 1/2\nThe lost ring: done! +40 gold\nAccepted: Rats in the cellar\nAbandoned: Rats in the cellar\nAccepted: Feed the hounds\nFeed the hounds: done! +5 gold\nDay 2: back on the board: Feed the hounds.\nDay 3: nothing new.\nDay 4: nothing new.\nDay 5: nothing new.\nDay 6: nothing new.\nDay 7: nothing new.\nGold: 75\nZ01-Q001 Wolves at the mill: step 2/3\nD-001 Feed the hounds: step 0/1",
                MustNotContain = ["day % 7", "TRACE"],
                Hint = "Only daily quests come back. The || makes the if true for every quest whenever day % 7 is 0, daily or not.",
                Solution = """
                    // The haunted quest log

                    QuestLog log = new QuestLog(30);
                    Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q003", "Rats in the cellar", 1, 10)));
                    Console.WriteLine(log.Abandon("Z01-Q003"));
                    Console.WriteLine(log.Accept(new Quest("D-001", "Feed the hounds", 1, 5)));
                    Console.WriteLine(log.Advance("D-001"));
                    for (int day = 2; day <= 7; day++)
                    {
                        Console.WriteLine(log.NewDay(day));
                    }

                    Console.WriteLine(log.Show());

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly List<Quest> _finished = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public string Accept(Quest quest)
                        {
                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id]++;
                            if (_done[id] == quest.Steps)
                            {
                                Finish(quest);
                                return $"{quest.Name}: done! +{quest.Reward} gold";
                            }

                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Abandon(string id)
                        {
                            Quest? quest = _open.FirstOrDefault(q => q.Id == id);
                            if (quest is null)
                            {
                                return $"No open quest {id}.";
                            }

                            _open.Remove(quest);
                            _done.Remove(id);
                            return $"Abandoned: {quest.Name}";
                        }

                        public string NewDay(int day)
                        {
                            List<string> back = [];
                            foreach (Quest quest in _finished.ToList())
                            {
                                if (quest.Id.StartsWith("D-"))
                                {
                                    _finished.Remove(quest);
                                    _open.Add(quest);
                                    _done[quest.Id] = 0;
                                    back.Add(quest.Name);
                                }
                            }

                            return back.Count == 0 ? $"Day {day}: nothing new." : $"Day {day}: back on the board: {string.Join(", ", back)}.";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }

                        private void Finish(Quest quest)
                        {
                            _open.Remove(quest);
                            _finished.Add(quest);
                            Pay(quest.Reward);
                        }

                        private void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: past the last step",
                Prompt = """
                    The builder added shortcuts: Skip moves a quest on two steps, through Advance. The new line skips the wolves, who were at step 2 of 3, and the journal shows step 4/3: a quest that can never finish. Catch it where it happens:

                    - Add Check and AssertionFailedException from lesson 4.3.9.
                    - In Advance, straight after the steps change, assert that steps done is never more than the quest's steps.
                    - Wrap the lines at the top in a top-level handler: a try block, and `catch (Exception ex)` printing `Bug found: `, the exception's class name, a colon and its message.

                    Run it, and the assertion stops it in Advance. Then fix Advance so a shortcut can't take a quest past its last step, keeping the assertion. It should print:

                    ```text
                    Accepted: Wolves at the mill
                    Accepted: The lost ring
                    Wolves at the mill: step 1/3
                    Wolves at the mill: step 2/3
                    The lost ring: step 1/2
                    The lost ring: done! +40 gold
                    Accepted: Rats in the cellar
                    Abandoned: Rats in the cellar
                    Accepted: Feed the hounds
                    Feed the hounds: done! +5 gold
                    Day 2: back on the board: Feed the hounds.
                    Day 3: nothing new.
                    Day 4: nothing new.
                    Day 5: nothing new.
                    Day 6: nothing new.
                    Day 7: nothing new.
                    Wolves at the mill: done! +25 gold
                    Gold: 100
                    D-001 Feed the hounds: step 0/1
                    ```
                    """,
                StarterCode = """
                    // The haunted quest log

                    QuestLog log = new QuestLog(30);
                    Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q001"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Advance("Z01-Q002"));
                    Console.WriteLine(log.Accept(new Quest("Z01-Q003", "Rats in the cellar", 1, 10)));
                    Console.WriteLine(log.Abandon("Z01-Q003"));
                    Console.WriteLine(log.Accept(new Quest("D-001", "Feed the hounds", 1, 5)));
                    Console.WriteLine(log.Advance("D-001"));
                    for (int day = 2; day <= 7; day++)
                    {
                        Console.WriteLine(log.NewDay(day));
                    }

                    Console.WriteLine(log.Skip("Z01-Q001"));
                    Console.WriteLine(log.Show());

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly List<Quest> _finished = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public string Accept(Quest quest)
                        {
                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id, int steps = 1)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id] += steps;
                            if (_done[id] == quest.Steps)
                            {
                                Finish(quest);
                                return $"{quest.Name}: done! +{quest.Reward} gold";
                            }

                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Skip(string id) => Advance(id, 2);

                        public string Abandon(string id)
                        {
                            Quest? quest = _open.FirstOrDefault(q => q.Id == id);
                            if (quest is null)
                            {
                                return $"No open quest {id}.";
                            }

                            _open.Remove(quest);
                            _done.Remove(id);
                            return $"Abandoned: {quest.Name}";
                        }

                        public string NewDay(int day)
                        {
                            List<string> back = [];
                            foreach (Quest quest in _finished.ToList())
                            {
                                if (quest.Id.StartsWith("D-"))
                                {
                                    _finished.Remove(quest);
                                    _open.Add(quest);
                                    _done[quest.Id] = 0;
                                    back.Add(quest.Name);
                                }
                            }

                            return back.Count == 0 ? $"Day {day}: nothing new." : $"Day {day}: back on the board: {string.Join(", ", back)}.";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }

                        private void Finish(Quest quest)
                        {
                            _open.Remove(quest);
                            _finished.Add(quest);
                            Pay(quest.Reward);
                        }

                        private void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }
                    """,
                ExpectedOutput = "Accepted: Wolves at the mill\nAccepted: The lost ring\nWolves at the mill: step 1/3\nWolves at the mill: step 2/3\nThe lost ring: step 1/2\nThe lost ring: done! +40 gold\nAccepted: Rats in the cellar\nAbandoned: Rats in the cellar\nAccepted: Feed the hounds\nFeed the hounds: done! +5 gold\nDay 2: back on the board: Feed the hounds.\nDay 3: nothing new.\nDay 4: nothing new.\nDay 5: nothing new.\nDay 6: nothing new.\nDay 7: nothing new.\nWolves at the mill: done! +25 gold\nGold: 100\nD-001 Feed the hounds: step 0/1",
                MustContain = ["Check.That(_done[id] <= quest.Steps", "class AssertionFailedException", "catch (Exception ex)"],
                Hint = "Before the fix, it reports that Wolves at the mill is at step 4 of 3. Math.Min(_done[id] + steps, quest.Steps) keeps a shortcut from overshooting, and then the quest finishes.",
                Solution = """
                    // The haunted quest log

                    try
                    {
                        QuestLog log = new QuestLog(30);
                        Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                        Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                        Console.WriteLine(log.Advance("Z01-Q001"));
                        Console.WriteLine(log.Advance("Z01-Q001"));
                        Console.WriteLine(log.Advance("Z01-Q002"));
                        Console.WriteLine(log.Advance("Z01-Q002"));
                        Console.WriteLine(log.Accept(new Quest("Z01-Q003", "Rats in the cellar", 1, 10)));
                        Console.WriteLine(log.Abandon("Z01-Q003"));
                        Console.WriteLine(log.Accept(new Quest("D-001", "Feed the hounds", 1, 5)));
                        Console.WriteLine(log.Advance("D-001"));
                        for (int day = 2; day <= 7; day++)
                        {
                            Console.WriteLine(log.NewDay(day));
                        }

                        Console.WriteLine(log.Skip("Z01-Q001"));
                        Console.WriteLine(log.Show());
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                    }

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly List<Quest> _finished = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public string Accept(Quest quest)
                        {
                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id, int steps = 1)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id] = Math.Min(_done[id] + steps, quest.Steps);
                            Check.That(_done[id] <= quest.Steps, $"{quest.Name} is at step {_done[id]} of {quest.Steps}.");
                            if (_done[id] == quest.Steps)
                            {
                                Finish(quest);
                                return $"{quest.Name}: done! +{quest.Reward} gold";
                            }

                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Skip(string id) => Advance(id, 2);

                        public string Abandon(string id)
                        {
                            Quest? quest = _open.FirstOrDefault(q => q.Id == id);
                            if (quest is null)
                            {
                                return $"No open quest {id}.";
                            }

                            _open.Remove(quest);
                            _done.Remove(id);
                            return $"Abandoned: {quest.Name}";
                        }

                        public string NewDay(int day)
                        {
                            List<string> back = [];
                            foreach (Quest quest in _finished.ToList())
                            {
                                if (quest.Id.StartsWith("D-"))
                                {
                                    _finished.Remove(quest);
                                    _open.Add(quest);
                                    _done[quest.Id] = 0;
                                    back.Add(quest.Name);
                                }
                            }

                            return back.Count == 0 ? $"Day {day}: nothing new." : $"Day {day}: back on the board: {string.Join(", ", back)}.";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }

                        private void Finish(Quest quest)
                        {
                            _open.Remove(quest);
                            _finished.Add(quest);
                            Pay(quest.Reward);
                        }

                        private void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: in the journal twice",
                Prompt = """
                    Players once saw Feed the hounds twice in the journal, and the builder's fix was to make Show use Distinct. The journal looks right, but the new line, which takes the hounds again while they're still open, adds a second copy to `_open`. Fix the root cause (lesson 4.3.10): add `public bool IsOpen(string id)`, make Accept refuse a quest that's already open with `Already in your journal: ` and its name, and take the patch out of Show. It should print:

                    ```text
                    Accepted: Wolves at the mill
                    Accepted: The lost ring
                    Wolves at the mill: step 1/3
                    Wolves at the mill: step 2/3
                    The lost ring: step 1/2
                    The lost ring: done! +40 gold
                    Accepted: Rats in the cellar
                    Abandoned: Rats in the cellar
                    Accepted: Feed the hounds
                    Feed the hounds: done! +5 gold
                    Day 2: back on the board: Feed the hounds.
                    Day 3: nothing new.
                    Day 4: nothing new.
                    Day 5: nothing new.
                    Day 6: nothing new.
                    Day 7: nothing new.
                    Wolves at the mill: done! +25 gold
                    Already in your journal: Feed the hounds
                    Gold: 100
                    D-001 Feed the hounds: step 0/1
                    ```
                    """,
                StarterCode = """
                    // The haunted quest log

                    try
                    {
                        QuestLog log = new QuestLog(30);
                        Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                        Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                        Console.WriteLine(log.Advance("Z01-Q001"));
                        Console.WriteLine(log.Advance("Z01-Q001"));
                        Console.WriteLine(log.Advance("Z01-Q002"));
                        Console.WriteLine(log.Advance("Z01-Q002"));
                        Console.WriteLine(log.Accept(new Quest("Z01-Q003", "Rats in the cellar", 1, 10)));
                        Console.WriteLine(log.Abandon("Z01-Q003"));
                        Console.WriteLine(log.Accept(new Quest("D-001", "Feed the hounds", 1, 5)));
                        Console.WriteLine(log.Advance("D-001"));
                        for (int day = 2; day <= 7; day++)
                        {
                            Console.WriteLine(log.NewDay(day));
                        }

                        Console.WriteLine(log.Skip("Z01-Q001"));
                        Console.WriteLine(log.Accept(new Quest("D-001", "Feed the hounds", 1, 5)));
                        Console.WriteLine(log.Show());
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                    }

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly List<Quest> _finished = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public string Accept(Quest quest)
                        {
                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id, int steps = 1)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id] = Math.Min(_done[id] + steps, quest.Steps);
                            Check.That(_done[id] <= quest.Steps, $"{quest.Name} is at step {_done[id]} of {quest.Steps}.");
                            if (_done[id] == quest.Steps)
                            {
                                Finish(quest);
                                return $"{quest.Name}: done! +{quest.Reward} gold";
                            }

                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Skip(string id) => Advance(id, 2);

                        public string Abandon(string id)
                        {
                            Quest? quest = _open.FirstOrDefault(q => q.Id == id);
                            if (quest is null)
                            {
                                return $"No open quest {id}.";
                            }

                            _open.Remove(quest);
                            _done.Remove(id);
                            return $"Abandoned: {quest.Name}";
                        }

                        public string NewDay(int day)
                        {
                            List<string> back = [];
                            foreach (Quest quest in _finished.ToList())
                            {
                                if (quest.Id.StartsWith("D-"))
                                {
                                    _finished.Remove(quest);
                                    _open.Add(quest);
                                    _done[quest.Id] = 0;
                                    back.Add(quest.Name);
                                }
                            }

                            return back.Count == 0 ? $"Day {day}: nothing new." : $"Day {day}: back on the board: {string.Join(", ", back)}.";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open.Distinct())
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }

                        private void Finish(Quest quest)
                        {
                            _open.Remove(quest);
                            _finished.Add(quest);
                            Pay(quest.Reward);
                        }

                        private void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
                ExpectedOutput = "Accepted: Wolves at the mill\nAccepted: The lost ring\nWolves at the mill: step 1/3\nWolves at the mill: step 2/3\nThe lost ring: step 1/2\nThe lost ring: done! +40 gold\nAccepted: Rats in the cellar\nAbandoned: Rats in the cellar\nAccepted: Feed the hounds\nFeed the hounds: done! +5 gold\nDay 2: back on the board: Feed the hounds.\nDay 3: nothing new.\nDay 4: nothing new.\nDay 5: nothing new.\nDay 6: nothing new.\nDay 7: nothing new.\nWolves at the mill: done! +25 gold\nAlready in your journal: Feed the hounds\nGold: 100\nD-001 Feed the hounds: step 0/1",
                MustContain = ["public bool IsOpen(string id)"],
                MustNotContain = ["Distinct"],
                Hint = "IsOpen is one line with Any. Accept checks it first and returns early. With no duplicates left in _open, Show can loop over _open itself.",
                Solution = """
                    // The haunted quest log

                    try
                    {
                        QuestLog log = new QuestLog(30);
                        Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                        Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                        Console.WriteLine(log.Advance("Z01-Q001"));
                        Console.WriteLine(log.Advance("Z01-Q001"));
                        Console.WriteLine(log.Advance("Z01-Q002"));
                        Console.WriteLine(log.Advance("Z01-Q002"));
                        Console.WriteLine(log.Accept(new Quest("Z01-Q003", "Rats in the cellar", 1, 10)));
                        Console.WriteLine(log.Abandon("Z01-Q003"));
                        Console.WriteLine(log.Accept(new Quest("D-001", "Feed the hounds", 1, 5)));
                        Console.WriteLine(log.Advance("D-001"));
                        for (int day = 2; day <= 7; day++)
                        {
                            Console.WriteLine(log.NewDay(day));
                        }

                        Console.WriteLine(log.Skip("Z01-Q001"));
                        Console.WriteLine(log.Accept(new Quest("D-001", "Feed the hounds", 1, 5)));
                        Console.WriteLine(log.Show());
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                    }

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly List<Quest> _finished = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public bool IsOpen(string id) => _open.Any(quest => quest.Id == id);

                        public string Accept(Quest quest)
                        {
                            if (IsOpen(quest.Id))
                            {
                                return $"Already in your journal: {quest.Name}";
                            }

                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id, int steps = 1)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id] = Math.Min(_done[id] + steps, quest.Steps);
                            Check.That(_done[id] <= quest.Steps, $"{quest.Name} is at step {_done[id]} of {quest.Steps}.");
                            if (_done[id] == quest.Steps)
                            {
                                Finish(quest);
                                return $"{quest.Name}: done! +{quest.Reward} gold";
                            }

                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Skip(string id) => Advance(id, 2);

                        public string Abandon(string id)
                        {
                            Quest? quest = _open.FirstOrDefault(q => q.Id == id);
                            if (quest is null)
                            {
                                return $"No open quest {id}.";
                            }

                            _open.Remove(quest);
                            _done.Remove(id);
                            return $"Abandoned: {quest.Name}";
                        }

                        public string NewDay(int day)
                        {
                            List<string> back = [];
                            foreach (Quest quest in _finished.ToList())
                            {
                                if (quest.Id.StartsWith("D-"))
                                {
                                    _finished.Remove(quest);
                                    _open.Add(quest);
                                    _done[quest.Id] = 0;
                                    back.Add(quest.Name);
                                }
                            }

                            return back.Count == 0 ? $"Day {day}: nothing new." : $"Day {day}: back on the board: {string.Join(", ", back)}.";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }

                        private void Finish(Quest quest)
                        {
                            _open.Remove(quest);
                            _finished.Add(quest);
                            Pay(quest.Reward);
                        }

                        private void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.3.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: lay them for good",
                Prompt = """
                    Every haunting is fixed. Now make sure none can come back. Add `public int OpenCount`, the number of open quests, and a local function `void Expect(string what, bool holds)` that prints the check's name and `ok` or `FAILED`. After the journal, inside the try block, print `Checks:` and check, one line each: every reward paid once (the gold is 100), abandoned quests are gone (Z01-Q003 isn't open), finished quests stay finished (Z01-Q002 isn't open), and the hounds are listed once (there's 1 open quest). The finished log prints:

                    ```text
                    Accepted: Wolves at the mill
                    Accepted: The lost ring
                    Wolves at the mill: step 1/3
                    Wolves at the mill: step 2/3
                    The lost ring: step 1/2
                    The lost ring: done! +40 gold
                    Accepted: Rats in the cellar
                    Abandoned: Rats in the cellar
                    Accepted: Feed the hounds
                    Feed the hounds: done! +5 gold
                    Day 2: back on the board: Feed the hounds.
                    Day 3: nothing new.
                    Day 4: nothing new.
                    Day 5: nothing new.
                    Day 6: nothing new.
                    Day 7: nothing new.
                    Wolves at the mill: done! +25 gold
                    Already in your journal: Feed the hounds
                    Gold: 100
                    D-001 Feed the hounds: step 0/1
                    Checks:
                    every reward paid once: ok
                    abandoned quests are gone: ok
                    finished quests stay finished: ok
                    the hounds are listed once: ok
                    ```
                    """,
                StarterCode = """
                    // The haunted quest log

                    try
                    {
                        QuestLog log = new QuestLog(30);
                        Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                        Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                        Console.WriteLine(log.Advance("Z01-Q001"));
                        Console.WriteLine(log.Advance("Z01-Q001"));
                        Console.WriteLine(log.Advance("Z01-Q002"));
                        Console.WriteLine(log.Advance("Z01-Q002"));
                        Console.WriteLine(log.Accept(new Quest("Z01-Q003", "Rats in the cellar", 1, 10)));
                        Console.WriteLine(log.Abandon("Z01-Q003"));
                        Console.WriteLine(log.Accept(new Quest("D-001", "Feed the hounds", 1, 5)));
                        Console.WriteLine(log.Advance("D-001"));
                        for (int day = 2; day <= 7; day++)
                        {
                            Console.WriteLine(log.NewDay(day));
                        }

                        Console.WriteLine(log.Skip("Z01-Q001"));
                        Console.WriteLine(log.Accept(new Quest("D-001", "Feed the hounds", 1, 5)));
                        Console.WriteLine(log.Show());
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                    }

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly List<Quest> _finished = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public bool IsOpen(string id) => _open.Any(quest => quest.Id == id);

                        public string Accept(Quest quest)
                        {
                            if (IsOpen(quest.Id))
                            {
                                return $"Already in your journal: {quest.Name}";
                            }

                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id, int steps = 1)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id] = Math.Min(_done[id] + steps, quest.Steps);
                            Check.That(_done[id] <= quest.Steps, $"{quest.Name} is at step {_done[id]} of {quest.Steps}.");
                            if (_done[id] == quest.Steps)
                            {
                                Finish(quest);
                                return $"{quest.Name}: done! +{quest.Reward} gold";
                            }

                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Skip(string id) => Advance(id, 2);

                        public string Abandon(string id)
                        {
                            Quest? quest = _open.FirstOrDefault(q => q.Id == id);
                            if (quest is null)
                            {
                                return $"No open quest {id}.";
                            }

                            _open.Remove(quest);
                            _done.Remove(id);
                            return $"Abandoned: {quest.Name}";
                        }

                        public string NewDay(int day)
                        {
                            List<string> back = [];
                            foreach (Quest quest in _finished.ToList())
                            {
                                if (quest.Id.StartsWith("D-"))
                                {
                                    _finished.Remove(quest);
                                    _open.Add(quest);
                                    _done[quest.Id] = 0;
                                    back.Add(quest.Name);
                                }
                            }

                            return back.Count == 0 ? $"Day {day}: nothing new." : $"Day {day}: back on the board: {string.Join(", ", back)}.";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }

                        private void Finish(Quest quest)
                        {
                            _open.Remove(quest);
                            _finished.Add(quest);
                            Pay(quest.Reward);
                        }

                        private void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
                ExpectedOutput = "Accepted: Wolves at the mill\nAccepted: The lost ring\nWolves at the mill: step 1/3\nWolves at the mill: step 2/3\nThe lost ring: step 1/2\nThe lost ring: done! +40 gold\nAccepted: Rats in the cellar\nAbandoned: Rats in the cellar\nAccepted: Feed the hounds\nFeed the hounds: done! +5 gold\nDay 2: back on the board: Feed the hounds.\nDay 3: nothing new.\nDay 4: nothing new.\nDay 5: nothing new.\nDay 6: nothing new.\nDay 7: nothing new.\nWolves at the mill: done! +25 gold\nAlready in your journal: Feed the hounds\nGold: 100\nD-001 Feed the hounds: step 0/1\nChecks:\nevery reward paid once: ok\nabandoned quests are gone: ok\nfinished quests stay finished: ok\nthe hounds are listed once: ok",
                MustContain = ["void Expect(string what, bool holds)", "public int OpenCount"],
                MustNotContain = ["Console.WriteLine(\"every"],
                Hint = "OpenCount is one line: public int OpenCount => _open.Count;. Each check is Expect(\"...\", a condition about log);, such as Expect(\"every reward paid once\", log.Gold == 100);.",
                Solution = """
                    // The haunted quest log

                    try
                    {
                        QuestLog log = new QuestLog(30);
                        Console.WriteLine(log.Accept(new Quest("Z01-Q001", "Wolves at the mill", 3, 25)));
                        Console.WriteLine(log.Accept(new Quest("Z01-Q002", "The lost ring", 2, 40)));
                        Console.WriteLine(log.Advance("Z01-Q001"));
                        Console.WriteLine(log.Advance("Z01-Q001"));
                        Console.WriteLine(log.Advance("Z01-Q002"));
                        Console.WriteLine(log.Advance("Z01-Q002"));
                        Console.WriteLine(log.Accept(new Quest("Z01-Q003", "Rats in the cellar", 1, 10)));
                        Console.WriteLine(log.Abandon("Z01-Q003"));
                        Console.WriteLine(log.Accept(new Quest("D-001", "Feed the hounds", 1, 5)));
                        Console.WriteLine(log.Advance("D-001"));
                        for (int day = 2; day <= 7; day++)
                        {
                            Console.WriteLine(log.NewDay(day));
                        }

                        Console.WriteLine(log.Skip("Z01-Q001"));
                        Console.WriteLine(log.Accept(new Quest("D-001", "Feed the hounds", 1, 5)));
                        Console.WriteLine(log.Show());
                        Console.WriteLine("Checks:");
                        Expect("every reward paid once", log.Gold == 100);
                        Expect("abandoned quests are gone", !log.IsOpen("Z01-Q003"));
                        Expect("finished quests stay finished", !log.IsOpen("Z01-Q002"));
                        Expect("the hounds are listed once", log.OpenCount == 1);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Bug found: {ex.GetType().Name}: {ex.Message}");
                    }

                    void Expect(string what, bool holds)
                    {
                        Console.WriteLine($"{what}: {(holds ? "ok" : "FAILED")}");
                    }

                    record Quest(string Id, string Name, int Steps, int Reward);

                    class QuestLog(int gold)
                    {
                        private readonly List<Quest> _open = [];
                        private readonly List<Quest> _finished = [];
                        private readonly Dictionary<string, int> _done = new();

                        public int Gold { get; private set; } = gold;

                        public int OpenCount => _open.Count;

                        public bool IsOpen(string id) => _open.Any(quest => quest.Id == id);

                        public string Accept(Quest quest)
                        {
                            if (IsOpen(quest.Id))
                            {
                                return $"Already in your journal: {quest.Name}";
                            }

                            _open.Add(quest);
                            _done[quest.Id] = 0;
                            return $"Accepted: {quest.Name}";
                        }

                        public string Advance(string id, int steps = 1)
                        {
                            Quest quest = _open.First(q => q.Id == id);
                            _done[id] = Math.Min(_done[id] + steps, quest.Steps);
                            Check.That(_done[id] <= quest.Steps, $"{quest.Name} is at step {_done[id]} of {quest.Steps}.");
                            if (_done[id] == quest.Steps)
                            {
                                Finish(quest);
                                return $"{quest.Name}: done! +{quest.Reward} gold";
                            }

                            return $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }

                        public string Skip(string id) => Advance(id, 2);

                        public string Abandon(string id)
                        {
                            Quest? quest = _open.FirstOrDefault(q => q.Id == id);
                            if (quest is null)
                            {
                                return $"No open quest {id}.";
                            }

                            _open.Remove(quest);
                            _done.Remove(id);
                            return $"Abandoned: {quest.Name}";
                        }

                        public string NewDay(int day)
                        {
                            List<string> back = [];
                            foreach (Quest quest in _finished.ToList())
                            {
                                if (quest.Id.StartsWith("D-"))
                                {
                                    _finished.Remove(quest);
                                    _open.Add(quest);
                                    _done[quest.Id] = 0;
                                    back.Add(quest.Name);
                                }
                            }

                            return back.Count == 0 ? $"Day {day}: nothing new." : $"Day {day}: back on the board: {string.Join(", ", back)}.";
                        }

                        public string Show()
                        {
                            List<string> lines = [$"Gold: {Gold}"];
                            foreach (Quest quest in _open)
                            {
                                lines.Add($"{quest.Id} {quest.Name}: step {_done[quest.Id]}/{quest.Steps}");
                            }

                            return string.Join("\n", lines);
                        }

                        private void Finish(Quest quest)
                        {
                            _open.Remove(quest);
                            _finished.Add(quest);
                            Pay(quest.Reward);
                        }

                        private void Pay(int amount)
                        {
                            Gold += amount;
                        }
                    }

                    static class Check
                    {
                        public static void That(bool condition, string message)
                        {
                            if (!condition)
                            {
                                throw new AssertionFailedException(message);
                            }
                        }
                    }

                    class AssertionFailedException(string message) : Exception(message)
                    {
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.3.11.d1",
                Prompt = """
                    A smaller log with a haunting of its own: the old well has 2 steps, but after the second the log says `step 2/2` instead of finishing it. Fix it so it prints:

                    ```text
                    The old well: step 1/2
                    The old well: done!
                    ```
                    """,
                BrokenCode = """
                    QuestLog log = new QuestLog();
                    log.Accept(new Quest("Z02-Q001", "The old well", 2));
                    Console.WriteLine(log.Advance("Z02-Q001"));
                    Console.WriteLine(log.Advance("Z02-Q001"));

                    record Quest(string Id, string Name, int Steps);

                    class QuestLog
                    {
                        private readonly Dictionary<string, Quest> _quests = new();
                        private readonly Dictionary<string, int> _done = new();

                        public void Accept(Quest quest)
                        {
                            _quests[quest.Id] = quest;
                            _done[quest.Id] = 0;
                        }

                        public string Advance(string id)
                        {
                            Quest quest = _quests[id];
                            _done[id]++;
                            return _done[id] > quest.Steps ? $"{quest.Name}: done!" : $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }
                    }
                    """,
                ExpectedOutput = "The old well: step 1/2\nThe old well: done!",
                Hint = "After the second step, done is 2 and Steps is 2. Is 2 > 2? A quest is done when it has reached its last step.",
                Solution = """
                    QuestLog log = new QuestLog();
                    log.Accept(new Quest("Z02-Q001", "The old well", 2));
                    Console.WriteLine(log.Advance("Z02-Q001"));
                    Console.WriteLine(log.Advance("Z02-Q001"));

                    record Quest(string Id, string Name, int Steps);

                    class QuestLog
                    {
                        private readonly Dictionary<string, Quest> _quests = new();
                        private readonly Dictionary<string, int> _done = new();

                        public void Accept(Quest quest)
                        {
                            _quests[quest.Id] = quest;
                            _done[quest.Id] = 0;
                        }

                        public string Advance(string id)
                        {
                            Quest quest = _quests[id];
                            _done[id]++;
                            return _done[id] >= quest.Steps ? $"{quest.Name}: done!" : $"{quest.Name}: step {_done[id]}/{quest.Steps}";
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In this project, what are the new lines at the top of each step?",
                null,
                ["The reproduction: they do what the players did, so the haunting happens every time", "Tests written with [Fact]", "The builder's notes", "Lines to delete before the step is finished"],
                0,
                "A report like \"sometimes a finished quest comes back\" can't be debugged. Lines that do exactly what the player did can, every run."),
            new QuizQuestion(
                "Rewards were paid twice. Why does the call stack help?",
                null,
                ["A breakpoint in Pay stops twice, and each stop's second line names a different caller", "It shows the gold going up", "It lists every reward ever paid", "It undoes the second payment"],
                0,
                "The method that pays is fine. The bug is that two methods call it for one quest, and the call stack names them both."),
            new QuizQuestion(
                "Why does step 6 keep the assertion after fixing Advance with Math.Min?",
                null,
                ["It guards the rule, so a later change that breaks it is caught where it happens", "The fix doesn't work without it", "Assertions make the program faster", "It prints the steps for the player"],
                0,
                "With the fix, the assertion never fires. It stays as a written-down belief that the code checks, in case a future change breaks it."),
            new QuizQuestion(
                "Why does step 7 take Distinct out of Show?",
                null,
                ["It only hid the symptom: the duplicate was still in the list", "Distinct doesn't work on records", "Distinct sorts the journal", "Show can't use LINQ"],
                0,
                "Distinct changed what the journal showed, not what the log held. With the root cause fixed, there are no duplicates to hide."),
            new QuizQuestion(
                "What is step 8's check list for?",
                null,
                ["So any haunting that comes back, a regression, shows up as FAILED the moment it runs", "To print the journal again", "To replace the top-level handler", "To make the output longer"],
                0,
                "Each check holds one fixed bug in place. Run the list after every change, and nothing you've fixed can quietly break again."),
        ],
        RecapCards =
        [
            new RecapCard("4.3.11.c1", "What are the steps for each haunting?", "Say what should happen and what does, use the right tool to find where it first goes wrong, fix the root cause there, then check every line of the output."),
            new RecapCard("4.3.11.c2", "Which tool finds who called a method twice?", "A breakpoint inside it, and the call stack: each stop's second line names the caller."),
            new RecapCard("4.3.11.c3", "Why end a fixing job with a check list?", "One check per fixed bug means a bug that comes back, a regression, shows up as FAILED straight away."),
        ],
    };
}
