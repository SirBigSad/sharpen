namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.9, Methods: naming a piece of work, passing values in, handing answers back, and the shapes methods come in.</summary>
internal static class Unit_1_9
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhyMethodsExist(),
        DeclaringAndCallingMethods(),
        ParametersAndArguments(),
        ReturnValues(),
        VoidMethods(),
        Overloading(),
        OptionalAndNamedArguments(),
        ExpressionBodiedMethods(),
    ];

    private static LessonContent WhyMethodsExist() => new()
    {
        LessonId = "1.9.1",
        Concept = """
            A **method** is a named block of code that does one job. You write it once, and then run it whenever you need it by **calling** it by name.

            You've been calling methods since your first program. `Console.WriteLine`, `Console.ReadLine`, `Math.Max`, `int.Parse` and `ToUpper` are all methods. Someone wrote each of them once, and you've used them hundreds of times without ever seeing their code. Now you'll write your own.

            Think of a mage's spellbook. She doesn't work out how to make a fireball in the middle of every fight. The spell is written in the book once, under a name, and in battle she just says "Fireball". If she improves the spell, every fireball after that is better.

            **Why methods matter:**

            1. **No repetition.** Code copied into three places has to be fixed in three places, and one of them always gets forgotten. Programmers call the rule **DRY**: Don't Repeat Yourself.
            2. **Names explain.** `ShowStatus();` tells you what happens. Five `WriteLine` lines make you read them all to find out.
            3. **Big problems become small ones.** A fight is "describe the room, describe the enemy, show the choices". When each step is a method, the main code reads like the plan.
            4. **Fix it once, fixed everywhere.** When a method works, it works at every place that calls it.

            **Your first method:**

            ```
            ShowBanner();
            Console.WriteLine("You enter the forest.");
            ShowBanner();

            void ShowBanner()
            {
                Console.WriteLine("=================");
                Console.WriteLine("    EMBERFALL");
                Console.WriteLine("=================");
            }
            ```

            There are two parts to spot:

            - The **declaration**, at the bottom: `void ShowBanner()` followed by a block. That block is the method's **body**. `void` means the method doesn't hand a value back (lesson 1.9.5), and the empty brackets mean it needs nothing from you (lesson 1.9.3).
            - The **calls**, at the top: `ShowBanner();`. The name, a pair of brackets and a semicolon. When the program reaches a call, it jumps into the method, runs the whole body, and then comes back to the line after the call.

            **Declaring a method doesn't run it.** The body only runs when something calls the method, and it runs again on every call. A method nobody calls does nothing at all.

            **Where methods go.** In a program with top-level statements, write your statements first and your methods at the bottom, as above. The compiler finds a method wherever it is in the file, so a call above the declaration is fine.

            **Common errors:**

            - **CS0103: The name 'ShowBaner' does not exist in the current context**: the call doesn't match the method's name. Names are case-sensitive, so `showBanner()` doesn't match either.
            - **CS0201**: a method's name without brackets, like `ShowBanner;`. The name on its own doesn't run anything. A call needs `()`.
            - Warning **CS8321: The local function 'ShowBanner' is declared but never used**: you wrote a method and never called it.
            """,
        UnderTheHood = """
            When one method calls another, the program has to remember where to come back to. The runtime keeps track with the **call stack**. Each call adds a **stack frame** on top: a small block of memory holding that method's variables and the place to return to. When the method finishes, its frame is removed and the program carries on from the saved place. Lesson 1.10.3 looks at the call stack closely.

            A method's body is compiled **once**, however many times you call it. In the IL, each call is one small `call` instruction that names the method. Three calls to `ShowBanner` are three `call` instructions, not three copies of the banner code. That's DRY paying off in the compiled program too.

            The JIT (lesson 1.1.2) turns each method into machine code the first time it's called, and reuses that machine code on every call after. For very small methods, the JIT can go further and **inline** them: it copies the method's machine code straight into the caller, so there's no jump at all. That's why splitting code into small, well-named methods almost never makes a program slower.

            One more detail. Lesson 1.2.4 showed that top-level statements are wrapped in a hidden method called `<Main>$`. Methods you write among the top-level statements become **local functions** inside it: methods that live inside another method. They behave like the methods in this unit, and lesson 1.9.9 shows what else local functions can do.
            """,
        Examples =
        [
            new WorkedExample(
                "Write it once, call it twice",
                """
                ShowBanner();
                Console.WriteLine("You enter the forest.");
                ShowBanner();

                void ShowBanner()
                {
                    Console.WriteLine("=================");
                    Console.WriteLine("    EMBERFALL");
                    Console.WriteLine("=================");
                }
                """,
                """
                Follow the program as it runs:

                1. Line 1 calls `ShowBanner`. The program jumps down into the method and runs its three lines, printing the banner.
                2. The method's closing brace sends the program back to the line after the call, which prints `You enter the forest.`
                3. Line 3 calls `ShowBanner` again, so the banner prints a second time.
                4. After the second call, there are no more statements, so the program ends. It doesn't "fall into" the method at the bottom: a method only runs when it's called.

                Seven lines of output from one copy of the banner code. Try changing the `=` signs to `*` in the method: both banners change, because there's only one banner to change.
                """),
            new WorkedExample(
                "Change it in one place",
                """
                Console.WriteLine("Morning. You leave the inn.");
                DrawDivider();
                Console.WriteLine("Noon. You reach the old bridge.");
                DrawDivider();
                Console.WriteLine("Night. You make camp.");

                void DrawDivider()
                {
                    Console.WriteLine("~ ~ ~ ~ ~ ~ ~ ~");
                }
                """,
                """
                The divider is drawn twice, but written once.

                - Each `DrawDivider();` line jumps into the method, prints `~ ~ ~ ~ ~ ~ ~ ~`, and comes back.
                - The story lines in between are ordinary top-level statements, and they run in order as usual.

                Imagine the program had 40 dividers and you wanted a new style. Without the method, you'd edit 40 lines and probably miss one. With it, you edit one. Try `Console.WriteLine("-----");` in the method, run it, and watch every divider change.
                """),
            new WorkedExample(
                "Methods you already know",
                """
                int bestRoll = Math.Max(14, 22);
                string battleCry = "charge".ToUpper();
                Console.WriteLine($"{battleCry}! Best roll: {bestRoll}");
                """,
                """
                Every line here calls a method someone else wrote.

                - `Math.Max(14, 22)` calls the `Max` method in the `Math` class. You hand it two numbers, called **arguments**, and it hands back the bigger one, 22.
                - `"charge".ToUpper()` calls `ToUpper` on a string, which hands back `"CHARGE"`.
                - `Console.WriteLine(...)` calls `WriteLine`, which prints `CHARGE! Best roll: 22`.

                The methods you write in this unit can do all of that too. Lesson 1.9.3 shows how to give a method arguments, and lesson 1.9.4 shows how to hand a value back.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("A");
                SayB();
                Console.WriteLine("C");

                void SayB()
                {
                    Console.WriteLine("B");
                }
                """,
                "What does this print?",
                ["A, B and C on separate lines", "A and C, then B", "Only A and C", "B, then A and C"],
                0,
                "The call on line 2 jumps into SayB, prints B, and comes back to line 3. Where a method is declared doesn't decide when it runs: the call does."),
            new PredictQuestion(
                """
                Console.WriteLine("Start");
                Console.WriteLine("End");

                void Warn()
                {
                    Console.WriteLine("Danger!");
                }
                """,
                "What does this print?",
                ["Start, then End", "Start, Danger!, then End", "Start, End, then Danger!", "Nothing, because Warn has an error"],
                0,
                "Declaring a method doesn't run it, and nothing calls Warn. The compiler even warns you about that, with CS8321."),
            new PredictQuestion(
                """
                for (int i = 0; i < 3; i++)
                {
                    Cheer();
                }

                void Cheer()
                {
                    Console.Write("Huzzah! ");
                }
                """,
                "How many times is Huzzah! printed?",
                ["3", "1", "0", "4"],
                0,
                "The loop makes three passes, and each pass calls Cheer once. A method runs once per call."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Call it",
                Prompt = "The method `ShowBanner` is already written. Call it on the first line, so the program prints `*** EMBERFALL ***` and then `Welcome, traveller.`",
                StarterCode = """
                    // Call ShowBanner here.
                    Console.WriteLine("Welcome, traveller.");

                    void ShowBanner()
                    {
                        Console.WriteLine("*** EMBERFALL ***");
                    }
                    """,
                ExpectedOutput = "*** EMBERFALL ***\nWelcome, traveller.",
                MustContain = ["ShowBanner();"],
                Hint = "A call is the method's name, then brackets, then a semicolon.",
                Solution = """
                    ShowBanner();
                    Console.WriteLine("Welcome, traveller.");

                    void ShowBanner()
                    {
                        Console.WriteLine("*** EMBERFALL ***");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Your first method",
                Prompt = "Write a method called `Cheer` that prints `Huzzah!`. Then call it three times, so the program prints `Huzzah!` on three lines.",
                StarterCode = """
                    // Call Cheer three times here.

                    // Declare Cheer down here.
                    """,
                ExpectedOutput = "Huzzah!\nHuzzah!\nHuzzah!",
                MustContain = ["void Cheer()", "Cheer();"],
                Hint = "The declaration needs void, the name, empty brackets and a block with the WriteLine inside. Each call is the name, brackets and a semicolon.",
                Solution = """
                    Cheer();
                    Cheer();
                    Cheer();

                    void Cheer()
                    {
                        Console.WriteLine("Huzzah!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Don't repeat yourself",
                Prompt = "The same three lines appear twice. Move them into a method called `ShowStatus`, and call it twice so the output doesn't change.",
                StarterCode = """
                    Console.WriteLine("-- Ayla --");
                    Console.WriteLine("Health: 120");
                    Console.WriteLine("Mana: 40");
                    Console.WriteLine("A goblin blocks the path.");
                    Console.WriteLine("-- Ayla --");
                    Console.WriteLine("Health: 120");
                    Console.WriteLine("Mana: 40");
                    """,
                ExpectedOutput = "-- Ayla --\nHealth: 120\nMana: 40\nA goblin blocks the path.\n-- Ayla --\nHealth: 120\nMana: 40",
                MustContain = ["void ShowStatus()", "ShowStatus();"],
                Hint = "Put the three status lines inside the method's body. The goblin line stays where it is, between two calls.",
                Solution = """
                    ShowStatus();
                    Console.WriteLine("A goblin blocks the path.");
                    ShowStatus();

                    void ShowStatus()
                    {
                        Console.WriteLine("-- Ayla --");
                        Console.WriteLine("Health: 120");
                        Console.WriteLine("Mana: 40");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Call it from a loop",
                Prompt = "Use a `for` loop to call `Swing` four times. After the loop, the program already prints `The training dummy breaks.`",
                StarterCode = """
                    // Call Swing four times with a for loop.
                    Console.WriteLine("The training dummy breaks.");

                    void Swing()
                    {
                        Console.WriteLine("Swing!");
                    }
                    """,
                ExpectedOutput = "Swing!\nSwing!\nSwing!\nSwing!\nThe training dummy breaks.",
                MustContain = ["for (", "Swing();"],
                Hint = "The loop body is just the call. Count from 0 while the counter is below 4.",
                Solution = """
                    for (int i = 0; i < 4; i++)
                    {
                        Swing();
                    }
                    Console.WriteLine("The training dummy breaks.");

                    void Swing()
                    {
                        Console.WriteLine("Swing!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Read like a plan",
                Prompt = "Split this program into three methods: `DescribeRoom` (the first two lines), `DescribeEnemy` (the next two) and `ShowChoices` (the last one). The top of the program should be just the three calls, and the output mustn't change.",
                StarterCode = """
                    Console.WriteLine("You stand in a damp cellar.");
                    Console.WriteLine("Water drips from the ceiling.");
                    Console.WriteLine("A giant rat bares its teeth.");
                    Console.WriteLine("It looks hungry.");
                    Console.WriteLine("1) Attack  2) Defend  3) Flee");
                    """,
                ExpectedOutput = "You stand in a damp cellar.\nWater drips from the ceiling.\nA giant rat bares its teeth.\nIt looks hungry.\n1) Attack  2) Defend  3) Flee",
                MustContain = ["void DescribeRoom()", "void DescribeEnemy()", "void ShowChoices()", "DescribeRoom();", "DescribeEnemy();", "ShowChoices();"],
                Hint = "Write the three calls first, in order. Then give each method its lines, and check you haven't left any behind at the top.",
                Solution = """
                    DescribeRoom();
                    DescribeEnemy();
                    ShowChoices();

                    void DescribeRoom()
                    {
                        Console.WriteLine("You stand in a damp cellar.");
                        Console.WriteLine("Water drips from the ceiling.");
                    }

                    void DescribeEnemy()
                    {
                        Console.WriteLine("A giant rat bares its teeth.");
                        Console.WriteLine("It looks hungry.");
                    }

                    void ShowChoices()
                    {
                        Console.WriteLine("1) Attack  2) Defend  3) Flee");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Calls decide the order",
                Prompt = "The methods are declared in the right order, but they're called in the wrong one. Fix the calls so the day reads `Dawn breaks.`, then `The sun is high.`, then `Night falls.`",
                StarterCode = """
                    Nightfall();
                    Dawn();
                    Noon();

                    void Dawn()
                    {
                        Console.WriteLine("Dawn breaks.");
                    }

                    void Noon()
                    {
                        Console.WriteLine("The sun is high.");
                    }

                    void Nightfall()
                    {
                        Console.WriteLine("Night falls.");
                    }
                    """,
                ExpectedOutput = "Dawn breaks.\nThe sun is high.\nNight falls.",
                MustContain = ["Dawn();", "Noon();", "Nightfall();"],
                Hint = "Moving the method declarations around changes nothing. Only the order of the calls matters.",
                Solution = """
                    Dawn();
                    Noon();
                    Nightfall();

                    void Dawn()
                    {
                        Console.WriteLine("Dawn breaks.");
                    }

                    void Noon()
                    {
                        Console.WriteLine("The sun is high.");
                    }

                    void Nightfall()
                    {
                        Console.WriteLine("Night falls.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Three rounds",
                Prompt = "Write a method `GoblinAttacks` that prints `The goblin swings its club.` Then use a `for` loop to run three rounds: each round prints `Round 1` (with the real number) and then calls `GoblinAttacks`.",
                StarterCode = """
                    // For rounds 1 to 3: print the round, then call GoblinAttacks.
                    """,
                ExpectedOutput = "Round 1\nThe goblin swings its club.\nRound 2\nThe goblin swings its club.\nRound 3\nThe goblin swings its club.",
                MustContain = ["for (", "void GoblinAttacks()", "GoblinAttacks();"],
                MustNotContain = ["Round 1", "Round 2", "Round 3"],
                Hint = "Count from 1 to 3 inside the loop's brackets. The loop body has two statements: the WriteLine for the round, then the call.",
                Solution = """
                    for (int round = 1; round <= 3; round++)
                    {
                        Console.WriteLine($"Round {round}");
                        GoblinAttacks();
                    }

                    void GoblinAttacks()
                    {
                        Console.WriteLine("The goblin swings its club.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Spot the repetition",
                Prompt = "This shop screen is printed twice, and the divider line appears four times. Write two methods: `DrawDivider`, which prints the divider, and `ShowShop`, which prints the whole shop screen and calls `DrawDivider` for its two dividers. The top of the program becomes three lines, and the output mustn't change.",
                StarterCode = """
                    Console.WriteLine("~~~~~~~~~~~~~~~~");
                    Console.WriteLine("Bram's Forge");
                    Console.WriteLine("~~~~~~~~~~~~~~~~");
                    Console.WriteLine("Iron sword: 12 gold");
                    Console.WriteLine("Oak shield: 8 gold");
                    Console.WriteLine("You haggle, but Bram won't budge.");
                    Console.WriteLine("~~~~~~~~~~~~~~~~");
                    Console.WriteLine("Bram's Forge");
                    Console.WriteLine("~~~~~~~~~~~~~~~~");
                    Console.WriteLine("Iron sword: 12 gold");
                    Console.WriteLine("Oak shield: 8 gold");
                    """,
                ExpectedOutput = "~~~~~~~~~~~~~~~~\nBram's Forge\n~~~~~~~~~~~~~~~~\nIron sword: 12 gold\nOak shield: 8 gold\nYou haggle, but Bram won't budge.\n~~~~~~~~~~~~~~~~\nBram's Forge\n~~~~~~~~~~~~~~~~\nIron sword: 12 gold\nOak shield: 8 gold",
                MustContain = ["void DrawDivider()", "void ShowShop()", "DrawDivider();", "ShowShop();"],
                Hint = "A method can call another method. ShowShop's body is five lines: a divider call, the name, another divider call, and the two prices.",
                Solution = """
                    ShowShop();
                    Console.WriteLine("You haggle, but Bram won't budge.");
                    ShowShop();

                    void ShowShop()
                    {
                        DrawDivider();
                        Console.WriteLine("Bram's Forge");
                        DrawDivider();
                        Console.WriteLine("Iron sword: 12 gold");
                        Console.WriteLine("Oak shield: 8 gold");
                    }

                    void DrawDivider()
                    {
                        Console.WriteLine("~~~~~~~~~~~~~~~~");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.1.d1",
                Prompt = "Should print `You unroll the map.` and then `North: Ashen Hills. South: Saltmarsh.` The compiler says **CS0103: The name 'showMap' does not exist in the current context**.",
                BrokenCode = """
                    Console.WriteLine("You unroll the map.");
                    showMap();

                    void ShowMap()
                    {
                        Console.WriteLine("North: Ashen Hills. South: Saltmarsh.");
                    }
                    """,
                ExpectedOutput = "You unroll the map.\nNorth: Ashen Hills. South: Saltmarsh.",
                Hint = "Compare the call with the declaration letter by letter. C# cares about capital letters.",
                Solution = """
                    Console.WriteLine("You unroll the map.");
                    ShowMap();

                    void ShowMap()
                    {
                        Console.WriteLine("North: Ashen Hills. South: Saltmarsh.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.1.d2",
                Prompt = "Should print `Ding! Ding!` and then `The market is open.` The compiler says **CS0201: Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement**.",
                BrokenCode = """
                    RingBell;
                    Console.WriteLine("The market is open.");

                    void RingBell()
                    {
                        Console.WriteLine("Ding! Ding!");
                    }
                    """,
                ExpectedOutput = "Ding! Ding!\nThe market is open.",
                Hint = "The first line names the method, but doesn't call it. What does a call need after the name?",
                Solution = """
                    RingBell();
                    Console.WriteLine("The market is open.");

                    void RingBell()
                    {
                        Console.WriteLine("Ding! Ding!");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a method?",
                null,
                ["A named block of code that runs when it's called", "A variable that holds a number", "A comment that explains code", "A loop that runs exactly once"],
                0,
                "You declare it once, under a name, and run it by calling that name."),
            new QuizQuestion(
                "When does a method's body run?",
                null,
                ["Every time the method is called", "Once, when the program starts", "When the program reaches its declaration", "Only if it's declared above the call"],
                0,
                "Declaring a method doesn't run it. Each call runs the whole body once."),
            new QuizQuestion(
                "What does DRY mean, and why does it matter?",
                null,
                ["Don't Repeat Yourself: code that lives in one place only needs fixing in one place", "Do Run Yearly: run every program at least once a year", "Declare, Run, Yield: the three steps of every method", "Don't Return Yet: methods should never end early"],
                0,
                "Copies drift apart. Put repeated code in a method and call it instead."),
            new QuizQuestion(
                "Why doesn't this line compile?",
                "Greet;",
                ["A call needs brackets: Greet();", "Greet must be declared above this line", "Method names must be in capitals", "A method can't be called on its own line"],
                0,
                "A method's name on its own doesn't run it. That's CS0201."),
            new QuizQuestion(
                "In a program with top-level statements, where do methods usually go?",
                null,
                ["At the bottom, after the statements", "At the top, before any statement", "Inside the first loop", "In a comment"],
                0,
                "Statements first, then methods. The compiler finds methods wherever they are, so calls above them work."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.1.c1", "What is a method?", "A named block of code that does one job. Declare it once, then run it by calling its name with brackets: ShowBanner();"),
            new RecapCard("1.9.1.c2", "Does declaring a method run it?", "No. The body only runs when the method is called, and it runs again on every call."),
            new RecapCard("1.9.1.c3", "What does DRY mean?", "Don't Repeat Yourself. Put repeated code in one method, so a change or a fix happens in one place."),
            new RecapCard("1.9.1.c4", "What happens at a method call?", "The program jumps into the method, runs its body, then comes back to the line after the call."),
        ],
    };

    private static LessonContent DeclaringAndCallingMethods() => new()
    {
        LessonId = "1.9.2",
        Concept = """
            Every method declaration has the same four parts. Here's one you'll write properly in lesson 1.9.4:

            ```
            int CalculateDamage(int attack, int armour)
            {
                return Math.Max(attack - armour, 1);
            }
            ```

            1. The **return type**, `int`: the type of value the method hands back. `void` means it hands nothing back.
            2. The **name**, `CalculateDamage`.
            3. The **parameter list** in brackets: the values the method needs from its caller. Empty brackets `()` mean it needs none.
            4. The **body**, a block of statements in braces.

            The first line, with the return type, name and parameters, is called the method's **header**. The next three lessons fill in parameters and return types. This lesson is about the shape, the names, and what really happens when you call a method.

            **Naming methods.** Method names use **PascalCase**, like `ShowStatus` (lesson 1.2.7). Start with a verb that says what the method does: `ShowMap`, `RollDice`, `OpenChest`, `CalculateDamage`. A name like `DoStuff` or `Method1` makes every reader open the method to find out what it does, which is exactly what a name should save them from.

            **Calling a method** is its name, then brackets holding any arguments, then a semicolon when the call is a statement on its own: `ShowMap();`. When the call is reached, the caller pauses. The method runs from its first line to its last, and then the caller carries on from where it paused.

            Think of a quartermaster who sends a runner to the armoury. He waits while the runner goes, does the job and comes back, and then he carries on with his list. If the runner sends a second runner, the first one waits in the same way. Everyone returns to whoever sent them.

            **Methods calling methods.** Any method can call any other. That's how big jobs are built from small ones: `ShowShop` can call `DrawDivider`, which might call something else again.

            **Two kinds of call you already know:**

            - `Math.Max(3, 7)`: a method that belongs to a class, called through the class's name.
            - `name.ToUpper()`: a method called on a value. Unit 2.1 shows how values get methods of their own.

            **Methods in a class.** As well as at the bottom of a top-level file, methods can live in a class. You saw one in lesson 1.2.4:

            ```
            Banner.Show();

            static class Banner
            {
                public static void Show()
                {
                    Console.WriteLine("*** EMBERFALL ***");
                }
            }
            ```

            Code outside the class calls the method as `Banner.Show()`: class name, dot, method name. `public` lets code outside the class call it, and `static` means the method belongs to the class itself (unit 2.5 explains both). This is exactly how `Console.WriteLine` and `Math.Max` work: `Console` and `Math` are static classes full of public static methods. As before, classes go after the top-level statements, or it's **CS8803**.

            **Common errors:**

            - **CS0103**: the call's name doesn't match any method. Check the spelling and the capitals.
            - **CS0428: Cannot convert method group 'ToUpper' to non-delegate type 'string'. Did you intend to invoke the method?**: you used a method's name where a value was needed, but forgot the brackets, as in `string loud = name.ToUpper;`.
            - **CS0122: 'Banner.Show()' is inaccessible due to its protection level**: the method in a class isn't marked `public`.
            """,
        UnderTheHood = """
            **Why order in the file doesn't matter.** The compiler doesn't read your file once from top to bottom. It first collects every declaration it can see, and only then works out what each call refers to. By the time it meets `ShowMap();` on line 1, it already knows about `ShowMap` on line 20. Variables are different: they come into existence at their declaration, so using one on an earlier line is **CS0841**.

            **What a call compiles to.** In the IL, a call is a `call` instruction carrying a token that points at one exact method, such as `call void Banner::Show()`. The method's code exists once in the assembly. At run time, `call` saves the place to come back to and jumps to the method. When the method is done, its `ret` instruction jumps back.

            **The call stack.** Every call that hasn't finished yet has a stack frame on the call stack. When `ShowShop` calls `DrawDivider`, `DrawDivider`'s frame sits on top of `ShowShop`'s, which sits on top of the frame for your top-level code. `DrawDivider` finishes, its frame is removed, and `ShowShop` carries on underneath. That's why every method returns to exactly the place that called it.

            **Static methods in a class** are stored in the class's part of the assembly's metadata, under their own names. The methods at the bottom of a top-level file are stored too, but as local functions inside `<Main>$` (lesson 1.2.4), so the compiler gives them hidden names you can't type. That's one reason the methods in a class can be called from anywhere with `ClassName.Method()`, while the ones at the bottom of the file can only be called from within that file's top-level code.
            """,
        Examples =
        [
            new WorkedExample(
                "Following the flow",
                """
                Console.WriteLine("1. The day begins.");
                VisitMarket();
                Console.WriteLine("5. Back at the inn.");

                void VisitMarket()
                {
                    Console.WriteLine("2. You reach the market.");
                    VisitSmith();
                    Console.WriteLine("4. You leave the market.");
                }

                void VisitSmith()
                {
                    Console.WriteLine("3. The smith sharpens your blade.");
                }
                """,
                """
                The numbers in the output show the order things happen, and it isn't the order of the lines in the file.

                1. Line 1 prints step 1.
                2. Line 2 calls `VisitMarket`. The top-level code pauses here, and `VisitMarket` prints step 2.
                3. `VisitMarket` calls `VisitSmith`, so now `VisitMarket` pauses too. `VisitSmith` prints step 3 and ends.
                4. Back in `VisitMarket`, the line after the call prints step 4. Then `VisitMarket` ends.
                5. Back in the top-level code, line 3 prints step 5.

                Each method returned to whoever called it. Try calling `VisitSmith();` a second time inside `VisitMarket`, after step 4, and predict the output before you run it.
                """),
            new WorkedExample(
                "Methods in a class",
                """
                Banner.Show();
                Console.WriteLine("Choose your class.");
                Banner.Divider();

                static class Banner
                {
                    public static void Show()
                    {
                        Console.WriteLine("*** EMBERFALL ***");
                        Divider();
                    }

                    public static void Divider()
                    {
                        Console.WriteLine("-----------------");
                    }
                }
                """,
                """
                The two methods live inside the class `Banner`, which comes after the top-level statements.

                - From the top-level code, the calls need the class name: `Banner.Show()` and `Banner.Divider()`.
                - Inside the class, `Show` calls `Divider()` without the class name. Code inside a class can call its neighbours by name alone.
                - `public` on each method is what lets the top-level code reach in.

                The output is the title, a divider, `Choose your class.` and a second divider. Try deleting `public` from `Divider` and read the CS0122 error. `Show` can still call it, because `Show` is inside the class.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                OpenGate();
                Console.WriteLine("You ride through.");

                void OpenGate()
                {
                    Console.WriteLine("The guard waves.");
                    LowerBridge();
                    Console.WriteLine("The gate opens.");
                }

                void LowerBridge()
                {
                    Console.WriteLine("The bridge comes down.");
                }
                """,
                "What's the order of the output?",
                ["The guard waves, the bridge comes down, the gate opens, you ride through", "The guard waves, the gate opens, the bridge comes down, you ride through", "You ride through, the guard waves, the bridge comes down, the gate opens", "The guard waves, the bridge comes down, you ride through"],
                0,
                "OpenGate pauses while LowerBridge runs, then finishes its own last line. Only then does the top-level code carry on."),
            new PredictQuestion(
                """
                string name = "bram";
                string loud = name.ToUpper;
                Console.WriteLine(loud);
                """,
                "What happens?",
                ["Error CS0428, because ToUpper isn't called without brackets", "It prints BRAM", "It prints bram", "It prints ToUpper"],
                0,
                "Without brackets, name.ToUpper is the method itself, not its result. Add () to call it."),
            new PredictQuestion(
                """
                Bell.Ring();

                static class Bell
                {
                    static void Ring()
                    {
                        Console.WriteLine("Dong!");
                    }
                }
                """,
                "What happens?",
                ["Error CS0122, because Ring isn't public", "It prints Dong!", "Error CS0103, because Ring doesn't exist", "Nothing, because Ring is static"],
                0,
                "Members of a class are private unless you say otherwise, so only code inside Bell can call Ring."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Name it properly",
                Prompt = "This method works, but its name says nothing. Rename it `ShowInventory`, in the declaration and in the call. The output stays `Bag: 3 torches, 1 rope, 12 gold`.",
                StarterCode = """
                    stuff();

                    void stuff()
                    {
                        Console.WriteLine("Bag: 3 torches, 1 rope, 12 gold");
                    }
                    """,
                ExpectedOutput = "Bag: 3 torches, 1 rope, 12 gold",
                MustContain = ["void ShowInventory()", "ShowInventory();"],
                MustNotContain = ["stuff"],
                Hint = "The name appears in two places. Change both, using PascalCase.",
                Solution = """
                    ShowInventory();

                    void ShowInventory()
                    {
                        Console.WriteLine("Bag: 3 torches, 1 rope, 12 gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Open the gate",
                Prompt = "Write a method `OpenGate` that prints `The gate creaks open.` Call it between the two lines that are already there, so the output is `You reach the castle.`, `The gate creaks open.` and `You step inside.`",
                StarterCode = """
                    Console.WriteLine("You reach the castle.");
                    Console.WriteLine("You step inside.");
                    """,
                ExpectedOutput = "You reach the castle.\nThe gate creaks open.\nYou step inside.",
                MustContain = ["void OpenGate()", "OpenGate();"],
                Hint = "The call goes between the two WriteLine lines. The declaration goes at the bottom of the file.",
                Solution = """
                    Console.WriteLine("You reach the castle.");
                    OpenGate();
                    Console.WriteLine("You step inside.");

                    void OpenGate()
                    {
                        Console.WriteLine("The gate creaks open.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A method that calls a method",
                Prompt = "Write a method `ShowTitle` that calls `DrawLine`, prints `Sunken Crypt`, then calls `DrawLine` again. Call `ShowTitle` above the line that prints `Level 3 dungeon`.",
                StarterCode = """
                    // Call ShowTitle here.
                    Console.WriteLine("Level 3 dungeon");

                    void DrawLine()
                    {
                        Console.WriteLine("==========");
                    }
                    """,
                ExpectedOutput = "==========\nSunken Crypt\n==========\nLevel 3 dungeon",
                MustContain = ["void ShowTitle()", "DrawLine();", "ShowTitle();"],
                Hint = "ShowTitle's body has three lines: a call, a WriteLine, and the same call again.",
                Solution = """
                    ShowTitle();
                    Console.WriteLine("Level 3 dungeon");

                    void ShowTitle()
                    {
                        DrawLine();
                        Console.WriteLine("Sunken Crypt");
                        DrawLine();
                    }

                    void DrawLine()
                    {
                        Console.WriteLine("==========");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Call it, don't name it",
                Prompt = "The compiler says **CS0428: Cannot convert method group 'ToUpper' to non-delegate type 'string'**. Fix the call so the program prints `AYLA ATTACKS!`",
                StarterCode = """
                    string name = "ayla";
                    string loud = name.ToUpper;
                    Console.WriteLine($"{loud} ATTACKS!");
                    """,
                ExpectedOutput = "AYLA ATTACKS!",
                MustContain = ["ToUpper()"],
                MustNotContain = ["AYLA"],
                Hint = "Did you intend to invoke the method? A call always has brackets, even when there's nothing inside them.",
                Solution = """
                    string name = "ayla";
                    string loud = name.ToUpper();
                    Console.WriteLine($"{loud} ATTACKS!");
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Move it into a class",
                Prompt = "Move `Welcome` into a static class called `Tavern`, as `public static void Welcome()`, and call it as `Tavern.Welcome();`. The output stays `Welcome to the Gilded Flagon!`",
                StarterCode = """
                    Welcome();

                    void Welcome()
                    {
                        Console.WriteLine("Welcome to the Gilded Flagon!");
                    }
                    """,
                ExpectedOutput = "Welcome to the Gilded Flagon!",
                MustContain = ["static class Tavern", "public static void Welcome()", "Tavern.Welcome();"],
                Hint = "The class goes after the top-level statements, with the method inside its braces. Look at the Banner example.",
                Solution = """
                    Tavern.Welcome();

                    static class Tavern
                    {
                        public static void Welcome()
                        {
                            Console.WriteLine("Welcome to the Gilded Flagon!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Neighbours in a class",
                Prompt = "Add a method `public static void Menu()` to `Tavern`. It calls `Welcome`, then prints `1) Room  2) Stew  3) Leave`. Call `Tavern.Menu();` from the top of the program.",
                StarterCode = """
                    // Call Tavern.Menu() here.

                    static class Tavern
                    {
                        public static void Welcome()
                        {
                            Console.WriteLine("Welcome to the Gilded Flagon!");
                        }
                    }
                    """,
                ExpectedOutput = "Welcome to the Gilded Flagon!\n1) Room  2) Stew  3) Leave",
                MustContain = ["public static void Menu()", "Tavern.Menu();"],
                Hint = "Inside the class, Menu can call Welcome() by name alone. Outside it, the call needs the class name in front.",
                Solution = """
                    Tavern.Menu();

                    static class Tavern
                    {
                        public static void Welcome()
                        {
                            Console.WriteLine("Welcome to the Gilded Flagon!");
                        }

                        public static void Menu()
                        {
                            Welcome();
                            Console.WriteLine("1) Room  2) Stew  3) Leave");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Calls inside calls",
                Prompt = """
                    Write three methods so the program prints exactly this, with the spaces at the start of the lines:

                    ```
                    Enter the crypt
                      The ghoul attacks
                        You dodge
                      The ghoul falls
                    Leave the crypt
                    ```

                    `ExploreCrypt` prints the first and last lines and calls `FightGhoul` between them. `FightGhoul` prints the second and fourth lines and calls `Dodge` between them. `Dodge` prints the middle line. The top of the program is one call: `ExploreCrypt();`
                    """,
                StarterCode = """
                    ExploreCrypt();

                    // Write ExploreCrypt, FightGhoul and Dodge here.
                    """,
                ExpectedOutput = "Enter the crypt\n  The ghoul attacks\n    You dodge\n  The ghoul falls\nLeave the crypt",
                MustContain = ["void ExploreCrypt()", "void FightGhoul()", "void Dodge()", "FightGhoul();", "Dodge();"],
                Hint = "Each method has the same shape: print, call the next method down, print. Dodge is the only one that just prints.",
                Solution = """
                    ExploreCrypt();

                    void ExploreCrypt()
                    {
                        Console.WriteLine("Enter the crypt");
                        FightGhoul();
                        Console.WriteLine("Leave the crypt");
                    }

                    void FightGhoul()
                    {
                        Console.WriteLine("  The ghoul attacks");
                        Dodge();
                        Console.WriteLine("  The ghoul falls");
                    }

                    void Dodge()
                    {
                        Console.WriteLine("    You dodge");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Three broken calls",
                Prompt = "Each of the three calls at the top has a different mistake. Fix them all, so the program prints `Welcome to the Adventurers' Guild.`, `Rule 1: No duels in the hall.` and `Your rank: Copper`. Don't move any code into or out of the class.",
                StarterCode = """
                    Guild.Welcome();
                    ShowRules;
                    showRank();

                    void ShowRules()
                    {
                        Console.WriteLine("Rule 1: No duels in the hall.");
                    }

                    void ShowRank()
                    {
                        Console.WriteLine("Your rank: Copper");
                    }

                    static class Guild
                    {
                        static void Welcome()
                        {
                            Console.WriteLine("Welcome to the Adventurers' Guild.");
                        }
                    }
                    """,
                ExpectedOutput = "Welcome to the Adventurers' Guild.\nRule 1: No duels in the hall.\nYour rank: Copper",
                MustContain = ["Guild.Welcome();", "static class Guild"],
                Hint = "Read the errors one at a time: one call is missing its brackets, one has the wrong capital letter, and one method can't be reached from outside its class.",
                Solution = """
                    Guild.Welcome();
                    ShowRules();
                    ShowRank();

                    void ShowRules()
                    {
                        Console.WriteLine("Rule 1: No duels in the hall.");
                    }

                    void ShowRank()
                    {
                        Console.WriteLine("Your rank: Copper");
                    }

                    static class Guild
                    {
                        public static void Welcome()
                        {
                            Console.WriteLine("Welcome to the Adventurers' Guild.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.2.d1",
                Prompt = "Should print `Your sword is as good as new.` The compiler says **CS0122: 'Forge.Repair()' is inaccessible due to its protection level**.",
                BrokenCode = """
                    Forge.Repair();

                    static class Forge
                    {
                        static void Repair()
                        {
                            Console.WriteLine("Your sword is as good as new.");
                        }
                    }
                    """,
                ExpectedOutput = "Your sword is as good as new.",
                Hint = "The method is hidden inside its class. Which word lets code outside the class call it?",
                Solution = """
                    Forge.Repair();

                    static class Forge
                    {
                        public static void Repair()
                        {
                            Console.WriteLine("Your sword is as good as new.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.2.d2",
                Prompt = "Should print `You walk into the woods.`, `Bandits leap out!` and `You draw your sword.` Only the first and last lines appear, and the compiler warns **CS8321: The local function 'Ambush' is declared but never used**.",
                BrokenCode = """
                    Console.WriteLine("You walk into the woods.");
                    Console.WriteLine("You draw your sword.");

                    void Ambush()
                    {
                        Console.WriteLine("Bandits leap out!");
                    }
                    """,
                ExpectedOutput = "You walk into the woods.\nBandits leap out!\nYou draw your sword.",
                Hint = "Writing a method doesn't run it. Where should the ambush happen?",
                Solution = """
                    Console.WriteLine("You walk into the woods.");
                    Ambush();
                    Console.WriteLine("You draw your sword.");

                    void Ambush()
                    {
                        Console.WriteLine("Bandits leap out!");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which is the best name for a method that shows the hero's stats?",
                null,
                ["ShowStats", "stats", "DoThing", "show_stats"],
                0,
                "PascalCase, starting with a verb that says what the method does."),
            new QuizQuestion(
                "How does top-level code call the public static method `Show` in a class called `Banner`?",
                null,
                ["Banner.Show();", "Show();", "Banner.Show;", "Show.Banner();"],
                0,
                "Class name, dot, method name, brackets. Inside the class, Show(); on its own would work."),
            new QuizQuestion(
                "Why can you call a method on a line above its declaration?",
                null,
                ["The compiler collects every declaration before it works out what the calls mean", "Methods run before the top-level statements", "The compiler moves calls to the bottom", "You can't: it's CS0841"],
                0,
                "Order matters for variables, but not for method declarations."),
            new QuizQuestion(
                "What does CS0428 usually mean?",
                null,
                ["A method's name was used as a value without the brackets that call it", "The method has no body", "The method's name is misspelled", "The method is private"],
                0,
                "name.ToUpper is the method itself. name.ToUpper() is its result."),
            new QuizQuestion(
                "A method's header is…",
                null,
                ["Its first line: the return type, name and parameter list", "The comment above it", "The first statement in its body", "The line that calls it"],
                0,
                "The header says what goes in and what comes out. The body says how."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.2.c1", "What are the four parts of a method declaration?", "A return type (void for none), a name, a parameter list in brackets, and a body in braces."),
            new RecapCard("1.9.2.c2", "How should methods be named?", "PascalCase, starting with a verb that says what they do: ShowStats, RollDice, OpenChest."),
            new RecapCard("1.9.2.c3", "How do you call a static method in a class?", "Class name, dot, method name, brackets: Banner.Show(); It must be public to be called from outside the class (otherwise CS0122)."),
            new RecapCard("1.9.2.c4", "What happens when a method calls another method?", "The caller pauses while the other method runs to its end, then carries on from the line after the call."),
        ],
    };

    private static LessonContent ParametersAndArguments() => new()
    {
        LessonId = "1.9.3",
        Concept = """
            A method that always does exactly the same thing is useful, but limited. `ShowBanner` can only show one banner. Most methods need some information from whoever calls them: which hero to greet, how much to heal, which room to describe.

            A **parameter** is a variable in the method's header that receives a value from the caller. An **argument** is the value the caller passes in.

            ```
            Heal(25);

            void Heal(int amount)
            {
                Console.WriteLine($"You heal {amount} health.");
            }
            ```

            Here `amount` is the parameter and `25` is the argument. When the call runs, `amount` starts life holding 25. Call `Heal(40)` and the same code heals 40.

            Think of an order form at the smithy. The form has blanks: "item" and "metal". The form is the same for everyone, but each customer fills in the blanks with their own values. The parameters are the blanks, and the arguments are what each customer writes in them.

            **The rules:**

            1. **Each parameter has a type and a name.** Separate several with commas: `void ShowHero(string name, int level)`. Parameter names use **camelCase**, like other variables.
            2. **Arguments are matched by position.** The first argument goes to the first parameter, the second to the second, and so on. The names of any variables you pass don't matter: `ShowHero(heroName, heroLevel)` works fine.
            3. **The number must match.** Too few arguments is **CS7036: There is no argument given that corresponds to the required parameter**. Too many is **CS1501: No overload for method 'ShowHero' takes 3 arguments**.
            4. **Each argument must fit its parameter's type.** `ShowHero(5, "Ayla")` is **CS1503: Argument 1: cannot convert from 'int' to 'string'**. Implicit conversions are fine, so an int argument can go to a double parameter (lesson 1.5.1).
            5. **Arguments are worked out before the call.** In `Heal(10 + bonus)`, the sum is calculated first, and the method only ever sees the result.
            6. **A parameter is a copy.** For the types you know so far, the method gets a copy of the argument's value. Changing the parameter inside the method changes the copy, never the caller's variable. Lesson 1.9.11 shows `ref`, which changes that.

            **Pass in what a method needs.** Methods written at the bottom of a top-level file can sometimes reach the program's own variables directly (lessons 1.9.9 and 1.9.10 explain when). Don't lean on that. A method that gets everything through its parameters says in its header what it needs, and it works the same wherever it's called from.

            **Common errors:**

            - **CS7036**: an argument is missing.
            - **CS1501**: there are too many arguments.
            - **CS1503**: an argument is the wrong type, often because two arguments are in the wrong order, or because a number is still text from `ReadLine`.
            """,
        UnderTheHood = """
            Parameters live in the method's stack frame, next to its local variables. To make a call, the caller works out each argument, from left to right, and puts the values where the method expects them. The method then reads them with IL instructions such as `ldarg.0` and `ldarg.1`, "load argument 0" and "load argument 1", while its local variables use `ldloc`. Apart from the instruction that loads them, parameters and locals are much the same thing.

            **Pass by value** is the C# default. The value's bits are copied into the parameter's slot, and that slot belongs to the method alone. That's why `count = 0;` inside a method can't touch the caller's variable: it writes to a different place in memory.

            Strings are a little different underneath. A string variable holds a reference to text stored elsewhere (unit 2.1 covers references), so the copy is a copy of that reference. But strings can't be changed in place (lesson 1.3.8), so a method can't alter the caller's text through it. Giving the parameter new text just points the copy somewhere else.

            Checking the arguments is the compiler's job, not the runtime's. Before it writes the `call` instruction, it compares the count and the types of your arguments with the method's parameters, and inserts any conversions, such as int to double. When nothing fits, you get CS7036, CS1501 or CS1503, and the program never runs.

            Parameter names are stored in the assembly too. They don't affect how a call works, but they're what makes named arguments possible, which you'll meet in lesson 1.9.7.
            """,
        Examples =
        [
            new WorkedExample(
                "One method, many heroes",
                """
                ShowHero("Ayla", 3);
                ShowHero("Bram", 5);
                ShowHero("Cole", 1);

                void ShowHero(string name, int level)
                {
                    Console.WriteLine($"{name} is level {level}.");
                }
                """,
                """
                `ShowHero` has two parameters, a string and an int.

                - The first call puts `"Ayla"` in `name` and `3` in `level`, and prints `Ayla is level 3.`
                - The second call runs the same code with `"Bram"` and `5`.
                - The third runs it with `"Cole"` and `1`.

                One method, three different results, because each call fills in the blanks differently. Try swapping the arguments in the first call to `ShowHero(3, "Ayla")` and read the CS1503 error: the first argument must be a string.
                """),
            new WorkedExample(
                "A copy, not the original",
                """
                int potions = 3;
                DrinkAll(potions);
                Console.WriteLine($"After the call: {potions}");

                void DrinkAll(int count)
                {
                    count = 0;
                    Console.WriteLine($"Inside the method: {count}");
                }
                """,
                """
                This prints `Inside the method: 0` and then `After the call: 3`.

                1. The call copies the value of `potions`, 3, into the parameter `count`.
                2. `count = 0;` changes the copy. The method prints it: 0.
                3. Back at the top, `potions` was never touched, so it still holds 3.

                That's pass by value. It's a safety feature: calling a method can't quietly change your variables. Lesson 1.9.4 shows the usual way to get a result out of a method: hand it back with `return`.
                """),
            new WorkedExample(
                "Arguments are worked out first",
                """
                int strength = 12;
                int bonus = 4;
                ShowDamage(strength * 2 + bonus);
                ShowDamage(Math.Max(strength, 15));

                void ShowDamage(int damage)
                {
                    Console.WriteLine($"You hit for {damage}.");
                }
                """,
                """
                An argument can be any expression of the right type.

                - `strength * 2 + bonus` is worked out before the call: 12 × 2 + 4 is 28, so `damage` starts as 28.
                - `Math.Max(strength, 15)` is a call inside a call. The inner one runs first and gives 15, and that becomes the argument.

                The method never knows how its argument was made. It just receives a number. Try passing `bonus - strength` and predict the output first.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Describe("orcs", 7);

                void Describe(int count, string foe)
                {
                    Console.WriteLine($"{count} {foe} block the road.");
                }
                """,
                "What happens?",
                ["Error CS1503, because the arguments are in the wrong order for their types", "It prints 7 orcs block the road.", "It prints orcs 7 block the road.", "The compiler swaps the arguments to fit"],
                0,
                "Arguments are matched by position. \"orcs\" lands in the int parameter, which can't hold text."),
            new PredictQuestion(
                """
                int gold = 10;
                AddGold(gold, 5);
                Console.WriteLine(gold);

                void AddGold(int purse, int amount)
                {
                    purse += amount;
                }
                """,
                "What does this print?",
                ["10", "15", "5", "An error, because purse isn't gold"],
                0,
                "purse is a copy of gold. Adding to the copy leaves gold at 10."),
            new PredictQuestion(
                """
                int level = 2;
                int damage = 9;
                Show(damage, level);

                void Show(int level, int damage)
                {
                    Console.WriteLine($"Level {level}, damage {damage}");
                }
                """,
                "What does this print?",
                ["Level 9, damage 2", "Level 2, damage 9", "An error, because the names clash", "Level 2, damage 2"],
                0,
                "Matching is by position, not by name. The first argument, damage (9), goes into the first parameter, which happens to be called level. The parameters are new variables that just share the names."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Greet each hero",
                Prompt = "Write `void Greet(string name)`, which prints `Welcome, Ayla!` with the real name. Call it three times, for `Ayla`, `Bram` and `Cole`.",
                StarterCode = """
                    // Call Greet three times here.

                    // Write void Greet(string name) down here.
                    """,
                ExpectedOutput = "Welcome, Ayla!\nWelcome, Bram!\nWelcome, Cole!",
                MustContain = ["void Greet(string name)", "Greet(\"Cole\")"],
                MustNotContain = ["Welcome, Ayla", "Welcome, Bram", "Welcome, Cole"],
                Hint = "Inside the method, put the parameter in a hole in an interpolated string. Each call passes one name, in quotes.",
                Solution = """
                    Greet("Ayla");
                    Greet("Bram");
                    Greet("Cole");

                    void Greet(string name)
                    {
                        Console.WriteLine($"Welcome, {name}!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Two parameters",
                Prompt = "The calls are written. Write the method `ShowHealth`, which takes a string and an int, so the program prints `Ayla: 120 HP` and `Wolf: 45 HP`.",
                StarterCode = """
                    ShowHealth("Ayla", 120);
                    ShowHealth("Wolf", 45);

                    // Write ShowHealth here.
                    """,
                ExpectedOutput = "Ayla: 120 HP\nWolf: 45 HP",
                MustContain = ["void ShowHealth(string "],
                MustNotContain = ["Ayla:", "Wolf:"],
                Hint = "The header needs two parameters, separated by a comma, in the same order as the arguments: the name first, then the health.",
                Solution = """
                    ShowHealth("Ayla", 120);
                    ShowHealth("Wolf", 45);

                    void ShowHealth(string name, int health)
                    {
                        Console.WriteLine($"{name}: {health} HP");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e3",
                Tier = ExerciseTier.Core,
                Title = "The missing argument",
                Prompt = "The compiler says **CS7036**: there's no argument for the required parameter `price`. The helm costs 15 gold. Fix the call so the program prints `Iron helm: 15 gold`.",
                StarterCode = """
                    ShowItem("Iron helm");

                    void ShowItem(string item, int price)
                    {
                        Console.WriteLine($"{item}: {price} gold");
                    }
                    """,
                ExpectedOutput = "Iron helm: 15 gold",
                Hint = "The method takes two arguments, a name and then a price. The call only passes one.",
                Solution = """
                    ShowItem("Iron helm", 15);

                    void ShowItem(string item, int price)
                    {
                        Console.WriteLine($"{item}: {price} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Healing",
                Prompt = "Write `void Heal(int health, int amount)`, which prints `Healed to 85.` using `health + amount`. Call it as `Heal(60, 25)` and then `Heal(90, 10)`.",
                StarterCode = """
                    // Call Heal twice here.

                    // Write Heal down here.
                    """,
                ExpectedOutput = "Healed to 85.\nHealed to 100.",
                MustContain = ["void Heal(int health, int amount)", "Heal(60, 25)", "Heal(90, 10)"],
                MustNotContain = ["85", "100"],
                Hint = "A hole in an interpolated string can hold a whole calculation, not just a name.",
                Solution = """
                    Heal(60, 25);
                    Heal(90, 10);

                    void Heal(int health, int amount)
                    {
                        Console.WriteLine($"Healed to {health + amount}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The health formula",
                Prompt = "In Emberfall, a hero's maximum health is `60 + level × 14 + vigour × 10`. Write `void ShowMaxHealth(string name, int level, int vigour)`, which prints `Ayla: 142 health` with the real numbers. The calls are already there.",
                StarterCode = """
                    ShowMaxHealth("Ayla", 3, 4);
                    ShowMaxHealth("Bram", 5, 7);
                    ShowMaxHealth("Cole", 1, 2);

                    // Write ShowMaxHealth here.
                    """,
                ExpectedOutput = "Ayla: 142 health\nBram: 200 health\nCole: 94 health",
                MustContain = ["void ShowMaxHealth(string name, int level, int vigour)"],
                MustNotContain = ["142", "200", "94"],
                Hint = "Work out the health into a local variable first, then print it. Multiplication happens before addition, so no brackets are needed.",
                Solution = """
                    ShowMaxHealth("Ayla", 3, 4);
                    ShowMaxHealth("Bram", 5, 7);
                    ShowMaxHealth("Cole", 1, 2);

                    void ShowMaxHealth(string name, int level, int vigour)
                    {
                        int maxHealth = 60 + level * 14 + vigour * 10;
                        Console.WriteLine($"{name}: {maxHealth} health");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Draw any line",
                Prompt = "Write `void DrawLine(char symbol, int length)`, which uses a `for` loop to print `symbol` `length` times on one line, then ends the line. The calls should print 12 `=` signs, then `Inventory`, then 12 `-` signs.",
                StarterCode = """
                    DrawLine('=', 12);
                    Console.WriteLine("Inventory");
                    DrawLine('-', 12);

                    // Write DrawLine here.
                    """,
                ExpectedOutput = "============\nInventory\n------------",
                MustContain = ["void DrawLine(char symbol, int length)", "for ("],
                MustNotContain = ["====", "----"],
                Hint = "Inside the loop, Write prints the symbol without ending the line. After the loop, a WriteLine with nothing in its brackets ends it.",
                Solution = """
                    DrawLine('=', 12);
                    Console.WriteLine("Inventory");
                    DrawLine('-', 12);

                    void DrawLine(char symbol, int length)
                    {
                        for (int i = 0; i < length; i++)
                        {
                            Console.Write(symbol);
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Text in, number needed",
                Prompt = "The compiler says **CS1503: Argument 1: cannot convert from 'string' to 'int'**. `ReadLine` gives text, but `ShowRank` needs a number. Convert the text in the call, so that when the check types `12` the program prints `Level 12: Veteran`.",
                StarterCode = """
                    string text = Console.ReadLine() ?? "";
                    ShowRank(text);

                    void ShowRank(int level)
                    {
                        string rank = level >= 10 ? "Veteran" : "Recruit";
                        Console.WriteLine($"Level {level}: {rank}");
                    }
                    """,
                Input = ["12"],
                ExpectedOutput = "Level 12: Veteran",
                MustContain = ["int.Parse(", "ShowRank("],
                MustNotContain = ["12"],
                Hint = "An argument can be any expression of the right type, including a call. int.Parse turns text into an int (lesson 1.5.3).",
                Solution = """
                    string text = Console.ReadLine() ?? "";
                    ShowRank(int.Parse(text));

                    void ShowRank(int level)
                    {
                        string rank = level >= 10 ? "Veteran" : "Recruit";
                        Console.WriteLine($"Level {level}: {rank}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The blow and the armour",
                Prompt = """
                    Write `void ShowHit(string attacker, int attack, int armour)`. It works out the damage as `Math.Max(attack - armour, 1)`, and the amount the armour turned as `attack - damage`. Then it prints one line like this:

                    ```
                    Grek swings for 20. Your coat turns 6 of the blow. You take 14.
                    ```

                    When the armour turns nothing, the middle sentence is `Nothing turns the blow.` instead. The three calls are already written.
                    """,
                StarterCode = """
                    ShowHit("Grek", 20, 6);
                    ShowHit("Rat", 5, 8);
                    ShowHit("Ogre", 12, 0);

                    // Write ShowHit here.
                    """,
                ExpectedOutput = "Grek swings for 20. Your coat turns 6 of the blow. You take 14.\nRat swings for 5. Your coat turns 4 of the blow. You take 1.\nOgre swings for 12. Nothing turns the blow. You take 12.",
                MustContain = ["void ShowHit(string attacker, int attack, int armour)", "Math.Max("],
                MustNotContain = ["14", "You take 1."],
                Hint = "Use two local variables, damage and turned. Pick the middle sentence with the conditional operator ?: or an if, then build the line with interpolation.",
                Solution = """
                    ShowHit("Grek", 20, 6);
                    ShowHit("Rat", 5, 8);
                    ShowHit("Ogre", 12, 0);

                    void ShowHit(string attacker, int attack, int armour)
                    {
                        int damage = Math.Max(attack - armour, 1);
                        int turned = attack - damage;
                        string armourLine = turned > 0 ? $"Your coat turns {turned} of the blow." : "Nothing turns the blow.";
                        Console.WriteLine($"{attacker} swings for {attack}. {armourLine} You take {damage}.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.3.d1",
                Prompt = "Should print `Loot: wolf pelt x3`. The compiler says **CS1503**: cannot convert from 'int' to 'string'.",
                BrokenCode = """
                    ShowLoot(3, "wolf pelt");

                    void ShowLoot(string item, int count)
                    {
                        Console.WriteLine($"Loot: {item} x{count}");
                    }
                    """,
                ExpectedOutput = "Loot: wolf pelt x3",
                Hint = "Compare the order of the arguments with the order of the parameters.",
                Solution = """
                    ShowLoot("wolf pelt", 3);

                    void ShowLoot(string item, int count)
                    {
                        Console.WriteLine($"Loot: {item} x{count}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.3.d2",
                Prompt = "Should print `Hail, Ayla the Brave!` The compiler says **CS1501: No overload for method 'ShowGreeting' takes 2 arguments**. The call is right: fix the method.",
                BrokenCode = """
                    ShowGreeting("Ayla", "the Brave");

                    void ShowGreeting(string name)
                    {
                        Console.WriteLine($"Hail, {name}!");
                    }
                    """,
                ExpectedOutput = "Hail, Ayla the Brave!",
                Hint = "The call passes two strings, but the method only has room for one. Add a second parameter and use it in the message.",
                Solution = """
                    ShowGreeting("Ayla", "the Brave");

                    void ShowGreeting(string name, string title)
                    {
                        Console.WriteLine($"Hail, {name} {title}!");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In `void Heal(int amount)` and the call `Heal(25)`, which is the parameter and which is the argument?",
                null,
                ["amount is the parameter, 25 is the argument", "25 is the parameter, amount is the argument", "Both are arguments", "Both are parameters"],
                0,
                "The parameter is the blank in the header. The argument is the value the call fills it with."),
            new QuizQuestion(
                "How are arguments matched to parameters?",
                null,
                ["By position: first to first, second to second", "By name: each argument's variable name must match a parameter", "By type: the compiler finds the parameter with the same type", "Alphabetically"],
                0,
                "Position decides. That's why swapped arguments of different types give CS1503."),
            new QuizQuestion(
                "What does this print?",
                "string name = \"ayla\";\nShout(name);\nConsole.WriteLine(name);\n\nvoid Shout(string text)\n{\n    text = text.ToUpper();\n}",
                ["ayla", "AYLA", "An error, because text isn't name", "Nothing"],
                0,
                "text is a copy. Giving it new text inside the method leaves name as it was."),
            new QuizQuestion(
                "A method takes a name and a level. Which error does `ShowHero(\"Ayla\")` give?",
                null,
                ["CS7036: there's no argument for the required parameter", "CS1501: too many arguments", "CS0103: the name doesn't exist", "None: level is 0"],
                0,
                "Every parameter without a default value (lesson 1.9.7) needs an argument."),
            new QuizQuestion(
                "Can you pass an int argument to a double parameter?",
                null,
                ["Yes: an int converts to a double implicitly", "No, it's CS1503", "Only with a cast", "Only if the int is 0"],
                0,
                "The usual implicit conversions apply to arguments. A double to an int parameter would need a cast."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.3.c1", "Parameter or argument?", "A parameter is the variable in the method's header (int amount). An argument is the value passed in the call (Heal(25))."),
            new RecapCard("1.9.3.c2", "How are arguments matched to parameters?", "By position, and each must convert to its parameter's type. The names of the variables you pass don't matter."),
            new RecapCard("1.9.3.c3", "Does changing a parameter change the caller's variable?", "No. For ints, doubles, bools and strings, the method gets a copy of the value."),
            new RecapCard("1.9.3.c4", "CS7036, CS1501 and CS1503?", "Too few arguments, too many arguments, and an argument of the wrong type."),
        ],
    };

    private static LessonContent ReturnValues() => new()
    {
        LessonId = "1.9.4",
        Concept = """
            Parameters carry values **into** a method. A **return value** carries one back **out**. You've used them all along: `Math.Max(14, 22)` hands back 22, and `"run".ToUpper()` hands back `"RUN"`.

            To write a method that hands back a value, put the value's type in front of the name instead of `void`, and use a **return statement**:

            ```
            int CalculateDamage(int attack, int armour)
            {
                return Math.Max(attack - armour, 1);
            }
            ```

            The call then **stands for** the value it returns. You can store it, print it, do maths with it, test it in an `if`, or pass it straight to another method:

            ```
            int hit = CalculateDamage(20, 6);
            Console.WriteLine(CalculateDamage(20, 6) * 2);
            if (CalculateDamage(5, 8) == 1) { ... }
            ```

            Think of an alchemist. You hand over the ingredients (the arguments), she works behind the counter (the body), and she hands you back a potion (the return value). What you do with the potion is up to you: drink it now, save it, or sell it.

            **The rules:**

            1. **`return` ends the method at once.** Nothing after it runs, even if it's inside a loop. That makes it a clean way out of nested loops (lesson 1.8.7).
            2. **Every path must return.** If there's any way to reach the end of the method without a `return`, it's **CS0161: not all code paths return a value**.
            3. **`return;` on its own isn't enough.** A method with a return type must return a value: **CS0126: An object of a type convertible to 'int' is required**.
            4. **The value must fit the return type.** Returning text from an `int` method is **CS0029: Cannot implicitly convert type 'string' to 'int'**. Implicit conversions work as usual, so an `int` can be returned from a `double` method.
            5. **One value per call.** A method returns a single value. Unit 1.14 shows tuples, which bundle several values into one.

            **Questions return bools.** A method that answers yes or no returns a `bool`, and its name reads like a question: `IsAlive`, `HasKey`, `CanAfford`. Return the comparison itself; there's no need for `if` and `return true`:

            ```
            bool CanAfford(int gold, int price)
            {
                return gold >= price;
            }
            ```

            **Return, don't print.** A method that prints its answer can only ever print it. A method that returns its answer lets the caller print it, store it, compare it or add it up. Keep calculations in methods that return, and do the printing in one place.

            **Ignoring a return value** is allowed: `CalculateDamage(20, 6);` on its own compiles, and the answer is thrown away. That's almost always a bug. If you call a method for its answer, use the answer.

            **Common errors:**

            - **CS0161**: some path reaches the end of the method without a `return`.
            - **CS0126**: `return;` with no value in a method that has a return type.
            - **CS0029**: the returned value doesn't match the return type.
            - Warning **CS0162: Unreachable code detected**: lines after a `return` that can never run.
            """,
        UnderTheHood = """
            In the IL, a method returns a value by leaving it on the **evaluation stack**, IL's scratch space for working values, and running the `ret` instruction. When the method returns, the value is waiting on the caller's evaluation stack, ready to be stored, printed or used in a calculation. When the JIT turns this into machine code, a small value like an int usually travels back in one of the processor's registers, which is about as fast as anything can be.

            **How the compiler finds CS0161.** The compiler runs **flow analysis** over every method: it follows each possible path through the code and asks whether the end of the method can be reached. If it can, a path is missing its `return`.

            The flow analysis doesn't work out the values of your variables. It only knows constants. So this is still CS0161:

            ```
            string Sign(int n)
            {
                if (n >= 0)
                {
                    return "plus";
                }
                if (n < 0)
                {
                    return "minus";
                }
            }
            ```

            You can see that one of the two conditions is always true, but the compiler treats each `if` as "might be true, might be false", so as far as it knows, both could be skipped. Make the last case unconditional (drop the second `if`, or use `else`) and the error goes away.

            Constants are different. After `while (true)` with no `break`, the compiler knows the end is unreachable, so a method can end with such a loop and no final `return`.

            **Ignored values.** When you call a method that returns something and don't use the result, the compiler adds a `pop` instruction after the call to throw the value away. It costs almost nothing, but it's a sign that something may be wrong.
            """,
        Examples =
        [
            new WorkedExample(
                "Calculate, then use",
                """
                int hit = CalculateDamage(20, 6);
                Console.WriteLine($"You take {hit} damage.");

                int twoBlows = CalculateDamage(20, 6) + CalculateDamage(5, 8);
                Console.WriteLine($"Two blows: {twoBlows}");

                if (CalculateDamage(12, 0) > 10)
                {
                    Console.WriteLine("A heavy blow!");
                }

                int CalculateDamage(int attack, int armour)
                {
                    return Math.Max(attack - armour, 1);
                }
                """,
                """
                One method, used three different ways.

                1. `CalculateDamage(20, 6)` returns 14, which is stored in `hit` and printed: `You take 14 damage.`
                2. Two calls in one expression: 14 + 1 is 15. The second blow does 1, because `Math.Max` never lets damage drop below 1.
                3. A call inside an `if`: 12 > 10 is true, so `A heavy blow!` prints.

                The method doesn't know or care what happens to its answer. Try printing `CalculateDamage(3, 50)` and predict the result first.
                """),
            new WorkedExample(
                "Returning early",
                """
                Console.WriteLine(DescribeHealth(120, 120));
                Console.WriteLine(DescribeHealth(25, 120));
                Console.WriteLine(DescribeHealth(90, 120));
                Console.WriteLine(DescribeHealth(0, 120));

                string DescribeHealth(int health, int maxHealth)
                {
                    if (health <= 0)
                    {
                        return "fallen";
                    }
                    if (health * 4 < maxHealth)
                    {
                        return "badly wounded";
                    }
                    if (health < maxHealth)
                    {
                        return "wounded";
                    }
                    return "unhurt";
                }
                """,
                """
                These are guard clauses (lesson 1.7.8), and now `return` hands back a value as it leaves.

                - 120 of 120: no `if` matches, so the last line returns `unhurt`.
                - 25 of 120: 25 × 4 is 100, which is below 120, so it returns `badly wounded`. The third check never runs.
                - 90 of 120: 360 isn't below 120, but 90 is below 120, so `wounded`.
                - 0 of 120: the first check returns `fallen` straight away.

                The last `return` has no `if` around it. That's what guarantees every path returns, so there's no CS0161. Delete it and read the error.
                """),
            new WorkedExample(
                "Leaving nested loops with return",
                """
                string map = "..#." + ".#.$" + "....";
                Console.WriteLine(FindTreasure(map, 4));
                Console.WriteLine(FindTreasure("........", 4));

                string FindTreasure(string grid, int width)
                {
                    for (int row = 0; row < grid.Length / width; row++)
                    {
                        for (int col = 0; col < width; col++)
                        {
                            if (grid[row * width + col] == '$')
                            {
                                return $"Treasure at row {row}, column {col}.";
                            }
                        }
                    }
                    return "No treasure here.";
                }
                """,
                """
                Lesson 1.8.7 searched a grid like this with a flag or a `goto`. A method is cleaner.

                1. The map is a 12-character string, read as 3 rows of 4.
                2. The loops visit each square. At row 1, column 3, they find `$`.
                3. `return` ends the whole method on the spot, from inside both loops, and hands back `Treasure at row 1, column 3.`
                4. The second map has no `$`, so both loops finish and the last line returns `No treasure here.`

                No flag, no `goto`, and the search has a name. Try moving the `$` in the map and run it again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Twice(Twice(3)));

                int Twice(int n)
                {
                    return n * 2;
                }
                """,
                "What does this print?",
                ["12", "6", "3", "An error, because a call can't be an argument"],
                0,
                "The inner call runs first and returns 6. That 6 becomes the argument of the outer call, which returns 12."),
            new PredictQuestion(
                """
                Console.WriteLine(Check(5));

                string Check(int n)
                {
                    if (n > 3)
                    {
                        return "big";
                    }
                    Console.WriteLine("checking...");
                    return "small";
                }
                """,
                "What does this print?",
                ["big", "checking..., then big", "big, then small", "small"],
                0,
                "5 > 3, so the first return runs and the method ends there. The lines after it never run for this call."),
            new PredictQuestion(
                """
                int gold = 10;
                AddTax(gold);
                Console.WriteLine(gold);

                int AddTax(int amount)
                {
                    return amount + 2;
                }
                """,
                "What does this print?",
                ["10", "12", "An error, because the return value must be used", "2"],
                0,
                "AddTax returns 12, but nobody stores it, so it's thrown away. gold was never changed. To keep the answer, write gold = AddTax(gold);"),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Return, don't print",
                Prompt = "Finish `CriticalHit` so it returns double the damage it's given. The calls print the results: `18` and then `30`.",
                StarterCode = """
                    Console.WriteLine(CriticalHit(9));
                    Console.WriteLine(CriticalHit(15));

                    int CriticalHit(int damage)
                    {
                        // Return double the damage.
                    }
                    """,
                ExpectedOutput = "18\n30",
                MustContain = ["int CriticalHit(int damage)", "return "],
                MustNotContain = ["18", "30", "Console.WriteLine(damage"],
                Hint = "One line: return, then the calculation, then a semicolon. The method doesn't print anything itself.",
                Solution = """
                    Console.WriteLine(CriticalHit(9));
                    Console.WriteLine(CriticalHit(15));

                    int CriticalHit(int damage)
                    {
                        return damage * 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Store the answer",
                Prompt = "Each pelt sells for 3 gold. Write `int GoldForPelts(int count)`, which returns the price. Store `GoldForPelts(pelts)` in a variable called `earned`, then print `You sell 7 pelts for 21 gold.` using your variables.",
                StarterCode = """
                    int pelts = 7;
                    // Store GoldForPelts(pelts) in earned, then print the sentence.

                    // Write GoldForPelts here.
                    """,
                ExpectedOutput = "You sell 7 pelts for 21 gold.",
                MustContain = ["int GoldForPelts(int count)", "earned = GoldForPelts(pelts);", "return "],
                MustNotContain = ["21", "7 pelts"],
                Hint = "The method's body is a single return. Then put both variables in holes in the sentence.",
                Solution = """
                    int pelts = 7;
                    int earned = GoldForPelts(pelts);
                    Console.WriteLine($"You sell {pelts} pelts for {earned} gold.");

                    int GoldForPelts(int count)
                    {
                        return count * 3;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Return the answer directly",
                Prompt = "`IsAlive` works, but it takes nine lines to say something simple. Rewrite its body as a single `return` of the comparison itself, with no `if`, `true` or `false`. The output stays `True`, `False`, `False`.",
                StarterCode = """
                    Console.WriteLine(IsAlive(12));
                    Console.WriteLine(IsAlive(0));
                    Console.WriteLine(IsAlive(-5));

                    bool IsAlive(int health)
                    {
                        if (health > 0)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    """,
                ExpectedOutput = "True\nFalse\nFalse",
                MustContain = ["bool IsAlive(int health)", "return "],
                MustNotContain = ["if", "true", "false"],
                Hint = "A comparison is already a bool: true or false. Return the comparison itself.",
                Solution = """
                    Console.WriteLine(IsAlive(12));
                    Console.WriteLine(IsAlive(0));
                    Console.WriteLine(IsAlive(-5));

                    bool IsAlive(int health)
                    {
                        return health > 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Every path returns",
                Prompt = "The compiler says **CS0161: not all code paths return a value**. A score below 50 should return `Fail`. Fix the method so the program prints `Pass` and then `Fail`.",
                StarterCode = """
                    Console.WriteLine(Grade(85));
                    Console.WriteLine(Grade(40));

                    string Grade(int score)
                    {
                        if (score >= 50)
                        {
                            return "Pass";
                        }
                    }
                    """,
                ExpectedOutput = "Pass\nFail",
                Hint = "What does the method return when the if is false? Add a return for that path, after the if.",
                Solution = """
                    Console.WriteLine(Grade(85));
                    Console.WriteLine(Grade(40));

                    string Grade(int score)
                    {
                        if (score >= 50)
                        {
                            return "Pass";
                        }
                        return "Fail";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Spend and return",
                Prompt = """
                    A method can't change the caller's variable (lesson 1.9.3), but it can return the new value for the caller to store.

                    Write `int Buy(int purse, string item, int price)`. If the purse holds less than the price, it prints `Can't afford the lantern.` (with the real item) and returns the purse unchanged. Otherwise it prints `Bought the torch.` and returns the purse minus the price. The top of the program is already written.
                    """,
                StarterCode = """
                    int gold = 20;
                    gold = Buy(gold, "torch", 3);
                    gold = Buy(gold, "rope", 5);
                    gold = Buy(gold, "lantern", 15);
                    Console.WriteLine($"Gold left: {gold}");

                    // Write Buy here.
                    """,
                ExpectedOutput = "Bought the torch.\nBought the rope.\nCan't afford the lantern.\nGold left: 12",
                MustContain = ["int Buy(int purse, string item, int price)", "gold = Buy("],
                MustNotContain = ["12", "17"],
                Hint = "Handle the can't-afford case first, as a guard clause that prints and hands back the purse untouched. The last line hands back what's left after paying.",
                Solution = """
                    int gold = 20;
                    gold = Buy(gold, "torch", 3);
                    gold = Buy(gold, "rope", 5);
                    gold = Buy(gold, "lantern", 15);
                    Console.WriteLine($"Gold left: {gold}");

                    int Buy(int purse, string item, int price)
                    {
                        if (purse < price)
                        {
                            Console.WriteLine($"Can't afford the {item}.");
                            return purse;
                        }
                        Console.WriteLine($"Bought the {item}.");
                        return purse - price;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "XP to the next level",
                Prompt = "Reaching level 2 takes 165 XP, and each level after that needs 10% more, rounded down: `needed = needed * 11 / 10`. Write `int XpToNext(int level)`, which starts `needed` at 165, raises it once for each level above 1 with a loop, and returns it. The program should print `Level 1: 165 XP`, `Level 2: 181 XP` and `Level 5: 239 XP`.",
                StarterCode = """
                    Console.WriteLine($"Level 1: {XpToNext(1)} XP");
                    Console.WriteLine($"Level 2: {XpToNext(2)} XP");
                    Console.WriteLine($"Level 5: {XpToNext(5)} XP");

                    int XpToNext(int level)
                    {
                        int needed = 165;
                        // Raise needed once for each level above 1, then return it.
                    }
                    """,
                ExpectedOutput = "Level 1: 165 XP\nLevel 2: 181 XP\nLevel 5: 239 XP",
                MustContain = ["int XpToNext(int level)", "return needed;"],
                MustNotContain = ["181", "239"],
                Hint = "A for loop that counts from 1 while the counter is below level makes level - 1 passes. Each pass raises needed. The return goes after the loop.",
                Solution = """
                    Console.WriteLine($"Level 1: {XpToNext(1)} XP");
                    Console.WriteLine($"Level 2: {XpToNext(2)} XP");
                    Console.WriteLine($"Level 5: {XpToNext(5)} XP");

                    int XpToNext(int level)
                    {
                        int needed = 165;
                        for (int current = 1; current < level; current++)
                        {
                            needed = needed * 11 / 10;
                        }
                        return needed;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Return from inside a loop",
                Prompt = "Write `int PositionOf(string word, char letter)`. It loops over the word and returns the index of the first matching letter as soon as it finds one. If the loop finishes without a match, it returns `-1`. The program should print `2`, `-1` and `0`.",
                StarterCode = """
                    Console.WriteLine(PositionOf("EMBER", 'B'));
                    Console.WriteLine(PositionOf("EMBER", 'Z'));
                    Console.WriteLine(PositionOf("EMBER", 'E'));

                    // Write PositionOf here.
                    """,
                ExpectedOutput = "2\n-1\n0",
                MustContain = ["int PositionOf(string word, char letter)", "return -1;"],
                MustNotContain = ["IndexOf"],
                Hint = "Compare each character with letter. The moment one matches, return its index: that ends the method at once. The -1 is for when no character matched, so it goes after the loop.",
                Solution = """
                    Console.WriteLine(PositionOf("EMBER", 'B'));
                    Console.WriteLine(PositionOf("EMBER", 'Z'));
                    Console.WriteLine(PositionOf("EMBER", 'E'));

                    int PositionOf(string word, char letter)
                    {
                        for (int i = 0; i < word.Length; i++)
                        {
                            if (word[i] == letter)
                            {
                                return i;
                            }
                        }
                        return -1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Item budgets",
                Prompt = """
                    In Emberfall, an item's stat budget is `level × rarity × slot weight`, rounded down. A level 15 rare staff has 15 × 1.8 × 1.6 = 43.2, so 43. The budget is split between two stats: the main stat gets 60%, rounded down, and the second stat gets the rest.

                    `ShowItem` is written. Write the two methods it uses:

                    - `int ItemBudget(int level, double rarity, double slotWeight)` returns the budget. Cast the result with `(int)` to round it down.
                    - `int MainStat(int budget)` returns `budget * 6 / 10`.
                    """,
                StarterCode = """
                    ShowItem("Rare staff", 15, 1.8, 1.6);
                    ShowItem("Epic chestplate", 20, 2.4, 1.2);
                    ShowItem("Common helm", 10, 1.0, 1.0);

                    void ShowItem(string name, int level, double rarity, double slotWeight)
                    {
                        int budget = ItemBudget(level, rarity, slotWeight);
                        int mainStat = MainStat(budget);
                        Console.WriteLine($"{name}: budget {budget}, main stat {mainStat}, second stat {budget - mainStat}");
                    }

                    // Write ItemBudget and MainStat here.
                    """,
                ExpectedOutput = "Rare staff: budget 43, main stat 25, second stat 18\nEpic chestplate: budget 57, main stat 34, second stat 23\nCommon helm: budget 10, main stat 6, second stat 4",
                MustContain = ["int ItemBudget(int level, double rarity, double slotWeight)", "int MainStat(int budget)", "(int)"],
                MustNotContain = ["43", "57", "25", "34"],
                Hint = "Put brackets around the whole product before casting it. Without them, the cast only applies to level.",
                Solution = """
                    ShowItem("Rare staff", 15, 1.8, 1.6);
                    ShowItem("Epic chestplate", 20, 2.4, 1.2);
                    ShowItem("Common helm", 10, 1.0, 1.0);

                    void ShowItem(string name, int level, double rarity, double slotWeight)
                    {
                        int budget = ItemBudget(level, rarity, slotWeight);
                        int mainStat = MainStat(budget);
                        Console.WriteLine($"{name}: budget {budget}, main stat {mainStat}, second stat {budget - mainStat}");
                    }

                    int ItemBudget(int level, double rarity, double slotWeight)
                    {
                        return (int)(level * rarity * slotWeight);
                    }

                    int MainStat(int budget)
                    {
                        return budget * 6 / 10;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.4.d1",
                Prompt = "Should print `5`, half the price. The compiler says **CS0126: An object of a type convertible to 'int' is required**.",
                BrokenCode = """
                    Console.WriteLine(Refund(10));

                    int Refund(int price)
                    {
                        int refund = price / 2;
                        return;
                    }
                    """,
                ExpectedOutput = "5",
                Hint = "The method promises an int, but its return statement doesn't say which int.",
                Solution = """
                    Console.WriteLine(Refund(10));

                    int Refund(int price)
                    {
                        int refund = price / 2;
                        return refund;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.4.d2",
                Prompt = "Should print `Health: 65`, but it prints `Health: 40`. `Heal` works. The call throws its answer away.",
                BrokenCode = """
                    int health = 40;
                    Heal(health, 25);
                    Console.WriteLine($"Health: {health}");

                    int Heal(int current, int amount)
                    {
                        return current + amount;
                    }
                    """,
                ExpectedOutput = "Health: 65",
                Hint = "Heal returns the new health. Store it back in health.",
                Solution = """
                    int health = 40;
                    health = Heal(health, 25);
                    Console.WriteLine($"Health: {health}");

                    int Heal(int current, int amount)
                    {
                        return current + amount;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.4.d3",
                Prompt = "Should print `Rank: Veteran`. The compiler says **CS0029: Cannot implicitly convert type 'string' to 'int'**, twice.",
                BrokenCode = """
                    Console.WriteLine($"Rank: {RankFor(12)}");

                    int RankFor(int level)
                    {
                        if (level >= 10)
                        {
                            return "Veteran";
                        }
                        return "Recruit";
                    }
                    """,
                ExpectedOutput = "Rank: Veteran",
                Hint = "The returns are right. The header promises the wrong type.",
                Solution = """
                    Console.WriteLine($"Rank: {RankFor(12)}");

                    string RankFor(int level)
                    {
                        if (level >= 10)
                        {
                            return "Veteran";
                        }
                        return "Recruit";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `return` do inside a method?",
                null,
                ["Ends the method and hands a value back to the caller", "Prints the value", "Starts the method again", "Saves the value for the next call"],
                0,
                "The method stops at once, and the call stands for the returned value."),
            new QuizQuestion(
                "What does CS0161 mean?",
                null,
                ["Some path through the method reaches the end without returning a value", "The return type is misspelled", "The method is never called", "A return statement has no value"],
                0,
                "Every way through a method with a return type must end in a return."),
            new QuizQuestion(
                "Why is this still CS0161?",
                "string Sign(int n)\n{\n    if (n >= 0)\n    {\n        return \"plus\";\n    }\n    if (n < 0)\n    {\n        return \"minus\";\n    }\n}",
                ["The compiler doesn't work out that the two conditions cover every value", "A method can't have two returns", "Strings can't be returned", "n could be null"],
                0,
                "Flow analysis treats each condition as might-be-false. Make the last return unconditional."),
            new QuizQuestion(
                "What happens to the value when you write `CalculateDamage(20, 6);` on its own line?",
                null,
                ["It's thrown away, and the code compiles", "It's an error: CS0201", "It's printed", "It's stored for the next call"],
                0,
                "Calls are allowed as statements, so it compiles, but an unused answer is usually a bug."),
            new QuizQuestion(
                "Which return type suits a method called `CanAfford`?",
                null,
                ["bool", "int", "string", "void"],
                0,
                "A name that asks a yes-or-no question should return a bool."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.4.c1", "How does a method hand a value back?", "Put its type before the name (int, string, bool) and use return with a value. The call then stands for that value."),
            new RecapCard("1.9.4.c2", "What happens when return runs?", "The method ends at once, even from inside a loop, and the caller carries on with the value."),
            new RecapCard("1.9.4.c3", "What does CS0161 mean?", "Not all code paths return a value: some way through the method reaches the end without a return."),
            new RecapCard("1.9.4.c4", "Why prefer returning a value to printing it?", "The caller can store, compare, add up or print a returned value. A printed one can only be read."),
        ],
    };

    private static LessonContent VoidMethods() => new()
    {
        LessonId = "1.9.5",
        Concept = """
            Some methods answer a question: how much damage, how much gold, is the hero alive? Others just get a job done: show the map, print the shop, ring the bell. The second kind has nothing to hand back, so its return type is **`void`**, which means "no value".

            ```
            void ShowMap()
            {
                Console.WriteLine("North: Ashen Hills");
                Console.WriteLine("South: Saltmarsh");
            }
            ```

            You've written void methods since lesson 1.9.1. This lesson is about using them well, and about where they fit beside the methods that return values.

            **Commands and queries.** A useful way to sort methods:

            - A **command** does something: prints, saves, changes something. It's usually `void`, and its name is an order: `ShowMap`, `RingBell`, `SaveGame`.
            - A **query** answers something and changes nothing. It returns a value, and its name describes the answer: `CalculateDamage`, `IsAlive`, `GoldForPelts`.

            Try to make each method one or the other. A method that both works something out and prints it can't be reused when you need the number without the printing. Split it: a query that returns the number, and a command that shows it.

            Think of the hands at an inn. Some you send on errands: "Light the fires." They go, they do it, and nothing comes back to you. Others you ask: "How many rooms are free?" They count, and they come back with a number. You'd never expect a number from the errand, and you'd be surprised if counting the rooms set the place on fire.

            **The rules:**

            1. **A void method ends at its closing brace,** or earlier at `return;`.
            2. **`return;` with no value leaves early.** It's the guard clause from lesson 1.7.8, now inside your own method: deal with the problem case, `return;`, and let the rest of the method handle the normal case without an `else`.
            3. **A void method's return can't carry a value.** `return 5;` in a void method is **CS0127: Since 'X' returns void, a return keyword must not be followed by an object expression**.
            4. **A void call has no value to use.** It can only be a statement on its own. `int gold = ShowMap();` is **CS0029: Cannot implicitly convert type 'void' to 'int'**, and `var result = ShowMap();` is **CS0815: Cannot assign void to an implicitly-typed variable**.

            **Common errors:**

            - **CS0127**: a void method's `return` has a value after it.
            - **CS0029** or **CS0815**: a void call used as if it gave back a value.
            - **CS0161** in reverse: if you meant to return a value, the return type shouldn't be `void`.
            """,
        UnderTheHood = """
            `void` is a real type in .NET, called `System.Void`, but it's a type with no values at all. It exists so that metadata can say "this method returns nothing". You can't declare a variable of type void, because there would be nothing to store in it.

            In the IL, a void method ends with `ret`, just like any other method, but it leaves nothing on the evaluation stack for the caller. That's why a void call can't be stored or printed: when it returns, there's no value anywhere to pick up.

            A `return;` in the middle of a void method compiles either to a `ret` of its own or to a jump to the one at the end. Either way, leaving early costs nothing.

            Compare this with calling a method that **does** return a value and ignoring the result. There, the value is pushed onto the evaluation stack and the compiler adds a `pop` instruction to throw it away. A void method never produces the value in the first place.

            **Command and query separation** is an old design idea, named by Bertrand Meyer in the 1980s. It isn't enforced by the compiler. It's a habit that makes programs easier to reason about: queries can be called as often as you like, in any order, without changing anything, so you only have to think hard about the commands.
            """,
        Examples =
        [
            new WorkedExample(
                "A query and a command together",
                """
                int hit = CalculateDamage(18, 5);
                ShowHit("Ayla", hit);
                ShowHit("The wolf", CalculateDamage(9, 7));

                int CalculateDamage(int attack, int armour)
                {
                    return Math.Max(attack - armour, 1);
                }

                void ShowHit(string attacker, int damage)
                {
                    Console.WriteLine($"{attacker} strikes for {damage}!");
                }
                """,
                """
                Each method has one job.

                - `CalculateDamage` is a query. It works out a number and returns it. It never prints.
                - `ShowHit` is a command. It prints a line and returns nothing, so its return type is `void`.

                The first call stores the damage, 13, and then shows it. The second passes the query's answer, 2, straight into the command. Because the maths isn't tangled up with the printing, you could use `CalculateDamage` anywhere: in an `if`, in a total, or in a test.

                Try `int x = ShowHit("Ayla", 3);` and read the CS0029 error: there's no value to store.
                """),
            new WorkedExample(
                "Leaving early with return;",
                """
                Rest(1, 120, 120);
                Rest(3, 60, 120);
                Rest(0, 50, 120);

                void Rest(int gold, int health, int maxHealth)
                {
                    if (health == maxHealth)
                    {
                        Console.WriteLine("You're already rested.");
                        return;
                    }
                    if (gold < 1)
                    {
                        Console.WriteLine("The innkeeper shakes her head.");
                        return;
                    }
                    Console.WriteLine("You sleep soundly. Health restored.");
                }
                """,
                """
                A night at the inn costs 1 gold. Each guard clause handles one reason not to rest, then leaves with `return;`.

                1. Full health: the first guard prints `You're already rested.` and returns, so nothing else runs.
                2. Hurt, with 3 gold: both guards are skipped, and the last line runs.
                3. Hurt, with no gold: the second guard prints `The innkeeper shakes her head.` and returns.

                The normal case sits at the bottom with no `else` and no extra indentation. Try removing the first `return;` and predict what the first call prints.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Announce(0);
                Announce(3);

                void Announce(int enemies)
                {
                    if (enemies == 0)
                    {
                        return;
                    }
                    Console.WriteLine($"{enemies} enemies approach!");
                }
                """,
                "What does this print?",
                ["Only 3 enemies approach!", "0 enemies approach!, then 3 enemies approach!", "Nothing", "An error, because a void method can't use return"],
                0,
                "With 0 enemies, return; leaves before the WriteLine. With 3, the guard is skipped and the line prints."),
            new PredictQuestion(
                """
                int gold = ShowGold();

                void ShowGold()
                {
                    Console.WriteLine("Gold: 12");
                }
                """,
                "What happens?",
                ["Error CS0029, because a void method has no value to store", "It prints Gold: 12 and gold is 12", "It prints Gold: 12 and gold is 0", "Error CS0127"],
                0,
                "ShowGold prints, but returns nothing. There's no int to put in gold."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The state line",
                Prompt = "Every combat round starts with a state line. Write `void ShowStateLine(int health, int maxHealth, int rage)`, which prints `HP 84/120 | Rage 30` with the real numbers. The calls are already there.",
                StarterCode = """
                    ShowStateLine(84, 120, 30);
                    ShowStateLine(12, 120, 95);

                    // Write ShowStateLine here.
                    """,
                ExpectedOutput = "HP 84/120 | Rage 30\nHP 12/120 | Rage 95",
                MustContain = ["void ShowStateLine(int health, int maxHealth, int rage)"],
                MustNotContain = ["84/120", "12/120"],
                Hint = "It's a command, so it's void and its body is one WriteLine with three holes in an interpolated string.",
                Solution = """
                    ShowStateLine(84, 120, 30);
                    ShowStateLine(12, 120, 95);

                    void ShowStateLine(int health, int maxHealth, int rage)
                    {
                        Console.WriteLine($"HP {health}/{maxHealth} | Rage {rage}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A guard clause",
                Prompt = "Rewrite `OpenChest` without `else`: when the chest is locked, print the locked message and leave with `return;`. The output stays the same.",
                StarterCode = """
                    OpenChest(true);
                    OpenChest(false);

                    void OpenChest(bool locked)
                    {
                        if (locked)
                        {
                            Console.WriteLine("The chest is locked.");
                        }
                        else
                        {
                            Console.WriteLine("The lid creaks open. 12 gold!");
                        }
                    }
                    """,
                ExpectedOutput = "The chest is locked.\nThe lid creaks open. 12 gold!",
                MustContain = ["return;"],
                MustNotContain = ["else"],
                Hint = "Put return; inside the if, after the locked message. Then the open message can sit after the if, with no else around it.",
                Solution = """
                    OpenChest(true);
                    OpenChest(false);

                    void OpenChest(bool locked)
                    {
                        if (locked)
                        {
                            Console.WriteLine("The chest is locked.");
                            return;
                        }
                        Console.WriteLine("The lid creaks open. 12 gold!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Nothing to give back",
                Prompt = "The compiler says **CS0127**: a void method's `return` must not be followed by a value. `PickUp` only needs to print. Fix it so the program prints `You pick up 5 gold.`",
                StarterCode = """
                    PickUp(5);

                    void PickUp(int gold)
                    {
                        Console.WriteLine($"You pick up {gold} gold.");
                        return gold;
                    }
                    """,
                ExpectedOutput = "You pick up 5 gold.",
                MustNotContain = ["return gold"],
                Hint = "A void method hands nothing back. The last line isn't needed at all.",
                Solution = """
                    PickUp(5);

                    void PickUp(int gold)
                    {
                        Console.WriteLine($"You pick up {gold} gold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Just call it",
                Prompt = "The compiler says **CS0029: Cannot implicitly convert type 'void' to 'string'**. `ShowTitle` prints the title itself and returns nothing. Fix the first line so the program prints `== Crypt ==` and then `You descend the stairs.`",
                StarterCode = """
                    string title = ShowTitle("Crypt");
                    Console.WriteLine("You descend the stairs.");

                    void ShowTitle(string place)
                    {
                        Console.WriteLine($"== {place} ==");
                    }
                    """,
                ExpectedOutput = "== Crypt ==\nYou descend the stairs.",
                MustContain = ["ShowTitle(\"Crypt\");"],
                MustNotContain = ["string title ="],
                Hint = "There's nothing to store. A void call is a statement on its own.",
                Solution = """
                    ShowTitle("Crypt");
                    Console.WriteLine("You descend the stairs.");

                    void ShowTitle(string place)
                    {
                        Console.WriteLine($"== {place} ==");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Split the query from the command",
                Prompt = "`SellPelts` works out a price and prints it. Split out the maths: write a query, `int PeltPrice(int pelts)`, that returns `pelts * 4`, and make `SellPelts` call it instead of working out the price itself. The output stays `6 pelts sell for 24 gold.`",
                StarterCode = """
                    SellPelts(6);

                    void SellPelts(int pelts)
                    {
                        int gold = pelts * 4;
                        Console.WriteLine($"{pelts} pelts sell for {gold} gold.");
                    }
                    """,
                ExpectedOutput = "6 pelts sell for 24 gold.",
                MustContain = ["int PeltPrice(int pelts)", "PeltPrice(pelts)", "return "],
                Hint = "The multiplication moves into PeltPrice. SellPelts can call it straight from a hole in its interpolated string.",
                Solution = """
                    SellPelts(6);

                    void SellPelts(int pelts)
                    {
                        Console.WriteLine($"{pelts} pelts sell for {PeltPrice(pelts)} gold.");
                    }

                    int PeltPrice(int pelts)
                    {
                        return pelts * 4;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two guards",
                Prompt = "Write `void CastSpell(string spell, int mana, int cost)`. If the spell's name is empty, print `Cast what?` and leave. If the mana is less than the cost, print `Not enough mana for Frost Lance.` (with the real spell) and leave. Otherwise print `You cast Fireball! 5 mana left.` with the real numbers. Use `return;`, not `else`.",
                StarterCode = """
                    CastSpell("Fireball", 30, 25);
                    CastSpell("Frost Lance", 10, 15);
                    CastSpell("Spark", 5, 5);
                    CastSpell("", 50, 0);

                    void CastSpell(string spell, int mana, int cost)
                    {
                        // Two guard clauses, then the normal case.
                    }
                    """,
                ExpectedOutput = "You cast Fireball! 5 mana left.\nNot enough mana for Frost Lance.\nYou cast Spark! 0 mana left.\nCast what?",
                MustContain = ["return;"],
                MustNotContain = ["else"],
                Hint = "Check for the empty name first, by comparing spell with \"\". Each guard is an if that prints and leaves. The last line works out what's left of the mana.",
                Solution = """
                    CastSpell("Fireball", 30, 25);
                    CastSpell("Frost Lance", 10, 15);
                    CastSpell("Spark", 5, 5);
                    CastSpell("", 50, 0);

                    void CastSpell(string spell, int mana, int cost)
                    {
                        if (spell == "")
                        {
                            Console.WriteLine("Cast what?");
                            return;
                        }
                        if (mana < cost)
                        {
                            Console.WriteLine($"Not enough mana for {spell}.");
                            return;
                        }
                        Console.WriteLine($"You cast {spell}! {mana - cost} mana left.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Draw a bar",
                Prompt = "Write `void DrawBar(int value, int max)`. It works out `filled = value * 10 / max`, then prints a bar 10 characters wide between square brackets: `#` for each filled slot and `-` for the rest, like `[#####-----]`. Use a `for` loop.",
                StarterCode = """
                    DrawBar(50, 100);
                    DrawBar(84, 120);
                    DrawBar(0, 30);

                    // Write DrawBar here.
                    """,
                ExpectedOutput = "[#####-----]\n[#######---]\n[----------]",
                MustContain = ["void DrawBar(int value, int max)", "for ("],
                MustNotContain = ["#####", "-----"],
                Hint = "Print the opening bracket first, without ending the line. In the loop, the ?: operator can choose between the two characters by comparing the counter with filled. The closing bracket ends the line.",
                Solution = """
                    DrawBar(50, 100);
                    DrawBar(84, 120);
                    DrawBar(0, 30);

                    void DrawBar(int value, int max)
                    {
                        int filled = value * 10 / max;
                        Console.Write("[");
                        for (int i = 0; i < 10; i++)
                        {
                            Console.Write(i < filled ? '#' : '-');
                        }
                        Console.WriteLine("]");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Poison ticks",
                Prompt = """
                    Write `void ApplyPoison(string name, int health, int turns, int damage)`. For each turn from 1 to `turns`, take `damage` off `health`. If the health drops to 0 or below, print `Turn 3: Rat takes 4 poison damage and collapses.` and leave the method at once. Otherwise print `Turn 1: Ayla takes 6 poison damage (44 left).`

                    If every turn passes, finish with `The poison wears off. Ayla has 32 health.` All with the real values.
                    """,
                StarterCode = """
                    ApplyPoison("Ayla", 50, 3, 6);
                    ApplyPoison("Rat", 10, 4, 4);

                    // Write ApplyPoison here.
                    """,
                ExpectedOutput = "Turn 1: Ayla takes 6 poison damage (44 left).\nTurn 2: Ayla takes 6 poison damage (38 left).\nTurn 3: Ayla takes 6 poison damage (32 left).\nThe poison wears off. Ayla has 32 health.\nTurn 1: Rat takes 4 poison damage (6 left).\nTurn 2: Rat takes 4 poison damage (2 left).\nTurn 3: Rat takes 4 poison damage and collapses.",
                MustContain = ["void ApplyPoison(string name, int health, int turns, int damage)", "return;", "for ("],
                MustNotContain = ["44", "38", "32"],
                Hint = "A parameter is the method's own copy, so you can change health inside the loop. A return; inside the loop leaves the whole method, which skips the wears-off line too.",
                Solution = """
                    ApplyPoison("Ayla", 50, 3, 6);
                    ApplyPoison("Rat", 10, 4, 4);

                    void ApplyPoison(string name, int health, int turns, int damage)
                    {
                        for (int turn = 1; turn <= turns; turn++)
                        {
                            health -= damage;
                            if (health <= 0)
                            {
                                Console.WriteLine($"Turn {turn}: {name} takes {damage} poison damage and collapses.");
                                return;
                            }
                            Console.WriteLine($"Turn {turn}: {name} takes {damage} poison damage ({health} left).");
                        }
                        Console.WriteLine($"The poison wears off. {name} has {health} health.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.5.d1",
                Prompt = "A level 2 hero should only see the guard's warning, and a level 7 hero should see the gate open. Instead, the level 2 hero gets both lines. The program should print the warning once and `The gate opens.` once.",
                BrokenCode = """
                    Enter(2);
                    Enter(7);

                    void Enter(int level)
                    {
                        if (level < 5)
                        {
                            Console.WriteLine("The guard bars the way: level 5 or higher only.");
                        }
                        Console.WriteLine("The gate opens.");
                    }
                    """,
                ExpectedOutput = "The guard bars the way: level 5 or higher only.\nThe gate opens.",
                Hint = "After the warning, the method carries on to the next line. How does a void method leave early?",
                Solution = """
                    Enter(2);
                    Enter(7);

                    void Enter(int level)
                    {
                        if (level < 5)
                        {
                            Console.WriteLine("The guard bars the way: level 5 or higher only.");
                            return;
                        }
                        Console.WriteLine("The gate opens.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.5.d2",
                Prompt = "Should print `Bells ring in Emberfall.` The compiler says **CS0815: Cannot assign void to an implicitly-typed variable**.",
                BrokenCode = """
                    var result = RingBells("Emberfall");

                    void RingBells(string town)
                    {
                        Console.WriteLine($"Bells ring in {town}.");
                    }
                    """,
                ExpectedOutput = "Bells ring in Emberfall.",
                Hint = "var needs a value to work out its type, and a void call doesn't have one. Does the program need to store anything?",
                Solution = """
                    RingBells("Emberfall");

                    void RingBells(string town)
                    {
                        Console.WriteLine($"Bells ring in {town}.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `void` mean in front of a method's name?",
                null,
                ["The method doesn't hand back a value", "The method's body is empty", "The method can't take parameters", "The method never ends"],
                0,
                "void methods do a job and hand nothing back. Their calls are statements on their own."),
            new QuizQuestion(
                "What does `return;` do in a void method?",
                null,
                ["Leaves the method early", "Returns 0", "Ends the whole program", "Starts the method again"],
                0,
                "It's how a guard clause leaves a void method."),
            new QuizQuestion(
                "Which error does `return 5;` inside a void method give?",
                null,
                ["CS0127", "CS0161", "CS0126", "CS0103"],
                0,
                "CS0127: a void method's return must not be followed by a value. CS0126 is the opposite problem."),
            new QuizQuestion(
                "Which of these is a query rather than a command?",
                null,
                ["int CountPotions(int bags, int perBag)", "void ShowMap()", "void RingBell()", "void SaveGame(string slot)"],
                0,
                "A query answers something and returns the answer. The void ones are commands."),
            new QuizQuestion(
                "Why keep calculations out of the methods that print?",
                null,
                ["So the result can be reused without the printing, in an if, a total or a test", "Because void methods can't do maths", "Because printing is slow", "Because the compiler requires it"],
                0,
                "A query that returns a number can be used anywhere. A method that prints it can only print it."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.5.c1", "What is a void method?", "A method that hands back nothing. It does a job, like printing, and its call is a statement on its own."),
            new RecapCard("1.9.5.c2", "How do you leave a void method early?", "return; with no value. It's how guard clauses work inside a void method."),
            new RecapCard("1.9.5.c3", "Command or query?", "A command does something (void ShowMap). A query answers something and changes nothing (int CountGold). Keep each method one or the other."),
            new RecapCard("1.9.5.c4", "What does CS0127 mean?", "A void method's return has a value after it. Drop the value, or change void to the type you mean to return."),
        ],
    };

    private static LessonContent Overloading() => new()
    {
        LessonId = "1.9.6",
        Concept = """
            **Overloading** means giving several methods the same name, as long as their parameter lists are different. Each version is called an **overload**. You've used overloads since your first program: `Console.WriteLine` has one for string, one for int, one for double, one for bool and many more, and `Math.Max` has one for each number type (lesson 1.4.9). You never had to pick one. The compiler did.

            Think of the word "heal". A healer heals with a spell, a medic heals with a bandage, and a cook heals with a hot meal. It's the same idea each time, done with different things. Overloads let one name cover one idea, whatever it's given.

            **Where overloads live.** The methods at the bottom of a top-level file are local functions (lesson 1.2.4), and two local functions in the same place can't share a name: that's **CS0128: A local variable or function named 'Damage' is already defined in this scope**. Overloads belong in a class, so this lesson puts them in a static class, as in lesson 1.9.2:

            ```
            Console.WriteLine(Combat.Damage(20));
            Console.WriteLine(Combat.Damage(20, 6));

            static class Combat
            {
                public static int Damage(int attack)
                {
                    return attack;
                }

                public static int Damage(int attack, int armour)
                {
                    return Math.Max(attack - armour, 1);
                }
            }
            ```

            The first call has one argument, so it runs the first overload and prints 20. The second has two, so it runs the second and prints 14.

            **What makes overloads different.** A method's **signature** is its name plus the types of its parameters, in order. Overloads must have different signatures, which means a different number of parameters, different types, or the same types in a different order.

            Two things are **not** part of the signature:

            - **The return type.** `int Roll()` and `double Roll()` can't both exist: **CS0111: Type 'Dice' already defines a member called 'Roll' with the same parameter types**.
            - **Parameter names.** `Price(int cost)` and `Price(int each)` have the same signature, so that's CS0111 too.

            **How the compiler chooses.** This is called **overload resolution**, and it happens when your code is compiled:

            1. It finds every overload with the right name that **could** take your arguments: the right number of them, and types that fit, either exactly or through an implicit conversion.
            2. From those, it picks the **best**. An exact type match beats a conversion. So with `Show(int)` and `Show(double)`, `Show(7)` picks the int one and `Show(7.5)` picks the double one.
            3. If two overloads fit equally well, it refuses to guess: **CS0121: The call is ambiguous between the following methods or properties**.

            If nothing fits, you get the errors from lesson 1.9.3: **CS1501** when no overload takes that many arguments, and **CS1503** when one does but an argument's type doesn't fit.

            **Overload with care.** Overloads should all do the same job. If two methods do different things, give them different names. A good trick is to have the simpler overloads **forward** to the fullest one, so the real work is written once: `Damage(int attack)` could just `return Damage(attack, 0);`.

            **Common errors:**

            - **CS0111**: two overloads with the same parameter types.
            - **CS0121**: a call that two overloads fit equally well.
            - **CS0128**: two methods with the same name at the bottom of a top-level file.
            """,
        UnderTheHood = """
            To the runtime, overloads are simply different methods. Each one is stored separately in the assembly's metadata with its own signature, and the IL for a call names the exact one it wants: `call int32 Combat::Damage(int32, int32)`. The choice is made once, by the compiler. Nothing is looked up or decided while the program runs.

            **Better conversions.** When no overload matches exactly, the compiler compares the conversions each one would need. Suppose the argument is an int, and the overloads take `long` and `double`. Both conversions are implicit, so both fit. The rule is that a conversion to the more specific type wins, and `long` is more specific: a long converts to a double implicitly, but not the other way round. So the long overload is chosen.

            This is also why `Show('A')`, with overloads for int and string, prints 65. A char converts implicitly to int, but not to string, so the int overload is the only one that fits.

            **Ambiguity** happens when each overload is better for a different argument. With `Total(int, double)` and `Total(double, int)`, the call `Total(2, 3)` is an exact match on the first argument for one of them, and on the second argument for the other. Neither is better on every argument, so the compiler reports CS0121 instead of picking one.

            **Why not return types?** The compiler picks an overload from the arguments alone, and a call doesn't always say what it wants back. `Dice.Roll();` on its own line uses no value at all, so there would be nothing to choose by. The .NET runtime itself would actually allow two methods that differ only in return type, because its signatures include the return type, but C# doesn't let you write them.
            """,
        Examples =
        [
            new WorkedExample(
                "One name, two ways",
                """
                Console.WriteLine(Combat.Damage(20));
                Console.WriteLine(Combat.Damage(20, 6));

                static class Combat
                {
                    public static int Damage(int attack)
                    {
                        return attack;
                    }

                    public static int Damage(int attack, int armour)
                    {
                        return Math.Max(attack - armour, 1);
                    }
                }
                """,
                """
                Two methods called `Damage` live side by side in the `Combat` class.

                - `Combat.Damage(20)` has one argument. Only the first overload takes one, so it runs and returns 20.
                - `Combat.Damage(20, 6)` has two. Only the second takes two, so it runs and returns 14.

                The caller just says "damage" and lets the arguments pick. Try adding a third call, `Combat.Damage(20, 6, 2)`, and read the CS1501 error: no overload takes 3 arguments.
                """),
            new WorkedExample(
                "Different types, one name",
                """
                Reward.Give(12);
                Reward.Give("Iron helm");
                Reward.Give("torch", 3);

                static class Reward
                {
                    public static void Give(int gold)
                    {
                        Console.WriteLine($"You receive {gold} gold.");
                    }

                    public static void Give(string item)
                    {
                        Console.WriteLine($"You receive the {item}.");
                    }

                    public static void Give(string item, int count)
                    {
                        Console.WriteLine($"You receive {count} x {item}.");
                    }
                }
                """,
                """
                Three overloads, each a different shape of reward.

                1. `Give(12)`: one int argument, so the gold overload runs.
                2. `Give("Iron helm")`: one string, so the item overload runs.
                3. `Give("torch", 3)`: a string and an int, so the third runs and prints `You receive 3 x torch.`

                The first two have the same number of parameters but different types, and that's enough to tell them apart. Try `Reward.Give(3, "torch")` and read the error: no overload takes an int followed by a string.
                """),
            new WorkedExample(
                "Forwarding to one overload",
                """
                Console.WriteLine(Healing.Heal(70, 120));
                Console.WriteLine(Healing.Heal(70, 120, 25));

                static class Healing
                {
                    public static int Heal(int health, int maxHealth)
                    {
                        return Heal(health, maxHealth, maxHealth / 4);
                    }

                    public static int Heal(int health, int maxHealth, int amount)
                    {
                        return Math.Min(health + amount, maxHealth);
                    }
                }
                """,
                """
                The two-argument overload doesn't heal anything itself. It **forwards** to the three-argument one, filling in a standard amount: a quarter of the hero's maximum health.

                - `Heal(70, 120)` forwards to `Heal(70, 120, 30)`, which returns 100.
                - `Heal(70, 120, 25)` goes straight to the full version and returns 95.

                The healing rule, including the cap with `Math.Min`, is written once. Change the cap and both overloads follow. Lesson 1.9.7 shows another way to fill in a standard value: optional parameters.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Show.Value(7);
                Show.Value(7.0);

                static class Show
                {
                    public static void Value(int n)
                    {
                        Console.WriteLine("whole");
                    }

                    public static void Value(double n)
                    {
                        Console.WriteLine("decimal point");
                    }
                }
                """,
                "What does this print?",
                ["whole, then decimal point", "whole, then whole", "decimal point, then decimal point", "An error, because the overloads clash"],
                0,
                "7 is an int and 7.0 is a double. Each call picks the overload whose type matches exactly."),
            new PredictQuestion(
                """
                Echo.Print('A');

                static class Echo
                {
                    public static void Print(int n)
                    {
                        Console.WriteLine($"number {n}");
                    }

                    public static void Print(string s)
                    {
                        Console.WriteLine($"text {s}");
                    }
                }
                """,
                "What does this print?",
                ["number 65", "text A", "An error, because no overload takes a char", "number A"],
                0,
                "There's no char overload. A char converts to int implicitly, but not to string, so the int overload runs with the code for 'A', which is 65."),
            new PredictQuestion(
                """
                static class Dice
                {
                    public static int Roll()
                    {
                        return 4;
                    }

                    public static double Roll()
                    {
                        return 4.5;
                    }
                }
                """,
                "Does this class compile?",
                ["No: CS0111, because the parameter lists are the same", "Yes: the return types are different", "Yes, but only the first Roll can be called", "No: CS0121"],
                0,
                "The return type isn't part of the signature. Both are Roll with no parameters."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Call the right one",
                Prompt = "`Herald` has two overloads of `Announce`. Call it twice: once with just `\"Wolf\"`, and once with `\"Wolf\"` and the level `4`. The program should print `A wild Wolf appears!` and then `A wild Wolf (level 4) appears!`",
                StarterCode = """
                    // Call both overloads here.

                    static class Herald
                    {
                        public static void Announce(string foe)
                        {
                            Console.WriteLine($"A wild {foe} appears!");
                        }

                        public static void Announce(string foe, int level)
                        {
                            Console.WriteLine($"A wild {foe} (level {level}) appears!");
                        }
                    }
                    """,
                ExpectedOutput = "A wild Wolf appears!\nA wild Wolf (level 4) appears!",
                MustContain = ["Herald.Announce(\"Wolf\");", "Herald.Announce(\"Wolf\", 4);"],
                Hint = "Both calls use the same name. The number of arguments decides which overload runs.",
                Solution = """
                    Herald.Announce("Wolf");
                    Herald.Announce("Wolf", 4);

                    static class Herald
                    {
                        public static void Announce(string foe)
                        {
                            Console.WriteLine($"A wild {foe} appears!");
                        }

                        public static void Announce(string foe, int level)
                        {
                            Console.WriteLine($"A wild {foe} (level {level}) appears!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Add an overload",
                Prompt = "Add a second `Damage` to `Combat`: `public static int Damage(int attack, int armour)`, which returns `Math.Max(attack - armour, 1)`. The program should print `15`, `11` and `1`.",
                StarterCode = """
                    Console.WriteLine(Combat.Damage(15));
                    Console.WriteLine(Combat.Damage(15, 4));
                    Console.WriteLine(Combat.Damage(3, 9));

                    static class Combat
                    {
                        public static int Damage(int attack)
                        {
                            return attack;
                        }

                        // Add the overload that takes armour too.
                    }
                    """,
                ExpectedOutput = "15\n11\n1",
                MustContain = ["public static int Damage(int attack, int armour)", "Math.Max("],
                MustNotContain = ["11"],
                Hint = "Copy the shape of the first overload, add a second int parameter, and change what it returns.",
                Solution = """
                    Console.WriteLine(Combat.Damage(15));
                    Console.WriteLine(Combat.Damage(15, 4));
                    Console.WriteLine(Combat.Damage(3, 9));

                    static class Combat
                    {
                        public static int Damage(int attack)
                        {
                            return attack;
                        }

                        public static int Damage(int attack, int armour)
                        {
                            return Math.Max(attack - armour, 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A different type",
                Prompt = "`Reward.Give` only takes gold. Add an overload `public static void Give(string item)` that prints `You receive the Iron helm.` with the real item, so both calls work.",
                StarterCode = """
                    Reward.Give(12);
                    Reward.Give("Iron helm");

                    static class Reward
                    {
                        public static void Give(int gold)
                        {
                            Console.WriteLine($"You receive {gold} gold.");
                        }
                    }
                    """,
                ExpectedOutput = "You receive 12 gold.\nYou receive the Iron helm.",
                MustContain = ["public static void Give(string item)"],
                MustNotContain = ["the Iron helm."],
                Hint = "Same name, same number of parameters, but a string instead of an int. That's a different signature.",
                Solution = """
                    Reward.Give(12);
                    Reward.Give("Iron helm");

                    static class Reward
                    {
                        public static void Give(int gold)
                        {
                            Console.WriteLine($"You receive {gold} gold.");
                        }

                        public static void Give(string item)
                        {
                            Console.WriteLine($"You receive the {item}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Names don't count",
                Prompt = "The compiler says **CS0111: Type 'Shop' already defines a member called 'Price' with the same parameter types**. The second overload is meant for buying several items: it should take `int each, int count` and return `each * count`. Fix it so the program prints `10` and `30`.",
                StarterCode = """
                    Console.WriteLine(Shop.Price(10));
                    Console.WriteLine(Shop.Price(10, 3));

                    static class Shop
                    {
                        public static int Price(int cost)
                        {
                            return cost;
                        }

                        public static int Price(int each)
                        {
                            return each * 3;
                        }
                    }
                    """,
                ExpectedOutput = "10\n30",
                MustContain = ["Price(int each, int count)"],
                MustNotContain = ["30", "each * 3"],
                Hint = "Renaming a parameter doesn't make a new signature. The second overload needs a second parameter.",
                Solution = """
                    Console.WriteLine(Shop.Price(10));
                    Console.WriteLine(Shop.Price(10, 3));

                    static class Shop
                    {
                        public static int Price(int cost)
                        {
                            return cost;
                        }

                        public static int Price(int each, int count)
                        {
                            return each * count;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Overloads need a class",
                Prompt = "These two top-level methods share a name, so the compiler says **CS0128: A local variable or function named 'Draw' is already defined in this scope**. Move both into a static class called `Bars`, as `public static` methods, and call them as `Bars.Draw(...)`. The program should print `#####` and then `***`.",
                StarterCode = """
                    Draw(5);
                    Draw(3, '*');

                    void Draw(int length)
                    {
                        Draw(length, '#');
                    }

                    void Draw(int length, char symbol)
                    {
                        for (int i = 0; i < length; i++)
                        {
                            Console.Write(symbol);
                        }
                        Console.WriteLine();
                    }
                    """,
                ExpectedOutput = "#####\n***",
                MustContain = ["static class Bars", "Bars.Draw(5);", "Bars.Draw(3, '*');"],
                Hint = "The class goes after the two calls. Inside the class, the first Draw can still call Draw(length, '#') without the class name.",
                Solution = """
                    Bars.Draw(5);
                    Bars.Draw(3, '*');

                    static class Bars
                    {
                        public static void Draw(int length)
                        {
                            Draw(length, '#');
                        }

                        public static void Draw(int length, char symbol)
                        {
                            for (int i = 0; i < length; i++)
                            {
                                Console.Write(symbol);
                            }
                            Console.WriteLine();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Forward it",
                Prompt = "Add `public static int Gold(int enemyLevel)` to `Loot`. Don't repeat the formula: make it forward to the two-argument overload with a multiplier of 1. The program should print `15`, `30` and `108`.",
                StarterCode = """
                    Console.WriteLine(Loot.Gold(5));
                    Console.WriteLine(Loot.Gold(5, 2));
                    Console.WriteLine(Loot.Gold(12, 3));

                    static class Loot
                    {
                        public static int Gold(int enemyLevel, int multiplier)
                        {
                            return enemyLevel * 3 * multiplier;
                        }

                        // Add the one-argument overload here.
                    }
                    """,
                ExpectedOutput = "15\n30\n108",
                MustContain = ["public static int Gold(int enemyLevel)", "return Gold("],
                MustNotContain = ["15", "30", "108", "enemyLevel * 3;"],
                Hint = "The new overload's body is one line: it returns whatever the other overload gives back for the same level and a multiplier of 1.",
                Solution = """
                    Console.WriteLine(Loot.Gold(5));
                    Console.WriteLine(Loot.Gold(5, 2));
                    Console.WriteLine(Loot.Gold(12, 3));

                    static class Loot
                    {
                        public static int Gold(int enemyLevel, int multiplier)
                        {
                            return enemyLevel * 3 * multiplier;
                        }

                        public static int Gold(int enemyLevel)
                        {
                            return Gold(enemyLevel, 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One, two or three",
                Prompt = "Write three overloads of `public static void Describe` in the `Party` class, for one, two and three names, so the program prints `Ayla travels alone.`, `Ayla and Bram travel together.` and `Ayla, Bram and Cole travel together.`",
                StarterCode = """
                    Party.Describe("Ayla");
                    Party.Describe("Ayla", "Bram");
                    Party.Describe("Ayla", "Bram", "Cole");

                    static class Party
                    {
                        // Write the three overloads of Describe here.
                    }
                    """,
                ExpectedOutput = "Ayla travels alone.\nAyla and Bram travel together.\nAyla, Bram and Cole travel together.",
                MustContain = ["public static void Describe(string "],
                MustNotContain = ["Ayla travels", "Ayla and", "Bram and"],
                Hint = "Each overload takes one more string parameter than the last. Use the parameters in interpolated strings, not the names themselves.",
                Solution = """
                    Party.Describe("Ayla");
                    Party.Describe("Ayla", "Bram");
                    Party.Describe("Ayla", "Bram", "Cole");

                    static class Party
                    {
                        public static void Describe(string first)
                        {
                            Console.WriteLine($"{first} travels alone.");
                        }

                        public static void Describe(string first, string second)
                        {
                            Console.WriteLine($"{first} and {second} travel together.");
                        }

                        public static void Describe(string first, string second, string third)
                        {
                            Console.WriteLine($"{first}, {second} and {third} travel together.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Health, three ways",
                Prompt = """
                    `Format.Health` has two overloads. Add a third, `public static string Health(int health, int max, int barWidth)`. It returns the two-argument version's text, a space, and a bar `barWidth` characters wide between square brackets, with `#` for each filled slot and `-` for the rest. The number of filled slots is `health * barWidth / max`.

                    Build the bar in a string with a `for` loop, and get the first part by calling `Health(health, max)` rather than repeating its format.
                    """,
                StarterCode = """
                    Console.WriteLine(Format.Health(84));
                    Console.WriteLine(Format.Health(84, 120));
                    Console.WriteLine(Format.Health(84, 120, 10));
                    Console.WriteLine(Format.Health(30, 120, 8));

                    static class Format
                    {
                        public static string Health(int health)
                        {
                            return $"{health} HP";
                        }

                        public static string Health(int health, int max)
                        {
                            return $"{health}/{max} HP";
                        }
                    }
                    """,
                ExpectedOutput = "84 HP\n84/120 HP\n84/120 HP [#######---]\n30/120 HP [##------]",
                MustContain = ["public static string Health(int health, int max, int barWidth)", "Health(health, max)", "for ("],
                MustNotContain = ["/120", "#######", "--"],
                Hint = "Start the bar as a string holding the opening bracket, and add one character on each pass with +=. Then join the two-argument version's text, a space, the bar and the closing bracket.",
                Solution = """
                    Console.WriteLine(Format.Health(84));
                    Console.WriteLine(Format.Health(84, 120));
                    Console.WriteLine(Format.Health(84, 120, 10));
                    Console.WriteLine(Format.Health(30, 120, 8));

                    static class Format
                    {
                        public static string Health(int health)
                        {
                            return $"{health} HP";
                        }

                        public static string Health(int health, int max)
                        {
                            return $"{health}/{max} HP";
                        }

                        public static string Health(int health, int max, int barWidth)
                        {
                            int filled = health * barWidth / max;
                            string bar = "[";
                            for (int i = 0; i < barWidth; i++)
                            {
                                bar += i < filled ? "#" : "-";
                            }
                            return Health(health, max) + " " + bar + "]";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.6.d1",
                Prompt = "Should print `6`. The compiler says **CS0121: The call is ambiguous between the following methods or properties: 'Trade.Total(int, double)' and 'Trade.Total(double, int)'**. The two overloads do the same job, so one of them isn't needed.",
                BrokenCode = """
                    Console.WriteLine(Trade.Total(2, 3));

                    static class Trade
                    {
                        public static double Total(int count, double price)
                        {
                            return count * price;
                        }

                        public static double Total(double price, int count)
                        {
                            return count * price;
                        }
                    }
                    """,
                ExpectedOutput = "6",
                Hint = "Each overload is the better match for one of the two arguments, so neither wins. Delete the one whose parameters come in the less natural order.",
                Solution = """
                    Console.WriteLine(Trade.Total(2, 3));

                    static class Trade
                    {
                        public static double Total(int count, double price)
                        {
                            return count * price;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.6.d2",
                Prompt = "Should print the average roll of one six-sided die, `3.5`, and then of two, `7`. The compiler says **CS0111: Type 'Dice' already defines a member called 'Average' with the same parameter types**.",
                BrokenCode = """
                    Console.WriteLine(Dice.Average(6));
                    Console.WriteLine(Dice.Average(6, 2));

                    static class Dice
                    {
                        public static double Average(int sides)
                        {
                            return (sides + 1) / 2.0;
                        }

                        public static double Average(int sides)
                        {
                            return count * (sides + 1) / 2.0;
                        }
                    }
                    """,
                ExpectedOutput = "3.5\n7",
                Hint = "Look at what the second overload's body uses, and at what its header gives it.",
                Solution = """
                    Console.WriteLine(Dice.Average(6));
                    Console.WriteLine(Dice.Average(6, 2));

                    static class Dice
                    {
                        public static double Average(int sides)
                        {
                            return (sides + 1) / 2.0;
                        }

                        public static double Average(int sides, int count)
                        {
                            return count * (sides + 1) / 2.0;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What makes two overloads different?",
                null,
                ["Their parameter lists: the number, the types, or the order of the types", "Their return types", "Their parameter names", "The order they're written in"],
                0,
                "The signature is the name plus the parameter types. Return types and parameter names don't count."),
            new QuizQuestion(
                "When is the overload for a call chosen?",
                null,
                ["When the code is compiled", "Each time the call runs", "When the program starts", "The first time the class is used"],
                0,
                "The compiler picks one and writes the exact method into the IL."),
            new QuizQuestion(
                "Why can't the methods at the bottom of a top-level file be overloaded?",
                null,
                ["They're local functions, and two local functions in one place can't share a name (CS0128)", "Top-level methods can't have parameters", "Overloading only works with void methods", "They can: it works the same as in a class"],
                0,
                "Put overloads in a class, such as a static class after the top-level statements."),
            new QuizQuestion(
                "With overloads `Show(int n)` and `Show(double n)`, which runs for `Show('A')`?",
                null,
                ["Show(int n): a char converts to int, and int is the better match", "Show(double n)", "Neither: CS1503", "It's ambiguous: CS0121"],
                0,
                "Both conversions are implicit, but int is more specific than double, because an int converts to a double and not the other way round."),
            new QuizQuestion(
                "What does CS0121 mean?",
                null,
                ["Two overloads fit the call equally well, so the compiler won't guess", "No overload fits the call", "Two overloads have the same parameter types", "The method is private"],
                0,
                "Change the arguments so one overload is clearly better, or remove an overload that isn't needed."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.6.c1", "What is overloading?", "Several methods with the same name but different parameter lists. The compiler picks one from the arguments."),
            new RecapCard("1.9.6.c2", "What's in a method's signature?", "Its name and its parameter types, in order. Not the return type, and not the parameter names."),
            new RecapCard("1.9.6.c3", "Where can overloads live?", "In a class, such as a static class. Methods at the bottom of a top-level file are local functions, which can't share a name (CS0128)."),
            new RecapCard("1.9.6.c4", "CS0111 or CS0121?", "CS0111: two methods with the same parameter types. CS0121: a call that two overloads fit equally well."),
        ],
    };

    private static LessonContent OptionalAndNamedArguments() => new()
    {
        LessonId = "1.9.7",
        Concept = """
            Some arguments are the same almost every time. A night's rest is usually 8 hours. A purchase is usually one item. Making every caller type the usual value is tiresome, and lesson 1.9.6's forwarding overloads are a lot of code for a small job. C# has two features that help.

            **Optional parameters.** Give a parameter a **default value** in the header, and callers can leave it out:

            ```
            void Rest(int hours = 8)
            {
                Console.WriteLine($"You rest for {hours} hours.");
            }
            ```

            `Rest()` rests for 8 hours, and `Rest(4)` rests for 4. A parameter with a default is called an **optional parameter**. One without is **required**.

            **Named arguments.** Put a parameter's name and a colon in front of an argument: `Rest(hours: 4)`. A name says which parameter the value is for, so you can skip optional parameters in the middle, and give arguments in any order:

            ```
            void Buy(string item, int count = 1, bool haggle = false) { ... }

            Buy("torch");                   // 1 torch, no haggling
            Buy("rope", 3);                 // 3 ropes
            Buy("lantern", haggle: true);   // skips count, which stays 1
            ```

            Names also make calls readable. `Attack("wolf", 12, true)` leaves you guessing what `true` means. `Attack("wolf", 12, critical: true)` doesn't.

            Think of ordering at an inn. The innkeeper assumes the usual: one bowl, the house stew, no bread. You only mention what's different ("and bread, please"), and you say what you're changing by name, so she knows you mean the bread and not the stew.

            **The rules:**

            1. **Optional parameters go last,** after every required one. Otherwise it's **CS1737: Optional parameters must appear after all required parameters**.
            2. **A default must be a compile-time constant:** a literal like `8`, `"Traveller"` or `false`, a `const` (lesson 1.3.10), or `null`. A variable or a method call isn't allowed: **CS1736: Default parameter value for 'hours' must be a compile-time constant**.
            3. **Without names, you can only leave arguments off the end.** To skip one in the middle, name the ones after it.
            4. **Positional arguments come first.** After a named argument, a positional one only works if the named one was in its own position anyway. If not, it's **CS8323: Named argument 'haggle' is used out-of-position but is followed by an unnamed argument**.
            5. **Names must match exactly.** `Rest(hour: 4)` is **CS1739: The best overload for 'Rest' does not have a parameter named 'hour'**.
            6. **Each parameter gets one value.** `Buy("rope", 3, count: 2)` gives `count` two values: **CS1744: Named argument 'count' specifies a parameter for which a positional argument has already been given**.

            **Optional parameters or overloads?** When overloads only exist to fill in a standard value, one method with an optional parameter is simpler. Keep overloads when the versions take different types, or when the standard value isn't a constant, like lesson 1.9.6's "a quarter of the maximum health".

            **Names become part of the method's face.** Once callers use `hours:`, renaming that parameter breaks their code. Choose parameter names as carefully as method names.
            """,
        UnderTheHood = """
            **Defaults are copied into each call.** The default value is stored in the method's metadata: the parameter is marked optional, and the constant is recorded beside it. When the compiler meets `Rest()`, it reads that constant and writes it into the call, so `Rest()` compiles to exactly the same IL as `Rest(8)`. The method itself never checks whether an argument was passed. It always receives a value.

            That's why defaults must be constants: the compiler has to know the value while it's compiling the call. It also has a consequence for libraries. If a library changes a default from 8 to 6, programs that were compiled against the old version still pass 8, because the 8 was written into their own IL, until they're compiled again.

            **Names are compile-time only.** The compiler matches each named argument to its parameter, then emits an ordinary call with the values in parameter order. The running program never sees the names.

            There's one subtlety: arguments are always **evaluated** in the order you wrote them, left to right, even when the names put them in a different parameter order. If the arguments are method calls that print something, they print in the written order. The compiler saves the values in hidden temporary variables when it needs to, then passes them in parameter order.

            **Overloads and defaults together.** If two overloads both fit a call, and one needed defaults filled in while the other didn't, the one that didn't wins. So with `Shout(string text)` and `Shout(string text, int times = 1)`, the call `Shout("Hi")` picks the first. That's why it's best not to mix the two styles for the same job.
            """,
        Examples =
        [
            new WorkedExample(
                "A default for the usual case",
                """
                Rest();
                Rest(4);
                Rest(hours: 2);

                void Rest(int hours = 8)
                {
                    Console.WriteLine($"You rest for {hours} hours.");
                }
                """,
                """
                One method, three ways to call it.

                1. `Rest()` passes nothing, so `hours` takes its default and the line says 8 hours.
                2. `Rest(4)` passes 4 by position. The default is ignored.
                3. `Rest(hours: 2)` passes 2 by name. With only one parameter, the name just makes the call read more clearly.

                Try changing the default to `6` and run it again: only the first line changes, because it's the only call that relies on the default.
                """),
            new WorkedExample(
                "Names make calls readable",
                """
                Attack("wolf", 12);
                Attack("wolf", 12, critical: true);
                Attack(power: 30, target: "ogre");

                void Attack(string target, int power, bool critical = false)
                {
                    int damage = critical ? power * 2 : power;
                    Console.WriteLine($"You hit the {target} for {damage}.");
                }
                """,
                """
                - The first call leaves out `critical`, so it's `false` and the wolf takes 12.
                - The second names `critical: true`. Anyone reading the call can see what `true` means without opening the method. The wolf takes 24.
                - The third names every argument, so their order doesn't matter: `power` comes before `target`, and it still works. The ogre takes 30.

                Try `Attack("wolf", 12, true)`. It compiles and works the same, but cover the method with your hand and ask yourself what `true` means.
                """),
            new WorkedExample(
                "Skipping one in the middle",
                """
                Buy("torch");
                Buy("rope", count: 3);
                Buy("lantern", haggle: true);
                Buy("arrow", 20, true);

                void Buy(string item, int count = 1, bool haggle = false)
                {
                    string how = haggle ? " after some haggling" : "";
                    Console.WriteLine($"You buy {count} x {item}{how}.");
                }
                """,
                """
                `Buy` has one required parameter and two optional ones.

                1. `Buy("torch")`: both defaults, so 1 torch, no haggling.
                2. `Buy("rope", count: 3)`: the name is optional here, since `count` is next anyway, but it reads well.
                3. `Buy("lantern", haggle: true)`: this skips `count`. Without the name, `true` would land in `count`, which is an int, and the call wouldn't compile.
                4. `Buy("arrow", 20, true)`: all three by position.

                Try `Buy("lantern", true)` and read the CS1503 error to see why the name in call 3 matters.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Greet("Ayla");
                Greet("Bram", "Sir");

                void Greet(string name, string title = "Traveller")
                {
                    Console.WriteLine($"{title} {name}");
                }
                """,
                "What does this print?",
                ["Traveller Ayla, then Sir Bram", "Ayla, then Sir Bram", "Traveller Ayla, then Traveller Bram", "An error, because the calls have different numbers of arguments"],
                0,
                "The first call uses the default title. The second passes one, which replaces the default."),
            new PredictQuestion(
                """
                Show(b: 1, a: 2);

                void Show(int a, int b)
                {
                    Console.WriteLine($"a={a}, b={b}");
                }
                """,
                "What does this print?",
                ["a=2, b=1", "a=1, b=2", "An error, because the arguments are out of order", "a=1, b=1"],
                0,
                "Named arguments go to the parameter with that name, whatever order they're written in."),
            new PredictQuestion(
                """
                void Rest(int hours = 8, string place)
                {
                    Console.WriteLine($"You rest at {place} for {hours} hours.");
                }
                """,
                "Does this method compile?",
                ["No: CS1737, because the optional parameter comes before a required one", "Yes", "Yes, but hours is always 8", "No: CS1736, because 8 isn't a constant"],
                0,
                "Optional parameters must come after all the required ones. Swap them: string place, int hours = 8."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Add a default",
                Prompt = "Make `hours` optional, with a default of 8, so both calls work. The program should print `You rest for 8 hours.` and then `You rest for 3 hours.`",
                StarterCode = """
                    Rest();
                    Rest(3);

                    void Rest(int hours)
                    {
                        Console.WriteLine($"You rest for {hours} hours.");
                    }
                    """,
                ExpectedOutput = "You rest for 8 hours.\nYou rest for 3 hours.",
                MustContain = ["int hours = 8"],
                MustNotContain = ["Rest(8)"],
                Hint = "The default goes in the header, after the parameter's name: type, name, =, value.",
                Solution = """
                    Rest();
                    Rest(3);

                    void Rest(int hours = 8)
                    {
                        Console.WriteLine($"You rest for {hours} hours.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Name the mystery",
                Prompt = "The call `Attack(\"goblin\", 9, true)` works, but nobody can tell what `true` means without opening the method. Name that argument. The output stays `You hit the goblin for 18.`",
                StarterCode = """
                    Attack("goblin", 9, true);

                    void Attack(string target, int power, bool critical)
                    {
                        int damage = critical ? power * 2 : power;
                        Console.WriteLine($"You hit the {target} for {damage}.");
                    }
                    """,
                ExpectedOutput = "You hit the goblin for 18.",
                MustContain = ["critical: true"],
                Hint = "A named argument is the parameter's name, a colon, then the value.",
                Solution = """
                    Attack("goblin", 9, critical: true);

                    void Attack(string target, int power, bool critical)
                    {
                        int damage = critical ? power * 2 : power;
                        Console.WriteLine($"You hit the {target} for {damage}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Skip the middle",
                Prompt = "Call `Buy` to buy one lantern with haggling, without passing `count` at all. The program should print `You buy 1 x lantern after some haggling.`",
                StarterCode = """
                    // Buy one lantern, with haggling, here.

                    void Buy(string item, int count = 1, bool haggle = false)
                    {
                        string how = haggle ? " after some haggling" : "";
                        Console.WriteLine($"You buy {count} x {item}{how}.");
                    }
                    """,
                ExpectedOutput = "You buy 1 x lantern after some haggling.",
                MustContain = ["haggle: true"],
                MustNotContain = ["1, true", "count:"],
                Hint = "Pass the item by position, then name the argument you want to change. count keeps its default.",
                Solution = """
                    Buy("lantern", haggle: true);

                    void Buy(string item, int count = 1, bool haggle = false)
                    {
                        string how = haggle ? " after some haggling" : "";
                        Console.WriteLine($"You buy {count} x {item}{how}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Optional goes last",
                Prompt = "The compiler says **CS1737: Optional parameters must appear after all required parameters**. Reorder the parameters so both calls work, printing `Saltmarsh: 1 day` and `Ashen Hills: 3 days`.",
                StarterCode = """
                    Travel("Saltmarsh");
                    Travel("Ashen Hills", 3);

                    void Travel(int days = 1, string place)
                    {
                        string unit = days == 1 ? "day" : "days";
                        Console.WriteLine($"{place}: {days} {unit}");
                    }
                    """,
                ExpectedOutput = "Saltmarsh: 1 day\nAshen Hills: 3 days",
                MustContain = ["string place, int days = 1"],
                Hint = "The required parameter comes first. The calls already pass the place first.",
                Solution = """
                    Travel("Saltmarsh");
                    Travel("Ashen Hills", 3);

                    void Travel(string place, int days = 1)
                    {
                        string unit = days == 1 ? "day" : "days";
                        Console.WriteLine($"{place}: {days} {unit}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Two overloads become one",
                Prompt = "The first `Shout` overload only exists to fill in `times` as 1. Replace both overloads with a single method that has an optional parameter, `int times = 1`. The output stays `Hear ye!` and `Fire! Fire! Fire!`",
                StarterCode = """
                    Crier.Shout("Hear ye");
                    Crier.Shout("Fire", 3);

                    static class Crier
                    {
                        public static void Shout(string text)
                        {
                            Shout(text, 1);
                        }

                        public static void Shout(string text, int times)
                        {
                            for (int i = 0; i < times; i++)
                            {
                                Console.Write($"{text}! ");
                            }
                            Console.WriteLine();
                        }
                    }
                    """,
                ExpectedOutput = "Hear ye!\nFire! Fire! Fire!",
                MustContain = ["int times = 1"],
                MustNotContain = ["Shout(text, 1)"],
                Hint = "Delete the forwarding overload, then give the remaining one's times parameter a default.",
                Solution = """
                    Crier.Shout("Hear ye");
                    Crier.Shout("Fire", 3);

                    static class Crier
                    {
                        public static void Shout(string text, int times = 1)
                        {
                            for (int i = 0; i < times; i++)
                            {
                                Console.Write($"{text}! ");
                            }
                            Console.WriteLine();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "As few arguments as possible",
                Prompt = """
                    `Describe` is written. Add four calls that print exactly this, passing as few arguments as possible: leave out every argument that matches its default, and use a name where you need to skip one.

                    ```
                    Bram the Wanderer, level 1
                    Cole the Wanderer, level 7
                    Ayla the Bold, level 1
                    Dara the Grey, level 12
                    ```
                    """,
                StarterCode = """
                    // Write the four calls here.

                    void Describe(string name, int level = 1, string title = "the Wanderer")
                    {
                        Console.WriteLine($"{name} {title}, level {level}");
                    }
                    """,
                ExpectedOutput = "Bram the Wanderer, level 1\nCole the Wanderer, level 7\nAyla the Bold, level 1\nDara the Grey, level 12",
                MustContain = ["title: \"the Bold\""],
                MustNotContain = [", 1,", ", 1)", "\"the Wanderer\");"],
                Hint = "Bram needs one argument and Cole needs two. Ayla keeps the default level but not the default title, so her title needs a name. Dara changes everything.",
                Solution = """
                    Describe("Bram");
                    Describe("Cole", 7);
                    Describe("Ayla", title: "the Bold");
                    Describe("Dara", 12, "the Grey");

                    void Describe(string name, int level = 1, string title = "the Wanderer")
                    {
                        Console.WriteLine($"{name} {title}, level {level}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The price never moves",
                Prompt = "A night at the inn costs 1 gold at every level, and the class keeps that price in the constant `NightPrice`. Give `Stay` two defaults, `nights` as 1 and `price` as `NightPrice`, so all three calls work. The third is a festival night at 2 gold.",
                StarterCode = """
                    Inn.Stay("Ayla");
                    Inn.Stay("Bram", 3);
                    Inn.Stay("Cole", price: 2);

                    static class Inn
                    {
                        public const int NightPrice = 1;

                        public static void Stay(string guest, int nights, int price)
                        {
                            string unit = nights == 1 ? "night" : "nights";
                            Console.WriteLine($"{guest} stays {nights} {unit} for {nights * price} gold.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla stays 1 night for 1 gold.\nBram stays 3 nights for 3 gold.\nCole stays 1 night for 2 gold.",
                MustContain = ["int nights = 1", "int price = NightPrice"],
                Hint = "A const counts as a compile-time constant, so it can be a default value.",
                Solution = """
                    Inn.Stay("Ayla");
                    Inn.Stay("Bram", 3);
                    Inn.Stay("Cole", price: 2);

                    static class Inn
                    {
                        public const int NightPrice = 1;

                        public static void Stay(string guest, int nights = 1, int price = NightPrice)
                        {
                            string unit = nights == 1 ? "night" : "nights";
                            Console.WriteLine($"{guest} stays {nights} {unit} for {nights * price} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The state line, your way",
                Prompt = """
                    Write this method:

                    ```
                    string StateLine(int health, int maxHealth, string resource = "Rage", int amount = 0, string intent = "")
                    ```

                    It returns `HP 84/120 | Rage 30` with the real values. When `intent` isn't empty, it adds ` | ` and the intent on the end. The five calls are already written. Read each one and work out which defaults it uses before you run it.
                    """,
                StarterCode = """
                    Console.WriteLine(StateLine(84, 120));
                    Console.WriteLine(StateLine(84, 120, amount: 30));
                    Console.WriteLine(StateLine(60, 140, "Mana", 75));
                    Console.WriteLine(StateLine(84, 120, amount: 30, intent: "The wolf crouches to pounce."));
                    Console.WriteLine(StateLine(intent: "The ogre raises its club.", health: 30, maxHealth: 200));

                    // Write StateLine here.
                    """,
                ExpectedOutput = "HP 84/120 | Rage 0\nHP 84/120 | Rage 30\nHP 60/140 | Mana 75\nHP 84/120 | Rage 30 | The wolf crouches to pounce.\nHP 30/200 | Rage 0 | The ogre raises its club.",
                MustContain = ["string StateLine(int health, int maxHealth, string resource = \"Rage\", int amount = 0, string intent = \"\")"],
                MustNotContain = ["HP 84", "Rage 30", "| Rage 0"],
                Hint = "Build the first part in a string variable. Only when intent isn't empty, add the rest with +=. Then return the variable.",
                Solution = """
                    Console.WriteLine(StateLine(84, 120));
                    Console.WriteLine(StateLine(84, 120, amount: 30));
                    Console.WriteLine(StateLine(60, 140, "Mana", 75));
                    Console.WriteLine(StateLine(84, 120, amount: 30, intent: "The wolf crouches to pounce."));
                    Console.WriteLine(StateLine(intent: "The ogre raises its club.", health: 30, maxHealth: 200));

                    string StateLine(int health, int maxHealth, string resource = "Rage", int amount = 0, string intent = "")
                    {
                        string line = $"HP {health}/{maxHealth} | {resource} {amount}";
                        if (intent != "")
                        {
                            line += $" | {intent}";
                        }
                        return line;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.7.d1",
                Prompt = "Should print `You rest for 6 hours.` The compiler says **CS1739: The best overload for 'Rest' does not have a parameter named 'hour'**.",
                BrokenCode = """
                    Rest(hour: 6);

                    void Rest(int hours = 8)
                    {
                        Console.WriteLine($"You rest for {hours} hours.");
                    }
                    """,
                ExpectedOutput = "You rest for 6 hours.",
                Hint = "A named argument must use the parameter's exact name. Compare the call with the header.",
                Solution = """
                    Rest(hours: 6);

                    void Rest(int hours = 8)
                    {
                        Console.WriteLine($"You rest for {hours} hours.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.7.d2",
                Prompt = "Should print `You rest for 8 hours.` The compiler says **CS1736: Default parameter value for 'hours' must be a compile-time constant**.",
                BrokenCode = """
                    int usualHours = 8;
                    Rest();

                    void Rest(int hours = usualHours)
                    {
                        Console.WriteLine($"You rest for {hours} hours.");
                    }
                    """,
                ExpectedOutput = "You rest for 8 hours.",
                Hint = "A variable's value is only known when the program runs, but a default has to be known when the call is compiled. Use the number itself.",
                Solution = """
                    Rest();

                    void Rest(int hours = 8)
                    {
                        Console.WriteLine($"You rest for {hours} hours.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `int hours = 8` in a parameter list do?",
                null,
                ["Makes hours optional, using 8 when the caller leaves it out", "Forces every caller to pass 8", "Sets hours to 8 even when the caller passes something else", "Declares a constant called hours"],
                0,
                "It's a default value. A caller can still pass any other number."),
            new QuizQuestion(
                "Where must optional parameters go?",
                null,
                ["After all the required ones", "Before all the required ones", "Anywhere in the list", "In a separate overload"],
                0,
                "Otherwise it's CS1737."),
            new QuizQuestion(
                "For `Buy(string item, int count = 1, bool haggle = false)`, which call buys 2 lanterns with haggling?",
                null,
                ["Buy(\"lantern\", 2, haggle: true)", "Buy(\"lantern\", haggle: true, 2)", "Buy(haggle: true, \"lantern\", 2)", "Buy(\"lantern\", true, 2)"],
                0,
                "Positional arguments first, in order, then named ones. The other calls put a positional argument after an out-of-position name (CS8323) or a bool where the int goes."),
            new QuizQuestion(
                "Why can't a default value be a variable?",
                null,
                ["The compiler writes the default into every call when it compiles it, so it must be a constant", "Variables are too slow", "Defaults must be strings", "It can, if the variable is declared first"],
                0,
                "That's CS1736. Use a literal or a const."),
            new QuizQuestion(
                "When does a named argument help most?",
                null,
                ["When a bare value like true or 12 wouldn't say what it means", "Never: names make calls slower", "Only when every argument is named", "Only in methods with one parameter"],
                0,
                "critical: true explains itself. A lone true doesn't."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.7.c1", "What is an optional parameter?", "A parameter with a default value in the header, like int hours = 8. Callers can leave it out, and it must come after the required parameters."),
            new RecapCard("1.9.7.c2", "What is a named argument?", "An argument with its parameter's name in front: Rest(hours: 4). It can skip optional parameters and makes bare values readable."),
            new RecapCard("1.9.7.c3", "What can a default value be?", "Only a compile-time constant: a literal, a const or null. The compiler copies it into every call that leaves the argument out."),
            new RecapCard("1.9.7.c4", "How do you skip an optional parameter in the middle?", "Name the ones after it: Buy(\"lantern\", haggle: true) leaves count at its default."),
        ],
    };

    private static LessonContent ExpressionBodiedMethods() => new()
    {
        LessonId = "1.9.8",
        Concept = """
            Many methods are a single `return` of a single expression. Braces, `return` and a semicolon wrap one small idea in four lines:

            ```
            int CriticalHit(int damage)
            {
                return damage * 2;
            }
            ```

            When a method's whole body is one expression, C# lets you write it with an arrow, `=>`, instead:

            ```
            int CriticalHit(int damage) => damage * 2;
            ```

            This is an **expression-bodied method**. It means exactly the same as the block version: the expression after `=>` is worked out and returned. There's no `return` keyword and no braces, and the semicolon goes at the very end. Read `=>` as "is": "the critical hit is damage times two".

            Think of a signpost compared with a guidebook. Some directions need a page of steps. Others fit on a signpost: "Saltmarsh, 3 miles". When the answer fits on a sign, a sign is clearer than a book.

            **Void methods can use it too,** as long as the expression is something that could stand as a statement on its own, such as a method call:

            ```
            void Shout(string text) => Console.WriteLine($"{text.ToUpper()}!");
            ```

            **Decisions in one expression.** The conditional operator (lesson 1.7.4) and switch expressions (lesson 1.7.6) turn a decision into a single expression, so they make many methods one-liners:

            ```
            bool IsAlive(int health) => health > 0;

            string Plural(int count, string word) => count == 1 ? word : word + "s";

            string Band(int level) => level switch
            {
                <= 9 => "Starter lands",
                <= 19 => "The middle kingdoms",
                _ => "The far frontier",
            };
            ```

            **When to use it.** Use `=>` when the method is one expression that reads at a glance. Use a block body when the method needs several steps, a loop, its own variables, or a guard clause. A one-liner that scrolls off the screen, or that needs three conditional operators in a row, is harder to read than the block it replaced, so turn it back into a block.

            **Where else you'll see `=>`.** The same arrow appears in switch expression arms, in computed properties (lesson 2.2.6) and in lambdas (unit 3.6). The idea is always the same: what's on the right is the result.

            **Common errors:**

            - **CS1525: Invalid expression term 'return'**: writing `=> return damage * 2;`. After `=>`, the expression is the result. Leave `return` out.
            - **CS1002: ; expected**: the semicolon at the end is missing.
            - **CS0201**: a void method whose expression is just a value, like `void Heal(int health) => health + 10;`. A void method's expression must do something.
            - **CS0029**: the expression's type doesn't match the return type, just as with `return`.
            """,
        UnderTheHood = """
            Expression bodies are pure syntax. The compiler turns `int CriticalHit(int damage) => damage * 2;` into exactly the same IL as the block version with `return`. Nothing is faster or slower, and nothing changes at run time. Choosing between them is only about how the code reads.

            For a method with a return type, the compiler treats the expression as `return expression;`, so all the usual rules apply: the value must convert to the return type, or it's CS0029.

            For a void method, the compiler treats it as `expression;`, an ordinary statement. That's why the expression must be one that's allowed to stand alone as a statement: a call, an assignment, an increment, or `new` (the CS0201 list from lesson 1.2.1). If the expression is a call to a method that returns a value, such as `void Log() => CountGold();`, the value is thrown away with a `pop`, exactly as if you'd written the call on its own line.

            Expression-bodied methods arrived in C# 6, in 2015, along with expression-bodied read-only properties. C# 7 extended the arrow to constructors, finalizers and property accessors, which you'll meet in Part 2.

            A switch expression after `=>` is still one expression, however many lines it spans. The compiler builds it as a series of tests that each produce a value, and the method returns whichever value the matching arm produced.
            """,
        Examples =
        [
            new WorkedExample(
                "From block to arrow",
                """
                Console.WriteLine(CriticalHit(9));
                Console.WriteLine(IsAlive(0));
                Shout("charge");

                int CriticalHit(int damage) => damage * 2;

                bool IsAlive(int health) => health > 0;

                void Shout(string text) => Console.WriteLine($"{text.ToUpper()}!");
                """,
                """
                Three methods, one line each.

                - `CriticalHit` returns `damage * 2`, so the first line prints `18`.
                - `IsAlive` returns the comparison `health > 0`, which is false for 0, so the second line prints `False`.
                - `Shout` is void. Its expression is a call to `WriteLine`, which is allowed to stand alone, so it prints `CHARGE!`.

                Try rewriting `IsAlive` as a block with braces and `return`. Run it again: the output is identical, because the compiler makes the same code from both.
                """),
            new WorkedExample(
                "Decisions in one expression",
                """
                Console.WriteLine(Band(4));
                Console.WriteLine(Band(15));
                Console.WriteLine(Band(42));
                Console.WriteLine(Plural(1, "potion"));
                Console.WriteLine(Plural(3, "potion"));

                string Band(int level) => level switch
                {
                    <= 9 => "Starter lands",
                    <= 19 => "The middle kingdoms",
                    _ => "The far frontier",
                };

                string Plural(int count, string word) => count == 1 ? $"1 {word}" : $"{count} {word}s";
                """,
                """
                - `Band` is a switch expression after the arrow. The arms are checked from the top, so level 4 gets `Starter lands`, 15 gets `The middle kingdoms`, and 42 falls through to `_`. Notice the semicolon after the closing brace: it ends the method.
                - `Plural` uses the conditional operator. One potion is `1 potion`, and three are `3 potions`.

                A switch expression spread over several lines is still one expression, so it's still a fine expression body. Try adding an arm for `<= 29` above the `_` arm.
                """),
            new WorkedExample(
                "Small methods building on each other",
                """
                int health = MaxHealth(5, 7);
                Console.WriteLine($"Max health: {health}");
                Console.WriteLine($"A potion heals {PotionHeal(health)}.");

                int MaxHealth(int level, int vigour) => 60 + level * 14 + vigour * 10;

                int PotionHeal(int maxHealth) => maxHealth * 3 / 10;
                """,
                """
                Each formula gets a name, and each name is one line long.

                1. `MaxHealth(5, 7)` is 60 + 70 + 70, so 200.
                2. `PotionHeal(200)` is 30% of it: 600 / 10 is 60.

                Lines like these read almost like a design document: "max health is 60 plus level times 14 plus vigour times 10". When a rule changes, there's exactly one short line to change. Try a hero at level 12 with 9 vigour.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Square(Square(2)));

                int Square(int n) => n * n;
                """,
                "What does this print?",
                ["16", "4", "8", "An error, because => methods can't be nested"],
                0,
                "The inner call returns 4, and the outer call returns 4 × 4. An expression-bodied method is called like any other."),
            new PredictQuestion(
                """
                Console.WriteLine(Half(9));

                int Half(int n) => return n / 2;
                """,
                "What happens?",
                ["Error CS1525, because return isn't allowed after =>", "It prints 4", "It prints 4.5", "It prints nothing"],
                0,
                "After =>, the expression itself is the result. Write int Half(int n) => n / 2;"),
            new PredictQuestion(
                """
                Console.WriteLine(Label(0));
                Console.WriteLine(Label(-3));

                string Label(int change) => change > 0 ? "gain" : change < 0 ? "loss" : "even";
                """,
                "What does this print?",
                ["even, then loss", "gain, then loss", "loss, then even", "even, then even"],
                0,
                "0 isn't above or below 0, so it's even. -3 isn't above 0 but is below, so it's loss. Readable at this size, but one more choice and a switch would be clearer."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.8.e1",
                Tier = ExerciseTier.Core,
                Title = "From block to arrow",
                Prompt = "Rested heroes earn 50% more XP from fights. Rewrite `RestedXp` as an expression-bodied method with `=>`. The output stays `60` and `37`.",
                StarterCode = """
                    Console.WriteLine(RestedXp(40));
                    Console.WriteLine(RestedXp(25));

                    int RestedXp(int xp)
                    {
                        return xp * 3 / 2;
                    }
                    """,
                ExpectedOutput = "60\n37",
                MustContain = ["int RestedXp(int xp) =>"],
                MustNotContain = ["return"],
                Hint = "Keep the header, then replace the braces and the return with => and the expression, and end with a semicolon.",
                Solution = """
                    Console.WriteLine(RestedXp(40));
                    Console.WriteLine(RestedXp(25));

                    int RestedXp(int xp) => xp * 3 / 2;
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e2",
                Tier = ExerciseTier.Core,
                Title = "A one-line question",
                Prompt = "Write `bool CanAfford(int gold, int price)` as an expression-bodied method that's true when the gold covers the price. The program should print `True` and then `False`.",
                StarterCode = """
                    Console.WriteLine(CanAfford(14, 12));
                    Console.WriteLine(CanAfford(5, 8));

                    // Write CanAfford here.
                    """,
                ExpectedOutput = "True\nFalse",
                MustContain = ["bool CanAfford(int gold, int price) =>"],
                MustNotContain = ["return", "if"],
                Hint = "A comparison is already a bool, so a comparison can be the whole body.",
                Solution = """
                    Console.WriteLine(CanAfford(14, 12));
                    Console.WriteLine(CanAfford(5, 8));

                    bool CanAfford(int gold, int price) => gold >= price;
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e3",
                Tier = ExerciseTier.Core,
                Title = "A void one-liner",
                Prompt = "Rewrite `Announce` as an expression-bodied method. It's void, and its one statement is a call, so it can use `=>`. The output stays `Ayla enters the arena!` and `Grek enters the arena!`",
                StarterCode = """
                    Announce("Ayla");
                    Announce("Grek");

                    void Announce(string name)
                    {
                        Console.WriteLine($"{name} enters the arena!");
                    }
                    """,
                ExpectedOutput = "Ayla enters the arena!\nGrek enters the arena!",
                MustContain = ["void Announce(string name) =>"],
                Hint = "Everything between the braces, minus its semicolon, goes after the arrow. Then put the semicolon on the end.",
                Solution = """
                    Announce("Ayla");
                    Announce("Grek");

                    void Announce(string name) => Console.WriteLine($"{name} enters the arena!");
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e4",
                Tier = ExerciseTier.Core,
                Title = "No return after the arrow",
                Prompt = "The compiler says **CS1525: Invalid expression term 'return'**. Fix the method so the program prints `12` and `4`.",
                StarterCode = """
                    Console.WriteLine(SplitLoot(25));
                    Console.WriteLine(SplitLoot(8));

                    int SplitLoot(int gold) => return gold / 2;
                    """,
                ExpectedOutput = "12\n4",
                MustNotContain = ["return"],
                Hint = "After =>, the expression is already the result.",
                Solution = """
                    Console.WriteLine(SplitLoot(25));
                    Console.WriteLine(SplitLoot(8));

                    int SplitLoot(int gold) => gold / 2;
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A switch for a body",
                Prompt = "Loot rarity comes from a roll of 1 to 100: up to 55 is `Common`, up to 85 is `Uncommon`, up to 96 is `Rare`, and anything higher is `Epic`. Rewrite `RarityFor` as an expression-bodied method whose body is a switch expression. The output mustn't change.",
                StarterCode = """
                    Console.WriteLine(RarityFor(12));
                    Console.WriteLine(RarityFor(70));
                    Console.WriteLine(RarityFor(90));
                    Console.WriteLine(RarityFor(99));
                    Console.WriteLine(RarityFor(56));

                    string RarityFor(int roll)
                    {
                        if (roll <= 55)
                        {
                            return "Common";
                        }
                        if (roll <= 85)
                        {
                            return "Uncommon";
                        }
                        if (roll <= 96)
                        {
                            return "Rare";
                        }
                        return "Epic";
                    }
                    """,
                ExpectedOutput = "Common\nUncommon\nRare\nEpic\nUncommon",
                MustContain = ["=> roll switch"],
                MustNotContain = ["return", "if"],
                Hint = "Each if becomes an arm with a relational pattern, in the same order, and the last return becomes the _ arm. Don't forget the semicolon after the closing brace.",
                Solution = """
                    Console.WriteLine(RarityFor(12));
                    Console.WriteLine(RarityFor(70));
                    Console.WriteLine(RarityFor(90));
                    Console.WriteLine(RarityFor(99));
                    Console.WriteLine(RarityFor(56));

                    string RarityFor(int roll) => roll switch
                    {
                        <= 55 => "Common",
                        <= 85 => "Uncommon",
                        <= 96 => "Rare",
                        _ => "Epic",
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Which ones fit on a line?",
                Prompt = "`ShowHero` needs two steps, so it keeps its block body. Write the two formulas it uses as expression-bodied methods: `int MaxHealth(int level, int vigour)`, which is `60 + level * 14 + vigour * 10`, and `int PotionHeal(int maxHealth)`, which is 30% of it, `maxHealth * 3 / 10`.",
                StarterCode = """
                    ShowHero(5, 7);
                    ShowHero(12, 9);

                    void ShowHero(int level, int vigour)
                    {
                        int health = MaxHealth(level, vigour);
                        Console.WriteLine($"Level {level}, vigour {vigour}: {health} health, potions heal {PotionHeal(health)}");
                    }

                    // Write MaxHealth and PotionHeal here.
                    """,
                ExpectedOutput = "Level 5, vigour 7: 200 health, potions heal 60\nLevel 12, vigour 9: 318 health, potions heal 95",
                MustContain = ["int MaxHealth(int level, int vigour) =>", "int PotionHeal(int maxHealth) =>"],
                MustNotContain = ["200", "318", "95"],
                Hint = "Each formula is one expression, so each method is one line: header, =>, formula, semicolon.",
                Solution = """
                    ShowHero(5, 7);
                    ShowHero(12, 9);

                    void ShowHero(int level, int vigour)
                    {
                        int health = MaxHealth(level, vigour);
                        Console.WriteLine($"Level {level}, vigour {vigour}: {health} health, potions heal {PotionHeal(health)}");
                    }

                    int MaxHealth(int level, int vigour) => 60 + level * 14 + vigour * 10;

                    int PotionHeal(int maxHealth) => maxHealth * 3 / 10;
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Too much for one line",
                Prompt = "This one-liner works, but three conditional operators in a row are hard to read. Rewrite `Verdict` as a block body with guard clauses: an `if` and a `return` for each case, then a final `return \"Unhurt\";`. Don't use `?` or `=>`. The output mustn't change.",
                StarterCode = """
                    Console.WriteLine(Verdict(100, 100));
                    Console.WriteLine(Verdict(20, 100));
                    Console.WriteLine(Verdict(0, 100));
                    Console.WriteLine(Verdict(70, 100));

                    string Verdict(int health, int max) => health <= 0 ? "Fallen" : health * 4 < max ? "Badly wounded" : health < max ? "Wounded" : "Unhurt";
                    """,
                ExpectedOutput = "Unhurt\nBadly wounded\nFallen\nWounded",
                MustContain = ["return \"Fallen\";", "return \"Unhurt\";"],
                MustNotContain = ["?", "=>"],
                Hint = "Take the choices in the same order as the one-liner: fallen first, then badly wounded, then wounded. Whatever's left is unhurt.",
                Solution = """
                    Console.WriteLine(Verdict(100, 100));
                    Console.WriteLine(Verdict(20, 100));
                    Console.WriteLine(Verdict(0, 100));
                    Console.WriteLine(Verdict(70, 100));

                    string Verdict(int health, int max)
                    {
                        if (health <= 0)
                        {
                            return "Fallen";
                        }
                        if (health * 4 < max)
                        {
                            return "Badly wounded";
                        }
                        if (health < max)
                        {
                            return "Wounded";
                        }
                        return "Unhurt";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quest log",
                Prompt = """
                    Quest IDs tell the truth: `Z04-Q012` is zone 4, quest 12. Write three expression-bodied methods:

                    - `string QuestId(int zone, int quest)` returns the ID, with the zone as 2 digits and the quest as 3 (lesson 1.6.4's `D2` and `D3` formats).
                    - `string Kind(int xpPercent)` returns `Main` for 18% of a level or more, `Hidden` for 11 or more, `Side` for 5 or more, and `Repeatable` below that. Use a switch expression.
                    - `void LogQuest(int zone, int quest, string title, int xpPercent)` prints `Z04-Q012 [Main] The Drowned Bell`, using the other two.
                    """,
                StarterCode = """
                    LogQuest(4, 12, "The Drowned Bell", 20);
                    LogQuest(4, 37, "Eel Pie for Old Marn", 8);
                    LogQuest(11, 5, "Whispers Under the Mill", 12);
                    LogQuest(2, 140, "Fresh Pelts", 3);

                    // Write QuestId, Kind and LogQuest here, each with =>.
                    """,
                ExpectedOutput = "Z04-Q012 [Main] The Drowned Bell\nZ04-Q037 [Side] Eel Pie for Old Marn\nZ11-Q005 [Hidden] Whispers Under the Mill\nZ02-Q140 [Repeatable] Fresh Pelts",
                MustContain = ["string QuestId(int zone, int quest) =>", "string Kind(int xpPercent) =>", "void LogQuest(int zone, int quest, string title, int xpPercent) =>"],
                MustNotContain = ["return", "Z04", "Z11"],
                Hint = "QuestId is one interpolated string with a D format in each hole. Kind's arms run from the highest threshold down. LogQuest's body is a single WriteLine that calls the other two.",
                Solution = """
                    LogQuest(4, 12, "The Drowned Bell", 20);
                    LogQuest(4, 37, "Eel Pie for Old Marn", 8);
                    LogQuest(11, 5, "Whispers Under the Mill", 12);
                    LogQuest(2, 140, "Fresh Pelts", 3);

                    string QuestId(int zone, int quest) => $"Z{zone:D2}-Q{quest:D3}";

                    string Kind(int xpPercent) => xpPercent switch
                    {
                        >= 18 => "Main",
                        >= 11 => "Hidden",
                        >= 5 => "Side",
                        _ => "Repeatable",
                    };

                    void LogQuest(int zone, int quest, string title, int xpPercent) =>
                        Console.WriteLine($"{QuestId(zone, quest)} [{Kind(xpPercent)}] {title}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.8.d1",
                Prompt = "Should print `12`. The compiler says **CS1002: ; expected**.",
                BrokenCode = """
                    Console.WriteLine(Triple(4));

                    int Triple(int n) => n * 3
                    """,
                ExpectedOutput = "12",
                Hint = "An expression-bodied method has no braces to close it, so what marks its end?",
                Solution = """
                    Console.WriteLine(Triple(4));

                    int Triple(int n) => n * 3;
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.8.d2",
                Prompt = "Should print `Healed to 60.` The compiler reports **CS0201: Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement** on the method's line, and another error where it's called. The method is meant to work out the new health and hand it back.",
                BrokenCode = """
                    Console.WriteLine($"Healed to {Heal(50)}.");

                    void Heal(int health) => health + 10;
                    """,
                ExpectedOutput = "Healed to 60.",
                Hint = "A void method's expression is treated as a statement, and a sum on its own does nothing. Which return type would make the sum the result?",
                Solution = """
                    Console.WriteLine($"Healed to {Heal(50)}.");

                    int Heal(int health) => health + 10;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is `int Twice(int n) => n * 2;` the same as?",
                null,
                ["int Twice(int n) { return n * 2; }", "int Twice(int n) { n * 2; }", "A variable called Twice that holds n * 2", "A loop that doubles n"],
                0,
                "For a method with a return type, the expression after => is what it returns."),
            new QuizQuestion(
                "When should a method keep its block body instead of using `=>`?",
                null,
                ["When it needs several steps, a loop, its own variables or a guard clause", "Whenever it returns a bool", "Whenever it's void", "Never: => is always better"],
                0,
                "=> is for one expression that reads at a glance. Anything bigger reads better as a block."),
            new QuizQuestion(
                "What's wrong with `int Half(int n) => return n / 2;`?",
                null,
                ["return isn't allowed after =>, because the expression is already the result (CS1525)", "The semicolon is in the wrong place", "Expression-bodied methods can't divide", "Nothing: it compiles"],
                0,
                "Write int Half(int n) => n / 2;"),
            new QuizQuestion(
                "Can a void method use `=>`?",
                null,
                ["Yes, when the expression can stand as a statement, such as a call", "No, never", "Only with return; after the arrow", "Only inside a class"],
                0,
                "void Shout(string text) => Console.WriteLine(text); is fine. void Heal(int h) => h + 10; is CS0201."),
            new QuizQuestion(
                "Is an expression-bodied method faster than the same method with a block body?",
                null,
                ["No: the compiler produces the same code for both", "Yes, because there's no return", "Yes, because it's one line", "No: it's slower, because of the arrow"],
                0,
                "It's only a different way to write the same thing. Pick whichever reads better."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.8.c1", "What is an expression-bodied method?", "A method whose body is one expression after =>, like int Twice(int n) => n * 2; It means the same as a block with return."),
            new RecapCard("1.9.8.c2", "When should you use =>?", "When the whole method is one short expression that reads at a glance. Use a block body for several steps, loops or guard clauses."),
            new RecapCard("1.9.8.c3", "Can void methods be expression-bodied?", "Yes, when the expression could stand alone as a statement, such as a call: void Shout(string s) => Console.WriteLine(s);"),
            new RecapCard("1.9.8.c4", "What makes many methods one-liners?", "The conditional operator ?: and switch expressions, which turn a decision into a single expression."),
        ],
    };
}
