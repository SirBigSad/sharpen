namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.5, Repeating with loops: while loops, counters, for loops, asking until the answer is right, running totals,
/// break and continue, do-while loops, nested loops and infinite loops, ending with the training dummy project. Each
/// lesson adds one way of repeating code, and the practice keeps the earlier ones in use.
/// </summary>
internal static class Unit_1_5
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhileLoops(),
        CountingWithALoop(),
        ForLoops(),
        AskingUntilTheAnswerIsRight(),
        AddingUpAndKeepingTheBest(),
        BreakAndContinue(),
        DoWhileLoops(),
        LoopsInsideLoops(),
        InfiniteLoops(),
        TrainingDummyProject(),
    ];

    private static LessonContent WhileLoops() => new()
    {
        LessonId = "1.5.1",
        Concept = """
            A **loop** is code that repeats a block of statements. You write the statements once, and the computer goes round them again and again.

            Why you'd want one: a fight goes on until someone falls. It might take three blows or thirty, so you can't just copy the attack three times. A loop keeps the fight going for exactly as long as it needs.

            Think of stirring porridge: while it's lumpy, you stir. You check, stir, check again, and stop as soon as it's smooth. If it was smooth to begin with, you don't stir at all.

            **The while loop.** C#'s simplest loop is the **while loop**. It looks just like an if statement, with `while` in place of `if`:

            ```
            int wolfHealth = 30;
            while (wolfHealth > 0)
            {
                Console.WriteLine($"The wolf has {wolfHealth} health.");
                wolfHealth -= 10;
            }
            Console.WriteLine("The wolf runs off.");
            ```

            ```text
            The wolf has 30 health.
            The wolf has 20 health.
            The wolf has 10 health.
            The wolf runs off.
            ```

            **Piece by piece:**

            - `while` is a keyword that starts the loop.
            - `(wolfHealth > 0)` is the condition, in brackets, just like an if statement's.
            - The block between the braces is what repeats.
            - `wolfHealth -= 10;` changes the variable the condition looks at, so the loop can end.

            **How it runs.** The computer checks the condition. If it's true, it runs the whole block, then goes back up and checks again. If it's false, it skips the block and carries on after the closing brace. One trip round the loop, from the check to the end of the block, is an **iteration**. This loop makes three iterations. At the fourth check `wolfHealth` is 0, `0 > 0` is false, and the loop ends.

            **The rules:**

            1. The condition is checked before every iteration, even the first. If it's false at the start, the block never runs.
            2. The condition is only checked at the top. If it turns false halfway through the block, the rest of the block still runs.
            3. Something in the block must change what the condition looks at. If nothing does, the loop never ends. Lesson 1.5.9 shows how to spot that, and how to escape.

            **Common mistakes:**

            - `while (wolfHealth = 0)` uses one `=`, which puts a value in instead of asking a question. That's error **CS0029**, Cannot implicitly convert type 'int' to 'bool'. Use a comparison operator, such as `>` or `!=`.
            - A semicolon straight after the condition, as in `while (wolfHealth > 0);`, ends the loop right there, with nothing in it. The block underneath is no longer part of the loop, and if the condition is true, the empty loop never ends. The compiler gives warning **CS0642**, Possible mistaken empty statement.
            """,
        UnderTheHood = """
            The computer has no idea what a loop is. When the compiler turns your code into instructions the computer can carry out, a loop becomes two simple kinds of instruction: a check, and a jump, which says "carry on from over there instead of the next line". A while loop is a check, the block, and a jump back to the check. When the check fails, a jump takes the computer past the loop.

            That's why a loop can run any number of times without any copies of its code: the same instructions are used again on every iteration.

            The number of iterations isn't decided when you write the code. It's decided while the program runs, by the values in your variables. Start the wolf at 35 health and the same loop makes four iterations, because 35, 25, 15 and 5 all pass the check.

            One more thing to remember from lesson 1.4.4: a variable declared inside the block belongs to that block. It's made fresh on every iteration, and it doesn't exist after the loop. Anything the loop must remember from one iteration to the next, such as the wolf's health, has to be declared before the loop.
            """,
        Examples =
        [
            new WorkedExample(
                "Burning torches",
                """
                int torches = 3;
                while (torches > 0)
                {
                    Console.WriteLine($"Torches left: {torches}");
                    torches--;
                }
                Console.WriteLine("The last torch goes out.");
                """,
                """
                `torches` starts at 3. The loop checks `torches > 0`: 3 is more than 0, so the block runs, printing the count and taking one torch away with `--`.

                Back at the top, the check runs again with 2, then with 1. After the third iteration `torches` is 0, the check is false, and the program carries on with the last line.

                **Try this:** start with 5 torches. Then try 0: the block never runs, and only the last line is printed.
                """),
            new WorkedExample(
                "A fight that lasts as long as it needs",
                """
                int wolfHealth = 25;
                while (wolfHealth > 0)
                {
                    wolfHealth -= 7;
                    Console.WriteLine($"You strike. The wolf has {wolfHealth} health left.");
                }
                Console.WriteLine("The wolf falls.");
                """,
                """
                The wolf's health goes 25, 18, 11, 4, and then -3: four blows.

                Nobody wrote "four" anywhere. The loop keeps going while the wolf is above 0, so the numbers decide how many iterations there are.

                The last blow takes the wolf below 0, to -3, because the block runs all the way through before the next check. The condition only stops the loop at the top.

                **Try this:** change the 7 to 5. Work out how many blows it will take before you run it.
                """),
            new WorkedExample(
                "When the condition starts false",
                """
                int arrows = 0;
                while (arrows > 0)
                {
                    Console.WriteLine("You fire an arrow.");
                    arrows--;
                }
                Console.WriteLine("Your quiver is empty.");
                """,
                """
                This prints only `Your quiver is empty.`

                The condition is checked before the first iteration too. With no arrows, `0 > 0` is false straight away, so the block is skipped completely: zero iterations.

                **Try this:** give yourself 2 arrows, and the block runs twice.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int count = 3;
                while (count > 0)
                {
                    Console.WriteLine(count);
                    count--;
                }
                """,
                "What does this print?",
                ["3, 2 and 1, each on its own line", "3, 2, 1 and 0, each on its own line", "Only 3", "1, 2 and 3, each on its own line"],
                0,
                "The block runs while count is above 0: with 3, 2 and 1. When count reaches 0, the check is false and the loop ends without printing it."),
            new PredictQuestion(
                """
                int gold = 5;
                while (gold > 10)
                {
                    Console.WriteLine("You buy a sword.");
                    gold -= 10;
                }
                Console.WriteLine("You leave the shop.");
                """,
                "How many times is You buy a sword. printed?",
                ["None", "Once", "Five times", "It never stops printing"],
                0,
                "The condition is checked before the first iteration. 5 > 10 is false, so the block never runs, and only You leave the shop. is printed."),
            new PredictQuestion(
                """
                int stamina = 2;
                while (stamina > 0)
                {
                    stamina -= 5;
                    Console.WriteLine($"Stamina: {stamina}");
                }
                """,
                "What does this print?",
                ["Stamina: -3", "Nothing", "Stamina: 2", "Stamina: 0"],
                0,
                "2 > 0, so the block runs: stamina becomes -3, and the whole block finishes, printing it. The next check, -3 > 0, is false."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.1.e1",
                Tier = ExerciseTier.Core,
                Title = "More torches",
                Prompt = """
                    This program counts down 3 torches. Change it so you start with 5 torches, and it prints:

                    ```text
                    Torches left: 5
                    Torches left: 4
                    Torches left: 3
                    Torches left: 2
                    Torches left: 1
                    The last torch goes out.
                    ```
                    """,
                StarterCode = """
                    int torches = 3;
                    while (torches > 0)
                    {
                        Console.WriteLine($"Torches left: {torches}");
                        torches--;
                    }
                    Console.WriteLine("The last torch goes out.");
                    """,
                ExpectedOutput = "Torches left: 5\nTorches left: 4\nTorches left: 3\nTorches left: 2\nTorches left: 1\nThe last torch goes out.",
                MustContain = ["while ("],
                MustNotContain = ["Torches left: 5"],
                Hint = "Only the starting value needs to change. The loop does the rest.",
                Solution = """
                    int torches = 5;
                    while (torches > 0)
                    {
                        Console.WriteLine($"Torches left: {torches}");
                        torches--;
                    }
                    Console.WriteLine("The last torch goes out.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e2",
                Tier = ExerciseTier.Core,
                Title = "The gate countdown",
                Prompt = """
                    Write a program with a while loop that counts down from 3, and then opens the gate:

                    ```text
                    The gate opens in 3
                    The gate opens in 2
                    The gate opens in 1
                    The gate is open!
                    ```

                    Start a variable at 3, loop while it's more than 0, and take 1 away at the end of the block.
                    """,
                ExpectedOutput = "The gate opens in 3\nThe gate opens in 2\nThe gate opens in 1\nThe gate is open!",
                MustContain = ["while ("],
                MustNotContain = ["opens in 3"],
                Hint = "Copy the shape of the torches example: a variable, while with a condition, a block that prints and takes 1 away, then the last line after the loop.",
                Solution = """
                    int seconds = 3;
                    while (seconds > 0)
                    {
                        Console.WriteLine($"The gate opens in {seconds}");
                        seconds--;
                    }
                    Console.WriteLine("The gate is open!");
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Drinking potions",
                Prompt = """
                    Write a program that starts with 4 potions and drinks them all, one per iteration. Take one away first, then print the line:

                    ```text
                    You drink a potion. Potions left: 3
                    You drink a potion. Potions left: 2
                    You drink a potion. Potions left: 1
                    You drink a potion. Potions left: 0
                    Your bag is empty.
                    ```
                    """,
                ExpectedOutput = "You drink a potion. Potions left: 3\nYou drink a potion. Potions left: 2\nYou drink a potion. Potions left: 1\nYou drink a potion. Potions left: 0\nYour bag is empty.",
                MustContain = ["while ("],
                MustNotContain = ["left: 3"],
                Hint = "Loop while potions is more than 0. Inside the block, use -- before the WriteLine, so the number printed is what's left.",
                Solution = """
                    int potions = 4;
                    while (potions > 0)
                    {
                        potions--;
                        Console.WriteLine($"You drink a potion. Potions left: {potions}");
                    }
                    Console.WriteLine("Your bag is empty.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e4",
                Tier = ExerciseTier.Core,
                Title = "What repeats?",
                Prompt = """
                    This program should print `You add a log to the fire.` once for every log it adds, but it only prints it once. Move one statement so it prints:

                    ```text
                    You add a log to the fire.
                    You add a log to the fire.
                    You add a log to the fire.
                    The fire has 6 logs.
                    ```
                    """,
                StarterCode = """
                    int logs = 3;
                    Console.WriteLine("You add a log to the fire.");
                    while (logs < 6)
                    {
                        logs++;
                    }
                    Console.WriteLine($"The fire has {logs} logs.");
                    """,
                ExpectedOutput = "You add a log to the fire.\nYou add a log to the fire.\nYou add a log to the fire.\nThe fire has 6 logs.",
                MustContain = ["while ("],
                Hint = "Only the statements inside the loop's braces repeat. Which line belongs in there?",
                Solution = """
                    int logs = 3;
                    while (logs < 6)
                    {
                        Console.WriteLine("You add a log to the fire.");
                        logs++;
                    }
                    Console.WriteLine($"The fire has {logs} logs.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the dragon",
                Prompt = """
                    Without looking back, write a program where a dragon starts with 40 health, and each fireball takes 15 away, for as long as the dragon is above 0:

                    ```text
                    Fireball! The dragon has 25 health.
                    Fireball! The dragon has 10 health.
                    Fireball! The dragon has -5 health.
                    The dragon is defeated.
                    ```
                    """,
                ExpectedOutput = "Fireball! The dragon has 25 health.\nFireball! The dragon has 10 health.\nFireball! The dragon has -5 health.\nThe dragon is defeated.",
                MustContain = ["while ("],
                MustNotContain = ["25 health"],
                Hint = "A variable for the dragon's health, a while loop that checks it's above 0, and inside: take 15 away, then print.",
                Solution = """
                    int dragonHealth = 40;
                    while (dragonHealth > 0)
                    {
                        dragonHealth -= 15;
                        Console.WriteLine($"Fireball! The dragon has {dragonHealth} health.");
                    }
                    Console.WriteLine("The dragon is defeated.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Saving for a sword",
                Prompt = """
                    You have 20 gold, and you earn 15 more each day. The sword costs 80. Write a loop that runs while you have less than 80, adding 15 and printing your gold each time. Then buy the sword:

                    ```text
                    You have 35 gold.
                    You have 50 gold.
                    You have 65 gold.
                    You have 80 gold.
                    You buy the sword.
                    ```
                    """,
                ExpectedOutput = "You have 35 gold.\nYou have 50 gold.\nYou have 65 gold.\nYou have 80 gold.\nYou buy the sword.",
                MustContain = ["while ("],
                MustNotContain = ["35 gold"],
                Hint = "The condition is gold < 80. Add with += 15 inside the block, then print.",
                Solution = """
                    int gold = 20;
                    while (gold < 80)
                    {
                        gold += 15;
                        Console.WriteLine($"You have {gold} gold.");
                    }
                    Console.WriteLine("You buy the sword.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The loop that never ran",
                Prompt = """
                    This program should keep you running while your stamina is above 0, but it only prints the last line. Fix the condition so it prints:

                    ```text
                    You run. Stamina: 10
                    You run. Stamina: 6
                    You run. Stamina: 2
                    You stop to catch your breath.
                    ```
                    """,
                StarterCode = """
                    int stamina = 10;
                    while (stamina < 0)
                    {
                        Console.WriteLine($"You run. Stamina: {stamina}");
                        stamina -= 4;
                    }
                    Console.WriteLine("You stop to catch your breath.");
                    """,
                ExpectedOutput = "You run. Stamina: 10\nYou run. Stamina: 6\nYou run. Stamina: 2\nYou stop to catch your breath.",
                MustContain = ["while ("],
                Hint = "The condition is checked before the first iteration. Is 10 less than 0? Which comparison means \"above 0\"?",
                Solution = """
                    int stamina = 10;
                    while (stamina > 0)
                    {
                        Console.WriteLine($"You run. Stamina: {stamina}");
                        stamina -= 4;
                    }
                    Console.WriteLine("You stop to catch your breath.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The wolf bites back",
                Prompt = """
                    You have 30 health and a wolf has 20. On each iteration, you hit the wolf for 8. If the wolf is still above 0 after your hit, it bites you for 5. Keep going while the wolf is above 0, then say how much health you have left:

                    ```text
                    You hit the wolf. Wolf: 12
                    The wolf bites. You: 25
                    You hit the wolf. Wolf: 4
                    The wolf bites. You: 20
                    You hit the wolf. Wolf: -4
                    The wolf falls. You have 20 health left.
                    ```
                    """,
                ExpectedOutput = "You hit the wolf. Wolf: 12\nThe wolf bites. You: 25\nYou hit the wolf. Wolf: 4\nThe wolf bites. You: 20\nYou hit the wolf. Wolf: -4\nThe wolf falls. You have 20 health left.",
                MustContain = ["while (", "if ("],
                MustNotContain = ["Wolf: 12"],
                Hint = "Two variables, one loop. Inside the block: hit and print, then an if statement that only lets the wolf bite while it's still above 0.",
                Solution = """
                    int heroHealth = 30;
                    int wolfHealth = 20;
                    while (wolfHealth > 0)
                    {
                        wolfHealth -= 8;
                        Console.WriteLine($"You hit the wolf. Wolf: {wolfHealth}");
                        if (wolfHealth > 0)
                        {
                            heroHealth -= 5;
                            Console.WriteLine($"The wolf bites. You: {heroHealth}");
                        }
                    }
                    Console.WriteLine($"The wolf falls. You have {heroHealth} health left.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.1.d1",
                Prompt = """
                    This program should ram a door until it breaks, but it doesn't run. Sharpen reports `CS0029: Cannot implicitly convert type 'int' to 'bool'`. Fix it so it prints:

                    ```text
                    You ram the door. Strength left: 8
                    You ram the door. Strength left: 4
                    You ram the door. Strength left: 0
                    The door bursts open!
                    ```
                    """,
                BrokenCode = """
                    int door = 12;
                    while (door = 0)
                    {
                        door -= 4;
                        Console.WriteLine($"You ram the door. Strength left: {door}");
                    }
                    Console.WriteLine("The door bursts open!");
                    """,
                ExpectedOutput = "You ram the door. Strength left: 8\nYou ram the door. Strength left: 4\nYou ram the door. Strength left: 0\nThe door bursts open!",
                Hint = "A loop's condition must be a question with a true or false answer. One = puts a value in. Which comparison operator asks \"is it more than 0?\"",
                Solution = """
                    int door = 12;
                    while (door > 0)
                    {
                        door -= 4;
                        Console.WriteLine($"You ram the door. Strength left: {door}");
                    }
                    Console.WriteLine("The door bursts open!");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a loop?",
                null,
                ["Code that repeats a block of statements", "A statement that runs its block once if a condition is true", "A variable that changes each time it's used", "A mistake that stops a program from ending"],
                0,
                "A loop repeats a block of statements, going round again and again until its condition says to stop."),
            new QuizQuestion(
                "When does a while loop check its condition?",
                null,
                ["Before every iteration, including the first", "Once, before the first iteration only", "After every iteration, but never before the first", "Whenever a variable in the condition changes"],
                0,
                "The check comes before each iteration. That's why a while loop's block can run zero times."),
            new QuizQuestion(
                "How many iterations does this loop make?",
                """
                int hp = 10;
                while (hp > 0)
                {
                    hp -= 4;
                }
                """,
                ["3", "2", "4", "10"],
                0,
                "hp goes 10, 6, 2, then -2. The checks with 10, 6 and 2 are true, so the block runs three times. The check with -2 is false."),
            new QuizQuestion(
                "What happens when a while loop's condition is false the very first time it's checked?",
                null,
                ["The block is skipped, and the program carries on after the loop", "The block runs once anyway", "The program stops with an error", "The loop waits until the condition becomes true"],
                0,
                "The condition is checked before the first iteration, so a false condition means zero iterations."),
            new QuizQuestion(
                "Which line starts a loop that runs while the troll is still standing?",
                null,
                ["while (trollHealth > 0)", "while (trollHealth = 0)", "if (trollHealth > 0)", "while trollHealth > 0"],
                0,
                "A while loop needs its condition in brackets, and the condition must be a true or false question. One = puts a value in (CS0029), and an if statement runs its block once at most."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.1.c1", "What is a loop?", "Code that repeats a block of statements."),
            new RecapCard("1.5.1.c2", "What does a while loop do?", "It checks its condition, and while it's true, runs its block and checks again. When the condition is false, the program carries on after the loop."),
            new RecapCard("1.5.1.c3", "What is an iteration?", "One trip round a loop: the check, then the block."),
            new RecapCard("1.5.1.c4", "What must a while loop's block do so the loop can end?", "Change something the condition looks at, so the condition can become false."),
        ],
    };

    private static LessonContent CountingWithALoop() => new()
    {
        LessonId = "1.5.2",
        Concept = """
            A **counter** is a variable a loop uses to count. Most often it counts iterations, so that a loop runs a set number of times.

            Why you'd want one: the sergeant says "three practice swings", or a potion heals you once a round for five rounds. You know the number, and a counter makes the loop stop when it gets there.

            It's like counting laps of a running track out loud: one, two, three, done.

            **A loop with a counter:**

            ```
            int swing = 1;
            while (swing <= 3)
            {
                Console.WriteLine($"Swing {swing}!");
                swing++;
            }
            ```

            ```text
            Swing 1!
            Swing 2!
            Swing 3!
            ```

            **Three parts make it count.** Look for them in every counting loop:

            1. The start: `int swing = 1;`, before the loop. The counter needs a value before the first check.
            2. The check: `swing <= 3`, the condition. Keep going while there are swings left.
            3. The step: `swing++;`, at the end of the block. It moves the counter on, so the check can become false.

            **Counting from 0 or from 1.** Starting at 1 and checking `<= 3` makes three iterations. So does starting at 0 and checking `< 3`. The only difference is the values the counter takes: 1, 2 and 3, or 0, 1 and 2. Counting from 1 suits numbers the player sees, like "Swing 1". Programmers often count from 0, and unit 1.8 shows why.

            **Getting the count right.** The easiest mistake with any loop is going round once too often, or once too few. Start at 1 and check `< 3`, and you only swing twice. When you're not sure, write down the counter's value at each check, and count the trues.

            **Other ways to count.** The step doesn't have to be `++`. Count down with `--` and a check like `> 0`, or count in fives with `+= 5`.

            **Counting something else.** A counter can count how many times something happened, not just iterations. Add `blows++;` inside a fight loop, and after the loop it tells you how many blows the fight took.

            **Common mistakes:**

            - Declaring the counter inside the block. It's made fresh on every iteration, and the condition can't see it: **CS0103**, The name 'swing' does not exist in the current context. Declare it before the loop.
            - Declaring it without a starting value, as in `int blows;`, and then adding to it: **CS0165**, Use of unassigned local variable 'blows'. Start it at 0.
            - Forgetting the step. The counter never changes, so the loop never ends.
            """,
        UnderTheHood = """
            A counter is an ordinary int variable. The loop doesn't know it's counting: `while` only ever sees true or false. That's why the same three parts can count up, count down, or count in steps of any size.

            You can check a counting loop by hand with a little table: one row for each check, showing the counter and whether the check is true. For the three swings:

            ```text
            swing   swing <= 3   printed
            1       true         Swing 1!
            2       true         Swing 2!
            3       true         Swing 3!
            4       false        (the loop ends)
            ```

            Notice the last row. After the loop, `swing` is 4, not 3: a counter ends on the first value that failed the check. If you print a counter after its loop, think about which value it will hold.

            `swing++` is short for `swing = swing + 1` (lesson 1.2.9): the computer reads the value, adds 1, and stores the answer back in the same variable.
            """,
        Examples =
        [
            new WorkedExample(
                "Three swings",
                """
                int swing = 1;
                while (swing <= 3)
                {
                    Console.WriteLine($"Swing {swing}!");
                    swing++;
                }
                """,
                """
                Find the three parts: the start, `int swing = 1;`; the check, `swing <= 3`; and the step, `swing++;`, the last line of the block.

                Each iteration prints the counter, then moves it on. After `Swing 3!`, the counter becomes 4, the check is false, and the loop ends.

                **Try this:** make it five swings. Only one number needs to change.
                """),
            new WorkedExample(
                "Two ways to count three times",
                """
                int fromOne = 1;
                while (fromOne <= 3)
                {
                    Console.WriteLine($"From 1: {fromOne}");
                    fromOne++;
                }

                int fromZero = 0;
                while (fromZero < 3)
                {
                    Console.WriteLine($"From 0: {fromZero}");
                    fromZero++;
                }
                """,
                """
                Both loops make three iterations. The first counter takes the values 1, 2 and 3; the second takes 0, 1 and 2.

                The pairs go together: start at 1 with `<=`, or start at 0 with `<`. Mix them up, starting at 1 with `<`, and you get one iteration too few.

                **Try this:** change the second loop's check to `fromZero <= 3`, and count how many lines it prints now.
                """),
            new WorkedExample(
                "Counting blows",
                """
                int wolfHealth = 25;
                int blows = 0;
                while (wolfHealth > 0)
                {
                    wolfHealth -= 7;
                    blows++;
                }
                Console.WriteLine($"The wolf fell after {blows} blows.");
                """,
                """
                This prints `The wolf fell after 4 blows.`

                Here the counter isn't what stops the loop: the wolf's health is. `blows` just counts the iterations as they happen. It starts at 0, because no blows have landed yet, and goes up by 1 with each one.

                After the loop, `blows` holds the answer, ready to print.

                **Try this:** give the wolf 50 health. Work out the number of blows, then run it to check.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int lap = 1;
                while (lap < 4)
                {
                    Console.WriteLine($"Lap {lap}");
                    lap++;
                }
                """,
                "How many lines does this print?",
                ["3", "4", "2", "5"],
                0,
                "lap takes the values 1, 2 and 3 while lap < 4 is true. When it reaches 4, the check is false. Three lines: Lap 1, Lap 2 and Lap 3."),
            new PredictQuestion(
                """
                int step = 0;
                while (step < 5)
                {
                    step += 2;
                }
                Console.WriteLine(step);
                """,
                "What does this print?",
                ["6", "5", "4", "8"],
                0,
                "The checks see 0, 2 and 4, which are all less than 5. The last step takes the counter from 4 to 6, the check fails, and 6 is printed."),
            new PredictQuestion(
                """
                int n = 3;
                while (n > 0)
                {
                    Console.Write(n);
                    n--;
                }
                Console.WriteLine(" Go!");
                """,
                "What does this print?",
                ["321 Go!", "3 2 1 Go!", "123 Go!", "3210 Go!"],
                0,
                "The counter counts down: 3, 2, 1. Write keeps them on one line with nothing between them. At 0 the loop ends, and \" Go!\" finishes the line."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Five swings",
                Prompt = """
                    This program makes three swings. Change it so it makes five:

                    ```text
                    Swing 1!
                    Swing 2!
                    Swing 3!
                    Swing 4!
                    Swing 5!
                    ```
                    """,
                StarterCode = """
                    int swing = 1;
                    while (swing <= 3)
                    {
                        Console.WriteLine($"Swing {swing}!");
                        swing++;
                    }
                    """,
                ExpectedOutput = "Swing 1!\nSwing 2!\nSwing 3!\nSwing 4!\nSwing 5!",
                MustContain = ["while ("],
                MustNotContain = ["Swing 5"],
                Hint = "The check decides when the counting stops.",
                Solution = """
                    int swing = 1;
                    while (swing <= 5)
                    {
                        Console.WriteLine($"Swing {swing}!");
                        swing++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Arrows away",
                Prompt = """
                    Write a program that uses a counter and a while loop to print:

                    ```text
                    Arrow 1 fired.
                    Arrow 2 fired.
                    Arrow 3 fired.
                    Arrow 4 fired.
                    ```
                    """,
                ExpectedOutput = "Arrow 1 fired.\nArrow 2 fired.\nArrow 3 fired.\nArrow 4 fired.",
                MustContain = ["while ("],
                MustNotContain = ["Arrow 4"],
                Hint = "Start the counter at 1, keep going while it's 4 or less, and step it with ++ at the end of the block.",
                Solution = """
                    int arrow = 1;
                    while (arrow <= 4)
                    {
                        Console.WriteLine($"Arrow {arrow} fired.");
                        arrow++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Ready, steady",
                Prompt = """
                    Write a program with a counter that counts down from 5 to 1, then starts the race:

                    ```text
                    5...
                    4...
                    3...
                    2...
                    1...
                    Run!
                    ```
                    """,
                ExpectedOutput = "5...\n4...\n3...\n2...\n1...\nRun!",
                MustContain = ["while ("],
                MustNotContain = ["5..."],
                Hint = "Counting down: start at 5, keep going while the counter is more than 0, and step with --.",
                Solution = """
                    int count = 5;
                    while (count > 0)
                    {
                        Console.WriteLine($"{count}...");
                        count--;
                    }
                    Console.WriteLine("Run!");
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Gold piling up",
                Prompt = """
                    Your chest starts with 0 gold, and you add 25 each day. Write a program that uses a counter for the day, from 1 to 4, and prints:

                    ```text
                    Day 1: 25 gold
                    Day 2: 50 gold
                    Day 3: 75 gold
                    Day 4: 100 gold
                    ```
                    """,
                ExpectedOutput = "Day 1: 25 gold\nDay 2: 50 gold\nDay 3: 75 gold\nDay 4: 100 gold",
                MustContain = ["while ("],
                MustNotContain = ["Day 4"],
                Hint = "You need two variables: the day counter and the gold. Each iteration adds 25 to the gold, prints, then steps the day.",
                Solution = """
                    int day = 1;
                    int gold = 0;
                    while (day <= 4)
                    {
                        gold += 25;
                        Console.WriteLine($"Day {day}: {gold} gold");
                        day++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: lighting torches",
                Prompt = """
                    Without looking back, write a counting loop that starts its counter at 0 and runs while it's less than 4, printing each torch. Then use the counter after the loop:

                    ```text
                    Torch 0 lit.
                    Torch 1 lit.
                    Torch 2 lit.
                    Torch 3 lit.
                    4 torches are burning.
                    ```
                    """,
                ExpectedOutput = "Torch 0 lit.\nTorch 1 lit.\nTorch 2 lit.\nTorch 3 lit.\n4 torches are burning.",
                MustContain = ["while ("],
                MustNotContain = ["4 torches"],
                Hint = "After the loop, the counter holds the first value that failed the check. Print it with $\"...\".",
                Solution = """
                    int torch = 0;
                    while (torch < 4)
                    {
                        Console.WriteLine($"Torch {torch} lit.");
                        torch++;
                    }
                    Console.WriteLine($"{torch} torches are burning.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One wave short",
                Prompt = """
                    This program should fight five waves of attackers, but it only fights four. Fix the check so it prints:

                    ```text
                    Wave 1 attacks!
                    Wave 2 attacks!
                    Wave 3 attacks!
                    Wave 4 attacks!
                    Wave 5 attacks!
                    The walls hold.
                    ```
                    """,
                StarterCode = """
                    int wave = 1;
                    while (wave < 5)
                    {
                        Console.WriteLine($"Wave {wave} attacks!");
                        wave++;
                    }
                    Console.WriteLine("The walls hold.");
                    """,
                ExpectedOutput = "Wave 1 attacks!\nWave 2 attacks!\nWave 3 attacks!\nWave 4 attacks!\nWave 5 attacks!\nThe walls hold.",
                MustContain = ["while ("],
                Hint = "Write down the counter at each check: 1, 2, 3, 4, 5. Which of those does wave < 5 let through?",
                Solution = """
                    int wave = 1;
                    while (wave <= 5)
                    {
                        Console.WriteLine($"Wave {wave} attacks!");
                        wave++;
                    }
                    Console.WriteLine("The walls hold.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "How many blows?",
                Prompt = """
                    A troll has 50 health, and each blow takes 12 away. Write a program that keeps striking while the troll is above 0 and counts the blows. Don't work the answer out yourself: let the counter do it. It prints:

                    ```text
                    The troll falls after 5 blows.
                    ```
                    """,
                ExpectedOutput = "The troll falls after 5 blows.",
                MustContain = ["while (", "++"],
                MustNotContain = ["5 blows"],
                Hint = "Start blows at 0 before the loop. The loop's condition is about the troll's health; the counter just goes up by 1 inside the block.",
                Solution = """
                    int trollHealth = 50;
                    int blows = 0;
                    while (trollHealth > 0)
                    {
                        trollHealth -= 12;
                        blows++;
                    }
                    Console.WriteLine($"The troll falls after {blows} blows.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Quests to level 2",
                Prompt = """
                    You need 165 XP to reach level 2, and each quest gives 40. Write a program that keeps doing quests while you have less than 165 XP, counting them as it goes. It prints each quest, then how many it took:

                    ```text
                    Quest 1 done: 40 XP
                    Quest 2 done: 80 XP
                    Quest 3 done: 120 XP
                    Quest 4 done: 160 XP
                    Quest 5 done: 200 XP
                    Level 2 after 5 quests!
                    ```
                    """,
                ExpectedOutput = "Quest 1 done: 40 XP\nQuest 2 done: 80 XP\nQuest 3 done: 120 XP\nQuest 4 done: 160 XP\nQuest 5 done: 200 XP\nLevel 2 after 5 quests!",
                MustContain = ["while ("],
                MustNotContain = ["5 quests"],
                Hint = "The loop's condition is about XP. Inside the block: add 1 to the quest counter, add 40 to the XP, then print both.",
                Solution = """
                    int xp = 0;
                    int quests = 0;
                    while (xp < 165)
                    {
                        quests++;
                        xp += 40;
                        Console.WriteLine($"Quest {quests} done: {xp} XP");
                    }
                    Console.WriteLine($"Level 2 after {quests} quests!");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.2.d1",
                Prompt = """
                    This program should count the blows it takes to fell an ogre, but it doesn't run. Sharpen reports `CS0165: Use of unassigned local variable 'blows'`. Fix it so it prints:

                    ```text
                    The ogre falls after 4 blows.
                    ```
                    """,
                BrokenCode = """
                    int ogreHealth = 30;
                    int blows;
                    while (ogreHealth > 0)
                    {
                        ogreHealth -= 9;
                        blows++;
                    }
                    Console.WriteLine($"The ogre falls after {blows} blows.");
                    """,
                ExpectedOutput = "The ogre falls after 4 blows.",
                Hint = "blows++ adds 1 to blows. Added to what? C# never guesses a starting value.",
                Solution = """
                    int ogreHealth = 30;
                    int blows = 0;
                    while (ogreHealth > 0)
                    {
                        ogreHealth -= 9;
                        blows++;
                    }
                    Console.WriteLine($"The ogre falls after {blows} blows.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.2.d2",
                Prompt = """
                    This duel should last three rounds, but it lasts four. Fix it so it prints:

                    ```text
                    Round 1
                    Round 2
                    Round 3
                    ```
                    """,
                BrokenCode = """
                    int round = 0;
                    while (round <= 3)
                    {
                        round++;
                        Console.WriteLine($"Round {round}");
                    }
                    """,
                ExpectedOutput = "Round 1\nRound 2\nRound 3",
                Hint = "Write down the counter at each check: 0, 1, 2, 3, 4. How many of those pass round <= 3?",
                Solution = """
                    int round = 0;
                    while (round < 3)
                    {
                        round++;
                        Console.WriteLine($"Round {round}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a counter?",
                null,
                ["A variable a loop uses to count, such as how many times it has gone round", "A loop that runs a set number of times", "The condition at the top of a loop", "A method that counts the lines in a program"],
                0,
                "A counter is just a variable, usually an int, that the loop changes by a fixed step and checks in its condition."),
            new QuizQuestion(
                "Which loop runs its block exactly three times?",
                null,
                ["int i = 0; while (i < 3) { i++; }", "int i = 0; while (i <= 3) { i++; }", "int i = 1; while (i < 3) { i++; }", "int i = 3; while (i < 3) { i++; }"],
                0,
                "From 0 with < 3, the counter takes 0, 1 and 2: three iterations. From 0 with <= 3 it's four, from 1 with < 3 it's two, and from 3 with < 3 it's none."),
            new QuizQuestion(
                "What does this print?",
                """
                int count = 1;
                while (count <= 4)
                {
                    count++;
                }
                Console.WriteLine(count);
                """,
                ["5", "4", "1", "3"],
                0,
                "The loop keeps going while count is 4 or less. The last step takes it from 4 to 5, the check fails, and 5 is printed."),
            new QuizQuestion(
                "Why is a counter declared before the loop, not inside its block?",
                null,
                ["So it keeps its value from one iteration to the next, and the condition can see it", "Because variables can't be declared inside a block", "So the loop runs faster", "Because a counter must be the first line of a program"],
                0,
                "A variable declared inside the block is made fresh on every iteration and only exists inside it, so the condition can't use it (CS0103)."),
            new QuizQuestion(
                "What's wrong with this code?",
                """
                int found;
                while (found < 3)
                {
                    found++;
                }
                """,
                ["found has no starting value, so it's error CS0165", "found should be a string", "Nothing: found starts at 0", "The loop never runs"],
                0,
                "C# never guesses a starting value for a variable. Write int found = 0; so the first check has something to compare."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.2.c1", "What is a counter?", "A variable a loop uses to count, usually how many times it has gone round."),
            new RecapCard("1.5.2.c2", "What are the three parts of a counting loop?", "The start (before the loop), the check (the condition) and the step (at the end of the block)."),
            new RecapCard("1.5.2.c3", "How do you make a while loop go round exactly 3 times, counting from 0?", "int i = 0; while (i < 3) { ...; i++; }. The counter takes the values 0, 1 and 2."),
            new RecapCard("1.5.2.c4", "After int n = 1; while (n <= 3) { n++; }, what is n?", "4. A counter ends on the first value that failed the check."),
        ],
    };

    private static LessonContent ForLoops() => new()
    {
        LessonId = "1.5.3",
        Concept = """
            A **for loop** is a loop that sets up a counter, checks it and changes it, all in one line at the top. It's the loop to reach for when you know how many times to go round.

            Why you'd want it: counting loops are everywhere in games, from the rounds of a fight to the squares of a health bar. In a while loop, the start, the check and the step sit in three different places, and the step at the bottom is easy to forget. A for loop gathers them together where you can't miss them.

            It's like the heading of a training plan: "Swings 1 to 3, one at a time". Everything about the repeating is in one place, before the work itself.

            **Here's the counting loop from the last lesson, as a for loop:**

            ```
            for (int swing = 1; swing <= 3; swing++)
            {
                Console.WriteLine($"Swing {swing}!");
            }
            ```

            ```text
            Swing 1!
            Swing 2!
            Swing 3!
            ```

            **The top line, piece by piece:**

            - `for` is the keyword that starts the loop.
            - `int swing = 1;` is the start. It runs once, before anything else.
            - `swing <= 3;` is the check. It runs before every iteration, just like a while loop's condition.
            - `swing++` is the step. It runs after every iteration, at the end of the block. There's no semicolon after it.
            - Semicolons separate the three parts, all inside one pair of brackets.

            **The order it runs in:** the start; then the check, the block and the step; the check, the block and the step again; and so on, until the check is false.

            **The rules:**

            1. The counter declared in the top line belongs to the loop. Its scope is the loop, so it doesn't exist after it. Two loops, one after the other, can each have a counter with the same name.
            2. Short loops often name their counter `i`. Longer ones read better with a real name, like `swing` or `round`.
            3. The step can be anything that moves the counter: `i--` to count down, or `i += 2` to count in twos.
            4. Use a for loop when you know the count before the loop starts. Use a while loop when you keep going until something happens, like the wolf falling.

            **Common mistakes:**

            - Using the counter after the loop: **CS0103**, The name 'swing' does not exist in the current context. If you need a number after the loop, keep it in a variable declared before it.
            - Commas instead of semicolons between the three parts. The compiler can't make sense of the line, and reports errors.
            - Checking `<=` when you meant `<`, which goes round once too often.
            """,
        UnderTheHood = """
            The compiler turns a for loop into the same instructions as the while loop you'd write by hand: the start, then a check, the block, the step, and a jump back to the check. Neither kind of loop is faster. A for loop is simply easier to read when you're counting, because everything that controls the count is on one line.

            Why does the step run after the block, when it's written before it? The top line is a summary of the loop, not the order things happen in. Read it as "start here; keep going while this is true; after each iteration, do this", and it matches what really happens.

            The counter belonging to the loop is a good thing. Once the loop ends, nothing can change or misuse its counter by accident, and the next loop can use the same name for a counter of its own.
            """,
        Examples =
        [
            new WorkedExample(
                "Three swings, the for way",
                """
                for (int swing = 1; swing <= 3; swing++)
                {
                    Console.WriteLine($"Swing {swing}!");
                }
                """,
                """
                This prints the same three lines as the while loop in lesson 1.5.2, in three lines of code instead of five.

                The start, `int swing = 1`, runs once. Then the check, the block and the step take turns: the check passes with 1, 2 and 3, and fails with 4.

                **Try this:** change the step to `swing += 2` and the check to `swing <= 9`, and predict the output before you run it.
                """),
            new WorkedExample(
                "Drawing a bar",
                """
                int health = 7;
                Console.Write("Health [");
                for (int i = 0; i < health; i++)
                {
                    Console.Write("#");
                }
                Console.WriteLine("]");
                """,
                """
                This prints `Health [#######]`: one `#` for each point of health.

                Each iteration writes a single `#` with Write, so they all stay on one line. Counting from 0 with `< health` makes exactly `health` iterations. The WriteLine after the loop closes the bar and ends the line.

                Lesson 1.1.3 drew a bar like this by typing every `#`. Now the bar comes from a number, so it can change as the hero takes damage.

                **Try this:** set `health` to 12, then to 0, and run it each time.
                """),
            new WorkedExample(
                "Health at every level",
                """
                for (int level = 1; level <= 5; level++)
                {
                    int health = 100 + level * 14;
                    Console.WriteLine($"Level {level}: {health} health");
                }
                """,
                """
                The counter isn't just for counting: you can use it in a calculation. Each level adds 14 health to a base of 100, so this prints 114, 128, 142, 156 and 170.

                `health` is declared inside the block, so it's worked out fresh on each iteration.

                **Try this:** count down instead: start at 5, check `level >= 1`, and step with `level--`.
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
                """,
                "What does this print?",
                ["0123", "1234", "01234", "123"],
                0,
                "The counter starts at 0 and the block runs while i < 4: with 0, 1, 2 and 3. Write keeps them on one line."),
            new PredictQuestion(
                """
                for (int i = 10; i > 0; i -= 3)
                {
                    Console.WriteLine(i);
                }
                """,
                "What does this print?",
                ["10, 7, 4 and 1, each on its own line", "10, 7 and 4, each on its own line", "10, 7, 4, 1 and -2, each on its own line", "7, 4 and 1, each on its own line"],
                0,
                "The step takes 3 away each time. 10, 7, 4 and 1 all pass i > 0; the next value, -2, fails the check, so it isn't printed."),
            new PredictQuestion(
                """
                for (int i = 1; i <= 3; i++)
                {
                    Console.Write("*");
                }
                Console.WriteLine("!");
                """,
                "What does this print?",
                ["***!", "*!*!*!", "*** !", "**!"],
                0,
                "The loop writes three stars on one line. The WriteLine comes after the loop, so it runs once and finishes the line with !."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.3.e1",
                Tier = ExerciseTier.Core,
                Title = "From while to for",
                Prompt = """
                    This while loop counts four laps. Rewrite it as a for loop that prints exactly the same thing:

                    ```text
                    Lap 1 of the yard.
                    Lap 2 of the yard.
                    Lap 3 of the yard.
                    Lap 4 of the yard.
                    ```
                    """,
                StarterCode = """
                    int lap = 1;
                    while (lap <= 4)
                    {
                        Console.WriteLine($"Lap {lap} of the yard.");
                        lap++;
                    }
                    """,
                ExpectedOutput = "Lap 1 of the yard.\nLap 2 of the yard.\nLap 3 of the yard.\nLap 4 of the yard.",
                MustContain = ["for ("],
                MustNotContain = ["while"],
                Hint = "Move the start, the check and the step into the for loop's top line, separated by semicolons. The block keeps only the WriteLine.",
                Solution = """
                    for (int lap = 1; lap <= 4; lap++)
                    {
                        Console.WriteLine($"Lap {lap} of the yard.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Lanterns",
                Prompt = """
                    Write a for loop that prints:

                    ```text
                    Lantern 1 lit.
                    Lantern 2 lit.
                    Lantern 3 lit.
                    Lantern 4 lit.
                    Lantern 5 lit.
                    ```
                    """,
                ExpectedOutput = "Lantern 1 lit.\nLantern 2 lit.\nLantern 3 lit.\nLantern 4 lit.\nLantern 5 lit.",
                MustContain = ["for ("],
                MustNotContain = ["Lantern 5"],
                Hint = "for (start; check; step): start at 1, keep going while the counter is 5 or less, step with ++.",
                Solution = """
                    for (int lantern = 1; lantern <= 5; lantern++)
                    {
                        Console.WriteLine($"Lantern {lantern} lit.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A mana bar",
                Prompt = """
                    Write a program with `int mana = 8;` that draws this bar, with one `#` for each point of mana, using a for loop:

                    ```text
                    Mana [########]
                    ```
                    """,
                ExpectedOutput = "Mana [########]",
                MustContain = ["for ("],
                MustNotContain = ["##"],
                Hint = "Write the start of the bar, then a loop that writes one # per iteration with Console.Write, then the ] with WriteLine.",
                Solution = """
                    int mana = 8;
                    Console.Write("Mana [");
                    for (int i = 0; i < mana; i++)
                    {
                        Console.Write("#");
                    }
                    Console.WriteLine("]");
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The trainer's fees",
                Prompt = """
                    Training for a level costs 15 gold for each level number. Write a for loop that starts at level 2 and goes up to level 5, printing:

                    ```text
                    Level 2 training: 30 gold
                    Level 3 training: 45 gold
                    Level 4 training: 60 gold
                    Level 5 training: 75 gold
                    ```
                    """,
                ExpectedOutput = "Level 2 training: 30 gold\nLevel 3 training: 45 gold\nLevel 4 training: 60 gold\nLevel 5 training: 75 gold",
                MustContain = ["for ("],
                MustNotContain = ["30 gold"],
                Hint = "The start doesn't have to be 1. Work out the fee from the counter with level * 15.",
                Solution = """
                    for (int level = 2; level <= 5; level++)
                    {
                        Console.WriteLine($"Level {level} training: {level * 15} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the tower",
                Prompt = """
                    Without looking back, write a for loop that counts up in twos and prints the even floors of a tower, from 2 to 10:

                    ```text
                    Floor 2
                    Floor 4
                    Floor 6
                    Floor 8
                    Floor 10
                    ```
                    """,
                ExpectedOutput = "Floor 2\nFloor 4\nFloor 6\nFloor 8\nFloor 10",
                MustContain = ["for ("],
                MustNotContain = ["Floor 10"],
                Hint = "The step can be += 2. Start at 2 and keep going while the floor is 10 or less.",
                Solution = """
                    for (int floor = 2; floor <= 10; floor += 2)
                    {
                        Console.WriteLine($"Floor {floor}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A full health bar",
                Prompt = """
                    Write a program with `int health = 6;` and `int maxHealth = 10;` that draws a bar with a `#` for each point of health and a `-` for each point lost, then the numbers:

                    ```text
                    Health [######----] 6/10
                    ```

                    Use two for loops: one for the `#` signs and one for the dashes.
                    """,
                ExpectedOutput = "Health [######----] 6/10",
                MustContain = ["for ("],
                MustNotContain = ["##", "--"],
                Hint = "The first loop runs health times. The second can start its counter at health and go up to maxHealth.",
                Solution = """
                    int health = 6;
                    int maxHealth = 10;
                    Console.Write("Health [");
                    for (int i = 0; i < health; i++)
                    {
                        Console.Write("#");
                    }
                    for (int i = health; i < maxHealth; i++)
                    {
                        Console.Write("-");
                    }
                    Console.WriteLine($"] {health}/{maxHealth}");
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count it down",
                Prompt = """
                    This loop counts up. Change its top line so it counts down instead, and prints:

                    ```text
                    3...
                    2...
                    1...
                    Fight!
                    ```
                    """,
                StarterCode = """
                    for (int i = 1; i <= 3; i++)
                    {
                        Console.WriteLine($"{i}...");
                    }
                    Console.WriteLine("Fight!");
                    """,
                ExpectedOutput = "3...\n2...\n1...\nFight!",
                MustContain = ["for ("],
                Hint = "All three parts change: start at 3, keep going while i is at least 1, and step with --.",
                Solution = """
                    for (int i = 3; i >= 1; i--)
                    {
                        Console.WriteLine($"{i}...");
                    }
                    Console.WriteLine("Fight!");
                    """,
            },
            new Exercise
            {
                Id = "1.5.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Healing over time",
                Prompt = """
                    A healing potion restores 6 health at the start of each of 4 rounds, but your health can never go above 100. You start at 85. Write a for loop that prints your health after each round:

                    ```text
                    Round 1: 91/100
                    Round 2: 97/100
                    Round 3: 100/100
                    Round 4: 100/100
                    ```
                    """,
                ExpectedOutput = "Round 1: 91/100\nRound 2: 97/100\nRound 3: 100/100\nRound 4: 100/100",
                MustContain = ["for ("],
                MustNotContain = ["Round 4"],
                Hint = "Inside the loop: add 6, then an if statement that brings the health back down to the maximum when it goes over, then print.",
                Solution = """
                    int health = 85;
                    int maxHealth = 100;
                    for (int round = 1; round <= 4; round++)
                    {
                        health += 6;
                        if (health > maxHealth)
                        {
                            health = maxHealth;
                        }
                        Console.WriteLine($"Round {round}: {health}/{maxHealth}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.3.d1",
                Prompt = """
                    This duel should say how many rounds it lasted, but it doesn't run. Sharpen reports `CS0103: The name 'round' does not exist in the current context`. Fix it so it prints:

                    ```text
                    Round 1: steel rings on steel.
                    Round 2: steel rings on steel.
                    Round 3: steel rings on steel.
                    The duel lasted 3 rounds.
                    ```
                    """,
                BrokenCode = """
                    for (int round = 1; round <= 3; round++)
                    {
                        Console.WriteLine($"Round {round}: steel rings on steel.");
                    }
                    Console.WriteLine($"The duel lasted {round} rounds.");
                    """,
                ExpectedOutput = "Round 1: steel rings on steel.\nRound 2: steel rings on steel.\nRound 3: steel rings on steel.\nThe duel lasted 3 rounds.",
                Hint = "A for loop's counter only exists inside the loop. Keep the number of rounds in a variable of its own, declared before the loop, and use it in the check and in the last line.",
                Solution = """
                    int rounds = 3;
                    for (int round = 1; round <= rounds; round++)
                    {
                        Console.WriteLine($"Round {round}: steel rings on steel.");
                    }
                    Console.WriteLine($"The duel lasted {rounds} rounds.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.3.d2",
                Prompt = """
                    This bar should have one `#` for each point of stamina, but it has one too many. Fix it so it prints:

                    ```text
                    Stamina [#####]
                    ```
                    """,
                BrokenCode = """
                    int stamina = 5;
                    Console.Write("Stamina [");
                    for (int i = 0; i <= stamina; i++)
                    {
                        Console.Write("#");
                    }
                    Console.WriteLine("]");
                    """,
                ExpectedOutput = "Stamina [#####]",
                Hint = "Starting from 0, which counter values pass i <= 5? Count them.",
                Solution = """
                    int stamina = 5;
                    Console.Write("Stamina [");
                    for (int i = 0; i < stamina; i++)
                    {
                        Console.Write("#");
                    }
                    Console.WriteLine("]");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In for (int i = 0; i < 3; i++), when does i++ run?",
                null,
                ["After each iteration, just before the next check", "Before the first iteration", "Only once, when the loop starts", "Before every check, including the first"],
                0,
                "The step runs after the block, every time. Then the check decides whether there's another iteration."),
            new QuizQuestion(
                "Which part of a for loop's top line runs only once?",
                null,
                ["The start, such as int i = 0", "The check, such as i < 3", "The step, such as i++", "All three run only once"],
                0,
                "The start sets up the counter before anything else. The check and the step run again on every iteration."),
            new QuizQuestion(
                "What does this print?",
                """
                for (int i = 3; i > 0; i--)
                {
                    Console.Write(i);
                }
                """,
                ["321", "123", "3210", "32"],
                0,
                "The counter starts at 3 and counts down while it's above 0: 3, 2 and 1."),
            new QuizQuestion(
                "When is a for loop usually a better choice than a while loop?",
                null,
                ["When you know how many times to go round before the loop starts", "When you keep going until the player types quit", "When the loop must never end", "Never: a for loop can't do anything a while loop can"],
                0,
                "A for loop puts the counting in one line, which is clearest when you know the count. A while loop suits repeating until something happens."),
            new QuizQuestion(
                "Why does this give error CS0103?",
                """
                for (int i = 0; i < 3; i++)
                {
                }
                Console.WriteLine(i);
                """,
                ["i belongs to the loop, so it doesn't exist after it", "i was never given a starting value", "The loop's block is empty", "Console.WriteLine can't print numbers"],
                0,
                "A counter declared in a for loop's top line has the loop as its scope. After the loop, the name means nothing."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.3.c1", "What are the three parts of a for loop's top line?", "The start (runs once), the check (before every iteration) and the step (after every iteration), separated by semicolons."),
            new RecapCard("1.5.3.c2", "Write the top line of a for loop that runs 5 times.", "for (int i = 0; i < 5; i++)"),
            new RecapCard("1.5.3.c3", "Can you use a for loop's counter after the loop?", "No. It belongs to the loop. Keep anything you need afterwards in a variable declared before the loop."),
            new RecapCard("1.5.3.c4", "When do you choose a for loop, and when a while loop?", "A for loop when you know the count; a while loop when you repeat until something happens."),
        ],
    };

    private static LessonContent AskingUntilTheAnswerIsRight() => new()
    {
        LessonId = "1.5.4",
        Concept = """
            **Validation** means checking that input is something the program can use, and asking again if it isn't. With a loop, asking again is easy: keep asking while the answer is wrong.

            Why you'd want it: players mistype. Ask "north or south?" and someone types `nroth`. Ask how many arrows to buy and someone types `ten`, and `int.Parse` would stop the program with an exception. In lesson 1.4.8 you could spot a bad answer with an if statement, but all you could do was complain once. A loop can ask again, as many times as it takes.

            Think of a gatekeeper who won't open the gate until you say the password, however many wrong guesses you make.

            **Asking until the answer is right:**

            ```
            Console.WriteLine("Which way? north or south");
            string way = Console.ReadLine() ?? "";
            while (way != "north" && way != "south")
            {
                Console.WriteLine("Please type north or south.");
                way = Console.ReadLine() ?? "";
            }
            Console.WriteLine($"You head {way}.");
            ```

            If the player types `nroth` and then `north`, the program prints:

            ```text
            Which way? north or south
            Please type north or south.
            You head north.
            ```

            **Piece by piece:**

            - Ask once and read the answer, before the loop.
            - The condition describes a wrong answer: not north, and not south. While the answer is wrong, the block runs.
            - Inside the block, say what's wanted, then read again into the same variable. There's no `string` in front this time: you're putting a new value in the old variable, not declaring a new one.
            - When the loop ends, its condition is false, so the answer is right. Everything after the loop can trust it.

            **Numbers.** For a number, put `int.TryParse` (lesson 1.4.8) in the condition, so text that isn't a number is just another wrong answer:

            ```
            Console.WriteLine("How many arrows? (1 to 20)");
            string text = Console.ReadLine() ?? "";
            int arrows;
            while (!int.TryParse(text, out arrows) || arrows < 1 || arrows > 20)
            {
                Console.WriteLine("Please type a whole number from 1 to 20.");
                text = Console.ReadLine() ?? "";
            }
            Console.WriteLine($"You buy {arrows} arrows.");
            ```

            Read the condition as "while it isn't a number, or it's too small, or it's too big". `arrows` is declared before the loop so it can be used after it, and `out arrows`, without `int` in front, fills in that variable.

            **The rules:**

            1. Ask and read before the loop.
            2. Loop while the answer is wrong.
            3. Inside, say exactly what you want, then read again into the same variable.
            4. After the loop, the answer is good.

            **Common mistakes:**

            - Using `||` where you need `&&`. `way != "north" || way != "south"` is true for every answer, because every answer is different from at least one of them, so the loop never ends.
            - Forgetting to read again inside the block. The answer never changes, so the loop never ends.
            - Writing `string way = ...` inside the block. That declares a second variable with the same name as one that already exists around it: **CS0136**.
            """,
        UnderTheHood = """
            Why can everything after the loop trust the answer? A while loop only ends when its condition is false. The condition says "the answer is wrong", so once the loop is over, the answer can't be wrong. That's a promise the loop makes, and it's why validation is written as a loop rather than an if statement.

            Notice that this shape reads input in two places: once before the loop, and once inside it. Lesson 1.5.7 shows a loop that checks at the end instead of the start, which needs only one.

            What if there's no more input at all? When you tap Run on an example in a lesson, nobody can type, so `Console.ReadLine()` gives back null every time, and `?? ""` turns that into empty text. An "ask until it's right" loop would ask forever. That's why the examples in this lesson give up after three tries, the way a gatekeeper might lose patience. When you run a program of your own, Sharpen waits for you to type, so the plain loop is fine.
            """,
        Examples =
        [
            new WorkedExample(
                "The gatekeeper's password",
                """
                Console.WriteLine("The gatekeeper asks: what's the password?");
                string word = Console.ReadLine() ?? "";
                int tries = 1;
                while (word != "ember" && tries < 3)
                {
                    Console.WriteLine("Wrong. Try again.");
                    word = Console.ReadLine() ?? "";
                    tries++;
                }
                if (word == "ember")
                {
                    Console.WriteLine("The gate swings open.");
                }
                else
                {
                    Console.WriteLine("The gatekeeper turns you away.");
                }
                """,
                """
                The program asks once before the loop. The loop runs while the answer is wrong and there are tries left; each iteration asks again and counts the try.

                The loop can end for two reasons, so the if statement after it checks which: the right word, or no tries left.

                When you tap Run here, nobody can type, so every answer is empty: you'll see it ask three times and give up. In a program of your own, type it out, run it, and try `fire`, then `ember`.

                **Try this:** give the gatekeeper more patience, with 5 tries.
                """),
            new WorkedExample(
                "Arrows from the arrow-maker",
                """
                Console.WriteLine("How many arrows? (1 to 20)");
                string text = Console.ReadLine() ?? "";
                int arrows;
                int tries = 1;
                while ((!int.TryParse(text, out arrows) || arrows < 1 || arrows > 20) && tries < 3)
                {
                    Console.WriteLine("Please type a whole number from 1 to 20.");
                    text = Console.ReadLine() ?? "";
                    tries++;
                }
                if (arrows >= 1 && arrows <= 20)
                {
                    Console.WriteLine($"You buy {arrows} arrows.");
                }
                else
                {
                    Console.WriteLine("The arrow-maker shrugs and goes back to work.");
                }
                """,
                """
                The condition is the one from the Concept, in brackets, with `&& tries < 3` added: keep asking while the answer is no good and there are tries left.

                `int.TryParse` fills in `arrows` every time the condition is checked: with the number if the text is one, and with 0 if it isn't. So after the loop, `arrows` always has a value, and the if statement can check whether it's a good one.

                With nobody typing, the text is always empty, so you'll see the request twice and the arrow-maker give up. Typed out in a program of your own, try `lots`, then `50`, then `12`.

                **Try this:** change the range to 1 to 50, in the condition, the messages and the if statement.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("north or south?");
                string way = Console.ReadLine() ?? "";
                while (way != "north" && way != "south")
                {
                    Console.WriteLine("Please type north or south.");
                    way = Console.ReadLine() ?? "";
                }
                Console.WriteLine($"You head {way}.");
                """,
                "The player types South, then south. How many times is Please type north or south. printed?",
                ["Once: South with a capital S isn't the same text as south", "Never: South counts as south", "Twice", "It's printed forever"],
                0,
                "Text comparisons are exact, capitals included (lesson 1.4.9). South fails the check, so the program asks once; south passes."),
            new PredictQuestion(
                """
                string answer = Console.ReadLine() ?? "";
                while (answer != "yes" || answer != "no")
                {
                    Console.WriteLine("yes or no?");
                    answer = Console.ReadLine() ?? "";
                }
                """,
                "The player types yes. What happens?",
                ["It asks again, and keeps asking whatever is typed", "The loop ends, because the answer is yes", "It doesn't run: CS0029", "It asks once more, then stops"],
                0,
                "yes isn't no, so answer != \"no\" is true, and with || one true side is enough. Every answer differs from yes or from no, so the condition is always true. It needs &&."),
            new PredictQuestion(
                """
                string text = "12";
                int gold;
                while (!int.TryParse(text, out gold) || gold > 10)
                {
                    Console.WriteLine("Too much!");
                    text = "7";
                }
                Console.WriteLine(gold);
                """,
                "What does this print?",
                ["Too much! and then 7", "12", "Too much! and then 12", "Only 7"],
                0,
                "12 is a number, but it's more than 10, so the block runs once and changes the text to 7. On the next check, 7 passes, and the loop ends with gold holding 7."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Ask again, not once",
                Prompt = """
                    This program checks the answer with an if statement, so it only asks again once. Change one word so it keeps asking until the answer is yes or no.

                    The check types `maybe`, then `perhaps`, then `yes`, so the output should be:

                    ```text
                    Accept the quest? (yes or no)
                    Please type yes or no.
                    Please type yes or no.
                    You said yes.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Accept the quest? (yes or no)");
                    string answer = Console.ReadLine() ?? "";
                    if (answer != "yes" && answer != "no")
                    {
                        Console.WriteLine("Please type yes or no.");
                        answer = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"You said {answer}.");
                    """,
                Input = ["maybe", "perhaps", "yes"],
                ExpectedOutput = "Accept the quest? (yes or no)\nPlease type yes or no.\nPlease type yes or no.\nYou said yes.",
                MustContain = ["while ("],
                Hint = "An if statement runs its block once at most. Which keyword runs it again for as long as the condition is true?",
                Solution = """
                    Console.WriteLine("Accept the quest? (yes or no)");
                    string answer = Console.ReadLine() ?? "";
                    while (answer != "yes" && answer != "no")
                    {
                        Console.WriteLine("Please type yes or no.");
                        answer = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"You said {answer}.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Choose a class",
                Prompt = """
                    Write a program that asks the player to choose a class, and keeps asking until they type `warrior`, `mage` or `rogue`.

                    The check types `wizard`, then `mage`, so the output should be:

                    ```text
                    Choose your class: warrior, mage or rogue
                    That's not a class. Type warrior, mage or rogue.
                    You are a mage.
                    ```
                    """,
                Input = ["wizard", "mage"],
                ExpectedOutput = "Choose your class: warrior, mage or rogue\nThat's not a class. Type warrior, mage or rogue.\nYou are a mage.",
                MustContain = ["while ("],
                Hint = "Ask and read before the loop. A wrong answer is not warrior, and not mage, and not rogue: three != checks joined with &&.",
                Solution = """
                    Console.WriteLine("Choose your class: warrior, mage or rogue");
                    string choice = Console.ReadLine() ?? "";
                    while (choice != "warrior" && choice != "mage" && choice != "rogue")
                    {
                        Console.WriteLine("That's not a class. Type warrior, mage or rogue.");
                        choice = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"You are a {choice}.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e3",
                Tier = ExerciseTier.Core,
                Title = "A number of potions",
                Prompt = """
                    Write a program that asks how many potions to buy, and keeps asking until the answer is a whole number. Use `int.TryParse` in the loop's condition.

                    The check types `two`, then `2`, so the output should be:

                    ```text
                    How many potions?
                    Please type a whole number.
                    You buy 2 potions.
                    ```
                    """,
                Input = ["two", "2"],
                ExpectedOutput = "How many potions?\nPlease type a whole number.\nYou buy 2 potions.",
                MustContain = ["TryParse", "while ("],
                Hint = "Declare int potions; before the loop. The condition is !int.TryParse(text, out potions): while it isn't a number.",
                Solution = """
                    Console.WriteLine("How many potions?");
                    string text = Console.ReadLine() ?? "";
                    int potions;
                    while (!int.TryParse(text, out potions))
                    {
                        Console.WriteLine("Please type a whole number.");
                        text = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"You buy {potions} potions.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Pick a door",
                Prompt = """
                    Write a program that asks the player to choose a door from 1 to 3, and keeps asking until they type one of those numbers.

                    The check types `4`, then `door`, then `3`, so the output should be:

                    ```text
                    Choose a door: 1, 2 or 3
                    There's no door like that. Choose 1, 2 or 3.
                    There's no door like that. Choose 1, 2 or 3.
                    You open door 3.
                    ```
                    """,
                Input = ["4", "door", "3"],
                ExpectedOutput = "Choose a door: 1, 2 or 3\nThere's no door like that. Choose 1, 2 or 3.\nThere's no door like that. Choose 1, 2 or 3.\nYou open door 3.",
                MustContain = ["TryParse", "while ("],
                Hint = "A wrong answer isn't a number, or is less than 1, or is more than 3. Join the three with ||.",
                Solution = """
                    Console.WriteLine("Choose a door: 1, 2 or 3");
                    string text = Console.ReadLine() ?? "";
                    int door;
                    while (!int.TryParse(text, out door) || door < 1 || door > 3)
                    {
                        Console.WriteLine("There's no door like that. Choose 1, 2 or 3.");
                        text = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"You open door {door}.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: rest at the inn",
                Prompt = """
                    Without looking back, write a program that asks whether to rest at the inn and keeps asking until the answer is yes or no. Accept capitals too, so `YES` and `No` count: make what's typed lower case with ToLower (lesson 1.4.9). Then answer with an if statement.

                    The check types `Maybe`, then `NO`, so the output should be:

                    ```text
                    Rest at the inn? (yes or no)
                    Please answer yes or no.
                    You head back out into the night.
                    ```

                    If the answer had been yes, the last line would be `You sleep soundly.`
                    """,
                Input = ["Maybe", "NO"],
                ExpectedOutput = "Rest at the inn? (yes or no)\nPlease answer yes or no.\nYou head back out into the night.",
                MustContain = ["while (", "ToLower"],
                Hint = "(Console.ReadLine() ?? \"\").ToLower() reads a line and makes it lower case. Use it in both places you read.",
                Solution = """
                    Console.WriteLine("Rest at the inn? (yes or no)");
                    string answer = (Console.ReadLine() ?? "").ToLower();
                    while (answer != "yes" && answer != "no")
                    {
                        Console.WriteLine("Please answer yes or no.");
                        answer = (Console.ReadLine() ?? "").ToLower();
                    }
                    if (answer == "yes")
                    {
                        Console.WriteLine("You sleep soundly.");
                    }
                    else
                    {
                        Console.WriteLine("You head back out into the night.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A gift for the temple",
                Prompt = """
                    You have 30 gold in your purse. Write a program that asks how much to give to the temple, and keeps asking until the answer is a whole number from 1 to the gold in your purse. Keep the purse in a variable, and use it in the condition and the messages. Then take the gift out of the purse.

                    The check types `40`, then `-5`, then `ten`, then `15`, so the output should be:

                    ```text
                    How much will you give to the temple? You have 30 gold.
                    You can give from 1 to 30 gold.
                    You can give from 1 to 30 gold.
                    You can give from 1 to 30 gold.
                    You give 15 gold. 15 gold stays in your purse.
                    ```
                    """,
                Input = ["40", "-5", "ten", "15"],
                ExpectedOutput = "How much will you give to the temple? You have 30 gold.\nYou can give from 1 to 30 gold.\nYou can give from 1 to 30 gold.\nYou can give from 1 to 30 gold.\nYou give 15 gold. 15 gold stays in your purse.",
                MustContain = ["while (", "TryParse"],
                MustNotContain = ["30 gold"],
                Hint = "The check is the same shape as for a door from 1 to 3, with purse in place of 3. After the loop, use -= to take the gift out.",
                Solution = """
                    int purse = 30;
                    Console.WriteLine($"How much will you give to the temple? You have {purse} gold.");
                    string text = Console.ReadLine() ?? "";
                    int gift;
                    while (!int.TryParse(text, out gift) || gift < 1 || gift > purse)
                    {
                        Console.WriteLine($"You can give from 1 to {purse} gold.");
                        text = Console.ReadLine() ?? "";
                    }
                    purse -= gift;
                    Console.WriteLine($"You give {gift} gold. {purse} gold stays in your purse.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Check the range too",
                Prompt = """
                    This program makes sure the answer is a number, but it lets 0 through, and you can't hire 0 guards. Change the condition so it only accepts a number from 1 to 5.

                    The check types `0`, then `7`, then `3`, so the output should be:

                    ```text
                    How many guards will you hire? (1 to 5)
                    Please type a number from 1 to 5.
                    Please type a number from 1 to 5.
                    You hire 3 guards.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("How many guards will you hire? (1 to 5)");
                    string text = Console.ReadLine() ?? "";
                    int guards;
                    while (!int.TryParse(text, out guards))
                    {
                        Console.WriteLine("Please type a number from 1 to 5.");
                        text = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"You hire {guards} guards.");
                    """,
                Input = ["0", "7", "3"],
                ExpectedOutput = "How many guards will you hire? (1 to 5)\nPlease type a number from 1 to 5.\nPlease type a number from 1 to 5.\nYou hire 3 guards.",
                MustContain = ["while ("],
                Hint = "Add two more ways to be wrong to the condition, joined with ||: too small, or too big.",
                Solution = """
                    Console.WriteLine("How many guards will you hire? (1 to 5)");
                    string text = Console.ReadLine() ?? "";
                    int guards;
                    while (!int.TryParse(text, out guards) || guards < 1 || guards > 5)
                    {
                        Console.WriteLine("Please type a number from 1 to 5.");
                        text = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"You hire {guards} guards.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The smith's counter",
                Prompt = """
                    The smith sells swords for 12 gold and shields for 9. Write a program that asks which the player wants, keeping on until they type sword or shield in any capitals, and then asks how many, keeping on until it's a number from 1 to 3. Then print the cost.

                    The check types `axe`, `Shield`, `zero`, `4`, then `2`, so the output should be:

                    ```text
                    The smith sells swords (12 gold) and shields (9 gold). Which do you want?
                    We don't sell that. Type sword or shield.
                    How many? (1 to 3)
                    Please type a number from 1 to 3.
                    Please type a number from 1 to 3.
                    That's 18 gold for 2 shields.
                    ```
                    """,
                Input = ["axe", "Shield", "zero", "4", "2"],
                ExpectedOutput = "The smith sells swords (12 gold) and shields (9 gold). Which do you want?\nWe don't sell that. Type sword or shield.\nHow many? (1 to 3)\nPlease type a number from 1 to 3.\nPlease type a number from 1 to 3.\nThat's 18 gold for 2 shields.",
                MustContain = ["while (", "TryParse"],
                MustNotContain = ["18 gold"],
                Hint = "Two validation loops, one after the other. Between them, set the price with an if statement. The cost is price * count.",
                Solution = """
                    Console.WriteLine("The smith sells swords (12 gold) and shields (9 gold). Which do you want?");
                    string item = (Console.ReadLine() ?? "").ToLower();
                    while (item != "sword" && item != "shield")
                    {
                        Console.WriteLine("We don't sell that. Type sword or shield.");
                        item = (Console.ReadLine() ?? "").ToLower();
                    }
                    int price = 12;
                    if (item == "shield")
                    {
                        price = 9;
                    }
                    Console.WriteLine("How many? (1 to 3)");
                    string text = Console.ReadLine() ?? "";
                    int count;
                    while (!int.TryParse(text, out count) || count < 1 || count > 3)
                    {
                        Console.WriteLine("Please type a number from 1 to 3.");
                        text = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"That's {price * count} gold for {count} {item}s.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.4.d1",
                Prompt = """
                    This program should keep asking until the player picks a weapon, but it doesn't run. Sharpen reports `CS0136: A local or parameter named 'weapon' cannot be declared in this scope because that name is used in an enclosing local scope to define a local or parameter`.

                    The check types `axe`, then `bow`. Fix it so it prints:

                    ```text
                    Choose a weapon: sword or bow
                    Please type sword or bow.
                    You take the bow.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("Choose a weapon: sword or bow");
                    string weapon = Console.ReadLine() ?? "";
                    while (weapon != "sword" && weapon != "bow")
                    {
                        Console.WriteLine("Please type sword or bow.");
                        string weapon = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"You take the {weapon}.");
                    """,
                Input = ["axe", "bow"],
                ExpectedOutput = "Choose a weapon: sword or bow\nPlease type sword or bow.\nYou take the bow.",
                Hint = "Inside the loop you want to change the weapon variable that already exists, not declare a new one.",
                Solution = """
                    Console.WriteLine("Choose a weapon: sword or bow");
                    string weapon = Console.ReadLine() ?? "";
                    while (weapon != "sword" && weapon != "bow")
                    {
                        Console.WriteLine("Please type sword or bow.");
                        weapon = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"You take the {weapon}.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is validation?",
                null,
                ["Checking that input is something the program can use, and asking again if it isn't", "Turning text into a number", "Printing a question before reading input", "Making a program run faster"],
                0,
                "Validation checks input before the program relies on it. A loop makes it possible to ask again until the input is good."),
            new QuizQuestion(
                "Which condition keeps a loop going while the answer is neither yes nor no?",
                null,
                ["answer != \"yes\" && answer != \"no\"", "answer != \"yes\" || answer != \"no\"", "answer == \"yes\" && answer == \"no\"", "answer == \"yes\" || answer == \"no\""],
                0,
                "Neither yes nor no means not yes and not no, so both must be true: &&. With || the condition is true for every answer."),
            new QuizQuestion(
                "Inside a validation loop, why write answer = Console.ReadLine() ?? \"\"; and not string answer = ...?",
                null,
                ["To put the new answer in the variable the condition checks; declaring it again is error CS0136", "Because string can only be written once in a program", "Because ReadLine can't be used inside a loop", "There's no difference between them"],
                0,
                "The condition checks the variable declared before the loop. Putting string in front declares a second variable with the same name, which C# doesn't allow there."),
            new QuizQuestion(
                "When a validation loop ends, what do you know about the answer?",
                null,
                ["It passed the check, because the loop only ends when its condition is false", "The player gave up", "It was right the first time", "Nothing: you must check it again"],
                0,
                "The condition describes a wrong answer. The loop only stops when that condition is false, so whatever is left must be right."),
            new QuizQuestion(
                "Why use int.TryParse rather than int.Parse to check a typed number?",
                null,
                ["TryParse gives false for text that isn't a number, so you can ask again; Parse would throw an exception", "TryParse is shorter to type", "Parse can't read numbers bigger than 10", "TryParse turns words like ten into numbers"],
                0,
                "int.Parse stops the program with an exception when the text isn't a number. TryParse just answers false, which fits straight into a loop's condition."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.4.c1", "What is validation?", "Checking that input is something the program can use, and asking again if it isn't."),
            new RecapCard("1.5.4.c2", "What's the shape of an ask-until-it's-right loop?", "Ask and read before the loop; loop while the answer is wrong; inside, say what's wanted and read again into the same variable."),
            new RecapCard("1.5.4.c3", "How do you write \"neither north nor south\"?", "way != \"north\" && way != \"south\". With || it would be true for every answer."),
            new RecapCard("1.5.4.c4", "How do you keep asking until the text is a number from 1 to 20?", "while (!int.TryParse(text, out n) || n < 1 || n > 20), reading text again inside the loop."),
        ],
    };

    private static LessonContent AddingUpAndKeepingTheBest() => new()
    {
        LessonId = "1.5.5",
        Concept = """
            A **running total** is a variable that a loop adds to each time round, so by the end it holds the total. Its partner is a variable that keeps the best value so far: the biggest hit, the highest bid, the cheapest price.

            Why you'd want them: after a fight, a game tells you how much damage you dealt and what your best hit was. After a day at the market, it adds up your takings. Both come from loops that remember something as they go.

            Think of dropping coins into a jar, one at a time: the jar always holds everything so far. And think of a judge at a jumping contest, who keeps the best jump in mind and only changes it when someone beats it.

            **Adding up:**

            ```
            int totalDamage = 0;
            for (int round = 1; round <= 3; round++)
            {
                int damage = round * 5;
                totalDamage += damage;
                Console.WriteLine($"Round {round}: {damage} damage. Total: {totalDamage}");
            }
            ```

            ```text
            Round 1: 5 damage. Total: 5
            Round 2: 10 damage. Total: 15
            Round 3: 15 damage. Total: 30
            ```

            **Piece by piece:**

            - `int totalDamage = 0;` comes before the loop. It starts at 0 because nothing has been added yet, and it's declared outside the loop so it keeps its value from one iteration to the next.
            - `totalDamage += damage;` adds this round's damage to everything so far.
            - After the loop, `totalDamage` holds the whole total.

            **Keeping the best.** Declare a variable for the best before the loop:

            ```
            int bestHit = 0;
            ```

            Then, inside the loop, after working out `damage`:

            ```
            if (damage > bestHit)
            {
                bestHit = damage;
            }
            ```

            Each iteration compares this value with the best so far, and replaces the best only when it's beaten. Starting at 0 works when every value is 0 or more.

            **Keeping the smallest.** Turn the comparison round, `price < cheapest`, and take care with the starting value: a cheapest of 0 would never be beaten. Let the first value in, as in `if (shop == 1 || price < cheapest)`, so the first price becomes the cheapest so far.

            **The rules:**

            1. Declare the total, or the best, before the loop, with a starting value.
            2. Change it inside the loop.
            3. Use it after the loop.

            **Common mistakes:**

            - Declaring the total inside the loop's block. It starts again at 0 on every iteration, and it doesn't exist after the loop: **CS0103**.
            - Leaving out the starting value, as in `int total;`: **CS0165**, Use of unassigned local variable 'total'.
            - Writing `total = damage;` instead of `total += damage;`. Each iteration replaces the total, so you're left with the last value, not the sum.
            """,
        UnderTheHood = """
            `totalDamage += damage` is short for `totalDamage = totalDamage + damage`: the computer reads the total so far, adds this iteration's value, and stores the answer back. A little table shows it happening:

            ```text
            round   damage   totalDamage
            start   -        0
            1       5        5
            2       10       15
            3       15       30
            ```

            Notice what the loop doesn't keep. On each iteration, `damage` is made fresh, and the last iteration's value is gone. The loop never stores all three damages, only what you ask it to remember: here, the total. If you want the best hit too, it needs a variable of its own. Unit 1.8 shows a way to keep every value, for when you need them all.

            Totals, bests and counters (lesson 1.5.2) work well together. With a counter and a total, you know how many values there were and what they add up to: everything a fight report needs.
            """,
        Examples =
        [
            new WorkedExample(
                "Total damage",
                """
                int totalDamage = 0;
                for (int round = 1; round <= 3; round++)
                {
                    int damage = round * 5;
                    totalDamage += damage;
                    Console.WriteLine($"Round {round}: {damage} damage. Total: {totalDamage}");
                }
                """,
                """
                Each round deals 5 more damage than the last: 5, 10 and 15. The total grows with each one: 5, then 15, then 30.

                `totalDamage` is declared before the loop, so it survives from one iteration to the next. `damage` is declared inside, because each round works out its own.

                **Try this:** add a line after the loop that prints `Fight over. Total damage: 30`, using the variable.
                """),
            new WorkedExample(
                "The best hit",
                """
                int bestHit = 0;
                int bestRound = 0;
                for (int round = 1; round <= 5; round++)
                {
                    int damage = 5 + round * 2;
                    if (round == 3)
                    {
                        damage *= 2;
                    }
                    Console.WriteLine($"Round {round}: {damage} damage");
                    if (damage > bestHit)
                    {
                        bestHit = damage;
                        bestRound = round;
                    }
                }
                Console.WriteLine($"Best hit: {bestHit} damage, in round {bestRound}.");
                """,
                """
                The hits are 7, 9, 22, 13 and 15: round 3 lands a double hit.

                The second if statement keeps the best so far. It changes `bestHit` in rounds 1, 2 and 3, because each beats the one before. Rounds 4 and 5 don't beat 22, so the best stays put. It also remembers which round the best came from.

                **Try this:** make the double hit land in round 5 instead. Which round has the best hit now?
                """),
            new WorkedExample(
                "Counting coins",
                """
                int total = 0;
                Console.WriteLine("Type each coin's value. Press Enter on an empty line to finish.");
                string text = Console.ReadLine() ?? "";
                while (text != "")
                {
                    if (int.TryParse(text, out int coin))
                    {
                        total += coin;
                    }
                    else
                    {
                        Console.WriteLine("That's not a number, so it's left out.");
                    }
                    text = Console.ReadLine() ?? "";
                }
                Console.WriteLine($"Total: {total} gold");
                """,
                """
                A running total works with input too. The loop keeps reading until the player presses Enter on an empty line, adding each number to the total.

                When you tap Run here, nobody can type, so the first line read is empty, the loop never starts, and the total is 0. In a program of your own, type it out and enter `5`, `12` and `3`, then an empty line, to get 20.

                **Try this:** add a counter, and print how many coins were added as well as the total.
                """),
        ],
        Predictions =
        [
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
                ["10", "4", "11", "0"],
                0,
                "The total collects 1, 2, 3 and 4 in turn: 1, 3, 6, then 10."),
            new PredictQuestion(
                """
                for (int day = 1; day <= 3; day++)
                {
                    int total = 0;
                    total += 5;
                    Console.WriteLine(total);
                }
                """,
                "What does this print?",
                ["5, 5 and 5", "5, 10 and 15", "15", "0, 5 and 10"],
                0,
                "total is declared inside the block, so it's made fresh at 0 on every iteration. Each day adds 5 to 0."),
            new PredictQuestion(
                """
                int total = 0;
                for (int round = 1; round <= 3; round++)
                {
                    total = round * 10;
                }
                Console.WriteLine(total);
                """,
                "What does this print?",
                ["30", "60", "10", "0"],
                0,
                "= replaces the value each time, so total is just the last round's 30. Adding needs +=, which would give 60."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Add it up",
                Prompt = """
                    This program prints the damage from four rounds. Add a running total, and print it after the loop:

                    ```text
                    Round 1: 3 damage
                    Round 2: 6 damage
                    Round 3: 9 damage
                    Round 4: 12 damage
                    Total damage: 30
                    ```
                    """,
                StarterCode = """
                    for (int round = 1; round <= 4; round++)
                    {
                        int damage = round * 3;
                        Console.WriteLine($"Round {round}: {damage} damage");
                    }
                    """,
                ExpectedOutput = "Round 1: 3 damage\nRound 2: 6 damage\nRound 3: 9 damage\nRound 4: 12 damage\nTotal damage: 30",
                MustContain = ["+="],
                MustNotContain = ["Total damage: 30"],
                Hint = "Declare the total before the loop, starting at 0. Add each round's damage to it with +=, and print it after the loop.",
                Solution = """
                    int totalDamage = 0;
                    for (int round = 1; round <= 4; round++)
                    {
                        int damage = round * 3;
                        totalDamage += damage;
                        Console.WriteLine($"Round {round}: {damage} damage");
                    }
                    Console.WriteLine($"Total damage: {totalDamage}");
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Market days",
                Prompt = """
                    Each day you sell a few more pelts: day 1 earns 11 gold, day 2 earns 12, and so on, 10 plus the day's number. Write a program that adds up five days:

                    ```text
                    Day 1: 11 gold
                    Day 2: 12 gold
                    Day 3: 13 gold
                    Day 4: 14 gold
                    Day 5: 15 gold
                    Total: 65 gold
                    ```
                    """,
                ExpectedOutput = "Day 1: 11 gold\nDay 2: 12 gold\nDay 3: 13 gold\nDay 4: 14 gold\nDay 5: 15 gold\nTotal: 65 gold",
                MustContain = ["+="],
                MustNotContain = ["65"],
                Hint = "A for loop over the days. Inside: work out the day's gold as 10 + day, add it to the total, print it.",
                Solution = """
                    int total = 0;
                    for (int day = 1; day <= 5; day++)
                    {
                        int earned = 10 + day;
                        total += earned;
                        Console.WriteLine($"Day {day}: {earned} gold");
                    }
                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Chests of gold",
                Prompt = """
                    Write a program that reads the gold from each chest the player opens, one number per line, until they press Enter on an empty line. Then print the total. Every number typed is a whole number.

                    The check types `12`, `30`, `8`, then an empty line, so the output should be:

                    ```text
                    Type the gold from each chest. Press Enter on an empty line to finish.
                    Total: 50 gold
                    ```
                    """,
                Input = ["12", "30", "8", ""],
                ExpectedOutput = "Type the gold from each chest. Press Enter on an empty line to finish.\nTotal: 50 gold",
                MustContain = ["+=", "while ("],
                MustNotContain = ["50"],
                Hint = "Read one line before the loop. Loop while it isn't \"\": add int.Parse of it to the total, then read the next line.",
                Solution = """
                    int total = 0;
                    Console.WriteLine("Type the gold from each chest. Press Enter on an empty line to finish.");
                    string text = Console.ReadLine() ?? "";
                    while (text != "")
                    {
                        total += int.Parse(text);
                        text = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e4",
                Tier = ExerciseTier.Core,
                Title = "The best hit",
                Prompt = """
                    Write a program that asks for the damage of 4 hits, one at a time, and then prints the biggest.

                    The check types `8`, `17`, `5`, then `12`, so the output should be:

                    ```text
                    Damage of hit 1?
                    Damage of hit 2?
                    Damage of hit 3?
                    Damage of hit 4?
                    Best hit: 17
                    ```
                    """,
                Input = ["8", "17", "5", "12"],
                ExpectedOutput = "Damage of hit 1?\nDamage of hit 2?\nDamage of hit 3?\nDamage of hit 4?\nBest hit: 17",
                MustContain = ["if ("],
                MustNotContain = ["17"],
                Hint = "Declare best = 0 before the loop. Inside: ask, read a number with int.Parse, and replace best if the number is bigger.",
                Solution = """
                    int best = 0;
                    for (int hit = 1; hit <= 4; hit++)
                    {
                        Console.WriteLine($"Damage of hit {hit}?");
                        int damage = int.Parse(Console.ReadLine() ?? "");
                        if (damage > best)
                        {
                            best = damage;
                        }
                    }
                    Console.WriteLine($"Best hit: {best}");
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three purses",
                Prompt = """
                    Without looking back, write a program that asks for the gold in three purses, then prints their total and the biggest purse.

                    The check types `7`, `21`, then `14`, so the output should be:

                    ```text
                    Gold in purse 1?
                    Gold in purse 2?
                    Gold in purse 3?
                    Total: 42 gold
                    Biggest purse: 21 gold
                    ```
                    """,
                Input = ["7", "21", "14"],
                ExpectedOutput = "Gold in purse 1?\nGold in purse 2?\nGold in purse 3?\nTotal: 42 gold\nBiggest purse: 21 gold",
                MustContain = ["+=", "if ("],
                MustNotContain = ["42", "21"],
                Hint = "Two variables before the loop, both starting at 0: a total and a biggest. Each iteration reads a number, adds it to the total, and checks it against the biggest.",
                Solution = """
                    int total = 0;
                    int biggest = 0;
                    for (int purse = 1; purse <= 3; purse++)
                    {
                        Console.WriteLine($"Gold in purse {purse}?");
                        int gold = int.Parse(Console.ReadLine() ?? "");
                        total += gold;
                        if (gold > biggest)
                        {
                            biggest = gold;
                        }
                    }
                    Console.WriteLine($"Total: {total} gold");
                    Console.WriteLine($"Biggest purse: {biggest} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "XP from kills",
                Prompt = """
                    Write a program that reads the XP from each kill, one number per line, until the player presses Enter on an empty line. Then print how many kills there were and the XP they add up to.

                    The check types `45`, `60`, `55`, then an empty line, so the output should be:

                    ```text
                    Type the XP from each kill. Press Enter on an empty line to finish.
                    3 kills, 160 XP
                    ```
                    """,
                Input = ["45", "60", "55", ""],
                ExpectedOutput = "Type the XP from each kill. Press Enter on an empty line to finish.\n3 kills, 160 XP",
                MustContain = ["+=", "while ("],
                MustNotContain = ["160"],
                Hint = "A counter and a running total, side by side. Each line that isn't empty adds 1 to the counter and its number to the total.",
                Solution = """
                    int kills = 0;
                    int totalXp = 0;
                    Console.WriteLine("Type the XP from each kill. Press Enter on an empty line to finish.");
                    string text = Console.ReadLine() ?? "";
                    while (text != "")
                    {
                        kills++;
                        totalXp += int.Parse(text);
                        text = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"{kills} kills, {totalXp} XP");
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The cheapest shop",
                Prompt = """
                    This program should find the cheapest of three prices, but it always says 0: no price is ever less than its starting value. Fix it so the first price counts as the cheapest so far.

                    The check types `15`, `9`, then `12`, so the output should be:

                    ```text
                    Price at shop 1?
                    Price at shop 2?
                    Price at shop 3?
                    Cheapest: 9 gold
                    ```
                    """,
                StarterCode = """
                    int cheapest = 0;
                    for (int shop = 1; shop <= 3; shop++)
                    {
                        Console.WriteLine($"Price at shop {shop}?");
                        int price = int.Parse(Console.ReadLine() ?? "");
                        if (price < cheapest)
                        {
                            cheapest = price;
                        }
                    }
                    Console.WriteLine($"Cheapest: {cheapest} gold");
                    """,
                Input = ["15", "9", "12"],
                ExpectedOutput = "Price at shop 1?\nPrice at shop 2?\nPrice at shop 3?\nCheapest: 9 gold",
                MustContain = ["if ("],
                MustNotContain = ["9 gold"],
                Hint = "Let the first shop's price in whatever it is: shop == 1 || price < cheapest.",
                Solution = """
                    int cheapest = 0;
                    for (int shop = 1; shop <= 3; shop++)
                    {
                        Console.WriteLine($"Price at shop {shop}?");
                        int price = int.Parse(Console.ReadLine() ?? "");
                        if (shop == 1 || price < cheapest)
                        {
                            cheapest = price;
                        }
                    }
                    Console.WriteLine($"Cheapest: {cheapest} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.5.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The troll fight report",
                Prompt = """
                    A troll has 60 health. Write a program that asks for the damage of each hit and keeps going while the troll is above 0. When it falls, print a report: how many hits it took, the total damage and the best hit.

                    The check types `14`, `22`, `9`, then `18`, so the output should be:

                    ```text
                    The troll has 60 health.
                    Your hit?
                    Troll health: 46
                    Your hit?
                    Troll health: 24
                    Your hit?
                    Troll health: 15
                    Your hit?
                    Troll health: -3
                    The troll falls after 4 hits.
                    Total damage: 63
                    Best hit: 22
                    ```
                    """,
                Input = ["14", "22", "9", "18"],
                ExpectedOutput = "The troll has 60 health.\nYour hit?\nTroll health: 46\nYour hit?\nTroll health: 24\nYour hit?\nTroll health: 15\nYour hit?\nTroll health: -3\nThe troll falls after 4 hits.\nTotal damage: 63\nBest hit: 22",
                MustContain = ["+=", "while ("],
                MustNotContain = ["63"],
                Hint = "Before the loop: the troll's health, a counter, a total and a best. Inside: read the hit, then update all four.",
                Solution = """
                    int trollHealth = 60;
                    int hits = 0;
                    int totalDamage = 0;
                    int bestHit = 0;
                    Console.WriteLine($"The troll has {trollHealth} health.");
                    while (trollHealth > 0)
                    {
                        Console.WriteLine("Your hit?");
                        int damage = int.Parse(Console.ReadLine() ?? "");
                        trollHealth -= damage;
                        hits++;
                        totalDamage += damage;
                        if (damage > bestHit)
                        {
                            bestHit = damage;
                        }
                        Console.WriteLine($"Troll health: {trollHealth}");
                    }
                    Console.WriteLine($"The troll falls after {hits} hits.");
                    Console.WriteLine($"Total damage: {totalDamage}");
                    Console.WriteLine($"Best hit: {bestHit}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.5.d1",
                Prompt = """
                    You save 20 gold a day, and this program should show your savings growing. Instead it says 20 every day. Fix it so it prints:

                    ```text
                    Day 1: 20 gold saved
                    Day 2: 40 gold saved
                    Day 3: 60 gold saved
                    ```
                    """,
                BrokenCode = """
                    for (int day = 1; day <= 3; day++)
                    {
                        int total = 0;
                        total += 20;
                        Console.WriteLine($"Day {day}: {total} gold saved");
                    }
                    """,
                ExpectedOutput = "Day 1: 20 gold saved\nDay 2: 40 gold saved\nDay 3: 60 gold saved",
                Hint = "Where is total declared? A variable declared inside the block is made fresh on every iteration.",
                Solution = """
                    int total = 0;
                    for (int day = 1; day <= 3; day++)
                    {
                        total += 20;
                        Console.WriteLine($"Day {day}: {total} gold saved");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.5.d2",
                Prompt = """
                    Three chests hold 10, 20 and 30 coins. This program should add them up, but it prints `Total: 30 coins`. Fix it so it prints:

                    ```text
                    Total: 60 coins
                    ```
                    """,
                BrokenCode = """
                    int total = 0;
                    for (int chest = 1; chest <= 3; chest++)
                    {
                        int coins = chest * 10;
                        total = coins;
                    }
                    Console.WriteLine($"Total: {total} coins");
                    """,
                ExpectedOutput = "Total: 60 coins",
                Hint = "One character is missing. = replaces the total; which operator adds to it?",
                Solution = """
                    int total = 0;
                    for (int chest = 1; chest <= 3; chest++)
                    {
                        int coins = chest * 10;
                        total += coins;
                    }
                    Console.WriteLine($"Total: {total} coins");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a running total?",
                null,
                ["A variable that a loop adds to each time round, so it ends up holding the total", "A loop that counts how many times it has run", "The last value a loop worked out", "A number that can never go down"],
                0,
                "A running total starts before the loop, grows inside it, and holds the sum after it."),
            new QuizQuestion(
                "Why does a running total usually start at 0?",
                null,
                ["Nothing has been added yet, and adding to 0 leaves the first value unchanged", "Every variable must start at 0", "So the loop runs at least once", "Because 0 is the smallest int"],
                0,
                "Before the first iteration, the total of nothing is 0. Adding the first value to 0 gives exactly that value."),
            new QuizQuestion(
                "What does if (hit > best) { best = hit; } do inside a loop?",
                null,
                ["Replaces the best so far whenever this hit beats it", "Adds every hit to best", "Keeps only the first hit", "Keeps the smallest hit"],
                0,
                "best only changes when a bigger hit comes along, so after the loop it holds the biggest."),
            new QuizQuestion(
                "What does this print?",
                """
                int total = 0;
                for (int i = 1; i <= 3; i++)
                {
                    total += 10;
                }
                Console.WriteLine(total);
                """,
                ["30", "10", "0", "13"],
                0,
                "The loop makes three iterations and each adds 10 to the total."),
            new QuizQuestion(
                "Where must a running total be declared?",
                null,
                ["Before the loop, so it keeps its value between iterations and exists after the loop", "Inside the loop's block", "In the for loop's top line", "Anywhere: it makes no difference"],
                0,
                "Declared inside the block, it would start again on every iteration and disappear after the loop."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.5.c1", "What is a running total?", "A variable a loop adds to each time round, so it ends up holding the total."),
            new RecapCard("1.5.5.c2", "How do you keep the biggest value a loop sees?", "Start a variable before the loop, and inside it write: if (value > best) { best = value; }"),
            new RecapCard("1.5.5.c3", "Why not declare a running total inside the loop's block?", "It would start again on every iteration, and it wouldn't exist after the loop."),
            new RecapCard("1.5.5.c4", "What's the difference between total = x; and total += x;?", "= replaces the total with x; += adds x to it."),
        ],
    };

    private static LessonContent BreakAndContinue() => new()
    {
        LessonId = "1.5.6",
        Concept = """
            Sometimes you know partway through an iteration that you're done. **break** is a statement that leaves a loop straight away. **continue** is a statement that skips the rest of this trip round the loop and goes on to the next one.

            Why you'd want them: searching rooms for a key, you stop as soon as you find it. That's break. Walking past rooms you can't get into, you skip them and carry on. That's continue.

            Think of looking for a name in a book. When you find it, you close the book: break. When you reach a page that's been torn out, you turn to the next one: continue.

            You've met `break` before, in a switch statement (lesson 1.4.10), where it ends a case. In a loop, it ends the whole loop.

            **Stopping early:**

            ```
            for (int room = 1; room <= 5; room++)
            {
                Console.WriteLine($"You search room {room}.");
                if (room == 3)
                {
                    Console.WriteLine("You find the key!");
                    break;
                }
            }
            Console.WriteLine("You head for the exit.");
            ```

            ```text
            You search room 1.
            You search room 2.
            You search room 3.
            You find the key!
            You head for the exit.
            ```

            Rooms 4 and 5 are never searched. The break jumps straight to the first statement after the loop.

            **Skipping ahead:**

            ```
            for (int floor = 1; floor <= 4; floor++)
            {
                if (floor == 2)
                {
                    Console.WriteLine("Floor 2 is flooded. You skip it.");
                    continue;
                }
                Console.WriteLine($"You explore floor {floor}.");
            }
            ```

            ```text
            You explore floor 1.
            Floor 2 is flooded. You skip it.
            You explore floor 3.
            You explore floor 4.
            ```

            On floor 2, the continue skips the rest of the block, so `You explore floor 2.` is never printed. The loop carries on with floor 3.

            **The rules:**

            1. break and continue almost always sit inside an if statement. Without one, they'd happen on the very first iteration.
            2. break leaves the loop it's in. The program carries on after the loop.
            3. continue goes on to the next iteration. In a for loop, the step still runs first. In a while loop, it jumps straight to the condition, so a step further down the block is skipped. Put the step before any continue.
            4. A break inside a switch statement ends the switch's case, not the loop around it.
            5. Use break when the reason to stop turns up in the middle of the block. When it's simple to say at the top, put it in the condition instead: that's clearer.

            **Common mistakes:**

            - A break outside any loop or switch, or a continue outside any loop: **CS0139**, No enclosing loop out of which to break or continue.
            - A continue in a while loop that skips the step, so the counter never moves and the loop never ends.
            """,
        UnderTheHood = """
            Both statements are jumps, like the ones every loop is made of. break jumps to the first statement after the loop. continue jumps to the place where the next iteration begins: the step in a for loop, the condition in a while loop.

            That difference is why the same continue can be safe in a for loop and a trap in a while loop. This for loop prints 1 and 3:

            ```
            for (int i = 1; i <= 3; i++)
            {
                if (i == 2)
                {
                    continue;
                }
                Console.WriteLine(i);
            }
            ```

            Written as a while loop with `i++` at the bottom of the block, the continue on 2 would jump back to the condition with `i` still 2, again and again, and the loop would never end.

            A loop with a break has two ways to finish: its condition becoming false, or the break. When you read one, look for both. If the code after the loop needs to know which one happened, check a variable after the loop.
            """,
        Examples =
        [
            new WorkedExample(
                "Searching for the key",
                """
                for (int room = 1; room <= 5; room++)
                {
                    Console.WriteLine($"You search room {room}.");
                    if (room == 3)
                    {
                        Console.WriteLine("You find the key!");
                        break;
                    }
                }
                Console.WriteLine("You head for the exit.");
                """,
                """
                The loop is ready to search five rooms, but the key turns up in room 3. The if statement spots it, and the break leaves the loop, so the next line to run is `You head for the exit.`

                Without the break, the loop would carry on searching rooms 4 and 5 for a key you already have.

                **Try this:** hide the key in room 5, then in room 6. With room 6, the loop ends on its condition, and the key is never found.
                """),
            new WorkedExample(
                "Skipping the flooded floor",
                """
                for (int floor = 1; floor <= 4; floor++)
                {
                    if (floor == 2)
                    {
                        Console.WriteLine("Floor 2 is flooded. You skip it.");
                        continue;
                    }
                    Console.WriteLine($"You explore floor {floor}.");
                }
                """,
                """
                On floor 2, the if statement prints its message and the continue skips the rest of the block. Because this is a for loop, the step still runs, so the loop moves on to floor 3.

                The same program could use else instead of continue. continue shines when the block below it is long: it says "nothing more to do here" without wrapping the rest of the block in braces.

                **Try this:** flood floor 4 as well, using `||` in the condition.
                """),
            new WorkedExample(
                "Arrows at a target",
                """
                int targetHealth = 25;
                int arrowsUsed = 0;
                for (int arrow = 1; arrow <= 8; arrow++)
                {
                    arrowsUsed++;
                    if (arrow == 2 || arrow == 5)
                    {
                        Console.WriteLine($"Arrow {arrow} misses.");
                        continue;
                    }
                    targetHealth -= 8;
                    Console.WriteLine($"Arrow {arrow} hits. Target: {targetHealth}");
                    if (targetHealth <= 0)
                    {
                        break;
                    }
                }
                Console.WriteLine($"The target falls. You used {arrowsUsed} arrows.");
                """,
                """
                Arrows 2 and 5 miss: continue skips the damage for them. Every arrow that hits takes 8 away, and when the target reaches 0 or below, break stops the shooting. That happens with arrow 6, so arrows 7 and 8 stay in the quiver.

                The counter `arrow` belongs to the loop, so a separate variable, `arrowsUsed`, keeps the count for after the loop. It goes up before the continue, so misses count too.

                **Try this:** make the target tougher, with 40 health. Does it still fall?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                for (int i = 1; i <= 5; i++)
                {
                    if (i == 4)
                    {
                        break;
                    }
                    Console.Write(i);
                }
                """,
                "What does this print?",
                ["123", "1234", "12345", "1235"],
                0,
                "When i is 4, break leaves the loop before the Write, so 4 and 5 are never printed."),
            new PredictQuestion(
                """
                for (int i = 1; i <= 5; i++)
                {
                    if (i == 4)
                    {
                        continue;
                    }
                    Console.Write(i);
                }
                """,
                "What does this print?",
                ["1235", "123", "12345", "1234"],
                0,
                "When i is 4, continue skips the Write, and the loop goes on to 5."),
            new PredictQuestion(
                """
                for (int i = 1; i <= 3; i++)
                {
                    switch (i)
                    {
                        case 2:
                            Console.WriteLine("two");
                            break;
                        default:
                            Console.WriteLine("other");
                            break;
                    }
                }
                """,
                "What does this print?",
                ["other, two and other, each on its own line", "other and two, then the loop stops", "other only", "two only"],
                0,
                "A break inside a switch ends the switch's case, not the loop. The loop carries on for all three values."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Stop when you find it",
                Prompt = """
                    This program finds the key in room 4, but keeps searching anyway. Add a break so it stops as soon as the key is found:

                    ```text
                    You search room 1.
                    You search room 2.
                    You search room 3.
                    You search room 4.
                    You find the key!
                    You head for the exit.
                    ```
                    """,
                StarterCode = """
                    for (int room = 1; room <= 6; room++)
                    {
                        Console.WriteLine($"You search room {room}.");
                        if (room == 4)
                        {
                            Console.WriteLine("You find the key!");
                        }
                    }
                    Console.WriteLine("You head for the exit.");
                    """,
                ExpectedOutput = "You search room 1.\nYou search room 2.\nYou search room 3.\nYou search room 4.\nYou find the key!\nYou head for the exit.",
                MustContain = ["break;"],
                Hint = "The break goes inside the if statement's block, after the message.",
                Solution = """
                    for (int room = 1; room <= 6; room++)
                    {
                        Console.WriteLine($"You search room {room}.");
                        if (room == 4)
                        {
                            Console.WriteLine("You find the key!");
                            break;
                        }
                    }
                    Console.WriteLine("You head for the exit.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The ruined tower",
                Prompt = """
                    Write a program that walks the wall from tower 1 to tower 5, checking each one. Tower 3 is a ruin: print its message and use continue to skip it.

                    ```text
                    You check tower 1.
                    You check tower 2.
                    Tower 3 is a ruin. You walk past.
                    You check tower 4.
                    You check tower 5.
                    ```
                    """,
                ExpectedOutput = "You check tower 1.\nYou check tower 2.\nTower 3 is a ruin. You walk past.\nYou check tower 4.\nYou check tower 5.",
                MustContain = ["continue;"],
                MustNotContain = ["check tower 1"],
                Hint = "Inside a for loop: an if statement for tower 3 that prints and continues, then the usual line for every other tower.",
                Solution = """
                    for (int tower = 1; tower <= 5; tower++)
                    {
                        if (tower == 3)
                        {
                            Console.WriteLine("Tower 3 is a ruin. You walk past.");
                            continue;
                        }
                        Console.WriteLine($"You check tower {tower}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e3",
                Tier = ExerciseTier.Core,
                Title = "The sentry's list",
                Prompt = """
                    A sentry lets up to 5 guests through the gate. Write a for loop that asks for each guest's name and welcomes them, but stops early with break when the name is `done`.

                    The check types `Ayla`, `Bram`, then `done`, so the output should be:

                    ```text
                    Name?
                    Welcome, Ayla.
                    Name?
                    Welcome, Bram.
                    Name?
                    The sentry closes the gate.
                    ```
                    """,
                Input = ["Ayla", "Bram", "done"],
                ExpectedOutput = "Name?\nWelcome, Ayla.\nName?\nWelcome, Bram.\nName?\nThe sentry closes the gate.",
                MustContain = ["break;", "for ("],
                Hint = "Read the name inside the loop. Check for done before the welcome, so done is never welcomed.",
                Solution = """
                    for (int guest = 1; guest <= 5; guest++)
                    {
                        Console.WriteLine("Name?");
                        string name = Console.ReadLine() ?? "";
                        if (name == "done")
                        {
                            break;
                        }
                        Console.WriteLine($"Welcome, {name}.");
                    }
                    Console.WriteLine("The sentry closes the gate.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Skip the nonsense",
                Prompt = """
                    Write a program that reads 4 lines and adds up the ones that are whole numbers. When a line isn't a number, print a message and use continue to skip it.

                    The check types `5`, `lots`, `12`, then `3`, so the output should be:

                    ```text
                    Counting the takings...
                    Not a number: skipped.
                    Total: 20 gold
                    ```
                    """,
                Input = ["5", "lots", "12", "3"],
                ExpectedOutput = "Counting the takings...\nNot a number: skipped.\nTotal: 20 gold",
                MustContain = ["continue;", "TryParse"],
                MustNotContain = ["20"],
                Hint = "if (!int.TryParse(text, out int gold)) { ...; continue; } and after that if statement, gold is a number you can add to the total.",
                Solution = """
                    int total = 0;
                    Console.WriteLine("Counting the takings...");
                    for (int line = 1; line <= 4; line++)
                    {
                        string text = Console.ReadLine() ?? "";
                        if (!int.TryParse(text, out int gold))
                        {
                            Console.WriteLine("Not a number: skipped.");
                            continue;
                        }
                        total += gold;
                    }
                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the first big level",
                Prompt = """
                    Without looking back, write a for loop over levels 1 to 60 that stops at the first level where a hero has more than 200 health. A hero's health at each level is 100 + level × 14. It prints:

                    ```text
                    Level 8 is the first with over 200 health: 212.
                    ```
                    """,
                ExpectedOutput = "Level 8 is the first with over 200 health: 212.",
                MustContain = ["break;", "for ("],
                MustNotContain = ["212", "Level 8"],
                Hint = "Work out the health inside the loop. When it's over 200, print the line and break, so no later level is printed.",
                Solution = """
                    for (int level = 1; level <= 60; level++)
                    {
                        int health = 100 + level * 14;
                        if (health > 200)
                        {
                            Console.WriteLine($"Level {level} is the first with over 200 health: {health}.");
                            break;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Cursed coins",
                Prompt = """
                    This program takes the coins from six piles, but pile 4 is cursed. Change it so pile 4 prints a warning and is skipped with continue, and the rest are added up:

                    ```text
                    Pile 4 is cursed. You leave it.
                    You take 85 coins.
                    ```
                    """,
                StarterCode = """
                    int total = 0;
                    for (int pile = 1; pile <= 6; pile++)
                    {
                        int coins = pile * 5;
                        total += coins;
                    }
                    Console.WriteLine($"You take {total} coins.");
                    """,
                ExpectedOutput = "Pile 4 is cursed. You leave it.\nYou take 85 coins.",
                MustContain = ["continue;"],
                MustNotContain = ["85"],
                Hint = "The check for pile 4 goes at the top of the block, before the coins are added.",
                Solution = """
                    int total = 0;
                    for (int pile = 1; pile <= 6; pile++)
                    {
                        if (pile == 4)
                        {
                            Console.WriteLine("Pile 4 is cursed. You leave it.");
                            continue;
                        }
                        int coins = pile * 5;
                        total += coins;
                    }
                    Console.WriteLine($"You take {total} coins.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Until your legs give out",
                Prompt = """
                    You start with 20 stamina and climb a tower of 10 floors. Climbing floor 1 costs 2 stamina, floor 2 costs 4, and so on: twice the floor's number. Write a for loop that stops with break at the first floor that costs more stamina than you have left:

                    ```text
                    You climb floor 1. Stamina: 18
                    You climb floor 2. Stamina: 14
                    You climb floor 3. Stamina: 8
                    You climb floor 4. Stamina: 0
                    Floor 5 is too much. You rest.
                    ```
                    """,
                ExpectedOutput = "You climb floor 1. Stamina: 18\nYou climb floor 2. Stamina: 14\nYou climb floor 3. Stamina: 8\nYou climb floor 4. Stamina: 0\nFloor 5 is too much. You rest.",
                MustContain = ["break;", "for ("],
                MustNotContain = ["Floor 5"],
                Hint = "Work out the cost first. If it's more than your stamina, print the resting line and break; otherwise take it away and print the climbing line.",
                Solution = """
                    int stamina = 20;
                    for (int floor = 1; floor <= 10; floor++)
                    {
                        int cost = floor * 2;
                        if (cost > stamina)
                        {
                            Console.WriteLine($"Floor {floor} is too much. You rest.");
                            break;
                        }
                        stamina -= cost;
                        Console.WriteLine($"You climb floor {floor}. Stamina: {stamina}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The command loop",
                Prompt = """
                    Write a program for a training yard that reads up to 10 commands, one per iteration of a for loop:

                    - an empty line is ignored: continue straight to the next command;
                    - `quit` leaves the loop with break;
                    - `look` prints `A straw dummy stands in the middle of the yard.`;
                    - anything else prints `You can't do that here.`

                    After the loop, print `You leave the yard.`

                    The check types `look`, an empty line, `dance`, `look`, `quit`, then `look`, so the output should be:

                    ```text
                    The yard. Type look or quit.
                    A straw dummy stands in the middle of the yard.
                    You can't do that here.
                    A straw dummy stands in the middle of the yard.
                    You leave the yard.
                    ```
                    """,
                Input = ["look", "", "dance", "look", "quit", "look"],
                ExpectedOutput = "The yard. Type look or quit.\nA straw dummy stands in the middle of the yard.\nYou can't do that here.\nA straw dummy stands in the middle of the yard.\nYou leave the yard.",
                MustContain = ["break;", "continue;"],
                Hint = "Use if statements, not a switch, for quit: a break inside a switch would only end the case. Check for the empty line first, then quit, then the rest.",
                Solution = """
                    Console.WriteLine("The yard. Type look or quit.");
                    for (int turn = 1; turn <= 10; turn++)
                    {
                        string command = Console.ReadLine() ?? "";
                        if (command == "")
                        {
                            continue;
                        }
                        if (command == "quit")
                        {
                            break;
                        }
                        if (command == "look")
                        {
                            Console.WriteLine("A straw dummy stands in the middle of the yard.");
                        }
                        else
                        {
                            Console.WriteLine("You can't do that here.");
                        }
                    }
                    Console.WriteLine("You leave the yard.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.6.d1",
                Prompt = """
                    Training should stop when the bell rings on turn 2, but it carries on to turn 4. Fix it so it prints:

                    ```text
                    Turn 1
                    Turn 2
                    The bell rings. Training is over.
                    ```
                    """,
                BrokenCode = """
                    for (int turn = 1; turn <= 4; turn++)
                    {
                        Console.WriteLine($"Turn {turn}");
                        switch (turn)
                        {
                            case 2:
                                Console.WriteLine("The bell rings. Training is over.");
                                break;
                        }
                    }
                    """,
                ExpectedOutput = "Turn 1\nTurn 2\nThe bell rings. Training is over.",
                Hint = "Which statement does this break end: the switch's case, or the loop? An if statement in place of the switch lets break leave the loop.",
                Solution = """
                    for (int turn = 1; turn <= 4; turn++)
                    {
                        Console.WriteLine($"Turn {turn}");
                        if (turn == 2)
                        {
                            Console.WriteLine("The bell rings. Training is over.");
                            break;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.6.d2",
                Prompt = """
                    This program should say the chest is empty and stop there, but it doesn't run. Sharpen reports `CS0139: No enclosing loop out of which to break or continue`. Fix it so it prints:

                    ```text
                    You open the chest.
                    It's empty.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("You open the chest.");
                    int coins = 0;
                    if (coins == 0)
                    {
                        Console.WriteLine("It's empty.");
                        break;
                    }
                    Console.WriteLine($"You take {coins} coins.");
                    """,
                ExpectedOutput = "You open the chest.\nIt's empty.",
                Hint = "break only works inside a loop or a switch. To choose between two messages, use else.",
                Solution = """
                    Console.WriteLine("You open the chest.");
                    int coins = 0;
                    if (coins == 0)
                    {
                        Console.WriteLine("It's empty.");
                    }
                    else
                    {
                        Console.WriteLine($"You take {coins} coins.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does break do inside a loop?",
                null,
                ["Leaves the loop straight away; the program carries on after it", "Skips to the next iteration", "Stops the whole program", "Pauses the loop until the player presses a key"],
                0,
                "break ends the loop it's in. The next statement to run is the first one after the loop."),
            new QuizQuestion(
                "What does continue do?",
                null,
                ["Skips the rest of this iteration and goes on to the next", "Leaves the loop", "Starts the loop again from its first iteration", "Nothing: it carries on to the next line like any statement"],
                0,
                "continue abandons this trip round the loop. The loop itself carries on with its next iteration."),
            new QuizQuestion(
                "This loop has a switch inside it. What does the break do?",
                """
                for (int i = 1; i <= 3; i++)
                {
                    switch (i)
                    {
                        case 2:
                            Console.WriteLine("two");
                            break;
                    }
                }
                """,
                ["It ends case 2, and the loop carries on with i as 3", "It leaves the loop", "It skips to the next iteration", "It's an error: break can't be used in a loop"],
                0,
                "Inside a switch, break belongs to the switch: it ends the case. The loop around it isn't affected."),
            new QuizQuestion(
                "In a while loop, why should the step come before any continue?",
                null,
                ["continue jumps straight to the condition, so a step below it would be skipped and the loop might never end", "continue only works on the first line of a block", "The compiler reports an error otherwise", "So the loop runs faster"],
                0,
                "In a for loop the step always runs, but a while loop's step is just a statement in the block, and continue skips everything after it."),
            new QuizQuestion(
                "What does error CS0139 mean?",
                null,
                ["There's a break or continue that isn't inside a loop it could leave", "A loop has no condition", "A variable is used before it has a value", "A semicolon is missing"],
                0,
                "CS0139 is No enclosing loop out of which to break or continue: the statement has nowhere to jump to."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.6.c1", "What does break do in a loop?", "It leaves the loop straight away. The program carries on after the loop."),
            new RecapCard("1.5.6.c2", "What does continue do?", "It skips the rest of this iteration and goes on to the next one."),
            new RecapCard("1.5.6.c3", "Where does continue jump in a for loop, and in a while loop?", "In a for loop, to the step and then the check. In a while loop, straight to the condition."),
            new RecapCard("1.5.6.c4", "Does a break inside a switch leave the loop around it?", "No. It only ends the switch's case."),
        ],
    };

    private static LessonContent DoWhileLoops() => new()
    {
        LessonId = "1.5.7",
        Concept = """
            A **do-while loop** is a loop that runs its block first and checks its condition after, so the block always runs at least once.

            Why you'd want it: some things always happen once before you can decide whether to repeat them. You fight a training bout, then decide whether to go again. You show a menu, then read the choice. Asking for input is the same: you have to ask at least once.

            It's like tasting soup as you cook: you taste first, then decide whether it needs more salt, and another taste.

            **A do-while loop:**

            ```
            int round = 1;
            do
            {
                Console.WriteLine($"Round {round}");
                round++;
            }
            while (round <= 3);
            ```

            ```text
            Round 1
            Round 2
            Round 3
            ```

            **Piece by piece:**

            - `do` starts the loop. The block comes straight after it.
            - `while (round <= 3);` comes after the closing brace. It's the check, and it ends with a semicolon: this is the only loop that does.

            **The difference shows when the condition starts false.** A while loop checks first, so its block might never run. A do-while loop runs its block, then checks. Start `round` at 10, and the loop above still prints `Round 10`, once.

            **Asking with a do-while.** In lesson 1.5.4 you read input in two places: once before the loop and once inside it. A do-while loop needs only one:

            ```
            string answer;
            do
            {
                Console.WriteLine("Rest at the inn? (yes or no)");
                answer = Console.ReadLine() ?? "";
            }
            while (answer != "yes" && answer != "no");
            ```

            The question is asked, then the answer is checked, and the question comes round again while the answer is wrong. `answer` is declared before `do`, with no value yet, because the condition sits outside the block, where a variable declared inside the block wouldn't exist. The block always gives it a value before the check, so that's allowed.

            **The rules:**

            1. The block runs first, then the condition is checked. It always runs at least once.
            2. The semicolon after the condition is needed.
            3. Anything the condition uses must be declared before `do`.
            4. Choose a while loop when the block might need to run zero times, a do-while loop when it must run at least once, and a for loop when you're counting.

            **Common mistakes:**

            - Leaving out the semicolon after `while (...)`: **CS1002**, ; expected.
            - Declaring the answer inside the block: **CS0103**, The name 'answer' does not exist in the current context.
            - Using a do-while loop where zero times should be possible, such as drinking potions from a bag that might be empty.
            """,
        UnderTheHood = """
            A do-while loop is made of the same pieces as a while loop, in a different order: the block, then the check, then a jump back to the top of the block if the check is true. There's no check before the first iteration at all, and that's the whole point.

            Because the block always runs before the check, the compiler knows that a variable given a value inside the block has one by the time the condition reads it. That's why `string answer;` with no starting value is fine here. Before a while loop that only sets it inside the block, the condition would read `answer` before it had a value: error CS0165.

            do-while loops are less common than while and for loops in real code, because most loops might need to run zero times. When "at least once" is really true, as with a question or a menu, a do-while loop says so clearly.
            """,
        Examples =
        [
            new WorkedExample(
                "Three rounds",
                """
                int round = 1;
                do
                {
                    Console.WriteLine($"Round {round}");
                    round++;
                }
                while (round <= 3);
                """,
                """
                The block runs first, printing `Round 1` and stepping the counter. Then the check, `round <= 3`, decides whether to go round again. After `Round 3` the counter is 4, the check fails, and the loop ends.

                The counter works just as it did in a while loop. Only the place of the check has moved.

                **Try this:** start `round` at 10. A while loop would print nothing; this prints `Round 10`.
                """),
            new WorkedExample(
                "Once, even when it shouldn't",
                """
                int arrows = 0;
                do
                {
                    Console.WriteLine("You fire an arrow.");
                    arrows--;
                }
                while (arrows > 0);
                Console.WriteLine($"Arrows left: {arrows}");
                """,
                """
                This prints `You fire an arrow.` and then `Arrows left: -1`: an arrow fired from an empty quiver.

                The block ran before anything checked whether there were arrows. That's the danger of a do-while loop: it's only right when running once is always right. Here, a while loop is the right choice.

                **Try this:** change it to a while loop, and check that it fires nothing.
                """),
            new WorkedExample(
                "Fight again?",
                """
                int bouts = 0;
                string again;
                do
                {
                    bouts++;
                    Console.WriteLine($"Training bout {bouts}: you win!");
                    Console.WriteLine("Fight again? (yes or no)");
                    again = Console.ReadLine() ?? "";
                }
                while (again == "yes");
                Console.WriteLine($"Bouts fought: {bouts}");
                """,
                """
                A bout always happens at least once, and only then does it make sense to ask about another. The loop goes round again only while the answer is `yes`.

                When you tap Run here, nobody can type, so the answer is empty: one bout, and the loop ends. In a program of your own, type it out and answer `yes` a few times.

                **Try this:** accept `YES` and `Yes` as well, with ToLower.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int n = 5;
                do
                {
                    Console.WriteLine(n);
                    n++;
                }
                while (n < 3);
                """,
                "What does this print?",
                ["5", "Nothing at all", "5 and 6", "It never stops printing"],
                0,
                "The block runs before the first check, so 5 is printed. Then 6 < 3 is false, and the loop ends."),
            new PredictQuestion(
                """
                int n = 5;
                while (n < 3)
                {
                    Console.WriteLine(n);
                    n++;
                }
                """,
                "And what does this print?",
                ["Nothing at all", "5", "5 and 6", "3 and 4"],
                0,
                "A while loop checks first. 5 < 3 is false, so the block never runs."),
            new PredictQuestion(
                """
                int power = 1;
                do
                {
                    power *= 2;
                }
                while (power < 20);
                Console.WriteLine(power);
                """,
                "What does this print?",
                ["32", "16", "20", "2"],
                0,
                "power doubles: 2, 4, 8, 16, 32. After 16 the check 16 < 20 is still true, so it doubles once more. 32 < 20 is false, and 32 is printed."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.7.e1",
                Tier = ExerciseTier.Core,
                Title = "From while to do-while",
                Prompt = """
                    Rewrite this while loop as a do-while loop. It should print exactly the same:

                    ```text
                    Lap 1 of the yard.
                    Lap 2 of the yard.
                    Lap 3 of the yard.
                    ```
                    """,
                StarterCode = """
                    int lap = 1;
                    while (lap <= 3)
                    {
                        Console.WriteLine($"Lap {lap} of the yard.");
                        lap++;
                    }
                    """,
                ExpectedOutput = "Lap 1 of the yard.\nLap 2 of the yard.\nLap 3 of the yard.",
                MustContain = ["do"],
                Hint = "Put do where the while line was, and move the while line, with a semicolon, after the closing brace.",
                Solution = """
                    int lap = 1;
                    do
                    {
                        Console.WriteLine($"Lap {lap} of the yard.");
                        lap++;
                    }
                    while (lap <= 3);
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Fight again",
                Prompt = """
                    Write a program with a do-while loop that fights a bout, asks whether to fight again, and keeps going while the answer is `yes`. Then it says how many bouts were fought.

                    The check types `yes`, `yes`, then `no`, so the output should be:

                    ```text
                    Bout 1: you win!
                    Fight again? (yes or no)
                    Bout 2: you win!
                    Fight again? (yes or no)
                    Bout 3: you win!
                    Fight again? (yes or no)
                    Bouts fought: 3
                    ```
                    """,
                Input = ["yes", "yes", "no"],
                ExpectedOutput = "Bout 1: you win!\nFight again? (yes or no)\nBout 2: you win!\nFight again? (yes or no)\nBout 3: you win!\nFight again? (yes or no)\nBouts fought: 3",
                MustContain = ["do"],
                MustNotContain = ["Bout 3"],
                Hint = "Declare a counter and the answer before do. The block counts the bout, prints, asks and reads. The condition is answer == \"yes\".",
                Solution = """
                    int bouts = 0;
                    string again;
                    do
                    {
                        bouts++;
                        Console.WriteLine($"Bout {bouts}: you win!");
                        Console.WriteLine("Fight again? (yes or no)");
                        again = Console.ReadLine() ?? "";
                    }
                    while (again == "yes");
                    Console.WriteLine($"Bouts fought: {bouts}");
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Left or right",
                Prompt = """
                    Write a program with a do-while loop that asks which path to take, and asks again while the answer isn't `left` or `right`.

                    The check types `up`, `down`, then `left`, so the output should be:

                    ```text
                    Choose a path: left or right
                    Choose a path: left or right
                    Choose a path: left or right
                    You take the left path.
                    ```
                    """,
                Input = ["up", "down", "left"],
                ExpectedOutput = "Choose a path: left or right\nChoose a path: left or right\nChoose a path: left or right\nYou take the left path.",
                MustContain = ["do"],
                Hint = "string path; before do. Inside the block: ask, then read. After the block: while (path != \"left\" && path != \"right\");",
                Solution = """
                    string path;
                    do
                    {
                        Console.WriteLine("Choose a path: left or right");
                        path = Console.ReadLine() ?? "";
                    }
                    while (path != "left" && path != "right");
                    Console.WriteLine($"You take the {path} path.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Light the torches",
                Prompt = """
                    Write a program with a do-while loop that asks how many torches to light, and asks again while the answer isn't a whole number from 1 to 5.

                    The check types `0`, `x`, then `4`, so the output should be:

                    ```text
                    How many torches will you light? (1 to 5)
                    How many torches will you light? (1 to 5)
                    How many torches will you light? (1 to 5)
                    You light 4 torches.
                    ```
                    """,
                Input = ["0", "x", "4"],
                ExpectedOutput = "How many torches will you light? (1 to 5)\nHow many torches will you light? (1 to 5)\nHow many torches will you light? (1 to 5)\nYou light 4 torches.",
                MustContain = ["do", "TryParse"],
                Hint = "Declare string text; and int torches; before do. The block asks and reads into text. The condition is the one from lesson 1.5.4.",
                Solution = """
                    string text;
                    int torches;
                    do
                    {
                        Console.WriteLine("How many torches will you light? (1 to 5)");
                        text = Console.ReadLine() ?? "";
                    }
                    while (!int.TryParse(text, out torches) || torches < 1 || torches > 5);
                    Console.WriteLine($"You light {torches} torches.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a growing spell",
                Prompt = """
                    Without looking back, write a do-while loop for a spell whose power starts at 3 and doubles each time round, printing the new power, for as long as the power is 50 or less:

                    ```text
                    Power: 6
                    Power: 12
                    Power: 24
                    Power: 48
                    Power: 96
                    The spell is ready.
                    ```
                    """,
                ExpectedOutput = "Power: 6\nPower: 12\nPower: 24\nPower: 48\nPower: 96\nThe spell is ready.",
                MustContain = ["do"],
                MustNotContain = ["96"],
                Hint = "Inside the block: power *= 2, then print. The check after the block is power <= 50.",
                Solution = """
                    int power = 3;
                    do
                    {
                        power *= 2;
                        Console.WriteLine($"Power: {power}");
                    }
                    while (power <= 50);
                    Console.WriteLine("The spell is ready.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The camp menu",
                Prompt = """
                    Write a menu with a do-while loop. Each time round, it shows the menu, reads a choice and answers it with a switch statement (lesson 1.4.10). It keeps going until the choice is `3`:

                    - `1` prints `You rest by the fire.`
                    - `2` prints `You practise your swing.`
                    - `3` prints `You leave the camp.`
                    - anything else prints `Choose 1, 2 or 3.`

                    The check types `1`, `2`, `4`, then `3`, so the output should be:

                    ```text
                    1 Rest, 2 Train, 3 Leave
                    You rest by the fire.
                    1 Rest, 2 Train, 3 Leave
                    You practise your swing.
                    1 Rest, 2 Train, 3 Leave
                    Choose 1, 2 or 3.
                    1 Rest, 2 Train, 3 Leave
                    You leave the camp.
                    ```
                    """,
                Input = ["1", "2", "4", "3"],
                ExpectedOutput = "1 Rest, 2 Train, 3 Leave\nYou rest by the fire.\n1 Rest, 2 Train, 3 Leave\nYou practise your swing.\n1 Rest, 2 Train, 3 Leave\nChoose 1, 2 or 3.\n1 Rest, 2 Train, 3 Leave\nYou leave the camp.",
                MustContain = ["do", "switch ("],
                Hint = "string choice; before do. The switch's cases match the text \"1\", \"2\" and \"3\", with default for anything else. The condition after the block is choice != \"3\".",
                Solution = """
                    string choice;
                    do
                    {
                        Console.WriteLine("1 Rest, 2 Train, 3 Leave");
                        choice = Console.ReadLine() ?? "";
                        switch (choice)
                        {
                            case "1":
                                Console.WriteLine("You rest by the fire.");
                                break;
                            case "2":
                                Console.WriteLine("You practise your swing.");
                                break;
                            case "3":
                                Console.WriteLine("You leave the camp.");
                                break;
                            default:
                                Console.WriteLine("Choose 1, 2 or 3.");
                                break;
                        }
                    }
                    while (choice != "3");
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Check first",
                Prompt = """
                    This program should drink every potion in the bag. The bag is empty, so it shouldn't drink any, but it drinks one. Change it to a loop that checks first, so it prints only:

                    ```text
                    Your bag is empty.
                    ```
                    """,
                StarterCode = """
                    int potions = 0;
                    do
                    {
                        Console.WriteLine("You drink a potion.");
                        potions--;
                    }
                    while (potions > 0);
                    Console.WriteLine("Your bag is empty.");
                    """,
                ExpectedOutput = "Your bag is empty.",
                MustContain = ["while ("],
                Hint = "A do-while always runs once. Which loop checks its condition before the first iteration?",
                Solution = """
                    int potions = 0;
                    while (potions > 0)
                    {
                        Console.WriteLine("You drink a potion.");
                        potions--;
                    }
                    Console.WriteLine("Your bag is empty.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Haggling",
                Prompt = """
                    A merchant wants 40 gold for a cloak. Write a do-while loop that asks for your offer. If it's at least the price, you have a deal. If not, the merchant says it's too low and drops the price by 4. Keep going until there's a deal. Every offer typed is a whole number.

                    The check types `20`, `30`, then `33`, so the output should be:

                    ```text
                    The merchant wants 40 gold. Your offer?
                    Too low!
                    The merchant wants 36 gold. Your offer?
                    Too low!
                    The merchant wants 32 gold. Your offer?
                    Deal! The cloak is yours for 33 gold.
                    ```
                    """,
                Input = ["20", "30", "33"],
                ExpectedOutput = "The merchant wants 40 gold. Your offer?\nToo low!\nThe merchant wants 36 gold. Your offer?\nToo low!\nThe merchant wants 32 gold. Your offer?\nDeal! The cloak is yours for 33 gold.",
                MustContain = ["do"],
                MustNotContain = ["36"],
                Hint = "Keep a bool, deal, that starts false. Inside the block: ask, read the offer, then an if statement that either sets deal to true or drops the price. Loop while (!deal).",
                Solution = """
                    int price = 40;
                    bool deal = false;
                    do
                    {
                        Console.WriteLine($"The merchant wants {price} gold. Your offer?");
                        int offer = int.Parse(Console.ReadLine() ?? "");
                        if (offer >= price)
                        {
                            Console.WriteLine($"Deal! The cloak is yours for {offer} gold.");
                            deal = true;
                        }
                        else
                        {
                            Console.WriteLine("Too low!");
                            price -= 4;
                        }
                    }
                    while (!deal);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.7.d1",
                Prompt = """
                    The smith should strike the blade three times, but the program doesn't run. Sharpen reports `CS1002: ; expected`. Fix it so it prints:

                    ```text
                    The smith strikes the blade: 1
                    The smith strikes the blade: 2
                    The smith strikes the blade: 3
                    The blade is ready.
                    ```
                    """,
                BrokenCode = """
                    int strike = 1;
                    do
                    {
                        Console.WriteLine($"The smith strikes the blade: {strike}");
                        strike++;
                    }
                    while (strike <= 3)
                    Console.WriteLine("The blade is ready.");
                    """,
                ExpectedOutput = "The smith strikes the blade: 1\nThe smith strikes the blade: 2\nThe smith strikes the blade: 3\nThe blade is ready.",
                Hint = "A do-while loop is the one loop that ends with a semicolon. Look at its last line.",
                Solution = """
                    int strike = 1;
                    do
                    {
                        Console.WriteLine($"The smith strikes the blade: {strike}");
                        strike++;
                    }
                    while (strike <= 3);
                    Console.WriteLine("The blade is ready.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.7.d2",
                Prompt = """
                    This program should ask until the answer is yes or no, but it doesn't run. Sharpen reports `CS0103: The name 'answer' does not exist in the current context`.

                    The check types `later`, then `yes`. Fix it so it prints:

                    ```text
                    Rest at the inn? (yes or no)
                    Rest at the inn? (yes or no)
                    You answered yes.
                    ```
                    """,
                BrokenCode = """
                    do
                    {
                        Console.WriteLine("Rest at the inn? (yes or no)");
                        string answer = Console.ReadLine() ?? "";
                    }
                    while (answer != "yes" && answer != "no");
                    Console.WriteLine($"You answered {answer}.");
                    """,
                Input = ["later", "yes"],
                ExpectedOutput = "Rest at the inn? (yes or no)\nRest at the inn? (yes or no)\nYou answered yes.",
                Hint = "The condition is outside the block, so it can't see a variable declared inside it. Declare answer before do, and only give it its value inside.",
                Solution = """
                    string answer;
                    do
                    {
                        Console.WriteLine("Rest at the inn? (yes or no)");
                        answer = Console.ReadLine() ?? "";
                    }
                    while (answer != "yes" && answer != "no");
                    Console.WriteLine($"You answered {answer}.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the difference between a do-while loop and a while loop?",
                null,
                ["A do-while loop runs its block first and checks after; a while loop checks first", "A do-while loop has no condition", "A do-while loop always runs forever", "None: they're two names for the same loop"],
                0,
                "The only difference is where the check is. Checking after the block means the block always runs at least once."),
            new QuizQuestion(
                "What's the fewest times a do-while loop's block can run?",
                null,
                ["Once", "Zero times", "Twice", "It depends on the step"],
                0,
                "The block runs before the first check, so it always runs at least once."),
            new QuizQuestion(
                "Which loop ends with a semicolon after its condition?",
                null,
                ["The do-while loop", "The while loop", "The for loop", "All of them"],
                0,
                "A do-while loop ends with while (condition); and leaving the semicolon out is error CS1002. A while loop with a semicolon after its condition is a mistake."),
            new QuizQuestion(
                "What does this print?",
                """
                int n = 10;
                do
                {
                    Console.WriteLine(n);
                    n++;
                }
                while (n < 5);
                """,
                ["10", "Nothing", "5, 6, 7, 8 and 9", "10, 11, 12 and so on, forever"],
                0,
                "The block runs once, printing 10. Then 11 < 5 is false, and the loop ends."),
            new QuizQuestion(
                "Why is answer declared before do in an ask-again loop?",
                null,
                ["The condition is outside the block, so it can't see variables declared inside it", "do-while loops can't declare variables", "So it starts as yes", "Variables must be declared at the top of a program"],
                0,
                "A variable declared inside the block only exists inside it. The condition after the closing brace needs a variable declared before the loop (CS0103 otherwise)."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.7.c1", "What is a do-while loop?", "A loop that runs its block first and checks its condition after, so it always runs at least once."),
            new RecapCard("1.5.7.c2", "How does a do-while loop's last line end?", "With the condition and a semicolon: while (condition);"),
            new RecapCard("1.5.7.c3", "When do you choose a do-while loop?", "When the block must run at least once, such as asking a question or showing a menu."),
        ],
    };

    private static LessonContent LoopsInsideLoops() => new()
    {
        LessonId = "1.5.8",
        Concept = """
            A **nested loop** is a loop inside another loop. The inner loop runs all the way through on every iteration of the outer one.

            Why you'd want one: anything with rows and columns. A map is rows of squares. A training week is days, each with several drills. An ambush is waves of wolves, each wave with several wolves in it.

            Think of a clock: the minute hand goes all the way round for every single step of the hour hand.

            **Waves of wolves:**

            ```
            for (int wave = 1; wave <= 2; wave++)
            {
                Console.WriteLine($"Wave {wave}");
                for (int wolf = 1; wolf <= 3; wolf++)
                {
                    Console.WriteLine($"  Wolf {wolf} attacks!");
                }
            }
            ```

            ```text
            Wave 1
              Wolf 1 attacks!
              Wolf 2 attacks!
              Wolf 3 attacks!
            Wave 2
              Wolf 1 attacks!
              Wolf 2 attacks!
              Wolf 3 attacks!
            ```

            **Piece by piece:**

            - The outer loop counts waves. Its block runs twice.
            - The inner loop is just a statement inside the outer loop's block, so it runs every time that block runs.
            - The inner loop has its own counter, `wolf`, with a different name from the outer one.
            - Each time the inner loop is reached, its start runs again, so `wolf` begins again at 1 for every wave.

            The inner block runs 2 × 3 = 6 times in all: the outer count times the inner count.

            **Drawing with nested loops.** Write the characters of a row in the inner loop, with `Console.Write`, then end the row in the outer loop with `Console.WriteLine()`:

            ```
            for (int row = 1; row <= 3; row++)
            {
                for (int column = 1; column <= 5; column++)
                {
                    Console.Write("#");
                }
                Console.WriteLine();
            }
            ```

            ```text
            #####
            #####
            #####
            ```

            **The inner count can depend on the outer counter.** Change the inner check to `column <= row`, and row 1 gets one `#`, row 2 gets two, row 3 gets three: a staircase.

            **The rules:**

            1. Give each loop its own counter name.
            2. The inner loop finishes completely before the outer loop moves on.
            3. break and continue only affect the loop they're directly inside. A break in the inner loop leaves the inner loop, and the outer loop carries on.
            4. Work multiplies: 100 rows of 100 columns is 10,000 iterations of the inner block.

            **Common mistakes:**

            - Giving the inner counter the outer counter's name. The outer one still exists around the inner loop, so that's error **CS0136**.
            - Putting `Console.WriteLine()` inside the inner loop, so every character lands on a line of its own.
            """,
        UnderTheHood = """
            There's nothing special about a loop inside a loop. A loop is a statement, and a block can hold any statements, so it can hold another loop. The computer runs the inner loop the same way it runs any loop; it just meets it again on every iteration of the outer one.

            You can follow a nested loop with a table of both counters. For the waves:

            ```text
            wave   wolf   printed
            1      1      Wolf 1 attacks!
            1      2      Wolf 2 attacks!
            1      3      Wolf 3 attacks!
            2      1      Wolf 1 attacks!
            2      2      Wolf 2 attacks!
            2      3      Wolf 3 attacks!
            ```

            The inner counter changes fastest, like the last digit on a car's mileometer. When it has been all the way round, the outer counter moves on by one, and the inner one starts again.

            Grids come up everywhere in games: maps, bags with slots, boards. Unit 1.15 shows how to keep a whole grid of values under one name, and nested loops are how you'll walk through it.
            """,
        Examples =
        [
            new WorkedExample(
                "Waves of wolves",
                """
                for (int wave = 1; wave <= 2; wave++)
                {
                    Console.WriteLine($"Wave {wave}");
                    for (int wolf = 1; wolf <= 3; wolf++)
                    {
                        Console.WriteLine($"  Wolf {wolf} attacks!");
                    }
                }
                """,
                """
                The outer loop prints each wave's heading, then reaches the inner loop, which prints all three wolves. Only then does the outer loop move on to wave 2, where the inner loop starts again from wolf 1.

                The two spaces at the start of each wolf's line are inside the string, so they're printed. They make the wolves sit under their wave.

                **Try this:** make it 3 waves of 4 wolves. How many attacks is that?
                """),
            new WorkedExample(
                "A field of grass",
                """
                for (int row = 1; row <= 3; row++)
                {
                    for (int column = 1; column <= 5; column++)
                    {
                        Console.Write("#");
                    }
                    Console.WriteLine();
                }
                """,
                """
                The inner loop writes five `#` signs on one line. The `Console.WriteLine()` after it, still inside the outer loop, ends that line, so the next row starts underneath. Three rows of five make a rectangle.

                **Try this:** move the `Console.WriteLine();` inside the inner loop, and see every `#` land on its own line. Then move it back.
                """),
            new WorkedExample(
                "A staircase",
                """
                for (int step = 1; step <= 4; step++)
                {
                    for (int i = 1; i <= step; i++)
                    {
                        Console.Write("#");
                    }
                    Console.WriteLine();
                }
                """,
                """
                The inner loop's check uses the outer counter: `i <= step`. On step 1 it writes one `#`, on step 2 it writes two, and so on, so each row is one longer than the last.

                **Try this:** turn the staircase upside down, starting the outer loop at 4 and counting down.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                for (int a = 1; a <= 3; a++)
                {
                    for (int b = 1; b <= 2; b++)
                    {
                        Console.Write("*");
                    }
                }
                Console.WriteLine();
                """,
                "What does this print?",
                ["Six stars on one line", "Five stars on one line", "Three lines of two stars", "Two lines of three stars"],
                0,
                "The inner block runs 3 × 2 = 6 times. Nothing ends a line until the WriteLine after both loops, so all six stars are on one line."),
            new PredictQuestion(
                """
                for (int row = 1; row <= 2; row++)
                {
                    for (int column = 1; column <= 3; column++)
                    {
                        Console.Write($"{row}{column} ");
                    }
                    Console.WriteLine();
                }
                """,
                "What does this print?",
                ["11 12 13 on the first line, then 21 22 23 on the second", "11 21 on the first line, then 12 22 and 13 23", "11 22 33 on one line", "12 13 21 on one line"],
                0,
                "The inner counter changes fastest: the whole first row has row 1, with columns 1, 2 and 3. Then the second row does the same with row 2."),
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
                        Console.Write(j);
                    }
                }
                """,
                "What does this print?",
                ["111", "1", "123123123", "112233"],
                0,
                "The break leaves only the inner loop, as soon as j reaches 2. Each of the three outer iterations prints 1, then breaks out of the inner loop."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Goblin waves",
                Prompt = """
                    This program sends 2 waves of 3 wolves. Change it to send 3 waves of 2 goblins:

                    ```text
                    Wave 1
                      Goblin 1 attacks!
                      Goblin 2 attacks!
                    Wave 2
                      Goblin 1 attacks!
                      Goblin 2 attacks!
                    Wave 3
                      Goblin 1 attacks!
                      Goblin 2 attacks!
                    ```
                    """,
                StarterCode = """
                    for (int wave = 1; wave <= 2; wave++)
                    {
                        Console.WriteLine($"Wave {wave}");
                        for (int wolf = 1; wolf <= 3; wolf++)
                        {
                            Console.WriteLine($"  Wolf {wolf} attacks!");
                        }
                    }
                    """,
                ExpectedOutput = "Wave 1\n  Goblin 1 attacks!\n  Goblin 2 attacks!\nWave 2\n  Goblin 1 attacks!\n  Goblin 2 attacks!\nWave 3\n  Goblin 1 attacks!\n  Goblin 2 attacks!",
                MustContain = ["for ("],
                MustNotContain = ["Goblin 2"],
                Hint = "Change both loops' checks, and the inner loop's name and text.",
                Solution = """
                    for (int wave = 1; wave <= 3; wave++)
                    {
                        Console.WriteLine($"Wave {wave}");
                        for (int goblin = 1; goblin <= 2; goblin++)
                        {
                            Console.WriteLine($"  Goblin {goblin} attacks!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.8.e2",
                Tier = ExerciseTier.Core,
                Title = "A field of dots",
                Prompt = """
                    Write a program with nested for loops that draws 4 rows of 6 dots:

                    ```text
                    ......
                    ......
                    ......
                    ......
                    ```
                    """,
                ExpectedOutput = "......\n......\n......\n......",
                MustContain = ["for ("],
                MustNotContain = [".."],
                Hint = "The inner loop writes one dot at a time with Console.Write. After it, still inside the outer loop, Console.WriteLine() ends the row.",
                Solution = """
                    for (int row = 1; row <= 4; row++)
                    {
                        for (int column = 1; column <= 6; column++)
                        {
                            Console.Write(".");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.8.e3",
                Tier = ExerciseTier.Core,
                Title = "A week of drills",
                Prompt = """
                    Write a program with nested loops that plans 3 days of training, with 2 drills each day:

                    ```text
                    Day 1
                    - Drill 1
                    - Drill 2
                    Day 2
                    - Drill 1
                    - Drill 2
                    Day 3
                    - Drill 1
                    - Drill 2
                    ```
                    """,
                ExpectedOutput = "Day 1\n- Drill 1\n- Drill 2\nDay 2\n- Drill 1\n- Drill 2\nDay 3\n- Drill 1\n- Drill 2",
                MustContain = ["for ("],
                MustNotContain = ["Day 3", "Drill 2"],
                Hint = "The outer loop prints the day, then the inner loop prints that day's drills.",
                Solution = """
                    for (int day = 1; day <= 3; day++)
                    {
                        Console.WriteLine($"Day {day}");
                        for (int drill = 1; drill <= 2; drill++)
                        {
                            Console.WriteLine($"- Drill {drill}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.8.e4",
                Tier = ExerciseTier.Core,
                Title = "A staircase",
                Prompt = """
                    Write a program with nested loops that draws a staircase of 5 steps:

                    ```text
                    #
                    ##
                    ###
                    ####
                    #####
                    ```
                    """,
                ExpectedOutput = "#\n##\n###\n####\n#####",
                MustContain = ["for ("],
                MustNotContain = ["##"],
                Hint = "The inner loop's check uses the outer loop's counter, so each row is one longer than the last.",
                Solution = """
                    for (int step = 1; step <= 5; step++)
                    {
                        for (int i = 1; i <= step; i++)
                        {
                            Console.Write("#");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a times table",
                Prompt = """
                    Without looking back, write nested loops that print a times table with 3 rows and 4 columns. Each number is its row times its column, followed by a space:

                    ```text
                    1 2 3 4
                    2 4 6 8
                    3 6 9 12
                    ```
                    """,
                ExpectedOutput = "1 2 3 4\n2 4 6 8\n3 6 9 12",
                MustContain = ["for ("],
                MustNotContain = ["12", "2 4 6"],
                Hint = "Inside the inner loop, write row * column and a space with Console.Write. End each row with Console.WriteLine().",
                Solution = """
                    for (int row = 1; row <= 3; row++)
                    {
                        for (int column = 1; column <= 4; column++)
                        {
                            Console.Write($"{row * column} ");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Where's the hero?",
                Prompt = """
                    Write nested loops that draw a 5 by 5 map of dots, with the hero, `@`, in row 2, column 4:

                    ```text
                    .....
                    ...@.
                    .....
                    .....
                    .....
                    ```
                    """,
                ExpectedOutput = ".....\n...@.\n.....\n.....\n.....",
                MustContain = ["for ("],
                MustNotContain = ["..."],
                Hint = "Inside the inner loop, an if statement chooses: @ when the row is 2 and the column is 4, a dot otherwise.",
                Solution = """
                    for (int row = 1; row <= 5; row++)
                    {
                        for (int column = 1; column <= 5; column++)
                        {
                            if (row == 2 && column == 4)
                            {
                                Console.Write("@");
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
                Id = "1.5.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A hollow box",
                Prompt = """
                    This program draws a solid box. Change it so only the edges are `#`, with spaces inside:

                    ```text
                    ######
                    #    #
                    #    #
                    ######
                    ```
                    """,
                StarterCode = """
                    for (int row = 1; row <= 4; row++)
                    {
                        for (int column = 1; column <= 6; column++)
                        {
                            Console.Write("#");
                        }
                        Console.WriteLine();
                    }
                    """,
                ExpectedOutput = "######\n#    #\n#    #\n######",
                MustContain = ["for ("],
                Hint = "A square is on an edge when its row is the first or last, or its column is the first or last. Join the four checks with ||.",
                Solution = """
                    for (int row = 1; row <= 4; row++)
                    {
                        for (int column = 1; column <= 6; column++)
                        {
                            if (row == 1 || row == 4 || column == 1 || column == 6)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write(" ");
                            }
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Training rounds",
                Prompt = """
                    In training, you fight 3 rounds of 3 swings each. A swing's damage is the round number times 2, plus the swing number. Write nested loops that print each round's swings and their total, then the total for the whole session:

                    ```text
                    Round 1: 3 4 5 = 12
                    Round 2: 5 6 7 = 18
                    Round 3: 7 8 9 = 24
                    Total: 54
                    ```
                    """,
                ExpectedOutput = "Round 1: 3 4 5 = 12\nRound 2: 5 6 7 = 18\nRound 3: 7 8 9 = 24\nTotal: 54",
                MustContain = ["for (", "+="],
                MustNotContain = ["54"],
                Hint = "Two running totals: one for the round, declared inside the outer loop so it starts again at 0 each round, and one for the session, declared before both loops.",
                Solution = """
                    int total = 0;
                    for (int round = 1; round <= 3; round++)
                    {
                        int roundTotal = 0;
                        Console.Write($"Round {round}: ");
                        for (int swing = 1; swing <= 3; swing++)
                        {
                            int damage = round * 2 + swing;
                            roundTotal += damage;
                            Console.Write($"{damage} ");
                        }
                        Console.WriteLine($"= {roundTotal}");
                        total += roundTotal;
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.8.d1",
                Prompt = """
                    This program should draw 2 rows of 3 `#` signs, but it doesn't run. Sharpen reports `CS0136: A local or parameter named 'row' cannot be declared in this scope because that name is used in an enclosing local scope to define a local or parameter`. Fix it so it prints:

                    ```text
                    ###
                    ###
                    ```
                    """,
                BrokenCode = """
                    for (int row = 1; row <= 2; row++)
                    {
                        for (int row = 1; row <= 3; row++)
                        {
                            Console.Write("#");
                        }
                        Console.WriteLine();
                    }
                    """,
                ExpectedOutput = "###\n###",
                Hint = "Each loop needs its own counter. The inner one counts columns, so give it a name of its own.",
                Solution = """
                    for (int row = 1; row <= 2; row++)
                    {
                        for (int column = 1; column <= 3; column++)
                        {
                            Console.Write("#");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.8.d2",
                Prompt = """
                    This program should draw 3 rows of 4 `#` signs, but every `#` lands on a line of its own. Fix it so it prints:

                    ```text
                    ####
                    ####
                    ####
                    ```
                    """,
                BrokenCode = """
                    for (int row = 1; row <= 3; row++)
                    {
                        for (int column = 1; column <= 4; column++)
                        {
                            Console.Write("#");
                            Console.WriteLine();
                        }
                    }
                    """,
                ExpectedOutput = "####\n####\n####",
                Hint = "A row should end once, after all its # signs. Which block runs once per row?",
                Solution = """
                    for (int row = 1; row <= 3; row++)
                    {
                        for (int column = 1; column <= 4; column++)
                        {
                            Console.Write("#");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a nested loop?",
                null,
                ["A loop inside another loop", "A loop that never ends", "Two loops, one after the other", "A loop with two conditions"],
                0,
                "A nested loop sits inside another loop's block, so it runs all the way through on each of the outer loop's iterations."),
            new QuizQuestion(
                "How many times is # printed?",
                """
                for (int a = 1; a <= 4; a++)
                {
                    for (int b = 1; b <= 5; b++)
                    {
                        Console.Write("#");
                    }
                }
                """,
                ["20", "9", "5", "4"],
                0,
                "The inner loop makes 5 iterations, and it runs once for each of the outer loop's 4: 4 × 5 = 20."),
            new QuizQuestion(
                "A break inside the inner loop leaves which loop?",
                null,
                ["Only the inner loop; the outer loop carries on", "Both loops", "Only the outer loop", "Neither: break doesn't work in nested loops"],
                0,
                "break leaves the loop it's directly inside. The outer loop goes on to its next iteration as usual."),
            new QuizQuestion(
                "Why can't the inner loop's counter have the same name as the outer loop's?",
                null,
                ["The outer counter still exists around the inner loop, so a second one with its name is error CS0136", "Counters must always be called i and j", "No two variables in a program can ever share a name", "It's allowed, and both loops share one counter"],
                0,
                "The outer counter's scope is the whole outer loop, inner loop included. Loops one after the other can reuse a name; loops inside each other can't."),
            new QuizQuestion(
                "When drawing a grid, where does Console.WriteLine() go?",
                null,
                ["After the inner loop, inside the outer loop's block", "Inside the inner loop", "Before the outer loop", "After the outer loop"],
                0,
                "Each row ends once, after its characters are written: after the inner loop, but still inside the outer one."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.8.c1", "What is a nested loop?", "A loop inside another loop. The inner loop runs all the way through on every iteration of the outer one."),
            new RecapCard("1.5.8.c2", "How many times does the inner block of a nested loop run?", "The outer count times the inner count, such as 3 × 4 = 12."),
            new RecapCard("1.5.8.c3", "How do you draw a grid of # signs?", "In the inner loop, Console.Write(\"#\") once per column. After it, inside the outer loop, Console.WriteLine() to end the row."),
            new RecapCard("1.5.8.c4", "What does a break in the inner loop leave?", "Only the inner loop. The outer loop carries on."),
        ],
    };

    private static LessonContent InfiniteLoops() => new()
    {
        LessonId = "1.5.9",
        Concept = """
            An **infinite loop** is a loop whose condition never becomes false, so it never stops on its own. Most are mistakes. A few are on purpose.

            Why it matters: a program stuck in an infinite loop never reaches the lines after it. It may print the same thing forever, or sit there seeming to do nothing. Everyone writes one by accident sooner or later, so it's worth knowing how to get out, how to find the cause, and how to write one safely when you mean to.

            It's like the instructions on a shampoo bottle: "Lather, rinse, repeat." They never say when to stop.

            **Escaping one.** In Sharpen, tap Stop while the program runs. When an exercise is checked, Sharpen stops the program after 10 seconds and tells you it ran for over 10 seconds.

            **The usual causes.** Each of these loops never ends:

            ```
            int round = 1;
            while (round <= 3)
            {
                Console.WriteLine($"Round {round}");
            }
            ```

            The step is missing: `round` stays 1, so `round <= 3` is always true.

            ```
            int wolfHealth = 10;
            while (wolfHealth != 0)
            {
                wolfHealth -= 4;
            }
            ```

            The wolf's health goes 10, 6, 2, -2, and so on, and never lands on 0 exactly. Checking `wolfHealth > 0` would stop it.

            ```
            int floor = 1;
            while (floor <= 4)
            {
                if (floor == 2)
                {
                    continue;
                }
                floor++;
            }
            ```

            The continue jumps back to the condition before the step, so `floor` stays 2.

            **On purpose: while (true).** Sometimes the reason to stop turns up in the middle of the block, as in a game that runs until the player quits. Then a loop with `true` as its condition, and a break as the way out, is the clearest way to write it:

            ```
            while (true)
            {
                Console.WriteLine("What now? (look or quit)");
                string command = Console.ReadLine() ?? "";
                if (command == "quit")
                {
                    break;
                }
                Console.WriteLine("You see a straw dummy.");
            }
            ```

            The break is the only way out, so make sure every path through the loop can reach one.

            **A safety limit.** When you can't be sure a loop will end, give it a limit too, as in `while (wolfHealth > 0 && rounds < 100)`. After the loop, check which reason ended it.

            **Before you run a loop, ask:**

            1. What makes the condition false, or which break ends it?
            2. Does every iteration move towards that?
            3. In a while loop, can a continue skip the step?

            **A warning sign.** If a `while (true)` loop has no break, the lines after it can never run, and the compiler gives warning **CS0162**, Unreachable code detected.
            """,
        UnderTheHood = """
            The computer can't tell that a loop is stuck. From where it stands, it's doing exactly what it was told, and "forever" looks just like "for a very long time". In 1936 the mathematician Alan Turing proved that no program can look at every possible program and always say whether it will stop. That's why the compiler can't warn you about most infinite loops, and why it's up to you to check.

            How does Stop work, then? When Sharpen runs your program, it quietly adds a tiny check at the start of every loop's block, in the copy of your code that runs, not the one you see. When you tap Stop, the next check ends the program. Your code, and its line numbers, stay exactly as you wrote them.

            Real games are full of loops that are meant to run for a long time. The game loop itself keeps going until the player quits, and unit 5.1 builds one.
            """,
        Examples =
        [
            new WorkedExample(
                "A safety limit catches a mistake",
                """
                int wolfHealth = 10;
                int rounds = 0;
                while (wolfHealth != 0 && rounds < 100)
                {
                    wolfHealth -= 4;
                    rounds++;
                }
                if (rounds == 100)
                {
                    Console.WriteLine($"Stopped by the safety limit. Wolf health: {wolfHealth}");
                }
                else
                {
                    Console.WriteLine($"The wolf falls after {rounds} rounds.");
                }
                """,
                """
                This prints `Stopped by the safety limit. Wolf health: -390`.

                The condition has the mistake from the Concept: the health skips past 0, so `wolfHealth != 0` stays true. Without `&& rounds < 100`, the loop would never end. With it, the loop stops after 100 rounds, and the if statement afterwards reports what happened instead of pretending the wolf fell.

                **Try this:** fix the real mistake by changing `!=` to `>`. Now the wolf falls after 3 rounds, and the safety limit is never needed.
                """),
            new WorkedExample(
                "On purpose: a fight with while (true)",
                """
                int heroHealth = 30;
                int ogreHealth = 25;
                int round = 0;
                while (true)
                {
                    round++;
                    ogreHealth -= 9;
                    Console.WriteLine($"Round {round}: you hit. Ogre: {ogreHealth}");
                    if (ogreHealth <= 0)
                    {
                        Console.WriteLine("The ogre falls.");
                        break;
                    }
                    heroHealth -= 7;
                    Console.WriteLine($"Round {round}: it hits back. You: {heroHealth}");
                    if (heroHealth <= 0)
                    {
                        Console.WriteLine("You fall.");
                        break;
                    }
                }
                """,
                """
                The fight can end in two places: right after your hit, or right after the ogre's. Neither fits neatly in a condition at the top, so the loop's condition is simply `true`, and each way out is a break.

                Every path through the block reaches a check that leads to a break, and both sides lose health every round, so the loop is sure to end. Here the ogre falls in round 3, before it can hit back again.

                **Try this:** make the ogre tougher, with 60 health, and see who falls first.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int n = 1;
                while (n != 10)
                {
                    n += 2;
                }
                Console.WriteLine("Done");
                """,
                "Does this loop ever end?",
                ["No: n is always odd, so it's never exactly 10", "Yes, after 5 iterations", "Yes, after 9 iterations", "It never starts, because n isn't 10"],
                0,
                "n goes 1, 3, 5, 7, 9, 11 and on. It steps right over 10, so n != 10 is always true. A check like n < 10 would end it."),
            new PredictQuestion(
                """
                int round = 1;
                while (round <= 3)
                {
                    if (round == 2)
                    {
                        continue;
                    }
                    Console.WriteLine(round);
                    round++;
                }
                """,
                "What happens?",
                ["It prints 1, then never ends: round stays 2", "It prints 1 and 3", "It prints 1, 2 and 3", "It prints nothing"],
                0,
                "When round is 2, the continue jumps back to the condition, skipping round++. round is still 2, so it happens again, forever."),
            new PredictQuestion(
                """
                int gold = 0;
                while (true)
                {
                    gold += 15;
                    if (gold >= 40)
                    {
                        break;
                    }
                }
                Console.WriteLine(gold);
                """,
                "What does this print?",
                ["45", "40", "30", "Nothing: the loop never ends"],
                0,
                "gold goes 15, 30, 45. The first value that's 40 or more is 45, and the break leaves the loop there."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.9.e1",
                Tier = ExerciseTier.Core,
                Title = "The door that wouldn't break",
                Prompt = """
                    This loop should stop when the door breaks, but its condition never becomes false, and only its safety limit of 50 blows stops it. Fix the condition so it prints:

                    ```text
                    The door breaks after 4 blows.
                    ```
                    """,
                StarterCode = """
                    int door = 20;
                    int blows = 0;
                    while (door != 0 && blows < 50)
                    {
                        door -= 6;
                        blows++;
                    }
                    Console.WriteLine($"The door breaks after {blows} blows.");
                    """,
                ExpectedOutput = "The door breaks after 4 blows.",
                MustContain = ["while ("],
                MustNotContain = ["!="],
                Hint = "Write down the door's strength after each blow: 14, 8, 2, -4. Does it ever equal 0?",
                Solution = """
                    int door = 20;
                    int blows = 0;
                    while (door > 0 && blows < 50)
                    {
                        door -= 6;
                        blows++;
                    }
                    Console.WriteLine($"The door breaks after {blows} blows.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Climbing with while (true)",
                Prompt = """
                    Write a program that climbs a staircase 3 steps at a time, using a `while (true)` loop. Print each step you reach, and break once you've reached step 20 or beyond:

                    ```text
                    Step 3
                    Step 6
                    Step 9
                    Step 12
                    Step 15
                    Step 18
                    Step 21
                    You reach the top.
                    ```
                    """,
                ExpectedOutput = "Step 3\nStep 6\nStep 9\nStep 12\nStep 15\nStep 18\nStep 21\nYou reach the top.",
                MustContain = ["while (true)", "break;"],
                MustNotContain = ["Step 21"],
                Hint = "Inside the loop: add 3, print, then an if statement with the break. The last line goes after the loop.",
                Solution = """
                    int step = 0;
                    while (true)
                    {
                        step += 3;
                        Console.WriteLine($"Step {step}");
                        if (step >= 20)
                        {
                            break;
                        }
                    }
                    Console.WriteLine("You reach the top.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.9.e3",
                Tier = ExerciseTier.Core,
                Title = "The echoing cave",
                Prompt = """
                    Write a program with a `while (true)` loop that reads what the player shouts and echoes it back, until they type `quit`.

                    The check types `hello`, `anyone?`, then `quit`, so the output should be:

                    ```text
                    Shout something, or type quit to leave.
                    The cave answers: hello... hello...
                    The cave answers: anyone?... anyone?...
                    You leave the cave.
                    ```
                    """,
                Input = ["hello", "anyone?", "quit"],
                ExpectedOutput = "Shout something, or type quit to leave.\nThe cave answers: hello... hello...\nThe cave answers: anyone?... anyone?...\nYou leave the cave.",
                MustContain = ["while (true)", "break;"],
                Hint = "Read the line first. If it's quit, break before echoing it.",
                Solution = """
                    Console.WriteLine("Shout something, or type quit to leave.");
                    while (true)
                    {
                        string shout = Console.ReadLine() ?? "";
                        if (shout == "quit")
                        {
                            break;
                        }
                        Console.WriteLine($"The cave answers: {shout}... {shout}...");
                    }
                    Console.WriteLine("You leave the cave.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.9.e4",
                Tier = ExerciseTier.Core,
                Title = "The slime that won't die",
                Prompt = """
                    A slime has 20 health. Each round you hit it for 5, and it heals 5 straight back, so the fight would never end. Write the fight loop with a safety limit of 5 rounds, using `&&` in the condition. After the loop, if the slime is still standing, walk away:

                    ```text
                    Round 1: the slime has 20 health.
                    Round 2: the slime has 20 health.
                    Round 3: the slime has 20 health.
                    Round 4: the slime has 20 health.
                    Round 5: the slime has 20 health.
                    The slime won't die. You walk away.
                    ```
                    """,
                ExpectedOutput = "Round 1: the slime has 20 health.\nRound 2: the slime has 20 health.\nRound 3: the slime has 20 health.\nRound 4: the slime has 20 health.\nRound 5: the slime has 20 health.\nThe slime won't die. You walk away.",
                MustContain = ["while (", "&&"],
                MustNotContain = ["Round 5"],
                Hint = "The condition is two checks: the slime is above 0 && the round counter is under 5. The if statement after the loop finds out which one ended it.",
                Solution = """
                    int slimeHealth = 20;
                    int round = 0;
                    while (slimeHealth > 0 && round < 5)
                    {
                        round++;
                        slimeHealth -= 5;
                        slimeHealth += 5;
                        Console.WriteLine($"Round {round}: the slime has {slimeHealth} health.");
                    }
                    if (slimeHealth > 0)
                    {
                        Console.WriteLine("The slime won't die. You walk away.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: rats in the cellar",
                Prompt = """
                    Without looking back, write a `while (true)` loop for a cellar where 2 rats double every night. Count the nights, print the rats each night, and break once there are more than 50:

                    ```text
                    Night 1: 4 rats
                    Night 2: 8 rats
                    Night 3: 16 rats
                    Night 4: 32 rats
                    Night 5: 64 rats
                    Time to send for the rat-catcher.
                    ```
                    """,
                ExpectedOutput = "Night 1: 4 rats\nNight 2: 8 rats\nNight 3: 16 rats\nNight 4: 32 rats\nNight 5: 64 rats\nTime to send for the rat-catcher.",
                MustContain = ["while (true)", "break;"],
                MustNotContain = ["64"],
                Hint = "Two variables: the rats and a night counter. Each iteration counts the night, doubles the rats with *= 2, prints, and checks for the break.",
                Solution = """
                    int rats = 2;
                    int night = 0;
                    while (true)
                    {
                        night++;
                        rats *= 2;
                        Console.WriteLine($"Night {night}: {rats} rats");
                        if (rats > 50)
                        {
                            break;
                        }
                    }
                    Console.WriteLine("Time to send for the rat-catcher.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The flooded floor, again",
                Prompt = """
                    This loop gets stuck on floor 2: the continue skips the step. It has a safety limit, so it ends, but only after printing the flooded message again and again. Fix it so each floor is visited once:

                    ```text
                    You explore floor 1.
                    Floor 2 is flooded.
                    You explore floor 3.
                    You explore floor 4.
                    ```
                    """,
                StarterCode = """
                    int floor = 1;
                    int steps = 0;
                    while (floor <= 4 && steps < 20)
                    {
                        steps++;
                        if (floor == 2)
                        {
                            Console.WriteLine("Floor 2 is flooded.");
                            continue;
                        }
                        Console.WriteLine($"You explore floor {floor}.");
                        floor++;
                    }
                    """,
                ExpectedOutput = "You explore floor 1.\nFloor 2 is flooded.\nYou explore floor 3.\nYou explore floor 4.",
                MustContain = ["continue;"],
                Hint = "In a while loop, continue jumps straight to the condition. The flooded floor needs its own floor++ before the continue.",
                Solution = """
                    int floor = 1;
                    int steps = 0;
                    while (floor <= 4 && steps < 20)
                    {
                        steps++;
                        if (floor == 2)
                        {
                            Console.WriteLine("Floor 2 is flooded.");
                            floor++;
                            continue;
                        }
                        Console.WriteLine($"You explore floor {floor}.");
                        floor++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two ways out",
                Prompt = """
                    You have 18 health and a bandit has 30. Write a fight with a `while (true)` loop: you hit the bandit for 7, and if it's still standing, it hits you for 6. Break when either of you reaches 0 or less:

                    - if the bandit falls, print `The bandit flees.`
                    - if you fall, print `You black out. You wake up at the inn.`

                    ```text
                    You hit the bandit. Bandit: 23
                    The bandit hits you. You: 12
                    You hit the bandit. Bandit: 16
                    The bandit hits you. You: 6
                    You hit the bandit. Bandit: 9
                    The bandit hits you. You: 0
                    You black out. You wake up at the inn.
                    ```
                    """,
                ExpectedOutput = "You hit the bandit. Bandit: 23\nThe bandit hits you. You: 12\nYou hit the bandit. Bandit: 16\nThe bandit hits you. You: 6\nYou hit the bandit. Bandit: 9\nThe bandit hits you. You: 0\nYou black out. You wake up at the inn.",
                MustContain = ["while (true)", "break;"],
                MustNotContain = ["Bandit: 23"],
                Hint = "Copy the shape of the ogre fight: hit, print, check for a break; get hit, print, check for a break.",
                Solution = """
                    int heroHealth = 18;
                    int banditHealth = 30;
                    while (true)
                    {
                        banditHealth -= 7;
                        Console.WriteLine($"You hit the bandit. Bandit: {banditHealth}");
                        if (banditHealth <= 0)
                        {
                            Console.WriteLine("The bandit flees.");
                            break;
                        }
                        heroHealth -= 6;
                        Console.WriteLine($"The bandit hits you. You: {heroHealth}");
                        if (heroHealth <= 0)
                        {
                            Console.WriteLine("You black out. You wake up at the inn.");
                            break;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Training with the sergeant",
                Prompt = """
                    Write a training session with a `while (true)` loop. You start with 30 health and 0 skill. Each command:

                    - `train` takes 15 health and adds 1 skill. If that leaves you at 0 health or less, print `You collapse in the dirt.` and break. Otherwise print your health and skill.
                    - `rest` adds 10 health, but never above 50, then prints your health and skill.
                    - `quit`, or an empty line, ends the session with break.
                    - anything else prints `The sergeant doesn't know that one.`

                    After the loop, print the skill you reached.

                    The check types `train`, `rest`, `train`, `dance`, `train`, then `quit`, so the output should be:

                    ```text
                    Commands: train, rest, quit
                    You train. Health 15, skill 1.
                    You rest. Health 25, skill 1.
                    You train. Health 10, skill 2.
                    The sergeant doesn't know that one.
                    You collapse in the dirt.
                    Training over. Skill: 3
                    ```
                    """,
                Input = ["train", "rest", "train", "dance", "train", "quit"],
                ExpectedOutput = "Commands: train, rest, quit\nYou train. Health 15, skill 1.\nYou rest. Health 25, skill 1.\nYou train. Health 10, skill 2.\nThe sergeant doesn't know that one.\nYou collapse in the dirt.\nTraining over. Skill: 3",
                MustContain = ["while (true)", "break;"],
                Hint = "Read the command at the top of the loop. Check quit and the empty line first, then use else if for train and rest, and else for the rest.",
                Solution = """
                    int health = 30;
                    int skill = 0;
                    Console.WriteLine("Commands: train, rest, quit");
                    while (true)
                    {
                        string command = Console.ReadLine() ?? "";
                        if (command == "quit" || command == "")
                        {
                            break;
                        }
                        if (command == "train")
                        {
                            health -= 15;
                            skill++;
                            if (health <= 0)
                            {
                                Console.WriteLine("You collapse in the dirt.");
                                break;
                            }
                            Console.WriteLine($"You train. Health {health}, skill {skill}.");
                        }
                        else if (command == "rest")
                        {
                            health += 10;
                            if (health > 50)
                            {
                                health = 50;
                            }
                            Console.WriteLine($"You rest. Health {health}, skill {skill}.");
                        }
                        else
                        {
                            Console.WriteLine("The sergeant doesn't know that one.");
                        }
                    }
                    Console.WriteLine($"Training over. Skill: {skill}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.9.d1",
                Prompt = """
                    Each turn you defeat a goblin, and it drops 5 gold. This loop should end when no goblins are left, but it only stops at its safety limit of 100 turns, and prints `Turns: 100, gold: 400`. Fix it so it prints:

                    ```text
                    Turns: 3, gold: 15
                    ```
                    """,
                BrokenCode = """
                    int goblins = 3;
                    int gold = 0;
                    int turns = 0;
                    while (goblins > 0 && turns < 100)
                    {
                        turns++;
                        gold += 5;
                        gold--;
                    }
                    Console.WriteLine($"Turns: {turns}, gold: {gold}");
                    """,
                ExpectedOutput = "Turns: 3, gold: 15",
                Hint = "The condition checks goblins. Does anything in the block ever change goblins? Look closely at the names.",
                Solution = """
                    int goblins = 3;
                    int gold = 0;
                    int turns = 0;
                    while (goblins > 0 && turns < 100)
                    {
                        turns++;
                        gold += 5;
                        goblins--;
                    }
                    Console.WriteLine($"Turns: {turns}, gold: {gold}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an infinite loop?",
                null,
                ["A loop whose condition never becomes false, so it never stops on its own", "A loop that runs a very large but fixed number of times", "A loop with an empty block", "A loop inside another loop"],
                0,
                "An infinite loop's condition stays true forever. Unless a break gets it out, the program never moves past it."),
            new QuizQuestion(
                "Your program is stuck in an infinite loop in Sharpen. What do you do?",
                null,
                ["Tap Stop, then find what keeps the condition true", "Wait: it will finish eventually", "Type quit into the console", "Nothing: it can't be stopped"],
                0,
                "Stop ends the program. Then the questions in this lesson help find the cause: what should make the condition false, and does each iteration move towards it?"),
            new QuizQuestion(
                "Which of these loops never ends?",
                null,
                ["int i = 0; while (i < 5) { Console.WriteLine(i); }", "int i = 0; while (i < 5) { i++; }", "for (int i = 0; i < 5; i++) { }", "int i = 10; while (i < 5) { }"],
                0,
                "The first has no step: i stays 0, so i < 5 is always true. The others either step the counter or never start."),
            new QuizQuestion(
                "Why add a safety limit, such as && rounds < 100, to a fight loop?",
                null,
                ["So the loop ends even if a mistake means the fight never would", "To make the fight faster", "Because every loop needs &&", "So the loop always runs exactly 100 times"],
                0,
                "A safety limit is a second way out. If the real reason to stop never comes, the limit ends the loop, and you can check afterwards which one did."),
            new QuizQuestion(
                "What does warning CS0162 after a while (true) loop tell you?",
                null,
                ["The loop has no break, so the code after it can never run", "The loop runs too fast", "true isn't allowed as a condition", "The loop's block is empty"],
                0,
                "CS0162 is Unreachable code detected. With no break, nothing can ever leave a while (true) loop, so the lines after it can't run."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.9.c1", "What is an infinite loop?", "A loop whose condition never becomes false, so it never stops on its own."),
            new RecapCard("1.5.9.c2", "Name three common causes of an infinite loop.", "A missing step; a check like != that the value jumps past; a continue that skips the step in a while loop."),
            new RecapCard("1.5.9.c3", "When is while (true) a good idea?", "When the reason to stop turns up in the middle of the block, and every path through the block can reach a break."),
            new RecapCard("1.5.9.c4", "What is a safety limit?", "An extra check, such as && rounds < 100, that ends a loop even if its real reason to stop never comes."),
        ],
    };

    private static LessonContent TrainingDummyProject() => new()
    {
        LessonId = "1.5.10",
        Concept = """
            Time to put the whole unit to work. In this project you'll build the training yard: a sergeant sets up a straw dummy, and you practise your attacks on it until it falls, or until you've had enough.

            **What you'll build.** Each turn, the program asks for an attack and hits the dummy:

            - `jab` does 4 damage, `swing` does 7, and `smash` does 11.
            - The dummy starts with 40 straw. After each hit, a bar shows what's left: 10 characters, each standing for 4 straw.
            - Anything else makes the sergeant shake his head, and doesn't use up a turn.
            - `quit` lowers your sword and ends the session early.
            - At the end of a session you get a report: the total damage and your best hit.
            - Then the sergeant asks whether you want to train again, with a fresh dummy.

            **A sample run.** If you type `smash`, `kick`, `swing`, `quit` and then `no`, the program prints:

            ```text
            THE TRAINING YARD
            The sergeant sets up a fresh dummy.
            Attack? (jab, swing, smash or quit)
            You smash: 11 damage.
            Dummy [#######---]
            Attack? (jab, swing, smash or quit)
            The sergeant shakes his head. Try jab, swing or smash.
            Attack? (jab, swing, smash or quit)
            You swing: 7 damage.
            Dummy [#####-----]
            Attack? (jab, swing, smash or quit)
            You lower your sword.
            Total damage: 18. Best hit: 11.
            Train again? (yes or no)
            Sessions: 1. The sergeant nods.
            ```

            **The plan.** You'll build it in eight steps, running it after each one:

            1. Draw the dummy's bar from a number, with a for loop.
            2. Read one attack, and hit the dummy once.
            3. Repeat the turn with a while loop until the dummy falls.
            4. Count the turns with a counter.
            5. Turn away unknown attacks with continue.
            6. Let the player quit with break.
            7. Keep a running total and the best hit, for the report.
            8. Wrap the session in a do-while loop, so you can train again.

            Every step uses something from this unit, and nothing new. If a step goes wrong, the lesson it comes from is the place to look.
            """,
        UnderTheHood = """
            Nobody writes a program like this from top to bottom in one go. Programmers build it the way this project does: the smallest piece that runs, then one change at a time, running it after each.

            **Start with the part you're least sure of.** The bar has a rule to get right, so it comes first, on its own, where it's easy to test.

            **Test with values that show every case.** A full bar, all `#`, would look right even if the dashes never worked. Step 1 uses 26 straw, which needs both `#` and `-`, so a mistake in either part shows straight away.

            **Make one turn work before you repeat it.** A loop around a broken turn just breaks lots of times. Once one turn is right, putting it in a loop is a small step.

            **Change one thing at a time.** If the program worked before your last change and doesn't now, the mistake is almost certainly in that change. Small steps keep the search short.

            **Keep the old parts working.** Each step's check runs the whole program, so a change that breaks something from an earlier step shows up straight away.

            Unit 1.7 comes back to this training yard and tidies it up with methods of your own, such as one that draws the bar.
            """,
        Examples =
        [
            new WorkedExample(
                "Target practice",
                """
                int score = 0;
                int best = 0;
                for (int arrow = 1; arrow <= 5; arrow++)
                {
                    int points = 2 + arrow * 2;
                    if (arrow == 4)
                    {
                        Console.WriteLine($"Arrow {arrow} misses.");
                        continue;
                    }
                    score += points;
                    if (points > best)
                    {
                        best = points;
                    }
                    Console.WriteLine($"Arrow {arrow}: {points} points");
                }
                Console.WriteLine($"Score: {score}. Best arrow: {best}.");
                """,
                """
                A smaller program with the same parts as the project: a loop of turns, a continue for the turn that doesn't count, a running total and a best.

                Each arrow scores 2 more points than the last, arrow 4 misses, and the totals only count the hits: 4, 6, 8 and 12 make 30, and the best is 12.

                **Try this:** add a counter for the arrows that hit, and print it with the score.
                """),
            new WorkedExample(
                "Gathering herbs",
                """
                int hour = 0;
                int herbs = 0;
                string answer;
                do
                {
                    hour++;
                    int found = hour * 2;
                    herbs += found;
                    Console.WriteLine($"Hour {hour}: you find {found} herbs. Basket: {herbs}");
                    Console.WriteLine("Search another hour? (yes or no)");
                    answer = Console.ReadLine() ?? "";
                }
                while (answer == "yes" && hour < 8);
                Console.WriteLine($"You head home with {herbs} herbs.");
                """,
                """
                The shape of the project's last step: a do-while loop around a session, asking at the end whether to go round again, with a safety limit of 8 hours as well.

                When you tap Run here, nobody can type, so you search for one hour and head home with 2 herbs. In a program of your own, answer `yes` a few times and watch the basket fill.

                **Try this:** stop early when the basket holds 20 herbs or more, by adding to the condition.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int straw = 18;
                for (int i = 1; i <= 10; i++)
                {
                    if (i * 4 <= straw)
                    {
                        Console.Write("#");
                    }
                    else
                    {
                        Console.Write("-");
                    }
                }
                Console.WriteLine();
                """,
                "What does this draw?",
                ["####------", "#####-----", "##########", "###-------"],
                0,
                "Characters 1 to 4 pass, because 16 is no more than 18. Character 5 needs 20 straw, so it and every one after it is a dash."),
            new PredictQuestion(
                """
                int straw = 15;
                int turns = 0;
                while (straw > 0)
                {
                    turns++;
                    straw -= 7;
                }
                Console.WriteLine(turns);
                """,
                "What does this print?",
                ["3", "2", "15", "7"],
                0,
                "The straw goes 15, 8, 1, then -6. The checks with 15, 8 and 1 pass, so there are three turns."),
            new PredictQuestion(
                """
                int turns = 0;
                for (int i = 1; i <= 4; i++)
                {
                    if (i == 2)
                    {
                        continue;
                    }
                    turns++;
                }
                Console.WriteLine(turns);
                """,
                "What does this print?",
                ["3", "4", "2", "1"],
                0,
                "On the second iteration, continue skips turns++, so only three of the four iterations are counted. That's how an unknown attack can avoid using up a turn."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.5.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the dummy's bar",
                Prompt = """
                    Without looking back, write the first part of the training yard: a title, and the dummy's bar. Use `int straw = 26;` for now, to test the bar with both kinds of character.

                    The bar is 10 characters, drawn with a for loop counting from 1 to 10. Character number `i` is `#` when `i * 4` is no more than the straw left, and `-` otherwise.

                    ```text
                    THE TRAINING YARD
                    Dummy [######----]
                    ```
                    """,
                ExpectedOutput = "THE TRAINING YARD\nDummy [######----]",
                MustContain = ["for (", "if ("],
                MustNotContain = ["##", "--"],
                Hint = "Write \"Dummy [\" with Write, then the loop with an if and an else inside, each writing one character, then \"]\" with WriteLine.",
                Solution = """
                    Console.WriteLine("THE TRAINING YARD");
                    int straw = 26;
                    Console.Write("Dummy [");
                    for (int i = 1; i <= 10; i++)
                    {
                        if (i * 4 <= straw)
                        {
                            Console.Write("#");
                        }
                        else
                        {
                            Console.Write("-");
                        }
                    }
                    Console.WriteLine("]");
                    """,
            },
            new Exercise
            {
                Id = "1.5.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: one attack",
                Prompt = """
                    Now hit the dummy once. Start it at 40 straw, and after the title, print `The sergeant sets up a fresh dummy.` Then ask for an attack, read it, and work out the damage: `jab` does 4, `swing` does 7 and `smash` does 11. Take the damage off the straw, say what happened, and draw the bar.

                    The check types `swing`, so the output should be:

                    ```text
                    THE TRAINING YARD
                    The sergeant sets up a fresh dummy.
                    Attack? (jab, swing or smash)
                    You swing: 7 damage.
                    Dummy [########--]
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("THE TRAINING YARD");
                    int straw = 26;
                    Console.Write("Dummy [");
                    for (int i = 1; i <= 10; i++)
                    {
                        if (i * 4 <= straw)
                        {
                            Console.Write("#");
                        }
                        else
                        {
                            Console.Write("-");
                        }
                    }
                    Console.WriteLine("]");
                    """,
                Input = ["swing"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing or smash)\nYou swing: 7 damage.\nDummy [########--]",
                MustContain = ["ReadLine"],
                Hint = "Start damage at 0, then an if, else if, else if chain sets it from the attack. Then straw -= damage, and the message, before the bar.",
                Solution = """
                    Console.WriteLine("THE TRAINING YARD");
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    Console.WriteLine("Attack? (jab, swing or smash)");
                    string attack = Console.ReadLine() ?? "";
                    int damage = 0;
                    if (attack == "jab")
                    {
                        damage = 4;
                    }
                    else if (attack == "swing")
                    {
                        damage = 7;
                    }
                    else if (attack == "smash")
                    {
                        damage = 11;
                    }
                    straw -= damage;
                    Console.WriteLine($"You {attack}: {damage} damage.");
                    Console.Write("Dummy [");
                    for (int i = 1; i <= 10; i++)
                    {
                        if (i * 4 <= straw)
                        {
                            Console.Write("#");
                        }
                        else
                        {
                            Console.Write("-");
                        }
                    }
                    Console.WriteLine("]");
                    """,
            },
            new Exercise
            {
                Id = "1.5.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: until it falls",
                Prompt = """
                    Put the turn, from asking for the attack to drawing the bar, inside a while loop that keeps going while the dummy has straw left. When the loop ends, print `The dummy topples over!`

                    The check types `smash`, `swing`, `smash`, then `smash`, so the output should be:

                    ```text
                    THE TRAINING YARD
                    The sergeant sets up a fresh dummy.
                    Attack? (jab, swing or smash)
                    You smash: 11 damage.
                    Dummy [#######---]
                    Attack? (jab, swing or smash)
                    You swing: 7 damage.
                    Dummy [#####-----]
                    Attack? (jab, swing or smash)
                    You smash: 11 damage.
                    Dummy [##--------]
                    Attack? (jab, swing or smash)
                    You smash: 11 damage.
                    Dummy [----------]
                    The dummy topples over!
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("THE TRAINING YARD");
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    Console.WriteLine("Attack? (jab, swing or smash)");
                    string attack = Console.ReadLine() ?? "";
                    int damage = 0;
                    if (attack == "jab")
                    {
                        damage = 4;
                    }
                    else if (attack == "swing")
                    {
                        damage = 7;
                    }
                    else if (attack == "smash")
                    {
                        damage = 11;
                    }
                    straw -= damage;
                    Console.WriteLine($"You {attack}: {damage} damage.");
                    Console.Write("Dummy [");
                    for (int i = 1; i <= 10; i++)
                    {
                        if (i * 4 <= straw)
                        {
                            Console.Write("#");
                        }
                        else
                        {
                            Console.Write("-");
                        }
                    }
                    Console.WriteLine("]");
                    """,
                Input = ["smash", "swing", "smash", "smash"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [#######---]\nAttack? (jab, swing or smash)\nYou swing: 7 damage.\nDummy [#####-----]\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [##--------]\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [----------]\nThe dummy topples over!",
                MustContain = ["while ("],
                Hint = "straw stays before the loop, so it keeps its value from turn to turn. Everything from the Attack? line to the bar's ] goes inside the loop's block.",
                Solution = """
                    Console.WriteLine("THE TRAINING YARD");
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    while (straw > 0)
                    {
                        Console.WriteLine("Attack? (jab, swing or smash)");
                        string attack = Console.ReadLine() ?? "";
                        int damage = 0;
                        if (attack == "jab")
                        {
                            damage = 4;
                        }
                        else if (attack == "swing")
                        {
                            damage = 7;
                        }
                        else if (attack == "smash")
                        {
                            damage = 11;
                        }
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.Write("Dummy [");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= straw)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write("-");
                            }
                        }
                        Console.WriteLine("]");
                    }
                    Console.WriteLine("The dummy topples over!");
                    """,
            },
            new Exercise
            {
                Id = "1.5.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: counting turns",
                Prompt = """
                    Count the turns with a counter, and say how many it took when the dummy falls: `The dummy topples over after 5 turns!`

                    The check types `jab`, `smash`, `smash`, `swing`, then `smash`, so the output should be:

                    ```text
                    THE TRAINING YARD
                    The sergeant sets up a fresh dummy.
                    Attack? (jab, swing or smash)
                    You jab: 4 damage.
                    Dummy [#########-]
                    Attack? (jab, swing or smash)
                    You smash: 11 damage.
                    Dummy [######----]
                    Attack? (jab, swing or smash)
                    You smash: 11 damage.
                    Dummy [###-------]
                    Attack? (jab, swing or smash)
                    You swing: 7 damage.
                    Dummy [#---------]
                    Attack? (jab, swing or smash)
                    You smash: 11 damage.
                    Dummy [----------]
                    The dummy topples over after 5 turns!
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("THE TRAINING YARD");
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    while (straw > 0)
                    {
                        Console.WriteLine("Attack? (jab, swing or smash)");
                        string attack = Console.ReadLine() ?? "";
                        int damage = 0;
                        if (attack == "jab")
                        {
                            damage = 4;
                        }
                        else if (attack == "swing")
                        {
                            damage = 7;
                        }
                        else if (attack == "smash")
                        {
                            damage = 11;
                        }
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.Write("Dummy [");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= straw)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write("-");
                            }
                        }
                        Console.WriteLine("]");
                    }
                    Console.WriteLine("The dummy topples over!");
                    """,
                Input = ["jab", "smash", "smash", "swing", "smash"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing or smash)\nYou jab: 4 damage.\nDummy [#########-]\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [######----]\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [###-------]\nAttack? (jab, swing or smash)\nYou swing: 7 damage.\nDummy [#---------]\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [----------]\nThe dummy topples over after 5 turns!",
                MustContain = ["while ("],
                MustNotContain = ["5 turns"],
                Hint = "int turns = 0; before the loop, turns++ in the block, and use it in the last line with $\"...\".",
                Solution = """
                    Console.WriteLine("THE TRAINING YARD");
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    int turns = 0;
                    while (straw > 0)
                    {
                        Console.WriteLine("Attack? (jab, swing or smash)");
                        string attack = Console.ReadLine() ?? "";
                        int damage = 0;
                        if (attack == "jab")
                        {
                            damage = 4;
                        }
                        else if (attack == "swing")
                        {
                            damage = 7;
                        }
                        else if (attack == "smash")
                        {
                            damage = 11;
                        }
                        turns++;
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.Write("Dummy [");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= straw)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write("-");
                            }
                        }
                        Console.WriteLine("]");
                    }
                    Console.WriteLine($"The dummy topples over after {turns} turns!");
                    """,
            },
            new Exercise
            {
                Id = "1.5.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: unknown attacks",
                Prompt = """
                    Right now, a mistyped attack does 0 damage and still uses up a turn. Make it print `The sergeant shakes his head. Try jab, swing or smash.` instead, and skip the rest of the turn with continue, so it isn't counted and no bar is drawn.

                    The check types `kick`, `smash`, `smash`, `punch`, `smash`, then `smash`, so the output should be:

                    ```text
                    THE TRAINING YARD
                    The sergeant sets up a fresh dummy.
                    Attack? (jab, swing or smash)
                    The sergeant shakes his head. Try jab, swing or smash.
                    Attack? (jab, swing or smash)
                    You smash: 11 damage.
                    Dummy [#######---]
                    Attack? (jab, swing or smash)
                    You smash: 11 damage.
                    Dummy [####------]
                    Attack? (jab, swing or smash)
                    The sergeant shakes his head. Try jab, swing or smash.
                    Attack? (jab, swing or smash)
                    You smash: 11 damage.
                    Dummy [#---------]
                    Attack? (jab, swing or smash)
                    You smash: 11 damage.
                    Dummy [----------]
                    The dummy topples over after 4 turns!
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("THE TRAINING YARD");
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    int turns = 0;
                    while (straw > 0)
                    {
                        Console.WriteLine("Attack? (jab, swing or smash)");
                        string attack = Console.ReadLine() ?? "";
                        int damage = 0;
                        if (attack == "jab")
                        {
                            damage = 4;
                        }
                        else if (attack == "swing")
                        {
                            damage = 7;
                        }
                        else if (attack == "smash")
                        {
                            damage = 11;
                        }
                        turns++;
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.Write("Dummy [");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= straw)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write("-");
                            }
                        }
                        Console.WriteLine("]");
                    }
                    Console.WriteLine($"The dummy topples over after {turns} turns!");
                    """,
                Input = ["kick", "smash", "smash", "punch", "smash", "smash"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing or smash)\nThe sergeant shakes his head. Try jab, swing or smash.\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [#######---]\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [####------]\nAttack? (jab, swing or smash)\nThe sergeant shakes his head. Try jab, swing or smash.\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [#---------]\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [----------]\nThe dummy topples over after 4 turns!",
                MustContain = ["continue;"],
                Hint = "Add an else to the end of the attack chain: print the message, then continue. turns++ comes after the chain, so a skipped turn never reaches it.",
                Solution = """
                    Console.WriteLine("THE TRAINING YARD");
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    int turns = 0;
                    while (straw > 0)
                    {
                        Console.WriteLine("Attack? (jab, swing or smash)");
                        string attack = Console.ReadLine() ?? "";
                        int damage = 0;
                        if (attack == "jab")
                        {
                            damage = 4;
                        }
                        else if (attack == "swing")
                        {
                            damage = 7;
                        }
                        else if (attack == "smash")
                        {
                            damage = 11;
                        }
                        else
                        {
                            Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                            continue;
                        }
                        turns++;
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.Write("Dummy [");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= straw)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write("-");
                            }
                        }
                        Console.WriteLine("]");
                    }
                    Console.WriteLine($"The dummy topples over after {turns} turns!");
                    """,
            },
            new Exercise
            {
                Id = "1.5.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: quitting",
                Prompt = """
                    Let the player stop early. Add quit to the question, so it reads `Attack? (jab, swing, smash or quit)`. When the attack is `quit`, print `You lower your sword.` and leave the loop with break. After the loop, only say the dummy toppled if it really did: when its straw is 0 or less.

                    The check types `swing`, `jab`, `quit`, `smash`, `smash`, then `smash`, so the output should be:

                    ```text
                    THE TRAINING YARD
                    The sergeant sets up a fresh dummy.
                    Attack? (jab, swing, smash or quit)
                    You swing: 7 damage.
                    Dummy [########--]
                    Attack? (jab, swing, smash or quit)
                    You jab: 4 damage.
                    Dummy [#######---]
                    Attack? (jab, swing, smash or quit)
                    You lower your sword.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("THE TRAINING YARD");
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    int turns = 0;
                    while (straw > 0)
                    {
                        Console.WriteLine("Attack? (jab, swing or smash)");
                        string attack = Console.ReadLine() ?? "";
                        int damage = 0;
                        if (attack == "jab")
                        {
                            damage = 4;
                        }
                        else if (attack == "swing")
                        {
                            damage = 7;
                        }
                        else if (attack == "smash")
                        {
                            damage = 11;
                        }
                        else
                        {
                            Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                            continue;
                        }
                        turns++;
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.Write("Dummy [");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= straw)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write("-");
                            }
                        }
                        Console.WriteLine("]");
                    }
                    Console.WriteLine($"The dummy topples over after {turns} turns!");
                    """,
                Input = ["swing", "jab", "quit", "smash", "smash", "smash"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing, smash or quit)\nYou swing: 7 damage.\nDummy [########--]\nAttack? (jab, swing, smash or quit)\nYou jab: 4 damage.\nDummy [#######---]\nAttack? (jab, swing, smash or quit)\nYou lower your sword.",
                MustContain = ["break;"],
                Hint = "Check for quit straight after reading the attack, before the damage chain. After the loop, wrap the topple line in if (straw <= 0).",
                Solution = """
                    Console.WriteLine("THE TRAINING YARD");
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    int turns = 0;
                    while (straw > 0)
                    {
                        Console.WriteLine("Attack? (jab, swing, smash or quit)");
                        string attack = Console.ReadLine() ?? "";
                        if (attack == "quit")
                        {
                            Console.WriteLine("You lower your sword.");
                            break;
                        }
                        int damage = 0;
                        if (attack == "jab")
                        {
                            damage = 4;
                        }
                        else if (attack == "swing")
                        {
                            damage = 7;
                        }
                        else if (attack == "smash")
                        {
                            damage = 11;
                        }
                        else
                        {
                            Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                            continue;
                        }
                        turns++;
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.Write("Dummy [");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= straw)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write("-");
                            }
                        }
                        Console.WriteLine("]");
                    }
                    if (straw <= 0)
                    {
                        Console.WriteLine($"The dummy topples over after {turns} turns!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.5.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the report",
                Prompt = """
                    Keep a running total of the damage and the best hit, and print them at the end of the session, whether the dummy fell or you quit: `Total damage: 22. Best hit: 11.`

                    The check types `jab`, `smash`, `swing`, then `quit`, so the output should be:

                    ```text
                    THE TRAINING YARD
                    The sergeant sets up a fresh dummy.
                    Attack? (jab, swing, smash or quit)
                    You jab: 4 damage.
                    Dummy [#########-]
                    Attack? (jab, swing, smash or quit)
                    You smash: 11 damage.
                    Dummy [######----]
                    Attack? (jab, swing, smash or quit)
                    You swing: 7 damage.
                    Dummy [####------]
                    Attack? (jab, swing, smash or quit)
                    You lower your sword.
                    Total damage: 22. Best hit: 11.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("THE TRAINING YARD");
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    int turns = 0;
                    while (straw > 0)
                    {
                        Console.WriteLine("Attack? (jab, swing, smash or quit)");
                        string attack = Console.ReadLine() ?? "";
                        if (attack == "quit")
                        {
                            Console.WriteLine("You lower your sword.");
                            break;
                        }
                        int damage = 0;
                        if (attack == "jab")
                        {
                            damage = 4;
                        }
                        else if (attack == "swing")
                        {
                            damage = 7;
                        }
                        else if (attack == "smash")
                        {
                            damage = 11;
                        }
                        else
                        {
                            Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                            continue;
                        }
                        turns++;
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.Write("Dummy [");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= straw)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write("-");
                            }
                        }
                        Console.WriteLine("]");
                    }
                    if (straw <= 0)
                    {
                        Console.WriteLine($"The dummy topples over after {turns} turns!");
                    }
                    """,
                Input = ["jab", "smash", "swing", "quit"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing, smash or quit)\nYou jab: 4 damage.\nDummy [#########-]\nAttack? (jab, swing, smash or quit)\nYou smash: 11 damage.\nDummy [######----]\nAttack? (jab, swing, smash or quit)\nYou swing: 7 damage.\nDummy [####------]\nAttack? (jab, swing, smash or quit)\nYou lower your sword.\nTotal damage: 22. Best hit: 11.",
                MustContain = ["+="],
                MustNotContain = ["22"],
                Hint = "Two more variables before the loop, both starting at 0. Update them next to turns++, and print them after the topple check.",
                Solution = """
                    Console.WriteLine("THE TRAINING YARD");
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    int turns = 0;
                    int totalDamage = 0;
                    int bestHit = 0;
                    while (straw > 0)
                    {
                        Console.WriteLine("Attack? (jab, swing, smash or quit)");
                        string attack = Console.ReadLine() ?? "";
                        if (attack == "quit")
                        {
                            Console.WriteLine("You lower your sword.");
                            break;
                        }
                        int damage = 0;
                        if (attack == "jab")
                        {
                            damage = 4;
                        }
                        else if (attack == "swing")
                        {
                            damage = 7;
                        }
                        else if (attack == "smash")
                        {
                            damage = 11;
                        }
                        else
                        {
                            Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                            continue;
                        }
                        turns++;
                        straw -= damage;
                        totalDamage += damage;
                        if (damage > bestHit)
                        {
                            bestHit = damage;
                        }
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.Write("Dummy [");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= straw)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write("-");
                            }
                        }
                        Console.WriteLine("]");
                    }
                    if (straw <= 0)
                    {
                        Console.WriteLine($"The dummy topples over after {turns} turns!");
                    }
                    Console.WriteLine($"Total damage: {totalDamage}. Best hit: {bestHit}.");
                    """,
            },
            new Exercise
            {
                Id = "1.5.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: train again",
                Prompt = """
                    Finish the training yard. Wrap everything after the title in a do-while loop, so that after each report the sergeant asks `Train again? (yes or no)` and sets up a fresh dummy while the answer is `yes`. Each session needs its own straw, turns, total and best, so declare them inside the do-while's block. Count the sessions, and end with `Sessions: 2. The sergeant nods.`

                    The check types `smash`, `smash`, `smash`, `smash`, `yes`, `jab`, `quit`, then `no`, so the output should be:

                    ```text
                    THE TRAINING YARD
                    The sergeant sets up a fresh dummy.
                    Attack? (jab, swing, smash or quit)
                    You smash: 11 damage.
                    Dummy [#######---]
                    Attack? (jab, swing, smash or quit)
                    You smash: 11 damage.
                    Dummy [####------]
                    Attack? (jab, swing, smash or quit)
                    You smash: 11 damage.
                    Dummy [#---------]
                    Attack? (jab, swing, smash or quit)
                    You smash: 11 damage.
                    Dummy [----------]
                    The dummy topples over after 4 turns!
                    Total damage: 44. Best hit: 11.
                    Train again? (yes or no)
                    The sergeant sets up a fresh dummy.
                    Attack? (jab, swing, smash or quit)
                    You jab: 4 damage.
                    Dummy [#########-]
                    Attack? (jab, swing, smash or quit)
                    You lower your sword.
                    Total damage: 4. Best hit: 4.
                    Train again? (yes or no)
                    Sessions: 2. The sergeant nods.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("THE TRAINING YARD");
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    int turns = 0;
                    int totalDamage = 0;
                    int bestHit = 0;
                    while (straw > 0)
                    {
                        Console.WriteLine("Attack? (jab, swing, smash or quit)");
                        string attack = Console.ReadLine() ?? "";
                        if (attack == "quit")
                        {
                            Console.WriteLine("You lower your sword.");
                            break;
                        }
                        int damage = 0;
                        if (attack == "jab")
                        {
                            damage = 4;
                        }
                        else if (attack == "swing")
                        {
                            damage = 7;
                        }
                        else if (attack == "smash")
                        {
                            damage = 11;
                        }
                        else
                        {
                            Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                            continue;
                        }
                        turns++;
                        straw -= damage;
                        totalDamage += damage;
                        if (damage > bestHit)
                        {
                            bestHit = damage;
                        }
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.Write("Dummy [");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= straw)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write("-");
                            }
                        }
                        Console.WriteLine("]");
                    }
                    if (straw <= 0)
                    {
                        Console.WriteLine($"The dummy topples over after {turns} turns!");
                    }
                    Console.WriteLine($"Total damage: {totalDamage}. Best hit: {bestHit}.");
                    """,
                Input = ["smash", "smash", "smash", "smash", "yes", "jab", "quit", "no"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing, smash or quit)\nYou smash: 11 damage.\nDummy [#######---]\nAttack? (jab, swing, smash or quit)\nYou smash: 11 damage.\nDummy [####------]\nAttack? (jab, swing, smash or quit)\nYou smash: 11 damage.\nDummy [#---------]\nAttack? (jab, swing, smash or quit)\nYou smash: 11 damage.\nDummy [----------]\nThe dummy topples over after 4 turns!\nTotal damage: 44. Best hit: 11.\nTrain again? (yes or no)\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing, smash or quit)\nYou jab: 4 damage.\nDummy [#########-]\nAttack? (jab, swing, smash or quit)\nYou lower your sword.\nTotal damage: 4. Best hit: 4.\nTrain again? (yes or no)\nSessions: 2. The sergeant nods.",
                MustContain = ["do", "while ("],
                MustNotContain = ["Sessions: 2"],
                Hint = "Declare sessions and the answer before do. The do-while's block starts with sessions++ and the fresh dummy, holds the whole session, and ends by asking and reading the answer.",
                Solution = """
                    Console.WriteLine("THE TRAINING YARD");
                    int sessions = 0;
                    string again;
                    do
                    {
                        sessions++;
                        Console.WriteLine("The sergeant sets up a fresh dummy.");
                        int straw = 40;
                        int turns = 0;
                        int totalDamage = 0;
                        int bestHit = 0;
                        while (straw > 0)
                        {
                            Console.WriteLine("Attack? (jab, swing, smash or quit)");
                            string attack = Console.ReadLine() ?? "";
                            if (attack == "quit")
                            {
                                Console.WriteLine("You lower your sword.");
                                break;
                            }
                            int damage = 0;
                            if (attack == "jab")
                            {
                                damage = 4;
                            }
                            else if (attack == "swing")
                            {
                                damage = 7;
                            }
                            else if (attack == "smash")
                            {
                                damage = 11;
                            }
                            else
                            {
                                Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                                continue;
                            }
                            turns++;
                            straw -= damage;
                            totalDamage += damage;
                            if (damage > bestHit)
                            {
                                bestHit = damage;
                            }
                            Console.WriteLine($"You {attack}: {damage} damage.");
                            Console.Write("Dummy [");
                            for (int i = 1; i <= 10; i++)
                            {
                                if (i * 4 <= straw)
                                {
                                    Console.Write("#");
                                }
                                else
                                {
                                    Console.Write("-");
                                }
                            }
                            Console.WriteLine("]");
                        }
                        if (straw <= 0)
                        {
                            Console.WriteLine($"The dummy topples over after {turns} turns!");
                        }
                        Console.WriteLine($"Total damage: {totalDamage}. Best hit: {bestHit}.");
                        Console.WriteLine("Train again? (yes or no)");
                        again = Console.ReadLine() ?? "";
                    }
                    while (again == "yes");
                    Console.WriteLine($"Sessions: {sessions}. The sergeant nods.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.5.10.d1",
                Prompt = """
                    A fresh dummy has 40 straw, so its bar should be full, but this draws a dash at the end. Fix it so it prints:

                    ```text
                    Dummy [##########]
                    ```
                    """,
                BrokenCode = """
                    int straw = 40;
                    Console.Write("Dummy [");
                    for (int i = 1; i <= 10; i++)
                    {
                        if (i * 4 < straw)
                        {
                            Console.Write("#");
                        }
                        else
                        {
                            Console.Write("-");
                        }
                    }
                    Console.WriteLine("]");
                    """,
                ExpectedOutput = "Dummy [##########]",
                Hint = "Character 10 needs 10 × 4 = 40 straw, and there are exactly 40. Should exactly enough count?",
                Solution = """
                    int straw = 40;
                    Console.Write("Dummy [");
                    for (int i = 1; i <= 10; i++)
                    {
                        if (i * 4 <= straw)
                        {
                            Console.Write("#");
                        }
                        else
                        {
                            Console.Write("-");
                        }
                    }
                    Console.WriteLine("]");
                    """,
            },
            new DebugDrill
            {
                Id = "1.5.10.d2",
                Prompt = """
                    An unknown attack shouldn't use up a turn, but this program counts it anyway.

                    The check types `jab`, `kick`, then `jab`. Fix it so it prints:

                    ```text
                    You jab.
                    The sergeant shakes his head.
                    You jab.
                    Turns: 2
                    ```
                    """,
                BrokenCode = """
                    int turns = 0;
                    for (int line = 1; line <= 3; line++)
                    {
                        string attack = Console.ReadLine() ?? "";
                        turns++;
                        if (attack != "jab" && attack != "swing" && attack != "smash")
                        {
                            Console.WriteLine("The sergeant shakes his head.");
                            continue;
                        }
                        Console.WriteLine($"You {attack}.");
                    }
                    Console.WriteLine($"Turns: {turns}");
                    """,
                Input = ["jab", "kick", "jab"],
                ExpectedOutput = "You jab.\nThe sergeant shakes his head.\nYou jab.\nTurns: 2",
                Hint = "continue skips everything below it in the block. Where should turns++ be so a skipped turn never reaches it?",
                Solution = """
                    int turns = 0;
                    for (int line = 1; line <= 3; line++)
                    {
                        string attack = Console.ReadLine() ?? "";
                        if (attack != "jab" && attack != "swing" && attack != "smash")
                        {
                            Console.WriteLine("The sergeant shakes his head.");
                            continue;
                        }
                        turns++;
                        Console.WriteLine($"You {attack}.");
                    }
                    Console.WriteLine($"Turns: {turns}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does the project draw the bar first, on its own?",
                null,
                ["It has a rule that's easy to get wrong, so it's best tested where nothing else gets in the way", "Every program must start with a for loop", "The bar is the only part that needs a loop", "So the sergeant has something to say"],
                0,
                "Starting with the part you're least sure of, on its own, makes it quick to test and fix before anything depends on it."),
            new QuizQuestion(
                "Why does step 1 test the bar with 26 straw rather than 40?",
                null,
                ["26 needs both # and -, so a mistake in either part shows", "40 is too big for an int", "The dummy always starts at 26", "So the bar is shorter"],
                0,
                "With 40 the bar is all #, so a mistake in the dashes would go unnoticed. A test value should show every case."),
            new QuizQuestion(
                "An unknown attack shouldn't use up a turn. Which statement skips the rest of that turn?",
                null,
                ["continue", "break", "do", "else if"],
                0,
                "continue skips the rest of this iteration, including turns++, and goes on to ask for the next attack. break would end the whole session."),
            new QuizQuestion(
                "In step 8, why are straw, turns and the totals declared inside the do-while's block?",
                null,
                ["So each session starts with a fresh dummy and a fresh report", "Because variables can't be declared before a do-while loop", "So the program uses less memory", "So the report adds up every session together"],
                0,
                "Declared inside the block, they're made fresh for every session. Declared before the loop, the second dummy would start with the first one's straw."),
            new QuizQuestion(
                "Your program worked, then you changed one thing, and now it doesn't. Where do you look first?",
                null,
                ["At the change you just made", "At the first line of the program", "At the sample run", "Nowhere: start again from an empty file"],
                0,
                "If it worked before the change, the change is almost certainly where the mistake is. That's why small steps make mistakes easy to find."),
        ],
        RecapCards =
        [
            new RecapCard("1.5.10.c1", "How do you build a bigger program?", "One small step at a time, running it after each change, starting with the part you're least sure of."),
            new RecapCard("1.5.10.c2", "How do you draw a 10-character bar where each character stands for 4 points?", "Loop i from 1 to 10: write # if i * 4 is no more than the points left, and - otherwise."),
            new RecapCard("1.5.10.c3", "Why get one turn working before putting it in a loop?", "A loop around a broken turn just repeats the mistake. Once one turn works, repeating it is a small step."),
        ],
    };
}
