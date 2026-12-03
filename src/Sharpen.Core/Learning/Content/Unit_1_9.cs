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
        LocalFunctions(),
        ScopeAndLifetime(),
        RefOutAndIn(),
        ParamsAndParamsCollections(),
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

    private static LessonContent LocalFunctions() => new()
    {
        LessonId = "1.9.9",
        Concept = """
            A **local function** is a method declared inside another method. It belongs to the method around it, its **enclosing method**, and only code inside that method can call it.

            You've been writing local functions since lesson 1.9.1. The methods at the bottom of a top-level file live inside the hidden `<Main>$` method (lesson 1.2.4), so every one of them is a local function. Now you'll put them inside your own methods too:

            ```
            static class Shop
            {
                public static void ShowStock()
                {
                    Line();
                    Console.WriteLine("Bram's Forge");
                    Line();

                    void Line() => Console.WriteLine("~~~~~~~~~~~~");
                }
            }
            ```

            `Line` is a helper that only `ShowStock` needs, so it lives inside `ShowStock`. Nothing else in the program can call it, and the class's list of methods stays short.

            Think of a blacksmith's tongs. They hang beside her forge, not in the town square, because she's the only one who uses them. Nobody walking through the square ever has to wonder what they're for.

            **Capturing.** A local function can use the variables and parameters of its enclosing method. This is called **capturing** them:

            ```
            void Fight(string hero, int health)
            {
                TakeHit(12);
                TakeHit(30);

                void TakeHit(int damage)
                {
                    health -= damage;
                    Console.WriteLine($"{hero} takes {damage}. Health: {health}");
                }
            }
            ```

            `TakeHit` reads `hero` and changes `health`, and both belong to `Fight`. It uses the real variables, not copies, so the change to `health` is still there after `TakeHit` returns.

            That answers the puzzle from lesson 1.9.3. A method at the bottom of a top-level file can use the program's variables because those variables are locals of `<Main>$`, and the method is a local function inside it.

            **Static local functions.** Put `static` in front of a local function and it can't capture anything: every value it uses must come in through its parameters. Using an outer variable is **CS8421: A static local function cannot contain a reference to 'health'**. When a function doesn't need its surroundings, mark it `static`. Its header then tells the whole story, and the compiler stops it reaching out by accident.

            **The rules:**

            1. A local function can be declared anywhere in its enclosing method's body, and called from above its declaration. Most people put them at the end, after the code that uses them.
            2. Only code inside the enclosing method can call it. Anywhere else, its name doesn't exist: **CS0103**.
            3. It can't be `public` or `private`. It's already as private as anything can be.
            4. Two local functions in the same method can't share a name, so local functions can't be overloaded (**CS0128**, lesson 1.9.6). Local functions in different methods can have the same name without any clash.

            **When to use one.** Use a local function for a helper that only one method needs, especially a small step that the method repeats. Make it `static` unless it really needs the method's variables. If several methods need the helper, it belongs beside them, not inside one of them.

            **Common errors:**

            - **CS0103**: calling a local function from outside its enclosing method.
            - **CS8421**: a static local function using a variable from outside.
            - **CS0128**: two local functions with the same name in one method.
            - Warning **CS8321**: a local function that's never called.
            """,
        UnderTheHood = """
            The runtime has no idea what a local function is. The compiler turns each one into an ordinary private method of the class around it, with a made-up name built from both method names and characters you can't type, so nothing else can call it. A call to it is an ordinary `call` instruction, like a call to any other method.

            **How capturing works.** A captured variable can't stay a plain local of the enclosing method, because two methods need to reach it. So the compiler moves it into a small hidden struct, often called a **closure**. The enclosing method keeps that struct in its own stack frame, and passes it to the local function by reference as an extra, hidden argument. Both methods then read and write the same storage, which is why `health -= damage` inside `TakeHit` changes `Fight`'s `health`. Lesson 1.9.11 shows passing by reference properly.

            Because the struct stays in the enclosing method's frame, capturing in a local function costs no extra memory on the heap. Lambdas (unit 3.6) can capture too, but a lambda can outlive the method that made it, so the variables it captures have to move to the heap instead.

            **Static local functions** get no hidden struct at all. The compiler checks that the body only uses its parameters, its own locals and other static things, and reports CS8421 otherwise. What comes out is exactly the method you'd get if you'd written it with those parameters anywhere else.

            The top-level file works the same way. When a method at the bottom changes `gold`, the compiler has moved `gold` into a hidden struct in `<Main>$`'s frame and handed the method a reference to it.
            """,
        Examples =
        [
            new WorkedExample(
                "A helper only one method can see",
                """
                Shop.ShowStock();

                static class Shop
                {
                    public static void ShowStock()
                    {
                        Line();
                        Console.WriteLine("Bram's Forge");
                        Line();
                        Console.WriteLine("Iron sword: 12 gold");
                        Console.WriteLine("Oak shield: 8 gold");
                        Line();

                        void Line() => Console.WriteLine("~~~~~~~~~~~~");
                    }
                }
                """,
                """
                `ShowStock` is a public method of the class `Shop`, and `Line` is a local function inside it.

                - The three `Line();` calls come before the declaration. Like the methods at the bottom of a top-level file, a local function can be called from anywhere in its enclosing method.
                - `Line` uses none of `ShowStock`'s variables. It needs nothing from outside.
                - The top-level code can call `Shop.ShowStock()`, but it can't call `Line`.

                Try adding `Shop.Line();` as the first line of the program, and read the error: **CS0117**, 'Shop' does not contain a definition for 'Line'. As far as the class is concerned, `Line` doesn't exist. It lives inside `ShowStock`.
                """),
            new WorkedExample(
                "Capturing the method's variables",
                """
                Fight("Ayla", 100);

                void Fight(string hero, int health)
                {
                    TakeHit(12);
                    TakeHit(30);
                    Console.WriteLine($"{hero} ends the fight on {health}.");

                    void TakeHit(int damage)
                    {
                        health -= damage;
                        Console.WriteLine($"{hero} takes {damage}. Health: {health}");
                    }
                }
                """,
                """
                `TakeHit` is a local function inside `Fight`, and `Fight` is itself a local function of the top-level code. Local functions can nest.

                1. `Fight("Ayla", 100)` starts with `hero` as `"Ayla"` and `health` as 100.
                2. `TakeHit(12)` captures both. It takes 12 from `Fight`'s own `health` and prints `Ayla takes 12. Health: 88`.
                3. `TakeHit(30)` takes 30 more: `Health: 58`.
                4. Back in `Fight`, `health` really is 58, so the last line says `Ayla ends the fight on 58.`

                Compare that with lesson 1.9.3, where changing a parameter never reached the caller. A captured variable isn't a copy: `TakeHit` reaches the original. Try putting `static` in front of `void TakeHit` and read the CS8421 error.
                """),
            new WorkedExample(
                "Top-level methods capture too",
                """
                int gold = 20;
                Spend(5);
                Spend(8);
                Console.WriteLine($"Gold left: {gold}");

                void Spend(int amount)
                {
                    gold -= amount;
                    Console.WriteLine($"You spend {amount}. Purse: {gold}");
                }
                """,
                """
                `Spend` is never given `gold`, yet it changes it.

                - `gold` is a local variable of the hidden `<Main>$`, and `Spend` is a local function inside `<Main>$`, so `Spend` captures it.
                - The first call takes 5, leaving 15. The second takes 8, leaving 7.
                - The last line reads the same variable, so it prints `Gold left: 7`.

                It's handy, but look at the call `Spend(5);` on its own: nothing there says `gold` will change. For anything bigger than a small helper, lesson 1.9.4's style reads better: pass the value in and hand the new one back, as in `gold = Spend(gold, 5);`.
                """),
            new WorkedExample(
                "Static local functions",
                """
                int heroLevel = 5;
                int heroVigour = 7;
                int health = MaxHealth(heroLevel, heroVigour);
                Console.WriteLine($"Health: {health}, potions heal {PotionHeal(health)}");

                static int MaxHealth(int level, int vigour) => 60 + level * 14 + vigour * 10;

                static int PotionHeal(int maxHealth) => maxHealth * 3 / 10;
                """,
                """
                Both methods are `static`, so they can't capture `heroLevel`, `heroVigour` or `health`. Everything they use comes in through their brackets.

                - `MaxHealth(heroLevel, heroVigour)` passes the values in and returns 60 + 70 + 70, which is 200.
                - `PotionHeal(health)` returns 30% of it: 60.

                Reading just the header `static int PotionHeal(int maxHealth)`, you know everything the method depends on. Try changing its body to `health * 3 / 10`: the compiler stops you with CS8421, because `health` belongs to the top-level code.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int arrows = 10;
                Shoot();
                Shoot();
                Console.WriteLine(arrows);

                void Shoot() => arrows--;
                """,
                "What does this print?",
                ["8", "10", "9", "An error, because Shoot can't see arrows"],
                0,
                "Shoot is a local function of the top-level code, so it captures arrows itself, not a copy. Two calls take it from 10 to 8."),
            new PredictQuestion(
                """
                Greet();
                Say("Farewell!");

                void Greet()
                {
                    Say("Hail!");

                    void Say(string text) => Console.WriteLine(text);
                }
                """,
                "What happens?",
                ["Error CS0103, because Say belongs to Greet and the top-level code can't see it", "It prints Hail! and then Farewell!", "It prints Hail! only", "It prints Farewell! and then Hail!"],
                0,
                "A local function can only be called from inside its enclosing method. Move Say to the bottom of the file and both calls work."),
            new PredictQuestion(
                """
                int bonus = 3;
                Console.WriteLine(Boost(10));

                static int Boost(int value) => value + bonus;
                """,
                "What happens?",
                ["Error CS8421, because a static local function can't use bonus from outside", "It prints 13", "It prints 10", "Error CS0103, because bonus is declared above Boost"],
                0,
                "static means no capturing. Pass bonus in as a second parameter, or remove static."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Keep the helper close",
                Prompt = "Inside `Show`, write a local function `void Option(int number, string text)` that prints a line like `1) Attack`. Then call it three times, so the menu prints `1) Attack`, `2) Defend` and `3) Flee` under the question.",
                StarterCode = """
                    Menu.Show();

                    static class Menu
                    {
                        public static void Show()
                        {
                            Console.WriteLine("What will you do?");
                            // Call Option three times, then write Option below.
                        }
                    }
                    """,
                ExpectedOutput = "What will you do?\n1) Attack\n2) Defend\n3) Flee",
                MustContain = ["void Option(int number, string text)", "Option(3, \"Flee\")"],
                MustNotContain = ["1) Attack"],
                Hint = "The local function goes inside Show's braces, after the three calls. Its body is one WriteLine, with the number and the text in an interpolated string.",
                Solution = """
                    Menu.Show();

                    static class Menu
                    {
                        public static void Show()
                        {
                            Console.WriteLine("What will you do?");
                            Option(1, "Attack");
                            Option(2, "Defend");
                            Option(3, "Flee");

                            void Option(int number, string text) => Console.WriteLine($"{number}) {text}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Spend from the purse",
                Prompt = "`Buy` sits at the bottom of the file, so it's a local function of the top-level code and can use `gold`. Make it take the price from `gold` with `-=`, then print `You buy the rope. Gold: 26` with the real item and gold.",
                StarterCode = """
                    int gold = 30;
                    Buy("rope", 4);
                    Buy("lantern", 11);
                    Console.WriteLine($"Gold left: {gold}");

                    void Buy(string item, int price)
                    {
                        // Take the price from gold, then print the line.
                    }
                    """,
                ExpectedOutput = "You buy the rope. Gold: 26\nYou buy the lantern. Gold: 15\nGold left: 15",
                MustContain = ["gold -= price;"],
                MustNotContain = ["26", "15"],
                Hint = "Buy doesn't need gold as a parameter: it can reach the program's own variable. Change gold first, then print it.",
                Solution = """
                    int gold = 30;
                    Buy("rope", 4);
                    Buy("lantern", 11);
                    Console.WriteLine($"Gold left: {gold}");

                    void Buy(string item, int price)
                    {
                        gold -= price;
                        Console.WriteLine($"You buy the {item}. Gold: {gold}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Out of reach",
                Prompt = "The compiler says **CS0103: The name 'Ring' does not exist in the current context**. `Ring` is declared inside `OpenShop`, so only `OpenShop` can call it. The top-level code needs it too, so move `Ring` out to the bottom of the file, where both can reach it. The program should print `Ding!`, `The shop is open.`, `Ding!` and `The shop is closed.`",
                StarterCode = """
                    OpenShop();
                    Ring();
                    Console.WriteLine("The shop is closed.");

                    void OpenShop()
                    {
                        Ring();
                        Console.WriteLine("The shop is open.");

                        void Ring() => Console.WriteLine("Ding!");
                    }
                    """,
                ExpectedOutput = "Ding!\nThe shop is open.\nDing!\nThe shop is closed.",
                MustContain = ["void Ring()"],
                Hint = "Cut the whole Ring line out of OpenShop's braces and paste it below OpenShop's closing brace. OpenShop can still call it there.",
                Solution = """
                    OpenShop();
                    Ring();
                    Console.WriteLine("The shop is closed.");

                    void OpenShop()
                    {
                        Ring();
                        Console.WriteLine("The shop is open.");
                    }

                    void Ring() => Console.WriteLine("Ding!");
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Make it static",
                Prompt = "`Critical` quietly uses `critMultiplier` from the top-level code. Make it a static local function that gets everything through its brackets: add `static`, add a second parameter `int multiplier`, and pass `critMultiplier` in both calls. The output stays `18` and `28`.",
                StarterCode = """
                    int critMultiplier = 2;
                    Console.WriteLine(Critical(9));
                    Console.WriteLine(Critical(14));

                    int Critical(int damage) => damage * critMultiplier;
                    """,
                ExpectedOutput = "18\n28",
                MustContain = ["static int Critical(int damage, int multiplier)", "Critical(14, critMultiplier)"],
                Hint = "Once it's static, the compiler won't let it see critMultiplier, so the value has to arrive as an argument. Use the new parameter in the body.",
                Solution = """
                    int critMultiplier = 2;
                    Console.WriteLine(Critical(9, critMultiplier));
                    Console.WriteLine(Critical(14, critMultiplier));

                    static int Critical(int damage, int multiplier) => damage * multiplier;
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Hit until it falls",
                Prompt = "`Fight` loops until the foe's health reaches 0. Inside `Fight`, write a local function `void Hit(int amount)`. It takes `amount` from `foeHealth`, never going below 0 (use `Math.Max`), then prints `The wolf takes 12. Health: 28` with the real name and numbers. It changes `Fight`'s own `foeHealth`, which is what ends the loop.",
                StarterCode = """
                    Fight("wolf", 40, 12);

                    void Fight(string foe, int foeHealth, int damage)
                    {
                        int round = 1;
                        while (foeHealth > 0)
                        {
                            Console.Write($"Round {round}: ");
                            Hit(damage);
                            round++;
                        }
                        Console.WriteLine($"The {foe} falls.");

                        // Write Hit here.
                    }
                    """,
                ExpectedOutput = "Round 1: The wolf takes 12. Health: 28\nRound 2: The wolf takes 12. Health: 16\nRound 3: The wolf takes 12. Health: 4\nRound 4: The wolf takes 12. Health: 0\nThe wolf falls.",
                MustContain = ["void Hit(int amount)", "Math.Max("],
                MustNotContain = ["Health: 28"],
                Hint = "Hit can read and change foeHealth and foe without being given them, because they belong to Fight. Math.Max(foeHealth - amount, 0) never goes below 0.",
                Solution = """
                    Fight("wolf", 40, 12);

                    void Fight(string foe, int foeHealth, int damage)
                    {
                        int round = 1;
                        while (foeHealth > 0)
                        {
                            Console.Write($"Round {round}: ");
                            Hit(damage);
                            round++;
                        }
                        Console.WriteLine($"The {foe} falls.");

                        void Hit(int amount)
                        {
                            foeHealth = Math.Max(foeHealth - amount, 0);
                            Console.WriteLine($"The {foe} takes {amount}. Health: {foeHealth}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Static where you can",
                Prompt = "Add `static` to every local function that doesn't use a variable from the top-level code. One of them can't be static: it uses `heroName`, and the compiler would say **CS8421**. Leave that one as it is. The output doesn't change.",
                StarterCode = """
                    string heroName = "Ayla";
                    int health = MaxHealth(5, 7);
                    Introduce(health);
                    Console.WriteLine($"Each potion heals {PotionHeal(health)}.");

                    int MaxHealth(int level, int vigour) => 60 + level * 14 + vigour * 10;

                    int PotionHeal(int maxHealth) => maxHealth * 3 / 10;

                    void Introduce(int maxHealth) => Console.WriteLine($"{heroName} has {maxHealth} health.");
                    """,
                ExpectedOutput = "Ayla has 200 health.\nEach potion heals 60.",
                MustContain = ["static int MaxHealth(", "static int PotionHeal("],
                MustNotContain = ["static void Introduce"],
                Hint = "Read each body and ask: does it use any name that isn't its own parameter? Only one of them does.",
                Solution = """
                    string heroName = "Ayla";
                    int health = MaxHealth(5, 7);
                    Introduce(health);
                    Console.WriteLine($"Each potion heals {PotionHeal(health)}.");

                    static int MaxHealth(int level, int vigour) => 60 + level * 14 + vigour * 10;

                    static int PotionHeal(int maxHealth) => maxHealth * 3 / 10;

                    void Introduce(int maxHealth) => Console.WriteLine($"{heroName} has {maxHealth} health.");
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Same name, different homes",
                Prompt = "`ShowShop` and `ShowInn` each print their own divider twice. Inside each method, write a local function called `Line` that prints that method's divider, and use it for both of its dividers. Two local functions can share a name when they live in different methods. The output doesn't change.",
                StarterCode = """
                    ShowShop();
                    ShowInn();

                    void ShowShop()
                    {
                        Console.WriteLine("~~~~~~~~~~~~");
                        Console.WriteLine("Bram's Forge");
                        Console.WriteLine("~~~~~~~~~~~~");
                    }

                    void ShowInn()
                    {
                        Console.WriteLine("===============");
                        Console.WriteLine("The Sleepy Boar");
                        Console.WriteLine("===============");
                    }
                    """,
                ExpectedOutput = "~~~~~~~~~~~~\nBram's Forge\n~~~~~~~~~~~~\n===============\nThe Sleepy Boar\n===============",
                MustContain = ["void Line()", "Line();"],
                Hint = "Each method gets its own void Line() at the end of its body. The shop's prints tildes and the inn's prints equals signs.",
                Solution = """
                    ShowShop();
                    ShowInn();

                    void ShowShop()
                    {
                        Line();
                        Console.WriteLine("Bram's Forge");
                        Line();

                        void Line() => Console.WriteLine("~~~~~~~~~~~~");
                    }

                    void ShowInn()
                    {
                        Line();
                        Console.WriteLine("The Sleepy Boar");
                        Line();

                        void Line() => Console.WriteLine("===============");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The duel",
                Prompt = """
                    Write `void Duel(string hero, int heroHealth, string foe, int foeHealth)`. Each round:

                    1. Print a state line like `Ayla 30 | Grub 20`.
                    2. The hero hits the foe for 9. If the foe is at 0, print `Grub falls.` and the duel ends.
                    3. The foe hits the hero for 6. If the hero is at 0, print `Ayla falls.` and the duel ends.

                    Health never goes below 0. Inside `Duel`, write two local functions: `void StateLine()`, which captures the names and the health, and `static int Hit(int health, int damage)`, which returns the health left after a hit. The calls are written.
                    """,
                StarterCode = """
                    Duel("Ayla", 30, "Grub", 20);
                    Duel("Cole", 10, "Ogre", 40);

                    // Write Duel here, with StateLine and Hit inside it.
                    """,
                ExpectedOutput = "Ayla 30 | Grub 20\nAyla 24 | Grub 11\nAyla 18 | Grub 2\nGrub falls.\nCole 10 | Ogre 40\nCole 4 | Ogre 31\nCole falls.",
                MustContain = ["void StateLine()", "static int Hit(int health, int damage)"],
                MustNotContain = ["Ayla 30", "Grub 20"],
                Hint = "Loop with while (true), and return from Duel when someone falls. StateLine needs no parameters, because it can see Duel's variables. Hit is static, so it only knows what you pass it: return Math.Max(health - damage, 0).",
                Solution = """
                    Duel("Ayla", 30, "Grub", 20);
                    Duel("Cole", 10, "Ogre", 40);

                    void Duel(string hero, int heroHealth, string foe, int foeHealth)
                    {
                        while (true)
                        {
                            StateLine();
                            foeHealth = Hit(foeHealth, 9);
                            if (foeHealth == 0)
                            {
                                Console.WriteLine($"{foe} falls.");
                                return;
                            }
                            heroHealth = Hit(heroHealth, 6);
                            if (heroHealth == 0)
                            {
                                Console.WriteLine($"{hero} falls.");
                                return;
                            }
                        }

                        void StateLine() => Console.WriteLine($"{hero} {heroHealth} | {foe} {foeHealth}");

                        static int Hit(int health, int damage) => Math.Max(health - damage, 0);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.9.d1",
                Prompt = "Should print `11`. The compiler says **CS8421: A static local function cannot contain a reference to 'wolfArmour'**. Keep `Damage` static.",
                BrokenCode = """
                    int wolfArmour = 4;
                    Console.WriteLine(Damage(15));

                    static int Damage(int attack) => Math.Max(attack - wolfArmour, 1);
                    """,
                ExpectedOutput = "11",
                Hint = "A static local function only knows what comes in through its brackets. Give it a second parameter and pass the armour in.",
                Solution = """
                    int wolfArmour = 4;
                    Console.WriteLine(Damage(15, wolfArmour));

                    static int Damage(int attack, int armour) => Math.Max(attack - armour, 1);
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.9.d2",
                Prompt = "`ShowAfterHit` should only show what a hit would do, so the program should print `After the hit: 30` and then `Health is still 50.` It prints `Health is still 30.` instead.",
                BrokenCode = """
                    int health = 50;
                    ShowAfterHit(health, 20);
                    Console.WriteLine($"Health is still {health}.");

                    void ShowAfterHit(int current, int damage)
                    {
                        health -= damage;
                        Console.WriteLine($"After the hit: {health}");
                    }
                    """,
                ExpectedOutput = "After the hit: 30\nHealth is still 50.",
                Hint = "Which variable does the method change: its own parameter, or the program's? Marking the method static would make the compiler point at the problem.",
                Solution = """
                    int health = 50;
                    ShowAfterHit(health, 20);
                    Console.WriteLine($"Health is still {health}.");

                    static void ShowAfterHit(int current, int damage)
                    {
                        current -= damage;
                        Console.WriteLine($"After the hit: {current}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a local function?",
                null,
                ["A method declared inside another method, which only that method can call", "A method that can only use local variables", "A method that runs by itself when its enclosing method starts", "Any method in a static class"],
                0,
                "It belongs to its enclosing method. Anywhere else, its name doesn't exist."),
            new QuizQuestion(
                "A local function changes a variable of its enclosing method. What happens to that variable?",
                null,
                ["It really changes: the local function uses the variable itself, not a copy", "Nothing: local functions get copies, like parameters", "The change is undone when the local function returns", "It's an error: local functions can't change outer variables"],
                0,
                "That's capturing. Parameters are copies, but captured variables are the originals."),
            new QuizQuestion(
                "What does `static` do on a local function?",
                null,
                ["It stops the function capturing anything, so it can only use its parameters and its own variables", "It makes the function run once, when the program starts", "It lets code outside the enclosing method call it", "It lets the function be overloaded"],
                0,
                "Using an outer variable is then CS8421. The header shows everything the function depends on."),
            new QuizQuestion(
                "Why can the methods at the bottom of a top-level file use the program's variables?",
                null,
                ["They're local functions of the hidden <Main>$, and those variables are its locals", "Top-level variables are global, so every method in every class can see them", "The compiler copies the variables into each method", "They can't: that's always an error"],
                0,
                "Methods in a class can't see them, because a class isn't inside <Main>$."),
            new QuizQuestion(
                "Where can a local function be declared?",
                null,
                ["Anywhere in its enclosing method's body, even below the calls to it", "Only at the very top of the method", "Only above the first call to it", "Only inside a static class"],
                0,
                "Most people put local functions at the end of the method, after the code that uses them."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.9.c1", "What is a local function?", "A method declared inside another method, its enclosing method. Only that method can call it."),
            new RecapCard("1.9.9.c2", "What does capturing mean?", "A local function using its enclosing method's variables or parameters. It uses the real variables, so its changes stick."),
            new RecapCard("1.9.9.c3", "What is a static local function?", "A local function marked static. It can't capture anything (CS8421), so everything it uses comes through its parameters."),
            new RecapCard("1.9.9.c4", "Why can top-level methods use top-level variables?", "They're local functions of the hidden <Main>$, so they can capture its locals. Methods in a class can't."),
        ],
    };

    private static LessonContent ScopeAndLifetime() => new()
    {
        LessonId = "1.9.10",
        Concept = """
            Every variable raises two questions. **Where** in your code can you use its name? And **how long** does it exist while the program runs? The first is the variable's **scope**. The second is its **lifetime**.

            Scope is about the text of your program, and the compiler checks it. Lifetime is about run time: when the variable's storage is made, and when it's gone.

            Think of two inns. "Room 3" at the Sleepy Boar and "room 3" at the Gilded Goose are different rooms, and the name only means something inside its own inn. That's scope. A guest only has a room for the nights they stay. When they leave, the room is cleared, and the next guest starts with an empty one. That's lifetime.

            **Scope: names live in their block.** You met the rule in lesson 1.2.2: a local variable can be used from its declaration to the end of its block. A parameter is in scope for the whole method body. So:

            - A variable declared inside a loop or an `if` is gone after its `}`. Using it later is **CS0103: The name 'result' does not exist in the current context**.
            - **Each method is its own world.** One method can't use another method's variables, even when one calls the other. Two methods can each have a variable called `damage`, and they're two separate variables.

            **Lifetime: locals last for one call.** A method's parameters and local variables are made fresh every time it's called, and they're gone when it returns. Nothing is remembered from one call to the next:

            ```
            Swing();
            Swing();

            void Swing()
            {
                int swings = 0;
                swings++;
                Console.WriteLine($"Swings: {swings}");
            }
            ```

            This prints `Swings: 1` twice, because each call starts a new `swings` at 0. A variable declared inside a loop's body is the same: it starts again on every pass.

            **Values that must last** have to live somewhere that outlasts the call. The clearest place is the caller: keep the value there, pass it in, and hand the new value back (lesson 1.9.4), as in `swings = Swing(swings);`.

            **Top-level variables.** The variables in your top-level code last as long as the program does, because the hidden `<Main>$` runs from start to finish. The methods at the bottom of the file are local functions inside it, so they can use those variables (lesson 1.9.9). Two things follow:

            - A method's own parameter or variable may reuse a name from the top-level code. Inside the method, the name then means the method's own variable, and the outer one is hidden. This is called **shadowing**. It's allowed, but it's easy to confuse yourself, so choose a different name when you can. Inside one method, a nested block still can't reuse a name that's in scope: that's **CS0136** (lesson 1.8.6).
            - Methods in a class are outside `<Main>$` altogether. Using a top-level variable there is **CS8801: Cannot use local variable or local function 'gold' declared in a top-level statement in this context**. Pass the value in as an argument instead.

            **Use the smallest scope that works.** Declare each variable as close as you can to where it's used, in the smallest block that needs it. The fewer names in view on any line, the fewer things can go wrong. And prefer passing values in and out over reaching for variables outside the method.

            **Common errors:**

            - **CS0103**: a name used outside its scope, after its block has ended or in a different method.
            - **CS0136**: a nested block inside one method declaring a name that's already in scope.
            - **CS8801**: a method in a class using a variable from the top-level code.
            """,
        UnderTheHood = """
            Scope is checked entirely by the compiler. When it meets a name, it searches outwards through the enclosing blocks, then the enclosing method, and so on (lesson 1.2.2). If nothing matches, it's CS0103, and the program never runs. Scope costs nothing at run time.

            Lifetime comes from the **stack frame** (lesson 1.9.1). When a method is called, the runtime sets aside a frame with a slot for each parameter and local. When the method returns, the frame is thrown away, and the next call gets a brand-new one. Its slots may even reuse the same memory, but C# never lets you read a local before you've given it a value (**CS0165**), so a new call can never see what an old call left behind.

            Because every call has its own frame, the same method can be part-way through several calls at once, each with its own variables. That's what makes recursion possible, which is unit 1.10.

            **Captured variables** live a little differently. When a local function captures a variable, the compiler moves it into a hidden struct in the enclosing method's frame (lesson 1.9.9), so it lives exactly as long as that frame. Lambdas (unit 3.6) capture too, but a lambda can outlive the method that made it, so its captured variables move to the heap and last as long as the lambda does. That's one way a variable's lifetime can outlast its scope.

            **Objects on the heap**, which you'll meet in unit 2.1, follow a different rule again: they live until nothing refers to them any more, and then the garbage collector takes their memory back.

            **Shadowing changed in C# 8.** Before then, a local function or lambda couldn't reuse a name from the method around it either. C# 8 allowed it for local functions and lambdas, which are separate methods. A nested block inside one method still can't, because both variables would be in scope in the same stretch of code.
            """,
        Examples =
        [
            new WorkedExample(
                "Locals start fresh",
                """
                Swing();
                Swing();
                Swing();

                void Swing()
                {
                    int swings = 0;
                    swings++;
                    Console.WriteLine($"Swings so far: {swings}");
                }
                """,
                """
                This prints `Swings so far: 1` three times.

                1. The first call makes a new `swings`, sets it to 0, adds 1 and prints 1. When the call returns, `swings` is gone.
                2. The second call makes another new `swings`, starting at 0 again. It never sees the first call's variable.
                3. The third call does the same.

                The variable's lifetime is one call. Try moving `int swings = 0;` to the very first line of the program, above the calls. Now `swings` belongs to the top-level code, which lasts the whole run, and `Swing` captures it, so the count goes 1, 2, 3.
                """),
            new WorkedExample(
                "Keep it where it lasts",
                """
                int swings = 0;
                swings = Swing(swings);
                swings = Swing(swings);
                swings = Swing(swings);
                Console.WriteLine($"Total: {swings}");

                int Swing(int count)
                {
                    count++;
                    Console.WriteLine($"Swing number {count}!");
                    return count;
                }
                """,
                """
                The count lives in the top-level code, which lasts for the whole run.

                - Each call gets a copy of `swings` in `count`, adds one, prints it and hands it back.
                - `swings = Swing(swings);` stores the new value, so the next call starts from it.
                - The output is `Swing number 1!`, `2!` and `3!`, then `Total: 3`.

                `Swing` uses nothing but its parameter, so you could mark it `static`. Everything it needs comes in through its brackets, and everything it changes goes out through its return value.
                """),
            new WorkedExample(
                "Same name, different variables",
                """
                int damage = 5;
                Console.WriteLine($"Top: {damage}");
                ShowAxe();
                ShowBow(30);
                Console.WriteLine($"Top again: {damage}");

                void ShowAxe()
                {
                    int damage = 12;
                    Console.WriteLine($"Axe: {damage}");
                }

                void ShowBow(int damage)
                {
                    Console.WriteLine($"Bow: {damage}");
                }
                """,
                """
                There are three different variables called `damage` here.

                - The top-level one holds 5.
                - `ShowAxe` declares its own local `damage`. Inside `ShowAxe`, the name means that one, so it prints 12. The top-level `damage` is hidden, or shadowed.
                - `ShowBow`'s parameter is called `damage` too, and holds 30.

                Neither method touched the top-level variable, so the last line prints `Top again: 5`. It's legal, but in real code you'd call them `axeDamage` and `bowDamage`. Try deleting `int` from `ShowAxe`'s first line: now it assigns to the top-level `damage`, and the last line prints 12.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Count();
                Count();

                void Count()
                {
                    int calls = 0;
                    calls++;
                    Console.Write(calls);
                }
                """,
                "What does this print?",
                ["11", "12", "1", "An error, because calls is declared twice"],
                0,
                "Each call makes a fresh calls, starting at 0, so each prints 1. Write doesn't end the line, so the two 1s sit side by side."),
            new PredictQuestion(
                """
                int gold = 10;
                Spend();
                Console.WriteLine(gold);

                void Spend()
                {
                    int gold = 3;
                    gold -= 1;
                }
                """,
                "What does this print?",
                ["10", "2", "9", "An error, because gold is declared twice"],
                0,
                "Spend declares its own gold, which shadows the top-level one. It changes its own variable, which is gone when it returns."),
            new PredictQuestion(
                """
                for (int round = 1; round <= 3; round++)
                {
                    int hits = round * 2;
                }
                Console.WriteLine(hits);
                """,
                "What happens?",
                ["Error CS0103, because hits only exists inside the loop's body", "It prints 6", "It prints 2", "It prints 0"],
                0,
                "hits is in scope from its declaration to the body's closing brace. To use it after the loop, declare it before the loop."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Remember the nights",
                Prompt = "`nights` is made fresh on every call, so it never gets past 1. Keep the count in the top-level code instead: start with `int nights = 0;` at the top, change the method to `int Rest(int count)`, which adds one, prints, and returns the new count, and call it three times as `nights = Rest(nights);`. It should print `Nights at the inn: 1`, then `2`, then `3`.",
                StarterCode = """
                    Rest();
                    Rest();
                    Rest();

                    void Rest()
                    {
                        int nights = 0;
                        nights++;
                        Console.WriteLine($"Nights at the inn: {nights}");
                    }
                    """,
                ExpectedOutput = "Nights at the inn: 1\nNights at the inn: 2\nNights at the inn: 3",
                MustContain = ["int Rest(int count)", "nights = Rest(nights);"],
                Hint = "The method works on its parameter, count, and returns it. The top-level code stores what comes back, so the next call starts from there.",
                Solution = """
                    int nights = 0;
                    nights = Rest(nights);
                    nights = Rest(nights);
                    nights = Rest(nights);

                    int Rest(int count)
                    {
                        count++;
                        Console.WriteLine($"Nights at the inn: {count}");
                        return count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Hit or miss",
                Prompt = "The compiler says **CS0103: The name 'result' does not exist in the current context**, because `result` only lives inside the `if` block. Declare it before the `if`, starting as `\"Miss.\"`, and only change it inside the block, so the program prints `Hit!`.",
                StarterCode = """
                    int roll = 17;
                    if (roll >= 15)
                    {
                        string result = "Hit!";
                    }
                    Console.WriteLine(result);
                    """,
                ExpectedOutput = "Hit!",
                MustContain = ["string result = \"Miss.\";", "result = \"Hit!\";"],
                Hint = "Declare the variable with its type once, before the block. Inside the block, assign to it without the type.",
                Solution = """
                    int roll = 17;
                    string result = "Miss.";
                    if (roll >= 15)
                    {
                        result = "Hit!";
                    }
                    Console.WriteLine(result);
                    """,
            },
            new Exercise
            {
                Id = "1.9.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Another method's variables",
                Prompt = "`ShowHero` can't see `SetUpHero`'s variables, because each method's locals are its own, so the compiler reports **CS0103**. Delete `SetUpHero`, give `ShowHero` the parameters `string name, int level`, and call it as `ShowHero(\"Ayla\", 4);` so it prints `Ayla is level 4.`",
                StarterCode = """
                    SetUpHero();
                    ShowHero();

                    void SetUpHero()
                    {
                        string name = "Ayla";
                        int level = 4;
                    }

                    void ShowHero()
                    {
                        Console.WriteLine($"{name} is level {level}.");
                    }
                    """,
                ExpectedOutput = "Ayla is level 4.",
                MustContain = ["void ShowHero(string name, int level)", "ShowHero(\"Ayla\", 4);"],
                MustNotContain = ["SetUpHero"],
                Hint = "The values reach ShowHero as arguments. Once they come in through its brackets, the method doesn't need anyone else's variables.",
                Solution = """
                    ShowHero("Ayla", 4);

                    void ShowHero(string name, int level)
                    {
                        Console.WriteLine($"{name} is level {level}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Shrink the scope",
                Prompt = "`damage` is declared at the top, but it's only used inside the loop. Move it into the loop's body, declared on the line that gives it its value: `int damage = round * 4;`. The output stays the same.",
                StarterCode = """
                    int damage;
                    for (int round = 1; round <= 3; round++)
                    {
                        damage = round * 4;
                        Console.WriteLine($"Round {round}: {damage} damage");
                    }
                    """,
                ExpectedOutput = "Round 1: 4 damage\nRound 2: 8 damage\nRound 3: 12 damage",
                MustContain = ["int damage = round * 4;"],
                MustNotContain = ["int damage;"],
                Hint = "Delete the first line, and put int in front of the assignment inside the loop.",
                Solution = """
                    for (int round = 1; round <= 3; round++)
                    {
                        int damage = round * 4;
                        Console.WriteLine($"Round {round}: {damage} damage");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The hidden purse",
                Prompt = "The program should end with `Purse: 35`, but it prints `Purse: 10`. `Loot` declares its own `gold`, which shadows the program's, so it adds to a variable that's thrown away when it returns. Rewrite it as `int Loot(int purse, int amount)`, which prints the same message and returns the new total, and call it as `gold = Loot(gold, 25);`.",
                StarterCode = """
                    int gold = 10;
                    Loot(25);
                    Console.WriteLine($"Purse: {gold}");

                    void Loot(int amount)
                    {
                        int gold = 0;
                        gold += amount;
                        Console.WriteLine($"You loot {amount} gold.");
                    }
                    """,
                ExpectedOutput = "You loot 25 gold.\nPurse: 35",
                MustContain = ["int Loot(int purse, int amount)", "gold = Loot(gold, 25);"],
                Hint = "The method doesn't need a gold of its own. It gets the purse as a parameter and returns purse + amount.",
                Solution = """
                    int gold = 10;
                    gold = Loot(gold, 25);
                    Console.WriteLine($"Purse: {gold}");

                    int Loot(int purse, int amount)
                    {
                        Console.WriteLine($"You loot {amount} gold.");
                        return purse + amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Fresh on every pass",
                Prompt = "`total` is declared inside the loop, so it starts again at 0 on every pass, and it doesn't exist after the loop, so the last line won't compile (**CS0103**). Move one line so the program prints a running total: `After fight 1: 5 gold`, `After fight 2: 15 gold`, `After fight 3: 30 gold`, then `Total: 30 gold`.",
                StarterCode = """
                    for (int fight = 1; fight <= 3; fight++)
                    {
                        int total = 0;
                        total += fight * 5;
                        Console.WriteLine($"After fight {fight}: {total} gold");
                    }
                    Console.WriteLine($"Total: {total} gold");
                    """,
                ExpectedOutput = "After fight 1: 5 gold\nAfter fight 2: 15 gold\nAfter fight 3: 30 gold\nTotal: 30 gold",
                MustContain = ["int total = 0;", "total += fight * 5;"],
                Hint = "A variable that must last across passes, and after the loop, has to be declared before the loop.",
                Solution = """
                    int total = 0;
                    for (int fight = 1; fight <= 3; fight++)
                    {
                        total += fight * 5;
                        Console.WriteLine($"After fight {fight}: {total} gold");
                    }
                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.9.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Say what you need",
                Prompt = "`MaxHealth` takes no parameters, so its header hides what it depends on: it quietly reads two top-level variables. Make it `static int MaxHealth(int level, int vigour)` and pass the hero's values in both calls. The output stays `Max health: 200` and `After levelling up: 214`.",
                StarterCode = """
                    int heroLevel = 5;
                    int heroVigour = 7;
                    Console.WriteLine($"Max health: {MaxHealth()}");
                    heroLevel = 6;
                    Console.WriteLine($"After levelling up: {MaxHealth()}");

                    int MaxHealth() => 60 + heroLevel * 14 + heroVigour * 10;
                    """,
                ExpectedOutput = "Max health: 200\nAfter levelling up: 214",
                MustContain = ["static int MaxHealth(int level, int vigour)", "MaxHealth(heroLevel, heroVigour)"],
                Hint = "Use the parameters in the formula, not the top-level names. Being static, the method couldn't see heroLevel anyway.",
                Solution = """
                    int heroLevel = 5;
                    int heroVigour = 7;
                    Console.WriteLine($"Max health: {MaxHealth(heroLevel, heroVigour)}");
                    heroLevel = 6;
                    Console.WriteLine($"After levelling up: {MaxHealth(heroLevel, heroVigour)}");

                    static int MaxHealth(int level, int vigour) => 60 + level * 14 + vigour * 10;
                    """,
            },
            new Exercise
            {
                Id = "1.9.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The longest streak",
                Prompt = """
                    Attack rolls are logged as a string of `H` for a hit and `M` for a miss. Write `int LongestStreak(string rolls)`, which returns the longest run of hits in a row. Think about where each variable belongs:

                    - The current streak and the best streak must last for the whole loop, so declare them before it.
                    - Every call must start again from 0, so they belong inside the method, not in the top-level code.

                    The calls and `Report` are written. The program should print `HHMHHHMH: best streak 3`, `MMMM: best streak 0` and `HHHHH: best streak 5`.
                    """,
                StarterCode = """
                    Report("HHMHHHMH");
                    Report("MMMM");
                    Report("HHHHH");

                    void Report(string rolls) => Console.WriteLine($"{rolls}: best streak {LongestStreak(rolls)}");

                    // Write LongestStreak here.
                    """,
                ExpectedOutput = "HHMHHHMH: best streak 3\nMMMM: best streak 0\nHHHHH: best streak 5",
                MustContain = ["int LongestStreak(string rolls)", "foreach ("],
                MustNotContain = ["best streak 3", "best streak 5"],
                Hint = "Loop over the characters with foreach. A hit adds one to the current streak and might beat the best. A miss sets the current streak back to 0.",
                Solution = """
                    Report("HHMHHHMH");
                    Report("MMMM");
                    Report("HHHHH");

                    void Report(string rolls) => Console.WriteLine($"{rolls}: best streak {LongestStreak(rolls)}");

                    int LongestStreak(string rolls)
                    {
                        int current = 0;
                        int best = 0;
                        foreach (char roll in rolls)
                        {
                            if (roll == 'H')
                            {
                                current++;
                                best = Math.Max(best, current);
                            }
                            else
                            {
                                current = 0;
                            }
                        }
                        return best;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.10.d1",
                Prompt = "Should print `Glug. 2 left.`, `Glug. 1 left.` and `Potions left: 1`. It prints `Glug. 2 left.` twice, then `Potions left: 3`.",
                BrokenCode = """
                    int potions = 3;
                    DrinkPotion(potions);
                    DrinkPotion(potions);
                    Console.WriteLine($"Potions left: {potions}");

                    void DrinkPotion(int count)
                    {
                        count--;
                        Console.WriteLine($"Glug. {count} left.");
                    }
                    """,
                ExpectedOutput = "Glug. 2 left.\nGlug. 1 left.\nPotions left: 1",
                Hint = "count is a fresh copy on every call, and it's gone when the method returns. Hand the new count back, and store it in potions.",
                Solution = """
                    int potions = 3;
                    potions = DrinkPotion(potions);
                    potions = DrinkPotion(potions);
                    Console.WriteLine($"Potions left: {potions}");

                    int DrinkPotion(int count)
                    {
                        count--;
                        Console.WriteLine($"Glug. {count} left.");
                        return count;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.10.d2",
                Prompt = "Should print `Make way for Ayla!` The compiler says **CS8801: Cannot use local variable or local function 'heroName' declared in a top-level statement in this context**.",
                BrokenCode = """
                    string heroName = "Ayla";
                    Herald.Announce();

                    static class Herald
                    {
                        public static void Announce()
                        {
                            Console.WriteLine($"Make way for {heroName}!");
                        }
                    }
                    """,
                ExpectedOutput = "Make way for Ayla!",
                Hint = "A class's methods are outside the top-level code's scope. Give Announce a parameter, and pass the name in.",
                Solution = """
                    string heroName = "Ayla";
                    Herald.Announce(heroName);

                    static class Herald
                    {
                        public static void Announce(string name)
                        {
                            Console.WriteLine($"Make way for {name}!");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the difference between scope and lifetime?",
                null,
                ["Scope is where in the code a name can be used; lifetime is how long the variable exists while the program runs", "They're two words for the same thing", "Scope is about methods; lifetime is about classes", "Scope is checked at run time; lifetime when compiling"],
                0,
                "Scope is a compile-time rule about names. Lifetime is about storage at run time."),
            new QuizQuestion(
                "A method declares `int count = 0;` and then adds 1 to it. It's called three times. What does `count` hold just after the `count++` in the third call?",
                null,
                ["1", "3", "2", "0"],
                0,
                "Each call makes a fresh count that starts at 0. Nothing carries over between calls."),
            new QuizQuestion(
                "Why can't a method in a static class use a variable from the top-level statements?",
                null,
                ["The variable is a local of the hidden <Main>$, and the class is outside its scope (CS8801)", "Top-level variables are deleted before classes run", "Static classes can't use any variables", "It can, as long as the variable is declared first"],
                0,
                "Pass the value in as an argument instead."),
            new QuizQuestion(
                "Where should you usually declare a variable?",
                null,
                ["In the smallest scope that works, close to where it's first used", "At the top of the program, so every method can use it", "In a class, always", "Wherever it's shortest to type"],
                0,
                "The fewer names in view, the fewer mistakes. Values a method needs are better passed in."),
            new QuizQuestion(
                "A method's parameter has the same name as a variable in the top-level code. Inside the method, which one does the name mean?",
                null,
                ["The parameter: it shadows the outer variable", "The top-level variable", "Both: they're the same variable", "Neither: it's error CS0136"],
                0,
                "Shadowing is legal for a method's parameters and locals, but a different name is clearer."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.10.c1", "Scope vs lifetime?", "Scope is where in the code a name can be used, checked by the compiler. Lifetime is how long the variable exists while the program runs."),
            new RecapCard("1.9.10.c2", "Do a method's locals survive between calls?", "No. Parameters and locals are made fresh on every call and are gone when it returns."),
            new RecapCard("1.9.10.c3", "How do you keep a value between calls?", "Keep it in the caller, pass it in, and hand the new value back: swings = Swing(swings);"),
            new RecapCard("1.9.10.c4", "What is CS8801?", "A method in a class using a variable from the top-level code. The class is outside <Main>$, so pass the value in instead."),
        ],
    };

    private static LessonContent RefOutAndIn() => new()
    {
        LessonId = "1.9.11",
        Concept = """
            Normally an argument is passed **by value**: the method gets a copy (lesson 1.9.3). Change the copy, and the caller's variable never notices. Three keywords pass an argument **by reference** instead, and then the parameter is another name for the caller's own variable.

            Think of your character sheet. Passing by value is handing someone a photocopy: whatever they scribble on it, your sheet is untouched. With `ref`, you hand over the sheet itself and a pencil. With `out`, you hand over a blank sheet and ask them to fill it in. With `in`, they can read your sheet, but only through glass.

            **ref: read and change the caller's variable.**

            ```
            int health = 40;
            Heal(ref health, 25);
            Console.WriteLine(health);   // 65

            static void Heal(ref int current, int amount)
            {
                current += amount;
            }
            ```

            `ref` goes in two places: in the parameter list, and in front of the argument. Writing it in the call is deliberate: anyone reading `Heal(ref health, 25)` can see that `health` might change. A `ref` argument must already have a value before the call.

            **out: the method fills it in.** An `out` parameter hands back an extra value. The caller's variable doesn't need a value first, and you can declare it right in the call, as you did with `int.TryParse` in lesson 1.5.3:

            ```
            if (TryBuy(30, 12, out int change))
            {
                Console.WriteLine($"Change: {change}");
            }
            ```

            The method **must** give every `out` parameter a value before it returns, on every path, and it can't read one before then. If you don't need an out value, pass a **discard**, `out _`, and the value is thrown away.

            **in: by reference, but read-only.** An `in` parameter is passed by reference, but the method can't change it, and writing `in` in the call is optional. It exists for big values that are slow to copy, such as large structs (unit 2.9). For an `int` it gains nothing, so you'll rarely need it yet, but you'll meet it in other people's code.

            **The rules:**

            1. `ref` and `out` must be written in the call as well. Leaving one off is **CS1620: Argument 1 must be passed with the 'ref' keyword**. Adding one that the parameter doesn't have is **CS1615**.
            2. A `ref` or `out` argument must be a variable, something with a place in memory. `Heal(ref 40, 25)` is **CS1510: A ref or out value must be an assignable variable**.
            3. A `ref` argument needs a value before the call (**CS0165** otherwise). An `out` argument doesn't.
            4. A method that doesn't assign an `out` parameter on every path is **CS0177: The out parameter 'remaining' must be assigned to before control leaves the current method**.
            5. Assigning to an `in` parameter is **CS8331**: it's a readonly variable.

            **When to use which.** Most methods should take values in and return a value: that's the easiest code to read. Use `out` for the **Try pattern**: a method that returns `true` or `false` for success and hands its result back through `out`, like `int.TryParse`. Use `ref` when a method's whole job is to update the caller's variables in place, such as swapping two of them. When you need to hand back several values, tuples (unit 1.14) are usually clearer than a row of `out` parameters.
            """,
        UnderTheHood = """
            A `ref`, `out` or `in` parameter doesn't hold a value. It holds the **address** of the caller's variable, called a **managed reference**. In the IL, an `int` passed by reference has the type `int32&`, where `&` means "a reference to". Every read or write of the parameter goes through that address, so it reaches the caller's variable directly.

            **out is ref with extra rules.** In the IL, `out` and `ref` parameters are the same kind of thing, and `out` just carries a mark in the metadata. The difference lives in the C# compiler, which checks that the method assigns an `out` parameter on every path, and doesn't make the caller assign it first. That's also why two overloads can't differ only by `ref` and `out`: underneath, they'd look the same.

            **in is ref with a read-only promise.** The parameter is marked read-only, and the compiler refuses any write to it. Because the method can't change it, the caller doesn't have to supply a variable: pass a literal like `8`, and the compiler stores it in a hidden temporary variable and passes a reference to that.

            **Why only variables?** A reference must point at storage that exists. A literal like `40`, or a calculation like `a + b`, has no storage of its own, so `ref` and `out` refuse them (CS1510). You'll meet properties in unit 2.2: they look like variables but are really methods, so they can't be passed as `ref` or `out` either (**CS0206**).

            **Is it faster?** Passing a reference costs about the same as passing a small value, but every use of the parameter then has to follow the reference to the real variable. For an `int`, a plain copy is as cheap as it gets. References only pay off for large values, which is what `in` is for.

            Local functions (lesson 1.9.9) also reach the caller's variables, by capturing them, and the compiler does that with a reference too. The difference is that `ref` is written in the method's header, so the call shows it.
            """,
        Examples =
        [
            new WorkedExample(
                "ref changes the caller's variable",
                """
                int health = 40;
                Console.WriteLine($"Before: {health}");
                Heal(ref health, 25);
                Console.WriteLine($"After: {health}");

                static void Heal(ref int current, int amount)
                {
                    current += amount;
                }
                """,
                """
                `Heal` is `static`, so it can't capture `health` (lesson 1.9.9). The only way it can reach `health` is through the reference it's given.

                1. `ref health` passes a reference to `health`, not its value.
                2. Inside `Heal`, `current` is another name for `health`. `current += amount` adds 25 to `health` itself.
                3. Back at the top, `health` is 65, so the program prints `Before: 40` and `After: 65`.

                Try deleting `ref` from both places. Now `Heal` changes its own copy, and the program prints 40 twice.
                """),
            new WorkedExample(
                "out hands back a second value",
                """
                if (TryBuy(30, 12, out int change))
                {
                    Console.WriteLine($"Bought! Change: {change}");
                }

                if (!TryBuy(5, 12, out int purse))
                {
                    Console.WriteLine($"Not enough gold. You still have {purse}.");
                }

                static bool TryBuy(int gold, int price, out int remaining)
                {
                    if (gold < price)
                    {
                        remaining = gold;
                        return false;
                    }
                    remaining = gold - price;
                    return true;
                }
                """,
                """
                `TryBuy` follows the Try pattern: it returns whether the purchase worked, and hands the gold left over back through `out`.

                1. `out int change` declares `change` right in the call. `TryBuy` must fill it in. 30 is enough for 12, so `remaining` becomes 18 and it returns `true`: `Bought! Change: 18`.
                2. 5 isn't enough, so `remaining` becomes 5 and it returns `false`. The `!` flips that, and the second message prints.

                Both paths assign `remaining` before returning. Try deleting `remaining = gold;` and read the CS0177 error.
                """),
            new WorkedExample(
                "Swapping with ref",
                """
                string mainHand = "sword";
                string offHand = "torch";
                Swap(ref mainHand, ref offHand);
                Console.WriteLine($"Main hand: {mainHand}, off hand: {offHand}");

                static void Swap(ref string first, ref string second)
                {
                    string held = first;
                    first = second;
                    second = held;
                }
                """,
                """
                Swapping is the classic job for `ref`: the method must change two of the caller's variables.

                - `held` keeps the sword safe, because the next line overwrites `first`.
                - `first = second` puts the torch in the main hand.
                - `second = held` puts the sword in the off hand.

                It prints `Main hand: torch, off hand: sword`. A method can only return one value, so without `ref` there'd be no simple way to change both variables. Try it without `held`, and see what goes wrong.
                """),
            new WorkedExample(
                "in: by reference, read-only",
                """
                int coat = 6;
                Console.WriteLine(Absorb(20, in coat));
                Console.WriteLine(Absorb(9, coat));
                Console.WriteLine(Absorb(4, 3));

                static int Absorb(int damage, in int armour) => Math.Max(damage - armour, 1);
                """,
                """
                `armour` is an `in` parameter, so three kinds of call all work:

                - `Absorb(20, in coat)` passes a reference to `coat`, and says so. It prints 14.
                - `Absorb(9, coat)` leaves `in` out, which is allowed. It prints 3.
                - `Absorb(4, 3)` passes a literal. The compiler stores 3 in a hidden variable and passes a reference to that. It prints 1.

                Inside, `Absorb` can read `armour` but never change it. Try adding `armour = 0;` before the calculation, as a block body, and read the CS8331 error. For an `int`, `in` gains nothing: this is just so you recognise it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 10;
                AddTen(gold);
                AddTenRef(ref gold);
                Console.WriteLine(gold);

                static void AddTen(int purse) => purse += 10;

                static void AddTenRef(ref int purse) => purse += 10;
                """,
                "What does this print?",
                ["20", "30", "10", "An error, because AddTen doesn't use ref"],
                0,
                "AddTen changes a copy. Only AddTenRef reaches gold, so it goes from 10 to 20 once."),
            new PredictQuestion(
                """
                static void Roll(out int result)
                {
                    Console.WriteLine("Rolling...");
                }
                """,
                "Does this method compile?",
                ["No: CS0177, because result is never given a value", "Yes: result is 0 by default", "Yes, but calling it is an error", "No: out parameters must come first"],
                0,
                "A method must assign every out parameter on every path before it returns."),
            new PredictQuestion(
                """
                bool ok = int.TryParse("abc", out int arrows);
                Console.WriteLine($"{ok} {arrows}");
                """,
                "What does this print?",
                ["False 0", "False abc", "An error, because arrows has no value", "True 0"],
                0,
                "TryParse must fill in its out parameter even when parsing fails, so it sets arrows to 0 and returns false."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.11.e1",
                Tier = ExerciseTier.Core,
                Title = "By reference",
                Prompt = "`TakeHit` changes a copy, so `health` stays at 50. Make `current` a `ref` parameter, and pass `ref health` in both calls, so the program prints `Health: 29`.",
                StarterCode = """
                    int health = 50;
                    TakeHit(health, 12);
                    TakeHit(health, 9);
                    Console.WriteLine($"Health: {health}");

                    static void TakeHit(int current, int damage)
                    {
                        current -= damage;
                    }
                    """,
                ExpectedOutput = "Health: 29",
                MustContain = ["ref int current", "TakeHit(ref health, 12);", "TakeHit(ref health, 9);"],
                Hint = "ref goes in two places: in front of the parameter's type, and in front of each argument.",
                Solution = """
                    int health = 50;
                    TakeHit(ref health, 12);
                    TakeHit(ref health, 9);
                    Console.WriteLine($"Health: {health}");

                    static void TakeHit(ref int current, int damage)
                    {
                        current -= damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Fill it in",
                Prompt = "Write `static void SplitLoot(int total, int heroes, out int share, out int spare)`. It sets `share` to `total / heroes` and `spare` to `total % heroes`. The call is written, and should print `Each hero gets 16. 2 left over.`",
                StarterCode = """
                    SplitLoot(50, 3, out int each, out int leftover);
                    Console.WriteLine($"Each hero gets {each}. {leftover} left over.");

                    // Write SplitLoot here.
                    """,
                ExpectedOutput = "Each hero gets 16. 2 left over.",
                MustContain = ["void SplitLoot(int total, int heroes, out int share, out int spare)"],
                MustNotContain = ["16"],
                Hint = "A void method can still hand values back: assign each out parameter once.",
                Solution = """
                    SplitLoot(50, 3, out int each, out int leftover);
                    Console.WriteLine($"Each hero gets {each}. {leftover} left over.");

                    static void SplitLoot(int total, int heroes, out int share, out int spare)
                    {
                        share = total / heroes;
                        spare = total % heroes;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e3",
                Tier = ExerciseTier.Core,
                Title = "The missing keyword",
                Prompt = "The compiler says **CS1620: Argument 1 must be passed with the 'ref' keyword**. Fix the call so the program prints `Mana: 18`.",
                StarterCode = """
                    int mana = 30;
                    Spend(mana, 12);
                    Console.WriteLine($"Mana: {mana}");

                    static void Spend(ref int pool, int cost)
                    {
                        pool -= cost;
                    }
                    """,
                ExpectedOutput = "Mana: 18",
                MustContain = ["Spend(ref mana, 12);"],
                Hint = "The method's header already says ref. The call has to say it too.",
                Solution = """
                    int mana = 30;
                    Spend(ref mana, 12);
                    Console.WriteLine($"Mana: {mana}");

                    static void Spend(ref int pool, int cost)
                    {
                        pool -= cost;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e4",
                Tier = ExerciseTier.Core,
                Title = "Throw it away",
                Prompt = "`Check` only needs to know whether the text is a number, so the parsed value in `unused` is never used. Replace `out int unused` with a discard, `out _`. When the check types `12` and then `ten`, the program prints `12 is a number.` and `ten isn't a number.`",
                StarterCode = """
                    string first = Console.ReadLine() ?? "";
                    string second = Console.ReadLine() ?? "";
                    Check(first);
                    Check(second);

                    static void Check(string text)
                    {
                        bool isNumber = int.TryParse(text, out int unused);
                        string verdict = isNumber ? "is a number" : "isn't a number";
                        Console.WriteLine($"{text} {verdict}.");
                    }
                    """,
                Input = ["12", "ten"],
                ExpectedOutput = "12 is a number.\nten isn't a number.",
                MustContain = ["out _"],
                MustNotContain = ["unused"],
                Hint = "A discard is just an underscore after out, with no type and no name.",
                Solution = """
                    string first = Console.ReadLine() ?? "";
                    string second = Console.ReadLine() ?? "";
                    Check(first);
                    Check(second);

                    static void Check(string text)
                    {
                        bool isNumber = int.TryParse(text, out _);
                        string verdict = isNumber ? "is a number" : "isn't a number";
                        Console.WriteLine($"{text} {verdict}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A Try method of your own",
                Prompt = "Reaching level 2 takes 165 XP. Write `static bool TryLevelUp(int xp, int needed, out int leftover)`. When `xp` is at least `needed`, it sets `leftover` to the XP carried over and returns `true`. Otherwise it sets `leftover` to `xp` and returns `false`. The program should print `Level up! 35 XP carried over.` and then `Not yet: 120 of 165 XP.`",
                StarterCode = """
                    if (TryLevelUp(200, 165, out int carried))
                    {
                        Console.WriteLine($"Level up! {carried} XP carried over.");
                    }
                    if (!TryLevelUp(120, 165, out int saved))
                    {
                        Console.WriteLine($"Not yet: {saved} of 165 XP.");
                    }

                    // Write TryLevelUp here.
                    """,
                ExpectedOutput = "Level up! 35 XP carried over.\nNot yet: 120 of 165 XP.",
                MustContain = ["bool TryLevelUp(int xp, int needed, out int leftover)"],
                MustNotContain = ["35"],
                Hint = "Handle the not-enough case first as a guard: assign leftover, then return false. After it, assign leftover = xp - needed and return true.",
                Solution = """
                    if (TryLevelUp(200, 165, out int carried))
                    {
                        Console.WriteLine($"Level up! {carried} XP carried over.");
                    }
                    if (!TryLevelUp(120, 165, out int saved))
                    {
                        Console.WriteLine($"Not yet: {saved} of 165 XP.");
                    }

                    static bool TryLevelUp(int xp, int needed, out int leftover)
                    {
                        if (xp < needed)
                        {
                            leftover = xp;
                            return false;
                        }
                        leftover = xp - needed;
                        return true;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Put the range in order",
                Prompt = "Some damage ranges were entered backwards. Write `static void OrderRange(ref int min, ref int max)`: if `min` is bigger than `max`, it swaps them, and otherwise it leaves them alone. The program should print `Axe: 9-17` and `Bow: 6-14`.",
                StarterCode = """
                    int axeMin = 17;
                    int axeMax = 9;
                    OrderRange(ref axeMin, ref axeMax);
                    Console.WriteLine($"Axe: {axeMin}-{axeMax}");

                    int bowMin = 6;
                    int bowMax = 14;
                    OrderRange(ref bowMin, ref bowMax);
                    Console.WriteLine($"Bow: {bowMin}-{bowMax}");

                    // Write OrderRange here.
                    """,
                ExpectedOutput = "Axe: 9-17\nBow: 6-14",
                MustContain = ["void OrderRange(ref int min, ref int max)"],
                Hint = "Inside an if, swap the two with a third variable to hold one of them, as in the Swap example.",
                Solution = """
                    int axeMin = 17;
                    int axeMax = 9;
                    OrderRange(ref axeMin, ref axeMax);
                    Console.WriteLine($"Axe: {axeMin}-{axeMax}");

                    int bowMin = 6;
                    int bowMax = 14;
                    OrderRange(ref bowMin, ref bowMax);
                    Console.WriteLine($"Bow: {bowMin}-{bowMax}");

                    static void OrderRange(ref int min, ref int max)
                    {
                        if (min > max)
                        {
                            int held = min;
                            min = max;
                            max = held;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Read-only",
                Prompt = "The compiler says **CS8331**: you can't assign to `armour`, because it's a readonly variable. An `in` parameter can be read but never changed. Keep `in`, and work out the amount the armour blocks in a new local variable, `int blocked = ...`, instead. The program should print `12` and `1`.",
                StarterCode = """
                    int coat = 8;
                    Console.WriteLine(Absorb(20, coat));
                    Console.WriteLine(Absorb(5, coat));

                    static int Absorb(int damage, in int armour)
                    {
                        armour = Math.Min(armour, damage - 1);
                        return damage - armour;
                    }
                    """,
                ExpectedOutput = "12\n1",
                MustContain = ["in int armour", "int blocked ="],
                Hint = "Reading armour is fine. Store Math.Min(armour, damage - 1) in blocked, and subtract that.",
                Solution = """
                    int coat = 8;
                    Console.WriteLine(Absorb(20, coat));
                    Console.WriteLine(Absorb(5, coat));

                    static int Absorb(int damage, in int armour)
                    {
                        int blocked = Math.Min(armour, damage - 1);
                        return damage - blocked;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Drink if you can",
                Prompt = """
                    Write `static bool TryDrink(ref int current, int max, ref int flasks, out int healed)`. A potion heals 30% of `max` (`max * 3 / 10`), but never above `max`.

                    - If there are no flasks left, or `current` is already `max`, it drinks nothing: `healed` is 0 and it returns `false`.
                    - Otherwise it raises `current`, uses up one flask, sets `healed` to the health actually gained, and returns `true`.

                    The rest of the program is written. It should print:

                    ```
                    Can't drink. Health 100, potions 2.
                    Healed 20. Health 100, potions 1.
                    Healed 30. Health 85, potions 0.
                    Can't drink. Health 45, potions 0.
                    ```
                    """,
                StarterCode = """
                    int health = 100;
                    int potions = 2;
                    Drink();
                    health -= 20;
                    Drink();
                    health -= 45;
                    Drink();
                    health -= 40;
                    Drink();

                    void Drink()
                    {
                        if (TryDrink(ref health, 100, ref potions, out int healed))
                        {
                            Console.WriteLine($"Healed {healed}. Health {health}, potions {potions}.");
                        }
                        else
                        {
                            Console.WriteLine($"Can't drink. Health {health}, potions {potions}.");
                        }
                    }

                    // Write TryDrink here.
                    """,
                ExpectedOutput = "Can't drink. Health 100, potions 2.\nHealed 20. Health 100, potions 1.\nHealed 30. Health 85, potions 0.\nCan't drink. Health 45, potions 0.",
                MustContain = ["bool TryDrink(ref int current, int max, ref int flasks, out int healed)"],
                MustNotContain = ["Healed 20", "Health 85"],
                Hint = "Set healed to 0 first, so every path has assigned it. Guard the two can't-drink cases with one if. Then work out the new health with Math.Min, and healed is the new health minus the old.",
                Solution = """
                    int health = 100;
                    int potions = 2;
                    Drink();
                    health -= 20;
                    Drink();
                    health -= 45;
                    Drink();
                    health -= 40;
                    Drink();

                    void Drink()
                    {
                        if (TryDrink(ref health, 100, ref potions, out int healed))
                        {
                            Console.WriteLine($"Healed {healed}. Health {health}, potions {potions}.");
                        }
                        else
                        {
                            Console.WriteLine($"Can't drink. Health {health}, potions {potions}.");
                        }
                    }

                    static bool TryDrink(ref int current, int max, ref int flasks, out int healed)
                    {
                        healed = 0;
                        if (flasks == 0 || current == max)
                        {
                            return false;
                        }
                        int newHealth = Math.Min(current + max * 3 / 10, max);
                        healed = newHealth - current;
                        current = newHealth;
                        flasks--;
                        return true;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.11.d1",
                Prompt = "Should print `A trap! You take 15.` and then `The corridor is safe.` The compiler says **CS0177: The out parameter 'trapDamage' must be assigned to before control leaves the current method**.",
                BrokenCode = """
                    if (TryFindTrap(4, out int damage))
                    {
                        Console.WriteLine($"A trap! You take {damage}.");
                    }
                    if (!TryFindTrap(2, out _))
                    {
                        Console.WriteLine("The corridor is safe.");
                    }

                    static bool TryFindTrap(int room, out int trapDamage)
                    {
                        if (room == 4)
                        {
                            trapDamage = 15;
                            return true;
                        }
                        return false;
                    }
                    """,
                ExpectedOutput = "A trap! You take 15.\nThe corridor is safe.",
                Hint = "One path returns without giving trapDamage a value. When there's no trap, the damage is 0.",
                Solution = """
                    if (TryFindTrap(4, out int damage))
                    {
                        Console.WriteLine($"A trap! You take {damage}.");
                    }
                    if (!TryFindTrap(2, out _))
                    {
                        Console.WriteLine("The corridor is safe.");
                    }

                    static bool TryFindTrap(int room, out int trapDamage)
                    {
                        if (room == 4)
                        {
                            trapDamage = 15;
                            return true;
                        }
                        trapDamage = 0;
                        return false;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.11.d2",
                Prompt = "Should print `Main hand: torch, off hand: sword`. It prints `Main hand: torch, off hand: torch`.",
                BrokenCode = """
                    string mainHand = "sword";
                    string offHand = "torch";
                    Swap(ref mainHand, ref offHand);
                    Console.WriteLine($"Main hand: {mainHand}, off hand: {offHand}");

                    static void Swap(ref string first, ref string second)
                    {
                        first = second;
                        second = first;
                    }
                    """,
                ExpectedOutput = "Main hand: torch, off hand: sword",
                Hint = "After the first assignment, the sword is gone: first already holds the torch. Keep the sword in a third variable before you overwrite it.",
                Solution = """
                    string mainHand = "sword";
                    string offHand = "torch";
                    Swap(ref mainHand, ref offHand);
                    Console.WriteLine($"Main hand: {mainHand}, off hand: {offHand}");

                    static void Swap(ref string first, ref string second)
                    {
                        string held = first;
                        first = second;
                        second = held;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `ref` on a parameter mean?",
                null,
                ["The parameter is another name for the caller's variable, so changes reach it", "The parameter is a copy that can't be changed", "The method must return the parameter", "The parameter is optional"],
                0,
                "The method gets a reference to the variable, not a copy of its value."),
            new QuizQuestion(
                "What's the difference between `ref` and `out`?",
                null,
                ["A ref argument must have a value before the call; an out parameter must be given one by the method before it returns", "There's no difference", "ref is for strings and out is for numbers", "out arguments can be literals, ref arguments can't"],
                0,
                "ref is for read and change. out is for hand back."),
            new QuizQuestion(
                "What does `in` on a parameter do?",
                null,
                ["Passes it by reference, but the method can't change it", "Makes the method read it from the keyboard", "Lets the method change the caller's variable", "Makes the parameter optional"],
                0,
                "It's for large values that are slow to copy. Assigning to it is CS8331."),
            new QuizQuestion(
                "For `static void Heal(ref int health, int amount)`, which call compiles?",
                null,
                ["Heal(ref hp, 10)", "Heal(hp, 10)", "Heal(ref 50, 10)", "Heal(out hp, 10)"],
                0,
                "ref is needed in the call too (CS1620 without it), a literal has no place in memory to refer to (CS1510), and out isn't ref."),
            new QuizQuestion(
                "When is `out` the right choice?",
                null,
                ["For a Try method that returns whether it worked and hands its result back", "Whenever a method returns a value", "Whenever a method takes a number", "Never: it's an old feature"],
                0,
                "Like int.TryParse. For several values, tuples (unit 1.14) are often clearer."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.11.c1", "What does ref do?", "Passes the caller's variable by reference: the method can read and change it. Write ref in the header and in the call, and give the variable a value first."),
            new RecapCard("1.9.11.c2", "What does out do?", "Hands a value back through a parameter. The method must assign it on every path (CS0177); the caller can declare it in the call: out int x."),
            new RecapCard("1.9.11.c3", "What does in do?", "Passes by reference but read-only. The method can't assign to it (CS8331), and writing in in the call is optional."),
            new RecapCard("1.9.11.c4", "What is the Try pattern?", "A method that returns true or false for success and hands its result back through out, like int.TryParse(text, out int value)."),
        ],
    };

    private static LessonContent ParamsAndParamsCollections() => new()
    {
        LessonId = "1.9.12",
        Concept = """
            Some methods take any number of arguments. `string.Format("{0} hits the {1} for {2}.", hero, foe, damage)` takes a pattern and then as many values as it needs (lesson 1.6.5). The keyword that makes this possible is **params**:

            ```
            Console.WriteLine(Total(4, 6));
            Console.WriteLine(Total(5, 1, 6, 2));
            Console.WriteLine(Total());

            int Total(params int[] rolls)
            {
                int sum = 0;
                foreach (int roll in rolls)
                {
                    sum += roll;
                }
                return sum;
            }
            ```

            This prints 10, 14 and 0. `params int[] rolls` means "any number of ints, gathered up in `rolls`". For each call, the compiler collects the arguments into an **array**: a row of values, like the `string[]` you peeked at in lesson 1.8.4 (unit 1.11 covers arrays properly). Inside the method, you work with that array:

            - `foreach (int roll in rolls)` visits each value in order.
            - `rolls.Length` is how many there are.
            - `rolls[0]` is the first, just as `name[0]` is a string's first char.

            Think of a herald at a feast. He doesn't need one speech for a single guest and another for ten: he takes whoever is in the line, however long it is, and announces them in order. If nobody comes, the line is simply empty.

            **The rules:**

            1. **The params parameter goes last** (**CS0231** otherwise), and a method can only have one. Ordinary parameters come first: `void Announce(string hall, params string[] guests)`.
            2. **No arguments means an empty array**, with a `Length` of 0. It's never `null`, so a loop over it just doesn't run. But `rolls[0]` on an empty array crashes with an **IndexOutOfRangeException**, so check `Length` before reading a value by its position.
            3. **You can pass an array yourself.** `Total(lastFight)`, where `lastFight` is already an `int[]`, passes that array as it is.
            4. **An overload without params wins a tie.** If a call fits an overload without expanding params, that one is chosen. So `Hello(string name)` handles a single name, and `Hello(params string[] names)` handles the rest.
            5. **params needs a collection type.** `params int count` is **CS0225**: a params parameter must have a collection type.

            **Params collections.** Until C# 13, a params parameter had to be an array. Since C# 13 it can be other collection types too, such as `params ReadOnlySpan<int>`, `params List<int>` or `params IEnumerable<int>`. The calls look exactly the same. Read `ReadOnlySpan<int>` as "a read-only run of ints": you can loop over it, read its `Length` and read `rolls[0]`, just as with the array, but you can't change it. A span can be built without making a new array, so calls are cheaper. .NET 9 added `params ReadOnlySpan` versions of many library methods, including `string.Join`, `string.Format` and `Console.WriteLine`, and when both kinds fit a call, the compiler picks the span. The angle brackets are generics (unit 2.14), lists are unit 3.1, and spans get a full lesson in unit 13.3.

            **Don't overuse it.** params suits methods that naturally take "a few of something": totals, names, log messages. If callers usually have their values in a collection already, take the collection as an ordinary parameter.

            **Common errors:**

            - **CS0231**: a params parameter that isn't last.
            - **CS0225**: params on something that isn't a collection.
            - **IndexOutOfRangeException**: reading `rolls[0]` when the call passed nothing.
            """,
        UnderTheHood = """
            params is mostly the compiler's work. A call like `Total(5, 1, 6, 2)` is compiled as if you'd written `Total(new int[] { 5, 1, 6, 2 })`, so a new array is made on every call. This is called the call's **expanded form**. When you pass an array yourself, the call uses its **normal form**, and no new array is made.

            A call with no arguments doesn't make a new array either. The compiler passes `Array.Empty<int>()`, a single empty array that's shared by every call like it.

            The method itself is an ordinary method that takes an array. What makes it special is a mark in its metadata, the attribute `ParamArrayAttribute`, which tells compilers that callers may list the values one by one. A params collection gets a different mark, `ParamCollectionAttribute`. That's how params works across .NET languages, and for methods in libraries that were compiled long ago.

            **Why spans are cheaper.** An array lives on the heap, and every call that makes one leaves it for the garbage collector to clean up later. For a `params ReadOnlySpan<int>`, the compiler can keep the values in a hidden fixed-size buffer in the caller's own stack frame, and pass a span that points at it. Nothing is made on the heap at all. That's why .NET 9 added span versions of methods that are called millions of times, and why the same code can get faster just by being compiled again against .NET 9.

            **How overloads are chosen.** The compiler prefers an overload it can call in normal form over one that needs the expanded form. Between params overloads that both fit in expanded form, it prefers a span to an array.
            """,
        Examples =
        [
            new WorkedExample(
                "Any number of rolls",
                """
                Console.WriteLine(Total(4, 6));
                Console.WriteLine(Total(5, 1, 6, 2));
                Console.WriteLine(Total());

                int Total(params int[] rolls)
                {
                    int sum = 0;
                    foreach (int roll in rolls)
                    {
                        sum += roll;
                    }
                    return sum;
                }
                """,
                """
                One method, three different numbers of arguments.

                1. `Total(4, 6)`: the compiler gathers 4 and 6 into an array, and the loop adds them: 10.
                2. `Total(5, 1, 6, 2)`: four values in the array, adding up to 14.
                3. `Total()`: `rolls` is an empty array. The loop runs zero times, and `sum` stays 0.

                Try adding `Console.WriteLine(rolls.Length);` as the first line of the method, and predict the three extra lines before you run it.
                """),
            new WorkedExample(
                "Ordinary parameters first",
                """
                Announce("the Great Hall", "Ayla", "Bram", "Cole");
                Announce("the stables");

                void Announce(string hall, params string[] guests)
                {
                    if (guests.Length == 0)
                    {
                        Console.WriteLine($"Nobody waits in {hall}.");
                        return;
                    }
                    Console.WriteLine($"{guests.Length} guests wait in {hall}:");
                    foreach (string guest in guests)
                    {
                        Console.WriteLine($"- {guest}");
                    }
                }
                """,
                """
                `hall` is an ordinary parameter, so it's required and comes first. Everything after it is gathered into `guests`.

                - The first call puts `"the Great Hall"` in `hall` and three names in `guests`, so it prints `3 guests wait in the Great Hall:` and one line per guest.
                - The second call passes only the hall. `guests` is empty, so the guard clause prints `Nobody waits in the stables.` and returns.

                Try swapping the parameters to `params string[] guests, string hall` and read the CS0231 error.
                """),
            new WorkedExample(
                "Passing an array yourself",
                """
                int[] lastFight = [12, 7, 15];
                Console.WriteLine(Total(lastFight));
                Console.WriteLine(Total(3, 3, 3));

                int Total(params int[] rolls)
                {
                    int sum = 0;
                    foreach (int roll in rolls)
                    {
                        sum += roll;
                    }
                    return sum;
                }
                """,
                """
                `lastFight` is already an array of ints, so `Total(lastFight)` passes it as it is: no new array, and the total is 34.

                `Total(3, 3, 3)` lists the values one by one, so the compiler builds an array for them: 9.

                Both calls reach the same method. params only changes what callers are allowed to write.
                """),
            new WorkedExample(
                "A params span",
                """
                Console.WriteLine(Roster("Ayla", "Bram", "Cole"));
                Console.WriteLine(Roster());
                Console.WriteLine(string.Join(", ", "Dara", "Eli"));

                string Roster(params ReadOnlySpan<string> names)
                {
                    if (names.Length == 0)
                    {
                        return "The party is empty.";
                    }
                    string line = $"Party of {names.Length}:";
                    foreach (string name in names)
                    {
                        line += $" {name}";
                    }
                    return line;
                }
                """,
                """
                `Roster` takes a `params ReadOnlySpan<string>` instead of an array. Inside, it reads just the same: `Length`, then a `foreach` over the names.

                - `Roster("Ayla", "Bram", "Cole")` prints `Party of 3: Ayla Bram Cole`, and the compiler didn't have to make an array on the heap to do it.
                - `Roster()` gets an empty span, so it prints `The party is empty.`
                - `string.Join` is a library method with a params overload. It joins `Dara` and `Eli` with `", "` between them: `Dara, Eli`.

                Try adding `names[0] = "Bob";` inside `Roster`. A read-only span can't be changed, so the compiler refuses.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Count());
                Console.WriteLine(Count("pelt", "fang", "claw"));

                int Count(params string[] items) => items.Length;
                """,
                "What does this print?",
                ["0, then 3", "An error, because Count() passes nothing", "1, then 3", "Nothing, then 3"],
                0,
                "With no arguments, items is an empty array, never null, so its Length is 0."),
            new PredictQuestion(
                """
                Say.Hello("Ayla");
                Say.Hello("Ayla", "Bram");

                static class Say
                {
                    public static void Hello(string name) => Console.WriteLine("just one");

                    public static void Hello(params string[] names) => Console.WriteLine($"{names.Length} names");
                }
                """,
                "What does this print?",
                ["just one, then 2 names", "1 names, then 2 names", "Error CS0121, because the first call is ambiguous", "just one, then just one"],
                0,
                "Both overloads fit the first call, but the one without params doesn't need its arguments gathered up, so it wins."),
            new PredictQuestion(
                """
                void Order(params string[] items, int gold)
                {
                    Console.WriteLine($"{items.Length} items for {gold} gold");
                }
                """,
                "Does this method compile?",
                ["No: CS0231, because the params parameter must come last", "Yes", "Yes, but gold is always 0", "No: a method can't mix params with other parameters"],
                0,
                "Ordinary parameters first, then params: void Order(int gold, params string[] items)."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.12.e1",
                Tier = ExerciseTier.Core,
                Title = "Any number of rolls",
                Prompt = "Write `int Total(params int[] rolls)`, which adds up however many rolls it's given with a `foreach` loop. A call with no rolls gives 0. The program should print `10`, `12` and `0`.",
                StarterCode = """
                    Console.WriteLine(Total(4, 6));
                    Console.WriteLine(Total(3, 3, 3, 3));
                    Console.WriteLine(Total());

                    // Write Total here.
                    """,
                ExpectedOutput = "10\n12\n0",
                MustContain = ["params int[] rolls", "foreach ("],
                Hint = "Start a sum at 0, add each roll to it in the loop, and return it. An empty array needs no special case.",
                Solution = """
                    Console.WriteLine(Total(4, 6));
                    Console.WriteLine(Total(3, 3, 3, 3));
                    Console.WriteLine(Total());

                    int Total(params int[] rolls)
                    {
                        int sum = 0;
                        foreach (int roll in rolls)
                        {
                            sum += roll;
                        }
                        return sum;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e2",
                Tier = ExerciseTier.Core,
                Title = "Muster the party",
                Prompt = "`Muster` is written. Call it once, with `\"Ayla\"`, `\"Bram\"` and `\"Cole\"` as three separate arguments, so it prints three `reports for duty.` lines and then `3 heroes ready.`",
                StarterCode = """
                    // Call Muster once here.

                    void Muster(params string[] heroes)
                    {
                        foreach (string hero in heroes)
                        {
                            Console.WriteLine($"{hero} reports for duty.");
                        }
                        Console.WriteLine($"{heroes.Length} heroes ready.");
                    }
                    """,
                ExpectedOutput = "Ayla reports for duty.\nBram reports for duty.\nCole reports for duty.\n3 heroes ready.",
                MustContain = ["Muster(\"Ayla\", \"Bram\", \"Cole\");"],
                Hint = "With params, you list the values with commas, as if the method had three parameters.",
                Solution = """
                    Muster("Ayla", "Bram", "Cole");

                    void Muster(params string[] heroes)
                    {
                        foreach (string hero in heroes)
                        {
                            Console.WriteLine($"{hero} reports for duty.");
                        }
                        Console.WriteLine($"{heroes.Length} heroes ready.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e3",
                Tier = ExerciseTier.Core,
                Title = "params goes last",
                Prompt = "The compiler says **CS0231**: a params parameter must be the last parameter in the list. Put `place` first in the method, and pass the place first in the call, so it prints `At the gate: Ayla` and `At the gate: Bram`.",
                StarterCode = """
                    Announce("Ayla", "Bram", "the gate");

                    void Announce(params string[] guests, string place)
                    {
                        foreach (string guest in guests)
                        {
                            Console.WriteLine($"At {place}: {guest}");
                        }
                    }
                    """,
                ExpectedOutput = "At the gate: Ayla\nAt the gate: Bram",
                MustContain = ["string place, params string[] guests", "Announce(\"the gate\", \"Ayla\", \"Bram\");"],
                Hint = "Ordinary parameters first, params last. The call's arguments follow the same order.",
                Solution = """
                    Announce("the gate", "Ayla", "Bram");

                    void Announce(string place, params string[] guests)
                    {
                        foreach (string guest in guests)
                        {
                            Console.WriteLine($"At {place}: {guest}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e4",
                Tier = ExerciseTier.Core,
                Title = "Count the drops",
                Prompt = "Write `void Drops(string foe, params string[] items)`, which prints `The wolf drops 2 items.` with the real foe and the number of items, using `items.Length`. The calls are written.",
                StarterCode = """
                    Drops("wolf", "pelt", "fang");
                    Drops("rat");
                    Drops("ogre", "club", "coins", "tooth");

                    // Write Drops here.
                    """,
                ExpectedOutput = "The wolf drops 2 items.\nThe rat drops 0 items.\nThe ogre drops 3 items.",
                MustContain = ["string foe, params string[] items", ".Length"],
                MustNotContain = ["drops 2", "drops 3"],
                Hint = "The first argument always lands in foe. Everything after it is gathered into items.",
                Solution = """
                    Drops("wolf", "pelt", "fang");
                    Drops("rat");
                    Drops("ogre", "club", "coins", "tooth");

                    void Drops(string foe, params string[] items)
                    {
                        Console.WriteLine($"The {foe} drops {items.Length} items.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The best roll",
                Prompt = "Write `int Best(params int[] rolls)`, which returns the highest roll, or 0 when there are none. Start `best` at 0 and raise it with `Math.Max` in a `foreach` loop: starting at `rolls[0]` would crash when there are no rolls. The program should print `17`, `5` and `0`.",
                StarterCode = """
                    Console.WriteLine(Best(4, 17, 9));
                    Console.WriteLine(Best(5));
                    Console.WriteLine(Best());

                    // Write Best here.
                    """,
                ExpectedOutput = "17\n5\n0",
                MustContain = ["params int[] rolls", "Math.Max("],
                MustNotContain = ["rolls[0]"],
                Hint = "Every roll is at least 1, so 0 is a safe starting point. Each pass of the loop keeps the bigger of best and the roll.",
                Solution = """
                    Console.WriteLine(Best(4, 17, 9));
                    Console.WriteLine(Best(5));
                    Console.WriteLine(Best());

                    int Best(params int[] rolls)
                    {
                        int best = 0;
                        foreach (int roll in rolls)
                        {
                            best = Math.Max(best, roll);
                        }
                        return best;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A params span",
                Prompt = "Change `Total` to take `params ReadOnlySpan<int> rolls` instead of an array, so calls don't need a new array on the heap. Nothing else needs to change: the loop works on a span too. The output stays `10`, `14` and `0`.",
                StarterCode = """
                    Console.WriteLine(Total(4, 6));
                    Console.WriteLine(Total(5, 1, 6, 2));
                    Console.WriteLine(Total());

                    int Total(params int[] rolls)
                    {
                        int sum = 0;
                        foreach (int roll in rolls)
                        {
                            sum += roll;
                        }
                        return sum;
                    }
                    """,
                ExpectedOutput = "10\n14\n0",
                MustContain = ["params ReadOnlySpan<int> rolls"],
                Hint = "Only the parameter's type changes: ReadOnlySpan, then int in angle brackets.",
                Solution = """
                    Console.WriteLine(Total(4, 6));
                    Console.WriteLine(Total(5, 1, 6, 2));
                    Console.WriteLine(Total());

                    int Total(params ReadOnlySpan<int> rolls)
                    {
                        int sum = 0;
                        foreach (int roll in rolls)
                        {
                            sum += roll;
                        }
                        return sum;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One swing, many targets",
                Prompt = "Write `void Attack(string hero, int power, params string[] targets)`. It prints `Ayla hits the wolf for 12.` for each target, with the real names and power. With no targets, it prints `Bram swings at nothing.` instead. The calls are written.",
                StarterCode = """
                    Attack("Ayla", 12, "wolf", "rat");
                    Attack("Bram", 20);

                    // Write Attack here.
                    """,
                ExpectedOutput = "Ayla hits the wolf for 12.\nAyla hits the rat for 12.\nBram swings at nothing.",
                MustContain = ["string hero, int power, params string[] targets"],
                MustNotContain = ["hits the wolf"],
                Hint = "Check targets.Length first, as a guard clause. Otherwise, loop over the targets.",
                Solution = """
                    Attack("Ayla", 12, "wolf", "rat");
                    Attack("Bram", 20);

                    void Attack(string hero, int power, params string[] targets)
                    {
                        if (targets.Length == 0)
                        {
                            Console.WriteLine($"{hero} swings at nothing.");
                            return;
                        }
                        foreach (string target in targets)
                        {
                            Console.WriteLine($"{hero} hits the {target} for {power}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Share the loot",
                Prompt = """
                    Write `void ShareLoot(int gold, params string[] heroes)`. Each hero gets an equal share, `gold / heroes.Length`, and the first hero, the party's leader, also takes whatever is left over. Print one line per hero, like `Ayla: 34 gold`.

                    With no heroes, print `Nobody to share with. 50 gold stays in the chest.` with the real amount instead. Be careful: dividing by a `Length` of 0 would crash. The program should print:

                    ```
                    Ayla: 34 gold
                    Bram: 33 gold
                    Cole: 33 gold
                    Dara: 15 gold
                    Nobody to share with. 50 gold stays in the chest.
                    ```
                    """,
                StarterCode = """
                    ShareLoot(100, "Ayla", "Bram", "Cole");
                    ShareLoot(15, "Dara");
                    ShareLoot(50);

                    // Write ShareLoot here.
                    """,
                ExpectedOutput = "Ayla: 34 gold\nBram: 33 gold\nCole: 33 gold\nDara: 15 gold\nNobody to share with. 50 gold stays in the chest.",
                MustContain = ["void ShareLoot(int gold, params string[] heroes)", ".Length"],
                MustNotContain = ["34", "33"],
                Hint = "Guard the empty case first and return. Then a for loop with an index lets you treat heroes[0] differently from the rest: the leader's amount is the share plus gold % heroes.Length.",
                Solution = """
                    ShareLoot(100, "Ayla", "Bram", "Cole");
                    ShareLoot(15, "Dara");
                    ShareLoot(50);

                    void ShareLoot(int gold, params string[] heroes)
                    {
                        if (heroes.Length == 0)
                        {
                            Console.WriteLine($"Nobody to share with. {gold} gold stays in the chest.");
                            return;
                        }
                        int share = gold / heroes.Length;
                        int leftover = gold % heroes.Length;
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            int amount = i == 0 ? share + leftover : share;
                            Console.WriteLine($"{heroes[i]}: {amount} gold");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.12.d1",
                Prompt = "Should print `Ayla leads the way.` and then `Nobody leads the way.` It prints the first line, then crashes with **IndexOutOfRangeException: Index was outside the bounds of the array.**",
                BrokenCode = """
                    Console.WriteLine(Leader("Ayla", "Bram"));
                    Console.WriteLine(Leader());

                    string Leader(params string[] party)
                    {
                        return $"{party[0]} leads the way.";
                    }
                    """,
                ExpectedOutput = "Ayla leads the way.\nNobody leads the way.",
                Hint = "With no arguments, party is an empty array, so it has no element 0. Check its Length first.",
                Solution = """
                    Console.WriteLine(Leader("Ayla", "Bram"));
                    Console.WriteLine(Leader());

                    string Leader(params string[] party)
                    {
                        if (party.Length == 0)
                        {
                            return "Nobody leads the way.";
                        }
                        return $"{party[0]} leads the way.";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.12.d2",
                Prompt = "Should print `12`. The compiler reports **CS0225** on the params parameter, which must have a collection type, along with other errors.",
                BrokenCode = """
                    Console.WriteLine(Total(4, 6, 2));

                    int Total(params int rolls)
                    {
                        int sum = 0;
                        foreach (int roll in rolls)
                        {
                            sum += roll;
                        }
                        return sum;
                    }
                    """,
                ExpectedOutput = "12",
                Hint = "params gathers several values, so the parameter has to be a collection of ints, not a single int.",
                Solution = """
                    Console.WriteLine(Total(4, 6, 2));

                    int Total(params int[] rolls)
                    {
                        int sum = 0;
                        foreach (int roll in rolls)
                        {
                            sum += roll;
                        }
                        return sum;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `params int[] rolls` let callers do?",
                null,
                ["Pass any number of ints, separated by commas, which arrive in the array rolls", "Pass exactly one array and nothing else", "Leave rolls out, so it's null", "Pass ints or strings, in any mix"],
                0,
                "The compiler gathers the arguments into an array for each call."),
            new QuizQuestion(
                "What is `rolls` when the method is called with no arguments?",
                null,
                ["An empty array, with a Length of 0", "null", "An array holding a single 0", "Nothing: it's an error to call it with no arguments"],
                0,
                "A loop over it doesn't run, but rolls[0] would crash."),
            new QuizQuestion(
                "Which header compiles?",
                null,
                ["void Log(string tag, params string[] lines)", "void Log(params string[] lines, string tag)", "void Log(params string[] lines, params int[] codes)", "void Log(params string line)"],
                0,
                "params must be last (CS0231), there can only be one, and it needs a collection type (CS0225)."),
            new QuizQuestion(
                "Since C# 13, what can a params parameter be?",
                null,
                ["A collection type, such as an array, ReadOnlySpan<T> or List<T>", "Only an array", "Only int[] or string[]", "Any type at all, including int"],
                0,
                "Before C# 13, params had to be an array. Params collections widened it to other collection types."),
            new QuizQuestion(
                "Why can `params ReadOnlySpan<int>` be cheaper than `params int[]`?",
                null,
                ["The compiler can pass the values without making a new array on the heap", "Spans can only hold a few values", "Spans skip the loop", "It isn't: both make a new array on every call"],
                0,
                "The values can sit in the caller's stack frame, so the garbage collector has nothing to clean up."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.12.c1", "What does params do?", "Lets callers pass any number of arguments, separated by commas. They arrive in one collection, such as params int[] rolls."),
            new RecapCard("1.9.12.c2", "What does a params array hold when there are no arguments?", "An empty array with a Length of 0, never null. Check Length before reading rolls[0]."),
            new RecapCard("1.9.12.c3", "The rules for params?", "It must be the last parameter (CS0231), a method can only have one, and it must be a collection type (CS0225)."),
            new RecapCard("1.9.12.c4", "What are params collections?", "Since C# 13, params can be other collection types, such as ReadOnlySpan<T> or List<T>. A params span can avoid making an array on the heap."),
        ],
    };
}
