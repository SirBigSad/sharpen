namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 4.7, Files and folders: real files on the device, one idea a lesson. Paths built and taken apart with Path;
/// whole files with File.WriteAllText and ReadAllText; files as lines, and appending; folders with Directory,
/// DirectoryInfo and FileInfo; relative and absolute paths, and safe names from what the player types; the IOException
/// family, and loading that fails calmly; streams that move bytes a piece at a time through a buffer; StreamReader and
/// StreamWriter, and flushing; binary files with BinaryWriter and BinaryReader; and saving safely, by writing a temporary
/// file and swapping it in with File.Move or File.Replace, ending with the adventurer's journal. It's for someone who has
/// finished Parts 1 to 3 and units 4.1 to 4.6. Every check runs in a fresh, empty folder, so a program that reads a file
/// writes it first. No checked program prints an absolute path, the working directory, an IO exception's Message (which
/// holds the full path), a path with a separator, an unsorted folder listing, or the size of text with line breaks, so
/// every program prints the same thing on Android, Windows and Linux. No async file methods: they wait for unit 9.2.
/// </summary>
internal static class Unit_4_7
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        FilesFoldersAndPaths(),
        ReadingAndWritingAWholeFile(),
        AFileAsLines(),
        FoldersDirectoryAndDirectoryInfo(),
        PathsInDepth(),
        WhenFilesGoWrong(),
        StreamsAPieceAtATime(),
        StreamReaderAndStreamWriter(),
        BinaryFiles(),
        SavingSafelyWriteThenSwap(),
        ProjectTheAdventurersJournal(),
    ];

    private static LessonContent FilesFoldersAndPaths() => new()
    {
        LessonId = "4.7.1",
        Concept = """
            Everything your programs have made so far lived in memory, and was gone the moment the program ended. A hero's level, the gold in the purse, the quests in the journal: close the program, and they're lost. A game has to keep them until tomorrow.

            A **file** is a named piece of data kept on a device's storage, which stays there after the program that wrote it ends. A **folder** is a named place on that storage that holds files and other folders, so they can be kept in order. Your phone is full of both: photos, music, and every app's own data.

            **Why you'd want it.** Emberfall keeps each save in a file, and all the saves together in a folder called saves. To load the second save, the game has to say exactly where it is.

            That's what a **file path** is: the text that says where a file is, such as saves/slot1.txt. It lists the folders to go through, then the file's name, with a separator between each part. Think of the address on a letter: the town, then the street, then the house. Each part narrows it down.

            A path like saves/slot1.txt doesn't start from the top of the device. It starts from the **working directory**: the folder a program runs in, which paths are measured from. In Sharpen, every program has a folder of its own. A program you run from the editor keeps its folder from one run to the next. In a lesson, every example and every check starts in a fresh, empty folder, which is thrown away afterwards.

            **The smallest program:**

            ```
            string path = Path.Combine("saves", "slot1.txt");
            Console.WriteLine(path);
            Console.WriteLine(Path.GetFileName(path));
            Console.WriteLine(Path.GetExtension(path));
            ```

            On a phone it prints:

            ```text
            saves/slot1.txt
            slot1.txt
            .txt
            ```

            **Piece by piece:**

            - `Path` is a static class (lesson 1.13.1) full of methods for working with paths. It's in the System.IO namespace, one of the implicit usings, so it's ready to use.
            - `Path.Combine` joins the parts into one path, with a separator between them. On Android the separator is `/`. On Windows it's `\`, so the same program prints `saves\slot1.txt` there. Combine always uses the right one for the device it's running on.
            - `Path.GetFileName` gives back the last part: the file's name.
            - `Path.GetExtension` gives back the **file extension**: the end of a file's name from the last dot, such as .txt, which hints at what kind of data the file holds. The dot is included.

            **Paths are only text.** Nothing here creates a file or a folder, or even looks at the storage. Path's methods work out pieces of text, whether or not the file exists. The next lesson writes the first real file.

            **Taking a path apart.** With `path` holding saves/slot1.txt:

            - `Path.GetFileName(path)` is `slot1.txt`.
            - `Path.GetFileNameWithoutExtension(path)` is `slot1`.
            - `Path.GetExtension(path)` is `.txt`, or an empty string for a name with no dot.
            - `Path.GetDirectoryName(path)` is `saves`: everything before the file's name. It's an empty string when there's no folder in the path.
            - `Path.ChangeExtension(path, ".bak")` is saves/slot1.bak. The new extension can be given with or without its dot, and null takes the extension off.

            Only the last dot counts: map.old.txt has the extension .txt, and its name without the extension is map.old.

            **The rules:**

            1. A file path is the folders to go through, then the file's name.
            2. A path that doesn't start from the top of the device is measured from the working directory.
            3. Build paths with `Path.Combine`, never by joining text with `/` yourself.
            4. Take paths apart with Path's methods, not with Split or Substring.
            5. An extension starts at the last dot, and includes it.

            **Common mistakes:**

            - Joining with + instead of commas: `Path.Combine("saves" + "slot1.txt")` compiles, but it's one part, savesslot1.txt.
            - Comparing an extension without its dot: `Path.GetExtension(path) == "txt"` is never true.
            - Storing GetDirectoryName's answer in a string. It gives back a `string?`, because a path to the very top of a device has no folder above it, so the compiler warns **CS8600**, Converting null literal or possible null value to non-nullable type. Use `string?`.
            - Forgetting that capitals count: `==` says `.TXT` isn't `.txt`. Compare with `StringComparison.OrdinalIgnoreCase` (lesson 1.9.7) when either could turn up.
            """,
        UnderTheHood = """
            **Where files really are.** A phone's storage is one enormous run of bytes. The operating system keeps, for every folder, a list of the names in it and where each one's bytes are. A folder is really that list, and a path is a route through the lists: find saves in the working directory's list, then slot1.txt in the list for saves.

            **Each app has its own.** Android gives every app a private folder that other apps can't see, and Sharpen keeps a folder for each program inside its own, so one program's saves never get mixed up with another's.

            **Two separators.** `Path.DirectorySeparatorChar` holds the device's separator: `/` on Android, `\` on Windows. Windows uses `\` because its ancestor, MS-DOS, already used `/` for the options typed after a command. Windows accepts `/` in paths too, but Combine puts `\` between the parts there, so a path you build and print shows `\`. Combine also checks the end of each part, and doesn't add a second separator when a part already ends with one.

            **Extensions are a hint, not a rule.** Renaming slot1.txt to slot1.png changes nothing inside it. The extension only tells people, and programs, what to expect. Emberfall can use any extension it likes for its saves, as long as it's the same every time.
            """,
        Words =
        [
            new GlossaryWord("file", "A named piece of data kept on a device's storage, which stays there after the program that wrote it ends."),
            new GlossaryWord("folder", "A named place on a device's storage that holds files and other folders, so they can be kept in order."),
            new GlossaryWord("file extension", "The end of a file's name from the last dot, such as .txt, which hints at what kind of data the file holds."),
        ],
        Examples =
        [
            new WorkedExample(
                "Building a path",
                """
                string path = Path.Combine("saves", "slot1.txt");
                Console.WriteLine(path);
                Console.WriteLine(Path.GetFileName(path));
                Console.WriteLine(Path.GetExtension(path));
                """,
                """
                On a phone this prints:

                ```text
                saves/slot1.txt
                slot1.txt
                .txt
                ```

                On Windows the first line is `saves\slot1.txt`, because Combine puts in the separator of the device it's running on. The other two lines are the same everywhere.

                `Path.Combine("saves", "slot1.txt")` makes the path from its parts. GetFileName takes the last part back off, and GetExtension takes the end of that from the last dot, dot and all. No file is made: path is only a string.

                **Try this:** give Combine a third part, `Path.Combine("saves", "ayla", "slot1.txt")`, and look at where the separators go.
                """),
            new WorkedExample(
                "Taking a path apart",
                """
                string path = Path.Combine("journal", "day-03.txt");
                Console.WriteLine($"File: {Path.GetFileName(path)}");
                Console.WriteLine($"Name: {Path.GetFileNameWithoutExtension(path)}");
                Console.WriteLine($"Extension: {Path.GetExtension(path)}");
                Console.WriteLine($"Folder: {Path.GetDirectoryName(path)}");
                """,
                """
                This prints the same on every device, because no line shows a separator:

                ```text
                File: day-03.txt
                Name: day-03
                Extension: .txt
                Folder: journal
                ```

                Each method takes a different piece of the same path. GetFileNameWithoutExtension stops at the last dot, and GetDirectoryName is everything before the file's name. It gives back a `string?`, but an interpolated string is happy to show one.

                **Try this:** change `"day-03.txt"` to `"day-03"`. The Extension line ends with nothing after it, because a name with no dot has no extension.
                """),
            new WorkedExample(
                "A backup for every save",
                """
                string[] saves = ["slot1.txt", "slot2.txt", "autosave.txt"];
                foreach (string save in saves)
                {
                    string backup = Path.ChangeExtension(save, ".bak");
                    Console.WriteLine($"{save} is backed up as {backup}");
                }
                """,
                """
                This prints:

                ```text
                slot1.txt is backed up as slot1.bak
                slot2.txt is backed up as slot2.bak
                autosave.txt is backed up as autosave.bak
                ```

                ChangeExtension gives back a new path with the extension swapped: everything from the last dot is replaced. Strings are immutable (lesson 1.9.6), so `save` itself is left alone.

                **Try this:** pass `null` as the new extension. The names come back with no extension at all: slot1, slot2 and autosave.
                """),
            new WorkedExample(
                "Folders inside folders",
                """
                string path = Path.Combine("saves", "ayla", "autosave.txt");
                Console.WriteLine(path);
                Console.WriteLine(Path.GetDirectoryName(path));
                Console.WriteLine(Path.GetFileName(path));
                """,
                """
                On a phone this prints:

                ```text
                saves/ayla/autosave.txt
                saves/ayla
                autosave.txt
                ```

                On Windows, every `/` in the first two lines is a `\`.

                Combine takes as many parts as you give it, and puts a separator between each pair. Each hero could have a folder of their own inside saves. GetDirectoryName gives back all the folders, not just the nearest one.

                **Try this:** print `Path.GetFileName(Path.GetDirectoryName(path))`. The folder's own name is the last part of the folder's path: `ayla`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string path = Path.Combine("maps", "old.mire.txt");
                Console.WriteLine(Path.GetExtension(path));
                """,
                "What does this print?",
                [".txt", ".mire.txt", "txt", ".mire"],
                0,
                "The extension starts at the last dot, and includes the dot. The first dot is just part of the name, old.mire."),
            new PredictQuestion(
                """
                string path = Path.Combine("saves", "wren.sav");
                Console.WriteLine(Path.GetFileNameWithoutExtension(path));
                """,
                "What does this print?",
                ["wren", "wren.sav", "saves", ".sav"],
                0,
                "GetFileNameWithoutExtension takes the last part of the path, wren.sav, and drops everything from its last dot."),
            new PredictQuestion(
                """
                Console.WriteLine(Path.Combine("saves", "slot1.txt"));
                """,
                "What does this print on a phone?",
                ["saves/slot1.txt", "savesslot1.txt", "saves\\slot1.txt", "saves, slot1.txt"],
                0,
                "Combine puts the device's separator between the parts. On a phone that's /. On Windows it would be saves\\slot1.txt."),
            new PredictQuestion(
                """
                string path = Path.Combine("saves", "slot1.txt");
                string backup = Path.ChangeExtension(path, "bak");
                Console.WriteLine(Path.GetFileName(backup));
                """,
                "What does this print?",
                ["slot1.bak", "slot1.txtbak", "slot1bak", "slot1.txt.bak"],
                0,
                "ChangeExtension replaces everything from the last dot, and adds the dot itself when the new extension doesn't have one."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.7.1.e1",
                Tier = ExerciseTier.Core,
                Title = "The name of the save",
                Prompt = """
                    Write a program that builds the path to the file slot2.txt in the folder saves with `Path.Combine`, and keeps it in a variable called `path`. Then print the file's name and its extension, using Path's methods on `path`:

                    ```text
                    slot2.txt
                    .txt
                    ```
                    """,
                ExpectedOutput = """
                    slot2.txt
                    .txt
                    """,
                MustContain = ["Path.Combine(\"saves\", \"slot2.txt\")", "Path.GetFileName(path)", "Path.GetExtension(path)"],
                MustNotContain = ["WriteLine(\"slot2.txt\")", "WriteLine(\".txt\")"],
                Hint = "Copy the shape of the first example: Combine with two parts, then GetFileName and GetExtension, each on path.",
                Solution = """
                    string path = Path.Combine("saves", "slot2.txt");
                    Console.WriteLine(Path.GetFileName(path));
                    Console.WriteLine(Path.GetExtension(path));
                    """,
            },
            new Exercise
            {
                Id = "4.7.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A backup's name",
                Prompt = """
                    This program says which save it's backing up. Finish it with `Path.ChangeExtension`, so it also names the backup: the same name with the extension .bak.

                    ```text
                    Backing up slot1.txt to slot1.bak
                    ```
                    """,
                StarterCode = """
                    string save = "slot1.txt";
                    Console.WriteLine($"Backing up {save}");
                    """,
                ExpectedOutput = "Backing up slot1.txt to slot1.bak",
                MustContain = ["Path.ChangeExtension(save"],
                MustNotContain = ["slot1.bak"],
                Hint = "Keep what ChangeExtension gives back in a new variable, and add it to the end of the line.",
                Solution = """
                    string save = "slot1.txt";
                    string backup = Path.ChangeExtension(save, ".bak");
                    Console.WriteLine($"Backing up {save} to {backup}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.1.e3",
                Tier = ExerciseTier.Core,
                Title = "A page of the journal",
                Prompt = """
                    Write a program that builds the path to day-07.txt in the folder journal with `Path.Combine`. Then print its folder, its name without the extension, and its extension:

                    ```text
                    Folder: journal
                    Page: day-07
                    Kind: .txt
                    ```
                    """,
                ExpectedOutput = """
                    Folder: journal
                    Page: day-07
                    Kind: .txt
                    """,
                MustContain = ["Path.Combine(", "Path.GetDirectoryName(", "Path.GetFileNameWithoutExtension(", "Path.GetExtension("],
                MustNotContain = ["Folder: journal", "Page: day-07"],
                Hint = "Three methods, one for each line: GetDirectoryName, GetFileNameWithoutExtension and GetExtension, each inside an interpolated string.",
                Solution = """
                    string path = Path.Combine("journal", "day-07.txt");
                    Console.WriteLine($"Folder: {Path.GetDirectoryName(path)}");
                    Console.WriteLine($"Page: {Path.GetFileNameWithoutExtension(path)}");
                    Console.WriteLine($"Kind: {Path.GetExtension(path)}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Combine, not slashes",
                Prompt = """
                    This program builds a path by joining text with a `/` by hand. Change the first line to build it with `Path.Combine` instead. It should still print:

                    ```text
                    slot3.txt
                    saves
                    ```
                    """,
                StarterCode = """
                    string path = "saves" + "/" + "slot3.txt";
                    Console.WriteLine(Path.GetFileName(path));
                    Console.WriteLine(Path.GetDirectoryName(path));
                    """,
                ExpectedOutput = """
                    slot3.txt
                    saves
                    """,
                MustContain = ["Path.Combine("],
                MustNotContain = ["\"/\""],
                Hint = "Combine takes the parts with commas between them, and puts the right separator in for you.",
                Solution = """
                    string path = Path.Combine("saves", "slot3.txt");
                    Console.WriteLine(Path.GetFileName(path));
                    Console.WriteLine(Path.GetDirectoryName(path));
                    """,
            },
            new Exercise
            {
                Id = "4.7.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three heroes",
                Prompt = """
                    Without looking back, write a program with `string[] saves = ["ayla.txt", "bram.txt", "cora.txt"];` that goes through the saves with foreach. For each one, print the hero's name, which is the file's name without its extension, and the name of its backup, with the extension .bak:

                    ```text
                    ayla: ayla.bak
                    bram: bram.bak
                    cora: cora.bak
                    ```
                    """,
                ExpectedOutput = """
                    ayla: ayla.bak
                    bram: bram.bak
                    cora: cora.bak
                    """,
                MustContain = ["foreach", "Path.GetFileNameWithoutExtension(", "Path.ChangeExtension("],
                MustNotContain = ["ayla.bak", "bram.bak"],
                Hint = "Inside the loop, keep two strings: one from GetFileNameWithoutExtension, and one from ChangeExtension with \".bak\".",
                Solution = """
                    string[] saves = ["ayla.txt", "bram.txt", "cora.txt"];
                    foreach (string save in saves)
                    {
                        string hero = Path.GetFileNameWithoutExtension(save);
                        string backup = Path.ChangeExtension(save, ".bak");
                        Console.WriteLine($"{hero}: {backup}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Only the saves",
                Prompt = """
                    The game's folder holds all sorts of files. Write a program with `string[] files = ["slot1.txt", "map.png", "slot2.txt", "readme", "theme.ogg"];`. Use Where (lesson 3.8.1) and `Path.GetExtension` to find the files whose extension is `.txt`, and then the files with no extension at all. Print each list joined with `, `:

                    ```text
                    Saves: slot1.txt, slot2.txt
                    No extension: readme
                    ```
                    """,
                ExpectedOutput = """
                    Saves: slot1.txt, slot2.txt
                    No extension: readme
                    """,
                MustContain = ["Path.GetExtension(", ".Where("],
                MustNotContain = ["slot1.txt, slot2.txt", "No extension: readme"],
                Hint = "A file with no extension gives back an empty string from GetExtension. string.Join(\", \", ...) joins what Where finds.",
                Solution = """
                    string[] files = ["slot1.txt", "map.png", "slot2.txt", "readme", "theme.ogg"];
                    var saves = files.Where(file => Path.GetExtension(file) == ".txt");
                    var bare = files.Where(file => Path.GetExtension(file) == "");
                    Console.WriteLine($"Saves: {string.Join(", ", saves)}");
                    Console.WriteLine($"No extension: {string.Join(", ", bare)}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Capital letters count",
                Prompt = """
                    Some of these files were saved with capital letters, so the program counts only 1 text file when there are 3. Fix the comparison so capitals don't matter. It should print:

                    ```text
                    Text files: 3
                    ```
                    """,
                StarterCode = """
                    string[] files = ["slot1.txt", "SLOT9.TXT", "map.png", "Notes.Txt"];
                    int count = 0;
                    foreach (string file in files)
                    {
                        if (Path.GetExtension(file) == ".txt")
                        {
                            count++;
                        }
                    }

                    Console.WriteLine($"Text files: {count}");
                    """,
                ExpectedOutput = "Text files: 3",
                MustContain = ["StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["Text files: 3", "count = 3"],
                Hint = "GetExtension keeps the capitals the name had, so SLOT9.TXT gives .TXT. Lesson 1.9.7 compares two strings while ignoring capitals.",
                Solution = """
                    string[] files = ["slot1.txt", "SLOT9.TXT", "map.png", "Notes.Txt"];
                    int count = 0;
                    foreach (string file in files)
                    {
                        if (Path.GetExtension(file).Equals(".txt", StringComparison.OrdinalIgnoreCase))
                        {
                            count++;
                        }
                    }

                    Console.WriteLine($"Text files: {count}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The Load screen",
                Prompt = """
                    The Load screen lists what's in the saves folder. Write a program with `string[] names = ["ayla.txt", "ayla.bak", "bram.txt", "notes.md"];` that prints `Load which save?`. Then, for each name, build its path in the folder saves with `Path.Combine`, and print a numbered line with the name without its extension and what kind of file it is. Work the kind out from the path's extension with a switch expression: `.txt` is a `save`, `.bak` is a `backup`, and anything else is `not a save`.

                    ```text
                    Load which save?
                    [1] ayla (save)
                    [2] ayla (backup)
                    [3] bram (save)
                    [4] notes (not a save)
                    ```
                    """,
                ExpectedOutput = """
                    Load which save?
                    [1] ayla (save)
                    [2] ayla (backup)
                    [3] bram (save)
                    [4] notes (not a save)
                    """,
                MustContain = ["Path.Combine(\"saves\"", "switch", "Path.GetFileNameWithoutExtension(path)", "Path.GetExtension(path)"],
                MustNotContain = ["(save)", "[1]"],
                Hint = "A for loop gives you the number: i + 1. Inside it, make path, then a switch expression on Path.GetExtension(path) with an arm for each kind and _ for the rest.",
                Solution = """
                    string[] names = ["ayla.txt", "ayla.bak", "bram.txt", "notes.md"];
                    Console.WriteLine("Load which save?");
                    for (int i = 0; i < names.Length; i++)
                    {
                        string path = Path.Combine("saves", names[i]);
                        string kind = Path.GetExtension(path) switch
                        {
                            ".txt" => "save",
                            ".bak" => "backup",
                            _ => "not a save",
                        };
                        Console.WriteLine($"[{i + 1}] {Path.GetFileNameWithoutExtension(path)} ({kind})");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.7.1.d1",
                Prompt = """
                    This program should count the backups among the saves, but it prints `Backups: 0`. Find out why, and fix it so it prints:

                    ```text
                    Backups: 2
                    ```
                    """,
                BrokenCode = """
                    string[] files = ["slot1.txt", "slot1.bak", "slot2.bak"];
                    int backups = 0;
                    foreach (string file in files)
                    {
                        if (Path.GetExtension(file) == "bak")
                        {
                            backups++;
                        }
                    }

                    Console.WriteLine($"Backups: {backups}");
                    """,
                ExpectedOutput = "Backups: 2",
                Hint = "Print Path.GetExtension of one of the files, and look closely at the first character of what it gives back.",
                Solution = """
                    string[] files = ["slot1.txt", "slot1.bak", "slot2.bak"];
                    int backups = 0;
                    foreach (string file in files)
                    {
                        if (Path.GetExtension(file) == ".bak")
                        {
                            backups++;
                        }
                    }

                    Console.WriteLine($"Backups: {backups}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a file path?",
                null,
                ["The text that says where a file is: the folders to go through, then the file's name", "Everything the file holds", "The folder a program runs in", "A list of every file on the device"],
                0,
                "A path like saves/slot1.txt says how to find a file: go into saves, then find slot1.txt."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(Path.GetExtension(\"slot1.txt\"));",
                [".txt", "txt", "slot1", "slot1.txt"],
                0,
                "The extension is the end of the name from the last dot, and GetExtension includes the dot."),
            new QuizQuestion(
                "Why build a path with Path.Combine instead of joining text with a / yourself?",
                null,
                ["It puts the device's own separator between the parts, and never doubles one", "It creates the folders as well", "It checks that the file exists", "It makes the path shorter"],
                0,
                "Combine only works out text. It uses / on Android and \\ on Windows, and adds a separator only where one is missing."),
            new QuizQuestion(
                "What is the working directory?",
                null,
                ["The folder a program runs in, which paths are measured from", "The folder Sharpen itself is installed in", "The top folder of the device", "The folder the last file was saved in"],
                0,
                "slot1.txt on its own means slot1.txt in the working directory, and saves/slot1.txt means the saves folder inside it. In Sharpen, every program has a folder of its own."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(Path.ChangeExtension(\"hero.txt\", \"sav\"));",
                ["hero.sav", "hero.txtsav", "herosav", "hero.txt.sav"],
                0,
                "ChangeExtension replaces everything from the last dot. Given an extension without a dot, it adds the dot itself."),
            new QuizQuestion(
                "What does Path.Combine(\"saves\", \"slot1.txt\") make on the device's storage?",
                null,
                ["Nothing: Path's methods only work out text", "The folder saves", "The file slot1.txt", "Both the folder and the file"],
                0,
                "A path is just a string until something uses it. Reading and writing files starts in the next lesson."),
        ],
        RecapCards =
        [
            new RecapCard("4.7.1.c1", "What is a file path?", "The text that says where a file is: the folders to go through, then the file's name, such as saves/slot1.txt."),
            new RecapCard("4.7.1.c2", "What is the working directory?", "The folder a program runs in. A path that doesn't start from the top of the device is measured from it."),
            new RecapCard("4.7.1.c3", "How do you build the path to slot1.txt in the folder saves?", "Path.Combine(\"saves\", \"slot1.txt\"), which puts the device's separator between the parts: / on Android, \\ on Windows."),
            new RecapCard("4.7.1.c4", "What does Path.GetExtension(\"slot1.txt\") give back?", "\".txt\": the end of the name from the last dot, with the dot included. A name with no dot gives an empty string."),
        ],
    };

    private static LessonContent ReadingAndWritingAWholeFile() => new()
    {
        LessonId = "4.7.2",
        Concept = """
            Lesson 4.7.1 built paths, but never made a file. This lesson does: it puts text into a file, and gets it back.

            `File` is a static class, like Path, in the System.IO namespace, but its methods really do touch the storage. The two simplest work with a whole file at once:

            - `File.WriteAllText(path, text)` puts the text into a file.
            - `File.ReadAllText(path)` gives back everything in a file, as one string.

            **Why you'd want it.** At the inn, Ayla rests and the game saves. The player closes it and goes to bed. Tomorrow the game reads the save, and Ayla is still level 5, with 120 gold in her purse.

            Think of a letter kept in a drawer. You write the whole page, put it in an envelope with a name on the front, and leave it there. Whoever opens the drawer later, even years later, takes out the whole page and reads it.

            **The smallest program:**

            ```
            File.WriteAllText("autosave.txt", "Ayla, level 5, 120 gold");
            string save = File.ReadAllText("autosave.txt");
            Console.WriteLine(save);
            ```

            ```text
            Ayla, level 5, 120 gold
            ```

            **Piece by piece:**

            - The first argument of each is a **file path**. autosave.txt has no folder in front of it, so the file goes in the **working directory**.
            - WriteAllText makes the file, writes the text into it and closes it, all in one call.
            - ReadAllText opens the file, reads every character, and closes it again. What it gives back is an ordinary string.

            **It outlives the program.** That's the whole point. Run a program like this from Sharpen's editor, then delete the WriteAllText line and run it again: the second run still reads Ayla's save, which the first run left in the program's folder. In a lesson, every run starts in a fresh, empty folder, so a program there has to write a file before it can read one.

            **Writing again replaces it.** To **overwrite** a file is to replace what it holds with something new, so the old contents are gone for good. WriteAllText always does: if the file is already there, everything in it is thrown away and the new text goes in. There's no warning and no undo. Lesson 4.7.10 shows how to save without putting the old save at risk.

            **Is it there?** `File.Exists(path)` is true when there's a file at that path, and false when there isn't. Reading a file that isn't there throws a FileNotFoundException, and a program that doesn't catch it stops. Lesson 4.7.6 covers what can go wrong with files. For now, check first:

            ```
            string text = File.Exists("slot2.txt") ? File.ReadAllText("slot2.txt") : "Empty slot";
            ```

            **Gone.** `File.Delete(path)` deletes the file. If there's no file there, it does nothing.

            **Numbers are text in a file.** A file like this holds text, so turn a number into text to save it, and parse it when you load it: `File.WriteAllText("gold.txt", gold.ToString());` and `int gold = int.Parse(File.ReadAllText("gold.txt"));`.

            **The rules:**

            1. `File.WriteAllText(path, text)`: the path first, then the text.
            2. It creates the file, or overwrites it if it's already there.
            3. `File.ReadAllText(path)` gives back the whole file as one string.
            4. Check `File.Exists` before reading a file that might not be there.
            5. Save numbers as text, and parse them when you load them.

            **Common mistakes:**

            - The arguments the wrong way round. `File.WriteAllText("Ayla, level 5", "autosave.txt")` compiles, because both are strings, and makes a file called Ayla, level 5 holding the text autosave.txt.
            - Reading before writing, so the file isn't there yet: an unhandled FileNotFoundException.
            - Saving two things under one name. The second overwrites the first.
            - `int gold = File.ReadAllText("gold.txt");` is **CS0029**, Cannot implicitly convert type 'string' to 'int'. Parse it.
            """,
        UnderTheHood = """
            **One call, three steps.** WriteAllText asks the operating system to open the file, which hands back a **handle** (lesson 4.6.6). Then it writes the bytes, and closes the file, giving the handle back. ReadAllText does the same for reading, and Microsoft's documentation promises it closes the file even when an exception is thrown. Nothing is left open, so there's nothing for you to dispose.

            **Text becomes bytes.** A file holds bytes, not chars, so WriteAllText turns the text into bytes with an **encoding** (lesson 1.11.8): UTF-8. ReadAllText turns them back, so Zoë goes in as 4 bytes and comes back as Zoë. Some programs put a few extra bytes at the very start of a text file, called a byte order mark, to say which encoding they used. WriteAllText doesn't, and ReadAllText recognises one if it's there.

            **All of it, at once.** ReadAllText holds the whole file in memory as one string. A save is a few hundred characters, so that's nothing. A record of a year's play could be bigger than the phone's memory, and lesson 4.7.7's streams read a file a piece at a time instead.

            **Only the working directory, for now.** WriteAllText doesn't make folders. Writing saves/slot1.txt when there's no saves folder throws an exception, so the files in this lesson and the next sit in the working directory. Lesson 4.7.4 makes folders.
            """,
        Words =
        [
            new GlossaryWord("overwrite", "To replace what a file holds with something new, so the old contents are gone for good."),
        ],
        Examples =
        [
            new WorkedExample(
                "Save, then load",
                """
                File.WriteAllText("autosave.txt", "Ayla, level 5, 120 gold");
                string save = File.ReadAllText("autosave.txt");
                Console.WriteLine(save);
                """,
                """
                This prints:

                ```text
                Ayla, level 5, 120 gold
                ```

                The program from the Concept. The first line makes autosave.txt in the working directory and puts the text in it. The second reads the file back into a string, and the third prints it. The text made a trip out to the storage and back.

                **Try this:** in Sharpen's editor, run it once, then delete the first line and run it again. The save is still there, because the first run left the file in the program's folder.
                """),
            new WorkedExample(
                "Writing again replaces it",
                """
                File.WriteAllText("autosave.txt", "Ayla, level 5, 120 gold");
                Console.WriteLine(File.ReadAllText("autosave.txt"));

                File.WriteAllText("autosave.txt", "Ayla, level 6, 95 gold");
                Console.WriteLine(File.ReadAllText("autosave.txt"));
                """,
                """
                This prints:

                ```text
                Ayla, level 5, 120 gold
                Ayla, level 6, 95 gold
                ```

                The second WriteAllText finds autosave.txt already there and overwrites it. Nothing of the first save is left: not added to, but replaced.

                **Try this:** make the second save shorter, such as `"Ayla"`. The file then holds just Ayla, with no leftover end from the longer save.
                """),
            new WorkedExample(
                "New game or continue",
                """
                string slot = "slot1.txt";
                Console.WriteLine(File.Exists(slot) ? "Continue" : "New game");

                File.WriteAllText(slot, "Bram, level 2, 30 gold");
                Console.WriteLine(File.Exists(slot) ? "Continue" : "New game");

                File.Delete(slot);
                Console.WriteLine(File.Exists(slot) ? "Continue" : "New game");

                File.Delete(slot);
                Console.WriteLine("Deleting it twice did nothing.");
                """,
                """
                This prints:

                ```text
                New game
                Continue
                New game
                Deleting it twice did nothing.
                ```

                The folder starts empty, so Exists is false and the title screen offers a new game. Once the save is written, Exists is true. After Delete it's false again. The second Delete finds no file, and does nothing: no exception.

                **Try this:** read the slot with ReadAllText just after the first Delete. It's an unhandled FileNotFoundException, which is why the Exists check comes first.
                """),
            new WorkedExample(
                "Gold that lasts",
                """
                int gold = 120;
                File.WriteAllText("gold.txt", gold.ToString());

                int loaded = int.Parse(File.ReadAllText("gold.txt"));
                loaded += 25;
                File.WriteAllText("gold.txt", loaded.ToString());

                string inFile = File.ReadAllText("gold.txt");
                Console.WriteLine($"In the file: {inFile} gold");
                """,
                """
                This prints:

                ```text
                In the file: 145 gold
                ```

                The file holds the text "120", not the number. int.Parse turns it back into an int, the reward is added, and ToString turns the new amount into text to save again. The last read shows what's really on the storage.

                **Try this:** save `"lots"` instead of `gold.ToString()`. int.Parse can't read it, and throws a FormatException: a file can hold anything, so loading has to be ready for that (lesson 4.7.6).
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                File.WriteAllText("slot1.txt", "Cora, level 3");
                File.WriteAllText("slot1.txt", "Dain, level 9");
                Console.WriteLine(File.ReadAllText("slot1.txt"));
                """,
                "What does this print?",
                ["Dain, level 9", "Cora, level 3", "Cora, level 3Dain, level 9", "Cora, level 3 and Dain, level 9, on two lines"],
                0,
                "The second WriteAllText overwrites the file. Cora's save is gone, and only Dain's is left."),
            new PredictQuestion(
                """
                File.WriteAllText("slot1.txt", "Wren, level 4");
                File.Delete("slot1.txt");
                File.Delete("slot1.txt");
                Console.WriteLine(File.Exists("slot1.txt"));
                """,
                "What does this print?",
                ["False", "True", "Nothing: the second Delete throws an exception", "Wren, level 4"],
                0,
                "The first Delete removes the file. The second finds nothing there, and does nothing, so Exists is False."),
            new PredictQuestion(
                """
                string text = File.Exists("slot7.txt") ? File.ReadAllText("slot7.txt") : "Empty slot";
                Console.WriteLine(text);
                """,
                "In a lesson, where every run starts in an empty folder, what does this print?",
                ["Empty slot", "Nothing: it throws a FileNotFoundException", "slot7.txt", "An empty line"],
                0,
                "There's no slot7.txt, so Exists is false and ReadAllText is never called. The ?: picks \"Empty slot\"."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.7.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Save and load",
                Prompt = """
                    Write a program that writes the text `Wren, level 3, 40 gold` into the file slot1.txt. Then read the file back into a variable, and print it after `Loaded: `:

                    ```text
                    Loaded: Wren, level 3, 40 gold
                    ```
                    """,
                ExpectedOutput = "Loaded: Wren, level 3, 40 gold",
                MustContain = ["File.WriteAllText(\"slot1.txt\"", "File.ReadAllText(\"slot1.txt\")"],
                MustNotContain = ["Loaded: Wren"],
                Hint = "Copy the shape of the first example: WriteAllText with the path and the text, then ReadAllText into a string, then print it in an interpolated string.",
                Solution = """
                    File.WriteAllText("slot1.txt", "Wren, level 3, 40 gold");
                    string save = File.ReadAllText("slot1.txt");
                    Console.WriteLine($"Loaded: {save}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Read it back",
                Prompt = """
                    This program saves Bram, but never reads the save back. Finish it: read slot2.txt into a new variable and print that, so the program shows what's really in the file.

                    ```text
                    slot2.txt holds: Bram, level 4, 75 gold
                    ```
                    """,
                StarterCode = """
                    string save = "Bram, level 4, 75 gold";
                    File.WriteAllText("slot2.txt", save);
                    // Read slot2.txt back here, and print what it holds.
                    """,
                ExpectedOutput = "slot2.txt holds: Bram, level 4, 75 gold",
                MustContain = ["File.ReadAllText(\"slot2.txt\")"],
                MustNotContain = ["{save}"],
                Hint = "Printing save would show the variable, not the file. ReadAllText gives back what the file holds.",
                Solution = """
                    string save = "Bram, level 4, 75 gold";
                    File.WriteAllText("slot2.txt", save);
                    string loaded = File.ReadAllText("slot2.txt");
                    Console.WriteLine($"slot2.txt holds: {loaded}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Level up",
                Prompt = """
                    Write a program that saves `Cora, level 1, 0 gold` in autosave.txt, and prints the file after `Before: `. Then save `Cora, level 2, 15 gold` in the same file, and print the file again after `After: `:

                    ```text
                    Before: Cora, level 1, 0 gold
                    After: Cora, level 2, 15 gold
                    ```
                    """,
                ExpectedOutput = """
                    Before: Cora, level 1, 0 gold
                    After: Cora, level 2, 15 gold
                    """,
                MustContain = ["File.ReadAllText(\"autosave.txt\")", "File.WriteAllText(\"autosave.txt\""],
                MustNotContain = ["Before: Cora", "After: Cora"],
                Hint = "Write, read, print; then write again to the same path, read, print. The second write overwrites the first.",
                Solution = """
                    File.WriteAllText("autosave.txt", "Cora, level 1, 0 gold");
                    string before = File.ReadAllText("autosave.txt");
                    Console.WriteLine($"Before: {before}");

                    File.WriteAllText("autosave.txt", "Cora, level 2, 15 gold");
                    string after = File.ReadAllText("autosave.txt");
                    Console.WriteLine($"After: {after}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.2.e4",
                Tier = ExerciseTier.Core,
                Title = "The title screen",
                Prompt = """
                    Write a method `string Title(string slot)` that gives back `Continue` when the file exists and `New game` when it doesn't.

                    Print the title for slot3.txt. Then write `Dain, level 7` into slot3.txt and print the title again. Then delete the file, and print it once more:

                    ```text
                    New game
                    Continue
                    New game
                    ```
                    """,
                ExpectedOutput = """
                    New game
                    Continue
                    New game
                    """,
                MustContain = ["string Title(string slot)", "File.Exists(slot)", "File.Delete(\"slot3.txt\")"],
                Hint = "Title is one line: File.Exists(slot) with ?: to pick the text. Call it three times, with a WriteAllText and a Delete in between.",
                Solution = """
                    Console.WriteLine(Title("slot3.txt"));
                    File.WriteAllText("slot3.txt", "Dain, level 7");
                    Console.WriteLine(Title("slot3.txt"));
                    File.Delete("slot3.txt");
                    Console.WriteLine(Title("slot3.txt"));

                    string Title(string slot) => File.Exists(slot) ? "Continue" : "New game";
                    """,
            },
            new Exercise
            {
                Id = "4.7.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the purse",
                Prompt = """
                    Without looking back, write a program that saves the text `250` in gold.txt, loads it into an int with int.Parse, and prints it. The hero buys a sword for 90 gold: save what's left in gold.txt, then read the file again and print what it holds. Both Gold lines must come from the file:

                    ```text
                    Gold: 250
                    You buy a sword for 90 gold.
                    Gold: 160
                    ```
                    """,
                ExpectedOutput = """
                    Gold: 250
                    You buy a sword for 90 gold.
                    Gold: 160
                    """,
                MustContain = ["int.Parse(File.ReadAllText(\"gold.txt\"))", "File.WriteAllText(\"gold.txt\""],
                MustNotContain = ["160", "Gold: 250"],
                Hint = "Take 90 off the int, then save it with ToString. The last line reads the file again rather than printing the variable.",
                Solution = """
                    File.WriteAllText("gold.txt", "250");
                    int gold = int.Parse(File.ReadAllText("gold.txt"));
                    Console.WriteLine($"Gold: {gold}");

                    Console.WriteLine("You buy a sword for 90 gold.");
                    gold -= 90;
                    File.WriteAllText("gold.txt", gold.ToString());

                    string left = File.ReadAllText("gold.txt");
                    Console.WriteLine($"Gold: {left}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The empty slot",
                Prompt = """
                    This program should save Dain in slot3.txt and then load him, but it prints `Nothing in slot 3.` One line has its two arguments the wrong way round. Fix it so it prints:

                    ```text
                    Slot 3: Dain, level 7, 300 gold
                    ```
                    """,
                StarterCode = """
                    File.WriteAllText("Dain, level 7, 300 gold", "slot3.txt");

                    if (File.Exists("slot3.txt"))
                    {
                        string save = File.ReadAllText("slot3.txt");
                        Console.WriteLine($"Slot 3: {save}");
                    }
                    else
                    {
                        Console.WriteLine("Nothing in slot 3.");
                    }
                    """,
                ExpectedOutput = "Slot 3: Dain, level 7, 300 gold",
                MustContain = ["File.WriteAllText(\"slot3.txt\", \"Dain, level 7, 300 gold\")"],
                Hint = "Both arguments are strings, so the compiler can't tell them apart. Which comes first: the path or the text?",
                Solution = """
                    File.WriteAllText("slot3.txt", "Dain, level 7, 300 gold");

                    if (File.Exists("slot3.txt"))
                    {
                        string save = File.ReadAllText("slot3.txt");
                        Console.WriteLine($"Slot 3: {save}");
                    }
                    else
                    {
                        Console.WriteLine("Nothing in slot 3.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The parts of a save",
                Prompt = """
                    A save often keeps its values apart with a separator. Write a program that saves `Ayla|5|120` in hero.txt, reads it back, splits it at the `|` (lesson 1.9.5), and prints each part with a label:

                    ```text
                    Hero: Ayla
                    Level: 5
                    Gold: 120
                    ```
                    """,
                ExpectedOutput = """
                    Hero: Ayla
                    Level: 5
                    Gold: 120
                    """,
                MustContain = ["File.ReadAllText(\"hero.txt\")", ".Split('|')"],
                MustNotContain = ["Hero: Ayla", "Gold: 120"],
                Hint = "ReadAllText gives back a string, so you can call Split on it straight away. The parts come back in an array: 0, 1 and 2.",
                Solution = """
                    File.WriteAllText("hero.txt", "Ayla|5|120");
                    string[] parts = File.ReadAllText("hero.txt").Split('|');
                    Console.WriteLine($"Hero: {parts[0]}");
                    Console.WriteLine($"Level: {parts[1]}");
                    Console.WriteLine($"Gold: {parts[2]}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The real save store",
                Prompt = """
                    Lesson 4.5.3 tested the inn with a fake save store that kept saves in a dictionary, and promised a real one. Write it. Start with the interface:

                    ```
                    interface ISaveStore
                    {
                        void Save(string slot, string text);
                        string? Load(string slot);
                    }
                    ```

                    - `class FileSaveStore : ISaveStore` keeps each slot in a file named after it, with `.txt` on the end: the slot autosave is the file autosave.txt. Load gives back null when the file isn't there.
                    - `class Inn(ISaveStore store)` has `Rest(string hero, int level)`, which saves `HERO, level LEVEL` in the slot autosave, and `Continue()`, which gives back the autosave, or `No adventure to continue.` when there isn't one.

                    Make a FileSaveStore and an Inn that uses it. Print Continue(), let Ayla rest at level 5, and print Continue() again. Then print whether the file autosave.txt exists, and what the store loads from the slot slot9, or `Slot 9 is empty.`:

                    ```text
                    No adventure to continue.
                    Ayla, level 5
                    True
                    Slot 9 is empty.
                    ```
                    """,
                ExpectedOutput = """
                    No adventure to continue.
                    Ayla, level 5
                    True
                    Slot 9 is empty.
                    """,
                MustContain = ["class FileSaveStore : ISaveStore", "File.Exists(", "File.ReadAllText(", "File.WriteAllText("],
                MustNotContain = ["WriteLine(\"Ayla, level 5\")", "WriteLine(\"True\")"],
                Hint = "Give FileSaveStore a small private method that turns a slot into its file name. Load checks File.Exists first and gives back null when it's false; Continue uses ?? for the message.",
                Solution = """
                    FileSaveStore store = new FileSaveStore();
                    Inn inn = new Inn(store);

                    Console.WriteLine(inn.Continue());
                    inn.Rest("Ayla", 5);
                    Console.WriteLine(inn.Continue());
                    Console.WriteLine(File.Exists("autosave.txt"));
                    Console.WriteLine(store.Load("slot9") ?? "Slot 9 is empty.");

                    interface ISaveStore
                    {
                        void Save(string slot, string text);
                        string? Load(string slot);
                    }

                    class FileSaveStore : ISaveStore
                    {
                        public void Save(string slot, string text) => File.WriteAllText(FileFor(slot), text);

                        public string? Load(string slot)
                        {
                            string path = FileFor(slot);
                            return File.Exists(path) ? File.ReadAllText(path) : null;
                        }

                        private static string FileFor(string slot) => slot + ".txt";
                    }

                    class Inn(ISaveStore store)
                    {
                        public void Rest(string hero, int level) => store.Save("autosave", $"{hero}, level {level}");

                        public string Continue() => store.Load("autosave") ?? "No adventure to continue.";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.7.2.d1",
                Prompt = """
                    This program should print `Welcome back, Bram.`, but it crashes, and Sharpen shows the exception's report:

                    ```text
                    FileNotFoundException: Could not find file '/data/.../hero.txt'.
                    ```

                    Find out why, and fix it so it prints:

                    ```text
                    Welcome back, Bram.
                    ```
                    """,
                BrokenCode = """
                    string saved = File.ReadAllText("hero.txt");
                    File.WriteAllText("hero.txt", "Bram");
                    Console.WriteLine($"Welcome back, {saved}.");
                    """,
                ExpectedOutput = "Welcome back, Bram.",
                Hint = "Statements run from the top. Is the file there yet when the first line reads it?",
                Solution = """
                    File.WriteAllText("hero.txt", "Bram");
                    string saved = File.ReadAllText("hero.txt");
                    Console.WriteLine($"Welcome back, {saved}.");
                    """,
            },
            new DebugDrill
            {
                Id = "4.7.2.d2",
                Prompt = """
                    This program should save two heroes in two slots and load them back, but both slots show Bram. Fix it so it prints:

                    ```text
                    Slot 1: Ayla, level 5
                    Slot 2: Bram, level 3
                    ```
                    """,
                BrokenCode = """
                    Save(1, "Ayla, level 5");
                    Save(2, "Bram, level 3");
                    Console.WriteLine($"Slot 1: {Load(1)}");
                    Console.WriteLine($"Slot 2: {Load(2)}");

                    void Save(int slot, string text) => File.WriteAllText("save.txt", text);

                    string Load(int slot) => File.ReadAllText("save.txt");
                    """,
                ExpectedOutput = """
                    Slot 1: Ayla, level 5
                    Slot 2: Bram, level 3
                    """,
                Hint = "Both methods are handed a slot number, but neither uses it. What happens when Bram is saved under the same name as Ayla?",
                Solution = """
                    Save(1, "Ayla, level 5");
                    Save(2, "Bram, level 3");
                    Console.WriteLine($"Slot 1: {Load(1)}");
                    Console.WriteLine($"Slot 2: {Load(2)}");

                    void Save(int slot, string text) => File.WriteAllText($"slot{slot}.txt", text);

                    string Load(int slot) => File.ReadAllText($"slot{slot}.txt");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does File.WriteAllText do when the file is already there?",
                null,
                ["Overwrites it: the old text is thrown away and the new text goes in", "Adds the new text at the end", "Throws an exception", "Leaves the file alone"],
                0,
                "WriteAllText always replaces the whole file. Adding to the end is the next lesson's job."),
            new QuizQuestion(
                "What does File.ReadAllText do when there's no file at the path?",
                null,
                ["Throws a FileNotFoundException", "Gives back an empty string", "Gives back null", "Creates an empty file and reads that"],
                0,
                "A missing file is an exception, so check File.Exists first. Lesson 4.7.6 covers everything that can go wrong."),
            new QuizQuestion(
                "What does this line do?",
                "File.WriteAllText(\"Ayla\", \"save.txt\");",
                ["Makes a file called Ayla, holding the text save.txt", "Makes save.txt, holding the text Ayla", "Doesn't compile", "Throws an exception"],
                0,
                "The path comes first, then the text. Both are strings, so the compiler can't spot them the wrong way round."),
            new QuizQuestion(
                "In a lesson, a program reads a file that an earlier run wrote, and gets a FileNotFoundException. Why?",
                null,
                ["Every run in a lesson starts in a fresh, empty folder", "Files are deleted once they've been read", "ReadAllText only reads files written in the same line", "Files only last for a minute"],
                0,
                "Lessons give each example and check a new, empty folder. A project run from the editor keeps its folder between runs."),
            new QuizQuestion(
                "There's no file called slot9.txt. What happens?",
                "File.Delete(\"slot9.txt\");",
                ["Nothing", "It throws a FileNotFoundException", "It creates an empty slot9.txt", "It deletes every file in the folder"],
                0,
                "Delete does nothing when there's no file to delete, so deleting twice is safe."),
        ],
        RecapCards =
        [
            new RecapCard("4.7.2.c1", "What does File.WriteAllText(path, text) do?", "Creates the file, or overwrites it if it's already there, puts the text in it, and closes it."),
            new RecapCard("4.7.2.c2", "What does File.ReadAllText(path) give back?", "Everything in the file, as one string. If the file isn't there, it throws a FileNotFoundException."),
            new RecapCard("4.7.2.c3", "What does it mean to overwrite a file?", "To replace what it holds with something new, so the old contents are gone for good."),
            new RecapCard("4.7.2.c4", "How do you save a number in a file and load it back?", "Save number.ToString(), and turn what you read back into a number with int.Parse."),
        ],
    };

    private static LessonContent AFileAsLines() => new()
    {
        LessonId = "4.7.3",
        Concept = """
            Lesson 4.7.2 kept a whole save in one string. But most files a game keeps are lists: a journal of entries, a log of kills, the names of the party. Each item gets a line of its own, so the natural way to read such a file is a line at a time, and the natural way to add to it is one more line at the end.

            `File.WriteAllLines` writes an array or list of strings to a file, one on each line. `File.ReadAllLines` reads a file back as a `string[]`, with one element for each line.

            **Why you'd want it.** A journal that comes back as an array of lines works with everything you already know: foreach, indexes, Split and LINQ. And a journal grows. To **append** is to add to the end of something, such as new lines at the end of a file, keeping what's already there. Nobody rewrites a whole journal to add today's entry.

            Think of a ship's log. The captain never copies out the whole book to add tonight's line. She turns to the first empty line and writes there, and every earlier entry stays exactly as it was.

            **The smallest program:**

            ```
            string[] party = ["Ayla", "Bram", "Cora"];
            File.WriteAllLines("party.txt", party);

            string[] names = File.ReadAllLines("party.txt");
            Console.WriteLine($"{names.Length} heroes");
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
            ```

            ```text
            3 heroes
            Ayla
            Bram
            Cora
            ```

            **Piece by piece:**

            - `File.WriteAllLines("party.txt", party)` makes party.txt, or overwrites it, just like WriteAllText. Each string goes on a line of its own, with a **line break** after it.
            - `File.ReadAllLines("party.txt")` opens the file, reads all of it, closes it, and gives back the lines as an array, without their line breaks.
            - From there it's an ordinary array (lesson 1.8.1): Length, indexes and foreach all work.

            **Appending.** Two methods add to the end of a file, and both make the file first if it isn't there:

            ```
            File.AppendAllLines("party.txt", ["Dain"]);
            File.AppendAllText("party.txt", "Wren" + Environment.NewLine);
            ```

            AppendAllLines takes lines, like WriteAllLines, and ends each one with a line break. AppendAllText takes text and adds it exactly as it is, so you add the line break yourself. Leave it out, and the next text you append carries on along the same line.

            **Which line break?** `Environment.NewLine` is the line break of the device the program runs on: `"\n"` on Android and Linux, `"\r\n"` on Windows. WriteAllLines and AppendAllLines use it too. ReadAllLines understands both, so the same lines come back on every device, even though the file's size in bytes differs.

            **Lines are text.** A line such as `Ayla|5|120` comes back as one string. Split it (lesson 1.9.5) and parse the parts to get the values back out.

            **The rules:**

            1. `File.WriteAllLines(path, lines)` makes or overwrites the file, one line for each item.
            2. `File.ReadAllLines(path)` gives back a `string[]`, one element for each line, without the line breaks. The line break after the last line doesn't make an extra, empty line.
            3. `File.AppendAllLines(path, lines)` adds whole lines at the end. `File.AppendAllText(path, text)` adds text exactly as it is.
            4. End appended text with `Environment.NewLine` to finish its line.
            5. A line is a string: Split it and parse it to get values back out.

            **Common mistakes:**

            - WriteAllLines where you meant to append: the whole journal is overwritten with today's entry.
            - AppendAllText without a line break, so the entries run together on one line.
            - A value with a line break inside it, which comes back as two lines.
            - `List<string> lines = File.ReadAllLines(path);`: **CS0029**, Cannot implicitly convert type 'string[]' to 'System.Collections.Generic.List<string>'. Write `List<string> lines = [.. File.ReadAllLines(path)];` when you need a list.
            - Reading a file that isn't there. It throws, as lesson 4.7.2 showed, so check File.Exists first for now. Lesson 4.7.6 deals with it properly.
            """,
        UnderTheHood = """
            **What's in the file.** A file of lines is one long run of characters with line breaks between them: `Ayla\nBram\nCora\n` on a phone. ReadAllText would give it back exactly like that, breaks and all. ReadAllLines cuts it at every `\n`, `\r` or `\r\n`, and drops the breaks.

            **Why two kinds of line break.** Old teleprinters needed two moves to start a new line: a carriage return, `\r`, sent the print head back to the left, and a line feed, `\n`, rolled the paper up a line. Windows kept both. Linux and Android use the line feed alone. ReadAllLines accepts either, so a file written on one works on the other.

            **Appending is cheap.** Appending opens the file at its end and writes there. The old lines aren't read or rewritten, so adding a line takes the same short time whether the journal has ten entries or ten thousand.

            **All at once.** ReadAllLines reads the whole file into memory before you see the first line. That's fine for a journal. For a log of millions of lines, lesson 4.7.8 shows how to read one line at a time.

            **Any sequence.** WriteAllLines and AppendAllLines take any sequence of strings (lesson 3.4.1): an array, a list, or a LINQ query, which is walked as the lines are written.
            """,
        Examples =
        [
            new WorkedExample(
                "The party, line by line",
                """
                string[] party = ["Ayla", "Bram", "Cora"];
                File.WriteAllLines("party.txt", party);

                string[] names = File.ReadAllLines("party.txt");
                Console.WriteLine($"{names.Length} heroes");
                foreach (string name in names)
                {
                    Console.WriteLine(name);
                }
                """,
                """
                This prints:

                ```text
                3 heroes
                Ayla
                Bram
                Cora
                ```

                The program from the Concept. WriteAllLines puts each name on a line of its own in party.txt. ReadAllLines reads the file back and cuts it into lines, so `names` is an array of three strings, just like `party`.

                The file sits in the working directory between the two calls. The array that comes back is a new one, made from what's in the file, not the array you wrote.

                **Try this:** add "Dain" to the end of the party array. Both the count and the list grow, with no other change.
                """),
            new WorkedExample(
                "A journal that grows",
                """
                File.WriteAllLines("journal.txt", ["Day 1: Left Emberfall by the Ember Road."]);
                File.AppendAllLines("journal.txt", ["Day 2: Crossed the Ashen Ford."]);
                File.AppendAllText("journal.txt", "Day 3: Camped by the Hollow Barrow." + Environment.NewLine);

                string[] entries = File.ReadAllLines("journal.txt");
                for (int i = 0; i < entries.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {entries[i]}");
                }
                """,
                """
                This prints:

                ```text
                1. Day 1: Left Emberfall by the Ember Road.
                2. Day 2: Crossed the Ashen Ford.
                3. Day 3: Camped by the Hollow Barrow.
                ```

                WriteAllLines starts the journal with one entry. AppendAllLines adds a line after it, leaving day 1 alone. AppendAllText adds day 3, and `+ Environment.NewLine` finishes its line, so anything appended later would start on a line of its own.

                The for loop counts from 0, so `i + 1` numbers the entries from 1, the way a reader expects.

                **Try this:** change the first line's WriteAllLines to AppendAllLines. The output is the same: AppendAllLines makes the file when it isn't there yet.
                """),
            new WorkedExample(
                "Records in lines",
                """
                File.WriteAllLines("party.txt", ["Ayla|5|120", "Bram|4|75", "Cora|6|210"]);

                int totalGold = 0;
                foreach (string line in File.ReadAllLines("party.txt"))
                {
                    string[] parts = line.Split('|');
                    string name = parts[0];
                    int level = int.Parse(parts[1]);
                    int gold = int.Parse(parts[2]);
                    Console.WriteLine($"{name}, level {level}: {gold} gold");
                    totalGold += gold;
                }

                Console.WriteLine($"The party holds {totalGold} gold.");
                """,
                """
                This prints:

                ```text
                Ayla, level 5: 120 gold
                Bram, level 4: 75 gold
                Cora, level 6: 210 gold
                The party holds 405 gold.
                ```

                Each line holds one hero, with the values separated by `|`. A file only holds text, so the numbers come back as text too: Split cuts the line into its three parts, and int.Parse turns two of them back into numbers.

                A `|` is a good separator here because no name or number ever contains one. A comma would break the moment a hero was called "Bram, the Bold".

                **Try this:** append a fourth hero, `Dain|2|30`, with AppendAllLines before the loop, and check the new total.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                File.WriteAllLines("party.txt", ["Ayla", "Bram"]);
                File.WriteAllLines("party.txt", ["Cora"]);
                Console.WriteLine(File.ReadAllLines("party.txt").Length);
                """,
                "What number is printed?",
                ["1", "3", "2", "0"],
                0,
                "WriteAllLines overwrites the file, like WriteAllText. The second call throws away Ayla and Bram and leaves only Cora."),
            new PredictQuestion(
                """
                File.AppendAllText("log.txt", "Wolf slain.");
                File.AppendAllText("log.txt", "Boar slain.");
                foreach (string line in File.ReadAllLines("log.txt"))
                {
                    Console.WriteLine(line);
                }
                """,
                "What does this print?",
                ["Wolf slain.Boar slain., all on one line", "Wolf slain. and Boar slain., on two lines", "Only Boar slain.", "Nothing, because log.txt didn't exist"],
                0,
                "AppendAllText adds text exactly as it's given, and neither text ends with a line break. So the file holds one line, with the two entries run together."),
            new PredictQuestion(
                """
                File.AppendAllLines("quests.txt", ["Find the miller's dog"]);
                File.AppendAllLines("quests.txt", ["Clear the cellar"]);
                string[] quests = File.ReadAllLines("quests.txt");
                Console.WriteLine(quests[^1]);
                """,
                "In a fresh, empty folder, what does this print?",
                ["Clear the cellar", "Find the miller's dog", "An empty line, because the file ends with a line break", "Nothing: it throws, because quests.txt didn't exist"],
                0,
                "AppendAllLines makes the file the first time. ReadAllLines doesn't make an empty line from the final line break, so the last element is the last quest."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.7.3.e1",
                Tier = ExerciseTier.Core,
                Title = "The inn's menu",
                Prompt = """
                    Write a program that writes the menu `["Bread", "Stew", "Ale"]` to `menu.txt` with WriteAllLines, then reads it back with ReadAllLines and prints how many dishes there are, and each dish after a dash:

                    ```text
                    Menu: 3 dishes
                    - Bread
                    - Stew
                    - Ale
                    ```
                    """,
                ExpectedOutput = """
                    Menu: 3 dishes
                    - Bread
                    - Stew
                    - Ale
                    """,
                MustContain = ["File.WriteAllLines(\"menu.txt\"", "File.ReadAllLines(\"menu.txt\")"],
                MustNotContain = ["3 dishes", "- Bread"],
                Hint = "It's the first example with different names: write the array, read it back into a new array, then print its Length and each element.",
                Solution = """
                    File.WriteAllLines("menu.txt", ["Bread", "Stew", "Ale"]);

                    string[] dishes = File.ReadAllLines("menu.txt");
                    Console.WriteLine($"Menu: {dishes.Length} dishes");
                    foreach (string dish in dishes)
                    {
                        Console.WriteLine($"- {dish}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Add, don't wipe",
                Prompt = """
                    This journal should keep both days, but only day 2 is left when it's read back. Change one line so the second entry is added to the end of the file. The program should print:

                    ```text
                    Day 1: Left Emberfall.
                    Day 2: Reached the Ashen Ford.
                    ```
                    """,
                StarterCode = """
                    File.WriteAllLines("journal.txt", ["Day 1: Left Emberfall."]);
                    File.WriteAllLines("journal.txt", ["Day 2: Reached the Ashen Ford."]);

                    foreach (string entry in File.ReadAllLines("journal.txt"))
                    {
                        Console.WriteLine(entry);
                    }
                    """,
                ExpectedOutput = """
                    Day 1: Left Emberfall.
                    Day 2: Reached the Ashen Ford.
                    """,
                MustContain = ["File.AppendAllLines(\"journal.txt\""],
                Hint = "WriteAllLines overwrites. Which method adds lines to the end and keeps what's there?",
                Solution = """
                    File.WriteAllLines("journal.txt", ["Day 1: Left Emberfall."]);
                    File.AppendAllLines("journal.txt", ["Day 2: Reached the Ashen Ford."]);

                    foreach (string entry in File.ReadAllLines("journal.txt"))
                    {
                        Console.WriteLine(entry);
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A tally of kills",
                Prompt = """
                    Write a program that appends three kills to `kills.txt` with AppendAllText, `Wolf`, then `Boar`, then `Bandit`, each followed by `Environment.NewLine`. Then read the file with ReadAllLines, print each kill, and print how many there were:

                    ```text
                    Wolf
                    Boar
                    Bandit
                    3 kills recorded
                    ```
                    """,
                ExpectedOutput = """
                    Wolf
                    Boar
                    Bandit
                    3 kills recorded
                    """,
                MustContain = ["File.AppendAllText(\"kills.txt\"", "Environment.NewLine", "File.ReadAllLines(\"kills.txt\")"],
                MustNotContain = ["3 kills"],
                Hint = "Each AppendAllText call adds one name plus Environment.NewLine. The count is the Length of the array ReadAllLines gives back.",
                Solution = """
                    File.AppendAllText("kills.txt", "Wolf" + Environment.NewLine);
                    File.AppendAllText("kills.txt", "Boar" + Environment.NewLine);
                    File.AppendAllText("kills.txt", "Bandit" + Environment.NewLine);

                    string[] kills = File.ReadAllLines("kills.txt");
                    foreach (string kill in kills)
                    {
                        Console.WriteLine(kill);
                    }

                    Console.WriteLine($"{kills.Length} kills recorded");
                    """,
            },
            new Exercise
            {
                Id = "4.7.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Read the records",
                Prompt = """
                    The program writes each hero's name and gold to `party.txt`, separated by `|`. Read the file back, line by line, and print each hero's gold:

                    ```text
                    Ayla has 120 gold.
                    Bram has 75 gold.
                    Cora has 210 gold.
                    ```
                    """,
                StarterCode = """
                    File.WriteAllLines("party.txt", ["Ayla|120", "Bram|75", "Cora|210"]);

                    // Read party.txt back, line by line, and print each hero's gold.
                    """,
                ExpectedOutput = """
                    Ayla has 120 gold.
                    Bram has 75 gold.
                    Cora has 210 gold.
                    """,
                MustContain = ["File.ReadAllLines(\"party.txt\")", ".Split('|')"],
                MustNotContain = ["Ayla has", "Bram has"],
                Hint = "foreach over ReadAllLines, then Split each line on '|': the name is part 0 and the gold is part 1.",
                Solution = """
                    File.WriteAllLines("party.txt", ["Ayla|120", "Bram|75", "Cora|210"]);

                    foreach (string line in File.ReadAllLines("party.txt"))
                    {
                        string[] parts = line.Split('|');
                        Console.WriteLine($"{parts[0]} has {parts[1]} gold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the journal",
                Prompt = """
                    Without looking back, write a program that adds three entries to `journal.txt`, one AppendAllLines call each:

                    - `Day 1: Left Emberfall.`
                    - `Day 2: Crossed the Ashen Ford.`
                    - `Day 3: Slept at the Hollow Barrow.`

                    Then read the file, print every entry numbered from 1, and print the last one again after `Latest: `:

                    ```text
                    1. Day 1: Left Emberfall.
                    2. Day 2: Crossed the Ashen Ford.
                    3. Day 3: Slept at the Hollow Barrow.
                    Latest: Day 3: Slept at the Hollow Barrow.
                    ```
                    """,
                ExpectedOutput = """
                    1. Day 1: Left Emberfall.
                    2. Day 2: Crossed the Ashen Ford.
                    3. Day 3: Slept at the Hollow Barrow.
                    Latest: Day 3: Slept at the Hollow Barrow.
                    """,
                MustContain = ["File.AppendAllLines(\"journal.txt\"", "File.ReadAllLines(\"journal.txt\")"],
                MustNotContain = ["1. Day", "Latest: Day"],
                Hint = "AppendAllLines takes a collection of lines, so a single entry goes in square brackets. A for loop gives you the number, and ^1 is the last element (lesson 1.15.2).",
                Solution = """
                    File.AppendAllLines("journal.txt", ["Day 1: Left Emberfall."]);
                    File.AppendAllLines("journal.txt", ["Day 2: Crossed the Ashen Ford."]);
                    File.AppendAllLines("journal.txt", ["Day 3: Slept at the Hollow Barrow."]);

                    string[] entries = File.ReadAllLines("journal.txt");
                    for (int i = 0; i < entries.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {entries[i]}");
                    }

                    Console.WriteLine($"Latest: {entries[^1]}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Count the loot",
                Prompt = """
                    Write a program that writes this event log to `events.txt` with WriteAllLines:

                    `["loot: 12 gold", "fight: wolf", "loot: 30 gold", "fight: boar", "loot: 5 gold"]`

                    Read it back, keep only the lines that start with `loot: ` using Where, and add up the gold in them: the number is the second word of each line. Print:

                    ```text
                    Loot lines: 3
                    Gold found: 47
                    ```
                    """,
                ExpectedOutput = """
                    Loot lines: 3
                    Gold found: 47
                    """,
                MustContain = ["File.ReadAllLines(\"events.txt\")", ".Where("],
                MustNotContain = ["47", "lines: 3"],
                Hint = "ReadAllLines gives an array, so LINQ works on it straight away: Where with StartsWith, then ToList. For the gold, Split each line on ' ' and parse part 1, and Sum adds them up.",
                Solution = """
                    File.WriteAllLines("events.txt", ["loot: 12 gold", "fight: wolf", "loot: 30 gold", "fight: boar", "loot: 5 gold"]);

                    List<string> loot = File.ReadAllLines("events.txt")
                        .Where(line => line.StartsWith("loot: "))
                        .ToList();
                    int gold = loot.Sum(line => int.Parse(line.Split(' ')[1]));

                    Console.WriteLine($"Loot lines: {loot.Count}");
                    Console.WriteLine($"Gold found: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Drink a potion",
                Prompt = """
                    The hero's bag is kept in `bag.txt`, one item a line. Without changing the first line, drink one potion: read the file into a `List<string>`, remove the first `Potion`, and write the list back to the file. The last line then prints:

                    ```text
                    Bag: Torch, Rope, Potion
                    ```
                    """,
                StarterCode = """
                    File.WriteAllLines("bag.txt", ["Torch", "Potion", "Rope", "Potion"]);

                    // Drink one potion: take the first "Potion" line out of the file.

                    Console.WriteLine($"Bag: {string.Join(", ", File.ReadAllLines("bag.txt"))}");
                    """,
                ExpectedOutput = "Bag: Torch, Rope, Potion",
                MustContain = ["List<string>", ".Remove(\"Potion\")"],
                MustNotContain = ["\"Torch\", \"Rope\""],
                Hint = "A file can't lose a line in the middle by itself. Read all the lines into a list with [.. File.ReadAllLines(...)], change the list, then WriteAllLines it back over the file.",
                Solution = """
                    File.WriteAllLines("bag.txt", ["Torch", "Potion", "Rope", "Potion"]);

                    List<string> bag = [.. File.ReadAllLines("bag.txt")];
                    bag.Remove("Potion");
                    File.WriteAllLines("bag.txt", bag);

                    Console.WriteLine($"Bag: {string.Join(", ", File.ReadAllLines("bag.txt"))}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's guest book",
                Prompt = """
                    A night at the inn costs 1 gold. Write a method `void SignIn(string guest, int nights)` that appends one line, `GUEST|NIGHTS`, to `guests.txt`. Sign in Bram for 1 night, Ayla for 2, Cora for 2, then Ayla again for 1.

                    Then read the guest book and add up each guest's nights, in a SortedDictionary so the names come out in order. Print each guest's total, with `night` for 1 and `nights` otherwise, and the inn's takings:

                    ```text
                    Ayla: 3 nights
                    Bram: 1 night
                    Cora: 2 nights
                    Takings: 6 gold
                    ```
                    """,
                ExpectedOutput = """
                    Ayla: 3 nights
                    Bram: 1 night
                    Cora: 2 nights
                    Takings: 6 gold
                    """,
                MustContain = ["void SignIn(string guest, int nights)", "File.AppendAllLines(", "File.ReadAllLines(", "SortedDictionary<string, int>"],
                MustNotContain = ["Takings: 6", "3 nights"],
                Hint = "SignIn appends [$\"{guest}|{nights}\"]. When reading, Split each line on '|' and add its nights to the guest's total with GetValueOrDefault, which gives 0 for a guest not seen yet.",
                Solution = """
                    SignIn("Bram", 1);
                    SignIn("Ayla", 2);
                    SignIn("Cora", 2);
                    SignIn("Ayla", 1);

                    SortedDictionary<string, int> stays = new SortedDictionary<string, int>();
                    foreach (string line in File.ReadAllLines("guests.txt"))
                    {
                        string[] parts = line.Split('|');
                        string name = parts[0];
                        stays[name] = stays.GetValueOrDefault(name) + int.Parse(parts[1]);
                    }

                    int takings = 0;
                    foreach (KeyValuePair<string, int> stay in stays)
                    {
                        string word = stay.Value == 1 ? "night" : "nights";
                        Console.WriteLine($"{stay.Key}: {stay.Value} {word}");
                        takings += stay.Value;
                    }

                    Console.WriteLine($"Takings: {takings} gold");

                    void SignIn(string guest, int nights) => File.AppendAllLines("guests.txt", [$"{guest}|{nights}"]);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.7.3.d1",
                Prompt = """
                    This journal should hold three entries, but it says there's only one, and all three days come out on a single line. Fix Record so the program prints:

                    ```text
                    Entries: 3
                    Day 1: Left Emberfall.
                    Day 2: Crossed the Ashen Ford.
                    Day 3: Reached the Hollow Barrow.
                    ```
                    """,
                BrokenCode = """
                    Record("Day 1: Left Emberfall.");
                    Record("Day 2: Crossed the Ashen Ford.");
                    Record("Day 3: Reached the Hollow Barrow.");

                    string[] entries = File.ReadAllLines("journal.txt");
                    Console.WriteLine($"Entries: {entries.Length}");
                    foreach (string entry in entries)
                    {
                        Console.WriteLine(entry);
                    }

                    void Record(string entry) => File.AppendAllText("journal.txt", entry);
                    """,
                ExpectedOutput = """
                    Entries: 3
                    Day 1: Left Emberfall.
                    Day 2: Crossed the Ashen Ford.
                    Day 3: Reached the Hollow Barrow.
                    """,
                Hint = "AppendAllText adds exactly what it's given. What has to come after each entry so the next one starts on a new line?",
                Solution = """
                    Record("Day 1: Left Emberfall.");
                    Record("Day 2: Crossed the Ashen Ford.");
                    Record("Day 3: Reached the Hollow Barrow.");

                    string[] entries = File.ReadAllLines("journal.txt");
                    Console.WriteLine($"Entries: {entries.Length}");
                    foreach (string entry in entries)
                    {
                        Console.WriteLine(entry);
                    }

                    void Record(string entry) => File.AppendAllText("journal.txt", entry + Environment.NewLine);
                    """,
            },
            new DebugDrill
            {
                Id = "4.7.3.d2",
                Prompt = """
                    The bestiary should list every foe the party has met, but it only remembers the last one, `Bandit`. Fix it so it prints:

                    ```text
                    Wolf, Boar, Bandit
                    ```
                    """,
                BrokenCode = """
                    string[] foes = ["Wolf", "Boar", "Bandit"];
                    foreach (string foe in foes)
                    {
                        File.WriteAllLines("bestiary.txt", [foe]);
                    }

                    Console.WriteLine(string.Join(", ", File.ReadAllLines("bestiary.txt")));
                    """,
                ExpectedOutput = "Wolf, Boar, Bandit",
                Hint = "Each turn of the loop writes the file again from nothing. Which method keeps what's already there?",
                Solution = """
                    string[] foes = ["Wolf", "Boar", "Bandit"];
                    foreach (string foe in foes)
                    {
                        File.AppendAllLines("bestiary.txt", [foe]);
                    }

                    Console.WriteLine(string.Join(", ", File.ReadAllLines("bestiary.txt")));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does File.ReadAllLines give back?",
                null,
                ["A string[] with one element for each line, without the line breaks", "One string holding the whole file", "A List<string> of the lines", "The number of lines in the file"],
                0,
                "It reads the whole file and cuts it into lines, giving back an array. ReadAllText is the one that gives back a single string."),
            new QuizQuestion(
                "What does it mean to append to a file?",
                null,
                ["To add to the end of it, keeping what's already there", "To replace everything in it", "To add to the start of it", "To make a copy of it"],
                0,
                "Appending adds at the end and leaves the rest alone, the way a journal gets a new entry. WriteAllLines and WriteAllText replace everything instead."),
            new QuizQuestion(
                "Why does this journal end up as one long line?",
                "File.AppendAllText(\"journal.txt\", \"Day 1.\");\nFile.AppendAllText(\"journal.txt\", \"Day 2.\");",
                ["AppendAllText adds text exactly as given, and there's no line break between the entries", "AppendAllText overwrites the file each time", "A file can only hold one line", "ReadAllLines joins the lines together"],
                0,
                "AppendAllText never adds anything of its own. End each entry with Environment.NewLine, or use AppendAllLines, which ends every line for you."),
            new QuizQuestion(
                "What is Environment.NewLine?",
                null,
                ["The line break of the device the program runs on: \\n on Android and Linux, \\r\\n on Windows", "Always \\r\\n, on every device", "A method that adds an empty line to a file", "The last line of a file"],
                0,
                "Different systems end lines differently. Environment.NewLine is the right one for the device, and WriteAllLines and AppendAllLines use it too."),
            new QuizQuestion(
                "A file is written with File.WriteAllLines(\"bag.txt\", [\"Rope\", \"Torch\"]). How many elements does File.ReadAllLines(\"bag.txt\") give back?",
                null,
                ["2", "3, because the last line break makes an empty line", "1", "4"],
                0,
                "WriteAllLines ends every line with a line break, the last one included, but ReadAllLines doesn't turn that final break into an extra empty line."),
        ],
        RecapCards =
        [
            new RecapCard("4.7.3.c1", "What does File.ReadAllLines give back?", "A string array with one element for each line of the file, without the line breaks."),
            new RecapCard("4.7.3.c2", "What does append mean?", "To add to the end of something, such as new lines at the end of a file, keeping what's already there."),
            new RecapCard("4.7.3.c3", "AppendAllLines or AppendAllText?", "AppendAllLines adds whole lines, each ended with a line break. AppendAllText adds text exactly as given, so end it with Environment.NewLine."),
            new RecapCard("4.7.3.c4", "What is Environment.NewLine?", "The line break of the device the program runs on: a line feed on Android and Linux, a carriage return and a line feed on Windows."),
        ],
    };

    private static LessonContent FoldersDirectoryAndDirectoryInfo() => new()
    {
        LessonId = "4.7.4",
        Concept = """
            So far every file has sat loose in the working directory. A real game keeps dozens: save slots, autosaves, backups, the journal, the settings. Sorted into folders, the game can list just the saves for its Load screen, or clear out one hero's files without touching anyone else's.

            A **directory** is another word for a folder. .NET's Directory class makes, lists and deletes folders, the way the File class works with files.

            **Why you'd want it.** Emberfall's Load screen needs a list of the save slots. With every save in a saves folder, that list is one call away.

            Think of a filing cabinet. Each drawer has a label, holds papers, and can hold smaller folders too. Emptying one drawer leaves the others alone.

            **The smallest program:**

            ```
            Directory.CreateDirectory("saves");
            File.WriteAllText(Path.Combine("saves", "slot2.txt"), "Bram, level 3");
            File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla, level 5");

            string[] files = Directory.GetFiles("saves");
            Array.Sort(files);
            foreach (string file in files)
            {
                Console.WriteLine(Path.GetFileName(file));
            }
            ```

            ```text
            slot1.txt
            slot2.txt
            ```

            **Piece by piece:**

            - `Directory.CreateDirectory("saves")` makes a folder called saves in the working directory. If it's already there, it does nothing, so a game can call it every time it starts. Given `Path.Combine("saves", "autosaves")`, it makes both folders.
            - The files go into the folder through a path made with Path.Combine (lesson 4.7.1). The folder comes first: writing into one that doesn't exist throws a DirectoryNotFoundException.
            - `Directory.GetFiles("saves")` gives back the folder's files as a `string[]`. Each one has the folder in front, such as `saves/slot1.txt` on a phone, so Path.GetFileName takes the name off the end.
            - The order GetFiles gives isn't guaranteed, and can differ from one device to the next. `Array.Sort` (lesson 1.8.8) puts it in order.

            **Only some files.** `Directory.GetFiles("saves", "*.txt")` gives back only the files whose names match the pattern. The `*` is a **wildcard**: a character in a search pattern that stands for other characters. `*` matches any number of characters, even none, and `?` matches exactly one, so `slot?.txt` matches slot1.txt but not slot10.txt.

            **More about folders:**

            - `Directory.Exists("saves")` is true when there's a folder with that name. File.Exists is false for a folder: it only looks for files.
            - `Directory.GetDirectories("saves")` lists the folders inside saves, each with the same path in front.
            - `Directory.Delete("saves", recursive: true)` deletes the folder and everything inside it, for good. Without `recursive: true`, Delete only removes an empty folder, and throws an IOException for one with anything in it.

            **One folder as an object.** A DirectoryInfo stands for one folder, and a FileInfo for one file. Make one with new and a path, then ask it as many questions as you like:

            ```
            DirectoryInfo saves = new DirectoryInfo("saves");
            foreach (FileInfo file in saves.GetFiles().OrderBy(info => info.Name))
            {
                Console.WriteLine($"{file.Name} is {file.Length} bytes");
            }
            ```

            A FileInfo's Name is the file's name, Extension is its extension with the dot, and Length is its size in bytes, as a long. A DirectoryInfo has a Name too, and its GetFiles gives back FileInfo objects instead of strings. Use Directory and File for one quick job, and the objects when you want several facts about each file.

            **The rules:**

            1. `Directory.CreateDirectory(path)` makes the folder and any missing folders above it, and does nothing if it's already there.
            2. `GetFiles` lists files, and takes a pattern to choose some; `GetDirectories` lists folders. Each result starts with the folder you gave.
            3. Sort a listing before you rely on its order.
            4. `Directory.Exists` is for folders, `File.Exists` for files.
            5. `Directory.Delete(path, recursive: true)` removes a folder and all of it, for good.
            6. DirectoryInfo and FileInfo are objects for one folder or one file, with Name, Extension and Length.

            **Common mistakes:**

            - Writing into a folder before making it: a DirectoryNotFoundException.
            - Printing what GetFiles gives back as it is, folder and separator included, instead of just the names.
            - Trusting the order GetFiles happens to give on your own device.
            - Directory.Delete without `recursive: true` on a folder with files in it: an IOException.
            - `string[] names = saves.GetFiles();` on a DirectoryInfo: **CS0029**, Cannot implicitly convert type 'System.IO.FileInfo[]' to 'string[]'. Its GetFiles gives back FileInfo objects.
            """,
        UnderTheHood = """
            **What a folder is.** On the disk, a folder is a record the system keeps: a list of the names inside it, each pointing at where that file's bytes, or that folder's own list, are stored. Listing a folder reads that list, without opening any of the files.

            **Why there's no order.** Each kind of disk keeps that list in whatever order suits it: some keep the names sorted, some in the order they were added, some in an order that makes finding one name fast. .NET hands the names on as it finds them, which is why Microsoft's documentation says the order isn't guaranteed.

            **One at a time.** `Directory.EnumerateFiles` gives the same names as GetFiles, but as a sequence (lesson 3.4.1) that's read as the loop goes, so a loop can start before a huge folder has been read to the end. GetFiles reads every name into an array first.

            **Facts that wait.** A FileInfo reads the file's facts the first time you ask for one, then keeps them. If the file changes afterwards, the FileInfo still says what it was until you call its Refresh method. So make a FileInfo after the file is written, or call Refresh.

            **Deleting for good.** The bin some devices have for things you delete by hand isn't used here. Directory.Delete and File.Delete remove things at once, so a game should only ever delete inside its own folders, and only what it's sure about.
            """,
        Words =
        [
            new GlossaryWord("wildcard", "A character in a search pattern that stands for other characters, such as the * in *.txt, which matches every name ending in .txt."),
        ],
        Examples =
        [
            new WorkedExample(
                "Slots in a folder",
                """
                Directory.CreateDirectory("saves");
                File.WriteAllText(Path.Combine("saves", "slot2.txt"), "Bram, level 3");
                File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla, level 5");

                string[] files = Directory.GetFiles("saves");
                Array.Sort(files);
                foreach (string file in files)
                {
                    Console.WriteLine(Path.GetFileName(file));
                }
                """,
                """
                This prints:

                ```text
                slot1.txt
                slot2.txt
                ```

                The program from the Concept. CreateDirectory makes the saves folder, and the two writes put a file in it each. GetFiles gives back `saves/slot2.txt` and `saves/slot1.txt` on a phone, or `saves\slot2.txt` and `saves\slot1.txt` on Windows, in no promised order.

                Array.Sort puts the paths in order, and since they all start with the same folder, that sorts them by file name. Path.GetFileName keeps just the part after the last separator, so the output is the same on every device.

                **Try this:** call `Directory.CreateDirectory("saves");` a second time, just before GetFiles. Nothing changes: the folder is already there, so it's left alone, files and all.
                """),
            new WorkedExample(
                "Only the saves",
                """
                Directory.CreateDirectory(Path.Combine("saves", "autosaves"));
                File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla, level 5");
                File.WriteAllText(Path.Combine("saves", "slot2.txt"), "Bram, level 3");
                File.WriteAllText(Path.Combine("saves", "notes.md"), "Remember the ford.");
                File.WriteAllText(Path.Combine("saves", "autosaves", "inn.txt"), "Ayla, level 5");

                Console.WriteLine("Save slots:");
                foreach (string file in Directory.GetFiles("saves", "slot*.txt").Order())
                {
                    Console.WriteLine($"  {Path.GetFileNameWithoutExtension(file)}");
                }

                Console.WriteLine("Folders:");
                foreach (string folder in Directory.GetDirectories("saves").Order())
                {
                    Console.WriteLine($"  {Path.GetFileName(folder)}");
                }
                """,
                """
                This prints:

                ```text
                Save slots:
                  slot1
                  slot2
                Folders:
                  autosaves
                ```

                One CreateDirectory call makes both saves and the autosaves folder inside it. The pattern `slot*.txt` matches any name that starts with slot and ends with .txt, so notes.md is left out. GetFiles only looks in the folder you name, so inn.txt, one folder further down, isn't listed either.

                GetDirectories lists the folders inside saves. Path.GetFileName works on a folder's path too, giving its own name. `Order()` (lesson 3.8.4) sorts each listing before it's printed.

                **Try this:** change the pattern to `"*"`. Now notes.md appears among the save slots, without its extension.
                """),
            new WorkedExample(
                "Facts about each file",
                """
                Directory.CreateDirectory("saves");
                File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla, level 5, 120 gold");
                File.WriteAllText(Path.Combine("saves", "slot2.txt"), "Bram, level 3");

                DirectoryInfo saves = new DirectoryInfo("saves");
                Console.WriteLine($"In {saves.Name}:");
                foreach (FileInfo file in saves.GetFiles().OrderBy(info => info.Name))
                {
                    Console.WriteLine($"  {file.Name}: {file.Length} bytes");
                }

                Directory.Delete("saves", recursive: true);
                Console.WriteLine($"Still there: {Directory.Exists("saves")}");
                """,
                """
                This prints:

                ```text
                In saves:
                  slot1.txt: 23 bytes
                  slot2.txt: 13 bytes
                Still there: False
                ```

                The DirectoryInfo stands for the saves folder, and its Name is just `saves`. Its GetFiles gives back a FileInfo for each file, and OrderBy (lesson 3.8.4) sorts them by Name. Each FileInfo knows its file's size: every character here is ASCII, one byte each in UTF-8 (lesson 1.11.8), so 23 characters make 23 bytes.

                Then Directory.Delete with `recursive: true` removes the folder and both files inside it, and Directory.Exists confirms it's gone.

                **Try this:** take out `recursive: true`. The folder still has files in it, so Delete throws an IOException, and the program stops before the last line.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Directory.CreateDirectory("saves");
                File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla");
                Directory.CreateDirectory("saves");
                Console.WriteLine(Directory.GetFiles("saves").Length);
                """,
                "What does this print?",
                ["1", "0", "Nothing: it throws, because saves already exists", "2"],
                0,
                "CreateDirectory does nothing when the folder is already there. It doesn't empty it, so slot1.txt is still inside."),
            new PredictQuestion(
                """
                Directory.CreateDirectory("saves");
                File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla");
                File.WriteAllText(Path.Combine("saves", "slot2.txt"), "Bram");
                File.WriteAllText(Path.Combine("saves", "slot10.txt"), "Cora");
                File.WriteAllText(Path.Combine("saves", "notes.txt"), "Buy rope");
                Console.WriteLine(Directory.GetFiles("saves", "slot?.txt").Length);
                """,
                "What number is printed?",
                ["2", "3", "4", "1"],
                0,
                "? matches exactly one character, so slot1.txt and slot2.txt match. slot10.txt has two characters there, and notes.txt doesn't start with slot."),
            new PredictQuestion(
                """
                Directory.CreateDirectory("journal");
                Console.WriteLine(File.Exists("journal"));
                Console.WriteLine(Directory.Exists("journal"));
                """,
                "What does this print?",
                ["False, then True", "True, then True", "True, then False", "False, then False"],
                0,
                "journal is a folder, not a file. File.Exists only looks for files, so it says False; Directory.Exists says True."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.7.4.e1",
                Tier = ExerciseTier.Core,
                Title = "A folder for the journal",
                Prompt = """
                    Write a program that makes a folder called `journal`, writes `Left Emberfall.` to `day1.txt` and `Crossed the Ashen Ford.` to `day2.txt` inside it, then lists the folder's files by name, sorted:

                    ```text
                    day1.txt
                    day2.txt
                    ```
                    """,
                ExpectedOutput = """
                    day1.txt
                    day2.txt
                    """,
                MustContain = ["Directory.CreateDirectory(\"journal\")", "Directory.GetFiles(\"journal\")", "Path.Combine(\"journal\""],
                MustNotContain = ["WriteLine(\"day"],
                Hint = "Copy the shape of the first example: make the folder, write each file with Path.Combine(\"journal\", ...), then sort what GetFiles gives back and print Path.GetFileName of each.",
                Solution = """
                    Directory.CreateDirectory("journal");
                    File.WriteAllText(Path.Combine("journal", "day1.txt"), "Left Emberfall.");
                    File.WriteAllText(Path.Combine("journal", "day2.txt"), "Crossed the Ashen Ford.");

                    string[] days = Directory.GetFiles("journal");
                    Array.Sort(days);
                    foreach (string day in days)
                    {
                        Console.WriteLine(Path.GetFileName(day));
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The folder comes first",
                Prompt = """
                    This program stops with a DirectoryNotFoundException, because there's no saves folder to write into. Add one line so it prints:

                    ```text
                    Ayla, level 5
                    ```
                    """,
                StarterCode = """
                    File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla, level 5");
                    Console.WriteLine(File.ReadAllText(Path.Combine("saves", "slot1.txt")));
                    """,
                ExpectedOutput = "Ayla, level 5",
                MustContain = ["Directory.CreateDirectory(\"saves\")"],
                Hint = "Writing a file never makes the folder it goes in. Which Directory method makes it, and where does that line have to go?",
                Solution = """
                    Directory.CreateDirectory("saves");
                    File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla, level 5");
                    Console.WriteLine(File.ReadAllText(Path.Combine("saves", "slot1.txt")));
                    """,
            },
            new Exercise
            {
                Id = "4.7.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Is it there?",
                Prompt = """
                    Finish the program: make the `saves` folder where the first comment says, and where the second one says, print whether File.Exists finds a file called `saves`. It should print:

                    ```text
                    Before: False
                    After: True
                    A file? False
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"Before: {Directory.Exists("saves")}");
                    // Make the saves folder here.
                    Console.WriteLine($"After: {Directory.Exists("saves")}");
                    // Print whether File.Exists finds a file called saves.
                    """,
                ExpectedOutput = """
                    Before: False
                    After: True
                    A file? False
                    """,
                MustContain = ["Directory.CreateDirectory(\"saves\")", "File.Exists(\"saves\")"],
                MustNotContain = ["? False", "After: True"],
                Hint = "One line makes the folder. The last line prints File.Exists(\"saves\") inside an interpolated string, the way the other two print Directory.Exists.",
                Solution = """
                    Console.WriteLine($"Before: {Directory.Exists("saves")}");
                    Directory.CreateDirectory("saves");
                    Console.WriteLine($"After: {Directory.Exists("saves")}");
                    Console.WriteLine($"A file? {File.Exists("saves")}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Only the codex entries",
                Prompt = """
                    Write a program that makes a folder called `codex` and writes three files into it:

                    - `wolves.txt`: `Hunt in packs.`
                    - `boars.txt`: `Charge when cornered.`
                    - `sketch.md`: `A map of the den.`

                    Then list only the `.txt` files, using the pattern `"*.txt"`, sorted, each printed without its extension:

                    ```text
                    boars
                    wolves
                    ```
                    """,
                ExpectedOutput = """
                    boars
                    wolves
                    """,
                MustContain = ["\"*.txt\"", "Path.GetFileNameWithoutExtension("],
                MustNotContain = ["WriteLine(\"boars", "WriteLine(\"wolves"],
                Hint = "GetFiles takes the pattern as its second argument. Sort what it gives back, then print Path.GetFileNameWithoutExtension of each path.",
                Solution = """
                    Directory.CreateDirectory("codex");
                    File.WriteAllText(Path.Combine("codex", "wolves.txt"), "Hunt in packs.");
                    File.WriteAllText(Path.Combine("codex", "boars.txt"), "Charge when cornered.");
                    File.WriteAllText(Path.Combine("codex", "sketch.md"), "A map of the den.");

                    string[] entries = Directory.GetFiles("codex", "*.txt");
                    Array.Sort(entries);
                    foreach (string entry in entries)
                    {
                        Console.WriteLine(Path.GetFileNameWithoutExtension(entry));
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the Load screen",
                Prompt = """
                    Without looking back, write a program that makes a `saves` folder with three files in it:

                    - `slot1.txt`: `Ayla, level 5`
                    - `slot2.txt`: `Bram, level 3`
                    - `slot3.txt`: `Cora, level 7`

                    Then print a Load screen: a heading, and for each file, in order, its name without the extension and what's in it:

                    ```text
                    Load which save?
                    slot1: Ayla, level 5
                    slot2: Bram, level 3
                    slot3: Cora, level 7
                    ```
                    """,
                ExpectedOutput = """
                    Load which save?
                    slot1: Ayla, level 5
                    slot2: Bram, level 3
                    slot3: Cora, level 7
                    """,
                MustContain = ["Directory.CreateDirectory(", "Directory.GetFiles(", "File.ReadAllText("],
                MustNotContain = ["slot1: Ayla", "WriteLine(\"slot"],
                Hint = "Each path GetFiles gives back can go straight to File.ReadAllText. Sort the paths first, and use GetFileNameWithoutExtension for the slot's name.",
                Solution = """
                    Directory.CreateDirectory("saves");
                    File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla, level 5");
                    File.WriteAllText(Path.Combine("saves", "slot2.txt"), "Bram, level 3");
                    File.WriteAllText(Path.Combine("saves", "slot3.txt"), "Cora, level 7");

                    Console.WriteLine("Load which save?");
                    foreach (string file in Directory.GetFiles("saves").Order())
                    {
                        Console.WriteLine($"{Path.GetFileNameWithoutExtension(file)}: {File.ReadAllText(file)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "How big is the codex?",
                Prompt = """
                    Write a program that makes a `codex` folder and writes `Wolves hunt in packs.` to `wolf.txt` and `Boars charge.` to `boar.txt` inside it.

                    Then make a DirectoryInfo for the folder, and go through its FileInfo objects sorted by Name, printing each one's name and Length. Last, print the total:

                    ```text
                    boar.txt: 13 bytes
                    wolf.txt: 21 bytes
                    Codex: 34 bytes
                    ```
                    """,
                ExpectedOutput = """
                    boar.txt: 13 bytes
                    wolf.txt: 21 bytes
                    Codex: 34 bytes
                    """,
                MustContain = ["new DirectoryInfo(\"codex\")", "FileInfo", ".Length"],
                MustNotContain = ["34", "13 bytes", "21 bytes"],
                Hint = "Make the DirectoryInfo after the files are written. Its GetFiles gives FileInfo objects: sort them with OrderBy on Name, and add each Length to a long total.",
                Solution = """
                    Directory.CreateDirectory("codex");
                    File.WriteAllText(Path.Combine("codex", "wolf.txt"), "Wolves hunt in packs.");
                    File.WriteAllText(Path.Combine("codex", "boar.txt"), "Boars charge.");

                    DirectoryInfo codex = new DirectoryInfo("codex");
                    long total = 0;
                    foreach (FileInfo file in codex.GetFiles().OrderBy(info => info.Name))
                    {
                        Console.WriteLine($"{file.Name}: {file.Length} bytes");
                        total += file.Length;
                    }

                    Console.WriteLine($"Codex: {total} bytes");
                    """,
            },
            new Exercise
            {
                Id = "4.7.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Clear out a hero",
                Prompt = """
                    Each hero has a folder of their own inside `saves`. Finish ListHeroes so it prints `Heroes: ` and the names of the folders in saves, sorted and joined with `, `. Then fix the line that deletes Ayla's folder: as it is, it stops with an IOException, because the folder isn't empty. The program should print:

                    ```text
                    Heroes: ayla, bram
                    Deleting ayla...
                    Heroes: bram
                    ```
                    """,
                StarterCode = """
                    Directory.CreateDirectory(Path.Combine("saves", "ayla"));
                    Directory.CreateDirectory(Path.Combine("saves", "bram"));
                    File.WriteAllText(Path.Combine("saves", "ayla", "slot1.txt"), "Ayla, level 5");
                    File.WriteAllText(Path.Combine("saves", "bram", "slot1.txt"), "Bram, level 3");

                    ListHeroes();
                    Console.WriteLine("Deleting ayla...");
                    Directory.Delete(Path.Combine("saves", "ayla"));
                    ListHeroes();

                    void ListHeroes()
                    {
                        // Print "Heroes: " and the folders in saves, sorted, joined with ", ".
                    }
                    """,
                ExpectedOutput = """
                    Heroes: ayla, bram
                    Deleting ayla...
                    Heroes: bram
                    """,
                MustContain = ["Directory.GetDirectories(\"saves\")", "recursive: true"],
                MustNotContain = ["Heroes: ayla", "Heroes: bram"],
                Hint = "In ListHeroes, add Path.GetFileName of each folder GetDirectories gives back to a List<string>, sort it, and join it. The delete needs recursive: true to take the files with it.",
                Solution = """
                    Directory.CreateDirectory(Path.Combine("saves", "ayla"));
                    Directory.CreateDirectory(Path.Combine("saves", "bram"));
                    File.WriteAllText(Path.Combine("saves", "ayla", "slot1.txt"), "Ayla, level 5");
                    File.WriteAllText(Path.Combine("saves", "bram", "slot1.txt"), "Bram, level 3");

                    ListHeroes();
                    Console.WriteLine("Deleting ayla...");
                    Directory.Delete(Path.Combine("saves", "ayla"), recursive: true);
                    ListHeroes();

                    void ListHeroes()
                    {
                        List<string> heroes = [];
                        foreach (string folder in Directory.GetDirectories("saves"))
                        {
                            heroes.Add(Path.GetFileName(folder));
                        }

                        heroes.Sort();
                        Console.WriteLine($"Heroes: {string.Join(", ", heroes)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The autosave shelf",
                Prompt = """
                    Emberfall keeps only the 3 newest autosaves. Write a method `void Autosave(int turn, string text)` that:

                    1. makes sure the `autosaves` folder exists;
                    2. writes the text to a file named `turnNN.txt` in it, with the turn as two digits (`{turn:D2}`), so turn 3 is `turn03.txt`;
                    3. then, while the folder holds more than 3 files, deletes the oldest: the first name in sorted order.

                    Autosave five times: turn 1 `Ayla at the gate`, turn 2 `Ayla at the ford`, turn 3 `Ayla at the barrow`, turn 4 `Ayla in the crypt`, turn 5 `Ayla before the Barrow King`. Then print each autosave left, in order, as its name without the extension and its text:

                    ```text
                    turn03: Ayla at the barrow
                    turn04: Ayla in the crypt
                    turn05: Ayla before the Barrow King
                    ```
                    """,
                ExpectedOutput = """
                    turn03: Ayla at the barrow
                    turn04: Ayla in the crypt
                    turn05: Ayla before the Barrow King
                    """,
                MustContain = ["void Autosave(int turn, string text)", "Directory.GetFiles(", "File.Delete("],
                MustNotContain = ["turn03", "WriteLine(\"turn"],
                Hint = "After writing, sort the folder's files. With 4 files there's 1 too many, so delete the first; in general, delete the first Length - 3. Two-digit names keep turn10 after turn09 when they're sorted.",
                Solution = """
                    Autosave(1, "Ayla at the gate");
                    Autosave(2, "Ayla at the ford");
                    Autosave(3, "Ayla at the barrow");
                    Autosave(4, "Ayla in the crypt");
                    Autosave(5, "Ayla before the Barrow King");

                    foreach (string file in Directory.GetFiles("autosaves").Order())
                    {
                        Console.WriteLine($"{Path.GetFileNameWithoutExtension(file)}: {File.ReadAllText(file)}");
                    }

                    void Autosave(int turn, string text)
                    {
                        Directory.CreateDirectory("autosaves");
                        File.WriteAllText(Path.Combine("autosaves", $"turn{turn:D2}.txt"), text);

                        string[] saves = Directory.GetFiles("autosaves");
                        Array.Sort(saves);
                        for (int i = 0; i < saves.Length - 3; i++)
                        {
                            File.Delete(saves[i]);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.7.4.d1",
                Prompt = """
                    This should list the save files by name, in order, but it prints each file with the saves folder in front, and nothing promises the order either. Fix it so it prints:

                    ```text
                    slot1.txt
                    slot2.txt
                    ```
                    """,
                BrokenCode = """
                    Directory.CreateDirectory("saves");
                    File.WriteAllText(Path.Combine("saves", "slot2.txt"), "Bram, level 3");
                    File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla, level 5");

                    foreach (string file in Directory.GetFiles("saves"))
                    {
                        Console.WriteLine(file);
                    }
                    """,
                ExpectedOutput = """
                    slot1.txt
                    slot2.txt
                    """,
                Hint = "GetFiles gives back paths, not names, in no promised order. Which Path method takes the name off the end, and what puts a listing in order?",
                Solution = """
                    Directory.CreateDirectory("saves");
                    File.WriteAllText(Path.Combine("saves", "slot2.txt"), "Bram, level 3");
                    File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla, level 5");

                    string[] files = Directory.GetFiles("saves");
                    Array.Sort(files);
                    foreach (string file in files)
                    {
                        Console.WriteLine(Path.GetFileName(file));
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.7.4.d2",
                Prompt = """
                    This program should clear out the old autosaves, but after printing the first line it stops with an IOException: the folder isn't empty. Fix it so it prints:

                    ```text
                    Before: True
                    After: False
                    ```
                    """,
                BrokenCode = """
                    Directory.CreateDirectory("autosaves");
                    File.WriteAllText(Path.Combine("autosaves", "inn.txt"), "Ayla, level 5");

                    Console.WriteLine($"Before: {Directory.Exists("autosaves")}");
                    Directory.Delete("autosaves");
                    Console.WriteLine($"After: {Directory.Exists("autosaves")}");
                    """,
                ExpectedOutput = """
                    Before: True
                    After: False
                    """,
                Hint = "On its own, Delete only removes an empty folder. What does it need to be told to take the files inside with it?",
                Solution = """
                    Directory.CreateDirectory("autosaves");
                    File.WriteAllText(Path.Combine("autosaves", "inn.txt"), "Ayla, level 5");

                    Console.WriteLine($"Before: {Directory.Exists("autosaves")}");
                    Directory.Delete("autosaves", recursive: true);
                    Console.WriteLine($"After: {Directory.Exists("autosaves")}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does Directory.CreateDirectory(\"saves\") do when saves already exists?",
                null,
                ["Nothing: the folder is left as it is, files and all", "It empties the folder", "It throws an IOException", "It makes a second folder beside it"],
                0,
                "It only makes what's missing, so it's safe to call every time the game starts. The folder and everything in it are untouched."),
            new QuizQuestion(
                "Why sort what Directory.GetFiles gives back?",
                null,
                ["Its order isn't guaranteed, and can differ from one device to another", "It always gives the newest file first", "Sorting takes the folder off each name", "It gives the files in reverse order"],
                0,
                "GetFiles hands on the names in whatever order the device keeps them. Sort them whenever the order matters, such as on a Load screen."),
            new QuizQuestion(
                "Which files does Directory.GetFiles(\"saves\", \"slot*.txt\") give back?",
                null,
                ["The files in saves whose names start with slot and end with .txt", "Only a file called slot*.txt", "Every file in saves", "Files with exactly one character between slot and .txt"],
                0,
                "The * is a wildcard that matches any text, even none. Exactly one character would be ?, as in slot?.txt."),
            new QuizQuestion(
                "What does Directory.Delete(\"saves\", recursive: true) do?",
                null,
                ["Deletes saves and everything inside it, for good", "Moves saves to the bin", "Deletes only the empty folders inside saves", "Deletes saves only if it's empty"],
                0,
                "recursive: true takes every file and folder inside with it. Without it, Delete only removes an empty folder and throws an IOException otherwise."),
            new QuizQuestion(
                "What does this print?",
                "FileInfo info = new FileInfo(\"slot1.txt\");\nConsole.WriteLine(info.Extension);",
                [".txt", "txt", "slot1", "slot1.txt"],
                0,
                "Extension is the end of the name from the last dot, dot included, just like Path.GetExtension (lesson 4.7.1)."),
        ],
        RecapCards =
        [
            new RecapCard("4.7.4.c1", "What is a directory?", "Another word for a folder. .NET's Directory class makes, lists and deletes folders."),
            new RecapCard("4.7.4.c2", "How do you make sure a folder exists before writing into it?", "Call Directory.CreateDirectory(path). It makes any missing folders and does nothing if they're already there."),
            new RecapCard("4.7.4.c3", "Why sort the names Directory.GetFiles gives back?", "Their order isn't guaranteed and can differ between devices, so sort them before you rely on it."),
            new RecapCard("4.7.4.c4", "What is a wildcard?", "A character in a search pattern that stands for other characters: * matches any number of them and ? exactly one, as in *.txt or slot?.txt."),
            new RecapCard("4.7.4.c5", "What's the difference between Directory.GetFiles and DirectoryInfo.GetFiles?", "Directory.GetFiles gives back paths as strings. DirectoryInfo.GetFiles gives back FileInfo objects, with Name, Extension and Length."),
        ],
    };

    private static LessonContent PathsInDepth() => new()
    {
        LessonId = "4.7.5",
        Concept = """
            Every path so far has been measured from the working directory (lesson 4.7.1), and your own code wrote every one. The moment part of a path comes from outside, such as a save name the player types, it can lead somewhere you never meant.

            A **relative path** is a path measured from the working directory, such as `saves/slot1.txt`. An **absolute path** starts from the top of the drive, so it means the same place wherever the program runs.

            **Why you'd want to know.** Emberfall lets the player name their saves. Typed as a name, `../settings` makes the path `saves/../settings.txt`, which isn't in saves at all, and saving would write over the game's settings file. Knowing where a path really leads is how you stop that.

            Think of directions in a castle. "Up the stairs, second door on the left" is relative: it only works from where you're standing. "The Ember Keep, north tower, top room" is absolute: it works from anywhere. A path the player hands you is directions from a stranger, so check where they lead before you follow them.

            **Two names made of dots.** In a path, `.` means "this folder", and `..` means the **parent folder**: the folder that holds another folder. So `saves/..` is the folder that holds saves, which is the working directory itself.

            **The smallest program:**

            ```
            string path = Path.Combine("saves", "..", "journal.txt");
            Console.WriteLine(path);
            Console.WriteLine(Path.IsPathRooted(path));

            string full = Path.GetFullPath(path);
            Console.WriteLine(Path.IsPathRooted(full));
            Console.WriteLine(Path.GetRelativePath(".", full));
            ```

            ```text
            saves/../journal.txt
            False
            True
            journal.txt
            ```

            On Windows, the first line is `saves\..\journal.txt`.

            **Piece by piece:**

            - Path.Combine only joins the pieces. It doesn't work out what `..` means.
            - `Path.IsPathRooted` says whether a path starts from the top of a drive. A relative path doesn't, so the answer is False.
            - `Path.GetFullPath` puts the working directory in front of a relative path and works out every `.` and `..`, giving back an absolute path. That one is rooted: True.
            - The program never prints `full`. It's different on every device, and it shows where the game lives: on a phone something like `/data/user/0/.../journal.txt`, on Windows something like `C:\Games\Emberfall\journal.txt`.
            - `Path.GetRelativePath(from, to)` goes the other way: the path that leads from the first place to the second. From `.`, the working directory, the journal is just `journal.txt`. The trip into saves and back out has gone.

            **A rooted piece.** If a piece after the first is rooted, Path.Combine throws away everything before it: `Path.Combine("saves", "/hero.txt")` is `/hero.txt`, nowhere near saves. `Path.Join` only joins: `Path.Join("saves", "/hero.txt")` is `saves/hero.txt`. But neither of them stops `..`.

            **Names the player types.** Never put typed text into a path as it is. Keep the characters you know are safe, and drop the rest:

            ```
            string SafeName(string typed)
            {
                string safe = "";
                foreach (char c in typed.Trim().ToLowerInvariant())
                {
                    if (char.IsLetterOrDigit(c) || c == '-' || c == '_')
                    {
                        safe += c;
                    }
                    else if (c == ' ')
                    {
                        safe += '-';
                    }
                }

                return safe;
            }
            ```

            `SafeName("../settings")` is `settings`, and `SafeName("Ayla: the Bold")` is `ayla-the-bold`. Slashes and dots never get through, so the name can't climb out of saves. A name with nothing safe in it, such as `???`, comes out empty, and the game should refuse it. `ToLowerInvariant` is ToLower (lesson 1.4.9) with the same rules on every device, like char.ToUpperInvariant in lesson 1.9.8, so a phone set to another language never turns a name into a different file.

            **A second guard.** Careful code checks the finished path as well: its full path must start with the folder's full path and a separator. The separator matters. Without it, a folder called `saves-old` would count as being inside `saves`.

            ```
            bool StaysInside(string folder, string path)
            {
                string folderFull = Path.GetFullPath(folder) + Path.DirectorySeparatorChar;
                return Path.GetFullPath(path).StartsWith(folderFull, StringComparison.Ordinal);
            }
            ```

            **One spelling.** Windows treats `Slot1.txt` and `slot1.txt` as the same file. Linux treats them as two different files. Lower case everywhere makes the game behave the same on both.

            **The rules:**

            1. A relative path is measured from the working directory. An absolute path starts from the top of a drive.
            2. `.` is this folder and `..` is its parent folder.
            3. GetFullPath works out the absolute path, IsPathRooted says whether a path is rooted, and GetRelativePath measures from one place to another.
            4. Never print or show an absolute path: it's different on every device.
            5. Make every name the player types safe before it goes into a path, and check that the finished path stays inside its folder.
            6. Path.Combine drops everything before a rooted piece. Path.Join doesn't, but neither stops `..`.

            **Common mistakes:**

            - `Path.Combine("saves", typed)` with the player's text just as it was typed.
            - Hunting for bad characters, such as checking `Contains("..")`, and missing `/hero` or a character that's only bad on another system. Keep the good ones instead.
            - Checking StartsWith without the separator, so `saves-old` passes as inside `saves`.
            - Two saves whose names differ only in capitals: one file on Windows, two on Linux.
            """,
        UnderTheHood = """
            **Only text.** GetFullPath, Combine, Join and GetRelativePath all work on the text of a path. None of them looks at the disk, so the file doesn't need to exist: a path can be perfectly formed and lead nowhere.

            **Where the tree starts.** On Android and Linux, every file sits in one tree whose top is `/`, so every absolute path starts with `/`. Windows has a tree for each drive, and an absolute path starts with its drive, such as `C:\`. On Windows, a path that starts with `\` or `/` is rooted but not complete: it means the top of whichever drive is current.

            **Why not a list of bad characters?** .NET has one, Path.GetInvalidFileNameChars, but it's different on every system, and Microsoft's documentation says it isn't guaranteed to be complete. On Linux it holds only `/` and the character numbered 0, so `Ayla: the Bold.txt` is a fine file name there, while on Windows a `:` can't go in a file name at all. A game that runs on both needs a rule of its own, and keeping only letters, digits, `-` and `_` is safe everywhere.

            **Why lower case, and not a check for clashes?** Asking "is there already a file called this?" gets a different answer on Windows and Linux when only the capitals differ. Making every name lower case before it's used means the question is never asked that way.
            """,
        Words =
        [
            new GlossaryWord("parent folder", "The folder that holds another folder. In a path it's written .., so saves/.. means the folder that holds saves."),
        ],
        Examples =
        [
            new WorkedExample(
                "Where a path really leads",
                """
                string path = Path.Combine("saves", "..", "journal.txt");
                Console.WriteLine(path);
                Console.WriteLine(Path.IsPathRooted(path));

                string full = Path.GetFullPath(path);
                Console.WriteLine(Path.IsPathRooted(full));
                Console.WriteLine(Path.GetRelativePath(".", full));
                """,
                """
                On a phone this prints:

                ```text
                saves/../journal.txt
                False
                True
                journal.txt
                ```

                On Windows the first line is `saves\..\journal.txt`, and the other three are the same.

                The program from the Concept. Path.Combine joins three pieces and stops there: the `..` is still in the path. The path is relative, so IsPathRooted says False.

                GetFullPath puts the working directory in front and works the `..` out, so `full` is an absolute path, and IsPathRooted says True. The program keeps it to itself. GetRelativePath then measures from `.`, the working directory, to the journal, and the answer is just its name.

                **Try this:** add `Console.WriteLine(full);` at the end and run it. You'll see where Sharpen runs this example on your device. Run it again: a lesson's examples run in a fresh folder each time, so the path changes. That's why checked programs never print one.
                """),
            new WorkedExample(
                "Up and down the folders",
                """
                string saves = "saves";
                string autosaves = Path.Combine("saves", "autosaves");

                Console.WriteLine(Path.GetRelativePath(saves, autosaves));
                Console.WriteLine(Path.GetRelativePath(autosaves, saves));
                Console.WriteLine(Path.GetRelativePath(saves, saves));

                string up = Path.GetFullPath(Path.Combine(autosaves, ".."));
                Console.WriteLine(Path.GetFileName(up));
                """,
                """
                This prints:

                ```text
                autosaves
                ..
                .
                saves
                ```

                From saves, the autosaves folder is one step down, so the path is just its name. From autosaves, saves is one step up: its parent folder, `..`. From a folder to itself, the path is `.`, this folder.

                The last two lines climb out of autosaves with `..` and ask GetFullPath where that lands. The answer is absolute, so the program only prints its last part, the folder's name: saves.

                None of these folders exists. Path's methods only work with the text, so they don't need to.

                **Try this:** add a third folder, `Path.Combine("saves", "autosaves", "inn")`, and print the relative path from it back to saves. Work it out first: two steps up.
                """),
            new WorkedExample(
                "Combine, Join and a rooted piece",
                """
                string typed = "/hero.txt";
                string combined = Path.Combine("saves", typed);
                string joined = Path.Join("saves", typed);

                Console.WriteLine($"{combined}  rooted: {Path.IsPathRooted(combined)}");
                Console.WriteLine($"{joined}  rooted: {Path.IsPathRooted(joined)}");
                """,
                """
                This prints:

                ```text
                /hero.txt  rooted: True
                saves/hero.txt  rooted: False
                ```

                The player typed a name that starts with a slash, which makes it rooted. Path.Combine sees a rooted piece and throws away everything before it, so the save would land at the very top of the drive, nowhere near saves. Path.Join just puts the pieces together, so the file stays in saves.

                Join isn't the cure, though. `Path.Join("saves", "../hero.txt")` still climbs out of saves. Only a safe name keeps a save where it belongs.

                **Try this:** change typed to `"../hero.txt"`. Neither path is rooted now, but put each through `Path.GetRelativePath("saves", ...)` and both start with `..`: outside saves.
                """),
            new WorkedExample(
                "A name the player typed",
                """
                Directory.CreateDirectory("saves");
                string[] entered = ["Ayla the Bold", "../settings", "Bram!"];

                foreach (string hero in entered)
                {
                    string path = Path.Combine("saves", SafeName(hero) + ".txt");
                    File.WriteAllText(path, hero);
                    Console.WriteLine($"{hero} -> {Path.GetFileName(path)}");
                }

                Console.WriteLine($"settings.txt outside saves: {File.Exists("settings.txt")}");
                Console.WriteLine($"Files in saves: {Directory.GetFiles("saves").Length}");

                string SafeName(string typed)
                {
                    string safe = "";
                    foreach (char c in typed.Trim().ToLowerInvariant())
                    {
                        if (char.IsLetterOrDigit(c) || c == '-' || c == '_')
                        {
                            safe += c;
                        }
                        else if (c == ' ')
                        {
                            safe += '-';
                        }
                    }

                    return safe;
                }
                """,
                """
                This prints:

                ```text
                Ayla the Bold -> ayla-the-bold.txt
                ../settings -> settings.txt
                Bram! -> bram.txt
                settings.txt outside saves: False
                Files in saves: 3
                ```

                SafeName walks through the typed text one char at a time, in lower case. Letters, digits, `-` and `_` are kept, a space becomes `-`, and everything else is dropped: the colon, the `!`, and every dot and slash. `../settings` loses its climb and becomes plain `settings`.

                So all three saves land in saves, and nothing was written next to it. The settings file the game keeps in the working directory is safe.

                **Try this:** add `"???"` to the names. Its safe name is empty, so the file is called just `.txt`. That's why the Challenge refuses empty names.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string path = Path.Combine("saves", "/slot1.txt");
                Console.WriteLine(Path.IsPathRooted(path));
                Console.WriteLine(Path.GetFileName(path));
                """,
                "What does this print?",
                ["True, then slot1.txt", "False, then slot1.txt", "True, then saves", "False, then saves"],
                0,
                "The second piece starts with a slash, so it's rooted, and Path.Combine throws away saves. The path is just /slot1.txt: rooted, with slot1.txt as its file name."),
            new PredictQuestion(
                """
                string autosaves = Path.Combine("saves", "autosaves");
                Console.WriteLine(Path.GetRelativePath(autosaves, "saves"));
                """,
                "What does this print?",
                ["..", "autosaves", ".", "saves"],
                0,
                "The path from autosaves to saves goes one step up, to the parent folder, which is written .. in a path."),
            new PredictQuestion(
                """
                // SafeName is the Concept's: letters and digits in lower case, - and _ kept,
                // spaces turned into -, and everything else dropped.
                Console.WriteLine(SafeName("Cora's Save #2"));
                """,
                "What does this print?",
                ["coras-save-2", "cora's-save-#2", "coras-save--2", "Coras-Save-2"],
                0,
                "The text is made lower case. The apostrophe and the # aren't letters, digits, - or _, so they're dropped, and each of the two spaces becomes a -."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.7.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Before and after GetFullPath",
                Prompt = """
                    Write a program that makes the relative path `saves/slot1.txt` with Path.Combine, then works out its absolute path with Path.GetFullPath. Print whether each one is rooted, and the file name of the absolute one:

                    ```text
                    Rooted before: False
                    Rooted after: True
                    Name: slot1.txt
                    ```

                    Don't print the absolute path itself: it's different on every device.
                    """,
                ExpectedOutput = """
                    Rooted before: False
                    Rooted after: True
                    Name: slot1.txt
                    """,
                MustContain = ["Path.GetFullPath(", "Path.IsPathRooted("],
                MustNotContain = ["before: False", "after: True", "Name: slot1"],
                Hint = "Keep both paths in variables. IsPathRooted gives True or False, and GetFileName gives the last part of a path.",
                Solution = """
                    string relative = Path.Combine("saves", "slot1.txt");
                    string full = Path.GetFullPath(relative);
                    Console.WriteLine($"Rooted before: {Path.IsPathRooted(relative)}");
                    Console.WriteLine($"Rooted after: {Path.IsPathRooted(full)}");
                    Console.WriteLine($"Name: {Path.GetFileName(full)}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Up and down",
                Prompt = """
                    The inn's autosaves live in a folder inside saves. Write a program with `string saves = "saves";` and `string autosaves = Path.Combine("saves", "autosaves");`, and use Path.GetRelativePath to print:

                    ```text
                    From saves to autosaves: autosaves
                    From autosaves to saves: ..
                    From saves to saves: .
                    ```
                    """,
                ExpectedOutput = """
                    From saves to autosaves: autosaves
                    From autosaves to saves: ..
                    From saves to saves: .
                    """,
                MustContain = ["Path.GetRelativePath("],
                MustNotContain = ["autosaves: autosaves", "saves: ..", "saves: .\""],
                Hint = "GetRelativePath takes where you start, then where you're going.",
                Solution = """
                    string saves = "saves";
                    string autosaves = Path.Combine("saves", "autosaves");
                    Console.WriteLine($"From saves to autosaves: {Path.GetRelativePath(saves, autosaves)}");
                    Console.WriteLine($"From autosaves to saves: {Path.GetRelativePath(autosaves, saves)}");
                    Console.WriteLine($"From saves to saves: {Path.GetRelativePath(saves, saves)}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Keep it in the folder",
                Prompt = """
                    The player typed `/hero.txt` as a save name, and Path.Combine threw away the saves folder, because the name is rooted. Change the program to use Path.Join, so the save stays in saves. It should print:

                    ```text
                    Rooted: False
                    Folder: saves
                    Name: hero.txt
                    ```
                    """,
                StarterCode = """
                    string typed = "/hero.txt";
                    string path = Path.Combine("saves", typed);
                    Console.WriteLine($"Rooted: {Path.IsPathRooted(path)}");
                    Console.WriteLine($"Folder: {Path.GetDirectoryName(path)}");
                    Console.WriteLine($"Name: {Path.GetFileName(path)}");
                    """,
                ExpectedOutput = """
                    Rooted: False
                    Folder: saves
                    Name: hero.txt
                    """,
                MustContain = ["Path.Join(\"saves\", typed)"],
                MustNotContain = ["Path.Combine("],
                Hint = "Only one word changes. Join puts the pieces together without throwing any of them away.",
                Solution = """
                    string typed = "/hero.txt";
                    string path = Path.Join("saves", typed);
                    Console.WriteLine($"Rooted: {Path.IsPathRooted(path)}");
                    Console.WriteLine($"Folder: {Path.GetDirectoryName(path)}");
                    Console.WriteLine($"Name: {Path.GetFileName(path)}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A safe name",
                Prompt = """
                    Write a method `string SafeName(string typed)` that trims the text and makes it lower case, then keeps letters, digits, `-` and `_`, turns each space into `-`, and drops everything else. Print the safe names of `Ayla the Bold`, `Bram: level 7!` and `../../settings`:

                    ```text
                    ayla-the-bold
                    bram-level-7
                    settings
                    ```
                    """,
                ExpectedOutput = """
                    ayla-the-bold
                    bram-level-7
                    settings
                    """,
                MustContain = ["string SafeName(string typed)", "char.IsLetterOrDigit("],
                MustNotContain = ["\"ayla-the-bold\"", "\"bram-level-7\""],
                Hint = "Start with an empty string and add to it in a foreach over the lower-case text. An if keeps the good characters, and an else if turns a space into a -.",
                Solution = """
                    Console.WriteLine(SafeName("Ayla the Bold"));
                    Console.WriteLine(SafeName("Bram: level 7!"));
                    Console.WriteLine(SafeName("../../settings"));

                    string SafeName(string typed)
                    {
                        string safe = "";
                        foreach (char c in typed.Trim().ToLowerInvariant())
                        {
                            if (char.IsLetterOrDigit(c) || c == '-' || c == '_')
                            {
                                safe += c;
                            }
                            else if (c == ' ')
                            {
                                safe += '-';
                            }
                        }

                        return safe;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: inside or outside",
                Prompt = """
                    Without looking back, write a method `bool StaysInside(string folder, string path)` that's true when the full path of `path` starts with the full path of `folder` followed by Path.DirectorySeparatorChar. Compare with StringComparison.Ordinal.

                    Keep `string[] typed = ["ayla.txt", "../settings.txt", "/ayla.txt", "autosaves/../bram.txt"];`. Join each one to `saves` with Path.Combine, and print whether it's allowed, numbering them from 1:

                    ```text
                    Name 1: allowed
                    Name 2: refused
                    Name 3: refused
                    Name 4: allowed
                    ```
                    """,
                ExpectedOutput = """
                    Name 1: allowed
                    Name 2: refused
                    Name 3: refused
                    Name 4: allowed
                    """,
                MustContain = ["bool StaysInside(string folder, string path)", "Path.GetFullPath(", "Path.DirectorySeparatorChar"],
                MustNotContain = ["1: allowed", "2: refused"],
                Hint = "Add the separator to the folder's full path before you compare. Name 4 goes into autosaves and straight back out, so it ends up in saves.",
                Solution = """
                    string[] typed = ["ayla.txt", "../settings.txt", "/ayla.txt", "autosaves/../bram.txt"];
                    for (int i = 0; i < typed.Length; i++)
                    {
                        string path = Path.Combine("saves", typed[i]);
                        string verdict = StaysInside("saves", path) ? "allowed" : "refused";
                        Console.WriteLine($"Name {i + 1}: {verdict}");
                    }

                    bool StaysInside(string folder, string path)
                    {
                        string folderFull = Path.GetFullPath(folder) + Path.DirectorySeparatorChar;
                        return Path.GetFullPath(path).StartsWith(folderFull, StringComparison.Ordinal);
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Every save in saves",
                Prompt = """
                    This program saves three heroes under the names typed for them. One file escaped from saves, and the other two have capitals and spaces in their names. Add the SafeName method from exercise 4 and use it for each file name, so every save lands in saves with a safe name. It should print:

                    ```text
                    ayla-the-bold.txt
                    bram.txt
                    ledger.txt
                    ```
                    """,
                StarterCode = """
                    Directory.CreateDirectory("saves");
                    string[] heroes = ["Ayla the Bold", "Bram", "../ledger"];

                    foreach (string hero in heroes)
                    {
                        File.WriteAllText(Path.Combine("saves", hero + ".txt"), hero);
                    }

                    List<string> files = [];
                    foreach (string file in Directory.GetFiles("saves"))
                    {
                        files.Add(Path.GetFileName(file));
                    }

                    files.Sort();
                    foreach (string file in files)
                    {
                        Console.WriteLine(file);
                    }
                    """,
                ExpectedOutput = """
                    ayla-the-bold.txt
                    bram.txt
                    ledger.txt
                    """,
                MustContain = ["SafeName(hero)"],
                Hint = "Only the line that writes the file needs to change: put the hero's name through SafeName before adding .txt.",
                Solution = """
                    Directory.CreateDirectory("saves");
                    string[] heroes = ["Ayla the Bold", "Bram", "../ledger"];

                    foreach (string hero in heroes)
                    {
                        File.WriteAllText(Path.Combine("saves", SafeName(hero) + ".txt"), hero);
                    }

                    List<string> files = [];
                    foreach (string file in Directory.GetFiles("saves"))
                    {
                        files.Add(Path.GetFileName(file));
                    }

                    files.Sort();
                    foreach (string file in files)
                    {
                        Console.WriteLine(file);
                    }

                    string SafeName(string typed)
                    {
                        string safe = "";
                        foreach (char c in typed.Trim().ToLowerInvariant())
                        {
                            if (char.IsLetterOrDigit(c) || c == '-' || c == '_')
                            {
                                safe += c;
                            }
                            else if (c == ' ')
                            {
                                safe += '-';
                            }
                        }

                        return safe;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Taken or free",
                Prompt = """
                    Saves are stored under their safe names, all lower case, so `AYLA` and `Ayla` are the same save on every device. Write a program that makes the saves folder and keeps `string[] entered = ["Ayla", "Bram", "AYLA", "Cora!"];`. For each name, work out its safe name with SafeName (from exercise 4). If `saves/SAFE.txt` is already there, print `SAFE: taken`. Otherwise write the typed name into it and print `SAFE: saved`:

                    ```text
                    ayla: saved
                    bram: saved
                    ayla: taken
                    cora: saved
                    ```
                    """,
                ExpectedOutput = """
                    ayla: saved
                    bram: saved
                    ayla: taken
                    cora: saved
                    """,
                MustContain = ["File.Exists(", "SafeName("],
                MustNotContain = ["ayla: taken", "cora: saved"],
                Hint = "Build the path from the safe name, then ask File.Exists before writing. AYLA's safe name is ayla, whose file is already there by then.",
                Solution = """
                    Directory.CreateDirectory("saves");
                    string[] entered = ["Ayla", "Bram", "AYLA", "Cora!"];

                    foreach (string hero in entered)
                    {
                        string slot = SafeName(hero);
                        string path = Path.Combine("saves", slot + ".txt");
                        if (File.Exists(path))
                        {
                            Console.WriteLine($"{slot}: taken");
                        }
                        else
                        {
                            File.WriteAllText(path, hero);
                            Console.WriteLine($"{slot}: saved");
                        }
                    }

                    string SafeName(string typed)
                    {
                        string safe = "";
                        foreach (char c in typed.Trim().ToLowerInvariant())
                        {
                            if (char.IsLetterOrDigit(c) || c == '-' || c == '_')
                            {
                                safe += c;
                            }
                            else if (c == ' ')
                            {
                                safe += '-';
                            }
                        }

                        return safe;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The save-slot namer",
                Prompt = """
                    Write the piece of the save menu that turns a typed name into a save file. Write SafeName and StaysInside from this lesson, and a method `string SavePath(string typed)` that:

                    - makes the safe name, and throws `new ArgumentException("That name has no letters or digits.")` when it's empty;
                    - builds `Path.Combine("saves", safe + ".txt")`;
                    - throws `new InvalidOperationException("That save would land outside saves.")` if StaysInside says no. With SafeName it never should: it's a second guard;
                    - gives back the path.

                    Make the saves folder. For each name in `string[] entered = ["Ayla the Bold", "../../ledger", "???", "Bram"];`, save the typed name into the file SavePath gives, and print `Saved as ` and the file's name. Catch the ArgumentException and print `Refused: ` and its Message. Last, print the names of the files in saves, sorted and joined with `, `:

                    ```text
                    Saved as ayla-the-bold.txt
                    Saved as ledger.txt
                    Refused: That name has no letters or digits.
                    Saved as bram.txt
                    In saves: ayla-the-bold.txt, bram.txt, ledger.txt
                    ```
                    """,
                ExpectedOutput = """
                    Saved as ayla-the-bold.txt
                    Saved as ledger.txt
                    Refused: That name has no letters or digits.
                    Saved as bram.txt
                    In saves: ayla-the-bold.txt, bram.txt, ledger.txt
                    """,
                MustContain = ["string SavePath(string typed)", "throw new ArgumentException(\"That name has no letters or digits.\")", "Path.DirectorySeparatorChar", "catch (ArgumentException ex)"],
                MustNotContain = ["Saved as ayla", "In saves: ayla"],
                Hint = "Put the save and its line inside a try block in the foreach, so a refused name only skips its own save. List the folder with Directory.GetFiles, keep each file's name, and sort the list.",
                Solution = """
                    Directory.CreateDirectory("saves");
                    string[] entered = ["Ayla the Bold", "../../ledger", "???", "Bram"];

                    foreach (string hero in entered)
                    {
                        try
                        {
                            string path = SavePath(hero);
                            File.WriteAllText(path, hero);
                            Console.WriteLine($"Saved as {Path.GetFileName(path)}");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    List<string> files = [];
                    foreach (string file in Directory.GetFiles("saves"))
                    {
                        files.Add(Path.GetFileName(file));
                    }

                    files.Sort();
                    Console.WriteLine($"In saves: {string.Join(", ", files)}");

                    string SavePath(string typed)
                    {
                        string safe = SafeName(typed);
                        if (safe == "")
                        {
                            throw new ArgumentException("That name has no letters or digits.");
                        }

                        string path = Path.Combine("saves", safe + ".txt");
                        if (!StaysInside("saves", path))
                        {
                            throw new InvalidOperationException("That save would land outside saves.");
                        }

                        return path;
                    }

                    string SafeName(string typed)
                    {
                        string safe = "";
                        foreach (char c in typed.Trim().ToLowerInvariant())
                        {
                            if (char.IsLetterOrDigit(c) || c == '-' || c == '_')
                            {
                                safe += c;
                            }
                            else if (c == ' ')
                            {
                                safe += '-';
                            }
                        }

                        return safe;
                    }

                    bool StaysInside(string folder, string path)
                    {
                        string folderFull = Path.GetFullPath(folder) + Path.DirectorySeparatorChar;
                        return Path.GetFullPath(path).StartsWith(folderFull, StringComparison.Ordinal);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.7.5.d1",
                Prompt = """
                    The second name climbs out of saves into a folder called saves-old, but the guard lets it through. The program should print:

                    ```text
                    Name 1: allowed
                    Name 2: refused
                    ```

                    Find out why StaysInside says yes, and fix it.
                    """,
                BrokenCode = """
                    string[] typed = ["ayla.txt", "../saves-old/ayla.txt"];
                    for (int i = 0; i < typed.Length; i++)
                    {
                        string path = Path.Combine("saves", typed[i]);
                        string verdict = StaysInside("saves", path) ? "allowed" : "refused";
                        Console.WriteLine($"Name {i + 1}: {verdict}");
                    }

                    bool StaysInside(string folder, string path)
                    {
                        string folderFull = Path.GetFullPath(folder);
                        return Path.GetFullPath(path).StartsWith(folderFull, StringComparison.Ordinal);
                    }
                    """,
                ExpectedOutput = """
                    Name 1: allowed
                    Name 2: refused
                    """,
                Hint = "Write out the two full paths, one under the other. The full path of saves-old starts with the same letters as the full path of saves. What comes straight after saves in a path that really is inside it?",
                Solution = """
                    string[] typed = ["ayla.txt", "../saves-old/ayla.txt"];
                    for (int i = 0; i < typed.Length; i++)
                    {
                        string path = Path.Combine("saves", typed[i]);
                        string verdict = StaysInside("saves", path) ? "allowed" : "refused";
                        Console.WriteLine($"Name {i + 1}: {verdict}");
                    }

                    bool StaysInside(string folder, string path)
                    {
                        string folderFull = Path.GetFullPath(folder) + Path.DirectorySeparatorChar;
                        return Path.GetFullPath(path).StartsWith(folderFull, StringComparison.Ordinal);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a relative path?",
                null,
                ["A path measured from the working directory, such as saves/slot1.txt", "A path that starts from the top of the drive", "Any path with .. in it", "A path to a file that belongs to another program"],
                0,
                "A relative path only makes sense from a starting place, the working directory. An absolute path starts from the top of the drive, so it means the same place from anywhere."),
            new QuizQuestion(
                "On a phone, what does this give?",
                "Path.Combine(\"saves\", \"/hero.txt\")",
                ["/hero.txt", "saves/hero.txt", "saves//hero.txt", "An ArgumentException"],
                0,
                "The second piece is rooted, so Path.Combine throws away everything before it. Path.Join would give saves/hero.txt."),
            new QuizQuestion(
                "Why should a game never show the player, or a checked program print, what Path.GetFullPath gives back?",
                null,
                ["It's different on every device, and it shows where the game lives there", "It's often wrong", "GetFullPath deletes the file it's given", "It only works on Windows"],
                0,
                "An absolute path depends on where the program happens to run. Keep it inside the program, and print a name, or True or False, instead."),
            new QuizQuestion(
                "Why make every save name lower case?",
                null,
                ["Windows treats Slot1.txt and slot1.txt as one file and Linux as two, so one spelling behaves the same everywhere", "File names can't have capital letters", "Lower-case files load faster", "Path.Combine refuses capitals"],
                0,
                "Names that differ only in capitals are one file on Windows and two on Linux. Lower case everywhere means the question never comes up."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(Path.GetRelativePath(\"saves\", Path.Combine(\"saves\", \"autosaves\")));",
                ["autosaves", "..", "saves", "."],
                0,
                "From saves, autosaves is one step down, so the relative path is just its name. The other way round it would be .., the parent folder."),
            new QuizQuestion(
                "Why does StaysInside add a separator to the folder's full path before it compares?",
                null,
                ["So a folder that only starts with the same letters, such as saves-old, doesn't count as inside saves", "Because GetFullPath leaves the separator off by mistake", "So the comparison ignores capitals", "It doesn't need to: it only makes the code clearer"],
                0,
                "The full path of saves-old starts with the full path of saves. Only a separator straight after the folder's name proves the path goes inside it."),
        ],
        RecapCards =
        [
            new RecapCard("4.7.5.c1", "What's the difference between a relative path and an absolute path?", "A relative path is measured from the working directory. An absolute path starts from the top of the drive, so it means the same place from anywhere."),
            new RecapCard("4.7.5.c2", "What do . and .. mean in a path?", ". is this folder, and .. is the parent folder: the one that holds it."),
            new RecapCard("4.7.5.c3", "What does Path.GetFullPath do?", "Puts the working directory in front of a relative path and works out every . and .., giving back an absolute path. It only works with the text; the file needn't exist."),
            new RecapCard("4.7.5.c4", "How do you make a save name the player typed safe?", "Keep only letters, digits, - and _, in lower case, turn spaces into -, drop everything else, and refuse a name that comes out empty."),
            new RecapCard("4.7.5.c5", "What do Path.Combine and Path.Join do with a rooted piece such as /hero.txt?", "Combine throws away everything before it. Join just joins the pieces. Neither one stops .."),
        ],
    };

    private static LessonContent WhenFilesGoWrong() => new()
    {
        LessonId = "4.7.6",
        Concept = """
            Every file in lessons 4.7.2 to 4.7.5 was where the program expected it. On a real device, nothing promises that. The player deletes a save from the menu. The game's first run has no saves folder yet. On Windows, a backup program is holding the file open. The disk is full. When a file job can't be done, .NET throws an exception, and nearly always one from the same family: IOException and the classes derived from it.

            **Why you'd want it.** Loading a save is when a player most needs the game to behave, because they've just asked for their progress back. An empty slot should be a calm line in the game's voice, not THE PROGRAM CRASHED.

            Think of sending a servant to the castle library for a book. It may be out, its shelf may have moved, the room may be locked. The catalogue says it's there, but that doesn't promise it's still on the shelf when he arrives. You only know when he comes back, with the book or with the reason.

            **The smallest program:**

            ```
            try
            {
                string save = File.ReadAllText("slot1.txt");
                Console.WriteLine(save);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Slot 1 is empty.");
            }
            ```

            ```text
            Slot 1 is empty.
            ```

            A lesson's programs start in an empty folder, so there's no slot1.txt. ReadAllText throws a FileNotFoundException, and the catch block turns it into a line for the player. Without the try statement, Sharpen would show THE PROGRAM CRASHED, with a report holding the device's full path:

            ```text
            FileNotFoundException: Could not find file '/data/user/0/.../slot1.txt'.
            ```

            **The family:**

            ```text
            Exception
              SystemException
                IOException
                  FileNotFoundException
                  DirectoryNotFoundException
                  PathTooLongException
                  EndOfStreamException
                UnauthorizedAccessException
            ```

            - FileNotFoundException: the folder is there, but the file isn't.
            - DirectoryNotFoundException: a folder in the path isn't there, such as saves on the game's very first run.
            - PathTooLongException: the path is longer than the system allows.
            - EndOfStreamException: a file ended before the program had finished reading it. Lesson 4.7.9 meets it.
            - IOException itself: anything else that went wrong with a file or folder, such as deleting a folder that isn't empty, making a folder where a file has the same name, a full disk, or, on Windows, a file another program has open.
            - UnauthorizedAccessException: the system said no, such as reading a folder as if it were a file, writing to a file marked read-only, or going where the program isn't allowed. It isn't an IOException, so catching IOException doesn't catch it.

            **Checking first isn't enough.** File.Exists answers for the moment it's asked. Between it and ReadAllText, another program, or the player in another window, can delete the file. That's a **race condition**: a bug that only happens when two things happen in an unlucky order. And a file that's there can still fail to open, such as one another program has open on Windows. So use Exists to decide what to show, such as whether the menu offers Continue, and still catch when you read.

            **Where to catch.** Where the player's action meets the disk: the load command, the save command. Catch the narrowest classes first (lesson 4.1.5), and give each one a line the player can act on:

            ```
            string SlotLine(int slot)
            {
                try
                {
                    return File.ReadAllText(Path.Combine("saves", $"slot{slot}.txt"));
                }
                catch (FileNotFoundException)
                {
                    return $"Slot {slot} is empty.";
                }
                catch (DirectoryNotFoundException)
                {
                    return "There are no saves yet.";
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    return $"Slot {slot} can't be read just now.";
                }
            }
            ```

            The last block uses a filter (lesson 4.1.8) to catch the rest of the family, and UnauthorizedAccessException with it, and nothing else. A bug in your own code still crashes, as it should.

            **The Message is for you.** An IO exception's Message holds the file's full path. That belongs in a report for the developer (lesson 4.2.8), never in front of the player. In these lessons, a program that reports a failure prints the class's name instead, because the path is different on every device.

            **There, but wrong.** A save that reads perfectly well but holds `Ayla|five|120` isn't an IO problem: int.Parse throws a FormatException. Wrap it in an exception of your own that says which save is damaged, with the FormatException as its inner exception (lesson 4.1.9).

            **The rules:**

            1. Any file job can throw, however carefully you checked first.
            2. Catch where the player's action meets the disk, narrowest classes first.
            3. UnauthorizedAccessException is outside the IOException family: catch it as well.
            4. Show the player a calm line. Keep the class and the Message for the developer.
            5. Use File.Exists to decide what to show, never as a promise.

            **Common mistakes:**

            - catch (IOException) above catch (FileNotFoundException): **CS0160**, because the first block already catches everything the second would.
            - Expecting catch (IOException) to catch an UnauthorizedAccessException.
            - Checking File.Exists, then reading with no try statement.
            - Showing ex.Message to the player.
            - catch (Exception) around a load, which hides bugs in your own code too (lesson 4.1.3).
            """,
        UnderTheHood = """
            **Where they come from.** .NET doesn't open files by itself. It asks the operating system, which answers with success or an error number. .NET turns each error number into an exception class: "no such file or folder" becomes FileNotFoundException or DirectoryNotFoundException, depending on whether the folder is there; "permission denied" becomes UnauthorizedAccessException; and most of the rest become a plain IOException, with the system's own description in its Message.

            **Closed even when it fails.** File.ReadAllText opens the file, reads it and closes it, and Microsoft's documentation promises the file is closed even if an exception is thrown. A failed load never leaves the file open.

            **Exists never throws.** File.Exists gives false for a missing file, for a folder, for a badly formed path, and when any error at all gets in its way. That makes it safe to call anywhere, and it's also why it can't tell you why a file isn't there.

            **Different devices, different failures.** On Windows, a program that opens a file can say nobody else may open it until it's finished, and anyone who tries gets an IOException. That's one reason a save can fail on one device and work on another, and why the catch blocks matter even when everything works on your phone.
            """,
        Words =
        [
            new GlossaryWord("race condition", "A bug that only happens when two things happen in an unlucky order, such as a file being deleted between checking for it and reading it."),
        ],
        Examples =
        [
            new WorkedExample(
                "An empty slot",
                """
                try
                {
                    string save = File.ReadAllText("slot1.txt");
                    Console.WriteLine(save);
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("Slot 1 is empty.");
                }
                """,
                """
                This prints:

                ```text
                Slot 1 is empty.
                ```

                The program from the Concept. The example runs in a fresh, empty folder, so ReadAllText finds no slot1.txt and throws a FileNotFoundException. The rest of the try block is skipped, and the catch block prints a line in the game's voice.

                Nothing here checks File.Exists. The read itself is the check: it either gives back the text or says exactly what stopped it.

                **Try this:** add `File.WriteAllText("slot1.txt", "Ayla, level 5, 120 gold");` as the first line. Now the read works, the catch block never runs, and the save is printed.
                """),
            new WorkedExample(
                "Three answers from one method",
                """
                Console.WriteLine(SlotLine(1));

                Directory.CreateDirectory("saves");
                File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla, level 5, 120 gold");

                Console.WriteLine(SlotLine(1));
                Console.WriteLine(SlotLine(2));

                string SlotLine(int slot)
                {
                    try
                    {
                        return File.ReadAllText(Path.Combine("saves", $"slot{slot}.txt"));
                    }
                    catch (FileNotFoundException)
                    {
                        return $"Slot {slot} is empty.";
                    }
                    catch (DirectoryNotFoundException)
                    {
                        return "There are no saves yet.";
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        return $"Slot {slot} can't be read just now.";
                    }
                }
                """,
                """
                This prints:

                ```text
                There are no saves yet.
                Ayla, level 5, 120 gold
                Slot 2 is empty.
                ```

                The first call comes before the saves folder exists, so the read throws a DirectoryNotFoundException: it isn't only the file that's missing, but the folder it should be in. That's a first run, and the line says so.

                Then the folder is made and slot 1 is written. The second call reads it. The third asks for slot 2: the folder is there now, but the file isn't, so it's a FileNotFoundException.

                FileNotFoundException and DirectoryNotFoundException are both derived from IOException, so they must come before the filtered block. Catch blocks are tried from the top, and that block's filter is true for them too.

                **Try this:** move the filtered block up to the top of the three. It still compiles, because a block with a filter might not catch everything, but now the first and last lines both say the slot can't be read just now. Then put it back.
                """),
            new WorkedExample(
                "Folders and files in the wrong places",
                """
                Directory.CreateDirectory("saves");
                File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Bram, level 3, 40 gold");
                File.WriteAllText("journal", "Day 1: Left by the Ember Road.");

                Attempt("Delete saves", () => Directory.Delete("saves"));
                Attempt("Make a journal folder", () => Directory.CreateDirectory("journal"));
                Attempt("Read saves as a file", () => File.ReadAllText("saves"));
                Attempt("Read the journal", () => File.ReadAllText("journal"));

                void Attempt(string job, Action action)
                {
                    try
                    {
                        action();
                        Console.WriteLine($"{job}: done");
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                    {
                        Console.WriteLine($"{job}: {ex.GetType().Name}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Delete saves: IOException
                Make a journal folder: IOException
                Read saves as a file: UnauthorizedAccessException
                Read the journal: done
                ```

                Attempt runs each job, handed to it as a lambda (lesson 3.6.1), and reports what happened.

                - Directory.Delete without `recursive: true` only deletes an empty folder, and saves has a file in it.
                - There's already a file called journal, so a folder of that name can't be made.
                - saves is a folder, and ReadAllText only reads files. The system says no with an UnauthorizedAccessException, which isn't an IOException: that's why the filter names both.
                - The journal is an ordinary file, so reading it works.

                The program prints each exception's class name, never its Message, which would hold the full path.

                **Try this:** take `or UnauthorizedAccessException` out of the filter. The third job now crashes the program, because catching IOException doesn't catch it.
                """),
            new WorkedExample(
                "A save that's there, but damaged",
                """
                File.WriteAllText("slot1.txt", "Ayla|5|120");
                File.WriteAllText("slot2.txt", "Bram|three|40");

                int[] slots = [1, 2, 3];
                foreach (int slot in slots)
                {
                    try
                    {
                        Console.WriteLine(Load(slot));
                    }
                    catch (FileNotFoundException)
                    {
                        Console.WriteLine($"Slot {slot} is empty.");
                    }
                    catch (SaveDamagedException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine($"  for the developer: {ex.InnerException?.GetType().Name}");
                    }
                }

                string Load(int slot)
                {
                    string[] parts = File.ReadAllText($"slot{slot}.txt").Split('|');
                    try
                    {
                        return $"{parts[0]} is level {int.Parse(parts[1])} with {int.Parse(parts[2])} gold.";
                    }
                    catch (FormatException ex)
                    {
                        throw new SaveDamagedException($"The pages of slot {slot} are smudged beyond reading.", ex);
                    }
                }

                class SaveDamagedException(string message, Exception inner) : Exception(message, inner)
                {
                }
                """,
                """
                This prints:

                ```text
                Ayla is level 5 with 120 gold.
                The pages of slot 2 are smudged beyond reading.
                  for the developer: FormatException
                Slot 3 is empty.
                ```

                Three slots, three different stories. Slot 1 loads. Slot 2's file is there and reads perfectly well, but `three` isn't a number, so int.Parse throws a FormatException. Load wraps it in a SaveDamagedException that says which slot, with the FormatException inside as its inner exception (lesson 4.1.9). Slot 3 has no file, so ReadAllText's FileNotFoundException goes straight out of Load to the caller.

                The caller catches the two kinds apart, because the player needs to hear different things: "it isn't there" and "it's there, but broken" are different news.

                **Try this:** write slot 3 as `Cora|4|` and run it again. An empty string isn't a number either, so slot 3 is damaged too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // There's no saves folder.
                try
                {
                    Console.WriteLine(File.ReadAllText(Path.Combine("saves", "slot1.txt")));
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("Slot 1 is empty.");
                }
                catch (DirectoryNotFoundException)
                {
                    Console.WriteLine("There are no saves yet.");
                }
                """,
                "What does this print?",
                ["There are no saves yet.", "Slot 1 is empty.", "Both lines, one after the other", "Nothing: the program crashes"],
                0,
                "The folder in the path isn't there, so ReadAllText throws a DirectoryNotFoundException, and only its catch block runs."),
            new PredictQuestion(
                """
                // slot4.txt doesn't exist.
                try
                {
                    File.ReadAllText("slot4.txt");
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Caught: {ex.GetType().Name}");
                }
                """,
                "What does this print?",
                ["Caught: FileNotFoundException", "Caught: IOException", "Nothing: catch (IOException) can't catch a FileNotFoundException", "Nothing: the program crashes"],
                0,
                "FileNotFoundException is derived from IOException, so the block catches it. GetType gives the exception's real class, not the class the catch block names."),
            new PredictQuestion(
                """
                // Reading a folder as a file throws an UnauthorizedAccessException.
                Directory.CreateDirectory("saves");
                try
                {
                    File.ReadAllText("saves");
                    Console.WriteLine("Read it.");
                }
                catch (IOException)
                {
                    Console.WriteLine("A file problem.");
                }
                """,
                "What happens?",
                ["The program crashes: UnauthorizedAccessException isn't an IOException", "It prints A file problem.", "It prints Read it.", "It prints nothing and carries on"],
                0,
                "UnauthorizedAccessException is derived from SystemException, not IOException, so this catch block doesn't match it and nothing else catches it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.7.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Nothing saved",
                Prompt = """
                    Write a method `void Show(string path)` that prints the text of the file at path, or `Nothing saved in PATH.` when the file isn't there, by catching the FileNotFoundException. Don't use File.Exists.

                    Show `slot2.txt`, then write `Bram, level 3, 40 gold` into it, and show it again:

                    ```text
                    Nothing saved in slot2.txt.
                    Bram, level 3, 40 gold
                    ```
                    """,
                ExpectedOutput = """
                    Nothing saved in slot2.txt.
                    Bram, level 3, 40 gold
                    """,
                MustContain = ["void Show(string path)", "catch (FileNotFoundException)"],
                MustNotContain = ["File.Exists", "Nothing saved in slot2"],
                Hint = "Copy the shape of the first example into a method. The catch block prints the line with the path in it.",
                Solution = """
                    Show("slot2.txt");
                    File.WriteAllText("slot2.txt", "Bram, level 3, 40 gold");
                    Show("slot2.txt");

                    void Show(string path)
                    {
                        try
                        {
                            Console.WriteLine(File.ReadAllText(path));
                        }
                        catch (FileNotFoundException)
                        {
                            Console.WriteLine($"Nothing saved in {path}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.6.e2",
                Tier = ExerciseTier.Core,
                Title = "No folder yet",
                Prompt = """
                    The inn's autosave goes in `autosaves/inn.txt`, but on the game's first run there's no autosaves folder. Write a method `void ShowAutosave()` that prints the autosave's text, or `No autosaves yet.` when its folder isn't there, by catching the DirectoryNotFoundException.

                    Call it, then make the autosaves folder, write `Rested at the Ember Inn.` into the file, and call it again:

                    ```text
                    No autosaves yet.
                    Rested at the Ember Inn.
                    ```
                    """,
                ExpectedOutput = """
                    No autosaves yet.
                    Rested at the Ember Inn.
                    """,
                MustContain = ["catch (DirectoryNotFoundException)", "Directory.CreateDirectory(\"autosaves\")"],
                MustNotContain = ["Directory.Exists", "File.Exists"],
                Hint = "Build the path with Path.Combine(\"autosaves\", \"inn.txt\"). Before the folder is made, reading it throws a DirectoryNotFoundException, not a FileNotFoundException.",
                Solution = """
                    ShowAutosave();
                    Directory.CreateDirectory("autosaves");
                    File.WriteAllText(Path.Combine("autosaves", "inn.txt"), "Rested at the Ember Inn.");
                    ShowAutosave();

                    void ShowAutosave()
                    {
                        try
                        {
                            Console.WriteLine(File.ReadAllText(Path.Combine("autosaves", "inn.txt")));
                        }
                        catch (DirectoryNotFoundException)
                        {
                            Console.WriteLine("No autosaves yet.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Catch, don't just check",
                Prompt = """
                    This Load checks File.Exists and then reads, so a file deleted in between would still crash it. Rewrite Load without File.Exists: put the read in a try statement, and catch the FileNotFoundException. It should still print:

                    ```text
                    Slot 1 is empty.
                    Ayla, level 5, 120 gold
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Load("slot1.txt"));
                    File.WriteAllText("slot1.txt", "Ayla, level 5, 120 gold");
                    Console.WriteLine(Load("slot1.txt"));

                    string Load(string path)
                    {
                        if (File.Exists(path))
                        {
                            return File.ReadAllText(path);
                        }

                        return "Slot 1 is empty.";
                    }
                    """,
                ExpectedOutput = """
                    Slot 1 is empty.
                    Ayla, level 5, 120 gold
                    """,
                MustContain = ["catch (FileNotFoundException)"],
                MustNotContain = ["File.Exists"],
                Hint = "The try block returns what ReadAllText gives back, and the catch block returns the line for an empty slot.",
                Solution = """
                    Console.WriteLine(Load("slot1.txt"));
                    File.WriteAllText("slot1.txt", "Ayla, level 5, 120 gold");
                    Console.WriteLine(Load("slot1.txt"));

                    string Load(string path)
                    {
                        try
                        {
                            return File.ReadAllText(path);
                        }
                        catch (FileNotFoundException)
                        {
                            return "Slot 1 is empty.";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.6.e4",
                Tier = ExerciseTier.Core,
                Title = "A folder that isn't empty",
                Prompt = """
                    Write a program that makes a folder called `old-saves` and writes `Dain, level 2, 15 gold` into `old-saves/slot1.txt`. Then try to delete the folder with `Directory.Delete("old-saves")`: print `Deleted.` if it works, and catch the IOException and print `The folder isn't empty, so it stays.` if it doesn't. Print whether the folder is still there, then delete it with `recursive: true` and print whether it's there now:

                    ```text
                    The folder isn't empty, so it stays.
                    Still there: True
                    After deleting everything: False
                    ```
                    """,
                ExpectedOutput = """
                    The folder isn't empty, so it stays.
                    Still there: True
                    After deleting everything: False
                    """,
                MustContain = ["catch (IOException)", "recursive: true", "Directory.Exists("],
                MustNotContain = ["Still there: True", "everything: False"],
                Hint = "Directory.Delete with only a path refuses a folder that has anything in it. Print Directory.Exists(\"old-saves\") inside an interpolated string.",
                Solution = """
                    Directory.CreateDirectory("old-saves");
                    File.WriteAllText(Path.Combine("old-saves", "slot1.txt"), "Dain, level 2, 15 gold");

                    try
                    {
                        Directory.Delete("old-saves");
                        Console.WriteLine("Deleted.");
                    }
                    catch (IOException)
                    {
                        Console.WriteLine("The folder isn't empty, so it stays.");
                    }

                    Console.WriteLine($"Still there: {Directory.Exists("old-saves")}");
                    Directory.Delete("old-saves", recursive: true);
                    Console.WriteLine($"After deleting everything: {Directory.Exists("old-saves")}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the load menu's ladder",
                Prompt = """
                    Without looking back, write a method `string SlotLine(int slot)` that reads `saves/slotN.txt`, built with `Path.Combine("saves", $"slot{slot}.txt")`, and gives back its text, or:

                    - `Slot N is empty.` for a FileNotFoundException;
                    - `There are no saves yet.` for a DirectoryNotFoundException;
                    - `Slot N can't be read just now.` for any other IOException or an UnauthorizedAccessException, in one catch block with a filter.

                    Print slot 1 before the saves folder exists. Then make the folder, write `Ayla, level 5, 120 gold` into slot 1, and print slots 1 and 2:

                    ```text
                    There are no saves yet.
                    Ayla, level 5, 120 gold
                    Slot 2 is empty.
                    ```
                    """,
                ExpectedOutput = """
                    There are no saves yet.
                    Ayla, level 5, 120 gold
                    Slot 2 is empty.
                    """,
                MustContain = ["string SlotLine(int slot)", "catch (FileNotFoundException)", "catch (DirectoryNotFoundException)", "UnauthorizedAccessException"],
                MustNotContain = ["Console.WriteLine(\"There", "Console.WriteLine(\"Slot"],
                Hint = "Narrowest first: the two not-found blocks, then catch (Exception ex) with when (ex is IOException or UnauthorizedAccessException).",
                Solution = """
                    Console.WriteLine(SlotLine(1));

                    Directory.CreateDirectory("saves");
                    File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Ayla, level 5, 120 gold");

                    Console.WriteLine(SlotLine(1));
                    Console.WriteLine(SlotLine(2));

                    string SlotLine(int slot)
                    {
                        try
                        {
                            return File.ReadAllText(Path.Combine("saves", $"slot{slot}.txt"));
                        }
                        catch (FileNotFoundException)
                        {
                            return $"Slot {slot} is empty.";
                        }
                        catch (DirectoryNotFoundException)
                        {
                            return "There are no saves yet.";
                        }
                        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                        {
                            return $"Slot {slot} can't be read just now.";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From a crash to TryLoad",
                Prompt = """
                    This program crashes on slot 2, which has no file. Write a method `bool TryLoad(int slot, out string text)` in the Try pattern (lesson 4.2.5): it gives back true with the file's text, or false with an empty text when it catches a FileNotFoundException. Use it in the loop, printing `Slot N: empty` for a slot it can't load:

                    ```text
                    Slot 1: Cora, level 4, 60 gold
                    Slot 2: empty
                    Slot 3: empty
                    ```
                    """,
                StarterCode = """
                    Directory.CreateDirectory("saves");
                    File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Cora, level 4, 60 gold");

                    for (int slot = 1; slot <= 3; slot++)
                    {
                        string text = File.ReadAllText(Path.Combine("saves", $"slot{slot}.txt"));
                        Console.WriteLine($"Slot {slot}: {text}");
                    }
                    """,
                ExpectedOutput = """
                    Slot 1: Cora, level 4, 60 gold
                    Slot 2: empty
                    Slot 3: empty
                    """,
                MustContain = ["bool TryLoad(int slot, out string text)", "catch (FileNotFoundException)"],
                MustNotContain = ["File.Exists"],
                Hint = "An out parameter must be given a value on every path, so the catch block sets text to \"\" before it returns false.",
                Solution = """
                    Directory.CreateDirectory("saves");
                    File.WriteAllText(Path.Combine("saves", "slot1.txt"), "Cora, level 4, 60 gold");

                    for (int slot = 1; slot <= 3; slot++)
                    {
                        if (TryLoad(slot, out string text))
                        {
                            Console.WriteLine($"Slot {slot}: {text}");
                        }
                        else
                        {
                            Console.WriteLine($"Slot {slot}: empty");
                        }
                    }

                    bool TryLoad(int slot, out string text)
                    {
                        try
                        {
                            text = File.ReadAllText(Path.Combine("saves", $"slot{slot}.txt"));
                            return true;
                        }
                        catch (FileNotFoundException)
                        {
                            text = "";
                            return false;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Damaged, not missing",
                Prompt = """
                    A save that's there but can't be read is different news from a missing one. Write:

                    - a class `SaveDamagedException` with a primary constructor `(string message, Exception inner)`, both handed on to Exception;
                    - a method `string Load(int slot)` that reads `slotN.txt`, splits it at `|`, and gives back `NAME is level LEVEL with GOLD gold.` When int.Parse throws a FormatException, catch it and throw `new SaveDamagedException($"Slot {slot} is damaged.", ex)`.

                    Write `Cora|4|60` into slot1.txt and `Dain|four|25` into slot2.txt. For slots 1 and 2, print what Load gives back, or catch the SaveDamagedException and print its Message, then `  because: ` and its inner exception's class name:

                    ```text
                    Cora is level 4 with 60 gold.
                    Slot 2 is damaged.
                      because: FormatException
                    ```
                    """,
                ExpectedOutput = """
                    Cora is level 4 with 60 gold.
                    Slot 2 is damaged.
                      because: FormatException
                    """,
                MustContain = ["class SaveDamagedException", "catch (FormatException ex)", "InnerException"],
                MustNotContain = ["because: FormatException"],
                Hint = "Load reads and splits outside its try block, and parses inside it. The caller reads the cause with ex.InnerException?.GetType().Name.",
                Solution = """
                    File.WriteAllText("slot1.txt", "Cora|4|60");
                    File.WriteAllText("slot2.txt", "Dain|four|25");

                    for (int slot = 1; slot <= 2; slot++)
                    {
                        try
                        {
                            Console.WriteLine(Load(slot));
                        }
                        catch (SaveDamagedException ex)
                        {
                            Console.WriteLine(ex.Message);
                            Console.WriteLine($"  because: {ex.InnerException?.GetType().Name}");
                        }
                    }

                    string Load(int slot)
                    {
                        string[] parts = File.ReadAllText($"slot{slot}.txt").Split('|');
                        try
                        {
                            return $"{parts[0]} is level {int.Parse(parts[1])} with {int.Parse(parts[2])} gold.";
                        }
                        catch (FormatException ex)
                        {
                            throw new SaveDamagedException($"Slot {slot} is damaged.", ex);
                        }
                    }

                    class SaveDamagedException(string message, Exception inner) : Exception(message, inner)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The load menu",
                Prompt = """
                    Write the load menu. Make the saves folder and write `Cora|4|60` into `saves/cora.txt` and `Bram|x|40` into `saves/bram.txt`. Print `Saves: ` and the names of the files in saves without their extension, sorted and joined with `, `.

                    Then the player asks for `cora`, `bram` and `dain`, in that order. Write a method `string Describe(string name)` that loads `saves/NAME.txt` and gives back:

                    - `Cora is level 4 with 60 gold.` (from the save) when it loads;
                    - `the pages are smudged beyond reading.` when a number can't be read;
                    - `no such save.` when the file isn't there.

                    For each name, print the name, `: ` and what Describe gives back:

                    ```text
                    Saves: bram, cora
                    cora: Cora is level 4 with 60 gold.
                    bram: the pages are smudged beyond reading.
                    dain: no such save.
                    ```
                    """,
                ExpectedOutput = """
                    Saves: bram, cora
                    cora: Cora is level 4 with 60 gold.
                    bram: the pages are smudged beyond reading.
                    dain: no such save.
                    """,
                MustContain = ["string Describe(string name)", "catch (FileNotFoundException)", "catch (FormatException)", "Directory.GetFiles("],
                MustNotContain = ["Saves: bram", "cora: Cora"],
                Hint = "List the folder with Directory.GetFiles, keep Path.GetFileNameWithoutExtension of each in a list, and sort it. In Describe, one try block reads, splits and parses, with a catch block for each way it can fail.",
                Solution = """
                    Directory.CreateDirectory("saves");
                    File.WriteAllText(Path.Combine("saves", "cora.txt"), "Cora|4|60");
                    File.WriteAllText(Path.Combine("saves", "bram.txt"), "Bram|x|40");

                    List<string> saves = [];
                    foreach (string file in Directory.GetFiles("saves"))
                    {
                        saves.Add(Path.GetFileNameWithoutExtension(file));
                    }

                    saves.Sort();
                    Console.WriteLine($"Saves: {string.Join(", ", saves)}");

                    string[] wanted = ["cora", "bram", "dain"];
                    foreach (string name in wanted)
                    {
                        Console.WriteLine($"{name}: {Describe(name)}");
                    }

                    string Describe(string name)
                    {
                        try
                        {
                            string[] parts = File.ReadAllText(Path.Combine("saves", name + ".txt")).Split('|');
                            return $"{parts[0]} is level {int.Parse(parts[1])} with {int.Parse(parts[2])} gold.";
                        }
                        catch (FileNotFoundException)
                        {
                            return "no such save.";
                        }
                        catch (FormatException)
                        {
                            return "the pages are smudged beyond reading.";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.7.6.d1",
                Prompt = """
                    This program should print `Slot 1 is empty.`, but it doesn't compile: **CS0160**, A previous catch clause already catches all exceptions of this or of a super type. Fix it, keeping both catch blocks.
                    """,
                BrokenCode = """
                    try
                    {
                        Console.WriteLine(File.ReadAllText("slot1.txt"));
                    }
                    catch (IOException)
                    {
                        Console.WriteLine("Slot 1 can't be read just now.");
                    }
                    catch (FileNotFoundException)
                    {
                        Console.WriteLine("Slot 1 is empty.");
                    }
                    """,
                ExpectedOutput = "Slot 1 is empty.",
                Hint = "FileNotFoundException is derived from IOException. Catch blocks are checked from the top, so which one has to come first?",
                Solution = """
                    try
                    {
                        Console.WriteLine(File.ReadAllText("slot1.txt"));
                    }
                    catch (FileNotFoundException)
                    {
                        Console.WriteLine("Slot 1 is empty.");
                    }
                    catch (IOException)
                    {
                        Console.WriteLine("Slot 1 can't be read just now.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.7.6.d2",
                Prompt = """
                    On the game's first run, this autosave crashes the program with:

                    ```text
                    DirectoryNotFoundException: Could not find a part of the path '/data/user/0/.../autosaves/inn.txt'.
                    ```

                    It should print:

                    ```text
                    Autosaved.
                    Rested at the Ember Inn.
                    ```

                    Fix it so the autosave works on a first run too.
                    """,
                BrokenCode = """
                    File.WriteAllText(Path.Combine("autosaves", "inn.txt"), "Rested at the Ember Inn.");
                    Console.WriteLine("Autosaved.");
                    Console.WriteLine(File.ReadAllText(Path.Combine("autosaves", "inn.txt")));
                    """,
                ExpectedOutput = """
                    Autosaved.
                    Rested at the Ember Inn.
                    """,
                Hint = "WriteAllText makes the file, but not the folders above it. What makes a folder, and does nothing if it's already there?",
                Solution = """
                    Directory.CreateDirectory("autosaves");
                    File.WriteAllText(Path.Combine("autosaves", "inn.txt"), "Rested at the Ember Inn.");
                    Console.WriteLine("Autosaved.");
                    Console.WriteLine(File.ReadAllText(Path.Combine("autosaves", "inn.txt")));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "The saves folder exists, but saves/slot1.txt doesn't. Which exception does reading it throw?",
                null,
                ["FileNotFoundException", "DirectoryNotFoundException", "UnauthorizedAccessException", "NullReferenceException"],
                0,
                "The folder is there and only the file is missing, so it's a FileNotFoundException. If the folder were missing too, it would be a DirectoryNotFoundException."),
            new QuizQuestion(
                "Does catch (IOException) catch an UnauthorizedAccessException?",
                null,
                ["No: UnauthorizedAccessException isn't derived from IOException", "Yes: every exception about files is an IOException", "Only on Windows", "Only when File.ReadAllText throws it"],
                0,
                "UnauthorizedAccessException is derived from SystemException, beside IOException rather than below it. Catch it as well, for example with a filter."),
            new QuizQuestion(
                "Why isn't checking File.Exists before a read enough?",
                null,
                ["The file can be deleted, or turn out unreadable, between the check and the read", "File.Exists is always false on a phone", "File.Exists reads the whole file first", "ReadAllText ignores what File.Exists said"],
                0,
                "Exists answers for one moment. Anything that happens between it and the read is a race condition, so the read still needs its try statement."),
            new QuizQuestion(
                "Why not show the player an IO exception's Message?",
                null,
                ["It holds the file's full path, which means nothing to the player and shows where the game lives", "It's always empty", "Reading it throws another exception", "It's written in a different language"],
                0,
                "The Message is for the developer's report. The player gets a calm line in the game's voice that says what happened and what to do."),
            new QuizQuestion(
                "What's wrong here?",
                "catch (IOException) { }\ncatch (FileNotFoundException) { }",
                ["The first block already catches everything the second would, so it's error CS0160", "Nothing: the blocks are checked from the bottom up", "FileNotFoundException can't be caught", "Catch blocks need a variable, such as ex"],
                0,
                "FileNotFoundException is derived from IOException, so the IOException block would always catch it first. Put the narrower class first."),
            new QuizQuestion(
                "A save loads, but holds Ayla|five|120, and int.Parse throws. How should the game report it?",
                null,
                ["Wrap the FormatException in an exception of its own that says the save is damaged, keeping it as the inner exception", "Catch it as an IOException", "Say the slot is empty", "Delete the file without saying anything"],
                0,
                "The file was found and read: it's the data that's wrong. A damaged save is different news from a missing one, and the inner exception keeps the details for you."),
        ],
        RecapCards =
        [
            new RecapCard("4.7.6.c1", "Which exception says a file isn't there, and which says its folder isn't?", "FileNotFoundException for a missing file in a folder that's there; DirectoryNotFoundException when a folder in the path is missing. Both are IOExceptions."),
            new RecapCard("4.7.6.c2", "Is UnauthorizedAccessException an IOException?", "No. It's derived from SystemException, so catch (IOException) doesn't catch it: catch it as well."),
            new RecapCard("4.7.6.c3", "What is a race condition, with files?", "A bug that only happens in an unlucky order, such as the file being deleted between File.Exists and the read. That's why the read still needs a try statement."),
            new RecapCard("4.7.6.c4", "Where should a game catch file exceptions?", "Where the player's action meets the disk, such as the load and save commands, with the narrowest classes first."),
            new RecapCard("4.7.6.c5", "What does the player see when a load fails, and what do you keep?", "The player sees a calm line in the game's voice. The exception's class and Message, with its full path, go in the developer's report."),
        ],
    };

    private static LessonContent StreamsAPieceAtATime() => new()
    {
        LessonId = "4.7.7",
        Concept = """
            File.ReadAllText and File.WriteAllText (lesson 4.7.2) move a whole file at once, every byte of it in memory. That's fine for a small save, but not for a combat log grown through two hundred hours of play, or when you only want a file's first four bytes, to see whether it's an Emberfall save at all.

            A **stream** is bytes read or written a piece at a time, from a file, from memory or elsewhere, instead of all at once. A stream keeps its place: each read carries on from where the last one stopped.

            **Why you'd want it.** However big the file, you decide how much of it is in memory at once. A program can read just the start of a file, copy one far bigger than the phone's memory, or add to a log as the game runs.

            Think of a long scroll on a lectern. You don't unroll it across the floor. You unroll a hand's width, read it, and roll on, with your thumb marking how far you've got.

            **The smallest program:**

            ```
            using System.Text;

            using (FileStream output = File.Create("rune.dat"))
            {
                output.Write(Encoding.UTF8.GetBytes("EMBER"));
            }

            using FileStream input = File.OpenRead("rune.dat");
            Console.WriteLine($"Length: {input.Length}");
            int first = input.ReadByte();
            int second = input.ReadByte();
            Console.WriteLine($"{first} {second}");
            Console.WriteLine($"Position: {input.Position}");
            ```

            ```text
            Length: 5
            69 77
            Position: 2
            ```

            **Piece by piece:**

            - `File.Create` makes the file, or empties it, and gives back a FileStream: a stream for a file, open for writing.
            - `Write` writes an array's bytes at the stream's place, and moves the place on. `Encoding.UTF8.GetBytes` (lesson 1.11.8) makes the bytes; `using System.Text;` lets you write just Encoding.
            - A FileStream holds an open file, an unmanaged resource (lesson 4.6.1), so it goes in a using, which closes the file before it's opened again.
            - `File.OpenRead` opens a file that's already there, for reading.
            - `Length` is how many bytes the stream holds, and `Position` how far along you are, both as a long (lesson 1.10.4).
            - `ReadByte` reads the next byte as an int from 0 to 255, and moves on: E is 69 and M is 77. At the end it gives back -1.

            **A piece at a time.** One byte a call is slow. To move more at once, hand Read a **buffer**: a block of memory that holds data on its way in or out, so it can move in big pieces rather than a byte at a time. Here it's a byte array of your own:

            ```
            byte[] buffer = new byte[1024];
            long total = 0;
            int count = input.Read(buffer, 0, buffer.Length);
            while (count > 0)
            {
                total += count;
                count = input.Read(buffer, 0, buffer.Length);
            }
            ```

            `Read(buffer, 0, buffer.Length)` fills the buffer from index 0 with at most buffer.Length bytes, and gives back how many it put there: maybe fewer than you asked for, and 0 at the end. So use the count, never buffer.Length: past the count, the buffer still holds bytes from the piece before.

            **Opening a file your way.** `new FileStream(path, mode)` says exactly what should happen:

            - `FileMode.Create` makes the file or empties it, like File.Create.
            - `FileMode.Open` opens the file that's there, like File.OpenRead, or throws a FileNotFoundException (lesson 4.7.6).
            - `FileMode.Append` opens or makes it, and writes after what's there.
            - `FileMode.CreateNew` makes it, or throws an IOException if it's already there.
            - `FileMode.OpenOrCreate` opens or makes it, without emptying it.

            **Streams in memory.** A MemoryStream keeps its bytes in memory, not in a file. `new MemoryStream()` starts empty and grows as you write; `new MemoryStream(bytes)` reads an array you already have; `ToArray()` gives back everything in it. After writing, set `Position = 0` to read from the start.

            **Any stream.** FileStream and MemoryStream are both derived from Stream, an abstract class (lesson 2.8.7), so a method that takes a Stream works with either: the game hands it a file, and a test hands it a MemoryStream. And `input.CopyTo(output)` copies one stream into another, a piece at a time.

            **The rules:**

            1. Open a FileStream with File.Create, File.OpenRead or new FileStream, in a using.
            2. Write, ReadByte and Read work at the stream's position, and move it on.
            3. ReadByte gives -1 at the end. Read gives the count it read, and 0 at the end: use the count, never the buffer's length.
            4. Set Position to 0 to read what you've just written.

            **Common mistakes:**

            - Forgetting using. The file stays open, and bytes still waiting in the stream may never reach it.
            - Opening a file again while a stream is still writing to it. On Windows that's an IOException.
            - Using the whole buffer after a short read, so the last piece ends with bytes from the piece before.
            - Reading a MemoryStream straight after writing it. The position is at the end, so ReadByte gives -1.
            - `byte value = stream.ReadByte();` is **CS0266**, Cannot implicitly convert type 'int' to 'byte'. ReadByte gives an int, so that -1 can mean the end.
            """,
        UnderTheHood = """
            **Two buffers.** Your byte array isn't the only buffer. A FileStream keeps one of its own, 4,096 bytes unless you ask for another size. The first ReadByte asks the operating system for up to 4,096 bytes at once, and the calls after it are handed bytes from memory until they run out. Writing works the same way: small writes gather in the stream's buffer, and go to the file in one trip when it fills, or when the stream is disposed. A trip to the operating system is slow next to copying bytes in memory, so fewer, bigger trips win.

            **The handle inside.** A FileStream keeps the **handle** the operating system lent it for the open file (lesson 4.6.6). Dispose writes out whatever is still in the stream's buffer, then gives the handle back. That's why a stream that's never disposed can lose the last bytes written to it.

            **One family.** FileStream and MemoryStream are two of many streams. .NET also has streams that compress or encrypt, and they all read and write with the same methods. CanRead, CanWrite and CanSeek say what a stream allows: a stream from File.OpenRead can't be written.

            **Text in pieces.** A character such as ë takes two bytes, and when you cut text into pieces of bytes, they can land in different pieces. Turning each piece into a string on its own then garbles it. The next lesson's StreamReader puts them back together.

            **File.OpenWrite.** It opens a file without emptying it, so writing a shorter text leaves the end of the old one behind. Use File.Create to start afresh.

            **After Dispose.** Using a stream after it's disposed throws an ObjectDisposedException, just like lesson 4.6.4's torch.
            """,
        Examples =
        [
            new WorkedExample(
                "Bytes out, bytes back",
                """
                using System.Text;

                using (FileStream output = File.Create("rune.dat"))
                {
                    output.Write(Encoding.UTF8.GetBytes("EMBER"));
                }

                using FileStream input = File.OpenRead("rune.dat");
                Console.WriteLine($"Length: {input.Length}");
                int first = input.ReadByte();
                int second = input.ReadByte();
                Console.WriteLine($"{first} {second}");
                Console.WriteLine($"Position: {input.Position}");
                """,
                """
                This prints:

                ```text
                Length: 5
                69 77
                Position: 2
                ```

                The program from the Concept. File.Create gives back a stream open for writing, Write puts the five bytes of EMBER into it, and the using block closes the file.

                File.OpenRead opens it again for reading. The stream starts at position 0. Each ReadByte gives back one byte and moves on, so after two of them the position is 2, and the next byte waiting is B.

                **Try this:** add four more ReadByte calls and print what they give back. They're 66, 69 and 82, for B, E and R, and then -1: there are only five bytes.
                """),
            new WorkedExample(
                "A buffer at a time",
                """
                using System.Text;

                byte[] bytes = Encoding.UTF8.GetBytes("Hollow Barrow");
                using MemoryStream memory = new MemoryStream(bytes);
                byte[] buffer = new byte[5];

                int count = memory.Read(buffer, 0, buffer.Length);
                while (count > 0)
                {
                    string piece = Encoding.UTF8.GetString(buffer, 0, count);
                    Console.WriteLine($"{count} bytes: [{piece}]");
                    count = memory.Read(buffer, 0, buffer.Length);
                }

                Console.WriteLine($"Done at position {memory.Position} of {memory.Length}.");
                """,
                """
                This prints:

                ```text
                5 bytes: [Hollo]
                5 bytes: [w Bar]
                3 bytes: [row]
                Done at position 13 of 13.
                ```

                The MemoryStream reads the 13 bytes of `Hollow Barrow` from the array it was made with. No file is involved at all.

                Each Read fills the 5-byte buffer from index 0 and gives back how many bytes it put there. The first two pieces are full. The third has only 3 bytes left to give. The Read after that gives back 0, and the loop ends.

                `Encoding.UTF8.GetString(buffer, 0, count)` turns just the first count bytes into text. After the third read, the buffer's last two places still hold `ar` from the piece before, and the count keeps them out.

                **Try this:** change `GetString(buffer, 0, count)` to `GetString(buffer)`. The third piece becomes `[rowar]`, with the leftovers from the second piece on the end.
                """),
            new WorkedExample(
                "Any stream will do",
                """
                using System.Text;

                File.WriteAllText("tale.txt", "Once, the Ember Road ran all the way to the sea.");
                using (FileStream file = File.OpenRead("tale.txt"))
                {
                    Console.WriteLine($"The file: {CountBytes(file)} bytes");
                }

                using MemoryStream memory = new MemoryStream(Encoding.UTF8.GetBytes("Zoë"));
                Console.WriteLine($"In memory: {CountBytes(memory)} bytes");

                long CountBytes(Stream stream)
                {
                    byte[] buffer = new byte[8];
                    long total = 0;
                    int count = stream.Read(buffer, 0, buffer.Length);
                    while (count > 0)
                    {
                        total += count;
                        count = stream.Read(buffer, 0, buffer.Length);
                    }

                    return total;
                }
                """,
                """
                This prints:

                ```text
                The file: 48 bytes
                In memory: 4 bytes
                ```

                CountBytes takes a Stream, so it doesn't know or care where the bytes come from. The first call hands it a FileStream, the second a MemoryStream.

                Inside, an 8-byte buffer is filled again and again, and each count is added to the total, until Read gives back 0. However long the file, only 8 of its bytes are ever in the buffer at once.

                Zoë is 3 characters but 4 bytes, because ë takes two in UTF-8 (lesson 1.11.8). A stream counts bytes, never characters.

                **Try this:** make the buffer 1 byte long. The answers don't change, but the loop goes round once for every byte: 48 times for the file.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using MemoryStream memory = new MemoryStream();
                byte[] letters = [65, 66, 67];
                memory.Write(letters);
                Console.WriteLine(memory.ReadByte());
                """,
                "What does this print?",
                ["-1", "65", "0", "Nothing: ReadByte throws an exception"],
                0,
                "Writing moved the position to the end, after the third byte. ReadByte carries on from there, finds nothing left, and gives back -1. Setting memory.Position = 0 first would give 65."),
            new PredictQuestion(
                """
                using System.Text;

                using MemoryStream memory = new MemoryStream(Encoding.UTF8.GetBytes("Ember Road"));
                byte[] buffer = new byte[4];
                int count = memory.Read(buffer, 0, buffer.Length);
                while (count > 0)
                {
                    Console.Write($"{count} ");
                    count = memory.Read(buffer, 0, buffer.Length);
                }
                """,
                "Ember Road is 10 bytes. What does this print?",
                ["4 4 2", "4 4 4", "10", "4 4 2 0"],
                0,
                "Each Read gives back how many bytes it put in the buffer: two full pieces of 4, then the 2 that are left. The next Read gives back 0, which ends the loop before it's printed."),
            new PredictQuestion(
                """
                File.WriteAllText("hero.txt", "Bram");
                using (FileStream stream = File.Create("hero.txt"))
                {
                }

                Console.WriteLine(File.ReadAllText("hero.txt").Length);
                """,
                "What does this print?",
                ["0", "4", "Bram", "Nothing: an IOException, because hero.txt is already there"],
                0,
                "File.Create makes the file, or empties it if it's already there. Nothing is written before the stream is closed, so the file ends up empty."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.7.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Four bytes in a file",
                Prompt = """
                    Write a program that writes the bytes of `EMBR` to a file named `header.dat`, using File.Create in a using block. Then open the file with File.OpenRead and print its Length:

                    ```text
                    Length: 4
                    ```
                    """,
                ExpectedOutput = "Length: 4",
                MustContain = ["File.Create(", "File.OpenRead(", ".Write("],
                MustNotContain = ["Length: 4"],
                Hint = "Copy the shape of the first example: Encoding.UTF8.GetBytes turns EMBR into bytes, Write puts them in the stream, and the using block closes the file before File.OpenRead opens it.",
                Solution = """
                    using System.Text;

                    using (FileStream output = File.Create("header.dat"))
                    {
                        output.Write(Encoding.UTF8.GetBytes("EMBR"));
                    }

                    using FileStream input = File.OpenRead("header.dat");
                    Console.WriteLine($"Length: {input.Length}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Every byte, one by one",
                Prompt = """
                    This program reads only the first byte of the rune. Change the end so it reads every byte with ReadByte, printing each on its own line, until ReadByte gives back -1:

                    ```text
                    69
                    77
                    66
                    69
                    82
                    ```
                    """,
                StarterCode = """
                    using System.Text;

                    using (FileStream output = File.Create("rune.dat"))
                    {
                        output.Write(Encoding.UTF8.GetBytes("EMBER"));
                    }

                    using FileStream input = File.OpenRead("rune.dat");
                    Console.WriteLine(input.ReadByte());
                    """,
                ExpectedOutput = """
                    69
                    77
                    66
                    69
                    82
                    """,
                MustContain = ["ReadByte()", "-1"],
                MustNotContain = ["82"],
                Hint = "Read the first byte into an int variable before a while loop. Inside the loop, print it and read the next one. The loop goes on while the value isn't -1.",
                Solution = """
                    using System.Text;

                    using (FileStream output = File.Create("rune.dat"))
                    {
                        output.Write(Encoding.UTF8.GetBytes("EMBER"));
                    }

                    using FileStream input = File.OpenRead("rune.dat");
                    int value = input.ReadByte();
                    while (value != -1)
                    {
                        Console.WriteLine(value);
                        value = input.ReadByte();
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Back to the start",
                Prompt = """
                    Write a program that makes an empty MemoryStream with `new MemoryStream()` in a using declaration, and writes the bytes of `Wren` into it. Print its Length and its Position. Then set the Position back to 0, read one byte with ReadByte and print it:

                    ```text
                    Length: 4
                    Position: 4
                    First byte: 87
                    ```
                    """,
                ExpectedOutput = """
                    Length: 4
                    Position: 4
                    First byte: 87
                    """,
                MustContain = ["new MemoryStream()", "Position = 0", "ReadByte()"],
                MustNotContain = ["87", "Length: 4", "Position: 4"],
                Hint = "Writing leaves the position at the end, where there's nothing to read. memory.Position = 0 moves it back to the first byte.",
                Solution = """
                    using System.Text;

                    using MemoryStream memory = new MemoryStream();
                    memory.Write(Encoding.UTF8.GetBytes("Wren"));
                    Console.WriteLine($"Length: {memory.Length}");
                    Console.WriteLine($"Position: {memory.Position}");
                    memory.Position = 0;
                    Console.WriteLine($"First byte: {memory.ReadByte()}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Eight bytes at a time",
                Prompt = """
                    Write a program that saves `The Ember Road runs east.` to `road.txt` with File.WriteAllText. Then open the file with File.OpenRead and read it with a buffer of 8 bytes, `new byte[8]`, adding up the counts Read gives back until it gives back 0. Print the total:

                    ```text
                    Read 25 bytes.
                    ```
                    """,
                ExpectedOutput = "Read 25 bytes.",
                MustContain = ["new byte[8]", ".Read(", "File.OpenRead("],
                MustNotContain = ["25", "ReadAllText", ".Length}"],
                Hint = "Keep a long total. Read once before a while loop, then inside the loop add the count to the total and read again. The loop goes on while the count is more than 0.",
                Solution = """
                    File.WriteAllText("road.txt", "The Ember Road runs east.");

                    using FileStream input = File.OpenRead("road.txt");
                    byte[] buffer = new byte[8];
                    long total = 0;
                    int count = input.Read(buffer, 0, buffer.Length);
                    while (count > 0)
                    {
                        total += count;
                        count = input.Read(buffer, 0, buffer.Length);
                    }

                    Console.WriteLine($"Read {total} bytes.");
                    """,
            },
            new Exercise
            {
                Id = "4.7.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the ford in pieces",
                Prompt = """
                    Without looking back, write a program that makes a MemoryStream from the bytes of `Ashen Ford`, and reads it with a buffer of 4 bytes, `new byte[4]`. Print each piece as text, in square brackets, turning only the bytes Read gave back into text:

                    ```text
                    [Ashe]
                    [n Fo]
                    [rd]
                    ```
                    """,
                ExpectedOutput = """
                    [Ashe]
                    [n Fo]
                    [rd]
                    """,
                MustContain = ["new MemoryStream(", "new byte[4]", ".Read("],
                MustNotContain = ["Ashe]", "Substring"],
                Hint = "Encoding.UTF8.GetString can take the buffer, the index to start from and how many bytes to use. Use the count Read gave back, so the last piece has no leftovers.",
                Solution = """
                    using System.Text;

                    using MemoryStream memory = new MemoryStream(Encoding.UTF8.GetBytes("Ashen Ford"));
                    byte[] buffer = new byte[4];
                    int count = memory.Read(buffer, 0, buffer.Length);
                    while (count > 0)
                    {
                        Console.WriteLine($"[{Encoding.UTF8.GetString(buffer, 0, count)}]");
                        count = memory.Read(buffer, 0, buffer.Length);
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The next day, at the end",
                Prompt = """
                    This program writes `Day 1.` to the journal and prints it. Between those two lines, open the file with `new FileStream("journal.txt", FileMode.Append)` in a using block, and write the bytes of ` Day 2.` (with a space at the start), so the program prints:

                    ```text
                    Day 1. Day 2.
                    ```
                    """,
                StarterCode = """
                    using System.Text;

                    File.WriteAllText("journal.txt", "Day 1.");

                    Console.WriteLine(File.ReadAllText("journal.txt"));
                    """,
                ExpectedOutput = "Day 1. Day 2.",
                MustContain = ["FileMode.Append", ".Write("],
                MustNotContain = ["AppendAllText", "Day 1. Day 2."],
                Hint = "FileMode.Append starts writing after what's already in the file. Close the stream, with the end of its using block, before the file is read.",
                Solution = """
                    using System.Text;

                    File.WriteAllText("journal.txt", "Day 1.");

                    using (FileStream stream = new FileStream("journal.txt", FileMode.Append))
                    {
                        stream.Write(Encoding.UTF8.GetBytes(" Day 2."));
                    }

                    Console.WriteLine(File.ReadAllText("journal.txt"));
                    """,
            },
            new Exercise
            {
                Id = "4.7.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Commas in any stream",
                Prompt = """
                    Write a method `int CountCommas(Stream stream)` that reads the stream with ReadByte until it gives back -1, and counts the bytes that are a comma. (A char compares with an int, so `value == ','` works.)

                    Save `sword,shield,potion,potion` to `loot.txt`, open it with File.OpenRead in a using block, and count its commas. Then count the commas in a MemoryStream made from the bytes of `gold,gem`:

                    ```text
                    Commas in the file: 3
                    Commas in memory: 1
                    ```
                    """,
                ExpectedOutput = """
                    Commas in the file: 3
                    Commas in memory: 1
                    """,
                MustContain = ["int CountCommas(Stream stream)", "ReadByte()", "new MemoryStream("],
                MustNotContain = [": 3", ": 1", "Split"],
                Hint = "CountCommas takes a Stream, so a FileStream and a MemoryStream both fit. Inside, it's the ReadByte loop from the second exercise, with a counter that goes up when the value is ','.",
                Solution = """
                    using System.Text;

                    File.WriteAllText("loot.txt", "sword,shield,potion,potion");
                    using (FileStream file = File.OpenRead("loot.txt"))
                    {
                        Console.WriteLine($"Commas in the file: {CountCommas(file)}");
                    }

                    using MemoryStream memory = new MemoryStream(Encoding.UTF8.GetBytes("gold,gem"));
                    Console.WriteLine($"Commas in memory: {CountCommas(memory)}");

                    int CountCommas(Stream stream)
                    {
                        int commas = 0;
                        int value = stream.ReadByte();
                        while (value != -1)
                        {
                            if (value == ',')
                            {
                                commas++;
                            }

                            value = stream.ReadByte();
                        }

                        return commas;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.7.e8",
                Tier = ExerciseTier.Stretch,
                Title = "A copy of the map",
                Prompt = """
                    Write a program that saves `Mirefen: three bridges, one ferry.` to `map.txt`. Open it with File.OpenRead in a using block, and inside the block make `map-copy.txt` with File.Create, in a using declaration, and copy the first stream into it with CopyTo. After the block, print the copy's text, and its size from `new FileInfo("map-copy.txt").Length`:

                    ```text
                    Mirefen: three bridges, one ferry.
                    34 bytes copied.
                    ```
                    """,
                ExpectedOutput = """
                    Mirefen: three bridges, one ferry.
                    34 bytes copied.
                    """,
                MustContain = [".CopyTo(", "File.Create(\"map-copy.txt\")"],
                MustNotContain = ["34", "ReadAllText(\"map.txt\")"],
                Hint = "input.CopyTo(output) copies everything from input's position to its end. Both streams are closed when the block ends, so the copy can be read after it.",
                Solution = """
                    File.WriteAllText("map.txt", "Mirefen: three bridges, one ferry.");

                    using (FileStream input = File.OpenRead("map.txt"))
                    {
                        using FileStream output = File.Create("map-copy.txt");
                        input.CopyTo(output);
                    }

                    Console.WriteLine(File.ReadAllText("map-copy.txt"));
                    Console.WriteLine($"{new FileInfo("map-copy.txt").Length} bytes copied.");
                    """,
            },
            new Exercise
            {
                Id = "4.7.7.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Only real saves on the load screen",
                Prompt = """
                    Every Emberfall save starts with the four bytes of `EMBR`. The load screen should list only real saves, and it should read just those first four bytes of each file, not the whole thing.

                    Keep `byte[] signature = Encoding.UTF8.GetBytes("EMBR");` and write a method `bool HasSignature(Stream stream)` that reads up to four bytes with ReadByte, comparing each with the matching byte of signature, and gives back false at the first one that differs. (At the end of a short file ReadByte gives -1, which never matches.)

                    Save these files with File.WriteAllText: `slot1.sav` holding `EMBR|Ayla|5`, `slot2.sav` holding `EMBR|Bram|3`, `map.sav` holding `MAP!` and `note.sav` holding `Hi`. Then go through the names in that order, open each with File.OpenRead in a using declaration, and print:

                    ```text
                    slot1.sav: an Emberfall save
                    slot2.sav: an Emberfall save
                    map.sav: not a save
                    note.sav: not a save
                    ```
                    """,
                ExpectedOutput = """
                    slot1.sav: an Emberfall save
                    slot2.sav: an Emberfall save
                    map.sav: not a save
                    note.sav: not a save
                    """,
                MustContain = ["bool HasSignature(Stream stream)", "ReadByte()", "File.OpenRead("],
                MustNotContain = ["ReadAllText", "StartsWith", "Contains("],
                Hint = "Loop over the bytes of signature with foreach. For each, read one byte from the stream and return false if it isn't the same. If the loop finishes, all four matched.",
                Solution = """
                    using System.Text;

                    byte[] signature = Encoding.UTF8.GetBytes("EMBR");
                    File.WriteAllText("slot1.sav", "EMBR|Ayla|5");
                    File.WriteAllText("slot2.sav", "EMBR|Bram|3");
                    File.WriteAllText("map.sav", "MAP!");
                    File.WriteAllText("note.sav", "Hi");

                    string[] names = ["slot1.sav", "slot2.sav", "map.sav", "note.sav"];
                    foreach (string name in names)
                    {
                        using FileStream stream = File.OpenRead(name);
                        string verdict = HasSignature(stream) ? "an Emberfall save" : "not a save";
                        Console.WriteLine($"{name}: {verdict}");
                    }

                    bool HasSignature(Stream stream)
                    {
                        foreach (byte expected in signature)
                        {
                            if (stream.ReadByte() != expected)
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.7.7.d1",
                Prompt = """
                    This program reads `Ashen Ford` in pieces of 4 bytes and joins them with `|`. It should print `Ashe|n Fo|rd`, but it prints `Ashe|n Fo|rdFo`. Find the bug and fix it:

                    ```text
                    Ashe|n Fo|rd
                    ```
                    """,
                BrokenCode = """
                    using System.Text;

                    using MemoryStream memory = new MemoryStream(Encoding.UTF8.GetBytes("Ashen Ford"));
                    byte[] buffer = new byte[4];
                    List<string> pieces = [];
                    int count = memory.Read(buffer, 0, buffer.Length);
                    while (count > 0)
                    {
                        pieces.Add(Encoding.UTF8.GetString(buffer));
                        count = memory.Read(buffer, 0, buffer.Length);
                    }

                    Console.WriteLine(string.Join("|", pieces));
                    """,
                ExpectedOutput = "Ashe|n Fo|rd",
                Hint = "The last Read put only 2 bytes in the buffer. What's in the other 2 places? Read tells you how many bytes are new.",
                Solution = """
                    using System.Text;

                    using MemoryStream memory = new MemoryStream(Encoding.UTF8.GetBytes("Ashen Ford"));
                    byte[] buffer = new byte[4];
                    List<string> pieces = [];
                    int count = memory.Read(buffer, 0, buffer.Length);
                    while (count > 0)
                    {
                        pieces.Add(Encoding.UTF8.GetString(buffer, 0, count));
                        count = memory.Read(buffer, 0, buffer.Length);
                    }

                    Console.WriteLine(string.Join("|", pieces));
                    """,
            },
            new DebugDrill
            {
                Id = "4.7.7.d2",
                Prompt = """
                    This program writes Bram's name into a MemoryStream and reads back the first byte. It should print `First byte: 66`, for B, but it prints `First byte: -1`. Fix it:

                    ```text
                    First byte: 66
                    ```
                    """,
                BrokenCode = """
                    using System.Text;

                    using MemoryStream memory = new MemoryStream();
                    memory.Write(Encoding.UTF8.GetBytes("Bram"));
                    Console.WriteLine($"First byte: {memory.ReadByte()}");
                    """,
                ExpectedOutput = "First byte: 66",
                Hint = "Where is the stream's position after the write? ReadByte carries on from there.",
                Solution = """
                    using System.Text;

                    using MemoryStream memory = new MemoryStream();
                    memory.Write(Encoding.UTF8.GetBytes("Bram"));
                    memory.Position = 0;
                    Console.WriteLine($"First byte: {memory.ReadByte()}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a stream?",
                null,
                ["Bytes read or written a piece at a time, from a file, from memory or elsewhere", "A whole file loaded into memory at once", "A list of every file in a folder", "A string that holds a file's text"],
                0,
                "A stream moves bytes a piece at a time and keeps its place, so a program never needs the whole file in memory."),
            new QuizQuestion(
                "What does `stream.Read(buffer, 0, buffer.Length)` give back?",
                null,
                ["How many bytes it put in the buffer, or 0 at the end", "The next byte, or -1 at the end", "Always buffer.Length", "The stream's new position"],
                0,
                "Read fills the buffer from index 0 and gives back the count. It can be fewer than you asked for, and 0 means there's nothing left. ReadByte is the one that gives -1."),
            new QuizQuestion(
                "After the last Read of a file, why use the count rather than the buffer's length?",
                null,
                ["The last piece is usually shorter, and the rest of the buffer still holds bytes from the piece before", "The buffer's length changes after every Read", "Using the length closes the stream", "The count is always bigger than the length"],
                0,
                "Read only overwrites as many bytes as it gives back. Past the count, the buffer holds leftovers from the previous piece."),
            new QuizQuestion(
                "Why does a FileStream belong in a using?",
                null,
                ["It holds an open file, and Dispose writes out its buffer and gives the file back to the operating system", "Without using, File.Create doesn't make the file", "using makes reading faster", "A FileStream can only be used once"],
                0,
                "A FileStream is disposable, like unit 4.6's torches. Dispose sends any bytes still in its buffer to the file, and closes it, even when an exception is thrown."),
            new QuizQuestion(
                "What does this print?",
                "using MemoryStream memory = new MemoryStream();\nbyte[] bytes = [1, 2, 3, 4, 5];\nmemory.Write(bytes);\nConsole.WriteLine($\"{memory.Length} {memory.Position}\");",
                ["5 5", "5 0", "0 5", "5 4"],
                0,
                "Five bytes were written, so the Length is 5, and writing moved the position along to just after them."),
            new QuizQuestion(
                "Which FileMode opens a file and writes after what's already in it?",
                null,
                ["FileMode.Append", "FileMode.Create", "FileMode.OpenOrCreate", "FileMode.CreateNew"],
                0,
                "Append starts at the end. Create empties the file first, OpenOrCreate starts at the beginning and writes over what's there, and CreateNew refuses a file that already exists."),
        ],
        RecapCards =
        [
            new RecapCard("4.7.7.c1", "What is a stream?", "Bytes read or written a piece at a time, from a file, from memory or elsewhere. It keeps its place, so each read carries on from the last."),
            new RecapCard("4.7.7.c2", "What is a buffer?", "A block of memory that holds data on its way in or out, such as a byte array you hand to Read, so data moves in big pieces."),
            new RecapCard("4.7.7.c3", "What do ReadByte and Read give back at the end of a stream?", "ReadByte gives -1. Read gives 0, and otherwise the number of bytes it put in the buffer."),
            new RecapCard("4.7.7.c4", "How do you read back what you just wrote to a MemoryStream?", "Set its Position to 0 first, because writing leaves the position at the end."),
            new RecapCard("4.7.7.c5", "Why write a method that takes a Stream?", "It works with a FileStream, a MemoryStream or any other stream, so tests can hand it bytes in memory instead of a file."),
        ],
    };

    private static LessonContent StreamReaderAndStreamWriter() => new()
    {
        LessonId = "4.7.8",
        Concept = """
            Lesson 4.7.7's streams move bytes. Text needs more than that: an encoding to turn characters into bytes and back (lesson 1.11.8), line breaks, and care where a character's bytes are split between two pieces. .NET wraps a stream in a writer or a reader that does all of it for you.

            A StreamWriter writes text to a stream, and a StreamReader reads text from one, a line at a time if you like. Neither needs the whole file in memory.

            **Why you'd want them.** Emberfall's chronicle grows as the player plays: a line for every deed, for two hundred hours. A StreamWriter adds the lines as they happen. A StreamReader reads them back one at a time, so even a huge chronicle never has to fit in memory all at once.

            Think of the scribe at the inn who keeps the chronicle. He jots each event on a wax tablet, and copies the tablet into the great book when it's full, or when the day ends. The tablet is quick, but the book is what lasts. A StreamWriter is that scribe, and the tablet is its buffer.

            **The smallest program:**

            ```
            using (StreamWriter writer = new StreamWriter("journal.txt"))
            {
                writer.WriteLine("Day 1: Left the village.");
                writer.WriteLine("Day 2: Crossed the Ashen Ford.");
            }

            using StreamReader reader = new StreamReader("journal.txt");
            string? line = reader.ReadLine();
            while (line is not null)
            {
                Console.WriteLine($"> {line}");
                line = reader.ReadLine();
            }
            ```

            ```text
            > Day 1: Left the village.
            > Day 2: Crossed the Ashen Ford.
            ```

            **Piece by piece:**

            - `new StreamWriter("journal.txt")` opens the file for writing, making it or emptying it, the way File.Create does. Inside, it opens a FileStream of its own.
            - `WriteLine` writes text and a line break; `Write` writes text alone. They work just like Console's.
            - `new StreamReader("journal.txt")` opens the file for reading.
            - `ReadLine` gives back the next line, without its line break, or null when there are no lines left. Its type is string?, so the loop checks for null before it uses the line.
            - Both are disposable, so both go in a using. The writer's block ends, and closes the file, before the reader opens it.
            - `ReadToEnd` gives back everything from the reader's place to the end, as one string.

            **Text waits.** A StreamWriter doesn't send each line to the file as you write it. It keeps the text in its buffer and sends it in big pieces, because every trip to the file is slow. To **flush** is to write out at once the data waiting in a buffer, instead of when the buffer fills or the stream closes. `Flush()` does it, and so does Dispose. A MemoryStream shows the waiting:

            ```
            using MemoryStream memory = new MemoryStream();
            using StreamWriter writer = new StreamWriter(memory);
            writer.Write("Rested");
            Console.WriteLine(memory.Length);
            writer.Flush();
            Console.WriteLine(memory.Length);
            ```

            ```text
            0
            6
            ```

            If the scribe wanders off with a full tablet, those events never reach the book. A writer that's never disposed is that scribe: its last lines are still in the buffer when the program ends, and they're lost.

            **Your choices:**

            - `writer.AutoFlush = true;` flushes after every Write. It's slower, but nothing waits, which suits a log you want whole even if the game crashes.
            - `new StreamWriter(path, append: true)` writes after what's already in the file, and makes the file if it isn't there.
            - `File.ReadLines(path)` hands a foreach the lines one at a time, reading as the loop asks. File.ReadAllLines (lesson 4.7.3) reads them all before you see the first.

            **The rules:**

            1. Write text with a StreamWriter and read it with a StreamReader, each in a using.
            2. Read with ReadLine until it gives back null.
            3. Text waits in the writer's buffer until it's flushed: by Flush, by AutoFlush, or by Dispose.
            4. Dispose the writer before anything reads the file it wrote.
            5. Use append: true to add to a file. Without it, the file is emptied first.
            6. For a big file, read with ReadLine or File.ReadLines, not ReadAllLines.

            **Common mistakes:**

            - Never disposing a writer, so its last lines never reach the file.
            - `string line = reader.ReadLine();` is warning **CS8600**, Converting null literal or possible null value to non-nullable type. Declare it as string?, and check for null.
            - Calling ReadLine twice in each turn of the loop, once to check and once to print, so every other line is skipped.
            - Forgetting append: true, and wiping the journal every time the game starts.
            - Reading a file while its writer is still open. On Windows that's an IOException, and anywhere, the text still in the buffer isn't in the file yet.
            """,
        UnderTheHood = """
            **Wrappers that own their stream.** Made from a path, a StreamWriter opens a FileStream itself. Made from a stream, it takes that one. Either way, disposing the writer disposes the stream, and StreamReader does the same.

            **Two buffers again.** The writer keeps characters in a buffer of its own. When it flushes, it turns them into bytes with its encoding, UTF-8 with no marker bytes at the start unless you choose another, and hands them to the stream. Flush on the writer flushes the FileStream's own buffer too. Even then, the operating system may hold the bytes in memory for a moment before they reach the disk. Lesson 4.7.10 deals with that.

            **Edges.** A StreamReader reads bytes in big pieces, and keeps any half of a character left at the end of one piece until the rest arrives in the next. So ë, whose two bytes can land in different pieces, always comes out whole, which lesson 4.7.7's GetString on each piece couldn't promise.

            **Lines.** ReadLine ends a line at `\n`, `\r\n` or `\r`, and leaves the line break out. WriteLine adds Environment.NewLine (lesson 4.7.3). So a file written on Windows and read on a phone still splits into the right lines.

            **Familiar names.** A StreamWriter is a TextWriter, and so is the console's own output, which is why Write and WriteLine look just like Console's. File.ReadLines is a StreamReader and a ReadLine loop, wrapped in a sequence (unit 3.4) for foreach to walk. foreach disposes it when the loop ends, even by break (lesson 4.6.3), and that closes the file.
            """,
        Examples =
        [
            new WorkedExample(
                "Writing the journal, reading it back",
                """
                using (StreamWriter writer = new StreamWriter("journal.txt"))
                {
                    writer.WriteLine("Day 1: Left the village.");
                    writer.WriteLine("Day 2: Crossed the Ashen Ford.");
                }

                using StreamReader reader = new StreamReader("journal.txt");
                string? line = reader.ReadLine();
                while (line is not null)
                {
                    Console.WriteLine($"> {line}");
                    line = reader.ReadLine();
                }
                """,
                """
                This prints:

                ```text
                > Day 1: Left the village.
                > Day 2: Crossed the Ashen Ford.
                ```

                The program from the Concept. The writer makes journal.txt and writes two lines into its buffer. At the end of the using block, Dispose flushes them to the file and closes it.

                The reader then opens the file. The first ReadLine is outside the loop, so the loop can check it for null. Each turn prints the line and reads the next. The third ReadLine finds nothing left and gives back null, and the loop ends.

                **Try this:** replace the loop with `Console.Write(reader.ReadToEnd());`. The same two lines appear, without the `>` in front: ReadToEnd gives back the whole rest of the file as one string, line breaks and all.
                """),
            new WorkedExample(
                "Text waits in the buffer",
                """
                using MemoryStream memory = new MemoryStream();
                using StreamWriter writer = new StreamWriter(memory);

                writer.Write("Rested");
                Console.WriteLine($"After Write: {memory.Length}");
                writer.Flush();
                Console.WriteLine($"After Flush: {memory.Length}");

                writer.AutoFlush = true;
                writer.Write(" at the inn");
                Console.WriteLine($"With AutoFlush: {memory.Length}");
                """,
                """
                This prints:

                ```text
                After Write: 0
                After Flush: 6
                With AutoFlush: 17
                ```

                The writer is made over a MemoryStream, so you can look at the stream's Length and see exactly when bytes arrive.

                After Write, the six characters of `Rested` are in the writer's buffer, and the stream is still empty. Flush turns them into six bytes and hands them over. With AutoFlush on, every Write is flushed as it happens, so the 11 characters of ` at the inn` arrive at once, making 17.

                The two using declarations are disposed in reverse order: the writer first, which flushes anything left and closes the MemoryStream, then the MemoryStream, which is already closed.

                **Try this:** take out the Flush line. The second number becomes 0 too, and the third is still 17: with AutoFlush on, nothing is left waiting in the buffer.
                """),
            new WorkedExample(
                "Adding to the chronicle, reading it as needed",
                """
                using (StreamWriter writer = new StreamWriter("chronicle.txt"))
                {
                    writer.WriteLine("Freed the miller's dog.");
                }

                string[] deeds = ["Crossed the Ashen Ford.", "Lit the beacon on Grey Tor.", "Slept at the Sleeping Stag."];
                foreach (string deed in deeds)
                {
                    using StreamWriter writer = new StreamWriter("chronicle.txt", append: true);
                    writer.WriteLine(deed);
                }

                foreach (string line in File.ReadLines("chronicle.txt"))
                {
                    Console.WriteLine(line);
                    if (line.Contains("beacon"))
                    {
                        Console.WriteLine("(stopped reading here)");
                        break;
                    }
                }
                """,
                """
                This prints:

                ```text
                Freed the miller's dog.
                Crossed the Ashen Ford.
                Lit the beacon on Grey Tor.
                (stopped reading here)
                ```

                The first writer starts the chronicle afresh. Each writer in the loop is opened with `append: true`, so it adds its deed after what's there instead of emptying the file, and its using declaration closes it at the end of each turn.

                File.ReadLines reads a line only when the foreach asks for one. At the beacon the loop breaks, so the last deed is never read at all, and foreach disposes the reader, closing the file.

                **Try this:** take out `append: true`. Each writer empties the file before it writes, so the chronicle holds only `Slept at the Sleeping Stag.`, and the loop prints just that line.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using MemoryStream memory = new MemoryStream();
                using StreamWriter writer = new StreamWriter(memory);
                writer.Write("Rest");
                Console.WriteLine(memory.Length);
                writer.Flush();
                Console.WriteLine(memory.Length);
                """,
                "What two numbers does this print?",
                ["0, then 4", "4, then 4", "0, then 0", "4, then 8"],
                0,
                "Write puts the text in the writer's buffer, so the stream is still empty. Flush sends the four bytes on to the stream."),
            new PredictQuestion(
                """
                using (StreamWriter writer = new StreamWriter("log.txt"))
                {
                    writer.WriteLine("Bought rope.");
                }

                using (StreamWriter writer = new StreamWriter("log.txt"))
                {
                    writer.WriteLine("Sold a pelt.");
                }

                Console.Write(File.ReadAllText("log.txt"));
                """,
                "What does this print?",
                ["Sold a pelt.", "Bought rope. and then Sold a pelt.", "Bought rope.", "Nothing: an IOException, because log.txt is already there"],
                0,
                "new StreamWriter(path) empties the file before it writes, so the second writer wipes out the first line. append: true would have kept it."),
            new PredictQuestion(
                """
                // journal.txt holds four lines: Day 1, Day 2, Day 3 and Day 4.
                using StreamReader reader = new StreamReader("journal.txt");
                while (reader.ReadLine() is not null)
                {
                    Console.WriteLine(reader.ReadLine());
                }
                """,
                "What does this print?",
                ["Day 2 and Day 4", "Day 1, Day 2, Day 3 and Day 4", "Day 1 and Day 3", "Day 1 to Day 4, then an empty line"],
                0,
                "Every ReadLine moves on a line. The check reads Day 1 and throws it away, the WriteLine reads and prints Day 2, and so on, so only every second line is printed."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.7.8.e1",
                Tier = ExerciseTier.Core,
                Title = "The party, written and read",
                Prompt = """
                    Write a program that writes `Ayla`, `Bram` and `Cora` to `party.txt`, one to a line, with a StreamWriter in a using block. Then read the file back with a StreamReader, a line at a time until ReadLine gives back null, printing each line after `- `:

                    ```text
                    - Ayla
                    - Bram
                    - Cora
                    ```
                    """,
                ExpectedOutput = """
                    - Ayla
                    - Bram
                    - Cora
                    """,
                MustContain = ["new StreamWriter(", "new StreamReader(", "ReadLine()"],
                MustNotContain = ["- Ayla", "File."],
                Hint = "Copy the shape of the first example. Read one line before the while loop, and read the next one as the last thing inside it.",
                Solution = """
                    using (StreamWriter writer = new StreamWriter("party.txt"))
                    {
                        writer.WriteLine("Ayla");
                        writer.WriteLine("Bram");
                        writer.WriteLine("Cora");
                    }

                    using StreamReader reader = new StreamReader("party.txt");
                    string? line = reader.ReadLine();
                    while (line is not null)
                    {
                        Console.WriteLine($"- {line}");
                        line = reader.ReadLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Number the days",
                Prompt = """
                    This program prints the journal with ReadToEnd. Change the reading so it goes a line at a time with ReadLine, and numbers the days:

                    ```text
                    Day 1: Left the village.
                    Day 2: Crossed the Ashen Ford.
                    Day 3: Camped below Grey Tor.
                    ```
                    """,
                StarterCode = """
                    using (StreamWriter writer = new StreamWriter("journal.txt"))
                    {
                        writer.WriteLine("Left the village.");
                        writer.WriteLine("Crossed the Ashen Ford.");
                        writer.WriteLine("Camped below Grey Tor.");
                    }

                    using StreamReader reader = new StreamReader("journal.txt");
                    Console.Write(reader.ReadToEnd());
                    """,
                ExpectedOutput = """
                    Day 1: Left the village.
                    Day 2: Crossed the Ashen Ford.
                    Day 3: Camped below Grey Tor.
                    """,
                MustContain = ["ReadLine()"],
                MustNotContain = ["ReadToEnd", "Day 1"],
                Hint = "Keep a day counter that starts at 1, and add 1 to it each time round the ReadLine loop.",
                Solution = """
                    using (StreamWriter writer = new StreamWriter("journal.txt"))
                    {
                        writer.WriteLine("Left the village.");
                        writer.WriteLine("Crossed the Ashen Ford.");
                        writer.WriteLine("Camped below Grey Tor.");
                    }

                    using StreamReader reader = new StreamReader("journal.txt");
                    int day = 1;
                    string? line = reader.ReadLine();
                    while (line is not null)
                    {
                        Console.WriteLine($"Day {day}: {line}");
                        day++;
                        line = reader.ReadLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.8.e3",
                Tier = ExerciseTier.Core,
                Title = "The second day, added",
                Prompt = """
                    Write a program that writes `Day 1: Set out from Emberfall.` to `journal.txt` with a StreamWriter in a using block. Then open a second StreamWriter with `append: true`, in another using block, and write `Day 2: Reached the Ashen Ford.` Last, read the whole file with a StreamReader's ReadToEnd, and print it with Console.Write:

                    ```text
                    Day 1: Set out from Emberfall.
                    Day 2: Reached the Ashen Ford.
                    ```
                    """,
                ExpectedOutput = """
                    Day 1: Set out from Emberfall.
                    Day 2: Reached the Ashen Ford.
                    """,
                MustContain = ["append: true", "ReadToEnd()"],
                MustNotContain = ["AppendAll"],
                Hint = "Without append: true, the second writer would empty the file first. With it, the writer starts after the first line.",
                Solution = """
                    using (StreamWriter writer = new StreamWriter("journal.txt"))
                    {
                        writer.WriteLine("Day 1: Set out from Emberfall.");
                    }

                    using (StreamWriter writer = new StreamWriter("journal.txt", append: true))
                    {
                        writer.WriteLine("Day 2: Reached the Ashen Ford.");
                    }

                    using StreamReader reader = new StreamReader("journal.txt");
                    Console.Write(reader.ReadToEnd());
                    """,
            },
            new Exercise
            {
                Id = "4.7.8.e4",
                Tier = ExerciseTier.Core,
                Title = "See the flush",
                Prompt = """
                    Write a program that makes a MemoryStream with `new MemoryStream()` and a StreamWriter over it, both in using declarations. Write `Ember` with Write, and print the stream's Length. Then call Flush and print the Length again:

                    ```text
                    Before Flush: 0
                    After Flush: 5
                    ```
                    """,
                ExpectedOutput = """
                    Before Flush: 0
                    After Flush: 5
                    """,
                MustContain = ["new MemoryStream()", "new StreamWriter(", ".Flush()"],
                MustNotContain = ["Flush: 0", "Flush: 5", "AutoFlush"],
                Hint = "The writer keeps the text in its buffer until it's flushed, so the stream's Length stays 0 until Flush hands the bytes over.",
                Solution = """
                    using MemoryStream memory = new MemoryStream();
                    using StreamWriter writer = new StreamWriter(memory);
                    writer.Write("Ember");
                    Console.WriteLine($"Before Flush: {memory.Length}");
                    writer.Flush();
                    Console.WriteLine($"After Flush: {memory.Length}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the chronicle",
                Prompt = """
                    Without looking back, write a program that keeps this array:

                    ```
                    string[] deeds = ["Freed the miller's dog.", "Crossed the Ashen Ford.", "Lit the beacon on Grey Tor."];
                    ```

                    Write each deed to `chronicle.txt` as `Deed N: ...`, numbered from 1, with a StreamWriter in a using block. Then read the file back with a StreamReader, a line at a time until ReadLine gives back null, printing each line and counting them. Last, print the count:

                    ```text
                    Deed 1: Freed the miller's dog.
                    Deed 2: Crossed the Ashen Ford.
                    Deed 3: Lit the beacon on Grey Tor.
                    3 deeds recorded.
                    ```
                    """,
                ExpectedOutput = """
                    Deed 1: Freed the miller's dog.
                    Deed 2: Crossed the Ashen Ford.
                    Deed 3: Lit the beacon on Grey Tor.
                    3 deeds recorded.
                    """,
                MustContain = ["new StreamWriter(", "new StreamReader(", "ReadLine()"],
                MustNotContain = ["Deed 1:", "3 deeds", "File."],
                Hint = "A for loop numbers the deeds as they're written: i + 1. The reading loop is the one from the first example, with a counter that goes up each turn.",
                Solution = """
                    string[] deeds = ["Freed the miller's dog.", "Crossed the Ashen Ford.", "Lit the beacon on Grey Tor."];

                    using (StreamWriter writer = new StreamWriter("chronicle.txt"))
                    {
                        for (int i = 0; i < deeds.Length; i++)
                        {
                            writer.WriteLine($"Deed {i + 1}: {deeds[i]}");
                        }
                    }

                    using StreamReader reader = new StreamReader("chronicle.txt");
                    int count = 0;
                    string? line = reader.ReadLine();
                    while (line is not null)
                    {
                        Console.WriteLine(line);
                        count++;
                        line = reader.ReadLine();
                    }

                    Console.WriteLine($"{count} deeds recorded.");
                    """,
            },
            new Exercise
            {
                Id = "4.7.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Stop at the first quest",
                Prompt = """
                    This program reads the whole log into memory just to find the first quest. Change it to read with File.ReadLines, so reading stops at the first quest, and count the lines the loop looked at. Print the count after the loop:

                    ```text
                    First quest: Quest: Find the lost lantern.
                    Looked at 3 lines.
                    ```
                    """,
                StarterCode = """
                    File.WriteAllLines("log.txt", ["Rested at the inn.", "Bought rope.", "Quest: Find the lost lantern.", "Quest: Clear the cellar.", "Sold a pelt."]);

                    foreach (string line in File.ReadAllLines("log.txt"))
                    {
                        if (line.StartsWith("Quest:"))
                        {
                            Console.WriteLine($"First quest: {line}");
                            break;
                        }
                    }
                    """,
                ExpectedOutput = """
                    First quest: Quest: Find the lost lantern.
                    Looked at 3 lines.
                    """,
                MustContain = ["File.ReadLines(", "break;"],
                MustNotContain = ["ReadAllLines", "Looked at 3"],
                Hint = "File.ReadLines fits in the same foreach. Add 1 to a counter at the top of each turn, before the check, so the quest's own line is counted.",
                Solution = """
                    File.WriteAllLines("log.txt", ["Rested at the inn.", "Bought rope.", "Quest: Find the lost lantern.", "Quest: Clear the cellar.", "Sold a pelt."]);

                    int looked = 0;
                    foreach (string line in File.ReadLines("log.txt"))
                    {
                        looked++;
                        if (line.StartsWith("Quest:"))
                        {
                            Console.WriteLine($"First quest: {line}");
                            break;
                        }
                    }

                    Console.WriteLine($"Looked at {looked} lines.");
                    """,
            },
            new Exercise
            {
                Id = "4.7.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The longest rumour, from anywhere",
                Prompt = """
                    Write a method `string Longest(StreamReader reader)` that reads every line with ReadLine and gives back the longest one (an empty string if there are none).

                    Save these rumours to `rumours.txt` with File.WriteAllLines: `The miller hides gold under the mill.`, `Wolves at the ford.` and `A dragon sleeps under the Hollow Barrow.` Read the file with a StreamReader in a using block and print its longest line. Then make a StreamReader over `new MemoryStream(Encoding.UTF8.GetBytes(...))`, holding `Wolves at the ford.\nThe ferryman is a liar.\nSnow by Friday.`, and print its longest line too:

                    ```text
                    In the file: A dragon sleeps under the Hollow Barrow.
                    In memory: The ferryman is a liar.
                    ```
                    """,
                ExpectedOutput = """
                    In the file: A dragon sleeps under the Hollow Barrow.
                    In memory: The ferryman is a liar.
                    """,
                MustContain = ["string Longest(StreamReader reader)", "new MemoryStream(", "ReadLine()"],
                MustNotContain = ["MaxBy", "ReadAllLines", "OrderBy"],
                Hint = "Start with longest as an empty string. In the ReadLine loop, keep a line when its Length is more than longest's. A StreamReader can be made over any stream, and it disposes that stream when it's disposed.",
                Solution = """
                    using System.Text;

                    File.WriteAllLines("rumours.txt", ["The miller hides gold under the mill.", "Wolves at the ford.", "A dragon sleeps under the Hollow Barrow."]);

                    using (StreamReader file = new StreamReader("rumours.txt"))
                    {
                        Console.WriteLine($"In the file: {Longest(file)}");
                    }

                    using StreamReader memory = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes("Wolves at the ford.\nThe ferryman is a liar.\nSnow by Friday.")));
                    Console.WriteLine($"In memory: {Longest(memory)}");

                    string Longest(StreamReader reader)
                    {
                        string longest = "";
                        string? line = reader.ReadLine();
                        while (line is not null)
                        {
                            if (line.Length > longest.Length)
                            {
                                longest = line;
                            }

                            line = reader.ReadLine();
                        }

                        return longest;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's guest book",
                Prompt = """
                    The Sleeping Stag keeps a guest book in `guests.txt`. Write:

                    - a method `void SignIn(string name)` that opens a StreamWriter with `append: true`, in a using declaration, and writes the name on a line of its own;
                    - a method `bool HasSigned(string name)` that walks `File.ReadLines("guests.txt")` with foreach and gives back true as soon as a line is the name, or false if none is.

                    Sign in Ayla, Bram and Cora, from `string[] arrivals = ["Ayla", "Bram", "Cora"];`. Then print the heading and the book, numbered, read with a StreamReader in a using block. Last, ask whether Dain and Bram have signed:

                    ```text
                    Guest book of the Sleeping Stag:
                    1. Ayla
                    2. Bram
                    3. Cora
                    Has Dain signed? False
                    Has Bram signed? True
                    ```
                    """,
                ExpectedOutput = """
                    Guest book of the Sleeping Stag:
                    1. Ayla
                    2. Bram
                    3. Cora
                    Has Dain signed? False
                    Has Bram signed? True
                    """,
                MustContain = ["void SignIn(string name)", "bool HasSigned(string name)", "append: true", "File.ReadLines(", "new StreamReader("],
                MustNotContain = ["1. Ayla", "AppendAll", "ReadAllLines"],
                Hint = "The first SignIn makes the file, because append: true makes a file that isn't there. HasSigned can return from inside the foreach: the loop's reader is disposed on the way out.",
                Solution = """
                    string[] arrivals = ["Ayla", "Bram", "Cora"];
                    foreach (string guest in arrivals)
                    {
                        SignIn(guest);
                    }

                    Console.WriteLine("Guest book of the Sleeping Stag:");
                    using (StreamReader reader = new StreamReader("guests.txt"))
                    {
                        int number = 1;
                        string? line = reader.ReadLine();
                        while (line is not null)
                        {
                            Console.WriteLine($"{number}. {line}");
                            number++;
                            line = reader.ReadLine();
                        }
                    }

                    Console.WriteLine($"Has Dain signed? {HasSigned("Dain")}");
                    Console.WriteLine($"Has Bram signed? {HasSigned("Bram")}");

                    void SignIn(string name)
                    {
                        using StreamWriter writer = new StreamWriter("guests.txt", append: true);
                        writer.WriteLine(name);
                    }

                    bool HasSigned(string name)
                    {
                        foreach (string entry in File.ReadLines("guests.txt"))
                        {
                            if (entry == name)
                            {
                                return true;
                            }
                        }

                        return false;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.7.8.d1",
                Prompt = """
                    This program writes a line of the inn's log into a MemoryStream and then looks at the bytes. It should print `Saved: Ayla rests at the inn.`, but it prints only `Saved:`, because the text never reaches the stream. Fix it so the writer is finished with before the bytes are read:

                    ```text
                    Saved: Ayla rests at the inn.
                    ```
                    """,
                BrokenCode = """
                    using System.Text;

                    MemoryStream memory = new MemoryStream();
                    StreamWriter writer = new StreamWriter(memory);
                    writer.Write("Ayla rests at the inn.");

                    byte[] saved = memory.ToArray();
                    Console.WriteLine($"Saved: {Encoding.UTF8.GetString(saved)}");
                    """,
                ExpectedOutput = "Saved: Ayla rests at the inn.",
                Hint = "Where is the text after Write? Put the writer in a using block, and read the bytes after the block ends. ToArray still works after the MemoryStream is closed.",
                Solution = """
                    using System.Text;

                    MemoryStream memory = new MemoryStream();
                    using (StreamWriter writer = new StreamWriter(memory))
                    {
                        writer.Write("Ayla rests at the inn.");
                    }

                    byte[] saved = memory.ToArray();
                    Console.WriteLine($"Saved: {Encoding.UTF8.GetString(saved)}");
                    """,
            },
            new DebugDrill
            {
                Id = "4.7.8.d2",
                Prompt = """
                    This program should print all four days of the journal, but it prints only Day 2 and Day 4. Find out why, and fix it:

                    ```text
                    Day 1: Left the village.
                    Day 2: Crossed the Ashen Ford.
                    Day 3: Camped below Grey Tor.
                    Day 4: Reached Mirefen.
                    ```
                    """,
                BrokenCode = """
                    using (StreamWriter writer = new StreamWriter("journal.txt"))
                    {
                        writer.WriteLine("Day 1: Left the village.");
                        writer.WriteLine("Day 2: Crossed the Ashen Ford.");
                        writer.WriteLine("Day 3: Camped below Grey Tor.");
                        writer.WriteLine("Day 4: Reached Mirefen.");
                    }

                    using StreamReader reader = new StreamReader("journal.txt");
                    string? line = reader.ReadLine();
                    while (line is not null)
                    {
                        Console.WriteLine(reader.ReadLine());
                        line = reader.ReadLine();
                    }
                    """,
                ExpectedOutput = """
                    Day 1: Left the village.
                    Day 2: Crossed the Ashen Ford.
                    Day 3: Camped below Grey Tor.
                    Day 4: Reached Mirefen.
                    """,
                Hint = "Count the ReadLine calls in each turn of the loop. Every one of them moves on a line. Which line has already been read when the loop prints?",
                Solution = """
                    using (StreamWriter writer = new StreamWriter("journal.txt"))
                    {
                        writer.WriteLine("Day 1: Left the village.");
                        writer.WriteLine("Day 2: Crossed the Ashen Ford.");
                        writer.WriteLine("Day 3: Camped below Grey Tor.");
                        writer.WriteLine("Day 4: Reached Mirefen.");
                    }

                    using StreamReader reader = new StreamReader("journal.txt");
                    string? line = reader.ReadLine();
                    while (line is not null)
                    {
                        Console.WriteLine(line);
                        line = reader.ReadLine();
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to flush a StreamWriter?",
                null,
                ["To write out at once the text waiting in its buffer, instead of waiting for the buffer to fill or the writer to close", "To empty the file it writes to", "To close the writer for good", "To throw away the text in its buffer"],
                0,
                "A writer keeps text in its buffer and sends it on in big pieces. Flushing sends whatever is waiting now. Dispose flushes too."),
            new QuizQuestion(
                "What does ReadLine give back when there are no lines left?",
                null,
                ["null", "An empty string", "-1", "It throws an exception"],
                0,
                "ReadLine's type is string?, and null means the end. An empty string is a real line that happens to be blank."),
            new QuizQuestion(
                "A program writes its journal with a StreamWriter but never disposes it. What can go wrong?",
                null,
                ["The last lines stay in the writer's buffer and never reach the file", "Nothing: the file is written as each line is", "The file is written twice", "The compiler refuses the program"],
                0,
                "Text waits in the buffer until it's flushed. Without Dispose or Flush, whatever is waiting when the program ends is lost."),
            new QuizQuestion(
                "How do you add lines after what's already in a file, with a StreamWriter?",
                null,
                ["new StreamWriter(path, append: true)", "new StreamWriter(path)", "new StreamReader(path)", "writer.AutoFlush = true"],
                0,
                "Without append: true, a StreamWriter empties the file before it writes. AutoFlush only changes when text is sent on, not where it goes."),
            new QuizQuestion(
                "How does File.ReadLines differ from File.ReadAllLines?",
                null,
                ["ReadLines reads a line each time the foreach asks for one; ReadAllLines reads every line before you get any", "ReadLines leaves out the line breaks and ReadAllLines keeps them", "ReadLines can only read files written with a StreamWriter", "There's no difference"],
                0,
                "ReadLines is a StreamReader and a ReadLine loop, so it reads as the loop goes, and a break stops the reading. ReadAllLines gives back a whole array."),
        ],
        RecapCards =
        [
            new RecapCard("4.7.8.c1", "What does it mean to flush?", "To write out at once the data waiting in a buffer, instead of when the buffer fills or the stream closes. Flush, AutoFlush and Dispose all do it."),
            new RecapCard("4.7.8.c2", "How do you read a text file a line at a time?", "Make a StreamReader, read one line before a while loop, and loop while the line isn't null, reading the next as the last thing in each turn."),
            new RecapCard("4.7.8.c3", "Why does a StreamWriter belong in a using?", "Dispose flushes the text still in its buffer and closes the file. Without it, the last lines can be lost."),
            new RecapCard("4.7.8.c4", "How do you add to the end of a file with a StreamWriter?", "new StreamWriter(path, append: true). Without append: true, the file is emptied first."),
            new RecapCard("4.7.8.c5", "When would you use File.ReadLines instead of File.ReadAllLines?", "For a big file, or when you may stop early: it reads a line at a time as the foreach asks, and break stops the reading."),
        ],
    };

    private static LessonContent BinaryFiles() => new()
    {
        LessonId = "4.7.9",
        Concept = """
            Every file so far has held text: lines a person could open and read. Underneath, a file is only bytes, numbers from 0 to 255 (lesson 1.11.8), and text is just one way of using them. A **binary file** is a file of raw bytes rather than text, which only a program that knows its layout can read.

            **Why you'd want it.** A save kept as text, such as `Ayla|5|120`, has to be split and parsed when it's loaded, and one stray character breaks the parse. A binary save holds the level as the int itself: four bytes, read straight back. It's smaller, quicker to load, and a double comes back with every digit it had. It suits Emberfall's maps, with thousands of tiles, and anything else the player never needs to read.

            Think of a merchant's ledger in his own shorthand: no labels, just figures in a fixed order, the customer, then sacks of grain, then silver owed. It takes half the pages, but only someone who knows the order can read it, and reading it in the wrong order gives nonsense without any warning.

            **The smallest program:**

            ```
            using (BinaryWriter writer = new BinaryWriter(File.Create("hero.sav")))
            {
                writer.Write("Ayla");
                writer.Write(5);
                writer.Write(120);
            }

            using (BinaryReader reader = new BinaryReader(File.OpenRead("hero.sav")))
            {
                string name = reader.ReadString();
                int level = reader.ReadInt32();
                int gold = reader.ReadInt32();
                Console.WriteLine($"{name}, level {level}, {gold} gold");
            }

            Console.WriteLine($"{File.ReadAllBytes("hero.sav").Length} bytes");
            ```

            ```text
            Ayla, level 5, 120 gold
            13 bytes
            ```

            **Piece by piece:**

            - `new BinaryWriter(...)` wraps a stream, as a StreamWriter does (lesson 4.7.8), but writes values as bytes instead of text. It takes a stream, not a path, so the file comes from File.Create (lesson 4.7.7).
            - `Write` has a version for each type, and the value's type picks which: a string, an int, a bool or a double.
            - `new BinaryReader(...)` wraps a stream to read from. Each Read method reads one value of its type: ReadString, ReadInt32, ReadBoolean and ReadDouble. Int32 is .NET's own name for int, a whole number in 32 bits.
            - The using blocks dispose the writer and the reader, and each one disposes its stream, so the file is closed before it's opened again.
            - `File.ReadAllBytes(path)` reads a whole file into a byte[], and `File.WriteAllBytes(path, bytes)` writes one. They're the bytes' versions of ReadAllText and WriteAllText.

            **What each value takes:**

            - An int: 4 bytes. A double: 8 bytes. A bool: 1 byte, 1 for true and 0 for false.
            - A string: first a length prefix, the number of bytes its text takes (one byte, for text under 128 bytes), then the text in UTF-8. "Ayla" is 1 + 4 = 5 bytes.
            - So this save is 5 + 4 + 4 = 13 bytes, every time, on every device.

            **Only the order says what's what.** The file holds no names and no types: just 13 bytes. Read an int where a string was written, and you get a strange number with no error at all. A BinaryReader must read the same types, in the same order, as the writer wrote them.

            **Files that aren't yours.** Start a save with a **file signature**: a few fixed bytes at the start of a file that say what kind of file it is, so a program can refuse files that aren't its own. Write `"EMBR"` first, then a version number, then the save itself. The loader reads those two first, and refuses anything else. When version 2 adds gold to the save, the version number tells the loader which layout it's reading.

            **Running out.** Reading past the end of the file throws an EndOfStreamException, which is derived from IOException (lesson 4.7.6). A save that was cut short can cause it, and so can a file that isn't a save at all, so a loader catches it.

            **The rules:**

            1. Write with a BinaryWriter and read with a BinaryReader, each made from a stream and disposed with using.
            2. Read the same types in the same order as they were written.
            3. Start every file with a signature and a version number, and check both before reading anything else.
            4. Catch EndOfStreamException where you load: a short file is a broken file, not a bug in your code.

            **Common mistakes:**

            - `new BinaryWriter("hero.sav")`: it takes a stream, not a path, so it's **CS1503**, Argument 1: cannot convert from 'string' to 'System.IO.Stream'.
            - `reader.ReadInt()`: there's no such method, so it's **CS1061**. It's ReadInt32.
            - Reading in a different order from the writing. There's no error, just wrong values.
            - Writing a long where an int will be read. Write picks by the value's type, so a long writes 8 bytes, and ReadInt32 reads only half of them.
            - Reading the file before the writer is disposed. The bytes may still be waiting in the stream's buffer.
            """,
        UnderTheHood = """
            **Lowest byte first.** An int's four bytes could be stored in either order. BinaryWriter always writes the lowest byte first, which is called little-endian, on every device, so a save written on a phone loads on a PC. 120 fits in the first byte, so it's stored as 120 0 0 0. 300 is 256 + 44, so it's 44 1 0 0.

            **The length prefix.** The prefix counts bytes, not chars. "Zoë" is 3 chars but 4 bytes in UTF-8 (lesson 1.11.8), so its prefix is 4. Each byte of a prefix holds 7 bits of the length, and its eighth bit says whether another byte follows, which is why text of 128 bytes or more needs a longer prefix.

            **Exact numbers.** A double is written as the 8 bytes that make it up, so it comes back with every digit. Written as text, it's only as exact as the digits you wrote.

            **No byte order mark.** BinaryWriter never writes one: the first byte in the file is the first byte you wrote.

            **Why not always binary?** A binary file has no names in it, so a person can't read it or fix it, and changing the layout breaks every old file unless the version number says which layout it is. Unit 4.8 saves objects as JSON, readable text with the names in it, which is what Emberfall's saves will use.
            """,
        Words =
        [
            new GlossaryWord("file signature", "A few fixed bytes at the start of a file that say what kind of file it is, so a program can refuse files that aren't its own."),
        ],
        Examples =
        [
            new WorkedExample(
                "A hero in 13 bytes",
                """
                using (BinaryWriter writer = new BinaryWriter(File.Create("hero.sav")))
                {
                    writer.Write("Ayla");
                    writer.Write(5);
                    writer.Write(120);
                }

                using (BinaryReader reader = new BinaryReader(File.OpenRead("hero.sav")))
                {
                    string name = reader.ReadString();
                    int level = reader.ReadInt32();
                    int gold = reader.ReadInt32();
                    Console.WriteLine($"{name}, level {level}, {gold} gold");
                }

                byte[] bytes = File.ReadAllBytes("hero.sav");
                Console.WriteLine($"{bytes.Length} bytes: {string.Join(" ", bytes)}");
                """,
                """
                This prints:

                ```text
                Ayla, level 5, 120 gold
                13 bytes: 4 65 121 108 97 5 0 0 0 120 0 0 0
                ```

                The first using block writes three values, and closes the file at its closing brace. The second reads them back with the Read method for each type, in the same order.

                The last line shows every byte in the file. 4 is the length prefix for "Ayla", and 65 121 108 97 are A, y, l and a in UTF-8, the same as in ASCII (lesson 1.11.7). Then 5 0 0 0 is the level, lowest byte first, and 120 0 0 0 is the gold. Nothing in the file says "level" or "gold": only the order does.

                **Try this:** change the gold to 300, and work out the last four bytes before you run it.
                """),
            new WorkedExample(
                "A save that checks its signature",
                """
                WriteSave("ayla.sav", "Ayla", 5);
                File.WriteAllText("notes.sav", "Remember the ferry fare.");

                string[] files = ["ayla.sav", "notes.sav"];
                foreach (string path in files)
                {
                    if (TryLoad(path, out string name, out int level))
                    {
                        Console.WriteLine($"{path}: {name}, level {level}");
                    }
                    else
                    {
                        Console.WriteLine($"{path}: not an Emberfall save");
                    }
                }

                void WriteSave(string path, string name, int level)
                {
                    using BinaryWriter writer = new BinaryWriter(File.Create(path));
                    writer.Write("EMBR");
                    writer.Write(1);
                    writer.Write(name);
                    writer.Write(level);
                }

                bool TryLoad(string path, out string name, out int level)
                {
                    name = "";
                    level = 0;
                    try
                    {
                        using BinaryReader reader = new BinaryReader(File.OpenRead(path));
                        if (reader.ReadString() != "EMBR" || reader.ReadInt32() != 1)
                        {
                            return false;
                        }

                        name = reader.ReadString();
                        level = reader.ReadInt32();
                        return true;
                    }
                    catch (EndOfStreamException)
                    {
                        return false;
                    }
                }
                """,
                """
                This prints:

                ```text
                ayla.sav: Ayla, level 5
                notes.sav: not an Emberfall save
                ```

                WriteSave puts the signature and the version 1 in front of the save. TryLoad is the Try pattern (lesson 4.2.5): it reads the signature and the version first, and only reads the name and level when both are right.

                notes.sav is text. ReadString takes its first byte, R, which is 82, as a length prefix, and tries to read 82 bytes of text. Only 23 are left after it, so it throws an EndOfStreamException, and TryLoad gives back false. A file that's long enough would give a string that isn't "EMBR", and be refused by the check instead. Either way, nothing crashes.

                **Try this:** write a third file from another game, with a BinaryWriter that writes "ORCS" and then 1, and add it to the array. The signature check refuses it, with no exception at all.
                """),
            new WorkedExample(
                "A map in bytes",
                """
                byte[] tiles =
                [
                    0, 0, 1, 1,
                    0, 2, 1, 0,
                    2, 2, 0, 0,
                ];
                File.WriteAllBytes("mirefen.map", tiles);

                byte[] loaded = File.ReadAllBytes("mirefen.map");
                int width = 4;
                for (int row = 0; row < loaded.Length / width; row++)
                {
                    string line = "";
                    for (int column = 0; column < width; column++)
                    {
                        line += Tile(loaded[row * width + column]);
                    }

                    Console.WriteLine(line);
                }

                char Tile(byte tile) => tile switch
                {
                    0 => '.',
                    1 => '~',
                    2 => 'T',
                    _ => '?',
                };
                """,
                """
                This prints:

                ```text
                ..~~
                .T~.
                TT..
                ```

                Each tile of the marsh is one byte: 0 for open ground, 1 for water and 2 for a tree. File.WriteAllBytes writes the 12 bytes as they are, with no BinaryWriter needed, and File.ReadAllBytes gives them back.

                The file doesn't say that the map is 4 tiles wide. The program has to know, which is exactly what makes it a binary file: the bytes only mean something to a program that knows the layout.

                **Try this:** add a fourth row, `1, 1, 1, 1,`, a river across the bottom. The loop works out the number of rows from the file's length, so nothing else needs to change.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using (BinaryWriter writer = new BinaryWriter(File.Create("bram.sav")))
                {
                    writer.Write("Bram");
                    writer.Write(true);
                    writer.Write(30);
                }

                Console.WriteLine(File.ReadAllBytes("bram.sav").Length);
                """,
                "What number is printed?",
                ["10", "9", "13", "12"],
                0,
                "\"Bram\" takes a 1-byte length prefix and 4 bytes of text, true takes 1 byte, and the int 30 takes 4: 5 + 1 + 4 = 10."),
            new PredictQuestion(
                """
                using (BinaryWriter writer = new BinaryWriter(File.Create("gold.dat")))
                {
                    writer.Write(300);
                }

                Console.WriteLine(string.Join(" ", File.ReadAllBytes("gold.dat")));
                """,
                "What does this print?",
                ["44 1 0 0", "0 0 1 44", "300", "3 0 0"],
                0,
                "An int is 4 bytes, written lowest first. 300 is 256 + 44, so the lowest byte is 44, the next is 1, and the other two are 0."),
            new PredictQuestion(
                """
                byte[] bytes = [1];
                File.WriteAllBytes("short.dat", bytes);

                try
                {
                    using BinaryReader reader = new BinaryReader(File.OpenRead("short.dat"));
                    Console.WriteLine(reader.ReadInt32());
                }
                catch (EndOfStreamException)
                {
                    Console.WriteLine("Too short.");
                }
                """,
                "What does this print?",
                ["Too short.", "1", "0", "Nothing: the program crashes with an IOException"],
                0,
                "ReadInt32 needs 4 bytes, and the file has only 1, so it throws an EndOfStreamException, which the catch block handles."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.7.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Cora in bytes",
                Prompt = """
                    Write a program that writes Cora's save to `cora.sav` with a BinaryWriter: her name `Cora`, her level 3 and her 60 gold, in that order. Then read the three values back with a BinaryReader and print them. Last, print the file's size, using File.ReadAllBytes:

                    ```text
                    Cora, level 3, 60 gold
                    13 bytes
                    ```
                    """,
                ExpectedOutput = """
                    Cora, level 3, 60 gold
                    13 bytes
                    """,
                MustContain = ["new BinaryWriter(", "new BinaryReader(", "ReadInt32()", "File.ReadAllBytes("],
                MustNotContain = ["60 gold", "13"],
                Hint = "Copy the shape of the first example: one using block to write, one to read, in the same order. The size is the Length of the byte[] that File.ReadAllBytes gives back.",
                Solution = """
                    using (BinaryWriter writer = new BinaryWriter(File.Create("cora.sav")))
                    {
                        writer.Write("Cora");
                        writer.Write(3);
                        writer.Write(60);
                    }

                    using (BinaryReader reader = new BinaryReader(File.OpenRead("cora.sav")))
                    {
                        string name = reader.ReadString();
                        int level = reader.ReadInt32();
                        int gold = reader.ReadInt32();
                        Console.WriteLine($"{name}, level {level}, {gold} gold");
                    }

                    Console.WriteLine($"{File.ReadAllBytes("cora.sav").Length} bytes");
                    """,
            },
            new Exercise
            {
                Id = "4.7.9.e2",
                Tier = ExerciseTier.Core,
                Title = "The ferry pass",
                Prompt = """
                    Bram's save holds his name and level. Add two more values after the level: `true`, because he has the ferry pass, and his health, `0.5`, as a double. Read them back with ReadBoolean and ReadDouble, and print a second line, so the program prints:

                    ```text
                    Bram, level 4
                    Ferry pass: True, health 0.5
                    ```
                    """,
                StarterCode = """
                    using (BinaryWriter writer = new BinaryWriter(File.Create("bram.sav")))
                    {
                        writer.Write("Bram");
                        writer.Write(4);
                    }

                    using (BinaryReader reader = new BinaryReader(File.OpenRead("bram.sav")))
                    {
                        string name = reader.ReadString();
                        int level = reader.ReadInt32();
                        Console.WriteLine($"{name}, level {level}");
                    }
                    """,
                ExpectedOutput = """
                    Bram, level 4
                    Ferry pass: True, health 0.5
                    """,
                MustContain = ["ReadBoolean()", "ReadDouble()"],
                MustNotContain = ["True", "health 0.5"],
                Hint = "Write the bool and the double after the level, and read them in the same order, after ReadInt32.",
                Solution = """
                    using (BinaryWriter writer = new BinaryWriter(File.Create("bram.sav")))
                    {
                        writer.Write("Bram");
                        writer.Write(4);
                        writer.Write(true);
                        writer.Write(0.5);
                    }

                    using (BinaryReader reader = new BinaryReader(File.OpenRead("bram.sav")))
                    {
                        string name = reader.ReadString();
                        int level = reader.ReadInt32();
                        bool hasFerryPass = reader.ReadBoolean();
                        double health = reader.ReadDouble();
                        Console.WriteLine($"{name}, level {level}");
                        Console.WriteLine($"Ferry pass: {hasFerryPass}, health {health}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Count the bytes",
                Prompt = """
                    Write a program that writes the int `300` and then `true` to `test.dat` with a BinaryWriter. Then read the whole file with File.ReadAllBytes, and print its bytes with `string.Join(" ", ...)`, then how many there are:

                    ```text
                    44 1 0 0 1
                    5 bytes
                    ```
                    """,
                ExpectedOutput = """
                    44 1 0 0 1
                    5 bytes
                    """,
                MustContain = ["writer.Write(300);", "string.Join(\" \", "],
                MustNotContain = ["44", "5 bytes"],
                Hint = "Close the writer with a using block before reading. The int takes 4 bytes, lowest first, and the bool takes 1.",
                Solution = """
                    using (BinaryWriter writer = new BinaryWriter(File.Create("test.dat")))
                    {
                        writer.Write(300);
                        writer.Write(true);
                    }

                    byte[] bytes = File.ReadAllBytes("test.dat");
                    Console.WriteLine(string.Join(" ", bytes));
                    Console.WriteLine($"{bytes.Length} bytes");
                    """,
            },
            new Exercise
            {
                Id = "4.7.9.e4",
                Tier = ExerciseTier.Core,
                Title = "A row of tiles",
                Prompt = """
                    Write a program that keeps a row of the map as bytes, `byte[] row = [2, 0, 0, 1, 2];`, and writes it to `row.dat` with File.WriteAllBytes. Read it back with File.ReadAllBytes, and print the tiles on one line, 0 as `.`, 1 as `~` and 2 as `T`, then the number of tiles:

                    ```text
                    T..~T
                    5 tiles
                    ```
                    """,
                ExpectedOutput = """
                    T..~T
                    5 tiles
                    """,
                MustContain = ["File.WriteAllBytes(", "File.ReadAllBytes("],
                MustNotContain = ["T..~T"],
                Hint = "Walk through the loaded bytes with foreach, and turn each one into a char with a switch expression, adding it to a string.",
                Solution = """
                    byte[] row = [2, 0, 0, 1, 2];
                    File.WriteAllBytes("row.dat", row);

                    byte[] loaded = File.ReadAllBytes("row.dat");
                    string line = "";
                    foreach (byte tile in loaded)
                    {
                        line += Tile(tile);
                    }

                    Console.WriteLine(line);
                    Console.WriteLine($"{loaded.Length} tiles");

                    char Tile(byte tile) => tile switch
                    {
                        0 => '.',
                        1 => '~',
                        2 => 'T',
                        _ => '?',
                    };
                    """,
            },
            new Exercise
            {
                Id = "4.7.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a save with a signature",
                Prompt = """
                    Without looking back, write a program with two methods:

                    - `void WriteSave(string path, string name, int level)`, which writes the signature `"EMBR"`, the version `1`, the name and the level with a BinaryWriter;
                    - `bool TryLoad(string path, out string name, out int level)`, which reads the signature and version first and gives back false if either is wrong, or if an EndOfStreamException is thrown.

                    Write Wren's save, level 8, to `wren.sav`. Write a text file, `notes.sav`, holding `Buy rope at Ashen Ford.` with File.WriteAllText. Then try to load each and print:

                    ```text
                    wren.sav: Wren, level 8
                    notes.sav: not an Emberfall save
                    ```
                    """,
                ExpectedOutput = """
                    wren.sav: Wren, level 8
                    notes.sav: not an Emberfall save
                    """,
                MustContain = ["\"EMBR\"", "catch (EndOfStreamException)", "out string name"],
                MustNotContain = ["Wren, level 8"],
                Hint = "Give the out parameters a value first, so every path through TryLoad has set them. Read the signature and version inside the try block, and return false straight away if either is wrong.",
                Solution = """
                    WriteSave("wren.sav", "Wren", 8);
                    File.WriteAllText("notes.sav", "Buy rope at Ashen Ford.");

                    string[] files = ["wren.sav", "notes.sav"];
                    foreach (string path in files)
                    {
                        if (TryLoad(path, out string name, out int level))
                        {
                            Console.WriteLine($"{path}: {name}, level {level}");
                        }
                        else
                        {
                            Console.WriteLine($"{path}: not an Emberfall save");
                        }
                    }

                    void WriteSave(string path, string name, int level)
                    {
                        using BinaryWriter writer = new BinaryWriter(File.Create(path));
                        writer.Write("EMBR");
                        writer.Write(1);
                        writer.Write(name);
                        writer.Write(level);
                    }

                    bool TryLoad(string path, out string name, out int level)
                    {
                        name = "";
                        level = 0;
                        try
                        {
                            using BinaryReader reader = new BinaryReader(File.OpenRead(path));
                            if (reader.ReadString() != "EMBR" || reader.ReadInt32() != 1)
                            {
                                return false;
                            }

                            name = reader.ReadString();
                            level = reader.ReadInt32();
                            return true;
                        }
                        catch (EndOfStreamException)
                        {
                            return false;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Version 2 adds gold",
                Prompt = """
                    Emberfall's first saves were version 1, with a name and a level. Version 2 added the gold, after the level. Load reads gold from every save, so the old save throws an EndOfStreamException: there's no gold in it to read. Change Load so it reads the gold only from a version 2 save, and gives 0 gold for version 1. The program should print:

                    ```text
                    old.sav: Ayla, level 5, 0 gold
                    new.sav: Bram, level 4, 75 gold
                    ```
                    """,
                StarterCode = """
                    WriteVersion1("old.sav", "Ayla", 5);
                    WriteVersion2("new.sav", "Bram", 4, 75);

                    Console.WriteLine($"old.sav: {Load("old.sav")}");
                    Console.WriteLine($"new.sav: {Load("new.sav")}");

                    void WriteVersion1(string path, string name, int level)
                    {
                        using BinaryWriter writer = new BinaryWriter(File.Create(path));
                        writer.Write("EMBR");
                        writer.Write(1);
                        writer.Write(name);
                        writer.Write(level);
                    }

                    void WriteVersion2(string path, string name, int level, int gold)
                    {
                        using BinaryWriter writer = new BinaryWriter(File.Create(path));
                        writer.Write("EMBR");
                        writer.Write(2);
                        writer.Write(name);
                        writer.Write(level);
                        writer.Write(gold);
                    }

                    string Load(string path)
                    {
                        using BinaryReader reader = new BinaryReader(File.OpenRead(path));
                        if (reader.ReadString() != "EMBR")
                        {
                            return "not an Emberfall save";
                        }

                        int version = reader.ReadInt32();
                        string name = reader.ReadString();
                        int level = reader.ReadInt32();
                        int gold = reader.ReadInt32();
                        return $"{name}, level {level}, {gold} gold";
                    }
                    """,
                ExpectedOutput = """
                    old.sav: Ayla, level 5, 0 gold
                    new.sav: Bram, level 4, 75 gold
                    """,
                MustNotContain = ["0 gold", "75 gold"],
                Hint = "The version is read before anything else, so Load already knows which layout it has. Read the gold only when the version is 2 or more.",
                Solution = """
                    WriteVersion1("old.sav", "Ayla", 5);
                    WriteVersion2("new.sav", "Bram", 4, 75);

                    Console.WriteLine($"old.sav: {Load("old.sav")}");
                    Console.WriteLine($"new.sav: {Load("new.sav")}");

                    void WriteVersion1(string path, string name, int level)
                    {
                        using BinaryWriter writer = new BinaryWriter(File.Create(path));
                        writer.Write("EMBR");
                        writer.Write(1);
                        writer.Write(name);
                        writer.Write(level);
                    }

                    void WriteVersion2(string path, string name, int level, int gold)
                    {
                        using BinaryWriter writer = new BinaryWriter(File.Create(path));
                        writer.Write("EMBR");
                        writer.Write(2);
                        writer.Write(name);
                        writer.Write(level);
                        writer.Write(gold);
                    }

                    string Load(string path)
                    {
                        using BinaryReader reader = new BinaryReader(File.OpenRead(path));
                        if (reader.ReadString() != "EMBR")
                        {
                            return "not an Emberfall save";
                        }

                        int version = reader.ReadInt32();
                        string name = reader.ReadString();
                        int level = reader.ReadInt32();
                        int gold = version >= 2 ? reader.ReadInt32() : 0;
                        return $"{name}, level {level}, {gold} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A party in one file",
                Prompt = """
                    Write a record `Hero(string Name, int Level)` with two methods:

                    - `public void WriteTo(BinaryWriter writer)`, which writes the name and then the level;
                    - `public static Hero ReadFrom(BinaryReader reader)`, which reads them back and makes a Hero.

                    Keep a party of Ayla (level 5), Bram (level 4) and Cora (level 3) in a `List<Hero>`. Write it to `party.sav`: first the number of heroes, with `writer.Write(party.Count);`, then each hero. Read the file back into a new list, and print:

                    ```text
                    3 heroes
                    Ayla, level 5
                    Bram, level 4
                    Cora, level 3
                    ```
                    """,
                ExpectedOutput = """
                    3 heroes
                    Ayla, level 5
                    Bram, level 4
                    Cora, level 3
                    """,
                MustContain = ["public void WriteTo(BinaryWriter writer)", "public static Hero ReadFrom(BinaryReader reader)", "writer.Write(party.Count);"],
                MustNotContain = ["3 heroes"],
                Hint = "The count goes first, so the reader knows how many heroes to read: read it with ReadInt32, then call Hero.ReadFrom that many times in a for loop.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 5), new Hero("Bram", 4), new Hero("Cora", 3)];

                    using (BinaryWriter writer = new BinaryWriter(File.Create("party.sav")))
                    {
                        writer.Write(party.Count);
                        foreach (Hero hero in party)
                        {
                            hero.WriteTo(writer);
                        }
                    }

                    List<Hero> loaded = [];
                    using (BinaryReader reader = new BinaryReader(File.OpenRead("party.sav")))
                    {
                        int count = reader.ReadInt32();
                        for (int i = 0; i < count; i++)
                        {
                            loaded.Add(Hero.ReadFrom(reader));
                        }
                    }

                    Console.WriteLine($"{loaded.Count} heroes");
                    foreach (Hero hero in loaded)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}");
                    }

                    record Hero(string Name, int Level)
                    {
                        public void WriteTo(BinaryWriter writer)
                        {
                            writer.Write(Name);
                            writer.Write(Level);
                        }

                        public static Hero ReadFrom(BinaryReader reader)
                        {
                            string name = reader.ReadString();
                            int level = reader.ReadInt32();
                            return new Hero(name, level);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Four save slots",
                Prompt = """
                    The load screen shows four slots, and each can be in a different state. Write `WriteSave(string path, string name, int level)` as in the last exercises, with the signature `"EMBR"` and version `1`. Then set the scene:

                    - `slot1.sav`: Ayla's save, level 5.
                    - `slot2.sav`: nothing at all.
                    - `slot3.sav`: a file from another game, written with a BinaryWriter: the string `"ORCS"`, then the int `2`.
                    - `slot4.sav`: slot1's bytes without the last two, as if the save was cut short: read them with File.ReadAllBytes and write `bytes[..^2]` with File.WriteAllBytes.

                    Write `string Describe(string slot)`, which loads `SLOT.sav` and gives back `SLOT: NAME, level LEVEL`, or `SLOT: no save here` for a FileNotFoundException, `SLOT: not an Emberfall save` for a wrong signature or version, or `SLOT: damaged` for an EndOfStreamException. Describe the four slots in order:

                    ```text
                    slot1: Ayla, level 5
                    slot2: no save here
                    slot3: not an Emberfall save
                    slot4: damaged
                    ```
                    """,
                ExpectedOutput = """
                    slot1: Ayla, level 5
                    slot2: no save here
                    slot3: not an Emberfall save
                    slot4: damaged
                    """,
                MustContain = ["catch (FileNotFoundException)", "catch (EndOfStreamException)", "[..^2]"],
                MustNotContain = ["slot4: damaged", "slot2: no save"],
                Hint = "Open the file inside a try block with two catch blocks, one for each exception. Neither is derived from the other, so their order doesn't matter. slot3's signature reads as \"ORCS\", so the signature check refuses it.",
                Solution = """
                    WriteSave("slot1.sav", "Ayla", 5);

                    using (BinaryWriter writer = new BinaryWriter(File.Create("slot3.sav")))
                    {
                        writer.Write("ORCS");
                        writer.Write(2);
                    }

                    byte[] bytes = File.ReadAllBytes("slot1.sav");
                    File.WriteAllBytes("slot4.sav", bytes[..^2]);

                    string[] slots = ["slot1", "slot2", "slot3", "slot4"];
                    foreach (string slot in slots)
                    {
                        Console.WriteLine(Describe(slot));
                    }

                    void WriteSave(string path, string name, int level)
                    {
                        using BinaryWriter writer = new BinaryWriter(File.Create(path));
                        writer.Write("EMBR");
                        writer.Write(1);
                        writer.Write(name);
                        writer.Write(level);
                    }

                    string Describe(string slot)
                    {
                        try
                        {
                            using BinaryReader reader = new BinaryReader(File.OpenRead(slot + ".sav"));
                            if (reader.ReadString() != "EMBR" || reader.ReadInt32() != 1)
                            {
                                return $"{slot}: not an Emberfall save";
                            }

                            string name = reader.ReadString();
                            int level = reader.ReadInt32();
                            return $"{slot}: {name}, level {level}";
                        }
                        catch (FileNotFoundException)
                        {
                            return $"{slot}: no save here";
                        }
                        catch (EndOfStreamException)
                        {
                            return $"{slot}: damaged";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.7.9.d1",
                Prompt = """
                    This program should print `Wren, level 6, 90 gold`, but it prints `Wren, level 90, 6 gold`. Nothing crashes and there's no error. Find out why, and fix the reading so it prints:

                    ```text
                    Wren, level 6, 90 gold
                    ```
                    """,
                BrokenCode = """
                    using (BinaryWriter writer = new BinaryWriter(File.Create("wren.sav")))
                    {
                        writer.Write("Wren");
                        writer.Write(6);
                        writer.Write(90);
                    }

                    using (BinaryReader reader = new BinaryReader(File.OpenRead("wren.sav")))
                    {
                        string name = reader.ReadString();
                        int gold = reader.ReadInt32();
                        int level = reader.ReadInt32();
                        Console.WriteLine($"{name}, level {level}, {gold} gold");
                    }
                    """,
                ExpectedOutput = "Wren, level 6, 90 gold",
                Hint = "The file holds no names, only bytes in order. Compare the order of the Write calls with the order of the Read calls.",
                Solution = """
                    using (BinaryWriter writer = new BinaryWriter(File.Create("wren.sav")))
                    {
                        writer.Write("Wren");
                        writer.Write(6);
                        writer.Write(90);
                    }

                    using (BinaryReader reader = new BinaryReader(File.OpenRead("wren.sav")))
                    {
                        string name = reader.ReadString();
                        int level = reader.ReadInt32();
                        int gold = reader.ReadInt32();
                        Console.WriteLine($"{name}, level {level}, {gold} gold");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a binary file?",
                null,
                ["A file of raw bytes rather than text, which only a program that knows its layout can read", "A file that holds only the digits 0 and 1", "A text file with two lines", "A file that has been damaged"],
                0,
                "Every file is bytes underneath. A binary file's bytes aren't text, so you need to know the layout, what comes in what order, to make sense of them."),
            new QuizQuestion(
                "A save was written as a string, then an int, then a bool. How must it be read?",
                null,
                ["ReadString, then ReadInt32, then ReadBoolean", "In any order, because BinaryReader finds each value by its type", "ReadBoolean, then ReadInt32, then ReadString", "With ReadAllText, then Split"],
                0,
                "The file holds no names or types, only bytes. The reader must read the same types in the same order as the writer wrote them."),
            new QuizQuestion(
                "How many bytes does this write?",
                "int level = 7;\nwriter.Write(level);",
                ["4", "1", "8", "2"],
                0,
                "Write picks its version by the value's type. An int is always 4 bytes, however small the number is."),
            new QuizQuestion(
                "Why start a save with a file signature and a version number?",
                null,
                ["So the loader can refuse files that aren't its saves, and know which layout a save uses", "So the file opens faster", "Because BinaryWriter needs them before it can write", "So the file can be read as text"],
                0,
                "The signature says what kind of file it is, and the version says which layout. Without them, a loader would read any file as a save and get nonsense."),
            new QuizQuestion(
                "Which line makes a BinaryWriter for hero.sav?",
                null,
                ["new BinaryWriter(File.Create(\"hero.sav\"))", "new BinaryWriter(\"hero.sav\")", "new BinaryWriter(File.ReadAllBytes(\"hero.sav\"))", "File.WriteAllBytes(\"hero.sav\", new BinaryWriter())"],
                0,
                "A BinaryWriter wraps a stream, so it needs one from File.Create. Handing it a path is error CS1503."),
            new QuizQuestion(
                "What happens when a BinaryReader reads past the end of the file?",
                null,
                ["It throws an EndOfStreamException, which is an IOException", "It gives back 0", "It starts again from the beginning", "It gives back null"],
                0,
                "There's nothing left to read, so it throws. A loader catches EndOfStreamException, because a file cut short is a broken file."),
        ],
        RecapCards =
        [
            new RecapCard("4.7.9.c1", "What is a binary file?", "A file of raw bytes rather than text, which only a program that knows its layout can read."),
            new RecapCard("4.7.9.c2", "How must a BinaryReader read a file?", "The same types, in the same order, as the BinaryWriter wrote them. The file holds no names."),
            new RecapCard("4.7.9.c3", "How many bytes do an int, a bool and a double take with BinaryWriter?", "An int 4, a bool 1 and a double 8, on every device."),
            new RecapCard("4.7.9.c4", "How does BinaryWriter write a string?", "A length prefix, the number of bytes in the text, then the text's bytes in UTF-8."),
            new RecapCard("4.7.9.c5", "What is a file signature for?", "A few fixed bytes at the start of a file that say what kind of file it is, so a loader can refuse files that aren't its own."),
        ],
    };

    private static LessonContent SavingSafelyWriteThenSwap() => new()
    {
        LessonId = "4.7.10",
        Concept = """
            Every save so far has been written straight over the old one. File.WriteAllText empties the file the moment it opens it, and so does a StreamWriter made with a path. That's fine until something stops the game half-way through: the battery dies, the game crashes, or an exception is thrown. Then the old save is already gone, and the new one is only half there. The player loses everything.

            The fix is an order of steps. Write the whole new save to a **temporary file**: a file a program writes for a short while, such as a new save before it's swapped in, and then removes or renames. Only when it's complete and closed, swap it into the save's place. At every moment there's a whole save on the disk: the old one until the swap, and the new one after it. From the game's side, saving is now **atomic**: done all at once or not at all, never half-way.

            **Why you'd want it.** Emberfall autosaves at every inn, every time you enter a zone, and before every boss. That's a lot of saves, and one day one of them will be cut off. With write-then-swap, that costs the player a few minutes of play, not the whole game.

            Think of the clerk who keeps the town's map in a frame by the gate. He doesn't scrape the old map clean and redraw it on the same sheet. He draws the new one on fresh parchment, and swaps it into the frame only when the ink is dry. Spill the ink half-way, and the old map is still there.

            **The smallest program:**

            ```
            File.WriteAllText("save.txt", "Ayla, level 5, 120 gold");

            File.WriteAllText("save.tmp", "Ayla, level 6, 180 gold");
            File.Move("save.tmp", "save.txt", overwrite: true);

            Console.WriteLine(File.ReadAllText("save.txt"));
            Console.WriteLine(File.Exists("save.tmp"));
            ```

            ```text
            Ayla, level 6, 180 gold
            False
            ```

            **Piece by piece:**

            - The first line stands for the old save, written in an earlier session.
            - The new save goes to save.tmp, next to it. If anything goes wrong while it's being written, save.txt hasn't been touched.
            - `File.Move(source, destination, overwrite: true)` moves a file. Here both are in the same folder, so the move gives save.tmp the name save.txt. `overwrite: true` lets it replace the save that's already there.
            - Afterwards there's no save.tmp: a move doesn't leave a copy behind.

            **Without overwrite.** `File.Move("save.tmp", "save.txt")` throws an IOException when save.txt already exists, which it does for every save after the first.

            **A backup too.** A **backup** is a spare copy of a file, kept so it can be put back if the original is lost or broken. `File.Copy(source, destination, overwrite: true)` copies a file, so copying save.txt to save.bak before the move keeps the old save. Or let one call do both:

            ```
            File.Replace("save.tmp", "save.txt", "save.bak");
            ```

            File.Replace puts save.tmp's contents in save.txt, keeps the old save.txt as save.bak, and removes save.tmp. Pass null in place of the backup's name if you don't want one. It needs save.txt to be there already, and throws a FileNotFoundException if it isn't, so the very first save uses File.Move. The files must be on the same drive.

            **What's promised, and what isn't.** Microsoft's documentation says File.Move with overwrite: true replaces the destination if it exists, and that a move from one drive to another is a copy followed by a delete. It doesn't promise that a move, or File.Replace, happens in a single step. So the safety comes from the order: the old save isn't touched until the new one is complete. The backup covers the rest: if the worst happens during the swap itself, there's still a whole save to go back to.

            **Starting up.** A save.tmp found when the game starts means a save was cut off before its swap. The old save is still whole, so delete the temporary file.

            **The rules:**

            1. Never write a save straight over the old one.
            2. Write the whole new save to a temporary file in the same folder, and close it.
            3. Then swap it in: File.Move with overwrite: true, or File.Replace with a backup.
            4. Keep a backup, and load it, with a calm word to the player, when the save is missing or broken.
            5. Delete a leftover temporary file when the game starts.

            **Common mistakes:**

            - File.Move without `overwrite: true`: an IOException on the second save.
            - File.Replace for the very first save: a FileNotFoundException, because there's nothing yet to replace.
            - `File.Replace("save.tmp", "save.txt")` with no backup's name doesn't compile. Pass null as the third name for no backup.
            - Swapping before the writer is disposed. The end of the new save may still be waiting in the writer's buffer, so what's swapped in is cut short. Write in a using block, and swap after it.
            - Copying the backup after the swap. Then the backup is the new save, not the old one.
            """,
        UnderTheHood = """
            **Two buffers.** Disposing a stream writes its buffer out to the operating system (lessons 4.7.7 and 4.7.8). But the operating system keeps a buffer of its own, and writes it to the disk a little later, when it suits it. A power cut in between can still lose the save. A FileStream's `Flush(true)` asks the operating system to write its buffers to the disk as well, and careful games call it on the temporary file before the swap:

            ```
            void WriteToDisk(string path, string text)
            {
                using FileStream file = File.Create(path);
                using StreamWriter writer = new StreamWriter(file);
                writer.Write(text);
                writer.Flush();
                file.Flush(true);
            }
            ```

            `writer.Flush()` moves the text from the writer into the file stream, and `file.Flush(true)` sends it on, through the operating system, to the disk.

            **Why the same folder.** A move between two drives is a copy followed by a delete, and the copy can be cut off half-way. In one folder, the temporary file and the save are always on the same drive, which File.Replace insists on anyway.

            **Not only games.** Writing a new file beside the old one and then swapping it in is how lots of programs save documents and settings. Unit 10.1 comes back to Emberfall's saves, with named saves and rotating autosaves.
            """,
        Words =
        [
            new GlossaryWord("temporary file", "A file a program writes for a short while, such as a new save before it's swapped in, and then removes or renames."),
            new GlossaryWord("backup", "A spare copy of a file, kept so it can be put back if the original is lost or broken."),
        ],
        Examples =
        [
            new WorkedExample(
                "Write, then swap",
                """
                SaveSafely("save.txt", "Ayla, level 5, 120 gold");
                SaveSafely("save.txt", "Ayla, level 6, 180 gold");

                Console.WriteLine(File.ReadAllText("save.txt"));
                Console.WriteLine($"Temporary file left behind: {File.Exists("save.tmp")}");

                void SaveSafely(string path, string text)
                {
                    string temporary = Path.ChangeExtension(path, ".tmp");
                    File.WriteAllText(temporary, text);
                    File.Move(temporary, path, overwrite: true);
                }
                """,
                """
                This prints:

                ```text
                Ayla, level 6, 180 gold
                Temporary file left behind: False
                ```

                SaveSafely works out the temporary file's name with Path.ChangeExtension (lesson 4.7.1), so save.txt's is save.tmp, in the same folder. It writes the whole new save there, and only then moves it over the save.

                The first call has no save.txt to replace, and File.Move with overwrite: true simply moves the file. The second replaces the old save. Neither leaves save.tmp behind.

                **Try this:** take out `overwrite: true` and run it. The first save still works, but the second throws an IOException, because save.txt is already there.
                """),
            new WorkedExample(
                "Cut off half-way",
                """
                string[] oldSave = ["Ayla", "level 5", "gold 120"];
                string[] newSave = ["Ayla", "level 6", "gold 180"];
                File.WriteAllLines("straight.txt", oldSave);
                File.WriteAllLines("swapped.txt", oldSave);

                Attempt(() => WriteStraight("straight.txt", newSave));
                Attempt(() => WriteThenSwap("swapped.txt", newSave));

                Console.WriteLine($"straight.txt: {string.Join(", ", File.ReadAllLines("straight.txt"))}");
                Console.WriteLine($"swapped.txt: {string.Join(", ", File.ReadAllLines("swapped.txt"))}");

                void Attempt(Action save)
                {
                    try
                    {
                        save();
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }

                void WriteStraight(string path, string[] lines)
                {
                    using StreamWriter writer = new StreamWriter(path);
                    WriteUntilTheBatteryDies(writer, lines);
                }

                void WriteThenSwap(string path, string[] lines)
                {
                    string temporary = Path.ChangeExtension(path, ".tmp");
                    using (StreamWriter writer = new StreamWriter(temporary))
                    {
                        WriteUntilTheBatteryDies(writer, lines);
                    }

                    File.Move(temporary, path, overwrite: true);
                }

                // Pretends the battery dies after two lines.
                void WriteUntilTheBatteryDies(StreamWriter writer, string[] lines)
                {
                    for (int i = 0; i < lines.Length; i++)
                    {
                        if (i == 2)
                        {
                            throw new InvalidOperationException("The battery dies.");
                        }

                        writer.WriteLine(lines[i]);
                    }
                }
                """,
                """
                This prints:

                ```text
                The battery dies.
                The battery dies.
                straight.txt: Ayla, level 6
                swapped.txt: Ayla, level 5, gold 120
                ```

                Both saves start as the same old save, and both are cut off after two lines of the new one. The exception stands for the battery dying.

                WriteStraight opens straight.txt itself, which empties it at once. When the exception is thrown, the using declaration disposes the writer, which writes out the two lines it has. The old save is gone, and what's left is half of the new one, with no gold at all.

                WriteThenSwap writes to swapped.tmp instead. The exception leaves its using block before File.Move is reached, so the swap never happens, and swapped.txt is the old save, whole. A half-written swapped.tmp is left behind, which the next start-up deletes.

                **Try this:** at the end, print whether swapped.tmp exists, then delete it with File.Delete, as the game would when it next starts.
                """),
            new WorkedExample(
                "A backup with File.Replace",
                """
                Save("save.txt", "Ayla, level 5, 120 gold");
                Save("save.txt", "Ayla, level 6, 180 gold");
                Save("save.txt", "Ayla, level 7, 260 gold");

                Console.WriteLine($"Save:   {File.ReadAllText("save.txt")}");
                Console.WriteLine($"Backup: {File.ReadAllText("save.bak")}");

                void Save(string path, string text)
                {
                    string temporary = Path.ChangeExtension(path, ".tmp");
                    string backup = Path.ChangeExtension(path, ".bak");
                    File.WriteAllText(temporary, text);
                    if (File.Exists(path))
                    {
                        File.Replace(temporary, path, backup);
                    }
                    else
                    {
                        File.Move(temporary, path);
                    }
                }
                """,
                """
                This prints:

                ```text
                Save:   Ayla, level 7, 260 gold
                Backup: Ayla, level 6, 180 gold
                ```

                The first save has nothing to replace, so it's a plain File.Move. After that, File.Replace does the swap: the new save goes into save.txt, the save it replaces becomes save.bak, and save.tmp is gone.

                Each Replace replaces the old backup too, so save.bak is always the save before the latest one: level 6, not level 5.

                **Try this:** call Replace for the first save as well, by deleting the if and the else. It throws a FileNotFoundException, because there's no save.txt yet.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                File.WriteAllText("save.txt", "level 5");
                File.WriteAllText("save.tmp", "level 6");

                try
                {
                    File.Move("save.tmp", "save.txt");
                    Console.WriteLine(File.ReadAllText("save.txt"));
                }
                catch (IOException)
                {
                    Console.WriteLine("Refused.");
                }
                """,
                "What does this print?",
                ["Refused.", "level 6", "level 5", "level 5level 6"],
                0,
                "save.txt already exists, and File.Move without overwrite: true won't replace it, so it throws an IOException."),
            new PredictQuestion(
                """
                File.WriteAllText("save.txt", "level 5");
                File.WriteAllText("save.tmp", "level 6");
                File.Replace("save.tmp", "save.txt", "save.bak");

                string save = File.ReadAllText("save.txt");
                string backup = File.ReadAllText("save.bak");
                Console.WriteLine($"{save} / {backup} / {File.Exists("save.tmp")}");
                """,
                "What does this print?",
                ["level 6 / level 5 / False", "level 5 / level 6 / False", "level 6 / level 5 / True", "level 6 / level 6 / False"],
                0,
                "Replace puts the new contents in save.txt, keeps the old save.txt as save.bak, and removes save.tmp."),
            new PredictQuestion(
                """
                File.WriteAllText("save.txt", "level 5");

                try
                {
                    Save("level 6", batteryDies: true);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }

                Console.WriteLine(File.ReadAllText("save.txt"));

                void Save(string text, bool batteryDies)
                {
                    using (StreamWriter writer = new StreamWriter("save.tmp"))
                    {
                        writer.Write(text);
                        if (batteryDies)
                        {
                            throw new InvalidOperationException("The battery dies.");
                        }
                    }

                    File.Move("save.tmp", "save.txt", overwrite: true);
                }
                """,
                "What are the two lines printed?",
                ["The battery dies., then level 5", "The battery dies., then level 6", "The battery dies., then an empty line", "level 6, and nothing else"],
                0,
                "The exception leaves the using block before File.Move, so the swap never happens. save.txt was never opened, so the old save is still whole."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.7.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Swap in Bram's save",
                Prompt = """
                    Write a program that writes Bram's old save, `Bram, level 3`, to `save.txt`. Then save the new one the safe way: write `Bram, level 4` to `save.tmp`, and move it over save.txt with File.Move and `overwrite: true`. Print the save, and whether save.tmp still exists:

                    ```text
                    Bram, level 4
                    save.tmp exists: False
                    ```
                    """,
                ExpectedOutput = """
                    Bram, level 4
                    save.tmp exists: False
                    """,
                MustContain = ["File.Move(", "overwrite: true"],
                MustNotContain = ["False"],
                Hint = "It's the smallest program from the Concept, with Bram's saves. Use File.Exists for the last line.",
                Solution = """
                    File.WriteAllText("save.txt", "Bram, level 3");

                    File.WriteAllText("save.tmp", "Bram, level 4");
                    File.Move("save.tmp", "save.txt", overwrite: true);

                    Console.WriteLine(File.ReadAllText("save.txt"));
                    Console.WriteLine($"save.tmp exists: {File.Exists("save.tmp")}");
                    """,
            },
            new Exercise
            {
                Id = "4.7.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Write it beside the old one",
                Prompt = """
                    The inn's Autosave writes straight over the old save. Change it so it writes the new save to a temporary file first, named with `Path.ChangeExtension(path, ".tmp")`, and then moves it over the save with File.Move and `overwrite: true`. The program should still print:

                    ```text
                    Autosave: Wren, level 2
                    Autosave: Wren, level 3
                    Left behind: False
                    ```
                    """,
                StarterCode = """
                    Autosave("autosave.txt", "Wren, level 2");
                    Console.WriteLine($"Autosave: {File.ReadAllText("autosave.txt")}");
                    Autosave("autosave.txt", "Wren, level 3");
                    Console.WriteLine($"Autosave: {File.ReadAllText("autosave.txt")}");
                    Console.WriteLine($"Left behind: {File.Exists("autosave.tmp")}");

                    void Autosave(string path, string text)
                    {
                        File.WriteAllText(path, text);
                    }
                    """,
                ExpectedOutput = """
                    Autosave: Wren, level 2
                    Autosave: Wren, level 3
                    Left behind: False
                    """,
                MustContain = ["File.Move(", "Path.ChangeExtension("],
                Hint = "Autosave becomes three lines: work out the temporary file's name, write the text there, then move it over the save.",
                Solution = """
                    Autosave("autosave.txt", "Wren, level 2");
                    Console.WriteLine($"Autosave: {File.ReadAllText("autosave.txt")}");
                    Autosave("autosave.txt", "Wren, level 3");
                    Console.WriteLine($"Autosave: {File.ReadAllText("autosave.txt")}");
                    Console.WriteLine($"Left behind: {File.Exists("autosave.tmp")}");

                    void Autosave(string path, string text)
                    {
                        string temporary = Path.ChangeExtension(path, ".tmp");
                        File.WriteAllText(temporary, text);
                        File.Move(temporary, path, overwrite: true);
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.10.e3",
                Tier = ExerciseTier.Core,
                Title = "A backup with File.Copy",
                Prompt = """
                    Write a method `void SaveWithBackup(string path, string text)` that:

                    1. writes the text to the temporary file `Path.ChangeExtension(path, ".tmp")`;
                    2. if the save already exists, copies it to `Path.ChangeExtension(path, ".bak")` with File.Copy and `overwrite: true`;
                    3. moves the temporary file over the save with File.Move and `overwrite: true`.

                    Save `Cora, level 8` and then `Cora, level 9` to `cora.txt`, and print the save and the backup:

                    ```text
                    Save: Cora, level 9
                    Backup: Cora, level 8
                    ```
                    """,
                ExpectedOutput = """
                    Save: Cora, level 9
                    Backup: Cora, level 8
                    """,
                MustContain = ["File.Copy(", "File.Move("],
                MustNotContain = ["Save: Cora", "Backup: Cora"],
                Hint = "The backup must be copied before the move, while save.txt still holds the old save. The first time, there's no save to copy, so check with File.Exists.",
                Solution = """
                    SaveWithBackup("cora.txt", "Cora, level 8");
                    SaveWithBackup("cora.txt", "Cora, level 9");

                    Console.WriteLine($"Save: {File.ReadAllText("cora.txt")}");
                    Console.WriteLine($"Backup: {File.ReadAllText("cora.bak")}");

                    void SaveWithBackup(string path, string text)
                    {
                        string temporary = Path.ChangeExtension(path, ".tmp");
                        File.WriteAllText(temporary, text);
                        if (File.Exists(path))
                        {
                            File.Copy(path, Path.ChangeExtension(path, ".bak"), overwrite: true);
                        }

                        File.Move(temporary, path, overwrite: true);
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.10.e4",
                Tier = ExerciseTier.Core,
                Title = "File.Replace keeps the backup",
                Prompt = """
                    Write a method `void Save(string path, string text)` that writes the text to the temporary file `Path.ChangeExtension(path, ".tmp")`. Then, if the save exists, it swaps the temporary file in with File.Replace, keeping `Path.ChangeExtension(path, ".bak")` as the backup. Otherwise, for the very first save, it moves the temporary file with File.Move.

                    The inn autosaves Dain three times, to `autosave.txt`: `Dain rests at the Ember Road inn.`, then `Dain rests at the Mirefen inn.`, then `Dain rests at the Ashen Ford inn.` Print the autosave, the backup, and whether `autosave.tmp` was left behind:

                    ```text
                    Autosave: Dain rests at the Ashen Ford inn.
                    Backup: Dain rests at the Mirefen inn.
                    Left behind: False
                    ```
                    """,
                ExpectedOutput = """
                    Autosave: Dain rests at the Ashen Ford inn.
                    Backup: Dain rests at the Mirefen inn.
                    Left behind: False
                    """,
                MustContain = ["File.Replace(", "File.Move("],
                MustNotContain = ["Autosave: Dain", "Backup: Dain", "False"],
                Hint = "File.Replace needs the save to be there already, so an if with File.Exists chooses between Replace and Move.",
                Solution = """
                    Save("autosave.txt", "Dain rests at the Ember Road inn.");
                    Save("autosave.txt", "Dain rests at the Mirefen inn.");
                    Save("autosave.txt", "Dain rests at the Ashen Ford inn.");

                    Console.WriteLine($"Autosave: {File.ReadAllText("autosave.txt")}");
                    Console.WriteLine($"Backup: {File.ReadAllText("autosave.bak")}");
                    Console.WriteLine($"Left behind: {File.Exists("autosave.tmp")}");

                    void Save(string path, string text)
                    {
                        string temporary = Path.ChangeExtension(path, ".tmp");
                        File.WriteAllText(temporary, text);
                        if (File.Exists(path))
                        {
                            File.Replace(temporary, path, Path.ChangeExtension(path, ".bak"));
                        }
                        else
                        {
                            File.Move(temporary, path);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: saves in their folder",
                Prompt = """
                    Without looking back, write a method `void SaveSafely(string path, string text)` that writes the temporary file `Path.ChangeExtension(path, ".tmp")` and swaps it in: with File.Replace, keeping a `.bak` backup, when the save exists, and with File.Move the first time.

                    Make a `saves` folder, and save Ayla three times to `slot1.txt` inside it, with Path.Combine: `Ayla, level 5`, `Ayla, level 6` and `Ayla, level 7`. Print the save, the backup, and the names of the files in the folder, sorted and joined with `, `:

                    ```text
                    slot1.txt: Ayla, level 7
                    slot1.bak: Ayla, level 6
                    Files: slot1.bak, slot1.txt
                    ```
                    """,
                ExpectedOutput = """
                    slot1.txt: Ayla, level 7
                    slot1.bak: Ayla, level 6
                    Files: slot1.bak, slot1.txt
                    """,
                MustContain = ["File.Replace(", "Directory.CreateDirectory(", "Path.Combine("],
                MustNotContain = ["slot1.txt: Ayla", "slot1.bak: Ayla", "Files: slot1"],
                Hint = "Path.ChangeExtension keeps the folder, so the temporary file and the backup land next to the save. Directory.GetFiles gives paths: take Path.GetFileName of each, then sort them.",
                Solution = """
                    Directory.CreateDirectory("saves");
                    string slot = Path.Combine("saves", "slot1.txt");
                    SaveSafely(slot, "Ayla, level 5");
                    SaveSafely(slot, "Ayla, level 6");
                    SaveSafely(slot, "Ayla, level 7");

                    Console.WriteLine($"slot1.txt: {File.ReadAllText(slot)}");
                    Console.WriteLine($"slot1.bak: {File.ReadAllText(Path.ChangeExtension(slot, ".bak"))}");

                    List<string> names = [];
                    foreach (string file in Directory.GetFiles("saves"))
                    {
                        string name = Path.GetFileName(file);
                        names.Add(name);
                    }

                    Console.WriteLine($"Files: {string.Join(", ", names.Order())}");

                    void SaveSafely(string path, string text)
                    {
                        string temporary = Path.ChangeExtension(path, ".tmp");
                        File.WriteAllText(temporary, text);
                        if (File.Exists(path))
                        {
                            File.Replace(temporary, path, Path.ChangeExtension(path, ".bak"));
                        }
                        else
                        {
                            File.Move(temporary, path);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Clearing up after an interrupted save",
                Prompt = """
                    When the game starts, a leftover temporary file means a save was cut off before its swap. Set the scene: write `Ayla, level 5` to `save.txt`, and a half-written `Ayla, lev` to `save.tmp`.

                    Write a method `string StartUp(string path)` that, if the temporary file `Path.ChangeExtension(path, ".tmp")` exists, deletes it and prints `An unfinished save was cleared away.`, and then gives back the save's text. Print `Loaded: ` and what StartUp gives back for save.txt, then whether save.tmp still exists:

                    ```text
                    An unfinished save was cleared away.
                    Loaded: Ayla, level 5
                    save.tmp exists: False
                    ```
                    """,
                ExpectedOutput = """
                    An unfinished save was cleared away.
                    Loaded: Ayla, level 5
                    save.tmp exists: False
                    """,
                MustContain = ["File.Delete(", "string StartUp(string path)"],
                MustNotContain = ["Loaded: Ayla", "False"],
                Hint = "The old save is still whole, so StartUp only has to delete the temporary file and read save.txt. StartUp is called inside the interpolated string, so its line prints first.",
                Solution = """
                    File.WriteAllText("save.txt", "Ayla, level 5");
                    File.WriteAllText("save.tmp", "Ayla, lev");

                    Console.WriteLine($"Loaded: {StartUp("save.txt")}");
                    Console.WriteLine($"save.tmp exists: {File.Exists("save.tmp")}");

                    string StartUp(string path)
                    {
                        string temporary = Path.ChangeExtension(path, ".tmp");
                        if (File.Exists(temporary))
                        {
                            File.Delete(temporary);
                            Console.WriteLine("An unfinished save was cleared away.");
                        }

                        return File.ReadAllText(path);
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Falling back on the backup",
                Prompt = """
                    Write `string Load(string slot)` for slots saved as `SLOT.txt`, with a backup `SLOT.bak`:

                    - if SLOT.txt exists, it gives back its text;
                    - if not, but SLOT.bak does, it prints `The innkeeper found an older page of your journal.` and gives back the backup's text;
                    - if neither exists, it gives back `A new adventure begins.`

                    Set the scene: `slot1.txt` holds `Ayla, level 5`; slot2 has only `slot2.bak`, holding `Bram, level 3`; slot3 has nothing. Load each of the three slots and print `SLOT: ` and what Load gives back:

                    ```text
                    slot1: Ayla, level 5
                    The innkeeper found an older page of your journal.
                    slot2: Bram, level 3
                    slot3: A new adventure begins.
                    ```
                    """,
                ExpectedOutput = """
                    slot1: Ayla, level 5
                    The innkeeper found an older page of your journal.
                    slot2: Bram, level 3
                    slot3: A new adventure begins.
                    """,
                MustContain = ["File.Exists(", ".bak"],
                MustNotContain = ["slot1: Ayla", "slot2: Bram"],
                Hint = "Two ifs with File.Exists, the save first and then the backup, each returning early, and the new adventure at the end.",
                Solution = """
                    File.WriteAllText("slot1.txt", "Ayla, level 5");
                    File.WriteAllText("slot2.bak", "Bram, level 3");

                    string[] slots = ["slot1", "slot2", "slot3"];
                    foreach (string slot in slots)
                    {
                        Console.WriteLine($"{slot}: {Load(slot)}");
                    }

                    string Load(string slot)
                    {
                        string save = slot + ".txt";
                        string backup = slot + ".bak";
                        if (File.Exists(save))
                        {
                            return File.ReadAllText(save);
                        }

                        if (File.Exists(backup))
                        {
                            Console.WriteLine("The innkeeper found an older page of your journal.");
                            return File.ReadAllText(backup);
                        }

                        return "A new adventure begins.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's save slot",
                Prompt = """
                    Write a class `SaveSlot(string name)` that keeps one save in `NAME.txt`, with `NAME.tmp` as its temporary file and `NAME.bak` as its backup. Every good save starts with `EMBERFALL|`, such as `EMBERFALL|Ayla|5`.

                    - `public void Save(string text)` writes the temporary file, then swaps it in: with File.Replace, keeping the backup, when the save exists, and with File.Move the first time.
                    - `public string Load()` gives back a description, such as `Ayla, level 5`, made by splitting the save at `|`. If the save is missing or doesn't start with `EMBERFALL|`, it tries the backup instead, printing `The innkeeper found an older page of your journal.` first. If neither is good, it gives back `A new adventure begins.`

                    Make the slot `autosave`, load it, save `EMBERFALL|Ayla|5` and then `EMBERFALL|Ayla|6`, and load it again. Then spoil the save on purpose, as a broken disk might, with `File.WriteAllText("autosave.txt", "#~@!");`, and load it once more. Print each load:

                    ```text
                    A new adventure begins.
                    Ayla, level 6
                    The innkeeper found an older page of your journal.
                    Ayla, level 5
                    ```
                    """,
                ExpectedOutput = """
                    A new adventure begins.
                    Ayla, level 6
                    The innkeeper found an older page of your journal.
                    Ayla, level 5
                    """,
                MustContain = ["class SaveSlot", "File.Replace(", "File.Move("],
                MustNotContain = ["Ayla, level 6", "Ayla, level 5"],
                Hint = "Give the class three properties for the paths, and a small method that says whether a file exists and starts with the signature. Load checks the save with it, then the backup.",
                Solution = """
                    SaveSlot slot = new SaveSlot("autosave");
                    Console.WriteLine(slot.Load());
                    slot.Save("EMBERFALL|Ayla|5");
                    slot.Save("EMBERFALL|Ayla|6");
                    Console.WriteLine(slot.Load());

                    File.WriteAllText("autosave.txt", "#~@!");
                    Console.WriteLine(slot.Load());

                    class SaveSlot(string name)
                    {
                        private const string Signature = "EMBERFALL|";

                        private string SavePath => name + ".txt";

                        private string TemporaryPath => name + ".tmp";

                        private string BackupPath => name + ".bak";

                        public void Save(string text)
                        {
                            File.WriteAllText(TemporaryPath, text);
                            if (File.Exists(SavePath))
                            {
                                File.Replace(TemporaryPath, SavePath, BackupPath);
                            }
                            else
                            {
                                File.Move(TemporaryPath, SavePath);
                            }
                        }

                        public string Load()
                        {
                            if (IsGood(SavePath))
                            {
                                return Describe(File.ReadAllText(SavePath));
                            }

                            if (IsGood(BackupPath))
                            {
                                Console.WriteLine("The innkeeper found an older page of your journal.");
                                return Describe(File.ReadAllText(BackupPath));
                            }

                            return "A new adventure begins.";
                        }

                        private static bool IsGood(string path) =>
                            File.Exists(path) && File.ReadAllText(path).StartsWith(Signature, StringComparison.Ordinal);

                        private static string Describe(string text)
                        {
                            string[] parts = text.Split('|');
                            return $"{parts[1]}, level {parts[2]}";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.7.10.d1",
                Prompt = """
                    The first save works, but the second crashes with an IOException saying that the file already exists. Fix SaveSafely so every save after the first works too, and the program prints:

                    ```text
                    Ayla, level 6
                    ```
                    """,
                BrokenCode = """
                    SaveSafely("save.txt", "Ayla, level 5");
                    SaveSafely("save.txt", "Ayla, level 6");
                    Console.WriteLine(File.ReadAllText("save.txt"));

                    void SaveSafely(string path, string text)
                    {
                        string temporary = Path.ChangeExtension(path, ".tmp");
                        File.WriteAllText(temporary, text);
                        File.Move(temporary, path);
                    }
                    """,
                ExpectedOutput = "Ayla, level 6",
                Hint = "File.Move refuses to replace a file that's already there, unless you tell it that it may.",
                Solution = """
                    SaveSafely("save.txt", "Ayla, level 5");
                    SaveSafely("save.txt", "Ayla, level 6");
                    Console.WriteLine(File.ReadAllText("save.txt"));

                    void SaveSafely(string path, string text)
                    {
                        string temporary = Path.ChangeExtension(path, ".tmp");
                        File.WriteAllText(temporary, text);
                        File.Move(temporary, path, overwrite: true);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.7.10.d2",
                Prompt = """
                    The backup should hold the save before the latest one, but this program prints `Backup: Ayla, level 6`, the same as the save. Find out why, and fix it so it prints:

                    ```text
                    Save: Ayla, level 6
                    Backup: Ayla, level 5
                    ```
                    """,
                BrokenCode = """
                    Save("save.txt", "Ayla, level 5");
                    Save("save.txt", "Ayla, level 6");
                    Console.WriteLine($"Save: {File.ReadAllText("save.txt")}");
                    Console.WriteLine($"Backup: {File.ReadAllText("save.bak")}");

                    void Save(string path, string text)
                    {
                        string temporary = Path.ChangeExtension(path, ".tmp");
                        File.WriteAllText(temporary, text);
                        File.Move(temporary, path, overwrite: true);
                        File.Copy(path, Path.ChangeExtension(path, ".bak"), overwrite: true);
                    }
                    """,
                ExpectedOutput = """
                    Save: Ayla, level 6
                    Backup: Ayla, level 5
                    """,
                Hint = "What does save.txt hold at the moment it's copied? The backup has to be taken while it still holds the old save, and only if there is one.",
                Solution = """
                    Save("save.txt", "Ayla, level 5");
                    Save("save.txt", "Ayla, level 6");
                    Console.WriteLine($"Save: {File.ReadAllText("save.txt")}");
                    Console.WriteLine($"Backup: {File.ReadAllText("save.bak")}");

                    void Save(string path, string text)
                    {
                        string temporary = Path.ChangeExtension(path, ".tmp");
                        File.WriteAllText(temporary, text);
                        if (File.Exists(path))
                        {
                            File.Copy(path, Path.ChangeExtension(path, ".bak"), overwrite: true);
                        }

                        File.Move(temporary, path, overwrite: true);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean for a save to be atomic?",
                null,
                ["It's done all at once or not at all, never left half-way", "It's saved in very small pieces", "It's saved as a binary file", "It's saved twice, in two places"],
                0,
                "With write-then-swap, the disk always holds a whole save: the old one until the swap, and the new one after it."),
            new QuizQuestion(
                "Why write the new save to a temporary file first?",
                null,
                ["So the old save isn't touched until the new one is complete", "Because File.WriteAllText can't write to save.txt", "To make saving faster", "So the player can see both saves"],
                0,
                "Writing straight over the save empties it at once. If the game is cut off half-way, the old save is gone and the new one is half there."),
            new QuizQuestion(
                "What does File.Move(\"save.tmp\", \"save.txt\") do when save.txt already exists?",
                null,
                ["Throws an IOException", "Replaces save.txt", "Adds save.tmp's text to the end of save.txt", "Does nothing"],
                0,
                "Without overwrite: true, File.Move won't replace a file. With it, the move replaces save.txt."),
            new QuizQuestion(
                "Why does the very first save use File.Move instead of File.Replace?",
                null,
                ["File.Replace needs the save to exist, and throws a FileNotFoundException if it doesn't", "File.Replace can only be used once for each file", "File.Move is the only one that keeps a backup", "File.Replace can't write text"],
                0,
                "Replace swaps a new file in for an old one. With no old one yet, there's nothing to replace."),
            new QuizQuestion(
                "What does Microsoft's documentation promise about File.Move with overwrite: true?",
                null,
                ["That it replaces the destination if it exists, but not that it happens in a single step", "That it can never be cut off half-way", "That it always copies the file first", "That it keeps a backup"],
                0,
                "The docs promise the replacing, and say a move between drives is a copy and a delete. They don't promise a single step, so a careful game keeps a backup too."),
            new QuizQuestion(
                "The game starts and finds save.tmp beside save.txt. What should it do?",
                null,
                ["Delete save.tmp: a save was cut off before the swap, and save.txt is still whole", "Load save.tmp, because it's newer", "Delete save.txt", "Move save.tmp over save.txt"],
                0,
                "A leftover temporary file may be half-written. The swap never happened, so the old save is the one to trust."),
        ],
        RecapCards =
        [
            new RecapCard("4.7.10.c1", "What does atomic mean?", "Done all at once or not at all, never half-way. Writing a new file and then swapping it in makes a save atomic."),
            new RecapCard("4.7.10.c2", "What are the steps of a safe save?", "Write the whole new save to a temporary file beside the old one, close it, then swap it in with File.Move (overwrite: true) or File.Replace."),
            new RecapCard("4.7.10.c3", "What does File.Replace(\"save.tmp\", \"save.txt\", \"save.bak\") do?", "Puts save.tmp's contents in save.txt, keeps the old save.txt as save.bak, and removes save.tmp. save.txt must already exist."),
            new RecapCard("4.7.10.c4", "What does a leftover temporary file mean when the game starts?", "A save was cut off before its swap. The old save is still whole, so delete the temporary file."),
            new RecapCard("4.7.10.c5", "Why keep a backup as well?", "The docs don't promise the swap is a single step, and a save can be lost or broken in other ways. A backup means there's always a whole save to go back to."),
        ],
    };

    private static LessonContent ProjectTheAdventurersJournal() => new()
    {
        LessonId = "4.7.11",
        Concept = """
            **What you'll build:** the adventurer's journal. Every hero in Emberfall keeps one: a folder of chapters, a text file for each place, with a line for each day's entry. You'll write entries and read them back, list the chapters on a contents page, turn the titles the player types into safe file names, answer a chapter that isn't there without crashing, export the whole journal as a chronicle anyone can read, keep a bookmark in a small binary file, and strike out an entry without ever risking the chapter. Then tests prove all of it, each in a fresh folder.

            **A sample run.** Run the finished program, and it writes four entries, strikes one written twice by mistake, and prints:

            ```text
            Contents:
              ashen-ford (2)
              mirefen (1)
            Entries in the backup: 3
            Temporary file left: False
            ```

            Test it, and the report says:

            ```text
            Passed: JournalTests.Entries_come_back_in_the_order_they_were_written
            Passed: JournalTests.The_contents_are_sorted
            Passed: JournalTests.A_typed_title_stays_inside_the_journal
            Passed: JournalTests.A_title_with_no_letters_is_refused
            Passed: JournalTests.A_missing_chapter_reads_as_blank
            Passed: JournalTests.Striking_an_entry_keeps_a_backup
            Passed: JournalTests.A_bookmark_comes_back
            Passed: JournalTests.A_foreign_bookmark_is_ignored
            ```

            **What it keeps on the disk.** Everything the finished journal can write, in the working directory:

            ```text
            journal/ashen-ford.txt    a chapter: one entry on each line
            journal/mirefen.txt       another chapter
            journal/ashen-ford.bak    a chapter as it was before its last strike
            journal/bookmark.dat      the bookmark, in binary
            chronicle.txt             the whole journal, written out to read
            ```

            **The parts:**

            - `Journal`, a sealed class that owns one folder. It makes the folder when it's made, and builds every chapter's path in one place, ChapterPath, so no file can end up anywhere else.
            - Write and Read: each chapter as lines, with every new entry added at the end (lesson 4.7.3).
            - Chapters: the contents page, from the folder's .txt files, sorted (lesson 4.7.4).
            - FileNameFor: a title the player typed, made into a safe file name (lesson 4.7.5).
            - TryRead: a chapter that isn't there, answered with false instead of a crash (lesson 4.7.6).
            - Export: the chronicle, written with a StreamWriter and read back with a StreamReader (lesson 4.7.8).
            - SaveBookmark and TryLoadBookmark: a binary file that starts with a signature and a version (lesson 4.7.9).
            - Strike: write, then swap, keeping a backup (lesson 4.7.10).
            - `JournalTests`, which give every test a fresh folder and delete it afterwards (lesson 4.6.7).

            **The plan:**

            1. The journal: a folder, entries written and read back.
            2. The contents page.
            3. Titles the player types.
            4. A chapter that isn't there.
            5. The chronicle.
            6. The bookmark.
            7. Striking an entry, safely.
            8. Tests, each in a fresh folder.

            Each step starts from your code for the step before, and the comment `// The adventurer's journal` stays at the top. In steps 1 to 7 the top-level statements show off the newest part, so they change each time, while the class only grows. In step 8 the file gets tests, so the checks run them, as the Test button does, and the Run button still runs the journal. Every check starts in a fresh, empty folder, so each program writes its entries before it reads them.
            """,
        UnderTheHood = """
            **Start with the disk.** Before any code, a programmer sketches what will be on the disk: which folders, which files, and what goes in each. Text for what people read, such as a chapter or the chronicle. Binary for the bookmark, which only the program reads. Each file's layout is decided once, and every method that touches the file follows it.

            **One owner, one place for paths.** Journal is the only code that knows where its files are. ChapterPath builds every chapter's path, so the rule that makes titles safe can't be remembered by one method and forgotten by another. The folder's name comes in through the constructor (lesson 4.5.2), which is what lets the tests give the journal a folder of their own.

            **Build in the order the data flows.** Writing and reading come first, because nothing else works until they do. Then the contents page, then the edges: a bad title, a missing chapter. The risky parts, which change files that are already there, come last, once everything they rely on works.

            **Test against a fresh folder.** File tests can't share what they write. A chapter one test leaves behind changes what the next test sees, and then a test fails for something another test did. Each test here gets a new Journal in the folder `test-journal`, and teardown deletes the folder, however the test ended.

            **What comes next.** Unit 4.8 saves whole objects, a hero with her bag and her quests, as text, through the same files and folders.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller box: the cook's recipes",
                """
                // The cook's recipe box
                RecipeBox box = new RecipeBox("recipes");
                box.Add("trail-bread", "Mix oats with honey.");
                box.Add("mushroom-stew", "Fry the caps in butter.");
                box.Add("trail-bread", "Bake on a hot stone.");
                box.Add("mushroom-stew", "Simmer with barley.");

                foreach (string recipe in box.Recipes())
                {
                    Console.WriteLine($"{recipe}: {box.Steps(recipe).Length} steps");
                }

                if (!box.TryRead("dragon-pie", out _))
                {
                    Console.WriteLine("No recipe for dragon-pie. The cook shrugs.");
                }

                sealed class RecipeBox
                {
                    private readonly string _folder;

                    public RecipeBox(string folder)
                    {
                        _folder = folder;
                        Directory.CreateDirectory(folder);
                    }

                    public void Add(string recipe, string step) => File.AppendAllLines(PathFor(recipe), [step]);

                    public string[] Steps(string recipe) => File.ReadAllLines(PathFor(recipe));

                    public bool TryRead(string recipe, out string[] steps)
                    {
                        try
                        {
                            steps = Steps(recipe);
                            return true;
                        }
                        catch (FileNotFoundException)
                        {
                            steps = [];
                            return false;
                        }
                    }

                    public List<string> Recipes()
                    {
                        List<string> recipes = [];
                        foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                        {
                            recipes.Add(Path.GetFileNameWithoutExtension(file));
                        }

                        recipes.Sort();
                        return recipes;
                    }

                    private string PathFor(string recipe) => Path.Combine(_folder, recipe + ".txt");
                }
                """,
                """
                This prints:

                ```text
                mushroom-stew: 2 steps
                trail-bread: 2 steps
                No recipe for dragon-pie. The cook shrugs.
                ```

                The same shape as steps 1, 2 and 4, smaller. RecipeBox owns the folder `recipes` and makes it in its constructor. Each recipe is a text file in it, with a step on each line, and Add puts a new step at the end with AppendAllLines. PathFor builds every path, so there's one place to change if the layout ever does.

                Recipes lists the .txt files. GetFiles gives back paths in whatever order the system likes, so Recipes takes each file's name without its extension and sorts the list. That's why mushroom-stew comes first, though trail-bread was written first.

                There's no dragon-pie file, so reading it throws a FileNotFoundException, and TryRead turns that into false. A recipe nobody has written is an answer, not a bug.

                **Try this:** add a step to `Trail Bread`, with capitals and a space. It turns up as a third recipe, `Trail Bread`, because nothing makes the names safe: that's step 3's job.
                """),
            new WorkedExample(
                "Tests that tidy the folder",
                """
                // Tests for the recipe box
                using Xunit;

                sealed class RecipeBox
                {
                    private readonly string _folder;

                    public RecipeBox(string folder)
                    {
                        _folder = folder;
                        Directory.CreateDirectory(folder);
                    }

                    public void Add(string recipe, string step) => File.AppendAllLines(PathFor(recipe), [step]);

                    public string[] Steps(string recipe) => File.ReadAllLines(PathFor(recipe));

                    public List<string> Recipes()
                    {
                        List<string> recipes = [];
                        foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                        {
                            recipes.Add(Path.GetFileNameWithoutExtension(file));
                        }

                        recipes.Sort();
                        return recipes;
                    }

                    private string PathFor(string recipe) => Path.Combine(_folder, recipe + ".txt");
                }

                public class RecipeBoxTests : IDisposable
                {
                    private const string Folder = "test-recipes";
                    private readonly RecipeBox _box = new RecipeBox(Folder);

                    [Fact]
                    public void Steps_come_back_in_order()
                    {
                        _box.Add("trail-bread", "Mix oats with honey.");
                        _box.Add("trail-bread", "Bake on a hot stone.");

                        string[] expected = ["Mix oats with honey.", "Bake on a hot stone."];
                        Assert.Equal(expected, _box.Steps("trail-bread"));
                    }

                    [Fact]
                    public void A_new_box_is_empty()
                    {
                        Assert.Empty(_box.Recipes());
                    }

                    public void Dispose()
                    {
                        Directory.Delete(Folder, recursive: true);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: RecipeBoxTests.Steps_come_back_in_order
                Passed: RecipeBoxTests.A_new_box_is_empty
                ```

                The same shape as step 8. xUnit makes a new RecipeBoxTests for each test, so the field initializer makes a new RecipeBox, and the folder `test-recipes`, every time (lesson 4.4.8). After each test, Dispose deletes the folder and everything in it.

                A new object isn't a new folder, though. Both tests use the same folder on the disk, inside the check's own folder, so without the teardown the trail-bread file from the first test would still be there for the second.

                **Try this:** take out the Dispose method and `: IDisposable`. The second test fails, with Assert.Empty() failed, because it finds trail-bread in the folder.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // Journal is the finished project's.
                Journal journal = new Journal("journal");
                journal.Write("Ashen Ford", "Day 1: Reached the ford.");
                journal.Write("ASHEN FORD", "Day 2: Paid the ferryman.");
                journal.Write("../Ashen Ford!", "Day 3: Crossed at dawn.");
                Console.WriteLine(journal.Chapters().Count);
                """,
                "What number is printed?",
                ["1", "3", "2", "Nothing: the third Write throws an ArgumentException"],
                0,
                "FileNameFor makes all three titles into ashen-ford: it lower-cases them, drops the dots and the slash at the start, and takes the hyphen off the end where the ! was. So there's one chapter, with three entries."),
            new PredictQuestion(
                """
                // Journal is the finished project's. This test class has no Dispose.
                using Xunit;

                public class JournalTests
                {
                    private readonly Journal _journal = new Journal("test-journal");

                    [Fact]
                    public void A_chapter_can_be_written()
                    {
                        _journal.Write("Mirefen", "Day 5: Fog.");
                        Assert.Single(_journal.Chapters());
                    }

                    [Fact]
                    public void A_new_journal_is_empty()
                    {
                        Assert.Empty(_journal.Chapters());
                    }
                }
                """,
                "The tests run in the order they're written, in the same folder. What does the report say?",
                ["The first passes and the second fails", "Both pass, because each test gets a new Journal", "The first fails and the second passes", "Both fail"],
                0,
                "Each test gets a new Journal object, but the same folder on the disk. The second test finds mirefen.txt, which the first left behind. A Dispose that deletes the folder fixes it."),
            new PredictQuestion(
                """
                // Journal is the finished project's.
                Journal journal = new Journal("journal");
                File.WriteAllText(Path.Combine("journal", "bookmark.dat"), "Not a bookmark");
                Console.WriteLine(journal.TryLoadBookmark(out _, out _));
                """,
                "What is printed?",
                ["False", "True", "Nothing: an EndOfStreamException crashes the program", "Not a bookmark"],
                0,
                "ReadString takes the first byte, the N, as the signature's length: 78 bytes, but only 13 follow. It throws an EndOfStreamException, which is an IOException, so TryLoadBookmark catches it and gives back false."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.7.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the journal's first pages",
                Prompt = """
                    Without looking back, start the project from an empty file. Begin with the comment `// The adventurer's journal`, which stays at the top in every step. Then write `sealed class Journal`:

                    - A constructor that takes the folder's name, keeps it in a private readonly field `_folder`, and makes the folder with Directory.CreateDirectory.
                    - `Write(string chapter, string entry)`, which adds the entry as a new line at the end of the chapter's file. Each chapter is the file `CHAPTER.txt` in the folder.
                    - `Read(string chapter)`, which gives back the chapter's lines as a `string[]`.
                    - A private method `ChapterPath(string chapter)` that builds the chapter's path with Path.Combine. Write and Read both use it, so the path is built in one place.

                    In the top-level statements, make a Journal for the folder `journal`. Write `Day 1: Reached the Ashen Ford at dusk.` to the chapter `ashen-ford`, `Day 5: Lost the road in the fog.` to `mirefen`, and then `Day 2: The ferryman asks 3 gold for the crossing.` to `ashen-ford`. Print `ashen-ford:`, then each of its entries, indented two spaces:

                    ```text
                    ashen-ford:
                      Day 1: Reached the Ashen Ford at dusk.
                      Day 2: The ferryman asks 3 gold for the crossing.
                    ```
                    """,
                ExpectedOutput = """
                    ashen-ford:
                      Day 1: Reached the Ashen Ford at dusk.
                      Day 2: The ferryman asks 3 gold for the crossing.
                    """,
                MustContain = ["// The adventurer's journal", "sealed class Journal", "Directory.CreateDirectory(", "Path.Combine(", "File.Append", "File.ReadAllLines("],
                MustNotContain = ["WriteLine(\"  Day"],
                Hint = "AppendAllLines adds lines to the end of a file, and makes the file if it isn't there: File.AppendAllLines(ChapterPath(chapter), [entry]) adds one. The check starts in an empty folder, so every chapter file is new.",
                Solution = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("ashen-ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("mirefen", "Day 5: Lost the road in the fog.");
                    journal.Write("ashen-ford", "Day 2: The ferryman asks 3 gold for the crossing.");

                    Console.WriteLine("ashen-ford:");
                    foreach (string entry in journal.Read("ashen-ford"))
                    {
                        Console.WriteLine($"  {entry}");
                    }

                    sealed class Journal
                    {
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Write(string chapter, string entry) => File.AppendAllLines(ChapterPath(chapter), [entry]);

                        public string[] Read(string chapter) => File.ReadAllLines(ChapterPath(chapter));

                        private string ChapterPath(string chapter) => Path.Combine(_folder, chapter + ".txt");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the contents page",
                Prompt = """
                    Add `Chapters()`, the journal's contents page: a `List<string>` of the chapters' names, sorted A to Z. `Directory.GetFiles(_folder, "*.txt")` gives the chapter files' paths, in no particular order, and Path.GetFileNameWithoutExtension turns each path into its chapter's name.

                    Change the top-level statements. Write `Day 5: Lost the road in the fog.` to `mirefen`, `Day 3: The barrow door is sealed with wax.` to `hollow-barrow`, and step 1's two Ashen Ford entries to `ashen-ford`, in that order. Then print `Contents:` and each chapter, indented two spaces, with its number of entries in brackets:

                    ```text
                    Contents:
                      ashen-ford (2)
                      hollow-barrow (1)
                      mirefen (1)
                    ```
                    """,
                StarterCode = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("ashen-ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("mirefen", "Day 5: Lost the road in the fog.");
                    journal.Write("ashen-ford", "Day 2: The ferryman asks 3 gold for the crossing.");

                    Console.WriteLine("ashen-ford:");
                    foreach (string entry in journal.Read("ashen-ford"))
                    {
                        Console.WriteLine($"  {entry}");
                    }

                    sealed class Journal
                    {
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Write(string chapter, string entry) => File.AppendAllLines(ChapterPath(chapter), [entry]);

                        public string[] Read(string chapter) => File.ReadAllLines(ChapterPath(chapter));

                        private string ChapterPath(string chapter) => Path.Combine(_folder, chapter + ".txt");
                    }
                    """,
                ExpectedOutput = """
                    Contents:
                      ashen-ford (2)
                      hollow-barrow (1)
                      mirefen (1)
                    """,
                MustContain = ["Directory.GetFiles(", "Path.GetFileNameWithoutExtension("],
                MustNotContain = ["(2)"],
                Hint = "Add each name to a list in a foreach over GetFiles, then sort the list before giving it back. A chapter's number of entries is Read(chapter).Length.",
                Solution = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("mirefen", "Day 5: Lost the road in the fog.");
                    journal.Write("hollow-barrow", "Day 3: The barrow door is sealed with wax.");
                    journal.Write("ashen-ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("ashen-ford", "Day 2: The ferryman asks 3 gold for the crossing.");

                    Console.WriteLine("Contents:");
                    foreach (string chapter in journal.Chapters())
                    {
                        Console.WriteLine($"  {chapter} ({journal.Read(chapter).Length})");
                    }

                    sealed class Journal
                    {
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Write(string chapter, string entry) => File.AppendAllLines(ChapterPath(chapter), [entry]);

                        public string[] Read(string chapter) => File.ReadAllLines(ChapterPath(chapter));

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        private string ChapterPath(string chapter) => Path.Combine(_folder, chapter + ".txt");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: titles the player types",
                Prompt = """
                    The player names the chapters, and players type anything: capitals, spaces, punctuation, even `../../`. Add a private static method `FileNameFor(string title)` that turns a title into a safe file name:

                    - Go through the title's characters in lower case.
                    - Keep every letter and digit.
                    - Turn anything else into a `-`, but never at the start, and never two in a row.
                    - Take any `-` off the end.
                    - If nothing is left, throw `new ArgumentException($"\"{title}\" has no letters or digits to name a chapter.")`.

                    So `Ashen Ford` and `ASHEN FORD` both become `ashen-ford`, and `../../Hollow Barrow!` becomes `hollow-barrow`, which can't reach outside the journal's folder. Rename the first parameter of Write and Read to `title`, and make ChapterPath use FileNameFor. A name that's already safe, such as `ashen-ford`, comes through unchanged, so Read still works with the names Chapters gives back.

                    Change the top-level statements: write step 1's first entry to `Ashen Ford`, its second to `ASHEN FORD`, and `Day 3: The barrow door is sealed with wax.` to `../../Hollow Barrow!`. Then, in a try block, write `Day 4: Something howled in the dark.` to `???`, and catch the ArgumentException, printing its Message. Last, print the contents as in step 2:

                    ```text
                    "???" has no letters or digits to name a chapter.
                    Contents:
                      ashen-ford (2)
                      hollow-barrow (1)
                    ```
                    """,
                StarterCode = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("mirefen", "Day 5: Lost the road in the fog.");
                    journal.Write("hollow-barrow", "Day 3: The barrow door is sealed with wax.");
                    journal.Write("ashen-ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("ashen-ford", "Day 2: The ferryman asks 3 gold for the crossing.");

                    Console.WriteLine("Contents:");
                    foreach (string chapter in journal.Chapters())
                    {
                        Console.WriteLine($"  {chapter} ({journal.Read(chapter).Length})");
                    }

                    sealed class Journal
                    {
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Write(string chapter, string entry) => File.AppendAllLines(ChapterPath(chapter), [entry]);

                        public string[] Read(string chapter) => File.ReadAllLines(ChapterPath(chapter));

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        private string ChapterPath(string chapter) => Path.Combine(_folder, chapter + ".txt");
                    }
                    """,
                ExpectedOutput = """
                    "???" has no letters or digits to name a chapter.
                    Contents:
                      ashen-ford (2)
                      hollow-barrow (1)
                    """,
                MustContain = ["char.IsLetterOrDigit(", "throw new ArgumentException("],
                MustNotContain = ["ashen-ford", "hollow-barrow"],
                Hint = "Start with string name = \"\"; and add to it in a foreach over title.ToLowerInvariant(). char.IsLetterOrDigit decides what's kept; for anything else, add '-' only when name.Length > 0 and name[^1] != '-', so there are never two in a row. TrimEnd('-') tidies the end.",
                Solution = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("Ashen Ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("ASHEN FORD", "Day 2: The ferryman asks 3 gold for the crossing.");
                    journal.Write("../../Hollow Barrow!", "Day 3: The barrow door is sealed with wax.");

                    try
                    {
                        journal.Write("???", "Day 4: Something howled in the dark.");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    Console.WriteLine("Contents:");
                    foreach (string chapter in journal.Chapters())
                    {
                        Console.WriteLine($"  {chapter} ({journal.Read(chapter).Length})");
                    }

                    sealed class Journal
                    {
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Write(string title, string entry) => File.AppendAllLines(ChapterPath(title), [entry]);

                        public string[] Read(string title) => File.ReadAllLines(ChapterPath(title));

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        private string ChapterPath(string title) => Path.Combine(_folder, FileNameFor(title) + ".txt");

                        private static string FileNameFor(string title)
                        {
                            string name = "";
                            foreach (char c in title.ToLowerInvariant())
                            {
                                if (char.IsLetterOrDigit(c))
                                {
                                    name += c;
                                }
                                else if (name.Length > 0 && name[^1] != '-')
                                {
                                    name += '-';
                                }
                            }

                            name = name.TrimEnd('-');
                            if (name.Length == 0)
                            {
                                throw new ArgumentException($"\"{title}\" has no letters or digits to name a chapter.");
                            }

                            return name;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.11.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: a chapter that isn't there",
                Prompt = """
                    Reading a chapter that has never been written throws a FileNotFoundException. That's part of play, not a bug: the player just hasn't been there yet. Add `TryRead(string title, out string[] entries)`, in the Try pattern (lesson 4.2.5): it gives back true with the chapter's entries, or catches the FileNotFoundException and gives back false with an empty array.

                    Change the top-level statements. Write step 1's two Ashen Ford entries to `Ashen Ford`, then go through `string[] wanted = ["Ashen Ford", "Mirefen"];`. For a chapter TryRead finds, print `TITLE:` and its entries, indented two spaces. For one it doesn't, print `TITLE: these pages are still blank.`

                    ```text
                    Ashen Ford:
                      Day 1: Reached the Ashen Ford at dusk.
                      Day 2: The ferryman asks 3 gold for the crossing.
                    Mirefen: these pages are still blank.
                    ```
                    """,
                StarterCode = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("Ashen Ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("ASHEN FORD", "Day 2: The ferryman asks 3 gold for the crossing.");
                    journal.Write("../../Hollow Barrow!", "Day 3: The barrow door is sealed with wax.");

                    try
                    {
                        journal.Write("???", "Day 4: Something howled in the dark.");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    Console.WriteLine("Contents:");
                    foreach (string chapter in journal.Chapters())
                    {
                        Console.WriteLine($"  {chapter} ({journal.Read(chapter).Length})");
                    }

                    sealed class Journal
                    {
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Write(string title, string entry) => File.AppendAllLines(ChapterPath(title), [entry]);

                        public string[] Read(string title) => File.ReadAllLines(ChapterPath(title));

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        private string ChapterPath(string title) => Path.Combine(_folder, FileNameFor(title) + ".txt");

                        private static string FileNameFor(string title)
                        {
                            string name = "";
                            foreach (char c in title.ToLowerInvariant())
                            {
                                if (char.IsLetterOrDigit(c))
                                {
                                    name += c;
                                }
                                else if (name.Length > 0 && name[^1] != '-')
                                {
                                    name += '-';
                                }
                            }

                            name = name.TrimEnd('-');
                            if (name.Length == 0)
                            {
                                throw new ArgumentException($"\"{title}\" has no letters or digits to name a chapter.");
                            }

                            return name;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ashen Ford:
                      Day 1: Reached the Ashen Ford at dusk.
                      Day 2: The ferryman asks 3 gold for the crossing.
                    Mirefen: these pages are still blank.
                    """,
                MustContain = ["catch (FileNotFoundException)", "TryRead("],
                MustNotContain = ["\"Mirefen:"],
                Hint = "Inside try, set entries from Read and return true. The catch block must set entries too, to [], because an out parameter needs a value on every way out of the method.",
                Solution = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("Ashen Ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("Ashen Ford", "Day 2: The ferryman asks 3 gold for the crossing.");

                    string[] wanted = ["Ashen Ford", "Mirefen"];
                    foreach (string title in wanted)
                    {
                        if (journal.TryRead(title, out string[] entries))
                        {
                            Console.WriteLine($"{title}:");
                            foreach (string entry in entries)
                            {
                                Console.WriteLine($"  {entry}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"{title}: these pages are still blank.");
                        }
                    }

                    sealed class Journal
                    {
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Write(string title, string entry) => File.AppendAllLines(ChapterPath(title), [entry]);

                        public string[] Read(string title) => File.ReadAllLines(ChapterPath(title));

                        public bool TryRead(string title, out string[] entries)
                        {
                            try
                            {
                                entries = Read(title);
                                return true;
                            }
                            catch (FileNotFoundException)
                            {
                                entries = [];
                                return false;
                            }
                        }

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        private string ChapterPath(string title) => Path.Combine(_folder, FileNameFor(title) + ".txt");

                        private static string FileNameFor(string title)
                        {
                            string name = "";
                            foreach (char c in title.ToLowerInvariant())
                            {
                                if (char.IsLetterOrDigit(c))
                                {
                                    name += c;
                                }
                                else if (name.Length > 0 && name[^1] != '-')
                                {
                                    name += '-';
                                }
                            }

                            name = name.TrimEnd('-');
                            if (name.Length == 0)
                            {
                                throw new ArgumentException($"\"{title}\" has no letters or digits to name a chapter.");
                            }

                            return name;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the chronicle",
                Prompt = """
                    Add `Export(string path)`, which writes the whole journal as one chronicle anyone can read. Use a StreamWriter in a using declaration. Write the line `The adventurer's chronicle`, then, for each chapter in the contents' order, an empty line, the heading `== CHAPTER ==` and the chapter's entries.

                    The chronicle goes at the path it's given, outside the journal's folder. Inside it, as a .txt file, it would turn up on the contents page as a chapter.

                    Change the top-level statements. Write `Day 5: Lost the road in the fog.` to `Mirefen`, then step 1's two entries to `Ashen Ford`, and export to `chronicle.txt`. Then read the chronicle back with a StreamReader in a using block, printing each line until ReadLine gives back null:

                    ```text
                    The adventurer's chronicle

                    == ashen-ford ==
                    Day 1: Reached the Ashen Ford at dusk.
                    Day 2: The ferryman asks 3 gold for the crossing.

                    == mirefen ==
                    Day 5: Lost the road in the fog.
                    ```
                    """,
                StarterCode = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("Ashen Ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("Ashen Ford", "Day 2: The ferryman asks 3 gold for the crossing.");

                    string[] wanted = ["Ashen Ford", "Mirefen"];
                    foreach (string title in wanted)
                    {
                        if (journal.TryRead(title, out string[] entries))
                        {
                            Console.WriteLine($"{title}:");
                            foreach (string entry in entries)
                            {
                                Console.WriteLine($"  {entry}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"{title}: these pages are still blank.");
                        }
                    }

                    sealed class Journal
                    {
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Write(string title, string entry) => File.AppendAllLines(ChapterPath(title), [entry]);

                        public string[] Read(string title) => File.ReadAllLines(ChapterPath(title));

                        public bool TryRead(string title, out string[] entries)
                        {
                            try
                            {
                                entries = Read(title);
                                return true;
                            }
                            catch (FileNotFoundException)
                            {
                                entries = [];
                                return false;
                            }
                        }

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        private string ChapterPath(string title) => Path.Combine(_folder, FileNameFor(title) + ".txt");

                        private static string FileNameFor(string title)
                        {
                            string name = "";
                            foreach (char c in title.ToLowerInvariant())
                            {
                                if (char.IsLetterOrDigit(c))
                                {
                                    name += c;
                                }
                                else if (name.Length > 0 && name[^1] != '-')
                                {
                                    name += '-';
                                }
                            }

                            name = name.TrimEnd('-');
                            if (name.Length == 0)
                            {
                                throw new ArgumentException($"\"{title}\" has no letters or digits to name a chapter.");
                            }

                            return name;
                        }
                    }
                    """,
                ExpectedOutput = """
                    The adventurer's chronicle

                    == ashen-ford ==
                    Day 1: Reached the Ashen Ford at dusk.
                    Day 2: The ferryman asks 3 gold for the crossing.

                    == mirefen ==
                    Day 5: Lost the road in the fog.
                    """,
                MustContain = ["new StreamWriter(", "new StreamReader(", ".ReadLine()"],
                MustNotContain = ["== ashen"],
                Hint = "writer.WriteLine() with nothing in the brackets writes an empty line. The using declaration flushes and closes the chronicle when Export returns, before anything reads it. In the reading loop, read the first line before while, and the next at the end of the loop's body.",
                Solution = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("Mirefen", "Day 5: Lost the road in the fog.");
                    journal.Write("Ashen Ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("Ashen Ford", "Day 2: The ferryman asks 3 gold for the crossing.");
                    journal.Export("chronicle.txt");

                    using (StreamReader reader = new StreamReader("chronicle.txt"))
                    {
                        string? line = reader.ReadLine();
                        while (line is not null)
                        {
                            Console.WriteLine(line);
                            line = reader.ReadLine();
                        }
                    }

                    sealed class Journal
                    {
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Write(string title, string entry) => File.AppendAllLines(ChapterPath(title), [entry]);

                        public string[] Read(string title) => File.ReadAllLines(ChapterPath(title));

                        public bool TryRead(string title, out string[] entries)
                        {
                            try
                            {
                                entries = Read(title);
                                return true;
                            }
                            catch (FileNotFoundException)
                            {
                                entries = [];
                                return false;
                            }
                        }

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        public void Export(string path)
                        {
                            using StreamWriter writer = new StreamWriter(path);
                            writer.WriteLine("The adventurer's chronicle");
                            foreach (string chapter in Chapters())
                            {
                                writer.WriteLine();
                                writer.WriteLine($"== {chapter} ==");
                                foreach (string entry in Read(chapter))
                                {
                                    writer.WriteLine(entry);
                                }
                            }
                        }

                        private string ChapterPath(string title) => Path.Combine(_folder, FileNameFor(title) + ".txt");

                        private static string FileNameFor(string title)
                        {
                            string name = "";
                            foreach (char c in title.ToLowerInvariant())
                            {
                                if (char.IsLetterOrDigit(c))
                                {
                                    name += c;
                                }
                                else if (name.Length > 0 && name[^1] != '-')
                                {
                                    name += '-';
                                }
                            }

                            name = name.TrimEnd('-');
                            if (name.Length == 0)
                            {
                                throw new ArgumentException($"\"{title}\" has no letters or digits to name a chapter.");
                            }

                            return name;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the bookmark",
                Prompt = """
                    Add a bookmark, so the journal opens where the player left off. It's a binary file, `bookmark.dat` in the journal's folder, which only the program reads:

                    - Two constants, `private const string Signature = "JRNL";` and `private const int Version = 1;`, and a private property `BookmarkPath` that combines the folder with `bookmark.dat`.
                    - `SaveBookmark(string title, int entry)` writes, with a BinaryWriter over File.Create: the signature, the version, the chapter's safe name from FileNameFor, and the entry number.
                    - `TryLoadBookmark(out string chapter, out int entry)` sets the two to `""` and `0` first. Then, in a try block, it reads with a BinaryReader over File.OpenRead. If the signature or the version isn't right, it gives back false; otherwise it reads the chapter and the entry, and gives back true. A missing file throws a FileNotFoundException, and a file too short for what's read throws an EndOfStreamException. Both are IOExceptions, so one `catch (IOException)` gives back false for both.

                    Change the top-level statements. Write step 1's two entries to `Ashen Ford`. Write a method `void ShowBookmark()` after the statements that prints `Open at CHAPTER, entry N: ENTRY` when TryLoadBookmark works, using Read to find the entry, and `No bookmark: the journal opens at the first page.` when it doesn't. Show the bookmark; save it at Ashen Ford, entry 2; show it again; then spoil the file with `File.WriteAllText(Path.Combine("journal", "bookmark.dat"), "Not a bookmark");` and show it a third time:

                    ```text
                    No bookmark: the journal opens at the first page.
                    Open at ashen-ford, entry 2: Day 2: The ferryman asks 3 gold for the crossing.
                    No bookmark: the journal opens at the first page.
                    ```
                    """,
                StarterCode = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("Mirefen", "Day 5: Lost the road in the fog.");
                    journal.Write("Ashen Ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("Ashen Ford", "Day 2: The ferryman asks 3 gold for the crossing.");
                    journal.Export("chronicle.txt");

                    using (StreamReader reader = new StreamReader("chronicle.txt"))
                    {
                        string? line = reader.ReadLine();
                        while (line is not null)
                        {
                            Console.WriteLine(line);
                            line = reader.ReadLine();
                        }
                    }

                    sealed class Journal
                    {
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Write(string title, string entry) => File.AppendAllLines(ChapterPath(title), [entry]);

                        public string[] Read(string title) => File.ReadAllLines(ChapterPath(title));

                        public bool TryRead(string title, out string[] entries)
                        {
                            try
                            {
                                entries = Read(title);
                                return true;
                            }
                            catch (FileNotFoundException)
                            {
                                entries = [];
                                return false;
                            }
                        }

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        public void Export(string path)
                        {
                            using StreamWriter writer = new StreamWriter(path);
                            writer.WriteLine("The adventurer's chronicle");
                            foreach (string chapter in Chapters())
                            {
                                writer.WriteLine();
                                writer.WriteLine($"== {chapter} ==");
                                foreach (string entry in Read(chapter))
                                {
                                    writer.WriteLine(entry);
                                }
                            }
                        }

                        private string ChapterPath(string title) => Path.Combine(_folder, FileNameFor(title) + ".txt");

                        private static string FileNameFor(string title)
                        {
                            string name = "";
                            foreach (char c in title.ToLowerInvariant())
                            {
                                if (char.IsLetterOrDigit(c))
                                {
                                    name += c;
                                }
                                else if (name.Length > 0 && name[^1] != '-')
                                {
                                    name += '-';
                                }
                            }

                            name = name.TrimEnd('-');
                            if (name.Length == 0)
                            {
                                throw new ArgumentException($"\"{title}\" has no letters or digits to name a chapter.");
                            }

                            return name;
                        }
                    }
                    """,
                ExpectedOutput = """
                    No bookmark: the journal opens at the first page.
                    Open at ashen-ford, entry 2: Day 2: The ferryman asks 3 gold for the crossing.
                    No bookmark: the journal opens at the first page.
                    """,
                MustContain = ["new BinaryWriter(", "new BinaryReader(", "ReadInt32()", "catch (IOException)"],
                MustNotContain = ["Open at ashen"],
                Hint = "Read in exactly the order SaveBookmark wrote: ReadString for the signature, ReadInt32 for the version, ReadString for the chapter, ReadInt32 for the entry. Entry 2 is at index 1 of what Read gives back.",
                Solution = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("Ashen Ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("Ashen Ford", "Day 2: The ferryman asks 3 gold for the crossing.");

                    ShowBookmark();
                    journal.SaveBookmark("Ashen Ford", 2);
                    ShowBookmark();
                    File.WriteAllText(Path.Combine("journal", "bookmark.dat"), "Not a bookmark");
                    ShowBookmark();

                    void ShowBookmark()
                    {
                        if (journal.TryLoadBookmark(out string chapter, out int entry))
                        {
                            Console.WriteLine($"Open at {chapter}, entry {entry}: {journal.Read(chapter)[entry - 1]}");
                        }
                        else
                        {
                            Console.WriteLine("No bookmark: the journal opens at the first page.");
                        }
                    }

                    sealed class Journal
                    {
                        private const string Signature = "JRNL";
                        private const int Version = 1;
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        private string BookmarkPath => Path.Combine(_folder, "bookmark.dat");

                        public void Write(string title, string entry) => File.AppendAllLines(ChapterPath(title), [entry]);

                        public string[] Read(string title) => File.ReadAllLines(ChapterPath(title));

                        public bool TryRead(string title, out string[] entries)
                        {
                            try
                            {
                                entries = Read(title);
                                return true;
                            }
                            catch (FileNotFoundException)
                            {
                                entries = [];
                                return false;
                            }
                        }

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        public void Export(string path)
                        {
                            using StreamWriter writer = new StreamWriter(path);
                            writer.WriteLine("The adventurer's chronicle");
                            foreach (string chapter in Chapters())
                            {
                                writer.WriteLine();
                                writer.WriteLine($"== {chapter} ==");
                                foreach (string entry in Read(chapter))
                                {
                                    writer.WriteLine(entry);
                                }
                            }
                        }

                        public void SaveBookmark(string title, int entry)
                        {
                            using BinaryWriter writer = new BinaryWriter(File.Create(BookmarkPath));
                            writer.Write(Signature);
                            writer.Write(Version);
                            writer.Write(FileNameFor(title));
                            writer.Write(entry);
                        }

                        public bool TryLoadBookmark(out string chapter, out int entry)
                        {
                            chapter = "";
                            entry = 0;
                            try
                            {
                                using BinaryReader reader = new BinaryReader(File.OpenRead(BookmarkPath));
                                if (reader.ReadString() != Signature || reader.ReadInt32() != Version)
                                {
                                    return false;
                                }

                                chapter = reader.ReadString();
                                entry = reader.ReadInt32();
                                return true;
                            }
                            catch (IOException)
                            {
                                return false;
                            }
                        }

                        private string ChapterPath(string title) => Path.Combine(_folder, FileNameFor(title) + ".txt");

                        private static string FileNameFor(string title)
                        {
                            string name = "";
                            foreach (char c in title.ToLowerInvariant())
                            {
                                if (char.IsLetterOrDigit(c))
                                {
                                    name += c;
                                }
                                else if (name.Length > 0 && name[^1] != '-')
                                {
                                    name += '-';
                                }
                            }

                            name = name.TrimEnd('-');
                            if (name.Length == 0)
                            {
                                throw new ArgumentException($"\"{title}\" has no letters or digits to name a chapter.");
                            }

                            return name;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: striking an entry, safely",
                Prompt = """
                    Add `Strike(string title, int entryNumber)`, which takes one entry out of a chapter without ever risking the chapter (lesson 4.7.10):

                    - Throw with ArgumentOutOfRangeException.ThrowIfLessThan for a number below 1, before touching the disk. Then read the chapter into a `List<string>`, and throw with ThrowIfGreaterThan for a number above the number of entries.
                    - Remove the entry. Entry 1 is at index 0.
                    - Write the shorter chapter to a temporary file beside it: the chapter's path with the extension changed to `.tmp`.
                    - Swap it in with File.Replace, keeping the old chapter as a backup: the chapter's path with the extension `.bak`. The chapter is there, because Strike has just read it.

                    Chapters still lists only .txt files, so the backup and the bookmark never turn up as chapters.

                    Change the top-level statements to the finished program's. Write step 1's two entries to `Ashen Ford`, then its second entry again, by mistake, then `Day 5: Lost the road in the fog.` to `Mirefen`. Strike Ashen Ford's entry 3. Print the contents as in step 2, then how many entries the backup `ashen-ford.bak` in the `journal` folder holds, and whether `ashen-ford.tmp` is still there:

                    ```text
                    Contents:
                      ashen-ford (2)
                      mirefen (1)
                    Entries in the backup: 3
                    Temporary file left: False
                    ```
                    """,
                StarterCode = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("Ashen Ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("Ashen Ford", "Day 2: The ferryman asks 3 gold for the crossing.");

                    ShowBookmark();
                    journal.SaveBookmark("Ashen Ford", 2);
                    ShowBookmark();
                    File.WriteAllText(Path.Combine("journal", "bookmark.dat"), "Not a bookmark");
                    ShowBookmark();

                    void ShowBookmark()
                    {
                        if (journal.TryLoadBookmark(out string chapter, out int entry))
                        {
                            Console.WriteLine($"Open at {chapter}, entry {entry}: {journal.Read(chapter)[entry - 1]}");
                        }
                        else
                        {
                            Console.WriteLine("No bookmark: the journal opens at the first page.");
                        }
                    }

                    sealed class Journal
                    {
                        private const string Signature = "JRNL";
                        private const int Version = 1;
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        private string BookmarkPath => Path.Combine(_folder, "bookmark.dat");

                        public void Write(string title, string entry) => File.AppendAllLines(ChapterPath(title), [entry]);

                        public string[] Read(string title) => File.ReadAllLines(ChapterPath(title));

                        public bool TryRead(string title, out string[] entries)
                        {
                            try
                            {
                                entries = Read(title);
                                return true;
                            }
                            catch (FileNotFoundException)
                            {
                                entries = [];
                                return false;
                            }
                        }

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        public void Export(string path)
                        {
                            using StreamWriter writer = new StreamWriter(path);
                            writer.WriteLine("The adventurer's chronicle");
                            foreach (string chapter in Chapters())
                            {
                                writer.WriteLine();
                                writer.WriteLine($"== {chapter} ==");
                                foreach (string entry in Read(chapter))
                                {
                                    writer.WriteLine(entry);
                                }
                            }
                        }

                        public void SaveBookmark(string title, int entry)
                        {
                            using BinaryWriter writer = new BinaryWriter(File.Create(BookmarkPath));
                            writer.Write(Signature);
                            writer.Write(Version);
                            writer.Write(FileNameFor(title));
                            writer.Write(entry);
                        }

                        public bool TryLoadBookmark(out string chapter, out int entry)
                        {
                            chapter = "";
                            entry = 0;
                            try
                            {
                                using BinaryReader reader = new BinaryReader(File.OpenRead(BookmarkPath));
                                if (reader.ReadString() != Signature || reader.ReadInt32() != Version)
                                {
                                    return false;
                                }

                                chapter = reader.ReadString();
                                entry = reader.ReadInt32();
                                return true;
                            }
                            catch (IOException)
                            {
                                return false;
                            }
                        }

                        private string ChapterPath(string title) => Path.Combine(_folder, FileNameFor(title) + ".txt");

                        private static string FileNameFor(string title)
                        {
                            string name = "";
                            foreach (char c in title.ToLowerInvariant())
                            {
                                if (char.IsLetterOrDigit(c))
                                {
                                    name += c;
                                }
                                else if (name.Length > 0 && name[^1] != '-')
                                {
                                    name += '-';
                                }
                            }

                            name = name.TrimEnd('-');
                            if (name.Length == 0)
                            {
                                throw new ArgumentException($"\"{title}\" has no letters or digits to name a chapter.");
                            }

                            return name;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Contents:
                      ashen-ford (2)
                      mirefen (1)
                    Entries in the backup: 3
                    Temporary file left: False
                    """,
                MustContain = ["File.Replace(", "\".tmp\"", "\".bak\"", "ThrowIfGreaterThan("],
                MustNotContain = ["backup: 3"],
                Hint = "List<string> entries = [.. File.ReadAllLines(path)]; makes a list you can change, and RemoveAt(entryNumber - 1) takes the entry out. Path.ChangeExtension(path, \".tmp\") gives the temporary file's path. In the top-level statements, build the backup's path with Path.Combine(\"journal\", \"ashen-ford.bak\").",
                Solution = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("Ashen Ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("Ashen Ford", "Day 2: The ferryman asks 3 gold for the crossing.");
                    journal.Write("Ashen Ford", "Day 2: The ferryman asks 3 gold for the crossing.");
                    journal.Write("Mirefen", "Day 5: Lost the road in the fog.");
                    journal.Strike("Ashen Ford", 3);

                    Console.WriteLine("Contents:");
                    foreach (string chapter in journal.Chapters())
                    {
                        Console.WriteLine($"  {chapter} ({journal.Read(chapter).Length})");
                    }

                    string backup = Path.Combine("journal", "ashen-ford.bak");
                    Console.WriteLine($"Entries in the backup: {File.ReadAllLines(backup).Length}");
                    Console.WriteLine($"Temporary file left: {File.Exists(Path.Combine("journal", "ashen-ford.tmp"))}");

                    sealed class Journal
                    {
                        private const string Signature = "JRNL";
                        private const int Version = 1;
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        private string BookmarkPath => Path.Combine(_folder, "bookmark.dat");

                        public void Write(string title, string entry) => File.AppendAllLines(ChapterPath(title), [entry]);

                        public string[] Read(string title) => File.ReadAllLines(ChapterPath(title));

                        public bool TryRead(string title, out string[] entries)
                        {
                            try
                            {
                                entries = Read(title);
                                return true;
                            }
                            catch (FileNotFoundException)
                            {
                                entries = [];
                                return false;
                            }
                        }

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        public void Export(string path)
                        {
                            using StreamWriter writer = new StreamWriter(path);
                            writer.WriteLine("The adventurer's chronicle");
                            foreach (string chapter in Chapters())
                            {
                                writer.WriteLine();
                                writer.WriteLine($"== {chapter} ==");
                                foreach (string entry in Read(chapter))
                                {
                                    writer.WriteLine(entry);
                                }
                            }
                        }

                        public void SaveBookmark(string title, int entry)
                        {
                            using BinaryWriter writer = new BinaryWriter(File.Create(BookmarkPath));
                            writer.Write(Signature);
                            writer.Write(Version);
                            writer.Write(FileNameFor(title));
                            writer.Write(entry);
                        }

                        public bool TryLoadBookmark(out string chapter, out int entry)
                        {
                            chapter = "";
                            entry = 0;
                            try
                            {
                                using BinaryReader reader = new BinaryReader(File.OpenRead(BookmarkPath));
                                if (reader.ReadString() != Signature || reader.ReadInt32() != Version)
                                {
                                    return false;
                                }

                                chapter = reader.ReadString();
                                entry = reader.ReadInt32();
                                return true;
                            }
                            catch (IOException)
                            {
                                return false;
                            }
                        }

                        public void Strike(string title, int entryNumber)
                        {
                            ArgumentOutOfRangeException.ThrowIfLessThan(entryNumber, 1);
                            string path = ChapterPath(title);
                            List<string> entries = [.. File.ReadAllLines(path)];
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(entryNumber, entries.Count);
                            entries.RemoveAt(entryNumber - 1);

                            string temporary = Path.ChangeExtension(path, ".tmp");
                            File.WriteAllLines(temporary, entries);
                            File.Replace(temporary, path, Path.ChangeExtension(path, ".bak"));
                        }

                        private string ChapterPath(string title) => Path.Combine(_folder, FileNameFor(title) + ".txt");

                        private static string FileNameFor(string title)
                        {
                            string name = "";
                            foreach (char c in title.ToLowerInvariant())
                            {
                                if (char.IsLetterOrDigit(c))
                                {
                                    name += c;
                                }
                                else if (name.Length > 0 && name[^1] != '-')
                                {
                                    name += '-';
                                }
                            }

                            name = name.TrimEnd('-');
                            if (name.Length == 0)
                            {
                                throw new ArgumentException($"\"{title}\" has no letters or digits to name a chapter.");
                            }

                            return name;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.7.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: tests, each in a fresh folder",
                Prompt = """
                    Now prove it all. Add `using Xunit;` under the comment, and after Journal a test class `public class JournalTests : IDisposable`:

                    - `private const string Folder = "test-journal";` and a field `_journal`, made by a field initializer with `new Journal(Folder)`, so every test gets a new journal and a folder that exists.
                    - Teardown: `Dispose` deletes the folder with `Directory.Delete(Folder, recursive: true)`, so whatever one test writes is gone before the next.

                    Then these tests, in this order:

                    1. `Entries_come_back_in_the_order_they_were_written`: two entries to `Ashen Ford`; Read gives back both, in order.
                    2. `The_contents_are_sorted`: write to `Mirefen`, then to `Ashen Ford`; Chapters is `ashen-ford`, then `mirefen`.
                    3. `A_typed_title_stays_inside_the_journal`: write to `../Mirefen: Day 9`; the only chapter is `mirefen-day-9`.
                    4. `A_title_with_no_letters_is_refused`: writing to `???` throws an ArgumentException.
                    5. `A_missing_chapter_reads_as_blank`: TryRead of `Mirefen` gives back false and an empty array.
                    6. `Striking_an_entry_keeps_a_backup`: the same entry twice to `Ashen Ford`, then strike entry 2; one entry is left, and `ashen-ford.bak` in the test folder holds 2.
                    7. `A_bookmark_comes_back`: save a bookmark at `Ashen Ford`, entry 2; TryLoadBookmark gives back true, `ashen-ford` and 2.
                    8. `A_foreign_bookmark_is_ignored`: write `Not a bookmark` into `bookmark.dat` in the test folder; TryLoadBookmark gives back false.

                    The top-level statements stay as they are, so the Run button still runs the journal. The checks run the tests, as the Test button does, and the finished project's report says:

                    ```text
                    Passed: JournalTests.Entries_come_back_in_the_order_they_were_written
                    Passed: JournalTests.The_contents_are_sorted
                    Passed: JournalTests.A_typed_title_stays_inside_the_journal
                    Passed: JournalTests.A_title_with_no_letters_is_refused
                    Passed: JournalTests.A_missing_chapter_reads_as_blank
                    Passed: JournalTests.Striking_an_entry_keeps_a_backup
                    Passed: JournalTests.A_bookmark_comes_back
                    Passed: JournalTests.A_foreign_bookmark_is_ignored
                    ```
                    """,
                StarterCode = """
                    // The adventurer's journal
                    Journal journal = new Journal("journal");
                    journal.Write("Ashen Ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("Ashen Ford", "Day 2: The ferryman asks 3 gold for the crossing.");
                    journal.Write("Ashen Ford", "Day 2: The ferryman asks 3 gold for the crossing.");
                    journal.Write("Mirefen", "Day 5: Lost the road in the fog.");
                    journal.Strike("Ashen Ford", 3);

                    Console.WriteLine("Contents:");
                    foreach (string chapter in journal.Chapters())
                    {
                        Console.WriteLine($"  {chapter} ({journal.Read(chapter).Length})");
                    }

                    string backup = Path.Combine("journal", "ashen-ford.bak");
                    Console.WriteLine($"Entries in the backup: {File.ReadAllLines(backup).Length}");
                    Console.WriteLine($"Temporary file left: {File.Exists(Path.Combine("journal", "ashen-ford.tmp"))}");

                    sealed class Journal
                    {
                        private const string Signature = "JRNL";
                        private const int Version = 1;
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        private string BookmarkPath => Path.Combine(_folder, "bookmark.dat");

                        public void Write(string title, string entry) => File.AppendAllLines(ChapterPath(title), [entry]);

                        public string[] Read(string title) => File.ReadAllLines(ChapterPath(title));

                        public bool TryRead(string title, out string[] entries)
                        {
                            try
                            {
                                entries = Read(title);
                                return true;
                            }
                            catch (FileNotFoundException)
                            {
                                entries = [];
                                return false;
                            }
                        }

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        public void Export(string path)
                        {
                            using StreamWriter writer = new StreamWriter(path);
                            writer.WriteLine("The adventurer's chronicle");
                            foreach (string chapter in Chapters())
                            {
                                writer.WriteLine();
                                writer.WriteLine($"== {chapter} ==");
                                foreach (string entry in Read(chapter))
                                {
                                    writer.WriteLine(entry);
                                }
                            }
                        }

                        public void SaveBookmark(string title, int entry)
                        {
                            using BinaryWriter writer = new BinaryWriter(File.Create(BookmarkPath));
                            writer.Write(Signature);
                            writer.Write(Version);
                            writer.Write(FileNameFor(title));
                            writer.Write(entry);
                        }

                        public bool TryLoadBookmark(out string chapter, out int entry)
                        {
                            chapter = "";
                            entry = 0;
                            try
                            {
                                using BinaryReader reader = new BinaryReader(File.OpenRead(BookmarkPath));
                                if (reader.ReadString() != Signature || reader.ReadInt32() != Version)
                                {
                                    return false;
                                }

                                chapter = reader.ReadString();
                                entry = reader.ReadInt32();
                                return true;
                            }
                            catch (IOException)
                            {
                                return false;
                            }
                        }

                        public void Strike(string title, int entryNumber)
                        {
                            ArgumentOutOfRangeException.ThrowIfLessThan(entryNumber, 1);
                            string path = ChapterPath(title);
                            List<string> entries = [.. File.ReadAllLines(path)];
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(entryNumber, entries.Count);
                            entries.RemoveAt(entryNumber - 1);

                            string temporary = Path.ChangeExtension(path, ".tmp");
                            File.WriteAllLines(temporary, entries);
                            File.Replace(temporary, path, Path.ChangeExtension(path, ".bak"));
                        }

                        private string ChapterPath(string title) => Path.Combine(_folder, FileNameFor(title) + ".txt");

                        private static string FileNameFor(string title)
                        {
                            string name = "";
                            foreach (char c in title.ToLowerInvariant())
                            {
                                if (char.IsLetterOrDigit(c))
                                {
                                    name += c;
                                }
                                else if (name.Length > 0 && name[^1] != '-')
                                {
                                    name += '-';
                                }
                            }

                            name = name.TrimEnd('-');
                            if (name.Length == 0)
                            {
                                throw new ArgumentException($"\"{title}\" has no letters or digits to name a chapter.");
                            }

                            return name;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: JournalTests.Entries_come_back_in_the_order_they_were_written
                    Passed: JournalTests.The_contents_are_sorted
                    Passed: JournalTests.A_typed_title_stays_inside_the_journal
                    Passed: JournalTests.A_title_with_no_letters_is_refused
                    Passed: JournalTests.A_missing_chapter_reads_as_blank
                    Passed: JournalTests.Striking_an_entry_keeps_a_backup
                    Passed: JournalTests.A_bookmark_comes_back
                    Passed: JournalTests.A_foreign_bookmark_is_ignored
                    """,
                MustContain = ["using Xunit;", "public class JournalTests : IDisposable", "Directory.Delete(", "[Fact]"],
                Hint = "Assert.Single gives back the one item it found, so Assert.Equal(\"mirefen-day-9\", Assert.Single(_journal.Chapters())) checks both at once. Without the Dispose, the third test would find the first two tests' chapters still in the folder.",
                Solution = """
                    // The adventurer's journal
                    using Xunit;

                    Journal journal = new Journal("journal");
                    journal.Write("Ashen Ford", "Day 1: Reached the Ashen Ford at dusk.");
                    journal.Write("Ashen Ford", "Day 2: The ferryman asks 3 gold for the crossing.");
                    journal.Write("Ashen Ford", "Day 2: The ferryman asks 3 gold for the crossing.");
                    journal.Write("Mirefen", "Day 5: Lost the road in the fog.");
                    journal.Strike("Ashen Ford", 3);

                    Console.WriteLine("Contents:");
                    foreach (string chapter in journal.Chapters())
                    {
                        Console.WriteLine($"  {chapter} ({journal.Read(chapter).Length})");
                    }

                    string backup = Path.Combine("journal", "ashen-ford.bak");
                    Console.WriteLine($"Entries in the backup: {File.ReadAllLines(backup).Length}");
                    Console.WriteLine($"Temporary file left: {File.Exists(Path.Combine("journal", "ashen-ford.tmp"))}");

                    sealed class Journal
                    {
                        private const string Signature = "JRNL";
                        private const int Version = 1;
                        private readonly string _folder;

                        public Journal(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        private string BookmarkPath => Path.Combine(_folder, "bookmark.dat");

                        public void Write(string title, string entry) => File.AppendAllLines(ChapterPath(title), [entry]);

                        public string[] Read(string title) => File.ReadAllLines(ChapterPath(title));

                        public bool TryRead(string title, out string[] entries)
                        {
                            try
                            {
                                entries = Read(title);
                                return true;
                            }
                            catch (FileNotFoundException)
                            {
                                entries = [];
                                return false;
                            }
                        }

                        public List<string> Chapters()
                        {
                            List<string> chapters = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                chapters.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            chapters.Sort();
                            return chapters;
                        }

                        public void Export(string path)
                        {
                            using StreamWriter writer = new StreamWriter(path);
                            writer.WriteLine("The adventurer's chronicle");
                            foreach (string chapter in Chapters())
                            {
                                writer.WriteLine();
                                writer.WriteLine($"== {chapter} ==");
                                foreach (string entry in Read(chapter))
                                {
                                    writer.WriteLine(entry);
                                }
                            }
                        }

                        public void SaveBookmark(string title, int entry)
                        {
                            using BinaryWriter writer = new BinaryWriter(File.Create(BookmarkPath));
                            writer.Write(Signature);
                            writer.Write(Version);
                            writer.Write(FileNameFor(title));
                            writer.Write(entry);
                        }

                        public bool TryLoadBookmark(out string chapter, out int entry)
                        {
                            chapter = "";
                            entry = 0;
                            try
                            {
                                using BinaryReader reader = new BinaryReader(File.OpenRead(BookmarkPath));
                                if (reader.ReadString() != Signature || reader.ReadInt32() != Version)
                                {
                                    return false;
                                }

                                chapter = reader.ReadString();
                                entry = reader.ReadInt32();
                                return true;
                            }
                            catch (IOException)
                            {
                                return false;
                            }
                        }

                        public void Strike(string title, int entryNumber)
                        {
                            ArgumentOutOfRangeException.ThrowIfLessThan(entryNumber, 1);
                            string path = ChapterPath(title);
                            List<string> entries = [.. File.ReadAllLines(path)];
                            ArgumentOutOfRangeException.ThrowIfGreaterThan(entryNumber, entries.Count);
                            entries.RemoveAt(entryNumber - 1);

                            string temporary = Path.ChangeExtension(path, ".tmp");
                            File.WriteAllLines(temporary, entries);
                            File.Replace(temporary, path, Path.ChangeExtension(path, ".bak"));
                        }

                        private string ChapterPath(string title) => Path.Combine(_folder, FileNameFor(title) + ".txt");

                        private static string FileNameFor(string title)
                        {
                            string name = "";
                            foreach (char c in title.ToLowerInvariant())
                            {
                                if (char.IsLetterOrDigit(c))
                                {
                                    name += c;
                                }
                                else if (name.Length > 0 && name[^1] != '-')
                                {
                                    name += '-';
                                }
                            }

                            name = name.TrimEnd('-');
                            if (name.Length == 0)
                            {
                                throw new ArgumentException($"\"{title}\" has no letters or digits to name a chapter.");
                            }

                            return name;
                        }
                    }

                    public class JournalTests : IDisposable
                    {
                        private const string Folder = "test-journal";
                        private readonly Journal _journal = new Journal(Folder);

                        [Fact]
                        public void Entries_come_back_in_the_order_they_were_written()
                        {
                            _journal.Write("Ashen Ford", "Day 1: Reached the ford.");
                            _journal.Write("Ashen Ford", "Day 2: Paid the ferryman.");

                            string[] expected = ["Day 1: Reached the ford.", "Day 2: Paid the ferryman."];
                            Assert.Equal(expected, _journal.Read("Ashen Ford"));
                        }

                        [Fact]
                        public void The_contents_are_sorted()
                        {
                            _journal.Write("Mirefen", "Day 5: Fog.");
                            _journal.Write("Ashen Ford", "Day 1: Dusk.");

                            string[] expected = ["ashen-ford", "mirefen"];
                            Assert.Equal(expected, _journal.Chapters());
                        }

                        [Fact]
                        public void A_typed_title_stays_inside_the_journal()
                        {
                            _journal.Write("../Mirefen: Day 9", "Fog.");

                            Assert.Equal("mirefen-day-9", Assert.Single(_journal.Chapters()));
                        }

                        [Fact]
                        public void A_title_with_no_letters_is_refused()
                        {
                            Assert.Throws<ArgumentException>(() => _journal.Write("???", "Lost."));
                        }

                        [Fact]
                        public void A_missing_chapter_reads_as_blank()
                        {
                            Assert.False(_journal.TryRead("Mirefen", out string[] entries));
                            Assert.Empty(entries);
                        }

                        [Fact]
                        public void Striking_an_entry_keeps_a_backup()
                        {
                            _journal.Write("Ashen Ford", "Day 1: Dusk.");
                            _journal.Write("Ashen Ford", "Day 1: Dusk.");

                            _journal.Strike("Ashen Ford", 2);

                            Assert.Single(_journal.Read("Ashen Ford"));
                            Assert.Equal(2, File.ReadAllLines(Path.Combine(Folder, "ashen-ford.bak")).Length);
                        }

                        [Fact]
                        public void A_bookmark_comes_back()
                        {
                            _journal.SaveBookmark("Ashen Ford", 2);

                            Assert.True(_journal.TryLoadBookmark(out string chapter, out int entry));
                            Assert.Equal("ashen-ford", chapter);
                            Assert.Equal(2, entry);
                        }

                        [Fact]
                        public void A_foreign_bookmark_is_ignored()
                        {
                            File.WriteAllText(Path.Combine(Folder, "bookmark.dat"), "Not a bookmark");

                            Assert.False(_journal.TryLoadBookmark(out _, out _));
                        }

                        public void Dispose()
                        {
                            Directory.Delete(Folder, recursive: true);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.7.11.d1",
                Prompt = """
                    The quest log should keep every note, but each quest shows only its last one: the miller's request is lost. Find out why, and fix it so it prints:

                    ```text
                    Z04-Q011:
                      Took the miller's request.
                      Found the dog by the weir.
                    Z04-Q012:
                      Heard of wolves on the east road.
                    ```
                    """,
                BrokenCode = """
                    // The quest log
                    QuestLog log = new QuestLog("quests");
                    log.Note("Z04-Q011", "Took the miller's request.");
                    log.Note("Z04-Q012", "Heard of wolves on the east road.");
                    log.Note("Z04-Q011", "Found the dog by the weir.");

                    foreach (string quest in log.Quests())
                    {
                        Console.WriteLine($"{quest}:");
                        foreach (string note in log.Notes(quest))
                        {
                            Console.WriteLine($"  {note}");
                        }
                    }

                    sealed class QuestLog
                    {
                        private readonly string _folder;

                        public QuestLog(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Note(string quest, string note) => File.WriteAllLines(PathFor(quest), [note]);

                        public string[] Notes(string quest) => File.ReadAllLines(PathFor(quest));

                        public List<string> Quests()
                        {
                            List<string> quests = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                quests.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            quests.Sort();
                            return quests;
                        }

                        private string PathFor(string quest) => Path.Combine(_folder, quest + ".txt");
                    }
                    """,
                ExpectedOutput = """
                    Z04-Q011:
                      Took the miller's request.
                      Found the dog by the weir.
                    Z04-Q012:
                      Heard of wolves on the east road.
                    """,
                Hint = "Which File method keeps what's already in the file? WriteAllLines makes the file again from nothing every time it's called.",
                Solution = """
                    // The quest log
                    QuestLog log = new QuestLog("quests");
                    log.Note("Z04-Q011", "Took the miller's request.");
                    log.Note("Z04-Q012", "Heard of wolves on the east road.");
                    log.Note("Z04-Q011", "Found the dog by the weir.");

                    foreach (string quest in log.Quests())
                    {
                        Console.WriteLine($"{quest}:");
                        foreach (string note in log.Notes(quest))
                        {
                            Console.WriteLine($"  {note}");
                        }
                    }

                    sealed class QuestLog
                    {
                        private readonly string _folder;

                        public QuestLog(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Note(string quest, string note) => File.AppendAllLines(PathFor(quest), [note]);

                        public string[] Notes(string quest) => File.ReadAllLines(PathFor(quest));

                        public List<string> Quests()
                        {
                            List<string> quests = [];
                            foreach (string file in Directory.GetFiles(_folder, "*.txt"))
                            {
                                quests.Add(Path.GetFileNameWithoutExtension(file));
                            }

                            quests.Sort();
                            return quests;
                        }

                        private string PathFor(string quest) => Path.Combine(_folder, quest + ".txt");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.7.11.d2",
                Prompt = """
                    This program saves a bookmark and loads it straight back, but it always says there's no bookmark. Nothing crashes, and the file is there. Find out why, and fix it so it prints:

                    ```text
                    Open at Mirefen, entry 4.
                    ```
                    """,
                BrokenCode = """
                    // The bookmark
                    Bookmark.Save("Mirefen", 4);

                    if (Bookmark.TryLoad(out string chapter, out int entry))
                    {
                        Console.WriteLine($"Open at {chapter}, entry {entry}.");
                    }
                    else
                    {
                        Console.WriteLine("No bookmark: open at the first page.");
                    }

                    static class Bookmark
                    {
                        private const string FileName = "bookmark.dat";
                        private const string Signature = "JRNL";

                        public static void Save(string chapter, int entry)
                        {
                            using BinaryWriter writer = new BinaryWriter(File.Create(FileName));
                            writer.Write(Signature);
                            writer.Write(chapter);
                            writer.Write(entry);
                        }

                        public static bool TryLoad(out string chapter, out int entry)
                        {
                            chapter = "";
                            entry = 0;
                            try
                            {
                                using BinaryReader reader = new BinaryReader(File.OpenRead(FileName));
                                if (reader.ReadString() != Signature)
                                {
                                    return false;
                                }

                                entry = reader.ReadInt32();
                                chapter = reader.ReadString();
                                return true;
                            }
                            catch (IOException)
                            {
                                return false;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Open at Mirefen, entry 4.",
                Hint = "A BinaryReader has to read the same types, in the same order, as the BinaryWriter wrote them. Compare Save with TryLoad, line by line. What does ReadInt32 find where Save wrote the chapter?",
                Solution = """
                    // The bookmark
                    Bookmark.Save("Mirefen", 4);

                    if (Bookmark.TryLoad(out string chapter, out int entry))
                    {
                        Console.WriteLine($"Open at {chapter}, entry {entry}.");
                    }
                    else
                    {
                        Console.WriteLine("No bookmark: open at the first page.");
                    }

                    static class Bookmark
                    {
                        private const string FileName = "bookmark.dat";
                        private const string Signature = "JRNL";

                        public static void Save(string chapter, int entry)
                        {
                            using BinaryWriter writer = new BinaryWriter(File.Create(FileName));
                            writer.Write(Signature);
                            writer.Write(chapter);
                            writer.Write(entry);
                        }

                        public static bool TryLoad(out string chapter, out int entry)
                        {
                            chapter = "";
                            entry = 0;
                            try
                            {
                                using BinaryReader reader = new BinaryReader(File.OpenRead(FileName));
                                if (reader.ReadString() != Signature)
                                {
                                    return false;
                                }

                                chapter = reader.ReadString();
                                entry = reader.ReadInt32();
                                return true;
                            }
                            catch (IOException)
                            {
                                return false;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does Chapters look only for files matching *.txt?",
                null,
                ["So the bookmark, the backups and any temporary file in the same folder are never taken for chapters", "Because Directory.GetFiles can't list any other kind of file", "So that the chapters come back sorted", "Because a .txt file can only hold one chapter"],
                0,
                "The journal's folder holds more than chapters: bookmark.dat, .bak backups and, for a moment, a .tmp file. The pattern keeps the contents page to the chapters. Sorting is a separate job."),
            new QuizQuestion(
                "Why does every chapter's path go through ChapterPath, and so through FileNameFor?",
                null,
                ["So no method can skip the rule that makes a title safe", "Because Path.Combine only works inside a private method", "So the files are written faster", "Because Write and Read can't use Path.Combine themselves"],
                0,
                "With one place for paths, the rule is applied every time. If each method built its own path, one of them would one day forget, and a title such as ../../settings would reach outside the folder."),
            new QuizQuestion(
                "Strike writes ashen-ford.tmp, then calls File.Replace. What is lost if the game stops while the .tmp file is half written?",
                null,
                ["Nothing: ashen-ford.txt hasn't been touched yet", "The whole chapter", "Only the entry being struck", "The backup from the last strike, and the chapter with it"],
                0,
                "The old chapter stays whole until the new one is complete, because only File.Replace changes it. A half-written .tmp file left behind can simply be deleted."),
            new QuizQuestion(
                "Why does JournalTests delete its folder in Dispose?",
                null,
                ["The tests share one folder on the disk, so files one test writes would still be there for the next", "xUnit refuses a test class that doesn't", "Journal's constructor throws if the folder already exists", "To make each test run faster"],
                0,
                "xUnit makes a new test object for each test, but the disk isn't new. Directory.CreateDirectory is happy when the folder exists, so without teardown the next test would start with the last one's chapters."),
            new QuizQuestion(
                "Why does Export write the chronicle outside the journal's folder?",
                null,
                ["Inside it, as a .txt file, it would turn up on the contents page as a chapter", "A StreamWriter can't write inside a folder", "So the chronicle is written in binary", "Because Export can't use Path.Combine"],
                0,
                "Chapters takes every .txt file in the folder for a chapter, so a chronicle there would list itself the next time the journal was exported."),
        ],
        RecapCards =
        [
            new RecapCard("4.7.11.c1", "How does the adventurer's journal keep its chapters on the disk?", "One text file for each chapter in the journal's folder, one entry on each line, added to the end with AppendAllLines."),
            new RecapCard("4.7.11.c2", "How does the journal stop a typed title from reaching outside its folder?", "FileNameFor keeps only letters and digits, with a hyphen for anything else, and every path is built from it in one place, ChapterPath."),
            new RecapCard("4.7.11.c3", "How does Strike change a chapter without risking it?", "It writes the shorter chapter to a .tmp file, then File.Replace swaps it in and keeps the old chapter as a .bak backup."),
            new RecapCard("4.7.11.c4", "How do tests that write files stay apart?", "Each test gets a new object in a test folder, and teardown, in Dispose, deletes the folder after every test."),
        ],
    };
}
