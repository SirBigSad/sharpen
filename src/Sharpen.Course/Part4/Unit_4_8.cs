namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 4.8, Serialization: turning objects into text and back, one idea a lesson. A homemade format first, and why it
/// breaks; JSON as a format, written by hand; JsonSerializer, which keeps unit 2.3's promise to save public properties;
/// JsonSerializerOptions for indenting, naming policies and enums as names; the attributes that shape one property;
/// records and collections, and the round trip; record cases saved with [JsonPolymorphic] and [JsonDerivedType], which
/// is where typeof is taught; converters of your own; JsonNode and JsonDocument, for JSON without a class and for
/// migrating old saves; XML with XDocument; and CSV by hand, with Split, string.Join and a reader for quoted fields,
/// ending with the game's save system. It's for someone who has finished Parts 1 to 3 and units 4.1 to 4.7. Every check
/// runs in a fresh, empty folder, so a program that reads a file writes it first. No checked program prints a
/// Dictionary's JSON (only a SortedDictionary's), an exception's Message from .NET or a stack trace, a double, or text
/// that JsonSerializer escapes (apostrophes, ampersands, angle brackets, plus signs or letters outside plain English),
/// so every program prints the same thing on every device. Source-generated JSON waits for unit 14.6.
/// </summary>
internal static class Unit_4_8
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        SerializationObjectsToTextAndBack(),
        JsonTheFormat(),
        JsonSerializerSavingAndLoading(),
        OptionsIndentingNamesAndEnums(),
        AttributesThatShapeJson(),
        RecordsAndCollectionsInJson(),
        OneTypeManyKindsPolymorphicJson(),
        CustomConverters(),
        JsonWithoutAClass(),
        XmlWithXDocument(),
        CsvRowsOfValues(),
        ProjectSavingTheGame(),
    ];

    private static LessonContent SerializationObjectsToTextAndBack() => new()
    {
        LessonId = "4.8.1",
        Concept = """
            Lesson 4.7.2 saved Ayla as `Ayla|5|120`, and lesson 4.7.9 as 13 bytes. Both did the same job: they took a hero who lived in memory and turned her into something a file can hold. That job has a name.

            **Serialization** is turning an object into text or bytes that can be saved or sent. **Deserialization** is turning saved text or bytes back into an object. They always come as a pair: whatever one writes, the other must be able to read.

            **Why you'd want it.** Emberfall's hero is an object: a name, a level, a purse of gold, a bag, a list of quests. The object lives only while the game runs. To keep it until tomorrow, the game serializes it into a save file at the inn, and deserializes it when the player chooses Continue.

            Think of a travelling theatre. The stage can't go on the road as it stands, so the crew takes it apart and packs it into crates, every piece in its place, with a list on each lid. In the next town another crew follows the lists, and the stage goes up again exactly as it was. Packing is serialization, unpacking is deserialization, and the lists on the lids are the format.

            **The smallest program:**

            ```
            Hero ayla = new Hero("Ayla", 5, 120);
            string text = ToText(ayla);
            Console.WriteLine(text);

            Hero loaded = FromText(text);
            Console.WriteLine($"{loaded.Name} is level {loaded.Level} with {loaded.Gold} gold.");

            string ToText(Hero hero) => $"{hero.Name}|{hero.Level}|{hero.Gold}";

            Hero FromText(string line)
            {
                string[] parts = line.Split('|');
                return new Hero(parts[0], int.Parse(parts[1]), int.Parse(parts[2]));
            }

            record Hero(string Name, int Level, int Gold);
            ```

            ```text
            Ayla|5|120
            Ayla is level 5 with 120 gold.
            ```

            **Piece by piece:**

            - ToText serializes: it writes each of the hero's values as text, in a fixed order, with a `|` between them.
            - FromText deserializes: it splits the text at each `|` (lesson 1.9.5), parses the numbers, and makes a new Hero from the pieces.
            - loaded is a new object, not ayla. It was built from the text alone, because the text is all a file can keep.
            - Hero is a positional record (lesson 2.12.2), so a whole hero is one line, and it's easy to print and compare.

            **The format is a promise.** Which values, in what order, with what between them, and how numbers are written: together, that's the format, and ToText and FromText must keep to the same one. Write them side by side, so a change to one is a change to both.

            **Where it goes wrong.** A homemade format like this one has weak spots, and every one of them has caught out real games:

            - A separator inside a value. A hero called `Bram|the Bold` is saved as `Bram|the Bold|3|40`, which splits into four pieces, not three.
            - The order is the only label. Nothing in `5|120` says which number is the level, so swap two values in one of the methods and you get a level 120 hero, with no error at all.
            - Change breaks old saves. Add the hero's class to the format, and every save written before has one piece too few.
            - Lists inside lists. A bag of items needs a second separator, an item with parts needs a third, and so on.

            Lesson 4.8.2 brings a format that deals with all four, called JSON, and lesson 4.8.3 hands the whole job to .NET.

            **The rules:**

            1. Serialize and deserialize as a pair, in one place, with the same format.
            2. Save every value needed to build the object again, and nothing the program can work out for itself.
            3. Deserializing makes a new object from the text alone.
            4. Choose a separator that can't appear in the values.

            **Common mistakes:**

            - Reading the pieces in a different order from the one they were written in. It compiles and runs, and gives a wrong hero.
            - Forgetting to parse: `int level = parts[1];` is **CS0029**, Cannot implicitly convert type 'string' to 'int'.
            - Text with too few pieces, such as a save from before the format changed: `parts[2]` throws an IndexOutOfRangeException.
            - Text that isn't a number where a number belongs: int.Parse throws a FormatException.
            """,
        UnderTheHood = """
            **Why an object can't just be copied into a file.** In memory, a hero is a block of bytes on the heap (lesson 2.11.2), and a variable holds a reference to it. A hero with a bag holds a reference to the bag, which is somewhere else on the heap. Those references are places in this run's memory. Written to a file, tomorrow they'd point at nothing. Serialization follows the references and writes out the values themselves, so the text holds everything and depends on nothing.

            **Text or bytes.** Lesson 4.7.9's BinaryWriter was serialization too, into bytes. Bytes are small and quick, but only a program that knows the layout can read them. Text is bigger, but a person can open it, read it and even mend it, which is why the rest of this unit saves games as text.

            **A new object, the same values.** Deserializing never brings the old object back: it builds a new one that holds the same values. For a record, == compares the values (lesson 2.12.4), so `loaded == ayla` is true, although they're two separate objects on the heap.

            **What to leave out.** Anything the game can work out again, such as a hero's maximum health from her level, stays out of the save. If it went in, a save from before a change to the rule would carry the old answer, and the two could disagree.
            """,
        Examples =
        [
            new WorkedExample(
                "Packing and unpacking a hero",
                """
                Hero ayla = new Hero("Ayla", 5, 120);
                string text = ToText(ayla);
                Console.WriteLine(text);

                Hero loaded = FromText(text);
                Console.WriteLine($"{loaded.Name} is level {loaded.Level} with {loaded.Gold} gold.");

                string ToText(Hero hero) => $"{hero.Name}|{hero.Level}|{hero.Gold}";

                Hero FromText(string line)
                {
                    string[] parts = line.Split('|');
                    return new Hero(parts[0], int.Parse(parts[1]), int.Parse(parts[2]));
                }

                record Hero(string Name, int Level, int Gold);
                """,
                """
                This prints:

                ```text
                Ayla|5|120
                Ayla is level 5 with 120 gold.
                ```

                The program from the Concept. ToText turns the hero into one line of text: the name, the level and the gold, in that order, with a `|` between each. FromText takes the line apart in the same order: piece 0 is the name, piece 1 the level, piece 2 the gold, and int.Parse turns the two numbers back into ints.

                The second line is printed from loaded, a hero made from nothing but the text.

                **Try this:** give the record a fourth value, `int Health`. The compiler points at both `new Hero` calls, the one in FromText included, but not at ToText, which still compiles without the health. Nothing reminds you to write it, so add it to ToText yourself, and read it in FromText from piece 3.
                """),
            new WorkedExample(
                "A save that lasts",
                """
                Hero bram = new Hero("Bram", 3, 40);
                File.WriteAllText("hero.txt", HeroText.ToText(bram));

                Hero loaded = HeroText.FromText(File.ReadAllText("hero.txt"));
                Console.WriteLine(loaded);
                Console.WriteLine(loaded == bram);

                static class HeroText
                {
                    public static string ToText(Hero hero) => $"{hero.Name}|{hero.Level}|{hero.Gold}";

                    public static Hero FromText(string text)
                    {
                        string[] parts = text.Split('|');
                        return new Hero(parts[0], int.Parse(parts[1]), int.Parse(parts[2]));
                    }
                }

                record Hero(string Name, int Level, int Gold);
                """,
                """
                This prints:

                ```text
                Hero { Name = Bram, Level = 3, Gold = 40 }
                True
                ```

                The pair of methods now live together in a static class (lesson 1.13.1), HeroText, so anyone changing the format finds both of them in one place.

                The text goes out to hero.txt and comes back with ReadAllText (lesson 4.7.2). loaded is a different object from bram, built from the file, but because Hero is a record, == compares their values, and they match.

                **Try this:** change ToText to write the gold before the level, and leave FromText alone. It still runs, with no error, and prints a level 40 hero with 3 gold.
                """),
            new WorkedExample(
                "A separator inside a value",
                """
                Hero bold = new Hero("Bram|the Bold", 3, 40);
                string text = ToText(bold);
                Console.WriteLine(text);

                string[] parts = text.Split('|');
                Console.WriteLine($"{parts.Length} pieces, not 3");
                Console.WriteLine($"Name read back: {parts[0]}");
                Console.WriteLine($"Level read back: {parts[1]}");

                string ToText(Hero hero) => $"{hero.Name}|{hero.Level}|{hero.Gold}";

                record Hero(string Name, int Level, int Gold);
                """,
                """
                This prints:

                ```text
                Bram|the Bold|3|40
                4 pieces, not 3
                Name read back: Bram
                Level read back: the Bold
                ```

                The name holds the separator, so the saved line has one `|` too many. Split can't tell the `|` in the name from the ones between values, so the name comes back cut short, and every value after it is one place out.

                Nothing went wrong when saving: the damage only shows when loading. That's the worst kind of bug in a save, because by then the player's progress is already in the file.

                **Try this:** pass parts[1] to int.Parse. It throws a FormatException, because "the Bold" isn't a number.
                """),
            new WorkedExample(
                "Two separators for a bag",
                """
                Hero ayla = new Hero("Ayla", 5, ["rope", "torch", "map"]);
                string text = ToText(ayla);
                Console.WriteLine(text);

                Hero loaded = FromText(text);
                Console.WriteLine($"{loaded.Name} carries {loaded.Bag.Count} things: {string.Join(", ", loaded.Bag)}");

                string ToText(Hero hero) => $"{hero.Name}|{hero.Level}|{string.Join(",", hero.Bag)}";

                Hero FromText(string line)
                {
                    string[] parts = line.Split('|');
                    List<string> bag = [.. parts[2].Split(',', StringSplitOptions.RemoveEmptyEntries)];
                    return new Hero(parts[0], int.Parse(parts[1]), bag);
                }

                record Hero(string Name, int Level, List<string> Bag);
                """,
                """
                This prints:

                ```text
                Ayla|5|rope,torch,map
                Ayla carries 3 things: rope, torch, map
                ```

                The bag is a list inside the hero, so it needs a separator of its own: `|` between the hero's values, and `,` between the items in the bag. FromText splits twice, once for each, and the spread (lesson 1.15.1) turns the array of items into a list.

                StringSplitOptions.RemoveEmptyEntries matters for an empty bag. With no items, the bag's text is empty, and `"".Split(',')` gives back an array with one item in it: an empty string.

                **Try this:** give an item a comma in its name, such as `rope, 50 feet`. The format falls apart again, one level down.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string text = "7|Cora|55";
                string[] parts = text.Split('|');
                Console.WriteLine($"{parts[1]} is level {parts[0]} with {parts[2]} gold.");
                """,
                "What does this print?",
                ["Cora is level 7 with 55 gold.", "7 is level Cora with 55 gold.", "Cora is level 55 with 7 gold.", "Nothing: the pieces are out of order, so it throws an exception"],
                0,
                "Split keeps the pieces in order: 0 is \"7\", 1 is \"Cora\" and 2 is \"55\". The line reads them by position, so it only needs to know the format, and here it does."),
            new PredictQuestion(
                """
                List<string> bag = [];
                string text = string.Join(",", bag);
                string[] loaded = text.Split(',');
                Console.WriteLine(loaded.Length);
                """,
                "What does this print?",
                ["1", "0", "Nothing: Split throws an exception for empty text", "2"],
                0,
                "Joining an empty list gives empty text. Splitting text with no comma in it gives one piece, the whole text, even when that's empty. So the empty bag comes back with one item: \"\"."),
            new PredictQuestion(
                """
                Hero wren = new Hero("Wren", 4, 90);
                Hero loaded = FromText(ToText(wren));
                Console.WriteLine(loaded == wren);

                string ToText(Hero hero) => $"{hero.Name}|{hero.Level}|{hero.Gold}";

                Hero FromText(string line)
                {
                    string[] parts = line.Split('|');
                    return new Hero(parts[0], int.Parse(parts[1]), int.Parse(parts[2]));
                }

                record Hero(string Name, int Level, int Gold);
                """,
                "What does this print?",
                ["True", "False", "Wren|4|90", "Nothing: it doesn't compile"],
                0,
                "loaded is a new object, but Hero is a record, so == compares the values: Wren, 4 and 90 on both sides."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.8.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Pack a monster",
                Prompt = """
                    Write `record Monster(string Name, int Health);` and a method `string ToText(Monster monster)` that gives back the name and the health with a `|` between them. Make a Marsh Wolf with 60 health, and print its text:

                    ```text
                    Marsh Wolf|60
                    ```
                    """,
                ExpectedOutput = "Marsh Wolf|60",
                MustContain = ["string ToText(Monster monster)", "record Monster("],
                MustNotContain = ["\"Marsh Wolf|60\""],
                Hint = "Copy ToText from the Concept's program, with two values instead of three. An interpolated string puts the name, a |, and the health together.",
                Solution = """
                    Monster wolf = new Monster("Marsh Wolf", 60);
                    Console.WriteLine(ToText(wolf));

                    string ToText(Monster monster) => $"{monster.Name}|{monster.Health}";

                    record Monster(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "4.8.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Unpack a monster",
                Prompt = """
                    Write `record Monster(string Name, int Health);` and a method `Monster FromText(string text)` that splits the text at the `|` and makes a Monster from the pieces, parsing the health. Use it on the text `Barrow Rat|18`, and print:

                    ```text
                    Barrow Rat has 18 health.
                    ```
                    """,
                ExpectedOutput = "Barrow Rat has 18 health.",
                MustContain = ["Monster FromText(string text)", ".Split('|')", "int.Parse("],
                MustNotContain = ["WriteLine(\"Barrow Rat has"],
                Hint = "Split gives back an array: piece 0 is the name, piece 1 the health, still as text. int.Parse turns it into an int for the record.",
                Solution = """
                    Monster rat = FromText("Barrow Rat|18");
                    Console.WriteLine($"{rat.Name} has {rat.Health} health.");

                    Monster FromText(string text)
                    {
                        string[] parts = text.Split('|');
                        return new Monster(parts[0], int.Parse(parts[1]));
                    }

                    record Monster(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "4.8.1.e3",
                Tier = ExerciseTier.Core,
                Title = "The missing gold",
                Prompt = """
                    This program saves Bram and loads him back, but the hero it loads has no gold. ToText writes the gold; FromText never reads it. Finish FromText, so the program prints:

                    ```text
                    Bram, level 3, 75 gold
                    ```
                    """,
                StarterCode = """
                    Hero bram = new Hero("Bram", 3, 75);
                    Hero loaded = FromText(ToText(bram));
                    Console.WriteLine($"{loaded.Name}, level {loaded.Level}, {loaded.Gold} gold");

                    string ToText(Hero hero) => $"{hero.Name}|{hero.Level}|{hero.Gold}";

                    Hero FromText(string text)
                    {
                        string[] parts = text.Split('|');
                        return new Hero(parts[0], int.Parse(parts[1]), 0);
                    }

                    record Hero(string Name, int Level, int Gold);
                    """,
                ExpectedOutput = "Bram, level 3, 75 gold",
                MustContain = ["int.Parse(parts[2])"],
                Hint = "ToText writes three pieces. Which piece holds the gold, and what does FromText pass in its place?",
                Solution = """
                    Hero bram = new Hero("Bram", 3, 75);
                    Hero loaded = FromText(ToText(bram));
                    Console.WriteLine($"{loaded.Name}, level {loaded.Level}, {loaded.Gold} gold");

                    string ToText(Hero hero) => $"{hero.Name}|{hero.Level}|{hero.Gold}";

                    Hero FromText(string text)
                    {
                        string[] parts = text.Split('|');
                        return new Hero(parts[0], int.Parse(parts[1]), int.Parse(parts[2]));
                    }

                    record Hero(string Name, int Level, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "4.8.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A potion in a file",
                Prompt = """
                    Write `record Potion(string Name, int Heal);` with a ToText and a FromText that use `|`. Save a Healing Draught that heals 25 in potion.txt, using ToText and File.WriteAllText (lesson 4.7.2). Then read the file, print what it holds after `Saved: `, turn it back into a Potion with FromText, and print:

                    ```text
                    Saved: Healing Draught|25
                    Loaded: Healing Draught heals 25.
                    ```
                    """,
                ExpectedOutput = """
                    Saved: Healing Draught|25
                    Loaded: Healing Draught heals 25.
                    """,
                MustContain = ["File.WriteAllText(\"potion.txt\"", "File.ReadAllText(\"potion.txt\")", "FromText("],
                MustNotContain = ["Saved: Healing", "Loaded: Healing"],
                Hint = "Write ToText(draught) into the file. Read the file into a string once, print it, then hand the same string to FromText.",
                Solution = """
                    Potion draught = new Potion("Healing Draught", 25);
                    File.WriteAllText("potion.txt", ToText(draught));

                    string text = File.ReadAllText("potion.txt");
                    Console.WriteLine($"Saved: {text}");

                    Potion loaded = FromText(text);
                    Console.WriteLine($"Loaded: {loaded.Name} heals {loaded.Heal}.");

                    string ToText(Potion potion) => $"{potion.Name}|{potion.Heal}";

                    Potion FromText(string line)
                    {
                        string[] parts = line.Split('|');
                        return new Potion(parts[0], int.Parse(parts[1]));
                    }

                    record Potion(string Name, int Heal);
                    """,
            },
            new Exercise
            {
                Id = "4.8.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a quest",
                Prompt = """
                    Without looking back, write `record Quest(string Id, string Title, int Reward);` and a static class `QuestText` with two methods, `ToText` and `FromText`, that use `;` as the separator. Serialize the quest Z01-Q003, The Drowned Bell, with a reward of 40, and print the text. Then deserialize the text, print the quest it gives back, and print whether it equals the first:

                    ```text
                    Z01-Q003;The Drowned Bell;40
                    Loaded: The Drowned Bell (Z01-Q003), 40 gold
                    Same quest: True
                    ```
                    """,
                ExpectedOutput = """
                    Z01-Q003;The Drowned Bell;40
                    Loaded: The Drowned Bell (Z01-Q003), 40 gold
                    Same quest: True
                    """,
                MustContain = ["static class QuestText", ".Split(';')", "=="],
                MustNotContain = ["\"Z01-Q003;The"],
                Hint = "The static class holds both methods, public and static. FromText splits at ';' and parses piece 2. Records compare their values with ==.",
                Solution = """
                    Quest bell = new Quest("Z01-Q003", "The Drowned Bell", 40);
                    string text = QuestText.ToText(bell);
                    Console.WriteLine(text);

                    Quest loaded = QuestText.FromText(text);
                    Console.WriteLine($"Loaded: {loaded.Title} ({loaded.Id}), {loaded.Reward} gold");
                    Console.WriteLine($"Same quest: {loaded == bell}");

                    static class QuestText
                    {
                        public static string ToText(Quest quest) => $"{quest.Id};{quest.Title};{quest.Reward}";

                        public static Quest FromText(string text)
                        {
                            string[] parts = text.Split(';');
                            return new Quest(parts[0], parts[1], int.Parse(parts[2]));
                        }
                    }

                    record Quest(string Id, string Title, int Reward);
                    """,
            },
            new Exercise
            {
                Id = "4.8.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "An empty bag",
                Prompt = """
                    This program saves each hero's bag with commas between the items, and loads it back. Ayla's full bag comes back right, but Bram's empty bag comes back with one item in it: an empty string. Fix FromText so an empty bag comes back empty:

                    ```text
                    Ayla carries 3 items.
                    Bram carries 0 items.
                    ```
                    """,
                StarterCode = """
                    Hero[] party = [new Hero("Ayla", ["rope", "torch", "map"]), new Hero("Bram", [])];
                    foreach (Hero hero in party)
                    {
                        Hero loaded = FromText(ToText(hero));
                        Console.WriteLine($"{loaded.Name} carries {loaded.Bag.Count} items.");
                    }

                    string ToText(Hero hero) => $"{hero.Name}|{string.Join(",", hero.Bag)}";

                    Hero FromText(string text)
                    {
                        string[] parts = text.Split('|');
                        List<string> bag = [.. parts[1].Split(',')];
                        return new Hero(parts[0], bag);
                    }

                    record Hero(string Name, List<string> Bag);
                    """,
                ExpectedOutput = """
                    Ayla carries 3 items.
                    Bram carries 0 items.
                    """,
                Hint = "Bram's text is `Bram|`, so his bag's piece is empty, and splitting empty text gives one empty piece. Split can leave empty pieces out for you (lesson 1.9.5).",
                Solution = """
                    Hero[] party = [new Hero("Ayla", ["rope", "torch", "map"]), new Hero("Bram", [])];
                    foreach (Hero hero in party)
                    {
                        Hero loaded = FromText(ToText(hero));
                        Console.WriteLine($"{loaded.Name} carries {loaded.Bag.Count} items.");
                    }

                    string ToText(Hero hero) => $"{hero.Name}|{string.Join(",", hero.Bag)}";

                    Hero FromText(string text)
                    {
                        string[] parts = text.Split('|');
                        List<string> bag = [.. parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries)];
                        return new Hero(parts[0], bag);
                    }

                    record Hero(string Name, List<string> Bag);
                    """,
            },
            new Exercise
            {
                Id = "4.8.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The party file",
                Prompt = """
                    Write `record Hero(string Name, int Level);` with a ToText and a FromText that use `|`. Save the party, Ayla at level 5, Bram at 3 and Cora at 7, to party.txt with File.WriteAllLines (lesson 4.7.3), one hero on each line: Select (lesson 3.8.3) turns the heroes into lines. Then read the lines back, turn each into a Hero, and print the party, highest level first:

                    ```text
                    Cora, level 7
                    Ayla, level 5
                    Bram, level 3
                    ```
                    """,
                ExpectedOutput = """
                    Cora, level 7
                    Ayla, level 5
                    Bram, level 3
                    """,
                MustContain = ["File.WriteAllLines(\"party.txt\"", "File.ReadAllLines(\"party.txt\")", "FromText"],
                MustNotContain = ["WriteLine(\"Cora"],
                Hint = "party.Select(ToText) turns each hero into its line, and File.ReadAllLines(\"party.txt\").Select(FromText) turns each line back. OrderByDescending sorts by level.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 5), new Hero("Bram", 3), new Hero("Cora", 7)];
                    File.WriteAllLines("party.txt", party.Select(ToText));

                    List<Hero> loaded = [.. File.ReadAllLines("party.txt").Select(FromText)];
                    foreach (Hero member in loaded.OrderByDescending(hero => hero.Level))
                    {
                        Console.WriteLine($"{member.Name}, level {member.Level}");
                    }

                    string ToText(Hero hero) => $"{hero.Name}|{hero.Level}";

                    Hero FromText(string line)
                    {
                        string[] parts = line.Split('|');
                        return new Hero(parts[0], int.Parse(parts[1]));
                    }

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "4.8.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Old saves and new",
                Prompt = """
                    Version 1 of a save held `v1|NAME|LEVEL|GOLD`. Version 2 added the hero's class at the end: `v2|NAME|LEVEL|GOLD|CLASS`. Putting the version first is how a loader knows which layout it's reading.

                    Write `record Hero(string Name, int Level, int Gold, string HeroClass);` and a static class `HeroText`:

                    - `ToText` always writes version 2.
                    - `FromText` reads both versions, choosing by the first piece with a switch expression (lesson 1.12.2). A version 1 hero gets the class `Wanderer`. Any other version throws a FormatException whose message is `Unknown save version: ` and the piece, such as `v9`.

                    Load `v1|Bram|3|40` and `v2|Ayla|5|120|Ranger`, and print each with a method Describe. Save Bram again, and print his new text. Then try to load `v9|Cora|7|10`, catch the FormatException, and print its message:

                    ```text
                    Bram, level 3, 40 gold, Wanderer
                    Ayla, level 5, 120 gold, Ranger
                    Bram saved again: v2|Bram|3|40|Wanderer
                    Unknown save version: v9
                    ```
                    """,
                ExpectedOutput = """
                    Bram, level 3, 40 gold, Wanderer
                    Ayla, level 5, 120 gold, Ranger
                    Bram saved again: v2|Bram|3|40|Wanderer
                    Unknown save version: v9
                    """,
                MustContain = ["\"v1\"", "\"v2\"", "throw new FormatException(", "catch (FormatException"],
                MustNotContain = ["WriteLine(\"Unknown", "\"v2|Bram"],
                Hint = "Switch on parts[0]: an arm for \"v1\", which passes \"Wanderer\", an arm for \"v2\", which passes parts[4], and a _ arm that throws (lesson 4.1.6).",
                Solution = """
                    Hero bram = HeroText.FromText("v1|Bram|3|40");
                    Hero ayla = HeroText.FromText("v2|Ayla|5|120|Ranger");
                    Console.WriteLine(Describe(bram));
                    Console.WriteLine(Describe(ayla));
                    Console.WriteLine($"Bram saved again: {HeroText.ToText(bram)}");

                    try
                    {
                        HeroText.FromText("v9|Cora|7|10");
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    string Describe(Hero hero) => $"{hero.Name}, level {hero.Level}, {hero.Gold} gold, {hero.HeroClass}";

                    static class HeroText
                    {
                        public static string ToText(Hero hero) => $"v2|{hero.Name}|{hero.Level}|{hero.Gold}|{hero.HeroClass}";

                        public static Hero FromText(string text)
                        {
                            string[] parts = text.Split('|');
                            return parts[0] switch
                            {
                                "v1" => new Hero(parts[1], int.Parse(parts[2]), int.Parse(parts[3]), "Wanderer"),
                                "v2" => new Hero(parts[1], int.Parse(parts[2]), int.Parse(parts[3]), parts[4]),
                                _ => throw new FormatException($"Unknown save version: {parts[0]}"),
                            };
                        }
                    }

                    record Hero(string Name, int Level, int Gold, string HeroClass);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.8.1.d1",
                Prompt = """
                    This program should print `Wren, level 4, 90 gold`, but it prints `Wren, level 90, 4 gold`. The two methods disagree about the format. Make them agree, so it prints:

                    ```text
                    Wren, level 4, 90 gold
                    ```
                    """,
                BrokenCode = """
                    Hero wren = new Hero("Wren", 4, 90);
                    Hero loaded = FromText(ToText(wren));
                    Console.WriteLine($"{loaded.Name}, level {loaded.Level}, {loaded.Gold} gold");

                    string ToText(Hero hero) => $"{hero.Name}|{hero.Gold}|{hero.Level}";

                    Hero FromText(string text)
                    {
                        string[] parts = text.Split('|');
                        return new Hero(parts[0], int.Parse(parts[1]), int.Parse(parts[2]));
                    }

                    record Hero(string Name, int Level, int Gold);
                    """,
                ExpectedOutput = "Wren, level 4, 90 gold",
                Hint = "Read ToText's string from left to right, then FromText's pieces from 0 to 2. Which value does each method put second?",
                Solution = """
                    Hero wren = new Hero("Wren", 4, 90);
                    Hero loaded = FromText(ToText(wren));
                    Console.WriteLine($"{loaded.Name}, level {loaded.Level}, {loaded.Gold} gold");

                    string ToText(Hero hero) => $"{hero.Name}|{hero.Level}|{hero.Gold}";

                    Hero FromText(string text)
                    {
                        string[] parts = text.Split('|');
                        return new Hero(parts[0], int.Parse(parts[1]), int.Parse(parts[2]));
                    }

                    record Hero(string Name, int Level, int Gold);
                    """,
            },
            new DebugDrill
            {
                Id = "4.8.1.d2",
                Prompt = """
                    This program saves Dain and loads him back, but it crashes with a FormatException as it loads. His name has a comma in it, and the format uses commas between values. Change the format's separator to `|` in both methods, so it prints:

                    ```text
                    Dain, the Tall: level 9, 300 gold
                    ```
                    """,
                BrokenCode = """
                    Hero dain = new Hero("Dain, the Tall", 9, 300);
                    Hero loaded = FromText(ToText(dain));
                    Console.WriteLine($"{loaded.Name}: level {loaded.Level}, {loaded.Gold} gold");

                    string ToText(Hero hero) => $"{hero.Name},{hero.Level},{hero.Gold}";

                    Hero FromText(string text)
                    {
                        string[] parts = text.Split(',');
                        return new Hero(parts[0], int.Parse(parts[1]), int.Parse(parts[2]));
                    }

                    record Hero(string Name, int Level, int Gold);
                    """,
                ExpectedOutput = "Dain, the Tall: level 9, 300 gold",
                Hint = "Write down the text ToText makes for Dain, and split it at every comma. What is piece 1?",
                Solution = """
                    Hero dain = new Hero("Dain, the Tall", 9, 300);
                    Hero loaded = FromText(ToText(dain));
                    Console.WriteLine($"{loaded.Name}: level {loaded.Level}, {loaded.Gold} gold");

                    string ToText(Hero hero) => $"{hero.Name}|{hero.Level}|{hero.Gold}";

                    Hero FromText(string text)
                    {
                        string[] parts = text.Split('|');
                        return new Hero(parts[0], int.Parse(parts[1]), int.Parse(parts[2]));
                    }

                    record Hero(string Name, int Level, int Gold);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is serialization?",
                null,
                ["Turning an object into text or bytes that can be saved or sent", "Turning text back into an object", "Putting objects in a numbered order", "Copying an object's reference into a file"],
                0,
                "Serialization writes an object's values out as text or bytes. Deserialization is the way back."),
            new QuizQuestion(
                "What does deserializing a saved hero give you?",
                null,
                ["A new object, built from the saved text, holding the same values", "The very object that was saved", "A reference to the object that was saved", "Only the text, until you parse it yourself"],
                0,
                "The old object is gone with the old run. Deserializing builds a new one from the text alone."),
            new QuizQuestion(
                "How many pieces does this give back?",
                "\"Ayla|Rose|5\".Split('|')",
                ["3", "2", "1", "4"],
                0,
                "The name holds a |, so the text splits into Ayla, Rose and 5. A separator inside a value breaks a homemade format."),
            new QuizQuestion(
                "Why write ToText and FromText next to each other?",
                null,
                ["They must keep to the same format, so a change to one must be a change to both", "The compiler needs them in the same place", "Methods that are far apart run more slowly", "So they can share their local variables"],
                0,
                "Nothing checks that the two agree. Keeping them side by side, or in one static class, makes it hard to change one and forget the other."),
            new QuizQuestion(
                "A save written before the format gained a fourth value is loaded by the new FromText, which reads parts[3]. What happens?",
                null,
                ["An IndexOutOfRangeException: the old text has only three pieces", "parts[3] is an empty string", "parts[3] is null", "The compiler refuses to build it"],
                0,
                "The old text splits into three pieces, at indexes 0 to 2. Reading index 3 throws. A version number at the start lets FromText tell old saves from new."),
        ],
        RecapCards =
        [
            new RecapCard("4.8.1.c1", "What is serialization?", "Turning an object into text or bytes that can be saved or sent."),
            new RecapCard("4.8.1.c2", "What is deserialization?", "Turning saved text or bytes back into an object: a new one, holding the same values."),
            new RecapCard("4.8.1.c3", "What is a save's format?", "The rules both sides keep to: which values, in what order, with what between them, and how they're written."),
            new RecapCard("4.8.1.c4", "Name three weak spots of a homemade format like Ayla|5|120.", "A separator inside a value, the order being the only label, old saves breaking when the format changes, and lists inside lists."),
        ],
    };

    private static LessonContent JsonTheFormat() => new()
    {
        LessonId = "4.8.2",
        Concept = """"
            Lesson 4.8.1's homemade format kept the values but threw away their names, so only the order said what each one was. **JSON** keeps the names. It's a text format for data: objects in { }, lists in [ ], and text, numbers, true, false and null. Short for JavaScript Object Notation. It began in the JavaScript language, but nearly every language reads and writes it now, C# included.

            Here's Ayla in JSON:

            ```text
            {
              "name": "Ayla",
              "level": 5,
              "gold": 120
            }
            ```

            **Why you'd want it.** Every value has its name beside it, so nobody needs to remember the order. A value can hold a `|` or a comma, a list or a whole object, and the format still knows where each one starts and ends. And it's text: open a save in any editor, and you can read it.

            Think of a form at the town hall. A row of numbers on a scrap of paper means nothing to the next clerk, but a form with a label on every box can be read by anyone, in any order, and an empty box is plainly empty.

            **The pieces:**

            - An object is a pair of braces holding name-value pairs: `"level": 5`, with a colon between the name and the value, and a comma between pairs. A name is always text in double quotes.
            - An array is a pair of square brackets holding values, with a comma between them: `["rope", "torch", "map"]`.
            - A string is text in double quotes, never single quotes: `"Ayla"`.
            - A number is written plainly, with no quotes: `5`, `-3`, `2.5`, with a dot for the decimal point.
            - `true` and `false`, in lower case, and `null` for no value at all.
            - A value can be an object or an array, nested as deep as you like.

            **A whole hero:**

            ```text
            {
              "name": "Ayla",
              "level": 5,
              "alive": true,
              "companion": null,
              "bag": ["rope", "torch", "map"],
              "weapon": { "name": "Ashwood Bow", "damage": 12 }
            }
            ```

            **Spaces don't matter.** The spaces and line breaks between the pieces are only there for people. `{"name":"Ayla","level":5}` is the same JSON as the same thing spread over four lines.

            **Writing JSON in C#.** JSON is full of double quotes, so a raw string literal (lesson 1.9.10) holds it without a single escape. To put values in, start it with `$$"""`: then values go in double braces, and single braces are just braces, which JSON needs.

            ```
            string name = "Ayla";
            int level = 5;
            string json = $$"""
                {
                  "name": "{{name}}",
                  "level": {{level}}
                }
                """;
            Console.WriteLine(json);
            File.WriteAllText("hero.json", json);
            ```

            ```text
            {
              "name": "Ayla",
              "level": 5
            }
            ```

            **Piece by piece:**

            - `$$"""` starts a raw string with values in it. `{{name}}` puts the name in; the single `{` and `}` are the object's own braces.
            - The name's value has quotes round it, because it's a string. The level's doesn't, because it's a number.
            - A file of JSON ends in .json, by custom.

            **Quotes inside a string.** A JSON string ends at the next double quote, so a quote inside one is written `\"`, and a backslash `\\`, just as in an ordinary C# string: `{"title": "Bram \"the Bold\""}`.

            **The rules:**

            1. Objects in braces, arrays in square brackets, and a comma between items, never after the last.
            2. Names and strings in double quotes.
            3. Numbers, true, false and null with no quotes, all in lower case.
            4. `\"` for a quote inside a string, and `\\` for a backslash.
            5. No comments: JSON has no way to write one.

            **Common mistakes:**

            - A comma after the last item, as in `{"level": 5,}`. JSON doesn't allow it, and .NET refuses it.
            - Single quotes, `'Ayla'`, or a name with no quotes, `{level: 5}`. Both are JavaScript, but neither is JSON.
            - A capital T. C# turns a bool into `True`, so `{{alive}}` in a raw string writes True, which isn't JSON. Write `{{(alive ? "true" : "false")}}`.
            - Quotes round a number: `"level": "5"` is a string, not a number, and a program expecting a number won't take it.
            """",
        UnderTheHood = """
            **Six kinds of value.** JSON has objects, arrays, strings, numbers, true and false, and null, and nothing else. Everything a game saves is built from those. A C# int and a double are both just a number in JSON, and a date is usually written as a string, such as "2026-03-01". That small set is why every language can read it.

            **Order.** The order of an object's name-value pairs means nothing in JSON: a reader finds each value by its name. The order of an array means everything: it's a list.

            **Names are exact.** "level" and "Level" are two different names. Lesson 4.8.4 shows how C# deals with that.

            **Any character.** A JSON string can hold any Unicode character as it is (lesson 1.11.7), and a writer may also write one as \u and four hexadecimal digits (lesson 1.10.9): ' is an apostrophe. Every reader turns it back into the character.

            **Who decides.** JSON is written down in a standard, RFC 8259, so every program that follows it agrees on what is JSON and what isn't. That's why a save written by one program can be read by another.
            """,
        Examples =
        [
            new WorkedExample(
                "Ayla as JSON",
                """"
                string name = "Ayla";
                int level = 5;
                string json = $$"""
                    {
                      "name": "{{name}}",
                      "level": {{level}}
                    }
                    """;
                File.WriteAllText("hero.json", json);
                Console.WriteLine(File.ReadAllText("hero.json"));
                """",
                """"
                This prints:

                ```text
                {
                  "name": "Ayla",
                  "level": 5
                }
                ```

                The `$$"""` raw string is the JSON as you'd want to see it, with two holes for the values. `{{name}}` sits inside quotes, because the name is a string in the JSON; `{{level}}` doesn't, because the level is a number.

                The text goes to hero.json and comes back unchanged: JSON is just text, as far as the file is concerned.

                **Try this:** add `"gold": {{gold}}` on a new line, with an int variable gold. Remember the comma after the level's line, and none after the gold's.
                """"),
            new WorkedExample(
                "A bag and a weapon",
                """"
                string[] bag = ["rope", "torch", "map"];
                string items = string.Join(", ", bag.Select(item => $"\"{item}\""));

                string json = $$"""
                    {
                      "name": "Ayla",
                      "bag": [{{items}}],
                      "weapon": { "name": "Ashwood Bow", "damage": 12 }
                    }
                    """;
                Console.WriteLine(json);
                """",
                """
                This prints:

                ```text
                {
                  "name": "Ayla",
                  "bag": ["rope", "torch", "map"],
                  "weapon": { "name": "Ashwood Bow", "damage": 12 }
                }
                ```

                The bag is an array of strings, so each item needs quotes. Select (lesson 3.8.3) wraps each one in `\"` escapes, and string.Join puts `, ` between them. The square brackets are written round the hole.

                The weapon is an object inside the object, with braces of its own. It's on one line here, but it could just as well be spread out: the spaces don't matter.

                **Try this:** leave out the Select, so the items have no quotes. The output looks almost the same, but `[rope, torch, map]` isn't JSON any more.
                """),
            new WorkedExample(
                "Quotes inside a name",
                """"
                string title = "Bram \"the Bold\"";
                Console.WriteLine(title);
                Console.WriteLine($$"""{"title": {{JsonString(title)}}}""");

                string JsonString(string text) => "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
                """",
                """"
                This prints:

                ```text
                Bram "the Bold"
                {"title": "Bram \"the Bold\""}
                ```

                JsonString turns any C# string into a JSON string. First it doubles every backslash, then it puts a backslash in front of every quote, and last it adds the quotes round the outside. Backslashes go first, or the backslashes added for the quotes would be doubled too.

                `{{JsonString(title)}}}` is a hole followed by a single `}`, the object's closing brace.

                Doing this by hand for every string, in every save, is exactly the kind of fiddly, easy-to-forget job the next lesson hands to .NET.

                **Try this:** swap the two Replace calls round, and give the title a backslash. Every escape gets doubled, and the JSON says something else.
                """"),
        ],
        Predictions =
        [
            new PredictQuestion(
                """"
                bool alive = true;
                Console.WriteLine($$"""{"alive": {{alive}}}""");
                """",
                "What does this print?",
                ["{\"alive\": True}", "{\"alive\": true}", "{\"alive\": \"true\"}", "Nothing: it doesn't compile"],
                0,
                "C# turns a bool into True or False, with a capital, and that's what goes into the hole. JSON needs true, so this isn't valid JSON."),
            new PredictQuestion(
                """"
                int level = 5;
                Console.WriteLine($$"""{"level": "{{level}}"}""");
                """",
                "What does this print?",
                ["{\"level\": \"5\"}", "{\"level\": 5}", "{level: 5}", "{\"level\": \"{{level}}\"}"],
                0,
                "The hole is inside quotes, so the 5 is written as a string. In JSON, that's text, not a number."),
            new PredictQuestion(
                """
                string[] bag = ["rope", "torch"];
                Console.WriteLine($"[{string.Join(", ", bag)}]");
                """,
                "What does this print, and is it JSON?",
                ["[rope, torch], which isn't JSON: the strings have no quotes", "[\"rope\", \"torch\"], which is JSON", "[rope, torch], which is JSON", "rope, torch, which is JSON"],
                0,
                "Join puts the items in as they are, with no quotes. JSON strings always need double quotes, so a reader would refuse this."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.8.2.e1",
                Tier = ExerciseTier.Core,
                Title = "A potion in JSON",
                Prompt = """"
                    Write a program that keeps this JSON in a raw string literal and prints it:

                    ```text
                    {
                      "name": "Healing Draught",
                      "heal": 25
                    }
                    ```

                    The raw string starts with `"""` at the end of its line, so the quotes inside need no escapes.
                    """",
                ExpectedOutput = """
                    {
                      "name": "Healing Draught",
                      "heal": 25
                    }
                    """,
                MustContain = ["\"\"\""],
                Hint = "Copy the shape of the Concept's raw string, without the $$ and the holes. The closing \"\"\" goes on a line of its own.",
                Solution = """"
                    string json = """
                        {
                          "name": "Healing Draught",
                          "heal": 25
                        }
                        """;
                    Console.WriteLine(json);
                    """",
            },
            new Exercise
            {
                Id = "4.8.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Values in the JSON",
                Prompt = """"
                    Write a program with a string variable `name`, holding `Marsh Wolf`, and an int `health`, holding 60. Build this JSON from them on one line with a `$$"""` raw string, and print it:

                    ```text
                    {"name": "Marsh Wolf", "health": 60}
                    ```
                    """",
                ExpectedOutput = """
                    {"name": "Marsh Wolf", "health": 60}
                    """,
                MustContain = ["$$\"\"\"", "{{name}}", "{{health}}"],
                MustNotContain = ["\"health\": 60"],
                Hint = "A one-line raw string can start with {: `$$\"\"\"{\"name\": ...}\"\"\"`. The name's hole goes inside quotes; the health's doesn't.",
                Solution = """"
                    string name = "Marsh Wolf";
                    int health = 60;
                    string json = $$"""{"name": "{{name}}", "health": {{health}}}""";
                    Console.WriteLine(json);
                    """",
            },
            new Exercise
            {
                Id = "4.8.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Three mistakes",
                Prompt = """
                    This program prints JSON for Cora, but the JSON breaks three of the rules. Fix all three, so it prints:

                    ```text
                    {
                      "name": "Cora",
                      "level": 7,
                      "alive": true
                    }
                    ```
                    """,
                StarterCode = """"
                    string json = """
                        {
                          name: "Cora",
                          "level": "7",
                          "alive": true,
                        }
                        """;
                    Console.WriteLine(json);
                    """",
                ExpectedOutput = """
                    {
                      "name": "Cora",
                      "level": 7,
                      "alive": true
                    }
                    """,
                Hint = "Check each line against the rules: does every name have quotes, does every number have none, and is there a comma after the last item?",
                Solution = """"
                    string json = """
                        {
                          "name": "Cora",
                          "level": 7,
                          "alive": true
                        }
                        """;
                    Console.WriteLine(json);
                    """",
            },
            new Exercise
            {
                Id = "4.8.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A bag as an array",
                Prompt = """
                    Write a program with the array `["rope", "torch", "map"]`, and print it as a JSON array of strings, built with Select and string.Join:

                    ```text
                    ["rope", "torch", "map"]
                    ```
                    """,
                ExpectedOutput = """
                    ["rope", "torch", "map"]
                    """,
                MustContain = ["string.Join(", ".Select("],
                Hint = "Select each item to `$\"\\\"{item}\\\"\"`, which puts quotes round it, then join them with \", \" and put square brackets round the result.",
                Solution = """
                    string[] bag = ["rope", "torch", "map"];
                    string items = string.Join(", ", bag.Select(item => $"\"{item}\""));
                    Console.WriteLine($"[{items}]");
                    """,
            },
            new Exercise
            {
                Id = "4.8.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: true, not True",
                Prompt = """"
                    Without looking back, write `record Hero(string Name, int Level, bool Alive);` and a method `string ToJson(Hero hero)` that gives back one line of JSON, built with a `$$"""` raw string. The bool must come out as JSON's lower-case true or false. Print Ayla, level 5 and alive, then Bram, level 3 and not:

                    ```text
                    {"name": "Ayla", "level": 5, "alive": true}
                    {"name": "Bram", "level": 3, "alive": false}
                    ```
                    """",
                ExpectedOutput = """
                    {"name": "Ayla", "level": 5, "alive": true}
                    {"name": "Bram", "level": 3, "alive": false}
                    """,
                MustContain = ["string ToJson(Hero hero)", "$$\"\"\""],
                MustNotContain = ["\"alive\": true", "\"alive\": false"],
                Hint = "Work out the bool's text first: hero.Alive ? \"true\" : \"false\". Then the raw string has three holes: the name in quotes, the level and that text without.",
                Solution = """"
                    Console.WriteLine(ToJson(new Hero("Ayla", 5, true)));
                    Console.WriteLine(ToJson(new Hero("Bram", 3, false)));

                    string ToJson(Hero hero)
                    {
                        string alive = hero.Alive ? "true" : "false";
                        return $$"""{"name": "{{hero.Name}}", "level": {{hero.Level}}, "alive": {{alive}}}""";
                    }

                    record Hero(string Name, int Level, bool Alive);
                    """",
            },
            new Exercise
            {
                Id = "4.8.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A weapon inside a hero",
                Prompt = """"
                    Write `record Weapon(string Name, int Damage);` and `record Hero(string Name, Weapon Weapon);`, and two methods that build one line of JSON with `$$"""` raw strings: `WeaponJson(Weapon weapon)`, and `ToJson(Hero hero)`, which puts WeaponJson's object inside the hero's. Save Ayla with her Ashwood Bow, 12 damage, to hero.json, then read the file and print it:

                    ```text
                    {"name": "Ayla", "weapon": {"name": "Ashwood Bow", "damage": 12}}
                    ```
                    """",
                ExpectedOutput = """
                    {"name": "Ayla", "weapon": {"name": "Ashwood Bow", "damage": 12}}
                    """,
                MustContain = ["WeaponJson(hero.Weapon)", "File.WriteAllText(\"hero.json\"", "File.ReadAllText(\"hero.json\")"],
                Hint = "The weapon's JSON is an object, so its hole in the hero's JSON has no quotes round it. The hero's raw string ends with the hole, then the hero's own closing brace.",
                Solution = """"
                    Hero ayla = new Hero("Ayla", new Weapon("Ashwood Bow", 12));
                    File.WriteAllText("hero.json", ToJson(ayla));
                    Console.WriteLine(File.ReadAllText("hero.json"));

                    string ToJson(Hero hero) => $$"""{"name": "{{hero.Name}}", "weapon": {{WeaponJson(hero.Weapon)}}}""";

                    string WeaponJson(Weapon weapon) => $$"""{"name": "{{weapon.Name}}", "damage": {{weapon.Damage}}}""";

                    record Weapon(string Name, int Damage);
                    record Hero(string Name, Weapon Weapon);
                    """",
            },
            new Exercise
            {
                Id = "4.8.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Quotes and backslashes",
                Prompt = """"
                    Write a method `string JsonString(string text)` that turns any text into a JSON string: every backslash doubled, a backslash in front of every double quote, and double quotes round the outside. Use it, inside `$$"""` raw strings, to print a title and a path:

                    - the title `The "Grey" Wolf`
                    - the path `saves\slot1.json`, written as a verbatim string (lesson 1.9.10)

                    ```text
                    {"title": "The \"Grey\" Wolf"}
                    {"path": "saves\\slot1.json"}
                    ```
                    """",
                ExpectedOutput = """
                    {"title": "The \"Grey\" Wolf"}
                    {"path": "saves\\slot1.json"}
                    """,
                MustContain = ["string JsonString(string text)", ".Replace("],
                MustNotContain = ["\\\\\"Grey"],
                Hint = "Two Replace calls, backslashes first: Replace(\"\\\\\", \"\\\\\\\\\") then Replace(\"\\\"\", \"\\\\\\\"\"). Then add \"\\\"\" at each end.",
                Solution = """"
                    string title = "The \"Grey\" Wolf";
                    string path = @"saves\slot1.json";
                    Console.WriteLine($$"""{"title": {{JsonString(title)}}}""");
                    Console.WriteLine($$"""{"path": {{JsonString(path)}}}""");

                    string JsonString(string text) => "\"" + text.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
                    """",
            },
            new Exercise
            {
                Id = "4.8.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The party roster",
                Prompt = """"
                    Write `record Hero(string Name, int Level);` and a list of Ayla at level 5, Bram at 3 and Cora at 7. Print the party as a JSON array of objects, each object on its own line, indented two spaces, with a comma after every object but the last:

                    ```text
                    [
                      {"name": "Ayla", "level": 5},
                      {"name": "Bram", "level": 3},
                      {"name": "Cora", "level": 7}
                    ]
                    ```

                    Build each object with a `$$"""` raw string, and decide the comma with the hero's index.
                    """",
                ExpectedOutput = """
                    [
                      {"name": "Ayla", "level": 5},
                      {"name": "Bram", "level": 3},
                      {"name": "Cora", "level": 7}
                    ]
                    """,
                MustContain = ["$$\"\"\""],
                MustNotContain = ["\"level\": 5", "\"level\": 3", "\"level\": 7"],
                Hint = "A for loop gives you the index. The last hero is at party.Count - 1, so the comma is \",\" when i is less than that, and \"\" otherwise.",
                Solution = """"
                    List<Hero> party = [new Hero("Ayla", 5), new Hero("Bram", 3), new Hero("Cora", 7)];

                    Console.WriteLine("[");
                    for (int i = 0; i < party.Count; i++)
                    {
                        Hero hero = party[i];
                        string json = $$"""{"name": "{{hero.Name}}", "level": {{hero.Level}}}""";
                        string comma = i < party.Count - 1 ? "," : "";
                        Console.WriteLine($"  {json}{comma}");
                    }
                    Console.WriteLine("]");

                    record Hero(string Name, int Level);
                    """",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.8.2.d1",
                Prompt = """"
                    This program should print JSON for Wren, but its bool comes out as `True`, which isn't JSON. Fix it so it prints:

                    ```text
                    {"name": "Wren", "alive": true}
                    ```
                    """",
                BrokenCode = """"
                    string name = "Wren";
                    bool alive = true;
                    Console.WriteLine($$"""{"name": "{{name}}", "alive": {{alive}}}""");
                    """",
                ExpectedOutput = """
                    {"name": "Wren", "alive": true}
                    """,
                Hint = "A bool in a hole is written the C# way, with a capital. Choose the JSON text yourself with ?: (lesson 1.12.1).",
                Solution = """"
                    string name = "Wren";
                    bool alive = true;
                    string aliveJson = alive ? "true" : "false";
                    Console.WriteLine($$"""{"name": "{{name}}", "alive": {{aliveJson}}}""");
                    """",
            },
            new DebugDrill
            {
                Id = "4.8.2.d2",
                Prompt = """"
                    This program builds JSON for Dain, but a JSON reader would refuse it: it breaks two rules. Fix both, so it prints:

                    ```text
                    {"name": "Dain", "level": 9}
                    ```
                    """",
                BrokenCode = """"
                    string name = "Dain";
                    int level = 9;
                    Console.WriteLine($$"""{"name": {{name}}, "level": {{level}},}""");
                    """",
                ExpectedOutput = """
                    {"name": "Dain", "level": 9}
                    """,
                Hint = "Look at what each hole becomes. Is the name a string in the JSON? And what comes just before the closing brace?",
                Solution = """"
                    string name = "Dain";
                    int level = 9;
                    Console.WriteLine($$"""{"name": "{{name}}", "level": {{level}}}""");
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is JSON?",
                null,
                ["A text format for data: objects in braces, arrays in square brackets, and text, numbers, true, false and null", "A C# class that saves objects", "A binary format that only .NET can read", "A kind of database"],
                0,
                "JSON is text, with names beside the values, which is why people and programs in any language can read it."),
            new QuizQuestion(
                "Which of these is valid JSON?",
                null,
                ["{\"level\": 5}", "{level: 5}", "{'level': 5}", "{\"level\": 5,}"],
                0,
                "Names need double quotes, single quotes aren't JSON, and there's never a comma after the last item."),
            new QuizQuestion(
                "How is a double quote written inside a JSON string?",
                null,
                ["\\\"", "\"\"", "'", "It can't be: JSON strings can't hold quotes"],
                0,
                "A backslash in front, as in C#'s ordinary strings. A backslash itself is written as two."),
            new QuizQuestion(
                "Why is \"gold\": \"120\" a problem in a save?",
                null,
                ["The quotes make 120 a string, not a number", "120 is too big for JSON", "Names can't be in quotes", "Nothing: it's the same as \"gold\": 120"],
                0,
                "In JSON, quotes mean text. A program expecting a number for the gold won't take a string."),
            new QuizQuestion(
                "In a $$\"\"\" raw string, what does {{level}} do?",
                null,
                ["Puts the value of level in, while single braces stay as braces", "Writes two braces round the word level", "Makes level into a JSON string with quotes", "Nothing: double braces are a mistake"],
                0,
                "With two dollar signs, values go in double braces, so the single braces JSON needs are just text."),
        ],
        RecapCards =
        [
            new RecapCard("4.8.2.c1", "What is JSON?", "A text format for data: objects in { }, lists in [ ], and text, numbers, true, false and null, with a name beside every value in an object."),
            new RecapCard("4.8.2.c2", "Which JSON values need quotes?", "Strings, and every name in an object. Numbers, true, false and null never have quotes."),
            new RecapCard("4.8.2.c3", "How do you build JSON with values in it in C#?", "A raw string that starts with $$\"\"\": values go in double braces, and single braces stay as JSON's braces."),
            new RecapCard("4.8.2.c4", "Where do commas go in JSON?", "Between the items of an object or an array, never after the last one."),
        ],
    };

    private static LessonContent JsonSerializerSavingAndLoading() => new()
    {
        LessonId = "4.8.3",
        Concept = """
            Lesson 4.8.2 wrote JSON by hand: a raw string for every object, quotes round every string, lower-case true and false, escapes for quotes and backslashes. Reading it back by hand would be far worse. .NET does all of it for you. `JsonSerializer` is a static class in the System.Text.Json namespace, and two of its methods do nearly everything: Serialize turns an object into JSON, and Deserialize turns JSON back into an object.

            **Why you'd want it.** Saving becomes one line, and so does loading, whatever the hero holds. And the JSON is always right: every string quoted and escaped, every bool in lower case, every comma where it belongs.

            Think of the packing desk at a post office. You could wrap a parcel yourself, but the clerk wraps hundreds a day, the same careful way every time, and labels every one so the far end knows what's inside.

            **The smallest program:**

            ```
            using System.Text.Json;

            Hero ayla = new Hero { Name = "Ayla", Level = 5, Gold = 120 };
            string json = JsonSerializer.Serialize(ayla);
            Console.WriteLine(json);

            Hero? loaded = JsonSerializer.Deserialize<Hero>(json);
            Console.WriteLine($"{loaded?.Name} is level {loaded?.Level}.");

            class Hero
            {
                public string Name { get; set; } = "";
                public int Level { get; set; }
                public int Gold { get; set; }
            }
            ```

            ```text
            {"Name":"Ayla","Level":5,"Gold":120}
            Ayla is level 5.
            ```

            **Piece by piece:**

            - `using System.Text.Json;` brings in the namespace (lesson 1.18.5). The implicit usings don't include it.
            - `JsonSerializer.Serialize(ayla)` gives back the JSON as a string. With no other settings, it has no spaces or line breaks, and each name is the property's own name, capitals and all.
            - `JsonSerializer.Deserialize<Hero>(json)` reads the JSON and builds a new Hero. The type argument (lesson 2.13.2) says what to build, because the JSON doesn't say.
            - It gives back a `Hero?`, not a Hero. The text `null` is valid JSON, and it deserializes to null, so loaded is nullable (unit 2.5) and the program reads it with `?.`.

            **What gets saved.** Unit 2.3 promised this: JsonSerializer saves an object's public properties, and leaves its fields out unless you ask. In full:

            - Every public property with a get accessor is written, in the order they're declared, computed properties (lesson 2.3.6) included.
            - Fields are left out, public or private, and so is everything private.

            **What gets loaded.** Deserialize makes the object, then fills it:

            - It makes the object with a public constructor that takes no parameters, as Hero has. If a class's only constructor takes parameters, it uses that one instead, matching each parameter to the property with the same name, and passing in the JSON's values.
            - It sets each property that has a public set or init accessor from the JSON value with the same name. The names must match exactly, capitals included: "level" doesn't fill Level. Lesson 4.8.4 shows how to change that.
            - A property the JSON doesn't mention keeps whatever value the object was made with. A name in the JSON that the class doesn't have is skipped.

            **Files.** Serialize gives back a string and Deserialize takes one, so saving and loading are lesson 4.7.2's two methods:

            ```
            File.WriteAllText("hero.json", JsonSerializer.Serialize(ayla));
            Hero? loaded = JsonSerializer.Deserialize<Hero>(File.ReadAllText("hero.json"));
            ```

            **When it can't.** Text that isn't JSON, or JSON whose values don't fit, such as `"Level": "five"`, makes Deserialize throw a JsonException, from System.Text.Json. Its Path property says where in the JSON it went wrong, such as `$.Level`: `$` stands for the whole document, and `.Level` for the property in it. Catch it where you load, next to the file exceptions of lesson 4.7.6.

            **Null.** When a load has to give back a hero, turn a null into an exception on the spot, with a throw expression (lesson 4.1.6):

            ```
            Hero loaded = JsonSerializer.Deserialize<Hero>(json) ?? throw new JsonException("The save holds no hero.");
            ```

            **The rules:**

            1. `using System.Text.Json;` at the top.
            2. `JsonSerializer.Serialize(value)` gives back JSON, as a string.
            3. `JsonSerializer.Deserialize<T>(json)` gives back a `T?`. Deal with the null.
            4. Public properties are saved. Fields and private members aren't.
            5. Loading needs a constructor it can use, and properties it can set.
            6. Catch JsonException where you load.

            **Common mistakes:**

            - No `using System.Text.Json;`: **CS0103**, The name 'JsonSerializer' does not exist in the current context.
            - `Hero loaded = JsonSerializer.Deserialize<Hero>(json);`: warning **CS8600**, Converting null literal or possible null value to non-nullable type. Deal with the null.
            - Public fields instead of properties: the save is `{}`.
            - A property with a private set accessor. It's saved, but never loaded, so it comes back with its starting value.
            - JSON with lower-case names read into a class with capitals: every value comes back empty, with no error at all.
            """,
        UnderTheHood = """
            **How it knows your class.** JsonSerializer has never seen Hero, so how does it find the properties? A running .NET program can look at any type's members, their names and their types, and read and set them. The first time JsonSerializer meets Hero, it uses that to make a plan: which properties, in which order, and how to write each one. Later calls reuse the plan, which is why the first save of a type is the slowest.

            **Escapes.** Serialize escapes some characters to be safe in places such as web pages: an apostrophe comes out as ', and a letter outside plain English, such as the ë in Zoë, as \u and its number (lesson 4.8.2). Nothing is lost: Deserialize turns every escape back into its character.

            **Bytes too.** SerializeToUtf8Bytes gives back the JSON as a byte[] in UTF-8 (lesson 1.11.8), which is what ends up in the file anyway, without making a string on the way.

            **Another way to make the plan.** Instead of working the plan out while the program runs, .NET can write it as C# code while the program compiles, which some platforms need. Unit 14.6 shows how; everything in this unit works the same either way.
            """,
        Examples =
        [
            new WorkedExample(
                "Serialize and Deserialize",
                """
                using System.Text.Json;

                Hero ayla = new Hero { Name = "Ayla", Level = 5, Gold = 120 };
                string json = JsonSerializer.Serialize(ayla);
                Console.WriteLine(json);

                Hero? loaded = JsonSerializer.Deserialize<Hero>(json);
                Console.WriteLine($"{loaded?.Name} is level {loaded?.Level}.");

                class Hero
                {
                    public string Name { get; set; } = "";
                    public int Level { get; set; }
                    public int Gold { get; set; }
                }
                """,
                """
                This prints:

                ```text
                {"Name":"Ayla","Level":5,"Gold":120}
                Ayla is level 5.
                ```

                The program from the Concept. Serialize writes Hero's three public properties, in the order they're declared, with their C# names, and no spaces at all. Compare it with lesson 4.8.2's hand-made JSON: the same format, with nothing to get wrong.

                Deserialize makes a new Hero with its parameterless constructor, then sets Name, Level and Gold from the JSON.

                **Try this:** add `public bool Alive { get; set; } = true;` to Hero. The JSON gains `"Alive":true`, in lower case, without your doing anything.
                """),
            new WorkedExample(
                "A save that outlives the program",
                """
                using System.Text.Json;

                Hero bram = new Hero { Name = "Bram", Level = 3, Gold = 40 };
                File.WriteAllText("hero.json", JsonSerializer.Serialize(bram));

                Hero loaded = JsonSerializer.Deserialize<Hero>(File.ReadAllText("hero.json"))
                    ?? throw new JsonException("The save holds no hero.");
                loaded.Level++;
                loaded.Gold += 25;
                File.WriteAllText("hero.json", JsonSerializer.Serialize(loaded));

                Console.WriteLine(File.ReadAllText("hero.json"));
                Console.WriteLine($"bram is still level {bram.Level}.");

                class Hero
                {
                    public string Name { get; set; } = "";
                    public int Level { get; set; }
                    public int Gold { get; set; }
                }
                """,
                """
                This prints:

                ```text
                {"Name":"Bram","Level":4,"Gold":65}
                bram is still level 3.
                ```

                Bram goes into hero.json. Loading him gives a new Hero, which gains a level and 25 gold and is saved over the old file. The last read shows what's really on the disk.

                bram never changed: loaded is a different object, built from the file. The `?? throw` turns a file holding `null` into a JsonException, so loaded can be a plain Hero, not a `Hero?`.

                **Try this:** put `null` in hero.json before loading. The throw expression stops the program with a JsonException, with your message.
                """),
            new WorkedExample(
                "What is saved, and what isn't",
                """
                using System.Text.Json;

                Hero cora = new Hero { Name = "Cora", Health = 40 };
                cora.Title = "the Bright";
                Console.WriteLine(JsonSerializer.Serialize(cora));

                class Hero
                {
                    public string Title = "";
                    public string Name { get; set; } = "";
                    public int Health { get; set; }
                    public bool IsAlive => Health > 0;
                }
                """,
                """
                This prints:

                ```text
                {"Name":"Cora","Health":40,"IsAlive":true}
                ```

                Title is a public field, so it's left out, as unit 2.3 promised. IsAlive is a computed property: it has a get accessor, so it's written, worked out at the moment of saving.

                Loading this JSON would skip IsAlive, because it has no set accessor, and that's fine: the hero works it out again from Health.

                **Try this:** turn Title into a property, `public string Title { get; set; } = "";`. It's saved now, first, because it's declared first.
                """),
            new WorkedExample(
                "Loading calmly",
                """"
                using System.Text.Json;

                File.WriteAllText("slot2.json", """{"Name":"Wren","Level":"four"}""");
                File.WriteAllText("slot3.json", """{"Name":"Dain","Level":9}""");

                string[] slots = ["slot1.json", "slot2.json", "slot3.json"];
                foreach (string slot in slots)
                {
                    Console.WriteLine($"{slot}: {Describe(slot)}");
                }

                string Describe(string path)
                {
                    try
                    {
                        Hero hero = JsonSerializer.Deserialize<Hero>(File.ReadAllText(path))
                            ?? throw new JsonException("The save holds no hero.");
                        return $"{hero.Name}, level {hero.Level}";
                    }
                    catch (FileNotFoundException)
                    {
                        return "empty";
                    }
                    catch (JsonException ex)
                    {
                        return $"damaged at {ex.Path}";
                    }
                }

                class Hero
                {
                    public string Name { get; set; } = "";
                    public int Level { get; set; }
                }
                """",
                """
                This prints:

                ```text
                slot1.json: empty
                slot2.json: damaged at $.Level
                slot3.json: Dain, level 9
                ```

                Three slots, three outcomes. There's no slot1.json, so ReadAllText throws a FileNotFoundException. slot2.json is JSON, but "four" is a string where Level needs a number, so Deserialize throws a JsonException, and its Path says where. slot3.json loads.

                Describe catches the two exceptions that a damaged or missing save can cause, and nothing else, so a bug in the program itself still shows.

                **Try this:** make slot3.json `Dain, level 9`, which isn't JSON at all. It's damaged too, at `$`, the very start.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Text.Json;

                Chest chest = new Chest();
                chest.Gold = 50;
                chest.Lock = "iron";
                Console.WriteLine(JsonSerializer.Serialize(chest));

                class Chest
                {
                    public int Gold;
                    public string Lock { get; set; } = "";
                }
                """,
                "What does this print?",
                ["{\"Lock\":\"iron\"}", "{\"Gold\":50,\"Lock\":\"iron\"}", "{}", "{\"Gold\":50}"],
                0,
                "Gold is a field, so it's left out. Only the public property Lock is saved."),
            new PredictQuestion(
                """"
                using System.Text.Json;

                Hero? hero = JsonSerializer.Deserialize<Hero>("""{"name":"Bram","level":3}""");
                Console.WriteLine($"[{hero?.Name}] {hero?.Level}");

                class Hero
                {
                    public string Name { get; set; } = "";
                    public int Level { get; set; }
                }
                """",
                "What does this print?",
                ["[] 0", "[Bram] 3", "Nothing: Deserialize throws a JsonException", "[bram] 3"],
                0,
                "By default, names must match exactly. name isn't Name, and level isn't Level, so both are skipped, and the Hero keeps its starting values: \"\" and 0. No error tells you."),
            new PredictQuestion(
                """
                using System.Text.Json;

                Hero? hero = JsonSerializer.Deserialize<Hero>("null");
                Console.WriteLine(hero is null);

                class Hero
                {
                    public string Name { get; set; } = "";
                }
                """,
                "What does this print?",
                ["True", "False", "Nothing: it throws a JsonException", "null"],
                0,
                "null is valid JSON, and it deserializes to null. That's why Deserialize gives back a Hero?."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.8.3.e1",
                Tier = ExerciseTier.Core,
                Title = "A monster as JSON",
                Prompt = """
                    Write a class `Monster` with two properties, `Name` and `Health`, each with get and set accessors. Make a Marsh Wolf with 60 health, and print it as JSON with JsonSerializer:

                    ```text
                    {"Name":"Marsh Wolf","Health":60}
                    ```
                    """,
                ExpectedOutput = """
                    {"Name":"Marsh Wolf","Health":60}
                    """,
                MustContain = ["using System.Text.Json;", "JsonSerializer.Serialize("],
                MustNotContain = ["\"Health\":60", "\\\"Health\\\":60"],
                Hint = "Copy the Concept's shape: the using, an object initializer to make the monster, and Serialize inside WriteLine.",
                Solution = """
                    using System.Text.Json;

                    Monster wolf = new Monster { Name = "Marsh Wolf", Health = 60 };
                    Console.WriteLine(JsonSerializer.Serialize(wolf));

                    class Monster
                    {
                        public string Name { get; set; } = "";
                        public int Health { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A potion from JSON",
                Prompt = """"
                    Write a class `Potion` with properties `Name` and `Heal`. Keep this JSON in a string, deserialize it into a Potion, using `?? throw` for the null, and print:

                    ```text
                    {"Name":"Healing Draught","Heal":25}
                    ```

                    ```text
                    Healing Draught heals 25.
                    ```

                    The first block is the JSON to load; the second is what the program prints.
                    """",
                ExpectedOutput = "Healing Draught heals 25.",
                MustContain = ["JsonSerializer.Deserialize<Potion>(", "?? throw new JsonException("],
                MustNotContain = ["WriteLine(\"Healing"],
                Hint = "A one-line raw string holds the JSON without escapes. Deserialize<Potion> gives back a Potion?, and ?? throw turns it into a Potion.",
                Solution = """"
                    using System.Text.Json;

                    string json = """{"Name":"Healing Draught","Heal":25}""";
                    Potion potion = JsonSerializer.Deserialize<Potion>(json) ?? throw new JsonException("No potion.");
                    Console.WriteLine($"{potion.Name} heals {potion.Heal}.");

                    class Potion
                    {
                        public string Name { get; set; } = "";
                        public int Heal { get; set; }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.8.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A weapon in a file",
                Prompt = """
                    Write a class `Weapon` with properties `Name` and `Damage`. Save the Ashwood Bow, 12 damage, to weapon.json with Serialize and File.WriteAllText, and print what the file holds. Then load it back with File.ReadAllText and Deserialize, and print:

                    ```text
                    {"Name":"Ashwood Bow","Damage":12}
                    Loaded: Ashwood Bow, 12 damage
                    ```
                    """,
                ExpectedOutput = """
                    {"Name":"Ashwood Bow","Damage":12}
                    Loaded: Ashwood Bow, 12 damage
                    """,
                MustContain = ["File.WriteAllText(\"weapon.json\"", "File.ReadAllText(\"weapon.json\")", "JsonSerializer.Deserialize<Weapon>("],
                MustNotContain = ["Loaded: Ashwood"],
                Hint = "Save, read the file into a string, print it, then hand the same string to Deserialize<Weapon>.",
                Solution = """
                    using System.Text.Json;

                    Weapon bow = new Weapon { Name = "Ashwood Bow", Damage = 12 };
                    File.WriteAllText("weapon.json", JsonSerializer.Serialize(bow));

                    string json = File.ReadAllText("weapon.json");
                    Console.WriteLine(json);

                    Weapon loaded = JsonSerializer.Deserialize<Weapon>(json) ?? throw new JsonException("No weapon.");
                    Console.WriteLine($"Loaded: {loaded.Name}, {loaded.Damage} damage");

                    class Weapon
                    {
                        public string Name { get; set; } = "";
                        public int Damage { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.3.e4",
                Tier = ExerciseTier.Core,
                Title = "An empty save",
                Prompt = """
                    This program saves Ayla, but the save comes out as `{}`. Hero keeps its values in public fields, and JsonSerializer only saves properties. Turn the three fields into properties with get and set accessors, so it prints:

                    ```text
                    {"Name":"Ayla","Level":5,"Gold":120}
                    ```
                    """,
                StarterCode = """
                    using System.Text.Json;

                    Hero ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Level = 5;
                    ayla.Gold = 120;
                    Console.WriteLine(JsonSerializer.Serialize(ayla));

                    class Hero
                    {
                        public string Name = "";
                        public int Level;
                        public int Gold;
                    }
                    """,
                ExpectedOutput = """
                    {"Name":"Ayla","Level":5,"Gold":120}
                    """,
                MustContain = ["{ get; set; }"],
                Hint = "A field becomes an auto-property (lesson 2.3.3) by adding { get; set; } and taking the semicolon off the end, keeping its starting value.",
                Solution = """
                    using System.Text.Json;

                    Hero ayla = new Hero();
                    ayla.Name = "Ayla";
                    ayla.Level = 5;
                    ayla.Gold = 120;
                    Console.WriteLine(JsonSerializer.Serialize(ayla));

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Level { get; set; }
                        public int Gold { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: back from the quest",
                Prompt = """
                    Without looking back, write a class `Hero` with properties `Name`, `Level` and `Gold`. Save Bram, level 3 with 40 gold, to hero.json, and print the file after `Saved: `. Then load him from the file, give him a level and 25 gold for finishing a quest, save him again, and print the file after `After the quest: `:

                    ```text
                    Saved: {"Name":"Bram","Level":3,"Gold":40}
                    After the quest: {"Name":"Bram","Level":4,"Gold":65}
                    ```
                    """,
                ExpectedOutput = """
                    Saved: {"Name":"Bram","Level":3,"Gold":40}
                    After the quest: {"Name":"Bram","Level":4,"Gold":65}
                    """,
                MustContain = ["JsonSerializer.Serialize(", "JsonSerializer.Deserialize<Hero>(File.ReadAllText(\"hero.json\"))"],
                MustNotContain = ["\"Level\":4", "\\\"Level\\\":4"],
                Hint = "Both printed lines come from File.ReadAllText(\"hero.json\"). Between them: load, change the loaded hero, and save it again.",
                Solution = """
                    using System.Text.Json;

                    Hero bram = new Hero { Name = "Bram", Level = 3, Gold = 40 };
                    File.WriteAllText("hero.json", JsonSerializer.Serialize(bram));
                    Console.WriteLine($"Saved: {File.ReadAllText("hero.json")}");

                    Hero loaded = JsonSerializer.Deserialize<Hero>(File.ReadAllText("hero.json"))
                        ?? throw new JsonException("The save holds no hero.");
                    loaded.Level++;
                    loaded.Gold += 25;
                    File.WriteAllText("hero.json", JsonSerializer.Serialize(loaded));
                    Console.WriteLine($"After the quest: {File.ReadAllText("hero.json")}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Level { get; set; }
                        public int Gold { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Three slots",
                Prompt = """
                    Write a class `Hero` with properties `Name` and `Level`, and a method `string Describe(string path)` that loads a hero from the file and gives back `NAME, level LEVEL`. It gives back `empty` when the file isn't there, and `damaged` when the file isn't a hero's JSON: catch FileNotFoundException and JsonException, each in its own catch block.

                    Write `{"Name":"Wren","Level":4}` into slot2.json and `Wren, level 4` into slot3.json. Leave slot1.json out. Then print each slot, 1 to 3, with a for loop:

                    ```text
                    Slot 1: empty
                    Slot 2: Wren, level 4
                    Slot 3: damaged
                    ```
                    """,
                ExpectedOutput = """
                    Slot 1: empty
                    Slot 2: Wren, level 4
                    Slot 3: damaged
                    """,
                MustContain = ["catch (FileNotFoundException)", "catch (JsonException)", "string Describe(string path)"],
                MustNotContain = ["WriteLine(\"Slot"],
                Hint = "Describe's try block reads, deserializes with ?? throw and builds the line. Each catch block gives back its word. The loop builds each path as $\"slot{slot}.json\".",
                Solution = """"
                    using System.Text.Json;

                    File.WriteAllText("slot2.json", """{"Name":"Wren","Level":4}""");
                    File.WriteAllText("slot3.json", "Wren, level 4");

                    for (int slot = 1; slot <= 3; slot++)
                    {
                        string path = $"slot{slot}.json";
                        Console.WriteLine($"Slot {slot}: {Describe(path)}");
                    }

                    string Describe(string path)
                    {
                        try
                        {
                            Hero hero = JsonSerializer.Deserialize<Hero>(File.ReadAllText(path))
                                ?? throw new JsonException("The save holds no hero.");
                            return $"{hero.Name}, level {hero.Level}";
                        }
                        catch (FileNotFoundException)
                        {
                            return "empty";
                        }
                        catch (JsonException)
                        {
                            return "damaged";
                        }
                    }

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Level { get; set; }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.8.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Gold that won't load",
                Prompt = """
                    Purse keeps its gold behind a private set accessor, so only Earn can change it. JsonSerializer saves Gold, but can't set it when loading, so the purse comes back empty. Keep the private set accessor. Instead, give Purse a constructor that takes the gold, `public Purse(int gold)`, and make it the class's only constructor: JsonSerializer then passes the saved gold to it. Fix the program so it prints:

                    ```text
                    {"Gold":45}
                    Loaded: 45 gold
                    ```
                    """,
                StarterCode = """
                    using System.Text.Json;

                    Purse purse = new Purse();
                    purse.Earn(30);
                    purse.Earn(15);
                    string json = JsonSerializer.Serialize(purse);
                    Console.WriteLine(json);

                    Purse loaded = JsonSerializer.Deserialize<Purse>(json) ?? throw new JsonException("No purse.");
                    Console.WriteLine($"Loaded: {loaded.Gold} gold");

                    class Purse
                    {
                        public int Gold { get; private set; }

                        public void Earn(int amount) => Gold += amount;
                    }
                    """,
                ExpectedOutput = """
                    {"Gold":45}
                    Loaded: 45 gold
                    """,
                MustContain = ["private set;", "public Purse(int gold)"],
                Hint = "The parameter's name, gold, matches the property's name, Gold, if you ignore capitals, which is how JsonSerializer pairs them. The first line now needs new Purse(0).",
                Solution = """
                    using System.Text.Json;

                    Purse purse = new Purse(0);
                    purse.Earn(30);
                    purse.Earn(15);
                    string json = JsonSerializer.Serialize(purse);
                    Console.WriteLine(json);

                    Purse loaded = JsonSerializer.Deserialize<Purse>(json) ?? throw new JsonException("No purse.");
                    Console.WriteLine($"Loaded: {loaded.Gold} gold");

                    class Purse
                    {
                        public Purse(int gold)
                        {
                            Gold = gold;
                        }

                        public int Gold { get; private set; }

                        public void Earn(int amount) => Gold += amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Settings that last",
                Prompt = """
                    Emberfall keeps the player's settings in settings.json. Write a class `Settings` with three properties and their defaults: `TextSize` 16, `ShowHints` true and `ReadingSpeed` "Normal". Then write:

                    - `Settings Load(string path)`, which gives back the settings in the file, or new default settings when the file is missing, damaged or holds null. Catch FileNotFoundException and JsonException together, with one catch block and a filter (lesson 4.1.8).
                    - `string Describe(Settings settings)`, which gives back `text size SIZE, hints on` (or `off`), `, SPEED speed`.

                    Load the settings, which on the first run don't exist, and print them. Set the text size to 20 and hints off, and save them. Load them again and print them. Then write `{"TextSize":` into the file, which is cut short, and load and print once more:

                    ```text
                    First run: text size 16, hints on, Normal speed
                    Next run: text size 20, hints off, Normal speed
                    Damaged file: text size 16, hints on, Normal speed
                    ```
                    """,
                ExpectedOutput = """
                    First run: text size 16, hints on, Normal speed
                    Next run: text size 20, hints off, Normal speed
                    Damaged file: text size 16, hints on, Normal speed
                    """,
                MustContain = ["JsonSerializer.Deserialize<Settings>(", "JsonSerializer.Serialize(", "when (", "JsonException"],
                MustNotContain = ["WriteLine(\"First", "WriteLine(\"Next"],
                Hint = "Load's try block returns Deserialize<Settings>(...) ?? new Settings(). Its catch is catch (Exception ex) when (ex is FileNotFoundException or JsonException), which also returns new Settings().",
                Solution = """
                    using System.Text.Json;

                    Settings settings = Load("settings.json");
                    Console.WriteLine($"First run: {Describe(settings)}");

                    settings.TextSize = 20;
                    settings.ShowHints = false;
                    File.WriteAllText("settings.json", JsonSerializer.Serialize(settings));
                    Console.WriteLine($"Next run: {Describe(Load("settings.json"))}");

                    File.WriteAllText("settings.json", "{\"TextSize\":");
                    Console.WriteLine($"Damaged file: {Describe(Load("settings.json"))}");

                    Settings Load(string path)
                    {
                        try
                        {
                            return JsonSerializer.Deserialize<Settings>(File.ReadAllText(path)) ?? new Settings();
                        }
                        catch (Exception ex) when (ex is FileNotFoundException or JsonException)
                        {
                            return new Settings();
                        }
                    }

                    string Describe(Settings settings)
                    {
                        string hints = settings.ShowHints ? "on" : "off";
                        return $"text size {settings.TextSize}, hints {hints}, {settings.ReadingSpeed} speed";
                    }

                    class Settings
                    {
                        public int TextSize { get; set; } = 16;
                        public bool ShowHints { get; set; } = true;
                        public string ReadingSpeed { get; set; } = "Normal";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.8.3.d1",
                Prompt = """
                    This program should print Ayla as JSON, but it doesn't compile. Sharpen shows:

                    ```text
                    CS0103: The name 'JsonSerializer' does not exist in the current context
                    ```

                    Fix it so it prints:

                    ```text
                    {"Name":"Ayla","Level":5}
                    ```
                    """,
                BrokenCode = """
                    Hero ayla = new Hero { Name = "Ayla", Level = 5 };
                    Console.WriteLine(JsonSerializer.Serialize(ayla));

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Level { get; set; }
                    }
                    """,
                ExpectedOutput = """
                    {"Name":"Ayla","Level":5}
                    """,
                Hint = "JsonSerializer lives in a namespace the implicit usings leave out. Which one?",
                Solution = """
                    using System.Text.Json;

                    Hero ayla = new Hero { Name = "Ayla", Level = 5 };
                    Console.WriteLine(JsonSerializer.Serialize(ayla));

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Level { get; set; }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.8.3.d2",
                Prompt = """
                    This program writes Cora's save by hand and loads it, but she loads with no name and level 0, and nothing reports an error. The program prints `Loaded: , level 0`. Fix the JSON in the file, so it prints:

                    ```text
                    Loaded: Cora, level 7
                    ```
                    """,
                BrokenCode = """"
                    using System.Text.Json;

                    File.WriteAllText("hero.json", """{"name":"Cora","level":7}""");
                    Hero hero = JsonSerializer.Deserialize<Hero>(File.ReadAllText("hero.json"))
                        ?? throw new JsonException("The save holds no hero.");
                    Console.WriteLine($"Loaded: {hero.Name}, level {hero.Level}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Level { get; set; }
                    }
                    """",
                ExpectedOutput = "Loaded: Cora, level 7",
                Hint = "Compare the names in the JSON with the properties' names, letter by letter. By default, capitals count.",
                Solution = """"
                    using System.Text.Json;

                    File.WriteAllText("hero.json", """{"Name":"Cora","Level":7}""");
                    Hero hero = JsonSerializer.Deserialize<Hero>(File.ReadAllText("hero.json"))
                        ?? throw new JsonException("The save holds no hero.");
                    Console.WriteLine($"Loaded: {hero.Name}, level {hero.Level}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Level { get; set; }
                    }
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does JsonSerializer.Serialize(hero) give back?",
                null,
                ["A string of JSON", "A Hero", "A file called hero.json", "A byte for each property"],
                0,
                "Serialize writes the object as JSON text. Saving it to a file is a separate step, such as File.WriteAllText."),
            new QuizQuestion(
                "Which members does JsonSerializer save, with no settings?",
                null,
                ["Public properties", "Public fields", "Every field and property, private ones included", "Only the properties set in the constructor"],
                0,
                "Public properties, computed ones included. Fields and private members are left out unless you ask."),
            new QuizQuestion(
                "Why can Deserialize<Hero> give back null?",
                null,
                ["Because the JSON text null deserializes to null", "Because the file might be missing", "Because every class is nullable", "Because it can't make a Hero without a constructor"],
                0,
                "null is valid JSON. A missing file and broken JSON are exceptions, not null."),
            new QuizQuestion(
                "What happens when the JSON holds a name the class doesn't have?",
                null,
                ["It's skipped", "Deserialize throws a JsonException", "A new property is added to the class", "It goes into the first property"],
                0,
                "Unknown names are skipped. It's names the class has but the JSON spells differently that cause silent trouble."),
            new QuizQuestion(
                "What does Deserialize throw when the text isn't JSON at all?",
                null,
                ["A JsonException", "A FileNotFoundException", "A FormatException", "Nothing: it gives back null"],
                0,
                "Broken JSON, or values that don't fit their properties, make it throw a JsonException, whose Path says where."),
        ],
        RecapCards =
        [
            new RecapCard("4.8.3.c1", "How do you turn an object into JSON, and back?", "JsonSerializer.Serialize(value) gives back a string of JSON; JsonSerializer.Deserialize<T>(json) gives back a T?, from System.Text.Json."),
            new RecapCard("4.8.3.c2", "What does JsonSerializer save by default?", "An object's public properties, in the order they're declared, with their C# names. Fields and private members are left out."),
            new RecapCard("4.8.3.c3", "What does loading need from a class?", "A public constructor it can use, either with no parameters or as the only one, and properties with public set or init accessors."),
            new RecapCard("4.8.3.c4", "What can go wrong when loading JSON, and what do you catch?", "The file can be missing (FileNotFoundException), or the text broken or the wrong shape (JsonException). The JSON can also be null."),
        ],
    };

    private static LessonContent OptionsIndentingNamesAndEnums() => new()
    {
        LessonId = "4.8.4",
        Concept = """
            Every choice JsonSerializer has made so far was a default: no spaces at all, names exactly as they're written in C#, and enums as numbers. A JsonSerializerOptions object changes them. Make one, set what you want, and hand it to Serialize and Deserialize.

            **Why you'd want it.** A save that a person might open should be laid out to read. A file shared with a tool that expects `maxHealth` shouldn't have to say MaxHealth. And a hero's class saved as 1 is a trap: put a new class at the start of the enum, and every old save loads as the wrong one.

            Think of the house style of a guild of scribes: how wide the margins are, how names are spelt, whether numbers are written in words. Every scribe copies the same text, but every page from the guild looks the same.

            **The smallest program:**

            ```
            using System.Text.Json;

            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            Hero ayla = new Hero { Name = "Ayla", Level = 5 };
            Console.WriteLine(JsonSerializer.Serialize(ayla, options));

            class Hero
            {
                public string Name { get; set; } = "";
                public int Level { get; set; }
            }
            ```

            ```text
            {
              "Name": "Ayla",
              "Level": 5
            }
            ```

            **Piece by piece:**

            - JsonSerializerOptions is a class in System.Text.Json. It's made with new, and set up with an object initializer (lesson 2.4.5).
            - `WriteIndented = true` puts each value on a line of its own, indented two spaces for each level, with a space after each colon.
            - The options are the second argument. Deserialize takes them the same way: `JsonSerializer.Deserialize<Hero>(json, options)`.

            **Names.** A **naming policy** is a rule that changes property names as they're written to JSON, such as camelCase, so C# and JSON can each keep their own style. Set one with PropertyNamingPolicy:

            ```
            JsonSerializerOptions options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            ```

            With it, MaxHealth is written `maxHealth`, and loading uses the same rule, so `maxHealth` fills MaxHealth again. JsonNamingPolicy has others: SnakeCaseLower writes `max_health`, and KebabCaseLower writes `max-health`.

            **Matching loosely.** `PropertyNameCaseInsensitive = true` makes loading ignore capitals: `level`, `Level` and `LEVEL` all fill Level. It changes loading only. It's useful for files that people write by hand.

            **Enums as names.** By default an enum is saved as its underlying value (lesson 1.16.3), a number. A JsonStringEnumConverter, from the System.Text.Json.Serialization namespace, saves its name instead:

            ```
            options.Converters.Add(new JsonStringEnumConverter());
            ```

            Converters is a list inside the options. Add this converter, and HeroClass.Ranger is saved as `"Ranger"`, not 1, and loaded from `"Ranger"`. Hand it a naming policy, `new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)`, and it's saved as `"ranger"`. Lesson 4.8.8 writes converters of your own.

            **One options object, made once.** An options object remembers what it has worked out about each type, so reusing one is quicker than making a new one for every call, and it can never drift from the one you saved with. Once it's been used, it's locked: changing a setting after that throws an exception. So make it once, with everything set, and keep it in a static readonly field (lesson 2.6.3):

            ```
            static class SaveFiles
            {
                private static readonly JsonSerializerOptions Options = CreateOptions();

                private static JsonSerializerOptions CreateOptions()
                {
                    JsonSerializerOptions options = new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    };
                    options.Converters.Add(new JsonStringEnumConverter());
                    return options;
                }
            }
            ```

            **The rules:**

            1. Make one JsonSerializerOptions, set everything, and reuse it.
            2. Pass the same options to Serialize and to Deserialize.
            3. WriteIndented for files that people read.
            4. A naming policy for the JSON's own style of names, such as camelCase.
            5. Enums as names, with a JsonStringEnumConverter.

            **Common mistakes:**

            - Options passed to Serialize but not to Deserialize. The file says `name`, the class says Name, and every value loads empty, with no error.
            - A new options object for every call. It works, but every call does the same work again.
            - Changing an options object after it's been used: it throws.
            - No `using System.Text.Json.Serialization;`: **CS0246**, The type or namespace name 'JsonStringEnumConverter' could not be found.
            - Enums saved as numbers, and then a new value put in the middle of the enum: every old save now loads the wrong one.
            """,
        UnderTheHood = """
            **What a naming policy is.** JsonNamingPolicy is an abstract class with one method to override, ConvertName, which takes a C# name and gives back the JSON name. CamelCase is a ready-made subclass. Saving uses it to make each name, and loading uses it to know which JSON name belongs to which property. It runs once for each property, when the options make their plan for a type, not on every save.

            **The defaults, all together.** With no options, JsonSerializer writes no extra spaces, keeps C# names, matches names exactly when loading, writes enums as numbers, leaves fields out, refuses comments and commas after the last item, and refuses numbers in quotes. Each of those is a setting you can change.

            **Web defaults.** .NET has a ready-made, read-only set of options for web programs, JsonSerializerOptions.Web: camelCase names, loading that ignores capitals, and numbers that may be read from strings. You'll meet it in other people's code.

            **Indents.** Two spaces is the usual indent, and the IndentSize option changes it.

            **Dictionary keys.** A naming policy changes property names only. The keys of a dictionary (lesson 4.8.6) have a setting of their own, DictionaryKeyPolicy.
            """,
        Examples =
        [
            new WorkedExample(
                "Laid out to read",
                """
                using System.Text.Json;

                JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                Hero ayla = new Hero { Name = "Ayla", Level = 5 };
                Console.WriteLine(JsonSerializer.Serialize(ayla, options));

                class Hero
                {
                    public string Name { get; set; } = "";
                    public int Level { get; set; }
                }
                """,
                """
                This prints:

                ```text
                {
                  "Name": "Ayla",
                  "Level": 5
                }
                ```

                The program from the Concept. The options object is made once, with WriteIndented set, and passed to Serialize as its second argument. The JSON is the same data as before, laid out over four lines.

                **Try this:** call Serialize without the options, on the next line. Both forms are the same JSON, one for programs and one for people.
                """),
            new WorkedExample(
                "camelCase, both ways",
                """
                using System.Text.Json;

                JsonSerializerOptions options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

                Hero cora = new Hero { Name = "Cora", MaxHealth = 120, Health = 95 };
                string json = JsonSerializer.Serialize(cora, options);
                Console.WriteLine(json);

                Hero loaded = JsonSerializer.Deserialize<Hero>(json, options) ?? throw new JsonException("No hero.");
                Console.WriteLine($"{loaded.Name}: {loaded.Health}/{loaded.MaxHealth}");

                class Hero
                {
                    public string Name { get; set; } = "";
                    public int MaxHealth { get; set; }
                    public int Health { get; set; }
                }
                """,
                """
                This prints:

                ```text
                {"name":"Cora","maxHealth":120,"health":95}
                Cora: 95/120
                ```

                Each property's name now starts with a small letter, and every word after the first keeps its capital: that's camelCase (lesson 1.2.6). The value "Cora" keeps its capital, because a naming policy changes names, never values.

                The same options go to Deserialize, so `maxHealth` is matched back to MaxHealth.

                **Try this:** leave the options out of Deserialize. It still runs, but prints `: 0/0`, because no name in the JSON matches a property exactly.
                """),
            new WorkedExample(
                "Classes by name",
                """"
                using System.Text.Json;
                using System.Text.Json.Serialization;

                Hero ayla = new Hero { Name = "Ayla", Class = HeroClass.Ranger };
                Console.WriteLine(JsonSerializer.Serialize(ayla));

                JsonSerializerOptions options = new JsonSerializerOptions();
                options.Converters.Add(new JsonStringEnumConverter());
                Console.WriteLine(JsonSerializer.Serialize(ayla, options));

                Hero bram = JsonSerializer.Deserialize<Hero>("""{"Name":"Bram","Class":"Cleric"}""", options)
                    ?? throw new JsonException("No hero.");
                Console.WriteLine($"{bram.Name} is a {bram.Class}.");

                enum HeroClass { Guardian, Ranger, Cleric }

                class Hero
                {
                    public string Name { get; set; } = "";
                    public HeroClass Class { get; set; }
                }
                """",
                """
                This prints:

                ```text
                {"Name":"Ayla","Class":1}
                {"Name":"Ayla","Class":"Ranger"}
                Bram is a Cleric.
                ```

                Without the converter, Ranger is saved as 1, its place in the enum counting from 0. With it, the save says Ranger, and loading reads "Cleric" back into HeroClass.Cleric.

                Now picture version 2 of the game adding an Oathknight at the start of the enum. Every value after it moves up one, so an old save's 1, which meant Ranger, now loads as Guardian. The saves with names still load right.

                **Try this:** hand the converter a naming policy: `new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)`. Ayla's class is then saved as "ranger".
                """),
            new WorkedExample(
                "One set of options for the whole game",
                """
                using System.Text.Json;
                using System.Text.Json.Serialization;

                SaveFiles.Save("hero.json", new Hero { Name = "Dain", Class = HeroClass.Guardian, Level = 9 });
                Console.WriteLine(File.ReadAllText("hero.json"));

                Hero loaded = SaveFiles.Load<Hero>("hero.json");
                Console.WriteLine($"{loaded.Name}, level {loaded.Level} {loaded.Class}");

                static class SaveFiles
                {
                    private static readonly JsonSerializerOptions Options = CreateOptions();

                    public static void Save<T>(string path, T value) => File.WriteAllText(path, JsonSerializer.Serialize(value, Options));

                    public static T Load<T>(string path) =>
                        JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options) ?? throw new JsonException($"{path} holds no save.");

                    private static JsonSerializerOptions CreateOptions()
                    {
                        JsonSerializerOptions options = new JsonSerializerOptions
                        {
                            WriteIndented = true,
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        };
                        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                        return options;
                    }
                }

                enum HeroClass { Guardian, Ranger, Cleric }

                class Hero
                {
                    public string Name { get; set; } = "";
                    public HeroClass Class { get; set; }
                    public int Level { get; set; }
                }
                """,
                """
                This prints:

                ```text
                {
                  "name": "Dain",
                  "class": "guardian",
                  "level": 9
                }
                Dain, level 9 Guardian
                ```

                SaveFiles owns the game's one options object, made once by CreateOptions when the class is first used, and kept in a static readonly field. Save and Load are generic methods (lesson 2.13.2), so the same pair saves a hero, the settings or anything else, always with the same options. Nobody can forget to pass them.

                Load's `?? throw` turns a file holding `null` into a JsonException that names the file, so Load always gives back a real T.

                **Try this:** save a second kind of thing with the same SaveFiles, such as a class Settings with a TextSize. It's camelCase and indented too, without another line of setup.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Text.Json;

                JsonSerializerOptions options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                string json = JsonSerializer.Serialize(new Hero { Name = "Wren", Level = 4 }, options);
                Hero loaded = JsonSerializer.Deserialize<Hero>(json) ?? throw new JsonException("No hero.");
                Console.WriteLine($"[{loaded.Name}] {loaded.Level}");

                class Hero
                {
                    public string Name { get; set; } = "";
                    public int Level { get; set; }
                }
                """,
                "What does this print?",
                ["[] 0", "[Wren] 4", "Nothing: Deserialize throws a JsonException", "[wren] 4"],
                0,
                "The JSON says name and level, but Deserialize was given no options, so it looks for Name and Level exactly. Neither matches, and the hero keeps its starting values."),
            new PredictQuestion(
                """
                using System.Text.Json;

                Console.WriteLine(JsonSerializer.Serialize(new Hero { Class = HeroClass.Cleric }));

                enum HeroClass { Guardian, Ranger, Cleric }

                class Hero
                {
                    public HeroClass Class { get; set; }
                }
                """,
                "What does this print?",
                ["{\"Class\":2}", "{\"Class\":\"Cleric\"}", "{\"Class\":3}", "{\"Class\":\"2\"}"],
                0,
                "Without a JsonStringEnumConverter, an enum is saved as its underlying value. Cleric is third, counting from 0, so it's 2, a number with no quotes."),
            new PredictQuestion(
                """
                using System.Text.Json;

                JsonSerializerOptions options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
                Console.WriteLine(JsonSerializer.Serialize(new Settings { ReadingSpeed = "Slow" }, options));

                class Settings
                {
                    public string ReadingSpeed { get; set; } = "Normal";
                }
                """,
                "What does this print?",
                ["{\"reading_speed\":\"Slow\"}", "{\"readingSpeed\":\"Slow\"}", "{\"reading_speed\":\"slow\"}", "{\"ReadingSpeed\":\"Slow\"}"],
                0,
                "SnakeCaseLower writes each word in lower case, with an underscore between words. It changes the name only: the value stays Slow."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.8.4.e1",
                Tier = ExerciseTier.Core,
                Title = "An indented monster",
                Prompt = """
                    Write a class `Monster` with properties `Name` and `Health`. Make a JsonSerializerOptions with WriteIndented set, and print a Marsh Wolf with 60 health:

                    ```text
                    {
                      "Name": "Marsh Wolf",
                      "Health": 60
                    }
                    ```
                    """,
                ExpectedOutput = """
                    {
                      "Name": "Marsh Wolf",
                      "Health": 60
                    }
                    """,
                MustContain = ["WriteIndented = true", "JsonSerializer.Serialize("],
                MustNotContain = ["\"Health\": 60"],
                Hint = "Make the options with an object initializer, then pass them as Serialize's second argument.",
                Solution = """
                    using System.Text.Json;

                    JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                    Monster wolf = new Monster { Name = "Marsh Wolf", Health = 60 };
                    Console.WriteLine(JsonSerializer.Serialize(wolf, options));

                    class Monster
                    {
                        public string Name { get; set; } = "";
                        public int Health { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.4.e2",
                Tier = ExerciseTier.Core,
                Title = "camelCase names",
                Prompt = """
                    Write a class `Hero` with properties `Name` and `MaxHealth`. Print Ayla, with 120 maximum health, as JSON with camelCase names:

                    ```text
                    {"name":"Ayla","maxHealth":120}
                    ```
                    """,
                ExpectedOutput = """
                    {"name":"Ayla","maxHealth":120}
                    """,
                MustContain = ["JsonNamingPolicy.CamelCase"],
                MustNotContain = ["\"maxHealth\":120", "\\\"maxHealth\\\":120"],
                Hint = "Set PropertyNamingPolicy in the options' object initializer.",
                Solution = """
                    using System.Text.Json;

                    JsonSerializerOptions options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    Hero ayla = new Hero { Name = "Ayla", MaxHealth = 120 };
                    Console.WriteLine(JsonSerializer.Serialize(ayla, options));

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int MaxHealth { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Rarity by name",
                Prompt = """
                    Write `enum Rarity { Common, Uncommon, Rare, Epic }` and a class `Item` with properties `Name` and `Rarity`. Print the Ember Ring, a rare item, with its rarity saved as a name:

                    ```text
                    {"Name":"Ember Ring","Rarity":"Rare"}
                    ```
                    """,
                ExpectedOutput = """
                    {"Name":"Ember Ring","Rarity":"Rare"}
                    """,
                MustContain = ["new JsonStringEnumConverter()", "using System.Text.Json.Serialization;"],
                MustNotContain = ["\"Rarity\":\"Rare\"", "\\\"Rarity\\\":\\\"Rare\\\""],
                Hint = "Make plain options, then add the converter to their Converters list. A property can share its enum's name: public Rarity Rarity { get; set; }.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    JsonSerializerOptions options = new JsonSerializerOptions();
                    options.Converters.Add(new JsonStringEnumConverter());

                    Item ring = new Item { Name = "Ember Ring", Rarity = Rarity.Rare };
                    Console.WriteLine(JsonSerializer.Serialize(ring, options));

                    enum Rarity { Common, Uncommon, Rare, Epic }

                    class Item
                    {
                        public string Name { get; set; } = "";
                        public Rarity Rarity { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Settings typed by hand",
                Prompt = """"
                    A player edited settings.json by hand, and typed the names any old way. The program loads it with no options, so neither setting matches, and it prints the defaults, `Text size 16, hints on`. Make it load with options that ignore capitals, so it prints:

                    ```text
                    Text size 20, hints off
                    ```
                    """",
                StarterCode = """"
                    using System.Text.Json;

                    File.WriteAllText("settings.json", """{"textsize": 20, "SHOWHINTS": false}""");

                    Settings settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText("settings.json")) ?? new Settings();
                    string hints = settings.ShowHints ? "on" : "off";
                    Console.WriteLine($"Text size {settings.TextSize}, hints {hints}");

                    class Settings
                    {
                        public int TextSize { get; set; } = 16;
                        public bool ShowHints { get; set; } = true;
                    }
                    """",
                ExpectedOutput = "Text size 20, hints off",
                MustContain = ["PropertyNameCaseInsensitive = true"],
                Hint = "camelCase wouldn't help here: textsize and SHOWHINTS aren't camelCase. The option that ignores capitals is PropertyNameCaseInsensitive.",
                Solution = """"
                    using System.Text.Json;

                    File.WriteAllText("settings.json", """{"textsize": 20, "SHOWHINTS": false}""");

                    JsonSerializerOptions options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    Settings settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText("settings.json"), options) ?? new Settings();
                    string hints = settings.ShowHints ? "on" : "off";
                    Console.WriteLine($"Text size {settings.TextSize}, hints {hints}");

                    class Settings
                    {
                        public int TextSize { get; set; } = 16;
                        public bool ShowHints { get; set; } = true;
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.8.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: one set of options",
                Prompt = """
                    Without looking back, write `enum Role { Protector, Healer, Scout }` and a class `Companion` with properties `Name`, `Role` and `Loyalty`. Make one options object: indented, camelCase names, and enums saved as names. Save Tamsin, a healer with 40 loyalty, to companion.json, and print the file. Then load her with the same options, and print:

                    ```text
                    {
                      "name": "Tamsin",
                      "role": "Healer",
                      "loyalty": 40
                    }
                    Loaded: Tamsin the Healer, loyalty 40
                    ```
                    """,
                ExpectedOutput = """
                    {
                      "name": "Tamsin",
                      "role": "Healer",
                      "loyalty": 40
                    }
                    Loaded: Tamsin the Healer, loyalty 40
                    """,
                MustContain = ["WriteIndented = true", "JsonNamingPolicy.CamelCase", "new JsonStringEnumConverter()", "File.ReadAllText(\"companion.json\"), options)"],
                MustNotContain = ["Loaded: Tamsin"],
                Hint = "The converter here has no naming policy of its own, so the role stays Healer, with its capital. Pass options to both Serialize and Deserialize.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    JsonSerializerOptions options = new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    };
                    options.Converters.Add(new JsonStringEnumConverter());

                    Companion tamsin = new Companion { Name = "Tamsin", Role = Role.Healer, Loyalty = 40 };
                    File.WriteAllText("companion.json", JsonSerializer.Serialize(tamsin, options));
                    Console.WriteLine(File.ReadAllText("companion.json"));

                    Companion loaded = JsonSerializer.Deserialize<Companion>(File.ReadAllText("companion.json"), options)
                        ?? throw new JsonException("No companion.");
                    Console.WriteLine($"Loaded: {loaded.Name} the {loaded.Role}, loyalty {loaded.Loyalty}");

                    enum Role { Protector, Healer, Scout }

                    class Companion
                    {
                        public string Name { get; set; } = "";
                        public Role Role { get; set; }
                        public int Loyalty { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "snake_case settings",
                Prompt = """
                    A tool that reads Emberfall's settings expects snake_case names. Write a class `Settings` with properties `TextSize`, `ReadingSpeed` and `ShowHints`, in that order. Print settings with text size 18, reading speed `Slow` and hints on, using the SnakeCaseLower naming policy:

                    ```text
                    {"text_size":18,"reading_speed":"Slow","show_hints":true}
                    ```
                    """,
                ExpectedOutput = """
                    {"text_size":18,"reading_speed":"Slow","show_hints":true}
                    """,
                MustContain = ["JsonNamingPolicy.SnakeCaseLower"],
                MustNotContain = ["text_size\":18", "text_size\\\":18"],
                Hint = "It's the same as camelCase, with a different policy in PropertyNamingPolicy.",
                Solution = """
                    using System.Text.Json;

                    JsonSerializerOptions options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
                    Settings settings = new Settings { TextSize = 18, ReadingSpeed = "Slow", ShowHints = true };
                    Console.WriteLine(JsonSerializer.Serialize(settings, options));

                    class Settings
                    {
                        public int TextSize { get; set; }
                        public string ReadingSpeed { get; set; } = "Normal";
                        public bool ShowHints { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Options that are locked",
                Prompt = """
                    This program wants one potion on one line and the next one laid out to read, so it changes WriteIndented between the two. But an options object is locked once it's been used, and the program crashes. Give it a second options object, `JsonSerializerOptions indented = new JsonSerializerOptions { WriteIndented = true };`, for the second potion, so it prints:

                    ```text
                    {"Name":"Ember Tonic","Heal":30}
                    {
                      "Name": "Frost Salve",
                      "Heal": 20
                    }
                    ```
                    """,
                StarterCode = """
                    using System.Text.Json;

                    JsonSerializerOptions options = new JsonSerializerOptions();
                    Console.WriteLine(JsonSerializer.Serialize(new Potion { Name = "Ember Tonic", Heal = 30 }, options));

                    options.WriteIndented = true;
                    Console.WriteLine(JsonSerializer.Serialize(new Potion { Name = "Frost Salve", Heal = 20 }, options));

                    class Potion
                    {
                        public string Name { get; set; } = "";
                        public int Heal { get; set; }
                    }
                    """,
                ExpectedOutput = """
                    {"Name":"Ember Tonic","Heal":30}
                    {
                      "Name": "Frost Salve",
                      "Heal": 20
                    }
                    """,
                MustContain = ["new JsonSerializerOptions { WriteIndented = true }"],
                MustNotContain = ["options.WriteIndented = true"],
                Hint = "Don't change the first options at all. Make the second object, with WriteIndented set in its initializer, and pass it for the Frost Salve.",
                Solution = """
                    using System.Text.Json;

                    JsonSerializerOptions options = new JsonSerializerOptions();
                    JsonSerializerOptions indented = new JsonSerializerOptions { WriteIndented = true };
                    Console.WriteLine(JsonSerializer.Serialize(new Potion { Name = "Ember Tonic", Heal = 30 }, options));
                    Console.WriteLine(JsonSerializer.Serialize(new Potion { Name = "Frost Salve", Heal = 20 }, indented));

                    class Potion
                    {
                        public string Name { get; set; } = "";
                        public int Heal { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The game's save files",
                Prompt = """
                    Write `static class SaveFiles` with one private static readonly options object, made once by a private static method CreateOptions: indented, camelCase names, and enums saved as camelCase names. Give it two generic methods:

                    - `Save<T>(string path, T value)`, which writes the value's JSON into the file.
                    - `Load<T>(string path)`, which reads the file and gives back a T, throwing a JsonException with the message `PATH holds no save.` when it holds null.

                    With `enum HeroClass { Guardian, Ranger, Cleric }` and a class `Hero` with properties `Name`, `Class` and `Level`: save Wren, a level 4 ranger, to hero.json and print the file. Load her and print a line about her. Then write `null` into empty.json, try to load a Hero from it, catch the JsonException, and print its message:

                    ```text
                    {
                      "name": "Wren",
                      "class": "ranger",
                      "level": 4
                    }
                    Wren is a level 4 Ranger.
                    empty.json holds no save.
                    ```
                    """,
                ExpectedOutput = """
                    {
                      "name": "Wren",
                      "class": "ranger",
                      "level": 4
                    }
                    Wren is a level 4 Ranger.
                    empty.json holds no save.
                    """,
                MustContain = ["static class SaveFiles", "private static readonly JsonSerializerOptions", "Load<T>(string path)", "Save<T>(string path, T value)", "new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)"],
                MustNotContain = ["WriteLine(\"empty.json", "WriteLine(\"Wren"],
                Hint = "Load is Deserialize<T> with the options, then ?? throw new JsonException($\"{path} holds no save.\"). The ?? works on a T? even though T could be anything.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    SaveFiles.Save("hero.json", new Hero { Name = "Wren", Class = HeroClass.Ranger, Level = 4 });
                    Console.WriteLine(File.ReadAllText("hero.json"));

                    Hero wren = SaveFiles.Load<Hero>("hero.json");
                    Console.WriteLine($"{wren.Name} is a level {wren.Level} {wren.Class}.");

                    File.WriteAllText("empty.json", "null");
                    try
                    {
                        SaveFiles.Load<Hero>("empty.json");
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    static class SaveFiles
                    {
                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static void Save<T>(string path, T value) => File.WriteAllText(path, JsonSerializer.Serialize(value, Options));

                        public static T Load<T>(string path) =>
                            JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options) ?? throw new JsonException($"{path} holds no save.");

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public HeroClass Class { get; set; }
                        public int Level { get; set; }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.8.4.d1",
                Prompt = """
                    This program saves Wren with camelCase names and loads her back, but she loads with no name and level 0: it prints `Loaded: , level 0`. Fix it so it prints:

                    ```text
                    Loaded: Wren, level 4
                    ```
                    """,
                BrokenCode = """
                    using System.Text.Json;

                    JsonSerializerOptions options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    File.WriteAllText("hero.json", JsonSerializer.Serialize(new Hero { Name = "Wren", Level = 4 }, options));

                    Hero loaded = JsonSerializer.Deserialize<Hero>(File.ReadAllText("hero.json")) ?? throw new JsonException("No hero.");
                    Console.WriteLine($"Loaded: {loaded.Name}, level {loaded.Level}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Level { get; set; }
                    }
                    """,
                ExpectedOutput = "Loaded: Wren, level 4",
                Hint = "The file says name and level. Which rule turns those back into Name and Level, and does Deserialize know it?",
                Solution = """
                    using System.Text.Json;

                    JsonSerializerOptions options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    File.WriteAllText("hero.json", JsonSerializer.Serialize(new Hero { Name = "Wren", Level = 4 }, options));

                    Hero loaded = JsonSerializer.Deserialize<Hero>(File.ReadAllText("hero.json"), options) ?? throw new JsonException("No hero.");
                    Console.WriteLine($"Loaded: {loaded.Name}, level {loaded.Level}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Level { get; set; }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.8.4.d2",
                Prompt = """
                    This program should save Bram's class by name, but it doesn't compile. Sharpen shows:

                    ```text
                    CS0246: The type or namespace name 'JsonStringEnumConverter' could not be found (are you missing a using directive or an assembly reference?)
                    ```

                    Fix it so it prints:

                    ```text
                    {"Name":"Bram","Class":"Guardian"}
                    ```
                    """,
                BrokenCode = """
                    using System.Text.Json;

                    JsonSerializerOptions options = new JsonSerializerOptions();
                    options.Converters.Add(new JsonStringEnumConverter());
                    Console.WriteLine(JsonSerializer.Serialize(new Hero { Name = "Bram", Class = HeroClass.Guardian }, options));

                    enum HeroClass { Guardian, Ranger, Cleric }

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public HeroClass Class { get; set; }
                    }
                    """,
                ExpectedOutput = """
                    {"Name":"Bram","Class":"Guardian"}
                    """,
                Hint = "JsonStringEnumConverter isn't in System.Text.Json itself, but in a namespace inside it.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    JsonSerializerOptions options = new JsonSerializerOptions();
                    options.Converters.Add(new JsonStringEnumConverter());
                    Console.WriteLine(JsonSerializer.Serialize(new Hero { Name = "Bram", Class = HeroClass.Guardian }, options));

                    enum HeroClass { Guardian, Ranger, Cleric }

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public HeroClass Class { get; set; }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does WriteIndented = true change?",
                null,
                ["It lays the JSON out over many lines, indented, for people to read", "It sorts the properties by name", "It makes the names camelCase", "It saves fields as well as properties"],
                0,
                "The data is the same, only spread out. Without it, the JSON has no extra spaces at all."),
            new QuizQuestion(
                "What is a naming policy?",
                null,
                ["A rule that changes property names as they're written to JSON, such as camelCase", "A rule that checks names aren't too long", "A list of the properties to leave out", "A rule that changes the values of strings"],
                0,
                "It changes the names only, never the values, and loading uses the same rule to match names back to properties."),
            new QuizQuestion(
                "A program saves with camelCase options and loads with no options. What happens?",
                null,
                ["Every property loads with its starting value, with no error", "Deserialize throws a JsonException", "It loads correctly: JSON ignores capitals", "The compiler reports an error"],
                0,
                "Without options, loading matches names exactly. name never matches Name, so nothing is set. Pass the same options both ways."),
            new QuizQuestion(
                "Why save enums as names rather than numbers?",
                null,
                ["A new value put in the middle of the enum changes the numbers, so old saves would load the wrong one", "Numbers can't be saved in JSON", "Names take less space", "Enums can't be loaded from numbers"],
                0,
                "A name still means the same value after the enum changes. A number only means its place in the list."),
            new QuizQuestion(
                "Why keep one options object in a static readonly field?",
                null,
                ["It remembers what it has worked out about each type, and can't drift from the one you saved with", "Options can only be made once in a program", "A static field is the only place JsonSerializer looks", "So it can be changed later in the program"],
                0,
                "Reusing one is quicker, and every save and load agrees. Once used, it's locked, so it can't be changed anyway."),
        ],
        RecapCards =
        [
            new RecapCard("4.8.4.c1", "How do you give JsonSerializer settings?", "Make a JsonSerializerOptions, set what you want, and pass it as the second argument to Serialize and to Deserialize."),
            new RecapCard("4.8.4.c2", "What is a naming policy?", "A rule that changes property names as they're written to JSON, such as JsonNamingPolicy.CamelCase, and that loading uses to match them back."),
            new RecapCard("4.8.4.c3", "How do you save an enum as its name?", "Add a JsonStringEnumConverter, from System.Text.Json.Serialization, to the options' Converters list."),
            new RecapCard("4.8.4.c4", "Why make the options once?", "They remember their work for each type, every save and load then agrees, and once they've been used they're locked anyway."),
        ],
    };

    private static LessonContent AttributesThatShapeJson() => new()
    {
        LessonId = "4.8.5",
        Concept = """
            Options change every type at once. Sometimes one property needs a rule of its own: its name in the file must stay `hp` whatever it's called in C#, or it shouldn't be saved at all, or a save without it is broken. Attributes (lesson 1.16.4) from the System.Text.Json.Serialization namespace put the rule right on the property.

            **Why you'd want it.** Emberfall's saves outlive its code. Rename Health to HitPoints next year, and every save already on a player's device still says Health. With the JSON name fixed by an attribute, the code can change while the file stays the same. And a save shouldn't hold what the game can work out again, such as a hero's maximum health from her level.

            Think of the labels on crates in a removal van: "This way up", "Fragile", "Don't pack". The movers have their usual way of doing things, and a label on one crate overrides it, for that crate only.

            **The smallest program:**

            ```
            using System.Text.Json;
            using System.Text.Json.Serialization;

            Hero ayla = new Hero { Name = "Ayla", Health = 90, Level = 5 };
            Console.WriteLine(JsonSerializer.Serialize(ayla));

            class Hero
            {
                public string Name { get; set; } = "";

                [JsonPropertyName("hp")]
                public int Health { get; set; }

                public int Level { get; set; }

                [JsonIgnore]
                public int MaxHealth => 50 + Level * 14;
            }
            ```

            ```text
            {"Name":"Ayla","hp":90,"Level":5}
            ```

            **Piece by piece:**

            - `[JsonPropertyName("hp")]` gives Health its own name in the JSON, for saving and for loading. It wins over any naming policy in the options.
            - `[JsonIgnore]` leaves MaxHealth out completely: it's never saved and never loaded. It's worked out from the level, so saving it would only let the two disagree.

            **Five attributes.** All of them live in System.Text.Json.Serialization:

            - `[JsonPropertyName("name")]`: this property's name in the JSON.
            - `[JsonIgnore]`: leave this property out. Given a condition, it's left out only sometimes: `[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]` skips it while it's null, so a hero with no companion has no `"Companion":null` in her save.
            - `[JsonRequired]`: the JSON must hold this property, or Deserialize throws a JsonException. A save with no name is broken, and it's better to know straight away than to load a nameless hero. C#'s own `required` (lesson 2.4.6) means the same to JsonSerializer.
            - `[JsonInclude]`: save and load this property even though it isn't fully public, such as one with a private set accessor. Encapsulation (lesson 2.2.2) stays, and loading still works.
            - `[JsonConstructor]`: when a class has several constructors, the one to load with.

            **Settings in an attribute.** `Condition = JsonIgnoreCondition.WhenWritingNull` sets a property of the attribute, the way an object initializer sets a property of an object. JsonIgnoreCondition is an enum with four values: Never, Always, WhenWritingDefault and WhenWritingNull.

            **A purse that stays private:**

            ```
            class Purse
            {
                [JsonInclude]
                public int Gold { get; private set; }

                public void Earn(int amount) => Gold += amount;
            }
            ```

            Only Earn can change Gold in the game's code, but loading can still set it.

            **Choosing a constructor:**

            ```
            class Hero
            {
                public Hero(string name)
                    : this(name, 1)
                {
                }

                [JsonConstructor]
                public Hero(string name, int level)
                {
                    Name = name;
                    Level = level;
                }

                public string Name { get; }

                public int Level { get; }
            }
            ```

            New heroes start at level 1 through the short constructor. Loading uses the one marked [JsonConstructor], and passes the JSON's values to its parameters by name. The properties have no set accessors, so the constructor is the only way in.

            **The rules:**

            1. `using System.Text.Json.Serialization;` for the attributes.
            2. Fix a property's JSON name with [JsonPropertyName] when the file mustn't change with the code.
            3. [JsonIgnore] what the game can work out again, or must never save.
            4. [JsonRequired] what a save can't do without.
            5. [JsonInclude] to load a property with a private set accessor, and [JsonConstructor] to choose a constructor.

            **Common mistakes:**

            - A name in [JsonPropertyName] that doesn't match the file, such as "HP" where the file says "hp". Names are matched exactly, so the value silently loads as 0.
            - [JsonIgnore] on something the game needs, such as Gold. It's never saved, and every load starts from nothing.
            - Two public constructors with parameters, no parameterless one, and no [JsonConstructor]. JsonSerializer can't choose, and Deserialize throws.
            - No `using System.Text.Json.Serialization;`: **CS0246**, The type or namespace name 'JsonIgnore' could not be found, and the same for 'JsonIgnoreAttribute'.
            """,
        UnderTheHood = """
            **Attributes are only labels.** An attribute does nothing by itself. It's stored with the property in the compiled program, and JsonSerializer looks for it when it makes its plan for the type. Code that never asks never sees it.

            **Which name wins.** For a property's name in the JSON, [JsonPropertyName] comes first, then the options' naming policy, then the C# name as it's written.

            **Records.** A positional record's properties are made from its parameters, so an attribute needs to say it's meant for the property, with `property:` in front: `record Hero(string Name, [property: JsonPropertyName("hp")] int Health);`. Lesson 4.8.6 is about records.

            **Leaving out defaults.** WhenWritingDefault skips a value while it's its type's default value (lesson 2.1.4), such as 0 for an int, which keeps a save small. Loading then relies on the property starting at that default, so use it with care.

            **For every type at once.** Several attributes have an options version too: `DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull` in the options leaves out every null property of every type.
            """,
        Examples =
        [
            new WorkedExample(
                "A name of its own, and a value left out",
                """
                using System.Text.Json;
                using System.Text.Json.Serialization;

                Hero ayla = new Hero { Name = "Ayla", Health = 90, Level = 5 };
                Console.WriteLine(JsonSerializer.Serialize(ayla));

                class Hero
                {
                    public string Name { get; set; } = "";

                    [JsonPropertyName("hp")]
                    public int Health { get; set; }

                    public int Level { get; set; }

                    [JsonIgnore]
                    public int MaxHealth => 50 + Level * 14;
                }
                """,
                """
                This prints:

                ```text
                {"Name":"Ayla","hp":90,"Level":5}
                ```

                The program from the Concept. Health goes into the JSON as hp, and MaxHealth doesn't go in at all. Without [JsonIgnore], MaxHealth would be saved, because it's a public property with a get accessor, even though it's worked out from Level.

                **Try this:** rename the Health property to HitPoints, everywhere in the code. The JSON doesn't change: it still says hp, so old saves still load.
                """),
            new WorkedExample(
                "Required, and only when there is one",
                """"
                using System.Text.Json;
                using System.Text.Json.Serialization;

                string[] saves =
                [
                    """{"Name":"Ayla","Companion":"Tamsin"}""",
                    """{"Name":"Bram"}""",
                    """{"Companion":"Tamsin"}""",
                ];

                foreach (string save in saves)
                {
                    try
                    {
                        Hero hero = JsonSerializer.Deserialize<Hero>(save) ?? throw new JsonException("No hero.");
                        Console.WriteLine($"{hero.Name}, travelling with {hero.Companion ?? "nobody"}");
                    }
                    catch (JsonException)
                    {
                        Console.WriteLine("This save has no name, so it can't be loaded.");
                    }
                }

                Console.WriteLine(JsonSerializer.Serialize(new Hero { Name = "Cora" }));

                class Hero
                {
                    [JsonRequired]
                    public string Name { get; set; } = "";

                    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
                    public string? Companion { get; set; }
                }
                """",
                """
                This prints:

                ```text
                Ayla, travelling with Tamsin
                Bram, travelling with nobody
                This save has no name, so it can't be loaded.
                {"Name":"Cora"}
                ```

                Name is required, so the third save, which has a companion but no name, throws a JsonException instead of loading a hero called "". Companion isn't required: Bram's save leaves it out, and it stays null.

                When Cora is saved, her Companion is null, so WhenWritingNull leaves it out of the JSON altogether.

                **Try this:** take [JsonRequired] off. The third save loads, and prints `, travelling with Tamsin`: a hero with no name, which nothing warned you about.
                """),
            new WorkedExample(
                "A purse that stays private",
                """
                using System.Text.Json;
                using System.Text.Json.Serialization;

                Purse purse = new Purse();
                purse.Earn(40);
                string json = JsonSerializer.Serialize(purse);
                Console.WriteLine(json);

                Purse loaded = JsonSerializer.Deserialize<Purse>(json) ?? throw new JsonException("No purse.");
                Console.WriteLine($"Loaded: {loaded.Gold} gold");

                class Purse
                {
                    [JsonInclude]
                    public int Gold { get; private set; }

                    public void Earn(int amount) => Gold += amount;
                }
                """,
                """
                This prints:

                ```text
                {"Gold":40}
                Loaded: 40 gold
                ```

                Gold's set accessor is private, so no code outside Purse can change it: only Earn can. Without [JsonInclude], Deserialize couldn't set it either, and the purse would load with 0. The attribute lets JsonSerializer use the private set accessor, and nobody else.

                **Try this:** remove [JsonInclude]. The save is the same, but the second line says 0 gold.
                """),
            new WorkedExample(
                "Choosing a constructor",
                """"
                using System.Text.Json;
                using System.Text.Json.Serialization;

                Hero recruit = new Hero("Dain");
                Console.WriteLine(JsonSerializer.Serialize(recruit));

                Hero veteran = JsonSerializer.Deserialize<Hero>("""{"Name":"Dain","Level":9}""") ?? throw new JsonException("No hero.");
                Console.WriteLine($"{veteran.Name} is level {veteran.Level}.");

                class Hero
                {
                    public Hero(string name)
                        : this(name, 1)
                    {
                    }

                    [JsonConstructor]
                    public Hero(string name, int level)
                    {
                        Name = name;
                        Level = level;
                    }

                    public string Name { get; }

                    public int Level { get; }
                }
                """",
                """
                This prints:

                ```text
                {"Name":"Dain","Level":1}
                Dain is level 9.
                ```

                The game makes a new recruit with the short constructor, which chains to the long one (lesson 2.4.4). Loading uses the constructor marked [JsonConstructor], matching its parameters, name and level, to the JSON's Name and Level, capitals aside.

                Name and Level have no set accessors at all, so a loaded hero can't be changed by anything but a constructor.

                **Try this:** remove [JsonConstructor]. Hero has two constructors that take parameters and none that doesn't, so JsonSerializer can't choose one, and Deserialize throws.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Text.Json;
                using System.Text.Json.Serialization;

                Console.WriteLine(JsonSerializer.Serialize(new Torch { Fuel = 30 }));

                class Torch
                {
                    [JsonPropertyName("oil")]
                    public int Fuel { get; set; }

                    [JsonIgnore]
                    public bool Lit => Fuel > 0;
                }
                """,
                "What does this print?",
                ["{\"oil\":30}", "{\"Fuel\":30}", "{\"oil\":30,\"Lit\":true}", "{\"Fuel\":30,\"Lit\":true}"],
                0,
                "Fuel is saved under the name oil, and Lit is ignored, so only one property is written."),
            new PredictQuestion(
                """"
                using System.Text.Json;

                Purse purse = JsonSerializer.Deserialize<Purse>("""{"Gold":75}""") ?? throw new JsonException("No purse.");
                Console.WriteLine(purse.Gold);

                class Purse
                {
                    public int Gold { get; private set; }
                }
                """",
                "What does this print?",
                ["0", "75", "Nothing: Deserialize throws a JsonException", "Nothing: it doesn't compile"],
                0,
                "Without [JsonInclude], JsonSerializer only sets properties with a public set or init accessor. Gold's is private, so it's skipped, and stays 0."),
            new PredictQuestion(
                """
                using System.Text.Json;
                using System.Text.Json.Serialization;

                Console.WriteLine(JsonSerializer.Serialize(new Hero { Name = "Wren" }));

                class Hero
                {
                    public string Name { get; set; } = "";

                    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
                    public string? Title { get; set; }
                }
                """,
                "What does this print?",
                ["{\"Name\":\"Wren\"}", "{\"Name\":\"Wren\",\"Title\":null}", "{\"Name\":\"Wren\",\"Title\":\"\"}", "{}"],
                0,
                "Wren has no title, so Title is null, and WhenWritingNull leaves it out of the JSON."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.8.5.e1",
                Tier = ExerciseTier.Core,
                Title = "hp, not Health",
                Prompt = """
                    Write a class `Monster` with properties `Name` and `Health`, where Health is saved under the name `hp`. Print a Marsh Wolf with 60 health:

                    ```text
                    {"Name":"Marsh Wolf","hp":60}
                    ```
                    """,
                ExpectedOutput = """
                    {"Name":"Marsh Wolf","hp":60}
                    """,
                MustContain = ["[JsonPropertyName(\"hp\")]"],
                MustNotContain = ["\"hp\":60", "\\\"hp\\\":60"],
                Hint = "The attribute goes on the line above the property, and needs using System.Text.Json.Serialization;.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Monster wolf = new Monster { Name = "Marsh Wolf", Health = 60 };
                    Console.WriteLine(JsonSerializer.Serialize(wolf));

                    class Monster
                    {
                        public string Name { get; set; } = "";

                        [JsonPropertyName("hp")]
                        public int Health { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Worked out, not saved",
                Prompt = """
                    Write a class `Item` with properties `Name`, `Price` and `Quantity`, and a computed property `TotalValue`, the price times the quantity, which is never saved. Make 20 arrows at 2 gold each, print their JSON, then print their total value:

                    ```text
                    {"Name":"Arrow","Price":2,"Quantity":20}
                    Total value: 40
                    ```
                    """,
                ExpectedOutput = """
                    {"Name":"Arrow","Price":2,"Quantity":20}
                    Total value: 40
                    """,
                MustContain = ["[JsonIgnore]", "=> Price * Quantity"],
                MustNotContain = ["Total value: 40"],
                Hint = "TotalValue is a computed property with =>, and [JsonIgnore] on the line above it keeps it out of the JSON.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Item arrows = new Item { Name = "Arrow", Price = 2, Quantity = 20 };
                    Console.WriteLine(JsonSerializer.Serialize(arrows));
                    Console.WriteLine($"Total value: {arrows.TotalValue}");

                    class Item
                    {
                        public string Name { get; set; } = "";
                        public int Price { get; set; }
                        public int Quantity { get; set; }

                        [JsonIgnore]
                        public int TotalValue => Price * Quantity;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A purse that loads",
                Prompt = """
                    Write a class `Purse` whose `Gold` property has a private set accessor, with a method `Earn(int amount)` that adds to it. Let the purse earn 30 and then 15, print its JSON, then load it back and print the gold:

                    ```text
                    {"Gold":45}
                    Loaded: 45 gold
                    ```

                    Without an attribute, the purse would load with 0.
                    """,
                ExpectedOutput = """
                    {"Gold":45}
                    Loaded: 45 gold
                    """,
                MustContain = ["[JsonInclude]", "private set;"],
                MustNotContain = ["Loaded: 45"],
                Hint = "[JsonInclude] on Gold lets JsonSerializer use its private set accessor.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Purse purse = new Purse();
                    purse.Earn(30);
                    purse.Earn(15);
                    string json = JsonSerializer.Serialize(purse);
                    Console.WriteLine(json);

                    Purse loaded = JsonSerializer.Deserialize<Purse>(json) ?? throw new JsonException("No purse.");
                    Console.WriteLine($"Loaded: {loaded.Gold} gold");

                    class Purse
                    {
                        [JsonInclude]
                        public int Gold { get; private set; }

                        public void Earn(int amount) => Gold += amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A save with no name",
                Prompt = """
                    This program loads two saves. The second has no name, and loads as a hero called "" without a word of warning. Make Name required, so the JSON must hold it, and the program prints:

                    ```text
                    Loaded: Ayla, level 5
                    This save has no name.
                    ```
                    """,
                StarterCode = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string[] saves = ["""{"Name":"Ayla","Level":5}""", """{"Level":3}"""];
                    foreach (string save in saves)
                    {
                        try
                        {
                            Hero hero = JsonSerializer.Deserialize<Hero>(save) ?? throw new JsonException("No hero.");
                            Console.WriteLine($"Loaded: {hero.Name}, level {hero.Level}");
                        }
                        catch (JsonException)
                        {
                            Console.WriteLine("This save has no name.");
                        }
                    }

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Level { get; set; }
                    }
                    """",
                ExpectedOutput = """
                    Loaded: Ayla, level 5
                    This save has no name.
                    """,
                MustContain = ["[JsonRequired]"],
                Hint = "The catch block is already there. One attribute on Name makes Deserialize throw when the JSON leaves it out.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string[] saves = ["""{"Name":"Ayla","Level":5}""", """{"Level":3}"""];
                    foreach (string save in saves)
                    {
                        try
                        {
                            Hero hero = JsonSerializer.Deserialize<Hero>(save) ?? throw new JsonException("No hero.");
                            Console.WriteLine($"Loaded: {hero.Name}, level {hero.Level}");
                        }
                        catch (JsonException)
                        {
                            Console.WriteLine("This save has no name.");
                        }
                    }

                    class Hero
                    {
                        [JsonRequired]
                        public string Name { get; set; } = "";

                        public int Level { get; set; }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.8.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a short save",
                Prompt = """
                    Without looking back, write a class `Hero` with properties `Name`, `Level` and `Gold`, saved under the short names `n`, `lv` and `g`, and a computed property `MaxHealth`, 50 plus 14 for each level, which is never saved. Save Bram, level 3 with 40 gold, and print the JSON. Then load it back and print:

                    ```text
                    {"n":"Bram","lv":3,"g":40}
                    Bram, level 3, 40 gold, 92 max health
                    ```
                    """,
                ExpectedOutput = """
                    {"n":"Bram","lv":3,"g":40}
                    Bram, level 3, 40 gold, 92 max health
                    """,
                MustContain = ["[JsonPropertyName(\"n\")]", "[JsonPropertyName(\"lv\")]", "[JsonPropertyName(\"g\")]", "[JsonIgnore]"],
                MustNotContain = ["92 max"],
                Hint = "Three [JsonPropertyName] attributes and one [JsonIgnore]. The second line comes from the loaded hero, so MaxHealth is worked out again from the loaded level.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Hero bram = new Hero { Name = "Bram", Level = 3, Gold = 40 };
                    string json = JsonSerializer.Serialize(bram);
                    Console.WriteLine(json);

                    Hero loaded = JsonSerializer.Deserialize<Hero>(json) ?? throw new JsonException("No hero.");
                    Console.WriteLine($"{loaded.Name}, level {loaded.Level}, {loaded.Gold} gold, {loaded.MaxHealth} max health");

                    class Hero
                    {
                        [JsonPropertyName("n")]
                        public string Name { get; set; } = "";

                        [JsonPropertyName("lv")]
                        public int Level { get; set; }

                        [JsonPropertyName("g")]
                        public int Gold { get; set; }

                        [JsonIgnore]
                        public int MaxHealth => 50 + Level * 14;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The constructor to load with",
                Prompt = """"
                    Write a class `Quest` with two get-only properties, `Id` and `Step`, and two constructors: `Quest(string id)`, for a quest just started, which chains to `Quest(string id, int step)` with step 0; and the two-parameter one, which loading should use. Print a new quest Z01-Q003 as JSON, then load `{"Id":"Z01-Q007","Step":2}` and print:

                    ```text
                    {"Id":"Z01-Q003","Step":0}
                    Z01-Q007 is at step 2.
                    ```
                    """",
                ExpectedOutput = """
                    {"Id":"Z01-Q003","Step":0}
                    Z01-Q007 is at step 2.
                    """,
                MustContain = ["[JsonConstructor]", ": this(id, 0)"],
                MustNotContain = ["WriteLine(\"Z01-Q007"],
                Hint = "The chaining goes after the short constructor's brackets: : this(id, 0). [JsonConstructor] goes on the line above the long one.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Quest started = new Quest("Z01-Q003");
                    Console.WriteLine(JsonSerializer.Serialize(started));

                    Quest loaded = JsonSerializer.Deserialize<Quest>("""{"Id":"Z01-Q007","Step":2}""") ?? throw new JsonException("No quest.");
                    Console.WriteLine($"{loaded.Id} is at step {loaded.Step}.");

                    class Quest
                    {
                        public Quest(string id)
                            : this(id, 0)
                        {
                        }

                        [JsonConstructor]
                        public Quest(string id, int step)
                        {
                            Id = id;
                            Step = step;
                        }

                        public string Id { get; }

                        public int Step { get; }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.8.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Travelling alone",
                Prompt = """
                    Write a class `Hero` with a `Name` and a nullable `Companion`, which is left out of the JSON while it's null. Print Ayla, travelling with Tamsin, and Bram, who travels alone, from an array, one on each line:

                    ```text
                    {"Name":"Ayla","Companion":"Tamsin"}
                    {"Name":"Bram"}
                    ```
                    """,
                ExpectedOutput = """
                    {"Name":"Ayla","Companion":"Tamsin"}
                    {"Name":"Bram"}
                    """,
                MustContain = ["JsonIgnoreCondition.WhenWritingNull", "string? Companion"],
                MustNotContain = ["\"Companion\":\"Tamsin\"", "\\\"Companion\\\":\\\"Tamsin\\\""],
                Hint = "[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] goes on Companion. Bram's object initializer simply doesn't set it.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Hero[] party = [new Hero { Name = "Ayla", Companion = "Tamsin" }, new Hero { Name = "Bram" }];
                    foreach (Hero hero in party)
                    {
                        Console.WriteLine(JsonSerializer.Serialize(hero));
                    }

                    class Hero
                    {
                        public string Name { get; set; } = "";

                        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
                        public string? Companion { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A save that outlives the code",
                Prompt = """"
                    Write a class `Hero` whose JSON names are fixed in lower case, whatever the code calls them:

                    - `Name`, saved as `name`, and required.
                    - `Level`, saved as `level`.
                    - `Gold`, saved as `gold`, with a private set accessor that loading can still use, and a method `Earn(int amount)`.
                    - `Rank`, never saved: `Veteran` from level 10, and `Novice` below.

                    Load the two saves `{"name":"Ayla","level":12,"gold":300}` and `{"level":3,"gold":10}`, printing a line for each, or `A save with no name can't be loaded.` when it throws. Then make Bram at level 3, let him earn 40 gold, and print his JSON:

                    ```text
                    Ayla, level 12 Veteran, 300 gold
                    A save with no name can't be loaded.
                    {"name":"Bram","level":3,"gold":40}
                    ```
                    """",
                ExpectedOutput = """
                    Ayla, level 12 Veteran, 300 gold
                    A save with no name can't be loaded.
                    {"name":"Bram","level":3,"gold":40}
                    """,
                MustContain = ["[JsonRequired]", "[JsonInclude]", "[JsonIgnore]", "[JsonPropertyName(\"gold\")]", "private set;"],
                MustNotContain = ["WriteLine(\"Ayla", "\"gold\":40"],
                Hint = "A property can have more than one attribute, each in its own brackets on its own line. Gold needs [JsonInclude] and [JsonPropertyName(\"gold\")].",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string[] saves =
                    [
                        """{"name":"Ayla","level":12,"gold":300}""",
                        """{"level":3,"gold":10}""",
                    ];

                    foreach (string save in saves)
                    {
                        try
                        {
                            Hero hero = JsonSerializer.Deserialize<Hero>(save) ?? throw new JsonException("No hero.");
                            Console.WriteLine($"{hero.Name}, level {hero.Level} {hero.Rank}, {hero.Gold} gold");
                        }
                        catch (JsonException)
                        {
                            Console.WriteLine("A save with no name can't be loaded.");
                        }
                    }

                    Hero bram = new Hero { Name = "Bram", Level = 3 };
                    bram.Earn(40);
                    Console.WriteLine(JsonSerializer.Serialize(bram));

                    class Hero
                    {
                        [JsonRequired]
                        [JsonPropertyName("name")]
                        public string Name { get; set; } = "";

                        [JsonPropertyName("level")]
                        public int Level { get; set; }

                        [JsonInclude]
                        [JsonPropertyName("gold")]
                        public int Gold { get; private set; }

                        [JsonIgnore]
                        public string Rank => Level >= 10 ? "Veteran" : "Novice";

                        public void Earn(int amount) => Gold += amount;
                    }
                    """",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.8.5.d1",
                Prompt = """
                    This program loads Ayla from a save that says `hp`, but she loads with no health: it prints `Ayla has 0 health.` Fix it so it prints:

                    ```text
                    Ayla has 90 health.
                    ```
                    """,
                BrokenCode = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string json = """{"Name":"Ayla","hp":90}""";
                    Hero hero = JsonSerializer.Deserialize<Hero>(json) ?? throw new JsonException("No hero.");
                    Console.WriteLine($"{hero.Name} has {hero.Health} health.");

                    class Hero
                    {
                        public string Name { get; set; } = "";

                        [JsonPropertyName("HP")]
                        public int Health { get; set; }
                    }
                    """",
                ExpectedOutput = "Ayla has 90 health.",
                Hint = "Compare the name in the attribute with the name in the JSON, letter by letter.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string json = """{"Name":"Ayla","hp":90}""";
                    Hero hero = JsonSerializer.Deserialize<Hero>(json) ?? throw new JsonException("No hero.");
                    Console.WriteLine($"{hero.Name} has {hero.Health} health.");

                    class Hero
                    {
                        public string Name { get; set; } = "";

                        [JsonPropertyName("hp")]
                        public int Health { get; set; }
                    }
                    """",
            },
            new DebugDrill
            {
                Id = "4.8.5.d2",
                Prompt = """
                    This program should save Cora's name and gold, and leave out Wealth, which is worked out from the gold. Instead it saves the wrong one. Fix it so it prints:

                    ```text
                    {"Name":"Cora","Gold":120}
                    ```
                    """,
                BrokenCode = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Hero cora = new Hero { Name = "Cora", Gold = 120 };
                    Console.WriteLine(JsonSerializer.Serialize(cora));

                    class Hero
                    {
                        public string Name { get; set; } = "";

                        [JsonIgnore]
                        public int Gold { get; set; }

                        public string Wealth => Gold >= 100 ? "comfortable" : "poor";
                    }
                    """,
                ExpectedOutput = """
                    {"Name":"Cora","Gold":120}
                    """,
                Hint = "Which of the two can the game work out again from the other? That's the one to leave out.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Hero cora = new Hero { Name = "Cora", Gold = 120 };
                    Console.WriteLine(JsonSerializer.Serialize(cora));

                    class Hero
                    {
                        public string Name { get; set; } = "";

                        public int Gold { get; set; }

                        [JsonIgnore]
                        public string Wealth => Gold >= 100 ? "comfortable" : "poor";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does [JsonPropertyName(\"hp\")] on Health do?",
                null,
                ["Saves and loads Health under the name hp in the JSON", "Renames the property in C# to hp", "Saves Health only when it's above 0", "Leaves Health out of the JSON"],
                0,
                "The C# name stays Health. Only its name in the JSON changes, for saving and loading, whatever naming policy the options have."),
            new QuizQuestion(
                "Why put [JsonIgnore] on a computed property such as MaxHealth?",
                null,
                ["It can be worked out again, so saving it would only let the saved value and the rule disagree", "Computed properties make Serialize throw", "JsonSerializer can't read numbers from computed properties", "To make the property private"],
                0,
                "A computed property with a get accessor is saved by default. A save should hold only what can't be worked out again."),
            new QuizQuestion(
                "A property is marked [JsonRequired], and the JSON leaves it out. What happens?",
                null,
                ["Deserialize throws a JsonException", "The property keeps its starting value", "The property is set to null", "Serialize refuses to save it"],
                0,
                "Required means the save is broken without it, and it's better to know at once than to play with a hero missing a name."),
            new QuizQuestion(
                "When do you need [JsonInclude] on a property?",
                null,
                ["When its set accessor is private and loading must still set it", "Whenever it's public", "When it's a computed property", "When it has a [JsonPropertyName]"],
                0,
                "JsonSerializer only uses public set and init accessors by itself. [JsonInclude] lets it use a private one too."),
            new QuizQuestion(
                "What does [JsonConstructor] mark?",
                null,
                ["The constructor JsonSerializer should load with, when a class has several", "The constructor that runs when an object is saved", "A constructor that only JSON code may call", "The constructor that sets default values"],
                0,
                "Loading passes the JSON's values to that constructor's parameters by name. Other code can still use every constructor."),
        ],
        RecapCards =
        [
            new RecapCard("4.8.5.c1", "How do you give one property its own name in the JSON?", "[JsonPropertyName(\"name\")] on the property, from System.Text.Json.Serialization. It wins over the options' naming policy."),
            new RecapCard("4.8.5.c2", "How do you keep a property out of the JSON?", "[JsonIgnore], or [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] to leave it out only while it's null."),
            new RecapCard("4.8.5.c3", "How do you make a save fail to load when a property is missing?", "Mark the property [JsonRequired], or with C#'s required. Deserialize then throws a JsonException when the JSON leaves it out."),
            new RecapCard("4.8.5.c4", "How do you load a property whose set accessor is private?", "Put [JsonInclude] on it, or load through a constructor, marked [JsonConstructor] if the class has several."),
        ],
    };

    private static LessonContent RecordsAndCollectionsInJson() => new()
    {
        LessonId = "4.8.6",
        Concept = """
            So far every save held one object of a class with set accessors. A real save is bigger: a hero who is a record (unit 2.12), her bag as a list, the party as a list of heroes, her weapon as an object inside her, her purse as a dictionary of currencies. JsonSerializer handles all of these, with no extra code.

            **Records.** A positional record has no set accessors, and no constructor without parameters. That's fine: its only constructor takes parameters, so JsonSerializer calls it, matching each parameter to the property with the same name (lesson 4.8.3).

            **Collections.** A `List<T>` or an array becomes a JSON array, and a JSON array becomes whichever of them the property asks for. A `Dictionary<string, T>` becomes a JSON object, with each key as a name. An object inside an object, such as a weapon inside a hero, becomes an object inside an object.

            **Why you'd want it.** A whole save, however deep it goes, goes out with one call and comes back with another.

            **The smallest program:**

            ```
            using System.Text.Json;

            Hero ayla = new Hero("Ayla", 5, ["rope", "torch"]);
            string json = JsonSerializer.Serialize(ayla);
            Console.WriteLine(json);

            Hero loaded = JsonSerializer.Deserialize<Hero>(json) ?? throw new JsonException("No hero.");
            Console.WriteLine($"{loaded.Name} carries {string.Join(" and ", loaded.Bag)}.");

            record Hero(string Name, int Level, List<string> Bag);
            ```

            ```text
            {"Name":"Ayla","Level":5,"Bag":["rope","torch"]}
            Ayla carries rope and torch.
            ```

            **Piece by piece:**

            - Hero is a positional record, so its properties are Name, Level and Bag, in that order, and that's the order they're saved in.
            - The bag is a List<string>, so it's saved as a JSON array of strings.
            - Loading makes a new List<string> from the array, and passes it, with the name and the level, to the record's constructor.

            **The round trip.** A **round trip** is saving something and loading it back, and getting exactly what you started with. It's the test every save must pass, and the first test to write for any save format. Think of a letter sent to the far end of the kingdom and back again: you only trust the post if what comes back says exactly what you sent.

            For a record made of plain values, == checks a round trip in one go (lesson 2.12.4):

            ```
            Weapon bow = new Weapon("Ashwood Bow", 12);
            string json = JsonSerializer.Serialize(bow);
            Weapon back = JsonSerializer.Deserialize<Weapon>(json) ?? throw new JsonException("No weapon.");
            Console.WriteLine(back == bow);
            ```

            That prints True.

            **But not with a list inside.** A record's == compares each property, and for a List that means reference equality (lesson 2.15.1): the same list, not a list that holds the same things. A loaded hero has a new list, so `loaded == ayla` is False even when every item matches. Compare the JSON instead: serialize the loaded object again, and if the text is the same, so is everything in it.

            ```
            string again = JsonSerializer.Serialize(loaded);
            Console.WriteLine(again == json);
            ```

            **Dictionaries.** A purse kept as a dictionary from each currency's name to how much of it there is:

            ```text
            {"Embers":3,"Gold":120,"Marks":15}
            ```

            The keys become the names. A Dictionary's order isn't promised (lesson 3.2.4), so neither is the order of the names it writes. Where the order matters, such as a save you compare or print, use a SortedDictionary (lesson 3.2.8): JsonSerializer saves and loads it the same way, in key order.

            **The rules:**

            1. Positional records load through their constructor: keep each parameter named like its property.
            2. Lists and arrays become JSON arrays; dictionaries with string keys become JSON objects; an object inside an object nests.
            3. Test every save format with a round trip.
            4. A record holding a list isn't == after a round trip: compare the JSON again.
            5. Use a SortedDictionary where the order of the keys must stay the same.

            **Common mistakes:**

            - Expecting `loaded == hero` to be True for a record that holds a list.
            - A save that leaves out a parameter, such as an old save with no bag. The record is made anyway, with null for the list, even though the type says it can't be null.
            - Loading a JSON array as one object, such as `Deserialize<Hero>` on a list of heroes: a JsonException. It's `Deserialize<List<Hero>>`.
            - A multidimensional array, such as `int[,]` (lesson 1.15.3): JsonSerializer doesn't support them. Use a jagged array (lesson 1.15.4) or a list of lists.
            """,
        UnderTheHood = """
            **Which collection comes back.** JSON only says "an array". JsonSerializer looks at the property's type to choose what to make: a List<string> for a List<string>, a string[] for a string[], and a type that fits for an interface such as IReadOnlyList<string>.

            **How parameters are matched.** The names in the JSON are matched to properties first, exactly or by the options' rules. Each property is then matched to the constructor parameter with the same name, capitals aside, which is why `record Hero(string Name)` and a class with a constructor parameter called name both work.

            **Missing parameters.** If the JSON leaves a parameter out, JsonSerializer passes that type's default value: null for a list or a string, 0 for an int. .NET 9 added an option, RespectRequiredConstructorParameters, which makes a missing parameter a JsonException instead. Lesson 4.8.9 shows another way: upgrading old saves before they're loaded.

            **Depth.** By default, JsonSerializer refuses JSON nested more than 64 levels deep. A save never gets anywhere near it.
            """,
        Examples =
        [
            new WorkedExample(
                "A record with a list",
                """
                using System.Text.Json;

                Hero ayla = new Hero("Ayla", 5, ["rope", "torch"]);
                string json = JsonSerializer.Serialize(ayla);
                Console.WriteLine(json);

                Hero loaded = JsonSerializer.Deserialize<Hero>(json) ?? throw new JsonException("No hero.");
                Console.WriteLine($"{loaded.Name} carries {string.Join(" and ", loaded.Bag)}.");

                record Hero(string Name, int Level, List<string> Bag);
                """,
                """
                This prints:

                ```text
                {"Name":"Ayla","Level":5,"Bag":["rope","torch"]}
                Ayla carries rope and torch.
                ```

                The program from the Concept. The record goes out with its list inside it as an array, and comes back through its constructor, with a new list holding the same strings.

                **Try this:** make Bag a `string[]` instead. The JSON is exactly the same, and loading makes an array instead of a list.
                """),
            new WorkedExample(
                "A party in a file",
                """
                using System.Text.Json;

                JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                List<Hero> party =
                [
                    new Hero("Ayla", 5, new Weapon("Ashwood Bow", 12)),
                    new Hero("Bram", 3, new Weapon("Iron Mace", 9)),
                ];
                File.WriteAllText("party.json", JsonSerializer.Serialize(party, options));
                Console.WriteLine(File.ReadAllText("party.json"));

                List<Hero> loaded = JsonSerializer.Deserialize<List<Hero>>(File.ReadAllText("party.json"), options) ?? [];
                Console.WriteLine($"{loaded.Count} heroes; the first wields the {loaded[0].Weapon.Name}.");

                record Weapon(string Name, int Damage);
                record Hero(string Name, int Level, Weapon Weapon);
                """,
                """
                This prints:

                ```text
                [
                  {
                    "Name": "Ayla",
                    "Level": 5,
                    "Weapon": {
                      "Name": "Ashwood Bow",
                      "Damage": 12
                    }
                  },
                  {
                    "Name": "Bram",
                    "Level": 3,
                    "Weapon": {
                      "Name": "Iron Mace",
                      "Damage": 9
                    }
                  }
                ]
                2 heroes; the first wields the Ashwood Bow.
                ```

                The whole party is one JSON array, each hero an object in it, and each weapon an object inside its hero. Deserialize is asked for a List<Hero>, because that's what the file holds. `?? []` turns a file holding null into an empty party.

                **Try this:** ask Deserialize for a Hero instead of a List<Hero>. It throws a JsonException: the file starts with [, and a hero starts with {.
                """),
            new WorkedExample(
                "Round trips",
                """
                using System.Text.Json;

                Weapon bow = new Weapon("Ashwood Bow", 12);
                Weapon bowBack = JsonSerializer.Deserialize<Weapon>(JsonSerializer.Serialize(bow)) ?? throw new JsonException("No weapon.");
                Console.WriteLine($"Weapon with ==: {bowBack == bow}");

                Hero ayla = new Hero("Ayla", ["rope", "torch"]);
                string json = JsonSerializer.Serialize(ayla);
                Hero aylaBack = JsonSerializer.Deserialize<Hero>(json) ?? throw new JsonException("No hero.");
                Console.WriteLine($"Hero with ==: {aylaBack == ayla}");
                Console.WriteLine($"Hero by JSON: {JsonSerializer.Serialize(aylaBack) == json}");

                record Weapon(string Name, int Damage);
                record Hero(string Name, List<string> Bag);
                """,
                """
                This prints:

                ```text
                Weapon with ==: True
                Hero with ==: False
                Hero by JSON: True
                ```

                The weapon holds only a string and an int, so == compares them and finds them equal. The hero holds a list. Her round trip worked perfectly, but == asks whether the two Bags are the same list, and they aren't: one was made by loading. Serializing the loaded hero again gives the same text, which proves every value came back.

                **Try this:** change one item in aylaBack's bag before the last line, with `aylaBack.Bag[0] = "rope ladder";`. Now the JSON differs, and the last line says False.
                """),
            new WorkedExample(
                "A purse by currency",
                """
                using System.Text.Json;

                SortedDictionary<string, int> purse = new SortedDictionary<string, int>
                {
                    ["Gold"] = 120,
                    ["Embers"] = 3,
                    ["Marks"] = 15,
                };
                string json = JsonSerializer.Serialize(purse);
                Console.WriteLine(json);

                SortedDictionary<string, int> loaded = JsonSerializer.Deserialize<SortedDictionary<string, int>>(json)
                    ?? throw new JsonException("No purse.");
                Console.WriteLine($"Gold: {loaded["Gold"]}");
                """,
                """
                This prints:

                ```text
                {"Embers":3,"Gold":120,"Marks":15}
                Gold: 120
                ```

                A dictionary with string keys is saved as a JSON object: each key becomes a name, and each value its value. It's a SortedDictionary, so the keys come out in order, A to Z, whatever order they went in, and the JSON is the same every time.

                **Try this:** make it a plain Dictionary. It still saves and loads, but nothing promises the order of the names, so don't print it or compare its text.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Text.Json;

                Hero hero = new Hero("Cora", ["lantern"]);
                Hero loaded = JsonSerializer.Deserialize<Hero>(JsonSerializer.Serialize(hero)) ?? throw new JsonException("No hero.");
                Console.WriteLine(loaded == hero);

                record Hero(string Name, List<string> Bag);
                """,
                "What does this print?",
                ["False", "True", "Nothing: a record can't be loaded", "Nothing: a list can't be saved"],
                0,
                "The round trip works, but loaded.Bag is a new list. A record's == compares each property, and two different lists aren't equal, even with the same items."),
            new PredictQuestion(
                """"
                using System.Text.Json;

                Hero hero = JsonSerializer.Deserialize<Hero>("""{"Name":"Bram"}""") ?? throw new JsonException("No hero.");
                Console.WriteLine(hero.Bag is null);

                record Hero(string Name, List<string> Bag);
                """",
                "What does this print?",
                ["True", "False", "Nothing: Deserialize throws a JsonException", "Nothing: it doesn't compile"],
                0,
                "The JSON has no Bag, so JsonSerializer passes null to the constructor's bag parameter. The record is made, with a null list, though its type says it can't be null."),
            new PredictQuestion(
                """
                using System.Text.Json;

                int[] rolls = [4, 6, 1];
                Console.WriteLine(JsonSerializer.Serialize(rolls));
                """,
                "What does this print?",
                ["[4,6,1]", "{4,6,1}", "[\"4\",\"6\",\"1\"]", "System.Int32[]"],
                0,
                "An array becomes a JSON array, in square brackets, in the same order. The numbers have no quotes."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.8.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A quest and its steps",
                Prompt = """
                    Write `record Quest(string Title, List<string> Steps);`. Make The Drowned Bell, with the steps `Find the bell`, `Raise it` and `Ring it at dusk`, and print its JSON:

                    ```text
                    {"Title":"The Drowned Bell","Steps":["Find the bell","Raise it","Ring it at dusk"]}
                    ```
                    """,
                ExpectedOutput = """
                    {"Title":"The Drowned Bell","Steps":["Find the bell","Raise it","Ring it at dusk"]}
                    """,
                MustContain = ["record Quest(string Title, List<string> Steps)", "JsonSerializer.Serialize("],
                MustNotContain = ["\"Steps\":[", "\\\"Steps\\\":["],
                Hint = "A collection expression makes the steps' list right inside the new Quest(...) call.",
                Solution = """
                    using System.Text.Json;

                    Quest bell = new Quest("The Drowned Bell", ["Find the bell", "Raise it", "Ring it at dusk"]);
                    Console.WriteLine(JsonSerializer.Serialize(bell));

                    record Quest(string Title, List<string> Steps);
                    """,
            },
            new Exercise
            {
                Id = "4.8.6.e2",
                Tier = ExerciseTier.Core,
                Title = "An item from JSON",
                Prompt = """"
                    Write `record Item(string Name, int Price);`. Load an Item from the JSON `{"Name":"Ember Ring","Price":250}`, and print:

                    ```text
                    Ember Ring costs 250 gold.
                    ```
                    """",
                ExpectedOutput = "Ember Ring costs 250 gold.",
                MustContain = ["record Item(", "JsonSerializer.Deserialize<Item>("],
                MustNotContain = ["WriteLine(\"Ember"],
                Hint = "A one-line raw string holds the JSON. The record has no set accessors, and doesn't need them: loading goes through its constructor.",
                Solution = """"
                    using System.Text.Json;

                    Item ring = JsonSerializer.Deserialize<Item>("""{"Name":"Ember Ring","Price":250}""") ?? throw new JsonException("No item.");
                    Console.WriteLine($"{ring.Name} costs {ring.Price} gold.");

                    record Item(string Name, int Price);
                    """",
            },
            new Exercise
            {
                Id = "4.8.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A weapon's round trip",
                Prompt = """
                    Write `record Weapon(string Name, int Damage);`. Serialize the Iron Mace, 9 damage, and print the JSON. Deserialize it again, and print whether what comes back equals the mace you started with, using ==:

                    ```text
                    {"Name":"Iron Mace","Damage":9}
                    Round trip: True
                    ```
                    """,
                ExpectedOutput = """
                    {"Name":"Iron Mace","Damage":9}
                    Round trip: True
                    """,
                MustContain = ["== mace", "JsonSerializer.Deserialize<Weapon>("],
                MustNotContain = ["Round trip: True"],
                Hint = "Keep the mace in a variable called mace. A record of plain values compares its values with ==.",
                Solution = """
                    using System.Text.Json;

                    Weapon mace = new Weapon("Iron Mace", 9);
                    string json = JsonSerializer.Serialize(mace);
                    Console.WriteLine(json);

                    Weapon back = JsonSerializer.Deserialize<Weapon>(json) ?? throw new JsonException("No weapon.");
                    Console.WriteLine($"Round trip: {back == mace}");

                    record Weapon(string Name, int Damage);
                    """,
            },
            new Exercise
            {
                Id = "4.8.6.e4",
                Tier = ExerciseTier.Core,
                Title = "The list that came back different",
                Prompt = """
                    This program checks Bram's round trip with ==, and says it failed, though every value came back. Bram holds a list, and == asks whether the two lists are the same list. Check the round trip by serializing the loaded hero again and comparing the text with the first JSON, so it prints:

                    ```text
                    Round trip: True
                    ```
                    """,
                StarterCode = """
                    using System.Text.Json;

                    Hero bram = new Hero("Bram", 3, ["rope", "flint"]);
                    string json = JsonSerializer.Serialize(bram);
                    Hero loaded = JsonSerializer.Deserialize<Hero>(json) ?? throw new JsonException("No hero.");
                    Console.WriteLine($"Round trip: {loaded == bram}");

                    record Hero(string Name, int Level, List<string> Bag);
                    """,
                ExpectedOutput = "Round trip: True",
                MustContain = ["JsonSerializer.Serialize(loaded) == json"],
                Hint = "Serialize(loaded) gives the loaded hero's JSON. If it's the same text as json, every value is the same.",
                Solution = """
                    using System.Text.Json;

                    Hero bram = new Hero("Bram", 3, ["rope", "flint"]);
                    string json = JsonSerializer.Serialize(bram);
                    Hero loaded = JsonSerializer.Deserialize<Hero>(json) ?? throw new JsonException("No hero.");
                    Console.WriteLine($"Round trip: {JsonSerializer.Serialize(loaded) == json}");

                    record Hero(string Name, int Level, List<string> Bag);
                    """,
            },
            new Exercise
            {
                Id = "4.8.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the party file",
                Prompt = """
                    Without looking back, write `record Hero(string Name, int Level);`. Save the party, Ayla at level 5, Bram at 3 and Cora at 7, as one JSON array in party.json, and print the file. Load the whole list back, and print each hero, highest level first:

                    ```text
                    [{"Name":"Ayla","Level":5},{"Name":"Bram","Level":3},{"Name":"Cora","Level":7}]
                    Cora (7)
                    Ayla (5)
                    Bram (3)
                    ```
                    """,
                ExpectedOutput = """
                    [{"Name":"Ayla","Level":5},{"Name":"Bram","Level":3},{"Name":"Cora","Level":7}]
                    Cora (7)
                    Ayla (5)
                    Bram (3)
                    """,
                MustContain = ["JsonSerializer.Deserialize<List<Hero>>(", "File.WriteAllText(\"party.json\"", "File.ReadAllText(\"party.json\")"],
                MustNotContain = ["WriteLine(\"Cora"],
                Hint = "Serialize the whole List<Hero> at once. Deserialize<List<Hero>> gives back a list, or null, which ?? [] turns into an empty one.",
                Solution = """
                    using System.Text.Json;

                    List<Hero> party = [new Hero("Ayla", 5), new Hero("Bram", 3), new Hero("Cora", 7)];
                    File.WriteAllText("party.json", JsonSerializer.Serialize(party));
                    Console.WriteLine(File.ReadAllText("party.json"));

                    List<Hero> loaded = JsonSerializer.Deserialize<List<Hero>>(File.ReadAllText("party.json")) ?? [];
                    foreach (Hero hero in loaded.OrderByDescending(member => member.Level))
                    {
                        Console.WriteLine($"{hero.Name} ({hero.Level})");
                    }

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "4.8.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The tally of kills",
                Prompt = """
                    Keep a tally of kills in a `SortedDictionary<string, int>`: 3 for `Wolf`, 7 for `Barrow Rat` and 1 for `Bog Wight`, added in that order. Print its JSON. Load the JSON back into a new SortedDictionary, add one wolf to it, and print the wolves:

                    ```text
                    {"Barrow Rat":7,"Bog Wight":1,"Wolf":3}
                    Wolves: 4
                    ```
                    """,
                ExpectedOutput = """
                    {"Barrow Rat":7,"Bog Wight":1,"Wolf":3}
                    Wolves: 4
                    """,
                MustContain = ["SortedDictionary<string, int>", "JsonSerializer.Deserialize<SortedDictionary<string, int>>("],
                MustNotContain = ["Wolves: 4"],
                Hint = "Fill it with an initializer, [\"Wolf\"] = 3 and so on. A SortedDictionary keeps its keys in order, so the JSON comes out A to Z.",
                Solution = """
                    using System.Text.Json;

                    SortedDictionary<string, int> kills = new SortedDictionary<string, int>
                    {
                        ["Wolf"] = 3,
                        ["Barrow Rat"] = 7,
                        ["Bog Wight"] = 1,
                    };
                    string json = JsonSerializer.Serialize(kills);
                    Console.WriteLine(json);

                    SortedDictionary<string, int> loaded = JsonSerializer.Deserialize<SortedDictionary<string, int>>(json)
                        ?? throw new JsonException("No tally.");
                    loaded["Wolf"]++;
                    Console.WriteLine($"Wolves: {loaded["Wolf"]}");
                    """,
            },
            new Exercise
            {
                Id = "4.8.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A bag of items",
                Prompt = """
                    Write `record Item(string Name, int Count);` and `record Bag(int Slots, List<Item> Items);`. Make a bag with 12 slots, holding 20 arrows and 2 torches, and print its JSON, indented:

                    ```text
                    {
                      "Slots": 12,
                      "Items": [
                        {
                          "Name": "Arrow",
                          "Count": 20
                        },
                        {
                          "Name": "Torch",
                          "Count": 2
                        }
                      ]
                    }
                    ```
                    """,
                ExpectedOutput = """
                    {
                      "Slots": 12,
                      "Items": [
                        {
                          "Name": "Arrow",
                          "Count": 20
                        },
                        {
                          "Name": "Torch",
                          "Count": 2
                        }
                      ]
                    }
                    """,
                MustContain = ["record Bag(int Slots, List<Item> Items)", "WriteIndented = true"],
                MustNotContain = ["\"Count\": 20"],
                Hint = "The items' list is a collection expression of new Item(...) calls, inside new Bag(12, ...). Indented options lay out each object in the array on its own lines.",
                Solution = """
                    using System.Text.Json;

                    JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                    Bag bag = new Bag(12, [new Item("Arrow", 20), new Item("Torch", 2)]);
                    Console.WriteLine(JsonSerializer.Serialize(bag, options));

                    record Item(string Name, int Count);
                    record Bag(int Slots, List<Item> Items);
                    """,
            },
            new Exercise
            {
                Id = "4.8.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A whole save",
                Prompt = """
                    Write `record Hero(string Name, int Level);` and `record Save(int Version, Hero Hero, List<string> Bag, SortedDictionary<string, int> Purse);`. Make a save at version 1 for Ayla at level 5, with a rope and a torch, and a purse holding 120 Gold and 3 Embers. Then:

                    1. Save it to save.json, and print how many items and currencies it holds.
                    2. Load it from the file, and print whether the round trip worked, by comparing the JSON.
                    3. Print a summary of the loaded save: the hero, the bag's items, then each currency and its amount, in the purse's order.

                    ```text
                    Saved 1 hero, 2 items and 2 currencies.
                    Round trip: True
                    Ayla, level 5: rope, torch; Embers 3, Gold 120
                    ```
                    """,
                ExpectedOutput = """
                    Saved 1 hero, 2 items and 2 currencies.
                    Round trip: True
                    Ayla, level 5: rope, torch; Embers 3, Gold 120
                    """,
                MustContain = ["record Save(int Version, Hero Hero, List<string> Bag, SortedDictionary<string, int> Purse)", "File.ReadAllText(\"save.json\")", "JsonSerializer.Serialize(loaded) == json"],
                MustNotContain = ["Embers 3, Gold", "WriteLine(\"Ayla"],
                Hint = "Each item of a SortedDictionary is a KeyValuePair (lesson 3.2.4): Select each pair into $\"{pair.Key} {pair.Value}\" and join them with \", \".",
                Solution = """
                    using System.Text.Json;

                    Save save = new Save(
                        1,
                        new Hero("Ayla", 5),
                        ["rope", "torch"],
                        new SortedDictionary<string, int> { ["Gold"] = 120, ["Embers"] = 3 });
                    string json = JsonSerializer.Serialize(save);
                    File.WriteAllText("save.json", json);
                    Console.WriteLine($"Saved 1 hero, {save.Bag.Count} items and {save.Purse.Count} currencies.");

                    Save loaded = JsonSerializer.Deserialize<Save>(File.ReadAllText("save.json")) ?? throw new JsonException("No save.");
                    Console.WriteLine($"Round trip: {JsonSerializer.Serialize(loaded) == json}");

                    string purse = string.Join(", ", loaded.Purse.Select(pair => $"{pair.Key} {pair.Value}"));
                    Console.WriteLine($"{loaded.Hero.Name}, level {loaded.Hero.Level}: {string.Join(", ", loaded.Bag)}; {purse}");

                    record Hero(string Name, int Level);
                    record Save(int Version, Hero Hero, List<string> Bag, SortedDictionary<string, int> Purse);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.8.6.d1",
                Prompt = """
                    This program saves the party and loads it back, but it crashes with a JsonException as it loads. The file holds a JSON array of heroes. Fix the load, and print every hero's name:

                    ```text
                    Ayla
                    Bram
                    ```
                    """,
                BrokenCode = """
                    using System.Text.Json;

                    List<Hero> party = [new Hero("Ayla", 5), new Hero("Bram", 3)];
                    File.WriteAllText("party.json", JsonSerializer.Serialize(party));

                    Hero loaded = JsonSerializer.Deserialize<Hero>(File.ReadAllText("party.json")) ?? throw new JsonException("No party.");
                    Console.WriteLine(loaded.Name);

                    record Hero(string Name, int Level);
                    """,
                ExpectedOutput = """
                    Ayla
                    Bram
                    """,
                Hint = "What was saved: one Hero, or a List<Hero>? Deserialize must be asked for the same type.",
                Solution = """
                    using System.Text.Json;

                    List<Hero> party = [new Hero("Ayla", 5), new Hero("Bram", 3)];
                    File.WriteAllText("party.json", JsonSerializer.Serialize(party));

                    List<Hero> loaded = JsonSerializer.Deserialize<List<Hero>>(File.ReadAllText("party.json")) ?? [];
                    foreach (Hero hero in loaded)
                    {
                        Console.WriteLine(hero.Name);
                    }

                    record Hero(string Name, int Level);
                    """,
            },
            new DebugDrill
            {
                Id = "4.8.6.d2",
                Prompt = """
                    The record's Level was renamed Lvl in the code, but every save still says Level, so Cora loads at level 0: it prints `Cora, level 0`. Keep the name Lvl, and give it back its JSON name with `[property: JsonPropertyName("Level")]` on the parameter, so it prints:

                    ```text
                    Cora, level 7
                    ```
                    """,
                BrokenCode = """"
                    using System.Text.Json;

                    string json = """{"Name":"Cora","Level":7}""";
                    Hero cora = JsonSerializer.Deserialize<Hero>(json) ?? throw new JsonException("No hero.");
                    Console.WriteLine($"{cora.Name}, level {cora.Lvl}");

                    record Hero(string Name, int Lvl);
                    """",
                ExpectedOutput = "Cora, level 7",
                Hint = "The attribute needs using System.Text.Json.Serialization;, and property: in front so it lands on the property the parameter makes.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string json = """{"Name":"Cora","Level":7}""";
                    Hero cora = JsonSerializer.Deserialize<Hero>(json) ?? throw new JsonException("No hero.");
                    Console.WriteLine($"{cora.Name}, level {cora.Lvl}");

                    record Hero(string Name, [property: JsonPropertyName("Level")] int Lvl);
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How does JsonSerializer load a positional record, which has no set accessors?",
                null,
                ["Through its constructor, matching each parameter to the property with the same name", "It can't: records must be turned into classes first", "It sets the properties anyway, ignoring init", "Through a hidden parameterless constructor"],
                0,
                "A positional record's only constructor takes parameters, so JsonSerializer uses it and passes the JSON's values in."),
            new QuizQuestion(
                "What is a round trip?",
                null,
                ["Saving something and loading it back, and getting exactly what you started with", "Saving a file twice", "Loading a file, then deleting it", "Serializing an object in both directions at once"],
                0,
                "It's the first test for any save format: out and back again, with nothing lost or changed."),
            new QuizQuestion(
                "After a perfect round trip, why is loaded == hero False for a record that holds a List?",
                null,
                ["== compares the two lists by reference, and the loaded list is a new one", "Lists lose their items when saved", "Records can't be compared after loading", "The loaded record has a different type"],
                0,
                "A record's == compares each property with its own ==, and List's is reference equality. Compare the JSON again instead."),
            new QuizQuestion(
                "How is a Dictionary<string, int> saved?",
                null,
                ["As a JSON object, with each key as a name", "As a JSON array of pairs", "As two arrays, one of keys and one of values", "It can't be saved"],
                0,
                "{\"Gold\":120,\"Embers\":3}: the keys become names. A plain Dictionary doesn't promise their order; a SortedDictionary does."),
            new QuizQuestion(
                "An old save has no Bag, and the record's constructor takes List<string> bag. What does the loaded record hold?",
                null,
                ["null for Bag, though its type says it can't be null", "An empty list", "Nothing: Deserialize throws", "The bag from the last save"],
                0,
                "A missing parameter gets its type's default value, which for a list is null."),
        ],
        RecapCards =
        [
            new RecapCard("4.8.6.c1", "How are records and collections saved as JSON?", "A record's properties become an object, loaded back through its constructor. Lists and arrays become JSON arrays, and dictionaries with string keys become JSON objects."),
            new RecapCard("4.8.6.c2", "What is a round trip?", "Saving something and loading it back, and getting exactly what you started with: the first test for any save."),
            new RecapCard("4.8.6.c3", "How do you check a round trip for a record that holds a list?", "Serialize the loaded object again and compare the text. Its == would compare the lists by reference, and say False."),
            new RecapCard("4.8.6.c4", "Why use a SortedDictionary in a save you print or compare?", "A Dictionary's order isn't promised, so neither is the order of its names in the JSON. A SortedDictionary writes its keys in order."),
        ],
    };

    private static LessonContent OneTypeManyKindsPolymorphicJson() => new()
    {
        LessonId = "4.8.7",
        Concept = """"
            Unit 2.18 modelled choices as record cases: a reward is gold, an item or experience, and each case has data of its own. Save a list of rewards as it stands, and JsonSerializer writes each one as a Reward, the type the list holds, which has no properties at all:

            ```
            List<Reward> rewards = [new Gold(25), new Item("Ashwood Bow")];
            Console.WriteLine(JsonSerializer.Serialize(rewards));
            ```

            ```text
            [{},{}]
            ```

            And even if the data were there, loading would have to make a Reward, which is abstract. Something in the JSON has to say which case each object is. That something is a **type discriminator**: a property in JSON, such as "$type", that says which derived type an object is, so loading makes the right kind back.

            **Why you'd want it.** A quest log is a list of quests in different states. A bag holds weapons, potions and keys. A fight log holds hits, misses and critical hits. Each is one type with many kinds, and each must come back as the kinds it went out as.

            Think of a crate of mixed goods leaving the docks. The crate's list only says "goods", but every package in it has a tag: "glass", "grain", "iron". At the far end, the tags say how to unpack each one.

            **The smallest program:**

            ```
            using System.Text.Json;
            using System.Text.Json.Serialization;

            List<Reward> rewards = [new Gold(25), new Item("Ashwood Bow"), new Xp(120)];
            string json = JsonSerializer.Serialize(rewards);
            Console.WriteLine(json);

            List<Reward> loaded = JsonSerializer.Deserialize<List<Reward>>(json) ?? [];
            foreach (Reward reward in loaded)
            {
                Console.WriteLine(reward);
            }

            [JsonDerivedType(typeof(Gold), "gold")]
            [JsonDerivedType(typeof(Item), "item")]
            [JsonDerivedType(typeof(Xp), "xp")]
            abstract record Reward;
            sealed record Gold(int Amount) : Reward;
            sealed record Item(string Name) : Reward;
            sealed record Xp(int Points) : Reward;
            ```

            ```text
            [{"$type":"gold","Amount":25},{"$type":"item","Name":"Ashwood Bow"},{"$type":"xp","Points":120}]
            Gold { Amount = 25 }
            Item { Name = Ashwood Bow }
            Xp { Points = 120 }
            ```

            **Piece by piece:**

            - `typeof(Gold)` uses **typeof**, an operator that gives the Type object describing a type, so a type can be handed over as a value. An attribute can only be given values the compiler knows as it compiles, such as numbers, strings and types, and typeof is how you give it a type.
            - `[JsonDerivedType(typeof(Gold), "gold")]` says: a Reward may be a Gold, and its type discriminator is "gold". The base gets one of these for each case.
            - The discriminator is written first in each object, under the name `$type`. Loading reads it, and makes that case through its constructor.
            - The cases themselves need nothing extra: every attribute goes on the base.

            **A name of your own.** [JsonPolymorphic] on the base chooses the discriminator's name. With `[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]`, a gold reward is saved as `{"kind":"gold","Amount":25}`. Pick a name that no case uses for a property.

            **Through the base.** The discriminator is only written when the type JsonSerializer is given is the base: a List<Reward>, a property of type Reward, or a Reward variable. `JsonSerializer.Serialize(new Gold(25))` is handed a Gold, so it writes `{"Amount":25}`, with no discriminator. Name the base as the type argument, `JsonSerializer.Serialize<Reward>(new Gold(25))`, and it writes `{"$type":"gold","Amount":25}`.

            **The rules:**

            1. Put a [JsonDerivedType] on the base for every case, each with its own discriminator.
            2. Serialize through the base type, so the discriminator is written.
            3. Keep the discriminators the same once saves exist, like any other name in a save.
            4. Choose the discriminator's name with [JsonPolymorphic], if `$type` doesn't suit.

            **Common mistakes:**

            - Serializing a case as its own type, which leaves the discriminator out, so it can't be loaded as the base.
            - A case with no [JsonDerivedType]. Serializing it through the base throws a NotSupportedException.
            - A discriminator name that's also a property's name, such as "kind" when a case has a Kind property.
            - JSON written by hand with the discriminator after the other properties. By default, JsonSerializer needs it first.
            - `typeof("Gold")`, with quotes: typeof takes the name of a type, not a string, so it doesn't compile.
            """",
        UnderTheHood = """
            **Why the $.** JsonSerializer uses names that start with $ for its own information about the JSON, called metadata, and $type is one of them. A C# property can't have a $ in its name, so it can never clash with one of yours.

            **Why first.** Loading has to know the case before it can call the right constructor, so the discriminator must come before the case's data. JsonSerializer always writes it first. For JSON from elsewhere that puts it later, .NET 9 added an option, AllowOutOfOrderMetadataProperties, at the cost of holding more of the JSON in memory while it reads.

            **Numbers instead.** A discriminator can be a number: `[JsonDerivedType(typeof(Gold), 1)]`. It's shorter, but a person reading the save has to look it up. Use all strings or all numbers, never a mix.

            **Not only records.** Ordinary classes, abstract classes and interfaces work the same way, with the attributes on the base.

            **When the base has data.** If the base record holds data too, each case's own properties are written first, then the base's, after the discriminator.

            **typeof and GetType.** typeof(Gold) is worked out from a type's name in the code. GetType (lesson 1.11.1) asks an object, while the program runs, what type it really is. For a Gold held in a Reward variable, `reward.GetType() == typeof(Gold)` is true.
            """,
        Words =
        [
            new GlossaryWord("typeof", "An operator that gives the Type object describing a type, such as typeof(Gold), so a type can be handed over as a value."),
        ],
        Examples =
        [
            new WorkedExample(
                "Rewards that come back as themselves",
                """
                using System.Text.Json;
                using System.Text.Json.Serialization;

                List<Reward> rewards = [new Gold(25), new Item("Ashwood Bow"), new Xp(120)];
                string json = JsonSerializer.Serialize(rewards);
                Console.WriteLine(json);

                List<Reward> loaded = JsonSerializer.Deserialize<List<Reward>>(json) ?? [];
                foreach (Reward reward in loaded)
                {
                    Console.WriteLine(reward);
                }

                [JsonDerivedType(typeof(Gold), "gold")]
                [JsonDerivedType(typeof(Item), "item")]
                [JsonDerivedType(typeof(Xp), "xp")]
                abstract record Reward;
                sealed record Gold(int Amount) : Reward;
                sealed record Item(string Name) : Reward;
                sealed record Xp(int Points) : Reward;
                """,
                """
                This prints:

                ```text
                [{"$type":"gold","Amount":25},{"$type":"item","Name":"Ashwood Bow"},{"$type":"xp","Points":120}]
                Gold { Amount = 25 }
                Item { Name = Ashwood Bow }
                Xp { Points = 120 }
                ```

                The program from the Concept. Each object in the array starts with its discriminator, then the case's own data. Loading reads "gold", makes a Gold with its constructor, and so on, so the loaded list holds the same three cases, in the same order. Printing each record shows its case's name.

                **Try this:** take the three attributes off. The JSON becomes `[{},{},{}]`, and loading it throws, because a Reward is abstract.
                """),
            new WorkedExample(
                "A quest log",
                """
                using System.Text.Json;
                using System.Text.Json.Serialization;

                JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                List<Quest> log = [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)];
                string json = JsonSerializer.Serialize(log, options);
                Console.WriteLine(json);

                foreach (Quest quest in JsonSerializer.Deserialize<List<Quest>>(json, options) ?? [])
                {
                    string line = quest switch
                    {
                        Active(var id, var step) => $"{id}: on step {step}",
                        Done(var id, var reward) => $"{id}: done, {reward} gold",
                        _ => $"{quest}: a state nobody planned for",
                    };
                    Console.WriteLine(line);
                }

                [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                [JsonDerivedType(typeof(Active), "active")]
                [JsonDerivedType(typeof(Done), "done")]
                abstract record Quest;
                sealed record Active(string Id, int Step) : Quest;
                sealed record Done(string Id, int Reward) : Quest;
                """,
                """
                This prints:

                ```text
                [
                  {
                    "state": "active",
                    "Id": "Z01-Q003",
                    "Step": 2
                  },
                  {
                    "state": "done",
                    "Id": "Z01-Q001",
                    "Reward": 40
                  }
                ]
                Z01-Q003: on step 2
                Z01-Q001: done, 40 gold
                ```

                [JsonPolymorphic] names the discriminator "state", which reads better in a quest log than $type. The switch (lesson 2.18.3) matches each loaded quest's case with a positional pattern, and the `_` arm covers a case nobody planned for.

                **Try this:** add a third case, `sealed record Failed(string Id, string Reason) : Quest;`, with its own [JsonDerivedType] and an arm in the switch, and put one in the log.
                """),
            new WorkedExample(
                "Through the base, or not",
                """"
                using System.Text.Json;
                using System.Text.Json.Serialization;

                Gold purse = new Gold(25);
                Console.WriteLine(JsonSerializer.Serialize(purse));
                Console.WriteLine(JsonSerializer.Serialize<Reward>(purse));

                Reward back = JsonSerializer.Deserialize<Reward>("""{"$type":"xp","Points":300}""") ?? throw new JsonException("No reward.");
                Console.WriteLine(back is Xp xp ? $"{xp.Points} experience" : "not experience");

                [JsonDerivedType(typeof(Gold), "gold")]
                [JsonDerivedType(typeof(Xp), "xp")]
                abstract record Reward;
                sealed record Gold(int Amount) : Reward;
                sealed record Xp(int Points) : Reward;
                """",
                """
                This prints:

                ```text
                {"Amount":25}
                {"$type":"gold","Amount":25}
                300 experience
                ```

                The first Serialize is handed a Gold, so it writes a Gold's data and nothing else. The second names Reward as the type argument, so it writes as a Reward, discriminator and all. Only the second could be loaded back as a Reward.

                The last part loads JSON written by hand. The discriminator comes first, so JsonSerializer makes an Xp, and the type pattern (lesson 2.9.4) finds it.

                **Try this:** store the purse in a variable of type Reward, `Reward purse = new Gold(25);`. Now the first Serialize writes the discriminator too, because the type it's handed is Reward.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Text.Json;

                List<Reward> rewards = [new Gold(10), new Gold(20)];
                Console.WriteLine(JsonSerializer.Serialize(rewards));

                abstract record Reward;
                sealed record Gold(int Amount) : Reward;
                """,
                "There are no JSON attributes. What does this print?",
                ["[{},{}]", "[{\"Amount\":10},{\"Amount\":20}]", "[{\"$type\":\"Gold\",\"Amount\":10},{\"$type\":\"Gold\",\"Amount\":20}]", "Nothing: it throws an exception"],
                0,
                "Without [JsonDerivedType], each item is written as the list's type, Reward, which has no properties of its own."),
            new PredictQuestion(
                """
                using System.Text.Json;
                using System.Text.Json.Serialization;

                Console.WriteLine(JsonSerializer.Serialize(new Gold(25)));

                [JsonDerivedType(typeof(Gold), "gold")]
                abstract record Reward;
                sealed record Gold(int Amount) : Reward;
                """,
                "What does this print?",
                ["{\"Amount\":25}", "{\"$type\":\"gold\",\"Amount\":25}", "{}", "{\"gold\":25}"],
                0,
                "Serialize is handed a Gold, not a Reward, so the discriminator isn't written. Serialize<Reward>(...) would write it."),
            new PredictQuestion(
                """
                using System.Text.Json;
                using System.Text.Json.Serialization;

                List<Loot> loot = [new Gem("Ember Shard")];
                Console.WriteLine(JsonSerializer.Serialize(loot));

                [JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
                [JsonDerivedType(typeof(Gem), "gem")]
                abstract record Loot;
                sealed record Gem(string Name) : Loot;
                """,
                "What does this print?",
                ["[{\"kind\":\"gem\",\"Name\":\"Ember Shard\"}]", "[{\"$type\":\"gem\",\"Name\":\"Ember Shard\"}]", "[{\"Name\":\"Ember Shard\",\"kind\":\"gem\"}]", "[{\"kind\":\"Gem\",\"Name\":\"Ember Shard\"}]"],
                0,
                "[JsonPolymorphic] renames the discriminator to kind. It's written first, with the value given in [JsonDerivedType]."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.8.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Coins and gems",
                Prompt = """
                    Write `abstract record Loot;` with two cases, `Coins(int Amount)` and `Gem(string Name)`, whose discriminators are `coins` and `gem`. Print a list holding 12 coins and the Ember Shard:

                    ```text
                    [{"$type":"coins","Amount":12},{"$type":"gem","Name":"Ember Shard"}]
                    ```
                    """,
                ExpectedOutput = """
                    [{"$type":"coins","Amount":12},{"$type":"gem","Name":"Ember Shard"}]
                    """,
                MustContain = ["[JsonDerivedType(typeof(Coins), \"coins\")]", "[JsonDerivedType(typeof(Gem), \"gem\")]", "List<Loot>"],
                MustNotContain = ["\"$type\":\"coins\"", "\\\"$type\\\":\\\"coins\\\""],
                Hint = "Both attributes go on the line above abstract record Loot;. The list must be a List<Loot>, so each item is written through the base.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    List<Loot> drops = [new Coins(12), new Gem("Ember Shard")];
                    Console.WriteLine(JsonSerializer.Serialize(drops));

                    [JsonDerivedType(typeof(Coins), "coins")]
                    [JsonDerivedType(typeof(Gem), "gem")]
                    abstract record Loot;
                    sealed record Coins(int Amount) : Loot;
                    sealed record Gem(string Name) : Loot;
                    """,
            },
            new Exercise
            {
                Id = "4.8.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Rewards from a file",
                Prompt = """"
                    Write `abstract record Reward;` with the cases `Gold(int Amount)` and `Xp(int Points)`, discriminators `gold` and `xp`. Load this JSON as a `List<Reward>`:

                    ```text
                    [{"$type":"gold","Amount":30},{"$type":"xp","Points":150}]
                    ```

                    and print a line for each, with a switch expression:

                    ```text
                    30 gold
                    150 experience
                    ```
                    """",
                ExpectedOutput = """
                    30 gold
                    150 experience
                    """,
                MustContain = ["JsonSerializer.Deserialize<List<Reward>>(", "[JsonDerivedType(typeof(Xp), \"xp\")]"],
                MustNotContain = ["WriteLine(\"30", "WriteLine(\"150"],
                Hint = "A one-line raw string holds the JSON. Each arm matches a case with a positional pattern, such as Gold(var amount), and a _ arm covers the rest.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string json = """[{"$type":"gold","Amount":30},{"$type":"xp","Points":150}]""";
                    List<Reward> rewards = JsonSerializer.Deserialize<List<Reward>>(json) ?? [];
                    foreach (Reward reward in rewards)
                    {
                        string line = reward switch
                        {
                            Gold(var amount) => $"{amount} gold",
                            Xp(var points) => $"{points} experience",
                            _ => "a reward nobody planned for",
                        };
                        Console.WriteLine(line);
                    }

                    [JsonDerivedType(typeof(Gold), "gold")]
                    [JsonDerivedType(typeof(Xp), "xp")]
                    abstract record Reward;
                    sealed record Gold(int Amount) : Reward;
                    sealed record Xp(int Points) : Reward;
                    """",
            },
            new Exercise
            {
                Id = "4.8.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Spells of a kind",
                Prompt = """
                    Write `abstract record Spell;` with the cases `Heal(int Amount)` and `Bolt(int Damage)`, discriminators `heal` and `bolt`, and a discriminator named `kind` instead of $type. Print a list holding a heal for 25 and a bolt for 18:

                    ```text
                    [{"kind":"heal","Amount":25},{"kind":"bolt","Damage":18}]
                    ```
                    """,
                ExpectedOutput = """
                    [{"kind":"heal","Amount":25},{"kind":"bolt","Damage":18}]
                    """,
                MustContain = ["TypeDiscriminatorPropertyName = \"kind\"", "[JsonDerivedType(typeof(Heal), \"heal\")]"],
                MustNotContain = ["\"kind\":\"heal\"", "\\\"kind\\\":\\\"heal\\\""],
                Hint = "[JsonPolymorphic(TypeDiscriminatorPropertyName = \"kind\")] goes on the base with the [JsonDerivedType] attributes.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    List<Spell> spells = [new Heal(25), new Bolt(18)];
                    Console.WriteLine(JsonSerializer.Serialize(spells));

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
                    [JsonDerivedType(typeof(Heal), "heal")]
                    [JsonDerivedType(typeof(Bolt), "bolt")]
                    abstract record Spell;
                    sealed record Heal(int Amount) : Spell;
                    sealed record Bolt(int Damage) : Spell;
                    """,
            },
            new Exercise
            {
                Id = "4.8.7.e4",
                Tier = ExerciseTier.Core,
                Title = "The case nobody listed",
                Prompt = """
                    This program saves a list of rewards, but crashes with a NotSupportedException: Xp is a Reward, but the base doesn't list it. Add its attribute, with the discriminator `xp`, so it prints:

                    ```text
                    [{"$type":"gold","Amount":25},{"$type":"xp","Points":120}]
                    ```
                    """,
                StarterCode = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    List<Reward> rewards = [new Gold(25), new Xp(120)];
                    Console.WriteLine(JsonSerializer.Serialize(rewards));

                    [JsonDerivedType(typeof(Gold), "gold")]
                    abstract record Reward;
                    sealed record Gold(int Amount) : Reward;
                    sealed record Xp(int Points) : Reward;
                    """,
                ExpectedOutput = """
                    [{"$type":"gold","Amount":25},{"$type":"xp","Points":120}]
                    """,
                MustContain = ["[JsonDerivedType(typeof(Xp), \"xp\")]"],
                Hint = "Every case needs its own [JsonDerivedType] on the base, even one that's never been saved before.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    List<Reward> rewards = [new Gold(25), new Xp(120)];
                    Console.WriteLine(JsonSerializer.Serialize(rewards));

                    [JsonDerivedType(typeof(Gold), "gold")]
                    [JsonDerivedType(typeof(Xp), "xp")]
                    abstract record Reward;
                    sealed record Gold(int Amount) : Reward;
                    sealed record Xp(int Points) : Reward;
                    """,
            },
            new Exercise
            {
                Id = "4.8.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quest log",
                Prompt = """
                    Without looking back, write `abstract record Quest;` with the cases `Active(string Id, int Step)` and `Done(string Id, int Reward)`, and a discriminator named `state`, with the values `active` and `done`. Save a log holding Z02-Q010 at step 1 and Z01-Q004, done for 25 gold, and print the JSON. Then load it and print a line for each quest:

                    ```text
                    [{"state":"active","Id":"Z02-Q010","Step":1},{"state":"done","Id":"Z01-Q004","Reward":25}]
                    Z02-Q010: step 1
                    Z01-Q004: done, 25 gold
                    ```
                    """,
                ExpectedOutput = """
                    [{"state":"active","Id":"Z02-Q010","Step":1},{"state":"done","Id":"Z01-Q004","Reward":25}]
                    Z02-Q010: step 1
                    Z01-Q004: done, 25 gold
                    """,
                MustContain = ["TypeDiscriminatorPropertyName = \"state\"", "JsonSerializer.Deserialize<List<Quest>>("],
                MustNotContain = ["WriteLine(\"Z02", "WriteLine(\"Z01"],
                Hint = "The same shape as the quest log example, without the indenting. Positional patterns pull each case's data out in the switch.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    List<Quest> log = [new Active("Z02-Q010", 1), new Done("Z01-Q004", 25)];
                    string json = JsonSerializer.Serialize(log);
                    Console.WriteLine(json);

                    foreach (Quest quest in JsonSerializer.Deserialize<List<Quest>>(json) ?? [])
                    {
                        string line = quest switch
                        {
                            Active(var id, var step) => $"{id}: step {step}",
                            Done(var id, var reward) => $"{id}: done, {reward} gold",
                            _ => $"{quest}: a state nobody planned for",
                        };
                        Console.WriteLine(line);
                    }

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;
                    """,
            },
            new Exercise
            {
                Id = "4.8.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "What the chest holds",
                Prompt = """
                    Write `abstract record Reward;` with the cases `Gold(int Amount)` and `Item(string Name)`, discriminators `gold` and `item`, and `record Chest(string Place, Reward Inside);`. Save a chest in the Hollow Barrow holding 80 gold, and print its JSON: the property's type is Reward, so the discriminator is written. Load it, and print what's inside:

                    ```text
                    {"Place":"Hollow Barrow","Inside":{"$type":"gold","Amount":80}}
                    The chest in the Hollow Barrow holds 80 gold.
                    ```
                    """,
                ExpectedOutput = """
                    {"Place":"Hollow Barrow","Inside":{"$type":"gold","Amount":80}}
                    The chest in the Hollow Barrow holds 80 gold.
                    """,
                MustContain = ["record Chest(string Place, Reward Inside)", "JsonSerializer.Deserialize<Chest>("],
                MustNotContain = ["holds 80"],
                Hint = "Serialize the chest itself. Its Inside property is declared as a Reward, so JsonSerializer writes it through the base. A switch on loaded.Inside builds the words.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Chest chest = new Chest("Hollow Barrow", new Gold(80));
                    string json = JsonSerializer.Serialize(chest);
                    Console.WriteLine(json);

                    Chest loaded = JsonSerializer.Deserialize<Chest>(json) ?? throw new JsonException("No chest.");
                    string inside = loaded.Inside switch
                    {
                        Gold(var amount) => $"{amount} gold",
                        Item(var name) => $"the {name}",
                        _ => "something nobody planned for",
                    };
                    Console.WriteLine($"The chest in the {loaded.Place} holds {inside}.");

                    [JsonDerivedType(typeof(Gold), "gold")]
                    [JsonDerivedType(typeof(Item), "item")]
                    abstract record Reward;
                    sealed record Gold(int Amount) : Reward;
                    sealed record Item(string Name) : Reward;

                    record Chest(string Place, Reward Inside);
                    """,
            },
            new Exercise
            {
                Id = "4.8.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The fight log",
                Prompt = """
                    Write `abstract record Outcome;` with three cases: `Hit(int Damage)`, `Miss`, which has no data, and `Crit(int Damage, string Effect)`, with the discriminators `hit`, `miss` and `crit`. Save a fight of a hit for 14, a miss and a crit for 30 that dazes, and print the JSON. Load it back, add up the damage with Sum (lesson 3.8.7), and print the total:

                    ```text
                    [{"$type":"hit","Damage":14},{"$type":"miss"},{"$type":"crit","Damage":30,"Effect":"dazed"}]
                    Total damage: 44
                    ```
                    """,
                ExpectedOutput = """
                    [{"$type":"hit","Damage":14},{"$type":"miss"},{"$type":"crit","Damage":30,"Effect":"dazed"}]
                    Total damage: 44
                    """,
                MustContain = ["sealed record Miss : Outcome;", "[JsonDerivedType(typeof(Miss), \"miss\")]", ".Sum("],
                MustNotContain = ["Total damage: 44"],
                Hint = "A case with no data is written as just its discriminator. Sum's lambda can be a switch expression: Hit hit => hit.Damage, Crit crit => crit.Damage, _ => 0.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    List<Outcome> fight = [new Hit(14), new Miss(), new Crit(30, "dazed")];
                    string json = JsonSerializer.Serialize(fight);
                    Console.WriteLine(json);

                    List<Outcome> loaded = JsonSerializer.Deserialize<List<Outcome>>(json) ?? [];
                    int total = loaded.Sum(outcome => outcome switch
                    {
                        Hit hit => hit.Damage,
                        Crit crit => crit.Damage,
                        _ => 0,
                    });
                    Console.WriteLine($"Total damage: {total}");

                    [JsonDerivedType(typeof(Hit), "hit")]
                    [JsonDerivedType(typeof(Miss), "miss")]
                    [JsonDerivedType(typeof(Crit), "crit")]
                    abstract record Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Miss : Outcome;
                    sealed record Crit(int Damage, string Effect) : Outcome;
                    """,
            },
            new Exercise
            {
                Id = "4.8.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bag of gear",
                Prompt = """
                    Write `abstract record Gear;` with three cases: `Weapon(string Name, int Damage)`, `Potion(string Name, int Heal)` and `Key(string Name, string Opens)`, with a discriminator named `kind` and the values `weapon`, `potion` and `key`. Save a bag holding the Ashwood Bow (12 damage), a Healing Draught (heals 25) and the Iron Key (opens the Hollow Barrow) to bag.json, and print the file. Load the bag from the file, and print each piece of gear with a method `string Describe(Gear gear)`:

                    ```text
                    [{"kind":"weapon","Name":"Ashwood Bow","Damage":12},{"kind":"potion","Name":"Healing Draught","Heal":25},{"kind":"key","Name":"Iron Key","Opens":"Hollow Barrow"}]
                    Ashwood Bow: weapon, 12 damage
                    Healing Draught: potion, heals 25
                    Iron Key: key, opens the Hollow Barrow
                    ```
                    """,
                ExpectedOutput = """
                    [{"kind":"weapon","Name":"Ashwood Bow","Damage":12},{"kind":"potion","Name":"Healing Draught","Heal":25},{"kind":"key","Name":"Iron Key","Opens":"Hollow Barrow"}]
                    Ashwood Bow: weapon, 12 damage
                    Healing Draught: potion, heals 25
                    Iron Key: key, opens the Hollow Barrow
                    """,
                MustContain = ["[JsonPolymorphic(", "File.WriteAllText(\"bag.json\"", "File.ReadAllText(\"bag.json\")", "string Describe(Gear gear)"],
                MustNotContain = ["WriteLine(\"Ashwood", "WriteLine(\"Iron"],
                Hint = "Describe is a switch expression with an arm for each case, using positional patterns, and a _ arm for gear nobody planned for.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    List<Gear> bag =
                    [
                        new Weapon("Ashwood Bow", 12),
                        new Potion("Healing Draught", 25),
                        new Key("Iron Key", "Hollow Barrow"),
                    ];
                    File.WriteAllText("bag.json", JsonSerializer.Serialize(bag));
                    Console.WriteLine(File.ReadAllText("bag.json"));

                    List<Gear> loaded = JsonSerializer.Deserialize<List<Gear>>(File.ReadAllText("bag.json")) ?? [];
                    foreach (Gear gear in loaded)
                    {
                        Console.WriteLine(Describe(gear));
                    }

                    string Describe(Gear gear) => gear switch
                    {
                        Weapon(var name, var damage) => $"{name}: weapon, {damage} damage",
                        Potion(var name, var heal) => $"{name}: potion, heals {heal}",
                        Key(var name, var opens) => $"{name}: key, opens the {opens}",
                        _ => $"{gear}: gear nobody planned for",
                    };

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
                    [JsonDerivedType(typeof(Weapon), "weapon")]
                    [JsonDerivedType(typeof(Potion), "potion")]
                    [JsonDerivedType(typeof(Key), "key")]
                    abstract record Gear;
                    sealed record Weapon(string Name, int Damage) : Gear;
                    sealed record Potion(string Name, int Heal) : Gear;
                    sealed record Key(string Name, string Opens) : Gear;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.8.7.d1",
                Prompt = """
                    This program saves the gold found in a chest and loads it back as a Reward, but it crashes as it loads: the JSON doesn't say which case it is. Fix the save, so it prints:

                    ```text
                    Gold { Amount = 40 }
                    ```
                    """,
                BrokenCode = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Gold found = new Gold(40);
                    string json = JsonSerializer.Serialize(found);
                    Reward loaded = JsonSerializer.Deserialize<Reward>(json) ?? throw new JsonException("No reward.");
                    Console.WriteLine(loaded);

                    [JsonDerivedType(typeof(Gold), "gold")]
                    [JsonDerivedType(typeof(Xp), "xp")]
                    abstract record Reward;
                    sealed record Gold(int Amount) : Reward;
                    sealed record Xp(int Points) : Reward;
                    """,
                ExpectedOutput = "Gold { Amount = 40 }",
                Hint = "Print json, and look for the discriminator. What type was Serialize handed, and what type should it be?",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Gold found = new Gold(40);
                    string json = JsonSerializer.Serialize<Reward>(found);
                    Reward loaded = JsonSerializer.Deserialize<Reward>(json) ?? throw new JsonException("No reward.");
                    Console.WriteLine(loaded);

                    [JsonDerivedType(typeof(Gold), "gold")]
                    [JsonDerivedType(typeof(Xp), "xp")]
                    abstract record Reward;
                    sealed record Gold(int Amount) : Reward;
                    sealed record Xp(int Points) : Reward;
                    """,
            },
            new DebugDrill
            {
                Id = "4.8.7.d2",
                Prompt = """
                    This program loads a reward from JSON written by hand, but it crashes as it loads. Fix the JSON, not the code, so it prints:

                    ```text
                    Xp { Points = 300 }
                    ```
                    """,
                BrokenCode = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string json = """{"Points":300,"$type":"xp"}""";
                    Reward reward = JsonSerializer.Deserialize<Reward>(json) ?? throw new JsonException("No reward.");
                    Console.WriteLine(reward);

                    [JsonDerivedType(typeof(Gold), "gold")]
                    [JsonDerivedType(typeof(Xp), "xp")]
                    abstract record Reward;
                    sealed record Gold(int Amount) : Reward;
                    sealed record Xp(int Points) : Reward;
                    """",
                ExpectedOutput = "Xp { Points = 300 }",
                Hint = "Loading must know the case before it can read the case's data. Where does the discriminator have to be?",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string json = """{"$type":"xp","Points":300}""";
                    Reward reward = JsonSerializer.Deserialize<Reward>(json) ?? throw new JsonException("No reward.");
                    Console.WriteLine(reward);

                    [JsonDerivedType(typeof(Gold), "gold")]
                    [JsonDerivedType(typeof(Xp), "xp")]
                    abstract record Reward;
                    sealed record Gold(int Amount) : Reward;
                    sealed record Xp(int Points) : Reward;
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a type discriminator?",
                null,
                ["A property in the JSON, such as \"$type\", that says which derived type an object is", "An attribute that stops a type being saved", "The order properties are written in", "A check that two types are equal"],
                0,
                "Loading reads it to choose which case to make, so a Gold comes back as a Gold, not as the abstract base."),
            new QuizQuestion(
                "Where do the [JsonDerivedType] attributes go?",
                null,
                ["On the base type, one for each case", "On each case", "On the list that holds the items", "In the options' Converters list"],
                0,
                "The base lists every case it may be, each with its discriminator. The cases need nothing extra."),
            new QuizQuestion(
                "What does typeof(Gold) give?",
                null,
                ["The Type object that describes the Gold type", "A new Gold", "The text \"Gold\"", "The type of the variable it's stored in"],
                0,
                "typeof hands over a type as a value. Attributes such as [JsonDerivedType] need it, because they can only be given values known while compiling."),
            new QuizQuestion(
                "Why might JsonSerializer.Serialize(new Gold(25)) leave the discriminator out?",
                null,
                ["It's handed a Gold, not the base, and the discriminator is only written through the base", "Gold has no properties", "The discriminator is only written when saving to a file", "It never leaves it out"],
                0,
                "Write Serialize<Reward>(...), or save it in a List<Reward> or a Reward property, and the discriminator is written."),
            new QuizQuestion(
                "Where must the discriminator be in JSON that's loaded with the default settings?",
                null,
                ["First, before the case's own properties", "Last", "Anywhere in the object", "Outside the object, before its brace"],
                0,
                "Loading has to know the case before it can read its data. JsonSerializer always writes it first."),
        ],
        RecapCards =
        [
            new RecapCard("4.8.7.c1", "What is a type discriminator?", "A property in the JSON, such as \"$type\", that says which derived type an object is, so loading makes the right kind back."),
            new RecapCard("4.8.7.c2", "How do you save record cases so they load as themselves?", "Put [JsonDerivedType(typeof(Case), \"label\")] on the base for every case, and serialize through the base type."),
            new RecapCard("4.8.7.c3", "What does typeof do?", "It gives the Type object describing a type, such as typeof(Gold), so a type can be handed over as a value, for example to an attribute."),
            new RecapCard("4.8.7.c4", "How do you give the discriminator your own name?", "[JsonPolymorphic(TypeDiscriminatorPropertyName = \"kind\")] on the base, next to its [JsonDerivedType] attributes."),
        ],
    };

    private static LessonContent CustomConverters() => new()
    {
        LessonId = "4.8.8",
        Concept = """
            JsonSerializer's way of writing a type is usually right. Sometimes it isn't. A place on the map is two numbers, and JsonSerializer writes `{"X":3,"Y":4}`, when the map files your designers write by hand say `"3,4"`. A price could be the short string `"12g"`. For jobs like these you write a **converter**: a class that decides how one type is written to JSON and read back, for when the usual way isn't right.

            **Why you'd want it.** The file reads the way people expect, and nothing else in the code changes. Wherever a Position is saved, in a room, in a list of exits or in a whole map, the converter writes it.

            Think of a clerk at the border who deals with one kind of document only: passports. Everything else goes to the usual desk, but every passport, whoever carries it, comes to her, and she knows exactly how to read it and how to stamp it.

            **The smallest program:**

            ```
            using System.Text.Json;
            using System.Text.Json.Serialization;

            Room room = new Room("Ashen Ford", new Position(3, 4));
            string json = JsonSerializer.Serialize(room);
            Console.WriteLine(json);

            Room loaded = JsonSerializer.Deserialize<Room>(json) ?? throw new JsonException("No room.");
            Console.WriteLine($"{loaded.Name} is at {loaded.At.X}, {loaded.At.Y}.");

            record Room(string Name, Position At);

            [JsonConverter(typeof(PositionConverter))]
            record Position(int X, int Y);

            sealed class PositionConverter : JsonConverter<Position>
            {
                public override Position Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                {
                    string text = reader.GetString() ?? throw new JsonException("A position must be text, such as \"3,4\".");
                    string[] parts = text.Split(',');
                    return new Position(int.Parse(parts[0]), int.Parse(parts[1]));
                }

                public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) =>
                    writer.WriteStringValue($"{value.X},{value.Y}");
            }
            ```

            ```text
            {"Name":"Ashen Ford","At":"3,4"}
            Ashen Ford is at 3, 4.
            ```

            **Piece by piece:**

            - `JsonConverter<Position>`, from System.Text.Json.Serialization, is the abstract base class (lesson 2.8.7) for converters of Positions. Its two abstract methods, Read and Write, are yours to override.
            - Write is handed a Utf8JsonWriter, the object that writes the JSON text, and the Position. `writer.WriteStringValue(...)` writes one JSON string. It has others for the other kinds of value: WriteNumberValue, WriteBooleanValue and WriteNullValue.
            - Read is handed a Utf8JsonReader, the object that reads the JSON text, already standing on the value: here, the string "3,4". `reader.GetString()` gives back that string, or null for a JSON null. GetInt32 and GetBoolean read the other kinds.
            - The reader comes with ref (lesson 1.13.3), so Read moves the very reader JsonSerializer is using, not a copy.
            - typeToConvert is the Type (lesson 4.8.7) being read, here Position, and options are the options in use. A converter for one type can ignore both.
            - `[JsonConverter(typeof(PositionConverter))]` on Position says: always use this converter for Positions.

            **Bad data.** A file can hold anything. When the JSON isn't what Read needs, throw a JsonException. It's what every other part of loading throws, so the code that loads already catches it, and JsonSerializer fills in its Path. To check what kind of value the reader is standing on, use `reader.TokenType`, a JsonTokenType: an enum with values such as String, Number, True, False and Null.

            **Three places to register one.**

            - `[JsonConverter(typeof(PositionConverter))]` on the type: it's used everywhere that type is saved.
            - `options.Converters.Add(new PositionConverter());` in the options: used wherever those options are, as lesson 4.8.4 did with JsonStringEnumConverter.
            - `[JsonConverter(typeof(PositionConverter))]` on one property: used for that property only.

            If more than one applies, the property's attribute wins, then the options, then the type's attribute.

            **The rules:**

            1. Derive from `JsonConverter<T>`, and override Read and Write.
            2. Write exactly one JSON value in Write, and read that value back in Read.
            3. Throw a JsonException when the JSON isn't what Read needs.
            4. Register it on the type, in the options, or on one property.
            5. Test every converter with a round trip.

            **Common mistakes:**

            - Write and Read disagreeing, such as `"3,4"` written and `"3;4"` expected. Every save works, and no load does.
            - Letting int.Parse's FormatException escape from Read. Loading catches JsonException, not FormatException, so the program crashes.
            - Leaving out `ref` in Read's parameters. It no longer matches the method it overrides: **CS0115**, no suitable method found to override.
            - Reading with the wrong method, such as GetInt32 on a string: it throws.
            """,
        UnderTheHood = """
            **A reader that walks.** Utf8JsonReader reads the JSON's UTF-8 bytes one piece at a time, called a token: the start of an object, a property's name, a string, a number, the end of an array. It never builds the whole document in memory, which is why it's fast. It's a ref struct, a struct that can only live on the stack (lesson 2.11.2), and that's another reason Read takes it by ref.

            **Read's promise.** When Read is called, the reader stands on the value's first token. For a string or a number, that's the whole value. For an object, it stands on the {, and Read must read up to and including the matching }: no more, no less, or JsonSerializer throws a JsonException saying the converter read too much or not enough.

            **Null.** For a class, JsonSerializer deals with a JSON null itself: Read and Write never see it. For a struct, Read is handed the Null token, and has to decide what it means.

            **Converters that use the serializer.** A converter for a type made of other types can hand them back to JsonSerializer: `JsonSerializer.Serialize(writer, value.Inside, options)` writes a value with all the usual rules, and the same options, wherever the writer has got to.
            """,
        Examples =
        [
            new WorkedExample(
                "A position as \"3,4\"",
                """
                using System.Text.Json;
                using System.Text.Json.Serialization;

                Room room = new Room("Ashen Ford", new Position(3, 4));
                string json = JsonSerializer.Serialize(room);
                Console.WriteLine(json);

                Room loaded = JsonSerializer.Deserialize<Room>(json) ?? throw new JsonException("No room.");
                Console.WriteLine($"{loaded.Name} is at {loaded.At.X}, {loaded.At.Y}.");

                record Room(string Name, Position At);

                [JsonConverter(typeof(PositionConverter))]
                record Position(int X, int Y);

                sealed class PositionConverter : JsonConverter<Position>
                {
                    public override Position Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                    {
                        string text = reader.GetString() ?? throw new JsonException("A position must be text, such as \"3,4\".");
                        string[] parts = text.Split(',');
                        return new Position(int.Parse(parts[0]), int.Parse(parts[1]));
                    }

                    public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) =>
                        writer.WriteStringValue($"{value.X},{value.Y}");
                }
                """,
                """
                This prints:

                ```text
                {"Name":"Ashen Ford","At":"3,4"}
                Ashen Ford is at 3, 4.
                ```

                The program from the Concept. Room has no attribute and no converter of its own: JsonSerializer writes it the usual way until it reaches At, a Position, and hands that to PositionConverter, because of the attribute on Position. Write turns it into one JSON string. Loading does the same in reverse: Read is handed the reader standing on "3,4", and makes a Position from it.

                **Try this:** take the attribute off Position. The JSON goes back to `{"Name":"Ashen Ford","At":{"X":3,"Y":4}}`, and still loads.
                """),
            new WorkedExample(
                "Bad data becomes a JsonException",
                """"
                using System.Text.Json;
                using System.Text.Json.Serialization;

                string[] saves =
                [
                    """{"Name":"Mirefen","At":"5,9"}""",
                    """{"Name":"Mirefen","At":"five,nine"}""",
                    """{"Name":"Mirefen","At":42}""",
                ];

                foreach (string save in saves)
                {
                    try
                    {
                        Room room = JsonSerializer.Deserialize<Room>(save) ?? throw new JsonException("No room.");
                        Console.WriteLine($"{room.Name} is at {room.At.X}, {room.At.Y}.");
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"Damaged at {ex.Path}");
                    }
                }

                record Room(string Name, Position At);

                [JsonConverter(typeof(PositionConverter))]
                record Position(int X, int Y);

                sealed class PositionConverter : JsonConverter<Position>
                {
                    public override Position Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                    {
                        if (reader.TokenType != JsonTokenType.String)
                        {
                            throw new JsonException("A position must be text, such as \"3,4\".");
                        }

                        string[] parts = (reader.GetString() ?? "").Split(',');
                        if (parts.Length != 2 || !int.TryParse(parts[0], out int x) || !int.TryParse(parts[1], out int y))
                        {
                            throw new JsonException("A position must be two whole numbers.");
                        }

                        return new Position(x, y);
                    }

                    public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) =>
                        writer.WriteStringValue($"{value.X},{value.Y}");
                }
                """",
                """
                This prints:

                ```text
                Mirefen is at 5, 9.
                Damaged at $.At
                Damaged at $.At
                ```

                This Read checks everything before it trusts it. The second save's position is text, but not numbers, so TryParse fails. The third's is a number, not text, so TokenType is Number, not String. Both throw a JsonException, which the load catches, and JsonSerializer has filled in the Path, so the message can say where the damage is.

                **Try this:** go back to int.Parse in Read, without the checks. The second save now crashes the program with a FormatException, which the catch block doesn't catch.
                """),
            new WorkedExample(
                "A converter in the options",
                """
                using System.Text.Json;
                using System.Text.Json.Serialization;

                JsonSerializerOptions options = new JsonSerializerOptions();
                options.Converters.Add(new PriceConverter());

                List<Ware> wares = [new Ware("Rope", new Price(3)), new Ware("Lantern", new Price(12))];
                string json = JsonSerializer.Serialize(wares, options);
                Console.WriteLine(json);

                List<Ware> back = JsonSerializer.Deserialize<List<Ware>>(json, options) ?? [];
                Console.WriteLine($"{back[1].Item} costs {back[1].Cost.Gold} gold.");

                record Price(int Gold);
                record Ware(string Item, Price Cost);

                sealed class PriceConverter : JsonConverter<Price>
                {
                    public override Price Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                    {
                        string text = reader.GetString() ?? "";
                        if (!text.EndsWith('g') || !int.TryParse(text[..^1], out int gold))
                        {
                            throw new JsonException($"Not a price: {text}");
                        }

                        return new Price(gold);
                    }

                    public override void Write(Utf8JsonWriter writer, Price value, JsonSerializerOptions options) =>
                        writer.WriteStringValue($"{value.Gold}g");
                }
                """,
                """
                This prints:

                ```text
                [{"Item":"Rope","Cost":"3g"},{"Item":"Lantern","Cost":"12g"}]
                Lantern costs 12 gold.
                ```

                This time Price has no attribute: the converter is added to the options, so it's used wherever those options are. Read checks that the text ends in g, and parses what comes before it, `text[..^1]`: everything but the last character (lesson 1.15.2).

                **Try this:** load the JSON without the options. It throws a JsonException: without the converter, JsonSerializer expects a Price to be an object, and finds a string.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Text.Json;

                Console.WriteLine(JsonSerializer.Serialize(new Room("Ashen Ford", new Position(3, 4))));

                record Room(string Name, Position At);
                record Position(int X, int Y);
                """,
                "There's no converter. What does this print?",
                ["{\"Name\":\"Ashen Ford\",\"At\":{\"X\":3,\"Y\":4}}", "{\"Name\":\"Ashen Ford\",\"At\":\"3,4\"}", "{\"Name\":\"Ashen Ford\",\"At\":\"Position { X = 3, Y = 4 }\"}", "{\"Name\":\"Ashen Ford\"}"],
                0,
                "With no converter, a Position is written the usual way: an object with its properties."),
            new PredictQuestion(
                """
                using System.Text.Json;
                using System.Text.Json.Serialization;

                Console.WriteLine(JsonSerializer.Serialize(new Position(3, 4)));

                [JsonConverter(typeof(PositionConverter))]
                record Position(int X, int Y);

                sealed class PositionConverter : JsonConverter<Position>
                {
                    public override Position Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                    {
                        string[] parts = (reader.GetString() ?? "").Split(':');
                        return new Position(int.Parse(parts[0]), int.Parse(parts[1]));
                    }

                    public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) =>
                        writer.WriteStringValue($"{value.X}:{value.Y}");
                }
                """,
                "What does this print?",
                ["\"3:4\"", "3:4", "{\"X\":3,\"Y\":4}", "{\"Position\":\"3:4\"}"],
                0,
                "The whole JSON is the one string Write wrote, and a JSON string has its quotes."),
            new PredictQuestion(
                """"
                using System.Text.Json;
                using System.Text.Json.Serialization;

                try
                {
                    Ware ware = JsonSerializer.Deserialize<Ware>("""{"Item":"Rope","Cost":"lots"}""") ?? throw new JsonException("No ware.");
                    Console.WriteLine(ware.Cost.Gold);
                }
                catch (JsonException)
                {
                    Console.WriteLine("Damaged");
                }

                [JsonConverter(typeof(PriceConverter))]
                record Price(int Gold);
                record Ware(string Item, Price Cost);

                sealed class PriceConverter : JsonConverter<Price>
                {
                    public override Price Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
                        new Price(int.Parse((reader.GetString() ?? "").TrimEnd('g')));

                    public override void Write(Utf8JsonWriter writer, Price value, JsonSerializerOptions options) =>
                        writer.WriteStringValue($"{value.Gold}g");
                }
                """",
                "What happens?",
                ["It crashes with an unhandled FormatException", "It prints Damaged", "It prints 0", "It prints lots"],
                0,
                "int.Parse throws a FormatException, and the catch block only catches JsonException. A converter should check, and throw a JsonException itself."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.8.8.e1",
                Tier = ExerciseTier.Core,
                Title = "A position as text",
                Prompt = """
                    Write `record Position(int X, int Y);` and a converter `PositionConverter` that writes a Position as one JSON string, `X,Y`, and reads it back by splitting at the comma. Put `[JsonConverter(typeof(PositionConverter))]` on the record. Print the JSON for the position 7, 2:

                    ```text
                    "7,2"
                    ```

                    This program only uses Write, but a converter needs both methods.
                    """,
                ExpectedOutput = """
                    "7,2"
                    """,
                MustContain = [": JsonConverter<Position>", "public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options)", "WriteStringValue("],
                MustNotContain = ["WriteLine(\"\\\"7"],
                Hint = "Copy the shape of the Concept's PositionConverter. Write's string is $\"{value.X},{value.Y}\".",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Console.WriteLine(JsonSerializer.Serialize(new Position(7, 2)));

                    [JsonConverter(typeof(PositionConverter))]
                    record Position(int X, int Y);

                    sealed class PositionConverter : JsonConverter<Position>
                    {
                        public override Position Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                        {
                            string[] parts = (reader.GetString() ?? "").Split(',');
                            return new Position(int.Parse(parts[0]), int.Parse(parts[1]));
                        }

                        public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) =>
                            writer.WriteStringValue($"{value.X},{value.Y}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Reading a position",
                Prompt = """
                    Write the same Position and PositionConverter. This time, load a Position from the JSON string `"4,9"`, written in C# as `"\"4,9\""`, and print:

                    ```text
                    X 4, Y 9
                    ```
                    """,
                ExpectedOutput = "X 4, Y 9",
                MustContain = ["public override Position Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)", "reader.GetString()", "JsonSerializer.Deserialize<Position>("],
                MustNotContain = ["WriteLine(\"X 4"],
                Hint = "Deserialize<Position> hands the string to Read. GetString gives back the text between the quotes, 4,9, ready to split.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Position place = JsonSerializer.Deserialize<Position>("\"4,9\"") ?? throw new JsonException("No position.");
                    Console.WriteLine($"X {place.X}, Y {place.Y}");

                    [JsonConverter(typeof(PositionConverter))]
                    record Position(int X, int Y);

                    sealed class PositionConverter : JsonConverter<Position>
                    {
                        public override Position Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                        {
                            string[] parts = (reader.GetString() ?? "").Split(',');
                            return new Position(int.Parse(parts[0]), int.Parse(parts[1]));
                        }

                        public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) =>
                            writer.WriteStringValue($"{value.X},{value.Y}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Rooms in a file",
                Prompt = """
                    With the same Position and PositionConverter, write `record Room(string Name, Position At);`. Save a list of two rooms, the Ashen Ford at 3, 4 and Mirefen at 3, 5, to rooms.json, and print the file:

                    ```text
                    [{"Name":"Ashen Ford","At":"3,4"},{"Name":"Mirefen","At":"3,5"}]
                    ```
                    """,
                ExpectedOutput = """
                    [{"Name":"Ashen Ford","At":"3,4"},{"Name":"Mirefen","At":"3,5"}]
                    """,
                MustContain = ["record Room(string Name, Position At)", "File.WriteAllText(\"rooms.json\"", "File.ReadAllText(\"rooms.json\")"],
                MustNotContain = ["\"At\":\"3,4\"", "\\\"At\\\":\\\"3,4\\\""],
                Hint = "Room needs nothing new: the attribute on Position makes JsonSerializer use the converter wherever a Position turns up.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    List<Room> rooms = [new Room("Ashen Ford", new Position(3, 4)), new Room("Mirefen", new Position(3, 5))];
                    File.WriteAllText("rooms.json", JsonSerializer.Serialize(rooms));
                    Console.WriteLine(File.ReadAllText("rooms.json"));

                    record Room(string Name, Position At);

                    [JsonConverter(typeof(PositionConverter))]
                    record Position(int X, int Y);

                    sealed class PositionConverter : JsonConverter<Position>
                    {
                        public override Position Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                        {
                            string[] parts = (reader.GetString() ?? "").Split(',');
                            return new Position(int.Parse(parts[0]), int.Parse(parts[1]));
                        }

                        public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) =>
                            writer.WriteStringValue($"{value.X},{value.Y}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Write and Read disagree",
                Prompt = """
                    This program saves a room and loads it back, but crashes with a FormatException as it loads. Read and Write don't agree about the format. Make Write match Read, so it prints:

                    ```text
                    Ashen Ford is at 3, 4.
                    ```
                    """,
                StarterCode = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string json = JsonSerializer.Serialize(new Room("Ashen Ford", new Position(3, 4)));
                    Room loaded = JsonSerializer.Deserialize<Room>(json) ?? throw new JsonException("No room.");
                    Console.WriteLine($"{loaded.Name} is at {loaded.At.X}, {loaded.At.Y}.");

                    record Room(string Name, Position At);

                    [JsonConverter(typeof(PositionConverter))]
                    record Position(int X, int Y);

                    sealed class PositionConverter : JsonConverter<Position>
                    {
                        public override Position Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                        {
                            string[] parts = (reader.GetString() ?? "").Split(',');
                            return new Position(int.Parse(parts[0]), int.Parse(parts[1]));
                        }

                        public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) =>
                            writer.WriteStringValue($"{value.X};{value.Y}");
                    }
                    """,
                ExpectedOutput = "Ashen Ford is at 3, 4.",
                MustContain = ["$\"{value.X},{value.Y}\""],
                Hint = "Print json to see what Write wrote, then split it the way Read does. How many pieces are there?",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string json = JsonSerializer.Serialize(new Room("Ashen Ford", new Position(3, 4)));
                    Room loaded = JsonSerializer.Deserialize<Room>(json) ?? throw new JsonException("No room.");
                    Console.WriteLine($"{loaded.Name} is at {loaded.At.X}, {loaded.At.Y}.");

                    record Room(string Name, Position At);

                    [JsonConverter(typeof(PositionConverter))]
                    record Position(int X, int Y);

                    sealed class PositionConverter : JsonConverter<Position>
                    {
                        public override Position Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                        {
                            string[] parts = (reader.GetString() ?? "").Split(',');
                            return new Position(int.Parse(parts[0]), int.Parse(parts[1]));
                        }

                        public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) =>
                            writer.WriteStringValue($"{value.X},{value.Y}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: prices in the options",
                Prompt = """
                    Without looking back, write `record Price(int Gold);`, `record Ware(string Item, Price Cost);` and a converter `PriceConverter` that writes a price as a string such as `12g`, and reads one back, throwing a JsonException when the text doesn't end in g or what's before it isn't a whole number. Add the converter to the options, not to the type. Save the wares, rope at 3 gold and a lantern at 12, print the JSON, load them back with the same options, and print the total:

                    ```text
                    [{"Item":"Rope","Cost":"3g"},{"Item":"Lantern","Cost":"12g"}]
                    Total: 15 gold
                    ```
                    """,
                ExpectedOutput = """
                    [{"Item":"Rope","Cost":"3g"},{"Item":"Lantern","Cost":"12g"}]
                    Total: 15 gold
                    """,
                MustContain = ["options.Converters.Add(new PriceConverter())", ": JsonConverter<Price>", "throw new JsonException(", ".Sum("],
                MustNotContain = ["[JsonConverter(", "Total: 15"],
                Hint = "In Read, text[..^1] is everything but the last character. TryParse it, and throw a JsonException if that fails or the text doesn't end with 'g'.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    JsonSerializerOptions options = new JsonSerializerOptions();
                    options.Converters.Add(new PriceConverter());

                    List<Ware> wares = [new Ware("Rope", new Price(3)), new Ware("Lantern", new Price(12))];
                    string json = JsonSerializer.Serialize(wares, options);
                    Console.WriteLine(json);

                    List<Ware> loaded = JsonSerializer.Deserialize<List<Ware>>(json, options) ?? [];
                    Console.WriteLine($"Total: {loaded.Sum(ware => ware.Cost.Gold)} gold");

                    record Price(int Gold);
                    record Ware(string Item, Price Cost);

                    sealed class PriceConverter : JsonConverter<Price>
                    {
                        public override Price Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                        {
                            string text = reader.GetString() ?? "";
                            if (!text.EndsWith('g') || !int.TryParse(text[..^1], out int gold))
                            {
                                throw new JsonException($"Not a price: {text}");
                            }

                            return new Price(gold);
                        }

                        public override void Write(Utf8JsonWriter writer, Price value, JsonSerializerOptions options) =>
                            writer.WriteStringValue($"{value.Gold}g");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A damaged price list",
                Prompt = """
                    This program loads a price list whose price is damaged, and should say so calmly, but it crashes: Read lets int.Parse's FormatException escape, and the load only catches JsonException. Change Read so it throws a JsonException instead, using TryParse, and the program prints:

                    ```text
                    The price list is damaged at $.Cost.
                    ```
                    """,
                StarterCode = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    JsonSerializerOptions options = new JsonSerializerOptions();
                    options.Converters.Add(new PriceConverter());

                    try
                    {
                        Ware ware = JsonSerializer.Deserialize<Ware>("""{"Item":"Rope","Cost":"three gold"}""", options) ?? throw new JsonException("No ware.");
                        Console.WriteLine($"{ware.Item}: {ware.Cost.Gold} gold");
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"The price list is damaged at {ex.Path}.");
                    }

                    record Price(int Gold);
                    record Ware(string Item, Price Cost);

                    sealed class PriceConverter : JsonConverter<Price>
                    {
                        public override Price Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                        {
                            string text = reader.GetString() ?? "";
                            return new Price(int.Parse(text.TrimEnd('g')));
                        }

                        public override void Write(Utf8JsonWriter writer, Price value, JsonSerializerOptions options) =>
                            writer.WriteStringValue($"{value.Gold}g");
                    }
                    """",
                ExpectedOutput = "The price list is damaged at $.Cost.",
                MustContain = ["int.TryParse(", "throw new JsonException("],
                MustNotContain = ["int.Parse("],
                Hint = "Keep the text's g check and the TryParse in one if: when either fails, throw a JsonException. JsonSerializer fills in its Path.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    JsonSerializerOptions options = new JsonSerializerOptions();
                    options.Converters.Add(new PriceConverter());

                    try
                    {
                        Ware ware = JsonSerializer.Deserialize<Ware>("""{"Item":"Rope","Cost":"three gold"}""", options) ?? throw new JsonException("No ware.");
                        Console.WriteLine($"{ware.Item}: {ware.Cost.Gold} gold");
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"The price list is damaged at {ex.Path}.");
                    }

                    record Price(int Gold);
                    record Ware(string Item, Price Cost);

                    sealed class PriceConverter : JsonConverter<Price>
                    {
                        public override Price Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                        {
                            string text = reader.GetString() ?? "";
                            if (!text.EndsWith('g') || !int.TryParse(text[..^1], out int gold))
                            {
                                throw new JsonException($"Not a price: {text}");
                            }

                            return new Price(gold);
                        }

                        public override void Write(Utf8JsonWriter writer, Price value, JsonSerializerOptions options) =>
                            writer.WriteStringValue($"{value.Gold}g");
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.8.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Rarity by its letter",
                Prompt = """"
                    The item tables save rarity as one letter: C, U, R or E. Write `enum Rarity { Common, Uncommon, Rare, Epic }` and a converter `RarityLetterConverter : JsonConverter<Rarity>` that writes the first letter of the rarity's name, and reads a letter back with a switch expression, throwing a JsonException for anything else. Use it on one property only, with `[property: JsonConverter(typeof(RarityLetterConverter))]` on the parameter of `record Item(string Name, Rarity Grade);`.

                    Print the Ember Ring, a rare item, as JSON. Then load `{"Name":"Ashen Crown","Grade":"E"}` and print:

                    ```text
                    {"Name":"Ember Ring","Grade":"R"}
                    Ashen Crown is Epic.
                    ```
                    """",
                ExpectedOutput = """
                    {"Name":"Ember Ring","Grade":"R"}
                    Ashen Crown is Epic.
                    """,
                MustContain = ["[property: JsonConverter(typeof(RarityLetterConverter))]", ": JsonConverter<Rarity>", "throw new JsonException("],
                MustNotContain = ["WriteLine(\"Ashen Crown"],
                Hint = "value.ToString()[..1] is the first letter of the enum value's name. Read switches on reader.GetString(): \"C\" => Rarity.Common, and so on, with a last arm that throws.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    Item ring = new Item("Ember Ring", Rarity.Rare);
                    Console.WriteLine(JsonSerializer.Serialize(ring));

                    Item crown = JsonSerializer.Deserialize<Item>("""{"Name":"Ashen Crown","Grade":"E"}""") ?? throw new JsonException("No item.");
                    Console.WriteLine($"{crown.Name} is {crown.Grade}.");

                    enum Rarity { Common, Uncommon, Rare, Epic }

                    record Item(string Name, [property: JsonConverter(typeof(RarityLetterConverter))] Rarity Grade);

                    sealed class RarityLetterConverter : JsonConverter<Rarity>
                    {
                        public override Rarity Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => reader.GetString() switch
                        {
                            "C" => Rarity.Common,
                            "U" => Rarity.Uncommon,
                            "R" => Rarity.Rare,
                            "E" => Rarity.Epic,
                            var letter => throw new JsonException($"Not a rarity: {letter}"),
                        };

                        public override void Write(Utf8JsonWriter writer, Rarity value, JsonSerializerOptions options) =>
                            writer.WriteStringValue(value.ToString()[..1]);
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.8.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The map file",
                Prompt = """"
                    Write `record Position(int X, int Y)` with a body that overrides ToString to give `X,Y`, a PositionConverter that writes `value.ToString()` and reads back with checks (TryParse, two pieces, or a JsonException), and `record Room(string Name, Position At, List<Position> Exits);`. Write a method `List<Room> Load(string path)`.

                    Save a map of two rooms to map.json: the Ashen Ford at 3,4, with exits to 3,5 and 4,4, and Mirefen at 3,5, with an exit to 3,4. Print the file, then load it and print each room. Then write the damaged map `[{"Name":"Ashen Ford","At":"three,four","Exits":[]}]` into map.json, try to load it, catch the JsonException, and print its type's name:

                    ```text
                    [{"Name":"Ashen Ford","At":"3,4","Exits":["3,5","4,4"]},{"Name":"Mirefen","At":"3,5","Exits":["3,4"]}]
                    Ashen Ford at 3,4: exits to 3,5, 4,4
                    Mirefen at 3,5: exits to 3,4
                    A damaged map: JsonException
                    ```
                    """",
                ExpectedOutput = """
                    [{"Name":"Ashen Ford","At":"3,4","Exits":["3,5","4,4"]},{"Name":"Mirefen","At":"3,5","Exits":["3,4"]}]
                    Ashen Ford at 3,4: exits to 3,5, 4,4
                    Mirefen at 3,5: exits to 3,4
                    A damaged map: JsonException
                    """,
                MustContain = ["public override string ToString()", "List<Position> Exits", "int.TryParse(", "catch (JsonException", "List<Room> Load(string path)"],
                MustNotContain = ["WriteLine(\"A damaged map: JsonException", "WriteLine(\"Mirefen"],
                Hint = "The converter is used for At and for every item in Exits, because the attribute is on Position. Printing a Position, or joining a list of them, uses its ToString.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    List<Room> map =
                    [
                        new Room("Ashen Ford", new Position(3, 4), [new Position(3, 5), new Position(4, 4)]),
                        new Room("Mirefen", new Position(3, 5), [new Position(3, 4)]),
                    ];
                    File.WriteAllText("map.json", JsonSerializer.Serialize(map));
                    Console.WriteLine(File.ReadAllText("map.json"));

                    foreach (Room room in Load("map.json"))
                    {
                        Console.WriteLine($"{room.Name} at {room.At}: exits to {string.Join(", ", room.Exits)}");
                    }

                    File.WriteAllText("map.json", """[{"Name":"Ashen Ford","At":"three,four","Exits":[]}]""");
                    try
                    {
                        Load("map.json");
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"A damaged map: {ex.GetType().Name}");
                    }

                    List<Room> Load(string path) => JsonSerializer.Deserialize<List<Room>>(File.ReadAllText(path)) ?? [];

                    record Room(string Name, Position At, List<Position> Exits);

                    [JsonConverter(typeof(PositionConverter))]
                    record Position(int X, int Y)
                    {
                        public override string ToString() => $"{X},{Y}";
                    }

                    sealed class PositionConverter : JsonConverter<Position>
                    {
                        public override Position Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                        {
                            string[] parts = (reader.GetString() ?? "").Split(',');
                            if (parts.Length != 2 || !int.TryParse(parts[0], out int x) || !int.TryParse(parts[1], out int y))
                            {
                                throw new JsonException("A position must be two whole numbers, such as \"3,4\".");
                            }

                            return new Position(x, y);
                        }

                        public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) =>
                            writer.WriteStringValue(value.ToString());
                    }
                    """",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.8.8.d1",
                Prompt = """
                    This converter doesn't compile. Among Sharpen's errors is:

                    ```text
                    CS0115: 'PositionConverter.Read(Utf8JsonReader, Type, JsonSerializerOptions)': no suitable method found to override
                    ```

                    Fix it so the program prints:

                    ```text
                    Ashen Ford is at 3, 4.
                    ```
                    """,
                BrokenCode = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string json = JsonSerializer.Serialize(new Room("Ashen Ford", new Position(3, 4)));
                    Room loaded = JsonSerializer.Deserialize<Room>(json) ?? throw new JsonException("No room.");
                    Console.WriteLine($"{loaded.Name} is at {loaded.At.X}, {loaded.At.Y}.");

                    record Room(string Name, Position At);

                    [JsonConverter(typeof(PositionConverter))]
                    record Position(int X, int Y);

                    sealed class PositionConverter : JsonConverter<Position>
                    {
                        public override Position Read(Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                        {
                            string[] parts = (reader.GetString() ?? "").Split(',');
                            return new Position(int.Parse(parts[0]), int.Parse(parts[1]));
                        }

                        public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) =>
                            writer.WriteStringValue($"{value.X},{value.Y}");
                    }
                    """,
                ExpectedOutput = "Ashen Ford is at 3, 4.",
                Hint = "An override must match the method it overrides exactly, parameter by parameter. How is the reader passed in JsonConverter<T>'s Read?",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string json = JsonSerializer.Serialize(new Room("Ashen Ford", new Position(3, 4)));
                    Room loaded = JsonSerializer.Deserialize<Room>(json) ?? throw new JsonException("No room.");
                    Console.WriteLine($"{loaded.Name} is at {loaded.At.X}, {loaded.At.Y}.");

                    record Room(string Name, Position At);

                    [JsonConverter(typeof(PositionConverter))]
                    record Position(int X, int Y);

                    sealed class PositionConverter : JsonConverter<Position>
                    {
                        public override Position Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                        {
                            string[] parts = (reader.GetString() ?? "").Split(',');
                            return new Position(int.Parse(parts[0]), int.Parse(parts[1]));
                        }

                        public override void Write(Utf8JsonWriter writer, Position value, JsonSerializerOptions options) =>
                            writer.WriteStringValue($"{value.X},{value.Y}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.8.8.d2",
                Prompt = """
                    This program saves a ware and loads it back, but it crashes as it loads. Write writes a price as text, such as `3g`, and Read reads it the wrong way. Fix Read, so it prints:

                    ```text
                    Rope costs 3 gold.
                    ```
                    """,
                BrokenCode = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string json = JsonSerializer.Serialize(new Ware("Rope", new Price(3)));
                    Ware loaded = JsonSerializer.Deserialize<Ware>(json) ?? throw new JsonException("No ware.");
                    Console.WriteLine($"{loaded.Item} costs {loaded.Cost.Gold} gold.");

                    [JsonConverter(typeof(PriceConverter))]
                    record Price(int Gold);
                    record Ware(string Item, Price Cost);

                    sealed class PriceConverter : JsonConverter<Price>
                    {
                        public override Price Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
                            new Price(reader.GetInt32());

                        public override void Write(Utf8JsonWriter writer, Price value, JsonSerializerOptions options) =>
                            writer.WriteStringValue($"{value.Gold}g");
                    }
                    """,
                ExpectedOutput = "Rope costs 3 gold.",
                Hint = "What kind of JSON value did Write write: a number or a string? Read must read the same kind, then take the g off.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    string json = JsonSerializer.Serialize(new Ware("Rope", new Price(3)));
                    Ware loaded = JsonSerializer.Deserialize<Ware>(json) ?? throw new JsonException("No ware.");
                    Console.WriteLine($"{loaded.Item} costs {loaded.Cost.Gold} gold.");

                    [JsonConverter(typeof(PriceConverter))]
                    record Price(int Gold);
                    record Ware(string Item, Price Cost);

                    sealed class PriceConverter : JsonConverter<Price>
                    {
                        public override Price Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                        {
                            string text = reader.GetString() ?? "";
                            if (!text.EndsWith('g') || !int.TryParse(text[..^1], out int gold))
                            {
                                throw new JsonException($"Not a price: {text}");
                            }

                            return new Price(gold);
                        }

                        public override void Write(Utf8JsonWriter writer, Price value, JsonSerializerOptions options) =>
                            writer.WriteStringValue($"{value.Gold}g");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a converter, in JSON?",
                null,
                ["A class that decides how one type is written to JSON and read back", "A method that turns JSON into XML", "An option that changes every name", "The part of JsonSerializer that opens files"],
                0,
                "A converter takes over one type, writing it and reading it in its own way, wherever that type is saved."),
            new QuizQuestion(
                "Which two methods does a JsonConverter<T> override?",
                null,
                ["Read and Write", "Serialize and Deserialize", "Load and Save", "Parse and ToString"],
                0,
                "Read is handed a Utf8JsonReader and gives back a T; Write is handed a Utf8JsonWriter and the T to write."),
            new QuizQuestion(
                "What should Read throw when the JSON isn't what it needs?",
                null,
                ["A JsonException", "A FormatException", "An ArgumentException", "Nothing: it should give back null"],
                0,
                "Loading already catches JsonException, and JsonSerializer fills in its Path. Other exceptions escape the load."),
            new QuizQuestion(
                "A converter is on the type with [JsonConverter], and a different one is in the options. Which is used?",
                null,
                ["The one in the options", "The one on the type", "Both, one after the other", "Neither: it throws"],
                0,
                "A property's attribute wins first, then the options, then the type's attribute."),
            new QuizQuestion(
                "Why does Read take its reader with ref?",
                null,
                ["So Read moves the very reader JsonSerializer is using, not a copy", "So Read can't change the reader", "Because the reader is a class", "So the reader can be null"],
                0,
                "Utf8JsonReader is a struct. Passed by ref, the tokens Read takes are gone from JsonSerializer's reader too, and it carries on after them."),
        ],
        RecapCards =
        [
            new RecapCard("4.8.8.c1", "What is a converter?", "A class that decides how one type is written to JSON and read back, for when JsonSerializer's usual way isn't right."),
            new RecapCard("4.8.8.c2", "How do you write a converter?", "Derive from JsonConverter<T>, override Read(ref Utf8JsonReader, Type, JsonSerializerOptions) and Write(Utf8JsonWriter, T, JsonSerializerOptions)."),
            new RecapCard("4.8.8.c3", "Where can a converter be registered?", "With [JsonConverter(typeof(...))] on the type or on one property, or with options.Converters.Add. The property's wins, then the options', then the type's."),
            new RecapCard("4.8.8.c4", "What should a converter do with bad data?", "Check it, with TokenType and TryParse, and throw a JsonException, which loading already catches."),
        ],
    };

    private static LessonContent JsonWithoutAClass() => new()
    {
        LessonId = "4.8.9",
        Concept = """"
            Every load so far needed a class to load into. Sometimes there isn't one, or it doesn't fit: a save written by last year's version of the game, with coins where the class now has Gold; a settings file you need one value from; a file from another tool, with fifty values where you want three. System.Text.Json can load JSON without a class, as a tree of nodes you can walk, read and change.

            **Two ways:**

            - JsonNode, in the System.Text.Json.Nodes namespace: a tree you can read and change, then write out again.
            - JsonDocument, in System.Text.Json: a tree you can only read, but faster.

            **Why you'd want it.** Emberfall's saves carry a version number. When version 2 renamed coins to gold, every version 1 save already on a player's device still said coins. Before loading an old save into the new classes, the game opens it as a JsonNode, renames the property, sets the version to 2, and then deserializes it as usual. That's a **migration**: changing data saved in an old format into the new one, such as upgrading an old save before it's loaded.

            Think of an archivist with an old letter in a spelling that's changed. She doesn't rewrite it from memory. She takes the original, crosses out each old word and writes the new one above it, and files it with the new letters.

            **The smallest program:**

            ```
            using System.Text.Json;
            using System.Text.Json.Nodes;

            string json = """{"name":"Ayla","level":5,"bag":["rope","torch"]}""";
            JsonNode save = JsonNode.Parse(json) ?? throw new JsonException("The save is empty.");

            string name = save["name"]!.GetValue<string>();
            int level = save["level"]!.GetValue<int>();
            Console.WriteLine($"{name}, level {level}");

            save["level"] = level + 1;
            save["bag"]!.AsArray().Add("map");
            Console.WriteLine(save.ToJsonString());
            ```

            ```text
            Ayla, level 5
            {"name":"Ayla","level":6,"bag":["rope","torch","map"]}
            ```

            **Piece by piece:**

            - `JsonNode.Parse(json)` reads the text into a tree of nodes, and gives back the top one: here, the whole object. It's a `JsonNode?`, because the JSON `null` gives back null. Text that isn't JSON throws a JsonException.
            - `save["name"]` is an indexer (lesson 2.14.4): the node for the property called name, or null when there isn't one, so it's a `JsonNode?` too. The `!` (lesson 2.5.9) says you know it's there; if it isn't, the next call throws a NullReferenceException.
            - `GetValue<int>()` turns a node holding a value into a C# value of that type.
            - `save["level"] = level + 1;` changes the property, or adds it if it isn't there. An int, a string or a bool turns into a node by itself.
            - `AsArray()` gives the node as a JsonArray: a list of nodes, with Add, Count and an indexer. `AsObject()` gives a JsonObject, with Remove and ContainsKey.
            - `ToJsonString()` writes the whole tree out as JSON again. Hand it options with WriteIndented for a tidy file.

            **A tree from nothing.** JsonObject and JsonArray are made with new, and a JsonObject is filled the way a dictionary is (lesson 3.2.1):

            ```
            JsonObject hero = new JsonObject
            {
                ["name"] = "Bram",
                ["level"] = 3,
                ["bag"] = new JsonArray("rope"),
            };
            ```

            **JsonDocument.** For reading only, JsonDocument is quicker. It's IDisposable (lesson 4.6.2): it borrows memory from a shared pool, and Dispose gives it back, so make it with using.

            ```
            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;
            int level = root.GetProperty("level").GetInt32();
            ```

            RootElement is the top value, a JsonElement. GetProperty finds a property, and throws a KeyNotFoundException when there isn't one; TryGetProperty is its Try pattern (lesson 4.2.5). GetString, GetInt32 and GetBoolean read values, GetArrayLength counts an array, and EnumerateArray goes through its items in a foreach. Once the document is disposed, none of its elements can be used.

            **Which to use:**

            - JsonSerializer with a class, whenever a class fits. It's the clearest.
            - JsonNode to change JSON, such as migrating an old save before deserializing it.
            - JsonDocument to read a few values quickly, such as each save's name and level for the Load screen.

            **The rules:**

            1. Parse gives back the top node, which can be null: check it.
            2. An indexer gives back null for a property that isn't there: check before you use `!`.
            3. Read values with `GetValue<T>()` on a node, or GetInt32 and the rest on a JsonElement.
            4. Make a JsonDocument with using, and don't keep its elements after it's disposed.
            5. Migrate old JSON with JsonNode, then deserialize it as usual.

            **Common mistakes:**

            - `save["Level"]` when the file says level. Names are matched exactly, so it's null, and the `!` leads to a NullReferenceException.
            - `GetValue<int>()` on a node holding text, such as "5" in quotes: it throws, because the JSON says it's a string.
            - Using a JsonElement after its JsonDocument has been disposed: an ObjectDisposedException.
            - No `using System.Text.Json.Nodes;`: **CS0103**, The name 'JsonNode' does not exist in the current context.
            """",
        UnderTheHood = """
            **Nodes know their parent.** Every JsonNode in a tree has a Parent, and a node can belong to only one tree at a time. To move a value from one place to another, read it out as a C# value and set that, rather than moving the node itself, as the migrations in this lesson do.

            **Order.** A JsonObject keeps its properties in the order they were read or added. Setting a property that's already there changes its value where it stands; a new property goes at the end.

            **A JsonElement is a view.** A JsonDocument keeps the JSON's bytes in one block of borrowed memory, and each JsonElement is a small struct that points into it. That's why it's quick, and why disposing the document makes every element useless. To keep an element after its document is gone, call its Clone method.

            **From a node to a class.** Once a node has the right shape, JsonSerializer can load it: `JsonSerializer.Deserialize<Save>(node.ToJsonString(), options)`. There's also a Deserialize that takes the node itself, which skips writing the text.

            **Why versions.** A migration only works if every save says which version it is. Put the version in from the first save the game ever writes, even when there's only one version: it costs one number, and it's the only way to tell an old save from a new one later.
            """,
        Words =
        [
            new GlossaryWord("migration", "Changing data saved in an old format into the new one, such as upgrading an old save before it's loaded."),
        ],
        Examples =
        [
            new WorkedExample(
                "Read a node, change a node",
                """"
                using System.Text.Json;
                using System.Text.Json.Nodes;

                string json = """{"name":"Ayla","level":5,"bag":["rope","torch"]}""";
                JsonNode save = JsonNode.Parse(json) ?? throw new JsonException("The save is empty.");

                string name = save["name"]!.GetValue<string>();
                int level = save["level"]!.GetValue<int>();
                Console.WriteLine($"{name}, level {level}");

                save["level"] = level + 1;
                save["bag"]!.AsArray().Add("map");
                Console.WriteLine(save.ToJsonString());
                """",
                """
                This prints:

                ```text
                Ayla, level 5
                {"name":"Ayla","level":6,"bag":["rope","torch","map"]}
                ```

                The program from the Concept. There's no Hero class anywhere: the JSON is a tree, and the program reads two values from it by name, changes one, adds an item to the array, and writes the whole tree out again. level keeps its place in the object, because setting a property that's there already changes its value where it stands.

                **Try this:** add `save["gold"] = 120;`. It isn't there yet, so it's added, at the end of the object.
                """),
            new WorkedExample(
                "Migrating an old save",
                """"
                using System.Text.Json;
                using System.Text.Json.Nodes;

                string oldSave = """{"version":1,"name":"Bram","coins":40}""";

                JsonObject save = (JsonNode.Parse(oldSave) ?? throw new JsonException("The save is empty.")).AsObject();
                if (save["version"]!.GetValue<int>() == 1)
                {
                    int coins = save["coins"]!.GetValue<int>();
                    save.Remove("coins");
                    save["gold"] = coins;
                    save["version"] = 2;
                }

                string upgraded = save.ToJsonString();
                Console.WriteLine(upgraded);

                JsonSerializerOptions options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                Save loaded = JsonSerializer.Deserialize<Save>(upgraded, options) ?? throw new JsonException("The save is empty.");
                Console.WriteLine($"{loaded.Name} has {loaded.Gold} gold (save version {loaded.Version}).");

                record Save(int Version, string Name, int Gold);
                """",
                """
                This prints:

                ```text
                {"version":2,"name":"Bram","gold":40}
                Bram has 40 gold (save version 2).
                ```

                The save is a version 1 save, so the program reads the coins out as an int, removes the old property, adds gold with the same amount, and stamps the version as 2. Only then does JsonSerializer load it, into the record the game uses today. The record never has to know that coins existed.

                gold is new, so it goes at the end; version was there already, so it stays first.

                **Try this:** load the old save straight into Save, without the migration. It loads with 0 gold and version 1, and no error: the worst kind of failure, a silent one.
                """),
            new WorkedExample(
                "A Load screen with JsonDocument",
                """"
                using System.Text.Json;

                string[] saves =
                [
                    """{"version":2,"name":"Ayla","level":5,"gold":120,"bag":["rope","torch"]}""",
                    """{"version":2,"name":"Bram","level":3,"gold":40,"bag":[]}""",
                ];

                foreach (string save in saves)
                {
                    using JsonDocument document = JsonDocument.Parse(save);
                    JsonElement root = document.RootElement;
                    string name = root.GetProperty("name").GetString() ?? "?";
                    int level = root.GetProperty("level").GetInt32();
                    int items = root.GetProperty("bag").GetArrayLength();
                    Console.WriteLine($"{name}, level {level}, {items} items");
                }
                """",
                """
                This prints:

                ```text
                Ayla, level 5, 2 items
                Bram, level 3, 0 items
                ```

                A Load screen only needs a line for each save, not the whole save. JsonDocument reads just the three values it's asked for. Each document is made with a using declaration (lesson 4.6.3), so it's disposed at the end of each pass round the loop, and its borrowed memory goes back.

                **Try this:** ask for `root.GetProperty("class")`. There's no such property, so it throws a KeyNotFoundException. TryGetProperty is the calm way to ask.
                """),
            new WorkedExample(
                "A tree from nothing",
                """
                using System.Text.Json;
                using System.Text.Json.Nodes;

                JsonObject hero = new JsonObject
                {
                    ["name"] = "Bram",
                    ["level"] = 3,
                    ["bag"] = new JsonArray("rope", "torch"),
                };
                hero["companion"] = new JsonObject { ["name"] = "Tamsin", ["loyalty"] = 40 };

                JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                Console.WriteLine(hero.ToJsonString(options));
                """,
                """
                This prints:

                ```text
                {
                  "name": "Bram",
                  "level": 3,
                  "bag": [
                    "rope",
                    "torch"
                  ],
                  "companion": {
                    "name": "Tamsin",
                    "loyalty": 40
                  }
                }
                ```

                The tree is built in code, with no class and no JSON text to start from. The initializer fills the object the way it would fill a dictionary, and the companion is added afterwards, as an object inside the object. ToJsonString takes the same options as Serialize.

                **Try this:** remove the bag with `hero.Remove("bag");` before printing. The rest keeps its order.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """"
                using System.Text.Json.Nodes;

                JsonNode save = JsonNode.Parse("""{"name":"Cora"}""")!;
                Console.WriteLine(save["level"] is null);
                """",
                "What does this print?",
                ["True", "False", "Nothing: it throws a KeyNotFoundException", "0"],
                0,
                "An indexer gives back null for a property that isn't there. It's GetProperty, on a JsonElement, that throws."),
            new PredictQuestion(
                """
                using System.Text.Json.Nodes;

                JsonObject hero = new JsonObject { ["name"] = "Wren" };
                hero["level"] = 4;
                hero["name"] = "Wren the Swift";
                Console.WriteLine(hero.ToJsonString());
                """,
                "What does this print?",
                ["{\"name\":\"Wren the Swift\",\"level\":4}", "{\"level\":4,\"name\":\"Wren the Swift\"}", "{\"name\":\"Wren\",\"level\":4,\"name\":\"Wren the Swift\"}", "{\"name\":\"Wren\",\"level\":4}"],
                0,
                "level is new, so it goes at the end. name was there already, so its value changes where it stands."),
            new PredictQuestion(
                """"
                using System.Text.Json;

                using JsonDocument document = JsonDocument.Parse("""{"name":"Dain"}""");
                Console.WriteLine(document.RootElement.GetProperty("level").GetInt32());
                """",
                "What happens?",
                ["It crashes with a KeyNotFoundException", "It prints 0", "It prints nothing", "It prints null"],
                0,
                "GetProperty throws when there's no property with that name. TryGetProperty gives back false instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.8.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Two values, no class",
                Prompt = """"
                    Without writing a class, parse `{"name":"Marsh Wolf","health":60}` with JsonNode, read the name and the health with GetValue, and print:

                    ```text
                    Marsh Wolf has 60 health.
                    ```
                    """",
                ExpectedOutput = "Marsh Wolf has 60 health.",
                MustContain = ["JsonNode.Parse(", "GetValue<string>()", "GetValue<int>()"],
                MustNotContain = ["WriteLine(\"Marsh", "class "],
                Hint = "Parse gives back a JsonNode?; ?? throw turns it into a JsonNode. Then node[\"name\"]!.GetValue<string>(), and the same for the health as an int.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Nodes;

                    JsonNode wolf = JsonNode.Parse("""{"name":"Marsh Wolf","health":60}""") ?? throw new JsonException("No monster.");
                    string name = wolf["name"]!.GetValue<string>();
                    int health = wolf["health"]!.GetValue<int>();
                    Console.WriteLine($"{name} has {health} health.");
                    """",
            },
            new Exercise
            {
                Id = "4.8.9.e2",
                Tier = ExerciseTier.Core,
                Title = "A wound in the JSON",
                Prompt = """"
                    Parse `{"name":"Marsh Wolf","health":60}` with JsonNode. The wolf takes 14 damage: set its health to the old health minus 14, and print the JSON:

                    ```text
                    {"name":"Marsh Wolf","health":46}
                    ```
                    """",
                ExpectedOutput = """
                    {"name":"Marsh Wolf","health":46}
                    """,
                MustContain = ["JsonNode.Parse(", "- 14", ".ToJsonString()"],
                MustNotContain = ["46"],
                Hint = "Read the health with GetValue<int>(), and set wolf[\"health\"] to it minus 14. ToJsonString writes the changed tree.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Nodes;

                    JsonNode wolf = JsonNode.Parse("""{"name":"Marsh Wolf","health":60}""") ?? throw new JsonException("No monster.");
                    wolf["health"] = wolf["health"]!.GetValue<int>() - 14;
                    Console.WriteLine(wolf.ToJsonString());
                    """",
            },
            new Exercise
            {
                Id = "4.8.9.e3",
                Tier = ExerciseTier.Core,
                Title = "One setting",
                Prompt = """"
                    The settings file holds `{"textSize":18,"showHints":true,"readingSpeed":"Slow"}`. Read just the text size with a JsonDocument, made with a using declaration, and print:

                    ```text
                    Text size: 18
                    ```
                    """",
                ExpectedOutput = "Text size: 18",
                MustContain = ["using JsonDocument", "GetProperty(\"textSize\")", "GetInt32()"],
                MustNotContain = ["WriteLine(\"Text size: 18"],
                Hint = "document.RootElement.GetProperty(\"textSize\") finds the property, and GetInt32 reads its value.",
                Solution = """"
                    using System.Text.Json;

                    string json = """{"textSize":18,"showHints":true,"readingSpeed":"Slow"}""";
                    using JsonDocument document = JsonDocument.Parse(json);
                    int textSize = document.RootElement.GetProperty("textSize").GetInt32();
                    Console.WriteLine($"Text size: {textSize}");
                    """",
            },
            new Exercise
            {
                Id = "4.8.9.e4",
                Tier = ExerciseTier.Core,
                Title = "No title",
                Prompt = """
                    This program reads a hero's title, but Bram's save has none, and the program crashes with a NullReferenceException. Read the title calmly: when there's no title node, use `no title`, so it prints:

                    ```text
                    Bram, no title
                    ```
                    """,
                StarterCode = """"
                    using System.Text.Json;
                    using System.Text.Json.Nodes;

                    JsonNode hero = JsonNode.Parse("""{"name":"Bram","level":3}""") ?? throw new JsonException("No hero.");
                    string name = hero["name"]!.GetValue<string>();
                    string title = hero["title"]!.GetValue<string>();
                    Console.WriteLine($"{name}, {title}");
                    """",
                ExpectedOutput = "Bram, no title",
                MustContain = ["?.GetValue<string>()"],
                Hint = "The ! promised a node that isn't there. ?. (lesson 2.5.7) calls GetValue only when there is one, and ?? gives the words when there isn't.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Nodes;

                    JsonNode hero = JsonNode.Parse("""{"name":"Bram","level":3}""") ?? throw new JsonException("No hero.");
                    string name = hero["name"]!.GetValue<string>();
                    string title = hero["title"]?.GetValue<string>() ?? "no title";
                    Console.WriteLine($"{name}, {title}");
                    """",
            },
            new Exercise
            {
                Id = "4.8.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: coins to gold",
                Prompt = """"
                    Without looking back, migrate the old save `{"version":1,"name":"Wren","coins":90}`: when its version is 1, remove coins, add gold with the same amount, and set the version to 2. Print the upgraded JSON. Then deserialize it, with camelCase options, into `record Save(int Version, string Name, int Gold);`, and print:

                    ```text
                    {"version":2,"name":"Wren","gold":90}
                    Wren has 90 gold.
                    ```
                    """",
                ExpectedOutput = """
                    {"version":2,"name":"Wren","gold":90}
                    Wren has 90 gold.
                    """,
                MustContain = [".AsObject()", ".Remove(\"coins\")", "JsonSerializer.Deserialize<Save>("],
                MustNotContain = ["\"gold\":90", "WriteLine(\"Wren"],
                Hint = "Read the coins into an int before you remove them. Setting gold adds it at the end; setting version changes it where it stands.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Nodes;

                    string oldSave = """{"version":1,"name":"Wren","coins":90}""";
                    JsonObject save = (JsonNode.Parse(oldSave) ?? throw new JsonException("The save is empty.")).AsObject();
                    if (save["version"]!.GetValue<int>() == 1)
                    {
                        int coins = save["coins"]!.GetValue<int>();
                        save.Remove("coins");
                        save["gold"] = coins;
                        save["version"] = 2;
                    }

                    string upgraded = save.ToJsonString();
                    Console.WriteLine(upgraded);

                    JsonSerializerOptions options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    Save loaded = JsonSerializer.Deserialize<Save>(upgraded, options) ?? throw new JsonException("The save is empty.");
                    Console.WriteLine($"{loaded.Name} has {loaded.Gold} gold.");

                    record Save(int Version, string Name, int Gold);
                    """",
            },
            new Exercise
            {
                Id = "4.8.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Quests done",
                Prompt = """"
                    The quest log is this JSON array:

                    ```text
                    [{"id":"Z01-Q001","done":true,"reward":40},{"id":"Z01-Q002","done":false,"reward":25},{"id":"Z01-Q003","done":true,"reward":60}]
                    ```

                    With a JsonDocument and EnumerateArray, count the quests that are done and add up their rewards, and print:

                    ```text
                    2 quests done, 100 gold earned
                    ```
                    """",
                ExpectedOutput = "2 quests done, 100 gold earned",
                MustContain = ["JsonDocument.Parse(", ".EnumerateArray()", "GetBoolean()"],
                MustNotContain = ["WriteLine(\"2 quests"],
                Hint = "foreach (JsonElement quest in document.RootElement.EnumerateArray()), then GetProperty(\"done\").GetBoolean() decides whether to count it.",
                Solution = """"
                    using System.Text.Json;

                    string json = """[{"id":"Z01-Q001","done":true,"reward":40},{"id":"Z01-Q002","done":false,"reward":25},{"id":"Z01-Q003","done":true,"reward":60}]""";
                    using JsonDocument document = JsonDocument.Parse(json);

                    int done = 0;
                    int gold = 0;
                    foreach (JsonElement quest in document.RootElement.EnumerateArray())
                    {
                        if (quest.GetProperty("done").GetBoolean())
                        {
                            done++;
                            gold += quest.GetProperty("reward").GetInt32();
                        }
                    }

                    Console.WriteLine($"{done} quests done, {gold} gold earned");
                    """",
            },
            new Exercise
            {
                Id = "4.8.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Cora, built by hand",
                Prompt = """
                    Build a JsonObject for Cora, level 7, with a bag holding a lantern and a rope, using an initializer. Then she gains a level, so set level to 8, and Tamsin joins her, so add `companion` with the value `Tamsin`. Print it indented:

                    ```text
                    {
                      "name": "Cora",
                      "level": 8,
                      "bag": [
                        "lantern",
                        "rope"
                      ],
                      "companion": "Tamsin"
                    }
                    ```
                    """,
                ExpectedOutput = """
                    {
                      "name": "Cora",
                      "level": 8,
                      "bag": [
                        "lantern",
                        "rope"
                      ],
                      "companion": "Tamsin"
                    }
                    """,
                MustContain = ["new JsonObject", "new JsonArray(", ".ToJsonString(options)", "WriteIndented = true"],
                MustNotContain = ["\"level\": 8"],
                Hint = "The initializer sets name, level and bag; two more lines set level again and add the companion. Pass indented options to ToJsonString.",
                Solution = """
                    using System.Text.Json;
                    using System.Text.Json.Nodes;

                    JsonObject hero = new JsonObject
                    {
                        ["name"] = "Cora",
                        ["level"] = 7,
                        ["bag"] = new JsonArray("lantern", "rope"),
                    };
                    hero["level"] = 8;
                    hero["companion"] = "Tamsin";

                    JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                    Console.WriteLine(hero.ToJsonString(options));
                    """,
            },
            new Exercise
            {
                Id = "4.8.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A ladder of versions",
                Prompt = """"
                    Saves have reached version 3. Version 2 renamed coins to gold, and version 3 added a bag, which version 2 saves don't have. Write `JsonObject Upgrade(JsonObject save)`, which climbs one step at a time: a version 1 save has its coins renamed to gold and becomes version 2; then a version 2 save gets an empty bag, `new JsonArray()`, and becomes version 3. Each step reads the version afresh, so a version 1 save climbs both steps.

                    Load these three saves, remembering each one's version before it's upgraded:

                    ```text
                    {"version":1,"name":"Bram","coins":40}
                    {"version":2,"name":"Cora","gold":75}
                    {"version":3,"name":"Dain","gold":300,"bag":["rope","map"]}
                    ```

                    Deserialize each upgraded save, with camelCase options, into `record Save(int Version, string Name, int Gold, List<string> Bag);`, and print:

                    ```text
                    Bram: 40 gold, 0 items (was version 1)
                    Cora: 75 gold, 0 items (was version 2)
                    Dain: 300 gold, 2 items (was version 3)
                    ```
                    """",
                ExpectedOutput = """
                    Bram: 40 gold, 0 items (was version 1)
                    Cora: 75 gold, 0 items (was version 2)
                    Dain: 300 gold, 2 items (was version 3)
                    """,
                MustContain = ["JsonObject Upgrade(JsonObject save)", "new JsonArray()", ".Remove(\"coins\")", "JsonSerializer.Deserialize<Save>("],
                MustNotContain = ["WriteLine(\"Bram", "WriteLine(\"Cora"],
                Hint = "Two ifs in a row, not if and else: the first turns version 1 into 2, and the second, reading the version again, turns 2 into 3.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Nodes;

                    string[] saves =
                    [
                        """{"version":1,"name":"Bram","coins":40}""",
                        """{"version":2,"name":"Cora","gold":75}""",
                        """{"version":3,"name":"Dain","gold":300,"bag":["rope","map"]}""",
                    ];

                    JsonSerializerOptions options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                    foreach (string text in saves)
                    {
                        JsonObject save = (JsonNode.Parse(text) ?? throw new JsonException("The save is empty.")).AsObject();
                        int original = save["version"]!.GetValue<int>();
                        Save loaded = JsonSerializer.Deserialize<Save>(Upgrade(save).ToJsonString(), options)
                            ?? throw new JsonException("The save is empty.");
                        Console.WriteLine($"{loaded.Name}: {loaded.Gold} gold, {loaded.Bag.Count} items (was version {original})");
                    }

                    JsonObject Upgrade(JsonObject save)
                    {
                        if (save["version"]!.GetValue<int>() == 1)
                        {
                            int coins = save["coins"]!.GetValue<int>();
                            save.Remove("coins");
                            save["gold"] = coins;
                            save["version"] = 2;
                        }

                        if (save["version"]!.GetValue<int>() == 2)
                        {
                            save["bag"] = new JsonArray();
                            save["version"] = 3;
                        }

                        return save;
                    }

                    record Save(int Version, string Name, int Gold, List<string> Bag);
                    """",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.8.9.d1",
                Prompt = """
                    This program should print `Ayla is level 5.`, but it crashes, and Sharpen shows:

                    ```text
                    NullReferenceException: Object reference not set to an instance of an object.
                    ```

                    Find out why, and fix it.
                    """,
                BrokenCode = """"
                    using System.Text.Json;
                    using System.Text.Json.Nodes;

                    JsonNode hero = JsonNode.Parse("""{"name":"Ayla","level":5}""") ?? throw new JsonException("No hero.");
                    int level = hero["Level"]!.GetValue<int>();
                    Console.WriteLine($"Ayla is level {level}.");
                    """",
                ExpectedOutput = "Ayla is level 5.",
                Hint = "The indexer gave back null, and the ! hid it. Compare the name in the indexer with the name in the JSON.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Nodes;

                    JsonNode hero = JsonNode.Parse("""{"name":"Ayla","level":5}""") ?? throw new JsonException("No hero.");
                    int level = hero["level"]!.GetValue<int>();
                    Console.WriteLine($"Ayla is level {level}.");
                    """",
            },
            new DebugDrill
            {
                Id = "4.8.9.d2",
                Prompt = """
                    ReadRoot parses some JSON and gives back its root element, but using that element crashes the program with an ObjectDisposedException. Fix ReadRoot, so the program prints:

                    ```text
                    Ayla
                    ```
                    """,
                BrokenCode = """"
                    using System.Text.Json;

                    JsonElement root = ReadRoot("""{"name":"Ayla","level":5}""");
                    Console.WriteLine(root.GetProperty("name").GetString());

                    JsonElement ReadRoot(string json)
                    {
                        using JsonDocument document = JsonDocument.Parse(json);
                        return document.RootElement;
                    }
                    """",
                ExpectedOutput = "Ayla",
                Hint = "The using declaration disposes the document as ReadRoot returns, and the element points into the document's memory. Under the hood says how to keep an element.",
                Solution = """"
                    using System.Text.Json;

                    JsonElement root = ReadRoot("""{"name":"Ayla","level":5}""");
                    Console.WriteLine(root.GetProperty("name").GetString());

                    JsonElement ReadRoot(string json)
                    {
                        using JsonDocument document = JsonDocument.Parse(json);
                        return document.RootElement.Clone();
                    }
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When is JsonNode the right tool rather than JsonSerializer with a class?",
                null,
                ["When there's no class that fits, or you need to change the JSON itself, such as migrating an old save", "Whenever the JSON has a list in it", "Whenever the file is large", "Never: JsonNode is an older way"],
                0,
                "With a class that fits, JsonSerializer is clearest. JsonNode is for JSON you need to read or change without one."),
            new QuizQuestion(
                "What does node[\"level\"] give back when there's no level property?",
                null,
                ["null", "0", "An empty node", "It throws a KeyNotFoundException"],
                0,
                "The indexer gives back JsonNode?, null when the property isn't there. Check it, or use ?. and ??."),
            new QuizQuestion(
                "Why is a JsonDocument made with using?",
                null,
                ["It borrows memory from a shared pool, and Dispose gives it back", "So it can't be changed", "Because it holds the file open", "So its elements can be used after it's gone"],
                0,
                "JsonDocument is IDisposable. Once it's disposed, its elements can't be used, unless you Clone one first."),
            new QuizQuestion(
                "What is a migration, for saves?",
                null,
                ["Changing data saved in an old format into the new one, such as upgrading an old save before it's loaded", "Moving a save to another folder", "Copying a save as a backup", "Deleting saves that are too old"],
                0,
                "The version number says which steps a save needs. After the migration, the usual classes load it."),
            new QuizQuestion(
                "In a JsonObject, where does a property that was just added go?",
                null,
                ["At the end", "At the start", "In order A to Z", "Nobody knows: the order isn't kept"],
                0,
                "A JsonObject keeps its properties in the order they were read or added. Changing one that's there already leaves it where it is."),
        ],
        RecapCards =
        [
            new RecapCard("4.8.9.c1", "What are JsonNode and JsonDocument for?", "Reading JSON without a class: JsonNode as a tree you can change and write out again, JsonDocument as a faster, read-only one."),
            new RecapCard("4.8.9.c2", "How do you read a value with JsonNode?", "node[\"name\"] gives the property's node, or null; GetValue<T>() turns a node into a C# value."),
            new RecapCard("4.8.9.c3", "What is a migration?", "Changing data saved in an old format into the new one, such as upgrading an old save, by its version number, before it's loaded."),
            new RecapCard("4.8.9.c4", "What must you remember about JsonDocument?", "It's IDisposable, so make it with using, and its JsonElements can't be used after it's disposed, unless you Clone them."),
        ],
    };

    private static LessonContent XmlWithXDocument() => new()
    {
        LessonId = "4.8.10",
        Concept = """
            JSON isn't the only text format for data. Older than JSON, and still everywhere, is **XML**: a text format that holds data in nested elements marked with tags, such as <hero level="5">Aria</hero>. You've written some already: the /// comments of lesson 1.18.7 are XML, and so is the project file that tells .NET how to build a program, the .csproj.

            **The pieces:**

            ```text
            <hero level="5" class="Ranger">
              <name>Ayla</name>
              <bag>
                <item>rope</item>
                <item>torch</item>
              </bag>
            </hero>
            ```

            - An element is a start tag, `<name>`, its content, and an end tag with a slash, `</name>`. An element with no content can close itself: `<bag />`.
            - Elements nest, like objects in JSON. Every start tag needs its end tag, and an element must end before the one around it does.
            - A start tag can hold attributes: a name, an equals sign and a value in quotes, such as `level="5"`. XML's attributes are a different thing from C#'s, with the same name.
            - One element, the root, holds all the rest: here, hero.
            - Text can't hold `<` or `&` as they are: they're written `&lt;` and `&amp;`.

            **Why you'd want it.** Plenty of data you'll be handed is XML: older games' item tables, settings from other tools, and the files .NET itself uses. Your own saves can be JSON, and you'll still need to read XML.

            Think of nested boxes in a removal van. A box labelled "kitchen" holds one labelled "cups", which holds the cups. The labels on the lids are the tags, and a note taped to a lid, "fragile", is an attribute.

            **LINQ to XML.** .NET's tool for XML lives in the System.Xml.Linq namespace. XElement is an element, XAttribute an attribute, and XDocument a whole document.

            **The smallest program:**

            ```
            using System.Xml.Linq;

            XElement hero = new XElement("hero",
                new XAttribute("level", 5),
                new XElement("name", "Ayla"),
                new XElement("gold", 120));
            Console.WriteLine(hero);

            int level = (int)hero.Attribute("level")!;
            string name = hero.Element("name")?.Value ?? "";
            Console.WriteLine($"{name} is level {level}.");
            ```

            ```text
            <hero level="5">
              <name>Ayla</name>
              <gold>120</gold>
            </hero>
            Ayla is level 5.
            ```

            **Piece by piece:**

            - `new XElement("hero", ...)` makes an element called hero. After the name comes its content, as many things as you like: attributes, other elements, or a value such as "Ayla" or 120, which becomes its text.
            - Printing an XElement writes it as XML, indented two spaces for each level.
            - `hero.Attribute("level")` finds an attribute by its name, or gives back null. A cast reads its value as an int, a bool or another type: `(int)hero.Attribute("level")!`. Cast to `int?` instead, and a missing attribute gives null rather than an exception.
            - `hero.Element("name")` finds the first element inside hero with that name, or gives back null, and Value is its text. Casts work on elements too: `(int)hero.Element("gold")!` is 120.
            - `hero.Elements("item")` gives back every element inside with that name, in order, ready for foreach or LINQ.

            **Text and files.** `XElement.Parse(text)` reads XML from a string. For a whole file, `XDocument.Load(path)` reads one and `document.Save(path)` writes one, with a first line saying it's XML. A document's Root property is its root element, or null if it has none.

            **Lists.** A list in XML is just repeated elements, and LINQ builds them. An element's content can be a whole sequence, so `new XElement("bag", bag.Select(item => new XElement("item", item)))` makes a bag holding an item element for each thing in it.

            **The rules:**

            1. `using System.Xml.Linq;` for XElement, XAttribute and XDocument.
            2. Build an element with `new XElement(name, content...)`, with its attributes among the content.
            3. Find with Element, Elements and Attribute, and expect null for anything that isn't there.
            4. Read values with Value, or a cast to the type you want.
            5. XDocument.Load and Save for files.

            **Common mistakes:**

            - A `!` on an element or attribute that isn't there: Element gives back null, and an exception follows.
            - Names are case-sensitive: `Element("Name")` doesn't find `<name>`.
            - A space in a name: `new XElement("save slot")` throws an XmlException, because XML names can't hold spaces.
            - Building XML by hand with + and forgetting to escape an &, which makes the file unreadable. XElement escapes text for you.
            - No `using System.Xml.Linq;`: **CS0246**, The type or namespace name 'XElement' could not be found.
            """,
        UnderTheHood = """
            **XML came first.** XML was published as a standard in the late 1990s, and for years it was how programs exchanged data. JSON came later, smaller, and closer to the objects programs already had, and took over much of that job. XML kept the jobs it's best at: documents that mix text and markup, and files with strict rules that a program can check.

            **Attributes or elements.** The same data can go either way: `<hero level="5" />` or `<hero><level>5</level></hero>`. A common habit is attributes for small facts about an element, such as an id or a level, and elements for anything with parts of its own, or anything that repeats.

            **Everything is text.** XML holds only text, so `new XAttribute("level", 5)` writes "5", and a bool is written true or false, in lower case, as XML expects. The casts turn the text back, and throw a FormatException when it isn't what they expected.

            **Spaces.** When XElement.Parse reads XML, the spaces and line breaks that only lay it out are thrown away, and printing lays it out afresh. So XML you print can look different from XML you read, while holding the same data.

            **XmlSerializer.** .NET also has an XmlSerializer, which turns classes into XML the way JsonSerializer turns them into JSON. LINQ to XML is the more flexible tool for files you didn't design.
            """,
        Examples =
        [
            new WorkedExample(
                "A hero in XML",
                """
                using System.Xml.Linq;

                XElement hero = new XElement("hero",
                    new XAttribute("level", 5),
                    new XElement("name", "Ayla"),
                    new XElement("gold", 120));
                Console.WriteLine(hero);

                int level = (int)hero.Attribute("level")!;
                string name = hero.Element("name")?.Value ?? "";
                Console.WriteLine($"{name} is level {level}.");
                """,
                """
                This prints:

                ```text
                <hero level="5">
                  <name>Ayla</name>
                  <gold>120</gold>
                </hero>
                Ayla is level 5.
                ```

                The program from the Concept. The XAttribute goes inside hero's start tag; the two XElements go inside hero, each on its own line. The level comes back through a cast, and the name through Element and Value.

                **Try this:** add `new XElement("bag")` to hero's content. With nothing in it, it's written `<bag />`.
                """),
            new WorkedExample(
                "A bag of items",
                """
                using System.Xml.Linq;

                string[] bag = ["rope", "torch", "map"];
                XElement hero = new XElement("hero",
                    new XAttribute("name", "Bram"),
                    new XElement("bag", bag.Select(item => new XElement("item", item))));
                Console.WriteLine(hero);

                foreach (XElement item in hero.Element("bag")!.Elements("item"))
                {
                    Console.WriteLine($"Bram carries {item.Value}.");
                }
                """,
                """
                This prints:

                ```text
                <hero name="Bram">
                  <bag>
                    <item>rope</item>
                    <item>torch</item>
                    <item>map</item>
                  </bag>
                </hero>
                Bram carries rope.
                Bram carries torch.
                Bram carries map.
                ```

                Select turns each string into an item element, and the bag element takes the whole sequence as its content. Reading goes the other way: Element finds the bag, and Elements gives back its items in order.

                **Try this:** give each item a count with an attribute, `new XAttribute("count", 1)`, inside the Select.
                """),
            new WorkedExample(
                "An item table from a file",
                """"
                using System.Xml.Linq;

                string table = """
                    <items>
                      <item id="I001" rarity="Common" price="3">Rope</item>
                      <item id="I002" rarity="Rare" price="250">Ember Ring</item>
                      <item id="I003" rarity="Uncommon" price="40">Ashwood Bow</item>
                    </items>
                    """;
                File.WriteAllText("items.xml", table);

                XDocument document = XDocument.Load("items.xml");
                XElement items = document.Root ?? throw new FormatException("The item table has no root element.");
                foreach (XElement item in items.Elements("item").OrderByDescending(entry => (int)entry.Attribute("price")!))
                {
                    string id = item.Attribute("id")?.Value ?? "?";
                    int price = (int)item.Attribute("price")!;
                    string rarity = item.Attribute("rarity")?.Value ?? "?";
                    Console.WriteLine($"{id} {item.Value}: {price} gold, {rarity}");
                }
                """",
                """
                This prints:

                ```text
                I002 Ember Ring: 250 gold, Rare
                I003 Ashwood Bow: 40 gold, Uncommon
                I001 Rope: 3 gold, Common
                ```

                A table a designer might keep in XML. XDocument.Load reads the whole file, and Root is the items element. Elements gives back every item, OrderByDescending (lesson 3.8.4) sorts them by price, read through a cast, and each one's attributes and text make a line.

                **Try this:** print only the rare ones, with a Where before the OrderByDescending.
                """),
            new WorkedExample(
                "A save in XML",
                """
                using System.Xml.Linq;

                XDocument save = new XDocument(
                    new XElement("save",
                        new XAttribute("version", 2),
                        new XElement("hero",
                            new XAttribute("name", "Cora"),
                            new XAttribute("level", 7)),
                        new XElement("bag",
                            new XElement("item", "lantern"),
                            new XElement("item", "rope"))));
                save.Save("save.xml");

                XElement root = XDocument.Load("save.xml").Root ?? throw new FormatException("The save has no root element.");
                XElement hero = root.Element("hero") ?? throw new FormatException("The save has no hero.");
                int version = (int)root.Attribute("version")!;
                int level = (int)hero.Attribute("level")!;
                Console.WriteLine($"Version {version}: {hero.Attribute("name")?.Value}, level {level}");

                IEnumerable<string> items = root.Element("bag")!.Elements("item").Select(item => item.Value);
                Console.WriteLine($"Bag: {string.Join(", ", items)}");
                """,
                """
                This prints:

                ```text
                Version 2: Cora, level 7
                Bag: lantern, rope
                ```

                An XDocument wraps the root element, and Save writes it to a file with XML's first line. Loading it gives a new document, and every value is read back through its name, exactly as with JSON. A missing root or hero becomes an exception with a clear message, through `?? throw`.

                **Try this:** open the file's text with `File.ReadAllText("save.xml")` and print it, to see the line Save adds at the top.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Xml.Linq;

                Console.WriteLine(new XElement("bag"));
                """,
                "What does this print?",
                ["<bag />", "<bag></bag>", "bag", "Nothing: an element needs content"],
                0,
                "An element with nothing in it closes itself, with a space before the slash."),
            new PredictQuestion(
                """
                using System.Xml.Linq;

                XElement note = new XElement("note", "Salt & pepper");
                Console.WriteLine(note);
                Console.WriteLine(note.Value);
                """,
                "What is the first line printed?",
                ["<note>Salt &amp; pepper</note>", "<note>Salt & pepper</note>", "Salt & pepper", "Nothing: & isn't allowed, so it throws"],
                0,
                "An & can't stand alone in XML text, so XElement writes it as &amp;. Value gives back the real text, Salt & pepper, on the second line."),
            new PredictQuestion(
                """"
                using System.Xml.Linq;

                XElement hero = XElement.Parse("""<hero name="Bram" level="3" />""");
                int gold = (int?)hero.Attribute("gold") ?? 0;
                Console.WriteLine(gold);
                """",
                "What does this print?",
                ["0", "3", "Nothing: it throws, because there's no gold attribute", "null"],
                0,
                "There's no gold attribute, so Attribute gives back null. Cast to int?, null stays null, and ?? turns it into 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.8.10.e1",
                Tier = ExerciseTier.Core,
                Title = "A monster in a tag",
                Prompt = """
                    Build an XElement called monster, with two attributes, name `Marsh Wolf` and health 60, and print it:

                    ```text
                    <monster name="Marsh Wolf" health="60" />
                    ```
                    """,
                ExpectedOutput = """
                    <monster name="Marsh Wolf" health="60" />
                    """,
                MustContain = ["new XElement(\"monster\"", "new XAttribute(\"name\"", "new XAttribute(\"health\", 60)"],
                MustNotContain = ["WriteLine(\"<monster"],
                Hint = "The attributes are the element's content, after its name. With no other content, the element closes itself.",
                Solution = """
                    using System.Xml.Linq;

                    XElement wolf = new XElement("monster",
                        new XAttribute("name", "Marsh Wolf"),
                        new XAttribute("health", 60));
                    Console.WriteLine(wolf);
                    """,
            },
            new Exercise
            {
                Id = "4.8.10.e2",
                Tier = ExerciseTier.Core,
                Title = "A potion from XML",
                Prompt = """"
                    Read this XML with XElement.Parse:

                    ```text
                    <potion heal="25">Healing Draught</potion>
                    ```

                    Read the heal attribute as an int with a cast, and the element's text with Value, and print:

                    ```text
                    Healing Draught heals 25.
                    ```
                    """",
                ExpectedOutput = "Healing Draught heals 25.",
                MustContain = ["XElement.Parse(", "(int)potion.Attribute(\"heal\")", ".Value"],
                MustNotContain = ["WriteLine(\"Healing"],
                Hint = "A one-line raw string holds the XML, quotes and all. The cast needs a ! after Attribute(...), because Attribute can give back null.",
                Solution = """"
                    using System.Xml.Linq;

                    XElement potion = XElement.Parse("""<potion heal="25">Healing Draught</potion>""");
                    int heal = (int)potion.Attribute("heal")!;
                    Console.WriteLine($"{potion.Value} heals {heal}.");
                    """",
            },
            new Exercise
            {
                Id = "4.8.10.e3",
                Tier = ExerciseTier.Core,
                Title = "A quest in XML",
                Prompt = """
                    Build a quest element with an id attribute, `Z01-Q003`, and two elements inside: title, `The Drowned Bell`, and reward, 40. Print it:

                    ```text
                    <quest id="Z01-Q003">
                      <title>The Drowned Bell</title>
                      <reward>40</reward>
                    </quest>
                    ```
                    """,
                ExpectedOutput = """
                    <quest id="Z01-Q003">
                      <title>The Drowned Bell</title>
                      <reward>40</reward>
                    </quest>
                    """,
                MustContain = ["new XElement(\"quest\"", "new XElement(\"title\"", "new XElement(\"reward\", 40)"],
                MustNotContain = ["WriteLine(\"<quest"],
                Hint = "The attribute and the two elements are all content of the quest element, in the order they should appear.",
                Solution = """
                    using System.Xml.Linq;

                    XElement quest = new XElement("quest",
                        new XAttribute("id", "Z01-Q003"),
                        new XElement("title", "The Drowned Bell"),
                        new XElement("reward", 40));
                    Console.WriteLine(quest);
                    """,
            },
            new Exercise
            {
                Id = "4.8.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Name, not Name",
                Prompt = """
                    This program reads Bram's name and level from XML, but crashes with a NullReferenceException. Fix it so it prints:

                    ```text
                    Bram, level 3
                    ```
                    """,
                StarterCode = """"
                    using System.Xml.Linq;

                    XElement hero = XElement.Parse("""<hero><name>Bram</name><level>3</level></hero>""");
                    string name = hero.Element("Name")!.Value;
                    int level = (int)hero.Element("level")!;
                    Console.WriteLine($"{name}, level {level}");
                    """",
                ExpectedOutput = "Bram, level 3",
                MustContain = ["hero.Element(\"name\")"],
                Hint = "Element gave back null, and the ! hid it until Value was read. Compare the name you asked for with the tag in the XML.",
                Solution = """"
                    using System.Xml.Linq;

                    XElement hero = XElement.Parse("""<hero><name>Bram</name><level>3</level></hero>""");
                    string name = hero.Element("name")!.Value;
                    int level = (int)hero.Element("level")!;
                    Console.WriteLine($"{name}, level {level}");
                    """",
            },
            new Exercise
            {
                Id = "4.8.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the party in XML",
                Prompt = """
                    Without looking back, write `record Hero(string Name, int Level);` and a list of Ayla at level 5, Bram at 3 and Cora at 7. Build a party element holding a hero element for each, with name and level attributes, using Select, and print it. Then read the levels back from the XML, add them up with Sum, and print the total:

                    ```text
                    <party>
                      <hero name="Ayla" level="5" />
                      <hero name="Bram" level="3" />
                      <hero name="Cora" level="7" />
                    </party>
                    Total level: 15
                    ```
                    """,
                ExpectedOutput = """
                    <party>
                      <hero name="Ayla" level="5" />
                      <hero name="Bram" level="3" />
                      <hero name="Cora" level="7" />
                    </party>
                    Total level: 15
                    """,
                MustContain = [".Select(", ".Elements(\"hero\")", ".Sum("],
                MustNotContain = ["Total level: 15"],
                Hint = "The party element's content is party.Select(hero => new XElement(\"hero\", ...)). The total comes from the XML: Elements(\"hero\"), each level attribute cast to int.",
                Solution = """
                    using System.Xml.Linq;

                    List<Hero> party = [new Hero("Ayla", 5), new Hero("Bram", 3), new Hero("Cora", 7)];
                    XElement xml = new XElement("party",
                        party.Select(hero => new XElement("hero",
                            new XAttribute("name", hero.Name),
                            new XAttribute("level", hero.Level))));
                    Console.WriteLine(xml);

                    int total = xml.Elements("hero").Sum(element => (int)element.Attribute("level")!);
                    Console.WriteLine($"Total level: {total}");

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "4.8.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Settings in XML",
                Prompt = """
                    Build an XDocument whose root, settings, holds two elements: textSize, 18, and showHints, false. Save it to settings.xml. Then load the file with XDocument.Load, read both values back with casts, to int and to bool, and print:

                    ```text
                    Text size 18, hints off
                    ```
                    """,
                ExpectedOutput = "Text size 18, hints off",
                MustContain = ["new XDocument(", ".Save(\"settings.xml\")", "XDocument.Load(\"settings.xml\")", "(bool)"],
                MustNotContain = ["WriteLine(\"Text size 18"],
                Hint = "Root can be null, so ?? throw turns it into an XElement. (bool)root.Element(\"showHints\")! reads the text false back as a bool.",
                Solution = """
                    using System.Xml.Linq;

                    XDocument settings = new XDocument(
                        new XElement("settings",
                            new XElement("textSize", 18),
                            new XElement("showHints", false)));
                    settings.Save("settings.xml");

                    XElement root = XDocument.Load("settings.xml").Root ?? throw new FormatException("The settings have no root element.");
                    int textSize = (int)root.Element("textSize")!;
                    bool showHints = (bool)root.Element("showHints")!;
                    string hints = showHints ? "on" : "off";
                    Console.WriteLine($"Text size {textSize}, hints {hints}");
                    """,
            },
            new Exercise
            {
                Id = "4.8.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The rare ones",
                Prompt = """"
                    Parse this item table with XElement.Parse, from a raw string:

                    ```text
                    <items>
                      <item rarity="Common">Rope</item>
                      <item rarity="Rare">Ember Ring</item>
                      <item rarity="Rare">Ashen Crown</item>
                      <item rarity="Uncommon">Ashwood Bow</item>
                    </items>
                    ```

                    With Where, Select and Order, list the names of the rare items, A to Z, and print:

                    ```text
                    Rare: Ashen Crown, Ember Ring
                    ```
                    """",
                ExpectedOutput = "Rare: Ashen Crown, Ember Ring",
                MustContain = ["XElement.Parse(", ".Where(", ".Attribute(\"rarity\")"],
                MustNotContain = ["WriteLine(\"Rare: Ashen"],
                Hint = "Where keeps the items whose rarity attribute's Value is \"Rare\". Select takes each one's Value, its text, and Order sorts the names.",
                Solution = """"
                    using System.Xml.Linq;

                    XElement items = XElement.Parse("""
                        <items>
                          <item rarity="Common">Rope</item>
                          <item rarity="Rare">Ember Ring</item>
                          <item rarity="Rare">Ashen Crown</item>
                          <item rarity="Uncommon">Ashwood Bow</item>
                        </items>
                        """);

                    IEnumerable<string> rare = items.Elements("item")
                        .Where(item => item.Attribute("rarity")?.Value == "Rare")
                        .Select(item => item.Value)
                        .Order();
                    Console.WriteLine($"Rare: {string.Join(", ", rare)}");
                    """",
            },
            new Exercise
            {
                Id = "4.8.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "From XML to JSON",
                Prompt = """"
                    The old item table is XML, and the game now wants JSON. Write this table to items.xml:

                    ```text
                    <items>
                      <item id="I001" price="3">Rope</item>
                      <item id="I002" price="250">Ember Ring</item>
                    </items>
                    ```

                    Load it with XDocument.Load, and turn each item element into a `record Item(string Id, string Name, int Price);` with Select, the name being the element's text. Serialize the list with JsonSerializer into items.json, print that file, and then the count and the total price:

                    ```text
                    [{"Id":"I001","Name":"Rope","Price":3},{"Id":"I002","Name":"Ember Ring","Price":250}]
                    2 items, 253 gold in all
                    ```
                    """",
                ExpectedOutput = """
                    [{"Id":"I001","Name":"Rope","Price":3},{"Id":"I002","Name":"Ember Ring","Price":250}]
                    2 items, 253 gold in all
                    """,
                MustContain = ["XDocument.Load(\"items.xml\")", "JsonSerializer.Serialize(", "File.ReadAllText(\"items.json\")", "record Item(string Id, string Name, int Price)"],
                MustNotContain = ["\"Price\":250", "253 gold"],
                Hint = "Select each element into new Item(element.Attribute(\"id\")?.Value ?? \"\", element.Value, (int)element.Attribute(\"price\")!), and spread the result into a List<Item>.",
                Solution = """"
                    using System.Text.Json;
                    using System.Xml.Linq;

                    string table = """
                        <items>
                          <item id="I001" price="3">Rope</item>
                          <item id="I002" price="250">Ember Ring</item>
                        </items>
                        """;
                    File.WriteAllText("items.xml", table);

                    XElement root = XDocument.Load("items.xml").Root ?? throw new FormatException("The item table has no root element.");
                    List<Item> items =
                    [
                        .. root.Elements("item").Select(element => new Item(
                            element.Attribute("id")?.Value ?? "",
                            element.Value,
                            (int)element.Attribute("price")!)),
                    ];

                    File.WriteAllText("items.json", JsonSerializer.Serialize(items));
                    Console.WriteLine(File.ReadAllText("items.json"));
                    Console.WriteLine($"{items.Count} items, {items.Sum(item => item.Price)} gold in all");

                    record Item(string Id, string Name, int Price);
                    """",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.8.10.d1",
                Prompt = """
                    This program should print Ayla as XML, but it doesn't compile. Sharpen shows:

                    ```text
                    CS0246: The type or namespace name 'XElement' could not be found (are you missing a using directive or an assembly reference?)
                    ```

                    Fix it so it prints:

                    ```text
                    <hero name="Ayla" />
                    ```
                    """,
                BrokenCode = """
                    XElement hero = new XElement("hero", new XAttribute("name", "Ayla"));
                    Console.WriteLine(hero);
                    """,
                ExpectedOutput = """
                    <hero name="Ayla" />
                    """,
                Hint = "XElement isn't in any of the implicit usings. Which namespace is LINQ to XML in?",
                Solution = """
                    using System.Xml.Linq;

                    XElement hero = new XElement("hero", new XAttribute("name", "Ayla"));
                    Console.WriteLine(hero);
                    """,
            },
            new DebugDrill
            {
                Id = "4.8.10.d2",
                Prompt = """
                    Bram's save has no gold attribute, and this program crashes reading it. A hero with no gold attribute has 0 gold. Fix it so it prints:

                    ```text
                    Bram has 0 gold.
                    ```
                    """,
                BrokenCode = """"
                    using System.Xml.Linq;

                    XElement hero = XElement.Parse("""<hero name="Bram" level="3" />""");
                    int gold = (int)hero.Attribute("gold")!;
                    Console.WriteLine($"{hero.Attribute("name")?.Value} has {gold} gold.");
                    """",
                ExpectedOutput = "Bram has 0 gold.",
                Hint = "A cast to int has nothing to give for a missing attribute. A cast to int? gives null, and ?? can turn that into 0.",
                Solution = """"
                    using System.Xml.Linq;

                    XElement hero = XElement.Parse("""<hero name="Bram" level="3" />""");
                    int gold = (int?)hero.Attribute("gold") ?? 0;
                    Console.WriteLine($"{hero.Attribute("name")?.Value} has {gold} gold.");
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is XML?",
                null,
                ["A text format that holds data in nested elements marked with tags", "A binary format for saves", "A newer version of JSON", "A C# keyword for files"],
                0,
                "Elements with start and end tags, nested inside one root, with attributes in the start tags. It's older than JSON, and still everywhere."),
            new QuizQuestion(
                "What does hero.Element(\"name\") give back when hero has no name element?",
                null,
                ["null", "An empty element", "The text \"name\"", "It throws an XmlException"],
                0,
                "Element, and Attribute, give back null for something that isn't there. Check it, or use ?. and ??."),
            new QuizQuestion(
                "How do you read an attribute's value as an int?",
                null,
                ["Cast the attribute: (int)hero.Attribute(\"level\")!", "int.Parse(hero.Attribute(\"level\"))", "hero.Attribute(\"level\").Int", "hero.GetInt(\"level\")"],
                0,
                "XAttribute and XElement have casts to int, bool and the other value types. Casting to int? gives null for a missing one."),
            new QuizQuestion(
                "Which is a valid XML element?",
                null,
                ["<item count=\"2\">Torch</item>", "<item count=2>Torch</item>", "<item>Torch</Item>", "<item>Torch"],
                0,
                "Attribute values need quotes, an end tag must match its start tag exactly, capitals included, and every element must be closed."),
            new QuizQuestion(
                "How do you make an element for every item in a list?",
                null,
                ["Hand the element a sequence from Select: new XElement(\"bag\", bag.Select(item => new XElement(\"item\", item)))", "Call new XElement once with the whole list as its text", "XML can't hold lists", "Join the items with commas into one element"],
                0,
                "An element's content can be a whole sequence of elements. A list in XML is just repeated elements."),
        ],
        RecapCards =
        [
            new RecapCard("4.8.10.c1", "What is XML?", "A text format that holds data in nested elements marked with tags, such as <hero level=\"5\">Aria</hero>, with attributes in the start tags."),
            new RecapCard("4.8.10.c2", "Which types does LINQ to XML give you?", "XElement for an element, XAttribute for an attribute and XDocument for a whole document, from System.Xml.Linq."),
            new RecapCard("4.8.10.c3", "How do you find things in an XElement?", "Element(name) for the first element with that name, Elements(name) for all of them, and Attribute(name), each giving back null when there's none."),
            new RecapCard("4.8.10.c4", "How do you read and write an XML file?", "XDocument.Load(path) reads one, and document.Save(path) writes one. Root is its root element."),
        ],
    };

    private static LessonContent CsvRowsOfValues() => new()
    {
        LessonId = "4.8.11",
        Concept = """
            Some data is a table: rows of the same few values, such as every item in the game with its rarity and price, or every fight with its rounds and damage. JSON can hold a table, but there's a format made for one: **CSV**, comma-separated values, a text format where each line is a row and commas split it into columns, as spreadsheets save. The comma is the **delimiter**: a character that marks where one value ends and the next begins, such as the comma in CSV.

            ```text
            id,name,rarity,price
            I001,Rope,Common,3
            I002,Ember Ring,Rare,250
            I003,Ashwood Bow,Uncommon,40
            ```

            The first line is the header, with the columns' names. Each line after it is one row, with its values in the same order.

            **Why you'd want it.** Every spreadsheet opens CSV, and saves it. Balancing a game means looking at numbers in bulk: export the gold ledger or a fight log as CSV, and a spreadsheet can sort it, total it and chart it. Keep the item table in a spreadsheet, save it as CSV, and the game can load it.

            Think of a ledger ruled into columns. Every line is one entry, and each column always holds the same kind of thing: the day, then what happened, then how much gold.

            **The smallest program:**

            ```
            string[] lines = ["name,price", "Rope,3", "Ember Ring,250"];
            File.WriteAllLines("items.csv", lines);

            foreach (string line in File.ReadAllLines("items.csv").Skip(1))
            {
                string[] fields = line.Split(',');
                string name = fields[0];
                int price = int.Parse(fields[1]);
                Console.WriteLine($"{name}: {price} gold");
            }
            ```

            ```text
            Rope: 3 gold
            Ember Ring: 250 gold
            ```

            **Piece by piece:**

            - A CSV file is lines of text, so WriteAllLines and ReadAllLines (lesson 4.7.3) do the file work.
            - `Skip(1)` (lesson 3.8.8) leaves out the header.
            - `Split(',')` (lesson 1.9.5) cuts a row into its fields, and numbers are parsed from text, as in every text file. Writing a row is the reverse: `string.Join(",", ...)` puts the commas between its values.

            **A comma inside a value.** A name like `Lantern, Old` would split into two fields. CSV's answer is quotes: write the field as `"Lantern, Old"`, and a comma inside the quotes doesn't split it. A double quote inside a quoted field is written twice: `"The ""Grey"" Cloak"`. Split knows nothing about quotes, so a row that has them needs a small reader of its own, which walks along the line one character at a time:

            ```
            List<string> ReadRow(string line)
            {
                List<string> fields = [];
                StringBuilder field = new StringBuilder();
                bool inQuotes = false;
                for (int i = 0; i < line.Length; i++)
                {
                    char c = line[i];
                    if (inQuotes && c == '"' && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else if (c == '"')
                    {
                        inQuotes = !inQuotes;
                    }
                    else if (c == ',' && !inQuotes)
                    {
                        fields.Add(field.ToString());
                        field.Clear();
                    }
                    else
                    {
                        field.Append(c);
                    }
                }

                fields.Add(field.ToString());
                return fields;
            }
            ```

            - field is a StringBuilder (lesson 1.9.12), from System.Text, holding the field so far. Clear empties it for the next one.
            - inQuotes says whether the reader is inside a quoted field. A quote turns it on, and the next quote turns it off.
            - Two quotes in a row inside a quoted field are one quote in the value, so the reader keeps one and skips the other with `i++`.
            - A comma ends a field only outside quotes.
            - The last field has no comma after it, so it's added once the loop ends.

            **Writing.** The mirror image: put quotes round a field that holds a comma or a quote, and double the quotes inside it.

            ```
            string Field(string value) =>
                value.Contains(',') || value.Contains('"') ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;
            ```

            **The rules:**

            1. One row per line, the delimiter between fields, and a header first.
            2. Every row has the same columns, in the same order.
            3. Quote a field that holds the delimiter or a quote, and double the quotes inside it.
            4. Split only rows that can't hold quotes; read the rest with a reader that tracks them.
            5. Write numbers in the invariant culture (lesson 1.11.10), so a decimal point is always a dot.

            **Common mistakes:**

            - Forgetting the header: int.Parse meets "price", and throws a FormatException.
            - Splitting a row with a quoted comma in it, so every field after it is one place out.
            - A line break inside a value. Quoted CSV allows it, but ReadAllLines would cut the row in two, so keep line breaks out of values.
            - Writing values with Join and no quoting, so whoever reads the file can't tell a comma in a name from a delimiter.
            """,
        UnderTheHood = """
            **A habit, then a standard.** CSV was in use long before anyone wrote it down. In 2005 a memo called RFC 4180 described the common form: commas between fields, quotes round the fields that need them, and doubled quotes inside. Many files still differ. Where the comma is the decimal point, as in much of Europe, spreadsheets often use semicolons instead. A file with tabs as its delimiter is often called TSV. Whoever reads a CSV file has to know which delimiter it uses.

            **Why not a library?** Real projects often use a CSV library from NuGet, which handles every corner, such as line breaks inside quoted fields. Writing the reader yourself shows what such a library does, and for files your own game writes, this is all you need.

            **Columns by name.** Reading fields by position breaks the day someone adds a column to the spreadsheet. Read the header first, and find each column's index by its name with Array.IndexOf (lesson 1.8.8). Then a new column, or a column moved, breaks nothing.

            **Numbers and cultures.** On a device set to a language that writes 2,5 for two and a half, `2.5.ToString()` gives "2,5", which splits into two fields. ToString with CultureInfo.InvariantCulture, and parsing with it too, makes the file the same on every device.
            """,
        Examples =
        [
            new WorkedExample(
                "Reading a table",
                """
                string[] lines = ["name,price", "Rope,3", "Ember Ring,250"];
                File.WriteAllLines("items.csv", lines);

                foreach (string line in File.ReadAllLines("items.csv").Skip(1))
                {
                    string[] fields = line.Split(',');
                    string name = fields[0];
                    int price = int.Parse(fields[1]);
                    Console.WriteLine($"{name}: {price} gold");
                }
                """,
                """
                This prints:

                ```text
                Rope: 3 gold
                Ember Ring: 250 gold
                ```

                The program from the Concept. The file has three lines; Skip(1) leaves the header behind, and each row splits into two fields, the name and the price.

                **Try this:** take out the Skip(1). The first row is the header, and int.Parse("price") throws a FormatException.
                """),
            new WorkedExample(
                "Exporting the gold ledger",
                """
                List<Entry> ledger =
                [
                    new Entry(1, "Quest reward", 40),
                    new Entry(1, "Night at the inn", -1),
                    new Entry(2, "Wolf pelts sold", 12),
                ];

                List<string> lines = ["day,what,gold", .. ledger.Select(entry => string.Join(",", entry.Day, entry.What, entry.Gold))];
                File.WriteAllLines("ledger.csv", lines);

                foreach (string line in File.ReadAllLines("ledger.csv"))
                {
                    Console.WriteLine(line);
                }

                int total = File.ReadAllLines("ledger.csv").Skip(1).Sum(line => int.Parse(line.Split(',')[2]));
                Console.WriteLine($"Gold earned: {total}");

                record Entry(int Day, string What, int Gold);
                """,
                """
                This prints:

                ```text
                day,what,gold
                1,Quest reward,40
                1,Night at the inn,-1
                2,Wolf pelts sold,12
                Gold earned: 51
                ```

                Each record becomes a row: string.Join puts a comma between its values, and the header goes first, with the rows spread in after it (lesson 1.15.1). Opened in a spreadsheet, this is a table of three rows and three columns, ready to sort and total.

                The last part reads the file back, skips the header, and adds up the third column.

                **Try this:** change an entry's text to `Bread, cheese`. The row gains a column, and the total reads the wrong field. That's the next example's job.
                """),
            new WorkedExample(
                "A comma inside a field",
                """
                using System.Text;

                string line = "I004,\"Lantern, Old\",12";
                Console.WriteLine($"Split gives {line.Split(',').Length} fields.");

                List<string> fields = ReadRow(line);
                Console.WriteLine($"ReadRow gives {fields.Count} fields: {string.Join(" | ", fields)}");

                List<string> ReadRow(string row)
                {
                    List<string> values = [];
                    StringBuilder field = new StringBuilder();
                    bool inQuotes = false;
                    for (int i = 0; i < row.Length; i++)
                    {
                        char c = row[i];
                        if (inQuotes && c == '"' && i + 1 < row.Length && row[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else if (c == '"')
                        {
                            inQuotes = !inQuotes;
                        }
                        else if (c == ',' && !inQuotes)
                        {
                            values.Add(field.ToString());
                            field.Clear();
                        }
                        else
                        {
                            field.Append(c);
                        }
                    }

                    values.Add(field.ToString());
                    return values;
                }
                """,
                """
                This prints:

                ```text
                Split gives 4 fields.
                ReadRow gives 3 fields: I004 | Lantern, Old | 12
                ```

                Split cuts at every comma, including the one inside the quotes. ReadRow walks along the row: the first quote turns inQuotes on, so the comma after Lantern goes into the field, and the second quote turns it off again. The quotes themselves never reach the value.

                **Try this:** feed it `I005,"The ""Grey"" Cloak",30`, written in C# as `"I005,\"The \"\"Grey\"\" Cloak\",30"`. The doubled quotes come back as single ones.
                """),
            new WorkedExample(
                "Writing fields that need quotes",
                """
                string[] names = ["Rope", "Lantern, Old", "The \"Grey\" Cloak"];
                foreach (string name in names)
                {
                    Console.WriteLine(Field(name));
                }

                string Field(string value) =>
                    value.Contains(',') || value.Contains('"') ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;
                """,
                """
                This prints:

                ```text
                Rope
                "Lantern, Old"
                "The ""Grey"" Cloak"
                ```

                A plain value goes out as it is. A value with a comma or a quote in it gets quotes round it, and every quote inside is doubled first, so the reader can tell a quote in the value from the quote that ends the field.

                **Try this:** pass every field of a row through Field before joining them. Then any text at all can go into the file and come back unchanged.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Rope,3,Common".Split(',')[2]);
                """,
                "What does this print?",
                ["Common", "3", "Rope", "Nothing: index 2 is outside the array"],
                0,
                "Split gives three fields, at indexes 0, 1 and 2. Index 2 is the third: Common."),
            new PredictQuestion(
                """
                Console.WriteLine("\"Bram, the Bold\",3".Split(',').Length);
                """,
                "What does this print?",
                ["3", "2", "1", "4"],
                0,
                "Split knows nothing about quotes. It cuts at both commas, the one inside the quotes too, so there are three pieces, not the two the CSV means."),
            new PredictQuestion(
                """
                Console.WriteLine(Field("Ember Ring"));
                Console.WriteLine(Field("Bram, the Bold"));

                string Field(string value) =>
                    value.Contains(',') || value.Contains('"') ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;
                """,
                "What does the second line print?",
                ["\"Bram, the Bold\"", "Bram, the Bold", "\"\"Bram, the Bold\"\"", "Bram the Bold"],
                0,
                "It holds a comma, so it gets quotes round it. It has no quotes inside to double. The first line, Ember Ring, has neither, and goes out as it is."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.8.11.e1",
                Tier = ExerciseTier.Core,
                Title = "A table of monsters",
                Prompt = """
                    Write `record Monster(string Name, int Health);` and a list holding the Marsh Wolf, 60 health, and the Barrow Rat, 18. Write a CSV file, monsters.csv, with the header `name,health` and a row for each monster, built with string.Join. Then print the file, line by line:

                    ```text
                    name,health
                    Marsh Wolf,60
                    Barrow Rat,18
                    ```
                    """,
                ExpectedOutput = """
                    name,health
                    Marsh Wolf,60
                    Barrow Rat,18
                    """,
                MustContain = ["File.WriteAllLines(\"monsters.csv\"", "File.ReadAllLines(\"monsters.csv\")", "string.Join(\",\""],
                MustNotContain = ["\"Marsh Wolf,60\""],
                Hint = "A list of lines: the header first, then each monster spread in through Select, joined with a comma.",
                Solution = """
                    List<Monster> monsters = [new Monster("Marsh Wolf", 60), new Monster("Barrow Rat", 18)];
                    List<string> lines = ["name,health", .. monsters.Select(monster => string.Join(",", monster.Name, monster.Health))];
                    File.WriteAllLines("monsters.csv", lines);

                    foreach (string line in File.ReadAllLines("monsters.csv"))
                    {
                        Console.WriteLine(line);
                    }

                    record Monster(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "4.8.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Adding up the prices",
                Prompt = """
                    Write these lines to items.csv:

                    ```text
                    name,price
                    Rope,3
                    Ember Ring,250
                    Torch,40
                    ```

                    Then read the file back, skip the header, split each row, and count the items and add up their prices:

                    ```text
                    3 items, 293 gold in all
                    ```
                    """,
                ExpectedOutput = "3 items, 293 gold in all",
                MustContain = ["File.ReadAllLines(\"items.csv\")", ".Skip(1)", ".Split(',')"],
                MustNotContain = ["293"],
                Hint = "Keep a count and a total. For each row after the header, fields[1] is the price, still as text.",
                Solution = """
                    string[] rows = ["name,price", "Rope,3", "Ember Ring,250", "Torch,40"];
                    File.WriteAllLines("items.csv", rows);

                    int count = 0;
                    int total = 0;
                    foreach (string line in File.ReadAllLines("items.csv").Skip(1))
                    {
                        string[] fields = line.Split(',');
                        count++;
                        total += int.Parse(fields[1]);
                    }

                    Console.WriteLine($"{count} items, {total} gold in all");
                    """,
            },
            new Exercise
            {
                Id = "4.8.11.e3",
                Tier = ExerciseTier.Core,
                Title = "The party for a spreadsheet",
                Prompt = """
                    Write `record Hero(string Name, string HeroClass, int Level);` and a party of Ayla, a level 5 Ranger, and Bram, a level 3 Guardian. Export it to party.csv with the header `name,class,level`, and print the file line by line:

                    ```text
                    name,class,level
                    Ayla,Ranger,5
                    Bram,Guardian,3
                    ```
                    """,
                ExpectedOutput = """
                    name,class,level
                    Ayla,Ranger,5
                    Bram,Guardian,3
                    """,
                MustContain = ["File.WriteAllLines(\"party.csv\"", "File.ReadAllLines(\"party.csv\")", "string.Join("],
                MustNotContain = ["\"Ayla,Ranger"],
                Hint = "The same shape as the monsters: a header, then one row per hero from Select and string.Join.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", "Ranger", 5), new Hero("Bram", "Guardian", 3)];
                    List<string> lines = ["name,class,level", .. party.Select(hero => string.Join(",", hero.Name, hero.HeroClass, hero.Level))];
                    File.WriteAllLines("party.csv", lines);

                    foreach (string line in File.ReadAllLines("party.csv"))
                    {
                        Console.WriteLine(line);
                    }

                    record Hero(string Name, string HeroClass, int Level);
                    """,
            },
            new Exercise
            {
                Id = "4.8.11.e4",
                Tier = ExerciseTier.Core,
                Title = "The header isn't gold",
                Prompt = """
                    This program adds up the gold in the ledger, but crashes with a FormatException. Fix it so it prints:

                    ```text
                    Gold earned: 51
                    ```
                    """,
                StarterCode = """
                    string[] rows = ["day,what,gold", "1,Quest reward,40", "1,Night at the inn,-1", "2,Wolf pelts sold,12"];
                    File.WriteAllLines("ledger.csv", rows);

                    int total = 0;
                    foreach (string line in File.ReadAllLines("ledger.csv"))
                    {
                        total += int.Parse(line.Split(',')[2]);
                    }

                    Console.WriteLine($"Gold earned: {total}");
                    """,
                ExpectedOutput = "Gold earned: 51",
                MustContain = [".Skip(1)"],
                Hint = "What is the third field of the very first line in the file?",
                Solution = """
                    string[] rows = ["day,what,gold", "1,Quest reward,40", "1,Night at the inn,-1", "2,Wolf pelts sold,12"];
                    File.WriteAllLines("ledger.csv", rows);

                    int total = 0;
                    foreach (string line in File.ReadAllLines("ledger.csv").Skip(1))
                    {
                        total += int.Parse(line.Split(',')[2]);
                    }

                    Console.WriteLine($"Gold earned: {total}");
                    """,
            },
            new Exercise
            {
                Id = "4.8.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: fields that need quotes",
                Prompt = """
                    Without looking back, write `string Field(string value)`, which puts quotes round a value that holds a comma or a double quote, doubling the quotes inside it, and leaves any other value as it is. With `record Item(string Name, int Price);`, export Rope at 3, `Lantern, Old` at 12 and `The "Grey" Cloak` at 30 to items.csv, with the header `name,price`, passing each name through Field. Print the file line by line:

                    ```text
                    name,price
                    Rope,3
                    "Lantern, Old",12
                    "The ""Grey"" Cloak",30
                    ```
                    """,
                ExpectedOutput = """
                    name,price
                    Rope,3
                    "Lantern, Old",12
                    "The ""Grey"" Cloak",30
                    """,
                MustContain = ["string Field(string value)", ".Replace(\"\\\"\", \"\\\"\\\"\")", "File.ReadAllLines(\"items.csv\")"],
                MustNotContain = ["\"\\\"Lantern"],
                Hint = "value.Contains(',') || value.Contains('\"') decides. When it's true: a quote, the value with each \" replaced by \"\", and a quote.",
                Solution = """
                    List<Item> items = [new Item("Rope", 3), new Item("Lantern, Old", 12), new Item("The \"Grey\" Cloak", 30)];
                    List<string> lines = ["name,price", .. items.Select(item => $"{Field(item.Name)},{item.Price}")];
                    File.WriteAllLines("items.csv", lines);

                    foreach (string line in File.ReadAllLines("items.csv"))
                    {
                        Console.WriteLine(line);
                    }

                    string Field(string value) =>
                        value.Contains(',') || value.Contains('"') ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "4.8.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Reading quoted rows",
                Prompt = """
                    Write `List<string> ReadRow(string line)`, the reader that walks a row a character at a time, tracking whether it's inside quotes, as in the Concept. Use it on these two rows:

                    ```text
                    I004,"Lantern, Old",12
                    I005,"The ""Grey"" Cloak",30
                    ```

                    and print each row's fields with ` | ` between them:

                    ```text
                    I004 | Lantern, Old | 12
                    I005 | The "Grey" Cloak | 30
                    ```
                    """,
                ExpectedOutput = """
                    I004 | Lantern, Old | 12
                    I005 | The "Grey" Cloak | 30
                    """,
                MustContain = ["List<string> ReadRow(string line)", "inQuotes"],
                MustNotContain = [".Split(", "WriteLine(\"I004"],
                Hint = "In C#, the second row is \"I005,\\\"The \\\"\\\"Grey\\\"\\\" Cloak\\\",30\". The reader needs using System.Text; for its StringBuilder.",
                Solution = """
                    using System.Text;

                    string[] rows = ["I004,\"Lantern, Old\",12", "I005,\"The \"\"Grey\"\" Cloak\",30"];
                    foreach (string row in rows)
                    {
                        Console.WriteLine(string.Join(" | ", ReadRow(row)));
                    }

                    List<string> ReadRow(string line)
                    {
                        List<string> fields = [];
                        StringBuilder field = new StringBuilder();
                        bool inQuotes = false;
                        for (int i = 0; i < line.Length; i++)
                        {
                            char c = line[i];
                            if (inQuotes && c == '"' && i + 1 < line.Length && line[i + 1] == '"')
                            {
                                field.Append('"');
                                i++;
                            }
                            else if (c == '"')
                            {
                                inQuotes = !inQuotes;
                            }
                            else if (c == ',' && !inQuotes)
                            {
                                fields.Add(field.ToString());
                                field.Clear();
                            }
                            else
                            {
                                field.Append(c);
                            }
                        }

                        fields.Add(field.ToString());
                        return fields;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Columns by name",
                Prompt = """
                    A designer moved the columns round in the item table, and may again. Write these lines to items.csv:

                    ```text
                    price,name,rarity
                    3,Rope,Common
                    250,Ember Ring,Rare
                    ```

                    Read the file, and find the name and price columns by looking their names up in the header with Array.IndexOf (lesson 1.8.8), not by position. Print each item:

                    ```text
                    Rope: 3 gold
                    Ember Ring: 250 gold
                    ```
                    """,
                ExpectedOutput = """
                    Rope: 3 gold
                    Ember Ring: 250 gold
                    """,
                MustContain = ["Array.IndexOf(header, \"name\")", "Array.IndexOf(header, \"price\")"],
                MustNotContain = ["fields[0]", "fields[1]"],
                Hint = "Split the first line into header, and keep each column's index in a variable. Every row after it uses fields[nameColumn] and fields[priceColumn].",
                Solution = """
                    string[] rows = ["price,name,rarity", "3,Rope,Common", "250,Ember Ring,Rare"];
                    File.WriteAllLines("items.csv", rows);

                    string[] lines = File.ReadAllLines("items.csv");
                    string[] header = lines[0].Split(',');
                    int nameColumn = Array.IndexOf(header, "name");
                    int priceColumn = Array.IndexOf(header, "price");

                    foreach (string line in lines.Skip(1))
                    {
                        string[] fields = line.Split(',');
                        Console.WriteLine($"{fields[nameColumn]}: {fields[priceColumn]} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.8.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The item table, there and back",
                Prompt = """
                    Write `record Item(string Name, string Rarity, int Price);`, Field and ReadRow from this lesson, and two methods: `string ToRow(Item item)`, which joins the item's fields with Field for the strings, and `Item FromRow(string line)`, which reads a row with ReadRow.

                    Export Rope (Common, 3), `Lantern, Old` (Uncommon, 12) and `The "Grey" Cloak` (Rare, 30) to items.csv, with the header `name,rarity,price`. Load the rows back with FromRow, check the round trip by comparing each loaded item with the one you saved, using Zip (lesson 3.9.6) and All, and print the result, then the items, dearest first:

                    ```text
                    Round trip: True
                    The "Grey" Cloak (Rare): 30 gold
                    Lantern, Old (Uncommon): 12 gold
                    Rope (Common): 3 gold
                    ```
                    """,
                ExpectedOutput = """
                    Round trip: True
                    The "Grey" Cloak (Rare): 30 gold
                    Lantern, Old (Uncommon): 12 gold
                    Rope (Common): 3 gold
                    """,
                MustContain = ["string ToRow(Item item)", "Item FromRow(string line)", "List<string> ReadRow(string line)", ".Zip(", ".All("],
                MustNotContain = ["Round trip: True", ".Split("],
                Hint = "Items are records of plain values, so == compares them. loaded.Zip(items) pairs each loaded item with the saved one, and All checks pair.First == pair.Second for every pair.",
                Solution = """
                    using System.Text;

                    List<Item> items =
                    [
                        new Item("Rope", "Common", 3),
                        new Item("Lantern, Old", "Uncommon", 12),
                        new Item("The \"Grey\" Cloak", "Rare", 30),
                    ];

                    List<string> lines = ["name,rarity,price", .. items.Select(ToRow)];
                    File.WriteAllLines("items.csv", lines);

                    List<Item> loaded = [.. File.ReadAllLines("items.csv").Skip(1).Select(FromRow)];
                    bool same = loaded.Count == items.Count && loaded.Zip(items).All(pair => pair.First == pair.Second);
                    Console.WriteLine($"Round trip: {same}");

                    foreach (Item item in loaded.OrderByDescending(entry => entry.Price))
                    {
                        Console.WriteLine($"{item.Name} ({item.Rarity}): {item.Price} gold");
                    }

                    string ToRow(Item item) => string.Join(",", Field(item.Name), Field(item.Rarity), item.Price);

                    Item FromRow(string line)
                    {
                        List<string> fields = ReadRow(line);
                        return new Item(fields[0], fields[1], int.Parse(fields[2]));
                    }

                    string Field(string value) =>
                        value.Contains(',') || value.Contains('"') ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;

                    List<string> ReadRow(string line)
                    {
                        List<string> fields = [];
                        StringBuilder field = new StringBuilder();
                        bool inQuotes = false;
                        for (int i = 0; i < line.Length; i++)
                        {
                            char c = line[i];
                            if (inQuotes && c == '"' && i + 1 < line.Length && line[i + 1] == '"')
                            {
                                field.Append('"');
                                i++;
                            }
                            else if (c == '"')
                            {
                                inQuotes = !inQuotes;
                            }
                            else if (c == ',' && !inQuotes)
                            {
                                fields.Add(field.ToString());
                                field.Clear();
                            }
                            else
                            {
                                field.Append(c);
                            }
                        }

                        fields.Add(field.ToString());
                        return fields;
                    }

                    record Item(string Name, string Rarity, int Price);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.8.11.d1",
                Prompt = """
                    This reader should keep the comma inside the quotes, but it prints `I004 | Lantern |  Old | 12`. Fix ReadRow so it prints:

                    ```text
                    I004 | Lantern, Old | 12
                    ```
                    """,
                BrokenCode = """
                    using System.Text;

                    Console.WriteLine(string.Join(" | ", ReadRow("I004,\"Lantern, Old\",12")));

                    List<string> ReadRow(string line)
                    {
                        List<string> fields = [];
                        StringBuilder field = new StringBuilder();
                        bool inQuotes = false;
                        for (int i = 0; i < line.Length; i++)
                        {
                            char c = line[i];
                            if (inQuotes && c == '"' && i + 1 < line.Length && line[i + 1] == '"')
                            {
                                field.Append('"');
                                i++;
                            }
                            else if (c == '"')
                            {
                                inQuotes = !inQuotes;
                            }
                            else if (c == ',')
                            {
                                fields.Add(field.ToString());
                                field.Clear();
                            }
                            else
                            {
                                field.Append(c);
                            }
                        }

                        fields.Add(field.ToString());
                        return fields;
                    }
                    """,
                ExpectedOutput = "I004 | Lantern, Old | 12",
                Hint = "The reader knows whether it's inside quotes. Does the comma check ask?",
                Solution = """
                    using System.Text;

                    Console.WriteLine(string.Join(" | ", ReadRow("I004,\"Lantern, Old\",12")));

                    List<string> ReadRow(string line)
                    {
                        List<string> fields = [];
                        StringBuilder field = new StringBuilder();
                        bool inQuotes = false;
                        for (int i = 0; i < line.Length; i++)
                        {
                            char c = line[i];
                            if (inQuotes && c == '"' && i + 1 < line.Length && line[i + 1] == '"')
                            {
                                field.Append('"');
                                i++;
                            }
                            else if (c == '"')
                            {
                                inQuotes = !inQuotes;
                            }
                            else if (c == ',' && !inQuotes)
                            {
                                fields.Add(field.ToString());
                                field.Clear();
                            }
                            else
                            {
                                field.Append(c);
                            }
                        }

                        fields.Add(field.ToString());
                        return fields;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.8.11.d2",
                Prompt = """
                    This program writes a cloak's name into a row and reads it back, but the quotes in the name are lost: it prints `The Grey Cloak costs 30 gold.` Fix Field, so it prints:

                    ```text
                    The "Grey" Cloak costs 30 gold.
                    ```
                    """,
                BrokenCode = """
                    using System.Text;

                    string name = "The \"Grey\" Cloak";
                    List<string> fields = ReadRow($"{Field(name)},30");
                    Console.WriteLine($"{fields[0]} costs {fields[1]} gold.");

                    string Field(string value) =>
                        value.Contains(',') || value.Contains('"') ? "\"" + value + "\"" : value;

                    List<string> ReadRow(string line)
                    {
                        List<string> values = [];
                        StringBuilder field = new StringBuilder();
                        bool inQuotes = false;
                        for (int i = 0; i < line.Length; i++)
                        {
                            char c = line[i];
                            if (inQuotes && c == '"' && i + 1 < line.Length && line[i + 1] == '"')
                            {
                                field.Append('"');
                                i++;
                            }
                            else if (c == '"')
                            {
                                inQuotes = !inQuotes;
                            }
                            else if (c == ',' && !inQuotes)
                            {
                                values.Add(field.ToString());
                                field.Clear();
                            }
                            else
                            {
                                field.Append(c);
                            }
                        }

                        values.Add(field.ToString());
                        return values;
                    }
                    """,
                ExpectedOutput = "The \"Grey\" Cloak costs 30 gold.",
                Hint = "Write out the row Field makes, and walk it as ReadRow would. To ReadRow, what does the quote before Grey mean?",
                Solution = """
                    using System.Text;

                    string name = "The \"Grey\" Cloak";
                    List<string> fields = ReadRow($"{Field(name)},30");
                    Console.WriteLine($"{fields[0]} costs {fields[1]} gold.");

                    string Field(string value) =>
                        value.Contains(',') || value.Contains('"') ? "\"" + value.Replace("\"", "\"\"") + "\"" : value;

                    List<string> ReadRow(string line)
                    {
                        List<string> values = [];
                        StringBuilder field = new StringBuilder();
                        bool inQuotes = false;
                        for (int i = 0; i < line.Length; i++)
                        {
                            char c = line[i];
                            if (inQuotes && c == '"' && i + 1 < line.Length && line[i + 1] == '"')
                            {
                                field.Append('"');
                                i++;
                            }
                            else if (c == '"')
                            {
                                inQuotes = !inQuotes;
                            }
                            else if (c == ',' && !inQuotes)
                            {
                                values.Add(field.ToString());
                                field.Clear();
                            }
                            else
                            {
                                field.Append(c);
                            }
                        }

                        values.Add(field.ToString());
                        return values;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is CSV?",
                null,
                ["Comma-separated values: each line is a row, and commas split it into columns", "A format of nested elements with tags", "A binary format for spreadsheets", "A C# class for tables"],
                0,
                "Spreadsheets open and save it, which makes it the easy way to share tables of numbers."),
            new QuizQuestion(
                "What is a delimiter?",
                null,
                ["A character that marks where one value ends and the next begins, such as the comma in CSV", "The first line of a CSV file", "A quote round a field", "The last value in a row"],
                0,
                "CSV's is the comma. Other files use semicolons or tabs, so a reader must know which one a file uses."),
            new QuizQuestion(
                "How is a field holding a comma written in CSV?",
                null,
                ["In double quotes: \"Lantern, Old\"", "With a backslash before the comma", "With the comma doubled", "It can't be: CSV values can't hold commas"],
                0,
                "Inside quotes, a comma doesn't split the field. A quote inside a quoted field is written twice."),
            new QuizQuestion(
                "Why read columns by their names in the header, with Array.IndexOf?",
                null,
                ["So a new or moved column doesn't break the reading", "Because Split can't give back numbers", "It's faster than reading by position", "CSV files have no fixed order of rows"],
                0,
                "Reading by position assumes the columns never change. Finding each column's index in the header works however they're arranged."),
            new QuizQuestion(
                "Why can't Split read a row like I004,\"Lantern, Old\",12 correctly?",
                null,
                ["Split cuts at every comma, including the one inside the quotes", "Split can't handle numbers", "Split throws on quotes", "Split only works on the header"],
                0,
                "Split knows nothing about quotes. A reader that tracks whether it's inside quotes is needed for rows like this."),
        ],
        RecapCards =
        [
            new RecapCard("4.8.11.c1", "What is CSV?", "Comma-separated values: a text format where each line is a row and commas split it into columns, usually with a header first."),
            new RecapCard("4.8.11.c2", "What is a delimiter?", "A character that marks where one value ends and the next begins, such as the comma in CSV."),
            new RecapCard("4.8.11.c3", "How does CSV hold a comma or a quote inside a value?", "The field goes in double quotes, and each quote inside it is doubled: \"The \"\"Grey\"\" Cloak\"."),
            new RecapCard("4.8.11.c4", "How do you read a row that can hold quoted fields?", "With a reader that walks it a character at a time, tracking whether it's inside quotes, and splitting only at commas outside them."),
        ],
    };

    private static LessonContent ProjectSavingTheGame() => new()
    {
        LessonId = "4.8.12",
        Concept = """
            **What you'll build:** Emberfall's save system. A save holds the hero, her bag and her quest log, as JSON a person can read, stamped with a version number. Saves live in slots in a saves folder, and every save is written safely, with the one before it kept as a backup. Loading never crashes on a file: an empty slot says so, a damaged save comes back from its backup, and a save from last year's version of the game is upgraded before it's loaded. A Load screen lists every slot with its hero, and tests prove all of it.

            **A sample run.** The finished program saves Ayla twice, puts last year's save for Bram in slot 2, shows the Load screen, and loads three slots. Then it damages Ayla's save, and loads it again:

            ```text
            Load screen:
              slot1: Ayla, level 5
              slot2: Bram, level 3
            Ayla, level 5, 95 gold, 2 quests
            Bram, level 3, 40 gold, 0 quests
            That slot is empty.
            From the backup: Ayla, level 5, 120 gold, 2 quests
            ```

            Test it, and the report says:

            ```text
            Passed: SaveTests.A_save_comes_back_as_it_went_out
            Passed: SaveTests.Quests_keep_their_kind
            Passed: SaveTests.An_empty_slot_says_so
            Passed: SaveTests.Saving_again_keeps_the_old_save_as_a_backup
            Passed: SaveTests.A_damaged_save_is_recovered_from_its_backup
            Passed: SaveTests.A_damaged_save_with_no_backup_is_unreadable
            Passed: SaveTests.A_version_1_save_is_upgraded
            Passed: SaveTests.The_load_screen_lists_every_slot_in_order
            ```

            **A save, as JSON:**

            ```text
            {
              "version": 2,
              "hero": {
                "name": "Ayla",
                "class": "ranger",
                "level": 5,
                "gold": 120
              },
              "bag": [
                "rope",
                "torch"
              ],
              "quests": [
                {
                  "state": "active",
                  "id": "Z01-Q003",
                  "step": 2
                },
                {
                  "state": "done",
                  "id": "Z01-Q001",
                  "reward": 40
                }
              ]
            }
            ```

            **What it keeps on the disk:**

            ```text
            saves/slot1.json        a save: indented JSON, with camelCase names
            saves/slot1.bak         the save before it, kept by the last save
            saves/slot1.json.tmp    a new save while it's written, gone once it's swapped in
            ```

            **The parts:**

            - `SaveFormat`, a static class that owns the format: the version number, the one options object, ToJson and FromJson (lessons 4.8.3 and 4.8.4).
            - The records: Hero, whose class is saved by name; SaveGame; and Quest's two cases, saved with a discriminator (lessons 4.8.6 and 4.8.7).
            - `SaveSlots`, a sealed class that owns the saves folder, and builds every path in one place.
            - Save: write, then swap, keeping a backup (lesson 4.7.10).
            - Load: a result for each way loading can go (lesson 2.18.4), falling back to the backup.
            - Upgrade: last year's saves, migrated with JsonNode before they're loaded (lesson 4.8.9).
            - Summaries: the Load screen, read with JsonDocument.
            - `SaveTests`, each in a fresh folder (lesson 4.6.7).

            **The plan:**

            1. The save as JSON.
            2. Quests in the save.
            3. Slots in a folder.
            4. Saving safely.
            5. Loading calmly.
            6. Last year's saves.
            7. The Load screen.
            8. Tests, each in a fresh folder.

            Each step starts from your code for the step before, and the comment `// Saving the game` stays at the top. In steps 1 to 7 the top-level statements show off the newest part, so they change each time, while the classes and records grow. In step 8 the file gets tests, so the checks run them, as the Test button does, and the Run button still runs the program. Every check starts in a fresh, empty folder.
            """,
        UnderTheHood = """
            **A version from the very first save.** A save format is a promise to every save already written. The version number is how a game keeps it: each save says which format it's in, and the loader upgrades old ones before it reads them. A game that only adds the number later can never tell its first saves apart.

            **One place for the format, one for the files.** SaveFormat knows what a save looks like; SaveSlots knows where saves live and how to write them safely. Each has one job (lesson 2.19.1), so a change to the format never touches the file code, and each can be tested on its own.

            **Never trust a file.** Anything that comes from the disk can be missing, cut short, damaged or old, and each of those has a planned answer: a result the game can show, not an exception that reaches the player. A bug in the game's own code is still an exception, and still crashes, so it gets found.

            **The round trip first.** Before anything else, a save must come back as it went out. The first test turns a game into JSON, loads it, turns it into JSON again and compares the two texts. If any value were lost, or changed on the way, the texts would differ.

            **What comes next.** Unit 4.9 is logging: writing down what the game does as it runs, so that when a save does go wrong on a player's machine, there's a record of why.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller save: the settings file",
                """
                // The settings file
                using System.Text.Json;

                SettingsStore store = new SettingsStore("settings.json");
                Console.WriteLine($"First run: {store.Load()}");

                store.Save(new Settings(1, 20, false));
                Console.WriteLine($"Saved: {store.Load()}");

                File.WriteAllText("settings.json", "{\"version\":1,");
                Console.WriteLine($"Damaged: {store.Load()}");

                sealed class SettingsStore(string path)
                {
                    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    };

                    public Settings Load()
                    {
                        try
                        {
                            return JsonSerializer.Deserialize<Settings>(File.ReadAllText(path), Options) ?? Settings.Default;
                        }
                        catch (Exception ex) when (ex is FileNotFoundException or JsonException)
                        {
                            return Settings.Default;
                        }
                    }

                    public void Save(Settings settings)
                    {
                        string temporary = path + ".tmp";
                        File.WriteAllText(temporary, JsonSerializer.Serialize(settings, Options));
                        File.Move(temporary, path, overwrite: true);
                    }
                }

                record Settings(int Version, int TextSize, bool ShowHints)
                {
                    public static Settings Default { get; } = new Settings(1, 16, true);
                }
                """,
                """
                This prints:

                ```text
                First run: Settings { Version = 1, TextSize = 16, ShowHints = True }
                Saved: Settings { Version = 1, TextSize = 20, ShowHints = False }
                Damaged: Settings { Version = 1, TextSize = 16, ShowHints = True }
                ```

                The same shape as the project, smaller. The settings are a record with a version number from the start. SettingsStore owns the file: Save writes a temporary file and moves it into place, and Load turns a missing or damaged file into the defaults rather than a crash. The options are made once, in a static readonly field.

                Settings.Default is a static property, so it isn't part of any one settings object, and printing a record leaves it out.

                **Try this:** add a third setting to the record, and write version 1's file by hand without it. It loads with that setting at 0 or false: the job the project's Upgrade does properly.
                """),
            new WorkedExample(
                "Tests for the settings file",
                """
                // Tests for the settings file
                using System.Text.Json;
                using Xunit;

                sealed class SettingsStore(string path)
                {
                    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    };

                    public Settings Load()
                    {
                        try
                        {
                            return JsonSerializer.Deserialize<Settings>(File.ReadAllText(path), Options) ?? Settings.Default;
                        }
                        catch (Exception ex) when (ex is FileNotFoundException or JsonException)
                        {
                            return Settings.Default;
                        }
                    }

                    public void Save(Settings settings)
                    {
                        string temporary = path + ".tmp";
                        File.WriteAllText(temporary, JsonSerializer.Serialize(settings, Options));
                        File.Move(temporary, path, overwrite: true);
                    }
                }

                record Settings(int Version, int TextSize, bool ShowHints)
                {
                    public static Settings Default { get; } = new Settings(1, 16, true);
                }

                public class SettingsStoreTests : IDisposable
                {
                    private const string SettingsFile = "test-settings.json";
                    private readonly SettingsStore _store = new SettingsStore(SettingsFile);

                    [Fact]
                    public void Settings_come_back_as_they_were_saved()
                    {
                        Settings settings = new Settings(1, 20, false);
                        _store.Save(settings);
                        Assert.Equal(settings, _store.Load());
                    }

                    [Fact]
                    public void A_missing_file_gives_the_defaults()
                    {
                        Assert.Equal(Settings.Default, _store.Load());
                    }

                    [Fact]
                    public void A_damaged_file_gives_the_defaults()
                    {
                        File.WriteAllText(SettingsFile, "{");
                        Assert.Equal(Settings.Default, _store.Load());
                    }

                    public void Dispose()
                    {
                        File.Delete(SettingsFile);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: SettingsStoreTests.Settings_come_back_as_they_were_saved
                Passed: SettingsStoreTests.A_missing_file_gives_the_defaults
                Passed: SettingsStoreTests.A_damaged_file_gives_the_defaults
                ```

                The same shape as step 8. The first test is the round trip: Settings holds only plain values, so Assert.Equal can compare the records directly. The other two prove that a missing file and a damaged one both give the defaults.

                Teardown deletes the test file after every test, so the second test really does start with no file, whatever the first one saved.

                **Try this:** take out Dispose and `: IDisposable`. The second test fails, because it finds the file the first test saved.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // SaveSlots is the finished project's, and game is Ayla's SaveGame.
                SaveSlots slots = new SaveSlots("saves");
                slots.Save("slot1", game);
                File.Delete(Path.Combine("saves", "slot1.json"));
                Console.WriteLine(slots.Load("slot1") is EmptySlot);
                """,
                "What does this print?",
                ["True", "False", "Nothing: Load throws a FileNotFoundException", "Nothing: Save throws an IOException"],
                0,
                "The first save of a slot is moved into place with no backup, since there was nothing before it. Once slot1.json is gone, there's nothing at all, so Load gives back EmptySlot."),
            new PredictQuestion(
                """
                // SaveSlots is the finished project's, and game is Ayla's SaveGame, with 120 gold.
                SaveSlots slots = new SaveSlots("saves");
                slots.Save("slot1", game);
                slots.Save("slot1", game with { Hero = game.Hero with { Gold = 95 } });
                File.Delete(Path.Combine("saves", "slot1.json"));
                Console.WriteLine(slots.Load("slot1") is Recovered { Save.Hero.Gold: 120 });
                """,
                "What does this print?",
                ["True", "False, because the slot is empty", "False, because the backup has 95 gold", "Nothing: Load throws"],
                0,
                "The second save swapped itself in and kept the first, with 120 gold, as slot1.bak. With slot1.json gone, Load falls back to the backup."),
            new PredictQuestion(
                """"
                // SaveFormat is the finished project's.
                SaveGame old = SaveFormat.FromJson("""{"version":1,"hero":{"name":"Cora","level":7,"coins":15},"bag":[]}""");
                Console.WriteLine($"{old.Hero.Class}, {old.Hero.Gold} gold, version {old.Version}");
                """",
                "What does this print?",
                ["Guardian, 15 gold, version 2", "Ranger, 15 gold, version 1", "Guardian, 0 gold, version 2", "Nothing: a version 1 save throws a JsonException"],
                0,
                "Upgrade turns the coins into gold, gives the hero the class guardian, and stamps the save as version 2, all before JsonSerializer loads it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.8.12.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the save as JSON",
                Prompt = """"
                    Without looking back, start the project from an empty file. Begin with the comment `// Saving the game`, which stays at the top in every step, then the usings for System.Text.Json and System.Text.Json.Serialization. Write:

                    - `enum HeroClass { Guardian, Ranger, Cleric }`, `record Hero(string Name, HeroClass Class, int Level, int Gold);` and `record SaveGame(int Version, Hero Hero, List<string> Bag);`.
                    - `static class SaveFormat`, which owns the format: `public const int CurrentVersion = 2;`, one private static readonly options object made by a private static method CreateOptions (indented, camelCase names, and enums saved as camelCase names), `ToJson(SaveGame game)`, and `FromJson(string json)`, which throws a JsonException with the message `The save is empty.` when the JSON holds null.

                    The game's saves are at version 2 already: step 6 deals with version 1, last year's.

                    In the top-level statements, make a SaveGame at the current version for Ayla, a level 5 Ranger with 120 gold, carrying a rope and a torch. Print its JSON, then load it back with FromJson and print a line about her:

                    ```text
                    {
                      "version": 2,
                      "hero": {
                        "name": "Ayla",
                        "class": "ranger",
                        "level": 5,
                        "gold": 120
                      },
                      "bag": [
                        "rope",
                        "torch"
                      ]
                    }
                    Loaded: Ayla, a level 5 Ranger, carrying rope and torch
                    ```
                    """",
                ExpectedOutput = """
                    {
                      "version": 2,
                      "hero": {
                        "name": "Ayla",
                        "class": "ranger",
                        "level": 5,
                        "gold": 120
                      },
                      "bag": [
                        "rope",
                        "torch"
                      ]
                    }
                    Loaded: Ayla, a level 5 Ranger, carrying rope and torch
                    """,
                MustContain = ["// Saving the game", "static class SaveFormat", "private static readonly JsonSerializerOptions", "new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)", "record SaveGame(int Version, Hero Hero, List<string> Bag)", "SaveFormat.FromJson("],
                MustNotContain = ["\"version\": 2", "WriteLine(\"Loaded"],
                Hint = "Lesson 4.8.4's SaveFiles is the model for SaveFormat. FromJson is Deserialize<SaveGame> with the options, then ?? throw.",
                Solution = """"
                    // Saving the game
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    SaveGame game = new SaveGame(SaveFormat.CurrentVersion, new Hero("Ayla", HeroClass.Ranger, 5, 120), ["rope", "torch"]);
                    string json = SaveFormat.ToJson(game);
                    Console.WriteLine(json);

                    SaveGame loaded = SaveFormat.FromJson(json);
                    Hero hero = loaded.Hero;
                    Console.WriteLine($"Loaded: {hero.Name}, a level {hero.Level} {hero.Class}, carrying {string.Join(" and ", loaded.Bag)}");

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json) =>
                            JsonSerializer.Deserialize<SaveGame>(json, Options) ?? throw new JsonException("The save is empty.");

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    record SaveGame(int Version, Hero Hero, List<string> Bag);
                    """",
            },
            new Exercise
            {
                Id = "4.8.12.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: quests in the save",
                Prompt = """"
                    Add the quest log. Write `abstract record Quest;` with two cases, `Active(string Id, int Step)` and `Done(string Id, int Reward)`, saved with a discriminator named `state` and the values `active` and `done` (lesson 4.8.7). SaveGame gains a fourth parameter, `List<Quest> Quests`.

                    Change the top-level statements: give Ayla the quests Z01-Q003, active at step 2, and Z01-Q001, done for 40 gold. Print the save's JSON, then load it and print a line for each quest with a switch expression:

                    ```text
                    {
                      "version": 2,
                      "hero": {
                        "name": "Ayla",
                        "class": "ranger",
                        "level": 5,
                        "gold": 120
                      },
                      "bag": [
                        "rope",
                        "torch"
                      ],
                      "quests": [
                        {
                          "state": "active",
                          "id": "Z01-Q003",
                          "step": 2
                        },
                        {
                          "state": "done",
                          "id": "Z01-Q001",
                          "reward": 40
                        }
                      ]
                    }
                    Z01-Q003: on step 2
                    Z01-Q001: done, 40 gold
                    ```
                    """",
                StarterCode = """"
                    // Saving the game
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    SaveGame game = new SaveGame(SaveFormat.CurrentVersion, new Hero("Ayla", HeroClass.Ranger, 5, 120), ["rope", "torch"]);
                    string json = SaveFormat.ToJson(game);
                    Console.WriteLine(json);

                    SaveGame loaded = SaveFormat.FromJson(json);
                    Hero hero = loaded.Hero;
                    Console.WriteLine($"Loaded: {hero.Name}, a level {hero.Level} {hero.Class}, carrying {string.Join(" and ", loaded.Bag)}");

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json) =>
                            JsonSerializer.Deserialize<SaveGame>(json, Options) ?? throw new JsonException("The save is empty.");

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    record SaveGame(int Version, Hero Hero, List<string> Bag);
                    """",
                ExpectedOutput = """
                    {
                      "version": 2,
                      "hero": {
                        "name": "Ayla",
                        "class": "ranger",
                        "level": 5,
                        "gold": 120
                      },
                      "bag": [
                        "rope",
                        "torch"
                      ],
                      "quests": [
                        {
                          "state": "active",
                          "id": "Z01-Q003",
                          "step": 2
                        },
                        {
                          "state": "done",
                          "id": "Z01-Q001",
                          "reward": 40
                        }
                      ]
                    }
                    Z01-Q003: on step 2
                    Z01-Q001: done, 40 gold
                    """,
                MustContain = ["[JsonPolymorphic(TypeDiscriminatorPropertyName = \"state\")]", "[JsonDerivedType(typeof(Active), \"active\")]", "[JsonDerivedType(typeof(Done), \"done\")]", "List<Quest> Quests"],
                MustNotContain = ["WriteLine(\"Z01"],
                Hint = "The attributes go on the base, abstract record Quest. The list in SaveGame is a List<Quest>, so each quest is written through the base, with its discriminator.",
                Solution = """"
                    // Saving the game
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    SaveGame game = new SaveGame(
                        SaveFormat.CurrentVersion,
                        new Hero("Ayla", HeroClass.Ranger, 5, 120),
                        ["rope", "torch"],
                        [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)]);
                    string json = SaveFormat.ToJson(game);
                    Console.WriteLine(json);

                    foreach (Quest quest in SaveFormat.FromJson(json).Quests)
                    {
                        string line = quest switch
                        {
                            Active(var id, var step) => $"{id}: on step {step}",
                            Done(var id, var reward) => $"{id}: done, {reward} gold",
                            _ => $"{quest}: a state nobody planned for",
                        };
                        Console.WriteLine(line);
                    }

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json) =>
                            JsonSerializer.Deserialize<SaveGame>(json, Options) ?? throw new JsonException("The save is empty.");

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);
                    """",
            },
            new Exercise
            {
                Id = "4.8.12.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: slots in a folder",
                Prompt = """"
                    Add `sealed class SaveSlots`, which owns the saves folder:

                    - A constructor that takes the folder's name, keeps it in a private readonly field `_folder`, and makes the folder.
                    - `Save(string slot, SaveGame game)`, which writes the save's JSON to the slot's file, `SLOT.json` in the folder.
                    - `Load(string slot)`, which reads the slot's file and gives back its SaveGame.
                    - `Slots()`, a `List<string>` of the slots' names, sorted, from the folder's .json files.
                    - A private method `PathFor(string slot)`, which builds every slot's path with Path.Combine.

                    Change the top-level statements: make a SaveSlots for the folder `saves`. Save Bram in slot2, as Ayla's game with a level 3 Guardian with 40 gold instead of her, and no quests, using `with`. Save Ayla in slot1. Print the slots, then load each one and print it with a method `string Line(SaveGame save)`:

                    ```text
                    Slots: slot1, slot2
                    slot1: Ayla, level 5, 120 gold, 2 quests
                    slot2: Bram, level 3, 40 gold, 0 quests
                    ```
                    """",
                StarterCode = """"
                    // Saving the game
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    SaveGame game = new SaveGame(
                        SaveFormat.CurrentVersion,
                        new Hero("Ayla", HeroClass.Ranger, 5, 120),
                        ["rope", "torch"],
                        [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)]);
                    string json = SaveFormat.ToJson(game);
                    Console.WriteLine(json);

                    foreach (Quest quest in SaveFormat.FromJson(json).Quests)
                    {
                        string line = quest switch
                        {
                            Active(var id, var step) => $"{id}: on step {step}",
                            Done(var id, var reward) => $"{id}: done, {reward} gold",
                            _ => $"{quest}: a state nobody planned for",
                        };
                        Console.WriteLine(line);
                    }

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json) =>
                            JsonSerializer.Deserialize<SaveGame>(json, Options) ?? throw new JsonException("The save is empty.");

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);
                    """",
                ExpectedOutput = """
                    Slots: slot1, slot2
                    slot1: Ayla, level 5, 120 gold, 2 quests
                    slot2: Bram, level 3, 40 gold, 0 quests
                    """,
                MustContain = ["sealed class SaveSlots", "Directory.CreateDirectory(folder)", "private string PathFor(string slot)", "Directory.GetFiles(_folder, \"*.json\")", "string Line(SaveGame save)"],
                MustNotContain = ["WriteLine(\"slot1: Ayla"],
                Hint = "Lesson 4.7.11's Journal has the same shape: the folder made in the constructor, every path built by one private method, and a sorted list of names from GetFiles.",
                Solution = """"
                    // Saving the game
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    SaveSlots slots = new SaveSlots("saves");
                    SaveGame game = new SaveGame(
                        SaveFormat.CurrentVersion,
                        new Hero("Ayla", HeroClass.Ranger, 5, 120),
                        ["rope", "torch"],
                        [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)]);
                    slots.Save("slot2", game with { Hero = new Hero("Bram", HeroClass.Guardian, 3, 40), Quests = [] });
                    slots.Save("slot1", game);

                    Console.WriteLine($"Slots: {string.Join(", ", slots.Slots())}");
                    Console.WriteLine($"slot1: {Line(slots.Load("slot1"))}");
                    Console.WriteLine($"slot2: {Line(slots.Load("slot2"))}");

                    string Line(SaveGame save) => $"{save.Hero.Name}, level {save.Hero.Level}, {save.Hero.Gold} gold, {save.Quests.Count} quests";

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json) =>
                            JsonSerializer.Deserialize<SaveGame>(json, Options) ?? throw new JsonException("The save is empty.");

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game) => File.WriteAllText(PathFor(slot), SaveFormat.ToJson(game));

                        public SaveGame Load(string slot) => SaveFormat.FromJson(File.ReadAllText(PathFor(slot)));

                        public List<string> Slots()
                        {
                            List<string> slots = [];
                            foreach (string path in Directory.GetFiles(_folder, "*.json"))
                            {
                                slots.Add(Path.GetFileNameWithoutExtension(path));
                            }

                            slots.Sort();
                            return slots;
                        }

                        private string PathFor(string slot) => Path.Combine(_folder, slot + ".json");
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);
                    """",
            },
            new Exercise
            {
                Id = "4.8.12.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: saving safely",
                Prompt = """"
                    Writing straight over the old save risks losing both (lesson 4.7.10). Change Save to write the JSON to a temporary file first, the slot's path with `.tmp` on the end, and then swap it in: with File.Replace, keeping the old save as `SLOT.bak`, when the slot's file is already there, and with File.Move when it isn't. Add a private method `BackupFor(string slot)` for the backup's path.

                    Change the top-level statements: save Ayla in slot1, then again with 95 gold. Print what slot1 holds, what the backup holds, whether a temporary file was left, and the slots:

                    ```text
                    Saved: Ayla, level 5, 95 gold, 2 quests
                    Backup: Ayla, level 5, 120 gold, 2 quests
                    Temporary file left: False
                    Slots: slot1
                    ```
                    """",
                StarterCode = """"
                    // Saving the game
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    SaveSlots slots = new SaveSlots("saves");
                    SaveGame game = new SaveGame(
                        SaveFormat.CurrentVersion,
                        new Hero("Ayla", HeroClass.Ranger, 5, 120),
                        ["rope", "torch"],
                        [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)]);
                    slots.Save("slot2", game with { Hero = new Hero("Bram", HeroClass.Guardian, 3, 40), Quests = [] });
                    slots.Save("slot1", game);

                    Console.WriteLine($"Slots: {string.Join(", ", slots.Slots())}");
                    Console.WriteLine($"slot1: {Line(slots.Load("slot1"))}");
                    Console.WriteLine($"slot2: {Line(slots.Load("slot2"))}");

                    string Line(SaveGame save) => $"{save.Hero.Name}, level {save.Hero.Level}, {save.Hero.Gold} gold, {save.Quests.Count} quests";

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json) =>
                            JsonSerializer.Deserialize<SaveGame>(json, Options) ?? throw new JsonException("The save is empty.");

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game) => File.WriteAllText(PathFor(slot), SaveFormat.ToJson(game));

                        public SaveGame Load(string slot) => SaveFormat.FromJson(File.ReadAllText(PathFor(slot)));

                        public List<string> Slots()
                        {
                            List<string> slots = [];
                            foreach (string path in Directory.GetFiles(_folder, "*.json"))
                            {
                                slots.Add(Path.GetFileNameWithoutExtension(path));
                            }

                            slots.Sort();
                            return slots;
                        }

                        private string PathFor(string slot) => Path.Combine(_folder, slot + ".json");
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);
                    """",
                ExpectedOutput = """
                    Saved: Ayla, level 5, 95 gold, 2 quests
                    Backup: Ayla, level 5, 120 gold, 2 quests
                    Temporary file left: False
                    Slots: slot1
                    """,
                MustContain = ["File.Replace(", "File.Move(", "\".tmp\"", "private string BackupFor(string slot)"],
                MustNotContain = ["WriteLine(\"Saved: Ayla", "WriteLine(\"Backup: Ayla"],
                Hint = "The very first save of a slot has nothing to replace, and File.Replace needs the slot's file to be there, so check File.Exists first.",
                Solution = """"
                    // Saving the game
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    SaveSlots slots = new SaveSlots("saves");
                    SaveGame game = new SaveGame(
                        SaveFormat.CurrentVersion,
                        new Hero("Ayla", HeroClass.Ranger, 5, 120),
                        ["rope", "torch"],
                        [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)]);
                    slots.Save("slot1", game);
                    slots.Save("slot1", game with { Hero = game.Hero with { Gold = 95 } });

                    Console.WriteLine($"Saved: {Line(slots.Load("slot1"))}");
                    string backup = File.ReadAllText(Path.Combine("saves", "slot1.bak"));
                    Console.WriteLine($"Backup: {Line(SaveFormat.FromJson(backup))}");
                    Console.WriteLine($"Temporary file left: {File.Exists(Path.Combine("saves", "slot1.json.tmp"))}");
                    Console.WriteLine($"Slots: {string.Join(", ", slots.Slots())}");

                    string Line(SaveGame save) => $"{save.Hero.Name}, level {save.Hero.Level}, {save.Hero.Gold} gold, {save.Quests.Count} quests";

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json) =>
                            JsonSerializer.Deserialize<SaveGame>(json, Options) ?? throw new JsonException("The save is empty.");

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game)
                        {
                            string path = PathFor(slot);
                            string temporary = path + ".tmp";
                            File.WriteAllText(temporary, SaveFormat.ToJson(game));
                            if (File.Exists(path))
                            {
                                File.Replace(temporary, path, BackupFor(slot));
                            }
                            else
                            {
                                File.Move(temporary, path);
                            }
                        }

                        public SaveGame Load(string slot) => SaveFormat.FromJson(File.ReadAllText(PathFor(slot)));

                        public List<string> Slots()
                        {
                            List<string> slots = [];
                            foreach (string path in Directory.GetFiles(_folder, "*.json"))
                            {
                                slots.Add(Path.GetFileNameWithoutExtension(path));
                            }

                            slots.Sort();
                            return slots;
                        }

                        private string PathFor(string slot) => Path.Combine(_folder, slot + ".json");

                        private string BackupFor(string slot) => Path.Combine(_folder, slot + ".bak");
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);
                    """",
            },
            new Exercise
            {
                Id = "4.8.12.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: loading calmly",
                Prompt = """"
                    A load should never crash on a file. Write `abstract record Loaded;` with four cases: `Found(SaveGame Save)`, `Recovered(SaveGame Save)`, `EmptySlot` and `Unreadable`. Change Load to give back a Loaded:

                    - Found, when the slot's file loads.
                    - Recovered, when it doesn't but the backup does.
                    - Unreadable, when the slot's file is there but neither loads.
                    - EmptySlot, when there's nothing there at all.

                    A private static method `SaveGame? ReadOrNull(string path)` loads a file, giving back null for a FileNotFoundException or a JsonException, each in its own catch block.

                    Change the top-level statements, adding `using System.Diagnostics;` for UnreachableException (lesson 4.2.4). Save Ayla twice, with 120 then 95 gold, and print what loading slot1 and slot3 gives, through a method `string Describe(Loaded loaded)`. Then damage slot1.json by writing `{"version":2,"hero":` into it, and load slot1 again. Last, write `not a save` into slot4.json, and load that:

                    ```text
                    Ayla, level 5, 95 gold, 2 quests
                    That slot is empty.
                    From the backup: Ayla, level 5, 120 gold, 2 quests
                    That save can't be read.
                    ```
                    """",
                StarterCode = """"
                    // Saving the game
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    SaveSlots slots = new SaveSlots("saves");
                    SaveGame game = new SaveGame(
                        SaveFormat.CurrentVersion,
                        new Hero("Ayla", HeroClass.Ranger, 5, 120),
                        ["rope", "torch"],
                        [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)]);
                    slots.Save("slot1", game);
                    slots.Save("slot1", game with { Hero = game.Hero with { Gold = 95 } });

                    Console.WriteLine($"Saved: {Line(slots.Load("slot1"))}");
                    string backup = File.ReadAllText(Path.Combine("saves", "slot1.bak"));
                    Console.WriteLine($"Backup: {Line(SaveFormat.FromJson(backup))}");
                    Console.WriteLine($"Temporary file left: {File.Exists(Path.Combine("saves", "slot1.json.tmp"))}");
                    Console.WriteLine($"Slots: {string.Join(", ", slots.Slots())}");

                    string Line(SaveGame save) => $"{save.Hero.Name}, level {save.Hero.Level}, {save.Hero.Gold} gold, {save.Quests.Count} quests";

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json) =>
                            JsonSerializer.Deserialize<SaveGame>(json, Options) ?? throw new JsonException("The save is empty.");

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game)
                        {
                            string path = PathFor(slot);
                            string temporary = path + ".tmp";
                            File.WriteAllText(temporary, SaveFormat.ToJson(game));
                            if (File.Exists(path))
                            {
                                File.Replace(temporary, path, BackupFor(slot));
                            }
                            else
                            {
                                File.Move(temporary, path);
                            }
                        }

                        public SaveGame Load(string slot) => SaveFormat.FromJson(File.ReadAllText(PathFor(slot)));

                        public List<string> Slots()
                        {
                            List<string> slots = [];
                            foreach (string path in Directory.GetFiles(_folder, "*.json"))
                            {
                                slots.Add(Path.GetFileNameWithoutExtension(path));
                            }

                            slots.Sort();
                            return slots;
                        }

                        private string PathFor(string slot) => Path.Combine(_folder, slot + ".json");

                        private string BackupFor(string slot) => Path.Combine(_folder, slot + ".bak");
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);
                    """",
                ExpectedOutput = """
                    Ayla, level 5, 95 gold, 2 quests
                    That slot is empty.
                    From the backup: Ayla, level 5, 120 gold, 2 quests
                    That save can't be read.
                    """,
                MustContain = ["abstract record Loaded", "new Recovered(", "new EmptySlot()", "new Unreadable()", "catch (JsonException)", "catch (FileNotFoundException)", "string Describe(Loaded loaded)"],
                MustNotContain = ["WriteLine(\"That slot", "WriteLine(\"From the backup"],
                Hint = "Load tries the slot's file, then the backup, each through ReadOrNull. Only when both give null does it decide between Unreadable and EmptySlot, by whether the slot's file exists.",
                Solution = """"
                    // Saving the game
                    using System.Diagnostics;
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    SaveSlots slots = new SaveSlots("saves");
                    SaveGame game = new SaveGame(
                        SaveFormat.CurrentVersion,
                        new Hero("Ayla", HeroClass.Ranger, 5, 120),
                        ["rope", "torch"],
                        [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)]);
                    slots.Save("slot1", game);
                    slots.Save("slot1", game with { Hero = game.Hero with { Gold = 95 } });

                    Console.WriteLine(Describe(slots.Load("slot1")));
                    Console.WriteLine(Describe(slots.Load("slot3")));

                    File.WriteAllText(Path.Combine("saves", "slot1.json"), "{\"version\":2,\"hero\":");
                    Console.WriteLine(Describe(slots.Load("slot1")));

                    File.WriteAllText(Path.Combine("saves", "slot4.json"), "not a save");
                    Console.WriteLine(Describe(slots.Load("slot4")));

                    string Describe(Loaded loaded) => loaded switch
                    {
                        Found(var save) => Line(save),
                        Recovered(var save) => $"From the backup: {Line(save)}",
                        EmptySlot => "That slot is empty.",
                        Unreadable => "That save can't be read.",
                        _ => throw new UnreachableException($"A load nobody planned for: {loaded}."),
                    };

                    string Line(SaveGame save) => $"{save.Hero.Name}, level {save.Hero.Level}, {save.Hero.Gold} gold, {save.Quests.Count} quests";

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json) =>
                            JsonSerializer.Deserialize<SaveGame>(json, Options) ?? throw new JsonException("The save is empty.");

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game)
                        {
                            string path = PathFor(slot);
                            string temporary = path + ".tmp";
                            File.WriteAllText(temporary, SaveFormat.ToJson(game));
                            if (File.Exists(path))
                            {
                                File.Replace(temporary, path, BackupFor(slot));
                            }
                            else
                            {
                                File.Move(temporary, path);
                            }
                        }

                        public Loaded Load(string slot)
                        {
                            SaveGame? game = ReadOrNull(PathFor(slot));
                            if (game is not null)
                            {
                                return new Found(game);
                            }

                            SaveGame? backup = ReadOrNull(BackupFor(slot));
                            if (backup is not null)
                            {
                                return new Recovered(backup);
                            }

                            if (File.Exists(PathFor(slot)))
                            {
                                return new Unreadable();
                            }

                            return new EmptySlot();
                        }

                        public List<string> Slots()
                        {
                            List<string> slots = [];
                            foreach (string path in Directory.GetFiles(_folder, "*.json"))
                            {
                                slots.Add(Path.GetFileNameWithoutExtension(path));
                            }

                            slots.Sort();
                            return slots;
                        }

                        private static SaveGame? ReadOrNull(string path)
                        {
                            try
                            {
                                return SaveFormat.FromJson(File.ReadAllText(path));
                            }
                            catch (FileNotFoundException)
                            {
                                return null;
                            }
                            catch (JsonException)
                            {
                                return null;
                            }
                        }

                        private string PathFor(string slot) => Path.Combine(_folder, slot + ".json");

                        private string BackupFor(string slot) => Path.Combine(_folder, slot + ".bak");
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);

                    abstract record Loaded;
                    sealed record Found(SaveGame Save) : Loaded;
                    sealed record Recovered(SaveGame Save) : Loaded;
                    sealed record EmptySlot : Loaded;
                    sealed record Unreadable : Loaded;
                    """",
            },
            new Exercise
            {
                Id = "4.8.12.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: last year's saves",
                Prompt = """"
                    Last year's saves are version 1: no class, coins instead of gold, and no quest log, such as `{"version":1,"hero":{"name":"Bram","level":3,"coins":40},"bag":["rope"]}`. Change FromJson to parse the JSON first, as a JsonObject, with `as JsonObject` and a JsonException when it isn't one; then upgrade it; then deserialize it (lesson 4.8.9). Add `using System.Text.Json.Nodes;`.

                    A private static method `Upgrade(JsonObject save)` does nothing unless the version is 1. For a version 1 save, it renames the hero's coins to gold, gives the hero the class `guardian`, adds an empty quest log, and sets the version to 2.

                    Change the top-level statements: write Bram's version 1 save into saves/slot2.json, load slot2, and print it. Then, if it was found, print his class and version:

                    ```text
                    Bram, level 3, 40 gold, 0 quests
                    Bram is a Guardian now, at save version 2.
                    ```
                    """",
                StarterCode = """"
                    // Saving the game
                    using System.Diagnostics;
                    using System.Text.Json;
                    using System.Text.Json.Serialization;

                    SaveSlots slots = new SaveSlots("saves");
                    SaveGame game = new SaveGame(
                        SaveFormat.CurrentVersion,
                        new Hero("Ayla", HeroClass.Ranger, 5, 120),
                        ["rope", "torch"],
                        [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)]);
                    slots.Save("slot1", game);
                    slots.Save("slot1", game with { Hero = game.Hero with { Gold = 95 } });

                    Console.WriteLine(Describe(slots.Load("slot1")));
                    Console.WriteLine(Describe(slots.Load("slot3")));

                    File.WriteAllText(Path.Combine("saves", "slot1.json"), "{\"version\":2,\"hero\":");
                    Console.WriteLine(Describe(slots.Load("slot1")));

                    File.WriteAllText(Path.Combine("saves", "slot4.json"), "not a save");
                    Console.WriteLine(Describe(slots.Load("slot4")));

                    string Describe(Loaded loaded) => loaded switch
                    {
                        Found(var save) => Line(save),
                        Recovered(var save) => $"From the backup: {Line(save)}",
                        EmptySlot => "That slot is empty.",
                        Unreadable => "That save can't be read.",
                        _ => throw new UnreachableException($"A load nobody planned for: {loaded}."),
                    };

                    string Line(SaveGame save) => $"{save.Hero.Name}, level {save.Hero.Level}, {save.Hero.Gold} gold, {save.Quests.Count} quests";

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json) =>
                            JsonSerializer.Deserialize<SaveGame>(json, Options) ?? throw new JsonException("The save is empty.");

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game)
                        {
                            string path = PathFor(slot);
                            string temporary = path + ".tmp";
                            File.WriteAllText(temporary, SaveFormat.ToJson(game));
                            if (File.Exists(path))
                            {
                                File.Replace(temporary, path, BackupFor(slot));
                            }
                            else
                            {
                                File.Move(temporary, path);
                            }
                        }

                        public Loaded Load(string slot)
                        {
                            SaveGame? game = ReadOrNull(PathFor(slot));
                            if (game is not null)
                            {
                                return new Found(game);
                            }

                            SaveGame? backup = ReadOrNull(BackupFor(slot));
                            if (backup is not null)
                            {
                                return new Recovered(backup);
                            }

                            if (File.Exists(PathFor(slot)))
                            {
                                return new Unreadable();
                            }

                            return new EmptySlot();
                        }

                        public List<string> Slots()
                        {
                            List<string> slots = [];
                            foreach (string path in Directory.GetFiles(_folder, "*.json"))
                            {
                                slots.Add(Path.GetFileNameWithoutExtension(path));
                            }

                            slots.Sort();
                            return slots;
                        }

                        private static SaveGame? ReadOrNull(string path)
                        {
                            try
                            {
                                return SaveFormat.FromJson(File.ReadAllText(path));
                            }
                            catch (FileNotFoundException)
                            {
                                return null;
                            }
                            catch (JsonException)
                            {
                                return null;
                            }
                        }

                        private string PathFor(string slot) => Path.Combine(_folder, slot + ".json");

                        private string BackupFor(string slot) => Path.Combine(_folder, slot + ".bak");
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);

                    abstract record Loaded;
                    sealed record Found(SaveGame Save) : Loaded;
                    sealed record Recovered(SaveGame Save) : Loaded;
                    sealed record EmptySlot : Loaded;
                    sealed record Unreadable : Loaded;
                    """",
                ExpectedOutput = """
                    Bram, level 3, 40 gold, 0 quests
                    Bram is a Guardian now, at save version 2.
                    """,
                MustContain = ["JsonNode.Parse(json) as JsonObject", "private static void Upgrade(JsonObject save)", "new JsonArray()", ".Remove(\"coins\")"],
                MustNotContain = ["WriteLine(\"Bram"],
                Hint = "Read the coins into an int before you remove them, and set the class to the camelCase name the converter reads. Without the empty quest log, Quests would load as null.",
                Solution = """"
                    // Saving the game
                    using System.Diagnostics;
                    using System.Text.Json;
                    using System.Text.Json.Nodes;
                    using System.Text.Json.Serialization;

                    SaveSlots slots = new SaveSlots("saves");
                    File.WriteAllText(Path.Combine("saves", "slot2.json"), """{"version":1,"hero":{"name":"Bram","level":3,"coins":40},"bag":["rope"]}""");

                    Loaded result = slots.Load("slot2");
                    Console.WriteLine(Describe(result));
                    if (result is Found(var upgraded))
                    {
                        Console.WriteLine($"{upgraded.Hero.Name} is a {upgraded.Hero.Class} now, at save version {upgraded.Version}.");
                    }

                    string Describe(Loaded loaded) => loaded switch
                    {
                        Found(var save) => Line(save),
                        Recovered(var save) => $"From the backup: {Line(save)}",
                        EmptySlot => "That slot is empty.",
                        Unreadable => "That save can't be read.",
                        _ => throw new UnreachableException($"A load nobody planned for: {loaded}."),
                    };

                    string Line(SaveGame save) => $"{save.Hero.Name}, level {save.Hero.Level}, {save.Hero.Gold} gold, {save.Quests.Count} quests";

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json)
                        {
                            JsonObject save = JsonNode.Parse(json) as JsonObject ?? throw new JsonException("A save must be a JSON object.");
                            Upgrade(save);
                            return JsonSerializer.Deserialize<SaveGame>(save.ToJsonString(), Options)
                                ?? throw new JsonException("The save is empty.");
                        }

                        private static void Upgrade(JsonObject save)
                        {
                            if (save["version"]?.GetValue<int>() != 1)
                            {
                                return;
                            }

                            JsonObject hero = save["hero"] as JsonObject ?? throw new JsonException("The save has no hero.");
                            int coins = hero["coins"]?.GetValue<int>() ?? 0;
                            hero.Remove("coins");
                            hero["gold"] = coins;
                            hero["class"] = "guardian";
                            save["quests"] = new JsonArray();
                            save["version"] = 2;
                        }

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game)
                        {
                            string path = PathFor(slot);
                            string temporary = path + ".tmp";
                            File.WriteAllText(temporary, SaveFormat.ToJson(game));
                            if (File.Exists(path))
                            {
                                File.Replace(temporary, path, BackupFor(slot));
                            }
                            else
                            {
                                File.Move(temporary, path);
                            }
                        }

                        public Loaded Load(string slot)
                        {
                            SaveGame? game = ReadOrNull(PathFor(slot));
                            if (game is not null)
                            {
                                return new Found(game);
                            }

                            SaveGame? backup = ReadOrNull(BackupFor(slot));
                            if (backup is not null)
                            {
                                return new Recovered(backup);
                            }

                            if (File.Exists(PathFor(slot)))
                            {
                                return new Unreadable();
                            }

                            return new EmptySlot();
                        }

                        public List<string> Slots()
                        {
                            List<string> slots = [];
                            foreach (string path in Directory.GetFiles(_folder, "*.json"))
                            {
                                slots.Add(Path.GetFileNameWithoutExtension(path));
                            }

                            slots.Sort();
                            return slots;
                        }

                        private static SaveGame? ReadOrNull(string path)
                        {
                            try
                            {
                                return SaveFormat.FromJson(File.ReadAllText(path));
                            }
                            catch (FileNotFoundException)
                            {
                                return null;
                            }
                            catch (JsonException)
                            {
                                return null;
                            }
                        }

                        private string PathFor(string slot) => Path.Combine(_folder, slot + ".json");

                        private string BackupFor(string slot) => Path.Combine(_folder, slot + ".bak");
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);

                    abstract record Loaded;
                    sealed record Found(SaveGame Save) : Loaded;
                    sealed record Recovered(SaveGame Save) : Loaded;
                    sealed record EmptySlot : Loaded;
                    sealed record Unreadable : Loaded;
                    """",
            },
            new Exercise
            {
                Id = "4.8.12.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the Load screen",
                Prompt = """"
                    The Load screen needs each slot's hero and level, without loading every save in full. Add `Summaries()` to SaveSlots: a `List<string>` with a line for each slot, `SLOT: NAME, level LEVEL`, built from Slots(). A private static method `Summary(string path)` reads the two values with a JsonDocument, and gives back `can't be read` for a JsonException, a KeyNotFoundException or an InvalidOperationException, caught with one filter.

                    Change the top-level statements to the finished program: save Ayla twice, write Bram's version 1 save into slot2, print the Load screen, load slots 1, 2 and 3, then damage slot1 and load it again:

                    ```text
                    Load screen:
                      slot1: Ayla, level 5
                      slot2: Bram, level 3
                    Ayla, level 5, 95 gold, 2 quests
                    Bram, level 3, 40 gold, 0 quests
                    That slot is empty.
                    From the backup: Ayla, level 5, 120 gold, 2 quests
                    ```
                    """",
                StarterCode = """"
                    // Saving the game
                    using System.Diagnostics;
                    using System.Text.Json;
                    using System.Text.Json.Nodes;
                    using System.Text.Json.Serialization;

                    SaveSlots slots = new SaveSlots("saves");
                    File.WriteAllText(Path.Combine("saves", "slot2.json"), """{"version":1,"hero":{"name":"Bram","level":3,"coins":40},"bag":["rope"]}""");

                    Loaded result = slots.Load("slot2");
                    Console.WriteLine(Describe(result));
                    if (result is Found(var upgraded))
                    {
                        Console.WriteLine($"{upgraded.Hero.Name} is a {upgraded.Hero.Class} now, at save version {upgraded.Version}.");
                    }

                    string Describe(Loaded loaded) => loaded switch
                    {
                        Found(var save) => Line(save),
                        Recovered(var save) => $"From the backup: {Line(save)}",
                        EmptySlot => "That slot is empty.",
                        Unreadable => "That save can't be read.",
                        _ => throw new UnreachableException($"A load nobody planned for: {loaded}."),
                    };

                    string Line(SaveGame save) => $"{save.Hero.Name}, level {save.Hero.Level}, {save.Hero.Gold} gold, {save.Quests.Count} quests";

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json)
                        {
                            JsonObject save = JsonNode.Parse(json) as JsonObject ?? throw new JsonException("A save must be a JSON object.");
                            Upgrade(save);
                            return JsonSerializer.Deserialize<SaveGame>(save.ToJsonString(), Options)
                                ?? throw new JsonException("The save is empty.");
                        }

                        private static void Upgrade(JsonObject save)
                        {
                            if (save["version"]?.GetValue<int>() != 1)
                            {
                                return;
                            }

                            JsonObject hero = save["hero"] as JsonObject ?? throw new JsonException("The save has no hero.");
                            int coins = hero["coins"]?.GetValue<int>() ?? 0;
                            hero.Remove("coins");
                            hero["gold"] = coins;
                            hero["class"] = "guardian";
                            save["quests"] = new JsonArray();
                            save["version"] = 2;
                        }

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game)
                        {
                            string path = PathFor(slot);
                            string temporary = path + ".tmp";
                            File.WriteAllText(temporary, SaveFormat.ToJson(game));
                            if (File.Exists(path))
                            {
                                File.Replace(temporary, path, BackupFor(slot));
                            }
                            else
                            {
                                File.Move(temporary, path);
                            }
                        }

                        public Loaded Load(string slot)
                        {
                            SaveGame? game = ReadOrNull(PathFor(slot));
                            if (game is not null)
                            {
                                return new Found(game);
                            }

                            SaveGame? backup = ReadOrNull(BackupFor(slot));
                            if (backup is not null)
                            {
                                return new Recovered(backup);
                            }

                            if (File.Exists(PathFor(slot)))
                            {
                                return new Unreadable();
                            }

                            return new EmptySlot();
                        }

                        public List<string> Slots()
                        {
                            List<string> slots = [];
                            foreach (string path in Directory.GetFiles(_folder, "*.json"))
                            {
                                slots.Add(Path.GetFileNameWithoutExtension(path));
                            }

                            slots.Sort();
                            return slots;
                        }

                        private static SaveGame? ReadOrNull(string path)
                        {
                            try
                            {
                                return SaveFormat.FromJson(File.ReadAllText(path));
                            }
                            catch (FileNotFoundException)
                            {
                                return null;
                            }
                            catch (JsonException)
                            {
                                return null;
                            }
                        }

                        private string PathFor(string slot) => Path.Combine(_folder, slot + ".json");

                        private string BackupFor(string slot) => Path.Combine(_folder, slot + ".bak");
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);

                    abstract record Loaded;
                    sealed record Found(SaveGame Save) : Loaded;
                    sealed record Recovered(SaveGame Save) : Loaded;
                    sealed record EmptySlot : Loaded;
                    sealed record Unreadable : Loaded;
                    """",
                ExpectedOutput = """
                    Load screen:
                      slot1: Ayla, level 5
                      slot2: Bram, level 3
                    Ayla, level 5, 95 gold, 2 quests
                    Bram, level 3, 40 gold, 0 quests
                    That slot is empty.
                    From the backup: Ayla, level 5, 120 gold, 2 quests
                    """,
                MustContain = ["public List<string> Summaries()", "using JsonDocument document = JsonDocument.Parse(", "GetProperty(\"hero\")", "when (ex is JsonException"],
                MustNotContain = ["WriteLine(\"  slot1", "WriteLine(\"Load screen:\\n"],
                Hint = "Summaries can Select over Slots(), building each line with Summary(PathFor(slot)). In Summary, the hero is document.RootElement.GetProperty(\"hero\").",
                Solution = """"
                    // Saving the game
                    using System.Diagnostics;
                    using System.Text.Json;
                    using System.Text.Json.Nodes;
                    using System.Text.Json.Serialization;

                    SaveSlots slots = new SaveSlots("saves");
                    SaveGame game = new SaveGame(
                        SaveFormat.CurrentVersion,
                        new Hero("Ayla", HeroClass.Ranger, 5, 120),
                        ["rope", "torch"],
                        [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)]);
                    slots.Save("slot1", game);
                    slots.Save("slot1", game with { Hero = game.Hero with { Gold = 95 } });
                    File.WriteAllText(Path.Combine("saves", "slot2.json"), """{"version":1,"hero":{"name":"Bram","level":3,"coins":40},"bag":["rope"]}""");

                    Console.WriteLine("Load screen:");
                    foreach (string summary in slots.Summaries())
                    {
                        Console.WriteLine($"  {summary}");
                    }

                    Console.WriteLine(Describe(slots.Load("slot1")));
                    Console.WriteLine(Describe(slots.Load("slot2")));
                    Console.WriteLine(Describe(slots.Load("slot3")));

                    File.WriteAllText(Path.Combine("saves", "slot1.json"), "{\"version\":2,\"hero\":");
                    Console.WriteLine(Describe(slots.Load("slot1")));

                    string Describe(Loaded loaded) => loaded switch
                    {
                        Found(var save) => Line(save),
                        Recovered(var save) => $"From the backup: {Line(save)}",
                        EmptySlot => "That slot is empty.",
                        Unreadable => "That save can't be read.",
                        _ => throw new UnreachableException($"A load nobody planned for: {loaded}."),
                    };

                    string Line(SaveGame save) => $"{save.Hero.Name}, level {save.Hero.Level}, {save.Hero.Gold} gold, {save.Quests.Count} quests";

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json)
                        {
                            JsonObject save = JsonNode.Parse(json) as JsonObject ?? throw new JsonException("A save must be a JSON object.");
                            Upgrade(save);
                            return JsonSerializer.Deserialize<SaveGame>(save.ToJsonString(), Options)
                                ?? throw new JsonException("The save is empty.");
                        }

                        private static void Upgrade(JsonObject save)
                        {
                            if (save["version"]?.GetValue<int>() != 1)
                            {
                                return;
                            }

                            JsonObject hero = save["hero"] as JsonObject ?? throw new JsonException("The save has no hero.");
                            int coins = hero["coins"]?.GetValue<int>() ?? 0;
                            hero.Remove("coins");
                            hero["gold"] = coins;
                            hero["class"] = "guardian";
                            save["quests"] = new JsonArray();
                            save["version"] = 2;
                        }

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game)
                        {
                            string path = PathFor(slot);
                            string temporary = path + ".tmp";
                            File.WriteAllText(temporary, SaveFormat.ToJson(game));
                            if (File.Exists(path))
                            {
                                File.Replace(temporary, path, BackupFor(slot));
                            }
                            else
                            {
                                File.Move(temporary, path);
                            }
                        }

                        public Loaded Load(string slot)
                        {
                            SaveGame? game = ReadOrNull(PathFor(slot));
                            if (game is not null)
                            {
                                return new Found(game);
                            }

                            SaveGame? backup = ReadOrNull(BackupFor(slot));
                            if (backup is not null)
                            {
                                return new Recovered(backup);
                            }

                            if (File.Exists(PathFor(slot)))
                            {
                                return new Unreadable();
                            }

                            return new EmptySlot();
                        }

                        public List<string> Slots()
                        {
                            List<string> slots = [];
                            foreach (string path in Directory.GetFiles(_folder, "*.json"))
                            {
                                slots.Add(Path.GetFileNameWithoutExtension(path));
                            }

                            slots.Sort();
                            return slots;
                        }

                        public List<string> Summaries() => [.. Slots().Select(slot => $"{slot}: {Summary(PathFor(slot))}")];

                        private static SaveGame? ReadOrNull(string path)
                        {
                            try
                            {
                                return SaveFormat.FromJson(File.ReadAllText(path));
                            }
                            catch (FileNotFoundException)
                            {
                                return null;
                            }
                            catch (JsonException)
                            {
                                return null;
                            }
                        }

                        private static string Summary(string path)
                        {
                            try
                            {
                                using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
                                JsonElement hero = document.RootElement.GetProperty("hero");
                                return $"{hero.GetProperty("name").GetString()}, level {hero.GetProperty("level").GetInt32()}";
                            }
                            catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
                            {
                                return "can't be read";
                            }
                        }

                        private string PathFor(string slot) => Path.Combine(_folder, slot + ".json");

                        private string BackupFor(string slot) => Path.Combine(_folder, slot + ".bak");
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);

                    abstract record Loaded;
                    sealed record Found(SaveGame Save) : Loaded;
                    sealed record Recovered(SaveGame Save) : Loaded;
                    sealed record EmptySlot : Loaded;
                    sealed record Unreadable : Loaded;
                    """",
            },
            new Exercise
            {
                Id = "4.8.12.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: tests, each in a fresh folder",
                Prompt = """"
                    Now prove it all. Add `using Xunit;`, and after the records a test class `public class SaveTests : IDisposable`:

                    - `private const string Folder = "test-saves";` and a field `_slots`, made with `new SaveSlots(Folder)`, so every test gets a new SaveSlots and a folder that exists.
                    - Teardown: Dispose deletes the folder with `Directory.Delete(Folder, recursive: true)`.
                    - A private static method `NewGame(int gold)` that makes Ayla's game: a level 5 Ranger with the gold given, a rope, and the two quests.

                    Then these tests, in this order:

                    1. `A_save_comes_back_as_it_went_out`: a new game's JSON, loaded with FromJson and turned back into JSON, is the same text.
                    2. `Quests_keep_their_kind`: after a round trip, the first quest is Active at step 2, and the second Done for 40.
                    3. `An_empty_slot_says_so`: loading slot9 gives EmptySlot.
                    4. `Saving_again_keeps_the_old_save_as_a_backup`: save slot1 with 120 gold, then with 95; slot1.bak in the test folder holds 120.
                    5. `A_damaged_save_is_recovered_from_its_backup`: the same two saves, then `{"version":` written into slot1.json; loading gives Recovered, with 120 gold.
                    6. `A_damaged_save_with_no_backup_is_unreadable`: `not a save` written into slot1.json; loading gives Unreadable.
                    7. `A_version_1_save_is_upgraded`: Bram's version 1 save, loaded with FromJson, has a level 3 Guardian with 40 gold, the current version and no quests.
                    8. `The_load_screen_lists_every_slot_in_order`: save slot2 and then slot1; Summaries is `slot1: Ayla, level 5`, then `slot2: Ayla, level 5`.

                    Check each kind with `is`, such as `Assert.True(_slots.Load("slot9") is EmptySlot);`, with a property pattern (lesson 2.17.3) where a value matters. The top-level statements stay as they are, so the Run button still runs the program. The checks run the tests, and the finished project's report says:

                    ```text
                    Passed: SaveTests.A_save_comes_back_as_it_went_out
                    Passed: SaveTests.Quests_keep_their_kind
                    Passed: SaveTests.An_empty_slot_says_so
                    Passed: SaveTests.Saving_again_keeps_the_old_save_as_a_backup
                    Passed: SaveTests.A_damaged_save_is_recovered_from_its_backup
                    Passed: SaveTests.A_damaged_save_with_no_backup_is_unreadable
                    Passed: SaveTests.A_version_1_save_is_upgraded
                    Passed: SaveTests.The_load_screen_lists_every_slot_in_order
                    ```
                    """",
                StarterCode = """"
                    // Saving the game
                    using System.Diagnostics;
                    using System.Text.Json;
                    using System.Text.Json.Nodes;
                    using System.Text.Json.Serialization;

                    SaveSlots slots = new SaveSlots("saves");
                    SaveGame game = new SaveGame(
                        SaveFormat.CurrentVersion,
                        new Hero("Ayla", HeroClass.Ranger, 5, 120),
                        ["rope", "torch"],
                        [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)]);
                    slots.Save("slot1", game);
                    slots.Save("slot1", game with { Hero = game.Hero with { Gold = 95 } });
                    File.WriteAllText(Path.Combine("saves", "slot2.json"), """{"version":1,"hero":{"name":"Bram","level":3,"coins":40},"bag":["rope"]}""");

                    Console.WriteLine("Load screen:");
                    foreach (string summary in slots.Summaries())
                    {
                        Console.WriteLine($"  {summary}");
                    }

                    Console.WriteLine(Describe(slots.Load("slot1")));
                    Console.WriteLine(Describe(slots.Load("slot2")));
                    Console.WriteLine(Describe(slots.Load("slot3")));

                    File.WriteAllText(Path.Combine("saves", "slot1.json"), "{\"version\":2,\"hero\":");
                    Console.WriteLine(Describe(slots.Load("slot1")));

                    string Describe(Loaded loaded) => loaded switch
                    {
                        Found(var save) => Line(save),
                        Recovered(var save) => $"From the backup: {Line(save)}",
                        EmptySlot => "That slot is empty.",
                        Unreadable => "That save can't be read.",
                        _ => throw new UnreachableException($"A load nobody planned for: {loaded}."),
                    };

                    string Line(SaveGame save) => $"{save.Hero.Name}, level {save.Hero.Level}, {save.Hero.Gold} gold, {save.Quests.Count} quests";

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json)
                        {
                            JsonObject save = JsonNode.Parse(json) as JsonObject ?? throw new JsonException("A save must be a JSON object.");
                            Upgrade(save);
                            return JsonSerializer.Deserialize<SaveGame>(save.ToJsonString(), Options)
                                ?? throw new JsonException("The save is empty.");
                        }

                        private static void Upgrade(JsonObject save)
                        {
                            if (save["version"]?.GetValue<int>() != 1)
                            {
                                return;
                            }

                            JsonObject hero = save["hero"] as JsonObject ?? throw new JsonException("The save has no hero.");
                            int coins = hero["coins"]?.GetValue<int>() ?? 0;
                            hero.Remove("coins");
                            hero["gold"] = coins;
                            hero["class"] = "guardian";
                            save["quests"] = new JsonArray();
                            save["version"] = 2;
                        }

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game)
                        {
                            string path = PathFor(slot);
                            string temporary = path + ".tmp";
                            File.WriteAllText(temporary, SaveFormat.ToJson(game));
                            if (File.Exists(path))
                            {
                                File.Replace(temporary, path, BackupFor(slot));
                            }
                            else
                            {
                                File.Move(temporary, path);
                            }
                        }

                        public Loaded Load(string slot)
                        {
                            SaveGame? game = ReadOrNull(PathFor(slot));
                            if (game is not null)
                            {
                                return new Found(game);
                            }

                            SaveGame? backup = ReadOrNull(BackupFor(slot));
                            if (backup is not null)
                            {
                                return new Recovered(backup);
                            }

                            if (File.Exists(PathFor(slot)))
                            {
                                return new Unreadable();
                            }

                            return new EmptySlot();
                        }

                        public List<string> Slots()
                        {
                            List<string> slots = [];
                            foreach (string path in Directory.GetFiles(_folder, "*.json"))
                            {
                                slots.Add(Path.GetFileNameWithoutExtension(path));
                            }

                            slots.Sort();
                            return slots;
                        }

                        public List<string> Summaries() => [.. Slots().Select(slot => $"{slot}: {Summary(PathFor(slot))}")];

                        private static SaveGame? ReadOrNull(string path)
                        {
                            try
                            {
                                return SaveFormat.FromJson(File.ReadAllText(path));
                            }
                            catch (FileNotFoundException)
                            {
                                return null;
                            }
                            catch (JsonException)
                            {
                                return null;
                            }
                        }

                        private static string Summary(string path)
                        {
                            try
                            {
                                using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
                                JsonElement hero = document.RootElement.GetProperty("hero");
                                return $"{hero.GetProperty("name").GetString()}, level {hero.GetProperty("level").GetInt32()}";
                            }
                            catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
                            {
                                return "can't be read";
                            }
                        }

                        private string PathFor(string slot) => Path.Combine(_folder, slot + ".json");

                        private string BackupFor(string slot) => Path.Combine(_folder, slot + ".bak");
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);

                    abstract record Loaded;
                    sealed record Found(SaveGame Save) : Loaded;
                    sealed record Recovered(SaveGame Save) : Loaded;
                    sealed record EmptySlot : Loaded;
                    sealed record Unreadable : Loaded;
                    """",
                ExpectedOutput = """
                    Passed: SaveTests.A_save_comes_back_as_it_went_out
                    Passed: SaveTests.Quests_keep_their_kind
                    Passed: SaveTests.An_empty_slot_says_so
                    Passed: SaveTests.Saving_again_keeps_the_old_save_as_a_backup
                    Passed: SaveTests.A_damaged_save_is_recovered_from_its_backup
                    Passed: SaveTests.A_damaged_save_with_no_backup_is_unreadable
                    Passed: SaveTests.A_version_1_save_is_upgraded
                    Passed: SaveTests.The_load_screen_lists_every_slot_in_order
                    """,
                MustContain = ["using Xunit;", "public class SaveTests : IDisposable", "Directory.Delete(Folder, recursive: true)", "is Recovered", "is Unreadable"],
                Hint = "A property pattern checks a value inside a case: _slots.Load(\"slot1\") is Recovered { Save.Hero.Gold: 120 }. The round trip test compares two strings with Assert.Equal.",
                Solution = """"
                    // Saving the game
                    using System.Diagnostics;
                    using System.Text.Json;
                    using System.Text.Json.Nodes;
                    using System.Text.Json.Serialization;
                    using Xunit;

                    SaveSlots slots = new SaveSlots("saves");
                    SaveGame game = new SaveGame(
                        SaveFormat.CurrentVersion,
                        new Hero("Ayla", HeroClass.Ranger, 5, 120),
                        ["rope", "torch"],
                        [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)]);
                    slots.Save("slot1", game);
                    slots.Save("slot1", game with { Hero = game.Hero with { Gold = 95 } });
                    File.WriteAllText(Path.Combine("saves", "slot2.json"), """{"version":1,"hero":{"name":"Bram","level":3,"coins":40},"bag":["rope"]}""");

                    Console.WriteLine("Load screen:");
                    foreach (string summary in slots.Summaries())
                    {
                        Console.WriteLine($"  {summary}");
                    }

                    Console.WriteLine(Describe(slots.Load("slot1")));
                    Console.WriteLine(Describe(slots.Load("slot2")));
                    Console.WriteLine(Describe(slots.Load("slot3")));

                    File.WriteAllText(Path.Combine("saves", "slot1.json"), "{\"version\":2,\"hero\":");
                    Console.WriteLine(Describe(slots.Load("slot1")));

                    string Describe(Loaded loaded) => loaded switch
                    {
                        Found(var save) => Line(save),
                        Recovered(var save) => $"From the backup: {Line(save)}",
                        EmptySlot => "That slot is empty.",
                        Unreadable => "That save can't be read.",
                        _ => throw new UnreachableException($"A load nobody planned for: {loaded}."),
                    };

                    string Line(SaveGame save) => $"{save.Hero.Name}, level {save.Hero.Level}, {save.Hero.Gold} gold, {save.Quests.Count} quests";

                    static class SaveFormat
                    {
                        public const int CurrentVersion = 2;

                        private static readonly JsonSerializerOptions Options = CreateOptions();

                        public static string ToJson(SaveGame game) => JsonSerializer.Serialize(game, Options);

                        public static SaveGame FromJson(string json)
                        {
                            JsonObject save = JsonNode.Parse(json) as JsonObject ?? throw new JsonException("A save must be a JSON object.");
                            Upgrade(save);
                            return JsonSerializer.Deserialize<SaveGame>(save.ToJsonString(), Options)
                                ?? throw new JsonException("The save is empty.");
                        }

                        private static void Upgrade(JsonObject save)
                        {
                            if (save["version"]?.GetValue<int>() != 1)
                            {
                                return;
                            }

                            JsonObject hero = save["hero"] as JsonObject ?? throw new JsonException("The save has no hero.");
                            int coins = hero["coins"]?.GetValue<int>() ?? 0;
                            hero.Remove("coins");
                            hero["gold"] = coins;
                            hero["class"] = "guardian";
                            save["quests"] = new JsonArray();
                            save["version"] = 2;
                        }

                        private static JsonSerializerOptions CreateOptions()
                        {
                            JsonSerializerOptions options = new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                            };
                            options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                            return options;
                        }
                    }

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game)
                        {
                            string path = PathFor(slot);
                            string temporary = path + ".tmp";
                            File.WriteAllText(temporary, SaveFormat.ToJson(game));
                            if (File.Exists(path))
                            {
                                File.Replace(temporary, path, BackupFor(slot));
                            }
                            else
                            {
                                File.Move(temporary, path);
                            }
                        }

                        public Loaded Load(string slot)
                        {
                            SaveGame? game = ReadOrNull(PathFor(slot));
                            if (game is not null)
                            {
                                return new Found(game);
                            }

                            SaveGame? backup = ReadOrNull(BackupFor(slot));
                            if (backup is not null)
                            {
                                return new Recovered(backup);
                            }

                            if (File.Exists(PathFor(slot)))
                            {
                                return new Unreadable();
                            }

                            return new EmptySlot();
                        }

                        public List<string> Slots()
                        {
                            List<string> slots = [];
                            foreach (string path in Directory.GetFiles(_folder, "*.json"))
                            {
                                slots.Add(Path.GetFileNameWithoutExtension(path));
                            }

                            slots.Sort();
                            return slots;
                        }

                        public List<string> Summaries() => [.. Slots().Select(slot => $"{slot}: {Summary(PathFor(slot))}")];

                        private static SaveGame? ReadOrNull(string path)
                        {
                            try
                            {
                                return SaveFormat.FromJson(File.ReadAllText(path));
                            }
                            catch (FileNotFoundException)
                            {
                                return null;
                            }
                            catch (JsonException)
                            {
                                return null;
                            }
                        }

                        private static string Summary(string path)
                        {
                            try
                            {
                                using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
                                JsonElement hero = document.RootElement.GetProperty("hero");
                                return $"{hero.GetProperty("name").GetString()}, level {hero.GetProperty("level").GetInt32()}";
                            }
                            catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
                            {
                                return "can't be read";
                            }
                        }

                        private string PathFor(string slot) => Path.Combine(_folder, slot + ".json");

                        private string BackupFor(string slot) => Path.Combine(_folder, slot + ".bak");
                    }

                    enum HeroClass { Guardian, Ranger, Cleric }

                    record Hero(string Name, HeroClass Class, int Level, int Gold);

                    [JsonPolymorphic(TypeDiscriminatorPropertyName = "state")]
                    [JsonDerivedType(typeof(Active), "active")]
                    [JsonDerivedType(typeof(Done), "done")]
                    abstract record Quest;
                    sealed record Active(string Id, int Step) : Quest;
                    sealed record Done(string Id, int Reward) : Quest;

                    record SaveGame(int Version, Hero Hero, List<string> Bag, List<Quest> Quests);

                    abstract record Loaded;
                    sealed record Found(SaveGame Save) : Loaded;
                    sealed record Recovered(SaveGame Save) : Loaded;
                    sealed record EmptySlot : Loaded;
                    sealed record Unreadable : Loaded;

                    public class SaveTests : IDisposable
                    {
                        private const string Folder = "test-saves";
                        private readonly SaveSlots _slots = new SaveSlots(Folder);

                        [Fact]
                        public void A_save_comes_back_as_it_went_out()
                        {
                            string json = SaveFormat.ToJson(NewGame(120));
                            Assert.Equal(json, SaveFormat.ToJson(SaveFormat.FromJson(json)));
                        }

                        [Fact]
                        public void Quests_keep_their_kind()
                        {
                            SaveGame loaded = SaveFormat.FromJson(SaveFormat.ToJson(NewGame(120)));
                            Assert.True(loaded.Quests[0] is Active { Step: 2 });
                            Assert.True(loaded.Quests[1] is Done { Reward: 40 });
                        }

                        [Fact]
                        public void An_empty_slot_says_so()
                        {
                            Assert.True(_slots.Load("slot9") is EmptySlot);
                        }

                        [Fact]
                        public void Saving_again_keeps_the_old_save_as_a_backup()
                        {
                            _slots.Save("slot1", NewGame(120));
                            _slots.Save("slot1", NewGame(95));
                            string backup = File.ReadAllText(Path.Combine(Folder, "slot1.bak"));
                            Assert.Equal(120, SaveFormat.FromJson(backup).Hero.Gold);
                        }

                        [Fact]
                        public void A_damaged_save_is_recovered_from_its_backup()
                        {
                            _slots.Save("slot1", NewGame(120));
                            _slots.Save("slot1", NewGame(95));
                            File.WriteAllText(Path.Combine(Folder, "slot1.json"), "{\"version\":");
                            Assert.True(_slots.Load("slot1") is Recovered { Save.Hero.Gold: 120 });
                        }

                        [Fact]
                        public void A_damaged_save_with_no_backup_is_unreadable()
                        {
                            File.WriteAllText(Path.Combine(Folder, "slot1.json"), "not a save");
                            Assert.True(_slots.Load("slot1") is Unreadable);
                        }

                        [Fact]
                        public void A_version_1_save_is_upgraded()
                        {
                            SaveGame loaded = SaveFormat.FromJson("""{"version":1,"hero":{"name":"Bram","level":3,"coins":40},"bag":["rope"]}""");
                            Assert.Equal(new Hero("Bram", HeroClass.Guardian, 3, 40), loaded.Hero);
                            Assert.Equal(SaveFormat.CurrentVersion, loaded.Version);
                            Assert.Empty(loaded.Quests);
                        }

                        [Fact]
                        public void The_load_screen_lists_every_slot_in_order()
                        {
                            _slots.Save("slot2", NewGame(10));
                            _slots.Save("slot1", NewGame(20));
                            List<string> expected = ["slot1: Ayla, level 5", "slot2: Ayla, level 5"];
                            Assert.Equal(expected, _slots.Summaries());
                        }

                        public void Dispose()
                        {
                            Directory.Delete(Folder, recursive: true);
                        }

                        private static SaveGame NewGame(int gold) => new SaveGame(
                            SaveFormat.CurrentVersion,
                            new Hero("Ayla", HeroClass.Ranger, 5, gold),
                            ["rope"],
                            [new Active("Z01-Q003", 2), new Done("Z01-Q001", 40)]);
                    }
                    """",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.8.12.d1",
                Prompt = """
                    This early version of the save system crashes with an IOException on the second save, and it never keeps a backup. Fix Save, so the second save is swapped in over the first and keeps it as slot1.bak, and the program prints:

                    ```text
                    {"Version":2,"Name":"Ayla","Gold":95}
                    {"Version":2,"Name":"Ayla","Gold":120}
                    ```
                    """,
                BrokenCode = """
                    // Saving the game
                    using System.Text.Json;

                    SaveSlots slots = new SaveSlots("saves");
                    slots.Save("slot1", new SaveGame(2, "Ayla", 120));
                    slots.Save("slot1", new SaveGame(2, "Ayla", 95));
                    Console.WriteLine(File.ReadAllText(Path.Combine("saves", "slot1.json")));
                    Console.WriteLine(File.ReadAllText(Path.Combine("saves", "slot1.bak")));

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game)
                        {
                            string path = Path.Combine(_folder, slot + ".json");
                            string temporary = path + ".tmp";
                            File.WriteAllText(temporary, JsonSerializer.Serialize(game));
                            File.Move(temporary, path);
                        }
                    }

                    record SaveGame(int Version, string Name, int Gold);
                    """,
                ExpectedOutput = """
                    {"Version":2,"Name":"Ayla","Gold":95}
                    {"Version":2,"Name":"Ayla","Gold":120}
                    """,
                Hint = "File.Move won't replace a file that's already there. When the slot's file exists, File.Replace swaps the new save in and keeps the old one under the name you give it.",
                Solution = """
                    // Saving the game
                    using System.Text.Json;

                    SaveSlots slots = new SaveSlots("saves");
                    slots.Save("slot1", new SaveGame(2, "Ayla", 120));
                    slots.Save("slot1", new SaveGame(2, "Ayla", 95));
                    Console.WriteLine(File.ReadAllText(Path.Combine("saves", "slot1.json")));
                    Console.WriteLine(File.ReadAllText(Path.Combine("saves", "slot1.bak")));

                    sealed class SaveSlots
                    {
                        private readonly string _folder;

                        public SaveSlots(string folder)
                        {
                            _folder = folder;
                            Directory.CreateDirectory(folder);
                        }

                        public void Save(string slot, SaveGame game)
                        {
                            string path = Path.Combine(_folder, slot + ".json");
                            string temporary = path + ".tmp";
                            File.WriteAllText(temporary, JsonSerializer.Serialize(game));
                            if (File.Exists(path))
                            {
                                File.Replace(temporary, path, Path.Combine(_folder, slot + ".bak"));
                            }
                            else
                            {
                                File.Move(temporary, path);
                            }
                        }
                    }

                    record SaveGame(int Version, string Name, int Gold);
                    """,
            },
            new DebugDrill
            {
                Id = "4.8.12.d2",
                Prompt = """
                    This early version of the upgrade loads last year's save for Bram, but the program crashes with a NullReferenceException when it counts his quests. Fix Upgrade, so the program prints:

                    ```text
                    Bram: 40 gold, 0 quests, version 2
                    ```
                    """,
                BrokenCode = """"
                    // Saving the game
                    using System.Text.Json;
                    using System.Text.Json.Nodes;

                    SaveGame loaded = SaveFormat.FromJson("""{"version":1,"name":"Bram","coins":40}""");
                    Console.WriteLine($"{loaded.Name}: {loaded.Gold} gold, {loaded.Quests.Count} quests, version {loaded.Version}");

                    static class SaveFormat
                    {
                        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        };

                        public static SaveGame FromJson(string json)
                        {
                            JsonObject save = JsonNode.Parse(json) as JsonObject ?? throw new JsonException("A save must be a JSON object.");
                            Upgrade(save);
                            return JsonSerializer.Deserialize<SaveGame>(save.ToJsonString(), Options)
                                ?? throw new JsonException("The save is empty.");
                        }

                        private static void Upgrade(JsonObject save)
                        {
                            if (save["version"]?.GetValue<int>() != 1)
                            {
                                return;
                            }

                            int coins = save["coins"]?.GetValue<int>() ?? 0;
                            save.Remove("coins");
                            save["gold"] = coins;
                            save["version"] = 2;
                        }
                    }

                    record SaveGame(int Version, string Name, int Gold, List<string> Quests);
                    """",
                ExpectedOutput = "Bram: 40 gold, 0 quests, version 2",
                Hint = "A version 1 save has no quests at all, so JsonSerializer passes null for that parameter. What should Upgrade add?",
                Solution = """"
                    // Saving the game
                    using System.Text.Json;
                    using System.Text.Json.Nodes;

                    SaveGame loaded = SaveFormat.FromJson("""{"version":1,"name":"Bram","coins":40}""");
                    Console.WriteLine($"{loaded.Name}: {loaded.Gold} gold, {loaded.Quests.Count} quests, version {loaded.Version}");

                    static class SaveFormat
                    {
                        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        };

                        public static SaveGame FromJson(string json)
                        {
                            JsonObject save = JsonNode.Parse(json) as JsonObject ?? throw new JsonException("A save must be a JSON object.");
                            Upgrade(save);
                            return JsonSerializer.Deserialize<SaveGame>(save.ToJsonString(), Options)
                                ?? throw new JsonException("The save is empty.");
                        }

                        private static void Upgrade(JsonObject save)
                        {
                            if (save["version"]?.GetValue<int>() != 1)
                            {
                                return;
                            }

                            int coins = save["coins"]?.GetValue<int>() ?? 0;
                            save.Remove("coins");
                            save["gold"] = coins;
                            save["quests"] = new JsonArray();
                            save["version"] = 2;
                        }
                    }

                    record SaveGame(int Version, string Name, int Gold, List<string> Quests);
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does every save carry a version number from the very first one?",
                null,
                ["So later versions of the game can tell old saves from new, and upgrade the old ones", "JsonSerializer needs it to load a save", "So saves sort in the order they were made", "To stop two saves having the same name"],
                0,
                "The format will change. The version number is the only way a loader can know which layout a save was written in."),
            new QuizQuestion(
                "Why does Save write a .tmp file before swapping it in?",
                null,
                ["So the old save isn't touched until the new one is complete", "Because File.WriteAllText can't write .json files", "To make saving faster", "So the player can choose which file to keep"],
                0,
                "If the game stops half-way through writing, only the temporary file is spoiled. The swap happens once the new save is whole, and the old one is kept as a backup."),
            new QuizQuestion(
                "slot1.json is damaged, and slot1.bak loads. What does Load give back?",
                null,
                ["Recovered, holding the backup's save", "Unreadable", "EmptySlot", "Found, holding the damaged save"],
                0,
                "Load tries the slot's file, then the backup. A backup that loads is Recovered, so the game can tell the player calmly."),
            new QuizQuestion(
                "Why does the round trip test compare JSON text, rather than two SaveGames with ==?",
                null,
                ["SaveGame holds lists, and == would compare them by reference", "Records can't be compared", "Assert.Equal only works on strings", "The JSON is shorter to compare"],
                0,
                "The loaded save has new lists, so == would say False even when everything matches. The same JSON means the same values."),
            new QuizQuestion(
                "Why does the Load screen read saves with JsonDocument?",
                null,
                ["It needs only each hero's name and level, so there's no point loading and upgrading the whole save", "JsonSerializer can't read saves in a folder", "JsonDocument can change the files", "So the Load screen can't damage a save"],
                0,
                "JsonDocument reads just the values asked for. It even works on last year's saves without upgrading them, because their name and level are where the summary looks."),
        ],
        RecapCards =
        [
            new RecapCard("4.8.12.c1", "How does the save system keep the format in one place?", "SaveFormat, a static class, holds the version number, the one options object, ToJson and FromJson. Nothing else knows what a save looks like."),
            new RecapCard("4.8.12.c2", "How does Save avoid losing the old save?", "It writes to a .tmp file, then swaps it in with File.Replace, keeping the old save as a .bak, or with File.Move for a slot's first save."),
            new RecapCard("4.8.12.c3", "What can Load give back?", "Found, Recovered from the backup, Unreadable when there's a file but nothing loads, or EmptySlot: a result for each way loading can go."),
            new RecapCard("4.8.12.c4", "How are last year's saves loaded?", "FromJson parses the JSON as a JsonObject, Upgrade migrates a version 1 save to version 2, and only then does JsonSerializer load it."),
        ],
    };
}
