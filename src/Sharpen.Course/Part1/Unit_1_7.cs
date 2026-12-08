namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.7, Methods: your own commands: calling methods, writing your own, giving them information with parameters,
/// getting answers back with return, methods that answer yes or no, variables inside methods, methods that call
/// methods, short methods with =>, and optional and named arguments, ending with the training dummy rebuilt in methods.
/// Each lesson adds one piece of a method, and the practice keeps the earlier ones in use.
/// </summary>
internal static class Unit_1_7
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhyMethods(),
        WritingAndCallingAMethod(),
        Parameters(),
        MoreThanOneParameter(),
        GettingAnAnswerBack(),
        MethodsThatAnswerYesOrNo(),
        VariablesInsideMethods(),
        MethodsThatCallMethods(),
        ShortMethodsWithArrows(),
        OptionalAndNamedArguments(),
        ProjectTrainingDummyInMethods(),
    ];

    private static LessonContent WhyMethods() => new()
    {
        LessonId = "1.7.1",
        Concept = """
            A **method** is a named command that does a job, and you've been using methods since your very first line. `Console.WriteLine`, `Console.ReadLine`, `int.Parse`, `int.TryParse` and `ToUpper` are all methods. The people who made C# wrote each one once, and you've used them again and again without ever seeing their code.

            Using a method is called a **call**. You write the method's name and a pair of brackets, and the method's code runs. Programmers say a line "calls" a method.

            **Calls you already make.** This program makes four calls:

            ```
            Console.WriteLine("What is your name?");
            string name = Console.ReadLine() ?? "";
            string loud = name.ToUpper();
            Console.WriteLine($"HAIL, {loud}!");
            ```

            If you type `Ayla`, it prints:

            ```text
            What is your name?
            HAIL, AYLA!
            ```

            **Piece by piece:**

            - Line 1 calls `WriteLine`. The text in the brackets is what it needs to do its job.
            - Line 2 calls `ReadLine`. It needs nothing, so its brackets are empty, but they still have to be there: the brackets are what make it a call.
            - Line 3 calls `ToUpper` on the text in `name`. The dot means "the one belonging to", just as it does in `Console.WriteLine`.
            - Line 4 calls `WriteLine` again.

            **What a call does.** When the program reaches a call, it leaves your line, runs the method's own code, then comes back and carries on exactly where it left off. It's like asking a friend to fetch a lantern from the cellar: you wait while they do the job, then you carry on, lantern in hand.

            **Two kinds of method.** Some methods just do a job: `WriteLine` prints, and that's all. Others hand a value back. `Console.ReadLine()` hands back the text that was typed, `int.Parse("42")` hands back the number 42, and `name.ToUpper()` hands back the text in capitals. The value appears right where the call is, so you can store it in a variable or use it straight away, as in `int.Parse("40") + 2`.

            **Why write your own?** Picture a banner the game shows at the start of every chapter: three lines of WriteLine. Copy them to five places, and the program works. But change the banner, and you have five copies to change; miss one and you have a bug. Anyone reading the code has to read all three lines each time to work out that they're "the banner".

            A method of your own fixes both problems. You write the banner once, give it a name such as ShowBanner, and call it wherever the banner is needed. Change it once, and every call changes with it. The name tells the reader what happens without them reading how. Writing your own commands like that is what this unit is about.

            **The rules for a call:**

            1. Write the method's name, then brackets.
            2. Put what the method needs inside the brackets, or leave them empty if it needs nothing.
            3. If the method hands a value back, use it where the call is: store it, or put it in an expression.

            **Common mistakes:**

            - Leaving the brackets off. `string loud = name.ToUpper;` is error **CS0428**: Cannot convert method group 'ToUpper' to non-delegate type 'string'. Did you intend to invoke the method? It uses words you haven't met, but its last part asks: did you mean to call it? Add the brackets.
            - Not using the value a method hands back. `name.ToUpper();` on a line of its own is allowed, but the capitals are thrown away and `name` doesn't change. There's no error, so it's an easy bug to miss.
            """,
        UnderTheHood = """
            Every method you've called so far lives in the library of ready-made code that comes with C#. When your program calls `Console.WriteLine`, the computer notes where it is in your program, jumps to WriteLine's instructions, runs them, and then jumps back to the place it noted. That noted place is how your program always carries on from exactly the right line.

            A method's code is stored once, however often it's called. Calling WriteLine a thousand times doesn't make a thousand copies of it: it makes a thousand trips to the same instructions. The methods you write in this unit work the same way.

            A call to a method that hands a value back is an **expression**: a piece of code that works out to a value, just like `2 + 3`. That's why a call can go anywhere a value can: on the right of `=`, inside the braces of `$"..."`, in a condition, or inside the brackets of another call. In `Console.WriteLine(name.ToUpper());`, ToUpper runs first, and the value it hands back is what WriteLine prints.
            """,
        Examples =
        [
            new WorkedExample(
                "Calls you already know",
                """
                string hero = "ayla";
                string shout = hero.ToUpper();
                Console.WriteLine($"HAIL, {shout}!");
                int gold = int.Parse("120");
                Console.WriteLine($"{shout} carries {gold + 30} gold.");
                """,
                """
                This prints `HAIL, AYLA!` and then `AYLA carries 150 gold.`

                Line 2 calls ToUpper on the text in `hero`, and the capitals it hands back go into `shout`. Line 3 calls WriteLine, which just does its job: it prints. Line 4 calls int.Parse, which hands back the number 120, so `gold` holds a number you can do sums with. Line 5 calls WriteLine again.

                Four calls, and only two of them hand a value back. WriteLine never does: its job is to print.

                **Try this:** change `ToUpper` to `ToLower` and `"ayla"` to `"AYLA"`. The output doesn't change at all.
                """),
            new WorkedExample(
                "The same lines, again and again",
                """
                Console.WriteLine("=================");
                Console.WriteLine("    EMBERFALL");
                Console.WriteLine("=================");
                Console.WriteLine("You wake in a cold cell.");
                Console.WriteLine("=================");
                Console.WriteLine("    EMBERFALL");
                Console.WriteLine("=================");
                Console.WriteLine("The door creaks open.");
                """,
                """
                This works: it prints a banner, a line of story, the banner again, and another line.

                But the banner is written out twice. Lines 1 to 3 and lines 5 to 7 are the same, and nothing in the code says "this is the banner": you have to read the lines to see it.

                **Try this:** change the banner so it uses `*` instead of `=`. You have to change four lines, in two places. In a game with a banner at the start of every chapter, that would be dozens. Lesson 1.7.2 writes the banner once, as a method of your own, and calls it twice.
                """),
            new WorkedExample(
                "A call inside a call",
                """
                string cry = "for emberfall";
                Console.WriteLine(cry.ToUpper());
                int arrows = int.Parse("12") + int.Parse("8");
                Console.WriteLine($"Arrows: {arrows}");
                """,
                """
                This prints `FOR EMBERFALL` and then `Arrows: 20`.

                On line 2, ToUpper runs first, and the capitals it hands back go straight into WriteLine's brackets. There's no variable in between: the call works out to a value, and the value is used right there.

                On line 3, each int.Parse call hands back a number, 12 and 8, and `+` adds them, just as if you'd written `12 + 8`.

                **Try this:** add a line that prints `cry.ToLower()` the same way.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string word = "torch";
                string loud = word.ToUpper();
                Console.WriteLine(word);
                Console.WriteLine(loud);
                """,
                "What does this print?",
                ["torch, then TORCH", "TORCH, then TORCH", "torch, then torch", "TORCH, then torch"],
                0,
                "ToUpper hands back a new piece of text in capitals, which goes into loud. It doesn't change the text in word."),
            new PredictQuestion(
                """
                Console.WriteLine("Roll for initiative!");
                int roll = int.Parse("14");
                Console.WriteLine($"You rolled {roll + 3}.");
                """,
                "What does this print?",
                ["Roll for initiative! then You rolled 17.", "Roll for initiative! then You rolled 143.", "Only You rolled 17.", "Roll for initiative! then You rolled 14 + 3."],
                0,
                "int.Parse hands back the number 14, not the text \"14\", so roll + 3 is a sum: 17. The calls run in order, top to bottom."),
            new PredictQuestion(
                """
                string name = Console.ReadLine() ?? "";
                Console.WriteLine(name.ToLower());
                """,
                "How many calls does this program make?",
                ["3: ReadLine, ToLower and WriteLine", "2: ReadLine and WriteLine", "1: WriteLine", "4: one for each pair of brackets and the ??"],
                0,
                "Every method name followed by brackets is a call. ToLower runs before WriteLine, because WriteLine needs the value it hands back."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it loud",
                Prompt = """
                    Write a program that stores the text `the gate is open` in a variable, calls `ToUpper` on it, and prints what comes back:

                    ```text
                    THE GATE IS OPEN
                    ```
                    """,
                ExpectedOutput = "THE GATE IS OPEN",
                MustContain = [".ToUpper()"],
                MustNotContain = ["GATE"],
                Hint = "Store the text in a string variable. Then call ToUpper on it, with a dot and brackets, and print the value it hands back.",
                Solution = """
                    string news = "the gate is open";
                    string shout = news.ToUpper();
                    Console.WriteLine(shout);
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Counting wolves",
                Prompt = """
                    Two scouts report how many wolves they saw, as text: `"4"` and `"7"`. Write a program that calls `int.Parse` on each, adds the numbers it hands back, and prints:

                    ```text
                    Wolves seen: 11
                    ```
                    """,
                ExpectedOutput = "Wolves seen: 11",
                MustContain = ["int.Parse("],
                MustNotContain = ["11"],
                Hint = "Call int.Parse(\"4\") and int.Parse(\"7\"), storing each number in an int variable. Then add them inside $\"...\".",
                Solution = """
                    int first = int.Parse("4");
                    int second = int.Parse("7");
                    Console.WriteLine($"Wolves seen: {first + second}");
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Add the brackets",
                Prompt = "This program won't run: Sharpen reports **CS0428** on line 2. Fix it so it prints `TO ARMS!`",
                StarterCode = """
                    string cry = "to arms!";
                    string shout = cry.ToUpper;
                    Console.WriteLine(shout);
                    """,
                ExpectedOutput = "TO ARMS!",
                Hint = "A method's name on its own isn't a call. What turns it into one?",
                Solution = """
                    string cry = "to arms!";
                    string shout = cry.ToUpper();
                    Console.WriteLine(shout);
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Who goes there?",
                Prompt = """
                    Write a program that asks `Who goes there?`, calls `Console.ReadLine` to read the answer, and welcomes them by name. The check types `Wren`, so the output should be:

                    ```text
                    Who goes there?
                    Welcome, Wren.
                    ```
                    """,
                Input = ["Wren"],
                ExpectedOutput = "Who goes there?\nWelcome, Wren.",
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["Wren"],
                Hint = "Three calls: WriteLine for the question, ReadLine for the answer (with ?? \"\" after it), and WriteLine for the welcome.",
                Solution = """
                    Console.WriteLine("Who goes there?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"Welcome, {name}.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the alchemist",
                Prompt = """
                    Without looking back, write a program that asks `How many potions?`, reads the answer, turns it into a number with `int.Parse`, and prints double that number. The check types `6`, so the output should be:

                    ```text
                    How many potions?
                    The alchemist doubles them: 12 potions.
                    ```
                    """,
                Input = ["6"],
                ExpectedOutput = "How many potions?\nThe alchemist doubles them: 12 potions.",
                MustContain = ["int.Parse("],
                MustNotContain = ["12"],
                Hint = "ReadLine hands back text. int.Parse turns that text into a number you can multiply.",
                Solution = """
                    Console.WriteLine("How many potions?");
                    string text = Console.ReadLine() ?? "";
                    int potions = int.Parse(text);
                    Console.WriteLine($"The alchemist doubles them: {potions * 2} potions.");
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Change every copy",
                Prompt = """
                    This program draws the same banner twice, by copying its lines. The banner should now use `*` instead of `=`. Change it so it prints:

                    ```text
                    *****************
                        EMBERFALL
                    *****************
                    Chapter 1: The cold cell
                    *****************
                        EMBERFALL
                    *****************
                    Chapter 2: The open door
                    ```

                    Count how many lines you had to change for one small idea. The next lesson shows how to write the banner just once.
                    """,
                StarterCode = """
                    Console.WriteLine("=================");
                    Console.WriteLine("    EMBERFALL");
                    Console.WriteLine("=================");
                    Console.WriteLine("Chapter 1: The cold cell");
                    Console.WriteLine("=================");
                    Console.WriteLine("    EMBERFALL");
                    Console.WriteLine("=================");
                    Console.WriteLine("Chapter 2: The open door");
                    """,
                ExpectedOutput = "*****************\n    EMBERFALL\n*****************\nChapter 1: The cold cell\n*****************\n    EMBERFALL\n*****************\nChapter 2: The open door",
                MustNotContain = ["=="],
                Hint = "There are four border lines, two in each copy of the banner, and every one needs changing. Each has 17 characters.",
                Solution = """
                    Console.WriteLine("*****************");
                    Console.WriteLine("    EMBERFALL");
                    Console.WriteLine("*****************");
                    Console.WriteLine("Chapter 1: The cold cell");
                    Console.WriteLine("*****************");
                    Console.WriteLine("    EMBERFALL");
                    Console.WriteLine("*****************");
                    Console.WriteLine("Chapter 2: The open door");
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Echoes",
                Prompt = """
                    Write a program that reads a name, then prints it twice: once in capitals, by calling `ToUpper`, and once in small letters, by calling `ToLower`. The check types `Bram`, so the output should be:

                    ```text
                    Shout a name into the cave:
                    You shout: BRAM!
                    The cave whispers back: bram...
                    ```
                    """,
                Input = ["Bram"],
                ExpectedOutput = "Shout a name into the cave:\nYou shout: BRAM!\nThe cave whispers back: bram...",
                MustContain = [".ToUpper()", ".ToLower()"],
                MustNotContain = ["BRAM", "bram"],
                Hint = "Read the name once. Then call ToUpper on it for one line and ToLower on it for the other, right inside the braces of $\"...\" if you like.",
                Solution = """
                    Console.WriteLine("Shout a name into the cave:");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"You shout: {name.ToUpper()}!");
                    Console.WriteLine($"The cave whispers back: {name.ToLower()}...");
                    """,
            },
            new Exercise
            {
                Id = "1.7.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The toll bridge",
                Prompt = """
                    A troll guards a bridge, and the toll is 10 gold. Write a program that asks `How much gold do you offer?` and calls `int.TryParse` to read the answer safely:

                    - If the answer isn't a number, print `The troll scratches his head.`
                    - If it's 10 or more, print `The troll takes 12 gold and lets you pass.`, with the amount offered.
                    - Otherwise, print `The troll wants at least 10 gold.`

                    The check types `12`, so the output should be:

                    ```text
                    How much gold do you offer?
                    The troll takes 12 gold and lets you pass.
                    ```
                    """,
                Input = ["12"],
                ExpectedOutput = "How much gold do you offer?\nThe troll takes 12 gold and lets you pass.",
                MustContain = ["int.TryParse("],
                MustNotContain = ["takes 12"],
                Hint = "TryParse hands back true or false, so the call can be the condition of an if statement. Its out variable holds the number when it's true.",
                Solution = """
                    Console.WriteLine("How much gold do you offer?");
                    string text = Console.ReadLine() ?? "";
                    if (!int.TryParse(text, out int gold))
                    {
                        Console.WriteLine("The troll scratches his head.");
                    }
                    else if (gold >= 10)
                    {
                        Console.WriteLine($"The troll takes {gold} gold and lets you pass.");
                    }
                    else
                    {
                        Console.WriteLine("The troll wants at least 10 gold.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.1.d1",
                Prompt = """
                    This program should welcome the hero in capitals, but it prints `Welcome, bram!` There's no error: the program runs, and prints the wrong thing. Fix it so it prints:

                    ```text
                    Welcome, BRAM!
                    ```
                    """,
                BrokenCode = """
                    string name = "bram";
                    name.ToUpper();
                    Console.WriteLine($"Welcome, {name}!");
                    """,
                ExpectedOutput = "Welcome, BRAM!",
                Hint = "ToUpper hands back a new piece of text in capitals. Where does that value go on line 2?",
                Solution = """
                    string name = "bram";
                    string loud = name.ToUpper();
                    Console.WriteLine($"Welcome, {loud}!");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to call a method?",
                null,
                ["To use it: write its name and brackets, so its code runs", "To write a new method of your own", "To give a variable a new name", "To print the method's name in the console"],
                0,
                "Calling a method means using it. The name says which method, and the brackets make it a call."),
            new QuizQuestion(
                "When a method you've called finishes, where does the program carry on?",
                null,
                ["Straight after the call, where it left off", "At the top of the program", "At the end of the program", "At the next method in the list"],
                0,
                "A call leaves your line, runs the method's code, then comes back and carries on exactly where it left off."),
            new QuizQuestion(
                "Which line keeps the capitals that ToUpper hands back?",
                null,
                ["string loud = cry.ToUpper();", "cry.ToUpper();", "string loud = cry.ToUpper;", "string loud = ToUpper();"],
                0,
                "The value has to go somewhere, such as a variable. On a line of its own it's thrown away, without brackets it isn't a call (CS0428), and ToUpper needs the text it belongs to before the dot."),
            new QuizQuestion(
                "How many calls does this line make?",
                "Console.WriteLine(name.ToUpper());",
                ["Two: ToUpper first, then WriteLine", "One: WriteLine", "Three", "None: it only prints"],
                0,
                "ToUpper runs first, and the value it hands back goes into WriteLine's brackets. Then WriteLine prints it."),
            new QuizQuestion(
                "Why write methods of your own?",
                null,
                ["To write code once, give it a name, and use it wherever it's needed", "Because C# only runs code that's inside a method you wrote", "To stop the compiler checking your code", "Because every program must have at least ten methods"],
                0,
                "A method of your own is written once and called by name. A change happens in one place, and the name tells the reader what the code does."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.1.c1", "What does it mean to call a method?", "To use it: write its name and brackets. Its code runs, then the program carries on straight after the call."),
            new RecapCard("1.7.1.c2", "What happens to a value a method hands back?", "It appears where the call is, so you can store it or use it. If you don't, it's thrown away."),
            new RecapCard("1.7.1.c3", "What's wrong with copying the same lines to several places?", "Every change has to be made in every copy, and missing one makes a bug."),
        ],
    };

    private static LessonContent WritingAndCallingAMethod() => new()
    {
        LessonId = "1.7.2",
        Concept = """
            Now you'll write a method of your own. You give a block of code a name, and from then on, writing that name with brackets runs the code.

            The banner from the last lesson is the perfect job for one. Instead of copying its three lines to every place it's needed, you write them once, inside a method called ShowBanner, and call ShowBanner wherever the banner should appear. It's like a spell in a spellbook: written out once, then cast by name whenever it's needed.

            **A program with a method of its own:**

            ```
            ShowBanner();
            Console.WriteLine("You wake in a cold cell.");
            ShowBanner();

            void ShowBanner()
            {
                Console.WriteLine("=================");
                Console.WriteLine("    EMBERFALL");
                Console.WriteLine("=================");
            }
            ```

            ```text
            =================
                EMBERFALL
            =================
            You wake in a cold cell.
            =================
                EMBERFALL
            =================
            ```

            **The method, piece by piece:**

            - `void` says what the method hands back, and **void** means nothing: the method just does its job, like WriteLine. Lesson 1.7.5 shows methods that hand a value back.
            - `ShowBanner` is the method's name, and you choose it. Name a method after what it does, usually starting with a verb such as Show, Draw or Ask, and start each word with a capital letter, as in WriteLine.
            - The empty brackets `()` mean the method needs nothing to do its job. Lesson 1.7.3 puts things in them.
            - The block between the braces is the **method body**: the code that runs each time the method is called.

            **The calls.** `ShowBanner();` calls the method, just as `Console.WriteLine();` does: the name, brackets and a semicolon. There's no `Console.` in front, because the method is in your own file.

            **How it runs.** The program starts at the top, as always. At line 1, the call jumps into the method body, runs its three lines, and comes back to line 2. Line 3 calls it again. After line 3 there are no more statements, so the program ends. It doesn't run the method body again on its way past: writing a method doesn't run it, only calling it does.

            **Where methods go.** Write your statements at the top of the file and your methods at the bottom, with a blank line before each method. A call can come before the method in the file: C# finds the method wherever it's written.

            **The rules:**

            1. A method is written once and can be called as many times as you like.
            2. Its body runs only when it's called, from the opening brace to the closing one.
            3. Statements go at the top of the file, methods at the bottom.

            **Common mistakes:**

            - A call that doesn't match the name exactly, such as `showBanner();`: **CS0103**, The name 'showBanner' does not exist in the current context. Names are case-sensitive.
            - A call without brackets. `ShowBanner;` is **CS0201**: Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement. In short, a name on its own does nothing, so it can't be a statement. Add the brackets. When the call should hand back a value, as in `string loud = name.ToUpper;`, the same slip is **CS0428**, from lesson 1.7.1.
            - A method that's never called. It isn't an error, but its body never runs, and the compiler gives warning **CS8321**: The local function 'ShowBanner' is declared but never used. "Local function" is what C# calls a method written in the same file as your statements, like yours.
            """,
        UnderTheHood = """
            The compiler turns a method body into instructions once, and keeps them under the method's name. Each call becomes a small instruction that says: remember where we are, jump to ShowBanner's instructions, and when they finish, jump back. Three calls are three of those small instructions, not three copies of the body.

            The statements at the top of your file are really inside a method too: one the compiler writes for you, where every program starts. Lesson 1.18.3 shows it. When that method reaches its last statement, the program is over. That's why the methods underneath only ever run when something calls them.

            Lesson 1.6.3 said the debugger's Step into and Step out buttons were for methods of your own, and now you have one. When a program is paused on a line that calls a method, Step over runs the whole call in one go and stops at the next line, while Step into goes inside the method body so you can step through it line by line. Once you're inside, Step out runs the rest of the method and stops back where it was called.
            """,
        Examples =
        [
            new WorkedExample(
                "Write it once, call it twice",
                """
                ShowBanner();
                Console.WriteLine("You wake in a cold cell.");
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

                1. Line 1 calls ShowBanner. The program jumps into the method body and runs its three lines, printing the banner.
                2. At the method's closing brace, the program goes back to the line after the call, and prints `You wake in a cold cell.`
                3. Line 3 calls ShowBanner again, so the banner is printed a second time.
                4. There are no more statements at the top, so the program ends.

                Seven lines of output, from one copy of the banner.

                **Try this:** change the `=` signs in the method to `*`, and run it. Both banners change, because there's only one banner to change.
                """),
            new WorkedExample(
                "A method in a loop",
                """
                for (int round = 1; round <= 3; round++)
                {
                    Console.WriteLine($"Round {round}");
                    DrawDivider();
                }
                Console.WriteLine("The fight is over.");

                void DrawDivider()
                {
                    Console.WriteLine("~ ~ ~ ~ ~ ~ ~ ~");
                }
                """,
                """
                The loop goes round three times, and each iteration prints the round's number and then calls DrawDivider. So the divider is printed three times: once after `Round 1`, once after `Round 2` and once after `Round 3`.

                A call inside a loop runs on every iteration, just like any other statement in the block. The method body is still written only once.

                **Try this:** make the loop go round five times. Then change the divider to `- - - -`, and watch all five change.
                """),
            new WorkedExample(
                "Code that reads like a plan",
                """
                ShowTitle();
                ShowMenu();

                void ShowTitle()
                {
                    Console.WriteLine("THE SLEEPING FOX");
                    Console.WriteLine("An inn with a warm fire.");
                }

                void ShowMenu()
                {
                    Console.WriteLine("1. Rent a room");
                    Console.WriteLine("2. Buy a meal");
                    Console.WriteLine("3. Leave");
                }
                """,
                """
                The top of this program is just two calls: show the title, then show the menu. You can tell what the program does without reading a single WriteLine.

                The details live in the methods underneath, each with one job. If the menu needs a fourth option, you know exactly where to look.

                **Try this:** swap the two calls at the top. The menu now comes before the title, even though the methods themselves haven't moved: the calls decide the order, not where the methods are written.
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
                ["A, B and C, each on its own line", "A and C, then B", "Only A and C", "B, then A and C"],
                0,
                "The call on line 2 jumps into SayB, prints B, and comes back to line 3. Where a method is written doesn't decide when it runs: the call does."),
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
                ["Start, then End", "Start, Danger!, then End", "Start, End, then Danger!", "Nothing: a method nobody calls is an error"],
                0,
                "Writing a method doesn't run it, and nothing calls Warn, so its body never runs. The compiler warns you about it with CS8321, but a warning doesn't stop the program."),
            new PredictQuestion(
                """
                for (int i = 1; i <= 3; i++)
                {
                    Cheer();
                }

                void Cheer()
                {
                    Console.WriteLine("Huzzah!");
                }
                """,
                "How many times is Huzzah! printed?",
                ["Three", "Once", "Four", "None"],
                0,
                "The loop goes round three times, and each iteration calls Cheer once."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Call it again",
                Prompt = """
                    This program shows the banner once. Add one line, a second call to `ShowBanner`, so the banner appears again after the story line:

                    ```text
                    =================
                        EMBERFALL
                    =================
                    You wake in a cold cell.
                    =================
                        EMBERFALL
                    =================
                    ```
                    """,
                StarterCode = """
                    ShowBanner();
                    Console.WriteLine("You wake in a cold cell.");

                    void ShowBanner()
                    {
                        Console.WriteLine("=================");
                        Console.WriteLine("    EMBERFALL");
                        Console.WriteLine("=================");
                    }
                    """,
                ExpectedOutput = "=================\n    EMBERFALL\n=================\nYou wake in a cold cell.\n=================\n    EMBERFALL\n=================",
                Hint = "A call is the method's name, brackets and a semicolon. Put it on the line after the WriteLine, above the method.",
                Solution = """
                    ShowBanner();
                    Console.WriteLine("You wake in a cold cell.");
                    ShowBanner();

                    void ShowBanner()
                    {
                        Console.WriteLine("=================");
                        Console.WriteLine("    EMBERFALL");
                        Console.WriteLine("=================");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Your first method",
                Prompt = """
                    Write a method called `ShowTitle` that prints `THE SLEEPING FOX`, and call it once at the top of the file:

                    ```text
                    THE SLEEPING FOX
                    ```
                    """,
                ExpectedOutput = "THE SLEEPING FOX",
                MustContain = ["void ShowTitle()", "ShowTitle();"],
                Hint = "The call goes at the top. The method goes underneath: void, the name, empty brackets, then a block with the WriteLine inside.",
                Solution = """
                    ShowTitle();

                    void ShowTitle()
                    {
                        Console.WriteLine("THE SLEEPING FOX");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A divider",
                Prompt = """
                    Write a method called `DrawDivider` that prints `-~-~-~-~-~-~-`. Then print these three lines of a journey, calling DrawDivider between them:

                    ```text
                    Morning. You leave the inn.
                    -~-~-~-~-~-~-
                    Noon. You reach the old bridge.
                    -~-~-~-~-~-~-
                    Night. You make camp.
                    ```
                    """,
                ExpectedOutput = "Morning. You leave the inn.\n-~-~-~-~-~-~-\nNoon. You reach the old bridge.\n-~-~-~-~-~-~-\nNight. You make camp.",
                MustContain = ["void DrawDivider()", "DrawDivider();"],
                Hint = "Three WriteLine statements for the journey, with a DrawDivider(); call between each pair. The method holds the only WriteLine for the divider.",
                Solution = """
                    Console.WriteLine("Morning. You leave the inn.");
                    DrawDivider();
                    Console.WriteLine("Noon. You reach the old bridge.");
                    DrawDivider();
                    Console.WriteLine("Night. You make camp.");

                    void DrawDivider()
                    {
                        Console.WriteLine("-~-~-~-~-~-~-");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Fix the call",
                Prompt = """
                    This program won't run. Sharpen reports **CS0103**: The name 'showMap' does not exist in the current context. Fix it so it prints:

                    ```text
                    You unroll the old map.
                      N
                    W + E
                      S
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("You unroll the old map.");
                    showMap();

                    void ShowMap()
                    {
                        Console.WriteLine("  N");
                        Console.WriteLine("W + E");
                        Console.WriteLine("  S");
                    }
                    """,
                ExpectedOutput = "You unroll the old map.\n  N\nW + E\n  S",
                Hint = "C# is case-sensitive. Compare the call with the method's name, letter by letter.",
                Solution = """
                    Console.WriteLine("You unroll the old map.");
                    ShowMap();

                    void ShowMap()
                    {
                        Console.WriteLine("  N");
                        Console.WriteLine("W + E");
                        Console.WriteLine("  S");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the herald",
                Prompt = """
                    Without looking back, write a method called `Announce` that prints two lines: `Hear ye, hear ye!` and `The market opens at dawn.` Call it, print `The crowd murmurs.`, then call it again:

                    ```text
                    Hear ye, hear ye!
                    The market opens at dawn.
                    The crowd murmurs.
                    Hear ye, hear ye!
                    The market opens at dawn.
                    ```
                    """,
                ExpectedOutput = "Hear ye, hear ye!\nThe market opens at dawn.\nThe crowd murmurs.\nHear ye, hear ye!\nThe market opens at dawn.",
                MustContain = ["void Announce()"],
                Hint = "Statements at the top: a call, a WriteLine, a call. The method at the bottom: void Announce(), then a block with two WriteLine statements.",
                Solution = """
                    Announce();
                    Console.WriteLine("The crowd murmurs.");
                    Announce();

                    void Announce()
                    {
                        Console.WriteLine("Hear ye, hear ye!");
                        Console.WriteLine("The market opens at dawn.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Knock, knock",
                Prompt = """
                    Write a method called `Knock` that prints `Knock!`. Call it from a for loop that goes round 3 times, then print `The door opens.`:

                    ```text
                    Knock!
                    Knock!
                    Knock!
                    The door opens.
                    ```
                    """,
                ExpectedOutput = "Knock!\nKnock!\nKnock!\nThe door opens.",
                MustContain = ["for (", "Knock();"],
                Hint = "The loop's block holds just one statement: the call. The last line goes after the loop.",
                Solution = """
                    for (int i = 1; i <= 3; i++)
                    {
                        Knock();
                    }
                    Console.WriteLine("The door opens.");

                    void Knock()
                    {
                        Console.WriteLine("Knock!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Reads like the plan",
                Prompt = """
                    Write three methods, each printing one line: `DescribeRoom` prints `You stand in a damp cave.`, `DescribeEnemy` prints `A goblin blocks the tunnel.` and `ShowChoices` prints `Fight, talk or run?`. At the top of the file, call them in that order, so the top of your program reads like the plan:

                    ```text
                    You stand in a damp cave.
                    A goblin blocks the tunnel.
                    Fight, talk or run?
                    ```
                    """,
                ExpectedOutput = "You stand in a damp cave.\nA goblin blocks the tunnel.\nFight, talk or run?",
                MustContain = ["void DescribeRoom()", "void DescribeEnemy()", "void ShowChoices()"],
                Hint = "Three calls at the top, then three methods at the bottom, each with a blank line before it.",
                Solution = """
                    DescribeRoom();
                    DescribeEnemy();
                    ShowChoices();

                    void DescribeRoom()
                    {
                        Console.WriteLine("You stand in a damp cave.");
                    }

                    void DescribeEnemy()
                    {
                        Console.WriteLine("A goblin blocks the tunnel.");
                    }

                    void ShowChoices()
                    {
                        Console.WriteLine("Fight, talk or run?");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The start screen",
                Prompt = """
                    Write two methods: `ShowTitle`, which prints the title between two lines of 15 `=` signs, and `ShowMenu`, which prints the two options. Your program calls ShowTitle, then ShowMenu, then reads the player's choice. `1` prints `A new adventure begins.`, and anything else prints `Farewell, traveller.`

                    The check types `1`, so the output should be:

                    ```text
                    ===============
                       EMBERFALL
                    ===============
                    1. New game
                    2. Quit
                    A new adventure begins.
                    ```
                    """,
                Input = ["1"],
                ExpectedOutput = "===============\n   EMBERFALL\n===============\n1. New game\n2. Quit\nA new adventure begins.",
                MustContain = ["void ShowTitle()", "void ShowMenu()"],
                Hint = "At the top: the two calls, then ReadLine and an if statement with an else. At the bottom: the two methods. The title line has three spaces before EMBERFALL.",
                Solution = """
                    ShowTitle();
                    ShowMenu();
                    string choice = Console.ReadLine() ?? "";
                    if (choice == "1")
                    {
                        Console.WriteLine("A new adventure begins.");
                    }
                    else
                    {
                        Console.WriteLine("Farewell, traveller.");
                    }

                    void ShowTitle()
                    {
                        Console.WriteLine("===============");
                        Console.WriteLine("   EMBERFALL");
                        Console.WriteLine("===============");
                    }

                    void ShowMenu()
                    {
                        Console.WriteLine("1. New game");
                        Console.WriteLine("2. Quit");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.2.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0201**: Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement. Fix it so it prints:

                    ```text
                    The tavern door swings open.
                    *** THE RUSTY TANKARD ***
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("The tavern door swings open.");
                    ShowSign;

                    void ShowSign()
                    {
                        Console.WriteLine("*** THE RUSTY TANKARD ***");
                    }
                    """,
                ExpectedOutput = "The tavern door swings open.\n*** THE RUSTY TANKARD ***",
                Hint = "A method's name on its own isn't a call, so line 2 does nothing. What does a call need after the name?",
                Solution = """
                    Console.WriteLine("The tavern door swings open.");
                    ShowSign();

                    void ShowSign()
                    {
                        Console.WriteLine("*** THE RUSTY TANKARD ***");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.2.d2",
                Prompt = """
                    A warning should appear between these two lines, but it never does. Sharpen shows warning **CS8321**: The local function 'Warn' is declared but never used. Fix it so it prints:

                    ```text
                    You step into the crypt.
                    The floor creaks under your feet!
                    You reach the far door.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("You step into the crypt.");
                    Console.WriteLine("You reach the far door.");

                    void Warn()
                    {
                        Console.WriteLine("The floor creaks under your feet!");
                    }
                    """,
                ExpectedOutput = "You step into the crypt.\nThe floor creaks under your feet!\nYou reach the far door.",
                Hint = "Writing a method doesn't run it. Where should a call to Warn go?",
                Solution = """
                    Console.WriteLine("You step into the crypt.");
                    Warn();
                    Console.WriteLine("You reach the far door.");

                    void Warn()
                    {
                        Console.WriteLine("The floor creaks under your feet!");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a method body?",
                null,
                ["The block of code inside a method, which runs each time it's called", "The line that calls the method", "The method's name and brackets", "Every statement at the top of the file"],
                0,
                "The method body is the block between the method's braces. It runs, from top to bottom, every time the method is called."),
            new QuizQuestion(
                "What does void mean in void ShowMap()?",
                null,
                ["The method doesn't hand a value back: it just does its job", "The method is empty", "The method can't be called", "The method needs no brackets"],
                0,
                "void says the method hands nothing back, like WriteLine. Lesson 1.7.5 shows methods that do hand a value back."),
            new QuizQuestion(
                "How many lines does this print?",
                """
                Greet();
                Greet();

                void Greet()
                {
                    Console.WriteLine("Hello!");
                }
                """,
                ["Two", "One", "Three", "None"],
                0,
                "Each call runs the body once, and there are two calls. Writing the method at the bottom doesn't run it again."),
            new QuizQuestion(
                "The method is void ShowMap(). What happens if you call it with showMap(); ?",
                null,
                ["Error CS0103: the name showMap doesn't exist", "It works: capitals don't matter in names", "It works, with warning CS8321", "The program runs but prints nothing"],
                0,
                "C# is case-sensitive, so showMap and ShowMap are different names, and there's no method called showMap."),
            new QuizQuestion(
                "Where does this course put the methods you write?",
                null,
                ["At the bottom of the file, after the statements", "At the top of the file, before any statements", "Inside the loop that calls them", "In a separate file"],
                0,
                "Statements go at the top, methods at the bottom. A call can still come before the method, because C# finds the method wherever it's written."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.2.c1", "How do you write a method called ShowBanner that prints a banner?", "void ShowBanner(), then a block holding the WriteLine statements. Call it with ShowBanner();."),
            new RecapCard("1.7.2.c2", "What is a method body?", "The block between the method's braces. It runs every time the method is called."),
            new RecapCard("1.7.2.c3", "Does writing a method run it?", "No. Only a call runs it, once for every call."),
            new RecapCard("1.7.2.c4", "What does void mean before a method's name?", "That the method doesn't hand a value back: it just does its job."),
        ],
    };

    private static LessonContent Parameters() => new()
    {
        LessonId = "1.7.3",
        Concept = """
            A method with empty brackets does exactly the same thing every time. Often that's not enough: a greeting should greet whoever has just walked in, and a health bar should show the health the hero has right now. For that, the method needs information, and you hand it over in the brackets.

            A **parameter** is a variable written in a method's brackets. It receives a value each time the method is called. The value you put in the brackets of the call is the **argument**: it's what goes into the parameter.

            Think of a name badge with a blank line on it. Every badge is printed the same way: that's the method. The blank line is the parameter, and the name written on it is the argument, different for each guest.

            **One method, many names:**

            ```
            Greet("Ayla");
            Greet("Bram");

            void Greet(string name)
            {
                Console.WriteLine($"Welcome to the Sleeping Fox, {name}!");
            }
            ```

            ```text
            Welcome to the Sleeping Fox, Ayla!
            Welcome to the Sleeping Fox, Bram!
            ```

            **Piece by piece:**

            - `string name` in the method's brackets declares the parameter: a type, then a name, just like declaring a variable, but without a semicolon. Its value comes from the call.
            - Inside the method body, `name` is a variable like any other. You can print it, put it in `$"..."` or compare it.
            - `Greet("Ayla")` calls the method with the argument `"Ayla"`. Before the body runs, that value goes into `name`.
            - The second call does the same with `"Bram"`. Each call gets its own value.

            **Any value of the right type will do.** An argument can be a value written in the code, a variable or a whole sum: `ShowGold(40)`, `ShowGold(gold)` and `ShowGold(gold + 25)` all work. The argument is worked out first, and its value is what goes into the parameter. Only the type has to fit: a string parameter needs text, and an int parameter needs a whole number.

            The names don't need to match, either. `Greet(companion)` puts whatever is in the variable `companion` into the parameter `name`.

            **The rules:**

            1. A parameter is a type and a name, in the method's brackets.
            2. Every call must give the method an argument for it.
            3. The argument's type must fit the parameter's type.
            4. Inside the method, the parameter works like a variable that already has a value.

            **Common mistakes:**

            - Leaving the argument out. `Greet();` is **CS7036**, whose message starts: There is no argument given that corresponds to the required parameter 'name'. "Required" means every call must give it.
            - An argument of the wrong type. If the parameter is `int health`, then `ShowHealth("25")` is **CS1503**: Argument 1: cannot convert from 'string' to 'int'. The quotes make `"25"` text, not a number. Write `ShowHealth(25)`.
            """,
        UnderTheHood = """
            When a call runs, C# first works out the argument's value. Then it makes the parameter, as a brand new variable, and puts a copy of that value in it. Only then does the method body start.

            The parameter is made fresh on every call. That's why the second call to Greet knows nothing about Ayla: the `name` that held "Ayla" was finished with as soon as the first call ended. Lesson 1.7.7 looks at this more closely.

            Because only the value is handed over, the argument's name means nothing to the method. Inside Greet, the value is always called `name`, whether the caller wrote `"Ayla"`, `companion` or `hero`. That's what lets one method serve every caller: it knows the value, but never where it came from.
            """,
        Examples =
        [
            new WorkedExample(
                "One method, many guests",
                """
                Greet("Ayla");
                Greet("Bram");
                string companion = "Wren";
                Greet(companion);

                void Greet(string name)
                {
                    Console.WriteLine($"Welcome to the Sleeping Fox, {name}!");
                }
                """,
                """
                This prints three welcomes: to Ayla, to Bram and to Wren.

                The first two calls hand over a value written in the code. The third hands over a variable: C# looks inside `companion`, finds `"Wren"`, and that's the value that goes into `name`. The method can't tell the difference.

                **Try this:** add a fourth guest, and change the welcome to `Good evening, {name}.`. One change in the method changes every greeting.
                """),
            new WorkedExample(
                "Numbers in, bars out",
                """
                DrawHealth(10);
                DrawHealth(6);
                DrawHealth(0);

                void DrawHealth(int health)
                {
                    Console.Write("Health [");
                    for (int i = 1; i <= 10; i++)
                    {
                        if (i <= health)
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
                """,
                """
                This draws three bars: `Health [##########]`, `Health [######----]` and `Health [----------]`.

                The method's parameter is a whole number, `int health`. Inside, the for loop from unit 1.5 draws 10 characters: `#` while `i` is no more than `health`, and `-` after that.

                The drawing code is written once, but it draws a different bar for each argument.

                **Try this:** add `DrawHealth(3);`. Then try `DrawHealth("3");` to see **CS1503**, and change it back.
                """),
            new WorkedExample(
                "The argument is worked out first",
                """
                int gold = 40;
                ShowGold(gold);
                ShowGold(gold + 25);
                ShowGold(gold * 2);

                void ShowGold(int amount)
                {
                    Console.WriteLine($"Purse: {amount} gold");
                }
                """,
                """
                This prints `Purse: 40 gold`, `Purse: 65 gold` and `Purse: 80 gold`.

                For each call, C# works out the argument first: `gold`, then `gold + 25`, then `gold * 2`. The method only ever sees the finished number in `amount`. It doesn't know a sum was involved.

                **Try this:** add `ShowGold(int.Parse("7"));`. The call to int.Parse hands back 7, and that becomes the argument.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Shout("run");
                Shout("hide");

                void Shout(string word)
                {
                    Console.WriteLine(word.ToUpper() + "!");
                }
                """,
                "What does this print?",
                ["RUN! then HIDE!", "word! twice", "run! then hide!", "RUN!, and then an error"],
                0,
                "Each call puts a different value into word, and the method prints it in capitals with a ! on the end."),
            new PredictQuestion(
                """
                int arrows = 5;
                ShowArrows(arrows - 2);

                void ShowArrows(int count)
                {
                    Console.WriteLine($"Arrows: {count}");
                }
                """,
                "What does this print?",
                ["Arrows: 3", "Arrows: 5", "Arrows: arrows - 2", "Arrows: count"],
                0,
                "The argument arrows - 2 is worked out first, to 3, and that value goes into count."),
            new PredictQuestion(
                """
                Heal("10");

                void Heal(int amount)
                {
                    Console.WriteLine($"You heal {amount} health.");
                }
                """,
                "What happens when you run this?",
                ["Error CS1503: the argument is text, but the parameter needs an int", "It prints You heal 10 health.", "Error CS7036: the argument is missing", "It prints You heal amount health."],
                0,
                "\"10\" in quotes is a string. The parameter is an int, and C# won't turn text into a number for you, so the program doesn't run."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.3.e1",
                Tier = ExerciseTier.Core,
                Title = "One more guest",
                Prompt = """
                    This program welcomes Ayla. Add one call, so it welcomes Bram as well:

                    ```text
                    Welcome to the Sleeping Fox, Ayla!
                    Welcome to the Sleeping Fox, Bram!
                    ```
                    """,
                StarterCode = """
                    Greet("Ayla");

                    void Greet(string name)
                    {
                        Console.WriteLine($"Welcome to the Sleeping Fox, {name}!");
                    }
                    """,
                ExpectedOutput = "Welcome to the Sleeping Fox, Ayla!\nWelcome to the Sleeping Fox, Bram!",
                MustNotContain = ["Fox, Bram"],
                Hint = "Copy the shape of the first call, with a different argument in the brackets.",
                Solution = """
                    Greet("Ayla");
                    Greet("Bram");

                    void Greet(string name)
                    {
                        Console.WriteLine($"Welcome to the Sleeping Fox, {name}!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Introductions",
                Prompt = """
                    Write a method called `Introduce` with one string parameter, which prints `This is` followed by the name and `, a hero of Emberfall.`. Call it for Ayla and then for Cole:

                    ```text
                    This is Ayla, a hero of Emberfall.
                    This is Cole, a hero of Emberfall.
                    ```
                    """,
                ExpectedOutput = "This is Ayla, a hero of Emberfall.\nThis is Cole, a hero of Emberfall.",
                MustContain = ["Introduce(string "],
                MustNotContain = ["Ayla,", "Cole,"],
                Hint = "void Introduce(string name), with a WriteLine that puts {name} inside $\"...\". Then two calls at the top, each with a name in quotes.",
                Solution = """
                    Introduce("Ayla");
                    Introduce("Cole");

                    void Introduce(string name)
                    {
                        Console.WriteLine($"This is {name}, a hero of Emberfall.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Arrows left",
                Prompt = """
                    Write a method called `ShowArrows` with one int parameter, which prints how many arrows are left. Call it with 12, then with 7:

                    ```text
                    Arrows left: 12
                    Arrows left: 7
                    ```
                    """,
                ExpectedOutput = "Arrows left: 12\nArrows left: 7",
                MustContain = ["ShowArrows(int "],
                MustNotContain = ["left: 12", "left: 7"],
                Hint = "The parameter's type is int, so the arguments are numbers with no quotes: ShowArrows(12);.",
                Solution = """
                    ShowArrows(12);
                    ShowArrows(7);

                    void ShowArrows(int count)
                    {
                        Console.WriteLine($"Arrows left: {count}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The missing argument",
                Prompt = """
                    This program won't run. Sharpen reports **CS7036**: the call has no argument for the parameter `name`. The stranger's name is Wren. Fix the call so it prints:

                    ```text
                    A stranger steps out of the rain.
                    Welcome, Wren!
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("A stranger steps out of the rain.");
                    Greet();

                    void Greet(string name)
                    {
                        Console.WriteLine($"Welcome, {name}!");
                    }
                    """,
                ExpectedOutput = "A stranger steps out of the rain.\nWelcome, Wren!",
                MustNotContain = ["Welcome, Wren"],
                Hint = "The method needs a name to do its job. Put it in the brackets of the call, in quotes.",
                Solution = """
                    Console.WriteLine("A stranger steps out of the rain.");
                    Greet("Wren");

                    void Greet(string name)
                    {
                        Console.WriteLine($"Welcome, {name}!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the shopkeeper",
                Prompt = """
                    Without looking back, write a method called `Offer` with one string parameter, which prints `Fine`, the item and `for sale!`. Call it three times:

                    ```text
                    Fine swords for sale!
                    Fine shields for sale!
                    Fine potions for sale!
                    ```
                    """,
                ExpectedOutput = "Fine swords for sale!\nFine shields for sale!\nFine potions for sale!",
                MustContain = ["Offer(string "],
                MustNotContain = ["Fine swords", "Fine shields", "Fine potions"],
                Hint = "The parameter goes in the method's brackets as a type and a name. The calls pass \"swords\", \"shields\" and \"potions\".",
                Solution = """
                    Offer("swords");
                    Offer("shields");
                    Offer("potions");

                    void Offer(string item)
                    {
                        Console.WriteLine($"Fine {item} for sale!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Typed in, handed over",
                Prompt = """
                    Write a method called `Welcome` with one string parameter, which prints two lines: `Welcome,` and the name, then `Mind the dragon,` and the name. Your program asks `Who goes there?`, reads the answer and passes it to Welcome. The check types `Ayla`, so the output should be:

                    ```text
                    Who goes there?
                    Welcome, Ayla.
                    Mind the dragon, Ayla.
                    ```
                    """,
                Input = ["Ayla"],
                ExpectedOutput = "Who goes there?\nWelcome, Ayla.\nMind the dragon, Ayla.",
                MustContain = ["Welcome(string "],
                MustNotContain = ["Ayla"],
                Hint = "Read the answer into a variable, then pass that variable as the argument: Welcome(name);.",
                Solution = """
                    Console.WriteLine("Who goes there?");
                    string name = Console.ReadLine() ?? "";
                    Welcome(name);

                    void Welcome(string visitor)
                    {
                        Console.WriteLine($"Welcome, {visitor}.");
                        Console.WriteLine($"Mind the dragon, {visitor}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Bars of any length",
                Prompt = """
                    Write a method called `DrawBar` with one int parameter, which prints a `[`, then that many `#` signs, then a `]`. Use a for loop to draw the `#` signs. Call it with 3, 7 and 0:

                    ```text
                    [###]
                    [#######]
                    []
                    ```
                    """,
                ExpectedOutput = "[###]\n[#######]\n[]",
                MustContain = ["for (", "DrawBar(int "],
                MustNotContain = ["##"],
                Hint = "Write the [ with Write, loop from 1 up to the parameter writing one # each time, then finish the line with WriteLine(\"]\"). With 0, the loop never runs.",
                Solution = """
                    DrawBar(3);
                    DrawBar(7);
                    DrawBar(0);

                    void DrawBar(int filled)
                    {
                        Console.Write("[");
                        for (int i = 1; i <= filled; i++)
                        {
                            Console.Write("#");
                        }
                        Console.WriteLine("]");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Damage report",
                Prompt = """
                    Write a method called `DescribeHit` with one int parameter, the damage. Under 5 is `A graze`, under 10 is `A solid hit`, and anything more is `A crushing blow`:

                    ```text
                    A graze: 3 damage.
                    A solid hit: 8 damage.
                    A crushing blow: 13 damage!
                    ```

                    Call it from a for loop whose counter starts at 3 and goes up by 5 while it's no more than 13, passing the counter as the argument.
                    """,
                ExpectedOutput = "A graze: 3 damage.\nA solid hit: 8 damage.\nA crushing blow: 13 damage!",
                MustContain = ["for (", "DescribeHit("],
                MustNotContain = ["3 damage", "8 damage", "13 damage"],
                Hint = "Inside the method, an if, else if, else chain picks the message, and each one prints {damage}. The loop's last part is hit += 5.",
                Solution = """
                    for (int hit = 3; hit <= 13; hit += 5)
                    {
                        DescribeHit(hit);
                    }

                    void DescribeHit(int damage)
                    {
                        if (damage < 5)
                        {
                            Console.WriteLine($"A graze: {damage} damage.");
                        }
                        else if (damage < 10)
                        {
                            Console.WriteLine($"A solid hit: {damage} damage.");
                        }
                        else
                        {
                            Console.WriteLine($"A crushing blow: {damage} damage!");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.3.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS1503**: Argument 1: cannot convert from 'string' to 'int'. Fix it so it prints:

                    ```text
                    Health: 30
                    A goblin's arrow hits you.
                    Health: 25
                    ```
                    """,
                BrokenCode = """
                    ShowHealth(30);
                    Console.WriteLine("A goblin's arrow hits you.");
                    ShowHealth("25");

                    void ShowHealth(int health)
                    {
                        Console.WriteLine($"Health: {health}");
                    }
                    """,
                ExpectedOutput = "Health: 30\nA goblin's arrow hits you.\nHealth: 25",
                Hint = "The parameter is an int, so the argument must be a whole number. What do the quotes around 25 make it?",
                Solution = """
                    ShowHealth(30);
                    Console.WriteLine("A goblin's arrow hits you.");
                    ShowHealth(25);

                    void ShowHealth(int health)
                    {
                        Console.WriteLine($"Health: {health}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In void Greet(string name), what is name?",
                null,
                ["A parameter: a variable that receives a value when the method is called", "An argument", "The text the method prints", "The method's name"],
                0,
                "A parameter is written in the method's brackets, with a type and a name. Each call puts a value into it."),
            new QuizQuestion(
                "In Greet(\"Ayla\");, what is \"Ayla\"?",
                null,
                ["The argument: the value handed to the method", "The parameter", "The method body", "The method's name"],
                0,
                "The argument is the value in the brackets of the call. It goes into the method's parameter."),
            new QuizQuestion(
                "What does this print?",
                """
                string hero = "Cole";
                Greet(hero);

                void Greet(string name)
                {
                    Console.WriteLine($"Hello, {name}!");
                }
                """,
                ["Hello, Cole!", "Hello, hero!", "Hello, name!", "Nothing: hero and name must have the same name"],
                0,
                "The value in hero, \"Cole\", is handed over and goes into name. The two names don't need to match."),
            new QuizQuestion(
                "The method is void ShowHealth(int health). Which call works?",
                null,
                ["ShowHealth(20 + 5);", "ShowHealth(\"25\");", "ShowHealth();", "ShowHealth(int 25);"],
                0,
                "20 + 5 is worked out to the whole number 25, which fits an int parameter. Text in quotes is CS1503, no argument is CS7036, and a call never repeats the type."),
            new QuizQuestion(
                "What does CS7036 mean?",
                null,
                ["A call doesn't give an argument for one of the method's parameters", "The method's name is misspelled", "An argument has the wrong type", "The method is never called"],
                0,
                "Every parameter needs an argument. CS7036 names the parameter the call left out."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.3.c1", "What is a parameter?", "A variable in a method's brackets, like string name, that receives a value each time the method is called."),
            new RecapCard("1.7.3.c2", "What is an argument?", "The value you give a method in the brackets of a call, like \"Ayla\" in Greet(\"Ayla\")."),
            new RecapCard("1.7.3.c3", "Does an argument's variable have to have the same name as the parameter?", "No. Only the value is handed over, so only its type has to fit."),
        ],
    };

    private static LessonContent MoreThanOneParameter() => new()
    {
        LessonId = "1.7.4",
        Concept = """
            A method can have as many parameters as it needs. You list them in the brackets with commas between them, and every call gives an argument for each one, in the same order.

            Think of the message for a hit in a fight: who attacks, what they hit and how hard. That's three pieces of information, so the method that prints it needs three parameters. It's like the address on a parcel: name, street and town, always in that order, because that's the order the post office reads them in.

            **A method with three parameters:**

            ```
            ShowHit("Ayla", "wolf", 7);
            ShowHit("Bram", "goblin", 12);

            void ShowHit(string attacker, string target, int damage)
            {
                Console.WriteLine($"{attacker} hits the {target} for {damage} damage.");
            }
            ```

            ```text
            Ayla hits the wolf for 7 damage.
            Bram hits the goblin for 12 damage.
            ```

            **Piece by piece:**

            - The parameters are listed in the method's brackets with commas between them. Each one has its own type and name: two strings and an int here.
            - The call lists its arguments with commas between them too.
            - The first argument goes into the first parameter, the second into the second, and so on: `"Ayla"` into `attacker`, `"wolf"` into `target` and `7` into `damage`.

            **Order is everything.** Arguments are matched to parameters by position, never by name. Swap two arguments of different types, as in `ShowHit("Ayla", 7, "wolf")`, and the compiler stops you with **CS1503**, because 7 can't go into the string parameter `target`. But swap two of the same type, as in `ShowHit("wolf", "Ayla", 7)`, and the program runs: it just prints `wolf hits the Ayla for 7 damage.` The compiler can't know you meant it the other way round, so that mistake is a bug you have to spot yourself.

            **Each parameter needs its own type.** Even when two parameters have the same type, write it twice: `(int might, int bonus)`, never `(int might, bonus)`.

            **The rules:**

            1. Separate parameters with commas, each with its own type and name.
            2. Give one argument for every parameter, in the same order.
            3. Each argument must fit the type of the parameter in its position.

            **Common mistakes:**

            - Too few arguments: **CS7036**, naming the first parameter that got nothing.
            - Too many arguments: **CS1501**: No overload for method 'ShowHit' takes 4 arguments. An overload is one version of a method, and lesson 1.13.2 shows how one name can have several. Here it just means that no version of ShowHit takes that many.
            - Arguments in the wrong order: **CS1503** when the types don't fit, and a quiet bug when they do.
            """,
        UnderTheHood = """
            C# works out the arguments from left to right, then puts each value into the parameter in the same position. In `ShowHit(name, enemy, roll + 2)`, it looks in `name`, then in `enemy`, then works out `roll + 2`, and only then starts the method body.

            The compiler checks every call against the method's parameters before the program runs: how many arguments there are, and whether each one fits the type in its position. That's why a call with the wrong number or types of arguments never gets as far as running. The one thing it can't check is what you meant, which is why a swap of two values of the same type gets through.

            How many parameters is too many? Past three or four, calls get hard to read: in `Attack("Ayla", "wolf", 7, 2, 1)`, what are the 2 and the 1? Lesson 1.7.10 shows how to label arguments so a call explains itself, and later units show ways to group values that belong together.
            """,
        Examples =
        [
            new WorkedExample(
                "Who hits whom",
                """
                ShowHit("Ayla", "wolf", 7);
                ShowHit("Bram", "goblin", 12);

                void ShowHit(string attacker, string target, int damage)
                {
                    Console.WriteLine($"{attacker} hits the {target} for {damage} damage.");
                }
                """,
                """
                This prints `Ayla hits the wolf for 7 damage.` and `Bram hits the goblin for 12 damage.`

                In each call, the three arguments go into the three parameters in order: a name, a target, a number. The method puts them together into one line.

                **Try this:** swap `"Ayla"` and `"wolf"` in the first call. The program still runs, but now the wolf hits Ayla's name: `wolf hits the Ayla for 7 damage.` Then swap `"wolf"` and `7` instead, and read the **CS1503** error.
                """),
            new WorkedExample(
                "A price from three pieces",
                """
                ShowPrice("rope", 3, 2);
                ShowPrice("torch", 5, 1);
                ShowPrice("healing potion", 2, 12);

                void ShowPrice(string item, int count, int each)
                {
                    Console.WriteLine($"{count} x {item} at {each} gold: {count * each} gold");
                }
                """,
                """
                This prints three lines of a shop's price list: `3 x rope at 2 gold: 6 gold`, `5 x torch at 1 gold: 5 gold` and `2 x healing potion at 12 gold: 24 gold`.

                Two of the parameters are ints, `count` and `each`, and the method multiplies them inside the braces of `$"..."`. The order matters here too: the second argument is how many, and the third is the price of one.

                **Try this:** add a line for 4 arrows at 1 gold each.
                """),
            new WorkedExample(
                "Values and variables together",
                """
                string scout = "Wren";
                int scoutLevel = 4;
                ShowCard(scout, scoutLevel, "ranger");
                ShowCard("Cole", scoutLevel + 2, "mage");

                void ShowCard(string name, int level, string role)
                {
                    Console.WriteLine($"{name}, level {level} {role}");
                }
                """,
                """
                This prints `Wren, level 4 ranger` and `Cole, level 6 mage`.

                Each argument can be a variable, a value written in the code or a sum. In the second call, `scoutLevel + 2` is worked out to 6 before the method starts.

                **Try this:** take the last argument out of one call, and read the **CS7036** error: it names `role`, the parameter that got nothing.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Describe("dragon", 3);

                void Describe(string monster, int heads)
                {
                    Console.WriteLine($"The {monster} has {heads} heads.");
                }
                """,
                "What does this print?",
                ["The dragon has 3 heads.", "The 3 has dragon heads.", "The monster has heads heads.", "Error: the arguments need names"],
                0,
                "\"dragon\" goes into the first parameter, monster, and 3 into the second, heads."),
            new PredictQuestion(
                """
                ShowDuel("Cole", "Ayla");

                void ShowDuel(string winner, string loser)
                {
                    Console.WriteLine($"{winner} beats {loser}.");
                }
                """,
                "Whoever wrote the call meant Ayla to win. What does it print?",
                ["Cole beats Ayla.", "Ayla beats Cole.", "Error CS1503", "winner beats loser."],
                0,
                "Arguments go in by position, so \"Cole\" goes into winner. Both are strings, so there's no error: just the wrong answer."),
            new PredictQuestion(
                """
                ShowSum(2, 3, 4);

                void ShowSum(int a, int b)
                {
                    Console.WriteLine(a + b);
                }
                """,
                "What happens when you run this?",
                ["Error CS1501: no version of ShowSum takes 3 arguments", "It prints 5, ignoring the 4", "It prints 9", "Error CS7036: an argument is missing"],
                0,
                "The method has two parameters and the call gives three arguments. The compiler checks the count before anything runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.4.e1",
                Tier = ExerciseTier.Core,
                Title = "A third hit",
                Prompt = """
                    Add a third call to `ShowHit`, so Wren hits a bandit for 9 damage:

                    ```text
                    Ayla hits the wolf for 7 damage.
                    Bram hits the goblin for 12 damage.
                    Wren hits the bandit for 9 damage.
                    ```
                    """,
                StarterCode = """
                    ShowHit("Ayla", "wolf", 7);
                    ShowHit("Bram", "goblin", 12);

                    void ShowHit(string attacker, string target, int damage)
                    {
                        Console.WriteLine($"{attacker} hits the {target} for {damage} damage.");
                    }
                    """,
                ExpectedOutput = "Ayla hits the wolf for 7 damage.\nBram hits the goblin for 12 damage.\nWren hits the bandit for 9 damage.",
                MustNotContain = ["Wren hits"],
                Hint = "Three arguments, in the order of the parameters: who, what, how much.",
                Solution = """
                    ShowHit("Ayla", "wolf", 7);
                    ShowHit("Bram", "goblin", 12);
                    ShowHit("Wren", "bandit", 9);

                    void ShowHit(string attacker, string target, int damage)
                    {
                        Console.WriteLine($"{attacker} hits the {target} for {damage} damage.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Two numbers",
                Prompt = """
                    Write a method called `ShowSum` with two int parameters, which prints a sum and its answer. Call it with 3 and 4, then with 10 and 25:

                    ```text
                    3 + 4 = 7
                    10 + 25 = 35
                    ```
                    """,
                ExpectedOutput = "3 + 4 = 7\n10 + 25 = 35",
                MustContain = ["ShowSum(int "],
                MustNotContain = ["= 7", "= 35"],
                Hint = "void ShowSum(int a, int b). Inside $\"...\", {a + b} works out the answer.",
                Solution = """
                    ShowSum(3, 4);
                    ShowSum(10, 25);

                    void ShowSum(int a, int b)
                    {
                        Console.WriteLine($"{a} + {b} = {a + b}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Name and role",
                Prompt = """
                    Write a method called `Introduce` with two string parameters, a name and a role. Call it for three heroes:

                    ```text
                    Ayla the ranger
                    Bram the warrior
                    Cole the mage
                    ```
                    """,
                ExpectedOutput = "Ayla the ranger\nBram the warrior\nCole the mage",
                MustContain = ["Introduce(string "],
                MustNotContain = ["Ayla the", "Bram the", "Cole the"],
                Hint = "Both parameters are strings, so each needs the word string in front of it. Keep the arguments in the same order as the parameters.",
                Solution = """
                    Introduce("Ayla", "ranger");
                    Introduce("Bram", "warrior");
                    Introduce("Cole", "mage");

                    void Introduce(string name, string role)
                    {
                        Console.WriteLine($"{name} the {role}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The wrong way round",
                Prompt = """
                    This program won't run: Sharpen reports **CS1503** on both calls. Fix the calls, not the method, so it prints:

                    ```text
                    dagger: 15 gold
                    shield: 40 gold
                    ```
                    """,
                StarterCode = """
                    Sell(15, "dagger");
                    Sell(40, "shield");

                    void Sell(string item, int price)
                    {
                        Console.WriteLine($"{item}: {price} gold");
                    }
                    """,
                ExpectedOutput = "dagger: 15 gold\nshield: 40 gold",
                MustContain = ["void Sell(string item, int price)"],
                Hint = "The method wants the item first and the price second. Which way round are the arguments?",
                Solution = """
                    Sell("dagger", 15);
                    Sell("shield", 40);

                    void Sell(string item, int price)
                    {
                        Console.WriteLine($"{item}: {price} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the hit line",
                Prompt = """
                    Without looking back, write a method called `ShowHit` with three parameters, the attacker, the target and the damage, and call it three times:

                    ```text
                    Ayla hits the wolf for 7 damage.
                    Bram hits the troll for 15 damage.
                    Wren hits the bat for 2 damage.
                    ```
                    """,
                ExpectedOutput = "Ayla hits the wolf for 7 damage.\nBram hits the troll for 15 damage.\nWren hits the bat for 2 damage.",
                MustContain = ["ShowHit(string "],
                MustNotContain = ["Ayla hits", "Bram hits", "Wren hits"],
                Hint = "Two string parameters and one int, with commas between them. The calls give their arguments in the same order.",
                Solution = """
                    ShowHit("Ayla", "wolf", 7);
                    ShowHit("Bram", "troll", 15);
                    ShowHit("Wren", "bat", 2);

                    void ShowHit(string attacker, string target, int damage)
                    {
                        Console.WriteLine($"{attacker} hits the {target} for {damage} damage.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A night at the inn",
                Prompt = """
                    Write a method called `Rest` with three parameters: the hero's name, the number of nights and the price of one night. It prints what the stay costs in total. Call it for Bram, 2 nights at 5 gold, and for Ayla, 3 nights at 4 gold:

                    ```text
                    Bram rests 2 nights for 10 gold.
                    Ayla rests 3 nights for 12 gold.
                    ```
                    """,
                ExpectedOutput = "Bram rests 2 nights for 10 gold.\nAyla rests 3 nights for 12 gold.",
                MustContain = ["Rest(string "],
                MustNotContain = ["10 gold", "12 gold"],
                Hint = "The total is the nights times the price of one night, worked out inside the braces of $\"...\".",
                Solution = """
                    Rest("Bram", 2, 5);
                    Rest("Ayla", 3, 4);

                    void Rest(string hero, int nights, int pricePerNight)
                    {
                        Console.WriteLine($"{hero} rests {nights} nights for {nights * pricePerNight} gold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A character card",
                Prompt = """
                    Write a method called `ShowCard` with two parameters, a name and a level, which prints a card between two borders, including the level the hero will reach next. Your program asks for both, turning the level into a number with `int.Parse`, and passes them to ShowCard. The check types `Ayla` and then `4`, so the output should be:

                    ```text
                    Hero's name?
                    Hero's level?
                    +-----------+
                    Name: Ayla
                    Level: 4
                    Next level: 5
                    +-----------+
                    ```
                    """,
                Input = ["Ayla", "4"],
                ExpectedOutput = "Hero's name?\nHero's level?\n+-----------+\nName: Ayla\nLevel: 4\nNext level: 5\n+-----------+",
                MustContain = ["int.Parse(", "ShowCard(string "],
                MustNotContain = ["Ayla", "Level: 4"],
                Hint = "Read the name, then read the level's text and parse it. ShowCard(string name, int level) prints five lines, with {level + 1} for the next level.",
                Solution = """
                    Console.WriteLine("Hero's name?");
                    string heroName = Console.ReadLine() ?? "";
                    Console.WriteLine("Hero's level?");
                    int heroLevel = int.Parse(Console.ReadLine() ?? "");
                    ShowCard(heroName, heroLevel);

                    void ShowCard(string name, int level)
                    {
                        Console.WriteLine("+-----------+");
                        Console.WriteLine($"Name: {name}");
                        Console.WriteLine($"Level: {level}");
                        Console.WriteLine($"Next level: {level + 1}");
                        Console.WriteLine("+-----------+");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Health at every level",
                Prompt = """
                    In Emberfall, a hero's health is 50, plus 14 for every level, plus 10 for every point of vigour. Write a method called `ShowHealthAtLevel` with two int parameters, the level and the vigour, which prints the health at that level. Call it from a for loop for levels 1 to 5, with a vigour of 3:

                    ```text
                    Level 1: 94 health
                    Level 2: 108 health
                    Level 3: 122 health
                    Level 4: 136 health
                    Level 5: 150 health
                    ```
                    """,
                ExpectedOutput = "Level 1: 94 health\nLevel 2: 108 health\nLevel 3: 122 health\nLevel 4: 136 health\nLevel 5: 150 health",
                MustContain = ["for (", "ShowHealthAtLevel("],
                MustNotContain = ["94", "150"],
                Hint = "The health is 50 + level * 14 + vigour * 10. The loop's counter is the first argument, and 3 is the second.",
                Solution = """
                    for (int level = 1; level <= 5; level++)
                    {
                        ShowHealthAtLevel(level, 3);
                    }

                    void ShowHealthAtLevel(int level, int vigour)
                    {
                        Console.WriteLine($"Level {level}: {50 + level * 14 + vigour * 10} health");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.4.d1",
                Prompt = """
                    Ayla won this duel against Cole, but the program says Cole won. There's no error: it runs and prints the wrong thing. Fix the call, not the method, so it prints:

                    ```text
                    Ayla beats Cole in the duel.
                    ```
                    """,
                BrokenCode = """
                    ShowDuel("Cole", "Ayla");

                    void ShowDuel(string winner, string loser)
                    {
                        Console.WriteLine($"{winner} beats {loser} in the duel.");
                    }
                    """,
                ExpectedOutput = "Ayla beats Cole in the duel.",
                Hint = "Arguments go into parameters by position. Which parameter comes first, and who should go in it?",
                Solution = """
                    ShowDuel("Ayla", "Cole");

                    void ShowDuel(string winner, string loser)
                    {
                        Console.WriteLine($"{winner} beats {loser} in the duel.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.4.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS1501**: No overload for method 'ShowHit' takes 4 arguments. Ayla's arrow did 7 damage, and the 2 is left over from an old version. Fix it so it prints:

                    ```text
                    Ayla hits the wolf for 7 damage.
                    ```
                    """,
                BrokenCode = """
                    ShowHit("Ayla", "wolf", 7, 2);

                    void ShowHit(string attacker, string target, int damage)
                    {
                        Console.WriteLine($"{attacker} hits the {target} for {damage} damage.");
                    }
                    """,
                ExpectedOutput = "Ayla hits the wolf for 7 damage.",
                Hint = "Count the method's parameters, then count the call's arguments.",
                Solution = """
                    ShowHit("Ayla", "wolf", 7);

                    void ShowHit(string attacker, string target, int damage)
                    {
                        Console.WriteLine($"{attacker} hits the {target} for {damage} damage.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How are arguments matched to parameters?",
                null,
                ["By position: the first argument goes into the first parameter, and so on", "By name: each argument finds the parameter with the same name", "By type: C# sorts them out, whatever the order", "Alphabetically, by the parameters' names"],
                0,
                "Position is all that counts. The names of the arguments' variables don't matter, and C# never reorders them."),
            new QuizQuestion(
                "Which method is written correctly?",
                null,
                ["void Trade(string item, int price)", "void Trade(string item, price)", "void Trade(string item; int price)", "void Trade(item string, price int)"],
                0,
                "Parameters are separated by commas, and each has its own type, written before its name."),
            new QuizQuestion(
                "The method is void ShowDuel(string winner, string loser), and Ayla really won. What does ShowDuel(\"Cole\", \"Ayla\"); do?",
                null,
                ["It runs, and wrongly says Cole won", "Error CS1503", "Error CS1501", "C# notices and swaps them"],
                0,
                "Both arguments are strings, so they fit either parameter. The compiler can't know which you meant, so the bug gets through."),
            new QuizQuestion(
                "What does CS1501 mean in a call like ShowHit(\"Ayla\", \"wolf\", 7, 2)?",
                null,
                ["The call gives more arguments than the method has parameters", "An argument is missing", "An argument has the wrong type", "The method's name is misspelled"],
                0,
                "No version of ShowHit takes four arguments. Too few would be CS7036, and a wrong type would be CS1503."),
            new QuizQuestion(
                "What does this print?",
                """
                ShowCost(3, 4);

                void ShowCost(int count, int each)
                {
                    Console.WriteLine(count * each);
                }
                """,
                ["12", "34", "7", "count * each"],
                0,
                "3 goes into count and 4 into each, and the method prints 3 * 4."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.4.c1", "How do you write a method with two parameters?", "List them in the brackets with a comma between, each with its own type: void Sell(string item, int price)."),
            new RecapCard("1.7.4.c2", "How are arguments matched to parameters?", "By position: the first argument to the first parameter, the second to the second, and so on."),
            new RecapCard("1.7.4.c3", "What happens if you swap two arguments of the same type?", "No error: the program runs with the values the wrong way round. It's a bug you have to spot yourself."),
        ],
    };

    private static LessonContent GettingAnAnswerBack() => new()
    {
        LessonId = "1.7.5",
        Concept = """
            So far, your methods have done jobs: print a banner, draw a bar, greet a guest. Many methods are more useful when they work something out and hand the answer back, so the code that called them can decide what to do with it.

            To hand a value back, a method uses a **return** statement: the word `return`, then the value. The value it hands back is the method's **return value**. Think of a shop assistant who works out your bill and hands you the slip. They don't pay it for you or read it out to the street: they give it to you, and you decide what to do with it.

            **A method that hands back an answer:**

            ```
            int damage = CriticalDamage(7);
            Console.WriteLine($"Critical hit: {damage} damage!");

            int CriticalDamage(int baseDamage)
            {
                return baseDamage * 2;
            }
            ```

            ```text
            Critical hit: 14 damage!
            ```

            **Piece by piece:**

            - `int` in front of the name is the method's **return type**: the type of value it hands back. A void method hands back nothing; this one promises a whole number.
            - `return baseDamage * 2;` works out the value, hands it back, and ends the method straight away.
            - At the call, `CriticalDamage(7)` works out to the value that comes back, 14, just as `7 * 2` would. So line 1 does the same as `int damage = 14;`.

            **Using the answer.** A call to a method with a return type can go anywhere a value of that type can: into a variable, into `$"..."`, into a sum or a condition, even into the brackets of another call:

            ```
            health -= CriticalDamage(8);
            Console.WriteLine(CriticalDamage(5));
            ```

            **Work it out, or show it?** A method that hands back a value usually doesn't print anything. It works out the answer, and the caller decides whether to print it, subtract it or compare it. That's what makes it useful in so many places.

            **return ends the method.** As soon as a return statement runs, the method is finished. Statements after it in the same block can never run, and the compiler gives warning **CS0162**: Unreachable code detected.

            **The rules:**

            1. Write the return type before the method's name, in place of void.
            2. Every way through the method must end in a return statement with a value of that type.
            3. Use the value where the call is. If you don't, it's thrown away.

            **Common mistakes:**

            - Forgetting the return statement: **CS0161**, whose message ends: not all code paths return a value. The next lesson has more on this one.
            - A void method with `return` and a value: **CS0127**. A void method hands nothing back, so it can't have a return value.
            - The opposite: `return;` with no value, in a method with a return type. That's **CS0126**, An object of a type convertible to 'int' is required: the method promised a value, so its return must give one.
            - Handing back the wrong type, such as text from an int method: **CS0029**, Cannot implicitly convert type 'string' to 'int'.
            - Storing what a void method hands back, as in `int x = ShowBanner();`: **CS0029** again, Cannot implicitly convert type 'void' to 'int'. There's nothing to store.
            """,
        UnderTheHood = """
            When a return statement runs, C# works out its value, ends the method, and goes back to the place the call was made, carrying the value with it. There, the call is replaced by that value, as though you'd typed the number into your code.

            It's exactly what happens with the methods you already know. `int.Parse` has the return type int, which is why its answer can go straight into an int variable, and `Console.ReadLine` hands back text.

            The compiler checks every method with a return type, path by path. It follows each way the code could go, through every if and else, and makes sure each one ends in a return. It does this without running anything, so it doesn't know what your variables will hold. That's why it sometimes asks for a return on a path you know can never happen. Lesson 1.7.6 shows the fix.

            To the compiler, `void` counts as a type that means "no value". That's why the error for `int x = ShowBanner();` talks about converting 'void' to 'int'.
            """,
        Examples =
        [
            new WorkedExample(
                "Working out a critical hit",
                """
                int damage = CriticalDamage(7);
                Console.WriteLine($"Critical hit: {damage} damage!");

                int CriticalDamage(int baseDamage)
                {
                    return baseDamage * 2;
                }
                """,
                """
                Line 1 calls CriticalDamage with the argument 7. Inside, `baseDamage` is 7, and `return baseDamage * 2;` hands back 14 and ends the method.

                Back on line 1, the call has become 14, so `damage` holds 14. Line 2 prints `Critical hit: 14 damage!`

                The method never prints anything. It only works out the answer.

                **Try this:** change `* 2` to `* 3`, for a brutal critical. Every use of the method changes with it.
                """),
            new WorkedExample(
                "One answer, many uses",
                """
                int health = 50;
                health -= CriticalDamage(8);
                Console.WriteLine($"Health: {health}");
                Console.WriteLine($"A critical dagger hit does {CriticalDamage(5)} damage.");
                if (CriticalDamage(12) > 20)
                {
                    Console.WriteLine("A critical axe hit could fell a troll.");
                }

                int CriticalDamage(int baseDamage)
                {
                    return baseDamage * 2;
                }
                """,
                """
                The same method is used three ways:

                - On line 2, its answer, 16, is taken off `health`, leaving 34.
                - On line 4, its answer, 10, goes straight into the braces of `$"..."`.
                - On line 5, its answer, 24, is compared with 20 in the if statement's condition. 24 is more than 20, so the last line is printed.

                A method that prints couldn't do any of that. A method that hands back its answer can be used wherever the answer is needed.

                **Try this:** add a line that prints `CriticalDamage(CriticalDamage(3))`. The inner call runs first.
                """),
            new WorkedExample(
                "Text comes back too",
                """
                string title = TitleFor("Ayla", "ranger");
                Console.WriteLine(title);
                Console.WriteLine(TitleFor("Bram", "warrior").ToUpper());

                string TitleFor(string name, string role)
                {
                    return $"{name} the {role}";
                }
                """,
                """
                This prints `Ayla the ranger` and `BRAM THE WARRIOR`.

                The return type is string, so the method hands back text. On line 3, ToUpper is called on the text that comes back, before WriteLine prints it.

                **Try this:** change the return type to int, and read the **CS0029** error: the method promises a whole number but hands back text.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Triple(4) + 1);

                int Triple(int n)
                {
                    return n * 3;
                }
                """,
                "What does this print?",
                ["13", "12", "15", "41"],
                0,
                "Triple(4) hands back 12, and 12 + 1 is 13. The call is worked out before the + runs."),
            new PredictQuestion(
                """
                int gold = 10;
                AddReward(gold);
                Console.WriteLine(gold);

                int AddReward(int amount)
                {
                    return amount + 25;
                }
                """,
                "What does this print?",
                ["10", "35", "25", "Nothing: a return value must be used"],
                0,
                "AddReward hands back 35, but line 2 doesn't use it, so it's thrown away. gold is still 10."),
            new PredictQuestion(
                """
                Console.WriteLine(Check(5));

                int Check(int n)
                {
                    return n + 1;
                    Console.WriteLine("Checked!");
                }
                """,
                "What does this print?",
                ["6", "Checked! then 6", "6 then Checked!", "5"],
                0,
                "return ends the method, so the WriteLine after it never runs. The compiler warns about it with CS0162."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A second critical hit",
                Prompt = """
                    This program works out one critical hit. Add a line that calls `CriticalDamage` with 10 and prints the answer the same way:

                    ```text
                    Critical hit: 14 damage!
                    Critical hit: 20 damage!
                    ```
                    """,
                StarterCode = """
                    int first = CriticalDamage(7);
                    Console.WriteLine($"Critical hit: {first} damage!");

                    int CriticalDamage(int baseDamage)
                    {
                        return baseDamage * 2;
                    }
                    """,
                ExpectedOutput = "Critical hit: 14 damage!\nCritical hit: 20 damage!",
                MustNotContain = ["20"],
                Hint = "Call the method with 10, either into a new variable or straight inside the braces of $\"...\".",
                Solution = """
                    int first = CriticalDamage(7);
                    Console.WriteLine($"Critical hit: {first} damage!");
                    int second = CriticalDamage(10);
                    Console.WriteLine($"Critical hit: {second} damage!");

                    int CriticalDamage(int baseDamage)
                    {
                        return baseDamage * 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Counting the loot",
                Prompt = """
                    Write a method called `TotalGold` with two int parameters, the gold in your purse and a reward, which hands back their total. Use it to work out 50 plus a reward of 25, and print:

                    ```text
                    Gold: 75
                    ```
                    """,
                ExpectedOutput = "Gold: 75",
                MustContain = ["return"],
                MustNotContain = ["75"],
                Hint = "int TotalGold(int purse, int reward), with return purse + reward; inside. Print the value it hands back.",
                Solution = """
                    int gold = TotalGold(50, 25);
                    Console.WriteLine($"Gold: {gold}");

                    int TotalGold(int purse, int reward)
                    {
                        return purse + reward;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Room sizes",
                Prompt = """
                    Write a method called `Area` that takes a room's width and length and hands back width times length. Use it for a hall 6 paces by 8, and a cell 3 by 3:

                    ```text
                    The hall is 48 square paces.
                    The cell is 9 square paces.
                    ```
                    """,
                ExpectedOutput = "The hall is 48 square paces.\nThe cell is 9 square paces.",
                MustContain = ["return"],
                MustNotContain = ["48", "is 9"],
                Hint = "int Area(int width, int length). The calls can go straight inside the braces of $\"...\": {Area(6, 8)}.",
                Solution = """
                    Console.WriteLine($"The hall is {Area(6, 8)} square paces.");
                    Console.WriteLine($"The cell is {Area(3, 3)} square paces.");

                    int Area(int width, int length)
                    {
                        return width * length;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Text back",
                Prompt = """
                    Write a method called `Shout` with a string parameter, which hands back the word in capitals with a `!` on the end. Shout doesn't print anything: the top of your program prints what it hands back, for `charge` and then `retreat`:

                    ```text
                    CHARGE!
                    RETREAT!
                    ```
                    """,
                ExpectedOutput = "CHARGE!\nRETREAT!",
                MustContain = ["return", "string Shout("],
                MustNotContain = ["CHARGE", "RETREAT", "Console.WriteLine(word"],
                Hint = "The return type is string. Inside, return word.ToUpper() + \"!\";.",
                Solution = """
                    Console.WriteLine(Shout("charge"));
                    Console.WriteLine(Shout("retreat"));

                    string Shout(string word)
                    {
                        return word.ToUpper() + "!";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the shield",
                Prompt = """
                    Without looking back, write a method called `Blocked` that takes a blow's damage and hands back half of it, because a shield takes the rest. Use it for blows of 18 and 30:

                    ```text
                    Blow: 18. After the shield: 9.
                    Blow: 30. After the shield: 15.
                    ```
                    """,
                ExpectedOutput = "Blow: 18. After the shield: 9.\nBlow: 30. After the shield: 15.",
                MustContain = ["return"],
                MustNotContain = ["shield: 9", "shield: 15"],
                Hint = "The return type goes where void used to. Inside, return the damage divided by 2.",
                Solution = """
                    Console.WriteLine($"Blow: 18. After the shield: {Blocked(18)}.");
                    Console.WriteLine($"Blow: 30. After the shield: {Blocked(30)}.");

                    int Blocked(int damage)
                    {
                        return damage / 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Health from the formula",
                Prompt = """
                    In Emberfall, a hero's health is 50, plus 14 for every level, plus 10 for every point of vigour. Write a method called `MaxHealth` that takes a level and a vigour and hands back the health. Use it for two heroes:

                    ```text
                    Ayla, level 3, vigour 4: 132 health
                    Bram, level 5, vigour 6: 180 health
                    ```
                    """,
                ExpectedOutput = "Ayla, level 3, vigour 4: 132 health\nBram, level 5, vigour 6: 180 health",
                MustContain = ["return"],
                MustNotContain = ["132", "180"],
                Hint = "return 50 + level * 14 + vigour * 10;. * is worked out before +, so no brackets are needed.",
                Solution = """
                    Console.WriteLine($"Ayla, level 3, vigour 4: {MaxHealth(3, 4)} health");
                    Console.WriteLine($"Bram, level 5, vigour 6: {MaxHealth(5, 6)} health");

                    int MaxHealth(int level, int vigour)
                    {
                        return 50 + level * 14 + vigour * 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Until the wolf falls",
                Prompt = """
                    Write a method called `Strike` that takes the hero's might and hands back the damage: might times 2, plus 3. A wolf starts with 40 health. In a while loop that runs while the wolf has health left, take a strike with a might of 5 off its health and print what's left. Then print that the wolf falls:

                    ```text
                    The wolf has 27 health.
                    The wolf has 14 health.
                    The wolf has 1 health.
                    The wolf has -12 health.
                    The wolf falls.
                    ```
                    """,
                ExpectedOutput = "The wolf has 27 health.\nThe wolf has 14 health.\nThe wolf has 1 health.\nThe wolf has -12 health.\nThe wolf falls.",
                MustContain = ["while (", "return"],
                MustNotContain = ["27", "-12"],
                Hint = "Inside the loop: wolfHealth -= Strike(5);, then the WriteLine. Strike(5) hands back 13 every time.",
                Solution = """
                    int wolfHealth = 40;
                    while (wolfHealth > 0)
                    {
                        wolfHealth -= Strike(5);
                        Console.WriteLine($"The wolf has {wolfHealth} health.");
                    }
                    Console.WriteLine("The wolf falls.");

                    int Strike(int might)
                    {
                        return might * 2 + 3;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The shop's bill",
                Prompt = """
                    Write a method called `Cost` that takes how many of an item and the price of one, and hands back the cost. Potions are 10 gold each, torches 2 gold, and you buy 2 torches. Your program asks how many potions, works out each cost with Cost, and prints the bill and what's left of your 50 gold. The check types `3`, so the output should be:

                    ```text
                    How many potions?
                    Potions: 30 gold
                    Torches: 4 gold
                    Total: 34 gold
                    You have 16 gold left.
                    ```
                    """,
                Input = ["3"],
                ExpectedOutput = "How many potions?\nPotions: 30 gold\nTorches: 4 gold\nTotal: 34 gold\nYou have 16 gold left.",
                MustContain = ["int.Parse(", "return"],
                MustNotContain = ["30", "34", "16"],
                Hint = "Store each answer from Cost in a variable, add them up for the total, and take the total away from 50 for what's left.",
                Solution = """
                    Console.WriteLine("How many potions?");
                    int potions = int.Parse(Console.ReadLine() ?? "");
                    int potionCost = Cost(potions, 10);
                    int torchCost = Cost(2, 2);
                    int total = potionCost + torchCost;
                    Console.WriteLine($"Potions: {potionCost} gold");
                    Console.WriteLine($"Torches: {torchCost} gold");
                    Console.WriteLine($"Total: {total} gold");
                    Console.WriteLine($"You have {50 - total} gold left.");

                    int Cost(int count, int price)
                    {
                        return count * price;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.5.d1",
                Prompt = """
                    This program won't run. Among its errors, Sharpen reports **CS0127** on the return line: Reward is void, so it can't hand a value back. Fix it so it prints:

                    ```text
                    Reward: 15 gold
                    ```
                    """,
                BrokenCode = """
                    int gold = Reward(3);
                    Console.WriteLine($"Reward: {gold} gold");

                    void Reward(int wolves)
                    {
                        return wolves * 5;
                    }
                    """,
                ExpectedOutput = "Reward: 15 gold",
                Hint = "The method hands back a whole number. What should its return type be, in place of void?",
                Solution = """
                    int gold = Reward(3);
                    Console.WriteLine($"Reward: {gold} gold");

                    int Reward(int wolves)
                    {
                        return wolves * 5;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.5.d2",
                Prompt = """
                    After a 12 damage hit, the hero should be down to 28 health, but the program prints `Health: 40`. There's no error. Fix it so it prints:

                    ```text
                    Health: 28
                    ```
                    """,
                BrokenCode = """
                    int health = 40;
                    TakeHit(health, 12);
                    Console.WriteLine($"Health: {health}");

                    int TakeHit(int current, int damage)
                    {
                        return current - damage;
                    }
                    """,
                ExpectedOutput = "Health: 28",
                Hint = "TakeHit hands back the new health. Where does that value go on line 2?",
                Solution = """
                    int health = 40;
                    health = TakeHit(health, 12);
                    Console.WriteLine($"Health: {health}");

                    int TakeHit(int current, int damage)
                    {
                        return current - damage;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a return statement do?",
                null,
                ["Hands a value back to the code that called the method, and ends the method", "Prints a value in the console", "Starts the method again from the top", "Goes back to the first line of the program"],
                0,
                "return ends the method and hands its value back to the call, which then works out to that value."),
            new QuizQuestion(
                "What is a return value?",
                null,
                ["The value a method hands back when it finishes", "The value given in the brackets of a call", "The type written before a method's name", "The last line a method prints"],
                0,
                "The return value is what comes back from the method. The value in the call's brackets is an argument, and the type before the name is the return type."),
            new QuizQuestion(
                "What does this print?",
                """
                Console.WriteLine(Half(10) + Half(4));

                int Half(int n)
                {
                    return n / 2;
                }
                """,
                ["7", "5", "52", "14"],
                0,
                "Half(10) hands back 5 and Half(4) hands back 2. They're numbers, so + adds them: 7."),
            new QuizQuestion(
                "Which method promises to hand back a whole number?",
                null,
                ["int Total(int a, int b)", "void Total(int a, int b)", "Total(int a, int b)", "int Total(a, b)"],
                0,
                "The return type goes before the name: int for a whole number. void hands back nothing, a method needs a return type, and each parameter needs a type too."),
            new QuizQuestion(
                "What happens to statements after a return, in the same block?",
                null,
                ["They never run, and the compiler warns about them with CS0162", "They run after the value is handed back", "They run first, before the return", "They're an error, CS0161"],
                0,
                "return ends the method on the spot, so nothing after it in that block can ever run."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.5.c1", "What does return do?", "It hands a value back to the code that called the method, and ends the method straight away."),
            new RecapCard("1.7.5.c2", "What is a method's return type?", "The type before its name, such as int, saying what kind of value it hands back. void means nothing."),
            new RecapCard("1.7.5.c3", "What happens if you call a method that hands back a value, and don't use the value?", "It's thrown away. There's no error, so it's an easy bug to miss."),
        ],
        Words =
        [
            new GlossaryWord("return type", "The type written before a method's name, saying what kind of value it hands back. void means it hands back nothing."),
        ],
    };

    private static LessonContent MethodsThatAnswerYesOrNo() => new()
    {
        LessonId = "1.7.6",
        Concept = """
            Lots of the questions a game asks have yes-or-no answers. Is the wolf still alive? Can the hero afford the sword? Does she have the key? A method can answer a question like that: give it the return type bool, and it hands back true or false.

            Why bother, when you could write the condition straight into an if statement? Because a condition such as `health > 0 && stamina >= 5 && !stunned` is hard to read, and if the game asks it in five places, the rule is written five times. Put it in a method called CanFight, and every if statement that asks it reads like English, while the rule lives in one place. It's like asking a gatekeeper "Can I pass?": you don't need to know his rules, you just get a yes or a no.

            **A method that answers a question:**

            ```
            int heroHealth = 12;
            if (IsAlive(heroHealth))
            {
                Console.WriteLine("You stand your ground.");
            }

            bool IsAlive(int health)
            {
                return health > 0;
            }
            ```

            ```text
            You stand your ground.
            ```

            **Piece by piece:**

            - The return type is `bool`, so the method hands back true or false.
            - `return health > 0;` hands back the answer to the comparison. As unit 1.4 showed, `health > 0` already is true or false, so it can be returned just as it is.
            - `IsAlive(heroHealth)` is the if statement's whole condition. The call works out to true or false, and the if statement does the rest.

            **Return the condition itself.** You could write the method the long way:

            ```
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
            ```

            It works, but it says the same as `return health > 0;` in seven more lines. When a method just answers a condition, return the condition.

            **Name it as a question.** Start the name with Is, Has or Can: IsAlive, HasKey, CanAfford. Then `if (CanAfford(gold, 40))` reads as "if you can afford it".

            **Several returns.** A method can have more than one return statement, such as one inside an if statement and one at the end. The first one that runs ends the method:

            ```
            bool MayEnter(int level, bool hasPass)
            {
                if (hasPass)
                {
                    return true;
                }
                return level >= 10;
            }
            ```

            **Every path needs a return.** Leave out that last return, and the compiler reports **CS0161**: not all code paths return a value. If `hasPass` is false, the method would reach its closing brace with no answer to hand back. The compiler checks every way through, even one you're sure can never happen.

            **The rules:**

            1. A yes-or-no method has the return type bool.
            2. Return the condition itself, rather than if and else with true and false.
            3. Name it as a question, starting with Is, Has or Can.
            4. Every way through the method must end in a return.

            **Common mistakes:**

            - A path with no return: **CS0161**, as above.
            - Leaving the brackets off the call, as in `if (IsAlive)`: **CS0428**, Cannot convert method group 'IsAlive' to non-delegate type 'bool'. As in lesson 1.7.1, the message means you didn't call it.
            """,
        UnderTheHood = """
            A comparison like `health > 0` works out to a bool value, true or false, the same way `2 + 3` works out to 5. `return health > 0;` hands that value back. In the if statement, `IsAlive(heroHealth)` then works out to true or false, which is all an if statement ever needs.

            To check for CS0161, the compiler doesn't run your code. It looks at the code's shape: an if statement without an else might be skipped, so a return inside it doesn't count for the way through that skips it. That's why the fix is a return at the very end, or an else whose block returns too.

            A good question method only answers. It doesn't print, and it doesn't change anything. Then you can ask it as often as you like, in an if statement, in a loop's condition or in several places at once, and asking can never change what happens. A while loop with `IsAlive(wolfHealth)` as its condition calls the method before every iteration, and that's fine, because asking is all it does.
            """,
        Examples =
        [
            new WorkedExample(
                "Is it still standing?",
                """
                int wolfHealth = 20;
                while (IsAlive(wolfHealth))
                {
                    wolfHealth -= 7;
                    Console.WriteLine($"You strike. Wolf: {wolfHealth}");
                }
                Console.WriteLine("The wolf falls.");

                bool IsAlive(int health)
                {
                    return health > 0;
                }
                """,
                """
                The loop's condition is a call: before every iteration, IsAlive is asked about the wolf's health. With 20, 13 and 6 it hands back true, so the loop goes round. With -1 it hands back false, and the loop ends.

                The output is `You strike. Wolf: 13`, `You strike. Wolf: 6`, `You strike. Wolf: -1` and `The wolf falls.`

                **Try this:** change the rule in IsAlive to `health > 5`, as if a badly wounded wolf flees. The loop changes without touching it.
                """),
            new WorkedExample(
                "Can you afford it?",
                """
                int gold = 35;
                if (CanAfford(gold, 40))
                {
                    Console.WriteLine("You buy the lantern.");
                }
                else
                {
                    Console.WriteLine("The lantern costs too much.");
                }
                if (CanAfford(gold, 20))
                {
                    Console.WriteLine("You buy the rope.");
                }

                bool CanAfford(int purse, int price)
                {
                    return purse >= price;
                }
                """,
                """
                This prints `The lantern costs too much.` and `You buy the rope.`

                CanAfford has two parameters and hands back the answer to one comparison. Each if statement reads like a sentence: "if you can afford it". The rule, at least as much gold as the price, is written once.

                **Try this:** give the hero 50 gold, and both items are bought.
                """),
            new WorkedExample(
                "Two ways in",
                """
                Console.WriteLine($"Level 4 with a pass: {MayEnter(4, true)}");
                Console.WriteLine($"Level 12, no pass: {MayEnter(12, false)}");
                Console.WriteLine($"Level 4, no pass: {MayEnter(4, false)}");

                bool MayEnter(int level, bool hasPass)
                {
                    if (hasPass)
                    {
                        return true;
                    }
                    return level >= 10;
                }
                """,
                """
                This prints `True`, `True` and `False` at the ends of the three lines.

                With a pass, the first return runs and the method ends there: the level is never checked. Without one, the if statement is skipped and the last return hands back the answer to `level >= 10`.

                **Try this:** delete the last return. The compiler reports **CS0161**, because with no pass there'd be no answer.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(IsHeavy(12));
                Console.WriteLine(IsHeavy(30));

                bool IsHeavy(int weight)
                {
                    return weight > 20;
                }
                """,
                "What does this print?",
                ["False, then True", "True, then False", "12, then 30", "weight > 20, twice"],
                0,
                "12 > 20 is false and 30 > 20 is true. The method hands back each answer, and WriteLine prints a bool as True or False."),
            new PredictQuestion(
                """
                int torches = 0;
                if (!HasLight(torches))
                {
                    Console.WriteLine("It's pitch black.");
                }

                bool HasLight(int count)
                {
                    return count > 0;
                }
                """,
                "What does this print?",
                ["It's pitch black.", "Nothing", "False", "Error: ! can't go in front of a call"],
                0,
                "HasLight(0) hands back false, and ! turns it into true, so the if statement's block runs."),
            new PredictQuestion(
                """
                Console.WriteLine(CanEnter(7));

                bool CanEnter(int level)
                {
                    if (level >= 5)
                    {
                        return true;
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS0161: not all code paths return a value", "It prints True", "It prints False", "It prints nothing, because there's no else"],
                0,
                "If level were under 5, the method would reach its end without a return. The compiler checks every path before anything runs, so the program doesn't run at all."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Say it in one line",
                Prompt = """
                    This IsAlive works, but it takes nine lines to say one thing. Rewrite its body as a single return statement that hands back the condition itself. The output stays the same:

                    ```text
                    True
                    False
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(IsAlive(10));
                    Console.WriteLine(IsAlive(0));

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
                ExpectedOutput = "True\nFalse",
                MustContain = ["bool IsAlive("],
                MustNotContain = ["return true", "return false"],
                Hint = "health > 0 is already true or false. Return it.",
                Solution = """
                    Console.WriteLine(IsAlive(10));
                    Console.WriteLine(IsAlive(0));

                    bool IsAlive(int health)
                    {
                        return health > 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Too heavy?",
                Prompt = """
                    Write a method called `CanCarry` that takes a weight and hands back whether it's 50 or less. Use it to answer for a chest that weighs 35 and an anvil that weighs 80:

                    ```text
                    Can you carry the chest? True
                    Can you carry the anvil? False
                    ```
                    """,
                ExpectedOutput = "Can you carry the chest? True\nCan you carry the anvil? False",
                MustContain = ["bool CanCarry(", "return"],
                MustNotContain = ["True", "False"],
                Hint = "bool CanCarry(int weight), returning weight <= 50. The calls can go inside the braces of $\"...\".",
                Solution = """
                    Console.WriteLine($"Can you carry the chest? {CanCarry(35)}");
                    Console.WriteLine($"Can you carry the anvil? {CanCarry(80)}");

                    bool CanCarry(int weight)
                    {
                        return weight <= 50;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e3",
                Tier = ExerciseTier.Core,
                Title = "The password",
                Prompt = """
                    Write a method called `IsPassword` that takes a word and hands back whether it's `ember`. Your program asks for the password and uses IsPassword as an if statement's condition: the right word prints `The door swings open.`, and anything else prints `Wrong. The door stays shut.` The check types `ember`, so the output should be:

                    ```text
                    Speak the password:
                    The door swings open.
                    ```
                    """,
                Input = ["ember"],
                ExpectedOutput = "Speak the password:\nThe door swings open.",
                MustContain = ["bool IsPassword(", "if (IsPassword("],
                Hint = "Return the comparison word == \"ember\". The if statement's condition is just the call.",
                Solution = """
                    Console.WriteLine("Speak the password:");
                    string spoken = Console.ReadLine() ?? "";
                    if (IsPassword(spoken))
                    {
                        Console.WriteLine("The door swings open.");
                    }
                    else
                    {
                        Console.WriteLine("Wrong. The door stays shut.");
                    }

                    bool IsPassword(string word)
                    {
                        return word == "ember";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e4",
                Tier = ExerciseTier.Core,
                Title = "The missing answer",
                Prompt = """
                    This program won't run. Sharpen reports **CS0161**: not all code paths return a value. Fix the method so it prints:

                    ```text
                    Level 7: True
                    Level 3: False
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"Level 7: {CanEnter(7)}");
                    Console.WriteLine($"Level 3: {CanEnter(3)}");

                    bool CanEnter(int level)
                    {
                        if (level >= 5)
                        {
                            return true;
                        }
                    }
                    """,
                ExpectedOutput = "Level 7: True\nLevel 3: False",
                Hint = "What should the method hand back when level is under 5? Either add a return at the end, or replace the whole body with one return of the condition.",
                Solution = """
                    Console.WriteLine($"Level 7: {CanEnter(7)}");
                    Console.WriteLine($"Level 3: {CanEnter(3)}");

                    bool CanEnter(int level)
                    {
                        return level >= 5;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the troll",
                Prompt = """
                    Without looking back, write a method called `IsAlive` that takes a health and hands back whether it's above 0. A troll starts with 30 health. Use IsAlive as the condition of a while loop that hits the troll for 8 each iteration and prints its health, then say it falls:

                    ```text
                    Troll: 22
                    Troll: 14
                    Troll: 6
                    Troll: -2
                    The troll falls.
                    ```
                    """,
                ExpectedOutput = "Troll: 22\nTroll: 14\nTroll: 6\nTroll: -2\nThe troll falls.",
                MustContain = ["bool IsAlive(", "while (IsAlive("],
                MustNotContain = ["22"],
                Hint = "The loop's condition is the call, IsAlive(trollHealth). Inside the loop, take 8 away, then print.",
                Solution = """
                    int trollHealth = 30;
                    while (IsAlive(trollHealth))
                    {
                        trollHealth -= 8;
                        Console.WriteLine($"Troll: {trollHealth}");
                    }
                    Console.WriteLine("The troll falls.");

                    bool IsAlive(int health)
                    {
                        return health > 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Window shopping",
                Prompt = """
                    Write a method called `CanAfford` that takes your gold and a price, and hands back whether you have enough. Your program asks how much gold you have, then answers for bread at 5 gold, rope at 20 and a sword at 60. The check types `25`, so the output should be:

                    ```text
                    How much gold do you have?
                    Bread, 5 gold: True
                    Rope, 20 gold: True
                    Sword, 60 gold: False
                    ```
                    """,
                Input = ["25"],
                ExpectedOutput = "How much gold do you have?\nBread, 5 gold: True\nRope, 20 gold: True\nSword, 60 gold: False",
                MustContain = ["bool CanAfford(", "int.Parse("],
                MustNotContain = ["True", "False"],
                Hint = "Parse the gold into an int once, then pass it to CanAfford three times, with a different price each time.",
                Solution = """
                    Console.WriteLine("How much gold do you have?");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine($"Bread, 5 gold: {CanAfford(gold, 5)}");
                    Console.WriteLine($"Rope, 20 gold: {CanAfford(gold, 20)}");
                    Console.WriteLine($"Sword, 60 gold: {CanAfford(gold, 60)}");

                    bool CanAfford(int purse, int price)
                    {
                        return purse >= price;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Ask until it's valid",
                Prompt = """
                    Write a method called `IsValidChoice` that takes the player's answer and hands back whether it's `1`, `2` or `3`. Your program asks `Choose 1, 2 or 3:` and keeps asking, saying `That's not a choice.` each time, until the answer is valid. The check types `5`, `x` and then `2`, so the output should be:

                    ```text
                    Choose 1, 2 or 3:
                    That's not a choice.
                    Choose 1, 2 or 3:
                    That's not a choice.
                    Choose 1, 2 or 3:
                    You chose 2.
                    ```
                    """,
                Input = ["5", "x", "2"],
                ExpectedOutput = "Choose 1, 2 or 3:\nThat's not a choice.\nChoose 1, 2 or 3:\nThat's not a choice.\nChoose 1, 2 or 3:\nYou chose 2.",
                MustContain = ["bool IsValidChoice(", "while ("],
                Hint = "Ask once before the loop. The loop runs while !IsValidChoice(choice), and inside it you complain, ask again and read again.",
                Solution = """
                    Console.WriteLine("Choose 1, 2 or 3:");
                    string choice = Console.ReadLine() ?? "";
                    while (!IsValidChoice(choice))
                    {
                        Console.WriteLine("That's not a choice.");
                        Console.WriteLine("Choose 1, 2 or 3:");
                        choice = Console.ReadLine() ?? "";
                    }
                    Console.WriteLine($"You chose {choice}.");

                    bool IsValidChoice(string answer)
                    {
                        return answer == "1" || answer == "2" || answer == "3";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The gatekeeper's rules",
                Prompt = """
                    The gatekeeper lets you through if you have a pass, or if you're level 10 or more and can pay the 5 gold toll. Write a method called `MayPass` with three parameters, the level, the gold and whether you have a pass, that hands back whether you may pass. Your program asks three questions, then prints `The gatekeeper steps aside.` or `The gatekeeper bars your way.` The check types `8`, `20` and `yes`, so the output should be:

                    ```text
                    Your level?
                    Your gold?
                    Do you have a pass? (yes or no)
                    The gatekeeper steps aside.
                    ```
                    """,
                Input = ["8", "20", "yes"],
                ExpectedOutput = "Your level?\nYour gold?\nDo you have a pass? (yes or no)\nThe gatekeeper steps aside.",
                MustContain = ["bool MayPass(", "return"],
                Hint = "The third parameter is a bool. The argument can be the comparison answer == \"yes\". Inside, return hasPass || (level >= 10 && gold >= 5);.",
                Solution = """
                    Console.WriteLine("Your level?");
                    int level = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Your gold?");
                    int gold = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine("Do you have a pass? (yes or no)");
                    string answer = Console.ReadLine() ?? "";
                    if (MayPass(level, gold, answer == "yes"))
                    {
                        Console.WriteLine("The gatekeeper steps aside.");
                    }
                    else
                    {
                        Console.WriteLine("The gatekeeper bars your way.");
                    }

                    bool MayPass(int heroLevel, int purse, bool hasPass)
                    {
                        return hasPass || (heroLevel >= 10 && purse >= 5);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.6.d1",
                Prompt = """
                    With 0 health, Ayla should fall, but the program says she fights on. There's no error. Fix the method so it prints:

                    ```text
                    Ayla falls.
                    ```
                    """,
                BrokenCode = """
                    int heroHealth = 0;
                    if (IsAlive(heroHealth))
                    {
                        Console.WriteLine("Ayla fights on.");
                    }
                    else
                    {
                        Console.WriteLine("Ayla falls.");
                    }

                    bool IsAlive(int health)
                    {
                        return health >= 0;
                    }
                    """,
                ExpectedOutput = "Ayla falls.",
                Hint = "Work out the method's answer by hand for 0. Is 0 >= 0 true or false? Which comparison means \"above 0\"?",
                Solution = """
                    int heroHealth = 0;
                    if (IsAlive(heroHealth))
                    {
                        Console.WriteLine("Ayla fights on.");
                    }
                    else
                    {
                        Console.WriteLine("Ayla falls.");
                    }

                    bool IsAlive(int health)
                    {
                        return health > 0;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.6.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0428**: Cannot convert method group 'IsAlive' to non-delegate type 'bool'. Fix it so it prints:

                    ```text
                    Ayla fights on.
                    ```
                    """,
                BrokenCode = """
                    int heroHealth = 15;
                    if (IsAlive)
                    {
                        Console.WriteLine("Ayla fights on.");
                    }

                    bool IsAlive(int health)
                    {
                        return health > 0;
                    }
                    """,
                ExpectedOutput = "Ayla fights on.",
                Hint = "A method's name on its own isn't a call. And IsAlive needs a health to answer about.",
                Solution = """
                    int heroHealth = 15;
                    if (IsAlive(heroHealth))
                    {
                        Console.WriteLine("Ayla fights on.");
                    }

                    bool IsAlive(int health)
                    {
                        return health > 0;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What return type does a method that answers yes or no have?",
                null,
                ["bool", "int", "string", "void"],
                0,
                "bool values are true or false: exactly the answers to a yes-or-no question."),
            new QuizQuestion(
                "What does return gold >= price; hand back?",
                null,
                ["true when gold is at least price, and false otherwise", "The bigger of gold and price", "The text gold >= price", "Nothing: a comparison needs an if statement"],
                0,
                "The comparison works out to true or false, and return hands that value back."),
            new QuizQuestion(
                "Why does this get CS0161?",
                """
                bool CanEnter(int level)
                {
                    if (level >= 5)
                    {
                        return true;
                    }
                }
                """,
                ["When level is under 5, the method reaches its end without a return", "A bool method can't contain an if statement", "true must be written True", "The method has no void"],
                0,
                "Every way through a method with a return type must end in a return. The way that skips the if statement doesn't."),
            new QuizQuestion(
                "Which name suits a method that answers whether the hero has a key?",
                null,
                ["HasKey", "KeyCheck", "key", "FindKey"],
                0,
                "Starting with Is, Has or Can makes the name a question, so if (HasKey(...)) reads like a sentence. FindKey sounds like it goes looking, and method names start with a capital letter."),
            new QuizQuestion(
                "What does this print?",
                """
                int stamina = 3;
                while (!IsTired(stamina))
                {
                    stamina--;
                }
                Console.WriteLine(stamina);

                bool IsTired(int value)
                {
                    return value <= 1;
                }
                """,
                ["1", "3", "0", "2"],
                0,
                "The loop runs while the hero isn't tired: with 3 and with 2. At 1, IsTired hands back true, ! makes it false, and the loop ends."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.6.c1", "How do you write a method that answers yes or no?", "Give it the return type bool and return a condition, such as return health > 0;."),
            new RecapCard("1.7.6.c2", "Why write return health > 0; rather than if and else with true and false?", "The condition already is true or false, so returning it says the same thing in one line."),
            new RecapCard("1.7.6.c3", "What does CS0161 mean?", "Some way through the method reaches its end without a return statement."),
        ],
    };

    private static LessonContent VariablesInsideMethods() => new()
    {
        LessonId = "1.7.7",
        Concept = """
            Methods often need a little working-out space: a total to build up, a bar to draw, a counter for a loop. They get it the same way as any other code, by declaring variables. A variable declared inside a method is a **local variable**: it belongs to that method alone.

            Think of a clerk working out your bill on a scrap of paper. She adds up the numbers, hands you the answer and throws the scrap away. The next customer gets a fresh scrap, with nothing left on it from you.

            **A method with a local variable:**

            ```
            Console.WriteLine(RoomBill(3, 4));
            Console.WriteLine(RoomBill(2, 10));

            int RoomBill(int nights, int price)
            {
                int total = nights * price;
                total += 2;
                return total;
            }
            ```

            ```text
            14
            22
            ```

            The 2 is for stabling your horse.

            **Piece by piece:**

            - `total` is declared inside the method body, so it's a local variable of RoomBill.
            - Each call makes a brand new `total`. The first call's ends up as 14; the second call starts from scratch and makes 22.
            - When return runs, the method ends and `total` is gone. Only its value comes back.

            **Only the method can see it.** A method body is a block, and the rule from lesson 1.4.4 still holds: a variable declared in a block can only be used inside it. `Console.WriteLine(total);` at the top of the program is **CS0103**, The name 'total' does not exist in the current context. To use a method's answer outside it, return it and store what comes back.

            **Parameters are local too.** A parameter is made when the method is called and is gone when it ends, just like a local variable. The only difference is where its first value comes from: the argument.

            **A parameter holds a copy.** When you pass a variable as an argument, the method gets a copy of its value, not the variable itself. Changing the parameter changes only the copy:

            ```
            int gold = 50;
            Spend(gold);
            Console.WriteLine(gold);

            void Spend(int purse)
            {
                purse -= 15;
            }
            ```

            This prints 50. To change the caller's gold, make the method hand the new value back, and store it: `gold = Spend(gold);`.

            **The same name in different methods is fine.** Two methods can each have a local variable called `total`. Each is its own, and they never meet.

            **The rules:**

            1. A variable declared inside a method can only be used inside that method.
            2. It's made fresh each time the method runs, and it's gone when the method ends.
            3. Parameters work the same way, starting with a copy of the argument.
            4. To get a value out of a method, return it.

            **Common mistakes:**

            - Using a method's local variable outside it: **CS0103**.
            - Expecting a method to change the caller's variable by changing its parameter. There's no error: the caller's variable just doesn't change.
            - Expecting a local variable to remember its value from the last call. A counter declared inside a method starts again every time.
            """,
        UnderTheHood = """
            Every call gets its own small area of memory for its parameters and local variables, made when the call starts and cleared when it ends. That's why a local variable starts fresh on every call, and why two calls, one after the other, can never mix up their totals. Lesson 1.14.3 shows these areas, one for every call that's running.

            Copying arguments into parameters is what makes methods safe to call: nothing a method does to its own parameters can reach back and change your variables. When a method should change something, it says so by returning a value, and the caller decides whether to store it. Lesson 1.13.3 shows a way to hand a method your actual variable, for the rare times that's what you want.

            One more thing you may run into. A method written at the bottom of the file, like the ones in this unit, can also see the variables declared in the statements above it. C# allows it, but a method that reaches out like that is hard to follow and easy to break, because you can't tell from a call what the method uses or changes. This course passes everything a method needs through its parameters and gets everything out through return. Lesson 1.13.6 explains why the rest is allowed.
            """,
        Examples =
        [
            new WorkedExample(
                "Scrap paper",
                """
                Console.WriteLine(RoomBill(3, 4));
                Console.WriteLine(RoomBill(2, 10));

                int RoomBill(int nights, int price)
                {
                    int total = nights * price;
                    total += 2;
                    return total;
                }
                """,
                """
                The first call makes `total` with 3 * 4, adds 2 and hands back 14. Then the method ends, and that `total` is gone.

                The second call makes a new `total` from scratch: 2 * 10, plus 2, so 22. Nothing from the first call is left over.

                **Try this:** add `Console.WriteLine(total);` as a third line at the top, and read the **CS0103** error. Then take it out again.
                """),
            new WorkedExample(
                "A copy, not the original",
                """
                int gold = 50;
                Spend(gold);
                Console.WriteLine($"After Spend: {gold} gold");
                gold = SpendAndReturn(gold);
                Console.WriteLine($"After SpendAndReturn: {gold} gold");

                void Spend(int purse)
                {
                    purse -= 15;
                    Console.WriteLine($"Inside Spend: {purse} gold");
                }

                int SpendAndReturn(int purse)
                {
                    purse -= 15;
                    return purse;
                }
                """,
                """
                This prints `Inside Spend: 35 gold`, then `After Spend: 50 gold`, then `After SpendAndReturn: 35 gold`.

                Spend takes 15 off its own copy, `purse`, so inside the method it's 35. But `gold` at the top was never handed over, only its value, so it's still 50.

                SpendAndReturn does the same sum and hands the result back. Line 4 stores it in `gold`, and now the gold really is spent.

                **Try this:** call `SpendAndReturn(gold);` without storing what comes back. The gold stays the same.
                """),
            new WorkedExample(
                "The same name, in two methods",
                """
                Console.WriteLine($"3 potions: {PotionCost(3)} gold");
                Console.WriteLine($"30 arrows: {ArrowCost(30)} gold");

                int PotionCost(int count)
                {
                    int total = count * 10;
                    return total;
                }

                int ArrowCost(int count)
                {
                    int total = count / 10 * 3;
                    return total;
                }
                """,
                """
                This prints `3 potions: 30 gold` and `30 arrows: 9 gold`, because arrows come in bundles of 10, at 3 gold a bundle.

                Both methods have a parameter called `count` and a local variable called `total`, and that's fine. Each method's variables belong to it alone, so the names never clash.

                **Try this:** rename `total` in one method to `price`. Nothing changes in the output: the names only matter inside their own method.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Count();
                Count();
                Count();

                void Count()
                {
                    int calls = 0;
                    calls++;
                    Console.WriteLine(calls);
                }
                """,
                "What does this print?",
                ["1, three times", "1, 2 and 3", "0, three times", "3, three times"],
                0,
                "calls is a local variable, made fresh on every call. Each call starts it at 0, adds 1 and prints 1."),
            new PredictQuestion(
                """
                int health = 20;
                Heal(health);
                Console.WriteLine(health);

                void Heal(int amount)
                {
                    amount += 15;
                }
                """,
                "What does this print?",
                ["20", "35", "15", "Error: Heal must use return"],
                0,
                "Heal gets a copy of 20 in amount and changes only its copy. The health variable at the top never changes."),
            new PredictQuestion(
                """
                int damage = Roll();
                Console.WriteLine(bonus);

                int Roll()
                {
                    int bonus = 2;
                    return 5 + bonus;
                }
                """,
                "What happens when you run this?",
                ["Error CS0103: the name 'bonus' does not exist in the current context", "It prints 2", "It prints 7", "It prints 0"],
                0,
                "bonus is a local variable of Roll, so it can only be used inside Roll. The top of the program can't see it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Use what comes back",
                Prompt = """
                    This program won't run. Sharpen reports **CS0103**: The name 'cost' does not exist in the current context, on line 2. `cost` is a local variable of RoomCost. Fix the top of the program, using the value RoomCost hands back, so it prints:

                    ```text
                    Your room costs 12 gold.
                    ```
                    """,
                StarterCode = """
                    RoomCost(3, 4);
                    Console.WriteLine($"Your room costs {cost} gold.");

                    int RoomCost(int nights, int price)
                    {
                        int cost = nights * price;
                        return cost;
                    }
                    """,
                ExpectedOutput = "Your room costs 12 gold.",
                MustContain = ["RoomCost(3, 4)"],
                MustNotContain = ["12"],
                Hint = "Store what RoomCost hands back in a variable of your own at the top, and print that.",
                Solution = """
                    int bill = RoomCost(3, 4);
                    Console.WriteLine($"Your room costs {bill} gold.");

                    int RoomCost(int nights, int price)
                    {
                        int cost = nights * price;
                        return cost;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Treasure value",
                Prompt = """
                    Write a method called `TreasureValue` that takes a number of coins and a number of gems, and hands back what they're worth: a coin is worth 1 gold and a gem 25. Work it out with two local variables, one for the coins' value and one for the gems'. Use it for 15 coins and 4 gems:

                    ```text
                    Treasure: 115 gold
                    ```
                    """,
                ExpectedOutput = "Treasure: 115 gold",
                MustContain = ["return"],
                MustNotContain = ["115"],
                Hint = "Inside the method: int coinValue = coins * 1;, int gemValue = gems * 25;, then return their sum.",
                Solution = """
                    Console.WriteLine($"Treasure: {TreasureValue(15, 4)} gold");

                    int TreasureValue(int coins, int gems)
                    {
                        int coinValue = coins * 1;
                        int gemValue = gems * 25;
                        return coinValue + gemValue;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A fresh line every time",
                Prompt = """
                    Write a method called `ShowCountdown` that takes the number to count down from. Inside it, build the line in a local string variable that starts empty: a for loop counts down to 1, adding each number and a space. Then print the line with `Go!` on the end. Call it with 3, then with 5:

                    ```text
                    3 2 1 Go!
                    5 4 3 2 1 Go!
                    ```
                    """,
                ExpectedOutput = "3 2 1 Go!\n5 4 3 2 1 Go!",
                MustContain = ["ShowCountdown(int ", "for ("],
                MustNotContain = ["3 2 1"],
                Hint = "string line = \"\"; at the start of the method body, then line += $\"{i} \"; inside the loop. The second call starts with an empty line again.",
                Solution = """
                    ShowCountdown(3);
                    ShowCountdown(5);

                    void ShowCountdown(int from)
                    {
                        string line = "";
                        for (int i = from; i >= 1; i--)
                        {
                            line += $"{i} ";
                        }
                        Console.WriteLine(line + "Go!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Spending for real",
                Prompt = """
                    The hero buys a 15 gold shield, but the purse still says 50 afterwards. Change Buy so it hands back the gold that's left, and store what it hands back, so the program prints:

                    ```text
                    Purse: 35 gold
                    ```
                    """,
                StarterCode = """
                    int purse = 50;
                    Buy(purse, 15);
                    Console.WriteLine($"Purse: {purse} gold");

                    void Buy(int gold, int price)
                    {
                        gold -= price;
                    }
                    """,
                ExpectedOutput = "Purse: 35 gold",
                MustContain = ["return"],
                MustNotContain = ["35"],
                Hint = "Buy changes only its own copy. Give it the return type int, return gold - price, and write purse = Buy(purse, 15); at the top.",
                Solution = """
                    int purse = 50;
                    purse = Buy(purse, 15);
                    Console.WriteLine($"Purse: {purse} gold");

                    int Buy(int gold, int price)
                    {
                        return gold - price;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the ferryman",
                Prompt = """
                    Without looking back, write a method called `Fee` that takes a distance in miles and hands back the ferryman's fee. Work it out in a local variable: it starts at 5 gold, and then 2 gold is added for every mile. Use it for 3 miles and 10 miles:

                    ```text
                    Ferry across 3 miles: 11 gold
                    Ferry across 10 miles: 25 gold
                    ```
                    """,
                ExpectedOutput = "Ferry across 3 miles: 11 gold\nFerry across 10 miles: 25 gold",
                MustContain = ["return"],
                MustNotContain = ["11", "25"],
                Hint = "int fee = 5; then fee += distance * 2; then return fee;.",
                Solution = """
                    Console.WriteLine($"Ferry across 3 miles: {Fee(3)} gold");
                    Console.WriteLine($"Ferry across 10 miles: {Fee(10)} gold");

                    int Fee(int distance)
                    {
                        int fee = 5;
                        fee += distance * 2;
                        return fee;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two totals",
                Prompt = """
                    Write two methods, each working out its answer in a local variable called `total`. `SwordDamage` takes might and hands back might times 2, plus 1. `SpellDamage` takes lore and hands back lore times 3. Use them for a hero with 6 might and 5 lore:

                    ```text
                    Sword: 13 damage
                    Spell: 15 damage
                    Together: 28 damage
                    ```
                    """,
                ExpectedOutput = "Sword: 13 damage\nSpell: 15 damage\nTogether: 28 damage",
                MustContain = ["int total"],
                MustNotContain = ["13", "15", "28"],
                Hint = "Store each answer at the top, in variables such as sword and spell, so you can print them and add them.",
                Solution = """
                    int sword = SwordDamage(6);
                    int spell = SpellDamage(5);
                    Console.WriteLine($"Sword: {sword} damage");
                    Console.WriteLine($"Spell: {spell} damage");
                    Console.WriteLine($"Together: {sword + spell} damage");

                    int SwordDamage(int might)
                    {
                        int total = might * 2 + 1;
                        return total;
                    }

                    int SpellDamage(int lore)
                    {
                        int total = lore * 3;
                        return total;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A bar in a string",
                Prompt = """
                    Write a method called `HealthBar` that takes a health and a maximum health, and hands back a 10-character bar in square brackets, built in a local string variable. Character number `i`, from 1 to 10, is `#` when `i * maxHealth` is no more than `health * 10`, and `-` otherwise. Use it for three heroes:

                    ```text
                    Ayla [#####-----]
                    Bram [##########]
                    Cole [#---------]
                    ```
                    """,
                ExpectedOutput = "Ayla [#####-----]\nBram [##########]\nCole [#---------]",
                MustContain = ["string HealthBar(", "return"],
                MustNotContain = ["##"],
                Hint = "string bar = \"[\"; then a for loop that adds \"#\" or \"-\", then return bar + \"]\";. The calls are HealthBar(15, 30), HealthBar(40, 40) and HealthBar(5, 30).",
                Solution = """
                    Console.WriteLine($"Ayla {HealthBar(15, 30)}");
                    Console.WriteLine($"Bram {HealthBar(40, 40)}");
                    Console.WriteLine($"Cole {HealthBar(5, 30)}");

                    string HealthBar(int health, int maxHealth)
                    {
                        string bar = "[";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * maxHealth <= health * 10)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return bar + "]";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The fight report",
                Prompt = """
                    Write a method called `Fight` that takes an enemy's health and the damage of each hit. It counts rounds in a local variable while it hits the enemy until its health is 0 or less, then hands back the number of rounds. Use it for a rat with 10 health hit for 6, and a bear with 45 health hit for 8. Keep the bear's health in a variable, and print it at the end, to show Fight only changed its own copy:

                    ```text
                    The rat falls after 2 rounds.
                    The bear falls after 6 rounds.
                    Bear health outside the method: 45
                    ```
                    """,
                ExpectedOutput = "The rat falls after 2 rounds.\nThe bear falls after 6 rounds.\nBear health outside the method: 45",
                MustContain = ["return", "while ("],
                MustNotContain = ["after 2", "after 6"],
                Hint = "Inside Fight: int rounds = 0;, then a while loop that takes the hit off the enemy's health and adds 1 to rounds, then return rounds;.",
                Solution = """
                    int bearHealth = 45;
                    Console.WriteLine($"The rat falls after {Fight(10, 6)} rounds.");
                    Console.WriteLine($"The bear falls after {Fight(bearHealth, 8)} rounds.");
                    Console.WriteLine($"Bear health outside the method: {bearHealth}");

                    int Fight(int enemyHealth, int hit)
                    {
                        int rounds = 0;
                        while (enemyHealth > 0)
                        {
                            enemyHealth -= hit;
                            rounds++;
                        }
                        return rounds;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.7.d1",
                Prompt = """
                    The hero visits the inn on three days, and each visit should be numbered, but every line says `Visit 1`. There's no error. Fix it so it prints:

                    ```text
                    Visit 1 to the inn.
                    Visit 2 to the inn.
                    Visit 3 to the inn.
                    ```
                    """,
                BrokenCode = """
                    for (int day = 1; day <= 3; day++)
                    {
                        VisitInn();
                    }

                    void VisitInn()
                    {
                        int visits = 0;
                        visits++;
                        Console.WriteLine($"Visit {visits} to the inn.");
                    }
                    """,
                ExpectedOutput = "Visit 1 to the inn.\nVisit 2 to the inn.\nVisit 3 to the inn.",
                Hint = "visits is made fresh, at 0, on every call. The loop already knows which day it is: hand that to the method as an argument.",
                Solution = """
                    for (int day = 1; day <= 3; day++)
                    {
                        VisitInn(day);
                    }

                    void VisitInn(int visit)
                    {
                        Console.WriteLine($"Visit {visit} to the inn.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a local variable?",
                null,
                ["A variable declared inside a method, which only that method can use", "A variable declared at the top of the program", "A variable that keeps its value from one call to the next", "Any variable with a short name"],
                0,
                "A local variable belongs to the method it's declared in. It's made each time the method runs and gone when it ends."),
            new QuizQuestion(
                "When is a method's local variable made, and when is it gone?",
                null,
                ["It's made each time the method runs, and gone when that call ends", "It's made when the program starts, and gone when the program ends", "It's made at the first call, and kept for every call after", "It's made when you write the method, and never goes"],
                0,
                "Every call makes its own local variables from scratch, and they're gone as soon as the call ends."),
            new QuizQuestion(
                "What does this print?",
                """
                int arrows = 10;
                UseOne(arrows);
                Console.WriteLine(arrows);

                void UseOne(int count)
                {
                    count--;
                }
                """,
                ["10", "9", "11", "Error CS0103"],
                0,
                "UseOne changes its own copy in count. The arrows variable at the top keeps its 10."),
            new QuizQuestion(
                "Two different methods each declare int total. What happens?",
                null,
                ["Nothing goes wrong: each method has its own total", "Error CS0128: total is declared twice", "The second method uses the first one's total", "The program runs, but the totals get mixed up"],
                0,
                "Local variables belong to their own method, so the same name in two methods means two separate variables."),
            new QuizQuestion(
                "What's the right way to get a value a method works out back to the code that called it?",
                null,
                ["Return it, and store what comes back", "Change the parameter inside the method", "Use the method's local variable after the call", "Print it inside the method"],
                0,
                "Changing a parameter only changes a copy, and local variables are gone after the call. return is how a value gets out."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.7.c1", "What is a local variable?", "A variable declared inside a method. Only that method can use it, and it's made fresh each time the method runs."),
            new RecapCard("1.7.7.c2", "If a method changes its parameter, does the caller's variable change?", "No. The parameter holds a copy of the value. To change the caller's variable, return the new value and store it."),
            new RecapCard("1.7.7.c3", "Can two methods each have a local variable with the same name?", "Yes. Each method's local variables are its own, so they never clash."),
        ],
    };

    private static LessonContent MethodsThatCallMethods() => new()
    {
        LessonId = "1.7.8",
        Concept = """
            A method body is ordinary code, so it can call methods too, including the ones you write. That's how big programs are built: small methods that each do one job, and bigger methods made by calling them.

            Think of a turn in a fight. It shows the state line, asks for a choice and works out the attack. If each of those is a method, the method for a whole turn is just three calls, and the top of the program only needs to call that one. It's like a kitchen: the head cook asks the baker for bread and the butcher for meat, waits for each to finish, and puts the meal together. She doesn't need to know how bread is made.

            **A method that calls a method:**

            ```
            StartDay();

            void StartDay()
            {
                Console.WriteLine("The sun rises over Emberfall.");
                RingBell();
                Console.WriteLine("The market opens.");
            }

            void RingBell()
            {
                Console.WriteLine("DONG! DONG! DONG!");
            }
            ```

            ```text
            The sun rises over Emberfall.
            DONG! DONG! DONG!
            The market opens.
            ```

            **Follow the calls.** Line 1 calls StartDay. StartDay prints its first line, then calls RingBell. Now StartDay waits while RingBell runs its body. When RingBell finishes, the program goes back into StartDay, to the line after the call, and prints `The market opens.` Then StartDay finishes, and the program goes back to the top. Each call waits for the one it made to finish, then carries on where it left off.

            **The calls decide the order, not the file.** It makes no difference that RingBell is written below StartDay. It could just as well be above it. What runs when is decided entirely by the calls.

            **Answers can come from answers.** A method that hands back a value can use the values other methods hand back:

            ```
            int Damage(int might, int weaponBonus)
            {
                return BaseDamage(might) + weaponBonus;
            }

            int BaseDamage(int might)
            {
                return might * 2;
            }
            ```

            `Damage(5, 7)` calls `BaseDamage(5)`, which hands back 10. Damage adds 7 and hands back 17.

            **Small pieces, one job each.** Building like this has two big benefits. Each method is small enough to check on its own, so you can test BaseDamage before anything uses it. And once it works, you can stop thinking about how it works and just use its name, the way you use WriteLine.

            **The rules:**

            1. Any method can call any other method in the file, wherever each is written.
            2. A call runs the whole method, and only then does the caller carry on with its next line.
            3. Give each method one job, and build bigger jobs by calling smaller ones.

            **Watch out for one thing.** A method that calls itself is a special trick, recursion, which unit 1.14 teaches. Until then, make sure none of your methods calls itself, either directly or through another method.
            """,
        UnderTheHood = """
            To know where to go back to, the computer keeps a list of the calls that are running. When a call starts, it goes on top of the list, with the place to come back to and the call's own local variables. When the call finishes, it's taken off the top, and the program carries on from the place it noted. While RingBell runs, the list is two deep: StartDay underneath, waiting, and RingBell on top. Lesson 1.14.3 names this list and shows it at work.

            The debugger lets you watch it happen. Put a breakpoint on the line in StartDay that calls RingBell, run, and press Step into: you land inside RingBell. Step out runs the rest of RingBell and stops back in StartDay. Step over, on the other hand, runs the whole of RingBell in one go.

            Tracing by hand works the same way (lesson 1.6.1). When you reach a call, keep a finger on it, trace the method it calls from top to bottom, then come back to your finger and carry on.
            """,
        Examples =
        [
            new WorkedExample(
                "The bell rings",
                """
                StartDay();

                void StartDay()
                {
                    Console.WriteLine("The sun rises over Emberfall.");
                    RingBell();
                    Console.WriteLine("The market opens.");
                }

                void RingBell()
                {
                    Console.WriteLine("DONG! DONG! DONG!");
                }
                """,
                """
                Follow it with your finger: line 1 calls StartDay, which prints the sunrise and calls RingBell. RingBell prints the bell, and its closing brace sends the program back into StartDay, which prints `The market opens.` StartDay's closing brace sends it back to the top, where there's nothing left to do.

                **Try this:** add a method called EndDay that prints `The market closes.`, calls RingBell, and prints `Night falls.` Call it after StartDay. The bell rings twice, but it's still written once.
                """),
            new WorkedExample(
                "A status line from small pieces",
                """
                ShowStatus("Ayla", 18, 30);
                ShowStatus("Bram", 30, 30);

                void ShowStatus(string name, int health, int maxHealth)
                {
                    Console.WriteLine($"{name} {HealthBar(health, maxHealth)} {health}/{maxHealth}");
                }

                string HealthBar(int health, int maxHealth)
                {
                    string bar = "[";
                    for (int i = 1; i <= 10; i++)
                    {
                        if (i * maxHealth <= health * 10)
                        {
                            bar += "#";
                        }
                        else
                        {
                            bar += "-";
                        }
                    }
                    return bar + "]";
                }
                """,
                """
                This prints `Ayla [######----] 18/30` and `Bram [##########] 30/30`.

                ShowStatus has one job, putting the line together, and it calls HealthBar for the bar. HealthBar has one job too, building the bar, and it knows nothing about names. Each could be checked on its own.

                **Try this:** add a third hero with 3 health out of 30. You only add one call: both methods already know how to do their part.
                """),
            new WorkedExample(
                "Answers built from answers",
                """
                ShowAttack("Bram", 6, 5);
                ShowAttack("Ayla", 4, 3);

                void ShowAttack(string name, int might, int weaponBonus)
                {
                    Console.WriteLine($"{name} swings for {Damage(might, weaponBonus)} damage.");
                }

                int Damage(int might, int weaponBonus)
                {
                    return BaseDamage(might) + weaponBonus;
                }

                int BaseDamage(int might)
                {
                    return might * 2;
                }
                """,
                """
                This prints `Bram swings for 17 damage.` and `Ayla swings for 11 damage.`

                The calls go three deep. ShowAttack calls Damage, Damage calls BaseDamage, and the answers come back up the same way: BaseDamage hands 12 to Damage, Damage hands 17 to ShowAttack, and ShowAttack prints it.

                **Try this:** make BaseDamage give might times 3. Both attacks change, and ShowAttack and Damage don't change at all.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Outer();

                void Outer()
                {
                    Console.WriteLine("Outer starts");
                    Inner();
                    Console.WriteLine("Outer ends");
                }

                void Inner()
                {
                    Console.WriteLine("Inner");
                }
                """,
                "What does this print?",
                ["Outer starts, Inner, Outer ends", "Outer starts, Outer ends, Inner", "Inner, Outer starts, Outer ends", "Outer starts, Inner"],
                0,
                "Outer prints its first line, then waits while Inner runs, then carries on with its last line."),
            new PredictQuestion(
                """
                Console.WriteLine(Score(3));

                int Score(int hits)
                {
                    return Points(hits) + 1;
                }

                int Points(int hits)
                {
                    return hits * 10;
                }
                """,
                "What does this print?",
                ["31", "30", "13", "4"],
                0,
                "Points(3) hands back 30 to Score, which adds 1 and hands back 31 to WriteLine."),
            new PredictQuestion(
                """
                for (int i = 1; i <= 2; i++)
                {
                    Verse();
                }

                void Verse()
                {
                    Line();
                    Line();
                }

                void Line()
                {
                    Console.WriteLine("La!");
                }
                """,
                "How many times is La! printed?",
                ["4", "2", "3", "1"],
                0,
                "The loop calls Verse twice, and each Verse calls Line twice: 2 times 2 is 4."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Ring the bell",
                Prompt = """
                    StartDay should ring the bell between its two lines, but it never calls RingBell. Add the call inside StartDay, so the program prints:

                    ```text
                    The sun rises over Emberfall.
                    DONG! DONG! DONG!
                    The market opens.
                    ```
                    """,
                StarterCode = """
                    StartDay();

                    void StartDay()
                    {
                        Console.WriteLine("The sun rises over Emberfall.");
                        Console.WriteLine("The market opens.");
                    }

                    void RingBell()
                    {
                        Console.WriteLine("DONG! DONG! DONG!");
                    }
                    """,
                ExpectedOutput = "The sun rises over Emberfall.\nDONG! DONG! DONG!\nThe market opens.",
                MustContain = ["RingBell();"],
                Hint = "The call goes inside StartDay's body, between its two WriteLine statements.",
                Solution = """
                    StartDay();

                    void StartDay()
                    {
                        Console.WriteLine("The sun rises over Emberfall.");
                        RingBell();
                        Console.WriteLine("The market opens.");
                    }

                    void RingBell()
                    {
                        Console.WriteLine("DONG! DONG! DONG!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e2",
                Tier = ExerciseTier.Core,
                Title = "The start screen",
                Prompt = """
                    Write a method called `ShowTitle` that prints `~ EMBERFALL ~`, and a method called `ShowStartScreen` that calls ShowTitle and then prints `Press Enter to begin.` The top of your program is just one call, to ShowStartScreen:

                    ```text
                    ~ EMBERFALL ~
                    Press Enter to begin.
                    ```
                    """,
                ExpectedOutput = "~ EMBERFALL ~\nPress Enter to begin.",
                MustContain = ["void ShowTitle()", "void ShowStartScreen()", "ShowTitle();"],
                Hint = "ShowStartScreen's body has two statements: the call ShowTitle(); and a WriteLine.",
                Solution = """
                    ShowStartScreen();

                    void ShowStartScreen()
                    {
                        ShowTitle();
                        Console.WriteLine("Press Enter to begin.");
                    }

                    void ShowTitle()
                    {
                        Console.WriteLine("~ EMBERFALL ~");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e3",
                Tier = ExerciseTier.Core,
                Title = "A greater potion",
                Prompt = """
                    Write a method called `Doubled` that hands back twice the number it's given. Then write `GreaterHeal`, which hands back an amount doubled twice, by calling Doubled on what Doubled hands back. A potion heals 5, doubled once; a greater potion heals 5, doubled twice:

                    ```text
                    A potion heals 10.
                    A greater potion heals 20.
                    ```
                    """,
                ExpectedOutput = "A potion heals 10.\nA greater potion heals 20.",
                MustContain = ["int Doubled(", "int GreaterHeal("],
                MustNotContain = ["20", "* 4"],
                Hint = "Inside GreaterHeal: return Doubled(Doubled(amount));. The inner call runs first.",
                Solution = """
                    Console.WriteLine($"A potion heals {Doubled(5)}.");
                    Console.WriteLine($"A greater potion heals {GreaterHeal(5)}.");

                    int GreaterHeal(int amount)
                    {
                        return Doubled(Doubled(amount));
                    }

                    int Doubled(int amount)
                    {
                        return amount * 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e4",
                Tier = ExerciseTier.Core,
                Title = "The status line",
                Prompt = """
                    Write a method called `Bar` that takes a health from 0 to 10 and hands back a 10-character bar in square brackets: `#` for each point of health, `-` for the rest. Then write `ShowStatus`, which takes a name and a health and prints the name, the bar and the health, calling Bar for the bar. Use it for Ayla with 7 and Bram with 3:

                    ```text
                    Ayla [#######---] 7/10
                    Bram [###-------] 3/10
                    ```
                    """,
                ExpectedOutput = "Ayla [#######---] 7/10\nBram [###-------] 3/10",
                MustContain = ["string Bar(", "void ShowStatus("],
                MustNotContain = ["##"],
                Hint = "Bar builds a local string with a for loop from 1 to 10, adding # while i is no more than the health. ShowStatus puts {Bar(health)} inside its $\"...\".",
                Solution = """
                    ShowStatus("Ayla", 7);
                    ShowStatus("Bram", 3);

                    void ShowStatus(string name, int health)
                    {
                        Console.WriteLine($"{name} {Bar(health)} {health}/10");
                    }

                    string Bar(int health)
                    {
                        string bar = "[";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i <= health)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return bar + "]";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: morning and night",
                Prompt = """
                    Without looking back, write three methods. `RingBell` prints `DONG! DONG! DONG!`. `StartDay` prints `The sun rises over Emberfall.`, rings the bell and prints `The market opens.` `EndDay` prints `The market closes.`, rings the bell and prints `Night falls.` The top of the program calls StartDay, then EndDay:

                    ```text
                    The sun rises over Emberfall.
                    DONG! DONG! DONG!
                    The market opens.
                    The market closes.
                    DONG! DONG! DONG!
                    Night falls.
                    ```
                    """,
                ExpectedOutput = "The sun rises over Emberfall.\nDONG! DONG! DONG!\nThe market opens.\nThe market closes.\nDONG! DONG! DONG!\nNight falls.",
                MustContain = ["void RingBell()", "void StartDay()", "void EndDay()", "RingBell();"],
                Hint = "The bell's WriteLine is written once, in RingBell. StartDay and EndDay each call it between their own two lines.",
                Solution = """
                    StartDay();
                    EndDay();

                    void StartDay()
                    {
                        Console.WriteLine("The sun rises over Emberfall.");
                        RingBell();
                        Console.WriteLine("The market opens.");
                    }

                    void EndDay()
                    {
                        Console.WriteLine("The market closes.");
                        RingBell();
                        Console.WriteLine("Night falls.");
                    }

                    void RingBell()
                    {
                        Console.WriteLine("DONG! DONG! DONG!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Market prices",
                Prompt = """
                    Write three methods. `ItemPrice` takes a base price and a quality, and hands back the base price times the quality. `PriceWithFee` takes the same two and hands back the item's price plus the market's 2 gold fee, calling ItemPrice. `ShowItem` takes a name, a base price and a quality, and prints the name and the price with the fee. Use ShowItem for a silver ring, base 10 and quality 3, and leather boots, base 6 and quality 2:

                    ```text
                    Silver ring: 32 gold
                    Leather boots: 14 gold
                    ```
                    """,
                ExpectedOutput = "Silver ring: 32 gold\nLeather boots: 14 gold",
                MustContain = ["int ItemPrice(", "int PriceWithFee(", "void ShowItem("],
                MustNotContain = ["32", "14"],
                Hint = "PriceWithFee returns ItemPrice(baseGold, quality) + 2. ShowItem puts a call to PriceWithFee inside its $\"...\".",
                Solution = """
                    ShowItem("Silver ring", 10, 3);
                    ShowItem("Leather boots", 6, 2);

                    void ShowItem(string name, int baseGold, int quality)
                    {
                        Console.WriteLine($"{name}: {PriceWithFee(baseGold, quality)} gold");
                    }

                    int PriceWithFee(int baseGold, int quality)
                    {
                        return ItemPrice(baseGold, quality) + 2;
                    }

                    int ItemPrice(int baseGold, int quality)
                    {
                        return baseGold * quality;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The fight, in pieces",
                Prompt = """
                    Build a fight from three small methods. `IsAlive` takes a health and hands back whether it's above 0. `Strike` takes a health and a damage, and hands back the health that's left, without printing. `Fight` takes an enemy's name, its health and the damage of each hit: while the enemy is alive, it strikes and prints the enemy's health, and then it says the enemy falls. Fight a wolf with 20 health and a bat with 5, both hit for 8:

                    ```text
                    wolf: 12
                    wolf: 4
                    wolf: -4
                    The wolf falls.
                    bat: -3
                    The bat falls.
                    ```
                    """,
                ExpectedOutput = "wolf: 12\nwolf: 4\nwolf: -4\nThe wolf falls.\nbat: -3\nThe bat falls.",
                MustContain = ["bool IsAlive(", "int Strike(", "void Fight("],
                Hint = "Inside Fight: while (IsAlive(health)), then health = Strike(health, damage); and the WriteLine. Changing Fight's own parameter is fine: it's Fight's copy.",
                Solution = """
                    Fight("wolf", 20, 8);
                    Fight("bat", 5, 8);

                    void Fight(string enemy, int health, int damage)
                    {
                        while (IsAlive(health))
                        {
                            health = Strike(health, damage);
                            Console.WriteLine($"{enemy}: {health}");
                        }
                        Console.WriteLine($"The {enemy} falls.");
                    }

                    int Strike(int health, int damage)
                    {
                        return health - damage;
                    }

                    bool IsAlive(int health)
                    {
                        return health > 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's bill",
                Prompt = """
                    At the Sleeping Fox, a night costs 5 gold and a meal 3. Write `RoomCost`, which takes a number of nights and hands back their cost, and `MealCost`, which does the same for meals. `Bill` takes nights and meals and hands back the total, by calling both. `ShowBill` takes a guest's name, nights and meals, and prints the bill. Wren stays 2 nights with 3 meals, and Cole 1 night with 2 meals:

                    ```text
                    Bill for Wren
                    Room: 10 gold
                    Meals: 9 gold
                    Total: 19 gold
                    Bill for Cole
                    Room: 5 gold
                    Meals: 6 gold
                    Total: 11 gold
                    ```
                    """,
                ExpectedOutput = "Bill for Wren\nRoom: 10 gold\nMeals: 9 gold\nTotal: 19 gold\nBill for Cole\nRoom: 5 gold\nMeals: 6 gold\nTotal: 11 gold",
                MustContain = ["int RoomCost(", "int MealCost(", "int Bill(", "void ShowBill("],
                MustNotContain = ["19", "11"],
                Hint = "Bill returns RoomCost(nights) + MealCost(meals). ShowBill prints four lines, calling RoomCost, MealCost and Bill inside its $\"...\".",
                Solution = """
                    ShowBill("Wren", 2, 3);
                    ShowBill("Cole", 1, 2);

                    void ShowBill(string guest, int nights, int meals)
                    {
                        Console.WriteLine($"Bill for {guest}");
                        Console.WriteLine($"Room: {RoomCost(nights)} gold");
                        Console.WriteLine($"Meals: {MealCost(meals)} gold");
                        Console.WriteLine($"Total: {Bill(nights, meals)} gold");
                    }

                    int Bill(int nights, int meals)
                    {
                        return RoomCost(nights) + MealCost(meals);
                    }

                    int RoomCost(int nights)
                    {
                        return nights * 5;
                    }

                    int MealCost(int meals)
                    {
                        return meals * 3;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.8.d1",
                Prompt = """
                    Damage should be BaseDamage's answer, twice the might, plus the weapon's bonus: 17 for Bram. But the program prints 11, and there's no error. Fix Damage so it prints:

                    ```text
                    Bram hits for 17.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine($"Bram hits for {Damage(6, 5)}.");

                    int Damage(int might, int weaponBonus)
                    {
                        BaseDamage(might);
                        return might + weaponBonus;
                    }

                    int BaseDamage(int might)
                    {
                        return might * 2;
                    }
                    """,
                ExpectedOutput = "Bram hits for 17.",
                Hint = "Damage calls BaseDamage, but what happens to the value BaseDamage hands back?",
                Solution = """
                    Console.WriteLine($"Bram hits for {Damage(6, 5)}.");

                    int Damage(int might, int weaponBonus)
                    {
                        return BaseDamage(might) + weaponBonus;
                    }

                    int BaseDamage(int might)
                    {
                        return might * 2;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does this print?",
                """
                First();

                void First()
                {
                    Console.Write("1 ");
                    Second();
                    Console.WriteLine("3");
                }

                void Second()
                {
                    Console.Write("2 ");
                }
                """,
                ["1 2 3", "1 3 2", "2 1 3", "1 3"],
                0,
                "First writes 1, waits while Second writes 2, then finishes the line with 3."),
            new QuizQuestion(
                "While method A's call to method B is running, what is A doing?",
                null,
                ["Waiting, to carry on from the line after the call", "Running its next lines at the same time", "Starting again from its first line", "Nothing ever again: B has taken over for good"],
                0,
                "A call runs the whole of the method it calls. Only then does the caller carry on, from the line after the call."),
            new QuizQuestion(
                "Does it matter whether a method is written above or below the method that calls it?",
                null,
                ["No: the calls decide what runs when", "Yes: it must be written above the caller", "Yes: it must be written straight below the caller", "Only when it hands back a value"],
                0,
                "C# finds a method wherever it's written in the file. The order things happen in comes from the calls."),
            new QuizQuestion(
                "What does this print?",
                """
                Console.WriteLine(Total(2));

                int Total(int n)
                {
                    return Twice(n) + Twice(1);
                }

                int Twice(int n)
                {
                    return n * 2;
                }
                """,
                ["6", "4", "5", "8"],
                0,
                "Twice(2) hands back 4 and Twice(1) hands back 2, so Total hands back 6."),
            new QuizQuestion(
                "Why build a program from small methods that each do one job?",
                null,
                ["Each is easy to check on its own, and once it works you can just use its name", "C# only allows methods of a few lines", "The program needs fewer lines that way", "So the compiler can skip the methods it has seen before"],
                0,
                "Small methods are easy to test and to name. Bigger jobs are then just a few calls, which read like a plan."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.8.c1", "Can a method call other methods?", "Yes. A method body is ordinary code, so it can call any method, including ones you wrote."),
            new RecapCard("1.7.8.c2", "When A calls B, in what order do things happen?", "A runs up to the call, B runs all the way through, then A carries on from the line after the call."),
            new RecapCard("1.7.8.c3", "Why give each method one job?", "Small methods are easy to check on their own, and bigger jobs are built by calling them."),
        ],
    };

    private static LessonContent ShortMethodsWithArrows() => new()
    {
        LessonId = "1.7.9",
        Concept = """
            Many of the methods you've written have just one line inside: `return health > 0;`, `return might * 2;`. C# has a shorter way to write them. When a method's body is a single expression, you can leave out the braces and the word return, and write the whole method on one line with `=>`:

            ```
            int CriticalDamage(int baseDamage) => baseDamage * 2;
            ```

            That's an **expression-bodied method**: a method whose body is one expression, written after `=>`. It means exactly the same as the long form. Think of the label on a jar: "This jar contains salt" and "Salt" tell you the same thing, and the label is quicker to read.

            **Long and short, side by side:**

            ```
            Console.WriteLine(LongCrit(6));
            Console.WriteLine(ShortCrit(6));

            int LongCrit(int baseDamage)
            {
                return baseDamage * 2;
            }

            int ShortCrit(int baseDamage) => baseDamage * 2;
            ```

            ```text
            12
            12
            ```

            **Piece by piece:**

            - The start is the same as always: the return type, the name and the parameters.
            - `=>` is an equals sign and a greater-than sign typed together, with no space between. It separates the method's first line from its expression.
            - After it comes one expression, whose value the method hands back. There's no `return`: the value is handed back anyway.
            - A semicolon ends the line. There are no braces.

            **Question methods fit too:** `bool IsAlive(int health) => health > 0;`

            **Void methods fit too.** When a void method's whole job is one call, it can be one line: `void Cheer() => Console.WriteLine("Huzzah!");`. Nothing is handed back: the call just runs.

            **When to use it.** Use => when the whole method is one expression, and braces for anything more. An if statement, a loop, a local variable or a second statement all need a block, so a method with any of those keeps its braces.

            **The rules:**

            1. After `=>` comes exactly one expression, then a semicolon.
            2. There are no braces and no `return`.
            3. A method with a return type hands back the expression's value. A void method just runs it.

            **Common mistakes:**

            - Writing return after `=>`. `int Twice(int n) => return n * 2;` is **CS1525**, Invalid expression term 'return'. The `=>` already hands the value back, so delete `return`.
            - Trying to fit a statement, such as an if statement, after `=>`. A statement isn't an expression, so it doesn't fit there. Write the method with braces instead.
            """,
        UnderTheHood = """
            The compiler turns an expression-bodied method into exactly the same thing as the long form. For `int ShortCrit(int baseDamage) => baseDamage * 2;`, it makes a body holding `return baseDamage * 2;`, and for a void method, a body holding the one call. So there's no difference in speed or in what the program does: the short form is there purely for the people reading the code.

            Professional C# code uses => for one-line methods and braces for everything else. Small helpers such as IsAlive or CanAfford are nearly always written this way, so you'll see it everywhere.

            You'll meet => again later, in switch expressions (lesson 1.12.2) and in other places, always leading to an expression.
            """,
        Examples =
        [
            new WorkedExample(
                "Long and short",
                """
                Console.WriteLine(LongCrit(6));
                Console.WriteLine(ShortCrit(6));

                int LongCrit(int baseDamage)
                {
                    return baseDamage * 2;
                }

                int ShortCrit(int baseDamage) => baseDamage * 2;
                """,
                """
                Both lines print 12. The two methods are the same method, written two ways: four lines with braces and return, or one line with =>.

                In ShortCrit, everything after `=>` is the expression, `baseDamage * 2`, and its value is what the method hands back.

                **Try this:** write a third version, `TripleCrit`, on one line, that hands back three times the damage.
                """),
            new WorkedExample(
                "A toolbox of one-liners",
                """
                int heroHealth = 14;
                Console.WriteLine($"Alive: {IsAlive(heroHealth)}");
                Console.WriteLine($"Health at level 4: {MaxHealth(4, 3)}");
                Shout("victory");

                bool IsAlive(int health) => health > 0;

                int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;

                void Shout(string word) => Console.WriteLine(word.ToUpper() + "!");
                """,
                """
                This prints `Alive: True`, `Health at level 4: 136` and `VICTORY!`

                Three methods, three lines. IsAlive hands back a bool, MaxHealth an int, and Shout is void: its expression is a call to WriteLine, which just runs.

                **Try this:** add `int Heal(int health) => health + 10;` and print `Heal(heroHealth)`.
                """),
            new WorkedExample(
                "When braces are better",
                """
                Console.WriteLine(Rank(3));
                Console.WriteLine(Rank(12));

                string Rank(int level)
                {
                    if (level >= 10)
                    {
                        return "Veteran";
                    }
                    return "Recruit";
                }
                """,
                """
                This prints `Recruit` and then `Veteran`.

                Rank needs an if statement, and an if statement isn't an expression, so this method keeps its braces. That's fine: => is for methods that really are one expression, not a rule that every method must be short.

                Lesson 1.12.1 shows an operator that chooses between two values inside an expression, which would let Rank fit on one line too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Gold(3) + Gold(2));

                int Gold(int chests) => chests * 25;
                """,
                "What does this print?",
                ["125", "75", "50", "7525"],
                0,
                "Gold(3) hands back 75 and Gold(2) hands back 50. They're numbers, so + adds them."),
            new PredictQuestion(
                """
                Greet("Bram");

                void Greet(string name) => Console.WriteLine($"Hail, {name}!");
                """,
                "What does this print?",
                ["Hail, Bram!", "Nothing: a void method can't use =>", "Hail, name!", "Error CS1525"],
                0,
                "A void method can use => when its whole job is one call. Calling Greet runs that call."),
            new PredictQuestion(
                """
                Console.WriteLine(Bonus(4));

                int Bonus(int level) => return level * 5;
                """,
                "What happens when you run this?",
                ["Error CS1525: Invalid expression term 'return'", "It prints 20", "It prints 4", "It prints level * 5"],
                0,
                "After => comes an expression, and return isn't one. Delete return, and it prints 20."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it short",
                Prompt = """
                    Rewrite `CriticalDamage` on one line, with `=>`. The output stays the same:

                    ```text
                    Critical hit: 18 damage!
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"Critical hit: {CriticalDamage(9)} damage!");

                    int CriticalDamage(int baseDamage)
                    {
                        return baseDamage * 2;
                    }
                    """,
                ExpectedOutput = "Critical hit: 18 damage!",
                MustContain = ["=>"],
                MustNotContain = ["return"],
                Hint = "Keep the first line, then put => and the expression from the return statement, with a semicolon. The braces and return go.",
                Solution = """
                    Console.WriteLine($"Critical hit: {CriticalDamage(9)} damage!");

                    int CriticalDamage(int baseDamage) => baseDamage * 2;
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Triple loot",
                Prompt = """
                    Write a one-line method called `TripleLoot` that hands back three times the gold it's given. Use it on 15 gold:

                    ```text
                    Loot: 45 gold
                    ```
                    """,
                ExpectedOutput = "Loot: 45 gold",
                MustContain = ["int TripleLoot(", "=>"],
                MustNotContain = ["return", "45"],
                Hint = "int TripleLoot(int gold) => gold * 3;",
                Solution = """
                    Console.WriteLine($"Loot: {TripleLoot(15)} gold");

                    int TripleLoot(int gold) => gold * 3;
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Is it night?",
                Prompt = """
                    Write a one-line method called `IsNight` that takes an hour from 0 to 23 and hands back whether it's night: 20 or later, or before 6. Ask it about three hours:

                    ```text
                    Is hour 22 night? True
                    Is hour 12 night? False
                    Is hour 3 night? True
                    ```
                    """,
                ExpectedOutput = "Is hour 22 night? True\nIs hour 12 night? False\nIs hour 3 night? True",
                MustContain = ["bool IsNight(", "=>"],
                MustNotContain = ["return", "True", "False"],
                Hint = "The expression after => is a condition with ||: hour >= 20 || hour < 6.",
                Solution = """
                    Console.WriteLine($"Is hour 22 night? {IsNight(22)}");
                    Console.WriteLine($"Is hour 12 night? {IsNight(12)}");
                    Console.WriteLine($"Is hour 3 night? {IsNight(3)}");

                    bool IsNight(int hour) => hour >= 20 || hour < 6;
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Make way",
                Prompt = """
                    Write a one-line void method called `Announce` that takes a name and prints `Make way for` the name and `!`. Call it for Ayla and then Cole:

                    ```text
                    Make way for Ayla!
                    Make way for Cole!
                    ```
                    """,
                ExpectedOutput = "Make way for Ayla!\nMake way for Cole!",
                MustContain = ["void Announce(", "=>"],
                MustNotContain = ["for Ayla", "for Cole"],
                Hint = "After =>, the expression is the call to Console.WriteLine, with $\"...\" in its brackets.",
                Solution = """
                    Announce("Ayla");
                    Announce("Cole");

                    void Announce(string name) => Console.WriteLine($"Make way for {name}!");
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three one-liners",
                Prompt = """
                    Without looking back, write three one-line methods: `IsAlive`, which hands back whether a health is above 0; `Heal`, which hands back a health plus 10; and `Cheer`, which prints `Huzzah!`. Print `IsAlive(0)` and `Heal(25)`, then call Cheer:

                    ```text
                    False
                    35
                    Huzzah!
                    ```
                    """,
                ExpectedOutput = "False\n35\nHuzzah!",
                MustContain = ["bool IsAlive(", "int Heal(", "void Cheer()"],
                MustNotContain = ["return", "{"],
                Hint = "Each method is one line: its first line, =>, an expression and a semicolon. No braces anywhere.",
                Solution = """
                    Console.WriteLine(IsAlive(0));
                    Console.WriteLine(Heal(25));
                    Cheer();

                    bool IsAlive(int health) => health > 0;

                    int Heal(int health) => health + 10;

                    void Cheer() => Console.WriteLine("Huzzah!");
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Short where it fits",
                Prompt = """
                    Rewrite every method in this program that can be one line with `=>`, and leave the one that can't with its braces. The output stays the same:

                    ```text
                    [##--------] 18/84
                    ```
                    """,
                StarterCode = """
                    int heroHealth = 18;
                    if (IsAlive(heroHealth))
                    {
                        DrawBar(heroHealth, MaxHealth(1, 2));
                    }

                    bool IsAlive(int health)
                    {
                        return health > 0;
                    }

                    int MaxHealth(int level, int vigour)
                    {
                        return 50 + level * 14 + vigour * 10;
                    }

                    void DrawBar(int health, int maxHealth)
                    {
                        Console.Write("[");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * maxHealth <= health * 10)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write("-");
                            }
                        }
                        Console.WriteLine($"] {health}/{maxHealth}");
                    }
                    """,
                ExpectedOutput = "[##--------] 18/84",
                MustContain = ["=>", "void DrawBar("],
                MustNotContain = ["return"],
                Hint = "IsAlive and MaxHealth are each one return statement, so they fit. DrawBar has a loop, so it keeps its braces.",
                Solution = """
                    int heroHealth = 18;
                    if (IsAlive(heroHealth))
                    {
                        DrawBar(heroHealth, MaxHealth(1, 2));
                    }

                    bool IsAlive(int health) => health > 0;

                    int MaxHealth(int level, int vigour) => 50 + level * 14 + vigour * 10;

                    void DrawBar(int health, int maxHealth)
                    {
                        Console.Write("[");
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * maxHealth <= health * 10)
                            {
                                Console.Write("#");
                            }
                            else
                            {
                                Console.Write("-");
                            }
                        }
                        Console.WriteLine($"] {health}/{maxHealth}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Price labels",
                Prompt = """
                    Write two one-line methods. `Price` takes a base price and a quality and hands back their product. `Label` takes an item's name, base price and quality, and hands back text with the name and the price, calling Price. Print labels for an iron helm, base 8 and quality 2, and an elven cloak, base 15 and quality 4:

                    ```text
                    Iron helm: 16 gold
                    Elven cloak: 60 gold
                    ```
                    """,
                ExpectedOutput = "Iron helm: 16 gold\nElven cloak: 60 gold",
                MustContain = ["string Label(", "int Price(", "=>"],
                MustNotContain = ["return", "16", "60"],
                Hint = "Label's expression is a $\"...\" with {Price(baseGold, quality)} inside it.",
                Solution = """
                    Console.WriteLine(Label("Iron helm", 8, 2));
                    Console.WriteLine(Label("Elven cloak", 15, 4));

                    int Price(int baseGold, int quality) => baseGold * quality;

                    string Label(string item, int baseGold, int quality) => $"{item}: {Price(baseGold, quality)} gold";
                    """,
            },
            new Exercise
            {
                Id = "1.7.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A hero's sheet",
                Prompt = """
                    Bram has 3 vigour and 5 might. Write three one-line methods: `MaxHealth`, from a level and a vigour (50, plus 14 for every level, plus 10 for every point of vigour); `Damage`, from might (might times 2, plus 3); and `IsVeteran`, whether a level is 10 or more. Your program asks for Bram's level, then prints his sheet. The check types `7`, so the output should be:

                    ```text
                    What level is Bram?
                    Bram, level 7
                    Health: 178
                    Damage: 13
                    Veteran: False
                    ```
                    """,
                Input = ["7"],
                ExpectedOutput = "What level is Bram?\nBram, level 7\nHealth: 178\nDamage: 13\nVeteran: False",
                MustContain = ["=>", "int.Parse("],
                MustNotContain = ["return", "178", "13", "False"],
                Hint = "Parse the level into an int, then print four lines, calling MaxHealth(level, 3), Damage(5) and IsVeteran(level) inside $\"...\".",
                Solution = """
                    Console.WriteLine("What level is Bram?");
                    int level = int.Parse(Console.ReadLine() ?? "");
                    Console.WriteLine($"Bram, level {level}");
                    Console.WriteLine($"Health: {MaxHealth(level, 3)}");
                    Console.WriteLine($"Damage: {Damage(5)}");
                    Console.WriteLine($"Veteran: {IsVeteran(level)}");

                    int MaxHealth(int heroLevel, int vigour) => 50 + heroLevel * 14 + vigour * 10;

                    int Damage(int might) => might * 2 + 3;

                    bool IsVeteran(int heroLevel) => heroLevel >= 10;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.9.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS1525**: Invalid expression term 'return'. Fix it so it prints:

                    ```text
                    Level 4 bonus: 20
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine($"Level 4 bonus: {Bonus(4)}");

                    int Bonus(int level) => return level * 5;
                    """,
                ExpectedOutput = "Level 4 bonus: 20",
                Hint = "After => comes an expression, and its value is handed back anyway. Which word doesn't belong there?",
                Solution = """
                    Console.WriteLine($"Level 4 bonus: {Bonus(4)}");

                    int Bonus(int level) => level * 5;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an expression-bodied method?",
                null,
                ["A method written on one line with =>, whose body is a single expression", "A method with no parameters", "A method that can only print", "A method that hands back the text of an expression"],
                0,
                "After => comes one expression. A method with a return type hands back its value; a void method just runs it."),
            new QuizQuestion(
                "Which method does exactly the same as int Twice(int n) { return n * 2; } ?",
                null,
                ["int Twice(int n) => n * 2;", "int Twice(int n) => return n * 2;", "int Twice(int n) => { n * 2 }", "int Twice => n * 2;"],
                0,
                "The first line stays the same, then => and the expression. No return, no braces, and the parameters are still needed."),
            new QuizQuestion(
                "Can a method whose body needs an if statement be written with =>?",
                null,
                ["Not with what you know so far: an if statement isn't an expression, so the method needs braces", "Yes, always", "Yes, as long as the if statement has an else", "Only if the method is void"],
                0,
                "Only one expression can follow =>. A method that needs a statement such as if keeps its braces."),
            new QuizQuestion(
                "What does this print?",
                """
                Cheer();
                Cheer();

                void Cheer() => Console.WriteLine("Huzzah!");
                """,
                ["Huzzah! twice", "Huzzah! once", "Nothing: a void method can't use =>", "Error CS1525"],
                0,
                "Each call runs the method's one expression, a call to WriteLine."),
            new QuizQuestion(
                "Is a method written with => faster than the same method written with braces?",
                null,
                ["No: the compiler turns both into the same thing", "Yes, because it's shorter", "No: it's slower", "Only when it hands back a bool"],
                0,
                "The short form is just another way to write the same method. It's for readers, not for speed."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.9.c1", "How do you write int Twice(int n) { return n * 2; } on one line?", "int Twice(int n) => n * 2;"),
            new RecapCard("1.7.9.c2", "When can a method be written with =>?", "When its whole body is one expression. A method that needs a statement, such as an if statement or a loop, keeps its braces."),
            new RecapCard("1.7.9.c3", "After =>, what does CS1525 Invalid expression term 'return' usually mean?", "You wrote return after =>. Delete it: the expression's value is handed back anyway."),
        ],
    };

    private static LessonContent OptionalAndNamedArguments() => new()
    {
        LessonId = "1.7.10",
        Concept = """
            Some arguments are nearly always the same. A rest at the inn is usually one night, and a sword swing usually isn't a critical. Writing `Rest(1)` every time is tiresome, and it hides the calls that really are different.

            So C# lets a parameter come with a value already given: an **optional parameter**. A call can leave its argument out, and the method uses the value given. It's like ordering "a pie" at an inn: unless you say otherwise, you get the usual.

            **An optional parameter:**

            ```
            Rest();
            Rest(3);

            void Rest(int nights = 1)
            {
                Console.WriteLine($"You rest. Nights: {nights}");
            }
            ```

            ```text
            You rest. Nights: 1
            You rest. Nights: 3
            ```

            **Piece by piece:**

            - `int nights = 1` is a parameter with a value already given, called its default: an `=` and a value after the name.
            - `Rest()` leaves the argument out, so `nights` is 1.
            - `Rest(3)` gives one, so `nights` is 3. An argument that's given always wins.

            **Optional parameters go last.** Required parameters, the ones without a default, come first, and optional ones after them: `void Travel(string place, int days = 1, bool onHorse = false)`. The default must be a value written in the code, such as 1, "wolf" or false, not a variable.

            **Named arguments.** Any argument can be written with its parameter's name and a colon in front of it, as in `Travel("Ashford", days: 3)`. That's a **named argument**, and it does two jobs:

            - It makes a call explain itself. `Travel("Ashford", 3, true)` makes you look up what 3 and true mean, but `Travel("Ashford", days: 3, onHorse: true)` tells you.
            - It lets you skip an optional parameter in the middle. `Travel("Ashford", onHorse: true)` gives onHorse and leaves days at its default, which you couldn't do by position alone.

            Named arguments can even come in a different order from the parameters, because each one says where it goes. Write the arguments without names first, in order, and the named ones after them.

            **The rules:**

            1. Give a parameter a default with `=` to make it optional. Optional parameters come after the required ones.
            2. A call can leave out any optional argument, and the default is used.
            3. A named argument is the parameter's name, a colon, then the value.
            4. Write the arguments without names first, then the named ones.

            **Common mistakes:**

            - An optional parameter before a required one: **CS1737**, Optional parameters must appear after all required parameters.
            - A name that doesn't match a parameter, as in `Travel("Ashford", day: 3)`: **CS1739**, The best overload for 'Travel' does not have a parameter named 'day'. Check the spelling against the method.
            - Leaving out a required argument is still **CS7036**. Only parameters with a default can be left out.
            """,
        UnderTheHood = """
            Defaults aren't worked out while the program runs. The compiler fills them in at each call, so `Rest()` is turned into exactly the same thing as `Rest(1)`. That's why a default has to be a value written in the code, known before the program ever runs, rather than a variable, whose value only exists later.

            The compiler sorts out named arguments too. It matches each name to its parameter, works out the arguments in the order you wrote them, and hands them over in the method's own order. The method can't tell whether its arguments were named or not.

            Professional programmers name an argument whenever its meaning isn't obvious from the call, above all for true and false. `Travel("Ashford", 3, true)` makes a reader stop and look up the method. With names, the call reads like a sentence.
            """,
        Examples =
        [
            new WorkedExample(
                "One night, unless you say",
                """
                Rest();
                Rest(3);

                void Rest(int nights = 1)
                {
                    Console.WriteLine($"You rest. Nights: {nights}");
                }
                """,
                """
                The first call gives no argument, so `nights` takes its default, 1. The second gives 3, so `nights` is 3.

                The common case, one night, needs nothing but the method's name. Only the unusual case says more.

                **Try this:** change the default to 2, and run it. The first line changes; the second doesn't, because it gives its own argument.
                """),
            new WorkedExample(
                "Names make calls readable",
                """
                Travel("Ashford");
                Travel("Greywater", 3);
                Travel("the Ember Peaks", days: 5, onHorse: true);
                Travel("Ashford", onHorse: true);

                void Travel(string place, int days = 1, bool onHorse = false)
                {
                    string how = "walk";
                    if (onHorse)
                    {
                        how = "ride";
                    }
                    Console.WriteLine($"You {how} to {place}. Days on the road: {days}");
                }
                """,
                """
                This prints four journeys:

                - `Travel("Ashford")` uses both defaults: walk, for 1 day.
                - `Travel("Greywater", 3)` gives days by position and leaves onHorse at false.
                - The third call names both optional arguments, so it reads like a sentence.
                - The last call names only onHorse, skipping days, which stays at 1.

                **Try this:** change the third call to `Travel("the Ember Peaks", 5, true)`. It still works, but which call is easier to understand at a glance?
                """),
            new WorkedExample(
                "Any order you like",
                """
                ShowHit(attacker: "Ayla", target: "wolf", damage: 7);
                ShowHit(damage: 12, target: "troll", attacker: "Bram");

                void ShowHit(string attacker, string target, int damage)
                {
                    Console.WriteLine($"{attacker} hits the {target} for {damage} damage.");
                }
                """,
                """
                This prints `Ayla hits the wolf for 7 damage.` and `Bram hits the troll for 12 damage.`

                In lesson 1.7.4, swapping arguments was a bug. With names, the order doesn't matter, because each argument says which parameter it's for. The second call lists them backwards and still comes out right.

                **Try this:** misspell one name, such as `atacker:`, and read the **CS1739** error.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Shout();
                Shout("retreat");

                void Shout(string word = "charge")
                {
                    Console.WriteLine(word.ToUpper() + "!");
                }
                """,
                "What does this print?",
                ["CHARGE! then RETREAT!", "RETREAT! twice", "! then RETREAT!", "Error CS7036 on the first call"],
                0,
                "The first call leaves the argument out, so word takes its default, \"charge\". The second gives its own."),
            new PredictQuestion(
                """
                Buy("rope", count: 3);

                void Buy(string item, int price = 2, int count = 1)
                {
                    Console.WriteLine($"{count} {item}: {price * count} gold");
                }
                """,
                "What does this print?",
                ["3 rope: 6 gold", "1 rope: 3 gold", "3 rope: 3 gold", "Error: count isn't the second parameter"],
                0,
                "The named argument puts 3 into count, and price keeps its default of 2. 2 times 3 is 6."),
            new PredictQuestion(
                """
                Camp("the old mill");

                void Camp(int hours = 8, string place)
                {
                    Console.WriteLine($"You camp at {place} for {hours} hours.");
                }
                """,
                "What happens when you run this?",
                ["Error CS1737: optional parameters must come after the required ones", "It prints You camp at the old mill for 8 hours.", "Error CS7036: hours is missing", "It prints You camp at  for 8 hours."],
                0,
                "hours has a default but place doesn't, and the optional one comes first. The compiler won't accept that order."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Usually one night",
                Prompt = """
                    This program won't run: Sharpen reports **CS7036** for the first call. Most rests are one night, so make `nights` an optional parameter with a default of 1, without changing the calls:

                    ```text
                    You rest. Nights: 1
                    You rest. Nights: 3
                    ```
                    """,
                StarterCode = """
                    Rest();
                    Rest(3);

                    void Rest(int nights)
                    {
                        Console.WriteLine($"You rest. Nights: {nights}");
                    }
                    """,
                ExpectedOutput = "You rest. Nights: 1\nYou rest. Nights: 3",
                MustContain = ["Rest();", "int nights = 1"],
                Hint = "The default goes in the method's brackets, after the parameter's name: = 1.",
                Solution = """
                    Rest();
                    Rest(3);

                    void Rest(int nights = 1)
                    {
                        Console.WriteLine($"You rest. Nights: {nights}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Welcome, traveller",
                Prompt = """
                    Write a method called `Greet` whose one parameter, a name, is optional, with the default `traveller`. Call it once without an argument and once for Ayla:

                    ```text
                    Welcome, traveller!
                    Welcome, Ayla!
                    ```
                    """,
                ExpectedOutput = "Welcome, traveller!\nWelcome, Ayla!",
                MustContain = ["= \"traveller\""],
                MustNotContain = ["Welcome, traveller", "Welcome, Ayla"],
                Hint = "void Greet(string name = \"traveller\"). The first call is just Greet();.",
                Solution = """
                    Greet();
                    Greet("Ayla");

                    void Greet(string name = "traveller")
                    {
                        Console.WriteLine($"Welcome, {name}!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Say who's who",
                Prompt = """
                    Write a method called `ShowHit` with three parameters: the attacker, the target and the damage. Call it twice, naming all three arguments in each call, and putting damage first:

                    ```text
                    Wren hits the bat for 2 damage.
                    Cole hits the ogre for 20 damage.
                    ```
                    """,
                ExpectedOutput = "Wren hits the bat for 2 damage.\nCole hits the ogre for 20 damage.",
                MustContain = ["attacker:", "target:", "damage:"],
                MustNotContain = ["Wren hits", "Cole hits"],
                Hint = "A named argument is the parameter's name, a colon and the value: damage: 2, target: \"bat\", attacker: \"Wren\".",
                Solution = """
                    ShowHit(damage: 2, target: "bat", attacker: "Wren");
                    ShowHit(damage: 20, target: "ogre", attacker: "Cole");

                    void ShowHit(string attacker, string target, int damage)
                    {
                        Console.WriteLine($"{attacker} hits the {target} for {damage} damage.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Usually 10",
                Prompt = """
                    Write a one-line method called `Heal` that takes a health and an amount, and hands back the health plus the amount. The amount is optional, with a default of 10. Use it on 30 health, once with the default and once with 25:

                    ```text
                    A potion: 40 health
                    A greater potion: 55 health
                    ```
                    """,
                ExpectedOutput = "A potion: 40 health\nA greater potion: 55 health",
                MustContain = ["= 10"],
                MustNotContain = ["40", "55"],
                Hint = "int Heal(int health, int amount = 10) => health + amount;. The first call is Heal(30).",
                Solution = """
                    Console.WriteLine($"A potion: {Heal(30)} health");
                    Console.WriteLine($"A greater potion: {Heal(30, 25)} health");

                    int Heal(int health, int amount = 10) => health + amount;
                    """,
            },
            new Exercise
            {
                Id = "1.7.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: travel",
                Prompt = """
                    Without looking back, write a method called `Travel` with a place, an optional number of days (default 1) and an optional bool for riding (default false). It prints `walk` or `ride`, the place and the days, as below. Make three calls: Ashford with the defaults, Greywater for 4 days, and Ashford on horseback, naming that argument:

                    ```text
                    You walk to Ashford. Days on the road: 1
                    You walk to Greywater. Days on the road: 4
                    You ride to Ashford. Days on the road: 1
                    ```
                    """,
                ExpectedOutput = "You walk to Ashford. Days on the road: 1\nYou walk to Greywater. Days on the road: 4\nYou ride to Ashford. Days on the road: 1",
                MustContain = ["onHorse: true", "= false"],
                MustNotContain = ["You walk to", "You ride to"],
                Hint = "Start a local string at \"walk\" and change it to \"ride\" when onHorse is true. The last call skips days by naming onHorse.",
                Solution = """
                    Travel("Ashford");
                    Travel("Greywater", 4);
                    Travel("Ashford", onHorse: true);

                    void Travel(string place, int days = 1, bool onHorse = false)
                    {
                        string how = "walk";
                        if (onHorse)
                        {
                            how = "ride";
                        }
                        Console.WriteLine($"You {how} to {place}. Days on the road: {days}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Required first",
                Prompt = """
                    This program won't run. Sharpen reports **CS1737**: Optional parameters must appear after all required parameters. Swap Camp's parameters so the optional one comes last, and change the first call to match, so it prints:

                    ```text
                    You camp at the old mill for 6 hours.
                    You camp at a cave for 8 hours.
                    ```
                    """,
                StarterCode = """
                    Camp(6, "the old mill");
                    Camp(place: "a cave");

                    void Camp(int hours = 8, string place)
                    {
                        Console.WriteLine($"You camp at {place} for {hours} hours.");
                    }
                    """,
                ExpectedOutput = "You camp at the old mill for 6 hours.\nYou camp at a cave for 8 hours.",
                MustContain = ["string place, int hours = 8"],
                Hint = "Arguments without names go in the parameters' order, so after the swap, the place comes first in the first call. The second call names its argument, so it doesn't need to change.",
                Solution = """
                    Camp("the old mill", 6);
                    Camp(place: "a cave");

                    void Camp(string place, int hours = 8)
                    {
                        Console.WriteLine($"You camp at {place} for {hours} hours.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The potion seller",
                Prompt = """
                    Write a one-line method called `PotionCost` where every parameter is optional: the count (default 1), the price of one (default 12) and a discount (default 0). It hands back the count times the price, minus the discount. Make four calls, using named arguments for the last two:

                    ```text
                    One potion: 12 gold
                    Three potions: 36 gold
                    Three potions, 6 gold off: 30 gold
                    One cheap potion: 8 gold
                    ```
                    """,
                ExpectedOutput = "One potion: 12 gold\nThree potions: 36 gold\nThree potions, 6 gold off: 30 gold\nOne cheap potion: 8 gold",
                MustContain = ["discount: 6", "price: 8"],
                MustNotContain = ["36", "30"],
                Hint = "The calls are PotionCost(), PotionCost(3), PotionCost(3, discount: 6) and PotionCost(price: 8).",
                Solution = """
                    Console.WriteLine($"One potion: {PotionCost()} gold");
                    Console.WriteLine($"Three potions: {PotionCost(3)} gold");
                    Console.WriteLine($"Three potions, 6 gold off: {PotionCost(3, discount: 6)} gold");
                    Console.WriteLine($"One cheap potion: {PotionCost(price: 8)} gold");

                    int PotionCost(int count = 1, int price = 12, int discount = 0) => count * price - discount;
                    """,
            },
            new Exercise
            {
                Id = "1.7.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Training strikes",
                Prompt = """
                    Write a method called `Attack` that takes might, an optional weapon bonus (default 0) and an optional bool for a critical (default false). The damage is might times 2 plus the weapon bonus, doubled if it's a critical. A hero with 4 might punches, swings a sword with a bonus of 5, and lands a critical with the sword. Name the optional arguments in every call, and add up the total:

                    ```text
                    Punch: 8 damage
                    Sword: 13 damage
                    Critical sword: 26 damage
                    Total: 47 damage
                    ```
                    """,
                ExpectedOutput = "Punch: 8 damage\nSword: 13 damage\nCritical sword: 26 damage\nTotal: 47 damage",
                MustContain = ["critical: true", "bool critical = false", "weaponBonus: 5"],
                MustNotContain = ["47", "26"],
                Hint = "Inside Attack, work the damage out in a local variable, double it in an if statement when critical is true, then return it. Store the three answers to add them up.",
                Solution = """
                    int punch = Attack(4);
                    int swing = Attack(4, weaponBonus: 5);
                    int crit = Attack(4, weaponBonus: 5, critical: true);
                    Console.WriteLine($"Punch: {punch} damage");
                    Console.WriteLine($"Sword: {swing} damage");
                    Console.WriteLine($"Critical sword: {crit} damage");
                    Console.WriteLine($"Total: {punch + swing + crit} damage");

                    int Attack(int might, int weaponBonus = 0, bool critical = false)
                    {
                        int damage = might * 2 + weaponBonus;
                        if (critical)
                        {
                            damage *= 2;
                        }
                        return damage;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.10.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS1739**: The best overload for 'Travel' does not have a parameter named 'day'. Fix it so it prints:

                    ```text
                    You travel to Ashford. Days on the road: 2
                    ```
                    """,
                BrokenCode = """
                    Travel("Ashford", day: 2);

                    void Travel(string place, int days = 1)
                    {
                        Console.WriteLine($"You travel to {place}. Days on the road: {days}");
                    }
                    """,
                ExpectedOutput = "You travel to Ashford. Days on the road: 2",
                Hint = "A named argument must use the parameter's name exactly. Compare the call with the method's brackets.",
                Solution = """
                    Travel("Ashford", days: 2);

                    void Travel(string place, int days = 1)
                    {
                        Console.WriteLine($"You travel to {place}. Days on the road: {days}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an optional parameter?",
                null,
                ["A parameter with a value already given, so a call can leave its argument out", "A parameter the method is allowed to ignore", "A parameter that can hold any type", "The last argument in a call"],
                0,
                "A default, written with =, makes the parameter optional. Calls that leave it out get the default."),
            new QuizQuestion(
                "What is a named argument?",
                null,
                ["An argument written with its parameter's name, like days: 3", "A variable used as an argument", "An argument in double quotes", "The name of the method being called"],
                0,
                "The parameter's name and a colon say exactly which parameter the value is for, whatever its position."),
            new QuizQuestion(
                "Which method's first line is allowed?",
                null,
                ["void Camp(string place, int hours = 8)", "void Camp(int hours = 8, string place)", "void Camp(string place = \"cave\", int hours)", "void Camp(string place, int hours =)"],
                0,
                "Optional parameters must come after the required ones (CS1737), and a default needs a value after the =."),
            new QuizQuestion(
                "What does this print?",
                """
                Buy("rope");

                void Buy(string item, int count = 1, int price = 2)
                {
                    Console.WriteLine($"{count} {item}: {count * price} gold");
                }
                """,
                ["1 rope: 2 gold", "0 rope: 0 gold", "Nothing: error CS7036", "rope: 2 gold"],
                0,
                "Both optional arguments are left out, so count is 1 and price is 2."),
            new QuizQuestion(
                "The method is void Travel(string place, int days = 1, bool onHorse = false). Which call rides for 1 day?",
                null,
                ["Travel(\"Ashford\", onHorse: true);", "Travel(\"Ashford\", true);", "Travel(onHorse: true);", "Travel(\"Ashford\", days, true);"],
                0,
                "Naming onHorse skips days, which keeps its default. Without a name, true would go into days (CS1503), place can't be left out, and days on its own isn't a value."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.10.c1", "How do you make a parameter optional?", "Give it a default with =, as in int nights = 1, after the required parameters. Calls can then leave it out."),
            new RecapCard("1.7.10.c2", "What does Travel(\"Ashford\", onHorse: true) do?", "It gives onHorse by name, so days, which comes between them, keeps its default."),
            new RecapCard("1.7.10.c3", "Why name an argument such as true or 3?", "So the call explains itself: a reader can see what each value means without looking up the method."),
        ],
    };

    private static LessonContent ProjectTrainingDummyInMethods() => new()
    {
        LessonId = "1.7.11",
        Concept = """
            In unit 1.5 you built the training yard as one long program. It worked, but everything was tangled together: the bar's loop sat in the middle of the attack loop, and you had to read the whole program to find anything. In this project you'll build it again, from an empty file, out of methods. Each part of the yard becomes a small command with a name, and the top of the program reads like the plan.

            **What you'll build.** The same training yard:

            - `jab` does 4 damage, `swing` does 7, and `smash` does 11.
            - The dummy starts with 40 straw. After each hit, a bar shows what's left: 10 characters, each standing for 4 straw.
            - Anything else makes the sergeant shake his head, and doesn't use up a turn.
            - `quit` lowers your sword and ends the session early.
            - At the end of a session, a report says whether the dummy toppled, and gives the total damage and your best hit.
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

            **The methods.** Each one uses a lesson from this unit:

            - `ShowTitle` prints the title, in one line with =>.
            - `DummyBar` hands back the bar for some straw, built in a local variable.
            - `AskForAttack` asks for an attack and hands back what was typed.
            - `AttackDamage` hands back an attack's damage, and 0 for one it doesn't know.
            - `IsKnownAttack` and `IsStanding` answer yes-or-no questions, one line each.
            - `ShowReport` prints the report. Whether the dummy toppled is an optional parameter, given by name.
            - `RunSession` runs one whole session by calling the others.

            **The plan.** You'll build it in eight steps, running it after each one:

            1. Write ShowTitle and DummyBar, and test the bar.
            2. Write AskForAttack and AttackDamage, and play one attack.
            3. Repeat the attack until the dummy falls, with IsStanding.
            4. Turn away unknown attacks, with IsKnownAttack.
            5. Let the player quit.
            6. Keep a total and a best hit, and print them with ShowReport.
            7. Move the whole session into RunSession.
            8. Train again, with a do-while loop around RunSession.

            Every step uses what this unit taught, with the loops and decisions from units 1.4 and 1.5, and nothing new.
            """,
        UnderTheHood = """
            Taking a program that works and rebuilding it in better shape, without changing what it does, is something programmers do all the time. Lesson 1.19.4 gives it a name. Here's how they go about it, and why this project's steps come in this order.

            **Pull out the parts with clear jobs first.** The bar has one job and needs only the straw, so it makes an easy first method. It can be tested on its own, with any number you like, before any fighting exists.

            **Let each method do one thing.** AttackDamage only works out damage: it doesn't print or read anything. That's why IsKnownAttack can use it: an attack is known if its damage isn't 0. The list of attacks is written once, in one place.

            **Keep every step runnable.** After each step the program runs and prints something you can check. If a step breaks it, the mistake is in that step.

            **Move code into a method last.** In step 7 the whole session moves into RunSession, and its variables become local variables. The output doesn't change at all, and that's the test: a rebuild changes how the code reads, never what it does.

            **Read the top of the finished program.** It's a handful of lines: show the title, run sessions while the player wants more, say how many there were. All the detail lives in methods whose names say what they do.
            """,
        Examples =
        [
            new WorkedExample(
                "Target practice, in methods",
                """
                int score = 0;
                for (int arrow = 1; arrow <= 4; arrow++)
                {
                    if (IsMiss(arrow))
                    {
                        Console.WriteLine($"Arrow {arrow} misses.");
                        continue;
                    }
                    int points = ArrowPoints(arrow);
                    score += points;
                    Console.WriteLine($"Arrow {arrow}: {points} points");
                }
                ShowScore(score);

                int ArrowPoints(int arrowNumber) => 2 + arrowNumber * 2;

                bool IsMiss(int arrowNumber) => arrowNumber == 3;

                void ShowScore(int total, string archer = "You")
                {
                    Console.WriteLine($"{archer} scored {total} points.");
                }
                """,
                """
                A smaller program with the same shape as the project: a loop of turns, a question method that decides whether a turn counts, a method that works out the points, and a method for the report with an optional parameter.

                Arrows 1, 2 and 4 score 4, 6 and 10 points, arrow 3 misses, and the report says `You scored 20 points.`

                **Try this:** call `ShowScore(score, archer: "Wren")` instead. Then make arrow 1 miss as well, by changing only IsMiss.
                """),
            new WorkedExample(
                "Gathering herbs, in methods",
                """
                int hour = 0;
                int basket = 0;
                string answer;
                do
                {
                    hour++;
                    int found = HerbsFound(hour);
                    basket += found;
                    Console.WriteLine($"Hour {hour}: you find {found} herbs. Basket: {basket}");
                    Console.WriteLine("Search another hour? (yes or no)");
                    answer = Console.ReadLine() ?? "";
                }
                while (answer == "yes" && !IsFull(basket));
                Console.WriteLine($"You head home with {basket} herbs.");

                int HerbsFound(int hourNumber) => hourNumber * 2;

                bool IsFull(int herbs) => herbs >= 20;
                """,
                """
                The shape of the project's last step: a do-while loop that asks at the end whether to go round again, with a question method, IsFull, as part of its condition.

                When you tap Run here, nobody can type, so you search for one hour and head home with 2 herbs. In a program of your own, answer `yes` a few times and watch the basket fill until IsFull says stop.

                **Try this:** change IsFull so the basket holds 30 herbs. Only one line changes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Bar(18));

                string Bar(int straw)
                {
                    string bar = "";
                    for (int i = 1; i <= 10; i++)
                    {
                        if (i * 4 <= straw)
                        {
                            bar += "#";
                        }
                        else
                        {
                            bar += "-";
                        }
                    }
                    return bar;
                }
                """,
                "What does this print?",
                ["####------", "#####-----", "##########", "###-------"],
                0,
                "Characters 1 to 4 need 4, 8, 12 and 16 straw, all no more than 18. Character 5 needs 20, so it and every one after it is a dash."),
            new PredictQuestion(
                """
                Console.WriteLine(Damage("swing"));
                Console.WriteLine(IsKnown("kick"));

                int Damage(string move)
                {
                    if (move == "jab")
                    {
                        return 4;
                    }
                    if (move == "swing")
                    {
                        return 7;
                    }
                    return 0;
                }

                bool IsKnown(string move) => Damage(move) > 0;
                """,
                "What does this print?",
                ["7, then False", "7, then True", "0, then False", "swing, then kick"],
                0,
                "Damage(\"swing\") hands back 7. Damage(\"kick\") reaches the last return and hands back 0, and 0 > 0 is false."),
            new PredictQuestion(
                """
                Report(10, 7);
                Report(30, 11, toppled: true);

                void Report(int total, int best, bool toppled = false)
                {
                    if (toppled)
                    {
                        Console.WriteLine("Down it goes!");
                    }
                    Console.WriteLine($"{total} / {best}");
                }
                """,
                "How many lines does this print?",
                ["3", "2", "4", "1"],
                0,
                "The first call leaves toppled at false and prints one line. The second gives true by name and prints two."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.7.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the title and the bar",
                Prompt = """
                    Without looking back, start the training yard from an empty file with two methods:

                    - `ShowTitle`, a one-line method that prints `THE TRAINING YARD`.
                    - `DummyBar`, which takes the straw left and hands back the dummy's bar. It builds the 10 characters in a local string with a for loop: character `i` is `#` when `i * 4` is no more than the straw left, and `-` otherwise.

                    Test them by calling ShowTitle and printing the bar for 40 straw and for 26:

                    ```text
                    THE TRAINING YARD
                    Dummy [##########]
                    Dummy [######----]
                    ```
                    """,
                ExpectedOutput = "THE TRAINING YARD\nDummy [##########]\nDummy [######----]",
                MustContain = ["string DummyBar(", "return", "=>"],
                MustNotContain = ["##", "--"],
                Hint = "DummyBar starts with string bar = \"\";, adds a \"#\" or a \"-\" on each trip round the loop, and ends with return $\"Dummy [{bar}]\";.",
                Solution = """
                    ShowTitle();
                    Console.WriteLine(DummyBar(40));
                    Console.WriteLine(DummyBar(26));

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: one attack",
                Prompt = """
                    Now hit the dummy once. Write two more methods:

                    - `AskForAttack` prints `Attack? (jab, swing or smash)`, reads the answer and hands it back.
                    - `AttackDamage` takes an attack and hands back its damage: 4 for `jab`, 7 for `swing`, 11 for `smash`, and 0 for anything else.

                    Replace the two test lines with the attack: say the sergeant sets up a fresh dummy, start it at 40 straw, ask for an attack, take its damage off, say what happened and print the bar. The check types `swing`, so the output should be:

                    ```text
                    THE TRAINING YARD
                    The sergeant sets up a fresh dummy.
                    Attack? (jab, swing or smash)
                    You swing: 7 damage.
                    Dummy [########--]
                    ```
                    """,
                StarterCode = """
                    ShowTitle();
                    Console.WriteLine(DummyBar(40));
                    Console.WriteLine(DummyBar(26));

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }
                    """,
                Input = ["swing"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing or smash)\nYou swing: 7 damage.\nDummy [########--]",
                MustContain = ["string AskForAttack()", "int AttackDamage("],
                Hint = "AttackDamage is three if statements, each with its own return, then return 0; at the end, so every path hands something back.",
                Solution = """
                    ShowTitle();
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    string attack = AskForAttack();
                    int damage = AttackDamage(attack);
                    straw -= damage;
                    Console.WriteLine($"You {attack}: {damage} damage.");
                    Console.WriteLine(DummyBar(straw));

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing or smash)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: until it falls",
                Prompt = """
                    Write `IsStanding`, a one-line method that takes the straw left and hands back whether it's above 0. Use it as the condition of a while loop around the attack, from asking to printing the bar, and print `The dummy topples over!` after the loop.

                    The check types `smash`, `swing`, `smash` and then `smash`, so the output should be:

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
                    ShowTitle();
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    string attack = AskForAttack();
                    int damage = AttackDamage(attack);
                    straw -= damage;
                    Console.WriteLine($"You {attack}: {damage} damage.");
                    Console.WriteLine(DummyBar(straw));

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing or smash)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }
                    """,
                Input = ["smash", "swing", "smash", "smash"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [#######---]\nAttack? (jab, swing or smash)\nYou swing: 7 damage.\nDummy [#####-----]\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [##--------]\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [----------]\nThe dummy topples over!",
                MustContain = ["bool IsStanding(", "while (IsStanding("],
                Hint = "straw stays before the loop, so it keeps its value from one attack to the next. The attack's variables go inside the loop's block.",
                Solution = """
                    ShowTitle();
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    while (IsStanding(straw))
                    {
                        string attack = AskForAttack();
                        int damage = AttackDamage(attack);
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.WriteLine(DummyBar(straw));
                    }
                    Console.WriteLine("The dummy topples over!");

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing or smash)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }

                    bool IsStanding(int strawLeft) => strawLeft > 0;
                    """,
            },
            new Exercise
            {
                Id = "1.7.11.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: unknown attacks",
                Prompt = """
                    A mistyped attack does 0 damage but still uses up a turn and draws a bar. Write `IsKnownAttack`, a one-line method that hands back whether an attack's damage, from AttackDamage, is more than 0. When the attack isn't known, print `The sergeant shakes his head. Try jab, swing or smash.` and skip the rest of the turn with continue.

                    The check types `kick`, `smash`, `smash`, `punch`, `smash` and then `smash`, so the output should be:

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
                    The dummy topples over!
                    ```
                    """,
                StarterCode = """
                    ShowTitle();
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    while (IsStanding(straw))
                    {
                        string attack = AskForAttack();
                        int damage = AttackDamage(attack);
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.WriteLine(DummyBar(straw));
                    }
                    Console.WriteLine("The dummy topples over!");

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing or smash)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }

                    bool IsStanding(int strawLeft) => strawLeft > 0;
                    """,
                Input = ["kick", "smash", "smash", "punch", "smash", "smash"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing or smash)\nThe sergeant shakes his head. Try jab, swing or smash.\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [#######---]\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [####------]\nAttack? (jab, swing or smash)\nThe sergeant shakes his head. Try jab, swing or smash.\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [#---------]\nAttack? (jab, swing or smash)\nYou smash: 11 damage.\nDummy [----------]\nThe dummy topples over!",
                MustContain = ["bool IsKnownAttack(", "continue;"],
                Hint = "IsKnownAttack's expression calls AttackDamage. In the loop, check if (!IsKnownAttack(attack)) straight after asking.",
                Solution = """
                    ShowTitle();
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    while (IsStanding(straw))
                    {
                        string attack = AskForAttack();
                        if (!IsKnownAttack(attack))
                        {
                            Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                            continue;
                        }
                        int damage = AttackDamage(attack);
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.WriteLine(DummyBar(straw));
                    }
                    Console.WriteLine("The dummy topples over!");

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing or smash)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }

                    bool IsStanding(int strawLeft) => strawLeft > 0;

                    bool IsKnownAttack(string move) => AttackDamage(move) > 0;
                    """,
            },
            new Exercise
            {
                Id = "1.7.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: quitting",
                Prompt = """
                    Let the player stop early. Change AskForAttack's question to `Attack? (jab, swing, smash or quit)`. When the attack is `quit`, print `You lower your sword.` and leave the loop with break. After the loop, only say the dummy toppled if it really did: when it's no longer standing.

                    The check types `swing`, `jab` and then `quit`, so the output should be:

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
                    ShowTitle();
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    while (IsStanding(straw))
                    {
                        string attack = AskForAttack();
                        if (!IsKnownAttack(attack))
                        {
                            Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                            continue;
                        }
                        int damage = AttackDamage(attack);
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.WriteLine(DummyBar(straw));
                    }
                    Console.WriteLine("The dummy topples over!");

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing or smash)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }

                    bool IsStanding(int strawLeft) => strawLeft > 0;

                    bool IsKnownAttack(string move) => AttackDamage(move) > 0;
                    """,
                Input = ["swing", "jab", "quit"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing, smash or quit)\nYou swing: 7 damage.\nDummy [########--]\nAttack? (jab, swing, smash or quit)\nYou jab: 4 damage.\nDummy [#######---]\nAttack? (jab, swing, smash or quit)\nYou lower your sword.",
                MustContain = ["break;", "if (!IsStanding("],
                Hint = "Check for quit straight after asking, before the unknown-attack check. Wrap the topple line in if (!IsStanding(straw)).",
                Solution = """
                    ShowTitle();
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    while (IsStanding(straw))
                    {
                        string attack = AskForAttack();
                        if (attack == "quit")
                        {
                            Console.WriteLine("You lower your sword.");
                            break;
                        }
                        if (!IsKnownAttack(attack))
                        {
                            Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                            continue;
                        }
                        int damage = AttackDamage(attack);
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.WriteLine(DummyBar(straw));
                    }
                    if (!IsStanding(straw))
                    {
                        Console.WriteLine("The dummy topples over!");
                    }

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing, smash or quit)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }

                    bool IsStanding(int strawLeft) => strawLeft > 0;

                    bool IsKnownAttack(string move) => AttackDamage(move) > 0;
                    """,
            },
            new Exercise
            {
                Id = "1.7.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the report",
                Prompt = """
                    Keep a running total of the damage and the best hit. Then write `ShowReport`, which takes the total, the best hit and an optional bool, `toppled`, defaulting to false. It prints `The dummy topples over!` only when toppled is true, then the totals. Replace the if statement after the loop with one call to ShowReport, naming the toppled argument.

                    The check types `jab`, `smash`, `swing` and then `quit`, so the output should be:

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
                    ShowTitle();
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    while (IsStanding(straw))
                    {
                        string attack = AskForAttack();
                        if (attack == "quit")
                        {
                            Console.WriteLine("You lower your sword.");
                            break;
                        }
                        if (!IsKnownAttack(attack))
                        {
                            Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                            continue;
                        }
                        int damage = AttackDamage(attack);
                        straw -= damage;
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.WriteLine(DummyBar(straw));
                    }
                    if (!IsStanding(straw))
                    {
                        Console.WriteLine("The dummy topples over!");
                    }

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing, smash or quit)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }

                    bool IsStanding(int strawLeft) => strawLeft > 0;

                    bool IsKnownAttack(string move) => AttackDamage(move) > 0;
                    """,
                Input = ["jab", "smash", "swing", "quit"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing, smash or quit)\nYou jab: 4 damage.\nDummy [#########-]\nAttack? (jab, swing, smash or quit)\nYou smash: 11 damage.\nDummy [######----]\nAttack? (jab, swing, smash or quit)\nYou swing: 7 damage.\nDummy [####------]\nAttack? (jab, swing, smash or quit)\nYou lower your sword.\nTotal damage: 22. Best hit: 11.",
                MustContain = ["bool toppled = false", "toppled: "],
                MustNotContain = ["22"],
                Hint = "The call after the loop is ShowReport(totalDamage, bestHit, toppled: !IsStanding(straw));.",
                Solution = """
                    ShowTitle();
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    int totalDamage = 0;
                    int bestHit = 0;
                    while (IsStanding(straw))
                    {
                        string attack = AskForAttack();
                        if (attack == "quit")
                        {
                            Console.WriteLine("You lower your sword.");
                            break;
                        }
                        if (!IsKnownAttack(attack))
                        {
                            Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                            continue;
                        }
                        int damage = AttackDamage(attack);
                        straw -= damage;
                        totalDamage += damage;
                        if (damage > bestHit)
                        {
                            bestHit = damage;
                        }
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.WriteLine(DummyBar(straw));
                    }
                    ShowReport(totalDamage, bestHit, toppled: !IsStanding(straw));

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing, smash or quit)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }

                    bool IsStanding(int strawLeft) => strawLeft > 0;

                    bool IsKnownAttack(string move) => AttackDamage(move) > 0;

                    void ShowReport(int total, int best, bool toppled = false)
                    {
                        if (toppled)
                        {
                            Console.WriteLine("The dummy topples over!");
                        }
                        Console.WriteLine($"Total damage: {total}. Best hit: {best}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: one session, one method",
                Prompt = """
                    Move everything after `ShowTitle();`, from the fresh dummy to the call to ShowReport, into a void method called `RunSession`. The top of the program becomes two calls: ShowTitle, then RunSession. Nothing in the output changes. The check types `jab`, `smash`, `swing` and then `quit` again:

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
                    ShowTitle();
                    Console.WriteLine("The sergeant sets up a fresh dummy.");
                    int straw = 40;
                    int totalDamage = 0;
                    int bestHit = 0;
                    while (IsStanding(straw))
                    {
                        string attack = AskForAttack();
                        if (attack == "quit")
                        {
                            Console.WriteLine("You lower your sword.");
                            break;
                        }
                        if (!IsKnownAttack(attack))
                        {
                            Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                            continue;
                        }
                        int damage = AttackDamage(attack);
                        straw -= damage;
                        totalDamage += damage;
                        if (damage > bestHit)
                        {
                            bestHit = damage;
                        }
                        Console.WriteLine($"You {attack}: {damage} damage.");
                        Console.WriteLine(DummyBar(straw));
                    }
                    ShowReport(totalDamage, bestHit, toppled: !IsStanding(straw));

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing, smash or quit)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }

                    bool IsStanding(int strawLeft) => strawLeft > 0;

                    bool IsKnownAttack(string move) => AttackDamage(move) > 0;

                    void ShowReport(int total, int best, bool toppled = false)
                    {
                        if (toppled)
                        {
                            Console.WriteLine("The dummy topples over!");
                        }
                        Console.WriteLine($"Total damage: {total}. Best hit: {best}.");
                    }
                    """,
                Input = ["jab", "smash", "swing", "quit"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing, smash or quit)\nYou jab: 4 damage.\nDummy [#########-]\nAttack? (jab, swing, smash or quit)\nYou smash: 11 damage.\nDummy [######----]\nAttack? (jab, swing, smash or quit)\nYou swing: 7 damage.\nDummy [####------]\nAttack? (jab, swing, smash or quit)\nYou lower your sword.\nTotal damage: 22. Best hit: 11.",
                MustContain = ["void RunSession()", "RunSession();"],
                MustNotContain = ["22"],
                Hint = "Cut the session's lines, write void RunSession() with braces below the top statements, and paste them inside. straw, the totals and the rest become RunSession's local variables.",
                Solution = """
                    ShowTitle();
                    RunSession();

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    void RunSession()
                    {
                        Console.WriteLine("The sergeant sets up a fresh dummy.");
                        int straw = 40;
                        int totalDamage = 0;
                        int bestHit = 0;
                        while (IsStanding(straw))
                        {
                            string attack = AskForAttack();
                            if (attack == "quit")
                            {
                                Console.WriteLine("You lower your sword.");
                                break;
                            }
                            if (!IsKnownAttack(attack))
                            {
                                Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                                continue;
                            }
                            int damage = AttackDamage(attack);
                            straw -= damage;
                            totalDamage += damage;
                            if (damage > bestHit)
                            {
                                bestHit = damage;
                            }
                            Console.WriteLine($"You {attack}: {damage} damage.");
                            Console.WriteLine(DummyBar(straw));
                        }
                        ShowReport(totalDamage, bestHit, toppled: !IsStanding(straw));
                    }

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing, smash or quit)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }

                    bool IsStanding(int strawLeft) => strawLeft > 0;

                    bool IsKnownAttack(string move) => AttackDamage(move) > 0;

                    void ShowReport(int total, int best, bool toppled = false)
                    {
                        if (toppled)
                        {
                            Console.WriteLine("The dummy topples over!");
                        }
                        Console.WriteLine($"Total damage: {total}. Best hit: {best}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.7.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: train again",
                Prompt = """
                    Finish the training yard. Put the call to RunSession inside a do-while loop: after each session, the sergeant asks `Train again? (yes or no)`, and the loop goes round while the answer is `yes`. Count the sessions, and end with `Sessions: 2. The sergeant nods.` Because each session's variables are local to RunSession, every session gets a fresh dummy.

                    The check types `smash`, `smash`, `smash`, `smash`, `yes`, `jab`, `quit` and then `no`, so the output should be:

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
                    The dummy topples over!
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
                    ShowTitle();
                    RunSession();

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    void RunSession()
                    {
                        Console.WriteLine("The sergeant sets up a fresh dummy.");
                        int straw = 40;
                        int totalDamage = 0;
                        int bestHit = 0;
                        while (IsStanding(straw))
                        {
                            string attack = AskForAttack();
                            if (attack == "quit")
                            {
                                Console.WriteLine("You lower your sword.");
                                break;
                            }
                            if (!IsKnownAttack(attack))
                            {
                                Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                                continue;
                            }
                            int damage = AttackDamage(attack);
                            straw -= damage;
                            totalDamage += damage;
                            if (damage > bestHit)
                            {
                                bestHit = damage;
                            }
                            Console.WriteLine($"You {attack}: {damage} damage.");
                            Console.WriteLine(DummyBar(straw));
                        }
                        ShowReport(totalDamage, bestHit, toppled: !IsStanding(straw));
                    }

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing, smash or quit)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }

                    bool IsStanding(int strawLeft) => strawLeft > 0;

                    bool IsKnownAttack(string move) => AttackDamage(move) > 0;

                    void ShowReport(int total, int best, bool toppled = false)
                    {
                        if (toppled)
                        {
                            Console.WriteLine("The dummy topples over!");
                        }
                        Console.WriteLine($"Total damage: {total}. Best hit: {best}.");
                    }
                    """,
                Input = ["smash", "smash", "smash", "smash", "yes", "jab", "quit", "no"],
                ExpectedOutput = "THE TRAINING YARD\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing, smash or quit)\nYou smash: 11 damage.\nDummy [#######---]\nAttack? (jab, swing, smash or quit)\nYou smash: 11 damage.\nDummy [####------]\nAttack? (jab, swing, smash or quit)\nYou smash: 11 damage.\nDummy [#---------]\nAttack? (jab, swing, smash or quit)\nYou smash: 11 damage.\nDummy [----------]\nThe dummy topples over!\nTotal damage: 44. Best hit: 11.\nTrain again? (yes or no)\nThe sergeant sets up a fresh dummy.\nAttack? (jab, swing, smash or quit)\nYou jab: 4 damage.\nDummy [#########-]\nAttack? (jab, swing, smash or quit)\nYou lower your sword.\nTotal damage: 4. Best hit: 4.\nTrain again? (yes or no)\nSessions: 2. The sergeant nods.",
                MustContain = ["do", "while (again", "RunSession();"],
                MustNotContain = ["Sessions: 2"],
                Hint = "Declare sessions and the answer before do. The do-while's block counts the session, calls RunSession, then asks and reads the answer.",
                Solution = """
                    ShowTitle();
                    int sessions = 0;
                    string again;
                    do
                    {
                        sessions++;
                        RunSession();
                        Console.WriteLine("Train again? (yes or no)");
                        again = Console.ReadLine() ?? "";
                    }
                    while (again == "yes");
                    Console.WriteLine($"Sessions: {sessions}. The sergeant nods.");

                    void ShowTitle() => Console.WriteLine("THE TRAINING YARD");

                    void RunSession()
                    {
                        Console.WriteLine("The sergeant sets up a fresh dummy.");
                        int straw = 40;
                        int totalDamage = 0;
                        int bestHit = 0;
                        while (IsStanding(straw))
                        {
                            string attack = AskForAttack();
                            if (attack == "quit")
                            {
                                Console.WriteLine("You lower your sword.");
                                break;
                            }
                            if (!IsKnownAttack(attack))
                            {
                                Console.WriteLine("The sergeant shakes his head. Try jab, swing or smash.");
                                continue;
                            }
                            int damage = AttackDamage(attack);
                            straw -= damage;
                            totalDamage += damage;
                            if (damage > bestHit)
                            {
                                bestHit = damage;
                            }
                            Console.WriteLine($"You {attack}: {damage} damage.");
                            Console.WriteLine(DummyBar(straw));
                        }
                        ShowReport(totalDamage, bestHit, toppled: !IsStanding(straw));
                    }

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }

                    string AskForAttack()
                    {
                        Console.WriteLine("Attack? (jab, swing, smash or quit)");
                        return Console.ReadLine() ?? "";
                    }

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }

                    bool IsStanding(int strawLeft) => strawLeft > 0;

                    bool IsKnownAttack(string move) => AttackDamage(move) > 0;

                    void ShowReport(int total, int best, bool toppled = false)
                    {
                        if (toppled)
                        {
                            Console.WriteLine("The dummy topples over!");
                        }
                        Console.WriteLine($"Total damage: {total}. Best hit: {best}.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.7.11.d1",
                Prompt = """
                    A fresh dummy has 40 straw, so its bar should be full, but this draws a dash at the end. Fix DummyBar so it prints:

                    ```text
                    Dummy [##########]
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine(DummyBar(40));

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 < strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }
                    """,
                ExpectedOutput = "Dummy [##########]",
                Hint = "Character 10 needs 10 times 4, 40 straw, and there are exactly 40. Should exactly enough count?",
                Solution = """
                    Console.WriteLine(DummyBar(40));

                    string DummyBar(int strawLeft)
                    {
                        string bar = "";
                        for (int i = 1; i <= 10; i++)
                        {
                            if (i * 4 <= strawLeft)
                            {
                                bar += "#";
                            }
                            else
                            {
                                bar += "-";
                            }
                        }
                        return $"Dummy [{bar}]";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.7.11.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0161**: not all code paths return a value. An attack the method doesn't know should do 0 damage. Fix it so it prints:

                    ```text
                    11
                    0
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine(AttackDamage("smash"));
                    Console.WriteLine(AttackDamage("kick"));

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                    }
                    """,
                ExpectedOutput = "11\n0",
                Hint = "What does the method hand back when the attack isn't jab, swing or smash? Every path needs a return.",
                Solution = """
                    Console.WriteLine(AttackDamage("smash"));
                    Console.WriteLine(AttackDamage("kick"));

                    int AttackDamage(string move)
                    {
                        if (move == "jab")
                        {
                            return 4;
                        }
                        if (move == "swing")
                        {
                            return 7;
                        }
                        if (move == "smash")
                        {
                            return 11;
                        }
                        return 0;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does step 1 test DummyBar with 26 straw as well as 40?",
                null,
                ["26 needs both # and -, so a mistake in either part shows up", "40 is too big for an int", "The dummy always starts with 26", "A method can only be tested with two calls"],
                0,
                "With 40 the bar is all #, so a mistake in the dashes would go unnoticed. A test value should show every case."),
            new QuizQuestion(
                "Why can IsKnownAttack be one line that calls AttackDamage?",
                null,
                ["AttackDamage hands back 0 for any attack it doesn't know, so the list of attacks lives in one place", "Every bool method has to call another method", "Because > 0 turns text into a bool", "Because unknown attacks do negative damage"],
                0,
                "An attack is known exactly when its damage isn't 0. Reusing AttackDamage means a new attack only has to be added once."),
            new QuizQuestion(
                "In step 7 the whole session moves into RunSession. What happens to the output?",
                null,
                ["Nothing: only how the code is organised changes", "Every line is printed twice", "The report goes missing", "The bar is drawn with dashes only"],
                0,
                "Moving code into a method changes how it reads, not what it does. The same input gives the same output, and that's the test."),
            new QuizQuestion(
                "Why is toppled given by name, as in ShowReport(total, best, toppled: true)?",
                null,
                ["So the call says what true means, without anyone looking up the method", "Because bool arguments must always be named", "Because toppled is the first parameter", "So the compiler doesn't check it"],
                0,
                "A bare true tells a reader nothing. A named argument explains itself, which is why professionals name true and false."),
            new QuizQuestion(
                "Your program worked after step 5, but not after step 6. Where do you look first?",
                null,
                ["At what you changed in step 6", "At step 1", "At the sample run", "Nowhere: start again from an empty file"],
                0,
                "If it worked before the change, the mistake is almost certainly in the change. That's why small steps make mistakes easy to find."),
        ],
        RecapCards =
        [
            new RecapCard("1.7.11.c1", "How do you rebuild a long program out of methods?", "Pull out one part with a clear job at a time, give it a name, and run the program after each change to check nothing broke."),
            new RecapCard("1.7.11.c2", "What should a method that works out damage do, and not do?", "Work out the damage and hand it back. Printing and reading input belong in other methods, so it can be used anywhere."),
            new RecapCard("1.7.11.c3", "How can you tell a rebuild into methods went right?", "The program does exactly what it did before: the same input gives the same output. Only how the code reads has changed."),
        ],
    };
}
