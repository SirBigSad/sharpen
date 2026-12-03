namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.12, Strings in depth: immutability, the everyday methods, searching, splitting, trimming, comparing, culture, StringBuilder, chars, performance and encoding.</summary>
internal static class Unit_1_12
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        StringsAreImmutable(),
        CommonStringMethods(),
        SearchingAndReplacing(),
        SplittingAndJoining(),
        TrimmingAndPadding(),
        ComparingStrings(),
        CultureAndCase(),
        BuildingWithStringBuilder(),
        CharMethods(),
        StringPerformance(),
        TextEncoding(),
    ];

    private static LessonContent StringsAreImmutable() => new()
    {
        LessonId = "1.12.1",
        Concept = """
            Strings are everywhere in a text game: names, room descriptions, combat lines, quest logs. This unit is about working with them well, and it starts with the rule that shapes everything else: strings are **immutable**. Once a string has been made, its characters never change.

            You've already bumped into this. `name[0] = 'E';` is error **CS0200** (lesson 1.3.8): you can read a string's chars, but never write to them.

            **Methods give you a new string.** Every method that seems to change a string actually makes a new one and leaves the original alone. `ToUpper` doesn't turn `name` into capitals. It hands back a new, capitalised string, and `name` is exactly what it was.

            Think of a stone tablet. Once the mason has carved the words, they're fixed. To change them, the mason carves a new tablet. Anyone still holding the old tablet still reads the old words. Your variable is just a label saying which tablet is yours today.

            **The variable isn't the string.** Like an array variable (lesson 1.11.9), a string variable holds a reference to a string object. So in

            ```
            name = name.ToUpper();
            ```

            `ToUpper` makes a new string, and the assignment points `name` at it. The variable changed; no string did.

            **The classic bug** is calling a method and throwing its answer away:

            ```
            name.ToUpper();
            ```

            This compiles, runs, and changes nothing you can see. The new string is made and then lost. Store the answer, `name = name.ToUpper();`, or use it straight away, as in `Console.WriteLine(name.ToUpper());`.

            **Sharing is safe.** After `string saved = name;`, two variables refer to one string, just as with arrays. With arrays that's a trap, because a change through one name shows through the other. With strings it can't happen, because there's no way to change the string. `name += "!"` builds a new string and points `name` at it; `saved` still refers to the old one.

            **Changing one character** means building a new string. Join the pieces you want, as in `"B" + title[1..]`. Or copy the chars into an array with `ToCharArray()`, change the array, and make a new string from it with `new string(letters)`.

            **== compares the text.** For strings, `==` checks whether two strings hold the same chars in the same order, even when they're two separate objects (lesson 1.4.6). Arrays compare references instead (lesson 1.11.9).

            **Common errors:**

            - The silent bug: `name.ToUpper();` on its own line. No error, no change.
            - **CS0200**: property or indexer 'string.this[int]' cannot be assigned to -- it is read only, from `name[0] = 'E';`. `name.Length = 3;` gets the same error, naming 'string.Length'.
            - **CS0029**: cannot implicitly convert type 'char' to 'string', from `string first = name[0];`. An index gives one char. A range, `name[..1]`, gives a string.
            """,
        UnderTheHood = """
            **Built to size.** A string object holds its length and then its chars, side by side (lesson 1.3.8), with exactly enough room for the text and none to spare. There's nowhere for extra chars to go, and no method that writes into an existing string.

            **New strings, and sometimes the same one.** A method that changes text works out the new length, makes a new string of that size, and copies the chars in. When there's nothing to change, some methods skip the work and hand back the very same string: `Replace` does when it finds nothing to replace, and `Trim` does when there's nothing to trim. That's only safe because nobody can change the string they share.

            **Same text, different objects.** `==` compares text, but you can ask whether two variables refer to the very same object with `object.ReferenceEquals(a, b)`. String literals with the same text share one object, thanks to **interning** (lesson 1.3.8). Strings built while the program runs, by `+` or `new string`, are usually new objects, so two strings can be `==` and still not be the same object.

            **Why .NET made strings immutable:**

            - **Safe sharing.** Any number of variables, methods, or even threads running at once can use one string with no risk of it changing under them.
            - **Safe keys.** Dictionaries (unit 3.2) file things by their key. A key that could change after being filed would be lost.
            - **Safe checks.** Once you've checked that a file name or a command is allowed, it stays exactly what you checked.

            **The cost.** Every change makes a new string, and the old one becomes garbage for the garbage collector (lesson 1.11.9). For a handful of changes, that's nothing. Building a long text with `+=` in a loop copies everything so far on every pass, which is what `StringBuilder` (lesson 1.12.8) avoids.

            **Copies both ways.** `ToCharArray()` copies the chars into a new array, and `new string(letters)` copies them again into a new string. The array and the string never share memory, so changing the array afterwards can't reach the string.
            """,
        Examples =
        [
            new WorkedExample(
                "Methods hand back new strings",
                """
                string name = "ayla";

                name.ToUpper();
                Console.WriteLine($"After name.ToUpper(); it's still {name}");

                string shout = name.ToUpper();
                Console.WriteLine($"shout is {shout}, name is {name}");

                name = name.ToUpper();
                Console.WriteLine($"After name = name.ToUpper(); it's {name}");
                """,
                """
                The same method, used three ways.

                1. `name.ToUpper();` makes `"AYLA"` and throws it away. `name` is still `ayla`.
                2. `string shout = name.ToUpper();` keeps the new string in a new variable. Now there are two strings: `shout is AYLA, name is ayla`.
                3. `name = name.ToUpper();` points `name` at the new string. The last line prints `AYLA`.

                The original `"ayla"` never changed in any of them. Try `name.ToLower();` on its own line after step 3, then print `name`: still capitals.
                """),
            new WorkedExample(
                "A shared string is safe; a shared array isn't",
                """
                string town = "Ember";
                string saved = town;
                town += "fall";
                Console.WriteLine($"town: {town}, saved: {saved}");

                char[] letters = ['E', 'm', 'b', 'e', 'r'];
                char[] alias = letters;
                letters[0] = 'A';
                Console.WriteLine($"alias: {new string(alias)}");
                """,
                """
                Both halves start with two variables referring to one object.

                - `town += "fall"` builds a new string, `"Emberfall"`, and points `town` at it. `saved` still refers to the untouched `"Ember"`, so it prints `town: Emberfall, saved: Ember`.
                - `letters[0] = 'A'` changes the array itself, and `alias` refers to that same array. `new string(alias)` builds a string from its chars: `alias: Amber`.

                A string can't be changed, so sharing one never surprises you. An array can, so sharing one sometimes does.
                """),
            new WorkedExample(
                "Changing one letter means a new string",
                """
                string word = "bold";

                char[] letters = word.ToCharArray();
                letters[0] = 'c';
                string cold = new string(letters);

                string gold = "g" + word[1..];

                Console.WriteLine($"{word} -> {cold}");
                Console.WriteLine($"{word} -> {gold}");
                Console.WriteLine($"Still: {word}");
                """,
                """
                Two ways to get a string with one letter different.

                - `ToCharArray()` copies the four chars into a new `char[]`. Arrays can be changed, so `letters[0] = 'c'` works, and `new string(letters)` makes a new string from them: `cold`.
                - `word[1..]` is everything after the first letter, `"old"`, and `+` joins a `"g"` on the front: `gold`.

                It prints `bold -> cold`, `bold -> gold` and `Still: bold`. Try `word[0] = 'h';` to see CS0200 for yourself.
                """),
            new WorkedExample(
                "Equal text, different objects",
                """
                string a = "Wolf";
                char[] letters = ['W', 'o', 'l', 'f'];
                string b = new string(letters);
                string c = a;

                Console.WriteLine($"a == b: {a == b}");
                Console.WriteLine($"a and b are one object: {object.ReferenceEquals(a, b)}");
                Console.WriteLine($"a and c are one object: {object.ReferenceEquals(a, c)}");
                """,
                """
                - `a == b` is `True`: the two strings hold the same four chars, and `==` compares text.
                - `object.ReferenceEquals(a, b)` is `False`: `new string` built a separate object while the program ran.
                - `c = a` copied a reference, so `a` and `c` are one object: `True`.

                For strings you almost always want `==`. `ReferenceEquals` is here to show what's going on underneath, and you'll rarely need it in real code.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string spell = "fireball";
                spell.ToUpper();
                Console.WriteLine(spell);
                """,
                "What does this print?",
                ["fireball", "FIREBALL", "Fireball", "Nothing: it's an error to ignore the result of ToUpper"],
                0,
                "ToUpper returns a new string, and this code throws it away. spell is unchanged."),
            new PredictQuestion(
                """
                string a = "Bram";
                string b = a;
                a += " the Bold";
                Console.WriteLine(b);
                """,
                "What does this print?",
                ["Bram", "Bram the Bold", " the Bold", "Nothing: two variables can't share a string"],
                0,
                "+= builds a new string and points a at it. b still refers to the original \"Bram\"."),
            new PredictQuestion(
                """
                string first = "Ash";
                string second = "A" + "sh".ToLower();
                Console.WriteLine(first == second);
                """,
                "What does this print?",
                ["True", "False", "Nothing: == can't compare two strings", "Ash"],
                0,
                "second is a different object built at run time, but == compares the text, and both say Ash."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Keep the answer",
                Prompt = "The herald should cry `HAIL, WREN!`, but the program prints `HAIL, wren!`. `ToUpper` is called, but its answer is thrown away. Keep it, so the program prints `HAIL, WREN!`.",
                StarterCode = """
                    string hero = "wren";
                    hero.ToUpper();
                    Console.WriteLine($"HAIL, {hero}!");
                    """,
                ExpectedOutput = "HAIL, WREN!",
                MustContain = ["ToUpper()"],
                MustNotContain = ["WREN"],
                Hint = "ToUpper returns a new string. Assign it back: hero = hero.ToUpper();",
                Solution = """
                    string hero = "wren";
                    hero = hero.ToUpper();
                    Console.WriteLine($"HAIL, {hero}!");
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Loud and quiet",
                Prompt = "Make two new strings from `cry`: `loud` with `cry.ToUpper()` and `quiet` with `cry.ToLower()`. Print `Original: For Emberfall!`, `Loud: FOR EMBERFALL!` and `Quiet: for emberfall!`. The first line proves `cry` itself never changed.",
                StarterCode = """
                    string cry = "For Emberfall!";

                    // Make loud and quiet, then print all three.
                    """,
                ExpectedOutput = "Original: For Emberfall!\nLoud: FOR EMBERFALL!\nQuiet: for emberfall!",
                MustContain = ["cry.ToUpper()", "cry.ToLower()"],
                MustNotContain = ["FOR EMBERFALL", "for emberfall"],
                Hint = "string loud = cry.ToUpper(); keeps the new string in its own variable. Print cry, loud and quiet in interpolated strings.",
                Solution = """
                    string cry = "For Emberfall!";

                    string loud = cry.ToUpper();
                    string quiet = cry.ToLower();

                    Console.WriteLine($"Original: {cry}");
                    Console.WriteLine($"Loud: {loud}");
                    Console.WriteLine($"Quiet: {quiet}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Repaint the inn sign",
                Prompt = "The inn's new owner wants `The Rusty Nail` to read `The Rusty Sail`. Copy the chars with `ToCharArray()`, put `'S'` at index 10, and build `newSign` with `new string(...)`. The program should print `Old sign: The Rusty Nail` and `New sign: The Rusty Sail`.",
                StarterCode = """
                    string sign = "The Rusty Nail";

                    // Make newSign: the same text, but with 'S' at index 10.
                    string newSign = sign;

                    Console.WriteLine($"Old sign: {sign}");
                    Console.WriteLine($"New sign: {newSign}");
                    """,
                ExpectedOutput = "Old sign: The Rusty Nail\nNew sign: The Rusty Sail",
                MustContain = ["ToCharArray()", "new string("],
                MustNotContain = ["Rusty Sail"],
                Hint = "char[] letters = sign.ToCharArray(); gives you an array you're allowed to change. letters[10] = 'S'; then new string(letters).",
                Solution = """
                    string sign = "The Rusty Nail";

                    char[] letters = sign.ToCharArray();
                    letters[10] = 'S';
                    string newSign = new string(letters);

                    Console.WriteLine($"Old sign: {sign}");
                    Console.WriteLine($"New sign: {newSign}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A new first letter",
                Prompt = "The compiler says **CS0200**: Property or indexer 'string.this[int]' cannot be assigned to -- it is read only. Instead of changing a char, build a new string from `\"B\"` and the rest of `title` (a range from index 1), and assign it to `title`. It should print `Sir Corin the Bold`.",
                StarterCode = """
                    string title = "Wold";
                    title[0] = 'B';
                    Console.WriteLine($"Sir Corin the {title}");
                    """,
                ExpectedOutput = "Sir Corin the Bold",
                MustContain = ["[1..]"],
                MustNotContain = ["Bold", "title[0] ="],
                Hint = "title[1..] is \"old\". Join \"B\" on the front with + and store the result back in title.",
                Solution = """
                    string title = "Wold";
                    title = "B" + title[1..];
                    Console.WriteLine($"Sir Corin the {title}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Proper names",
                Prompt = "Write `string Capitalised(string word)`, which returns a new string: the first letter in upper case and the rest in lower case. Use ranges: `word[..1]` and `word[1..]`. An empty word comes back as it is. The program should print `[Ayla]`, `[Bram]`, `[]` and `[X]`.",
                StarterCode = """
                    Console.WriteLine($"[{Capitalised("aYLA")}]");
                    Console.WriteLine($"[{Capitalised("bRAM")}]");
                    Console.WriteLine($"[{Capitalised("")}]");
                    Console.WriteLine($"[{Capitalised("x")}]");

                    // Write Capitalised here.
                    """,
                ExpectedOutput = "[Ayla]\n[Bram]\n[]\n[X]",
                MustContain = ["string Capitalised(string word)", "[..1]", "[1..]"],
                MustNotContain = ["\"Ayla\"", "\"Bram\""],
                Hint = "If word.Length is 0, return word. Otherwise return word[..1].ToUpper() + word[1..].ToLower(). For \"x\", word[1..] is just an empty string.",
                Solution = """
                    Console.WriteLine($"[{Capitalised("aYLA")}]");
                    Console.WriteLine($"[{Capitalised("bRAM")}]");
                    Console.WriteLine($"[{Capitalised("")}]");
                    Console.WriteLine($"[{Capitalised("x")}]");

                    string Capitalised(string word)
                    {
                        if (word.Length == 0)
                        {
                            return word;
                        }
                        return word[..1].ToUpper() + word[1..].ToLower();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Mirror runes",
                Prompt = "Write `string Reversed(string text)`: copy the chars with `ToCharArray()`, turn the array round with `Array.Reverse`, and return `new string(...)` made from it. The program should print `Rune: llafrebmE`, then `True` for `level` and `False` for `ember`.",
                StarterCode = """
                    Console.WriteLine($"Rune: {Reversed("Emberfall")}");
                    Console.WriteLine($"level reads the same both ways: {Reversed("level") == "level"}");
                    Console.WriteLine($"ember reads the same both ways: {Reversed("ember") == "ember"}");

                    // Write Reversed here.
                    """,
                ExpectedOutput = "Rune: llafrebmE\nlevel reads the same both ways: True\nember reads the same both ways: False",
                MustContain = ["ToCharArray()", "Array.Reverse(", "new string("],
                Hint = "A string can't be reversed in place, but an array can. Reverse the array, then build a new string from it.",
                Solution = """
                    Console.WriteLine($"Rune: {Reversed("Emberfall")}");
                    Console.WriteLine($"level reads the same both ways: {Reversed("level") == "level"}");
                    Console.WriteLine($"ember reads the same both ways: {Reversed("ember") == "ember"}");

                    string Reversed(string text)
                    {
                        char[] letters = text.ToCharArray();
                        Array.Reverse(letters);
                        return new string(letters);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Same text, same object?",
                Prompt = "Print three comparisons: `a == b: True`, `a and b are one object: False` and `a and c are one object: True`. Use `==` for the first and `object.ReferenceEquals` for the other two, and let C# work out every answer.",
                StarterCode = """
                    string a = "Wolf";
                    char[] letters = ['W', 'o', 'l', 'f'];
                    string b = new string(letters);
                    string c = a;

                    // Print the three comparisons.
                    """,
                ExpectedOutput = "a == b: True\na and b are one object: False\na and c are one object: True",
                MustContain = ["object.ReferenceEquals(a, b)", "object.ReferenceEquals(a, c)"],
                MustNotContain = ["True", "False"],
                Hint = "Put each comparison inside an interpolated string: $\"a == b: {a == b}\".",
                Solution = """
                    string a = "Wolf";
                    char[] letters = ['W', 'o', 'l', 'f'];
                    string b = new string(letters);
                    string c = a;

                    Console.WriteLine($"a == b: {a == b}");
                    Console.WriteLine($"a and b are one object: {object.ReferenceEquals(a, b)}");
                    Console.WriteLine($"a and c are one object: {object.ReferenceEquals(a, c)}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The name forge",
                Prompt = """
                    Ask for a name, then forge four new strings from it, leaving the name itself untouched:

                    - a **banner**: the whole name in capitals.
                    - a **signature**: the first letter in capitals and the rest in lower case.
                    - a **rune**: the name backwards, made with `ToCharArray()`, `Array.Reverse` and `new string(...)`.
                    - an **initial**: the first letter in capitals, then a full stop.

                    Print all four, then the original. For the input `kaelen`, the program should print:

                    ```
                    Name?
                    Banner: KAELEN
                    Signature: Kaelen
                    Rune: neleak
                    Initial: K.
                    Original: kaelen
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("Name?");
                    string name = Console.ReadLine() ?? "";

                    // Forge the four new strings, then print them and the original.
                    """,
                Input = ["kaelen"],
                ExpectedOutput = "Name?\nBanner: KAELEN\nSignature: Kaelen\nRune: neleak\nInitial: K.\nOriginal: kaelen",
                MustContain = ["ToCharArray()", "Array.Reverse(", "new string("],
                MustNotContain = ["KAELEN", "Kaelen", "neleak"],
                Hint = "name[..1] is the first letter as a string, and name[1..] is the rest. Keep each new string in its own variable; name never changes, so the last line can print it as it is.",
                Solution = """
                    Console.WriteLine("Name?");
                    string name = Console.ReadLine() ?? "";

                    string banner = name.ToUpper();
                    string signature = name[..1].ToUpper() + name[1..].ToLower();

                    char[] letters = name.ToCharArray();
                    Array.Reverse(letters);
                    string rune = new string(letters);

                    string initial = name[..1].ToUpper() + ".";

                    Console.WriteLine($"Banner: {banner}");
                    Console.WriteLine($"Signature: {signature}");
                    Console.WriteLine($"Rune: {rune}");
                    Console.WriteLine($"Initial: {initial}");
                    Console.WriteLine($"Original: {name}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.1.d1",
                Prompt = "The player types `YES`, so the gate should open: the program should print `The gate creaks open.` It prints `The gate stays shut.`",
                BrokenCode = """
                    Console.WriteLine("Open the gate? (yes/no)");
                    string answer = Console.ReadLine() ?? "";
                    answer.ToLower();

                    if (answer == "yes")
                    {
                        Console.WriteLine("The gate creaks open.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
                Input = ["YES"],
                ExpectedOutput = "Open the gate? (yes/no)\nThe gate creaks open.",
                Hint = "Which line was meant to turn YES into yes? Where does its answer go?",
                Solution = """
                    Console.WriteLine("Open the gate? (yes/no)");
                    string answer = Console.ReadLine() ?? "";
                    answer = answer.ToLower();

                    if (answer == "yes")
                    {
                        Console.WriteLine("The gate creaks open.");
                    }
                    else
                    {
                        Console.WriteLine("The gate stays shut.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.1.d2",
                Prompt = "Should print `Morwen`. The compiler says **CS0200**: Property or indexer 'string.this[int]' cannot be assigned to -- it is read only.",
                BrokenCode = """
                    string name = "Lorwen";
                    name[0] = 'M';
                    Console.WriteLine(name);
                    """,
                ExpectedOutput = "Morwen",
                Hint = "A string's chars can't be changed. Build a new string from \"M\" and everything after the first letter, and store that in name.",
                Solution = """
                    string name = "Lorwen";
                    name = "M" + name[1..];
                    Console.WriteLine(name);
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.1.d3",
                Prompt = "Should print `Initial: I`. The compiler says **CS0029**: Cannot implicitly convert type 'char' to 'string'.",
                BrokenCode = """
                    string name = "Isolde";
                    string initial = name[0];
                    Console.WriteLine($"Initial: {initial}");
                    """,
                ExpectedOutput = "Initial: I",
                Hint = "An index gives one char, not a string. A range gives a string, even when it's only one char long.",
                Solution = """
                    string name = "Isolde";
                    string initial = name[..1];
                    Console.WriteLine($"Initial: {initial}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean that strings are immutable?",
                null,
                ["A string's characters can never change after it's made", "A string variable can't be given a different string", "A string can't be longer than its first value", "Strings are always in capitals"],
                0,
                "The variable can be pointed at a new string any time. The string object itself never changes."),
            new QuizQuestion(
                "After `string s = \"hi\"; s.ToUpper();`, what is `s`?",
                null,
                ["hi", "HI", "Hi", "null"],
                0,
                "ToUpper returned a new string, which was thrown away. s still refers to \"hi\"."),
            new QuizQuestion(
                "Why is it safe for two variables to refer to the same string?",
                null,
                ["Nobody can change the string, so neither variable can surprise the other", "Each variable secretly gets its own copy", "Strings are value types", "It isn't safe: change one and the other changes"],
                0,
                "Changing a string variable points it at a new string. The shared one stays exactly as it was."),
            new QuizQuestion(
                "How do you get a string with its third letter changed?",
                null,
                ["Build a new one, for example from ToCharArray(), a change to the array, and new string(...)", "name[2] = 'x';", "name.Length = 2;", "You can't: a string with different text is impossible"],
                0,
                "Strings can't be changed, but you can always build a new string with the text you want."),
            new QuizQuestion(
                "What does `==` compare for two strings?",
                null,
                ["Their text, char by char", "Whether they're the same object", "Only their lengths", "Only their first letters"],
                0,
                "Unlike arrays, strings compare their contents with ==. object.ReferenceEquals checks for the same object."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.1.c1", "Can a string's text change?", "No. Methods like ToUpper return a new string, and the original stays exactly as it was."),
            new RecapCard("1.12.1.c2", "What's wrong with name.ToUpper(); on its own?", "The new string is thrown away, so nothing changes. Write name = name.ToUpper(); or keep it in another variable."),
            new RecapCard("1.12.1.c3", "How do you change one character of a string?", "Build a new string: \"B\" + name[1..], or ToCharArray(), change the array, then new string(letters)."),
            new RecapCard("1.12.1.c4", "Is it safe for two variables to share one string?", "Yes. Neither can change it. += points one variable at a new string and leaves the other alone."),
        ],
    };

    private static LessonContent CommonStringMethods() => new()
    {
        LessonId = "1.12.2",
        Concept = """
            A string comes with a toolkit of methods. Some **answer questions** about the text, and some **make new strings** from it (never changing the original, as lesson 1.12.1 showed). These are the ones you'll use every day.

            Think of a scribe at the guild hall. You can ask her questions about a scroll: does it mention wolves? Does it start with the zone's mark? Or you can ask her for a fresh copy: all in capitals, just the second line, the same with a title added. She never writes on your scroll.

            **Questions that answer true or false:**

            - `text.Contains("wolf")` is true when "wolf" appears anywhere in the text.
            - `id.StartsWith("Z04")` and `file.EndsWith(".save")` check the beginning and the end.
            - Each also takes a single char: `name.StartsWith('A')`.

            They're **case-sensitive**: `"Grey Wolf".Contains("wolf")` is false, because `W` and `w` are different chars. Lesson 1.12.6 shows how to ignore case properly.

            **Case:** `ToUpper()` and `ToLower()` return the text in capitals or small letters.

            **Pieces:**

            - `Substring(start)` returns everything from `start` to the end: `"Fireball".Substring(4)` is `"ball"`.
            - `Substring(start, length)` returns `length` chars starting at `start`: `"Z04-Q012".Substring(1, 2)` is `"04"`.

            Ranges (lesson 1.11.5) do the same job, but notice the difference: Substring's second number is a **length**, while a range's is an **end**. `s.Substring(2, 3)` is the same as `s[2..5]`. Older code uses Substring everywhere; ranges are often clearer.

            **Adding and removing:**

            - `Insert(index, text)` returns a new string with `text` placed at `index`: `"Wren".Insert(0, "Sir ")` is `"Sir Wren"`.
            - `Remove(index)` drops everything from `index` on; `Remove(index, count)` drops just `count` chars.

            **Empty or missing text.** `string.IsNullOrEmpty(s)` is true for `null` and `""`. `string.IsNullOrWhiteSpace(s)` is also true for text that's only spaces, tabs or new lines, which is what a player who just pressed Enter, or tapped the space bar, gives you. They're called on `string` itself, not on a value, so they work even when the value is null.

            **Repeating a char.** `new string('=', 20)` is a line of twenty `=` signs, handy for headings and borders.

            **Chaining.** Each method returns a string, so you can call another method on the answer straight away: `id.Substring(0, 3).ToLower()`. The calls run left to right, each on the previous answer.

            **Common errors:**

            - **ArgumentOutOfRangeException** from Substring when `start` or `start + length` runs past the end, often from passing an end instead of a length.
            - **CS0428**: cannot convert method group 'ToUpper' to non-delegate type 'string', from leaving off the brackets: `name.ToUpper`.
            - **CS1955**: non-invocable member 'string.Length' cannot be used like a method, from `name.Length()`. `Length` is a property, so it has no brackets.
            - A **NullReferenceException** from calling a method on a string that's `null`. Check with `string.IsNullOrEmpty` first.
            """,
        UnderTheHood = """
            **Exact or cultural?** `Contains(string)` compares chars by their codes, an **ordinal** comparison. `StartsWith(string)` and `EndsWith(string)` follow the rules of the current culture instead: the way speakers of a language expect text to compare. For ordinary letters, digits and punctuation the answers are the same, but cultural comparison is slower and can treat some unusual characters specially. The char versions, such as `StartsWith('A')`, are always ordinal. Lesson 1.12.6 shows how to choose with `StringComparison.Ordinal`.

            **ToUpper and ToLower are cultural too.** Capital and small letters differ between languages: Turkish, for example, has a dotted and a dotless i. Lesson 1.12.7 covers `ToUpperInvariant` for text that isn't meant for people, like ids.

            **Substring copies.** `Substring` makes a new string and copies the chars into it, like a range on a string does (a range on a string compiles into a `Substring` call). Cutting many small pieces out of a big text makes many small strings. Spans (unit 13.3) can look at part of a string without copying.

            **Static or not.** Most string methods are called on a value, `name.ToUpper()`, and work on that string. `string.IsNullOrEmpty(name)` is a **static** method (unit 2.5), called on the type, with the string passed in. That's what lets it handle `null`: calling any method *on* a null string throws, but passing null *to* a method is fine.

            **new string(c, n)** makes a string of exactly `n` chars, all `c`. It's one of several ways to build a string with `new`; `new string(letters)` from lesson 1.12.1 is another.
            """,
        Examples =
        [
            new WorkedExample(
                "Questions a string can answer",
                """
                string questId = "Z04-Q012";
                string foe = "Grey Wolf";

                Console.WriteLine($"In zone 4: {questId.StartsWith("Z04")}");
                Console.WriteLine($"A quest: {questId.Contains("-Q")}");
                Console.WriteLine($"A wolf: {foe.EndsWith("Wolf")}");
                Console.WriteLine($"Says wolf in small letters: {foe.Contains("wolf")}");
                Console.WriteLine($"Starts with G: {foe.StartsWith('G')}");
                """,
                """
                Emberfall's ids tell the truth: `Z04-Q012` is zone 4, quest 12. Questions like these let a program read them.

                - `StartsWith("Z04")` and `Contains("-Q")` are both `True`.
                - `EndsWith("Wolf")` is `True`.
                - `Contains("wolf")` is `False`, because the text says `Wolf` with a capital W.
                - `StartsWith('G')` takes a char, in single quotes: `True`.

                Change the foe to `"Grey wolf"` and run it again: now the small-letter check finds it.
                """),
            new WorkedExample(
                "Cutting out pieces",
                """
                string questId = "Z04-Q012";

                string zone = questId.Substring(1, 2);
                string number = questId.Substring(5);
                Console.WriteLine($"Zone {zone}, quest {number}");
                Console.WriteLine($"As numbers: zone {int.Parse(zone)}, quest {int.Parse(number)}");
                Console.WriteLine($"Same with ranges: {questId[1..3]} and {questId[5..]}");
                """,
                """
                The id's chars are at these indexes: `Z` 0, `0` 1, `4` 2, `-` 3, `Q` 4, then `012` at 5 to 7.

                - `Substring(1, 2)` starts at index 1 and takes 2 chars: `"04"`.
                - `Substring(5)` takes everything from index 5: `"012"`.
                - `int.Parse` (lesson 1.5.3) turns them into numbers, dropping the leading zeros: `zone 4, quest 12`.
                - The ranges `[1..3]` and `[5..]` cut out the same pieces. A range ends *before* index 3, where Substring counts 2 chars.

                Try `questId.Substring(5, 8)`: there aren't 8 chars after index 5, so it throws an ArgumentOutOfRangeException.
                """),
            new WorkedExample(
                "Building new strings",
                """
                string name = "Wren";

                string titled = name.Insert(0, "Sir ");
                string full = titled.Insert(titled.Length, " of Ashford");
                string shortName = full.Remove(3);
                string noSir = full.Remove(0, 4);

                Console.WriteLine(titled);
                Console.WriteLine(full);
                Console.WriteLine(shortName);
                Console.WriteLine(noSir);
                Console.WriteLine(new string('=', full.Length));
                """,
                """
                Each line makes a new string from an old one, and every old one stays as it was.

                - `Insert(0, "Sir ")` puts text at the very start: `Sir Wren`.
                - Inserting at `titled.Length`, just past the last char, adds to the end: `Sir Wren of Ashford`.
                - `Remove(3)` keeps only the first 3 chars: `Sir`.
                - `Remove(0, 4)` drops the first 4 chars, `"Sir "`: `Wren of Ashford`.
                - `new string('=', full.Length)` underlines the full name with 19 `=` signs.

                Print `name` at the end: still `Wren`.
                """),
            new WorkedExample(
                "Checking what the player typed",
                """
                string?[] answers = ["Ayla", "", "   ", null];

                foreach (string? answer in answers)
                {
                    if (string.IsNullOrWhiteSpace(answer))
                    {
                        Console.WriteLine("Nameless traveller");
                    }
                    else
                    {
                        Console.WriteLine($"Welcome, {answer}!");
                    }
                }
                """,
                """
                These are the four kinds of answer `Console.ReadLine()` can give you: a real name, nothing (the player just pressed Enter), only spaces, and `null` (the input has run out).

                `string.IsNullOrWhiteSpace` treats the last three the same, so it prints `Welcome, Ayla!` and then `Nameless traveller` three times.

                Swap in `string.IsNullOrEmpty` and run it again. The answer made of spaces now gets through, and the program welcomes a name made of nothing but spaces.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Fireball".Substring(4));
                """,
                "What does this print?",
                ["ball", "Fire", "bal", "eball"],
                0,
                "Substring(4) starts at index 4, the b, and runs to the end."),
            new PredictQuestion(
                """
                Console.WriteLine("Ember".Contains("ember"));
                """,
                "What does this print?",
                ["False", "True", "ember", "Nothing: it's a compiler error"],
                0,
                "Contains is case-sensitive, and E isn't e."),
            new PredictQuestion(
                """
                string foe = "Wolf";
                Console.WriteLine(foe.Insert(0, "Dire ").ToUpper().Length);
                """,
                "What does this print?",
                ["9", "4", "DIRE WOLF", "8"],
                0,
                "Insert makes \"Dire Wolf\", ToUpper makes \"DIRE WOLF\", and its Length is 9, counting the space."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Read the quest id",
                Prompt = "Cut the zone and the quest number out of `id` with `Substring`. Print `Zone: 07` (the two chars after the `Z`) and `Quest: 103` (everything after the `Q`).",
                StarterCode = """
                    string id = "Z07-Q103";

                    Console.WriteLine("Zone: ?");
                    Console.WriteLine("Quest: ?");
                    """,
                ExpectedOutput = "Zone: 07\nQuest: 103",
                MustContain = ["Substring("],
                MustNotContain = ["Zone: 07", "Quest: 103"],
                Hint = "The zone starts at index 1 and is 2 chars long. The quest number starts at index 5 and runs to the end, so it needs only the start.",
                Solution = """
                    string id = "Z07-Q103";

                    Console.WriteLine($"Zone: {id.Substring(1, 2)}");
                    Console.WriteLine($"Quest: {id.Substring(5)}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Find the saves",
                Prompt = "Loop over `files` and print only the names that end with `.save`, using `EndsWith`. It should print `camp.save` and `boss.save`.",
                StarterCode = """
                    string[] files = ["camp.save", "notes.txt", "boss.save", "map.png"];

                    // Print the save files.
                    """,
                ExpectedOutput = "camp.save\nboss.save",
                MustContain = ["EndsWith(\".save\")"],
                Hint = "foreach over the files, and print a file only if file.EndsWith(\".save\") is true.",
                Solution = """
                    string[] files = ["camp.save", "notes.txt", "boss.save", "map.png"];

                    foreach (string file in files)
                    {
                        if (file.EndsWith(".save"))
                        {
                            Console.WriteLine(file);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e3",
                Tier = ExerciseTier.Core,
                Title = "No name is a name too",
                Prompt = "The program welcomes a name made of spaces as if it were real. Change the check to `string.IsNullOrWhiteSpace`, so that both the empty answer and the answer of spaces get `Nameless traveller`.",
                StarterCode = """
                    while (true)
                    {
                        string? answer = Console.ReadLine();
                        if (answer is null)
                        {
                            break;
                        }

                        if (answer == "")
                        {
                            Console.WriteLine("Nameless traveller");
                        }
                        else
                        {
                            Console.WriteLine($"Welcome, {answer}!");
                        }
                    }
                    """,
                Input = ["Ayla", "", "   ", "Bram"],
                ExpectedOutput = "Welcome, Ayla!\nNameless traveller\nNameless traveller\nWelcome, Bram!",
                MustContain = ["string.IsNullOrWhiteSpace(answer)"],
                Hint = "Replace answer == \"\" with string.IsNullOrWhiteSpace(answer). It's called on string itself, with the answer passed in.",
                Solution = """
                    while (true)
                    {
                        string? answer = Console.ReadLine();
                        if (answer is null)
                        {
                            break;
                        }

                        if (string.IsNullOrWhiteSpace(answer))
                        {
                            Console.WriteLine("Nameless traveller");
                        }
                        else
                        {
                            Console.WriteLine($"Welcome, {answer}!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Underline the heading",
                Prompt = "Finish `Heading`: after printing the title, print a line of `=` signs exactly as long as the title, made with `new string('=', ...)`. The program should print `Hollowmere` and `The Ashen Vale`, each underlined.",
                StarterCode = """
                    Heading("Hollowmere");
                    Heading("The Ashen Vale");

                    void Heading(string title)
                    {
                        Console.WriteLine(title);
                    }
                    """,
                ExpectedOutput = "Hollowmere\n==========\nThe Ashen Vale\n==============",
                MustContain = ["new string('='"],
                MustNotContain = ["=="],
                Hint = "title.Length is how many = signs you need.",
                Solution = """
                    Heading("Hollowmere");
                    Heading("The Ashen Vale");

                    void Heading(string title)
                    {
                        Console.WriteLine(title);
                        Console.WriteLine(new string('=', title.Length));
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Names that fit",
                Prompt = "Write `string Shorten(string name, int max)`. A name of `max` chars or fewer comes back as it is. A longer one is cut with `Substring` to `max - 3` chars, with `...` added, so the result is exactly `max` long. The program should print `[Ayla]`, `[Barthol...]` and `[Isolde]`.",
                StarterCode = """
                    Console.WriteLine($"[{Shorten("Ayla", 10)}]");
                    Console.WriteLine($"[{Shorten("Bartholomew the Brave", 10)}]");
                    Console.WriteLine($"[{Shorten("Isolde", 6)}]");

                    // Write Shorten here.
                    """,
                ExpectedOutput = "[Ayla]\n[Barthol...]\n[Isolde]",
                MustContain = ["string Shorten(string name, int max)", "Substring("],
                MustNotContain = ["Barthol..."],
                Hint = "if (name.Length <= max) return name; otherwise return name.Substring(0, max - 3) + \"...\".",
                Solution = """
                    Console.WriteLine($"[{Shorten("Ayla", 10)}]");
                    Console.WriteLine($"[{Shorten("Bartholomew the Brave", 10)}]");
                    Console.WriteLine($"[{Shorten("Isolde", 6)}]");

                    string Shorten(string name, int max)
                    {
                        if (name.Length <= max)
                        {
                            return name;
                        }
                        return name.Substring(0, max - 3) + "...";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "What kind of item?",
                Prompt = """
                    Item codes start with a kind: `W-` for a weapon, `A-` for armour and `P-` for a potion. For each code, work out the kind with `StartsWith`, and print the item's name, which is everything after the first 2 chars (use `Substring`), then its kind. Anything else is `unknown`. The program should print:

                    ```
                    Axe: weapon
                    Healing: potion
                    Helm: armour
                    Mana: potion
                    Junk: unknown
                    ```
                    """,
                StarterCode = """
                    string[] items = ["W-Axe", "P-Healing", "A-Helm", "P-Mana", "X-Junk"];

                    // Print each item's name and kind.
                    """,
                ExpectedOutput = "Axe: weapon\nHealing: potion\nHelm: armour\nMana: potion\nJunk: unknown",
                MustContain = ["StartsWith(", "Substring(2)"],
                MustNotContain = ["Axe:", "Junk:"],
                Hint = "Start with string kind = \"unknown\";, then use if and else if with item.StartsWith(\"W-\") and the others to change it. Print $\"{item.Substring(2)}: {kind}\".",
                Solution = """
                    string[] items = ["W-Axe", "P-Healing", "A-Helm", "P-Mana", "X-Junk"];

                    foreach (string item in items)
                    {
                        string kind = "unknown";
                        if (item.StartsWith("W-"))
                        {
                            kind = "weapon";
                        }
                        else if (item.StartsWith("A-"))
                        {
                            kind = "armour";
                        }
                        else if (item.StartsWith("P-"))
                        {
                            kind = "potion";
                        }

                        Console.WriteLine($"{item.Substring(2)}: {kind}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The quest board",
                Prompt = "The quest board shows each quest as its id in capitals, a colon, and its title with a capital first letter. Build the line from `id` and `title` with `ToUpper` and `Substring`, so the program prints `Z02-Q007: The lost lantern`.",
                StarterCode = """
                    string id = "z02-q007";
                    string title = "the lost lantern";

                    // Build and print the board line.
                    """,
                ExpectedOutput = "Z02-Q007: The lost lantern",
                MustContain = ["ToUpper()", "Substring("],
                MustNotContain = ["Z02", "The lost"],
                Hint = "id.ToUpper() gives the id. For the title, title.Substring(0, 1).ToUpper() is the first letter in capitals, and title.Substring(1) is the rest.",
                Solution = """
                    string id = "z02-q007";
                    string title = "the lost lantern";

                    string line = $"{id.ToUpper()}: {title.Substring(0, 1).ToUpper()}{title.Substring(1)}";
                    Console.WriteLine(line);
                    """,
            },
            new Exercise
            {
                Id = "1.12.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Check the quest ids",
                Prompt = """
                    Write `string Describe(string id)`. A good id is exactly 8 chars, starts with `Z`, has `-` at index 3, and has `Q` (a side quest) or `M` (a main quest) at index 4. For a good id, return something like `zone 4, side quest 12`, with the numbers parsed from the id so their leading zeros go. For anything else, return `not a quest id`, without reading any char that might not be there. The program should print:

                    ```
                    Z04-Q012: zone 4, side quest 12
                    Z01-M003: zone 1, main quest 3
                    Q12-Z004: not a quest id
                    Z10-Q1: not a quest id
                    Z02-M020: zone 2, main quest 20
                    ```
                    """,
                StarterCode = """
                    string[] ids = ["Z04-Q012", "Z01-M003", "Q12-Z004", "Z10-Q1", "Z02-M020"];

                    foreach (string id in ids)
                    {
                        Console.WriteLine($"{id}: {Describe(id)}");
                    }

                    // Write Describe here.
                    """,
                ExpectedOutput = "Z04-Q012: zone 4, side quest 12\nZ01-M003: zone 1, main quest 3\nQ12-Z004: not a quest id\nZ10-Q1: not a quest id\nZ02-M020: zone 2, main quest 20",
                MustContain = ["string Describe(string id)", "StartsWith(", "Substring(", "int.Parse("],
                MustNotContain = ["zone 4", "quest 12"],
                Hint = "Check the length first: thanks to short-circuiting, id[3] and id[4] are only read once you know there are 8 chars. The zone is the 2 chars from index 1 and the number is everything from index 5.",
                Solution = """
                    string[] ids = ["Z04-Q012", "Z01-M003", "Q12-Z004", "Z10-Q1", "Z02-M020"];

                    foreach (string id in ids)
                    {
                        Console.WriteLine($"{id}: {Describe(id)}");
                    }

                    string Describe(string id)
                    {
                        if (id.Length != 8 || !id.StartsWith('Z') || id[3] != '-' || (id[4] != 'Q' && id[4] != 'M'))
                        {
                            return "not a quest id";
                        }

                        int zone = int.Parse(id.Substring(1, 2));
                        int number = int.Parse(id.Substring(5));
                        string kind = id[4] == 'M' ? "main" : "side";
                        return $"zone {zone}, {kind} quest {number}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.2.d1",
                Prompt = "Should print `Quest 012`. It crashes with **ArgumentOutOfRangeException**: Index and length must refer to a location within the string.",
                BrokenCode = """
                    string id = "Z04-Q012";
                    string quest = id.Substring(5, 8);
                    Console.WriteLine($"Quest {quest}");
                    """,
                ExpectedOutput = "Quest 012",
                Hint = "Substring's second number is how many chars to take, not where to stop. How many chars are there from index 5 to the end?",
                Solution = """
                    string id = "Z04-Q012";
                    string quest = id.Substring(5, 3);
                    Console.WriteLine($"Quest {quest}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.2.d2",
                Prompt = "Should print `CHARGE!`. The compiler says **CS0428**: Cannot convert method group 'ToUpper' to non-delegate type 'string'. Did you intend to invoke the method?",
                BrokenCode = """
                    string cry = "charge";
                    string loud = cry.ToUpper;
                    Console.WriteLine($"{loud}!");
                    """,
                ExpectedOutput = "CHARGE!",
                Hint = "A method only runs when you call it, and calling needs brackets, even when there's nothing to put in them.",
                Solution = """
                    string cry = "charge";
                    string loud = cry.ToUpper();
                    Console.WriteLine($"{loud}!");
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.2.d3",
                Prompt = "The log mentions a wolf, so this should print `Beast attack!`. It prints `Something else.`",
                BrokenCode = """
                    string log = "A Grey Wolf lunges at you.";

                    if (log.Contains("wolf"))
                    {
                        Console.WriteLine("Beast attack!");
                    }
                    else
                    {
                        Console.WriteLine("Something else.");
                    }
                    """,
                ExpectedOutput = "Beast attack!",
                Hint = "Contains is case-sensitive. Search a small-letter copy of the log, made with ToLower(). Lesson 1.12.6 shows a better way to ignore case.",
                Solution = """
                    string log = "A Grey Wolf lunges at you.";

                    if (log.ToLower().Contains("wolf"))
                    {
                        Console.WriteLine("Beast attack!");
                    }
                    else
                    {
                        Console.WriteLine("Something else.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `\"Ashford\".StartsWith(\"Ash\")` return?",
                null,
                ["True", "False", "\"Ash\"", "\"ford\""],
                0,
                "StartsWith answers a question, so it returns a bool."),
            new QuizQuestion(
                "What is `\"Moonblade\".Substring(4, 3)`?",
                null,
                ["\"bla\"", "\"blade\"", "\"Moon\"", "\"nbl\""],
                0,
                "Start at index 4, the b, and take 3 chars."),
            new QuizQuestion(
                "How do `s.Substring(2, 3)` and `s[2..3]` differ?",
                null,
                ["Substring's 3 is a length, but the range's 3 is an end, so s[2..3] is just one char", "They're the same", "Substring counts from 1", "The range includes index 3"],
                0,
                "s.Substring(2, 3) is the same as s[2..5]."),
            new QuizQuestion(
                "Why check a typed name with `string.IsNullOrWhiteSpace` rather than `name == \"\"`?",
                null,
                ["It also catches null and text made only of spaces", "It's the only way to compare strings", "== doesn't work on typed input", "They do exactly the same thing"],
                0,
                "A player who taps the space bar gives you \"   \", which isn't \"\" but still isn't a name."),
            new QuizQuestion(
                "What does `new string('*', 3)` make?",
                null,
                ["\"***\"", "\"*3\"", "\"*\"", "Nothing: it's an error"],
                0,
                "It makes a string of 3 chars, every one a *."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.2.c1", "What do Contains, StartsWith and EndsWith return?", "A bool. They're case-sensitive, so \"Wolf\".Contains(\"wolf\") is false."),
            new RecapCard("1.12.2.c2", "How does Substring(start, length) compare with a range?", "Substring takes a length, a range takes an end: s.Substring(2, 3) is s[2..5]."),
            new RecapCard("1.12.2.c3", "IsNullOrEmpty or IsNullOrWhiteSpace?", "Both are true for null and \"\". IsNullOrWhiteSpace is also true for text made only of spaces, tabs or new lines."),
            new RecapCard("1.12.2.c4", "How do you make a line of 20 dashes?", "new string('-', 20)."),
        ],
    };

    private static LessonContent SearchingAndReplacing() => new()
    {
        LessonId = "1.12.3",
        Concept = """
            `Contains` tells you *whether* some text is there. Often you need to know *where* it is, so you can cut the string at that point, or how many times it appears, or you want to swap it for something else. That's searching and replacing.

            Think of a librarian with her finger on the page. Ask her for "wolf" and she points at the spot, or shakes her head. Ask her again, starting from just after her finger, and she finds the next one. A copyist, by contrast, makes you a fresh copy of the book with every "thee" written as "you", and leaves the old book on the shelf.

            **IndexOf finds where.** `text.IndexOf("wolf")` returns the index where the first "wolf" starts, or **-1** if there isn't one, just like `Array.IndexOf` (lesson 1.11.4).

            - Search for a char or a string: `line.IndexOf(':')` or `line.IndexOf("wolf")`.
            - Start further along with a second argument: `text.IndexOf("wolf", 10)` searches from index 10 onwards.
            - `LastIndexOf` searches backwards from the end, so it finds the last match.
            - `IndexOfAny(['.', '!', '?'])` finds the first of several chars.

            Searching is case-sensitive: `IndexOf("Wolf")` won't find `"wolf"`.

            **Always check for -1** before using the answer as a position. A range or Substring with -1 in it throws an ArgumentOutOfRangeException.

            **Cutting at a separator.** Find the separator, then take what's before and after it:

            ```
            int colon = entry.IndexOf(':');
            string name = entry[..colon];
            string role = entry[(colon + 1)..];
            ```

            The `+ 1` skips the colon itself.

            **Finding every match.** Search again from just past the last match, until IndexOf says -1:

            ```
            int at = text.IndexOf(word);
            while (at != -1)
            {
                count++;
                at = text.IndexOf(word, at + word.Length);
            }
            ```

            Forget to move the start along, and the loop finds the same match for ever.

            **Replace swaps every match.** `text.Replace("thy", "your")` returns a new string with every "thy" replaced. `Replace('-', ' ')` swaps chars. Replacing with `""` deletes: `code.Replace("-", "")`. It's case-sensitive, it finds matches inside longer words too ("cursed" contains "curse"), and if nothing matches you get the same text back. Calls chain, and run in order: `text.Replace("a", "b").Replace("b", "c")` turns every a, and every b, into c.

            **Common errors:**

            - Using -1 from a failed search as a position: an ArgumentOutOfRangeException.
            - A find-every-match loop that never moves its start, so it never ends.
            - Calling `Replace` and throwing the answer away (lesson 1.12.1).
            - An **ArgumentException** from `Replace("", ...)`: there's no empty text to look for.
            """,
        UnderTheHood = """
            **Searching for a char is fast.** `IndexOf(':')` compares chars by their codes. Modern processors can compare many chars in one instruction, and .NET uses those instructions, so searching even a long text for one char is very quick.

            **Searching for a string is cultural.** `IndexOf(string)` and `LastIndexOf(string)`, without anything else, follow the rules of the current culture, like `StartsWith` (lesson 1.12.2). For letters, digits and ordinary punctuation, the answer is what you'd expect. With unusual text it can surprise you: some invisible characters are skipped, and a Windows line ending, `\r\n`, counts as a single unit, so searching for `\n` alone can miss it. Lesson 1.12.6 shows how to ask for an exact, **ordinal** search with `StringComparison.Ordinal`, which is also faster.

            **Contains and Replace are ordinal.** `Contains(string)` and `Replace(string, string)` compare char codes exactly, with no cultural rules. That's why `Contains("-Q")` and `IndexOf("-Q") != -1` agree for everyday text, but aren't guaranteed to for everything.

            **How Replace builds its answer.** It finds every match first, works out how long the result will be, makes one new string of that size and copies the pieces in, so even many replacements cost just one new string. When there's no match, it returns the original string itself rather than a copy: safe, because strings never change.

            **Overlapping matches.** Moving the start along by the word's length means matches can't overlap: in `"aaaa"`, searching for `"aa"` finds 2. Moving it along by 1 instead would find 3, counting overlapping ones. Pick the rule the game needs.
            """,
        Examples =
        [
            new WorkedExample(
                "Finding where",
                """
                string log = "The wolf circles. A second wolf howls.";

                Console.WriteLine($"First wolf at {log.IndexOf("wolf")}");
                Console.WriteLine($"Last wolf at {log.LastIndexOf("wolf")}");
                Console.WriteLine($"First full stop at {log.IndexOf('.')}");
                Console.WriteLine($"A bear? {log.IndexOf("bear")}");
                Console.WriteLine($"Wolf with a capital? {log.IndexOf("Wolf")}");
                """,
                """
                Each answer is an index you could use to cut the string.

                - The first "wolf" starts at index 4, after `The `.
                - `LastIndexOf` searches from the end and finds the second one at 27.
                - The first full stop is at 16.
                - There's no bear, so `IndexOf` returns -1.
                - There's no "Wolf" with a capital either: -1 again.

                Try `log.IndexOf("wolf", 5)`: starting just past the first wolf, it finds the second one at 27.
                """),
            new WorkedExample(
                "Counting every match",
                """
                string chant = "Ember, ember, burning bright; ember, ember, through the night.";
                string word = "ember";

                int count = 0;
                int at = chant.IndexOf(word);
                while (at != -1)
                {
                    count++;
                    at = chant.IndexOf(word, at + word.Length);
                }
                Console.WriteLine($"\"{word}\" appears {count} times.");
                """,
                """
                The loop keeps a position, `at`, and searches again from just past each match.

                1. The first search finds "ember" at index 7. The capital "Ember" at the start doesn't count, because searching is case-sensitive.
                2. Each pass adds 1 and searches from `at + word.Length`, the first char after this match.
                3. When `IndexOf` returns -1, there are no more, and the loop ends.

                It prints `"ember" appears 3 times.`. Replace `at + word.Length` with `at` and the search finds the same match over and over: the program never finishes, and you have to stop it.
                """),
            new WorkedExample(
                "Cutting at the separators",
                """
                string entry = "Isolde:Cleric:14";

                int first = entry.IndexOf(':');
                int last = entry.LastIndexOf(':');

                string name = entry[..first];
                string role = entry[(first + 1)..last];
                int level = int.Parse(entry[(last + 1)..]);

                Console.WriteLine($"{name} is a level {level} {role.ToLower()}.");
                """,
                """
                The entry has two colons, at index 6 and index 13.

                - `entry[..first]` is everything before the first colon: `Isolde`.
                - `entry[(first + 1)..last]` is everything between the two: `Cleric`.
                - `entry[(last + 1)..]` is everything after the last colon, `"14"`, which `int.Parse` turns into a number.

                It prints `Isolde is a level 14 cleric.`. With more fields, finding each separator by hand gets tiring, which is what `Split` in the next lesson is for.
                """),
            new WorkedExample(
                "Replacing",
                """
                string message = "Thy sword is dull. Sharpen thy sword before thy journey.";
                Console.WriteLine(message.Replace("thy", "your"));
                Console.WriteLine(message.Replace("Thy", "Your").Replace("thy", "your"));

                string code = "Z04-Q012";
                Console.WriteLine(code.Replace('-', ' '));
                Console.WriteLine(code.Replace("-", ""));
                Console.WriteLine($"Unchanged: {message}");
                """,
                """
                - The first `Replace` changes both small-letter "thy"s, but not the capital "Thy" at the start.
                - Chaining a second `Replace` handles the capital one too: `Your sword is dull. Sharpen your sword before your journey.`
                - `Replace('-', ' ')` swaps a char for a char: `Z04 Q012`.
                - Replacing with an empty string deletes: `Z04Q012`.

                The last line shows `message` is exactly as it started: every `Replace` built a new string.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Hollowmere".LastIndexOf('o'));
                """,
                "What does this print?",
                ["4", "1", "5", "-1"],
                0,
                "The o's are at indexes 1 and 4. LastIndexOf finds the last one, but still counts its index from the start."),
            new PredictQuestion(
                """
                Console.WriteLine("Grey Wolf".IndexOf("wolf"));
                """,
                "What does this print?",
                ["-1", "5", "0", "Nothing: it throws, because wolf isn't there"],
                0,
                "The search is case-sensitive, so wolf isn't found, and IndexOf says so with -1."),
            new PredictQuestion(
                """
                Console.WriteLine("a-b-c".Replace("-", " - "));
                """,
                "What does this print?",
                ["a - b - c", "a - b-c", "a b c", "a--b--c"],
                0,
                "Replace swaps every match, not just the first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Where is the key?",
                Prompt = "Use `IndexOf` to print where `key` starts in the room's description, `Key at index 8`, and where `lamp` starts, `Lamp at index -1`.",
                StarterCode = """
                    string room = "A rusty key lies under the bed.";

                    Console.WriteLine("Key at index ?");
                    Console.WriteLine("Lamp at index ?");
                    """,
                ExpectedOutput = "Key at index 8\nLamp at index -1",
                MustContain = ["IndexOf(\"key\")", "IndexOf(\"lamp\")"],
                MustNotContain = ["index 8", "-1"],
                Hint = "Put room.IndexOf(\"key\") inside an interpolated string. A missing word gives -1 by itself.",
                Solution = """
                    string room = "A rusty key lies under the bed.";

                    Console.WriteLine($"Key at index {room.IndexOf("key")}");
                    Console.WriteLine($"Lamp at index {room.IndexOf("lamp")}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Modern speech",
                Prompt = "Turn the innkeeper's old-fashioned greeting into modern speech with two chained `Replace` calls: `Thou art` becomes `You are`, and `thy` becomes `your`. It should print `Hail, traveller! You are welcome. Rest your feet.`",
                StarterCode = """
                    string greeting = "Hail, traveller! Thou art welcome. Rest thy feet.";

                    Console.WriteLine(greeting);
                    """,
                ExpectedOutput = "Hail, traveller! You are welcome. Rest your feet.",
                MustContain = [".Replace("],
                MustNotContain = ["You are welcome", "your feet"],
                Hint = "greeting.Replace(\"Thou art\", \"You are\") returns a new string, and you can call .Replace(\"thy\", \"your\") on that straight away.",
                Solution = """
                    string greeting = "Hail, traveller! Thou art welcome. Rest thy feet.";

                    Console.WriteLine(greeting.Replace("Thou art", "You are").Replace("thy", "your"));
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Name and role",
                Prompt = "Find the colon in `entry` with `IndexOf(':')`, then use ranges to print what's before it, `Name: Bram`, and what's after it, `Role: Guardian`.",
                StarterCode = """
                    string entry = "Bram:Guardian";

                    // Cut entry at the colon.
                    """,
                ExpectedOutput = "Name: Bram\nRole: Guardian",
                MustContain = ["IndexOf(':')"],
                MustNotContain = ["Split(", "Name: Bram", "Role: Guardian"],
                Hint = "With int colon = entry.IndexOf(':');, the name is entry[..colon] and the role is entry[(colon + 1)..].",
                Solution = """
                    string entry = "Bram:Guardian";

                    int colon = entry.IndexOf(':');
                    Console.WriteLine($"Name: {entry[..colon]}");
                    Console.WriteLine($"Role: {entry[(colon + 1)..]}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Read the rune",
                Prompt = "The rune is written with dashes between its letters. Print it with the dashes deleted, `EMBER`, by replacing `\"-\"` with an empty string. Then print it with each dash swapped for a space, `E M B E R`, by replacing the char `'-'` with `' '`.",
                StarterCode = """
                    string rune = "E-M-B-E-R";

                    Console.WriteLine(rune);
                    """,
                ExpectedOutput = "EMBER\nE M B E R",
                MustContain = ["Replace(\"-\", \"\")", "Replace('-', ' ')"],
                MustNotContain = ["\"EMBER\"", "\"E M B"],
                Hint = "rune.Replace(\"-\", \"\") deletes every dash. rune.Replace('-', ' ') swaps each one for a space.",
                Solution = """
                    string rune = "E-M-B-E-R";

                    Console.WriteLine(rune.Replace("-", ""));
                    Console.WriteLine(rune.Replace('-', ' '));
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Count the blows",
                Prompt = "Write `int Count(string text, string word)`, which counts how many times `word` appears in `text`. Use `IndexOf` in a loop, searching again from just past each match. The program should print `strikes: 3`, `bites: 2` and `misses: 0`.",
                StarterCode = """
                    string log = "Ayla strikes. The wolf bites. Ayla strikes again. Bram strikes. The wolf bites.";

                    Console.WriteLine($"strikes: {Count(log, "strikes")}");
                    Console.WriteLine($"bites: {Count(log, "bites")}");
                    Console.WriteLine($"misses: {Count(log, "misses")}");

                    // Write Count here.
                    """,
                ExpectedOutput = "strikes: 3\nbites: 2\nmisses: 0",
                MustContain = ["int Count(string text, string word)", "IndexOf(word, "],
                MustNotContain = ["Split("],
                Hint = "int at = text.IndexOf(word); then, while at isn't -1, add 1 and search again with text.IndexOf(word, at + word.Length).",
                Solution = """
                    string log = "Ayla strikes. The wolf bites. Ayla strikes again. Bram strikes. The wolf bites.";

                    Console.WriteLine($"strikes: {Count(log, "strikes")}");
                    Console.WriteLine($"bites: {Count(log, "bites")}");
                    Console.WriteLine($"misses: {Count(log, "misses")}");

                    int Count(string text, string word)
                    {
                        int count = 0;
                        int at = text.IndexOf(word);
                        while (at != -1)
                        {
                            count++;
                            at = text.IndexOf(word, at + word.Length);
                        }
                        return count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Between the brackets",
                Prompt = "Combat lines mark the damage type in square brackets. Write `string Tag(string line)`, which finds `[` and `]` with `IndexOf` and returns the text between them, or `none` when the line has no brackets. The program should print `fire`, `frost` and `none`.",
                StarterCode = """
                    Console.WriteLine(Tag("Hit for 34 [fire] damage."));
                    Console.WriteLine(Tag("Hit for 12 [frost] damage."));
                    Console.WriteLine(Tag("Hit for 9 damage."));

                    // Write Tag here.
                    """,
                ExpectedOutput = "fire\nfrost\nnone",
                MustContain = ["string Tag(string line)", "IndexOf('[')", "IndexOf(']')"],
                Hint = "Check that neither index is -1 before cutting. The tag runs from just after the [ up to, but not including, the ]: line[(open + 1)..close].",
                Solution = """
                    Console.WriteLine(Tag("Hit for 34 [fire] damage."));
                    Console.WriteLine(Tag("Hit for 12 [frost] damage."));
                    Console.WriteLine(Tag("Hit for 9 damage."));

                    string Tag(string line)
                    {
                        int open = line.IndexOf('[');
                        int close = line.IndexOf(']');
                        if (open == -1 || close == -1)
                        {
                            return "none";
                        }
                        return line[(open + 1)..close];
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Mind your language",
                Prompt = "Hide every banned word in the line behind stars, one star per letter, by looping over `banned` and replacing each word with `new string('*', word.Length)`. Notice which matches it finds and which it misses. It should print `Curse this door! The ***** on it is *****d. Blast and ***** again.`",
                StarterCode = """
                    string[] banned = ["curse", "blast"];
                    string line = "Curse this door! The curse on it is cursed. Blast and blast again.";

                    // Hide each banned word.

                    Console.WriteLine(line);
                    """,
                ExpectedOutput = "Curse this door! The ***** on it is *****d. Blast and ***** again.",
                MustContain = ["foreach (", ".Replace(", "new string('*'"],
                MustNotContain = ["\"*****\""],
                Hint = "Inside the loop, line = line.Replace(word, new string('*', word.Length));. Replace is case-sensitive, so the capitalised words stay, and it finds curse inside cursed.",
                Solution = """
                    string[] banned = ["curse", "blast"];
                    string line = "Curse this door! The curse on it is cursed. Blast and blast again.";

                    foreach (string word in banned)
                    {
                        line = line.Replace(word, new string('*', word.Length));
                    }

                    Console.WriteLine(line);
                    """,
            },
            new Exercise
            {
                Id = "1.12.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Fill in the quest text",
                Prompt = """
                    Quest text is written as templates with placeholders in braces. Write `string Fill(string template)`, which replaces `{hero}`, `{foe}`, `{giver}` and `{gold}` with the values given. If a `{` is still left afterwards, the template used a placeholder nobody knows: find it with `IndexOf` (the `{` and the `}` after it) and return `Unknown placeholder: ` followed by it, braces included. The program should print:

                    ```
                    Ayla, the Grey Wolf has taken the mill. Drive it out!
                    Bring 5 pelts to Old Maren. Reward: 12 gold.
                    Unknown placeholder: {cost}
                    ```
                    """,
                StarterCode = """
                    string hero = "Ayla";
                    string foe = "Grey Wolf";
                    string giver = "Old Maren";
                    int gold = 12;

                    string[] templates =
                    [
                        "{hero}, the {foe} has taken the mill. Drive it out!",
                        "Bring 5 pelts to {giver}. Reward: {gold} gold.",
                        "{hero} rests at the inn for {cost} gold.",
                    ];

                    foreach (string template in templates)
                    {
                        Console.WriteLine(Fill(template));
                    }

                    // Write Fill here.
                    """,
                ExpectedOutput = "Ayla, the Grey Wolf has taken the mill. Drive it out!\nBring 5 pelts to Old Maren. Reward: 12 gold.\nUnknown placeholder: {cost}",
                MustContain = ["string Fill(string template)", "Replace(\"{hero}\"", "IndexOf('{')"],
                MustNotContain = ["Unknown placeholder: {cost}", "Grey Wolf has"],
                Hint = "Chain four Replace calls; gold needs gold.ToString(). Then int open = text.IndexOf('{');. If it's -1, return the text. Otherwise find the } from there with text.IndexOf('}', open), and cut from open to close, including both braces.",
                Solution = """
                    string hero = "Ayla";
                    string foe = "Grey Wolf";
                    string giver = "Old Maren";
                    int gold = 12;

                    string[] templates =
                    [
                        "{hero}, the {foe} has taken the mill. Drive it out!",
                        "Bring 5 pelts to {giver}. Reward: {gold} gold.",
                        "{hero} rests at the inn for {cost} gold.",
                    ];

                    foreach (string template in templates)
                    {
                        Console.WriteLine(Fill(template));
                    }

                    string Fill(string template)
                    {
                        string text = template
                            .Replace("{hero}", hero)
                            .Replace("{foe}", foe)
                            .Replace("{giver}", giver)
                            .Replace("{gold}", gold.ToString());

                        int open = text.IndexOf('{');
                        if (open == -1)
                        {
                            return text;
                        }

                        int close = text.IndexOf('}', open);
                        return "Unknown placeholder: " + text[open..(close + 1)];
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.3.d1",
                Prompt = "Should print `Ayla (Ranger)` and `Bram (no role)`. It prints the first line, then crashes with an **ArgumentOutOfRangeException** on Bram, whose entry has no colon.",
                BrokenCode = """
                    string[] entries = ["Ayla:Ranger", "Bram"];

                    foreach (string entry in entries)
                    {
                        int colon = entry.IndexOf(':');
                        Console.WriteLine($"{entry[..colon]} ({entry[(colon + 1)..]})");
                    }
                    """,
                ExpectedOutput = "Ayla (Ranger)\nBram (no role)",
                Hint = "For Bram, IndexOf returns -1, and -1 isn't a position you can cut at. Check for it first, print the special line and continue.",
                Solution = """
                    string[] entries = ["Ayla:Ranger", "Bram"];

                    foreach (string entry in entries)
                    {
                        int colon = entry.IndexOf(':');
                        if (colon == -1)
                        {
                            Console.WriteLine($"{entry} (no role)");
                            continue;
                        }
                        Console.WriteLine($"{entry[..colon]} ({entry[(colon + 1)..]})");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.3.d2",
                Prompt = "Should print `The wight lurches forward.` It prints `The ghoul lurches forward.`",
                BrokenCode = """
                    string line = "The ghoul lurches forward.";
                    line.Replace("ghoul", "wight");
                    Console.WriteLine(line);
                    """,
                ExpectedOutput = "The wight lurches forward.",
                Hint = "Replace never changes the string it's called on. Where does its answer go?",
                Solution = """
                    string line = "The ghoul lurches forward.";
                    line = line.Replace("ghoul", "wight");
                    Console.WriteLine(line);
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.3.d3",
                Prompt = "The meeting place must be kept secret, so this should print `Meet me at the [REDACTED].` It prints the note unchanged.",
                BrokenCode = """
                    string note = "Meet me at the Old Mill.";
                    string hidden = note.Replace("old mill", "[REDACTED]");
                    Console.WriteLine(hidden);
                    """,
                ExpectedOutput = "Meet me at the [REDACTED].",
                Hint = "Replace only finds an exact match, capitals included. Compare what it searches for with what the note says.",
                Solution = """
                    string note = "Meet me at the Old Mill.";
                    string hidden = note.Replace("Old Mill", "[REDACTED]");
                    Console.WriteLine(hidden);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `IndexOf` return when the text isn't there?",
                null,
                ["-1", "0", "null", "It throws an exception"],
                0,
                "-1 can never be a real index, so it means \"not found\". Check for it before cutting."),
            new QuizQuestion(
                "What is `\"Z04-Q012\".Replace(\"0\", \"\")`?",
                null,
                ["\"Z4-Q12\"", "\"Z04-Q012\"", "\"Z4-Q012\"", "\"Z-Q\""],
                0,
                "Replace changes every match, and an empty replacement deletes them all."),
            new QuizQuestion(
                "To count every match with IndexOf, what must each new search be given?",
                null,
                ["A start index past the last match", "Nothing: IndexOf remembers where it stopped", "-1", "The length of the whole text"],
                0,
                "Without moving the start along, it finds the same match for ever."),
            new QuizQuestion(
                "What does `text.Replace(\"a\", \"b\");` do to `text`?",
                null,
                ["Nothing: it returns a new string, which this line throws away", "Changes every a in text to b", "Changes only the first a", "Throws if there's no a"],
                0,
                "Strings never change. Keep the answer: text = text.Replace(\"a\", \"b\");"),
            new QuizQuestion(
                "Which finds the last full stop in `text`?",
                null,
                ["text.LastIndexOf('.')", "text.IndexOf('.', -1)", "text.IndexOf('.')", "text[^1]"],
                0,
                "LastIndexOf searches from the end. text[^1] is just the last char, whatever it is."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.3.c1", "What do IndexOf and LastIndexOf return?", "The index of the first (or last) match, or -1 when there isn't one. IndexOf can take a start index as a second argument."),
            new RecapCard("1.12.3.c2", "How do you find every match of a word?", "int at = text.IndexOf(word); then loop while at != -1, searching again with text.IndexOf(word, at + word.Length)."),
            new RecapCard("1.12.3.c3", "What does Replace do?", "Returns a new string with every match replaced. It's case-sensitive, finds matches inside longer words, and leaves the original alone."),
            new RecapCard("1.12.3.c4", "How do you cut \"Name:Role\" at the colon?", "int c = s.IndexOf(':'); then s[..c] and s[(c + 1)..]. Check that c isn't -1 first."),
        ],
    };

    private static LessonContent SplittingAndJoining() => new()
    {
        LessonId = "1.12.4",
        Concept = """
            Games are full of text with several values in one line: a row of a data table, a list of items the player typed, a command with a verb and a noun. **Split** cuts such a string into a `string[]` at each separator. **Join** does the reverse, gluing an array's elements into one string, as you've been doing since lesson 1.11.1.

            Think of a loaf with score marks across the top. Split is the baker's knife: it cuts at every mark and hands you the slices, and the marks themselves are gone. Join lays the slices back in a row with a smear of butter between each pair, but not at the ends.

            **Splitting:**

            ```
            string row = "Grey Wolf,Beast,40,12";
            string[] parts = row.Split(',');
            ```

            `parts` is `["Grey Wolf", "Beast", "40", "12"]`. The separators are dropped. Every part is a string, so numbers need `int.Parse` (lesson 1.5.3): `int hp = int.Parse(parts[2]);`. This is how Emberfall's content tables can live as plain text, one row per foe or item.

            - Split at a char, `Split(',')`, or at a whole string, `Split(", ")`.
            - Split at any of several chars: `Split(',', ';')`.
            - `Split()` with nothing in the brackets splits at whitespace, such as spaces and tabs.

            **Empty pieces.** Two separators in a row, or one at either end, leave an empty string between them: `"a,,b".Split(',')` gives `["a", "", "b"]`. Two options tidy this up:

            - `StringSplitOptions.RemoveEmptyEntries` drops the empty pieces.
            - `StringSplitOptions.TrimEntries` trims spaces from the start and end of each piece.

            Use both by joining them with `|`: `Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)`. That's the bitwise OR of lesson 1.4.8; lesson 1.14.3 explains why it works here.

            **Splitting only so far.** A count limits the number of pieces: `"say Hello there".Split(' ', 2)` gives `["say", "Hello there"]`. The last piece keeps the rest of the text, separators and all, which is just what you want for a command and its words.

            **Joining:**

            - `string.Join(", ", names)` puts `", "` between the elements.
            - The separator can be a char: `string.Join('|', names)`.
            - Arrays of numbers work too: `string.Join(" + ", rolls)`.
            - `string.Concat(names)` glues them with nothing in between.

            Splitting a line and joining the parts with the same separator gives back the line you started with.

            **Common errors:**

            - **CS0029**: cannot implicitly convert type 'string[]' to 'string', from `string name = row.Split(',');`. Split always gives an array, even when there's one piece. Take the piece you want: `row.Split(',')[0]`.
            - An **IndexOutOfRangeException** from reading `parts[3]` when a row has fewer pieces than you expected.
            - A **FormatException** from `int.Parse` on an empty piece, or on a piece that isn't a number.
            - Leftover spaces, as in `" Torch"`, from splitting `"Rope, Torch"` at `','` alone.
            """,
        UnderTheHood = """
            **One pass, then many strings.** `Split` walks the string once, noting where each separator is. Then it makes the array, and one new string for each piece. Splitting a line of four fields makes five new objects: the array and four strings. For lines of game data that's nothing; for millions of lines, spans (unit 13.3) can read the pieces without making strings at all.

            **Exact matching.** Split compares chars by their codes, an ordinal comparison, so it never applies the cultural rules that `IndexOf(string)` does (lesson 1.12.3). A separator is found exactly where it appears, and nowhere else.

            **Where whitespace comes from.** `Split()` and `TrimEntries` both decide what counts as whitespace with `char.IsWhiteSpace` (lesson 1.12.9): spaces, tabs, line breaks and a few rarer Unicode spaces.

            **What the options really are.** `StringSplitOptions` is an **enum** (unit 1.14) whose values are numbers underneath: `None` is 0, `RemoveEmptyEntries` is 1 and `TrimEntries` is 2. `RemoveEmptyEntries | TrimEntries` is 3, which Split reads as "both". With both, each piece is trimmed first, so a piece of nothing but spaces becomes empty and is then removed.

            **How Join builds its answer.** It adds up the lengths of every element and every separator, makes one string of exactly that size, and copies the pieces in, so joining a thousand names makes one new string, not a thousand. Elements that aren't strings, like ints, are turned into text with their `ToString` method first, and a `null` element counts as empty.
            """,
        Examples =
        [
            new WorkedExample(
                "A row of data",
                """
                string row = "Grey Wolf,Beast,40,12";
                string[] parts = row.Split(',');

                string name = parts[0];
                string family = parts[1];
                int hp = int.Parse(parts[2]);
                int hit = int.Parse(parts[3]);

                Console.WriteLine($"{parts.Length} fields");
                Console.WriteLine($"{name} ({family}): {hp} HP, hits for {hit}");
                Console.WriteLine($"Three hits deal {hit * 3}");
                """,
                """
                One line of text holds a whole foe.

                - `Split(',')` cuts it at the three commas, so there are `4 fields`.
                - The name and family are already strings. The numbers are strings too, `"40"` and `"12"`, so `int.Parse` turns them into ints before any maths.
                - It prints `Grey Wolf (Beast): 40 HP, hits for 12` and `Three hits deal 36`.

                Add a fifth field, such as `,Pelt`, to the end of the row: `parts.Length` becomes 5, and everything else still works.
                """),
            new WorkedExample(
                "Joining it back together",
                """
                string[] party = ["Ayla", "Bram", "Cole"];
                Console.WriteLine(string.Join(", ", party));
                Console.WriteLine(string.Join(" -> ", party));
                Console.WriteLine(string.Join('|', party));
                Console.WriteLine(string.Concat(party));

                int[] rolls = [4, 6, 2];
                Console.WriteLine($"{string.Join(" + ", rolls)} = {rolls[0] + rolls[1] + rolls[2]}");
                """,
                """
                The separator goes *between* elements, never before the first or after the last.

                - `", "` gives `Ayla, Bram, Cole`, and `" -> "` gives `Ayla -> Bram -> Cole`.
                - A char separator works the same: `Ayla|Bram|Cole`.
                - `string.Concat` uses no separator at all: `AylaBramCole`.
                - The ints are turned into text for you: `4 + 6 + 2 = 12`.

                Try joining an empty array: `string.Join(", ", new string[0])` is just `""`.
                """),
            new WorkedExample(
                "Tidying messy input",
                """
                string typed = " rope, torch,, bread ,";

                string[] plain = typed.Split(',');
                Console.WriteLine($"Plain: {plain.Length} pieces: [{string.Join("][", plain)}]");

                string[] clean = typed.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                Console.WriteLine($"Clean: {clean.Length} pieces: [{string.Join("][", clean)}]");
                """,
                """
                Joining with `"]["` and wrapping the whole thing in `[` and `]` puts every piece in brackets, so you can see exactly what each one holds.

                - A plain split gives 5 pieces: `[ rope][ torch][][ bread ][]`. There's an empty piece between the two commas in a row, another after the comma at the end, and spaces clinging to the rest.
                - With both options, each piece is trimmed and the empty ones are dropped: `[rope][torch][bread]`.

                Try each option on its own to see which one does which job.
                """),
            new WorkedExample(
                "Splitting only once",
                """
                string command = "say Hello there, friend";

                string[] parts = command.Split(' ', 2);
                Console.WriteLine($"Verb: {parts[0]}");
                Console.WriteLine($"Rest: {parts[1]}");

                string[] words = command.Split(' ');
                Console.WriteLine($"Words: {words.Length}");
                """,
                """
                The 2 is the most pieces Split may make. After the first space, it stops looking, and the second piece keeps everything else, spaces and comma included.

                - `Verb: say`
                - `Rest: Hello there, friend`
                - Without a count, the same command splits into 4 words.

                This is the first step of a text command reader: split off the verb, and keep the rest for the verb to deal with. Unit 5.3 builds a full one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("a,b,,c".Split(',').Length);
                """,
                "What does this print?",
                ["4", "3, because empty pieces are left out", "5", "6"],
                0,
                "The two commas in a row leave an empty piece between them: \"a\", \"b\", \"\" and \"c\"."),
            new PredictQuestion(
                """
                string[] steps = ["North", "East", "East"];
                Console.WriteLine(string.Join(" then ", steps));
                """,
                "What does this print?",
                ["North then East then East", "North then East then East then", " then North then East then East", "NorthEastEast"],
                0,
                "Join puts the separator between elements only."),
            new PredictQuestion(
                """
                string[] parts = "take:rusty key:carefully".Split(':', 2);
                Console.WriteLine(parts[1]);
                """,
                "What does this print?",
                ["rusty key:carefully", "rusty key", "carefully", "take"],
                0,
                "With a count of 2, the second piece keeps the rest of the text, including the second colon."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Read the row",
                Prompt = "Split `row` at its commas. Print `Name: Ironhide Boar`, then the health and hit as numbers made with `int.Parse`: `HP: 65` and `Hit: 9`. Finally print `Double hit: 18`, worked out from the hit.",
                StarterCode = """
                    string row = "Ironhide Boar,Beast,65,9";

                    // Split the row and print the four lines.
                    """,
                ExpectedOutput = "Name: Ironhide Boar\nHP: 65\nHit: 9\nDouble hit: 18",
                MustContain = [".Split(','", "int.Parse("],
                MustNotContain = ["\"Ironhide Boar\"", "18"],
                Hint = "string[] fields = row.Split(','); gives four pieces. fields[3] is \"9\"; parse it to an int before doubling it.",
                Solution = """
                    string row = "Ironhide Boar,Beast,65,9";

                    string[] fields = row.Split(',');
                    int hp = int.Parse(fields[2]);
                    int hit = int.Parse(fields[3]);

                    Console.WriteLine($"Name: {fields[0]}");
                    Console.WriteLine($"HP: {hp}");
                    Console.WriteLine($"Hit: {hit}");
                    Console.WriteLine($"Double hit: {hit * 2}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Marching order",
                Prompt = "Print the party's marching order with `string.Join`, with ` -> ` between the names: `Ayla -> Bram -> Cole -> Dara`.",
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];

                    // Print the marching order.
                    """,
                ExpectedOutput = "Ayla -> Bram -> Cole -> Dara",
                MustContain = ["string.Join("],
                MustNotContain = ["-> Bram"],
                Hint = "The first argument is the separator, \" -> \", and the second is the array.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];

                    Console.WriteLine(string.Join(" -> ", party));
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Count the words",
                Prompt = "Split the line at its spaces and print how many words it has, using the array's `Length`: `7 words`.",
                StarterCode = """
                    string line = "The bells of Hollowmere ring at dusk";

                    // Count the words.
                    """,
                ExpectedOutput = "7 words",
                MustContain = [".Split(' ')", ".Length"],
                MustNotContain = ["7"],
                Hint = "line.Split(' ') gives one element per word. Its Length is the count.",
                Solution = """
                    string line = "The bells of Hollowmere ring at dusk";

                    string[] words = line.Split(' ');
                    Console.WriteLine($"{words.Length} words");
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The shopping list",
                Prompt = "The player typed their shopping list carelessly. Split it at the commas so that empty pieces are dropped **and** each piece is trimmed, then print `3 items: potion|antidote|bandage`, joining the items with `'|'`.",
                StarterCode = """
                    string typed = "potion,  ,antidote , ,bandage";

                    string[] items = typed.Split(',');
                    Console.WriteLine($"{items.Length} items: {string.Join('|', items)}");
                    """,
                ExpectedOutput = "3 items: potion|antidote|bandage",
                MustContain = ["RemoveEmptyEntries", "TrimEntries"],
                Hint = "Pass both options as a second argument to Split, joined with |: StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries.",
                Solution = """
                    string typed = "potion,  ,antidote , ,bandage";

                    string[] items = typed.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    Console.WriteLine($"{items.Length} items: {string.Join('|', items)}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "And the rest",
                Prompt = """
                    Write `string Listed(string[] names)`, which lists names the way people say them: `nobody` for none, the name alone for one, and otherwise every name but the last joined with `, `, then ` and ` and the last name. Use `string.Join` on a range for the first part. The program should print:

                    ```
                    Party: nobody
                    Party: Ayla
                    Party: Ayla and Bram
                    Party: Ayla, Bram, Cole and Dara
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"Party: {Listed([])}");
                    Console.WriteLine($"Party: {Listed(["Ayla"])}");
                    Console.WriteLine($"Party: {Listed(["Ayla", "Bram"])}");
                    Console.WriteLine($"Party: {Listed(["Ayla", "Bram", "Cole", "Dara"])}");

                    // Write Listed here.
                    """,
                ExpectedOutput = "Party: nobody\nParty: Ayla\nParty: Ayla and Bram\nParty: Ayla, Bram, Cole and Dara",
                MustContain = ["string Listed(string[] names)", "string.Join(", "[..^1]"],
                MustNotContain = ["Bram, Cole and"],
                Hint = "names[..^1] is every name except the last, and names[^1] is the last. Handle Length 0 and Length 1 first.",
                Solution = """
                    Console.WriteLine($"Party: {Listed([])}");
                    Console.WriteLine($"Party: {Listed(["Ayla"])}");
                    Console.WriteLine($"Party: {Listed(["Ayla", "Bram"])}");
                    Console.WriteLine($"Party: {Listed(["Ayla", "Bram", "Cole", "Dara"])}");

                    string Listed(string[] names)
                    {
                        if (names.Length == 0)
                        {
                            return "nobody";
                        }
                        if (names.Length == 1)
                        {
                            return names[0];
                        }
                        return $"{string.Join(", ", names[..^1])} and {names[^1]}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Read the foes table",
                Prompt = "Each row is `name,family,hp,hit`. Split every row, add up the health of all the foes, and find the one that hits hardest. Print `Total HP: 143` and `Hardest hitter: Bandit (14)`.",
                StarterCode = """
                    string[] foes =
                    [
                        "Grey Wolf,Beast,40,12",
                        "Ghoul,Undead,55,9",
                        "Bandit,Human,48,14",
                    ];

                    // Read every row.
                    """,
                ExpectedOutput = "Total HP: 143\nHardest hitter: Bandit (14)",
                MustContain = [".Split(','", "int.Parse("],
                MustNotContain = ["143", "\"Bandit\""],
                Hint = "Keep a running total, plus the hardest hit so far and the name that goes with it. For each row, split it, parse fields[2] and fields[3], and update all three.",
                Solution = """
                    string[] foes =
                    [
                        "Grey Wolf,Beast,40,12",
                        "Ghoul,Undead,55,9",
                        "Bandit,Human,48,14",
                    ];

                    int total = 0;
                    string hardest = "";
                    int hardestHit = 0;
                    foreach (string row in foes)
                    {
                        string[] fields = row.Split(',');
                        int hp = int.Parse(fields[2]);
                        int hit = int.Parse(fields[3]);

                        total += hp;
                        if (hit > hardestHit)
                        {
                            hardestHit = hit;
                            hardest = fields[0];
                        }
                    }

                    Console.WriteLine($"Total HP: {total}");
                    Console.WriteLine($"Hardest hitter: {hardest} ({hardestHit})");
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The way home",
                Prompt = "The route is a list of stops separated by `>`. Split it, turn the array round with `Array.Reverse`, and join it again with `'>'` to print the way home: `Way home: Hollowmere>Grey Ford>Mill Road>Ashford`. Then print `4 stops`.",
                StarterCode = """
                    string route = "Ashford>Mill Road>Grey Ford>Hollowmere";

                    // Print the way home, then the number of stops.
                    """,
                ExpectedOutput = "Way home: Hollowmere>Grey Ford>Mill Road>Ashford\n4 stops",
                MustContain = [".Split('>')", "Array.Reverse(", "string.Join("],
                MustNotContain = ["Hollowmere>Grey", "4 stops"],
                Hint = "string[] stops = route.Split('>'); then Array.Reverse(stops); turns it round in place. Join with '>' and print stops.Length.",
                Solution = """
                    string route = "Ashford>Mill Road>Grey Ford>Hollowmere";

                    string[] stops = route.Split('>');
                    Array.Reverse(stops);

                    Console.WriteLine($"Way home: {string.Join('>', stops)}");
                    Console.WriteLine($"{stops.Length} stops");
                    """,
            },
            new Exercise
            {
                Id = "1.12.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A command reader",
                Prompt = """
                    Read commands until the input runs out. A blank line, or one made only of spaces, gets `Say something.` For anything else, split it into at most two pieces at the first space: the verb, which you lower-case, and the rest, which is `""` when there isn't one.

                    - `look` prints `You look around.`
                    - `take` or `drop` with something after it prints `You take the rusty key.` (or `drop`). On its own, it asks `Take what?` (or `Drop what?`).
                    - `say` prints `You say: "Well met, stranger"` with the rest inside double quotes.
                    - Anything else prints `You don't know how to dance.` with the verb.

                    For the input `take rusty key`, `look`, `take`, `say Well met, stranger`, a line of spaces, `Drop torch` and `dance`, the program should print:

                    ```
                    You take the rusty key.
                    You look around.
                    Take what?
                    You say: "Well met, stranger"
                    Say something.
                    You drop the torch.
                    You don't know how to dance.
                    ```
                    """,
                StarterCode = """
                    while (true)
                    {
                        string? input = Console.ReadLine();
                        if (input is null)
                        {
                            break;
                        }

                        // Answer the command.
                    }
                    """,
                Input = ["take rusty key", "look", "take", "say Well met, stranger", "   ", "Drop torch", "dance"],
                ExpectedOutput = "You take the rusty key.\nYou look around.\nTake what?\nYou say: \"Well met, stranger\"\nSay something.\nYou drop the torch.\nYou don't know how to dance.",
                MustContain = [".Split(' ', 2)", "string.IsNullOrWhiteSpace("],
                MustNotContain = ["rusty key", "stranger", "Take what", "Drop what"],
                Hint = "string[] parts = input.Split(' ', 2); then verb = parts[0].ToLower() and rest = parts.Length > 1 ? parts[1] : \"\". A switch on the verb picks the reply. For \"Take what?\", capitalise the verb with verb[..1].ToUpper() + verb[1..].",
                Solution = """
                    while (true)
                    {
                        string? input = Console.ReadLine();
                        if (input is null)
                        {
                            break;
                        }
                        if (string.IsNullOrWhiteSpace(input))
                        {
                            Console.WriteLine("Say something.");
                            continue;
                        }

                        string[] parts = input.Split(' ', 2);
                        string verb = parts[0].ToLower();
                        string rest = parts.Length > 1 ? parts[1] : "";

                        switch (verb)
                        {
                            case "look":
                                Console.WriteLine("You look around.");
                                break;
                            case "take":
                            case "drop":
                                if (rest == "")
                                {
                                    Console.WriteLine($"{verb[..1].ToUpper()}{verb[1..]} what?");
                                }
                                else
                                {
                                    Console.WriteLine($"You {verb} the {rest}.");
                                }
                                break;
                            case "say":
                                Console.WriteLine($"You say: \"{rest}\"");
                                break;
                            default:
                                Console.WriteLine($"You don't know how to {verb}.");
                                break;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.4.d1",
                Prompt = "Should print `Ghoul hits for 9` and `Wisp hits for nothing`, because the wisp's row has no hit field. It prints the first line, then crashes with **IndexOutOfRangeException: Index was outside the bounds of the array.**",
                BrokenCode = """
                    string[] rows = ["Ghoul,Undead,55,9", "Wisp,Spirit,20"];

                    foreach (string row in rows)
                    {
                        string[] fields = row.Split(',');
                        Console.WriteLine($"{fields[0]} hits for {fields[3]}");
                    }
                    """,
                ExpectedOutput = "Ghoul hits for 9\nWisp hits for nothing",
                Hint = "The wisp's row splits into only 3 pieces, so there's no fields[3]. Check fields.Length before reading it.",
                Solution = """
                    string[] rows = ["Ghoul,Undead,55,9", "Wisp,Spirit,20"];

                    foreach (string row in rows)
                    {
                        string[] fields = row.Split(',');
                        string hit = fields.Length > 3 ? fields[3] : "nothing";
                        Console.WriteLine($"{fields[0]} hits for {hit}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.4.d2",
                Prompt = "Should print `Ayla`. The compiler says **CS0029**: Cannot implicitly convert type 'string[]' to 'string'.",
                BrokenCode = """
                    string row = "Ayla,Ranger,12";
                    string name = row.Split(',');
                    Console.WriteLine(name);
                    """,
                ExpectedOutput = "Ayla",
                Hint = "Split always returns an array. Which element of it is the name?",
                Solution = """
                    string row = "Ayla,Ranger,12";
                    string name = row.Split(',')[0];
                    Console.WriteLine(name);
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.4.d3",
                Prompt = "Should print `[Rope]`, `[Torch]` and `[Bread]`. It prints `[Rope]`, `[ Torch]` and `[ Bread]`.",
                BrokenCode = """
                    string list = "Rope, Torch, Bread";
                    string[] items = list.Split(',');

                    foreach (string item in items)
                    {
                        Console.WriteLine($"[{item}]");
                    }
                    """,
                ExpectedOutput = "[Rope]\n[Torch]\n[Bread]",
                Hint = "The commas are followed by spaces, and splitting at ',' alone leaves those spaces on the pieces. Ask Split to trim each piece.",
                Solution = """
                    string list = "Rope, Torch, Bread";
                    string[] items = list.Split(',', StringSplitOptions.TrimEntries);

                    foreach (string item in items)
                    {
                        Console.WriteLine($"[{item}]");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `\"N,E,S\".Split(',')` give you?",
                null,
                ["A string[] holding \"N\", \"E\" and \"S\"", "The single string \"NES\"", "A char[] holding N, E and S", "The number 3"],
                0,
                "Split cuts at every separator and drops the separators."),
            new QuizQuestion(
                "Which option makes Split drop empty pieces?",
                null,
                ["StringSplitOptions.RemoveEmptyEntries", "StringSplitOptions.TrimEntries", "StringSplitOptions.None", "A count of 0"],
                0,
                "TrimEntries trims spaces from each piece. Use both, joined with |, to do both jobs."),
            new QuizQuestion(
                "What is `string.Join(\"+\", parts)` when `parts` holds \"1\", \"2\" and \"3\"?",
                null,
                ["\"1+2+3\"", "\"+1+2+3+\"", "\"6\"", "\"123\""],
                0,
                "The separator goes between elements only, and Join never does any maths."),
            new QuizQuestion(
                "What does `\"a:b:c\".Split(':', 2)` give?",
                null,
                ["\"a\" and \"b:c\"", "\"a\" and \"b\"", "\"a\", \"b\" and \"c\"", "\"a:b\" and \"c\""],
                0,
                "With a count of 2, Split stops after the first separator, and the last piece keeps the rest."),
            new QuizQuestion(
                "Why can reading `fields[3]` crash after a Split?",
                null,
                ["The row might have split into fewer than four pieces", "Split always returns exactly three pieces", "Arrays from Split can't be indexed", "Split's indexes start at 1"],
                0,
                "The number of pieces depends on the text. Check fields.Length when a row might be short."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.4.c1", "What does Split do?", "Cuts a string at each separator into a string[]. The separators are dropped, and every piece is a string."),
            new RecapCard("1.12.4.c2", "What does string.Join do?", "Glues an array's elements into one string, with the separator between each pair and none at the ends."),
            new RecapCard("1.12.4.c3", "How do you split at commas, ignoring empty pieces and stray spaces?", "Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)."),
            new RecapCard("1.12.4.c4", "How do you split only at the first space?", "Pass a count: Split(' ', 2). The second piece keeps the rest of the text."),
        ],
    };

    private static LessonContent TrimmingAndPadding() => new()
    {
        LessonId = "1.12.5",
        Concept = """
            Text arrives untidy and has to leave tidy. A player types `"  Ayla "` with stray spaces, and it no longer equals `"Ayla"`. A shop list has names of every length, and the prices won't line up. **Trimming** removes characters from the ends of a string. **Padding** adds characters until it reaches a width.

            Think of a carpenter. Trimming planes the rough ends off a board. Padding glues on a spacer so every board on the shelf is the same length. Neither touches the middle of the board.

            **Trimming:**

            - `Trim()` removes **whitespace**, such as spaces, tabs and line breaks, from both ends.
            - `TrimStart()` removes it from the start only, and `TrimEnd()` from the end only.
            - Name the chars to remove instead: `Trim('*')`, `TrimEnd('.', '!')`, `TrimStart('0')`. Then only those chars go; spaces stay unless you list `' '` too.

            Trimming never reaches the middle: `"  Grey  Wolf  ".Trim()` is `"Grey  Wolf"`, with both inner spaces still there. To tidy the middle, split and join (lesson 1.12.4), or replace (lesson 1.12.3).

            **Padding:**

            - `PadLeft(8)` adds spaces on the left until the string is 8 chars long, which lines it up on the right. That suits numbers.
            - `PadRight(8)` adds them on the right, lining it up on the left. That suits names.
            - A second argument picks the fill char: `"7".PadLeft(3, '0')` is `"007"`, and `name.PadRight(16, '.')` draws a dotted line after a name.

            The number is the **total width**, not how many chars to add. A string that's already that wide or wider comes back unchanged: padding never cuts. To make a long name fit, cut it yourself (lesson 1.12.2).

            **Padding numbers.** `PadLeft` is a string method, so turn a number into text first: `gold.ToString().PadLeft(5)`.

            **Padding or alignment?** Lesson 1.6.5's `{gold,5}` and `{name,-12}` do the same padding inside an interpolated string. `PadLeft` and `PadRight` work on any string anywhere, can fill with any char, and are easy to use when the width is in a variable.

            **Columns line up** only in a font where every char is the same width, like the one consoles use. Line up names with `PadRight`, numbers with `PadLeft`, and a table reads at a glance.

            **Common errors:**

            - Expecting `Trim` to remove spaces in the middle.
            - Forgetting to keep the answer: `name.Trim();` on its own changes nothing (lesson 1.12.1).
            - **CS1061**: 'int' does not contain a definition for 'PadLeft', from `gold.PadLeft(5)`. Use `gold.ToString().PadLeft(5)`.
            - Passing the number of spaces you want instead of the total width, so `"Ayla".PadRight(2)` changes nothing.
            - An **ArgumentOutOfRangeException** from a negative width, often a sum like `width - name.Length` that went below zero.
            """,
        UnderTheHood = """
            **Trim only looks at the ends.** `Trim()` checks chars from the start, one at a time, stopping at the first that isn't whitespace, then does the same from the end. It never looks at the middle at all, so trimming a long text is quick. When there's nothing to trim, it hands back the original string itself, not a copy (lesson 1.12.1).

            **What counts as whitespace** is decided by `char.IsWhiteSpace` (lesson 1.12.9). That covers the ordinary space, tabs, line breaks and some rarer Unicode spaces, such as the non-breaking space that sometimes sneaks in when text is copied from a web page. That's one more reason to trim what players type.

            **How padding builds its answer.** `PadLeft(width)` checks the length first. If the string is already at least that wide, there's nothing to add, and the text comes back unchanged. Otherwise it makes one new string of exactly `width` chars, fills the start with the padding char and copies the text after it. `PadRight` does the same with the padding at the end.

            **Alignment uses the same idea.** In `$"{gold,5}"`, the value is formatted first and then padded to 5 chars, on the left for a positive width and on the right for a negative one: exactly what `PadLeft(5)` and `PadRight(5)` do.

            **Width counts chars, not what you see.** Padding counts UTF-16 chars (lesson 1.3.7). An emoji is two chars, so a name containing one comes out a column short. For game text made of ordinary letters, digits and punctuation, each char is one column.
            """,
        Examples =
        [
            new WorkedExample(
                "Cleaning what the player typed",
                """
                string typed = "   Ayla  ";

                Console.WriteLine($"[{typed}]");
                Console.WriteLine($"[{typed.Trim()}]");
                Console.WriteLine($"[{typed.TrimStart()}]");
                Console.WriteLine($"[{typed.TrimEnd()}]");
                Console.WriteLine($"Matches Ayla? {typed == "Ayla"}, then {typed.Trim() == "Ayla"}");
                """,
                """
                Square brackets round each version show exactly where the spaces are.

                - `[   Ayla  ]` is the text as typed.
                - `Trim()` gives `[Ayla]`.
                - `TrimStart()` gives `[Ayla  ]`, and `TrimEnd()` gives `[   Ayla]`.
                - The untrimmed text doesn't equal `"Ayla"`, but the trimmed one does: `False, then True`.

                Trim what players type before you compare it with anything. Try typing spaces in the middle, `"   Ay la  "`, and watch Trim leave them alone.
                """),
            new WorkedExample(
                "Trimming chosen characters",
                """
                string shout = "***Victory!!!***";
                Console.WriteLine(shout.Trim('*'));
                Console.WriteLine(shout.Trim('*', '!'));

                string code = "000470";
                Console.WriteLine(code.TrimStart('0'));

                string line = "The road ends here...";
                Console.WriteLine(line.TrimEnd('.'));
                """,
                """
                When you name chars, Trim removes those and nothing else.

                - `Trim('*')` strips the stars from both ends, but stops at the `!`: `Victory!!!`.
                - `Trim('*', '!')` removes either char, as many as there are: `Victory`.
                - `TrimStart('0')` drops the leading zeros, but not the zero at the end: `470`.
                - `TrimEnd('.')` removes all three dots: `The road ends here`.

                Try `"  ***Victory***  ".Trim('*')`. Nothing is trimmed, because the first and last chars are spaces, and you didn't name spaces.
                """),
            new WorkedExample(
                "A shop table",
                """
                string[] items = ["Rope", "Healing Potion", "Iron Helm"];
                int[] prices = [2, 25, 140];

                Console.WriteLine("Item".PadRight(16) + "Gold".PadLeft(5));
                for (int i = 0; i < items.Length; i++)
                {
                    Console.WriteLine(items[i].PadRight(16, '.') + prices[i].ToString().PadLeft(5));
                }
                """,
                """
                Every line is 21 chars wide: 16 for the name and 5 for the price.

                - Names are padded on the right with dots, so the dots lead the eye across to the price.
                - Prices are padded on the left with spaces, so their last digits line up: `    2`, `   25` and `  140`.
                - The heading uses the same widths, so `Gold` sits over the prices.

                ```
                Item             Gold
                Rope............    2
                Healing Potion..   25
                Iron Helm.......  140
                ```

                Add an item with a name longer than 16 chars. Padding never cuts, so that row pushes its price out of line.
                """),
            new WorkedExample(
                "Bars and zeros",
                """
                int hp = 13;
                int maxHp = 20;
                int filled = hp * 10 / maxHp;

                string bar = new string('#', filled).PadRight(10, '-');
                Console.WriteLine($"HP [{bar}] {hp}/{maxHp}");

                int quest = 7;
                Console.WriteLine($"Z02-Q{quest.ToString().PadLeft(3, '0')}");
                """,
                """
                Padding with chars other than spaces draws things.

                - The bar has 10 places. 13 out of 20 is 6 of them (integer division drops the half), so `new string('#', 6)` makes the filled part and `PadRight(10, '-')` fills the rest: `HP [######----] 13/20`.
                - Quest numbers in Emberfall's ids always have 3 digits. `PadLeft(3, '0')` turns `"7"` into `"007"`: `Z02-Q007`.

                Change `hp` to 20 and to 0 and watch the bar fill and empty, always 10 places wide.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine($"[{"  Wolf  ".TrimEnd()}]");
                """,
                "What does this print?",
                ["[  Wolf]", "[Wolf]", "[Wolf  ]", "[  Wolf  ]"],
                0,
                "TrimEnd only removes whitespace from the end, so the two spaces at the start stay."),
            new PredictQuestion(
                """
                Console.WriteLine("Bartholomew".PadRight(5) + "|");
                """,
                "What does this print?",
                ["Bartholomew|", "Barth|", "Bartholomew     |", "Nothing: it throws, because the name is too long"],
                0,
                "The name is already wider than 5, and padding never cuts, so it comes back unchanged."),
            new PredictQuestion(
                """
                Console.WriteLine("42".PadLeft(5, '0'));
                """,
                "What does this print?",
                ["00042", "42000", "0000042", "0042"],
                0,
                "5 is the total width. Three zeros on the left make the 2-char string 5 chars long."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Tidy the name",
                Prompt = "The player typed their name with spaces round it, and the welcome looks wrong. Trim the name, so the program prints `Welcome, Bram!`.",
                StarterCode = """
                    Console.WriteLine("Name?");
                    string name = Console.ReadLine() ?? "";

                    Console.WriteLine($"Welcome, {name}!");
                    """,
                Input = ["   Bram  "],
                ExpectedOutput = "Name?\nWelcome, Bram!",
                MustContain = [".Trim()"],
                MustNotContain = ["Bram"],
                Hint = "name = name.Trim(); keeps the trimmed string. Or trim straight after reading: (Console.ReadLine() ?? \"\").Trim().",
                Solution = """
                    Console.WriteLine("Name?");
                    string name = (Console.ReadLine() ?? "").Trim();

                    Console.WriteLine($"Welcome, {name}!");
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Strip the stars",
                Prompt = "Print the banner without its stars or the spaces next to them, inside square brackets: `[Level Up!]`. Use one `Trim` call that names both chars to remove.",
                StarterCode = """
                    string banner = "*** Level Up! ***";

                    Console.WriteLine($"[{banner}]");
                    """,
                ExpectedOutput = "[Level Up!]",
                MustContain = ["Trim(", "'*'", "' '"],
                MustNotContain = ["[Level Up!]"],
                Hint = "Trim('*') alone stops at the spaces. Name the space as well: Trim('*', ' ').",
                Solution = """
                    string banner = "*** Level Up! ***";

                    Console.WriteLine($"[{banner.Trim('*', ' ')}]");
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The kill board",
                Prompt = """
                    Print the kill board with each name padded on the right to 8 chars with `PadRight(8)`, and each count padded on the left to 4 chars with `PadLeft(4)`, so the counts line up:

                    ```
                    Ayla      12
                    Bram       7
                    Isolde   105
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Isolde"];
                    int[] kills = [12, 7, 105];

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i]} {kills[i]}");
                    }
                    """,
                ExpectedOutput = "Ayla      12\nBram       7\nIsolde   105",
                MustContain = ["PadRight(8)", "PadLeft(4)"],
                Hint = "The count is an int, so turn it into text before padding: kills[i].ToString().PadLeft(4).",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Isolde"];
                    int[] kills = [12, 7, 105];

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine(names[i].PadRight(8) + kills[i].ToString().PadLeft(4));
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Three-digit quest numbers",
                Prompt = "Print a quest id for each number, with the number padded to 3 digits by `PadLeft(3, '0')`: `Z01-Q007`, `Z01-Q012` and `Z01-Q103`.",
                StarterCode = """
                    int[] numbers = [7, 12, 103];

                    foreach (int number in numbers)
                    {
                        Console.WriteLine($"Z01-Q{number}");
                    }
                    """,
                ExpectedOutput = "Z01-Q007\nZ01-Q012\nZ01-Q103",
                MustContain = ["PadLeft(3, '0')"],
                MustNotContain = ["Q007", "Q012"],
                Hint = "number.ToString() is the text to pad. Put the padded text where {number} is now.",
                Solution = """
                    int[] numbers = [7, 12, 103];

                    foreach (int number in numbers)
                    {
                        Console.WriteLine($"Z01-Q{number.ToString().PadLeft(3, '0')}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Health bars",
                Prompt = """
                    Write `string Bar(int hp, int max)`, which returns a 10-place bar: one `#` for each tenth of health the hero has (`hp * 10 / max` of them), with the rest of the 10 places filled with `-` by `PadRight`. The program should print:

                    ```
                    Ayla [##########] 20/20
                    Bram [######----] 13/20
                    Cole [----------] 0/20
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] health = [20, 13, 0];

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i]} [{Bar(health[i], 20)}] {health[i]}/20");
                    }

                    // Write Bar here.
                    """,
                ExpectedOutput = "Ayla [##########] 20/20\nBram [######----] 13/20\nCole [----------] 0/20",
                MustContain = ["string Bar(int hp, int max)", "PadRight(10, '-')"],
                MustNotContain = ["\"##", "\"--"],
                Hint = "new string('#', hp * 10 / max) makes the filled part. PadRight(10, '-') fills it out to 10 places, even when the filled part is empty.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] health = [20, 13, 0];

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i]} [{Bar(health[i], 20)}] {health[i]}/20");
                    }

                    string Bar(int hp, int max) => new string('#', hp * 10 / max).PadRight(10, '-');
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The price list",
                Prompt = """
                    Write `string Line(string label, int gold)`, which returns the label followed by the gold, padded on the left with dots so the whole line is exactly 20 chars. Use `PadLeft` with a width worked out from the label's length. The program should print:

                    ```
                    Rope...............2
                    Lantern...........15
                    Mana Potion......120
                    Total............137
                    ```
                    """,
                StarterCode = """
                    string[] items = ["Rope", "Lantern", "Mana Potion"];
                    int[] prices = [2, 15, 120];

                    int total = 0;
                    for (int i = 0; i < items.Length; i++)
                    {
                        Console.WriteLine(Line(items[i], prices[i]));
                        total += prices[i];
                    }
                    Console.WriteLine(Line("Total", total));

                    // Write Line here.
                    """,
                ExpectedOutput = "Rope...............2\nLantern...........15\nMana Potion......120\nTotal............137",
                MustContain = ["string Line(string label, int gold)", "PadLeft(", "label.Length"],
                MustNotContain = [".."],
                Hint = "The gold has to fill 20 - label.Length chars, so pad its text to that width with '.': gold.ToString().PadLeft(20 - label.Length, '.').",
                Solution = """
                    string[] items = ["Rope", "Lantern", "Mana Potion"];
                    int[] prices = [2, 15, 120];

                    int total = 0;
                    for (int i = 0; i < items.Length; i++)
                    {
                        Console.WriteLine(Line(items[i], prices[i]));
                        total += prices[i];
                    }
                    Console.WriteLine(Line("Total", total));

                    string Line(string label, int gold) => label + gold.ToString().PadLeft(20 - label.Length, '.');
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Tidy the combat log",
                Prompt = """
                    The log's lines have stray whitespace at both ends, and their endings are a mess of dots and exclamation marks. For each line, trim the whitespace, then trim every `.` and `!` from the end, then add a single full stop. The program should print:

                    ```
                    You strike the ghoul.
                    The ghoul staggers.
                    It falls.
                    ```
                    """,
                StarterCode = """
                    string[] log = ["  You strike the ghoul.\n", "\tThe ghoul staggers...  ", "It falls!!!   "];

                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }
                    """,
                ExpectedOutput = "You strike the ghoul.\nThe ghoul staggers.\nIt falls.",
                MustContain = [".Trim()", "TrimEnd('.', '!')"],
                Hint = "Order matters: trim the whitespace first, or the spaces at the end hide the dots from TrimEnd. line.Trim().TrimEnd('.', '!') + \".\" does it all.",
                Solution = """
                    string[] log = ["  You strike the ghoul.\n", "\tThe ghoul staggers...  ", "It falls!!!   "];

                    foreach (string line in log)
                    {
                        Console.WriteLine(line.Trim().TrimEnd('.', '!') + ".");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The character sheet",
                Prompt = """
                    Each line of the hero's record is `key = value`, typed carelessly. Draw it as a boxed character sheet. For each line, split it at `=` with `StringSplitOptions.TrimEntries`, give the key a capital first letter, and print `| `, the key padded to 10, the value padded to 8, then ` |`. The border is `+`, 20 dashes made with `new string`, and `+`. The program should print:

                    ```
                    +--------------------+
                    | Name      Ayla     |
                    | Class     Ranger   |
                    | Level     12       |
                    | Gold      340      |
                    +--------------------+
                    ```
                    """,
                StarterCode = """
                    string[] record = ["  name = Ayla", "class=Ranger  ", " level= 12", "gold =340 "];

                    // Draw the character sheet.
                    """,
                ExpectedOutput = "+--------------------+\n| Name      Ayla     |\n| Class     Ranger   |\n| Level     12       |\n| Gold      340      |\n+--------------------+",
                MustContain = ["TrimEntries", "PadRight(10)", "PadRight(8)", "new string('-', 20)"],
                MustNotContain = ["| Name", "| Class"],
                Hint = "string[] parts = line.Split('=', StringSplitOptions.TrimEntries); gives the key and the value, already trimmed. The key with a capital is parts[0][..1].ToUpper() + parts[0][1..].",
                Solution = """
                    string[] record = ["  name = Ayla", "class=Ranger  ", " level= 12", "gold =340 "];

                    string border = "+" + new string('-', 20) + "+";

                    Console.WriteLine(border);
                    foreach (string line in record)
                    {
                        string[] parts = line.Split('=', StringSplitOptions.TrimEntries);
                        string key = parts[0][..1].ToUpper() + parts[0][1..];
                        Console.WriteLine($"| {key.PadRight(10)}{parts[1].PadRight(8)} |");
                    }
                    Console.WriteLine(border);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.5.d1",
                Prompt = "Should print `Gold:    75`, with the number lined up in 6 places. The compiler says **CS1061**: 'int' does not contain a definition for 'PadLeft'.",
                BrokenCode = """
                    int gold = 75;
                    Console.WriteLine("Gold:" + gold.PadLeft(6));
                    """,
                ExpectedOutput = "Gold:    75",
                Hint = "PadLeft belongs to strings. Turn the number into a string first.",
                Solution = """
                    int gold = 75;
                    Console.WriteLine("Gold:" + gold.ToString().PadLeft(6));
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.5.d2",
                Prompt = "The player typed a foe's name with too many spaces in the middle. It should print `[Grey Wolf]`, with one space, but it prints `[Grey   Wolf]`.",
                BrokenCode = """
                    string typed = "Grey   Wolf";
                    string name = typed.Trim();
                    Console.WriteLine($"[{name}]");
                    """,
                ExpectedOutput = "[Grey Wolf]",
                Hint = "Trim only works on the ends. Split at spaces, dropping the empty pieces, then join the words with a single space.",
                Solution = """
                    string typed = "Grey   Wolf";
                    string name = string.Join(' ', typed.Split(' ', StringSplitOptions.RemoveEmptyEntries));
                    Console.WriteLine($"[{name}]");
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.5.d3",
                Prompt = "The names should sit in a column 8 chars wide, so this should print `Ayla    | ready` and `Isolde  | ready`. It prints `Ayla| ready` and `Isolde| ready`.",
                BrokenCode = """
                    string[] names = ["Ayla", "Isolde"];

                    foreach (string name in names)
                    {
                        Console.WriteLine(name.PadRight(2) + "| ready");
                    }
                    """,
                ExpectedOutput = "Ayla    | ready\nIsolde  | ready",
                Hint = "The number you pass is the total width of the result, not the number of spaces to add.",
                Solution = """
                    string[] names = ["Ayla", "Isolde"];

                    foreach (string name in names)
                    {
                        Console.WriteLine(name.PadRight(8) + "| ready");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is `\"  Ash  \".Trim()`?",
                null,
                ["\"Ash\"", "\"Ash  \"", "\"  Ash\"", "\"  Ash  \""],
                0,
                "Trim removes whitespace from both ends."),
            new QuizQuestion(
                "Does `Trim()` remove spaces from the middle of a string?",
                null,
                ["No, only from the start and the end", "Yes, every space", "Only double spaces", "Only if you pass ' '"],
                0,
                "Trimming never looks past the first char that isn't whitespace at each end."),
            new QuizQuestion(
                "What is `\"Ayla\".PadLeft(6)`?",
                null,
                ["\"  Ayla\"", "\"Ayla  \"", "\"      Ayla\"", "\"Ayla\""],
                0,
                "6 is the total width, so two spaces go on the left."),
            new QuizQuestion(
                "Why does `gold.PadLeft(5)` fail to compile when `gold` is an int?",
                null,
                ["PadLeft is a string method, so the number needs ToString() first", "PadLeft needs a char as well", "Widths must be even", "ints are immutable"],
                0,
                "The compiler reports CS1061: int has no PadLeft. gold.ToString().PadLeft(5) works."),
            new QuizQuestion(
                "What is `\"Ember\".PadRight(3)`?",
                null,
                ["\"Ember\"", "\"Emb\"", "\"Ember   \"", "It throws an exception"],
                0,
                "The string is already wider than 3, and padding never cuts."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.5.c1", "What do Trim, TrimStart and TrimEnd do?", "Remove whitespace, or the chars you name, from both ends, the start or the end. Never from the middle."),
            new RecapCard("1.12.5.c2", "PadLeft or PadRight?", "PadLeft adds on the left, lining text up on the right, which suits numbers. PadRight adds on the right, which suits names."),
            new RecapCard("1.12.5.c3", "What happens when you pad a string that's already wider than the width?", "Nothing: it comes back unchanged. Padding never cuts, so shorten long text yourself."),
            new RecapCard("1.12.5.c4", "How do you show 7 as 007?", "7.ToString().PadLeft(3, '0'). The number is the total width, and the char is what fills it."),
        ],
    };

    private static LessonContent ComparingStrings() => new()
    {
        LessonId = "1.12.6",
        Concept = """
            Games compare text all the time. Did the player type `north`? Is this the item they asked for? Which name comes first in the bestiary? There are two different questions here, **are these the same?** and **which comes first?**, and two different ways to answer each.

            Picture two clerks at the guild archive. The first, the **ordinal** clerk, compares two labels by the code of each char (lesson 1.3.7), one at a time: exact, quick and strict. To him, `W` and `w` are as different as `W` and `x`. The second, the **cultural** clerk, files labels the way readers of a language expect, so `apple` goes before `Zebra` whatever the capitals. Both are right; they answer different questions.

            **Are these the same?** `==` and `a.Equals(b)` are ordinal and case-sensitive: `"Ember" == "ember"` is false. To ignore case, say so with a **StringComparison**:

            ```
            string.Equals(typed, "north", StringComparison.OrdinalIgnoreCase)
            ```

            `StringComparison` is a set of named options, like `StringSplitOptions` in lesson 1.12.4 (unit 1.14 calls these **enums**). There are six: `Ordinal`, `OrdinalIgnoreCase`, `CurrentCulture`, `CurrentCultureIgnoreCase`, `InvariantCulture` and `InvariantCultureIgnoreCase`.

            Prefer `string.Equals(a, b, ...)`, called on `string` itself like `string.IsNullOrEmpty`, to `a.Equals(b, ...)`. The first is happy when either string is null; the second throws if `a` is.

            **Searching.** `Contains`, `StartsWith`, `EndsWith`, `IndexOf`, `LastIndexOf` and `Replace` all take a `StringComparison` as their last argument: `log.Contains("wolf", StringComparison.OrdinalIgnoreCase)` finds `Wolf`, `WOLF` and `wolf`.

            **Which comes first?** `<` and `>` don't work on strings. Instead, `string.Compare(a, b, StringComparison.Ordinal)` returns a number:

            - **negative** when `a` comes first,
            - **zero** when they're equal,
            - **positive** when `a` comes after `b`.

            Only the sign is promised. The number can be any negative or positive value, so test `< 0`, `== 0` or `> 0`, never `== -1`. `a.CompareTo(b)` answers the same question using the current culture.

            **Ordinal order is code order.** The capitals A to Z are codes 65 to 90 and the small letters are 97 to 122, so in ordinal order every capital comes before every small letter: `Zebra` before `apple`. Digits are compared one char at a time, so `Item10` comes before `Item9`, because `1` is less than `9`.

            **Sorting.** `Array.Sort(names)` uses the current culture. To choose, pass a **StringComparer**: `Array.Sort(names, StringComparer.Ordinal)` or `Array.Sort(names, StringComparer.OrdinalIgnoreCase)`.

            **Which one?** Text the program uses to decide things, such as commands, ids, file names and keys, compares **ordinal**, with `IgnoreCase` when the player might type capitals. Text you put in order for people to read, such as a list of names, sorts with the **current culture**. Lesson 1.12.7 explains cultures.

            **Common errors:**

            - **CS0019**: Operator '<' cannot be applied to operands of type 'string' and 'string'. Use `string.Compare`.
            - `a.ToLower() == b.ToLower()`. It works, but it makes two new strings every time, and lower case depends on the culture (lesson 1.12.7). Use `OrdinalIgnoreCase`.
            - A **NullReferenceException** from `answer.Equals(...)` when `answer` is null. `string.Equals(answer, ...)` handles null.
            - Testing a `Compare` result with `== -1` or `== 1`.
            """,
        UnderTheHood = """
            **How == works.** `==` on two strings calls `string.Equals`. It first checks whether both are the very same object, which makes them equal straight away. Then it checks the lengths: strings of different lengths can't be equal, so they're rejected without reading a single char. Only then does it compare the chars.

            **Ordinal is plain number comparison.** Ordinal compares the chars' codes from the left, and the first difference decides. If one string runs out first, the shorter one comes first, so `Ash` comes before `Ashen`. .NET compares several chars at once with the processor's wide instructions, so it's very fast.

            **OrdinalIgnoreCase** behaves as if both strings were turned into capitals and then compared ordinally, using one fixed set of rules that's the same in every culture. For plain English letters, that's a quick bit of arithmetic.

            **Cultural comparison** is handed to **ICU**, the International Components for Unicode library that .NET uses on Android, Linux and current versions of Windows. It compares in layers: first the base letters, then accents, then case. That's why `apple` comes before `Zebra`: at the first layer, a beats z, and case only counts when everything else is equal. All those rules make it much slower than ordinal.

            **Why only the sign?** `Compare` is free to return any negative or positive number. An ordinal comparison may simply subtract one char's code from the other's, so `-2` or `-30` is a perfectly good answer. Code that tests `== -1` works for some strings and fails for others, which is the worst kind of bug.

            **StringComparer** is an object that knows one way of comparing. `Array.Sort` asks it about pairs of names, over and over, until the array is in order. Dictionaries (unit 3.2) take one too, so their keys can ignore case.

            **Null.** `string.Compare` treats null as coming before every string, and `string.Equals(null, null, ...)` is true. Calling a method *on* null always throws, which is why the static versions are safer for text that might be missing, such as the answer from `Console.ReadLine()`.
            """,
        Examples =
        [
            new WorkedExample(
                "Same text, ignoring case",
                """
                string typed = "NORTH";

                Console.WriteLine(typed == "north");
                Console.WriteLine(typed.ToLower() == "north");
                Console.WriteLine(string.Equals(typed, "north", StringComparison.OrdinalIgnoreCase));
                Console.WriteLine(typed.Equals("North", StringComparison.OrdinalIgnoreCase));
                """,
                """
                Four ways to ask "did the player type north?".

                1. `==` is case-sensitive: `False`.
                2. Lower-casing a copy works, `True`, but it makes a new string just to compare it.
                3. `string.Equals` with `OrdinalIgnoreCase` says exactly what you mean and makes nothing new: `True`.
                4. The instance version does the same: `True`. It would throw if `typed` were null.

                Set `typed` to `"nOrTh"` and run it again: only the first line changes its mind.
                """),
            new WorkedExample(
                "Which comes first?",
                """
                string first = "ghoul";
                string second = "Wraith";

                int ordinal = string.Compare(first, second, StringComparison.Ordinal);
                int cultural = string.Compare(first, second, StringComparison.CurrentCulture);

                Console.WriteLine($"Ordinal: {first} comes {(ordinal < 0 ? "before" : "after")} {second}");
                Console.WriteLine($"Culture: {first} comes {(cultural < 0 ? "before" : "after")} {second}");
                """,
                """
                The two clerks disagree.

                - **Ordinal** compares `g` (code 103) with `W` (code 87). 103 is bigger, so the answer is positive: `ghoul comes after Wraith`.
                - **Culture** compares the base letters first, g and w, and g comes first in the alphabet: `ghoul comes before Wraith`.

                Each `?:` (lesson 1.7.4) sits in brackets inside the hole, so its `:` isn't read as the start of a format. Change `Wraith` to `wraith` and the two clerks agree.
                """),
            new WorkedExample(
                "Sorting a bestiary",
                """
                string[] foes = ["wolf", "Wraith", "ghoul", "Bandit", "adder"];

                string[] byCulture = [.. foes];
                Array.Sort(byCulture);

                string[] byCode = [.. foes];
                Array.Sort(byCode, StringComparer.Ordinal);

                string[] ignoringCase = [.. foes];
                Array.Sort(ignoringCase, StringComparer.OrdinalIgnoreCase);

                Console.WriteLine($"Culture:     {string.Join(", ", byCulture)}");
                Console.WriteLine($"Ordinal:     {string.Join(", ", byCode)}");
                Console.WriteLine($"Ignore case: {string.Join(", ", ignoringCase)}");
                """,
                """
                Each sort works on its own copy, made with a spread (lesson 1.11.8), so the original order is kept.

                - **Culture**: `adder, Bandit, ghoul, wolf, Wraith`, the order a reader expects.
                - **Ordinal**: `Bandit, Wraith, adder, ghoul, wolf`. Both capitals come first, because their codes are smaller.
                - **Ignore case**: `adder, Bandit, ghoul, wolf, Wraith`. For plain English names it matches the culture's order, and it's faster.

                Add `"Ébène"` to the array. The culture puts it among the e's; ordinal puts it after every plain letter, because É has a much bigger code.
                """),
            new WorkedExample(
                "Searching without caring about case",
                """
                string log = "A Grey Wolf howls. The wolf pack answers.";

                Console.WriteLine(log.Contains("WOLF"));
                Console.WriteLine(log.Contains("WOLF", StringComparison.OrdinalIgnoreCase));
                Console.WriteLine(log.IndexOf("wolf", StringComparison.OrdinalIgnoreCase));
                Console.WriteLine(log.Replace("wolf", "warg", StringComparison.OrdinalIgnoreCase));
                """,
                """
                The searching methods from lessons 1.12.2 and 1.12.3 all take a `StringComparison` at the end.

                - `Contains("WOLF")` is case-sensitive: `False`.
                - With `OrdinalIgnoreCase` it finds `Wolf`: `True`.
                - `IndexOf` finds the first match, `Wolf`, at index 7.
                - `Replace` swaps both matches, but notice the result: `A Grey warg howls. The warg pack answers.` The new text is put in exactly as you wrote it, so the capital W is gone.

                Try `log.IndexOf("WOLF", 8, StringComparison.OrdinalIgnoreCase)` to find the second wolf.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Ember" == "ember");
                """,
                "What does this print?",
                ["False", "True", "Ember", "Nothing: == can't compare strings"],
                0,
                "== compares ordinally, char by char, and E and e have different codes."),
            new PredictQuestion(
                """
                int result = string.Compare("Item10", "Item9", StringComparison.Ordinal);
                Console.WriteLine(result < 0);
                """,
                "What does this print?",
                ["True", "False", "-1", "Nothing: Compare only works on letters"],
                0,
                "Ordinal compares one char at a time. The first difference is 1 against 9, and 1 has the smaller code, so Item10 comes first."),
            new PredictQuestion(
                """
                string[] gear = ["bow", "Axe", "arrow"];
                Array.Sort(gear, StringComparer.Ordinal);
                Console.WriteLine(string.Join(" ", gear));
                """,
                "What does this print?",
                ["Axe arrow bow", "arrow Axe bow", "arrow bow Axe", "bow Axe arrow"],
                0,
                "In ordinal order every capital comes before every small letter, so Axe is first. Then arrow beats bow, because a comes before b."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Any case will do",
                Prompt = "The player typed `YES`, but the chest stays shut, because `==` is case-sensitive. Compare with `string.Equals` and `StringComparison.OrdinalIgnoreCase`, so the program prints `The lid creaks open.` without changing the player's answer.",
                StarterCode = """
                    Console.WriteLine("Open the chest? (yes/no)");
                    string answer = Console.ReadLine() ?? "";

                    if (answer == "yes")
                    {
                        Console.WriteLine("The lid creaks open.");
                    }
                    else
                    {
                        Console.WriteLine("The chest stays shut.");
                    }
                    """,
                Input = ["YES"],
                ExpectedOutput = "Open the chest? (yes/no)\nThe lid creaks open.",
                MustContain = ["string.Equals(", "StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["ToLower", "ToUpper"],
                Hint = "string.Equals(answer, \"yes\", StringComparison.OrdinalIgnoreCase) is true for yes, Yes and YES.",
                Solution = """
                    Console.WriteLine("Open the chest? (yes/no)");
                    string answer = Console.ReadLine() ?? "";

                    if (string.Equals(answer, "yes", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("The lid creaks open.");
                    }
                    else
                    {
                        Console.WriteLine("The chest stays shut.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Here be dragons",
                Prompt = "The scouts' reports mention dragons in any case, but `Contains(\"dragon\")` only finds small letters. Make the search ignore case, so the program prints `Warn the town: True`, `Warn the town: True` and `Warn the town: False`.",
                StarterCode = """
                    string[] reports = ["Dragon sighted near the pass.", "A DRAGON! Run!", "Only wolves today."];

                    foreach (string report in reports)
                    {
                        Console.WriteLine($"Warn the town: {report.Contains("dragon")}");
                    }
                    """,
                ExpectedOutput = "Warn the town: True\nWarn the town: True\nWarn the town: False",
                MustContain = ["StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["ToLower", "ToUpper"],
                Hint = "Contains takes a StringComparison as its second argument.",
                Solution = """
                    string[] reports = ["Dragon sighted near the pass.", "A DRAGON! Run!", "Only wolves today."];

                    foreach (string report in reports)
                    {
                        Console.WriteLine($"Warn the town: {report.Contains("dragon", StringComparison.OrdinalIgnoreCase)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e3",
                Tier = ExerciseTier.Core,
                Title = "First in line",
                Prompt = "Write the body of `First`, so it returns whichever string comes first in **ordinal** order, using `string.Compare` with `StringComparison.Ordinal`. When they're equal, return `a`. The program should print `Ayla`, then `Ember` (capitals have smaller codes than small letters), then `Item10` (the first difference is `1` against `9`).",
                StarterCode = """
                    Console.WriteLine(First("Wren", "Ayla"));
                    Console.WriteLine(First("ember", "Ember"));
                    Console.WriteLine(First("Item10", "Item9"));

                    string First(string a, string b) => a;
                    """,
                ExpectedOutput = "Ayla\nEmber\nItem10",
                MustContain = ["string.Compare(", "StringComparison.Ordinal"],
                Hint = "string.Compare(a, b, StringComparison.Ordinal) is negative or zero when a comes first or they're equal. Use ?: to pick a or b.",
                Solution = """
                    Console.WriteLine(First("Wren", "Ayla"));
                    Console.WriteLine(First("ember", "Ember"));
                    Console.WriteLine(First("Item10", "Item9"));

                    string First(string a, string b) => string.Compare(a, b, StringComparison.Ordinal) <= 0 ? a : b;
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Sort the roster",
                Prompt = "The roster is sorted ordinally, so every capitalised name jumps to the front. Sort it with `StringComparer.OrdinalIgnoreCase` instead, so it prints `ayla, Bram, cole, Isolde, wren`.",
                StarterCode = """
                    string[] names = ["wren", "Bram", "ayla", "Isolde", "cole"];

                    Array.Sort(names, StringComparer.Ordinal);
                    Console.WriteLine(string.Join(", ", names));
                    """,
                ExpectedOutput = "ayla, Bram, cole, Isolde, wren",
                MustContain = ["StringComparer.OrdinalIgnoreCase"],
                Hint = "Swap the comparer you pass to Array.Sort.",
                Solution = """
                    string[] names = ["wren", "Bram", "ayla", "Isolde", "cole"];

                    Array.Sort(names, StringComparer.OrdinalIgnoreCase);
                    Console.WriteLine(string.Join(", ", names));
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Titles in any case",
                Prompt = "Some names start with the title `sir `, typed in any case. For each name that does, print it without the first 4 chars; print the others as they are. Check with `StartsWith` and `StringComparison.OrdinalIgnoreCase`. The program should print `Corin`, `WREN`, `Lady Ayla` and `bram`.",
                StarterCode = """
                    string[] names = ["Sir Corin", "SIR WREN", "Lady Ayla", "sir bram"];

                    foreach (string name in names)
                    {
                        Console.WriteLine(name);
                    }
                    """,
                ExpectedOutput = "Corin\nWREN\nLady Ayla\nbram",
                MustContain = ["StartsWith(", "StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["ToLower", "ToUpper"],
                Hint = "If name.StartsWith(\"sir \", StringComparison.OrdinalIgnoreCase), print name[4..]. Otherwise print name.",
                Solution = """
                    string[] names = ["Sir Corin", "SIR WREN", "Lady Ayla", "sir bram"];

                    foreach (string name in names)
                    {
                        if (name.StartsWith("sir ", StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine(name[4..]);
                        }
                        else
                        {
                            Console.WriteLine(name);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Before, after or a match",
                Prompt = "Write `string Order(string a, string b)`, which compares with `string.Compare` and `StringComparison.OrdinalIgnoreCase` and returns `comes before`, `matches` or `comes after`. Test the sign of the result, not exact numbers. The program should print `adder comes before Bandit`, `WOLF matches wolf` and `wraith comes after Wolf`.",
                StarterCode = """
                    Console.WriteLine($"adder {Order("adder", "Bandit")} Bandit");
                    Console.WriteLine($"WOLF {Order("WOLF", "wolf")} wolf");
                    Console.WriteLine($"wraith {Order("wraith", "Wolf")} Wolf");

                    // Write Order here.
                    """,
                ExpectedOutput = "adder comes before Bandit\nWOLF matches wolf\nwraith comes after Wolf",
                MustContain = ["string Order(string a, string b)", "string.Compare(", "StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["== -1", "== 1"],
                Hint = "Keep the result in an int. If it's < 0, return \"comes before\"; if it's > 0, \"comes after\"; otherwise \"matches\".",
                Solution = """
                    Console.WriteLine($"adder {Order("adder", "Bandit")} Bandit");
                    Console.WriteLine($"WOLF {Order("WOLF", "wolf")} wolf");
                    Console.WriteLine($"wraith {Order("wraith", "Wolf")} Wolf");

                    string Order(string a, string b)
                    {
                        int result = string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
                        if (result < 0)
                        {
                            return "comes before";
                        }
                        if (result > 0)
                        {
                            return "comes after";
                        }
                        return "matches";
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count every herb",
                Prompt = "The herbalist's notes mention moonleaf three times, in three different cases, but the loop only counts one. Make **both** searches ignore case, so the program prints `Moonleaf found 3 times.`",
                StarterCode = """
                    string notes = "Moonleaf by the river. MOONLEAF on the hill. A moonleaf seed in my boot.";
                    string herb = "moonleaf";

                    int count = 0;
                    int at = notes.IndexOf(herb);
                    while (at != -1)
                    {
                        count++;
                        at = notes.IndexOf(herb, at + herb.Length);
                    }
                    Console.WriteLine($"Moonleaf found {count} times.");
                    """,
                ExpectedOutput = "Moonleaf found 3 times.",
                MustContain = ["StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["ToLower", "ToUpper"],
                Hint = "IndexOf(herb, StringComparison.OrdinalIgnoreCase) starts the search, and IndexOf(herb, start, StringComparison.OrdinalIgnoreCase) carries it on. Change only the first, and you'll count 2.",
                Solution = """
                    string notes = "Moonleaf by the river. MOONLEAF on the hill. A moonleaf seed in my boot.";
                    string herb = "moonleaf";

                    int count = 0;
                    int at = notes.IndexOf(herb, StringComparison.OrdinalIgnoreCase);
                    while (at != -1)
                    {
                        count++;
                        at = notes.IndexOf(herb, at + herb.Length, StringComparison.OrdinalIgnoreCase);
                    }
                    Console.WriteLine($"Moonleaf found {count} times.");
                    """,
            },
            new Exercise
            {
                Id = "1.12.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The command reader",
                Prompt = """
                    Players type commands carelessly: capitals, small letters, stray spaces. Make the reader forgiving. Trim each command, and compare it with every word using `StringComparison.OrdinalIgnoreCase`. A small helper, `bool Is(string typed, string word)`, keeps the `if`s short. Keep `quit` stopping the loop.

                    The player types `  NORTH`, `Look`, `dance`, `south `, `QUIT` and then `north`, which never gets read. The program should print:

                    ```
                    You walk north.
                    You see a mossy crossroads.
                    I don't understand 'dance'.
                    You walk south.
                    Farewell.
                    ```
                    """,
                StarterCode = """
                    while (true)
                    {
                        string command = Console.ReadLine() ?? "quit";

                        if (command == "quit")
                        {
                            Console.WriteLine("Farewell.");
                            break;
                        }
                        else if (command == "north")
                        {
                            Console.WriteLine("You walk north.");
                        }
                        else if (command == "south")
                        {
                            Console.WriteLine("You walk south.");
                        }
                        else if (command == "look")
                        {
                            Console.WriteLine("You see a mossy crossroads.");
                        }
                        else
                        {
                            Console.WriteLine($"I don't understand '{command}'.");
                        }
                    }
                    """,
                Input = ["  NORTH", "Look", "dance", "south ", "QUIT", "north"],
                ExpectedOutput = "You walk north.\nYou see a mossy crossroads.\nI don't understand 'dance'.\nYou walk south.\nFarewell.",
                MustContain = ["StringComparison.OrdinalIgnoreCase", ".Trim()"],
                MustNotContain = ["ToLower", "ToUpper"],
                Hint = "Trim straight after reading: (Console.ReadLine() ?? \"quit\").Trim(). Then write bool Is(string typed, string word) => string.Equals(typed, word, StringComparison.OrdinalIgnoreCase); and use Is(command, \"north\") in each if.",
                Solution = """
                    while (true)
                    {
                        string command = (Console.ReadLine() ?? "quit").Trim();

                        if (Is(command, "quit"))
                        {
                            Console.WriteLine("Farewell.");
                            break;
                        }
                        else if (Is(command, "north"))
                        {
                            Console.WriteLine("You walk north.");
                        }
                        else if (Is(command, "south"))
                        {
                            Console.WriteLine("You walk south.");
                        }
                        else if (Is(command, "look"))
                        {
                            Console.WriteLine("You see a mossy crossroads.");
                        }
                        else
                        {
                            Console.WriteLine($"I don't understand '{command}'.");
                        }
                    }

                    bool Is(string typed, string word) => string.Equals(typed, word, StringComparison.OrdinalIgnoreCase);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.6.d1",
                Prompt = "Names that come before `M` sleep in the first tent. This should print `Ayla sleeps in the first tent` and `Wren sleeps in the second tent`. The compiler says **CS0019**: Operator '<' cannot be applied to operands of type 'string' and 'string'.",
                BrokenCode = """
                    string[] names = ["Ayla", "Wren"];

                    foreach (string name in names)
                    {
                        if (name < "M")
                        {
                            Console.WriteLine($"{name} sleeps in the first tent");
                        }
                        else
                        {
                            Console.WriteLine($"{name} sleeps in the second tent");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla sleeps in the first tent\nWren sleeps in the second tent",
                Hint = "Strings have no < operator. string.Compare(name, \"M\", StringComparison.Ordinal) is negative when name comes first.",
                Solution = """
                    string[] names = ["Ayla", "Wren"];

                    foreach (string name in names)
                    {
                        if (string.Compare(name, "M", StringComparison.Ordinal) < 0)
                        {
                            Console.WriteLine($"{name} sleeps in the first tent");
                        }
                        else
                        {
                            Console.WriteLine($"{name} sleeps in the second tent");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.6.d2",
                Prompt = "The player types `NORTH`, so the program should print `You head north.` It prints `You stay put.`, with no error.",
                BrokenCode = """
                    Console.WriteLine("Which way?");
                    string typed = Console.ReadLine() ?? "";

                    if (typed.ToLower() == "North")
                    {
                        Console.WriteLine("You head north.");
                    }
                    else
                    {
                        Console.WriteLine("You stay put.");
                    }
                    """,
                Input = ["NORTH"],
                ExpectedOutput = "Which way?\nYou head north.",
                Hint = "Only one side was lowered, so the two can never match. Let a case-insensitive comparison deal with both sides at once.",
                Solution = """
                    Console.WriteLine("Which way?");
                    string typed = Console.ReadLine() ?? "";

                    if (string.Equals(typed, "North", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("You head north.");
                    }
                    else
                    {
                        Console.WriteLine("You stay put.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.6.d3",
                Prompt = "When the player closes the input without typing anything, `ReadLine` returns null, and this crashes with a **NullReferenceException**. It should print `You walk on into the night.`",
                BrokenCode = """
                    Console.WriteLine("Rest at the inn? (yes/no)");
                    string? answer = Console.ReadLine();

                    if (answer.Equals("yes", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("You sleep soundly.");
                    }
                    else
                    {
                        Console.WriteLine("You walk on into the night.");
                    }
                    """,
                ExpectedOutput = "Rest at the inn? (yes/no)\nYou walk on into the night.",
                Hint = "Calling a method on null throws. The static string.Equals takes both strings as arguments, and null is fine there.",
                Solution = """
                    Console.WriteLine("Rest at the inn? (yes/no)");
                    string? answer = Console.ReadLine();

                    if (string.Equals(answer, "yes", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("You sleep soundly.");
                    }
                    else
                    {
                        Console.WriteLine("You walk on into the night.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the best way to check whether the player typed `look` in any case?",
                null,
                ["string.Equals(typed, \"look\", StringComparison.OrdinalIgnoreCase)", "typed == \"look\"", "typed.ToLower() == \"Look\"", "typed < \"look\""],
                0,
                "It ignores case without making new strings, says exactly what it means, and handles null."),
            new QuizQuestion(
                "What does `string.Compare(a, b, StringComparison.Ordinal)` return when `a` comes first?",
                null,
                ["A negative number", "Always exactly -1", "Zero", "true"],
                0,
                "Only the sign is promised, so test < 0 rather than == -1."),
            new QuizQuestion(
                "In ordinal order, which comes first, `Zebra` or `apple`?",
                null,
                ["Zebra, because capitals have smaller codes than small letters", "apple, because a comes before z", "They're equal", "It depends on the phone's language"],
                0,
                "Ordinal order is code order: Z is 90 and a is 97."),
            new QuizQuestion(
                "Which comparison suits commands, ids and file names?",
                null,
                ["Ordinal, or OrdinalIgnoreCase", "CurrentCulture", "CurrentCultureIgnoreCase", "Whichever is shortest to type"],
                0,
                "Text the program uses to decide things should compare exactly the same way on every phone."),
            new QuizQuestion(
                "Why doesn't `if (name < \"M\")` compile?",
                null,
                ["Strings have no < operator; use string.Compare (CS0019)", "\"M\" should be a char", "< only works inside a loop", "name must be in capitals"],
                0,
                "C# doesn't define < for strings, because there's more than one sensible order. string.Compare makes you choose."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.6.c1", "How do you check two strings are equal, ignoring case?", "string.Equals(a, b, StringComparison.OrdinalIgnoreCase). It makes no new strings and handles null."),
            new RecapCard("1.12.6.c2", "What does string.Compare return?", "A negative number if the first string comes first, zero if they're equal, positive if it comes after. Only the sign counts."),
            new RecapCard("1.12.6.c3", "Ordinal or cultural?", "Ordinal compares char codes: exact and fast, for commands, ids and keys. Cultural follows a language's rules, for putting text in order for people."),
            new RecapCard("1.12.6.c4", "How do you sort names ignoring case?", "Array.Sort(names, StringComparer.OrdinalIgnoreCase). Without a comparer, Sort uses the current culture."),
        ],
    };

    private static LessonContent CultureAndCase() => new()
    {
        LessonId = "1.12.7",
        Concept = """
            A **culture** is a bundle of rules for one language in one place: how numbers are written, how dates look, how text is put in order, and how letters change case. In .NET a culture is a **CultureInfo**, from the `System.Globalization` namespace, so programs that name one start with `using System.Globalization;`.

            Every culture has a name: a language, a dash and a region. `en-US` is English in the United States, `en-GB` English in Britain, `de-DE` German in Germany and `tr-TR` Turkish in Turkey. `CultureInfo.GetCultureInfo("de-DE")` hands you one.

            Think of a travelling merchant. In each town she writes her prices the local way, `1,234.50` gold in one and `1.234,50` in the next, because that's what her customers can read. Her own ledger, though, is written the same way everywhere, so she can always read it back. Text for people follows the local customs. Text for yourself uses one fixed system.

            **The current culture.** `CultureInfo.CurrentCulture` is the culture methods use when you don't name one: formatting numbers and dates, `double.Parse`, `ToUpper` and `ToLower`, `string.Compare` and `Array.Sort` on strings. On a phone, it comes from the phone's language settings. Sharpen runs your programs in `en-US`, so every check sees the same text.

            **The invariant culture.** `CultureInfo.InvariantCulture` belongs to no country and never changes. Use it for text a program writes for itself, such as save files, ids and settings.

            **Naming a culture.** Most methods that use the current culture have an overload that takes one:

            - `gold.ToString("N2", german)` formats for a German reader.
            - `double.Parse(text, CultureInfo.InvariantCulture)` reads a number the program saved.
            - `name.ToUpper(turkish)` uses Turkish capitals.
            - `string.Create(CultureInfo.InvariantCulture, $"speed={speed}")` builds a whole interpolated string with one culture.

            **Case is cultural too.** Most languages agree about capitals, but not all. Turkish has a dotted i and a dotless ı, each with its own capital: i becomes İ, and I becomes ı. So on a Turkish phone `"quit".ToUpper()` is `"QUİT"`, which isn't `"QUIT"`. For text that isn't for people, use `ToUpperInvariant()` and `ToLowerInvariant()`. Better still, don't change case at all: compare with `OrdinalIgnoreCase` (lesson 1.12.6).

            **Title case.** `CultureInfo.CurrentCulture.TextInfo.ToTitleCase("ring of fire")` gives `Ring Of Fire`: every word gets a capital, even small words like "of". A **TextInfo** holds a culture's casing rules. Words that are already all capitals are left alone, because they might be abbreviations, so lower-case the text first if it might arrive in capitals.

            **Two kinds of text:**

            - **For people**: what the player reads. Use the current culture, so numbers, dates and order look right to them.
            - **For the program**: commands, ids, keys, file names and save files. Use ordinal comparisons and the invariant culture, so the program behaves the same on every phone.

            **Common errors:**

            - **CS0103**: The name 'CultureInfo' does not exist in the current context. Add `using System.Globalization;`.
            - A save file written with the current culture, which another phone reads wrongly with no error at all: `12.5` saved on an English phone reads as `125` on a German one.
            - Case checks that fail only for Turkish players, from `ToUpper()` or `ToLower()` on commands.
            - `ToTitleCase` leaving `GRIM` in capitals.
            """,
        UnderTheHood = """
            **What's inside.** A CultureInfo holds several rule books: `NumberFormat` (the decimal point, the thousands separator, the currency symbol), `DateTimeFormat` (month and day names, date patterns), `CompareInfo` (comparing and sorting) and `TextInfo` (casing). `CultureInfo.GetCultureInfo("de-DE").NumberFormat.NumberDecimalSeparator` is `","`.

            **Where the rules come from.** On Android, Linux and current versions of Windows, .NET gets its culture data from ICU, which draws on the Unicode Consortium's shared database of local customs, called CLDR. That data is updated as customs and standards change, so text formatted for people can look slightly different after a system update. That's one more reason never to save it.

            **One per thread.** Each running thread has its own current culture. Sharpen gives your program's thread `en-US`; an ordinary app gets the phone's settings. You can change it with `CultureInfo.CurrentCulture = ...`, but naming the culture right where you need it is clearer, and it can't surprise code elsewhere.

            **Shared and read-only.** `GetCultureInfo` hands out a shared CultureInfo that can't be changed, so asking for `de-DE` twice costs almost nothing. Its `Name` is the `de-DE` you asked for. The invariant culture's `Name` is an empty string.

            **Casing never changes the length.** .NET maps each char to exactly one char when it changes case, so `ToUpper` always returns a string exactly as long as the original. The Turkish İ is a single char, U+0130, and ı is U+0131.

            **Invariant casing** uses Unicode's standard mapping, without any one language's special rules. `ToUpperInvariant()` gives the same result as `ToUpper(CultureInfo.InvariantCulture)`.

            **Why OrdinalIgnoreCase sidesteps all of this.** It uses one fixed mapping in every culture (lesson 1.12.6), so `quit` and `QUIT` match on every phone, and it makes no new strings.
            """,
        Examples =
        [
            new WorkedExample(
                "One number, three cultures",
                """
                using System.Globalization;

                double gold = 1234.5;
                CultureInfo german = CultureInfo.GetCultureInfo("de-DE");

                Console.WriteLine($"Current culture: {CultureInfo.CurrentCulture.Name}");
                Console.WriteLine(gold.ToString("N2"));
                Console.WriteLine(gold.ToString("N2", german));
                Console.WriteLine(gold.ToString("N2", CultureInfo.InvariantCulture));
                """,
                """
                The same number, written three ways.

                - Sharpen's culture is `en-US`, so plain `N2` (lesson 1.6.4) gives `1,234.50`.
                - German swaps the two marks: `1.234,50`.
                - The invariant culture gives `1,234.50`. It looks like the US way, but it's guaranteed never to change.

                Try `CultureInfo.GetCultureInfo("fr-FR")` and look closely at the gap between the thousands.
                """),
            new WorkedExample(
                "The Turkish i",
                """
                using System.Globalization;

                CultureInfo turkish = CultureInfo.GetCultureInfo("tr-TR");
                string command = "quit";

                string upper = command.ToUpper(turkish);
                Console.WriteLine(upper);
                Console.WriteLine(upper == "QUIT");
                Console.WriteLine(command.ToUpperInvariant() == "QUIT");
                Console.WriteLine(string.Equals(command, "QUIT", StringComparison.OrdinalIgnoreCase));
                """,
                """
                This is what a command check sees on a phone set to Turkish.

                1. Turkish capitals turn `i` into `İ`, with a dot: `QUİT`.
                2. So the check fails: `False`. A Turkish player could never quit.
                3. `ToUpperInvariant` uses the same rules everywhere: `True`.
                4. `OrdinalIgnoreCase` makes no new string at all: `True`.

                Try `"QUIT".ToLower(turkish)`: the capital I becomes a dotless `ı`.
                """),
            new WorkedExample(
                "Reading a saved number safely",
                """
                using System.Globalization;

                string saved = "12.5";
                CultureInfo german = CultureInfo.GetCultureInfo("de-DE");

                double onGermanPhone = double.Parse(saved, german);
                double anywhere = double.Parse(saved, CultureInfo.InvariantCulture);

                Console.WriteLine($"Read with German rules: {onGermanPhone}");
                Console.WriteLine($"Read with invariant rules: {anywhere}");

                string written = string.Create(CultureInfo.InvariantCulture, $"speed={anywhere}");
                Console.WriteLine(written);
                """,
                """
                The game saved `12.5`, with a dot.

                - German rules read the dot as a thousands separator, which may sit anywhere among the digits (lesson 1.5.3), so the number becomes `125`. There's no error: just a hero who suddenly runs ten times faster.
                - Invariant rules read it as twelve and a half on every phone.
                - `string.Create` with the invariant culture writes the line back with a dot, whatever the phone: `speed=12.5`.

                Save and load with the same fixed culture, and the file always means the same thing.
                """),
            new WorkedExample(
                "Title case for item names",
                """
                using System.Globalization;

                TextInfo text = CultureInfo.CurrentCulture.TextInfo;

                Console.WriteLine(text.ToTitleCase("rusty iron sword"));
                Console.WriteLine(text.ToTitleCase("ring of fire"));
                Console.WriteLine(text.ToTitleCase("cloak of the GRIM wolf"));
                Console.WriteLine(text.ToTitleCase("cloak of the GRIM wolf".ToLower()));
                """,
                """
                `ToTitleCase` belongs to a culture's `TextInfo`.

                - `Rusty Iron Sword`: every word gets a capital.
                - `Ring Of Fire`: small words too. Book titles often keep "of" small, but ToTitleCase doesn't know that rule.
                - `Cloak Of The GRIM Wolf`: GRIM was all capitals, so it's treated as an abbreviation and left alone.
                - Lower-casing first fixes that: `Cloak Of The Grim Wolf`.

                The item names are for people, so the current culture is the right one here.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Globalization;

                CultureInfo german = CultureInfo.GetCultureInfo("de-DE");
                Console.WriteLine(1500.25.ToString("N2", german));
                """,
                "What does this print?",
                ["1.500,25", "1,500.25", "1500,25", "1 500.25"],
                0,
                "German uses a dot between the thousands and a comma before the decimals."),
            new PredictQuestion(
                """
                using System.Globalization;

                CultureInfo turkish = CultureInfo.GetCultureInfo("tr-TR");
                Console.WriteLine("item".ToUpper(turkish) == "ITEM");
                """,
                "What does this print?",
                ["False", "True", "ITEM", "İTEM"],
                0,
                "Turkish turns i into İ, so the result is İTEM, which isn't the same text as ITEM."),
            new PredictQuestion(
                """
                using System.Globalization;

                TextInfo text = CultureInfo.CurrentCulture.TextInfo;
                Console.WriteLine(text.ToTitleCase("band of the IRON hand"));
                """,
                "What does this print?",
                ["Band Of The IRON Hand", "Band Of The Iron Hand", "Band of the IRON Hand", "BAND OF THE IRON HAND"],
                0,
                "Every word gets a capital, but a word already in capitals is left as it is."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Ids in capitals",
                Prompt = "Ids are text for the program, not for people. Print each one in capitals with `ToUpperInvariant()`, so the program prints `Z04-Q012`, `ITM-0042` and `NPC-AYLA` on every phone.",
                StarterCode = """
                    string[] ids = ["z04-q012", "itm-0042", "npc-ayla"];

                    foreach (string id in ids)
                    {
                        Console.WriteLine(id);
                    }
                    """,
                ExpectedOutput = "Z04-Q012\nITM-0042\nNPC-AYLA",
                MustContain = ["ToUpperInvariant()"],
                MustNotContain = ["ToUpper()"],
                Hint = "id.ToUpperInvariant() returns a new string in capitals, using rules that are the same everywhere.",
                Solution = """
                    string[] ids = ["z04-q012", "itm-0042", "npc-ayla"];

                    foreach (string id in ids)
                    {
                        Console.WriteLine(id.ToUpperInvariant());
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Prices for a German player",
                Prompt = "Print the price with the `N2` format twice: once in Sharpen's own culture, and once for a German player, with `ToString(\"N2\", ...)` and `CultureInfo.GetCultureInfo(\"de-DE\")`. The program should print `Here: 2,499.50 gold` and `In Germany: 2.499,50 gold`.",
                StarterCode = """
                    using System.Globalization;

                    double price = 2499.5;

                    // Print the price for here and for Germany.
                    """,
                ExpectedOutput = "Here: 2,499.50 gold\nIn Germany: 2.499,50 gold",
                MustContain = ["GetCultureInfo(\"de-DE\")", "ToString(\"N2\", "],
                MustNotContain = ["2,499", "2.499"],
                Hint = "{price:N2} uses the current culture. price.ToString(\"N2\", german) uses the one you pass.",
                Solution = """
                    using System.Globalization;

                    double price = 2499.5;
                    CultureInfo german = CultureInfo.GetCultureInfo("de-DE");

                    Console.WriteLine($"Here: {price:N2} gold");
                    Console.WriteLine($"In Germany: {price.ToString("N2", german)} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Name the loot",
                Prompt = "Print each item's name in title case with `CultureInfo.CurrentCulture.TextInfo.ToTitleCase`. The program should print `Rusty Iron Sword`, `Cloak Of Embers` and `Potion Of Healing`.",
                StarterCode = """
                    using System.Globalization;

                    string[] loot = ["rusty iron sword", "cloak of embers", "potion of healing"];

                    foreach (string item in loot)
                    {
                        Console.WriteLine(item);
                    }
                    """,
                ExpectedOutput = "Rusty Iron Sword\nCloak Of Embers\nPotion Of Healing",
                MustContain = ["ToTitleCase("],
                MustNotContain = ["\"Rusty", "\"Cloak", "\"Potion"],
                Hint = "Keep the TextInfo in a variable before the loop: TextInfo text = CultureInfo.CurrentCulture.TextInfo; then print text.ToTitleCase(item).",
                Solution = """
                    using System.Globalization;

                    string[] loot = ["rusty iron sword", "cloak of embers", "potion of healing"];
                    TextInfo text = CultureInfo.CurrentCulture.TextInfo;

                    foreach (string item in loot)
                    {
                        Console.WriteLine(text.ToTitleCase(item));
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Commands for every player",
                Prompt = "This check upper-cases each command with the player's culture, which is Turkish here, so `quit` and `Quit` never match. Make it culture-proof with `ToUpperInvariant()`, so the program prints `quit: True`, `Quit: True` and `QUIT: True`.",
                StarterCode = """
                    using System.Globalization;

                    CultureInfo turkish = CultureInfo.GetCultureInfo("tr-TR");
                    string[] typed = ["quit", "Quit", "QUIT"];

                    foreach (string command in typed)
                    {
                        bool quits = command.ToUpper(turkish) == "QUIT";
                        Console.WriteLine($"{command}: {quits}");
                    }
                    """,
                ExpectedOutput = "quit: True\nQuit: True\nQUIT: True",
                MustContain = ["ToUpperInvariant()"],
                Hint = "Commands are text for the program. Their capitals should follow the same rules on every phone, whatever its language.",
                Solution = """
                    string[] typed = ["quit", "Quit", "QUIT"];

                    foreach (string command in typed)
                    {
                        bool quits = command.ToUpperInvariant() == "QUIT";
                        Console.WriteLine($"{command}: {quits}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "One number, two phones",
                Prompt = "A player types `1,5`. Read it with `double.Parse` twice, once with `CultureInfo.GetCultureInfo(\"en-US\")` and once with `CultureInfo.GetCultureInfo(\"de-DE\")`, and print what each phone sees: `US phone reads 15` and `German phone reads 1.5`.",
                StarterCode = """
                    using System.Globalization;

                    string typed = "1,5";

                    // Read it with US rules and with German rules.
                    """,
                ExpectedOutput = "US phone reads 15\nGerman phone reads 1.5",
                MustContain = ["GetCultureInfo(\"en-US\")", "GetCultureInfo(\"de-DE\")", "double.Parse("],
                MustNotContain = ["reads 15", "reads 1.5"],
                Hint = "double.Parse(typed, culture) reads the text with that culture's marks. US rules treat the comma as a thousands separator; German rules treat it as the decimal point.",
                Solution = """
                    using System.Globalization;

                    string typed = "1,5";

                    double us = double.Parse(typed, CultureInfo.GetCultureInfo("en-US"));
                    double german = double.Parse(typed, CultureInfo.GetCultureInfo("de-DE"));

                    Console.WriteLine($"US phone reads {us}");
                    Console.WriteLine($"German phone reads {german}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Sorted for people, sorted for machines",
                Prompt = "Sort two copies of the names: one with `StringComparer.CurrentCulture`, the order a reader expects, and one with `StringComparer.Ordinal`, char code order. The program should print `For people: aldo, elin, Émile, Zora` and `For machines: Zora, aldo, elin, Émile`.",
                StarterCode = """
                    string[] names = ["Zora", "elin", "Émile", "aldo"];

                    // Sort a copy for people and a copy for machines, then print both.
                    """,
                ExpectedOutput = "For people: aldo, elin, Émile, Zora\nFor machines: Zora, aldo, elin, Émile",
                MustContain = ["StringComparer.CurrentCulture", "StringComparer.Ordinal"],
                MustNotContain = ["aldo, elin", "Zora, aldo"],
                Hint = "[.. names] makes a copy (lesson 1.11.8). Array.Sort(copy, StringComparer.CurrentCulture) sorts it in place. É has a much bigger code than any plain letter.",
                Solution = """
                    string[] names = ["Zora", "elin", "Émile", "aldo"];

                    string[] forPeople = [.. names];
                    Array.Sort(forPeople, StringComparer.CurrentCulture);

                    string[] forMachines = [.. names];
                    Array.Sort(forMachines, StringComparer.Ordinal);

                    Console.WriteLine($"For people: {string.Join(", ", forPeople)}");
                    Console.WriteLine($"For machines: {string.Join(", ", forMachines)}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A save line for every phone",
                Prompt = """
                    The save line is built with the phone's culture, so on a German phone it says `gold=1234,5;speed=3,75`, and the game can't read its own save. Build it with `CultureInfo.InvariantCulture` instead, and drop the phone's culture. Then load it back: split it at `;` and `=`, and parse both numbers with the invariant culture. The program should print:

                    ```
                    gold=1234.5;speed=3.75
                    Loaded 1234.5 gold and speed 3.75
                    ```
                    """,
                StarterCode = """
                    using System.Globalization;

                    double gold = 1234.5;
                    double speed = 3.75;

                    // Pretend the player's phone is set to German.
                    CultureInfo phone = CultureInfo.GetCultureInfo("de-DE");

                    string line = string.Create(phone, $"gold={gold};speed={speed}");
                    Console.WriteLine(line);

                    // Load the line back and print the two numbers.
                    """,
                ExpectedOutput = "gold=1234.5;speed=3.75\nLoaded 1234.5 gold and speed 3.75",
                MustContain = ["CultureInfo.InvariantCulture", "double.Parse("],
                MustNotContain = ["\"gold=1234", "Loaded 1234"],
                Hint = "line.Split(';') gives the two fields, and fields[0].Split('=')[1] is the gold's text. Parse it with double.Parse(text, CultureInfo.InvariantCulture).",
                Solution = """
                    using System.Globalization;

                    double gold = 1234.5;
                    double speed = 3.75;

                    string line = string.Create(CultureInfo.InvariantCulture, $"gold={gold};speed={speed}");
                    Console.WriteLine(line);

                    string[] fields = line.Split(';');
                    double loadedGold = double.Parse(fields[0].Split('=')[1], CultureInfo.InvariantCulture);
                    double loadedSpeed = double.Parse(fields[1].Split('=')[1], CultureInfo.InvariantCulture);
                    Console.WriteLine($"Loaded {loadedGold} gold and speed {loadedSpeed}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The name plate",
                Prompt = """
                    Players type their hero's name any old way. Make two versions of it:

                    - a **display name**, for people: the words with single spaces between them, lower-cased with `ToLower()` and then put in title case with `ToTitleCase`.
                    - a **save id**, for the program: the same words joined with `_` and lower-cased with `ToLowerInvariant()`.

                    Split the name with `StringSplitOptions.RemoveEmptyEntries` to get rid of the extra spaces. For the input `  sIR   wREN of ASHFORD `, the program should print:

                    ```
                    Hero's name?
                    Display: Sir Wren Of Ashford
                    Save id: sir_wren_of_ashford
                    ```
                    """,
                StarterCode = """
                    using System.Globalization;

                    Console.WriteLine("Hero's name?");
                    string typed = Console.ReadLine() ?? "";

                    // Make the display name and the save id, then print them.
                    """,
                Input = ["  sIR   wREN of ASHFORD "],
                ExpectedOutput = "Hero's name?\nDisplay: Sir Wren Of Ashford\nSave id: sir_wren_of_ashford",
                MustContain = ["ToTitleCase(", "ToLowerInvariant()", "RemoveEmptyEntries"],
                MustNotContain = ["Wren", "wren"],
                Hint = "typed.Split(' ', StringSplitOptions.RemoveEmptyEntries) gives the four words. string.Join(' ', words) tidies the spaces for the display name, and string.Join('_', words) starts the save id.",
                Solution = """
                    using System.Globalization;

                    Console.WriteLine("Hero's name?");
                    string typed = Console.ReadLine() ?? "";

                    string[] words = typed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    string tidy = string.Join(' ', words);

                    string display = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(tidy.ToLower());
                    string saveId = string.Join('_', words).ToLowerInvariant();

                    Console.WriteLine($"Display: {display}");
                    Console.WriteLine($"Save id: {saveId}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.7.d1",
                Prompt = "The game saved the walking speed with a dot. This should print `Walk speed: 3.75`, but on a German phone it prints `Walk speed: 375`, with no error.",
                BrokenCode = """
                    using System.Globalization;

                    // The game wrote this line itself, with a dot.
                    string saved = "walkSpeed=3.75";
                    // Pretend the player's phone is set to German.
                    CultureInfo phone = CultureInfo.GetCultureInfo("de-DE");

                    double speed = double.Parse(saved.Split('=')[1], phone);
                    Console.WriteLine($"Walk speed: {speed}");
                    """,
                ExpectedOutput = "Walk speed: 3.75",
                Hint = "The program wrote this text for itself, so it should read it with a culture that never changes, not the phone's.",
                Solution = """
                    using System.Globalization;

                    // The game wrote this line itself, with a dot.
                    string saved = "walkSpeed=3.75";

                    double speed = double.Parse(saved.Split('=')[1], CultureInfo.InvariantCulture);
                    Console.WriteLine($"Walk speed: {speed}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.7.d2",
                Prompt = "Should print `12.5`. The compiler says **CS0103**: The name 'CultureInfo' does not exist in the current context.",
                BrokenCode = """
                    double weight = 12.5;
                    Console.WriteLine(weight.ToString(CultureInfo.InvariantCulture));
                    """,
                ExpectedOutput = "12.5",
                Hint = "CultureInfo lives in a namespace that isn't one of the implicit usings.",
                Solution = """
                    using System.Globalization;

                    double weight = 12.5;
                    Console.WriteLine(weight.ToString(CultureInfo.InvariantCulture));
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.7.d3",
                Prompt = "Should print `Helm Of The Owl`. It prints `HELM OF THE OWL`, unchanged.",
                BrokenCode = """
                    using System.Globalization;

                    string item = "HELM OF THE OWL";
                    TextInfo text = CultureInfo.CurrentCulture.TextInfo;
                    Console.WriteLine(text.ToTitleCase(item));
                    """,
                ExpectedOutput = "Helm Of The Owl",
                Hint = "ToTitleCase leaves words that are all capitals alone, in case they're abbreviations. Give it the name in small letters.",
                Solution = """
                    using System.Globalization;

                    string item = "HELM OF THE OWL";
                    TextInfo text = CultureInfo.CurrentCulture.TextInfo;
                    Console.WriteLine(text.ToTitleCase(item.ToLower()));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is the invariant culture for?",
                null,
                ["Text a program writes for itself, like save files, which must read the same everywhere", "Text shown to the player", "Making text upper case", "Phones with no language set"],
                0,
                "Its rules belong to no country and never change, so data written with it always reads back the same."),
            new QuizQuestion(
                "On a phone set to Turkish, why isn't `\"quit\".ToUpper()` equal to `\"QUIT\"`?",
                null,
                ["Turkish turns i into a dotted capital İ", "ToUpper doesn't work on Turkish phones", "Turkish has no capital letters", "It is equal; culture never affects case"],
                0,
                "Use ToUpperInvariant, or compare with OrdinalIgnoreCase, for text the program decides things with."),
            new QuizQuestion(
                "What does `1234.5.ToString(\"N2\", CultureInfo.GetCultureInfo(\"de-DE\"))` give?",
                null,
                ["1.234,50", "1,234.50", "1234,5", "1.234.50"],
                0,
                "German writes a dot between the thousands and a comma before the decimals."),
            new QuizQuestion(
                "Which using does `CultureInfo` need?",
                null,
                ["using System.Globalization;", "using System.Text;", "using System.Culture;", "None: it's an implicit using"],
                0,
                "Without it, the compiler reports CS0103."),
            new QuizQuestion(
                "What is `CultureInfo.CurrentCulture.TextInfo.ToTitleCase(\"SWORD of light\")`?",
                null,
                ["SWORD Of Light", "Sword Of Light", "Sword of Light", "SWORD OF LIGHT"],
                0,
                "Words already in capitals are left alone. Lower-case first to get Sword Of Light."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.7.c1", "What is a culture?", "A CultureInfo: one language and place's rules for numbers, dates, sorting and casing. It needs using System.Globalization;."),
            new RecapCard("1.12.7.c2", "Current culture or invariant culture?", "Current for text people read. Invariant for text the program writes and reads itself, such as save files and ids."),
            new RecapCard("1.12.7.c3", "Why use ToUpperInvariant for ids and commands?", "ToUpper follows the phone's culture, and in Turkish i becomes İ. ToUpperInvariant gives the same result everywhere."),
            new RecapCard("1.12.7.c4", "What does ToTitleCase do?", "Gives every word a capital first letter, but leaves words already in capitals alone. Lower-case the text first."),
        ],
    };

    private static LessonContent BuildingWithStringBuilder() => new()
    {
        LessonId = "1.12.8",
        Concept = """
            Lesson 1.12.1 showed that a string can never change. That's safe, but it makes building a long text expensive: every `+=` makes a brand-new string and copies everything so far into it. A **StringBuilder** is text you're allowed to change. You add to it piece by piece, and when it's finished, you turn it into an ordinary string once.

            Think of a stonemason who carves a whole new tablet every time a word is added, and a scribe with a notebook. The scribe keeps writing on the same pages, adding and crossing out as she goes, and only at the end copies the finished text onto one clean scroll. The tablet is a string; the notebook is a StringBuilder.

            **Making one.** StringBuilder lives in `System.Text`, which isn't an implicit using:

            ```
            using System.Text;

            StringBuilder log = new StringBuilder();
            ```

            `new` makes a new object (lesson 2.1.3 explains it properly); you've already used it in `new string(...)` and `new DateTime(...)`. `new StringBuilder("Round 1")` starts with some text in it.

            **Adding:**

            - `Append(x)` adds anything to the end: text, a char, a number or a bool. Numbers are written just as interpolation writes them.
            - `Append('-', 20)` adds one char 20 times.
            - `AppendLine(text)` adds the text and then a line break; `AppendLine()` on its own adds just the line break.
            - `Append($"...")` takes an interpolated string.

            **Chaining.** `Append` and `AppendLine` hand back the builder itself, so calls can follow one another: `log.Append("Wolf").Append(": ").Append(42);`.

            **Changing.** Unlike a string, a builder can change in the middle:

            - `log[0] = 'A'` changes one char.
            - `Insert(index, text)`, `Remove(index, count)` and `Replace(old, new)` work like the string methods of lessons 1.12.2 and 1.12.3, but they change the builder itself.
            - `Length` is how many chars it holds, and you can set it: `log.Length = 0`, or `log.Clear()`, empties it, and a smaller number cuts the end off.

            **Finishing.** `log.ToString()` makes the finished string. `Console.WriteLine(log)` calls `ToString` for you.

            **When to use one:** building text in a loop, or from many pieces when you don't know how many in advance, such as a combat log, a map or a report. For a few pieces in one expression, `+` and `$"..."` are clearer and just as quick (lesson 1.12.10 explains why). For an array of strings, `string.Join` does the job in one line.

            **Shared like an array.** After `var copy = log;`, both names refer to the same builder, so an `Append` through one shows through the other (lesson 1.11.9). A string can't surprise you like that; a builder can.

            **Common errors:**

            - **CS0246**: The type or namespace name 'StringBuilder' could not be found (are you missing a using directive or an assembly reference?). Add `using System.Text;`.
            - **CS0029**: Cannot implicitly convert type 'System.Text.StringBuilder' to 'string', from `string text = log;`. Call `log.ToString()`.
            - Reusing one builder in a loop without `Clear()`, so each line still holds the last one's text.
            - An extra blank line at the end, from `AppendLine` on the last line followed by `Console.WriteLine`.
            """,
        UnderTheHood = """
            **Spare room.** A StringBuilder keeps its chars in a block of memory with room to spare. The room it has is its **Capacity**: 16 chars for a new, empty builder. Appending copies the new chars into the spare room, and nothing that's already there moves.

            **Growing.** When the room runs out, the builder adds another block, about as big as everything it holds so far (up to a limit), and links it to the old ones. The chars already written stay where they are, so growing never copies the text so far. That's the whole trick.

            **ToString** makes one string of exactly the right length and copies each block into it, once. The builder carries on afterwards: appending more doesn't change the string you already got, because strings never change.

            **The sums.** Build a 1,000-line log, 20 chars a line, with `+=`, and the passes copy 20 chars, then 40, then 60, and so on: about 10 million chars in all. A builder copies each char in once, and out once at `ToString`: 40,000.

            **Interpolation without the extra string.** `log.Append($"{name} hits for {damage}")` doesn't build a string and then copy it in. Since C# 10, the compiler writes each piece straight into the builder.

            **Numbers.** `Append(42)` writes the number with the current culture's rules (lesson 1.12.7), exactly as `$"{42}"` would.

            **Not a string.** A StringBuilder is a different type, so it can't go where a string is expected without `ToString()`. And like arrays, two builders holding the same text aren't `==`: for builders, `==` asks whether they're the same object.
            """,
        Examples =
        [
            new WorkedExample(
                "Building a combat log",
                """
                using System.Text;

                StringBuilder log = new StringBuilder();
                log.AppendLine("Your axe bites under the shield - 34 damage - his stance breaks.");
                log.AppendLine("The bandit staggers back - 12 damage.");
                log.Append("Round ").Append(3).Append(": ");
                log.Append("he drops his sword.");

                Console.WriteLine(log.ToString());
                """,
                """
                One builder collects the whole log, and one `ToString` turns it into a string at the end.

                - Each `AppendLine` adds a line and a line break.
                - `Append("Round ").Append(3).Append(": ")` chains three calls on one builder. The number 3 is written as text, just as interpolation would write it.
                - The last `Append` finishes the third line without a line break, so `WriteLine` doesn't leave a blank line at the end.

                The log prints as three lines. Change the last `Append` to `AppendLine` and look at the bottom of the output: there's now an empty line.
                """),
            new WorkedExample(
                "A table built in a loop",
                """
                using System.Text;

                string[] foes = ["Wolf", "Ghoul", "Bandit"];
                int[] hp = [42, 60, 55];

                var report = new StringBuilder();
                report.Append("Foe".PadRight(8)).AppendLine("HP".PadLeft(3));
                for (int i = 0; i < foes.Length; i++)
                {
                    report.Append(foes[i].PadRight(8)).AppendLine(hp[i].ToString().PadLeft(3));
                }

                Console.Write(report);
                """,
                """
                Loops are where a builder earns its keep: each pass adds a row to the same builder.

                - Names are padded to 8 chars, and the hit points to 3 (lesson 1.12.5), so the columns line up.
                - `var` (lesson 1.3.9) saves writing `StringBuilder` twice.
                - `Console.Write(report)` prints the whole table at once. The last row already ends with a line break, so `Write` is enough.

                ```
                Foe      HP
                Wolf     42
                Ghoul    60
                Bandit   55
                ```

                Add a fourth foe to both arrays: the loop doesn't change at all.
                """),
            new WorkedExample(
                "Changing text in place",
                """
                using System.Text;

                var title = new StringBuilder("ember knight");
                title[0] = 'E';
                title[6] = 'K';
                title.Insert(0, "Sir ");
                title.Replace("Knight", "Warden");
                title.Append(" of Ashford");

                Console.WriteLine(title);
                Console.WriteLine($"{title.Length} chars");
                """,
                """
                Everything here changes the one builder. No new strings are made until `WriteLine` calls `ToString`.

                1. `title[0] = 'E'` and `title[6] = 'K'` change single chars, which a string would never allow (CS0200): `Ember Knight`.
                2. `Insert(0, "Sir ")` adds at the front: `Sir Ember Knight`.
                3. `Replace` swaps a word: `Sir Ember Warden`.
                4. `Append` adds to the end: `Sir Ember Warden of Ashford`, which is `27 chars` long.

                Try `title.Length = 9;` before the first `WriteLine`: everything after `Sir Ember` is cut off.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Text;

                var sb = new StringBuilder("Ash");
                sb.Append("en").Append(' ').Append(3);
                Console.WriteLine(sb);
                """,
                "What does this print?",
                ["Ashen 3", "Ash", "Ashen3", "Nothing: Append can't take a number"],
                0,
                "Each Append adds to the same builder: \"en\", a space, then the number 3 as text."),
            new PredictQuestion(
                """
                using System.Text;

                var a = new StringBuilder("Wolf");
                var b = a;
                b.Append("hound");
                Console.WriteLine(a);
                """,
                "What does this print?",
                ["Wolfhound", "Wolf", "hound", "Nothing: a and b can't share a builder"],
                0,
                "a and b refer to one builder, and a builder can change, so the Append through b shows through a."),
            new PredictQuestion(
                """
                using System.Text;

                var sb = new StringBuilder("Bram");
                sb.Insert(0, "Sir ");
                sb.Length = 3;
                Console.WriteLine(sb);
                """,
                "What does this print?",
                ["Sir", "Bra", "Sir Bram", "Nothing: Length can't be set"],
                0,
                "After the Insert it holds \"Sir Bram\". Setting Length to 3 keeps only the first 3 chars."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first builder",
                Prompt = "Build the line `Wren the Bold, level 7` in `line` using only `Append` calls (chain them if you like), then print `line`. Don't use `+` or interpolation.",
                StarterCode = """
                    using System.Text;

                    string name = "Wren";
                    string title = "the Bold";
                    int level = 7;

                    var line = new StringBuilder();
                    // Append the pieces to line, then print it.
                    """,
                ExpectedOutput = "Wren the Bold, level 7",
                MustContain = [".Append("],
                MustNotContain = ["+", "$\""],
                Hint = "line.Append(name).Append(' ').Append(title) starts it. Then append \", level \" and the level, and print line.",
                Solution = """
                    using System.Text;

                    string name = "Wren";
                    string title = "the Bold";
                    int level = 7;

                    var line = new StringBuilder();
                    line.Append(name).Append(' ').Append(title).Append(", level ").Append(level);
                    Console.WriteLine(line);
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e2",
                Tier = ExerciseTier.Core,
                Title = "The quest log",
                Prompt = """
                    Build the whole quest log in the builder with `AppendLine`, then print it with a single `Console.Write(log)`. Don't use `Console.WriteLine` at all. It should print:

                    ```
                    Quest log:
                    - Find the lost lamb
                    - Clear the old mill
                    - Deliver the letter
                    ```
                    """,
                StarterCode = """
                    using System.Text;

                    string[] quests = ["Find the lost lamb", "Clear the old mill", "Deliver the letter"];

                    var log = new StringBuilder();
                    // Add the heading and one "- " line per quest, then print the log once.
                    """,
                ExpectedOutput = "Quest log:\n- Find the lost lamb\n- Clear the old mill\n- Deliver the letter",
                MustContain = ["AppendLine(", "Console.Write(log)"],
                MustNotContain = ["Console.WriteLine"],
                Hint = "AppendLine(\"Quest log:\") first. In a foreach, log.Append(\"- \").AppendLine(quest) adds each line.",
                Solution = """
                    using System.Text;

                    string[] quests = ["Find the lost lamb", "Clear the old mill", "Deliver the letter"];

                    var log = new StringBuilder();
                    log.AppendLine("Quest log:");
                    foreach (string quest in quests)
                    {
                        log.Append("- ").AppendLine(quest);
                    }
                    Console.Write(log);
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Mend the rune",
                Prompt = "The rune `f1reb0lt` was carved with two digits where letters belong. A builder's chars can be changed, so set index 1 to `'i'` and index 5 to `'o'`, so the program prints `firebolt`.",
                StarterCode = """
                    using System.Text;

                    var rune = new StringBuilder("f1reb0lt");
                    // Change the 1 and the 0 into the letters they should be.
                    Console.WriteLine(rune);
                    """,
                ExpectedOutput = "firebolt",
                MustContain = ["[1] = 'i'", "[5] = 'o'"],
                MustNotContain = ["\"firebolt\"", "Replace"],
                Hint = "rune[1] = 'i'; works on a StringBuilder, even though it's CS0200 on a string.",
                Solution = """
                    using System.Text;

                    var rune = new StringBuilder("f1reb0lt");
                    rune[1] = 'i';
                    rune[5] = 'o';
                    Console.WriteLine(rune);
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e4",
                Tier = ExerciseTier.Core,
                Title = "The victory banner",
                Prompt = "Put `*** ` at the start of the banner with `Insert(0, ...)` and ` ***` at the end with `Append`, so the program prints `*** Victory ***`.",
                StarterCode = """
                    using System.Text;

                    var banner = new StringBuilder("Victory");
                    // Add the stars at both ends.
                    Console.WriteLine(banner);
                    """,
                ExpectedOutput = "*** Victory ***",
                MustContain = ["Insert(0, ", ".Append("],
                MustNotContain = ["\"*** Victory"],
                Hint = "banner.Insert(0, \"*** \") changes the builder and hands it back, so you can chain .Append(\" ***\") straight after it.",
                Solution = """
                    using System.Text;

                    var banner = new StringBuilder("Victory");
                    banner.Insert(0, "*** ").Append(" ***");
                    Console.WriteLine(banner);
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The countdown",
                Prompt = "Build `5... 4... 3... 2... 1... Fight!` in a StringBuilder with a `for` loop counting down from 5, then print it. Don't use `+=`.",
                StarterCode = """
                    using System.Text;

                    // Build the countdown with a loop and a StringBuilder, then print it.
                    """,
                ExpectedOutput = "5... 4... 3... 2... 1... Fight!",
                MustContain = ["new StringBuilder", "for ("],
                MustNotContain = ["+=", "\"5"],
                Hint = "Each pass appends the number and then \"... \". After the loop, append \"Fight!\".",
                Solution = """
                    using System.Text;

                    var countdown = new StringBuilder();
                    for (int i = 5; i >= 1; i--)
                    {
                        countdown.Append(i).Append("... ");
                    }
                    countdown.Append("Fight!");
                    Console.WriteLine(countdown);
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One comma too many",
                Prompt = "The loop adds `, ` after every name, including the last, so the line ends with a stray comma. After the loop, cut the last 2 chars off with `Remove`, so the program prints `Party: Ayla, Bram, Cole`.",
                StarterCode = """
                    using System.Text;

                    string[] party = ["Ayla", "Bram", "Cole"];

                    var line = new StringBuilder("Party: ");
                    foreach (string name in party)
                    {
                        line.Append(name).Append(", ");
                    }
                    // Cut the extra ", " off the end.
                    Console.WriteLine(line);
                    """,
                ExpectedOutput = "Party: Ayla, Bram, Cole",
                MustContain = [".Remove("],
                MustNotContain = ["string.Join"],
                Hint = "Remove(start, count) takes out count chars from start. The last 2 chars start at line.Length - 2.",
                Solution = """
                    using System.Text;

                    string[] party = ["Ayla", "Bram", "Cole"];

                    var line = new StringBuilder("Party: ");
                    foreach (string name in party)
                    {
                        line.Append(name).Append(", ");
                    }
                    line.Remove(line.Length - 2, 2);
                    Console.WriteLine(line);
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Bars from a builder",
                Prompt = "Write `string Bar(int filled, int width)`, which builds a bar in a StringBuilder: `[`, then `filled` hashes with `Append('#', filled)`, then the rest of the width in dashes with `Append('-', ...)`, then `]`. The program should print `[######----]`, `[-----]` and `[###]`.",
                StarterCode = """
                    using System.Text;

                    Console.WriteLine(Bar(6, 10));
                    Console.WriteLine(Bar(0, 5));
                    Console.WriteLine(Bar(3, 3));

                    // Write Bar here.
                    """,
                ExpectedOutput = "[######----]\n[-----]\n[###]",
                MustContain = ["string Bar(int filled, int width)", ".Append('#', ", ".Append('-', "],
                Hint = "The dashes fill what the hashes don't: width - filled of them. Appending a char 0 times is fine. Return bar.ToString().",
                Solution = """
                    using System.Text;

                    Console.WriteLine(Bar(6, 10));
                    Console.WriteLine(Bar(0, 5));
                    Console.WriteLine(Bar(3, 3));

                    string Bar(int filled, int width)
                    {
                        var bar = new StringBuilder();
                        bar.Append('[').Append('#', filled).Append('-', width - filled).Append(']');
                        return bar.ToString();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The battle report",
                Prompt = """
                    Build the whole battle report in one StringBuilder, adding up each side's damage as you go, and print it with a single call. Make the dividers with `Append('-', 30)`. Don't call `Console.WriteLine` with text or an interpolated string: only with the builder. It should print:

                    ```
                    BATTLE REPORT
                    ------------------------------
                    1. Ayla slashes - 12 damage
                    2. Ghoul claws - 7 damage
                    3. Ayla stabs - 15 damage
                    ------------------------------
                    Ayla dealt 27, the ghoul dealt 7
                    ```
                    """,
                StarterCode = """
                    using System.Text;

                    string[] attackers = ["Ayla", "Ghoul", "Ayla"];
                    string[] verbs = ["slashes", "claws", "stabs"];
                    int[] damage = [12, 7, 15];

                    // Build the whole report in one StringBuilder, then print it once.
                    """,
                ExpectedOutput = "BATTLE REPORT\n------------------------------\n1. Ayla slashes - 12 damage\n2. Ghoul claws - 7 damage\n3. Ayla stabs - 15 damage\n------------------------------\nAyla dealt 27, the ghoul dealt 7",
                MustContain = ["new StringBuilder", "AppendLine(", "Append('-', 30)"],
                MustNotContain = ["Console.WriteLine(\"", "Console.WriteLine($", "Console.Write(\"", "Console.Write($"],
                Hint = "After the heading, report.Append('-', 30).AppendLine() draws a divider. In the loop, AppendLine($\"{i + 1}. ...\") adds a row, and an if adds the damage to Ayla's total or the ghoul's.",
                Solution = """
                    using System.Text;

                    string[] attackers = ["Ayla", "Ghoul", "Ayla"];
                    string[] verbs = ["slashes", "claws", "stabs"];
                    int[] damage = [12, 7, 15];

                    var report = new StringBuilder();
                    report.AppendLine("BATTLE REPORT");
                    report.Append('-', 30).AppendLine();

                    int byAyla = 0;
                    int byGhoul = 0;
                    for (int i = 0; i < attackers.Length; i++)
                    {
                        report.AppendLine($"{i + 1}. {attackers[i]} {verbs[i]} - {damage[i]} damage");
                        if (attackers[i] == "Ayla")
                        {
                            byAyla += damage[i];
                        }
                        else
                        {
                            byGhoul += damage[i];
                        }
                    }

                    report.Append('-', 30).AppendLine();
                    report.Append($"Ayla dealt {byAyla}, the ghoul dealt {byGhoul}");
                    Console.WriteLine(report);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.8.d1",
                Prompt = "Should print `The torch gutters.` The compiler says **CS0246**: The type or namespace name 'StringBuilder' could not be found (are you missing a using directive or an assembly reference?).",
                BrokenCode = """
                    var log = new StringBuilder();
                    log.Append("The torch gutters.");
                    Console.WriteLine(log);
                    """,
                ExpectedOutput = "The torch gutters.",
                Hint = "StringBuilder lives in a namespace that isn't one of the implicit usings.",
                Solution = """
                    using System.Text;

                    var log = new StringBuilder();
                    log.Append("The torch gutters.");
                    Console.WriteLine(log);
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.8.d2",
                Prompt = "Should print `WOLF HOWLS`. The compiler says **CS0029**: Cannot implicitly convert type 'System.Text.StringBuilder' to 'string'.",
                BrokenCode = """
                    using System.Text;

                    var log = new StringBuilder();
                    log.Append("Wolf").Append(" howls");
                    string text = log;
                    Console.WriteLine(text.ToUpper());
                    """,
                ExpectedOutput = "WOLF HOWLS",
                Hint = "A builder isn't a string. Ask it for the finished string.",
                Solution = """
                    using System.Text;

                    var log = new StringBuilder();
                    log.Append("Wolf").Append(" howls");
                    string text = log.ToString();
                    Console.WriteLine(text.ToUpper());
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.8.d3",
                Prompt = "Should print `Ayla: 20 HP` and then `Bram: 15 HP`. The second line comes out as `Ayla: 20 HPBram: 15 HP`.",
                BrokenCode = """
                    using System.Text;

                    string[] names = ["Ayla", "Bram"];
                    int[] hp = [20, 15];

                    var line = new StringBuilder();
                    for (int i = 0; i < names.Length; i++)
                    {
                        line.Append(names[i]).Append(": ").Append(hp[i]).Append(" HP");
                        Console.WriteLine(line);
                    }
                    """,
                ExpectedOutput = "Ayla: 20 HP\nBram: 15 HP",
                Hint = "The same builder is reused on every pass, and it still holds the last line. Empty it before building the next one.",
                Solution = """
                    using System.Text;

                    string[] names = ["Ayla", "Bram"];
                    int[] hp = [20, 15];

                    var line = new StringBuilder();
                    for (int i = 0; i < names.Length; i++)
                    {
                        line.Clear();
                        line.Append(names[i]).Append(": ").Append(hp[i]).Append(" HP");
                        Console.WriteLine(line);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is a StringBuilder quicker than `+=` for building a long text in a loop?",
                null,
                ["It adds to its own spare room instead of copying all the text into a new string each time", "It compresses the text", "It skips the chars you don't print", "It isn't: += is always quicker"],
                0,
                "Each += copies everything so far. A builder copies each char in once, and out once at ToString."),
            new QuizQuestion(
                "Which using does StringBuilder need?",
                null,
                ["using System.Text;", "using System.Globalization;", "using System.Strings;", "None: it's an implicit using"],
                0,
                "Without it, the compiler reports CS0246."),
            new QuizQuestion(
                "What lets you write `sb.Append(\"a\").Append(\"b\")`?",
                null,
                ["Append hands back the builder itself", "Append returns a new string", "The compiler joins the calls into one", "Chaining only works on strings"],
                0,
                "Each call returns the same builder, so the next call carries on adding to it."),
            new QuizQuestion(
                "How do you get an ordinary string out of a StringBuilder?",
                null,
                ["Call ToString()", "Assign it to a string variable", "Use (string)sb", "Read its Length"],
                0,
                "string text = sb; is CS0029. sb.ToString() makes the finished string."),
            new QuizQuestion(
                "When is `+` the better choice?",
                null,
                ["A few pieces joined in one expression", "Thousands of lines in a loop", "Building a map row by row", "Never: always use a StringBuilder"],
                0,
                "For a handful of pieces, + and interpolation are clearer and just as quick."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.8.c1", "What is a StringBuilder?", "Text you can change: Append, Insert, Remove and Replace change it in place, and ToString() makes the finished string. It needs using System.Text;."),
            new RecapCard("1.12.8.c2", "When should you use a StringBuilder?", "When building text in a loop or from many pieces. For a few pieces in one expression, + or $\"...\" is fine."),
            new RecapCard("1.12.8.c3", "Why can Append calls be chained?", "Append and AppendLine hand back the builder itself, so log.Append(\"a\").Append(1) keeps adding to one builder."),
            new RecapCard("1.12.8.c4", "How do you reuse a builder for a new line?", "Call Clear(), or set Length to 0. Otherwise it still holds the old text."),
        ],
    };

    private static LessonContent CharMethods() => new()
    {
        LessonId = "1.12.9",
        Concept = """
            A string is a row of chars (lesson 1.3.7), and lots of text jobs come down to asking about one char at a time. Is this a letter? A digit? A space? A capital? The `char` type has a set of **static methods** that answer, called on `char` itself, like `string.IsNullOrEmpty`: `char.IsDigit(c)`.

            Picture a gem appraiser at a market stall. Hand her one stone and she tells you what it is: ruby, glass or plain quartz. She can also cut it into a different shape for you. She only ever looks at one stone, so to sort a whole sack you hand them over one by one, in a loop.

            **Questions,** each answered with a bool:

            - `char.IsLetter(c)`: a letter from any alphabet, such as `a`, `Z`, `é` or `Ω`.
            - `char.IsDigit(c)`: a decimal digit, from any writing system.
            - `char.IsLetterOrDigit(c)`: either of those.
            - `char.IsWhiteSpace(c)`: a space, a tab, a line break, or one of Unicode's rarer spaces.
            - `char.IsUpper(c)` and `char.IsLower(c)`: a capital or a small letter.
            - `char.IsPunctuation(c)`: `.`, `,`, `!`, `?`, `'`, `-` and their friends.
            - `char.IsSymbol(c)`: `+`, `=`, `$`, `<` and the like.

            **ASCII only.** `IsLetter` and `IsDigit` know every writing system, so `char.IsDigit('٣')`, the Arabic-Indic three, is true. When you only want `0` to `9`, or plain English letters, use `char.IsAsciiDigit(c)`, `char.IsAsciiLetter(c)` and `char.IsAsciiLetterOrDigit(c)`. `char.IsBetween(c, 'a', 'f')` checks a range of codes, both ends included.

            **Changing case.** `char.ToUpper(c)` and `char.ToLower(c)` return a new char, and the char you passed in doesn't change, so keep the answer. Chars with no capital, such as digits and punctuation, come back as they were. Like the string versions, they follow the current culture; `char.ToUpperInvariant(c)` and `char.ToLowerInvariant(c)` don't (lesson 1.12.7).

            **Digits as numbers.** The char `'7'` is code 55, not the number 7. The ASCII digits sit in order, `'0'` to `'9'` as codes 48 to 57, so `c - '0'` turns a digit char into its value: `'7' - '0'` is 7. Only do it after checking `char.IsAsciiDigit(c)`. `char.GetNumericValue(c)` works for any digit and gives a double, or -1 for a char that isn't a number.

            **A string and a position.** Most of these methods also take a string and an index: `char.IsDigit(id, 2)` checks `id[2]`.

            **Chars into strings.** A char and a string join with `+` into a string, so `char.ToUpper(name[0]) + name[1..]` capitalises a name. (Two chars on their own add up as numbers, as lesson 1.3.7 warned.)

            **Common errors:**

            - **CS1503**: Argument 1: cannot convert from 'string' to 'char', from `char.IsDigit("7")`, or from passing a range like `text[^1..]` where an index, `text[^1]`, belongs. Double quotes or a range make a string; single quotes or an index make a char.
            - Adding a digit char as if it were its value: `total += c` adds 55 for `'7'`. Subtract `'0'` first.
            - `char.ToUpper(c);` on its own line: the answer is thrown away.
            - Accepting digits from other scripts with `IsDigit` and then using `c - '0'` on them, which gives nonsense. Check with `IsAsciiDigit`.
            """,
        UnderTheHood = """
            **Every char has a category.** The Unicode standard puts every character in a **category**: upper-case letter, lower-case letter, decimal digit, space separator, dash punctuation, maths symbol and about two dozen more. `char.GetUnicodeCategory(c)` tells you which. `IsLetter` checks for any of the letter categories, `IsDigit` for the decimal digit one, `IsPunctuation` for the punctuation ones, and so on.

            **Built in, not cultural.** The category table is built into .NET, so these questions give the same answers on every phone, whatever its language. Only the case-changing methods consult the culture.

            **Fast for ASCII.** Most game text is ASCII, so for codes below 128 the answers come from a small table, and the ASCII-only methods are a single range check.

            **IsDigit and IsNumber.** `IsDigit` means decimal digits, which exist in many scripts. `char.IsNumber` is wider still: it also says yes to chars like `½`, `²` and Roman numerals. For game input, you almost always want `IsAsciiDigit`.

            **Why c - '0' works.** C# turns both chars into ints and subtracts the codes: `'7' - '0'` is 55 − 48, which is 7, an int. Going back works the same way: `(char)('0' + 7)` is `'7'`.

            **One char isn't always one character.** A char holds 16 bits, so characters beyond U+FFFF, including most emoji, are stored as two chars, a surrogate pair (lesson 1.3.7), and lesson 1.12.11 shows how to work with them. Ask `IsLetter` about half of a pair and the answer is false. `char.IsSurrogate(c)` spots them.
            """,
        Examples =
        [
            new WorkedExample(
                "What kind of char is it?",
                """
                string sample = "Ash 7!";

                foreach (char c in sample)
                {
                    string kind = char.IsUpper(c) ? "a capital"
                        : char.IsLower(c) ? "a small letter"
                        : char.IsDigit(c) ? "a digit"
                        : char.IsWhiteSpace(c) ? "whitespace"
                        : char.IsPunctuation(c) ? "punctuation"
                        : "something else";
                    Console.WriteLine($"'{c}' is {kind}");
                }
                """,
                """
                The loop hands each char to a chain of questions, and the first `true` decides. Each `?:` (lesson 1.7.4) tries the next question only when the one before it said no.

                It prints `'A' is a capital`, `'s' is a small letter`, `'h' is a small letter`, `' ' is whitespace`, `'7' is a digit` and `'!' is punctuation`.

                Add a `+` to the sample: none of the questions match it, so it's `something else`. Add `char.IsSymbol(c) ? "a symbol"` to the chain and try again.
                """),
            new WorkedExample(
                "Checking a hero's name",
                """
                string[] names = ["Ayla", "bram", "Cole7", "Isolde Vane"];

                foreach (string name in names)
                {
                    Console.WriteLine($"{name}: {Check(name)}");
                }

                string Check(string name)
                {
                    if (!char.IsUpper(name[0]))
                    {
                        return "must start with a capital";
                    }
                    foreach (char c in name)
                    {
                        if (!char.IsLetter(c) && c != ' ')
                        {
                            return $"'{c}' isn't allowed";
                        }
                    }
                    return "ok";
                }
                """,
                """
                `Check` returns at the first broken rule, a guard clause (lesson 1.7.8) for each.

                - `Ayla: ok`.
                - `bram: must start with a capital`: `char.IsUpper('b')` is false.
                - `Cole7: '7' isn't allowed`: the loop finds a char that's neither a letter nor a space.
                - `Isolde Vane: ok`: the space is allowed.

                Try the name `Émile`: `IsUpper` and `IsLetter` both know É, so it's fine. Swap `char.IsLetter` for `char.IsAsciiLetter` and it isn't.
                """),
            new WorkedExample(
                "Digits into numbers",
                """
                string id = "Z04-Q012";

                int zone = (id[1] - '0') * 10 + (id[2] - '0');
                Console.WriteLine($"Zone {zone}");

                Console.WriteLine('7' - '0');
                Console.WriteLine((int)'7');
                Console.WriteLine(char.GetNumericValue('7'));
                Console.WriteLine(char.GetNumericValue('x'));
                """,
                """
                A digit char is a code, and subtracting `'0'` turns it into the digit's value.

                - `id[1]` is `'0'` and `id[2]` is `'4'`, so the zone is 0 × 10 + 4: `Zone 4`.
                - `'7' - '0'` is `7`, while `(int)'7'` shows the code itself: `55`.
                - `GetNumericValue('7')` gives `7` too, as a double.
                - `GetNumericValue('x')` gives `-1`: x isn't a number.

                Change the id to `Z14-Q012` and the zone becomes 14.
                """),
            new WorkedExample(
                "Capitals one char at a time",
                """
                string typed = "grey wolf pelt";
                char[] letters = typed.ToCharArray();

                bool startOfWord = true;
                for (int i = 0; i < letters.Length; i++)
                {
                    if (startOfWord)
                    {
                        letters[i] = char.ToUpper(letters[i]);
                    }
                    startOfWord = char.IsWhiteSpace(letters[i]);
                }

                Console.WriteLine(new string(letters));
                """,
                """
                `startOfWord` remembers whether the previous char was whitespace.

                - It starts `true`, so the first letter becomes a capital.
                - After each char, it becomes `true` only if that char was whitespace, so the char after a space is the next to get a capital.
                - `char.ToUpper` returns the new char, and the code stores it back in the array (lesson 1.12.1).

                It prints `Grey Wolf Pelt`. This is the idea behind `ToTitleCase` (lesson 1.12.7), minus its rule about words already in capitals.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(char.IsLetter('7'));
                """,
                "What does this print?",
                ["False", "True", "7", "Nothing: IsLetter only takes letters"],
                0,
                "'7' is a digit, not a letter. IsLetter takes any char and answers yes or no."),
            new PredictQuestion(
                """
                Console.WriteLine('9' - '0' + 1);
                """,
                "What does this print?",
                ["10", "91", "58", "9 - 0 + 1"],
                0,
                "'9' - '0' is the difference of their codes, 57 - 48, which is 9. Then 9 + 1 is 10."),
            new PredictQuestion(
                """
                Console.WriteLine(char.ToUpper('a') + "sh");
                """,
                "What does this print?",
                ["Ash", "ash", "65sh", "Nothing: you can't add a char and a string"],
                0,
                "ToUpper gives the char 'A', and a char joined to a string with + makes a string."),
            new PredictQuestion(
                """
                char three = '٣';
                Console.WriteLine(char.IsDigit(three) + " " + char.IsAsciiDigit(three));
                """,
                "U+0663 is ٣, the Arabic-Indic digit three. What does this print?",
                ["True False", "False False", "True True", "False True"],
                0,
                "IsDigit knows the digits of every writing system. IsAsciiDigit only says yes to 0 to 9."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the digits",
                Prompt = "Count the digits in the note with `char.IsDigit`, so the program prints `Digits: 5`.",
                StarterCode = """
                    string note = "Room 12, chest 3, key 45";
                    int digits = 0;

                    // Count the digits in note.

                    Console.WriteLine($"Digits: {digits}");
                    """,
                ExpectedOutput = "Digits: 5",
                MustContain = ["char.IsDigit("],
                MustNotContain = ["Digits: 5", "digits = 5"],
                Hint = "foreach (char c in note), and add 1 to digits whenever char.IsDigit(c) is true.",
                Solution = """
                    string note = "Room 12, chest 3, key 45";
                    int digits = 0;

                    foreach (char c in note)
                    {
                        if (char.IsDigit(c))
                        {
                            digits++;
                        }
                    }

                    Console.WriteLine($"Digits: {digits}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.9.e2",
                Tier = ExerciseTier.Core,
                Title = "A capital first",
                Prompt = "Rewrite `Capitalised` so it returns the word with its first char made a capital by `char.ToUpper(word[0])`, joined to the rest with `+`. The program should print `Wren`, `Ashford` and `Bram`.",
                StarterCode = """
                    Console.WriteLine(Capitalised("wren"));
                    Console.WriteLine(Capitalised("ashford"));
                    Console.WriteLine(Capitalised("Bram"));

                    string Capitalised(string word) => word;
                    """,
                ExpectedOutput = "Wren\nAshford\nBram",
                MustContain = ["char.ToUpper(word[0])"],
                MustNotContain = ["[..1]", "ToUpper()"],
                Hint = "word[1..] is everything after the first char. A char + a string makes a string.",
                Solution = """
                    Console.WriteLine(Capitalised("wren"));
                    Console.WriteLine(Capitalised("ashford"));
                    Console.WriteLine(Capitalised("Bram"));

                    string Capitalised(string word) => char.ToUpper(word[0]) + word[1..];
                    """,
            },
            new Exercise
            {
                Id = "1.12.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Letters only",
                Prompt = "The player's name arrived with junk in it. Keep only the letters, checked with `char.IsLetter`, so the program prints `[Ayla]`.",
                StarterCode = """
                    string typed = "  Ay!la_7 ";
                    string clean = "";

                    // Keep only the letters.

                    Console.WriteLine($"[{clean}]");
                    """,
                ExpectedOutput = "[Ayla]",
                MustContain = ["char.IsLetter("],
                MustNotContain = ["Ayla"],
                Hint = "Loop through typed. When char.IsLetter(c) is true, add it: clean += c; (for a few chars, += is fine).",
                Solution = """
                    string typed = "  Ay!la_7 ";
                    string clean = "";

                    foreach (char c in typed)
                    {
                        if (char.IsLetter(c))
                        {
                            clean += c;
                        }
                    }

                    Console.WriteLine($"[{clean}]");
                    """,
            },
            new Exercise
            {
                Id = "1.12.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Every vowel counts",
                Prompt = "The count misses the capital `E` and `A`, because `\"aeiou\"` only holds small letters. Check `char.ToLower(c)` instead of `c`, so the program prints `Vowels: 6`.",
                StarterCode = """
                    string name = "Emberfall Awaits";
                    int vowels = 0;

                    foreach (char c in name)
                    {
                        if ("aeiou".Contains(c))
                        {
                            vowels++;
                        }
                    }
                    Console.WriteLine($"Vowels: {vowels}");
                    """,
                ExpectedOutput = "Vowels: 6",
                MustContain = ["char.ToLower(c)"],
                MustNotContain = ["AEIOU", "ToLower()"],
                Hint = "\"aeiou\".Contains(char.ToLower(c)) asks about the small-letter version of each char.",
                Solution = """
                    string name = "Emberfall Awaits";
                    int vowels = 0;

                    foreach (char c in name)
                    {
                        if ("aeiou".Contains(char.ToLower(c)))
                        {
                            vowels++;
                        }
                    }
                    Console.WriteLine($"Vowels: {vowels}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Who's shouting?",
                Prompt = "Write `bool IsShout(string line)`: a line is a shout when it has at least one letter and every letter in it is a capital. Use `char.IsLetter` and `char.IsUpper`. The program should print `RUN!: True`, `Run!: False`, `123!: False` and `WATCH OUT, WREN!: True`.",
                StarterCode = """
                    string[] lines = ["RUN!", "Run!", "123!", "WATCH OUT, WREN!"];

                    foreach (string line in lines)
                    {
                        Console.WriteLine($"{line}: {IsShout(line)}");
                    }

                    // Write IsShout here.
                    """,
                ExpectedOutput = "RUN!: True\nRun!: False\n123!: False\nWATCH OUT, WREN!: True",
                MustContain = ["bool IsShout(string line)", "char.IsLetter(", "char.IsUpper("],
                MustNotContain = ["ToUpper"],
                Hint = "Keep a bool hasLetter. For each letter: if it isn't upper case, return false straight away; otherwise set hasLetter. After the loop, return hasLetter, so 123! isn't a shout.",
                Solution = """
                    string[] lines = ["RUN!", "Run!", "123!", "WATCH OUT, WREN!"];

                    foreach (string line in lines)
                    {
                        Console.WriteLine($"{line}: {IsShout(line)}");
                    }

                    bool IsShout(string line)
                    {
                        bool hasLetter = false;
                        foreach (char c in line)
                        {
                            if (char.IsLetter(c))
                            {
                                if (!char.IsUpper(c))
                                {
                                    return false;
                                }
                                hasLetter = true;
                            }
                        }
                        return hasLetter;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Read the number",
                Prompt = "Write `int Number(string text)`, which reads every ASCII digit in the text, in order, as one number, without `Parse`. Check each char with `char.IsAsciiDigit`, and turn it into its value with `c - '0'`. The program should print `105`, `7` and `12`.",
                StarterCode = """
                    Console.WriteLine(Number("Q105"));
                    Console.WriteLine(Number("Z07"));
                    Console.WriteLine(Number("lvl 12"));

                    // Write Number here.
                    """,
                ExpectedOutput = "105\n7\n12",
                MustContain = ["int Number(string text)", "char.IsAsciiDigit(", "- '0'"],
                MustNotContain = ["Parse"],
                Hint = "Start at 0. For each digit, value = value * 10 + (c - '0'). Reading 1, 0, 5 gives 1, then 10, then 105.",
                Solution = """
                    Console.WriteLine(Number("Q105"));
                    Console.WriteLine(Number("Z07"));
                    Console.WriteLine(Number("lvl 12"));

                    int Number(string text)
                    {
                        int value = 0;
                        foreach (char c in text)
                        {
                            if (char.IsAsciiDigit(c))
                            {
                                value = value * 10 + (c - '0');
                            }
                        }
                        return value;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Title case by hand",
                Prompt = "Write `string TitleCase(string text)`, which gives the first char of every word a capital with `char.ToUpper`. A word starts at the beginning of the text and after every whitespace char (`char.IsWhiteSpace`). The program should print `The Grey Wolf Of Ashford` and `A  Lantern`, keeping both spaces.",
                StarterCode = """
                    Console.WriteLine(TitleCase("the grey wolf of ashford"));
                    Console.WriteLine(TitleCase("a  lantern"));

                    // Write TitleCase here.
                    """,
                ExpectedOutput = "The Grey Wolf Of Ashford\nA  Lantern",
                MustContain = ["string TitleCase(string text)", "char.ToUpper(", "char.IsWhiteSpace("],
                MustNotContain = ["ToTitleCase"],
                Hint = "Copy the chars with ToCharArray(). Keep a bool that's true at the start and after whitespace; when it's true, store char.ToUpper of the char. Return new string(letters).",
                Solution = """
                    Console.WriteLine(TitleCase("the grey wolf of ashford"));
                    Console.WriteLine(TitleCase("a  lantern"));

                    string TitleCase(string text)
                    {
                        char[] letters = text.ToCharArray();
                        bool startOfWord = true;
                        for (int i = 0; i < letters.Length; i++)
                        {
                            if (startOfWord)
                            {
                                letters[i] = char.ToUpper(letters[i]);
                            }
                            startOfWord = char.IsWhiteSpace(letters[i]);
                        }
                        return new string(letters);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The name rules",
                Prompt = """
                    Write `string Check(string name)`, which returns `ok` or the first rule the name breaks, checked in this order:

                    1. From 3 to 12 chars long: otherwise `too short` or `too long`.
                    2. Starts with a capital letter: otherwise `must start with a capital`.
                    3. Going through the chars from the left, each must be a letter, a space or an apostrophe: otherwise `'3' isn't allowed`, with the char that broke it.
                    4. At the same time, never two spaces in a row: otherwise `two spaces in a row`.

                    The program should print:

                    ```
                    Ayla: ok
                    Al: too short
                    Bartholomew Stone: too long
                    bram: must start with a capital
                    Cole 3: '3' isn't allowed
                    Isolde  Vane: two spaces in a row
                    Mara O'Dell: ok
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Al", "Bartholomew Stone", "bram", "Cole 3", "Isolde  Vane", "Mara O'Dell"];

                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: {Check(name)}");
                    }

                    // Write Check here.
                    """,
                ExpectedOutput = "Ayla: ok\nAl: too short\nBartholomew Stone: too long\nbram: must start with a capital\nCole 3: '3' isn't allowed\nIsolde  Vane: two spaces in a row\nMara O'Dell: ok",
                MustContain = ["string Check(string name)", "char.IsUpper(", "char.IsLetter("],
                Hint = "Return as soon as a rule is broken. In a for loop over the indexes, check the char first; then, if it's a space and i > 0, check whether name[i - 1] is a space too. An apostrophe char is written '\\''.",
                Solution = """
                    string[] names = ["Ayla", "Al", "Bartholomew Stone", "bram", "Cole 3", "Isolde  Vane", "Mara O'Dell"];

                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: {Check(name)}");
                    }

                    string Check(string name)
                    {
                        if (name.Length < 3)
                        {
                            return "too short";
                        }
                        if (name.Length > 12)
                        {
                            return "too long";
                        }
                        if (!char.IsUpper(name[0]))
                        {
                            return "must start with a capital";
                        }
                        for (int i = 0; i < name.Length; i++)
                        {
                            char c = name[i];
                            if (!char.IsLetter(c) && c != ' ' && c != '\'')
                            {
                                return $"'{c}' isn't allowed";
                            }
                            if (c == ' ' && i > 0 && name[i - 1] == ' ')
                            {
                                return "two spaces in a row";
                            }
                        }
                        return "ok";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.9.d1",
                Prompt = "Should print `Room number found: 7`. The compiler says **CS1503**: Argument 1: cannot convert from 'string' to 'char'.",
                BrokenCode = """
                    string room = "Room 7";

                    if (char.IsDigit(room[^1..]))
                    {
                        Console.WriteLine($"Room number found: {room[^1]}");
                    }
                    """,
                ExpectedOutput = "Room number found: 7",
                Hint = "A range gives a string, even a one-char string. IsDigit wants a char, which an index gives.",
                Solution = """
                    string room = "Room 7";

                    if (char.IsDigit(room[^1]))
                    {
                        Console.WriteLine($"Room number found: {room[^1]}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.9.d2",
                Prompt = "Three dice rolled 2, 4 and 6, saved as the text `246`. This should print `Total: 12`. It prints `Total: 156`.",
                BrokenCode = """
                    string rolls = "246";
                    int total = 0;

                    foreach (char c in rolls)
                    {
                        total += c;
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
                ExpectedOutput = "Total: 12",
                Hint = "156 is 50 + 52 + 54: the codes of the chars, not their values. What turns '2' into 2?",
                Solution = """
                    string rolls = "246";
                    int total = 0;

                    foreach (char c in rolls)
                    {
                        total += c - '0';
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.9.d3",
                Prompt = "Should print `Wren`. It prints `wren`, with no error.",
                BrokenCode = """
                    char[] letters = "wren".ToCharArray();
                    char.ToUpper(letters[0]);
                    Console.WriteLine(new string(letters));
                    """,
                ExpectedOutput = "Wren",
                Hint = "char.ToUpper returns a new char. Where does this code put it?",
                Solution = """
                    char[] letters = "wren".ToCharArray();
                    letters[0] = char.ToUpper(letters[0]);
                    Console.WriteLine(new string(letters));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is `char.IsLetter('é')`?",
                null,
                ["True", "False", "'e'", "It throws, because é isn't ASCII"],
                0,
                "IsLetter knows the letters of every alphabet. char.IsAsciiLetter('é') would be false."),
            new QuizQuestion(
                "How do you turn the char `'7'` into the int 7?",
                null,
                ["'7' - '0'", "(int)'7'", "'7' + 0", "char.ToUpper('7')"],
                0,
                "(int)'7' is its code, 55. Subtracting the code of '0', 48, leaves 7."),
            new QuizQuestion(
                "What's the difference between `char.IsDigit` and `char.IsAsciiDigit`?",
                null,
                ["IsDigit accepts digits from every writing system; IsAsciiDigit only 0 to 9", "They're the same", "IsAsciiDigit also accepts letters", "IsDigit only works on strings"],
                0,
                "For game input that you'll turn into numbers, IsAsciiDigit is the safe one."),
            new QuizQuestion(
                "After `char c = 'a'; char.ToUpper(c);`, what is `c`?",
                null,
                ["'a'", "'A'", "65", "An empty char"],
                0,
                "ToUpper returns the capital and leaves c alone. Write c = char.ToUpper(c); to keep it."),
            new QuizQuestion(
                "What is `char.IsWhiteSpace('\\t')`?",
                null,
                ["True", "False", "4", "It doesn't compile"],
                0,
                "A tab is whitespace, like a space or a line break."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.9.c1", "How do you ask what kind of char c is?", "Static methods on char: char.IsLetter(c), IsDigit, IsWhiteSpace, IsUpper, IsLower, IsPunctuation. Each returns a bool."),
            new RecapCard("1.12.9.c2", "How do you turn a digit char into its value?", "c - '0', after checking char.IsAsciiDigit(c). '7' - '0' is 7."),
            new RecapCard("1.12.9.c3", "IsDigit or IsAsciiDigit?", "IsDigit accepts digits from every writing system. IsAsciiDigit only accepts 0 to 9, which is what c - '0' needs."),
            new RecapCard("1.12.9.c4", "How do you make a char a capital?", "c = char.ToUpper(c); keeps the answer. char.ToUpperInvariant(c) ignores the culture."),
        ],
    };

    private static LessonContent StringPerformance() => new()
    {
        LessonId = "1.12.10",
        Concept = """
            Most string code is fast enough without a second thought. A few habits, though, waste huge amounts of work once they're inside a loop that runs thousands of times, and a text game has plenty of those: logs, maps, tables, parsers. This lesson collects the habits worth having, so your code is quick by default.

            Think of a copyist in a monastery who, every time a sentence is added to a chronicle, writes out the whole chronicle again on fresh parchment. After a hundred sentences, he's copied thousands. The fix isn't to write faster; it's to stop copying what's already written.

            **1. Build in loops with a StringBuilder** (lesson 1.12.8), or with `string.Join` when you have an array. `text += line` copies all the text so far on every pass, so the work grows with the square of the length: twice the lines, four times the copying.

            **2. One expression is fine.** `a + b + c` or `$"{name} hits for {damage}"` makes just one new string. Don't swap a clear one-liner for a StringBuilder; it only pays off across many separate steps.

            **3. Compare without copies.** `a.ToLower() == b.ToLower()` makes two new strings to answer one yes-or-no question. `string.Equals(a, b, StringComparison.OrdinalIgnoreCase)` makes none (lesson 1.12.6).

            **4. Use ordinal for program text.** Cultural comparisons follow a language's rules and are much slower. Commands, ids and keys don't need them.

            **5. Search for a char when you mean a char.** `IndexOf(':')` is always ordinal and very quick; `IndexOf(":")` is a cultural search for a one-char string.

            **6. Do the work once.** Splitting the same row, or lower-casing the same search word, inside a loop repeats work whose answer never changes. Do it before the loop and keep the answer.

            **7. Repeat a char with new string.** `new string('=', 30)` makes the divider in one go, with no loop at all.

            **Clarity first.** These habits cost nothing in readability, so use them everywhere. Beyond them, don't contort your code for speed until you've measured a real problem: unit 13.4 shows how to measure properly.

            **Common errors:** slow code compiles and runs, so there's no error code to look up. The signs are a game that stutters while it builds text, or a program that runs so long Sharpen stops it: `The program ran for over 10 seconds.`
            """,
        UnderTheHood = """
            **What a + chain compiles to.** The compiler turns `a + b + c + d` into a single call, `string.Concat(a, b, c, d)`, which adds up the lengths, makes one string of that size and copies each piece in. So a chain of `+` in one expression is one new string, however long the chain.

            **What += in a loop does.** Each pass is its own expression, so each pass makes its own new string: the old text plus the new line. Building 1,000 lines of 20 chars copies 20 chars, then 40, then 60, and so on up to 20,000: about 10 million chars, for 20,000 chars of text. Ten times the lines means about a hundred times the copying.

            **Interpolation is clever too.** Since C# 10, `$"..."` writes its pieces into a borrowed buffer and makes one string at the end. It doesn't need to turn each number into a string of its own first.

            **Garbage.** Every string you stop using becomes garbage, and the garbage collector (lesson 1.11.9) has to find it and free its memory. A loop that makes thousands of throwaway strings makes the collector run more often, and in a game that can show up as a stutter. Unit 13.2 looks at this in depth.

            **Why ordinal is faster.** An ordinal comparison compares numbers, many chars at a time. A cultural one asks ICU to apply a language's rules for accents, case and special characters. For text the player never sees, that's work for nothing.

            **Literals are free.** The same literal written twice is one string object, created once (lesson 1.12.1), so `"north"` inside a loop costs nothing on each pass. It's strings made while the program runs that cost.

            **Further on.** Spans (unit 13.3) can look at part of a string without copying it at all, and lesson 13.3.11 returns to string performance with them.
            """,
        Examples =
        [
            new WorkedExample(
                "Counting the copies",
                """
                using System.Text;

                string line = "The wolf circles.\n";
                int lines = 1000;

                long copiedByPlus = 0;
                string text = "";
                for (int i = 0; i < lines; i++)
                {
                    text += line;
                    copiedByPlus += text.Length;
                }

                var builder = new StringBuilder();
                for (int i = 0; i < lines; i++)
                {
                    builder.Append(line);
                }
                string built = builder.ToString();

                Console.WriteLine($"Same text: {text == built}");
                Console.WriteLine($"+= copied {copiedByPlus:N0} chars");
                Console.WriteLine($"StringBuilder copied {built.Length * 2:N0} chars");
                """,
                """
                Both loops build the same 18,000 chars. The program counts how much copying each one does.

                - Each `+=` makes a new string as long as all the text so far, so it copies `text.Length` chars. Adding those up gives `9,009,000`.
                - The builder copies each char in once, and `ToString` copies each one out once: `36,000`.

                That's about 250 times the work, for the same text. Change `lines` to 2000: the builder's count doubles, but the `+=` count roughly quadruples.
                """),
            new WorkedExample(
                "Join instead of a loop",
                """
                string[] loot = ["Wolf Pelt", "Rusty Dagger", "3 Copper", "Torn Map"];

                string slow = "";
                for (int i = 0; i < loot.Length; i++)
                {
                    if (i > 0)
                    {
                        slow += ", ";
                    }
                    slow += loot[i];
                }

                string quick = string.Join(", ", loot);

                Console.WriteLine(slow);
                Console.WriteLine(quick);
                Console.WriteLine(slow == quick);
                """,
                """
                Both make `Wolf Pelt, Rusty Dagger, 3 Copper, Torn Map`, and the last line prints `True`: it's the same text.

                - The loop needs an `if` to keep the separator off the front, and it runs `+=` seven times for four items, each one after the first building a new, longer string.
                - `string.Join` adds up the lengths first, makes one string, and copies each piece in once.

                The Join is shorter, clearer and quicker. When the pieces are already in an array, it's the first thing to reach for.
                """),
            new WorkedExample(
                "Questions without copies",
                """
                string[] lines = ["A wolf howls.", "The WOLF circles.", "Rain falls.", "wolves gather."];
                string word = "wolf";

                int found = 0;
                foreach (string line in lines)
                {
                    if (line.Contains(word, StringComparison.OrdinalIgnoreCase))
                    {
                        found++;
                    }
                }
                Console.WriteLine($"{found} lines mention a {word}");

                string row = "Bram:Warrior:12";
                int colon = row.IndexOf(':');
                Console.WriteLine($"Name: {row[..colon]}");
                """,
                """
                Two habits in one program.

                - `Contains` with `OrdinalIgnoreCase` answers each question without making a string. The common alternative, `line.ToLower().Contains(word)`, makes a lower-case copy of every line just to throw it away. `wolves` doesn't contain `wolf`, so it prints `2 lines mention a wolf`.
                - `IndexOf(':')` searches for a char, which is always an exact, ordinal search: `Name: Bram`.

                Neither habit makes the code any harder to read, which is why they're worth having everywhere.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string a = "Ash";
                string b = "en";
                string c = "vale";
                string place = a + b + c;
                """,
                "How many new strings does the last line make?",
                ["One", "Two", "Three", "None"],
                0,
                "The compiler turns the whole chain into one string.Concat call, which makes one string of the right length."),
            new PredictQuestion(
                """
                string text = "";
                int copied = 0;
                for (int i = 0; i < 3; i++)
                {
                    text += "ab";
                    copied += text.Length;
                }
                Console.WriteLine(copied);
                """,
                "Each += copies the whole new string. What does this print?",
                ["12", "6", "8", "3"],
                0,
                "The three new strings are 2, 4 and 6 chars long: 2 + 4 + 6 is 12."),
            new PredictQuestion(
                """
                string divider = new string('-', 4) + new string('=', 2);
                Console.WriteLine(divider);
                """,
                "What does this print?",
                ["----==", "-=-=-=", "--==", "4-2="],
                0,
                "new string(c, n) repeats the char n times, and + joins the two pieces."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Waves without +=",
                Prompt = "This builds the wave list with `+=`, copying everything so far on every pass. Build it in a StringBuilder with `AppendLine` instead, and print it with `Console.Write`. The output stays the same, and the code must not use `+=`.",
                StarterCode = """
                    using System.Text;

                    string text = "";
                    for (int wave = 1; wave <= 4; wave++)
                    {
                        text += $"Wave {wave}: {wave * 2} wolves\n";
                    }
                    Console.Write(text);
                    """,
                ExpectedOutput = "Wave 1: 2 wolves\nWave 2: 4 wolves\nWave 3: 6 wolves\nWave 4: 8 wolves",
                MustContain = ["new StringBuilder", "AppendLine("],
                MustNotContain = ["+="],
                Hint = "var text = new StringBuilder(); then text.AppendLine($\"Wave {wave}: {wave * 2} wolves\"); inside the loop.",
                Solution = """
                    using System.Text;

                    var text = new StringBuilder();
                    for (int wave = 1; wave <= 4; wave++)
                    {
                        text.AppendLine($"Wave {wave}: {wave * 2} wolves");
                    }
                    Console.Write(text);
                    """,
            },
            new Exercise
            {
                Id = "1.12.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Join the party",
                Prompt = "Replace the whole loop with one `string.Join` call, so the program still prints `Ayla, Bram, Cole, Isolde` but with no loop and no `+=`.",
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole", "Isolde"];

                    string line = "";
                    for (int i = 0; i < party.Length; i++)
                    {
                        if (i > 0)
                        {
                            line += ", ";
                        }
                        line += party[i];
                    }
                    Console.WriteLine(line);
                    """,
                ExpectedOutput = "Ayla, Bram, Cole, Isolde",
                MustContain = ["string.Join("],
                MustNotContain = ["+=", "for (", "foreach"],
                Hint = "string.Join(\", \", party) puts \", \" between the names and nothing at the ends.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Isolde"];

                    string line = string.Join(", ", party);
                    Console.WriteLine(line);
                    """,
            },
            new Exercise
            {
                Id = "1.12.10.e3",
                Tier = ExerciseTier.Core,
                Title = "No copies to compare",
                Prompt = "This works, but it makes a lower-case copy of the answer just to compare it. Compare with `string.Equals` and `StringComparison.OrdinalIgnoreCase` instead, without `ToLower` or `ToUpper`. The output stays the same.",
                StarterCode = """
                    Console.WriteLine("Rest or travel?");
                    string answer = Console.ReadLine() ?? "";

                    if (answer.ToLower() == "rest")
                    {
                        Console.WriteLine("You sleep until dawn.");
                    }
                    else
                    {
                        Console.WriteLine("You take the north road.");
                    }
                    """,
                Input = ["REST"],
                ExpectedOutput = "Rest or travel?\nYou sleep until dawn.",
                MustContain = ["StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["ToLower", "ToUpper"],
                Hint = "string.Equals(answer, \"rest\", StringComparison.OrdinalIgnoreCase) answers the same question with no new string.",
                Solution = """
                    Console.WriteLine("Rest or travel?");
                    string answer = Console.ReadLine() ?? "";

                    if (string.Equals(answer, "rest", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("You sleep until dawn.");
                    }
                    else
                    {
                        Console.WriteLine("You take the north road.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.10.e4",
                Tier = ExerciseTier.Core,
                Title = "A divider in one go",
                Prompt = "The loop builds a divider of 30 `=` signs one `+=` at a time. Make it in one step with `new string('=', 30)` instead. The output stays the same.",
                StarterCode = """
                    string divider = "";
                    for (int i = 0; i < 30; i++)
                    {
                        divider += "=";
                    }
                    Console.WriteLine(divider);
                    Console.WriteLine("THE INN OF THE SLEEPING FOX");
                    Console.WriteLine(divider);
                    """,
                ExpectedOutput = "==============================\nTHE INN OF THE SLEEPING FOX\n==============================",
                MustContain = ["new string('=', 30)"],
                MustNotContain = ["+=", "for ("],
                Hint = "new string(c, n) makes a string of n copies of the char c.",
                Solution = """
                    string divider = new string('=', 30);
                    Console.WriteLine(divider);
                    Console.WriteLine("THE INN OF THE SLEEPING FOX");
                    Console.WriteLine(divider);
                    """,
            },
            new Exercise
            {
                Id = "1.12.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Count the copies",
                Prompt = """
                    Find out what `+=` really costs. The loop adds a 10-char line 50 times. After each `+=`, add the new text's length to `copied`, because that's how many chars that `+=` copied. Then print how many chars a StringBuilder would copy instead: each char once in and once out, so twice the final length. Use the `N0` format. The program should print:

                    ```
                    += copied 12,750 chars
                    StringBuilder copied 1,000 chars
                    ```
                    """,
                StarterCode = """
                    string line = "Arrow hit.";
                    int copied = 0;
                    string text = "";

                    for (int i = 0; i < 50; i++)
                    {
                        text += line;
                        // Count what this += copied.
                    }

                    Console.WriteLine($"+= copied {copied:N0} chars");
                    // Print what a StringBuilder would copy.
                    """,
                ExpectedOutput = "+= copied 12,750 chars\nStringBuilder copied 1,000 chars",
                MustContain = ["copied += text.Length", "text.Length * 2"],
                MustNotContain = ["12,750", "12750", "1,000", "1000"],
                Hint = "Inside the loop, copied += text.Length;. After it, the final text is text.Length chars, and the builder copies each of them twice.",
                Solution = """
                    string line = "Arrow hit.";
                    int copied = 0;
                    string text = "";

                    for (int i = 0; i < 50; i++)
                    {
                        text += line;
                        copied += text.Length;
                    }

                    Console.WriteLine($"+= copied {copied:N0} chars");
                    Console.WriteLine($"StringBuilder copied {text.Length * 2:N0} chars");
                    """,
            },
            new Exercise
            {
                Id = "1.12.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A map built to size",
                Prompt = """
                    The map is 5 rows of 8 chars, each row ending in `'\n'`, so it needs exactly `rows * (columns + 1)` chars. Give the builder that much room from the start with `new StringBuilder(...)`, so it never has to grow. The last line proves it: the builder's `Capacity` should equal its `Length`. The program should print:

                    ```
                    ........
                    ........
                    ...@....
                    ........
                    ........
                    Length 45, capacity 45
                    ```
                    """,
                StarterCode = """
                    using System.Text;

                    int rows = 5;
                    int columns = 8;
                    var map = new StringBuilder();

                    for (int row = 0; row < rows; row++)
                    {
                        for (int column = 0; column < columns; column++)
                        {
                            map.Append(row == 2 && column == 3 ? '@' : '.');
                        }
                        map.Append('\n');
                    }

                    Console.Write(map);
                    Console.WriteLine($"Length {map.Length}, capacity {map.Capacity}");
                    """,
                ExpectedOutput = "........\n........\n...@....\n........\n........\nLength 45, capacity 45",
                MustContain = ["new StringBuilder(rows * (columns + 1))"],
                MustNotContain = ["45"],
                Hint = "new StringBuilder(capacity) starts with room for that many chars. Work the number out from rows and columns rather than typing it.",
                Solution = """
                    using System.Text;

                    int rows = 5;
                    int columns = 8;
                    var map = new StringBuilder(rows * (columns + 1));

                    for (int row = 0; row < rows; row++)
                    {
                        for (int column = 0; column < columns; column++)
                        {
                            map.Append(row == 2 && column == 3 ? '@' : '.');
                        }
                        map.Append('\n');
                    }

                    Console.Write(map);
                    Console.WriteLine($"Length {map.Length}, capacity {map.Capacity}");
                    """,
            },
            new Exercise
            {
                Id = "1.12.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Split once",
                Prompt = "The loop splits the same row three times, once per pass, though the answer never changes. Split it once, into `string[] fields`, before the loop, and use `fields[i]` inside. The output stays the same.",
                StarterCode = """
                    string row = "Grey Wolf,Beast,40";
                    string[] labels = ["Name", "Family", "HP"];

                    for (int i = 0; i < labels.Length; i++)
                    {
                        Console.WriteLine($"{labels[i]}: {row.Split(',')[i]}");
                    }
                    """,
                ExpectedOutput = "Name: Grey Wolf\nFamily: Beast\nHP: 40",
                MustContain = ["string[] fields = row.Split(',');", "fields[i]"],
                MustNotContain = ["Split(',')["],
                Hint = "Move the Split above the for loop and keep its answer in fields.",
                Solution = """
                    string row = "Grey Wolf,Beast,40";
                    string[] labels = ["Name", "Family", "HP"];

                    string[] fields = row.Split(',');
                    for (int i = 0; i < labels.Length; i++)
                    {
                        Console.WriteLine($"{labels[i]}: {fields[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The chronicle, done right",
                Prompt = """
                    This chronicle works, but every habit in it is a slow one: it lower-cases every command to compare it, and it builds the text with `+=`. Rewrite it with the good habits: a StringBuilder for the chronicle, and comparisons with `StringComparison.OrdinalIgnoreCase` (a helper like `bool Is(string typed, string word)` keeps it short). No `ToLower`, no `ToUpper` and no `+=`. Counting with `++` is fine.

                    The player types `fight`, `REST`, `travel`, `dance`, `Fight` and `quit`. The output stays:

                    ```
                    Day 1: You fought.
                    Day 2: You rested.
                    Day 3: You travelled.
                    Day 4: You hesitated.
                    Day 5: You fought.
                    Fights: 2, rests: 1, journeys: 1
                    ```
                    """,
                StarterCode = """
                    string chronicle = "";
                    int day = 0;
                    int fights = 0;
                    int rests = 0;
                    int journeys = 0;

                    while (true)
                    {
                        string command = (Console.ReadLine() ?? "quit").ToLower();
                        if (command == "quit")
                        {
                            break;
                        }

                        day++;
                        if (command == "fight")
                        {
                            chronicle += $"Day {day}: You fought.\n";
                            fights++;
                        }
                        else if (command == "rest")
                        {
                            chronicle += $"Day {day}: You rested.\n";
                            rests++;
                        }
                        else if (command == "travel")
                        {
                            chronicle += $"Day {day}: You travelled.\n";
                            journeys++;
                        }
                        else
                        {
                            chronicle += $"Day {day}: You hesitated.\n";
                        }
                    }

                    Console.Write(chronicle);
                    Console.WriteLine($"Fights: {fights}, rests: {rests}, journeys: {journeys}");
                    """,
                Input = ["fight", "REST", "travel", "dance", "Fight", "quit"],
                ExpectedOutput = "Day 1: You fought.\nDay 2: You rested.\nDay 3: You travelled.\nDay 4: You hesitated.\nDay 5: You fought.\nFights: 2, rests: 1, journeys: 1",
                MustContain = ["StringBuilder", "StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["ToLower", "ToUpper", "+="],
                Hint = "Start with using System.Text; and var chronicle = new StringBuilder();. Each += becomes chronicle.AppendLine($\"Day {day}: ...\"). Write bool Is(string typed, string word) => string.Equals(typed, word, StringComparison.OrdinalIgnoreCase); and test Is(command, \"fight\").",
                Solution = """
                    using System.Text;

                    var chronicle = new StringBuilder();
                    int day = 0;
                    int fights = 0;
                    int rests = 0;
                    int journeys = 0;

                    while (true)
                    {
                        string command = Console.ReadLine() ?? "quit";
                        if (Is(command, "quit"))
                        {
                            break;
                        }

                        day++;
                        if (Is(command, "fight"))
                        {
                            chronicle.AppendLine($"Day {day}: You fought.");
                            fights++;
                        }
                        else if (Is(command, "rest"))
                        {
                            chronicle.AppendLine($"Day {day}: You rested.");
                            rests++;
                        }
                        else if (Is(command, "travel"))
                        {
                            chronicle.AppendLine($"Day {day}: You travelled.");
                            journeys++;
                        }
                        else
                        {
                            chronicle.AppendLine($"Day {day}: You hesitated.");
                        }
                    }

                    Console.Write(chronicle);
                    Console.WriteLine($"Fights: {fights}, rests: {rests}, journeys: {journeys}");

                    bool Is(string typed, string word) => string.Equals(typed, word, StringComparison.OrdinalIgnoreCase);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.10.d1",
                Prompt = "This should print `Built 2,500,000 chars` almost at once. Instead it runs until Sharpen stops it: `The program ran for over 10 seconds.` There's no endless loop: it's just doing an enormous amount of copying.",
                BrokenCode = """
                    string log = "";
                    for (int i = 0; i < 500000; i++)
                    {
                        log += "Hit! ";
                    }
                    Console.WriteLine($"Built {log.Length:N0} chars");
                    """,
                ExpectedOutput = "Built 2,500,000 chars",
                Hint = "Each += copies the whole log so far, and the log gets very long. Build it in a StringBuilder, which never copies what it already holds, and take its Length at the end.",
                Solution = """
                    using System.Text;

                    var log = new StringBuilder();
                    for (int i = 0; i < 500000; i++)
                    {
                        log.Append("Hit! ");
                    }
                    Console.WriteLine($"Built {log.Length:N0} chars");
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.10.d2",
                Prompt = "Should print `Loot: Pelt, Fang, Claw`. It prints `Loot: Pelt, Fang, Claw,`, with a stray comma at the end.",
                BrokenCode = """
                    string[] loot = ["Pelt", "Fang", "Claw"];

                    string line = "Loot: ";
                    foreach (string item in loot)
                    {
                        line += item + ", ";
                    }
                    Console.WriteLine(line);
                    """,
                ExpectedOutput = "Loot: Pelt, Fang, Claw",
                Hint = "The loop puts a separator after every item, the last one included. Which method puts separators only between items, and makes one string while it's at it?",
                Solution = """
                    string[] loot = ["Pelt", "Fang", "Claw"];

                    string line = "Loot: " + string.Join(", ", loot);
                    Console.WriteLine(line);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does `text += line` in a long loop get so slow?",
                null,
                ["Each pass copies all the text so far into a new string", "+= checks the spelling of each line", "Strings get slower the more variables there are", "It doesn't: += is as quick as a StringBuilder"],
                0,
                "The copying grows with the square of the length: twice the lines, about four times the work."),
            new QuizQuestion(
                "How many new strings does `string s = a + b + c;` make?",
                null,
                ["One", "Two", "Three", "Four"],
                0,
                "The compiler turns the whole chain into one string.Concat call."),
            new QuizQuestion(
                "What's the quickest correct way to check a command ignoring case?",
                null,
                ["string.Equals(typed, \"look\", StringComparison.OrdinalIgnoreCase)", "typed.ToLower() == \"look\"", "typed.ToUpper() == \"LOOK\"", "string.Compare(typed.ToLower(), \"look\") == 0"],
                0,
                "It compares in place, with no new strings and no cultural rules."),
            new QuizQuestion(
                "When should you rewrite clear string code to make it faster?",
                null,
                ["When it runs many times in a loop, or you've measured a real problem", "Always, before anything else", "Only when it uses interpolation", "Never: string code can't be made faster"],
                0,
                "Good habits cost nothing. Beyond them, clarity comes first until a measurement says otherwise."),
            new QuizQuestion(
                "Why is `IndexOf(':')` a good habit?",
                null,
                ["Searching for a char is always ordinal and very quick", "It finds every colon at once", "It ignores case", "IndexOf(\":\") doesn't compile"],
                0,
                "IndexOf(\":\") searches for a one-char string with the culture's rules, which is slower and occasionally surprising."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.10.c1", "Why avoid += on strings in a long loop?", "Each pass copies all the text so far, so the work grows with the square of the length. Use a StringBuilder or string.Join."),
            new RecapCard("1.12.10.c2", "Is a + b + c slow?", "No. One expression compiles to one string.Concat call, which makes a single string."),
            new RecapCard("1.12.10.c3", "How do you compare ignoring case without making copies?", "string.Equals(a, b, StringComparison.OrdinalIgnoreCase), not a.ToLower() == b.ToLower()."),
            new RecapCard("1.12.10.c4", "What's the rule about work inside loops?", "Do work whose answer never changes, like splitting the same row or lower-casing the search word, once before the loop."),
        ],
    };

    private static LessonContent TextEncoding() => new()
    {
        LessonId = "1.12.11",
        Concept = """
            Inside your program, a string is a row of chars, each a 16-bit number (lesson 1.3.7). But files, save games and anything passed between programs hold **bytes**: numbers from 0 to 255 (lesson 1.3.3). An **encoding** is the rule for turning chars into bytes and back again. The one to use is **UTF-8**, the standard encoding for text almost everywhere.

            Think of a cipher book shared by a scout and her captain. She writes her report in code; he decodes it with his copy of the book. If he picks up the wrong book, the report comes out as gibberish, even though not a single mark was lost. The bytes are the coded report, and the encoding is the book.

            **UTF-8 uses 1 to 4 bytes per character:**

            - 1 byte for the 128 ASCII characters: English letters, digits and common punctuation.
            - 2 bytes for most other European letters, and Greek and Cyrillic: é, ë, Ω.
            - 3 bytes for most of the rest, including Chinese characters and the euro sign €.
            - 4 bytes for characters beyond U+FFFF, including most emoji.

            Plain English text is the same size in UTF-8 as in ASCII, which is a big part of why UTF-8 won.

            **Encoding and decoding.** The `Encoding` class lives in `System.Text`:

            - `Encoding.UTF8.GetBytes(text)` gives a `byte[]`.
            - `Encoding.UTF8.GetString(bytes)` turns bytes back into a string.
            - `Encoding.UTF8.GetByteCount(text)` says how many bytes it would take, without making them.
            - `Convert.ToHexString(bytes)` shows bytes as hex (lesson 1.3.10), two digits per byte.

            **Three different lengths.** `"Aëlin".Length` is 5 chars, but in UTF-8 it takes 6 bytes, because ë needs 2. An emoji is 2 chars and 4 bytes, yet one picture on the screen. So `Length` counts chars: not bytes, and not what you see. When something has a limit in bytes, count bytes.

            **Code points.** A **code point** is one Unicode character's number, such as U+00EB for ë. Most fit in one char, but those beyond U+FFFF take two, a surrogate pair (lesson 1.3.7). `text.EnumerateRunes()` walks through a string one code point at a time, handing you each as a **Rune** (also in `System.Text`).

            **Files.** `File.WriteAllText` and `File.ReadAllText` use UTF-8 unless you pass another encoding, so text your own program writes and reads comes back exactly as it was.

            **Common errors:**

            - **Mojibake**, garbled text: bytes written as UTF-8 and read with another encoding, so `Aëlin` comes out as `AÃ«lin`. There's no error, just wrong letters. Decode with the encoding the text was written in.
            - `?` in place of letters, from encoding with `Encoding.ASCII`, which has no ë and writes `?` instead.
            - `�`, the **replacement character** U+FFFD, standing in for bytes that aren't valid UTF-8, such as a file cut off in the middle of a character.
            - Checking a byte limit with `Length`, which counts chars.
            - **CS0103**: The name 'Encoding' does not exist in the current context. Add `using System.Text;`.
            """,
        UnderTheHood = """
            **How UTF-8 packs a character.** The code point's bits are spread over the bytes. A one-byte character is `0xxxxxxx`: 7 bits. A longer one starts with a byte that says how many bytes are coming, `110xxxxx` for two, `1110xxxx` for three or `11110xxx` for four, and every byte after it starts with `10`. ë is U+00EB, which needs 8 bits, so it takes two bytes: C3 AB.

            **Why that's clever.** A byte starting `10` is never the start of a character, so a program can jump into the middle of UTF-8 text and find where the next character begins. And every byte of a multi-byte character is 128 or more, so it can never be mistaken for an ASCII one: searching UTF-8 bytes for `:` or a line break is always safe.

            **UTF-16 inside.** .NET strings use **UTF-16**: one 16-bit char for each code point up to U+FFFF, and two for the rest. A pair is a **high surrogate**, from U+D800 to U+DBFF, followed by a **low surrogate**, from U+DC00 to U+DFFF, codes set aside for nothing else. Windows and Java chose 16-bit characters in the early 1990s, when it looked as if 65,536 characters would be enough for every language, and .NET followed them.

            **One letter, two spellings.** ë can be one code point, U+00EB, or two: e followed by a combining diaeresis, U+0308. They look identical, but they're different strings, so `==` says false. `text.Normalize()` turns both into the single code point form, so normalise text that comes from outside before you compare it.

            **What you see.** Some things the eye reads as one character are several code points, such as a letter with stacked accents, or an emoji with a skin tone. `StringInfo` in `System.Globalization` counts these **text elements**, with `new StringInfo(text).LengthInTextElements`, when you need to know what fits on the screen.

            **Byte order marks.** Some files start with the bytes EF BB BF, a mark that says "this is UTF-8". `File.WriteAllText(path, text)` doesn't write one. Passing `Encoding.UTF8` to it does, which can confuse other programs; `ReadAllText` recognises the mark and skips it either way.

            **Bad bytes don't throw.** When decoding meets bytes that can't be UTF-8, it puts U+FFFD in their place and carries on.

            **UTF-8 literals.** C# 11 added `"text"u8`, which gives the UTF-8 bytes directly, worked out by the compiler. It's a span of bytes, which unit 13.3 covers, and lesson 13.3.11 puts it to work.
            """,
        Examples =
        [
            new WorkedExample(
                "Chars and bytes",
                """
                using System.Text;

                string[] words = ["Wolf", "Aëlin", "Ω", "€5"];

                foreach (string word in words)
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(word);
                    Console.WriteLine($"{word}: chars {word.Length}, bytes {bytes.Length}, hex {Convert.ToHexString(bytes)}");
                }
                """,
                """
                Each word's length in chars, then in UTF-8 bytes, then the bytes themselves.

                - `Wolf`: 4 chars, 4 bytes, `576F6C66`. Every ASCII letter is one byte, the same number as its char code: W is 0x57, which is 87.
                - `Aëlin`: 5 chars, 6 bytes. The ë is `C3AB`.
                - `Ω`: 1 char, 2 bytes, `CEA9`.
                - `€5`: 2 chars, 4 bytes. The euro sign takes three, `E282AC`, and the 5 is `35`.

                Add an emoji to the array, such as `"\U0001F525"`: 2 chars and 4 bytes.
                """),
            new WorkedExample(
                "Reading with the wrong book",
                """
                using System.Text;

                string name = "Aëlin";
                byte[] saved = Encoding.UTF8.GetBytes(name);

                Console.WriteLine($"Read as UTF-8:   {Encoding.UTF8.GetString(saved)}");
                Console.WriteLine($"Read as Latin-1: {Encoding.Latin1.GetString(saved)}");
                Console.WriteLine($"Through ASCII:   {Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(name))}");

                byte[] cutShort = saved[..2];
                Console.WriteLine($"Cut short:       {Encoding.UTF8.GetString(cutShort)}");
                """,
                """
                The same six bytes, decoded four ways.

                - With the right book: `Aëlin`.
                - **Latin-1**, an old encoding with one byte per character, reads C3 as `Ã` and AB as `«`: `AÃ«lin`. That's mojibake, and it's what you see when a program guesses the wrong encoding.
                - **ASCII** has no ë, so encoding swaps it for `?`, and the letter is gone for good: `A?lin`.
                - Cutting the bytes after C3 leaves half a character. The decoder doesn't throw; it puts in the replacement character: `A�`.

                Only the first line is right, and the bytes never changed: just the book used to read them.
                """),
            new WorkedExample(
                "Emoji take two chars",
                """
                using System.Text;

                string loot = "Gem \U0001F48E";

                Console.WriteLine($"Chars: {loot.Length}");
                Console.WriteLine($"Bytes: {Encoding.UTF8.GetByteCount(loot)}");

                int codePoints = 0;
                foreach (Rune rune in loot.EnumerateRunes())
                {
                    codePoints++;
                }
                Console.WriteLine($"Code points: {codePoints}");
                Console.WriteLine($"Last char is half a pair: {char.IsSurrogate(loot[^1])}");
                """,
                """
                `\U0001F48E` is an escape (lesson 1.6.6) for the gem emoji, U+1F48E: a capital U and eight hex digits, for code points beyond U+FFFF.

                - `Chars: 6`: four for `Gem `, and two for the gem, a surrogate pair.
                - `Bytes: 8`: four ASCII bytes, and four for the gem.
                - `Code points: 5`: `EnumerateRunes` treats the pair as one Rune.
                - The last char is the second half of the pair: `True`.

                Try `loot[..5]`: it cuts the gem in half, leaving a char that means nothing on its own.
                """),
            new WorkedExample(
                "Saving and loading a journal",
                """
                File.WriteAllText("journal.txt", "Day 1: Met Aëlin at the ford.");

                byte[] onDisk = File.ReadAllBytes("journal.txt");
                string back = File.ReadAllText("journal.txt");

                Console.WriteLine($"{back.Length} chars, {onDisk.Length} bytes on disk");
                Console.WriteLine($"Starts with a byte order mark: {onDisk[0] == 0xEF}");
                Console.WriteLine(back);
                """,
                """
                `File` comes from `System.IO`, one of the implicit usings, and unit 4.7 covers it in depth.

                - `WriteAllText` saves the text as UTF-8. `ReadAllBytes` reads the raw bytes, and `ReadAllText` decodes them as UTF-8.
                - The entry is 29 chars and 30 bytes on disk: the ë takes two.
                - The first byte is `D`, not 0xEF, so there's no byte order mark: `False`.
                - The text comes back exactly as it was written.

                Pass `Encoding.UTF8` as a third argument to `WriteAllText` (with `using System.Text;`) and run it again: the file grows by three bytes, and the mark is there.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Text;

                Console.WriteLine(Encoding.UTF8.GetBytes("Ash").Length);
                """,
                "What does this print?",
                ["3", "6", "1", "4"],
                0,
                "A, s and h are all ASCII, and ASCII characters take one byte each in UTF-8."),
            new PredictQuestion(
                """
                Console.WriteLine("Aëlin".Length);
                """,
                "What does this print?",
                ["5", "6", "4", "10"],
                0,
                "Length counts chars, and ë is one char. It takes 2 bytes in UTF-8, but Length doesn't count bytes."),
            new PredictQuestion(
                """
                using System.Text;

                Console.WriteLine(Encoding.UTF8.GetByteCount("ë"));
                """,
                "What does this print?",
                ["2", "1", "3", "4"],
                0,
                "ë is U+00EB. Anything from U+0080 to U+07FF takes two bytes in UTF-8."),
            new PredictQuestion(
                """
                Console.WriteLine("\U0001F525".Length);
                """,
                "The escape is the fire emoji, U+1F525. What does this print?",
                ["2", "1", "4", "8"],
                0,
                "It's beyond U+FFFF, so it's stored as two chars, a surrogate pair."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.12.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the bytes",
                Prompt = "Print the name, its length in chars, and its size in UTF-8 bytes from `Encoding.UTF8.GetByteCount`, so the program prints `Aëlin: 5 chars, 6 bytes`.",
                StarterCode = """
                    using System.Text;

                    string name = "Aëlin";

                    // Print the name, its length in chars and its size in UTF-8 bytes.
                    """,
                ExpectedOutput = "Aëlin: 5 chars, 6 bytes",
                MustContain = ["Encoding.UTF8.GetByteCount("],
                MustNotContain = ["5 chars", "6 bytes"],
                Hint = "name.Length counts chars. Encoding.UTF8.GetByteCount(name) counts bytes.",
                Solution = """
                    using System.Text;

                    string name = "Aëlin";

                    Console.WriteLine($"{name}: {name.Length} chars, {Encoding.UTF8.GetByteCount(name)} bytes");
                    """,
            },
            new Exercise
            {
                Id = "1.12.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Bytes and back",
                Prompt = "Turn `word` into UTF-8 bytes with `GetBytes`, print them with `Convert.ToHexString`, then turn the bytes back into a string with `GetString` and print that. The program should print `546F726368` and `Torch`.",
                StarterCode = """
                    using System.Text;

                    string word = "Torch";

                    // Encode, print the bytes as hex, decode, print the text.
                    """,
                ExpectedOutput = "546F726368\nTorch",
                MustContain = ["GetBytes(", "GetString(", "Convert.ToHexString("],
                MustNotContain = ["546F"],
                Hint = "byte[] bytes = Encoding.UTF8.GetBytes(word); then print Convert.ToHexString(bytes), and then Encoding.UTF8.GetString(bytes).",
                Solution = """
                    using System.Text;

                    string word = "Torch";

                    byte[] bytes = Encoding.UTF8.GetBytes(word);
                    Console.WriteLine(Convert.ToHexString(bytes));
                    Console.WriteLine(Encoding.UTF8.GetString(bytes));
                    """,
            },
            new Exercise
            {
                Id = "1.12.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Decode the scout's message",
                Prompt = "A scout left a message as UTF-8 bytes. Decode it with `Encoding.UTF8.GetString` and print it. The last three bytes are one character, an arrow, so the program should print `Go north ↑`.",
                StarterCode = """
                    using System.Text;

                    byte[] message = [0x47, 0x6F, 0x20, 0x6E, 0x6F, 0x72, 0x74, 0x68, 0x20, 0xE2, 0x86, 0x91];

                    // Decode the message and print it.
                    """,
                ExpectedOutput = "Go north ↑",
                MustContain = ["Encoding.UTF8.GetString("],
                MustNotContain = ["\"Go", "↑"],
                Hint = "Encoding.UTF8.GetString(message) does the whole job.",
                Solution = """
                    using System.Text;

                    byte[] message = [0x47, 0x6F, 0x20, 0x6E, 0x6F, 0x72, 0x74, 0x68, 0x20, 0xE2, 0x86, 0x91];

                    Console.WriteLine(Encoding.UTF8.GetString(message));
                    """,
            },
            new Exercise
            {
                Id = "1.12.11.e4",
                Tier = ExerciseTier.Core,
                Title = "Plain ASCII?",
                Prompt = "In UTF-8, a string is plain ASCII exactly when its byte count equals its length in chars, because every other character takes more than one byte per char. Use that to print `Bram: plain ASCII`, `Aëlin: other letters too` and `Cole: plain ASCII`.",
                StarterCode = """
                    using System.Text;

                    string[] names = ["Bram", "Aëlin", "Cole"];

                    foreach (string name in names)
                    {
                        // Compare the byte count with the length.
                    }
                    """,
                ExpectedOutput = "Bram: plain ASCII\nAëlin: other letters too\nCole: plain ASCII",
                MustContain = ["GetByteCount(", "name.Length"],
                Hint = "bool plain = Encoding.UTF8.GetByteCount(name) == name.Length; then pick the message with ?: or an if.",
                Solution = """
                    using System.Text;

                    string[] names = ["Bram", "Aëlin", "Cole"];

                    foreach (string name in names)
                    {
                        bool plain = Encoding.UTF8.GetByteCount(name) == name.Length;
                        Console.WriteLine($"{name}: {(plain ? "plain ASCII" : "other letters too")}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Cut to fit",
                Prompt = "A rune stone holds a limited number of UTF-8 bytes. Write `string Fit(string name, int maxBytes)`, which returns the longest start of the name that fits, never cutting a character in half. Grow the start one char at a time while `Encoding.UTF8.GetByteCount` of the longer start still fits. The program should print `Ysol`, `Ŷs` and `Aë`.",
                StarterCode = """
                    using System.Text;

                    Console.WriteLine(Fit("Ysolde", 4));
                    Console.WriteLine(Fit("Ŷsëlda", 4));
                    Console.WriteLine(Fit("Aëlin", 3));

                    // Write Fit here.
                    """,
                ExpectedOutput = "Ysol\nŶs\nAë",
                MustContain = ["string Fit(string name, int maxBytes)", "GetByteCount("],
                Hint = "Keep an int end, starting at 0. While end < name.Length and the byte count of name[..(end + 1)] is at most maxBytes, add 1 to end. Return name[..end].",
                Solution = """
                    using System.Text;

                    Console.WriteLine(Fit("Ysolde", 4));
                    Console.WriteLine(Fit("Ŷsëlda", 4));
                    Console.WriteLine(Fit("Aëlin", 3));

                    string Fit(string name, int maxBytes)
                    {
                        int end = 0;
                        while (end < name.Length && Encoding.UTF8.GetByteCount(name[..(end + 1)]) <= maxBytes)
                        {
                            end++;
                        }
                        return name[..end];
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Count the code points",
                Prompt = "Write `int CodePoints(string text)`, which counts the Runes that `text.EnumerateRunes()` hands out. The program should print `plain: 4 chars, 4 code points`, `gem: 6 chars, 5 code points` and `fires: 4 chars, 2 code points`.",
                StarterCode = """
                    using System.Text;

                    string[] labels = ["plain", "gem", "fires"];
                    string[] texts = ["Wolf", "Gem \U0001F48E", "\U0001F525\U0001F525"];

                    for (int i = 0; i < texts.Length; i++)
                    {
                        Console.WriteLine($"{labels[i]}: {texts[i].Length} chars, {CodePoints(texts[i])} code points");
                    }

                    // Write CodePoints here.
                    """,
                ExpectedOutput = "plain: 4 chars, 4 code points\ngem: 6 chars, 5 code points\nfires: 4 chars, 2 code points",
                MustContain = ["int CodePoints(string text)", "EnumerateRunes()"],
                Hint = "foreach (Rune rune in text.EnumerateRunes()) runs once per code point. Count the passes.",
                Solution = """
                    using System.Text;

                    string[] labels = ["plain", "gem", "fires"];
                    string[] texts = ["Wolf", "Gem \U0001F48E", "\U0001F525\U0001F525"];

                    for (int i = 0; i < texts.Length; i++)
                    {
                        Console.WriteLine($"{labels[i]}: {texts[i].Length} chars, {CodePoints(texts[i])} code points");
                    }

                    int CodePoints(string text)
                    {
                        int count = 0;
                        foreach (Rune rune in text.EnumerateRunes())
                        {
                            count++;
                        }
                        return count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.12.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A safe file name",
                Prompt = "Some systems only like plain ASCII in file names. Make one from the hero's name: copy the chars, and swap every char that isn't an ASCII letter or digit (`char.IsAsciiLetterOrDigit`, lesson 1.12.9) for `'_'`. Print the file name with `.save` on the end, then its length in chars and in UTF-8 bytes, which are now the same. The program should print `A_lin_of__s.save` and `11 chars, 11 bytes`.",
                StarterCode = """
                    using System.Text;

                    string hero = "Aëlin of Ŷs";

                    // Make the file name, then print it and its sizes.
                    """,
                ExpectedOutput = "A_lin_of__s.save\n11 chars, 11 bytes",
                MustContain = ["char.IsAsciiLetterOrDigit(", "GetByteCount("],
                MustNotContain = ["A_lin", "11"],
                Hint = "char[] chars = hero.ToCharArray(); then a for loop that sets chars[i] = '_' when it isn't an ASCII letter or digit. new string(chars) is the file name.",
                Solution = """
                    using System.Text;

                    string hero = "Aëlin of Ŷs";

                    char[] chars = hero.ToCharArray();
                    for (int i = 0; i < chars.Length; i++)
                    {
                        if (!char.IsAsciiLetterOrDigit(chars[i]))
                        {
                            chars[i] = '_';
                        }
                    }
                    string fileName = new string(chars);

                    Console.WriteLine($"{fileName}.save");
                    Console.WriteLine($"{fileName.Length} chars, {Encoding.UTF8.GetByteCount(fileName)} bytes");
                    """,
            },
            new Exercise
            {
                Id = "1.12.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The journal file",
                Prompt = """
                    Save the journal to `journal.txt` with `File.WriteAllText`, as the entries joined with `'\n'`. Read it back twice: with `File.ReadAllBytes` for the bytes and `File.ReadAllText` for the text. Print the file's size in both, then split the text back into lines and print each line that takes more bytes than chars, with how many extra bytes it needs (use `GetByteCount`). The program should print:

                    ```
                    File: 79 bytes, 76 chars
                    Day 2: Met Aëlin at the ford. (1 extra)
                    Day 3: Saw Ŷsëlda's sign. (2 extra)
                    ```
                    """,
                StarterCode = """
                    using System.Text;

                    string[] entries = ["Day 1: Left Ashford.", "Day 2: Met Aëlin at the ford.", "Day 3: Saw Ŷsëlda's sign."];

                    // Save, read back, and report.
                    """,
                ExpectedOutput = "File: 79 bytes, 76 chars\nDay 2: Met Aëlin at the ford. (1 extra)\nDay 3: Saw Ŷsëlda's sign. (2 extra)",
                MustContain = ["File.WriteAllText(", "File.ReadAllBytes(", "File.ReadAllText(", "GetByteCount("],
                MustNotContain = ["(1 extra)", "(2 extra)", "79", "76"],
                Hint = "string.Join('\\n', entries) is the file's text. After reading, text.Split('\\n') gives the lines back. For each, extra = Encoding.UTF8.GetByteCount(line) - line.Length.",
                Solution = """
                    using System.Text;

                    string[] entries = ["Day 1: Left Ashford.", "Day 2: Met Aëlin at the ford.", "Day 3: Saw Ŷsëlda's sign."];

                    File.WriteAllText("journal.txt", string.Join('\n', entries));

                    byte[] bytes = File.ReadAllBytes("journal.txt");
                    string text = File.ReadAllText("journal.txt");
                    Console.WriteLine($"File: {bytes.Length} bytes, {text.Length} chars");

                    foreach (string line in text.Split('\n'))
                    {
                        int extra = Encoding.UTF8.GetByteCount(line) - line.Length;
                        if (extra > 0)
                        {
                            Console.WriteLine($"{line} ({extra} extra)");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.12.11.d1",
                Prompt = "The sign's text was saved as UTF-8. This should print `Welcome to Ŷs!`, but it prints `Welcome to Å¶s!`, with no error.",
                BrokenCode = """
                    using System.Text;

                    byte[] saved = [0x57, 0x65, 0x6C, 0x63, 0x6F, 0x6D, 0x65, 0x20, 0x74, 0x6F, 0x20, 0xC5, 0xB6, 0x73, 0x21];
                    string greeting = Encoding.Latin1.GetString(saved);
                    Console.WriteLine(greeting);
                    """,
                ExpectedOutput = "Welcome to Ŷs!",
                Hint = "The bytes are fine. They're being read with a different book from the one they were written with.",
                Solution = """
                    using System.Text;

                    byte[] saved = [0x57, 0x65, 0x6C, 0x63, 0x6F, 0x6D, 0x65, 0x20, 0x74, 0x6F, 0x20, 0xC5, 0xB6, 0x73, 0x21];
                    string greeting = Encoding.UTF8.GetString(saved);
                    Console.WriteLine(greeting);
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.11.d2",
                Prompt = "The sign's memory holds 9 bytes of UTF-8. This should print `Aëlin Ŷs is too long for the sign (10 bytes)`, but it says the name fits, in 8 bytes.",
                BrokenCode = """
                    using System.Text;

                    string name = "Aëlin Ŷs";
                    int size = name.Length;

                    if (size <= 9)
                    {
                        Console.WriteLine($"{name} fits on the sign ({size} bytes)");
                    }
                    else
                    {
                        Console.WriteLine($"{name} is too long for the sign ({size} bytes)");
                    }
                    """,
                ExpectedOutput = "Aëlin Ŷs is too long for the sign (10 bytes)",
                Hint = "Length counts chars. Two of these chars take two bytes each.",
                Solution = """
                    using System.Text;

                    string name = "Aëlin Ŷs";
                    int size = Encoding.UTF8.GetByteCount(name);

                    if (size <= 9)
                    {
                        Console.WriteLine($"{name} fits on the sign ({size} bytes)");
                    }
                    else
                    {
                        Console.WriteLine($"{name} is too long for the sign ({size} bytes)");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.12.11.d3",
                Prompt = "Should print `5`. The compiler says **CS0103**: The name 'Encoding' does not exist in the current context.",
                BrokenCode = """
                    string word = "Ember";
                    Console.WriteLine(Encoding.UTF8.GetByteCount(word));
                    """,
                ExpectedOutput = "5",
                Hint = "Encoding lives in the same namespace as StringBuilder.",
                Solution = """
                    using System.Text;

                    string word = "Ember";
                    Console.WriteLine(Encoding.UTF8.GetByteCount(word));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an encoding?",
                null,
                ["The rule for turning chars into bytes and back", "A way to hide text from players", "A kind of compression", "The font text is drawn in"],
                0,
                "Strings are chars in memory; files hold bytes. The encoding connects the two."),
            new QuizQuestion(
                "How many bytes does UTF-8 use for `A`, and for `é`?",
                null,
                ["1 and 2", "1 and 1", "2 and 2", "2 and 4"],
                0,
                "ASCII characters take one byte. Most other European letters take two."),
            new QuizQuestion(
                "A save file shows `AÃ«lin` where it should say `Aëlin`. What happened?",
                null,
                ["UTF-8 bytes were read with a different encoding, such as Latin-1", "The file is broken beyond repair", "ë can't be saved in a file", "The name was typed wrong"],
                0,
                "The bytes are fine. Decoding them as UTF-8 gives the right text back."),
            new QuizQuestion(
                "Why is the length of a single emoji 2?",
                null,
                ["It's beyond U+FFFF, so it's stored as a surrogate pair of two chars", "Emoji are always two letters", "Length counts bytes", "Emoji count twice to make them stand out"],
                0,
                "A char holds 16 bits, up to U+FFFF. Code points beyond that take two chars."),
            new QuizQuestion(
                "Which encoding does `File.WriteAllText(path, text)` use?",
                null,
                ["UTF-8, without a byte order mark", "ASCII", "UTF-16", "Whatever the phone's language uses"],
                0,
                "And ReadAllText reads UTF-8 by default, so your own files always read back correctly."),
        ],
        RecapCards =
        [
            new RecapCard("1.12.11.c1", "How many bytes does UTF-8 use per character?", "1 for ASCII, 2 for most other European letters, 3 for most of the rest, 4 beyond U+FFFF, like most emoji."),
            new RecapCard("1.12.11.c2", "How do you turn a string into UTF-8 bytes and back?", "Encoding.UTF8.GetBytes(text) and Encoding.UTF8.GetString(bytes), with using System.Text;."),
            new RecapCard("1.12.11.c3", "Length, bytes or code points?", "Length counts chars. GetByteCount counts UTF-8 bytes. EnumerateRunes walks code points, counting a surrogate pair once."),
            new RecapCard("1.12.11.c4", "What causes mojibake like AÃ«lin?", "Bytes decoded with a different encoding from the one that wrote them. Decode UTF-8 as UTF-8."),
        ],
    };
}
