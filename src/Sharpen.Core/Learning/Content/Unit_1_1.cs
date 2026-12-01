namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.1, Welcome to programming: six lessons, every step written out.</summary>
internal static class Unit_1_1
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhatAProgramIs(),
        HowCSharpRuns(),
        TourOfTheEditor(),
        YourFirstProgram(),
        ReadingErrors(),
        HowToPractise(),
    ];

    private static LessonContent WhatAProgramIs() => new()
    {
        LessonId = "1.1.1",
        Concept = """
            A **program** is a list of instructions that a computer follows **exactly**, in order, from top to bottom.

            Think of a recipe. "Boil water, add pasta, wait 10 minutes" only works if you do the steps in that order. A computer is like a cook who is incredibly fast but takes every word literally. It never guesses what you meant, and it never skips a step.

            Most programs do three things:

            - **Input**: take in information, like what you type.
            - **Processing**: do something with it, like a calculation.
            - **Output**: show a result, like text on the screen.

            In C#, one instruction is called a **statement**, and it ends with a semicolon `;`. Here is the statement you'll use most at first:

            ```
            Console.WriteLine("Hello!");
            ```

            It means "write this line of text to the console". The console is the text window where your program talks to you. In Sharpen, that's the Output panel.

            Text inside double quotes is printed exactly as written. Without quotes, C# works the value out first, so `Console.WriteLine(2 + 2);` prints `4`.
            """,
        UnderTheHood = """
            Your phone's processor (the CPU) can only follow very simple instructions, like "add these two numbers" or "copy this value here". It runs billions of them every second.

            A single C# statement like `Console.WriteLine("Hello!");` turns into thousands of those tiny steps. They find the text in memory, work out which letters to draw and hand the text to the console.

            You don't have to think about any of that. A programming language like C# exists so you can write instructions at a human level and let tools translate them down. The next lesson follows that translation step by step.
            """,
        Examples =
        [
            new WorkedExample(
                "Three instructions, in order",
                """
                Console.WriteLine("Preheat the oven.");
                Console.WriteLine("Mix the batter.");
                Console.WriteLine("Bake for 30 minutes.");
                """,
                """
                Each line is one statement, and they run from top to bottom.

                - `Console` is the text window.
                - `.WriteLine(...)` means "write a line to it".
                - The text in quotes is what gets written.
                - `;` ends the statement.

                Try swapping two lines and running it again. The output changes order too, because the computer does exactly what you wrote.
                """),
            new WorkedExample(
                "Input, processing, output",
                """
                int cookies = 12;
                int friends = 4;
                Console.WriteLine(cookies / friends);
                """,
                """
                This tiny program does all three jobs.

                1. **Input**: the first two lines store two numbers. You'll learn about these boxes, called variables, in unit 1.3.
                2. **Processing**: `cookies / friends` divides 12 by 4.
                3. **Output**: `Console.WriteLine` prints the answer, `3`.

                Change `friends` to `6` and predict the output before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("A");
                Console.WriteLine("B");
                Console.WriteLine("C");
                """,
                "What does this print?",
                ["A, B and C on separate lines", "C, B and A on separate lines", "ABC on one line", "Nothing"],
                0,
                "Statements run top to bottom, and each WriteLine prints its text and then moves to a new line."),
            new PredictQuestion(
                """
                Console.WriteLine("2 + 2");
                Console.WriteLine(2 + 2);
                """,
                "What does this print?",
                ["2 + 2, then 4", "4, then 4", "2 + 2, then 2 + 2", "An error"],
                0,
                "Text in quotes is printed exactly as written. Without quotes, C# calculates the value first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.1.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first recipe",
                Prompt = "Print these three steps, each on its own line:\n\n- `Boil water`\n- `Add pasta`\n- `Wait 10 minutes`",
                StarterCode = "// Write three Console.WriteLine statements below.\n",
                ExpectedOutput = "Boil water\nAdd pasta\nWait 10 minutes",
                Hint = "You need three statements, one per line, like Console.WriteLine(\"Boil water\");",
                Solution = """
                    Console.WriteLine("Boil water");
                    Console.WriteLine("Add pasta");
                    Console.WriteLine("Wait 10 minutes");
                    """,
            },
            new Exercise
            {
                Id = "1.1.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Fix the order",
                Prompt = "This morning routine runs in the wrong order. Rearrange the lines so it prints `Wake up`, then `Brush teeth`, then `Eat breakfast`.",
                StarterCode = """
                    Console.WriteLine("Eat breakfast");
                    Console.WriteLine("Wake up");
                    Console.WriteLine("Brush teeth");
                    """,
                ExpectedOutput = "Wake up\nBrush teeth\nEat breakfast",
                Hint = "The computer runs lines top to bottom. Which line needs to come first?",
                Solution = """
                    Console.WriteLine("Wake up");
                    Console.WriteLine("Brush teeth");
                    Console.WriteLine("Eat breakfast");
                    """,
            },
            new Exercise
            {
                Id = "1.1.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Let the computer do the maths",
                Prompt = "Print how many hours are in a year (365 days times 24 hours). Let C# calculate it: don't type the answer yourself.",
                StarterCode = "// Use * to multiply.\n",
                ExpectedOutput = "8760",
                MustNotContain = ["8760"],
                Hint = "Without quotes, Console.WriteLine works the value out: Console.WriteLine(365 * 24);",
                Solution = "Console.WriteLine(365 * 24);",
            },
            new Exercise
            {
                Id = "1.1.1.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Text and numbers",
                Prompt = "Print `5 + 3` on the first line, exactly as written, and the answer to 5 + 3 on the second line.",
                ExpectedOutput = "5 + 3\n8",
                MustNotContain = ["(8)", "\"8\""],
                Hint = "One WriteLine with quotes, one without.",
                Solution = """
                    Console.WriteLine("5 + 3");
                    Console.WriteLine(5 + 3);
                    """,
            },
            new Exercise
            {
                Id = "1.1.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A countdown",
                Prompt = "Print a countdown from 3 to 1, then `Lift off!`, each on its own line.",
                ExpectedOutput = "3\n2\n1\nLift off!",
                Hint = "Four statements. Numbers don't need quotes, but they can have them.",
                Solution = """
                    Console.WriteLine(3);
                    Console.WriteLine(2);
                    Console.WriteLine(1);
                    Console.WriteLine("Lift off!");
                    """,
            },
            new Exercise
            {
                Id = "1.1.1.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Minutes in a week",
                Prompt = "Print how many minutes there are in a week, using only multiplication. Don't type the answer.",
                ExpectedOutput = "10080",
                MustNotContain = ["10080"],
                Hint = "A week has 7 days, each day has 24 hours, and each hour has 60 minutes. You can multiply more than two numbers at once.",
                Solution = "Console.WriteLine(7 * 24 * 60);",
            },
            new Exercise
            {
                Id = "1.1.1.e7",
                Tier = ExerciseTier.Core,
                Title = "Pocket money",
                Prompt = "You get 5 pocket money every week. Print how much you get in 4 weeks, letting C# do the maths.",
                ExpectedOutput = "20",
                MustNotContain = ["20"],
                Hint = "Multiply the weekly amount by the number of weeks: 5 * 4.",
                Solution = "Console.WriteLine(5 * 4);",
            },
            new Exercise
            {
                Id = "1.1.1.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Which goes first?",
                Prompt = "Print the result of `2 + 3 * 4` on the first line and the result of `(2 + 3) * 4` on the second. Before you run it, guess both answers.",
                ExpectedOutput = "14\n20",
                MustNotContain = ["14", "20"],
                Hint = "C# follows the same rules as maths: * before +, unless brackets say otherwise.",
                Solution = """
                    Console.WriteLine(2 + 3 * 4);
                    Console.WriteLine((2 + 3) * 4);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.1.1.d1",
                Prompt = "This should print `Hello, world!`, but it won't run. Find the mistake.",
                BrokenCode = "Console.WriteLine(\"Hello, world!\")",
                ExpectedOutput = "Hello, world!",
                Hint = "Every statement in C# ends with a particular character.",
                Solution = "Console.WriteLine(\"Hello, world!\");",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a program?",
                null,
                ["A list of instructions the computer follows exactly, in order", "A computer that thinks for itself", "A file of random text", "A type of keyboard"],
                0,
                "Computers follow instructions literally and in order. That's what makes them predictable."),
            new QuizQuestion(
                "In what order do these statements run?",
                "Console.WriteLine(\"first\");\nConsole.WriteLine(\"second\");\nConsole.WriteLine(\"third\");",
                ["Top to bottom", "Bottom to top", "In a random order", "All at the same time"],
                0,
                "Statements run one after another, from the top of the file down."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(10 - 3);",
                ["7", "10 - 3", "10-3", "Nothing"],
                0,
                "There are no quotes, so C# calculates 10 - 3 and prints the result."),
            new QuizQuestion(
                "You misspell an instruction. What does the computer do?",
                null,
                ["It reports an error instead of guessing what you meant", "It fixes the spelling for you", "It runs the program anyway", "It deletes the program"],
                0,
                "Computers never guess. The error message tells you exactly where it got confused."),
        ],
        RecapCards =
        [
            new RecapCard("1.1.1.c1", "What is a program?", "A list of instructions the computer follows exactly, in order, from top to bottom."),
            new RecapCard("1.1.1.c2", "What does Console.WriteLine do?", "Prints a line of text or a value to the console, then moves to the next line."),
            new RecapCard("1.1.1.c3", "Console.WriteLine(\"2 + 2\") vs Console.WriteLine(2 + 2)?", "Text in quotes prints as written: 2 + 2. Without quotes, C# calculates it: 4."),
        ],
    };

    private static LessonContent HowCSharpRuns() => new()
    {
        LessonId = "1.1.2",
        Concept = """
            The code you type is called **source code**. It's written for people to read. Your phone can't run it directly, so it goes through three stages:

            1. **Source code**: the C# you write.
            2. **IL** (Intermediate Language): the **compiler** checks your code and translates it into IL, a compact set of instructions that works on any computer. The IL is stored in a file called an **assembly**.
            3. **Machine code**: when the program runs, the **.NET runtime** translates IL into machine code for your phone's exact CPU, just before each part runs. The tool that does this is called the JIT ("just in time") compiler.

            An analogy: you write a recipe in English (source code). A translator turns it into a universal kitchen shorthand (IL). Then a chef in any kitchen reads the shorthand and cooks with their own tools (machine code).

            This gives you two kinds of mistakes:

            - **Compile-time errors** are caught by the compiler before the program runs, like a missing `;`. They're good news, because nobody had to run broken code to find them.
            - **Run-time errors** only show up while the program runs, like asking for the 10th item in a list of 3. The program crashes with an **exception**.
            """,
        UnderTheHood = """
            Sharpen ships the real C# compiler, called **Roslyn**, inside the app. It's the same one Visual Studio uses. When you tap Run:

            1. Roslyn reads your text into a **syntax tree**, a structure that shows how the pieces of each statement fit together.
            2. It checks meaning: does `Console` exist, and does `WriteLine` accept text?
            3. It writes IL into memory. For `Console.WriteLine("Hi");` the IL is roughly:

            ```
            ldstr "Hi"
            call void [System.Console]System.Console::WriteLine(string)
            ret
            ```

            4. The .NET runtime on your phone loads that IL, and the JIT turns each method into machine code the first time it's called.

            Because IL doesn't depend on the CPU, the same compiled program runs on Windows, Mac, Linux and Android.
            """,
        Examples =
        [
            new WorkedExample(
                "Three stages in one run",
                """
                Console.WriteLine("This text went through three stages:");
                Console.WriteLine("1. Source code (what you typed)");
                Console.WriteLine("2. IL (what the compiler produced)");
                Console.WriteLine("3. Machine code (what your phone ran)");
                """,
                """
                When you tap Run, all three stages happen in about a second.

                - The compiler checks all four lines and produces IL.
                - The runtime turns that IL into machine code.
                - The machine code prints each line.

                If any line had a mistake, you'd get a compile-time error and nothing would print at all.
                """),
            new WorkedExample(
                "Compiles fine, crashes later",
                """
                int[] scores = { 90, 85, 77 };
                Console.WriteLine(scores[0]);
                Console.WriteLine(scores[2]);
                // scores[3] would compile, but crash when run: there is no fourth score.
                """,
                """
                `scores` holds three numbers at positions 0, 1 and 2. You'll meet arrays properly in unit 1.11.

                Reading `scores[3]` is perfectly valid C#, so the compiler accepts it. Only when the program runs does it discover there's no position 3. That's a run-time error.

                Add `Console.WriteLine(scores[3]);` at the end and run it to see the exception.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                "int age = \"twelve\";",
                "Which stage catches this mistake?",
                ["The compiler, before the program runs", "The runtime, while it runs", "Nothing catches it", "The CPU"],
                0,
                "An int must hold a number, and the compiler knows \"twelve\" is text. It's a compile-time error."),
            new PredictQuestion(
                """
                Console.WriteLine("Start");
                int[] items = { 1, 2 };
                Console.WriteLine(items[5]);
                """,
                "What happens when you run this?",
                ["It prints Start, then crashes", "It doesn't compile", "It prints Start and 0", "It prints nothing"],
                0,
                "The code is valid C#, so it compiles and starts running. It crashes only when it reaches the read past the end of the array."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.1.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Name the stages",
                Prompt = "Print the three stages in order, one per line: `Source code`, `IL`, `Machine code`.",
                ExpectedOutput = "Source code\nIL\nMachine code",
                Hint = "Three Console.WriteLine statements.",
                Solution = """
                    Console.WriteLine("Source code");
                    Console.WriteLine("IL");
                    Console.WriteLine("Machine code");
                    """,
            },
            new Exercise
            {
                Id = "1.1.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Make it compile",
                Prompt = "The compiler rejects this program. Fix it so it prints both lines.",
                StarterCode = """
                    Console.WriteLine("Compilers are strict")
                    Console.WriteLine("and that's helpful");
                    """,
                ExpectedOutput = "Compilers are strict\nand that's helpful",
                Hint = "Look at the end of the first line. Compare it to the second.",
                Solution = """
                    Console.WriteLine("Compilers are strict");
                    Console.WriteLine("and that's helpful");
                    """,
            },
            new Exercise
            {
                Id = "1.1.2.e3",
                Tier = ExerciseTier.Stretch,
                Title = "Compile time or run time?",
                Prompt = "For each mistake in the comments, print `compile` if the compiler catches it, or `runtime` if it only shows up while the program runs. One word per line.",
                StarterCode = """
                    // 1. A missing semicolon
                    // 2. Dividing by a number that turns out to be zero
                    // 3. Misspelling Console as Consle
                    """,
                ExpectedOutput = "compile\nruntime\ncompile",
                Hint = "Ask yourself: could the compiler know this just by reading the code? A value that only exists while the program runs can't be checked in advance.",
                Solution = """
                    Console.WriteLine("compile");
                    Console.WriteLine("runtime");
                    Console.WriteLine("compile");
                    """,
            },
            new Exercise
            {
                Id = "1.1.2.e4",
                Tier = ExerciseTier.Challenge,
                Title = "Fix the crash",
                Prompt = "This program compiles but crashes. It should print February's days (28), then the last month's days (31). Fix it without reading past the end.",
                StarterCode = """
                    int[] days = { 31, 28, 31 };
                    Console.WriteLine(days[1]);
                    Console.WriteLine(days[3]);
                    """,
                ExpectedOutput = "28\n31",
                MustNotContain = ["days[3]"],
                Hint = "Positions start at 0. With three items, the positions are 0, 1 and 2.",
                Solution = """
                    int[] days = { 31, 28, 31 };
                    Console.WriteLine(days[1]);
                    Console.WriteLine(days[2]);
                    """,
            },
            new Exercise
            {
                Id = "1.1.2.e5",
                Tier = ExerciseTier.Core,
                Title = "Caught by the compiler",
                Prompt = "The compiler stops this program with **CS0117**: 'Console' does not contain a definition for 'WriteLin'. Fix it so it prints `Compiled!`.",
                StarterCode = "Console.WriteLin(\"Compiled!\");",
                ExpectedOutput = "Compiled!",
                Hint = "A compile-time error means the code never ran. Check the spelling of the method name, letter by letter.",
                Solution = "Console.WriteLine(\"Compiled!\");",
            },
            new Exercise
            {
                Id = "1.1.2.e6",
                Tier = ExerciseTier.Core,
                Title = "The whole journey",
                Prompt = "Print the journey your code takes, exactly like this, on one line:\n\n```\nSource code -> Compiler -> IL -> JIT -> Machine code\n```",
                ExpectedOutput = "Source code -> Compiler -> IL -> JIT -> Machine code",
                Hint = "One WriteLine with the whole line in quotes. The arrow is a minus sign followed by a greater-than sign.",
                Solution = "Console.WriteLine(\"Source code -> Compiler -> IL -> JIT -> Machine code\");",
            },
            new Exercise
            {
                Id = "1.1.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Smarter than it looks",
                Prompt = "This program doesn't even compile: the compiler can see that `10 / 0` divides by zero and reports **CS0020: Division by constant zero**. Change the divisor to 2 so the program prints `Starting` and then `5`.",
                StarterCode = """
                    Console.WriteLine("Starting");
                    Console.WriteLine(10 / 0);
                    """,
                ExpectedOutput = "Starting\n5",
                MustNotContain = ["(5)"],
                Hint = "The compiler reports any mistake it can prove before the program runs. Replace the 0 with a 2.",
                Solution = """
                    Console.WriteLine("Starting");
                    Console.WriteLine(10 / 2);
                    """,
            },
            new Exercise
            {
                Id = "1.1.2.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Warnings are advice",
                Prompt = "This program runs, but the compiler warns (**CS0219**) that `unused` is given a value that's never used. Warnings don't stop a program, but they often point at a real mistake. Print the value of `unused` on a second line so the warning goes away.",
                StarterCode = """
                    int unused = 5;
                    Console.WriteLine("Warnings are advice");
                    """,
                ExpectedOutput = "Warnings are advice\n5",
                MustNotContain = ["(5)"],
                Hint = "Add a Console.WriteLine that prints unused, with no quotes around it.",
                Solution = """
                    int unused = 5;
                    Console.WriteLine("Warnings are advice");
                    Console.WriteLine(unused);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.1.2.d1",
                Prompt = "The compiler says CS0103: The name 'Consle' does not exist. Fix it.",
                BrokenCode = "Consle.WriteLine(\"Hello\");",
                ExpectedOutput = "Hello",
                Hint = "Check the spelling of the first word, letter by letter.",
                Solution = "Console.WriteLine(\"Hello\");",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the C# compiler produce?",
                null,
                ["IL (Intermediate Language), stored in an assembly", "Machine code for one specific CPU", "A web page", "Nothing until you run the program"],
                0,
                "The compiler outputs IL. The runtime turns IL into machine code later."),
            new QuizQuestion(
                "What turns IL into machine code while your program runs?",
                null,
                ["The JIT compiler in the .NET runtime", "Your keyboard", "The source code itself", "The syntax tree"],
                0,
                "JIT means just in time: methods are translated the first time they're called."),
            new QuizQuestion(
                "Why is a compile-time error good news?",
                null,
                ["The mistake was found before anyone ran the program", "It means the program is finished", "It removes the bad code for you", "It makes the program faster"],
                0,
                "Finding mistakes early is cheaper than finding them in a running app."),
            new QuizQuestion(
                "Code compiles, but crashes when it runs. What kind of error is that?",
                null,
                ["A run-time error", "A compile-time error", "A syntax error", "Not an error"],
                0,
                "It only appeared while running, so it's a run-time error, also called an exception."),
        ],
        RecapCards =
        [
            new RecapCard("1.1.2.c1", "The three stages from code to running app?", "Source code → compiler → IL in an assembly → JIT in the runtime → machine code."),
            new RecapCard("1.1.2.c2", "Compile-time vs run-time error?", "Compile-time: caught before running, like a missing ;. Run-time: happens while running, like reading past the end of an array."),
            new RecapCard("1.1.2.c3", "What is IL?", "Intermediate Language: CPU-neutral instructions from the compiler, turned into machine code by the runtime's JIT."),
        ],
    };

    private static LessonContent TourOfTheEditor() => new()
    {
        LessonId = "1.1.3",
        Concept = """
            Sharpen's editor is where you'll spend most of your time, so it's worth knowing every part:

            - **File tabs** along the top. A project can have many files, and `Program.cs` is where it starts.
            - **Line numbers** down the left. Error messages refer to them.
            - **Colours** (syntax highlighting) show what each word is: purple for **keywords** like `int`, teal for **types** like `Console`, yellow for **methods** like `WriteLine`, orange for **text**, and grey for **comments**.
            - **Code keys** above the keyboard for symbols that are awkward on a phone: `{ }`, `( )`, `;`, `=>` and more.
            - **Run** saves, compiles and runs your project. The **Output** tab shows what it prints. The **Problems** tab lists errors in plain English.

            **Comments** are notes for humans. The compiler ignores them completely.

            - `//` starts a comment that runs to the end of the line.
            - `/*` and `*/` wrap a comment that can span several lines.

            Turning code into a comment is called **commenting it out**. It's a quick way to switch a line off without deleting it.
            """,
        UnderTheHood = """
            The colours come from a small scanner that reads your code as you type and labels each word: keyword, type, method, text, number or comment. It's quick, but it only looks at the shape of the code, so it can occasionally colour a word wrongly. The compiler is the final judge.

            When you tap **Run**, Sharpen saves every file, then compiles them all together, then starts your program. Programs run in a safe area that can be stopped with the Stop button, even if they get stuck in a loop.

            Everything is saved automatically as you type, so you never lose work.
            """,
        Examples =
        [
            new WorkedExample(
                "Comments are for humans",
                """
                // This line is a comment. The compiler ignores it.
                Console.WriteLine("Comments don't print."); // A comment can end a line too.
                /* A block comment
                   can span several lines. */
                Console.WriteLine("Only the WriteLine statements run.");
                """,
                """
                Only two lines produce output.

                - Line 1 is entirely a comment.
                - Line 2 runs the statement, then ignores everything after `//`.
                - Lines 3 and 4 are one block comment.
                - Line 5 runs.

                Good comments explain **why** code exists, not what each symbol does.
                """),
            new WorkedExample(
                "Colours tell you what's what",
                """
                string name = "Sharpen";
                int year = 2026;
                Console.WriteLine(name);
                Console.WriteLine(year);
                """,
                """
                Look at the colours in this example:

                - `string` and `int` are keywords (purple).
                - `"Sharpen"` is text (orange), and `2026` is a number.
                - `Console` is a type (teal), and `WriteLine` is a method (yellow).

                If something you meant as a keyword doesn't turn purple, check the spelling.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // Console.WriteLine("A");
                Console.WriteLine("B");
                """,
                "What does this print?",
                ["Only B", "A, then B", "Nothing", "An error"],
                0,
                "The first line is commented out, so the compiler skips it."),
            new PredictQuestion(
                "Console.WriteLine(\"hello\");",
                "Which part does the editor colour orange?",
                ["\"hello\"", "Console", "WriteLine", ";"],
                0,
                "Text in quotes is a string literal, coloured orange."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.1.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Comment it out",
                Prompt = "Switch off the middle line by turning it into a comment, so only the two `Keep` lines print.",
                StarterCode = """
                    Console.WriteLine("Keep me");
                    Console.WriteLine("Hide me");
                    Console.WriteLine("Keep me too");
                    """,
                ExpectedOutput = "Keep me\nKeep me too",
                MustContain = ["//"],
                Hint = "Put // at the very start of the line you want to switch off.",
                Solution = """
                    Console.WriteLine("Keep me");
                    // Console.WriteLine("Hide me");
                    Console.WriteLine("Keep me too");
                    """,
            },
            new Exercise
            {
                Id = "1.1.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Write a comment",
                Prompt = "Print `I can comment!` and add a comment above it explaining what the line does.",
                ExpectedOutput = "I can comment!",
                MustContain = ["//"],
                Hint = "A comment line starts with //. Anything after it is ignored.",
                Solution = """
                    // Tell the world I know how to write comments.
                    Console.WriteLine("I can comment!");
                    """,
            },
            new Exercise
            {
                Id = "1.1.3.e3",
                Tier = ExerciseTier.Stretch,
                Title = "Use the code keys",
                Prompt = "Print exactly: `Braces { } Brackets ( ) Semicolon ;`. Use the code keys above the keyboard for the symbols.",
                ExpectedOutput = "Braces { } Brackets ( ) Semicolon ;",
                Hint = "Inside quotes, these symbols are just text, so they print as they are.",
                Solution = "Console.WriteLine(\"Braces { } Brackets ( ) Semicolon ;\");",
            },
            new Exercise
            {
                Id = "1.1.3.e4",
                Tier = ExerciseTier.Challenge,
                Title = "One block, two lines",
                Prompt = "Use a single block comment (`/* */`) to switch off the lines that print 2 and 3, so only 1 and 4 print.",
                StarterCode = """
                    Console.WriteLine(1);
                    Console.WriteLine(2);
                    Console.WriteLine(3);
                    Console.WriteLine(4);
                    """,
                ExpectedOutput = "1\n4",
                MustContain = ["/*", "*/"],
                Hint = "Put /* before the second statement and */ after the third.",
                Solution = """
                    Console.WriteLine(1);
                    /* Console.WriteLine(2);
                    Console.WriteLine(3); */
                    Console.WriteLine(4);
                    """,
            },
            new Exercise
            {
                Id = "1.1.3.e5",
                Tier = ExerciseTier.Core,
                Title = "Tap the problem",
                Prompt = "Run this and tap the error under the editor: Sharpen jumps to the exact spot. Fix it so the program prints `Tap the error`.",
                StarterCode = "Console.WriteLine(\"Tap the error\")",
                ExpectedOutput = "Tap the error",
                Hint = "The marker sits at the end of the line, where a semicolon belongs.",
                Solution = "Console.WriteLine(\"Tap the error\");",
            },
            new Exercise
            {
                Id = "1.1.3.e6",
                Tier = ExerciseTier.Core,
                Title = "Find the bad line",
                Prompt = "One of these six lines has a typo, and the compiler reports **CS0103: The name 'Consol' does not exist**. Tap the error to jump to it, fix it, and run again.",
                StarterCode = """
                    Console.WriteLine("Mon");
                    Console.WriteLine("Tue");
                    Console.WriteLine("Wed");
                    Console.WriteLine("Thu");
                    Consol.WriteLine("Fri");
                    Console.WriteLine("Sat");
                    """,
                ExpectedOutput = "Mon\nTue\nWed\nThu\nFri\nSat",
                Hint = "The error card tells you the line number. Look for the missing letter.",
                Solution = """
                    Console.WriteLine("Mon");
                    Console.WriteLine("Tue");
                    Console.WriteLine("Wed");
                    Console.WriteLine("Thu");
                    Console.WriteLine("Fri");
                    Console.WriteLine("Sat");
                    """,
            },
            new Exercise
            {
                Id = "1.1.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Symbol practice",
                Prompt = "Print exactly `total = (price + tax) * 2;`, using the code keys above the keyboard for the brackets, the equals sign and the semicolon.",
                ExpectedOutput = "total = (price + tax) * 2;",
                Hint = "It's just text to print, so the whole thing goes inside quotes, followed by the statement's own ); and semicolon.",
                Solution = "Console.WriteLine(\"total = (price + tax) * 2;\");",
            },
            new Exercise
            {
                Id = "1.1.3.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Plan first",
                Prompt = "Good programmers often plan in comments before writing code. Write a three-step plan as three `//` comments, then print `Plan ready`.",
                ExpectedOutput = "Plan ready",
                MustContain = ["//"],
                Hint = "Each comment line starts with //. The compiler ignores them, so only the WriteLine prints.",
                Solution = """
                    // 1. Ask for the customer's name
                    // 2. Look them up
                    // 3. Show their details
                    Console.WriteLine("Plan ready");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.1.3.d1",
                Prompt = "This should print `Hi`. The comment is fine, but something before it isn't.",
                BrokenCode = "Console.WriteLine(\"Hi\") // say hi",
                ExpectedOutput = "Hi",
                Hint = "The statement has to end before the comment starts.",
                Solution = "Console.WriteLine(\"Hi\"); // say hi",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the compiler do with a comment?",
                null,
                ["Ignores it completely", "Prints it", "Runs it as code", "Reports it as an error"],
                0,
                "Comments exist only for people reading the code."),
            new QuizQuestion(
                "Which symbol starts a comment that ends at the end of the line?",
                null,
                ["//", "/*", "#", "--"],
                0,
                "// comments run to the end of the line. /* starts a block comment that needs a closing */."),
            new QuizQuestion(
                "What happens when you tap Run?",
                null,
                ["Sharpen saves, compiles every file, then runs the program", "It only checks the spelling", "It uploads your code", "It deletes errors"],
                0,
                "Run is save, then compile, then run, in that order."),
            new QuizQuestion(
                "Where do you find plain-English explanations of errors?",
                null,
                ["In the Problems tab", "In the comments", "On the Home screen", "Nowhere"],
                0,
                "Each error in the Problems tab has an explanation, a fix, and a link to the lesson that teaches it."),
        ],
        RecapCards =
        [
            new RecapCard("1.1.3.c1", "Two ways to write a comment?", "// comments to the end of the line. /* ... */ wraps a comment that can span lines."),
            new RecapCard("1.1.3.c2", "What does 'commenting out' mean?", "Turning code into a comment so it doesn't run, without deleting it."),
            new RecapCard("1.1.3.c3", "Sharpen's colours?", "Purple: keywords. Teal: types. Yellow: methods. Orange: text. Grey: comments."),
        ],
    };

    private static LessonContent YourFirstProgram() => new()
    {
        LessonId = "1.1.4",
        Concept = """
            Time to write real programs. Three tools get you surprisingly far:

            - `Console.WriteLine(...)` prints something, then moves to a new line.
            - `Console.Write(...)` prints something and stays on the same line.
            - `Console.ReadLine()` waits for the user to type a line, then gives it back as text.

            The traditional first program is a single line:

            ```
            Console.WriteLine("Hello, world!");
            ```

            Three rules catch nearly every beginner:

            1. **C# is case-sensitive.** `Console` works, but `console` doesn't. `WriteLine` works, but `Writeline` doesn't.
            2. **Text needs double quotes.** `"Hello"` is text. `Hello` on its own is treated as a name C# has to look up.
            3. **Statements end with `;`.**

            You can join text together with `+`. For example, `"Hello, " + name + "!"` builds one piece of text from three.
            """,
        UnderTheHood = """
            `Console` is a **class** that comes with .NET. Think of it as a toolbox for the text window. `WriteLine` is a **method**, one of the tools in that box, and the dot means "the WriteLine that belongs to Console".

            `"Hello, world!"` is a **string literal**: text written straight into your code.

            Older C# programs wrap everything in a `class Program` with a `static void Main()` method, because every program needs a starting point. Modern C# lets you skip that and write **top-level statements**. The compiler quietly wraps your lines in a hidden `Main` method for you.

            The compiler also adds some `using` lines for you, such as `using System;`. That's why you can write `Console` instead of `System.Console`.
            """,
        Examples =
        [
            new WorkedExample(
                "Hello, world",
                "Console.WriteLine(\"Hello, world!\");",
                """
                Millions of programmers started with exactly this line. Change the text in the quotes and run it again to make it yours.
                """),
            new WorkedExample(
                "Write vs WriteLine",
                """
                Console.Write("Ready... ");
                Console.Write("set... ");
                Console.WriteLine("go!");
                Console.WriteLine("Next line.");
                """,
                """
                The first two statements use `Write`, so they stay on the same line. Notice the spaces inside the quotes.

                `WriteLine("go!")` finishes that line and moves down, so `Next line.` starts on a fresh line.

                Output:

                ```
                Ready... set... go!
                Next line.
                ```
                """),
            new WorkedExample(
                "Joining text with +",
                """
                Console.WriteLine("Sharpen" + " is " + "running");
                Console.WriteLine("Lucky number: " + 7);
                """,
                """
                `+` joins pieces of text into one, which is called **concatenation**. When one side is text and the other is a number, C# turns the number into text first.

                Spaces only appear where you put them inside the quotes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.Write("A");
                Console.Write("B");
                Console.WriteLine("C");
                """,
                "What does this print?",
                ["ABC on one line", "A, B and C on separate lines", "AB, then C on the next line", "Nothing"],
                0,
                "Write doesn't move to a new line, so all three letters end up on the same line."),
            new PredictQuestion(
                """
                Console.WriteLine("Hello");
                console.WriteLine("World");
                """,
                "What happens?",
                ["It doesn't compile, because console must be written Console", "It prints Hello World", "It prints Hello and World on two lines", "It prints Hello, then crashes"],
                0,
                "C# is case-sensitive. The compiler doesn't know anything called console, so nothing runs at all."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.1.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Hello, Sharpen",
                Prompt = "Print exactly `Hello, Sharpen!`",
                ExpectedOutput = "Hello, Sharpen!",
                Hint = "Watch the comma, the space and the exclamation mark.",
                Solution = "Console.WriteLine(\"Hello, Sharpen!\");",
            },
            new Exercise
            {
                Id = "1.1.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Three lines",
                Prompt = "Print `Line one`, `Line two` and `Line three`, each on its own line.",
                ExpectedOutput = "Line one\nLine two\nLine three",
                Hint = "One WriteLine per line.",
                Solution = """
                    Console.WriteLine("Line one");
                    Console.WriteLine("Line two");
                    Console.WriteLine("Line three");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Build a line in pieces",
                Prompt = "Print `C# is fun` using three `Console.Write` calls: one for `C#`, one for ` is` and one for ` fun`.",
                ExpectedOutput = "C# is fun",
                MustContain = ["Console.Write("],
                Hint = "The spaces have to be inside the quotes: \" is\" starts with a space.",
                Solution = """
                    Console.Write("C#");
                    Console.Write(" is");
                    Console.Write(" fun");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Greet the user",
                Prompt = "Ask for a name, read it with `Console.ReadLine()`, then print `Hello, ` followed by the name and `!`. The check types `Ada`.",
                StarterCode = """
                    Console.WriteLine("What's your name?");
                    string? name = Console.ReadLine();
                    // Print the greeting here.
                    """,
                Input = ["Ada"],
                ExpectedOutput = "What's your name?\nHello, Ada!",
                MustContain = ["Console.ReadLine()"],
                Hint = "Join the pieces with +: \"Hello, \" + name + \"!\"",
                Solution = """
                    Console.WriteLine("What's your name?");
                    string? name = Console.ReadLine();
                    Console.WriteLine("Hello, " + name + "!");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A tiny receipt",
                Prompt = "Print this receipt. Calculate the total with `+` rather than typing it:\n\n```\nCoffee  3\nBagel   2\nTotal   5\n```",
                ExpectedOutput = "Coffee  3\nBagel   2\nTotal   5",
                MustNotContain = ["Total   5"],
                Hint = "Brackets make the maths happen first: \"Total   \" + (3 + 2)",
                Solution = """
                    Console.WriteLine("Coffee  3");
                    Console.WriteLine("Bagel   2");
                    Console.WriteLine("Total   " + (3 + 2));
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Box it",
                Prompt = "Print a box around the word Hello, exactly like this:\n\n```\n+-------+\n| Hello |\n+-------+\n```",
                ExpectedOutput = "+-------+\n| Hello |\n+-------+",
                Hint = "Count the dashes: seven, one for each character between the corners.",
                Solution = """
                    Console.WriteLine("+-------+");
                    Console.WriteLine("| Hello |");
                    Console.WriteLine("+-------+");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e7",
                Tier = ExerciseTier.Core,
                Title = "Loading...",
                Prompt = "Print `Loading... done` on one line using two statements: `Console.Write` for `Loading... ` and `Console.WriteLine` for `done`.",
                ExpectedOutput = "Loading... done",
                MustContain = ["Console.Write(", "Console.WriteLine("],
                Hint = "Write doesn't move to a new line, so the next output continues on the same line. Don't forget the space after the dots.",
                Solution = """
                    Console.Write("Loading... ");
                    Console.WriteLine("done");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Where do you live?",
                Prompt = "Ask `Name?` and read the answer, then ask `City?` and read that answer. Finally print the name, ` lives in ` and the city. The check types `Ada`, then `London`.",
                StarterCode = """
                    Console.WriteLine("Name?");
                    string? name = Console.ReadLine();
                    // Ask for the city, read it, then print the sentence.

                    """,
                Input = ["Ada", "London"],
                ExpectedOutput = "Name?\nCity?\nAda lives in London",
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["\"Ada", "\"London"],
                Hint = "You need two variables, one for each ReadLine. Then join them: name + \" lives in \" + city",
                Solution = """
                    Console.WriteLine("Name?");
                    string? name = Console.ReadLine();
                    Console.WriteLine("City?");
                    string? city = Console.ReadLine();
                    Console.WriteLine(name + " lives in " + city);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.1.4.d1",
                Prompt = "Should print `Hi there`. The compiler says CS0117: 'Console' does not contain a definition for 'Writeline'.",
                BrokenCode = "Console.Writeline(\"Hi there\");",
                ExpectedOutput = "Hi there",
                Hint = "C# is case-sensitive. Compare each letter of the method name with WriteLine.",
                Solution = "Console.WriteLine(\"Hi there\");",
            },
            new DebugDrill
            {
                Id = "1.1.4.d2",
                Prompt = "Should print `Hello`. The compiler says CS0103: The name 'Hello' does not exist.",
                BrokenCode = "Console.WriteLine(Hello);",
                ExpectedOutput = "Hello",
                Hint = "Without quotes, C# thinks Hello is the name of something.",
                Solution = "Console.WriteLine(\"Hello\");",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the difference between Write and WriteLine?",
                null,
                ["WriteLine moves to a new line afterwards; Write doesn't", "Write is faster", "WriteLine can only print numbers", "There's no difference"],
                0,
                "Use Write to keep building the same line."),
            new QuizQuestion(
                "Which line is correct?",
                null,
                ["Console.WriteLine(\"Hi\");", "console.writeline(\"Hi\");", "Console.WriteLine(Hi);", "Console.WriteLine(\"Hi\")"],
                0,
                "Correct capitals, quotes around the text, and a semicolon at the end."),
            new QuizQuestion(
                "What does Console.ReadLine() do?",
                null,
                ["Waits for the user to type a line, then gives it back as text", "Reads the previous line of code", "Prints a line", "Clears the screen"],
                0,
                "It pauses the program until the user presses Enter."),
            new QuizQuestion(
                "Why doesn't your program need a Main method?",
                null,
                ["Top-level statements: the compiler adds a hidden Main for you", "C# never uses Main", "Sharpen removes it", "Main is only for games"],
                0,
                "Every program still has a Main method. The compiler just writes it for you."),
        ],
        RecapCards =
        [
            new RecapCard("1.1.4.c1", "Write vs WriteLine?", "WriteLine prints, then moves to a new line. Write prints and stays on the same line."),
            new RecapCard("1.1.4.c2", "Three rules beginners trip over?", "C# is case-sensitive, text needs double quotes, and statements end with ;."),
            new RecapCard("1.1.4.c3", "What does Console.ReadLine() return?", "The line the user typed, as text, once they press Enter."),
        ],
    };

    private static LessonContent ReadingErrors() => new()
    {
        LessonId = "1.1.5",
        Concept = """
            Every programmer sees errors all day. They aren't a sign you're bad at this. An error means the compiler is pointing at exactly where it got confused.

            A compiler message has three parts:

            ```
            Program.cs(3,18): error CS1002: ; expected
            ```

            - **Where**: file `Program.cs`, line 3, column 18.
            - **What kind**: `error CS1002`. Every message has a code you can look up.
            - **What it expected**: here, a semicolon.

            Four habits make errors easy:

            1. **Fix the first error first.** One mistake can confuse the compiler into reporting several more. Fix the first and the rest often disappear.
            2. **Look at the line, then the line above.** A missing `;` or `)` is often noticed only on the next line.
            3. **Errors stop the program; warnings don't.** A warning is a hint that something looks suspicious. The program still runs.
            4. **Crashes are different.** An **exception** happens while the program runs. It tells you its type (like `FormatException`), a message and where it happened.

            Sharpen's Problems tab adds a plain-English explanation and a fix to every common error.
            """,
        UnderTheHood = """
            When the compiler hits something unexpected, it records a **diagnostic**. Then it pretends the missing piece was there and carries on, so it can report as many problems as possible in one go. That recovery isn't perfect, which is why one real mistake can produce a cascade of follow-on errors.

            Diagnostic codes never change. CS1002 has meant "; expected" for over 20 years, so searching the code always finds the right answer. Microsoft documents every one at learn.microsoft.com.

            Exceptions are objects. When something goes wrong at run time, .NET creates an exception object that describes the problem and throws it up through the methods that were running. If nothing catches it, the program stops and shows you the details. Unit 4.1 teaches you to catch exceptions yourself.
            """,
        Examples =
        [
            new WorkedExample(
                "A warning doesn't stop the program",
                """
                int unused = 5;
                Console.WriteLine("Warnings are hints. This still runs.");
                """,
                """
                Run this and open Problems. You'll see warning CS0219: the variable 'unused' is assigned but its value is never used.

                The program still runs, because warnings don't block compiling. Still, take them seriously: they often point at real bugs.
                """),
            new WorkedExample(
                "Reading a crash",
                """
                string text = "42";
                int number = int.Parse(text);
                Console.WriteLine(number + 1);
                """,
                """
                `int.Parse` turns text into a number, so this prints 43.

                Now change `"42"` to `"forty-two"` and run it again. It still compiles, because it's valid C#. But it crashes while running with a **FormatException**, because "forty-two" isn't digits. Sharpen shows the exception's type and message, plus what it means.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("One")
                Console.WriteLine("Two");
                """,
                "Where does the CS1002 error point?",
                ["The end of line 1, where the ; is missing", "Line 2", "Both lines", "Neither, it runs fine"],
                0,
                "The compiler reports the spot where it expected the semicolon: the end of line 1."),
            new PredictQuestion(
                """
                int total = 10;
                Console.WriteLine(Total);
                """,
                "What do you get?",
                ["Error CS0103: The name 'Total' does not exist", "Error CS1002: ; expected", "It prints 10", "It prints Total"],
                0,
                "total and Total are different names, because C# is case-sensitive."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.1.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Missing semicolons",
                Prompt = "Fix every error so the program prints all three lines.",
                StarterCode = """
                    Console.WriteLine("Errors are normal")
                    Console.WriteLine("Read the first one")
                    Console.WriteLine("Fix it, then run again");
                    """,
                ExpectedOutput = "Errors are normal\nRead the first one\nFix it, then run again",
                Hint = "Run it and read the Problems tab. Each error gives you a line number.",
                Solution = """
                    Console.WriteLine("Errors are normal");
                    Console.WriteLine("Read the first one");
                    Console.WriteLine("Fix it, then run again");
                    """,
            },
            new Exercise
            {
                Id = "1.1.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Capital mistake",
                Prompt = "The compiler says CS0103: The name 'City' does not exist. Fix it so the program prints `Detroit`.",
                StarterCode = """
                    string city = "Detroit";
                    Console.WriteLine(City);
                    """,
                ExpectedOutput = "Detroit",
                Hint = "Compare how the name is written where it's created and where it's used.",
                Solution = """
                    string city = "Detroit";
                    Console.WriteLine(city);
                    """,
            },
            new Exercise
            {
                Id = "1.1.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Unclosed text",
                Prompt = "Fix the error CS1010: Newline in constant, so the program prints `Almost there`.",
                StarterCode = "Console.WriteLine(\"Almost there);",
                ExpectedOutput = "Almost there",
                Hint = "Text has to start and end with a double quote.",
                Solution = "Console.WriteLine(\"Almost there\");",
            },
            new Exercise
            {
                Id = "1.1.5.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Fix the first error first",
                Prompt = "One small mistake causes several errors here. Find the real one and fix it so all three steps print.",
                StarterCode = """
                    Console.WriteLine("Step 1";
                    Console.WriteLine("Step 2");
                    Console.WriteLine("Step 3");
                    """,
                ExpectedOutput = "Step 1\nStep 2\nStep 3",
                Hint = "Every ( needs a matching ). Look at line 1.",
                Solution = """
                    Console.WriteLine("Step 1");
                    Console.WriteLine("Step 2");
                    Console.WriteLine("Step 3");
                    """,
            },
            new Exercise
            {
                Id = "1.1.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Wrong kind of value",
                Prompt = "The compiler says CS0029: Cannot implicitly convert type 'string' to 'int'. Fix it so the program prints `Age: 30`.",
                StarterCode = """
                    int age = "30";
                    Console.WriteLine("Age: " + age);
                    """,
                ExpectedOutput = "Age: 30",
                Hint = "An int holds a number. Quotes make something text.",
                Solution = """
                    int age = 30;
                    Console.WriteLine("Age: " + age);
                    """,
            },
            new Exercise
            {
                Id = "1.1.5.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Crash detective",
                Prompt = "This prints all three names and then crashes with an IndexOutOfRangeException. You haven't learned loops yet, but read the hint and fix the crash.",
                StarterCode = """
                    string[] names = { "Ada", "Grace", "Linus" };
                    for (int i = 0; i <= names.Length; i++)
                    {
                        Console.WriteLine(names[i]);
                    }
                    """,
                ExpectedOutput = "Ada\nGrace\nLinus",
                MustContain = ["names.Length"],
                Hint = "The loop counts i = 0, 1, 2, 3. There are three names, at positions 0, 1 and 2. The condition i <= names.Length lets i reach 3. Which comparison stops at 2?",
                Solution = """
                    string[] names = { "Ada", "Grace", "Linus" };
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine(names[i]);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.1.5.e7",
                Tier = ExerciseTier.Core,
                Title = "Text needs quotes",
                Prompt = "The compiler reports several errors about `Good` and `morning`. One missing pair of characters causes all of them. Fix it so the program prints `Good morning`.",
                StarterCode = "Console.WriteLine(Good morning);",
                ExpectedOutput = "Good morning",
                Hint = "Without quotes, C# tries to read Good and morning as names of things. Text needs double quotes around it.",
                Solution = "Console.WriteLine(\"Good morning\");",
            },
            new Exercise
            {
                Id = "1.1.5.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Close the bracket",
                Prompt = "The compiler says **CS1026: ) expected**. Fix it so the program prints `Nearly there`.",
                StarterCode = "Console.WriteLine(\"Nearly there\";",
                ExpectedOutput = "Nearly there",
                Hint = "Every ( needs a matching ). Where should the closing bracket go?",
                Solution = "Console.WriteLine(\"Nearly there\");",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.1.5.d1",
                Prompt = "No error message this time. This program runs, but prints `Total: 55` instead of `Total: 10`. Bugs without errors are the sneakiest kind.",
                BrokenCode = "Console.WriteLine(\"Total: \" + 5 + 5);",
                ExpectedOutput = "Total: 10",
                Hint = "C# works left to right: \"Total: \" + 5 makes text, then + 5 adds more text. Brackets change the order.",
                Solution = "Console.WriteLine(\"Total: \" + (5 + 5));",
            },
            new DebugDrill
            {
                Id = "1.1.5.d2",
                Prompt = "The error points at line 2, but the mistake is on line 1. Fix it so it prints `30`.",
                BrokenCode = """
                    int x = 10
                    int y = 20;
                    Console.WriteLine(x + y);
                    """,
                ExpectedOutput = "30",
                Hint = "When the error points at a line that looks fine, check the line above.",
                Solution = """
                    int x = 10;
                    int y = 20;
                    Console.WriteLine(x + y);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In this message, what does (3,18) mean?",
                "Program.cs(3,18): error CS1002: ; expected",
                ["Line 3, column 18", "Error number 3 of 18", "It took 3.18 seconds", "Version 3.18"],
                0,
                "Line first, then column: the exact spot the compiler stopped understanding."),
            new QuizQuestion(
                "You get six errors. Which do you fix first?",
                null,
                ["The first one, because the others are often caused by it", "The last one", "The shortest one", "All of them at once"],
                0,
                "One real mistake can trigger a cascade. Fix the first, run again, repeat."),
            new QuizQuestion(
                "Can a program with warnings run?",
                null,
                ["Yes. Only errors stop it from compiling", "No, warnings block it", "Only if there are fewer than 3", "Only on a computer"],
                0,
                "Warnings are hints. Still read them, because they often point at real bugs."),
            new QuizQuestion(
                "What does 'Unhandled exception: FormatException' tell you?",
                null,
                ["The program compiled, then crashed while running because some text wasn't in the expected format", "The code didn't compile", "Your phone is out of storage", "The file needs formatting"],
                0,
                "Exceptions happen at run time. FormatException usually means Parse got text that isn't a number."),
        ],
        RecapCards =
        [
            new RecapCard("1.1.5.c1", "The three parts of a compiler message?", "Where (file, line, column), what kind (a code like CS1002), and what the compiler expected."),
            new RecapCard("1.1.5.c2", "Six errors at once: what do you do?", "Fix the first one and run again. Later errors are often caused by the first."),
            new RecapCard("1.1.5.c3", "Error vs warning vs exception?", "Error: won't compile. Warning: compiles, but looks suspicious. Exception: compiled, then crashed while running."),
        ],
    };

    private static LessonContent HowToPractise() => new()
    {
        LessonId = "1.1.6",
        Concept = """
            You learn to code the way you learn an instrument: by playing, a little every day. Reading about code isn't enough. Your fingers and brain need the reps.

            Every lesson in Sharpen has the same eight steps: concept, under the hood, examples, predict, practice, debug, quick check and recap.

            Practice exercises come in three tiers:

            - **Core**: always do these. They're the minimum to move on confidently.
            - **Stretch**: do most of these. They make the idea stick.
            - **Challenge**: try these when you're curious. It's fine to come back later.

            Good habits:

            1. **Type examples yourself.** Don't copy and paste. Typing builds memory.
            2. **Predict before you run.** Guessing first, then checking, is the fastest way to learn.
            3. **Break things on purpose.** Delete a `;` and read the error. Now you'll recognise it forever.
            4. **Struggle before the solution.** Try for real, use the hint, and only open the solution if you're still stuck.
            5. **Review every day.** The review deck takes 10 to 15 minutes.
            """,
        UnderTheHood = """
            Memory fades on a predictable curve: you forget most of something new within days unless you recall it again. Each time you successfully recall it, the memory lasts longer than before.

            That's **spaced repetition**, and Sharpen's review deck is built on it. When you finish a lesson, its recap cards join your deck. Each time you review a card, you rate how well you remembered it:

            - **Again**: it comes back later today.
            - **Hard**: the gap grows a little.
            - **Good**: the gap grows a lot: 1 day, then 3, then about a week, then weeks.
            - **Easy**: the gap grows even more.

            Sharpen uses a simplified version of the SM-2 method behind most flashcard apps. Each card has an "ease" that adjusts to how hard you find it.
            """,
        Examples =
        [
            new WorkedExample(
                "Break it on purpose",
                """
                Console.WriteLine("Experiment 1: run me as I am.");
                // Experiment 2: delete the semicolon above and run again.
                // Experiment 3: change WriteLine to Write and run again.
                """,
                """
                Do each experiment, then undo it.

                - Experiment 2 shows you CS1002.
                - Experiment 3 shows what Write does differently.

                Two minutes of deliberate breaking saves hours of confusion later.
                """),
            new WorkedExample(
                "How the review gaps grow",
                """
                int gap = 1;
                Console.WriteLine("Review 1: after " + gap + " day");
                gap = 3;
                Console.WriteLine("Review 2: after " + gap + " days");
                gap = gap * 2 + 1;
                Console.WriteLine("Review 3: after about " + gap + " days");
                gap = gap * 2 + 2;
                Console.WriteLine("Review 4: after about " + gap + " days");
                """,
                """
                This program models how the gaps grow when you keep remembering a card: 1, 3, 7, then 16 days. A few minutes of review keeps hundreds of ideas fresh.

                `gap = gap * 2 + 1;` reads the current value of gap, calculates a new one and stores it back. You'll learn this properly in unit 1.3.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gap = 3;
                gap = gap * 2;
                Console.WriteLine(gap);
                """,
                "What does this print?",
                ["6", "3", "32", "gap"],
                0,
                "gap starts at 3. The second line calculates 3 * 2 and stores 6 back in gap."),
            new PredictQuestion(
                "// You rated a review card: Again",
                "When will you see that card next?",
                ["Later today", "In a week", "Never", "In a month"],
                0,
                "Again means you didn't remember it, so it comes straight back."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.1.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Your study plan",
                Prompt = "Print these three lines exactly:\n\n```\nCore: always\nStretch: usually\nChallenge: when curious\n```",
                ExpectedOutput = "Core: always\nStretch: usually\nChallenge: when curious",
                Hint = "Three WriteLine statements. Copy the punctuation exactly.",
                Solution = """
                    Console.WriteLine("Core: always");
                    Console.WriteLine("Stretch: usually");
                    Console.WriteLine("Challenge: when curious");
                    """,
            },
            new Exercise
            {
                Id = "1.1.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A daily habit",
                Prompt = "If you review for 15 minutes a day, how many minutes is that in a week? Print the answer, letting C# do the maths.",
                ExpectedOutput = "105",
                MustNotContain = ["105"],
                Hint = "A week has 7 days.",
                Solution = "Console.WriteLine(15 * 7);",
            },
            new Exercise
            {
                Id = "1.1.6.e3",
                Tier = ExerciseTier.Stretch,
                Title = "Days to go",
                Prompt = "The full course is about 3,040 hours. At 2 hours a day, how many days is that? Print the answer, calculated with `/`.",
                ExpectedOutput = "1520",
                MustNotContain = ["1520"],
                MustContain = ["/"],
                Hint = "Divide the total hours by the hours per day. Write numbers without commas: 3040.",
                Solution = "Console.WriteLine(3040 / 2);",
            },
            new Exercise
            {
                Id = "1.1.6.e4",
                Tier = ExerciseTier.Challenge,
                Title = "Weeks and days",
                Prompt = "A leap year has 366 days. Print how many full weeks that is and how many days are left over, as `52 weeks and 2 days`. Calculate both numbers.",
                ExpectedOutput = "52 weeks and 2 days",
                MustContain = ["%"],
                MustNotContain = ["52 weeks"],
                Hint = "For whole numbers, / gives the whole part of a division (366 / 7 is 52) and % gives the remainder (366 % 7 is 2). Join it all with +.",
                Solution = "Console.WriteLine(366 / 7 + \" weeks and \" + 366 % 7 + \" days\");",
            },
            new Exercise
            {
                Id = "1.1.6.e5",
                Tier = ExerciseTier.Core,
                Title = "An hour a day",
                Prompt = "If you study for 1 hour a day, 5 days a week, for 4 weeks, how many hours is that? Print the answer, letting C# do the maths.",
                ExpectedOutput = "20",
                MustNotContain = ["20"],
                Hint = "Multiply all three numbers together.",
                Solution = "Console.WriteLine(1 * 5 * 4);",
            },
            new Exercise
            {
                Id = "1.1.6.e6",
                Tier = ExerciseTier.Core,
                Title = "Cards in the deck",
                Prompt = "Each lesson adds 3 cards to your review deck. Print how many cards the 6 lessons of unit 1.1 add.",
                ExpectedOutput = "18",
                MustNotContain = ["18"],
                Hint = "Cards per lesson times the number of lessons.",
                Solution = "Console.WriteLine(3 * 6);",
            },
            new Exercise
            {
                Id = "1.1.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "When is the fourth review?",
                Prompt = "If you keep answering Good, a card comes back after 1 day, then 3 more days, then 8, then 20. Print `Day ` followed by the day of the fourth review, calculated with `+`.",
                ExpectedOutput = "Day 32",
                MustNotContain = ["32"],
                Hint = "Brackets make the numbers add up before they're joined to the text: \"Day \" + (1 + 3 + 8 + 20)",
                Solution = "Console.WriteLine(\"Day \" + (1 + 3 + 8 + 20));",
            },
            new Exercise
            {
                Id = "1.1.6.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Percentage done",
                Prompt = "You've finished 3 of 6 lessons. Print the percentage, followed by `%`, so the output is `50%`. Calculate the number.",
                ExpectedOutput = "50%",
                MustNotContain = ["50"],
                Hint = "Multiply first, then divide: 3 * 100 / 6. Then join the % sign with +.",
                Solution = "Console.WriteLine(3 * 100 / 6 + \"%\");",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.1.6.d1",
                Prompt = "This should print `Review 5 cards` but prints `Review 23 cards`. Fix the maths.",
                BrokenCode = "Console.WriteLine(\"Review \" + 2 + 3 + \" cards\");",
                ExpectedOutput = "Review 5 cards",
                Hint = "Once the text starts, + joins instead of adding. Use brackets so the numbers are added first.",
                Solution = "Console.WriteLine(\"Review \" + (2 + 3) + \" cards\");",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When should you open an exercise's solution?",
                null,
                ["After a real attempt and the hint, if you're still stuck", "Straight away, to save time", "Never", "Before reading the exercise"],
                0,
                "The struggle is where the learning happens. The solution is a safety net, not a shortcut."),
            new QuizQuestion(
                "Why do review cards come back after longer and longer gaps?",
                null,
                ["Recalling something just before you'd forget it makes the memory last longest", "To save battery", "Because older lessons matter less", "It's random"],
                0,
                "Each successful recall strengthens the memory, so the next gap can be longer."),
            new QuizQuestion(
                "Which exercise tier should you always complete?",
                null,
                ["Core", "Stretch", "Challenge", "None of them"],
                0,
                "Core exercises are the foundation for the lessons that follow."),
            new QuizQuestion(
                "What's the best way to learn from an example?",
                null,
                ["Type it yourself, run it, then change things and predict what happens", "Read it twice", "Copy and paste it", "Skip it"],
                0,
                "Typing, predicting and experimenting turn reading into understanding."),
        ],
        RecapCards =
        [
            new RecapCard("1.1.6.c1", "The three exercise tiers?", "Core: always. Stretch: usually. Challenge: when you're curious."),
            new RecapCard("1.1.6.c2", "What is spaced repetition?", "Reviewing just before you'd forget, at growing gaps (1 day, 3 days, about a week…), so memories last."),
            new RecapCard("1.1.6.c3", "Five practice habits?", "Type it yourself, predict before running, break things on purpose, struggle before the solution, review daily."),
        ],
    };
}
