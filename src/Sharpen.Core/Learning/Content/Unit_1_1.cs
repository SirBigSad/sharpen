namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.1, First steps: printing text, one small idea at a time, for someone who has never written code. This unit
/// is the model for every lesson: learning order, every new word explained where it's bolded, and most practice
/// written from an empty file.
/// </summary>
internal static class Unit_1_1
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        YourFirstProgram(),
        PrintingMoreThanOneLine(),
        WriteAndWriteLine(),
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
}
