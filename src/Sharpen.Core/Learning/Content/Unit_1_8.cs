namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.8, Loops: repeating code with while, do-while, for and foreach, steering it with break and continue, and the patterns most loops follow.</summary>
internal static class Unit_1_8
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhileLoops(),
        DoWhileLoops(),
        ForLoops(),
        ForeachLoops(),
        BreakAndContinue(),
        NestedLoops(),
        LabeledBreakAndContinue(),
        AvoidingInfiniteLoops(),
        LoopPatterns(),
    ];

    private static LessonContent WhileLoops() => new()
    {
        LessonId = "1.8.1",
        Concept = """
            A **loop** runs the same code again and again. Without loops, a fight that lasts five rounds needs five copies of the same lines, and a fight that lasts an unknown number of rounds can't be written at all. Each run through a loop is called an **iteration**, or a pass.

            The simplest loop is `while`:

            ```
            while (wolfHealth > 0)
            {
                wolfHealth -= 18;
            }
            ```

            It looks like `if` (unit 1.7), with one big difference. An `if` checks its condition once. A `while` checks it, runs the body, then goes back to the top and checks it again. It keeps going until the condition is false, and then the program carries on after the closing brace.

            Picture a blacksmith at the forge. While the blade is still soft, she heats it and strikes it. She checks before every strike, and she stops the moment the blade is done. If it was already hard when she picked it up, she doesn't strike at all.

            **The rules:**

            - **The condition is checked before every pass, including the first.** If it's false straight away, the body runs zero times.
            - **The condition must be a bool.** `while (torches)` with an int is **CS0029: Cannot implicitly convert type 'int' to 'bool'**. Ask the question in full: `while (torches > 0)`.
            - **The condition is only checked at the top.** If it turns false halfway through the body, the rest of the body still runs before the next check.
            - **Something in the body must change the condition.** If nothing does, the loop never ends. Lesson 1.8.8 is all about that.
            - **Always use braces,** as with `if`. Without them, only the next statement belongs to the loop.

            **Three parts make a loop work.** Look for them in every `while` you write:

            1. **Set up** before the loop: `int round = 0;`
            2. **Test** in the condition: `while (round < 3)`
            3. **Update** inside the body: `round++;`

            **Variables and passes.** A variable declared inside the body belongs to one pass and disappears at the closing brace. To remember something from one pass to the next, like a count or a total, declare it before the loop.

            **Reading input in a loop.** `Console.ReadLine()` returns null when there's no more input. A loop that reads lines should check for null as well as for its stop word, or it can run forever once the input runs out:

            ```
            string? line = Console.ReadLine();
            while (line != null && line != "done")
            {
                // use line here
                line = Console.ReadLine();
            }
            ```

            **Common errors:**

            - **CS0029**: the condition isn't a bool, often because `=` was typed where `==` was meant.
            - **CS0165: Use of unassigned local variable**: the condition reads a variable that has no starting value yet.
            - **CS0103**: using a variable after the loop that was declared inside its body.
            - Warning **CS0642: Possible mistaken empty statement**: a stray `;` straight after `while (...)` becomes the whole body.
            """,
        UnderTheHood = """
            The processor running your program has no idea what a loop is. It only knows how to **jump**: carry on from a different instruction, either always or only when a test passes. So the compiler turns every loop into jumps.

            Roslyn, the C# compiler, rewrites a `while` loop into something like this before it makes IL:

            ```
                goto check;
            top:
                // the body
            check:
                if (condition) goto top;
            ```

            The test sits at the bottom, and the loop starts by jumping straight down to it. That way each pass costs one conditional jump back up to the top, instead of a test-and-jump at the top plus a jump back at the bottom. The first jump is also why a false condition means zero passes: the body is skipped before it ever runs.

            In the IL, `goto` becomes a branch instruction such as `br`, and `if (condition) goto top` becomes a conditional branch such as `brtrue`, or a compare-and-branch like the `bge` you met in lesson 1.4.6. When the JIT turns the IL into machine code, it can reshape loops further to make them faster.

            A variable declared inside the body normally gets one slot in the method's stack frame, and every pass reuses it. "Belongs to one pass" is a compile-time rule: definite assignment (lesson 1.3.2) insists you give the variable a value on each pass before you read it, so you can never see a leftover value from the pass before.

            One more thing happens in Sharpen. When you tap Run, Sharpen compiles a copy of your code with a tiny stop check added at the start of every loop body. That's how the Stop button can end a loop that would otherwise never finish. Your own code isn't changed, and the line numbers in errors stay the same.
            """,
        Examples =
        [
            new WorkedExample(
                "Fight until the wolf falls",
                """
                int wolfHealth = 60;
                int round = 0;

                while (wolfHealth > 0)
                {
                    round++;
                    wolfHealth -= 18;
                    Console.WriteLine($"Round {round}: the wolf has {wolfHealth} health left.");
                }

                Console.WriteLine($"The wolf falls after {round} rounds.");
                """,
                """
                The wolf starts with 60 health, and each round your sword takes 18.

                1. `while (wolfHealth > 0)` asks: is the wolf still standing? 60 > 0, so the body runs.
                2. `round++` counts the round, `wolfHealth -= 18` takes the health to 42, and the line is printed.
                3. Back to the top: 42 > 0, so round again. Then 24, then 6.
                4. On the fourth pass the health drops to -12. The body still finishes and prints -12, because the condition is only checked at the top.
                5. Now -12 > 0 is false, so the loop ends and the last line prints `The wolf falls after 4 rounds.`

                Notice the three parts: set up (`wolfHealth` and `round` before the loop), test (`wolfHealth > 0`) and update (`wolfHealth -= 18`). Change the hit to 20 and predict how many rounds the fight takes before you run it.
                """),
            new WorkedExample(
                "Drink until you're full",
                """
                int health = 70;
                int maxHealth = 100;
                int potions = 5;

                while (health < maxHealth && potions > 0)
                {
                    health = Math.Min(health + 25, maxHealth);
                    potions--;
                    Console.WriteLine($"Gulp! Health {health}, potions left {potions}.");
                }

                Console.WriteLine($"Health {health}/{maxHealth}, with {potions} potions to spare.");
                """,
                """
                This loop has two reasons to stop, joined with `&&` (lesson 1.4.7): it keeps going only while the hero is hurt **and** has a potion.

                - Pass 1: 70 < 100 and 5 > 0, so drink. `Math.Min` (lesson 1.4.9) caps the health at 100: 70 + 25 is 95. Prints `Gulp! Health 95, potions left 4.`
                - Pass 2: 95 < 100, so drink again. 95 + 25 would be 120, so `Math.Min` gives 100. Prints `Gulp! Health 100, potions left 3.`
                - Check 3: 100 < 100 is false, so the loop ends with potions to spare.

                Try `int health = 100;`. The condition is false at the very first check, so the body runs zero times and no potion is wasted. Then try `int potions = 1;` to see the other reason to stop.
                """),
            new WorkedExample(
                "Reading until done",
                """
                Console.WriteLine("Who joins the party? Type done to finish.");
                int joined = 0;
                string? name = Console.ReadLine();

                while (name != null && name != "done")
                {
                    joined++;
                    Console.WriteLine($"{name} joins the party.");
                    name = Console.ReadLine();
                }

                Console.WriteLine($"Companions: {joined}");
                """,
                """
                This is the standard shape for reading input in a loop.

                1. The first `ReadLine` happens **before** the loop, so the condition has a line to test.
                2. The condition stops on `done`, and also on null, which is what `ReadLine` returns when there's no more input.
                3. The last line of the body reads the **next** line, ready for the next check. Without it, the same name would join forever.

                Run it and type a few names, then `done`. If you type `done` straight away, the body runs zero times and it prints `Companions: 0`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int n = 1;
                while (n < 20)
                {
                    n *= 3;
                }
                Console.WriteLine(n);
                """,
                "What does this print?",
                ["27", "9", "20", "81"],
                0,
                "n goes 1, 3, 9, 27. When n is 9 the condition is still true, so the body runs once more and makes 27. Then 27 < 20 is false."),
            new PredictQuestion(
                """
                int gold = 0;
                while (gold > 0)
                {
                    Console.WriteLine("Spending...");
                    gold -= 5;
                }
                Console.WriteLine("Done");
                """,
                "What does this print?",
                ["Only Done", "Spending... once, then Done", "Spending... forever", "An error, because gold starts at 0"],
                0,
                "0 > 0 is false at the first check, so the body never runs."),
            new PredictQuestion(
                """
                int count = 3;
                while (count > 0)
                {
                    Console.Write(count + " ");
                    count--;
                }
                Console.WriteLine("Go!");
                """,
                "What does this print?",
                ["3 2 1 Go!", "3 2 1 0 Go!", "2 1 0 Go!", "Go! 3 2 1"],
                0,
                "Each pass prints count, then takes one away. When count reaches 0, 0 > 0 is false, so 0 is never printed."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Five paces",
                Prompt = "A duellist counts five paces before turning. Use a `while` loop to print `Pace 1` to `Pace 5`, each on its own line.",
                StarterCode = """
                    int pace = 1;
                    // Loop while pace is 5 or less: print it, then add 1.
                    """,
                ExpectedOutput = "Pace 1\nPace 2\nPace 3\nPace 4\nPace 5",
                MustContain = ["while ("],
                MustNotContain = ["2", "3", "4"],
                Hint = "The condition is pace <= 5. Inside the braces, print the line and then add 1 to pace, or the loop never moves on.",
                Solution = """
                    int pace = 1;
                    while (pace <= 5)
                    {
                        Console.WriteLine($"Pace {pace}");
                        pace++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e2",
                Tier = ExerciseTier.Core,
                Title = "The gate opens",
                Prompt = "Count down from 3 with a `while` loop and `count--`, printing `3`, `2` and `1` on separate lines. The last line, `The gate opens!`, is already there.",
                StarterCode = """
                    int count = 3;
                    // Count down to 1 here.
                    Console.WriteLine("The gate opens!");
                    """,
                ExpectedOutput = "3\n2\n1\nThe gate opens!",
                MustContain = ["while (", "count--"],
                MustNotContain = ["2"],
                Hint = "Keep going while count is above 0. Print count first, then take one away.",
                Solution = """
                    int count = 3;
                    while (count > 0)
                    {
                        Console.WriteLine(count);
                        count--;
                    }
                    Console.WriteLine("The gate opens!");
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Poisoned",
                Prompt = "The hero is poisoned for 3 turns and loses 6 health each turn. While `poisonTurns` is above 0, take 6 from `health`, take 1 from `poisonTurns` and print `Poison! Health 44` with the real health. After the loop, print `The poison wears off.`",
                StarterCode = """
                    int health = 50;
                    int poisonTurns = 3;
                    // Loop while the poison lasts.
                    """,
                ExpectedOutput = "Poison! Health 44\nPoison! Health 38\nPoison! Health 32\nThe poison wears off.",
                MustContain = ["while ("],
                MustNotContain = ["44", "38", "32"],
                Hint = "The body needs three statements: one for health, one for poisonTurns and the WriteLine. The last message goes after the closing brace.",
                Solution = """
                    int health = 50;
                    int poisonTurns = 3;
                    while (poisonTurns > 0)
                    {
                        health -= 6;
                        poisonTurns--;
                        Console.WriteLine($"Poison! Health {health}");
                    }
                    Console.WriteLine("The poison wears off.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e4",
                Tier = ExerciseTier.Core,
                Title = "How many rounds?",
                Prompt = "An ogre has 100 health, and each of your hits does 22 damage. Use a `while` loop to fight until its health is 0 or less, counting the rounds, so the last line prints `The ogre falls in 5 rounds.` Let the loop work the number out.",
                StarterCode = """
                    int ogreHealth = 100;
                    int hit = 22;
                    int rounds = 0;
                    // Fight until the ogre falls, counting the rounds.
                    Console.WriteLine($"The ogre falls in {rounds} rounds.");
                    """,
                ExpectedOutput = "The ogre falls in 5 rounds.",
                MustContain = ["while ("],
                MustNotContain = ["5"],
                Hint = "Loop while the ogre still has health. Each pass is one round: take the hit off and count it.",
                Solution = """
                    int ogreHealth = 100;
                    int hit = 22;
                    int rounds = 0;
                    while (ogreHealth > 0)
                    {
                        ogreHealth -= hit;
                        rounds++;
                    }
                    Console.WriteLine($"The ogre falls in {rounds} rounds.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Splitting slimes",
                Prompt = "A slime splits in two every round. Starting from 1 slime, while there are fewer than 100, count the round, double the slimes and print `Round 1: 2 slimes` and so on. Let the loop decide when to stop.",
                StarterCode = """
                    int slimes = 1;
                    int round = 0;
                    // Double the slimes each round while there are fewer than 100.
                    """,
                ExpectedOutput = "Round 1: 2 slimes\nRound 2: 4 slimes\nRound 3: 8 slimes\nRound 4: 16 slimes\nRound 5: 32 slimes\nRound 6: 64 slimes\nRound 7: 128 slimes",
                MustContain = ["while ("],
                MustNotContain = ["128", "64"],
                Hint = "The condition compares slimes with 100. In the body, count the round, double the slimes with *= 2, then print.",
                Solution = """
                    int slimes = 1;
                    int round = 0;
                    while (slimes < 100)
                    {
                        round++;
                        slimes *= 2;
                        Console.WriteLine($"Round {round}: {slimes} slimes");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Orders at the inn",
                Prompt = "The innkeeper takes orders until someone says `done`. Read lines with `Console.ReadLine()` in a `while` loop. For each order, print `Order: stew` with the real order. At the end, print how many there were, like `3 orders taken.` Stop on `done`, and also when the input runs out (null). The check types `stew`, `bread`, `cider` and `done`.",
                StarterCode = """
                    int orders = 0;
                    string? item = Console.ReadLine();
                    // Loop while item isn't null and isn't "done": count it, print it, then read the next one.
                    Console.WriteLine($"{orders} orders taken.");
                    """,
                Input = ["stew", "bread", "cider", "done"],
                ExpectedOutput = "Order: stew\nOrder: bread\nOrder: cider\n3 orders taken.",
                MustContain = ["while (", "null"],
                MustNotContain = ["\"stew", "3 orders"],
                Hint = "The first line is already read before the loop. The last statement in the body should read the next one, ready for the next check.",
                Solution = """
                    int orders = 0;
                    string? item = Console.ReadLine();
                    while (item != null && item != "done")
                    {
                        orders++;
                        Console.WriteLine($"Order: {item}");
                        item = Console.ReadLine();
                    }
                    Console.WriteLine($"{orders} orders taken.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The cursed purse",
                Prompt = "A cursed purse loses half its gold every night, with integer division. Starting with 200 gold, while the purse holds 10 gold or more, halve it and print `Night 1: 100 gold` and so on.",
                StarterCode = """
                    int gold = 200;
                    int night = 0;
                    // Halve the gold each night while there are at least 10 coins.
                    """,
                ExpectedOutput = "Night 1: 100 gold\nNight 2: 50 gold\nNight 3: 25 gold\nNight 4: 12 gold\nNight 5: 6 gold",
                MustContain = ["while ("],
                MustNotContain = ["50", "25", "12"],
                Hint = "The condition is gold >= 10. Each pass: count the night, halve the gold with /= 2, then print. 25 / 2 is 12 in integer division.",
                Solution = """
                    int gold = 200;
                    int night = 0;
                    while (gold >= 10)
                    {
                        night++;
                        gold /= 2;
                        Console.WriteLine($"Night {night}: {gold} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Level from XP",
                Prompt = """
                    Reaching level 2 takes 165 XP, and each level after that needs 10% more than the one before: `needed = needed * 11 / 10` gives 181, then 199, and so on.

                    A hero has 1000 XP. While the hero has at least `needed` XP, spend it, go up a level and work out the next `needed`. Then print `Level 5, 237/239 XP to the next level`, using your variables.
                    """,
                StarterCode = """
                    int xp = 1000;
                    int level = 1;
                    int needed = 165;
                    // Level up while xp is at least needed.
                    Console.WriteLine($"Level {level}, {xp}/{needed} XP to the next level");
                    """,
                ExpectedOutput = "Level 5, 237/239 XP to the next level",
                MustContain = ["while ("],
                MustNotContain = ["237", "239", "Level 5"],
                Hint = "Each pass has three steps: take needed off xp, add one to level, then raise needed. Spend the XP before you raise the requirement.",
                Solution = """
                    int xp = 1000;
                    int level = 1;
                    int needed = 165;
                    while (xp >= needed)
                    {
                        xp -= needed;
                        level++;
                        needed = needed * 11 / 10;
                    }
                    Console.WriteLine($"Level {level}, {xp}/{needed} XP to the next level");
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The vault's number",
                Prompt = "A vault opens to the sum of the digits of the number carved on its door, 4096. Take the digits off one at a time: `number % 10` is the last digit, and `number /= 10` drops it. Loop while `number` is above 0, then print `Digit sum: 19`.",
                StarterCode = """
                    int number = 4096;
                    int sum = 0;
                    // Add up the digits of number.
                    """,
                ExpectedOutput = "Digit sum: 19",
                MustContain = ["while (", "% 10"],
                MustNotContain = ["19"],
                Hint = "Each pass adds the last digit to sum, then drops it. 4096 becomes 409, then 40, then 4, then 0, and the loop stops.",
                Solution = """
                    int number = 4096;
                    int sum = 0;
                    while (number > 0)
                    {
                        sum += number % 10;
                        number /= 10;
                    }
                    Console.WriteLine($"Digit sum: {sum}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.1.d1",
                Prompt = "The archer should loose all three arrows: `Loose!` three times, then `Out of arrows.` Instead, only the last line prints. The loop body never runs.",
                BrokenCode = """
                    int arrows = 3;
                    while (arrows < 0)
                    {
                        Console.WriteLine("Loose!");
                        arrows--;
                    }
                    Console.WriteLine("Out of arrows.");
                    """,
                ExpectedOutput = "Loose!\nLoose!\nLoose!\nOut of arrows.",
                Hint = "Read the condition aloud with arrows set to 3. Is 3 < 0 true?",
                Solution = """
                    int arrows = 3;
                    while (arrows > 0)
                    {
                        Console.WriteLine("Loose!");
                        arrows--;
                    }
                    Console.WriteLine("Out of arrows.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.1.d2",
                Prompt = "Should print `A torch burns out.` twice, then `Darkness.` The compiler says **CS0029: Cannot implicitly convert type 'int' to 'bool'**.",
                BrokenCode = """
                    int torches = 2;
                    while (torches)
                    {
                        Console.WriteLine("A torch burns out.");
                        torches--;
                    }
                    Console.WriteLine("Darkness.");
                    """,
                ExpectedOutput = "A torch burns out.\nA torch burns out.\nDarkness.",
                Hint = "A while condition must be a yes-or-no question. What do you want to ask about torches?",
                Solution = """
                    int torches = 2;
                    while (torches > 0)
                    {
                        Console.WriteLine("A torch burns out.");
                        torches--;
                    }
                    Console.WriteLine("Darkness.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.1.d3",
                Prompt = "Should print `Step 1`, `Step 2` and `Step 3`. The compiler says **CS0165: Use of unassigned local variable 'step'**.",
                BrokenCode = """
                    int step;
                    while (step < 3)
                    {
                        step++;
                        Console.WriteLine($"Step {step}");
                    }
                    """,
                ExpectedOutput = "Step 1\nStep 2\nStep 3",
                Hint = "The condition reads step before anything has been stored in it. What should it start at?",
                Solution = """
                    int step = 0;
                    while (step < 3)
                    {
                        step++;
                        Console.WriteLine($"Step {step}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does a `while` loop check its condition?",
                null,
                ["Before every pass, including the first", "Once, before the first pass", "After every pass", "Whenever a variable in the condition changes"],
                0,
                "It checks at the top every time, so a condition that's false at the start means the body never runs."),
            new QuizQuestion(
                "How many times does the body run?",
                "int n = 10;\nwhile (n < 5)\n{\n    n++;\n}",
                ["0", "5", "1", "It never stops"],
                0,
                "10 < 5 is false at the first check, so the body is skipped."),
            new QuizQuestion(
                "What's wrong with `while (lives)` when `lives` is an int?",
                null,
                ["The condition must be a bool, so it's CS0029", "Nothing: any number above 0 counts as true", "It needs a semicolon after the brackets", "lives must be declared inside the loop"],
                0,
                "C# never treats numbers as true or false. Ask the question in full: while (lives > 0)."),
            new QuizQuestion(
                "The condition becomes false halfway through the body. What happens?",
                null,
                ["The rest of the body still runs, and the loop stops at the next check", "The loop stops on that line", "The body starts again from the top", "It's a compile error"],
                0,
                "The condition is only checked at the top. That's why the wolf example printed -12 before it stopped."),
            new QuizQuestion(
                "Why should a loop that reads lines check `line != null`?",
                null,
                ["ReadLine returns null when the input runs out, and without the check the loop could run forever", "null means the user pressed Enter without typing", "It makes the loop faster", "ReadLine never returns null, so it's only a habit"],
                0,
                "An empty line is \"\", not null. null means there's nothing more to read."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.1.c1", "What does a while loop do?", "Checks a bool condition. While it's true, it runs the body and checks again. It stops the first time the condition is false."),
            new RecapCard("1.8.1.c2", "Can a while loop's body run zero times?", "Yes. The condition is checked before the first pass, so if it's false at the start, the body never runs."),
            new RecapCard("1.8.1.c3", "What three parts make a loop work?", "Set up before the loop (int round = 0;), a test in the condition (round < 3) and an update in the body (round++;)."),
            new RecapCard("1.8.1.c4", "Why check line != null when looping over ReadLine?", "ReadLine returns null when the input runs out. Without the check, the loop may never end."),
        ],
    };

    private static LessonContent DoWhileLoops() => new()
    {
        LessonId = "1.8.2",
        Concept = """
            A **do-while** loop is a `while` loop turned upside down. It runs the body first, and checks the condition afterwards:

            ```
            do
            {
                Console.WriteLine("1) Rest  2) Shop  3) Leave");
                choice = Console.ReadLine();
            } while (choice != "3");
            ```

            Because the check comes after the body, **the body always runs at least once**. That's the whole difference. When the condition starts out true, both loops behave the same. When it starts out false, `while` runs zero times and `do-while` runs once.

            Think of a shopkeeper. She always shows you her wares first, and only then asks, "Anything else?" She doesn't ask whether you'd like to see the shop before you've seen it.

            **When to use it.** Reach for `do-while` when the first check needs something the body produces:

            - **Menus**: show the choices, read one, and repeat until the player picks Leave.
            - **Asking until the answer is valid**: ask for a number, and ask again while it's out of range.
            - **At least one round**: play a round, then ask whether to go again.

            Most loops in real code are `while`, `for` and `foreach`. `do-while` is rarer, but when the body must run once, it says so more clearly than any trick with `while`.

            **The rules:**

            - **The semicolon.** A do-while ends with `while (condition);`. Leave the `;` out and you get **CS1002: ; expected**. A plain `while` has no semicolon after its condition, so the two are easy to mix up.
            - **The condition can't see inside the body.** A variable declared inside the braces ends at the closing `}`, before the condition is checked. Using it in the condition is **CS0103**: the name doesn't exist in the current context. Declare it before `do`, and assign it inside.
            - **What the body assigns, the condition can read.** Because the body always runs first, a variable the body always assigns is ready for the condition, even with no starting value. `int pick;` before `do` is fine when every pass sets `pick`.
            - **The condition must be a bool,** as with `while`.

            **Style.** Write `} while (condition);` on the closing brace's line, so it's obvious the `while` belongs to the loop above. On a line of its own, `while (condition);` looks like a separate loop with an empty body.

            **Watch out:** don't use `do-while` when running once could be wrong. A loop that fires arrows while the quiver has some must not fire one when it's empty.

            **Common errors:**

            - **CS1002**: the `;` after the condition is missing.
            - **CS0103**: the condition uses a variable declared inside the body.
            - **CS0165**: the condition reads a variable that the body doesn't always assign, such as one set only inside an `if`.
            """,
        UnderTheHood = """
            A do-while is the simplest loop for the compiler. Roslyn rewrites it like this:

            ```
            top:
                // the body
            check:
                if (condition) goto top;
            ```

            Compare it with `while` in lesson 1.8.1, which starts with a jump down to the test. A do-while has no first jump: the body is simply first in line. Apart from that, the two loops compile to the same shape, with the test at the bottom and one conditional jump back up per pass.

            The compiler's **definite assignment** analysis (lesson 1.3.2) follows the same path. At the condition of a do-while, the body has certainly run, so anything the body always assigns counts as assigned. At the top of a `while` loop, nothing in the body has happened yet, so the same code would be CS0165. That's why "ask until valid" reads so naturally as a do-while:

            ```
            int pick;
            do
            {
                int.TryParse(Console.ReadLine(), out pick);
            } while (pick < 1 || pick > 3);
            ```

            `int.TryParse` (lesson 1.5.3) always assigns its `out` variable, to the number, or to 0 when the text isn't one. So `pick` has a value by the time the condition reads it.

            Scope is a separate rule from definite assignment. The body is a block, and a block's variables end at its `}`. The condition sits outside that block, so it can't see them, even though it runs straight after them.

            One detail for later: `continue` (lesson 1.8.5) in a do-while jumps to the `check:` label, not to `top:`. The condition still runs, so `continue` can end the loop.
            """,
        Examples =
        [
            new WorkedExample(
                "A menu that shows at least once",
                """
                string? choice;
                do
                {
                    Console.WriteLine("1) Rest  2) Shop  3) Leave");
                    choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Console.WriteLine("You rest by the fire.");
                    }
                    else if (choice == "2")
                    {
                        Console.WriteLine("The shop is closed for the night.");
                    }
                } while (choice != "3" && choice != null);

                Console.WriteLine("You leave the inn.");
                """,
                """
                The menu has to appear before there's a choice to check, so the body comes first.

                - `string? choice;` is declared before `do`, so the condition can see it. It has no value yet, and that's fine: every pass assigns it before the condition reads it.
                - Inside, the menu prints, a line is read, and the `if` chain (unit 1.7) acts on it.
                - `} while (choice != "3" && choice != null);` goes round again unless the player chose Leave or the input ran out.

                Run it and type 1, then 2, then 3. Then move the `string? choice;` line inside the braces and read the CS0103 errors.
                """),
            new WorkedExample(
                "Once, even when the condition is false",
                """
                int arrows = 0;

                while (arrows > 0)
                {
                    Console.WriteLine("while: you loose an arrow");
                    arrows--;
                }

                do
                {
                    Console.WriteLine("do-while: you loose an arrow");
                    arrows--;
                } while (arrows > 0);

                Console.WriteLine($"Arrows: {arrows}");
                """,
                """
                Both loops have the same body and the same condition, and the quiver is empty.

                - The `while` checks first: 0 > 0 is false, so it prints nothing.
                - The `do-while` runs the body first, so it prints `do-while: you loose an arrow` and takes arrows to -1. Only then does it check, and stop.

                The last line prints `Arrows: -1`: the archer fired an arrow that didn't exist. A do-while is right when running once is always correct, and wrong when it isn't. Set `arrows` to 2 and both loops print the same number of lines.
                """),
            new WorkedExample(
                "Sharpen the blade",
                """
                int sharpness = 40;
                int strokes = 0;

                do
                {
                    sharpness += 15;
                    strokes++;
                } while (sharpness < 100);

                Console.WriteLine($"Sharp after {strokes} strokes: {sharpness}");
                """,
                """
                Every blade gets at least one stroke of the whetstone, so this is a natural do-while.

                - Pass 1: 40 becomes 55. 55 < 100, so again.
                - Passes 2 and 3: 70, then 85. Both are below 100.
                - Pass 4: 100. Now 100 < 100 is false, and the loop ends.

                It prints `Sharp after 4 strokes: 100`. Start `sharpness` at 120 instead: a `while` would give 0 strokes, but this loop still gives one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int n = 10;
                do
                {
                    Console.WriteLine(n);
                    n++;
                } while (n < 5);
                """,
                "What does this print?",
                ["10", "Nothing", "10 and 11", "An error, because 10 is already more than 5"],
                0,
                "The body runs once before the first check. Then 11 < 5 is false, so it stops."),
            new PredictQuestion(
                """
                int x = 1;
                do
                {
                    x *= 2;
                } while (x < 10);
                Console.WriteLine(x);
                """,
                "What does this print?",
                ["16", "8", "10", "32"],
                0,
                "x goes 2, 4, 8, 16. At 8 the condition is still true, so it doubles once more to 16, and 16 < 10 is false."),
            new PredictQuestion(
                """
                do
                {
                    Console.WriteLine("Hi");
                } while (false)
                """,
                "What happens?",
                ["Error CS1002: ; expected", "It prints Hi", "It prints nothing", "It prints Hi forever"],
                0,
                "A do-while must end with a semicolon after its condition. Add it and the program prints Hi once."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Three swings",
                Prompt = "Use a `do-while` loop to print `Swing 1`, `Swing 2` and `Swing 3`. End the loop with `} while (...);`.",
                StarterCode = """
                    int swing = 1;
                    // Print the swings with a do-while loop.
                    """,
                ExpectedOutput = "Swing 1\nSwing 2\nSwing 3",
                MustContain = ["do", "} while ("],
                MustNotContain = ["Swing 2", "Swing 3"],
                Hint = "The body prints and adds 1 to swing. The condition at the bottom decides whether to go round again.",
                Solution = """
                    int swing = 1;
                    do
                    {
                        Console.WriteLine($"Swing {swing}");
                        swing++;
                    } while (swing <= 3);
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Echo the commands",
                Prompt = "Read commands with a `do-while` loop. Each pass, read a line and print it after `> `, like `> north`. Stop once `quit` has been printed, or when the input runs out (null). The check types `north`, `look` and `quit`.",
                StarterCode = """
                    string? command;
                    // Read and echo commands until "quit".
                    """,
                Input = ["north", "look", "quit"],
                ExpectedOutput = "> north\n> look\n> quit",
                MustContain = ["do", "} while (", "Console.ReadLine()"],
                MustNotContain = ["\"north", "\"look"],
                Hint = "command is declared before do, so the condition can see it. Assign it inside the body, print it, then test it at the bottom.",
                Solution = """
                    string? command;
                    do
                    {
                        command = Console.ReadLine();
                        Console.WriteLine($"> {command}");
                    } while (command != "quit" && command != null);
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Fill the quiver",
                Prompt = "The quiver holds 7 arrows, and each trip to the fletcher adds 5. Use a `do-while` loop to make trips until there are at least 20 arrows, counting the trips. The last line, already written, then prints `Trips: 3, arrows: 22`.",
                StarterCode = """
                    int arrows = 7;
                    int trips = 0;
                    // Visit the fletcher until there are at least 20 arrows.
                    Console.WriteLine($"Trips: {trips}, arrows: {arrows}");
                    """,
                ExpectedOutput = "Trips: 3, arrows: 22",
                MustContain = ["do", "} while ("],
                MustNotContain = ["22", "Trips: 3"],
                Hint = "Each pass adds 5 arrows and counts a trip. Keep going while arrows is below 20.",
                Solution = """
                    int arrows = 7;
                    int trips = 0;
                    do
                    {
                        arrows += 5;
                        trips++;
                    } while (arrows < 20);
                    Console.WriteLine($"Trips: {trips}, arrows: {arrows}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Pick a companion",
                Prompt = "Print `Pick a companion (1-3):` and read a number with `int.TryParse`. Keep asking while the number is below 1 or above 3. Then print `Companion 2 joins you.` using the number. The check types `7`, `0` and `2`.",
                StarterCode = """
                    int pick;
                    // Ask, read, and repeat while pick is out of range.
                    Console.WriteLine($"Companion {pick} joins you.");
                    """,
                Input = ["7", "0", "2"],
                ExpectedOutput = "Pick a companion (1-3):\nPick a companion (1-3):\nPick a companion (1-3):\nCompanion 2 joins you.",
                MustContain = ["do", "} while (", "TryParse"],
                MustNotContain = ["Companion 2", "\"2"],
                Hint = "int.TryParse(Console.ReadLine(), out pick) sets pick to the number, or to 0 if the line isn't one. The range check goes at the bottom, joined with ||.",
                Solution = """
                    int pick;
                    do
                    {
                        Console.WriteLine("Pick a companion (1-3):");
                        int.TryParse(Console.ReadLine(), out pick);
                    } while (pick < 1 || pick > 3);
                    Console.WriteLine($"Companion {pick} joins you.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Guess the rune",
                Prompt = "The secret rune number is 7. In a `do-while` loop, read a guess with `int.TryParse` and count it. Print `Higher!` when the guess is too low and `Lower!` when it's too high, and keep going until it's right. Then print `Correct in 3 guesses!` using the count. The check types `3`, `9` and `7`.",
                StarterCode = """
                    int secret = 7;
                    int guesses = 0;
                    int guess;
                    // Read guesses until one matches secret.
                    """,
                Input = ["3", "9", "7"],
                ExpectedOutput = "Higher!\nLower!\nCorrect in 3 guesses!",
                MustContain = ["do", "} while ("],
                MustNotContain = ["3 guesses"],
                Hint = "Inside the loop: read, count, then an if and else if for too low and too high. A right guess prints nothing inside the loop. The condition is guess != secret.",
                Solution = """
                    int secret = 7;
                    int guesses = 0;
                    int guess;
                    do
                    {
                        int.TryParse(Console.ReadLine(), out guess);
                        guesses++;
                        if (guess < secret)
                        {
                            Console.WriteLine("Higher!");
                        }
                        else if (guess > secret)
                        {
                            Console.WriteLine("Lower!");
                        }
                    } while (guess != secret);
                    Console.WriteLine($"Correct in {guesses} guesses!");
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Echoes in the cave",
                Prompt = "You shout into a cave at volume 80, and each echo comes back at half the volume. In a `do-while` loop, print `Echo at 80`, then halve the volume, and repeat while the volume is above 5.",
                StarterCode = """
                    int volume = 80;
                    // Print the echoes.
                    """,
                ExpectedOutput = "Echo at 80\nEcho at 40\nEcho at 20\nEcho at 10",
                MustContain = ["do", "} while ("],
                MustNotContain = ["40", "20"],
                Hint = "Print first, then halve with /= 2. After the 10 echo, the volume becomes 5, and 5 > 5 is false.",
                Solution = """
                    int volume = 80;
                    do
                    {
                        Console.WriteLine($"Echo at {volume}");
                        volume /= 2;
                    } while (volume > 5);
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count the chests",
                Prompt = "Add up the gold from a row of chests. In a `do-while` loop, read a number with `int.TryParse` and add it to `total`, stopping after a `0`. The last line, already written, then prints `Total gold: 50`. The check types `12`, `30`, `8` and `0`.",
                StarterCode = """
                    int total = 0;
                    int gold;
                    // Read chests and add them up until a 0.
                    Console.WriteLine($"Total gold: {total}");
                    """,
                Input = ["12", "30", "8", "0"],
                ExpectedOutput = "Total gold: 50",
                MustContain = ["do", "} while ("],
                MustNotContain = ["50"],
                Hint = "Read into gold, add it to total, and loop while gold isn't 0. Adding the final 0 does no harm.",
                Solution = """
                    int total = 0;
                    int gold;
                    do
                    {
                        int.TryParse(Console.ReadLine(), out gold);
                        total += gold;
                    } while (gold != 0);
                    Console.WriteLine($"Total gold: {total}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Pick the lock",
                Prompt = """
                    The lock's pin is 4 and you have 3 lockpicks. In a `do-while` loop, read a guess with `int.TryParse`. A guess that's too low prints `Too low. A pick snaps.`, one that's too high prints `Too high. A pick snaps.`, and each wrong guess costs a pick. Keep going while the guess is wrong and you have picks left.

                    Afterwards, print `The lock clicks open. Picks left: 1` (with the real number) if the guess was right, or `Your last pick snaps. The lock holds.` if not. The check types `2`, `6` and `4`.
                    """,
                StarterCode = """
                    int pin = 4;
                    int picks = 3;
                    int guess;
                    // Try the lock until it opens or the picks run out.
                    """,
                Input = ["2", "6", "4"],
                ExpectedOutput = "Too low. A pick snaps.\nToo high. A pick snaps.\nThe lock clicks open. Picks left: 1",
                MustContain = ["do", "} while ("],
                MustNotContain = ["Picks left: 1"],
                Hint = "The loop's condition needs two parts joined with &&. After the loop, guess == pin tells you which ending to print.",
                Solution = """
                    int pin = 4;
                    int picks = 3;
                    int guess;
                    do
                    {
                        int.TryParse(Console.ReadLine(), out guess);
                        if (guess < pin)
                        {
                            Console.WriteLine("Too low. A pick snaps.");
                            picks--;
                        }
                        else if (guess > pin)
                        {
                            Console.WriteLine("Too high. A pick snaps.");
                            picks--;
                        }
                    } while (guess != pin && picks > 0);

                    if (guess == pin)
                    {
                        Console.WriteLine($"The lock clicks open. Picks left: {picks}");
                    }
                    else
                    {
                        Console.WriteLine("Your last pick snaps. The lock holds.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.2.d1",
                Prompt = "Should print `Dong!` three times, then `Silence.` The compiler says **CS1002: ; expected**.",
                BrokenCode = """
                    int bells = 3;
                    do
                    {
                        Console.WriteLine("Dong!");
                        bells--;
                    } while (bells > 0)
                    Console.WriteLine("Silence.");
                    """,
                ExpectedOutput = "Dong!\nDong!\nDong!\nSilence.",
                Hint = "A do-while is one statement, and it ends after its condition.",
                Solution = """
                    int bells = 3;
                    do
                    {
                        Console.WriteLine("Dong!");
                        bells--;
                    } while (bells > 0);
                    Console.WriteLine("Silence.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.2.d2",
                Prompt = "Should print `You said no.` and then `You said yes.` The compiler says **CS0103: The name 'answer' does not exist in the current context**. The check types `no`, then `yes`.",
                BrokenCode = """
                    do
                    {
                        string? answer = Console.ReadLine();
                        Console.WriteLine($"You said {answer}.");
                    } while (answer != "yes");
                    """,
                Input = ["no", "yes"],
                ExpectedOutput = "You said no.\nYou said yes.",
                Hint = "answer ends at the body's closing brace, and the condition comes after it. Declare it before do, and only assign it inside.",
                Solution = """
                    string? answer;
                    do
                    {
                        answer = Console.ReadLine();
                        Console.WriteLine($"You said {answer}.");
                    } while (answer != "yes" && answer != null);
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.2.d3",
                Prompt = "The quiver is empty, so this should only print `Your quiver is empty.` Instead, the archer first looses an arrow that isn't there.",
                BrokenCode = """
                    int arrows = 0;
                    do
                    {
                        Console.WriteLine("You loose an arrow.");
                        arrows--;
                    } while (arrows > 0);
                    Console.WriteLine("Your quiver is empty.");
                    """,
                ExpectedOutput = "Your quiver is empty.",
                Hint = "A do-while always runs once. Which loop checks before it runs the body?",
                Solution = """
                    int arrows = 0;
                    while (arrows > 0)
                    {
                        Console.WriteLine("You loose an arrow.");
                        arrows--;
                    }
                    Console.WriteLine("Your quiver is empty.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the difference between `while` and `do-while`?",
                null,
                ["do-while checks after the body, so the body always runs at least once", "do-while checks before the body, so it can run zero times", "do-while can't use && or || in its condition", "while always runs its body at least once"],
                0,
                "That's the only difference. When the condition starts out true, the two loops behave the same."),
            new QuizQuestion(
                "Which loop needs a semicolon straight after its condition?",
                null,
                ["do { ... } while (x);", "while (x) { ... }", "Both of them", "Neither of them"],
                0,
                "A do-while ends with its condition, so it needs a ; there. After a plain while (x), a ; would become an empty body."),
            new QuizQuestion(
                "Why doesn't this compile?",
                "do\n{\n    int roll = 4;\n} while (roll < 6);",
                ["roll ends at the body's closing brace, so the condition can't see it: CS0103", "roll needs to be a double", "The semicolon is in the wrong place", "A do-while condition can't use <"],
                0,
                "Declare roll before do and assign it inside the body."),
            new QuizQuestion(
                "Which job suits `do-while` best?",
                null,
                ["Showing a menu, then asking again until the player picks Leave", "Counting from 1 to 10", "Going through each letter of a word", "Firing arrows only while the quiver has some"],
                0,
                "The menu must appear before there's a choice to check, so the body has to run first."),
            new QuizQuestion(
                "With `int arrows = 0;`, how many times does `do { arrows--; } while (arrows > 0);` run its body?",
                null,
                ["Once", "Zero times", "It never stops", "It doesn't compile"],
                0,
                "The body runs before the first check, taking arrows to -1. Then -1 > 0 is false."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.2.c1", "How is do-while different from while?", "It runs the body first and checks the condition afterwards, so the body always runs at least once."),
            new RecapCard("1.8.2.c2", "How does a do-while end?", "With } while (condition); and the semicolon is required. Leaving it out is CS1002."),
            new RecapCard("1.8.2.c3", "Where do you declare a variable that a do-while's condition reads?", "Before the do. Variables declared inside the body end at its closing brace, so the condition can't see them (CS0103)."),
            new RecapCard("1.8.2.c4", "When is do-while the right loop?", "When the body must run once before there's anything to check: menus, asking until an answer is valid, play-again loops."),
        ],
    };

    private static LessonContent ForLoops() => new()
    {
        LessonId = "1.8.3",
        Concept = """
            Most loops count: round 1 to 5, each letter of a name, every level from 2 to 10. A `while` loop can count, but its three parts end up scattered: the set-up above the loop, the test at the top and the update somewhere in the body. The **for** loop puts all three on one line:

            ```
            for (int round = 1; round <= 3; round++)
            {
                Console.WriteLine($"Round {round}");
            }
            ```

            The brackets hold three parts, separated by **semicolons**:

            1. The **initializer**, `int round = 1`, runs once, before anything else.
            2. The **condition**, `round <= 3`, is checked before every pass, just like `while`.
            3. The **iterator**, `round++`, runs after every pass, before the next check.

            So the order is: initializer, check, body, iterator, check, body, iterator, check... until the check is false.

            Think of a lap counter at a running track. It starts at lap 1, the race goes on while the lap is 10 or less, and after each lap it clicks on by one. Everything about the counting is on one device, where you can see it at a glance.

            **Counting in other ways.** Any of the three parts can change:

            - **Down**: `for (int i = 10; i >= 1; i--)`
            - **In steps**: `for (int gold = 0; gold <= 100; gold += 25)`
            - **Through a string**: `for (int i = 0; i < name.Length; i++)` visits every index, from 0 to `name.Length - 1`.

            The name `i` (for index) is the tradition for a plain counter. When the number means something, give it a name, like `round` or `level`.

            **Off-by-one errors.** The most common loop bug is one pass too many or too few. Starting at 1 with `<= 5` gives five passes, and so does starting at 0 with `< 5`, but starting at 1 with `< 5` gives only four. When you index a string, use `<` with `Length`: `i <= name.Length` reaches an index past the end and crashes with an **IndexOutOfRangeException**.

            **Scope.** A variable declared in the initializer exists only inside the `for` statement: its condition, iterator and body. Using `round` after the loop is **CS0103**. Two loops one after the other can each declare their own `i`. If you need the final value after the loop, declare the variable before it.

            **More than one variable.** The initializer can declare several variables of the same type, and the iterator can do several things, separated by commas: `for (int left = 0, right = 9; left < right; left++, right--)`.

            **Leaving parts out.** All three parts are optional. A missing condition counts as true, so `for (;;)` runs forever unless something inside stops it (lesson 1.8.5).

            **for or while?** They can do the same jobs. Use `for` when you're counting through a known range, and `while` when you're waiting for something to happen, like a monster falling or the player typing `quit`.

            **Common errors:**

            - **CS0103**: using the loop variable after the loop.
            - **IndexOutOfRangeException** while it runs: `<=` where `<` was needed.
            - Commas where the semicolons belong, as in `for (int i = 0, i < 5, i++)`. The parser can't make sense of it, and the errors it reports can be confusing.
            - Warning **CS0642: Possible mistaken empty statement**: a stray `;` after the closing bracket becomes the whole body.
            """,
        UnderTheHood = """
            A `for` loop is a `while` loop with its parts gathered up. Roslyn rewrites it into something like this:

            ```
            {
                initializer;
                goto check;
            top:
                // the body
            next:
                iterator;
            check:
                if (condition) goto top;
            }
            ```

            Three things fall out of this shape:

            - **The outer braces give the loop variable its scope.** The initializer's variable lives in that hidden block, so it ends with the loop.
            - **The iterator has its own label.** When you meet `continue` in lesson 1.8.5, it jumps to `next:`, so the iterator still runs. In a `while` loop, `continue` jumps straight to the check, and an update written at the end of the body is skipped.
            - **A missing condition is simply left out,** which leaves an unconditional jump back to the top. That's why `for (;;)` loops forever.

            Written as a `for` or as the matching `while`, a counting loop compiles to almost exactly the same IL. Choose whichever reads better: there's no speed difference.

            Strings and arrays (unit 1.11) check every index you use. Reading `name[i]` first checks that `i` is between 0 and `Length - 1`, and throws an IndexOutOfRangeException if it isn't. The JIT can recognise the classic shape `for (int i = 0; i < array.Length; i++)` and drop that check for `array[i]`, because the loop's condition already guarantees it. Writing loops the standard way gives it the best chance to do that.
            """,
        Examples =
        [
            new WorkedExample(
                "Three rounds of training",
                """
                for (int round = 1; round <= 3; round++)
                {
                    Console.WriteLine($"Training round {round}");
                }
                Console.WriteLine("Training done.");
                """,
                """
                Follow the order the parts run in:

                1. `int round = 1` runs once.
                2. `round <= 3`: 1 <= 3, so the body prints `Training round 1`.
                3. `round++` makes round 2. The check passes, and the body prints round 2.
                4. The same again for round 3.
                5. `round++` makes round 4, and 4 <= 3 is false, so the loop ends and `Training done.` prints.

                The body ran three times, but the check ran four times: the last check is the one that ends the loop. Try changing `<=` to `<` and count the rounds.
                """),
            new WorkedExample(
                "Counting down and counting in steps",
                """
                for (int i = 5; i >= 1; i--)
                {
                    Console.Write($"{i} ");
                }
                Console.WriteLine("Charge!");

                for (int gold = 0; gold <= 100; gold += 25)
                {
                    Console.Write($"{gold} ");
                }
                Console.WriteLine();
                """,
                """
                Two loops, each changing a different part.

                - The first starts high, keeps going while `i >= 1`, and takes one away each pass. It prints `5 4 3 2 1 Charge!` on one line, because `Console.Write` doesn't end the line.
                - The second moves on by 25 each pass with `gold += 25`, printing `0 25 50 75 100`.

                Both loops declare their own variable, so there's no clash, and neither `i` nor `gold` exists after its loop. Try a step of 30 in the second loop and see where it stops.
                """),
            new WorkedExample(
                "Every letter, by index",
                """
                string spell = "Ember";
                for (int i = 0; i < spell.Length; i++)
                {
                    Console.WriteLine($"{i}: {spell[i]}");
                }
                """,
                """
                Indexes start at 0 (lesson 1.3.8), so a five-letter word has indexes 0 to 4.

                - `i < spell.Length` keeps `i` below 5, so the last pass reads `spell[4]`, the `r`.
                - The output pairs each index with its letter: `0: E`, `1: m`, `2: b`, `3: e`, `4: r`.

                Change `<` to `<=` and run it. The loop tries `spell[5]`, which doesn't exist, and the program crashes with an IndexOutOfRangeException after printing the five letters.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                for (int i = 0; i < 4; i++)
                {
                    Console.Write(i);
                }
                Console.WriteLine();
                """,
                "What does this print?",
                ["0123", "1234", "01234", "123"],
                0,
                "i starts at 0 and the last pass is i = 3, because 4 < 4 is false."),
            new PredictQuestion(
                """
                for (int i = 10; i > 0; i -= 3)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
                """,
                "What does this print?",
                ["10 7 4 1", "10 7 4", "10 7 4 1 -2", "7 4 1"],
                0,
                "After 1 comes -2, and -2 > 0 is false, so -2 is never printed."),
            new PredictQuestion(
                """
                int total = 0;
                for (int i = 1; i <= 4; i++)
                {
                    total += i;
                }
                Console.WriteLine(total);
                """,
                "What does this print?",
                ["10", "4", "6", "15"],
                0,
                "1 + 2 + 3 + 4 is 10. With i < 4 it would have been 6."),
            new PredictQuestion(
                """
                for (int i = 0; i < 3; i++)
                {
                }
                Console.WriteLine(i);
                """,
                "What happens?",
                ["Error CS0103: i doesn't exist after the loop", "It prints 3", "It prints 2", "It prints 0"],
                0,
                "i belongs to the for statement. Declare it before the loop if you need it afterwards."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Laps of the yard",
                Prompt = "Use a `for` loop to print `Lap 1` to `Lap 4`, each on its own line.",
                StarterCode = """
                    // Print Lap 1 to Lap 4 with a for loop.
                    """,
                ExpectedOutput = "Lap 1\nLap 2\nLap 3\nLap 4",
                MustContain = ["for ("],
                MustNotContain = ["Lap 2", "Lap 3"],
                Hint = "Start the counter at 1, keep going while it's 4 or less, and add 1 after each pass.",
                Solution = """
                    for (int lap = 1; lap <= 4; lap++)
                    {
                        Console.WriteLine($"Lap {lap}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Ready the catapult",
                Prompt = "Use a `for` loop that counts down with `--` to print `5`, `4`, `3`, `2` and `1` on separate lines, then print `Fire!`.",
                StarterCode = """
                    // Count down from 5 to 1, then print Fire!
                    """,
                ExpectedOutput = "5\n4\n3\n2\n1\nFire!",
                MustContain = ["for (", "--"],
                MustNotContain = ["4", "3", "2"],
                Hint = "Start at 5, keep going while the counter is at least 1, and take 1 away after each pass. Fire! goes after the loop.",
                Solution = """
                    for (int i = 5; i >= 1; i--)
                    {
                        Console.WriteLine(i);
                    }
                    Console.WriteLine("Fire!");
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Floors of the tower",
                Prompt = "The tower's floors are numbered in tens. Use a `for` loop that moves on with `+= 10` to print `Floor 10`, `Floor 20` and so on, up to `Floor 50`.",
                StarterCode = """
                    // Print the floors from 10 to 50.
                    """,
                ExpectedOutput = "Floor 10\nFloor 20\nFloor 30\nFloor 40\nFloor 50",
                MustContain = ["for (", "+= 10"],
                MustNotContain = ["20", "30", "40"],
                Hint = "Start the counter at 10, not 1, and stop after 50.",
                Solution = """
                    for (int floor = 10; floor <= 50; floor += 10)
                    {
                        Console.WriteLine($"Floor {floor}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Spell it out",
                Prompt = "Print each letter of `spell` on its own line with a `for` loop. Use `i` as the index, `spell.Length` in the condition and `spell[i]` to read each letter.",
                StarterCode = """
                    string spell = "Frost";
                    // Print each letter on its own line.
                    """,
                ExpectedOutput = "F\nr\no\ns\nt",
                MustContain = ["for (", "spell.Length", "spell[i]"],
                MustNotContain = ["WriteLine(\"", "'F'"],
                Hint = "Indexes run from 0 to spell.Length - 1, so the condition uses <.",
                Solution = """
                    string spell = "Frost";
                    for (int i = 0; i < spell.Length; i++)
                    {
                        Console.WriteLine(spell[i]);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The XP table",
                Prompt = "Reaching level 2 takes 165 XP, and each level needs 10% more than the one before. Use a `for` loop over `level` from 2 to 6. Each pass, print `Level 2: 165 XP` with the real numbers, then raise the requirement with `xpNeeded = xpNeeded * 11 / 10`.",
                StarterCode = """
                    int xpNeeded = 165;
                    // Print the XP needed for levels 2 to 6.
                    """,
                ExpectedOutput = "Level 2: 165 XP\nLevel 3: 181 XP\nLevel 4: 199 XP\nLevel 5: 218 XP\nLevel 6: 239 XP",
                MustContain = ["for (", "* 11 / 10"],
                MustNotContain = ["181", "199", "218", "239"],
                Hint = "The loop counts levels, and xpNeeded changes alongside it. Print first, then raise xpNeeded for the next level.",
                Solution = """
                    int xpNeeded = 165;
                    for (int level = 2; level <= 6; level++)
                    {
                        Console.WriteLine($"Level {level}: {xpNeeded} XP");
                        xpNeeded = xpNeeded * 11 / 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A bleeding wound",
                Prompt = "A bleeding wound gets worse each round: it does 3 × the round number in damage. Use a `for` loop over rounds 1 to 5 to print `Round 1: 3` and so on, adding each round's damage to `total`. After the loop, print `Total: 45` using `total`.",
                StarterCode = """
                    int total = 0;
                    // Print each round's bleed damage and add it up.
                    """,
                ExpectedOutput = "Round 1: 3\nRound 2: 6\nRound 3: 9\nRound 4: 12\nRound 5: 15\nTotal: 45",
                MustContain = ["for (", "+="],
                MustNotContain = ["45", "Round 2", "12"],
                Hint = "Work out the damage from the loop variable, add it to total, then print the round. The total line goes after the closing brace.",
                Solution = """
                    int total = 0;
                    for (int round = 1; round <= 5; round++)
                    {
                        int damage = 3 * round;
                        total += damage;
                        Console.WriteLine($"Round {round}: {damage}");
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Backwards",
                Prompt = "Print `name` backwards on one line: `llafrebmE`. Use a `for` loop that starts at `name.Length - 1` and counts down to 0 with `i--`, printing each letter with `Console.Write`. End the line with `Console.WriteLine()`.",
                StarterCode = """
                    string name = "Emberfall";
                    // Print name backwards.
                    """,
                ExpectedOutput = "llafrebmE",
                MustContain = ["for (", "name.Length - 1", "i--"],
                MustNotContain = ["llafrebmE", "Reverse"],
                Hint = "The last letter is at name.Length - 1 and the first at 0, so keep going while i >= 0.",
                Solution = """
                    string name = "Emberfall";
                    for (int i = name.Length - 1; i >= 0; i--)
                    {
                        Console.Write(name[i]);
                    }
                    Console.WriteLine();
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The rope bridge",
                Prompt = "Two builders lay the planks of a rope bridge, numbered 1 to 8. They start at opposite ends and meet in the middle. Use one `for` loop with two variables, `for (int left = 1, right = 8; ...; left++, right--)`, to print `1 and 8`, `2 and 7`, `3 and 6` and `4 and 5`. Work out the condition yourself.",
                StarterCode = """
                    // Lay the planks from both ends at once.
                    """,
                ExpectedOutput = "1 and 8\n2 and 7\n3 and 6\n4 and 5",
                MustContain = ["left++, right--"],
                MustNotContain = ["2 and 7", "3 and 6"],
                Hint = "The builders stop once they meet. What's true about left and right while they still have planks to lay?",
                Solution = """
                    for (int left = 1, right = 8; left < right; left++, right--)
                    {
                        Console.WriteLine($"{left} and {right}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e9",
                Tier = ExerciseTier.Stretch,
                Title = "The spy's note",
                Prompt = "A spy hid a word in a note: it's every third letter, starting with the first. Use a `for` loop that moves on with `i += 3` to print the hidden word, `SHIELD`, on one line.",
                StarterCode = """
                    string note = "SqrHtwIvxEkmLpzD";
                    // Print every third letter, starting at index 0.
                    """,
                ExpectedOutput = "SHIELD",
                MustContain = ["for (", "i += 3"],
                MustNotContain = ["SHIELD", "WriteLine(\"S"],
                Hint = "Start at 0, step by 3, and stop before note.Length. Use Console.Write for the letters, then Console.WriteLine() to end the line.",
                Solution = """
                    string note = "SqrHtwIvxEkmLpzD";
                    for (int i = 0; i < note.Length; i += 3)
                    {
                        Console.Write(note[i]);
                    }
                    Console.WriteLine();
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.3.d1",
                Prompt = "Should print `S`, `o` and `l` on separate lines. It prints them, then crashes with **IndexOutOfRangeException: Index was outside the bounds of the array.**",
                BrokenCode = """
                    string rune = "Sol";
                    for (int i = 0; i <= rune.Length; i++)
                    {
                        Console.WriteLine(rune[i]);
                    }
                    """,
                ExpectedOutput = "S\no\nl",
                Hint = "rune.Length is 3, so the indexes are 0, 1 and 2. What's the last value of i the loop tries?",
                Solution = """
                    string rune = "Sol";
                    for (int i = 0; i < rune.Length; i++)
                    {
                        Console.WriteLine(rune[i]);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.3.d2",
                Prompt = "The party rests for 5 nights, so this should print `Night 1` to `Night 5`. It stops at `Night 4`.",
                BrokenCode = """
                    for (int night = 1; night < 5; night++)
                    {
                        Console.WriteLine($"Night {night}");
                    }
                    """,
                ExpectedOutput = "Night 1\nNight 2\nNight 3\nNight 4\nNight 5",
                Hint = "Starting at 1, which comparison lets night reach 5?",
                Solution = """
                    for (int night = 1; night <= 5; night++)
                    {
                        Console.WriteLine($"Night {night}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.3.d3",
                Prompt = "Should print the three days on the road, then `Arrived after 3 days`. The compiler says **CS0103: The name 'day' does not exist in the current context**.",
                BrokenCode = """
                    for (int day = 1; day <= 3; day++)
                    {
                        Console.WriteLine($"Day {day} on the road");
                    }
                    Console.WriteLine($"Arrived after {day - 1} days");
                    """,
                ExpectedOutput = "Day 1 on the road\nDay 2 on the road\nDay 3 on the road\nArrived after 3 days",
                Hint = "day ends with the loop. Count the days in a variable declared before the loop instead.",
                Solution = """
                    int days = 0;
                    for (int day = 1; day <= 3; day++)
                    {
                        Console.WriteLine($"Day {day} on the road");
                        days++;
                    }
                    Console.WriteLine($"Arrived after {days} days");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In what order do the parts of `for (initializer; condition; iterator)` run?",
                null,
                ["Initializer once, then check, body, iterator, check, body, iterator... until the check is false", "Initializer, iterator, check and body, all four on every pass", "Check, initializer, body, iterator, over and over", "All three parts run before every pass of the body"],
                0,
                "The initializer runs once. The check comes before every pass, and the iterator after every pass."),
            new QuizQuestion(
                "How many times does `for (int i = 1; i < 10; i++)` run its body?",
                null,
                ["9", "10", "11", "1"],
                0,
                "i takes the values 1 to 9. Starting at 1 with < 10 is one short of ten passes: a classic off-by-one."),
            new QuizQuestion(
                "Why does `i <= name.Length` crash when the body reads `name[i]`?",
                null,
                ["The last index is Length - 1, so name[name.Length] is past the end", "Length is a method and needs brackets", "i must start at 1 for strings", "<= isn't allowed in a for loop"],
                0,
                "Indexes start at 0, so the last one is always Length - 1. Use i < name.Length."),
            new QuizQuestion(
                "Where can you use `i` when it's declared in `for (int i = 0; ...)`?",
                null,
                ["Only inside the for statement: its condition, iterator and body", "Anywhere after the loop", "Only in the body, not the condition", "Anywhere in the program"],
                0,
                "Using it after the loop is CS0103. Declare it before the loop if you need its final value."),
            new QuizQuestion(
                "What does `for (;;) { ... }` do?",
                null,
                ["Loops forever, unless something inside stops it", "It doesn't compile", "Runs the body once", "Never runs the body"],
                0,
                "Every part is optional, and a missing condition counts as true."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.3.c1", "What are the three parts of a for loop?", "The initializer (runs once), the condition (checked before each pass) and the iterator (runs after each pass), separated by semicolons."),
            new RecapCard("1.8.3.c2", "How do you visit every index of a string s?", "for (int i = 0; i < s.Length; i++). Indexes run from 0 to Length - 1, so use <, not <=."),
            new RecapCard("1.8.3.c3", "for or while?", "for when you're counting through a known range; while when you're waiting for something to happen."),
            new RecapCard("1.8.3.c4", "What's an off-by-one error?", "A loop that runs one pass too many or too few, usually from < versus <=, or from starting at 0 versus 1."),
        ],
    };

    private static LessonContent ForeachLoops() => new()
    {
        LessonId = "1.8.4",
        Concept = """
            Often you don't care about counting at all. You just want to do something with **each item** in a collection: each letter in a word, each hero in a party, each item in a bag. The **foreach** loop does exactly that:

            ```
            foreach (char letter in "Ember")
            {
                Console.WriteLine(letter);
            }
            ```

            Read it aloud: "for each char, called letter, in Ember". On the first pass `letter` is `'E'`, on the second `'m'`, and so on, until every item has had its turn. There's no counter, no condition and no index, so there's nothing to get off by one.

            Think of dealing a deck of cards. You take the top card, deal with it, take the next, and stop when the deck is empty. You never need to know which number card you're on.

            **What can foreach loop over?** A **collection**: anything that holds a sequence of items. You already know one, because a string is a sequence of chars. Arrays (unit 1.11) and lists (unit 3.1) are the ones you'll use most. Here's a sneak peek at an array, a fixed row of values:

            ```
            string[] party = ["Ayla", "Bram", "Cole"];
            foreach (string hero in party)
            {
                Console.WriteLine($"{hero} is ready.");
            }
            ```

            You'll learn how arrays work in unit 1.11. For now, read `string[]` as "several strings", and notice that the loop looks the same whatever it's looping over.

            **The rules:**

            - **A type and a name, then `in`, then the collection.** `var` works too: in `foreach (var letter in word)`, `letter` is a char.
            - **The type must fit the items.** `foreach (string s in "abc")` is **CS0030: Cannot convert type 'char' to 'string'**, because a string's items are chars.
            - **The loop variable is read-only.** `letter = 'X';` inside the loop is **CS1656: Cannot assign to 'letter' because it is a 'foreach iteration variable'**. Copy it into a variable of your own if you need to change it.
            - **It must really be a collection.** `foreach (int n in 10)` is **CS1579: foreach statement cannot operate on variables of type 'int'**, because a single number isn't a sequence. Use `for` to count.
            - **The variable exists only inside the loop,** like a `for` loop's variable.

            **foreach or for?** Use `foreach` when you want every item, in order, and don't need its position. That covers most loops in modern C#. Use `for` when you need the index, want to go backwards, or want to skip items, as in "every third letter". If you need the item and a count, keep a counter variable alongside the foreach.

            **Common errors:**

            - **CS1656**: assigning to the loop variable.
            - **CS1579**: looping over something that isn't a collection.
            - **CS0030**: a loop variable of the wrong type.
            """,
        UnderTheHood = """
            foreach is built on a small agreement between the loop and the collection. The collection hands out an **enumerator**, an object that walks through it one item at a time. For most collections, the compiler turns your loop into roughly this:

            ```
            var walker = collection.GetEnumerator();
            while (walker.MoveNext())
            {
                var item = walker.Current;
                // the body
            }
            ```

            `MoveNext()` steps to the next item and returns false when there are none left. `Current` is the item it's on. If the enumerator needs tidying up afterwards, because it's **disposable** (unit 4.6), the compiler also wraps the loop in `try` and `finally` (unit 4.1), so the tidying happens even if the body throws an exception.

            The agreement is about a method, not about a particular type: anything with a suitable `GetEnumerator` method works with foreach. That's why CS1579 talks about GetEnumerator: an int doesn't have one. In unit 3.4 you'll write collections of your own that foreach can walk.

            For strings and arrays, the compiler does something faster. It knows how they're laid out, so it skips the enumerator and writes an ordinary index loop, `for (int i = 0; i < text.Length; i++)`, with the item read from `text[i]` at the top of the body. A foreach over a string costs the same as the `for` loop you'd write by hand.

            A few more details you'll meet later:

            - The loop variable is a fresh variable on every pass. Since C# 5, that matters for lambdas that capture it (lesson 3.6.7).
            - A list can't be changed while a foreach is walking it. Adding or removing items makes the next `MoveNext()` throw an InvalidOperationException (lesson 3.1.6).
            - When you write a type for the loop variable, foreach converts each item to it, even where the conversion would normally need a cast. That's handy, but it's also why the wrong type can compile and then fail while the program runs, once you loop over collections of objects (unit 2.7).
            """,
        Examples =
        [
            new WorkedExample(
                "The letters of a spell",
                """
                string spell = "Fire";
                foreach (char letter in spell)
                {
                    Console.WriteLine(letter);
                }
                """,
                """
                The loop runs once for each char in `spell`.

                - Pass 1: `letter` is `'F'`, so it prints `F`.
                - Passes 2 to 4: `i`, `r` and `e`.
                - After the `e` there are no chars left, so the loop ends.

                Compare it with the `for` version from lesson 1.8.3: no `i`, no `Length`, no `[i]`. When you only need the items, this is shorter and can't go past the end. Change `char` to `var` and run it again: nothing changes, because the compiler knows a string's items are chars.
                """),
            new WorkedExample(
                "Counting vowels",
                """
                string name = "Elowen";
                int vowels = 0;

                foreach (char letter in name.ToLower())
                {
                    if (letter == 'a' || letter == 'e' || letter == 'i' || letter == 'o' || letter == 'u')
                    {
                        vowels++;
                    }
                }

                Console.WriteLine($"{name} has {vowels} vowels.");
                """,
                """
                The collection can be any expression that gives a string, such as `name.ToLower()`.

                - `ToLower()` makes `"elowen"`, so the capital E is caught by `letter == 'e'`.
                - For each letter, the `if` asks whether it's a vowel, and the counter goes up when it is.
                - e, o and e are vowels, so it prints `Elowen has 3 vowels.`

                The counter lives outside the loop, so it remembers its value from pass to pass. `name` itself is never changed: `ToLower()` makes a new string. Try your own name.
                """),
            new WorkedExample(
                "A sneak peek: the party",
                """
                string[] party = ["Ayla", "Bram", "Cole"];
                int ready = 0;

                foreach (string hero in party)
                {
                    ready++;
                    Console.WriteLine($"{hero} is ready.");
                }

                Console.WriteLine($"{ready} heroes ready to march.");
                """,
                """
                `party` is an array of three strings. Unit 1.11 explains arrays properly; all this loop needs is that `party` holds several strings in order.

                - Each pass, `hero` is the next name: Ayla, then Bram, then Cole.
                - `ready` counts the passes, so the last line prints `3 heroes ready to march.`

                The foreach looks just like the one over a string. That's the point of foreach: one loop shape for every kind of collection. Add a fourth name inside the square brackets and run it again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                foreach (char c in "abc")
                {
                    Console.Write(c);
                    Console.Write(c);
                }
                Console.WriteLine();
                """,
                "What does this print?",
                ["aabbcc", "abcabc", "abc", "a, b and c on separate lines"],
                0,
                "Each pass prints its letter twice before the loop moves on to the next letter."),
            new PredictQuestion(
                """
                int count = 0;
                foreach (char c in "a b c")
                {
                    count++;
                }
                Console.WriteLine(count);
                """,
                "What does this print?",
                ["5", "3", "4", "6"],
                0,
                "Spaces are chars too. The string has three letters and two spaces."),
            new PredictQuestion(
                """
                foreach (char c in "Hi")
                {
                    c = 'X';
                }
                """,
                "What happens?",
                ["Error CS1656: you can't assign to a foreach iteration variable", "Nothing visible, but the string becomes XX", "It prints XX", "It runs twice and does nothing"],
                0,
                "The loop variable is read-only. And even if it weren't, strings can't be changed in place."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Read the rune",
                Prompt = "Print each letter of `rune` on its own line with a `foreach` loop.",
                StarterCode = """
                    string rune = "Thorn";
                    // Print each letter on its own line.
                    """,
                ExpectedOutput = "T\nh\no\nr\nn",
                MustContain = ["foreach ("],
                MustNotContain = ["WriteLine(\"", "["],
                Hint = "foreach (char letter in rune), and print letter inside the braces.",
                Solution = """
                    string rune = "Thorn";
                    foreach (char letter in rune)
                    {
                        Console.WriteLine(letter);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Count the letters",
                Prompt = "Count the letters in `place` with a `foreach` loop and the counter, without using `Length`. The last line, already written, then prints `9 letters`.",
                StarterCode = """
                    string place = "Shadowfen";
                    int count = 0;
                    // Count the letters with foreach.
                    Console.WriteLine($"{count} letters");
                    """,
                ExpectedOutput = "9 letters",
                MustContain = ["foreach (", "++"],
                MustNotContain = [".Length", "9"],
                Hint = "The body only needs one statement: add one to count.",
                Solution = """
                    string place = "Shadowfen";
                    int count = 0;
                    foreach (char letter in place)
                    {
                        count++;
                    }
                    Console.WriteLine($"{count} letters");
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Spaced out",
                Prompt = "Print the letters of `word` on one line with a space after each: `E m b e r`. A space at the very end of a line doesn't matter to the check.",
                StarterCode = """
                    string word = "Ember";
                    // Print the letters with a space after each.
                    """,
                ExpectedOutput = "E m b e r",
                MustContain = ["foreach ("],
                MustNotContain = ["E m b"],
                Hint = "Console.Write each letter followed by a space, then Console.WriteLine() after the loop to end the line.",
                Solution = """
                    string word = "Ember";
                    foreach (char letter in word)
                    {
                        Console.Write($"{letter} ");
                    }
                    Console.WriteLine();
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Roll call",
                Prompt = "`party` is an array of names (unit 1.11 covers arrays). Loop over it with `foreach` and print `Ayla reports for duty.` for each hero, with their own name.",
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dena"];
                    // Print a line for each hero.
                    """,
                ExpectedOutput = "Ayla reports for duty.\nBram reports for duty.\nCole reports for duty.\nDena reports for duty.",
                MustContain = ["foreach ("],
                MustNotContain = ["\"Ayla reports", "[0]"],
                Hint = "The items are strings, so the loop variable is a string: foreach (string hero in party).",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dena"];
                    foreach (string hero in party)
                    {
                        Console.WriteLine($"{hero} reports for duty.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Count the vowels",
                Prompt = "Count the vowels (a, e, i, o and u) in `peak` with a `foreach` loop, then print `Vowels: 3` using your count.",
                StarterCode = """
                    string peak = "Thundercliff";
                    // Count the vowels.
                    """,
                ExpectedOutput = "Vowels: 3",
                MustContain = ["foreach ("],
                MustNotContain = ["3"],
                Hint = "Declare a counter before the loop. Inside, an if with || compares the letter with each vowel.",
                Solution = """
                    string peak = "Thundercliff";
                    int vowels = 0;
                    foreach (char letter in peak)
                    {
                        if (letter == 'a' || letter == 'e' || letter == 'i' || letter == 'o' || letter == 'u')
                        {
                            vowels++;
                        }
                    }
                    Console.WriteLine($"Vowels: {vowels}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Coins in the pouch",
                Prompt = "Each char in `pouch` is a digit: the value of one coin. Add them up with `foreach` and print `Total: 15`. To turn a digit char into its number, take away `'0'`: the digit codes are in order, so `'7' - '0'` is 7.",
                StarterCode = """
                    string pouch = "5172";
                    // Add up the coins.
                    """,
                ExpectedOutput = "Total: 15",
                MustContain = ["foreach (", "- '0'"],
                MustNotContain = ["15"],
                Hint = "Keep a total before the loop and add coin - '0' to it on each pass.",
                Solution = """
                    string pouch = "5172";
                    int total = 0;
                    foreach (char coin in pouch)
                    {
                        total += coin - '0';
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The hidden word",
                Prompt = "A hidden word is spelled by the capital letters of `note`. Use `foreach` to print only the capitals, on one line: `GOLD`. A char is a capital when it's between `'A'` and `'Z'`.",
                StarterCode = """
                    string note = "find the Glade Of Last Dusk";
                    // Print only the capital letters.
                    """,
                ExpectedOutput = "GOLD",
                MustContain = ["foreach ("],
                MustNotContain = ["GOLD", "\"G"],
                Hint = "Chars can be compared like numbers: letter >= 'A' && letter <= 'Z'. Write the capitals with Console.Write, then end the line.",
                Solution = """
                    string note = "find the Glade Of Last Dusk";
                    foreach (char letter in note)
                    {
                        if (letter >= 'A' && letter <= 'Z')
                        {
                            Console.Write(letter);
                        }
                    }
                    Console.WriteLine();
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Tracks in the snow",
                Prompt = "A scout records a trail as one letter per step. Shorten it by writing each direction followed by how many times it repeats in a row, so `NNNEESSSS` becomes `N3E2S4`. Use `foreach`.",
                StarterCode = """
                    string trail = "NNNEESSSS";
                    // Print each direction and the length of its run.
                    """,
                ExpectedOutput = "N3E2S4",
                MustContain = ["foreach ("],
                MustNotContain = ["N3", "E2", "S4"],
                Hint = "Remember the current direction and how many times you've seen it in a row. When a different one arrives, write out the run you've finished and start a new one. The last run is still waiting when the loop ends.",
                Solution = """
                    string trail = "NNNEESSSS";
                    char current = trail[0];
                    int run = 0;
                    foreach (char step in trail)
                    {
                        if (step == current)
                        {
                            run++;
                        }
                        else
                        {
                            Console.Write($"{current}{run}");
                            current = step;
                            run = 1;
                        }
                    }
                    Console.WriteLine($"{current}{run}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e9",
                Tier = ExerciseTier.Stretch,
                Title = "Mirror writing",
                Prompt = "Build `word` backwards in the string `reversed` using `foreach`: each letter goes in front of what you have so far. Then print it: `mryW`.",
                StarterCode = """
                    string word = "Wyrm";
                    string reversed = "";
                    // Put each letter in front of reversed, then print it.
                    """,
                ExpectedOutput = "mryW",
                MustContain = ["foreach (", "+ reversed"],
                MustNotContain = ["mryW", "for ("],
                Hint = "A char joined to a string with + makes a new string. Which order puts the new letter first?",
                Solution = """
                    string word = "Wyrm";
                    string reversed = "";
                    foreach (char letter in word)
                    {
                        reversed = letter + reversed;
                    }
                    Console.WriteLine(reversed);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.4.d1",
                Prompt = "Thieves write `o` as `0` in their secret notes, so this should print `fr0st`. The compiler says **CS1656: Cannot assign to 'letter' because it is a 'foreach iteration variable'**.",
                BrokenCode = """
                    string word = "frost";
                    foreach (char letter in word)
                    {
                        if (letter == 'o')
                        {
                            letter = '0';
                        }
                        Console.Write(letter);
                    }
                    Console.WriteLine();
                    """,
                ExpectedOutput = "fr0st",
                Hint = "You can't change letter, but you can copy it into a variable of your own and change that.",
                Solution = """
                    string word = "frost";
                    foreach (char letter in word)
                    {
                        char shown = letter;
                        if (letter == 'o')
                        {
                            shown = '0';
                        }
                        Console.Write(shown);
                    }
                    Console.WriteLine();
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.4.d2",
                Prompt = "The hero drinks every potion: this should print `Gulp!` three times. The compiler says **CS1579: foreach statement cannot operate on variables of type 'int'**.",
                BrokenCode = """
                    int potions = 3;
                    foreach (int potion in potions)
                    {
                        Console.WriteLine("Gulp!");
                    }
                    """,
                ExpectedOutput = "Gulp!\nGulp!\nGulp!",
                Hint = "A number isn't a collection of items. Which loop counts from 1 up to a number?",
                Solution = """
                    int potions = 3;
                    for (int potion = 1; potion <= potions; potion++)
                    {
                        Console.WriteLine("Gulp!");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `foreach (char c in word)` give you on each pass?",
                null,
                ["The next char of word, in order", "The index of the next char", "The whole of word", "The length of word"],
                0,
                "c holds one char per pass, starting with the first and ending with the last."),
            new QuizQuestion(
                "When should you choose `for` over `foreach`?",
                null,
                ["When you need the index, want to go backwards, or want to skip items", "Whenever the collection is a string", "When you want every item, in order", "Never: foreach can do everything for can"],
                0,
                "foreach is simplest for every item in order. Positions, directions and steps are for's job."),
            new QuizQuestion(
                "What's wrong with `foreach (char c in word) { c = 'x'; }`?",
                null,
                ["The loop variable is read-only: CS1656", "c needs to be a string", "You can't loop over a string", "Nothing: it changes every letter of word to x"],
                0,
                "Copy c into a variable of your own if you need a changed version."),
            new QuizQuestion(
                "Why doesn't `foreach (int n in 10)` compile?",
                null,
                ["10 is a single number, not a collection, so it has no GetEnumerator: CS1579", "n should be a long", "foreach needs var", "The loop is missing its condition"],
                0,
                "foreach needs a sequence of items. To count to 10, use a for loop."),
            new QuizQuestion(
                "What does the compiler turn a foreach over a string into?",
                null,
                ["An ordinary index loop over the string's chars", "A loop that calls ToUpper on each char", "A loop over a copy of the string", "A while loop with no condition"],
                0,
                "For strings and arrays, the compiler writes the index loop for you, so foreach costs nothing extra."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.4.c1", "What does foreach do?", "Visits every item in a collection, in order: foreach (char c in word) runs once per char, with c holding that char."),
            new RecapCard("1.8.4.c2", "Can you change a foreach loop variable?", "No, it's read-only (CS1656). Copy it into a variable of your own if you need to change it."),
            new RecapCard("1.8.4.c3", "foreach or for?", "foreach when you want every item in order; for when you need the index, want to go backwards or want to skip items."),
            new RecapCard("1.8.4.c4", "What can foreach loop over?", "Anything with a GetEnumerator method: strings, arrays (unit 1.11), lists (unit 3.1) and more. Not a single number (CS1579)."),
        ],
    };

    private static LessonContent BreakAndContinue() => new()
    {
        LessonId = "1.8.5",
        Concept = """
            Sometimes you know halfway through a pass that you're finished. Two statements let a loop change course from inside its body:

            - **break** leaves the loop straight away. The program carries on after the loop's closing brace.
            - **continue** skips the rest of this pass and moves on to the next one.

            Picture yourself searching a row of chests for a key. When you find it, you stop searching: that's `break`. When a chest is plainly empty, you don't rummage through it, you move on to the next chest: that's `continue`.

            ```
            for (int chest = 1; chest <= 5; chest++)
            {
                if (chest == 2)
                {
                    continue;   // empty: on to chest 3
                }
                if (chest == 4)
                {
                    break;      // the key: stop searching
                }
                Console.WriteLine($"Searching chest {chest}");
            }
            ```

            This prints chests 1 and 3 only.

            **Where continue goes.** In a `for` loop, `continue` jumps to the iterator, so `chest++` still runs. In a `while` or `do-while` loop, it jumps straight to the condition, and any update you wrote at the end of the body is skipped. A `continue` before `count++` can leave a `while` loop stuck forever. Update first, then continue.

            **The loop and a half.** `while (true)` with a `break` inside is a common, honest way to write a loop whose exit is in the middle:

            ```
            while (true)
            {
                string? line = Console.ReadLine();
                if (line == null || line == "done")
                {
                    break;
                }
                // use line here
            }
            ```

            It reads, checks and stops, with no need for a first read before the loop. Keep the `break` near the top, where readers can see how the loop ends.

            **break and switch.** In a `switch` statement (lesson 1.7.5), `break` ends a switch section. So in a switch inside a loop, `break` only leaves the **switch**, and the loop carries on. To leave the loop from there, check with an `if` before the switch, or use a flag (lesson 1.8.7). `continue` inside a switch inside a loop does go on to the loop's next pass.

            **Only the innermost loop.** With one loop inside another (lesson 1.8.6), `break` and `continue` affect only the loop they're directly in.

            **Use them with care.** A clear condition is often better than a `break` hidden in the middle of a long body. But for searches ("stop at the first match"), input loops and skipping bad items, they make code shorter and clearer.

            **Common errors:**

            - **CS0139: No enclosing loop out of which to break or continue**: `break` or `continue` outside any loop, such as in an `if` that isn't inside one. An `if` ends at its own closing brace; it never needs a `break`.
            - Warning **CS0162: Unreachable code detected**: statements straight after a `break` or `continue` in the same block can never run.
            - A `continue` in a `while` loop that skips the update, so the loop never ends.
            """,
        UnderTheHood = """
            In lesson 1.8.1 you saw that loops become labels and jumps. Every loop has two more hidden labels: one just after the loop, and one where the next pass begins. `break` means "jump to the label after the loop", and `continue` means "jump to the next-pass label". In IL, each is a single unconditional branch, `br`, so they cost nothing.

            Where the next-pass label sits depends on the loop:

            - `while` and `do-while`: just before the condition check.
            - `for`: just before the iterator, which then runs and falls into the check.
            - `foreach`: just before the step to the next item.

            That's the whole reason `continue` is safe in a `for` loop and risky in a `while` loop. In a `for`, your update sits at the label. In a `while`, it sits in the part of the body you just skipped.

            A `switch` statement has its own "after" label, and `break` always goes to the closest loop **or** switch around it. A switch can't be continued, so `continue` looks past it to the closest loop.

            The compiler also works out which statements can be reached. A statement after `break` in the same block can't be, hence warning CS0162. The same analysis knows that `while (true)` can only end through a `break`. If there's no reachable `break` inside, the code after the loop is unreachable too, and the compiler warns about that as well.
            """,
        Examples =
        [
            new WorkedExample(
                "Stop at the first trap",
                """
                string corridor = "...^..^..";
                int trapAt = -1;

                for (int i = 0; i < corridor.Length; i++)
                {
                    if (corridor[i] == '^')
                    {
                        trapAt = i;
                        break;
                    }
                }

                Console.WriteLine($"First trap at step {trapAt}");
                """,
                """
                Each char of `corridor` is one step, and `^` marks a trap.

                - Steps 0, 1 and 2 are `.`, so the `if` does nothing and the loop moves on.
                - Step 3 is `^`. The loop stores 3 in `trapAt` and breaks out, so the second trap at step 6 is never looked at.
                - It prints `First trap at step 3`.

                `trapAt` starts at -1, a value that can't be a real position, so after the loop you can tell "no trap" apart from "trap at 0". Delete the `break;` and run it: the loop finds both traps, and the last one wins, printing 6.
                """),
            new WorkedExample(
                "Skip the spaces",
                """
                string cry = "for the dawn";
                int letters = 0;

                foreach (char c in cry)
                {
                    if (c == ' ')
                    {
                        continue;
                    }
                    letters++;
                }

                Console.WriteLine($"Letters: {letters}");
                """,
                """
                `continue` skips the rest of this pass, so spaces never reach `letters++`.

                - For a letter, the `if` is false and the counter goes up.
                - For a space, `continue` jumps to the next char straight away.

                The phrase has 10 letters and 2 spaces, so it prints `Letters: 10`. The same loop could be written with `if (c != ' ') { letters++; }`. With one line to skip, that's just as clear. `continue` shines when there are several reasons to skip an item, each checked at the top of the body, before the real work starts.
                """),
            new WorkedExample(
                "The loop and a half",
                """
                int total = 0;

                while (true)
                {
                    string? line = Console.ReadLine();
                    if (line == null || line == "done")
                    {
                        break;
                    }
                    total += int.Parse(line);
                }

                Console.WriteLine($"Total: {total}");
                """,
                """
                The loop's real exit is in the middle: after reading, before adding.

                1. `while (true)` on its own would never end. The `break` is the only way out, so it's the first thing to look for.
                2. Each pass reads a line. If it's null (no more input) or `done`, the loop ends.
                3. Otherwise, the line is turned into a number and added.

                After the `if`, the compiler knows `line` isn't null, so `int.Parse(line)` gives no warning. Run it and type 10, 20 and done to get `Total: 30`. If you type nothing at all, it prints `Total: 0`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                for (int i = 1; i <= 5; i++)
                {
                    if (i == 3)
                    {
                        break;
                    }
                    Console.Write(i);
                }
                Console.WriteLine();
                """,
                "What does this print?",
                ["12", "123", "1245", "12345"],
                0,
                "When i reaches 3, break leaves the loop before 3 is printed."),
            new PredictQuestion(
                """
                for (int i = 1; i <= 5; i++)
                {
                    if (i == 3)
                    {
                        continue;
                    }
                    Console.Write(i);
                }
                Console.WriteLine();
                """,
                "What does this print?",
                ["1245", "12", "123", "12345"],
                0,
                "continue skips the print for 3 only. i++ still runs, and the loop carries on with 4 and 5."),
            new PredictQuestion(
                """
                foreach (char c in "abXcd")
                {
                    switch (c)
                    {
                        case 'X':
                            break;
                        default:
                            Console.Write(c);
                            break;
                    }
                }
                Console.WriteLine();
                """,
                "What does this print?",
                ["abcd", "ab", "abXcd", "Nothing"],
                0,
                "Both breaks belong to the switch. The X case does nothing, and the loop carries on to c and d."),
            new PredictQuestion(
                """
                int n = 0;
                while (true)
                {
                    n += 4;
                    if (n > 10)
                    {
                        break;
                    }
                }
                Console.WriteLine(n);
                """,
                "What does this print?",
                ["12", "10", "8", "Nothing: the loop never ends"],
                0,
                "n goes 4, 8, 12. The first value over 10 is 12, and then break ends the loop."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Stop at the trap",
                Prompt = "Walk the corridor one step at a time with a `for` loop. For a safe step (`.`), print `Step 0 is safe` with its index. At the first trap (`^`), print `Trap at step 2!` with its index and `break`.",
                StarterCode = """
                    string corridor = "..^..";
                    // Walk the corridor, stopping at the first trap.
                    """,
                ExpectedOutput = "Step 0 is safe\nStep 1 is safe\nTrap at step 2!",
                MustContain = ["break;"],
                MustNotContain = ["Step 1", "step 2"],
                Hint = "Check for the trap first, at the top of the body. If it isn't one, print that the step is safe.",
                Solution = """
                    string corridor = "..^..";
                    for (int i = 0; i < corridor.Length; i++)
                    {
                        if (corridor[i] == '^')
                        {
                            Console.WriteLine($"Trap at step {i}!");
                            break;
                        }
                        Console.WriteLine($"Step {i} is safe");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e2",
                Tier = ExerciseTier.Core,
                Title = "No spaces",
                Prompt = "Print `cry` on one line without its spaces: `riseandfight`. Use `foreach`, and `continue` to skip each space.",
                StarterCode = """
                    string cry = "rise and fight";
                    // Print every char except the spaces.
                    """,
                ExpectedOutput = "riseandfight",
                MustContain = ["continue;"],
                MustNotContain = ["riseandfight", "Replace"],
                Hint = "At the top of the body, if the char is ' ', continue. Otherwise Console.Write it. End the line after the loop.",
                Solution = """
                    string cry = "rise and fight";
                    foreach (char letter in cry)
                    {
                        if (letter == ' ')
                        {
                            continue;
                        }
                        Console.Write(letter);
                    }
                    Console.WriteLine();
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Count the loot",
                Prompt = "Add up gold from the input with `while (true)`. Each pass, read a line, and `break` if it's null or `done`. Otherwise add its number to `gold`. The check types `40`, `25`, `done` and `99`; the 99 comes after done, so it mustn't count. The last line then prints `Loot: 65 gold`.",
                StarterCode = """
                    int gold = 0;
                    // Loop with while (true): read a line, break on null or "done", otherwise add its number to gold.
                    Console.WriteLine($"Loot: {gold} gold");
                    """,
                Input = ["40", "25", "done", "99"],
                ExpectedOutput = "Loot: 65 gold",
                MustContain = ["while (true)", "break;"],
                MustNotContain = ["65"],
                Hint = "Read the line into a string? inside the loop. After the if that breaks, the line can't be null, so int.Parse is safe.",
                Solution = """
                    int gold = 0;
                    while (true)
                    {
                        string? line = Console.ReadLine();
                        if (line == null || line == "done")
                        {
                            break;
                        }
                        gold += int.Parse(line);
                    }
                    Console.WriteLine($"Loot: {gold} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e4",
                Tier = ExerciseTier.Core,
                Title = "The night patrol",
                Prompt = "The guard checks rooms 1 to 9 but skips the even-numbered storerooms. Loop over every room with `for` and `room++`, use `continue` to skip the even ones, and print `Checked room 1` and so on for the rest.",
                StarterCode = """
                    // Check the odd rooms from 1 to 9.
                    """,
                ExpectedOutput = "Checked room 1\nChecked room 3\nChecked room 5\nChecked room 7\nChecked room 9",
                MustContain = ["continue;", "room++"],
                MustNotContain = ["+= 2", "room 3", "room 5"],
                Hint = "A number is even when room % 2 == 0.",
                Solution = """
                    for (int room = 1; room <= 9; room++)
                    {
                        if (room % 2 == 0)
                        {
                            continue;
                        }
                        Console.WriteLine($"Checked room {room}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The first potion",
                Prompt = "Each char of `bag` is an item, and `P` is a potion. Find the first potion with a `for` loop and `break`, then print `First potion in slot 3` with its index, or `No potion` if there isn't one.",
                StarterCode = """
                    string bag = "RSAPKP";
                    // Find the first P.
                    """,
                ExpectedOutput = "First potion in slot 3",
                MustContain = ["break;"],
                MustNotContain = ["slot 3", "IndexOf"],
                Hint = "Start a slot variable at -1, meaning not found. At the first P, store the index and break. After the loop, -1 still means there was none.",
                Solution = """
                    string bag = "RSAPKP";
                    int slot = -1;
                    for (int i = 0; i < bag.Length; i++)
                    {
                        if (bag[i] == 'P')
                        {
                            slot = i;
                            break;
                        }
                    }

                    if (slot == -1)
                    {
                        Console.WriteLine("No potion");
                    }
                    else
                    {
                        Console.WriteLine($"First potion in slot {slot}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Out of mana",
                Prompt = "A mage with 10 mana tries to cast a spell costing 3, up to 5 times. Use a `for` loop over casts 1 to 5. Before each cast, if `mana` is below `cost`, print `Not enough mana!` and `break`. Otherwise spend the mana and print `Cast 1: mana 7` with the real numbers.",
                StarterCode = """
                    int mana = 10;
                    int cost = 3;
                    // Try up to 5 casts.
                    """,
                ExpectedOutput = "Cast 1: mana 7\nCast 2: mana 4\nCast 3: mana 1\nNot enough mana!",
                MustContain = ["break;"],
                MustNotContain = ["mana 7", "mana 4"],
                Hint = "The mana check goes at the top of the body, before any mana is spent.",
                Solution = """
                    int mana = 10;
                    int cost = 3;
                    for (int cast = 1; cast <= 5; cast++)
                    {
                        if (mana < cost)
                        {
                            Console.WriteLine("Not enough mana!");
                            break;
                        }
                        mana -= cost;
                        Console.WriteLine($"Cast {cast}: mana {mana}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The first word",
                Prompt = "Count the letters of the first word of `title` with `foreach`, using `break` at the first space. Then print `First word has 4 letters` using your count.",
                StarterCode = """
                    string title = "Bram the Bold";
                    // Count the letters up to the first space.
                    """,
                ExpectedOutput = "First word has 4 letters",
                MustContain = ["break;"],
                MustNotContain = ["4", "IndexOf", "Split"],
                Hint = "Check for the space before you count, so the space itself isn't counted.",
                Solution = """
                    string title = "Bram the Bold";
                    int letters = 0;
                    foreach (char letter in title)
                    {
                        if (letter == ' ')
                        {
                            break;
                        }
                        letters++;
                    }
                    Console.WriteLine($"First word has {letters} letters");
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The damage report",
                Prompt = """
                    Add up a combat log from the input with `while (true)`. Each line should be a hit.

                    - `break` when the line is null or `end`.
                    - If the line isn't a number, or the number is below 0, print `Ignored oops` (with the line) and `continue`.
                    - Otherwise add it to the total.

                    Finally print `Total damage: 42` using the total. The check types `12`, `oops`, `-5`, `30`, `end` and `7`.
                    """,
                StarterCode = """
                    int total = 0;
                    // Read hits until "end", skipping bad lines.
                    """,
                Input = ["12", "oops", "-5", "30", "end", "7"],
                ExpectedOutput = "Ignored oops\nIgnored -5\nTotal damage: 42",
                MustContain = ["while (true)", "break;", "continue;"],
                MustNotContain = ["42"],
                Hint = "int.TryParse(line, out int damage) is false for oops. Join the two reasons to skip with ||, so one if handles both.",
                Solution = """
                    int total = 0;
                    while (true)
                    {
                        string? line = Console.ReadLine();
                        if (line == null || line == "end")
                        {
                            break;
                        }
                        if (!int.TryParse(line, out int damage) || damage < 0)
                        {
                            Console.WriteLine($"Ignored {line}");
                            continue;
                        }
                        total += damage;
                    }
                    Console.WriteLine($"Total damage: {total}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e9",
                Tier = ExerciseTier.Challenge,
                Title = "A stable rune",
                Prompt = "A rune is stable only if its number is prime. Test `rune` by trying divisors `d` from 2 upwards while `d * d <= rune`. At the first one that divides it exactly, remember it and `break`. Then print `91 is divisible by 7`, or `91 is prime` if no divisor was found, using `rune` and your divisor.",
                StarterCode = """
                    int rune = 91;
                    // Look for the smallest divisor.
                    """,
                ExpectedOutput = "91 is divisible by 7",
                MustContain = ["break;"],
                MustNotContain = ["by 7", "% 7"],
                Hint = "rune % d == 0 means d divides it exactly. Start a divisor variable at 0 to mean none found.",
                Solution = """
                    int rune = 91;
                    int divisor = 0;
                    for (int d = 2; d * d <= rune; d++)
                    {
                        if (rune % d == 0)
                        {
                            divisor = d;
                            break;
                        }
                    }

                    if (divisor == 0)
                    {
                        Console.WriteLine($"{rune} is prime");
                    }
                    else
                    {
                        Console.WriteLine($"{rune} is divisible by {divisor}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.5.d1",
                Prompt = "Should print `You fall.` and then `Game over.` The compiler says **CS0139: No enclosing loop out of which to break or continue**.",
                BrokenCode = """
                    int health = 0;
                    if (health <= 0)
                    {
                        Console.WriteLine("You fall.");
                        break;
                    }
                    Console.WriteLine("Game over.");
                    """,
                ExpectedOutput = "You fall.\nGame over.",
                Hint = "There's no loop here for break to leave. How does an if block end?",
                Solution = """
                    int health = 0;
                    if (health <= 0)
                    {
                        Console.WriteLine("You fall.");
                    }
                    Console.WriteLine("Game over.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.5.d2",
                Prompt = "`Q` in the path means turn back, so the walk should stop there: `You walk north.` twice, `You turn back.`, then `Journey over.` Instead, the hero walks north once more after turning back.",
                BrokenCode = """
                    string path = "NNQN";
                    foreach (char step in path)
                    {
                        switch (step)
                        {
                            case 'N':
                                Console.WriteLine("You walk north.");
                                break;
                            case 'Q':
                                Console.WriteLine("You turn back.");
                                break;
                        }
                    }
                    Console.WriteLine("Journey over.");
                    """,
                ExpectedOutput = "You walk north.\nYou walk north.\nYou turn back.\nJourney over.",
                Hint = "Inside a switch, break only leaves the switch. Check for Q with an if, where break leaves the loop.",
                Solution = """
                    string path = "NNQN";
                    foreach (char step in path)
                    {
                        if (step == 'Q')
                        {
                            Console.WriteLine("You turn back.");
                            break;
                        }
                        Console.WriteLine("You walk north.");
                    }
                    Console.WriteLine("Journey over.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `break` do inside a loop?",
                null,
                ["Leaves the loop straight away; the program carries on after it", "Skips to the next pass", "Ends the whole program", "Pauses the loop until a key is pressed"],
                0,
                "Everything after the loop's closing brace runs next."),
            new QuizQuestion(
                "What does `continue` do in a `for` loop?",
                null,
                ["Skips the rest of this pass, runs the iterator, then checks the condition", "Leaves the loop", "Restarts the loop from the initializer", "Skips the next pass"],
                0,
                "In a for loop, continue lands just before the iterator, so i++ still happens."),
            new QuizQuestion(
                "Inside a loop, a switch section ends with `break`. What does that break leave?",
                null,
                ["Only the switch", "The loop", "Both the switch and the loop", "The whole program"],
                0,
                "break goes to the closest loop or switch around it, and here that's the switch."),
            new QuizQuestion(
                "What does CS0139 mean?",
                null,
                ["break or continue was used where there's no loop to leave", "A loop has no condition", "A switch section is missing its break", "A loop's body is empty"],
                0,
                "break and continue only make sense inside a loop (or, for break, a switch). An if doesn't need one."),
            new QuizQuestion(
                "In a `while` loop, why is a `continue` before `count++` dangerous?",
                null,
                ["It skips the update, so the condition may never change", "continue isn't allowed in while loops", "It runs count++ twice", "It makes count go down instead of up"],
                0,
                "In a while loop, continue jumps straight to the condition. Put the update before any continue."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.5.c1", "What does break do in a loop?", "Leaves the innermost loop at once. The program carries on after the loop's closing brace."),
            new RecapCard("1.8.5.c2", "What does continue do?", "Skips the rest of this pass and moves on to the next: to the iterator in a for loop, to the condition in a while loop."),
            new RecapCard("1.8.5.c3", "What does break do in a switch inside a loop?", "Leaves only the switch. The loop keeps going. Check with an if before the switch to leave the loop."),
            new RecapCard("1.8.5.c4", "What's the loop and a half?", "while (true) { read; if (done) break; use it; } The exit is in the middle of the body, after reading and before using."),
        ],
    };

    private static LessonContent NestedLoops() => new()
    {
        LessonId = "1.8.6",
        Concept = """
            A loop's body can hold any statements, including another loop. That's a **nested loop**: an **outer** loop with an **inner** loop inside it.

            ```
            for (int row = 1; row <= 3; row++)
            {
                for (int col = 1; col <= 4; col++)
                {
                    Console.Write(".");
                }
                Console.WriteLine();
            }
            ```

            The rule that makes nested loops click: **for every single pass of the outer loop, the inner loop runs all the way through.** Here the outer loop runs 3 times. Each time, the inner loop prints 4 dots, and then `WriteLine` ends the row. That's 3 rows of 4: 12 dots in all.

            Think of a clock. For every step the hour hand takes, the minute hand goes all the way round. Or think of searching a dungeon: in each room, you search every chest before you move on to the next room.

            **Grids.** Rows and columns are the classic use: maps, boards and tables. The outer loop picks a row, the inner loop walks across it with `Console.Write`, and a `Console.WriteLine()` after the inner loop ends the row. Put that `WriteLine` inside the inner loop by mistake, and every cell lands on its own line.

            **Every pair.** Nested loops also visit every pairing of two things: every hero against every monster, every face of one die with every face of another. The total number of passes is the outer count times the inner count.

            **Shapes that change.** The inner loop's limit can use the outer loop's variable. With `for (int col = 1; col <= row; col++)`, row 1 gets one item, row 2 gets two, and so on: a triangle. Starting the inner loop at the outer variable, as in `int b = a`, visits each pair only once.

            **Names.** The inner loop needs a variable name of its own. While the outer loop's `i` is in scope, declaring another `i` inside it is **CS0136: A local or parameter named 'i' cannot be declared in this scope because that name is used in an enclosing local scope to define a local or parameter**. Tradition uses `i`, then `j`, but `row` and `col` say what they mean. Two loops side by side, not nested, can both use `i`.

            **break and continue** still affect only the loop they're directly in. A `break` in the inner loop ends this row, and the outer loop carries straight on with the next one. Leaving both loops at once is the subject of lesson 1.8.7.

            **Mind the cost.** Nested loops multiply. 100 rows of 100 columns is 10,000 passes, and 1,000 by 1,000 is a million. That's fine for a map, but worth remembering as the numbers grow.

            **Common errors:**

            - **CS0136**: the inner loop reuses the outer loop's variable name.
            - `Console.WriteLine()` inside the inner loop instead of after it.
            - With `while` loops, an inner counter declared outside both loops. It's never reset, so the inner loop only runs on the outer loop's first pass.
            """,
        UnderTheHood = """
            There's no special machinery for nested loops. The inner loop is just one statement in the outer loop's body, so every time the outer body runs, the inner loop starts from scratch: its initializer runs again, and `col` goes back to 1. In the labels-and-jumps picture from lesson 1.8.1, the inner loop's labels sit entirely inside the outer loop's stretch of code, and its jumps never leave it. That's also why an inner `break` can only reach the inner loop's own "after" label.

            Scopes nest the same way. The inner body can read and change the outer loop's variables, which is how `col <= row` works. C# is stricter than some languages here: while a name is in scope, a nested block may not declare it again. In C and C++, an inner `i` would quietly **shadow** the outer one, hiding it for the rest of the inner block. C# refuses with CS0136, because two variables with one name in the same stretch of code are a classic source of bugs.

            The cost multiplies because every outer pass pays for a whole inner loop. If both loops run n times, the inner body runs n × n times. Programmers write that as O(n²), and lesson 14.1.3 shows how to read loops this way. A third nested loop makes it n × n × n.

            When you meet two-dimensional arrays (lesson 1.11.6), you'll see that C# stores them row by row in memory. Looping with rows outside and columns inside reads memory in order, which the processor's cache rewards. Swapping the two loops gives the same answer, but for big grids it can be noticeably slower.
            """,
        Examples =
        [
            new WorkedExample(
                "A small map",
                """
                for (int row = 1; row <= 3; row++)
                {
                    for (int col = 1; col <= 4; col++)
                    {
                        Console.Write(".");
                    }
                    Console.WriteLine();
                }
                """,
                """
                Follow the first row closely:

                1. The outer loop sets `row` to 1.
                2. The inner loop runs completely: `col` goes 1, 2, 3, 4, and each pass writes a dot on the same line.
                3. The inner loop ends, and `Console.WriteLine()` finishes the row.
                4. The outer loop moves on to row 2, and the inner loop starts again from `col = 1`.

                The result is 3 rows of 4 dots. Change the inner limit to 8 for a wider map, then move the `WriteLine` inside the inner loop and see the grid fall apart into a column.
                """),
            new WorkedExample(
                "A damage table",
                """
                Console.WriteLine("Damage by level (rows) and weapon tier (columns):");
                for (int level = 1; level <= 3; level++)
                {
                    for (int tier = 1; tier <= 3; tier++)
                    {
                        int damage = level * tier * 5;
                        Console.Write($"{damage,4}");
                    }
                    Console.WriteLine();
                }
                """,
                """
                Every pairing of a level with a weapon tier gets a cell.

                - `level * tier * 5` uses both loop variables, so each cell is different: level 2 with a tier 3 weapon gives 30.
                - `{damage,4}` (lesson 1.6.5) right-aligns each number in 4 characters, so the columns line up.

                It prints three rows: `   5  10  15`, `  10  20  30` and `  15  30  45`. That's 3 × 3 = 9 cells. Add a fourth tier and the table grows by a column, with no other changes.
                """),
            new WorkedExample(
                "A staircase",
                """
                for (int step = 1; step <= 4; step++)
                {
                    for (int i = 0; i < step; i++)
                    {
                        Console.Write("#");
                    }
                    Console.WriteLine();
                }
                """,
                """
                The inner loop's limit is `step`, the outer loop's variable, so each row is longer than the one before.

                - Step 1: the inner loop runs once: `#`.
                - Step 2: twice: `##`. Then `###` and `####`.

                The inner loop can be called `i` here because there's no other `i` in scope. Try making the staircase go down instead: start `step` at 4 and count down with `step--`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                for (int i = 0; i < 2; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write("*");
                    }
                }
                Console.WriteLine();
                """,
                "What does this print?",
                ["****** on one line", "*** on two lines", "** on three lines", "*****"],
                0,
                "2 × 3 = 6 stars, and nothing ends a line until after both loops."),
            new PredictQuestion(
                """
                for (int i = 1; i <= 3; i++)
                {
                    for (int j = 1; j <= i; j++)
                    {
                        Console.Write(j);
                    }
                    Console.Write(" ");
                }
                Console.WriteLine();
                """,
                "What does this print?",
                ["1 12 123", "123 123 123", "1 22 333", "111 222 333"],
                0,
                "The inner loop counts from 1 up to i, printing j each time: 1, then 12, then 123."),
            new PredictQuestion(
                """
                int count = 0;
                for (int a = 0; a < 4; a++)
                {
                    for (int b = 0; b < 5; b++)
                    {
                        count++;
                    }
                }
                Console.WriteLine(count);
                """,
                "What does this print?",
                ["20", "9", "5", "25"],
                0,
                "The inner body runs 5 times for each of the 4 outer passes: 4 × 5."),
            new PredictQuestion(
                """
                for (int i = 1; i <= 3; i++)
                {
                    for (int j = 1; j <= 3; j++)
                    {
                        if (j == 2)
                        {
                            break;
                        }
                        Console.Write($"{i}{j} ");
                    }
                }
                Console.WriteLine();
                """,
                "What does this print?",
                ["11 21 31", "11", "11 12", "11 12 21 22 31 32"],
                0,
                "The break leaves only the inner loop, so each outer pass prints its j = 1 cell and moves on."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Draw the lake",
                Prompt = "Draw a lake 3 rows tall and 5 columns wide out of `~`, using two nested `for` loops. Write one `~` at a time.",
                StarterCode = """
                    // Draw 3 rows of 5 ~ characters.
                    """,
                ExpectedOutput = "~~~~~\n~~~~~\n~~~~~",
                MustContain = ["for ("],
                MustNotContain = ["~~"],
                Hint = "The inner loop writes one row with Console.Write(\"~\"). After it, Console.WriteLine() ends the row.",
                Solution = """
                    for (int row = 0; row < 3; row++)
                    {
                        for (int col = 0; col < 5; col++)
                        {
                            Console.Write("~");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Map coordinates",
                Prompt = "Print the coordinates of every cell of a map with 2 rows and 3 columns, counting both from 0. Each cell is `(row,col)` followed by a space, and each row is on its own line: `(0,0) (0,1) (0,2)`, then `(1,0) (1,1) (1,2)`.",
                StarterCode = """
                    // Print (row,col) for every cell, one row per line.
                    """,
                ExpectedOutput = "(0,0) (0,1) (0,2)\n(1,0) (1,1) (1,2)",
                MustContain = ["for ("],
                MustNotContain = ["(0,1)", "(1,2)"],
                Hint = "Interpolation can put both loop variables in one string: $\"({row},{col}) \".",
                Solution = """
                    for (int row = 0; row < 2; row++)
                    {
                        for (int col = 0; col < 3; col++)
                        {
                            Console.Write($"({row},{col}) ");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A triangle of torches",
                Prompt = "Print a triangle of `*` five rows tall: one star on the first row, two on the second, up to five. Write one `*` at a time.",
                StarterCode = """
                    // Print rows of 1 to 5 stars.
                    """,
                ExpectedOutput = "*\n**\n***\n****\n*****",
                MustContain = ["for ("],
                MustNotContain = ["**"],
                Hint = "The inner loop's limit is the outer loop's variable, so each row is one star longer.",
                Solution = """
                    for (int row = 1; row <= 5; row++)
                    {
                        for (int i = 0; i < row; i++)
                        {
                            Console.Write("*");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Every duel",
                Prompt = "Each letter in `heroes` is a hero and each letter in `foes` is a foe. Use two nested `foreach` loops to print every duel as the hero's letter then the foe's, followed by a space, one hero per line: `Ax Ay Az`, then `Bx By Bz`.",
                StarterCode = """
                    string heroes = "AB";
                    string foes = "xyz";
                    // Print every hero against every foe.
                    """,
                ExpectedOutput = "Ax Ay Az\nBx By Bz",
                MustContain = ["foreach ("],
                MustNotContain = ["Ax", "By"],
                Hint = "The outer loop walks the heroes and the inner loop walks the foes. End the line after the inner loop.",
                Solution = """
                    string heroes = "AB";
                    string foes = "xyz";
                    foreach (char hero in heroes)
                    {
                        foreach (char foe in foes)
                        {
                            Console.Write($"{hero}{foe} ");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The times table",
                Prompt = "Print a 4 × 4 times table. Each number is right-aligned in 3 characters with `{value,3}` (lesson 1.6.5), so the first row is `  1  2  3  4` and the last is `  4  8 12 16`.",
                StarterCode = """
                    // Print the 4 x 4 times table.
                    """,
                ExpectedOutput = "  1  2  3  4\n  2  4  6  8\n  3  6  9 12\n  4  8 12 16",
                MustContain = ["for (", ",3}"],
                MustNotContain = ["12", "16"],
                Hint = "Each cell is row * col. Put the alignment inside the braces: $\"{row * col,3}\".",
                Solution = """
                    for (int row = 1; row <= 4; row++)
                    {
                        for (int col = 1; col <= 4; col++)
                        {
                            Console.Write($"{row * col,3}");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Down the stairs",
                Prompt = "Print a staircase going down: four `#` on the first row, then three, two and one. Write one `#` at a time.",
                StarterCode = """
                    // Print rows of 4, 3, 2 and 1 #.
                    """,
                ExpectedOutput = "####\n###\n##\n#",
                MustContain = ["for ("],
                MustNotContain = ["##"],
                Hint = "Let the outer loop count down from 4, and use its variable as the inner loop's limit.",
                Solution = """
                    for (int row = 4; row >= 1; row--)
                    {
                        for (int i = 0; i < row; i++)
                        {
                            Console.Write("#");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Floor by floor",
                Prompt = "A tower has 3 floors, and floor 1 has 1 room, floor 2 has 2 rooms and floor 3 has 3. Search every room, printing `Floor 2: room 1` and so on, and count them. Finally print `Rooms searched: 6` using your count.",
                StarterCode = """
                    // Search every room on floors 1 to 3, counting as you go.
                    """,
                ExpectedOutput = "Floor 1: room 1\nFloor 2: room 1\nFloor 2: room 2\nFloor 3: room 1\nFloor 3: room 2\nFloor 3: room 3\nRooms searched: 6",
                MustContain = ["for ("],
                MustNotContain = ["Floor 3: room", "6"],
                Hint = "Floor n has n rooms, so the inner loop's limit is the floor number. Keep the counter outside both loops.",
                Solution = """
                    int searched = 0;
                    for (int floor = 1; floor <= 3; floor++)
                    {
                        for (int room = 1; room <= floor; room++)
                        {
                            Console.WriteLine($"Floor {floor}: room {room}");
                            searched++;
                        }
                    }
                    Console.WriteLine($"Rooms searched: {searched}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The checkerboard",
                Prompt = "Print a 4 × 4 checkerboard of `#` and `.`, starting with `#` in the top-left corner, so the rows are `#.#.`, `.#.#`, `#.#.` and `.#.#`. Write one character at a time.",
                StarterCode = """
                    // Print the checkerboard.
                    """,
                ExpectedOutput = "#.#.\n.#.#\n#.#.\n.#.#",
                MustContain = ["for (", "% 2"],
                MustNotContain = ["#.#", ".#."],
                Hint = "Add the row and the column. A cell is # when that sum is even, and . when it's odd.",
                Solution = """
                    for (int row = 0; row < 4; row++)
                    {
                        for (int col = 0; col < 4; col++)
                        {
                            if ((row + col) % 2 == 0)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write(".");
                            }
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Critical pairs",
                Prompt = "Two six-sided dice score a critical when they add up to 10. List every pair that does, once each, with the smaller die first: `4 + 6`, then `5 + 5`. Use nested loops, and let the code find the pairs.",
                StarterCode = """
                    // List each pair of dice that adds up to 10, smaller die first.
                    """,
                ExpectedOutput = "4 + 6\n5 + 5",
                MustContain = ["for ("],
                MustNotContain = ["4 + 6", "5 + 5"],
                Hint = "Start the inner die at the outer die's value. Then each pair appears once, already with the smaller die first.",
                Solution = """
                    for (int a = 1; a <= 6; a++)
                    {
                        for (int b = a; b <= 6; b++)
                        {
                            if (a + b == 10)
                            {
                                Console.WriteLine($"{a} + {b}");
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
                Id = "1.8.6.d1",
                Prompt = "Should draw 2 rows of 3 dots: `...` and `...`. Instead, every dot lands on its own line.",
                BrokenCode = """
                    for (int row = 0; row < 2; row++)
                    {
                        for (int col = 0; col < 3; col++)
                        {
                            Console.Write(".");
                            Console.WriteLine();
                        }
                    }
                    """,
                ExpectedOutput = "...\n...",
                Hint = "A row ends once all its dots are written. Which loop finishes at the end of a row?",
                Solution = """
                    for (int row = 0; row < 2; row++)
                    {
                        for (int col = 0; col < 3; col++)
                        {
                            Console.Write(".");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.6.d2",
                Prompt = "Should print two rows of `+++`. The compiler says **CS0136: A local or parameter named 'i' cannot be declared in this scope because that name is used in an enclosing local scope to define a local or parameter**.",
                BrokenCode = """
                    for (int i = 1; i <= 2; i++)
                    {
                        for (int i = 1; i <= 3; i++)
                        {
                            Console.Write("+");
                        }
                        Console.WriteLine();
                    }
                    """,
                ExpectedOutput = "+++\n+++",
                Hint = "The outer i is still in scope inside the outer loop's body. Give the inner loop a name of its own.",
                Solution = """
                    for (int i = 1; i <= 2; i++)
                    {
                        for (int j = 1; j <= 3; j++)
                        {
                            Console.Write("+");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.6.d3",
                Prompt = "Should draw 3 rows of `[][]`. It draws the first row, then two empty lines.",
                BrokenCode = """
                    int row = 0;
                    int col = 0;
                    while (row < 3)
                    {
                        while (col < 2)
                        {
                            Console.Write("[]");
                            col++;
                        }
                        Console.WriteLine();
                        row++;
                    }
                    """,
                ExpectedOutput = "[][]\n[][]\n[][]",
                Hint = "After the first row, col is 2. What is it when the second row starts?",
                Solution = """
                    int row = 0;
                    while (row < 3)
                    {
                        int col = 0;
                        while (col < 2)
                        {
                            Console.Write("[]");
                            col++;
                        }
                        Console.WriteLine();
                        row++;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In nested loops, how often does the inner loop run all the way through?",
                null,
                ["Once for every pass of the outer loop", "Once in total", "Only on the outer loop's first pass", "Only after the outer loop has finished"],
                0,
                "Each outer pass runs the whole inner loop from the start."),
            new QuizQuestion(
                "How many times does the inner body run?",
                "for (int a = 0; a < 5; a++)\n{\n    for (int b = 0; b < 10; b++)\n    {\n        // here\n    }\n}",
                ["50", "15", "10", "5"],
                0,
                "Nested loops multiply: 5 outer passes × 10 inner passes."),
            new QuizQuestion(
                "When printing a grid, where does `Console.WriteLine()` go?",
                null,
                ["After the inner loop, inside the outer loop", "Inside the inner loop", "After both loops", "Before the outer loop"],
                0,
                "The inner loop writes one row; the WriteLine after it ends that row before the next begins."),
            new QuizQuestion(
                "Why can't the inner loop also declare `i`?",
                null,
                ["The outer i is still in scope, and C# won't let one name mean two variables there: CS0136", "Each program may only use i once", "i can only appear in the outer loop's condition", "It can: the inner i hides the outer one"],
                0,
                "Use a different name, like j or col. Loops side by side, not nested, can each have their own i."),
            new QuizQuestion(
                "A `break` in the inner loop leaves...",
                null,
                ["Only the inner loop; the outer loop carries on", "Both loops", "The whole program", "Only the outer loop"],
                0,
                "break leaves the loop it's directly in. Lesson 1.8.7 shows how to leave both."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.6.c1", "How do nested loops run?", "For every pass of the outer loop, the inner loop runs all the way through. 3 outer passes × 4 inner passes = 12 runs of the inner body."),
            new RecapCard("1.8.6.c2", "How do you print a grid?", "An outer loop for rows, an inner loop for columns using Console.Write, then Console.WriteLine() after the inner loop to end each row."),
            new RecapCard("1.8.6.c3", "Why does CS0136 appear in nested loops?", "The inner loop reused a name, like i, that the outer loop is still using. Give it its own name, like j or col."),
            new RecapCard("1.8.6.c4", "How do you make a triangle with nested loops?", "Make the inner loop's limit depend on the outer variable: for (int col = 1; col <= row; col++)."),
        ],
    };

    private static LessonContent LabeledBreakAndContinue() => new()
    {
        LessonId = "1.8.7",
        Concept = """
            `break` leaves only the loop it's in. Usually that's what you want, but searching a grid is different. When you find the treasure in row 1, `break` stops the search of row 1, and then the outer loop cheerfully starts on row 2.

            Some languages, such as Java and JavaScript, solve this with a **labeled break**: you name the outer loop and write `break outer;`. **C# has no labeled break or continue.** In C#, `break outer;` doesn't compile: the compiler reads `break`, expects the statement to end there, and reports **CS1002: ; expected**.

            Instead, C# gives you three ways to leave nested loops.

            **1. A flag.** A bool records that the job is done, and the outer loop checks it:

            ```
            bool found = false;
            for (int row = 0; row < 3 && !found; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    if (map[row * 4 + col] == '$')
                    {
                        found = true;
                        break;
                    }
                }
            }
            ```

            The `break` leaves the inner loop, and `!found` in the outer condition stops the outer one. It's plain, and it works with every kind of loop.

            **2. goto and a label.** A **label** is a name followed by a colon, placed in front of a statement. `goto` jumps straight to it:

            ```
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    if (map[row * 4 + col] == '$')
                    {
                        goto searchDone;
                    }
                }
            }
            searchDone:
            Console.WriteLine("Search over.");
            ```

            One jump leaves every loop at once. Leaving nested loops is the classic place where C# programmers accept a `goto`.

            **3. A method and return.** Put the loops in a method of their own, and `return` from it the moment you're done (unit 1.9). In everyday C#, this is often the cleanest of the three.

            Think of a search party combing a forest. A flag is a horn: whoever finds the lost traveller blows it, and every searcher listens for it before starting the next row of trees. A `goto` is a signal flare that sends everyone straight back to camp.

            **Continuing an outer loop** works the same way. Set a flag and `break` out of the inner loop, then let the outer loop check the flag and `continue`. Or `goto` a label at the very end of the outer loop's body.

            **The rules for goto:**

            - It can jump out of blocks and loops, but never **into** a block from outside. That, or a misspelled label, is **CS0159: No such label 'x' within the scope of the goto statement**.
            - A label needs a statement after it. At the end of a block, use the empty statement: `nextRow: ;`.
            - A label nothing jumps to is warning **CS0164: This label has not been referenced**. Two labels with the same name in one method is **CS0140**.
            - Use it sparingly. Code that jumps about freely is hard to follow. Keep `goto` for leaving nested loops, jumping forwards to just after them.

            **Common errors:**

            - **CS1002** on `break outer;`, a habit from another language.
            - A flag that's set but never checked, so the outer loop carries on.
            - **CS0159**: a typo in a label's name, or a jump into a block.
            """,
        UnderTheHood = """
            You've been using jumps all along without seeing them. In lesson 1.8.5, `break` and `continue` turned out to be jumps to labels the compiler makes for every loop. A `goto` to your own label compiles to the very same IL instruction, the unconditional branch `br`. In IL there are no loops at all, only branches: `for`, `while` and `foreach` are structure the compiler builds out of them for you.

            That structure is the point. In 1968, Edsger Dijkstra published a famous letter, "Go To Statement Considered Harmful", arguing that programs full of jumps are too hard to reason about. Loops, `if` and methods, each with one way in and one way out, became the normal way to write code, an idea called **structured programming**. C# kept `goto` for the rare cases where a jump is clearer, and fenced it in with rules.

            Those rules come from where labels live. A label's **scope** is the whole block it's declared in, including the blocks nested inside it. A `goto` can only see labels in its own block or in the blocks around it. So jumping outwards, out of loops, always works, and jumping into a block never does: from outside, the label isn't in scope. Labels also have a declaration space of their own, so a label can share its name with a variable without a clash.

            `goto` has one more legal home: inside a switch statement, `goto case 2;` and `goto default;` jump from one section to another.

            Languages with a labeled `break` give the "leave the outer loop" jump a structured name of its own. C# has no such statement, so a label placed just after the loops does the same job, and the flag and the method do it without any jump you can see.
            """,
        Examples =
        [
            new WorkedExample(
                "Leaving with a flag",
                """
                string map = "....." +
                             "..$.." +
                             ".....";
                int width = 5;
                int height = 3;
                bool found = false;

                for (int row = 0; row < height && !found; row++)
                {
                    for (int col = 0; col < width; col++)
                    {
                        if (map[row * width + col] == '$')
                        {
                            Console.WriteLine($"Treasure at row {row}, column {col}");
                            found = true;
                            break;
                        }
                    }
                }

                Console.WriteLine(found ? "Dig here!" : "Nothing buried.");
                """,
                """
                First, the map. It's 3 rows of 5 cells stored one row after another in a single string, so the cell at a row and column is at index `row * width + col`. Row 1, column 2 is index 7. Arrays (lesson 1.11.6) give you real grids later.

                Now the search:

                1. Row 0 has no `$`, so the inner loop runs to the end, and the outer loop checks `!found`: still true.
                2. In row 1, column 2 holds the `$`. The program prints it, sets `found` and breaks out of the inner loop.
                3. The outer loop's `row++` runs, then the check `row < height && !found` is false, so the outer loop ends too. Row 2 is never searched.

                It prints `Treasure at row 1, column 2` and `Dig here!`. Remove `&& !found` and add a second `$` in row 2 to see why the flag matters.
                """),
            new WorkedExample(
                "Leaving with goto",
                """
                string map = "....." +
                             "..$.." +
                             ".....";
                int width = 5;
                int height = 3;
                int checkedCells = 0;

                for (int row = 0; row < height; row++)
                {
                    for (int col = 0; col < width; col++)
                    {
                        checkedCells++;
                        if (map[row * width + col] == '$')
                        {
                            Console.WriteLine($"Treasure at row {row}, column {col}");
                            goto searchDone;
                        }
                    }
                }
                Console.WriteLine("Nothing buried.");

                searchDone:
                Console.WriteLine($"Cells checked: {checkedCells}");
                """,
                """
                The same search, leaving both loops with one jump.

                - `goto searchDone;` jumps straight to the line labelled `searchDone:`, skipping the rest of both loops and the `Nothing buried.` line.
                - If no treasure were found, the loops would finish normally, print `Nothing buried.`, and carry on through the label, which is just a name for a spot in the code.

                It checks 5 cells in row 0 and 3 in row 1, so it prints `Treasure at row 1, column 2` and then `Cells checked: 8`. Change the `$` to a `.` and run it again to see the other path.
                """),
            new WorkedExample(
                "Continuing the outer loop",
                """
                string shelves = "bbbb" +
                                 "bbXb" +
                                 "bsbb";
                int width = 4;

                for (int shelf = 0; shelf < 3; shelf++)
                {
                    bool cursed = false;
                    for (int slot = 0; slot < width; slot++)
                    {
                        if (shelves[shelf * width + slot] == 'X')
                        {
                            cursed = true;
                            break;
                        }
                    }

                    if (cursed)
                    {
                        Console.WriteLine($"Shelf {shelf}: cursed, skipped");
                        continue;
                    }
                    Console.WriteLine($"Shelf {shelf}: safe to read");
                }
                """,
                """
                In Java, this would be `continue outer;`: as soon as a cursed book (`X`) turns up, move on to the next shelf. In C#, a flag carries the news out of the inner loop.

                - `cursed` is declared inside the outer loop, so it starts at false for every shelf.
                - The inner loop sets it and breaks at the first `X`.
                - Back in the outer loop, `if (cursed)` decides whether to `continue` to the next shelf or carry on with this one.

                It prints `Shelf 0: safe to read`, `Shelf 1: cursed, skipped` and `Shelf 2: safe to read`. Move the `X` to the last shelf and predict the output.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                for (int i = 1; i <= 3; i++)
                {
                    for (int j = 1; j <= 3; j++)
                    {
                        if (i * j == 4)
                        {
                            goto done;
                        }
                        Console.Write(i * j + " ");
                    }
                }
                done:
                Console.WriteLine("stop");
                """,
                "What does this print?",
                ["1 2 3 2 stop", "1 2 3 stop", "1 2 3 2 6 3 6 9 stop", "1 2 3 2 4 stop"],
                0,
                "Row 1 prints 1 2 3. Row 2 prints 2, then 2 × 2 is 4, and goto leaves both loops before printing it."),
            new PredictQuestion(
                """
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        break outer;
                    }
                }
                """,
                "What happens?",
                ["It doesn't compile: C# has no labeled break", "It leaves both loops", "It leaves the inner loop only", "It runs forever"],
                0,
                "A break statement ends straight after the word break, so the compiler reports CS1002: ; expected. Use a flag or goto instead."),
            new PredictQuestion(
                """
                bool stop = false;
                int passes = 0;
                for (int i = 0; i < 5 && !stop; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        passes++;
                        if (i == 1 && j == 2)
                        {
                            stop = true;
                            break;
                        }
                    }
                }
                Console.WriteLine(passes);
                """,
                "What does this print?",
                ["8", "5", "7", "25"],
                0,
                "Row 0 runs all 5 passes. Row 1 runs 3 (j = 0, 1 and 2) before the flag stops both loops."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Stop at the key",
                Prompt = "The search finds the key (`k`), but the `break` only leaves the inner loop, so it searches row 2 as well and prints `Cells checked: 10`. Add a `bool found` flag that the outer loop checks, so the search stops at the key and prints `Cells checked: 6`.",
                StarterCode = """
                    string map = "...." +
                                 ".k.." +
                                 "....";
                    int width = 4;
                    int checkedCells = 0;

                    for (int row = 0; row < 3; row++)
                    {
                        for (int col = 0; col < width; col++)
                        {
                            checkedCells++;
                            if (map[row * width + col] == 'k')
                            {
                                Console.WriteLine($"Key at row {row}, column {col}");
                                break;
                            }
                        }
                    }

                    Console.WriteLine($"Cells checked: {checkedCells}");
                    """,
                ExpectedOutput = "Key at row 1, column 1\nCells checked: 6",
                MustContain = ["bool found"],
                MustNotContain = ["goto"],
                Hint = "Declare the flag before the loops, set it just before the break, and add && !found to the outer loop's condition.",
                Solution = """
                    string map = "...." +
                                 ".k.." +
                                 "....";
                    int width = 4;
                    int checkedCells = 0;
                    bool found = false;

                    for (int row = 0; row < 3 && !found; row++)
                    {
                        for (int col = 0; col < width; col++)
                        {
                            checkedCells++;
                            if (map[row * width + col] == 'k')
                            {
                                Console.WriteLine($"Key at row {row}, column {col}");
                                found = true;
                                break;
                            }
                        }
                    }

                    Console.WriteLine($"Cells checked: {checkedCells}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The rune-lock",
                Prompt = "A rune-lock opens when two dice multiply to 12. This prints every pair that does, but you only need the first. Add `goto found;` straight after the print, and put the label `found:` in front of the last line, so it prints `2 x 6 = 12` and `Search over.`",
                StarterCode = """
                    for (int a = 1; a <= 6; a++)
                    {
                        for (int b = 1; b <= 6; b++)
                        {
                            if (a * b == 12)
                            {
                                Console.WriteLine($"{a} x {b} = 12");
                            }
                        }
                    }
                    Console.WriteLine("Search over.");
                    """,
                ExpectedOutput = "2 x 6 = 12\nSearch over.",
                MustContain = ["goto found;", "found:"],
                MustNotContain = ["2 x 6"],
                Hint = "A label is the name and a colon on its own line, just above the statement it marks.",
                Solution = """
                    for (int a = 1; a <= 6; a++)
                    {
                        for (int b = 1; b <= 6; b++)
                        {
                            if (a * b == 12)
                            {
                                Console.WriteLine($"{a} x {b} = 12");
                                goto found;
                            }
                        }
                    }
                    found:
                    Console.WriteLine("Search over.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Clear rows",
                Prompt = "A row of the map is clear when it has no wall (`#`). For each row, use an inner loop with a flag and `break` to look for a wall, then `continue` the outer loop if there is one. Print `Row 0 is clear` and so on for the clear rows only.",
                StarterCode = """
                    string map = "...." +
                                 ".#.." +
                                 "...." +
                                 "#...";
                    int width = 4;
                    // Print each row that has no wall.
                    """,
                ExpectedOutput = "Row 0 is clear\nRow 2 is clear",
                MustContain = ["continue;", "break;"],
                MustNotContain = ["Row 0", "Row 2", "goto"],
                Hint = "Declare the flag inside the outer loop, so it starts at false for every row.",
                Solution = """
                    string map = "...." +
                                 ".#.." +
                                 "...." +
                                 "#...";
                    int width = 4;

                    for (int row = 0; row < 4; row++)
                    {
                        bool blocked = false;
                        for (int col = 0; col < width; col++)
                        {
                            if (map[row * width + col] == '#')
                            {
                                blocked = true;
                                break;
                            }
                        }

                        if (blocked)
                        {
                            continue;
                        }
                        Console.WriteLine($"Row {row} is clear");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.7.e4",
                Tier = ExerciseTier.Stretch,
                Title = "A Java habit",
                Prompt = "This search was copied from a Java program, where `break outer;` leaves both loops. C# has no labeled break, so it fails with **CS1002: ; expected**. Rewrite the exit with `goto` and a label in front of the last line, and remove the `outer:` label, so it prints `x at 1,1` and `Done`.",
                StarterCode = """
                    string grid = "mzq" +
                                  "rxk" +
                                  "wpd";

                    outer:
                    for (int row = 0; row < 3; row++)
                    {
                        for (int col = 0; col < 3; col++)
                        {
                            if (grid[row * 3 + col] == 'x')
                            {
                                Console.WriteLine($"x at {row},{col}");
                                break outer;
                            }
                        }
                    }
                    Console.WriteLine("Done");
                    """,
                ExpectedOutput = "x at 1,1\nDone",
                MustContain = ["goto "],
                MustNotContain = ["break outer"],
                Hint = "In C#, the label goes where you want to land, not on the loop you're leaving.",
                Solution = """
                    string grid = "mzq" +
                                  "rxk" +
                                  "wpd";

                    for (int row = 0; row < 3; row++)
                    {
                        for (int col = 0; col < 3; col++)
                        {
                            if (grid[row * 3 + col] == 'x')
                            {
                                Console.WriteLine($"x at {row},{col}");
                                goto done;
                            }
                        }
                    }
                    done:
                    Console.WriteLine("Done");
                    """,
            },
            new Exercise
            {
                Id = "1.8.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Gold before the trap",
                Prompt = "A thief collects gold (`$`) row by row, but the first trap (`^`) ends the whole raid. The `break` only ends the current row, so the gold after the trap is counted too. Make the trap end both loops, with a flag or with `goto`, so it prints `Gold before the trap: 2`.",
                StarterCode = """
                    string map = "..$." +
                                 "$.^$" +
                                 "$$..";
                    int width = 4;
                    int gold = 0;

                    for (int row = 0; row < 3; row++)
                    {
                        for (int col = 0; col < width; col++)
                        {
                            char cell = map[row * width + col];
                            if (cell == '^')
                            {
                                break;
                            }
                            if (cell == '$')
                            {
                                gold++;
                            }
                        }
                    }

                    Console.WriteLine($"Gold before the trap: {gold}");
                    """,
                ExpectedOutput = "Gold before the trap: 2",
                MustNotContain = ["2"],
                Hint = "With goto, the label goes in front of the final WriteLine. With a flag, set it before the break and check it in the outer loop's condition.",
                Solution = """
                    string map = "..$." +
                                 "$.^$" +
                                 "$$..";
                    int width = 4;
                    int gold = 0;

                    for (int row = 0; row < 3; row++)
                    {
                        for (int col = 0; col < width; col++)
                        {
                            char cell = map[row * width + col];
                            if (cell == '^')
                            {
                                goto raidOver;
                            }
                            if (cell == '$')
                            {
                                gold++;
                            }
                        }
                    }

                    raidOver:
                    Console.WriteLine($"Gold before the trap: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The builders' square",
                Prompt = """
                    The builders of the old ruins made right angles with knotted ropes: three lengths a, b and c where `a * a + b * b == c * c`.

                    Search lengths from 1 to 10 with three nested `for` loops, each starting above the one before (`b = a + 1`, `c = b + 1`). Print the first set you find as `3, 4, 5`, and leave all three loops at once with `goto`. After the label, print `The corner is square.`
                    """,
                StarterCode = """
                    // Find the first a, b and c, each from 1 to 10, with a * a + b * b == c * c.
                    """,
                ExpectedOutput = "3, 4, 5\nThe corner is square.",
                MustContain = ["goto "],
                MustNotContain = ["3, 4, 5"],
                Hint = "One goto leaves any number of loops. Put the label in front of the last WriteLine.",
                Solution = """
                    for (int a = 1; a <= 10; a++)
                    {
                        for (int b = a + 1; b <= 10; b++)
                        {
                            for (int c = b + 1; c <= 10; c++)
                            {
                                if (a * a + b * b == c * c)
                                {
                                    Console.WriteLine($"{a}, {b}, {c}");
                                    goto measured;
                                }
                            }
                        }
                    }
                    measured:
                    Console.WriteLine("The corner is square.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.7.e7",
                Tier = ExerciseTier.Challenge,
                Title = "The clear column",
                Prompt = "Find the first column of the map with no wall (`#`) from top to bottom. Loop over the columns on the outside and the rows on the inside. Stop at a wall in a column, and stop everything at the first clear one. Print `Column 1 is clear`, using your variable, or `No clear column` if there isn't one.",
                StarterCode = """
                    string map = "#..#" +
                                 "..##" +
                                 "#.#.";
                    int width = 4;
                    int height = 3;
                    // Find the first column with no wall.
                    """,
                ExpectedOutput = "Column 1 is clear",
                MustNotContain = ["Column 1"],
                Hint = "Two pieces of news travel outwards: a wall in this column (a flag reset for every column) and a clear column found (a variable that starts at -1 and stops the outer loop).",
                Solution = """
                    string map = "#..#" +
                                 "..##" +
                                 "#.#.";
                    int width = 4;
                    int height = 3;
                    int clearColumn = -1;

                    for (int col = 0; col < width && clearColumn == -1; col++)
                    {
                        bool blocked = false;
                        for (int row = 0; row < height; row++)
                        {
                            if (map[row * width + col] == '#')
                            {
                                blocked = true;
                                break;
                            }
                        }

                        if (!blocked)
                        {
                            clearColumn = col;
                        }
                    }

                    if (clearColumn == -1)
                    {
                        Console.WriteLine("No clear column");
                    }
                    else
                    {
                        Console.WriteLine($"Column {clearColumn} is clear");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.7.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Too deadly",
                Prompt = """
                    Each row of `routes` is a patrol route, and each digit is the danger of one step. A route with a 9 in it is too deadly to walk at all.

                    The code adds up every route. Change it so that at a 9, it prints `Route 1: too deadly` (with the route number) and jumps on to the next route with `goto nextRoute;`. Put the label at the very end of the outer loop's body, followed by the empty statement: `nextRoute: ;`. The output should be `Route 0: danger 6`, `Route 1: too deadly` and `Route 2: danger 7`.
                    """,
                StarterCode = """
                    string routes = "1230" +
                                    "2914" +
                                    "3112";
                    int width = 4;

                    for (int route = 0; route < 3; route++)
                    {
                        int danger = 0;
                        for (int step = 0; step < width; step++)
                        {
                            int value = routes[route * width + step] - '0';
                            danger += value;
                        }
                        Console.WriteLine($"Route {route}: danger {danger}");
                    }
                    """,
                ExpectedOutput = "Route 0: danger 6\nRoute 1: too deadly\nRoute 2: danger 7",
                MustContain = ["goto nextRoute;", "nextRoute:"],
                MustNotContain = ["Route 1"],
                Hint = "Check for the 9 before adding the value. The label goes after the danger WriteLine, just before the outer loop's closing brace.",
                Solution = """
                    string routes = "1230" +
                                    "2914" +
                                    "3112";
                    int width = 4;

                    for (int route = 0; route < 3; route++)
                    {
                        int danger = 0;
                        for (int step = 0; step < width; step++)
                        {
                            int value = routes[route * width + step] - '0';
                            if (value == 9)
                            {
                                Console.WriteLine($"Route {route}: too deadly");
                                goto nextRoute;
                            }
                            danger += value;
                        }
                        Console.WriteLine($"Route {route}: danger {danger}");
                    nextRoute: ;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.7.d1",
                Prompt = "The ritual must happen at the first hour when day × hour is 6, so this should print only `Day 2, hour 3`. The code sets a flag, but it prints a second time anyway.",
                BrokenCode = """
                    bool found = false;
                    for (int day = 1; day <= 3; day++)
                    {
                        for (int hour = 1; hour <= 4; hour++)
                        {
                            if (day * hour == 6)
                            {
                                Console.WriteLine($"Day {day}, hour {hour}");
                                found = true;
                                break;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Day 2, hour 3",
                Hint = "Setting the flag does nothing on its own. Which loop needs to look at it?",
                Solution = """
                    bool found = false;
                    for (int day = 1; day <= 3 && !found; day++)
                    {
                        for (int hour = 1; hour <= 4; hour++)
                        {
                            if (day * hour == 6)
                            {
                                Console.WriteLine($"Day {day}, hour {hour}");
                                found = true;
                                break;
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.7.d2",
                Prompt = "Should print `Stairs at 1,1` and then `Search over.` The compiler says **CS0159: No such label 'finsh' within the scope of the goto statement**.",
                BrokenCode = """
                    string map = "..." +
                                 ".>." +
                                 "...";

                    for (int row = 0; row < 3; row++)
                    {
                        for (int col = 0; col < 3; col++)
                        {
                            if (map[row * 3 + col] == '>')
                            {
                                Console.WriteLine($"Stairs at {row},{col}");
                                goto finsh;
                            }
                        }
                    }
                    finish:
                    Console.WriteLine("Search over.");
                    """,
                ExpectedOutput = "Stairs at 1,1\nSearch over.",
                Hint = "Compare the name after goto with the label, letter by letter.",
                Solution = """
                    string map = "..." +
                                 ".>." +
                                 "...";

                    for (int row = 0; row < 3; row++)
                    {
                        for (int col = 0; col < 3; col++)
                        {
                            if (map[row * 3 + col] == '>')
                            {
                                Console.WriteLine($"Stairs at {row},{col}");
                                goto finish;
                            }
                        }
                    }
                    finish:
                    Console.WriteLine("Search over.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Does C# have a labeled break, like `break outer;` in Java?",
                null,
                ["No. Use a flag, goto with a label, or a method you return from", "Yes, exactly as in Java", "Yes, but it's written break(outer);", "Only inside switch statements"],
                0,
                "break outer; is CS1002 in C#. The three alternatives all leave nested loops cleanly."),
            new QuizQuestion(
                "What is a label in C#?",
                null,
                ["A name and a colon in front of a statement, which goto can jump to", "A comment that names a loop", "A variable that holds a line number", "Text shown above a loop in the editor"],
                0,
                "searchDone: Console.WriteLine(...); marks that statement as a place to jump to."),
            new QuizQuestion(
                "With the flag way, what stops the outer loop?",
                null,
                ["Its condition, or an if after the inner loop, checks the flag", "The inner break leaves both loops", "Setting the flag ends the program", "The flag makes the inner loop run backwards"],
                0,
                "A flag is only a message. Something in the outer loop has to read it."),
            new QuizQuestion(
                "Which jump does C# refuse?",
                null,
                ["A goto into a block from outside it", "A goto out of two loops", "A goto forward past several statements", "A goto to a label in the same block"],
                0,
                "From outside a block, its labels aren't in scope, so it's CS0159. Jumping outwards is fine."),
            new QuizQuestion(
                "A label sits at the very end of a loop's body, just before the `}`. What must follow it?",
                null,
                ["A statement, such as the empty statement ;", "Nothing", "Another label", "A break"],
                0,
                "A label always marks a statement. nextRoute: ; marks an empty one at the end of the body."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.7.c1", "Has C# got labeled break or continue?", "No. break outer; doesn't compile (CS1002). Use a flag, goto with a label, or a method you return from (unit 1.9)."),
            new RecapCard("1.8.7.c2", "How does the flag way leave nested loops?", "Set bool found = true and break the inner loop. The outer loop's condition checks !found, so it stops too."),
            new RecapCard("1.8.7.c3", "How do you leave nested loops with goto?", "Put a label after the loops (done: in front of a statement) and write goto done; inside. goto can jump out of blocks, never into one."),
            new RecapCard("1.8.7.c4", "How do you continue an outer loop?", "Set a flag and break the inner loop, then check the flag in the outer loop and continue. Or goto a label at the end of the outer body, such as next: ;"),
        ],
    };

    private static LessonContent AvoidingInfiniteLoops() => new()
    {
        LessonId = "1.8.8",
        Concept = """
            An **infinite loop** is a loop whose condition never becomes false, with nothing inside to break out of it. The program doesn't crash and doesn't finish. It just keeps going, using a processor core flat out, until something stops it. In Sharpen, that something is the **Stop** button. When Sharpen checks an exercise, it gives up after 10 seconds and tells you: "The program ran for over 10 seconds. Is there a loop that never ends?"

            Picture a guard ordered to patrol the walls until he's relieved, when nobody remembers to send anyone. He isn't doing anything wrong. He's doing exactly what he was told, forever.

            **Ask every loop one question: what makes it stop?** Something in the body has to move the condition towards false. Most infinite loops break that rule in one of these ways:

            1. **No update.** `while (torch > 0)`, with no `torch--` anywhere in the body.
            2. **An update in the wrong direction.** `depth -= 10` in a loop waiting for `depth` to reach 30.
            3. **A skipped update.** In a `while` loop, a `continue` before the update jumps straight back to the condition (lesson 1.8.5).
            4. **Jumping over the target.** `for (int gold = 0; gold != 25; gold += 10)` goes 0, 10, 20, 30... and is never exactly 25.
            5. **Doubles that never land.** 0.1 can't be stored exactly (lesson 1.5.6), so adding it ten times gives 0.9999999999999999, and `x != 1.0` stays true forever.
            6. **A stray semicolon.** In `while (count > 0);`, the empty statement is the whole body, so nothing changes `count`. The compiler warns with **CS0642: Possible mistaken empty statement**.
            7. **Input that runs out.** A loop waiting for `quit` keeps going once `ReadLine` starts returning null.

            **Habits that prevent them:**

            - **Count with `for`.** All three parts sit on one line, where a missing or backwards update is easy to spot.
            - **Compare with `<` or `>`, not `!=`.** `gold < 25` still stops if `gold` jumps past 25.
            - **Count with ints.** Need tenths? Loop over an int from 1 to 10, and divide by 10.0 where you use it.
            - **Update before any `continue`** in a `while` loop.
            - **Check for null** when reading input.
            - **Add a safety cap** when a loop might never reach its goal, like a fight with a monster that heals as fast as you hurt it. A cap is a second condition with a hard limit: `while (trollHealth > 0 && turn < MaxTurns)`. After the loop, check which condition ended it.
            - **Read the warnings.** CS0642, and CS0162 for unreachable code after a `while (true)` with no `break`, are often the first sign.

            **Some loops are meant to run forever.** A game's main loop (unit 5.1) and a menu that runs until the player quits are `while (true)` loops on purpose. The difference is that they have a clear way out, a `break` or a `return`, and you can point at it.

            **Common errors:**

            - "The program ran for over 10 seconds": a loop that never ends. Find the variable in its condition and check that every pass moves it towards the exit.
            - **CS0642**: a `;` straight after `while (...)` or `for (...)`.
            """,
        UnderTheHood = """
            Why doesn't the compiler simply tell you when a loop never ends? Because it can't, in general. In 1936, Alan Turing proved that no program can look at every possible program and correctly decide whether it finishes. This is the **halting problem**, and it means any check like that can only ever catch some cases.

            So the C# compiler catches a few obvious ones and warns:

            - **CS0642** for an empty statement straight after `while (...)`, `for (...)` or `if (...)`.
            - **CS0162: Unreachable code detected** for code after a `while (true)` with no reachable `break`. The compiler knows that loop can't end, so nothing after it can run.
            - **CS0652** when a comparison can never be false because of its type. In `for (byte b = 0; b < 256; b++)`, a byte can never reach 256: it wraps from 255 back to 0 instead, as you saw in lesson 1.4.5, so the loop never ends.

            Overflow can also end a loop that looks infinite. `for (int i = 1; i > 0; i++)` keeps adding 1 until `i` passes `int.MaxValue` and wraps round to a negative number, which ends the loop after about 2.1 billion passes. In a `checked` context (lesson 1.5.5), the same overflow throws an OverflowException instead. Neither is a good way to end a loop.

            Here's how Sharpen stops a loop that won't stop. When you tap Run, Sharpen compiles a copy of your code with a small check added at the start of every loop body: `while`, `do`, `for` and `foreach`. Even an empty body gets one, because Sharpen wraps it in a block first. When you tap Stop, or a check passes its 10 seconds, the next pass through any loop body ends the program. The check costs a tiny amount of time on each pass, but it means a runaway loop never freezes the app. Your own code isn't changed, and errors still point at the lines you wrote.

            On a computer, a console program stuck in an infinite loop is usually stopped with Ctrl+C. A loop that adds to a string or a collection on every pass can also run out of memory and crash with an OutOfMemoryException.
            """,
        Examples =
        [
            new WorkedExample(
                "A safety cap",
                """
                const int MaxTurns = 20;
                int golemHealth = 45;
                int turn = 0;

                while (golemHealth > 0 && turn < MaxTurns)
                {
                    turn++;
                    golemHealth -= 9;
                    golemHealth += 9;
                }

                if (golemHealth > 0)
                {
                    Console.WriteLine($"After {turn} turns the golem still stands. Time to find another way.");
                }
                else
                {
                    Console.WriteLine($"The golem crumbles on turn {turn}.");
                }
                """,
                """
                Your hammer takes 9 health a turn, and the golem's stone mends 9 a turn. Its health never changes, so `golemHealth > 0` is true forever.

                - The cap, `turn < MaxTurns`, is the second half of the condition. On turn 20 it becomes false, and the loop ends whatever the golem's health.
                - After the loop, the `if` asks which condition ended it. Health left means the cap did, so the fight was hopeless.

                It prints `After 20 turns the golem still stands. Time to find another way.` In Emberfall's terms, that's the moment to offer the player something else: fleeing, or a different approach. Change the mending to 6 and the golem crumbles on turn 15.
                """),
            new WorkedExample(
                "A loop that's meant to run forever",
                """
                int turn = 0;

                while (true)
                {
                    string? command = Console.ReadLine();
                    if (command == null || command == "quit")
                    {
                        break;
                    }
                    turn++;
                    Console.WriteLine($"Turn {turn}: you {command}.");
                }

                Console.WriteLine($"You played {turn} turns.");
                """,
                """
                This is the shape of a game's main loop: keep taking turns until the player stops. `while (true)` is deliberate here, and the way out is easy to point at.

                - `quit` ends the game the normal way.
                - `command == null` ends it when the input runs out. Without that check, the loop would spin forever, printing `Turn 2: you .` and so on.

                Run it and type `wait`, `rest` and `quit`. It prints `Turn 1: you wait.`, `Turn 2: you rest.` and `You played 2 turns.`
                """),
            new WorkedExample(
                "Counting tenths with an int",
                """
                for (int tenths = 1; tenths <= 10; tenths++)
                {
                    double thickness = tenths / 10.0;
                    Console.Write($"{thickness:0.0} ");
                }
                Console.WriteLine();
                """,
                """
                A potion thickens by 0.1 with each stir, up to 1.0. The tempting version counts with the double itself:

                ```
                for (double x = 0.1; x != 1.0; x += 0.1)
                ```

                That never ends. After ten additions `x` is 0.9999999999999999, not 1.0, so `!=` stays true.

                This version counts with an int, which is always exact, and works out the double from it on each pass. It prints `0.1 0.2 0.3 0.4 0.5 0.6 0.7 0.8 0.9 1.0` and stops after exactly ten passes. The `:0.0` format (lesson 1.6.4) shows one decimal place, so 1 prints as `1.0`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int i = 0;
                while (i < 3)
                {
                    Console.Write(i);
                }
                """,
                "What happens?",
                ["It prints 0 forever", "It prints 012", "It prints 0 once", "It doesn't compile"],
                0,
                "Nothing in the body changes i, so i < 3 is true on every check."),
            new PredictQuestion(
                """
                int n = 10;
                while (n > 0);
                {
                    n--;
                }
                Console.WriteLine("done");
                """,
                "What happens?",
                ["It loops forever and prints nothing: the ; is the whole loop body", "It prints done", "It prints done ten times", "Error CS1002"],
                0,
                "The block after the ; isn't part of the loop. The compiler warns with CS0642."),
            new PredictQuestion(
                """
                int passes = 0;
                for (double x = 0; x < 1.0; x += 0.1)
                {
                    passes++;
                }
                Console.WriteLine(passes);
                """,
                "What does this print?",
                ["11", "10", "9", "Nothing: it never ends"],
                0,
                "After ten additions x is 0.9999999999999999, which is still below 1.0, so there's an eleventh pass. < saves it from running forever, but the count is still off."),
            new PredictQuestion(
                """
                int count = 0;
                for (int i = 0; i != 7; i += 2)
                {
                    count++;
                }
                Console.WriteLine(count);
                """,
                "What happens?",
                ["It never finishes: i is always even, so it's never 7", "It prints 3", "It prints 4", "It prints 7"],
                0,
                "i goes 0, 2, 4, 6, 8... and jumps straight past 7. Use i < 7 instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.8.e1",
                Tier = ExerciseTier.Core,
                Title = "The torch that never went out",
                Prompt = "A safety cap, `passes < 50`, is the only thing stopping this loop, so it prints the same line 50 times. Add the missing update so the torch burns down: `Hours left: 3`, then `2` and `1`, then `The torch goes out.` Keep the cap.",
                StarterCode = """
                    int torch = 3;
                    int passes = 0;

                    while (torch > 0 && passes < 50)
                    {
                        passes++;
                        Console.WriteLine($"The torch burns. Hours left: {torch}");
                    }
                    Console.WriteLine("The torch goes out.");
                    """,
                ExpectedOutput = "The torch burns. Hours left: 3\nThe torch burns. Hours left: 2\nThe torch burns. Hours left: 1\nThe torch goes out.",
                MustContain = ["torch--"],
                MustNotContain = ["Hours left: 2"],
                Hint = "Which variable does the condition wait on? Nothing in the body changes it.",
                Solution = """
                    int torch = 3;
                    int passes = 0;

                    while (torch > 0 && passes < 50)
                    {
                        passes++;
                        Console.WriteLine($"The torch burns. Hours left: {torch}");
                        torch--;
                    }
                    Console.WriteLine("The torch goes out.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Can't miss",
                Prompt = """
                    This loop never ends, because `gold` goes 0, 10, 20, 30... and is never exactly 25:

                    ```
                    for (int gold = 0; gold != 25; gold += 10)
                    {
                        Console.WriteLine($"Gold: {gold}");
                    }
                    ```

                    Write it so it can't miss, comparing with `<` instead of `!=`. It should print `Gold: 0`, `Gold: 10` and `Gold: 20`.
                    """,
                StarterCode = """
                    // Write the loop so it stops even when gold jumps past 25.
                    """,
                ExpectedOutput = "Gold: 0\nGold: 10\nGold: 20",
                MustContain = ["for (", "< 25"],
                MustNotContain = ["!="],
                Hint = "Keep the same three parts, and change only the comparison.",
                Solution = """
                    for (int gold = 0; gold < 25; gold += 10)
                    {
                        Console.WriteLine($"Gold: {gold}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e3",
                Tier = ExerciseTier.Core,
                Title = "The troll that heals",
                Prompt = "This troll heals faster than you can hurt it. Each turn, add one to `turn`, take 12 from `trollHealth` for your hit, then add 15 for its healing. Loop while the troll has health **and** `turn` is below `MaxTurns`. After the loop, if the troll still has health, print `The troll still stands after 10 turns, with 70 health.` using your variables; otherwise print `The troll falls on turn 4.` with the real turn.",
                StarterCode = """
                    const int MaxTurns = 10;
                    int trollHealth = 40;
                    int turn = 0;
                    // Fight with a safety cap, then report.
                    """,
                ExpectedOutput = "The troll still stands after 10 turns, with 70 health.",
                MustContain = ["< MaxTurns"],
                MustNotContain = ["70", "after 10"],
                Hint = "The condition has two parts joined with &&. After the loop, trollHealth > 0 tells you the cap ended it.",
                Solution = """
                    const int MaxTurns = 10;
                    int trollHealth = 40;
                    int turn = 0;

                    while (trollHealth > 0 && turn < MaxTurns)
                    {
                        turn++;
                        trollHealth -= 12;
                        trollHealth += 15;
                    }

                    if (trollHealth > 0)
                    {
                        Console.WriteLine($"The troll still stands after {turn} turns, with {trollHealth} health.");
                    }
                    else
                    {
                        Console.WriteLine($"The troll falls on turn {turn}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Stir with an int",
                Prompt = """
                    This potion recipe never finishes, because adding 0.1 ten times doesn't give exactly 1.0:

                    ```
                    for (double thickness = 0.1; thickness != 1.0; thickness += 0.1)
                    ```

                    Loop over an int, `tenths`, from 1 to 10 instead, and work out the thickness as `tenths / 10.0`. Print `Thickness 0.1` up to `Thickness 1.0`, using the format `:0.0` so every line has one decimal place.
                    """,
                StarterCode = """
                    // Count tenths with an int from 1 to 10.
                    """,
                ExpectedOutput = "Thickness 0.1\nThickness 0.2\nThickness 0.3\nThickness 0.4\nThickness 0.5\nThickness 0.6\nThickness 0.7\nThickness 0.8\nThickness 0.9\nThickness 1.0",
                MustContain = ["for (int", "10.0"],
                MustNotContain = ["double", "!=", "+= 0.1"],
                Hint = "The format goes after a colon inside the braces: {tenths / 10.0:0.0}.",
                Solution = """
                    for (int tenths = 1; tenths <= 10; tenths++)
                    {
                        Console.WriteLine($"Thickness {tenths / 10.0:0.0}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Weather the storm",
                Prompt = """
                    This march never ends. On day 3, `continue` jumps straight back to the condition and skips `day++`, so it's day 3 forever:

                    ```
                    int day = 1;
                    while (day <= 5)
                    {
                        if (day == 3)
                        {
                            Console.WriteLine("Day 3: a storm, so you shelter.");
                            continue;
                        }
                        Console.WriteLine($"Day {day}: you march.");
                        day++;
                    }
                    ```

                    Rewrite it as a `for` loop, keeping the `continue`: in a `for` loop, `continue` still runs the iterator. It should print `Day 1: you march.` to `Day 5: you march.`, with `Day 3: a storm, so you shelter.` in the middle.
                    """,
                StarterCode = """
                    // Rewrite the march as a for loop.
                    """,
                ExpectedOutput = "Day 1: you march.\nDay 2: you march.\nDay 3: a storm, so you shelter.\nDay 4: you march.\nDay 5: you march.",
                MustContain = ["for (", "continue;"],
                MustNotContain = ["Day 2", "Day 4"],
                Hint = "Move the set-up, the condition and day++ into the for loop's brackets. The body keeps the if and the march line.",
                Solution = """
                    for (int day = 1; day <= 5; day++)
                    {
                        if (day == 3)
                        {
                            Console.WriteLine($"Day {day}: a storm, so you shelter.");
                            continue;
                        }
                        Console.WriteLine($"Day {day}: you march.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "When the input runs out",
                Prompt = "The check types `look` and `rest` and then nothing more, so `ReadLine` starts returning null. Without the safety cap this loop would never end; with it, it prints three empty commands. Make it stop when the input runs out, so it prints `> look`, `> rest` and `Input ended.`",
                StarterCode = """
                    int turns = 0;
                    string? command = Console.ReadLine();

                    while (command != "quit" && turns < 5)
                    {
                        turns++;
                        Console.WriteLine($"> {command}");
                        command = Console.ReadLine();
                    }
                    Console.WriteLine("Input ended.");
                    """,
                Input = ["look", "rest"],
                ExpectedOutput = "> look\n> rest\nInput ended.",
                MustContain = ["null"],
                MustNotContain = ["\"look", "\"rest"],
                Hint = "Add a third part to the condition, joined with &&.",
                Solution = """
                    int turns = 0;
                    string? command = Console.ReadLine();

                    while (command != null && command != "quit" && turns < 5)
                    {
                        turns++;
                        Console.WriteLine($"> {command}");
                        command = Console.ReadLine();
                    }
                    Console.WriteLine("Input ended.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "All the runes",
                Prompt = """
                    The rune chart has 256 runes, numbered 0 to 255. This loop to add up their numbers never ends, because a byte can't hold 256: after 255 it wraps back to 0. The compiler even warns about it with **CS0652**.

                    ```
                    for (byte rune = 0; rune < 256; rune++)
                    ```

                    Count with an int instead, add every number from 0 to 255 to a total, and print `Sum: 32640`.
                    """,
                StarterCode = """
                    // Add up the rune numbers 0 to 255.
                    """,
                ExpectedOutput = "Sum: 32640",
                MustContain = ["for (int"],
                MustNotContain = ["byte", "32640"],
                Hint = "An int has room for 256 and far beyond. Keep the total in an int declared before the loop.",
                Solution = """
                    int sum = 0;
                    for (int rune = 0; rune < 256; rune++)
                    {
                        sum += rune;
                    }
                    Console.WriteLine($"Sum: {sum}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The wandering wisp",
                Prompt = """
                    A wisp hops between numbered stones. From an even stone it hops to half the number; from an odd stone, to 3 × the number + 1. Mathematicians believe every path reaches stone 1 in the end, but nobody has ever proved it, so a loop that waits for stone 1 needs a safety cap.

                    Start at stone 27. Loop while the wisp isn't on stone 1 and has made fewer than `MaxHops` hops. Afterwards, print `Reached stone 1 in 16 hops` (with the real count) if it got there, or `Gave up after 100 hops, on stone 53` if it didn't, using your variables.
                    """,
                StarterCode = """
                    const int MaxHops = 100;
                    int stone = 27;
                    int hops = 0;
                    // Hop until stone 1 or the cap.
                    """,
                ExpectedOutput = "Gave up after 100 hops, on stone 53",
                MustContain = ["< MaxHops"],
                MustNotContain = ["53"],
                Hint = "stone % 2 == 0 means even. After the loop, stone == 1 tells you which ending to print. Try starting at 7 too: it reaches stone 1 in 16 hops.",
                Solution = """
                    const int MaxHops = 100;
                    int stone = 27;
                    int hops = 0;

                    while (stone != 1 && hops < MaxHops)
                    {
                        if (stone % 2 == 0)
                        {
                            stone /= 2;
                        }
                        else
                        {
                            stone = 3 * stone + 1;
                        }
                        hops++;
                    }

                    if (stone == 1)
                    {
                        Console.WriteLine($"Reached stone 1 in {hops} hops");
                    }
                    else
                    {
                        Console.WriteLine($"Gave up after {hops} hops, on stone {stone}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.8.d1",
                Prompt = "Should print `You light a lantern.` three times, then `The hall is lit.` Instead it runs until it's stopped with **The program ran for over 10 seconds. Is there a loop that never ends?** The compiler also warns **CS0642: Possible mistaken empty statement**.",
                BrokenCode = """
                    int lanterns = 3;
                    while (lanterns > 0);
                    {
                        Console.WriteLine("You light a lantern.");
                        lanterns--;
                    }
                    Console.WriteLine("The hall is lit.");
                    """,
                ExpectedOutput = "You light a lantern.\nYou light a lantern.\nYou light a lantern.\nThe hall is lit.",
                Hint = "Look at the very end of the while line. What is the loop's body?",
                Solution = """
                    int lanterns = 3;
                    while (lanterns > 0)
                    {
                        Console.WriteLine("You light a lantern.");
                        lanterns--;
                    }
                    Console.WriteLine("The hall is lit.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.8.d2",
                Prompt = "A climber goes down a well to a ledge at depth 30, 10 at a time, so this should print `Reached depth 30 in 3 steps.` The safety cap stopped it looping forever, but it prints `Reached depth -100 in 10 steps.`",
                BrokenCode = """
                    int depth = 0;
                    int steps = 0;
                    while (depth < 30 && steps < 10)
                    {
                        depth -= 10;
                        steps++;
                    }
                    Console.WriteLine($"Reached depth {depth} in {steps} steps.");
                    """,
                ExpectedOutput = "Reached depth 30 in 3 steps.",
                Hint = "The loop waits for depth to reach 30. Which way is depth moving?",
                Solution = """
                    int depth = 0;
                    int steps = 0;
                    while (depth < 30 && steps < 10)
                    {
                        depth += 10;
                        steps++;
                    }
                    Console.WriteLine($"Reached depth {depth} in {steps} steps.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the one question to ask of every loop?",
                null,
                ["What makes it stop?", "How fast is it?", "Should it be for or while?", "How many variables does it declare?"],
                0,
                "Something in the body must move the condition towards false, or there must be a break you can point at."),
            new QuizQuestion(
                "Why is `while (count > 0);` dangerous?",
                null,
                ["The ; is the whole body, so nothing changes count and it can loop forever", "It's a compile error", "It runs the block after it once", "It counts down twice as fast"],
                0,
                "The compiler only warns (CS0642), so the program runs, and hangs."),
            new QuizQuestion(
                "Why prefer `i < 10` over `i != 10` when counting?",
                null,
                ["< still stops if i jumps past 10; != only stops on exactly 10", "!= is slower", "!= doesn't work with ints", "< checks the condition twice"],
                0,
                "With a step of 3, i goes 0, 3, 6, 9, 12 and never equals 10."),
            new QuizQuestion(
                "What is a safety cap?",
                null,
                ["A second condition with a hard limit, like turn < MaxTurns, so the loop ends even if its goal is never reached", "A try and catch around the loop", "A comment warning that the loop might not end", "Another name for the Stop button"],
                0,
                "After a capped loop, check which condition ended it, and act on that."),
            new QuizQuestion(
                "Why does `for (double x = 0; x != 1.0; x += 0.1)` never end?",
                null,
                ["0.1 can't be stored exactly, so x is never exactly 1.0", "A double can't hold 1.0", "x += 0.1 rounds down to 0", "The loop needs braces"],
                0,
                "After ten additions x is 0.9999999999999999. Count with an int and divide."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.8.c1", "What causes most infinite loops?", "A condition that never becomes false: a missing or backwards update, an update skipped by continue, != jumping past its target, a double that never lands, or a stray ; after while."),
            new RecapCard("1.8.8.c2", "What's a safety cap?", "A second condition with a hard limit, like turn < MaxTurns, so a loop ends even if its goal is never reached. Afterwards, check which condition ended it."),
            new RecapCard("1.8.8.c3", "How does Sharpen stop a runaway loop?", "You tap Stop. Sharpen adds a stop check to every loop body in the copy of your code that runs, and exercise checks give up after 10 seconds."),
            new RecapCard("1.8.8.c4", "Should a loop count with a double?", "No. Count with an int and work out the double from it, because 0.1 added ten times isn't exactly 1.0."),
        ],
    };

    private static LessonContent LoopPatterns() => new()
    {
        LessonId = "1.8.9",
        Concept = """
            Read enough loops and you'll see the same few shapes over and over. Learn to spot them, and most loops almost write themselves. Each **pattern** has three parts: something set up **before** the loop, something updated **inside** it, and a result used **after** it.

            Think of a shopkeeper closing up at night. She counts the customers, adds up the takings, finds the biggest sale and checks the drawer for a missing coin. Count, sum, best and search: those are the patterns.

            **Count**: how many items match?

            ```
            int wolves = 0;
            foreach (char track in tracks)
            {
                if (track == 'w')
                {
                    wolves++;
                }
            }
            Console.WriteLine(wolves);
            ```

            **Sum**: what do they add up to? Start a **running total** at 0 before the loop, and add each value with `+=`. An **average** is the sum divided by the count. Two ints divide as ints (lesson 1.4.2), so make one a double first, `(double)total / count`, and make sure the count isn't 0.

            **Best so far**: what's the biggest or the smallest? Keep the best value seen so far, and replace it whenever an item beats it. Start with the first item, or with `int.MinValue` for a maximum and `int.MaxValue` for a minimum, so that any real item beats it. Starting a maximum at 0 goes wrong when every value is negative: 0 wins, though it was never in the data.

            **Search**: is it there, and where? Start with a value that means "not found", such as -1 for a position. At the first match, record it and `break`. Without the `break`, later matches overwrite the first, and you end up with the last one.

            Two kinds of yes-or-no search are worth naming:

            - **Any**: does at least one item match? Start with `false`, and set it to `true` at the first match.
            - **All**: does every item match? Start with `true`, and set it to `false` at the first item that doesn't. One counterexample is enough.

            **Build**: put a string together a piece at a time, starting from `""` and adding with `+=`. To put a separator between items but not after the last, add it before every item except the first.

            **One pass, several patterns.** A single loop can count, sum and track the best all at once, as long as each pattern has its own variable.

            **Later, in one line.** LINQ (unit 3.8) has a method for each pattern: `Count`, `Sum`, `Max`, `Any`, `All` and `First`. Inside, they're loops like these, so knowing the loops makes LINQ easy to trust.

            **Common errors:**

            - Declaring the total **inside** the loop, so it starts again at 0 on every pass.
            - `=` instead of `+=`, so the "total" is only the last value.
            - Integer division in an average: `7 / 2` is 3.
            - Starting a maximum at 0 when the data might all be negative.
            - A search without `break`, which finds the last match instead of the first.
            """,
        UnderTheHood = """
            These patterns are so common that .NET's own code is full of them. Look inside LINQ's `Sum` or `Max` and you'll find, at heart, the same loops, with extra speed tricks for some kinds of collection. `Any` returns at the first match, just like a search with `break`.

            **How long they take.** A count, a sum or a best-so-far must look at every item: n items, n passes, every time. A search can stop early. If the match is first, it takes 1 pass; if it's last or missing, n passes. Lesson 14.1.4 names these the best and worst cases, and lesson 14.3.1 shows binary search, which finds an item in a sorted collection far faster by halving what's left to search at every step.

            **Totals can overflow.** A running total of ints wraps round silently past `int.MaxValue`, about 2.1 billion (lesson 1.5.5). For totals that could grow that big, such as gold earned over a whole campaign, use a `long`, or a `checked` block to turn overflow into an error. LINQ's `Sum` adds in a checked context, so it throws an OverflowException instead of wrapping.

            **Building strings has a cost.** Strings can't be changed in place (lesson 1.3.8), so every `+=` on a string makes a brand-new string and copies everything so far into it. For a few pieces that's nothing. For thousands, the copying adds up, and `StringBuilder` (lesson 1.12.8) builds text without it.

            **Why the first item makes a good start.** Starting a maximum at `int.MinValue` works, but if there are no items at all, the "maximum" comes out as `int.MinValue`, which is nonsense. Starting with the first item avoids inventing a value, but it means checking that there is a first item. LINQ's `Max` takes the honest route: on an empty sequence of ints, it throws an InvalidOperationException rather than make an answer up.
            """,
        Examples =
        [
            new WorkedExample(
                "Count, sum and average in one pass",
                """
                string rolls = "4615236";
                int sixes = 0;
                int total = 0;

                foreach (char roll in rolls)
                {
                    int value = roll - '0';
                    total += value;
                    if (value == 6)
                    {
                        sixes++;
                    }
                }

                double average = (double)total / rolls.Length;
                Console.WriteLine($"Rolls: {rolls.Length}, sixes: {sixes}, total: {total}");
                Console.WriteLine($"Average roll: {average:0.00}");
                """,
                """
                Seven dice rolls, written as digits. One loop runs three patterns at once.

                - `roll - '0'` turns each digit char into its number (digit codes are in order, so `'4' - '0'` is 4).
                - **Sum**: `total += value` on every pass gives 27.
                - **Count**: `sixes++` only when the value is 6 gives 2.
                - **Average**: after the loop, `(double)total / rolls.Length` is 27 / 7, which prints as `3.86` with the `0.00` format.

                It prints `Rolls: 7, sixes: 2, total: 27` and `Average roll: 3.86`. Remove the `(double)` and the average becomes 3, because int divided by int drops the fraction.
                """),
            new WorkedExample(
                "Best so far",
                """
                string rolls = "4615236";
                int highest = rolls[0] - '0';
                int lowest = highest;

                foreach (char roll in rolls)
                {
                    int value = roll - '0';
                    if (value > highest)
                    {
                        highest = value;
                    }
                    if (value < lowest)
                    {
                        lowest = value;
                    }
                }

                Console.WriteLine($"Highest: {highest}, lowest: {lowest}");
                """,
                """
                Both trackers start with the first roll, 4, so they never hold a value that wasn't in the data.

                - The 6 beats 4, so `highest` becomes 6. The second 6 doesn't beat it, so nothing changes.
                - The 1 is below 4, so `lowest` becomes 1. Nothing later is lower.

                It prints `Highest: 6, lowest: 1`. The first roll gets compared with itself, which does no harm. Try starting `highest` at 0 and `lowest` at 0: the highest is still right, but the lowest is wrong, because 0 was never rolled.
                """),
            new WorkedExample(
                "Search: first, and all",
                """
                string shelf = "bbsbmbsb";

                int mapSlot = -1;
                for (int i = 0; i < shelf.Length; i++)
                {
                    if (shelf[i] == 'm')
                    {
                        mapSlot = i;
                        break;
                    }
                }
                Console.WriteLine(mapSlot >= 0 ? $"Map in slot {mapSlot}" : "No map here");

                bool onlyBooks = true;
                foreach (char item in shelf)
                {
                    if (item != 'b')
                    {
                        onlyBooks = false;
                        break;
                    }
                }
                Console.WriteLine($"Only books? {onlyBooks}");
                """,
                """
                A shelf of books (`b`), scrolls (`s`) and one map (`m`).

                - **First match**: `mapSlot` starts at -1, meaning "not found". The map is in slot 4, so the loop stores 4 and stops. It prints `Map in slot 4`.
                - **All**: `onlyBooks` starts true. The scroll in slot 2 is the first item that isn't a book, so the answer becomes false and there's no point looking further. It prints `Only books? False`.

                Notice that `for` is used where the position matters, and `foreach` where it doesn't. Change the shelf to `bbbb` and run it again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int total = 0;
                for (int i = 1; i <= 4; i++)
                {
                    total = 0;
                    total += i * 10;
                }
                Console.WriteLine(total);
                """,
                "What does this print?",
                ["40", "100", "0", "10"],
                0,
                "total is reset to 0 on every pass, so only the last pass counts: 4 × 10."),
            new PredictQuestion(
                """
                int best = 0;
                for (int t = -5; t <= -2; t++)
                {
                    if (t > best)
                    {
                        best = t;
                    }
                }
                Console.WriteLine(best);
                """,
                "What does this print?",
                ["0", "-2", "-5", "-14"],
                0,
                "Every value is negative, so none beats 0. Start best at the first value, or at int.MinValue."),
            new PredictQuestion(
                """
                string s = "abcabc";
                int at = -1;
                for (int i = 0; i < s.Length; i++)
                {
                    if (s[i] == 'b')
                    {
                        at = i;
                    }
                }
                Console.WriteLine(at);
                """,
                "What does this print?",
                ["4", "1", "-1", "2"],
                0,
                "With no break, the second b, at index 4, overwrites the first one at index 1."),
            new PredictQuestion(
                """
                bool allLit = true;
                foreach (char torch in "LLdL")
                {
                    if (torch != 'L')
                    {
                        allLit = false;
                    }
                }
                Console.WriteLine(allLit);
                """,
                "What does this print?",
                ["False", "True", "d", "It doesn't compile"],
                0,
                "One dark torch is enough to make 'all lit' false. A break after setting it would save the last pass."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the wolves",
                Prompt = "Each char of `tracks` is a set of tracks in the snow: `w` for a wolf, `d` for a deer and `b` for a bear. Count the wolf tracks with `foreach`, then print `Wolves: 4` using your count.",
                StarterCode = """
                    string tracks = "wdwwbdw";
                    // Count the w tracks.
                    """,
                ExpectedOutput = "Wolves: 4",
                MustContain = ["foreach ("],
                MustNotContain = ["4", "Count("],
                Hint = "A counter before the loop, and an if inside that adds one for each w.",
                Solution = """
                    string tracks = "wdwwbdw";
                    int wolves = 0;
                    foreach (char track in tracks)
                    {
                        if (track == 'w')
                        {
                            wolves++;
                        }
                    }
                    Console.WriteLine($"Wolves: {wolves}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e2",
                Tier = ExerciseTier.Core,
                Title = "The five trials",
                Prompt = "Trial 1 gives 50 XP, trial 2 gives 100, and trial n gives 50 × n. Add up the XP for trials 1 to 5 with a `for` loop and a running total, then print `Total XP: 750`.",
                StarterCode = """
                    // Add up the XP from trials 1 to 5.
                    """,
                ExpectedOutput = "Total XP: 750",
                MustContain = ["for (", "+="],
                MustNotContain = ["750", "Sum("],
                Hint = "Declare the total before the loop, starting at 0. Each pass adds 50 * trial.",
                Solution = """
                    int totalXp = 0;
                    for (int trial = 1; trial <= 5; trial++)
                    {
                        totalXp += 50 * trial;
                    }
                    Console.WriteLine($"Total XP: {totalXp}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e3",
                Tier = ExerciseTier.Core,
                Title = "The biggest hit",
                Prompt = "Read hits from the input with a `while` loop until `ReadLine` returns null, keeping the biggest. Hits are never below 0, so starting `biggest` at 0 is safe here. The check types `14`, `22`, `9`, `31` and `18`, and the last line then prints `Biggest hit: 31`.",
                StarterCode = """
                    int biggest = 0;
                    string? line = Console.ReadLine();
                    // Loop while line isn't null: turn it into a number, keep the biggest, read the next line.
                    Console.WriteLine($"Biggest hit: {biggest}");
                    """,
                Input = ["14", "22", "9", "31", "18"],
                ExpectedOutput = "Biggest hit: 31",
                MustContain = ["while ("],
                MustNotContain = ["31"],
                Hint = "Inside the loop: int.Parse the line, replace biggest if the hit beats it, then read the next line.",
                Solution = """
                    int biggest = 0;
                    string? line = Console.ReadLine();
                    while (line != null)
                    {
                        int hit = int.Parse(line);
                        if (hit > biggest)
                        {
                            biggest = hit;
                        }
                        line = Console.ReadLine();
                    }
                    Console.WriteLine($"Biggest hit: {biggest}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e4",
                Tier = ExerciseTier.Core,
                Title = "The first ember",
                Prompt = "Each char of `hearth` is a spot in the ashes, and `*` is a live ember. Find the first ember with a `for` loop and `break`, then print `First ember at 4` with its index, or `No embers` if there are none.",
                StarterCode = """
                    string hearth = "....*..*..";
                    // Find the first *.
                    """,
                ExpectedOutput = "First ember at 4",
                MustContain = ["break;"],
                MustNotContain = ["IndexOf", "at 4"],
                Hint = "Start the position at -1, meaning not found. After the loop, -1 still means there were none.",
                Solution = """
                    string hearth = "....*..*..";
                    int ember = -1;
                    for (int i = 0; i < hearth.Length; i++)
                    {
                        if (hearth[i] == '*')
                        {
                            ember = i;
                            break;
                        }
                    }

                    if (ember == -1)
                    {
                        Console.WriteLine("No embers");
                    }
                    else
                    {
                        Console.WriteLine($"First ember at {ember}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Average damage",
                Prompt = "Read hits from the input until `ReadLine` returns null, adding them up and counting them. Then print `Hits: 4, average: 14.25`, with the average as a double to 2 decimal places (`:0.00`). If there were no hits, print `No hits` instead. The check types `12`, `18`, `7` and `20`.",
                StarterCode = """
                    string? line = Console.ReadLine();
                    // Add up and count the hits, then print the average.
                    """,
                Input = ["12", "18", "7", "20"],
                ExpectedOutput = "Hits: 4, average: 14.25",
                MustContain = ["while ("],
                MustNotContain = ["14.25", "Average("],
                Hint = "Two variables before the loop: a total and a count. Divide with (double)total / hits, and only when hits > 0.",
                Solution = """
                    string? line = Console.ReadLine();
                    int total = 0;
                    int hits = 0;
                    while (line != null)
                    {
                        total += int.Parse(line);
                        hits++;
                        line = Console.ReadLine();
                    }

                    if (hits > 0)
                    {
                        double average = (double)total / hits;
                        Console.WriteLine($"Hits: {hits}, average: {average:0.00}");
                    }
                    else
                    {
                        Console.WriteLine("No hits");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "All lit?",
                Prompt = "Each char of `torches` is a torch on the wall: `T` is lit and `t` has gone out. Check whether all of them are lit, and find the first dark one, stopping with `break` as soon as you know. Print `All lit: False` (using your bool), and then, if one is dark, `First dark torch: 3` with its index.",
                StarterCode = """
                    string torches = "TTTtTT";
                    // Check the torches.
                    """,
                ExpectedOutput = "All lit: False\nFirst dark torch: 3",
                MustContain = ["break;"],
                MustNotContain = ["All lit: False", "torch: 3"],
                Hint = "An 'all' check starts true and becomes false at the first torch that fails. That same moment gives you the first dark torch's index.",
                Solution = """
                    string torches = "TTTtTT";
                    bool allLit = true;
                    int firstDark = -1;
                    for (int i = 0; i < torches.Length; i++)
                    {
                        if (torches[i] == 't')
                        {
                            allLit = false;
                            firstDark = i;
                            break;
                        }
                    }

                    Console.WriteLine($"All lit: {allLit}");
                    if (!allLit)
                    {
                        Console.WriteLine($"First dark torch: {firstDark}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Write out the trail",
                Prompt = "Turn the moves `NNESW` into words joined by ` -> `: `north -> north -> east -> south -> west`. Build the text in a string with `+=`, putting the arrow before every word except the first, then print it. A switch expression (lesson 1.7.6) turns a letter into its word.",
                StarterCode = """
                    string moves = "NNESW";
                    string trail = "";
                    // Add each move's word to trail, with " -> " between words.
                    """,
                ExpectedOutput = "north -> north -> east -> south -> west",
                MustContain = ["+="],
                MustNotContain = ["north -> north", "Join("],
                Hint = "trail is still \"\" before the first word. Add the arrow only when trail isn't empty.",
                Solution = """
                    string moves = "NNESW";
                    string trail = "";
                    foreach (char move in moves)
                    {
                        string word = move switch
                        {
                            'N' => "north",
                            'E' => "east",
                            'S' => "south",
                            _ => "west",
                        };

                        if (trail != "")
                        {
                            trail += " -> ";
                        }
                        trail += word;
                    }
                    Console.WriteLine(trail);
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quartermaster's report",
                Prompt = """
                    Read item weights from the input until `ReadLine` returns null. In one pass, work out how many items there are, their total weight, the heaviest, the lightest, and whether any weighs over 20. Then print:

                    ```
                    Items: 5
                    Total weight: 54
                    Heaviest: 22
                    Lightest: 3
                    Any over 20: yes
                    ```

                    Print `no` on the last line if none weighs over 20. The check types `8`, `15`, `3`, `22` and `6`.
                    """,
                StarterCode = """
                    string? line = Console.ReadLine();
                    // One loop, five results.
                    """,
                Input = ["8", "15", "3", "22", "6"],
                ExpectedOutput = "Items: 5\nTotal weight: 54\nHeaviest: 22\nLightest: 3\nAny over 20: yes",
                MustContain = ["while ("],
                MustNotContain = ["54", "Heaviest: 22", "Lightest: 3"],
                Hint = "Each result has its own variable before the loop. Start heaviest at int.MinValue and lightest at int.MaxValue, so the first item beats both. 'Any' starts false.",
                Solution = """
                    string? line = Console.ReadLine();
                    int count = 0;
                    int total = 0;
                    int heaviest = int.MinValue;
                    int lightest = int.MaxValue;
                    bool anyOver20 = false;

                    while (line != null)
                    {
                        int weight = int.Parse(line);
                        count++;
                        total += weight;
                        if (weight > heaviest)
                        {
                            heaviest = weight;
                        }
                        if (weight < lightest)
                        {
                            lightest = weight;
                        }
                        if (weight > 20)
                        {
                            anyOver20 = true;
                        }
                        line = Console.ReadLine();
                    }

                    Console.WriteLine($"Items: {count}");
                    Console.WriteLine($"Total weight: {total}");
                    Console.WriteLine($"Heaviest: {heaviest}");
                    Console.WriteLine($"Lightest: {lightest}");
                    Console.WriteLine(anyOver20 ? "Any over 20: yes" : "Any over 20: no");
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The longest streak",
                Prompt = "In the combat log, `H` is a hit and `M` is a miss. Find the longest run of hits in a row and print `Longest streak: 3` using your variable.",
                StarterCode = """
                    string log = "HHMHHHMMHH";
                    // Find the longest run of H in a row.
                    """,
                ExpectedOutput = "Longest streak: 3",
                MustContain = ["foreach ("],
                MustNotContain = ["3"],
                Hint = "Two variables: the current streak, which grows on a hit and resets to 0 on a miss, and the longest so far, which the current streak may beat.",
                Solution = """
                    string log = "HHMHHHMMHH";
                    int current = 0;
                    int longest = 0;
                    foreach (char swing in log)
                    {
                        if (swing == 'H')
                        {
                            current++;
                            if (current > longest)
                            {
                                longest = current;
                            }
                        }
                        else
                        {
                            current = 0;
                        }
                    }
                    Console.WriteLine($"Longest streak: {longest}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.9.d1",
                Prompt = "The pouch holds coins worth 4, 8, 2 and 6, so this should print `Total: 20`. It prints `Total: 6`.",
                BrokenCode = """
                    string coins = "4826";
                    int total = 0;
                    foreach (char coin in coins)
                    {
                        total = coin - '0';
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
                ExpectedOutput = "Total: 20",
                Hint = "6 is the last coin. Each pass replaces total instead of adding to it.",
                Solution = """
                    string coins = "4826";
                    int total = 0;
                    foreach (char coin in coins)
                    {
                        total += coin - '0';
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.9.d2",
                Prompt = "Nights in the frozen north are all below zero. The warmest of these should be `Warmest night: -3`, but it prints `Warmest night: 0`. The check types `-8`, `-3`, `-12` and `-5`.",
                BrokenCode = """
                    int warmest = 0;
                    string? line = Console.ReadLine();
                    while (line != null)
                    {
                        int temperature = int.Parse(line);
                        if (temperature > warmest)
                        {
                            warmest = temperature;
                        }
                        line = Console.ReadLine();
                    }
                    Console.WriteLine($"Warmest night: {warmest}");
                    """,
                Input = ["-8", "-3", "-12", "-5"],
                ExpectedOutput = "Warmest night: -3",
                Hint = "None of the nights beats 0. Start warmest at a value that every real night beats.",
                Solution = """
                    int warmest = int.MinValue;
                    string? line = Console.ReadLine();
                    while (line != null)
                    {
                        int temperature = int.Parse(line);
                        if (temperature > warmest)
                        {
                            warmest = temperature;
                        }
                        line = Console.ReadLine();
                    }
                    Console.WriteLine($"Warmest night: {warmest}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.9.d3",
                Prompt = "The bag holds a scroll, a potion, a key, another potion and a rope, so this should print `First potion in slot 1`. It prints slot 3.",
                BrokenCode = """
                    string bag = "spkpr";
                    int potionSlot = -1;
                    for (int i = 0; i < bag.Length; i++)
                    {
                        if (bag[i] == 'p')
                        {
                            potionSlot = i;
                        }
                    }
                    Console.WriteLine($"First potion in slot {potionSlot}");
                    """,
                ExpectedOutput = "First potion in slot 1",
                Hint = "The loop finds the first potion, then keeps going and finds the second one too.",
                Solution = """
                    string bag = "spkpr";
                    int potionSlot = -1;
                    for (int i = 0; i < bag.Length; i++)
                    {
                        if (bag[i] == 'p')
                        {
                            potionSlot = i;
                            break;
                        }
                    }
                    Console.WriteLine($"First potion in slot {potionSlot}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Where should a running total be declared, and what should it start at?",
                null,
                ["Before the loop, at 0", "Inside the loop, at 0", "Inside the loop, at the first value", "After the loop"],
                0,
                "Declared inside, it would start again at 0 on every pass and only the last value would count."),
            new QuizQuestion(
                "Why can `int highest = 0;` give the wrong answer?",
                null,
                ["If every value is negative, 0 stays the highest though it was never in the data", "0 isn't a valid int", "highest must start at 1", "It can't: 0 is always a safe start"],
                0,
                "Start with the first item, or with int.MinValue, so any real value beats it."),
            new QuizQuestion(
                "Why does a search loop usually `break` at the first match?",
                null,
                ["To stop at the first match, instead of carrying on and overwriting it with later ones", "Because a loop can only find one thing", "To avoid a compile error", "To make the loop start again"],
                0,
                "It also saves time: there's no need to look at the rest."),
            new QuizQuestion(
                "`total` is 7 and `count` is 2, both ints. What does `total / count` give?",
                null,
                ["3", "3.5", "4", "3.0"],
                0,
                "int divided by int drops the fraction. (double)total / count gives 3.5."),
            new QuizQuestion(
                "An 'all' check starts with `bool allLit = true;`. When does it become false?",
                null,
                ["At the first item that doesn't match", "Only when no items match", "At the end of the loop, always", "Never: it's only set after the loop"],
                0,
                "One counterexample is enough to answer 'no', so you can break there."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.9.c1", "What's the count pattern?", "int count = 0; before the loop, count++ inside an if when an item matches, then use count after the loop."),
            new RecapCard("1.8.9.c2", "What's the sum pattern?", "int total = 0; before the loop and total += value; inside. For an average, divide as a double and check the count isn't 0."),
            new RecapCard("1.8.9.c3", "What's the best-so-far pattern?", "Start with the first item (or int.MinValue for a maximum) and replace the best whenever an item beats it."),
            new RecapCard("1.8.9.c4", "What's the search pattern?", "Start with 'not found' (-1 or false), record the first match and break. For 'all', start with true and set false at the first item that fails."),
        ],
    };
}
