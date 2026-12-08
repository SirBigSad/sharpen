namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.18, How C# programs are built: what happens between your code and a running program (the compiler, IL and the
/// runtime), how statements and expressions fit together, where a program starts, namespaces and using directives, doc
/// comments, and C#'s naming conventions and code style. It ends with a project that tidies a messy program without
/// changing what it does.
/// </summary>
internal static class Unit_1_18
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        HowCSharpBecomesARunningApp(),
        StatementsAndExpressions(),
        TopLevelStatementsAndMain(),
        Namespaces(),
        UsingDirectives(),
        GlobalAndImplicitUsings(),
        XmlDocComments(),
        NamingConventionsAndCodeStyle(),
        ProjectTidyAMessyProgram(),
    ];

    private static LessonContent HowCSharpBecomesARunningApp() => new()
    {
        LessonId = "1.18.1",
        Concept = """
            Every time you tap Run, your C# takes a short journey before anything appears in the console. Knowing that journey explains something you've seen since unit 1.1: why some mistakes stop a program before it starts, while others only show up once it's running.

            **Where programs run.** C# programs run on **.NET**: a platform with two parts. One part is a huge library of ready-made code: Console, Math, DateTime and StringBuilder all come from it. The other is the **runtime**, the part that runs your program: it loads it, looks after its memory, and turns it into instructions your device can follow.

            **Two stages.** Your code becomes a running program in two stages:

            1. The compiler checks your C# and translates it into **IL**, short for Intermediate Language: simple instructions that aren't written for any one kind of device. On a PC, the IL is saved in a file called an **assembly**. .NET's library is made of assemblies too.
            2. The runtime loads the IL and turns it into **machine code**: the instructions your device's own chip carries out. The part of the runtime that does this is the **JIT compiler**, short for just-in-time compiler, because it translates each part a moment before it's first needed.

            **Why two stages?** You practise on a phone, and Emberfall will run on a PC. Their chips understand completely different machine code, yet the same C# runs on both. That works because IL suits every device, and each device's runtime does the last step for its own chip.

            Think of a song. The composer writes it down once as sheet music, which any musician can read. Then a pianist and a guitarist each play it on their own instrument, in their own way. Your C# is the tune in the composer's head, IL is the sheet music, and the runtime is the musician playing it on your device.

            **The journey of one line:**

            ```
            Console.WriteLine("The forge is lit.");
            ```

            1. The compiler reads the whole program and checks it follows C#'s rules. If it finds an error, the journey stops here, and nothing runs.
            2. It translates the line into IL: load the string, then call WriteLine.
            3. The runtime loads the IL and starts the program.
            4. The JIT compiler turns the IL into machine code.
            5. Your device's chip runs the machine code, and WriteLine, from .NET's library, prints `The forge is lit.`

            **The rules:**

            1. The compiler checks the whole program before any of it runs. One error, and nothing runs at all.
            2. It can only check what it can see in the code: names, types, brackets, and sums of values written in the code.
            3. Values that only exist while the program runs, such as what the player types, or a variable that happens to hold 0, can't be checked by the compiler. Your code has to check those itself.

            **Common mistakes.** They come in two kinds.

            Caught while compiling, so nothing runs:

            - `int gold = "ten";` is **CS0029**, `Cannot implicitly convert type 'string' to 'int'`.
            - `int share = 120 / 0;` is **CS0020**, `Division by constant zero`. The compiler works out sums of values written in the code, so it sees the 0.

            Found only while running: the program starts, then stops with an exception (lesson 1.3.5):

            - `int share = 120 / partySize;` when partySize holds 0: `DivideByZeroException: Attempted to divide by zero.`
            - `int.Parse(typed)` when the player typed `ten`: `FormatException: The input string 'ten' was not in a correct format.`
            - `bag[3]` when the bag holds 3 elements: `IndexOutOfRangeException: Index was outside the bounds of the array.`
            """,
        UnderTheHood = """
            Sharpen carries the C# compiler inside the app. It's called Roslyn, and it's the same compiler Visual Studio uses on a PC. When you tap Run:

            1. Roslyn compiles your code together with a little code of Sharpen's own: the console you see in the app, and a check in every loop that lets the Stop button end it.
            2. The IL goes straight into memory, not into a file.
            3. The .NET runtime inside Sharpen loads it, and the JIT compiler turns each method into machine code the first time the method is called. A method that's never called is never translated.

            This is roughly the IL for `Console.WriteLine("The forge is lit.");`:

            ```text
            ldstr "The forge is lit."
            call void [System.Console]System.Console::WriteLine(string)
            ```

            `ldstr` loads the string. `call` calls WriteLine, and `[System.Console]` names the assembly in .NET's library where WriteLine lives. Any device with a .NET runtime can follow those two lines, which is why one program runs on Android and on Windows.

            Notice what isn't in the IL: your comments, the spaces and line breaks, and sums of values written in the code, which the compiler has already worked out. Wherever a constant like `const int SecondsPerHour = 60 * 60;` is used, the IL simply holds 3600.
            """,
        Words =
        [
            new GlossaryWord("machine code", "The instructions a device's own chip can carry out directly. A phone's chip and a PC's chip use different kinds."),
            new GlossaryWord("assembly", "The file the compiler makes from your code, holding its IL. .NET's own library is made of assemblies too."),
        ],
        Examples =
        [
            new WorkedExample(
                "One line's journey",
                """
                Console.WriteLine("The forge is lit.");
                """,
                """
                Run it, and `The forge is lit.` appears after the whole journey: checked and turned into IL by the compiler, turned into machine code by the runtime's JIT compiler, and carried out by your device's chip.

                The program uses .NET's library. Console and its WriteLine method were written and compiled long ago, and your one line calls them.

                **Try this:** take away the closing quote and run it. The journey stops at the compiler, with **CS1010**, and nothing appears in the console. Put the quote back.
                """),
            new WorkedExample(
                "What the compiler works out",
                """
                const int HoursPerDay = 24;
                const int DaysOnTheRoad = 3;

                Console.WriteLine($"The road to Ashford takes {HoursPerDay * DaysOnTheRoad} hours.");
                """,
                """
                This prints `The road to Ashford takes 72 hours.`

                Both values are constants (lesson 1.10.9), so the compiler knows them while it's compiling. It multiplies them itself, and the IL simply holds 72: there's nothing left to multiply when the program runs.

                **Try this:** add the line `Console.WriteLine(HoursPerDay / (DaysOnTheRoad - 3));` at the end. DaysOnTheRoad - 3 is 0, and the compiler can see that, so it stops with **CS0020**, `Division by constant zero`, before anything runs.
                """),
            new WorkedExample(
                "Checked while running",
                """
                int gold = 120;
                int partySize = 0;

                if (partySize > 0)
                {
                    Console.WriteLine($"Each share: {gold / partySize} gold");
                }
                else
                {
                    Console.WriteLine("Nobody to share the gold with.");
                }
                """,
                """
                This prints `Nobody to share the gold with.`

                partySize is a variable. In a real game it would come from the player or a save, so the compiler can't know what it holds, and it doesn't try. The if checks it while the program runs, and the division only happens when it's safe.

                **Try this:** replace the whole if with just `Console.WriteLine($"Each share: {gold / partySize} gold");`. It compiles without a word, then stops with `DivideByZeroException: Attempted to divide by zero.` Change partySize to 4 and it prints `Each share: 30 gold`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Loading the map...");
                int[] rooms = [3, 5, 2];
                Console.WriteLine(rooms[3]);
                """,
                "What happens when you run this?",
                ["It prints Loading the map..., then stops with an IndexOutOfRangeException", "The compiler reports an error, and nothing is printed", "It prints Loading the map... and then 2", "It prints Loading the map... and then 0"],
                0,
                "rooms[3] follows every rule of C#, so the program compiles and starts. Only while it's running does it find there's no element at index 3, after the first line has been printed."),
            new PredictQuestion(
                """
                Console.WriteLine("Loading the map...");
                int rooms = "three";
                Console.WriteLine(rooms);
                """,
                "What happens when you run this?",
                ["Nothing is printed: CS0029 stops it before it runs", "It prints Loading the map..., then stops with an exception", "It prints Loading the map... and then three", "It prints Loading the map... and then 3"],
                0,
                "A string can't go in an int, and the compiler can see that just by reading the code. It checks the whole program before any of it runs, so not even the first line is printed."),
            new PredictQuestion(
                """
                const int Arrows = 30;
                const int Archers = 0;
                Console.WriteLine(Arrows / Archers);
                """,
                "When is this mistake found?",
                ["While compiling: CS0020, and nothing runs", "While running: a DivideByZeroException", "Never: it prints 0", "Never: it prints 30"],
                0,
                "Both values are constants, so the compiler knows them. It works out the division itself, sees the 0 and stops with CS0020, Division by constant zero."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.18.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Caught while compiling",
                Prompt = "This program never starts: the compiler stops it with **CS0029**, `Cannot implicitly convert type 'string' to 'int'`. Fix it so it prints `Potions: 3`.",
                StarterCode = """
                    int potions = "3";
                    Console.WriteLine($"Potions: {potions}");
                    """,
                ExpectedOutput = "Potions: 3",
                MustNotContain = ["\"3\""],
                Hint = "The compiler saw text going into an int. A whole number in an int is written without quotes.",
                Solution = """
                    int potions = 3;
                    Console.WriteLine($"Potions: {potions}");
                    """,
            },
            new Exercise
            {
                Id = "1.18.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Never divide by nobody",
                Prompt = """
                    Write a method `void Share(int gold, int partySize)` at the bottom of your file. If partySize is more than 0, it prints each hero's share; otherwise it prints `Nobody to share with.`, so it never divides by zero. Call it twice, with `Share(90, 3)` and then `Share(90, 0)`:

                    ```text
                    Each share: 30 gold
                    Nobody to share with.
                    ```
                    """,
                ExpectedOutput = "Each share: 30 gold\nNobody to share with.",
                MustContain = ["Share(90, 0)", "gold / partySize"],
                Hint = "The compiler can't know what partySize will hold, so the method checks it while running: an if with partySize > 0 around the division.",
                Solution = """
                    Share(90, 3);
                    Share(90, 0);

                    void Share(int gold, int partySize)
                    {
                        if (partySize > 0)
                        {
                            Console.WriteLine($"Each share: {gold / partySize} gold");
                        }
                        else
                        {
                            Console.WriteLine("Nobody to share with.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.1.e3",
                Tier = ExerciseTier.Core,
                Title = "The rear guard",
                Prompt = """
                    This compiles, prints `Leader: Ayla`, and then stops with `IndexOutOfRangeException: Index was outside the bounds of the array.` The rear guard is the last hero in the array. Fix it, in a way that would still work if the party grew, so it prints:

                    ```text
                    Leader: Ayla
                    Rear guard: Cole
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine($"Leader: {party[0]}");
                    Console.WriteLine($"Rear guard: {party[3]}");
                    """,
                ExpectedOutput = "Leader: Ayla\nRear guard: Cole",
                MustNotContain = ["party[3]", "party[2]"],
                Hint = "The compiler can't know the array is too short for index 3: that's only found while running. The last element is at ^1, or at party.Length - 1.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine($"Leader: {party[0]}");
                    Console.WriteLine($"Rear guard: {party[^1]}");
                    """,
            },
            new Exercise
            {
                Id = "1.18.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Ask, then check",
                Prompt = """
                    The compiler can't know what the player will type. Write a program that asks `How many arrows?` and reads the answer with int.TryParse. If it's a whole number, print `Arrows: ` and the number; otherwise print `That isn't a number.` The check types `twelve`, so the output should be:

                    ```text
                    How many arrows?
                    That isn't a number.
                    ```
                    """,
                ExpectedOutput = "How many arrows?\nThat isn't a number.",
                Input = ["twelve"],
                MustContain = ["int.TryParse("],
                Hint = "int.Parse would stop the program while it's running. if (int.TryParse(typed, out int arrows)) checks first, as in lesson 1.4.8.",
                Solution = """
                    Console.WriteLine("How many arrows?");
                    string typed = Console.ReadLine() ?? "";

                    if (int.TryParse(typed, out int arrows))
                    {
                        Console.WriteLine($"Arrows: {arrows}");
                    }
                    else
                    {
                        Console.WriteLine("That isn't a number.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the journey",
                Prompt = """
                    Without looking back, write a program that keeps the stages of your code's journey in an array, in order, and prints them joined with ` -> ` by string.Join:

                    ```text
                    C# -> compiler -> IL -> JIT compiler -> machine code
                    ```
                    """,
                ExpectedOutput = "C# -> compiler -> IL -> JIT compiler -> machine code",
                MustContain = ["string.Join("],
                MustNotContain = ["\"C# ->"],
                Hint = "Your C# goes into the compiler, which makes IL. Then the runtime's JIT compiler turns IL into machine code. string.Join(\" -> \", stages) puts the arrows between them.",
                Solution = """
                    string[] stages = ["C#", "compiler", "IL", "JIT compiler", "machine code"];
                    Console.WriteLine(string.Join(" -> ", stages));
                    """,
            },
            new Exercise
            {
                Id = "1.18.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two kinds of mistake",
                Prompt = """
                    This program has two mistakes of different kinds. The compiler finds the first: **CS1002** on line 1. Fix it and run again: now it compiles, but stops with `DivideByZeroException: Attempted to divide by zero.`, because the hero hasn't landed a hit yet. Keep `int hits = 0;` and the division, but only divide when hits is more than 0, and otherwise print `No hits yet.` It should print:

                    ```text
                    No hits yet.
                    ```
                    """,
                StarterCode = """
                    int damage = 60
                    int hits = 0;
                    Console.WriteLine($"Damage per hit: {damage / hits}");
                    """,
                ExpectedOutput = "No hits yet.",
                MustContain = ["int hits = 0;", "damage / hits"],
                Hint = "First the semicolon, which the compiler can see is missing. Then a check the compiler can't do for you: an if with hits > 0 around the line that divides.",
                Solution = """
                    int damage = 60;
                    int hits = 0;

                    if (hits > 0)
                    {
                        Console.WriteLine($"Damage per hit: {damage / hits}");
                    }
                    else
                    {
                        Console.WriteLine("No hits yet.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Worked out while compiling",
                Prompt = """
                    Write a program with three constants: `MinutesPerHour` (60), `HoursPerDay` (24), and `MinutesPerDay`, made by multiplying the first two, so the compiler works out the answer. Print it:

                    ```text
                    A day in Emberfall lasts 1440 minutes.
                    ```
                    """,
                ExpectedOutput = "A day in Emberfall lasts 1440 minutes.",
                MustContain = ["const int MinutesPerDay ="],
                MustNotContain = ["1440"],
                Hint = "A constant can be made from other constants: const int MinutesPerDay = MinutesPerHour * HoursPerDay;. The compiler multiplies them, so 1440 never has to appear in your code.",
                Solution = """
                    const int MinutesPerHour = 60;
                    const int HoursPerDay = 24;
                    const int MinutesPerDay = MinutesPerHour * HoursPerDay;

                    Console.WriteLine($"A day in Emberfall lasts {MinutesPerDay} minutes.");
                    """,
            },
            new Exercise
            {
                Id = "1.18.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bag slots",
                Prompt = """
                    Players choose a bag slot by typing its number, so the compiler can never know what they'll type. Write a method `string SlotText(string[] items, string typed)` that turns what was typed into a line about that slot, without ever crashing. Slots are numbered from 1:

                    - Not a whole number: `Type a slot number.`
                    - A number with no slot: `Slot 9 is empty.`, with the number typed.
                    - Otherwise: `Slot 2: torch`, with the item in that slot.

                    Make `string[] bag = ["rope", "torch", "bread"];` and print SlotText for `"2"`, `"9"`, `"two"` and `"0"`:

                    ```text
                    Slot 2: torch
                    Slot 9 is empty.
                    Type a slot number.
                    Slot 0 is empty.
                    ```
                    """,
                ExpectedOutput = "Slot 2: torch\nSlot 9 is empty.\nType a slot number.\nSlot 0 is empty.",
                MustContain = ["string SlotText(string[] items, string typed)", "int.TryParse("],
                Hint = "Check in order, returning early: first whether TryParse can read it, then whether the slot is between 1 and items.Length. Slot 1 is at index 0.",
                Solution = """
                    string[] bag = ["rope", "torch", "bread"];

                    Console.WriteLine(SlotText(bag, "2"));
                    Console.WriteLine(SlotText(bag, "9"));
                    Console.WriteLine(SlotText(bag, "two"));
                    Console.WriteLine(SlotText(bag, "0"));

                    string SlotText(string[] items, string typed)
                    {
                        if (!int.TryParse(typed, out int slot))
                        {
                            return "Type a slot number.";
                        }

                        if (slot < 1 || slot > items.Length)
                        {
                            return $"Slot {slot} is empty.";
                        }

                        return $"Slot {slot}: {items[slot - 1]}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.18.1.d1",
                Prompt = """
                    The hero hasn't fought yet, so hits is empty. This compiles, then stops with `DivideByZeroException: Attempted to divide by zero.` When there are no hits, it should print `No hits yet.` instead. Fix it so it prints:

                    ```text
                    No hits yet.
                    ```
                    """,
                BrokenCode = """
                    int[] hits = [];
                    int total = 0;

                    foreach (int hit in hits)
                    {
                        total += hit;
                    }

                    Console.WriteLine($"Average hit: {total / hits.Length}");
                    """,
                ExpectedOutput = "No hits yet.",
                Hint = "The compiler can't know the array will be empty when the program runs. Check hits.Length before dividing by it.",
                Solution = """
                    int[] hits = [];
                    int total = 0;

                    foreach (int hit in hits)
                    {
                        total += hit;
                    }

                    if (hits.Length > 0)
                    {
                        Console.WriteLine($"Average hit: {total / hits.Length}");
                    }
                    else
                    {
                        Console.WriteLine("No hits yet.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.18.1.d2",
                Prompt = "The compiler stops this with **CS0020**, `Division by constant zero`, before anything runs. There are 3 archers. Fix it so it prints `Arrows each: 10`.",
                BrokenCode = """
                    const int Arrows = 30;
                    const int Archers = 0;

                    Console.WriteLine($"Arrows each: {Arrows / Archers}");
                    """,
                ExpectedOutput = "Arrows each: 10",
                Hint = "Both values are constants, so the compiler works out the division while compiling and sees the 0. Give Archers its real value.",
                Solution = """
                    const int Arrows = 30;
                    const int Archers = 3;

                    Console.WriteLine($"Arrows each: {Arrows / Archers}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the compiler turn your C# into?",
                null,
                ["IL: simple instructions that suit any device", "Machine code for your phone's chip", "Text for the console to print", "Nothing: it only checks for errors"],
                0,
                "The compiler checks your code and translates it into IL. Machine code comes later, from the runtime's JIT compiler."),
            new QuizQuestion(
                "What turns IL into machine code?",
                null,
                ["The JIT compiler, part of .NET's runtime", "The C# compiler", "The console", "The editor"],
                0,
                "A moment before each method is first needed, the runtime's JIT compiler translates its IL into machine code for your device."),
            new QuizQuestion(
                "Why can the same C# program run on a phone and on a PC?",
                null,
                ["Each device's runtime turns the same IL into its own machine code", "The compiler makes machine code for every chip at once", "Phones and PCs have the same chip", "C# programs don't need translating"],
                0,
                "IL doesn't belong to any one kind of chip. The runtime on each device does the last step for its own chip."),
            new QuizQuestion(
                "Which mistake can the compiler not find?",
                null,
                ["Dividing by a variable that holds 0 when the program runs", "Putting \"ten\" into an int", "Dividing by the number 0 written in the code", "A missing semicolon"],
                0,
                "A variable's value is only known while the program runs, so dividing by one that holds 0 is a DivideByZeroException then. The other three are all visible in the code."),
            new QuizQuestion(
                "What is .NET?",
                null,
                ["The platform C# runs on: a runtime, plus a library of ready-made code", "Another name for C#", "The compiler inside Sharpen", "A file the compiler makes"],
                0,
                ".NET is the runtime that runs your program and the library it calls, such as Console and Math. The file the compiler makes is an assembly."),
        ],
        RecapCards =
        [
            new RecapCard("1.18.1.c1", "What are the two stages between your C# and a running program?", "The compiler checks it and turns it into IL. Then the runtime turns the IL into machine code and runs it."),
            new RecapCard("1.18.1.c2", "What is IL?", "Intermediate Language: what the compiler makes from your C#. It isn't for one kind of device; the runtime turns it into machine code."),
            new RecapCard("1.18.1.c3", "What does the JIT compiler do?", "It turns IL into machine code for your device just in time: a moment before each method is first needed."),
            new RecapCard("1.18.1.c4", "Which mistakes does the compiler catch, and which only show while running?", "It catches what it can see in the code, like a wrong type or dividing by the number 0. Values that arrive while running, like typed input, need your code to check them."),
        ],
    };

    private static LessonContent StatementsAndExpressions() => new()
    {
        LessonId = "1.18.2",
        Concept = """
            You've met both of the pieces C# is built from. An expression is code that works out to a value, like `12 + 8` (lesson 1.2.2). A statement is one complete instruction, like `Console.WriteLine("Hi");` (lesson 1.1.2). This lesson is about how they fit together, because that decides where each kind of code is allowed to go.

            **The idea.** Statements do things; expressions work out to values. Statements are built out of expressions, the way sentences are built out of phrases. The rules for how all the pieces fit together are C#'s **syntax**: its grammar. Code that breaks them, like a missing `;` or a statement where a value should be, has a syntax error, and the compiler checks for those first.

            **Why it matters.** Choosing a hero's damage is choosing a value: `critical ? 20 : 10`. Showing a message is choosing an action: an if statement. Knowing which one you're writing tells you which tool fits, and why `int damage = if (critical) ...` won't compile.

            In English, "the old stone bridge" is a phrase: it names something, but on its own it doesn't tell anyone to do anything. "Cross the old stone bridge." is a sentence: an instruction, with the phrase inside it. Expressions are the phrases; statements are the sentences.

            **A program, piece by piece:**

            ```
            int damage = 12 + 8;
            Console.WriteLine(damage * 2);
            ```

            ```text
            40
            ```

            - `12 + 8` is an expression. Its value is 20.
            - `int damage = 12 + 8;` is a statement: it declares damage and puts the expression's value in it.
            - `damage * 2` is an expression with the value 40. The variable's name on its own, `damage`, is an expression too: the smallest kind.
            - `Console.WriteLine(damage * 2)` is a method call, and the `;` after it makes it a statement. WriteLine is void, so this call gives back no value. A call to a method that returns one, like `Math.Max(3, 9)`, is an expression with a value.

            **Statements you know:** declarations, assignments like `gold += 10;`, method calls, if and switch statements, the loops, break, continue and return, and blocks in braces.

            **Expressions you know:** values written in the code, variables, sums and comparisons, calls to methods that return a value, `$"..."` text, the `?:` operator and switch expressions.

            **Pairs.** Some choices come in both kinds, so you can pick the one that fits:

            - An if statement chooses what to do; the `?:` operator chooses a value (lesson 1.12.1).
            - A switch statement runs code; a switch expression gives a value (lesson 1.12.2).
            - A method body in braces holds statements; a body after `=>` is one expression (lesson 1.7.9).

            **The rules:**

            1. Where C# needs a value, such as after `=`, inside a call's brackets or after `=>`, write an expression.
            2. Only some expressions can stand alone as a statement: assignments, method calls, `++` and `--`, and making an object with `new`.
            3. To choose a value, use an expression: `?:` or a switch expression. To choose what to do, use a statement: if or switch.
            4. A statement ends with `;`, or with the closing brace of its block.

            **Common mistakes:**

            - A value that goes nowhere. `damage * 2;` on its own is **CS0201**, `Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement`. Store the value or print it.
            - A statement where a value should be. `int damage = if (critical) ...` gets several errors, among them **CS1525**, `Invalid expression term 'if'`. Use `critical ? 20 : 10`.
            - Using a void method's call as a value. `string line = Console.WriteLine("Hit!");` is **CS0029**, `Cannot implicitly convert type 'void' to 'string'`. A void method does a job but gives nothing back.
            - Forgetting the `;` after an expression that spans several lines, such as a switch expression in a declaration: **CS1002**.
            """,
        UnderTheHood = """
            The compiler's first job is to read your text into a tree: each statement split into the expressions inside it, and each expression into smaller ones, like the folders inside folders of lesson 1.14.6. `int damage = 12 + 8 * 2;` becomes a declaration holding the expression `12 + 8 * 2`, which is a `+` with 12 on one side and the expression `8 * 2` on the other. Precedence (lesson 1.10.2) is just how that tree is built: the deeper a piece sits, the sooner it's worked out.

            Only once the tree is built does the compiler check meanings. Does `damage` exist? Can `*` work on these types? That's why a syntax error, like a missing `)`, is reported even when every name is right, and why one syntax error can bring others with it: the compiler had to guess how the tree should go on.

            Sharpen's editor works from the same tree. Tidy my code lays your code out again from it, and the ⓘ key uses it to find the name you mean.

            One surprise: an assignment is an expression too, and its value is the value assigned. That's why `gold = 50` can stand alone as a statement, and also why `a = b = 0;` sets both a and b to 0. It's allowed, but it's hard to read, so keep each assignment as a statement of its own.
            """,
        Examples =
        [
            new WorkedExample(
                "Phrases inside sentences",
                """
                int damage = 12 + 8;
                Console.WriteLine(damage * 2);
                """,
                """
                This prints `40`.

                Line 1 is a declaration statement. Inside it, the expression `12 + 8` is worked out to 20, and that value goes into damage. Line 2 is a statement made from a method call, `Console.WriteLine(...)`, and inside its brackets sits another expression, `damage * 2`, worked out to 40 before WriteLine prints it.

                **Try this:** add a line `damage * 2;` on its own and run it. The compiler stops with **CS0201**: the value is worked out, then goes nowhere. Change it to `damage *= 2;`, an assignment, and it's a statement again.
                """),
            new WorkedExample(
                "The same choice, two ways",
                """
                bool critical = true;

                int damage;
                if (critical)
                {
                    damage = 20;
                }
                else
                {
                    damage = 10;
                }

                Console.WriteLine($"With statements: {damage}");

                int sameDamage = critical ? 20 : 10;
                Console.WriteLine($"With an expression: {sameDamage}");
                """,
                """
                This prints `With statements: 20` and then `With an expression: 20`.

                The first half chooses with an if statement. Because if can't give a value, damage is declared first and each branch assigns to it: three statements to make one choice.

                The second half chooses with the `?:` operator, an expression, so the choice goes straight after the `=`. When the job is picking a value, the expression says it in one line.

                **Try this:** set critical to false. Both lines change to 10.
                """),
            new WorkedExample(
                "A method that is one expression",
                """
                Console.WriteLine(Rank(4));
                Console.WriteLine(Rank(15));
                Console.WriteLine(Rank(25));

                string Rank(int level) => level switch
                {
                    < 10 => "Novice",
                    < 20 => "Adept",
                    _ => "Veteran",
                };
                """,
                """
                This prints `Novice`, `Adept` and `Veteran`.

                After `=>` a method's body must be one expression, and a switch expression is one: it works out to the text for the level. The `;` after the closing brace ends the method, because the switch expression is a value, not a block.

                **Try this:** change the body to an if statement after the `=>`. The compiler won't have it: after `=>` it needs a value, and if doesn't give one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int gold = 50;
                gold + 10;
                Console.WriteLine(gold);
                """,
                "What happens when you run this?",
                ["Error CS0201: gold + 10 is a value that goes nowhere", "It prints 60", "It prints 50", "It prints 50, then 60"],
                0,
                "gold + 10 is an expression whose value is never stored or used. Only assignments, calls, ++, -- and new can stand alone as statements, so the compiler stops with CS0201."),
            new PredictQuestion(
                """
                int level = 12;
                string title = level >= 10 ? "Knight" : "Squire";
                Console.WriteLine(title);
                """,
                "What does this print?",
                ["Knight", "Squire", "True", "level >= 10"],
                0,
                "The ?: expression gives Knight when level >= 10 is true, and 12 >= 10 is true. Its value goes into title."),
            new PredictQuestion(
                """
                string line = Console.WriteLine("The door opens.");
                """,
                "What happens when you run this?",
                ["Error CS0029: WriteLine is void, so its call has no value to store", "It prints The door opens. and stores it in line", "It stores The door opens. without printing it", "It prints nothing, and line is empty"],
                0,
                "WriteLine does a job, printing, but gives nothing back. Its call has no value to put in a string, so the compiler reports Cannot implicitly convert type 'void' to 'string'."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.18.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it count",
                Prompt = "The compiler stops this with **CS0201** on line 3: the sum is worked out, then goes nowhere. Change line 3 into a statement that adds the potion to health, so the program prints `Health: 105`.",
                StarterCode = """
                    int health = 80;
                    int potion = 25;
                    health + potion;
                    Console.WriteLine($"Health: {health}");
                    """,
                ExpectedOutput = "Health: 105",
                MustNotContain = ["105"],
                Hint = "An assignment can stand alone as a statement; a sum can't. health += potion; is the shortcut from lesson 1.2.9.",
                Solution = """
                    int health = 80;
                    int potion = 25;
                    health += potion;
                    Console.WriteLine($"Health: {health}");
                    """,
            },
            new Exercise
            {
                Id = "1.18.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Choose a value",
                Prompt = """
                    Write a program with `int gold = 35;` that uses one `?:` expression to set `string mood` to `rich` when gold is 50 or more and `poor` otherwise, then prints it:

                    ```text
                    The hero feels poor.
                    ```

                    Use no if statements.
                    """,
                ExpectedOutput = "The hero feels poor.",
                MustContain = [" ? ", " : "],
                MustNotContain = ["if ("],
                Hint = "Choosing a value calls for an expression: string mood = condition ? \"rich\" : \"poor\";.",
                Solution = """
                    int gold = 35;
                    string mood = gold >= 50 ? "rich" : "poor";
                    Console.WriteLine($"The hero feels {mood}.");
                    """,
            },
            new Exercise
            {
                Id = "1.18.2.e3",
                Tier = ExerciseTier.Core,
                Title = "From statements to an expression",
                Prompt = """
                    This program takes an if statement and three assignments to choose one value. Replace them with a single declaration that uses `?:`, so status is chosen in one line. It should still print:

                    ```text
                    Quiver: empty
                    ```
                    """,
                StarterCode = """
                    int arrows = 0;
                    string status;
                    if (arrows > 0)
                    {
                        status = "ready";
                    }
                    else
                    {
                        status = "empty";
                    }

                    Console.WriteLine($"Quiver: {status}");
                    """,
                ExpectedOutput = "Quiver: empty",
                MustContain = [" ? "],
                MustNotContain = ["if ("],
                Hint = "Declare and choose at once: string status = the condition, ?, the value when it's true, :, the value when it's false.",
                Solution = """
                    int arrows = 0;
                    string status = arrows > 0 ? "ready" : "empty";

                    Console.WriteLine($"Quiver: {status}");
                    """,
            },
            new Exercise
            {
                Id = "1.18.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A method that is one expression",
                Prompt = """
                    Write a method `int Heal(int health, int amount)` whose body is a single expression after `=>`: the health plus the amount, but never more than 100. Print `Heal(70, 20)` and `Heal(90, 30)`:

                    ```text
                    90
                    100
                    ```
                    """,
                ExpectedOutput = "90\n100",
                MustContain = ["=>"],
                MustNotContain = ["return"],
                Hint = "After => there's room for one expression, not statements. Math.Min(health + amount, 100) is one expression that caps the value.",
                Solution = """
                    Console.WriteLine(Heal(70, 20));
                    Console.WriteLine(Heal(90, 30));

                    int Heal(int health, int amount) => Math.Min(health + amount, 100);
                    """,
            },
            new Exercise
            {
                Id = "1.18.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: words for ratings",
                Prompt = """
                    Without looking back, write a program that loops over `int[] ratings = [3, 1, 5];` and, for each rating, uses a switch expression to turn it into a word: 1 is `poor`, 2 is `fine`, 3 is `great`, and anything else is `unknown`. Print:

                    ```text
                    Rating 3: great
                    Rating 1: poor
                    Rating 5: unknown
                    ```
                    """,
                ExpectedOutput = "Rating 3: great\nRating 1: poor\nRating 5: unknown",
                MustContain = ["switch"],
                MustNotContain = ["case"],
                Hint = "string word = rating switch { 1 => \"poor\", ... _ => \"unknown\", }; and remember the ; after the closing brace.",
                Solution = """
                    int[] ratings = [3, 1, 5];

                    foreach (int rating in ratings)
                    {
                        string word = rating switch
                        {
                            1 => "poor",
                            2 => "fine",
                            3 => "great",
                            _ => "unknown",
                        };
                        Console.WriteLine($"Rating {rating}: {word}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A statement where a value should be",
                Prompt = """
                    This won't compile. Among its errors is **CS1525**, `Invalid expression term 'if'`: an if statement is sitting where a value should be. Rewrite line 2 with an expression, so the program prints:

                    ```text
                    Squire
                    ```
                    """,
                StarterCode = """
                    int level = 7;
                    string title = if (level >= 10) { "Knight" } else { "Squire" };
                    Console.WriteLine(title);
                    """,
                ExpectedOutput = "Squire",
                MustNotContain = ["if ("],
                Hint = "After = C# needs an expression. The ?: operator is the expression that does what this if was trying to do.",
                Solution = """
                    int level = 7;
                    string title = level >= 10 ? "Knight" : "Squire";
                    Console.WriteLine(title);
                    """,
            },
            new Exercise
            {
                Id = "1.18.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One-line methods that do and that give",
                Prompt = """
                    Write two one-line methods with `=>`. `string Greeting(string name)` gives back `Welcome, ` and the name and `!`. `void Greet(string name)` prints the greeting: a void method's body after `=>` can be a call, because a call can stand alone as a statement. Call `Greet("Ayla")` and `Greet("Bram")`:

                    ```text
                    Welcome, Ayla!
                    Welcome, Bram!
                    ```
                    """,
                ExpectedOutput = "Welcome, Ayla!\nWelcome, Bram!",
                MustContain = ["string Greeting(string name) =>", "void Greet(string name) =>"],
                Hint = "Greeting's body is a $\"...\" expression. Greet's body is the call Console.WriteLine(Greeting(name)).",
                Solution = """
                    Greet("Ayla");
                    Greet("Bram");

                    string Greeting(string name) => $"Welcome, {name}!";

                    void Greet(string name) => Console.WriteLine(Greeting(name));
                    """,
            },
            new Exercise
            {
                Id = "1.18.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A combat line from expressions",
                Prompt = """
                    Build a combat log line from expressions alone, with no if statements. Write three one-line methods with `=>`:

                    - `int Damage(int baseDamage, bool critical)`: double the base damage on a critical, otherwise the base damage.
                    - `string Ending(bool critical)`: ` Critical!`, with a space in front, on a critical, otherwise empty text.
                    - `string HitLine(string attacker, int baseDamage, bool critical)`: the whole line, using the other two.

                    Print `HitLine("Ayla", 12, true)` and `HitLine("Bram", 9, false)`:

                    ```text
                    Ayla hits for 24 damage. Critical!
                    Bram hits for 9 damage.
                    ```
                    """,
                ExpectedOutput = "Ayla hits for 24 damage. Critical!\nBram hits for 9 damage.",
                MustContain = ["=>", " ? "],
                MustNotContain = ["if ("],
                Hint = "Damage and Ending are each one ?: expression. HitLine is one $\"...\" expression with {Damage(baseDamage, critical)} and {Ending(critical)} inside it.",
                Solution = """
                    Console.WriteLine(HitLine("Ayla", 12, true));
                    Console.WriteLine(HitLine("Bram", 9, false));

                    int Damage(int baseDamage, bool critical) => critical ? baseDamage * 2 : baseDamage;

                    string Ending(bool critical) => critical ? " Critical!" : "";

                    string HitLine(string attacker, int baseDamage, bool critical) =>
                        $"{attacker} hits for {Damage(baseDamage, critical)} damage.{Ending(critical)}";
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.18.2.d1",
                Prompt = "The compiler reports **CS0029**, `Cannot implicitly convert type 'void' to 'string'`, on line 2. WriteLine prints a line but gives nothing back, so there's no value to store. Keep the greeting in a variable, then print it, so the program prints `Welcome, Ayla!`.",
                BrokenCode = """
                    string name = "Ayla";
                    string greeting = Console.WriteLine($"Welcome, {name}!");
                    """,
                ExpectedOutput = "Welcome, Ayla!",
                Hint = "The value you want to store is the $\"...\" expression itself. Printing is a separate job, for a statement of its own.",
                Solution = """
                    string name = "Ayla";
                    string greeting = $"Welcome, {name}!";
                    Console.WriteLine(greeting);
                    """,
            },
            new DebugDrill
            {
                Id = "1.18.2.d2",
                Prompt = "The compiler reports **CS1002**, `; expected`. The switch expression is a value inside a declaration statement, and the statement still needs its `;`. Fix it so it prints `Adept`.",
                BrokenCode = """
                    int level = 15;
                    string rank = level switch
                    {
                        < 10 => "Novice",
                        < 20 => "Adept",
                        _ => "Veteran",
                    }
                    Console.WriteLine(rank);
                    """,
                ExpectedOutput = "Adept",
                Hint = "A statement ends with ; or with the brace of a block. The brace after the last arm closes an expression, not a block.",
                Solution = """
                    int level = 15;
                    string rank = level switch
                    {
                        < 10 => "Novice",
                        < 20 => "Adept",
                        _ => "Veteran",
                    };
                    Console.WriteLine(rank);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an expression?",
                null,
                ["Code that works out to a value", "A complete instruction ending with ;", "A line that starts with a keyword", "A note that explains the code"],
                0,
                "An expression works out to a value, like 12 + 8 or a call to a method that returns one. Statements are the complete instructions built around them."),
            new QuizQuestion(
                "Which of these can stand alone as a statement?",
                null,
                ["gold += 10;", "gold + 10;", "gold > 10;", "\"Ayla\";"],
                0,
                "Only assignments, calls, ++, -- and new can stand alone. gold += 10 is an assignment; the others are values that would go nowhere, so they're CS0201."),
            new QuizQuestion(
                "Why won't this compile?",
                "int damage = if (critical) { 20 } else { 10 };",
                ["if is a statement, but after = C# needs an expression", "The braces are in the wrong place", "An int can't hold 20", "critical needs to be in quotes"],
                0,
                "After = there must be a value. if chooses what to do and gives no value; critical ? 20 : 10 is the expression that does this job."),
            new QuizQuestion(
                "What is syntax?",
                null,
                ["The rules for how code must be written, like a language's grammar", "The values a program prints", "The compiler's list of errors", "Another word for a statement"],
                0,
                "Syntax is C#'s grammar: how statements and expressions fit together. Breaking it, like leaving out a ;, is a syntax error."),
            new QuizQuestion(
                "Which pair makes the same kind of choice, once as a statement and once as an expression?",
                null,
                ["An if statement and the ?: operator", "A for loop and a while loop", "Write and WriteLine", "A variable and a constant"],
                0,
                "if chooses between actions; ?: chooses between values. A switch statement and a switch expression are another such pair."),
        ],
        RecapCards =
        [
            new RecapCard("1.18.2.c1", "Statement or expression: which one works out to a value?", "An expression. A statement does something, and is usually built around expressions."),
            new RecapCard("1.18.2.c2", "Which expressions can stand alone as statements?", "Assignments, method calls, ++ and --, and making an object with new. Anything else on its own is CS0201."),
            new RecapCard("1.18.2.c3", "How do you choose a value rather than an action?", "With an expression: the ?: operator or a switch expression. if and switch statements choose what to do."),
            new RecapCard("1.18.2.c4", "What is syntax?", "The rules for how code must be written: C#'s grammar. Breaking them, like leaving out a ;, is a syntax error."),
        ],
    };

    private static LessonContent TopLevelStatementsAndMain() => new()
    {
        LessonId = "1.18.3",
        Concept = """
            Every program you've written so far starts at its first line. But C# has a rule: a program starts in a method called Main. Both are true, because when you write statements straight into a file, the compiler writes Main for you. This lesson shows what it writes, and how to write it yourself.

            The place where a program starts running is its **entry point**. Every program has exactly one.

            **Top-level statements.** **Top-level statements** are statements written straight into a file, outside any method: the way you've written every program since lesson 1.1.1. They're the modern way, and the simplest.

            **The Main method.** The **Main method** is the method where a program starts. Before top-level statements arrived, in C# 9 in 2020, every C# program spelled it out, so you'll meet it in older tutorials, in books and in plenty of real projects.

            Think of a play. A short sketch just starts: the actors walk on and begin. A long play's script opens with a page headed Act 1, Scene 1. Either way, there's one place where the performance begins.

            **The same program, both ways:**

            ```
            Console.WriteLine("The gates of Emberfall open.");
            ```

            ```
            class Program
            {
                static void Main()
                {
                    Console.WriteLine("The gates of Emberfall open.");
                }
            }
            ```

            Both print `The gates of Emberfall open.`

            **The second one, piece by piece:**

            - `class Program` makes a class to hold Main, because every method lives in a class (lesson 1.13.1). Program is the usual name, but any name works. You'll also see `static class Program`, which works the same way, because Main is static.
            - `static void Main()` is the Main method. static means it belongs to the class itself, so the runtime can start it without making anything first. void means it gives nothing back.
            - Its body holds the program's statements. When the last one has run, the program ends.

            **What the compiler writes for you.** With top-level statements, the compiler puts your statements into a method that works just like Main, inside a class called Program. The methods you write at the bottom of the file end up inside that method too, which is why they're local functions (lesson 1.13.6).

            **Methods beside Main.** With a Main method, the program's other methods go in the class next to it, each with static, and Main calls them by name:

            ```
            class Program
            {
                static void Main()
                {
                    Console.WriteLine(Double(21));
                }

                static int Double(int number) => number * 2;
            }
            ```

            **The rules:**

            1. A program has exactly one entry point: top-level statements, or a static Main method.
            2. In a project with several files, only one file may have top-level statements.
            3. Top-level statements come first in their file, before any class.
            4. Main is spelled with a capital M, and is static.
            5. Main often takes `string[] args`: words typed after the program's name when it's started from a command line. Sharpen starts programs with none, so args is empty.
            6. Main can give back a whole number instead of void: `static int Main()`, ending with a return. That number is the program's **exit code**, and 0 means all went well.

            **Common mistakes:**

            - `static void main()` with a small m, or Main without static: **CS5001**, `Program does not contain a static 'Main' method suitable for an entry point`.
            - Top-level statements in two files of one project: **CS8802**, `Only one compilation unit can have top-level statements.` A compilation unit is one code file.
            - Top-level statements and a Main method in the same program: warning **CS7022**, `The entry point of the program is global code; ignoring 'Game.Main()' entry point.` The program runs, but Main is ignored.
            - A statement below a class: **CS8803**, as in lesson 1.13.1.
            """,
        UnderTheHood = """
            The method the compiler writes for top-level statements has a name you couldn't type yourself, `<Main>$`, so it can never clash with a method of yours. Like a Main you'd write, it takes `string[] args`, so top-level statements can use `args` too.

            What it gives back depends on your statements. If they use `return` with a number, such as `return 3;` at the end, the compiler makes it return an int, and 3 becomes the exit code. A plain `return;`, which lesson 1.12.5 used to end a program early, keeps it void. Sharpen shows any exit code other than 0 when a program finishes, beside how long it ran.

            Main doesn't need public. The compiler marks Main as the entry point in the assembly, and the runtime starts there, whatever its access.

            Why did C# change? A beginner's first program used to be about a dozen lines, with a class, a Main and braces inside braces, just to print one line. Top-level statements made the first program one line long, while still being Main underneath. For a big program, many teams still write Main out, so the entry point is plain to see. Both are C#, and now you can read either.
            """,
        Words =
        [
            new GlossaryWord("exit code", "A whole number a program gives back when it ends. 0 means it went well; anything else usually means something went wrong."),
        ],
        Examples =
        [
            new WorkedExample(
                "The same program, with Main",
                """
                class Program
                {
                    static void Main()
                    {
                        Console.WriteLine("The gates of Emberfall open.");
                        Console.WriteLine("A guard waves you through.");
                    }
                }
                """,
                """
                This prints `The gates of Emberfall open.` and then `A guard waves you through.`

                The runtime starts the program at Main, the entry point. Its two statements run from top to bottom, as statements always do, and when the last one finishes, so does the program.

                **Try this:** write the same two lines as top-level statements, with no class and no Main. The output is the same: the compiler writes the Main for you.
                """),
            new WorkedExample(
                "Main and its helpers",
                """
                class Program
                {
                    static void Main()
                    {
                        int gold = 50;
                        gold = Buy(gold, "torch", 2);
                        gold = Buy(gold, "rope", 3);
                        Console.WriteLine($"Gold left: {gold}");
                    }

                    static int Buy(int gold, string item, int price)
                    {
                        Console.WriteLine($"You buy a {item} for {price} gold.");
                        return gold - price;
                    }
                }
                """,
                """
                This prints:

                ```text
                You buy a torch for 2 gold.
                You buy a rope for 3 gold.
                Gold left: 45
                ```

                Buy sits in the class beside Main, with static, so Main can call it by name. With top-level statements, Buy would go at the bottom of the file instead, as a local function.

                **Try this:** take static off Buy. The compiler reports an error, because static Main can't call a method that belongs to an object. Part 2 explains objects.
                """),
            new WorkedExample(
                "args in Sharpen",
                """
                class Program
                {
                    static void Main(string[] args)
                    {
                        Console.WriteLine($"Words after the program's name: {args.Length}");
                    }
                }
                """,
                """
                This prints `Words after the program's name: 0`.

                args is an array of strings, filled with the words typed after a program's name when it's started from a command line on a PC. Sharpen starts programs from the Run button, with no words at all, so the array is empty and its Length is 0.

                **Try this:** add `Console.WriteLine(args.Length);` as a line of a top-level program instead. It prints 0 too: the Main the compiler writes has args as well.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                class Program
                {
                    static void Main()
                    {
                        Console.WriteLine("A");
                        Console.WriteLine(Shout("b"));
                    }

                    static string Shout(string word) => word.ToUpper() + "!";
                }
                """,
                "What does this print?",
                ["A, then B!", "Only A", "B!, then A", "Nothing: methods beside Main never run"],
                0,
                "The program starts at Main. Its first line prints A, and its second calls Shout, which gives back B!. A method beside Main runs whenever Main calls it."),
            new PredictQuestion(
                """
                static class Program
                {
                    static void main()
                    {
                        Console.WriteLine("Hello");
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS5001: there's no static Main, because main has a small m", "It prints Hello", "It prints hello", "Warning CS5001, then Hello"],
                0,
                "C# is case-sensitive, so main isn't Main. With no top-level statements and no Main, the program has no entry point, and CS5001 is an error."),
            new PredictQuestion(
                """
                Console.WriteLine("Top");

                static class Game
                {
                    static void Main()
                    {
                        Console.WriteLine("Main");
                    }
                }
                """,
                "What does this print?",
                ["Top, with warning CS7022", "Main", "Top, then Main", "Main, then Top"],
                0,
                "With top-level statements, they're the entry point. The compiler warns with CS7022 that it's ignoring Game.Main, which never runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.18.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first Main",
                Prompt = """
                    Write a program with a class called Program and a Main method that prints:

                    ```text
                    The gates of Emberfall open.
                    ```
                    """,
                ExpectedOutput = "The gates of Emberfall open.",
                MustContain = ["class Program", "static void Main()"],
                Hint = "class Program, braces, then static void Main() with its own braces, and the WriteLine inside.",
                Solution = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("The gates of Emberfall open.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Spell it out",
                Prompt = """
                    This program uses top-level statements. Rewrite it with a class called Program and a Main method, so it prints the same:

                    ```text
                    The Sleeping Fox
                    Rooms: 1 gold a night
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("The Sleeping Fox");
                    Console.WriteLine("Rooms: 1 gold a night");
                    """,
                ExpectedOutput = "The Sleeping Fox\nRooms: 1 gold a night",
                MustContain = ["class Program", "static void Main()"],
                Hint = "Wrap the two statements in Main's body, and Main in the class. Indent each level four spaces.",
                Solution = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("The Sleeping Fox");
                            Console.WriteLine("Rooms: 1 gold a night");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.3.e3",
                Tier = ExerciseTier.Core,
                Title = "No entry point",
                Prompt = "The compiler reports **CS5001**, `Program does not contain a static 'Main' method suitable for an entry point`. There is a method that's meant to be the entry point, but C# can't find it. Fix it so the program prints `Welcome back, traveller.`",
                StarterCode = """
                    static class Program
                    {
                        static void main()
                        {
                            Console.WriteLine("Welcome back, traveller.");
                        }
                    }
                    """,
                ExpectedOutput = "Welcome back, traveller.",
                Hint = "C# is case-sensitive. Compare the method's name with the one the entry point must have.",
                Solution = """
                    static class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("Welcome back, traveller.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.3.e4",
                Tier = ExerciseTier.Core,
                Title = "A helper beside Main",
                Prompt = """
                    Write a program with a class Program holding Main and a second method, `static int TotalCost(int price, int count)`. Main uses it to work out what 3 torches cost at 2 gold each, and prints:

                    ```text
                    3 torches cost 6 gold.
                    ```
                    """,
                ExpectedOutput = "3 torches cost 6 gold.",
                MustContain = ["static void Main()", "static int TotalCost(int price, int count)"],
                MustNotContain = ["6 gold"],
                Hint = "TotalCost goes inside the class but outside Main, with static. Main calls it by name: TotalCost(2, 3).",
                Solution = """
                    class Program
                    {
                        static void Main()
                        {
                            int count = 3;
                            Console.WriteLine($"{count} torches cost {TotalCost(2, count)} gold.");
                        }

                        static int TotalCost(int price, int count) => price * count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a greeting in Main",
                Prompt = """
                    Without looking back, write a program with a class Program and a Main method that asks `What is your name, traveller?`, reads the answer and greets them. The check types `Wren`:

                    ```text
                    What is your name, traveller?
                    Well met, Wren.
                    ```
                    """,
                ExpectedOutput = "What is your name, traveller?\nWell met, Wren.",
                Input = ["Wren"],
                MustContain = ["static void Main(", "Console.ReadLine()"],
                Hint = "Inside Main, it's the same as ever: WriteLine the question, then string name = Console.ReadLine() ?? \"\";.",
                Solution = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("What is your name, traveller?");
                            string name = Console.ReadLine() ?? "";
                            Console.WriteLine($"Well met, {name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The short way round",
                Prompt = """
                    Rewrite this program with top-level statements: no class and no Main. Spend becomes a method at the bottom of the file. It should still print:

                    ```text
                    Gold left: 25
                    ```
                    """,
                StarterCode = """
                    class Program
                    {
                        static void Main()
                        {
                            int gold = 40;
                            gold = Spend(gold, 15);
                            Console.WriteLine($"Gold left: {gold}");
                        }

                        static int Spend(int gold, int price) => gold - price;
                    }
                    """,
                ExpectedOutput = "Gold left: 25",
                MustNotContain = ["Main", "class"],
                Hint = "Main's three statements become the top of the file. Spend goes below them, without static.",
                Solution = """
                    int gold = 40;
                    gold = Spend(gold, 15);
                    Console.WriteLine($"Gold left: {gold}");

                    int Spend(int current, int price) => current - price;
                    """,
            },
            new Exercise
            {
                Id = "1.18.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A shop with Main",
                Prompt = """
                    Write a program with a class Program holding Main and two helpers. `static int Price(string item)` is a switch expression: a torch costs 2, a rope 3, anything else 0. `static void Buy(string item, int count)` prints a line like `2 x torch: 4 gold`. Main buys 2 torches and 1 rope:

                    ```text
                    2 x torch: 4 gold
                    1 x rope: 3 gold
                    ```
                    """,
                ExpectedOutput = "2 x torch: 4 gold\n1 x rope: 3 gold",
                MustContain = ["static void Main()", "static int Price(string item)", "static void Buy(string item, int count)"],
                Hint = "Buy prints {count} x {item}: {Price(item) * count} gold. Main is just the two calls to Buy.",
                Solution = """
                    class Program
                    {
                        static void Main()
                        {
                            Buy("torch", 2);
                            Buy("rope", 1);
                        }

                        static int Price(string item) => item switch
                        {
                            "torch" => 2,
                            "rope" => 3,
                            _ => 0,
                        };

                        static void Buy(string item, int count)
                        {
                            Console.WriteLine($"{count} x {item}: {Price(item) * count} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The training dummy, with Main",
                Prompt = """
                    Write the training dummy as a program with a Main method. The dummy starts with 50 health, and the hero's swings do 12, 0, 18 and 25 damage, kept in an array. For each swing, take the damage off, never going below 0, and print a line made by a method `static string RoundLine(int round, int damage, int health)`: a swing of 0 is a miss. If the dummy ends at 0, print `The dummy falls apart!` after the last round:

                    ```text
                    Round 1: 12 damage. Dummy: 38
                    Round 2: miss. Dummy: 38
                    Round 3: 18 damage. Dummy: 20
                    Round 4: 25 damage. Dummy: 0
                    The dummy falls apart!
                    ```
                    """,
                ExpectedOutput = "Round 1: 12 damage. Dummy: 38\nRound 2: miss. Dummy: 38\nRound 3: 18 damage. Dummy: 20\nRound 4: 25 damage. Dummy: 0\nThe dummy falls apart!",
                MustContain = ["static void Main()", "static string RoundLine(int round, int damage, int health)"],
                Hint = "In Main, loop over the swings with a round counter starting at 1. Math.Max(health - damage, 0) stops at 0. RoundLine can be one ?: expression choosing between the miss line and the damage line.",
                Solution = """
                    class Program
                    {
                        static void Main()
                        {
                            int dummyHealth = 50;
                            int[] swings = [12, 0, 18, 25];

                            for (int round = 1; round <= swings.Length; round++)
                            {
                                int damage = swings[round - 1];
                                dummyHealth = Math.Max(dummyHealth - damage, 0);
                                Console.WriteLine(RoundLine(round, damage, dummyHealth));
                            }

                            if (dummyHealth == 0)
                            {
                                Console.WriteLine("The dummy falls apart!");
                            }
                        }

                        static string RoundLine(int round, int damage, int health) =>
                            damage == 0
                                ? $"Round {round}: miss. Dummy: {health}"
                                : $"Round {round}: {damage} damage. Dummy: {health}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.18.3.d1",
                Prompt = "The compiler reports **CS5001**, `Program does not contain a static 'Main' method suitable for an entry point`. The name is right this time, but the method is missing a word. Fix it so the program prints `The inn is open.`",
                BrokenCode = """
                    class Program
                    {
                        void Main()
                        {
                            Console.WriteLine("The inn is open.");
                        }
                    }
                    """,
                ExpectedOutput = "The inn is open.",
                Hint = "The runtime starts Main without making anything first, so Main must belong to the class itself.",
                Solution = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine("The inn is open.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.18.3.d2",
                Prompt = """
                    Sharpen shows warning **CS7022**, `The entry point of the program is global code; ignoring 'Game.Main()' entry point.`, and the program prints only `Loading...`. Keep the Main method, and make the program print both lines:

                    ```text
                    Loading...
                    Welcome to Emberfall!
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("Loading...");

                    static class Game
                    {
                        static void Main()
                        {
                            Console.WriteLine("Welcome to Emberfall!");
                        }
                    }
                    """,
                ExpectedOutput = "Loading...\nWelcome to Emberfall!",
                Hint = "A program has one entry point. While there's a top-level statement, it wins and Main is ignored. Move that statement into Main.",
                Solution = """
                    static class Game
                    {
                        static void Main()
                        {
                            Console.WriteLine("Loading...");
                            Console.WriteLine("Welcome to Emberfall!");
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
                ["The place where it starts running", "Its first class", "Its last line", "The Run button"],
                0,
                "The entry point is where a program starts: top-level statements, or a static Main method. Every program has exactly one."),
            new QuizQuestion(
                "What does the compiler do with top-level statements?",
                null,
                ["Puts them in a method that works like Main, inside a class called Program", "Runs them before Main", "Copies them into every method", "Nothing: they run without any method"],
                0,
                "Top-level statements are Main underneath. The compiler writes the method and its class for you."),
            new QuizQuestion(
                "Which of these can be a program's entry point?",
                null,
                ["static void Main()", "void Main()", "static void main()", "static void Start()"],
                0,
                "The entry point must be called Main, with a capital M, and be static. Anything else gets CS5001 when there are no top-level statements."),
            new QuizQuestion(
                "Two files in one project both have top-level statements. What happens?",
                null,
                ["Error CS8802: only one file may have them", "Both files run, one after the other", "The first file runs and the second is ignored", "They're joined into one Main"],
                0,
                "A program can only start in one place, so only one file can hold top-level statements. Other files hold classes and other types."),
            new QuizQuestion(
                "With a Main method, where do the program's other methods go?",
                null,
                ["In the class beside Main, each with static", "Above the class, at the top of the file", "In a second Main method", "Anywhere: C# finds them"],
                0,
                "Every method lives in a class. Next to Main, with static, Main can call them by name."),
        ],
        RecapCards =
        [
            new RecapCard("1.18.3.c1", "What are top-level statements?", "Statements written straight into a file, outside any method. The compiler wraps them in a Main-like method for you."),
            new RecapCard("1.18.3.c2", "Write the smallest program with a Main method.", "class Program { static void Main() { Console.WriteLine(\"Hi\"); } }, with each brace on its own line."),
            new RecapCard("1.18.3.c3", "What does CS5001 mean?", "There's no entry point: no top-level statements and no static Main. Check the capital M and the word static."),
            new RecapCard("1.18.3.c4", "What is args?", "The string[] Main can take: words typed after the program's name on a command line. In Sharpen it's always empty."),
        ],
    };

    private static LessonContent Namespaces() => new()
    {
        LessonId = "1.18.4",
        Concept = """
            You've written `System.Text.StringBuilder` many times. That's the type's full name: StringBuilder, in a group called System.Text. The group is a **namespace**: a named group for types, so that names in different parts of a program, or in different libraries, never clash.

            **Why you'd want one.** Emberfall will have hundreds of types. The inn and the forge might each want a class called Sign; the world and the dungeons might each want a Map. Put them in different namespaces, such as Emberfall.Inn and Emberfall.Forge, and each keeps its short name without getting in the other's way. .NET does the same with its thousands of types.

            Think of street names. Lots of towns have a High Street, so "High Street" alone could be anywhere, but "High Street, Ashford" is exact. The namespace is the town, and the type is the street.

            **A namespace of your own:**

            ```
            Console.WriteLine(Emberfall.Combat.Rules.CriticalDamage(7));

            namespace Emberfall.Combat
            {
                static class Rules
                {
                    public static int CriticalDamage(int baseDamage) => baseDamage * 2;
                }
            }
            ```

            ```text
            14
            ```

            **Piece by piece:**

            - `namespace Emberfall.Combat` declares a namespace. The dot makes it a namespace inside another one: Combat, inside Emberfall.
            - Its braces hold the types that belong to it: here, one static class.
            - The class's full name is now `Emberfall.Combat.Rules`. Code outside the namespace, like the statement at the top, writes the full name.
            - Code inside Emberfall.Combat can use the short name, Rules.

            **.NET's namespaces.** Console, Math and DateTime are in the namespace System, so their full names are System.Console, System.Math and System.DateTime. StringBuilder and Encoding are in System.Text, and CultureInfo is in System.Globalization. You've never had to write `System.` in front of Console, because Sharpen adds a line to every program that brings System in. Lessons 1.18.5 and 1.18.6 show how that works.

            **One namespace for a whole file.** A file holding only types, with no top-level statements, can put everything in one namespace with a single line at the top: `namespace Emberfall;`, with a semicolon and no braces. That's a **file-scoped namespace**: one that covers the whole file. Sharpen's Class library template starts its second file this way, with `namespace Library;`. A file can have only one, and it can't share a file with top-level statements.

            **The rules:**

            1. A namespace holds types, such as classes and enums. Methods go inside a class, never straight in a namespace.
            2. Name it like a class, with a capital at the start of each word and dots between the parts. Start with the game's or the project's name: Emberfall.Combat, Emberfall.Shop.
            3. Outside the namespace, write a type's full name: the namespace, a dot, then the type.
            4. In a file with top-level statements, namespaces go below them, like classes.

            **Common mistakes:**

            - The short name from outside. `Rules.CriticalDamage(7)` at the top of the file is **CS0103**, `The name 'Rules' does not exist in the current context`.
            - A short name used as a type: `StringBuilder log = new StringBuilder();` is **CS0246**, as in lesson 1.9.12.
            - A typo after the namespace. `System.Text.StringBulider` is **CS0234**, `The type or namespace name 'StringBulider' does not exist in the namespace 'System.Text' (are you missing an assembly reference?)`.
            - A method straight in a namespace: **CS0116**, `A namespace cannot directly contain members such as fields, methods or statements`.
            - A namespace above the statements: **CS8803**.
            """,
        UnderTheHood = """
            A namespace isn't something your program holds while it runs, the way it holds a variable. It's part of each type's name: in the IL, your class is simply called Emberfall.Combat.Rules.

            That's why one namespace can be spread over many files, and over many assemblies. Every file that declares `namespace Emberfall.Combat` adds its types to the same namespace, and the types in System come from several of .NET's assemblies.

            Code that isn't in any namespace, like your top-level statements and the classes you wrote in unit 1.13, is in the global namespace: the unnamed one at the very top, which every other namespace sits inside. Its types can be used by their short names from anywhere, even from inside Emberfall.Combat.

            Look again at the end of CS0246's message: `are you missing a using directive or an assembly reference?` The first half is the next lesson. The second half means the type might be in an assembly your project doesn't use. In Sharpen, all of .NET's library is always there, so for .NET's own types, the answer is the namespace.
            """,
        Words =
        [
            new GlossaryWord("file-scoped namespace", "A namespace written as one line ending in a semicolon, such as namespace Emberfall;, which puts everything in the file inside it."),
        ],
        Examples =
        [
            new WorkedExample(
                "A namespace of your own",
                """
                Console.WriteLine(Emberfall.Combat.Rules.CriticalDamage(7));

                namespace Emberfall.Combat
                {
                    static class Rules
                    {
                        public static int CriticalDamage(int baseDamage) => baseDamage * 2;
                    }
                }
                """,
                """
                This prints `14`.

                The statement at the top is outside every namespace, so it writes Rules' full name: the namespace, Emberfall.Combat, then a dot, then Rules. After that it's the call you know from lesson 1.13.1: the class, a dot, the method.

                **Try this:** shorten the call to `Rules.CriticalDamage(7)`. The compiler stops with **CS0103**: from the top of the file, there's no Rules without its namespace.
                """),
            new WorkedExample(
                "Two Signs, no clash",
                """
                Console.WriteLine(Emberfall.Inn.Sign.Text());
                Console.WriteLine(Emberfall.Forge.Sign.Text());

                namespace Emberfall.Inn
                {
                    static class Sign
                    {
                        public static string Text() => "The Sleeping Fox: rooms 1 gold a night";
                    }
                }

                namespace Emberfall.Forge
                {
                    static class Sign
                    {
                        public static string Text() => "Bram's Forge: blades sharpened while you wait";
                    }
                }
                """,
                """
                This prints the inn's sign and then the forge's.

                Both classes are called Sign, and that's fine: their full names are Emberfall.Inn.Sign and Emberfall.Forge.Sign, which are different. Without the namespaces, two classes called Sign would be an error.

                **Try this:** add a third namespace, Emberfall.Stables, with a Sign of its own, and print it too.
                """),
            new WorkedExample(
                "A whole file in one namespace",
                """
                namespace Emberfall;

                class Program
                {
                    static void Main()
                    {
                        Console.WriteLine(Rules.Graze(9));
                        Console.WriteLine(System.Math.Max(3, 8));
                    }
                }

                static class Rules
                {
                    public static int Graze(int baseDamage) => baseDamage / 2;
                }
                """,
                """
                This prints `4` and then `8`.

                The first line puts everything in the file into the namespace Emberfall, so the classes are Emberfall.Program and Emberfall.Rules. Main and Rules are in the same namespace, so Main can call Rules by its short name. There are no top-level statements, so the program starts at Main (lesson 1.18.3).

                The second line in Main writes Math's full name, System.Math, to show it's there: `Math.Max(3, 8)` works just the same.

                **Try this:** add `Console.WriteLine("Hi");` as the very first line, above the namespace. It becomes a top-level statement, which can't share a file with a file-scoped namespace, and the compiler reports errors.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Emberfall.Shop.Prices.Potion() * 2);

                namespace Emberfall.Shop
                {
                    static class Prices
                    {
                        public static int Potion() => 25;
                    }
                }
                """,
                "What does this print?",
                ["50", "25", "Emberfall.Shop.Prices.Potion() * 2", "Error CS0103: Prices doesn't exist"],
                0,
                "The full name reaches Prices in its namespace. Potion gives back 25, and the statement doubles it."),
            new PredictQuestion(
                """
                Console.WriteLine(Prices.Potion());

                namespace Emberfall.Shop
                {
                    static class Prices
                    {
                        public static int Potion() => 25;
                    }
                }
                """,
                "What happens when you run this?",
                ["Error CS0103: the top of the file is outside Emberfall.Shop, so it needs the full name", "It prints 25", "It prints 0", "Error CS0116: a namespace can't hold a class"],
                0,
                "Prices' full name is Emberfall.Shop.Prices. The statement isn't in that namespace, so the short name means nothing there."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.18.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The full name",
                Prompt = "This stops with **CS0103**, `The name 'Rules' does not exist in the current context`. Rules is in the namespace Emberfall.Combat, and the top of the file isn't. Fix the call so the program prints `14`.",
                StarterCode = """
                    Console.WriteLine(Rules.CriticalDamage(7));

                    namespace Emberfall.Combat
                    {
                        static class Rules
                        {
                            public static int CriticalDamage(int baseDamage) => baseDamage * 2;
                        }
                    }
                    """,
                ExpectedOutput = "14",
                MustContain = ["Emberfall.Combat.Rules.CriticalDamage("],
                Hint = "From outside a namespace, a type's full name is the namespace, a dot, then the type.",
                Solution = """
                    Console.WriteLine(Emberfall.Combat.Rules.CriticalDamage(7));

                    namespace Emberfall.Combat
                    {
                        static class Rules
                        {
                            public static int CriticalDamage(int baseDamage) => baseDamage * 2;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The shop's namespace",
                Prompt = """
                    Write a namespace `Emberfall.Shop` holding a static class `Prices` with a method `public static int PotionCost(int count)`: 25 gold a potion. Above the namespace, print what 3 potions cost, using the method's full name:

                    ```text
                    3 potions cost 75 gold.
                    ```
                    """,
                ExpectedOutput = "3 potions cost 75 gold.",
                MustContain = ["namespace Emberfall.Shop", "Emberfall.Shop.Prices.PotionCost("],
                MustNotContain = ["75"],
                Hint = "The statement goes first, then namespace Emberfall.Shop with braces, the static class inside them, and the method inside that.",
                Solution = """
                    Console.WriteLine($"3 potions cost {Emberfall.Shop.Prices.PotionCost(3)} gold.");

                    namespace Emberfall.Shop
                    {
                        static class Prices
                        {
                            public static int PotionCost(int count) => count * 25;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.4.e3",
                Tier = ExerciseTier.Core,
                Title = ".NET's full names",
                Prompt = """
                    Console and Math live in the namespace System. Write a program that prints the better of two rolls, 4 and 9, writing both full names, `System.Console.WriteLine` and `System.Math.Max`:

                    ```text
                    Best roll: 9
                    ```
                    """,
                ExpectedOutput = "Best roll: 9",
                MustContain = ["System.Console.WriteLine(", "System.Math.Max("],
                MustNotContain = ["Best roll: 9"],
                Hint = "A full name is the namespace, a dot and the type, then the method as usual: System.Math.Max(4, 9).",
                Solution = """
                    System.Console.WriteLine($"Best roll: {System.Math.Max(4, 9)}");
                    """,
            },
            new Exercise
            {
                Id = "1.18.4.e4",
                Tier = ExerciseTier.Core,
                Title = "A typo after the dot",
                Prompt = "The compiler reports **CS0234**, `The type or namespace name 'StringBulider' does not exist in the namespace 'System.Text' (are you missing an assembly reference?)`. The namespace is right, but the type's name isn't. Fix it so the program prints `Wolves: 3`.",
                StarterCode = """
                    var tally = new System.Text.StringBulider();
                    tally.Append("Wolves: 3");
                    Console.WriteLine(tally.ToString());
                    """,
                ExpectedOutput = "Wolves: 3",
                Hint = "CS0234 says the namespace exists but has nothing by that name. Compare the name after System.Text. with StringBuilder, letter by letter.",
                Solution = """
                    var tally = new System.Text.StringBuilder();
                    tally.Append("Wolves: 3");
                    Console.WriteLine(tally.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.18.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: town and wilds",
                Prompt = """
                    Without looking back, write two namespaces, `Emberfall.Town` and `Emberfall.Wilds`, each holding a static class called `Weather` with a method `public static string Today()`. The town's gives back `light rain` and the wilds' gives back `thick fog`. Print both, using full names:

                    ```text
                    Town: light rain
                    Wilds: thick fog
                    ```
                    """,
                ExpectedOutput = "Town: light rain\nWilds: thick fog",
                MustContain = ["namespace Emberfall.Town", "namespace Emberfall.Wilds", "Emberfall.Town.Weather.Today()", "Emberfall.Wilds.Weather.Today()"],
                Hint = "Two classes can share the name Weather because their full names differ: Emberfall.Town.Weather and Emberfall.Wilds.Weather.",
                Solution = """
                    Console.WriteLine($"Town: {Emberfall.Town.Weather.Today()}");
                    Console.WriteLine($"Wilds: {Emberfall.Wilds.Weather.Today()}");

                    namespace Emberfall.Town
                    {
                        static class Weather
                        {
                            public static string Today() => "light rain";
                        }
                    }

                    namespace Emberfall.Wilds
                    {
                        static class Weather
                        {
                            public static string Today() => "thick fog";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One line for the whole file",
                Prompt = "This program has a Main method and no top-level statements. Put the whole file in the namespace Emberfall with one file-scoped line at the very top. It should still print `4`.",
                StarterCode = """
                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine(Rules.Graze(9));
                        }
                    }

                    static class Rules
                    {
                        public static int Graze(int baseDamage) => baseDamage / 2;
                    }
                    """,
                ExpectedOutput = "4",
                MustContain = ["namespace Emberfall;"],
                Hint = "The file-scoped form is the word namespace, the name and a semicolon, with no braces. Everything below it belongs to that namespace.",
                Solution = """
                    namespace Emberfall;

                    class Program
                    {
                        static void Main()
                        {
                            Console.WriteLine(Rules.Graze(9));
                        }
                    }

                    static class Rules
                    {
                        public static int Graze(int baseDamage) => baseDamage / 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Neighbours use short names",
                Prompt = """
                    Write a namespace `Emberfall.Quests` with two static classes. `Rewards` has `public static int Gold(int level)`: 10 gold per level. `Board` has `public static string Notice(string title, int level)`, which uses Rewards by its short name, because they're in the same namespace. Print two notices from the top of the file:

                    ```text
                    Wolves at the mill (level 3): 30 gold
                    The drowned bell (level 7): 70 gold
                    ```
                    """,
                ExpectedOutput = "Wolves at the mill (level 3): 30 gold\nThe drowned bell (level 7): 70 gold",
                MustContain = ["namespace Emberfall.Quests", "Emberfall.Quests.Board.Notice(", "Rewards.Gold("],
                MustNotContain = ["Quests.Rewards"],
                Hint = "Inside the namespace, Board can write Rewards.Gold(level). Outside it, the top of the file needs Emberfall.Quests.Board.Notice(...).",
                Solution = """
                    Console.WriteLine(Emberfall.Quests.Board.Notice("Wolves at the mill", 3));
                    Console.WriteLine(Emberfall.Quests.Board.Notice("The drowned bell", 7));

                    namespace Emberfall.Quests
                    {
                        static class Rewards
                        {
                            public static int Gold(int level) => level * 10;
                        }

                        static class Board
                        {
                            public static string Notice(string title, int level) => $"{title} (level {level}): {Rewards.Gold(level)} gold";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Combat and loot",
                Prompt = """
                    Write two namespaces for a fight. In `Emberfall.Combat`, a static class `Attack` has `public static int Damage(int might, int armour)`: might take away armour, but at least 1. In `Emberfall.Items`, a static class `Loot` has `public static string For(string enemy)`: `wolf pelt` for a wolf, `3 gold` for a bandit, and `nothing` for anything else. Wolves never carry gold.

                    Then a hero with Might 12 hits each enemy in `["wolf", "bandit", "slime"]`, whose armour is `[2, 5, 15]`, using full names:

                    ```text
                    You hit the wolf for 10. It drops: wolf pelt.
                    You hit the bandit for 7. It drops: 3 gold.
                    You hit the slime for 1. It drops: nothing.
                    ```
                    """,
                ExpectedOutput = "You hit the wolf for 10. It drops: wolf pelt.\nYou hit the bandit for 7. It drops: 3 gold.\nYou hit the slime for 1. It drops: nothing.",
                MustContain = ["namespace Emberfall.Combat", "namespace Emberfall.Items", "Emberfall.Combat.Attack.Damage(", "Emberfall.Items.Loot.For("],
                Hint = "Damage is Math.Max(might - armour, 1). Loot.For is a switch expression. Loop over the enemies with a for loop, so the same index finds each enemy's armour.",
                Solution = """
                    int might = 12;
                    string[] enemies = ["wolf", "bandit", "slime"];
                    int[] armour = [2, 5, 15];

                    for (int i = 0; i < enemies.Length; i++)
                    {
                        int damage = Emberfall.Combat.Attack.Damage(might, armour[i]);
                        string loot = Emberfall.Items.Loot.For(enemies[i]);
                        Console.WriteLine($"You hit the {enemies[i]} for {damage}. It drops: {loot}.");
                    }

                    namespace Emberfall.Combat
                    {
                        static class Attack
                        {
                            public static int Damage(int might, int armour) => Math.Max(might - armour, 1);
                        }
                    }

                    namespace Emberfall.Items
                    {
                        static class Loot
                        {
                            public static string For(string enemy) => enemy switch
                            {
                                "wolf" => "wolf pelt",
                                "bandit" => "3 gold",
                                _ => "nothing",
                            };
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.18.4.d1",
                Prompt = "This won't compile. Among the errors is **CS0116**, `A namespace cannot directly contain members such as fields, methods or statements`. Put the method in a static class called Forge, inside the Emberfall namespace, so the program prints `Repair: 20 gold`.",
                BrokenCode = """
                    Console.WriteLine($"Repair: {Emberfall.Forge.RepairCost(40)} gold");

                    namespace Emberfall
                    {
                        public static int RepairCost(int damage) => damage / 2;
                    }
                    """,
                ExpectedOutput = "Repair: 20 gold",
                Hint = "A namespace holds types, and methods live in a class. Wrap the method in static class Forge { ... } inside the namespace's braces.",
                Solution = """
                    Console.WriteLine($"Repair: {Emberfall.Forge.RepairCost(40)} gold");

                    namespace Emberfall
                    {
                        static class Forge
                        {
                            public static int RepairCost(int damage) => damage / 2;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.18.4.d2",
                Prompt = "The compiler reports **CS0246**, `The type or namespace name 'StringBuilder' could not be found (are you missing a using directive or an assembly reference?)`. Fix it with StringBuilder's full name, so the program prints `You light the torch.`",
                BrokenCode = """
                    StringBuilder log = new StringBuilder();
                    log.Append("You light the torch.");
                    Console.WriteLine(log.ToString());
                    """,
                ExpectedOutput = "You light the torch.",
                Hint = "StringBuilder lives in the namespace System.Text. Both places that name the type need its full name.",
                Solution = """
                    System.Text.StringBuilder log = new System.Text.StringBuilder();
                    log.Append("You light the torch.");
                    Console.WriteLine(log.ToString());
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a namespace?",
                null,
                ["A named group for types, so names don't clash", "A variable that holds a name", "A list of a program's errors", "A method that names things"],
                0,
                "A namespace groups types under a name, such as System.Text. Two types can share a short name if they're in different namespaces."),
            new QuizQuestion(
                "What is StringBuilder's full name?",
                null,
                ["System.Text.StringBuilder", "System.StringBuilder", "Text.StringBuilder.System", "StringBuilder.System.Text"],
                0,
                "StringBuilder is in the namespace System.Text. A full name is the namespace, a dot, then the type."),
            new QuizQuestion(
                "Rules is a class in the namespace Emberfall.Dice. Why does this line at the top of the file get CS0103?",
                "Console.WriteLine(Rules.Roll());",
                ["The top of the file isn't in Emberfall.Dice, so it must write Emberfall.Dice.Rules", "Rules must be written in lower case", "Console isn't in a namespace", "A namespace can't hold a static class"],
                0,
                "Outside a namespace, its types need their full names. Only code inside Emberfall.Dice can write just Rules."),
            new QuizQuestion(
                "What can a namespace hold directly?",
                null,
                ["Types, such as classes and enums", "Statements", "Methods", "Variables"],
                0,
                "Namespaces hold types. Methods and variables belong inside a class, and a method straight in a namespace is CS0116."),
            new QuizQuestion(
                "When can you use the file-scoped form, namespace Emberfall;?",
                null,
                ["In a file with no top-level statements, for everything in the file", "Only above top-level statements", "Several times in the same file", "Only inside a class"],
                0,
                "A file-scoped namespace covers the whole file, so a file can have only one, and it can't share a file with top-level statements."),
        ],
        RecapCards =
        [
            new RecapCard("1.18.4.c1", "What is a namespace?", "A named group for types, such as System or Emberfall.Combat, so that names in different places never clash."),
            new RecapCard("1.18.4.c2", "How do you use a type from another namespace without a using directive?", "Write its full name: the namespace, a dot, then the type, such as System.Text.StringBuilder."),
            new RecapCard("1.18.4.c3", "Which namespace holds Console, Math and DateTime?", "System. StringBuilder is in System.Text, and CultureInfo in System.Globalization."),
            new RecapCard("1.18.4.c4", "What does CS0234 mean?", "The namespace exists, but there's nothing in it with the name after the dot. Check the spelling."),
        ],
    };

    private static LessonContent UsingDirectives() => new()
    {
        LessonId = "1.18.5",
        Concept = """
            Writing `System.Text.StringBuilder` every time is a mouthful, and in a real game you'd write `Emberfall.Combat.Rules` hundreds of times. A **using directive** fixes that. It's a line at the top of a file, such as `using System.Text;`, that lets you use a namespace's types by their short names.

            Think of the contacts on your phone. Once a friend's number is saved under their name, you tap the name instead of typing every digit. A using directive saves a namespace, so you can call its types by name.

            **The smallest example:**

            ```
            using System.Text;

            StringBuilder log = new StringBuilder();
            log.Append("You enter the cave. ");
            log.Append("A bat flutters past.");
            Console.WriteLine(log.ToString());
            ```

            ```text
            You enter the cave. A bat flutters past.
            ```

            **Piece by piece:**

            - `using` tells the compiler: when you meet a short name, look in this namespace too.
            - `System.Text` is the namespace's full name.
            - The `;` ends the directive, as it ends a statement.
            - From then on, in this file, `StringBuilder` means System.Text.StringBuilder.

            **Your own namespaces work the same way:**

            ```
            using Emberfall.Combat;

            Console.WriteLine(Rules.CriticalDamage(7));

            namespace Emberfall.Combat
            {
                static class Rules
                {
                    public static int CriticalDamage(int baseDamage) => baseDamage * 2;
                }
            }
            ```

            **One class's methods.** `using static System.Math;` brings in one class's static methods, so you can write `Max(3, 9)` instead of `Math.Max(3, 9)`. Use it sparingly: without the class's name, readers can't tell where Max comes from.

            **The rules:**

            1. Using directives go at the very top of the file, before any statement, class or namespace. Only comments may come before them.
            2. Each one names one namespace. To bring in a class's static methods instead, write `using static` and the class.
            3. It brings in that namespace's types only, not the namespaces inside it. `using System;` doesn't bring in StringBuilder, which is in System.Text.
            4. It works only in its own file.
            5. Keep only the ones the file uses. Visual Studio greys out the rest, as a hint to delete them.

            **Common mistakes:**

            - Leaving it out: **CS0246**, `The type or namespace name 'StringBuilder' could not be found (are you missing a using directive or an assembly reference?)`, or **CS0103** when the name is used as a value, as in `Encoding.UTF8`. Sharpen's card for the error offers a fix, `Add using System.Text;`, that writes the line for you.
            - Naming a class: `using System.Console;` is **CS0138**, which begins `A 'using namespace' directive can only be applied to namespaces`. Console is a class, so write `using static System.Console;`.
            - Two namespaces with the same type name. With `using Emberfall.Inn;` and `using Emberfall.Forge;`, a bare `Sign` is **CS0104**: `'Sign' is an ambiguous reference`, followed by both full names. Write the full names, or give one a short name of its own with an alias: `using ForgeSign = Emberfall.Forge.Sign;`.
            - A using directive below a statement. It has to come first, so the compiler reports an error.
            """,
        UnderTheHood = """
            A using directive changes nothing in the running program. It's a note for the compiler: when you meet a name you don't know, try these namespaces too. Whichever way you write it, the IL holds the full name, System.Text.StringBuilder, so short names cost nothing.

            The compiler looks for a short name from the inside out: first in the namespace you're writing in, then in the namespaces around it, and only then in the ones your using directives name. So code inside Emberfall.Inn that says Sign means its own Sign, even with `using Emberfall.Forge;` at the top. When the using directives offer two different types for one name, the compiler doesn't guess, which is why CS0104 exists.

            The order of using directives makes no difference to the compiler. By habit, people sort them A to Z with the System ones first, so a file's needs can be seen at a glance.

            Sharpen's Class library template shows the whole picture: Calculator.cs starts with `namespace Library;`, and Program.cs starts with `using Library;`, so it can write Calculator rather than Library.Calculator.
            """,
        Examples =
        [
            new WorkedExample(
                "Short names from System.Text",
                """
                using System.Text;

                StringBuilder log = new StringBuilder();
                log.Append("You enter the cave. ");
                log.Append("A bat flutters past.");
                Console.WriteLine(log.ToString());
                """,
                """
                This prints `You enter the cave. A bat flutters past.`

                Line 1 is the using directive. After it, StringBuilder needs no `System.Text.` in front, in the declaration or after new. Compare it with lesson 1.9.12, where every StringBuilder had its full name.

                **Try this:** delete line 1 and run it. The compiler reports **CS0246**, and the message asks whether you're missing a using directive. Tap the fix on Sharpen's error card, and the line comes back.
                """),
            new WorkedExample(
                "Your own namespace, by its short name",
                """
                using Emberfall.Combat;

                Console.WriteLine(Rules.CriticalDamage(7));
                Console.WriteLine(Rules.Graze(7));

                namespace Emberfall.Combat
                {
                    static class Rules
                    {
                        public static int CriticalDamage(int baseDamage) => baseDamage * 2;

                        public static int Graze(int baseDamage) => baseDamage / 2;
                    }
                }
                """,
                """
                This prints `14` and then `3`.

                The using directive names the namespace declared lower down, so the statements can write Rules rather than Emberfall.Combat.Rules. In a big game, every file that fights would start with this line.

                **Try this:** change the using directive to `using Emberfall;`. Both calls break with **CS0103**: a using brings in the types of the namespace it names, and Rules is in Emberfall.Combat, not Emberfall.
                """),
            new WorkedExample(
                "One class's methods, with using static",
                """
                using static System.Math;

                int[] rolls = [4, 9, 6];
                int best = 0;

                foreach (int roll in rolls)
                {
                    best = Max(best, roll);
                }

                Console.WriteLine($"Best roll: {best}");
                Console.WriteLine($"Distance to the tower: {Sqrt(3 * 3 + 4 * 4)}");
                """,
                """
                This prints `Best roll: 9` and then `Distance to the tower: 5`.

                `using static System.Math;` brings in Math's static methods, so Max and Sqrt need no `Math.` in front. It saves typing in code full of maths, at the cost of hiding where Max comes from.

                **Try this:** write `using System.Math;` instead, without static. That's **CS0138**: Math is a class, not a namespace.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System;

                StringBuilder log = new StringBuilder();
                log.Append("Hello");
                Console.WriteLine(log.ToString());
                """,
                "What happens when you run this?",
                ["Error CS0246: using System; doesn't bring in System.Text", "It prints Hello", "Error CS0138: System isn't a namespace", "It prints StringBuilder"],
                0,
                "A using directive brings in one namespace's types, not the namespaces inside it. StringBuilder is in System.Text, which needs its own using."),
            new PredictQuestion(
                """
                using static System.Math;

                Console.WriteLine(Max(3, 7) + Min(3, 7));
                """,
                "What does this print?",
                ["10", "7", "3", "Error CS0103: Max doesn't exist"],
                0,
                "using static brings in Math's static methods, so Max(3, 7) is 7 and Min(3, 7) is 3. Added together, that's 10."),
            new PredictQuestion(
                """
                using System.Text;

                var a = new StringBuilder();
                var b = new System.Text.StringBuilder();
                a.Append("same");
                b.Append("same");
                Console.WriteLine(a.ToString() == b.ToString());
                """,
                "What does this print?",
                ["True", "False", "Error: StringBuilder is written two ways", "same"],
                0,
                "Both are the same type, System.Text.StringBuilder; the using directive only lets you write it shorter. Both hold same, so the comparison is true."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.18.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The missing line",
                Prompt = "The compiler reports **CS0246**: `The type or namespace name 'StringBuilder' could not be found (are you missing a using directive or an assembly reference?)`. Add the using directive it needs, so the program prints `The torch gutters.`",
                StarterCode = """
                    StringBuilder log = new StringBuilder();
                    log.Append("The torch ");
                    log.Append("gutters.");
                    Console.WriteLine(log.ToString());
                    """,
                ExpectedOutput = "The torch gutters.",
                MustContain = ["using System.Text;"],
                Hint = "StringBuilder lives in System.Text. The using directive goes on the very first line.",
                Solution = """
                    using System.Text;

                    StringBuilder log = new StringBuilder();
                    log.Append("The torch ");
                    log.Append("gutters.");
                    Console.WriteLine(log.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.18.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Shorter names",
                Prompt = """
                    This program writes StringBuilder's full name twice. Add a using directive and shorten both, so neither says `System.Text.StringBuilder`. It should still print:

                    ```text
                    Gold: 30, Gems: 2
                    ```
                    """,
                StarterCode = """
                    System.Text.StringBuilder purse = new System.Text.StringBuilder();
                    purse.Append("Gold: 30, ");
                    purse.Append("Gems: 2");
                    Console.WriteLine(purse.ToString());
                    """,
                ExpectedOutput = "Gold: 30, Gems: 2",
                MustContain = ["using System.Text;"],
                MustNotContain = ["System.Text.StringBuilder"],
                Hint = "One line at the top, using System.Text;, and then StringBuilder alone works in both places.",
                Solution = """
                    using System.Text;

                    StringBuilder purse = new StringBuilder();
                    purse.Append("Gold: 30, ");
                    purse.Append("Gems: 2");
                    Console.WriteLine(purse.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.18.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Gold the German way",
                Prompt = """
                    Write a program that starts with `using System.Globalization;`, gets the German culture with `CultureInfo.GetCultureInfo("de-DE")`, and prints a price of 1234.5 gold with the format `N1` in that culture:

                    ```text
                    Price: 1.234,5 gold
                    ```
                    """,
                ExpectedOutput = "Price: 1.234,5 gold",
                MustContain = ["using System.Globalization;", "CultureInfo.GetCultureInfo(\"de-DE\")"],
                MustNotContain = ["System.Globalization.CultureInfo"],
                Hint = "With the using directive, CultureInfo needs no namespace in front. price.ToString(\"N1\", german) formats the number the German way, as in lesson 1.11.10.",
                Solution = """
                    using System.Globalization;

                    var german = CultureInfo.GetCultureInfo("de-DE");
                    double price = 1234.5;
                    Console.WriteLine($"Price: {price.ToString("N1", german)} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.18.5.e4",
                Tier = ExerciseTier.Core,
                Title = "The inn's namespace",
                Prompt = """
                    Write a namespace `Emberfall.Inn` with a static class `Rooms` and a method `public static int Cost(int nights)`: a night costs 1 gold. Put `using Emberfall.Inn;` at the top of the file, so the statements can write `Rooms.Cost` by its short name. Print:

                    ```text
                    3 nights: 3 gold
                    ```
                    """,
                ExpectedOutput = "3 nights: 3 gold",
                MustContain = ["using Emberfall.Inn;", "namespace Emberfall.Inn", "Rooms.Cost("],
                MustNotContain = ["Emberfall.Inn.Rooms"],
                Hint = "The using directive comes first, then the statements, then the namespace with the class inside it.",
                Solution = """
                    using Emberfall.Inn;

                    int nights = 3;
                    Console.WriteLine($"{nights} nights: {Rooms.Cost(nights)} gold");

                    namespace Emberfall.Inn
                    {
                        static class Rooms
                        {
                            const int GoldPerNight = 1;

                            public static int Cost(int nights) => nights * GoldPerNight;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a receipt",
                Prompt = """
                    Without looking back, write a program with two using directives, for System.Globalization and System.Text. Build this receipt in a StringBuilder and print it, showing each price with `F2` in the invariant culture, `CultureInfo.InvariantCulture`:

                    ```text
                    RECEIPT
                    Potion: 2.50
                    Rope: 0.75
                    Total: 3.25
                    ```
                    """,
                ExpectedOutput = "RECEIPT\nPotion: 2.50\nRope: 0.75\nTotal: 3.25",
                MustContain = ["using System.Globalization;", "using System.Text;"],
                MustNotContain = ["System.Text.StringBuilder", "System.Globalization.CultureInfo", "3.25"],
                Hint = "Two using directives at the top, sorted A to Z. Keep the prices in double variables, and work the total out from them.",
                Solution = """
                    using System.Globalization;
                    using System.Text;

                    double potion = 2.5;
                    double rope = 0.75;
                    var invariant = CultureInfo.InvariantCulture;

                    var receipt = new StringBuilder();
                    receipt.AppendLine("RECEIPT");
                    receipt.AppendLine($"Potion: {potion.ToString("F2", invariant)}");
                    receipt.AppendLine($"Rope: {rope.ToString("F2", invariant)}");
                    receipt.Append($"Total: {(potion + rope).ToString("F2", invariant)}");
                    Console.WriteLine(receipt.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.18.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Which Sign?",
                Prompt = """
                    The compiler reports **CS0104** twice: `'Sign' is an ambiguous reference`, followed by both full names. Both using directives bring in a class called Sign, so C# can't tell which one each line means. Fix it so the program prints:

                    ```text
                    The Sleeping Fox: rooms 1 gold a night
                    Bram's Forge: blades sharpened while you wait
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Forge;
                    using Emberfall.Inn;

                    Console.WriteLine(Sign.Text());
                    Console.WriteLine(Sign.Text());

                    namespace Emberfall.Inn
                    {
                        static class Sign
                        {
                            public static string Text() => "The Sleeping Fox: rooms 1 gold a night";
                        }
                    }

                    namespace Emberfall.Forge
                    {
                        static class Sign
                        {
                            public static string Text() => "Bram's Forge: blades sharpened while you wait";
                        }
                    }
                    """,
                ExpectedOutput = "The Sleeping Fox: rooms 1 gold a night\nBram's Forge: blades sharpened while you wait",
                Hint = "When a short name could mean two types, write the full names: Emberfall.Inn.Sign and Emberfall.Forge.Sign. Then the using directives aren't needed at all.",
                Solution = """
                    Console.WriteLine(Emberfall.Inn.Sign.Text());
                    Console.WriteLine(Emberfall.Forge.Sign.Text());

                    namespace Emberfall.Inn
                    {
                        static class Sign
                        {
                            public static string Text() => "The Sleeping Fox: rooms 1 gold a night";
                        }
                    }

                    namespace Emberfall.Forge
                    {
                        static class Sign
                        {
                            public static string Text() => "Bram's Forge: blades sharpened while you wait";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Maths by short names",
                Prompt = """
                    Write a program that starts with `using static System.Math;` and uses Max and Sqrt by their short names. Print the best of the rolls 4, 9 and 6, then the distance to a tower 3 squares east and 4 north: the square root of 3 × 3 + 4 × 4.

                    ```text
                    Best roll: 9
                    Distance: 5
                    ```
                    """,
                ExpectedOutput = "Best roll: 9\nDistance: 5",
                MustContain = ["using static System.Math;", "Max(", "Sqrt("],
                MustNotContain = ["Math.Max", "Math.Sqrt"],
                Hint = "After using static System.Math;, Max(Max(4, 9), 6) and Sqrt(3 * 3 + 4 * 4) work without Math. in front.",
                Solution = """
                    using static System.Math;

                    int best = Max(Max(4, 9), 6);
                    Console.WriteLine($"Best roll: {best}");
                    Console.WriteLine($"Distance: {Sqrt(3 * 3 + 4 * 4)}");
                    """,
            },
            new Exercise
            {
                Id = "1.18.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The shop counter",
                Prompt = """
                    Write the shop counter's bill. In a namespace `Emberfall.Shop`, a static class `Prices` has `public static int Of(string item)`: a Torch costs 2, a Rope 3, a Potion 25, and anything else 0. At the top of the file, using directives for System.Text and Emberfall.Shop let you write StringBuilder and Prices by their short names. Build the bill for the basket `["Torch", "Rope", "Potion"]` in a StringBuilder, with a total line, and print it:

                    ```text
                    Torch: 2 gold
                    Rope: 3 gold
                    Potion: 25 gold
                    Total: 30 gold
                    ```
                    """,
                ExpectedOutput = "Torch: 2 gold\nRope: 3 gold\nPotion: 25 gold\nTotal: 30 gold",
                MustContain = ["using System.Text;", "using Emberfall.Shop;", "namespace Emberfall.Shop"],
                MustNotContain = ["System.Text.StringBuilder", "Emberfall.Shop.Prices", "30 gold"],
                Hint = "Loop over the basket: for each item, ask Prices.Of for its price, add it to a running total, and AppendLine the item's line. Append the total line last.",
                Solution = """
                    using System.Text;
                    using Emberfall.Shop;

                    string[] basket = ["Torch", "Rope", "Potion"];
                    var bill = new StringBuilder();
                    int total = 0;

                    foreach (string item in basket)
                    {
                        int price = Prices.Of(item);
                        total += price;
                        bill.AppendLine($"{item}: {price} gold");
                    }

                    bill.Append($"Total: {total} gold");
                    Console.WriteLine(bill.ToString());

                    namespace Emberfall.Shop
                    {
                        static class Prices
                        {
                            public static int Of(string item) => item switch
                            {
                                "Torch" => 2,
                                "Rope" => 3,
                                "Potion" => 25,
                                _ => 0,
                            };
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.18.5.d1",
                Prompt = "The compiler reports **CS0138** on line 1, which begins `A 'using namespace' directive can only be applied to namespaces`, and **CS0103** on line 3. Console is a class, not a namespace. Change line 1 so the short WriteLine works, and the program prints `Welcome to the Sleeping Fox.`",
                BrokenCode = """
                    using System.Console;

                    WriteLine("Welcome to the Sleeping Fox.");
                    """,
                ExpectedOutput = "Welcome to the Sleeping Fox.",
                Hint = "To bring in one class's static methods, the directive needs one more word: using static.",
                Solution = """
                    using static System.Console;

                    WriteLine("Welcome to the Sleeping Fox.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.18.5.d2",
                Prompt = "The compiler reports **CS0246**: `The type or namespace name 'StringBuilder' could not be found (are you missing a using directive or an assembly reference?)`. There is a using directive, but it names the wrong namespace. Fix it so the program prints `The fire crackles.`",
                BrokenCode = """
                    using System;

                    StringBuilder log = new StringBuilder();
                    log.Append("The fire crackles.");
                    Console.WriteLine(log.ToString());
                    """,
                ExpectedOutput = "The fire crackles.",
                Hint = "A using directive brings in one namespace, not the ones inside it. Which namespace is StringBuilder in?",
                Solution = """
                    using System.Text;

                    StringBuilder log = new StringBuilder();
                    log.Append("The fire crackles.");
                    Console.WriteLine(log.ToString());
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does using System.Text; do?",
                null,
                ["Lets this file use System.Text's types by their short names", "Copies System.Text's code into your program", "Makes the program run faster", "Brings in every namespace whose name starts with System"],
                0,
                "A using directive is a note for the compiler about where to look for short names. Nothing is copied, and it only covers the namespace it names."),
            new QuizQuestion(
                "Where do using directives go?",
                null,
                ["At the very top of the file, before any statement or class", "Anywhere, as long as it's before the first use", "At the bottom, after the classes", "Inside the method that needs them"],
                0,
                "Using directives come first in a file, with only comments allowed above them."),
            new QuizQuestion(
                "A file starts with using System;. Why is StringBuilder still not found?",
                null,
                ["A using brings in one namespace, not the ones inside it, and StringBuilder is in System.Text", "StringBuilder needs a capital B", "using System; is never allowed", "StringBuilder can only be used with var"],
                0,
                "System and System.Text are different namespaces. StringBuilder needs using System.Text;."),
            new QuizQuestion(
                "What does using static System.Math; let you write?",
                null,
                ["Max(3, 9) instead of Math.Max(3, 9)", "Math instead of System.Math", "static in front of every variable", "Max without brackets"],
                0,
                "using static brings in one class's static methods, so they work without the class's name in front."),
            new QuizQuestion(
                "Does a using directive make the running program slower or bigger?",
                null,
                ["No: the compiler puts full names in the IL either way", "Yes: it copies the namespace in", "Only when the namespace is large", "Yes, unless it's at the top"],
                0,
                "The using directive only helps the compiler find short names. The IL holds full names whichever way you write them."),
        ],
        RecapCards =
        [
            new RecapCard("1.18.5.c1", "What is a using directive?", "A line at the top of a file, like using System.Text;, that lets the file use a namespace's types by their short names."),
            new RecapCard("1.18.5.c2", "Does using System; bring in StringBuilder?", "No. A using brings in one namespace, not the ones inside it, and StringBuilder is in System.Text."),
            new RecapCard("1.18.5.c3", "What does using static do?", "It brings in one class's static methods, so using static System.Math; lets you write Max(3, 9)."),
            new RecapCard("1.18.5.c4", "What does CS0104 mean, and how do you fix it?", "A short name matches types in two namespaces you've brought in. Write the full name, or use an alias."),
        ],
    };

    private static LessonContent GlobalAndImplicitUsings() => new()
    {
        LessonId = "1.18.6",
        Concept = """
            In a big game, every file that fights needs `using Emberfall.Combat;`, and nearly every file needs System. Writing the same lines at the top of dozens of files is repetition, and C# has two answers to it.

            **Global using.** A **global using** is a using directive with `global` in front, such as `global using System.Text;`. It works in every file of the project, not just its own.

            **Implicit usings.** **Implicit usings** are global usings the project adds for you, for the namespaces nearly every program needs. They're why you've never had to write `using System;` to use Console.

            Think of a house rule pinned up by the front door: boots off. It counts in every room, so nobody needs a sign in each one. A global using is that sign by the door; implicit usings are the rules everyone in the house already knows.

            **The smallest example:**

            ```
            global using System.Text;

            var log = new StringBuilder();
            log.Append("The fire crackles.");
            Console.WriteLine(log.ToString());
            ```

            ```text
            The fire crackles.
            ```

            In a program of one file, it works exactly like a using directive. In a project of several files, which Sharpen's projects can have, every file can now write StringBuilder.

            **The implicit usings.** A new .NET console app gets seven, and Sharpen gives every program the same seven:

            - System: Console, Math, DateTime, Convert and many more.
            - System.Collections.Generic: lists and dictionaries, from Part 3.
            - System.IO: files and folders.
            - System.Linq: tools for searching and sorting collections, from Part 3.
            - System.Net.Http: for programs that fetch things from the web.
            - System.Threading and System.Threading.Tasks: for work that runs at the same time as other work, from Part 9.

            So Console and Math need no using directive, but StringBuilder, in System.Text, and CultureInfo, in System.Globalization, do.

            **The rules:**

            1. Global usings go at the very top of a file, before any ordinary using directive.
            2. They can't go inside a namespace.
            3. A namespace needs naming only once in the whole project. Projects often keep all their global usings together in one file, called something like GlobalUsings.cs.
            4. Make a using global when most files need it. If only a few do, an ordinary using in each of them shows readers what that file relies on.
            5. `global using static` works too: `global using static System.Math;` brings Max and the rest into every file.

            **Common mistakes:**

            - An ordinary using above a global one: **CS8915**, `A global using directive must precede all non-global using directives.`
            - A global using inside a namespace: **CS8914**, `A global using directive cannot be used in a namespace declaration.`
            - Writing `using System;` or one of the other six yourself. It's allowed and does no harm, but it does nothing either, because it's already there. You'll see them at the top of older code, from before implicit usings arrived in .NET 6.
            """,
        UnderTheHood = """
            In a .NET project on a PC, the project file, ending in .csproj, has the line `<ImplicitUsings>enable</ImplicitUsings>`. When the project is built, the .NET tools write a file into the project's obj folder, named after the project and ending in GlobalUsings.g.cs. It holds lines like these:

            ```
            global using global::System;
            global using global::System.Collections.Generic;
            ```

            The .g in the name means generated: written by a tool, not a person. `global::` in front of System means "start from the very top of all the namespaces", so a namespace of yours that happened to be called System couldn't confuse it.

            Sharpen does the same. A file of its own, Sharpen.Support.g.cs, is compiled with every program, and it starts with those seven lines.

            A global using belongs to the whole project, wherever it's written, so the compiler treats all of them as one list. Naming the same namespace again, in another file's using directive, quietly does nothing.
            """,
        Examples =
        [
            new WorkedExample(
                "A global using",
                """
                global using System.Text;

                var log = new StringBuilder();
                log.Append("The fire crackles.");
                Console.WriteLine(log.ToString());
                """,
                """
                This prints `The fire crackles.`

                Line 1 is a global using. In this one-file program it does the same as `using System.Text;`. If the project had more files, they could all use StringBuilder by its short name, without a using of their own.

                **Try this:** take `global` away. The program still works, because one file is the whole program. The difference only shows when there's more than one file.
                """),
            new WorkedExample(
                "Already there",
                """
                DateTime dawn = new DateTime(2026, 3, 1, 6, 0, 0);
                TimeSpan road = TimeSpan.FromHours(7.5);

                Console.WriteLine($"Leave at {dawn:HH:mm}, arrive at {dawn + road:HH:mm}.");
                Console.WriteLine($"Best roll: {Math.Max(4, 9)}");
                """,
                """
                This prints `Leave at 06:00, arrive at 13:30.` and then `Best roll: 9`.

                There isn't a single using directive in it, yet DateTime, TimeSpan, Console and Math all work by their short names. They're all in System, which is one of the implicit usings.

                **Try this:** add `var log = new StringBuilder();` at the end. That's **CS0246**: System.Text isn't one of the seven.
                """),
            new WorkedExample(
                "Your own namespace, everywhere",
                """
                global using static System.Math;
                global using Emberfall.Combat;

                Console.WriteLine(Shield.Blocked(14, 8));
                Console.WriteLine(Shield.Blocked(5, 8));

                namespace Emberfall.Combat
                {
                    static class Shield
                    {
                        public static int Blocked(int damage, int armour) => Min(damage, armour);
                    }
                }
                """,
                """
                This prints `8` and then `5`.

                The first line brings Math's static methods into every file, so Shield can write Min without `Math.` in front, even inside its namespace. The second brings Emberfall.Combat into every file, so the statements can write Shield. In a real project, both lines would live in GlobalUsings.cs, and every file of the game could use them.

                **Try this:** swap the two lines round. The order of global usings among themselves makes no difference.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var log = new StringBuilder();
                DateTime start = new DateTime(2026, 1, 1);
                Console.WriteLine(Math.Max(1, 2));
                """,
                "With no using directives, which line won't compile in Sharpen?",
                ["Line 1: StringBuilder is in System.Text", "Line 2: DateTime needs using System;", "Line 3: Math needs using System;", "None: the implicit usings cover them all"],
                0,
                "DateTime and Math are in System, an implicit using. StringBuilder is in System.Text, which isn't one of the seven, so line 1 is CS0246."),
            new PredictQuestion(
                """
                using System.Globalization;
                global using System.Text;

                var log = new StringBuilder();
                Console.WriteLine(log.Length);
                """,
                "What happens when you run this?",
                ["Error CS8915: the global using must come before the ordinary one", "It prints 0", "Error CS0246: StringBuilder isn't found", "A warning, then 0"],
                0,
                "Global usings come first in a file, before every ordinary using directive. Swap the two lines and it prints 0."),
            new PredictQuestion(
                """
                global using static System.Math;

                Console.WriteLine(Abs(-7) + Max(2, 3));
                """,
                "What does this print?",
                ["10", "-4", "4", "Error CS0103: Abs doesn't exist"],
                0,
                "global using static brings in Math's static methods. Abs(-7) is 7 and Max(2, 3) is 3, so it prints 10."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.18.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it global",
                Prompt = "Turn this program's using directive into a global using, so every file of a bigger project could use StringBuilder too. It should still print `Fa la la, sang the bard.`",
                StarterCode = """
                    using System.Text;

                    var song = new StringBuilder();
                    song.Append("Fa la la, ");
                    song.Append("sang the bard.");
                    Console.WriteLine(song.ToString());
                    """,
                ExpectedOutput = "Fa la la, sang the bard.",
                MustContain = ["global using System.Text;"],
                Hint = "One word goes in front of using.",
                Solution = """
                    global using System.Text;

                    var song = new StringBuilder();
                    song.Append("Fa la la, ");
                    song.Append("sang the bard.");
                    Console.WriteLine(song.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.18.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A global culture",
                Prompt = """
                    Write a program whose first line is `global using System.Globalization;`. Get the German culture with `CultureInfo.GetCultureInfo("de-DE")` and print a weight of 2.5 the German way, with `ToString` and the culture:

                    ```text
                    Weight: 2,5 kg
                    ```
                    """,
                ExpectedOutput = "Weight: 2,5 kg",
                MustContain = ["global using System.Globalization;"],
                MustNotContain = ["System.Globalization.CultureInfo", "2,5"],
                Hint = "weight.ToString(german) shows the number with Germany's decimal comma.",
                Solution = """
                    global using System.Globalization;

                    var german = CultureInfo.GetCultureInfo("de-DE");
                    double weight = 2.5;
                    Console.WriteLine($"Weight: {weight.ToString(german)} kg");
                    """,
            },
            new Exercise
            {
                Id = "1.18.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Your namespace for every file",
                Prompt = """
                    Write a namespace `Emberfall.Combat` with a static class `Shield` and a method `public static int Blocked(int damage, int armour)`: the smaller of the two. Put `global using Emberfall.Combat;` at the top, so the statements can write Shield by its short name. A blow of 14 hits armour of 8:

                    ```text
                    Your shield turns 8 of the blow.
                    You take 6 damage.
                    ```
                    """,
                ExpectedOutput = "Your shield turns 8 of the blow.\nYou take 6 damage.",
                MustContain = ["global using Emberfall.Combat;", "namespace Emberfall.Combat", "Shield.Blocked("],
                MustNotContain = ["Emberfall.Combat.Shield"],
                Hint = "Blocked is Math.Min(damage, armour). The damage taken is the blow take away what the shield blocked.",
                Solution = """
                    global using Emberfall.Combat;

                    int blow = 14;
                    int blocked = Shield.Blocked(blow, 8);
                    Console.WriteLine($"Your shield turns {blocked} of the blow.");
                    Console.WriteLine($"You take {blow - blocked} damage.");

                    namespace Emberfall.Combat
                    {
                        static class Shield
                        {
                            public static int Blocked(int damage, int armour) => Math.Min(damage, armour);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Global goes first",
                Prompt = "The compiler reports **CS8915**, `A global using directive must precede all non-global using directives.` Fix the order so the program prints `Price: 2.50`.",
                StarterCode = """
                    using System.Globalization;
                    global using System.Text;

                    double price = 2.5;
                    var line = new StringBuilder();
                    line.Append("Price: ");
                    line.Append(price.ToString("F2", CultureInfo.InvariantCulture));
                    Console.WriteLine(line.ToString());
                    """,
                ExpectedOutput = "Price: 2.50",
                Hint = "Every global using comes before every ordinary using directive.",
                Solution = """
                    global using System.Text;
                    using System.Globalization;

                    double price = 2.5;
                    var line = new StringBuilder();
                    line.Append("Price: ");
                    line.Append(price.ToString("F2", CultureInfo.InvariantCulture));
                    Console.WriteLine(line.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.18.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the tally",
                Prompt = """
                    Without looking back, write a program whose first line makes System.Text a global using. Then, from `string[] foes = ["Wolves", "Bandits"];` and `int[] counts = [3, 2];`, build this line in a StringBuilder, with a comma and a space between the foes, and print it:

                    ```text
                    Wolves: 3, Bandits: 2
                    ```
                    """,
                ExpectedOutput = "Wolves: 3, Bandits: 2",
                MustContain = ["global using System.Text;", "StringBuilder()"],
                MustNotContain = ["System.Text.StringBuilder", "\"Wolves: 3"],
                Hint = "Loop with a for, so the same index finds each foe's count. Before every foe but the first, append \", \".",
                Solution = """
                    global using System.Text;

                    string[] foes = ["Wolves", "Bandits"];
                    int[] counts = [3, 2];
                    var tally = new StringBuilder();

                    for (int i = 0; i < foes.Length; i++)
                    {
                        if (i > 0)
                        {
                            tally.Append(", ");
                        }

                        tally.Append($"{foes[i]}: {counts[i]}");
                    }

                    Console.WriteLine(tally.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.18.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Already there",
                Prompt = """
                    This file starts the way older C# files often do. Three of its using directives repeat implicit usings, so they do nothing. Delete those three and keep the one the file really needs. It should still print:

                    ```text
                    Emberfall -> Ashford
                    Miles: 12
                    ```
                    """,
                StarterCode = """
                    using System;
                    using System.Collections.Generic;
                    using System.Linq;
                    using System.Text;

                    var road = new StringBuilder();
                    road.Append("Emberfall");
                    road.Append(" -> ");
                    road.Append("Ashford");
                    Console.WriteLine(road.ToString());
                    Console.WriteLine($"Miles: {Math.Max(12, 9)}");
                    """,
                ExpectedOutput = "Emberfall -> Ashford\nMiles: 12",
                MustContain = ["using System.Text;"],
                MustNotContain = ["using System;", "using System.Collections.Generic;", "using System.Linq;"],
                Hint = "System, System.Collections.Generic and System.Linq are three of the seven implicit usings. System.Text isn't.",
                Solution = """
                    using System.Text;

                    var road = new StringBuilder();
                    road.Append("Emberfall");
                    road.Append(" -> ");
                    road.Append("Ashford");
                    Console.WriteLine(road.ToString());
                    Console.WriteLine($"Miles: {Math.Max(12, 9)}");
                    """,
            },
            new Exercise
            {
                Id = "1.18.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Maths for every file",
                Prompt = """
                    Write a program whose first line is `global using static System.Math;`, so Clamp and Max work by their short names. A hero with 85 health out of 100 drinks a potion that heals 30, and the health is clamped between 0 and 100. Then print the better of two rolls, 3 and 6:

                    ```text
                    Health: 100
                    Best roll: 6
                    ```
                    """,
                ExpectedOutput = "Health: 100\nBest roll: 6",
                MustContain = ["global using static System.Math;", "Clamp(", "Max("],
                MustNotContain = ["Math.Clamp", "Math.Max"],
                Hint = "health = Clamp(health + 30, 0, maxHealth); then Max(3, 6) for the roll.",
                Solution = """
                    global using static System.Math;

                    int health = 85;
                    int maxHealth = 100;
                    health = Clamp(health + 30, 0, maxHealth);
                    Console.WriteLine($"Health: {health}");
                    Console.WriteLine($"Best roll: {Max(3, 6)}");
                    """,
            },
            new Exercise
            {
                Id = "1.18.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The loot report",
                Prompt = """
                    Write a loot report that gets all its namespaces from global usings. The first three lines are global usings for System.Globalization, System.Text and Emberfall.Items. In the namespace `Emberfall.Items`, a static class `Loot` has `public static string Line(string name, double kilograms)`, which gives back the name, a colon, the weight in the invariant culture, and ` kg`.

                    With `string[] names = ["Wolf pelt", "Iron ore"];` and `double[] weights = [1.5, 4.25];`, build the report in a StringBuilder, with a total line made by the same method, and print it:

                    ```text
                    LOOT
                    Wolf pelt: 1.5 kg
                    Iron ore: 4.25 kg
                    Total: 5.75 kg
                    ```
                    """,
                ExpectedOutput = "LOOT\nWolf pelt: 1.5 kg\nIron ore: 4.25 kg\nTotal: 5.75 kg",
                MustContain = ["global using System.Globalization;", "global using System.Text;", "global using Emberfall.Items;", "Loot.Line(", "CultureInfo.InvariantCulture"],
                MustNotContain = ["Emberfall.Items.Loot", "System.Text.StringBuilder", "5.75"],
                Hint = "Loop over the names, appending Loot.Line for each and adding its weight to a total. Inside Loot, kilograms.ToString(CultureInfo.InvariantCulture) works because the global using reaches into the namespace too.",
                Solution = """
                    global using System.Globalization;
                    global using System.Text;
                    global using Emberfall.Items;

                    string[] names = ["Wolf pelt", "Iron ore"];
                    double[] weights = [1.5, 4.25];

                    var report = new StringBuilder();
                    report.AppendLine("LOOT");
                    double total = 0;

                    for (int i = 0; i < names.Length; i++)
                    {
                        report.AppendLine(Loot.Line(names[i], weights[i]));
                        total += weights[i];
                    }

                    report.Append(Loot.Line("Total", total));
                    Console.WriteLine(report.ToString());

                    namespace Emberfall.Items
                    {
                        static class Loot
                        {
                            public static string Line(string name, double kilograms) =>
                                $"{name}: {kilograms.ToString(CultureInfo.InvariantCulture)} kg";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.18.6.d1",
                Prompt = "The compiler reports **CS8914**, `A global using directive cannot be used in a namespace declaration.` Move the global using to where global usings belong, so the program prints `Stew, bread and cider`.",
                BrokenCode = """
                    Console.WriteLine(Emberfall.Tavern.Menu.Today());

                    namespace Emberfall.Tavern
                    {
                        global using System.Text;

                        static class Menu
                        {
                            public static string Today()
                            {
                                var menu = new StringBuilder();
                                menu.Append("Stew, ");
                                menu.Append("bread and ");
                                menu.Append("cider");
                                return menu.ToString();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Stew, bread and cider",
                Hint = "A global using belongs to the whole project, so it goes at the very top of a file, above everything else.",
                Solution = """
                    global using System.Text;

                    Console.WriteLine(Emberfall.Tavern.Menu.Today());

                    namespace Emberfall.Tavern
                    {
                        static class Menu
                        {
                            public static string Today()
                            {
                                var menu = new StringBuilder();
                                menu.Append("Stew, ");
                                menu.Append("bread and ");
                                menu.Append("cider");
                                return menu.ToString();
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does global using System.Text; do?",
                null,
                ["Brings in System.Text for every file in the project", "Brings in every namespace in .NET", "Makes StringBuilder faster", "Works only in the method below it"],
                0,
                "A global using is a using directive for the whole project. Every file can use System.Text's types by their short names."),
            new QuizQuestion(
                "Why can you use Console without writing using System;?",
                null,
                ["System is an implicit using: the project adds it for you", "Console isn't in any namespace", "C# guesses the namespace", "Sharpen copies Console into your file"],
                0,
                "Like a new .NET console app, Sharpen adds seven global usings to every program, and System is one of them."),
            new QuizQuestion(
                "Which of these needs a using directive in Sharpen?",
                null,
                ["CultureInfo, from System.Globalization", "Console, from System", "Math, from System", "DateTime, from System"],
                0,
                "System is an implicit using, so its types are always there. System.Globalization isn't one of the seven."),
            new QuizQuestion(
                "Where must a global using go?",
                null,
                ["At the top of a file, before any ordinary using directive", "Inside a namespace", "At the bottom of the file", "Inside Main"],
                0,
                "Global usings come first. After an ordinary using it's CS8915, and inside a namespace it's CS8914."),
            new QuizQuestion(
                "When should a using be global rather than ordinary?",
                null,
                ["When most files in the project need it", "Always, because global is faster", "Never: it's an old style", "When only one file needs it"],
                0,
                "Global usings save repeating a line that nearly every file needs. A namespace only a few files use is clearer as an ordinary using in those files."),
        ],
        RecapCards =
        [
            new RecapCard("1.18.6.c1", "What is a global using?", "A using directive with global in front, like global using System.Text;. It counts in every file of the project."),
            new RecapCard("1.18.6.c2", "What are implicit usings?", "Global usings the project adds for you. A .NET console app, and every Sharpen program, gets seven, starting with System."),
            new RecapCard("1.18.6.c3", "Name three of the seven implicit usings.", "Any three of System, System.Collections.Generic, System.IO, System.Linq, System.Net.Http, System.Threading and System.Threading.Tasks."),
            new RecapCard("1.18.6.c4", "Where do global usings go?", "At the very top of a file, before any ordinary using directive, and never inside a namespace."),
        ],
    };

    private static LessonContent XmlDocComments() => new()
    {
        LessonId = "1.18.7",
        Concept = """
            Months from now, you'll type `Combat.Damage(` and wonder: is armour taken off before or after a critical doubles the hit? Can the answer be 0? You could go and read the method's code, or the method could tell you itself. An **XML doc comment** is a comment starting with `///` that describes a method: what it does, what each parameter means and what it gives back. Editors read it and show it wherever the method is used.

            Think of a spell's tooltip in a game: its name, its cost and what it does, shown when you point at it. You read the tooltip to use the spell; you don't need to see how it works.

            **The smallest example:**

            ```
            Console.WriteLine(Combat.CriticalDamage(7));

            static class Combat
            {
                /// <summary>Doubles a hit's damage for a critical strike.</summary>
                public static int CriticalDamage(int baseDamage) => baseDamage * 2;
            }
            ```

            ```text
            14
            ```

            Put the cursor on CriticalDamage, in either line, and tap the ⓘ key. Under the method's name, the card shows `Doubles a hit's damage for a critical strike.` On Windows, point at the name with the mouse.

            **Piece by piece:**

            - `///`, three slashes, starts a doc comment. Like `//`, it changes nothing about what the program does.
            - XML is a way of marking up text with **tags**: names in angle brackets. `<summary>` marks where the description starts, and `</summary>`, the same name with a slash, marks where it ends.
            - The doc comment goes on the line, or lines, just above the method.

            **The full set for a method:**

            ```
            static class Combat
            {
                /// <summary>Works out the damage a hit does after armour.</summary>
                /// <param name="might">The attacker's Might.</param>
                /// <param name="armour">The defender's armour.</param>
                /// <returns>The damage, never less than 1.</returns>
                public static int Damage(int might, int armour) => Math.Max(might - armour, 1);
            }
            ```

            - `<param name="might">` describes one parameter. The name in quotes must match the parameter's name exactly.
            - `<returns>` describes the value the method gives back. A void method gives nothing back, so it has none.

            **The rules:**

            1. Three slashes, on the lines just above the method.
            2. A summary first: one short sentence saying what the method does, not how.
            3. A param tag for each parameter, and a returns tag if the method returns a value.
            4. Write them for the methods other code calls, like the public methods of your classes. They work the same way above a class or a constant.
            5. XML reads `<` as the start of a tag, so inside a doc comment, write "less than" in words.

            **Common mistakes.** None of these stop a program running, so they're easy to miss:

            - Two slashes instead of three: it's an ordinary comment, and the card shows nothing.
            - A missing end tag, like `<summary>` with no `</summary>`: the XML is broken, so editors can't read it.
            - A param tag whose name doesn't match the parameter, such as `armor` for `armour`: it describes a parameter that doesn't exist.
            - A summary that only repeats the name. `Gets the damage.` above Damage tells nobody anything; say what a caller needs to know.
            """,
        UnderTheHood = """
            Doc comments never reach the IL: the running program doesn't know they exist. They're for editors, and for people.

            A project can ask the compiler to collect every doc comment into an XML file that sits beside its assembly. That's how Visual Studio can describe .NET's own methods when you point at Console.WriteLine: .NET's library comes with those files. With that switched on, the compiler also warns about public types and methods that have no doc comment (**CS1591**) and about broken XML, so a team can't forget them. Sharpen doesn't make the file, so it never shows those warnings.

            In Visual Studio, typing `///` on the line above a method writes the skeleton for you: a summary, a param tag for each parameter and a returns tag, ready to fill in.

            There are more tags for longer descriptions, such as `<remarks>` for extra detail and `<example>` for a sample call, but summary, param and returns cover nearly every method you'll write.
            """,
        Words =
        [
            new GlossaryWord("tag", "A name in angle brackets that marks where part of an XML doc comment starts, such as summary. The end tag has a slash before the name."),
        ],
        Examples =
        [
            new WorkedExample(
                "A summary",
                """
                Console.WriteLine(Combat.CriticalDamage(7));

                static class Combat
                {
                    /// <summary>Doubles a hit's damage for a critical strike.</summary>
                    public static int CriticalDamage(int baseDamage) => baseDamage * 2;
                }
                """,
                """
                This prints `14`: the doc comment changes nothing about what runs.

                Put the cursor on CriticalDamage in line 1 and tap the ⓘ key. The card names the method, shows how it's written, and under that, the summary. From the call, you can see what the method does without scrolling down to it.

                **Try this:** take one slash away, leaving `//`. It runs the same, but the card no longer shows the summary: it's an ordinary comment now.
                """),
            new WorkedExample(
                "The full set",
                """
                Console.WriteLine($"Hit: {Combat.Damage(14, 6)} damage");
                Console.WriteLine($"Hit: {Combat.Damage(5, 9)} damage");

                static class Combat
                {
                    /// <summary>Works out the damage a hit does after armour.</summary>
                    /// <param name="might">The attacker's Might.</param>
                    /// <param name="armour">The defender's armour.</param>
                    /// <returns>The damage, never less than 1.</returns>
                    public static int Damage(int might, int armour) => Math.Max(might - armour, 1);
                }
                """,
                """
                This prints `Hit: 8 damage` and then `Hit: 1 damage`.

                The summary says what Damage is for. Each param tag says what one parameter means, and its name matches the parameter exactly. The returns tag answers the question a caller would ask: can it be 0? No, never less than 1, and the second hit shows that promise kept.

                **Try this:** in your head, cover up the method's code and read only the doc comment. Could you use Damage correctly from that alone? That's the test of a good one.
                """),
            new WorkedExample(
                "A class, a constant and a void method",
                """
                Inn.Welcome("Ayla");
                Console.WriteLine($"Three nights: {Inn.RoomCost(3)} gold");

                /// <summary>The Sleeping Fox, the inn at the crossroads.</summary>
                static class Inn
                {
                    /// <summary>The price of one night, the same at every level.</summary>
                    public const int GoldPerNight = 1;

                    /// <summary>Prints the innkeeper's greeting.</summary>
                    /// <param name="guest">The name of the guest arriving.</param>
                    public static void Welcome(string guest)
                    {
                        Console.WriteLine($"Welcome to the Sleeping Fox, {guest}.");
                    }

                    /// <summary>Works out what a stay at the inn costs.</summary>
                    /// <param name="nights">How many nights the guest stays.</param>
                    /// <returns>The cost in gold.</returns>
                    public static int RoomCost(int nights) => nights * GoldPerNight;
                }
                """,
                """
                This prints `Welcome to the Sleeping Fox, Ayla.` and then `Three nights: 3 gold`.

                Doc comments work above a class and a constant too, with just a summary. Welcome is void, so its doc comment has a param tag but no returns tag: there's nothing given back to describe.

                **Try this:** tap the ⓘ key on GoldPerNight in RoomCost's line. The card shows the constant's summary.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Rules.Graze(9));

                static class Rules
                {
                    /// <summary>Halves a glancing blow's damage.</summary>
                    public static int Graze(int baseDamage) => baseDamage / 2;
                }
                """,
                "What does this print?",
                ["4", "4.5", "Halves a glancing blow's damage.", "9"],
                0,
                "The doc comment is for editors and changes nothing that runs. 9 / 2 with whole numbers is 4."),
            new PredictQuestion(
                """
                // <summary>Heals the hero.</summary>
                /// <summary>Heals the hero.</summary>
                /* <summary>Heals the hero.</summary> */
                """,
                "Above a method, which of these lines would the ⓘ card show?",
                ["The second: three slashes make a doc comment", "The first", "The third", "All three"],
                0,
                "Only /// starts a doc comment. The other two are ordinary comments, even with tags inside them."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.18.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Add a summary",
                Prompt = "Add a doc comment above Graze with the summary `Halves the damage of a glancing blow.` The program should still print `4`.",
                StarterCode = """
                    Console.WriteLine(Rules.Graze(9));

                    static class Rules
                    {
                        public static int Graze(int baseDamage) => baseDamage / 2;
                    }
                    """,
                ExpectedOutput = "4",
                MustContain = ["/// <summary>", "Halves the damage of a glancing blow.", "</summary>"],
                Hint = "Three slashes, then the summary between <summary> and </summary>, on the line just above the method.",
                Solution = """
                    Console.WriteLine(Rules.Graze(9));

                    static class Rules
                    {
                        /// <summary>Halves the damage of a glancing blow.</summary>
                        public static int Graze(int baseDamage) => baseDamage / 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Document the inn",
                Prompt = """
                    Write a static class `Inn` with a method `public static int RoomCost(int nights)`: a night costs 1 gold. Give the method a doc comment with a summary, a param tag for nights and a returns tag. Print the cost of 3 nights:

                    ```text
                    3 nights cost 3 gold.
                    ```
                    """,
                ExpectedOutput = "3 nights cost 3 gold.",
                MustContain = ["/// <summary>", "/// <param name=\"nights\">", "/// <returns>"],
                Hint = "Three lines of doc comment above the method: <summary>...</summary>, <param name=\"nights\">...</param> and <returns>...</returns>.",
                Solution = """
                    int nights = 3;
                    Console.WriteLine($"{nights} nights cost {Inn.RoomCost(nights)} gold.");

                    static class Inn
                    {
                        const int GoldPerNight = 1;

                        /// <summary>Works out what a stay at the inn costs.</summary>
                        /// <param name="nights">How many nights the guest stays.</param>
                        /// <returns>The cost in gold.</returns>
                        public static int RoomCost(int nights) => nights * GoldPerNight;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Mend the doc comment",
                Prompt = "This program prints `8`, but its doc comment has two mistakes. The summary line has only two slashes, so it's an ordinary comment, and one param tag names a parameter that doesn't exist. Fix both.",
                StarterCode = """
                    Console.WriteLine(Combat.Damage(14, 6));

                    static class Combat
                    {
                        // <summary>Works out the damage a hit does after armour.</summary>
                        /// <param name="might">The attacker's Might.</param>
                        /// <param name="armor">The defender's armour.</param>
                        /// <returns>The damage, never less than 1.</returns>
                        public static int Damage(int might, int armour) => Math.Max(might - armour, 1);
                    }
                    """,
                ExpectedOutput = "8",
                MustContain = ["/// <summary>", "<param name=\"armour\">"],
                MustNotContain = ["\"armor\""],
                Hint = "Count the slashes on each line, and compare each param tag's name with the parameters in the method's brackets, letter by letter.",
                Solution = """
                    Console.WriteLine(Combat.Damage(14, 6));

                    static class Combat
                    {
                        /// <summary>Works out the damage a hit does after armour.</summary>
                        /// <param name="might">The attacker's Might.</param>
                        /// <param name="armour">The defender's armour.</param>
                        /// <returns>The damage, never less than 1.</returns>
                        public static int Damage(int might, int armour) => Math.Max(might - armour, 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Health by level",
                Prompt = """
                    In Emberfall, a hero's health is 50, plus 14 for each level, plus 10 for each point of Vigour. Write a static class `Levels` with a method `public static int HealthAt(int level, int vigour)`, and give it a summary, a param tag for each parameter and a returns tag. Print:

                    ```text
                    Level 5 with Vigour 3: 150 health
                    ```
                    """,
                ExpectedOutput = "Level 5 with Vigour 3: 150 health",
                MustContain = ["/// <summary>", "<param name=\"level\">", "<param name=\"vigour\">", "<returns>"],
                MustNotContain = ["150"],
                Hint = "HealthAt is 50 + level * 14 + vigour * 10. Each parameter gets a param tag with its exact name.",
                Solution = """
                    int level = 5;
                    int vigour = 3;
                    Console.WriteLine($"Level {level} with Vigour {vigour}: {Levels.HealthAt(level, vigour)} health");

                    static class Levels
                    {
                        /// <summary>Works out a hero's full health from their level and Vigour.</summary>
                        /// <param name="level">The hero's level.</param>
                        /// <param name="vigour">The hero's Vigour.</param>
                        /// <returns>The hero's health when unhurt.</returns>
                        public static int HealthAt(int level, int vigour) => 50 + level * 14 + vigour * 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a documented hit",
                Prompt = """
                    Without looking back, write a static class `Combat` with a method `public static int Damage(int might, int armour)`: might take away armour, but never less than 1. Give it a summary, two param tags and a returns tag. Print `Damage(14, 6)` and `Damage(5, 9)`:

                    ```text
                    Hit: 8 damage
                    Hit: 1 damage
                    ```
                    """,
                ExpectedOutput = "Hit: 8 damage\nHit: 1 damage",
                MustContain = ["/// <summary>", "<param name=\"might\">", "<param name=\"armour\">", "<returns>"],
                Hint = "Math.Max(might - armour, 1) keeps the damage at 1 or more. The doc comment's returns tag should promise exactly that.",
                Solution = """
                    Console.WriteLine($"Hit: {Combat.Damage(14, 6)} damage");
                    Console.WriteLine($"Hit: {Combat.Damage(5, 9)} damage");

                    static class Combat
                    {
                        /// <summary>Works out the damage a hit does after armour.</summary>
                        /// <param name="might">The attacker's Might.</param>
                        /// <param name="armour">The defender's armour.</param>
                        /// <returns>The damage, never less than 1.</returns>
                        public static int Damage(int might, int armour) => Math.Max(might - armour, 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Nothing to return",
                Prompt = "Welcome is void, so it gives nothing back, yet its doc comment has a returns tag, and it has no param tag for its parameter. Remove the returns tag and add `<param name=\"guest\">` describing the guest. It should still print `Welcome to the Sleeping Fox, Ayla.`",
                StarterCode = """
                    Inn.Welcome("Ayla");

                    static class Inn
                    {
                        /// <summary>Prints the innkeeper's greeting.</summary>
                        /// <returns>The greeting.</returns>
                        public static void Welcome(string guest)
                        {
                            Console.WriteLine($"Welcome to the Sleeping Fox, {guest}.");
                        }
                    }
                    """,
                ExpectedOutput = "Welcome to the Sleeping Fox, Ayla.",
                MustContain = ["<param name=\"guest\">"],
                MustNotContain = ["<returns>"],
                Hint = "A returns tag describes a value given back, and void gives none. The param tag goes under the summary.",
                Solution = """
                    Inn.Welcome("Ayla");

                    static class Inn
                    {
                        /// <summary>Prints the innkeeper's greeting.</summary>
                        /// <param name="guest">The name of the guest arriving.</param>
                        public static void Welcome(string guest)
                        {
                            Console.WriteLine($"Welcome to the Sleeping Fox, {guest}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "What true means",
                Prompt = """
                    Write a static class `Shop` with a method `public static bool CanAfford(int gold, int price)`, documented with a summary, a param tag for each parameter and a returns tag that says what true means. Print whether a hero with 40 gold can afford a 45-gold sword and a 25-gold shield:

                    ```text
                    Sword: False
                    Shield: True
                    ```
                    """,
                ExpectedOutput = "Sword: False\nShield: True",
                MustContain = ["/// <summary>", "<param name=\"gold\">", "<param name=\"price\">", "<returns>"],
                Hint = "CanAfford is gold >= price. For a bool, the returns tag reads best as \"True when ...\".",
                Solution = """
                    int gold = 40;
                    Console.WriteLine($"Sword: {Shop.CanAfford(gold, 45)}");
                    Console.WriteLine($"Shield: {Shop.CanAfford(gold, 25)}");

                    static class Shop
                    {
                        /// <summary>Checks whether a purse holds enough for a price.</summary>
                        /// <param name="gold">The gold in the purse.</param>
                        /// <param name="price">The price to pay.</param>
                        /// <returns>True when the gold is at least the price.</returns>
                        public static bool CanAfford(int gold, int price) => gold >= price;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The documented fight",
                Prompt = """
                    Write a static class `Combat` with three methods, each with a summary, a param tag for every parameter and a returns tag:

                    - `Damage(int might, int armour)`: might take away armour, never less than 1.
                    - `AfterHit(int health, int damage)`: health take away damage, never less than 0.
                    - `StateLine(string name, int health, int maxHealth)`: a line like `Wolf 28/40 HP`.

                    Then a hero with Might 14 hits a wolf with 40 health and armour 2 until it has none, printing the wolf's state line after each hit:

                    ```text
                    Wolf 28/40 HP
                    Wolf 16/40 HP
                    Wolf 4/40 HP
                    Wolf 0/40 HP
                    The wolf is defeated.
                    ```
                    """,
                ExpectedOutput = "Wolf 28/40 HP\nWolf 16/40 HP\nWolf 4/40 HP\nWolf 0/40 HP\nThe wolf is defeated.",
                MustContain = ["/// <summary>", "<param name=\"might\">", "<param name=\"damage\">", "<param name=\"maxHealth\">", "/// <returns>"],
                Hint = "Work out the damage once, then loop while the wolf's health is above 0: AfterHit, then print StateLine. The defeat line comes after the loop.",
                Solution = """
                    const int WolfMaxHealth = 40;
                    int wolfHealth = WolfMaxHealth;
                    int damage = Combat.Damage(14, 2);

                    while (wolfHealth > 0)
                    {
                        wolfHealth = Combat.AfterHit(wolfHealth, damage);
                        Console.WriteLine(Combat.StateLine("Wolf", wolfHealth, WolfMaxHealth));
                    }

                    Console.WriteLine("The wolf is defeated.");

                    static class Combat
                    {
                        /// <summary>Works out the damage a hit does after armour.</summary>
                        /// <param name="might">The attacker's Might.</param>
                        /// <param name="armour">The defender's armour.</param>
                        /// <returns>The damage, never less than 1.</returns>
                        public static int Damage(int might, int armour) => Math.Max(might - armour, 1);

                        /// <summary>Takes a hit's damage off someone's health.</summary>
                        /// <param name="health">The health before the hit.</param>
                        /// <param name="damage">The damage the hit does.</param>
                        /// <returns>The health after the hit, never less than 0.</returns>
                        public static int AfterHit(int health, int damage) => Math.Max(health - damage, 0);

                        /// <summary>Builds the state line shown after each hit.</summary>
                        /// <param name="name">Who the line is about.</param>
                        /// <param name="health">Their health now.</param>
                        /// <param name="maxHealth">Their health when unhurt.</param>
                        /// <returns>A line such as Wolf 28/40 HP.</returns>
                        public static string StateLine(string name, int health, int maxHealth) => $"{name} {health}/{maxHealth} HP";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.18.7.d1",
                Prompt = """
                    This prints `Hit: 8 damage` and then `Hit: -4 damage`. The doc comment promises the damage is never less than 1, and the code breaks that promise. Fix the code to keep it, so the program prints:

                    ```text
                    Hit: 8 damage
                    Hit: 1 damage
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine($"Hit: {Combat.Damage(14, 6)} damage");
                    Console.WriteLine($"Hit: {Combat.Damage(5, 9)} damage");

                    static class Combat
                    {
                        /// <summary>Works out the damage a hit does after armour.</summary>
                        /// <param name="might">The attacker's Might.</param>
                        /// <param name="armour">The defender's armour.</param>
                        /// <returns>The damage, never less than 1.</returns>
                        public static int Damage(int might, int armour) => might - armour;
                    }
                    """,
                ExpectedOutput = "Hit: 8 damage\nHit: 1 damage",
                Hint = "A doc comment is a promise to whoever calls the method. Math.Max(..., 1) keeps a value at 1 or more.",
                Solution = """
                    Console.WriteLine($"Hit: {Combat.Damage(14, 6)} damage");
                    Console.WriteLine($"Hit: {Combat.Damage(5, 9)} damage");

                    static class Combat
                    {
                        /// <summary>Works out the damage a hit does after armour.</summary>
                        /// <param name="might">The attacker's Might.</param>
                        /// <param name="armour">The defender's armour.</param>
                        /// <returns>The damage, never less than 1.</returns>
                        public static int Damage(int might, int armour) => Math.Max(might - armour, 1);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What starts an XML doc comment?",
                null,
                ["Three slashes: ///", "Two slashes: //", "/* and */", "A # sign"],
                0,
                "/// starts a doc comment. // and /* */ make ordinary comments, which editors don't show on the card."),
            new QuizQuestion(
                "What goes in the summary?",
                null,
                ["One short sentence saying what the method does", "The method's code, copied", "The method's name, repeated", "Every variable inside the method"],
                0,
                "The summary tells a caller what the method is for, without their having to read how it works."),
            new QuizQuestion(
                "Which tag describes a parameter called armour?",
                null,
                ["<param name=\"armour\">", "<armour>", "<param>armour</param>", "<returns name=\"armour\">"],
                0,
                "A param tag names its parameter in quotes, exactly as the method spells it, with the description between the tags."),
            new QuizQuestion(
                "What does a doc comment change about how the program runs?",
                null,
                ["Nothing: it's for editors and people", "It checks the parameters' values", "It makes the method faster", "It prints the summary when the method is called"],
                0,
                "Doc comments never reach the IL. They describe the code; they don't change it."),
            new QuizQuestion(
                "Which method needs no returns tag?",
                null,
                ["A void method, because it gives nothing back", "A method with one parameter", "A method in a static class", "A method written with =>"],
                0,
                "The returns tag describes the value a method gives back. A void method gives none, so there's nothing to describe."),
        ],
        RecapCards =
        [
            new RecapCard("1.18.7.c1", "What is an XML doc comment?", "A comment starting with /// that describes a method, shown by the editor wherever the method is used."),
            new RecapCard("1.18.7.c2", "Name the three tags a method's doc comment usually has.", "summary for what it does, param for each parameter, and returns for the value it gives back."),
            new RecapCard("1.18.7.c3", "How do you see a method's summary in Sharpen?", "Put the cursor on its name and tap the ⓘ key, or point at it with the mouse on Windows."),
            new RecapCard("1.18.7.c4", "What makes a good summary?", "One short sentence saying what the method does for its caller, not how it does it, and not just its name again."),
        ],
    };

    private static LessonContent NamingConventionsAndCodeStyle() => new()
    {
        LessonId = "1.18.8",
        Concept = """
            Look at two names: `MaxHealth` and `maxHealth`. To a C# programmer they say different things before reading a word around them: the first is a constant, a method or a type, and the second is a variable. That's because C# code follows a **naming convention**: an agreed way of naming things, so that code written by different people reads the same.

            **Why it matters.** Emberfall will grow to thousands of lines, and you'll read C# written by others: .NET's library, Unity's, other people's examples. When everyone names things the same way, a name tells you what kind of thing it is, and code reads at a glance.

            Think of road signs. Every warning sign has the same shape and colour in every town, so a driver understands it before reading a word.

            **PascalCase.** **PascalCase** is writing a name with every word starting with a capital: MaxHealth, CriticalDamage, Emberfall. It's camelCase (lesson 1.2.6) with the first letter a capital too.

            **C#'s naming convention:**

            - Namespaces, classes and enums: PascalCase. Emberfall.Combat, Rules, HeroClass.
            - Enum values: PascalCase. Warrior, Mage.
            - Methods: PascalCase, usually saying what they do. Heal, RollDice, DescribeRoom.
            - Constants: PascalCase. MaxLevel, GoldPerNight.
            - Local variables and parameters: camelCase. goldCoins, baseDamage.
            - Whole words rather than short forms: damage, not dmg. Short forms everyone knows, like xp, are fine.
            - A method or variable that answers yes or no reads as a question: IsDefeated, CanAfford, hasKey, isOpen.

            **The same program, before and after:**

            ```
            const int max_level = 60;
            int lvl = 58;
            Console.WriteLine(levelsleft(lvl));

            int levelsleft(int L) => max_level - L;
            ```

            ```
            const int MaxLevel = 60;
            int level = 58;
            Console.WriteLine(LevelsLeft(level));

            int LevelsLeft(int currentLevel) => MaxLevel - currentLevel;
            ```

            Both print 2. Only the second reads like C#.

            **Code style.** Layout has conventions too. The C# you'll read almost everywhere is laid out like this:

            1. Each brace on a line of its own, lined up with the line above it.
            2. Four spaces of indentation for each block you're inside.
            3. One statement per line.
            4. A space each side of an operator and after each comma: `Math.Max(might - armour, 1)`.
            5. A blank line between methods, and between the steps of a long method.
            6. Braces around every block, even one line long. This course always uses them, so a line added later can't end up outside the if by mistake.

            You don't have to do it all by hand. The Tidy my code key, on the bar above the keyboard and in the editor's menu, lays a file out like this: indentation, spaces and braces. It changes only the layout, never what the code does, and it can't choose your names for you.

            **Common mistakes.** The compiler accepts almost any name, so most of these run fine, which is why they're easy to miss:

            - A method in camelCase, like `rollDice`: it reads like a variable.
            - Constants in capitals with underscores, like `MAX_LEVEL`: a habit from other languages. C# writes MaxLevel.
            - A class name all in small letters: `static class combat` gets warning **CS8981**, `The type name 'combat' only contains lower-cased ascii characters. Such names may become reserved for the language.`
            - Renaming in one place but not another: the old name is **CS0103**. Rename everywhere, in the editor's menu, changes a name and every use of it at once.
            """,
        UnderTheHood = """
            These conventions come from Microsoft's design guidelines for .NET, which .NET's own library follows. That's why every .NET name you've used fits them: Console.WriteLine, Math.Max, DateTime.AddDays, StringComparison.Ordinal.

            PascalCase is named after Pascal, an older programming language whose programmers made the style popular. Short forms of two letters stay in capitals, like IO in System.IO; longer ones get just one capital, like Xml and Json.

            A team can write its conventions into a file called .editorconfig, kept with the project. Visual Studio reads it and points out names and layout that break the team's rules, so nobody has to remember them all.

            Why does CS8981 exist? C# keeps adding new keywords, and they're always in small letters, as `var` and `record` were when they arrived. A type that someone had already called record became a problem when record arrived. So the compiler now warns about any type name made only of small letters, in case it becomes a keyword one day. A PascalCase name never can.
            """,
        Examples =
        [
            new WorkedExample(
                "Names that say what they are",
                """
                const int MaxLevel = 60;
                int level = 58;
                Console.WriteLine(LevelsLeft(level));

                int LevelsLeft(int currentLevel) => MaxLevel - currentLevel;
                """,
                """
                This prints `2`.

                Every name follows the convention. MaxLevel is a constant, so it's PascalCase. level and currentLevel are a variable and a parameter, so they're camelCase. LevelsLeft is a method, so it's PascalCase, and it says what it works out. Reading `MaxLevel - currentLevel`, you can tell which part never changes without looking anywhere else.

                **Try this:** rename level to lvl with Rename everywhere, then back. Notice every use changes at once.
                """),
            new WorkedExample(
                "Every kind of name",
                """
                const int GoldPerNight = 1;
                int nights = 3;
                HeroClass guest = HeroClass.Ranger;

                Console.WriteLine(Inn.Greeting(guest));
                Console.WriteLine($"{nights} nights: {nights * GoldPerNight} gold");

                enum HeroClass
                {
                    Warrior,
                    Ranger,
                    Mage,
                }

                static class Inn
                {
                    public static string Greeting(HeroClass heroClass) => heroClass switch
                    {
                        HeroClass.Warrior => "Mind the door frame, warrior.",
                        HeroClass.Ranger => "Leave your bow by the fire, ranger.",
                        _ => "No spells at the table, please.",
                    };
                }
                """,
                """
                This prints `Leave your bow by the fire, ranger.` and then `3 nights: 3 gold`.

                The constant GoldPerNight, the enum HeroClass and its values, the class Inn and the method Greeting are all PascalCase. The variables nights and guest, and the parameter heroClass, are camelCase. A parameter's name often matches its type's name in camelCase, as heroClass does here.

                **Try this:** add a value `Cleric` to the enum and an arm for it in Greeting, named the same way.
                """),
            new WorkedExample(
                "Layout that reads",
                """
                int gold = 40;
                int shieldPrice = 25;

                if (gold >= shieldPrice)
                {
                    gold -= shieldPrice;
                    Console.WriteLine("You buy the shield.");
                }

                Console.WriteLine($"Gold left: {gold}");
                """,
                """
                This prints `You buy the shield.` and then `Gold left: 15`.

                Each brace has a line of its own, lined up with the if. The block's statements are indented four spaces, there's one statement per line, and there are spaces round `>=` and `-=`. Blank lines split the program into its steps: the values, the purchase, the result.

                **Try this:** squash the whole program onto two or three lines, the way a hurried programmer might, then tap the Tidy my code key and see how much of the layout it puts back. Whatever's still squashed, split by hand.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                const int MaxArrows = 20;
                int arrowsLeft = 12;
                Console.WriteLine(IsQuiverFull(arrowsLeft));

                bool IsQuiverFull(int arrows) => arrows >= MaxArrows;
                """,
                "Which names in this code are camelCase?",
                ["arrowsLeft and arrows", "MaxArrows and IsQuiverFull", "Only arrowsLeft", "All four"],
                0,
                "Variables and parameters are camelCase: arrowsLeft and arrows. The constant MaxArrows and the method IsQuiverFull are PascalCase."),
            new PredictQuestion(
                """
                int GoldCoins = 30;
                int goldcoins = 5;
                Console.WriteLine(GoldCoins + goldcoins);
                """,
                "What happens when you run this?",
                ["It prints 35: the names break the convention, but the compiler doesn't mind", "Error: a variable can't start with a capital", "Error CS0128: the same name twice", "It prints 30"],
                0,
                "C# is case-sensitive, so these are two different names, and the program runs. It's still poor style: a variable should be camelCase, and two names that differ only in capitals are a trap."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.18.8.e1",
                Tier = ExerciseTier.Core,
                Title = "A method's name",
                Prompt = "This prints `56`, but its method's name breaks C#'s naming convention. Rename it to `HealthLeft` everywhere it's used. It should still print `56`.",
                StarterCode = """
                    Console.WriteLine(healthleft(90, 34));

                    int healthleft(int health, int damage) => Math.Max(health - damage, 0);
                    """,
                ExpectedOutput = "56",
                MustContain = ["HealthLeft("],
                MustNotContain = ["healthleft"],
                Hint = "Methods are PascalCase: every word starts with a capital. Rename everywhere changes the call and the method together.",
                Solution = """
                    Console.WriteLine(HealthLeft(90, 34));

                    int HealthLeft(int health, int damage) => Math.Max(health - damage, 0);
                    """,
            },
            new Exercise
            {
                Id = "1.18.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Named the C# way",
                Prompt = """
                    Write a program that follows C#'s naming convention: a constant `MaxHealth` of 120, a variable `currentHealth` of 25, and a method `bool IsBadlyHurt(int health)` that's true below a quarter of MaxHealth. Print:

                    ```text
                    Health: 25/120
                    Badly hurt: True
                    ```
                    """,
                ExpectedOutput = "Health: 25/120\nBadly hurt: True",
                MustContain = ["const int MaxHealth = 120;", "int currentHealth = 25;", "bool IsBadlyHurt(int health)"],
                Hint = "A quarter of MaxHealth is MaxHealth / 4. IsBadlyHurt can be one line with =>.",
                Solution = """
                    const int MaxHealth = 120;
                    int currentHealth = 25;

                    Console.WriteLine($"Health: {currentHealth}/{MaxHealth}");
                    Console.WriteLine($"Badly hurt: {IsBadlyHurt(currentHealth)}");

                    bool IsBadlyHurt(int health) => health < MaxHealth / 4;
                    """,
            },
            new Exercise
            {
                Id = "1.18.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Names that say what they hold",
                Prompt = "Rename `a` to `gold`, `b` to `bowPrice` and `c` to `goldLeft`, so each name says what it holds. It should still print `You buy the bow. Gold left: 45`.",
                StarterCode = """
                    int a = 75;
                    int b = 30;
                    int c = a - b;
                    Console.WriteLine($"You buy the bow. Gold left: {c}");
                    """,
                ExpectedOutput = "You buy the bow. Gold left: 45",
                MustContain = ["int gold = 75;", "int bowPrice = 30;", "int goldLeft = gold - bowPrice;"],
                MustNotContain = ["int a ", "int b ", "int c "],
                Hint = "Each variable is used more than once. Rename everywhere, in the editor's menu, catches every use.",
                Solution = """
                    int gold = 75;
                    int bowPrice = 30;
                    int goldLeft = gold - bowPrice;
                    Console.WriteLine($"You buy the bow. Gold left: {goldLeft}");
                    """,
            },
            new Exercise
            {
                Id = "1.18.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Unsquash it",
                Prompt = """
                    This runs, but line 2 crams a loop, its block and another statement together. Lay it out C#'s way: braces on lines of their own, the loop's body indented four spaces, and one statement per line. The Tidy my code key does part of the job. It should still print:

                    ```text
                    Arrow 1 flies.
                    Arrow 2 flies.
                    Arrow 3 flies.
                    The quiver is empty.
                    ```
                    """,
                StarterCode = """
                    int arrows = 3;
                    for (int shot = 1; shot <= arrows; shot++) { Console.WriteLine($"Arrow {shot} flies."); } Console.WriteLine("The quiver is empty.");
                    """,
                ExpectedOutput = "Arrow 1 flies.\nArrow 2 flies.\nArrow 3 flies.\nThe quiver is empty.",
                MustNotContain = ["{ Console", "} Console", "); }"],
                Hint = "The { goes on its own line under for, then the WriteLine indented, then } on its own line. The last WriteLine gets a line of its own after the loop.",
                Solution = """
                    int arrows = 3;
                    for (int shot = 1; shot <= arrows; shot++)
                    {
                        Console.WriteLine($"Arrow {shot} flies.");
                    }

                    Console.WriteLine("The quiver is empty.");
                    """,
            },
            new Exercise
            {
                Id = "1.18.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the weather",
                Prompt = """
                    Without looking back, write a program in C#'s naming convention: an enum `Weather` with the values `Clear`, `Rain` and `Storm`, and a method `string TravelNote(Weather weather)` that gives back `Good day for the road.`, `Bring a cloak.` or `Stay by the fire.`. Print a note for each weather in `Weather[] forecast = [Weather.Rain, Weather.Clear, Weather.Storm];`:

                    ```text
                    Rain: Bring a cloak.
                    Clear: Good day for the road.
                    Storm: Stay by the fire.
                    ```
                    """,
                ExpectedOutput = "Rain: Bring a cloak.\nClear: Good day for the road.\nStorm: Stay by the fire.",
                MustContain = ["enum Weather", "string TravelNote(Weather weather)"],
                Hint = "The enum goes at the bottom of the file. TravelNote can be a switch expression on weather, and an enum value prints as its name.",
                Solution = """
                    Weather[] forecast = [Weather.Rain, Weather.Clear, Weather.Storm];

                    foreach (Weather day in forecast)
                    {
                        Console.WriteLine($"{day}: {TravelNote(day)}");
                    }

                    string TravelNote(Weather weather) => weather switch
                    {
                        Weather.Clear => "Good day for the road.",
                        Weather.Rain => "Bring a cloak.",
                        _ => "Stay by the fire.",
                    };

                    enum Weather
                    {
                        Clear,
                        Rain,
                        Storm,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Another language's style",
                Prompt = "This is written in another language's style, with capitals and underscores. Rename everything C#'s way: `GoldPerQuest`, `MaxQuests`, `TotalGold` and `questCount`. It should still print `Reward for 3 quests: 45 gold`.",
                StarterCode = """
                    const int GOLD_PER_QUEST = 15;
                    const int MAX_QUESTS = 4;
                    Console.WriteLine($"Reward for 3 quests: {total_gold(3)} gold");

                    int total_gold(int quest_count) => Math.Min(quest_count, MAX_QUESTS) * GOLD_PER_QUEST;
                    """,
                ExpectedOutput = "Reward for 3 quests: 45 gold",
                MustContain = ["GoldPerQuest", "MaxQuests", "TotalGold(", "questCount"],
                MustNotContain = ["_"],
                Hint = "Constants and methods are PascalCase; parameters are camelCase. No underscores in any of them.",
                Solution = """
                    const int GoldPerQuest = 15;
                    const int MaxQuests = 4;
                    Console.WriteLine($"Reward for 3 quests: {TotalGold(3)} gold");

                    int TotalGold(int questCount) => Math.Min(questCount, MaxQuests) * GoldPerQuest;
                    """,
            },
            new Exercise
            {
                Id = "1.18.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Names that ask",
                Prompt = """
                    Write two methods whose names read as questions, `bool IsDefeated(int health)`, true at 0 or below, and `bool CanAfford(int gold, int price)`, and a variable `bool hasKey = true;`. Print the answers for `IsDefeated(0)`, `CanAfford(12, 20)` and hasKey:

                    ```text
                    Wolf defeated: True
                    Can afford the lantern: False
                    Door opens: True
                    ```
                    """,
                ExpectedOutput = "Wolf defeated: True\nCan afford the lantern: False\nDoor opens: True",
                MustContain = ["bool IsDefeated(int health)", "bool CanAfford(int gold, int price)", "bool hasKey = true;"],
                Hint = "Both methods fit on one line with =>: health <= 0, and gold >= price.",
                Solution = """
                    bool hasKey = true;

                    Console.WriteLine($"Wolf defeated: {IsDefeated(0)}");
                    Console.WriteLine($"Can afford the lantern: {CanAfford(12, 20)}");
                    Console.WriteLine($"Door opens: {hasKey}");

                    bool IsDefeated(int health) => health <= 0;

                    bool CanAfford(int gold, int price) => gold >= price;
                    """,
            },
            new Exercise
            {
                Id = "1.18.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A night at the inn, tidily",
                Prompt = """
                    Write a small, tidy program in C#'s naming convention and layout:

                    - an enum `Room` with the values `Common`, `Private` and `Suite`,
                    - a static class `Inn` holding a constant `GoldPerNight` of 1 and a method `public static int Cost(Room room, int nights)`: a common room costs GoldPerNight a night, a private room twice that, and a suite five times that,
                    - and camelCase variables for the guest's gold, `gold`, of 8, and the nights, `nights`, of 2.

                    For each room, in order, print what it costs and whether the guest can pay:

                    ```text
                    Common, 2 nights: 2 gold (can pay)
                    Private, 2 nights: 4 gold (can pay)
                    Suite, 2 nights: 10 gold (too dear)
                    ```
                    """,
                ExpectedOutput = "Common, 2 nights: 2 gold (can pay)\nPrivate, 2 nights: 4 gold (can pay)\nSuite, 2 nights: 10 gold (too dear)",
                MustContain = ["enum Room", "static class Inn", "const int GoldPerNight = 1;", "public static int Cost(Room room, int nights)", "int gold = 8;", "int nights = 2;"],
                Hint = "Loop over an array of the three rooms. Cost can be a switch expression on room; the verdict can be one ?: expression.",
                Solution = """
                    int gold = 8;
                    int nights = 2;
                    Room[] rooms = [Room.Common, Room.Private, Room.Suite];

                    foreach (Room room in rooms)
                    {
                        int cost = Inn.Cost(room, nights);
                        string verdict = gold >= cost ? "can pay" : "too dear";
                        Console.WriteLine($"{room}, {nights} nights: {cost} gold ({verdict})");
                    }

                    enum Room
                    {
                        Common,
                        Private,
                        Suite,
                    }

                    static class Inn
                    {
                        public const int GoldPerNight = 1;

                        public static int Cost(Room room, int nights) => room switch
                        {
                            Room.Common => GoldPerNight * nights,
                            Room.Private => GoldPerNight * 2 * nights,
                            _ => GoldPerNight * 5 * nights,
                        };
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.18.8.d1",
                Prompt = """
                    Someone renamed `stableCost` to `StableCost`, the C# way, but missed one use. The compiler reports **CS0103**, `The name 'stableCost' does not exist in the current context`. Fix it so it prints:

                    ```text
                    Stabling for 3 nights: 6 gold
                    Stabling for 5 nights: 10 gold
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine($"Stabling for 3 nights: {StableCost(3)} gold");
                    Console.WriteLine($"Stabling for 5 nights: {stableCost(5)} gold");

                    int StableCost(int nights) => nights * 2;
                    """,
                ExpectedOutput = "Stabling for 3 nights: 6 gold\nStabling for 5 nights: 10 gold",
                Hint = "C# is case-sensitive, so stableCost and StableCost are different names, and only one exists. Rename everywhere would have caught this.",
                Solution = """
                    Console.WriteLine($"Stabling for 3 nights: {StableCost(3)} gold");
                    Console.WriteLine($"Stabling for 5 nights: {StableCost(5)} gold");

                    int StableCost(int nights) => nights * 2;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which name follows C#'s naming convention for a method?",
                null,
                ["RollDice", "rollDice", "roll_dice", "ROLLDICE"],
                0,
                "Methods are PascalCase: every word starts with a capital, the first one too."),
            new QuizQuestion(
                "What is PascalCase?",
                null,
                ["Every word starts with a capital, the first one too: MaxHealth", "The first word small, then capitals: maxHealth", "Words joined by underscores: max_health", "All capitals: MAXHEALTH"],
                0,
                "PascalCase capitalises every word. camelCase is the same except that the first letter is small."),
            new QuizQuestion(
                "Which of these should be camelCase?",
                null,
                ["A local variable, like goldCoins", "A class, like Combat", "A method, like Heal", "A constant, like MaxLevel"],
                0,
                "Local variables and parameters are camelCase. Types, methods, constants and namespaces are PascalCase."),
            new QuizQuestion(
                "What does Tidy my code change?",
                null,
                ["Only the layout: indentation, spaces and braces", "The names, to follow the convention", "What the code does, to fix bugs", "Nothing in C# files"],
                0,
                "Tidy my code lays the code out C#'s way without changing what it does. Choosing good names is still your job."),
            new QuizQuestion(
                "The compiler accepts almost any name. Why follow a naming convention?",
                null,
                ["So a name shows what kind of thing it is, and code reads the same whoever wrote it", "Because other names make the program slower", "Because names change the program's output", "So the program uses less memory"],
                0,
                "Names are for people. A shared convention lets anyone tell a constant from a variable at a glance."),
        ],
        RecapCards =
        [
            new RecapCard("1.18.8.c1", "Which names are PascalCase in C#?", "Namespaces, classes, enums and their values, methods and constants, like Emberfall.Combat, Rules, Heal and MaxLevel."),
            new RecapCard("1.18.8.c2", "Which names are camelCase in C#?", "Local variables and parameters, like goldCoins and baseDamage."),
            new RecapCard("1.18.8.c3", "What does a yes-or-no name look like?", "A question: IsDefeated, CanAfford or hasKey."),
            new RecapCard("1.18.8.c4", "Name three rules of C#'s layout.", "Braces on lines of their own, four spaces of indentation per block, and one statement per line."),
        ],
    };

    private static LessonContent ProjectTidyAMessyProgram() => new()
    {
        LessonId = "1.18.9",
        Concept = """
            **What you'll build.** At the end of a day on the road, Emberfall's heroes make camp, and the game prints a camp report: how hurt each hero is, then how they are after resting by the fire. Someone wrote the report in a hurry. It works, but it's a mess:

            ```
            using System;
            using System.Linq;
            using System.Text;
            string[] N = ["Ayla", "Bram", "Wren"]; int[] hp = [54, 30, 12]; int[] MAX_HP = [90, 120, 60];
            var s = new System.Text.StringBuilder();
            s.AppendLine("== CAMP AT DUSK ==");
            for (int i = 0; i < 3; i++) { string x; if (hp[i] * 100 / MAX_HP[i] < 30) { x = " (badly hurt)"; } else { x = ""; } s.AppendLine($"{N[i]}: {hp[i]}/{MAX_HP[i]} HP{x}"); }
            s.AppendLine("The party rests by the fire.");
            for (int i = 0; i < 3; i++) { hp[i] = heal(hp[i], MAX_HP[i]); }
            for (int i = 0; i < 3; i++) { string x; if (hp[i] * 100 / MAX_HP[i] < 30) { x = " (badly hurt)"; } else { x = ""; } s.AppendLine($"{N[i]}: {hp[i]}/{MAX_HP[i]} HP{x}"); }
            int t = 0; int t2 = 0;
            for (int i = 0; i < 3; i++) { t += hp[i]; t2 += MAX_HP[i]; }
            s.AppendLine("Party health: " + t + "/" + t2);
            Console.Write(s.ToString());
            int heal(int a, int b) { int c = a + 25; if (c > b) { c = b; } return c; }
            ```

            It prints:

            ```text
            == CAMP AT DUSK ==
            Ayla: 54/90 HP
            Bram: 30/120 HP (badly hurt)
            Wren: 12/60 HP (badly hurt)
            The party rests by the fire.
            Ayla: 79/90 HP
            Bram: 55/120 HP
            Wren: 37/60 HP
            Party health: 171/270
            ```

            You'll write it again from an empty file, the tidy way, so that it prints exactly the same. Then, because tidy code is easy to change, you'll add a fourth hero and choose who keeps the first watch.

            **A sample run of the finished program:**

            ```text
            == CAMP AT DUSK ==
            Ayla: 54/90 HP
            Bram: 30/120 HP (badly hurt)
            Wren: 12/60 HP (badly hurt)
            Cole: 70/80 HP
            The party rests by the fire.
            Ayla: 79/90 HP
            Bram: 55/120 HP
            Wren: 37/60 HP
            Cole: 80/80 HP
            Party health: 251/350
            Cole keeps the first watch.
            ```

            **What's wrong with it.** Read it the way a reviewer would:

            - Names that say nothing: N, s, x, t, t2, and heal(a, b), whose name breaks the naming convention too.
            - MAX_HP, in capitals with underscores, like a constant from another language, though it's an array.
            - Two using directives the file doesn't need, and System.Text.StringBuilder written in full, right under the using directive that makes it unnecessary.
            - The same loop written twice, and the 3 written into all four loops, so adding a hero means changing seven places.
            - Numbers with no names: 25 and 30.
            - An if statement and an extra variable, just to choose a value.
            - Several statements crammed onto each line.

            **The plan:**

            1. The report's first part, tidy from the start: clear names, a using directive, and `?:` to choose the note.
            2. A namespace, Emberfall.Camp, with a CampReport class holding the rules for one hero's line.
            3. A method that adds the whole party to the report.
            4. Resting: a Rest class, then the party's lines again.
            5. The party's total health.
            6. Doc comments on every class, constant and method.
            7. A fourth hero, Cole, with 70 of 80 health: a change to the arrays and nothing else.
            8. The first watch, kept by the hero with the most health after resting.

            Each step is one exercise, and each starts from your code from the step before. Run it after every step and compare the output with the messy program's, line by line: tidying must never change what a program does.
            """,
        UnderTheHood = """
            Tidying is safest in small steps, with the program working after every one. Programmers keep the old program's output to hand and compare after each change. If a single character differs, the last change broke something, and there's only one change to look at.

            They also keep tidying apart from adding things. Steps 1 to 6 change how the program is written, but not what it prints. Only steps 7 and 8 change what it does, and they're easy because of what came before: the fourth hero is one more entry in each array, because nothing else counts the heroes.

            Sharpen helps with the dull parts. Rename everywhere changes a name and every use of it at once, so nothing is missed, and the Tidy my code key fixes the layout. Neither changes what the program does.

            In a bigger project, each class would get a file of its own, CampReport.cs and Rest.cs, each starting with `namespace Emberfall.Camp;`. Program.cs would hold the statements, with `using Emberfall.Camp;` at the top. The code inside each class wouldn't change at all.
            """,
        Examples =
        [
            new WorkedExample(
                "A messy line, tidied",
                """
                const int PotionPrice = 25;
                int count = 3;

                Console.WriteLine($"Potions: {count} x {PotionPrice} = {count * PotionPrice} gold");
                """,
                """
                This prints `Potions: 3 x 25 = 75 gold`, exactly what this hurried line prints:

                ```
                int p=25;int q=3;Console.WriteLine("Potions: "+q+" x "+p+" = "+p*q+" gold");
                ```

                The tidy version has a statement on each line, names that say what they hold, a constant for the price that never changes, and `$"..."` in place of a chain of `+`. It's a smaller job with the same shape as the project: same output, better code.

                **Try this:** run both versions and compare their output character by character. That comparison is how you'll check every step of the project.
                """),
            new WorkedExample(
                "One rule in one place",
                """
                using Emberfall.Forge;

                int[] damage = [40, 12, 0];

                foreach (int amount in damage)
                {
                    Console.WriteLine(Repairs.Line(amount));
                }

                namespace Emberfall.Forge
                {
                    /// <summary>What the forge charges to mend armour.</summary>
                    static class Repairs
                    {
                        /// <summary>The price of mending each 10 points of damage, or part of 10.</summary>
                        const int GoldPerTenPoints = 1;

                        /// <summary>Works out what mending some damage costs.</summary>
                        /// <param name="damage">The damage to mend.</param>
                        /// <returns>The cost in gold.</returns>
                        public static int Cost(int damage) => (damage + 9) / 10 * GoldPerTenPoints;

                        /// <summary>Describes a repair for the forge's log.</summary>
                        /// <param name="damage">The damage to mend.</param>
                        /// <returns>A line for the log, such as Mending 40 damage: 4 gold.</returns>
                        public static string Line(int damage) => damage == 0 ? "Nothing to mend." : $"Mending {damage} damage: {Cost(damage)} gold";
                    }
                }
                """,
                """
                This prints:

                ```text
                Mending 40 damage: 4 gold
                Mending 12 damage: 2 gold
                Nothing to mend.
                ```

                It has the tidy shape the project builds towards: a using directive at the top, the statements, then a namespace holding a class with a named constant and documented methods. Each rule lives in one place: the price only in GoldPerTenPoints, and the sum only in Cost. Adding 9 before dividing rounds up, so 12 damage costs 2.

                **Try this:** make the forge charge 2 gold per 10 points. It's one change, to the constant.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] health = [54, 30];
                int[] maxHealth = [90, 120];

                for (int i = 0; i < health.Length; i++)
                {
                    string note = health[i] * 100 / maxHealth[i] < 30 ? " (badly hurt)" : "";
                    Console.WriteLine($"{health[i]}/{maxHealth[i]}{note}");
                }
                """,
                "What does this print?",
                ["54/90, then 30/120 (badly hurt)", "54/90 (badly hurt), then 30/120", "54/90, then 30/120", "Both lines end with (badly hurt)"],
                0,
                "54 * 100 / 90 is 60, which isn't below 30. 30 * 100 / 120 is 25, which is, so only the second line gets the note."),
            new PredictQuestion(
                """
                Console.WriteLine(Heal(70, 80));
                Console.WriteLine(Heal(12, 60));

                int Heal(int health, int maxHealth) => Math.Min(health + 25, maxHealth);
                """,
                "What does this print?",
                ["80, then 37", "95, then 37", "80, then 60", "70, then 12"],
                0,
                "70 + 25 is 95, and Math.Min keeps it to the maximum of 80. 12 + 25 is 37, below 60, so it stays 37."),
            new PredictQuestion(
                """
                string x;
                if (hp * 100 / max < 30)
                {
                    x = " (badly hurt)";
                }
                else
                {
                    x = "";
                }
                """,
                "Which single line does the same job, more tidily?",
                ["string note = hp * 100 / max < 30 ? \" (badly hurt)\" : \"\";", "string note = if (hp * 100 / max < 30) \" (badly hurt)\";", "string note = hp * 100 / max < 30;", "string note = \" (badly hurt)\" ?? \"\";"],
                0,
                "Choosing a value is a job for an expression, so ?: does it in one declaration (lesson 1.18.2). An if can't go after =, and a bool isn't a string."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.18.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the report, tidy from the start",
                Prompt = """
                    Without looking back, start the tidy version from an empty file. Begin with a comment naming the program, then a using directive for System.Text. Keep the party in three arrays with clear names: `names` (Ayla, Bram, Wren), `health` (54, 30, 12) and `maxHealth` (90, 120, 60).

                    Build the report in a StringBuilder called `report`: the title, then a line for each hero, with ` (badly hurt)` on the end when health × 100 / maxHealth is below 30. Choose the note with `?:`, loop with the arrays' Length rather than a 3, and print the report with `Console.Write(report.ToString());`:

                    ```text
                    == CAMP AT DUSK ==
                    Ayla: 54/90 HP
                    Bram: 30/120 HP (badly hurt)
                    Wren: 12/60 HP (badly hurt)
                    ```
                    """,
                ExpectedOutput = "== CAMP AT DUSK ==\nAyla: 54/90 HP\nBram: 30/120 HP (badly hurt)\nWren: 12/60 HP (badly hurt)",
                MustContain = ["using System.Text;", "string[] names", "int[] health", "int[] maxHealth", ".Length", " ? "],
                MustNotContain = ["System.Text.StringBuilder", "< 3;"],
                Hint = "The for loop runs while i < names.Length. Inside it, string note = the badly-hurt check ? \" (badly hurt)\" : \"\"; then AppendLine the hero's line.",
                Solution = """
                    // Emberfall: the camp report, tidied
                    using System.Text;

                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");

                    for (int i = 0; i < names.Length; i++)
                    {
                        string note = health[i] * 100 / maxHealth[i] < 30 ? " (badly hurt)" : "";
                        report.AppendLine($"{names[i]}: {health[i]}/{maxHealth[i]} HP{note}");
                    }

                    Console.Write(report.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.18.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the rules in a namespace",
                Prompt = """
                    Move the rules for a hero's line into a namespace, `Emberfall.Camp`, below the statements. In it, a static class `CampReport` has a constant `BadlyHurtPercent` of 30, a method `public static bool IsBadlyHurt(int health, int maxHealth)`, and a method `public static string StateLine(string name, int health, int maxHealth)` that builds the whole line. Add `using Emberfall.Camp;` at the top, and call `CampReport.StateLine` in the loop. The output doesn't change:

                    ```text
                    == CAMP AT DUSK ==
                    Ayla: 54/90 HP
                    Bram: 30/120 HP (badly hurt)
                    Wren: 12/60 HP (badly hurt)
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the camp report, tidied
                    using System.Text;

                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");

                    for (int i = 0; i < names.Length; i++)
                    {
                        string note = health[i] * 100 / maxHealth[i] < 30 ? " (badly hurt)" : "";
                        report.AppendLine($"{names[i]}: {health[i]}/{maxHealth[i]} HP{note}");
                    }

                    Console.Write(report.ToString());
                    """,
                ExpectedOutput = "== CAMP AT DUSK ==\nAyla: 54/90 HP\nBram: 30/120 HP (badly hurt)\nWren: 12/60 HP (badly hurt)",
                MustContain = ["using Emberfall.Camp;", "namespace Emberfall.Camp", "static class CampReport", "const int BadlyHurtPercent = 30;", "IsBadlyHurt(", "StateLine("],
                MustNotContain = ["Emberfall.Camp.CampReport"],
                Hint = "IsBadlyHurt is health * 100 / maxHealth < BadlyHurtPercent. StateLine uses it to choose the note, then returns the line the loop used to build.",
                Solution = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");

                    for (int i = 0; i < names.Length; i++)
                    {
                        report.AppendLine(CampReport.StateLine(names[i], health[i], maxHealth[i]));
                    }

                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        static class CampReport
                        {
                            const int BadlyHurtPercent = 30;

                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the whole party",
                Prompt = """
                    The report will list the party twice, so the loop belongs in a method. Add `public static void AddParty(StringBuilder report, string[] names, int[] health, int[] maxHealth)` to CampReport, holding the loop, and replace the loop at the top with one call: `CampReport.AddParty(report, names, health, maxHealth);`. The output doesn't change:

                    ```text
                    == CAMP AT DUSK ==
                    Ayla: 54/90 HP
                    Bram: 30/120 HP (badly hurt)
                    Wren: 12/60 HP (badly hurt)
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");

                    for (int i = 0; i < names.Length; i++)
                    {
                        report.AppendLine(CampReport.StateLine(names[i], health[i], maxHealth[i]));
                    }

                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        static class CampReport
                        {
                            const int BadlyHurtPercent = 30;

                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "== CAMP AT DUSK ==\nAyla: 54/90 HP\nBram: 30/120 HP (badly hurt)\nWren: 12/60 HP (badly hurt)",
                MustContain = ["AddParty(StringBuilder report", "CampReport.AddParty(report"],
                Hint = "AddParty's loop calls StateLine by its short name, because they're in the same class. The using directive for System.Text at the top of the file reaches into the namespace too.",
                Solution = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");
                    CampReport.AddParty(report, names, health, maxHealth);
                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        static class CampReport
                        {
                            const int BadlyHurtPercent = 30;

                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }

                            public static void AddParty(StringBuilder report, string[] names, int[] health, int[] maxHealth)
                            {
                                for (int i = 0; i < names.Length; i++)
                                {
                                    report.AppendLine(StateLine(names[i], health[i], maxHealth[i]));
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: rest by the fire",
                Prompt = """
                    Add a second static class to the namespace, `Rest`, with a constant `HealPerRest` of 25 and a method `public static int Heal(int health, int maxHealth)` that adds a rest's healing, but never goes above maxHealth. At the top, after the first party list, add the line `The party rests by the fire.`, heal every hero with a loop, and list the party again:

                    ```text
                    == CAMP AT DUSK ==
                    Ayla: 54/90 HP
                    Bram: 30/120 HP (badly hurt)
                    Wren: 12/60 HP (badly hurt)
                    The party rests by the fire.
                    Ayla: 79/90 HP
                    Bram: 55/120 HP
                    Wren: 37/60 HP
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");
                    CampReport.AddParty(report, names, health, maxHealth);
                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        static class CampReport
                        {
                            const int BadlyHurtPercent = 30;

                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }

                            public static void AddParty(StringBuilder report, string[] names, int[] health, int[] maxHealth)
                            {
                                for (int i = 0; i < names.Length; i++)
                                {
                                    report.AppendLine(StateLine(names[i], health[i], maxHealth[i]));
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "== CAMP AT DUSK ==\nAyla: 54/90 HP\nBram: 30/120 HP (badly hurt)\nWren: 12/60 HP (badly hurt)\nThe party rests by the fire.\nAyla: 79/90 HP\nBram: 55/120 HP\nWren: 37/60 HP",
                MustContain = ["static class Rest", "const int HealPerRest = 25;", "Rest.Heal("],
                MustNotContain = ["+ 25"],
                Hint = "Heal is Math.Min(health + HealPerRest, maxHealth). The loop sets health[i] = Rest.Heal(health[i], maxHealth[i]); then AddParty runs again.",
                Solution = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");
                    CampReport.AddParty(report, names, health, maxHealth);

                    report.AppendLine("The party rests by the fire.");
                    for (int i = 0; i < health.Length; i++)
                    {
                        health[i] = Rest.Heal(health[i], maxHealth[i]);
                    }

                    CampReport.AddParty(report, names, health, maxHealth);
                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        static class CampReport
                        {
                            const int BadlyHurtPercent = 30;

                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }

                            public static void AddParty(StringBuilder report, string[] names, int[] health, int[] maxHealth)
                            {
                                for (int i = 0; i < names.Length; i++)
                                {
                                    report.AppendLine(StateLine(names[i], health[i], maxHealth[i]));
                                }
                            }
                        }

                        static class Rest
                        {
                            const int HealPerRest = 25;

                            public static int Heal(int health, int maxHealth) => Math.Min(health + HealPerRest, maxHealth);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the party's health",
                Prompt = """
                    Add `public static string PartyHealth(int[] health, int[] maxHealth)` to CampReport. It adds up the health and the maximum health of the whole party and gives back the line. Append it after the second party list:

                    ```text
                    == CAMP AT DUSK ==
                    Ayla: 54/90 HP
                    Bram: 30/120 HP (badly hurt)
                    Wren: 12/60 HP (badly hurt)
                    The party rests by the fire.
                    Ayla: 79/90 HP
                    Bram: 55/120 HP
                    Wren: 37/60 HP
                    Party health: 171/270
                    ```

                    That's exactly what the messy program prints. Check it line by line.
                    """,
                StarterCode = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");
                    CampReport.AddParty(report, names, health, maxHealth);

                    report.AppendLine("The party rests by the fire.");
                    for (int i = 0; i < health.Length; i++)
                    {
                        health[i] = Rest.Heal(health[i], maxHealth[i]);
                    }

                    CampReport.AddParty(report, names, health, maxHealth);
                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        static class CampReport
                        {
                            const int BadlyHurtPercent = 30;

                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }

                            public static void AddParty(StringBuilder report, string[] names, int[] health, int[] maxHealth)
                            {
                                for (int i = 0; i < names.Length; i++)
                                {
                                    report.AppendLine(StateLine(names[i], health[i], maxHealth[i]));
                                }
                            }
                        }

                        static class Rest
                        {
                            const int HealPerRest = 25;

                            public static int Heal(int health, int maxHealth) => Math.Min(health + HealPerRest, maxHealth);
                        }
                    }
                    """,
                ExpectedOutput = "== CAMP AT DUSK ==\nAyla: 54/90 HP\nBram: 30/120 HP (badly hurt)\nWren: 12/60 HP (badly hurt)\nThe party rests by the fire.\nAyla: 79/90 HP\nBram: 55/120 HP\nWren: 37/60 HP\nParty health: 171/270",
                MustContain = ["CampReport.PartyHealth("],
                MustNotContain = ["171"],
                Hint = "Two running totals in one loop over the arrays, then $\"Party health: {total}/{maxTotal}\".",
                Solution = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");
                    CampReport.AddParty(report, names, health, maxHealth);

                    report.AppendLine("The party rests by the fire.");
                    for (int i = 0; i < health.Length; i++)
                    {
                        health[i] = Rest.Heal(health[i], maxHealth[i]);
                    }

                    CampReport.AddParty(report, names, health, maxHealth);
                    report.AppendLine(CampReport.PartyHealth(health, maxHealth));
                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        static class CampReport
                        {
                            const int BadlyHurtPercent = 30;

                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }

                            public static void AddParty(StringBuilder report, string[] names, int[] health, int[] maxHealth)
                            {
                                for (int i = 0; i < names.Length; i++)
                                {
                                    report.AppendLine(StateLine(names[i], health[i], maxHealth[i]));
                                }
                            }

                            public static string PartyHealth(int[] health, int[] maxHealth)
                            {
                                int total = 0;
                                int maxTotal = 0;

                                for (int i = 0; i < health.Length; i++)
                                {
                                    total += health[i];
                                    maxTotal += maxHealth[i];
                                }

                                return $"Party health: {total}/{maxTotal}";
                            }
                        }

                        static class Rest
                        {
                            const int HealPerRest = 25;

                            public static int Heal(int health, int maxHealth) => Math.Min(health + HealPerRest, maxHealth);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: doc comments",
                Prompt = """
                    Give every class, constant and method in the namespace a doc comment: a summary for each, a param tag for every parameter, and a returns tag for every method that returns a value. AddParty is void, so it has no returns tag. The output doesn't change:

                    ```text
                    == CAMP AT DUSK ==
                    Ayla: 54/90 HP
                    Bram: 30/120 HP (badly hurt)
                    Wren: 12/60 HP (badly hurt)
                    The party rests by the fire.
                    Ayla: 79/90 HP
                    Bram: 55/120 HP
                    Wren: 37/60 HP
                    Party health: 171/270
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");
                    CampReport.AddParty(report, names, health, maxHealth);

                    report.AppendLine("The party rests by the fire.");
                    for (int i = 0; i < health.Length; i++)
                    {
                        health[i] = Rest.Heal(health[i], maxHealth[i]);
                    }

                    CampReport.AddParty(report, names, health, maxHealth);
                    report.AppendLine(CampReport.PartyHealth(health, maxHealth));
                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        static class CampReport
                        {
                            const int BadlyHurtPercent = 30;

                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }

                            public static void AddParty(StringBuilder report, string[] names, int[] health, int[] maxHealth)
                            {
                                for (int i = 0; i < names.Length; i++)
                                {
                                    report.AppendLine(StateLine(names[i], health[i], maxHealth[i]));
                                }
                            }

                            public static string PartyHealth(int[] health, int[] maxHealth)
                            {
                                int total = 0;
                                int maxTotal = 0;

                                for (int i = 0; i < health.Length; i++)
                                {
                                    total += health[i];
                                    maxTotal += maxHealth[i];
                                }

                                return $"Party health: {total}/{maxTotal}";
                            }
                        }

                        static class Rest
                        {
                            const int HealPerRest = 25;

                            public static int Heal(int health, int maxHealth) => Math.Min(health + HealPerRest, maxHealth);
                        }
                    }
                    """,
                ExpectedOutput = "== CAMP AT DUSK ==\nAyla: 54/90 HP\nBram: 30/120 HP (badly hurt)\nWren: 12/60 HP (badly hurt)\nThe party rests by the fire.\nAyla: 79/90 HP\nBram: 55/120 HP\nWren: 37/60 HP\nParty health: 171/270",
                MustContain = ["/// <summary>", "/// <param name=\"report\">", "/// <param name=\"maxHealth\">", "/// <returns>"],
                Hint = "Work down the namespace one member at a time. Each param tag's name must match its parameter exactly, and each summary says what the member is for.",
                Solution = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");
                    CampReport.AddParty(report, names, health, maxHealth);

                    report.AppendLine("The party rests by the fire.");
                    for (int i = 0; i < health.Length; i++)
                    {
                        health[i] = Rest.Heal(health[i], maxHealth[i]);
                    }

                    CampReport.AddParty(report, names, health, maxHealth);
                    report.AppendLine(CampReport.PartyHealth(health, maxHealth));
                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        /// <summary>The lines of the report the game prints when the party makes camp.</summary>
                        static class CampReport
                        {
                            /// <summary>Below this share of their health, as a percentage, a hero is badly hurt.</summary>
                            const int BadlyHurtPercent = 30;

                            /// <summary>Checks whether a hero is badly hurt.</summary>
                            /// <param name="health">The hero's health now.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>True when the hero has less than BadlyHurtPercent of their health.</returns>
                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            /// <summary>Builds one hero's line of the report.</summary>
                            /// <param name="name">The hero's name.</param>
                            /// <param name="health">The hero's health now.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>A line such as Bram: 30/120 HP (badly hurt).</returns>
                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }

                            /// <summary>Adds a line for every hero in the party to the report.</summary>
                            /// <param name="report">The report to add the lines to.</param>
                            /// <param name="names">The heroes' names.</param>
                            /// <param name="health">Each hero's health now, in the same order as the names.</param>
                            /// <param name="maxHealth">Each hero's health when unhurt, in the same order.</param>
                            public static void AddParty(StringBuilder report, string[] names, int[] health, int[] maxHealth)
                            {
                                for (int i = 0; i < names.Length; i++)
                                {
                                    report.AppendLine(StateLine(names[i], health[i], maxHealth[i]));
                                }
                            }

                            /// <summary>Adds up the whole party's health.</summary>
                            /// <param name="health">Each hero's health now.</param>
                            /// <param name="maxHealth">Each hero's health when unhurt.</param>
                            /// <returns>A line such as Party health: 171/270.</returns>
                            public static string PartyHealth(int[] health, int[] maxHealth)
                            {
                                int total = 0;
                                int maxTotal = 0;

                                for (int i = 0; i < health.Length; i++)
                                {
                                    total += health[i];
                                    maxTotal += maxHealth[i];
                                }

                                return $"Party health: {total}/{maxTotal}";
                            }
                        }

                        /// <summary>The rules for resting at camp.</summary>
                        static class Rest
                        {
                            /// <summary>How much health one rest gives back.</summary>
                            const int HealPerRest = 25;

                            /// <summary>Heals a hero by one rest, never above their full health.</summary>
                            /// <param name="health">The hero's health before resting.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>The hero's health after resting.</returns>
                            public static int Heal(int health, int maxHealth) => Math.Min(health + HealPerRest, maxHealth);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: a fourth hero",
                Prompt = """
                    Cole joins the party, with 70 of 80 health. In the messy program that would mean changing seven places. In yours, add him to the end of each array, and change nothing else:

                    ```text
                    == CAMP AT DUSK ==
                    Ayla: 54/90 HP
                    Bram: 30/120 HP (badly hurt)
                    Wren: 12/60 HP (badly hurt)
                    Cole: 70/80 HP
                    The party rests by the fire.
                    Ayla: 79/90 HP
                    Bram: 55/120 HP
                    Wren: 37/60 HP
                    Cole: 80/80 HP
                    Party health: 251/350
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");
                    CampReport.AddParty(report, names, health, maxHealth);

                    report.AppendLine("The party rests by the fire.");
                    for (int i = 0; i < health.Length; i++)
                    {
                        health[i] = Rest.Heal(health[i], maxHealth[i]);
                    }

                    CampReport.AddParty(report, names, health, maxHealth);
                    report.AppendLine(CampReport.PartyHealth(health, maxHealth));
                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        /// <summary>The lines of the report the game prints when the party makes camp.</summary>
                        static class CampReport
                        {
                            /// <summary>Below this share of their health, as a percentage, a hero is badly hurt.</summary>
                            const int BadlyHurtPercent = 30;

                            /// <summary>Checks whether a hero is badly hurt.</summary>
                            /// <param name="health">The hero's health now.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>True when the hero has less than BadlyHurtPercent of their health.</returns>
                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            /// <summary>Builds one hero's line of the report.</summary>
                            /// <param name="name">The hero's name.</param>
                            /// <param name="health">The hero's health now.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>A line such as Bram: 30/120 HP (badly hurt).</returns>
                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }

                            /// <summary>Adds a line for every hero in the party to the report.</summary>
                            /// <param name="report">The report to add the lines to.</param>
                            /// <param name="names">The heroes' names.</param>
                            /// <param name="health">Each hero's health now, in the same order as the names.</param>
                            /// <param name="maxHealth">Each hero's health when unhurt, in the same order.</param>
                            public static void AddParty(StringBuilder report, string[] names, int[] health, int[] maxHealth)
                            {
                                for (int i = 0; i < names.Length; i++)
                                {
                                    report.AppendLine(StateLine(names[i], health[i], maxHealth[i]));
                                }
                            }

                            /// <summary>Adds up the whole party's health.</summary>
                            /// <param name="health">Each hero's health now.</param>
                            /// <param name="maxHealth">Each hero's health when unhurt.</param>
                            /// <returns>A line such as Party health: 171/270.</returns>
                            public static string PartyHealth(int[] health, int[] maxHealth)
                            {
                                int total = 0;
                                int maxTotal = 0;

                                for (int i = 0; i < health.Length; i++)
                                {
                                    total += health[i];
                                    maxTotal += maxHealth[i];
                                }

                                return $"Party health: {total}/{maxTotal}";
                            }
                        }

                        /// <summary>The rules for resting at camp.</summary>
                        static class Rest
                        {
                            /// <summary>How much health one rest gives back.</summary>
                            const int HealPerRest = 25;

                            /// <summary>Heals a hero by one rest, never above their full health.</summary>
                            /// <param name="health">The hero's health before resting.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>The hero's health after resting.</returns>
                            public static int Heal(int health, int maxHealth) => Math.Min(health + HealPerRest, maxHealth);
                        }
                    }
                    """,
                ExpectedOutput = "== CAMP AT DUSK ==\nAyla: 54/90 HP\nBram: 30/120 HP (badly hurt)\nWren: 12/60 HP (badly hurt)\nCole: 70/80 HP\nThe party rests by the fire.\nAyla: 79/90 HP\nBram: 55/120 HP\nWren: 37/60 HP\nCole: 80/80 HP\nParty health: 251/350",
                MustNotContain = ["< 3;", "< 4;"],
                Hint = "\"Cole\" goes on the end of names, 70 on the end of health and 80 on the end of maxHealth. Every loop already uses Length.",
                Solution = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren", "Cole"];
                    int[] health = [54, 30, 12, 70];
                    int[] maxHealth = [90, 120, 60, 80];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");
                    CampReport.AddParty(report, names, health, maxHealth);

                    report.AppendLine("The party rests by the fire.");
                    for (int i = 0; i < health.Length; i++)
                    {
                        health[i] = Rest.Heal(health[i], maxHealth[i]);
                    }

                    CampReport.AddParty(report, names, health, maxHealth);
                    report.AppendLine(CampReport.PartyHealth(health, maxHealth));
                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        /// <summary>The lines of the report the game prints when the party makes camp.</summary>
                        static class CampReport
                        {
                            /// <summary>Below this share of their health, as a percentage, a hero is badly hurt.</summary>
                            const int BadlyHurtPercent = 30;

                            /// <summary>Checks whether a hero is badly hurt.</summary>
                            /// <param name="health">The hero's health now.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>True when the hero has less than BadlyHurtPercent of their health.</returns>
                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            /// <summary>Builds one hero's line of the report.</summary>
                            /// <param name="name">The hero's name.</param>
                            /// <param name="health">The hero's health now.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>A line such as Bram: 30/120 HP (badly hurt).</returns>
                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }

                            /// <summary>Adds a line for every hero in the party to the report.</summary>
                            /// <param name="report">The report to add the lines to.</param>
                            /// <param name="names">The heroes' names.</param>
                            /// <param name="health">Each hero's health now, in the same order as the names.</param>
                            /// <param name="maxHealth">Each hero's health when unhurt, in the same order.</param>
                            public static void AddParty(StringBuilder report, string[] names, int[] health, int[] maxHealth)
                            {
                                for (int i = 0; i < names.Length; i++)
                                {
                                    report.AppendLine(StateLine(names[i], health[i], maxHealth[i]));
                                }
                            }

                            /// <summary>Adds up the whole party's health.</summary>
                            /// <param name="health">Each hero's health now.</param>
                            /// <param name="maxHealth">Each hero's health when unhurt.</param>
                            /// <returns>A line such as Party health: 171/270.</returns>
                            public static string PartyHealth(int[] health, int[] maxHealth)
                            {
                                int total = 0;
                                int maxTotal = 0;

                                for (int i = 0; i < health.Length; i++)
                                {
                                    total += health[i];
                                    maxTotal += maxHealth[i];
                                }

                                return $"Party health: {total}/{maxTotal}";
                            }
                        }

                        /// <summary>The rules for resting at camp.</summary>
                        static class Rest
                        {
                            /// <summary>How much health one rest gives back.</summary>
                            const int HealPerRest = 25;

                            /// <summary>Heals a hero by one rest, never above their full health.</summary>
                            /// <param name="health">The hero's health before resting.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>The hero's health after resting.</returns>
                            public static int Heal(int health, int maxHealth) => Math.Min(health + HealPerRest, maxHealth);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.18.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the first watch",
                Prompt = """
                    Finish the camp report. Add a documented method `public static string FirstWatch(string[] names, int[] health)` to CampReport: it gives back the name of the hero with the most health, or the first of them if there's a tie. After the party's health, append who keeps the first watch:

                    ```text
                    == CAMP AT DUSK ==
                    Ayla: 54/90 HP
                    Bram: 30/120 HP (badly hurt)
                    Wren: 12/60 HP (badly hurt)
                    Cole: 70/80 HP
                    The party rests by the fire.
                    Ayla: 79/90 HP
                    Bram: 55/120 HP
                    Wren: 37/60 HP
                    Cole: 80/80 HP
                    Party health: 251/350
                    Cole keeps the first watch.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren", "Cole"];
                    int[] health = [54, 30, 12, 70];
                    int[] maxHealth = [90, 120, 60, 80];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");
                    CampReport.AddParty(report, names, health, maxHealth);

                    report.AppendLine("The party rests by the fire.");
                    for (int i = 0; i < health.Length; i++)
                    {
                        health[i] = Rest.Heal(health[i], maxHealth[i]);
                    }

                    CampReport.AddParty(report, names, health, maxHealth);
                    report.AppendLine(CampReport.PartyHealth(health, maxHealth));
                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        /// <summary>The lines of the report the game prints when the party makes camp.</summary>
                        static class CampReport
                        {
                            /// <summary>Below this share of their health, as a percentage, a hero is badly hurt.</summary>
                            const int BadlyHurtPercent = 30;

                            /// <summary>Checks whether a hero is badly hurt.</summary>
                            /// <param name="health">The hero's health now.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>True when the hero has less than BadlyHurtPercent of their health.</returns>
                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            /// <summary>Builds one hero's line of the report.</summary>
                            /// <param name="name">The hero's name.</param>
                            /// <param name="health">The hero's health now.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>A line such as Bram: 30/120 HP (badly hurt).</returns>
                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }

                            /// <summary>Adds a line for every hero in the party to the report.</summary>
                            /// <param name="report">The report to add the lines to.</param>
                            /// <param name="names">The heroes' names.</param>
                            /// <param name="health">Each hero's health now, in the same order as the names.</param>
                            /// <param name="maxHealth">Each hero's health when unhurt, in the same order.</param>
                            public static void AddParty(StringBuilder report, string[] names, int[] health, int[] maxHealth)
                            {
                                for (int i = 0; i < names.Length; i++)
                                {
                                    report.AppendLine(StateLine(names[i], health[i], maxHealth[i]));
                                }
                            }

                            /// <summary>Adds up the whole party's health.</summary>
                            /// <param name="health">Each hero's health now.</param>
                            /// <param name="maxHealth">Each hero's health when unhurt.</param>
                            /// <returns>A line such as Party health: 171/270.</returns>
                            public static string PartyHealth(int[] health, int[] maxHealth)
                            {
                                int total = 0;
                                int maxTotal = 0;

                                for (int i = 0; i < health.Length; i++)
                                {
                                    total += health[i];
                                    maxTotal += maxHealth[i];
                                }

                                return $"Party health: {total}/{maxTotal}";
                            }
                        }

                        /// <summary>The rules for resting at camp.</summary>
                        static class Rest
                        {
                            /// <summary>How much health one rest gives back.</summary>
                            const int HealPerRest = 25;

                            /// <summary>Heals a hero by one rest, never above their full health.</summary>
                            /// <param name="health">The hero's health before resting.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>The hero's health after resting.</returns>
                            public static int Heal(int health, int maxHealth) => Math.Min(health + HealPerRest, maxHealth);
                        }
                    }
                    """,
                ExpectedOutput = "== CAMP AT DUSK ==\nAyla: 54/90 HP\nBram: 30/120 HP (badly hurt)\nWren: 12/60 HP (badly hurt)\nCole: 70/80 HP\nThe party rests by the fire.\nAyla: 79/90 HP\nBram: 55/120 HP\nWren: 37/60 HP\nCole: 80/80 HP\nParty health: 251/350\nCole keeps the first watch.",
                MustContain = ["FirstWatch(string[] names, int[] health)", "/// <param name=\"names\">"],
                MustNotContain = ["\"Cole keeps"],
                Hint = "Keep the index of the best hero so far, starting at 0. Loop from 1, and move it on only when a hero has more health, so the first one wins a tie.",
                Solution = """
                    // Emberfall: the camp report, tidied
                    using System.Text;
                    using Emberfall.Camp;

                    string[] names = ["Ayla", "Bram", "Wren", "Cole"];
                    int[] health = [54, 30, 12, 70];
                    int[] maxHealth = [90, 120, 60, 80];

                    var report = new StringBuilder();
                    report.AppendLine("== CAMP AT DUSK ==");
                    CampReport.AddParty(report, names, health, maxHealth);

                    report.AppendLine("The party rests by the fire.");
                    for (int i = 0; i < health.Length; i++)
                    {
                        health[i] = Rest.Heal(health[i], maxHealth[i]);
                    }

                    CampReport.AddParty(report, names, health, maxHealth);
                    report.AppendLine(CampReport.PartyHealth(health, maxHealth));
                    report.AppendLine($"{CampReport.FirstWatch(names, health)} keeps the first watch.");
                    Console.Write(report.ToString());

                    namespace Emberfall.Camp
                    {
                        /// <summary>The lines of the report the game prints when the party makes camp.</summary>
                        static class CampReport
                        {
                            /// <summary>Below this share of their health, as a percentage, a hero is badly hurt.</summary>
                            const int BadlyHurtPercent = 30;

                            /// <summary>Checks whether a hero is badly hurt.</summary>
                            /// <param name="health">The hero's health now.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>True when the hero has less than BadlyHurtPercent of their health.</returns>
                            public static bool IsBadlyHurt(int health, int maxHealth) => health * 100 / maxHealth < BadlyHurtPercent;

                            /// <summary>Builds one hero's line of the report.</summary>
                            /// <param name="name">The hero's name.</param>
                            /// <param name="health">The hero's health now.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>A line such as Bram: 30/120 HP (badly hurt).</returns>
                            public static string StateLine(string name, int health, int maxHealth)
                            {
                                string note = IsBadlyHurt(health, maxHealth) ? " (badly hurt)" : "";
                                return $"{name}: {health}/{maxHealth} HP{note}";
                            }

                            /// <summary>Adds a line for every hero in the party to the report.</summary>
                            /// <param name="report">The report to add the lines to.</param>
                            /// <param name="names">The heroes' names.</param>
                            /// <param name="health">Each hero's health now, in the same order as the names.</param>
                            /// <param name="maxHealth">Each hero's health when unhurt, in the same order.</param>
                            public static void AddParty(StringBuilder report, string[] names, int[] health, int[] maxHealth)
                            {
                                for (int i = 0; i < names.Length; i++)
                                {
                                    report.AppendLine(StateLine(names[i], health[i], maxHealth[i]));
                                }
                            }

                            /// <summary>Adds up the whole party's health.</summary>
                            /// <param name="health">Each hero's health now.</param>
                            /// <param name="maxHealth">Each hero's health when unhurt.</param>
                            /// <returns>A line such as Party health: 171/270.</returns>
                            public static string PartyHealth(int[] health, int[] maxHealth)
                            {
                                int total = 0;
                                int maxTotal = 0;

                                for (int i = 0; i < health.Length; i++)
                                {
                                    total += health[i];
                                    maxTotal += maxHealth[i];
                                }

                                return $"Party health: {total}/{maxTotal}";
                            }

                            /// <summary>Chooses who keeps the first watch: the hero with the most health.</summary>
                            /// <param name="names">The heroes' names.</param>
                            /// <param name="health">Each hero's health now, in the same order as the names.</param>
                            /// <returns>The name of the hero with the most health, or the first of them on a tie.</returns>
                            public static string FirstWatch(string[] names, int[] health)
                            {
                                int best = 0;

                                for (int i = 1; i < health.Length; i++)
                                {
                                    if (health[i] > health[best])
                                    {
                                        best = i;
                                    }
                                }

                                return names[best];
                            }
                        }

                        /// <summary>The rules for resting at camp.</summary>
                        static class Rest
                        {
                            /// <summary>How much health one rest gives back.</summary>
                            const int HealPerRest = 25;

                            /// <summary>Heals a hero by one rest, never above their full health.</summary>
                            /// <param name="health">The hero's health before resting.</param>
                            /// <param name="maxHealth">The hero's health when unhurt.</param>
                            /// <returns>The hero's health after resting.</returns>
                            public static int Heal(int health, int maxHealth) => Math.Min(health + HealPerRest, maxHealth);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.18.9.d1",
                Prompt = """
                    Someone tidied the messy program's `heal(a, b)` into this Heal method, and the output changed: it now prints `90/90`, `120/120` and `60/60`. The original added 25 but never went above the maximum. Fix Heal so the program prints:

                    ```text
                    79/90
                    55/120
                    37/60
                    ```
                    """,
                BrokenCode = """
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    for (int i = 0; i < health.Length; i++)
                    {
                        health[i] = Rest.Heal(health[i], maxHealth[i]);
                        Console.WriteLine($"{health[i]}/{maxHealth[i]}");
                    }

                    static class Rest
                    {
                        const int HealPerRest = 25;

                        public static int Heal(int health, int maxHealth) => Math.Max(health + HealPerRest, maxHealth);
                    }
                    """,
                ExpectedOutput = "79/90\n55/120\n37/60",
                Hint = "Never going above a limit means taking the smaller of the two values, not the larger.",
                Solution = """
                    int[] health = [54, 30, 12];
                    int[] maxHealth = [90, 120, 60];

                    for (int i = 0; i < health.Length; i++)
                    {
                        health[i] = Rest.Heal(health[i], maxHealth[i]);
                        Console.WriteLine($"{health[i]}/{maxHealth[i]}");
                    }

                    static class Rest
                    {
                        const int HealPerRest = 25;

                        public static int Heal(int health, int maxHealth) => Math.Min(health + HealPerRest, maxHealth);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What must tidying a program never change?",
                null,
                ["What the program does: its output", "The names", "The layout", "The number of lines"],
                0,
                "Tidying changes how a program is written, not what it does. Run it after each step and compare the output with the original's."),
            new QuizQuestion(
                "Why is a fourth hero one change per array in the tidy version, but seven changes in the messy one?",
                null,
                ["The tidy loops use the arrays' Length instead of a 3 written in each loop", "The tidy version has doc comments", "The tidy version uses a namespace", "The messy version has no arrays"],
                0,
                "Every loop in the tidy version asks the array how long it is, so a longer array is all it takes."),
            new QuizQuestion(
                "Why give the 25 a name, HealPerRest?",
                null,
                ["The name says what the number means, and changing it means changing one line", "Constants make programs faster", "C# doesn't allow numbers in methods", "So Tidy my code can find it"],
                0,
                "A bare 25 is a mystery to the next reader. A named constant explains itself and lives in one place."),
            new QuizQuestion(
                "Which tool changes a name and every use of it at once?",
                null,
                ["Rename everywhere", "Tidy my code", "The ⓘ key", "Run"],
                0,
                "Rename everywhere finds every use of the name, so none is missed. Tidy my code only changes the layout."),
            new QuizQuestion(
                "How do you check that a tidying step worked?",
                null,
                ["Run it and compare its output with the original's, line by line", "Count the lines of code", "Check there are no comments left", "See whether it compiles: that's enough"],
                0,
                "Code that compiles can still do the wrong thing. The same output as before is the check that tidying didn't change what it does."),
        ],
        RecapCards =
        [
            new RecapCard("1.18.9.c1", "What's the golden rule of tidying a program?", "Change how it's written, not what it does. Run it after each small step and compare the output with the original's."),
            new RecapCard("1.18.9.c2", "Name four signs of a messy program.", "Names that say nothing, the same code written twice, numbers with no names, and several statements crammed onto one line."),
            new RecapCard("1.18.9.c3", "Why tidy before adding something new?", "Tidy code is easy to change: in the camp report, a fourth hero was one entry per array, not seven changes."),
        ],
    };
}
