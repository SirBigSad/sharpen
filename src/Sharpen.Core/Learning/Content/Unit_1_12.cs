namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.12, Strings in depth: immutability, the everyday methods, searching and replacing, splitting and joining, trimming and padding.</summary>
internal static class Unit_1_12
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        StringsAreImmutable(),
        CommonStringMethods(),
        SearchingAndReplacing(),
        SplittingAndJoining(),
        TrimmingAndPadding(),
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
}
