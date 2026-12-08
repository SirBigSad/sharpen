namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.6, Watching your code run: finding bugs by tracing code by hand, then with Sharpen's debugger (breakpoints,
/// stepping and watching variables), and by explaining code to a rubber duck, ending with a broken dungeon to fix a room
/// at a time. Practice is mostly finding and fixing bugs, and writing programs that show what code really does.
/// </summary>
internal static class Unit_1_6
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        TracingCodeByHand(),
        BreakpointsPausingYourProgram(),
        SteppingThroughLineByLine(),
        WatchingVariablesChange(),
        RubberDuckDebugging(),
        ProjectFixTheBrokenDungeon(),
    ];

    private static LessonContent TracingCodeByHand() => new()
    {
        LessonId = "1.6.1",
        Concept = """
            A program can follow every rule of C#, run to the end without a single error, and still do the wrong thing. A mistake like that is a **bug**: a mistake in a program that makes it do the wrong thing. The compiler can't catch it, because nothing is broken as far as C# is concerned. The program does exactly what you wrote. It just isn't what you meant.

            Why it matters: bugs are the wolf that never dies, the shop that charges double, the potion that heals one time too few. You've met some already, like the loop in lesson 1.5.9 where the wolf's health stepped right past 0. This unit is about finding them, and it starts with the oldest tool there is: a pencil.

            **Tracing.** To **trace** code is to follow it step by step by hand, writing down what each variable holds as you go. You play the computer. It's like checking a shop receipt line by line instead of glancing at the total: a wrong line stands out as soon as you look at it on its own.

            **A trace table.** Give each variable a column, and go through the code a line at a time. Each time a variable changes, write its new value on a new row. That's a **trace table**:

            ```
            int gold = 10;
            gold += 5;
            gold *= 2;
            Console.WriteLine($"Gold: {gold}");
            ```

            ```text
            line  gold  output
            1     10
            2     15
            3     30
            4           Gold: 30
            ```

            **Tracing a loop.** Add a column for the condition. Each row is one trip round the loop, and the last column is the answer to the check that comes next. Keep going until you've written down the check that's false:

            ```
            int arrows = 3;
            int shots = 0;
            while (arrows > 0)
            {
                arrows--;
                shots++;
            }
            Console.WriteLine($"Shots: {shots}");
            ```

            ```text
            arrows  shots  arrows > 0?
            3       0      true
            2       1      true
            1       2      true
            0       3      false: the loop ends
            ```

            So it prints `Shots: 3`.

            **Finding a bug.** This potion should heal 3 times, 5 health each time, taking the hero from 15 to 30. It prints `Health: 25`:

            ```
            int health = 15;
            for (int sip = 1; sip < 3; sip++)
            {
                health += 5;
            }
            Console.WriteLine($"Health: {health}");
            ```

            Trace it: sip is 1 and health becomes 20; sip is 2 and health becomes 25; sip is 3, and `3 < 3` is false, so the loop ends after only 2 sips. The trace points straight at the condition, which should be `sip <= 3`.

            **The rules:**

            1. Start at the top, with each variable's first value.
            2. Do exactly what each line says, not what you meant it to say. That's where bugs hide.
            3. Write a new row each time a variable changes.
            4. In a loop, write down every check of the condition, including the last one, which is false.
            5. Write the output exactly, character for character.

            **Common slips:**

            - `=` replaces a value and `+=` adds to it, so `gold = 10;` in a loop doesn't add 10 each time.
            - Dividing two ints drops the half: `7 / 2` is 3.
            - In a for loop, the step, such as `sip++`, runs after the block, just before the next check.
            - `<` and `<=` only differ right at the edge, and the edge is exactly where a trace pays off.

            No error code points at a bug: the compiler is happy. Tracing, and the tools in the rest of this unit, are how you find one.
            """,
        UnderTheHood = """
            Your trace table is a paper copy of what the computer really keeps. Each variable is a small box in the computer's memory. Each statement reads some boxes and writes new values into others, one statement at a time, in order. When you trace, you keep the same boxes, in the same order, by hand.

            Why does tracing find bugs that reading misses? When you read your own code, your brain fills in what it expects, the way you can read a sentence with a word missing and never notice. Tracing makes you take each line exactly as it's written, one piece at a time, which is the only way the computer ever reads it.

            The word bug is older than computers: engineers were calling faults in machines bugs in the 1800s. In 1947, the team running the Harvard Mark II computer found a real moth stuck inside it, and taped it into their logbook as the "first actual case of bug being found".

            Tracing by hand is slow for long programs, so the next lessons show Sharpen pausing a real program so you can see every value. The habit you build here, saying what each line does with real numbers, is what makes that useful.
            """,
        Words =
        [
            new GlossaryWord("trace table", "A table with a column for each variable, where you write down each new value as you trace code."),
        ],
        Examples =
        [
            new WorkedExample(
                "A trace table, line by line",
                """
                int health = 30;
                health -= 8;
                health += 5;
                health -= 12;
                Console.WriteLine($"Health: {health}");
                """,
                """
                Trace it before you run it. Give health a column, and write a row for each line that changes it:

                ```text
                line  health
                1     30
                2     22
                3     27
                4     15
                ```

                Line 5 prints `Health: 15`. Now run it: the output matches the last row of your table.

                **Try this:** add `health += 10;` after line 3. Write the new rows before you run it, then check them.
                """),
            new WorkedExample(
                "Tracing a loop",
                """
                int torch = 40;
                int rooms = 0;
                while (torch > 0)
                {
                    torch -= 15;
                    rooms++;
                }
                Console.WriteLine($"Rooms lit: {rooms}. Torch left: {torch}");
                """,
                """
                Each room burns 15 minutes of torch. The trace table has a column for each variable, and one for the check that comes next:

                ```text
                torch  rooms  torch > 0?
                40     0      true
                25     1      true
                10     2      true
                -5     3      false: the loop ends
                ```

                It prints `Rooms lit: 3. Torch left: -5`. The torch ends below 0 because the last room took more than was left: the loop only checks between trips.

                **Try this:** start the torch at 45 and trace it again before you run it. Does it light more rooms, or end exactly on 0?
                """),
            new WorkedExample(
                "A trace finds the bug",
                """
                int gold = 0;
                for (int day = 1; day <= 3; day++)
                {
                    gold = 10;
                }
                Console.WriteLine($"Gold after 3 days: {gold}");
                """,
                """
                The hero earns 10 gold a day, so after 3 days there should be 30. The program prints `Gold after 3 days: 10`. Trace it:

                ```text
                day  gold
                -    0
                1    10
                2    10
                3    10
                ```

                The table shows gold never grows. Line 4 says "gold becomes 10", not "add 10 to gold". That's the bug: it should be `gold += 10;`.

                **Try this:** make the fix, trace it again, and run it to check that it prints 30.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int xp = 0;
                for (int wolf = 1; wolf <= 4; wolf++)
                {
                    xp += 15;
                }
                Console.WriteLine(xp);
                """,
                "Trace it. What does it print?",
                ["60", "45", "75", "15"],
                0,
                "wolf takes the values 1, 2, 3 and 4, so the block runs 4 times and xp goes 15, 30, 45, 60. When wolf becomes 5, the check is false."),
            new PredictQuestion(
                """
                int stamina = 10;
                int steps = 0;
                while (stamina >= 3)
                {
                    stamina -= 3;
                    steps++;
                }
                Console.WriteLine($"{steps} {stamina}");
                """,
                "Trace it. What does it print?",
                ["3 1", "4 -2", "3 4", "2 1"],
                0,
                "stamina goes 10, 7, 4, 1. At 1, the check 1 >= 3 is false, so the loop stops after 3 steps."),
            new PredictQuestion(
                """
                string left = "sword";
                string right = "shield";
                left = right;
                right = left;
                Console.WriteLine($"{left} {right}");
                """,
                "This was meant to swap the two. Trace it: what does it print?",
                ["shield shield", "shield sword", "sword shield", "sword sword"],
                0,
                "Line 3 puts shield in left, and sword is gone for good. Line 4 then copies left, which is now shield, into right. A swap needs a third variable to keep one value safe."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Trace the shopping trip",
                Prompt = """
                    Trace this program by hand, with a trace table for gold:

                    ```
                    int gold = 50;
                    gold -= 18;
                    gold += 7;
                    gold -= 25;
                    ```

                    Then write a program that prints the gold column of your table, one row per line, starting with the first value. Work the numbers out yourself: use only Console.WriteLine, with no `+=` or `-=`. It prints 4 lines, starting with:

                    ```text
                    gold: 50
                    ```
                    """,
                ExpectedOutput = "gold: 50\ngold: 32\ngold: 39\ngold: 14",
                MustContain = ["Console.WriteLine("],
                MustNotContain = ["+=", "-="],
                Hint = "Take each line on its own: 50 take away 18, then add 7 to that, then take away 25.",
                Solution = """
                    Console.WriteLine("gold: 50");
                    Console.WriteLine("gold: 32");
                    Console.WriteLine("gold: 39");
                    Console.WriteLine("gold: 14");
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Three practice blows",
                Prompt = """
                    The sergeant gives you 3 practice blows, 6 damage each, against a dummy stuffed with 30 straw. It should print:

                    ```text
                    Straw left: 12
                    ```

                    It prints `Straw left: 6`. Trace the loop with a column for blow and one for straw to find out why, then fix the loop.
                    """,
                StarterCode = """
                    int straw = 30;
                    for (int blow = 0; blow <= 3; blow++)
                    {
                        straw -= 6;
                    }
                    Console.WriteLine($"Straw left: {straw}");
                    """,
                ExpectedOutput = "Straw left: 12",
                MustContain = ["for ("],
                MustNotContain = ["12"],
                Hint = "Write down each value blow takes, from the first to the last. How many times does the block run?",
                Solution = """
                    int straw = 30;
                    for (int blow = 1; blow <= 3; blow++)
                    {
                        straw -= 6;
                    }
                    Console.WriteLine($"Straw left: {straw}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Trace a loop",
                Prompt = """
                    Trace this program by hand. Give wolves, arrows and the condition a column each, and keep going until the check is false:

                    ```
                    int wolves = 5;
                    int arrows = 12;
                    while (wolves > 0 && arrows >= 3)
                    {
                        arrows -= 3;
                        wolves--;
                    }
                    Console.WriteLine($"Wolves: {wolves}, arrows: {arrows}");
                    ```

                    Then write a program that prints exactly what it prints, with a single Console.WriteLine and no loop. It's one line, in this shape:

                    ```text
                    Wolves: ?, arrows: ?
                    ```
                    """,
                ExpectedOutput = "Wolves: 1, arrows: 0",
                MustContain = ["Console.WriteLine("],
                MustNotContain = ["while (", "for ("],
                Hint = "Each trip uses 3 arrows and drives off one wolf. Which runs out first: wolves, or arrows?",
                Solution = """
                    Console.WriteLine("Wolves: 1, arrows: 0");
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Gold that won't add up",
                Prompt = """
                    You open 4 chests with 15 gold in each, and you started with 20. It should print:

                    ```text
                    Gold: 80
                    ```

                    It prints `Gold: 15`. Trace gold through the loop, find the line that does the wrong thing, and fix it.
                    """,
                StarterCode = """
                    int gold = 20;
                    for (int chest = 1; chest <= 4; chest++)
                    {
                        gold = 15;
                    }
                    Console.WriteLine($"Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 80",
                MustContain = ["for ("],
                MustNotContain = ["80"],
                Hint = "In your trace, what does gold become on each trip? Is that adding to it, or replacing it?",
                Solution = """
                    int gold = 20;
                    for (int chest = 1; chest <= 4; chest++)
                    {
                        gold += 15;
                    }
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A swap that works",
                Prompt = """
                    The third prediction showed a swap that doesn't swap. Write one that does. Put `sword` in a variable called left and `shield` in one called right, and print them. Then swap them, using a third variable called spare, and print them again:

                    ```text
                    Left: sword, right: shield
                    Left: shield, right: sword
                    ```

                    Trace your swap with a column for each of the three variables before you run it.
                    """,
                ExpectedOutput = "Left: sword, right: shield\nLeft: shield, right: sword",
                MustContain = ["spare"],
                MustNotContain = ["Left: shield"],
                Hint = "Keep left's value safe in spare first. Then left can take right's value, and right can take what's in spare.",
                Solution = """
                    string left = "sword";
                    string right = "shield";
                    Console.WriteLine($"Left: {left}, right: {right}");
                    string spare = left;
                    left = right;
                    right = spare;
                    Console.WriteLine($"Left: {left}, right: {right}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a candle that traces itself",
                Prompt = """
                    Without looking back, write a program with a while loop for a candle that starts at 48 and burns 12 each hour, for as long as it's above 0. Inside the loop, count the hour and print a row of the trace each time round. After the loop, say how long it lasted:

                    ```text
                    Hour 1: candle 36
                    Hour 2: candle 24
                    Hour 3: candle 12
                    Hour 4: candle 0
                    The candle is out after 4 hours.
                    ```

                    A program that prints its own trace like this is a handy way to check a trace you've done by hand.
                    """,
                ExpectedOutput = "Hour 1: candle 36\nHour 2: candle 24\nHour 3: candle 12\nHour 4: candle 0\nThe candle is out after 4 hours.",
                MustContain = ["while ("],
                MustNotContain = ["36"],
                Hint = "Two variables: the candle and an hour counter. Each trip counts the hour, burns 12, then prints the row.",
                Solution = """
                    int candle = 48;
                    int hour = 0;
                    while (candle > 0)
                    {
                        hour++;
                        candle -= 12;
                        Console.WriteLine($"Hour {hour}: candle {candle}");
                    }
                    Console.WriteLine($"The candle is out after {hour} hours.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Where did the .75 go?",
                Prompt = """
                    This program reads your hits until you type an empty line, then prints the average. With hits of 9, 12, 10 and 8 typed in, the total is 39, and 39 divided by 4 is 9.75. It should print:

                    ```text
                    Type each hit, then an empty line.
                    Average hit: 9.75
                    ```

                    It prints `Average hit: 9`. Trace total, hits and average to find where the .75 goes, and fix it.
                    """,
                StarterCode = """
                    int total = 0;
                    int hits = 0;
                    Console.WriteLine("Type each hit, then an empty line.");
                    while (true)
                    {
                        string text = Console.ReadLine() ?? "";
                        if (text == "")
                        {
                            break;
                        }
                        total += int.Parse(text);
                        hits++;
                    }
                    double average = total / hits;
                    Console.WriteLine($"Average hit: {average}");
                    """,
                Input = ["9", "12", "10", "8"],
                ExpectedOutput = "Type each hit, then an empty line.\nAverage hit: 9.75",
                MustNotContain = ["9.75"],
                Hint = "Dividing one int by another drops everything after the point, even when the answer goes into a double. Which variable could be a double instead?",
                Solution = """
                    double total = 0;
                    int hits = 0;
                    Console.WriteLine("Type each hit, then an empty line.");
                    while (true)
                    {
                        string text = Console.ReadLine() ?? "";
                        if (text == "")
                        {
                            break;
                        }
                        total += int.Parse(text);
                        hits++;
                    }
                    double average = total / hits;
                    Console.WriteLine($"Average hit: {average}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Trace the training days",
                Prompt = """
                    Trace this program by hand, one day at a time, with columns for day, skill and stamina:

                    ```
                    int skill = 0;
                    int stamina = 10;
                    for (int day = 1; day <= 5; day++)
                    {
                        if (stamina >= 4)
                        {
                            skill += 2;
                            stamina -= 4;
                        }
                        else
                        {
                            stamina += 3;
                        }
                    }
                    Console.WriteLine($"Skill: {skill}, stamina: {stamina}");
                    ```

                    Then write a program that prints what it prints, with one Console.WriteLine and no loop, in this shape:

                    ```text
                    Skill: ?, stamina: ?
                    ```
                    """,
                ExpectedOutput = "Skill: 6, stamina: 4",
                MustContain = ["Console.WriteLine("],
                MustNotContain = ["for (", "while ("],
                Hint = "On day 1, stamina is 10, so the hero trains: skill 2, stamina 6. Each day, check the if again with the new stamina.",
                Solution = """
                    Console.WriteLine("Skill: 6, stamina: 4");
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e9",
                Tier = ExerciseTier.Stretch,
                Title = "The best hit",
                Prompt = """
                    Over 4 rounds you type how hard each hit was, and the program keeps the best. With 7, 15, 9 and 12 typed in, it should print:

                    ```text
                    Round 1: how hard?
                    Round 2: how hard?
                    Round 3: how hard?
                    Round 4: how hard?
                    Best hit: 15
                    ```

                    It prints `Best hit: 4`. Trace round, hit and best, and fix the line that's wrong.
                    """,
                StarterCode = """
                    int best = 0;
                    for (int round = 1; round <= 4; round++)
                    {
                        Console.WriteLine($"Round {round}: how hard?");
                        int hit = int.Parse(Console.ReadLine() ?? "");
                        if (hit > best)
                        {
                            best = round;
                        }
                    }
                    Console.WriteLine($"Best hit: {best}");
                    """,
                Input = ["7", "15", "9", "12"],
                ExpectedOutput = "Round 1: how hard?\nRound 2: how hard?\nRound 3: how hard?\nRound 4: how hard?\nBest hit: 15",
                MustNotContain = ["15"],
                Hint = "Look at what goes into best when a hit beats it. Is it the hit?",
                Solution = """
                    int best = 0;
                    for (int round = 1; round <= 4; round++)
                    {
                        Console.WriteLine($"Round {round}: how hard?");
                        int hit = int.Parse(Console.ReadLine() ?? "");
                        if (hit > best)
                        {
                            best = hit;
                        }
                    }
                    Console.WriteLine($"Best hit: {best}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.1.e10",
                Tier = ExerciseTier.Challenge,
                Title = "The level-up bug",
                Prompt = """
                    A hero gains 50 xp from each of 5 quests, starting at level 1 with 0 xp, and needing 100 xp for the next level. The rules:

                    - When xp reaches the amount needed, the hero goes up a level, and that amount is taken off xp. Exactly enough counts.
                    - Then the next level needs 50 more than this one did.

                    It should print:

                    ```text
                    Level 3, xp 0/200
                    ```

                    It prints `Level 2, xp 100/150`. There are two bugs. Trace it with columns for quest, xp, level and needed, compare each row with the rules, and fix both.
                    """,
                StarterCode = """
                    int xp = 0;
                    int level = 1;
                    int needed = 100;
                    for (int quest = 1; quest <= 5; quest++)
                    {
                        xp += 50;
                        if (xp > needed)
                        {
                            level++;
                            needed += 50;
                            xp -= needed;
                        }
                    }
                    Console.WriteLine($"Level {level}, xp {xp}/{needed}");
                    """,
                ExpectedOutput = "Level 3, xp 0/200",
                MustNotContain = ["Level 3"],
                Hint = "Trace quest 2: xp is 100 and needed is 100. Do the rules say level up? Then, when the hero does level up, which amount should come off xp: this level's, or the next one's?",
                Solution = """
                    int xp = 0;
                    int level = 1;
                    int needed = 100;
                    for (int quest = 1; quest <= 5; quest++)
                    {
                        xp += 50;
                        if (xp >= needed)
                        {
                            level++;
                            xp -= needed;
                            needed += 50;
                        }
                    }
                    Console.WriteLine($"Level {level}, xp {xp}/{needed}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.1.d1",
                Prompt = """
                    Each night the camp burns 4 logs. After 3 nights it should print:

                    ```text
                    Firewood used: 12
                    ```

                    It prints `Firewood used: 4`. Trace total through the loop to find the bug, and fix it.
                    """,
                BrokenCode = """
                    int total = 0;
                    for (int night = 1; night <= 3; night++)
                    {
                        total = 0;
                        total += 4;
                    }
                    Console.WriteLine($"Firewood used: {total}");
                    """,
                ExpectedOutput = "Firewood used: 12",
                Hint = "Write down total at the start and the end of each night. What happens to it at the start of every night?",
                Solution = """
                    int total = 0;
                    for (int night = 1; night <= 3; night++)
                    {
                        total += 4;
                    }
                    Console.WriteLine($"Firewood used: {total}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.6.1.d2",
                Prompt = """
                    A trap fires 3 darts, and each one takes 4 health. Starting at 30, it should print:

                    ```text
                    Health: 18
                    ```

                    It prints `Health: -4`. Trace it, reading line 4 exactly as it's written, character by character, and fix it.
                    """,
                BrokenCode = """
                    int health = 30;
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health =- 4;
                    }
                    Console.WriteLine($"Health: {health}");
                    """,
                ExpectedOutput = "Health: 18",
                Hint = "=- isn't one operator. It's = followed by -4. What does health become each time?",
                Solution = """
                    int health = 30;
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health -= 4;
                    }
                    Console.WriteLine($"Health: {health}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a bug?",
                null,
                ["A mistake in a program that makes it do the wrong thing", "An error the compiler reports, such as CS1002", "A warning shown in yellow", "A program that runs too slowly"],
                0,
                "A bug makes a program do the wrong thing. The code often follows every rule, so the compiler can't spot it."),
            new QuizQuestion(
                "What does it mean to trace code?",
                null,
                ["To follow it by hand, step by step, writing down what each variable holds", "To copy it out neatly", "To run it and read the output", "To delete lines until the problem goes away"],
                0,
                "Tracing means playing the computer: following the code a step at a time and keeping track of every value."),
            new QuizQuestion(
                "This loop should print 5 numbers. How many does it print?",
                "for (int i = 1; i < 5; i++) { Console.WriteLine(i); }",
                ["4", "5", "6", "1"],
                0,
                "i takes the values 1, 2, 3 and 4. When i is 5, 5 < 5 is false, so the block runs 4 times. i <= 5 would run it 5 times."),
            new QuizQuestion(
                "Why can't the compiler find a bug like gold = 10; where gold += 10; was meant?",
                null,
                ["Both lines follow C#'s rules, and the compiler can't know which one you meant", "The compiler only checks the first line", "It can: it reports CS0103", "Bugs only happen while a program waits for input"],
                0,
                "The compiler checks that code follows the rules. It can't read your mind, so a line that's allowed but wrong is up to you to find."),
            new QuizQuestion(
                "When you trace a loop, when have you finished?",
                null,
                ["When you've written down the check that's false, and the loop has ended", "After the first trip round the loop", "When the numbers start to look right", "After three rows"],
                0,
                "The last check, the false one, is what ends the loop. Writing it down is how you see how many trips there really were."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.1.c1", "What is a bug?", "A mistake that makes a program do the wrong thing. The code often follows every rule, so the compiler can't catch it."),
            new RecapCard("1.6.1.c2", "What does it mean to trace code?", "To follow it step by step by hand, writing down what each variable holds as you go."),
            new RecapCard("1.6.1.c3", "What is a trace table?", "A table with a column for each variable. Each time one changes, you write its new value on a new row."),
            new RecapCard("1.6.1.c4", "Tracing a loop: which check do people forget?", "The last one, which is false and ends the loop. Write it down to be sure how many trips there were."),
        ],
    };

    private static LessonContent BreakpointsPausingYourProgram() => new()
    {
        LessonId = "1.6.2",
        Concept = """
            Tracing by hand works, but it's slow, and it's easy to slip in your own table. **Debugging** means finding and fixing bugs, and programmers do much of it with a **debugger**: a tool that runs your program a little at a time, so you can see what it's doing. Sharpen has one built in.

            You tell the debugger where to pause with a **breakpoint**: a marker on a line that pauses the program just before that line runs. While it's paused, you can see every variable and the value it holds at that moment.

            Why you'd want one: your hero finishes a fight with the wrong health. Instead of guessing, pause the program just before the line that takes the damage, and look at the real numbers.

            It's like a pause you set in advance on a film: "stop just before the wolf bites". When it stops, everything is frozen as it is, ready for you to look at.

            **A program to try:**

            ```
            int gold = 20;
            int price = 12;
            gold -= price;
            Console.WriteLine($"Gold left: {gold}");
            ```

            **Your first breakpoint:**

            1. Breakpoints work in Sharpen's editor, not in a lesson's exercise boxes. On the Home screen, tap Scratchpad, and type the program in, or copy it there in place of what's there.
            2. Tap the line number 3, at the left of `gold -= price;`. A red dot appears by the number: that's the breakpoint. Tap the number again to remove it.
            3. Tap Run. A program with a breakpoint runs under the debugger.
            4. The program pauses before line 3 runs. The debugger appears at the top of the Run screen: it says `Stopped at Program.cs, line 3`, shows the line that's about to run, and lists the variables. gold is 20 and price is 12. gold is still 20, because line 3 hasn't run yet.
            5. Tap Continue. The program runs on to the next breakpoint, or to the end if there isn't one. Here it prints `Gold left: 8`.

            **Reading the list.** Text is shown in quotes, such as `"Ayla"`, so you can see exactly where it starts and ends. Numbers, and true or false, are shown as they are. At the top there's always `args`, holding `[]`: every program has it, and in Sharpen it's always empty, so you can ignore it.

            **The rules:**

            1. It pauses before the line runs, so you see the values that line is about to use.
            2. Only a line where a statement starts can pause. A blank line, a comment, or a line holding only a brace or `else` never does.
            3. A breakpoint inside a loop's block pauses every time round. One on the loop's first line, the one with `while` or `for`, pauses once, just before the loop starts.
            4. A variable joins the list once it has a value. One declared further down isn't there yet, and one declared inside a block goes once that block has finished.
            5. If the program never pauses at your breakpoint, that line never ran. That's a clue too.
            6. Breakpoints stay until you remove them or close Sharpen. To remove them all, tap the file's name at the top of the editor and choose Clear all breakpoints.

            **Where to put one.** Just before the line where things seem to go wrong. If you can't tell where that is, put one halfway down. If the values there are already wrong, the bug is above it; if they're right, it's below. Move the breakpoint and run again, and each time the search is half as long.

            **When a program crashes.** Put a breakpoint on the line you think crashes: for a DivideByZeroException, the line that divides. The program pauses just before the crash, so you can see the value that's about to cause it, such as the 0 it's about to divide by. If it crashes without pausing, the crash came from a line before your breakpoint. A program with a compile error never runs at all, so it can't reach a breakpoint: fix the errors first.

            On Windows, click a line number or press F9 for a breakpoint, and the debugger opens in the Debug panel under your code.
            """,
        UnderTheHood = """
            How does Sharpen pause a program? When your code has a breakpoint, Run makes a copy of it with a tiny check in front of every statement, each on the same line as its statement, so the line numbers stay the same. Each check asks one question: should the program pause here? Usually the answer is no, and the program carries straight on. At a breakpoint, the check hands over every variable that has a value, and the program waits until you tap a button. Your own code is never changed.

            That explains the rules. Only lines with a statement can pause, because the checks go in front of statements: a line holding only a brace or a comment has nowhere to put one. A loop's first line pauses once because it holds the loop statement itself, which starts once, while the statements in its block run every time round.

            "Has a value" is a rule you've met before. It's the one behind **CS0165**, Use of unassigned local variable: the compiler works out which variables have been given a value at each point in your code, and the debugger uses the same work to choose which ones to show.

            The checks cost a little time even when nothing pauses, and Sharpen only adds them when your code has a breakpoint. Debuggers on a computer, such as the one in Visual Studio, don't add checks: they ask the system running the program to pause it at the right spot. To you, it looks the same.
            """,
        Examples =
        [
            new WorkedExample(
                "Your first breakpoint",
                """
                int gold = 20;
                int price = 12;
                gold -= price;
                Console.WriteLine($"Gold left: {gold}");
                """,
                """
                Type this into the Scratchpad, or copy it there. Tap the number 3 for a breakpoint, and tap Run.

                The program pauses before line 3, and the debugger shows gold is 20 and price is 12. Line 3 is about to take the price off, but it hasn't yet. Tap Continue: the program finishes and prints `Gold left: 8`.

                **Try this:** remove the breakpoint from line 3, put one on line 4 instead, and run it again. Now gold is 8 in the list, because line 3 has run.
                """),
            new WorkedExample(
                "A breakpoint in a loop",
                """
                int health = 40;
                for (int round = 1; round <= 3; round++)
                {
                    health -= 9;
                }
                Console.WriteLine($"Health: {health}");
                """,
                """
                Put a breakpoint on line 4 and run it in the Scratchpad. Line 4 is inside the loop's block, so it pauses every time round:

                - First pause: round is 1, and health is 40.
                - Continue: round is 2, and health is 31.
                - Continue: round is 3, and health is 22.
                - Continue: there's no fourth trip, so the program finishes and prints `Health: 13`.

                Each pause is one row of a trace table, filled in for you.

                **Try this:** move the breakpoint to line 2, the for line. It pauses once, before the loop starts, and round isn't in the list yet.
                """),
            new WorkedExample(
                "A breakpoint that never pauses",
                """
                int gold = 35;
                int price = 40;
                if (gold >= price)
                {
                    gold -= price;
                    Console.WriteLine("You buy the lantern.");
                }
                Console.WriteLine($"Gold: {gold}");
                """,
                """
                Put a breakpoint on line 5 and run it. The program doesn't pause at all: it just prints `Gold: 35`. A breakpoint that never pauses means its line never ran, so the if's condition must have been false.

                Move the breakpoint to line 3 and run it again. Now it pauses, and the list shows why: gold is 35 and price is 40, and 35 >= 40 is false.

                **Try this:** change gold to 50 and run it with the breakpoint back on line 5. This time it pauses there.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int arrows = 10;
                arrows -= 3;
                arrows -= 3;
                Console.WriteLine(arrows);
                """,
                "A breakpoint is on line 3. When the program pauses there, what does the list show for arrows?",
                ["7", "4", "10", "1"],
                0,
                "Line 2 has run, so arrows is 7. Line 3 hasn't run yet: the program pauses just before it."),
            new PredictQuestion(
                """
                int coins = 0;
                for (int chest = 1; chest <= 4; chest++)
                {
                    coins += 5;
                }
                Console.WriteLine(coins);
                """,
                "A breakpoint is on line 4. How many times does the program pause there?",
                ["4", "1", "5", "0"],
                0,
                "Line 4 is inside the loop's block, which runs 4 times, so it pauses 4 times."),
            new PredictQuestion(
                """
                int coins = 0;
                for (int chest = 1; chest <= 4; chest++)
                {
                    coins += 5;
                }
                Console.WriteLine(coins);
                """,
                "The breakpoint moves to line 2, the for line. How many times does it pause now?",
                ["1", "4", "5", "0"],
                0,
                "The for line holds the loop itself, which starts once. It's the lines in the block that run every time round."),
            new PredictQuestion(
                """
                int total = 0;
                for (int day = 1; day <= 2; day++)
                {
                    int earned = day * 10;
                    total += earned;
                }
                Console.WriteLine(total);
                """,
                "The program pauses at a breakpoint on line 7. Apart from args, which variables are in the list?",
                ["Only total", "total, day and earned", "total and earned", "None, because the loop has finished"],
                0,
                "day belongs to the for loop, and earned to its block. Once the loop has finished, neither exists, so only total is left, holding 30."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Read the first pause",
                Prompt = """
                    Copy this program into the Scratchpad, put a breakpoint on line 5, and run it:

                    ```
                    string hero = "Bram";
                    int health = 32;
                    int potions = 3;
                    health += 10;
                    potions--;
                    Console.WriteLine($"{hero}: {health} health, {potions} potions");
                    ```

                    Then write a program that prints what the list shows when it pauses, one variable per line. Leave out args, and leave out the quotes around text. It prints 3 lines, starting with:

                    ```text
                    hero = Bram
                    ```
                    """,
                ExpectedOutput = "hero = Bram\nhealth = 42\npotions = 3",
                MustContain = ["Console.WriteLine("],
                MustNotContain = ["+=", "--"],
                Hint = "It pauses just before line 5 runs. Which lines have run by then?",
                Solution = """
                    Console.WriteLine("hero = Bram");
                    Console.WriteLine("health = 42");
                    Console.WriteLine("potions = 3");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Divided by zero rounds",
                Prompt = """
                    This program crashes with `DivideByZeroException: Attempted to divide by zero.` It should print:

                    ```text
                    4 rounds, average damage 8
                    ```

                    Copy it into the Scratchpad, put a breakpoint on line 9, the line that crashes, and look at the values it's about to use. Then fix the bug.
                    """,
                StarterCode = """
                    int dummy = 30;
                    int totalDamage = 0;
                    int rounds = 0;
                    while (dummy > 0)
                    {
                        dummy -= 8;
                        totalDamage += 8;
                    }
                    Console.WriteLine($"{rounds} rounds, average damage {totalDamage / rounds}");
                    """,
                ExpectedOutput = "4 rounds, average damage 8",
                Hint = "At the pause, rounds is 0. Which line was meant to count the rounds?",
                Solution = """
                    int dummy = 30;
                    int totalDamage = 0;
                    int rounds = 0;
                    while (dummy > 0)
                    {
                        rounds++;
                        dummy -= 8;
                        totalDamage += 8;
                    }
                    Console.WriteLine($"{rounds} rounds, average damage {totalDamage / rounds}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Every time round",
                Prompt = """
                    Copy this into the Scratchpad, put a breakpoint on line 6, and run it. Each time it pauses, note torch, then tap Continue, until the program ends:

                    ```
                    int torch = 60;
                    int room = 0;
                    while (torch > 0)
                    {
                        room++;
                        torch -= 15;
                    }
                    Console.WriteLine($"The torch lasts {room} rooms.");
                    ```

                    Write a program that prints the value of torch at each pause, one per line. The first line is:

                    ```text
                    60
                    ```
                    """,
                ExpectedOutput = "60\n45\n30\n15",
                MustContain = ["Console.WriteLine("],
                MustNotContain = ["-="],
                Hint = "Line 6 is inside the loop's block, so it pauses on every trip. Each pause comes before that trip's 15 is taken off.",
                Solution = """
                    Console.WriteLine(60);
                    Console.WriteLine(45);
                    Console.WriteLine(30);
                    Console.WriteLine(15);
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Exactly enough gold",
                Prompt = """
                    You have exactly enough gold for the lantern, so you should buy it. It should print:

                    ```text
                    You buy the lantern.
                    Gold: 0
                    ```

                    It prints `Not enough gold.` instead. Put a breakpoint on line 5: does it ever pause? Then put one on line 3 and look at gold and price. Fix the condition.
                    """,
                StarterCode = """
                    int gold = 40;
                    int price = 40;
                    if (gold > price)
                    {
                        gold -= price;
                        Console.WriteLine("You buy the lantern.");
                    }
                    else
                    {
                        Console.WriteLine("Not enough gold.");
                    }
                    Console.WriteLine($"Gold: {gold}");
                    """,
                ExpectedOutput = "You buy the lantern.\nGold: 0",
                MustContain = ["if ("],
                MustNotContain = ["Gold: 0"],
                Hint = "With gold 40 and price 40, is 40 > 40 true? Which comparison means \"at least\"?",
                Solution = """
                    int gold = 40;
                    int price = 40;
                    if (gold >= price)
                    {
                        gold -= price;
                        Console.WriteLine("You buy the lantern.");
                    }
                    else
                    {
                        Console.WriteLine("Not enough gold.");
                    }
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A crash report",
                Prompt = """
                    This program crashes. Copy it into the Scratchpad, put a breakpoint on the line that divides, and run it:

                    ```
                    int arrows = 9;
                    int archers = 3;
                    for (int volley = 1; volley <= 3; volley++)
                    {
                        archers--;
                    }
                    int each = arrows / archers;
                    Console.WriteLine($"Each archer gets {each} arrows.");
                    ```

                    Write a program that prints a crash report from what you see at the pause: the line number, then each variable in the list apart from args, with its value, in this shape:

                    ```text
                    Line: 7
                    arrows = 9
                    archers = ?
                    ```
                    """,
                ExpectedOutput = "Line: 7\narrows = 9\narchers = 0",
                MustContain = ["Console.WriteLine("],
                MustNotContain = ["--"],
                Hint = "The loop has finished by line 7, so volley isn't in the list, and each doesn't have a value yet. How many archers are left after 3 trips?",
                Solution = """
                    Console.WriteLine("Line: 7");
                    Console.WriteLine("arrows = 9");
                    Console.WriteLine("archers = 0");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a journey to check",
                Prompt = """
                    Without looking back, write a program with a for loop for a 4-day journey. Each day adds 12 miles and prints the day and the miles so far. After the loop, print the total:

                    ```text
                    Day 1: 12 miles
                    Day 2: 24 miles
                    Day 3: 36 miles
                    Day 4: 48 miles
                    Journey's end: 48 miles.
                    ```

                    Then try it in the Scratchpad, with a breakpoint on the line that adds the miles, and use Continue to watch each day go by.
                    """,
                ExpectedOutput = "Day 1: 12 miles\nDay 2: 24 miles\nDay 3: 36 miles\nDay 4: 48 miles\nJourney's end: 48 miles.",
                MustContain = ["for ("],
                MustNotContain = ["48"],
                Hint = "miles starts at 0, before the loop. Inside the loop: add 12, then print.",
                Solution = """
                    int miles = 0;
                    for (int day = 1; day <= 4; day++)
                    {
                        miles += 12;
                        Console.WriteLine($"Day {day}: {miles} miles");
                    }
                    Console.WriteLine($"Journey's end: {miles} miles.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Halfway down",
                Prompt = """
                    You buy a sword for 45 gold and a shield for 30, with 10 off for buying both, and a 5 gold fee on top. Starting with 100 gold, it should print:

                    ```text
                    Total: 70
                    Gold left: 30
                    ```

                    It prints `Total: 5` and `Gold left: 95`. Search for the bug by halves: put a breakpoint on line 8, and check total against the prices. Is it right so far? Then move the breakpoint further down, run again, and keep going until you find the line that goes wrong. Fix it.
                    """,
                StarterCode = """
                    int gold = 100;
                    int swordPrice = 45;
                    int shieldPrice = 30;
                    int discount = 10;

                    int total = swordPrice + shieldPrice;
                    total -= discount;
                    int fee = 5;
                    total = fee;
                    gold -= total;

                    Console.WriteLine($"Total: {total}");
                    Console.WriteLine($"Gold left: {gold}");
                    """,
                ExpectedOutput = "Total: 70\nGold left: 30",
                MustNotContain = ["70"],
                Hint = "At line 8, total should be 75 take away 10. At line 10, the fee should have been added. Which line between them changes total, and how?",
                Solution = """
                    int gold = 100;
                    int swordPrice = 45;
                    int shieldPrice = 30;
                    int discount = 10;

                    int total = swordPrice + shieldPrice;
                    total -= discount;
                    int fee = 5;
                    total += fee;
                    gold -= total;

                    Console.WriteLine($"Total: {total}");
                    Console.WriteLine($"Gold left: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e8",
                Tier = ExerciseTier.Stretch,
                Title = "What's in the list?",
                Prompt = """
                    Copy this into the Scratchpad, put breakpoints on lines 5 and 7, and run it. At each pause, note every variable in the list apart from args, in order, with its value. Tap Continue until the program ends:

                    ```
                    int gold = 0;
                    for (int day = 1; day <= 3; day++)
                    {
                        int found = day * 4;
                        gold += found;
                    }
                    Console.WriteLine($"Gold: {gold}");
                    ```

                    Write a program that prints one line per pause, in this shape:

                    ```text
                    gold 0, day 1, found 4
                    ```
                    """,
                ExpectedOutput = "gold 0, day 1, found 4\ngold 4, day 2, found 8\ngold 12, day 3, found 12\ngold 24",
                MustContain = ["Console.WriteLine("],
                MustNotContain = ["for (", "+="],
                Hint = "Line 5 is in the loop, so it pauses 3 times, each time before found is added. By line 7 the loop has finished: which variables still exist?",
                Solution = """
                    Console.WriteLine("gold 0, day 1, found 4");
                    Console.WriteLine("gold 4, day 2, found 8");
                    Console.WriteLine("gold 12, day 3, found 12");
                    Console.WriteLine("gold 24");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e9",
                Tier = ExerciseTier.Stretch,
                Title = "The guild discount",
                Prompt = """
                    Guild members get 10 gold off a cloak. With `YES` typed in, it should print:

                    ```text
                    Are you a guild member? (yes or no)
                    The cloak costs 40 gold.
                    ```

                    It prints `The cloak costs 50 gold.` Put a breakpoint on line 6, inside the if. Does it pause? Then put one on line 4 and look at answer. Fix the condition.
                    """,
                StarterCode = """
                    Console.WriteLine("Are you a guild member? (yes or no)");
                    string answer = Console.ReadLine() ?? "";
                    int price = 50;
                    if (answer.ToLower() == "Yes")
                    {
                        price -= 10;
                    }
                    Console.WriteLine($"The cloak costs {price} gold.");
                    """,
                Input = ["YES"],
                ExpectedOutput = "Are you a guild member? (yes or no)\nThe cloak costs 40 gold.",
                MustContain = ["ToLower()"],
                Hint = "answer.ToLower() turns YES into yes. Can that ever be equal to \"Yes\", with a capital Y?",
                Solution = """
                    Console.WriteLine("Are you a guild member? (yes or no)");
                    string answer = Console.ReadLine() ?? "";
                    int price = 50;
                    if (answer.ToLower() == "yes")
                    {
                        price -= 10;
                    }
                    Console.WriteLine($"The cloak costs {price} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.2.e10",
                Tier = ExerciseTier.Challenge,
                Title = "Sharing the loot",
                Prompt = """
                    The heroes share 130 gold equally, and what can't be shared out goes to the guild. The program should refuse 0 heroes and ask again. With `0` and then `7` typed in, it should print:

                    ```text
                    How many heroes share the loot?
                    At least one hero, please.
                    Each hero gets 18 gold. 4 gold goes to the guild.
                    ```

                    It crashes instead, and there are two bugs. First the crash: put a breakpoint on the line that divides, and look at heroes. Then check what goes to the guild: 7 heroes at 18 gold each is 126, so 4 is left.
                    """,
                StarterCode = """
                    int loot = 130;
                    Console.WriteLine("How many heroes share the loot?");
                    int heroes = int.Parse(Console.ReadLine() ?? "");
                    while (heroes < 0)
                    {
                        Console.WriteLine("At least one hero, please.");
                        heroes = int.Parse(Console.ReadLine() ?? "");
                    }
                    int share = loot / heroes;
                    int left = loot - share;
                    Console.WriteLine($"Each hero gets {share} gold. {left} gold goes to the guild.");
                    """,
                Input = ["0", "7"],
                ExpectedOutput = "How many heroes share the loot?\nAt least one hero, please.\nEach hero gets 18 gold. 4 gold goes to the guild.",
                MustNotContain = ["126"],
                Hint = "heroes < 0 lets 0 through, so 130 is divided by 0. And left takes off a single share: how many shares were handed out?",
                Solution = """
                    int loot = 130;
                    Console.WriteLine("How many heroes share the loot?");
                    int heroes = int.Parse(Console.ReadLine() ?? "");
                    while (heroes < 1)
                    {
                        Console.WriteLine("At least one hero, please.");
                        heroes = int.Parse(Console.ReadLine() ?? "");
                    }
                    int share = loot / heroes;
                    int left = loot - share * heroes;
                    Console.WriteLine($"Each hero gets {share} gold. {left} gold goes to the guild.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.2.d1",
                Prompt = """
                    The inn heals 15, but never above your maximum of 30. Starting at 22, it should print:

                    ```text
                    Rested. Health: 30
                    ```

                    It prints `Rested. Health: 37`. Put a breakpoint on line 6, inside the if: does it ever pause? Look at the condition on line 4, and fix it.
                    """,
                BrokenCode = """
                    int health = 22;
                    int maxHealth = 30;
                    health += 15;
                    if (maxHealth > health)
                    {
                        health = maxHealth;
                    }
                    Console.WriteLine($"Rested. Health: {health}");
                    """,
                ExpectedOutput = "Rested. Health: 30",
                Hint = "health is 37 by line 4. Read the condition with the numbers in it: is 30 > 37?",
                Solution = """
                    int health = 22;
                    int maxHealth = 30;
                    health += 15;
                    if (health > maxHealth)
                    {
                        health = maxHealth;
                    }
                    Console.WriteLine($"Rested. Health: {health}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a breakpoint?",
                null,
                ["A marker on a line that pauses the program just before that line runs", "A line where the program crashes", "A line the compiler skips", "A button that ends the program"],
                0,
                "You put a breakpoint on a line, and the debugger pauses the program just before that line runs, so you can look at every value."),
            new QuizQuestion(
                "A breakpoint is on health -= 9;. When the program pauses there, has the 9 been taken off health?",
                null,
                ["No: it pauses before the line runs", "Yes: it pauses after the line runs", "Only at the first pause", "It depends on the value"],
                0,
                "A breakpoint pauses just before its line runs, so you see the values the line is about to use."),
            new QuizQuestion(
                "Where can you set breakpoints in Sharpen?",
                null,
                ["In the editor, such as in the Scratchpad, by tapping a line number", "In a lesson's exercise boxes", "In the console, under the output", "Only on Windows"],
                0,
                "Breakpoints work in Sharpen's editor. To debug an exercise, copy its code into the Scratchpad."),
            new QuizQuestion(
                "You put a breakpoint inside an if block, run the program, and it finishes without pausing. What does that tell you?",
                null,
                ["That line never ran, so the if's condition was false", "The breakpoint is broken", "The program has a compile error", "The line ran too fast to see"],
                0,
                "A breakpoint pauses whenever its line is about to run. If it never pauses, the line never ran."),
            new QuizQuestion(
                "Which of these lines can a breakpoint pause on?",
                null,
                ["gold += 5;", "}", "// Pay the innkeeper", "A blank line"],
                0,
                "Only a line where a statement starts can pause. Braces, comments and blank lines hold nothing that runs."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.2.c1", "What is debugging?", "Finding and fixing bugs."),
            new RecapCard("1.6.2.c2", "What is a debugger?", "A tool that runs your program a little at a time, so you can see what it's doing, such as the values in its variables."),
            new RecapCard("1.6.2.c3", "When does a breakpoint pause the program?", "Just before its line runs, so you see the values that line is about to use."),
            new RecapCard("1.6.2.c4", "How do you set a breakpoint on a phone?", "In Sharpen's editor, such as the Scratchpad, tap the line's number. A red dot appears; tap the number again to remove it."),
            new RecapCard("1.6.2.c5", "Your breakpoint never pauses. What does that mean?", "Its line never ran. If it's inside an if, the condition was false."),
        ],
    };

    private static LessonContent SteppingThroughLineByLine() => new()
    {
        LessonId = "1.6.3",
        Concept = """
            A breakpoint gets you to the right place. From there you can **step**: run just the next line of the paused program, then pause again. Step after step, you watch the program do its work, one line at a time.

            Why you'd want to: a fight goes wrong somewhere in a block of ten lines. Stepping shows you which way each decision goes, and the order the lines really run in.

            It's like reading a comic one panel at a time instead of flicking through: you see every move, in order.

            **The buttons.** When the program is paused, the debugger has four:

            - Step over runs the line it's paused on, then pauses at the next line that runs. It's the one you'll use most.
            - Continue runs on to the next breakpoint, or to the end.
            - Step into and Step out are for methods of your own, which unit 1.7 shows you how to write. Until then, Step into does the same as Step over.

            On Windows, the keys are F10 for Step over, F11 for Step into and F5 for Continue.

            **Try it:**

            ```
            int gold = 30;
            int price = 45;
            if (gold >= price)
            {
                gold -= price;
                Console.WriteLine("You buy the bow.");
            }
            else
            {
                Console.WriteLine("Not enough gold.");
            }
            Console.WriteLine($"Gold: {gold}");
            ```

            In the Scratchpad, put a breakpoint on line 1 and tap Run. Then tap Step over again and again, and watch the line number after `Stopped at Program.cs`. It pauses on lines 1, 2, 3, 10 and 12. At line 3 the if is about to make its decision. One more tap and you see the answer: it jumps over lines 5 and 6 and lands on line 10, inside else. You watched the decision happen.

            **How stepping moves:**

            1. Each tap runs one line and pauses at the next line that runs, which isn't always the one below.
            2. At an if, it goes into the block that's chosen and skips the rest. In a chain of if and else if, it pauses on each else if line that gets checked.
            3. In a loop, after the last line of the block it goes back to the first line of the block for the next trip, or past the loop once the condition is false. It doesn't pause on the while or for line each time round, so watch the counter in the list instead.
            4. In a switch, it pauses on the switch line, then goes straight to the first line of the case that matches.
            5. Lines holding only a brace, else or a comment are passed over: nothing there runs.
            6. Output appears as you go. Step over a WriteLine, and its text shows up under the debugger.
            7. Step over a line that reads input, and the program waits for you to type the answer, as usual. Then it pauses on the next line.

            **Mixing Step over and Continue.** Stepping is slow on purpose. Once you've seen enough, tap Continue. To skip ahead, put a second breakpoint further down, and Continue to it.

            **Say where it'll go next.** Before each tap, say which line you expect next, and why: "gold is 30, that's less than 45, so it'll go to else." When the program goes somewhere else, you've found the line you misunderstood.
            """,
        UnderTheHood = """
            Step over uses the same checks as breakpoints: the tiny check Sharpen puts in front of every statement. When you tap Step over, Sharpen notes that you're stepping, and lets the program go. The very next check it reaches, wherever that is, sees the note and pauses. That's why stepping always lands on the next line that really runs: the line below, a line inside an else, or the top of a loop's block.

            It also explains what stepping passes over. A loop's condition has no check of its own: the check on the while or for line belongs to the loop as a whole, which starts once. So stepping goes from the end of the block straight back to the top of it, with the condition worked out in between, out of sight.

            Step into and Step out matter once a program has methods of its own, because then a line can send the program off to another part of your code and back. Step into follows it there, Step over runs the whole method and pauses back on the next line, and Step out finishes the method you're in. Methods that come with C#, like Console.WriteLine, have no checks inside them, so the debugger never pauses in them: it only ever pauses in your own code.
            """,
        Examples =
        [
            new WorkedExample(
                "Watching a decision",
                """
                int gold = 30;
                int price = 45;
                if (gold >= price)
                {
                    gold -= price;
                    Console.WriteLine("You buy the bow.");
                }
                else
                {
                    Console.WriteLine("Not enough gold.");
                }
                Console.WriteLine($"Gold: {gold}");
                """,
                """
                Put a breakpoint on line 1 and run it in the Scratchpad, then tap Step over at each pause:

                - Line 1: nothing has a value yet, apart from args.
                - Line 2: gold is 30.
                - Line 3: gold is 30 and price is 45. The if is about to check gold >= price.
                - Line 10: the check was false, so it skipped the first block and went into else.
                - Line 12: `Not enough gold.` has appeared in the output.

                One more tap, and the program prints `Gold: 30` and ends.

                **Try this:** change gold to 50 and step through again. After line 3 it goes to line 5 this time, then 6, then 12.
                """),
            new WorkedExample(
                "Stepping round a loop",
                """
                int torch = 3;
                while (torch > 0)
                {
                    Console.WriteLine($"The torch flickers. {torch} left.");
                    torch--;
                }
                Console.WriteLine("Darkness.");
                """,
                """
                With a breakpoint on line 1, keep tapping Step over. It pauses on lines 1 and 2, then goes round the block: 4, 5, 4, 5, 4, 5. Then 7.

                It pauses on line 2 only once, before the loop starts. After that, the condition is checked between line 5 and the next line 4 without a pause, so watch torch in the list instead: 3, then 2, then 1, then 0. When torch is 0, the check is false, and it jumps to line 7.

                Each time you step over line 4, its text appears in the output: `The torch flickers. 3 left.` and so on.

                **Try this:** start the torch at 1. How many times does it pause on line 4 now?
                """),
            new WorkedExample(
                "Stepping through a choice",
                """
                Console.WriteLine("Which way? (left or right)");
                string way = Console.ReadLine() ?? "";
                if (way == "left")
                {
                    Console.WriteLine("A cold draught. The stairs go down.");
                }
                else if (way == "right")
                {
                    Console.WriteLine("Warm light. You hear the forge.");
                }
                else
                {
                    Console.WriteLine("You stand still, unsure.");
                }
                """,
                """
                Put a breakpoint on line 2 and run it in the Scratchpad. At the pause, tap Step over: the program waits for input, so type `right` and send it. Then it pauses on line 3, with way showing `"right"` in the list.

                Keep stepping. Line 3 checks for left, which is false, so it pauses on line 7, the else if, which checks for right. That's true, so it goes to line 9, prints, and ends.

                Run here in the lesson, with nobody to type, it prints `You stand still, unsure.`, because the answer is empty.

                **Try this:** run it again in the Scratchpad and type `up`. Which lines does it pause on this time?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 50;
                int price = 45;
                if (gold >= price)
                {
                    gold -= price;
                }
                else
                {
                    Console.WriteLine("Not enough gold.");
                }
                Console.WriteLine(gold);
                """,
                "Paused on line 3, you tap Step over. Which line does it pause on next?",
                ["5", "4", "9", "11"],
                0,
                "50 >= 45 is true, so it goes into the first block. Line 4 holds only a brace, so the first line that runs is line 5."),
            new PredictQuestion(
                """
                int coins = 0;
                for (int pile = 1; pile <= 2; pile++)
                {
                    coins += 6;
                }
                Console.WriteLine(coins);
                """,
                "With a breakpoint on line 1, you tap Step over until the program ends. Which lines does it pause on?",
                ["1, 2, 4, 4, 6", "1, 2, 3, 4, 5, 2, 3, 4, 5, 6", "1, 2, 4, 2, 4, 6", "1, 2, 4, 6"],
                0,
                "Line 2 pauses once, as the loop starts. Line 4, in the block, pauses on each of the 2 trips. Then the loop ends, and it goes to line 6."),
            new PredictQuestion(
                """
                int health = 8;
                if (health < 10)
                {
                    health += 5;
                }
                Console.WriteLine(health);
                """,
                "Paused on line 4, you tap Step over once. Where does it pause, and what's health?",
                ["Line 6, with health 13", "Line 5, with health 13", "Line 6, with health 8", "Line 2, with health 13"],
                0,
                "Step over runs line 4, so health becomes 13. Line 5 is only a brace, so the next line that runs is line 6."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Where does it pause?",
                Prompt = """
                    Copy this into the Scratchpad, put a breakpoint on line 1, run it, and tap Step over at every pause until the program ends:

                    ```
                    int health = 12;
                    int gold = 20;
                    if (health < 15)
                    {
                        gold -= 8;
                        health += 10;
                    }
                    Console.WriteLine($"Health {health}, gold {gold}");
                    ```

                    Write a program that prints the line numbers it paused on, in order, on one line, in this shape:

                    ```text
                    Pauses: 1, 2, ...
                    ```
                    """,
                ExpectedOutput = "Pauses: 1, 2, 3, 5, 6, 8",
                MustContain = ["Console.WriteLine("],
                Hint = "Line 3 is the if: is 12 < 15? Lines that hold only a brace never pause.",
                Solution = """
                    Console.WriteLine("Pauses: 1, 2, 3, 5, 6, 8");
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e2",
                Tier = ExerciseTier.Core,
                Title = "The rank board",
                Prompt = """
                    A hero with 750 xp should be ranked Silver. With `750` typed in, it should print:

                    ```text
                    Your xp?
                    Rank: Silver
                    ```

                    It prints `Rank: Bronze`. Put a breakpoint on line 4, step through it, and see which block 750 goes into. Fix the order of the checks.
                    """,
                StarterCode = """
                    Console.WriteLine("Your xp?");
                    int xp = int.Parse(Console.ReadLine() ?? "");
                    string rank = "Unranked";
                    if (xp >= 100)
                    {
                        rank = "Bronze";
                    }
                    else if (xp >= 500)
                    {
                        rank = "Silver";
                    }
                    else if (xp >= 1000)
                    {
                        rank = "Gold";
                    }
                    Console.WriteLine($"Rank: {rank}");
                    """,
                Input = ["750"],
                ExpectedOutput = "Your xp?\nRank: Silver",
                MustContain = ["else if ("],
                Hint = "750 is 100 or more, so the very first check catches it, and the others are never looked at. Which check should come first?",
                Solution = """
                    Console.WriteLine("Your xp?");
                    int xp = int.Parse(Console.ReadLine() ?? "");
                    string rank = "Unranked";
                    if (xp >= 1000)
                    {
                        rank = "Gold";
                    }
                    else if (xp >= 500)
                    {
                        rank = "Silver";
                    }
                    else if (xp >= 100)
                    {
                        rank = "Bronze";
                    }
                    Console.WriteLine($"Rank: {rank}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Round and round",
                Prompt = """
                    Copy this into the Scratchpad, put a breakpoint on line 1, and step through it to the end:

                    ```
                    int stamina = 9;
                    while (stamina > 0)
                    {
                        stamina -= 4;
                    }
                    Console.WriteLine("You rest.");
                    ```

                    Write a program that prints the line numbers it paused on, in order, in this shape:

                    ```text
                    Pauses: 1, 2, ...
                    ```
                    """,
                ExpectedOutput = "Pauses: 1, 2, 4, 4, 4, 6",
                MustContain = ["Console.WriteLine("],
                Hint = "The while line pauses once. Then count the trips: stamina goes 9, 5, 1, -3.",
                Solution = """
                    Console.WriteLine("Pauses: 1, 2, 4, 4, 4, 6");
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The key in room 4",
                Prompt = """
                    You search room after room until you find the key, which is in room 4. It should print:

                    ```text
                    You search room 1.
                    You search room 2.
                    You search room 3.
                    You search room 4.
                    A rusty key!
                    You leave with the key.
                    ```

                    It only searches room 1. Put a breakpoint on line 5 and step through the first trip: which line runs after the if? Fix it.
                    """,
                StarterCode = """
                    int room = 0;
                    bool found = false;
                    while (room < 5)
                    {
                        room++;
                        Console.WriteLine($"You search room {room}.");
                        if (room == 4)
                        {
                            found = true;
                            Console.WriteLine("A rusty key!");
                        }
                        break;
                    }
                    if (found)
                    {
                        Console.WriteLine("You leave with the key.");
                    }
                    else
                    {
                        Console.WriteLine("No key here.");
                    }
                    """,
                ExpectedOutput = "You search room 1.\nYou search room 2.\nYou search room 3.\nYou search room 4.\nA rusty key!\nYou leave with the key.",
                MustContain = ["break;"],
                Hint = "Stepping past the if on room 1 lands on the break. Should the loop stop after every room, or only when the key turns up?",
                Solution = """
                    int room = 0;
                    bool found = false;
                    while (room < 5)
                    {
                        room++;
                        Console.WriteLine($"You search room {room}.");
                        if (room == 4)
                        {
                            found = true;
                            Console.WriteLine("A rusty key!");
                            break;
                        }
                    }
                    if (found)
                    {
                        Console.WriteLine("You leave with the key.");
                    }
                    else
                    {
                        Console.WriteLine("No key here.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Down the chain",
                Prompt = """
                    Copy this into the Scratchpad, put a breakpoint on line 1, and step through it to the end:

                    ```
                    int xp = 250;
                    string rank = "Unranked";
                    if (xp >= 1000)
                    {
                        rank = "Gold";
                    }
                    else if (xp >= 500)
                    {
                        rank = "Silver";
                    }
                    else if (xp >= 100)
                    {
                        rank = "Bronze";
                    }
                    Console.WriteLine(rank);
                    ```

                    Write a program that prints the line numbers it paused on, in order:

                    ```text
                    Pauses: 1, 2, ...
                    ```
                    """,
                ExpectedOutput = "Pauses: 1, 2, 3, 7, 11, 13, 15",
                MustContain = ["Console.WriteLine("],
                Hint = "Each else if line that gets checked is a pause of its own. 250 fails the first two checks.",
                Solution = """
                    Console.WriteLine("Pauses: 1, 2, 3, 7, 11, 13, 15");
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the vault",
                Prompt = """
                    Without looking back, write a program that gives the player 3 tries at the vault code, 7412. Each try prints `Enter the vault code:` and reads an answer. The right code prints `The vault door swings open.` and stops asking; a wrong one prints `The lock doesn't budge.` With `1111` and then `7412` typed in:

                    ```text
                    Enter the vault code:
                    The lock doesn't budge.
                    Enter the vault code:
                    The vault door swings open.
                    ```

                    Then step through it in the Scratchpad, typing a wrong code and then the right one, and watch which lines run.
                    """,
                Input = ["1111", "7412"],
                ExpectedOutput = "Enter the vault code:\nThe lock doesn't budge.\nEnter the vault code:\nThe vault door swings open.",
                MustContain = ["if ("],
                Hint = "A for loop for the 3 tries, a ReadLine inside it, and an if that breaks out of the loop when the code is right.",
                Solution = """
                    for (int tries = 1; tries <= 3; tries++)
                    {
                        Console.WriteLine("Enter the vault code:");
                        string code = Console.ReadLine() ?? "";
                        if (code == "7412")
                        {
                            Console.WriteLine("The vault door swings open.");
                            break;
                        }
                        Console.WriteLine("The lock doesn't budge.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The flooded room",
                Prompt = """
                    You explore 5 rooms and find 10 gold in each, but room 3 is flooded: you skip it and find nothing there. It should print:

                    ```text
                    You explore room 1.
                    You explore room 2.
                    Room 3 is flooded.
                    You explore room 4.
                    You explore room 5.
                    Gold found: 40
                    ```

                    It prints `Gold found: 50`. Put a breakpoint on line 4, and step through the trip for room 3, watching gold. Fix it.
                    """,
                StarterCode = """
                    int gold = 0;
                    for (int room = 1; room <= 5; room++)
                    {
                        gold += 10;
                        if (room == 3)
                        {
                            Console.WriteLine("Room 3 is flooded.");
                            continue;
                        }
                        Console.WriteLine($"You explore room {room}.");
                    }
                    Console.WriteLine($"Gold found: {gold}");
                    """,
                ExpectedOutput = "You explore room 1.\nYou explore room 2.\nRoom 3 is flooded.\nYou explore room 4.\nYou explore room 5.\nGold found: 40",
                MustContain = ["continue;"],
                MustNotContain = ["40"],
                Hint = "On room 3's trip, gold goes up on line 4 before the if checks for the flood. Where should finding the gold go?",
                Solution = """
                    int gold = 0;
                    for (int room = 1; room <= 5; room++)
                    {
                        if (room == 3)
                        {
                            Console.WriteLine("Room 3 is flooded.");
                            continue;
                        }
                        Console.WriteLine($"You explore room {room}.");
                        gold += 10;
                    }
                    Console.WriteLine($"Gold found: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e8",
                Tier = ExerciseTier.Stretch,
                Title = "At least once",
                Prompt = """
                    Copy this into the Scratchpad, put a breakpoint on line 1, and step through it to the end:

                    ```
                    int arrows = 2;
                    do
                    {
                        arrows--;
                    }
                    while (arrows > 0);
                    Console.WriteLine("Out of arrows.");
                    ```

                    Write a program that prints the line numbers it paused on, in order:

                    ```text
                    Pauses: 1, 2, ...
                    ```
                    """,
                ExpectedOutput = "Pauses: 1, 2, 4, 4, 7",
                MustContain = ["Console.WriteLine("],
                Hint = "The do line pauses once, as the loop starts. The while line at the bottom only holds the check, so it never pauses.",
                Solution = """
                    Console.WriteLine("Pauses: 1, 2, 4, 4, 7");
                    """,
            },
            new Exercise
            {
                Id = "1.6.3.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Sparring with the knight",
                Prompt = """
                    Three rounds of sparring with the knight. Each round you type attack or parry. An attack takes 8 from the knight. Then the knight strikes you for 6, unless you parried this round. With `attack`, `parry` and `attack` typed in, it should print:

                    ```text
                    Round 1: attack or parry?
                    You: 24, knight: 22
                    Round 2: attack or parry?
                    You: 24, knight: 22
                    Round 3: attack or parry?
                    You: 18, knight: 14
                    ```

                    There are two bugs. Put a breakpoint on line 6 and step through each round, watching both healths and parried. Fix both.
                    """,
                StarterCode = """
                    int heroHealth = 30;
                    int knightHealth = 30;
                    bool parried = false;
                    for (int round = 1; round <= 3; round++)
                    {
                        Console.WriteLine($"Round {round}: attack or parry?");
                        string choice = Console.ReadLine() ?? "";
                        if (choice == "attack")
                        {
                            heroHealth -= 8;
                        }
                        else if (choice == "parry")
                        {
                            parried = true;
                        }
                        if (!parried)
                        {
                            heroHealth -= 6;
                        }
                        Console.WriteLine($"You: {heroHealth}, knight: {knightHealth}");
                    }
                    """,
                Input = ["attack", "parry", "attack"],
                ExpectedOutput = "Round 1: attack or parry?\nYou: 24, knight: 22\nRound 2: attack or parry?\nYou: 24, knight: 22\nRound 3: attack or parry?\nYou: 18, knight: 14",
                MustContain = ["parried"],
                Hint = "Watch which health line 10 changes. And at the start of round 3, what does parried still hold from round 2?",
                Solution = """
                    int heroHealth = 30;
                    int knightHealth = 30;
                    for (int round = 1; round <= 3; round++)
                    {
                        Console.WriteLine($"Round {round}: attack or parry?");
                        string choice = Console.ReadLine() ?? "";
                        bool parried = false;
                        if (choice == "attack")
                        {
                            knightHealth -= 8;
                        }
                        else if (choice == "parry")
                        {
                            parried = true;
                        }
                        if (!parried)
                        {
                            heroHealth -= 6;
                        }
                        Console.WriteLine($"You: {heroHealth}, knight: {knightHealth}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.3.d1",
                Prompt = """
                    Arrows cost 2 gold each, and buying 10 or more takes 5 gold off. With `4` typed in, it should print:

                    ```text
                    How many arrows?
                    That's 8 gold.
                    ```

                    It prints `That's 3 gold.` Put a breakpoint on line 4, type 4 when it asks, and step through: which lines run? Fix it.
                    """,
                BrokenCode = """
                    Console.WriteLine("How many arrows?");
                    int arrows = int.Parse(Console.ReadLine() ?? "");
                    int price = arrows * 2;
                    if (arrows >= 10)
                    {
                        Console.WriteLine("A bundle! 5 gold off.");
                    }
                    price -= 5;
                    Console.WriteLine($"That's {price} gold.");
                    """,
                Input = ["4"],
                ExpectedOutput = "How many arrows?\nThat's 8 gold.",
                Hint = "Stepping from line 4 skips the block and goes to line 8. Should the 5 gold come off when the if is false?",
                Solution = """
                    Console.WriteLine("How many arrows?");
                    int arrows = int.Parse(Console.ReadLine() ?? "");
                    int price = arrows * 2;
                    if (arrows >= 10)
                    {
                        Console.WriteLine("A bundle! 5 gold off.");
                        price -= 5;
                    }
                    Console.WriteLine($"That's {price} gold.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to step through a program?",
                null,
                ["To run just the next line of a paused program, then pause again", "To run the whole program faster", "To skip a line you don't want", "To undo the last line"],
                0,
                "Stepping runs one line at a time and pauses after each, so you can see what every line does."),
            new QuizQuestion(
                "You're paused on line 5 and tap Step over. What happens?",
                null,
                ["Line 5 runs, and it pauses at the next line that runs", "It pauses on line 5 again", "The program runs to the end", "Line 6 is skipped"],
                0,
                "Step over runs the line it's paused on, then pauses again at whichever line runs next."),
            new QuizQuestion(
                "You're stepping through a while loop and tap Step over on the last line of its block. The condition is still true. Where does it pause?",
                null,
                ["On the first line inside the block", "On the while line", "On the line after the loop", "On the closing brace"],
                0,
                "The while line pauses only once, as the loop starts. Each new trip goes straight to the first line of the block."),
            new QuizQuestion(
                "Which button runs on until the next breakpoint?",
                null,
                ["Continue", "Step over", "Step into", "Step out"],
                0,
                "Continue lets the program run freely until it reaches a breakpoint, or the end."),
            new QuizQuestion(
                "In this unit's programs, what does Step into do?",
                null,
                ["The same as Step over: it's for methods of your own, which come in unit 1.7", "It runs the whole program", "It removes the breakpoint", "It goes inside Console.WriteLine"],
                0,
                "Step into follows a line into a method you wrote. With no methods of your own yet, there's nowhere for it to go, so it steps like Step over."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.3.c1", "What does Step over do?", "Runs the line the program is paused on, then pauses at the next line that runs."),
            new RecapCard("1.6.3.c2", "Stepping reaches an if. Where does it go next?", "Into the block that's chosen, skipping the others. Each else if line that gets checked is a pause of its own."),
            new RecapCard("1.6.3.c3", "Stepping round a loop, does it pause on the while line every time?", "No, only once, as the loop starts. Watch the counter in the list instead."),
            new RecapCard("1.6.3.c4", "Step over or Continue?", "Step over goes one line at a time. Continue runs on to the next breakpoint, or to the end."),
        ],
    };

    private static LessonContent WatchingVariablesChange() => new()
    {
        LessonId = "1.6.4",
        Concept = """
            Stepping shows you which lines run. To find a bug, you also need to see what each line does to your values. To **watch** a variable is to keep an eye on its value while a paused program steps through its code.

            Sharpen's list shows every variable, but a real program can have a dozen. Watching means picking the one or two that matter, and checking them after every step.

            Why you'd want to: the hero leaves the market with 12 gold instead of 40. Watch gold. The first step where it does something you didn't expect is the line with the bug.

            It's like watching the scoreboard during a match instead of only reading the final score: you see exactly which moment changed it.

            **What to watch.** Start with the variable that's wrong in the output. Then add the ones it's made from: if gold is wrong, and gold comes from price and count, watch those too.

            **Predict, step, compare.** Before each tap of Step over, say what you expect: "gold goes from 25 to 40". Then look at the list. Keep going while you agree. The first time the list surprises you, stop: the line you just stepped over did something you didn't expect. That's where the bug is, or where your idea of the code needs fixing.

            **Watching a loop.** With a breakpoint inside a loop's block, each tap of Continue shows you one trip round the loop: a row of a trace table, filled in for you.

            ```
            int gold = 10;
            for (int day = 1; day <= 4; day++)
            {
                gold += day * 5;
            }
            Console.WriteLine($"Gold: {gold}");
            ```

            With a breakpoint on line 4, the pauses show:

            ```text
            day 1, gold 10
            day 2, gold 15
            day 3, gold 25
            day 4, gold 40
            ```

            Each pause comes before line 4 runs, so gold still holds the value from the trip before. After the last trip it's 60.

            **Too many pauses?** A loop that runs 100 times means 100 taps. There are two ways round it:

            - Pause on just the trip you care about. Add a temporary if, such as `if (day == 37)`, with a WriteLine inside it, and put the breakpoint on that WriteLine. It only pauses when the if is true.
            - Watch with a temporary WriteLine instead, such as `Console.WriteLine($"day {day}: gold {gold}");` inside the loop. It prints every trip, so you can read them all at once.

            Either way, take the temporary lines out once the bug is fixed, or your output won't be what it should.

            **The rules:**

            1. Watch the wrong value first, then the values it's made from.
            2. Predict before every step.
            3. Stop at the first surprise: the line you just ran is the one to look at.
            4. The list shows the values before the paused line runs. Step over it to see what it did.
            5. Take temporary lines out when you've finished.
            """,
        UnderTheHood = """
            When the program pauses, Sharpen reads each variable's value and turns it into text for the list: numbers as C# writes them, text in quotes, and true or false as they are. Reading a value never changes it, so you can pause and look as often as you like without changing what the program does.

            A temporary WriteLine is different: it's part of your program while it's there. It changes the output, which is why it has to come out afterwards, and it only shows what you thought to print. The debugger shows everything, but only while the program is paused. Programmers use both: a WriteLine to see a long run at a glance, and the debugger to look closely at one moment.

            Bigger debuggers, such as the one in Visual Studio, have a Watch window, where you type the names of the variables you care about, and conditional breakpoints, which only pause when a condition you give them is true. Sharpen's list shows every variable instead, and a temporary if does the job of a conditional breakpoint. The habit is the same in every tool: pick what to watch, predict, and look.
            """,
        Examples =
        [
            new WorkedExample(
                "Watching gold grow",
                """
                int gold = 10;
                for (int day = 1; day <= 4; day++)
                {
                    gold += day * 5;
                }
                Console.WriteLine($"Gold: {gold}");
                """,
                """
                Put a breakpoint on line 4 and run it in the Scratchpad. Watch day and gold, and before each tap of Continue, say what gold will be at the next pause.

                - Day 1: gold is 10. Line 4 will add 1 times 5, so you predict 15 next.
                - Day 2: gold is 15, as predicted. Line 4 will add 10, so 25 next.
                - Day 3: gold is 25. Line 4 will add 15, so 40 next.
                - Day 4: gold is 40. One more Continue, and the program prints `Gold: 60`.

                Every prediction matched, so this loop does what you think it does.

                **Try this:** change `day * 5` to `day * 10`, and predict each pause before you run it.
                """),
            new WorkedExample(
                "The first surprise",
                """
                int health = 50;
                int armour = 3;
                for (int hit = 1; hit <= 3; hit++)
                {
                    int damage = 10;
                    health -= damage;
                    damage -= armour;
                }
                Console.WriteLine($"Health: {health}");
                """,
                """
                Armour should turn 3 of every 10-damage hit, so each hit takes 7, and the hero should end on 29. It prints `Health: 20`.

                Watch health and damage. Put a breakpoint on line 6, the line that takes the damage, and run it. At the first pause, health is 50, and you'd expect damage to be 7 by now, with the armour already taken off. It's 10: that's the first surprise. Step over line 6, and health drops a full 10, to 40.

                Line 7 does take the armour off, but only after the damage has landed. Swap lines 6 and 7, and the hero ends on 29.

                **Try this:** make the fix, and watch damage and health again. Now 7 comes off each time.
                """),
            new WorkedExample(
                "Pausing on one trip",
                """
                int herbs = 0;
                for (int day = 1; day <= 30; day++)
                {
                    herbs += 2;
                    if (day == 10)
                    {
                        Console.WriteLine($"Day 10: {herbs} herbs");
                    }
                }
                Console.WriteLine($"Herbs after 30 days: {herbs}");
                """,
                """
                The if on line 5 is a temporary one, added just to look at day 10. The program prints `Day 10: 20 herbs`, then `Herbs after 30 days: 60`.

                It does two jobs. The WriteLine inside it is a watch line for that one day. And a breakpoint on line 7 pauses only once, on day 10, instead of 30 times, so you can look at everything in the list on that day.

                When you've finished, delete lines 5 to 8, and the program is back to what it was.

                **Try this:** change the temporary if to look at day 25 instead. What will it print?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int potions = 1;
                for (int shop = 1; shop <= 3; shop++)
                {
                    potions *= 2;
                }
                Console.WriteLine(potions);
                """,
                "A breakpoint is on line 4. At the third pause, what does the list show for potions?",
                ["4", "8", "2", "6"],
                0,
                "potions is 1 at the first pause, 2 at the second and 4 at the third: each pause comes before that trip's doubling."),
            new PredictQuestion(
                """
                int health = 20;
                int damage = 6;
                health -= damage;
                damage += 2;
                health -= damage;
                Console.WriteLine(health);
                """,
                "The program is paused on line 5. What are health and damage?",
                ["health 14, damage 8", "health 6, damage 8", "health 14, damage 6", "health 20, damage 6"],
                0,
                "Lines 3 and 4 have run: health is 20 take away 6, which is 14, and damage went up to 8. Line 5 hasn't run yet."),
            new PredictQuestion(
                """
                int gold = 0;
                for (int day = 1; day <= 50; day++)
                {
                    gold += 3;
                    if (day == 20)
                    {
                        Console.WriteLine("Check");
                    }
                }
                """,
                "A breakpoint is on line 7, the WriteLine. How many times does it pause, and what's gold?",
                ["Once, with gold 60", "50 times, with gold going up by 3", "Once, with gold 57", "20 times"],
                0,
                "The WriteLine only runs when day is 20, so it pauses once. By then line 4 has run 20 times, and 20 times 3 is 60."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Watch stamina",
                Prompt = """
                    Copy this into the Scratchpad, put a breakpoint on line 4, and run it. Watch stamina at each pause, and tap Continue until the program ends:

                    ```
                    int stamina = 20;
                    for (int climb = 1; climb <= 4; climb++)
                    {
                        stamina -= climb * 2;
                    }
                    Console.WriteLine($"Stamina at the top: {stamina}");
                    ```

                    Write a program that prints stamina at each pause, one per line. The first is:

                    ```text
                    20
                    ```
                    """,
                ExpectedOutput = "20\n18\n14\n8",
                MustContain = ["Console.WriteLine("],
                MustNotContain = ["-="],
                Hint = "Each climb costs twice its number: 2, then 4, then 6. Each pause comes before that climb's cost is taken off.",
                Solution = """
                    Console.WriteLine(20);
                    Console.WriteLine(18);
                    Console.WriteLine(14);
                    Console.WriteLine(8);
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The tannery fee",
                Prompt = """
                    You sell 4 wolf pelts at 6 gold each, then pay the tannery's 5 gold fee. Starting with 12 gold, it should print:

                    ```text
                    Gold: 31, pelts: 0
                    ```

                    It prints `Gold: 36, pelts: -5`. Put a breakpoint on line 4, watch gold and pelts as you step, and fix the line that surprises you.
                    """,
                StarterCode = """
                    int gold = 12;
                    int pelts = 4;
                    int peltPrice = 6;
                    gold += pelts * peltPrice;
                    pelts = 0;
                    pelts -= 5;
                    Console.WriteLine($"Gold: {gold}, pelts: {pelts}");
                    """,
                ExpectedOutput = "Gold: 31, pelts: 0",
                MustNotContain = ["31"],
                Hint = "The fee is paid in gold. Which variable does line 6 change?",
                Solution = """
                    int gold = 12;
                    int pelts = 4;
                    int peltPrice = 6;
                    gold += pelts * peltPrice;
                    pelts = 0;
                    gold -= 5;
                    Console.WriteLine($"Gold: {gold}, pelts: {pelts}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Two at once",
                Prompt = """
                    Copy this into the Scratchpad, put a breakpoint on line 6, and run it. At each pause, watch gold and fame, and tap Continue until the end:

                    ```
                    int gold = 5;
                    int fame = 0;
                    for (int quest = 1; quest <= 3; quest++)
                    {
                        gold += 10;
                        fame += quest;
                    }
                    Console.WriteLine($"Gold {gold}, fame {fame}");
                    ```

                    Write a program that prints one line per pause, in this shape:

                    ```text
                    gold 15, fame 0
                    ```
                    """,
                ExpectedOutput = "gold 15, fame 0\ngold 25, fame 1\ngold 35, fame 3",
                MustContain = ["Console.WriteLine("],
                MustNotContain = ["+="],
                Hint = "At each pause, line 5 has run but line 6 hasn't: gold has this quest's 10, but fame doesn't have this quest's points yet.",
                Solution = """
                    Console.WriteLine("gold 15, fame 0");
                    Console.WriteLine("gold 25, fame 1");
                    Console.WriteLine("gold 35, fame 3");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Healed past the limit",
                Prompt = """
                    Two nights at the inn heal 12 each, but never above your maximum of 40. Starting at 25, it should print:

                    ```text
                    Health: 40
                    ```

                    It prints `Health: 49`. Put a breakpoint on line 5, watch health through both nights, and fix the order of the lines.
                    """,
                StarterCode = """
                    int health = 25;
                    int maxHealth = 40;
                    for (int night = 1; night <= 2; night++)
                    {
                        if (health > maxHealth)
                        {
                            health = maxHealth;
                        }
                        health += 12;
                    }
                    Console.WriteLine($"Health: {health}");
                    """,
                ExpectedOutput = "Health: 40",
                MustContain = ["if ("],
                MustNotContain = ["Health: 40"],
                Hint = "On night 2, health is 37 when the if checks it. What happens on the line after the if?",
                Solution = """
                    int health = 25;
                    int maxHealth = 40;
                    for (int night = 1; night <= 2; night++)
                    {
                        health += 12;
                        if (health > maxHealth)
                        {
                            health = maxHealth;
                        }
                    }
                    Console.WriteLine($"Health: {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a blade with a watch line",
                Prompt = """
                    Without looking back, write a program for a blacksmith sharpening a blade over 5 days. The edge starts at 0, and each day it goes up by the day's number: 1, then 2, and so on. Print a watch line each day, then the result:

                    ```text
                    day 1: edge 1
                    day 2: edge 3
                    day 3: edge 6
                    day 4: edge 10
                    day 5: edge 15
                    Edge after 5 days: 15
                    ```
                    """,
                ExpectedOutput = "day 1: edge 1\nday 2: edge 3\nday 3: edge 6\nday 4: edge 10\nday 5: edge 15\nEdge after 5 days: 15",
                MustContain = ["for ("],
                MustNotContain = ["15"],
                Hint = "A for loop over the days. Inside it, add day to edge, then print the watch line.",
                Solution = """
                    int edge = 0;
                    for (int day = 1; day <= 5; day++)
                    {
                        edge += day;
                        Console.WriteLine($"day {day}: edge {edge}");
                    }
                    Console.WriteLine($"Edge after 5 days: {edge}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A watch line left behind",
                Prompt = """
                    You fire volleys of 6 arrows while you have 6 or more. After the second volley, a squire brings 10 more. Someone added a watch line to hunt a bug, and it shows arrows dropping to 10 right after the squire's visit. Fix the bug, then take the watch line out, so the program prints only:

                    ```text
                    6 volleys fired.
                    ```
                    """,
                StarterCode = """
                    int arrows = 30;
                    int volleys = 0;
                    while (arrows >= 6)
                    {
                        volleys++;
                        arrows -= 6;
                        if (volleys == 2)
                        {
                            arrows = 10;
                        }
                        Console.WriteLine($"watch: volley {volleys}, arrows {arrows}");
                    }
                    Console.WriteLine($"{volleys} volleys fired.");
                    """,
                ExpectedOutput = "6 volleys fired.",
                MustContain = ["while ("],
                MustNotContain = ["watch"],
                Hint = "The squire brings 10 more arrows. Does line 9 add them, or replace what you had?",
                Solution = """
                    int arrows = 30;
                    int volleys = 0;
                    while (arrows >= 6)
                    {
                        volleys++;
                        arrows -= 6;
                        if (volleys == 2)
                        {
                            arrows += 10;
                        }
                    }
                    Console.WriteLine($"{volleys} volleys fired.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Pause on day 25",
                Prompt = """
                    This loop adds up coins over 40 days:

                    ```
                    int coins = 0;
                    for (int day = 1; day <= 40; day++)
                    {
                        coins += day;
                    }
                    Console.WriteLine($"Coins: {coins}");
                    ```

                    Write it out, and add a temporary if inside the loop, after the coins are added, that prints a watch line on day 25 only. It should print:

                    ```text
                    Day 25: 325 coins
                    Coins: 820
                    ```

                    In the Scratchpad, a breakpoint on your watch line would pause on day 25 and no other.
                    """,
                ExpectedOutput = "Day 25: 325 coins\nCoins: 820",
                MustContain = ["if ("],
                MustNotContain = ["325", "820"],
                Hint = "Inside the loop, after coins += day;, an if that checks day == 25, with the WriteLine inside it.",
                Solution = """
                    int coins = 0;
                    for (int day = 1; day <= 40; day++)
                    {
                        coins += day;
                        if (day == 25)
                        {
                            Console.WriteLine($"Day 25: {coins} coins");
                        }
                    }
                    Console.WriteLine($"Coins: {coins}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e8",
                Tier = ExerciseTier.Stretch,
                Title = "The worst round",
                Prompt = """
                    The program keeps your best and worst score over 4 rounds. With 14, 9, 21 and 12 typed in, it should print:

                    ```text
                    Round 1 score?
                    Round 2 score?
                    Round 3 score?
                    Round 4 score?
                    Best: 21, worst: 9
                    ```

                    It prints `Best: 21, worst: 0`. Watch worst and score, and fix it so the first score is let in, the way lesson 1.5.5 does.
                    """,
                StarterCode = """
                    int best = 0;
                    int worst = 0;
                    for (int round = 1; round <= 4; round++)
                    {
                        Console.WriteLine($"Round {round} score?");
                        int score = int.Parse(Console.ReadLine() ?? "");
                        if (score > best)
                        {
                            best = score;
                        }
                        if (score < worst)
                        {
                            worst = score;
                        }
                    }
                    Console.WriteLine($"Best: {best}, worst: {worst}");
                    """,
                Input = ["14", "9", "21", "12"],
                ExpectedOutput = "Round 1 score?\nRound 2 score?\nRound 3 score?\nRound 4 score?\nBest: 21, worst: 9",
                MustContain = ["||"],
                Hint = "worst starts at 0, and no score is below 0, so it's never replaced. Let round 1's score in with || in the condition.",
                Solution = """
                    int best = 0;
                    int worst = 0;
                    for (int round = 1; round <= 4; round++)
                    {
                        Console.WriteLine($"Round {round} score?");
                        int score = int.Parse(Console.ReadLine() ?? "");
                        if (score > best)
                        {
                            best = score;
                        }
                        if (round == 1 || score < worst)
                        {
                            worst = score;
                        }
                    }
                    Console.WriteLine($"Best: {best}, worst: {worst}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e9",
                Tier = ExerciseTier.Stretch,
                Title = "Out of the pit",
                Prompt = """
                    You're climbing out of a pit 7 metres deep. Each day you climb 3 metres, and each night you slide back 2, unless you're already out. Write a program that prints a watch line for each day, and stops as soon as you reach 7 or more:

                    ```text
                    Day 1: up to 3, back to 1
                    Day 2: up to 4, back to 2
                    Day 3: up to 5, back to 3
                    Day 4: up to 6, back to 4
                    Day 5: up to 7
                    You're out on day 5.
                    ```

                    Watch out for the last day: once you're out, there's no sliding back.
                    """,
                ExpectedOutput = "Day 1: up to 3, back to 1\nDay 2: up to 4, back to 2\nDay 3: up to 5, back to 3\nDay 4: up to 6, back to 4\nDay 5: up to 7\nYou're out on day 5.",
                MustContain = ["while ("],
                MustNotContain = ["Day 5"],
                Hint = "Each trip: count the day, climb, and print the start of the line with Write. Check whether you're out before sliding back.",
                Solution = """
                    int height = 0;
                    int day = 0;
                    while (true)
                    {
                        day++;
                        height += 3;
                        Console.Write($"Day {day}: up to {height}");
                        if (height >= 7)
                        {
                            Console.WriteLine();
                            break;
                        }
                        height -= 2;
                        Console.WriteLine($", back to {height}");
                    }
                    Console.WriteLine($"You're out on day {day}.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.4.e10",
                Tier = ExerciseTier.Challenge,
                Title = "The herb trader",
                Prompt = """
                    For 4 days, you buy 3 herbs a day if you can afford them. Each herb costs 2 gold plus the day's number: 3 gold on day 1, 4 on day 2, and so on. Then you sell all your herbs for 10 gold each. Starting with 30 gold, it should print:

                    ```text
                    Day 1: gold 21, herbs 3
                    Day 2: gold 9, herbs 6
                    Day 3: gold 9, herbs 6
                    Day 4: gold 9, herbs 6
                    You sell 6 herbs. Gold: 69
                    ```

                    There are two bugs. Put a breakpoint on line 8, the if, and watch day, price, cost, gold and herbs at each pause. Fix both.
                    """,
                StarterCode = """
                    int gold = 30;
                    int herbs = 0;
                    int price = 3;
                    for (int day = 1; day <= 4; day++)
                    {
                        int cost = price * 3;
                        price = 2 + day;
                        if (gold >= cost)
                        {
                            gold -= cost;
                            herbs = 3;
                        }
                        Console.WriteLine($"Day {day}: gold {gold}, herbs {herbs}");
                    }
                    gold += herbs * 10;
                    Console.WriteLine($"You sell {herbs} herbs. Gold: {gold}");
                    """,
                ExpectedOutput = "Day 1: gold 21, herbs 3\nDay 2: gold 9, herbs 6\nDay 3: gold 9, herbs 6\nDay 4: gold 9, herbs 6\nYou sell 6 herbs. Gold: 69",
                MustNotContain = ["69"],
                Hint = "On day 2, price should be 4 when cost is worked out: watch which line changes price, and when. And watch herbs on day 2: does it grow?",
                Solution = """
                    int gold = 30;
                    int herbs = 0;
                    for (int day = 1; day <= 4; day++)
                    {
                        int price = 2 + day;
                        int cost = price * 3;
                        if (gold >= cost)
                        {
                            gold -= cost;
                            herbs += 3;
                        }
                        Console.WriteLine($"Day {day}: gold {gold}, herbs {herbs}");
                    }
                    gold += herbs * 10;
                    Console.WriteLine($"You sell {herbs} herbs. Gold: {gold}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.4.d1",
                Prompt = """
                    You hit the wolf for 7 each round, and it bites you for 4. It should print:

                    ```text
                    The wolf falls in round 3. You have 28 health.
                    ```

                    It prints `The wolf falls in round 5. You have 5 health.` Watch wolfHealth and heroHealth as you step through a round, and fix it.
                    """,
                BrokenCode = """
                    int heroHealth = 40;
                    int wolfHealth = 18;
                    int round = 0;
                    while (wolfHealth > 0)
                    {
                        round++;
                        wolfHealth -= 4;
                        heroHealth -= 7;
                    }
                    Console.WriteLine($"The wolf falls in round {round}. You have {heroHealth} health.");
                    """,
                ExpectedOutput = "The wolf falls in round 3. You have 28 health.",
                Hint = "Step over line 7: whose health drops by 4? Who should lose 7?",
                Solution = """
                    int heroHealth = 40;
                    int wolfHealth = 18;
                    int round = 0;
                    while (wolfHealth > 0)
                    {
                        round++;
                        wolfHealth -= 7;
                        heroHealth -= 4;
                    }
                    Console.WriteLine($"The wolf falls in round {round}. You have {heroHealth} health.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to watch a variable?",
                null,
                ["To keep an eye on its value while a paused program steps through its code", "To print it once, at the end of the program", "To make it impossible to change", "To give it a new name"],
                0,
                "Watching means checking a variable's value after each step, so you see exactly which line changes it."),
            new QuizQuestion(
                "Your program prints the wrong gold. Which variable do you watch first?",
                null,
                ["gold, then the variables gold is worked out from", "Every variable at once", "Only the loop counter", "args"],
                0,
                "Start with the value that's wrong, then add the ones it's made from."),
            new QuizQuestion(
                "You predict gold will be 40 after the next step, but the list shows 25. What does that tell you?",
                null,
                ["The line you just stepped over didn't do what you expected: look there", "The debugger has made a mistake", "The bug must be at the end of the program", "Nothing: values often catch up later"],
                0,
                "The first surprise points at the line you just ran. Either it has the bug, or your idea of it needs fixing."),
            new QuizQuestion(
                "A loop runs 500 times, and you need to look at trip 312. What's the quickest way?",
                null,
                ["A temporary if that checks for trip 312, with a line inside it, and a breakpoint on that line", "Tap Continue 312 times", "Delete the code for the other 499 trips", "Put a breakpoint on the for line"],
                0,
                "The temporary if only lets its line run on trip 312, so a breakpoint there pauses just once."),
            new QuizQuestion(
                "Why take temporary watch lines out once you've fixed the bug?",
                null,
                ["They change the program's output", "They slow the compiler down", "They stop breakpoints working", "They're comments, so they do nothing anyway"],
                0,
                "A temporary WriteLine is part of the program while it's there, so its lines appear in the output."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.4.c1", "What does it mean to watch a variable?", "To keep an eye on its value while a paused program steps through its code."),
            new RecapCard("1.6.4.c2", "Which variables do you watch?", "The one that's wrong in the output, then the ones it's worked out from."),
            new RecapCard("1.6.4.c3", "What does predict, step, compare find?", "The first line whose result surprises you: that's the line to look at."),
            new RecapCard("1.6.4.c4", "How do you pause on just one trip of a long loop?", "Add a temporary if, such as if (day == 37), with a line inside it, and put the breakpoint on that line."),
        ],
    };

    private static LessonContent RubberDuckDebugging() => new()
    {
        LessonId = "1.6.5",
        Concept = """
            Sometimes you've looked at a program for ages and still can't see what's wrong. **Rubber-duck debugging** is explaining your code out loud, line by line, to anyone or anything, until you spot the mistake yourself. Programmers really do keep a rubber duck on the desk for it. A friend, a pet or an empty chair works just as well. The listener doesn't need to know any code: you do all the work.

            Why it works: when you read your own code silently, you read what you meant to write, and your eyes slide over the rest. Explaining makes you say what each line really does, slowly enough for a listener to follow. The bug often turns up halfway through a sentence: "then it adds the bonus to gold... no, it doesn't. It replaces gold with it."

            It's like reading a letter aloud before you send it. Silently, you see the words you meant. Aloud, you hear the one that's missing.

            **The method:**

            1. Say what should happen, and what happens instead, exactly: "With 3 arrows, it should cost 6 gold. It says 1." "It's broken" gives the duck nothing to go on.
            2. Start at the top, even if you're sure the bug is further down.
            3. For each line, say what it does, with the real values: "price is 3 times 2, so 6."
            4. Don't skip the easy lines. The line you're sure about is the one you've stopped reading, and that's where bugs hide.
            5. Stop at the first line where what you say isn't what you meant. That's the bug. If you can't explain a line at all, that's a finding too: trace it, or step through it, until you can.

            **The duck at work:**

            ```
            int arrows = 3;
            int price = arrows * 2;
            if (arrows >= 10);
            {
                price -= 5;
            }
            Console.WriteLine($"That's {price} gold.");
            ```

            It prints `That's 1 gold.` Out loud: "arrows is 3. price is 3 times 2, which is 6. If arrows is 10 or more... it isn't, so we skip the block. Then the block takes 5 off. Wait: why did the block run? Line 3 ends with a semicolon. That ends the if right there, with nothing in it, and the block underneath isn't part of the if at all. It always runs."

            Take out that `;`, and it prints `That's 6 gold.`

            **No duck? Write it down.** Write the explanation as comments, one above each line, then read the code under each comment: does it do what the comment says? Or type the problem out as a question to a friend. Very often you'll find the answer before you send it.

            **The compiler can help.** Some mistakes are so common that the compiler gives a warning, even though the program runs. Warnings show in yellow, so read them before you start explaining:

            - **CS0642**, Possible mistaken empty statement: a `;` straight after `if (...)`, as above.
            - **CS0162**, Unreachable code detected: a line that can never run, such as one after a `while (true)` loop with no break.
            - **CS0219**, The variable 'bonus' is assigned but its value is never used: often a value you meant to add in somewhere.
            """,
        UnderTheHood = """
            Why does explaining find bugs? Learning researchers call it the self-explanation effect: people who explain each step to themselves understand it far better than people who only read it. When you read, your brain guesses what comes next and skims whatever matches the guess. When you explain, you have to put every step into words yourself, and a step you can't put into words is a gap in your understanding, which is exactly where bugs live.

            That's also why the listener should know nothing. Someone who knows the code nods along and fills the gaps in for you. A duck can't, so you have to say everything.

            The name comes from a book for programmers, The Pragmatic Programmer, which tells of a programmer who kept a rubber duck for exactly this job. It caught on because it works, and because it's a little silly, which makes it easy to remember.

            The duck and the debugger work well together. Say what you expect a line to do, then step over it and watch. The duck catches the mistakes in your thinking, and the debugger catches the ones in the code.
            """,
        Examples =
        [
            new WorkedExample(
                "The guard who blocks and lets you pass",
                """
                int gold = 9;
                int toll = 5;
                if (gold < toll);
                {
                    Console.WriteLine("The guard blocks the bridge.");
                }
                Console.WriteLine("You cross the bridge.");
                """,
                """
                With 9 gold and a toll of 5, you can pay, so the guard should let you by. But it prints `The guard blocks the bridge.` and then `You cross the bridge.`

                Explain it to the duck: "gold is 9, toll is 5. If gold is less than the toll... 9 isn't less than 5, so the guard shouldn't block. But line 3 ends with a semicolon, so the if ends there, and the block below always runs."

                Sharpen agrees: line 3 has the yellow warning **CS0642**, Possible mistaken empty statement. Take out the `;`, and only `You cross the bridge.` is printed.

                **Try this:** change gold to 3, with the `;` gone. Now the guard blocks you, and then you cross anyway. How would you stop the crossing when you can't pay?
                """),
            new WorkedExample(
                "Explaining in comments",
                """
                // Each of the 4 guards pays 3 gold for a meal.
                int meals = 4;
                int price = 3;
                // The takings are the meals times the price.
                int takings = meals + price;
                Console.WriteLine($"Takings: {takings} gold");
                """,
                """
                It prints `Takings: 7 gold`, but 4 meals at 3 gold is 12.

                The comments are the explanation, written down. Read each one, then the line under it: "The takings are the meals times the price... meals plus price." The comment says times; the code says plus. That's the bug.

                Change `+` to `*`, and it prints `Takings: 12 gold`.

                **Try this:** add a comment and a line for a 2 gold tip from each guard, and check the code says what the comment does.
                """),
            new WorkedExample(
                "Saying what should happen first",
                """
                int defeated = 0;
                for (int wave = 1; wave <= 3; wave++)
                {
                    defeated += wave;
                }
                Console.WriteLine($"Goblins defeated: {defeated}");
                """,
                """
                Before explaining a single line, say what should happen: "There are 3 waves of 4 goblins, so 12 are defeated. It prints 6."

                Now the duck: "defeated starts at 0. The loop goes round for waves 1, 2 and 3. Each time, it adds... the wave number. Not 4." Saying the real value out loud gives it away: it adds 1, then 2, then 3.

                Change line 4 to `defeated += 4;`, and it prints `Goblins defeated: 12`.

                **Try this:** make the waves grow, 4 more goblins in each: 4, then 8, then 12. Say what should happen first, then write it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 10;
                if (gold > 50);
                {
                    gold += 100;
                }
                Console.WriteLine(gold);
                """,
                "What does it print?",
                ["110", "10", "Nothing: CS0642 stops the program", "100"],
                0,
                "The ; ends the if, so the block isn't part of it and always runs. CS0642 is only a warning, so the program runs and prints 110."),
            new PredictQuestion(
                """
                // Double the reward for a hard quest.
                int reward = 40;
                reward += 2;
                Console.WriteLine(reward);
                """,
                "Explaining line 3 to the duck, what should you say?",
                ["It adds 2 to reward, making 42, which isn't doubling", "It doubles reward, making 80", "It sets reward to 2", "It makes reward 402"],
                0,
                "+= 2 adds 2. Doubling would be reward *= 2. Saying exactly what the line does, with the numbers, shows it doesn't match the comment."),
            new PredictQuestion(
                """
                int health = 30;
                int potion = 12;
                health = potion;
                Console.WriteLine(health);
                """,
                "The potion should heal 12. What does it print?",
                ["12", "42", "30", "18"],
                0,
                "= replaces health with the potion's value. To heal, it should be health += potion, which gives 42."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The free pass",
                Prompt = """
                    Guild members get in free, and everyone else pays 5 gold. With `no` typed in, it should print:

                    ```text
                    Guild member? (yes or no)
                    The fee is 5 gold.
                    ```

                    It prints `The fee is 0 gold.` Explain each line to the duck, character by character, and fix it. The yellow warning is a clue.
                    """,
                StarterCode = """
                    Console.WriteLine("Guild member? (yes or no)");
                    string answer = Console.ReadLine() ?? "";
                    int fee = 5;
                    if (answer == "yes");
                    {
                        fee = 0;
                    }
                    Console.WriteLine($"The fee is {fee} gold.");
                    """,
                Input = ["no"],
                ExpectedOutput = "Guild member? (yes or no)\nThe fee is 5 gold.",
                MustContain = ["if ("],
                Hint = "Line 4 has warning CS0642. What does the ; at the end of it do to the if?",
                Solution = """
                    Console.WriteLine("Guild member? (yes or no)");
                    string answer = Console.ReadLine() ?? "";
                    int fee = 5;
                    if (answer == "yes")
                    {
                        fee = 0;
                    }
                    Console.WriteLine($"The fee is {fee} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Explain as you write",
                Prompt = """
                    Write a program for buying potions, with a comment above each line that says, in plain words, what it does. You have 50 gold, and you buy 3 potions at 8 gold each. Keep the gold, the potions and the price in variables, and work out what's left. It should print:

                    ```text
                    Potions: 3, gold left: 26
                    ```

                    This is the duck's method the other way round: if you can't write a line's comment, you're not sure yet what the line should do.
                    """,
                ExpectedOutput = "Potions: 3, gold left: 26",
                MustContain = ["//", "*"],
                MustNotContain = ["26"],
                Hint = "Three variables: gold, potions and price. Take potions times price off gold, then print.",
                Solution = """
                    // You start with 50 gold.
                    int gold = 50;
                    // You buy 3 potions.
                    int potions = 3;
                    // Each potion costs 8 gold.
                    int price = 8;
                    // Pay for all of them.
                    gold -= potions * price;
                    // Show what you bought and what's left.
                    Console.WriteLine($"Potions: {potions}, gold left: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Comment and code disagree",
                Prompt = """
                    A day at the market: you sell 5 pelts at 4 gold each, and pay 3 gold for the stall. It should print:

                    ```text
                    You take home 17 gold.
                    ```

                    It prints `You take home 23 gold.` Read each comment out loud, then the line under it. Where do they disagree? Fix the code.
                    """,
                StarterCode = """
                    // Sell 5 pelts at 4 gold each.
                    int pelts = 5;
                    int peltPrice = 4;
                    // The takings are the pelts times the price.
                    int takings = pelts * peltPrice;
                    // The stall costs 3 gold for the day.
                    takings += 3;
                    // Show what you take home.
                    Console.WriteLine($"You take home {takings} gold.");
                    """,
                ExpectedOutput = "You take home 17 gold.",
                MustNotContain = ["17"],
                Hint = "The stall is a cost. Does line 7 take it away, or add it?",
                Solution = """
                    // Sell 5 pelts at 4 gold each.
                    int pelts = 5;
                    int peltPrice = 4;
                    // The takings are the pelts times the price.
                    int takings = pelts * peltPrice;
                    // The stall costs 3 gold for the day.
                    takings -= 3;
                    // Show what you take home.
                    Console.WriteLine($"You take home {takings} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Trace it aloud",
                Prompt = """
                    Explain this program to the duck, line by line, with the real values, and work out what it prints:

                    ```
                    int stamina = 5;
                    int distance = 0;
                    while (stamina > 0)
                    {
                        distance += 3;
                        stamina -= 2;
                    }
                    if (distance > 10);
                    {
                        Console.WriteLine("A long way!");
                    }
                    Console.WriteLine($"Distance: {distance}");
                    ```

                    Then write a program that prints exactly what it prints, using only Console.WriteLine. It prints 2 lines, and the second is in this shape:

                    ```text
                    Distance: ?
                    ```
                    """,
                ExpectedOutput = "A long way!\nDistance: 9",
                MustContain = ["Console.WriteLine("],
                MustNotContain = ["while (", "if ("],
                Hint = "stamina goes 5, 3, 1, -1, so the loop runs 3 times. Then look very closely at the end of line 8.",
                Solution = """
                    Console.WriteLine("A long way!");
                    Console.WriteLine("Distance: 9");
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The easy line",
                Prompt = """
                    Over 3 waves you type how many goblins fell, and the program adds them up. With 4, 6 and 3 typed in, it should print:

                    ```text
                    Wave 1: how many goblins fell?
                    Wave 2: how many goblins fell?
                    Wave 3: how many goblins fell?
                    Goblins defeated: 13
                    ```

                    It prints `Goblins defeated: 14`. Explain it to the duck from the very first line: don't skip the easy ones.
                    """,
                StarterCode = """
                    int kills = 1;
                    for (int wave = 1; wave <= 3; wave++)
                    {
                        Console.WriteLine($"Wave {wave}: how many goblins fell?");
                        kills += int.Parse(Console.ReadLine() ?? "");
                    }
                    Console.WriteLine($"Goblins defeated: {kills}");
                    """,
                Input = ["4", "6", "3"],
                ExpectedOutput = "Wave 1: how many goblins fell?\nWave 2: how many goblins fell?\nWave 3: how many goblins fell?\nGoblins defeated: 13",
                MustNotContain = ["13"],
                Hint = "Before the first wave, how many goblins have fallen? What does line 1 say?",
                Solution = """
                    int kills = 0;
                    for (int wave = 1; wave <= 3; wave++)
                    {
                        Console.WriteLine($"Wave {wave}: how many goblins fell?");
                        kills += int.Parse(Console.ReadLine() ?? "");
                    }
                    Console.WriteLine($"Goblins defeated: {kills}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: ask until it's right",
                Prompt = """
                    Without looking back, write a program that asks `How many torches? (1 to 5)`. While the answer isn't a whole number from 1 to 5, it prints `Please type a whole number from 1 to 5.` and reads again. Then it prints how many you pack. Explain each part to the duck as you write it. With `seven`, `9` and `3` typed in:

                    ```text
                    How many torches? (1 to 5)
                    Please type a whole number from 1 to 5.
                    Please type a whole number from 1 to 5.
                    You pack 3 torches.
                    ```
                    """,
                Input = ["seven", "9", "3"],
                ExpectedOutput = "How many torches? (1 to 5)\nPlease type a whole number from 1 to 5.\nPlease type a whole number from 1 to 5.\nYou pack 3 torches.",
                MustContain = ["while (", "TryParse"],
                Hint = "Ask and read before the loop. The loop's condition describes a wrong answer: not a number, or too small, or too big.",
                Solution = """
                    Console.WriteLine("How many torches? (1 to 5)");
                    string text = Console.ReadLine() ?? "";
                    int torches;
                    while (!int.TryParse(text, out torches) || torches < 1 || torches > 5)
                    {
                        Console.WriteLine("Please type a whole number from 1 to 5.");
                        text = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"You pack {torches} torches.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The duck's notes",
                Prompt = """
                    Here's a program as you'd explain it to the duck: "The dragon has 90 health. Each round, Ayla hits it for 14 and Bram hits it for 9. The rounds go on while the dragon has health left. After each round, print the round and the dragon's health. When it falls, say how many rounds it took." Write it:

                    ```text
                    Round 1: dragon 67
                    Round 2: dragon 44
                    Round 3: dragon 21
                    Round 4: dragon -2
                    The dragon falls after 4 rounds.
                    ```
                    """,
                ExpectedOutput = "Round 1: dragon 67\nRound 2: dragon 44\nRound 3: dragon 21\nRound 4: dragon -2\nThe dragon falls after 4 rounds.",
                MustContain = ["while ("],
                MustNotContain = ["67"],
                Hint = "Each sentence is a line or two of code. A while loop checks the dragon's health; inside it, count the round, take off both hits, and print.",
                Solution = """
                    int dragon = 90;
                    int round = 0;
                    while (dragon > 0)
                    {
                        round++;
                        dragon -= 14;
                        dragon -= 9;
                        Console.WriteLine($"Round {round}: dragon {dragon}");
                    }
                    Console.WriteLine($"The dragon falls after {round} rounds.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e8",
                Tier = ExerciseTier.Stretch,
                Title = "The night watch",
                Prompt = """
                    Guards take 3-hour shifts, starting at hour 0, until the 12-hour night is covered. It should print:

                    ```text
                    Shift 1 starts at hour 0.
                    Shift 2 starts at hour 3.
                    Shift 3 starts at hour 6.
                    Shift 4 starts at hour 9.
                    4 shifts cover the night.
                    ```

                    It only prints `0 shifts cover the night.` Explain line 3 to the duck with the real numbers, and fix it.
                    """,
                StarterCode = """
                    int hour = 0;
                    int shift = 0;
                    while (hour > 12)
                    {
                        shift++;
                        Console.WriteLine($"Shift {shift} starts at hour {hour}.");
                        hour += 3;
                    }
                    Console.WriteLine($"{shift} shifts cover the night.");
                    """,
                ExpectedOutput = "Shift 1 starts at hour 0.\nShift 2 starts at hour 3.\nShift 3 starts at hour 6.\nShift 4 starts at hour 9.\n4 shifts cover the night.",
                MustContain = ["while ("],
                Hint = "\"While hour is more than 12...\" What's hour the first time that's checked?",
                Solution = """
                    int hour = 0;
                    int shift = 0;
                    while (hour < 12)
                    {
                        shift++;
                        Console.WriteLine($"Shift {shift} starts at hour {hour}.");
                        hour += 3;
                    }
                    Console.WriteLine($"{shift} shifts cover the night.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e9",
                Tier = ExerciseTier.Stretch,
                Title = "Explain, then answer",
                Prompt = """
                    Explain this to the duck, one trip at a time, and work out what it prints:

                    ```
                    int gold = 25;
                    for (int day = 1; day <= 3; day++)
                    {
                        if (gold >= 20)
                        {
                            gold -= 15;
                        }
                        else
                        {
                            gold += 10;
                        }
                    }
                    Console.WriteLine($"Gold: {gold}");
                    ```

                    Then write a program that prints what it prints, with one Console.WriteLine and no loop, in this shape:

                    ```text
                    Gold: ?
                    ```
                    """,
                ExpectedOutput = "Gold: 5",
                MustContain = ["Console.WriteLine("],
                MustNotContain = ["for (", "while ("],
                Hint = "Day 1: 25 is at least 20, so it spends 15. Keep going the same way, with the new gold each day.",
                Solution = """
                    Console.WriteLine("Gold: 5");
                    """,
            },
            new Exercise
            {
                Id = "1.6.5.e10",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's bill",
                Prompt = """
                    The innkeeper's notes are the comments. Explain the code under each one to the duck, and fix every line that doesn't do what its note says. There are three. With `5` and `no` typed in, it should print:

                    ```text
                    How many nights?
                    Meals too? (yes or no)
                    Your bill: 7 gold.
                    ```
                    """,
                StarterCode = """
                    // The inn: each night costs 2 gold, and a meal costs 1 more for that night.
                    Console.WriteLine("How many nights?");
                    int nights = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Meals too? (yes or no)");
                    string meals = Console.ReadLine() ?? "";
                    int bill = 0;
                    // Add up every night of the stay.
                    for (int night = 1; night < nights; night++)
                    {
                        // Each night is 2 gold.
                        bill += 2;
                        // With meals, add 1 more for the night.
                        if (meals == "yes");
                        {
                            bill += 1;
                        }
                    }
                    // Guests staying 5 nights or more get 3 gold off.
                    if (nights > 5)
                    {
                        bill -= 3;
                    }
                    Console.WriteLine($"Your bill: {bill} gold.");
                    """,
                Input = ["5", "no"],
                ExpectedOutput = "How many nights?\nMeals too? (yes or no)\nYour bill: 7 gold.",
                MustContain = ["for ("],
                Hint = "Check three things against the notes: how many nights the loop really counts, what the ; does after the meals check, and whether exactly 5 nights gets the money off.",
                Solution = """
                    // The inn: each night costs 2 gold, and a meal costs 1 more for that night.
                    Console.WriteLine("How many nights?");
                    int nights = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Meals too? (yes or no)");
                    string meals = Console.ReadLine() ?? "";
                    int bill = 0;
                    // Add up every night of the stay.
                    for (int night = 1; night <= nights; night++)
                    {
                        // Each night is 2 gold.
                        bill += 2;
                        // With meals, add 1 more for the night.
                        if (meals == "yes")
                        {
                            bill += 1;
                        }
                    }
                    // Guests staying 5 nights or more get 3 gold off.
                    if (nights >= 5)
                    {
                        bill -= 3;
                    }
                    Console.WriteLine($"Your bill: {bill} gold.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.5.d1",
                Prompt = """
                    Ayla shares her 24 arrows equally with Bram. It should print:

                    ```text
                    Each gets 12 arrows.
                    ```

                    It prints `Each gets 48 arrows.` Explain line 3 to the duck, with the numbers, and fix it.
                    """,
                BrokenCode = """
                    // Ayla shares her 24 arrows equally with Bram.
                    int arrows = 24;
                    int each = arrows * 2;
                    Console.WriteLine($"Each gets {each} arrows.");
                    """,
                ExpectedOutput = "Each gets 12 arrows.",
                Hint = "\"each is arrows times 2...\" Is sharing between two people the same as times 2?",
                Solution = """
                    // Ayla shares her 24 arrows equally with Bram.
                    int arrows = 24;
                    int each = arrows / 2;
                    Console.WriteLine($"Each gets {each} arrows.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is rubber-duck debugging?",
                null,
                ["Explaining your code out loud, line by line, until you spot the mistake yourself", "Asking someone else to fix your code", "Deleting code until the bug goes away", "A tool that finds bugs for you"],
                0,
                "You explain each line, with the real values, to a listener who knows nothing. Saying it out loud makes you notice what the code really does."),
            new QuizQuestion(
                "Why doesn't the duck need to know any code?",
                null,
                ["Explaining is what finds the bug, so you do all the work", "Ducks are good at reading C#", "The compiler listens in too", "It does: always explain to a programmer instead"],
                0,
                "The point is that you put every step into words. A listener who can't fill in the gaps makes you say everything."),
            new QuizQuestion(
                "What's the first step of the method?",
                null,
                ["Say exactly what should happen, and what happens instead", "Start at the line you think is wrong", "Delete the comments", "Run the program ten times"],
                0,
                "Saying what should happen, and what does, gives you something to compare every line against."),
            new QuizQuestion(
                "What does this code do?",
                "if (gold > 50);\n{\n    Console.WriteLine(\"Rich!\");\n}",
                ["Prints Rich! whatever gold is, with warning CS0642", "Prints Rich! only when gold is over 50", "Stops with an error, so nothing runs", "Never prints anything"],
                0,
                "The ; ends the if with nothing in it. The block underneath isn't part of the if, so it always runs."),
            new QuizQuestion(
                "Why shouldn't you skip the easy lines?",
                null,
                ["The lines you're sure about are the ones you've stopped reading, so bugs hide there", "Easy lines run faster", "The compiler checks the hard lines for you", "You should: bugs are only in hard lines"],
                0,
                "A line that looks obvious gets skimmed, which is exactly how a wrong starting value or a stray character survives."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.5.c1", "What is rubber-duck debugging?", "Explaining your code out loud, line by line, to anyone or anything, until you spot the mistake yourself."),
            new RecapCard("1.6.5.c2", "What do you say before explaining any lines?", "What should happen, and what happens instead, exactly."),
            new RecapCard("1.6.5.c3", "What does warning CS0642 point at?", "A ; straight after if (...). It ends the if, so the block underneath always runs."),
            new RecapCard("1.6.5.c4", "No one to explain to?", "Write the explanation as comments above each line, then check each line against its comment."),
        ],
    };

    private static LessonContent ProjectFixTheBrokenDungeon() => new()
    {
        LessonId = "1.6.6",
        Concept = """
            **What you'll build:** a short dungeon crawl for Emberfall, the Drowned Crypt. Another builder started it and left it full of bugs. You'll write the entrance yourself, then bring in their rooms one at a time, finding and fixing the bug in each before you add the next. Everything from this unit comes into play: tracing, breakpoints, stepping, watching and the duck.

            **A sample run:** with `EMBER` typed at the riddle door, the finished crypt prints:

            ```text
            THE DROWNED CRYPT
            You wade in with 40 health and 0 gold.
            Hall of coins: you gather 20 gold.
            Dart trap: 31 health left.
            The door asks: what burns but never dies?
            The door grinds open.
            Rat nest: the rats flee after 4 rounds. Health: 19
            Shrine: you rest. Health: 34
            Chest: rubies! Gold: 56

            A rich haul!
            You leave the crypt with 34 health and 56 gold.
            ```

            **The plan:**

            1. The entrance: the hero's health and gold, and the opening lines. You write this part.
            2. The hall of coins.
            3. The dart trap.
            4. The riddle door.
            5. The rat nest.
            6. The shrine.
            7. The chest.
            8. The way out.

            From step 2, each step starts with your code from the step before, and the builder's next room added at the bottom. Their comments say what each room should do, and that's what you compare the code with. Run it, and compare the output with the step's sample. Then find the bug in the new room and fix it, without changing anything else: everything above it already works.

            **For each bug:**

            1. Say what should happen, and what happens instead.
            2. Pick a tool. Trace a short room by hand, put a breakpoint on a line you suspect, step through a decision, watch the values that come out wrong, or explain the room to the duck.
            3. Fix one thing. Then run it again, and check every line of the output, not just the one you were fixing.

            To use breakpoints, copy the step's code into the Scratchpad. When the check types `EMBER` at the door, you type it yourself.
            """,
        UnderTheHood = """
            Taking over someone else's broken program is everyday work for programmers, and the way you're doing it here is the way they do it. They don't paste everything in and hope. They bring the code in a part at a time, run it, and check that part against what it's meant to do. When something's wrong, it's almost always in the few lines just added, so the search is short.

            Before they hunt, they make the bug happen on purpose, with the input that shows it, and write down what should happen instead. A bug you can make happen every time is half found. One that only happens now and then is far harder to pin down, which is one reason every program in this course gives the same output every time it's run with the same input.

            Then they fix one thing at a time, and run it again after each fix. Two changes at once make it hard to tell which one helped, or which one broke something else. And they check the whole output after a fix, not just the line they changed, because a fix in one room can upset the next. Unit 4.4 shows how to write tests that do that checking for you, every time the code changes.
            """,
        Examples =
        [
            new WorkedExample(
                "A cellar, built a room at a time",
                """
                // The Old Cellar
                int health = 25;
                int gold = 0;
                Console.WriteLine("THE OLD CELLAR");

                // Room 1, the wine racks: three bottles, 2 gold each.
                for (int bottle = 1; bottle <= 3; bottle++)
                {
                    gold += 2;
                }
                Console.WriteLine($"Wine racks: {gold} gold.");

                // Room 2, the spider: it bites twice, 4 damage each time.
                for (int bite = 1; bite <= 2; bite++)
                {
                    health -= 4;
                }
                Console.WriteLine($"Spider: {health} health left.");
                """,
                """
                The same shape as the crypt, only smaller: the setup, then each room under a comment that says what it should do, ending with a line of output so you can check it.

                It prints `THE OLD CELLAR`, then `Wine racks: 6 gold.`, then `Spider: 17 health left.` Each room's line matches its note: three bottles of 2 is 6, and two bites of 4 take 25 down to 17.

                That last line of each room is what makes bringing rooms in one at a time work. If a room's line is wrong, the bug is in that room.

                **Try this:** add a third room, a rat that steals 1 gold, with a note, the code, and a line of output.
                """),
            new WorkedExample(
                "Bringing in a broken room",
                """
                int health = 17;
                int gold = 5;

                // Room 3, the bridge: the troll takes 5 gold if you have it. If not, you swim and lose 3 health.
                if (gold > 5)
                {
                    gold -= 5;
                    Console.WriteLine($"Bridge: you pay the troll. Gold: {gold}");
                }
                else
                {
                    health -= 3;
                    Console.WriteLine($"Bridge: you swim. Health: {health}");
                }
                """,
                """
                The note says the troll takes 5 gold if you have it. You have exactly 5, so you should pay. It prints `Bridge: you swim. Health: 14`.

                1. What should happen, and what does: "I have 5, so I pay. It says I swim."
                2. A tool: put a breakpoint on line 7, inside the first block, in the Scratchpad. It never pauses, so the if's condition was false. Move it to line 5: gold is 5, and 5 > 5 is false.
                3. Fix one thing: `gold >= 5`. Run again: `Bridge: you pay the troll. Gold: 0`.

                Notice that with 6 gold the bug would have hidden. Bugs like this live at the edge, so test with the exact amount too.

                **Try this:** set gold to 4 and run it, to check the swimming path still works after the fix.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string answer = "Moon";
                if (answer.ToUpper() == "moon")
                {
                    Console.WriteLine("Open");
                }
                else
                {
                    Console.WriteLine("Shut");
                }
                """,
                "What does it print?",
                ["Shut", "Open", "Moon", "Nothing"],
                0,
                "ToUpper turns Moon into MOON, and MOON is never equal to moon in small letters. The text it's compared with must be in the same case."),
            new PredictQuestion(
                """
                int slimes = 10;
                int health = 20;
                while (slimes > 0)
                {
                    slimes -= 5;
                    health -= 2;
                }
                Console.WriteLine(health);
                """,
                "What does it print?",
                ["16", "18", "20", "14"],
                0,
                "slimes goes 10, 5, 0: two trips. health loses 2 on each, even on the trip where the last slime falls, so it ends on 16."),
            new PredictQuestion(
                """
                // Three chests with 5 gold in each.
                int gold = 0;
                gold += 3 + 5;
                Console.WriteLine(gold);
                """,
                "What does it print, and does it match the comment?",
                ["8, which doesn't match: three chests of 5 is 15", "15, which matches", "35, which doesn't match", "8, which matches"],
                0,
                "3 + 5 is 8. Three chests of 5 gold each is 3 * 5, which is 15. Reading the comment and then the line out loud shows the mismatch."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.6.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the entrance",
                Prompt = """
                    Without looking back, start the crypt: a comment naming it, then health of 40 and gold of 0 in variables, and the opening lines, with the second one using both variables. It should print:

                    ```text
                    THE DROWNED CRYPT
                    You wade in with 40 health and 0 gold.
                    ```
                    """,
                ExpectedOutput = "THE DROWNED CRYPT\nYou wade in with 40 health and 0 gold.",
                MustContain = ["//", "{health}", "{gold}"],
                Hint = "Two int variables, then two WriteLines. The second starts with $, and has health and gold in braces.",
                Solution = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the hall of coins",
                Prompt = """
                    The builder's hall of coins is added at the bottom. Its note says five piles of 4 gold, but it prints `Hall of coins: you gather 16 gold.` It should print:

                    ```text
                    THE DROWNED CRYPT
                    You wade in with 40 health and 0 gold.
                    Hall of coins: you gather 20 gold.
                    ```

                    Trace the loop with a column for pile and one for gold, and fix it.
                    """,
                StarterCode = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile < 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");
                    """,
                ExpectedOutput = "THE DROWNED CRYPT\nYou wade in with 40 health and 0 gold.\nHall of coins: you gather 20 gold.",
                MustContain = ["for ("],
                Hint = "Write down every value pile takes. How many piles is that?",
                Solution = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the dart trap",
                Prompt = """
                    The dart trap prints `Dart trap: 40 health left.`, as if every dart missed. It should print:

                    ```text
                    THE DROWNED CRYPT
                    You wade in with 40 health and 0 gold.
                    Hall of coins: you gather 20 gold.
                    Dart trap: 31 health left.
                    ```

                    Copy it into the Scratchpad, put a breakpoint inside the dart loop, and watch health and gold at each pause. Fix it.
                    """,
                StarterCode = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");

                    // Room 2, the dart trap: three darts, 3 damage each.
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        gold -= 3;
                    }
                    Console.WriteLine($"Dart trap: {health} health left.");
                    """,
                ExpectedOutput = "THE DROWNED CRYPT\nYou wade in with 40 health and 0 gold.\nHall of coins: you gather 20 gold.\nDart trap: 31 health left.",
                Hint = "Which variable drops by 3 at each pause? Which one should?",
                Solution = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");

                    // Room 2, the dart trap: three darts, 3 damage each.
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health -= 3;
                    }
                    Console.WriteLine($"Dart trap: {health} health left.");
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the riddle door",
                Prompt = """
                    From this step on, the check types `EMBER` at the door. That's the right answer, but the door says `The door groans and takes 5 gold.` It should print:

                    ```text
                    THE DROWNED CRYPT
                    You wade in with 40 health and 0 gold.
                    Hall of coins: you gather 20 gold.
                    Dart trap: 31 health left.
                    The door asks: what burns but never dies?
                    The door grinds open.
                    ```

                    Put a breakpoint on the line that prints `The door grinds open.`: does it ever pause? Then pause on the if, and work out what `answer.ToLower()` gives. Fix it.
                    """,
                StarterCode = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");

                    // Room 2, the dart trap: three darts, 3 damage each.
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health -= 3;
                    }
                    Console.WriteLine($"Dart trap: {health} health left.");

                    // Room 3, the riddle door: the answer is ember, in any capitals. A wrong answer costs 5 gold.
                    Console.WriteLine("The door asks: what burns but never dies?");
                    string answer = Console.ReadLine() ?? "";
                    if (answer.ToLower() == "Ember")
                    {
                        Console.WriteLine("The door grinds open.");
                    }
                    else
                    {
                        gold -= 5;
                        Console.WriteLine("The door groans and takes 5 gold.");
                    }
                    """,
                Input = ["EMBER"],
                ExpectedOutput = "THE DROWNED CRYPT\nYou wade in with 40 health and 0 gold.\nHall of coins: you gather 20 gold.\nDart trap: 31 health left.\nThe door asks: what burns but never dies?\nThe door grinds open.",
                MustContain = ["ToLower()"],
                Hint = "ToLower turns EMBER into ember. Compare that, letter by letter, with the text in the condition.",
                Solution = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");

                    // Room 2, the dart trap: three darts, 3 damage each.
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health -= 3;
                    }
                    Console.WriteLine($"Dart trap: {health} health left.");

                    // Room 3, the riddle door: the answer is ember, in any capitals. A wrong answer costs 5 gold.
                    Console.WriteLine("The door asks: what burns but never dies?");
                    string answer = Console.ReadLine() ?? "";
                    if (answer.ToLower() == "ember")
                    {
                        Console.WriteLine("The door grinds open.");
                    }
                    else
                    {
                        gold -= 5;
                        Console.WriteLine("The door groans and takes 5 gold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the rat nest",
                Prompt = """
                    The rat nest prints `Health: 15`, but the note says only the rats that are left can bite. It should print:

                    ```text
                    THE DROWNED CRYPT
                    You wade in with 40 health and 0 gold.
                    Hall of coins: you gather 20 gold.
                    Dart trap: 31 health left.
                    The door asks: what burns but never dies?
                    The door grinds open.
                    Rat nest: the rats flee after 4 rounds. Health: 19
                    ```

                    Step through the last round, watching rats and health. Fix it.
                    """,
                StarterCode = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");

                    // Room 2, the dart trap: three darts, 3 damage each.
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health -= 3;
                    }
                    Console.WriteLine($"Dart trap: {health} health left.");

                    // Room 3, the riddle door: the answer is ember, in any capitals. A wrong answer costs 5 gold.
                    Console.WriteLine("The door asks: what burns but never dies?");
                    string answer = Console.ReadLine() ?? "";
                    if (answer.ToLower() == "ember")
                    {
                        Console.WriteLine("The door grinds open.");
                    }
                    else
                    {
                        gold -= 5;
                        Console.WriteLine("The door groans and takes 5 gold.");
                    }

                    // Room 4, the rat nest: you strike for 6, then any rats left bite for 4.
                    int rats = 20;
                    int rounds = 0;
                    while (rats > 0 && health > 0)
                    {
                        rounds++;
                        rats -= 6;
                        health -= 4;
                    }
                    Console.WriteLine($"Rat nest: the rats flee after {rounds} rounds. Health: {health}");
                    """,
                Input = ["EMBER"],
                ExpectedOutput = "THE DROWNED CRYPT\nYou wade in with 40 health and 0 gold.\nHall of coins: you gather 20 gold.\nDart trap: 31 health left.\nThe door asks: what burns but never dies?\nThe door grinds open.\nRat nest: the rats flee after 4 rounds. Health: 19",
                Hint = "In round 4, rats drops to -4. Should anything still bite after that?",
                Solution = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");

                    // Room 2, the dart trap: three darts, 3 damage each.
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health -= 3;
                    }
                    Console.WriteLine($"Dart trap: {health} health left.");

                    // Room 3, the riddle door: the answer is ember, in any capitals. A wrong answer costs 5 gold.
                    Console.WriteLine("The door asks: what burns but never dies?");
                    string answer = Console.ReadLine() ?? "";
                    if (answer.ToLower() == "ember")
                    {
                        Console.WriteLine("The door grinds open.");
                    }
                    else
                    {
                        gold -= 5;
                        Console.WriteLine("The door groans and takes 5 gold.");
                    }

                    // Room 4, the rat nest: you strike for 6, then any rats left bite for 4.
                    int rats = 20;
                    int rounds = 0;
                    while (rats > 0 && health > 0)
                    {
                        rounds++;
                        rats -= 6;
                        if (rats > 0)
                        {
                            health -= 4;
                        }
                    }
                    Console.WriteLine($"Rat nest: the rats flee after {rounds} rounds. Health: {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the shrine",
                Prompt = """
                    The shrine prints `Health: 40`, a full heal, but 19 and 15 make 34, which is under the limit. It should print:

                    ```text
                    THE DROWNED CRYPT
                    You wade in with 40 health and 0 gold.
                    Hall of coins: you gather 20 gold.
                    Dart trap: 31 health left.
                    The door asks: what burns but never dies?
                    The door grinds open.
                    Rat nest: the rats flee after 4 rounds. Health: 19
                    Shrine: you rest. Health: 34
                    ```

                    Explain the shrine's if to the duck, with the real numbers, and fix it.
                    """,
                StarterCode = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");

                    // Room 2, the dart trap: three darts, 3 damage each.
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health -= 3;
                    }
                    Console.WriteLine($"Dart trap: {health} health left.");

                    // Room 3, the riddle door: the answer is ember, in any capitals. A wrong answer costs 5 gold.
                    Console.WriteLine("The door asks: what burns but never dies?");
                    string answer = Console.ReadLine() ?? "";
                    if (answer.ToLower() == "ember")
                    {
                        Console.WriteLine("The door grinds open.");
                    }
                    else
                    {
                        gold -= 5;
                        Console.WriteLine("The door groans and takes 5 gold.");
                    }

                    // Room 4, the rat nest: you strike for 6, then any rats left bite for 4.
                    int rats = 20;
                    int rounds = 0;
                    while (rats > 0 && health > 0)
                    {
                        rounds++;
                        rats -= 6;
                        if (rats > 0)
                        {
                            health -= 4;
                        }
                    }
                    Console.WriteLine($"Rat nest: the rats flee after {rounds} rounds. Health: {health}");

                    // Room 5, the shrine: it heals 15, but never above 40.
                    health += 15;
                    if (health < 40)
                    {
                        health = 40;
                    }
                    Console.WriteLine($"Shrine: you rest. Health: {health}");
                    """,
                Input = ["EMBER"],
                ExpectedOutput = "THE DROWNED CRYPT\nYou wade in with 40 health and 0 gold.\nHall of coins: you gather 20 gold.\nDart trap: 31 health left.\nThe door asks: what burns but never dies?\nThe door grinds open.\nRat nest: the rats flee after 4 rounds. Health: 19\nShrine: you rest. Health: 34",
                Hint = "\"If health is less than 40, make it 40.\" Is that a limit, or a full heal?",
                Solution = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");

                    // Room 2, the dart trap: three darts, 3 damage each.
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health -= 3;
                    }
                    Console.WriteLine($"Dart trap: {health} health left.");

                    // Room 3, the riddle door: the answer is ember, in any capitals. A wrong answer costs 5 gold.
                    Console.WriteLine("The door asks: what burns but never dies?");
                    string answer = Console.ReadLine() ?? "";
                    if (answer.ToLower() == "ember")
                    {
                        Console.WriteLine("The door grinds open.");
                    }
                    else
                    {
                        gold -= 5;
                        Console.WriteLine("The door groans and takes 5 gold.");
                    }

                    // Room 4, the rat nest: you strike for 6, then any rats left bite for 4.
                    int rats = 20;
                    int rounds = 0;
                    while (rats > 0 && health > 0)
                    {
                        rounds++;
                        rats -= 6;
                        if (rats > 0)
                        {
                            health -= 4;
                        }
                    }
                    Console.WriteLine($"Rat nest: the rats flee after {rounds} rounds. Health: {health}");

                    // Room 5, the shrine: it heals 15, but never above 40.
                    health += 15;
                    if (health > 40)
                    {
                        health = 40;
                    }
                    Console.WriteLine($"Shrine: you rest. Health: {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the chest",
                Prompt = """
                    The chest prints `Chest: rubies! Gold: 35`. Read its note, then the line under it, out loud. It should print:

                    ```text
                    THE DROWNED CRYPT
                    You wade in with 40 health and 0 gold.
                    Hall of coins: you gather 20 gold.
                    Dart trap: 31 health left.
                    The door asks: what burns but never dies?
                    The door grinds open.
                    Rat nest: the rats flee after 4 rounds. Health: 19
                    Shrine: you rest. Health: 34
                    Chest: rubies! Gold: 56
                    ```

                    Fix the line.
                    """,
                StarterCode = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");

                    // Room 2, the dart trap: three darts, 3 damage each.
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health -= 3;
                    }
                    Console.WriteLine($"Dart trap: {health} health left.");

                    // Room 3, the riddle door: the answer is ember, in any capitals. A wrong answer costs 5 gold.
                    Console.WriteLine("The door asks: what burns but never dies?");
                    string answer = Console.ReadLine() ?? "";
                    if (answer.ToLower() == "ember")
                    {
                        Console.WriteLine("The door grinds open.");
                    }
                    else
                    {
                        gold -= 5;
                        Console.WriteLine("The door groans and takes 5 gold.");
                    }

                    // Room 4, the rat nest: you strike for 6, then any rats left bite for 4.
                    int rats = 20;
                    int rounds = 0;
                    while (rats > 0 && health > 0)
                    {
                        rounds++;
                        rats -= 6;
                        if (rats > 0)
                        {
                            health -= 4;
                        }
                    }
                    Console.WriteLine($"Rat nest: the rats flee after {rounds} rounds. Health: {health}");

                    // Room 5, the shrine: it heals 15, but never above 40.
                    health += 15;
                    if (health > 40)
                    {
                        health = 40;
                    }
                    Console.WriteLine($"Shrine: you rest. Health: {health}");

                    // Room 6, the chest: 3 rubies worth 12 gold each.
                    gold += 3 + 12;
                    Console.WriteLine($"Chest: rubies! Gold: {gold}");
                    """,
                Input = ["EMBER"],
                ExpectedOutput = "THE DROWNED CRYPT\nYou wade in with 40 health and 0 gold.\nHall of coins: you gather 20 gold.\nDart trap: 31 health left.\nThe door asks: what burns but never dies?\nThe door grinds open.\nRat nest: the rats flee after 4 rounds. Health: 19\nShrine: you rest. Health: 34\nChest: rubies! Gold: 56",
                MustNotContain = ["36"],
                Hint = "\"3 rubies worth 12 gold each\": is that 3 plus 12?",
                Solution = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");

                    // Room 2, the dart trap: three darts, 3 damage each.
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health -= 3;
                    }
                    Console.WriteLine($"Dart trap: {health} health left.");

                    // Room 3, the riddle door: the answer is ember, in any capitals. A wrong answer costs 5 gold.
                    Console.WriteLine("The door asks: what burns but never dies?");
                    string answer = Console.ReadLine() ?? "";
                    if (answer.ToLower() == "ember")
                    {
                        Console.WriteLine("The door grinds open.");
                    }
                    else
                    {
                        gold -= 5;
                        Console.WriteLine("The door groans and takes 5 gold.");
                    }

                    // Room 4, the rat nest: you strike for 6, then any rats left bite for 4.
                    int rats = 20;
                    int rounds = 0;
                    while (rats > 0 && health > 0)
                    {
                        rounds++;
                        rats -= 6;
                        if (rats > 0)
                        {
                            health -= 4;
                        }
                    }
                    Console.WriteLine($"Rat nest: the rats flee after {rounds} rounds. Health: {health}");

                    // Room 5, the shrine: it heals 15, but never above 40.
                    health += 15;
                    if (health > 40)
                    {
                        health = 40;
                    }
                    Console.WriteLine($"Shrine: you rest. Health: {health}");

                    // Room 6, the chest: 3 rubies worth 12 gold each.
                    gold += 3 * 12;
                    Console.WriteLine($"Chest: rubies! Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.6.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the way out",
                Prompt = """
                    The last part has two bugs. With 56 gold it says `A fair haul.`, and the last line says you leave with 56 health. Step through the decision, then check the last line against the sample run. Fix both, and the crypt is done:

                    ```text
                    THE DROWNED CRYPT
                    You wade in with 40 health and 0 gold.
                    Hall of coins: you gather 20 gold.
                    Dart trap: 31 health left.
                    The door asks: what burns but never dies?
                    The door grinds open.
                    Rat nest: the rats flee after 4 rounds. Health: 19
                    Shrine: you rest. Health: 34
                    Chest: rubies! Gold: 56

                    A rich haul!
                    You leave the crypt with 34 health and 56 gold.
                    ```
                    """,
                StarterCode = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");

                    // Room 2, the dart trap: three darts, 3 damage each.
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health -= 3;
                    }
                    Console.WriteLine($"Dart trap: {health} health left.");

                    // Room 3, the riddle door: the answer is ember, in any capitals. A wrong answer costs 5 gold.
                    Console.WriteLine("The door asks: what burns but never dies?");
                    string answer = Console.ReadLine() ?? "";
                    if (answer.ToLower() == "ember")
                    {
                        Console.WriteLine("The door grinds open.");
                    }
                    else
                    {
                        gold -= 5;
                        Console.WriteLine("The door groans and takes 5 gold.");
                    }

                    // Room 4, the rat nest: you strike for 6, then any rats left bite for 4.
                    int rats = 20;
                    int rounds = 0;
                    while (rats > 0 && health > 0)
                    {
                        rounds++;
                        rats -= 6;
                        if (rats > 0)
                        {
                            health -= 4;
                        }
                    }
                    Console.WriteLine($"Rat nest: the rats flee after {rounds} rounds. Health: {health}");

                    // Room 5, the shrine: it heals 15, but never above 40.
                    health += 15;
                    if (health > 40)
                    {
                        health = 40;
                    }
                    Console.WriteLine($"Shrine: you rest. Health: {health}");

                    // Room 6, the chest: 3 rubies worth 12 gold each.
                    gold += 3 * 12;
                    Console.WriteLine($"Chest: rubies! Gold: {gold}");

                    // The way out: 50 gold or more is a rich haul, 30 or more a fair one, and less a lean one.
                    Console.WriteLine();
                    if (gold >= 30)
                    {
                        Console.WriteLine("A fair haul.");
                    }
                    else if (gold >= 50)
                    {
                        Console.WriteLine("A rich haul!");
                    }
                    else
                    {
                        Console.WriteLine("A lean haul.");
                    }
                    Console.WriteLine($"You leave the crypt with {gold} health and {gold} gold.");
                    """,
                Input = ["EMBER"],
                ExpectedOutput = "THE DROWNED CRYPT\nYou wade in with 40 health and 0 gold.\nHall of coins: you gather 20 gold.\nDart trap: 31 health left.\nThe door asks: what burns but never dies?\nThe door grinds open.\nRat nest: the rats flee after 4 rounds. Health: 19\nShrine: you rest. Health: 34\nChest: rubies! Gold: 56\n\nA rich haul!\nYou leave the crypt with 34 health and 56 gold.",
                Hint = "56 is 30 or more, so the first check catches it before the 50 check is ever reached. And which variable belongs in front of the word health?",
                Solution = """
                    // The Drowned Crypt
                    int health = 40;
                    int gold = 0;
                    Console.WriteLine("THE DROWNED CRYPT");
                    Console.WriteLine($"You wade in with {health} health and {gold} gold.");

                    // Room 1, the hall of coins: five piles of 4 gold.
                    for (int pile = 1; pile <= 5; pile++)
                    {
                        gold += 4;
                    }
                    Console.WriteLine($"Hall of coins: you gather {gold} gold.");

                    // Room 2, the dart trap: three darts, 3 damage each.
                    for (int dart = 1; dart <= 3; dart++)
                    {
                        health -= 3;
                    }
                    Console.WriteLine($"Dart trap: {health} health left.");

                    // Room 3, the riddle door: the answer is ember, in any capitals. A wrong answer costs 5 gold.
                    Console.WriteLine("The door asks: what burns but never dies?");
                    string answer = Console.ReadLine() ?? "";
                    if (answer.ToLower() == "ember")
                    {
                        Console.WriteLine("The door grinds open.");
                    }
                    else
                    {
                        gold -= 5;
                        Console.WriteLine("The door groans and takes 5 gold.");
                    }

                    // Room 4, the rat nest: you strike for 6, then any rats left bite for 4.
                    int rats = 20;
                    int rounds = 0;
                    while (rats > 0 && health > 0)
                    {
                        rounds++;
                        rats -= 6;
                        if (rats > 0)
                        {
                            health -= 4;
                        }
                    }
                    Console.WriteLine($"Rat nest: the rats flee after {rounds} rounds. Health: {health}");

                    // Room 5, the shrine: it heals 15, but never above 40.
                    health += 15;
                    if (health > 40)
                    {
                        health = 40;
                    }
                    Console.WriteLine($"Shrine: you rest. Health: {health}");

                    // Room 6, the chest: 3 rubies worth 12 gold each.
                    gold += 3 * 12;
                    Console.WriteLine($"Chest: rubies! Gold: {gold}");

                    // The way out: 50 gold or more is a rich haul, 30 or more a fair one, and less a lean one.
                    Console.WriteLine();
                    if (gold >= 50)
                    {
                        Console.WriteLine("A rich haul!");
                    }
                    else if (gold >= 30)
                    {
                        Console.WriteLine("A fair haul.");
                    }
                    else
                    {
                        Console.WriteLine("A lean haul.");
                    }
                    Console.WriteLine($"You leave the crypt with {health} health and {gold} gold.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.6.6.d1",
                Prompt = """
                    The crypt's torch should last exactly the 4 rooms, burning 3 turns in each. It should print:

                    ```text
                    Your torch gutters out as you leave.
                    ```

                    It prints `Your torch still burns.` Read the note, then the line in the loop, out loud, and fix the line.
                    """,
                BrokenCode = """
                    // The torch starts with 12 turns, and burns 3 in each of the 4 rooms.
                    int torch = 12;
                    for (int room = 1; room <= 4; room++)
                    {
                        torch -= 2;
                    }
                    if (torch > 0)
                    {
                        Console.WriteLine("Your torch still burns.");
                    }
                    else
                    {
                        Console.WriteLine("Your torch gutters out as you leave.");
                    }
                    """,
                ExpectedOutput = "Your torch gutters out as you leave.",
                Hint = "The note says 3 turns a room. How many does line 5 burn?",
                Solution = """
                    // The torch starts with 12 turns, and burns 3 in each of the 4 rooms.
                    int torch = 12;
                    for (int room = 1; room <= 4; room++)
                    {
                        torch -= 3;
                    }
                    if (torch > 0)
                    {
                        Console.WriteLine("Your torch still burns.");
                    }
                    else
                    {
                        Console.WriteLine("Your torch gutters out as you leave.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.6.6.d2",
                Prompt = """
                    The builder's last note was for a room of gold piles, each 4 more than the one before: 4, then 8, then 12. It won't run: the compiler reports **CS0103** on line 5, `The name 'gold' does not exist in the current context`. Fix it so it prints:

                    ```text
                    Gold: 24
                    ```
                    """,
                BrokenCode = """
                    for (int pile = 1; pile <= 3; pile++)
                    {
                        int gold = pile * 4;
                    }
                    Console.WriteLine($"Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 24",
                Hint = "gold is declared inside the loop's block, so it's gone once the loop ends, and it starts again on every trip. Declare it before the loop, and add to it inside.",
                Solution = """
                    int gold = 0;
                    for (int pile = 1; pile <= 3; pile++)
                    {
                        gold += pile * 4;
                    }
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why bring the builder's rooms in one at a time?",
                null,
                ["So each bug is in the few lines just added, and quick to find", "Because C# can only run one room at a time", "To make the program shorter", "So the compiler skips the older rooms"],
                0,
                "Checking each part as it arrives keeps the search small: if the output goes wrong, the new room is where to look."),
            new QuizQuestion(
                "Before hunting a bug, what should you be able to say?",
                null,
                ["What should happen, and what happens instead", "Every variable's name", "A list of every error code", "Nothing: start stepping straight away"],
                0,
                "Knowing exactly what right looks like tells you when you've reached the line that goes wrong, and when it's fixed."),
            new QuizQuestion(
                "You've fixed a bug. What next?",
                null,
                ["Run it again and check the whole output, not just the line you changed", "Move straight on to the next room without running it", "Delete the comments", "Change something else as well, to be safe"],
                0,
                "A fix can upset something else, so check everything after each change, and change one thing at a time."),
            new QuizQuestion(
                "A note says the shrine heals 15, and the line under it says health += 5. What do you do?",
                null,
                ["Find out what the room should do, then make the code match", "Trust the code: it's what runs", "Delete the note", "Change the note to say 5"],
                0,
                "The note says what was meant; the code says what happens. When they disagree, work out what's right, and fix the one that's wrong."),
        ],
        RecapCards =
        [
            new RecapCard("1.6.6.c1", "How do you bring broken code into a program?", "A part at a time: add it, run it, compare its output with what it should be, and fix it before adding the next."),
            new RecapCard("1.6.6.c2", "What are the steps for each bug?", "Say what should happen and what does; pick a tool to find the line; fix one thing; run again and check all the output."),
            new RecapCard("1.6.6.c3", "Which tool for which bug?", "Trace short code by hand, pause with a breakpoint where values go wrong, step through decisions, watch the values that come out wrong, and explain lines to the duck."),
        ],
    };
}
