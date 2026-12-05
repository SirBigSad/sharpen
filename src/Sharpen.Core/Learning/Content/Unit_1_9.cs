namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.9, Working with text: strings as rows of characters, tidying, searching, cutting, splitting, replacing and
/// comparing them, checking single characters, special characters and the other ways to write strings, lining text up,
/// and building long text with a StringBuilder, ending with a command reader. Each lesson adds one tool for text and the
/// practice keeps the earlier ones in use.
/// </summary>
internal static class Unit_1_9
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        TextIsMadeOfCharacters(),
        UpperLowerAndTrimming(),
        FindingText(),
        TakingPartOfAString(),
        SplittingAndJoining(),
        ReplacingText(),
        ComparingTextProperly(),
        CheckingCharacters(),
        EscapeSequences(),
        VerbatimAndRawStrings(),
        PaddingAndAlignment(),
        BuildingLongText(),
        ProjectACommandReader(),
    ];

    private static LessonContent TextIsMadeOfCharacters() => new()
    {
        LessonId = "1.9.1",
        Concept = """
            Every string you've written is a row of **characters**. A character is one letter, digit, space or symbol: `"Ayla"` is four characters, A, y, l and a, in that order. C# also has a type for one character on its own: **char**, short for character.

            Why would you want just one? Games often look at text a character at a time. A row of a dungeon map, `"#..#"`, is walls and floor, one character each. A key the player presses, `n`, might mean north. The first character of a name makes an initial for a guest book.

            Think of a string as beads on a thread. Each bead is one character, and the thread keeps them in order.

            **A char on its own:**

            ```
            char rune = 'K';
            Console.WriteLine(rune);
            ```

            ```text
            K
            ```

            - `char` is the type, like int or string.
            - `'K'` is a char value. It goes in single quotes, with exactly one character between them.
            - WriteLine prints it like any other value.

            **The characters inside a string.** A string's characters are numbered from 0, like an array's elements, and you read one the same way, with square brackets:

            ```
            string name = "Ayla";
            char first = name[0];
            Console.WriteLine(first);
            Console.WriteLine(name.Length);
            ```

            ```text
            A
            4
            ```

            `name[0]` is the character at index 0, the first one. It's a char, so it goes in a char variable. `Length`, from lesson 1.8.3, gives the number of characters: 4.

            **The rules:**

            1. Single quotes make a char: always exactly one character. Double quotes make a string, which can hold any number of characters, even none.
            2. The first character of a string is at index 0, and the last is at index `Length - 1`.
            3. Spaces and punctuation are characters too: `"Ember Road".Length` is 10.
            4. You can read a string's characters, but you can't change them.
            5. A for loop or a foreach loop goes through a string one character at a time, just as it goes through an array.

            **Common mistakes:**

            - More than one character in single quotes: `'no'` is **CS1012**, `Too many characters in character literal`. Text goes in double quotes.
            - Nothing in single quotes: `''` is **CS1011**, `Empty character literal`.
            - A char in a string variable: `string first = name[0];` is **CS0029**, `Cannot implicitly convert type 'char' to 'string'`. Make the variable a char. (`char c = "A";` is CS0029 too, the other way round.)
            - Changing a character: `name[0] = 'E';` is **CS0200**, `Property or indexer 'string.this[int]' cannot be assigned to -- it is read only`. Lesson 1.9.6 explains why.
            - An index past the end, such as `name[4]` when `name` is `"Ayla"`, isn't caught by the compiler. The program crashes when it gets there, with the exception `Index was outside the bounds of the array.`
            - Joining chars with `+`: `'A' + 'B'` isn't `AB`. The computer stores each character as a number (A is 65 and B is 66), and `+` adds the numbers, giving 131. To join characters, put them in a string: `$"{first}{last}"`.
            """,
        UnderTheHood = """
            Underneath, the computer stores every character as a number: `A` is 65, `B` is 66, `a` is 97 and a space is 32. A char is that number with a label that says "show me as a character". WriteLine reads the label and prints the character. Lesson 1.11.7 looks at these numbers properly, and at how they cover every language.

            That's why `'A' + 'B'` gives 131. `+` only joins text when one side is a string; with two chars, it adds their numbers. `$"{a}{b}"`, or `"" + a + b`, makes a string first, so the characters are joined instead.

            A string keeps its characters side by side in memory, with its length stored alongside them. So `Length` is ready straight away, without counting, and `name[2]` jumps straight to the third character without looking at the first two.

            A char always holds exactly one character, so there's no such thing as an empty char. A string can be empty: `""` is a string with a Length of 0, and it has no index 0 at all.
            """,
        Examples =
        [
            new WorkedExample(
                "One character, then the first of a name",
                """
                char key = 'n';
                Console.WriteLine($"You pressed {key}.");

                string hero = "Wren";
                char initial = hero[0];
                Console.WriteLine($"{hero} signs the guest book: {initial}.");
                Console.WriteLine($"{hero} has {hero.Length} letters.");
                """,
                """
                This prints `You pressed n.`, then `Wren signs the guest book: W.` and `Wren has 4 letters.`

                Line 1 makes a char variable and puts `'n'` in it, in single quotes. Line 5 reads the character at index 0 of `hero`, which is `W`, into another char variable. Both go into `$"..."` strings like any other value. The last line uses `Length` to count the characters in `hero`.

                **Try this:** print the last letter too, with `hero[hero.Length - 1]`. For `Wren` that's index 3, the `n`.
                """),
            new WorkedExample(
                "One character at a time",
                """
                string word = "EMBER";
                for (int i = 0; i < word.Length; i++)
                {
                    Console.WriteLine($"{i}: {word[i]}");
                }
                """,
                """
                This prints five lines, `0: E`, `1: M`, `2: B`, `3: E` and `4: R`: each index, then the character at it.

                It's the for loop from unit 1.5, counting from 0 while `i` is less than `word.Length`. `EMBER` has 5 characters, so `i` runs from 0 to 4, exactly the indexes that exist. `word[i]` reads the character at index `i`.

                **Try this:** change `word` to `"ASH"`. The loop runs 3 times instead, because Length is now 3, and nothing else needs changing.
                """),
            new WorkedExample(
                "Walls and floor",
                """
                string corridor = "#..#...#";
                int walls = 0;
                foreach (char tile in corridor)
                {
                    if (tile == '#')
                    {
                        walls++;
                    }
                }
                Console.WriteLine($"The corridor is {corridor.Length} tiles long, with {walls} walls.");
                """,
                """
                This prints `The corridor is 8 tiles long, with 3 walls.`

                The string is one row of a dungeon map: `#` is a wall and `.` is floor. The foreach loop hands over its characters one at a time, as a char called `tile`. The if compares each one with `'#'`, using `==` just as you would with numbers, and counts the walls.

                **Try this:** count the floor tiles as well, in a second counter, by comparing with `'.'`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string hero = "Bram";
                Console.WriteLine(hero[1]);
                """,
                "What does this print?",
                ["r", "B", "a", "Bram"],
                0,
                "Indexes start at 0: B is at index 0, r at index 1, a at 2 and m at 3."),
            new PredictQuestion(
                """
                string road = "Ember Road";
                Console.WriteLine(road.Length);
                """,
                "What does this print?",
                ["10", "9", "2", "8"],
                0,
                "Ember has 5 characters and Road has 4, and the space between them is a character too: 10."),
            new PredictQuestion(
                """
                string word = "ash";
                for (int i = word.Length - 1; i >= 0; i--)
                {
                    Console.Write(word[i]);
                }
                Console.WriteLine();
                """,
                "What does this print?",
                ["hsa", "ash", "has", "sh"],
                0,
                "The loop starts at the last index, 2, and counts down to 0, so the characters come out backwards: h, s, a."),
            new PredictQuestion(
                """
                char first = 'A';
                char second = 'B';
                Console.WriteLine(first + second);
                """,
                "What does this print?",
                ["131", "AB", "A B", "An error"],
                0,
                "Each char is stored as a number, A as 65 and B as 66, and + adds them. To join them as text, use $\"{first}{second}\"."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.1.e1",
                Tier = ExerciseTier.Core,
                Title = "An initial",
                Prompt = """
                    Write a program with a string variable `name` that holds `Wren`. Use square brackets to read its first character, and print:

                    ```text
                    Initial: W
                    ```
                    """,
                ExpectedOutput = "Initial: W",
                MustContain = ["[0]"],
                MustNotContain = ["Initial: W"],
                Hint = "name[0] is the character at index 0. Put it in a $\"...\" string: {name[0]}.",
                Solution = """
                    string name = "Wren";
                    Console.WriteLine($"Initial: {name[0]}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A char of your own",
                Prompt = """
                    The key for north is `n`. Write a program that keeps it in a char variable called `key`, and prints:

                    ```text
                    Press n to go north.
                    ```
                    """,
                ExpectedOutput = "Press n to go north.",
                MustContain = ["char key", "'n'"],
                MustNotContain = ["Press n"],
                Hint = "A char value goes in single quotes. Then put the variable in a $\"...\" string, like any other value.",
                Solution = """
                    char key = 'n';
                    Console.WriteLine($"Press {key} to go north.");
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e3",
                Tier = ExerciseTier.Core,
                Title = "The last letter",
                Prompt = """
                    This program prints the first letter of the town's name. Change it to print the last letter, using `Length`, so it would work for any name:

                    ```text
                    Last letter: k
                    ```
                    """,
                StarterCode = """
                    string town = "Thornwick";
                    Console.WriteLine($"Last letter: {town[0]}");
                    """,
                ExpectedOutput = "Last letter: k",
                MustContain = ["Length - 1"],
                Hint = "The last character is at index Length - 1, because counting starts at 0.",
                Solution = """
                    string town = "Thornwick";
                    Console.WriteLine($"Last letter: {town[town.Length - 1]}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Name the hero",
                Prompt = """
                    Write a program that asks `What is your hero called?`, reads the answer, and prints how many characters it has and which character it starts with. The check types `Isolde`, so the output should be:

                    ```text
                    What is your hero called?
                    Isolde has 6 letters and starts with I.
                    ```
                    """,
                ExpectedOutput = "What is your hero called?\nIsolde has 6 letters and starts with I.",
                Input = ["Isolde"],
                MustContain = [".Length", "[0]"],
                Hint = "Read the name with Console.ReadLine() ?? \"\", then use {hero.Length} and {hero[0]} in one $\"...\" string.",
                Solution = """
                    Console.WriteLine("What is your hero called?");
                    string hero = Console.ReadLine() ?? "";
                    Console.WriteLine($"{hero} has {hero.Length} letters and starts with {hero[0]}.");
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: spell it out",
                Prompt = """
                    Without looking back, write a program with a string variable holding `WOLF`, and use a foreach loop to print its characters on one line, with a space after each:

                    ```text
                    W O L F
                    ```
                    """,
                ExpectedOutput = "W O L F",
                MustContain = ["foreach ("],
                MustNotContain = ["W O L F"],
                Hint = "foreach (char letter in word) hands you each character. Write it with Console.Write, followed by a space, and finish the line with Console.WriteLine() after the loop.",
                Solution = """
                    string word = "WOLF";
                    foreach (char letter in word)
                    {
                        Console.Write($"{letter} ");
                    }
                    Console.WriteLine();
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Count the letter",
                Prompt = """
                    Write a program that counts how many times the letter `o` appears in `Whisperwood`, with a loop, and prints:

                    ```text
                    The letter o appears 2 times in Whisperwood.
                    ```
                    """,
                ExpectedOutput = "The letter o appears 2 times in Whisperwood.",
                MustContain = ["'o'"],
                MustNotContain = ["2 times"],
                Hint = "Start a counter at 0, loop over the characters, and add 1 whenever one of them == 'o'.",
                Solution = """
                    string town = "Whisperwood";
                    int count = 0;
                    foreach (char letter in town)
                    {
                        if (letter == 'o')
                        {
                            count++;
                        }
                    }
                    Console.WriteLine($"The letter o appears {count} times in {town}.");
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The witch's mirror",
                Prompt = """
                    The mirror in the witch's hut shows words backwards. This program prints the word forwards, one character at a time. Change the loop so it starts at the last character and counts down, printing:

                    ```text
                    rebme
                    ```
                    """,
                StarterCode = """
                    string word = "ember";
                    for (int i = 0; i < word.Length; i++)
                    {
                        Console.Write(word[i]);
                    }
                    Console.WriteLine();
                    """,
                ExpectedOutput = "rebme",
                MustContain = ["word.Length - 1"],
                MustNotContain = ["rebme"],
                Hint = "Start i at word.Length - 1, keep going while i >= 0, and use i-- to count down.",
                Solution = """
                    string word = "ember";
                    for (int i = word.Length - 1; i >= 0; i--)
                    {
                        Console.Write(word[i]);
                    }
                    Console.WriteLine();
                    """,
            },
            new Exercise
            {
                Id = "1.9.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Walls in the corridor",
                Prompt = """
                    A corridor on a dungeon map is the string `#..#.##.`, where each `#` is a wall and each `.` is floor. Write a program that prints the index of every wall, then how many walls there are out of how many tiles:

                    ```text
                    Wall at 0
                    Wall at 3
                    Wall at 5
                    Wall at 6
                    4 walls in 8 tiles
                    ```
                    """,
                ExpectedOutput = "Wall at 0\nWall at 3\nWall at 5\nWall at 6\n4 walls in 8 tiles",
                MustContain = ["'#'", ".Length"],
                MustNotContain = ["Wall at 0"],
                Hint = "You need each wall's index, so use a for loop over the indexes rather than foreach. Check corridor[i] == '#', and count the walls as you go.",
                Solution = """
                    string corridor = "#..#.##.";
                    int walls = 0;
                    for (int i = 0; i < corridor.Length; i++)
                    {
                        if (corridor[i] == '#')
                        {
                            Console.WriteLine($"Wall at {i}");
                            walls++;
                        }
                    }
                    Console.WriteLine($"{walls} walls in {corridor.Length} tiles");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.1.d1",
                Prompt = """
                    The compiler reports **CS0029**, `Cannot implicitly convert type 'char' to 'string'`, on line 2. Fix it so the program prints:

                    ```text
                    First rune: K
                    ```
                    """,
                BrokenCode = """
                    string word = "Kestrel";
                    string first = word[0];
                    Console.WriteLine($"First rune: {first}");
                    """,
                ExpectedOutput = "First rune: K",
                Hint = "word[0] is one character, a char. What type should the variable that keeps it be?",
                Solution = """
                    string word = "Kestrel";
                    char first = word[0];
                    Console.WriteLine($"First rune: {first}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.1.d2",
                Prompt = """
                    This program should print the last letter of the name, but it crashes with the exception `Index was outside the bounds of the array.` Fix it so it prints:

                    ```text
                    Last letter: n
                    ```
                    """,
                BrokenCode = """
                    string name = "Bryn";
                    Console.WriteLine($"Last letter: {name[name.Length]}");
                    """,
                ExpectedOutput = "Last letter: n",
                Hint = "Bryn has 4 characters, at indexes 0 to 3. Is there an index 4?",
                Solution = """
                    string name = "Bryn";
                    Console.WriteLine($"Last letter: {name[name.Length - 1]}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a char?",
                null,
                ["A single character, written in single quotes, like 'A'", "A piece of text of any length, in double quotes", "A whole number", "The first word of a string"],
                0,
                "char is C#'s type for one character. A string can hold many characters; a char always holds exactly one."),
            new QuizQuestion(
                "What does this print?",
                "string town = \"Ashvale\";\nConsole.WriteLine(town[2]);",
                ["h", "s", "A", "v"],
                0,
                "A is at index 0, s at 1 and h at 2."),
            new QuizQuestion(
                "Which line gets error CS1012, Too many characters in character literal?",
                null,
                ["char key = 'no';", "char key = 'n';", "string key = \"no\";", "string key = \"n\";"],
                0,
                "Single quotes hold exactly one character. For more than one, use a string, in double quotes."),
            new QuizQuestion(
                "A string holds 7 characters. What's the index of its last one?",
                null,
                ["6", "7", "1", "0"],
                0,
                "Counting starts at 0, so 7 characters are at indexes 0 to 6. The last index is always Length - 1."),
            new QuizQuestion(
                "Why does string first = name[0]; get an error?",
                null,
                ["name[0] is a char, and a char can't go straight into a string variable", "A string can't be read with square brackets", "Index 0 doesn't exist", "first is a keyword"],
                0,
                "Reading one character from a string gives a char. Keep it in a char variable: char first = name[0];."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.1.c1", "What is a char?", "C#'s type for one character, written in single quotes, like 'A'."),
            new RecapCard("1.9.1.c2", "How do you read the first and last characters of a string?", "name[0] for the first, and name[name.Length - 1] for the last."),
            new RecapCard("1.9.1.c3", "What's the difference between 'A' and \"A\"?", "'A' is a char: exactly one character. \"A\" is a string that happens to hold one character."),
            new RecapCard("1.9.1.c4", "What does 'A' + 'B' give?", "The number 131, because + adds the numbers the two chars are stored as. To join them, use $\"{a}{b}\"."),
        ],
    };

    private static LessonContent UpperLowerAndTrimming() => new()
    {
        LessonId = "1.9.2",
        Concept = """
            Players don't type neatly. They tap the space bar by accident, or leave Shift on, so `"  North "` arrives when your program is waiting for `north`, and `==` says they're different. Before you compare what someone typed, tidy it: take off the extra spaces, and put it all in one case.

            **Whitespace** is the name for characters you can't see: spaces, tabs (the wide gaps the Tab key makes) and line breaks. They're characters like any other, so `" north"` is 6 characters long, and it isn't `"north"`.

            **Trim cuts it off the ends.** `Trim()` gives back a copy of the text with the whitespace removed from the start and the end. Spaces in the middle stay where they are. It's like trimming a hedge: you cut the ragged edges, not the middle.

            ```
            string typed = "   north  ";
            string way = typed.Trim();
            Console.WriteLine($"[{way}]");
            ```

            ```text
            [north]
            ```

            The square brackets are only there so you can see exactly where the text starts and ends.

            **Two more trims.** `TrimStart()` only cleans the start, and `TrimEnd()` only the end. All three can also cut a character of your choice instead of whitespace: `"Help!!!".TrimEnd('!')` gives `"Help"`.

            **Tidy, then compare.** You met `ToLower()` and `ToUpper()` in lesson 1.4.9. Use them with Trim, one straight after the other:

            ```
            string command = typed.Trim().ToLower();
            ```

            This is **method chaining**: each method works on what the one before it gave back. Read it left to right. If `typed` is `"  North "`, then `typed.Trim()` gives `"North"`, and `.ToLower()` on that gives `"north"`.

            **The rules:**

            1. Trim, TrimStart and TrimEnd never change the original. Like ToUpper and ToLower, they give back a new string, so keep it in a variable.
            2. They only touch the ends. `" iron  sword "` trims to `"iron  sword"`, with both middle spaces still there.
            3. Tidy what the player typed once, as soon as you've read it, and use the tidy copy from then on.
            4. An answer that was only spaces is empty once it's trimmed, so `typed.Trim() == ""` spots it.

            **Common mistakes:**

            - `typed.Trim();` on a line of its own. It runs, but the trimmed copy isn't kept, so `typed` is as untidy as ever. Write `typed = typed.Trim();`, or keep the copy in a new variable.
            - Leaving out the brackets. `string way = typed.Trim;` is **CS0428**, as it is for ToLower: the method is named, but not used.
            - Comparing a lower-case copy with text that has capitals in it: `typed.Trim().ToLower() == "North"` is never true.
            """,
        UnderTheHood = """
            Trim looks at the first character. If it's whitespace, Trim moves on to the next one, and it stops at the first that isn't. Then it does the same from the other end. Whatever is between those two points is copied into a new string. If there was nothing to cut, Trim gives back the string you started with, since nothing has changed.

            Method chaining works because each of these methods gives back a string, and every string has the same methods. `typed.Trim().ToLower()` makes two new strings: a trimmed copy, then a lower-case copy of that. For a line someone typed, the cost is far too small to notice.

            Which characters count as whitespace? Spaces, tabs and line breaks, plus a few rarer ones, such as the extra-wide spaces used in printing. Lesson 1.9.8 shows how to ask whether any single character is whitespace.

            The order of the chain doesn't matter here: trimming then lowering gives the same text as lowering then trimming, because lowering doesn't change spaces and trimming doesn't change letters.
            """,
        Words =
        [
            new GlossaryWord("method chaining", "Using one method straight after another, as in typed.Trim().ToLower(), so each works on what the one before gave back."),
        ],
        Examples =
        [
            new WorkedExample(
                "Spaces at the ends",
                """
                string typed = "  Ayla   ";
                Console.WriteLine($"[{typed}] has {typed.Length} characters.");

                string name = typed.Trim();
                Console.WriteLine($"[{name}] has {name.Length} characters.");
                """,
                """
                This prints `[  Ayla   ] has 9 characters.` and then `[Ayla] has 4 characters.`

                The first line shows the text as it was typed: 2 spaces, Ayla, then 3 spaces. Trim gives back a copy without the spaces at either end, which goes into `name`. `typed` itself is unchanged.

                **Try this:** use `TrimStart()` instead of `Trim()`. The output becomes `[Ayla   ] has 7 characters.`, because only the start is cleaned.
                """),
            new WorkedExample(
                "Any way they type it",
                """
                Console.WriteLine("Which way? north or south");
                string typed = Console.ReadLine() ?? "";
                string way = typed.Trim().ToLower();

                if (way == "north")
                {
                    Console.WriteLine("You climb towards the watchtower.");
                }
                else if (way == "south")
                {
                    Console.WriteLine("You follow the river to the mill.");
                }
                else
                {
                    Console.WriteLine($"You can't go [{typed}].");
                }
                """,
                """
                Line 3 tidies the answer in one go, with method chaining: trim it, then lower it. Typing `north`, `  NORTH ` or `North  ` all reach the watchtower.

                The tidy copy is kept in `way`, and `typed` keeps what was really typed, so the last message can show it exactly as the player wrote it.

                The Run button on this page has nobody to type, so the answer is empty text and you'll see `You can't go [].` Run it in the editor to answer it yourself.

                **Try this:** in the editor, type `  south` with spaces in front. Then take `.Trim()` out of line 3 and type it again.
                """),
            new WorkedExample(
                "Cutting other characters",
                """
                string shout = "Help!!!";
                Console.WriteLine(shout.TrimEnd('!'));

                string banner = "~~~ Emberfall ~~~";
                Console.WriteLine($"[{banner.Trim('~')}]");
                Console.WriteLine($"[{banner.Trim('~').Trim()}]");
                """,
                """
                This prints `Help`, then `[ Emberfall ]` and `[Emberfall]`.

                `TrimEnd('!')` cuts every `!` off the end. `Trim('~')` cuts the tildes off both ends, and stops at the spaces, because a space isn't a `~`. Chaining a plain `Trim()` after it takes the spaces off too.

                **Try this:** change the banner to `"*** Emberfall ***"` and trim it with `'*'` instead.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string typed = "  yes ";
                Console.WriteLine(typed == "yes");
                Console.WriteLine(typed.Trim() == "yes");
                """,
                "What does this print?",
                ["False, then True", "True, then True", "False, then False", "True, then False"],
                0,
                "The spaces are characters, so \"  yes \" isn't \"yes\". Once they're trimmed off, the two match."),
            new PredictQuestion(
                """
                string item = "  iron   sword  ";
                Console.WriteLine($"[{item.Trim()}]");
                """,
                "What does this print?",
                ["[iron   sword]", "[iron sword]", "[ironsword]", "[  iron   sword  ]"],
                0,
                "Trim only cuts whitespace from the start and the end. The three spaces in the middle stay."),
            new PredictQuestion(
                """
                string name = "  Bram ";
                name.Trim();
                Console.WriteLine($"[{name}]");
                """,
                "What does this print?",
                ["[  Bram ]", "[Bram]", "[  Bram]", "[Bram ]"],
                0,
                "Trim gives back a new string, and line 2 doesn't keep it. name still holds the untidy text."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Trim the name",
                Prompt = """
                    Write a program with `string typed = "   Wren  ";` that trims the name and prints it between square brackets:

                    ```text
                    [Wren]
                    ```
                    """,
                ExpectedOutput = "[Wren]",
                MustContain = ["Trim()"],
                MustNotContain = ["[Wren]", "\"Wren\""],
                Hint = "Keep typed.Trim() in a new variable, then print it inside $\"[{...}]\".",
                Solution = """
                    string typed = "   Wren  ";
                    string name = typed.Trim();
                    Console.WriteLine($"[{name}]");
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Spaces round the password",
                Prompt = """
                    The password is `ember`, but this program turns away a player who types spaces round it. Trim the answer before comparing it. The check types `  ember  `, so the output should be:

                    ```text
                    Password?
                    The gate swings open.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Password?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer == "ember")
                    {
                        Console.WriteLine("The gate swings open.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
                ExpectedOutput = "Password?\nThe gate swings open.",
                Input = ["  ember  "],
                MustContain = ["Trim()"],
                Hint = "Compare answer.Trim() with \"ember\", instead of answer.",
                Solution = """
                    Console.WriteLine("Password?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer.Trim() == "ember")
                    {
                        Console.WriteLine("The gate swings open.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Tidy, then compare",
                Prompt = """
                    Write a program that asks `Will you take the quest?` and accepts `yes` however it's typed: with spaces round it, and in any case. Tidy the answer with `Trim()` and `ToLower()` chained together. `yes` prints `The innkeeper hands you a map.`, and anything else prints `The innkeeper shrugs.` The check types `  YES `, so the output should be:

                    ```text
                    Will you take the quest?
                    The innkeeper hands you a map.
                    ```
                    """,
                ExpectedOutput = "Will you take the quest?\nThe innkeeper hands you a map.",
                Input = ["  YES "],
                MustContain = ["Trim()", "ToLower()", "else"],
                Hint = "string tidy = answer.Trim().ToLower(); then compare tidy with \"yes\", all in lower case.",
                Solution = """
                    Console.WriteLine("Will you take the quest?");
                    string answer = Console.ReadLine() ?? "";
                    string tidy = answer.Trim().ToLower();

                    if (tidy == "yes")
                    {
                        Console.WriteLine("The innkeeper hands you a map.");
                    }
                    else
                    {
                        Console.WriteLine("The innkeeper shrugs.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Before and after",
                Prompt = """
                    Write a program with `string typed = "  Thornwick    ";` that prints its length before and after trimming:

                    ```text
                    Before: 15
                    After: 9
                    ```
                    """,
                ExpectedOutput = "Before: 15\nAfter: 9",
                MustContain = ["Trim()", ".Length"],
                MustNotContain = ["15"],
                Hint = "typed.Length counts every character, spaces included. typed.Trim().Length counts what's left after trimming.",
                Solution = """
                    string typed = "  Thornwick    ";
                    Console.WriteLine($"Before: {typed.Length}");
                    Console.WriteLine($"After: {typed.Trim().Length}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: north or south",
                Prompt = """
                    Without looking back, write a program that asks `Which way?`, tidies the answer with Trim and ToLower, and prints `You climb towards the watchtower.` for north, `You follow the river to the mill.` for south, and `You can't go that way.` for anything else. The check types ` South  `, so the output should be:

                    ```text
                    Which way?
                    You follow the river to the mill.
                    ```
                    """,
                ExpectedOutput = "Which way?\nYou follow the river to the mill.",
                Input = [" South  "],
                MustContain = ["Trim()", "ToLower()", "else if"],
                Hint = "Read the answer, keep a tidy copy with method chaining, then compare the copy with \"north\" and \"south\" in an if, else if, else chain.",
                Solution = """
                    Console.WriteLine("Which way?");
                    string typed = Console.ReadLine() ?? "";
                    string way = typed.Trim().ToLower();

                    if (way == "north")
                    {
                        Console.WriteLine("You climb towards the watchtower.");
                    }
                    else if (way == "south")
                    {
                        Console.WriteLine("You follow the river to the mill.");
                    }
                    else
                    {
                        Console.WriteLine("You can't go that way.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Nothing but spaces",
                Prompt = """
                    Write a program that asks `Name your companion:` and checks the answer. If it's empty, or only spaces, print `Your companion needs a name.` Otherwise print the trimmed name, like `Your companion is Pip.` The check types three spaces, so the output should be:

                    ```text
                    Name your companion:
                    Your companion needs a name.
                    ```
                    """,
                ExpectedOutput = "Name your companion:\nYour companion needs a name.",
                Input = ["   "],
                MustContain = ["Trim()", "else"],
                Hint = "Trim the answer first. An answer of only spaces trims down to \"\", empty text.",
                Solution = """
                    Console.WriteLine("Name your companion:");
                    string typed = Console.ReadLine() ?? "";
                    string name = typed.Trim();

                    if (name == "")
                    {
                        Console.WriteLine("Your companion needs a name.");
                    }
                    else
                    {
                        Console.WriteLine($"Your companion is {name}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Calm the herald",
                Prompt = """
                    The herald's notice has dashes at the start and too many `!` at the end. Use TrimStart and TrimEnd, chained, to print it without them:

                    ```text
                    The king is coming
                    ```
                    """,
                StarterCode = """
                    string notice = "--The king is coming!!!";
                    Console.WriteLine(notice);
                    """,
                ExpectedOutput = "The king is coming",
                MustContain = ["TrimStart('-')", "TrimEnd('!')"],
                MustNotContain = ["\"The king is coming\""],
                Hint = "Each one takes the character to cut, in single quotes: notice.TrimStart('-').TrimEnd('!').",
                Solution = """
                    string notice = "--The king is coming!!!";
                    Console.WriteLine(notice.TrimStart('-').TrimEnd('!'));
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e8",
                Tier = ExerciseTier.Stretch,
                Title = "A method to tidy",
                Prompt = """
                    Write a method `string Tidy(string text)` at the bottom of the file that gives back `text` trimmed and in lower case. Use it to tidy `  North `, `WEST` and ` Up`, printing each between square brackets:

                    ```text
                    [north]
                    [west]
                    [up]
                    ```
                    """,
                ExpectedOutput = "[north]\n[west]\n[up]",
                MustContain = ["string Tidy(string text)", "Trim()", "ToLower()"],
                MustNotContain = ["[north]"],
                Hint = "The method can be one line with =>, chaining the two methods you used in the last exercise.",
                Solution = """
                    Console.WriteLine($"[{Tidy("  North ")}]");
                    Console.WriteLine($"[{Tidy("WEST")}]");
                    Console.WriteLine($"[{Tidy(" Up")}]");

                    string Tidy(string text) => text.Trim().ToLower();
                    """,
            },
            new Exercise
            {
                Id = "1.9.2.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Three commands",
                Prompt = """
                    Write a program that reads three commands, one after another, with a for loop that goes round three times. Each time, print `Command?`, read the answer and tidy it with Trim and ToLower. `look` prints `You see a dusty hall.`, `rest` prints `You rest by the fire.`, and anything else prints `Unknown command: ` and the tidied command. The check types `  LOOK`, `Rest  ` and ` Dance `, so the output should be:

                    ```text
                    Command?
                    You see a dusty hall.
                    Command?
                    You rest by the fire.
                    Command?
                    Unknown command: dance
                    ```
                    """,
                ExpectedOutput = "Command?\nYou see a dusty hall.\nCommand?\nYou rest by the fire.\nCommand?\nUnknown command: dance",
                Input = ["  LOOK", "Rest  ", " Dance "],
                MustContain = ["Trim()", "ToLower()", "for ("],
                Hint = "Everything from Command? to the answer goes inside the loop's block, so each trip round reads and answers one command.",
                Solution = """
                    for (int turn = 1; turn <= 3; turn++)
                    {
                        Console.WriteLine("Command?");
                        string typed = Console.ReadLine() ?? "";
                        string command = typed.Trim().ToLower();

                        if (command == "look")
                        {
                            Console.WriteLine("You see a dusty hall.");
                        }
                        else if (command == "rest")
                        {
                            Console.WriteLine("You rest by the fire.");
                        }
                        else
                        {
                            Console.WriteLine($"Unknown command: {command}");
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
                Prompt = """
                    This program should say farewell when the player types `quit`, even with spaces after it, but it says the adventure continues. Find the line that trims without keeping the result. The check types `quit  `, so the output should be:

                    ```text
                    Command?
                    Farewell, traveller.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("Command?");
                    string command = Console.ReadLine() ?? "";
                    command.Trim();

                    if (command == "quit")
                    {
                        Console.WriteLine("Farewell, traveller.");
                    }
                    else
                    {
                        Console.WriteLine("The adventure continues.");
                    }
                    """,
                ExpectedOutput = "Command?\nFarewell, traveller.",
                Input = ["quit  "],
                Hint = "Trim gives back a new string. Line 3 makes one and throws it away. How do you put it back in command?",
                Solution = """
                    Console.WriteLine("Command?");
                    string command = Console.ReadLine() ?? "";
                    command = command.Trim();

                    if (command == "quit")
                    {
                        Console.WriteLine("Farewell, traveller.");
                    }
                    else
                    {
                        Console.WriteLine("The adventure continues.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is whitespace?",
                null,
                ["Characters you can't see, such as spaces, tabs and line breaks", "Any character that isn't a letter", "The empty string, \"\"", "Text in lower case"],
                0,
                "Whitespace is the invisible characters. They still count as characters, which is why they're worth trimming."),
            new QuizQuestion(
                "What does this print?",
                "string text = \"  a  b  \";\nConsole.WriteLine($\"[{text.Trim()}]\");",
                ["[a  b]", "[a b]", "[ab]", "[  a  b]"],
                0,
                "Trim cuts whitespace from the two ends only. The two spaces between a and b stay."),
            new QuizQuestion(
                "Which line keeps a tidy copy of typed, ready to compare with \"north\"?",
                null,
                ["string way = typed.Trim().ToLower();", "string way = typed.Trim();", "typed.Trim().ToLower();", "string way = typed.ToUpper().Trim();"],
                0,
                "Trim takes the spaces off, ToLower makes it lower case, and the result is kept in way. The third line makes the copy and throws it away."),
            new QuizQuestion(
                "What does \"Run!!\".TrimEnd('!') give back?",
                null,
                ["\"Run\"", "\"Run!\"", "\"!!\"", "Nothing: it changes the original"],
                0,
                "TrimEnd with a char cuts every copy of that character off the end, and gives back a new string."),
            new QuizQuestion(
                "What is method chaining?",
                null,
                ["Using one method straight after another, each on what the one before gave back", "Calling the same method twice on two lines", "Joining two strings with +", "Putting a method inside a loop"],
                0,
                "In typed.Trim().ToLower(), ToLower works on the string Trim gave back. Read the chain left to right."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.2.c1", "What does Trim() do?", "It gives back a copy of the text without whitespace at the start and the end. Spaces in the middle stay."),
            new RecapCard("1.9.2.c2", "How do you tidy what the player typed before comparing it?", "Trim it and lower it, and keep the copy: string command = typed.Trim().ToLower();"),
            new RecapCard("1.9.2.c3", "What do TrimStart and TrimEnd do?", "TrimStart cleans only the start and TrimEnd only the end. Given a char, like TrimEnd('!'), they cut that character instead of whitespace."),
        ],
    };

    private static LessonContent FindingText() => new()
    {
        LessonId = "1.9.3",
        Concept = """
            Sometimes you don't need a whole string to match: you need to know what's in it. Does the rumour mention a wolf? Does the command start with `go`? Where is the first space? Strings have methods that search them and answer.

            Think of running your finger along a line in a book, looking for a word. Either you find it, and know where it is, or you reach the end without it.

            **Four questions you can ask:**

            - `Contains("wolf")`: is `wolf` anywhere in the text? It gives back true or false.
            - `StartsWith("go")`: does the text start with `go`? True or false.
            - `EndsWith("!")`: does it end with `!`? True or false.
            - `IndexOf("wolf")`: where does `wolf` first start? It gives back the index of its first character, or -1 if it isn't there.

            ```
            string rumour = "A wolf was seen near the mill.";
            Console.WriteLine(rumour.Contains("wolf"));
            Console.WriteLine(rumour.StartsWith("A "));
            Console.WriteLine(rumour.EndsWith("."));
            Console.WriteLine(rumour.IndexOf("wolf"));
            Console.WriteLine(rumour.IndexOf("bear"));
            ```

            ```text
            True
            True
            True
            2
            -1
            ```

            `wolf` starts at index 2: `A` is at 0, the space at 1, and the `w` at 2. There's no `bear`, so IndexOf gives -1, a number that can never be a real index.

            **Using the answers.** Contains, StartsWith and EndsWith give a bool, so they go straight into an if: `if (command.StartsWith("go "))`. IndexOf gives an int. Compare it with -1 to find out whether the text was there, and use it as a position when it was.

            **The rules:**

            1. The search is exact, and case-sensitive: `Contains("Wolf")` doesn't find `wolf`. Lower the text first if capitals shouldn't matter. Lesson 1.9.7 shows another way.
            2. Positions count from 0, like indexes everywhere else.
            3. IndexOf finds the first match. `LastIndexOf` finds the last one.
            4. To look further along, give IndexOf a second number, the index to start from: `IndexOf("o", 5)` starts looking at index 5.
            5. Each method takes a char too, such as `IndexOf(' ')` for the first space.
            6. They only look. The text never changes.

            **Common mistakes:**

            - Treating IndexOf as a yes-or-no question. `if (rumour.IndexOf("wolf"))` is **CS0029**, `Cannot implicitly convert type 'int' to 'bool'`. Write `if (rumour.IndexOf("wolf") != -1)`, or use Contains.
            - Checking `IndexOf(...) > 0` to mean "found". Text at the very start is at index 0, so that check misses it. Found means `!= -1`.
            - Forgetting that capitals count. `"Dragon".Contains("dragon")` is false.
            """,
        UnderTheHood = """
            IndexOf searches much as you would. It starts at index 0 and checks whether the text it's looking for begins there, one character at a time. At the first character that doesn't match, it gives up on that spot and tries the next index along. The first spot where every character matches is the answer. Once there's no longer room left for the text to fit, it stops and gives back -1.

            Contains is the same search, answering only whether something was found. StartsWith only has to check the very start, and EndsWith only the end, so they're quick however long the text is.

            IndexOf searches characters, not words. `"who goes".IndexOf("ho")` is 1, because `ho` is inside `who`. When you're looking for a whole word, include the spaces round it, such as `" ho "`, or split the text into words first (lesson 1.9.5).

            One more detail: IndexOf, StartsWith and EndsWith, given a string, follow the language settings of the device, while Contains doesn't. For the everyday text in this course, the answers are the same either way. Lesson 1.9.7 shows how to say exactly how text should be compared.
            """,
        Examples =
        [
            new WorkedExample(
                "Is it in there?",
                """
                string rumour = "A wolf was seen near the mill.";

                if (rumour.Contains("wolf"))
                {
                    Console.WriteLine("The hunters sharpen their spears.");
                }

                int wolfAt = rumour.IndexOf("wolf");
                int bearAt = rumour.IndexOf("bear");
                Console.WriteLine($"wolf starts at index {wolfAt}");
                Console.WriteLine($"bear starts at index {bearAt}");
                """,
                """
                This prints `The hunters sharpen their spears.`, then `wolf starts at index 2` and `bear starts at index -1`.

                Contains gives a bool, so it's the whole condition of the if. IndexOf gives an int: 2 for `wolf`, and -1 for `bear`, which isn't there.

                **Try this:** search for `Wolf`, with a capital W. Contains says false and IndexOf says -1, because the search is case-sensitive.
                """),
            new WorkedExample(
                "How does it start and end?",
                """
                string command = "go north";
                if (command.StartsWith("go "))
                {
                    Console.WriteLine("You set off.");
                }

                string shout = "Help!";
                if (shout.EndsWith("!"))
                {
                    Console.WriteLine("Someone is in trouble.");
                }
                """,
                """
                This prints `You set off.` and `Someone is in trouble.`

                `StartsWith("go ")` includes the space, so it matches `go north` and `go west` but not `gold`. EndsWith checks the last character here, the `!`.

                **Try this:** change command to `"gold coins"`. Nothing is printed for it, because `gold coins` doesn't start with `go` and a space.
                """),
            new WorkedExample(
                "First and last",
                """
                string hero = "Ayla of the North";
                int firstSpace = hero.IndexOf(' ');
                int lastSpace = hero.LastIndexOf(' ');
                Console.WriteLine($"First space at {firstSpace}, last space at {lastSpace}.");

                string tale = "the fox and the hound";
                int second = tale.IndexOf("the", 1);
                Console.WriteLine($"The second the starts at {second}.");
                """,
                """
                This prints `First space at 4, last space at 11.` and then `The second the starts at 12.`

                `IndexOf(' ')` searches for a char, the space. LastIndexOf finds the last one. The second search starts at index 1, just past the first `the` at index 0, so it finds the next one along.

                **Try this:** use `tale.LastIndexOf("the")` instead. With only two in the tale, it finds the same one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string note = "Meet me at the old mill.";
                Console.WriteLine(note.Contains("Mill"));
                """,
                "What does this print?",
                ["False", "True", "19", "-1"],
                0,
                "The note says mill, with a small m. The search is case-sensitive, so Mill isn't found, and Contains gives false."),
            new PredictQuestion(
                """
                string spell = "fireball";
                Console.WriteLine(spell.IndexOf("ball"));
                """,
                "What does this print?",
                ["4", "5", "True", "-1"],
                0,
                "f is at 0, i at 1, r at 2, e at 3, and ball starts at 4."),
            new PredictQuestion(
                """
                string name = "Wren";
                Console.WriteLine(name.IndexOf("W"));
                Console.WriteLine(name.IndexOf("w"));
                """,
                "What does this print?",
                ["0, then -1", "1, then -1", "0, then 0", "True, then False"],
                0,
                "W is at index 0. There's no small w in Wren, so the second search gives -1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Any trolls?",
                Prompt = """
                    The scouts' reports are in an array: `string[] reports = ["Trolls guard the bridge.", "The road is quiet."];`. Write a program that goes through them with a foreach loop, printing `Danger ahead!` for a report that contains `Trolls`, and `All clear.` for one that doesn't:

                    ```text
                    Danger ahead!
                    All clear.
                    ```
                    """,
                ExpectedOutput = "Danger ahead!\nAll clear.",
                MustContain = ["Contains(", "foreach ("],
                Hint = "Inside the loop, if (report.Contains(\"Trolls\")) decides which line to print.",
                Solution = """
                    string[] reports = ["Trolls guard the bridge.", "The road is quiet."];

                    foreach (string report in reports)
                    {
                        if (report.Contains("Trolls"))
                        {
                            Console.WriteLine("Danger ahead!");
                        }
                        else
                        {
                            Console.WriteLine("All clear.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Where is the key?",
                Prompt = """
                    Write a program with `string chest = "coins, a ring, a rusty key, a map";` that uses IndexOf to find where `key` starts, and prints:

                    ```text
                    key starts at index 23
                    ```
                    """,
                ExpectedOutput = "key starts at index 23",
                MustContain = ["IndexOf("],
                MustNotContain = ["23"],
                Hint = "IndexOf gives back the index where key starts. Keep it in an int, and put that in a $\"...\" string.",
                Solution = """
                    string chest = "coins, a ring, a rusty key, a map";
                    int at = chest.IndexOf("key");
                    Console.WriteLine($"key starts at index {at}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Any way you like",
                Prompt = """
                    This program should print `You set off.` for any command that starts with `go `, but it only works for exactly `go north`. Use StartsWith instead. The check types `go west`, so the output should be:

                    ```text
                    Command?
                    You set off.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Command?");
                    string command = Console.ReadLine() ?? "";

                    if (command == "go north")
                    {
                        Console.WriteLine("You set off.");
                    }
                    else
                    {
                        Console.WriteLine("You stay where you are.");
                    }
                    """,
                ExpectedOutput = "Command?\nYou set off.",
                Input = ["go west"],
                MustContain = ["StartsWith(\"go \")"],
                Hint = "command.StartsWith(\"go \") is true for go north, go west and every other go command. Keep the space.",
                Solution = """
                    Console.WriteLine("Command?");
                    string command = Console.ReadLine() ?? "";

                    if (command.StartsWith("go "))
                    {
                        Console.WriteLine("You set off.");
                    }
                    else
                    {
                        Console.WriteLine("You stay where you are.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e4",
                Tier = ExerciseTier.Core,
                Title = "On the shelf",
                Prompt = """
                    Write a program with the shop's shelf, `string shelf = "bread, cheese, rope, lantern, salt";`. Ask `What are you looking for?`, then search the shelf with IndexOf. If it's there, print what was asked for and its index, like `rope is on the shelf at index 15.`; if not, print `No rope here.` with the word that was asked for. The check types `rope`, so the output should be:

                    ```text
                    What are you looking for?
                    rope is on the shelf at index 15.
                    ```
                    """,
                ExpectedOutput = "What are you looking for?\nrope is on the shelf at index 15.",
                Input = ["rope"],
                MustContain = ["IndexOf(", "-1"],
                Hint = "Keep shelf.IndexOf(wanted) in an int. It was found when that int != -1.",
                Solution = """
                    string shelf = "bread, cheese, rope, lantern, salt";
                    Console.WriteLine("What are you looking for?");
                    string wanted = Console.ReadLine() ?? "";
                    int at = shelf.IndexOf(wanted);

                    if (at != -1)
                    {
                        Console.WriteLine($"{wanted} is on the shelf at index {at}.");
                    }
                    else
                    {
                        Console.WriteLine($"No {wanted} here.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a cry for help",
                Prompt = """
                    Without looking back, write a program that asks `What do you shout?`. If the answer ends with `!`, print `The guards come running.`; otherwise print `Nobody hears you.` The check types `Help!`, so the output should be:

                    ```text
                    What do you shout?
                    The guards come running.
                    ```
                    """,
                ExpectedOutput = "What do you shout?\nThe guards come running.",
                Input = ["Help!"],
                MustContain = ["EndsWith("],
                Hint = "EndsWith gives a bool, so it can be the whole condition of the if.",
                Solution = """
                    Console.WriteLine("What do you shout?");
                    string shout = Console.ReadLine() ?? "";

                    if (shout.EndsWith("!"))
                    {
                        Console.WriteLine("The guards come running.");
                    }
                    else
                    {
                        Console.WriteLine("Nobody hears you.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The bard's song",
                Prompt = """
                    The bard's song repeats a word. Write a program with `string song = "Ember burns, ember glows, ember fades.";` that prints where `ember`, all in lower case, first appears and where it last appears:

                    ```text
                    First ember: 13
                    Last ember: 26
                    ```
                    """,
                ExpectedOutput = "First ember: 13\nLast ember: 26",
                MustContain = ["IndexOf(", "LastIndexOf("],
                MustNotContain = ["13", "26"],
                Hint = "IndexOf finds the first, LastIndexOf the last. The Ember at index 0 has a capital E, so a case-sensitive search skips it.",
                Solution = """
                    string song = "Ember burns, ember glows, ember fades.";
                    Console.WriteLine($"First ember: {song.IndexOf("ember")}");
                    Console.WriteLine($"Last ember: {song.LastIndexOf("ember")}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Capitals don't matter",
                Prompt = """
                    This program looks for `dragon` in the rumour, but the rumour says `Dragon`, so the search fails. Search a lower-case copy of the rumour instead, so the program prints:

                    ```text
                    Better bring a shield.
                    ```
                    """,
                StarterCode = """
                    string rumour = "A Dragon sleeps under the hill.";

                    if (rumour.Contains("dragon"))
                    {
                        Console.WriteLine("Better bring a shield.");
                    }
                    else
                    {
                        Console.WriteLine("Sounds peaceful.");
                    }
                    """,
                ExpectedOutput = "Better bring a shield.",
                MustContain = ["ToLower()"],
                Hint = "Methods can be chained: rumour.ToLower().Contains(\"dragon\").",
                Solution = """
                    string rumour = "A Dragon sleeps under the hill.";

                    if (rumour.ToLower().Contains("dragon"))
                    {
                        Console.WriteLine("Better bring a shield.");
                    }
                    else
                    {
                        Console.WriteLine("Sounds peaceful.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Count the echoes",
                Prompt = """
                    In the cave, every `ho` echoes, even the one inside `who`. Write a program with `string shout = "hohoho, who goes there? ho!";` that finds every `ho` with IndexOf: search once, then keep searching again from just after the last one you found, until IndexOf gives -1. Print each position, then the count:

                    ```text
                    Found ho at 0
                    Found ho at 2
                    Found ho at 4
                    Found ho at 9
                    Found ho at 24
                    5 echoes
                    ```
                    """,
                ExpectedOutput = "Found ho at 0\nFound ho at 2\nFound ho at 4\nFound ho at 9\nFound ho at 24\n5 echoes",
                MustContain = ["IndexOf(", "while ("],
                MustNotContain = ["Found ho at 0"],
                Hint = "Keep the position in an int. Loop while it isn't -1: print it, count it, then search again with shout.IndexOf(\"ho\", at + 1).",
                Solution = """
                    string shout = "hohoho, who goes there? ho!";
                    int count = 0;
                    int at = shout.IndexOf("ho");

                    while (at != -1)
                    {
                        Console.WriteLine($"Found ho at {at}");
                        count++;
                        at = shout.IndexOf("ho", at + 1);
                    }

                    Console.WriteLine($"{count} echoes");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.3.d1",
                Prompt = """
                    The compiler reports **CS0029**, `Cannot implicitly convert type 'int' to 'bool'`, on line 3. Fix the condition so the program prints:

                    ```text
                    The letter mentions gold.
                    ```
                    """,
                BrokenCode = """
                    string letter = "Bring the gold to the old oak.";

                    if (letter.IndexOf("gold"))
                    {
                        Console.WriteLine("The letter mentions gold.");
                    }
                    """,
                ExpectedOutput = "The letter mentions gold.",
                Hint = "IndexOf gives a number, and an if needs true or false. How do you turn a position into \"was it found?\"",
                Solution = """
                    string letter = "Bring the gold to the old oak.";

                    if (letter.IndexOf("gold") != -1)
                    {
                        Console.WriteLine("The letter mentions gold.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.3.d2",
                Prompt = """
                    This command starts with `look`, but the program prints `Nothing to see.` Fix the condition so it prints:

                    ```text
                    You look around.
                    ```
                    """,
                BrokenCode = """
                    string command = "look at the map";

                    if (command.IndexOf("look") > 0)
                    {
                        Console.WriteLine("You look around.");
                    }
                    else
                    {
                        Console.WriteLine("Nothing to see.");
                    }
                    """,
                ExpectedOutput = "You look around.",
                Hint = "Where does look start in this command? Is that position greater than 0?",
                Solution = """
                    string command = "look at the map";

                    if (command.IndexOf("look") != -1)
                    {
                        Console.WriteLine("You look around.");
                    }
                    else
                    {
                        Console.WriteLine("Nothing to see.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does IndexOf give back when the text isn't there?",
                null,
                ["-1", "0", "false", "The length of the text"],
                0,
                "-1 can never be a real index, so it means \"not found\". 0 is a real index: the very start."),
            new QuizQuestion(
                "What does this print?",
                "string beast = \"dragon\";\nConsole.WriteLine(beast.StartsWith(\"Drag\"));",
                ["False", "True", "0", "An error"],
                0,
                "The search is case-sensitive. dragon starts with a small d, so it doesn't start with Drag."),
            new QuizQuestion(
                "Which of these gives back a bool?",
                null,
                ["Contains", "IndexOf", "LastIndexOf", "Length"],
                0,
                "Contains, StartsWith and EndsWith answer yes or no. IndexOf and LastIndexOf give a position, and Length a count."),
            new QuizQuestion(
                "What does this print?",
                "string path = \"a.b.c\";\nConsole.WriteLine(path.LastIndexOf('.'));",
                ["3", "1", "4", "2"],
                0,
                "The dots are at indexes 1 and 3. LastIndexOf gives the last one: 3."),
            new QuizQuestion(
                "Text found at the very start of a string is at which index?",
                null,
                ["0", "1", "-1", "It depends on its length"],
                0,
                "Indexes start at 0. That's why \"found\" must be tested with != -1, not > 0."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.3.c1", "What do Contains, StartsWith and EndsWith give back?", "A bool: true if the text is in there, at the start, or at the end."),
            new RecapCard("1.9.3.c2", "What does IndexOf give back?", "The index where the text first starts, or -1 if it isn't there."),
            new RecapCard("1.9.3.c3", "How do you check that IndexOf found something?", "Compare with -1: found means != -1. Don't use > 0, because text at the start is at index 0."),
            new RecapCard("1.9.3.c4", "Do these searches care about capitals?", "Yes, they're case-sensitive. To ignore capitals, search a lower-case copy, or use the ways in lesson 1.9.7."),
        ],
    };

    private static LessonContent TakingPartOfAString() => new()
    {
        LessonId = "1.9.4",
        Concept = """
            Finding where something is in a string is half the job. The other half is taking it out: the first name from `Ayla Stormwind`, the item from `take lantern`, the number from `Gold: 250`. A smaller piece of a string is a **substring**, and the `Substring` method gives you one.

            Think of cutting a length of rope from a coil. You say where to start cutting, and how much you want.

            ```
            string hero = "Ayla Stormwind";
            string first = hero.Substring(0, 4);
            string last = hero.Substring(5);
            Console.WriteLine(first);
            Console.WriteLine(last);
            ```

            ```text
            Ayla
            Stormwind
            ```

            **Two ways to cut:**

            - `Substring(start, length)` gives `length` characters, beginning at index `start`. `hero.Substring(0, 4)` is the 4 characters from index 0: `Ayla`.
            - `Substring(start)` gives everything from index `start` to the end. The space is at index 4, so `hero.Substring(5)` begins just after it: `Stormwind`.

            **With IndexOf.** You rarely know the numbers in advance, so find them with IndexOf from the last lesson:

            ```
            string command = "take lantern";
            int space = command.IndexOf(' ');
            string verb = command.Substring(0, space);
            string item = command.Substring(space + 1);
            ```

            `space` is 4. The verb is the 4 characters before the space, `take`, and the item is everything after it, `lantern`.

            **The rules:**

            1. The first number is where to start, counting from 0.
            2. The second number, if there is one, is how many characters to take. It's a length, not an end position.
            3. A substring is a new string. The original doesn't change.
            4. The piece must fit inside the string. Starting exactly at the end, at `Length`, is allowed and gives empty text, `""`.

            **Common mistakes:**

            - Treating the second number as where to stop. `"Stormwind".Substring(5, 9)` doesn't mean "from 5 to 9". It asks for 9 characters, and there are only 4 after index 5.
            - Cutting past the end. The compiler can't see it, so the program crashes when it gets there, with an ArgumentOutOfRangeException: `Index and length must refer to a location within the string.`
            - Using a -1 from IndexOf. If there's no space, `command.Substring(0, space)` is `Substring(0, -1)`, and that crashes too. Check for -1 first.
            - Keeping the separator. `command.Substring(space)` starts at the space itself, so the piece begins with it: `" lantern"`. Start at `space + 1` to skip it.
            """,
        UnderTheHood = """
            Substring copies characters into a brand-new string: it goes to the start index, then copies `length` characters, one after another. The original string isn't touched, which is why you can cut as many pieces from it as you like.

            Before it copies anything, Substring checks that the piece fits. A start below 0 or past the end, or a length that would run off the end, means there's nothing sensible to copy, so it throws an exception instead of guessing. That's a good thing. A crash points straight at the mistake, where a quietly wrong piece of text could cause trouble much later.

            Two cuts give special answers. Starting at the length, like `"Ayla".Substring(4)`, gives empty text, because there's nothing after the end. Starting at 0 with no length, `Substring(0)`, gives back the whole string.

            C# also has a shorter way to write cuts like these, called a range, which lesson 1.15.2 shows. Substring is the one you'll see most in other people's code, and its name says exactly what it does.
            """,
        Examples =
        [
            new WorkedExample(
                "Cutting a name",
                """
                string hero = "Ayla Stormwind";
                Console.WriteLine(hero.Substring(0, 4));
                Console.WriteLine(hero.Substring(5));
                Console.WriteLine(hero.Substring(5, 5));
                """,
                """
                This prints `Ayla`, `Stormwind` and `Storm`.

                The first cut takes 4 characters from index 0. The second takes everything from index 5, just after the space. The third also starts at 5, but takes only 5 characters: S, t, o, r and m.

                **Try this:** print `hero.Substring(2, 3)`. Before you run it, work out which 3 characters start at index 2.
                """),
            new WorkedExample(
                "Verb and item",
                """
                string command = "take lantern";
                int space = command.IndexOf(' ');
                string verb = command.Substring(0, space);
                string item = command.Substring(space + 1);

                Console.WriteLine($"Verb: {verb}");
                Console.WriteLine($"Item: {item}");
                """,
                """
                This prints `Verb: take` and `Item: lantern`.

                IndexOf finds the space at index 4. Everything before it is 4 characters long, so `Substring(0, space)` is exactly the verb. `Substring(space + 1)` starts one past the space and runs to the end.

                **Try this:** change the command to `"drink potion"`. The same three lines cut it correctly, because the numbers come from IndexOf, not from you.
                """),
            new WorkedExample(
                "A number from a label",
                """
                string line = "Gold: 250";
                int colon = line.IndexOf(':');
                string number = line.Substring(colon + 2);
                int gold = int.Parse(number);

                Console.WriteLine($"After a night at the inn: {gold - 1} gold");
                """,
                """
                This prints `After a night at the inn: 249 gold`.

                The colon is at index 4. The number starts 2 characters later, after the colon and the space, so `Substring(colon + 2)` is `"250"`. That's still text, so int.Parse, from lesson 1.3.2, turns it into a number you can do maths with.

                **Try this:** change the line to `"Gold: 1200"`. The cut still works, however many digits there are.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string spell = "Fireball";
                Console.WriteLine(spell.Substring(4));
                """,
                "What does this print?",
                ["ball", "Fire", "eball", "Firebal"],
                0,
                "With one number, Substring takes everything from that index to the end. Index 4 is the b."),
            new PredictQuestion(
                """
                string spell = "Fireball";
                Console.WriteLine(spell.Substring(2, 3));
                """,
                "What does this print?",
                ["reb", "re", "ire", "rebal"],
                0,
                "It takes 3 characters, starting at index 2: r, e and b. The second number is a length, not where to stop."),
            new PredictQuestion(
                """
                string word = "Ash";
                Console.WriteLine(word.Substring(1, 5));
                """,
                "What happens?",
                ["It crashes: there aren't 5 characters from index 1", "It prints sh", "It prints Ash", "The compiler reports an error"],
                0,
                "Only 2 characters come after index 1. Substring doesn't stop at the end for you: it throws an ArgumentOutOfRangeException while the program runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The first word",
                Prompt = """
                    Write a program with `string title = "Ironhand the Bold";` that uses Substring to print its first 8 characters:

                    ```text
                    Ironhand
                    ```
                    """,
                ExpectedOutput = "Ironhand",
                MustContain = ["Substring("],
                MustNotContain = ["\"Ironhand\""],
                Hint = "Start at index 0, and take as many characters as Ironhand has.",
                Solution = """
                    string title = "Ironhand the Bold";
                    Console.WriteLine(title.Substring(0, 8));
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Everything after",
                Prompt = """
                    Write a program with `string title = "Ironhand the Bold";` that prints everything from index 9 to the end:

                    ```text
                    the Bold
                    ```
                    """,
                ExpectedOutput = "the Bold",
                MustContain = ["Substring(9)"],
                Hint = "With one number, Substring takes everything from there to the end.",
                Solution = """
                    string title = "Ironhand the Bold";
                    Console.WriteLine(title.Substring(9));
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The signpost",
                Prompt = """
                    This program should print the town's name from the signpost, but it prints `Mossgate, 3`. The second number is a length, not an end position. Fix it so it prints:

                    ```text
                    Mossgate
                    ```
                    """,
                StarterCode = """
                    string sign = "To Mossgate, 3 miles";
                    Console.WriteLine(sign.Substring(3, 11));
                    """,
                ExpectedOutput = "Mossgate",
                MustContain = ["Substring("],
                MustNotContain = ["\"Mossgate\""],
                Hint = "The name starts at index 3. How many characters long is Mossgate?",
                Solution = """
                    string sign = "To Mossgate, 3 miles";
                    Console.WriteLine(sign.Substring(3, 8));
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Verb and target",
                Prompt = """
                    Write a program that asks `What will you do?`, finds the first space with IndexOf, and cuts the answer into the verb before it and the rest after it. The check types `open chest`, so the output should be:

                    ```text
                    What will you do?
                    Verb: open
                    Rest: chest
                    ```
                    """,
                ExpectedOutput = "What will you do?\nVerb: open\nRest: chest",
                Input = ["open chest"],
                MustContain = ["IndexOf(", "Substring("],
                Hint = "Substring(0, space) is everything before the space, and Substring(space + 1) everything after it.",
                Solution = """
                    Console.WriteLine("What will you do?");
                    string command = Console.ReadLine() ?? "";
                    int space = command.IndexOf(' ');

                    Console.WriteLine($"Verb: {command.Substring(0, space)}");
                    Console.WriteLine($"Rest: {command.Substring(space + 1)}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the name after the title",
                Prompt = """
                    Without looking back, write a program with `string sender = "Brother Aldous";` that finds the space with IndexOf and prints everything after it:

                    ```text
                    Aldous
                    ```
                    """,
                ExpectedOutput = "Aldous",
                MustContain = ["IndexOf(", "Substring("],
                MustNotContain = ["\"Aldous\""],
                Hint = "Find the space, then start the cut one character after it.",
                Solution = """
                    string sender = "Brother Aldous";
                    int space = sender.IndexOf(' ');
                    Console.WriteLine(sender.Substring(space + 1));
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A capital first",
                Prompt = """
                    Players type names in all sorts of ways. Write a program that asks `Your name?` and welcomes the player with the first letter in upper case and the rest in lower case. Cut the first letter with `Substring(0, 1)` and the rest with `Substring(1)`. The check types `bRAM`, so the output should be:

                    ```text
                    Your name?
                    Welcome, Bram!
                    ```
                    """,
                ExpectedOutput = "Your name?\nWelcome, Bram!",
                Input = ["bRAM"],
                MustContain = ["Substring(0, 1)", "Substring(1)", "ToUpper()", "ToLower()"],
                Hint = "Join two pieces with +: typed.Substring(0, 1).ToUpper() and typed.Substring(1).ToLower().",
                Solution = """
                    Console.WriteLine("Your name?");
                    string typed = Console.ReadLine() ?? "";
                    string name = typed.Substring(0, 1).ToUpper() + typed.Substring(1).ToLower();
                    Console.WriteLine($"Welcome, {name}!");
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Read the price tag",
                Prompt = """
                    Price tags in the shop look like `Lantern: 12 gold`. This program has found the colon. Finish it: find where ` gold` starts, cut out the number between `: ` and ` gold`, turn it into an int with int.Parse, and print what three lanterns cost:

                    ```text
                    Three lanterns cost 36 gold.
                    ```
                    """,
                StarterCode = """
                    string tag = "Lantern: 12 gold";
                    int colon = tag.IndexOf(':');
                    // Find " gold", cut out the number, parse it and print the price of three.
                    """,
                ExpectedOutput = "Three lanterns cost 36 gold.",
                MustContain = ["Substring(", "int.Parse("],
                MustNotContain = ["36"],
                Hint = "The number starts at colon + 2. Its length is the gap between there and where \" gold\" starts.",
                Solution = """
                    string tag = "Lantern: 12 gold";
                    int colon = tag.IndexOf(':');
                    int gold = tag.IndexOf(" gold");
                    string number = tag.Substring(colon + 2, gold - colon - 2);
                    int price = int.Parse(number);
                    Console.WriteLine($"Three lanterns cost {price * 3} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.9.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Quest codes",
                Prompt = """
                    In Emberfall, every quest has a code that says where it belongs: `Z04-Q012` is zone 4, quest 12. Write a program that asks `Quest code?`, cuts out the two numbers on either side of the dash, turns them into ints with int.Parse (which is happy with zeros in front), and prints them. The check types `Z04-Q012`, so the output should be:

                    ```text
                    Quest code?
                    Zone 4, quest 12
                    ```
                    """,
                ExpectedOutput = "Quest code?\nZone 4, quest 12",
                Input = ["Z04-Q012"],
                MustContain = ["IndexOf(", "Substring(", "int.Parse("],
                Hint = "Find the dash. The zone's digits start at index 1 and stop at the dash; the quest's digits start 2 after the dash, past the Q.",
                Solution = """
                    Console.WriteLine("Quest code?");
                    string code = Console.ReadLine() ?? "";
                    int dash = code.IndexOf('-');
                    int zone = int.Parse(code.Substring(1, dash - 1));
                    int quest = int.Parse(code.Substring(dash + 2));
                    Console.WriteLine($"Zone {zone}, quest {quest}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.4.d1",
                Prompt = """
                    This program should print the item after `take`, but it crashes with an ArgumentOutOfRangeException: `Index and length must refer to a location within the string.` Fix it so it prints:

                    ```text
                    Item: silver ring
                    ```
                    """,
                BrokenCode = """
                    string command = "take silver ring";
                    int space = command.IndexOf(' ');
                    string item = command.Substring(space + 1, command.Length);
                    Console.WriteLine($"Item: {item}");
                    """,
                ExpectedOutput = "Item: silver ring",
                Hint = "The second number asks for that many characters. There aren't command.Length characters after the space. Which form of Substring runs to the end on its own?",
                Solution = """
                    string command = "take silver ring";
                    int space = command.IndexOf(' ');
                    string item = command.Substring(space + 1);
                    Console.WriteLine($"Item: {item}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.4.d2",
                Prompt = """
                    This program should print `Name: Rowan`, but the name comes out with an extra space in front of it. Fix the cut so it prints:

                    ```text
                    Name: Rowan
                    ```
                    """,
                BrokenCode = """
                    string speaker = "Captain Rowan";
                    int space = speaker.IndexOf(' ');
                    Console.WriteLine($"Name: {speaker.Substring(space)}");
                    """,
                ExpectedOutput = "Name: Rowan",
                Hint = "Substring(space) starts at the space itself. Where should it start instead?",
                Solution = """
                    string speaker = "Captain Rowan";
                    int space = speaker.IndexOf(' ');
                    Console.WriteLine($"Name: {speaker.Substring(space + 1)}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(\"Lantern\".Substring(2, 3));",
                ["nte", "nt", "ant", "ntern"],
                0,
                "3 characters, starting at index 2: n, t and e."),
            new QuizQuestion(
                "In Substring(start, length), what is the second number?",
                null,
                ["How many characters to take", "The index to stop at", "The index of the last character", "How many characters to skip"],
                0,
                "It's a length. Substring(5, 2) takes the 2 characters at indexes 5 and 6."),
            new QuizQuestion(
                "What does \"Ayla\".Substring(4) give?",
                null,
                ["Empty text, \"\"", "\"a\"", "A crash", "\"Ayla\""],
                0,
                "Index 4 is exactly the end of a 4-character string. Starting there is allowed, and there's nothing left to take."),
            new QuizQuestion(
                "What happens when a Substring piece runs past the end of the string?",
                null,
                ["The program crashes with an ArgumentOutOfRangeException", "Substring stops at the end for you", "It wraps round to the start", "The compiler reports an error"],
                0,
                "The compiler can't know how long the string will be, so the mistake is found while the program runs."),
            new QuizQuestion(
                "What is a substring?",
                null,
                ["A smaller piece of a string", "A string inside quotes", "A char", "A string with no spaces"],
                0,
                "\"sword\" is a substring of \"Iron sword\": a piece cut from it."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.4.c1", "What does Substring(start, length) give?", "length characters, starting at index start, as a new string."),
            new RecapCard("1.9.4.c2", "What does Substring(start) give?", "Everything from index start to the end of the string."),
            new RecapCard("1.9.4.c3", "How do you take the word after the first space?", "Find the space with IndexOf, then use Substring(space + 1)."),
        ],
    };

    private static LessonContent SplittingAndJoining() => new()
    {
        LessonId = "1.9.5",
        Concept = """
            A lot of text is really a list in disguise: `bread,cheese,apples` on a shopping note, `take the rusty key` typed by a player, a line in a save file. `Split` cuts a string into an array of pieces, and `string.Join` puts an array of strings back together into one.

            The character or text between the items is the **separator**. In `bread,cheese,apples`, it's the comma. Think of a strip of raffle tickets: tear along each perforation, and you have separate tickets.

            ```
            string note = "bread,cheese,apples";
            string[] items = note.Split(',');

            Console.WriteLine(items.Length);
            foreach (string item in items)
            {
                Console.WriteLine(item);
            }
            ```

            ```text
            3
            bread
            cheese
            apples
            ```

            **Piece by piece:**

            - `note.Split(',')` cuts the text at every comma. Here the separator is a char, in single quotes.
            - It gives back an array of strings, so it goes into a `string[]` variable, like the arrays of unit 1.8.
            - The separators themselves are thrown away: none of the pieces has a comma in it.

            **Joining.** `string.Join` does the opposite. Give it the separator to put between the pieces, then the array:

            ```
            string list = string.Join(", ", items);
            Console.WriteLine(list);
            ```

            ```text
            bread, cheese, apples
            ```

            Join belongs to the string type itself, not to any one string, so it's written `string.Join`, the way WriteLine is written `Console.WriteLine`. The separator only goes between pieces, never at the start or the end.

            **Splitting a command.** Split at spaces to get the words a player typed. `"take the rusty key".Split(' ')` gives four words: `take`, `the`, `rusty` and `key`, and the first one, at index 0, is the verb.

            **Empty pieces.** Two separators in a row have nothing between them, and Split keeps that nothing as an empty string. `"go  north".Split(' ')`, with two spaces, gives three pieces: `go`, `""` and `north`. To leave empty pieces out, add an option: `Split(' ', StringSplitOptions.RemoveEmptyEntries)`. That also deals with spaces at the start or the end.

            **The rules:**

            1. Split always gives a `string[]`. If the separator isn't in the text at all, that's an array of one piece: the whole text.
            2. The separator can be a char, like `','`, or a string, like `", "`.
            3. Join puts its separator between the pieces, and nowhere else.
            4. Neither one changes the text or the array you give it.

            **Common mistakes:**

            - Keeping the result in a string: `string parts = note.Split(',');` is **CS0029**, `Cannot implicitly convert type 'string[]' to 'string'`.
            - Reading a piece that isn't there. If the player types just `look`, there's no `words[1]`, and reading it crashes with `Index was outside the bounds of the array.` Check `words.Length` first.
            - Splitting at spaces without dealing with extra ones, so empty pieces turn up where you expected words.
            """,
        UnderTheHood = """
            Split walks along the text once, looking for separators. Each time it finds one, it copies the characters since the last separator into a new string. At the end it copies whatever is left, then puts all the pieces into a new array, exactly big enough to hold them. That's why its answer is always an array: Split can't know how many pieces there are until it has looked.

            Join goes the other way. It copies each piece into one new string, with the separator between each pair.

            Because the pieces are copies, changing the array afterwards, with `items[0] = "rye bread";`, changes nothing in `note`. `string.Join(", ", items)` would then give `rye bread, cheese, apples`, while `note` still says `bread,cheese,apples`.

            There's another option, `StringSplitOptions.TrimEntries`, which trims the whitespace off every piece. It's handy for text like `bread, cheese , apples`, where the spaces round the commas aren't part of the items.
            """,
        Examples =
        [
            new WorkedExample(
                "A shopping note",
                """
                string note = "bread,cheese,apples";
                string[] items = note.Split(',');

                Console.WriteLine($"{items.Length} things to buy:");
                foreach (string item in items)
                {
                    Console.WriteLine($"- {item}");
                }
                Console.WriteLine(string.Join(" and ", items));
                """,
                """
                This prints `3 things to buy:`, then `- bread`, `- cheese` and `- apples` on separate lines, and finally `bread and cheese and apples`.

                Split turns one string into an array of three, so everything from unit 1.8 works on it: Length, foreach and indexes. Join puts the pieces back together with ` and ` between each pair.

                **Try this:** add `,salt` to the end of the note. The count and both lists grow without any other change.
                """),
            new WorkedExample(
                "The words of a command",
                """
                string command = "take the rusty key";
                string[] words = command.Split(' ');

                Console.WriteLine($"Verb: {words[0]}");
                Console.WriteLine($"Last word: {words[words.Length - 1]}");
                Console.WriteLine($"{words.Length} words");
                """,
                """
                This prints `Verb: take`, `Last word: key` and `4 words`.

                Splitting at the spaces gives an array of words. The verb is the first element, and the last word is at index `Length - 1`, just as with any array.

                **Try this:** change the command to `"look"`. It still works: Split gives an array of one word, so the verb and the last word are both `look`.
                """),
            new WorkedExample(
                "Empty pieces",
                """
                string typed = "go  north";
                string[] all = typed.Split(' ');
                string[] words = typed.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                Console.WriteLine($"Split: {all.Length} pieces");
                Console.WriteLine($"Without empty ones: {words.Length} pieces");
                Console.WriteLine(string.Join("|", all));
                """,
                """
                This prints `Split: 3 pieces`, then `Without empty ones: 2 pieces`, then `go||north`.

                There are two spaces between the words, so the plain Split finds nothing between them and keeps it as an empty piece. Joining with `|` shows it: two bars with nothing between. With RemoveEmptyEntries, only the real words are left.

                **Try this:** put spaces at the start and end of `typed`, then run it again. The plain Split gets more empty pieces; the other still gets 2.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] parts = "a,b,c,d".Split(',');
                Console.WriteLine(parts.Length);
                """,
                "What does this print?",
                ["4", "3", "7", "1"],
                0,
                "Three commas cut the text into four pieces: a, b, c and d."),
            new PredictQuestion(
                """
                string[] party = ["Ayla", "Bram", "Wren"];
                Console.WriteLine(string.Join(" - ", party));
                """,
                "What does this print?",
                ["Ayla - Bram - Wren", "Ayla - Bram - Wren - ", " - Ayla - Bram - Wren", "AylaBramWren"],
                0,
                "Join puts the separator between each pair of names, and never at the start or the end."),
            new PredictQuestion(
                """
                string[] words = "look".Split(' ');
                Console.WriteLine(words.Length);
                """,
                "What does this print?",
                ["1", "0", "4", "It crashes"],
                0,
                "There's no space to cut at, so Split gives an array holding one piece: the whole text."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.5.e1",
                Tier = ExerciseTier.Core,
                Title = "What the boar dropped",
                Prompt = """
                    Write a program that splits `string loot = "pelt,tusk,meat";` at the commas and prints each piece on its own line:

                    ```text
                    pelt
                    tusk
                    meat
                    ```
                    """,
                ExpectedOutput = "pelt\ntusk\nmeat",
                MustContain = ["Split("],
                MustNotContain = ["\"pelt\""],
                Hint = "Split at the comma, keep the pieces in a string[], then print them with a foreach loop.",
                Solution = """
                    string loot = "pelt,tusk,meat";
                    string[] pieces = loot.Split(',');

                    foreach (string piece in pieces)
                    {
                        Console.WriteLine(piece);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Join the party",
                Prompt = """
                    Write a program with `string[] party = ["Ayla", "Bram", "Wren"];` that joins the names with a comma and a space, and prints:

                    ```text
                    Party: Ayla, Bram, Wren
                    ```
                    """,
                ExpectedOutput = "Party: Ayla, Bram, Wren",
                MustContain = ["string.Join("],
                MustNotContain = ["Ayla, Bram"],
                Hint = "string.Join takes the separator first, then the array.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Wren"];
                    string names = string.Join(", ", party);
                    Console.WriteLine($"Party: {names}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Count the words",
                Prompt = """
                    This program should say how many words the player typed, but it prints the number of characters. Split the command at spaces and count the pieces instead. The check types `climb the old tower`, so the output should be:

                    ```text
                    What will you do?
                    That's 4 words.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("What will you do?");
                    string command = Console.ReadLine() ?? "";
                    Console.WriteLine($"That's {command.Length} words.");
                    """,
                ExpectedOutput = "What will you do?\nThat's 4 words.",
                Input = ["climb the old tower"],
                MustContain = ["Split("],
                Hint = "Keep command.Split(' ') in a string[], and print that array's Length.",
                Solution = """
                    Console.WriteLine("What will you do?");
                    string command = Console.ReadLine() ?? "";
                    string[] words = command.Split(' ');
                    Console.WriteLine($"That's {words.Length} words.");
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Verb and target",
                Prompt = """
                    Write a program that asks `What will you do?`, splits the answer at spaces, and prints the first word as the verb and the last word as the target. The check types `attack the grey wolf`, so the output should be:

                    ```text
                    What will you do?
                    Verb: attack
                    Target: wolf
                    ```
                    """,
                ExpectedOutput = "What will you do?\nVerb: attack\nTarget: wolf",
                Input = ["attack the grey wolf"],
                MustContain = ["Split(", "Length - 1"],
                Hint = "The first word is words[0], and the last is words[words.Length - 1].",
                Solution = """
                    Console.WriteLine("What will you do?");
                    string command = Console.ReadLine() ?? "";
                    string[] words = command.Split(' ');

                    Console.WriteLine($"Verb: {words[0]}");
                    Console.WriteLine($"Target: {words[words.Length - 1]}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the shopping note",
                Prompt = """
                    Without looking back, write a program that splits `string note = "rope;torch;bread;salt";` at the semicolons, then prints how many items there are and the items joined with ` + `:

                    ```text
                    4 items
                    rope + torch + bread + salt
                    ```
                    """,
                ExpectedOutput = "4 items\nrope + torch + bread + salt",
                MustContain = ["Split(", "string.Join("],
                MustNotContain = ["rope + torch"],
                Hint = "Split(';') gives the array. Its Length is the count, and string.Join(\" + \", ...) builds the second line.",
                Solution = """
                    string note = "rope;torch;bread;salt";
                    string[] items = note.Split(';');

                    Console.WriteLine($"{items.Length} items");
                    Console.WriteLine(string.Join(" + ", items));
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Too many spaces",
                Prompt = """
                    Players hit the space bar too often. Write a program that asks `Command?`, splits the answer at spaces without keeping empty pieces, and prints each word in square brackets, all on one line. The check types `  go   north `, so the output should be:

                    ```text
                    Command?
                    [go][north]
                    ```
                    """,
                ExpectedOutput = "Command?\n[go][north]",
                Input = ["  go   north "],
                MustContain = ["StringSplitOptions.RemoveEmptyEntries"],
                Hint = "Split(' ', StringSplitOptions.RemoveEmptyEntries) leaves out the empty pieces. Print each word with Console.Write, then end the line.",
                Solution = """
                    Console.WriteLine("Command?");
                    string typed = Console.ReadLine() ?? "";
                    string[] words = typed.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    foreach (string word in words)
                    {
                        Console.Write($"[{word}]");
                    }
                    Console.WriteLine();
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Read the save",
                Prompt = """
                    A save file keeps the hero on one line, with `|` between the parts: name, class, level and health. This program splits the line. Finish it so it prints the hero's card, with the level after this one worked out from the save:

                    ```text
                    Name: Ayla
                    Class: ranger
                    Level: 7, next is 8
                    Health: 120
                    ```
                    """,
                StarterCode = """
                    string save = "Ayla|ranger|7|120";
                    string[] parts = save.Split('|');
                    // Print the card from the parts.
                    """,
                ExpectedOutput = "Name: Ayla\nClass: ranger\nLevel: 7, next is 8\nHealth: 120",
                MustContain = ["parts[3]", "int.Parse(parts[2])"],
                MustNotContain = ["Name: Ayla"],
                Hint = "parts[0] is the name and parts[3] the health. The level is text, so int.Parse(parts[2]) turns it into a number you can add 1 to.",
                Solution = """
                    string save = "Ayla|ranger|7|120";
                    string[] parts = save.Split('|');
                    int level = int.Parse(parts[2]);

                    Console.WriteLine($"Name: {parts[0]}");
                    Console.WriteLine($"Class: {parts[1]}");
                    Console.WriteLine($"Level: {level}, next is {level + 1}");
                    Console.WriteLine($"Health: {parts[3]}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e8",
                Tier = ExerciseTier.Stretch,
                Title = "A method that counts words",
                Prompt = """
                    Write a method `int CountWords(string text)` at the bottom of the file that gives back how many words `text` holds, ignoring extra spaces. Use it to print the counts for `the old mill`, `  wolves   at  dusk ` and `hello`:

                    ```text
                    3
                    3
                    1
                    ```
                    """,
                ExpectedOutput = "3\n3\n1",
                MustContain = ["int CountWords(string text)", "RemoveEmptyEntries"],
                Hint = "Split with StringSplitOptions.RemoveEmptyEntries, and give back the array's Length.",
                Solution = """
                    Console.WriteLine(CountWords("the old mill"));
                    Console.WriteLine(CountWords("  wolves   at  dusk "));
                    Console.WriteLine(CountWords("hello"));

                    int CountWords(string text) => text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
                    """,
            },
            new Exercise
            {
                Id = "1.9.5.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The loot line",
                Prompt = """
                    A loot line lists what a boar dropped and how many: `pelt:2,tusk:1,meat:3`. Write a program that splits it at the commas, then splits each piece at its colon, and prints each item with its count, then the total number of things:

                    ```text
                    2 x pelt
                    1 x tusk
                    3 x meat
                    6 things in all
                    ```
                    """,
                ExpectedOutput = "2 x pelt\n1 x tusk\n3 x meat\n6 things in all",
                MustContain = ["Split(", "int.Parse("],
                MustNotContain = ["2 x pelt"],
                Hint = "Inside a foreach over the entries, entry.Split(':') gives the name at index 0 and the count, as text, at index 1. Parse the count and add it to a running total.",
                Solution = """
                    string loot = "pelt:2,tusk:1,meat:3";
                    string[] entries = loot.Split(',');
                    int total = 0;

                    foreach (string entry in entries)
                    {
                        string[] parts = entry.Split(':');
                        int count = int.Parse(parts[1]);
                        Console.WriteLine($"{count} x {parts[0]}");
                        total += count;
                    }

                    Console.WriteLine($"{total} things in all");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.5.d1",
                Prompt = """
                    The compiler reports **CS0029**, `Cannot implicitly convert type 'string[]' to 'string'`, on line 2. Fix it so the program prints:

                    ```text
                    herbs
                    mushrooms
                    ```
                    """,
                BrokenCode = """
                    string basket = "herbs,mushrooms";
                    string pieces = basket.Split(',');
                    Console.WriteLine(pieces[0]);
                    Console.WriteLine(pieces[1]);
                    """,
                ExpectedOutput = "herbs\nmushrooms",
                Hint = "Split gives back an array of strings. What type does a variable need to hold one?",
                Solution = """
                    string basket = "herbs,mushrooms";
                    string[] pieces = basket.Split(',');
                    Console.WriteLine(pieces[0]);
                    Console.WriteLine(pieces[1]);
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.5.d2",
                Prompt = """
                    When the player types just `look`, this program crashes with `Index was outside the bounds of the array.` Make it print `You look at the map.` when there's a second word, like `map`, and `You look around.` when there isn't. The check types `look`, so the output should be:

                    ```text
                    Command?
                    You look around.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine("Command?");
                    string typed = Console.ReadLine() ?? "";
                    string[] words = typed.Split(' ');

                    Console.WriteLine($"You look at the {words[1]}.");
                    """,
                ExpectedOutput = "Command?\nYou look around.",
                Input = ["look"],
                Hint = "Splitting look gives an array of one word, so there's no index 1. Check words.Length before reading words[1].",
                Solution = """
                    Console.WriteLine("Command?");
                    string typed = Console.ReadLine() ?? "";
                    string[] words = typed.Split(' ');

                    if (words.Length > 1)
                    {
                        Console.WriteLine($"You look at the {words[1]}.");
                    }
                    else
                    {
                        Console.WriteLine("You look around.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What type does Split give back?",
                null,
                ["string[], an array of strings", "string", "char", "int"],
                0,
                "Split can't know how many pieces there'll be, so it always gives back an array, even of one piece."),
            new QuizQuestion(
                "What does this print?",
                "string[] letters = \"a b c\".Split(' ');\nConsole.WriteLine(string.Join(\"-\", letters));",
                ["a-b-c", "-a-b-c-", "a b c", "abc"],
                0,
                "Split takes the spaces out and gives a, b and c. Join puts a dash between each pair."),
            new QuizQuestion(
                "What is the separator in \"Ayla|ranger|7\"?",
                null,
                ["The | character", "The letters", "The 7", "There isn't one"],
                0,
                "The separator is what sits between the items. Here it's |, so Split('|') gives Ayla, ranger and 7."),
            new QuizQuestion(
                "What does this print?",
                "string[] parts = \"a,,b\".Split(',');\nConsole.WriteLine(parts.Length);",
                ["3", "2", "4", "1"],
                0,
                "Two commas make three pieces. The middle one is empty, because there's nothing between the commas."),
            new QuizQuestion(
                "How do you stop Split giving you empty pieces?",
                null,
                ["Add StringSplitOptions.RemoveEmptyEntries", "Join the pieces first", "Use a char instead of a string", "Split the text twice"],
                0,
                "text.Split(' ', StringSplitOptions.RemoveEmptyEntries) leaves out every empty piece, wherever the extra separators were."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.5.c1", "What does Split do?", "It cuts a string at every separator and gives back the pieces as a string[]. The separators are thrown away."),
            new RecapCard("1.9.5.c2", "What does string.Join(\", \", names) do?", "It joins the array's strings into one string, with \", \" between each pair."),
            new RecapCard("1.9.5.c3", "Why might Split give you empty pieces?", "Two separators in a row have nothing between them. StringSplitOptions.RemoveEmptyEntries leaves those out."),
        ],
    };

    private static LessonContent ReplacingText() => new()
    {
        LessonId = "1.9.6",
        Concept = """
            `Replace` swaps every copy of one piece of text for another. It's how a game fills a name into a letter, hides a word, or turns the symbols of a map into a picture.

            Look at what Replace has in common with ToUpper, Trim and Substring: none of them changes the string you use them on. They all give back a new one. That's because strings in C# are **immutable**: once a string has been made, it can never change. Not one character of it.

            Think of words carved in stone. You can't change the carving, but you can carve a new stone with the change made, and use that one instead.

            ```
            string greeting = "Welcome, HERO!";
            string mine = greeting.Replace("HERO", "Ayla");

            Console.WriteLine(greeting);
            Console.WriteLine(mine);
            ```

            ```text
            Welcome, HERO!
            Welcome, Ayla!
            ```

            **Piece by piece:**

            - `greeting.Replace("HERO", "Ayla")` looks for every `HERO` in greeting, and builds a new string with `Ayla` in each place.
            - The new string goes into `mine`.
            - `greeting` still says `HERO`, because nothing can change it.

            **Changing what a variable holds.** A variable isn't the string itself: it holds one. To "change" the text in a variable, make the new string and put it in the same variable:

            ```
            greeting = greeting.Replace("HERO", "Ayla");
            ```

            The old string is swapped for a new one, the way `gold = gold + 5;` puts a new number in `gold`. `+=` on a string works the same way: `name += "!"` makes a new string and puts that in `name`.

            **The rules:**

            1. Replace swaps every match, not just the first.
            2. It's case-sensitive: `Replace("hero", "Ayla")` doesn't touch `HERO`.
            3. If there's nothing to replace, you get the same text back.
            4. Replacing with empty text, `""`, removes the text.
            5. It works with chars too: `Replace('.', '#')`. Both must be chars, or both strings.
            6. Keep the result. On its own line, `greeting.Replace("HERO", "Ayla");` does nothing useful.

            **Common mistakes:**

            - Calling Replace and not keeping the result. There's no error, so nothing warns you: the program runs, and the text comes out unchanged.
            - Trying to change a character in place: `greeting[0] = 'w';` is **CS0200**, from lesson 1.9.1, because a string's characters can't be changed. Make a new string instead.
            - Getting the capitals wrong, so nothing matches and nothing is replaced.
            """,
        UnderTheHood = """
            Why would strings be made so they can't change? Because so much code shares them. When you pass a name to a method, or put it in an array, the text isn't copied: both places use the same string. If one of them could change it, the other would find its text had changed behind its back. Since nothing can change a string, sharing it is always safe.

            The price is that every change makes a new string. Replace builds a fresh one with the swaps made, and the old one is tidied away once nothing uses it any more. For a line of text, that costs nothing worth worrying about. Building long text a little at a time, in a loop that goes round thousands of times, means thousands of new strings, and lesson 1.9.12 shows the tool made for that job.

            Replace scans the text from the start. Each time it finds a match, it moves past it before looking again, so new text is never replaced a second time: `"aaa".Replace("a", "aa")` gives `"aaaaaa"`, not a string that grows for ever.
            """,
        Examples =
        [
            new WorkedExample(
                "Filling in a name",
                """
                string letter = "Dear HERO, the village needs you. Come quickly, HERO!";
                string sent = letter.Replace("HERO", "Bram");

                Console.WriteLine(sent);
                Console.WriteLine(letter);
                """,
                """
                This prints `Dear Bram, the village needs you. Come quickly, Bram!`, then the letter again with `HERO` in both places.

                Replace swapped both copies of `HERO`, not just the first. The new letter is in `sent`; `letter` is unchanged, so the same letter could be filled in for another hero.

                **Try this:** add a second line that fills the letter in for `Wren`, from `letter`, and print that too.
                """),
            new WorkedExample(
                "Keeping the result",
                """
                string status = "Ayla is hungry.";
                status.Replace("hungry", "fed");
                Console.WriteLine(status);

                status = status.Replace("hungry", "fed");
                Console.WriteLine(status);
                """,
                """
                This prints `Ayla is hungry.` and then `Ayla is fed.`

                Line 2 makes the new string and throws it away, so line 3 still prints the old one. Line 5 puts the new string back into `status`, and from then on `status` holds `Ayla is fed.`

                **Try this:** add `status += " Very fed.";` before the last line. `+=` makes a new string too, and puts it in the variable.
                """),
            new WorkedExample(
                "A map in pictures",
                """
                string row = "#..D..#";
                string drawn = row.Replace('#', '|').Replace('.', ' ').Replace("D", "[]");
                Console.WriteLine(drawn);
                """,
                """
                This prints `|  []  |`.

                The three Replaces are chained, so each works on the result of the one before. The first two swap one char for another. The last swaps the string `"D"` for the longer string `"[]"`, a door, which needs strings: a char can only ever be one character.

                **Try this:** add a `.Replace("|", "||")` to the end of the chain, for thicker walls.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string spell = "frost bolt";
                spell.ToUpper();
                spell.Replace("bolt", "nova");
                Console.WriteLine(spell);
                """,
                "What does this print?",
                ["frost bolt", "FROST NOVA", "frost nova", "FROST BOLT"],
                0,
                "Both methods give back new strings, and neither is kept. spell can't change, so it's still frost bolt."),
            new PredictQuestion(
                """
                string code = "a-b-c";
                Console.WriteLine(code.Replace("-", ""));
                """,
                "What does this print?",
                ["abc", "a b c", "a-b-c", "-"],
                0,
                "Every dash is replaced with empty text, which removes them all."),
            new PredictQuestion(
                """
                string words = "Hello, hero";
                Console.WriteLine(words.Replace("H", "J"));
                """,
                "What does this print?",
                ["Jello, hero", "Jello, jero", "Hello, hero", "Jello, Jero"],
                0,
                "Replace is case-sensitive. Only the capital H matches; the small h in hero doesn't."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Fill in the poster",
                Prompt = """
                    Write a program with `string poster = "WANTED: NAME, for stealing a goat.";` that replaces `NAME` with `Grimble` and prints:

                    ```text
                    WANTED: Grimble, for stealing a goat.
                    ```
                    """,
                ExpectedOutput = "WANTED: Grimble, for stealing a goat.",
                MustContain = ["Replace("],
                MustNotContain = ["WANTED: Grimble"],
                Hint = "Replace takes the text to find first, then the text to put in its place.",
                Solution = """
                    string poster = "WANTED: NAME, for stealing a goat.";
                    Console.WriteLine(poster.Replace("NAME", "Grimble"));
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Keep the result",
                Prompt = """
                    This program should print `The door is open.`, but it prints `The door is locked.` The Replace works, but its result isn't kept. Fix it so it prints:

                    ```text
                    The door is open.
                    ```
                    """,
                StarterCode = """
                    string door = "The door is locked.";
                    door.Replace("locked", "open");
                    Console.WriteLine(door);
                    """,
                ExpectedOutput = "The door is open.",
                MustContain = ["Replace("],
                MustNotContain = ["\"The door is open.\""],
                Hint = "Put the new string back in the variable: door = door.Replace(...);",
                Solution = """
                    string door = "The door is locked.";
                    door = door.Replace("locked", "open");
                    Console.WriteLine(door);
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e3",
                Tier = ExerciseTier.Core,
                Title = "No more dashes",
                Prompt = """
                    Write a program that takes every dash out of `string code = "EM-BER-FALL";` by replacing `-` with empty text, and prints:

                    ```text
                    EMBERFALL
                    ```
                    """,
                ExpectedOutput = "EMBERFALL",
                MustContain = ["Replace("],
                MustNotContain = ["\"EMBERFALL\""],
                Hint = "Replacing with \"\" removes: code.Replace(\"-\", \"\").",
                Solution = """
                    string code = "EM-BER-FALL";
                    Console.WriteLine(code.Replace("-", ""));
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Water on the map",
                Prompt = """
                    In the map row `string row = "#.~~.#";`, a `~` is water and a `.` is floor. Using chars, replace each `~` with `w` and each `.` with a space, and print the new row:

                    ```text
                    # ww #
                    ```
                    """,
                ExpectedOutput = "# ww #",
                MustContain = ["Replace('~', 'w')", "Replace('.', ' ')"],
                Hint = "Chain two Replaces, each with two chars in single quotes.",
                Solution = """
                    string row = "#.~~.#";
                    Console.WriteLine(row.Replace('~', 'w').Replace('.', ' '));
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the polite parrot",
                Prompt = """
                    Without looking back, write a program that asks `What does the parrot hear?`, and repeats the answer with every `rats` replaced by `[squawk]`. The check types `rats in the cellar, more rats in the attic`, so the output should be:

                    ```text
                    What does the parrot hear?
                    [squawk] in the cellar, more [squawk] in the attic
                    ```
                    """,
                ExpectedOutput = "What does the parrot hear?\n[squawk] in the cellar, more [squawk] in the attic",
                Input = ["rats in the cellar, more rats in the attic"],
                MustContain = ["Replace("],
                Hint = "Read the line, then print heard.Replace(\"rats\", \"[squawk]\"). Replace swaps every match, not just the first.",
                Solution = """
                    Console.WriteLine("What does the parrot hear?");
                    string heard = Console.ReadLine() ?? "";
                    Console.WriteLine(heard.Replace("rats", "[squawk]"));
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The battle cry",
                Prompt = """
                    Write a program that asks `Your name?`, then fills it into the battle cry `For NAME and Emberfall!`, with the name in upper case. The check types `Wren`, so the output should be:

                    ```text
                    Your name?
                    For WREN and Emberfall!
                    ```
                    """,
                ExpectedOutput = "Your name?\nFor WREN and Emberfall!",
                Input = ["Wren"],
                MustContain = ["Replace(", "ToUpper()"],
                Hint = "Keep the cry in a variable, then replace \"NAME\" with name.ToUpper().",
                Solution = """
                    Console.WriteLine("Your name?");
                    string name = Console.ReadLine() ?? "";
                    string cry = "For NAME and Emberfall!";
                    cry = cry.Replace("NAME", name.ToUpper());
                    Console.WriteLine(cry);
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The lost change",
                Prompt = """
                    This program fills in a quest letter one Replace at a time, but one change gets lost along the way. Fix it so all three changes stick, and it prints:

                    ```text
                    Bring 3 wolf pelts to Marta at the mill.
                    ```
                    """,
                StarterCode = """
                    string letter = "Bring COUNT ITEM to GIVER at the mill.";
                    string filled = letter.Replace("COUNT", "3");
                    filled = letter.Replace("ITEM", "wolf pelts");
                    filled = filled.Replace("GIVER", "Marta");
                    Console.WriteLine(filled);
                    """,
                ExpectedOutput = "Bring 3 wolf pelts to Marta at the mill.",
                MustNotContain = ["Bring 3 wolf pelts"],
                Hint = "Trace it line by line. Which line starts again from letter, the original, instead of from filled?",
                Solution = """
                    string letter = "Bring COUNT ITEM to GIVER at the mill.";
                    string filled = letter.Replace("COUNT", "3");
                    filled = filled.Replace("ITEM", "wolf pelts");
                    filled = filled.Replace("GIVER", "Marta");
                    Console.WriteLine(filled);
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Counting spaces",
                Prompt = """
                    Here's a trick: removing something and comparing the lengths tells you how many there were. Write a program that counts the spaces in `string line = "The old road winds north through the hills";` that way, and prints:

                    ```text
                    7 spaces
                    ```
                    """,
                ExpectedOutput = "7 spaces",
                MustContain = ["Replace(", ".Length"],
                MustNotContain = ["7"],
                Hint = "line.Replace(\" \", \"\") is the line with no spaces. How much shorter is it than line?",
                Solution = """
                    string line = "The old road winds north through the hills";
                    string squashed = line.Replace(" ", "");
                    Console.WriteLine($"{line.Length - squashed.Length} spaces");
                    """,
            },
            new Exercise
            {
                Id = "1.9.6.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The secret message",
                Prompt = """
                    A spy writes messages with the vowels swapped for digits: 1 is a, 2 is e, 3 is i, 4 is o and 5 is u. Write a method `string Decode(string message)` at the bottom of the file that gives back the message with each digit turned back into its vowel. Use it to decode `M22t 1t th2 m3ll` and `Br3ng 1 l1nt2rn`:

                    ```text
                    Meet at the mill
                    Bring a lantern
                    ```
                    """,
                ExpectedOutput = "Meet at the mill\nBring a lantern",
                MustContain = ["string Decode(string message)", "Replace("],
                MustNotContain = ["Meet at", "Bring a"],
                Hint = "Chain five Replaces, one for each digit: message.Replace('1', 'a').Replace('2', 'e') and so on, and return the result.",
                Solution = """
                    Console.WriteLine(Decode("M22t 1t th2 m3ll"));
                    Console.WriteLine(Decode("Br3ng 1 l1nt2rn"));

                    string Decode(string message)
                    {
                        return message.Replace('1', 'a').Replace('2', 'e').Replace('3', 'i').Replace('4', 'o').Replace('5', 'u');
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.6.d1",
                Prompt = """
                    This program should fill in the hero's name, but it prints `Thank you, Hero!` unchanged. Fix it so it prints:

                    ```text
                    Thank you, Cole!
                    ```
                    """,
                BrokenCode = """
                    string thanks = "Thank you, Hero!";
                    thanks = thanks.Replace("hero", "Cole");
                    Console.WriteLine(thanks);
                    """,
                ExpectedOutput = "Thank you, Cole!",
                Hint = "The result is kept, so look at what Replace is searching for. Does it match the text exactly, capitals and all?",
                Solution = """
                    string thanks = "Thank you, Hero!";
                    thanks = thanks.Replace("Hero", "Cole");
                    Console.WriteLine(thanks);
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.6.d2",
                Prompt = """
                    The compiler reports **CS0200**, `Property or indexer 'string.this[int]' cannot be assigned to -- it is read only`, on line 2. Strings are immutable, so make a new one with Replace instead. It should print:

                    ```text
                    Mossgate
                    ```
                    """,
                BrokenCode = """
                    string town = "Bossgate";
                    town[0] = 'M';
                    Console.WriteLine(town);
                    """,
                ExpectedOutput = "Mossgate",
                Hint = "There's only one B in Bossgate, so replacing 'B' with 'M' changes just that one. Keep the result in town.",
                Solution = """
                    string town = "Bossgate";
                    town = town.Replace('B', 'M');
                    Console.WriteLine(town);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does immutable mean?",
                null,
                ["Unable to change after it's made", "Unable to be read", "Always in upper case", "Able to hold any type of value"],
                0,
                "Strings are immutable. Their methods never change them: they give back new strings."),
            new QuizQuestion(
                "What does this print?",
                "string spell = \"fire\";\nspell.Replace(\"fire\", \"ice\");\nConsole.WriteLine(spell);",
                ["fire", "ice", "fireice", "An error"],
                0,
                "Replace gives back a new string, and line 2 doesn't keep it. spell still holds fire."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(\"a.b.c\".Replace(\".\", \"!\"));",
                ["a!b!c", "a!b.c", "a.b.c", "!"],
                0,
                "Replace swaps every match, not just the first."),
            new QuizQuestion(
                "Which line removes every space from text?",
                null,
                ["text = text.Replace(\" \", \"\");", "text.Trim();", "text = text.Replace(\" \", \" \");", "text[0] = ' ';"],
                0,
                "Replacing with empty text removes, and keeping the result in text makes it stick. Trim only cuts the ends."),
            new QuizQuestion(
                "Why is it useful that strings are immutable?",
                null,
                ["A string can be shared safely, because nothing can change it behind your back", "It makes strings shorter", "It lets you change one character at a time", "It makes == compare capitals"],
                0,
                "Lots of code can use the same string at once. If strings could change, one part of a program could spoil another's text."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.6.c1", "What does text.Replace(\"a\", \"b\") do?", "It gives back a new string with every a swapped for b. text itself doesn't change."),
            new RecapCard("1.9.6.c2", "What does immutable mean?", "Unable to change once made. Strings are immutable: their methods give back new strings."),
            new RecapCard("1.9.6.c3", "How do you make a variable hold the replaced text?", "Put the result back in it: text = text.Replace(\"old\", \"new\");"),
        ],
    };

    private static LessonContent ComparingTextProperly() => new()
    {
        LessonId = "1.9.7",
        Concept = """
            Since lesson 1.4.9, you've compared typed text by lowering it first: `answer.ToLower() == "yes"`. That works, but it has two weak spots. It makes a copy of the text just to compare it. And ToLower follows the language settings of the device: on a phone set to Turkish, the small form of `I` is `ı`, a dotless i, so `"QUIT".ToLower()` gives `quıt`, which is never equal to `quit`. Your game would refuse to quit for a whole country's players.

            C# has a better way: say exactly how to compare. An **ordinal comparison** compares text character by character, by the number each character is stored as, so it gives the same answer on every device, wherever it is. Think of matching keys by their exact cut rather than by how they look: there's nothing to argue about.

            **Equal, ignoring capitals:**

            ```
            string answer = "YES";
            bool agreed = answer.Equals("yes", StringComparison.OrdinalIgnoreCase);
            Console.WriteLine(agreed);
            ```

            ```text
            True
            ```

            **Piece by piece:**

            - `answer.Equals("yes", ...)` asks whether `answer` is equal to `"yes"`, and gives back a bool.
            - `StringComparison.OrdinalIgnoreCase` says how to compare: character by character, treating capital and small letters as the same.
            - `StringComparison.Ordinal` would compare exactly, capitals and all, the same way `==` does.

            There's also a form that belongs to the string type, handy when you have two variables: `string.Equals(first, second, StringComparison.OrdinalIgnoreCase)`.

            **Searching works the same way.** Contains, StartsWith, EndsWith, IndexOf and Replace all take a StringComparison at the end: `command.StartsWith("go ", StringComparison.OrdinalIgnoreCase)` is true for `go north`, `GO north` and `Go North`.

            **Which comes first?** `<` and `>` don't work on strings. To put two strings in order, use `string.Compare(first, second, StringComparison.OrdinalIgnoreCase)`. It gives back a number: below 0 if `first` comes first, 0 if they're equal, and above 0 if `second` comes first. Only whether it's below, equal to or above 0 matters, so always compare it with 0.

            **The rules:**

            1. For anything the player typed, such as commands, answers and names, use `StringComparison.OrdinalIgnoreCase`.
            2. For exact things, such as an item's ID or a label in a save file, use `StringComparison.Ordinal`, or `==`, which compares the same way.
            3. Name the comparison every time you can. It makes clear what you meant, and the answer is the same everywhere.

            **Common mistakes:**

            - Using `<` on strings: `if (first < second)` is **CS0019**, `Operator '<' cannot be applied to operands of type 'string' and 'string'`. Use string.Compare.
            - Expecting string.Compare to give exactly 1 or -1. It can give any number above or below 0. Test with `< 0` and `> 0`.
            - Leaving out `StringComparison.`: on its own, `OrdinalIgnoreCase` is **CS0103**, `The name 'OrdinalIgnoreCase' does not exist in the current context`.
            """,
        UnderTheHood = """
            Every character is stored as a number. An ordinal comparison just compares those numbers, one character after another, and stops at the first difference. There are no language rules in it, so there are no surprises.

            Capital letters have smaller numbers than small letters: `A` to `Z` are 65 to 90, and `a` to `z` are 97 to 122. So with `StringComparison.Ordinal`, `Zed` comes before `apple`, because 90 is less than 97. OrdinalIgnoreCase treats each letter as its capital before comparing, so `apple` comes first, as you'd expect.

            Without a StringComparison, some methods compare by the language settings of the device instead, the way a person sorting names in that language would. `==`, Equals and Contains are ordinal; IndexOf, StartsWith and EndsWith with a string, and string.Compare without a StringComparison, follow the language settings. Naming the comparison means you never have to remember which is which.

            Lesson 1.11.10 looks at these language settings, which C# calls cultures, and when they're exactly what you want, such as for showing numbers and dates to people.
            """,
        Examples =
        [
            new WorkedExample(
                "Yes, any way they type it",
                """
                string[] answers = ["yes", "YES", "Yes", "yes please"];

                foreach (string answer in answers)
                {
                    bool agreed = answer.Equals("yes", StringComparison.OrdinalIgnoreCase);
                    Console.WriteLine($"{answer}: {agreed}");
                }
                """,
                """
                This prints `yes: True`, `YES: True`, `Yes: True` and `yes please: False`.

                OrdinalIgnoreCase treats capitals and small letters as the same, so the first three are all equal to `yes`. The last one has more characters, so it isn't equal, whatever its capitals.

                **Try this:** change OrdinalIgnoreCase to Ordinal. Only the first answer is still True.
                """),
            new WorkedExample(
                "Commands in any case",
                """
                string command = "GO North";

                if (command.StartsWith("go ", StringComparison.OrdinalIgnoreCase))
                {
                    string way = command.Substring(3);
                    Console.WriteLine($"You head {way}.");
                }

                Console.WriteLine(command.Contains("north", StringComparison.OrdinalIgnoreCase));
                Console.WriteLine(command.Contains("north", StringComparison.Ordinal));
                """,
                """
                This prints `You head North.`, then `True` and `False`.

                StartsWith with OrdinalIgnoreCase accepts `GO `, so the program cuts the direction off with Substring, from lesson 1.9.4. The two Contains lines show the difference the comparison makes: ignoring case, `north` is in there; comparing exactly, it isn't, because the text says `North`.

                **Try this:** change the command to `"go west"`. Everything still works, because nothing depends on the capitals.
                """),
            new WorkedExample(
                "Which comes first?",
                """
                string first = "ash";
                string second = "Bram";

                if (string.Compare(first, second, StringComparison.Ordinal) < 0)
                {
                    Console.WriteLine($"Ordinal: {first} comes first.");
                }
                else
                {
                    Console.WriteLine($"Ordinal: {second} comes first.");
                }

                if (string.Compare(first, second, StringComparison.OrdinalIgnoreCase) < 0)
                {
                    Console.WriteLine($"Ignoring case: {first} comes first.");
                }
                else
                {
                    Console.WriteLine($"Ignoring case: {second} comes first.");
                }
                """,
                """
                This prints `Ordinal: Bram comes first.` and then `Ignoring case: ash comes first.`

                With Ordinal, the capital B (66) is a smaller number than the small a (97), so Bram comes first. Ignoring case, the comparison is A against B, and ash comes first, as it would in a dictionary.

                **Try this:** change `first` to `"Ash"`, with a capital. Now both comparisons agree.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Mage".Equals("MAGE", StringComparison.OrdinalIgnoreCase));
                """,
                "What does this print?",
                ["True", "False", "MAGE", "An error"],
                0,
                "OrdinalIgnoreCase treats capital and small letters as the same, so Mage and MAGE are equal."),
            new PredictQuestion(
                """
                Console.WriteLine("Mage".Equals("MAGE", StringComparison.Ordinal));
                """,
                "What does this print?",
                ["False", "True", "Mage", "An error"],
                0,
                "Ordinal compares exactly. The a, g and e are small in one and capital in the other."),
            new PredictQuestion(
                """
                string a = "wolf";
                string b = "Wolf";
                Console.WriteLine(string.Compare(a, b, StringComparison.OrdinalIgnoreCase) == 0);
                """,
                "What does this print?",
                ["True", "False", "0", "-1"],
                0,
                "Ignoring case, wolf and Wolf are equal, so Compare gives 0, and 0 == 0 is true."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Equal, any case",
                Prompt = """
                    Write a program with `string typed = "QUIT";` that uses Equals with StringComparison.OrdinalIgnoreCase to check it against `quit`. Print `Goodbye!` if it matches, and `Keep playing.` if it doesn't:

                    ```text
                    Goodbye!
                    ```
                    """,
                ExpectedOutput = "Goodbye!",
                MustContain = ["Equals(", "StringComparison.OrdinalIgnoreCase", "else"],
                MustNotContain = ["ToLower", "ToUpper"],
                Hint = "Equals takes the text to compare with, then the StringComparison. It gives back a bool, so it can be the if's whole condition.",
                Solution = """
                    string typed = "QUIT";

                    if (typed.Equals("quit", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("Goodbye!");
                    }
                    else
                    {
                        Console.WriteLine("Keep playing.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Out with ToLower",
                Prompt = """
                    This program compares by lowering the answer first. Change it to use Equals with `StringComparison.OrdinalIgnoreCase` instead, with no ToLower at all. The check types `Ember`, so the output should be:

                    ```text
                    Password?
                    The gate swings open.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Password?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer.ToLower() == "ember")
                    {
                        Console.WriteLine("The gate swings open.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
                ExpectedOutput = "Password?\nThe gate swings open.",
                Input = ["Ember"],
                MustContain = ["StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["ToLower"],
                Hint = "Only the condition changes: ask whether answer Equals the password, with StringComparison.OrdinalIgnoreCase.",
                Solution = """
                    Console.WriteLine("Password?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer.Equals("ember", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("The gate swings open.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Go, in any case",
                Prompt = """
                    Write a program that asks `Command?` and prints `You set off.` if the answer starts with `go ` in any case, and `You wait.` otherwise. Use StartsWith with StringComparison.OrdinalIgnoreCase. The check types `GO west`, so the output should be:

                    ```text
                    Command?
                    You set off.
                    ```
                    """,
                ExpectedOutput = "Command?\nYou set off.",
                Input = ["GO west"],
                MustContain = ["StartsWith(", "StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["ToLower", "ToUpper"],
                Hint = "The StringComparison goes after the text to look for: command.StartsWith(\"go \", StringComparison.OrdinalIgnoreCase).",
                Solution = """
                    Console.WriteLine("Command?");
                    string command = Console.ReadLine() ?? "";

                    if (command.StartsWith("go ", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("You set off.");
                    }
                    else
                    {
                        Console.WriteLine("You wait.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Exact IDs",
                Prompt = """
                    Item IDs must match exactly, capitals and all. Write a program with `string wanted = "SWD-01";` and `string[] ids = ["swd-01", "SWD-01", "SHD-02"];` that prints each ID and whether it matches `wanted` exactly, using Equals with StringComparison.Ordinal:

                    ```text
                    swd-01: False
                    SWD-01: True
                    SHD-02: False
                    ```
                    """,
                ExpectedOutput = "swd-01: False\nSWD-01: True\nSHD-02: False",
                MustContain = ["StringComparison.Ordinal)", "foreach ("],
                MustNotContain = ["True", "False"],
                Hint = "Inside a foreach over ids, id.Equals(wanted, StringComparison.Ordinal) gives the True or False to print.",
                Solution = """
                    string wanted = "SWD-01";
                    string[] ids = ["swd-01", "SWD-01", "SHD-02"];

                    foreach (string id in ids)
                    {
                        bool match = id.Equals(wanted, StringComparison.Ordinal);
                        Console.WriteLine($"{id}: {match}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the vault",
                Prompt = """
                    Without looking back, write a program that asks `Speak the word:` and prints `The vault opens.` when the answer is `emberlight`, in any case and with any spaces round it, and `Silence.` otherwise. Trim the answer, then use Equals with StringComparison.OrdinalIgnoreCase. The check types `  EmberLight `, so the output should be:

                    ```text
                    Speak the word:
                    The vault opens.
                    ```
                    """,
                ExpectedOutput = "Speak the word:\nThe vault opens.",
                Input = ["  EmberLight "],
                MustContain = ["Trim()", "StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["ToLower", "ToUpper"],
                Hint = "Chain them: answer.Trim().Equals(\"emberlight\", StringComparison.OrdinalIgnoreCase).",
                Solution = """
                    Console.WriteLine("Speak the word:");
                    string answer = Console.ReadLine() ?? "";

                    if (answer.Trim().Equals("emberlight", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("The vault opens.");
                    }
                    else
                    {
                        Console.WriteLine("Silence.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "In alphabetical order",
                Prompt = """
                    Write a program that asks for two hero names and prints them in alphabetical order, ignoring capitals. Use string.Compare with StringComparison.OrdinalIgnoreCase. The check types `wren` and then `Ayla`, so the output should be:

                    ```text
                    First name?
                    Second name?
                    In order: Ayla, wren
                    ```
                    """,
                ExpectedOutput = "First name?\nSecond name?\nIn order: Ayla, wren",
                Input = ["wren", "Ayla"],
                MustContain = ["string.Compare(", "StringComparison.OrdinalIgnoreCase"],
                Hint = "string.Compare(first, second, StringComparison.OrdinalIgnoreCase) is below 0 when first comes first. Print the two names in one order or the other.",
                Solution = """
                    Console.WriteLine("First name?");
                    string first = Console.ReadLine() ?? "";
                    Console.WriteLine("Second name?");
                    string second = Console.ReadLine() ?? "";

                    if (string.Compare(first, second, StringComparison.OrdinalIgnoreCase) <= 0)
                    {
                        Console.WriteLine($"In order: {first}, {second}");
                    }
                    else
                    {
                        Console.WriteLine($"In order: {second}, {first}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Capitals first",
                Prompt = """
                    This program won't compile: `<` doesn't work on strings, so the compiler reports **CS0019**. Use string.Compare with StringComparison.Ordinal instead. With an ordinal comparison, capitals come before small letters, so it should print:

                    ```text
                    ARROW comes before arrow.
                    ```
                    """,
                StarterCode = """
                    string a = "arrow";
                    string b = "ARROW";

                    if (a < b)
                    {
                        Console.WriteLine($"{a} comes before {b}.");
                    }
                    else
                    {
                        Console.WriteLine($"{b} comes before {a}.");
                    }
                    """,
                ExpectedOutput = "ARROW comes before arrow.",
                MustContain = ["string.Compare(", "StringComparison.Ordinal)"],
                Hint = "a < b becomes string.Compare(a, b, StringComparison.Ordinal) < 0.",
                Solution = """
                    string a = "arrow";
                    string b = "ARROW";

                    if (string.Compare(a, b, StringComparison.Ordinal) < 0)
                    {
                        Console.WriteLine($"{a} comes before {b}.");
                    }
                    else
                    {
                        Console.WriteLine($"{b} comes before {a}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Known commands",
                Prompt = """
                    The game knows these commands: `string[] commands = ["look", "take", "go", "rest"];`. Write a program that asks `Command?`, takes the first word of the answer (split at spaces, leaving out empty pieces), and checks it against every known command with a foreach loop and Equals with StringComparison.OrdinalIgnoreCase. Print `Known command: take`, with the command as the game spells it, or `Unknown command: dance`, with the word as it was typed. The check types `TAKE lantern`, so the output should be:

                    ```text
                    Command?
                    Known command: take
                    ```
                    """,
                ExpectedOutput = "Command?\nKnown command: take",
                Input = ["TAKE lantern"],
                MustContain = ["foreach (", "StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["ToLower", "ToUpper"],
                Hint = "Start with string known = \"\";. In the loop, when the first word equals a command, keep that command in known. After the loop, known is still \"\" if nothing matched. Check words.Length before reading words[0].",
                Solution = """
                    string[] commands = ["look", "take", "go", "rest"];

                    Console.WriteLine("Command?");
                    string typed = Console.ReadLine() ?? "";
                    string[] words = typed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    string verb = "";
                    if (words.Length > 0)
                    {
                        verb = words[0];
                    }

                    string known = "";
                    foreach (string command in commands)
                    {
                        if (verb.Equals(command, StringComparison.OrdinalIgnoreCase))
                        {
                            known = command;
                        }
                    }

                    if (known != "")
                    {
                        Console.WriteLine($"Known command: {known}");
                    }
                    else
                    {
                        Console.WriteLine($"Unknown command: {verb}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.7.d1",
                Prompt = """
                    The compiler reports **CS0103**, `The name 'OrdinalIgnoreCase' does not exist in the current context`, on line 4. Fix it so the program prints:

                    ```text
                    Welcome back, Ayla.
                    ```
                    """,
                BrokenCode = """
                    string saved = "Ayla";
                    string typed = "AYLA";

                    if (typed.Equals(saved, OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"Welcome back, {saved}.");
                    }
                    """,
                ExpectedOutput = "Welcome back, Ayla.",
                Hint = "OrdinalIgnoreCase belongs to StringComparison, and its name has to say so.",
                Solution = """
                    string saved = "Ayla";
                    string typed = "AYLA";

                    if (typed.Equals(saved, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"Welcome back, {saved}.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.7.d2",
                Prompt = """
                    `Bram` comes before `Wren`, but this program prints `Wren comes first.` string.Compare doesn't promise to give exactly -1. Fix the check so it prints:

                    ```text
                    Bram comes first.
                    ```
                    """,
                BrokenCode = """
                    string a = "Bram";
                    string b = "Wren";

                    if (string.Compare(a, b, StringComparison.Ordinal) == -1)
                    {
                        Console.WriteLine($"{a} comes first.");
                    }
                    else
                    {
                        Console.WriteLine($"{b} comes first.");
                    }
                    """,
                ExpectedOutput = "Bram comes first.",
                Hint = "Compare can give any number below 0 when a comes first. What test is true for all of them?",
                Solution = """
                    string a = "Bram";
                    string b = "Wren";

                    if (string.Compare(a, b, StringComparison.Ordinal) < 0)
                    {
                        Console.WriteLine($"{a} comes first.");
                    }
                    else
                    {
                        Console.WriteLine($"{b} comes first.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an ordinal comparison?",
                null,
                ["Comparing text character by character, by the number each one is stored as, the same on every device", "Comparing text by the language rules of the device", "Comparing the lengths of two strings", "Comparing only the first character"],
                0,
                "Ordinal means by number. Because it ignores language settings, it gives the same answer everywhere."),
            new QuizQuestion(
                "Which StringComparison suits a command the player typed?",
                null,
                ["StringComparison.OrdinalIgnoreCase", "StringComparison.Ordinal", "None: lower it and use <", "None: use == on its own"],
                0,
                "Players type in any case. OrdinalIgnoreCase ignores capitals and gives the same answer on every device."),
            new QuizQuestion(
                "What does string.Compare(a, b, StringComparison.Ordinal) give back when a comes first?",
                null,
                ["A number below 0", "Exactly -1", "true", "0"],
                0,
                "Any number below 0 means a comes first. Always test with < 0, not == -1."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(\"Zed\".Equals(\"zed\", StringComparison.Ordinal));",
                ["False", "True", "zed", "0"],
                0,
                "Ordinal compares exactly, and Z and z are stored as different numbers."),
            new QuizQuestion(
                "Why can answer.ToLower() == \"quit\" go wrong on some phones?",
                null,
                ["ToLower follows the device's language: in Turkish, QUIT lowers to quıt, with a dotless ı", "ToLower changes answer itself", "ToLower doesn't work on typed text", "== can't compare lower-case text"],
                0,
                "Lowering text depends on the language. An ordinal comparison that ignores case doesn't, so it works the same everywhere."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.7.c1", "How do you check two strings are equal, ignoring capitals?", "a.Equals(b, StringComparison.OrdinalIgnoreCase), which gives the same answer on every device."),
            new RecapCard("1.9.7.c2", "What is an ordinal comparison?", "Comparing character by character, by the number each character is stored as, with no language rules."),
            new RecapCard("1.9.7.c3", "How do you put two strings in order?", "string.Compare(a, b, StringComparison.OrdinalIgnoreCase): below 0 means a comes first, 0 means equal, above 0 means b comes first."),
        ],
    };

    private static LessonContent CheckingCharacters() => new()
    {
        LessonId = "1.9.8",
        Concept = """
            Sometimes you need to know what kind of character you're looking at. Is the hero's name only letters? Did the player type a digit? Is this letter a capital? The char type has methods that answer, such as `char.IsDigit` and `char.IsLetter`.

            Think of sorting a bag of game pieces: coins in one pile, gems in another, string in a third. Each method looks at one piece and says whether it belongs in its pile.

            ```
            char key = '7';
            Console.WriteLine(char.IsDigit(key));
            Console.WriteLine(char.IsLetter(key));
            ```

            ```text
            True
            False
            ```

            **Piece by piece:**

            - These methods belong to the char type itself, so they start with `char.`, the way `string.Join` starts with `string.`.
            - The char to check goes in the brackets.
            - Each one gives back a bool.

            **The ones you'll use most:**

            - `char.IsLetter(c)`: a letter, in any alphabet.
            - `char.IsDigit(c)`: a digit, such as 0 to 9.
            - `char.IsLetterOrDigit(c)`: either of those.
            - `char.IsWhiteSpace(c)`: a space, a tab or a line break.
            - `char.IsUpper(c)` and `char.IsLower(c)`: a capital letter, or a small one.
            - `char.IsPunctuation(c)`: a full stop, comma, question mark and the like.

            **Two that give back a new char.** `char.ToUpper(c)` and `char.ToLower(c)` give back the character in upper or lower case. A character with no case, like `7` or `!`, comes back as it was.

            **Checking every character.** To check a whole string, loop over its characters:

            ```
            string name = "Ayla2";
            bool lettersOnly = true;
            foreach (char c in name)
            {
                if (!char.IsLetter(c))
                {
                    lettersOnly = false;
                }
            }
            Console.WriteLine(lettersOnly);
            ```

            ```text
            False
            ```

            `lettersOnly` starts true, and the first character that isn't a letter, the `2`, turns it false.

            **The rules:**

            1. They each check one char. To check a string, loop over its characters.
            2. The ones starting with Is give back a bool. ToUpper and ToLower give back a char.
            3. Write `char.` first, and the character in the brackets: `char.IsDigit(c)`, not `c.IsDigit()`.
            4. A digit character isn't a number. `'7'` is a character you can check; int.Parse turns text into a number you can add.

            **Common mistakes:**

            - Giving a string where a char goes: `char.IsDigit("7")` is **CS1503**, `Argument 1: cannot convert from 'string' to 'char'`. Write `'7'`, in single quotes, or read one character with `text[0]`.
            - `char.ToUpper(c);` on its own line. Like string methods, it gives back a new char and leaves `c` as it was. Write `c = char.ToUpper(c);`.
            - Forgetting the `!` when looking for the characters that fail a check: `if (char.IsLetter(c))` finds the letters, and `if (!char.IsLetter(c))` finds everything else.
            """,
        UnderTheHood = """
            These methods look each character up in a table that comes with C#, which lists the kind of every character in every language: letter, digit, punctuation, space and so on. That's why `char.IsLetter` says yes to `é` and to letters from other alphabets, not just A to Z.

            The same goes for digits: char.IsDigit also says yes to the digits of some other writing systems. When only 0 to 9 will do, such as just before int.Parse, `char.IsAsciiDigit` accepts exactly those ten.

            Characters are stored as numbers, and the numbers for `a` to `z` run in order, so `c >= 'a' && c <= 'z'` also tests for the small letters a to z. The methods say what you mean more clearly, though, and they don't forget about letters outside A to Z.

            `char.ToUpper` changes a letter by the language settings of the device, as string's ToUpper does. `char.ToUpperInvariant` gives the same answer everywhere, which is the safer choice for text that a program reads rather than a person.
            """,
        Examples =
        [
            new WorkedExample(
                "What kind of character?",
                """
                string sample = "Ab7 !";
                foreach (char c in sample)
                {
                    Console.WriteLine($"[{c}] letter {char.IsLetter(c)}, digit {char.IsDigit(c)}, space {char.IsWhiteSpace(c)}");
                }
                """,
                """
                This prints one line for each of the five characters. `A` and `b` are letters, `7` is a digit, the space is whitespace, and `!` is none of the three, so its line ends `letter False, digit False, space False`.

                Each method takes one char, the `c` that the foreach loop hands over, and gives back True or False.

                **Try this:** add `upper {char.IsUpper(c)}` to the line. Only `A` says True.
                """),
            new WorkedExample(
                "A name fit for the guest book",
                """
                string name = "Wren";
                bool lettersOnly = true;
                foreach (char c in name)
                {
                    if (!char.IsLetter(c))
                    {
                        lettersOnly = false;
                    }
                }

                if (lettersOnly && char.IsUpper(name[0]))
                {
                    Console.WriteLine($"{name} is a fine name.");
                }
                else
                {
                    Console.WriteLine("Names are letters only, starting with a capital.");
                }
                """,
                """
                This prints `Wren is a fine name.`

                The loop checks that every character is a letter. Then the if also checks that the first one, `name[0]`, is a capital.

                **Try this:** change the name to `wren`, then to `Wr3n`. Each fails a different check, and both print the second message.
                """),
            new WorkedExample(
                "A capital first",
                """
                string typed = "bRAM";
                string name = char.ToUpper(typed[0]) + typed.Substring(1).ToLower();
                Console.WriteLine(name);
                """,
                """
                This prints `Bram`.

                `char.ToUpper(typed[0])` gives the first character as a capital, a char. `typed.Substring(1).ToLower()` is the rest, in lower case, a string. A char joined to a string with `+` makes a string, so `name` is `"Bram"`.

                **Try this:** change typed to `"isolde"`. It comes out as `Isolde`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(char.IsLetter('9'));
                """,
                "What does this print?",
                ["False", "True", "9", "An error"],
                0,
                "'9' is a digit, not a letter, so IsLetter gives false."),
            new PredictQuestion(
                """
                Console.WriteLine(char.ToUpper('q'));
                """,
                "What does this print?",
                ["Q", "q", "True", "81"],
                0,
                "ToUpper gives back a char, the capital Q, and WriteLine prints a char as the character itself."),
            new PredictQuestion(
                """
                string code = "a1b2c3";
                int digits = 0;
                foreach (char c in code)
                {
                    if (char.IsDigit(c))
                    {
                        digits++;
                    }
                }
                Console.WriteLine(digits);
                """,
                "What does this print?",
                ["3", "6", "0", "123"],
                0,
                "Three of the six characters, 1, 2 and 3, are digits."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Digit or letter?",
                Prompt = """
                    Write a program with `char pressed = '5';` that prints whether it's a digit and whether it's a letter:

                    ```text
                    Digit: True
                    Letter: False
                    ```
                    """,
                ExpectedOutput = "Digit: True\nLetter: False",
                MustContain = ["char.IsDigit(", "char.IsLetter("],
                MustNotContain = ["True", "False"],
                Hint = "char.IsDigit and char.IsLetter each take the char and give back a bool, which prints as True or False.",
                Solution = """
                    char pressed = '5';
                    Console.WriteLine($"Digit: {char.IsDigit(pressed)}");
                    Console.WriteLine($"Letter: {char.IsLetter(pressed)}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Count the digits",
                Prompt = """
                    Write a program that counts the digits in `string sign = "Vault 7, door 42";` with a foreach loop and char.IsDigit, and prints:

                    ```text
                    3 digits
                    ```
                    """,
                ExpectedOutput = "3 digits",
                MustContain = ["char.IsDigit("],
                MustNotContain = ["3 digits"],
                Hint = "Start a counter at 0, and add 1 for each character where char.IsDigit is true.",
                Solution = """
                    string sign = "Vault 7, door 42";
                    int digits = 0;
                    foreach (char c in sign)
                    {
                        if (char.IsDigit(c))
                        {
                            digits++;
                        }
                    }
                    Console.WriteLine($"{digits} digits");
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Capitalise the name",
                Prompt = """
                    This program should print the name with a capital first letter, but it prints it as it was typed. Use char.ToUpper on the first character, and join it to the rest of the name, so it prints:

                    ```text
                    Isolde
                    ```
                    """,
                StarterCode = """
                    string name = "isolde";
                    string neat = name;
                    Console.WriteLine(neat);
                    """,
                ExpectedOutput = "Isolde",
                MustContain = ["char.ToUpper("],
                MustNotContain = ["\"Isolde\""],
                Hint = "char.ToUpper(name[0]) is the capital I. Join name.Substring(1) to it with +.",
                Solution = """
                    string name = "isolde";
                    string neat = char.ToUpper(name[0]) + name.Substring(1);
                    Console.WriteLine(neat);
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Letters only",
                Prompt = """
                    Write a program that asks `Name your hero:` and checks that every character of the answer is a letter. Print `Welcome, ` and the name and a full stop if it is, and `Letters only, please.` if it isn't. The check types `Tams1n`, so the output should be:

                    ```text
                    Name your hero:
                    Letters only, please.
                    ```
                    """,
                ExpectedOutput = "Name your hero:\nLetters only, please.",
                Input = ["Tams1n"],
                MustContain = ["char.IsLetter("],
                Hint = "Start a bool at true, and set it to false when a character isn't a letter: if (!char.IsLetter(c)).",
                Solution = """
                    Console.WriteLine("Name your hero:");
                    string name = Console.ReadLine() ?? "";
                    bool lettersOnly = true;

                    foreach (char c in name)
                    {
                        if (!char.IsLetter(c))
                        {
                            lettersOnly = false;
                        }
                    }

                    if (lettersOnly)
                    {
                        Console.WriteLine($"Welcome, {name}.");
                    }
                    else
                    {
                        Console.WriteLine("Letters only, please.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: count the capitals",
                Prompt = """
                    Without looking back, write a program that counts the capital letters in `string shout = "The KING is HERE";` and prints:

                    ```text
                    9 capitals
                    ```
                    """,
                ExpectedOutput = "9 capitals",
                MustContain = ["char.IsUpper("],
                MustNotContain = ["9 capitals"],
                Hint = "Loop over the characters with foreach, and count the ones where char.IsUpper is true.",
                Solution = """
                    string shout = "The KING is HERE";
                    int capitals = 0;
                    foreach (char c in shout)
                    {
                        if (char.IsUpper(c))
                        {
                            capitals++;
                        }
                    }
                    Console.WriteLine($"{capitals} capitals");
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "No shouting at the inn",
                Prompt = """
                    The innkeeper hates shouting. Write a program that asks `What do you say?`, counts the letters and the capital letters in the answer, and prints both. Then, if more than half the letters are capitals, print `Please don't shout.`; otherwise print `The innkeeper nods.` The check types `MORE ALE, now`, so the output should be:

                    ```text
                    What do you say?
                    Letters: 10, capitals: 7
                    Please don't shout.
                    ```
                    """,
                ExpectedOutput = "What do you say?\nLetters: 10, capitals: 7\nPlease don't shout.",
                Input = ["MORE ALE, now"],
                MustContain = ["char.IsLetter(", "char.IsUpper("],
                Hint = "Two counters in one loop. More than half the letters are capitals when capitals * 2 > letters.",
                Solution = """
                    Console.WriteLine("What do you say?");
                    string said = Console.ReadLine() ?? "";
                    int letters = 0;
                    int capitals = 0;

                    foreach (char c in said)
                    {
                        if (char.IsLetter(c))
                        {
                            letters++;
                        }
                        if (char.IsUpper(c))
                        {
                            capitals++;
                        }
                    }

                    Console.WriteLine($"Letters: {letters}, capitals: {capitals}");
                    if (capitals * 2 > letters)
                    {
                        Console.WriteLine("Please don't shout.");
                    }
                    else
                    {
                        Console.WriteLine("The innkeeper nods.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Only the digits",
                Prompt = """
                    A player typed their bet with a comma and a word in it: `1,250 gold`. int.Parse can't read that, so this program crashes. Finish it: before parsing, add each digit of `typed` to `digits`, so it prints:

                    ```text
                    Bet: 1250
                    ```
                    """,
                StarterCode = """
                    string typed = "1,250 gold";
                    string digits = "";
                    // Add each digit of typed to digits.
                    int bet = int.Parse(digits);
                    Console.WriteLine($"Bet: {bet}");
                    """,
                ExpectedOutput = "Bet: 1250",
                MustContain = ["char.IsDigit("],
                MustNotContain = ["\"1250\""],
                Hint = "Loop over typed, and when char.IsDigit(c) is true, add it on with digits += c;.",
                Solution = """
                    string typed = "1,250 gold";
                    string digits = "";
                    foreach (char c in typed)
                    {
                        if (char.IsDigit(c))
                        {
                            digits += c;
                        }
                    }
                    int bet = int.Parse(digits);
                    Console.WriteLine($"Bet: {bet}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The rune lock",
                Prompt = """
                    A rune door has a lock that only takes codes of exactly four characters: two capital letters, then two digits, like `KT47`. Write a method `bool IsRuneCode(string code)` at the bottom of the file that checks a code. Use it on every code in `string[] attempts = ["KT47", "kt47", "KT4Z", "KT470"];`, printing each with its answer:

                    ```text
                    KT47: True
                    kt47: False
                    KT4Z: False
                    KT470: False
                    ```
                    """,
                ExpectedOutput = "KT47: True\nkt47: False\nKT4Z: False\nKT470: False",
                MustContain = ["bool IsRuneCode(string code)", "char.IsUpper(", "char.IsDigit("],
                MustNotContain = ["True", "False"],
                Hint = "First give back false if code.Length isn't 4. Then give back whether code[0] and code[1] are capitals and code[2] and code[3] are digits, all joined with &&.",
                Solution = """
                    string[] attempts = ["KT47", "kt47", "KT4Z", "KT470"];
                    foreach (string attempt in attempts)
                    {
                        Console.WriteLine($"{attempt}: {IsRuneCode(attempt)}");
                    }

                    bool IsRuneCode(string code)
                    {
                        if (code.Length != 4)
                        {
                            return false;
                        }

                        return char.IsUpper(code[0]) && char.IsUpper(code[1]) && char.IsDigit(code[2]) && char.IsDigit(code[3]);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.8.d1",
                Prompt = """
                    The compiler reports **CS1503**, `Argument 1: cannot convert from 'string' to 'char'`, on line 4. Fix it so the program prints:

                    ```text
                    The code starts with a digit.
                    ```
                    """,
                BrokenCode = """
                    string code = "7 gates";
                    string first = code.Substring(0, 1);

                    if (char.IsDigit(first))
                    {
                        Console.WriteLine("The code starts with a digit.");
                    }
                    """,
                ExpectedOutput = "The code starts with a digit.",
                Hint = "char.IsDigit needs a char, and Substring gives back a string. Which way of reading the first character gives a char?",
                Solution = """
                    string code = "7 gates";
                    char first = code[0];

                    if (char.IsDigit(first))
                    {
                        Console.WriteLine("The code starts with a digit.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.8.d2",
                Prompt = """
                    This program should print the grade as a capital, but it prints `Grade: a`. Fix it so it prints:

                    ```text
                    Grade: A
                    ```
                    """,
                BrokenCode = """
                    char grade = 'a';
                    char.ToUpper(grade);
                    Console.WriteLine($"Grade: {grade}");
                    """,
                ExpectedOutput = "Grade: A",
                Hint = "char.ToUpper gives back a new char. Line 2 doesn't keep it anywhere.",
                Solution = """
                    char grade = 'a';
                    grade = char.ToUpper(grade);
                    Console.WriteLine($"Grade: {grade}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(char.IsDigit('x'));",
                ["False", "True", "x", "0"],
                0,
                "x is a letter, not a digit."),
            new QuizQuestion(
                "What does char.ToUpper('7') give back?",
                null,
                ["'7': a digit has no case, so it comes back as it was", "An error", "'&'", "true"],
                0,
                "Only letters have an upper and lower case. Everything else comes back unchanged."),
            new QuizQuestion(
                "How do you check that a whole string is only letters?",
                null,
                ["Loop over its characters and check each one with char.IsLetter", "char.IsLetter(text)", "text.IsLetter()", "Compare it with char.IsLetter using =="],
                0,
                "char.IsLetter checks one char. A loop checks them all, one at a time."),
            new QuizQuestion(
                "Which of these gives back a bool?",
                null,
                ["char.IsWhiteSpace(c)", "char.ToUpper(c)", "char.ToLower(c)", "text[0]"],
                0,
                "The methods starting with Is answer a question. ToUpper and ToLower give back a char, and text[0] is a char too."),
            new QuizQuestion(
                "Why doesn't char.IsDigit(\"7\") compile?",
                null,
                ["\"7\" is a string, and IsDigit needs a char, like '7'", "7 isn't a digit", "IsDigit needs two arguments", "There's no method called char.IsDigit"],
                0,
                "Double quotes make a string, even with one character in it. IsDigit takes a char, in single quotes."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.8.c1", "How do you check whether a char is a digit?", "char.IsDigit(c), which gives back true or false. char.IsLetter, char.IsUpper and char.IsWhiteSpace work the same way."),
            new RecapCard("1.9.8.c2", "How do you make a char a capital?", "c = char.ToUpper(c); It gives back a new char, so keep it."),
            new RecapCard("1.9.8.c3", "How do you check every character of a string?", "Loop over it with foreach (char c in text) and check each character."),
        ],
    };

    private static LessonContent EscapeSequences() => new()
    {
        LessonId = "1.9.9",
        Concept = """
            Try to put a quote inside a string, as in `"She said "run!""`, and the compiler thinks the string ends at the second quote. The rest makes no sense to it. A few characters can't be typed straight into a string: a double quote, because it ends the string; a line break, because a string can't run on to the next line of code; and, as you'll see, the backslash, `\`.

            An **escape sequence** is a backslash followed by a character, which together stand for one character that's hard to type. The backslash means: the next character is special.

            Think of the symbols on a map's key. A small tent doesn't mean a tent is drawn on the ground; it stands for "camp here". In the same way, `\n` doesn't mean a backslash and an n: it stands for "start a new line here".

            ```
            Console.WriteLine("She said \"run!\"");
            Console.WriteLine("Line one\nLine two");
            ```

            ```text
            She said "run!"
            Line one
            Line two
            ```

            **The ones you'll use:**

            - `\"` is a double quote.
            - `\n` is a line break.
            - `\t` is a tab: a wide gap, which helps short words line up.
            - `\\` is one backslash.
            - `\'` is a single quote, which you need inside a char: `'\''`.

            Each one is two characters in your code, but one character in the string: `"\n".Length` is 1.

            **Backslashes in text.** Because a backslash starts an escape sequence, a real backslash has to be written twice. `"C:\\saves"` is the text `C:\saves`. Lesson 1.9.10 shows an easier way to write text that's full of backslashes.

            **What doesn't need one.** A single quote inside a string is fine as it is: `"It's late"`. So is a double quote inside a char: `'"'`. Only the kind of quote that would end the value needs a backslash.

            **The rules:**

            1. Inside quotes, a backslash always starts an escape sequence.
            2. `\"`, `\n`, `\t`, `\\` and `\'` are the common ones.
            3. An escape sequence counts as one character.
            4. To get a backslash in the text, write two.
            5. They work in `$"..."` strings and in chars too: `'\n'` is a line-break char.

            **Common mistakes:**

            - A backslash before a character that doesn't make an escape sequence: `"C:\Saves"` is **CS1009**, `Unrecognized escape sequence`, because there's no `\S`.
            - Worse, a backslash before one that does: `"C:\new"` compiles without a word, and prints `C:`, a line break, then `ew`.
            - A quote without its backslash ends the string early, and the compiler reports errors for the rest of the line.
            """,
        UnderTheHood = """
            The compiler swaps each escape sequence for the character it stands for as it reads your code. By the time the program runs, `\n` is long gone: the string just holds one line-break character. That's why `"a\nb".Length` is 3: a, the line break, and b.

            A string in your code has to finish on the line it starts on. If it doesn't, you get CS1010, `Newline in constant`, from lesson 1.1.4. `\n` is how you put a line break in the text without breaking the line of code.

            The same thing happens with Split and IndexOf: `'\n'` is a char like any other, so `letter.Split('\n')` cuts a string into its lines, and `letter.IndexOf('\n')` finds the end of the first one.

            There are a few rarer escape sequences, such as `\0` for the character stored as the number 0. And `$"..."` strings have one more special pair of their own: to print a brace, write two, `{{` for `{` and `}}` for `}`, because a single brace starts a value.
            """,
        Examples =
        [
            new WorkedExample(
                "Quotes in speech",
                """
                string name = "Marta";
                Console.WriteLine($"{name} says: \"Bring me three wolf pelts.\"");
                Console.WriteLine("The sign reads \"KEEP OUT\".");
                Console.WriteLine("It's a long way to the mill.");
                """,
                """
                This prints `Marta says: "Bring me three wolf pelts."`, then `The sign reads "KEEP OUT".` and `It's a long way to the mill.`

                Each `\"` puts a double quote into the text without ending the string. Escape sequences work in `$"..."` strings too, next to values in braces. The single quote in `It's` needs no backslash, because it can't end a string.

                **Try this:** take the backslash out of one `\"` and run it. Read the errors, then put it back.
                """),
            new WorkedExample(
                "Lines and tabs",
                """
                Console.WriteLine("ROOM\tEXITS");
                Console.WriteLine("Hall\tnorth, east");
                Console.WriteLine("Cellar\tup");
                Console.WriteLine();
                Console.WriteLine("One string,\nthree lines,\nno extra WriteLines.");
                """,
                """
                The first three lines show a tab between each room and its exits. A tab jumps to the next tab stop, a fixed column, so short words before it all line up in the same place.

                The last statement prints three lines from one string, `One string,`, `three lines,` and `no extra WriteLines.`, because each `\n` is a line break.

                **Try this:** add a room called `Watchtower`. It's longer than the others, so its tab jumps to the next stop along, and its exits no longer line up. Lesson 1.9.11 shows a way to line columns up whatever their length.
                """),
            new WorkedExample(
                "Backslashes and quote marks",
                """
                string folder = "C:\\Games\\Emberfall";
                Console.WriteLine(folder);
                Console.WriteLine($"{folder} has {folder.Length} characters.");

                char quote = '\'';
                Console.WriteLine($"A single quote: {quote}");
                """,
                """
                This prints `C:\Games\Emberfall`, then `C:\Games\Emberfall has 18 characters.` and `A single quote: '`.

                Each `\\` in the code is one backslash in the text, so the Length counts each of them once. A single quote ends a char, so inside one it needs its backslash: `'\''`.

                **Try this:** change one `\\` to a single `\` and run it. `\G` isn't an escape sequence, so you'll get CS1009.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Gold:\n50");
                """,
                "What does this print?",
                ["Gold: on one line, and 50 on the next", """Gold:\n50""", "Gold:n50", "Gold: 50"],
                0,
                """\n is an escape sequence for a line break, so the text is split over two lines."""),
            new PredictQuestion(
                """
                Console.WriteLine("a\\b".Length);
                """,
                "What does this print?",
                ["3", "4", "2", "An error"],
                0,
                """\\ is one backslash, so the text is a, \ and b: 3 characters."""),
            new PredictQuestion(
                """
                Console.WriteLine("Say \"hi\".");
                """,
                "What does this print?",
                ["""Say "hi".""", "Say hi.", """Say \"hi\".""", "An error"],
                0,
                """Each \" is a double quote in the text. The backslashes themselves aren't printed."""),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Halt!",
                Prompt = """
                    Write a program that prints this line, quotes and all:

                    ```text
                    The guard says "Halt!"
                    ```
                    """,
                ExpectedOutput = """
                    The guard says "Halt!"
                    """,
                MustContain = ["\\\""],
                Hint = """Each double quote inside the text is written \". The string still needs its own quotes at each end.""",
                Solution = """
                    Console.WriteLine("The guard says \"Halt!\"");
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Two lines, one string",
                Prompt = """
                    Write a program that prints these two lines with one WriteLine and `\n`:

                    ```text
                    You wake in a cold cell.
                    A key glints by the door.
                    ```
                    """,
                ExpectedOutput = "You wake in a cold cell.\nA key glints by the door.",
                MustContain = ["""\n"""],
                Hint = """Put \n where the line should break, inside the string: "...cell.\nA key...".""",
                Solution = """
                    Console.WriteLine("You wake in a cold cell.\nA key glints by the door.");
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Fix the speech",
                Prompt = """
                    This program won't compile: the quotes round `Halt!` end the string too early. Use `\"` so it prints:

                    ```text
                    The guard shouts "Halt!" and draws his sword.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("The guard shouts "Halt!" and draws his sword.");
                    """,
                ExpectedOutput = """
                    The guard shouts "Halt!" and draws his sword.
                    """,
                Hint = "Only the two quotes inside the text need a backslash. The first and last quotes start and end the string.",
                Solution = """
                    Console.WriteLine("The guard shouts \"Halt!\" and draws his sword.");
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e4",
                Tier = ExerciseTier.Core,
                Title = "A shield of slashes",
                Prompt = """
                    Write a program that draws this shield, one WriteLine for each line. Each backslash in the picture needs two in your code:

                    ```text
                     ______
                    |      |
                    |  /\  |
                    |  \/  |
                     \____/
                    ```
                    """,
                ExpectedOutput = """
                     ______
                    |      |
                    |  /\  |
                    |  \/  |
                     \____/
                    """,
                MustContain = ["""\\"""],
                Hint = """The third line is "|  /\\  |" in your code. Spaces count, so copy them too.""",
                Solution = """
                    Console.WriteLine(" ______");
                    Console.WriteLine("|      |");
                    Console.WriteLine("|  /\\  |");
                    Console.WriteLine("|  \\/  |");
                    Console.WriteLine(" \\____/");
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quest giver",
                Prompt = """
                    Without looking back, write a program that asks `Who gives the quest?`, then prints what they say, in double quotes. The check types `Old Marta`, so the output should be:

                    ```text
                    Who gives the quest?
                    Old Marta says: "The well is cursed. Please help."
                    ```
                    """,
                ExpectedOutput = """
                    Who gives the quest?
                    Old Marta says: "The well is cursed. Please help."
                    """,
                Input = ["Old Marta"],
                MustContain = ["\\\""],
                MustNotContain = ["Old Marta"],
                Hint = """Read the name, then print one $"..." string. Each quote that should appear in the output is written \" inside it.""",
                Solution = """
                    Console.WriteLine("Who gives the quest?");
                    string giver = Console.ReadLine() ?? "";
                    Console.WriteLine($"{giver} says: \"The well is cursed. Please help.\"");
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A list in one line",
                Prompt = """
                    Write a program with `string[] bag = ["rope", "torch", "bread"];` that builds the whole list with string.Join, using a line break, a dash and a space as the separator, and prints:

                    ```text
                    Bag:
                    - rope
                    - torch
                    - bread
                    ```
                    """,
                ExpectedOutput = "Bag:\n- rope\n- torch\n- bread",
                MustContain = ["string.Join(", """\n"""],
                MustNotContain = ["- rope"],
                Hint = """The separator is "\n- ". The list's first line needs "Bag:\n- " in front of the joined names.""",
                Solution = """
                    string[] bag = ["rope", "torch", "bread"];
                    string list = string.Join("\n- ", bag);
                    Console.WriteLine($"Bag:\n- {list}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count the lines",
                Prompt = """
                    A letter arrives as one string, with a line break between its lines. This program prints the letter. Split it at the line breaks, and print how many lines it has after it:

                    ```text
                    Dear Ayla,
                    The mill is on fire.
                    Come quickly.
                    3 lines
                    ```
                    """,
                StarterCode = """
                    string letter = "Dear Ayla,\nThe mill is on fire.\nCome quickly.";
                    Console.WriteLine(letter);
                    """,
                ExpectedOutput = "Dear Ayla,\nThe mill is on fire.\nCome quickly.\n3 lines",
                MustContain = ["Split("],
                MustNotContain = ["3 lines"],
                Hint = """A line break is a char, '\n', so letter.Split('\n') cuts the letter into its lines.""",
                Solution = """
                    string letter = "Dear Ayla,\nThe mill is on fire.\nCome quickly.";
                    Console.WriteLine(letter);
                    string[] lines = letter.Split('\n');
                    Console.WriteLine($"{lines.Length} lines");
                    """,
            },
            new Exercise
            {
                Id = "1.9.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A scene at the inn",
                Prompt = """
                    Write a program that asks `Your name?`, then plays this short scene. Every line is made by a method you write at the bottom of the file, `string Say(string speaker, string words)`, which gives back the speaker, a colon, a space, and the words in double quotes. The check types `Ayla`, so the output should be:

                    ```text
                    Your name?
                    Marta: "You're the one they call Ayla?"
                    Ayla: "That depends who's asking."
                    Marta: "Someone who pays in gold."
                    ```
                    """,
                ExpectedOutput = """
                    Your name?
                    Marta: "You're the one they call Ayla?"
                    Ayla: "That depends who's asking."
                    Marta: "Someone who pays in gold."
                    """,
                Input = ["Ayla"],
                MustContain = ["string Say(string speaker, string words)", "\\\""],
                MustNotContain = ["Ayla"],
                Hint = """Say can be one line with =>, giving back a $"..." string in which the quotes round the words are written \". Use the typed name both as a speaker and inside Marta's first line.""",
                Solution = """
                    Console.WriteLine("Your name?");
                    string name = Console.ReadLine() ?? "";

                    Console.WriteLine(Say("Marta", $"You're the one they call {name}?"));
                    Console.WriteLine(Say(name, "That depends who's asking."));
                    Console.WriteLine(Say("Marta", "Someone who pays in gold."));

                    string Say(string speaker, string words) => $"{speaker}: \"{words}\"";
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.9.d1",
                Prompt = """
                    This program should print the folder `C:\new\tales`, but the output is broken over two lines, with a gap in it. No error is reported, because `\n` and `\t` are real escape sequences. Fix it so it prints:

                    ```text
                    C:\new\tales
                    ```
                    """,
                BrokenCode = """
                    string folder = "C:\new\tales";
                    Console.WriteLine(folder);
                    """,
                ExpectedOutput = """
                    C:\new\tales
                    """,
                Hint = "A backslash that should appear in the text has to be written twice.",
                Solution = """
                    string folder = "C:\\new\\tales";
                    Console.WriteLine(folder);
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.9.d2",
                Prompt = """
                    The compiler reports **CS1009**, `Unrecognized escape sequence`, on line 1. Fix it so the program prints:

                    ```text
                    Maps\Ashvale.txt
                    ```
                    """,
                BrokenCode = """
                    string file = "Maps\Ashvale.txt";
                    Console.WriteLine(file);
                    """,
                ExpectedOutput = """
                    Maps\Ashvale.txt
                    """,
                Hint = """\A isn't an escape sequence. To put one backslash in the text, write \\.""",
                Solution = """
                    string file = "Maps\\Ashvale.txt";
                    Console.WriteLine(file);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an escape sequence?",
                null,
                ["""A backslash and a character that stand for one hard-to-type character, like \n""", "A way out of a loop", "A string with no quotes round it", "An error code"],
                0,
                """\n, \", \t, \\ and \' each stand for one character that would be hard or impossible to type straight into a string."""),
            new QuizQuestion(
                """How do you write the text C:\saves as an ordinary string?""",
                null,
                ["\"C:\\\\saves\"", "\"C:\\saves\"", "\"C:/saves\"", "'C:\\saves'"],
                0,
                """A backslash has to be written twice. With one, \s would be read as an escape sequence, and there isn't one, so it's CS1009."""),
            new QuizQuestion(
                "How many characters does this string hold?",
                """
                string text = "a\nb";
                """,
                ["3", "4", "2", "1"],
                0,
                """\n is one character, a line break, so the string is a, the line break, and b."""),
            new QuizQuestion(
                "What does \\t stand for in a string?",
                null,
                ["A tab: a wide gap to the next tab stop", "The letter t", "A line break", "The end of the text"],
                0,
                """\t is the tab escape sequence. Short words followed by a tab line up in the same column."""),
            new QuizQuestion(
                "Which character can go inside a string without a backslash?",
                null,
                ["A single quote, as in It's", "A double quote", "A backslash", "A line break"],
                0,
                "A single quote can't end a string, so it's fine as it is. It only needs a backslash inside a char."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.9.c1", "How do you put a double quote inside a string?", """Write a backslash and then the quote: \"."""),
            new RecapCard("1.9.9.c2", """What does \n do in a string?""", "It's the escape sequence for a line break: the text after it starts on a new line."),
            new RecapCard("1.9.9.c3", "How do you put a backslash in an ordinary string?", """Write two: "C:\\saves" is the text C:\saves."""),
        ],
    };

    private static LessonContent VerbatimAndRawStrings() => new()
    {
        LessonId = "1.9.10",
        Concept = """"
            Escape sequences are fine for one quote or one line break. But text full of backslashes, like a folder path, or text over several lines, like a map or a sign, gets hard to read: `"C:\\Games\\Emberfall\\saves"`. C# has two other ways to write a string for jobs like these.

            **Verbatim strings.** Put `@` in front of the opening quote, and a backslash is just a backslash:

            ```
            string folder = @"C:\Games\Emberfall\saves";
            Console.WriteLine(folder);
            ```

            ```text
            C:\Games\Emberfall\saves
            ```

            A **verbatim string** takes the text exactly as it's written; verbatim means word for word. Escape sequences don't work in it, which brings one new rule: to put a double quote inside, write two of them. `@"The sign says ""Keep out""."` is the text `The sign says "Keep out".`

            **Raw string literals.** For text with lots of quotes, or text over several lines, use a **raw string literal**. It starts and ends with three double quotes, `"""`, and everything inside is exactly as written: quotes, backslashes and line breaks.

            ```
            string map = """
                #####
                #..D#
                #####
                """;
            Console.WriteLine(map);
            ```

            ```text
            #####
            #..D#
            #####
            ```

            **Piece by piece:**

            - The opening `"""` ends its line. The text starts on the line after it.
            - The closing `"""` goes on a line of its own.
            - The spaces in front of the closing `"""` are taken off the front of every line. That lets you indent the text neatly in your code without the indent ending up in the string.
            - There are no escape sequences: `\n` would be a backslash and an n.

            Short text can go on one line: `"""He said "go", and went."""`. It can't start or end with a quote, though.

            **With values in them.** Both kinds work with `$`: `$@"C:\saves\{name}.sav"` is a verbatim string with a value in it, and so is a raw string literal that starts with `$"""`.

            **Which to use:**

            - An ordinary string for most text, with an escape sequence now and then.
            - A verbatim string for paths and other text with backslashes in it.
            - A raw string literal for text with quotes in it, or text over several lines: maps, signs, letters and help screens.

            **Common mistakes:**

            - A line of text indented less than the closing `"""`. The compiler can't take that much space off its front, so it reports **CS8999**, `Line does not start with the same whitespace as the closing line of the raw string literal`.
            - Putting the text on the same line as the opening `"""` in a raw string of several lines. The text must start on the next line.
            - Expecting `\n` to make a line break in a verbatim string or a raw string literal. In both, it's just a backslash and an n.
            """",
        UnderTheHood = """"
            All three ways make exactly the same thing: a string. The difference is only in how you write it in your code. Once the compiler has read it, nobody can tell whether `C:\saves` was written as `"C:\\saves"` or as `@"C:\saves"`.

            The indent rule for raw string literals works like this. The compiler looks at the whitespace in front of the closing `"""` and removes exactly that much from the front of every line. Any extra stays, so a line indented further than the closing quotes keeps its extra spaces. That's why every line must start with at least that much whitespace.

            The line break just before the closing `"""` isn't part of the string, so the text ends with its last real line. In the map above, the only line break after the last `#####` is the one WriteLine adds.

            A raw string literal can start with more than three quotes. If the text itself has three quotes in a row, start and end with four: the text can then hold anything shorter than the quotes round it.

            In a raw string that starts with `$"""`, braces mark values, as usual. If the text needs real braces as well, start it with two dollar signs, `$$"""`: then values go in double braces and single braces are just text.
            """",
        Examples =
        [
            new WorkedExample(
                "Paths with @",
                """
                string name = "Ayla";
                string folder = @"C:\Games\Emberfall";
                string file = $@"{folder}\saves\{name}.sav";

                Console.WriteLine(folder);
                Console.WriteLine(file);
                """,
                """
                This prints `C:\Games\Emberfall` and `C:\Games\Emberfall\saves\Ayla.sav`.

                With `@`, every backslash is just a backslash, so the path reads exactly as it will print. Line 3 has both `$` and `@`: values in braces, and plain backslashes between them.

                **Try this:** take the `@` off line 2. The compiler reports CS1009, because `\G` isn't an escape sequence.
                """),
            new WorkedExample(
                "A sign in a raw string",
                """"
                string sign = """
                    +----------------------+
                    |  "No dragons inside" |
                    |   - The Management   |
                    +----------------------+
                    """;
                Console.WriteLine(sign);
                """",
                """"
                This prints the sign exactly as it's laid out in the code: four lines, 24 characters wide, with the quotes round `No dragons inside`.

                The quotes need no backslashes, and the line breaks are real ones. The four spaces in front of each line in the code are removed, because the closing `"""` has four spaces in front of it too.

                **Try this:** add two more spaces in front of the closing `"""` only. Now it's further in than the text, and the compiler reports CS8999.
                """"),
            new WorkedExample(
                "Values in a raw string",
                """"
                string hero = "Bram";
                int gold = 12;
                string letter = $"""
                    Dear {hero},
                    The "Sleeping Fox" owes you {gold} gold.
                    Collect it in person.
                    """;
                Console.WriteLine(letter);
                """",
                """
                This prints a three-line letter: `Dear Bram,`, then `The "Sleeping Fox" owes you 12 gold.` and `Collect it in person.`

                The `$` in front of the opening quotes lets values go in braces, as in any `$"..."` string. The quotes round the inn's name are just text.

                **Try this:** add a fourth line, `Signed, the innkeeper`, above the closing quotes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(@"a\nb");
                """,
                "What does this print?",
                ["""a\nb, with the backslash and the n""", "a and b on separate lines", "anb", "An error"],
                0,
                """Escape sequences don't work in a verbatim string, so \n is just a backslash and an n."""),
            new PredictQuestion(
                """"
                string text = """
                    one
                      two
                    """;
                Console.WriteLine(text);
                """",
                "What does this print?",
                ["one, then two with 2 spaces in front of it", "one and two, each with 4 spaces in front", "one and two, with no spaces in front of either", "An error: the lines don't line up"],
                0,
                "The closing quotes have 4 spaces in front, so 4 are removed from every line. two had 6, so it keeps 2."),
            new PredictQuestion(
                """
                Console.WriteLine(@"Say ""hi"".");
                """,
                "What does this print?",
                ["""Say "hi".""", "Say hi.", """Say ""hi"".""", "An error"],
                0,
                "In a verbatim string, two double quotes in a row stand for one double quote in the text."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.10.e1",
                Tier = ExerciseTier.Core,
                Title = "A verbatim path",
                Prompt = """
                    Write a program that prints this path using a verbatim string, with single backslashes in your code:

                    ```text
                    D:\Emberfall\maps\ashvale.map
                    ```
                    """,
                ExpectedOutput = """
                    D:\Emberfall\maps\ashvale.map
                    """,
                MustContain = ["@\""],
                MustNotContain = ["""\\"""],
                Hint = "Put @ straight in front of the opening quote. Then each backslash is just a backslash.",
                Solution = """
                    Console.WriteLine(@"D:\Emberfall\maps\ashvale.map");
                    """,
            },
            new Exercise
            {
                Id = "1.9.10.e2",
                Tier = ExerciseTier.Core,
                Title = "A raw map",
                Prompt = """
                    Write a program that prints this map from one raw string literal:

                    ```text
                    #######
                    #.....#
                    #..@..#
                    #######
                    ```
                    """,
                ExpectedOutput = "#######\n#.....#\n#..@..#\n#######",
                MustContain = ["\"\"\""],
                Hint = "Open with \"\"\" at the end of a line, write the four rows underneath, and close with \"\"\" on a line of its own, lined up with the rows.",
                Solution = """"
                    string map = """
                        #######
                        #.....#
                        #..@..#
                        #######
                        """;
                    Console.WriteLine(map);
                    """",
            },
            new Exercise
            {
                Id = "1.9.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Out with the backslashes",
                Prompt = """
                    This program works, but its escape sequences are hard to read. Rewrite the string as a raw string literal on one line, with no backslashes at all, so it still prints:

                    ```text
                    The sign says "Beware the goat".
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("The sign says \"Beware the goat\".");
                    """,
                ExpectedOutput = """
                    The sign says "Beware the goat".
                    """,
                MustContain = ["\"\"\""],
                MustNotContain = ["\\"],
                Hint = "A raw string on one line starts and ends with three quotes. The quotes inside are then just text.",
                Solution = """"
                    Console.WriteLine("""The sign says "Beware the goat".""");
                    """",
            },
            new Exercise
            {
                Id = "1.9.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Quotes, the verbatim way",
                Prompt = """
                    Write a program that prints this line from a verbatim string, writing each quote inside it as two quotes:

                    ```text
                    The bard sings "The Ballad of Ash".
                    ```
                    """,
                ExpectedOutput = """
                    The bard sings "The Ballad of Ash".
                    """,
                MustContain = ["@\"", "\"\""],
                MustNotContain = ["\\"],
                Hint = "In @\"...\", a double quote inside the text is written \"\". So the title starts with \"\"The and ends with Ash\"\".",
                Solution = """
                    Console.WriteLine(@"The bard sings ""The Ballad of Ash"".");
                    """,
            },
            new Exercise
            {
                Id = "1.9.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a letter",
                Prompt = """
                    Without looking back, write a program that asks `Your name?` and then prints this letter from one raw string literal with the name in it. The check types `Wren`, so the output should be:

                    ```text
                    Your name?
                    Dear Wren,
                    Your room at "The Sleeping Fox" is ready.
                    It costs 1 gold a night.
                    ```
                    """,
                ExpectedOutput = """
                    Your name?
                    Dear Wren,
                    Your room at "The Sleeping Fox" is ready.
                    It costs 1 gold a night.
                    """,
                Input = ["Wren"],
                MustContain = ["$\"\"\""],
                MustNotContain = ["Wren"],
                Hint = "Start the raw string with $\"\"\" so {name} works inside it. The quotes round the inn's name are just text.",
                Solution = """"
                    Console.WriteLine("Your name?");
                    string name = Console.ReadLine() ?? "";
                    string letter = $"""
                        Dear {name},
                        Your room at "The Sleeping Fox" is ready.
                        It costs 1 gold a night.
                        """;
                    Console.WriteLine(letter);
                    """",
            },
            new Exercise
            {
                Id = "1.9.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Where the save goes",
                Prompt = """
                    Write a program that asks `Save name?` and prints the full path of the save file, built with one string that starts with `$@`: the folder `C:\Emberfall\saves`, a backslash, the save name, then `.sav`. The check types `ayla_slot1`, so the output should be:

                    ```text
                    Save name?
                    C:\Emberfall\saves\ayla_slot1.sav
                    ```
                    """,
                ExpectedOutput = """
                    Save name?
                    C:\Emberfall\saves\ayla_slot1.sav
                    """,
                Input = ["ayla_slot1"],
                MustContain = ["$@\""],
                MustNotContain = ["""\\"""],
                Hint = "$@\"C:\\Emberfall\\saves\\{save}.sav\" has values in braces and plain backslashes.",
                Solution = """
                    Console.WriteLine("Save name?");
                    string save = Console.ReadLine() ?? "";
                    Console.WriteLine($@"C:\Emberfall\saves\{save}.sav");
                    """,
            },
            new Exercise
            {
                Id = "1.9.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Line it up",
                Prompt = """
                    The compiler reports **CS8999**, `Line does not start with the same whitespace as the closing line of the raw string literal`. One line of the text is further left than the closing quotes. Fix it so the program prints:

                    ```text
                    Rules of the inn:
                    No fighting.
                    No dragons.
                    ```
                    """,
                StarterCode = """"
                    string rules = """
                        Rules of the inn:
                        No fighting.
                      No dragons.
                        """;
                    Console.WriteLine(rules);
                    """",
                ExpectedOutput = "Rules of the inn:\nNo fighting.\nNo dragons.",
                Hint = "Every line of the text needs at least as much space in front of it as the closing \"\"\" has.",
                Solution = """"
                    string rules = """
                        Rules of the inn:
                        No fighting.
                        No dragons.
                        """;
                    Console.WriteLine(rules);
                    """",
            },
            new Exercise
            {
                Id = "1.9.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Save summaries",
                Prompt = """
                    Write a method `string Summary(string name, int level)` at the bottom of the file that gives back a hero's save summary, made from one raw string literal with values in it. There are no backslashes to double in a raw string, so the path goes in just as it reads. Use it for Ayla, level 7, and Bram, level 3:

                    ```text
                    Hero: "Ayla"
                    Level: 7
                    File: C:\Emberfall\saves\Ayla.sav
                    Hero: "Bram"
                    Level: 3
                    File: C:\Emberfall\saves\Bram.sav
                    ```
                    """,
                ExpectedOutput = """
                    Hero: "Ayla"
                    Level: 7
                    File: C:\Emberfall\saves\Ayla.sav
                    Hero: "Bram"
                    Level: 3
                    File: C:\Emberfall\saves\Bram.sav
                    """,
                MustContain = ["string Summary(string name, int level)", "$\"\"\""],
                MustNotContain = ["""\\""", "Hero: \"Ayla"],
                Hint = "Return a $\"\"\" raw string with three lines, using {name} and {level}. Print Summary(\"Ayla\", 7) and Summary(\"Bram\", 3).",
                Solution = """"
                    Console.WriteLine(Summary("Ayla", 7));
                    Console.WriteLine(Summary("Bram", 3));

                    string Summary(string name, int level)
                    {
                        return $"""
                            Hero: "{name}"
                            Level: {level}
                            File: C:\Emberfall\saves\{name}.sav
                            """;
                    }
                    """",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.10.d1",
                Prompt = """
                    This riddle should print on two lines, but it prints `\n` in the middle of one long line. Escape sequences don't work in verbatim strings. Fix it so it prints:

                    ```text
                    I have a bed but never sleep,
                    and a mouth but never eat.
                    ```
                    """,
                BrokenCode = """
                    string riddle = @"I have a bed but never sleep,\nand a mouth but never eat.";
                    Console.WriteLine(riddle);
                    """,
                ExpectedOutput = "I have a bed but never sleep,\nand a mouth but never eat.",
                Hint = "Either take the @ off, so \\n is a line break again, or write the riddle as a raw string literal over two lines.",
                Solution = """"
                    string riddle = """
                        I have a bed but never sleep,
                        and a mouth but never eat.
                        """;
                    Console.WriteLine(riddle);
                    """",
            },
            new DebugDrill
            {
                Id = "1.9.10.d2",
                Prompt = """
                    This map should print with nothing in front of its rows, but every row is pushed to the right. Fix the raw string so it prints:

                    ```text
                    ###
                    #.#
                    ###
                    ```
                    """,
                BrokenCode = """"
                    string map = """
                            ###
                            #.#
                            ###
                        """;
                    Console.WriteLine(map);
                    """",
                ExpectedOutput = "###\n#.#\n###",
                Hint = "Only as much space as the closing \"\"\" has in front of it is removed. The rows have more than that.",
                Solution = """"
                    string map = """
                        ###
                        #.#
                        ###
                        """;
                    Console.WriteLine(map);
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does @ in front of a string do?",
                null,
                ["Makes it a verbatim string, where a backslash is just a backslash", "Lets it hold values in braces", "Turns it into a char", "Makes it upper case"],
                0,
                "In a verbatim string, escape sequences don't work, so paths can be written with single backslashes."),
            new QuizQuestion(
                "How do you put a double quote inside a verbatim string?",
                null,
                ["Write two double quotes in a row", "Write a backslash and a quote", "Put it in single quotes", "You can't"],
                0,
                "A backslash is just a backslash in a verbatim string, so a quote is written as two quotes instead."),
            new QuizQuestion(
                "In a raw string literal over several lines, what decides how much space is taken off the front of each line?",
                null,
                ["The space in front of the closing \"\"\"", "The space in front of the first line of text", "Nothing: all the spaces stay", "All the spaces are always removed"],
                0,
                "The compiler removes exactly as much as the closing quotes have in front of them, from every line."),
            new QuizQuestion(
                "What does this print?",
                """"
                Console.WriteLine("""He said "go".""");
                """",
                ["""He said "go".""", "He said go.", """He said \"go\".""", "An error"],
                0,
                "Everything inside a raw string literal is exactly as written, quotes included."),
            new QuizQuestion(
                """What is \n inside a raw string literal?""",
                null,
                ["Just a backslash and an n", "A line break", "A tab", "An error"],
                0,
                "Raw string literals have no escape sequences. For a line break, start a new line inside the text."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.10.c1", "What is a verbatim string?", """A string with @ in front, like @"C:\saves", where a backslash is just a backslash. A quote inside is written as two quotes."""),
            new RecapCard("1.9.10.c2", "What is a raw string literal?", "Text between three double quotes at each end, taken exactly as written: quotes, backslashes and line breaks."),
            new RecapCard("1.9.10.c3", "How is the indent handled in a raw string literal over several lines?", "The space in front of the closing quotes is taken off the front of every line."),
        ],
    };

    private static LessonContent PaddingAndAlignment() => new()
    {
        LessonId = "1.9.11",
        Concept = """
            A game is full of tables: a shop's price list, the party's stats, the bag. When the names are different lengths, the columns wobble:

            ```text
            Sword 30
            Shield 125
            Bow 40
            ```

            The fix is to make every name take the same width, by adding spaces. Those extra spaces are **padding**. Where the text sits in its space, on the left or on the right, is its **alignment**. Words usually line up on the left. Numbers usually line up on the right, so their units, tens and hundreds sit in the same columns.

            Think of the boxes on a form: every answer gets a box of the same width, however long the answer is, so the boxes line up down the page.

            **PadRight and PadLeft.** `PadRight(8)` gives back the text with spaces added on the right until it's 8 characters wide, so the text sits on the left. `PadLeft(4)` adds them on the left, so the text sits on the right:

            ```
            Console.WriteLine("Sword".PadRight(8) + "30".PadLeft(4));
            Console.WriteLine("Shield".PadRight(8) + "125".PadLeft(4));
            ```

            ```text
            Sword     30
            Shield   125
            ```

            **Padding with something else.** Give a char as well, and that's what it pads with: `"Sword".PadRight(10, '.')` is `Sword.....`. That's how price lists get their dotted lines. Padding empty text gives a whole line of one character: `"".PadRight(20, '=')` is twenty equals signs.

            **Alignment in $"...".** Inside the braces of a `$"..."` string, a comma and a number set the width. `{name,-8}` pads `name` to 8 characters with the spaces on the right, so it sits on the left. `{price,4}` pads to 4 with the spaces on the left, so it sits on the right. A minus means left; no minus means right.

            ```
            string name = "Bow";
            int price = 40;
            Console.WriteLine($"{name,-8}{price,4}");
            ```

            ```text
            Bow       40
            ```

            Alignment works with numbers as they are, and with a format after it: `{price,8:F2}` shows the price with 2 decimal places, 8 characters wide.

            **The rules:**

            1. The number is the total width, not how many spaces to add.
            2. Text that's already that wide, or wider, is left as it is. Padding never cuts.
            3. PadLeft and PadRight belong to strings. A number needs ToString() first: `gold.ToString().PadLeft(5)`. Alignment in `$"..."` works with any value.
            4. Choose a width big enough for the longest item in the column.

            **Common mistakes:**

            - Padding a number: `gold.PadLeft(5)` is **CS1061**, `'int' does not contain a definition for 'PadLeft'`. Write `gold.ToString().PadLeft(5)`, or `{gold,5}`.
            - Mixing up the sign: `{name,8}` puts the name on the right. To sit on the left, it needs the minus: `{name,-8}`.
            - A width that's too small. A name longer than its column isn't cut, so it pushes the rest of its row out of line.
            """,
        UnderTheHood = """
            PadRight works out how many characters are missing, the width minus the Length, and builds a new string: the text followed by that many spaces. If nothing is missing, it gives back the text as it was. Like every string method, it never changes the original.

            An alignment in `$"..."` does the same job while the string is being built. The value is turned into text first, with its format if it has one, and then padded. That's why `{price,8:F2}` works: a price of 7.5 becomes `7.50`, then gets 4 spaces in front to make 8.

            Columns only line up when every character takes the same room on the screen. The console uses a font where `i` and `W` are equally wide, so padding works there. In a font where they aren't, padded columns can still look uneven.

            One thing to know for the exercises: the checks ignore spaces at the very end of a line, so padding the last column of a row doesn't change whether your output matches. The padding that matters is the padding in front of something else.
            """,
        Examples =
        [
            new WorkedExample(
                "A price list",
                """
                string[] items = ["Sword", "Shield", "Lantern"];
                int[] prices = [30, 125, 5];

                for (int i = 0; i < items.Length; i++)
                {
                    string name = items[i].PadRight(10, '.');
                    string price = prices[i].ToString().PadLeft(4);
                    Console.WriteLine($"{name}{price} gold");
                }
                """,
                """
                This prints a list with dots after each name and the prices lined up on the right: `Sword.....  30 gold`, `Shield.... 125 gold` and `Lantern...   5 gold`.

                Each name is padded with dots to 10 characters. Each price is turned into text with ToString(), then padded with spaces to 4. Every row is now the same width up to the word gold, so everything lines up.

                **Try this:** add an item called `Healing potion` costing 12. It's longer than 10 characters, so it pushes its row out. Make the width 15 to fit it.
                """),
            new WorkedExample(
                "Columns with alignment",
                """
                string[] heroes = ["Ayla", "Bram", "Isolde"];
                string[] classes = ["ranger", "guardian", "cleric"];
                int[] levels = [7, 12, 3];

                Console.WriteLine("Hero    Class     Level");
                for (int i = 0; i < heroes.Length; i++)
                {
                    Console.WriteLine($"{heroes[i],-8}{classes[i],-10}{levels[i],5}");
                }
                """,
                """
                This prints a heading, then three rows: `Ayla    ranger        7`, `Bram    guardian     12` and `Isolde  cleric        3`.

                The names get 8 characters and the classes 10, both on the left, with the minus. The levels get 5 on the right, without it, so 7 and 12 end in the same column. The heading is typed with the same widths, so it sits over its columns.

                **Try this:** take the minus out of `{heroes[i],-8}`, and watch the names jump to the right of their column.
                """),
            new WorkedExample(
                "A bar and a border",
                """
                int health = 14;
                int maxHealth = 20;
                string bar = "".PadRight(health, '#').PadRight(maxHealth, '-');

                Console.WriteLine("".PadRight(30, '='));
                Console.WriteLine($"HP [{bar}] {health,3}/{maxHealth}");
                Console.WriteLine("".PadRight(30, '='));
                """,
                """
                This prints a line of 30 equals signs, then `HP [##############------]  14/20`, then another line of equals signs.

                The bar is built from empty text in two steps: padding to 14 with `#` gives fourteen of them, and padding that to 20 with `-` adds six dashes. No loop needed. `{health,3}` keeps the number 3 wide, so the bar doesn't move when health drops below 10.

                **Try this:** set health to 7. The bar shrinks, and the numbers stay where they were.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Ash".PadLeft(6) + "|");
                """,
                "What does this print?",
                ["   Ash|", "Ash   |", "      Ash|", "Ash|"],
                0,
                "PadLeft adds spaces on the left until the text is 6 wide. Ash is 3, so it gets 3 spaces."),
            new PredictQuestion(
                """
                Console.WriteLine($"[{42,-5}]");
                """,
                "What does this print?",
                ["[42   ]", "[   42]", "[42-5]", "[-42  ]"],
                0,
                "The minus puts the value on the left of its 5 characters, so the 3 spaces go after it."),
            new PredictQuestion(
                """
                Console.WriteLine("Greatsword".PadRight(5) + "|");
                """,
                "What does this print?",
                ["Greatsword|", "Great|", "Greatsword     |", "An error"],
                0,
                "Greatsword is already wider than 5, so nothing is added. Padding never cuts text."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Pad the name",
                Prompt = """
                    Write a program with `string name = "Bram";` that pads the name on the right to 10 characters and prints it between bars:

                    ```text
                    |Bram      |
                    ```
                    """,
                ExpectedOutput = "|Bram      |",
                MustContain = ["PadRight(10)"],
                Hint = "name.PadRight(10) is Bram with 6 spaces after it. Put a | on each side.",
                Solution = """
                    string name = "Bram";
                    Console.WriteLine($"|{name.PadRight(10)}|");
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Gold on the right",
                Prompt = """
                    Write a program with `int gold = 75;` that prints `Gold: ` and then the gold, 6 characters wide on the right, using an alignment in `$"..."`:

                    ```text
                    Gold:     75
                    ```
                    """,
                ExpectedOutput = "Gold:     75",
                MustContain = [",6}"],
                Hint = "Inside the braces, a comma and a number set the width. No minus means the value sits on the right.",
                Solution = """
                    int gold = 75;
                    Console.WriteLine($"Gold: {gold,6}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Line up the shop",
                Prompt = """
                    The shop's list wobbles. Change the line in the loop so each name is 8 characters wide on the left and each price 3 characters wide on the right, using alignments in `$"..."`:

                    ```text
                    Sword    30 gold
                    Shield   25 gold
                    Bow      40 gold
                    ```
                    """,
                StarterCode = """
                    string[] wares = ["Sword", "Shield", "Bow"];
                    int[] prices = [30, 25, 40];

                    for (int i = 0; i < wares.Length; i++)
                    {
                        Console.WriteLine($"{wares[i]} {prices[i]} gold");
                    }
                    """,
                ExpectedOutput = "Sword    30 gold\nShield   25 gold\nBow      40 gold",
                MustContain = [",-8}", ",3}"],
                Hint = "{wares[i],-8} for the name, then {prices[i],3} straight after it, then \" gold\".",
                Solution = """
                    string[] wares = ["Sword", "Shield", "Bow"];
                    int[] prices = [30, 25, 40];

                    for (int i = 0; i < wares.Length; i++)
                    {
                        Console.WriteLine($"{wares[i],-8}{prices[i],3} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e4",
                Tier = ExerciseTier.Core,
                Title = "A dotted line",
                Prompt = """
                    Write a program that prints this price line, with `Healing potion` padded with dots to 20 characters:

                    ```text
                    Healing potion...... 12 gold
                    ```
                    """,
                ExpectedOutput = "Healing potion...... 12 gold",
                MustContain = ["PadRight(20, '.')"],
                MustNotContain = ["......"],
                Hint = "PadRight takes the width and then the char to pad with, in single quotes.",
                Solution = """
                    string item = "Healing potion";
                    Console.WriteLine($"{item.PadRight(20, '.')} 12 gold");
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the party table",
                Prompt = """
                    Without looking back, write a program with `string[] names = ["Ayla", "Bram", "Wren"];` and `int[] health = [120, 95, 8];` that prints a row for each hero: the name 6 characters wide on the left, then the health 4 characters wide on the right:

                    ```text
                    Ayla   120
                    Bram    95
                    Wren     8
                    ```
                    """,
                ExpectedOutput = "Ayla   120\nBram    95\nWren     8",
                MustContain = ["for ("],
                MustNotContain = ["Ayla   120"],
                Hint = "A for loop over the indexes, with {names[i],-6}{health[i],4} in each row.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Wren"];
                    int[] health = [120, 95, 8];

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i],-6}{health[i],4}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A bar-drawing method",
                Prompt = """
                    Write a method `string Bar(int value, int max)` at the bottom of the file that draws a bar with PadRight, with no loop: `value` hash signs, then dashes up to `max` characters, all in square brackets. Use it to print a health bar of 10 out of 20 and a mana bar of 4 out of 20:

                    ```text
                    HP   [##########----------]
                    Mana [####----------------]
                    ```
                    """,
                ExpectedOutput = "HP   [##########----------]\nMana [####----------------]",
                MustContain = ["string Bar(int value, int max)", "PadRight("],
                MustNotContain = ["##", "--"],
                Hint = "Start from empty text: \"\".PadRight(value, '#') gives the hash signs, and padding that to max with '-' adds the dashes.",
                Solution = """
                    Console.WriteLine($"HP   {Bar(10, 20)}");
                    Console.WriteLine($"Mana {Bar(4, 20)}");

                    string Bar(int value, int max) => "[" + "".PadRight(value, '#').PadRight(max, '-') + "]";
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Pad a number",
                Prompt = """
                    The compiler reports **CS1061**, `'int' does not contain a definition for 'PadLeft'`. PadLeft belongs to strings. Fix it so the program prints:

                    ```text
                    Score:   950
                    ```
                    """,
                StarterCode = """
                    int score = 950;
                    Console.WriteLine("Score:" + score.PadLeft(6));
                    """,
                ExpectedOutput = "Score:   950",
                MustNotContain = ["Score:   950"],
                Hint = "Turn the number into text first with ToString(), then pad it. Or use {score,6} in a $\"...\" string.",
                Solution = """
                    int score = 950;
                    Console.WriteLine("Score:" + score.ToString().PadLeft(6));
                    """,
            },
            new Exercise
            {
                Id = "1.9.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The merchant's ledger",
                Prompt = """
                    A merchant keeps a ledger of what she bought. Write a program with `string[] items = ["Wolf pelt", "Boar tusk", "Healing herb"];`, `int[] counts = [4, 2, 10];` and `int[] prices = [3, 5, 1];`, and print a row for each item: the item 12 wide on the left, the count 3 wide on the right, ` x`, the price 4 wide on the right, ` =`, and the row's cost (count times price) 5 wide on the right. Under the rows, print a line of 28 dashes made with PadRight, then `Total` 23 wide on the left and the total cost 5 wide on the right:

                    ```text
                    Wolf pelt     4 x   3 =   12
                    Boar tusk     2 x   5 =   10
                    Healing herb 10 x   1 =   10
                    ----------------------------
                    Total                     32
                    ```
                    """,
                ExpectedOutput = "Wolf pelt     4 x   3 =   12\nBoar tusk     2 x   5 =   10\nHealing herb 10 x   1 =   10\n----------------------------\nTotal                     32",
                MustContain = ["for (", "PadRight("],
                MustNotContain = ["----", "Wolf pelt  "],
                Hint = "In the loop, work out each row's cost and add it to a running total. Each row is one $\"...\" string with five alignments: a minus for the item, none for the numbers.",
                Solution = """
                    string[] items = ["Wolf pelt", "Boar tusk", "Healing herb"];
                    int[] counts = [4, 2, 10];
                    int[] prices = [3, 5, 1];
                    int total = 0;

                    for (int i = 0; i < items.Length; i++)
                    {
                        int cost = counts[i] * prices[i];
                        total += cost;
                        Console.WriteLine($"{items[i],-12}{counts[i],3} x{prices[i],4} ={cost,5}");
                    }

                    Console.WriteLine("".PadRight(28, '-'));
                    Console.WriteLine($"{"Total",-23}{total,5}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.11.d1",
                Prompt = """
                    The names in this list should sit on the left of their column, but they're on the right. Fix it so it prints:

                    ```text
                    Ayla      |
                    Bramwell  |
                    ```
                    """,
                BrokenCode = """
                    string[] names = ["Ayla", "Bramwell"];
                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name,10}|");
                    }
                    """,
                ExpectedOutput = "Ayla      |\nBramwell  |",
                Hint = "Without a minus, the value sits on the right. Which sign puts it on the left?",
                Solution = """
                    string[] names = ["Ayla", "Bramwell"];
                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name,-10}|");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.11.d2",
                Prompt = """
                    The levels in this table should all end in the same column, but the long name pushes its row out of line. Make the name column wide enough for every name, so it prints:

                    ```text
                    Ayla         7
                    Thornbeard  12
                    Bo           3
                    ```
                    """,
                BrokenCode = """
                    string[] names = ["Ayla", "Thornbeard", "Bo"];
                    int[] levels = [7, 12, 3];
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i],-6}{levels[i],3}");
                    }
                    """,
                ExpectedOutput = "Ayla         7\nThornbeard  12\nBo           3",
                Hint = "Thornbeard has 10 letters, and padding never cuts. Count the width the expected output gives the names: one more than the longest.",
                Solution = """
                    string[] names = ["Ayla", "Thornbeard", "Bo"];
                    int[] levels = [7, 12, 3];
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i],-11}{levels[i],3}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is padding?",
                null,
                ["Extra spaces added to text to make it a set width", "Spaces cut from the ends of text", "The gap between two lines", "A kind of string"],
                0,
                "Padding fills text out to a width, so that columns line up."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine($\"[{\"ab\",4}]\");",
                ["[  ab]", "[ab  ]", "[ab4]", "[    ab]"],
                0,
                "No minus, so ab sits on the right of 4 characters, with 2 spaces in front."),
            new QuizQuestion(
                "In {name,-10}, what does the minus do?",
                null,
                ["Puts the spaces on the right, so the name sits on the left", "Takes 10 characters off the name", "Puts the spaces on the left", "Cuts the name to 10 characters"],
                0,
                "A minus means left alignment: the value first, then spaces. No minus means right alignment."),
            new QuizQuestion(
                "What does \"Hi\".PadLeft(5, '*') give back?",
                null,
                ["***Hi", "Hi***", "*****Hi", "*Hi**"],
                0,
                "PadLeft fills on the left with the char you give it, until the text is 5 wide."),
            new QuizQuestion(
                "What happens when text is longer than the width you pad it to?",
                null,
                ["It's left as it is: padding never cuts", "It's cut down to the width", "The program crashes", "It carries on to the next line"],
                0,
                "Padding only ever adds. Choose a width that fits the longest item in the column."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.11.c1", "What's the difference between PadLeft and PadRight?", "PadLeft adds spaces on the left, so text sits on the right. PadRight adds them on the right, so text sits on the left."),
            new RecapCard("1.9.11.c2", "How do you set a width inside $\"...\"?", "With a comma and a number: {value,8} sits on the right of 8 characters, and {value,-8} on the left."),
            new RecapCard("1.9.11.c3", "Why line numbers up on the right?", "So their units, tens and hundreds sit in the same columns, and they're easy to compare."),
        ],
    };

    private static LessonContent BuildingLongText() => new()
    {
        LessonId = "1.9.12",
        Concept = """
            Sometimes you build text a piece at a time: a combat log, a line per round; a map, a character per tile; a report, a line per item. You can do it with `+=`, but strings are immutable, so every `+=` makes a whole new string and copies everything written so far into it. For a few pieces, that's nothing. For thousands, the copying adds up.

            A **StringBuilder** is made for this job. It keeps its text in a space that can grow, so adding to the end doesn't copy what's already there. When you've finished, you ask it for the finished string.

            Think of writing a long message on postcards: every time you add a sentence, you copy the whole message so far onto a fresh card. A notebook is the StringBuilder: you just write the next line.

            ```
            System.Text.StringBuilder log = new System.Text.StringBuilder();
            log.AppendLine("Round 1: the wolf bites for 7.");
            log.AppendLine("Round 2: you strike for 12.");
            log.Append("The wolf flees.");

            string text = log.ToString();
            Console.WriteLine(text);
            ```

            ```text
            Round 1: the wolf bites for 7.
            Round 2: you strike for 12.
            The wolf flees.
            ```

            **Piece by piece:**

            - `System.Text.StringBuilder` is the type's full name. StringBuilder belongs to a group of tools called System.Text, and C# needs that name in front of it. Lesson 1.18.5 shows how to write just StringBuilder.
            - `new System.Text.StringBuilder()` makes a new, empty StringBuilder. `new` makes an **object**: a value that holds its own data, here the text so far, and has methods that work on it. Values like `42` and `"Ayla"` can be written straight into your code; a StringBuilder has to be made with `new`. Part 2 is all about objects.
            - `Append` adds text to the end. `AppendLine` adds text and then a line break; with nothing in its brackets, it adds just the line break.
            - `ToString()` gives back everything so far as one ordinary string.

            **A StringBuilder does change.** Unlike a string, it isn't immutable: `log.Append("Victory!");` on a line of its own really does add to `log`. There's nothing to keep, and no need for `log = ...`.

            **The rules:**

            1. Make it once, before the loop, with `new`.
            2. Append and AppendLine inside the loop.
            3. Call ToString() once, at the end, when you need the string.
            4. Its `Length` tells you how many characters it holds so far.
            5. For a few pieces, `$"..."` or `+` is simpler and just as good. Reach for a StringBuilder when you're adding to text over and over.

            **Common mistakes:**

            - Leaving off `System.Text.`: `StringBuilder log = new StringBuilder();` is **CS0246**, `The type or namespace name 'StringBuilder' could not be found (are you missing a using directive or an assembly reference?)`.
            - Putting it straight into a string variable: `string text = log;` is **CS0029**, `Cannot implicitly convert type 'System.Text.StringBuilder' to 'string'`. Use `log.ToString()`.
            - Leaving out `new`: `System.Text.StringBuilder log;` makes a variable with no StringBuilder in it, and using it is **CS0165**, `Use of unassigned local variable 'log'`.
            """,
        UnderTheHood = """
            Inside, a StringBuilder keeps its characters in a block of memory with room to spare. Append copies just the new characters into the spare room. When the room runs out, it adds another block, without moving what it already has. ToString copies everything into one new string at the end.

            A string can't do that, because it's immutable: `text += piece` builds a new string, copying all the old characters and then the new ones. Build 1,000 lines that way and the first line is copied about 1,000 times, the second about 999 times, and so on. With a StringBuilder, each line is copied in once, and once more by ToString.

            `Console.WriteLine(log)` works too, without ToString. Given something that isn't a string, WriteLine asks it for its text with ToString, and a StringBuilder gives back what it holds. The same happens in `$"..."`: `{log}` shows its text.

            AppendLine adds the line break of the device it runs on. That's one character on a phone, but two on Windows, which matters if you count the Length of text built with it.
            """,
        Examples =
        [
            new WorkedExample(
                "A combat log",
                """
                System.Text.StringBuilder log = new System.Text.StringBuilder();
                int wolfHealth = 30;
                int round = 0;

                while (wolfHealth > 0)
                {
                    round++;
                    wolfHealth -= 12;
                    log.AppendLine($"Round {round}: you strike for 12.");
                }
                log.Append($"The wolf falls after {round} rounds.");

                Console.WriteLine(log.ToString());
                """,
                """
                This prints three lines, `Round 1: you strike for 12.` to `Round 3: you strike for 12.`, then `The wolf falls after 3 rounds.`

                The StringBuilder is made once, before the loop. Each round adds one line to it with AppendLine. After the loop, Append adds the last line without a line break, because WriteLine adds one when the log is printed.

                **Try this:** change the strike to 7 damage, in both places. The log grows to 5 rounds, and nothing else needs changing.
                """),
            new WorkedExample(
                "A map, one tile at a time",
                """
                System.Text.StringBuilder map = new System.Text.StringBuilder();
                for (int row = 0; row < 3; row++)
                {
                    for (int col = 0; col < 5; col++)
                    {
                        if (row == 1 && col == 2)
                        {
                            map.Append('@');
                        }
                        else
                        {
                            map.Append('.');
                        }
                    }
                    map.AppendLine();
                }

                Console.Write(map);
                """,
                """
                This prints a 5 by 3 map of `.` tiles, with an `@` for the hero in the middle of the second row.

                Append takes a char as happily as a string. The inner loop adds one row's tiles, and `AppendLine()` with empty brackets ends the row. `Console.Write(map)` prints the StringBuilder's text, which already ends with a line break, so Write is enough.

                **Try this:** make the map 8 columns wide, and move the hero to column 5.
                """),
            new WorkedExample(
                "Commas between, never at the end",
                """
                string[] loot = ["pelt", "fang", "claw", "meat"];
                System.Text.StringBuilder list = new System.Text.StringBuilder();

                foreach (string item in loot)
                {
                    if (list.Length > 0)
                    {
                        list.Append(", ");
                    }
                    list.Append(item);
                }

                Console.WriteLine($"You collect: {list}.");
                """,
                """
                This prints `You collect: pelt, fang, claw, meat.`

                Before each item except the first, the loop adds `, `. It knows which is the first because the StringBuilder is still empty then: its Length is 0. string.Join does the same job in one line, but this way works even when you decide item by item what to add.

                **Try this:** skip the fang, with an if around the two Appends, and check the commas still come out right.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                System.Text.StringBuilder name = new System.Text.StringBuilder();
                name.Append("Ash");
                name.Append("vale");
                Console.WriteLine(name.ToString());
                """,
                "What does this print?",
                ["Ashvale", "Ash vale", "Ash and vale on separate lines", "vale"],
                0,
                "Append adds to the end with nothing in between, and both pieces stay: Ashvale."),
            new PredictQuestion(
                """
                System.Text.StringBuilder tally = new System.Text.StringBuilder();
                tally.Append("ab");
                tally.Append("cd");
                Console.WriteLine(tally.Length);
                """,
                "What does this print?",
                ["4", "2", "abcd", "0"],
                0,
                "Length counts every character the StringBuilder holds so far: a, b, c and d."),
            new PredictQuestion(
                """
                string word = "Ember";
                word.ToUpper();

                System.Text.StringBuilder place = new System.Text.StringBuilder();
                place.Append("Ember");
                place.Append("fall");

                Console.WriteLine($"{word} {place}");
                """,
                "What does this print?",
                ["Ember Emberfall", "EMBER Emberfall", "Ember Ember", "EMBER Ember"],
                0,
                "A string never changes, and ToUpper's copy wasn't kept. A StringBuilder does change: each Append adds to it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.12.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first builder",
                Prompt = """
                    Write a program that makes a StringBuilder, appends `Ember` and then `fall`, and prints the finished text with ToString:

                    ```text
                    Emberfall
                    ```
                    """,
                ExpectedOutput = "Emberfall",
                MustContain = ["new System.Text.StringBuilder()", ".Append(", ".ToString()"],
                MustNotContain = ["\"Emberfall\""],
                Hint = "Make it with new, Append each piece, then print what ToString() gives back.",
                Solution = """
                    System.Text.StringBuilder place = new System.Text.StringBuilder();
                    place.Append("Ember");
                    place.Append("fall");
                    Console.WriteLine(place.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e2",
                Tier = ExerciseTier.Core,
                Title = "A stat sheet",
                Prompt = """
                    Write a program that uses AppendLine to build these three lines in a StringBuilder, then prints them all with one `Console.Write`:

                    ```text
                    Might 14
                    Finesse 11
                    Lore 9
                    ```
                    """,
                ExpectedOutput = "Might 14\nFinesse 11\nLore 9",
                MustContain = ["AppendLine(", "Console.Write("],
                Hint = "Each AppendLine adds a line and its line break. The text already ends with a line break, so Console.Write, not WriteLine, prints it.",
                Solution = """
                    System.Text.StringBuilder sheet = new System.Text.StringBuilder();
                    sheet.AppendLine("Might 14");
                    sheet.AppendLine("Finesse 11");
                    sheet.AppendLine("Lore 9");
                    Console.Write(sheet.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e3",
                Tier = ExerciseTier.Core,
                Title = "Out with +=",
                Prompt = """
                    This program builds a countdown with `+=`. Change it to build the countdown in a StringBuilder instead, with no `+=`, so it prints the same:

                    ```text
                    5 4 3 2 1 Go!
                    ```
                    """,
                StarterCode = """
                    string countdown = "";
                    for (int i = 5; i >= 1; i--)
                    {
                        countdown += $"{i} ";
                    }
                    countdown += "Go!";
                    Console.WriteLine(countdown);
                    """,
                ExpectedOutput = "5 4 3 2 1 Go!",
                MustContain = ["StringBuilder", ".Append("],
                MustNotContain = ["+="],
                Hint = "Make the StringBuilder before the loop. Each += becomes an Append, and the WriteLine prints countdown.ToString().",
                Solution = """
                    System.Text.StringBuilder countdown = new System.Text.StringBuilder();
                    for (int i = 5; i >= 1; i--)
                    {
                        countdown.Append($"{i} ");
                    }
                    countdown.Append("Go!");
                    Console.WriteLine(countdown.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e4",
                Tier = ExerciseTier.Core,
                Title = "How long so far?",
                Prompt = """
                    Write a program that appends the names in `string[] party = ["Ayla", "Bram", "Wren"];` to a StringBuilder with a foreach loop, with nothing between them, then prints the text and its Length:

                    ```text
                    AylaBramWren
                    12 characters
                    ```
                    """,
                ExpectedOutput = "AylaBramWren\n12 characters",
                MustContain = ["foreach (", ".Length"],
                MustNotContain = ["AylaBramWren", "12"],
                Hint = "Append each name in the loop. Afterwards, the StringBuilder's Length is the number of characters it holds.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Wren"];
                    System.Text.StringBuilder names = new System.Text.StringBuilder();
                    foreach (string name in party)
                    {
                        names.Append(name);
                    }
                    Console.WriteLine(names.ToString());
                    Console.WriteLine($"{names.Length} characters");
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a row of trees",
                Prompt = """
                    Without looking back, write a program that builds a row of 12 trees, each a `^`, with a for loop and a StringBuilder, then prints it:

                    ```text
                    ^^^^^^^^^^^^
                    ```
                    """,
                ExpectedOutput = "^^^^^^^^^^^^",
                MustContain = ["StringBuilder", "for ("],
                MustNotContain = ["^^"],
                Hint = "A StringBuilder made before the loop, one Append each time round, and ToString at the end.",
                Solution = """
                    System.Text.StringBuilder trees = new System.Text.StringBuilder();
                    for (int i = 0; i < 12; i++)
                    {
                        trees.Append('^');
                    }
                    Console.WriteLine(trees.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The walls of a room",
                Prompt = """
                    Write a program that builds a room 6 tiles wide and 4 rows high in a StringBuilder, one tile at a time: `#` on the edges, and `.` inside. End each row with AppendLine(), then print the room:

                    ```text
                    ######
                    #....#
                    #....#
                    ######
                    ```
                    """,
                ExpectedOutput = "######\n#....#\n#....#\n######",
                MustContain = ["StringBuilder", "AppendLine()"],
                MustNotContain = ["##", ".."],
                Hint = "Two loops, one inside the other, for rows and columns. A tile is on the edge when its row is 0 or 3, or its column is 0 or 5.",
                Solution = """
                    System.Text.StringBuilder room = new System.Text.StringBuilder();
                    for (int row = 0; row < 4; row++)
                    {
                        for (int col = 0; col < 6; col++)
                        {
                            if (row == 0 || row == 3 || col == 0 || col == 5)
                            {
                                room.Append('#');
                            }
                            else
                            {
                                room.Append('.');
                            }
                        }
                        room.AppendLine();
                    }
                    Console.Write(room.ToString());
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Commas between",
                Prompt = """
                    This program runs the party's names together. Add `, ` before every name except the first, by checking the StringBuilder's Length, so it prints:

                    ```text
                    Party: Ayla, Bram, Wren, Isolde
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Wren", "Isolde"];
                    System.Text.StringBuilder line = new System.Text.StringBuilder();

                    foreach (string name in party)
                    {
                        line.Append(name);
                    }

                    Console.WriteLine($"Party: {line}");
                    """,
                ExpectedOutput = "Party: Ayla, Bram, Wren, Isolde",
                MustContain = [".Length"],
                MustNotContain = ["string.Join"],
                Hint = "Inside the loop, before appending the name: if line.Length is more than 0, there's already a name in it, so append \", \" first.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Wren", "Isolde"];
                    System.Text.StringBuilder line = new System.Text.StringBuilder();

                    foreach (string name in party)
                    {
                        if (line.Length > 0)
                        {
                            line.Append(", ");
                        }
                        line.Append(name);
                    }

                    Console.WriteLine($"Party: {line}");
                    """,
            },
            new Exercise
            {
                Id = "1.9.12.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The battle report",
                Prompt = """
                    You have 40 health and a troll has 30. Each round, you strike first for 9 damage. If the troll is still standing, it strikes back for 6. Build a report in a StringBuilder with one line per round: `Round 1: troll 21, you 34`, or `Round 4: the troll falls!` in the round it drops to 0 or below. Then add `Victory with 22 HP left.`, with the health you have left, and print the whole report with one WriteLine:

                    ```text
                    Round 1: troll 21, you 34
                    Round 2: troll 12, you 28
                    Round 3: troll 3, you 22
                    Round 4: the troll falls!
                    Victory with 22 HP left.
                    ```
                    """,
                ExpectedOutput = "Round 1: troll 21, you 34\nRound 2: troll 12, you 28\nRound 3: troll 3, you 22\nRound 4: the troll falls!\nVictory with 22 HP left.",
                MustContain = ["StringBuilder", "AppendLine(", "while ("],
                MustNotContain = ["Round 1"],
                Hint = "A while loop that runs while the troll has health left. Inside: count the round, take 9 off the troll, then either add the falls line, or take 6 off you and add the round's line.",
                Solution = """
                    int hero = 40;
                    int troll = 30;
                    int round = 0;
                    System.Text.StringBuilder report = new System.Text.StringBuilder();

                    while (troll > 0)
                    {
                        round++;
                        troll -= 9;
                        if (troll <= 0)
                        {
                            report.AppendLine($"Round {round}: the troll falls!");
                        }
                        else
                        {
                            hero -= 6;
                            report.AppendLine($"Round {round}: troll {troll}, you {hero}");
                        }
                    }

                    report.Append($"Victory with {hero} HP left.");
                    Console.WriteLine(report.ToString());
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.12.d1",
                Prompt = """
                    The compiler reports **CS0029**, `Cannot implicitly convert type 'System.Text.StringBuilder' to 'string'`, on line 4. Fix it so the program prints:

                    ```text
                    You find 3 arrows.
                    ```
                    """,
                BrokenCode = """
                    System.Text.StringBuilder note = new System.Text.StringBuilder();
                    note.Append("You find ");
                    note.Append("3 arrows.");
                    string text = note;
                    Console.WriteLine(text);
                    """,
                ExpectedOutput = "You find 3 arrows.",
                Hint = "A StringBuilder isn't a string. Which method gives back the string it has built?",
                Solution = """
                    System.Text.StringBuilder note = new System.Text.StringBuilder();
                    note.Append("You find ");
                    note.Append("3 arrows.");
                    string text = note.ToString();
                    Console.WriteLine(text);
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.12.d2",
                Prompt = """
                    The compiler reports **CS0246**, `The type or namespace name 'StringBuilder' could not be found`, on line 1. Fix it so the program prints:

                    ```text
                    EMBERFALL
                    ```
                    """,
                BrokenCode = """
                    StringBuilder title = new StringBuilder();
                    title.Append("EMBER");
                    title.Append("FALL");
                    Console.WriteLine(title.ToString());
                    """,
                ExpectedOutput = "EMBERFALL",
                Hint = "StringBuilder belongs to System.Text. Write its full name, in both places on line 1.",
                Solution = """
                    System.Text.StringBuilder title = new System.Text.StringBuilder();
                    title.Append("EMBER");
                    title.Append("FALL");
                    Console.WriteLine(title.ToString());
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why use a StringBuilder instead of += in a long loop?",
                null,
                ["Each += makes a new string and copies everything so far; a StringBuilder just adds to the end", "+= doesn't work inside loops", "A StringBuilder makes shorter text", "A string can't hold more than 100 characters"],
                0,
                "Strings are immutable, so += can only make a new one. A StringBuilder has room to grow, so adding is cheap."),
            new QuizQuestion(
                "What does AppendLine(\"Hi\") add?",
                null,
                ["Hi, and then a line break", "A line break, and then Hi", "Just Hi", "Just a blank line"],
                0,
                "AppendLine adds its text and then ends the line, like WriteLine does on the screen."),
            new QuizQuestion(
                "How do you get the finished string from a StringBuilder called log?",
                null,
                ["log.ToString()", "log.Text", "log.Length", "log.Append()"],
                0,
                "ToString gives back everything the StringBuilder holds, as one ordinary string."),
            new QuizQuestion(
                "In System.Text.StringBuilder log = new System.Text.StringBuilder();, what does new do?",
                null,
                ["Makes a new object: an empty StringBuilder", "Clears the console", "Makes a new string", "Makes the variable without anything in it"],
                0,
                "new makes an object. Without it, the variable would have no StringBuilder in it at all."),
            new QuizQuestion(
                "What is an object?",
                null,
                ["A value made with new, which holds its own data and has methods", "Any variable", "A kind of loop", "A string in double quotes"],
                0,
                "A StringBuilder is an object: it holds its text, and has methods like Append and ToString. Part 2 explains objects fully."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.12.c1", "How do you make a StringBuilder?", "System.Text.StringBuilder log = new System.Text.StringBuilder();"),
            new RecapCard("1.9.12.c2", "What do Append and AppendLine do?", "Append adds text to the end. AppendLine adds text and then a line break."),
            new RecapCard("1.9.12.c3", "When is a StringBuilder worth it?", "When you add to text over and over, usually in a loop. For a few pieces, $\"...\" is simpler."),
        ],
    };

    private static LessonContent ProjectACommandReader() => new()
    {
        LessonId = "1.9.13",
        Concept = """
            **What you'll build:** a command reader, the part of a text adventure that understands what the player types. The player is in an old cellar. They can look around, go in four directions, take things and carry up to three of them, ask for help and quit, typing in any case and with as many spaces as they like. When they leave, the game shows a journal of everything they typed.

            It uses most of the unit: trimming and lower case, searching and cutting, splitting and joining, quotes in text, a raw string literal, padding and a StringBuilder, along with the loops, arrays and ifs from earlier units.

            **A sample run.** The program asks with `> `, written with Write so the player types on the same line. In the editor, what you type appears after each `> `. The sample shows only what the program prints, the way the checks see it. If the player types `look`, `take the rusty key`, `go up`, `n`, `bag`, `dance` and `quit`, the program prints:

            ```text
            THE OLD CELLAR
            Type help for a list of commands.
            > You are in a damp cellar. A ladder leads up.
            > You take the rusty key.
            > You can't go up.
            > You head north.
            > Bag (1 of 3):
              1. rusty key
            > I don't know how to "dance".
            > You climb the ladder and leave.
            Your journal:
            1. look
            2. take the rusty key
            3. go up
            4. n
            5. bag
            6. dance
            7. quit
            ```

            **The plan:**

            1. Read one command, and tidy it with Trim and ToLower.
            2. Keep reading in a loop until `quit`, and skip blank lines.
            3. Cut each command into a verb and a noun, and add `go`.
            4. Allow only four directions, with one-letter shortcuts.
            5. Take things, into a bag of three.
            6. List the bag, with the numbers lined up.
            7. Add a help screen, kept in a raw string literal.
            8. Keep a journal of every command in a StringBuilder, and show it at the end.

            Each step is one exercise, and each starts from your code for the step before. Run it after every step: the check runs the whole program, so it shows straight away if a new step breaks an old one.

            **One detail to know first.** Read each command with `Console.ReadLine() ?? "quit"`, not `?? ""`. When the checks run out of lines to type, ReadLine gives back null for ever. With `?? ""`, that's an endless stream of blank lines, and the loop never ends. With `?? "quit"`, running out of input quits the game.
            """,
        UnderTheHood = """
            A command reader is built in layers, and programmers build it in the same order as this project.

            **Tidy at the door.** The very first thing done with a typed line is tidying it: lower case, extra spaces gone. After that, the rest of the program can trust that the text is clean, and nothing else has to worry about capitals or spaces. Tidy in one place, and you can never forget to tidy somewhere.

            **Understand, then act.** The command is cut into a verb and a noun before anything happens. Then each verb has its own branch, which only has to think about its noun. Adding a new command means adding one branch, without touching the others.

            **Test the awkward cases on purpose.** Players type capitals, extra spaces, blank lines, half a command, and things the game has never heard of. Each step's check types some of those, because a reader that only works for perfect input doesn't work.

            **Keep the old checks.** Every step's check runs the whole program, earlier commands included. If adding take breaks look, you find out at once, while the change is small and fresh in your mind.

            **Know how it ends.** A loop that reads input needs a way out even when nobody types quit. Treating no more input as quit is that way out.
            """,
        Examples =
        [
            new WorkedExample(
                "A yes or no reader",
                """
                while (true)
                {
                    Console.Write("Open the door? ");
                    string typed = Console.ReadLine() ?? "no";
                    string answer = typed.Trim().ToLower();

                    if (answer == "yes" || answer == "y")
                    {
                        Console.WriteLine("The door creaks open.");
                        break;
                    }
                    else if (answer == "no" || answer == "n")
                    {
                        Console.WriteLine("You leave it shut.");
                        break;
                    }
                    else
                    {
                        Console.WriteLine($"\"{answer}\" isn't yes or no.");
                    }
                }
                """,
                """
                The same shape as the command reader, smaller: a loop that reads a line, tidies it, and decides what to do. A good answer leaves the loop with break; anything else is explained, and the loop asks again.

                On this page nobody types, so ReadLine gives back null, `?? "no"` turns it into `no`, and you'll see `Open the door? You leave it shut.` all on one line, because the prompt was written with Write.

                **Try this:** in the editor, answer `maybe`, then `  YES `.
                """),
            new WorkedExample(
                "Taking a command apart",
                """
                string typed = "  CAST  fire at   grey wolf ";
                string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string command = string.Join(" ", words);

                int at = command.IndexOf(" at ");
                string spell = command.Substring(5, at - 5);
                string target = command.Substring(at + 4);

                Console.WriteLine($"Command: [{command}]");
                Console.WriteLine($"Spell:   [{spell}]");
                Console.WriteLine($"Target:  [{target}]");
                """,
                """
                This prints `Command: [cast fire at grey wolf]`, `Spell:   [fire]` and `Target:  [grey wolf]`.

                Lower case, Split without empty pieces, and Join with single spaces turn the messy line into a tidy one. Then IndexOf finds ` at `, and Substring cuts out what's between `cast ` and ` at `, and what's after it.

                **Try this:** change typed to `cast frost bolt at the troll`. The spell can be two words, because the cut goes by where ` at ` is.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string typed = "  Take   LAMP ";
                string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                Console.WriteLine(string.Join(" ", words));
                """,
                "What does this print?",
                ["take lamp", "  take   lamp ", "Take LAMP", "takelamp"],
                0,
                "Lower case first, then Split leaves out every empty piece, so only take and lamp are left. Join puts one space between them."),
            new PredictQuestion(
                """
                string command = "look";
                int space = command.IndexOf(' ');
                Console.WriteLine(space);
                """,
                "What does this print?",
                ["-1", "0", "4", "It crashes"],
                0,
                "A one-word command has no space, so IndexOf gives -1. That's how the reader knows there's no noun."),
            new PredictQuestion(
                """
                string noun = "the old map";
                if (noun.StartsWith("the "))
                {
                    noun = noun.Substring(4);
                }
                Console.WriteLine(noun);
                """,
                "What does this print?",
                ["old map", "the old map", "ld map", "map"],
                0,
                "\"the \" is 4 characters, so Substring(4) starts just after it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.9.13.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: one command",
                Prompt = """
                    Without looking back, start the command reader. Print the title `THE OLD CELLAR`, then the prompt `> ` with Console.Write. Read one command with `Console.ReadLine() ?? "quit"`, and tidy it with Trim and ToLower. If it's `look`, print `You are in a damp cellar. A ladder leads up.` Otherwise print `I don't know how to "dance".`, with the tidy command between the quotes.

                    The check types `  Look `, so the output should be:

                    ```text
                    THE OLD CELLAR
                    > You are in a damp cellar. A ladder leads up.
                    ```
                    """,
                ExpectedOutput = "THE OLD CELLAR\n> You are in a damp cellar. A ladder leads up.",
                Input = ["  Look "],
                MustContain = ["Trim()", "ToLower()", "\\\""],
                Hint = "string command = typed.Trim().ToLower(); then an if and an else. The quotes in the else's message are written \\\".",
                Solution = """
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");

                    Console.Write("> ");
                    string typed = Console.ReadLine() ?? "quit";
                    string command = typed.Trim().ToLower();

                    if (command == "look")
                    {
                        Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                    }
                    else
                    {
                        Console.WriteLine($"I don't know how to \"{command}\".");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.13.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: until quit",
                Prompt = """
                    Put everything from the prompt down inside a `while (true)` loop. `quit` prints `You climb the ladder and leave.` and leaves the loop with break. A blank command, or one of only spaces, prints `Type a command.` and goes round again with continue.

                    The check types `look`, three spaces, `Dance` and then `quit`, so the output should be:

                    ```text
                    THE OLD CELLAR
                    > You are in a damp cellar. A ladder leads up.
                    > Type a command.
                    > I don't know how to "dance".
                    > You climb the ladder and leave.
                    ```
                    """,
                StarterCode = """
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");

                    Console.Write("> ");
                    string typed = Console.ReadLine() ?? "quit";
                    string command = typed.Trim().ToLower();

                    if (command == "look")
                    {
                        Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                    }
                    else
                    {
                        Console.WriteLine($"I don't know how to \"{command}\".");
                    }
                    """,
                ExpectedOutput = """
                    THE OLD CELLAR
                    > You are in a damp cellar. A ladder leads up.
                    > Type a command.
                    > I don't know how to "dance".
                    > You climb the ladder and leave.
                    """,
                Input = ["look", "   ", "Dance", "quit"],
                MustContain = ["while (true)", "break;", "continue;"],
                Hint = "After tidying, check for \"\" first, then quit, then look, then everything else. A line of only spaces trims down to \"\".",
                Solution = """
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string command = typed.Trim().ToLower();

                        if (command == "")
                        {
                            Console.WriteLine("Type a command.");
                            continue;
                        }

                        if (command == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (command == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{command}\".");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.13.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: verb and noun",
                Prompt = """
                    Cut each command into a verb and a noun. Lower the typed line, then split it at spaces with `StringSplitOptions.RemoveEmptyEntries`, which also deals with spaces at the ends, so Trim isn't needed any more. No words means a blank command. Join the words back with single spaces into `command`, then cut it at its first space: the `verb` before it, and the `noun` after it. With no space, the verb is the whole command and the noun is `""`.

                    Compare the verb from now on, and use it in the unknown message. Add `go`: `go north` prints `You head north.`, and `go` on its own prints `Go where?`

                    The check types `go   NORTH`, `go`, nothing at all, `dance wildly` and `quit`, so the output should be:

                    ```text
                    THE OLD CELLAR
                    > You head north.
                    > Go where?
                    > Type a command.
                    > I don't know how to "dance".
                    > You climb the ladder and leave.
                    ```
                    """,
                StarterCode = """
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string command = typed.Trim().ToLower();

                        if (command == "")
                        {
                            Console.WriteLine("Type a command.");
                            continue;
                        }

                        if (command == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (command == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{command}\".");
                        }
                    }
                    """,
                ExpectedOutput = """
                    THE OLD CELLAR
                    > You head north.
                    > Go where?
                    > Type a command.
                    > I don't know how to "dance".
                    > You climb the ladder and leave.
                    """,
                Input = ["go   NORTH", "go", "", "dance wildly", "quit"],
                MustContain = ["RemoveEmptyEntries", "string.Join(", "IndexOf(", "Substring("],
                Hint = "Start with string verb = command; and string noun = \"\";. If IndexOf finds a space, cut with Substring(0, space) and Substring(space + 1).",
                Solution = """
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (words.Length == 0)
                        {
                            Console.WriteLine("Type a command.");
                            continue;
                        }

                        string command = string.Join(" ", words);
                        int space = command.IndexOf(' ');
                        string verb = command;
                        string noun = "";
                        if (space != -1)
                        {
                            verb = command.Substring(0, space);
                            noun = command.Substring(space + 1);
                        }

                        if (verb == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (verb == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else if (verb == "go")
                        {
                            if (noun == "")
                            {
                                Console.WriteLine("Go where?");
                            }
                            else
                            {
                                Console.WriteLine($"You head {noun}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{verb}\".");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.13.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: four ways out",
                Prompt = """
                    Before the loop, add `string[] directions = ["north", "south", "east", "west"];` and `string[] shortcuts = ["n", "s", "e", "w"];`. After the verb and noun are cut, look the verb up in shortcuts with Array.IndexOf: if it's there, the verb becomes `go` and the noun the direction at the same index. For `go`, a noun that isn't one of the directions prints `You can't go up.`, with the noun.

                    The check types `n`, `go up`, `GO West` and `quit`, so the output should be:

                    ```text
                    THE OLD CELLAR
                    > You head north.
                    > You can't go up.
                    > You head west.
                    > You climb the ladder and leave.
                    ```
                    """,
                StarterCode = """
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (words.Length == 0)
                        {
                            Console.WriteLine("Type a command.");
                            continue;
                        }

                        string command = string.Join(" ", words);
                        int space = command.IndexOf(' ');
                        string verb = command;
                        string noun = "";
                        if (space != -1)
                        {
                            verb = command.Substring(0, space);
                            noun = command.Substring(space + 1);
                        }

                        if (verb == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (verb == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else if (verb == "go")
                        {
                            if (noun == "")
                            {
                                Console.WriteLine("Go where?");
                            }
                            else
                            {
                                Console.WriteLine($"You head {noun}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{verb}\".");
                        }
                    }
                    """,
                ExpectedOutput = "THE OLD CELLAR\n> You head north.\n> You can't go up.\n> You head west.\n> You climb the ladder and leave.",
                Input = ["n", "go up", "GO West", "quit"],
                MustContain = ["Array.IndexOf(shortcuts", "Array.IndexOf(directions"],
                Hint = "Array.IndexOf gives -1 when the value isn't in the array, just like a string's IndexOf.",
                Solution = """
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");

                    string[] directions = ["north", "south", "east", "west"];
                    string[] shortcuts = ["n", "s", "e", "w"];

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (words.Length == 0)
                        {
                            Console.WriteLine("Type a command.");
                            continue;
                        }

                        string command = string.Join(" ", words);
                        int space = command.IndexOf(' ');
                        string verb = command;
                        string noun = "";
                        if (space != -1)
                        {
                            verb = command.Substring(0, space);
                            noun = command.Substring(space + 1);
                        }

                        int shortcut = Array.IndexOf(shortcuts, verb);
                        if (shortcut != -1)
                        {
                            verb = "go";
                            noun = directions[shortcut];
                        }

                        if (verb == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (verb == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else if (verb == "go")
                        {
                            if (noun == "")
                            {
                                Console.WriteLine("Go where?");
                            }
                            else if (Array.IndexOf(directions, noun) == -1)
                            {
                                Console.WriteLine($"You can't go {noun}.");
                            }
                            else
                            {
                                Console.WriteLine($"You head {noun}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{verb}\".");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.13.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: take it",
                Prompt = """
                    Before the loop, add a bag, `string[] bag = new string[3];`, and `int carried = 0;`. Add `take`: `take rusty key` puts `rusty key` in the bag at index `carried`, adds 1 to carried, and prints `You take the rusty key.` A noun starting with `the ` loses it first, so `take the lamp` takes `lamp`: use StartsWith and Substring. `take` on its own prints `Take what?`, and taking a fourth thing prints `Your bag is full.`

                    The check types `take rusty key`, `take the lamp`, `take`, `take rope`, `take coin` and `quit`, so the output should be:

                    ```text
                    THE OLD CELLAR
                    > You take the rusty key.
                    > You take the lamp.
                    > Take what?
                    > You take the rope.
                    > Your bag is full.
                    > You climb the ladder and leave.
                    ```
                    """,
                StarterCode = """
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");

                    string[] directions = ["north", "south", "east", "west"];
                    string[] shortcuts = ["n", "s", "e", "w"];

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (words.Length == 0)
                        {
                            Console.WriteLine("Type a command.");
                            continue;
                        }

                        string command = string.Join(" ", words);
                        int space = command.IndexOf(' ');
                        string verb = command;
                        string noun = "";
                        if (space != -1)
                        {
                            verb = command.Substring(0, space);
                            noun = command.Substring(space + 1);
                        }

                        int shortcut = Array.IndexOf(shortcuts, verb);
                        if (shortcut != -1)
                        {
                            verb = "go";
                            noun = directions[shortcut];
                        }

                        if (verb == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (verb == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else if (verb == "go")
                        {
                            if (noun == "")
                            {
                                Console.WriteLine("Go where?");
                            }
                            else if (Array.IndexOf(directions, noun) == -1)
                            {
                                Console.WriteLine($"You can't go {noun}.");
                            }
                            else
                            {
                                Console.WriteLine($"You head {noun}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{verb}\".");
                        }
                    }
                    """,
                ExpectedOutput = "THE OLD CELLAR\n> You take the rusty key.\n> You take the lamp.\n> Take what?\n> You take the rope.\n> Your bag is full.\n> You climb the ladder and leave.",
                Input = ["take rusty key", "take the lamp", "take", "take rope", "take coin", "quit"],
                MustContain = ["StartsWith(\"the \")", "Substring(4)"],
                Hint = "Keep the noun in a new variable, item, and cut \"the \" off it if it's there. Then check, in order: empty, bag full, or take it.",
                Solution = """
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");

                    string[] directions = ["north", "south", "east", "west"];
                    string[] shortcuts = ["n", "s", "e", "w"];
                    string[] bag = new string[3];
                    int carried = 0;

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (words.Length == 0)
                        {
                            Console.WriteLine("Type a command.");
                            continue;
                        }

                        string command = string.Join(" ", words);
                        int space = command.IndexOf(' ');
                        string verb = command;
                        string noun = "";
                        if (space != -1)
                        {
                            verb = command.Substring(0, space);
                            noun = command.Substring(space + 1);
                        }

                        int shortcut = Array.IndexOf(shortcuts, verb);
                        if (shortcut != -1)
                        {
                            verb = "go";
                            noun = directions[shortcut];
                        }

                        if (verb == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (verb == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else if (verb == "go")
                        {
                            if (noun == "")
                            {
                                Console.WriteLine("Go where?");
                            }
                            else if (Array.IndexOf(directions, noun) == -1)
                            {
                                Console.WriteLine($"You can't go {noun}.");
                            }
                            else
                            {
                                Console.WriteLine($"You head {noun}.");
                            }
                        }
                        else if (verb == "take")
                        {
                            string item = noun;
                            if (item.StartsWith("the "))
                            {
                                item = item.Substring(4);
                            }

                            if (item == "")
                            {
                                Console.WriteLine("Take what?");
                            }
                            else if (carried == bag.Length)
                            {
                                Console.WriteLine("Your bag is full.");
                            }
                            else
                            {
                                bag[carried] = item;
                                carried++;
                                Console.WriteLine($"You take the {item}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{verb}\".");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.13.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: what's in the bag",
                Prompt = """
                    Add `bag`. With nothing carried, it prints `Your bag is empty.` Otherwise it prints `Bag (2 of 3):`, with how many things are carried and how many fit, then one line for each thing: its number, 3 characters wide on the right, a full stop, a space and the thing.

                    The check types `bag`, `take lamp`, `take the old map`, `BAG` and `quit`, so the output should be:

                    ```text
                    THE OLD CELLAR
                    > Your bag is empty.
                    > You take the lamp.
                    > You take the old map.
                    > Bag (2 of 3):
                      1. lamp
                      2. old map
                    > You climb the ladder and leave.
                    ```
                    """,
                StarterCode = """
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");

                    string[] directions = ["north", "south", "east", "west"];
                    string[] shortcuts = ["n", "s", "e", "w"];
                    string[] bag = new string[3];
                    int carried = 0;

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (words.Length == 0)
                        {
                            Console.WriteLine("Type a command.");
                            continue;
                        }

                        string command = string.Join(" ", words);
                        int space = command.IndexOf(' ');
                        string verb = command;
                        string noun = "";
                        if (space != -1)
                        {
                            verb = command.Substring(0, space);
                            noun = command.Substring(space + 1);
                        }

                        int shortcut = Array.IndexOf(shortcuts, verb);
                        if (shortcut != -1)
                        {
                            verb = "go";
                            noun = directions[shortcut];
                        }

                        if (verb == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (verb == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else if (verb == "go")
                        {
                            if (noun == "")
                            {
                                Console.WriteLine("Go where?");
                            }
                            else if (Array.IndexOf(directions, noun) == -1)
                            {
                                Console.WriteLine($"You can't go {noun}.");
                            }
                            else
                            {
                                Console.WriteLine($"You head {noun}.");
                            }
                        }
                        else if (verb == "take")
                        {
                            string item = noun;
                            if (item.StartsWith("the "))
                            {
                                item = item.Substring(4);
                            }

                            if (item == "")
                            {
                                Console.WriteLine("Take what?");
                            }
                            else if (carried == bag.Length)
                            {
                                Console.WriteLine("Your bag is full.");
                            }
                            else
                            {
                                bag[carried] = item;
                                carried++;
                                Console.WriteLine($"You take the {item}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{verb}\".");
                        }
                    }
                    """,
                ExpectedOutput = "THE OLD CELLAR\n> Your bag is empty.\n> You take the lamp.\n> You take the old map.\n> Bag (2 of 3):\n  1. lamp\n  2. old map\n> You climb the ladder and leave.",
                Input = ["bag", "take lamp", "take the old map", "BAG", "quit"],
                MustContain = [",3}"],
                Hint = "Loop from 0 while i < carried. The number shown is i + 1, so write {i + 1,3} for the 3-wide column.",
                Solution = """
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");

                    string[] directions = ["north", "south", "east", "west"];
                    string[] shortcuts = ["n", "s", "e", "w"];
                    string[] bag = new string[3];
                    int carried = 0;

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (words.Length == 0)
                        {
                            Console.WriteLine("Type a command.");
                            continue;
                        }

                        string command = string.Join(" ", words);
                        int space = command.IndexOf(' ');
                        string verb = command;
                        string noun = "";
                        if (space != -1)
                        {
                            verb = command.Substring(0, space);
                            noun = command.Substring(space + 1);
                        }

                        int shortcut = Array.IndexOf(shortcuts, verb);
                        if (shortcut != -1)
                        {
                            verb = "go";
                            noun = directions[shortcut];
                        }

                        if (verb == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (verb == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else if (verb == "go")
                        {
                            if (noun == "")
                            {
                                Console.WriteLine("Go where?");
                            }
                            else if (Array.IndexOf(directions, noun) == -1)
                            {
                                Console.WriteLine($"You can't go {noun}.");
                            }
                            else
                            {
                                Console.WriteLine($"You head {noun}.");
                            }
                        }
                        else if (verb == "take")
                        {
                            string item = noun;
                            if (item.StartsWith("the "))
                            {
                                item = item.Substring(4);
                            }

                            if (item == "")
                            {
                                Console.WriteLine("Take what?");
                            }
                            else if (carried == bag.Length)
                            {
                                Console.WriteLine("Your bag is full.");
                            }
                            else
                            {
                                bag[carried] = item;
                                carried++;
                                Console.WriteLine($"You take the {item}.");
                            }
                        }
                        else if (verb == "bag")
                        {
                            if (carried == 0)
                            {
                                Console.WriteLine("Your bag is empty.");
                            }
                            else
                            {
                                Console.WriteLine($"Bag ({carried} of {bag.Length}):");
                                for (int i = 0; i < carried; i++)
                                {
                                    Console.WriteLine($"{i + 1,3}. {bag[i]}");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{verb}\".");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.9.13.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: help",
                Prompt = """
                    Under the title, print `Type help for a list of commands.` Before the loop, keep this list in a string called `help`, written as one raw string literal, and make `help` print it. The blank-command message becomes `Type a command, or help.` Here's the list. Each description starts after 16 characters: 2 spaces, then the command padded to 14.

                    ```text
                    Commands:
                      look          look around
                      go <way>      north, south, east or west
                      n, s, e, w    short for go
                      take <item>   pick something up
                      bag           see what you carry
                      quit          leave the cellar
                    ```

                    The check types `help`, a single space and `quit`, so the output should be:

                    ```text
                    THE OLD CELLAR
                    Type help for a list of commands.
                    > Commands:
                      look          look around
                      go <way>      north, south, east or west
                      n, s, e, w    short for go
                      take <item>   pick something up
                      bag           see what you carry
                      quit          leave the cellar
                    > Type a command, or help.
                    > You climb the ladder and leave.
                    ```
                    """,
                StarterCode = """
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");

                    string[] directions = ["north", "south", "east", "west"];
                    string[] shortcuts = ["n", "s", "e", "w"];
                    string[] bag = new string[3];
                    int carried = 0;

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (words.Length == 0)
                        {
                            Console.WriteLine("Type a command.");
                            continue;
                        }

                        string command = string.Join(" ", words);
                        int space = command.IndexOf(' ');
                        string verb = command;
                        string noun = "";
                        if (space != -1)
                        {
                            verb = command.Substring(0, space);
                            noun = command.Substring(space + 1);
                        }

                        int shortcut = Array.IndexOf(shortcuts, verb);
                        if (shortcut != -1)
                        {
                            verb = "go";
                            noun = directions[shortcut];
                        }

                        if (verb == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (verb == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else if (verb == "go")
                        {
                            if (noun == "")
                            {
                                Console.WriteLine("Go where?");
                            }
                            else if (Array.IndexOf(directions, noun) == -1)
                            {
                                Console.WriteLine($"You can't go {noun}.");
                            }
                            else
                            {
                                Console.WriteLine($"You head {noun}.");
                            }
                        }
                        else if (verb == "take")
                        {
                            string item = noun;
                            if (item.StartsWith("the "))
                            {
                                item = item.Substring(4);
                            }

                            if (item == "")
                            {
                                Console.WriteLine("Take what?");
                            }
                            else if (carried == bag.Length)
                            {
                                Console.WriteLine("Your bag is full.");
                            }
                            else
                            {
                                bag[carried] = item;
                                carried++;
                                Console.WriteLine($"You take the {item}.");
                            }
                        }
                        else if (verb == "bag")
                        {
                            if (carried == 0)
                            {
                                Console.WriteLine("Your bag is empty.");
                            }
                            else
                            {
                                Console.WriteLine($"Bag ({carried} of {bag.Length}):");
                                for (int i = 0; i < carried; i++)
                                {
                                    Console.WriteLine($"{i + 1,3}. {bag[i]}");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{verb}\".");
                        }
                    }
                    """,
                ExpectedOutput = """
                    THE OLD CELLAR
                    Type help for a list of commands.
                    > Commands:
                      look          look around
                      go <way>      north, south, east or west
                      n, s, e, w    short for go
                      take <item>   pick something up
                      bag           see what you carry
                      quit          leave the cellar
                    > Type a command, or help.
                    > You climb the ladder and leave.
                    """,
                Input = ["help", " ", "quit"],
                MustContain = ["\"\"\""],
                Hint = "Open the raw string with \"\"\" at the end of the line string help = \"\"\", and close it with \"\"\"; lined up with the C of Commands.",
                Solution = """"
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");
                    Console.WriteLine("Type help for a list of commands.");

                    string[] directions = ["north", "south", "east", "west"];
                    string[] shortcuts = ["n", "s", "e", "w"];
                    string[] bag = new string[3];
                    int carried = 0;

                    string help = """
                        Commands:
                          look          look around
                          go <way>      north, south, east or west
                          n, s, e, w    short for go
                          take <item>   pick something up
                          bag           see what you carry
                          quit          leave the cellar
                        """;

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (words.Length == 0)
                        {
                            Console.WriteLine("Type a command, or help.");
                            continue;
                        }

                        string command = string.Join(" ", words);
                        int space = command.IndexOf(' ');
                        string verb = command;
                        string noun = "";
                        if (space != -1)
                        {
                            verb = command.Substring(0, space);
                            noun = command.Substring(space + 1);
                        }

                        int shortcut = Array.IndexOf(shortcuts, verb);
                        if (shortcut != -1)
                        {
                            verb = "go";
                            noun = directions[shortcut];
                        }

                        if (verb == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (verb == "help")
                        {
                            Console.WriteLine(help);
                        }
                        else if (verb == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else if (verb == "go")
                        {
                            if (noun == "")
                            {
                                Console.WriteLine("Go where?");
                            }
                            else if (Array.IndexOf(directions, noun) == -1)
                            {
                                Console.WriteLine($"You can't go {noun}.");
                            }
                            else
                            {
                                Console.WriteLine($"You head {noun}.");
                            }
                        }
                        else if (verb == "take")
                        {
                            string item = noun;
                            if (item.StartsWith("the "))
                            {
                                item = item.Substring(4);
                            }

                            if (item == "")
                            {
                                Console.WriteLine("Take what?");
                            }
                            else if (carried == bag.Length)
                            {
                                Console.WriteLine("Your bag is full.");
                            }
                            else
                            {
                                bag[carried] = item;
                                carried++;
                                Console.WriteLine($"You take the {item}.");
                            }
                        }
                        else if (verb == "bag")
                        {
                            if (carried == 0)
                            {
                                Console.WriteLine("Your bag is empty.");
                            }
                            else
                            {
                                Console.WriteLine($"Bag ({carried} of {bag.Length}):");
                                for (int i = 0; i < carried; i++)
                                {
                                    Console.WriteLine($"{i + 1,3}. {bag[i]}");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{verb}\".");
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "1.9.13.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the journal",
                Prompt = """
                    Keep a journal of every command typed, blank ones aside, in a StringBuilder made before the loop. As soon as `command` has been joined, count the turn and add a line to the journal, like `2. take the lamp`, with the command as it was tidied, before any shortcut turns it into something else. After the loop, print `Your journal:` and then the journal.

                    The check types `look`, `take the lamp`, nothing at all, `n`, `dance` and `quit`, so the output should be:

                    ```text
                    THE OLD CELLAR
                    Type help for a list of commands.
                    > You are in a damp cellar. A ladder leads up.
                    > You take the lamp.
                    > Type a command, or help.
                    > You head north.
                    > I don't know how to "dance".
                    > You climb the ladder and leave.
                    Your journal:
                    1. look
                    2. take the lamp
                    3. n
                    4. dance
                    5. quit
                    ```

                    That's the finished command reader.
                    """,
                StarterCode = """"
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");
                    Console.WriteLine("Type help for a list of commands.");

                    string[] directions = ["north", "south", "east", "west"];
                    string[] shortcuts = ["n", "s", "e", "w"];
                    string[] bag = new string[3];
                    int carried = 0;

                    string help = """
                        Commands:
                          look          look around
                          go <way>      north, south, east or west
                          n, s, e, w    short for go
                          take <item>   pick something up
                          bag           see what you carry
                          quit          leave the cellar
                        """;

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (words.Length == 0)
                        {
                            Console.WriteLine("Type a command, or help.");
                            continue;
                        }

                        string command = string.Join(" ", words);
                        int space = command.IndexOf(' ');
                        string verb = command;
                        string noun = "";
                        if (space != -1)
                        {
                            verb = command.Substring(0, space);
                            noun = command.Substring(space + 1);
                        }

                        int shortcut = Array.IndexOf(shortcuts, verb);
                        if (shortcut != -1)
                        {
                            verb = "go";
                            noun = directions[shortcut];
                        }

                        if (verb == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (verb == "help")
                        {
                            Console.WriteLine(help);
                        }
                        else if (verb == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else if (verb == "go")
                        {
                            if (noun == "")
                            {
                                Console.WriteLine("Go where?");
                            }
                            else if (Array.IndexOf(directions, noun) == -1)
                            {
                                Console.WriteLine($"You can't go {noun}.");
                            }
                            else
                            {
                                Console.WriteLine($"You head {noun}.");
                            }
                        }
                        else if (verb == "take")
                        {
                            string item = noun;
                            if (item.StartsWith("the "))
                            {
                                item = item.Substring(4);
                            }

                            if (item == "")
                            {
                                Console.WriteLine("Take what?");
                            }
                            else if (carried == bag.Length)
                            {
                                Console.WriteLine("Your bag is full.");
                            }
                            else
                            {
                                bag[carried] = item;
                                carried++;
                                Console.WriteLine($"You take the {item}.");
                            }
                        }
                        else if (verb == "bag")
                        {
                            if (carried == 0)
                            {
                                Console.WriteLine("Your bag is empty.");
                            }
                            else
                            {
                                Console.WriteLine($"Bag ({carried} of {bag.Length}):");
                                for (int i = 0; i < carried; i++)
                                {
                                    Console.WriteLine($"{i + 1,3}. {bag[i]}");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{verb}\".");
                        }
                    }
                    """",
                ExpectedOutput = """
                    THE OLD CELLAR
                    Type help for a list of commands.
                    > You are in a damp cellar. A ladder leads up.
                    > You take the lamp.
                    > Type a command, or help.
                    > You head north.
                    > I don't know how to "dance".
                    > You climb the ladder and leave.
                    Your journal:
                    1. look
                    2. take the lamp
                    3. n
                    4. dance
                    5. quit
                    """,
                Input = ["look", "take the lamp", "", "n", "dance", "quit"],
                MustContain = ["StringBuilder", "AppendLine("],
                Hint = "A counter and a StringBuilder before the loop. In the loop, straight after command is joined: turns++; then AppendLine. The journal already ends with a line break, so print it with Console.Write.",
                Solution = """"
                    // The old cellar: a command reader
                    Console.WriteLine("THE OLD CELLAR");
                    Console.WriteLine("Type help for a list of commands.");

                    string[] directions = ["north", "south", "east", "west"];
                    string[] shortcuts = ["n", "s", "e", "w"];
                    string[] bag = new string[3];
                    int carried = 0;
                    System.Text.StringBuilder journal = new System.Text.StringBuilder();
                    int turns = 0;

                    string help = """
                        Commands:
                          look          look around
                          go <way>      north, south, east or west
                          n, s, e, w    short for go
                          take <item>   pick something up
                          bag           see what you carry
                          quit          leave the cellar
                        """;

                    while (true)
                    {
                        Console.Write("> ");
                        string typed = Console.ReadLine() ?? "quit";
                        string[] words = typed.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

                        if (words.Length == 0)
                        {
                            Console.WriteLine("Type a command, or help.");
                            continue;
                        }

                        string command = string.Join(" ", words);
                        turns++;
                        journal.AppendLine($"{turns}. {command}");

                        int space = command.IndexOf(' ');
                        string verb = command;
                        string noun = "";
                        if (space != -1)
                        {
                            verb = command.Substring(0, space);
                            noun = command.Substring(space + 1);
                        }

                        int shortcut = Array.IndexOf(shortcuts, verb);
                        if (shortcut != -1)
                        {
                            verb = "go";
                            noun = directions[shortcut];
                        }

                        if (verb == "quit")
                        {
                            Console.WriteLine("You climb the ladder and leave.");
                            break;
                        }
                        else if (verb == "help")
                        {
                            Console.WriteLine(help);
                        }
                        else if (verb == "look")
                        {
                            Console.WriteLine("You are in a damp cellar. A ladder leads up.");
                        }
                        else if (verb == "go")
                        {
                            if (noun == "")
                            {
                                Console.WriteLine("Go where?");
                            }
                            else if (Array.IndexOf(directions, noun) == -1)
                            {
                                Console.WriteLine($"You can't go {noun}.");
                            }
                            else
                            {
                                Console.WriteLine($"You head {noun}.");
                            }
                        }
                        else if (verb == "take")
                        {
                            string item = noun;
                            if (item.StartsWith("the "))
                            {
                                item = item.Substring(4);
                            }

                            if (item == "")
                            {
                                Console.WriteLine("Take what?");
                            }
                            else if (carried == bag.Length)
                            {
                                Console.WriteLine("Your bag is full.");
                            }
                            else
                            {
                                bag[carried] = item;
                                carried++;
                                Console.WriteLine($"You take the {item}.");
                            }
                        }
                        else if (verb == "bag")
                        {
                            if (carried == 0)
                            {
                                Console.WriteLine("Your bag is empty.");
                            }
                            else
                            {
                                Console.WriteLine($"Bag ({carried} of {bag.Length}):");
                                for (int i = 0; i < carried; i++)
                                {
                                    Console.WriteLine($"{i + 1,3}. {bag[i]}");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine($"I don't know how to \"{verb}\".");
                        }
                    }

                    Console.WriteLine("Your journal:");
                    Console.Write(journal.ToString());
                    """",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.9.13.d1",
                Prompt = """
                    This program should print `You take the lamp.`, but there are two spaces between `the` and `lamp`. Fix the cut so it prints:

                    ```text
                    You take the lamp.
                    ```
                    """,
                BrokenCode = """
                    string command = "take lamp";
                    int space = command.IndexOf(' ');
                    string verb = command.Substring(0, space);
                    string noun = command.Substring(space);
                    Console.WriteLine($"You {verb} the {noun}.");
                    """,
                ExpectedOutput = "You take the lamp.",
                Hint = "Substring(space) starts at the space itself, so the noun begins with it.",
                Solution = """
                    string command = "take lamp";
                    int space = command.IndexOf(' ');
                    string verb = command.Substring(0, space);
                    string noun = command.Substring(space + 1);
                    Console.WriteLine($"You {verb} the {noun}.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.9.13.d2",
                Prompt = """
                    When the player types only spaces, this program crashes with `Index was outside the bounds of the array.` Make it print `Type a command.` when there are no words, and the verb otherwise. The check types three spaces, so the output should be:

                    ```text
                    > Type a command.
                    ```
                    """,
                BrokenCode = """
                    Console.Write("> ");
                    string typed = Console.ReadLine() ?? "quit";
                    string[] words = typed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    Console.WriteLine($"Verb: {words[0]}");
                    """,
                ExpectedOutput = "> Type a command.",
                Input = ["   "],
                Hint = "With every empty piece left out, a line of spaces splits into no words at all. Check words.Length before reading words[0].",
                Solution = """
                    Console.Write("> ");
                    string typed = Console.ReadLine() ?? "quit";
                    string[] words = typed.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    if (words.Length == 0)
                    {
                        Console.WriteLine("Type a command.");
                    }
                    else
                    {
                        Console.WriteLine($"Verb: {words[0]}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why tidy a command as soon as it's read?",
                null,
                ["So everything after can trust the text is clean, and nothing has to tidy it again", "Because ReadLine can only be used once", "Because Split only works on lower-case text", "To make the program run faster"],
                0,
                "Tidying in one place, straight away, means no later check can forget about capitals or spaces."),
            new QuizQuestion(
                "Why does the command reader read with ?? \"quit\" rather than ?? \"\"?",
                null,
                ["When input runs out, ReadLine gives back null for ever, and treating that as quit ends the loop", "Because \"\" isn't a string", "So the player can't quit by typing", "Because ?? only works with quit"],
                0,
                "With ?? \"\", running out of input would look like endless blank lines, and the loop would never stop."),
            new QuizQuestion(
                "Which inputs are most worth testing a command reader with?",
                null,
                ["Capitals, extra spaces, blank lines, missing nouns and a full bag", "Only the commands in the help list, typed neatly", "Only very long sentences", "None: the compiler checks it"],
                0,
                "Players type all of those. A reader that only works for perfect input doesn't really work."),
            new QuizQuestion(
                "In take the old map, which part is the verb?",
                null,
                ["take", "the", "map", "the old map"],
                0,
                "The verb is the first word, before the first space. Everything after it is the noun."),
        ],
        RecapCards =
        [
            new RecapCard("1.9.13.c1", "What are the steps of reading a typed command?", "Read it, tidy it (lower case, split without empty pieces, join with single spaces), then cut it into a verb and a noun."),
            new RecapCard("1.9.13.c2", "Why cut a command into a verb and a noun?", "So each verb gets its own branch, which only has to deal with whatever noun came with it."),
            new RecapCard("1.9.13.c3", "How do you test a program that reads commands?", "Type awkward things on purpose: capitals, extra spaces, blank lines, half a command, and words it doesn't know."),
        ],
    };
}
