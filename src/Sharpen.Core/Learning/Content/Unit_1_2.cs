namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.2, Syntax basics: the grammar every C# file is built from.</summary>
internal static class Unit_1_2
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        StatementsAndSemicolons(),
        BlocksAndBraces(),
        Comments(),
        TopLevelStatementsAndMain(),
        NamespacesAndUsings(),
        GlobalAndImplicitUsings(),
        NamingRulesAndConventions(),
        CodeStyleAndFormatting(),
    ];

    private static LessonContent StatementsAndSemicolons() => new()
    {
        LessonId = "1.2.1",
        Concept = """
            A **statement** is one complete instruction. You've already written plenty:

            ```
            Console.WriteLine("Hello!");
            ```

            In English, a sentence ends with a full stop. In C#, a statement ends with a **semicolon** `;`. The semicolon is how the compiler knows one instruction has finished and the next one starts.

            **Line breaks don't matter to the compiler.** Only the semicolon does. That means:

            - You can put **several statements on one line**: `Console.Write("A"); Console.Write("B");`
            - You can spread **one statement over several lines**, which helps when a line gets long:

            ```
            Console.WriteLine(
                "This is still one statement.");
            ```

            Most of the time you'll write one statement per line, because it's easiest to read. But knowing the real rule helps you understand errors.

            **What counts as a statement?** It has to *do* something. These are the kinds you'll meet first:

            - A **call**: `Console.WriteLine("Hi");` runs a method.
            - A **declaration**: `int score = 10;` creates a variable (unit 1.3 covers these properly).
            - An **assignment**: `score = 20;` changes a variable.

            A plain value is not a statement. `2 + 2;` calculates 4 and then throws it away, so C# rejects it with error **CS0201**. To use the value, hand it to something, like `Console.WriteLine(2 + 2);`.

            **Which lines don't need a semicolon?** Empty lines, comments, and lines that only open or close a block with `{` or `}`. You'll meet blocks in the next lesson.

            **The two errors to know:**

            - **CS1002: ; expected** means a semicolon is missing. Sharpen puts the marker at the end of the line that needs it.
            - **CS0201** means a line computes a value but does nothing with it.
            """,
        UnderTheHood = """
            Before the compiler can understand your code, it reads the text in two passes.

            1. **The lexer** chops the text into **tokens**, the words and symbols of C#. `Console.WriteLine("Hi");` becomes seven tokens: `Console`, `.`, `WriteLine`, `(`, `"Hi"`, `)` and `;`. Spaces, line breaks and comments are not tokens. They're stored as **trivia**, extra information attached to the tokens around them, which is why the compiler doesn't care about line breaks.
            2. **The parser** reads the tokens and builds a **syntax tree**, the same way you'd diagram a sentence. When it sees `;`, it knows a statement is complete.

            When a semicolon is missing, the parser reaches the next token and realises the statement should already have ended. It inserts an imaginary `;` so it can carry on, and reports CS1002 at the spot where the real one should be: straight after the previous token. That's why the error lands at the end of the line with the mistake, not on the next line.

            Recovering like this lets the compiler report several errors at once, but it also means one mistake can cause a few confusing follow-on errors. Fix the first one, and the rest often disappear.

            Fun fact: a semicolon on its own, `;`, is a legal **empty statement**. It does nothing. You'll almost never want one, so a double semicolon `;;` is usually just a harmless typo.
            """,
        Examples =
        [
            new WorkedExample(
                "Line breaks don't end statements",
                """
                Console.Write("One "); Console.Write("two ");
                Console.WriteLine(
                    "three");
                """,
                """
                This program has **three** statements, even though it's three lines long in a different way.

                - Line 1 holds two statements. Each ends with its own `;`.
                - Lines 2 and 3 are a single statement. The compiler keeps reading until it finds the `;` after `"three")`.

                The output is `One two three` on one line, because `Write` doesn't move to a new line and only the final `WriteLine` does.

                Readability matters more than the compiler's rules, though. One statement per line is the normal style.
                """),
            new WorkedExample(
                "Three kinds of statement",
                """
                int apples = 3;
                apples = apples + 2;
                Console.WriteLine(apples);
                """,
                """
                Each line is a different kind of statement.

                1. `int apples = 3;` is a **declaration**. It makes a variable called `apples` holding 3.
                2. `apples = apples + 2;` is an **assignment**. It works out `apples + 2` (5) and stores it back in `apples`.
                3. `Console.WriteLine(apples);` is a **call**. It runs `WriteLine`, which prints `5`.

                Every one of them *does* something, which is what makes it a valid statement. Try adding a line that says just `apples + 1;` and read the CS0201 error.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.Write("A"); Console.Write("B");
                Console.WriteLine("C");
                """,
                "What does this print?",
                ["ABC on one line", "A, B and C on separate lines", "AB on one line, then C on the next", "An error, because two statements share a line"],
                0,
                "Two statements on one line are fine. Write stays on the same line, so A, B and C all end up together, and WriteLine finishes the line."),
            new PredictQuestion(
                """
                Console.WriteLine(
                    10
                    +
                    5);
                """,
                "What does this print?",
                ["15", "10, then +, then 5 on separate lines", "105", "An error, because the statement is split up"],
                0,
                "The line breaks are just trivia. The compiler sees one statement: Console.WriteLine(10 + 5);"),
            new PredictQuestion(
                """
                Console.WriteLine("Done");;
                """,
                "What happens?",
                ["It prints Done", "Error CS1002", "It prints Done twice", "It prints Done;"],
                0,
                "The extra ; is an empty statement that does nothing. It's harmless, but it's tidier to delete it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Semicolon hunt",
                Prompt = "Two statements are missing their semicolons. Add them so the program prints `Red`, `Green` and `Blue`.",
                StarterCode = """
                    Console.WriteLine("Red")
                    Console.WriteLine("Green")
                    Console.WriteLine("Blue");
                    """,
                ExpectedOutput = "Red\nGreen\nBlue",
                Hint = "Look at the end of the first two lines. Every statement needs a ; at its end.",
                Solution = """
                    Console.WriteLine("Red");
                    Console.WriteLine("Green");
                    Console.WriteLine("Blue");
                    """,
            },
            new Exercise
            {
                Id = "1.2.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Do something with it",
                Prompt = "The compiler says **CS0201**: only assignment, call, increment, decrement, await, and new object expressions can be used as a statement. Turn the line into a statement that prints the answer.",
                StarterCode = "7 * 6;",
                ExpectedOutput = "42",
                MustNotContain = ["42"],
                Hint = "7 * 6 calculates a value but does nothing with it. Hand it to Console.WriteLine.",
                Solution = "Console.WriteLine(7 * 6);",
            },
            new Exercise
            {
                Id = "1.2.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Three statements, one line",
                Prompt = "Print `Ready`, `Steady` and `Go!` on separate lines, but write all three statements on a **single line** of code.",
                ExpectedOutput = "Ready\nSteady\nGo!",
                Hint = "Each statement still needs its own semicolon. Put a space after each ; to keep it readable.",
                Solution = "Console.WriteLine(\"Ready\"); Console.WriteLine(\"Steady\"); Console.WriteLine(\"Go!\");",
            },
            new Exercise
            {
                Id = "1.2.1.e4",
                Tier = ExerciseTier.Core,
                Title = "One statement, many lines",
                Prompt = "Print the sum of 100, 250 and 75. Let C# do the maths, and spread the single statement over **at least four lines**: `Console.WriteLine(` on the first line, then each number on its own line.",
                ExpectedOutput = "425",
                MustNotContain = ["425"],
                Hint = "The compiler keeps reading until it finds the ;, so line breaks inside the brackets are fine. Put the + signs at the start of the number lines.",
                Solution = """
                    Console.WriteLine(
                        100
                        + 250
                        + 75);
                    """,
            },
            new Exercise
            {
                Id = "1.2.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Squeeze it into one",
                Prompt = "This prints `Sharpen!` using three statements. Rewrite it so a **single** `Console.WriteLine` statement prints the same thing. Don't use `Console.Write`.",
                StarterCode = """
                    Console.Write("Sharp");
                    Console.Write("en");
                    Console.WriteLine("!");
                    """,
                ExpectedOutput = "Sharpen!",
                MustNotContain = ["Console.Write("],
                Hint = "You could type the whole word in one piece of text, or join the three pieces with +.",
                Solution = "Console.WriteLine(\"Sharp\" + \"en\" + \"!\");",
            },
            new Exercise
            {
                Id = "1.2.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Count the statements",
                Prompt = """
                    How many statements are in this code? Print the number.

                    ```
                    Console.Write("Hi"); Console.Write(" ");
                    Console.WriteLine(
                        "there");
                    Console.WriteLine();
                    ```
                    """,
                StarterCode = "// Print how many statements the code in the prompt has.\n",
                ExpectedOutput = "4",
                Hint = "Count the semicolons, not the lines.",
                Solution = "Console.WriteLine(4);",
            },
            new Exercise
            {
                Id = "1.2.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Semicolon in the wrong place",
                Prompt = "The second statement has a semicolon in the middle, which splits it into two broken pieces. Fix it so the program prints `Almost` and then `Fixed`.",
                StarterCode = """
                    Console.WriteLine("Almost");
                    Console.WriteLine;("Fixed");
                    """,
                ExpectedOutput = "Almost\nFixed",
                Hint = "A semicolon ends a statement. Where should the second statement end?",
                Solution = """
                    Console.WriteLine("Almost");
                    Console.WriteLine("Fixed");
                    """,
            },
            new Exercise
            {
                Id = "1.2.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Fix every error",
                Prompt = "Fix this program so it prints `Step 1`, `Step 2`, the answer to 10 + 20, and `Step 3`, each on its own line. Let C# calculate the answer.",
                StarterCode = """
                    Console.WriteLine("Step 1")
                    Console.WriteLine("Step 2");;
                    10 + 20;
                    Console.WriteLine("Step 3")
                    """,
                ExpectedOutput = "Step 1\nStep 2\n30\nStep 3",
                MustNotContain = ["30"],
                Hint = "Three things are wrong and one thing is only untidy. Read the errors from the top: two semicolons are missing, and one line computes a value without doing anything with it. The ;; is an empty statement, harmless but worth tidying.",
                Solution = """
                    Console.WriteLine("Step 1");
                    Console.WriteLine("Step 2");
                    Console.WriteLine(10 + 20);
                    Console.WriteLine("Step 3");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.1.d1",
                Prompt = "This should print `Statements end with semicolons` on one line. The error says CS1002: ; expected. Where?",
                BrokenCode = """
                    Console.Write("Statements ");
                    Console.Write("end with ")
                    Console.WriteLine("semicolons");
                    """,
                ExpectedOutput = "Statements end with semicolons",
                Hint = "The marker sits at the end of line 2, right where the missing ; belongs.",
                Solution = """
                    Console.Write("Statements ");
                    Console.Write("end with ");
                    Console.WriteLine("semicolons");
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.1.d2",
                Prompt = "This should print `Hello`. The compiler says CS0201. Make the line do something.",
                BrokenCode = "\"Hello\";",
                ExpectedOutput = "Hello",
                Hint = "Text on its own is just a value. Which method prints a value?",
                Solution = "Console.WriteLine(\"Hello\");",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What tells the C# compiler that a statement has ended?",
                null,
                ["A semicolon", "The end of the line", "A full stop", "A closing bracket"],
                0,
                "Line breaks are ignored. Only the ; ends a statement."),
            new QuizQuestion(
                "Does this compile?",
                "Console.WriteLine(\n    \"Hi\");",
                ["Yes, one statement can span several lines", "No, a statement must fit on one line", "No, the quotes are on the wrong line", "Only if you add a ; after ("],
                0,
                "The compiler keeps reading until the semicolon, so splitting a statement is fine."),
            new QuizQuestion(
                "Why is `5 + 5;` an error?",
                null,
                ["It calculates a value but does nothing with it", "5 + 5 is too hard to calculate", "Numbers need quotes", "It needs two semicolons"],
                0,
                "A statement has to do something, like call a method or assign a variable. That's error CS0201."),
            new QuizQuestion(
                "Which of these needs a semicolon at the end?",
                null,
                ["Console.WriteLine(\"Hi\")", "// print a greeting", "An empty line", "/* a note */"],
                0,
                "Comments and empty lines aren't statements, so they never need a semicolon."),
            new QuizQuestion(
                "Where does the CS1002 marker appear when a semicolon is missing?",
                null,
                ["At the end of the line that's missing it", "At the start of the next line", "At the top of the file", "At the end of the file"],
                0,
                "The compiler reports it straight after the last token of the unfinished statement."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.1.c1", "What is a statement?", "One complete instruction, like Console.WriteLine(\"Hi\"); It ends with a semicolon."),
            new RecapCard("1.2.1.c2", "Do line breaks matter to the compiler?", "No. A statement ends at its ;, so one statement can span lines and one line can hold several statements."),
            new RecapCard("1.2.1.c3", "What does CS0201 mean?", "A line computes a value but does nothing with it, like 2 + 2; Hand the value to something, such as Console.WriteLine."),
            new RecapCard("1.2.1.c4", "What does CS1002 mean?", "; expected. A semicolon is missing at the end of the marked line."),
        ],
    };

    private static LessonContent BlocksAndBraces() => new()
    {
        LessonId = "1.2.2",
        Concept = """
            A **block** is a group of statements wrapped in **braces** `{ }`, also called curly brackets.

            ```
            {
                Console.WriteLine("I'm inside a block.");
                Console.WriteLine("So am I.");
            }
            ```

            A block behaves like a single unit. That matters because lots of C# features control "the next statement", and a block lets that one statement contain many. For example, `if` runs the next statement only when something is true. Give it a block, and it runs the whole group:

            ```
            if (age >= 18)
            {
                Console.WriteLine("Adult");
                Console.WriteLine("Can vote");
            }
            ```

            You'll learn `if` properly in unit 1.7. Blocks also hold the code inside methods, loops and classes, so you'll see braces everywhere.

            **Braces come in pairs.** Every `{` needs a matching `}`. The code inside is indented by four spaces so you can see where the block starts and ends.

            **Indentation is for humans only.** The compiler ignores it completely. Only braces group statements. Badly indented code still runs, but it can make you believe something that isn't true.

            **Blocks create scope.** A variable declared inside a block only exists from its declaration to that block's closing `}`. Try to use it after the block and you get **CS0103: The name does not exist in the current context**. Code inside a block can still see variables from outside it, though. It's like a one-way mirror: inner blocks see out, outer code can't see in.

            Two separate blocks can each have their own variable with the same name. But a block can't reuse a name that's already in use outside it, because then the name would mean two things at once (error **CS0136**).

            **Know your brackets:**

            - `{ }` braces group statements.
            - `( )` parentheses hold method arguments and control maths order.
            - `[ ]` square brackets pick items out of an array (unit 1.11).
            """,
        UnderTheHood = """
            In the syntax tree, a block is a `BlockSyntax` node: an opening brace, a list of statements and a closing brace. When the parser hits the end of the file with a brace still open, it reports **CS1513: } expected**. An extra `}` with nothing to close gives **CS1022** instead.

            Scope is a compile-time idea. As the compiler binds each name, it walks outwards through the enclosing blocks looking for a declaration. Found in the current block or any block around it? Fine. Not found? CS0103.

            At run time, blocks mostly disappear. The compiler gives every local variable in a method a slot in the method's stack frame, often reusing the same slot for variables in sibling blocks. No code runs when a block "opens" or "closes". So scope is a rule that protects you from using a value that's out of context, not a cost you pay at run time.

            One more thing you've been relying on: your top-level statements are themselves placed inside a block. The compiler wraps them in a hidden method, and every variable you declare at the top level lives in that method's outermost block. Lesson 1.2.4 shows exactly what gets generated.
            """,
        Examples =
        [
            new WorkedExample(
                "A block groups statements",
                """
                Console.WriteLine("Before the block");
                {
                    Console.WriteLine("Inside the block");
                    Console.WriteLine("Still inside");
                }
                Console.WriteLine("After the block");
                """,
                """
                The braces mark lines 3 and 4 as a group. On its own, a block doesn't change the order: everything still runs top to bottom, so you get all four lines in order.

                Notice the style. The `{` and `}` sit on their own lines, lined up with the code outside, and the code inside is indented by four spaces. This is the standard C# style, and Sharpen's editor indents for you after you type `{` and press Enter.
                """),
            new WorkedExample(
                "Scope: names live inside their block",
                """
                int bonus = 5;
                {
                    int score = 10;
                    Console.WriteLine(score + bonus);
                }
                {
                    int score = 20;
                    Console.WriteLine(score + bonus);
                }
                """,
                """
                This prints `15`, then `25`.

                - `bonus` is declared outside both blocks, so both blocks can see it.
                - Each block declares its own `score`. They're two different variables that happen to share a name, and each disappears at its block's `}`.

                Try adding `Console.WriteLine(score);` as the last line. You'll get CS0103, because no `score` exists out there.
                """),
            new WorkedExample(
                "A peek at why blocks matter",
                """
                int age = 20;
                if (age >= 18)
                {
                    Console.WriteLine("Adult");
                    Console.WriteLine("Can vote");
                }
                Console.WriteLine("Done");
                """,
                """
                `if (age >= 18)` runs the next statement only when the condition is true. The block makes the next statement a group of two.

                Change `age` to `12` and run it again: only `Done` prints, because the whole block is skipped. You'll learn `if` properly in unit 1.7.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                {
                    Console.WriteLine("1");
                    {
                        Console.WriteLine("2");
                    }
                    Console.WriteLine("3");
                }
                """,
                "What does this print?",
                ["1, 2 and 3 on separate lines", "2, 1 and 3 on separate lines", "Only 1 and 3", "An error, because blocks can't be nested"],
                0,
                "Blocks can be nested as deep as you like. They group code, but they don't change the top-to-bottom order."),
            new PredictQuestion(
                """
                {
                    int x = 5;
                }
                Console.WriteLine(x);
                """,
                "What happens?",
                ["Error CS0103: x doesn't exist outside its block", "It prints 5", "It prints 0", "It prints x"],
                0,
                "x only exists until the } of the block where it was declared."),
            new PredictQuestion(
                """
                {
                Console.WriteLine("A");
                        Console.WriteLine("B");
                }
                """,
                "What does this print?",
                ["A, then B", "Only A", "Only B", "An error, because the indentation is wrong"],
                0,
                "The compiler ignores indentation. It's messy, but it runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Wrap it in a block",
                Prompt = "Put the two `Middle` lines inside a block, indented by four spaces. The output should stay the same.",
                StarterCode = """
                    Console.WriteLine("Open");
                    Console.WriteLine("Middle 1");
                    Console.WriteLine("Middle 2");
                    Console.WriteLine("Close");
                    """,
                ExpectedOutput = "Open\nMiddle 1\nMiddle 2\nClose",
                MustContain = ["{", "}"],
                Hint = "Add a line with { before Middle 1 and a line with } after Middle 2.",
                Solution = """
                    Console.WriteLine("Open");
                    {
                        Console.WriteLine("Middle 1");
                        Console.WriteLine("Middle 2");
                    }
                    Console.WriteLine("Close");
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Close the block",
                Prompt = "The compiler says **CS1513: } expected**. Close the block straight after the `Inside` line, so the program prints `Inside` and then `Outside`.",
                StarterCode = """
                    {
                        Console.WriteLine("Inside");
                    Console.WriteLine("Outside");
                    """,
                ExpectedOutput = "Inside\nOutside",
                Hint = "Every { needs a matching }. Add one on its own line after the Inside statement.",
                Solution = """
                    {
                        Console.WriteLine("Inside");
                    }
                    Console.WriteLine("Outside");
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Out of scope",
                Prompt = "The last line fails with **CS0103: The name 'lives' does not exist in the current context**. Move the print statement so it can see `lives`, and the program prints `3`.",
                StarterCode = """
                    {
                        int lives = 3;
                    }
                    Console.WriteLine(lives);
                    """,
                ExpectedOutput = "3",
                Hint = "lives only exists inside the braces. Move the WriteLine line inside the block, after the declaration.",
                Solution = """
                    {
                        int lives = 3;
                        Console.WriteLine(lives);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Same name, separate blocks",
                Prompt = "Add a second block below the first one. Inside it, declare its own `string item = \"Book\";` and print it. The output should be `Pen`, then `Book`.",
                StarterCode = """
                    {
                        string item = "Pen";
                        Console.WriteLine(item);
                    }
                    // Add a second block here with its own item.
                    """,
                ExpectedOutput = "Pen\nBook",
                Hint = "Sibling blocks can each declare a variable with the same name, because each one disappears at its own }.",
                Solution = """
                    {
                        string item = "Pen";
                        Console.WriteLine(item);
                    }
                    {
                        string item = "Book";
                        Console.WriteLine(item);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A block inside a block",
                Prompt = "Write an outer block that prints `Outer start` and `Outer end`. Between those two lines, put an inner block that prints `Inner`. Indent each level by four more spaces.",
                ExpectedOutput = "Outer start\nInner\nOuter end",
                MustContain = ["{", "}"],
                Hint = "Open the outer block, print the first line, open the inner block, print Inner, close the inner block, print the last line, close the outer block.",
                Solution = """
                    {
                        Console.WriteLine("Outer start");
                        {
                            Console.WriteLine("Inner");
                        }
                        Console.WriteLine("Outer end");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One name, two meanings",
                Prompt = "The compiler says **CS0136**: a local variable named `total` can't be declared in this scope because `total` already means something here. Rename the inner variable to `bonus` so the program prints `20`, then `10`.",
                StarterCode = """
                    int total = 10;
                    {
                        int total = 20;
                        Console.WriteLine(total);
                    }
                    Console.WriteLine(total);
                    """,
                ExpectedOutput = "20\n10",
                MustContain = ["bonus"],
                Hint = "The inner block can see the outer total, so declaring another total inside would be ambiguous. Rename both uses of the inner one.",
                Solution = """
                    int total = 10;
                    {
                        int bonus = 20;
                        Console.WriteLine(bonus);
                    }
                    Console.WriteLine(total);
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One brace too many",
                Prompt = "There's a `}` with nothing to close, so the compiler gives up with **CS1022**. Fix it so the program prints `One` and `Two`.",
                StarterCode = """
                    {
                        Console.WriteLine("One");
                    }
                    }
                    Console.WriteLine("Two");
                    """,
                ExpectedOutput = "One\nTwo",
                Hint = "Count them: there's one { but two }.",
                Solution = """
                    {
                        Console.WriteLine("One");
                    }
                    Console.WriteLine("Two");
                    """,
            },
            new Exercise
            {
                Id = "1.2.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Smuggle a value out",
                Prompt = """
                    This should print the total (`10`), then the last price (`6`). The last line fails because `price` only lives inside the blocks.

                    Fix it by declaring `int lastPrice = 0;` **before** the blocks, setting it inside the second block, and printing `lastPrice` at the end.
                    """,
                StarterCode = """
                    int total = 0;
                    {
                        int price = 4;
                        total = total + price;
                    }
                    {
                        int price = 6;
                        total = total + price;
                    }
                    Console.WriteLine(total);
                    Console.WriteLine(price);
                    """,
                ExpectedOutput = "10\n6",
                MustContain = ["lastPrice"],
                MustNotContain = ["WriteLine(6)"],
                Hint = "Inner blocks can see and change variables from outside, just like total. Add lastPrice = price; inside the second block.",
                Solution = """
                    int total = 0;
                    int lastPrice = 0;
                    {
                        int price = 4;
                        total = total + price;
                    }
                    {
                        int price = 6;
                        total = total + price;
                        lastPrice = price;
                    }
                    Console.WriteLine(total);
                    Console.WriteLine(lastPrice);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.2.d1",
                Prompt = "It's 15 degrees, so this should only print `Done`. Instead it prints `Wear shorts` too. The indentation suggests both lines belong to the `if`, but it's lying.",
                BrokenCode = """
                    int temperature = 15;
                    if (temperature > 20)
                        Console.WriteLine("Warm");
                        Console.WriteLine("Wear shorts");
                    Console.WriteLine("Done");
                    """,
                ExpectedOutput = "Done",
                Hint = "Without braces, if controls only the very next statement. Wrap both indented lines in a block.",
                Solution = """
                    int temperature = 15;
                    if (temperature > 20)
                    {
                        Console.WriteLine("Warm");
                        Console.WriteLine("Wear shorts");
                    }
                    Console.WriteLine("Done");
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.2.d2",
                Prompt = "The compiler says **CS1513: } expected** at the very end of the file. Should print `Block` and `Nested`.",
                BrokenCode = """
                    {
                        Console.WriteLine("Block");
                        {
                            Console.WriteLine("Nested");
                        }
                    """,
                ExpectedOutput = "Block\nNested",
                Hint = "Count the braces: two { but only one }. The outer block never closes.",
                Solution = """
                    {
                        Console.WriteLine("Block");
                        {
                            Console.WriteLine("Nested");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What do braces `{ }` do?",
                null,
                ["Group statements into a block", "Mark text to print", "Hold method arguments", "Turn code into a comment"],
                0,
                "A block lets a group of statements act as one, and it creates a scope for variables."),
            new QuizQuestion(
                "Does indentation change what your code does?",
                null,
                ["No, only braces group statements", "Yes, indented lines belong to the line above", "Yes, but only inside if", "Only tabs count, not spaces"],
                0,
                "Indentation is for people reading the code. The compiler ignores it."),
            new QuizQuestion(
                "What does this print?",
                "{ int a = 1; }\n{ int a = 2; Console.WriteLine(a); }",
                ["2", "1", "An error: a is declared twice", "1, then 2"],
                0,
                "Sibling blocks each get their own a. The second block prints its own value."),
            new QuizQuestion(
                "What are `( )` called?",
                null,
                ["Parentheses", "Braces", "Square brackets", "Angle brackets"],
                0,
                "( ) are parentheses, { } are braces and [ ] are square brackets."),
            new QuizQuestion(
                "Where can you use a variable declared inside a block?",
                null,
                ["From its declaration to that block's closing }", "Anywhere in the file", "Only on the line where it's declared", "Only in other blocks"],
                0,
                "That region is the variable's scope."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.2.c1", "What is a block?", "Statements grouped with { }. It acts as one unit and creates a scope."),
            new RecapCard("1.2.2.c2", "What is scope?", "Where a name can be used: from its declaration to the } of its block. Inner blocks can see outer variables, not the other way round."),
            new RecapCard("1.2.2.c3", "Does indentation matter to C#?", "No. Only braces group statements. Indent four spaces per level so people can see the structure."),
            new RecapCard("1.2.2.c4", "CS1513 vs CS1022", "CS1513: a { was never closed. CS1022: there's a } with nothing to close."),
        ],
    };

    private static LessonContent Comments() => new()
    {
        LessonId = "1.2.3",
        Concept = """
            A **comment** is a note for people. The compiler throws comments away, so they never change what your program does.

            C# has three kinds:

            - **Line comments** start with `//` and run to the end of the line. They can sit on their own line or after code.
            - **Block comments** start with `/*` and end with `*/`. They can span many lines, or sit in the middle of a line.
            - **XML documentation comments** start with `///` and describe a class or method in a structured way.

            ```
            // Seconds in a day: 60 seconds × 60 minutes × 24 hours
            Console.WriteLine(60 * 60 * 24); // 86400
            ```

            **What makes a good comment?** The code already says *what* it does. A good comment says *why*, or warns about something surprising.

            - Weak: `// add 1 to count`. The code says that already.
            - Strong: `// Count from 1, because customers number their orders from 1`.

            Comments can go out of date when the code changes and the comment doesn't. When a comment and the code disagree, the code is what actually runs.

            **Commenting out** means turning code into a comment to switch it off for a while. It's handy for testing. Sharpen's editor makes it quick, but don't leave piles of dead code lying around: delete it once you're sure.

            **Two traps:**

            - **Block comments don't nest.** In `/* a /* b */ c */`, the first `*/` ends the comment, leaving `c */` as broken code.
            - **`//` inside text isn't a comment.** In `Console.WriteLine("https://sharpen.dev");` the slashes are just characters in the text.

            **XML doc comments** go on the line above a class or method. They use tags, like HTML:

            ```
            /// <summary>Adds 20% sales tax to a price.</summary>
            /// <param name="price">The price before tax.</param>
            /// <returns>The price including tax.</returns>
            ```

            Editors show these as tooltips wherever the method is used, so whoever calls your code can see what it does without opening it. You'll write lots of methods from unit 1.9, and documenting them is a professional habit worth starting now.
            """,
        UnderTheHood = """
            The lexer treats comments as **trivia**, the same as spaces and line breaks. They're attached to the nearest token in the syntax tree, so tools can still see them (that's how an editor can colour them), but the compiler never turns them into instructions. Not a single byte of a comment ends up in your compiled program.

            That's also why block comments can't nest. The lexer isn't counting. When it sees `/*`, it skips forward to the very next `*/`, whatever is in between.

            XML doc comments are special trivia. The compiler parses them into a structure of elements, checks them if asked, and can write them to an `.xml` file next to the compiled `.dll`. When you install a library from NuGet, that file comes with it, and it's where your editor's tooltips come from. Every tooltip you've seen for `Console.WriteLine` started life as a `///` comment in .NET's own source code.

            The tags you'll use most:

            - `<summary>`: one or two sentences on what it is or does.
            - `<param name="x">`: what one input means.
            - `<returns>`: what comes back.
            - `<remarks>`, `<example>` and `<see cref="..."/>` for extra detail and links.
            """,
        Examples =
        [
            new WorkedExample(
                "Line and block comments",
                """
                /*
                   Delivery calculator
                   Works out the cost of shipping one parcel.
                */

                // The courier charges a fixed fee plus a price per kilogram.
                Console.WriteLine(5 + 2 * 3); // 5 fee + 2 per kg × 3 kg
                """,
                """
                - The block comment at the top is a file header: what the program is for.
                - The line comment above the statement explains the *why*: the pricing rule.
                - The comment at the end of the line explains where each number comes from.

                The program prints `11`. Delete every comment and it still prints `11`: comments never change behaviour.
                """),
            new WorkedExample(
                "Documenting a method",
                """
                Console.WriteLine(Shop.AddTax(100));

                static class Shop
                {
                    /// <summary>Adds 20% sales tax to a price.</summary>
                    /// <param name="price">The price before tax, in whole pounds.</param>
                    /// <returns>The price including tax.</returns>
                    public static int AddTax(int price)
                    {
                        return price * 120 / 100;
                    }
                }
                """,
                """
                Don't worry about the class and method syntax yet. Unit 1.9 covers methods. For now, look at the three `///` lines:

                - `<summary>` says what `AddTax` does.
                - `<param name="price">` explains the input. The name must match the parameter.
                - `<returns>` describes what comes back.

                It prints `120`. In a full editor like Visual Studio, hovering over `AddTax` on the first line would show this documentation as a tooltip.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Visit https://sharpen.dev"); // our site
                """,
                "What does this print?",
                ["Visit https://sharpen.dev", "Visit https:", "Visit https://sharpen.dev // our site", "An error, because of the // in the text"],
                0,
                "Inside quotes, // is just text. The real comment starts after the semicolon."),
            new PredictQuestion(
                """
                Console.WriteLine(1 /* one */ + 2 /* two */);
                """,
                "What does this print?",
                ["3", "1 + 2", "1 /* one */ + 2", "An error"],
                0,
                "Block comments can sit in the middle of a statement. The compiler sees Console.WriteLine(1 + 2);"),
            new PredictQuestion(
                """
                // Console.WriteLine("A");
                Console.WriteLine("B"); // Console.WriteLine("C");
                """,
                "What does this print?",
                ["B", "A and B", "B and C", "Nothing"],
                0,
                "A is commented out, and everything after // on the second line is a comment too."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Leave a note",
                Prompt = "This prints the number of seconds in a day, but nobody would guess that. Add a `//` comment that explains it, either above the line or at the end of it.",
                StarterCode = "Console.WriteLine(60 * 60 * 24);",
                ExpectedOutput = "86400",
                MustContain = ["//"],
                Hint = "For example: // 60 seconds × 60 minutes × 24 hours",
                Solution = """
                    // Seconds in a day: 60 seconds × 60 minutes × 24 hours
                    Console.WriteLine(60 * 60 * 24);
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Label each line",
                Prompt = "A gym costs 12 a week. Add a comment at the **end** of each line saying what it works out: the rough monthly cost (4 weeks) and the yearly cost (52 weeks).",
                StarterCode = """
                    Console.WriteLine(12 * 4);
                    Console.WriteLine(12 * 52);
                    """,
                ExpectedOutput = "48\n624",
                MustContain = ["//"],
                Hint = "Put // after the semicolon, then your note.",
                Solution = """
                    Console.WriteLine(12 * 4);  // cost per month, roughly
                    Console.WriteLine(12 * 52); // cost per year
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A file header",
                Prompt = "Add a block comment (`/* */`) at the top that spans at least two lines: what the program is, and who wrote it.",
                StarterCode = """
                    Console.WriteLine("Inventory report");
                    Console.WriteLine("Items: 3");
                    """,
                ExpectedOutput = "Inventory report\nItems: 3",
                MustContain = ["/*", "*/"],
                Hint = "Start with /* on the first line, write your notes, and finish with */.",
                Solution = """
                    /*
                       Inventory report
                       Written by me while learning C#.
                    */
                    Console.WriteLine("Inventory report");
                    Console.WriteLine("Items: 3");
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Trust the comment?",
                Prompt = "The comment and the code disagree. This time the comment is right. Fix the code so it prints what the comment promises.",
                StarterCode = """
                    // Print the number of days in a week
                    Console.WriteLine(5);
                    """,
                ExpectedOutput = "7",
                Hint = "How many days are there in a week?",
                Solution = """
                    // Print the number of days in a week
                    Console.WriteLine(7);
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Document a method",
                Prompt = "Add an XML doc comment above `ToFahrenheit` with a `<summary>` that explains what it does. Each doc line starts with `///`.",
                StarterCode = """
                    Console.WriteLine(Temperature.ToFahrenheit(100));

                    static class Temperature
                    {
                        public static int ToFahrenheit(int celsius)
                        {
                            return celsius * 9 / 5 + 32;
                        }
                    }
                    """,
                ExpectedOutput = "212",
                MustContain = ["///", "<summary>", "</summary>"],
                Hint = "Put a line like /// <summary>Converts a Celsius temperature to Fahrenheit.</summary> directly above public static int ToFahrenheit.",
                Solution = """
                    Console.WriteLine(Temperature.ToFahrenheit(100));

                    static class Temperature
                    {
                        /// <summary>Converts a Celsius temperature to Fahrenheit.</summary>
                        public static int ToFahrenheit(int celsius)
                        {
                            return celsius * 9 / 5 + 32;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Describe the input and output",
                Prompt = "`ToSeconds` already has a summary. Add a `<param name=\"minutes\">` line describing the input and a `<returns>` line describing the result.",
                StarterCode = """
                    Console.WriteLine(Time.ToSeconds(5));

                    static class Time
                    {
                        /// <summary>Converts minutes to seconds.</summary>
                        public static int ToSeconds(int minutes)
                        {
                            return minutes * 60;
                        }
                    }
                    """,
                ExpectedOutput = "300",
                MustContain = ["<param name=\"minutes\">", "</param>", "<returns>", "</returns>"],
                Hint = "Add two more /// lines under the summary: one with <param name=\"minutes\">...</param> and one with <returns>...</returns>.",
                Solution = """
                    Console.WriteLine(Time.ToSeconds(5));

                    static class Time
                    {
                        /// <summary>Converts minutes to seconds.</summary>
                        /// <param name="minutes">How many minutes to convert.</param>
                        /// <returns>The same length of time in seconds.</returns>
                        public static int ToSeconds(int minutes)
                        {
                            return minutes * 60;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Close the comment",
                Prompt = "The block comment on line 1 is never closed, so it swallows the whole program and the compiler reports **CS1035: End-of-file found, '*/' expected**. Close it at the end of line 1.",
                StarterCode = """
                    /* Prices are in whole pounds.
                    Console.WriteLine("Tea: 2");
                    Console.WriteLine("Cake: 3");
                    """,
                ExpectedOutput = "Tea: 2\nCake: 3",
                Hint = "A block comment runs until */. Add */ after the word pounds.",
                Solution = """
                    /* Prices are in whole pounds. */
                    Console.WriteLine("Tea: 2");
                    Console.WriteLine("Cake: 3");
                    """,
            },
            new Exercise
            {
                Id = "1.2.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Comments don't nest",
                Prompt = "The plan was to switch off the `A` and `B` lines so only `C` prints. But the old note on line 2 has its own `*/`, which ends the block comment early. Fix it so only `C` prints.",
                StarterCode = """
                    /*
                    Console.WriteLine("A"); /* old note */
                    Console.WriteLine("B");
                    */
                    Console.WriteLine("C");
                    """,
                ExpectedOutput = "C",
                Hint = "Line comments don't have this problem: // ignores everything to the end of the line, including /* and */. Comment out each of the two lines with // instead.",
                Solution = """
                    // Console.WriteLine("A"); /* old note */
                    // Console.WriteLine("B");
                    Console.WriteLine("C");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.3.d1",
                Prompt = "This should print `Total:` and then `10` on the next line. The second statement never runs. Why?",
                BrokenCode = "Console.WriteLine(\"Total:\"); // Console.WriteLine(4 + 6);",
                ExpectedOutput = "Total:\n10",
                Hint = "Everything after // is a comment, including the second statement. Give it its own line.",
                Solution = """
                    Console.WriteLine("Total:");
                    Console.WriteLine(4 + 6);
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.3.d2",
                Prompt = "This should print `Price: 5`, with ` per item` as a comment. Instead the note is printed too.",
                BrokenCode = "Console.WriteLine(\"Price: 5 // per item\");",
                ExpectedOutput = "Price: 5",
                Hint = "Inside quotes, // is just text. Close the text and the statement first, then start the comment.",
                Solution = "Console.WriteLine(\"Price: 5\"); // per item",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which of these starts a comment that runs to the end of the line?",
                null,
                ["//", "/*", "#", "--"],
                0,
                "// is a line comment. /* starts a block comment that runs until */."),
            new QuizQuestion(
                "What does the compiler do with comments?",
                null,
                ["Ignores them, so they never reach the compiled program", "Runs them after the code", "Prints them to the console", "Checks them for spelling"],
                0,
                "Comments are trivia. They exist only for people reading the source code."),
            new QuizQuestion(
                "Which comment is most useful above `retries = retries + 1;`?",
                null,
                ["// The server often drops the first request, so try once more", "// Add 1 to retries", "// retries", "// This is a line of code"],
                0,
                "The code already says what it does. The best comment explains why."),
            new QuizQuestion(
                "What are `///` comments for?",
                null,
                ["Documenting classes and methods, shown as tooltips in editors", "Commenting out three lines at once", "Making text bold", "Hiding code from other programmers"],
                0,
                "XML doc comments describe code in a structured way that tools understand."),
            new QuizQuestion(
                "What happens with this line?",
                "/* outer /* inner */ still a comment? */",
                ["The first */ ends the comment, so the rest is broken code", "Everything is a comment", "Only inner is a comment", "It prints still a comment?"],
                0,
                "Block comments don't nest. The lexer stops at the first */ it finds."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.3.c1", "The three kinds of comment", "// runs to the end of the line. /* */ covers any span. /// is an XML doc comment for classes and methods."),
            new RecapCard("1.2.3.c2", "What should a good comment explain?", "Why the code does something, or anything surprising. The code already says what it does."),
            new RecapCard("1.2.3.c3", "Do block comments nest?", "No. The first */ ends the comment, however many /* came before it."),
            new RecapCard("1.2.3.c4", "The main XML doc tags", "<summary> what it does, <param name=\"x\"> what an input means, <returns> what comes back."),
        ],
    };

    private static LessonContent TopLevelStatementsAndMain() => new()
    {
        LessonId = "1.2.4",
        Concept = """
            Every program needs an **entry point**: the place where it starts running.

            For most of C#'s history, that was always a method called `Main` inside a class:

            ```
            class Program
            {
                static void Main()
                {
                    Console.WriteLine("Hello!");
                }
            }
            ```

            That's a lot of ceremony for one line of real code. So in 2020, C# 9 added **top-level statements**: you write statements straight into a file, and the compiler builds the class and `Main` for you. Everything you've written so far has been top-level statements.

            **Both styles produce the same kind of program.** Top-level statements are the modern default for small programs and for the `Program.cs` of most new apps. The explicit `Main` style is still everywhere in existing code, so you need to read both.

            **Rules for top-level statements:**

            - Only **one file** in a project can have them. Two would mean two entry points.
            - In that file, they must come **before** any class or namespace declarations. Classes go at the bottom (error **CS8803** otherwise).
            - You can still use `args` (the command-line arguments) and `await`, and `return 0;` sets the exit code.

            **Rules for Main:**

            - It must be called `Main`, with a capital M. C# is case-sensitive, so `main` doesn't count.
            - It must be `static`. You'll learn what that means in unit 2.5. For now: the program needs to call it before any objects exist.
            - It can return `void` or `int`, or `Task` and `Task<int>` when it's `async`.
            - It can take a `string[] args` parameter, or nothing.
            - There must be exactly one. Two `Main` methods gives error **CS0017**, and none gives **CS5001**.

            **The exit code** is a number a program hands back to whatever started it. `0` means success, anything else means something went wrong. Scripts and build tools check it. Sharpen shows it on the Run screen when it isn't 0.
            """,
        UnderTheHood = """
            Top-level statements are a compiler trick. When the compiler sees them, it generates something like this for you:

            ```
            partial class Program
            {
                static void <Main>$(string[] args)
                {
                    // your statements go here
                }
            }
            ```

            The method's real name, `<Main>$`, contains characters you can't type in C#, so you can never call it by accident. The class is called `Program`. If your statements use `await`, the method becomes `async Task`. If they `return` a number, it returns `int`.

            Any methods you write among the top-level statements become **local functions** inside `<Main>$`. Classes you write after them become normal classes.

            When the compiler writes the finished assembly, it records which method is the entry point in the assembly's metadata. To start your program, the .NET runtime reads that record and calls the method. Sharpen does exactly the same thing: it compiles your code, loads the assembly, finds its entry point and calls it with an empty `args` array.

            If a file has top-level statements **and** a class with a `Main` method, the top-level statements win. The compiler warns you with **CS7022** that it's ignoring `Main`.
            """,
        Examples =
        [
            new WorkedExample(
                "The classic Main style",
                """
                class Program
                {
                    static void Main()
                    {
                        Console.WriteLine("Hello from Main!");
                    }
                }
                """,
                """
                - `class Program` declares a class to hold the method. The name `Program` is a convention, not a rule.
                - `static void Main()` is the entry point. `static` means it can run without creating a `Program` object first, and `void` means it doesn't return a value.
                - The braces nest: the class's block holds the method, and the method's block holds the statements.

                Running it prints `Hello from Main!`.
                """),
            new WorkedExample(
                "The same program, top-level",
                """
                Console.WriteLine("Hello from top-level statements!");
                """,
                """
                One line instead of seven. The compiler wraps it in a class and an entry-point method for you, so the two programs end up almost identical once compiled.

                Use top-level statements when they make code shorter and clearer, which is most of the time. You'll see explicit `Main` methods in older code, in some libraries' samples, and whenever a team prefers the structure to be spelled out.
                """),
            new WorkedExample(
                "Statements first, classes after",
                """
                Console.WriteLine(Greeter.Greet("Ada"));

                class Greeter
                {
                    public static string Greet(string name)
                    {
                        return "Hello, " + name + "!";
                    }
                }
                """,
                """
                A file can mix top-level statements and classes, as long as the statements come first.

                Line 1 calls the `Greet` method in the `Greeter` class below it, which builds `Hello, Ada!`. You'll write methods like this from unit 1.9. For now, notice the order: move line 1 to the bottom and you'll get error CS8803.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Top-level");

                class Starter
                {
                    static void Main()
                    {
                        Console.WriteLine("Main");
                    }
                }
                """,
                "What happens?",
                ["It prints Top-level, with warning CS7022 that Main is ignored", "It prints Main", "It prints Top-level, then Main", "Error: two entry points"],
                0,
                "When a file has top-level statements, they're the entry point. Main becomes an ordinary method that nobody calls."),
            new PredictQuestion(
                """
                class Program
                {
                    static void main()
                    {
                        Console.WriteLine("Hi");
                    }
                }
                """,
                "What happens?",
                ["Error CS5001: there's no static Main method", "It prints Hi", "It prints nothing", "A warning, then Hi"],
                0,
                "C# is case-sensitive. main and Main are different names, so the program has no entry point."),
            new PredictQuestion(
                """
                Console.WriteLine(args.Length);
                """,
                "Sharpen starts programs without command-line arguments. What does this print?",
                ["0", "1", "An error: args isn't declared", "Nothing"],
                0,
                "Top-level programs get args automatically. With no arguments, it's an empty array, so its Length is 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Fill in Main",
                Prompt = "Inside `Main`, print `Inside Main`.",
                StarterCode = """
                    class Program
                    {
                        static void Main()
                        {
                            // Print "Inside Main" here.
                        }
                    }
                    """,
                ExpectedOutput = "Inside Main",
                MustContain = ["static void Main"],
                Hint = "Replace the comment with a Console.WriteLine statement. Keep it inside Main's braces.",
                Solution = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("Inside Main");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Make it top-level",
                Prompt = "Rewrite this program using top-level statements, with no class and no `Main`. It should print the same two lines.",
                StarterCode = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("Line A");
                            Console.WriteLine("Line B");
                        }
                    }
                    """,
                ExpectedOutput = "Line A\nLine B",
                MustNotContain = ["Main", "class"],
                Hint = "Keep only the two Console.WriteLine statements, and remove everything around them.",
                Solution = """
                    Console.WriteLine("Line A");
                    Console.WriteLine("Line B");
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Make it classic",
                Prompt = "Go the other way: rewrite this top-level program with a `Program` class and a `static void Main()` method.",
                StarterCode = """
                    Console.WriteLine("Welcome");
                    Console.WriteLine("to Main");
                    """,
                ExpectedOutput = "Welcome\nto Main",
                MustContain = ["class Program", "static void Main"],
                Hint = "class Program { static void Main() { ...your two statements... } }, laid out over several lines with indentation.",
                Solution = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("Welcome");
                            Console.WriteLine("to Main");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Capital M",
                Prompt = "The compiler says **CS5001: Program does not contain a static 'Main' method suitable for an entry point**. But there's a method right there. Fix it so the program prints `Found it`.",
                StarterCode = """
                    class Program
                    {
                        static void main()
                        {
                            Console.WriteLine("Found it");
                        }
                    }
                    """,
                ExpectedOutput = "Found it",
                MustContain = ["Main"],
                Hint = "C# is case-sensitive. Look closely at the method's name.",
                Solution = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("Found it");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Statements go first",
                Prompt = "The compiler says **CS8803: Top-level statements must precede namespace and type declarations**. Fix the order so the program prints `Drink water`.",
                StarterCode = """
                    class Helper
                    {
                        public static string Tip()
                        {
                            return "Drink water";
                        }
                    }

                    Console.WriteLine(Helper.Tip());
                    """,
                ExpectedOutput = "Drink water",
                MustContain = ["Helper.Tip()"],
                Hint = "Move the Console.WriteLine line to the very top of the file.",
                Solution = """
                    Console.WriteLine(Helper.Tip());

                    class Helper
                    {
                        public static string Tip()
                        {
                            return "Drink water";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Call into a class",
                Prompt = "Add a top-level statement that prints the result of `Calculator.Double(21)`. Don't type the answer yourself.",
                StarterCode = """
                    // Add your statement here, above the class.

                    class Calculator
                    {
                        public static int Double(int number)
                        {
                            return number * 2;
                        }
                    }
                    """,
                ExpectedOutput = "42",
                MustNotContain = ["42"],
                Hint = "Console.WriteLine(Calculator.Double(21)); at the top of the file.",
                Solution = """
                    Console.WriteLine(Calculator.Double(21));

                    class Calculator
                    {
                        public static int Double(int number)
                        {
                            return number * 2;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Arguments in Main",
                Prompt = "Give `Main` a `string[] args` parameter, then print `Arguments: ` followed by `args.Length`. Sharpen passes no arguments, so it prints `Arguments: 0`.",
                StarterCode = """
                    class Program
                    {
                        static void Main()
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Arguments: 0",
                MustContain = ["string[] args", "args.Length"],
                Hint = "Change the first line of the method to static void Main(string[] args), then join the text and the number with +.",
                Solution = """
                    class Program
                    {
                        static void Main(string[] args)
                        {
                            Console.WriteLine("Arguments: " + args.Length);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Report success",
                Prompt = "Change `Main` so it returns an exit code: make it `static int Main()`, keep printing `All good`, then `return 0;` to report success. Run it and look for the exit code on the Run screen (Sharpen only shows codes other than 0, so try `return 3;` too, then change it back).",
                StarterCode = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("All good");
                        }
                    }
                    """,
                ExpectedOutput = "All good",
                MustContain = ["static int Main", "return 0;"],
                Hint = "Swap void for int, then add return 0; as the last statement inside Main.",
                Solution = """
                    class Program
                    {
                        static int Main()
                        {
                            Console.WriteLine("All good");
                            return 0;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.4.d1",
                Prompt = "The compiler says **CS0017: Program has more than one entry point defined**. Should print `Real start`. Keep `Program.Main` as the entry point.",
                BrokenCode = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("Real start");
                        }
                    }

                    class Backup
                    {
                        static void Main()
                        {
                            Console.WriteLine("Backup start");
                        }
                    }
                    """,
                ExpectedOutput = "Real start",
                Hint = "A program can only start in one place. Rename the method in Backup to something else, like Run.",
                Solution = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("Real start");
                        }
                    }

                    class Backup
                    {
                        static void Run()
                        {
                            Console.WriteLine("Backup start");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.4.d2",
                Prompt = "The compiler says **CS5001**: no static Main method. Should print `Static start`.",
                BrokenCode = """
                    class Program
                    {
                        void Main()
                        {
                            Console.WriteLine("Static start");
                        }
                    }
                    """,
                ExpectedOutput = "Static start",
                Hint = "The name is right this time. Main must also be static.",
                Solution = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("Static start");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a program's entry point?",
                null,
                ["The method where the program starts running", "The first class in the file", "The line with the first comment", "The last statement in the file"],
                0,
                "The runtime calls the entry point to start your program. It's either Main or the method generated from top-level statements."),
            new QuizQuestion(
                "How many files in a project can contain top-level statements?",
                null,
                ["One", "As many as you like", "One per class", "None, they're only for scripts"],
                0,
                "Top-level statements become the entry point, and a program can only have one."),
            new QuizQuestion(
                "Which of these is NOT a valid entry point?",
                null,
                ["static string Main()", "static void Main()", "static int Main(string[] args)", "static async Task Main()"],
                0,
                "Main can return void, int, Task or Task<int>. A string means nothing to the operating system."),
            new QuizQuestion(
                "In a file with top-level statements, where do classes go?",
                null,
                ["After the statements", "Before the statements", "Anywhere", "In a different file only"],
                0,
                "Statements first, then classes and namespaces. Otherwise you get CS8803."),
            new QuizQuestion(
                "What does an exit code of 0 usually mean?",
                null,
                ["The program finished successfully", "The program crashed", "The program printed nothing", "The program ran for 0 seconds"],
                0,
                "By convention 0 means success and anything else means some kind of failure."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.4.c1", "What is the entry point?", "The method the runtime calls to start the program: Main, or the hidden method the compiler builds from top-level statements."),
            new RecapCard("1.2.4.c2", "Top-level statement rules", "Only one file can have them, and they must come before any classes or namespaces in that file."),
            new RecapCard("1.2.4.c3", "Valid Main methods", "Must be static and called Main. Returns void, int, Task or Task<int>. Takes string[] args or nothing."),
            new RecapCard("1.2.4.c4", "CS5001 vs CS0017", "CS5001: no entry point found. CS0017: more than one entry point."),
        ],
    };

    private static LessonContent NamespacesAndUsings() => new()
    {
        LessonId = "1.2.5",
        Concept = """
            .NET comes with tens of thousands of ready-made types: classes like `Console`, `Math` and `StringBuilder`. To keep them organised, they're grouped into **namespaces**, like folders on your phone.

            A namespace's name can have several parts, separated by dots, from general to specific:

            - `System` holds the basics, like `Console` and `Math`.
            - `System.Text` holds tools for working with text, like `StringBuilder`.
            - `System.Collections.Generic` holds collections, like `List` (unit 3.1).

            Every type has a **full name** that includes its namespace. The full name of `Console` is `System.Console`, so this works:

            ```
            System.Console.WriteLine("Hi");
            ```

            Typing full names everywhere would be exhausting. A **using directive** at the top of the file says "when I write a short name, look in this namespace too":

            ```
            using System.Text;

            StringBuilder builder = new StringBuilder();
            ```

            So why has `Console` worked without any `using System;`? Sharpen, like every new .NET project, includes a few common usings automatically. Lesson 1.2.6 shows exactly which. Anything outside that set, like `StringBuilder`, needs a using directive or its full name.

            If you forget, you'll get **CS0246: The type or namespace name could not be found (are you missing a using directive or an assembly reference?)**, or **CS0103** for some names. The fix is usually one line at the top.

            **Using directives go at the very top of the file**, before any statements, classes or namespaces.

            **Two handy variations:**

            - `using static System.Math;` lets you use a class's static members without the class name: `Max(3, 9)` instead of `Math.Max(3, 9)`.
            - `using Big = System.Numerics.BigInteger;` creates an **alias**, a short nickname for a long name. Aliases also settle clashes when two namespaces both have a type with the same name.

            **Your own namespaces.** As your programs grow, you'll put your own classes in namespaces too, usually named after your game: `Emberfall.Combat`, `Emberfall.Items`. There are two ways to write one:

            ```
            namespace Emberfall.Items
            {
                class Sword { }
            }
            ```

            or, applying to the whole file and saving a level of indentation:

            ```
            namespace Emberfall.Items;

            class Sword { }
            ```

            The second form is called **file-scoped**. It's the modern default, but a file with top-level statements can't use it: use the braces form there, or put your classes in their own file.
            """,
        UnderTheHood = """
            Namespaces barely exist at run time. In the compiled assembly, a type is simply recorded under its full name, such as `System.Text.StringBuilder`. The namespace is just the part of the name before the last dot.

            A **using directive is a compile-time hint only**. It tells the compiler where to look when it meets a short name, and that's it. It doesn't load, download or run anything, and an unused using costs nothing. That's different from Python's `import`, which really does load a module.

            So where does the code for `StringBuilder` actually come from? From an **assembly**, a compiled `.dll` file. Your project has **references** to assemblies, which tells the compiler which `.dll` files it can look inside. Namespaces and assemblies are separate ideas: one assembly can hold many namespaces, and one namespace can be spread over many assemblies. When CS0246 mentions "an assembly reference", it means the type might live in a `.dll` your project doesn't reference yet. Sharpen references the whole .NET base library, so in Sharpen it's almost always a missing using.

            When the compiler resolves a short name, it searches outwards: the current namespace, then the namespaces around it, then the usings. If two usings both supply a type with the same name, it reports that the name is ambiguous, and an alias or a full name sorts it out.

            The special prefix `global::` means "start from the very top", which is how generated code avoids clashes. You've seen it in Sharpen's own support code: `global using global::System;`.
            """,
        Examples =
        [
            new WorkedExample(
                "Full names and using directives",
                """
                using System.Text;

                System.Console.WriteLine("Full name");

                StringBuilder builder = new StringBuilder();
                builder.Append("Short name, ");
                builder.Append("thanks to using");
                Console.WriteLine(builder.ToString());
                """,
                """
                - Line 1 tells the compiler to look in `System.Text` for short names.
                - Line 3 uses `Console`'s full name. It works, but it's long.
                - Lines 5 to 8 use `StringBuilder`, a tool for assembling text piece by piece. Because of the using directive, the short name is enough.

                Delete line 1 and run it: you'll see CS0246 for `StringBuilder`, and the error card suggests the missing using.
                """),
            new WorkedExample(
                "Your own namespace",
                """
                using Shop;

                Console.WriteLine(Pricing.WithTax(50));
                Console.WriteLine(Shop.Pricing.WithTax(10));

                namespace Shop
                {
                    static class Pricing
                    {
                        public static int WithTax(int price)
                        {
                            return price + price / 5;
                        }
                    }
                }
                """,
                """
                The `Pricing` class lives in a namespace called `Shop`, written with braces because the file has top-level statements.

                - `using Shop;` at the top means `Pricing` alone is enough on line 3.
                - Line 4 shows the full name, `Shop.Pricing`, which works with or without the using.

                It prints `60` and `12`. In a real app, `Shop` would be its own file, and probably its own folder.
                """),
            new WorkedExample(
                "using static and aliases",
                """
                using static System.Math;
                using Big = System.Numerics.BigInteger;

                Console.WriteLine(Max(4, 9));
                Console.WriteLine(Big.Pow(2, 100));
                """,
                """
                - `using static System.Math;` brings `Math`'s members into view, so `Max(4, 9)` works without `Math.` in front. It prints `9`.
                - `using Big = ...` gives `System.Numerics.BigInteger` a nickname. `BigInteger` handles whole numbers of any size, and 2 to the power of 100 is far too big for an `int`.

                The second line prints `1267650600228229401496703205376`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Breakfast.Menu.Special());
                Console.WriteLine(Dinner.Menu.Special());

                namespace Breakfast
                {
                    static class Menu
                    {
                        public static string Special() { return "Pancakes"; }
                    }
                }

                namespace Dinner
                {
                    static class Menu
                    {
                        public static string Special() { return "Steak"; }
                    }
                }
                """,
                "What does this print?",
                ["Pancakes, then Steak", "Error: two classes called Menu", "Steak, then Pancakes", "Pancakes twice"],
                0,
                "Their full names, Breakfast.Menu and Dinner.Menu, are different, so there's no clash. Telling same-named types apart is one of the main jobs of namespaces."),
            new PredictQuestion(
                """
                StringBuilder text = new StringBuilder("Hi");
                Console.WriteLine(text.ToString());
                """,
                "There's no using directive. What happens?",
                ["Error CS0246: StringBuilder could not be found", "It prints Hi", "It prints StringBuilder", "Sharpen adds the using for you and prints Hi"],
                0,
                "StringBuilder lives in System.Text, which isn't one of the automatic usings."),
            new PredictQuestion(
                """
                using static System.Console;

                WriteLine("No Console needed");
                """,
                "What does this print?",
                ["No Console needed", "Error CS0103: WriteLine doesn't exist", "Nothing", "Console.WriteLine"],
                0,
                "using static brings Console's static members into view, so WriteLine works on its own."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Add the missing using",
                Prompt = "The compiler can't find `StringBuilder`. Add the using directive for its namespace, `System.Text`, so the program prints `Hello, namespaces!`.",
                StarterCode = """
                    StringBuilder builder = new StringBuilder();
                    builder.Append("Hello");
                    builder.Append(", namespaces!");
                    Console.WriteLine(builder.ToString());
                    """,
                ExpectedOutput = "Hello, namespaces!",
                MustContain = ["using System.Text;"],
                Hint = "Add using System.Text; as the very first line.",
                Solution = """
                    using System.Text;

                    StringBuilder builder = new StringBuilder();
                    builder.Append("Hello");
                    builder.Append(", namespaces!");
                    Console.WriteLine(builder.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The long way round",
                Prompt = "Without any using directive, print 2 to the power of 64 using the full name `System.Numerics.BigInteger` and its `Pow` method.",
                ExpectedOutput = "18446744073709551616",
                MustContain = ["System.Numerics.BigInteger.Pow("],
                MustNotContain = ["using", "18446744073709551616"],
                Hint = "Console.WriteLine(System.Numerics.BigInteger.Pow(2, 64));",
                Solution = "Console.WriteLine(System.Numerics.BigInteger.Pow(2, 64));",
            },
            new Exercise
            {
                Id = "1.2.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Shorten the names",
                Prompt = "Every line spells out `System.Console`. `System` is one of the namespaces Sharpen imports automatically, so shorten each line to `Console.WriteLine`.",
                StarterCode = """
                    System.Console.WriteLine("One");
                    System.Console.WriteLine("Two");
                    System.Console.WriteLine("Three");
                    """,
                ExpectedOutput = "One\nTwo\nThree",
                MustNotContain = ["System."],
                Hint = "Delete System. from the start of each line.",
                Solution = """
                    Console.WriteLine("One");
                    Console.WriteLine("Two");
                    Console.WriteLine("Three");
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Call into a namespace",
                Prompt = "Print the result of the `Hello` method using its full name: `Greetings.Words.Hello()`. Put your statement above the namespace.",
                StarterCode = """
                    // Your statement goes here.

                    namespace Greetings
                    {
                        static class Words
                        {
                            public static string Hello()
                            {
                                return "Hello from a namespace!";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Hello from a namespace!",
                MustContain = ["Greetings.Words.Hello()"],
                Hint = "Console.WriteLine(Greetings.Words.Hello());",
                Solution = """
                    Console.WriteLine(Greetings.Words.Hello());

                    namespace Greetings
                    {
                        static class Words
                        {
                            public static string Hello()
                            {
                                return "Hello from a namespace!";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Using your own namespace",
                Prompt = "Add `using Store.Inventory;` at the top, then print `Stock.Count()` using the short name only.",
                StarterCode = """
                    // Add the using directive, then your statement.

                    namespace Store.Inventory
                    {
                        static class Stock
                        {
                            public static int Count()
                            {
                                return 12;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "12",
                MustContain = ["using Store.Inventory;", "Stock.Count()"],
                MustNotContain = ["Inventory.Stock"],
                Hint = "Line 1: using Store.Inventory; Then on the next line: Console.WriteLine(Stock.Count());",
                Solution = """
                    using Store.Inventory;

                    Console.WriteLine(Stock.Count());

                    namespace Store.Inventory
                    {
                        static class Stock
                        {
                            public static int Count()
                            {
                                return 12;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "using static",
                Prompt = "Add `using static System.Math;`, then print `Max(17, 42)` and `Min(17, 42)` on separate lines, without writing `Math.` anywhere.",
                ExpectedOutput = "42\n17",
                MustContain = ["using static System.Math;", "Max(", "Min("],
                MustNotContain = ["Math."],
                Hint = "With using static, Max and Min work on their own: Console.WriteLine(Max(17, 42));",
                Solution = """
                    using static System.Math;

                    Console.WriteLine(Max(17, 42));
                    Console.WriteLine(Min(17, 42));
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Same name, two namespaces",
                Prompt = "Both namespaces have a class called `Menu`. Print the breakfast special, then the dinner special, using their full names.",
                StarterCode = """
                    // Print both specials here.

                    namespace Breakfast
                    {
                        static class Menu
                        {
                            public static string Special() { return "Pancakes"; }
                        }
                    }

                    namespace Dinner
                    {
                        static class Menu
                        {
                            public static string Special() { return "Steak"; }
                        }
                    }
                    """,
                ExpectedOutput = "Pancakes\nSteak",
                MustContain = ["Breakfast.Menu.Special()", "Dinner.Menu.Special()"],
                Hint = "The full name is Namespace.Class.Method(): Breakfast.Menu.Special().",
                Solution = """
                    Console.WriteLine(Breakfast.Menu.Special());
                    Console.WriteLine(Dinner.Menu.Special());

                    namespace Breakfast
                    {
                        static class Menu
                        {
                            public static string Special() { return "Pancakes"; }
                        }
                    }

                    namespace Dinner
                    {
                        static class Menu
                        {
                            public static string Special() { return "Steak"; }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Aliases settle a clash",
                Prompt = """
                    Two namespaces each have a `Report` class. Add these two alias directives at the top:

                    ```
                    using SalesReport = Sales.Report;
                    using SupportReport = Support.Report;
                    ```

                    Then print `SalesReport.Title()` and `SupportReport.Title()`.
                    """,
                StarterCode = """
                    // Add the aliases, then print both titles.

                    namespace Sales
                    {
                        static class Report
                        {
                            public static string Title() { return "Monthly sales"; }
                        }
                    }

                    namespace Support
                    {
                        static class Report
                        {
                            public static string Title() { return "Open tickets"; }
                        }
                    }
                    """,
                ExpectedOutput = "Monthly sales\nOpen tickets",
                MustContain = ["using SalesReport = Sales.Report;", "using SupportReport = Support.Report;", "SalesReport.Title()", "SupportReport.Title()"],
                Hint = "Aliases are using directives, so they go at the top. After that, SalesReport means Sales.Report.",
                Solution = """
                    using SalesReport = Sales.Report;
                    using SupportReport = Support.Report;

                    Console.WriteLine(SalesReport.Title());
                    Console.WriteLine(SupportReport.Title());

                    namespace Sales
                    {
                        static class Report
                        {
                            public static string Title() { return "Monthly sales"; }
                        }
                    }

                    namespace Support
                    {
                        static class Report
                        {
                            public static string Title() { return "Open tickets"; }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.5.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Your game's first file",
                Prompt = "Write a complete program from scratch: a **file-scoped** namespace `Emberfall`, a `Program` class, and a `static void Main()` that prints `Emberfall is starting...`. No top-level statements this time.",
                ExpectedOutput = "Emberfall is starting...",
                MustContain = ["namespace Emberfall;", "class Program", "static void Main"],
                Hint = "Start with namespace Emberfall; on the first line. The class and Main come after it, with no braces around the namespace.",
                Solution = """
                    namespace Emberfall;

                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("Emberfall is starting...");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.5.d1",
                Prompt = "Should print `True`, because the text contains digits. The compiler says the name `Regex` does not exist. `Regex` lives in the `System.Text.RegularExpressions` namespace.",
                BrokenCode = "Console.WriteLine(Regex.IsMatch(\"QUEST-2026\", \"[0-9]+\"));",
                ExpectedOutput = "True",
                Hint = "Add a using directive for System.Text.RegularExpressions at the top.",
                Solution = """
                    using System.Text.RegularExpressions;

                    Console.WriteLine(Regex.IsMatch("QUEST-2026", "[0-9]+"));
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.5.d2",
                Prompt = "Should print `Building...` and then `Done`. The using directive is in the wrong place.",
                BrokenCode = """
                    Console.WriteLine("Building...");
                    using System.Text;
                    StringBuilder result = new StringBuilder("Done");
                    Console.WriteLine(result.ToString());
                    """,
                ExpectedOutput = "Building...\nDone",
                Hint = "Using directives must come before every statement in the file.",
                Solution = """
                    using System.Text;

                    Console.WriteLine("Building...");
                    StringBuilder result = new StringBuilder("Done");
                    Console.WriteLine(result.ToString());
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a namespace?",
                null,
                ["A named group of related types, like a folder", "A file that contains a program", "A special kind of variable", "The name of your app on the phone"],
                0,
                "Namespaces organise types and keep same-named types apart."),
            new QuizQuestion(
                "What does `using System.Text;` do?",
                null,
                ["Lets you use types in System.Text by their short names", "Downloads the System.Text library", "Runs the code in System.Text", "Creates a namespace called System.Text"],
                0,
                "A using directive is a compile-time hint. It doesn't load or run anything."),
            new QuizQuestion(
                "You see CS0246: the type or namespace name could not be found. What's the most likely fix in Sharpen?",
                null,
                ["Add the right using directive", "Add a semicolon", "Restart the app", "Rename the type"],
                0,
                "Sharpen references the whole .NET library, so a missing using is the usual cause."),
            new QuizQuestion(
                "What does `using static System.Math;` let you write?",
                null,
                ["Max(3, 4) instead of Math.Max(3, 4)", "Math(3, 4)", "static Max(3, 4)", "System.Max(3, 4)"],
                0,
                "using static brings a class's static members into view."),
            new QuizQuestion(
                "Where do using directives go?",
                null,
                ["At the very top of the file", "Anywhere, as long as it's before the line that needs it", "At the bottom of the file", "Inside Main"],
                0,
                "Using directives come before every statement, class and namespace in the file."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.5.c1", "What is a namespace?", "A named group of types, like System.Text. A type's full name includes it: System.Text.StringBuilder."),
            new RecapCard("1.2.5.c2", "What does a using directive do?", "Lets you write a type's short name. It's compile-time only: it doesn't load anything."),
            new RecapCard("1.2.5.c3", "Block vs file-scoped namespace", "namespace Shop { ... } wraps code in braces. namespace Shop; covers the whole file with less indentation, but can't share a file with top-level statements."),
            new RecapCard("1.2.5.c4", "using static and aliases", "using static System.Math; lets you call Max directly. using Big = System.Numerics.BigInteger; gives a type a nickname."),
        ],
    };

    private static LessonContent GlobalAndImplicitUsings() => new()
    {
        LessonId = "1.2.6",
        Concept = """
            In lesson 1.2.5, `using System.Text;` let a file use `StringBuilder` by its short name. But a using directive only covers **the file it's in**. A real game has hundreds of files, and many of them need the same namespaces. Repeating the same usings at the top of every file is tedious, and it buries the real code under clutter.

            A **global using directive** fixes that. Put `global` in front, and the directive covers **every file in the project**:

            ```
            global using System.Text;
            ```

            Write it once, in one file, and every file can use `StringBuilder`. It's like a sign at the town gate instead of a sign on every door.

            **Implicit usings** go one step further. New .NET projects switch on a setting called `ImplicitUsings`, and the build writes a hidden file of global usings for you. For a console app, it holds these seven:

            ```
            global using global::System;
            global using global::System.Collections.Generic;
            global using global::System.IO;
            global using global::System.Linq;
            global using global::System.Net.Http;
            global using global::System.Threading;
            global using global::System.Threading.Tasks;
            ```

            That solves the mystery from lesson 1.2.5: `Console` works without `using System;` because of the first line. Sharpen adds exactly the same seven, so your programs behave like a new console app on a computer. Other kinds of project add a few extras of their own.

            So with no using directive at all, you can use `Console`, `Math` and `Random` (from `System`), `List` (from `System.Collections.Generic`, unit 3.1), `File` and `Path` (from `System.IO`), and LINQ methods like `Sum` (from `System.Linq`, unit 3.8). Anything outside the seven, like `StringBuilder` or `BigInteger`, still needs a using or its full name.

            **The rules:**

            - Global usings go at the very top of a file, **before any ordinary usings**. Otherwise you get **CS8915: A global using directive must precede all non-global using directives**.
            - They can't go inside a namespace block: that's **CS8914**.
            - The variations from lesson 1.2.5 work too: `global using static System.Math;` and `global using Big = System.Numerics.BigInteger;`.
            - Which file holds them doesn't matter to the compiler. By convention, a project keeps them all in one file, often called `GlobalUsings.cs`, so everyone knows where to look. A project file can also add or remove them with `<Using Include="System.Text" />` and `<Using Remove="System.Net.Http" />`.

            **Use them with care.** A global using hides where names come from. Make a namespace global only when most of your files use it. If one or two files need it, give those files an ordinary using.

            A using that repeats an implicit one, like `using System;`, is allowed but does nothing, so delete it.

            **When names clash.** The more namespaces you import, the more chance that two of them contain a type with the same name. Then the short name is **ambiguous**, and you get **CS0104**. The classic case: `System.Threading`, an implicit using, has a `Timer` class, and so does `System.Timers`. The fix is an alias, `using Timer = System.Timers.Timer;`, or the full name.
            """,
        UnderTheHood = """
            Before the compiler works out what any name means, it gathers every `global using` from every file in the compilation and treats them as if they'd been written at the top of each file. After that, they work exactly like ordinary usings: compile-time hints only. Nothing is loaded at run time, and an unused global using costs nothing in the finished app.

            Implicit usings aren't a compiler feature at all. They come from the .NET SDK's build tools. When a project file says `<ImplicitUsings>enable</ImplicitUsings>`, the build writes a file named after the project, such as `Emberfall.GlobalUsings.g.cs`, into the project's `obj` folder, then hands it to the compiler along with your own files. The `.g.cs` ending marks **generated code**: never edit it, because the next build overwrites it. It starts with the comment `// <auto-generated/>`, followed by the seven lines from the Concept.

            Why `global::System` and not just `System`? The `global::` prefix means "start from the very top of the namespace tree". If a project ever declared its own namespace containing something called `System` (please don't), a plain `System` inside it could find the wrong one. Generated code uses `global::` so it can't be fooled.

            Sharpen has no project file, so it does the same job directly: every program you run is compiled together with a small support file that begins with those seven global usings.

            When a short name could mean two types, the compiler never guesses. Ordinary usings and global usings count as the same level, so `using System.Timers;` in your file doesn't beat the implicit `System.Threading`: both supply a `Timer`, and you get CS0104. An alias does win, because aliases are checked before namespaces. That's why `using Timer = System.Timers.Timer;` settles the clash.
            """,
        Examples =
        [
            new WorkedExample(
                "One global using",
                """
                global using System.Text;

                StringBuilder questLog = new StringBuilder();
                questLog.Append("Quest accepted: ");
                questLog.Append("Clear the rat cellar.");
                Console.WriteLine(questLog.ToString());
                """,
                """
                - Line 1 imports `System.Text` for the whole project. In a one-file program like this, the effect is the same as an ordinary using.
                - Lines 3 to 6 build a line of text with `StringBuilder`, then print `Quest accepted: Clear the rat cellar.`

                In a project with many files, this one line would let every file use `StringBuilder`. Try deleting the word `global`: it still works, because there's only one file. Then delete the whole line and read the CS0246 error.
                """),
            new WorkedExample(
                "The implicit usings at work",
                """
                Console.WriteLine(Path.GetExtension("emberfall-save.json"));
                Console.WriteLine(Path.GetFileNameWithoutExtension("emberfall-save.json"));
                Console.WriteLine(Enumerable.Range(1, 5).Sum());
                """,
                """
                There isn't a single using directive here, yet everything compiles.

                - `Path` lives in `System.IO`, one of the implicit usings. `GetExtension` returns `.json`, and `GetFileNameWithoutExtension` returns `emberfall-save`.
                - `Enumerable` and `Sum` come from `System.Linq`, another implicit using. `Enumerable.Range(1, 5)` makes the numbers 1 to 5, and `Sum` adds them up: `15`.

                You'll meet LINQ properly in unit 3.8. For now, notice how much the seven implicit usings give you for free.
                """),
            new WorkedExample(
                "Global usings for your own code",
                """
                global using static System.Math;
                global using Emberfall.Combat;

                Console.WriteLine(Damage.Hit(12, 5));
                Console.WriteLine(Damage.Hit(3, 8));

                namespace Emberfall.Combat
                {
                    static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            return Max(attack - armour, 1);
                        }
                    }
                }
                """,
                """
                - `global using Emberfall.Combat;` makes the game's own namespace available everywhere, so line 4 can say `Damage` instead of `Emberfall.Combat.Damage`.
                - `global using static System.Math;` lets `Max` work on its own, even inside the namespace block further down.
                - `Hit` takes armour away from attack, but never deals less than 1 damage. 12 - 5 is `7`. 3 - 8 is -5, so `Max` picks `1`.

                In a real project, `Damage` would live in its own file, and both global usings would still reach it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Timers;

                Timer autosave = new Timer(60000);
                Console.WriteLine("Autosave ready");
                """,
                "Remember that System.Threading is an implicit using. What happens?",
                ["Error CS0104: Timer is ambiguous", "It prints Autosave ready", "Error CS0246: Timer could not be found", "It prints Autosave ready, then waits 60 seconds"],
                0,
                "System.Timers (your using) and System.Threading (an implicit using) both contain a class called Timer. The compiler won't guess which one you mean."),
            new PredictQuestion(
                """
                using System.Text;
                global using System.Numerics;

                Console.WriteLine(BigInteger.Pow(10, 3));
                """,
                "What happens?",
                ["Error CS8915: the global using must come before the ordinary one", "It prints 1000", "It prints 1000, with a warning", "Error CS0246: BigInteger could not be found"],
                0,
                "Global usings must come before every non-global using in the file. Swap the two lines and it prints 1000."),
            new PredictQuestion(
                """
                using System;
                using System.Linq;

                Console.WriteLine(Enumerable.Range(1, 4).Sum());
                """,
                "Both usings repeat implicit ones. What happens?",
                ["It prints 10. The extra usings are allowed but change nothing", "Error: System is imported twice", "It prints 10 twice", "Error CS0246: Enumerable could not be found"],
                0,
                "Repeating an implicit using is harmless but pointless. 1 + 2 + 3 + 4 is 10."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it global",
                Prompt = "Turn the using directive into a global using directive. The program should still print `Potion of healing (x3)`.",
                StarterCode = """
                    using System.Text;

                    StringBuilder label = new StringBuilder("Potion of healing");
                    label.Append(" (x3)");
                    Console.WriteLine(label.ToString());
                    """,
                ExpectedOutput = "Potion of healing (x3)",
                MustContain = ["global using System.Text;"],
                Hint = "Put the word global in front of using.",
                Solution = """
                    global using System.Text;

                    StringBuilder label = new StringBuilder("Potion of healing");
                    label.Append(" (x3)");
                    Console.WriteLine(label.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Trust the implicit usings",
                Prompt = "Every using directive here repeats one that Sharpen already imports. Delete all three. The program should still print `dragon` and `15`.",
                StarterCode = """
                    using System;
                    using System.IO;
                    using System.Linq;

                    Console.WriteLine(Path.GetFileNameWithoutExtension("dragon.png"));
                    Console.WriteLine(Enumerable.Range(1, 5).Sum());
                    """,
                ExpectedOutput = "dragon\n15",
                MustNotContain = ["using"],
                Hint = "System, System.IO and System.Linq are all implicit usings, so the program needs no using lines at all.",
                Solution = """
                    Console.WriteLine(Path.GetFileNameWithoutExtension("dragon.png"));
                    Console.WriteLine(Enumerable.Range(1, 5).Sum());
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Global using static",
                Prompt = "Add `global using static System.Math;` at the top. Then print the larger of `strength` and `agility` with `Max`, and the smaller with `Min`, without writing `Math.` anywhere.",
                StarterCode = """
                    int strength = 14;
                    int agility = 9;
                    // Print the larger, then the smaller.
                    """,
                ExpectedOutput = "14\n9",
                MustContain = ["global using static System.Math;", "Max(", "Min("],
                MustNotContain = ["Math.", "WriteLine(14", "WriteLine(9"],
                Hint = "After the global using static, Max(strength, agility) works on its own. Put it inside Console.WriteLine.",
                Solution = """
                    global using static System.Math;

                    int strength = 14;
                    int agility = 9;
                    Console.WriteLine(Max(strength, agility));
                    Console.WriteLine(Min(strength, agility));
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Global goes first",
                Prompt = "The compiler says **CS8915: A global using directive must precede all non-global using directives**. Fix the order so the program prints `Gold after 70 doublings: 1180591620717411303424`.",
                StarterCode = """
                    using System.Text;
                    global using System.Numerics;

                    StringBuilder message = new StringBuilder("Gold after 70 doublings: ");
                    message.Append(BigInteger.Pow(2, 70));
                    Console.WriteLine(message.ToString());
                    """,
                ExpectedOutput = "Gold after 70 doublings: 1180591620717411303424",
                MustContain = ["global using System.Numerics;", "using System.Text;"],
                Hint = "Swap the first two lines.",
                Solution = """
                    global using System.Numerics;
                    using System.Text;

                    StringBuilder message = new StringBuilder("Gold after 70 doublings: ");
                    message.Append(BigInteger.Pow(2, 70));
                    Console.WriteLine(message.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Your own namespace, everywhere",
                Prompt = "Add a global using for the `Emberfall.Items` namespace, then print `Loot.Rarest()` using the short name.",
                StarterCode = """
                    // Add the global using, then print Loot.Rarest().

                    namespace Emberfall.Items
                    {
                        static class Loot
                        {
                            public static string Rarest()
                            {
                                return "Ember Crown";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ember Crown",
                MustContain = ["global using Emberfall.Items;", "Loot.Rarest()"],
                MustNotContain = ["Items.Loot"],
                Hint = "global using Emberfall.Items; goes on line 1. Then Console.WriteLine(Loot.Rarest()); goes above the namespace.",
                Solution = """
                    global using Emberfall.Items;

                    Console.WriteLine(Loot.Rarest());

                    namespace Emberfall.Items
                    {
                        static class Loot
                        {
                            public static string Rarest()
                            {
                                return "Ember Crown";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A global alias",
                Prompt = "Add `global using Big = System.Numerics.BigInteger;`, then use the alias to print 3 to the power of 50 with `Big.Pow(3, 50)`.",
                StarterCode = "// Add the alias, then print Big.Pow(3, 50).\n",
                ExpectedOutput = "717897987691852588770249",
                MustContain = ["global using Big = System.Numerics.BigInteger;", "Big.Pow(3, 50)"],
                MustNotContain = ["717897987691852588770249"],
                Hint = "The alias line goes first. After it, Big means System.Numerics.BigInteger, so Console.WriteLine(Big.Pow(3, 50)); works.",
                Solution = """
                    global using Big = System.Numerics.BigInteger;

                    Console.WriteLine(Big.Pow(3, 50));
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Out of the namespace",
                Prompt = "The compiler says **CS8914: A global using directive cannot be used in a namespace declaration**. Move it to the top of the file so the program prints `96`. (Prices are capped at 999 gold.)",
                StarterCode = """
                    Console.WriteLine(Shop.Prices.WithTax(80));

                    namespace Shop
                    {
                        global using static System.Math;

                        static class Prices
                        {
                            public static int WithTax(int price)
                            {
                                return Min(price + price / 5, 999);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "96",
                MustContain = ["global using static System.Math;"],
                Hint = "Cut the global using line out of the namespace block and paste it as the very first line of the file.",
                Solution = """
                    global using static System.Math;

                    Console.WriteLine(Shop.Prices.WithTax(80));

                    namespace Shop
                    {
                        static class Prices
                        {
                            public static int WithTax(int price)
                            {
                                return Min(price + price / 5, 999);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Set up the usings",
                Prompt = """
                    This program uses `StringBuilder` from `System.Text`, `Max` from `System.Math`, and the `Timer` from `System.Timers`. Add three global usings at the top, without changing the rest of the code:

                    - an ordinary one for `System.Text`
                    - a static one for `System.Math`
                    - an alias that makes `Timer` mean `System.Timers.Timer`

                    It should print `Emberfall: Chapter 1` and `Autosave every 60000 ms`.
                    """,
                StarterCode = """
                    // Add three global usings here.

                    int chapter = 0;

                    StringBuilder title = new StringBuilder("Emberfall: Chapter ");
                    title.Append(Max(chapter, 1));
                    Console.WriteLine(title.ToString());

                    Timer autosave = new Timer(60000);
                    Console.WriteLine("Autosave every " + autosave.Interval + " ms");
                    """,
                ExpectedOutput = "Emberfall: Chapter 1\nAutosave every 60000 ms",
                MustContain = ["global using System.Text;", "global using static System.Math;", "global using Timer =", "Timer autosave = new Timer(60000);"],
                Hint = "A plain global using System.Timers; would clash with the implicit System.Threading, which has its own Timer. Aliases are checked first, so global using Timer = System.Timers.Timer; avoids the clash.",
                Solution = """
                    global using System.Text;
                    global using static System.Math;
                    global using Timer = System.Timers.Timer;

                    int chapter = 0;

                    StringBuilder title = new StringBuilder("Emberfall: Chapter ");
                    title.Append(Max(chapter, 1));
                    Console.WriteLine(title.ToString());

                    Timer autosave = new Timer(60000);
                    Console.WriteLine("Autosave every " + autosave.Interval + " ms");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.6.d1",
                Prompt = "Should print `Reminder every 5000 ms`. The compiler reports **CS0104**: `Timer` is ambiguous, because both `System.Timers` and `System.Threading` have one, and `System.Threading` is an implicit using.",
                BrokenCode = """
                    using System.Timers;

                    Timer reminder = new Timer(5000);
                    Console.WriteLine("Reminder every " + reminder.Interval + " ms");
                    """,
                ExpectedOutput = "Reminder every 5000 ms",
                Hint = "Replace the using with an alias that says exactly which Timer you mean: using Timer = System.Timers.Timer;",
                Solution = """
                    using Timer = System.Timers.Timer;

                    Timer reminder = new Timer(5000);
                    Console.WriteLine("Reminder every " + reminder.Interval + " ms");
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.6.d2",
                Prompt = "Should print `Loading the world...` and then `Ashen Vale`. The global using is in the wrong place.",
                BrokenCode = """
                    Console.WriteLine("Loading the world...");
                    global using System.Text;

                    StringBuilder region = new StringBuilder("Ashen Vale");
                    Console.WriteLine(region.ToString());
                    """,
                ExpectedOutput = "Loading the world...\nAshen Vale",
                Hint = "Like every using directive, a global using must come before all the statements in the file.",
                Solution = """
                    global using System.Text;

                    Console.WriteLine("Loading the world...");

                    StringBuilder region = new StringBuilder("Ashen Vale");
                    Console.WriteLine(region.ToString());
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `global using System.Text;` do?",
                null,
                ["Imports System.Text into every file in the project", "Imports System.Text into this file only", "Downloads System.Text from the internet", "Makes everything in System.Text public"],
                0,
                "A global using covers the whole compilation, so you write it once instead of in every file."),
            new QuizQuestion(
                "Why does `Console` work in Sharpen without `using System;`?",
                null,
                ["System is one of the implicit global usings", "Console isn't in any namespace", "Sharpen guesses missing usings", "using System is only needed on a computer"],
                0,
                "Sharpen, like a new .NET console app, includes seven global usings automatically, and System is the first."),
            new QuizQuestion(
                "Which of these is NOT one of the seven implicit usings in a console app?",
                null,
                ["System.Text", "System.Linq", "System.IO", "System.Threading.Tasks"],
                0,
                "System.Text isn't implicit, which is why StringBuilder needs a using."),
            new QuizQuestion(
                "Where must a global using directive go?",
                null,
                ["At the top of a file, before any ordinary usings", "Inside a namespace block", "In a file called GlobalUsings.cs, and nowhere else", "Anywhere, as long as it's before the line that needs it"],
                0,
                "Global usings come first in their file (CS8915 otherwise) and never inside a namespace (CS8914). The file name is only a convention."),
            new QuizQuestion(
                "When does a namespace deserve a global using?",
                null,
                ["When most files in the project use it", "Always: it saves typing", "Never: global usings are bad practice", "Only when it's part of .NET itself"],
                0,
                "Global usings hide where names come from, so save them for namespaces used nearly everywhere."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.6.c1", "What is a global using?", "A using directive with global in front. It applies to every file in the project, so you write it once."),
            new RecapCard("1.2.6.c2", "What are implicit usings?", "Global usings the .NET build adds for you. For a console app: System, System.Collections.Generic, System.IO, System.Linq, System.Net.Http, System.Threading and System.Threading.Tasks."),
            new RecapCard("1.2.6.c3", "Global using rules", "Top of the file, before any ordinary usings (CS8915), and never inside a namespace (CS8914)."),
            new RecapCard("1.2.6.c4", "What does CS0104 mean?", "An ambiguous reference: two imported namespaces have a type with the same name. Use an alias or the full name."),
        ],
    };

    private static LessonContent NamingRulesAndConventions() => new()
    {
        LessonId = "1.2.7",
        Concept = """
            Every variable, class, method and namespace you create needs a name. In C#, a name is called an **identifier**. Naming has two layers: **rules**, which the compiler enforces, and **conventions**, which professionals follow so anyone can read anyone's code.

            Good names matter more than they seem. You'll read your code far more often than you write it. A name like `goldCoins` tells you what's going on at a glance; `gc` makes you stop and work it out, every single time. A good name is like a clear label on a potion bottle: you shouldn't have to taste it to find out what's inside.

            **The rules:**

            - A name starts with a letter or an underscore `_`.
            - After that, it can have letters, digits and underscores. So `player2` is fine, but `2ndPlayer` isn't.
            - No spaces, hyphens or other symbols. `max-health` would read as "max minus health".
            - It can't be a **keyword**, one of C#'s reserved words, like `int`, `class`, `if`, `new` or `string`.
            - **Case matters.** `gold`, `Gold` and `GOLD` are three different names. A wrong capital letter is the most common cause of **CS0103: The name does not exist in the current context**. In the same way, `Console.Writeline` gives **CS0117**, because `Console` has no member spelt exactly like that.

            If you really need a keyword as a name, put `@` in front: `@class`. That's called a **verbatim identifier**. It exists mainly so C# can work with code from other languages where those words aren't reserved. In your own code, choose a different name.

            Some words, like `var`, `value`, `async` and `record`, are **contextual keywords**: special only in certain places, and legal names everywhere else. Avoid them as names anyway, so readers don't have to wonder.

            **The conventions:**

            - **PascalCase**, every word capitalised, for namespaces, classes and other types, methods, and constants: `HeroStats`, `CalculateDamage`, `MaxLevel`.
            - **camelCase**, first word in lower case, for local variables and parameters: `maxHealth`, `goldCoins`.
            - **_camelCase**, with an underscore in front, for private fields, which you'll meet in unit 2.1: `_health`.
            - Interfaces start with a capital `I`: `IDamageable` (unit 2.8).

            **Names that read as English:**

            - Variables and classes are nouns: `hero`, `potionCount`, `Inventory`.
            - Methods are verbs: `Attack`, `OpenChest`, `CalculateDamage`.
            - Booleans read like yes-or-no questions: `isAlive`, `hasKey`, `canFly`.
            - Whole words beat abbreviations: `damage`, not `dmg`. Tiny loop counters like `i` are the one common exception (unit 1.8).
            - Acronyms of two letters stay capitals, like `IO` in `System.IO`. Longer ones capitalise only the first letter, like `Json` in `JsonSerializer`.
            - Don't put the type in the name, like `strName` or `iCount`. That old style is called **Hungarian notation**, and modern editors show you the type anyway.
            """,
        UnderTheHood = """
            The **lexer** (lesson 1.2.1) decides what counts as an identifier. When it meets a letter or `_`, it starts reading a name and keeps going through letters, digits and underscores. When it meets a digit, it starts reading a **number** instead. That's why `2ndPlayer` fails: the lexer reads the number `2`, then a separate name `ndPlayer`, and the parser can't make sense of the pair.

            Keywords are a fixed list built into the lexer. When a word matches one, it becomes a keyword token, not an identifier. The `@` tells the lexer "this is a name, whatever it looks like", and then the `@` is dropped: `@score` and `score` are the same identifier.

            Contextual keywords are handled by the parser instead. `var` only means "work out the type" where a type is expected, so a variable called `var` still compiles. Since C# 11, the compiler can also warn (**CS8981**) about a type whose name is all lower-case letters, like `class hero`, because new keywords are always lower case and might one day clash with it. PascalCase type names avoid the problem entirely.

            Which names survive compilation? The names of classes, methods, fields, properties and parameters are stored in the compiled assembly's **metadata**, because other code needs them to find things. Local variable names are not: in the compiled instructions, locals are just numbered slots. Their names go only into a separate debugging file (a `.pdb`) so a debugger can show them. A long, clear local name costs nothing at run time.

            Case-sensitivity is C#'s choice, not .NET's. Visual Basic, another .NET language, ignores case. That's one reason .NET's design guidelines say public names shouldn't differ only by case: code written in Visual Basic couldn't tell them apart.

            Teams write their naming rules into an `.editorconfig` file, and editors flag names that break them with **IDE1006: Naming rule violation**. Sharpen's own source code uses one to require `_camelCase` for private fields.
            """,
        Examples =
        [
            new WorkedExample(
                "Names that read like English",
                """
                int maxHealth = 120;
                int currentHealth = 85;
                bool isAlive = currentHealth > 0;

                Console.WriteLine("Health: " + currentHealth + "/" + maxHealth);
                Console.WriteLine("Alive: " + isAlive);
                """,
                """
                Read the code aloud and it almost makes sense as English.

                - `maxHealth` and `currentHealth` are camelCase nouns that say exactly which health they mean.
                - `isAlive` is a `bool`, a true-or-false value (lesson 1.3.6). Its name is a yes-or-no question, and `currentHealth > 0` answers it (comparisons come in lesson 1.4.6).

                It prints `Health: 85/120` and `Alive: True`. Now imagine the same program with variables called `a`, `b` and `c`.
                """),
            new WorkedExample(
                "Conventions in a class",
                """
                Console.WriteLine(DamageCalculator.CalculateCriticalHit(12));

                static class DamageCalculator
                {
                    public static int CalculateCriticalHit(int baseDamage)
                    {
                        int criticalDamage = baseDamage * 2;
                        return criticalDamage;
                    }
                }
                """,
                """
                Each kind of name follows its convention:

                - The class `DamageCalculator` is a noun in PascalCase.
                - The method `CalculateCriticalHit` is a verb phrase in PascalCase.
                - The parameter `baseDamage` and the local variable `criticalDamage` are camelCase.

                It prints `24`. You'll write classes and methods like these properly from unit 1.9.
                """),
            new WorkedExample(
                "Case and the @ prefix",
                """
                int level = 5;
                int Level = 50;
                string @class = "Ranger";

                Console.WriteLine(level);
                Console.WriteLine(Level);
                Console.WriteLine(@class);
                """,
                """
                This compiles, and it prints `5`, `50` and `Ranger`, but every line shows something to avoid.

                - `level` and `Level` are two different variables, because case matters. Legal, but anyone reading it will mix them up.
                - `@class` uses a keyword as a name. The `@` makes it legal, and you need it every time you use the name.

                Better names would be `level`, `levelCap` and `heroClass`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 10;
                Console.WriteLine(Gold);
                """,
                "What happens?",
                ["Error CS0103: the name Gold does not exist", "It prints 10", "It prints 0", "It prints Gold"],
                0,
                "C# is case-sensitive. gold exists, but Gold is a different name, and nothing called Gold was declared."),
            new PredictQuestion(
                """
                int @level = 7;
                Console.WriteLine(level);
                """,
                "What does this print?",
                ["7", "Error CS0103: level doesn't exist", "@level", "An error, because @ can't be used in names"],
                0,
                "The @ isn't part of the name, so @level and level are the same variable. Using @ on a word that isn't a keyword is legal, just pointless."),
            new PredictQuestion(
                """
                int hp = 30;
                int HP = 99;
                Console.WriteLine(hp);
                """,
                "What does this print?",
                ["30", "99", "An error, because hp is declared twice", "Error CS0103"],
                0,
                "hp and HP are two separate variables, so there's no clash. It's legal, but a recipe for confusion."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.7.e1",
                Tier = ExerciseTier.Core,
                Title = "camelCase locals",
                Prompt = "Local variables use camelCase. Rename `HeroName` to `heroName` and `GOLD_COINS` to `goldCoins`, everywhere they appear. It should still print `Aria has 75 gold`.",
                StarterCode = """
                    string HeroName = "Aria";
                    int GOLD_COINS = 75;
                    Console.WriteLine(HeroName + " has " + GOLD_COINS + " gold");
                    """,
                ExpectedOutput = "Aria has 75 gold",
                MustContain = ["heroName", "goldCoins"],
                MustNotContain = ["HeroName", "GOLD_COINS"],
                Hint = "Each name appears twice: once where it's declared and once where it's printed. Rename both.",
                Solution = """
                    string heroName = "Aria";
                    int goldCoins = 75;
                    Console.WriteLine(heroName + " has " + goldCoins + " gold");
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e2",
                Tier = ExerciseTier.Core,
                Title = "One wrong capital",
                Prompt = "The compiler says **CS0103: The name 'PotionCount' does not exist in the current context**. Fix it so the program prints `Potions: 3`.",
                StarterCode = """
                    int potionCount = 3;
                    Console.WriteLine("Potions: " + PotionCount);
                    """,
                ExpectedOutput = "Potions: 3",
                Hint = "Compare the declaration with the line that uses it, letter by letter.",
                Solution = """
                    int potionCount = 3;
                    Console.WriteLine("Potions: " + potionCount);
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Illegal names",
                Prompt = "Neither name is legal: one starts with a digit and one has a hyphen. Rename them to `firstPlace` and `maxHealth` so the program prints `Aria` and `150`.",
                StarterCode = """
                    string 1stPlace = "Aria";
                    int max-health = 150;
                    Console.WriteLine(1stPlace);
                    Console.WriteLine(max-health);
                    """,
                ExpectedOutput = "Aria\n150",
                MustContain = ["firstPlace", "maxHealth"],
                Hint = "Names can't start with a digit or contain a hyphen. Change both names on both lines where they appear.",
                Solution = """
                    string firstPlace = "Aria";
                    int maxHealth = 150;
                    Console.WriteLine(firstPlace);
                    Console.WriteLine(maxHealth);
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Not a keyword",
                Prompt = "`class` is a keyword, so it can't be a variable's name. Rename the variable to `heroClass` so the program prints `Class: Ranger`.",
                StarterCode = """
                    string class = "Ranger";
                    Console.WriteLine("Class: " + class);
                    """,
                ExpectedOutput = "Class: Ranger",
                MustContain = ["heroClass"],
                Hint = "Rename it on both lines. Leave the text \"Class: \" alone: words inside quotes can be anything.",
                Solution = """
                    string heroClass = "Ranger";
                    Console.WriteLine("Class: " + heroClass);
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The @ escape hatch",
                Prompt = "This time, keep the name `class` but make it legal with the `@` prefix. The program should print `Class: Mage`.",
                StarterCode = """
                    string class = "Mage";
                    Console.WriteLine("Class: " + class);
                    """,
                ExpectedOutput = "Class: Mage",
                MustContain = ["@class"],
                Hint = "Every place the name appears needs the @, not just the declaration.",
                Solution = """
                    string @class = "Mage";
                    Console.WriteLine("Class: " + @class);
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Yes-or-no names",
                Prompt = "Rename the three booleans so they read as yes-or-no questions: `b1` becomes `isAlive`, `b2` becomes `hasKey`, and `flag` becomes `canFly`. The output stays the same.",
                StarterCode = """
                    bool b1 = true;
                    bool b2 = false;
                    bool flag = true;
                    Console.WriteLine("Alive: " + b1);
                    Console.WriteLine("Key: " + b2);
                    Console.WriteLine("Flying: " + flag);
                    """,
                ExpectedOutput = "Alive: True\nKey: False\nFlying: True",
                MustContain = ["isAlive", "hasKey", "canFly"],
                MustNotContain = ["b1", "b2", "flag"],
                Hint = "Rename each variable where it's declared and where it's printed.",
                Solution = """
                    bool isAlive = true;
                    bool hasKey = false;
                    bool canFly = true;
                    Console.WriteLine("Alive: " + isAlive);
                    Console.WriteLine("Key: " + hasKey);
                    Console.WriteLine("Flying: " + canFly);
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "PascalCase for types and methods",
                Prompt = "Rename the class to `LootTable` and the method to `RollGold`, everywhere they appear. It should still print `42`.",
                StarterCode = """
                    Console.WriteLine(loot_table.roll_gold());

                    static class loot_table
                    {
                        public static int roll_gold()
                        {
                            return 42;
                        }
                    }
                    """,
                ExpectedOutput = "42",
                MustContain = ["LootTable.RollGold()", "class LootTable", "int RollGold()"],
                MustNotContain = ["loot_table", "roll_gold"],
                Hint = "Both names appear twice: in the call on line 1 and in the declarations below.",
                Solution = """
                    Console.WriteLine(LootTable.RollGold());

                    static class LootTable
                    {
                        public static int RollGold()
                        {
                            return 42;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Clean up every name",
                Prompt = "Every name here breaks a convention. Rename the class to `Combat`, the method to `CalculateDamage`, the parameters to `attack` and `defence`, and the local variable to `damage`. It should still print `21`.",
                StarterCode = """
                    Console.WriteLine(combat.CALCDMG(12, 3));

                    static class combat
                    {
                        public static int CALCDMG(int Atk, int def)
                        {
                            int Result = Atk * 2 - def;
                            return Result;
                        }
                    }
                    """,
                ExpectedOutput = "21",
                MustContain = ["class Combat", "CalculateDamage(int attack, int defence)", "int damage ="],
                MustNotContain = ["combat.", "CALCDMG", "Atk", "def)", "Result"],
                Hint = "Work through one name at a time, and rename every place it's used before moving to the next. The class and method are PascalCase; the parameters and local variable are camelCase.",
                Solution = """
                    Console.WriteLine(Combat.CalculateDamage(12, 3));

                    static class Combat
                    {
                        public static int CalculateDamage(int attack, int defence)
                        {
                            int damage = attack * 2 - defence;
                            return damage;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.7.d1",
                Prompt = "Should print `The quest begins`. The compiler says **CS0103: The name 'console' does not exist in the current context**.",
                BrokenCode = "console.WriteLine(\"The quest begins\");",
                ExpectedOutput = "The quest begins",
                Hint = "Class names are PascalCase, and C# cares about every capital letter.",
                Solution = "Console.WriteLine(\"The quest begins\");",
            },
            new DebugDrill
            {
                Id = "1.2.7.d2",
                Prompt = "Should print `Ready`. The compiler says **CS0117: 'Console' does not contain a definition for 'Writeline'**.",
                BrokenCode = "Console.Writeline(\"Ready\");",
                ExpectedOutput = "Ready",
                Hint = "Method names are PascalCase too: every word starts with a capital, including Line.",
                Solution = "Console.WriteLine(\"Ready\");",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which of these is a legal variable name?",
                null,
                ["playerTwo", "2ndPlayer", "player-two", "player two"],
                0,
                "Names start with a letter or _, and can't contain spaces or hyphens."),
            new QuizQuestion(
                "Which naming style do local variables use?",
                null,
                ["camelCase, like maxHealth", "PascalCase, like MaxHealth", "ALL_CAPS, like MAX_HEALTH", "snake_case, like max_health"],
                0,
                "Locals and parameters are camelCase. Types, methods and constants are PascalCase."),
            new QuizQuestion(
                "Which is the best name for a method?",
                null,
                ["OpenChest", "chest", "ChestOpener", "doStuff"],
                0,
                "Methods do things, so their names are verbs, in PascalCase. ChestOpener sounds like a class, and doStuff says nothing."),
            new QuizQuestion(
                "Are `gold` and `Gold` the same name?",
                null,
                ["No. C# is case-sensitive, so they're different names", "Yes. C# ignores case", "Only for variables", "Only inside classes"],
                0,
                "Every capital letter counts, which is why a wrong capital gives CS0103."),
            new QuizQuestion(
                "What does the @ in `@class` do?",
                null,
                ["Lets you use the keyword class as a name", "Makes the variable private", "Starts a comment", "Turns the name into text"],
                0,
                "It makes a verbatim identifier. The @ isn't part of the name itself."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.7.c1", "Identifier rules", "Start with a letter or _, then letters, digits or _. No spaces or symbols, no keywords, and case matters."),
            new RecapCard("1.2.7.c2", "PascalCase vs camelCase", "PascalCase (HeroStats) for types, methods, namespaces and constants. camelCase (maxHealth) for local variables and parameters."),
            new RecapCard("1.2.7.c3", "What makes a good name?", "It reads as English: nouns for variables and classes, verbs for methods, yes-or-no questions for booleans (isAlive), and whole words, not abbreviations."),
            new RecapCard("1.2.7.c4", "What is a verbatim identifier?", "A name with @ in front, like @class, which lets a keyword be used as a name. The @ isn't part of the name."),
        ],
    };

    private static LessonContent CodeStyleAndFormatting() => new()
    {
        LessonId = "1.2.8",
        Concept = """
            The compiler doesn't care how your code looks. Spaces, line breaks and indentation are just trivia to it (lesson 1.2.1). People care a lot. Code is read many more times than it's written: by teammates, by reviewers, and by you in three months' time, when you've forgotten how it works.

            **Code style** is a set of agreed choices about layout, so a whole codebase looks as if one careful person wrote it. Consistent code is quicker to read, and when everything follows the same pattern, mistakes stand out. It's like a well-kept spellbook: when every page has the same layout, you find what you need without thinking.

            This is the standard .NET style. Microsoft's own code, most C# teams and every lesson in Sharpen use it.

            **Indentation**

            - Four spaces per level, never tabs.
            - Everything inside `{ }` is indented one level more than the braces.

            **Braces**

            - Each brace goes on its own line, lined up with the statement it belongs to. This is called **Allman style**.
            - Java and JavaScript put the `{` at the end of the line instead. That's legal C#, but it isn't the C# convention.
            - Use braces even when a block holds a single statement. Leaving them out invites the bug from lesson 1.2.2, where the indentation lied about what the `if` controlled.

            **Spaces**

            - Around operators: `total = price * quantity`.
            - After commas: `Math.Max(attack, defence)`.
            - After keywords such as `if`, `for` and `while`: `if (ready)`.
            - Not between a method's name and its bracket, `Console.WriteLine(...)`, and not just inside brackets: `(a + b)`, not `( a + b )`.

            **Lines**

            - One statement per line, and one variable declaration per line.
            - Keep lines short enough to read without scrolling sideways, which matters even more on a phone. To break a long line, start the new line with the operator and indent it one level.
            - Use one blank line to separate groups of related statements, like paragraphs in a story.

            **Consistency beats taste.** When you join a project, follow its style, even where you'd have chosen differently. A file with two styles is harder to read than a file with either one.

            **Tools.** A project's style rules can live in an `.editorconfig` file, which editors read automatically. On a computer, the `dotnet format` command rewrites a whole project to match it. Sharpen's editor helps as you type: Enter after `{` indents the next line by four spaces, and typing `}` steps back out.

            **One warning to know.** Layout can hide a real bug. A stray `;` straight after `if (...)` ends the `if` on the spot, so the block below it always runs. The compiler warns **CS0642: Possible mistaken empty statement**. Never ignore it.
            """,
        UnderTheHood = """
            In lesson 1.2.1 you saw that the lexer stores spaces, line breaks and comments as **trivia** attached to the tokens. Formatting tools work on that same syntax tree. Roslyn's formatter, the one inside Visual Studio and `dotnet format`, walks the tree and rewrites only the trivia between tokens. It never adds, removes or reorders a token, which is why reformatting can't change what a program does. Two programs that differ only in layout compile to the same instructions.

            An `.editorconfig` file is plain text. A section in square brackets chooses which files the rules below it cover, and each line sets one option:

            ```
            [*.cs]
            indent_style = space
            indent_size = 4
            csharp_new_line_before_open_brace = all
            ```

            `indent_style` and `indent_size` are understood by most code editors, whatever the language. Options starting with `csharp_` or `dotnet_` are read by .NET's tools. Sharpen's own source code has an `.editorconfig` with those first two lines in it.

            Style problems are reported by **analyzers**, extra checks that run alongside the compiler. Their codes start with IDE instead of CS: **IDE0055** means "fix formatting" and **IDE0011** means "add braces". A team can set how seriously each rule is taken, from a quiet suggestion all the way to a build error, so a style can be enforced on every change.

            CS0642, by contrast, comes from the compiler itself. `if (gold >= 50);` is legal C#: the `if` controls an **empty statement**, the lone `;`. The block after it is just a block, so it runs every time. The compiler can't be sure you didn't mean it, so it warns instead of refusing.
            """,
        Examples =
        [
            new WorkedExample(
                "Messy but legal",
                """
                int   gold=120 ;int price= 45;
                if(gold>=price){Console.WriteLine( "You buy the sword." );gold=gold-price;}
                      Console.WriteLine("Gold left: "+gold);
                """,
                """
                This runs perfectly. It prints `You buy the sword.` and `Gold left: 75`. The compiler doesn't mind the random spaces, the two statements on line 1, or the odd indentation on line 3.

                But try to answer quickly: which statements does the `if` control? Is line 3 part of the `if`? You have to hunt for braces to find out. The next example is the same program in the standard style.
                """),
            new WorkedExample(
                "The same program, tidied",
                """
                int gold = 120;
                int price = 45;

                if (gold >= price)
                {
                    Console.WriteLine("You buy the sword.");
                    gold = gold - price;
                }

                Console.WriteLine("Gold left: " + gold);
                """,
                """
                Same output, same compiled instructions, but now the shape of the code shows its meaning.

                - One statement per line, with spaces around `=`, `-` and `>=`.
                - `if (` has a space; `WriteLine(` doesn't.
                - The braces sit on their own lines, and the two statements the `if` controls are indented inside them.
                - Blank lines split the program into three steps: set up, buy, report.

                Change `price` to `150` and run it: you can see at a glance that only the last line still runs.
                """),
            new WorkedExample(
                "Breaking a long line",
                """
                int baseDamage = 18;
                int weaponBonus = 7;
                int strengthBonus = 4;
                int criticalMultiplier = 2;

                int totalDamage = (baseDamage + weaponBonus + strengthBonus)
                    * criticalMultiplier;

                Console.WriteLine("Critical hit for " + totalDamage + " damage!");
                """,
                """
                The `totalDamage` calculation is too long for a phone screen on one line, so it's split before the `*`.

                - Starting the second line with the operator makes it obvious the statement continues.
                - Indenting it by four spaces shows it belongs to the line above.

                (18 + 7 + 4) × 2 is 58, so it prints `Critical hit for 58 damage!`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 10;
                if (gold >= 50);
                {
                    Console.WriteLine("You buy the sword.");
                }
                Console.WriteLine("Done");
                """,
                "What does this print?",
                ["You buy the sword. and then Done, with warning CS0642", "Only Done", "Error: a semicolon can't follow if", "Nothing"],
                0,
                "The ; ends the if, so it controls nothing. The block below is an ordinary block, and it always runs."),
            new PredictQuestion(
                """
                int a=1;int b=2;Console.WriteLine(a+b);
                """,
                "What happens when you run this?",
                ["It prints 3", "Error: missing spaces around =", "Error CS1002", "It prints a+b"],
                0,
                "It's badly formatted, but the compiler ignores layout. Every statement still ends with a semicolon."),
            new PredictQuestion(
                """
                int arrows = 3;
                if (arrows > 0) {
                    Console.WriteLine("Fire!");
                }
                """,
                "The brace is at the end of the if line. What happens?",
                ["It prints Fire!", "Error: { must be on its own line", "It prints nothing", "A warning, then nothing"],
                0,
                "Brace placement is style, not a rule. This is legal C#; it just isn't the standard C# layout."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.2.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Give it room",
                Prompt = "Add a space on each side of every `=`, `*` and `+`. The program should still print `18`.",
                StarterCode = """
                    int strength=7;
                    int weaponBonus=4;
                    int damage=strength*2+weaponBonus;
                    Console.WriteLine(damage);
                    """,
                ExpectedOutput = "18",
                MustContain = ["int strength = 7;", "int weaponBonus = 4;", "int damage = strength * 2 + weaponBonus;"],
                Hint = "The third line becomes: int damage = strength * 2 + weaponBonus;",
                Solution = """
                    int strength = 7;
                    int weaponBonus = 4;
                    int damage = strength * 2 + weaponBonus;
                    Console.WriteLine(damage);
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e2",
                Tier = ExerciseTier.Core,
                Title = "One statement per line",
                Prompt = "Put each of the three statements on its own line. It should still print `13`.",
                StarterCode = "int gold = 10; int gems = 3; Console.WriteLine(gold + gems);",
                ExpectedOutput = "13",
                MustNotContain = ["; int", ";int", "; Console", ";Console"],
                Hint = "Press Enter after each semicolon, and delete the space that ends up at the start of the next line.",
                Solution = """
                    int gold = 10;
                    int gems = 3;
                    Console.WriteLine(gold + gems);
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Braces on their own lines",
                Prompt = "Rewrite the `if` in Allman style: the `{` on its own line under the `i` of `if`, and the `}` lined up with it. It should still print `Drink a potion`.",
                StarterCode = """
                    int health = 30;
                    if (health < 50) {
                        Console.WriteLine("Drink a potion");
                    }
                    """,
                ExpectedOutput = "Drink a potion",
                MustContain = ["if (health < 50)"],
                MustNotContain = [") {", "){"],
                Hint = "Move the { down to a new line by itself, with no indentation. The Console line stays indented by four spaces.",
                Solution = """
                    int health = 30;
                    if (health < 50)
                    {
                        Console.WriteLine("Drink a potion");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Spaces after keywords and commas",
                Prompt = "Fix the spacing: a space after `if`, spaces around `>`, and a space after the comma. It should still print `12`.",
                StarterCode = """
                    int attack = 12;
                    int defence = 9;
                    if(attack>defence)
                    {
                        Console.WriteLine(Math.Max(attack,defence));
                    }
                    """,
                ExpectedOutput = "12",
                MustContain = ["if (attack > defence)", "Math.Max(attack, defence)"],
                Hint = "Keywords like if get a space before their bracket; method names like Max don't.",
                Solution = """
                    int attack = 12;
                    int defence = 9;
                    if (attack > defence)
                    {
                        Console.WriteLine(Math.Max(attack, defence));
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Fix the indentation",
                Prompt = "Indent the code inside each block by four spaces per level: `Room 1` is one level in, `Treasure!` is two. Use spaces, not tabs. The output stays the same.",
                StarterCode = """
                    Console.WriteLine("Entering the dungeon");
                    {
                    Console.WriteLine("Room 1");
                    {
                    Console.WriteLine("Treasure!");
                    }
                    }
                    """,
                ExpectedOutput = "Entering the dungeon\nRoom 1\nTreasure!",
                MustContain = ["    Console.WriteLine(\"Room 1\");", "        Console.WriteLine(\"Treasure!\");"],
                MustNotContain = ["        Console.WriteLine(\"Room 1\")", "            Console.WriteLine(\"Treasure!\")", "\t"],
                Hint = "The inner { and } move in by four spaces too, so they line up with the Room 1 line.",
                Solution = """
                    Console.WriteLine("Entering the dungeon");
                    {
                        Console.WriteLine("Room 1");
                        {
                            Console.WriteLine("Treasure!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One declaration per line",
                Prompt = "Split the declaration into three, one variable per line, each with its own `int`. It should still print `29`.",
                StarterCode = """
                    int attack = 14, defence = 6, speed = 9;
                    Console.WriteLine(attack + defence + speed);
                    """,
                ExpectedOutput = "29",
                MustContain = ["int attack = 14;", "int defence = 6;", "int speed = 9;"],
                Hint = "Each line starts with int and ends with a semicolon.",
                Solution = """
                    int attack = 14;
                    int defence = 6;
                    int speed = 9;
                    Console.WriteLine(attack + defence + speed);
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Break the long line",
                Prompt = "The `totalDamage` line is too long for a phone screen. Break it in two: end the first line after the closing `)`, and start the second with `* criticalMultiplier;` indented by four spaces. It should still print `58`.",
                StarterCode = """
                    int baseDamage = 18;
                    int weaponBonus = 7;
                    int strengthBonus = 4;
                    int criticalMultiplier = 2;
                    int totalDamage = (baseDamage + weaponBonus + strengthBonus) * criticalMultiplier;
                    Console.WriteLine(totalDamage);
                    """,
                ExpectedOutput = "58",
                MustContain = ["    * criticalMultiplier;"],
                MustNotContain = [") * criticalMultiplier"],
                Hint = "A statement can span lines, because only the semicolon ends it. Put the line break just before the *.",
                Solution = """
                    int baseDamage = 18;
                    int weaponBonus = 7;
                    int strengthBonus = 4;
                    int criticalMultiplier = 2;
                    int totalDamage = (baseDamage + weaponBonus + strengthBonus)
                        * criticalMultiplier;
                    Console.WriteLine(totalDamage);
                    """,
            },
            new Exercise
            {
                Id = "1.2.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Tidy the shop",
                Prompt = "This works, but it's a mess. Rewrite it in the standard style: one statement per line, spaces around operators, a space after `if`, braces on their own lines, and the block indented by four spaces. It should still print `Sword bought` and `Gold left: 50`.",
                StarterCode = """
                    int gold=200;int swordPrice=150;
                    if(gold>=swordPrice){
                    Console.WriteLine("Sword bought");
                    gold=gold-swordPrice;}
                    Console.WriteLine("Gold left: "+gold);
                    """,
                ExpectedOutput = "Sword bought\nGold left: 50",
                MustContain =
                [
                    "int gold = 200;",
                    "int swordPrice = 150;",
                    "if (gold >= swordPrice)",
                    "    Console.WriteLine(\"Sword bought\");",
                    "    gold = gold - swordPrice;",
                    "Console.WriteLine(\"Gold left: \" + gold);",
                ],
                MustNotContain = [") {", "){", ";}", ";int", "; int", "\t"],
                Hint = "Work line by line: split the first line in two, add the spaces, move each brace onto its own line, then indent the two statements inside the block.",
                Solution = """
                    int gold = 200;
                    int swordPrice = 150;

                    if (gold >= swordPrice)
                    {
                        Console.WriteLine("Sword bought");
                        gold = gold - swordPrice;
                    }

                    Console.WriteLine("Gold left: " + gold);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.2.8.d1",
                Prompt = "The hero only has 10 gold, so this should print just `Gold: 10`. It buys the sword anyway, and Sharpen shows warning **CS0642: Possible mistaken empty statement**.",
                BrokenCode = """
                    int gold = 10;
                    if (gold >= 50);
                    {
                        Console.WriteLine("You buy the sword.");
                    }
                    Console.WriteLine("Gold: " + gold);
                    """,
                ExpectedOutput = "Gold: 10",
                Hint = "Look at the very end of the if line. A ; there ends the if before the block.",
                Solution = """
                    int gold = 10;
                    if (gold >= 50)
                    {
                        Console.WriteLine("You buy the sword.");
                    }
                    Console.WriteLine("Gold: " + gold);
                    """,
            },
            new DebugDrill
            {
                Id = "1.2.8.d2",
                Prompt = "The hero should take one hit of 15 damage and finish on `Health: 25`. Everything is crammed onto one line, which hides the bug. Put each statement on its own line and you'll spot it.",
                BrokenCode = "int health = 40; int damage = 15; health = health - damage; health = health - damage; Console.WriteLine(\"Health: \" + health);",
                ExpectedOutput = "Health: 25",
                Hint = "Once the statements are on separate lines, two of them look exactly the same.",
                Solution = """
                    int health = 40;
                    int damage = 15;
                    health = health - damage;
                    Console.WriteLine("Health: " + health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How much does the standard C# style indent each level?",
                null,
                ["Four spaces", "Two spaces", "One tab", "Eight spaces"],
                0,
                "Four spaces per level, and spaces rather than tabs, so the code looks the same everywhere."),
            new QuizQuestion(
                "Where does an opening brace go in the standard C# style?",
                null,
                ["On its own line, lined up with the statement it belongs to", "At the end of the line before it", "Anywhere, as long as there's a closing brace", "Indented four spaces past the statement"],
                0,
                "That's Allman style. Putting { at the end of the line is legal, but it's the Java and JavaScript convention."),
            new QuizQuestion(
                "Does reformatting code change what it does?",
                null,
                ["No. Layout is trivia, so the compiled program is the same", "Yes, indentation decides which block a line is in", "Only if you change the blank lines", "Yes, spaces make code run slower"],
                0,
                "Only tokens matter to the compiler. Formatters change the whitespace between them and nothing else."),
            new QuizQuestion(
                "Which line follows the standard style?",
                null,
                ["if (gold >= price)", "if(gold>=price)", "if (gold>=price)", "if ( gold >= price )"],
                0,
                "A space after the keyword, spaces around the operator, and none just inside the brackets."),
            new QuizQuestion(
                "You join a project whose style differs from yours. What should you do?",
                null,
                ["Follow the project's style", "Use your own style in the files you write", "Reformat the whole project to your style", "Mix both, so everyone is happy"],
                0,
                "Consistency beats taste. One style, even one you wouldn't choose, is easier to read than two."),
        ],
        RecapCards =
        [
            new RecapCard("1.2.8.c1", "The standard C# layout", "Four spaces per level, braces on their own lines (Allman style), one statement and one declaration per line."),
            new RecapCard("1.2.8.c2", "Where do spaces go?", "Around operators, after commas, and after keywords like if. Not between a method name and its (, and not just inside brackets."),
            new RecapCard("1.2.8.c3", "What does CS0642 warn about?", "A ; straight after if (...). It ends the if, so the block below always runs."),
            new RecapCard("1.2.8.c4", "What is an .editorconfig file?", "A plain-text file of a project's style rules. Editors and dotnet format use it to keep code consistent."),
        ],
    };
}
