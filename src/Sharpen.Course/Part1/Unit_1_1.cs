namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.1, First steps: printing text, reading errors and writing comments, one small idea at a time, for someone who
/// has never written code. This unit is the model for every lesson: learning order, every new word explained where it's
/// bolded, and most practice written from an empty file.
/// </summary>
internal static class Unit_1_1
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        YourFirstProgram(),
        PrintingMoreThanOneLine(),
        WriteAndWriteLine(),
        WhenSomethingGoesWrong(),
        Comments(),
        ProjectTitleScreen(),
    ];

    private static LessonContent YourFirstProgram() => new()
    {
        LessonId = "1.1.1",
        Concept = """
            A **program** is a list of instructions for a computer. The computer follows them exactly, one after another. It never guesses what you meant, so the instructions have to say precisely what to do.

            The instructions are called **code**. You'll write yours in **C#** (said "C sharp"), a language used for apps, tools and lots of games, including the kind of role-playing game this course builds up to.

            **Here is a whole program:**

            ```
            Console.WriteLine("Welcome to Emberfall!");
            ```

            It shows this on the screen:

            ```text
            Welcome to Emberfall!
            ```

            **Trying it in Sharpen:** you type code in the **editor**, the box where code goes. Tap the Run button to **run** the program, which means telling the computer to carry out its instructions. What the program shows is its **output**, and it appears in the **console**: the text window Sharpen shows for your program, labelled Output.

            **The line, piece by piece.** It looks like a lot of symbols, but each one has a job:

            - `Console` is C#'s name for the console, the text window.
            - The dot `.` means "the one that belongs to". So `Console.WriteLine` is the WriteLine that belongs to the console.
            - `WriteLine` is a **method**: a named command that does a job when you use it. This one writes a line of text in the console.
            - The brackets `( )` hold what you hand the method: here, the text to write.
            - `"Welcome to Emberfall!"` is a **string**, which is a piece of text. The double quotes mark where it starts and ends. They aren't printed.
            - The `;` at the end finishes the instruction, the way a full stop finishes a sentence. The next lesson says more about it.

            **The string is printed exactly.** Every space, capital letter and punctuation mark inside the quotes comes out as it is. Change the string, and the output changes with it:

            ```
            Console.WriteLine("Ayla the ranger has arrived.");
            ```

            ```text
            Ayla the ranger has arrived.
            ```

            **Copy every character.** Because the computer follows instructions exactly, `Console` needs its capital C, both brackets, both quotes and the `;`. If something is missing, Sharpen won't run the program and shows a message instead. Lesson 1.1.4 explains how to read those messages, so don't worry about them yet: compare your line with the example, character by character.

            That's all a program needs to be: one instruction is enough. Everything you'll build, up to a whole game, is made of instructions like this one.
            """,
        UnderTheHood = """
            When you tap Run, Sharpen doesn't start following your line straight away. First it reads all of your code and checks that it follows C#'s rules: a capital C on `Console`, the brackets in pairs, the string's quotes closed, the `;` at the end. Only when everything checks out does it turn your code into instructions the computer can carry out, and run them.

            That's why one missing quote stops the whole program before any of it runs: the check comes first.

            You didn't write `WriteLine` yourself. C# comes with thousands of ready-made methods, written by the people who made it, and `Console.WriteLine` is the first you'll use. Part of learning C# is learning which ones exist; the other part, which starts in unit 1.7, is writing your own.
            """,
        Examples =
        [
            new WorkedExample(
                "Your first line",
                """
                Console.WriteLine("Welcome to Emberfall!");
                """,
                """
                Run it, and `Welcome to Emberfall!` appears in the console.

                Read the line from left to right: `Console` names the console, the dot says "the one belonging to it", `WriteLine` is the method that writes a line, the brackets hold the text to write, the quotes mark the start and end of the string, and the `;` finishes the instruction.

                **Try this:** change the text between the quotes to your own name, and run it again.
                """),
            new WorkedExample(
                "Text is printed exactly",
                """
                Console.WriteLine("Ayla the ranger has arrived.   Watch out!");
                """,
                """
                This prints `Ayla the ranger has arrived.   Watch out!`, with all three spaces in the middle.

                The computer doesn't tidy anything up. Everything between the quotes comes out as it is: capitals, full stops, extra spaces, the lot. The quotes themselves don't appear, because they only mark where the string starts and ends.

                **Try this:** take out two of the three spaces, run it, and look at how the output changes.
                """),
            new WorkedExample(
                "Pictures from symbols",
                """
                Console.WriteLine("o==[]::::::::::::::>");
                """,
                """
                A string can hold symbols as well as words. This one prints a sword: a round pommel, a handle, a cross-guard and a long blade.

                Games made of text, like the ones in this course, draw things this way: with characters on the screen.

                **Try this:** make the blade longer by adding more colons, or design a shield of your own.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Hello, hero!");
                """,
                "What does this program print?",
                ["Hello, hero!", "\"Hello, hero!\"", "Console.WriteLine(\"Hello, hero!\");", "Nothing, because there's no Run instruction"],
                0,
                "WriteLine prints the string between the quotes. The quotes only mark where the string starts and ends, so they aren't printed."),
            new PredictQuestion(
                """
                Console.WriteLine("The dragon sleeps.");
                """,
                "Which part of this line is the string?",
                ["\"The dragon sleeps.\"", "Console", "WriteLine", "The ; at the end"],
                0,
                "A string is a piece of text, and in code it sits between double quotes. Console names the console, WriteLine is the method, and the ; finishes the instruction."),
            new PredictQuestion(
                """
                Console.WriteLine("Gold: 50 coins");
                """,
                "Where does the output appear?",
                ["In the console, the text window labelled Output", "In the editor, under the code", "In a pop-up message", "Nowhere: WriteLine only stores the text"],
                0,
                "Console.WriteLine writes to the console. The editor is where you type code; the console is where a program's output appears."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.1.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Change the greeting",
                Prompt = "This program prints `Hello!`. Change it so it prints `Hello, Sharpen!` instead.",
                StarterCode = """
                    Console.WriteLine("Hello!");
                    """,
                ExpectedOutput = "Hello, Sharpen!",
                Hint = "Only the text between the quotes needs to change. Add the comma, the space and the word.",
                Solution = """
                    Console.WriteLine("Hello, Sharpen!");
                    """,
            },
            new Exercise
            {
                Id = "1.1.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Your first line, from scratch",
                Prompt = """
                    Write a program that prints this:

                    ```text
                    Welcome to Emberfall!
                    ```
                    """,
                ExpectedOutput = "Welcome to Emberfall!",
                MustContain = ["Console.WriteLine("],
                Hint = "It's one line: Console, a dot, WriteLine, brackets, the string in double quotes, and a ; at the end.",
                Solution = """
                    Console.WriteLine("Welcome to Emberfall!");
                    """,
            },
            new Exercise
            {
                Id = "1.1.1.e3",
                Tier = ExerciseTier.Core,
                Title = "A hero arrives",
                Prompt = """
                    Write a program that prints this:

                    ```text
                    Ayla the ranger has arrived.
                    ```
                    """,
                ExpectedOutput = "Ayla the ranger has arrived.",
                MustContain = ["Console.WriteLine("],
                Hint = "Copy the shape of the first example, and put this text between the quotes. Keep the full stop.",
                Solution = """
                    Console.WriteLine("Ayla the ranger has arrived.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Fix the punctuation",
                Prompt = "This program prints `Hello world`. Change it so it prints `Hello, world!` with a comma and an exclamation mark.",
                StarterCode = """
                    Console.WriteLine("Hello world");
                    """,
                ExpectedOutput = "Hello, world!",
                Hint = "The comma goes straight after Hello, and the ! goes before the closing quote.",
                Solution = """
                    Console.WriteLine("Hello, world!");
                    """,
            },
            new Exercise
            {
                Id = "1.1.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back at the examples, write a program that prints this:

                    ```text
                    The adventure begins.
                    ```

                    If you get stuck, try the hint before looking.
                    """,
                ExpectedOutput = "The adventure begins.",
                MustContain = ["Console.WriteLine("],
                Hint = "Say the parts to yourself: Console, dot, WriteLine, open bracket, quote, the text, quote, close bracket, semicolon.",
                Solution = """
                    Console.WriteLine("The adventure begins.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Forge a sword",
                Prompt = """
                    Write a program that prints this sword, exactly:

                    ```text
                    o==[]::::::::::::::>
                    ```

                    That's an o, two equals signs, two square brackets, 14 colons and a >.
                    """,
                ExpectedOutput = "o==[]::::::::::::::>",
                MustContain = ["Console.WriteLine("],
                Hint = "Symbols go inside the quotes just like letters. Count the colons carefully: 14.",
                Solution = """
                    Console.WriteLine("o==[]::::::::::::::>");
                    """,
            },
            new Exercise
            {
                Id = "1.1.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Welcome back",
                Prompt = "This program prints `Welcome, traveller.`. Change it so it prints `Welcome back, traveller!` instead.",
                StarterCode = """
                    Console.WriteLine("Welcome, traveller.");
                    """,
                ExpectedOutput = "Welcome back, traveller!",
                Hint = "Two changes: add back after Welcome, and swap the full stop for an exclamation mark.",
                Solution = """
                    Console.WriteLine("Welcome back, traveller!");
                    """,
            },
            new Exercise
            {
                Id = "1.1.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A health bar",
                Prompt = """
                    Games made of text show health as a bar of symbols. Write a program that prints this one, exactly:

                    ```text
                    Health [##########----------] 50%
                    ```

                    Between the square brackets there are 10 # signs and then 10 dashes.
                    """,
                ExpectedOutput = "Health [##########----------] 50%",
                MustContain = ["Console.WriteLine("],
                Hint = "It's still one WriteLine with one string. Type it slowly and count: 10 # signs, then 10 dashes.",
                Solution = """
                    Console.WriteLine("Health [##########----------] 50%");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.1.1.d1",
                Prompt = "This program should print `Welcome to Emberfall!`, but the output has a typo. Find it and fix it.",
                BrokenCode = """
                    Console.WriteLine("Welcom to Emberfall!");
                    """,
                ExpectedOutput = "Welcome to Emberfall!",
                Hint = "The computer prints the string exactly as it's written. Compare it with the line it should print, letter by letter.",
                Solution = """
                    Console.WriteLine("Welcome to Emberfall!");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a computer do with a program?",
                null,
                ["Follows its instructions exactly, one after another", "Works out what you meant and does that", "Picks the instructions it thinks matter most", "Runs the last instruction first"],
                0,
                "A program is a list of instructions, and the computer carries them out exactly, in order. It never guesses."),
            new QuizQuestion(
                "In this line, what is WriteLine?",
                "Console.WriteLine(\"Hi\");",
                ["A method: a named command that writes a line in the console", "The string that gets printed", "The name of the program", "The console window itself"],
                0,
                "WriteLine is a method, a named command that does a job. Its job is to write a line of text in the console."),
            new QuizQuestion(
                "Why is the text in double quotes?",
                "Console.WriteLine(\"Ready\");",
                ["The quotes mark where the string starts and ends, and aren't printed", "So that the quotes are printed too", "To make the text louder", "Because every word in C# needs quotes"],
                0,
                "Double quotes mark a string: a piece of text. They show where the text starts and ends, and they don't appear in the output."),
            new QuizQuestion(
                "Where do you type code in Sharpen?",
                null,
                ["In the editor", "In the console", "In the output", "In the Run button"],
                0,
                "The editor is where code goes. When the program runs, its output appears in the console."),
            new QuizQuestion(
                "Which line prints Ready, exactly as written?",
                null,
                ["Console.WriteLine(\"Ready\");", "console.writeline(\"Ready\");", "Console.WriteLine(Ready);", "Console.WriteLine(\"Ready\""],
                0,
                "Capitals matter, the text needs its quotes, and the brackets come in pairs. The other lines each break one of those rules."),
        ],
        RecapCards =
        [
            new RecapCard("1.1.1.c1", "What is a program?", "A list of instructions that a computer follows exactly, one after another."),
            new RecapCard("1.1.1.c2", "What does Console.WriteLine(\"Hi\"); do?", "It prints Hi in the console, on a line of its own."),
            new RecapCard("1.1.1.c3", "What is a string?", "A piece of text. In code it goes inside double quotes, which aren't printed."),
            new RecapCard("1.1.1.c4", "What is a method?", "A named command that does a job when you use it, like WriteLine, which writes a line."),
        ],
    };

    private static LessonContent PrintingMoreThanOneLine() => new()
    {
        LessonId = "1.1.2",
        Concept = """
            One line of output is a start, but a game needs more: a title, a description of the room, the hero's name. To print more lines, write more instructions, one under another.

            Each complete instruction is called a **statement**. A program with three statements:

            ```
            Console.WriteLine("Emberfall");
            Console.WriteLine("A town at the edge of the wild.");
            Console.WriteLine("The gates are open.");
            ```

            ```text
            Emberfall
            A town at the edge of the wild.
            The gates are open.
            ```

            **Statements run in order.** They run from the top of the program to the bottom. Each WriteLine prints its line and moves down, so the lines appear in the same order as the statements. Swap two statements, and their lines swap too. Think of a recipe: the steps happen in the order they're written.

            **The semicolon ends a statement.** The **semicolon** is the `;` character. It tells the computer "this instruction is finished", the way a full stop ends a sentence. Every one of the statements above needs its own.

            **One statement per line.** The computer only looks at the semicolons to tell statements apart, not at the line breaks. But people read code line by line, so the habit everyone follows is one statement on each line. It also makes mistakes much easier to spot.

            **Empty brackets print an empty line.** `Console.WriteLine();` with nothing between the brackets prints a blank line. It's handy for leaving space between parts of a screen:

            ```
            Console.WriteLine("EMBERFALL");
            Console.WriteLine();
            Console.WriteLine("Press any key to begin.");
            ```

            ```text
            EMBERFALL

            Press any key to begin.
            ```

            Nothing happens when you press a key yet. That comes later, in Part 5, once you can make a program wait for one.
            """,
        UnderTheHood = """
            The console fills up a line at a time, like a typewriter. Each WriteLine types its text and then moves down to the start of the next line, ready for whatever comes next. That's how three statements make three lines.

            When the computer reads your code, it ignores line breaks between statements: it finds the end of each one by its semicolon. Two statements squashed onto one line would still work. Nobody writes code that way, though, because code is read far more often than it's written, and the person reading it is usually you, a week later.

            A blank line in your code, with no statement on it, does nothing at all. To get a blank line in the output, you need the statement that prints one: `Console.WriteLine();`.
            """,
        Examples =
        [
            new WorkedExample(
                "Three statements, three lines",
                """
                Console.WriteLine("Emberfall");
                Console.WriteLine("A town at the edge of the wild.");
                Console.WriteLine("The gates are open.");
                """,
                """
                The program has three statements, each ending with a semicolon. They run from top to bottom, so the town's name comes first, then its description, then the gates.

                Each WriteLine moves down a line after printing, which is why each string ends up on a line of its own.

                **Try this:** swap the first two statements. Run it and see the order of the output swap too.
                """),
            new WorkedExample(
                "Space on the screen",
                """
                Console.WriteLine("EMBERFALL");
                Console.WriteLine();
                Console.WriteLine("1. New game");
                Console.WriteLine("2. Continue");
                """,
                """
                The second statement has nothing between its brackets, so it prints an empty line. That gap separates the title from the menu below it.

                The menu items are just strings that start with a number and a full stop. They don't do anything yet; they're text, printed exactly as written.

                **Try this:** add a third option, `3. Quit`, at the bottom.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("The wolf howls.");
                Console.WriteLine("You draw your sword.");
                """,
                "What does this print?",
                ["The wolf howls. on the first line, then You draw your sword. on the second", "You draw your sword. first, then The wolf howls.", "Both sentences on one line", "Only The wolf howls."],
                0,
                "Statements run from top to bottom, and each WriteLine prints its own line."),
            new PredictQuestion(
                """
                Console.WriteLine("A");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("B");
                """,
                "How many blank lines appear between A and B?",
                ["Two", "One", "None", "Three"],
                0,
                "Each Console.WriteLine(); with empty brackets prints one blank line, and there are two of them."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.1.2.e1",
                Tier = ExerciseTier.Core,
                Title = "One more line",
                Prompt = """
                    This program prints the hero's name. Add a second statement so it prints:

                    ```text
                    Ayla
                    Ranger of the north
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Ayla");
                    """,
                ExpectedOutput = "Ayla\nRanger of the north",
                Hint = "Write a second Console.WriteLine statement underneath, with its own semicolon.",
                Solution = """
                    Console.WriteLine("Ayla");
                    Console.WriteLine("Ranger of the north");
                    """,
            },
            new Exercise
            {
                Id = "1.1.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The party",
                Prompt = """
                    Write a program that prints the names of a party of three, one on each line:

                    ```text
                    Ayla
                    Bram
                    Cole
                    ```
                    """,
                ExpectedOutput = "Ayla\nBram\nCole",
                Hint = "One Console.WriteLine statement for each name.",
                Solution = """
                    Console.WriteLine("Ayla");
                    Console.WriteLine("Bram");
                    Console.WriteLine("Cole");
                    """,
            },
            new Exercise
            {
                Id = "1.1.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Put the story in order",
                Prompt = """
                    The lines of this story are in the wrong order. Move the statements so it prints:

                    ```text
                    You enter the cave.
                    Something moves in the dark.
                    A goblin leaps out!
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("A goblin leaps out!");
                    Console.WriteLine("You enter the cave.");
                    Console.WriteLine("Something moves in the dark.");
                    """,
                ExpectedOutput = "You enter the cave.\nSomething moves in the dark.\nA goblin leaps out!",
                Hint = "Statements run from top to bottom, so the line that should come first must be the first statement.",
                Solution = """
                    Console.WriteLine("You enter the cave.");
                    Console.WriteLine("Something moves in the dark.");
                    Console.WriteLine("A goblin leaps out!");
                    """,
            },
            new Exercise
            {
                Id = "1.1.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A gap in the middle",
                Prompt = """
                    Write a program that prints a title, a blank line, and then a line underneath:

                    ```text
                    THE SLEEPING FOX

                    An inn with a warm fire.
                    ```
                    """,
                ExpectedOutput = "THE SLEEPING FOX\n\nAn inn with a warm fire.",
                Hint = "Console.WriteLine(); with nothing in the brackets prints the blank line.",
                Solution = """
                    Console.WriteLine("THE SLEEPING FOX");
                    Console.WriteLine();
                    Console.WriteLine("An inn with a warm fire.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a notice",
                Prompt = """
                    Without looking back, write a program that prints this notice:

                    ```text
                    WANTED
                    The Grey Wolf
                    Reward: 50 gold
                    ```
                    """,
                ExpectedOutput = "WANTED\nThe Grey Wolf\nReward: 50 gold",
                Hint = "Three lines of output means three WriteLine statements, top to bottom.",
                Solution = """
                    Console.WriteLine("WANTED");
                    Console.WriteLine("The Grey Wolf");
                    Console.WriteLine("Reward: 50 gold");
                    """,
            },
            new Exercise
            {
                Id = "1.1.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A start menu",
                Prompt = """
                    Write a program that prints this start menu, with a blank line after the title:

                    ```text
                    EMBERFALL

                    1. New game
                    2. Continue
                    3. Quit
                    ```
                    """,
                ExpectedOutput = "EMBERFALL\n\n1. New game\n2. Continue\n3. Quit",
                Hint = "Five lines of output, including the blank one, so five statements.",
                Solution = """
                    Console.WriteLine("EMBERFALL");
                    Console.WriteLine();
                    Console.WriteLine("1. New game");
                    Console.WriteLine("2. Continue");
                    Console.WriteLine("3. Quit");
                    """,
            },
            new Exercise
            {
                Id = "1.1.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Finish the scroll",
                Prompt = """
                    This program starts a scroll. Add the statements that finish it, so it prints:

                    ```text
                    +----------------+
                    | Quest: Wolves  |
                    | Reward: 20 gold|
                    +----------------+
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("+----------------+");
                    Console.WriteLine("| Quest: Wolves  |");
                    """,
                ExpectedOutput = "+----------------+\n| Quest: Wolves  |\n| Reward: 20 gold|\n+----------------+",
                Hint = "Two more statements: the reward line, then the bottom edge, which is the same as the top.",
                Solution = """
                    Console.WriteLine("+----------------+");
                    Console.WriteLine("| Quest: Wolves  |");
                    Console.WriteLine("| Reward: 20 gold|");
                    Console.WriteLine("+----------------+");
                    """,
            },
            new Exercise
            {
                Id = "1.1.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Draw a door",
                Prompt = """
                    Write a program that draws this door, exactly:

                    ```text
                     ______
                    |  ||  |
                    |  ||  |
                    | o||  |
                    |__||__|
                    ```

                    The top line starts with one space, then six underscores.
                    """,
                ExpectedOutput = " ______\n|  ||  |\n|  ||  |\n| o||  |\n|__||__|",
                Hint = "One statement per line of the picture. Spaces count, so copy them inside the quotes too.",
                Solution = """
                    Console.WriteLine(" ______");
                    Console.WriteLine("|  ||  |");
                    Console.WriteLine("|  ||  |");
                    Console.WriteLine("| o||  |");
                    Console.WriteLine("|__||__|");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.1.2.d1",
                Prompt = """
                    This program should print a countdown, but the numbers come out in the wrong order. Fix it so it prints:

                    ```text
                    Three
                    Two
                    One
                    Go!
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("Three");
                    Console.WriteLine("One");
                    Console.WriteLine("Two");
                    Console.WriteLine("Go!");
                    """,
                ExpectedOutput = "Three\nTwo\nOne\nGo!",
                Hint = "Statements run from top to bottom. Which two lines are the wrong way round?",
                Solution = """
                    Console.WriteLine("Three");
                    Console.WriteLine("Two");
                    Console.WriteLine("One");
                    Console.WriteLine("Go!");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a statement?",
                null,
                ["One complete instruction in a program", "A line of output", "A piece of text in double quotes", "A blank line in your code"],
                0,
                "A statement is one complete instruction, such as one Console.WriteLine(...);."),
            new QuizQuestion(
                "In what order do statements run?",
                null,
                ["From the top of the program to the bottom", "From the bottom to the top", "Shortest first", "All at the same time"],
                0,
                "Statements run in the order they're written, top to bottom, like the steps of a recipe."),
            new QuizQuestion(
                "What tells the computer that a statement has finished?",
                null,
                ["The semicolon, ;", "The end of the line", "The closing bracket", "A blank line"],
                0,
                "The semicolon ends a statement. The computer ignores line breaks between statements; one statement per line is a habit for people."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine();",
                ["A blank line", "Nothing at all", "The word WriteLine", "Two quotes, \"\""],
                0,
                "With nothing between the brackets, WriteLine has no text to write, so it just moves down a line: a blank line."),
        ],
        RecapCards =
        [
            new RecapCard("1.1.2.c1", "What is a statement?", "One complete instruction in a program, such as Console.WriteLine(\"Hi\");."),
            new RecapCard("1.1.2.c2", "In what order do statements run?", "From top to bottom, in the order they're written."),
            new RecapCard("1.1.2.c3", "What does the semicolon do?", "It ends a statement, the way a full stop ends a sentence."),
            new RecapCard("1.1.2.c4", "How do you print a blank line?", "Console.WriteLine(); with nothing between the brackets."),
        ],
    };

    private static LessonContent WriteAndWriteLine() => new()
    {
        LessonId = "1.1.3",
        Concept = """
            So far every string has had a line to itself. Sometimes you want to build one line out of pieces instead, such as a label and then a value, or a bar drawn in two colours of symbol. For that there's a second method: `Write`.

            **WriteLine ends the line.** It writes its text and then a **line break**: the jump down to the start of the next line. That's why each WriteLine starts a fresh line.

            **Write doesn't.** It writes its text and stays where it is, on the same line. Whatever is printed next carries on straight after it.

            ```
            Console.Write("Hero: ");
            Console.WriteLine("Ayla");
            ```

            ```text
            Hero: Ayla
            ```

            The Write prints `Hero: ` and stays on the line, so the WriteLine's `Ayla` lands right after it. Then the WriteLine adds its line break, ready for the next line.

            **Spaces go inside the quotes.** The computer doesn't add a space between pieces. `Hero: ` has a space at the end, inside its quotes; without it you'd get `Hero:Ayla`.

            **Finish a line with WriteLine.** After a Write, the next output stays on the same line, even if it comes from a statement much further down. When a line is done, end it: either the last piece uses WriteLine, or a `Console.WriteLine();` on its own adds the line break.

            **Which to use?** Use WriteLine for a whole line, which is most of the time. Use Write when a line is made of more than one piece.
            """,
        UnderTheHood = """
            Picture the console keeping a cursor: an invisible marker for where the next character goes. Write puts its text at the cursor and leaves the cursor at the end of it. WriteLine does the same, then moves the cursor down to the start of the next line.

            That's the only difference between the two methods. `Console.WriteLine("Ayla");` prints exactly the same thing as `Console.Write("Ayla");` followed by `Console.WriteLine();`.

            When a program ends partway through a line, after a Write, nothing is lost: the text is still in the console. But the next thing printed, if anything, would carry on along that same line, which is rarely what you want.
            """,
        Examples =
        [
            new WorkedExample(
                "A label and a value",
                """
                Console.Write("Hero: ");
                Console.WriteLine("Ayla");
                Console.Write("Class: ");
                Console.WriteLine("Ranger");
                """,
                """
                Four statements, but only two lines of output: `Hero: Ayla` and `Class: Ranger`.

                Each Write prints a label and stays on the line. The WriteLine after it adds the value and then the line break, so the next label starts on a new line.

                **Try this:** change the second Write to WriteLine. The class's label and value end up on separate lines.
                """),
            new WorkedExample(
                "A bar in pieces",
                """
                Console.Write("Health [");
                Console.Write("############");
                Console.Write("--------");
                Console.WriteLine("]");
                """,
                """
                This prints `Health [############--------]` on one line: 12 # signs for the health left and 8 dashes for the health lost.

                The bar is built from four pieces. The first three use Write so they stay on one line, and the last uses WriteLine to finish the line. In unit 1.5 you'll learn to draw a bar like this from a number, so it changes as the hero takes damage.

                **Try this:** move two characters from the # piece to the dashes, as if the hero took a hit.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.Write("Sword");
                Console.Write("Shield");
                """,
                "What does this print?",
                ["SwordShield", "Sword Shield", "Sword and Shield on separate lines", "Shield, then Sword"],
                0,
                "Write stays on the same line and adds nothing between the pieces, not even a space."),
            new PredictQuestion(
                """
                Console.WriteLine("Gold:");
                Console.Write("50");
                """,
                "How many lines of output does this make?",
                ["Two: Gold: on the first, 50 on the second", "One: Gold:50", "One: Gold: 50", "Three"],
                0,
                "WriteLine adds a line break after Gold:, so the 50 from Write starts on the next line."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.1.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Join them up",
                Prompt = "This program prints `Level` and `1` on separate lines. Change one word so it prints `Level 1` on one line.",
                StarterCode = """
                    Console.WriteLine("Level ");
                    Console.WriteLine("1");
                    """,
                ExpectedOutput = "Level 1",
                MustContain = ["Console.Write("],
                Hint = "Which statement's line break needs to go? Write stays on the same line.",
                Solution = """
                    Console.Write("Level ");
                    Console.WriteLine("1");
                    """,
            },
            new Exercise
            {
                Id = "1.1.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Name tag",
                Prompt = """
                    Write a program that prints this line using two statements: a Write for `Hero: ` and a WriteLine for `Bram`.

                    ```text
                    Hero: Bram
                    ```
                    """,
                ExpectedOutput = "Hero: Bram",
                MustContain = ["Console.Write(", "Console.WriteLine("],
                Hint = "Put the space at the end of the first string, inside its quotes: \"Hero: \".",
                Solution = """
                    Console.Write("Hero: ");
                    Console.WriteLine("Bram");
                    """,
            },
            new Exercise
            {
                Id = "1.1.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Loading",
                Prompt = """
                    Write a program that prints this on one line, with a Write for `Loading... ` and a WriteLine for `done`:

                    ```text
                    Loading... done
                    ```
                    """,
                ExpectedOutput = "Loading... done",
                MustContain = ["Console.Write(", "Console.WriteLine("],
                Hint = "Don't forget the space after the three dots.",
                Solution = """
                    Console.Write("Loading... ");
                    Console.WriteLine("done");
                    """,
            },
            new Exercise
            {
                Id = "1.1.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Missing space",
                Prompt = "This program prints `Gold:250`. Fix it so it prints `Gold: 250`, with a space after the colon.",
                StarterCode = """
                    Console.Write("Gold:");
                    Console.WriteLine("250");
                    """,
                ExpectedOutput = "Gold: 250",
                MustContain = ["Console.Write("],
                Hint = "The computer adds no spaces between pieces. Put one inside the quotes.",
                Solution = """
                    Console.Write("Gold: ");
                    Console.WriteLine("250");
                    """,
            },
            new Exercise
            {
                Id = "1.1.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a character card",
                Prompt = """
                    Without looking back, write a program that prints this card. Use a Write for each label and a WriteLine for each value:

                    ```text
                    Name: Cole
                    Class: Mage
                    Level: 3
                    ```
                    """,
                ExpectedOutput = "Name: Cole\nClass: Mage\nLevel: 3",
                MustContain = ["Console.Write("],
                Hint = "Six statements: Write, WriteLine, Write, WriteLine, Write, WriteLine.",
                Solution = """
                    Console.Write("Name: ");
                    Console.WriteLine("Cole");
                    Console.Write("Class: ");
                    Console.WriteLine("Mage");
                    Console.Write("Level: ");
                    Console.WriteLine("3");
                    """,
            },
            new Exercise
            {
                Id = "1.1.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Draw the bar",
                Prompt = """
                    Write a program that draws this mana bar on one line, using four statements: `Mana [`, then 6 stars, then 14 dots, then `]`.

                    ```text
                    Mana [******..............]
                    ```
                    """,
                ExpectedOutput = "Mana [******..............]",
                MustContain = ["Console.Write("],
                Hint = "The first three pieces use Write so they stay on one line; the last one uses WriteLine to finish it.",
                Solution = """
                    Console.Write("Mana [");
                    Console.Write("******");
                    Console.Write("..............");
                    Console.WriteLine("]");
                    """,
            },
            new Exercise
            {
                Id = "1.1.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Finish the line",
                Prompt = """
                    This program should print two lines, but the second starts on the end of the first. Add one statement so it prints:

                    ```text
                    You found: a rusty key
                    The door is locked.
                    ```
                    """,
                StarterCode = """
                    Console.Write("You found: ");
                    Console.Write("a rusty key");
                    Console.WriteLine("The door is locked.");
                    """,
                ExpectedOutput = "You found: a rusty key\nThe door is locked.",
                Hint = "After the last Write, the line still needs its line break. Console.WriteLine(); on its own adds one.",
                Solution = """
                    Console.Write("You found: ");
                    Console.Write("a rusty key");
                    Console.WriteLine();
                    Console.WriteLine("The door is locked.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The status line",
                Prompt = """
                    Write a program that prints a hero's status line and, under it, a message. Build the first line from at least three pieces, so each part could change on its own later:

                    ```text
                    Ayla | HP [##########] | Gold 12
                    The road north is clear.
                    ```
                    """,
                ExpectedOutput = "Ayla | HP [##########] | Gold 12\nThe road north is clear.",
                MustContain = ["Console.Write("],
                Hint = "For example: a Write for \"Ayla | \", a Write for \"HP [##########] | \", a WriteLine for \"Gold 12\", then a WriteLine for the message.",
                Solution = """
                    Console.Write("Ayla | ");
                    Console.Write("HP [##########] | ");
                    Console.WriteLine("Gold 12");
                    Console.WriteLine("The road north is clear.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.1.3.d1",
                Prompt = """
                    This program should print the label and the name on one line, but they come out on two. Fix it so it prints:

                    ```text
                    Companion: Wren
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("Companion: ");
                    Console.WriteLine("Wren");
                    """,
                ExpectedOutput = "Companion: Wren",
                Hint = "WriteLine adds a line break after its text. Which method stays on the same line?",
                Solution = """
                    Console.Write("Companion: ");
                    Console.WriteLine("Wren");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the difference between Write and WriteLine?",
                null,
                ["WriteLine adds a line break after its text; Write doesn't", "Write adds a line break; WriteLine doesn't", "Write prints faster", "WriteLine can only print one word"],
                0,
                "Both print their text. WriteLine then jumps down to the next line; Write stays where it is."),
            new QuizQuestion(
                "What does this print?",
                "Console.Write(\"Iron\");\nConsole.WriteLine(\"Sword\");",
                ["IronSword", "Iron Sword", "Iron and Sword on separate lines", "Sword"],
                0,
                "Write stays on the line and no space is added, so Sword follows Iron directly."),
            new QuizQuestion(
                "What is a line break?",
                null,
                ["The jump down to the start of the next line", "A mistake that stops a program", "A blank line in your code", "The ; at the end of a statement"],
                0,
                "A line break moves the output down to the start of the next line. WriteLine adds one after its text."),
            new QuizQuestion(
                "You want `Gold: 5` on one line. Which pair of statements prints it?",
                null,
                ["Console.Write(\"Gold: \"); then Console.WriteLine(\"5\");", "Console.WriteLine(\"Gold: \"); then Console.Write(\"5\");", "Console.Write(\"Gold:\"); then Console.Write(\"5\");", "Console.WriteLine(\"Gold:\"); then Console.WriteLine(\"5\");"],
                0,
                "The label needs Write so it stays on the line, with the space inside its quotes. The value finishes the line with WriteLine."),
        ],
        RecapCards =
        [
            new RecapCard("1.1.3.c1", "What does Console.Write do?", "It prints its text and stays on the same line, so the next output carries on after it."),
            new RecapCard("1.1.3.c2", "What does WriteLine add that Write doesn't?", "A line break after its text, so the next output starts on a new line."),
            new RecapCard("1.1.3.c3", "Does the computer add spaces between pieces printed with Write?", "No. Put any space you need inside the quotes, like \"Hero: \"."),
        ],
    };

    private static LessonContent WhenSomethingGoesWrong() => new()
    {
        LessonId = "1.1.4",
        Concept = """
            Sooner or later, a program you write won't run. A quote goes missing, or a capital letter, and instead of output you get a message. That's normal: it happens to every programmer, every day. The message is there to help. It says what's wrong and where, and this lesson shows you how to read it.

            **The compiler checks first.** When you run a program, your code goes first to the **compiler**: the tool that reads your code, checks it follows C#'s rules, and turns it into something the computer can run. Lesson 1.1.1 described that check; the compiler is what does it.

            **Errors stop everything.** If the compiler finds something that breaks a rule, it reports an **error**, and your code isn't turned into a program. None of it runs, not even the lines that were fine. It's like posting a form with one box left empty: the office sends the whole form back with that box circled, and nothing happens until you fix it and send it again.

            **A program with an error.** The `;` at the end of this line is missing:

            ```
            Console.WriteLine("Welcome to Emberfall!")
            ```

            Run it, and instead of output, Sharpen shows the error. It comes in three parts:

            - `CS1002` is the **error code**: a short name for this kind of error. Every one is the letters CS and a number, and CS1002 always means a missing semicolon.
            - `line 1` is where the compiler noticed the problem. In the editor, that line's number turns red.
            - `; expected` is the compiler's own message. It means "I expected a ; here, and didn't find one."

            For common errors, Sharpen adds an explanation in plain English, with a fix to try. If an error is new to you, searching the web for its code, such as CS1002, finds more help.

            **Capital letters count.** C# is **case-sensitive**: it treats capital and small letters as different. To the compiler, `Console` and `console` are two different names, and only `Console` exists. So this line gets an error:

            ```
            console.WriteLine("Welcome to Emberfall!");
            ```

            The error is **CS0103**, with the message `The name 'console' does not exist in the current context`. The message quotes the name exactly as you typed it, which is a big clue.

            **Warnings don't stop anything.** Sometimes code follows every rule but looks like a mistake. Then the compiler gives a **warning**: a message about code that works but might not do what you meant. Warnings have codes too, and Sharpen shows them in yellow, where errors are red. A program with warnings still runs, but read them anyway, because they often point at a real problem. You'll meet them as your programs grow.

            **How to fix errors:**

            1. Read the first error. Sharpen lists errors from the top of your program down.
            2. Go to the line it names. The mistake is usually there. If that line looks fine, check the end of the line above.
            3. Fix that one mistake, and run again. One mistake can confuse the compiler about what comes after it, so the other errors often disappear too.

            **Common mistakes:**

            - A missing `;` at the end of a statement: **CS1002**, `; expected`.
            - A missing `)`: **CS1026**, `) expected`. Brackets come in pairs.
            - A string with no closing quote: **CS1010**, `Newline in constant`. The line ended while the string was still open.
            - A name with the wrong capitals, such as `console`: **CS0103**, `The name 'console' does not exist in the current context`.
            - A method with the wrong capitals, such as `Console.Writeline`: **CS0117**, `'Console' does not contain a definition for 'Writeline'`.

            One thing the compiler can't catch is a typo inside the quotes. `"Welcom"` breaks no rule, so it's printed just as it is. Checking the output is still your job.
            """,
        UnderTheHood = """
            The compiler reads your code in stages. First it checks the shape: every string closed, brackets in pairs, a `;` at the end of each statement. Then it checks the names: is there really something called `Console`, and does it have a method called `WriteLine`? A missing `;` is caught in the first stage and `console` in the second, which is why their messages read so differently.

            When the compiler meets a mistake, it doesn't stop. It makes a guess, such as pretending the missing `;` is there, and reads on, so it can report as many errors as possible in one go. The guess isn't always right. A missing quote, for example, swallows the rest of the line into the string, closing bracket and all, so one mistake can show up as several errors. That's why fixing the first error and running again so often clears the rest.

            The same error code always means the same kind of problem, on any device. Learn a code once and you'll recognise it for good: before long, you'll know the common ones on sight.
            """,
        Examples =
        [
            new WorkedExample(
                "Break it on purpose",
                """
                Console.WriteLine("The gate creaks open.");
                Console.WriteLine("A guard steps forward.");
                """,
                """
                This program works: it prints two lines. Now break it on purpose, so you can see an error while you know exactly what's wrong.

                Delete the `;` at the end of line 1 and run it. Nothing is printed, not even line 2, which was fine. Instead you get **CS1002** on line 1, with the message `; expected`. Put the `;` back, and the program runs again.

                **Try this:** delete the closing quote after `open.` instead. You'll see **CS1010**, `Newline in constant`, and perhaps other errors with it. They're all caused by the one missing quote: put it back and they all go.
                """),
            new WorkedExample(
                "Capitals count",
                """
                Console.WriteLine("Ayla draws her bow.");
                Console.Write("Arrows: ");
                Console.WriteLine("12");
                """,
                """
                This prints `Ayla draws her bow.` and then `Arrows: 12`, using Write and WriteLine from the last lesson.

                C# is case-sensitive, so every capital in `Console`, `Write` and `WriteLine` matters. Change `Console` on line 1 to `console` and run it: **CS0103**, `The name 'console' does not exist in the current context`. Put the capital back.

                **Try this:** change `WriteLine` on line 3 to `Writeline`. The error is **CS0117**, and its message, `'Console' does not contain a definition for 'Writeline'`, quotes your spelling so you can compare it with the right one.
                """),
            new WorkedExample(
                "What the compiler can't see",
                """
                Console.WriteLine("Welcom to the Ember Road.");
                """,
                """
                This runs without a single error, and prints `Welcom to the Ember Road.`, typo and all.

                The compiler checks that your code follows C#'s rules. What's inside the quotes is your text, and any text is allowed, so a spelling mistake there is printed exactly as written. No error means the program runs; it doesn't mean the output is right.

                **Try this:** fix the typo, then read the output to check it, the way you'd check a sign before hanging it up.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("The wolf howls.")
                Console.WriteLine("You draw your sword.");
                """,
                "What happens when you run this?",
                ["Nothing is printed: error CS1002 stops the program", "It prints the first line, then stops", "It prints both lines", "It prints only the second line"],
                0,
                "Line 1 is missing its ;. The compiler checks the whole program before any of it runs, so one error means nothing runs at all."),
            new PredictQuestion(
                """
                Console.WriteLine("Gold: 50");
                console.WriteLine("Gems: 3");
                """,
                "What happens when you run this?",
                ["Error CS0103 on line 2, and nothing is printed", "It prints Gold: 50, then stops at line 2", "It prints both lines, because C# doesn't mind capitals", "Error CS0103 on line 1, because errors always start at the top"],
                0,
                "C# is case-sensitive, so console with a small c is a name that doesn't exist. The error is on line 2, and because there's an error, none of the program runs."),
            new PredictQuestion(
                """
                Console.WriteLine("Ready";
                """,
                "Which error does this get?",
                ["CS1026: ) expected", "CS1002: ; expected", "CS1010: Newline in constant", "None: it prints Ready"],
                0,
                "The semicolon is there, and so is the closing quote. What's missing is the ) that closes the brackets."),
            new PredictQuestion(
                """
                Console.WriteLine("Welcom, hero!");
                """,
                "What happens when you run this?",
                ["It prints Welcom, hero! with the typo", "Error: Welcom isn't a word", "It prints Welcome, hero!", "A warning, then nothing"],
                0,
                "The compiler checks the rules of C#, not the spelling inside a string. The text is printed exactly as written."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.1.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Add the semicolon",
                Prompt = """
                    This program won't run: the compiler reports **CS1002**, `; expected`, on line 2. Fix it so it prints:

                    ```text
                    The gate creaks open.
                    A guard steps forward.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("The gate creaks open.");
                    Console.WriteLine("A guard steps forward.")
                    """,
                ExpectedOutput = "The gate creaks open.\nA guard steps forward.",
                Hint = "CS1002 means a semicolon is missing. Look at the end of line 2.",
                Solution = """
                    Console.WriteLine("The gate creaks open.");
                    Console.WriteLine("A guard steps forward.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Close the bracket",
                Prompt = "The compiler reports **CS1026**, `) expected`. Fix the program so it prints `Ayla draws her bow.`",
                StarterCode = """
                    Console.WriteLine("Ayla draws her bow.";
                    """,
                ExpectedOutput = "Ayla draws her bow.",
                Hint = "Every ( needs a ) to close it. Does this one go before or after the semicolon?",
                Solution = """
                    Console.WriteLine("Ayla draws her bow.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e3",
                Tier = ExerciseTier.Core,
                Title = "A semicolon in the text",
                Prompt = """
                    Write a program that prints this:

                    ```text
                    Every statement ends with ;
                    ```

                    Inside the quotes, a ; is just a character to print. The statement still needs its own ; at the very end.
                    """,
                ExpectedOutput = "Every statement ends with ;",
                MustContain = ["Console.WriteLine("],
                Hint = "The string is everything between the quotes, its ; included. After the closing bracket comes the statement's own ;.",
                Solution = """
                    Console.WriteLine("Every statement ends with ;");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Mind the capitals",
                Prompt = """
                    This program gets two errors: **CS0103** on line 1 and **CS0117** on line 2. C# is case-sensitive, and both are about capital letters. Fix them so it prints:

                    ```text
                    Bram
                    Warrior of the east
                    ```
                    """,
                StarterCode = """
                    console.WriteLine("Bram");
                    Console.writeLine("Warrior of the east");
                    """,
                ExpectedOutput = "Bram\nWarrior of the east",
                Hint = "Each error message quotes the name you typed. Compare it, letter by letter, with Console and WriteLine.",
                Solution = """
                    Console.WriteLine("Bram");
                    Console.WriteLine("Warrior of the east");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e5",
                Tier = ExerciseTier.Core,
                Title = "The innkeeper",
                Prompt = """
                    Write a program that prints these two lines. Use a Write for `Rooms: ` and a WriteLine for the rest of the second line.

                    ```text
                    The innkeeper waves you in.
                    Rooms: 5 gold a night
                    ```

                    If the compiler reports an error, read its code and line, fix that, and run again.
                    """,
                ExpectedOutput = "The innkeeper waves you in.\nRooms: 5 gold a night",
                MustContain = ["Console.Write("],
                Hint = "Three statements: a WriteLine for the first line, then a Write and a WriteLine for the second.",
                Solution = """
                    Console.WriteLine("The innkeeper waves you in.");
                    Console.Write("Rooms: ");
                    Console.WriteLine("5 gold a night");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three error codes",
                Prompt = """
                    Without looking back, write a program that prints what these three error codes mean, one on each line:

                    ```text
                    CS1002: a semicolon is missing.
                    CS1026: a closing bracket is missing.
                    CS1010: a string isn't closed.
                    ```
                    """,
                ExpectedOutput = "CS1002: a semicolon is missing.\nCS1026: a closing bracket is missing.\nCS1010: a string isn't closed.",
                MustContain = ["Console.WriteLine("],
                Hint = "Three lines of output, so three statements. Watch your own quotes, brackets and semicolons: they're exactly the mistakes these codes describe.",
                Solution = """
                    Console.WriteLine("CS1002: a semicolon is missing.");
                    Console.WriteLine("CS1026: a closing bracket is missing.");
                    Console.WriteLine("CS1010: a string isn't closed.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Capitals count",
                Prompt = """
                    Write a program that prints these two reminders:

                    ```text
                    Console is not console.
                    WriteLine is not Writeline.
                    ```

                    The text inside the quotes can use any capitals you like. The code around it can't.
                    """,
                ExpectedOutput = "Console is not console.\nWriteLine is not Writeline.",
                MustContain = ["Console.WriteLine("],
                Hint = "Two statements. Inside the quotes, console and Writeline are just text to print, so they cause no error there.",
                Solution = """
                    Console.WriteLine("Console is not console.");
                    Console.WriteLine("WriteLine is not Writeline.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Note down an error",
                Prompt = """
                    When you meet a new error, it helps to note down its parts. Write a program that prints this note, with a Write for each label and a WriteLine for each part:

                    ```text
                    Code: CS0103
                    Line: 1
                    Message: The name 'console' does not exist in the current context
                    ```
                    """,
                ExpectedOutput = "Code: CS0103\nLine: 1\nMessage: The name 'console' does not exist in the current context",
                MustContain = ["Console.Write("],
                Hint = "Six statements: Write, WriteLine, Write, WriteLine, Write, WriteLine. Each label ends with a space inside its quotes.",
                Solution = """
                    Console.Write("Code: ");
                    Console.WriteLine("CS0103");
                    Console.Write("Line: ");
                    Console.WriteLine("1");
                    Console.Write("Message: ");
                    Console.WriteLine("The name 'console' does not exist in the current context");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e9",
                Tier = ExerciseTier.Stretch,
                Title = "Fix the first error first",
                Prompt = """
                    This program has two mistakes, but the compiler reports more errors than that, because one mistake can confuse it about what comes after. Fix them one at a time: read the first error in the list, fix it, run again, and repeat. It should print:

                    ```text
                    Step 1: read the first error.
                    Step 2: fix it.
                    Step 3: run again.
                    Step 4: repeat.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Step 1: read the first error.");
                    Console.WriteLine("Step 2: fix it.")
                    Console.WriteLine("Step 3: run again.);
                    Console.WriteLine("Step 4: repeat.");
                    """,
                ExpectedOutput = "Step 1: read the first error.\nStep 2: fix it.\nStep 3: run again.\nStep 4: repeat.",
                Hint = "The first error is CS1002 on line 2. Once that's fixed, look at line 3: CS1010 means a string that never closes.",
                Solution = """
                    Console.WriteLine("Step 1: read the first error.");
                    Console.WriteLine("Step 2: fix it.");
                    Console.WriteLine("Step 3: run again.");
                    Console.WriteLine("Step 4: repeat.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.4.e10",
                Tier = ExerciseTier.Challenge,
                Title = "Repair the quest notice",
                Prompt = """
                    This quest notice for the village board has five mistakes, one on each of five different lines. Fix them all so it prints:

                    ```text
                    +--------------------+
                    | QUEST              |
                    | Find the lost lamb |
                    | in Whisperwood.    |
                    | Reward: 15 gold    |
                    +--------------------+
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("+--------------------+");
                    Console.WriteLine("| QUEST              |")
                    console.WriteLine("| Find the lost lamb |");
                    Console.WriteLine("| in Whisperwood.    |";
                    Console.Write("| Reward: ");
                    Console.Writeline("15 gold    |");
                    Console.WriteLine("+--------------------+);
                    """,
                ExpectedOutput = "+--------------------+\n| QUEST              |\n| Find the lost lamb |\n| in Whisperwood.    |\n| Reward: 15 gold    |\n+--------------------+",
                Hint = "Read the first error's code and line, fix just that, and run again. The codes from this lesson tell you what kind of mistake each one is.",
                Solution = """
                    Console.WriteLine("+--------------------+");
                    Console.WriteLine("| QUEST              |");
                    Console.WriteLine("| Find the lost lamb |");
                    Console.WriteLine("| in Whisperwood.    |");
                    Console.Write("| Reward: ");
                    Console.WriteLine("15 gold    |");
                    Console.WriteLine("+--------------------+");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.1.4.d1",
                Prompt = """
                    This program won't run. The compiler reports **CS1010**, `Newline in constant`, on line 2, and some other errors caused by the same mistake. Fix it so it prints:

                    ```text
                    Companion: Wren
                    She carries a lantern.
                    ```
                    """,
                BrokenCode = """
                    Console.Write("Companion: ");
                    Console.WriteLine("Wren);
                    Console.WriteLine("She carries a lantern.");
                    """,
                ExpectedOutput = "Companion: Wren\nShe carries a lantern.",
                Hint = "CS1010 means a string reached the end of its line without closing. Which string on line 2 is missing its closing quote?",
                Solution = """
                    Console.Write("Companion: ");
                    Console.WriteLine("Wren");
                    Console.WriteLine("She carries a lantern.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.1.4.d2",
                Prompt = """
                    The compiler reports **CS0117** on line 2: `'Console' does not contain a definition for 'Writeline'`. Fix it so it prints:

                    ```text
                    You find a chest.
                    Inside: 30 gold.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("You find a chest.");
                    Console.Writeline("Inside: 30 gold.");
                    """,
                ExpectedOutput = "You find a chest.\nInside: 30 gold.",
                Hint = "C# is case-sensitive. Compare the method's name on line 2 with the one on line 1.",
                Solution = """
                    Console.WriteLine("You find a chest.");
                    Console.WriteLine("Inside: 30 gold.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the compiler do?",
                null,
                ["Checks your code follows C#'s rules and turns it into something the computer can run", "Fixes your mistakes for you", "Shows the program's output in the console", "Checks the spelling of the text inside your strings"],
                0,
                "The compiler reads and checks your code first. Only if there are no errors does it turn the code into a program that can run."),
            new QuizQuestion(
                "A program has one error, on its last line. What happens when you run it?",
                null,
                ["None of it runs until the error is fixed", "Every line runs except the last", "The lines before the error run, then it stops", "It runs, and the error is shown afterwards"],
                0,
                "The compiler checks the whole program before any of it runs. With an error, there's no program to run yet."),
            new QuizQuestion(
                "What's the difference between an error and a warning?",
                null,
                ["An error stops the program running; a warning doesn't", "A warning stops the program running; an error doesn't", "Errors have codes and warnings don't", "There's no difference"],
                0,
                "An error means the code breaks a rule, so it can't be turned into a program. A warning means the code works but looks like a mistake."),
            new QuizQuestion(
                "Why does this line get an error?",
                "Console.Writeline(\"Hi\");",
                ["C# is case-sensitive, and the method is WriteLine, with a capital L", "The line needs a second semicolon", "Hi has to be written in capital letters", "Console should start with a small c"],
                0,
                "Capital and small letters count as different in C#. Writeline isn't the same name as WriteLine, so the compiler reports CS0117."),
            new QuizQuestion(
                "The compiler reports four errors. Which do you fix first?",
                null,
                ["The first one in the list, then run again", "The last one in the list", "Whichever looks easiest", "All four, before running again"],
                0,
                "One mistake can cause several errors after it. Fix the first, run again, and the others often disappear."),
            new QuizQuestion(
                "What does error CS1002 mean?",
                null,
                ["A semicolon is missing", "A closing bracket is missing", "A string isn't closed", "A name doesn't exist"],
                0,
                "CS1002's message is ; expected: the compiler reached the end of a statement and didn't find its semicolon."),
        ],
        RecapCards =
        [
            new RecapCard("1.1.4.c1", "What is the compiler?", "The tool that checks your code follows C#'s rules and turns it into something the computer can run."),
            new RecapCard("1.1.4.c2", "Error or warning: which one stops a program running?", "An error. A warning points out code that looks like a mistake, but the program still runs."),
            new RecapCard("1.1.4.c3", "What does CS1002 mean?", "A semicolon is missing. Its message is ; expected."),
            new RecapCard("1.1.4.c4", "The compiler reports several errors. What do you do?", "Fix the first one in the list and run again. The others are often caused by it."),
            new RecapCard("1.1.4.c5", "What does case-sensitive mean?", "Capital and small letters count as different, so Console and console are different names."),
        ],
    };

    private static LessonContent Comments() => new()
    {
        LessonId = "1.1.5",
        Concept = """
            As your programs grow, you'll want to leave notes in them: what a part is for, why a line is there, what to add next. A **comment** is a note in your code for people to read. It starts with `//`, and the compiler skips everything from there to the end of the line.

            Think of pencil notes in the margin of a recipe book. "Gran adds extra salt" helps whoever cooks next, but nobody puts it in the pot.

            ```
            // The welcome screen
            Console.WriteLine("Welcome to Emberfall!");
            ```

            ```text
            Welcome to Emberfall!
            ```

            The first line is a comment, so it prints nothing. It tells whoever reads the code what the next line is for.

            **The pieces:**

            - `//` is two forward slashes, with no space between them. They start the comment.
            - Everything after them on that line is the comment. The end of the line ends it.
            - A space after the slashes, as in `// The welcome screen`, is the usual style, because it's easier to read.

            **At the end of a line.** A comment can come after a statement, on the same line. The statement before the `//` runs as usual:

            ```
            Console.WriteLine("Gold: 50"); // every hero starts with this
            ```

            **Switching code off.** To **comment out** a line, put `//` at its start. The statement on it no longer runs, but it's still there: take the slashes away, and it's back. That's handy for trying a program without a line, or for hunting down a mistake one line at a time.

            ```
            Console.WriteLine("You enter the cave.");
            // Console.WriteLine("A goblin leaps out!");
            ```

            **Notes over several lines.** For a longer note, start it with `/*` and end it with `*/`. Everything between them is skipped, however many lines it covers:

            ```
            /* Emberfall's title screen.
               The menu comes later. */
            Console.WriteLine("EMBERFALL");
            ```

            You'll use `//` most of the time. `/* */` suits a longer note, such as one at the top of a program.

            **Good comments say why.** A comment that repeats the code, like `// print Hello` above a line that prints Hello, adds nothing. Say what the code is for, or why it's there: `// Shown once, when a new game starts`.

            **Common mistakes:**

            - One slash, `/ The title`, isn't a comment. The compiler tries to read the note as code, and reports errors.
            - A comment at the end of a line must come after the `;`. In `Console.WriteLine("Hi") // greeting;` the `;` is part of the comment, so you get **CS1002**, `; expected`.
            - A `/*` with no `*/` turns the whole rest of the program into a comment, and the compiler reports **CS1035**, `End-of-file found, '*/' expected`.
            """,
        UnderTheHood = """
            Comments are thrown away at the very start. As the compiler reads your code, character by character, it skips each comment the way your eye skips a pencil note you don't need. To the compiler, a comment is just space between the real pieces of code. So comments never change what a program does, and they don't make it any slower: none of them are left in the program the computer runs.

            That character-by-character reading is also why `//` inside a string isn't a comment. Once the compiler has met an opening quote, it's reading a string, and everything up to the closing quote is text to print, slashes included:

            ```
            Console.WriteLine("Turn left // then right");
            ```

            That prints `Turn left // then right`.

            It works the other way round too: inside a comment, quotes, brackets and semicolons mean nothing. `// Console.WriteLine("Hi");` is only a note that happens to look like code, which is exactly why commenting a line out works.
            """,
        Words =
        [
            new GlossaryWord("comment out", "To turn a line of code into a comment, so it doesn't run but stays in the code for later."),
        ],
        Examples =
        [
            new WorkedExample(
                "A note above the code",
                """
                // The opening screen
                Console.WriteLine("EMBERFALL");
                Console.WriteLine();

                // The first thing the player reads
                Console.WriteLine("Smoke rises over the hills.");
                """,
                """
                This prints `EMBERFALL`, a blank line, and `Smoke rises over the hills.`

                The two comments print nothing. They label the two parts of the program, so someone reading it can see at a glance which part does what. The empty line in the middle of the code does nothing either: it only separates the parts for people. The blank line in the output comes from `Console.WriteLine();`.

                **Try this:** add a comment of your own at the end of the last line, after its `;`, and run it to check the output doesn't change.
                """),
            new WorkedExample(
                "Switching a line off",
                """
                Console.WriteLine("You enter the cave.");
                // Console.WriteLine("A goblin leaps out!");
                Console.WriteLine("It's quiet. Too quiet.");
                """,
                """
                This prints two lines: `You enter the cave.` and `It's quiet. Too quiet.`

                The goblin's line is commented out. It starts with `//`, so the compiler skips the whole line, statement and all. But it's still in the code, ready to come back.

                **Try this:** delete the `//` at the start of line 2 and run it again. The goblin is back.
                """),
            new WorkedExample(
                "A longer note",
                """
                /* The hero's card.
                   Each label uses Write, so its value
                   lands on the same line. */
                Console.Write("Hero: ");
                Console.WriteLine("Ayla"); // the ranger from the north
                Console.Write("Level: ");
                Console.WriteLine("1");
                """,
                """
                This prints `Hero: Ayla` and then `Level: 1`.

                The note at the top covers three lines. It starts at `/*` and ends at `*/`, and everything between is skipped. Line 5 has a short comment at its end: the statement before `//` runs, and the note after it doesn't.

                **Try this:** add a line of your own to the note, before the `*/`, and run it again. However long the note gets, the output stays the same.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // Console.WriteLine("Hello");
                Console.WriteLine("Goodbye");
                """,
                "What does this print?",
                ["Goodbye", "Hello, then Goodbye", "// Console.WriteLine(\"Hello\"); and then Goodbye", "Nothing: a comment stops the program"],
                0,
                "Line 1 is a comment, so the compiler skips it, statement and all. Only line 2 runs."),
            new PredictQuestion(
                """
                Console.WriteLine("Gold: 50"); // starting gold
                """,
                "What does this print?",
                ["Gold: 50", "Gold: 50 // starting gold", "Gold: 50 starting gold", "Nothing, because the line has a comment"],
                0,
                "The statement before the // runs as usual. The comment after it is skipped."),
            new PredictQuestion(
                """
                Console.WriteLine("A // B");
                """,
                "What does this print?",
                ["A // B", "A", "A B", "Nothing: it's an error"],
                0,
                "The // is inside the quotes, so it's part of the string, not a comment. Strings are printed exactly as written."),
            new PredictQuestion(
                """
                Console.WriteLine("One");
                /* Console.WriteLine("Two");
                Console.WriteLine("Three"); */
                Console.WriteLine("Four");
                """,
                "What does this print?",
                ["One, then Four", "One, Two, Three, Four", "One, Three, Four", "One, then Two"],
                0,
                "Everything from /* to */ is a comment, and that covers the statements for Two and Three."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.1.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Add a note",
                Prompt = "Add a comment on the line above this statement, saying what it's for, such as `// The welcome message`. The output stays the same: `Welcome to Emberfall!`",
                StarterCode = """
                    Console.WriteLine("Welcome to Emberfall!");
                    """,
                ExpectedOutput = "Welcome to Emberfall!",
                MustContain = ["//"],
                Hint = "A comment starts with two forward slashes. Put it on a line of its own, above the statement.",
                Solution = """
                    // The welcome message
                    Console.WriteLine("Welcome to Emberfall!");
                    """,
            },
            new Exercise
            {
                Id = "1.1.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A sign, with a note",
                Prompt = """
                    Write a program that starts with a comment saying what it is, such as `// The inn's sign`, and then prints:

                    ```text
                    THE SLEEPING FOX
                    Warm beds. Hot stew.
                    ```
                    """,
                ExpectedOutput = "THE SLEEPING FOX\nWarm beds. Hot stew.",
                MustContain = ["//", "Console.WriteLine("],
                Hint = "The comment goes on the first line. Under it come two WriteLine statements.",
                Solution = """
                    // The inn's sign
                    Console.WriteLine("THE SLEEPING FOX");
                    Console.WriteLine("Warm beds. Hot stew.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Switch the goblin off",
                Prompt = """
                    Comment out the goblin's line, so the program prints only:

                    ```text
                    You enter the cave.
                    It's quiet. Too quiet.
                    ```

                    Don't delete the line: you'll want the goblin back later.
                    """,
                StarterCode = """
                    Console.WriteLine("You enter the cave.");
                    Console.WriteLine("A goblin leaps out!");
                    Console.WriteLine("It's quiet. Too quiet.");
                    """,
                ExpectedOutput = "You enter the cave.\nIt's quiet. Too quiet.",
                MustContain = ["//", "A goblin leaps out!"],
                Hint = "Put // at the very start of line 2. Everything after it on that line is skipped.",
                Solution = """
                    Console.WriteLine("You enter the cave.");
                    // Console.WriteLine("A goblin leaps out!");
                    Console.WriteLine("It's quiet. Too quiet.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Code from a plan",
                Prompt = """
                    This file holds a plan, written as comments. Under each comment, write the statement it describes, and keep the comments. It should print:

                    ```text
                    THE WHISPERING WOOD

                    Tall pines block out the sun.
                    ```
                    """,
                StarterCode = """
                    // Print the title: THE WHISPERING WOOD
                    // Print a blank line
                    // Print: Tall pines block out the sun.
                    """,
                ExpectedOutput = "THE WHISPERING WOOD\n\nTall pines block out the sun.",
                MustContain = ["//"],
                Hint = "Three comments, three statements. Console.WriteLine(); with nothing in the brackets prints the blank line.",
                Solution = """
                    // Print the title: THE WHISPERING WOOD
                    Console.WriteLine("THE WHISPERING WOOD");
                    // Print a blank line
                    Console.WriteLine();
                    // Print: Tall pines block out the sun.
                    Console.WriteLine("Tall pines block out the sun.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a commented card",
                Prompt = """
                    Without looking back, write a program that prints this character card. Start it with a comment saying what it is, and put a short comment at the end of one of the lines, after its `;`.

                    ```text
                    Name: Bram
                    Class: Warrior
                    Level: 2
                    ```
                    """,
                ExpectedOutput = "Name: Bram\nClass: Warrior\nLevel: 2",
                MustContain = ["//", "Console.Write("],
                Hint = "A Write for each label and a WriteLine for each value. A comment at the end of a line goes after the ;, never before it.",
                Solution = """
                    // Bram's character card
                    Console.Write("Name: ");
                    Console.WriteLine("Bram");
                    Console.Write("Class: ");
                    Console.WriteLine("Warrior"); // guards the party
                    Console.Write("Level: ");
                    Console.WriteLine("2");
                    """,
            },
            new Exercise
            {
                Id = "1.1.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Morning or evening",
                Prompt = "Night is falling in Emberfall. Comment out the morning greeting and switch the evening one back on, so the program prints `Good evening, traveller.` Keep both greetings in the code.",
                StarterCode = """
                    // Morning greeting
                    Console.WriteLine("Good morning, traveller.");
                    // Evening greeting
                    // Console.WriteLine("Good evening, traveller.");
                    """,
                ExpectedOutput = "Good evening, traveller.",
                MustContain = ["Good morning, traveller."],
                Hint = "Add // to the start of the morning line, and delete the // (and the space after it) from the start of the evening line.",
                Solution = """
                    // Morning greeting
                    // Console.WriteLine("Good morning, traveller.");
                    // Evening greeting
                    Console.WriteLine("Good evening, traveller.");
                    """,
            },
            new Exercise
            {
                Id = "1.1.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A note at the top",
                Prompt = """
                    Write a program that starts with a comment over two lines, using `/*` and `*/`, saying what the program is and who made it. Then print:

                    ```text
                    EMBERFALL
                    Made in Sharpen
                    ```
                    """,
                ExpectedOutput = "EMBERFALL\nMade in Sharpen",
                MustContain = ["/*", "*/"],
                Hint = "Open the note with /* on the first line and close it with */ at the end of the second. The statements go after the */.",
                Solution = """
                    /* Emberfall's credits screen.
                       Written by me, in Sharpen. */
                    Console.WriteLine("EMBERFALL");
                    Console.WriteLine("Made in Sharpen");
                    """,
            },
            new Exercise
            {
                Id = "1.1.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The blacksmith's board",
                Prompt = """
                    Write the board outside a blacksmith's forge. Plan it first: write a comment for each part (the sign, then the price list), then the code under each comment. It should print:

                    ```text
                    +------------------+
                    |  THE IRON ANVIL  |
                    +------------------+
                    Sword ...... 30 gold
                    Shield ..... 25 gold
                    Helmet ..... 15 gold
                    ```

                    The bow is sold out today. Write its line in the price list too, `Bow ........ 40 gold`, but commented out, so it can come back tomorrow.
                    """,
                ExpectedOutput = "+------------------+\n|  THE IRON ANVIL  |\n+------------------+\nSword ...... 30 gold\nShield ..... 25 gold\nHelmet ..... 15 gold",
                MustContain = ["//", "Bow ........ 40 gold"],
                Hint = "Each line of the board is 20 characters, so the edges line up. The bow's statement is a normal WriteLine with // in front of it.",
                Solution = """
                    // The sign
                    Console.WriteLine("+------------------+");
                    Console.WriteLine("|  THE IRON ANVIL  |");
                    Console.WriteLine("+------------------+");

                    // The price list
                    Console.WriteLine("Sword ...... 30 gold");
                    Console.WriteLine("Shield ..... 25 gold");
                    Console.WriteLine("Helmet ..... 15 gold");
                    // Console.WriteLine("Bow ........ 40 gold");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.1.5.d1",
                Prompt = """
                    This program won't run: the compiler reports **CS1002**, `; expected`, on line 1. But line 1 has a semicolon! Fix it so it prints:

                    ```text
                    Gold: 50
                    Gems: 3
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("Gold: 50") // starting gold;
                    Console.WriteLine("Gems: 3"); // starting gems
                    """,
                ExpectedOutput = "Gold: 50\nGems: 3",
                Hint = "Everything after // is a comment, including any ; that comes after it. Where must the statement's ; go?",
                Solution = """
                    Console.WriteLine("Gold: 50"); // starting gold
                    Console.WriteLine("Gems: 3"); // starting gems
                    """,
            },
            new DebugDrill
            {
                Id = "1.1.5.d2",
                Prompt = """
                    This program should print the title and then the menu, but the compiler reports **CS1035**, `End-of-file found, '*/' expected`. Fix it so it prints:

                    ```text
                    EMBERFALL
                    1. New game
                    2. Continue
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("EMBERFALL");
                    /* The menu comes next.
                    Console.WriteLine("1. New game");
                    Console.WriteLine("2. Continue");
                    """,
                ExpectedOutput = "EMBERFALL\n1. New game\n2. Continue",
                Hint = "A comment that starts with /* runs until a */. Where should this one end?",
                Solution = """
                    Console.WriteLine("EMBERFALL");
                    /* The menu comes next. */
                    Console.WriteLine("1. New game");
                    Console.WriteLine("2. Continue");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the compiler do with a comment?",
                null,
                ["Skips it: comments are for people reading the code", "Prints it in the console", "Runs it like any other statement", "Reports it as a warning"],
                0,
                "A comment is a note for people. The compiler skips it, so it never changes what the program does."),
            new QuizQuestion(
                "Which line is a comment?",
                null,
                ["// Open the gate", "/ Open the gate", "\\\\ Open the gate", "-- Open the gate"],
                0,
                "A comment starts with two forward slashes. One slash, or slashes leaning the other way, aren't comments, so the compiler reports errors."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(\"Hi\"); // greet the player",
                ["Hi", "Hi // greet the player", "greet the player", "Nothing, because the line has a comment"],
                0,
                "The statement before the // runs. Everything after the // is a comment and is skipped."),
            new QuizQuestion(
                "Why would you comment out a line?",
                null,
                ["To switch it off for now without losing it", "To make the program run faster", "To make the line print twice", "To hide its output from the player while it still runs"],
                0,
                "A commented-out line doesn't run, but it stays in the code. Delete the // and it's back."),
            new QuizQuestion(
                "Which comment above this line is most useful?",
                "Console.WriteLine(\"Welcome, stranger.\");",
                ["// The innkeeper's greeting for new visitors", "// Console.WriteLine prints a line", "// Prints Welcome, stranger.", "// Line 1"],
                0,
                "A good comment says what the code is for. The others only repeat what the code already says."),
        ],
        RecapCards =
        [
            new RecapCard("1.1.5.c1", "How do you write a comment in C#?", "Start it with //. Everything after the slashes, to the end of the line, is skipped by the compiler."),
            new RecapCard("1.1.5.c2", "What does it mean to comment out a line?", "To put // in front of it, so it doesn't run but stays in the code. Delete the // to switch it back on."),
            new RecapCard("1.1.5.c3", "How do you write a comment over several lines?", "Start it with /* and end it with */. Everything between them is skipped."),
            new RecapCard("1.1.5.c4", "What makes a comment useful?", "It says what the code is for, or why it's there, rather than repeating what the code says."),
        ],
    };

    private static LessonContent ProjectTitleScreen() => new()
    {
        LessonId = "1.1.6",
        Concept = """
            **What you'll build:** Emberfall's title screen, the first thing a player sees when the game starts. It uses everything from this unit: WriteLine and Write, blank lines, comments to label each part, and reading errors when they turn up.

            **A sample run:**

            ```text
            +==============================+
            |                              |
            |          EMBERFALL           |
            |  the last light in the west  |
            |                              |
            +==============================+

                  o==[]::::::::::::::>

                    +--------------+
                    | 1. New game  |
                    | 2. Continue  |
                    | 3. Quit      |
                    +--------------+

            Saved: Ayla, level 3, Ember Road
            HP [##############------] 70%

            Version 0.1 | Made in Sharpen
            ```

            **The plan:**

            1. The title box: a top border, the title and a bottom border.
            2. Room inside the box, and a tagline under the title.
            3. The sword, in the middle under the box.
            4. The menu.
            5. The footer, with the version.
            6. A frame around the menu.
            7. The last save, built from pieces with Write.
            8. The hero's health bar, built from pieces too.

            Each step is one exercise, and each starts with your code from the step before, so by the last one you have the whole screen. Label each part with a comment as you add it, such as `// Menu`, so you can find your way around as the program grows. Run it after every step: when the compiler reports an error, read the first one, fix it, and run again.

            Choosing an option doesn't do anything yet. Unit 1.3 shows how to read what the player types, and unit 1.4 how to act on it.
            """,
        UnderTheHood = """
            Programmers rarely write a whole program and then run it for the first time. They work in small steps: add one part, run it, check the output, and only then add the next. When something goes wrong, the mistake is almost always in the part just added, so it's quick to find.

            Before typing, they plan. For a screen like this one, that means sketching it first, on paper or as comments, and counting characters. A box only lines up if every line of it is the same length. This one is 32 characters wide: the borders are a + at each end with 30 equals signs between, and each line inside is a | at each end with 30 characters between. EMBERFALL has 9 letters, so it gets 10 spaces before it and 11 after to fill the 30.

            Testing a screen means comparing it with the plan, line by line: the corners, the edges, the blank lines between the parts. Sharpen's checks do the same. When a step's output is wrong, the check names the first line that doesn't match, and shows the line it expected next to yours.
            """,
        Examples =
        [
            new WorkedExample(
                "A shop sign",
                """
                // Sign
                Console.WriteLine("+------------------+");
                Console.WriteLine("|   BRAM'S FORGE   |");
                Console.WriteLine("+------------------+");

                // What you can do here
                Console.WriteLine();
                Console.WriteLine("1. Buy");
                Console.WriteLine("2. Sell");
                Console.WriteLine("3. Leave");
                """,
                """
                This prints a sign in a box, a blank line, and a menu of three choices: the same shape as a title screen, only smaller.

                Every line of the box is 20 characters long, so its right edge lines up. BRAM'S FORGE has 12 characters, so it has 3 spaces on each side to fill the 18 inside the edges. Each part has a comment above it, and an empty line in the code separates the parts for people.

                **Try this:** make the sign wider by adding one space on each side of the name. That's two more characters, so add two dashes to each border, and the edges line up again.
                """),
            new WorkedExample(
                "A screen for when the hero falls",
                """
                // Banner
                Console.WriteLine("*** YOU HAVE FALLEN ***");

                // What happened
                Console.WriteLine();
                Console.Write("Slain by: ");
                Console.WriteLine("a grey wolf");
                Console.Write("Gold lost: ");
                Console.WriteLine("12");

                // Choices
                Console.WriteLine();
                Console.WriteLine("1. Try again");
                Console.WriteLine("2. Quit");
                """,
                """
                This prints a banner, then what happened, then the choices, with a blank line between each part.

                The middle part builds each line from two pieces: a Write for the label and a WriteLine for what follows it. Later, when your programs can remember things, the second piece can change while the label stays the same.

                **Try this:** add a third line to the middle part, `Turns survived: 7`, built the same way.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("+----+");
                Console.WriteLine("| Hi |");
                Console.WriteLine("+----+");
                """,
                "Why do the right edges of this box line up?",
                ["Every line has the same number of characters: 6", "The console lines them up by itself", "The + signs pull the lines into place", "WriteLine puts each line in the middle of the screen"],
                0,
                "Nothing lines text up for you. The edges meet because each string is exactly 6 characters long, spaces included."),
            new PredictQuestion(
                """
                // Menu
                Console.WriteLine("1. Fight");
                // Console.WriteLine("2. Talk");
                Console.WriteLine("3. Run");
                """,
                "What does this print?",
                ["1. Fight, then 3. Run", "1. Fight, 2. Talk and 3. Run", "// Menu, 1. Fight and 3. Run", "Only 1. Fight"],
                0,
                "Both comments are skipped, and one of them is a commented-out statement. Only the two other statements run."),
            new PredictQuestion(
                """
                Console.Write("HP [");
                Console.Write("####");
                Console.Write("------");
                Console.WriteLine("] 40%");
                """,
                "What does this print?",
                ["HP [####------] 40%", "HP [ #### ------ ] 40%", "Four lines, one for each piece", "HP [####------]"],
                0,
                "Write stays on the same line and adds no spaces, so the four pieces join into one line. The WriteLine at the end finishes it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.1.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the title box",
                Prompt = """
                    Without looking back, write a program that starts with a comment naming it, such as `// Emberfall: the title screen`, and then prints the title box:

                    ```text
                    +==============================+
                    |          EMBERFALL           |
                    +==============================+
                    ```

                    Each border is a +, 30 equals signs and a +. The middle line is a |, 10 spaces, EMBERFALL, 11 spaces and a |, so it's 32 characters long, like the borders.
                    """,
                ExpectedOutput = "+==============================+\n|          EMBERFALL           |\n+==============================+",
                MustContain = ["//", "Console.WriteLine("],
                Hint = "Three lines of output, so three WriteLine statements. Count carefully: every line of the box is 32 characters.",
                Solution = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("+==============================+");
                    """,
            },
            new Exercise
            {
                Id = "1.1.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: room inside the box",
                Prompt = """
                    Add the tagline under the title, and an empty row inside the box above the title and another below the tagline, so it prints:

                    ```text
                    +==============================+
                    |                              |
                    |          EMBERFALL           |
                    |  the last light in the west  |
                    |                              |
                    +==============================+
                    ```

                    An empty row is a |, 30 spaces and a |. The tagline has 2 spaces on each side.
                    """,
                StarterCode = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("+==============================+");
                    """,
                ExpectedOutput = "+==============================+\n|                              |\n|          EMBERFALL           |\n|  the last light in the west  |\n|                              |\n+==============================+",
                Hint = "Three new statements go between the borders. An empty row isn't a blank line: it still has its two | edges.",
                Solution = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");
                    """,
            },
            new Exercise
            {
                Id = "1.1.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the sword",
                Prompt = """
                    Under the box, add a blank line and then the sword from lesson 1.1.1, with 6 spaces in front of it so it sits in the middle. Put a comment above the new part, such as `// Sword`. It should print:

                    ```text
                    +==============================+
                    |                              |
                    |          EMBERFALL           |
                    |  the last light in the west  |
                    |                              |
                    +==============================+

                          o==[]::::::::::::::>
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");
                    """,
                ExpectedOutput = "+==============================+\n|                              |\n|          EMBERFALL           |\n|  the last light in the west  |\n|                              |\n+==============================+\n\n      o==[]::::::::::::::>",
                Hint = "Console.WriteLine(); makes the blank line. The 6 spaces go inside the quotes, before the o.",
                Solution = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");

                    // Sword
                    Console.WriteLine();
                    Console.WriteLine("      o==[]::::::::::::::>");
                    """,
            },
            new Exercise
            {
                Id = "1.1.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the menu",
                Prompt = """
                    Under the sword, add a blank line and the menu, with a comment above it. It should print:

                    ```text
                    +==============================+
                    |                              |
                    |          EMBERFALL           |
                    |  the last light in the west  |
                    |                              |
                    +==============================+

                          o==[]::::::::::::::>

                    1. New game
                    2. Continue
                    3. Quit
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");

                    // Sword
                    Console.WriteLine();
                    Console.WriteLine("      o==[]::::::::::::::>");
                    """,
                ExpectedOutput = "+==============================+\n|                              |\n|          EMBERFALL           |\n|  the last light in the west  |\n|                              |\n+==============================+\n\n      o==[]::::::::::::::>\n\n1. New game\n2. Continue\n3. Quit",
                Hint = "A blank line, then one WriteLine for each option, in order.",
                Solution = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");

                    // Sword
                    Console.WriteLine();
                    Console.WriteLine("      o==[]::::::::::::::>");

                    // Menu
                    Console.WriteLine();
                    Console.WriteLine("1. New game");
                    Console.WriteLine("2. Continue");
                    Console.WriteLine("3. Quit");
                    """,
            },
            new Exercise
            {
                Id = "1.1.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the footer",
                Prompt = """
                    At the bottom, add a blank line and the footer, `Version 0.1 | Made in Sharpen`, with a comment above it. It should print:

                    ```text
                    +==============================+
                    |                              |
                    |          EMBERFALL           |
                    |  the last light in the west  |
                    |                              |
                    +==============================+

                          o==[]::::::::::::::>

                    1. New game
                    2. Continue
                    3. Quit

                    Version 0.1 | Made in Sharpen
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");

                    // Sword
                    Console.WriteLine();
                    Console.WriteLine("      o==[]::::::::::::::>");

                    // Menu
                    Console.WriteLine();
                    Console.WriteLine("1. New game");
                    Console.WriteLine("2. Continue");
                    Console.WriteLine("3. Quit");
                    """,
                ExpectedOutput = "+==============================+\n|                              |\n|          EMBERFALL           |\n|  the last light in the west  |\n|                              |\n+==============================+\n\n      o==[]::::::::::::::>\n\n1. New game\n2. Continue\n3. Quit\n\nVersion 0.1 | Made in Sharpen",
                Hint = "Two new statements at the end: the blank line, then the footer.",
                Solution = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");

                    // Sword
                    Console.WriteLine();
                    Console.WriteLine("      o==[]::::::::::::::>");

                    // Menu
                    Console.WriteLine();
                    Console.WriteLine("1. New game");
                    Console.WriteLine("2. Continue");
                    Console.WriteLine("3. Quit");

                    // Footer
                    Console.WriteLine();
                    Console.WriteLine("Version 0.1 | Made in Sharpen");
                    """,
            },
            new Exercise
            {
                Id = "1.1.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: a frame for the menu",
                Prompt = """
                    Put the menu in a frame, with 8 spaces in front of each of its lines so it sits in the middle. Change the menu's statements so the program prints:

                    ```text
                    +==============================+
                    |                              |
                    |          EMBERFALL           |
                    |  the last light in the west  |
                    |                              |
                    +==============================+

                          o==[]::::::::::::::>

                            +--------------+
                            | 1. New game  |
                            | 2. Continue  |
                            | 3. Quit      |
                            +--------------+

                    Version 0.1 | Made in Sharpen
                    ```

                    The frame is 16 characters wide. Its top and bottom are a +, 14 dashes and a +. Each option's line is a |, a space, the option, enough spaces to make 14 characters inside the edges, and a |.
                    """,
                StarterCode = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");

                    // Sword
                    Console.WriteLine();
                    Console.WriteLine("      o==[]::::::::::::::>");

                    // Menu
                    Console.WriteLine();
                    Console.WriteLine("1. New game");
                    Console.WriteLine("2. Continue");
                    Console.WriteLine("3. Quit");

                    // Footer
                    Console.WriteLine();
                    Console.WriteLine("Version 0.1 | Made in Sharpen");
                    """,
                ExpectedOutput = "+==============================+\n|                              |\n|          EMBERFALL           |\n|  the last light in the west  |\n|                              |\n+==============================+\n\n      o==[]::::::::::::::>\n\n        +--------------+\n        | 1. New game  |\n        | 2. Continue  |\n        | 3. Quit      |\n        +--------------+\n\nVersion 0.1 | Made in Sharpen",
                Hint = "Count the inside of each frame line: it's always 14 characters. 1. New game and 2. Continue have 11, so each needs a space before and 2 after; 3. Quit has 7, so it needs a space before and 6 after.",
                Solution = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");

                    // Sword
                    Console.WriteLine();
                    Console.WriteLine("      o==[]::::::::::::::>");

                    // Menu
                    Console.WriteLine();
                    Console.WriteLine("        +--------------+");
                    Console.WriteLine("        | 1. New game  |");
                    Console.WriteLine("        | 2. Continue  |");
                    Console.WriteLine("        | 3. Quit      |");
                    Console.WriteLine("        +--------------+");

                    // Footer
                    Console.WriteLine();
                    Console.WriteLine("Version 0.1 | Made in Sharpen");
                    """,
            },
            new Exercise
            {
                Id = "1.1.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the last save",
                Prompt = """
                    Between the menu and the footer, add a blank line and the last save, built from four pieces: a Write for each of `Saved: `, `Ayla, ` and `level 3, `, then a WriteLine for `Ember Road`. Later, each piece can change on its own. It should print:

                    ```text
                    +==============================+
                    |                              |
                    |          EMBERFALL           |
                    |  the last light in the west  |
                    |                              |
                    +==============================+

                          o==[]::::::::::::::>

                            +--------------+
                            | 1. New game  |
                            | 2. Continue  |
                            | 3. Quit      |
                            +--------------+

                    Saved: Ayla, level 3, Ember Road

                    Version 0.1 | Made in Sharpen
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");

                    // Sword
                    Console.WriteLine();
                    Console.WriteLine("      o==[]::::::::::::::>");

                    // Menu
                    Console.WriteLine();
                    Console.WriteLine("        +--------------+");
                    Console.WriteLine("        | 1. New game  |");
                    Console.WriteLine("        | 2. Continue  |");
                    Console.WriteLine("        | 3. Quit      |");
                    Console.WriteLine("        +--------------+");

                    // Footer
                    Console.WriteLine();
                    Console.WriteLine("Version 0.1 | Made in Sharpen");
                    """,
                ExpectedOutput = "+==============================+\n|                              |\n|          EMBERFALL           |\n|  the last light in the west  |\n|                              |\n+==============================+\n\n      o==[]::::::::::::::>\n\n        +--------------+\n        | 1. New game  |\n        | 2. Continue  |\n        | 3. Quit      |\n        +--------------+\n\nSaved: Ayla, level 3, Ember Road\n\nVersion 0.1 | Made in Sharpen",
                MustContain = ["Console.Write("],
                Hint = "Statements run from top to bottom, so the new ones go after the menu's last line and before the footer's comment. Each piece keeps its space at the end, inside the quotes.",
                Solution = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");

                    // Sword
                    Console.WriteLine();
                    Console.WriteLine("      o==[]::::::::::::::>");

                    // Menu
                    Console.WriteLine();
                    Console.WriteLine("        +--------------+");
                    Console.WriteLine("        | 1. New game  |");
                    Console.WriteLine("        | 2. Continue  |");
                    Console.WriteLine("        | 3. Quit      |");
                    Console.WriteLine("        +--------------+");

                    // Last save
                    Console.WriteLine();
                    Console.Write("Saved: ");
                    Console.Write("Ayla, ");
                    Console.Write("level 3, ");
                    Console.WriteLine("Ember Road");

                    // Footer
                    Console.WriteLine();
                    Console.WriteLine("Version 0.1 | Made in Sharpen");
                    """,
            },
            new Exercise
            {
                Id = "1.1.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the health bar",
                Prompt = """
                    Right under the save line, add the hero's health bar, built from pieces like the bar in lesson 1.1.3: `HP [`, then 14 # signs, then 6 dashes, then `] 70%`. Give it a comment of its own. This is the finished screen:

                    ```text
                    +==============================+
                    |                              |
                    |          EMBERFALL           |
                    |  the last light in the west  |
                    |                              |
                    +==============================+

                          o==[]::::::::::::::>

                            +--------------+
                            | 1. New game  |
                            | 2. Continue  |
                            | 3. Quit      |
                            +--------------+

                    Saved: Ayla, level 3, Ember Road
                    HP [##############------] 70%

                    Version 0.1 | Made in Sharpen
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");

                    // Sword
                    Console.WriteLine();
                    Console.WriteLine("      o==[]::::::::::::::>");

                    // Menu
                    Console.WriteLine();
                    Console.WriteLine("        +--------------+");
                    Console.WriteLine("        | 1. New game  |");
                    Console.WriteLine("        | 2. Continue  |");
                    Console.WriteLine("        | 3. Quit      |");
                    Console.WriteLine("        +--------------+");

                    // Last save
                    Console.WriteLine();
                    Console.Write("Saved: ");
                    Console.Write("Ayla, ");
                    Console.Write("level 3, ");
                    Console.WriteLine("Ember Road");

                    // Footer
                    Console.WriteLine();
                    Console.WriteLine("Version 0.1 | Made in Sharpen");
                    """,
                ExpectedOutput = "+==============================+\n|                              |\n|          EMBERFALL           |\n|  the last light in the west  |\n|                              |\n+==============================+\n\n      o==[]::::::::::::::>\n\n        +--------------+\n        | 1. New game  |\n        | 2. Continue  |\n        | 3. Quit      |\n        +--------------+\n\nSaved: Ayla, level 3, Ember Road\nHP [##############------] 70%\n\nVersion 0.1 | Made in Sharpen",
                MustContain = ["Console.Write("],
                Hint = "Three Writes and a WriteLine, straight after the WriteLine that ends the save line. 14 # signs and 6 dashes make 20 characters, and 14 is 70% of 20.",
                Solution = """
                    // Emberfall: the title screen

                    // Title box
                    Console.WriteLine("+==============================+");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("|          EMBERFALL           |");
                    Console.WriteLine("|  the last light in the west  |");
                    Console.WriteLine("|                              |");
                    Console.WriteLine("+==============================+");

                    // Sword
                    Console.WriteLine();
                    Console.WriteLine("      o==[]::::::::::::::>");

                    // Menu
                    Console.WriteLine();
                    Console.WriteLine("        +--------------+");
                    Console.WriteLine("        | 1. New game  |");
                    Console.WriteLine("        | 2. Continue  |");
                    Console.WriteLine("        | 3. Quit      |");
                    Console.WriteLine("        +--------------+");

                    // Last save
                    Console.WriteLine();
                    Console.Write("Saved: ");
                    Console.Write("Ayla, ");
                    Console.Write("level 3, ");
                    Console.WriteLine("Ember Road");

                    // Health bar
                    Console.Write("HP [");
                    Console.Write("##############");
                    Console.Write("------");
                    Console.WriteLine("] 70%");

                    // Footer
                    Console.WriteLine();
                    Console.WriteLine("Version 0.1 | Made in Sharpen");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.1.6.d1",
                Prompt = """
                    The right edge of this sign doesn't line up: the middle line is one character shorter than the borders. Fix it so it prints:

                    ```text
                    +==========+
                    | THE INN  |
                    +==========+
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("+==========+");
                    Console.WriteLine("| THE INN |");
                    Console.WriteLine("+==========+");
                    """,
                ExpectedOutput = "+==========+\n| THE INN  |\n+==========+",
                Hint = "Count the characters in each line, spaces included. The borders have 12. How many does the middle line have?",
                Solution = """
                    Console.WriteLine("+==========+");
                    Console.WriteLine("| THE INN  |");
                    Console.WriteLine("+==========+");
                    """,
            },
            new DebugDrill
            {
                Id = "1.1.6.d2",
                Prompt = """
                    The compiler reports **CS1026**, `) expected`, on line 3. Fix it so the menu prints:

                    ```text
                    1. New game
                    2. Continue
                    3. Quit
                    ```
                    """,
                BrokenCode = """
                    // Menu
                    Console.WriteLine("1. New game");
                    Console.WriteLine("2. Continue";
                    Console.WriteLine("3. Quit");
                    """,
                ExpectedOutput = "1. New game\n2. Continue\n3. Quit",
                Hint = "CS1026 means a closing bracket is missing. Every ( needs its ).",
                Solution = """
                    // Menu
                    Console.WriteLine("1. New game");
                    Console.WriteLine("2. Continue");
                    Console.WriteLine("3. Quit");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "You've just added a new part, and now the program won't run. Where is the mistake most likely to be?",
                null,
                ["In the part you just added", "In the first line of the program", "In Sharpen itself", "Anywhere, so you have to check every line"],
                0,
                "Everything ran before the new part went in, so the new part is the place to look first. That's the point of building a step at a time."),
            new QuizQuestion(
                "Why build a screen a step at a time, running it after each step?",
                null,
                ["So each mistake is found while it's small and you know where it is", "Because the compiler can only check a few lines at once", "Because a program can't have more than ten lines", "To make the program run faster"],
                0,
                "Small steps keep mistakes small. If the output was right before the last change, the last change is what to look at."),
            new QuizQuestion(
                "How do you make the right edge of a text box line up?",
                null,
                ["Make every line of the box the same length, counting the spaces", "Use Write instead of WriteLine", "Put a comment after each line", "Put a blank line between the lines"],
                0,
                "The console prints each string exactly as it is. The edges meet only when every line has the same number of characters."),
            new QuizQuestion(
                "In a long program, what is a comment like // Menu for?",
                null,
                ["It labels a part, so you can find it quickly", "It prints the word Menu", "It makes the menu work", "It tells the compiler to start a menu"],
                0,
                "The compiler skips comments. They're signposts for whoever reads the code, which is usually you."),
            new QuizQuestion(
                "The check says: Line 3 doesn't match. What do you do?",
                null,
                ["Compare your line 3 with the expected line 3, character by character", "Start the whole program again from an empty file", "Add a comment to line 3 of your code", "Change every WriteLine to Write"],
                0,
                "The check shows the line it expected next to yours. Comparing them character by character finds the difference: often a missing space or one character too many."),
        ],
        RecapCards =
        [
            new RecapCard("1.1.6.c1", "How do you build a bigger program without getting lost?", "A step at a time: add one part, run it, check the output, then add the next."),
            new RecapCard("1.1.6.c2", "How do you make a text box line up?", "Make every line of it the same number of characters, counting the spaces too."),
            new RecapCard("1.1.6.c3", "Why label each part of a program with a comment?", "So you, or anyone reading it, can find each part quickly as the program grows."),
        ],
    };
}
